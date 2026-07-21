using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class CalendarEvent : System.Web.UI.Page
{
    tool tool = new tool();
    protected CalendarEventModel EventData;

    protected void Page_Load(object sender, EventArgs e)
    {

        string bookingCode = Request.QueryString["bk"];

        if (string.IsNullOrWhiteSpace(bookingCode))
        {
            Response.Write("缺少 booking code");
            return;
        }

        string auto = Request.QueryString["auto"];

        if (auto == "1")
        {
            RedirectToGoogleOAuth(bookingCode);
            return;
        }



        LoadBookingForCalendarAndBind(bookingCode);
    }


    protected void LoadBookingForCalendarAndBind(string id)
    {
        string sql = @"
        SELECT
            Booking_ID,
            Booking_Subject,
            Booking_MeetingDate,
            Booking_StartTime,
            Booking_EndTime,
            Booking_Room,
            Booking_MeetPeople,
            Booking_Status
        FROM dk_Booking
        WHERE LTRIM(RTRIM(Booking_ID)) = LTRIM(RTRIM(@id))
          AND Booking_Status = 1
    ";

        DB_Action db = new DB_Action();
        db.SQL_command = sql;
        db.Paramet_cm.Clear();
        db.Paramet_cm.Add("@id", id);

        SqlDataReader r = null;

        try
        {
            r = db.DataReaderDB_parameters(db.SQL_command, db.Paramet_cm);

            if (r == null || !r.Read())
            {
                Response.Write("<script>alert('找不到已確認的預約');</script>");
                form1.Visible = false;
                return;
            }

            string purpose = SafeStr(r, "Booking_Subject");
            string room = SafeStr(r, "Booking_Room");
            string people = SafeStr(r, "Booking_MeetPeople");

            DateTime? d = SafeDate(r, "Booking_MeetingDate");
            string startRaw = SafeStr(r, "Booking_StartTime");
            string endRaw = SafeStr(r, "Booking_EndTime");

            string tStart = ToHHmm(startRaw);
            string tEnd = ToHHmm(endRaw);

            // ===== Bind ra UI =====
            lblTitle.InnerText = $"[Meeting] {purpose} – {room}";
            lblDate.InnerText = d.HasValue ? d.Value.ToString("yyyy/MM/dd") : "";
            lblTime.InnerText = $"{tStart} – {tEnd}";
            //lblRoom.InnerText = room;
            if (room == "")
            {
                divroom.Visible = false;
            }
            else
            {
                lblRoom.InnerText = room;
            }
            lblPeople.InnerText = people;
            lblBookingCode.InnerText = id;


        }
        catch (Exception ex)
        {
            tool.HtmEnd("Load calendar booking error: " + ex.Message, 2, "");
        }
        finally
        {
            if (r != null && !r.IsClosed) r.Close();
        }
    }



    #region Helpers

    private static string SafeStr(SqlDataReader r, string col)
    {
        int i = r.GetOrdinal(col);
        return r.IsDBNull(i) ? "" : r[i].ToString().Trim();
    }

    private static DateTime? SafeDate(SqlDataReader r, string col)
    {
        int i = r.GetOrdinal(col);
        if (r.IsDBNull(i)) return null;
        try
        {
            // hỗ trợ cả date/datetime/varchar
            return Convert.ToDateTime(r[i]);
        }
        catch { return null; }
    }

    private static string ToHHmm(string raw)
    {
        if (string.IsNullOrWhiteSpace(raw)) return "";
        // thử parse time/datetime hoặc HH:mm / HHmm
        if (TimeSpan.TryParse(raw, out var ts))
            return $"{(int)ts.TotalHours:00}:{ts.Minutes:00}";

        if (DateTime.TryParse(raw, out var dt))
            return dt.ToString("HH:mm");

        // HHmm (vd 1500) → 15:00
        var s = new string(raw.Where(char.IsDigit).ToArray());
        if (s.Length == 4)
            return s.Substring(0, 2) + ":" + s.Substring(2, 2);

        return raw; // fallback
    }

    #endregion

    // This function to get domain 
    public static string GetPublicBaseUrl()
    {
        var ctx = HttpContext.Current;
        var req = ctx?.Request;
        if (req == null) return string.Empty;

        // ===== 1. Resolve scheme (https / http) =====
        string scheme = null;

        // Cloudflare
        string cfVisitor = req.Headers["CF-Visitor"];
        if (!string.IsNullOrEmpty(cfVisitor))
        {
            // CF-Visitor: {"scheme":"https"}
            scheme = cfVisitor.Contains("https") ? "https" : "http";
        }

        scheme = scheme
            ?? req.Headers["X-Forwarded-Proto"]
            ?? req.Headers["X-Original-Proto"]
            ?? req.Url.Scheme;

        // ===== 2. Resolve host =====
        string host =
            req.Headers["X-Forwarded-Host"]
            ?? req.Headers["X-Original-Host"]
            ?? req.Headers["Host"]
            ?? req.Url.Authority;

        if (string.IsNullOrEmpty(host))
            return string.Empty;

        // Nếu nhiều host (proxy chain) → lấy cái đầu
        if (host.Contains(","))
            host = host.Split(',')[0].Trim();

        // ===== 3. Resolve port (nếu cần) =====
        string authority = host;
        string fwdPort = req.Headers["X-Forwarded-Port"];

        if (!string.IsNullOrEmpty(fwdPort) && !host.Contains(":"))
        {
            bool isDefault =
                (scheme == "http" && fwdPort == "80") ||
                (scheme == "https" && fwdPort == "443");

            if (!isDefault)
                authority = $"{host}:{fwdPort}";
        }

        // ===== 4. Resolve application path (/bpm) =====
        string appPath = System.Configuration.ConfigurationManager.AppSettings["appendStr"];
        //string appPath = req.ApplicationPath?.TrimEnd('/');
        if (string.IsNullOrEmpty(appPath) || appPath == "/")
            appPath = string.Empty;

        // ===== 5. Final public base url =====
        return $"{scheme}://{authority}/{appPath.TrimEnd('/')}";
    }

    protected void btnAddCalendar_Click(object sender, EventArgs e)
    {
        string bookingCode = Request.QueryString["bk"];
        if (string.IsNullOrWhiteSpace(bookingCode))
        {
            Response.Write("<script>alert('Booking code not found');</script>");
            return;
        }

        //// 1️⃣ Google OAuth config (tạm hard-code, lát nữa sẽ đưa vào config)
        //string clientId = "416631785335-lv1o3654mvmd0gtkk1q09ndth43h662q.apps.googleusercontent.com";
        //string redirectUri = GetPublicBaseUrl() + "/CalendarOAuthCallback.aspx";

        //// 2️⃣ Scope chỉ cần calendar.events
        //string scope = "https://www.googleapis.com/auth/calendar.events";

        //// 3️⃣ state để mang bookingCode qua OAuth
        //string state = HttpUtility.UrlEncode(bookingCode);

        //// 4️⃣ Build OAuth URL
        //string oauthUrl =
        //    "https://accounts.google.com/o/oauth2/v2/auth" +
        //    "?response_type=code" +
        //    "&client_id=" + HttpUtility.UrlEncode(clientId) +
        //    "&redirect_uri=" + HttpUtility.UrlEncode(redirectUri) +
        //    "&scope=" + HttpUtility.UrlEncode(scope) +
        //    "&access_type=offline" +
        //    "&prompt=consent" +
        //    "&state=" + state;

        //// 5️⃣ Redirect user sang Google
        //Response.Redirect(oauthUrl);

        RedirectToGoogleOAuth(bookingCode);
    }




    private void RedirectToGoogleOAuth(string bookingCode)
    {
        // 1️⃣ Google OAuth config
        string clientId = "83992597110-0v9060gb0g0pugakmgha31kskn0jbq3j.apps.googleusercontent.com";
        string redirectUri = GetPublicBaseUrl() + "/CalendarOAuthCallback.aspx";

        // 2️⃣ Scope chỉ cần calendar.events
        string scope = "https://www.googleapis.com/auth/calendar.events";

        // 3️⃣ state để mang bookingCode qua OAuth
        string state = HttpUtility.UrlEncode(bookingCode);
//        string state = HttpUtility.UrlEncode(
//    bookingCode + "|" + redirectUri
//);


        // 4️⃣ Build OAuth URL
        string oauthUrl =
            "https://accounts.google.com/o/oauth2/v2/auth" +
            "?response_type=code" +
            "&client_id=" + HttpUtility.UrlEncode(clientId) +
            "&redirect_uri=" + HttpUtility.UrlEncode(redirectUri) +
            "&scope=" + HttpUtility.UrlEncode(scope) +
            "&access_type=online" +
            "&state=" + state;

        // 5️⃣ Redirect user sang Google
        Response.Redirect(oauthUrl);
    }



}