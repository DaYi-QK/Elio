using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.UI;
using System.Web.UI.WebControls;
using static QRCoder.PayloadGenerator;

public partial class CalendarOAuthCallback : System.Web.UI.Page
{
    public class GoogleTokenResponse
    {
        public string access_token { get; set; }
        public string refresh_token { get; set; }
        public int expires_in { get; set; }
        public string token_type { get; set; }
        public string scope { get; set; }
    }


    protected void Page_Load(object sender, EventArgs e)
    {
        //string code = Request.QueryString["code"];
        //string bookingCode = Request.QueryString["state"];

        //if (string.IsNullOrEmpty(code))
        //{
        //    Response.Write("Không nhận được authorization code.");
        //    return;
        //}

        //// 👉 Redirect URI = chính URL callback hiện tại
        //string redirectUri = Request.Url.GetLeftPart(UriPartial.Path);

        //// 👉 Đổi code → token
        //var token = ExchangeCodeForToken(code, redirectUri);

        //if (token == null)
        //{
        //    Response.Write("Lỗi đổi token.");
        //    return;
        //}

        //// TẠM THỜI chỉ hiển thị OK
        //Response.Write("Xác thực Google Calendar thành công 🎉<br/>");
        //Response.Write("Booking: " + bookingCode);

        string code = Request.QueryString["code"];
        string bookingId = Request.QueryString["state"];


        if (string.IsNullOrEmpty(code) || string.IsNullOrEmpty(bookingId))
        {
            Response.Write("invalid value to authorise");
            return;
        }



        // 1️⃣ Đổi code → access_token (bạn đã làm OK rồi)
        //string redirectUri = Request.Url.GetLeftPart(UriPartial.Path);

        //string appPath = System.Configuration.ConfigurationManager.AppSettings["appendStr"];
        string redirectUri = GetPublicBaseUrl() + "/CalendarOAuthCallback.aspx";



        var token = ExchangeCodeForToken(code, redirectUri);
        if (token == null || string.IsNullOrEmpty(token.access_token))
        {
            Response.Write("Cannot get access token");
            return;
        }

        string accessToken = token.access_token;

        // 2️⃣ Load booking từ DB
        CalendarEventModel ev = LoadBookingForCalendar(bookingId);

        CreateGoogleCalendarEvent(accessToken, ev);

        // 4️⃣ Redirect user
        //Response.Redirect("Booking_detail.aspx?id=" + bookingId);
        Response.Redirect("https://calendar.google.com/calendar/r");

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
        //string appPath = System.Configuration.ConfigurationManager.AppSettings["appendStr"];

        //string appPath = req.ApplicationPath?.TrimEnd('/');
        //if (string.IsNullOrEmpty(appPath) || appPath == "/")
        //    appPath = string.Empty;

        //// ===== 5. Final public base url =====
        //return $"{scheme}://{authority}{appPath}";

        // ===== 4. Resolve application path (/bpm) =====
        string appPath = System.Configuration.ConfigurationManager.AppSettings["appendStr"];
        //string appPath = req.ApplicationPath?.TrimEnd('/');
        if (string.IsNullOrEmpty(appPath) || appPath == "/")
            appPath = string.Empty;

        // ===== 5. Final public base url =====
        return $"{scheme}://{authority}/{appPath.TrimEnd('/')}";
    }

    private GoogleTokenResponse ExchangeCodeForToken(string code, string redirectUri)
    {
        var data = new StringBuilder();
        data.Append("code=").Append(HttpUtility.UrlEncode(code));
        data.Append("&client_id=").Append(HttpUtility.UrlEncode("83992597110-0v9060gb0g0pugakmgha31kskn0jbq3j.apps.googleusercontent.com"));
        data.Append("&client_secret=").Append(HttpUtility.UrlEncode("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"));
        data.Append("&redirect_uri=").Append(HttpUtility.UrlEncode(redirectUri));
        data.Append("&grant_type=authorization_code");

        var req = (HttpWebRequest)WebRequest.Create("https://oauth2.googleapis.com/token");
        req.Method = "POST";
        req.ContentType = "application/x-www-form-urlencoded";

        using (var stream = new StreamWriter(req.GetRequestStream()))
        {
            stream.Write(data.ToString());
        }

        try
        {
            using (var resp = (HttpWebResponse)req.GetResponse())
            using (var reader = new StreamReader(resp.GetResponseStream()))
            {
                string json = reader.ReadToEnd();
                return JsonConvert.DeserializeObject<GoogleTokenResponse>(json);
            }
        }
        catch
        {
            return null;
        }
    }


    private CalendarEventModel LoadBookingForCalendar(string bookingId)
    {
        string sql = @"
        SELECT
            Booking_Subject,
            Booking_MeetingDate,
            Booking_StartTime,
            Booking_EndTime,
            Booking_Room,
            Booking_MeetPeople
        FROM dk_Booking
        WHERE LTRIM(RTRIM(Booking_ID)) = LTRIM(RTRIM(@id));
    ";

        DB_Action d = new DB_Action();
        d.SQL_command = sql;
        d.Paramet_cm.Clear();
        d.Paramet_cm.Add("@id", bookingId);

        using (SqlDataReader r = d.DataReaderDB_parameters(d.SQL_command, d.Paramet_cm))
        {
            if (r == null || !r.Read())
                throw new Exception("Booking not found");

            DateTime date = SafeDate(r, "Booking_MeetingDate") ?? DateTime.Now;
            string tStart = ToHHmm(SafeStr(r, "Booking_StartTime"));
            string tEnd = ToHHmm(SafeStr(r, "Booking_EndTime"));

            return new CalendarEventModel
            {
                BookingCode = bookingId,
                Purpose = SafeStr(r, "Booking_Subject"),
                Room = SafeStr(r, "Booking_Room"),
                MeetPeople = SafeStr(r, "Booking_MeetPeople"),

                StartDateTime = DateTime.Parse($"{date:yyyy-MM-dd} {tStart}"),
                EndDateTime = DateTime.Parse($"{date:yyyy-MM-dd} {tEnd}"),

                TimeZone = "Asia/Ho_Chi_Minh"
            };

        }
    }




    private void CreateGoogleCalendarEvent(string accessToken, CalendarEventModel ev)
    {
        var payload = new
        {
            summary = ev.Title,
            description = ev.Description,
            location = ev.Room,
            start = new
            {
                dateTime = ev.StartDateTime.ToString("yyyy-MM-ddTHH:mm:ss"),
                timeZone = ev.TimeZone
            },
            end = new
            {
                dateTime = ev.EndDateTime.ToString("yyyy-MM-ddTHH:mm:ss"),
                timeZone = ev.TimeZone
            }
        };



        string json = new JavaScriptSerializer().Serialize(payload);

        HttpWebRequest req = (HttpWebRequest)WebRequest.Create(
            "https://www.googleapis.com/calendar/v3/calendars/primary/events"
        );

        req.Method = "POST";
        req.ContentType = "application/json";
        req.Headers.Add("Authorization", "Bearer " + accessToken);

        using (var sw = new StreamWriter(req.GetRequestStream()))
            sw.Write(json);

        try
        {
            using (var resp = (HttpWebResponse)req.GetResponse())
            {
                // success
            }
        }
        catch (WebException ex)
        {
            using (var sr = new StreamReader(ex.Response.GetResponseStream()))
            {
                string err = sr.ReadToEnd();
                Response.Write("<pre>" + err + "</pre>");
            }
        }

    }




}