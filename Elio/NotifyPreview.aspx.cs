using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using System.Web.UI;
using System.Web.Services;
using System.Web;
using System.Configuration;
using System.Web.UI.WebControls;

public partial class NotifyPreview : System.Web.UI.Page
{
    tool tool = new tool();
    ck check = new ck();

    // Cấu hình
    private int sizepg = 10; // Số mục trên mỗi trang
    private int totalRecords = 0;
    private int totalPages = 0;

    string af_Account = "";

    // ĐỌC GIÁ TRỊ TỪ WEB.CONFIG VÀ LƯU VÀO BIẾN NÀY
    private readonly string appRoot = ConfigurationManager.AppSettings["ApplicationRootPath"] ?? "/";

    protected void Page_Load(object sender, EventArgs e)
    {
        // Phải gọi BindNotifications ở mỗi lần tải trang để xử lý postback từ các control
        //BindNotifications();
        GetAccountFromCookie();

        if (!IsPostBack)
        {

            RestoreFiltersFromQuery();
            BindNotifications();
        }

    }

    #region Global function

    private void GetAccountFromCookie()
    {
        Set_Cookies setCookies = new Set_Cookies();
        string accountFromCookie = setCookies.GetFromCookie("LoginUser", "Account");

        if (!string.IsNullOrEmpty(accountFromCookie))
        {
            af_Account = accountFromCookie;
        }
        else
        {
            // Nếu không có cookie, chuyển hướng về trang đăng nhập
            Response.Redirect("login.aspx");
        }
    }



    // Check quyền của account trước khi đi đến trang review page
    private bool CheckUserPermission(string account)
    {
        // QUAN TRỌNG: Nơi định nghĩa quyền.
        // Dù chúng ta đang ở trang review, nhưng quyền được set trên trang danh sách (Menu_id = 95).
        string permissionPage = "NotifyPreview.aspx"; // change page phù hợp

        DB_Action db = new DB_Action();

        // Câu lệnh SQL kết hợp 2 bảng để lấy thẳng giá trị quyền
        // Bạn hãy thay tên bảng và cột cho đúng
        db.SQL_command = @"
            SELECT 
                P.Permissions_Review
            FROM 
                dk_Permissions AS P
            INNER JOIN 
                dk_Menu AS M ON P.Permissions_MenuId = M.Menu_id
            WHERE 
                P.Permissions_Title = @Account 
                AND M.Menu_Path = @PageName";

        db.Paramet_cm.Clear();
        db.Paramet_cm.Add("@Account", account);
        db.Paramet_cm.Add("@PageName", permissionPage);

        SqlDataReader reader = null;
        try
        {
            reader = db.DataReaderDB_parameters(db.SQL_command, db.Paramet_cm);

            // Nếu tìm thấy một dòng kết quả
            if (reader.Read())
            {
                // Lấy giá trị từ cột Permissions_Review và chuyển sang kiểu boolean
                // Convert.ToBoolean sẽ coi 1 là true, 0 là false.
                bool hasPermission = Convert.ToBoolean(reader["Permissions_Review"]);
                return hasPermission;
            }
        }
        catch (Exception ex)
        {
            // Nếu có lỗi CSDL, an toàn nhất là không cho phép
            // Bạn có thể ghi log lỗi ở đây
            return false;
        }
        finally
        {
            if (reader != null && !reader.IsClosed)
            {
                reader.Close();
            }
        }

        // Nếu không tìm thấy dòng nào (người dùng này chưa được phân quyền cho trang này)
        // -> Mặc định là không có quyền
        return false;
    }


    // Dán hàm này vào bên trong lớp "public partial class NotifySettings"
    protected string GetChineseStatus(object status)
    {
        // Chuyển đối tượng từ Eval sang chuỗi
        string statusString = status.ToString();

        switch (statusString)
        {
            case "0":
                return "草稿";
            case "1":
                return "待審核";
            case "2":
                return "已審核";
            case "3":
                return "退回";
            case "5":
                return "退件草稿";
            // Bạn có thể thêm các trạng thái khác ở đây trong tương lai
            // case "Approved":
            //     return "已核准";
            default:
                return statusString; // Nếu không khớp, trả về giá trị gốc
        }
    }


    #endregion


    #region Filter - Search - Binddata

    // Các sự kiện này không cần code bên trong, vì việc postback đã đủ để Page_Load chạy lại
    protected void FilterChanged(object sender, EventArgs e) {
        Response.Redirect(BuildUrl(1));
    }
    protected void Search_Click(object sender, EventArgs e) {
        Response.Redirect(BuildUrl(1));
    }
   


    private void BindNotifications()
    {
        int pageSize = Convert.ToInt32(ddlPageSize.SelectedValue);
        int pageIndex = 1;
        //if (!string.IsNullOrEmpty(Request.QueryString["page"]))
        //{
            int.TryParse(Request.QueryString["page"], out pageIndex);
        ///}
        if (pageIndex < 1) pageIndex = 1;

        string statusFilter = ddlStatusFilter.SelectedValue;
        string keyword = txtKeyword.Text.Trim();

        string sortBy = Request.QueryString["sortBy"] ?? "createdate"; // Mặc định sắp xếp theo ngày tạo
        string sortDirection = Request.QueryString["sortDirection"] ?? "desc"; // Mặc định giảm dần

        // --- BƯỚC 1: Xây dựng whereClause và dbCounter cho việc đếm tổng số bản ghi ---
        string whereClause = "";
        DB_Action dbCounter = new DB_Action();
        dbCounter.Paramet_cm.Clear();

        if (!string.IsNullOrEmpty(statusFilter) && statusFilter != "All")
        {
            whereClause += " AND N.Notify_IsPublished = @IsPublished ";
            dbCounter.Paramet_cm.Add("@IsPublished", (statusFilter == "Published" ? "1" : "0"));
        }

        if (!string.IsNullOrEmpty(keyword))
        {
            // tìm theo Title, Name, Code và chuỗi hiển thị "Name (Code)"
            whereClause += @"
                        AND (
                              N.Notify_Title LIKE @kw
                           OR C.NotifyCategory_Name LIKE @kw
                           OR C.NotifyCategory_Code LIKE @kw
                           OR (C.NotifyCategory_Name + ' (' + C.NotifyCategory_Code + ')') LIKE @kw
                        )";

            string kw = "%" + keyword + "%";
            dbCounter.Paramet_cm.Add("@kw", kw);
        }

        //1=1 {0} AND 
        string countSql = string.Format(@"
        SELECT COUNT(*) 
        FROM dbo.dk_Notify N 
        INNER JOIN dbo.dk_NotifyCategory AS C ON N.Notify_CategoryCode = C.NotifyCategory_Code 
        WHERE 1=1 {0} and N.Notify_ReviewStatus = 1", whereClause);

        dbCounter.SQL_command = countSql;
        dbCounter.DB_dr = dbCounter.DataReaderDB_parameters(dbCounter.SQL_command, dbCounter.Paramet_cm);
        if (dbCounter.DB_dr.Read())
        {
            totalRecords = Convert.ToInt32(dbCounter.DB_dr[0]);
        }
        dbCounter.DataReader_Dispose();
        totalPages = (int)Math.Ceiling((double)totalRecords / pageSize);

        // --- BƯỚC 2: Khởi tạo dbSelect cho việc lấy dữ liệu phân trang ---
        DB_Action dbSelect = new DB_Action();
        dbSelect.Paramet_cm.Clear();

        // Gán lại các tham số đã dùng trong whereClause cho dbSelect
        if (!string.IsNullOrEmpty(statusFilter) && statusFilter != "All")
        {
            dbSelect.Paramet_cm.Add("@IsPublished", (statusFilter == "Published" ? "1" : "0"));
        }
        if (!string.IsNullOrEmpty(keyword))
        {
            //string keywordParam = "%" + keyword + "%";
            //dbSelect.Paramet_cm.Add("@KeywordTitle", keywordParam);
            //dbSelect.Paramet_cm.Add("@KeywordCategoryName", keywordParam);
            string kw = "%" + keyword + "%";
            dbSelect.Paramet_cm.Add("@kw", kw);
        }

        // --- SỬA LỖI 1: Xây dựng mệnh đề ORDER BY động và đưa vào bên trong CTE ---
        string orderByColumn;
        switch (sortBy.ToLower())
        {
            case "ispublished":
                orderByColumn = "N.Notify_IsPublished";
                break;
            case "category":
                orderByColumn = "C.NotifyCategory_Name"; // Sắp xếp theo tên danh mục gốc
                break;
            case "title":
                orderByColumn = "N.Notify_Title";
                break;
            case "reviewstatus":
                orderByColumn = "N.Notify_ReviewStatus";
                break;
            case "createdby":
                orderByColumn = "N.Notify_CreatedBy";
                break;
            case "createdate":
            default: // Mặc định
                orderByColumn = "N.Notify_CreatedDate";
                break;
        }

        string orderByDirection = (sortDirection.ToLower() == "asc" ? "ASC" : "DESC");

        string selectSql = string.Format(@"
    WITH PagedResults AS (
    SELECT 
        N.Notify_ID, 
        N.Notify_Title, 
        N.Notify_ReviewStatus, 
        N.Notify_IsPublished, 
        N.Notify_CreatedBy, 
        N.Notify_CreatedDate,
        (C.NotifyCategory_Name + ' (' + C.NotifyCategory_Code + ')') AS CategoryDisplayText,
        ROW_NUMBER() OVER (ORDER BY {1} {2}) AS RowNum, -- Áp dụng sắp xếp động
        u.USR002 AS CreatedByName
    FROM 
        dbo.dk_Notify AS N
    INNER JOIN 
        dbo.dk_NotifyCategory AS C ON N.Notify_CategoryCode = C.NotifyCategory_Code
    JOIN BASUSR u ON u.USR011 = N.Notify_CreatedBy
        
    WHERE 1=1 {0} AND N.Notify_ReviewStatus = 1
)
    SELECT * FROM PagedResults WHERE RowNum BETWEEN @StartRow AND @EndRow",
        whereClause, orderByColumn, orderByDirection); // Truyền 3 tham số vào string.Format

        dbSelect.SQL_command = selectSql;
        // Thêm các tham số phân trang
        dbSelect.Paramet_cm.Add("@StartRow", ((pageIndex - 1) * pageSize + 1).ToString());
        dbSelect.Paramet_cm.Add("@EndRow", (pageIndex * pageSize).ToString());

        dbSelect.DB_dr = dbSelect.DataReaderDB_parameters(dbSelect.SQL_command, dbSelect.Paramet_cm);

        rptNotifications.DataSource = dbSelect.DB_dr;
        rptNotifications.DataBind();

        if (rptNotifications.Items.Count == 0)
        {
            ltrEmptyMessage.Text = "<tr><td colspan='6' style='text-align:center; padding: 20px;'>查無資料 (No data found)</td></tr>";
            ltrEmptyMessage.Visible = true;
        }
        else
        {
            ltrEmptyMessage.Visible = false;
        }

        dbSelect.DataReader_Dispose();

        //RenderPagination(pageIndex);
        CreatePagination(pageIndex, totalPages);
    }


    #endregion


    #region Build url - pagination

    // Phân trang | Pagination 1>2>... page
    private void CreatePagination(int currentPage, int totalPages)
    {
        if (totalPages <= 1) { ltrPagination.Text = ""; return; }

        var sb = new StringBuilder();

        Func<int, string> url = p => BuildUrl(p);

        if (currentPage > 1)
            sb.AppendFormat("<a href='{0}'>&laquo; prev</a>", url(currentPage - 1));

        int start = Math.Max(1, currentPage - 2);
        int end = Math.Min(totalPages, currentPage + 2);
        for (int i = start; i <= end; i++)
        {
            if (i == currentPage) sb.AppendFormat("<span class='current'>{0}</span>", i);
            else sb.AppendFormat("<a href='{0}'>{1}</a>", url(i), i);
        }

        if (currentPage < totalPages)
            sb.AppendFormat("<a href='{0}' class='next'>next &raquo;</a>", url(currentPage + 1));

        ltrPagination.Text = sb.ToString();
    }

    protected void PageSize_Changed(object sender, EventArgs e)
    {
        // Lấy giá trị mới từ DropDownList
        sizepg = Convert.ToInt32(ddlPageSize.SelectedValue);

        // Lưu lại lựa chọn vào ViewState
        ViewState["PageSize"] = sizepg;

        // Tải lại dữ liệu (sẽ tự động quay về trang 1)
        //BindData();
        Response.Redirect(BuildUrl(1));
    }



    // giữ phân trang
    private void RestoreFiltersFromQuery()
    {
        var qs = Request.QueryString;
        string kw = qs["keyword"] ?? "";
        string st = qs["status"] ?? "all";
        string ps = qs["ps"] ?? ddlPageSize.SelectedValue;

        if (!string.IsNullOrEmpty(kw)) txtKeyword.Text = kw;
        if (ddlStatusFilter.Items.FindByValue(st) != null) ddlStatusFilter.SelectedValue = st;
        if (!string.IsNullOrEmpty(ps) && ddlPageSize.Items.FindByValue(ps) != null)
            ddlPageSize.SelectedValue = ps;
    }

    // giữ phân trang

    private string BuildUrl(int page)
    {
        var qs = System.Web.HttpUtility.ParseQueryString(string.Empty);

        qs["page"] = page.ToString();
        qs["ps"] = ddlPageSize.SelectedValue;

        string kw = txtKeyword.Text.Trim();
        string st = ddlStatusFilter.SelectedValue;

        if (!string.IsNullOrEmpty(kw)) qs["keyword"] = kw;
        if (st != "all") qs["status"] = st;

        return BuildCorrectUrl(qs);
    }

    private string BuildCorrectUrl(System.Collections.Specialized.NameValueCollection qs)
    {
        // --- 1. HOST thật từ reverse proxy ---
        string host =
            Request.Headers["X-Forwarded-Host"] ??
            Request.Headers["Host"] ??
            Request.Url.Authority;

        // --- 2. SCHEME thật ---
        string scheme =
            Request.Headers["X-Forwarded-Proto"] ??
            (Request.IsSecureConnection ? "https" : "http");

        // --- 3. Thư mục BPM nếu có ---
        string prefix = ConfigurationManager.AppSettings["appendStr"];
        prefix = string.IsNullOrEmpty(prefix) ? "/" : "/" + prefix.Trim('/') + "/";

        // --- 4. Tên trang hiện tại ---
        string pageName = System.IO.Path.GetFileName(Request.Path);

        // --- 5. Ghép URL đầy đủ ---
        return $"{scheme}://{host}{prefix}{pageName}?{qs}";
    }

    #endregion



    [WebMethod]
    public static string UpdatePublishStatus(int notifyId, bool isPublished) // <-- THAY ĐỔI 1: Trả về string
    {
        DB_Action dbAction = new DB_Action();
        string sql = "UPDATE dbo.dk_Notify SET Notify_IsPublished = @IsPublished, Notify_ModifiedDate = GETDATE() WHERE Notify_ID = @NotifyID";
        dbAction.SQL_command = sql;
        dbAction.Paramet_cm.Add("@IsPublished", (isPublished ? "1" : "0"));
        dbAction.Paramet_cm.Add("@NotifyID", notifyId.ToString());

        try
        {
            string result = dbAction.DataReaderUpdateAction_Parameter(dbAction.SQL_command, dbAction.Paramet_cm, 3);
            int rowsAffected;
            if (int.TryParse(result, out rowsAffected) && rowsAffected > 0)
            {
                return "Success"; // <-- THAY ĐỔI 2: Trả về chuỗi "Success"
            }
            return "Update failed: No rows were affected."; // <-- THAY ĐỔI 3: Trả về thông báo lỗi
        }
        catch (Exception ex)
        {
            // Ghi log lỗi nếu cần
            // log.Error("UpdatePublishStatus failed for notifyId " + notifyId, ex);
            return "Error: " + ex.Message; // <-- THAY ĐỔI 4: Trả về lỗi chi tiết
        }
    }






}