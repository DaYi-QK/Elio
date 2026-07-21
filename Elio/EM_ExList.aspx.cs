using ClosedXML.Excel;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using DocumentFormat.OpenXml.Wordprocessing;
using Newtonsoft.Json.Linq;
using System;
using System.Activities.Expressions;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IdentityModel.Protocols.WSTrust;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.Services;
using System.Web.UI;
using L = System.Web.UI.WebControls;
using UglyToad.PdfPig.PdfFonts;
using A = DocumentFormat.OpenXml.Drawing;
using S = DocumentFormat.OpenXml.Spreadsheet;
using Xdr = DocumentFormat.OpenXml.Drawing.Spreadsheet;


public partial class EM_ExList : System.Web.UI.Page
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
            BindExType();              // 1. Load dropdown trước
            RestoreFiltersFromQuery(); // 2. Sau đó mới set SelectedValue
            LoadData();                // 3. Cuối cùng mới load list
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
        q["ds"] = dateStart.Text?.Trim() ?? "";
        q["de"] = dateEnd.Text?.Trim() ?? "";
        q["kw"] = txtSearch.Text?.Trim() ?? ""; // Lấy keyword trực tiếp từ ô text

        q["type"] = dd_ExType.SelectedValue ?? "";
        q["stt"] = dd_Status.SelectedValue ?? "";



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

        if (qs["stt"] != null && dd_Status.Items.FindByValue(qs["stt"]) != null)
            dd_Status.SelectedValue = qs["stt"];

        if (qs["type"] != null && dd_ExType.Items.FindByValue(qs["type"]) != null)
            dd_ExType.SelectedValue = qs["type"];

        dateStart.Text = qs["ds"] ?? "";
        dateEnd.Text = qs["de"] ?? "";
        txtSearch.Text = qs["kw"] ?? "";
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
        string baseUrl = prefixPath + "EM_ExList.aspx"; 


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
        sb.AppendFormat("<li class='page-item{0}'><a class='pg-btn' href='{1}' aria-label='Previous'>&laquo;</a></li>",
            currentPage == 1 ? " disabled" : "", BuildUrlForPage(prev));

        int window = 2;
        int start = Math.Max(1, currentPage - window);
        int end = Math.Min(totalPages, currentPage + window);

        for (int p = start; p <= end; p++)
        {
            sb.AppendFormat("<li class='page-item{0}'><a class='pg-numbers' href='{1}'>{2}</a></li>",
                p == currentPage ? " active" : "", BuildUrlForPage(p), p);
        }

        int next = (currentPage < totalPages) ? currentPage + 1 : totalPages;
        sb.AppendFormat("<li class='page-item{0}'><a class='pg-btn' href='{1}' aria-label='Next'>&raquo;</a></li>",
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
        string prefix = ConfigurationManager.AppSettings["appendStr"];
        prefix = string.IsNullOrEmpty(prefix) ? "/" : "/" + prefix.Trim('/') + "/";

        // ⭐ 4) Lấy tên file
        string page = System.IO.Path.GetFileName(Request.Path);

        // ⭐ 5) Build query string
        string qsText = qs.ToString();

        return $"{scheme}://{host}{prefix}{page}?{qsText}";
    }




    #endregion


    #region LoadData

    // Fill data for ex type
    private void BindExType()
    {
        //string sql = @"
        //SELECT ExType_ID from dk_ExType";

        //DB_Action d1 = new DB_Action();
        //d1.SQL_command = sql;
        //d1.Paramet_cm.Clear();

        //var dt = new DataTable();
        //d1.DB_dr = d1.DataReaderDB_parameters(d1.SQL_command, d1.Paramet_cm);
        //dt.Load(d1.DB_dr);
        //d1.DataReader_Dispose();

        //dd_ExType.DataSource = dt;
        //dd_ExType.DataTextField = "ExType_ID"; // menu name
        //dd_ExType.DataValueField = "ExType_ID";  // menu id
        //dd_ExType.DataBind();

        //// first item
        //dd_ExType.Items.Insert(0, new ListItem("-- 請選擇 --", ""));

        // Nếu muốn kèm đường dẫn để điều hướng sau này:
        //for (int i = 0; i < dt.Rows.Count; i++)
        //{
        //    dd_ExType.Items[i + 1].Attributes["data-path"] = dt.Rows[i]["Menu_Path"].ToString();
        //}

        string sql = @"
                SELECT ExType_ID, ExType_Name from dk_ExType;";

        DB_Action d1 = new DB_Action();
        d1.SQL_command = sql;
        d1.Paramet_cm.Clear();
        d1.DB_dr = d1.DataReaderDB_parameters(d1.SQL_command, d1.Paramet_cm);

        while (d1.DB_dr.Read())
        {

            string typeid = d1.DB_dr["ExType_ID"].ToString();
            string typename = d1.DB_dr["ExType_Name"].ToString();

            L.ListItem item = new L.ListItem(typename, typeid);

            dd_ExType.Items.Add(item);
        }
        d1.DataReader_Dispose();
    }



    private void LoadData()
    {
        var qs = Request.QueryString;

        // ---- 1) Đọc filter từ URL (Không đổi) ----
        string keyword = qs["kw"] ?? "";
        string status = qs["stt"] ?? "";
        string sDate = qs["ds"] ?? "";
        string eDate = qs["de"] ?? "";

        string type = qs["type"] ?? "";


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
            whereCount.Append(" AND ExRequest_Status = @Status ");
            whereList.Append(" AND ExRequest_Status = @Status ");
        }

        if (!string.IsNullOrEmpty(type))
        {
            whereCount.Append(" AND ExRequest_ExType = @Type ");
            whereList.Append(" AND ExRequest_ExType = @Type ");
        }

        DateTime dtS, dtE;
        bool hasStart = DateTime.TryParse(sDate, out dtS);
        bool hasEnd = DateTime.TryParse(eDate, out dtE);

        if (hasStart && !hasEnd)
        {
            whereCount.Append(" AND CONVERT(date, ExRequest_Date) = @DateOnly ");
            whereList.Append(" AND CONVERT(date, ExRequest_Date) = @DateOnly ");
        }
        else if (hasStart && hasEnd)
        {
            // Sửa WHERE
            whereCount.Append(" AND ExRequest_Date >= @DateStart AND ExRequest_Date < DATEADD(day,1,@DateEnd) ");
            whereList.Append(" AND ExRequest_Date >= @DateStart AND ExRequest_Date < DATEADD(day,1,@DateEnd) ");

        }

        if (!string.IsNullOrEmpty(keyword))
        {
            whereCount.Append(@" AND 
                        (b.ExRequest_ID LIKE @kw 
                        OR LOWER(b.ExRequest_UserRequest)    LIKE LOWER(@kw)
                        ) 
                    ");

            whereList.Append(@" AND 
                    (b.ExRequest_ID LIKE @kw 
                    OR LOWER(b.ExRequest_UserRequest)    LIKE LOWER(@kw)
                    ) 
                ");
        }

        // ---- 3) Đếm tổng record (SỬA LẠI: THÊM THAM SỐ TRỰC TIẾP) ----
        int total = 0;
        var dCount = new DB_Action();

        dCount.SQL_command = @"
            SELECT COUNT(1)
            FROM dk_ExRequest b
            " + whereCount.ToString();


        // Thêm các tham số cần thiết cho câu lệnh COUNT
        if (!string.IsNullOrEmpty(status)) dCount.Paramet_cm.Add("@Status", status);
        if (!string.IsNullOrEmpty(type)) dCount.Paramet_cm.Add("@Type", type);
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
            rptExList.DataSource = null;
            rptExList.DataBind();
            Lit_ExList.Text = BuildPagerHtml(0, pageSize, 1);
            return;
        }

        // ---- 4) Lấy dữ liệu trang hiện tại (SỬA LẠI: THÊM THAM SỐ TRỰC TIẾP) ----
        var sb = new StringBuilder();
        sb.Append(@"
        WITH CTE AS (
            SELECT
                ROW_NUMBER() OVER (ORDER BY b.ExRequest_Date DESC) AS rn,
                b.ExRequest_ID, b.ExRequest_Date, b.ExRequest_UserRequest, 
                --b.ExRequest_ExType, 
                t.ExType_Name,
                b.ExRequest_Note, b.ExRequest_RequestMoney,
                b.ExRequest_Status AS StatusText,
                b.ExRequest_Action
            FROM dk_ExRequest AS b
            Left join dk_ExType AS t ON b.ExRequest_ExType = t.ExType_ID
            ");
        //sb.Append(whereCount.ToString());
        sb.Append(whereList.ToString());

        sb.Append(@"
        )
        SELECT * FROM CTE WHERE rn BETWEEN @RowStart AND @RowEnd
    ");

        var dList = new DB_Action();
        dList.SQL_command = sb.ToString();

        // Thêm lại các tham số filter
        if (!string.IsNullOrEmpty(status)) dList.Paramet_cm.Add("@Status", status);
        if (!string.IsNullOrEmpty(type)) dList.Paramet_cm.Add("@Type", type);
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
        rptExList.DataSource = dt;
        rptExList.DataBind();
        Lit_ExList.Text = BuildPagerHtml(total, pageSize, currentPage);
    }


    protected string GetStatusCss(object statusText)
    {
        string status = statusText == null ? "" : statusText.ToString();

        switch (status)
        {
            case "0":
                return "pill pill-org js-edit";

            case "1":
                return "pill pill-grn js-edit";

            case "2":
                return "pill pill-gray js-edit";

            case "3":
                return "pill pill-red js-edit";

            default:
                return "pill pill-gray js-edit";
        }
    }


    protected string GetStatusName(object statusText)
    {
        string status = statusText == null ? "" : statusText.ToString();

        switch (status)
        {
            case "0":
                return "待審核";

            case "1":
                return "已審核";

            case "2":
                return "已拒絕";

            case "3":
                return "已結案";

            default:
                return "";
        }
    }


    #endregion


    protected void FilterChanged(object sender, EventArgs e)
    {
        // Luôn reset về trang 1 khi thay đổi bộ lọc
        RedirectWithFilters(1);
    }

    protected void Search(object sender, EventArgs e)
    {
        // Luôn reset về trang 1 khi nhấn nút tìm kiếm
        RedirectWithFilters(1);
    }




    #region Ajax SaveData


    // API Accept Request Application 
    [WebMethod]
    public static string AcceptApp(string requestid)
    {
        try
        {
            DB_Action db = new DB_Action();

            string sql = @"
    BEGIN TRANSACTION;

    BEGIN TRY

        DECLARE @a numeric(18,2);
        DECLARE @b numeric(18,2);
        DECLARE @x numeric(18,2);

        UPDATE dk_ExRequest
        SET ExRequest_Status = 1
        WHERE ExRequest_ID = @RequestID;

        SELECT @a = ISNULL(ExRequest_RequestMoney, 0)
        FROM dk_ExRequest
        WHERE ExRequest_ID = @RequestID;

        SELECT @b = ISNULL(ExSetup_Used, 0)
        FROM dk_ExSetup

        SET @x = ISNULL(@a, 0) + ISNULL(@b, 0);

        UPDATE dk_ExSetup
        SET ExSetup_Used = @x

        COMMIT TRANSACTION;

    END TRY
    BEGIN CATCH
        ROLLBACK TRANSACTION;
        THROW;
    END CATCH;
    ";

            db.SQL_command = sql;
            db.Paramet_cm.Clear();

            db.Paramet_cm.Add("@RequestID", requestid);

            db.DataReaderUpdateAction_Parameter(db.SQL_command, db.Paramet_cm, 3);

            return "success";

        }
        catch (Exception ex)
        {
            return new JavaScriptSerializer().Serialize(new { success = false, message = "操作失敗：" + ex.Message });

        }
    }


    // API Reject Request Application 
    [WebMethod]
    public static string RejectApp(string requestid)
    {
        try
        {
            DB_Action db = new DB_Action();

            string sql = @"
                    UPDATE dk_ExRequest
                    SET ExRequest_Status = 2
                    WHERE ExRequest_ID = @RequestID;
                    ";

            db.SQL_command = sql;
            db.Paramet_cm.Clear();

            db.Paramet_cm.Add("@RequestID", requestid);

            db.DataReaderUpdateAction_Parameter(db.SQL_command, db.Paramet_cm, 3);

            return "success";

        }
        catch (Exception ex)
        {
            return new JavaScriptSerializer().Serialize(new { success = false, message = "操作失敗：" + ex.Message });

        }
    }



    // API Change status to Done(END)
    [WebMethod]
    public static string SttEND(string requestid)
    {
        try
        {
            DB_Action db = new DB_Action();

            string sql = @"
                    UPDATE dk_ExRequest
                    SET ExRequest_Status = 3
                    WHERE ExRequest_ID = @RequestID;
                    ";

            db.SQL_command = sql;
            db.Paramet_cm.Clear();

            db.Paramet_cm.Add("@RequestID", requestid);

            db.DataReaderUpdateAction_Parameter(db.SQL_command, db.Paramet_cm, 3);

            return "success";

        }
        catch (Exception ex)
        {
            return new JavaScriptSerializer().Serialize(new { success = false, message = "操作失敗：" + ex.Message });

        }
    }


    // API Change status to finish -> skip accept
    [WebMethod]
    public static string Finish(string requestid)
    {
        try
        {
            DB_Action db = new DB_Action();

            string sql = @"
    BEGIN TRANSACTION;

    BEGIN TRY

        DECLARE @a numeric(18,2);
        DECLARE @b numeric(18,2);
        DECLARE @x numeric(18,2);

        UPDATE dk_ExRequest
        SET ExRequest_Status = 3
        WHERE ExRequest_ID = @RequestID;

        SELECT @a = ISNULL(ExRequest_RequestMoney, 0)
        FROM dk_ExRequest
        WHERE ExRequest_ID = @RequestID;

        SELECT @b = ISNULL(ExSetup_Used, 0)
        FROM dk_ExSetup

        SET @x = ISNULL(@a, 0) + ISNULL(@b, 0);

        UPDATE dk_ExSetup
        SET ExSetup_Used = @x

        COMMIT TRANSACTION;

    END TRY
    BEGIN CATCH
        ROLLBACK TRANSACTION;
        THROW;
    END CATCH;
    ";

            db.SQL_command = sql;
            db.Paramet_cm.Clear();

            db.Paramet_cm.Add("@RequestID", requestid);

            db.DataReaderUpdateAction_Parameter(db.SQL_command, db.Paramet_cm, 3);

            return "success";

        }
        catch (Exception ex)
        {
            return new JavaScriptSerializer().Serialize(new { success = false, message = "操作失敗：" + ex.Message });

        }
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
    private DataTable QueryDSForExport(string status, string keyword, string sDate, string eDate, string type)
    {
        var where = new StringBuilder(" WHERE 1=1 ");
        var d = new DB_Action();
        d.Paramet_cm.Clear();

        // ---- Status ----
        if (!string.IsNullOrEmpty(status))
        {
            where.Append(" AND b.ExRequest_Status = @Status ");
            d.Paramet_cm.Add("@Status", status);
        }

        // ---- Type ----
        if (!string.IsNullOrEmpty(type))
        {
            where.Append(" AND b.ExRequest_ExType = @Type ");
            d.Paramet_cm.Add("@Type", type);
        }

        // ---- Date rule ----
        DateTime dtS, dtE;
        bool hasStart = DateTime.TryParse(sDate, out dtS);
        bool hasEnd = DateTime.TryParse(eDate, out dtE);

        if (hasStart && !hasEnd)
        {
            // Tìm đúng 1 ngày dtS.ToString("yyyy-MM-dd")
            where.Append(" AND b.ExRequest_Date >= @DateStart AND b.ExRequest_Date < @DateEnd ");
            d.Paramet_cm.Add("@DateStart", dtS.Date.ToString("yyyy-MM-dd"));
            d.Paramet_cm.Add("@DateEnd", dtS.Date.AddDays(1).ToString("yyyy-MM-dd"));
        }
        else if (hasStart && hasEnd)
        {
            // Tìm trong khoảng ngày
            where.Append(" AND b.ExRequest_Date >= @DateStart AND b.ExRequest_Date < @DateEnd ");
            d.Paramet_cm.Add("@DateStart", dtS.Date.ToString("yyyy-MM-dd"));
            d.Paramet_cm.Add("@DateEnd", dtE.Date.AddDays(1).ToString("yyyy-MM-dd")); // format chứ ko chỉ dùng ToString();
        }

        // ---- Keyword ----
        if (!string.IsNullOrEmpty(keyword))
        {
            where.Append(@" AND (
            b.ExRequest_ID LIKE @kw
         OR LOWER(b.ExRequest_UserRequest) LIKE LOWER(@kw)
        )");
            d.Paramet_cm.Add("@kw", "%" + keyword + "%");
        }

        // ---- SQL chính ----
        d.SQL_command = $@"
        SELECT
                b.ExRequest_ID, b.ExRequest_Date, b.ExRequest_UserRequest, 
                t.ExType_Name,
                b.ExRequest_Note, b.ExRequest_RequestMoney,
                b.ExRequest_ExType,
                b.ExRequest_Status AS StatusText,
                CASE 
                    WHEN b.ExRequest_Status = 1 THEN 1 ELSE 0 
                END
            FROM dk_ExRequest AS b
            Left join dk_ExType AS t ON b.ExRequest_ExType = t.ExType_ID
        {where}
        ORDER BY b.ExRequest_ID DESC, b.ExRequest_Date DESC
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

    // Export to .xlsx
    protected void btnExport_Click3(object sender, EventArgs e)
    {

        // --- lấy filter ---
        var qs = Request.QueryString;
        string status = qs["stt"] ?? "";
        string keyword = qs["kw"] ?? "";
        string sDate = qs["ds"] ?? "";
        string eDate = qs["de"] ?? "";
        string type = qs["type"] ?? "";


        var dt = QueryDSForExport(status, keyword, sDate, eDate, type);
        if (dt == null || dt.Rows.Count == 0)
        {
            ClientScript.RegisterStartupScript(this.GetType(), "noData",
                "alert('目前沒有可匯出的資料');", true);
            return;
        }

        // --- i18n ---
        //string lang = Request.Cookies["lang"]?.Value ?? "en";
        //var i18n = LoadI18n(lang, "DS_list");
        //JObject i18nRaw = LoadI18nRaw(lang, "DS_list");

        string fileName = $"Expense_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";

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
                S.Columns columns = new S.Columns();
                //columns.Append(new S.Column { Min = 9, Max = 9, Width = 18, CustomWidth = true });
                //columns.Append(new S.Column { Min = 12, Max = 12, Width = 18, CustomWidth = true });
                // min với max nghĩa là từ cột a -> cột b, nếu để min 9 và max 12 nghĩa là set width cho các cột từ 9 đến 12 luôn
                // còn nếu min với max chung giá trị thì chỉ set width cho cột đó, ví dụ min và max đều là 9 thì width chỉ áp dụng cho cột 9


                wsPart.Worksheet = new Worksheet(columns, sheetData);


                Sheets sheets = doc.WorkbookPart.Workbook.AppendChild(new Sheets());
                sheets.Append(new Sheet
                {
                    Id = doc.WorkbookPart.GetIdOfPart(wsPart),
                    SheetId = 1,
                    Name = "Expense Management"
                });



                // ===== Header =====
                Row header = new Row();
                header.Append(
                    Txt("申請單號"),        // ma
                    Txt("申請日期"),        // date
                    Txt("申請人／部門"),     // user
                    Txt("主要費用摘要"),     // note
                    Txt("費用類別"),        // type
                    Txt("核銷總額 (NT$)"),  // money
                    Txt("單據狀態")         // status
                );
                sheetData.Append(header);


                uint rowIndex = 2; // dùng biến này cho chèn ảnh

                // ===== Data =====
                foreach (DataRow r in dt.Rows)
                {
                    
                    //string idre = SafeStr(r["ExRequest_ID"]);
                    //string date = ToDate(r["ExRequest_Date"]);
                    //string user = SafeStr(r["ExRequest_UserRequest"]);
                    //string note = SafeStr(r["ExRequest_Note"]);
                    //string extype = SafeStr(r["ExRequest_ExType"]);
                    //string money = SafeStr(r["ExRequest_RequestMoney"]);
                    string statusKey = SafeStr(r["StatusText"]).ToLower();

                    string statusText = "";

                    switch (statusKey)
                    {
                        case "0":
                            statusText = "待審核";
                            break;

                        case "1":
                            statusText = "已審核";
                            break;

                        case "2":
                            statusText = "已拒絕";
                            break;

                        case "3":
                            statusText = "已結案";
                            break;

                        default:
                            statusText = "";
                            break;
                    }



                    // Khai báo độ cao của row
                    Row row = new Row { RowIndex = rowIndex, Height = 20, CustomHeight = true };

                    //Row row = new Row();
                    row.Append(
                        // Biến thứ 2 của txt để căn giữa ô
                        Txt(SafeStr(r["ExRequest_ID"])),
                        Txt(SafeStr(r["ExRequest_Date"])),
                        Txt(SafeStr(r["ExRequest_UserRequest"]), centerStyleIndex),
                        Txt(SafeStr(r["ExRequest_Note"])),
                        Txt(SafeStr(r["ExType_Name"]), centerStyleIndex),
                        //Txt(SafeStr(r["ExRequest_RequestMoney"]), centerStyleIndex),
                        Txt(
                            Convert.ToDecimal(r["ExRequest_RequestMoney"] == DBNull.Value ? 0 : r["ExRequest_RequestMoney"]).ToString("N0"),
                            centerStyleIndex
                        ),
                        Txt(SafeStr(statusText), centerStyleIndex)
                    );
                    sheetData.Append(row);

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
            worksheetPart.Worksheet.Append(new S.Drawing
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









}
