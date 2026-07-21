using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using Newtonsoft.Json.Linq;
using System;
using System.Activities.Statements;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO; // <-- For export excel
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class MeetingRes_list : System.Web.UI.Page
{
    // === 基本參數（對齊 Auditing_Group_list 寫法） ===
    public int PageSize = 10;   // 預設每頁筆數（對齊另一頁）
    public int thisPage = 1;    // 目前頁碼
    tool tool = new tool();
    string af_Account = "";


    // ĐỌC GIÁ TRỊ TỪ WEB.CONFIG VÀ LƯU VÀO BIẾN NÀY
    private readonly string appRoot = ConfigurationManager.AppSettings["ApplicationRootPath"] ?? "/";
    private readonly string WriteLog = ConfigurationManager.AppSettings["WriteLog"] ?? "0";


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

            // 1. Khôi phục trạng thái của các control từ URL
            RestoreFiltersFromQuery();

            // 2. Tải dữ liệu dựa trên các tham số từ URL
            LoadData();
        }
    }


    #region Golbal function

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



    #region Helper



    // use it to change language header in export excel
    private JObject LoadI18nRaw(string lang, string ns)
    {
        string path = Server.MapPath($"~/locales/{lang}/{ns}.json");
        string json = File.ReadAllText(path, Encoding.UTF8);
        return JObject.Parse(json);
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
        string baseUrl = prefixPath + "MeetingRes_list.aspx"; // Kết quả mong muốn: /bpm/Booking_list.aspx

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
    //private string BuildCorrectUrl(System.Collections.Specialized.NameValueCollection queryStringCollection)
    //{
    //    // --> Cách mới:
    //    // 1️⃣ Lấy scheme thực (ưu tiên lấy từ reverse proxy → ngrok, cloudflare, nginx...)
    //    string scheme = Request.Headers["X-Forwarded-Proto"] ?? Request.Url.Scheme;

    //    // 2️⃣ Lấy authority thực (IP/host + port)
    //    // X-Forwarded-Host nếu có → dùng cho proxy
    //    string authority = Request.Headers["X-Forwarded-Host"] ?? Request.Url.Authority;

    //    // Logic "vàng" để xây dựng lại path
    //    string prefixPath = ConfigurationManager.AppSettings["appendStr"];
    //    if (!string.IsNullOrEmpty(prefixPath))
    //    {
    //        prefixPath = "/" + prefixPath.Trim('/') + "/"; // Đảm bảo có dạng /bpm/
    //    }
    //    else
    //    {
    //        prefixPath = "/";
    //    }

    //    // Lấy tên file từ Request.Path
    //    string pageFileName = System.IO.Path.GetFileName(Request.Path);

    //    // Ghép lại để có đường dẫn hoàn chỉnh
    //    string fullPath = prefixPath + pageFileName;

    //    // Ghép lại tất cả thành URL tuyệt đối, chính xác
    //    return $"{scheme}://{authority}{fullPath}?{queryStringCollection.ToString()}";
    //}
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

        // ---- 2) WHERE động (Không đổi) ----
        var where = new StringBuilder(" WHERE 1=1 ");

        if (!string.IsNullOrEmpty(status))
        {
            where.Append(" AND m.MRBooking_Status = @Status ");
        }

        DateTime dtS, dtE;
        bool hasStart = DateTime.TryParse(sDate, out dtS);
        bool hasEnd = DateTime.TryParse(eDate, out dtE);

        if (hasStart && !hasEnd)
        {
            where.Append(" AND m.MRBooking_MeetingDate = @DateOnly ");
        }
        else if (hasStart && hasEnd)
        {
            where.Append(" AND m.MRBooking_MeetingDate BETWEEN @DateStart AND @DateEnd ");
        }

        if (!string.IsNullOrEmpty(keyword))
        {
            where.Append(@"
                            AND (
                                  m.MRBooking_Subject      LIKE @kw
                               OR m.MRBooking_CompanyName  LIKE @kw
                               OR m.MRBooking_Applicant    LIKE @kw
                               OR m.MRBooking_Room         LIKE @kw
                            )");
        }


        // ---- 3) Đếm tổng record (SỬA LẠI: THÊM THAM SỐ TRỰC TIẾP) ----
        int total = 0;
        var dCount = new DB_Action();
        //        dCount.SQL_command = @"
        //SELECT COUNT(1)
        //FROM (
        //    SELECT ISNULL(m.MRBooking_GroupId, CAST(m.MRBooking_ID AS varchar)) AS g
        //    FROM dk_MRBooking m
        //" + where.ToString() + @"
        //    GROUP BY ISNULL(m.MRBooking_GroupId, CAST(m.MRBooking_ID AS varchar))
        //) T
        //";
        dCount.SQL_command = @"
SELECT COUNT(1)
FROM (
    SELECT
        ISNULL(NULLIF(LTRIM(RTRIM(m.MRBooking_GroupId)),''), CAST(m.MRBooking_ID AS varchar)) AS g
    FROM dk_MRBooking m
JOIN BASUSR u ON u.USR011 = m.MRBooking_Applicant
" + where.ToString() + @"
    GROUP BY
        ISNULL(NULLIF(LTRIM(RTRIM(m.MRBooking_GroupId)),''), CAST(m.MRBooking_ID AS varchar))
) T
";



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
            // Write log into Dir /Logs/
            if (WriteLog == "1")
            {
                Logger.Write(ex.Message, "MeetingRes_list");
            }
            tool.HtmEnd("讀取資料失敗：" + ex.Message, 1, "");
            return;
        }
        finally
        {
            if (hasCountReader) dCount.DataReader_Dispose();
        }

        if (total == 0)
        {
            rptMeetingRes.DataSource = null;
            rptMeetingRes.DataBind();
            Lit_MeetingResPage.Text = BuildPagerHtml(0, pageSize, 1);
            return;
        }


        int totalPages = (int)Math.Ceiling(total * 1.0 / pageSize);
        if (totalPages <= 0) totalPages = 1;

        if (currentPage > totalPages)
        {
            RedirectWithFilters(totalPages); // hoặc RedirectWithFilters(1)
            return;
        }



        // 4) Lấy dữ liệu trang hiện tại
        //string countIn = @"CASE WHEN m.MRBooking_UserJoin IS NULL OR LTRIM(RTRIM(m.MRBooking_UserJoin)) = '' 
        //             THEN 0 ELSE (LEN(m.MRBooking_UserJoin) - LEN(REPLACE(m.MRBooking_UserJoin, ',', '')) + 1) END";
        //string countOut = @"CASE WHEN m.MRBooking_OtherUser IS NULL OR LTRIM(RTRIM(m.MRBooking_OtherUser)) = '' 
        //              THEN 0 ELSE (LEN(m.MRBooking_OtherUser) - LEN(REPLACE(m.MRBooking_OtherUser, ',', '')) + 1) END";


        // ---- 4) Lấy dữ liệu trang hiện tại (SỬA LẠI: THÊM THAM SỐ TRỰC TIẾP) ----
        var sb = new StringBuilder();

        sb.Append(@"
WITH Base AS (
    SELECT
        m.MRBooking_ID,
        m.MRBooking_GroupId,
        ISNULL(NULLIF(LTRIM(RTRIM(m.MRBooking_GroupId)),''), CAST(m.MRBooking_ID AS varchar)) AS DisplayGroupKey,

        m.MRBooking_Room,
        m.MRBooking_Subject,
        m.MRBooking_CompanyName,
        m.MRBooking_MeetingDate,
        m.MRBooking_StartTime,
        m.MRBooking_EndTime,
        m.MRBooking_Applicant,
        m.MRBooking_Status,
            CASE m.MRBooking_Status
                WHEN 0 THEN 'pending' 
                WHEN 1 THEN 'approved'
                WHEN 2 THEN 'cancel'
                WHEN 3 THEN 'notapprove'
                ELSE ''
            END AS Status,
        m.MRBooking_UserJoin,
        m.MRBooking_OtherUser,
        u.USR002 AS ApplicantName
    FROM dk_MRBooking m
    JOIN BASUSR u ON u.USR011 = m.MRBooking_Applicant
");

        sb.Append(where.ToString());

        sb.Append(@"
),
ParticipantsOnce AS (
    SELECT
        b.DisplayGroupKey,
        TotalParticipants =
            (CASE
                WHEN b.MRBooking_Applicant IS NULL OR LTRIM(RTRIM(b.MRBooking_Applicant)) = ''
                THEN 0
                ELSE (LEN(b.MRBooking_Applicant) - LEN(REPLACE(b.MRBooking_Applicant, ',', '')) + 1)
             END)
            +
            (CASE
                WHEN b.MRBooking_OtherUser IS NULL OR LTRIM(RTRIM(b.MRBooking_OtherUser)) = ''
                THEN 0
                ELSE (LEN(b.MRBooking_OtherUser) - LEN(REPLACE(b.MRBooking_OtherUser, ',', '')) + 1)
             END)
    FROM (
        SELECT
            *,
            ROW_NUMBER() OVER (
                PARTITION BY NULLIF(LTRIM(RTRIM(MRBooking_GroupId)),'')
                ORDER BY MRBooking_ID
            ) AS grp_rn
        FROM Base
    ) b
    WHERE
        -- booking single: still get groupid null
        b.MRBooking_GroupId IS NULL OR LTRIM(RTRIM(b.MRBooking_GroupId)) = ''
        OR
        -- booking group: just get 1 line for group
        b.grp_rn = 1
),
Grouped AS (
    SELECT
        b.DisplayGroupKey,

        MIN(b.MRBooking_ID) AS MRBooking_ID,
        MIN(b.MRBooking_Room) AS MRBooking_Room,
        MIN(b.MRBooking_Subject) AS MRBooking_Subject,
        MIN(b.MRBooking_CompanyName) AS MRBooking_CompanyName,

        MIN(b.MRBooking_MeetingDate) AS StartDate,
        MAX(b.MRBooking_MeetingDate) AS EndDate,

        -- meeting time for single booking
        MIN(b.MRBooking_MeetingDate) AS MRBooking_MeetingDate,

        CONVERT(varchar(5), MIN(b.MRBooking_StartTime), 108) AS StartHHmm,
        CONVERT(varchar(5), MAX(b.MRBooking_EndTime), 108) AS EndHHmm,

        MIN(b.MRBooking_Applicant) AS MRBooking_Applicant,

        -- ✅ Count data in groupid which data have status is pending (dont get which status pending in the past) |> just use for debug (can delete)
        SUM(CASE WHEN b.MRBooking_Status = 0 
          AND b.MRBooking_MeetingDate >= CONVERT(date, GETDATE()) THEN 1 ELSE 0 END) AS PendingCount,
        SUM(CASE WHEN b.MRBooking_Status = 1 
          AND b.MRBooking_MeetingDate >= CONVERT(date, GETDATE()) THEN 1 ELSE 0 END) AS ApproveFutureCount,

        CASE
            WHEN MAX(NULLIF(LTRIM(RTRIM(b.MRBooking_GroupId)), '')) IS NOT NULL
            THEN 1
            ELSE 0
        END AS IsLongTerm,

        -- ✅ statusCount: just have data which is not in the past
        CASE
            WHEN MAX(NULLIF(LTRIM(RTRIM(b.MRBooking_GroupId)), '')) IS NOT NULL
                 AND SUM(CASE WHEN b.MRBooking_Status = 0
                               AND b.MRBooking_MeetingDate >= CONVERT(date, GETDATE())
                              THEN 1 ELSE 0 END) > 0
            THEN SUM(CASE WHEN b.MRBooking_Status = 0
                           AND b.MRBooking_MeetingDate >= CONVERT(date, GETDATE())
                          THEN 1 ELSE 0 END)
            ELSE NULL
        END AS StatusCount,
        
        -- ✅ statusKey: use for change language
        CASE
            -- group booking: status pending not expired in groupid
            WHEN MAX(NULLIF(LTRIM(RTRIM(b.MRBooking_GroupId)), '')) IS NOT NULL
                 AND SUM(CASE WHEN b.MRBooking_Status = 0
                               AND b.MRBooking_MeetingDate >= CONVERT(date, GETDATE())
                              THEN 1 ELSE 0 END) > 0
            THEN 'reservation_pending'
        
            -- booking single (dont have groupid): just show normal status 
            WHEN MAX(NULLIF(LTRIM(RTRIM(b.MRBooking_GroupId)), '')) IS NULL
            THEN
                CASE MIN(b.MRBooking_Status)
                    WHEN 0 THEN 'pending'
                    WHEN 1 THEN 'approved'
                    WHEN 2 THEN 'cancel'
                    WHEN 3 THEN 'notapprove'
                    ELSE ''
                END
        
            -- group booking: if in groupid dont have any status pending in the future get status approve to show, against then not approve
            ELSE
                CASE
                    WHEN SUM(CASE WHEN b.MRBooking_Status = 1
                                   AND b.MRBooking_MeetingDate >= CONVERT(date, GETDATE())
                                  THEN 1 ELSE 0 END) > 0
                    THEN 'approved'
                    ELSE 'notapprove'
                END
        END AS MRBooking_Status, 


        -- ✅ chỉ sum 1 lần theo GroupId (đã lọc ở ParticipantsOnce)
        -- COALESCE(SUM(p.TotalParticipants), 0) AS TotalParticipants,
        COALESCE(MAX(p.TotalParticipants), 0) AS TotalParticipants,

        MIN(b.ApplicantName) AS ApplicantName

    FROM Base b
    LEFT JOIN ParticipantsOnce p
        ON p.DisplayGroupKey = b.DisplayGroupKey
    GROUP BY b.DisplayGroupKey
),
Paged AS (
    SELECT
        *,
        ROW_NUMBER() OVER (ORDER BY MRBooking_ID DESC) AS rn
    FROM Grouped
)
SELECT *
FROM Paged
WHERE rn BETWEEN @RowStart AND @RowEnd;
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
            // Write log into Dir /Logs/
            if (WriteLog == "1")
            {
                Logger.Write(ex.Message, "MeetingRes_list.aspx");
            }
            tool.HtmEnd("讀取資料失敗：" + ex.Message, 1, "");
            return;
        }
        finally
        {
            if (hasListReader) dList.DataReader_Dispose();
        }

        // bind
        rptMeetingRes.DataSource = dt;
        rptMeetingRes.DataBind();
        Lit_MeetingResPage.Text = BuildPagerHtml(total, pageSize, currentPage);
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



    #region Export Excel


    private Cell Txt(string text)
    {
        return new Cell
        {
            DataType = CellValues.InlineString,
            InlineString = new InlineString(
                new Text(text ?? "") { Space = SpaceProcessingModeValues.Preserve }
            )
        };
    }



    /// <summary>
    /// Truy vấn toàn bộ dữ liệu theo filter (không phân trang) để export.
    /// Query to get data
    /// </summary>
    private DataTable QueryMeetingResForExport(string status, string keyword, string sDate, string eDate)
    {
        // WHERE động giống Search()
        var where = new StringBuilder(" WHERE 1=1 ");
        var d = new DB_Action();
        d.Paramet_cm.Clear();

        if (!string.IsNullOrEmpty(status))
        {
            where.Append(" AND MRBooking_Status = @Status ");
            d.Paramet_cm.Add("@Status", status);
        }

        // Date rule
        DateTime dtS, dtE;
        bool hasStart = DateTime.TryParse(sDate, out dtS);
        bool hasEnd = DateTime.TryParse(eDate, out dtE);

        if (hasStart && !hasEnd)
        {
            where.Append(" AND MRBooking_MeetingDate = @DateOnly ");
            d.Paramet_cm.Add("@DateOnly", dtS.ToString("yyyy-MM-dd"));
        }
        else if (hasStart && hasEnd)
        {
            where.Append(" AND MRBooking_MeetingDate BETWEEN @DateStart AND @DateEnd ");
            d.Paramet_cm.Add("@DateStart", dtS.ToString("yyyy-MM-dd"));
            d.Paramet_cm.Add("@DateEnd", dtE.ToString("yyyy-MM-dd"));
        }
        // chỉ có end mà không có start -> bỏ qua (đúng rule trang)

        if (!string.IsNullOrEmpty(keyword))
        {
            where.Append(@"
            AND (
                  MRBooking_Subject      LIKE @kw
               OR MRBooking_CompanyName  LIKE @kw
               OR MRBooking_Applicant    LIKE @kw
               OR MRBooking_Room         LIKE @kw
            )");
            d.Paramet_cm.Add("@kw", "%" + keyword + "%");
        }

        string countIn = @"CASE WHEN MRBooking_UserJoin IS NULL OR LTRIM(RTRIM(MRBooking_UserJoin)) = '' 
                            THEN 0 ELSE (LEN(MRBooking_UserJoin) - LEN(REPLACE(MRBooking_UserJoin, ',', '')) + 1) END";
        string countOut = @"CASE WHEN MRBooking_OtherUser IS NULL OR LTRIM(RTRIM(MRBooking_OtherUser)) = '' 
                             THEN 0 ELSE (LEN(MRBooking_OtherUser) - LEN(REPLACE(MRBooking_OtherUser, ',', '')) + 1) END";

        d.SQL_command = $@"
            WITH Base AS (
    SELECT
        m.MRBooking_ID,
        m.MRBooking_GroupId,
        ISNULL(NULLIF(LTRIM(RTRIM(m.MRBooking_GroupId)),''), CAST(m.MRBooking_ID AS varchar)) AS DisplayGroupKey,

        m.MRBooking_Room,
        m.MRBooking_Subject,
        m.MRBooking_CompanyName,
        m.MRBooking_MeetingDate,
        m.MRBooking_StartTime,
        m.MRBooking_EndTime,
        m.MRBooking_Applicant,
        m.MRBooking_Status,
            CASE m.MRBooking_Status
                WHEN 0 THEN 'pending' 
                WHEN 1 THEN 'approved'
                WHEN 2 THEN 'rejected'
                ELSE ''
            END AS Status,
        m.MRBooking_UserJoin,
        m.MRBooking_OtherUser,
        u.USR002 AS ApplicantName
    FROM dk_MRBooking m
    JOIN BASUSR u ON u.USR011 = m.MRBooking_Applicant
    {where}
),
ParticipantsOnce AS (
    SELECT
        b.DisplayGroupKey,
        TotalParticipants =
            (CASE
                WHEN b.MRBooking_Applicant IS NULL OR LTRIM(RTRIM(b.MRBooking_Applicant)) = ''
                THEN 0
                ELSE (LEN(b.MRBooking_Applicant) - LEN(REPLACE(b.MRBooking_Applicant, ',', '')) + 1)
             END)
            +
            (CASE
                WHEN b.MRBooking_OtherUser IS NULL OR LTRIM(RTRIM(b.MRBooking_OtherUser)) = ''
                THEN 0
                ELSE (LEN(b.MRBooking_OtherUser) - LEN(REPLACE(b.MRBooking_OtherUser, ',', '')) + 1)
             END)
    FROM (
        SELECT
            *,
            ROW_NUMBER() OVER (
                PARTITION BY NULLIF(LTRIM(RTRIM(MRBooking_GroupId)),'')
                ORDER BY MRBooking_ID
            ) AS grp_rn
        FROM Base
    ) b
    WHERE
        -- booking đơn: lấy luôn (GroupId null/rỗng)
        b.MRBooking_GroupId IS NULL OR LTRIM(RTRIM(b.MRBooking_GroupId)) = ''
        OR
        -- booking group: chỉ lấy 1 dòng đại diện
        b.grp_rn = 1
),
Grouped AS (
    SELECT
        b.DisplayGroupKey,

        MIN(b.MRBooking_ID) AS MRBooking_ID,
        MIN(b.MRBooking_Room) AS MRBooking_Room,
        MIN(b.MRBooking_Subject) AS MRBooking_Subject,
        MIN(b.MRBooking_CompanyName) AS MRBooking_CompanyName,

        MIN(b.MRBooking_MeetingDate) AS StartDate,
        MAX(b.MRBooking_MeetingDate) AS EndDate,

        -- booking đơn vẫn dùng field này cho view
        MIN(b.MRBooking_MeetingDate) AS MRBooking_MeetingDate,

        CONVERT(varchar(5), MIN(b.MRBooking_StartTime), 108) AS StartHHmm,
        CONVERT(varchar(5), MAX(b.MRBooking_EndTime), 108) AS EndHHmm,

        MIN(b.MRBooking_Applicant) AS MRBooking_Applicant,
        MIN(b.Status) AS Status,

        CASE
            WHEN MAX(NULLIF(LTRIM(RTRIM(b.MRBooking_GroupId)), '')) IS NOT NULL
            THEN 1
            ELSE 0
        END AS IsLongTerm,

        -- ✅ chỉ sum 1 lần theo GroupId (đã lọc ở ParticipantsOnce)
        -- COALESCE(SUM(p.TotalParticipants), 0) AS TotalParticipants,
        COALESCE(MAX(p.TotalParticipants), 0) AS TotalParticipants,

        MIN(b.ApplicantName) AS ApplicantName

    FROM Base b
    LEFT JOIN ParticipantsOnce p
        ON p.DisplayGroupKey = b.DisplayGroupKey
    GROUP BY b.DisplayGroupKey
),
Paged AS (
    SELECT
        *,
        ROW_NUMBER() OVER (ORDER BY MRBooking_ID DESC) AS rn
    FROM Grouped
)
SELECT *
FROM Paged;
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

        // Đổi tiêu đề cột sang tiếng Trung/Việt đẹp hơn cho CSV (tuỳ bạn)
        //dt.Columns["MRBooking_Room"].ColumnName = "會議室";
        //dt.Columns["MRBooking_Subject"].ColumnName = "會議主題";
        //dt.Columns["MRBooking_CompanyName"].ColumnName = "公司名稱";
        //dt.Columns["MRBooking_MeetingDate"].ColumnName = "日期";
        //dt.Columns["StartHHmm"].ColumnName = "開始";
        //dt.Columns["EndHHmm"].ColumnName = "結束";
        //dt.Columns["MRBooking_Applicant"].ColumnName = "申請人";
        //dt.Columns["TotalParticipants"].ColumnName = "人數";
        //dt.Columns["MRBooking_Status"].ColumnName = "狀態";

        // (Không xuất MRBooking_ID) -> nếu muốn ẩn, bạn có thể Remove:
        // dt.Columns.Remove("MRBooking_ID");

        // Hợp nhất cột "開始" + "結束" thành "時間" nếu bạn thích:
        // ở CSV mình sẽ ghép, nên giữ nguyên 2 cột cũng OK.

        return dt;
    }

    /// <summary>
    /// Export toàn bộ dữ liệu theo filter hiện tại ra CSV UTF-8 (Excel mở được).
    /// </summary>
    protected void btnExport_Click(object sender, EventArgs e)
    {
        try
        {
            string status = ddlStatus.SelectedValue?.Trim() ?? "";
            string keyword = (ViewState["kw"] as string) ?? "";
            string sDate = dateStart.Text?.Trim();
            string eDate = dateEnd.Text?.Trim();

            var dt = QueryMeetingResForExport(status, keyword, sDate, eDate);
            if (dt == null || dt.Rows.Count == 0)
            {
                ClientScript.RegisterStartupScript(this.GetType(), "noData",
                    "alert('目前沒有可匯出的資料');", true);
                return;
            }

            const string DELIM = ";";                 // <— dùng ; cho Excel ở nhiều locale
            var sb = new StringBuilder();

            // 1) sep=; để Excel bắt buộc dùng dấu ; làm phân tách
            //sb.AppendLine("sep=;");
            // 2) Header column
            //sb.AppendLine(string.Join(DELIM, new[]{
            //    "會議室","會議主題","公司名稱","日期與時間","申請人","人數","狀態"
            //}));

            string lang =
                Request.Cookies["lang"]?.Value
                ?? "en";

            // load namespace booking
            var i18n = LoadI18n(lang, "MeetingRes_list");

            sb.AppendLine(string.Join(DELIM, new[] {
                i18n["th.room"],
                i18n["th.topic"],
                i18n["th.companyname"],
                i18n["th.datetime"],
                i18n["th.applicant"],
                i18n["th.headcount"],
                i18n["th.status"],
            }));

            foreach (DataRow r in dt.Rows)
            {
                string dateStr = ToDate(r["MRBooking_MeetingDate"]);
                string startStr = SafeStr(r["StartHHmm"]);
                string endStr = SafeStr(r["EndHHmm"]);
                string dateTimeRange = string.IsNullOrEmpty(dateStr) ? ""
                    : (string.IsNullOrEmpty(startStr) && string.IsNullOrEmpty(endStr)
                        ? dateStr
                        : $"{dateStr} {startStr}~{endStr}");

                var row = new[]
                {
                SafeStr(r["MRBooking_Room"]),
                SafeStr(r["MRBooking_Subject"]),
                SafeStr(r["MRBooking_CompanyName"]),
                dateTimeRange,
                SafeStr(r["MRBooking_Applicant"]),
                SafeStr(r["TotalParticipants"]),
                //SafeStr(r["Status"])
                SafeStr(i18n["booking.status."+r["Status"]])

            };

                for (int i = 0; i < row.Length; i++)
                    row[i] = EscapeCsv(row[i], DELIM);

                sb.AppendLine(string.Join(DELIM, row));
            }

            string fileName = $"MeetingRes_{DateTime.Now:yyyyMMdd_HHmmss}.csv";
            string encoded = Uri.EscapeDataString(fileName);

            Response.Clear();
            Response.ClearHeaders();
            Response.BufferOutput = true;
            Response.ContentType = "text/csv; charset=utf-8";
            Response.AddHeader("Content-Disposition", $"attachment; filename*=UTF-8''{encoded}");
            Response.ContentEncoding = Encoding.UTF8;

            // UTF-8 BOM để Excel giữ Unicode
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
        catch (Exception)
        {
            ClientScript.RegisterStartupScript(this.GetType(), "expErr",
                "alert('匯出失敗，請稍後再試');", true);
        }
    }




    /// <summary>
    /// This funtion to export .xls (microsoft excel format)
    /// if you want to use it, just change the name of onserverclick in button btnExport on view (btnExport_Click -> btnExport_Click2)
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    protected void btnExport_Click2(object sender, EventArgs e)
    {
        string status = ddlStatus.SelectedValue?.Trim() ?? "";
        string keyword = (ViewState["kw"] as string) ?? "";
        string sDate = dateStart.Text?.Trim();
        string eDate = dateEnd.Text?.Trim();

        var dt = QueryMeetingResForExport(status, keyword, sDate, eDate);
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
        var i18n = LoadI18n(lang, "MeetingRes_list");


        JObject i18nRaw = LoadI18nRaw(lang, "MeetingRes_list");




        var sb = new StringBuilder();

        sb.AppendLine(string.Join(DELIM, new[] {
                i18n["th.room"],
                i18n["th.topic"],
                i18n["th.companyname"],
                i18n["th.datetime"],
                i18n["th.applicant"],
                i18n["th.headcount"],
                i18n["th.status"],
            }));

        sb.Append("<html><head><meta charset='UTF-8'></head><body>");
        sb.Append("<table border='1' cellspacing='0' cellpadding='4'>");

        // Header in đậm
        sb.Append("<tr style='font-weight:bold;background:#eeeeee'>");
        //sb.Append("<th>會議室</th><th>會議主題</th><th>公司名稱</th><th>日期與時間</th><th>申請人</th><th>人數</th><th>狀態</th>");

        //sb.Append("<tr style='font-weight:bold;background:#eeeeee'>");
        sb.AppendFormat("<th>{0}</th>", i18n["th.room"]);
        sb.AppendFormat("<th>{0}</th>", i18n["th.topic"]);
        sb.AppendFormat("<th>{0}</th>", i18n["th.companyname"]);
        sb.AppendFormat("<th>{0}</th>", i18n["th.datetime"]);
        sb.AppendFormat("<th>{0}</th>", i18n["th.applicant"]);
        sb.AppendFormat("<th>{0}</th>", i18n["th.headcount"]);
        sb.AppendFormat("<th>{0}</th>", i18n["th.status"]);
        //sb.Append("</tr>");


        sb.Append("</tr>");

        foreach (DataRow r in dt.Rows)
        {
            string statusKey = SafeStr(r["Status"]).ToLower(); // pending / confirmed ...

            string statusText =
                i18nRaw["booking"]?["status"]?[statusKey]?.ToString()
                ?? statusKey;

            string dateStr = ToDate(r["MRBooking_MeetingDate"]);
            string startStr = SafeStr(r["StartHHmm"]);
            string endStr = SafeStr(r["EndHHmm"]);
            string dateTimeRange = string.IsNullOrEmpty(dateStr) ? ""
                : (string.IsNullOrEmpty(startStr) && string.IsNullOrEmpty(endStr)
                    ? dateStr : $"{dateStr} {startStr}~{endStr}");

            sb.Append("<tr>");
            sb.AppendFormat("<td>{0}</td>", HttpUtility.HtmlEncode(SafeStr(r["MRBooking_Room"])));
            sb.AppendFormat("<td>{0}</td>", HttpUtility.HtmlEncode(SafeStr(r["MRBooking_Subject"])));
            sb.AppendFormat("<td>{0}</td>", HttpUtility.HtmlEncode(SafeStr(r["MRBooking_CompanyName"])));
            sb.AppendFormat("<td>{0}</td>", HttpUtility.HtmlEncode(dateTimeRange));
            sb.AppendFormat("<td>{0}</td>", HttpUtility.HtmlEncode(SafeStr(r["MRBooking_Applicant"])));
            sb.AppendFormat("<td style='mso-number-format:\\@'>{0}</td>", HttpUtility.HtmlEncode(SafeStr(r["TotalParticipants"])));
            //sb.AppendFormat("<td>{0}</td>", HttpUtility.HtmlEncode(SafeStr(r["Status"])));
            sb.AppendFormat("<td>{0}</td>", HttpUtility.HtmlEncode(SafeStr(statusText)));

            sb.Append("</tr>");
        }

        sb.Append("</table></body></html>");

        string fileName = $"MeetingRes_{DateTime.Now:yyyyMMdd_HHmmss}.xls";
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



    protected void btnExport_Click3(object sender, EventArgs e)
    {

        // --- lấy filter ---
        //var qs = Request.QueryString;
        string status = ddlStatus.SelectedValue?.Trim() ?? "";
        string keyword = (ViewState["kw"] as string) ?? "";
        string sDate = dateStart.Text?.Trim();
        string eDate = dateEnd.Text?.Trim();

        var dt = QueryMeetingResForExport(status, keyword, sDate, eDate);
        if (dt == null || dt.Rows.Count == 0)
        {
            ClientScript.RegisterStartupScript(this.GetType(), "noData",
                "alert('目前沒有可匯出的資料');", true);
            return;
        }

        // --- i18n ---
        string lang = Request.Cookies["lang"]?.Value ?? "en";
        var i18n = LoadI18n(lang, "MeetingRes_list");
        JObject i18nRaw = LoadI18nRaw(lang, "MeetingRes_list");

        string fileName = $"Meeting_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";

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

                WorksheetPart wsPart = wbPart.AddNewPart<WorksheetPart>();
                SheetData sheetData = new SheetData();
                wsPart.Worksheet = new Worksheet(sheetData);

                Sheets sheets = doc.WorkbookPart.Workbook.AppendChild(new Sheets());
                sheets.Append(new Sheet
                {
                    Id = doc.WorkbookPart.GetIdOfPart(wsPart),
                    SheetId = 1,
                    Name = "Meeting"
                });

                // ===== Header =====
                Row header = new Row();
                header.Append(
                    Txt(i18n["th.room"]),
                    Txt(i18n["th.topic"]),
                    //Txt(i18n["th.companyname"]),
                    Txt(i18n["th.datetime"]),
                    Txt(i18n["th.applicant"]),
                    Txt(i18n["th.headcount"]),
                    Txt(i18n["th.status"])
                );
                sheetData.Append(header);

                // ===== Data =====
                foreach (DataRow r in dt.Rows)
                {
                    string statusKey = SafeStr(r["Status"]).ToLower();
                    string statusText =
                            i18nRaw["booking"]?["status"]?[statusKey]?.ToString()
                            ?? statusKey;

                    string dateStr = ToDate(r["MRBooking_MeetingDate"]);
                    string startStr = SafeStr(r["StartHHmm"]);
                    string endStr = SafeStr(r["EndHHmm"]);

                    string dateTimeRange =
                        string.IsNullOrEmpty(dateStr)
                            ? ""
                            : $"{dateStr} {startStr}~{endStr}";

                    Row row = new Row();
                    row.Append(
                        Txt(SafeStr(r["MRBooking_Room"])),
                        Txt(SafeStr(r["MRBooking_Subject"])),
                        //Txt(SafeStr(r["MRBooking_CompanyName"])),
                        Txt(dateTimeRange),
                        Txt(SafeStr(r["MRBooking_Applicant"])),
                        Txt(SafeStr(r["TotalParticipants"])),
                        Txt(SafeStr(statusText))
                    );
                    sheetData.Append(row);
                }

                wbPart.Workbook.Save();
            }

            ms.WriteTo(Response.OutputStream);
        }

        Response.Flush();
        Response.SuppressContent = true;
        HttpContext.Current.ApplicationInstance.CompleteRequest();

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

        bool hasPermission = CheckUserPermission(af_Account);

        // Nếu không có quyền, ẩn các control tương tác đi
        if (!hasPermission)
        {
            tool.HtmEnd("您沒有權限 - Don't have permissions", 2, "MeetingRes_list.aspx");
        }
        // Nếu có quyền, không cần làm gì cả, các control sẽ hiển thị mặc định.

        // 1) Lấy các ID được tick
        var ids = new List<int>();
        var checkedValues = Request.Form.GetValues("row-check"); // yêu cầu checkbox có name="row-check"

        // Get lang from cookie
        string lang =
            Request.Cookies["lang"]?.Value
            ?? "en";

        string norow;   // variables for no row selected message
        switch (lang)
        {
            case "zh":
                norow = "請先勾選要刪除的資料";
                break;
            case "vi":
                norow = "Vui lòng chọn dòng muốn xóa";
                break;
            default:
                norow = "Please select row to delete";
                break;
        }


        if (checkedValues == null)
        {
            tool.HtmEnd(norow, 1, "");
            return;
        }

        if (checkedValues != null)
        {
            foreach (var v in checkedValues)
            {
                if (int.TryParse(v, out int id) && id > 0)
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
        sb.Append("DELETE FROM dk_MRBooking WHERE MRBooking_ID IN (");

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
            tool.HtmEnd($"刪除成功，共 {affected} 筆。", 2, appRoot + "MeetingRes_list.aspx");
        }
        else
        {
            tool.HtmEnd("刪除失敗，請再試一次。", 2, "");
        }
    }






}
