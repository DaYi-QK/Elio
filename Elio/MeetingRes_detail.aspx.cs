using DocumentFormat.OpenXml.Drawing;
using DocumentFormat.OpenXml.Office.Word;
using Org.BouncyCastle.Asn1.Ocsp;
using Org.BouncyCastle.Asn1.X509;
using QRCoder;
using System;
using System.Activities.Expressions;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.EnterpriseServices.CompensatingResourceManager;
using System.Globalization;
using System.IdentityModel.Protocols.WSTrust;
using System.IO;
using System.Linq;
using System.Net.Mail;
using System.Net.Mime;
using System.Text.RegularExpressions;
using System.Threading;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.Script.Services;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class MeetingRes_detail : System.Web.UI.Page
{
    private int id;
    tool tool = new tool();
    static string af_Account = "";
    string mode = "";

    private readonly string WriteLog = ConfigurationManager.AppSettings["WriteLog"] ?? "0";

    private static string company_name = ConfigurationManager.AppSettings["Company:Name"] ?? "";
    private static string company_phone = ConfigurationManager.AppSettings["Company:Phone"] ?? "";
    private static string company_address = ConfigurationManager.AppSettings["Company:Address"] ?? "";
    private static string company_linkAddress = ConfigurationManager.AppSettings["Company:LinkAddress"] ?? "";
    private static string company_logo = ConfigurationManager.AppSettings["Company:Logo"] ?? "";

    protected void Page_Load(object sender, EventArgs e)
    {
        string favicon = ConfigurationManager.AppSettings["Company:Logo"];
        favicon_link.Attributes["href"] = "images/" + favicon + "?v=" + favicon;

        GetAccountFromCookie();

        //if (!int.TryParse(Request.QueryString["id"], out id) || id <= 0)
        //{
        //    tool.HtmEnd("無效的ID - Invalid ID", 2, "MeetingRes_list.aspx");
        //    return;
        //}

        //id = Convert.ToInt32(Request.QueryString["id"]);
        int.TryParse(Request.QueryString["id"], out id);
        mode = Request.QueryString["mode"];

        string account = CheckAccount(id.ToString());

        if (!IsPostBack)
        {
            // Get language to alert 
            string lang = Request.Cookies["lang"]?.Value ?? "en";

            // Edit mode
            if (id > 0)
            {
                if (mode == "review") // if mode is review only allow view, no edit
                {
                    hidReviewmode.Value = "review";

                    block_choosebooking.Visible = false;
                    btnPickIn.Visible = false;
                    checklong.Visible = false;
                    txtOther.Attributes["onfocus"] = "this.blur();";
                    txtTopic.Attributes["onfocus"] = "this.blur();";
                    ddlRoom.Enabled = false;
                    dtDate.Attributes["ReadOnly"] = "true";
                    tmStart.Attributes["ReadOnly"] = "true";
                    tmEnd.Attributes["ReadOnly"] = "true";
                    roomPolicyHint.Visible = false;

                    btnReviewSelected.Attributes["disabled"] = "disabled";
                    btnDeleteSelected.Visible = false;

                    // Clock control modal detail single date of long-term
                    detailDateInput.Enabled = false;
                    detailStartTime.Enabled = false;
                    detailEndTime.Enabled = false;
                    ddRoomDe.Enabled = false;
                    iconuser.Visible = false;
                    detailExternalUsers.Enabled = false;
                    btnSaveDetail.Visible = false;

                    BindRooms();

                    // Load dữ liệu booking
                    LoadBooking(id);

                    // Prefetch các booking (trừ chính mình) để client chặn trùng
                    EmitPendingBookingsJson(60, id);

                    // Ràng buộc input
                    dtDate.Attributes["min"] = DateTime.Today.ToString("yyyy-MM-dd");
                    tmStart.Attributes["step"] = "60";
                    tmEnd.Attributes["step"] = "60";
                }
                if (mode == "edit") // If mode is edit only Edit
                {
                    if(account == af_Account) // Just allow modify when user is creator of this reservation
                    {
                        hidMeetingID.Value = id.ToString();

                        block_checkbox.Visible = false;

                        btnReviewSelected.Visible = false;

                        BindRooms();

                        // Load dữ liệu booking
                        LoadBooking(id);

                        // Prefetch các booking (trừ chính mình) để client chặn trùng
                        EmitPendingBookingsJson(60, id);

                        // Ràng buộc input
                        dtDate.Attributes["min"] = DateTime.Today.ToString("yyyy-MM-dd");
                        tmStart.Attributes["step"] = "60";
                        tmEnd.Attributes["step"] = "60";
                    }
                    else
                    {
                        string alert_fail;
                        switch (lang)
                        {
                            case "zh":
                                alert_fail = "僅限預訂者本人可進行更改。!";
                                break;
                            case "vi":
                                alert_fail = "Chỉ người đặt phòng này mới được chỉnh sửa!";
                                break;
                            default:
                                alert_fail = "Only the person who made this reservation may edit it.!";
                                break;
                        }
                        tool.HtmEnd(alert_fail, 2, "MeetingRes_list.aspx");
                        return;
                    }
                }
                if( mode == "view")
                {
                    hidReviewmode.Value = "view";

                    block_checkbox.Visible = false;
                    block_choosebooking.Visible = false;
                    btnPickIn.Visible = false;
                    checklong.Visible = false;
                    txtOther.Attributes["onfocus"] = "this.blur();";
                    txtTopic.Attributes["onfocus"] = "this.blur();";
                    ddlRoom.Enabled = false;
                    dtDate.Attributes["ReadOnly"] = "true";
                    tmStart.Attributes["ReadOnly"] = "true";
                    tmEnd.Attributes["ReadOnly"] = "true";
                    roomPolicyHint.Visible = false;

                    btnReviewSelected.Visible = false;
                    btnDeleteSelected.Visible = false;

                    // Clock control modal detail single date of long-term
                    detailDateInput.Enabled = false;
                    detailStartTime.Enabled = false;
                    detailEndTime.Enabled = false;
                    ddRoomDe.Enabled = false;
                    iconuser.Visible = false;
                    detailExternalUsers.Enabled = false;
                    btnSaveDetail.Visible = false;
                    blockHint.Visible = false;

                    BindRooms();

                    // Load dữ liệu booking
                    LoadBooking(id);

                }
            }
            // Add mode
            else
            {
                block_checkbox.Visible = false;
                block_choosebooking.Visible = true;
                //info_customer.Visible = false;
                info_customer.Style["display"] = "none";
                //lbIslongterm.Visible = false;
                lbllongterm.Visible = false;


                BindRooms();
                EmitPendingBookingsJson2(60);                // đưa __pendingBookings ra client

                // ràng buộc input date/time
                dtDate.Attributes["min"] = DateTime.Today.ToString("yyyy-MM-dd");
                tmStart.Attributes["step"] = "60";
                tmEnd.Attributes["step"] = "60";

                startDate.Attributes["readonly"] = "readonly";
            }
        }
    }



    #region Global function

    private void GetAccountFromCookie()
    {
        Set_Cookies setCookies = new Set_Cookies();
        string accountFromCookie = setCookies.GetFromCookie("LoginUser", "Account");
        if (!string.IsNullOrEmpty(accountFromCookie)) af_Account = accountFromCookie;
        else Response.Redirect("login.aspx");
    }



    // Check quyền của account trước khi đi đến trang review page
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
                P.Permissions_Review
            FROM 
                dk_Permissions AS P
            INNER JOIN 
                dk_Menu AS M ON P.Permissions_MenuId = M.Menu_id
            WHERE 
                P.Permissions_Title = @Account 
                AND M.Menu_Path = @PageName";

        db.Paramet_cm.Clear();
        db.Paramet_cm.Add("@Account", account);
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
                bool hasPermission = Convert.ToBoolean(reader["Permissions_Review"]);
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


    private string SafeStr(SqlDataReader dr, string field)
    {
        int idx = dr.GetOrdinal(field);
        return dr.IsDBNull(idx) ? "" : dr[field].ToString();
    }
    private string TimeToText(SqlDataReader dr, string field)
    {
        string raw = SafeStr(dr, field);
        if (string.IsNullOrWhiteSpace(raw)) return "";
        TimeSpan ts;
        if (TimeSpan.TryParse(raw, out ts))
            return ts.Seconds != 0 ? ts.ToString(@"hh\:mm\:ss") : ts.ToString(@"hh\:mm");
        return raw;
    }


    // Get lang from cookie and change subject accordingly
    private static string GetMailSubject(string lang, string bookingCode)
    {
        switch (lang?.ToLower())
        {
            case "zh":
                return $"預約狀態更新 #{bookingCode}";

            case "vi":
                return $"Cập nhật trạng thái Đặt lịch #{bookingCode}";

            case "en":
            default:
                return $"Booking status updated #{bookingCode}";
        }
    }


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
        string appPath = ConfigurationManager.AppSettings["appendStr"];
        //string appPath = req.ApplicationPath?.TrimEnd('/');
        if (string.IsNullOrEmpty(appPath) || appPath == "/")
            appPath = string.Empty;

        // ===== 5. Final public base url =====
        return $"{scheme}://{authority}/{appPath.TrimEnd('/')}";
    }


    #endregion


    #region Load data

    /// <summary>Đổ dropdown phòng từ dk_SetRoom. Value = SetRoom_ID, Text = SetRoom_Name; data-* gồm days/open/close/key(name)</summary>
    private void BindRooms()
    {
        ddlRoom.Items.Clear();
        ddlRoom.Items.Add(new ListItem("請選擇", ""));

        DB_Action db = new DB_Action();
        db.SQL_command = @"
            SELECT SetRoom_ID, SetRoom_Name, SetRoom_Days, --SetRoom_StartTime, SetRoom_EndTime
                CONVERT(varchar(5), SetRoom_StartTime, 108) AS StartHHmm,
                CONVERT(varchar(5), SetRoom_EndTime,   108) AS EndHHmm
            FROM dk_SetRoom
            WHERE SetRoom_Enable = 1
            ORDER BY SetRoom_Name";
        db.Paramet_cm.Clear();

        SqlDataReader r = null;
        try
        {
            r = db.DataReaderDB_parameters(db.SQL_command, db.Paramet_cm);
            while (r.Read())
            {
                int id = Convert.ToInt32(r["SetRoom_ID"]);
                string name = Convert.ToString(r["SetRoom_Name"]);
                string days = Convert.ToString(r["SetRoom_Days"]); // "1,2,4"
                //string open = TimeSpan.Parse(r["SetRoom_StartTime"].ToString()).ToString(@"hh\:mm");
                //string close = TimeSpan.Parse(r["SetRoom_EndTime"].ToString()).ToString(@"hh\:mm");
                string open = r["StartHHmm"].ToString();
                string close = r["EndHHmm"].ToString();

                var item = new ListItem(name, id.ToString());
                item.Attributes["data-key"] = name;    // dùng tên phòng làm key cho JSON UI
                item.Attributes["data-days"] = days;
                item.Attributes["data-open"] = open;
                item.Attributes["data-close"] = close;
                ddlRoom.Items.Add(item);
                ddRoomDe.Items.Add(item); // fill room dropdown in single long-term modal detail
            }
        }
        finally { if (r != null && !r.IsClosed) r.Close(); }
    }

    /// <summary>Load 1 booking theo ID, bind vào controls; chọn phòng theo Text (tên phòng) cho khớp data hiện có</summary>
    private void LoadBooking(int id)
    {

        string lang = Request.Cookies["lang"]?.Value ?? "en";

        // variable to get Booking_ID
        var bookingID = "";

        var d1 = new DB_Action();
        d1.Paramet_cm.Clear();
        d1.Paramet_cm.Add("@ID", id.ToString());

        d1.SQL_command = @"
            SELECT
                M.MRBooking_BookingID,
                M.MRBooking_Subject,
                M.MRBooking_Room,
                -- 🔑 ưu tiên lấy từ dk_Booking
                ISNULL(B.Booking_CompanyName, M.MRBooking_CompanyName)     AS CompanyName,
                ISNULL(B.Booking_ContactPeople, M.MRBooking_ContactPerson) AS ContactPerson,
                ISNULL(B.Booking_Phone, M.MRBooking_ContactPhone)   AS ContactPhone,

                --M.MRBooking_MeetingDate,
                -- ✅ Nếu là datetime, chỉ lấy phần DATE
                CONVERT(date, M.MRBooking_MeetingDate) AS MRBooking_MeetingDate,
                --M.MRBooking_StartTime,
                --M.MRBooking_EndTime,
                CONVERT(varchar(5), M.MRBooking_StartTime, 108) AS StartHHmm,
                CONVERT(varchar(5), M.MRBooking_EndTime,   108) AS EndHHmm,

                M.MRBooking_Applicant,
                M.MRBooking_UserJoin,
                M.MRBooking_OtherUser,
                M.MRBooking_Status,
                M.MRBooking_GroupId,

                B.Booking_CompanyName,
                B.Booking_CustomerName,
                B.Booking_CustomerID,
                B.Booking_ContactPeople,
                B.Booking_Phone,
                B.Booking_Email,

                B.Booking_VehicleType,
                B.Booking_VehicleNumber,
                B.Booking_IsTruck,
                B.Booking_Note


            FROM dk_MRBooking M
            LEFT JOIN dk_Booking B
                   ON B.Booking_ID = M.MRBooking_BookingID
            WHERE M.MRBooking_ID = @ID
            ";


        SqlDataReader dr = null;
        try
        {
            dr = d1.DataReaderDB_parameters(d1.SQL_command, d1.Paramet_cm);
            if (dr != null && dr.Read())
            {
                bookingID = dr["MRBooking_BookingID"].ToString();

                string groupId = "";

                if (!dr.IsDBNull(dr.GetOrdinal("MRBooking_GroupId")))
                {
                    groupId = dr["MRBooking_GroupId"].ToString();
                }

                hdBookingGroupId.Value = groupId;

                // ===== Decide show info of customer or not depend on exist MRBooking_BookingID =====
                bool hasCustomerBooking = !dr.IsDBNull(dr.GetOrdinal("MRBooking_BookingID"));

                info_customer.Style["display"] = hasCustomerBooking ? "block" : "none";
                if(hasCustomerBooking)
                {
                    hidBookingID.Value = bookingID;
                    ddlRoom.Enabled = false;

                    string cusinfo;
                    switch (lang)
                    {
                        case "zh":
                            cusinfo = "客戶資訊";
                            break;
                        case "vi":
                            cusinfo = "Thông tin khách hàng";
                            break;
                        default:
                            cusinfo = "Customer information";
                            break;
                    }

                    // inner text "information customer" in edit and review mode
                    block_choosebooking.InnerText = cusinfo;
                }


                // ===== Decide show long-term if this reservation is a long-term appointment =====

                bool isLongTerm = !string.IsNullOrEmpty(SafeStr(dr, "MRBooking_GroupId"));
                
                if(isLongTerm)
                {
                    lbllongterm.Visible = isLongTerm;
                    checklong.Visible = !isLongTerm;
                    dtDate.Enabled = false;
                    ddlRoom.Enabled = false;
                    tmStart.Enabled = false;
                    tmEnd.Enabled = false;
                }
                else
                {
                    lbllongterm.Visible = false;
                    checklong.Visible = false;
                }


                txtTopic.Text = SafeStr(dr, "MRBooking_Subject");

                string roomName = SafeStr(dr, "MRBooking_Room");
                var it = ddlRoom.Items.FindByText(roomName);
                if (it != null)
                {
                    ddlRoom.ClearSelection();
                    it.Selected = true;
                }
                else if (!string.IsNullOrEmpty(roomName))
                {
                    // fallback nếu phòng đã bị xóa trong cấu hình
                    ddlRoom.Items.Add(new ListItem(roomName, roomName));
                    ddlRoom.SelectedValue = roomName;
                }

                DateTime d;
                if (!dr.IsDBNull(dr.GetOrdinal("MRBooking_MeetingDate")) &&
                    DateTime.TryParse(dr["MRBooking_MeetingDate"].ToString(), out d))
                {
                    dtDate.Text = d.ToString("yyyy-MM-dd");
                }

                txtID.Value = SafeStr(dr, "MRBooking_BookingID");

                //tmStart.Text = TimeToText(dr, "MRBooking_StartTime"); 
                //tmEnd.Text = TimeToText(dr, "MRBooking_EndTime");
                tmStart.Text = dr["StartHHmm"].ToString(); 
                tmEnd.Text = dr["EndHHmm"].ToString();

                txtUserJoin.Text = SafeStr(dr, "MRBooking_UserJoin");
                txtOther.Text = SafeStr(dr, "MRBooking_OtherUser");


                txtCompany.Text = SafeStr(dr, "CompanyName");
                txtContact.Text = SafeStr(dr, "ContactPerson");
                txtPhone.Text = SafeStr(dr, "ContactPhone");

                txtCusname.Text = SafeStr(dr, "Booking_CustomerName");
                txtCusID.Text = SafeStr(dr, "Booking_CustomerID");
                txtVehicleType.Text = SafeStr(dr, "Booking_VehicleType");
                txtVehicalNumber.Text = SafeStr(dr, "Booking_VehicleNumber");
                txtEmail.Text = SafeStr(dr, "Booking_Email");
                txtNote.Text = SafeStr(dr, "Booking_Note");

                string status = SafeStr(dr, "MRBooking_Status");
                ViewState["origStatus"] = status;
                chkCancel.Checked = (status == "2");
                chkDone.Checked = (status == "1");
            }
        }
        finally { if (dr != null && !dr.IsClosed) dr.Close(); }



        // --- 2. Query to load participant ---
        DB_Action d2 = new DB_Action();
        d2.SQL_command = "SELECT BookingOP_Name, BookingOP_Email FROM dk_BookingOP WHERE BookingOP_Code = @BookingOP_Code ORDER BY BookingOP_ID";
        d2.Paramet_cm.Add("@BookingOP_Code", bookingID);

        SqlDataReader r2 = null;
        try
        {
            r2 = d2.DataReaderDB_parameters(d2.SQL_command, d2.Paramet_cm);
            var participantsHtml = new System.Text.StringBuilder();
            var participantsList = new List<object>(); // variable to hold participant list for JSON serialization, each item has { name, email }

            while (r2.Read())
            {
                string name = r2["BookingOP_Name"].ToString();
                string email = r2["BookingOP_Email"].ToString();

                participantsList.Add(new { name, email }); // add participant to list for JSON output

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

            // 👈 Assign JSON to hidden field
            hidParticipants.Value = new JavaScriptSerializer().Serialize(participantsList);
        }
        finally
        {
            if (r2 != null && !r2.IsClosed) r2.Close();
        }

    }

    // ===== api for list long-term =====
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
    public static object GetLongTermReport(string groupId)
    {

        if (string.IsNullOrEmpty(groupId))
            return null;

        DB_Action db = new DB_Action();
        //AND MRBooking_Status IN(0, 1)
        db.SQL_command = @"
        SELECT
            MRBooking_Room,
            --MRBooking_MeetingDate,
            --MRBooking_StartTime,
            --MRBooking_EndTime
            -- ✅ Chỉ lấy DATE (bỏ time)
            CONVERT(date, MRBooking_MeetingDate) AS MRBooking_MeetingDate,
            
            -- ✅ Format time HH:mm
            CONVERT(varchar(5), MRBooking_StartTime, 108) AS StartHHmm,
            CONVERT(varchar(5), MRBooking_EndTime, 108) AS EndHHmm
        FROM dk_MRBooking
        WHERE MRBooking_GroupId = @GroupId
          AND MRBooking_Status IN (0,1)
        ORDER BY MRBooking_MeetingDate
    ";

        db.Paramet_cm.Clear();
        db.Paramet_cm.Add("@GroupId", groupId);

        var list = new List<DateTime>();
        string room = "";
        string time = "";
        DateTime minDate = DateTime.MaxValue;
        DateTime maxDate = DateTime.MinValue;

        using (SqlDataReader dr = db.DataReaderDB_parameters(db.SQL_command, db.Paramet_cm))
        {
            while (dr.Read())
            {
                DateTime d = Convert.ToDateTime(dr["MRBooking_MeetingDate"]);
                list.Add(d);

                if (string.IsNullOrEmpty(room))
                    room = dr["MRBooking_Room"].ToString();

                if (string.IsNullOrEmpty(time))
                {
                    //time = $"{dr["MRBooking_StartTime"]:hh\\:mm} – {dr["MRBooking_EndTime"]:hh\\:mm}";
                    time = $"{dr["StartHHmm"]} – {dr["EndHHmm"]}";  // ✅ Đã format sẵn
                }

                if (d < minDate) minDate = d;
                if (d > maxDate) maxDate = d;
            }
        }

        // ===== Group theo tháng =====
        var months = list
            .GroupBy(d => d.ToString("MM/yyyy"))
            .OrderBy(g => DateTime.ParseExact("01/" + g.Key, "dd/MM/yyyy", null))
            .Select(g => new
            {
                month = g.Key,
                count = g.Count(),
                days = g.Select(x => x.Day.ToString("00")).ToArray()
            })
            .ToList();


        string dayKey = minDate.DayOfWeek.ToString().ToLower();

        return new
        {
            room = room,
            time = time,
            range = new
            {
                dayKey = dayKey,   // 👈 dùng cho i18n
                from = minDate.ToString("dd/MM/yyyy"),
                to = maxDate.ToString("dd/MM/yyyy")
            },
            months = months
        };
    }


    // new ui 
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
    public static object GetMeetingDateList(string groupId)
    {
        if (string.IsNullOrEmpty(groupId))
            return null;

        DB_Action db = new DB_Action();

        // Giữ nguyên câu truy vấn như bạn yêu cầu
        db.SQL_command = @"
    SELECT
        MRBooking_ID,
        MRBooking_Room,
        -- ✅ Chỉ lấy DATE (bỏ time)
        CONVERT(date, MRBooking_MeetingDate) AS MRBooking_MeetingDate,
        
        -- ✅ Format time HH:mm
        CONVERT(varchar(5), MRBooking_StartTime, 108) AS StartHHmm,
        CONVERT(varchar(5), MRBooking_EndTime, 108) AS EndHHmm,
        MRBooking_Status
    FROM dk_MRBooking
    WHERE MRBooking_GroupId = @GroupId
    ORDER BY MRBooking_MeetingDate
    ";

        db.Paramet_cm.Clear();
        db.Paramet_cm.Add("@GroupId", groupId);

        // List chứa dữ liệu từng dòng cho table
        var dateList = new List<object>();
        int totalDays = 0;

        using (SqlDataReader dr = db.DataReaderDB_parameters(db.SQL_command, db.Paramet_cm))
        {
            while (dr.Read())
            {
                string id = dr["MRBooking_ID"].ToString();
                string status = dr["MRBooking_Status"].ToString();


                DateTime meetingDate = Convert.ToDateTime(dr["MRBooking_MeetingDate"]);
                string room = dr["MRBooking_Room"].ToString();

                // Format time giống UI: 08:30-09:30
                string time = $"{dr["StartHHmm"]}-{dr["EndHHmm"]}";

                // Add thẳng vào list
                dateList.Add(new
                {
                    id = id,
                    // Format ngày giống trong hình: 2026/02/20
                    date = meetingDate.ToString("yyyy/MM/dd"),
                    time = time,
                    room = room,
                    status = status
                });

                totalDays++;
            }
        }

        // Trả về JSON bao gồm tổng số ngày và danh sách chi tiết
        return new
        {
            totalDays = totalDays,
            items = dateList
        };
    }



    // Load data for single date |-> Edit mode 
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
    public static object GetMeetingDetail(string meetingId)
    {
        // Kiểm tra nếu không có ID thì dừng
        if (string.IsNullOrEmpty(meetingId))
            return null;

        DB_Action db = new DB_Action();

        // Câu truy vấn lấy dữ liệu chi tiết theo MRBooking_ID
        db.SQL_command = @"
        SELECT
            -- 1. Ngày họp (Format yyyy/MM/dd giống UI)
            CONVERT(varchar(10), MRBooking_MeetingDate, 23) AS MeetingDate,
            
            -- 2. Giờ bắt đầu & kết thúc (Format HH:mm)
            CONVERT(varchar(5), MRBooking_StartTime, 108) AS StartTime,
            CONVERT(varchar(5), MRBooking_EndTime, 108) AS EndTime,
            
            -- 3. Phòng họp
            MRBooking_Room,
            
            -- 4. Người nội bộ và Người bên ngoài
            -- ⚠️ LƯU Ý: Bạn hãy thay đổi tên cột MRBooking_Host và MRBooking_ExtGuest cho đúng với DB của bạn nhé!
            ISNULL(MRBooking_UserJoin, '') AS InternalUsers,   
            ISNULL(MRBooking_OtherUser, '') AS ExternalUsers
        FROM dk_MRBooking
        WHERE MRBooking_ID = @BookingId
    ";

        db.Paramet_cm.Clear();
        db.Paramet_cm.Add("@BookingId", meetingId);

        object detailData = null;

        using (SqlDataReader dr = db.DataReaderDB_parameters(db.SQL_command, db.Paramet_cm))
        {
            if (dr.Read()) // Vì lấy theo ID nên chỉ có tối đa 1 dòng, dùng if thay vì while
            {
                detailData = new
                {
                    date = dr["MeetingDate"].ToString(),
                    startTime = dr["StartTime"].ToString(),
                    endTime = dr["EndTime"].ToString(),
                    room = dr["MRBooking_Room"].ToString(),
                    internalUsers = dr["InternalUsers"].ToString(),
                    externalUsers = dr["ExternalUsers"].ToString()
                };
            }
        }

        // Trả về object JSON chứa data
        return detailData;
    }

    #endregion



    #region Heplers to check policy & conflict room & time
    // ===== Helpers for policy & conflict =====

    private static int WeekNumMon1(DateTime d) => ((int)d.DayOfWeek + 6) % 7 + 1;

    private class RoomPolicy
    {
        public HashSet<int> Days { get; set; } = new HashSet<int>(); // 1..7
        public TimeSpan Open { get; set; }
        public TimeSpan Close { get; set; }
    }

    /// <summary>Đọc policy phòng theo SetRoom_ID</summary>
    private RoomPolicy LoadRoomPolicyById(int id)
    {
        DB_Action db = new DB_Action();
        db.SQL_command = @"
            SELECT SetRoom_Days, --SetRoom_StartTime, SetRoom_EndTime
                CONVERT(varchar(5), SetRoom_StartTime, 108) AS StartHHmm,
                CONVERT(varchar(5), SetRoom_EndTime,   108) AS EndHHmm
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

    /// <summary>UI prefetch các booking (IN: 待確認,已確認), loại chính mình bằng excludeId</summary>
    private void EmitPendingBookingsJson(int daysForward = 60, int excludeId = 0)
    {
        var data = new Dictionary<string, Dictionary<string, List<int[]>>>();

        DB_Action db = new DB_Action();
        db.SQL_command = @"
        SELECT 
            LTRIM(RTRIM(MRBooking_Room)) AS RoomKey,
            CONVERT(date, MRBooking_MeetingDate) AS MeetingDate,
            --MRBooking_StartTime AS StartTime,
            --MRBooking_EndTime   AS EndTime
            -- ✅ Nếu StartTime/EndTime là datetime, vẫn dùng CONVERT time
            CONVERT(time, MRBooking_StartTime) AS StartTime,
            CONVERT(time, MRBooking_EndTime) AS EndTime
        FROM dk_MRBooking
        WHERE MRBooking_Status IN (0,1) 
          AND CONVERT(date, MRBooking_MeetingDate) >= CONVERT(date, GETDATE())
          AND CONVERT(date, MRBooking_MeetingDate) <  DATEADD(DAY, CONVERT(int, @Days), CONVERT(date, GETDATE()))
          AND (NULLIF(@ExcludeId,'') IS NULL OR MRBooking_ID <> CONVERT(int, @ExcludeId));";
        db.Paramet_cm.Clear();
        db.Paramet_cm.Add("@Days", daysForward.ToString());
        db.Paramet_cm.Add("@ExcludeId", excludeId > 0 ? excludeId.ToString() : "");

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
        finally { if (r != null && !r.IsClosed) r.Close(); }

        var json = new JavaScriptSerializer().Serialize(data);
        litBookingData.Text = $"<script>window.__pendingBookings = {json};</script>";
    }



    //------------------- Use for add mode
    /// <summary>
    /// Tạo JSON các booking đang chiếm slot (status = 待確認) trong N ngày tới: 
    /// { "RoomName": { "yyyy-MM-dd": [[startMin,endMin], ...] } }
    /// để client-side chặn trùng lịch theo thời gian thực.
    /// check client-side for real-time conflict checking. 
    /// </summary>
    private void EmitPendingBookingsJson2(int daysForward = 60)
    {
        var data = new Dictionary<string, Dictionary<string, List<int[]>>>();

        DB_Action db = new DB_Action();
        db.SQL_command = @"
            SELECT 
                LTRIM(RTRIM(MRBooking_Room)) AS RoomKey,
                CONVERT(date, MRBooking_MeetingDate) AS MeetingDate,
                --MRBooking_StartTime AS StartTime,
                --MRBooking_EndTime   AS EndTime
                -- ✅ Nếu StartTime/EndTime là datetime, vẫn dùng CONVERT time
                CONVERT(time, MRBooking_StartTime) AS StartTime,
                CONVERT(time, MRBooking_EndTime) AS EndTime
            FROM dk_MRBooking
            WHERE MRBooking_Status <> 2
              AND CONVERT(date, MRBooking_MeetingDate) >= CONVERT(date, GETDATE())
              AND CONVERT(date, MRBooking_MeetingDate) < DATEADD(DAY, CONVERT(int, @Days), CONVERT(date, GETDATE()))";
        db.Paramet_cm.Clear();
        db.Paramet_cm.Add("@Days", daysForward.ToString());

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
        finally { if (r != null && !r.IsClosed) r.Close(); }

        var json = new JavaScriptSerializer().Serialize(data);
        litBookingData.Text = $"<script>window.__pendingBookings = {json};</script>";
    }


    /// <summary>
    /// Sinh danh sách ngày theo cùng thứ (Mon..Sun) trong khoảng [start, end].
    /// Generate list of dates on the same day of week as baseDate within [rangeStart, rangeEnd].
    /// Example: baseDate = 2024-06-05 (Wednesday), rangeStart=2024-06-01, rangeEnd=2024-06-30
    /// </summary>
    private static List<DateTime> GenerateWeeklyDates(
        DateTime baseDate,
        DateTime rangeStart,
        DateTime rangeEnd)
    {
        var result = new List<DateTime>();

        // Thứ cần lặp (Sunday=0 .. Saturday=6)
        DayOfWeek targetDow = baseDate.DayOfWeek;

        // Bắt đầu từ rangeStart, nhảy tới ngày đầu tiên có cùng thứ
        DateTime cursor = rangeStart.Date;
        int diff = ((int)targetDow - (int)cursor.DayOfWeek + 7) % 7;
        cursor = cursor.AddDays(diff);

        // Lặp từng tuần
        while (cursor <= rangeEnd.Date)
        {
            result.Add(cursor);
            cursor = cursor.AddDays(7);
        }

        return result;
    }


    // Create GroupId for data
    private string GenerateGroupId()
    {
        string datePart = DateTime.Now.ToString("yyyyMMdd");
        string randomPart = Guid.NewGuid()
                                 .ToString("N")   // không có dấu -
                                 .Substring(0, 6)
                                 .ToUpper();

        return $"{datePart}-{randomPart}";
    }



    #endregion



    #region Handle send mail


    // Build email HTML content to send
    private static string BuildEmailHtml(
      string recipientName, string bookingCode, string statusText, string company,
      string address, string phone, string purpose, string dateStr, string timeStr,
      string meetPeople, string room, int participantCount, string participantList,
      string logoSrc, string qrCid, string qrCaption, string baseUrl)
    {
        // Get language from resources
        string greeting = string.Format(Resources.Mail.Greeting, recipientName);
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
        string lblMeetingRoom = Resources.Mail.MeetingRoom;
        string lblStatus = Resources.Mail.Status;

        string lblParticipants =
            string.Format(Resources.Mail.Participants, participantCount);

        string txtNone = Resources.Mail.None;

        string calendarUrl = $"{baseUrl}/CalendarEvent.aspx?bk={bookingCode}&auto=1";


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

        <!-- QR -->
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
                    <a href=""{calendarUrl}"" style=""color:#1a73e8;text-decoration:underline;"" target=""_blank"">
                        <strong>{dateStr} {timeStr}</strong>
                    </a>    
                  </td>
                </tr>
                <tr>
                  <td style=""color:#666;vertical-align:top;padding-top:6px;"">{lblMeetingRoom}</td>
                  <td style=""padding-top:6px;"">
                    <strong>{room}</strong>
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

        <!-- ================= DETAIL ================= -->
        <!-- BOOKING DETAIL -->


                  <!-- QR -->
                  <div style=""
                    background:#e9ecef;
                    text-align:center;
                    font-weight:bold;
                    padding:8px;
                    border-radius:4px;
                    margin:8px 0 8px;
                  "">
                    {txtShowQr}
                  </div>

                  <div style=""text-align:center;"">
                    <img src=""{qrCid}"" width=""200"" height=""200""
                         style=""display:block;margin:0 auto;border:0;"">
                    <div style=""margin-top:6px;color:#555;"">
                      {dateStr} {timeStr}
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


    // This is web method to send confirm email > called from client side API
    // --> NOT USE AT THE MOMENT BECAUSE SENDING EMAIL IS HANDLED IN SERVER SIDE AFTER UPDATING STATUS
    // --> IF NEEDED, JUST CALL THIS METHOD FROM CLIENT SIDE
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
    public static string SendConfirmEmail(EmailReq p)
    {
        //call function core to send email
        SendConfirmEmailCore(p);
        return "OK";

    }


    // Build QRcode 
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


    // TTHIS FUNCTION HANDLES THE ACTUAL SENDING EMAIL PROCESS
    private static void SendConfirmEmailCore(EmailReq p)
    {
        // ===== SET CULTURE =====
        Thread.CurrentThread.CurrentUICulture =
            new CultureInfo(p.Lang ?? "en"); // for language
        Thread.CurrentThread.CurrentCulture =
            new CultureInfo(p.Lang ?? "en"); // for date, number format 

        System.Net.ServicePointManager.SecurityProtocol =
            System.Net.SecurityProtocolType.Tls12;

        if (string.IsNullOrWhiteSpace(p.InfoUrl))
            throw new Exception("InfoUrl is required.");

        // ===== QR =====
        byte[] qrBytes = BuildQrPng(p.InfoUrl, 200);



        string logoPath = HttpContext.Current.Server.MapPath("~/images/"+ company_logo.Trim());
        //string logoPath = HttpContext.Current.Server.MapPath("~/images/ceasar.png");
        string qrTempPath = System.IO.Path.GetTempFileName();

        string cidLogo = "logo-" + Guid.NewGuid().ToString("N");
        string cidQr = "qr-" + Guid.NewGuid().ToString("N");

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
            "cid:" + cidQr,
            p.QrCaption,
            p.BaseUrl
        );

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
            if (File.Exists(qrTempPath))
                File.Delete(qrTempPath);
        }
    }




    #endregion



    #region // Booking List Modal (DEPRECATED)

    public class BookingList
    {
        public string BookingID { get; set; }
        public string Subject { get; set; }
        public string Companyname { get; set; }

        public DateTime MeetingDate { get; set; }
        public string StartHHmm { get; set; }
        public string EndHHmm { get; set; }
        public string MeetPeople { get; set; }
    }

    // Function call Booking list to show in modal
    [WebMethod]
    public static string LoadBookingList()
    {
        try
        {
            // initialization list booking
            List<BookingList> listResult = new List<BookingList>();

            DB_Action db = new DB_Action();
            //db.SQL_command = @"
            //    SELECT 
            //        Booking_ID,
            //        Booking_Subject,
            //        Booking_CompanyName,
            //        Booking_MeetingDate,
            //        CONVERT(varchar(5), Booking_StartTime, 108) AS StartHHmm,
            //        CONVERT(varchar(5), Booking_EndTime,   108) AS EndHHmm,
            //        Booking_MeetPeople
            //    FROM dk_Booking
            //    WHERE Booking_Status = 0
            //    ORDER BY Booking_MeetingDate DESC";

            // only show booking are pending and not yet have MRBooking (exclude booking already have MRBooking with status 待確認)
            db.SQL_command = @"
                            SELECT DISTINCT
                                A.Booking_ID,
                                A.Booking_Subject,
                                A.Booking_CompanyName,
                                A.Booking_MeetingDate,
                                CONVERT(varchar(5), A.Booking_StartTime, 108) AS StartHHmm,
                                CONVERT(varchar(5), A.Booking_EndTime,   108) AS EndHHmm,
                                A.Booking_MeetPeople
                            FROM dk_Booking A
                            WHERE A.Booking_Status = 0
                            AND CONVERT(date, A.Booking_MeetingDate) >= CONVERT(date, GETDATE()) -- chỉ lấy booking từ ngày hiện tại trở đi
                            AND NOT EXISTS (
                                SELECT 1
                                FROM dk_MRBooking B        
                                WHERE B.MRBooking_BookingID = A.Booking_ID
                                AND B.MRBooking_Status = 0    
                            )
                            ORDER BY A.Booking_MeetingDate DESC";

            SqlDataReader r = db.DataReaderDB_parameters(db.SQL_command, db.Paramet_cm);
            while (r.Read())
            {
                BookingList item = new BookingList();

                item.BookingID = r["Booking_ID"].ToString();
                item.Subject = r["Booking_Subject"].ToString();
                //item.Companyname = r["Booking_Companyname"].ToString();

                if (r["Booking_Companyname"] != DBNull.Value)
                {
                    item.Companyname = r["Booking_Companyname"].ToString();
                }

                // Xử lý ngày tháng (nếu null thì gán mặc định hoặc kiểm tra DBNull)
                if (r["Booking_MeetingDate"] != DBNull.Value)
                {
                    item.MeetingDate = Convert.ToDateTime(r["Booking_MeetingDate"]);
                }

                item.StartHHmm = r["StartHHmm"].ToString();
                item.EndHHmm = r["EndHHmm"].ToString();

                item.MeetPeople = r["Booking_MeetPeople"].ToString();

                // 3. Thêm đối tượng vào danh sách
                listResult.Add(item);
            }
            r.Close();

            return new JavaScriptSerializer().Serialize(listResult);
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }


    // Function call Booking detail after choose one booking from list
    [WebMethod]
    public static Dictionary<string, object> GetBookingDetail(string bookingID)
    {
        try
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            DB_Action db = new DB_Action();

            // ===== 1. LẤY DỮ LIỆU BẢNG A (dk_Booking) =====
            Dictionary<string, object> bookingData = new Dictionary<string, object>();
            //db.SQL_command = "SELECT * FROM dk_Booking WHERE Booking_ID = @ID";
            db.SQL_command = "SELECT *,  CONVERT(varchar(5), Booking_StartTime, 108) AS StartHHmm,  " +
                                "CONVERT(varchar(5), Booking_EndTime,   108) AS EndHHmm FROM dk_Booking WHERE Booking_ID = @ID";

            db.Paramet_cm.Add("@ID", bookingID);

            using (SqlDataReader r = db.DataReaderDB_parameters(db.SQL_command, db.Paramet_cm))
            {
                if (r.Read())
                {
                    for (int i = 0; i < r.FieldCount; i++)
                    {
                        string columnName = r.GetName(i);
                        object columnValue = r.GetValue(i);
                        bookingData.Add(columnName, columnValue == DBNull.Value ? null : columnValue);
                    }
                }
            }

            // ===== 2. LẤY DANH SÁCH DỮ LIỆU TỪ BẢNG B =====
            List<Dictionary<string, object>> bookingDetailList = new List<Dictionary<string, object>>();

            // Reset parameters cho query tiếp theo
            db.Paramet_cm.Clear();

            // Query bảng B - thay tên bảng và cột cho đúng với DB của bạn
            db.SQL_command = "SELECT * FROM dk_BookingOP WHERE BookingOP_Code = @BookingOP_Code ORDER BY BookingOP_ID"; // Có thể thêm ORDER BY nếu cần
            db.Paramet_cm.Add("@BookingOP_Code", bookingID);

            using (SqlDataReader r = db.DataReaderDB_parameters(db.SQL_command, db.Paramet_cm))
            {
                while (r.Read()) // Dùng while vì có nhiều dòng
                {
                    Dictionary<string, object> detailRow = new Dictionary<string, object>();

                    for (int i = 0; i < r.FieldCount; i++)
                    {
                        string columnName = r.GetName(i);
                        object columnValue = r.GetValue(i);
                        detailRow.Add(columnName, columnValue == DBNull.Value ? null : columnValue);
                    }

                    bookingDetailList.Add(detailRow);
                }
            }

            // ===== 3. TRẢ VỀ KẾT QUẢ TỔNG HỢP =====
            result.Add("booking", bookingData);           // Dữ liệu bảng A
            result.Add("details", bookingDetailList);      // Danh sách dữ liệu bảng B

            return result;
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }


    #endregion



    #region Add mode

    private int DB_Insert_MRBooking_WithTransaction(
    DateTime meetingDate,
    TimeSpan startTime,
    TimeSpan endTime,
    string groupId,
    DateTime? longStart,
    DateTime? longEnd,
    string bookingId
)
    {
        DB_Action db = new DB_Action();

        db.SQL_command = @"
            SET XACT_ABORT ON;
BEGIN TRANSACTION;

IF EXISTS (
    SELECT 1
    FROM dk_MRBooking
    WHERE MRBooking_Room = @Room
      AND MRBooking_MeetingDate = @MeetingDate
      AND MRBooking_Status <> 2
      AND NOT (
           @EndTime <= MRBooking_StartTime
        OR @StartTime >= MRBooking_EndTime
      )
)
BEGIN
    RAISERROR (N'Time overlap with existing booking', 16, 1);
    ROLLBACK TRAN;
    RETURN;
END


INSERT INTO dk_MRBooking (
    MRBooking_Subject,
    MRBooking_Room,
    MRBooking_MeetingDate,
    MRBooking_StartTime,
    MRBooking_EndTime,
    MRBooking_Applicant,
    MRBooking_UserJoin,
    MRBooking_OtherUser,
    MRBooking_Status,
    MRBooking_CreatedAt,
    MRBooking_UpdatedAt,
    MRBooking_GroupId,
    MRBooking_LongStartDate,
    MRBooking_LongEndDate,
    MRBooking_BookingID
)
VALUES (
    @Subject,
    @Room,
    @MeetingDate,
    @StartTime,
    @EndTime,
    @Applicant,
    @UserJoin,
    @OtherUser,
    0,
    GETDATE(),
    GETDATE(),
    NULLIF(@GroupId, ''),
    NULLIF(@LongStart, ''),
    NULLIF(@LongEnd, ''),
    NULLIF(@BookingID, '')
);

DECLARE @NewId INT = SCOPE_IDENTITY();
COMMIT TRANSACTION;

SELECT @NewId AS NewId;
";

        db.Paramet_cm.Clear();
        db.Paramet_cm.Add("@Subject", txtTopic.Text.Trim());
        db.Paramet_cm.Add("@Room", ddlRoom.SelectedItem.Text.Trim());
        db.Paramet_cm.Add("@MeetingDate", meetingDate.ToString("yyyy-MM-dd"));
        db.Paramet_cm.Add("@StartTime", startTime.ToString(@"hh\:mm"));
        db.Paramet_cm.Add("@EndTime", endTime.ToString(@"hh\:mm"));
        db.Paramet_cm.Add("@Applicant", af_Account);
        db.Paramet_cm.Add("@UserJoin", txtUserJoin.Text.Trim());
        db.Paramet_cm.Add("@OtherUser", txtOther.Text.Trim());
        db.Paramet_cm.Add("@GroupId", groupId ?? "");
        db.Paramet_cm.Add("@LongStart", longStart?.ToString("yyyy-MM-dd") ?? "");
        db.Paramet_cm.Add("@LongEnd", longEnd?.ToString("yyyy-MM-dd") ?? "");
        db.Paramet_cm.Add("@BookingID", bookingId ?? "");

        try
        {
            using (var r = db.DataReaderDB_parameters(db.SQL_command, db.Paramet_cm))
            {
                if (r != null && r.Read())
                    return Convert.ToInt32(r["NewId"]);
            }
        }
        catch (Exception ex)
        {
            // Write log into Dir /Logs/
            if (WriteLog == "1")
            {
                Logger.Write(ex.Message, "MeetingRes_add");
            }
            // QUAN TRỌNG: throw NGUYÊN message
            throw;
        }

        throw new Exception("INSERT_FAILED");
    }


    #endregion



    #region Edit mode

    // Check condition account login is applicant or not before allow to modify
    private string CheckAccount(string inputValue)
    {
        string result = "";
        DB_Action db = new DB_Action();
        db.SQL_command = @"
        SELECT MRBooking_Applicant
        FROM dk_MRBooking
        WHERE MRBooking_ID = @MRBooking_ID";
        db.Paramet_cm.Clear();
        db.Paramet_cm.Add("@MRBooking_ID", inputValue);
        SqlDataReader r = null;
        try
        {
            r = db.DataReaderDB_parameters(db.SQL_command, db.Paramet_cm);
            if (r.Read())
            {
                result = r["MRBooking_Applicant"].ToString();
            }
        }
        finally { if (r != null && !r.IsClosed) r.Close(); }
        return result;
    }


    // ajax to update single meeting status to 2 (cancel) by id or list of ids (for long-term meeting)
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
    public static object UpdateByIds(List<int> ids, string reason)
    {
        if (ids == null || ids.Count == 0)
        {
            return new { success = false, message = "Danh sách ID không được rỗng." };
        }

        var paramNames = new List<string>();
        for (int i = 0; i < ids.Count; i++)
        {
            paramNames.Add("@BookingId" + i);
        }
        string inClause = string.Join(",", paramNames);

        try
        {
            DB_Action db = new DB_Action();

            // Câu truy vấn lấy dữ liệu chi tiết theo MRBooking_ID
            db.SQL_command = $@"
                Update dk_MRBooking
                set MRBooking_Status = 2, MRBooking_UpdatedAt = GETDATE(), MRBooking_Reason = @Reason, 
                    MRBooking_UpdatedBy     = @MRBooking_UpdatedBy
                WHERE MRBooking_ID IN ({inClause})
            ";

            db.Paramet_cm.Clear();
            //db.Paramet_cm.Add("@BookingId", meetingId);
            // Gán giá trị cho từng parameter
            for (int i = 0; i < ids.Count; i++)
            {
                db.Paramet_cm.Add("@BookingId" + i, ids[i].ToString());
                //db.Paramet_cm.Add("@Reason", reason);
            }
            db.Paramet_cm.Add("@Reason", reason);
            db.Paramet_cm.Add("@MRBooking_UpdatedBy", af_Account);

            db.DataReaderUpdateAction_Parameter(db.SQL_command, db.Paramet_cm, 3);

            return new { success = true, message = $"Cập nhật thành công." };
        }
        catch (Exception ex)
        {
            return new { success = false, message = "Có lỗi xảy ra: " + ex.Message };
        }
    }


    // ajax handle not approve single date in meeting is pending
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
    public static object NotApprove(List<int> ids)
    {
        if (ids == null || ids.Count == 0)
        {
            return new { success = false, message = "Danh sách ID không được rỗng." };
        }

        var paramNames = new List<string>();
        for (int i = 0; i < ids.Count; i++)
        {
            paramNames.Add("@BookingId" + i);
        }
        string inClause = string.Join(",", paramNames);

        try
        {
            DB_Action db = new DB_Action();

            // Câu truy vấn lấy dữ liệu chi tiết theo MRBooking_ID
            db.SQL_command = $@"
                Update dk_MRBooking
                set MRBooking_Status = 3, MRBooking_UpdatedAt = GETDATE()
                WHERE MRBooking_ID IN ({inClause})
            ";

            db.Paramet_cm.Clear();
            // Gán giá trị cho từng parameter
            for (int i = 0; i < ids.Count; i++)
            {
                db.Paramet_cm.Add("@BookingId" + i, ids[i].ToString());
            }
            db.DataReaderUpdateAction_Parameter(db.SQL_command, db.Paramet_cm, 3);

            return new { success = true, message = $"Cập nhật thành công." };
        }
        catch (Exception ex)
        {
            return new { success = false, message = "Có lỗi xảy ra: " + ex.Message };
        }
    }

    // ajax handle approve single date in meeting is pending
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
    public static object Approve(List<int> ids)
    {
        if (ids == null || ids.Count == 0)
        {
            return new { success = false, message = "Danh sách ID không được rỗng." };
        }

        var paramNames = new List<string>();
        for (int i = 0; i < ids.Count; i++)
        {
            paramNames.Add("@BookingId" + i);
        }
        string inClause = string.Join(",", paramNames);

        try
        {
            DB_Action db = new DB_Action();

            // Câu truy vấn lấy dữ liệu chi tiết theo MRBooking_ID
            db.SQL_command = $@"
                Update dk_MRBooking
                set MRBooking_Status = 1, MRBooking_UpdatedAt = GETDATE()
                WHERE MRBooking_ID IN ({inClause})
            ";

            db.Paramet_cm.Clear();
            // Gán giá trị cho từng parameter
            for (int i = 0; i < ids.Count; i++)
            {
                db.Paramet_cm.Add("@BookingId" + i, ids[i].ToString());
            }
            db.DataReaderUpdateAction_Parameter(db.SQL_command, db.Paramet_cm, 3);

            return new { success = true, message = $"Cập nhật thành công." };
        }
        catch (Exception ex)
        {
            return new { success = false, message = "Có lỗi xảy ra: " + ex.Message };
        }
    }


    #endregion


    /// <summary>Update: validate policy + trùng lịch (loại chính mình), sau đó cập nhật</summary>
    protected void btnSubmit_Click(object sender, EventArgs e)
    {

        //Response.Write("<h3 style='color:red;'>Đã đó</h3>");
        // Get language to alert 
        string lang =
                Request.Cookies["lang"]?.Value
                ?? "en";

        // Edit mode
        if (id > 0)
        {
            if(mode=="review")
            {
                // chỉ xử lý khi POST
                if (Request.HttpMethod != "POST") return;

                // asp:Button sẽ gửi key theo UniqueID trong Request.Form
                if (Request.Form[btnSubmit.UniqueID] == null && Request.Form[btnSubmit.ID] == null)
                    return;

                // Select GroupId of booking to know long-term or shot meeting
                string groupid = "";
                string grid = @"select MRBooking_GroupId from dk_MRBooking where MRBooking_ID = @bookid";
                DB_Action dbgr = new DB_Action();
                dbgr.SQL_command = grid;
                dbgr.Paramet_cm.Clear();
                dbgr.Paramet_cm.Add("@bookid", id.ToString());
                SqlDataReader read = dbgr.DataReaderDB_parameters(dbgr.SQL_command, dbgr.Paramet_cm);
                if (read != null && read.Read())
                {
                    groupid = read["MRBooking_GroupId"].ToString();
                }
                dbgr.DataReader_Dispose();

                // Create 2 query to decide update data
                string sql = @"
                        UPDATE dk_MRBooking SET
                            MRBooking_Status        = @MRBooking_Status,
                            MRBooking_UpdatedAt     = GETDATE(),
                            MRBooking_UpdatedBy     = @MRBooking_UpdatedBy
                        WHERE MRBooking_GroupId = @ID
                                AND MRBooking_Status = 0   -- CHỈ đụng tới những ngày đang Pending (Chưa duyệt/Chưa hủy)
                                AND CAST(MRBooking_MeetingDate AS DATE) >= CAST(GETDATE() AS DATE) -- CHỈ đụng tới Hôm nay hoặc Tương lai
                        ";

                string sql2 = @"
                           UPDATE dk_MRBooking SET
                               MRBooking_Status      = @MRBooking_Status,
                               MRBooking_UpdatedAt   = GETDATE(),
                               MRBooking_UpdatedBy   = @MRBooking_UpdatedBy
                           WHERE MRBooking_ID = @ID";

                string originalStatus = (ViewState["origStatus"] as string) ?? "0";
                string statusToSave =
                    chkDone.Checked ? "1" :
                    chkCancel.Checked ? "3" :
                                        originalStatus;

                DB_Action d1 = new DB_Action();
                d1.Paramet_cm.Clear();

                if (groupid != "") // if have GroupId -> use sql
                {
                    d1.SQL_command = sql;
                }
                else // if dont have GroupId -> use sql2
                {
                    d1.SQL_command = sql2;
                }


                d1.Paramet_cm.Add("@MRBooking_Status", statusToSave);
                d1.Paramet_cm.Add("@MRBooking_UpdatedBy", af_Account);


                if (groupid != "") // if have GroupId -> use parameter groupid
                {
                    d1.Paramet_cm.Add("@ID", groupid);
                }
                else // if dont have GroupId -> use sparameter id
                {
                    d1.Paramet_cm.Add("@ID", id.ToString());
                }

                string result = d1.DataReaderUpdateAction_Parameter(d1.SQL_command, d1.Paramet_cm, 3);


                int affected;
                if (int.TryParse(result, out affected) && affected > 0)
                {

                    // ✅ if checkbox is approved
                    if (statusToSave == "1")
                    {
                        // Get booking id of this meeting
                        // 1️⃣ Lấy MRBooking_BookingID từ dk_MRBooking
                        DB_Action d2 = new DB_Action();
                        d2.SQL_command = @"
                                SELECT MRBooking_BookingID
                                FROM dk_MRBooking
                                WHERE MRBooking_ID = @ID
                                  AND MRBooking_BookingID IS NOT NULL";

                        d2.Paramet_cm.Clear();
                        d2.Paramet_cm.Add("@ID", id.ToString());

                        SqlDataReader drCount = d2.DataReaderDB_parameters(d2.SQL_command, d2.Paramet_cm);


                        //if this meeting have booking id -> will update status of that booking too
                        if (drCount.HasRows)
                        {
                            if (drCount.Read()) // 🔥 BẮT BUỘC
                            {
                                string bookingId = drCount["MRBooking_BookingID"].ToString();

                                // Update dk_Booking.Booking_Status
                                DB_Action d3 = new DB_Action();
                                d3.SQL_command = @"
                                        UPDATE dk_Booking
                                        SET Booking_Status = @Booking_Status,
                                            Booking_UpdatedAt = GETDATE()
                                        WHERE Booking_ID = @Booking_ID";

                                d3.Paramet_cm.Clear();
                                d3.Paramet_cm.Add("@Booking_Status", "1"); // Done
                                d3.Paramet_cm.Add("@Booking_ID", bookingId);

                                d3.DataReaderUpdateAction_Parameter(
                                    d3.SQL_command, d3.Paramet_cm, 3);
                            }
                        }

                        drCount.Close(); // ✅ Close query select MRBooking_BookingID


                        // check send email checked
                        if (chkSendMail.Checked)
                        {
                            //var participantNames = participantsContainer.Controls
                            //                    .OfType<Control>()
                            //                    .SelectMany(c => c.Controls.OfType<TextBox>())
                            //                    .Where(tb => tb.Attributes["name"] == "participant_name")
                            //                    .Select(tb => tb.Text.Trim())
                            //                    .Where(t => !string.IsNullOrEmpty(t))
                            //                    .ToList();

                            //int participantCount = participantNames.Count;
                            //string participantList = participantCount > 0
                            //    ? string.Join("、", participantNames)
                            //    : "";

                            // Get participant list from hidden field 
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

                            int participantCount = participantNames.Count; // count participant 
                            string participantList = participantCount > 0
                                ? string.Join("、", participantNames)
                                : "";


                            //ScriptManager.RegisterStartupScript(this, this.GetType(), "alert",$"alert('Giá trị: {participantCount}');", true);
                            //return;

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

                            string baseUrl = GetPublicBaseUrl();

                            var req = new EmailReq
                            {
                                To = txtEmail.Text,
                                ToName = txtUserJoin.Text,
                                Subject = GetMailSubject(lang, txtID.Value),

                                RecipientName = txtCusname.Text,
                                BookingCode = txtID.Value,
                                StatusText = statusconfirm,

                                Company = company_name,
                                Address = company_address,
                                Phone = company_phone,

                                Purpose = txtTopic.Text,
                                DateStr = dtDate.Text.Replace("-", "/"),
                                TimeStr = tmStart.Text + " ~ " + tmEnd.Text,
                                MeetPeople = txtUserJoin.Text,
                                Room = ddlRoom.SelectedItem.Text,

                                ParticipantCount = participantCount,
                                ParticipantList = participantList,



                                InfoUrl = GetPublicBaseUrl()
                                        + "/Booking_info.aspx?id="
                                        + txtID.Value,


                                QrCaption = dtDate.Text.Replace("-", "/") + " "
                                            + tmStart.Text + "~" + tmEnd.Text,


                                BaseUrl = baseUrl,   // 👈 DÒNG QUAN TRỌNG

                                SendMode = "bcc",
                                Lang = lang
                            };

                            // CAll function sendmail
                            SendConfirmEmailCore(req);

                            // Update language to alert
                            string msg;
                            switch (lang)
                            {
                                case "zh":
                                    msg = "更新成功，郵件已發送.";
                                    break;
                                case "vi":
                                    msg = "Cập nhật thành công, email đã được gửi.";
                                    break;
                                default:
                                    msg = "Update success, Email was sent.";
                                    break;
                            }

                            // Close overlay and redirect
                            ScriptManager.RegisterStartupScript(
                                    this,
                                    GetType(),
                                    "done",
                                    $@"
                                hideOverlay();
                                alert('{msg}');
                                window.location.href = 'MeetingRes_list.aspx';
                            ",
                                    true
                                );
                            return;
                        }

                        string alert_success;
                        switch (lang)
                        {
                            case "zh":
                                alert_success = "更新成功";
                                break;
                            case "vi":
                                alert_success = "Cập nhật thành công";
                                break;
                            default:
                                alert_success = "Update Success";
                                break;
                        }

                        tool.HtmEnd(alert_success, 2, "MeetingRes_list.aspx");

                    }
                    else
                    {
                        string alert_success;
                        switch (lang)
                        {
                            case "zh":
                                alert_success = "更新成功";
                                break;
                            case "vi":
                                alert_success = "Cập nhật thành công";
                                break;
                            default:
                                alert_success = "Update Success";
                                break;
                        }
                        tool.HtmEnd(alert_success, 2, "MeetingRes_list.aspx");
                    }



                    return;


                }
                else
                {
                    string alert_i;
                    switch (lang)
                    {
                        case "zh":
                            alert_i = "無資料變更或更新失敗";
                            break;
                        case "vi":
                            alert_i = "Không có thay đổi dữ liệu hoặc cập nhật thất bại";
                            break;
                        default:
                            alert_i = "Update Error or not something change";
                            break;
                    }
                    tool.HtmEnd(alert_i, 2, "MeetingRes_list.aspx");

                }
            }
            else if (mode == "edit")
            {
                // get bookingid from client to check this reservation update have booking or not
                string bookingId = hidBookingID.Value.Trim();

                // Handle modify meeting info (not include status) if needed in the future
                DB_Action de = new DB_Action();

                if(bookingId != "") // if user add customer booking -> update it to db
                {
                    de.SQL_command = @"
                        UPDATE dk_MRBooking SET
                            MRBooking_Subject       = @MRBooking_Subject,
                            MRBooking_Room          = @MRBooking_Room,
                            MRBooking_MeetingDate   = @MRBooking_MeetingDate,
                            MRBooking_StartTime     = @MRBooking_StartTime,
                            MRBooking_EndTime       = @MRBooking_EndTime,
                            MRBooking_UserJoin      = @MRBooking_UserJoin,
                            MRBooking_OtherUser     = @MRBooking_OtherUser,
                            MRBooking_UpdatedAt     = GETDATE(),
                            MRBooking_BookingID     = @MRBooking_BookingID,
                            MRBooking_UpdatedBy     = @MRBooking_UpdatedBy
                        WHERE MRBooking_ID = @ID";
                }
                else //  just update info of meeting
                {
                    de.SQL_command = @"
                        UPDATE dk_MRBooking SET
                            MRBooking_Subject       = @MRBooking_Subject,
                            MRBooking_Room          = @MRBooking_Room,
                            MRBooking_MeetingDate   = @MRBooking_MeetingDate,
                            MRBooking_StartTime     = @MRBooking_StartTime,
                            MRBooking_EndTime       = @MRBooking_EndTime,
                            MRBooking_UserJoin      = @MRBooking_UserJoin,
                            MRBooking_OtherUser     = @MRBooking_OtherUser,
                            MRBooking_UpdatedAt     = GETDATE(),
                            MRBooking_UpdatedBy     = @MRBooking_UpdatedBy
                        WHERE MRBooking_ID = @ID";
                }


                de.Paramet_cm.Clear();

                // parse dtDate
                if (!DateTime.TryParseExact(dtDate.Text, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var date))
                {
                    string alert_null;
                    switch (lang)
                    {
                        case "zh":
                            alert_null = "日期格式不正確";
                            break;
                        case "vi":
                            alert_null = "Định dạng ngày không chính xác";
                            break;
                        default:
                            alert_null = "Wrong date format";
                            break;
                    }
                    tool.HtmEnd(alert_null, 1, ""); return;
                }

                // parse tmStart, tmEnd
                if (!TimeSpan.TryParseExact(tmStart.Text, "hh\\:mm", CultureInfo.InvariantCulture, out var startTs) ||
                    !TimeSpan.TryParseExact(tmEnd.Text, "hh\\:mm", CultureInfo.InvariantCulture, out var endTs))
                {
                    string alert_null;
                    switch (lang)
                    {
                        case "zh":
                            alert_null = "時間格式不正確";
                            break;
                        case "vi":
                            alert_null = "Định dạng thời gian không chính xác";
                            break;
                        default:
                            alert_null = "Wrong time format";
                            break;
                    }
                    tool.HtmEnd(alert_null, 1, ""); return;
                }

                var dtStart = date.Date.Add(startTs);
                var dtEnd = date.Date.Add(endTs);
                if (endTs <= startTs)
                {
                    string alert_null;
                    switch (lang)
                    {
                        case "zh":
                            alert_null = "結束時間需晚於開始時間";
                            break;
                        case "vi":
                            alert_null = "Thời gian kết thúc phải muộn hơn thời gian bắt đầu.";
                            break;
                        default:
                            alert_null = "End time must after the start time";
                            break;
                    }
                    tool.HtmEnd(alert_null, 1, ""); return;
                }

                if (bookingId != "") // have booking id -> update with booking info
                {
                    de.Paramet_cm.Add("@ID", id.ToString());
                    de.Paramet_cm.Add("@MRBooking_Subject", txtTopic.Text.Trim());
                    de.Paramet_cm.Add("@MRBooking_Room", ddlRoom.SelectedItem.Text.Trim());
                    de.Paramet_cm.Add("@MRBooking_MeetingDate", date.ToString("yyyy-MM-dd"));
                    de.Paramet_cm.Add("@MRBooking_StartTime", startTs.ToString(@"hh\:mm"));
                    de.Paramet_cm.Add("@MRBooking_EndTime", endTs.ToString(@"hh\:mm"));
                    de.Paramet_cm.Add("@MRBooking_UserJoin", txtUserJoin.Text.Trim());
                    de.Paramet_cm.Add("@MRBooking_OtherUser", txtOther.Text.Trim());
                    de.Paramet_cm.Add("@MRBooking_BookingID", bookingId); 
                    de.Paramet_cm.Add("@MRBooking_UpdatedBy", af_Account); 
                }
                else
                {
                    de.Paramet_cm.Add("@ID", id.ToString());
                    de.Paramet_cm.Add("@MRBooking_Subject", txtTopic.Text.Trim());
                    de.Paramet_cm.Add("@MRBooking_Room", ddlRoom.SelectedItem.Text.Trim());
                    de.Paramet_cm.Add("@MRBooking_MeetingDate", date.ToString("yyyy-MM-dd"));
                    de.Paramet_cm.Add("@MRBooking_StartTime", startTs.ToString(@"hh\:mm"));
                    de.Paramet_cm.Add("@MRBooking_EndTime", endTs.ToString(@"hh\:mm"));
                    de.Paramet_cm.Add("@MRBooking_UserJoin", txtUserJoin.Text.Trim());
                    de.Paramet_cm.Add("@MRBooking_OtherUser", txtOther.Text.Trim());
                    de.Paramet_cm.Add("@MRBooking_UpdatedBy", af_Account);
                }


                de.DataReaderUpdateAction_Parameter(de.SQL_command, de.Paramet_cm, 3);

                string alert_suc;
                switch (lang)
                {
                    case "zh":
                        alert_suc = "更新成功!";
                        break;
                    case "vi":
                        alert_suc = "Cập nhật thành công!";
                        break;
                    default:
                        alert_suc = "Update Successfull!";
                        break;
                }

                tool.HtmEnd(alert_suc, 2, "MeetingRes_list.aspx"); return;

            }
            
        }
        // Add mode
        else
        {
            // Validate
            if (string.IsNullOrWhiteSpace(txtTopic.Text)) 
            {
                string alert_null;
                switch (lang)
                {
                    case "zh":
                        alert_null = "請輸入會議主題";
                        break;
                    case "vi":
                        alert_null = "Vui lòng nhập chủ đề cuộc họp";
                        break;
                    default:
                        alert_null = "Please fill title of meeting";
                        break;
                }
                tool.HtmEnd(alert_null, 1, ""); return; 
            }
            if (string.IsNullOrWhiteSpace(ddlRoom.SelectedValue)) 
            {
                string alert_null;
                switch (lang)
                {
                    case "zh":
                        alert_null = "請選擇會議室";
                        break;
                    case "vi":
                        alert_null = "Vui lòng chọn phòng họp";
                        break;
                    default:
                        alert_null = "Please select meeting room";
                        break;
                }
                tool.HtmEnd(alert_null, 1, ""); return; 
            }
            if (string.IsNullOrWhiteSpace(dtDate.Text) || string.IsNullOrWhiteSpace(tmStart.Text) || string.IsNullOrWhiteSpace(tmEnd.Text))
            {
                string alert_null;
                switch (lang)
                {
                    case "zh":
                        alert_null = "請輸入日期與時間";
                        break;
                    case "vi":
                        alert_null = "Vui lòng chọn ngày và giờ";
                        break;
                    default:
                        alert_null = "Please select date & time";
                        break;
                }
                tool.HtmEnd(alert_null, 1, ""); return; 
            }
            if (string.IsNullOrWhiteSpace(ddlRoom.SelectedValue)) 
            {
                string alert_null;
                switch (lang)
                {
                    case "zh":
                        alert_null = "請選擇會議室";
                        break;
                    case "vi":
                        alert_null = "Vui lòng chọn phòng họp";
                        break;
                    default:
                        alert_null = "Please select meeting room";
                        break;
                }
                tool.HtmEnd(alert_null, 1, ""); return; 
            }
            if (string.IsNullOrWhiteSpace(txtUserJoin.Text)) 
            {
                string alert_null;
                switch (lang)
                {
                    case "zh":
                        alert_null = "請選擇您的名字";
                        break;
                    case "vi":
                        alert_null = "Vui lòng chọn tên của bạn";
                        break;
                    default:
                        alert_null = "Please select your name";
                        break;
                }
                tool.HtmEnd(alert_null, 1, ""); return; 
            }

            // parse
            if (!DateTime.TryParseExact(dtDate.Text, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var date))
            {
                string alert_null;
                switch (lang)
                {
                    case "zh":
                        alert_null = "日期格式不正確";
                        break;
                    case "vi":
                        alert_null = "Định dạng ngày không chính xác";
                        break;
                    default:
                        alert_null = "Wrong date format";
                        break;
                }
                tool.HtmEnd(alert_null, 1, ""); return; 
            }

            if (!TimeSpan.TryParseExact(tmStart.Text, "hh\\:mm", CultureInfo.InvariantCulture, out var startTs) ||
                !TimeSpan.TryParseExact(tmEnd.Text, "hh\\:mm", CultureInfo.InvariantCulture, out var endTs))
            {
                string alert_null;
                switch (lang)
                {
                    case "zh":
                        alert_null = "時間格式不正確";
                        break;
                    case "vi":
                        alert_null = "Định dạng thời gian không chính xác";
                        break;
                    default:
                        alert_null = "Wrong time format";
                        break;
                }
                tool.HtmEnd(alert_null, 1, ""); return; 
            }

            var dtStart = date.Date.Add(startTs);
            var dtEnd = date.Date.Add(endTs);
            if (endTs <= startTs) 
            {
                string alert_null;
                switch (lang)
                {
                    case "zh":
                        alert_null = "結束時間需晚於開始時間";
                        break;
                    case "vi":
                        alert_null = "Thời gian kết thúc phải muộn hơn thời gian bắt đầu.";
                        break;
                    default:
                        alert_null = "End time must after the start time";
                        break;
                }
                tool.HtmEnd(alert_null, 1, ""); return; 
            }


            // ===== Long-term booking: read range from modal =====
            DateTime? longStart = null;
            DateTime? longEnd = null;

            if (!string.IsNullOrWhiteSpace(startDate.Text) &&
                !string.IsNullOrWhiteSpace(endDate.Text))
            {
                if (!DateTime.TryParseExact(
                        startDate.Text, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var ls))
                {
                    string alert_s;
                    switch (lang)
                    {
                        case "zh":
                            alert_s = "Long-term | 開始日期格式不正確";
                            break;
                        case "vi":
                            alert_s = "Long-term | Ngày bắt đầu định dạng không chính xác";
                            break;
                        default:
                            alert_s = "Long-term | Startdate not correct format";
                            break;
                    }
                    tool.HtmEnd(alert_s, 1, "");
                    return;
                }

                if (!DateTime.TryParseExact(endDate.Text, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var le))
                {
                    string alert_e;
                    switch (lang)
                    {
                        case "zh":
                            alert_e = "Long-term | 結束日期格式不正確";
                            break;
                        case "vi":
                            alert_e = "Long-term | Ngày kết thúc định dạng không chính xác";
                            break;
                        default:
                            alert_e = "Long-term | Enddate not correct format";
                            break;
                    }
                    tool.HtmEnd(alert_e, 1, "");
                    return;
                }

                longStart = ls.Date;
                longEnd = le.Date;
            }

            // check long-term or not
            bool isLongTerm = longStart.HasValue && longEnd.HasValue;

            List<DateTime> bookingDates = new List<DateTime>();

            if (isLongTerm)
            {
                bookingDates = GenerateWeeklyDates(
                baseDate: date.Date,                 // dtDate
                rangeStart: longStart.Value,     // startDate
                rangeEnd: longEnd.Value          // endDate
                );

                if (bookingDates.Count == 0)
                {
                    string alert_nm;
                    switch (lang)
                    {
                        case "zh":
                            alert_nm = "Long-term | 範圍內沒有符合的日期";
                            break;
                        case "vi":
                            alert_nm = "Long-term | Không có ngày phù hợp trong phạm vi dài hạn.";
                            break;
                        default:
                            alert_nm = "Long-term | Not match any date";
                            break;
                    }
                    tool.HtmEnd(alert_nm, 1, "");
                    return;
                }

            }
            else
            {
                // booking đơn → chỉ 1 ngày
                bookingDates.Add(date.Date);
            }


            // ===== Room policy check (FOR EACH DATE) =====
            if (!int.TryParse(ddlRoom.SelectedValue, out var roomId) || roomId <= 0)
            {
                string alert_null;
                switch (lang)
                {
                    case "zh":
                        alert_null = "請選擇會議室";
                        break;
                    case "vi":
                        alert_null = "Vui lòng chọn phòng họp.";
                        break;
                    default:
                        alert_null = "Please select a meeting room";
                        break;
                }
                tool.HtmEnd(alert_null, 1, ""); return; 
            }

            var policy = LoadRoomPolicyById(roomId);
            if (policy == null)
            {
                string alert_null;
                switch (lang)
                {
                    case "zh":
                        alert_null = "此會議室尚未設定可用時段";
                        break;
                    case "vi":
                        alert_null = "Phòng họp này chưa được thiết lập thời gian sử dụng..";
                        break;
                    default:
                        alert_null = "Room not set up";
                        break;
                }
                tool.HtmEnd(alert_null, 1, ""); return; 
            }

            foreach (var d in bookingDates)
            {
                int w = WeekNumMon1(d);
                if (!policy.Days.Contains(w))
                {
                    string alert_null, open;
                    switch (lang)
                    {
                        case "zh":
                            alert_null = "會議室在";
                            open = "不開放";
                            break;
                        case "vi":
                            alert_null = "Ngày";
                            open = "phòng không được thiết lập";
                            break;
                        default:
                            alert_null = "Date ";
                            open = "room not be set up";
                            break;
                    }
                    tool.HtmEnd($"{alert_null} {d:yyyy-MM-dd} {open}", 1, "");
                    return;
                }

                if (startTs < policy.Open || endTs > policy.Close)
                {
                    string open;
                    switch (lang)
                    {
                        case "zh":
                            open = "可用時段為";
                            break;
                        case "vi":
                            open = "Thời gian có thể sử dụng là";
                            break;
                        default:
                            open = "Time valid is";
                            break;
                    }
                    tool.HtmEnd($"{open} {policy.Open:hh\\:mm}–{policy.Close:hh\\:mm}",1, "");
                    return;
                }
            }

            // ===== 6. ATOMIC INSERT (SQL TRANSACTION) =====
            //string groupId = isLongTerm ? Guid.NewGuid().ToString() : "";
            string groupId = isLongTerm ? GenerateGroupId() : null;

            int firstInsertedId = -1;

            string bookingId = string.IsNullOrWhiteSpace(hidBookingID.Value) ? null : hidBookingID.Value.Trim();


            foreach (var d in bookingDates)
            {
                try
                {
                    int newId = DB_Insert_MRBooking_WithTransaction(
                        meetingDate: d,
                        startTime: startTs,
                        endTime: endTs,
                        groupId: groupId,
                        longStart: longStart,
                        longEnd: longEnd,
                        bookingId: bookingId
                    );

                    if (firstInsertedId < 0)
                        firstInsertedId = newId;
                }
                catch (Exception ex)
                {
                    if (ex.Message.Contains("OVERLAP"))
                    {
                        string open;
                        switch (lang)
                        {
                            case "zh":
                                open = "該時段已被其他人預約，請重新選擇";
                                break;
                            case "vi":
                                open = "Thời gian này đã được người khác đặt trước, vui lòng chọn lại.";
                                break;
                            default:
                                open = "This time was booked by another, please select another time";
                                break;
                        }
                        tool.HtmEnd(open, 1, "");
                        return;
                    }

                    // Write log into Dir /Logs/
                    if (WriteLog == "1")
                    {
                        Logger.Write(ex.Message, "MeetingRes_add");
                    }

                    // ❗ lỗi khác → show thật
                    tool.HtmEnd("系統錯誤 [Error]：" + ex.Message, 2, "");
                    return;
                }

            }

            // ===== 7. SHOW QR =====
            if (firstInsertedId > 0)
            {

                hidNewId.Value = firstInsertedId.ToString();



                // Get lang from cookie
                //string lang =
                //    Request.Cookies["lang"]?.Value
                //    ?? "en";

                // change status text depend lang
                string alert;
                switch (lang)
                {
                    case "zh":
                        alert = "預訂成功!";
                        break;
                    case "vi":
                        alert = "Đặt phòng thành công!";
                        break;
                    default:
                        alert = "Successful booking!";
                        break;
                }

                tool.HtmEnd(alert, 2, "MeetingRes_detail.aspx");
            }

        }
    }


    // Button save info when user modify one date in long-term
    protected void btnSaveDetail_Click(object sender, EventArgs e)
    {
        string lang = Request.Cookies["lang"]?.Value ?? "en";

        string meetingid = hdDetailMeetingId.Value;

        if (string.IsNullOrEmpty(meetingid))
        {
            tool.HtmEnd("Lỗi: Không tìm thấy ID của phòng họp! (ID is null)", 1, "");
            return;
        }

        try
        {
            DB_Action d1 = new DB_Action();
            d1.SQL_command = @"
                UPDATE dk_MRBooking SET
                    MRBooking_Room        = @MRBooking_Room,
                    MRBooking_MeetingDate = @MRBooking_MeetingDate,
                    MRBooking_StartTime   = @MRBooking_StartTime,
                    MRBooking_EndTime     = @MRBooking_EndTime,
                    MRBooking_UserJoin    = @MRBooking_UserJoin,
                    MRBooking_OtherUser   = @MRBooking_OtherUser,
                    MRBooking_Status      = 0,
                    MRBooking_UpdatedAt   = GETDATE(),
                    MRBooking_UpdatedBy   = @MRBooking_UpdatedBy
                WHERE MRBooking_ID = @MRBooking_ID";
            d1.Paramet_cm.Clear();

            // parse dtDate
            if (!DateTime.TryParseExact(detailDateInput.Text, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var date))
            {
                string alert_null;
                switch (lang)
                {
                    case "zh":
                        alert_null = "日期格式不正確";
                        break;
                    case "vi":
                        alert_null = "Định dạng ngày không chính xác";
                        break;
                    default:
                        alert_null = "Wrong date format";
                        break;
                }
                tool.HtmEnd(alert_null, 1, ""); return;
            }

            // parse tmStart, tmEnd
            if (!TimeSpan.TryParseExact(detailStartTime.Text, "hh\\:mm", CultureInfo.InvariantCulture, out var startTs) ||
                !TimeSpan.TryParseExact(detailEndTime.Text, "hh\\:mm", CultureInfo.InvariantCulture, out var endTs))
            {
                string alert_null;
                switch (lang)
                {
                    case "zh":
                        alert_null = "時間格式不正確";
                        break;
                    case "vi":
                        alert_null = "Định dạng thời gian không chính xác";
                        break;
                    default:
                        alert_null = "Wrong time format";
                        break;
                }
                tool.HtmEnd(alert_null, 1, ""); return;
            }

            d1.Paramet_cm.Add("@MRBooking_ID", meetingid); // Done
            d1.Paramet_cm.Add("@MRBooking_Room", ddRoomDe.SelectedItem.Text.Trim());
            d1.Paramet_cm.Add("@MRBooking_MeetingDate", date.ToString("yyyy-MM-dd"));
            d1.Paramet_cm.Add("@MRBooking_StartTime", startTs.ToString(@"hh\:mm"));
            d1.Paramet_cm.Add("@MRBooking_EndTime", endTs.ToString(@"hh\:mm"));
            d1.Paramet_cm.Add("@MRBooking_UserJoin", detailInternalUsers.Text.Trim());
            d1.Paramet_cm.Add("@MRBooking_OtherUser", detailExternalUsers.Text.Trim()); 
            d1.Paramet_cm.Add("@MRBooking_UpdatedBy", af_Account);


            string re = d1.DataReaderUpdateAction_Parameter(d1.SQL_command, d1.Paramet_cm, 3);

            if (re != null)
            {
                string alert_suc;
                switch (lang)
                {
                    case "zh":
                        alert_suc = "更新成功!";
                        break;
                    case "vi":
                        alert_suc = "Cập nhật thành công!";
                        break;
                    default:
                        alert_suc = "Update Successfull!";
                        break;
                }

                tool.HtmEnd(alert_suc, 2, ""); return;
            }
        }
        catch (Exception ex)
        {
            // Write log into Dir /Logs/
            if (WriteLog == "1")
            {
                Logger.Write(ex.Message, "MeetingRes_detail");
            }
            // ❗ lỗi show thật
            tool.HtmEnd("系統錯誤 [Error]：" + ex.Message, 2, "");
            return;
        }

        
    }



}
