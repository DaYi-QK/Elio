using DocumentFormat.OpenXml.Office2010.Excel;
using Org.BouncyCastle.Ocsp;
using QRCoder;
using SendGrid;
using SendGrid.Helpers.Mail;
using System;
using System.Activities.Expressions;
using System.Activities.Statements;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net.Mail;
using System.Net.Mime;
using System.Resources;
using System.ServiceModel.Activities;
using System.ServiceModel.Channels;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Web;
using System.Web.Script.Serialization; // JavaScriptSerializer
using System.Web.Script.Services;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;
//using static System.Net.WebRequestMethods;






public partial class Booking_detail : System.Web.UI.Page
{
    tool tools = new tool();
    Set_Cookies Set_Cookies = new Set_Cookies();
    static string af_Account = "";
    string bookingCode;
    string account = "";
    string account_name = "";

    // Call variable to write log or not
    private readonly string WriteLog = ConfigurationManager.AppSettings["WriteLog"] ?? "0";

    private static string company_name = ConfigurationManager.AppSettings["Company:Name"] ?? "";
    private static string company_phone = ConfigurationManager.AppSettings["Company:Phone"] ?? "";
    private static string company_address = ConfigurationManager.AppSettings["Company:Address"] ?? "";
    private static string company_linkAddress = ConfigurationManager.AppSettings["Company:LinkAddress"] ?? "";
    private static string company_logo = ConfigurationManager.AppSettings["Company:Logo"] ?? "";
    private static string company_countrycode = ConfigurationManager.AppSettings["Company:CountryCode"] ?? "";
    private static string company_taxid = ConfigurationManager.AppSettings["Company:TaxID"] ?? "";

    private static string mail_from = ConfigurationManager.AppSettings["MailFrom"] ?? "";



    /// <summary>
    /// Khởi tạo trang: bind danh sách phòng + phát JSON các booking pending để client kiểm tra trùng lịch.
    /// (Phần kiểm tra quyền/đăng nhập hiện đang tắt để tiện dev.)
    /// </summary>
    protected void Page_Load(object sender, EventArgs e)
    {
        string favicon = ConfigurationManager.AppSettings["Company:Logo"];
        favicon_link.Attributes["href"] = "images/" + favicon + "?v=" + favicon;

        string logoImage = company_logo ?? "default_logo.png";
        imgLogo.ImageUrl = $"images/{logoImage}";

        af_Account = Set_Cookies.GetFromCookie("LoginUser", "Account");

        bookingCode = Request.QueryString["id"];
        account = Request.QueryString["account"];


        if (!IsPostBack)
        {
            //Edit mode
            if (bookingCode != null && bookingCode != "")
            {
                chooselanguage.Visible = false;
                dtDate.Attributes["ReadOnly"] = "true";
                tmStart.Attributes["ReadOnly"] = "true";
                tmEnd.Attributes["ReadOnly"] = "true";

                // block input thay cho control asp:textbox
                dtDatePicker.Disabled = true;
                tmStartPicker.Disabled = true;
                tmEndPicker.Disabled = true;

                roomPolicyHint.Visible = false;

                txtPurpose.Attributes["ReadOnly"] = "true";
                addParticipantBtn.Visible = false;

                txtCompany.Attributes["ReadOnly"] = "true";
                txtCusname.Attributes["ReadOnly"] = "true";
                txtCusID.Attributes["ReadOnly"] = "true";
                txtCreateBy.Attributes["ReadOnly"] = "true";
                txtVehicleType.Attributes["ReadOnly"] = "true";
                txtVehicalNumber.Attributes["ReadOnly"] = "true";
                IsTruck.Attributes.Add("disabled", "disabled");
                txtPhone.Attributes["ReadOnly"] = "true";
                txtNote.Attributes["ReadOnly"] = "true";
                txtEmail.Attributes["ReadOnly"] = "true";



                EmitPendingBookingsJson(60, bookingCode);
                LoadData(bookingCode);

                var stt = GetBookingStatus(bookingCode); // if status is "3" => arrived > checkbox cancel will be hide
                if (stt == 3)
                {
                    chkCancel.Visible = false;
                }

                dtDate.Attributes["min"] = DateTime.Today.ToString("yyyy-MM-dd");
                tmStart.Attributes["step"] = "60";
                tmEnd.Attributes["step"] = "60";
            }
            // Add mode
            else
            {

                check2box.Visible = false;
                dtDate.Attributes["onfocus"] = "this.blur();";
                tmStart.Attributes["onfocus"] = "this.blur();";
                tmEnd.Attributes["onfocus"] = "this.blur();";

                string account = Request.QueryString["account"] ?? "";  // Get "account=" from query string
                                                                        // Set account to txtMeetPeople if available (not null or empty)

                account_name = GetNameFromAccount(account);

                if (account != "")
                {
                    //txtMeetPeople.Text = account;
                    txtMeetPeople.Text = account_name;
                }


                EmitPendingBookingsJson2(60);

                dtDate.Attributes["min"] = DateTime.Today.ToString("yyyy-MM-dd");
                tmStart.Attributes["step"] = "60";
                tmEnd.Attributes["step"] = "60";

                // Sửa lỗi: Gọi GenerateDailyCode_ByMax() để tạo mã mới
                txtID.Text = GenerateDailyCode_ByMax();

            }
        }
    }


    #region Global function


    // Check status of booking 
    private int? GetBookingStatus(string bookingId)
    {
        DB_Action db = new DB_Action();
        db.SQL_command = "SELECT TOP 1 Booking_Status FROM dk_Booking WHERE Booking_ID = @id";
        db.Paramet_cm.Clear();
        db.Paramet_cm.Add("@id", bookingId);

        SqlDataReader r = null;
        try
        {
            r = db.DataReaderDB_parameters(db.SQL_command, db.Paramet_cm);
            if (r.Read())
            {
                if (int.TryParse(r["Booking_Status"]?.ToString(), out int st))
                    return st;
            }
        }
        finally { if (r != null && !r.IsClosed) r.Close(); }
        return null;
    }



    //------- Add mode --------

    /// <summary>
    /// Tạo mã tăng dần theo ngày: yyyyMMdd + ### (001…)
    /// CREATE CODE increment by date: yyyyMMdd + ### (001…) EXAMPLE: 20240625001
    /// </summary>
    private string GenerateDailyCode_ByMax(DateTime? dateOverride = null)
    {
        // 1) Get date key: yyyyMMdd
        DateTime dt = dateOverride ?? DateTime.Now;
        string dateKey = dt.ToString("yyyyMMdd");

        // 2) Select MAX(Booking_ID) from dk_Booking with UPDLOCK, HOLDLOCK
        string sql = @"
        SELECT MAX(Booking_ID) AS MaxCode
        FROM dk_Booking WITH (UPDLOCK, HOLDLOCK)
        WHERE Booking_ID LIKE @DateKey + '%';
    ";

        // 3) DB_Action
        DB_Action d1 = new DB_Action();
        d1.SQL_command = sql;
        d1.Paramet_cm.Clear();
        d1.Paramet_cm.Add("@DateKey", dateKey);

        SqlDataReader r = null;
        string maxCode = null;

        try
        {
            r = d1.DataReaderDB_parameters(d1.SQL_command, d1.Paramet_cm);
            if (r != null && r.Read() && r[0] != DBNull.Value)
            {
                maxCode = r[0].ToString();
            }
        }
        finally
        {
            if (r != null && !r.IsClosed) r.Close();
        }

        // 4) Create nextSeq
        int nextSeq = 1;
        if (!string.IsNullOrEmpty(maxCode))
        {
            // get maxcode's last 3 digits and increment
            if (maxCode.Length >= 11)
            {
                int lastSeq;
                if (int.TryParse(maxCode.Substring(8, 3), out lastSeq))
                {
                    nextSeq = lastSeq + 1;
                }
            }
        }

        // 5) Combine key by date + nextSeq
        string newCode = dateKey + nextSeq.ToString("D3");
        return newCode;
    }


    /// <summary>
    /// Phát JSON theo NGÀY: { "yyyy-MM-dd": [[startMin,endMin], ...] }
    /// Gộp (merge) các đoạn chồng lắp, bỏ qua Booking_Status = 2 (đã取消).
    /// </summary>
    private void EmitPendingBookingsJson2(int daysForward = 60)
    {
        // Helper
        int ToMinutes(object val)
        {
            if (val == null) return -1;
            if (val is TimeSpan ts) return (int)ts.TotalMinutes;
            var s = val.ToString();
            if (TimeSpan.TryParse(s, out var t)) return (int)t.TotalMinutes;
            if (DateTime.TryParse(s, out var dt)) return dt.Hour * 60 + dt.Minute;
            return -1;
        }

        List<int[]> MergeRanges(List<int[]> ranges)
        {
            ranges.Sort((a, b) => a[0].CompareTo(b[0]));
            var outList = new List<int[]>();

            foreach (var seg in ranges) // ⬅️ đổi tên r -> seg
            {
                if (outList.Count == 0 || seg[0] > outList[outList.Count - 1][1])
                {
                    outList.Add(new int[] { seg[0], seg[1] });
                }
                else
                {
                    // lấy phần tử cuối ra và mở rộng 'end'
                    var last = outList[outList.Count - 1];
                    last[1] = Math.Max(last[1], seg[1]);
                }
            }
            return outList;
        }


        var byDate = new Dictionary<string, List<int[]>>();

        var db = new DB_Action();
        db.SQL_command = @"
        SELECT 
            CONVERT(date, Booking_MeetingDate) AS MeetingDate,
            --Booking_StartTime AS StartTime,
            --Booking_EndTime   AS EndTime
            CONVERT(time, Booking_StartTime) AS StartTime,
            CONVERT(time, Booking_EndTime) AS EndTime
        FROM dk_Booking
        WHERE Booking_Status <> 2
          AND CONVERT(date, Booking_MeetingDate) >= CONVERT(date, GETDATE())
          AND CONVERT(date, Booking_MeetingDate) < DATEADD(DAY, CONVERT(int, @Days), CONVERT(date, GETDATE()))
    ";
        db.Paramet_cm.Clear();
        db.Paramet_cm.Add("@Days", daysForward.ToString());

        SqlDataReader r = null;
        try
        {
            r = db.DataReaderDB_parameters(db.SQL_command, db.Paramet_cm);
            while (r.Read())
            {
                var ymd = Convert.ToDateTime(r["MeetingDate"]).ToString("yyyy-MM-dd");
                var sMin = ToMinutes(r["StartTime"]);
                var eMin = ToMinutes(r["EndTime"]);
                if (sMin < 0 || eMin <= sMin) continue;

                if (!byDate.ContainsKey(ymd)) byDate[ymd] = new List<int[]>();
                byDate[ymd].Add(new[] { sMin, eMin });
            }
        }
        finally { if (r != null && !r.IsClosed) r.Close(); }

        // Merge theo từng ngày
        var compact = new Dictionary<string, List<int[]>>();
        foreach (var kv in byDate)
            compact[kv.Key] = MergeRanges(kv.Value);

        // xuất thẳng __pendingByDate (client không phải tự gộp nữa)
        var json = new JavaScriptSerializer().Serialize(compact);
        litBookingData.Text = $"<script>window.__pendingByDate = {json};</script>";
    }



    /// <summary>
    /// Kiểm tra trùng thời gian theo NGÀY (không theo phòng), bỏ qua trạng thái = 2 (取消).
    /// </summary>
    private bool HasTimeConflictByDate(DateTime date, TimeSpan start, TimeSpan end)
    {
        var db = new DB_Action();
        db.SQL_command = @"
        SELECT TOP 1 1
        FROM dk_Booking
        WHERE Booking_Status <> 2
          AND CONVERT(date, Booking_MeetingDate) = CONVERT(date, @Ymd)
          AND NOT ( CONVERT(time, @End)   <= CONVERT(time, Booking_StartTime)
                 OR CONVERT(time, @Start) >= CONVERT(time, Booking_EndTime))
    ";
        //AND NOT(CONVERT(time, @End)   <= Booking_StartTime
        //         OR CONVERT(time, @Start) >= Booking_EndTime )
        db.Paramet_cm.Clear();
        db.Paramet_cm.Add("@Ymd", date.ToString("yyyy-MM-dd"));
        db.Paramet_cm.Add("@Start", start.ToString(@"hh\:mm"));
        db.Paramet_cm.Add("@End", end.ToString(@"hh\:mm"));

        SqlDataReader r = null;
        try { r = db.DataReaderDB_parameters(db.SQL_command, db.Paramet_cm); return r.Read(); }
        finally { if (r != null && !r.IsClosed) r.Close(); }
    }


    // hàm lấy tên từ account truyền vào
    // function to get name from account in query string
    private string GetNameFromAccount(string account)
    {
        DB_Action db = new DB_Action();
        db.SQL_command = "SELECT TOP 1 USR002 FROM BASUSR WHERE USR001 = @Account";
        db.Paramet_cm.Clear();
        db.Paramet_cm.Add("@Account", account);
        SqlDataReader r = null;
        try
        {
            r = db.DataReaderDB_parameters(db.SQL_command, db.Paramet_cm);
            if (r.Read())
            {
                return r["USR002"].ToString();
            }
        }
        finally { if (r != null && !r.IsClosed) r.Close(); }
        return "";
    }



    #endregion


    #region Policy helpers

    /// <summary>
    /// Quy đổi Sunday=0..Saturday=6 sang Monday=1..Sunday=7.
    /// </summary>
    private static int WeekNumMon1(DateTime d) => ((int)d.DayOfWeek + 6) % 7 + 1;

    /// <summary>
    /// Model policy phòng: ngày trong tuần + giờ mở/đóng.
    /// </summary>
    private class RoomPolicy
    {
        public HashSet<int> Days { get; set; } = new HashSet<int>(); // 1..7
        public TimeSpan Open { get; set; }
        public TimeSpan Close { get; set; }
    }

    /// <summary>
    /// Lấy policy phòng theo SetRoom_ID.
    /// </summary>
    private RoomPolicy LoadRoomPolicyById(int id)
    {
        DB_Action db = new DB_Action();
        db.SQL_command = @"
            SELECT SetRoom_Days, --SetRoom_StartTime, SetRoom_EndTime
                CONVERT(varchar(5), SetRoom_StartTime, 108) AS StartHHmm,
                CONVERT(varchar(5), SetRoom_EndTime, 108) AS EndHHmm
            FROM dk_SetRoom
            WHERE SetRoom_Enable = 1 AND SetRoom_ID = @Id";
        db.Paramet_cm.Clear();
        db.Paramet_cm.Add("@Id", id.ToString());

        SqlDataReader r = null;
        try
        {
            r = db.DataReaderDB_parameters(db.SQL_command, db.Paramet_cm);
            if (r.Read())
            {
                var p = new RoomPolicy();
                string daysStr = Convert.ToString(r["SetRoom_Days"] ?? "");
                foreach (var t in daysStr.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries))
                    if (int.TryParse(t.Trim(), out int d) && d >= 1 && d <= 7) p.Days.Add(d);

                //p.Open = TimeSpan.Parse(r["SetRoom_StartTime"].ToString());
                //p.Close = TimeSpan.Parse(r["SetRoom_EndTime"].ToString());
                p.Open = TimeSpan.Parse(r["StartHHmm"].ToString());
                p.Close = TimeSpan.Parse(r["EndHHmm"].ToString());
                return p;
            }
        }
        finally { if (r != null && !r.IsClosed) r.Close(); }
        return null;
    }



    /// <summary>
    /// Hiển thị thông báo lỗi Exception một cách an toàn bằng JavaScript alert, sau đó chuyển hướng.
    /// </summary>
    /// <param name="ex">Đối tượng Exception vừa bắt được.</param>
    /// <param name="prefix">Một chuỗi tiền tố để bạn biết lỗi xảy ra ở đâu.</param>
    /// <param name="redirectUrl">URL để chuyển hướng sau khi người dùng nhấn OK.</param>
    private void ShowSafeErrorAndRedirect(Exception ex, string prefix, string redirectUrl)
    {
        // 1. Sử dụng JavaScriptSerializer để mã hóa an toàn toàn bộ thông báo lỗi.
        // Nó sẽ tự động xử lý các ký tự như ', ", \n, \r, v.v.
        string safeErrorMessage = new JavaScriptSerializer().Serialize(prefix + ":\n\n" + ex.Message);

        // 2. Tạo ra đoạn mã JavaScript để hiển thị alert
        string script = string.Format(
            "<script>alert({0}); window.location='{1}';</script>",
            safeErrorMessage, // Chuỗi đã được mã hóa an toàn
            ResolveUrl(redirectUrl) // Đảm bảo URL hợp lệ
        );

        // 3. Ghi script ra trang và kết thúc response
        Response.Write(script);
        //Response.End();
        HttpContext.Current.ApplicationInstance.CompleteRequest(); // thay cho Response.End()
    }


    /// <summary>
    /// Kiểm tra trùng thời gian trong DB theo TÊN phòng + ngày.
    /// Chỉ bỏ qua các booking có trạng thái “已取消”; các trạng thái khác đều coi là chiếm slot.
    /// </summary>
    private bool HasTimeConflictByRoomName(string roomName, DateTime date, TimeSpan start, TimeSpan end, string excludeBookingId)
    {
        DB_Action db = new DB_Action();
        var sql = new System.Text.StringBuilder(@"
        SELECT TOP 1 1
        FROM dk_Booking
        WHERE LTRIM(RTRIM(Booking_Room)) = @RoomName
          AND CONVERT(date, Booking_MeetingDate) = CONVERT(date, @Ymd)
          AND Booking_Status <> 2
          AND NOT ( CONVERT(time, @End) <= CONVERT(time, Booking_StartTime)
            OR CONVERT(time, @Start) >= CONVERT(time, Booking_EndTime))
    ");
        //AND NOT(CONVERT(time, @End) <= Booking_StartTime OR CONVERT(time, @Start) >= Booking_EndTime )
        db.Paramet_cm.Clear();
        db.Paramet_cm.Add("@RoomName", roomName);
        db.Paramet_cm.Add("@Ymd", date.ToString("yyyy-MM-dd"));
        db.Paramet_cm.Add("@Start", start.ToString(@"hh\:mm"));
        db.Paramet_cm.Add("@End", end.ToString(@"hh\:mm"));

        // THAY ĐỔI QUAN TRỌNG: Nếu có ID cần loại trừ, thêm điều kiện vào câu WHERE
        if (!string.IsNullOrEmpty(excludeBookingId))
        {
            sql.Append(" AND Booking_ID <> @ExcludeID ");
            db.Paramet_cm.Add("@ExcludeID", excludeBookingId);
        }

        db.SQL_command = sql.ToString();

        SqlDataReader r = null;
        try { r = db.DataReaderDB_parameters(db.SQL_command, db.Paramet_cm); return r.Read(); }
        finally { if (r != null && !r.IsClosed) r.Close(); }
    }


    /// <summary>
    /// Tạo JSON các booking đang chiếm slot (status = 待確認) trong N ngày tới: 
    /// { "RoomName": { "yyyy-MM-dd": [[startMin,endMin], ...] } }
    /// để client-side chặn trùng lịch theo thời gian thực.
    /// </summary>
    /// <summary>
    /// Tạo JSON các booking đang chiếm slot, loại trừ một ID cụ thể.
    /// </summary>
    private void EmitPendingBookingsJson(int daysForward = 60, string excludeBookingId = "")
    {
        var data = new Dictionary<string, Dictionary<string, List<int[]>>>();

        DB_Action db = new DB_Action();
        var sql = new System.Text.StringBuilder(@"
        SELECT 
            LTRIM(RTRIM(Booking_Room)) AS RoomKey,
            CONVERT(date, Booking_MeetingDate) AS MeetingDate,
            --Booking_StartTime AS StartTime,
            --Booking_EndTime   AS EndTime
            CONVERT(time, Booking_StartTime) AS StartTime,
            CONVERT(time, Booking_EndTime) AS EndTime
        FROM dk_Booking
        WHERE 
              Booking_Status <> 2
              AND CONVERT(date, Booking_MeetingDate) >= CONVERT(date, GETDATE())
              AND CONVERT(date, Booking_MeetingDate) < DATEADD(DAY, CONVERT(int, @Days), CONVERT(date, GETDATE()))
    ");

        db.Paramet_cm.Clear();
        db.Paramet_cm.Add("@Days", daysForward.ToString());

        // Logic loại trừ ID, giống hệt file tham khảo của bạn
        if (!string.IsNullOrEmpty(excludeBookingId))
        {
            sql.Append(" AND Booking_ID <> @ExcludeID ");
            db.Paramet_cm.Add("@ExcludeID", excludeBookingId);
        }

        db.SQL_command = sql.ToString();

        // Phần còn lại của hàm giữ nguyên...
        int ToMinutes(object val)
        {
            if (val == null) return -1;
            if (val is TimeSpan ts) return (int)ts.TotalMinutes;
            var s = val.ToString();
            if (TimeSpan.TryParse(s, out var t)) return (int)t.TotalMinutes;
            if (DateTime.TryParse(s, out var dt)) return dt.Hour * 60 + dt.Minute;
            return -1;
        }

        SqlDataReader r = null;
        try
        {
            r = db.DataReaderDB_parameters(db.SQL_command, db.Paramet_cm);
            while (r.Read())
            {
                string roomKey = (r["RoomKey"] == DBNull.Value ? "" : r["RoomKey"].ToString().Trim());
                if (string.IsNullOrEmpty(roomKey)) continue;

                string ymd = Convert.ToDateTime(r["MeetingDate"]).ToString("yyyy-MM-dd");
                int sMin = ToMinutes(r["StartTime"]);
                int eMin = ToMinutes(r["EndTime"]);
                if (sMin < 0 || eMin <= sMin) continue;

                if (!data.ContainsKey(roomKey)) data[roomKey] = new Dictionary<string, List<int[]>>();
                if (!data[roomKey].ContainsKey(ymd)) data[roomKey][ymd] = new List<int[]>();
                data[roomKey][ymd].Add(new[] { sMin, eMin });
            }
        }
        catch (Exception ex)
        {
            litBookingData.Text = "<script>window.__pendingBookings = {};</script>";
            System.Diagnostics.Debug.WriteLine("EmitPendingBookingsJson Error: " + ex.Message);
            return;
        }
        finally { if (r != null && !r.IsClosed) r.Close(); }

        var json = new JavaScriptSerializer().Serialize(data);
        litBookingData.Text = $"<script>window.__pendingBookings = {json};</script>";
    }


    #endregion



    #region Edit mode


    // Load booking data into controls
    private void LoadData(string bookingCode)
    {
        // --- 1. Get data from DB by Booking_ID ---
        DB_Action d1 = new DB_Action();
        d1.SQL_command = @"
        SELECT 
            Booking_ID, Booking_Subject, 
            --Booking_MeetingDate,
            CONVERT(date, Booking_MeetingDate) AS Booking_MeetingDate,
            --Booking_StartTime, Booking_EndTime, 
                CONVERT(time, Booking_StartTime) AS Booking_StartTime,
                CONVERT(time, Booking_EndTime) AS Booking_EndTime,
            --Booking_MeetPeople, 
            USR002 AS MeetPeopleName,
            Booking_Room, Booking_CompanyName, Booking_ContactPeople, 
            Booking_Phone, Booking_Email, Booking_Status, Booking_CustomerName, Booking_CustomerID, 
            Booking_VehicleType, Booking_VehicleNumber, Booking_IsTruck, Booking_Note
        FROM dk_Booking 
        JOIN BASUSR on BASUSR.USR011 = dk_Booking.Booking_MeetPeople
        WHERE Booking_ID = @BookingID";
        d1.Paramet_cm.Add("@BookingID", bookingCode);

        SqlDataReader r1 = null;
        try
        {
            r1 = d1.DataReaderDB_parameters(d1.SQL_command, d1.Paramet_cm);
            if (r1.Read())
            {
                //----- Fill data into controls ------
                txtID.Text = r1["Booking_ID"].ToString();
                txtPurpose.Text = r1["Booking_Subject"].ToString();

                // Handle date and time formatting
                DateTime meetingDate;
                if (DateTime.TryParse(r1["Booking_MeetingDate"].ToString(), out meetingDate))
                {
                    dtDate.Text = meetingDate.ToString("yyyy-MM-dd");
                }

                TimeSpan startTime, endTime;
                if (TimeSpan.TryParse(r1["Booking_StartTime"].ToString(), out startTime))
                {
                    tmStart.Text = startTime.ToString(@"hh\:mm");
                }
                if (TimeSpan.TryParse(r1["Booking_EndTime"].ToString(), out endTime))
                {
                    tmEnd.Text = endTime.ToString(@"hh\:mm");
                }

                //txtMeetPeople.Text = r1["Booking_MeetPeople"].ToString();
                txtMeetPeople.Text = r1["MeetPeopleName"].ToString();

                string roomName = r1["Booking_Room"].ToString();
                //ddlRoom.Text = roomName;
                txtCompany.Text = r1["Booking_CompanyName"].ToString();
                txtCreateBy.Text = r1["Booking_ContactPeople"].ToString();
                txtPhone.Text = r1["Booking_Phone"].ToString();
                txtEmail.Text = r1["Booking_Email"].ToString();
                txtCusname.Text = r1["Booking_CustomerName"].ToString();
                txtCusID.Text = r1["Booking_CustomerID"].ToString();
                txtVehicleType.Text = r1["Booking_VehicleType"].ToString();
                txtVehicalNumber.Text = r1["Booking_VehicleNumber"].ToString();
                IsTruck.Checked = r1["Booking_Note"] != DBNull.Value
                  && r1["Booking_Note"].ToString() == "1";
                txtNote.Text = r1["Booking_Note"].ToString();


                // Get status of booking
                int status = Convert.ToInt32(r1["Booking_Status"]);
                chkCancel.Checked = (status == 2);
                chkDone.Checked = (status == 1);

                // save it to ViewState for use in update
                ViewState["origStatus"] = status;
            }
            else
            {
                // Alert error and redirect if not found
                tools.HtmEnd("找不到此預約紀錄 (Booking record not found)", 2, "Booking_list.aspx");
                return;
            }
        }
        finally
        {
            if (r1 != null && !r1.IsClosed) r1.Close();
        }

        // --- 2. Query to load participant ---
        DB_Action d2 = new DB_Action();
        d2.SQL_command = "SELECT BookingOP_Name, BookingOP_Email FROM dk_BookingOP WHERE BookingOP_Code = @BookingID ORDER BY BookingOP_ID";
        d2.Paramet_cm.Add("@BookingID", bookingCode);

        SqlDataReader r2 = null;
        try
        {
            r2 = d2.DataReaderDB_parameters(d2.SQL_command, d2.Paramet_cm);
            var participantsHtml = new System.Text.StringBuilder();
            while (r2.Read())
            {
                string name = r2["BookingOP_Name"].ToString();
                string email = r2["BookingOP_Email"].ToString();

                // Build html for each participant
                participantsHtml.Append(@"
                        <div class='form-row participant-row'>
                            <div style='width: 110px; flex-shrink: 0;'></div>
                            <input type='text' name='participant_name' class='form-control w-160' readonly value='" + Server.HtmlEncode(name) + @"'>
                            <input type='email' name='participant_email' class='form-control w-240' readonly value='" + Server.HtmlEncode(email) + @"'>
                        </div>
                    ");
            }

            // Bind it to fieldset container
            participantsContainer.InnerHtml = participantsHtml.ToString();
        }
        finally
        {
            if (r2 != null && !r2.IsClosed) r2.Close();
        }
    }


    // Update booking status only
    private bool DB_Update_StatusOnly(string bookingCode, out int savedStatus)
    {
        savedStatus = chkCancel.Checked ? 2
                    : chkDone.Checked ? 1
                    : 0;

        DB_Action db = new DB_Action();
        db.SQL_command = @"
        UPDATE dk_Booking SET
            Booking_Status = @Booking_Status,
            Booking_UpdatedAt = GETDATE(),
            Booking_UpdatedBy = @Booking_UpdateBy
        WHERE Booking_ID = @Booking_ID";

        db.Paramet_cm.Clear();
        db.Paramet_cm.Add("@Booking_Status", savedStatus.ToString());
        db.Paramet_cm.Add("@Booking_UpdateBy", af_Account);
        db.Paramet_cm.Add("@Booking_ID", bookingCode);

        try
        {
            string result = db.DataReaderUpdateAction_Parameter(db.SQL_command, db.Paramet_cm, 3);
            int affected;
            return int.TryParse(result, out affected) && affected > 0;
        }
        catch (Exception ex)
        {
            ShowSafeErrorAndRedirect(ex, "Error", "Booking_detail.aspx?id=" + bookingCode);
            return false;
        }
    }


    #endregion


    #region Confirm mail

    // Build email HTML content to send
    private static string BuildEmailHtml(
      string recipientName, string bookingCode, string statusText, string company,
      string address, string phone, string purpose, string dateStr, string timeStr,
      string meetPeople, int participantCount, string participantList,
      string logoSrc, string qrCid, string qrCaption, string baseUrl)
    {
        // Get language from resources
        string greeting = string.Format(Resources.Mail.Greeting,recipientName);
        string txtBookingCode = Resources.Mail.BookingCode;
        string txtCompany = Resources.Mail.Company;
        string txtAddress = Resources.Mail.Address;

        string linkaddress = company_linkAddress.Trim();

        string txtPhone = Resources.Mail.Phone;
        string txtDetail = Resources.Mail.Detail;
        string txtShowQr = Resources.Mail.ShowQr;
        string txtMeetingQr = Resources.Mail.MeetingQr;
        string txtStatusUpdated = string.Format(Resources.Mail.StatusUpdated, statusText);


        string lblVisitPurpose = Resources.Mail.VisitPurpose;
        string lblBookingDate = Resources.Mail.BookingDate;
        string lblBookingTime = Resources.Mail.BookingTime;
        string lblMeetPeople = Resources.Mail.MeetPeople;
        //string lblMeetingRoom = Resources.Mail.MeetingRoom;
        string lblStatus = Resources.Mail.Status;

        string lblParticipants =
            string.Format(Resources.Mail.Participants, participantCount);

        string txtNone = Resources.Mail.None;

        string calendarUrl = $"{baseUrl}CalendarEvent.aspx?bk={bookingCode}&auto=1";


        return $@"
                  <!DOCTYPE html>
                  <html>
                  <head>
                    <meta charset=""utf-8"">
                    <!-- Ngăn client tự đảo màu -->
                    <meta name=""color-scheme"" content=""light"">
                    <meta name=""supported-color-schemes"" content=""light"">
                    <style>
                      :root {{ color-scheme: light only; supported-color-schemes: light only; }}
                  
                      /* Không để Apple tự đổi màu link */
                      a[x-apple-data-detectors] {{ color: inherit !important; text-decoration: underline !important; }}
                  
                      /* Outlook.com / Office 365 dark mode */
                      [data-ogsc] .force-light, [data-ogsb] .force-light,
                      [data-ogsc] .force-light * , [data-ogsb] .force-light * {{
                        background:#f5f1eb !important; color:#333 !important;
                      }}
                  
                      /* Nếu client vẫn báo đang dark -> ép lại */
                      @media (prefers-color-scheme: dark) {{
                        .force-light, .force-light * {{
                          background:#f5f1eb !important;
                          color:#333 !important;
                        }}
                        .chip, .panel, .section {{
                          background:#e9ecef !important; color:#495057 !important;
                        }}
                        a {{ color:#0d6efd !important; }}
                        img {{ filter:none !important; }}
                      }}
                    </style>
                  </head>
                  <body bgcolor=""#f3f3f3"" style=""margin:0;padding:0;background:#f3f3f3 !important;font-family:'-apple-system,BlinkMacSystemFont,'Segoe UI',
               'Microsoft JhengHei','PingFang TC','Noto Sans TC',
               Arial,sans-serif;color:#333 !important;"">
                    <table role=""presentation"" width=""100%"" cellpadding=""0"" cellspacing=""0"" bgcolor=""#f3f3f3"" style=""background:#f3f3f3 !important;padding:24px 0;"">
                      <tr>
                        <td align=""center"">
                          <table role=""presentation"" width=""480"" cellpadding=""0"" cellspacing=""0"" bgcolor=""#f5f1eb""
                                 class=""force-light"" data-ogsc
                                 style=""width:480px;max-width:96%;background:#f5f1eb !important;border:1px solid #ddd;border-radius:8px;box-shadow:0 10px 30px rgba(0,0,0,.1);"">
                            <!-- Header -->
                            <tr>
                              <td style=""padding:12px 16px;text-align:right;background:#f5f1eb !important;"">
                                <img src=""{logoSrc}"" alt=""Logo"" style=""max-height:30px;border:0;outline:none;text-decoration:none;display:inline-block;"">
                              </td>
                            </tr>
                  
                            <!-- Body -->
                            <tr>
                              <td style=""padding:0 16px 16px 16px;background:#f5f1eb !important;color:#333 !important;"">
                                <div style=""margin:0 0 8px 0;font-size:16px;line-height:1.5;color:#333 !important;"">
                                  <div>{greeting}</div>
                                </div>
                  
                                <div style=""margin:0 0 8px 0;font-size:16px;line-height:1.5;color:#333 !important;"">
                                  {txtBookingCode} <span style=""color:#007bff !important;font-weight:bold;"">{bookingCode}</span>
                  
                                </div>
                  
                                <div style=""margin:0 0 8px 0;font-size:16px;line-height:1.5;color:#dc3545 !important;font-weight:bold;"">
                                  {txtStatusUpdated}
                                </div>
                  
                                

                                <table role=""presentation"" width=""100%"" cellpadding=""0"" cellspacing=""0""
                                       style=""font-size:16px;line-height:1.5;margin-bottom:8px;color:#333 !important;"">
                                  <tr><td style=""vertical-align:top;width:110px;color:#6c757d;white-space:nowrap;"">{txtCompany}</td><td style=""font-weight:500;"">{company}</td></tr>
                                  <tr><td style=""vertical-align:top;width:110px;color:#6c757d;"">{txtAddress}</td>
                                        <td style=""font-weight:500;"">
                                            <a href=""{linkaddress}"">{address}</a>
                                        </td></tr>
                                  <tr><td style=""vertical-align:top;width:110px;color:#6c757d;"">{txtPhone}</td>
                                        <td style=""font-weight:500;"">
                                            <a href=""tel:02513569090"" style=""color:#333; text-decoration:none; font-weight:bold;"">
                                                📞 02513569090
                                            </a>
                                        </td></tr>
                                </table>
                  
                                <div class=""section"" style=""background:#e9ecef !important;color:#495057 !important;
                                font-weight:bold;text-align:center;padding:8px;border-radius:4px;margin:24px 0 16px 0;""bgcolor=""#e9ecef"">
                                {txtDetail}
                                 </div>
                  
                  
                                <table role=""presentation"" width=""100%"" cellpadding=""0"" cellspacing=""0""
                                       style=""font-size:16px;line-height:1.5;margin-bottom:8px;color:#333 !important;"">
                                  <tr><td style=""width:110px;color:#6c757d;white-space:nowrap;"">{lblVisitPurpose}</td><td style=""font-weight:500;"">{purpose}</td></tr>
                                  <tr><td style=""width:110px;color:#6c757d;"">{lblBookingDate}</td><td style=""font-weight:500;"">
                                        <a href=""{calendarUrl}"" style=""color:#1a73e8;text-decoration:underline;""
                                                target=""_blank"">{dateStr}</a>
                                        </td></tr>
                                  <tr><td style=""width:110px;color:#6c757d;"">{lblBookingTime}</td><td style=""font-weight:500;"">{timeStr}</td></tr>
                                  <tr><td style=""width:110px;color:#6c757d;"">{lblMeetPeople}</td><td style=""font-weight:500;"">{meetPeople}</td></tr>
                                  
                                  <tr><td style=""width:110px;color:#6c757d;"">{lblStatus}</td><td style=""font-weight:700;color:#007bff !important;"">{statusText}</td></tr>
                                  <tr><td style=""width:110px;color:#6c757d;"">{lblParticipants}</td>
                                      <td style=""font-weight:500;"">{(string.IsNullOrWhiteSpace(participantList) ? txtNone : participantList)}</td></tr>
                                </table>
                  
                                <div style=""background:#e9ecef !important;color:#495057 !important;font-weight:bold;text-align:center;
                                            padding:8px;border-radius:4px;margin:24px 0 16px 0;"">{txtShowQr}</div>
                  
                                <div style=""text-align:center;margin:0 0 8px 0;color:#333 !important;"">
                                  <img src=""{qrCid}"" alt=""{txtMeetingQr}"" width=""200"" height=""200""
                                       style=""display:block;margin:0 auto 12px auto;border:0;outline:none;text-decoration:none;"">
                                  <div style=""font-weight:bold;color:#555 !important;"">{qrCaption}</div>
                                  <div style=""font-weight:bold;text-align:right;"">
                                        <i> Design by <a href=""https://www.erpking.com.tw/""> Quickin </a> </i>
                                  </div>
                                </div>
                              </td>
                            </tr>
                          </table>
                        </td>
                      </tr>
                    </table>
                  </body>
                  </html>";
    }
    //<tr><td style=""width:110px;color:#6c757d;"">{lblMeetingRoom}：</td><td style=""font-weight:500;"">{room}</td></tr>


    // WebMethod to send confirm email
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
    public static string SendConfirmEmail(EmailReq p)
    {
        // Get Lang from payload to set language
        Thread.CurrentThread.CurrentUICulture =
        new CultureInfo(p.Lang ?? "en");

        Thread.CurrentThread.CurrentCulture =
            new CultureInfo(p.Lang ?? "en");


        System.Net.ServicePointManager.SecurityProtocol = System.Net.SecurityProtocolType.Tls12;

        if (string.IsNullOrWhiteSpace(p.InfoUrl))
            throw new Exception("InfoUrl is required.");

        // ====== Create QRcode ======
        byte[] qrBytes = BuildQrPng(p.InfoUrl, 200);

        // ====== LOAD LOGO from FOLDER ======
        string logoPath = HttpContext.Current.Server.MapPath("~/images/" + company_logo.Trim());

        //string logoPath = HttpContext.Current.Server.MapPath("~/images/ceasar.png");
        string qrTempPath = Path.GetTempFileName();

        // ====== CID ====== logo + qr
        string cidLogo = "logo-" + Guid.NewGuid().ToString("N");
        string cidQr = "qr-" + Guid.NewGuid().ToString("N");

        // ====== BUILD HTML ======
        string html = BuildEmailHtml(
            p.RecipientName,
            p.BookingCode,
            p.StatusText,
            p.Company,
            p.Address,
            p.Phone,
            p.Purpose,
            p.DateStr,
            p.TimeStr,
            p.MeetPeople,
            //p.Room,
            p.ParticipantCount,
            p.ParticipantList,
            "cid:" + cidLogo,
            "cid:" + cidQr,
            p.QrCaption,
            p.BaseUrl
        );

        // ====== INLINE RESOURCES ======
        // write QR into temp file
        File.WriteAllBytes(qrTempPath, qrBytes);

        var resources = new List<LinkedResource>
        {
            new LinkedResource(logoPath, "image/png")
            {
                ContentId = cidLogo,
                TransferEncoding = TransferEncoding.Base64
            },
            new LinkedResource(qrTempPath, "image/png")
            {
                ContentId = cidQr,
                TransferEncoding = TransferEncoding.Base64
            }
        };

        // ====== RECIPIENTS ======
        var tos = new List<MailAddress> { new MailAddress(p.To, p.ToName) };
        var ccs = new List<MailAddress>();
        var bccs = new List<MailAddress>();

        if (p.Participants != null)
        {
            foreach (var x in p.Participants)
            {
                if (p.SendMode == "to") tos.Add(new MailAddress(x.email, x.name));
                else if (p.SendMode == "cc") ccs.Add(new MailAddress(x.email, x.name));
                else bccs.Add(new MailAddress(x.email, x.name));
            }
        }

        // ====== SEND ======
        var mailService = new MailService();
        try
        {
            mailService.Send(tos, ccs, bccs, p.Subject, html, resources);
        }
        finally
        {
            if (System.IO.File.Exists(qrTempPath))
                System.IO.File.Delete(qrTempPath);
        }


        return "OK";
    }



    // Biuld QRcode not use qrcode.ashx
    private static byte[] BuildQrPng(string content, int targetSize = 200)
    {
        // ECC M, có quiet zone; PngByteQRCode cho ra PNG bytes rất gọn
        var gen = new QRCodeGenerator();
        var data = gen.CreateQrCode(content, QRCodeGenerator.ECCLevel.M, forceUtf8: true, utf8BOM: false);

        // Tính pixel-per-module để gần với kích thước mong muốn
        // (moduleCount ~ chiều rộng ma trận QR)
        int moduleCount = data.ModuleMatrix.Count;
        int ppm = Math.Max(1, targetSize / moduleCount);

        var png = new PngByteQRCode(data);
        return png.GetGraphic(ppm); // nền trắng, QR đen mặc định
    }


    // This function to get domain > send it to email to use for call endpoint calendar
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
        string appPath = req.ApplicationPath?.TrimEnd('/');
        if (string.IsNullOrEmpty(appPath) || appPath == "/")
            appPath = string.Empty;

        // ===== 5. Final public base url =====
        return $"{scheme}://{authority}{appPath}";
    }


    #endregion


    #region Cancel mail
    private static string BuildCancelEmailHtml(
    string recipientName, string bookingCode, string statusText, string company, string address, string phone,
    string purpose, string dateStr, string timeStr, string meetPeople,
    string logoUrl)
    {
        // Get language from resources
        string greeting = string.Format(Resources.Mail.Greeting, recipientName);
        string txtBookingCode = Resources.Mail.BookingCode;
        string txtCompany = Resources.Mail.Company;
        string txtAddress = Resources.Mail.Address;
        string txtPhone = Resources.Mail.Phone;
        string txtDetail = Resources.Mail.Detail;

        string txtStatusUpdated = string.Format(Resources.Mail.StatusUpdated, statusText);

        string lblVisitPurpose = Resources.Mail.VisitPurpose;
        string lblBookingDate = Resources.Mail.BookingDate;
        string lblBookingTime = Resources.Mail.BookingTime;
        string lblMeetPeople = Resources.Mail.MeetPeople;

        string txtSuccess = Resources.Mail.CancelText;

        return $@"
<!DOCTYPE html>
<html><head><meta charset=""utf-8"">
<meta name=""color-scheme"" content=""light""><meta name=""supported-color-schemes"" content=""light"">
<style>:root{{color-scheme:light only;supported-color-schemes:light only;}}</style>
</head>
<body bgcolor=""#f3f3f3"" style=""margin:0;padding:0;background:#f3f3f3;font-family:'-apple-system,BlinkMacSystemFont,'Segoe UI',
               'Microsoft JhengHei','PingFang TC','Noto Sans TC',
               Arial,sans-serif;color:#333 !important;"">
  <table role=""presentation"" width=""100%"" cellpadding=""0"" cellspacing=""0"" bgcolor=""#f3f3f3"" style=""padding:24px 0;""><tr><td align=""center"">
    <table role=""presentation"" width=""480"" cellpadding=""0"" cellspacing=""0"" bgcolor=""#f5f1eb"" style=""width:480px;max-width:96%;background:#f5f1eb;border:1px solid #ddd;border-radius:8px;box-shadow:0 10px 30px rgba(0,0,0,.1);"">
      <tr><td style=""padding:12px 16px;text-align:right;"">
        <img src=""{logoUrl}"" alt=""Logo"" style=""max-height:30px;border:0;outline:none;text-decoration:none;display:inline-block;"">
      </td></tr>
      <tr><td style=""padding:0 16px 16px 16px;"">
        <div style=""margin:0 0 8px 0;font-size:16px;line-height:1.5;"">{greeting}</div>
        <div style=""margin:0 0 8px 0;font-size:16px;line-height:1.5;"">{txtBookingCode} <span style=""color:#007bff;font-weight:bold;"">{bookingCode}</span></div>
        <div style=""margin:0 0 8px 0;font-size:16px;line-height:1.5;color:#dc3545;font-weight:bold;"">{txtStatusUpdated}</div>

        

        <table role=""presentation"" width=""100%"" cellpadding=""0"" cellspacing=""0""
                                       style=""font-size:16px;line-height:1.5;margin-bottom:8px;color:#333 !important;"">
                                  <tr><td style=""vertical-align:top;width:110px;color:#6c757d;white-space:nowrap;"">{txtCompany}</td><td style=""font-weight:500;"">{company}</td></tr>
                                  <tr><td style=""vertical-align:top;width:110px;color:#6c757d;"">{txtAddress}</td>
<td style=""font-weight:500;"">
<a href=""https://www.google.com/maps/place/C%C3%B4ng+Ty+C%E1%BB%95+Ph%E1%BA%A7n+Thi%E1%BA%BFt+B%E1%BB%8B+V%E1%BB%87+Sinh+Caesar+Vi%E1%BB%87t+Nam/@10.7418204,106.9262333,20.75z/data=!4m12!1m5!3m4!2zMTDCsDQ0JzM1LjYiTiAxMDbCsDU1JzM0LjgiRQ!8m2!3d10.7432222!4d106.9263333!3m5!1s0x31751888f326290d:0x2ebe263d98d0e9d7!8m2!3d10.7418204!4d106.926348!16s%2Fg%2F1pztvfq_v?entry=ttu&g_ep=EgoyMDI2MDEwNy4wIKXMDSoASAFQAw%3D%3D"">{address}</a>
</td></tr>
                                  <tr><td style=""vertical-align:top;width:110px;color:#6c757d;"">{txtPhone}</td>
<td style=""font-weight:500;"">
<a href=""tel:+842513569090"">{phone}</a>
</td></tr>
                                </table>


        <div style=""background:#e9ecef !important;color:#495057 !important;
                                font-weight:bold;text-align:center;padding:8px;border-radius:4px;margin:24px 0 16px 0;""bgcolor=""#e9ecef"">{txtDetail}</div>
        <table role=""presentation"" width=""100%"" cellpadding=""0"" cellspacing=""0"" style=""font-size:16px;line-height:1.5;margin-bottom:8px;"">
          <tr><td style=""width:110px;color:#6c757d;white-space:nowrap;"">{lblVisitPurpose}：</td><td style=""font-weight:500;"">{purpose}</td></tr>
          <tr><td style=""width:110px;color:#6c757d;"">{lblBookingDate}：</td><td style=""font-weight:500;"">{dateStr}</td></tr>
          <tr><td style=""width:110px;color:#6c757d;"">{lblBookingTime}：</td><td style=""font-weight:500;"">{timeStr}</td></tr>
          <tr><td style=""width:110px;color:#6c757d;"">{lblMeetPeople}：</td><td style=""font-weight:500;"">{meetPeople}</td></tr>
        </table>

        <div style=""margin-top:16px;text-align:center;font-weight:bold;""><i>{txtSuccess}</i></div>
        <div style=""margin-top:16px;font-weight:bold;text-align:right;"">
            <i> Design by <a href=""https://www.quickin.com.tw/""> Quickin </a> </i>
        </div>

      </td></tr>
    </table>
  </td></tr></table>
</body></html>";
    }

    //[WebMethod]
    //[ScriptMethod(ResponseFormat = ResponseFormat.Json)]
    public static void SendCancelEmail(EmailReq p)
    {
        // Bật TLS
        System.Net.ServicePointManager.SecurityProtocol = System.Net.SecurityProtocolType.Tls12;

        // Get Lang from payload to set language
        Thread.CurrentThread.CurrentUICulture =
        new CultureInfo(p.Lang ?? "en");

        Thread.CurrentThread.CurrentCulture =
            new CultureInfo(p.Lang ?? "en");


        string logoPath = HttpContext.Current.Server.MapPath("~/images/" + company_logo.Trim());

        //string logoPath = HttpContext.Current.Server.MapPath("~/images/ceasar.png");
        string cidLogo = "logo-" + Guid.NewGuid().ToString("N");


        // HTML hủy (không QR)
        string html = BuildCancelEmailHtml(
            p.RecipientName, p.BookingCode, p.StatusText, p.Company, p.Address, p.Phone,
            p.Purpose, p.DateStr, p.TimeStr, p.MeetPeople,
            //p.ParticipantCount, p.ParticipantList,
            //p.LogoUrl /* dùng URL thẳng */
            "cid:" + cidLogo
        );

        // ====== INLINE RESOURCES ======
        // write QR into temp file
        //File.WriteAllBytes(qrTempPath, qrBytes);

        var resources = new List<LinkedResource>
        {
            new LinkedResource(logoPath, "image/png")
            {
                ContentId = cidLogo,
                TransferEncoding = TransferEncoding.Base64
            }
        };

        // ====== RECIPIENTS ======
        var tos = new List<MailAddress> { new MailAddress(p.To, p.ToName) };
        var ccs = new List<MailAddress>();
        var bccs = new List<MailAddress>();

        if (p.Participants != null)
        {
            foreach (var x in p.Participants)
            {
                if (p.SendMode == "to") tos.Add(new MailAddress(x.email, x.name));
                else if (p.SendMode == "cc") ccs.Add(new MailAddress(x.email, x.name));
                else bccs.Add(new MailAddress(x.email, x.name));
            }
        }

        // ====== SEND ======
        var mailService = new MailService();
        try
        {
            mailService.Send(tos, ccs, bccs, p.Subject, html, resources);
        }
        finally
        {

        }


        //return "OK";


    }


    // Get lang from cookie and change subject accordingly
    private static string GetMailSubject(string lang, string bookingCode)
    {
        switch (lang?.ToLower())
        {
            case "zh":
                return $"通知取消預約（#{bookingCode}）";

            case "vi":
                return $"Thông báo hủy đặt lịch booking (#{bookingCode})";

            case "en":
            default:
                return $"Notice of cancellation of booking (#{bookingCode})";
        }
    }

    #endregion


    #region HANDLE SEND EMAIL -- Add mode


    // Build email HTML content to send
    private static string BuildEmailHtml(
      string recipientName, string bookingCode, string statusText, string company,
      string address, string phone, string purpose, string dateStr, string timeStr,
      string meetPeople, string room, int participantCount, string participantList,
      string logoSrc, string pngCid)
    {
        // Get language from resources
        string greeting = string.Format(Resources.Mail.Greeting, recipientName);
        string txtBookingCode = Resources.Mail.BookingCode;
        string txtCompany = Resources.Mail.Company;
        string txtAddress = Resources.Mail.Address;

        string linkaddress = company_linkAddress.Trim();

        string txtPhone = Resources.Mail.Phone;
        string txtDetail = Resources.Mail.Detail;
        //string txtShowQr = Resources.Mail.ShowQr;
        //string txtMeetingQr = Resources.Mail.MeetingQr;
        string txtStatusUpdated = string.Format(Resources.Mail.StatusUpdated, statusText);


        string lblVisitPurpose = Resources.Mail.VisitPurpose;
        //string lblBookingDate = Resources.Mail.BookingDate;
        string lblBookingTime = Resources.Mail.BookingTime;
        string lblMeetPeople = Resources.Mail.MeetPeople;
        //string lblMeetingRoom = Resources.Mail.MeetingRoom;
        string lblStatus = Resources.Mail.Status;

        string lblParticipants =
            string.Format(Resources.Mail.Participants, participantCount);

        string txtNone = Resources.Mail.None;

        string txtSuccess = Resources.Mail.SuccessText;

        return $@"
<!DOCTYPE html>
<html>
<head>
  <meta charset=""utf-8"">
</head>
<body style=""
  margin:0;
  padding:0;
  background:#f3f3f3;
  font-family:-apple-system,BlinkMacSystemFont,'Segoe UI',
               'Microsoft JhengHei','PingFang TC','Noto Sans TC',
               Arial,sans-serif;
  color:#333;
"">

<a name=""top""></a>

<table width=""100%"" cellpadding=""0"" cellspacing=""0"" role=""presentation""
       style=""background:#f3f3f3;padding:24px 0;"">
  <tr>
    <td align=""center"">

      <!-- MAIN CARD -->
      <table width=""520"" cellpadding=""0"" cellspacing=""0"" role=""presentation""
             style=""background:#ffffff;border:1px solid #ddd;border-radius:8px;"">

        <!-- HEADER -->
        <tr>
          <td width=""100%"" align=""right"" style=""padding:12px 16px;"">
            <img src=""{logoSrc}"" alt=""Logo""
                 style=""max-height:28px;display:block;border:0;"">
          </td>
        </tr>

        <!-- ================= SUMMARY ================= -->
        <tr>
          <td style=""padding:0 16px 16px;font-size:15px;line-height:1.6;"">

            <div style=""margin-bottom:10px;"">
              {greeting}
            </div>

            <!-- SUMMARY TABLE -->
            <table width=""100%"" cellpadding=""0"" cellspacing=""0"" style=""font-size:15px;"">
              <tr>
                <td style=""width:110px;color:#666;vertical-align:top;"">{txtBookingCode}</td>
                <td>
                  <strong style=""color:#0d6efd;"">{bookingCode}</strong>
                </td>
              </tr>
              <tr>
                <td style=""color:#666;vertical-align:top;padding-top:6px;"" colspan=""2"">
                    <strong style=""color:#dc3545;"">{txtStatusUpdated}</strong>
                </td>
              </tr>


              <tr>
                <td style=""color:#666;vertical-align:top;padding-top:6px;"">{txtCompany}</td>
                <td style=""padding-top:6px;"">
                  <strong>{company}</strong>
                </td>
              </tr>
              <tr>
                <td style=""color:#666;vertical-align:top;padding-top:6px;"">{txtAddress}</td>
                <td style=""padding-top:6px;"">
                  <a href=""{linkaddress}""><strong>{address}</strong></a>
                </td>
              </tr>
              <tr>
                <td style=""color:#666;vertical-align:top;padding-top:6px;"">{txtPhone}</td>
                <td style=""padding-top:6px;"">
                    <a href=""tel:02513569090"" style=""color:#333; text-decoration:none; font-weight:bold;"">
                        📞 02513569090
                    </a>
                </td>
              </tr>

            </table>

          </td>
        </tr>

        <!-- Details -->
                  <div style=""
                    background:#e9ecef;
                    text-align:center;
                    font-weight:bold;
                    padding:8px;
                    border-radius:4px;
                    margin:8px 0 8px;
                  "">
                    {txtDetail}
                  </div>

        <tr>
          <td style=""padding:0 16px 16px;font-size:15px;line-height:1.6;"">

            <!-- SUMMARY TABLE -->
            <table width=""100%"" cellpadding=""0"" cellspacing=""0"" style=""font-size:15px;"">
                <tr>
                  <td style=""color:#666;vertical-align:top;padding-top:6px;"">{lblVisitPurpose}</td>
                  <td style=""padding-top:6px;"">
                    <strong>{purpose}</strong>
                  </td>
                </tr>

                <tr>
                  <td style=""color:#666;vertical-align:top;padding-top:6px;"">{lblMeetPeople}</td>
                  <td style=""padding-top:6px;"">
                    <strong>{meetPeople}</strong>
                  </td>
                </tr>

                <tr>
                  <td style=""color:#666;vertical-align:top;padding-top:6px;"">{lblBookingTime}</td>
                  <td style=""padding-top:6px;"">
                    <strong>{dateStr} {timeStr}</strong>
                  </td>
                </tr>
                

                <tr>
                  <td style=""color:#666;vertical-align:top;padding-top:6px;"">{lblParticipants}</td>
                  <td style=""padding-top:6px;"">
                    <strong>{(string.IsNullOrWhiteSpace(participantList) ? txtNone : participantList)}</strong>
                  </td>
                </tr>

            </table>

          </td>
        </tr>

        <!-- ================= Icon success ================= -->

                  <div style=""text-align:center;"">

                        <img src=""{pngCid}"" width=""120"" height=""120""
                         style=""display:block;margin:0 auto;border:0;"">

                        <div style=""margin-top:6px;"">
                            <span style=""color:#28a745;font-weight:bold;"">{txtSuccess}</span>
                        </div>

                  </div>

                  <div style=""text-align:right;"">
                    <div style=""margin-top:6px;margin-right:16px;color:#555;"">
                      <i> Designed by <a href=""https://www.erpking.com.tw/""> Quickin </a> </i>
                    </div>

                  </div>      

                

      </table>

    </td>
  </tr>
</table>

</body>
</html>
";

    }

    // THIS FUNCTION HANDLES THE ACTUAL SENDING EMAIL PROCESS
    private static void SendConfirmEmailCore(EmailReq p)
    {
        // ===== SET CULTURE =====
        Thread.CurrentThread.CurrentUICulture =
            new CultureInfo(p.Lang ?? "en"); // for language
        Thread.CurrentThread.CurrentCulture =
            new CultureInfo(p.Lang ?? "en"); // for date, number format 

        System.Net.ServicePointManager.SecurityProtocol =
            System.Net.SecurityProtocolType.Tls12;

        //if (string.IsNullOrWhiteSpace(p.InfoUrl))
        //    throw new Exception("InfoUrl is required.");

        // ===== QR =====
        //byte[] qrBytes = BuildQrPng(p.InfoUrl, 200);

        //string logoPath = HttpContext.Current.Server.MapPath("~/images/ceasar.png"); //company_logo
        string logoPath = HttpContext.Current.Server.MapPath("~/images/" + company_logo.Trim()); //company_logo

        //string qrTempPath = Path.GetTempFileName();

        string cidLogo = "logo-" + Guid.NewGuid().ToString("N");
        //string cidQr = "qr-" + Guid.NewGuid().ToString("N");

        string iconPath = HttpContext.Current.Server.MapPath("~/images/accept.png");
        string cidSuccess = "success-" + Guid.NewGuid().ToString("N");

        string html = BuildEmailHtml(
            p.RecipientName,
            p.BookingCode,
            p.StatusText,
            p.Company,
            p.Address,
            p.Phone,
            p.Purpose,
            p.DateStr,
            p.TimeStr,
            p.MeetPeople,
            p.Room,
            p.ParticipantCount,
            p.ParticipantList,
            "cid:" + cidLogo,
            "cid:" + cidSuccess
        //p.QrCaption
        );

        //File.WriteAllBytes(qrTempPath, qrBytes);

        var resources = new List<LinkedResource>
        {
            new LinkedResource(logoPath, "image/png")
            {
                ContentId = cidLogo,
                TransferEncoding = TransferEncoding.Base64
            },
            new LinkedResource(iconPath, "image/png")
            {
                ContentId = cidSuccess,
                TransferEncoding = TransferEncoding.Base64
            }
        };

        var tos = new List<MailAddress>
        {
            new MailAddress(p.To, p.ToName)
        };

        var ccs = new List<MailAddress>();
        var bccs = new List<MailAddress>();

        if (p.Participants != null)
        {
            foreach (var x in p.Participants)
            {
                if (p.SendMode == "to") tos.Add(new MailAddress(x.email, x.name));
                else if (p.SendMode == "cc") ccs.Add(new MailAddress(x.email, x.name));
                else bccs.Add(new MailAddress(x.email, x.name));
            }
        }

        var mailService = new MailService();
        try
        {
            mailService.Send(tos, ccs, bccs, p.Subject, html, resources);
        }
        finally
        {
            //if (File.Exists(qrTempPath))
            //    File.Delete(qrTempPath);
        }
    }

    // Get lang from cookie and change subject accordingly
    private static string GetMailSubject2(string lang, string bookingCode)
    {
        switch (lang?.ToLower())
        {
            case "zh":
                return $"預訂成功－請等待確認郵件（#{bookingCode}）";

            case "vi":
                return $"Đặt lịch thành công – Vui lòng chờ email xác nhận (#{bookingCode})";

            case "en":
            default:
                return $"Booking successful – Please wait for confirmation email (#{bookingCode})";
        }
    }


    #endregion



    #region Add mode

    /// <summary>
    /// Insert Booking và trả về Booking_ID mới (SCOPE_IDENTITY).
    /// </summary>
    private string DB_Insert_Booking_ReturnId_AsString()
    {
        string bookingCode = txtID.Text.Trim(); // Get Booking_ID from txtID

        string[] participantNames = Request.Form.GetValues("participant_name");
        string[] participantEmails = Request.Form.GetValues("participant_email");

        DB_Action d1 = new DB_Action();
        d1.Paramet_cm.Clear();

        var sqlBuilder = new System.Text.StringBuilder();

        sqlBuilder.AppendLine("SET NOCOUNT ON;");
        sqlBuilder.AppendLine("BEGIN TRY");
        sqlBuilder.AppendLine("  BEGIN TRAN;");

        // --- BƯỚC BẢO VỆ: KIỂM TRA TRÙNG LẶP BOOKING_ID ---
        // --- Check duplicate Booking_ID ---
        sqlBuilder.AppendLine(@"
        IF EXISTS (SELECT 1 FROM dk_Booking WHERE Booking_ID = @Booking_ID)
        BEGIN
            -- if ID exists, alert and return
            RAISERROR('Duplicate Booking ID Error: The ID [%s] already exists.', 16, 1, @Booking_ID);
            RETURN;
        END
        ");
        // --- Check duplicate Booking_ID ---


        // --- Câu lệnh 1: INSERT into dk_Booking ---
        sqlBuilder.AppendLine(@"
                    INSERT INTO dk_Booking (
                        Booking_ID, Booking_Subject, Booking_Room, Booking_CompanyName,
                        Booking_MeetingDate, Booking_StartTime, Booking_EndTime,
                        Booking_MeetPeople, Booking_Phone, Booking_Email,
                        Booking_Status, Booking_CreatedAt, Booking_ContactPeople,
                        Booking_VehicleType, Booking_VehicleNumber, Booking_CustomerName, Booking_CustomerID, Booking_IsTruck, Booking_Note
                    ) VALUES (
                        @Booking_ID, @Booking_Subject, @Booking_Room, @Booking_CompanyName,
                        @Booking_MeetingDate, @Booking_StartTime, @Booking_EndTime,
                        @Booking_MeetPeople, @Booking_Phone, @Booking_Email,
                        @Booking_Status, GETDATE(), @Booking_ContactPeople,
                        @Booking_VehicleType, @Booking_VehicleNumber, @Booking_CustomerName, @Booking_CustomerID, @Booking_IsTruck, @Booking_Note
                    );");

        // Parameter
        d1.Paramet_cm.Add("@Booking_ID", bookingCode);
        d1.Paramet_cm.Add("@Booking_Subject", txtPurpose.Text.Trim());
        //d1.Paramet_cm.Add("@Booking_Room", ddlRoom.SelectedItem.Text);
        d1.Paramet_cm.Add("@Booking_Room", ""); // use empty string because customer will not choose room

        d1.Paramet_cm.Add("@Booking_CompanyName", txtCompany.Text.Trim());
        d1.Paramet_cm.Add("@Booking_MeetingDate", dtDate.Text.Trim());
        d1.Paramet_cm.Add("@Booking_StartTime", tmStart.Text.Trim());
        d1.Paramet_cm.Add("@Booking_EndTime", tmEnd.Text.Trim());
        //d1.Paramet_cm.Add("@Booking_MeetPeople", txtMeetPeople.Text.Trim());
        d1.Paramet_cm.Add("@Booking_MeetPeople", account);

        d1.Paramet_cm.Add("@Booking_Phone", txtPhone.Text.Trim());
        d1.Paramet_cm.Add("@Booking_Email", txtEmail.Text.Trim());
        d1.Paramet_cm.Add("@Booking_Status", "0");
        d1.Paramet_cm.Add("@Booking_ContactPeople", txtCreateBy.Text.Trim());

        d1.Paramet_cm.Add("@Booking_VehicleType", txtVehicleType.Text.Trim());
        d1.Paramet_cm.Add("@Booking_VehicleNumber", txtVehicalNumber.Text.Trim());
        d1.Paramet_cm.Add("@Booking_CustomerName", txtCusname.Text.Trim());
        d1.Paramet_cm.Add("@Booking_CustomerID", txtCusID.Text.Trim());
        d1.Paramet_cm.Add("@Booking_IsTruck", IsTruck.Checked ? "1" : "0");
        d1.Paramet_cm.Add("@Booking_Note", txtNote.Text.Trim());



        // --- Câu lệnh 2: INSERT into dk_BookingOP || Participant ---
        if (participantNames != null && participantEmails != null && participantNames.Length == participantEmails.Length)
        {
            for (int i = 0; i < participantNames.Length; i++)
            {
                if (string.IsNullOrWhiteSpace(participantNames[i])) continue;

                string nameParam = "@Participant_Name" + i;
                string emailParam = "@Participant_Email" + i;

                sqlBuilder.AppendFormat(@"
                        INSERT INTO dk_BookingOP (
                            BookingOP_Code, BookingOP_Name, BookingOP_Email
                        ) VALUES (
                            @Booking_ID, {0}, {1}
                        );", nameParam, emailParam);

                d1.Paramet_cm.Add(nameParam, participantNames[i].Trim());
                d1.Paramet_cm.Add(emailParam, participantEmails[i].Trim());
            }
        }

        // --- End insert ---
        sqlBuilder.AppendLine("  SELECT @Booking_ID;"); // return Booking_ID
        sqlBuilder.AppendLine("  COMMIT TRAN;");
        sqlBuilder.AppendLine("END TRY");
        // catch block
        sqlBuilder.AppendLine("BEGIN CATCH");
        sqlBuilder.AppendLine("  IF @@TRANCOUNT > 0 ROLLBACK TRAN;");
        sqlBuilder.AppendLine("  THROW;");
        sqlBuilder.AppendLine("END CATCH;");


        d1.SQL_command = sqlBuilder.ToString();
        SqlDataReader r = null;
        try
        {
            r = d1.DataReaderDB_parameters(d1.SQL_command, d1.Paramet_cm);
            if (r != null && r.Read() && r[0] != DBNull.Value)
            {
                return r[0].ToString(); // Trả về kiểu string
            }
        }
        catch (Exception ex)
        {
            // Write log into Dir /Logs/
            if (WriteLog == "1")
            {
                Logger.Write(ex.Message, "Booking_detail");
            }
            tools.HtmEnd("Insert transaction exception: " + ex.Message, 2, "Booking_detail.aspx");
        }
        finally
        {
            if (r != null && !r.IsClosed) r.Close();
        }

        return null;
    }


    #endregion




    // Submit button click
    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        string lang =
                Request.Cookies["lang"]?.Value
                ?? "en";

        // Edit mode
        if (bookingCode != null && bookingCode != "")
        {
            // Get lang from cookie
            //string lang =
            //    Request.Cookies["lang"]?.Value
            //    ?? "en";

            // Get original status from ViewState
            var originalStatus = ViewState["origStatus"] == null
                ? -1 : Convert.ToInt32(ViewState["origStatus"]);

            int savedStatus;
            if (!DB_Update_StatusOnly(bookingCode, out savedStatus))
            {
                if (!Response.IsRequestBeingRedirected)
                    tools.HtmEnd("無資料變更或更新失敗", 2, "Booking_detail.aspx?id=" + bookingCode);
                return;
            }

            if (savedStatus == originalStatus)
            {
                string txtinfo1;
                switch (lang)
                {
                    case "zh":
                        txtinfo1 = "儲存成功";
                        break;
                    case "vi":
                        txtinfo1 = "Trạng thái đặt lịch giữ nguyên";
                        break;
                    default:
                        txtinfo1 = "Save successful, no status change";
                        break;
                }

                tools.HtmEnd(txtinfo1, 2, "Booking_list.aspx");
                return;
            }

            // 👉 Check STATUS CHANGED 
            if (savedStatus == 1) // Confirmed
            {
                // Get lang from cookie
                //string lang =
                //    Request.Cookies["lang"]?.Value
                //    ?? "en";

                // change status text depend lang
                string statusconfirm;
                switch (lang)
                {
                    case "zh":
                        statusconfirm = "已確認";
                        break;
                    case "vi":
                        statusconfirm = "Đã xác nhận";
                        break;
                    default:
                        statusconfirm = "Confirmed";
                        break;
                }

                ScriptManager.RegisterStartupScript(
                    this, GetType(), "previewMail",
                    //"window.addEventListener('load', function(){ setTimeout(function(){ showEmailPreviewModal('已確認 (Confirmed)'); }, 0); });",
                    "window.addEventListener('load', function(){ setTimeout(function(){ showEmailPreviewModal('" + statusconfirm + "'); }, 0); });",
                    true);
                return;
            }
            if (savedStatus == 2) // Cancelled
            {
                // Get lang from cookie
                //string lang =
                //    Request.Cookies["lang"]?.Value
                //    ?? "en";

                // change status text depend lang
                string statusbooking;
                switch (lang)
                {
                    case "zh":
                        statusbooking = "已取消";
                        break;
                    case "vi":
                        statusbooking = "Đã hủy";
                        break;
                    default:
                        statusbooking = "Canceled";
                        break;
                }

                string content;
                switch (lang)
                {
                    case "zh":
                        content = "預約取消的電子郵件通知";
                        break;
                    case "vi":
                        content = "Email thông báo hủy lịch hẹn";
                        break;
                    default:
                        content = "Email notification of appointment cancellation";
                        break;
                }

                string baseUrl = GetPublicBaseUrl();

                var req = new EmailReq
                {
                    To = txtEmail.Text,
                    ToName = txtCreateBy.Text,
                    //Subject = "Cập nhật trạng thái Đặt lịch #" + txtID.Value,
                    Subject = GetMailSubject(lang, txtID.Text),

                    RecipientName = txtCusname.Text,
                    BookingCode = txtID.Text,
                    //StatusText      = "已確認 (Confirmed)",
                    StatusText = statusbooking,

                    //Company = "CÔNG TY CỔ PHẦN THIẾT BỊ VỆ SINH CAESAR VIỆT NAM",
                    //Address = "KHU CÔNG NGHIỆP NHƠN TRẠCH 1, XÃ NHƠN TRẠCH, TỈNH ĐỒNG NAI",
                    //Phone = "0251 3569 090",
                    Company = company_name,
                    Address = company_address,
                    Phone = company_phone,

                    Purpose = txtPurpose.Text,
                    DateStr = dtDate.Text.Replace("-", "/"),
                    TimeStr = tmStart.Text + " ~ " + tmEnd.Text,
                    MeetPeople = txtMeetPeople.Text,

                    BaseUrl = baseUrl,   // 👈 DÒNG QUAN TRỌNG

                    SendMode = "bcc",
                    Lang = lang
                };


                DB_Action dsm = new DB_Action();
                string sqldsm = "INSERT INTO dk_SurenotifyLog (SurenotifyLog_Type, SurenotifyLog_Cate, SurenotifyLog_Send, SurenotifyLog_SendMail, SurenotifyLog_Receive," +
                    "SurenotifyLog_ReceiveMail, SurenotifyLog_Subject, SurenotifyLog_Content, SurenotifyLog_Update_User, SurenotifyLog_CreateDate, SurenotifyLog_Country, SurenotifyLog_TaxID)" +
                    "VALUES(@SurenotifyLog_Type, @SurenotifyLog_Cate, @SurenotifyLog_Send, @SurenotifyLog_SendMail, @SurenotifyLog_Receive," +
                    "@SurenotifyLog_ReceiveMail, @SurenotifyLog_Subject, @SurenotifyLog_Content, @SurenotifyLog_Update_User, getdate(), @SurenotifyLog_Country, @SurenotifyLog_TaxID)";
                dsm.SQL_command = sqldsm;

                dsm.Paramet_cm.Clear();
                dsm.Paramet_cm.Add("@SurenotifyLog_Type", "2");
                dsm.Paramet_cm.Add("@SurenotifyLog_Cate", "Booking");
                dsm.Paramet_cm.Add("@SurenotifyLog_Send", company_name);
                dsm.Paramet_cm.Add("@SurenotifyLog_SendMail", mail_from);
                dsm.Paramet_cm.Add("@SurenotifyLog_Receive", req.ToName);
                dsm.Paramet_cm.Add("@SurenotifyLog_ReceiveMail", req.To);
                dsm.Paramet_cm.Add("@SurenotifyLog_Subject", req.Subject);
                dsm.Paramet_cm.Add("@SurenotifyLog_Content", content);
                dsm.Paramet_cm.Add("@SurenotifyLog_Update_User", account);
                dsm.Paramet_cm.Add("@SurenotifyLog_Country", company_countrycode);
                dsm.Paramet_cm.Add("@SurenotifyLog_TaxID", company_taxid);

                dsm.DataReaderUpdateAction_Parameter(dsm.SQL_command, dsm.Paramet_cm, 1);

                SendCancelEmail(req);

                string textsuccess;
                switch (lang)
                {
                    case "zh":
                        textsuccess = "郵件已成功發送";
                        break;
                    case "vi":
                        textsuccess = "Đã gửi mail thành công";
                        break;
                    default:
                        textsuccess = "The email has been sent successfully.";
                        break;
                }

                tools.HtmEnd(textsuccess, 2, "Booking_list.aspx");

            }

            //tools.HtmEnd("已儲存為待確認 (Saved as pending)", 2, "Booking_list.aspx");
        }
        // Add mode
        else
        {
            //Response.Write("aloo");

            // Check empty fields
            if (string.IsNullOrWhiteSpace(txtPurpose.Text)) {

                string null_value;
                switch (lang)
                {
                    case "zh":
                        null_value = "请说明会议的目的。";
                        break;
                    case "vi":
                        null_value = "Vui lòng điền mục đích của cuộc họp.";
                        break;
                    default:
                        null_value = "Please fill purpose of meeting!";
                        break;
                }
                tools.HtmEnd(null_value, 1, ""); return;
            }
            if (string.IsNullOrWhiteSpace(dtDate.Text) || string.IsNullOrWhiteSpace(tmStart.Text) || string.IsNullOrWhiteSpace(tmEnd.Text))
            {
                string null_value;
                switch (lang)
                {
                    case "zh":
                        null_value = "請輸入日期與時間。";
                        break;
                    case "vi":
                        null_value = "Vui lòng chọn ngày và giờ.";
                        break;
                    default:
                        null_value = "Please select date & time!";
                        break;
                }
                tools.HtmEnd(null_value, 1, ""); return;
            }
            if (string.IsNullOrWhiteSpace(txtCompany.Text)) 
            {
                string null_value;
                switch (lang)
                {
                    case "zh":
                        null_value = "请输入公司名称。";
                        break;
                    case "vi":
                        null_value = "Vui lòng điền tên công ty.";
                        break;
                    default:
                        null_value = "Please fill your company name!";
                        break;
                }
                tools.HtmEnd(null_value, 1, ""); return;
            }
            if (string.IsNullOrWhiteSpace(txtCreateBy.Text)) 
            {
                string null_value;
                switch (lang)
                {
                    case "zh":
                        null_value = "请填写联系人。";
                        break;
                    case "vi":
                        null_value = "Vui lòng điền thông tin liên hệ.";
                        break;
                    default:
                        null_value = "Please fill contact people!";
                        break;
                }
                tools.HtmEnd(null_value, 1, ""); return;
            }
            if (string.IsNullOrWhiteSpace(txtPhone.Text)) 
            {
                string null_value;
                switch (lang)
                {
                    case "zh":
                        null_value = "请输入您的电话号码。";
                        break;
                    case "vi":
                        null_value = "Vui lòng điền số điện thoại của bạn.";
                        break;
                    default:
                        null_value = "Please fill your phone number!";
                        break;
                }
                tools.HtmEnd(null_value, 1, ""); return;
            }
            if (string.IsNullOrWhiteSpace(txtEmail.Text)) 
            {
                string null_value;
                switch (lang)
                {
                    case "zh":
                        null_value = "请输入您的电子邮箱地址。";
                        break;
                    case "vi":
                        null_value = "Vui lòng điền địa chỉ email của bạn.";
                        break;
                    default:
                        null_value = "Please fill your email!";
                        break;
                }
                tools.HtmEnd(null_value, 1, ""); return;
            }
            if (string.IsNullOrWhiteSpace(txtCusname.Text)) 
            {
                string null_value;
                switch (lang)
                {
                    case "zh":
                        null_value = "请输入客户姓名。";
                        break;
                    case "vi":
                        null_value = "Vui lòng điền tên khách hàng!";
                        break;
                    default:
                        null_value = "Please fill customer name!";
                        break;
                }
                tools.HtmEnd(null_value, 1, ""); return;
            }
            if (string.IsNullOrWhiteSpace(txtCusID.Text)) 
            {
                string null_value;
                switch (lang)
                {
                    case "zh":
                        null_value = "请输入客户ID。";
                        break;
                    case "vi":
                        null_value = "Vui lòng điền CCCD/Passport!";
                        break;
                    default:
                        null_value = "Please fill customer ID!";
                        break;
                }
                tools.HtmEnd(null_value, 1, ""); return;
            }
            if (string.IsNullOrWhiteSpace(txtVehicleType.Text)) 
            {
                string null_value;
                switch (lang)
                {
                    case "zh":
                        null_value = "请填写车辆类型。";
                        break;
                    case "vi":
                        null_value = "Vui lòng điền loại phương tiện!";
                        break;
                    default:
                        null_value = "Please fill vehicle type!";
                        break;
                }
                tools.HtmEnd(null_value, 1, ""); return;
            }
            if (string.IsNullOrWhiteSpace(txtVehicalNumber.Text)) 
            {
                string null_value;
                switch (lang)
                {
                    case "zh":
                        null_value = "请填写车辆编号。";
                        break;
                    case "vi":
                        null_value = "Vui lòng điền số xe!";
                        break;
                    default:
                        null_value = "Please fill vehicle number!";
                        break;
                }
                tools.HtmEnd(null_value, 1, ""); return;
            }


            // parse
            if (!DateTime.TryParseExact(dtDate.Text, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var date))
            {
                string null_value;
                switch (lang)
                {
                    case "zh":
                        null_value = "日期格式不正確。";
                        break;
                    case "vi":
                        null_value = "Định dạng ngày tháng sai!";
                        break;
                    default:
                        null_value = "Wrong date format!";
                        break;
                }
                tools.HtmEnd(null_value, 1, ""); return;
            }

            if (!TimeSpan.TryParseExact(tmStart.Text, "hh\\:mm", CultureInfo.InvariantCulture, out var startTs) ||
                !TimeSpan.TryParseExact(tmEnd.Text, "hh\\:mm", CultureInfo.InvariantCulture, out var endTs))
            {
                string null_value;
                switch (lang)
                {
                    case "zh":
                        null_value = "時間格式不正確。";
                        break;
                    case "vi":
                        null_value = "Định dạng thời gian không chính xác!";
                        break;
                    default:
                        null_value = "Wrong time format!";
                        break;
                }
                tools.HtmEnd(null_value, 1, ""); return;
            }

            var dtStart = date.Date.Add(startTs);
            var dtEnd = date.Date.Add(endTs);
            if (endTs <= startTs) 
            {
                string null_value;
                switch (lang)
                {
                    case "zh":
                        null_value = "結束時間需晚於開始時間。";
                        break;
                    case "vi":
                        null_value = "Thời gian kết thúc phải sau thời gian bắt đầu!";
                        break;
                    default:
                        null_value = "End time must after the start time!";
                        break;
                }
                tools.HtmEnd(null_value, 1, ""); return;
            }


            // === Work window & same-day buffer ===
            string openS = ConfigurationManager.AppSettings["WorkOpen"] ?? "08:00";
            string closeS = ConfigurationManager.AppSettings["WorkClose"] ?? "17:00";
            int bufferMin = 60;
            int.TryParse(ConfigurationManager.AppSettings["SameDayBufferMinutes"], out bufferMin);

            if (!TimeSpan.TryParseExact(openS, "hh\\:mm", CultureInfo.InvariantCulture, out var workOpen))
                workOpen = new TimeSpan(8, 0, 0);
            if (!TimeSpan.TryParseExact(closeS, "hh\\:mm", CultureInfo.InvariantCulture, out var workClose))
                workClose = new TimeSpan(17, 0, 0);

            if (startTs < workOpen || endTs > workClose)
            {
                string null_value, please;
                switch (lang)
                {
                    case "zh":
                        null_value = "可用時段為";
                        please = "請調整時間。";
                        break;
                    case "vi":
                        null_value = "Thời gian có thể đặt phòng là。";
                        please = "Vui lòng điều chỉnh thời gian。";
                        break;
                    default:
                        null_value = "Working time is。";
                        please = "Please choose time allow。";
                        break;
                }
                tools.HtmEnd($""+ null_value +" {workOpen:hh\\:mm}–{workClose:hh\\:mm}，"+please, 1, "");
                return;
            }

            // same-day buffer
            if (date.Date == DateTime.Today)
            {
                var now = DateTime.Now;
                var minStart = now.AddMinutes(bufferMin).TimeOfDay;
                // đồng thời không vượt ngoài work window
                if (minStart < workOpen) minStart = workOpen;
                if (startTs < minStart)
                {
                    string null_value, please;
                    switch (lang)
                    {
                        case "zh":
                            null_value = "開始時間需晚於目前時間";
                            please = "分鐘。";
                            break;
                        case "vi":
                            null_value = "Thời gian bắt đầu phải muộn hơn thời gian hiện tại";
                            please = "phút。";
                            break;
                        default:
                            null_value = "The start time must be later than the current time.";
                            please = "minutes。";
                            break;
                    }
                    tools.HtmEnd($"{null_value}{bufferMin}{please}", 1, "");
                    return;
                }
            }


            // hôm nay ≥ now+30'
            //if (date.Date == DateTime.Today && dtStart < DateTime.Now.AddMinutes(30))
            //{
            //    tools.HtmEnd($"開始時間需晚於目前時間30分鐘", 1, ""); return;
            //}

            // kiểm tra trùng lịch theo NGÀY (không theo phòng) – trừ “已取消”
            if (HasTimeConflictByDate(date, startTs, endTs))
            {
                string null_value;
                switch (lang)
                {
                    case "zh":
                        null_value = "時段與既有預約衝突";
                        break;
                    case "vi":
                        null_value = "Thời gian trùng với lịch hẹn đã đặt trước";
                        break;
                    default:
                        null_value = "Slot already taken";
                        break;
                }
                tools.HtmEnd(null_value, 1, "");
                return;
            }

            // insert
            string newCode = DB_Insert_Booking_ReturnId_AsString(); // call insert and get Booking_ID as string
            if (!string.IsNullOrEmpty(newCode))
            {
                //Response.Write("aloo" + newCode);
                // Send bookingID  to client -> show in modal
                string configured = ConfigurationManager.AppSettings["BasePublicUrl"];
                string absDetailUrl = new Uri(Request.Url, ResolveUrl(configured + "/Booking_info.aspx?id=" + newCode)).ToString();
                hidNewId.Value = newCode;
                //hidDetailUrl.Value = absDetailUrl; // use for qr code link

                ScriptManager.RegisterStartupScript(this, GetType(), "showSuccess", "showSuccessModal();", true);


                // HANDLE SEND EMAIL
                // ===== PARSE PARTICIPANTS FROM HIDDEN FIELD =====
                // ===== PARSE PARTICIPANTS FROM HIDDEN FIELD (USE MiniPerson) =====
                var participants = new List<MiniPerson>();

                if (!string.IsNullOrWhiteSpace(hidParticipants.Value))
                {
                    try
                    {
                        participants = new JavaScriptSerializer()
                            .Deserialize<List<MiniPerson>>(hidParticipants.Value)
                            ?? new List<MiniPerson>();
                    }
                    catch
                    {
                        participants = new List<MiniPerson>();
                    }
                }


                // ===== PREPARE DATA FOR EMAIL BODY =====
                var participantNames = participants
                    .Where(x => !string.IsNullOrWhiteSpace(x.name))
                    .Select(x => x.name.Trim())
                    .ToList();

                int participantCount = participantNames.Count;
                string participantList = participantCount > 0
                    ? string.Join("、", participantNames)
                    : "";


                // Get lang from cookie
                //string lang =
                //    Request.Cookies["lang"]?.Value
                //    ?? "en";

                // change status text depend lang
                string statusbooking;
                switch (lang)
                {
                    case "zh":
                        statusbooking = "等待確認";
                        break;
                    case "vi":
                        statusbooking = "Chờ xác nhận";
                        break;
                    default:
                        statusbooking = "Wait for confirmation";
                        break;
                }

                string content;
                switch (lang)
                {
                    case "zh":
                        content = "郵件通知確認預訂成功。";
                        break;
                    case "vi":
                        content = "Email thông báo đặt lịch thành công";
                        break;
                    default:
                        content = "Email notification confirming successful booking.";
                        break;
                }

                var req = new EmailReq
                {
                    To = txtEmail.Text,
                    ToName = txtCreateBy.Text,
                    //Subject = "Cập nhật trạng thái Đặt lịch #" + txtID.Value,
                    Subject = GetMailSubject2(lang, txtID.Text),

                    RecipientName = txtCusname.Text,
                    BookingCode = txtID.Text,
                    //StatusText      = "已確認 (Confirmed)",
                    StatusText = statusbooking,

                    //Company = "CÔNG TY CỔ PHẦN THIẾT BỊ VỆ SINH CAESAR VIỆT NAM",
                    //Address = "KHU CÔNG NGHIỆP NHƠN TRẠCH 1, XÃ NHƠN TRẠCH, TỈNH ĐỒNG NAI",
                    //Phone = "0251 3569 090",
                    Company = company_name,
                    Address = company_address,
                    Phone = company_phone,

                    Purpose = txtPurpose.Text,
                    DateStr = dtDate.Text.Replace("-", "/"),
                    TimeStr = tmStart.Text + " ~ " + tmEnd.Text,
                    MeetPeople = txtMeetPeople.Text,

                    ParticipantCount = participantCount,
                    ParticipantList = participantList,

                    Participants = participants
                        .Where(x => !string.IsNullOrWhiteSpace(x.email))
                        .ToList(),



                    SendMode = "bcc",
                    Lang = lang
                };


                DB_Action dsm = new DB_Action();
                string sqldsm = "INSERT INTO dk_SurenotifyLog (SurenotifyLog_Type, SurenotifyLog_Cate, SurenotifyLog_Send, SurenotifyLog_SendMail, SurenotifyLog_Receive," +
                    "SurenotifyLog_ReceiveMail, SurenotifyLog_Subject, SurenotifyLog_Content, SurenotifyLog_Update_User, SurenotifyLog_CreateDate, SurenotifyLog_Country, SurenotifyLog_TaxID)" +
                    "VALUES(@SurenotifyLog_Type, @SurenotifyLog_Cate, @SurenotifyLog_Send, @SurenotifyLog_SendMail, @SurenotifyLog_Receive," +
                    "@SurenotifyLog_ReceiveMail, @SurenotifyLog_Subject, @SurenotifyLog_Content, @SurenotifyLog_Update_User, getdate(), @SurenotifyLog_Country, @SurenotifyLog_TaxID)";
                dsm.SQL_command = sqldsm;

                dsm.Paramet_cm.Clear();
                dsm.Paramet_cm.Add("@SurenotifyLog_Type", "2");
                dsm.Paramet_cm.Add("@SurenotifyLog_Cate", "Booking");
                dsm.Paramet_cm.Add("@SurenotifyLog_Send", company_name);
                dsm.Paramet_cm.Add("@SurenotifyLog_SendMail", mail_from);
                dsm.Paramet_cm.Add("@SurenotifyLog_Receive", req.ToName);
                dsm.Paramet_cm.Add("@SurenotifyLog_ReceiveMail", req.To);
                dsm.Paramet_cm.Add("@SurenotifyLog_Subject", req.Subject);
                dsm.Paramet_cm.Add("@SurenotifyLog_Content", content);
                dsm.Paramet_cm.Add("@SurenotifyLog_Update_User", account);
                dsm.Paramet_cm.Add("@SurenotifyLog_Country", company_countrycode);
                dsm.Paramet_cm.Add("@SurenotifyLog_TaxID", company_taxid);

                dsm.DataReaderUpdateAction_Parameter(dsm.SQL_command, dsm.Paramet_cm, 1);

                SendConfirmEmailCore(req);

                //try
                //{
                //    DB_Action dsm = new DB_Action();
                //    string sqldsm = "INSERT INTO dk_SurenotifyLog (SurenotifyLog_Type, SurenotifyLog_Cate, SurenotifyLog_Send, SurenotifyLog_SendMail, SurenotifyLog_Receive," +
                //        "SurenotifyLog_ReceiveMail, SurenotifyLog_Subject, SurenotifyLog_Content, SurenotifyLog_Update_User, SurenotifyLog_CreateDate, SurenotifyLog_Country, SurenotifyLog_TaxID)" +
                //        "VALUES(@SurenotifyLog_Type, @SurenotifyLog_Cate, @SurenotifyLog_Send, @SurenotifyLog_SendMail, @SurenotifyLog_Receive," +
                //        "@SurenotifyLog_ReceiveMail, @SurenotifyLog_Subject, @SurenotifyLog_Content, @SurenotifyLog_Update_User, @SurenotifyLog_CreateDate, @SurenotifyLog_Country, @SurenotifyLog_TaxID)";
                //    dsm.SQL_command = sqldsm;

                //    dsm.Paramet_cm.Clear();
                //    dsm.Paramet_cm.Add("@SurenotifyLog_Type", "2");
                //    dsm.Paramet_cm.Add("@SurenotifyLog_Cate", "Booking");
                //    dsm.Paramet_cm.Add("@SurenotifyLog_Send", company_name);
                //    dsm.Paramet_cm.Add("@SurenotifyLog_SendMail", mail_from);
                //    dsm.Paramet_cm.Add("@SurenotifyLog_Receive", req.ToName);
                //    dsm.Paramet_cm.Add("@SurenotifyLog_ReceiveMail", req.To);
                //    dsm.Paramet_cm.Add("@SurenotifyLog_Subject", req.Subject);
                //    dsm.Paramet_cm.Add("@SurenotifyLog_Content", content);
                //    dsm.Paramet_cm.Add("@SurenotifyLog_Update_User", af_Account);
                //    dsm.Paramet_cm.Add("@SurenotifyLog_CreateDate", "getdate()");
                //    dsm.Paramet_cm.Add("@SurenotifyLog_Country", company_countrycode);
                //    dsm.Paramet_cm.Add("@SurenotifyLog_TaxID", company_taxid);

                //    dsm.DataReaderUpdateAction_Parameter(dsm.SQL_command, dsm.Paramet_cm, 1);
                //}
                //catch
                //{
                    
                //}
                


            }
        }

        
    }



    [WebMethod]
    public static string SaveLogSendMail(string toname, string to, string subject, string content)
    {
        DB_Action dsm = new DB_Action();
        string sqldsm = "INSERT INTO dk_SurenotifyLog (SurenotifyLog_Type, SurenotifyLog_Cate, SurenotifyLog_Send, SurenotifyLog_SendMail, SurenotifyLog_Receive," +
            "SurenotifyLog_ReceiveMail, SurenotifyLog_Subject, SurenotifyLog_Content, SurenotifyLog_Update_User, SurenotifyLog_CreateDate, SurenotifyLog_Country, SurenotifyLog_TaxID)" +
            "VALUES(@SurenotifyLog_Type, @SurenotifyLog_Cate, @SurenotifyLog_Send, @SurenotifyLog_SendMail, @SurenotifyLog_Receive," +
            "@SurenotifyLog_ReceiveMail, @SurenotifyLog_Subject, @SurenotifyLog_Content, @SurenotifyLog_Update_User, getdate(), @SurenotifyLog_Country, @SurenotifyLog_TaxID)";
        dsm.SQL_command = sqldsm;

        dsm.Paramet_cm.Clear();
        dsm.Paramet_cm.Add("@SurenotifyLog_Type", "2");
        dsm.Paramet_cm.Add("@SurenotifyLog_Cate", "Booking");
        dsm.Paramet_cm.Add("@SurenotifyLog_Send", company_name);
        dsm.Paramet_cm.Add("@SurenotifyLog_SendMail", mail_from);
        dsm.Paramet_cm.Add("@SurenotifyLog_Receive", toname);
        dsm.Paramet_cm.Add("@SurenotifyLog_ReceiveMail", to);
        dsm.Paramet_cm.Add("@SurenotifyLog_Subject", subject);
        dsm.Paramet_cm.Add("@SurenotifyLog_Content", content);
        dsm.Paramet_cm.Add("@SurenotifyLog_Update_User", af_Account);
        dsm.Paramet_cm.Add("@SurenotifyLog_Country", company_countrycode);
        dsm.Paramet_cm.Add("@SurenotifyLog_TaxID", company_taxid);

        string re = dsm.DataReaderUpdateAction_Parameter(dsm.SQL_command, dsm.Paramet_cm, 1);
        return re;
    }


}


