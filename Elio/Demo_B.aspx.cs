using ClosedXML.Excel;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Drawing;
using DocumentFormat.OpenXml.Drawing.Spreadsheet;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Activities.Expressions;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;
using UglyToad.PdfPig.PdfFonts;
using A = DocumentFormat.OpenXml.Drawing;
using S = DocumentFormat.OpenXml.Spreadsheet;
using Xdr = DocumentFormat.OpenXml.Drawing.Spreadsheet;


public partial class Demo_B : System.Web.UI.Page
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

            // Tìm kiếm lần đầu
            //Search(null, null);

            // 1. Khôi phục trạng thái của các control từ URL
            //RestoreFiltersFromQuery();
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


    #region Build url and pagination
    /// <summary>
    /// Helper: Đọc các filter từ UI, tạo URL và thực hiện Redirect.
    /// post paramter to url when sort or pagination -> Ex:?q=10&ps=20 
    /// </summary>
    //private void RedirectWithFilters(int page)
    //{
    //    var q = System.Web.HttpUtility.ParseQueryString(string.Empty);
    //    q["page"] = page.ToString();
    //    q["ps"] = DropDownPageSize.SelectedValue ?? "10";
    //    q["st"] = ddlStatus.SelectedValue ?? "";
    //    q["ds"] = dateStart.Text?.Trim() ?? "";
    //    q["de"] = dateEnd.Text?.Trim() ?? "";
    //    q["kw"] = searchTxt.Text?.Trim() ?? ""; // Lấy keyword trực tiếp từ ô text

    //    // Dùng hàm BuildCorrectUrl đã có để tạo URL đầy đủ
    //    string targetUrl = BuildCorrectUrl(q);
    //    Response.Redirect(targetUrl);
    //}


    ///// <summary>
    ///// Đọc các tham số từ QueryString và cập nhật lại giá trị cho các control trên UI.
    ///// This function to read parameter from url -> Ex: ?q=10&ps=20
    ///// </summary>
    //private void RestoreFiltersFromQuery()
    //{
    //    var qs = Request.QueryString;
    //    if (qs["ps"] != null && DropDownPageSize.Items.FindByValue(qs["ps"]) != null)
    //        DropDownPageSize.SelectedValue = qs["ps"];
    //    else
    //        DropDownPageSize.SelectedValue = "10"; // Mặc định

    //    if (qs["st"] != null && ddlStatus.Items.FindByValue(qs["st"]) != null)
    //        ddlStatus.SelectedValue = qs["st"];

    //    dateStart.Text = qs["ds"] ?? "";
    //    dateEnd.Text = qs["de"] ?? "";
    //    searchTxt.Text = qs["kw"] ?? "";
    //}

    //// This function to show pagination
    //private string BuildPagerHtml(int totalRows, int pageSize, int currentPage)
    //{
    //    if (pageSize <= 0) pageSize = 10;
    //    int totalPages = (int)Math.Ceiling((totalRows * 1.0) / pageSize);
    //    if (totalPages <= 1) return string.Empty;

    //    var sb = new System.Text.StringBuilder();

    //    // Dùng đường dẫn hiện tại (an toàn khi đổi tên file)
    //    //string baseUrl = Request.Path;
    //    //string baseUrl = appRoot + "Booking_list.aspx";

    //    // --- THAY ĐỔI QUAN TRỌNG Ở ĐÂY ---

    //    // 1. Đọc tiền tố từ "appendStr" trong web.config
    //    string prefixPath = ConfigurationManager.AppSettings["appendStr"];
    //    if (!string.IsNullOrEmpty(prefixPath))
    //    {
    //        // Đảm bảo nó có dạng "/bpm/"
    //        prefixPath = "/" + prefixPath.Trim('/') + "/";
    //    }
    //    else
    //    {
    //        prefixPath = "/"; // Dự phòng
    //    }

    //    // 2. Ghép tiền tố với tên file của trang hiện tại
    //    string baseUrl = prefixPath + "Booking_list.aspx"; // Kết quả mong muốn: /bpm/Booking_list.aspx


    //    // Thu thập filter hiện tại
    //    //var q = System.Web.HttpUtility.ParseQueryString(string.Empty);
    //    //q["kw"] = (ViewState["kw"] as string) ?? "";          // keyword đang hiệu lực
    //    //q["st"] = ddlStatus.SelectedValue ?? "";              // 狀態
    //    ////q["fa"] = ddlFilterAll.SelectedValue ?? "";           // 全部 (tùy bạn dùng cho field nào)
    //    //q["ds"] = dateStart.Text?.Trim() ?? "";               // dateStart
    //    //q["de"] = dateEnd.Text?.Trim() ?? "";                 // dateEnd
    //    //q["ps"] = DropDownPageSize.SelectedValue ?? "10";     // page size

    //    string BuildUrlForPage(int page)
    //    {
    //        // Đọc các filter từ URL hiện tại
    //        var q = System.Web.HttpUtility.ParseQueryString(Request.Url.Query);

    //        // Cập nhật lại trang và pagesize
    //        q["page"] = page.ToString();
    //        q["ps"] = DropDownPageSize.SelectedValue ?? "10"; // PageSize có thể lấy từ control vì nó đã được restore

    //        return BuildCorrectUrl(q);
    //    }

    //    // Phần code HTML không thay đổi, nó chỉ gọi BuildUrlForPage
    //    int prev = (currentPage > 1) ? currentPage - 1 : 1;
    //    sb.AppendFormat("<li class='page-item{0}'><a class='page-link' href='{1}' aria-label='Previous'>&laquo;</a></li>",
    //        currentPage == 1 ? " disabled" : "", BuildUrlForPage(prev));

    //    int window = 2;
    //    int start = Math.Max(1, currentPage - window);
    //    int end = Math.Min(totalPages, currentPage + window);

    //    for (int p = start; p <= end; p++)
    //    {
    //        sb.AppendFormat("<li class='page-item{0}'><a class='page-link' href='{1}'>{2}</a></li>",
    //            p == currentPage ? " active" : "", BuildUrlForPage(p), p);
    //    }

    //    int next = (currentPage < totalPages) ? currentPage + 1 : totalPages;
    //    sb.AppendFormat("<li class='page-item{0}'><a class='page-link' href='{1}' aria-label='Next'>&raquo;</a></li>",
    //        currentPage == totalPages ? " disabled" : "", BuildUrlForPage(next));

    //    return sb.ToString();
    //}


    // This function build url > Ex: https://casear.58017888.com/bpm/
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





}
