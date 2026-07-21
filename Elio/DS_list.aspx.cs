using ClosedXML.Excel;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Drawing;
using DocumentFormat.OpenXml.Drawing.Spreadsheet;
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
using Xdr = DocumentFormat.OpenXml.Drawing.Spreadsheet;
using S = DocumentFormat.OpenXml.Spreadsheet;


public partial class DS_list : System.Web.UI.Page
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
            // Page size mặc định (nếu chưa chọn)
            if (DropDownPageSize.SelectedValue == null || DropDownPageSize.SelectedValue == "")
                DropDownPageSize.SelectedValue = "10";

            // Trạng thái mặc định: "狀態" (blank)
            if (ddlStatus.SelectedValue == null)
                ddlStatus.SelectedValue = "";

            // Tìm kiếm lần đầu
            //Search(null, null);

            // 1. Khôi phục trạng thái của các control từ URL
            RestoreFiltersFromQuery();

            // 2. Tải dữ liệu dựa trên các tham số từ URL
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


    #region Build url and pagination
    /// <summary>
    /// Helper: Đọc các filter từ UI, tạo URL và thực hiện Redirect.
    /// post paramter to url when sort or pagination -> Ex:?q=10&ps=20 
    /// </summary>
    private void RedirectWithFilters(int page)
    {
        var q = System.Web.HttpUtility.ParseQueryString(string.Empty);
        q["page"] = page.ToString();
        q["ps"] = DropDownPageSize.SelectedValue ?? "10";
        q["st"] = ddlStatus.SelectedValue ?? "";
        q["ds"] = dateStart.Text?.Trim() ?? "";
        q["de"] = dateEnd.Text?.Trim() ?? "";
        q["kw"] = searchTxt.Text?.Trim() ?? ""; // Lấy keyword trực tiếp từ ô text

        // Dùng hàm BuildCorrectUrl đã có để tạo URL đầy đủ
        string targetUrl = BuildCorrectUrl(q);
        Response.Redirect(targetUrl);
    }


    /// <summary>
    /// Đọc các tham số từ QueryString và cập nhật lại giá trị cho các control trên UI.
    /// This function to read parameter from url -> Ex: ?q=10&ps=20
    /// </summary>
    private void RestoreFiltersFromQuery()
    {
        var qs = Request.QueryString;
        if (qs["ps"] != null && DropDownPageSize.Items.FindByValue(qs["ps"]) != null)
            DropDownPageSize.SelectedValue = qs["ps"];
        else
            DropDownPageSize.SelectedValue = "10"; // Mặc định

        if (qs["st"] != null && ddlStatus.Items.FindByValue(qs["st"]) != null)
            ddlStatus.SelectedValue = qs["st"];

        dateStart.Text = qs["ds"] ?? "";
        dateEnd.Text = qs["de"] ?? "";
        searchTxt.Text = qs["kw"] ?? "";
    }

    // This function to show pagination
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
        string baseUrl = prefixPath + "Booking_list.aspx"; // Kết quả mong muốn: /bpm/Booking_list.aspx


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
        sb.AppendFormat("<li class='page-item{0}'><a class='page-link' href='{1}' aria-label='Previous'>&laquo;</a></li>",
            currentPage == 1 ? " disabled" : "", BuildUrlForPage(prev));

        int window = 2;
        int start = Math.Max(1, currentPage - window);
        int end = Math.Min(totalPages, currentPage + window);

        for (int p = start; p <= end; p++)
        {
            sb.AppendFormat("<li class='page-item{0}'><a class='page-link' href='{1}'>{2}</a></li>",
                p == currentPage ? " active" : "", BuildUrlForPage(p), p);
        }

        int next = (currentPage < totalPages) ? currentPage + 1 : totalPages;
        sb.AppendFormat("<li class='page-item{0}'><a class='page-link' href='{1}' aria-label='Next'>&raquo;</a></li>",
            currentPage == totalPages ? " disabled" : "", BuildUrlForPage(next));

        return sb.ToString();
    }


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


    #region Load Data
    /// <summary>
    /// Tải dữ liệu chính, đọc filter trực tiếp từ QueryString
    /// </summary>
    // THAY THẾ TOÀN BỘ HÀM NÀY
    private void LoadData()
    {
        var qs = Request.QueryString;

        // ---- 1) Đọc filter từ URL (Không đổi) ----
        string keyword = qs["kw"] ?? "";
        string status = qs["st"] ?? "";
        string sDate = qs["ds"] ?? "";
        string eDate = qs["de"] ?? "";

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


        if (!string.IsNullOrEmpty(status))
        {
            //where.Append(" AND DS_Status = @Status ");
            whereCount.Append(" AND DS_Status = @Status ");
            whereList.Append(" AND DS_Status = @Status ");
        }

        DateTime dtS, dtE;
        bool hasStart = DateTime.TryParse(sDate, out dtS);
        bool hasEnd = DateTime.TryParse(eDate, out dtE);

        if (hasStart && !hasEnd)
        {
            //where.Append(" AND DS_Date = @DateOnly ");
            whereCount.Append(" AND CONVERT(date, DS_Date) = @DateOnly ");
            whereList.Append(" AND CONVERT(date, DS_Date) = @DateOnly ");
        }
        else if (hasStart && hasEnd)
        {
            //where.Append(" AND Booking_MeetingDate BETWEEN @DateStart AND @DateEnd ");
            //whereCount.Append(" AND DS_Date >= @DateStart AND DS_Date <= @DateEnd ");
            //whereList.Append(" AND DS_Date >= @DateStart AND DS_Date <= @DateEnd ");

            // Sửa WHERE
            whereCount.Append(" AND DS_Date >= @DateStart AND DS_Date < DATEADD(day,1,@DateEnd) ");
            whereList.Append(" AND DS_Date >= @DateStart AND DS_Date < DATEADD(day,1,@DateEnd) ");

        }

        if (!string.IsNullOrEmpty(keyword))
        {
            //where.Append(@" AND (Booking_ID LIKE @kw OR Booking_Subject LIKE @kw OR Booking_MeetPeople LIKE @kw) "); MeetPeopleName
            whereCount.Append(@" AND 
                        (b.DS_ID LIKE @kw 
                        OR LOWER(b.DS_CompanyName)    LIKE LOWER(@kw)
                        ) 
                    ");

            //whereList.Append(@" AND (Booking_ID LIKE @kw OR Booking_Subject LIKE @kw OR Booking_MeetPeople LIKE @kw) ");
            whereList.Append(@" AND 
                    (b.DS_ID LIKE @kw 
                    OR LOWER(b.DS_CompanyName)    LIKE LOWER(@kw)
                    ) 
                ");
        }

        // ---- 3) Đếm tổng record (SỬA LẠI: THÊM THAM SỐ TRỰC TIẾP) ----
        int total = 0;
        var dCount = new DB_Action();
        //dCount.SQL_command = "SELECT COUNT(1) FROM dk_Booking " + where.ToString();
        //dCount.SQL_command = "SELECT COUNT(1) FROM dk_Booking " + whereCount.ToString();

        dCount.SQL_command = @"
            SELECT COUNT(1)
            FROM dk_DS b
            " + whereCount.ToString();


        // Thêm các tham số cần thiết cho câu lệnh COUNT
        if (!string.IsNullOrEmpty(status)) dCount.Paramet_cm.Add("@Status", status);
        if (hasStart && !hasEnd) dCount.Paramet_cm.Add("@DateOnly", dtS.ToString("yyyy-MM-dd"));
        if (hasStart && hasEnd)
        {
            dCount.Paramet_cm.Add("@DateStart", dtS.ToString("yyyy-MM-dd"));
            dCount.Paramet_cm.Add("@DateEnd", dtE.ToString("yyyy-MM-dd"));
            
        }
        if (!string.IsNullOrEmpty(keyword)) dCount.Paramet_cm.Add("@kw", "%" + keyword + "%");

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
            rptDelivery.DataSource = null;
            rptDelivery.DataBind();
            Lit_Delivery.Text = BuildPagerHtml(0, pageSize, 1);
            return;
        }

        // ---- 4) Lấy dữ liệu trang hiện tại (SỬA LẠI: THÊM THAM SỐ TRỰC TIẾP) ----
        var sb = new StringBuilder();
        sb.Append(@"
        WITH CTE AS (
            SELECT
                ROW_NUMBER() OVER (ORDER BY b.DS_Date DESC) AS rn,
                b.DS_ID, b.DS_Date, b.DS_OtherPerson, b.DS_CompanyName, b.DS_Goods,
                CONVERT(varchar(5), b.DS_TimeIn, 108) AS StartHHmm,
                CONVERT(varchar(5), b.DS_TimeOut,   108) AS EndHHmm,
                --b.DS_UserReceived, 
                u.USR002 AS Security,
                v.USR002 AS UserReceivedName,
                b.DS_Status,
                CASE b.DS_Status
                    WHEN 0 THEN N'pending' WHEN 1 THEN N'in'
                    WHEN 2 THEN N'received' WHEN 3 THEN N'out'
                    ELSE N''
                END AS StatusText
            FROM dk_DS AS b
            LEFT JOIN BASUSR as u on b.DS_UserScanIn = u.USR001
            LEFT JOIN BASUSR as v on b.DS_UserReceived = v.USR001

    ");
        //sb.Append(where.ToString());
        sb.Append(whereList.ToString());

        sb.Append(@"
        )
        SELECT * FROM CTE WHERE rn BETWEEN @RowStart AND @RowEnd
    ");

        var dList = new DB_Action();
        dList.SQL_command = sb.ToString();

        // Thêm lại các tham số filter
        if (!string.IsNullOrEmpty(status)) dList.Paramet_cm.Add("@Status", status);
        if (hasStart && !hasEnd) dList.Paramet_cm.Add("@DateOnly", dtS.ToString("yyyy-MM-dd"));
        if (hasStart && hasEnd)
        {
            dList.Paramet_cm.Add("@DateStart", dtS.ToString("yyyy-MM-dd"));
            dList.Paramet_cm.Add("@DateEnd", dtE.ToString("yyyy-MM-dd"));
        }
        if (!string.IsNullOrEmpty(keyword)) dList.Paramet_cm.Add("@kw", "%" + keyword + "%");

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
        rptDelivery.DataSource = dt;
        rptDelivery.DataBind();
        Lit_Delivery.Text = BuildPagerHtml(total, pageSize, currentPage);
    }

    #endregion


    #region Search - Filter

    // Handle for any filter changed
    protected void FilterChanged(object sender, EventArgs e)
    {
        // Luôn reset về trang 1 khi thay đổi bộ lọc
        RedirectWithFilters(1);
    }

    // Handle for button search
    protected void Search(object sender, EventArgs e)
    {
        // Luôn reset về trang 1 khi nhấn nút tìm kiếm
        RedirectWithFilters(1);
    }


    #endregion


    #region Modal detail
    // Một lớp đơn giản để chứa dữ liệu trả về cho client
    public class DeliveryDetails
    {
        public string DeliveryID { get; set; }
        public string Company { get; set; }
        public string DriverName { get; set; }
        public string DriverPhone { get; set; }
        public string DriverID { get; set; }
        public string Status { get; set; }
        public string OtherPerson { get; set; }
        public string VehicleNumber { get; set; }
        public string Goods { get; set; }
        public string ImgReceipt { get; set; }
        public string ImgSecurity { get; set; }

    }

    [WebMethod]
    public static string GetDeliveryDetails(string deliveryId)
    {
        var details = new DeliveryDetails();

        DB_Action d1 = new DB_Action();
        d1.SQL_command = @"
            SELECT 
                DS_ID, DS_CompanyName, DS_DriverName, DS_DriverID,
                DS_DriverPhone, DS_VehicleNumber, DS_Goods, DS_OtherPerson,
                DS_Status, DS_Date, DS_ReceiptImage , DS_ImageIn
            FROM dk_DS 
            WHERE DS_ID = @DS_ID";
        d1.Paramet_cm.Add("@DS_ID", deliveryId);

        SqlDataReader r1 = null;
        try
        {
            r1 = d1.DataReaderDB_parameters(d1.SQL_command, d1.Paramet_cm);
            if (r1.Read())
            {
                details.DeliveryID = r1["DS_ID"].ToString();
                details.Company = r1["DS_CompanyName"].ToString();
                details.DriverName = r1["DS_DriverName"].ToString();
                details.DriverPhone = r1["DS_DriverPhone"].ToString(); 
                details.DriverID = r1["DS_DriverID"].ToString();
                details.Status = r1["DS_Status"].ToString();
                details.OtherPerson = r1["DS_OtherPerson"].ToString();
                details.VehicleNumber = r1["DS_VehicleNumber"].ToString();
                details.Goods = r1["DS_Goods"].ToString();
                //details.ImgReceipt = r1["DS_ReceiptImage"].ToString();
                //details.ImgSecurity = r1["DS_ImageIn"].ToString();

                // lấy 2 ảnh ra
                //string receipt = r1["DS_ReceiptImage"].ToString();
                //string security = r1["DS_ImageIn"].ToString();

                // check null trước khi ToString để tránh lỗi
                string receipt = r1["DS_ReceiptImage"] == DBNull.Value ? "" : r1["DS_ReceiptImage"].ToString();
                string security = r1["DS_ImageIn"] == DBNull.Value ? "" : r1["DS_ImageIn"].ToString();

                string appRoot = ConfigurationManager.AppSettings["appendStr"] ?? "/";
                if (!appRoot.EndsWith("/")) // if not end with / then add /
                    appRoot += "/";

                if (!appRoot.StartsWith("/")) // if not start with / then add /
                    appRoot = "/" + appRoot;

                
                // nối path
                details.ImgReceipt = string.IsNullOrWhiteSpace(receipt)
                    ? ""
                    : VirtualPathUtility.ToAbsolute(appRoot + "Delivery/Receipt/" + receipt.Replace("\\", "/"));

                details.ImgSecurity = string.IsNullOrWhiteSpace(security)
                    ? ""
                    : VirtualPathUtility.ToAbsolute(appRoot + "Delivery/Security/" + security.Replace("\\", "/"));


            }
        }
        finally
        {
            if (r1 != null && !r1.IsClosed) r1.Close();
        }

        // Chuyển đối tượng thành chuỗi JSON và trả về
        return new JavaScriptSerializer().Serialize(details);
    }
    #endregion



    #region Export Excel
    /// <summary>
    /// Export toàn bộ dữ liệu theo filter hiện tại ra CSV UTF-8 (Excel mở được).
    /// </summary>

    #region helper function
    private static string SafeStr(object o) => o == null ? "" : o.ToString();
    private static string ToDate(object o)
    {
        if (o == null) return "";
        if (o is DateTime d) return d.ToString("yyyy/MM/dd");
        if (DateTime.TryParse(o.ToString(), out var d2)) return d2.ToString("yyyy/MM/dd");
        return o.ToString();
    }

    // escape theo delimiter đang dùng
    private static string EscapeCsv(string s, string delim)
    {
        if (string.IsNullOrEmpty(s)) return "";
        bool mustQuote = s.Contains(delim) || s.Contains("\"") || s.Contains("\r") || s.Contains("\n");
        s = s.Replace("\"", "\"\"");
        return mustQuote ? $"\"{s}\"" : s;
    }

    private Dictionary<string, string> LoadI18n(string lang, string ns)
    {
        string path = Server.MapPath($"~/locales/{lang}/{ns}.json");
        string json = File.ReadAllText(path, Encoding.UTF8);

        var obj = JObject.Parse(json);
        var dict = new Dictionary<string, string>();

        foreach (var prop in obj.Properties())
        {
            // ❗ CHỈ LẤY STRING, bỏ qua object / array
            if (prop.Value.Type == JTokenType.String)
            {
                dict[prop.Name] = prop.Value.ToString();
            }
        }

        return dict;
    }


    private JObject LoadI18nRaw(string lang, string ns)
    {
        string path = Server.MapPath($"~/locales/{lang}/{ns}.json");
        string json = File.ReadAllText(path, Encoding.UTF8);
        return JObject.Parse(json);
    }

    //private Cell Txt(string text)
    //{
    //    return new Cell
    //    {
    //        DataType = CellValues.InlineString,
    //        InlineString = new InlineString(
    //            new Text(text ?? "") { Space = SpaceProcessingModeValues.Preserve }
    //            new DocumentFormat.OpenXml.Spreadsheet.Text(text ?? "")
    //            {
    //                Space = SpaceProcessingModeValues.Preserve
    //            }
    //        )
    //    };
    //}

    // Dùng hàm này có unit để căn giữa ô
    private Cell Txt(string text, uint? styleIndex = null)
    {
        var cell = new Cell
        {
            DataType = CellValues.InlineString,
            InlineString = new InlineString(
                new DocumentFormat.OpenXml.Spreadsheet.Text(text ?? "")
                {
                    Space = SpaceProcessingModeValues.Preserve
                }
            )
        };

        if (styleIndex.HasValue)
            cell.StyleIndex = styleIndex.Value;

        return cell;
    }


    // hàm căn giữa
    private uint CreateCenterStyle(WorkbookPart wbPart)
    {
        WorkbookStylesPart stylePart = wbPart.AddNewPart<WorkbookStylesPart>();

        stylePart.Stylesheet = new S.Stylesheet(
            new S.Fonts(new S.Font()),
            new S.Fills(
                new S.Fill(new S.PatternFill { PatternType = S.PatternValues.None }),
                new S.Fill(new S.PatternFill { PatternType = S.PatternValues.Gray125 })
            ),
            new S.Borders(new S.Border()),
            new S.CellFormats(
                new S.CellFormat(),
                new S.CellFormat
                {
                    Alignment = new S.Alignment
                    {
                        Vertical = S.VerticalAlignmentValues.Center,    // theo chiều dọc
                        Horizontal = S.HorizontalAlignmentValues.Center // theo chiều ngang
                    },
                    ApplyAlignment = true
                }
            )
        );

        stylePart.Stylesheet.Save();
        return 1;
    }


    // Lấy image type
    private ImagePartType GetImagePartType(string imagePath)
    {
        string ext = System.IO.Path.GetExtension(imagePath).ToLowerInvariant();

        switch (ext)
        {
            case ".png":
                return ImagePartType.Png;

            case ".jpg":
            case ".jpeg":
                return ImagePartType.Jpeg;

            case ".gif":
                return ImagePartType.Gif;

            case ".bmp":
                return ImagePartType.Bmp;

            default:
                return ImagePartType.Jpeg;
        }
    }



    #endregion


    /// <summary>
    /// Truy vấn toàn bộ Booking theo filter hiện tại (KHÔNG phân trang) để export CSV
    /// Logic clone 100% từ LoadData()
    /// </summary>
    private DataTable QueryDSForExport(string status, string keyword, string sDate, string eDate)
    {
        var where = new StringBuilder(" WHERE 1=1 ");
        var d = new DB_Action();
        d.Paramet_cm.Clear();

        // ---- Status ----
        if (!string.IsNullOrEmpty(status))
        {
            where.Append(" AND b.DS_Status = @Status ");
            d.Paramet_cm.Add("@Status", status);
        }

        // ---- Date rule ----
        DateTime dtS, dtE;
        bool hasStart = DateTime.TryParse(sDate, out dtS);
        bool hasEnd = DateTime.TryParse(eDate, out dtE);

        if (hasStart && !hasEnd)
        {
            // Tìm đúng 1 ngày dtS.ToString("yyyy-MM-dd")
            where.Append(" AND b.DS_Date >= @DateStart AND b.DS_Date < @DateEnd ");
            d.Paramet_cm.Add("@DateStart", dtS.Date.ToString("yyyy-MM-dd"));
            d.Paramet_cm.Add("@DateEnd", dtS.Date.AddDays(1).ToString("yyyy-MM-dd"));
        }
        else if (hasStart && hasEnd)
        {
            // Tìm trong khoảng ngày
            where.Append(" AND b.DS_Date >= @DateStart AND b.DS_Date < @DateEnd ");
            d.Paramet_cm.Add("@DateStart", dtS.Date.ToString("yyyy-MM-dd"));
            d.Paramet_cm.Add("@DateEnd", dtE.Date.AddDays(1).ToString("yyyy-MM-dd")); // format chứ ko chỉ dùng ToString();
        }

        // ---- Keyword ----
        if (!string.IsNullOrEmpty(keyword))
        {
            where.Append(@" AND (
            b.DS_ID LIKE @kw
         OR LOWER(b.DS_CompanyName) LIKE LOWER(@kw)
        )");
            d.Paramet_cm.Add("@kw", "%" + keyword + "%");
        }

        // ---- SQL chính ----
        d.SQL_command = $@"
    SELECT
        b.DS_ID,
        b.DS_Date,
        b.DS_OtherPerson,
        b.DS_CompanyName,
        b.DS_Goods,
        --CONVERT(varchar(5), b.DS_TimeIn, 108) AS StartHHmm,
        --CONVERT(varchar(5), b.DS_TimeOut, 108) AS EndHHmm,
        --CONVERT(varchar(5), b.DS_TimeReceived, 108) AS Received,
        ISNULL(CONVERT(varchar(5), b.DS_TimeIn,       108), '') AS StartHHmm,
        ISNULL(CONVERT(varchar(5), b.DS_TimeOut,      108), '') AS EndHHmm,
        ISNULL(CONVERT(varchar(5), b.DS_TimeReceived, 108), '') AS Received,

        b.DS_Status,
        CASE b.DS_Status
            WHEN 0 THEN N'pending'
            WHEN 1 THEN N'in'
            WHEN 2 THEN N'received'
            WHEN 3 THEN N'out'
            ELSE N''
        END AS StatusText,
        --b.DS_UserScanIn,
        --b.DS_UserReceived,
        --b.DS_UserScanOut
        u.USR002 AS Security,
        v.USR002 AS UserReceivedName,
        s.USR002 AS UserScanOut,
        b.DS_ImageIn,
        b.DS_ReceiptImage
    FROM dk_DS b
    LEFT JOIN BASUSR as u on b.DS_UserScanIn = u.USR001
    LEFT JOIN BASUSR as v on b.DS_UserReceived = v.USR001
    LEFT JOIN BASUSR as s on b.DS_UserScanOut = s.USR001
    {where}
    ORDER BY b.DS_Date DESC, b.DS_ID DESC
    ";

        DataTable dt = new DataTable();
        SqlDataReader rdr = null;
        bool opened = false;

        try
        {
            rdr = d.DataReaderDB_parameters(d.SQL_command, d.Paramet_cm);
            opened = true;
            dt.Load(rdr);
        }
        finally
        {
            if (opened) d.DataReader_Dispose();
        }

        return dt;
    }


    // Export to .csv
    protected void btnExport_Click(object sender, EventArgs e)
    {
        try
        {
            // 🔹 Lấy filter giống LoadData (từ URL)
            var qs = Request.QueryString;
            string status = qs["st"] ?? "";
            string keyword = qs["kw"] ?? "";
            string sDate = qs["ds"] ?? "";
            string eDate = qs["de"] ?? "";

            var dt = QueryDSForExport(status, keyword, sDate, eDate);
            if (dt == null || dt.Rows.Count == 0)
            {
                ClientScript.RegisterStartupScript(this.GetType(), "noData",
                    "alert('目前沒有可匯出的資料');", true);
                return;
            }

            const string DELIM = ";";
            var sb = new StringBuilder();


            // Get lang from cookie
            string lang =
                Request.Cookies["lang"]?.Value
                ?? "en";


            // load namespace booking
            var i18n = LoadI18n(lang, "Booking_list");

            sb.AppendLine(string.Join(DELIM, new[] {
                i18n["th-BookingNo"],
                i18n["th-Room"],
                i18n["th-Purpose"],
                i18n["th-Company"],
                i18n["th-AppointmentDate"],
                i18n["th-Contacts"],
                i18n["th-Headcount"],
                i18n["th-Status"],
                i18n["th-InOut"]
            }));

            // ---- Header ----
            //sb.AppendLine(string.Join(DELIM, new[] {"ID",
            //"會議室","會議主題","公司名稱","日期與時間","申請人","人數","狀態","In/Out"
            //}));

            foreach (DataRow r in dt.Rows)
            {
                string dateStr = ToDate(r["Booking_MeetingDate"]);
                string startStr = SafeStr(r["StartHHmm"]);
                string endStr = SafeStr(r["EndHHmm"]);

                string TimeIn = SafeStr(r["TimeIn"]);
                string TimeOut = SafeStr(r["TimeOut"]);

                string dateTimeRange = string.IsNullOrEmpty(dateStr) ? ""
                    : (string.IsNullOrEmpty(startStr) && string.IsNullOrEmpty(endStr)
                        ? dateStr
                        : $"{dateStr} {startStr}~{endStr}");


                string TimeInOut = $"{TimeIn}-{TimeOut}";

                var row = new[]
                {
                SafeStr(r["Booking_ID"]),
                SafeStr(r["Booking_Room"]),
                SafeStr(r["Booking_Subject"]),
                SafeStr(r["Booking_CompanyName"]),
                dateTimeRange,
                SafeStr(r["MeetPeopleName"]),
                SafeStr(r["ParticipantCount"]),
                SafeStr(r["StatusText"]),
                TimeInOut
            };

                for (int i = 0; i < row.Length; i++)
                    row[i] = EscapeCsv(row[i], DELIM);

                sb.AppendLine(string.Join(DELIM, row));
            }

            string fileName = $"Booking_{DateTime.Now:yyyyMMdd_HHmmss}.csv";
            string encoded = Uri.EscapeDataString(fileName);

            Response.Clear();
            Response.ClearHeaders();
            Response.BufferOutput = true;
            Response.ContentType = "text/csv; charset=utf-8";
            Response.AddHeader("Content-Disposition", $"attachment; filename*=UTF-8''{encoded}");
            Response.ContentEncoding = Encoding.UTF8;

            // UTF-8 BOM cho Excel
            byte[] bom = new byte[] { 0xEF, 0xBB, 0xBF };
            Response.OutputStream.Write(bom, 0, bom.Length);

            using (var sw = new StreamWriter(Response.OutputStream, Encoding.UTF8, 1024, leaveOpen: true))
            {
                sw.Write(sb.ToString());
            }

            Response.Flush();
            Response.SuppressContent = true;
            HttpContext.Current.ApplicationInstance.CompleteRequest();
        }
        catch (Exception ex)
        {
            //ClientScript.RegisterStartupScript(this.GetType(), "expErr",
            //    "alert('匯出失敗，請稍後再試');", true);
            ClientScript.RegisterStartupScript(this.GetType(), "expErr",
        "alert('Export Error：" + ex.Message.Replace("'", "") + "');", true);
        }
    }

    // Export to .xls
    protected void btnExport_Click2(object sender, EventArgs e)
    {
        string status = ddlStatus.SelectedValue?.Trim() ?? "";
        string keyword = (ViewState["kw"] as string) ?? "";
        string sDate = dateStart.Text?.Trim();
        string eDate = dateEnd.Text?.Trim();

        var dt = QueryDSForExport(status, keyword, sDate, eDate);
        if (dt == null || dt.Rows.Count == 0)
        {
            ClientScript.RegisterStartupScript(this.GetType(), "noData",
                "alert('目前沒有可匯出的資料');", true);
            return;
        }

        const string DELIM = ";";
        // Get lang (ưu tiên i18next cookie)
        string lang =
            Request.Cookies["i18next"]?.Value
            ?? Request.Cookies["lang"]?.Value
            ?? "en";

        // Load namespace
        var i18n = LoadI18n(lang, "Booking_list");
        JObject i18nRaw = LoadI18nRaw(lang, "Booking_list");

        var sb = new StringBuilder();

        sb.AppendLine(string.Join(DELIM, new[] {
                i18n["th-BookingNo"],
                i18n["th-Room"],
                i18n["th-Purpose"],
                i18n["th-Company"],
                i18n["th-AppointmentDate"],
                i18n["th-Contacts"],
                i18n["th-Headcount"],
                i18n["th-Status"],
                i18n["th-InOut"]
            }));

        sb.Append("<html><head><meta charset='UTF-8'></head><body>");
        sb.Append("<table border='1' cellspacing='0' cellpadding='4'>");

        // Header in đậm
        sb.Append("<tr style='font-weight:bold;background:#eeeeee'>");
        //sb.Append("<th>會議室</th><th>會議主題</th><th>公司名稱</th><th>日期與時間</th><th>申請人</th><th>人數</th><th>狀態</th>");

        //sb.Append("<tr style='font-weight:bold;background:#eeeeee'>");
        sb.AppendFormat("<th>{0}</th>", i18n["th-BookingNo"]);
        sb.AppendFormat("<th>{0}</th>", i18n["th-Room"]);
        sb.AppendFormat("<th>{0}</th>", i18n["th-Purpose"]);
        sb.AppendFormat("<th>{0}</th>", i18n["th-Company"]);
        sb.AppendFormat("<th>{0}</th>", i18n["th-AppointmentDate"]);
        sb.AppendFormat("<th>{0}</th>", i18n["th-Contacts"]);
        sb.AppendFormat("<th>{0}</th>", i18n["th-Headcount"]);
        sb.AppendFormat("<th>{0}</th>", i18n["th-Status"]);
        sb.AppendFormat("<th>{0}</th>", i18n["th-InOut"]);

        //sb.Append("</tr>");


        sb.Append("</tr>");

        foreach (DataRow r in dt.Rows)
        {
            string statusKey = SafeStr(r["StatusText"]).ToLower(); // pending / confirmed ...

            string statusText =
                i18nRaw["booking"]?["status"]?[statusKey]?.ToString()
                ?? statusKey;


            string dateStr = ToDate(r["Booking_MeetingDate"]);
            string startStr = SafeStr(r["StartHHmm"]);
            string endStr = SafeStr(r["EndHHmm"]);
            string TimeIn = SafeStr(r["TimeIn"]);
            string TimeOut = SafeStr(r["TimeOut"]);

            string dateTimeRange = string.IsNullOrEmpty(dateStr) ? ""
                : (string.IsNullOrEmpty(startStr) && string.IsNullOrEmpty(endStr)
                    ? dateStr : $"{dateStr} {startStr}~{endStr}");
            string TimeInOut = $"{TimeIn}-{TimeOut}";

            sb.Append("<tr>");
            sb.AppendFormat("<td>{0}</td>", HttpUtility.HtmlEncode(SafeStr(r["Booking_ID"])));
            sb.AppendFormat("<td>{0}</td>", HttpUtility.HtmlEncode(SafeStr(r["Booking_Room"])));
            sb.AppendFormat("<td>{0}</td>", HttpUtility.HtmlEncode(SafeStr(r["Booking_Subject"])));
            sb.AppendFormat("<td>{0}</td>", HttpUtility.HtmlEncode(SafeStr(r["Booking_CompanyName"])));
            sb.AppendFormat("<td>{0}</td>", HttpUtility.HtmlEncode(dateTimeRange));
            sb.AppendFormat("<td>{0}</td>", HttpUtility.HtmlEncode(SafeStr(r["MeetPeopleName"])));
            sb.AppendFormat("<td style='mso-number-format:\\@'>{0}</td>", HttpUtility.HtmlEncode(SafeStr(r["ParticipantCount"])));
            //sb.AppendFormat("<td>{0}</td>", HttpUtility.HtmlEncode(SafeStr(r["StatusText"])));
            sb.AppendFormat("<td>{0}</td>", HttpUtility.HtmlEncode(SafeStr(statusText)));

            sb.AppendFormat("<td>{0}</td>", HttpUtility.HtmlEncode(TimeInOut));

            sb.Append("</tr>");
        }

        sb.Append("</table></body></html>");

        string fileName = $"Booking_{DateTime.Now:yyyyMMdd_HHmmss}.xls";
        string encoded = Uri.EscapeDataString(fileName);

        Response.Clear();
        Response.Buffer = true;
        Response.ContentType = "application/vnd.ms-excel";
        Response.AddHeader("Content-Disposition", $"attachment; filename*=UTF-8''{encoded}");
        Response.Write(sb.ToString());
        Response.Flush();
        Response.SuppressContent = true;
        HttpContext.Current.ApplicationInstance.CompleteRequest();
    }

    // Export to .xlsx
    protected void btnExport_Click3(object sender, EventArgs e)
    {

        // --- lấy filter ---
        var qs = Request.QueryString;
        string status = qs["st"] ?? "";
        string keyword = qs["kw"] ?? "";
        string sDate = qs["ds"] ?? "";
        string eDate = qs["de"] ?? "";

        var dt = QueryDSForExport(status, keyword, sDate, eDate);
        if (dt == null || dt.Rows.Count == 0)
        {
            ClientScript.RegisterStartupScript(this.GetType(), "noData",
                "alert('目前沒有可匯出的資料');", true);
            return;
        }

        // --- i18n ---
        string lang = Request.Cookies["lang"]?.Value ?? "en";
        var i18n = LoadI18n(lang, "DS_list");
        JObject i18nRaw = LoadI18nRaw(lang, "DS_list");

        string fileName = $"Delivery_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";

        Response.Clear();
        Response.ContentType =
            "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
        Response.AddHeader(
            "Content-Disposition",
            $"attachment; filename*=UTF-8''{Uri.EscapeDataString(fileName)}"
        );

        using (var ms = new MemoryStream())
        {
            using (SpreadsheetDocument doc =
                SpreadsheetDocument.Create(ms, SpreadsheetDocumentType.Workbook))
            {
                // ===== Workbook =====
                WorkbookPart wbPart = doc.AddWorkbookPart();
                wbPart.Workbook = new Workbook();

                uint centerStyleIndex = CreateCenterStyle(wbPart); // dùng cho căn giữa ô


                WorksheetPart wsPart = wbPart.AddNewPart<WorksheetPart>();
                SheetData sheetData = new SheetData();
                //wsPart.Worksheet = new Worksheet(sheetData);

                // set độ rộng cho cột ảnh
                Columns columns = new Columns();
                columns.Append(new Column { Min = 9, Max = 9, Width = 18, CustomWidth = true }); 
                columns.Append(new Column { Min = 12, Max = 12, Width = 18, CustomWidth = true }); 
                // min với max nghĩa là từ cột a -> cột b, nếu để min 9 và max 12 nghĩa là set width cho các cột từ 9 đến 12 luôn
                // còn nếu min với max chung giá trị thì chỉ set width cho cột đó, ví dụ min và max đều là 9 thì width chỉ áp dụng cho cột 9


                wsPart.Worksheet = new Worksheet(columns, sheetData);


                Sheets sheets = doc.WorkbookPart.Workbook.AppendChild(new Sheets());
                sheets.Append(new Sheet
                {
                    Id = doc.WorkbookPart.GetIdOfPart(wsPart),
                    SheetId = 1,
                    Name = "Delivery"
                });

                

                // ===== Header =====
                Row header = new Row();
                header.Append(
                    Txt(i18n["th-DeliveryNo"]),
                    Txt(i18n["th-date"]),
                    Txt(i18n["th-companyname"]),
                    Txt(i18n["th-goods"]),
                    Txt(i18n["th-Headcount"]),
                    Txt(i18n["th-Status"]),
                    Txt(i18n["th-timein"]),
                    Txt(i18n["th-Scanner"]),
                    Txt(i18n["th-ImageIn"]), // anh vào
                    Txt(i18n["th-timereceived"]),
                    Txt(i18n["th-userreceived"]),
                    Txt(i18n["th-ReceiptImage"]), // anh nhan
                    Txt(i18n["th-timeout"]),
                    Txt(i18n["th-Scanner"])
                );
                sheetData.Append(header);


                uint rowIndex = 2; // dùng biến này cho chèn ảnh

                // ===== Data =====
                foreach (DataRow r in dt.Rows)
                {
                    string statusKey = SafeStr(r["StatusText"]).ToLower();
                    string statusText =
                            i18nRaw["delivery"]?["status"]?[statusKey]?.ToString()
                            ?? statusKey;

                    string dateStr = ToDate(r["DS_Date"]);
                    string timeIn = SafeStr(r["StartHHmm"]);
                    string timeOut = SafeStr(r["EndHHmm"]);
                    string received = SafeStr(r["Received"]);

                    // Khai báo độ cao của row
                    Row row = new Row { RowIndex = rowIndex, Height = 90, CustomHeight = true };

                    //Row row = new Row();
                    row.Append(
                        // Biến thứ 2 của txt để căn giữa ô
                        Txt(SafeStr(r["DS_ID"]), centerStyleIndex),
                        Txt(SafeStr(dateStr), centerStyleIndex),
                        Txt(SafeStr(r["DS_CompanyName"]), centerStyleIndex),
                        Txt(SafeStr(r["DS_Goods"]), centerStyleIndex),
                        Txt(SafeStr(r["DS_OtherPerson"]), centerStyleIndex),
                        Txt(SafeStr(statusText), centerStyleIndex),
                        Txt(timeIn, centerStyleIndex),
                        Txt(SafeStr(r["Security"]), centerStyleIndex),
                        Txt(""), // ảnh vào
                        Txt(received, centerStyleIndex),
                        Txt(SafeStr(r["UserReceivedName"]), centerStyleIndex),
                        Txt(""), // ảnh nhận
                        Txt(timeOut, centerStyleIndex),
                        Txt(SafeStr(r["UserScanOut"]), centerStyleIndex)

                    );
                    sheetData.Append(row);

                    // 2 biến này sẽ lấy path ảnh trong db
                    string securityImg = SafeStr(r["DS_ImageIn"]);
                    string receiptImg = SafeStr(r["DS_ReceiptImage"]);

                    // sau đó nối nó với path thực tế trong project để lấy ảnh ra được
                    string securityPath = string.IsNullOrWhiteSpace(securityImg)
                        ? ""
                        : Server.MapPath("~/Delivery/Security/" + securityImg.Replace("\\", "/"));

                    string receiptPath = string.IsNullOrWhiteSpace(receiptImg)
                        ? ""
                        : Server.MapPath("~/Delivery/Receipt/" + receiptImg.Replace("\\", "/"));

                    // Xử dụng hàm này để xoay ảnh theo EXIF trước khi chèn vào Excel 
                    // xử dụng hàm này để format ảnh lại dọc vì nếu ko dùng nó sẽ xoay ngang
                    // về bản chất thì ảnh gốc nó bị xoay ngang nên khi xuất ra excel mình mới cần xoay lại
                    // còn lúc hiển thị trên giao diện web thì metadata đã tự điều chỉnh để hiện dọc
                    string securityExportPath = NormalizeImageOrientation(securityPath);
                    string receiptExportPath = NormalizeImageOrientation(receiptPath);

                    //AddImageToWorksheet(wsPart, securityPath, (int)rowIndex, 9, 900000, 900000); // 9 là số cột hiển thị
                    //AddImageToWorksheet(wsPart, receiptPath, (int)rowIndex, 12, 900000, 900000);  // 12 là số cột hiển thị
                    AddImageToWorksheet(wsPart, securityExportPath, (int)rowIndex, 9, 900000, 900000); // 900000 1 là width ảnh
                    AddImageToWorksheet(wsPart, receiptExportPath, (int)rowIndex, 12, 900000, 900000); // 900000 2 là height ảnh
                    // width và height của ảnh còn phụ thuộc vào width cùa cột và height của row, nếu ảnh lớn hơn sẽ tràn ra khỏi cột-hàng

                    rowIndex++;

                }

                wbPart.Workbook.Save();
            }

            ms.WriteTo(Response.OutputStream);
        }


        Response.Flush();
        Response.SuppressContent = true;
        HttpContext.Current.ApplicationInstance.CompleteRequest();


        
    }



    // hàm phụ add ảnh vào ô excel
    private void AddImageToWorksheet(
    WorksheetPart worksheetPart,
    string imagePath,
    int rowIndex,
    int columnIndex,
    long widthEmu,
    long heightEmu)
    {
        // kiểm tra path ảnh xem có isnull?
        if (string.IsNullOrWhiteSpace(imagePath) || !File.Exists(imagePath))
            return;

        // tạo vùng hiện ảnh vì ảnh sẽ nằm trong DrawingsPart, còn text thì nằm trong SheetData
        DrawingsPart drawingsPart;

        if (worksheetPart.DrawingsPart == null)
        {
            drawingsPart = worksheetPart.AddNewPart<DrawingsPart>();
            // nói với worksheet rằng sheet có ảnh để worksheet biết
            worksheetPart.Worksheet.Append(new Drawing
            {
                Id = worksheetPart.GetIdOfPart(drawingsPart)
            });
            worksheetPart.Worksheet.Save();

            drawingsPart.WorksheetDrawing = new Xdr.WorksheetDrawing();
        }
        else
        {
            drawingsPart = worksheetPart.DrawingsPart;
        }

        // đoạn này lấy path ảnh đề nhúng vào excel (binary)
        //ImagePart imagePart = drawingsPart.AddImagePart(ImagePartType.Png);
        ImagePart imagePart = drawingsPart.AddImagePart(GetImagePartType(imagePath)); // nhúng theo image type

        using (FileStream stream = new FileStream(imagePath, FileMode.Open, FileAccess.Read))
        {
            imagePart.FeedData(stream);
        }

        // lấy relationshipId của ảnh (relationshipId do excel quản lý)
        string relationshipId = drawingsPart.GetIdOfPart(imagePart);
        
        // Tạo ID cho ảnh 
        uint drawingId = (uint)(drawingsPart.WorksheetDrawing.ChildElements.Count + 1);

        // xác định vị trí ảnh để chèn vào ô (giống như vẽ ảnh)
        var twoCellAnchor = new Xdr.TwoCellAnchor(
            // ColumnOffset càng tăng thì ảnh sẽ đi sang phải (nếu 0 thì sát mép)
            // RowOffset càng tăng thì ảnh sẽ đi xuống dưới (nếu 0 thì sát mép)
            // FromMarker là điểm đầu (left - top)
            new Xdr.FromMarker(
                new Xdr.ColumnId((columnIndex - 1).ToString()),
                new Xdr.ColumnOffset("0"), 
                new Xdr.RowId((rowIndex - 1).ToString()),
                new Xdr.RowOffset("0")
            ),
            // ToMarker là điểm cuối ( right - bottom)
            new Xdr.ToMarker(
                new Xdr.ColumnId(columnIndex.ToString()),
                new Xdr.ColumnOffset("0"),
                new Xdr.RowId(rowIndex.ToString()),
                new Xdr.RowOffset("0")
            ),
            new Xdr.Picture(
                new Xdr.NonVisualPictureProperties(
                    new Xdr.NonVisualDrawingProperties
                    {
                        Id = drawingId,
                        Name = "Picture " + drawingId
                    },
                    new Xdr.NonVisualPictureDrawingProperties(
                        new A.PictureLocks { NoChangeAspect = true } //giữ tỉ lệ ảnh
                    )
                ),
                new Xdr.BlipFill(
                    new A.Blip
                    {
                        Embed = relationshipId,
                        CompressionState = A.BlipCompressionValues.Print
                    },
                    new A.Stretch(new A.FillRectangle())
                ),
                new Xdr.ShapeProperties(
                    new A.Transform2D(
                        new A.Offset { X = 0, Y = 0 },
                        new A.Extents { Cx = widthEmu, Cy = heightEmu }
                    ),
                    new A.PresetGeometry(new A.AdjustValueList())
                    {
                        Preset = A.ShapeTypeValues.Rectangle
                    }
                )
            ),
            new Xdr.ClientData()
        );

        // thêm đối tượng ảnh vào worksheet
        drawingsPart.WorksheetDrawing.Append(twoCellAnchor);
        drawingsPart.WorksheetDrawing.Save();
    }


    // hàm phụ để xoay ảnh theo EXIF trước khi chèn vào Excel (nếu cần)
    private string NormalizeImageOrientation(string imagePath)
    {
        // check path of image isnull?
        if (string.IsNullOrWhiteSpace(imagePath) || !File.Exists(imagePath))
            return imagePath;

        using (System.Drawing.Image img = System.Drawing.Image.FromFile(imagePath))
        {
            const int orientationId = 0x0112; // ID chuẩn của EXIF Orientation.

            // kiểm tra ảnh có chứa thông tin orientation hay ko?
            if (img.PropertyIdList.Contains(orientationId))
            {
                // Lấy giá trị orientation từ metadata.
                var prop = img.GetPropertyItem(orientationId);
                int orientation = BitConverter.ToUInt16(prop.Value, 0);

                switch (orientation)
                {
                    //1 = bình thường
                    //3 = xoay 180 độ
                    //6 = xoay 90 độ
                    //8 = xoay 270 độ
                    case 3:
                        img.RotateFlip(System.Drawing.RotateFlipType.Rotate180FlipNone);
                        break;
                    case 6:
                        img.RotateFlip(System.Drawing.RotateFlipType.Rotate90FlipNone);
                        break;
                    case 8:
                        img.RotateFlip(System.Drawing.RotateFlipType.Rotate270FlipNone);
                        break;
                }

                // Sau khi xoay ảnh thật rồi, phải xóa metadata orientation.
                img.RemovePropertyItem(orientationId);
            }

            // tạo file tạm lưu ảnh đã xoay để tránh làm thay đổi ảnh gốc
            //string tempPath = System.IO.Path.Combine(
            //    System.IO.Path.GetTempPath(),
            //    Guid.NewGuid().ToString("N") + System.IO.Path.GetExtension(imagePath)
            //);

            string tempPath = System.IO.Path.Combine(
    System.IO.Path.GetTempPath(),
    Guid.NewGuid().ToString("N") + ".jpg"
);

            // lưu ảnh tạm và trả về đường dẫn
            img.Save(tempPath);
            return tempPath;
        }
    }





    #endregion



    /// <summary>
    /// DeleteSelected:
    /// - Đọc danh sách ID được tick từ form (name="row-check").
    /// - Nếu rỗng -> cảnh báo.
    /// - Tạo câu DELETE ... WHERE MRBooking_ID IN (@id0,@id1,...)
    /// - Thực thi bằng DB_Action.DataReaderUpdateAction_Parameter(..., action=4)
    /// - Thông báo kết quả và reload list.
    /// </summary>
    protected void DeleteSelected(object sender, EventArgs e)
    {

        // 1) Lấy các ID được tick
        var ids = new List<string>();
        var checkedValues = Request.Form.GetValues("row-check"); // name="row-check"
        if (checkedValues != null)
        {
            foreach (var v in checkedValues)
            {
                var id = (v ?? "").Trim();
                if (!string.IsNullOrEmpty(id))
                    ids.Add(id);
            }
        }

        if (ids.Count == 0)
        {
            tool.HtmEnd("請先勾選要刪除的資料 (Please select row to delete)", 1, "");
            return;
        }

        // 2) Build câu lệnh DELETE với tham số hoá
        var d1 = new DB_Action();
        d1.Paramet_cm.Clear();

        var sb = new StringBuilder();
        sb.Append("DELETE FROM dk_DS WHERE DS_ID IN (");

        for (int i = 0; i < ids.Count; i++)
        {
            string p = "@id" + i;
            if (i > 0) sb.Append(",");
            sb.Append(p);
            d1.Paramet_cm.Add(p, ids[i].ToString());
        }
        sb.Append(")");

        d1.SQL_command = sb.ToString();

        // 3) Thực thi (action=4: delete, trả về số dòng ảnh hưởng)
        string status = d1.DataReaderUpdateAction_Parameter(d1.SQL_command, d1.Paramet_cm, 4);

        int affected = 0;
        int.TryParse(status, out affected);

        if (affected > 0)
        {
            //tool.HtmEnd($"刪除成功，共 {affected} 筆。", 2, appRoot + "Booking_list.aspx");
            tool.HtmEnd($"刪除成功，共 {affected} 筆。", 2, "DS_list.aspx");

        }
        else
        {
            tool.HtmEnd("刪除失敗，請再試一次。", 2, "");
        }
    }



}
