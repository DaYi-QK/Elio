using DocumentFormat.OpenXml.Math;
using Newtonsoft.Json.Linq;
using PdfSharp.Drawing;
using PdfSharp.Pdf;
using PdfSharp.Pdf.IO;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Text;
using System.Web; // Đảm bảo có using này
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;
using UglyToad.PdfPig.Actions;

public partial class Manual_list : System.Web.UI.Page
{
    // Biến instance để giữ CateId
    public string CateId = "";
    string af_Account = ""; // save account from cookie to use in page

    // ĐỌC GIÁ TRỊ TỪ WEB.CONFIG VÀ LƯU VÀO BIẾN NÀY
    private readonly string appRoot = ConfigurationManager.AppSettings["ApplicationRootPath"] ?? "/";

    protected void Page_Load(object sender, EventArgs e)
    {
        GetAccountFromCookie();

        // === 1. Luôn lấy CateId từ QueryString ngay từ đầu Page_Load ===
        // Get "Cate" from Url to decide which data to be show in view
        if (Request.QueryString["Cate"] != null)
        {
            CateId = Request.QueryString["Cate"].ToString();
        }
        else
        {
            CateId = ""; // Nếu không có Cate trên URL, reset về rỗng
        }

        if (!IsPostBack)
        {
            // Lần tải trang đầu tiên // The first time page load > size page default is 10
            if (string.IsNullOrEmpty(DropDownPageSize.SelectedValue))
                DropDownPageSize.SelectedValue = "10";

            RestoreFiltersFromQuery(); // Phục hồi các giá trị filter từ URL > Ex: ?p=5&size=10
            LoadData(CurrentPage);     // Tải dữ liệu
        }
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
            // Nếu không có cookie, chuyển hướng về trang đăng nhập
            Response.Redirect("login.aspx");
        }
    }

    #region Load Data
    // This function to call data from DB with parameter is page
    private void LoadData(int page)
    {
        string keyword = (txtKeyword.Text ?? "").Trim();
        string d1Str = (txtStartDate.Text ?? "").Trim();
        string d2Str = (txtEndDate.Text ?? "").Trim();

        // CateId đã được lấy và lưu trong biến instance this.CateId ở Page_Load.
        // Chúng ta sử dụng nó ở đây để xây dựng điều kiện lọc.
        string menuFilter = this.CateId;
        string depart = (ddlDepartment.SelectedValue ??"").Trim();
        string ftype = (ddlFileType.SelectedValue ?? "").Trim();


        // lấy tài khoản hiện tại đang login
        string currentUserAccount = af_Account;

        // Reset các file đang bị kẹt trạng thái cập nhật quá 10 phút
        ResetExpiredUploadFlags();


        // Xây dựng điều kiện SQL bổ sung
        string extraCondition = "";
        if (!string.IsNullOrEmpty(menuFilter)) // Sử dụng menuFilter để quyết định thêm điều kiện Doc_Status
        {
            extraCondition = "AND d.Doc_Status = 2";
        }

        int rowStart = (page - 1) * PageSize + 1;
        int rowEnd = page * PageSize;

        // ----------- COUNT -----------
        string sqlCount = $@"
            SELECT COUNT(1) AS Cnt
            FROM dk_Doc d
            JOIN dk_DocVersion v ON v.DocVersion_DocID = d.Doc_ID AND v.DocVersion_IsCurrent = 1
            JOIN dk_Menu m ON m.Menu_id = d.Doc_MenuId
            JOIN BASUSR u ON u.USR011 = v.DocVersion_UploadedBy
            WHERE 1=1
              -- Điều kiện 1: Lọc theo CateId từ URL
              AND (@CateId = '' OR d.Doc_MenuId = @CateId)
              
              -- Điều kiện 2: Kiểm tra user có quyền xem file này không (thông qua JOIN)
              AND EXISTS (
                  SELECT 1 
                  FROM dk_UserRevFile urf 
                  JOIN BASUSR u ON urf.UserRevFile_UserID = u.USR001 
                  WHERE urf.UserRevFile_DocID = d.Doc_ID 
                    AND u.USR011 = @CurrentUserAccount 
              )
            
              -- Các điều kiện lọc phụ
              AND (@Department = '' OR u.USR005 = @Department)
              AND (@Doc_Ext = '' OR d.Doc_Ext = @Doc_Ext)
              --AND (@Keyword = '' OR d.Doc_FileName LIKE '%' + @Keyword + '%' OR d.Doc_Title LIKE '%' + @Keyword + '%')
              AND (@Keyword = '' 
                      OR LOWER(d.Doc_FileName) LIKE N'%' + LOWER(@Keyword) + N'%' 
                      OR LOWER(d.Doc_Title)    LIKE N'%' + LOWER(@Keyword) + N'%' 
                      OR LOWER(u.USR002)       LIKE N'%' + LOWER(@Keyword) + N'%' 
                      OR LOWER(v.DocVersion_UploadedBy) LIKE N'%' + LOWER(@Keyword) + N'%'
                    )  
              AND (@DateStart = '' OR v.DocVersion_UploadedAt >= CONVERT(datetime2, @DateStart, 120))
              AND (@DateEnd   = '' OR v.DocVersion_UploadedAt <  DATEADD(day, 1, CONVERT(datetime2, @DateEnd, 120)))
              {extraCondition}
            ;";

        int totalRows = 0;
        DB_Action dc = new DB_Action();
        dc.SQL_command = sqlCount;
        dc.Paramet_cm.Clear();
        dc.Paramet_cm.Add("@CateId", menuFilter); // Truyền giá trị CateId vào parameter
        dc.Paramet_cm.Add("@CurrentUserAccount", currentUserAccount);
        dc.Paramet_cm.Add("@Department", depart);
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
                  d.Doc_isUpload,
                  m.Menu_Name,
                  v.DocVersion_ID,
                  v.DocVersion_UploadedAt,
                  v.DocVersion_UploadedBy,
                  CASE d.Doc_Status
                       WHEN 1 THEN N'待審核'
                       WHEN 2 THEN N'已審核'
                       WHEN 3 THEN N'退回'
                       ELSE N''
                  END AS StatusText,
                  CASE d.Doc_Status
                       WHEN 1 THEN 'status-pending'
                       WHEN 2 THEN 'status-approved'
                       WHEN 3 THEN 'status-rejected'
                       ELSE ''
                  END AS StatusCss,
                  ROW_NUMBER() OVER (ORDER BY v.DocVersion_UploadedAt DESC, d.Doc_ID DESC) AS rn,
                  u.USR002 AS UploadedByName,
                  m.Menu_id
              FROM dk_Doc d
              JOIN dk_DocVersion v ON v.DocVersion_DocID = d.Doc_ID AND v.DocVersion_IsCurrent = 1
              JOIN dk_Menu m ON m.Menu_id = d.Doc_MenuId
              JOIN BASUSR u ON u.USR011 = v.DocVersion_UploadedBy
              WHERE 1=1
                -- Điều kiện 1: Lọc theo CateId từ URL
                AND (@CateId = '' OR d.Doc_MenuId = @CateId)
            
                -- Điều kiện 2: Kiểm tra user có quyền xem file này không (thông qua JOIN)
                AND EXISTS (
                    SELECT 1 
                    FROM dk_UserRevFile urf 
                    JOIN BASUSR u ON urf.UserRevFile_UserID = u.USR001 -- Giả sử join bằng USD001 (Employee ID)
                    WHERE urf.UserRevFile_DocID = d.Doc_ID 
                      AND u.USR011 = @CurrentUserAccount -- So sánh với tên account (USD002)
                )
                AND (@Department = '' OR u.USR005 = @Department)
                AND (@Doc_Ext = '' OR d.Doc_Ext = @Doc_Ext)
                --AND (@Keyword = '' OR d.Doc_FileName LIKE '%' + @Keyword + '%' OR d.Doc_Title LIKE '%' + @Keyword + '%')
                AND (@Keyword = '' 
                        OR LOWER(d.Doc_FileName) LIKE N'%' + LOWER(@Keyword) + N'%' 
                        OR LOWER(d.Doc_Title)    LIKE N'%' + LOWER(@Keyword) + N'%' 
                        OR LOWER(u.USR002)       LIKE N'%' + LOWER(@Keyword) + N'%' 
                        OR LOWER(v.DocVersion_UploadedBy) LIKE N'%' + LOWER(@Keyword) + N'%'
                      )  
                AND (@DateStart = '' OR v.DocVersion_UploadedAt >= CONVERT(datetime2, @DateStart, 120))
                AND (@DateEnd   = '' OR v.DocVersion_UploadedAt <  DATEADD(day, 1, CONVERT(datetime2, @DateEnd, 120)))
                {extraCondition}
            )
            SELECT
                Doc_ID, Doc_FileName, Doc_Sort, Doc_Status, Doc_isUpload, 
                Menu_Name, DocVersion_ID, DocVersion_UploadedAt, DocVersion_UploadedBy,
                StatusText, StatusCss, UploadedByName, Menu_id
            FROM Q
            WHERE rn BETWEEN @RowStart AND @RowEnd
            ORDER BY rn;";

        DB_Action dp = new DB_Action();
        dp.SQL_command = sqlPage;
        dp.Paramet_cm.Clear();
        dp.Paramet_cm.Add("@CateId", menuFilter); // Truyền giá trị CateId vào parameter
        dp.Paramet_cm.Add("@CurrentUserAccount", currentUserAccount);
        dp.Paramet_cm.Add("@Department", depart);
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
        //BuildPagination(totalRows, PageSize, page);
        BuildPagination_ByUrl(totalRows, PageSize, page);
    }


    // This function to get department to show in dropdown
    private void BindDepartments()
    {
        ddlDepartment.Items.Clear();
        ddlDepartment.Items.Add(new System.Web.UI.WebControls.ListItem("所有部門", ""));

        string sql = @"SELECT PTY001, PTY002 FROM BASPTY ORDER BY PTY001;";

        DB_Action d1 = new DB_Action();
        d1.SQL_command = sql;
        d1.Paramet_cm.Clear();
        d1.DB_dr = d1.DataReaderDB_parameters(d1.SQL_command, d1.Paramet_cm);

        while (d1.DB_dr.Read())
        {
            ddlDepartment.Items.Add(
                new System.Web.UI.WebControls.ListItem(
                    d1.DB_dr["PTY002"].ToString(),
                    d1.DB_dr["PTY001"].ToString()
                )
            );
        }
        d1.DataReader_Dispose();
    }

    // hàm này sẽ bật lại các file update đã quá 5 phút - trả về trạng thái cũ (trong trường hợp user update tắt tab hoặc mất mạng)
    // this function will reset upload flag for file which is updating but exceed 5 minutes - return to old status (in case user update but close tab or lose connection)
    private int ResetExpiredUploadFlags()
    {
        const int timeoutMinutes = 5;

        string sql = @"
        UPDATE dk_Doc
        SET 
            Doc_isUpload = 0,
            Doc_isUploadAt = NULL
        WHERE ISNULL(Doc_isUpload, 0) = 1
          AND (
                Doc_isUploadAt IS NULL
                OR Doc_isUploadAt <= DATEADD(MINUTE, -CAST(@TimeoutMinutes AS INT), GETDATE())
              );

        SELECT @@ROWCOUNT AS AffectedRows;
        ";

        int affectedRows = 0;

        DB_Action dc = new DB_Action();
        dc.SQL_command = sql;
        dc.Paramet_cm.Clear();
        dc.Paramet_cm.Add("@TimeoutMinutes", timeoutMinutes.ToString());

        dc.DB_dr = dc.DataReaderDB_parameters(dc.SQL_command, dc.Paramet_cm);

        if (dc.DB_dr.Read())
        {
            int.TryParse(dc.DB_dr["AffectedRows"].ToString(), out affectedRows);
        }

        dc.DataReader_Dispose();

        return affectedRows;
    }


    #endregion

    #region Build Url and Pagination
    // Variable get Current page > Ex: 1 or 2 or 3
    private int CurrentPage
    {
        get
        {
            int p;
            return int.TryParse(Request.QueryString["p"], out p) && p > 0 ? p : 1;
        }
    }

    // Variable get current size of page > Ex: 10 | 20 | 50 | 1000
    private int PageSize
    {
        get
        {
            int s;
            return int.TryParse(DropDownPageSize.SelectedValue, out s) && s > 0 ? s : 10;
        }
    }

    // This function to bind data to dropdown department and default value for dropdown size page is 10 
    protected void Page_Init(object sender, EventArgs e)
    {
        // Bind dropdown list phòng ban mỗi khi trang được khởi tạo.
        // Điều này đảm bảo ddlDepartment có các item cần thiết cho RestoreFiltersFromQuery hoạt động.
        BindDepartments();
        if (!IsPostBack)
        {
            if (string.IsNullOrEmpty(DropDownPageSize.SelectedValue))
                DropDownPageSize.SelectedValue = "10";
        }
    }

    // This function to read filter from url > Ex: ?p=1&pagesize=10
    private void RestoreFiltersFromQuery()
    {
        var qs = Request.QueryString;

        // CateId đã được lấy ở Page_Load, không cần lấy lại ở đây
        string depart = qs["depart"] ?? ""; // Đã bị xóa, không dùng nữa
        string type = qs["type"] ?? "";

        string q = qs["q"] ?? "";
        string d1 = qs["d1"] ?? "";
        string d2 = qs["d2"] ?? "";
        string ps = qs["ps"] ?? "";

        // Restore keyword, date filters
        if (!string.IsNullOrEmpty(q)) txtKeyword.Text = q;
        if (!string.IsNullOrEmpty(d1)) txtStartDate.Text = d1;
        if (!string.IsNullOrEmpty(d2)) txtEndDate.Text = d2;

        // Restore PageSize
        if (!string.IsNullOrEmpty(ps) && DropDownPageSize.Items.FindByValue(ps) != null)
            DropDownPageSize.SelectedValue = ps;

        // === THÊM ĐOẠN NÀY ĐỂ KHÔI PHỤC BỘ LỌC PHÒNG BAN ===
        if (!string.IsNullOrEmpty(depart) && ddlDepartment.Items.FindByValue(depart) != null)
        {
            ddlDepartment.SelectedValue = depart;
        }
        // ================================================


        // set vào control (có kiểm tra tồn tại item)
        if (!string.IsNullOrEmpty(type) && ddlFileType.Items.FindByValue(type) != null)
            ddlFileType.SelectedValue = type;

    }


    /// <summary>
    /// Build URL giữ nguyên filter hiện tại và thay trang = page. Dùng cho phân trang/redirect filter.
    /// </summary>
    //private string BuildUrl(int page)
    //{
    //    // 1) QueryString
    //    var qs = System.Web.HttpUtility.ParseQueryString(string.Empty);
    //    if (!string.IsNullOrEmpty(this.CateId))
    //    {
    //        qs["Cate"] = this.CateId;
    //    }
    //    qs["p"] = page.ToString();
    //    qs["ps"] = DropDownPageSize.SelectedValue;
    //    //qs["de"] = ddlDepartment.SelectedValue;

    //    var depart = ddlDepartment.SelectedValue?.Trim();
    //    var q = txtKeyword.Text?.Trim();
    //    var d1 = txtStartDate.Text?.Trim();
    //    var d2 = txtEndDate.Text?.Trim();

    //    if (!string.IsNullOrEmpty(depart)) qs["depart"] = depart;
    //    if (!string.IsNullOrEmpty(q)) qs["q"] = q;
    //    if (!string.IsNullOrEmpty(d1)) qs["d1"] = d1;
    //    if (!string.IsNullOrEmpty(d2)) qs["d2"] = d2;

    //    // 2) Path gốc (giống NotifyCategory)
    //    string bpmPath = ConfigurationManager.AppSettings["appendStr"];
    //    if (!string.IsNullOrEmpty(bpmPath)) bpmPath = "/" + bpmPath.Trim('/') + "/";
    //    else bpmPath = "/";

    //    //// 3) Scheme/Authority theo môi trường
    //    //string scheme, authority;
    //    //if (Request.Url.Host.Equals("localhost", StringComparison.OrdinalIgnoreCase))
    //    //{
    //    //    scheme = "http";
    //    //    authority = Request.Url.Authority; // host:port
    //    //}
    //    //else
    //    //{
    //    //    scheme = "https";
    //    //    authority = Request.Url.Host;      // bỏ port nội bộ
    //    //}

    //    // --> Cách mới:
    //    // 1️⃣ Lấy scheme thực (ưu tiên lấy từ reverse proxy → ngrok, cloudflare, nginx...)
    //    string scheme = Request.Headers["X-Forwarded-Proto"] ?? Request.Url.Scheme;

    //    // 2️⃣ Lấy authority thực (IP/host + port)
    //    // X-Forwarded-Host nếu có → dùng cho proxy
    //    string authority = Request.Headers["X-Forwarded-Host"] ?? Request.Url.Authority;

    //    // 4) Ghép URL cuối
    //    return $"{scheme}://{authority}{bpmPath}Manual_list.aspx?{qs.ToString()}";
    //}

    private string BuildUrl(int page)
    {
        var qs = System.Web.HttpUtility.ParseQueryString(string.Empty);

        // Giữ CateId
        if (!string.IsNullOrEmpty(this.CateId))
            qs["Cate"] = this.CateId;

        qs["p"] = page.ToString();
        qs["ps"] = DropDownPageSize.SelectedValue;

        // Các filter
        var depart = ddlDepartment.SelectedValue?.Trim();
        var type = ddlFileType.SelectedValue?.Trim();
        var q = txtKeyword.Text?.Trim();
        var d1 = txtStartDate.Text?.Trim();
        var d2 = txtEndDate.Text?.Trim();

        if (!string.IsNullOrEmpty(depart)) qs["depart"] = depart;
        if (!string.IsNullOrEmpty(type)) qs["type"] = type;


        if (!string.IsNullOrEmpty(q)) qs["q"] = q;
        if (!string.IsNullOrEmpty(d1)) qs["d1"] = d1;
        if (!string.IsNullOrEmpty(d2)) qs["d2"] = d2;

        // TRẢ VỀ URL ĐÚNG CHUẨN
        return BuildCorrectUrl(qs);
    }

    private string BuildCorrectUrl(System.Collections.Specialized.NameValueCollection qs)
    {
        // 1️⃣ Host thật qua proxy (Cloudflare / Nginx / Docker)
        string host =
            Request.Headers["X-Forwarded-Host"] ??
            Request.Headers["Host"] ??
            Request.Url.Authority;

        // 2️⃣ Scheme thật
        //string scheme =
        //    Request.Headers["X-Forwarded-Proto"] ??
        //    (Request.IsSecureConnection ? "https" : "http");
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

        // 3️⃣ Prefix thư mục: appendStr = "bpm"
        string prefix = ConfigurationManager.AppSettings["appendStr"];
        prefix = string.IsNullOrEmpty(prefix) ? "/" : "/" + prefix.Trim('/') + "/";

        // 4️⃣ Lấy file hiện tại
        string pageFile = System.IO.Path.GetFileName(Request.Path);

        // 5️⃣ Build query string
        string qsText = qs.ToString();

        return $"{scheme}://{host}{prefix}{pageFile}?{qsText}";
    }




    /// <summary>
    /// Tạo HTML phân trang dựa trên tổng dòng, kích thước trang và trang hiện tại; link được build qua BuildUrl().
    /// This function to build view pagination and url on click event call BuildUrl
    /// </summary>
    private void BuildPagination_ByUrl(int totalRows, int pageSize, int currentPage)
    {
        if (pageSize <= 0) pageSize = 10;
        int totalPages = (int)Math.Ceiling(totalRows / (double)pageSize);
        if (totalPages <= 1) { Lit_ManualPage.Text = ""; return; }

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

        Lit_ManualPage.Text = sb.ToString();
    }


    #endregion



    /// <summary>
    /// 查詢事件 (Khi người dùng nhấn nút Search hoặc thay đổi PageSize dropdown)
    /// </summary>
    protected void Search(object sender, EventArgs e)
    {
        Response.Redirect(BuildUrl(1));
    }

   

    // check permissions
    #region Permissions
    [WebMethod]
    public static bool CheckPermission(string docId, string action) // Nhận thêm tham số 'action'
    {
        // === PHẦN 1: LẤY THÔNG TIN USER VÀ VALIDATE INPUT ===
        string currentUserAccount = "";
        try
        {
            Set_Cookies setCookies = new Set_Cookies();
            currentUserAccount = setCookies.GetFromCookie("LoginUser", "Account");
        }
        catch (Exception) { return false; }

        if (string.IsNullOrEmpty(currentUserAccount) || string.IsNullOrEmpty(docId) || string.IsNullOrEmpty(action))
        {
            return false;
        }

        // === THAY ĐỔI 1: Xác định cột quyền cần kiểm tra dựa trên 'action' ===
        string permissionColumn = "";
        switch (action.ToLower())
        {
            case "edit":
                permissionColumn = "Permissions_Upload";  // if user have upload permission -> user can click edit icon and update file on view
                break;
            case "download":
                permissionColumn = "Permissions_Download";
                break;
            default:
                return false; // Nếu action không hợp lệ, không cho phép
        }

        // === PHẦN 2: LẤY Menu_id (CateId) TỪ docId (không đổi) ===
        int menuId = 0;
        // ... (logic lấy menuId từ docId giống hệt như trước) ...
        DB_Action db_getMenu = new DB_Action();
        db_getMenu.SQL_command = "SELECT Doc_MenuId FROM dk_Doc WHERE Doc_ID = @DocID";
        db_getMenu.Paramet_cm.Clear();
        db_getMenu.Paramet_cm.Add("@DocID", docId);

        SqlDataReader reader_getMenu = null;
        try
        {
            reader_getMenu = db_getMenu.DataReaderDB_parameters(db_getMenu.SQL_command, db_getMenu.Paramet_cm);
            if (reader_getMenu.Read())
            {
                int.TryParse(reader_getMenu["Doc_MenuId"].ToString(), out menuId);
            }
        }
        catch (Exception) { return false; }
        finally
        {
            if (reader_getMenu != null) { reader_getMenu.Close(); reader_getMenu.Dispose(); }
        }

        if (menuId == 0) return false;

        // === PHẦN 3: LOGIC KIỂM TRA QUYỀN VỚI CỘT ĐỘNG ===
        DB_Action db_checkPerm = new DB_Action();

        // --- THAY ĐỔI 2: Xây dựng câu SQL với tên cột động ---
        // Lưu ý: Không thể dùng parameter cho tên cột, nên cần kiểm tra whitelist (đã làm ở switch case)
        db_checkPerm.SQL_command = $@"
        SELECT 
            P.{permissionColumn}
        FROM 
            dk_Permissions AS P
        WHERE 
            P.Permissions_Title = @Account 
            AND P.Permissions_MenuId = @MenuID";

        db_checkPerm.Paramet_cm.Clear();
        db_checkPerm.Paramet_cm.Add("@Account", currentUserAccount);
        db_checkPerm.Paramet_cm.Add("@MenuID", menuId.ToString());

        object result = null;
        SqlDataReader reader_checkPerm = null;
        try
        {
            reader_checkPerm = db_checkPerm.DataReaderDB_parameters(db_checkPerm.SQL_command, db_checkPerm.Paramet_cm);
            if (reader_checkPerm.Read())
            {
                result = reader_checkPerm[permissionColumn]; // Đọc từ cột động
            }
        }
        catch (Exception) { return false; }
        finally
        {
            if (reader_checkPerm != null) { reader_checkPerm.Close(); reader_checkPerm.Dispose(); }
        }

        if (result == null || result == DBNull.Value) return false;

        return Convert.ToBoolean(result);
    }
    #endregion


    #region Handle clock file when is uploading for other user can not access
    // Bạn có thể tạo một class nhỏ để trả về kết quả rõ ràng hơn
    public class LockResult
    {
        public bool Success { get; set; }
        public string Message { get; set; }
    }

    [WebMethod]
    public static LockResult CheckAndLockFile(string docId)
    {
        // Lấy thông tin user
        string currentUserAccount = new Set_Cookies().GetFromCookie("LoginUser", "Account");
        if (string.IsNullOrEmpty(currentUserAccount) || string.IsNullOrEmpty(docId))
        {
            return new LockResult { Success = false, Message = "Thông tin không hợp lệ." };
        }

        // 1. Kiểm tra quyền Sửa (Permissions_Review)
        bool hasPermission = true; // << THAY BẰNG LOGIC KIỂM TRA QUYỀN THỰC TẾ
        if (!hasPermission)
        {
            return new LockResult { Success = false, Message = "Bạn không có quyền chỉnh sửa file này." };
        }

        // 2. Nếu có quyền, thử khóa file
        DB_Action db = new DB_Action();
        // Câu lệnh này chỉ khóa file (đặt isUpload=1) NẾU nó đang ở trạng thái 0
        db.SQL_command = @"
        UPDATE dk_Doc 
        SET Doc_isUpload = 1
        WHERE Doc_ID = @DocID AND Doc_isUpload = 0";

        db.Paramet_cm.Clear();
        db.Paramet_cm.Add("@DocID", docId);

        try
        {
            // Sử dụng hàm hiện có của bạn với action = 3 (sửa và trả về số dòng bị ảnh hưởng)
            string result = db.DataReaderUpdateAction_Parameter(db.SQL_command, db.Paramet_cm, 3);

            int rowsAffected;
            if (int.TryParse(result, out rowsAffected))
            {
                if (rowsAffected > 0)
                {
                    // Khóa thành công
                    return new LockResult { Success = true, Message = "Khóa file thành công." };
                }
                else
                {
                    // Không có dòng nào được cập nhật, nghĩa là file đã bị người khác khóa (isUpload đã là 1)
                    return new LockResult { Success = false, Message = "Rất tiếc, file này vừa bị người dùng khác khóa." };
                }
            }
            else
            {
                // Kết quả trả về không phải là số -> có lỗi
                return new LockResult { Success = false, Message = "Lỗi không xác định từ CSDL." };
            }
        }
        catch (Exception ex)
        {
            return new LockResult { Success = false, Message = "Lỗi server khi khóa file: " + ex.Message };
        }
    }

    [WebMethod]
    public static bool UnlockFile(string docId)
    {
        string currentUserAccount = new Set_Cookies().GetFromCookie("LoginUser", "Account");
        if (string.IsNullOrEmpty(currentUserAccount) || string.IsNullOrEmpty(docId))
        {
            return false;
        }

        DB_Action db = new DB_Action();
        // Câu lệnh này sẽ mở khóa file (đặt isUpload=0)
        db.SQL_command = @"
        UPDATE dk_Doc 
        SET Doc_isUpload = 0
        WHERE Doc_ID = @DocID";

        db.Paramet_cm.Clear();
        db.Paramet_cm.Add("@DocID", docId);

        try
        {
            // Sử dụng hàm hiện có của bạn với action = 3 (sửa)
            string result = db.DataReaderUpdateAction_Parameter(db.SQL_command, db.Paramet_cm, 3);

            int rowsAffected;
            if (int.TryParse(result, out rowsAffected))
            {
                // Trả về true nếu có ít nhất 1 dòng được cập nhật
                return rowsAffected > 0;
            }
            else
            {
                return false;
            }
        }
        catch (Exception)
        {
            return false;
        }
    }


    // Clock file if one user is updating
    [WebMethod]
    public static bool SaveAndLockFile(string docId)
    {
        // Lấy thông tin user
        string currentUserAccount = new Set_Cookies().GetFromCookie("LoginUser", "Account");
        if (string.IsNullOrEmpty(currentUserAccount) || string.IsNullOrEmpty(docId))
        {
            return false;
        }

        // 1. Kiểm tra lại quyền Sửa (Permissions_Review) để bảo mật
        // Bạn có thể copy logic kiểm tra quyền từ WebMethod CheckPermission vào đây
        //bool hasPermission = true; // << THAY BẰNG LOGIC KIỂM TRA QUYỀN THỰC TẾ
        //if (!hasPermission)
        //{
        //    return false;
        //}

        // 2. Nếu có quyền, thực hiện khóa file (cập nhật isUpload = 1)
        DB_Action db = new DB_Action();
        db.SQL_command = @"
        UPDATE dk_Doc 
        SET Doc_isUpload = 1, Doc_isUploadAt = GETDATE()
        WHERE Doc_ID = @DocID AND Doc_isUpload = 0";

        // Sử dụng ParameterCollection thay vì Dictionary
        db.Paramet_cm.Clear();
        db.Paramet_cm.Add("@DocID", docId);

        try
        {
            // Gọi phương thức hiện có của bạn với action = 3 (sửa và trả về số dòng)
            string result = db.DataReaderUpdateAction_Parameter(db.SQL_command, db.Paramet_cm, 3);

            // Chuyển đổi kết quả (là một chuỗi) sang số nguyên
            int rowsAffected;
            if (int.TryParse(result, out rowsAffected))
            {
                // Nếu có ít nhất 1 dòng bị ảnh hưởng -> thành công
                return rowsAffected > 0;
            }
            else
            {
                // Nếu không thể chuyển đổi, có lỗi xảy ra
                return false;
            }
        }
        catch (Exception)
        {
            // Bất kỳ lỗi nào xảy ra trong quá trình thực thi CSDL
            return false;
        }
    }


    public bool IsValueTrue(object dataValue)
    {
        if (dataValue == null || dataValue == DBNull.Value)
        {
            return false; // Coi NULL là false (chưa bị khóa)
        }
        return Convert.ToBoolean(dataValue);
    }

    #endregion


    #region Handle event download icon
    public class FileDownloadResult
    {
        public bool HasPermission { get; set; }
        public string ErrorMessage { get; set; }
        public string FileName { get; set; }
        public string MimeType { get; set; }
        public string FileContentBase64 { get; set; } // Nội dung file dưới dạng Base64
    }


    [WebMethod]
    public static FileDownloadResult GetFileForDownload(string docId)
    {
        try // Bọc MỌI THỨ trong một khối try...catch lớn
        {
            // === PHẦN 1: LẤY USER VÀ KIỂM TRA QUYỀN ===
            string currentUserAccount = new Set_Cookies().GetFromCookie("LoginUser", "Account");
            if (string.IsNullOrEmpty(currentUserAccount) || string.IsNullOrEmpty(docId))
            {
                return new FileDownloadResult { HasPermission = false, ErrorMessage = "Thông tin không hợp lệ." };
            }

            // Bước 1a: Lấy MenuId từ docId
            //int menuId = 0;
            //DB_Action db_getMenu = new DB_Action();
            //db_getMenu.SQL_command = "SELECT Doc_MenuId FROM dk_Doc WHERE Doc_ID = @DocID";
            //db_getMenu.Paramet_cm.Clear();
            //db_getMenu.Paramet_cm.Add("@DocID", docId);
            // ... (phần còn lại của logic lấy menuId và check quyền giống hệt như trước) ...
            // ... (đảm bảo bạn gọi db_getMenu.DataReader_Dispose() và db_checkPerm.DataReader_Dispose())

            //bool hasPermission = true; // << Thay bằng logic check quyền thực tế
            //if (!hasPermission)
            //{
            //    return new FileDownloadResult { HasPermission = false, ErrorMessage = "Bạn không có quyền tải file." };
            //}
            //var result = new FileDownloadResult();
            //if (!CheckPermission(docId, "download")) // Giả sử bạn có hàm này
            //{
            //    result.HasPermission = false;
            //    result.ErrorMessage = "You don't have permissions download this file";
            //    return result;
            //}

            // === PHẦN 2: LẤY NỘI DUNG FILE ===
            byte[] fileBytes = null;
            string fileName = string.Empty;
            string mimeType = string.Empty;

            DB_Action db_getFile = new DB_Action();
            db_getFile.SQL_command = @"
            SELECT v.DocVersion_Content, d.Doc_ID, d.Doc_MenuId, d.Doc_FileName, d.Doc_Sort, d.Doc_Status, v.DocVersion_Mime , v.DocVersion_VersionNo
            FROM dk_DocVersion v
            JOIN dk_Doc d ON v.DocVersion_DocID = d.Doc_ID
            WHERE v.DocVersion_DocID = @DocID AND v.DocVersion_IsCurrent = 1";
            db_getFile.Paramet_cm.Clear();
            db_getFile.Paramet_cm.Add("@DocID", docId);
            db_getFile.DB_dr = db_getFile.DataReaderDB_parameters(db_getFile.SQL_command, db_getFile.Paramet_cm);

            if (db_getFile.DB_dr.Read())
            {
                string versionNo = db_getFile.DB_dr["DocVersion_VersionNo"].ToString();
                string menuid = db_getFile.DB_dr["Doc_MenuId"].ToString();
                string sort = db_getFile.DB_dr["Doc_Sort"].ToString();
                string createby = currentUserAccount;
                string status = db_getFile.DB_dr["Doc_Status"].ToString();
                string docid = db_getFile.DB_dr["Doc_ID"].ToString();


                //fileBytes = (byte[])db_getFile.DB_dr["DocVersion_Content"];
                string base64 = db_getFile.DB_dr["DocVersion_Content"] as string;

                if (!string.IsNullOrWhiteSpace(base64))
                {
                    try
                    {
                        // nếu DB có thể lưu kèm prefix kiểu "data:application/pdf;base64,...."
                        int commaIndex = base64.IndexOf(',');
                        if (commaIndex >= 0 && base64.Substring(0, commaIndex).Contains("base64"))
                        {
                            base64 = base64.Substring(commaIndex + 1);
                        }

                        // loại bỏ xuống dòng / khoảng trắng (nếu có)
                        base64 = base64.Trim();

                        fileBytes = Convert.FromBase64String(base64);
                    }
                    catch (FormatException)
                    {
                        fileBytes = null; // base64 hỏng
                    }
                }
                fileName = db_getFile.DB_dr["Doc_FileName"].ToString();
                mimeType = db_getFile.DB_dr["DocVersion_Mime"].ToString();

                // ✅ Convert Word to PDF
                if (IsWordDocument(fileName, mimeType))
                {
                    try
                    {
                        fileBytes = ConvertDocxToPdf(fileBytes);
                        fileName = Path.GetFileNameWithoutExtension(fileName) + ".pdf";
                        mimeType = "application/pdf";
                    }
                    catch (Exception exConvert)
                    {
                        return new FileDownloadResult
                        {
                            HasPermission = false,
                            ErrorMessage = "Không thể convert file sang PDF: " + exConvert.Message
                        };
                    }
                }


                // watermark
                bool isPdf = (!string.IsNullOrEmpty(mimeType) && mimeType.ToLower().Contains("pdf"))
                                || (!string.IsNullOrEmpty(fileName) && fileName.ToLower().EndsWith(".pdf"));

                string logoPath = HttpContext.Current.Server.MapPath("~/images/ceasar.png");

                // logo
                if (!File.Exists(logoPath))
                {
                    return new FileDownloadResult
                    {
                        HasPermission = false,
                        ErrorMessage = "Không tìm thấy logo: " + logoPath
                    };
                }

                // text
                if (isPdf)
                {
                    string watermarkText =
                        "DOWNLOADED\n" +
                        "CAESAR\n";

                    //"User: " + HttpContext.Current.Session["UserID"] + "\n" +
                    //DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

                    fileBytes = AddPdfWatermark(fileBytes, watermarkText, logoPath);
                }


                // lấy parentid theo docid
                string parentid="";
                DB_Action d1 = new DB_Action();
                d1.SQL_command = @"SELECT Doc_ParentID FROM dk_Doc WHERE Doc_ID = @docid";
                d1.Paramet_cm.Clear();
                d1.Paramet_cm.Add("@docid",docId);
                SqlDataReader rd = d1.DataReaderDB_parameters(d1.SQL_command, d1.Paramet_cm);
                while (rd.Read())
                {
                   //parentid = rd["Doc_ParentID"].ToString(0);
                   parentid = rd["Doc_ParentID"] == DBNull.Value ? "" : rd["Doc_ParentID"].ToString();
                }



                // ** BẠN CẦN THAY TÊN BẢNG VÀ CỘT CHO KHỚP VỚI DATABASE **
                string logTable = "dk_DocRecord";
                string sql = $@"
            INSERT INTO {logTable} 
                (DocRecord_DocID, DocRecord_MenuId, DocRecord_FileName, DocRecord_Sort, DocRecord_CreatedAt,DocRecord_CreatedBy,DocRecord_Status,DocRecord_VersionNo,DocRecord_Action, DocRecord_GroupID)
            VALUES 
                (@DocRecord_DocID, @DocRecord_MenuId, @DocRecord_FileName, @DocRecord_Sort, GETDATE() ,@DocRecord_CreatedBy,@DocRecord_Status,@DocRecord_VersionNo,@DocRecord_Action, @DocRecord_GroupID);
        ";

                DB_Action db = new DB_Action();
                db.SQL_command = sql;
                db.Paramet_cm.Clear();
                db.Paramet_cm.Add("@DocRecord_DocID", docId);
                db.Paramet_cm.Add("@DocRecord_MenuId", menuid);
                db.Paramet_cm.Add("@DocRecord_FileName", fileName);
                db.Paramet_cm.Add("@DocRecord_Sort", sort);
                db.Paramet_cm.Add("@DocRecord_CreatedBy", createby);
                db.Paramet_cm.Add("@DocRecord_Status", status);
                db.Paramet_cm.Add("@DocRecord_VersionNo", versionNo);
                db.Paramet_cm.Add("@DocRecord_Action", "4");
                //db.Paramet_cm.Add("@DocRecord_GroupID", docId);
                db.Paramet_cm.Add("@DocRecord_GroupID", parentid); // truyền parenid thay vì docid




                // Dùng ExecuteDB để thực thi lệnh INSERT, không cần DataReader
                //db.DataReaderDB_parameters(db.SQL_command, db.Paramet_cm);
                db.DataReaderUpdateAction_Parameter(db.SQL_command, db.Paramet_cm, 1);



            }
            db_getFile.DataReader_Dispose(); // Đảm bảo đóng kết nối

            if (fileBytes == null)
            {
                return new FileDownloadResult { HasPermission = false, ErrorMessage = "Không tìm thấy nội dung file." };
            }

            // === PHẦN 3: TRẢ VỀ KẾT QUẢ THÀNH CÔNG ===
            return new FileDownloadResult
            {
                HasPermission = true,
                FileName = fileName,
                MimeType = mimeType,
                FileContentBase64 = Convert.ToBase64String(fileBytes)
            };
        }
        catch (Exception ex)
        {
            // === BẮT LỖI VÀ GỬI VỀ CLIENT ===
            // Thay vì để server crash và trả về lỗi 500,
            // chúng ta sẽ bắt lỗi đó, đóng gói nó và gửi về như một kết quả thành công.
            return new FileDownloadResult
            {
                HasPermission = false,
                // ex.ToString() sẽ bao gồm cả StackTrace, cho chúng ta biết chính xác dòng code gây lỗi.
                ErrorMessage = "LỖI SERVER: " + ex.ToString()
            };
        }
    }

    #endregion


    #region Show modal version
    public class LatestVersionInfo
    {
        public string LatestUploader { get; set; }
        public string LatestUploadDate { get; set; }
    }

    public class VersionViewModel
    {
        public string UploaderName { get; set; }

        public string Action { get; set; }
        public string UploadTime { get; set; }
        public string VersionNo { get; set; }
        public string DownloadUrl { get; set; }
    }
    public class VersionHistoryPayload
    {
        public List<VersionViewModel> Versions { get; set; }
        public int TotalRecords { get; set; }
        public LatestVersionInfo HeaderInfo { get; set; } // << Thêm thuộc tính này
    }

    // === THÊM WEBMETHOD MỚI VÀO ĐÂY ===
    [WebMethod]
    public static VersionHistoryPayload GetVersionHistory(string docId, int page, int pageSize)
    {
        var payload = new VersionHistoryPayload
        {
            Versions = new List<VersionViewModel>(),
            TotalRecords = 0,
            HeaderInfo = new LatestVersionInfo()
        };

        //if (docId <= 0) return payload;
        if(string.IsNullOrEmpty(docId)) return payload;

        DB_Action db = new DB_Action();

        try
        {
            // ===============================
            // BƯỚC 0: LẤY PARENTID TỪ dk_Doc
            // (1 lần duy nhất, dùng cho tất cả query sau)
            // ===============================
            //int parentId = 0;
            string parentId = "";

            string sqlParent = @"
            SELECT TOP 1 Doc_ParentID
            FROM dk_Doc
            WHERE Doc_ID = @DocID;
        ";

            db.SQL_command = sqlParent;
            db.Paramet_cm.Clear();
            db.Paramet_cm.Add("@DocID", docId.ToString());

            db.DB_dr = db.DataReaderDB_parameters(db.SQL_command, db.Paramet_cm);
            if (db.DB_dr.Read())
            {
                //int.TryParse(db.DB_dr["Doc_ParentID"].ToString(), out parentId);
                parentId = db.DB_dr["Doc_ParentID"].ToString();
            }
            db.DataReader_Dispose();

            //if (parentId <= 0) return payload;
            if (string.IsNullOrEmpty(parentId)) return payload;


            // ===============================
            // HEADER: lấy từ dk_Doc (vẫn cần vì thông tin lưu ở đây)
            // ===============================
            string sqlHeader = @"
            SELECT TOP 1
                Doc_CreatedBy,
                Doc_CreatedAt
            FROM dk_Doc
            WHERE Doc_ParentID = @ParentID
            ORDER BY Doc_CreatedAt DESC;
        ";

            db.SQL_command = sqlHeader;
            db.Paramet_cm.Clear();
            db.Paramet_cm.Add("@ParentID", parentId.ToString());

            db.DB_dr = db.DataReaderDB_parameters(db.SQL_command, db.Paramet_cm);
            if (db.DB_dr.Read())
            {
                payload.HeaderInfo.LatestUploader = db.DB_dr["Doc_CreatedBy"].ToString();
                payload.HeaderInfo.LatestUploadDate =
                    Convert.ToDateTime(db.DB_dr["Doc_CreatedAt"])
                        .ToString("yyyy/MM/dd HH:mm:ss");
            }
            db.DataReader_Dispose();

            // ===============================
            // BƯỚC 1: COUNT
            // Query thẳng dk_DocRecord, không JOIN dk_Doc
            // DocRecord_GroupID = Doc_ParentID (cùng nhóm tài liệu)
            // ===============================
            string sqlCount = @"
            SELECT COUNT(1)
            FROM dk_DocRecord
            WHERE DocRecord_GroupID = @ParentID
              --AND DocRecord_VersionNo <> '0';
        ";

            db.SQL_command = sqlCount;
            db.Paramet_cm.Clear();
            db.Paramet_cm.Add("@ParentID", parentId.ToString());

            db.DB_dr = db.DataReaderDB_parameters(db.SQL_command, db.Paramet_cm);
            if (db.DB_dr.Read())
            {
                int.TryParse(db.DB_dr[0].ToString(), out int total);
                payload.TotalRecords = total;
            }
            db.DataReader_Dispose();

            if (payload.TotalRecords == 0) return payload;

            // ===============================
            // BƯỚC 2: PAGE DATA
            // Query thẳng dk_DocRecord, không JOIN dk_Doc
            // ===============================
            int rowStart = (page - 1) * pageSize + 1;
            int rowEnd = page * pageSize;

            string sqlPage = @"
            WITH HistoryCTE AS (
                SELECT
                    DocRecord_ID,
                    DocRecord_CreatedBy,
                    DocRecord_CreatedAt,
                    DocRecord_VersionNo,
                    CASE DocRecord_Action
                        WHEN 0 THEN N'Pending'
                        WHEN 1 THEN N'Review'
                        WHEN 2 THEN N'Approved'
                        WHEN 3 THEN N'Rejected'
                        WHEN 4 THEN N'Download'
                        WHEN 5 THEN N'View'
                        WHEN 6 THEN N'Delete'
                        WHEN 7 THEN N'Getback'
                        ELSE N''
                    END AS DocRecord_Action,
                    ROW_NUMBER() OVER (
                        ORDER BY DocRecord_CreatedAt DESC, DocRecord_ID DESC
                    ) AS rn
                FROM dk_DocRecord
                WHERE DocRecord_GroupID = @ParentID
                  --AND DocRecord_VersionNo <> '0'
            )
            SELECT
                DocRecord_ID,
                DocRecord_CreatedBy,
                DocRecord_CreatedAt,
                DocRecord_VersionNo,
                DocRecord_Action
            FROM HistoryCTE
            WHERE rn BETWEEN @RowStart AND @RowEnd
            ORDER BY rn;
        ";

            db.SQL_command = sqlPage;
            db.Paramet_cm.Clear();
            db.Paramet_cm.Add("@ParentID", parentId.ToString());
            db.Paramet_cm.Add("@RowStart", rowStart.ToString());
            db.Paramet_cm.Add("@RowEnd", rowEnd.ToString());

            db.DB_dr = db.DataReaderDB_parameters(db.SQL_command, db.Paramet_cm);
            while (db.DB_dr.Read())
            {
                payload.Versions.Add(new VersionViewModel
                {
                    UploaderName = db.DB_dr["DocRecord_CreatedBy"].ToString(),
                    Action = db.DB_dr["DocRecord_Action"].ToString(),
                    UploadTime = Convert.ToDateTime(db.DB_dr["DocRecord_CreatedAt"])
                                       .ToString("yyyy/MM/dd HH:mm:ss"),
                    VersionNo = db.DB_dr["DocRecord_VersionNo"].ToString(),
                    DownloadUrl = $"DownloadFile.aspx?id={db.DB_dr["DocRecord_ID"]}"
                });
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine("GetVersionHistory Error: " + ex.ToString());
        }
        finally
        {
            if (db.DB_dr != null && !db.DB_dr.IsClosed)
                db.DataReader_Dispose();
        }

        return payload;
    }



    #endregion


    #region Watermark

    // Xử lý watermark file trước khi download
    // Handle watermark for file before download
    private static byte[] AddPdfWatermark(byte[] inputPdfBytes, string watermarkText, string logoPath)
    {
        using (MemoryStream inputStream = new MemoryStream(inputPdfBytes))
        {
            PdfDocument document = PdfReader.Open(inputStream, PdfDocumentOpenMode.Modify);

            foreach (PdfPage page in document.Pages)
            {
                XGraphics gfx = XGraphics.FromPdfPage(page, XGraphicsPdfPageOptions.Append);

                double pageWidth = page.Width.Point;
                double pageHeight = page.Height.Point;
                double centerX = pageWidth / 2;
                double centerY = pageHeight / 2;

                // =========================
                // 1. Vẽ logo trước || Watermark logo first
                // =========================
                if (!string.IsNullOrEmpty(logoPath) && File.Exists(logoPath))
                {
                    string transparentLogoPath = CreateTransparentLogo(logoPath, 0.30f); // giảm: mờ; tăng: rõ; vd: 0.15f: mờ hơn

                    using (XImage logo = XImage.FromFile(transparentLogoPath))
                    {
                        double logoWidth = 50;
                        double logoHeight = logo.PixelHeight * logoWidth / logo.PixelWidth;

                        // x là chiều ngang
                        // y là chiều dọc
                        // chỉnh góc phải trên thì dùng: x = pageWidth - logoWidth - 30;
                        // chỉnh góc trái dưới thì dùng: y = pageHeight - logoHeight - 30;

                        // logo góc trái trên
                        //double logoX = 30;
                        //double logoY = 30;

                        // logo chính giữa
                        //double logoX = (pageWidth - logoWidth) / 2; // + thêm vào để hiện tùy ý
                        //double logoY = (pageHeight - logoHeight) / 2; // vd: + 100

                        // logo góc phải dưới
                        double logoX = pageWidth - logoWidth - 30;
                        double logoY = pageHeight - logoHeight - 30;

                        // Xử lý xoay logo theo tâm của logo
                        double logoCenterX = logoX + logoWidth / 2;
                        double logoCenterY = logoY + logoHeight / 2;

                        XGraphicsState logoState = gfx.Save();

                        gfx.TranslateTransform(logoCenterX, logoCenterY);
                        gfx.RotateTransform(0); // chỉnh độ nghiêng của logo nếu muốn, vd: 45
                        gfx.TranslateTransform(-logoCenterX, -logoCenterY);

                        gfx.DrawImage(logo, logoX, logoY, logoWidth, logoHeight);

                        gfx.Restore(logoState); // khôi phục trạng thái ban đầu sau khi vẽ logo
                    }

                    if (File.Exists(transparentLogoPath))
                    {
                        File.Delete(transparentLogoPath);
                    }
                }

                // =========================
                // 2. Vẽ chữ watermark
                // =========================
                // -- Cách này cũng vẽ được nhưng sẽ ra màu đen
                //XGraphicsState state = gfx.Save();

                //gfx.TranslateTransform(centerX, centerY);
                //gfx.RotateTransform(-45); // chỉnh độ nghiêng của chữ

                //XFont font = new XFont("Arial", 40, XFontStyle.Bold); // chỉnh font chữ và size
                ////XBrush brush = new XSolidBrush(XColor.FromArgb(60, 255, 0, 0)); // chỉnh màu chữ
                //XBrush brush = new XSolidBrush(XColor.FromArgb(220, 80, 80));

                // --- Dùng image text vẽ để đúng màu
                string textWatermarkPath = CreateTextWatermarkImage(watermarkText);

                using (XImage textWatermark = XImage.FromFile(textWatermarkPath))
                {
                    double wmWidth = pageWidth * 0.75;
                    double wmHeight = textWatermark.PixelHeight * wmWidth / textWatermark.PixelWidth;

                    double wmX = (pageWidth - wmWidth) / 2;
                    double wmY = (pageHeight - wmHeight) / 2;

                    XGraphicsState state = gfx.Save();

                    gfx.TranslateTransform(centerX, centerY);
                    gfx.RotateTransform(-45);
                    gfx.TranslateTransform(-centerX, -centerY);

                    gfx.DrawImage(textWatermark, wmX, wmY, wmWidth, wmHeight);

                    gfx.Restore(state);
                }

                if (File.Exists(textWatermarkPath))
                {
                    File.Delete(textWatermarkPath);
                }

            }

            using (MemoryStream outputStream = new MemoryStream())
            {
                document.Save(outputStream, false);
                document.Close();
                return outputStream.ToArray();
            }
        }
    }

    // Hàm phụ để làm mờ ảnh (Watermark)
    // Helper function to create a transparent version of the logo for watermarking
    private static string CreateTransparentLogo(string logoPath, float opacity)
    {
        string tempPath = Path.Combine(
            Path.GetTempPath(),
            "wm_logo_" + Guid.NewGuid().ToString("N") + ".png"
        );

        using (Bitmap original = new Bitmap(logoPath))
        using (Bitmap transparent = new Bitmap(original.Width, original.Height))
        using (Graphics g = Graphics.FromImage(transparent))
        {
            ColorMatrix matrix = new ColorMatrix();
            matrix.Matrix33 = opacity; // 0.1 ~ 1.0

            ImageAttributes attributes = new ImageAttributes();
            attributes.SetColorMatrix(matrix, ColorMatrixFlag.Default, ColorAdjustType.Bitmap);

            g.DrawImage(
                original,
                new Rectangle(0, 0, original.Width, original.Height),
                0,
                0,
                original.Width,
                original.Height,
                GraphicsUnit.Pixel,
                attributes
            );

            transparent.Save(tempPath, ImageFormat.Png);
        }

        return tempPath;
    }

    // hàm phụ vẽ chữ watermark (khi mở pdf màu chữ sẽ đúng như preview)
    // Helper function to create an image of the watermark text
    private static string CreateTextWatermarkImage(string watermarkText)
    {
        string tempPath = Path.Combine(
            Path.GetTempPath(),
            "wm_text_" + Guid.NewGuid().ToString("N") + ".png"
        );

        int width = 900;
        int height = 320;

        using (Bitmap bmp = new Bitmap(width, height))
        using (Graphics g = Graphics.FromImage(bmp))
        {
            g.Clear(Color.Transparent);
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;

            using (Font font = new Font("Arial", 64, FontStyle.Bold))
            using (SolidBrush brush = new SolidBrush(Color.FromArgb(90, 255, 0, 0)))
            using (StringFormat sf = new StringFormat())
            {
                sf.Alignment = StringAlignment.Center;
                sf.LineAlignment = StringAlignment.Center;

                g.DrawString(
                    watermarkText,
                    font,
                    brush,
                    new RectangleF(0, 0, width, height),
                    sf
                );
            }

            bmp.Save(tempPath, ImageFormat.Png);
        }

        return tempPath;
    }


    #endregion


    #region Convert to PDF

    // hàm convert file thành pdf trước khi render ra view
    // Function to convert Word document to PDF before rendering for download
    private static byte[] ConvertDocxToPdf(byte[] inputBytes)
    {
        using (MemoryStream inputStream = new MemoryStream(inputBytes))
        using (MemoryStream outputStream = new MemoryStream())
        {
            Spire.Doc.Document doc = new Spire.Doc.Document();
            doc.LoadFromStream(inputStream, Spire.Doc.FileFormat.Docx);
            doc.SaveToStream(outputStream, Spire.Doc.FileFormat.PDF);
            return outputStream.ToArray();
        }
    }

    // check xem có phải file word ko
    // Check if the file is a Word document based on its extension or MIME type
    private static bool IsWordDocument(string fileName, string mimeType)
    {
        if (!string.IsNullOrEmpty(fileName))
        {
            string ext = Path.GetExtension(fileName).ToLower();
            if (ext == ".doc" || ext == ".docx") return true;
        }
        if (!string.IsNullOrEmpty(mimeType))
        {
            if (mimeType.ToLower().Contains("word") ||
                mimeType.ToLower().Contains("officedocument.wordprocessingml"))
                return true;
        }
        return false;
    }


    #endregion





}