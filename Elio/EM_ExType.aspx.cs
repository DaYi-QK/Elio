using ClosedXML.Excel;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using Newtonsoft.Json.Linq;
using System;
using System.Activities.Expressions;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Text;
using System.Threading;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Windows.Controls;
using UglyToad.PdfPig.PdfFonts;


public partial class EM_ExType : System.Web.UI.Page
{
    // === 基本參數（對齊 Auditing_Group_list 寫法） ===
    public int PageSize = 10;   // 預設每頁筆數（對齊另一頁）
    public int thisPage = 1;    // 目前頁碼
    tool tool = new tool();
    ck cks = new ck();
    string af_Account = "";

    // ĐỌC GIÁ TRỊ TỪ WEB.CONFIG VÀ LƯU VÀO BIẾN NÀY
    private readonly string appRoot = ConfigurationManager.AppSettings["ApplicationRootPath"] ?? "/";
    private readonly string subPath = ConfigurationManager.AppSettings["appendStr"] ?? "/";


    protected void Page_Load(object sender, EventArgs e)
    {
        GetAccountFromCookie();

        if (!IsPostBack)
        {
            LoadData();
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

    private bool CheckUserPermission(string account)
    {
        // QUAN TRỌNG: Nơi định nghĩa quyền.
        // Dù chúng ta đang ở trang review, nhưng quyền được set trên trang danh sách (Menu_id = 95).
        string permissionPage = "MeetingRes_list.aspx"; // change page phù hợp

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



    #region Pagination & URL handling


    private void RedirectWithFilters(int page)
    {
        var q = System.Web.HttpUtility.ParseQueryString(string.Empty);
        q["page"] = page.ToString();
        q["ps"] = DropDownPageSize.SelectedValue ?? "10";
        //q["st"] = ddlStatus.SelectedValue ?? "";
        //q["ds"] = dateStart.Text?.Trim() ?? "";
        //q["de"] = dateEnd.Text?.Trim() ?? "";
        //q["kw"] = txtSearch.Text?.Trim() ?? ""; // Lấy keyword trực tiếp từ ô text

        // Dùng hàm BuildCorrectUrl đã có để tạo URL đầy đủ
        string targetUrl = BuildCorrectUrl(q);
        Response.Redirect(targetUrl);
    }


    private void RestoreFiltersFromQuery()
    {
        var qs = Request.QueryString;
        if (qs["ps"] != null && DropDownPageSize.Items.FindByValue(qs["ps"]) != null)
            DropDownPageSize.SelectedValue = qs["ps"];
        else
            DropDownPageSize.SelectedValue = "10"; // Mặc định

        //if (qs["st"] != null && ddlStatus.Items.FindByValue(qs["st"]) != null)
        //    ddlStatus.SelectedValue = qs["st"];

        //dateStart.Text = qs["ds"] ?? "";
        //dateEnd.Text = qs["de"] ?? "";
        //txtSearch.Text = qs["kw"] ?? "";
    }



    private string BuildPagerHtml(int totalRows, int pageSize, int currentPage)
    {
        if (pageSize <= 0) pageSize = 10;
        int totalPages = (int)Math.Ceiling((totalRows * 1.0) / pageSize);
        if (totalPages <= 1) return string.Empty;

        var sb = new System.Text.StringBuilder();

        // Dùng đường dẫn hiện tại (an toàn khi đổi tên file)
        //string baseUrl = Request.Path;
        //string baseUrl = appRoot + "Booking_list.aspx";

        // --- THAY ĐỔI QUAN TRỌNG Ở ĐÂY ---

        // 1. Đọc tiền tố từ "appendStr" trong web.config
        string prefixPath = ConfigurationManager.AppSettings["appendStr"];
        if (!string.IsNullOrEmpty(prefixPath))
        {
            // Đảm bảo nó có dạng "/bpm/"
            prefixPath = "/" + prefixPath.Trim('/') + "/";
        }
        else
        {
            prefixPath = "/"; // Dự phòng
        }

        // 2. Ghép tiền tố với tên file của trang hiện tại
        string baseUrl = prefixPath + "EM_ExType.aspx";


        // Thu thập filter hiện tại
        //var q = System.Web.HttpUtility.ParseQueryString(string.Empty);
        //q["kw"] = (ViewState["kw"] as string) ?? "";          // keyword đang hiệu lực
        //q["st"] = ddlStatus.SelectedValue ?? "";              // 狀態
        ////q["fa"] = ddlFilterAll.SelectedValue ?? "";           // 全部 (tùy bạn dùng cho field nào)
        //q["ds"] = dateStart.Text?.Trim() ?? "";               // dateStart
        //q["de"] = dateEnd.Text?.Trim() ?? "";                 // dateEnd
        //q["ps"] = DropDownPageSize.SelectedValue ?? "10";     // page size

        string BuildUrlForPage(int page)
        {
            // Đọc các filter từ URL hiện tại
            var q = System.Web.HttpUtility.ParseQueryString(Request.Url.Query);

            // Cập nhật lại trang và pagesize
            q["page"] = page.ToString();
            q["ps"] = DropDownPageSize.SelectedValue ?? "10"; // PageSize có thể lấy từ control vì nó đã được restore

            return BuildCorrectUrl(q);
        }

        // Phần code HTML không thay đổi, nó chỉ gọi BuildUrlForPage
        int prev = (currentPage > 1) ? currentPage - 1 : 1;
        sb.AppendFormat("<li class='page-item{0}'><a class='page-btn' href='{1}' aria-label='Previous'>&laquo;</a></li>",
            currentPage == 1 ? " disabled" : "", BuildUrlForPage(prev));

        int window = 2;
        int start = Math.Max(1, currentPage - window);
        int end = Math.Min(totalPages, currentPage + window);

        for (int p = start; p <= end; p++)
        {
            sb.AppendFormat("<li class='page-item{0}'><a class='page-btn' href='{1}'>{2}</a></li>",
                p == currentPage ? " active" : "", BuildUrlForPage(p), p);
        }

        int next = (currentPage < totalPages) ? currentPage + 1 : totalPages;
        sb.AppendFormat("<li class='page-item{0}'><a class='page-btn' href='{1}' aria-label='Next'>&raquo;</a></li>",
            currentPage == totalPages ? " disabled" : "", BuildUrlForPage(next));

        return sb.ToString();
    }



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




    #endregion




    #region LoadData

    private void LoadData()
    {
        var qs = Request.QueryString;

        // ---- 1) Đọc filter từ URL (Không đổi) ----
        //string keyword = qs["kw"] ?? "";
        //string status = qs["st"] ?? "";
        //string sDate = qs["ds"] ?? "";
        //string eDate = qs["de"] ?? "";

        int pageSize = 10;
        int.TryParse(qs["ps"], out pageSize);
        if (pageSize <= 0) pageSize = 10;

        int currentPage = 1;
        int.TryParse(qs["page"], out currentPage);
        if (currentPage <= 0) currentPage = 1;

        int rowStart = (currentPage - 1) * pageSize + 1;
        int rowEnd = currentPage * pageSize;


        // ---- 2) WHERE động (TÁCH RIÊNG) ----
        var whereCount = new StringBuilder(" WHERE 1=1 ");
        var whereList = new StringBuilder(" WHERE 1=1 ");


        //if (!string.IsNullOrEmpty(status))
        //{
        //    //whereCount.Append(" AND DS_Status = @Status ");
        //    //whereList.Append(" AND DS_Status = @Status ");
        //}

        //DateTime dtS, dtE;
        //bool hasStart = DateTime.TryParse(sDate, out dtS);
        //bool hasEnd = DateTime.TryParse(eDate, out dtE);

        //if (hasStart && !hasEnd)
        //{
        //    //whereCount.Append(" AND CONVERT(date, DS_Date) = @DateOnly ");
        //    //whereList.Append(" AND CONVERT(date, DS_Date) = @DateOnly ");
        //}
        //else if (hasStart && hasEnd)
        //{
        //    // Sửa WHERE
        //    //whereCount.Append(" AND DS_Date >= @DateStart AND DS_Date < DATEADD(day,1,@DateEnd) ");
        //    //whereList.Append(" AND DS_Date >= @DateStart AND DS_Date < DATEADD(day,1,@DateEnd) ");

        //}

        //if (!string.IsNullOrEmpty(keyword))
        //{
        //    //whereCount.Append(@" AND 
        //    //            (b.DS_ID LIKE @kw 
        //    //            OR LOWER(b.DS_CompanyName)    LIKE LOWER(@kw)
        //    //            ) 
        //    //        ");
        //    //
        //    //whereList.Append(@" AND 
        //    //        (b.DS_ID LIKE @kw 
        //    //        OR LOWER(b.DS_CompanyName)    LIKE LOWER(@kw)
        //    //        ) 
        //    //    ");
        //}

        // ---- 3) Đếm tổng record (SỬA LẠI: THÊM THAM SỐ TRỰC TIẾP) ----
        int total = 0;
        var dCount = new DB_Action();

        dCount.SQL_command = @"
            SELECT COUNT(1)
            FROM dk_ExType b
            " + whereCount.ToString();


        // Thêm các tham số cần thiết cho câu lệnh COUNT
        //if (!string.IsNullOrEmpty(status)) dCount.Paramet_cm.Add("@Status", status);
        //if (hasStart && !hasEnd) dCount.Paramet_cm.Add("@DateOnly", dtS.ToString("yyyy-MM-dd"));
        //if (hasStart && hasEnd)
        //{
        //    dCount.Paramet_cm.Add("@DateStart", dtS.ToString("yyyy-MM-dd"));
        //    dCount.Paramet_cm.Add("@DateEnd", dtE.ToString("yyyy-MM-dd"));

        //}
        //if (!string.IsNullOrEmpty(keyword)) dCount.Paramet_cm.Add("@kw", "%" + keyword + "%");

        SqlDataReader drCount = null;
        bool hasCountReader = false;
        try
        {
            drCount = dCount.DataReaderDB_parameters(dCount.SQL_command, dCount.Paramet_cm);
            hasCountReader = true;
            if (drCount != null && drCount.Read() && !drCount.IsDBNull(0))
                total = Convert.ToInt32(drCount[0]);
        }
        catch (Exception ex)
        {
            tool.HtmEnd("讀取資料失敗：" + ex.Message, 1, "");
            return;
        }
        finally
        {
            if (hasCountReader) dCount.DataReader_Dispose();
        }

        if (total == 0)
        {
            rptExType.DataSource = null;
            rptExType.DataBind();
            Lit_ExType.Text = BuildPagerHtml(0, pageSize, 1);
            return;
        }

        // ---- 4) Lấy dữ liệu trang hiện tại (SỬA LẠI: THÊM THAM SỐ TRỰC TIẾP) ----
        var sb = new StringBuilder();
        sb.Append(@"
        WITH CTE AS (
            SELECT
                ROW_NUMBER() OVER (ORDER BY b.ExType_Name DESC) AS rn,
                b.ExType_ID, b.ExType_Name, 
                b.ExType_Money, 
                --ISNULL(CONVERT(varchar(50), b.ExType_Money), '無限制') AS ExType_Money,
                b.ExType_AccountingCode, b.ExType_Config,
                b.ExType_Status AS StatusText
            FROM dk_ExType AS b
            ");
        //sb.Append(where.ToString());
        //sb.Append(whereList.ToString());

        sb.Append(@"
        )
        SELECT * FROM CTE WHERE rn BETWEEN @RowStart AND @RowEnd
    ");

        var dList = new DB_Action();
        dList.SQL_command = sb.ToString();

        // Thêm lại các tham số filter
        //if (!string.IsNullOrEmpty(status)) dList.Paramet_cm.Add("@Status", status);
        //if (hasStart && !hasEnd) dList.Paramet_cm.Add("@DateOnly", dtS.ToString("yyyy-MM-dd"));
        //if (hasStart && hasEnd)
        //{
        //    dList.Paramet_cm.Add("@DateStart", dtS.ToString("yyyy-MM-dd"));
        //    dList.Paramet_cm.Add("@DateEnd", dtE.ToString("yyyy-MM-dd"));
        //}
        //if (!string.IsNullOrEmpty(keyword)) dList.Paramet_cm.Add("@kw", "%" + keyword + "%");

        // Thêm tham số phân trang
        dList.Paramet_cm.Add("@RowStart", rowStart.ToString());
        dList.Paramet_cm.Add("@RowEnd", rowEnd.ToString());

        // Nạp dữ liệu
        DataTable dt = new DataTable();
        SqlDataReader drList = null;
        bool hasListReader = false;
        try
        {
            drList = dList.DataReaderDB_parameters(dList.SQL_command, dList.Paramet_cm);
            hasListReader = true;
            dt.Load(drList);
        }
        catch (Exception ex)
        {
            tool.HtmEnd("讀取清單失敗：" + ex.Message, 1, "");
            return;
        }
        finally
        {
            if (hasListReader) dList.DataReader_Dispose();
        }

        // bind
        rptExType.DataSource = dt;
        rptExType.DataBind();
        Lit_ExType.Text = BuildPagerHtml(total, pageSize, currentPage);
    }



    #endregion


    protected string GetStatusCss(object statusText)
    {
        string status = statusText == null ? "" : statusText.ToString();

        switch (status)
        {
            case "1":
                return "status-active";

            case "0":
                return "status-unactive";

            default:
                return "status-active";
        }
    }


    protected void FilterChanged(object sender, EventArgs e)
    {
        // Luôn reset về trang 1 khi thay đổi bộ lọc
        //RedirectWithFilters(1);
    }

    protected void Search(object sender, EventArgs e)
    {
        // Luôn reset về trang 1 khi nhấn nút tìm kiếm
        RedirectWithFilters(1);
    }



}
