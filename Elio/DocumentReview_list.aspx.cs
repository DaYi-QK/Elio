using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class DocumentReview_list : System.Web.UI.Page
{
    // === 基本參數 ===
    //public int PageSize = 10;   // 預設每頁筆數
    //public int thisPage = 1;    // 預設頁碼
    protected  string af_Account = "";
    tool tools = new tool();
    ck cks = new ck();

    // ĐỌC GIÁ TRỊ TỪ WEB.CONFIG VÀ LƯU VÀO BIẾN NÀY
    private readonly string appRoot = ConfigurationManager.AppSettings["ApplicationRootPath"] ?? "/";
    private static readonly string WriteLog = ConfigurationManager.AppSettings["WriteLog"] ?? "0";

    protected void Page_Load(object sender, EventArgs e)
    {
        GetAccountFromCookie();
        if (!IsPostBack)
        {

            // PageSize mặc định
            if (string.IsNullOrEmpty(DropDownPageSize.SelectedValue))
                DropDownPageSize.SelectedValue = "10";

            //BindFilterMenus();   // đổ dropdown 分類
            RestoreFiltersFromQuery();   // <— đọc ?menu=&status=&q=&d1=&d2=&ps=
            LoadData(CurrentPage);
        }
    }


    #region Helper functions
    // Hàm ShowAlert và ShowAlertAndRedirect giữ nguyên như cũ
    private void ShowAlert(string message)
    {
        string cleanMessage = message.Replace("'", "\\'").Replace("\r\n", "\\n").Replace("\n", "\\n");
        string script = $"alert('{cleanMessage}');";
        Page.ClientScript.RegisterStartupScript(this.GetType(), "alert", script, true);
    }

    private void ShowAlertAndRedirect(string message, string redirectUrl)
    {
        string cleanMessage = message.Replace("'", "\\'").Replace("\r\n", "\\n").Replace("\n", "\\n");
        string script = $"alert('{cleanMessage}'); window.location.href = '{redirectUrl}';";
        Page.ClientScript.RegisterStartupScript(this.GetType(), "alertAndRedirect", script, true);
    }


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
            Response.Redirect("login.aspx");
        }
    }

    // Check account permission Review
    private bool CheckUserPermission(string account)
    {
        // QUAN TRỌNG: Nơi định nghĩa quyền.
        // Dù chúng ta đang ở trang review, nhưng quyền được set trên trang danh sách (Menu_id = 95).
        string permissionPage = "DocumentReview_list.aspx"; // change page phù hợp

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
        db.Paramet_cm.Add("@Account", af_Account);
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

    #endregion


    #region Page_Init, PageSize, CurrentPage, Pagination, BuildUrl, RestoreFiltersFromQuery
    /// <summary>
    /// Khởi tạo control không bị mất Items khi postback (bind dropdown menu mỗi request).
    /// </summary>
    protected void Page_Init(object sender, EventArgs e)
    {
        // BIND Ở ĐÂY MỖI REQUEST để postback vẫn giữ Items
        BindFilterMenus();

        if (!IsPostBack)
        {
            if (string.IsNullOrEmpty(DropDownPageSize.SelectedValue))
                DropDownPageSize.SelectedValue = "10";
        }
    }

    /// <summary>
    /// Trang hiện tại lấy từ querystring ?p=..., mặc định 1.
    /// </summary>
    private int CurrentPage
    {
        get
        {
            int p;
            return int.TryParse(Request.QueryString["p"], out p) && p > 0 ? p : 1;
        }
    }

    /// <summary>
    /// Kích thước trang lấy từ DropDownPageSize, mặc định 10.
    /// </summary>
    private int PageSize
    {
        get
        {
            int s;
            return int.TryParse(DropDownPageSize.SelectedValue, out s) && s > 0 ? s : 10;
        }
    }



    /// <summary>
    /// Tạo HTML phân trang dựa trên tổng dòng, kích thước trang và trang hiện tại; link được build qua BuildUrl().
    /// </summary>
    private void BuildPagination_ByUrl(int totalRows, int pageSize, int currentPage)
    {
        if (pageSize <= 0) pageSize = 10;
        int totalPages = (int)Math.Ceiling(totalRows / (double)pageSize);
        if (totalPages <= 1) { Lit_DocumentPage.Text = ""; return; }

        var sb = new StringBuilder();

        // Prev
        sb.AppendFormat("<li class='page-item {0}'><a class='page-link' href='{1}' aria-label='Previous'>&laquo;</a></li>",
            currentPage <= 1 ? "disabled" : "",
            currentPage <= 1 ? "#" : BuildUrl(currentPage - 1));

        // Window ±2
        int start = Math.Max(1, currentPage - 2);
        int end = Math.Min(totalPages, currentPage + 2);
        for (int i = start; i <= end; i++)
        {
            sb.AppendFormat("<li class='page-item {0}'><a class='page-link' href='{1}'>{2}</a></li>",
                i == currentPage ? "active" : "",
                BuildUrl(i),
                i);
        }

        // Next
        sb.AppendFormat("<li class='page-item {0}'><a class='page-link' href='{1}' aria-label='Next'>&raquo;</a></li>",
            currentPage >= totalPages ? "disabled" : "",
            currentPage >= totalPages ? "#" : BuildUrl(currentPage + 1));

        Lit_DocumentPage.Text = sb.ToString();
    }



    /// <summary>
    /// Đọc filter (menu/q/d1/d2/ps) từ querystring và gán lại vào control.
    /// </summary>
    private void RestoreFiltersFromQuery()
    {
        var qs = Request.QueryString;

        string menu = qs["menu"] ?? "";
        string type = qs["type"] ?? "";

        string status = qs["status"] ?? "";
        string q = qs["q"] ?? "";
        string d1 = qs["d1"] ?? "";
        string d2 = qs["d2"] ?? "";
        string ps = qs["ps"] ?? "";

        // set vào control (có kiểm tra tồn tại item)
        if (!string.IsNullOrEmpty(menu) && ddlFilterMenu.Items.FindByValue(menu) != null)
            ddlFilterMenu.SelectedValue = menu;

        // set vào control (có kiểm tra tồn tại item)
        if (!string.IsNullOrEmpty(type) && ddlFileType.Items.FindByValue(type) != null)
            ddlFileType.SelectedValue = type;

        //if (!string.IsNullOrEmpty(status) && rblStatus.Items.FindByValue(status) != null)
        //    rblStatus.SelectedValue = status;

        if (!string.IsNullOrEmpty(q)) txtKeyword.Text = q;
        if (!string.IsNullOrEmpty(d1)) txtStartDate.Text = d1;
        if (!string.IsNullOrEmpty(d2)) txtEndDate.Text = d2;

        if (!string.IsNullOrEmpty(ps) && DropDownPageSize.Items.FindByValue(ps) != null)
            DropDownPageSize.SelectedValue = ps;
    }



    private string BuildUrl(int page)
    {
        var qs = System.Web.HttpUtility.ParseQueryString(string.Empty);

        qs["p"] = page.ToString();
        qs["ps"] = DropDownPageSize.SelectedValue;

        if (!string.IsNullOrEmpty(ddlFilterMenu.SelectedValue))
            qs["menu"] = ddlFilterMenu.SelectedValue;

        if (!string.IsNullOrEmpty(ddlFileType.SelectedValue))
            qs["type"] = ddlFileType.SelectedValue;

        if (!string.IsNullOrEmpty(txtKeyword.Text))
            qs["q"] = txtKeyword.Text.Trim();

        if (!string.IsNullOrEmpty(txtStartDate.Text))
            qs["d1"] = txtStartDate.Text.Trim();

        if (!string.IsNullOrEmpty(txtEndDate.Text))
            qs["d2"] = txtEndDate.Text.Trim();

        // ⛳ chuyển sang hàm BuildCorrectUrl chuẩn
        return BuildCorrectUrl(qs);
    }

    private string BuildCorrectUrl(System.Collections.Specialized.NameValueCollection qs)
    {
        // 1️⃣ Lấy host thật qua proxy (Cloudflare / Nginx / Docker)
        string host =
            Request.Headers["X-Forwarded-Host"] ??
            Request.Headers["Host"] ??
            Request.Url.Authority;

        // 2️⃣ Lấy scheme thật
        //string scheme =
        //    Request.Headers["X-Forwarded-Proto"] ??
        //    (Request.IsSecureConnection ? "https" : "http");
        // Fix: luôn dùng https nếu host không phải localhost
        string scheme;
        if (host.StartsWith("localhost", StringComparison.OrdinalIgnoreCase) ||
            host.StartsWith("127.0.0.1"))
        {
            scheme = "http"; // localhost thì dùng http
        }
        else
        {
            scheme = "https"; // production luôn dùng https
        }

        // 3️⃣ appendStr = “bpm” → tạo prefix
        string prefix = ConfigurationManager.AppSettings["appendStr"];
        prefix = string.IsNullOrEmpty(prefix) ? "/" : "/" + prefix.Trim('/') + "/";

        // 4️⃣ Lấy tên file hiện tại
        string pageName = System.IO.Path.GetFileName(Request.Path);

        // 5️⃣ Ghép QueryString
        string qsText = qs.ToString();

        return $"{scheme}://{host}{prefix}{pageName}?{qsText}";
    }


    #endregion


    #region Bind Data
    /// <summary>
    /// Đổ dropdown 篩選的分類：lấy những menu có tài liệu (distinct) AND EXISTS (SELECT 1 FROM dk_Doc d WHERE d.Doc_MenuId = m.Menu_id)
    /// </summary>
    private void BindFilterMenus()
    {
        //ddlFilterMenu.Items.Clear();
        //ddlFilterMenu.Items.Add(new ListItem("全部", ""));

        string sql = @"
                    SELECT m.Menu_id, m.Menu_Name
                    FROM dk_Menu m
                    WHERE m.Menu_IsWork = 1 and m.Menu_ParentId=72
                      
                    ORDER BY m.Menu_Ord, m.Menu_id;";

        DB_Action d1 = new DB_Action();
        d1.SQL_command = sql;
        d1.Paramet_cm.Clear();
        d1.DB_dr = d1.DataReaderDB_parameters(d1.SQL_command, d1.Paramet_cm);

        while (d1.DB_dr.Read())
        {
            //ddlFilterMenu.Items.Add(
            //    new ListItem(
            //        d1.DB_dr["Menu_Name"].ToString(),
            //        d1.DB_dr["Menu_id"].ToString()
            //    )
            //);

            string menuId = d1.DB_dr["Menu_id"].ToString();
            string menuName = d1.DB_dr["Menu_Name"].ToString();

            ListItem item = new ListItem(menuName, menuId);

            // Tự động tạo i18n key theo quy ước: menu_<id>
            // Hoặc: menu_<tên_không_dấu>
            item.Attributes.Add("data-i18n", "menu_" + menuId);
            // Hoặc dùng tên: item.Attributes.Add("data-i18n", "menu_" + ConvertToSlug(menuName));

            ddlFilterMenu.Items.Add(item);
        }
        d1.DataReader_Dispose();
    }

    /// <summary>
    /// Truy vấn dữ liệu theo filter + phân trang (COUNT + trang con), bind vào Repeater, và dựng phân trang.
    /// </summary>
    private void LoadData(int page)
    {
        string fMenu = (ddlFilterMenu.SelectedValue ?? "").Trim();   
        string keyword = (txtKeyword.Text ?? "").Trim();
        string d1Str = (txtStartDate.Text ?? "").Trim();             // yyyy-MM-dd
        string d2Str = (txtEndDate.Text ?? "").Trim();               // yyyy-MM-dd

        string ftype = (ddlFileType.SelectedValue ?? "").Trim();

        int rowStart = (page - 1) * PageSize + 1;
        int rowEnd = page * PageSize;


        bool hasPermission = CheckUserPermission(af_Account);
        string extrawhere1 = "";
        string extrawhere = "";

        // if dont have permission, only see their own pending and returned documents
        if (!hasPermission)
        {
            extrawhere1 = "AND d.Doc_CreatedBy = @account AND d.Doc_Status IN (1, 3)";
            extrawhere = "AND d.Doc_CreatedBy = @account AND d.Doc_Status IN (1, 3)";
        }
        else // if have permission, just see all pending documents
        {
            extrawhere1 = "AND d.Doc_Status = 1";
            extrawhere = "AND d.Doc_Status = 1";
        }


        // ----------- COUNT -----------
        string sqlCount = $@"
SELECT COUNT(1) AS Cnt
FROM dk_Doc d
JOIN dk_DocVersion v ON v.DocVersion_DocID = d.Doc_ID AND v.DocVersion_IsCurrent = 1
JOIN dk_Menu m ON m.Menu_id = d.Doc_MenuId
JOIN BASUSR u ON u.USR011 = v.DocVersion_UploadedBy
WHERE 1=1
  {extrawhere1}
  AND (@MenuId = '' OR d.Doc_MenuId = @MenuId)
  AND (@Doc_Ext = '' OR d.Doc_Ext = @Doc_Ext)
  AND (@Keyword = '' 
        OR LOWER(d.Doc_FileName) LIKE N'%' + LOWER(@Keyword) + N'%' 
        OR LOWER(d.Doc_Title)    LIKE N'%' + LOWER(@Keyword) + N'%' 
        OR LOWER(u.USR002)       LIKE N'%' + LOWER(@Keyword) + N'%' 
        OR LOWER(v.DocVersion_UploadedBy) LIKE N'%' + LOWER(@Keyword) + N'%'
      )  
  AND (@DateStart = '' OR v.DocVersion_UploadedAt >= CONVERT(datetime2, @DateStart, 120))
  AND (@DateEnd   = '' OR v.DocVersion_UploadedAt <  DATEADD(day, 1, CONVERT(datetime2, @DateEnd, 120)))
  ;";

        int totalRows = 0;
        DB_Action dc = new DB_Action();
        dc.SQL_command = sqlCount;
        dc.Paramet_cm.Clear();
        dc.Paramet_cm.Add("@account", af_Account);
        dc.Paramet_cm.Add("@MenuId", fMenu);
        dc.Paramet_cm.Add("@Doc_Ext", ftype);
        dc.Paramet_cm.Add("@Keyword", keyword);
        dc.Paramet_cm.Add("@DateStart", d1Str);
        dc.Paramet_cm.Add("@DateEnd", d2Str);
        dc.DB_dr = dc.DataReaderDB_parameters(dc.SQL_command, dc.Paramet_cm);
        if (dc.DB_dr.Read())
            int.TryParse(dc.DB_dr[0].ToString(), out totalRows);
        dc.DataReader_Dispose();

        // ----------- PAGE DATA -----------
        string sqlPage = $@"
WITH Q AS
(
  SELECT
      d.Doc_ID,
      d.Doc_FileName,
      d.Doc_Ext,
      d.Doc_Sort,
      d.Doc_Status,
      d.Doc_MenuId,
      m.Menu_Name,
      v.DocVersion_ID,
      v.DocVersion_UploadedAt,
      v.DocVersion_UploadedBy,
      CASE d.Doc_Status
           WHEN 1 THEN N'pending'
            WHEN 3 THEN N'return'
           ELSE N''
      END AS StatusText,
      CASE d.Doc_Status
           WHEN 1 THEN 'status-pending'
            WHEN 3 THEN 'status-rejected'
           ELSE ''
      END AS StatusCss,
      ROW_NUMBER() OVER (ORDER BY v.DocVersion_UploadedAt DESC, d.Doc_ID DESC) AS rn,
      u.USR002 as UploadedByName
  FROM dk_Doc d
  JOIN dk_DocVersion v ON v.DocVersion_DocID = d.Doc_ID AND v.DocVersion_IsCurrent = 1
  JOIN dk_Menu m ON m.Menu_id = d.Doc_MenuId
  JOIN BASUSR u ON u.USR011 = v.DocVersion_UploadedBy
  WHERE 1=1
    {extrawhere}
    AND (@Doc_Ext = '' OR d.Doc_Ext = @Doc_Ext)
    AND (@MenuId = '' OR d.Doc_MenuId = @MenuId)
    AND (@Keyword = '' 
      OR LOWER(d.Doc_FileName) LIKE N'%' + LOWER(@Keyword) + N'%' 
      OR LOWER(d.Doc_Title)    LIKE N'%' + LOWER(@Keyword) + N'%' 
      OR LOWER(u.USR002)       LIKE N'%' + LOWER(@Keyword) + N'%' 
      OR LOWER(v.DocVersion_UploadedBy) LIKE N'%' + LOWER(@Keyword) + N'%'
    )
    AND (@DateStart = '' OR v.DocVersion_UploadedAt >= CONVERT(datetime2, @DateStart, 120))
    AND (@DateEnd   = '' OR v.DocVersion_UploadedAt <  DATEADD(day, 1, CONVERT(datetime2, @DateEnd, 120)))
)
SELECT
    Doc_ID, Doc_FileName, Doc_Ext, Doc_Sort, Doc_Status,
    Menu_Name, DocVersion_ID, DocVersion_UploadedAt, DocVersion_UploadedBy,
    StatusText, StatusCss, UploadedByName, Doc_MenuId
FROM Q
WHERE rn BETWEEN @RowStart AND @RowEnd
ORDER BY rn;";

        DB_Action dp = new DB_Action();
        dp.SQL_command = sqlPage;
        dp.Paramet_cm.Clear();
        dp.Paramet_cm.Add("@account", af_Account);
        dp.Paramet_cm.Add("@MenuId", fMenu);
        dp.Paramet_cm.Add("@Doc_Ext", ftype);
        dp.Paramet_cm.Add("@Keyword", keyword);
        dp.Paramet_cm.Add("@DateStart", d1Str);
        dp.Paramet_cm.Add("@DateEnd", d2Str);
        dp.Paramet_cm.Add("@RowStart", rowStart.ToString());
        dp.Paramet_cm.Add("@RowEnd", rowEnd.ToString());

        var dt = new DataTable();
        dp.DB_dr = dp.DataReaderDB_parameters(dp.SQL_command, dp.Paramet_cm);
        dt.Load(dp.DB_dr);
        dp.DataReader_Dispose();

        // Bind
        phNoData.Visible = dt.Rows.Count == 0;
        rptDocs.DataSource = dt;
        rptDocs.DataBind();

        // Pagination
        BuildPagination_ByUrl(totalRows, PageSize, page);
    }

    #endregion


    #region Handle events Search, Delete, Getback
    /// <summary>
    /// Sự kiện tìm kiếm: giữ filter trên URL bằng cách redirect về trang 1.
    /// </summary>
    protected void Search(object sender, EventArgs e)
    {
        // 待補充
        //LoadData(1);
        Response.Redirect(BuildUrl(1));
    }


    /// <summary>
    /// Xóa các document được chọn (chỉ xóa những record Doc_Status = 1), có ghi log vào dk_DocRecord; kiểm tra quyền trước khi xóa.
    /// </summary>
    protected void btnDelete_Click(object sender, EventArgs e)
    {

        if (!cks.ck_Permissions(af_Account, "DocumentReview_list.aspx", 4))
        {
            Response.Write("<script>alert('無權限！');</script>");
            return;
        }

        var selectedIds = Request.Form.GetValues("chkDelete");
        //if (selectedIds == null || selectedIds.Length == 0)
        //{
        //    ShowAlert("請選擇要刪除的項目。(Please select items to delete.)");
        //    return;
        //}

        try
        {
            // === Chuẩn bị IN(...) với tham số @id_0,@id_1,... ===
            var pins = new List<string>();
            for (int i = 0; i < selectedIds.Length; i++)
            {
                pins.Add("@id_" + i);
            }
            string inClause = string.Join(",", pins);

            // === Kiểm tra trước: có bản ghi nào Doc_Status = 1 không? ===
            // Check existing Doc_Status = 1
            int eligibleCount = 0;
            {
                DB_Action dbCheck = new DB_Action();
                // add tham số BIGINT cho câu kiểm tra
                for (int i = 0; i < selectedIds.Length; i++)
                {
                    string p = "@id_" + i;
                    if (!long.TryParse(selectedIds[i], out var id))
                    {
                        ShowAlert("Doc_ID không hợp lệ: " + selectedIds[i]);
                        return;
                    }
                    dbCheck.Paramet_cm.Add(p, id.ToString());  // BIGINT: truyền long, không ToString()
                }

                string sqlCheck = "SELECT COUNT(*) FROM dk_Doc WHERE Doc_ID IN (" + inClause + ") AND ISNULL(Doc_Status,0) = 1;";
                using (var dr = dbCheck.DataReaderDB_parameters(sqlCheck, dbCheck.Paramet_cm))
                {
                    if (dr.Read())
                    {
                        eligibleCount = Convert.ToInt32(dr.GetValue(0));
                    }
                }
            }

            if (eligibleCount == 0)
            {
                string lanc = Request.Cookies["lang"]?.Value ?? "en";
                string msc;
                switch (lanc)
                {
                    case "zh":
                        msc = "沒有任何狀態為 1 的文件可刪除。";
                        break;
                    case "vi":
                        msc = "Không thể xóa bất kỳ tệp nào có trạng thái chờ.";
                        break;
                    default:
                        msc = "It is not possible to delete any files with a status is pending.";
                        break;
                }

                //ShowAlert("沒有任何狀態為 1 的文件可刪除。");
                ShowAlert(msc);

                return;
            }

            // === LOG + DELETE (only Doc_Status = 1) ===
            DB_Action db = new DB_Action();

            // Tham số id (BIGINT) cho batch delete
            for (int i = 0; i < selectedIds.Length; i++)
            {
                string p = "@id_" + i;
                if (!long.TryParse(selectedIds[i], out var id))
                {
                    ShowAlert("Doc_ID không hợp lệ: " + selectedIds[i]);
                    return;
                }
                db.Paramet_cm.Add(p, id.ToString());   // BIGINT
            }

            // Tham số chung
            db.Paramet_cm.Add("@actor", af_Account);

            var sb = new StringBuilder();
            sb.AppendLine("SET XACT_ABORT ON;");
            sb.AppendLine("BEGIN TRY");
            sb.AppendLine("    BEGIN TRAN;");

            // 2.0 Xác định những Doc đủ điều kiện xóa (Doc_Status = 1)
            sb.AppendLine("    DECLARE @ToDelete TABLE (Doc_ID BIGINT);");
            sb.AppendLine("    INSERT INTO @ToDelete (Doc_ID)");
            sb.AppendLine("    SELECT d.Doc_ID");
            sb.AppendLine("    FROM dk_Doc d");
            sb.AppendLine("    WHERE d.Doc_ID IN (" + inClause + ") AND ISNULL(d.Doc_Status, 0) = 1;");

            // 2.1 Insert action to dk_DocRecord
            sb.AppendLine(
                @"    INSERT INTO dk_DocRecord (
        DocRecord_DocID,
        DocRecord_MenuId,
        DocRecord_FileName,
        DocRecord_Sort,
        DocRecord_CreatedAt,
        DocRecord_CreatedBy,
        DocRecord_Status,
        DocRecord_VersionNo,
        DocRecord_Action,
        DocRecord_GroupID
    )
    SELECT
        d.Doc_ID,
        d.Doc_MenuId,
        d.Doc_FileName,
        ISNULL(d.Doc_Sort, 0),
        SYSDATETIME(),
        @actor,
        ISNULL(d.Doc_Status, 0),
        COALESCE(v.DocVersion_VersionNo, '0'),
        N'6',
        d.Doc_ParentID
    FROM dk_Doc d
    INNER JOIN @ToDelete t ON t.Doc_ID = d.Doc_ID
    OUTER APPLY (
        SELECT TOP (1) dv.DocVersion_VersionNo
        FROM dk_DocVersion dv
        WHERE dv.DocVersion_DocID = d.Doc_ID
        ORDER BY 
            CASE WHEN ISNULL(dv.DocVersion_IsCurrent, 0) = 1 THEN 0 ELSE 1 END,
            dv.DocVersion_ID DESC
    ) v;"
            );

            // 2.2 Delete table dk_DocVersion
            sb.AppendLine("    DELETE FROM dk_DocVersion WHERE DocVersion_DocID IN (SELECT Doc_ID FROM @ToDelete);");

            // 2.3 Delete table dk_Doc
            sb.AppendLine("    DELETE FROM dk_Doc WHERE Doc_ID IN (SELECT Doc_ID FROM @ToDelete);");

            sb.AppendLine("    COMMIT;");
            sb.AppendLine("END TRY");
            sb.AppendLine("BEGIN CATCH");
            sb.AppendLine("    IF @@TRANCOUNT > 0 ROLLBACK;");
            sb.AppendLine("    THROW;");
            sb.AppendLine("END CATCH;");

            db.SQL_command = sb.ToString();
            db.DataReaderUpdateAction_Parameter(db.SQL_command, db.Paramet_cm, 4);


            string lang = Request.Cookies["lang"]?.Value ?? "en";
            string msg;
            switch (lang)
            {
                case "zh":
                    msg = "刪除成功，共刪除 " + eligibleCount + " 筆。";
                    break;
                case "vi":
                    msg = "Xóa thành công，Tổng cộng " + eligibleCount + " tập tin";
                    break;
                default:
                    msg = "Delete Successed，Total " + eligibleCount + " files";
                    break;
            }

            // === BƯỚC 3: Alert and reload ===
            //ShowAlertAndRedirect("刪除成功，共刪除 " + eligibleCount + " 筆。", Request.RawUrl);
            //ShowAlertAndRedirect(msg, Request.RawUrl);
            tools.HtmEnd(msg, 2, "DocumentReview_list.aspx");
        }
        catch (Exception ex)
        {
            string lang = Request.Cookies["lang"]?.Value ?? "en";
            string msg;
            switch (lang)
            {
                case "zh":
                    msg = "刪除時發生錯誤";
                    break;
                case "vi":
                    msg = "Đã xảy ra lỗi trong quá trình xóa.";
                    break;
                default:
                    msg = "An error occurred during the deletion process.";
                    break;
            }
            // Nếu có lỗi ở bất kỳ bước nào, thông báo lỗi chi tiết
            ShowAlert(msg + ex.Message.Replace("'", "\\'"));
        }
    }




    // Handle update status of Doc -> getback file
    // when user click "抽單" -> this function will be called
    [WebMethod]
    public static string GetBackFile(string data)
    {
        try
        {
            // xử lý xem file đang ở trạng thái nào? đã duyệt chưa?
            DB_Action dB = new DB_Action();
            string sqlCheck = @"SELECT Doc_Status FROM dk_Doc WHERE Doc_ID = @docid";
            dB.SQL_command = sqlCheck;
            dB.Paramet_cm.Clear();
            dB.Paramet_cm.Add("@docid", data);
            dB.DB_dr = dB.DataReaderDB_parameters(dB.SQL_command, dB.Paramet_cm);
            int docStatus;
            if (dB.DB_dr.Read())
            {
                docStatus = Convert.ToInt32(dB.DB_dr["Doc_Status"]);
            }
            else
            {
                return "0"; // file không tồn tại
            }
            dB.DataReader_Dispose();
            if (docStatus != 1)
            {
                return "2"; // chỉ cho phép getback nếu file đang ở trạng thái pending (1)
            }
            // update record action of this file -> getback
            else
            {
                // Step 1: Lấy dòng mới nhất có Action = 0 theo docid
                DB_Action dbSelect = new DB_Action();
                string sqlSelect = @"SELECT TOP 1 
                        [DocRecord_ID],
                        [DocRecord_DocID],
                        [DocRecord_MenuId],
                        [DocRecord_FileName],
                        [DocRecord_Sort],
                        [DocRecord_CreatedAt],
                        [DocRecord_CreatedBy],
                        [DocRecord_Status],
                        [DocRecord_VersionNo],
                        [DocRecord_Action],
                        [DocRecord_GroupID]
                     FROM [dk_DocRecord]
                     WHERE DocRecord_DocID = @docid
                       AND DocRecord_Action = 0
                     ORDER BY DocRecord_CreatedAt DESC";
                dbSelect.SQL_command = sqlSelect;
                dbSelect.Paramet_cm.Clear();
                dbSelect.Paramet_cm.Add("@docid", data);
                //DataTable dt = dbSelect.DataReaderDB_parameters(dbSelect.SQL_command, dbSelect.Paramet_cm);
                var dt = new DataTable();
                dbSelect.DB_dr = dbSelect.DataReaderDB_parameters(dbSelect.SQL_command, dbSelect.Paramet_cm);
                dt.Load(dbSelect.DB_dr);
                dbSelect.DataReader_Dispose();

                if (dt != null && dt.Rows.Count > 0)
                {
                    DataRow row = dt.Rows[0];

                    // Step 2: Insert dòng mới, copy toàn bộ, chỉ đổi DocRecord_Action = 7
                    // DocRecord_ID không insert vì là IDENTITY tự tăng
                    DB_Action dbInsert = new DB_Action();
                    string sqlInsert = @"INSERT INTO [dk_DocRecord]
                            ([DocRecord_DocID],
                             [DocRecord_MenuId],
                             [DocRecord_FileName],
                             [DocRecord_Sort],
                             [DocRecord_CreatedAt],
                             [DocRecord_CreatedBy],
                             [DocRecord_Status],
                             [DocRecord_VersionNo],
                             [DocRecord_Action],
                             [DocRecord_GroupID])
                         VALUES
                            (@DocRecord_DocID,
                             @DocRecord_MenuId,
                             @DocRecord_FileName,
                             @DocRecord_Sort,
                             getdate(),
                             @DocRecord_CreatedBy,
                             @DocRecord_Status,
                             @DocRecord_VersionNo,
                             7,
                             @DocRecord_GroupID)";
                    dbInsert.SQL_command = sqlInsert;
                    dbInsert.Paramet_cm.Clear();
                    dbInsert.Paramet_cm.Add("@DocRecord_DocID", row["DocRecord_DocID"].ToString());
                    dbInsert.Paramet_cm.Add("@DocRecord_MenuId", row["DocRecord_MenuId"].ToString());
                    dbInsert.Paramet_cm.Add("@DocRecord_FileName", row["DocRecord_FileName"].ToString());
                    dbInsert.Paramet_cm.Add("@DocRecord_Sort", row["DocRecord_Sort"].ToString());
                    dbInsert.Paramet_cm.Add("@DocRecord_CreatedBy", row["DocRecord_CreatedBy"].ToString());
                    dbInsert.Paramet_cm.Add("@DocRecord_Status", row["DocRecord_Status"].ToString());
                    dbInsert.Paramet_cm.Add("@DocRecord_VersionNo", row["DocRecord_VersionNo"].ToString());
                    dbInsert.Paramet_cm.Add("@DocRecord_GroupID", row["DocRecord_GroupID"].ToString());
                    dbInsert.DataReaderUpdateAction_Parameter(dbInsert.SQL_command, dbInsert.Paramet_cm, 3);
                }

                // update status of this file > widthraw
                DB_Action db1 = new DB_Action();

                string sql1 = @"update dk_Doc set Doc_Status = 4 where Doc_ID = @docid";

                db1.SQL_command = sql1;
                db1.Paramet_cm.Clear();
                db1.Paramet_cm.Add("@docid", data);

                db1.DataReaderUpdateAction_Parameter(db1.SQL_command, db1.Paramet_cm, 3);

                return "1"; // return 1 is success
            }

        }
        catch (Exception ex)
        {
            // Write log into Dir /Logs/
            if (WriteLog == "1")
            {
                Logger.Write(ex.Message, "DocumentReview_list.aspx");
            }
            throw new Exception(ex.Message);
            //return;
        }
    }


    #endregion


    #region Modal return detail

    public class ReturnDetails
    {
        public string filename { get; set; }
        public string reviewer { get; set; }
        public string returnstatus { get; set; }
        public string content { get; set; }

    }

    [WebMethod]
    public static string GetReturnDetails(string docId)
    {
        var details = new ReturnDetails();

        DB_Action d1 = new DB_Action();
        d1.SQL_command = @"
            SELECT 
                d.Doc_FileName, 
                    CASE d.Doc_Status
                          WHEN 3 THEN N'return'
                         ELSE N''
                    END AS StatusText,
                e.DocVersion_Note, f.DocRecord_CreatedBy
            FROM dk_Doc d
            left join dk_DocVersion e on d.Doc_ID = e.DocVersion_DocID
            left join dk_DocRecord f on d.Doc_ID = f.DocRecord_DocID
            WHERE d.Doc_ID=@docid and f.DocRecord_Status = 3";
        d1.Paramet_cm.Add("@docid", docId);

        SqlDataReader r1 = null;
        try
        {
            r1 = d1.DataReaderDB_parameters(d1.SQL_command, d1.Paramet_cm);
            if (r1.Read())
            {
                details.filename = r1["Doc_FileName"].ToString();
                details.reviewer = r1["DocRecord_CreatedBy"].ToString();
                details.returnstatus = r1["StatusText"].ToString();
                details.content = r1["DocVersion_Note"].ToString();
            }
        }
        finally
        {
            if (r1 != null && !r1.IsClosed) r1.Close();
        }

        // Convert the object to a JSON string and return it.
        return new JavaScriptSerializer().Serialize(details);
    }
    #endregion


}
