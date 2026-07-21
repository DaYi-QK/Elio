using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.ServiceModel.Activities;
using System.Text;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class MeetingSet_list : System.Web.UI.Page
{
    tool tool = new tool();
    string af_Account = "";
    ck cks = new ck();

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
                ddlStatus.SelectedValue = "All";

            // Tìm kiếm lần đầu
            //Search(null, null);

            // 1. Khôi phục trạng thái của các control từ URL
            RestoreFiltersFromQuery();

            // 2. Tải dữ liệu dựa trên các tham số từ URL
            LoadData();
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

    private bool CheckUserPermission(string account)
    {
        // QUAN TRỌNG: Nơi định nghĩa quyền.
        // Dù chúng ta đang ở trang review, nhưng quyền được set trên trang danh sách (Menu_id = 95).
        string permissionPage = "MeetingSet_list.aspx"; // change page phù hợp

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
        //q["ds"] = dateStart.Text?.Trim() ?? "";
        //q["de"] = dateEnd.Text?.Trim() ?? "";
        q["kw"] = searchTxt.Text?.Trim() ?? ""; // Lấy keyword trực tiếp từ ô text
                                                // 2. Đọc giá trị status hiện tại từ dropdown
        string statusValue = ddlStatus.SelectedValue;

        // 3. CHỈ thêm tham số 'st' vào URL NẾU nó có giá trị (tức là không phải "All")
        if (!string.IsNullOrEmpty(statusValue))
        {
            q["st"] = statusValue;
        }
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

        //dateStart.Text = qs["ds"] ?? "";
        //dateEnd.Text = qs["de"] ?? "";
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
        string baseUrl = prefixPath + "MeetingSet_list.aspx"; // Kết quả mong muốn: /bpm/Booking_list.aspx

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

        // Status iswork
        if (!string.IsNullOrEmpty(status))
        {
            where.Append(" AND SetRoom_Enable = @SetRoom_Enable ");
        }

        // Keyword
        if (!string.IsNullOrEmpty(keyword))
        {
            where.Append(@"
                        AND (
                              SetRoom_Name      LIKE @kw
                           OR SetRoom_Capacity  LIKE @kw
                        )");
        }

        // ---- 3) Đếm tổng record (SỬA LẠI: THÊM THAM SỐ TRỰC TIẾP) ----
        int total = 0;
        var dCount = new DB_Action();
        dCount.SQL_command = "SELECT COUNT(1) FROM dk_SetRoom " + where.ToString();

        // Thêm các tham số cần thiết cho câu lệnh COUNT
        int en = (ddlStatus.SelectedValue == "1") ? 1 : 0;
        if (!string.IsNullOrEmpty(status)) dCount.Paramet_cm.Add("@SetRoom_Enable", status);
        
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
            rptMeetingSet.DataSource = null;
            rptMeetingSet.DataBind();
            Lit_MeetingSetPage.Text = BuildPagerHtml(0, pageSize, 1);
            return;
        }


        // ---- 4) Lấy dữ liệu trang hiện tại (SỬA LẠI: THÊM THAM SỐ TRỰC TIẾP) ----
        var sb = new StringBuilder();
        sb.Append(@"
        WITH CTE AS (
            SELECT
                ROW_NUMBER() OVER (ORDER BY SetRoom_CreateAt DESC) AS rn,
                s.SetRoom_ID,
                s.SetRoom_Enable,
                s.SetRoom_Name,
                s.SetRoom_Days,
                CONVERT(varchar(5), s.SetRoom_StartTime, 108) AS StartHHmm,
                CONVERT(varchar(5), s.SetRoom_EndTime,   108) AS EndHHmm,
                s.SetRoom_Capacity,
                s.SetRoom_CreateAt,
                s.SetRoom_CreateBy,
                (
                    SELECT STRING_AGG(
                        CASE TRIM(x.value)
                            WHEN '1' THEN N'一'
                            WHEN '2' THEN N'二'
                            WHEN '3' THEN N'三'
                            WHEN '4' THEN N'四'
                            WHEN '5' THEN N'五'
                            WHEN '6' THEN N'六'
                            WHEN '7' THEN N'日'
                        END, N'、'
                    ) WITHIN GROUP (ORDER BY TRY_CONVERT(int, TRIM(x.value)))
                    FROM STRING_SPLIT(s.SetRoom_Days, ',') AS x
                ) AS SetRoom_DaysText,
                u.USR002 AS CreateByName    
            FROM dk_SetRoom s
            JOIN BASUSR u ON u.USR011 = s.SetRoom_CreateBy
                ");
                    sb.Append(where.ToString());
                    sb.Append(@"
                    )
                    SELECT *
                    FROM CTE
                    WHERE rn BETWEEN @RowStart AND @RowEnd
        ");


        var dList = new DB_Action();
        dList.SQL_command = sb.ToString();

        // Thêm lại các tham số filter
        if (!string.IsNullOrEmpty(status)) dList.Paramet_cm.Add("@SetRoom_Enable",status);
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
        rptMeetingSet.DataSource = dt;
        rptMeetingSet.DataBind();
        Lit_MeetingSetPage.Text = BuildPagerHtml(total, pageSize, currentPage);


    }

    #endregion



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



    // Update status is work of this notify
    [WebMethod]
    public static string UpdatePublishStatus(int setroomid, int isPublished) // 
    {
        //lấy cookie account vì static ko lấy được af_Account
        var ctx = HttpContext.Current;
        if (ctx == null) return "Error: No HttpContext.";

        // Lấy cookie "LoginUser"
        var loginCk = ctx.Request.Cookies["LoginUser"];
        if (loginCk == null) return "Error: Missing cookie 'LoginUser'.";

        // Lấy Account
        string account = loginCk.Values["Account"]; // <-- cái bạn cần
        if (string.IsNullOrWhiteSpace(account))
            return "Error: Missing 'Account' in cookie.";

        // (Tuỳ chọn) Lấy Name, giải mã base64
        string name64 = loginCk.Values["Name"];
        string userName = null;
        if (!string.IsNullOrEmpty(name64))
        {
            try { userName = Encoding.UTF8.GetString(Convert.FromBase64String(name64)); }
            catch { /* ignore if not valid base64 */ }
        }

        DB_Action dbAction = new DB_Action();
        string sql = "UPDATE dbo.dk_SetRoom SET SetRoom_Enable = @SetRoom_Enable, SetRoom_UpdateAt = GETDATE(), SetRoom_UpdateBy = @SetRoom_UpdateBy WHERE SetRoom_ID = @SetRoom_ID";
        dbAction.SQL_command = sql;
        dbAction.Paramet_cm.Add("@SetRoom_Enable", isPublished.ToString());
        dbAction.Paramet_cm.Add("@SetRoom_ID", setroomid.ToString());
        dbAction.Paramet_cm.Add("@SetRoom_UpdateBy", account);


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

        //bool hasPermission = CheckUserPermission(af_Account);

        //// Nếu không có quyền, ẩn các control tương tác đi
        //if (!hasPermission)
        //{
        //    tool.HtmEnd("您沒有權限 - Don't have permissions", 2, "MeetingSet_list.aspx");
        //}
        if (!cks.ck_Permissions(af_Account, "NotifyCategory.aspx", 4))
        {
            Response.Write("<script>alert('無權限！');</script>");
            return;
        }
        // Nếu có quyền, không cần làm gì cả, các control sẽ hiển thị mặc định.

        // 1) Lấy các ID được tick
        var ids = new List<int>();
        var checkedValues = Request.Form.GetValues("row-check"); // yêu cầu checkbox có name="row-check"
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
        sb.Append("DELETE FROM dk_SetRoom WHERE SetRoom_ID IN (");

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
            tool.HtmEnd($"刪除成功，共 {affected} 筆。", 2, "MeetingSet_list.aspx");
        }
        else
        {
            tool.HtmEnd("刪除失敗，請再試一次。", 2, "");
        }
    }



}