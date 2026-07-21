//using OlympusProject.App_Code;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient; // Cần cho SqlDataReader
using System.Linq;
using System.Text; // Cần cho StringBuilder
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class NotifyCategory : System.Web.UI.Page
{
    string id = "";
    tool tools = new tool();
    ck cks = new ck();
    string af_Account = "";

    // ĐỌC GIÁ TRỊ TỪ WEB.CONFIG VÀ LƯU VÀO BIẾN NÀY
    private readonly string appRoot = ConfigurationManager.AppSettings["ApplicationRootPath"] ?? "/";

    // Cấu hình
    private int sizepg = 10; // Số mục trên mỗi trang
    private int totalRecords = 0;
    private int totalPages = 0;

    private string sortField = "sortorder";
    private string sortDir = "asc";


    protected void Page_Load(object sender, EventArgs e)
    {
        GetAccountFromCookie();

        if (!IsPostBack)
        {
            RestoreFiltersFromQuery();
            BindData();
        }
    }


    #region Global Function: Get account and permissions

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
        string permissionPage = "NotifyCategory.aspx"; // change page phù hợp

        DB_Action db = new DB_Action();

        // Câu lệnh SQL kết hợp 2 bảng để lấy thẳng giá trị quyền
        // Bạn hãy thay tên bảng và cột cho đúng
        db.SQL_command = @"
            SELECT 
                P.Permissions_Del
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
                bool hasPermission = Convert.ToBoolean(reader["Permissions_Del"]);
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

    #endregion


    #region Build url - pagination

    // giữ phân trang
    private void RestoreFiltersFromQuery()
    {
        var qs = Request.QueryString;
        string kw = qs["keyword"] ?? "";
        string st = qs["status"] ?? "all";
        string ps = qs["ps"] ?? ddlPageSize.SelectedValue;

        if (!string.IsNullOrEmpty(kw)) txtKeyword.Text = kw;
        if (ddlFilter.Items.FindByValue(st) != null) ddlFilter.SelectedValue = st;
        if (!string.IsNullOrEmpty(ps) && ddlPageSize.Items.FindByValue(ps) != null)
            ddlPageSize.SelectedValue = ps;
    }

    private string BuildUrl(int page)
    {
        var qs = HttpUtility.ParseQueryString(string.Empty);

        qs["page"] = page.ToString();
        qs["ps"] = ddlPageSize.SelectedValue;

        string kw = txtKeyword.Text.Trim();
        string st = ddlFilter.SelectedValue;

        if (!string.IsNullOrEmpty(kw)) qs["keyword"] = kw;
        if (st != "all") qs["status"] = st;

        // --- GIỮ SORT ---
        string sort = Request.QueryString["sort"];
        string dir = Request.QueryString["dir"];

        if (!string.IsNullOrEmpty(sort)) qs["sort"] = sort;
        if (!string.IsNullOrEmpty(dir)) qs["dir"] = dir;


        return BuildCorrectUrl(qs);
    }

    // Build URL an toàn cho mọi môi trường (IIS, Docker, Cloudflare, ngrok…)
    private string BuildCorrectUrl(System.Collections.Specialized.NameValueCollection qs)
    {
        // --- 1. HOST THẬT (proxy → real host) ---
        string host =
            Request.Headers["X-Forwarded-Host"] ??
            Request.Headers["Host"] ??
            Request.Url.Authority;

        // --- 2. SCHEME THẬT ---
        string scheme =
            Request.Headers["X-Forwarded-Proto"] ??
            (Request.IsSecureConnection ? "https" : "http");

        // --- 3. PREFIX thư mục BPM ---
        string prefix = ConfigurationManager.AppSettings["appendStr"];
        prefix = string.IsNullOrEmpty(prefix) ? "/" : "/" + prefix.Trim('/') + "/";

        // --- 4. Lấy tên file hiện tại ---
        string pageName = System.IO.Path.GetFileName(Request.Path);

        // --- 5. Ghép URL ---
        return $"{scheme}://{host}{prefix}{pageName}?{qs}";
    }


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


    // THAY ĐỔI 3: Thêm sự kiện mới cho DropDownList > Chọn số dòng xuất hiện trên trang
    // Reload data when user choose pagesize ex: 10 > 20 > 100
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



    #endregion



    #region Bind date and filter

    protected void FilterChanged(object sender, EventArgs e)
    {
        //BindData();
        Response.Redirect(BuildUrl(1));
    }

    // Load data to table
    private void BindData()
    {
        int sizepg = Convert.ToInt32(ddlPageSize.SelectedValue);
        int page = 1;
        int.TryParse(Request.QueryString["page"], out page);
        if (page < 1) page = 1;


        string keyword = txtKeyword.Text.Trim();
        string statusFilter = ddlFilter.SelectedValue;

        // --- SORT ---
        string sort = Request.QueryString["sort"] ?? "";
        string dir = Request.QueryString["dir"] ?? "asc";

        // chỉ cho phép asc | desc
        dir = dir.ToLower() == "desc" ? "DESC" : "ASC";

        string orderBy = "NotifyCategory_SortOrder ASC, NotifyCategory_ID DESC"; // default

        switch (sort)
        {
            case "status":
                orderBy = $"NotifyCategory_Status {dir}";
                break;

            case "code":
                orderBy = $"NotifyCategory_Code {dir}";
                break;

            case "name":
                orderBy = $"NotifyCategory_Name {dir}";
                break;

            case "department":
                orderBy = $"p.PTY002 {dir}";
                break;

            case "sortorder":
                orderBy = $"NotifyCategory_SortOrder {dir}";
                break;

            case "createdate":
                orderBy = $"NotifyCategory_CreateDate {dir}";
                break;

            case "updatedate":
                orderBy = $"NotifyCategory_UpdateDate {dir}";
                break;
        }


        // --- COUNT ---
        string whereClause = "";
        DB_Action dbCounter = new DB_Action();
        dbCounter.Paramet_cm.Clear();

        if (!string.IsNullOrEmpty(keyword))
        {
            whereClause += " AND (NotifyCategory_Code LIKE @keyword OR NotifyCategory_Name LIKE @keyword) ";
            dbCounter.Paramet_cm.Add("@keyword", "%" + keyword + "%");
        }
        if (statusFilter != "all")
        {
            whereClause += " AND NotifyCategory_Status = @status ";
            dbCounter.Paramet_cm.Add("@status", statusFilter);
        }
        dbCounter.SQL_command = $"SELECT COUNT(*) FROM dk_NotifyCategory WHERE 1=1 {whereClause}";
        dbCounter.DB_dr = dbCounter.DataReaderDB_parameters(dbCounter.SQL_command, dbCounter.Paramet_cm);
        //if (dbCounter.DB_dr.Read()) totalRecords = Convert.ToInt32(dbCounter.DB_dr[0]);
        if (dbCounter.DB_dr != null)
        {
            if (dbCounter.DB_dr.Read())
            {
                totalRecords = Convert.ToInt32(dbCounter.DB_dr[0]);
            }
            // Và chỉ Dispose khi nó không null
            dbCounter.DataReader_Dispose();
        }
        dbCounter.DataReader_Dispose();

        totalPages = (int)Math.Ceiling(totalRecords / (double)sizepg);

        // --- PAGE DATA ---
        DB_Action db = new DB_Action();
        db.Paramet_cm.Clear();
        if (!string.IsNullOrEmpty(keyword)) db.Paramet_cm.Add("@keyword", "%" + keyword + "%");
        if (statusFilter != "all") db.Paramet_cm.Add("@status", statusFilter);

        string sql = $@"
        WITH PagedResults AS (
            SELECT *, ROW_NUMBER() OVER (ORDER BY {orderBy}) AS RowNum, p.PTY002 AS DepartmentName
            FROM dk_NotifyCategory
            LEFT JOIN BASPTY p ON p.PTY001 = dk_NotifyCategory.NotifyCategory_DepartmentID
            WHERE 1=1 {whereClause}
        )
        SELECT * FROM PagedResults WHERE RowNum BETWEEN @StartRow AND @EndRow";
        db.SQL_command = sql;
        db.Paramet_cm.Add("@StartRow", ((page - 1) * sizepg + 1).ToString());
        db.Paramet_cm.Add("@EndRow", (page * sizepg).ToString());





        var sb = new StringBuilder();
        try
        {
            db.DB_dr = db.DataReaderDB_parameters(db.SQL_command, db.Paramet_cm);
            if (db.DB_dr.HasRows)
            {
                while (db.DB_dr.Read())
                {
                    string id       = db.DB_dr["NotifyCategory_ID"].ToString();
                    string code     = db.DB_dr["NotifyCategory_Code"].ToString();
                    string name     = db.DB_dr["NotifyCategory_Name"].ToString();
                    string sortOrder = db.DB_dr["NotifyCategory_SortOrder"].ToString();
                    bool status     = Convert.ToBoolean(db.DB_dr["NotifyCategory_Status"]);
                    string createDate = Convert.ToDateTime(db.DB_dr["NotifyCategory_CreateDate"]).ToString("yyyy/MM/dd HH:mm:ss");
                    string updateDate = db.DB_dr["NotifyCategory_UpdateDate"] == DBNull.Value
                    ? "" : Convert.ToDateTime(db.DB_dr["NotifyCategory_UpdateDate"]).ToString("yyyy/MM/dd HH:mm:ss"); // if null just show empty

                    string departmet = db.DB_dr["DepartmentName"].ToString();


                    sb.AppendFormat("<tr data-id='{0}'>", id);
                    sb.AppendFormat(
                      "<td class='bs-checkbox'><label class='cbx'><input id='chk_{0}' name='chkDelete' class='CheckCB_1' type='checkbox' value='{0}' />" +
                      "<span class='cbx-ui' aria-hidden='true' style='cursor:pointer'></span></label></td>", id);

                    sb.Append("<td><label class='toggle-switch'>");
                    sb.AppendFormat("<input type='checkbox' class='status-toggle' data-id='{0}' {1} onchange=\"updateStatus(this)\" />",
                                    id, status ? "checked" : "");
                    sb.Append("<span class='slider'></span></label></td>");

                    sb.AppendFormat("<td>{0}</td>", code);
                    sb.AppendFormat("<td> <a class='btn_edit' id='{0}' style='cursor:pointer'>{1}</a></td>", id, name);
                    sb.AppendFormat("<td>{0}</td>", departmet);
                    sb.AppendFormat("<td>{0}</td>", sortOrder);
                    sb.AppendFormat("<td>{0}</td>", createDate);
                    sb.AppendFormat("<td>{0}</td>", updateDate);
                    sb.Append("</tr>");
                }
            }
            else
            {
                sb.Append("<tr><td colspan='7' style='text-align:center;'>No data found.</td></tr>");
            }
        }
        finally { db.DataReader_Dispose(); }


        ltrCategoryList.Text = sb.ToString();
        CreatePagination(page, totalPages);
    }



    #endregion



    #region Event search - delete

    protected void Search_Click(object sender, EventArgs e)
    {
        //BindData();
        Response.Redirect(BuildUrl(1));
    }


    // Event for delete button after check notify in table
    protected void btnDeleteSelected_Click(object sender, EventArgs e)
    {

        // Lấy danh sách ID các danh mục được chọn để xóa
        var selectedIds = Request.Form.GetValues("chkDelete");
        if (selectedIds == null || selectedIds.Length == 0)
        {
            tools.HtmEnd("請選擇要刪除的項目。(Please select items to delete.)", 1, "");
            return;
        }

        // === BƯỚC 1: KIỂM TRA RÀNG BUỘC TRƯỚC KHI XÓA ===
        DB_Action dbCheck = new DB_Action();
        var checkParams = new Dictionary<string, string>();
        var checkSqlBuilder = new StringBuilder(@"
        SELECT DISTINCT C.NotifyCategory_Name
        FROM dk_Notify N
        INNER JOIN dk_NotifyCategory C ON N.Notify_CategoryCode = C.NotifyCategory_Code
        WHERE C.NotifyCategory_ID IN (");

        for (int i = 0; i < selectedIds.Length; i++)
        {
            if (i > 0) checkSqlBuilder.Append(",");
            string p = "@id" + i;
            checkSqlBuilder.Append(p);
            dbCheck.Paramet_cm.Add(p, selectedIds[i]);
        }
        checkSqlBuilder.Append(")");

        dbCheck.SQL_command = checkSqlBuilder.ToString();

        // Đọc kết quả kiểm tra
        SqlDataReader reader = dbCheck.DataReaderDB_parameters(dbCheck.SQL_command, dbCheck.Paramet_cm);
        var inUseCategories = new List<string>();
        while (reader.Read())
        {
            inUseCategories.Add(reader["NotifyCategory_Name"].ToString());
        }
        reader.Close();

        // Nếu có danh mục đang được sử dụng, báo lỗi và dừng lại
        if (inUseCategories.Count > 0)
        {
            //string inUseNames = string.Join(", ", inUseCategories.Select(name => "'" + name + "'"));
            ////string errorMessage = $"無法刪除，以下分類仍在使用中：{inUseNames}。<br/>(Cannot delete, the following categories are still in use: {inUseNames}.)";
            ////tools.HtmEnd(errorMessage, 1, "");
            //tools.HtmEnd("無法刪除，以下分類仍在使用中：" + inUseNames , 1, "");

            //return;

            // 1. Tạo chuỗi tên như cũ
            string inUseNames = string.Join(", ", inUseCategories.Select(name => "'" + name + "'"));

            // 2. "Thoát" các ký tự đặc biệt để an toàn cho JavaScript
            string safeInUseNames = inUseNames.Replace("'", "\\'");

            // 3. Xây dựng thông báo cuối cùng
            string errorMessage = "無法刪除，以下分類仍在使用中：" + safeInUseNames;

            // 4. Gọi hàm tool.HtmEnd với chuỗi đã được làm sạch
            tools.HtmEnd(errorMessage, 1, ""); // Hoặc Response.Redirect... nếu bạn không muốn trang trống
            return;
        }

        // === BƯỚC 2: THỰC HIỆN XÓA NẾU KIỂM TRA THÀNH CÔNG ===
        DB_Action dbDelete = new DB_Action();
        var deleteSqlBuilder = new StringBuilder("DELETE FROM dk_NotifyCategory WHERE NotifyCategory_ID IN (");
        for (int i = 0; i < selectedIds.Length; i++)
        {
            if (i > 0) deleteSqlBuilder.Append(",");
            string p = "@id" + i;
            deleteSqlBuilder.Append(p);
            dbDelete.Paramet_cm.Add(p, selectedIds[i]);
        }
        deleteSqlBuilder.Append(");");

        dbDelete.SQL_command = deleteSqlBuilder.ToString();
        string deleteResult = dbDelete.DataReaderUpdateAction_Parameter(dbDelete.SQL_command, dbDelete.Paramet_cm, 4);

        int affectedRows;
        if (int.TryParse(deleteResult, out affectedRows) && affectedRows > 0)
        {
            string lang = Request.Cookies["lang"]?.Value ?? "en";
            string msg;
            switch (lang)
            {
                case "zh":
                    msg = "刪除成功。";
                    break;
                case "vi":
                    msg = "Xóa thành công";
                    break;
                default:
                    msg = "Delete successful";
                    break;
            }
            tools.HtmEnd(msg, 2, "NotifyCategory.aspx");
        }
        else
        {
            tools.HtmEnd("刪除失敗。(Delete failed.)", 1, "");
        }

        // Tải lại dữ liệu sau khi xóa (hoặc sau khi báo lỗi để người dùng bỏ chọn)
        BindData();
    }



    #endregion



    // HÀM MỚI ĐỂ CẬP NHẬT TRẠNG THÁI QUA AJAX > Switch check
    // Update Status iswork of notify
    [WebMethod]
    public static string UpdateCategoryStatus(string categoryId, bool newStatus)
    {
        // 1. Kiểm tra quyền hạn (Giả sử action 3 là "Sửa")
        //ck cks = new ck();
        //Set_Cookies setCookies = new Set_Cookies();
        //string account = setCookies.GetFromCookie("LoginUser", "Account");

        // Bạn cần thay thế "NotifyCategory_List.aspx" bằng tên menu đúng nếu cần
        //if (!cks.ck_Permissions(account, "NotifyCategory_List.aspx", 3))
        //{
        //    return "NoPermission"; // Trả về mã lỗi không có quyền
        //}

        try
        {
            // 2. Cập nhật vào Database
            DB_Action d1 = new DB_Action();
            string sql = "UPDATE dk_NotifyCategory SET NotifyCategory_Status = @Status WHERE NotifyCategory_ID = @ID";

            d1.SQL_command = sql;
            d1.Paramet_cm.Clear();
            d1.Paramet_cm.Add("@Status", (newStatus ? 1 : 0).ToString());
            d1.Paramet_cm.Add("@ID", categoryId);

            // Dùng action = 3 cho việc "Sửa"
            string updateResult = d1.DataReaderUpdateAction_Parameter(d1.SQL_command, d1.Paramet_cm, 3);

            int affectedRows;
            if (int.TryParse(updateResult, out affectedRows) && affectedRows > 0)
            {
                return "Success"; // Thành công
            }
            else
            {
                return "Error: Update failed."; // Lỗi
            }
        }
        catch (Exception ex)
        {
            return "Error: " + ex.Message;
        }
    }


}
