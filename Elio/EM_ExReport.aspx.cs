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
using UglyToad.PdfPig.PdfFonts;


public partial class EM_ExReport : System.Web.UI.Page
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
            BindExType();
            BindDateRange();


            RestoreFiltersFromQuery(); // 2. Sau đó mới set SelectedValue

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


    private void RedirectWithFilters()
    {
        var q = System.Web.HttpUtility.ParseQueryString(string.Empty);
        //q["page"] = page.ToString();
        //q["extype"] = dd_ExType.SelectedValue ?? "";
        //q["mf"] = dd_MonthFrom.SelectedValue ?? "";   // month from
        //q["mt"] = dd_MonthTo.SelectedValue ?? "";   // month to

        string extype = Request.Form[dd_ExType.UniqueID] ?? "";
        string mf = Request.Form[dd_MonthFrom.UniqueID] ?? "";
        string mt = Request.Form[dd_MonthTo.UniqueID] ?? "";

        q["extype"] = extype;
        q["mf"] = mf;
        // Vấn đề 1: nếu mf rỗng thì mt không có nghĩa → bỏ mt khỏi URL
        q["mt"] = !string.IsNullOrEmpty(mf) ? mt : "";

        string targetUrl = BuildCorrectUrl(q);
        Response.Redirect(targetUrl);
    }


    private void RestoreFiltersFromQuery()
    {
        var qs = Request.QueryString;
        //if (qs["ps"] != null && DropDownPageSize.Items.FindByValue(qs["ps"]) != null)
        //    DropDownPageSize.SelectedValue = qs["ps"];
        //else
        //    DropDownPageSize.SelectedValue = "10"; // Mặc định

        //if (qs["st"] != null && ddlStatus.Items.FindByValue(qs["st"]) != null)
        //    ddlStatus.SelectedValue = qs["st"];

        dd_MonthFrom.SelectedValue  = qs["mf"] ?? "";
        dd_MonthTo.SelectedValue    = qs["mt"] ?? "";

        dd_ExType.SelectedValue = qs["extype"] ?? "";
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
            //q["ps"] = DropDownPageSize.SelectedValue ?? "10"; // PageSize có thể lấy từ control vì nó đã được restore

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

    //private void LoadData()
    //{
    //    try
    //    {
    //        DB_Action db = new DB_Action();

    //        string sql = @"SELECT 
    //                            SUM(ExRequest_RequestMoney)  AS SumMoney,
    //                            COUNT(ExRequest_ID)  AS SumRequest
    //                        FROM dk_ExRequest WHERE 1=1"; // Thay bằng câu SQL thực tế của bạn  

    //        db.SQL_command = sql;
    //        db.Paramet_cm.Clear();

    //        SqlDataReader rd = db.DataReaderDB_parameters(db.SQL_command, db.Paramet_cm);

    //        if(rd.Read())
    //        {
    //            sum_money.InnerText = rd["SumMoney"] != DBNull.Value ? Convert.ToDecimal(rd["SumMoney"]).ToString("N0") : "0.00"; //N1 là .0, N2 là .00
    //            sum_request.InnerText = rd["SumRequest"] != DBNull.Value ? Convert.ToInt32(rd["SumRequest"]).ToString() : "0";
    //        }
    //        rd.Close();






    //    }
    //    catch (Exception ex)
    //    {
    //        tool.HtmEnd("LoadData 發生錯誤: " + ex.Message, 1, "");
    //    }
    //}


    private void LoadData()
    {
        try
        {
            // ── Đọc filter từ QueryString ──
            string qsType = Request.QueryString["extype"] ?? "";
            string qsMf = Request.QueryString["mf"] ?? "";  // "2026-03"
            string qsMt = Request.QueryString["mt"] ?? "";  // "2026-05"

            // Parse tháng bắt đầu
            int fromYear = 0, fromMonth = 0;
            if (!string.IsNullOrEmpty(qsMf) && qsMf.Length == 7)
            {
                int.TryParse(qsMf.Substring(0, 4), out fromYear);
                int.TryParse(qsMf.Substring(5, 2), out fromMonth);
            }

            // Parse tháng kết thúc
            int toYear = 0, toMonth = 0;
            if (!string.IsNullOrEmpty(qsMt) && qsMt.Length == 7)
            {
                int.TryParse(qsMt.Substring(0, 4), out toYear);
                int.TryParse(qsMt.Substring(5, 2), out toMonth);
            }

            // Sync dropdown -- fill lại giá trị cho dropdown (nếu có) dựa trên query string
            if (!string.IsNullOrEmpty(qsType) && dd_ExType.Items.FindByValue(qsType) != null)
                dd_ExType.SelectedValue = qsType;
            if (!string.IsNullOrEmpty(qsMf) && dd_MonthFrom.Items.FindByValue(qsMf) != null)
                dd_MonthFrom.SelectedValue = qsMf;
            if (!string.IsNullOrEmpty(qsMt) && dd_MonthTo.Items.FindByValue(qsMt) != null)
                dd_MonthTo.SelectedValue = qsMt;


            // =========================================================
            // BUILD WHERE — dùng chung cho cả 3 query
            // =========================================================
            DB_Action db1 = new DB_Action();
            db1.Paramet_cm.Clear();

            var where = new System.Text.StringBuilder(" WHERE 1=1 AND  ExRequest_Status = 3");
            var wherePrev = new System.Text.StringBuilder(" WHERE 1=1  AND ExRequest_Status = 3");

            // Filter ExType
            if (!string.IsNullOrEmpty(qsType))
            {
                where.Append(" AND ExRequest_ExType = @ExType ");
                wherePrev.Append(" AND ExRequest_ExType = @ExType ");
                db1.Paramet_cm.Add("@ExType", qsType);
            }

            // Filter thời gian
            if (fromYear > 0 && toYear > 0)
            {
                // Có cả 2 dropdown → lọc khoảng từ mf đến mt
                where.Append(@" AND ExRequest_Date >= DATEFROMPARTS(@FromYear, @FromMonth, 1)
                            AND ExRequest_Date <  DATEADD(MONTH, 1, DATEFROMPARTS(@ToYear, @ToMonth, 1)) ");
                db1.Paramet_cm.Add("@FromYear", fromYear.ToString());
                db1.Paramet_cm.Add("@FromMonth", fromMonth.ToString());
                db1.Paramet_cm.Add("@ToYear", toYear.ToString());
                db1.Paramet_cm.Add("@ToMonth", toMonth.ToString());

                // Kỳ trước = lùi lại đúng số tháng tương đương
                int totalMonths = (toYear - fromYear) * 12 + (toMonth - fromMonth) + 1;
                DateTime dtPrevFrom = new DateTime(fromYear, fromMonth, 1).AddMonths(-totalMonths);
                DateTime dtPrevTo = new DateTime(toYear, toMonth, 1).AddMonths(-totalMonths);
                wherePrev.Append(@" AND ExRequest_Date >= DATEFROMPARTS(@PrevFromYear, @PrevFromMonth, 1)
                                AND ExRequest_Date <  DATEADD(MONTH, 1, DATEFROMPARTS(@PrevToYear, @PrevToMonth, 1)) ");
                db1.Paramet_cm.Add("@PrevFromYear", dtPrevFrom.Year.ToString());
                db1.Paramet_cm.Add("@PrevFromMonth", dtPrevFrom.Month.ToString());
                db1.Paramet_cm.Add("@PrevToYear", dtPrevTo.Year.ToString());
                db1.Paramet_cm.Add("@PrevToMonth", dtPrevTo.Month.ToString());
            }
            else if (fromYear > 0)
            {
                // Chỉ chọn dropdown 1 → đúng tháng đó
                where.Append(" AND YEAR(ExRequest_Date) = @Year AND MONTH(ExRequest_Date) = @Month ");
                db1.Paramet_cm.Add("@Year", fromYear.ToString());
                db1.Paramet_cm.Add("@Month", fromMonth.ToString());

                // Kỳ trước = tháng liền trước
                int prevMonth = fromMonth - 1, prevYear = fromYear;
                if (prevMonth == 0) { prevMonth = 12; prevYear--; }
                wherePrev.Append(" AND YEAR(ExRequest_Date) = @PrevYear AND MONTH(ExRequest_Date) = @PrevMonth ");
                db1.Paramet_cm.Add("@PrevYear", prevYear.ToString());
                db1.Paramet_cm.Add("@PrevMonth", prevMonth.ToString());
            }
            else
            {
                // Mặc định: từ tháng 1 đến tháng hiện tại của năm hiện tại
                where.Append(@" AND ExRequest_Date >= DATEFROMPARTS(@CurYear, 1, 1)
                            AND ExRequest_Date <  DATEADD(MONTH, 1, DATEFROMPARTS(@CurYear, @CurMonth, 1)) ");
                db1.Paramet_cm.Add("@CurYear", DateTime.Now.Year.ToString());
                db1.Paramet_cm.Add("@CurMonth", DateTime.Now.Month.ToString());

                // Kỳ trước = cùng khoảng năm ngoái
                wherePrev.Append(@" AND ExRequest_Date >= DATEFROMPARTS(@PrevYear, 1, 1)
                                AND ExRequest_Date <  DATEADD(MONTH, 1, DATEFROMPARTS(@PrevYear, @PrevMonth, 1)) ");
                db1.Paramet_cm.Add("@PrevYear", (DateTime.Now.Year - 1).ToString());
                db1.Paramet_cm.Add("@PrevMonth", DateTime.Now.Month.ToString());
            }


            // =========================================================
            // QUERY 2: KPI — SumMoney, SumRequest, % so kỳ trước
            // =========================================================
            string sqlCurrent = $"SELECT SUM(ExRequest_RequestMoney) AS SumMoney, COUNT(ExRequest_ID) AS SumRequest FROM dk_ExRequest {where}";
            string sqlPrev = $"SELECT SUM(ExRequest_RequestMoney) AS PrevMoney FROM dk_ExRequest {wherePrev}";

            db1.SQL_command = sqlCurrent;
            SqlDataReader rd1 = db1.DataReaderDB_parameters(db1.SQL_command, db1.Paramet_cm);

            decimal sumMoney = 0;
            int sumRequest = 0;
            if (rd1.Read())
            {
                sumMoney = rd1["SumMoney"] != DBNull.Value ? Convert.ToDecimal(rd1["SumMoney"]) : 0;
                sumRequest = rd1["SumRequest"] != DBNull.Value ? Convert.ToInt32(rd1["SumRequest"]) : 0;
            }
            rd1.Close();

            // Kỳ trước — dùng chung Paramet_cm vì params đã build đủ ở trên
            DB_Action db1b = new DB_Action();
            db1b.SQL_command = sqlPrev;
            db1b.Paramet_cm = db1.Paramet_cm;

            SqlDataReader rdPrev = db1b.DataReaderDB_parameters(db1b.SQL_command, db1b.Paramet_cm);
            decimal prevMoney = 0;
            if (rdPrev.Read())
                prevMoney = rdPrev["PrevMoney"] != DBNull.Value ? Convert.ToDecimal(rdPrev["PrevMoney"]) : 0;
            rdPrev.Close();

            // Gán KPI card 1 & 2
            sum_money.InnerText = sumMoney.ToString("N0");
            sum_request.InnerText = sumRequest.ToString();

            // % so kỳ trước
            if (prevMoney > 0)
            {
                decimal pct = Math.Round((sumMoney - prevMoney) / prevMoney * 100, 1);
                string arrow = pct >= 0 ? "↑" : "↓";
                string cls = pct >= 0 ? "up" : "down";
                string label = (fromYear > 0 && toYear > 0) ? "期" : (fromYear > 0 ? "月" : "年");
                mom_diff.InnerHtml = $"<span class='r04-kpi-sub {cls}'>{arrow} {Math.Abs(pct)}% 較上{label}高出</span>";
            }
            else
            {
                mom_diff.InnerHtml = "";
            }


            // =========================================================
            // QUERY 3: Donut — GROUP BY ExType, dùng chung where + params
            // =========================================================
            DB_Action db2 = new DB_Action();
            db2.Paramet_cm = db1.Paramet_cm;
            db2.SQL_command = $@"
            SELECT
                t.ExType_Name,
                SUM(r.ExRequest_RequestMoney) AS TypeMoney
            FROM dk_ExRequest r
            LEFT JOIN dk_ExType t ON t.ExType_ID = r.ExRequest_ExType
            {where}
            GROUP BY r.ExRequest_ExType, t.ExType_Name
            ORDER BY TypeMoney DESC";

            SqlDataReader rdDonut = db2.DataReaderDB_parameters(db2.SQL_command, db2.Paramet_cm);

            decimal totalDonut = 0;
            var donutRaw = new List<(string Name, decimal Money)>();

            while (rdDonut.Read())
            {
                string name = rdDonut["ExType_Name"].ToString();
                decimal money = rdDonut["TypeMoney"] != DBNull.Value ? Convert.ToDecimal(rdDonut["TypeMoney"]) : 0;
                donutRaw.Add((name, money));
                totalDonut += money;
            }
            rdDonut.Close();

            // KPI card 3 — top category
            if (donutRaw.Count > 0)
            {
                top_category.InnerText = donutRaw[0].Name;
                decimal topPct = totalDonut > 0 ? Math.Round(donutRaw[0].Money / totalDonut * 100, 0) : 0;
                top_category_pct.InnerText = $"佔比 {topPct}%";
            }
            else
            {
                top_category.InnerText = "--";
                top_category_pct.InnerText = "";
            }

            // Build JSON cho JS vẽ donut
            var sbDonut = new System.Text.StringBuilder("[");
            for (int i = 0; i < donutRaw.Count; i++)
            {
                decimal pct = totalDonut > 0 ? Math.Round(donutRaw[i].Money / totalDonut * 100, 1) : 0;
                string safeName = donutRaw[i].Name.Replace("\"", "\\\"");
                if (i > 0) sbDonut.Append(",");
                sbDonut.Append($"{{\"name\":\"{safeName}\",\"pct\":{pct},\"money\":{donutRaw[i].Money}}}");
            }
            sbDonut.Append("]");
            donut_json.InnerText = sbDonut.ToString();


            // =========================================================
            // QUERY 4: Bar chart — 6 tháng gần nhất
            // Mốc: nếu có chọn tháng kết thúc thì lấy toMonth, không thì tháng hiện tại
            // =========================================================
            int barYear = toYear > 0 ? toYear : (fromYear > 0 ? fromYear : DateTime.Now.Year);
            int barMonth = toMonth > 0 ? toMonth : (fromMonth > 0 ? fromMonth : DateTime.Now.Month);

            //DB_Action db3 = new DB_Action();
            //db3.Paramet_cm.Clear();
            //db3.Paramet_cm.Add("@BarYear", barYear.ToString());
            //db3.Paramet_cm.Add("@BarMonth", barMonth.ToString());

            //string whereBar = @" WHERE ExRequest_Date >= DATEADD(MONTH, -5, DATEFROMPARTS(@BarYear, @BarMonth, 1))
            //                  AND   ExRequest_Date <  DATEADD(MONTH,  1, DATEFROMPARTS(@BarYear, @BarMonth, 1)) ";
            //if (!string.IsNullOrEmpty(qsType))
            //{
            //    whereBar += " AND ExRequest_ExType = @ExType ";
            //    db3.Paramet_cm.Add("@ExType", qsType);
            //}

            //db3.SQL_command = $@"
            //SELECT
            //    YEAR(ExRequest_Date)            AS Y,
            //    MONTH(ExRequest_Date)           AS M,
            //    SUM(ExRequest_RequestMoney)     AS MonthMoney
            //FROM dk_ExRequest
            //{whereBar}
            //GROUP BY YEAR(ExRequest_Date), MONTH(ExRequest_Date)
            //ORDER BY Y, M";

            //SqlDataReader rdBar = db3.DataReaderDB_parameters(db3.SQL_command, db3.Paramet_cm);
            //var sbBar = new System.Text.StringBuilder("[");
            //bool first = true;

            //while (rdBar.Read())
            //{
            //    int m = Convert.ToInt32(rdBar["M"]);
            //    decimal money = rdBar["MonthMoney"] != DBNull.Value ? Convert.ToDecimal(rdBar["MonthMoney"]) : 0;
            //    if (!first) sbBar.Append(",");
            //    sbBar.Append($"{{\"label\":\"{m}月\",\"money\":{money}}}");
            //    first = false;
            //}
            //sbBar.Append("]");
            //rdBar.Close();

            //bar_json.InnerText = sbBar.ToString();

            // =========================================================
            // QUERY 3: Bar chart — thay thế hoàn toàn đoạn Query 3 cũ
            // =========================================================

            DB_Action db3 = new DB_Action();
            db3.Paramet_cm.Clear();

            string whereBar;
            string groupByBar;
            string labelCol;

            // ── Xác định tổng số tháng nếu có khoảng ──
            int totalMonthsSelected = 0;
            if (fromYear > 0 && toYear > 0)
                totalMonthsSelected = (toYear - fromYear) * 12 + (toMonth - fromMonth) + 1;

            // ── Chọn WHERE + GROUP BY theo từng trường hợp ──

            if (fromYear > 0 && toYear == 0 && string.IsNullOrEmpty(qsType))
            {
                // CASE 1: Chỉ có mf, không có type
                // → Hiện từng type trong tháng đó (trục X = danh mục)
                whereBar = @" WHERE r.ExRequest_Status = 3
                                AND YEAR(r.ExRequest_Date)  = @BarYear
                                AND MONTH(r.ExRequest_Date) = @BarMonth ";
                groupByBar = " GROUP BY r.ExRequest_ExType, t.ExType_Name ";
                labelCol = "type"; // JS sẽ dùng ExType_Name làm label
                db3.Paramet_cm.Add("@BarYear", fromYear.ToString());
                db3.Paramet_cm.Add("@BarMonth", fromMonth.ToString());
            }
            else if (fromYear > 0 && toYear == 0 && !string.IsNullOrEmpty(qsType))
            {
                // CASE 2: Chỉ có mf + có type → 1 cột tổng tháng đó của type đó
                whereBar = @" WHERE r.ExRequest_Status = 3
                                AND YEAR(r.ExRequest_Date)  = @BarYear
                                AND  MONTH(r.ExRequest_Date) = @BarMonth
                                AND  r.ExRequest_ExType      = @ExType ";
                groupByBar = " GROUP BY YEAR(r.ExRequest_Date), MONTH(r.ExRequest_Date) ";
                labelCol = "month";
                db3.Paramet_cm.Add("@BarYear", fromYear.ToString());
                db3.Paramet_cm.Add("@BarMonth", fromMonth.ToString());
                db3.Paramet_cm.Add("@ExType", qsType);
            }
            else if (fromYear > 0 && toYear > 0)
            {
                // CASE 3: Có cả mf + mt
                // Nếu > 6 tháng → vẫn lấy đủ, JS sẽ scroll
                // Nếu có type → lọc theo type, không gộp
                whereBar = @" WHERE r.ExRequest_Status = 3
                                AND r.ExRequest_Date >= DATEFROMPARTS(@BarFromYear, @BarFromMonth, 1)
                                AND r.ExRequest_Date <  DATEADD(MONTH, 1, DATEFROMPARTS(@BarToYear, @BarToMonth, 1)) ";
                db3.Paramet_cm.Add("@BarFromYear", fromYear.ToString());
                db3.Paramet_cm.Add("@BarFromMonth", fromMonth.ToString());
                db3.Paramet_cm.Add("@BarToYear", toYear.ToString());
                db3.Paramet_cm.Add("@BarToMonth", toMonth.ToString());

                if (!string.IsNullOrEmpty(qsType))
                {
                    whereBar += " AND r.ExRequest_ExType = @ExType ";
                    db3.Paramet_cm.Add("@ExType", qsType);
                }

                groupByBar = " GROUP BY YEAR(r.ExRequest_Date), MONTH(r.ExRequest_Date) ";
                labelCol = "month";
            }
            else
            {
                // CASE 4: Mặc định → 6 tháng gần nhất
                whereBar = @" WHERE r.ExRequest_Status = 3
                                AND r.ExRequest_Date >= DATEADD(MONTH, -5, DATEFROMPARTS(@BarYear, @BarMonth, 1))
                                AND r.ExRequest_Date <  DATEADD(MONTH,  1, DATEFROMPARTS(@BarYear, @BarMonth, 1)) ";
                db3.Paramet_cm.Add("@BarYear", DateTime.Now.Year.ToString());
                db3.Paramet_cm.Add("@BarMonth", DateTime.Now.Month.ToString());

                if (!string.IsNullOrEmpty(qsType))
                {
                    whereBar += " AND r.ExRequest_ExType = @ExType ";
                    db3.Paramet_cm.Add("@ExType", qsType);
                }

                groupByBar = " GROUP BY YEAR(r.ExRequest_Date), MONTH(r.ExRequest_Date) ";
                labelCol = "month";
            }

            // ── Build SQL theo labelCol ──
            if (labelCol == "type")
            {
                db3.SQL_command = $@"
        SELECT
            t.ExType_Name                   AS Label,
            SUM(r.ExRequest_RequestMoney)   AS MonthMoney
        FROM dk_ExRequest r
        LEFT JOIN dk_ExType t ON t.ExType_ID = r.ExRequest_ExType
        {whereBar}
        {groupByBar}
        ORDER BY MonthMoney DESC";
            }
            else
            {
                db3.SQL_command = $@"
        SELECT
            YEAR(r.ExRequest_Date)          AS Y,
            MONTH(r.ExRequest_Date)         AS M,
            SUM(r.ExRequest_RequestMoney)   AS MonthMoney
        FROM dk_ExRequest r
        LEFT JOIN dk_ExType t ON t.ExType_ID = r.ExRequest_ExType
        {whereBar}
        {groupByBar}
        ORDER BY Y, M";
            }

            SqlDataReader rdBar = db3.DataReaderDB_parameters(db3.SQL_command, db3.Paramet_cm);

            var sbBar = new System.Text.StringBuilder("[");
            bool firstBar = true;

            while (rdBar.Read())
            {
                string label;
                decimal money = rdBar["MonthMoney"] != DBNull.Value ? Convert.ToDecimal(rdBar["MonthMoney"]) : 0;

                if (labelCol == "type")
                {
                    label = rdBar["Label"].ToString().Replace("\"", "\\\"");
                }
                else
                {
                    int m = Convert.ToInt32(rdBar["M"]);
                    int y = Convert.ToInt32(rdBar["Y"]);
                    // Hiện năm kèm theo nếu khoảng span qua 2 năm
                    label = (totalMonthsSelected > 12 || (fromYear > 0 && toYear > 0 && fromYear != toYear))
                            ? $"{y}/{m}月"
                            : $"{m}月";
                }

                if (!firstBar) sbBar.Append(",");
                sbBar.Append($"{{\"label\":\"{label}\",\"money\":{money}}}");
                firstBar = false;
            }
            sbBar.Append("]");
            rdBar.Close();

            // Truyền thêm metadata để JS biết có cần scroll không
            bool needScroll = totalMonthsSelected > 6;
            bar_json.InnerText = $"{{\"scroll\":{(needScroll ? "true" : "false")},\"data\":{sbBar}}}";

        }
        catch (Exception ex)
        {
            tool.HtmEnd("LoadData 發生錯誤: " + ex.Message, 1, "");
        }
    }



    // Fill data for ex type
    private void BindExType()
    {

        string sql = @"
                SELECT ExType_ID, ExType_Name from dk_ExType where ExType_Status = 1;";

        DB_Action d1 = new DB_Action();
        d1.SQL_command = sql;
        d1.Paramet_cm.Clear();
        d1.DB_dr = d1.DataReaderDB_parameters(d1.SQL_command, d1.Paramet_cm);

        while (d1.DB_dr.Read())
        {

            string typeid = d1.DB_dr["ExType_ID"].ToString();
            string typename = d1.DB_dr["ExType_Name"].ToString();

            ListItem item = new ListItem(typename, typeid);

            dd_ExType.Items.Add(item);
        }
        d1.DataReader_Dispose();
    }


    // Fill data for date range dropdowns
    private void BindDateRange()
    {
        dd_MonthFrom.Items.Clear();
        dd_MonthTo.Items.Clear();

        //dd_MonthFrom.Items.Add(new ListItem("開始月份", ""));   // placeholder
        //dd_MonthTo.Items.Add(new ListItem("結束月份", ""));     // placeholder

        dd_MonthFrom.Items.Add(new ListItem("年/月", ""));   // placeholder
        dd_MonthTo.Items.Add(new ListItem("年/月", ""));     // placeholder

        // Từ tháng 1 năm ngoái đến tháng hiện tại
        // Ví dụ: hiện tại 5/2026 → từ 1/2025 đến 5/2026
        DateTime start = new DateTime(DateTime.Now.Year - 1, 1, 1);
        DateTime end = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);

        for (DateTime d = start; d <= end; d = d.AddMonths(1))
        {
            string value = $"{d.Year:0000}-{d.Month:00}";
            string text = $"{d.Year}年 {d.Month}月";
            //string text = $"{d.Year}/{d.Month}";
            dd_MonthFrom.Items.Add(new ListItem(text, value));
            dd_MonthTo.Items.Add(new ListItem(text, value));
        }
    }


    #endregion


    #region Search - filter 

    protected void FilterChanged(object sender, EventArgs e)
    {
        // Luôn reset về trang 1 khi thay đổi bộ lọc
        RedirectWithFilters();
    }

    protected void Search(object sender, EventArgs e)
    {
        // Luôn reset về trang 1 khi nhấn nút tìm kiếm
        RedirectWithFilters();
    }


    #endregion




}
