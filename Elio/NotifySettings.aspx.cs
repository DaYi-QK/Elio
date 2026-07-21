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

public partial class NotifySettings : System.Web.UI.Page
{
    tool tool = new tool();
    ck check = new ck();

    int totalRecords = 0;
    int totalPages = 0;
    string af_Account = "";

    protected void Page_Load(object sender, EventArgs e)
    {
        // Phải gọi BindNotifications ở mỗi lần tải trang để xử lý postback từ các control
        //BindNotifications();

        GetAccountFromCookie();

        if (!IsPostBack)
        {
            // load dropdown category
            LoadCategories();

            // restore pageSize
            var ps = Request.QueryString["pageSize"];
            if (!string.IsNullOrEmpty(ps) && ddlPageSize.Items.FindByValue(ps) != null)
            {
                ddlPageSize.ClearSelection();
                ddlPageSize.Items.FindByValue(ps).Selected = true;
                // hoặc đơn giản: ddlPageSize.SelectedValue = ps;
            }

            // restore category
            var cat = Request.QueryString["category"];
            if (!string.IsNullOrEmpty(cat) && ddlCategory.Items.FindByValue(cat) != null)
                ddlCategory.SelectedValue = cat;

            // --- restore filter ---
            var status = Request.QueryString["status"];
            if (!string.IsNullOrEmpty(status) && ddlStatusFilter.Items.FindByValue(status) != null)
            {
                //ddlStatusFilter.ClearSelection();
                //ddlStatusFilter.Items.FindByValue(status).Selected = true;
                ddlStatusFilter.SelectedValue = status;
            }



            var kw = Request.QueryString["kw"];
            if (!string.IsNullOrEmpty(kw)) txtKeyword.Text = kw;

            BindNotifications();
        }

    }

    #region Global Function
    // get account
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

    // Check permission -> current not in use
    private bool CheckUserPermission(string account)
    {
        // QUAN TRỌNG: Nơi định nghĩa quyền.
        // Dù chúng ta đang ở trang review, nhưng quyền được set trên trang danh sách (Menu_id = 95).
        string permissionPage = "NotifySettings.aspx"; // change page phù hợp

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


    // Hàm ShowAlert và ShowAlertAndRedirect giữ nguyên như cũ
    private void ShowAlert(string message)
    {
        string cleanMessage = message.Replace("'", "\\'").Replace("\r\n", "\\n").Replace("\n", "\\n");
        string script = $"alert('{cleanMessage}');";
        Page.ClientScript.RegisterStartupScript(this.GetType(), "alert", script, true);
    }

    private void ShowAlertAndRedirect(string message, string redirectUrl)
    {

        string appendStr = ConfigurationManager.AppSettings["appendStr"] ?? "";
        if (!string.IsNullOrEmpty(appendStr))
        {
            // Chuẩn hóa appendStr: bỏ dấu "/" đầu và cuối
            appendStr = appendStr.Trim('/');

            string prependPath = "/" + appendStr;

            // Nếu redirectUrl KHÔNG chứa /bpm ở đầu thì tự thêm vào
            if (!redirectUrl.StartsWith(prependPath, StringComparison.OrdinalIgnoreCase))
            {
                // Ghép vào và loại bỏ khả năng bị "//"
                redirectUrl = prependPath + "/" + redirectUrl.TrimStart('/');
            }
        }

        string cleanMessage = message.Replace("'", "\\'").Replace("\r\n", "\\n").Replace("\n", "\\n");
        string script = $"alert('{cleanMessage}'); window.location.href = '{redirectUrl}';";
        Page.ClientScript.RegisterStartupScript(this.GetType(), "alertAndRedirect", script, true);
    }

    // change language status of notify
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

    #region Load data | Filter

    // Load category
    private void LoadCategories()
    {
        // TODO: nếu bạn đổi tên bảng/field thì chỉ sửa câu SQL bên dưới
        const string sql = @"
        SELECT NotifyCategory_Code, NotifyCategory_Name
        FROM dbo.dk_NotifyCategory WITH (NOLOCK)
        ORDER BY NotifyCategory_Name";

        DB_Action db = new DB_Action();
        db.SQL_command = sql;

        ddlCategory.Items.Clear();
        ddlCategory.Items.Add(new ListItem("全部分類", "")); // value rỗng = không lọc

        db.DB_dr = db.DataReaderDB_parameters(db.SQL_command, db.Paramet_cm);
        while (db.DB_dr.Read())
        {
            string code = db.DB_dr["NotifyCategory_Code"].ToString();
            string name = db.DB_dr["NotifyCategory_Name"].ToString();
            ddlCategory.Items.Add(new ListItem($"{name} ({code})", code));
        }
        db.DataReader_Dispose();
    }

    // by category
    protected void CategoryChanged(object sender, EventArgs e)
    {
        //var uri = new UriBuilder(Request.Url);
        //var q = System.Web.HttpUtility.ParseQueryString(uri.Query);
        var q = HttpUtility.ParseQueryString(Request.Url.Query);

        q["page"] = "1";
        q["pageSize"] = ddlPageSize.SelectedValue;
        // giữ sort hiện tại (chuẩn mới)
        if (!string.IsNullOrEmpty(Request.QueryString["sort"]))
            q["sort"] = Request.QueryString["sort"];
        else
            q.Remove("sort");

        if (!string.IsNullOrEmpty(Request.QueryString["dir"]))
            q["dir"] = Request.QueryString["dir"];
        else
            q.Remove("dir");


        // giữ category mới chọn
        if (!string.IsNullOrEmpty(ddlCategory.SelectedValue))
            q["category"] = ddlCategory.SelectedValue;
        else
            q.Remove("category");

        // giữ keyword hiện tại
        if (!string.IsNullOrWhiteSpace(txtKeyword.Text))
            q["kw"] = txtKeyword.Text.Trim();
        else
            q.Remove("kw");

        //uri.Query = q.ToString();
        //Response.Redirect(uri.Path + "?" + uri.Query.TrimStart('?'), false);
        string correctUrl = BuildCorrectUrl(q);

        // --- Redirect đến URL mới ---
        Response.Redirect(correctUrl, false);
    }

    // by iswork
    protected void CategoryStatusChanged(object sender, EventArgs e)
    {
        //var uri = new UriBuilder(Request.Url);
        //var q = System.Web.HttpUtility.ParseQueryString(uri.Query);
        var q = System.Web.HttpUtility.ParseQueryString(Request.Url.Query);

        q["page"] = "1";
        q["pageSize"] = ddlPageSize.SelectedValue;
        // giữ sort hiện tại (chuẩn mới)
        if (!string.IsNullOrEmpty(Request.QueryString["sort"]))
            q["sort"] = Request.QueryString["sort"];
        else
            q.Remove("sort");

        if (!string.IsNullOrEmpty(Request.QueryString["dir"]))
            q["dir"] = Request.QueryString["dir"];
        else
            q.Remove("dir");


        // giữ category
        if (!string.IsNullOrEmpty(ddlCategory.SelectedValue))
            q["category"] = ddlCategory.SelectedValue;
        else
            q.Remove("category");

        // giữ status
        if (!string.IsNullOrEmpty(ddlStatusFilter.SelectedValue) && ddlStatusFilter.SelectedValue != "All")
            q["status"] = ddlStatusFilter.SelectedValue;
        else
            q.Remove("status");

        // giữ keyword
        if (!string.IsNullOrWhiteSpace(txtKeyword.Text))
            q["kw"] = txtKeyword.Text.Trim();
        else
            q.Remove("kw");

        //uri.Query = q.ToString();
        //Response.Redirect(uri.Path + "?" + uri.Query.TrimStart('?'), false);
        string correctUrl = BuildCorrectUrl(q);

        // --- Redirect đến URL mới ---
        Response.Redirect(correctUrl, false);
    }

    // Load notification list
    private void BindNotifications()
    {
        int pageSize = Convert.ToInt32(ddlPageSize.SelectedValue);
        int pageIndex = 1;
        if (!string.IsNullOrEmpty(Request.QueryString["page"]))
        {
            int.TryParse(Request.QueryString["page"], out pageIndex);
        }
        if (pageIndex < 1) pageIndex = 1;

        //string statusFilter = ddlStatusFilter.SelectedValue;
        string keyword = txtKeyword.Text.Trim();

        // --- SORT (theo chuẩn NotifyCategory) ---
        string sort = Request.QueryString["sort"] ?? "";
        string dir = Request.QueryString["dir"] ?? "desc";

        // chỉ cho phép ASC / DESC
        dir = dir.ToLower() == "asc" ? "ASC" : "DESC";


        // --- BƯỚC 1: Xây dựng whereClause và dbCounter cho việc đếm tổng số bản ghi ---
        string whereClause = "";
        DB_Action dbCounter = new DB_Action();
        dbCounter.Paramet_cm.Clear();

        if (!string.IsNullOrEmpty(ddlCategory.SelectedValue))
        {
            whereClause += " AND N.Notify_CategoryCode = @CategoryCode ";
            dbCounter.Paramet_cm.Add("@CategoryCode", ddlCategory.SelectedValue);
        }

        // Status
        if (ddlStatusFilter.SelectedValue != "All")
        {
            whereClause += " AND N.Notify_IsPublished = @IsPublished ";
            dbCounter.Paramet_cm.Add("@IsPublished",
                ddlStatusFilter.SelectedValue == "Published" ? "1" : "0");
        }

        if (!string.IsNullOrEmpty(keyword))
        {
            // tìm theo Title, Name, Code và chuỗi hiển thị "Name (Code)"
            whereClause += " AND N.Notify_Title LIKE @kwTitle ";
            dbCounter.Paramet_cm.Add("@kwTitle", "%" + keyword + "%");
        }


        string countSql = string.Format(@"
        SELECT COUNT(N.Notify_ID) 
        FROM dbo.dk_Notify N 
        INNER JOIN dbo.dk_NotifyCategory AS C ON N.Notify_CategoryCode = C.NotifyCategory_Code 
        WHERE 1=1 {0}", whereClause);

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

        if (!string.IsNullOrEmpty(ddlCategory.SelectedValue))
            dbSelect.Paramet_cm.Add("@CategoryCode", ddlCategory.SelectedValue);


        if (ddlStatusFilter.SelectedValue != "All")
            dbSelect.Paramet_cm.Add("@IsPublished",
                ddlStatusFilter.SelectedValue == "Published" ? "1" : "0");


        if (!string.IsNullOrEmpty(keyword))
        {
            dbSelect.Paramet_cm.Add("@kwTitle", "%" + keyword + "%");
        }

        // --- SỬA LỖI 1: Xây dựng mệnh đề ORDER BY động và đưa vào bên trong CTE ---
        string orderByColumn = "N.Notify_CreatedDate"; // default

        switch (sort)
        {
            case "ispublished":
                orderByColumn = "N.Notify_IsPublished";
                break;
            case "category":
                orderByColumn = "C.NotifyCategory_Name";
                break;
            case "title":
                orderByColumn = "N.Notify_Title";
                break;
            case "reviewstatus":
                orderByColumn = "N.Notify_ReviewStatus";
                break;
            case "publishdate":
                orderByColumn = "N.Notify_PublishDate";
                break;
            case "createdate":
                orderByColumn = "N.Notify_CreatedDate";
                break;
        }


        //string orderByDirection = (sortDirection.ToLower() == "asc" ? "ASC" : "DESC");

        string selectSql = string.Format(@"
    WITH PagedResults AS (
        SELECT 
            N.Notify_ID, N.Notify_Title, N.Notify_ReviewStatus, N.Notify_IsPublished, 
            N.Notify_PublishDate, N.Notify_CreatedDate,
            (C.NotifyCategory_Name + ' (' + C.NotifyCategory_Code + ')') AS CategoryDisplayText,
            ROW_NUMBER() OVER (ORDER BY {1} {2}) AS RowNum -- Áp dụng sắp xếp động ở đây
        FROM dbo.dk_Notify AS N
        INNER JOIN dbo.dk_NotifyCategory AS C ON N.Notify_CategoryCode = C.NotifyCategory_Code
        WHERE 1=1 {0}
    )
    SELECT * FROM PagedResults WHERE RowNum BETWEEN @StartRow AND @EndRow",
        whereClause, orderByColumn, dir); // Truyền 3 tham số vào string.Format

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

        RenderPagination(pageIndex);
    }

    #endregion

    #region Build url | Pagination | Pagesize

    private string BuildCorrectUrl(System.Collections.Specialized.NameValueCollection qs)
    {
        // ⭐ 1) Lấy scheme thực (Cloudflare ưu tiên CF-Visitor)
        string scheme = null;

        string cfVisitor = Request.Headers["CF-Visitor"];
        if (!string.IsNullOrEmpty(cfVisitor))
        {
            // CF-Visitor: {"scheme":"https"}
            if (cfVisitor.Contains("https"))
                scheme = "https";
            else
                scheme = "http";
        }

        // Nếu không phải CF → thử X-Forwarded-Proto
        if (scheme == null)
            scheme = Request.Headers["X-Forwarded-Proto"];

        // Nếu vẫn null → dùng Request.Url.Scheme
        if (string.IsNullOrEmpty(scheme))
            scheme = Request.IsSecureConnection ? "https" : "http";

        // ⭐ 2) Lấy host thực
        string host =
            Request.Headers["X-Forwarded-Host"] ??
            Request.Headers["Host"] ??
            Request.Url.Authority;

        // ⭐ 3) Lấy prefix thư mục (appendStr = "bpm")
        string prefix = System.Configuration.ConfigurationManager.AppSettings["appendStr"];
        prefix = string.IsNullOrEmpty(prefix) ? "/" : "/" + prefix.Trim('/') + "/";

        // ⭐ 4) Lấy tên file
        string page = System.IO.Path.GetFileName(Request.Path);

        // ⭐ 5) Build query string
        string qsText = qs.ToString();

        return $"{scheme}://{host}{prefix}{page}?{qsText}";
    }


    private void RenderPagination(int pageIndex)
    {
        if (totalPages <= 0) { ltrPagination.Text = ""; return; }

        var sb = new System.Text.StringBuilder();

        string BuildUrl(int page)
        {
            //var uri = new UriBuilder(Request.Url);
            //var q = System.Web.HttpUtility.ParseQueryString(uri.Query);

            // Lấy query string từ request gốc
            var q = System.Web.HttpUtility.ParseQueryString(Request.Url.Query);

            q["page"] = page.ToString();
            q["pageSize"] = ddlPageSize.SelectedValue;

            // giữ sort hiện tại (chuẩn mới)
            if (!string.IsNullOrEmpty(Request.QueryString["sort"]))
                q["sort"] = Request.QueryString["sort"];
            else
                q.Remove("sort");

            if (!string.IsNullOrEmpty(Request.QueryString["dir"]))
                q["dir"] = Request.QueryString["dir"];
            else
                q.Remove("dir");


            // giữ filter/keyword (nếu có)
            //q["status"] = ddlStatusFilter.SelectedValue;
            if (!string.IsNullOrEmpty(ddlCategory.SelectedValue))
                q["category"] = ddlCategory.SelectedValue;
            else
                q.Remove("category");


            // status
            if (!string.IsNullOrEmpty(ddlStatusFilter.SelectedValue) && ddlStatusFilter.SelectedValue != "All")
                q["status"] = ddlStatusFilter.SelectedValue;
            else
                q.Remove("status");


            if (!string.IsNullOrWhiteSpace(txtKeyword.Text)) q["kw"] = txtKeyword.Text.Trim();
            else q.Remove("kw"); // tránh param rỗng

            //uri.Query = q.ToString();
            //return uri.Path + "?" + uri.Query.TrimStart('?');
            // --- Thay vì tự build, hãy gọi hàm helper ---
            return BuildCorrectUrl(q);
        }

        // Prev
        if (pageIndex > 1)
            sb.AppendFormat("<a href='{0}'>prev</a> ", BuildUrl(pageIndex - 1));

        // Pages 1..N (đơn giản)
        for (int i = 1; i <= totalPages; i++)
        {
            if (i == pageIndex) sb.AppendFormat("<span class='current'>{0}</span> ", i);
            else sb.AppendFormat("<a href='{0}'>{1}</a> ", BuildUrl(i), i);
        }

        // Next
        if (pageIndex < totalPages)
            sb.AppendFormat("<a href='{0}'>next »</a>", BuildUrl(pageIndex + 1));

        ltrPagination.Text = sb.ToString();
    }


    protected void PageSize_Changed(object sender, EventArgs e)
    {
        //var uri = new UriBuilder(Request.Url);
        //var q = System.Web.HttpUtility.ParseQueryString(uri.Query);
        // Lấy query string từ request hiện tại
        var q = System.Web.HttpUtility.ParseQueryString(Request.Url.Query);

        q["page"] = "1";
        q["pageSize"] = ddlPageSize.SelectedValue;

        if (!string.IsNullOrEmpty(ddlCategory.SelectedValue))
            q["category"] = ddlCategory.SelectedValue;
        else
            q.Remove("category");


        // status
        if (!string.IsNullOrEmpty(ddlStatusFilter.SelectedValue) && ddlStatusFilter.SelectedValue != "All")
            q["status"] = ddlStatusFilter.SelectedValue;
        else
            q.Remove("status");


        if (!string.IsNullOrWhiteSpace(txtKeyword.Text)) q["kw"] = txtKeyword.Text.Trim();
        else q.Remove("kw");

        //uri.Query = q.ToString();
        //Response.Redirect(uri.Path + "?" + uri.Query.TrimStart('?'), false);
        // --- Gọi hàm helper để tạo URL đúng ---
        string correctUrl = BuildCorrectUrl(q);

        // --- Redirect đến URL mới ---
        Response.Redirect(correctUrl, false);
    }

    #endregion

    #region Event button search & delete

    // button delete after checkbox row data in table
    protected void btnDeleteSelected_Click(object sender, EventArgs e)
    {
        //bool hasPermission = CheckUserPermission(af_Account);

        //// Nếu không có quyền, ẩn các control tương tác đi
        //if (!hasPermission)
        //{
        //    tool.HtmEnd("您沒有權限 - Don't have permissions", 2, "NotifyCategory.aspx");
        //}
        if (!check.ck_Permissions(af_Account, "NotifySettings.aspx", 4))
        {
            Response.Write("<script>alert('無權限！');</script>");
            return;
        }

        var selectedIds = Request.Form.GetValues("chkDelete");
        if (selectedIds == null || selectedIds.Length == 0)
        {
            ShowAlert("請選擇要刪除的項目。(Please select items to delete.)");
            return;
        }

        try
        {
            // === BƯỚC 1: XÓA LOG ===
            DB_Action dbDeleteLog = new DB_Action();
            var deleteLogSql = new StringBuilder("DELETE FROM dk_NotifyViewLog WHERE NotifyViewLog_NotifyID IN (");
            for (int i = 0; i < selectedIds.Length; i++)
            {
                if (i > 0) deleteLogSql.Append(",");
                string p = "@id_log_" + i; // Dùng tên tham số khác để tránh xung đột tiềm tàng
                deleteLogSql.Append(p);
                dbDeleteLog.Paramet_cm.Add(p, selectedIds[i]);
            }
            deleteLogSql.Append(");");

            dbDeleteLog.SQL_command = deleteLogSql.ToString();
            // Thực thi lệnh xóa log, không cần kiểm tra kết quả
            dbDeleteLog.DataReaderUpdateAction_Parameter(dbDeleteLog.SQL_command, dbDeleteLog.Paramet_cm, 4);

            // === BƯỚC 2: XÓA THÔNG BÁO ===
            DB_Action dbDeleteNotify = new DB_Action();
            var deleteNotifySql = new StringBuilder("DELETE FROM dk_Notify WHERE Notify_ID IN (");
            for (int i = 0; i < selectedIds.Length; i++)
            {
                if (i > 0) deleteNotifySql.Append(",");
                string p = "@id_notify_" + i; // Dùng tên tham số khác
                deleteNotifySql.Append(p);
                dbDeleteNotify.Paramet_cm.Add(p, selectedIds[i]);
            }
            deleteNotifySql.Append(");");

            dbDeleteNotify.SQL_command = deleteNotifySql.ToString();
            // Thực thi lệnh xóa thông báo, không cần kiểm tra kết quả
            dbDeleteNotify.DataReaderUpdateAction_Parameter(dbDeleteNotify.SQL_command, dbDeleteNotify.Paramet_cm, 4);

            // === BƯỚC 3: THÔNG BÁO THÀNH CÔNG VÀ LÀM MỚI ===
            // Nếu code chạy đến đây mà không có Exception, coi như đã thành công.
            ShowAlertAndRedirect("刪除成功。(Delete successful.)", Request.RawUrl);

        }
        catch (Exception ex)
        {
            // Nếu có lỗi ở bất kỳ bước nào, thông báo lỗi chi tiết
            ShowAlert("刪除時發生錯誤：" + ex.Message.Replace("'", "\\'"));
        }
    }

    protected void Search_Click(object sender, EventArgs e)
    {
        //var uri = new UriBuilder(Request.Url);
        //var q = System.Web.HttpUtility.ParseQueryString(uri.Query);

        // Lấy query string từ request hiện tại
        var q = System.Web.HttpUtility.ParseQueryString(Request.Url.Query);

        q["page"] = "1";
        q["pageSize"] = ddlPageSize.SelectedValue;
        q["sortBy"] = Request.QueryString["sortBy"] ?? "createdate";
        q["sortDirection"] = Request.QueryString["sortDirection"] ?? "desc";
        //q["status"] = ddlStatusFilter.SelectedValue;

        if (!string.IsNullOrEmpty(ddlCategory.SelectedValue))
            q["category"] = ddlCategory.SelectedValue;
        else
            q.Remove("category");

        // status
        if (!string.IsNullOrEmpty(ddlStatusFilter.SelectedValue) && ddlStatusFilter.SelectedValue != "All")
            q["status"] = ddlStatusFilter.SelectedValue;
        else
            q.Remove("status");


        if (!string.IsNullOrWhiteSpace(txtKeyword.Text))
            q["kw"] = txtKeyword.Text.Trim();
        else
            q.Remove("kw");

        //uri.Query = q.ToString();
        //Response.Redirect(uri.Path + "?" + uri.Query.TrimStart('?'), false);

        // --- Gọi hàm helper để tạo URL đúng ---
        string correctUrl = BuildCorrectUrl(q);

        // --- Redirect đến URL mới ---
        Response.Redirect(correctUrl, false);
    }


    #endregion





    // Update status is work of this notify
    [WebMethod]
    public static string UpdatePublishStatus(int notifyId, bool isPublished) // 
    {
        try
        {
            // 2. Cập nhật vào Database
            DB_Action d1 = new DB_Action();
            string sql = "UPDATE dbo.dk_Notify SET Notify_IsPublished = @IsPublished, Notify_ModifiedDate = GETDATE() WHERE Notify_ID = @NotifyID";

            d1.SQL_command = sql;
            d1.Paramet_cm.Clear();
            d1.Paramet_cm.Add("@IsPublished", (isPublished ? 1 : 0).ToString());
            d1.Paramet_cm.Add("@NotifyID", notifyId.ToString());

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