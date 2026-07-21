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
using System.Net;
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






public partial class DS_mode : System.Web.UI.Page
{
    tool tools = new tool();
    Set_Cookies Set_Cookies = new Set_Cookies();
    static string af_Account = "";
    string bookingCode;
    string account = "";
    string account_name = "";

    string mode = "";

    // Call variable to write log or not
    private readonly string WriteLog = ConfigurationManager.AppSettings["WriteLog"] ?? "0";

    private static string mail_from = ConfigurationManager.AppSettings["MailFrom"] ?? "";



    /// <summary>
    /// Khởi tạo trang: bind danh sách phòng + phát JSON các booking pending để client kiểm tra trùng lịch.
    /// (Phần kiểm tra quyền/đăng nhập hiện đang tắt để tiện dev.)
    /// </summary>
    protected void Page_Load(object sender, EventArgs e)
    {

        // login zalo
        var zaloAction = Request.QueryString["zalo"];

        if (!string.IsNullOrEmpty(zaloAction))
        {
            // Its accept all query like "LOGIN, login, Login"
            if (string.Equals(zaloAction, "login", StringComparison.OrdinalIgnoreCase))
            {
                //Response.Write("da vao init");
                //return;

                HandleZaloLoginInit();
                return; // rất quan trọng
            }
            if (string.Equals(zaloAction, "callback", StringComparison.OrdinalIgnoreCase))
            {
                HandleZaloCallback();
                return; // rất quan trọng
            }
        }

        af_Account = Set_Cookies.GetFromCookie("LoginUser", "Account");

        bookingCode = Request.QueryString["id"];
        account = Request.QueryString["account"];

        // get zalo driver id from session
        if (Session["PendingZaloId"] != null)
        {
            hidZaloID.Value = Session["PendingZaloId"].ToString();
            Session.Remove("PendingZaloId");
        }
        if (Session["ZaloName"] != null)
        {
            //zaloname.InnerText = Session["ZaloName"].ToString();
            txtDrivername.Text = Session["ZaloName"].ToString();
            Session.Remove("ZaloName");
        }


        mode = Request.QueryString["mode"];

        if (!IsPostBack)
        {
            // Tài xế đăng ký qua link thông tin (chưa tới công ty)
            if(mode=="newdata")
            {
                lbDeliveryID.Visible = false;
                txtDeliveryID.Visible = false;

                // ẩn 2 cột hàng hóa và người đi cùng
                lbGoods.Visible = false;
                txtGoods.Visible = false;
                lbOtherPerson.Visible = false;
                txtOtherPerson.Visible = false;

                // nếu cần tiếp thì bỏ biển số xe ở đây
                lbVehicleNumber.Visible = false;
                txtVehicleNumber.Visible = false;
            }

            //Edit mode
            if (bookingCode != null && bookingCode != "")
            {
                chooselanguage.Visible = false;
                

                txtCompany.Attributes["ReadOnly"] = "true";
               
                txtPhone.Attributes["ReadOnly"] = "true";

                txtEmail.Attributes["ReadOnly"] = "true";

                LoadData(bookingCode);

            }
            // Add mode
            else 
            {
                // Sửa lỗi: Gọi GenerateDailyCode_ByMax() để tạo mã mới
                txtDeliveryID.Text = GenerateDailyCode_ByMax();

                //  if driver choose login zalo > will check in DB to fill data
                if(hidZaloID != null)
                {
                    FillData(hidZaloID.Value);
                }

            }


        }
    }


    #region Global function

    private string GetLangFromCookie()
    {
        HttpCookie cookie = Request.Cookies["lang"];
        return cookie != null ? cookie.Value : "en"; // mặc định en
    }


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
        SELECT MAX(DS_ID) AS MaxCode
        FROM dk_DS WITH (UPDLOCK, HOLDLOCK)
        WHERE DS_ID LIKE @DateKey + '%';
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



    #endregion


    // Fill date after driver login and was have data in DB
    private void FillData(string zalodriverid)
    {
        // Nếu bạn không muốn lọc theo AppId, truyền "" ở providerAppId
        string sql = @"
                    SELECT *
                    FROM dbo.dk_DSDriver
                    WHERE DSDriver_DriverZaloID = @DSDriver_DriverZaloID";

        DB_Action d = new DB_Action();
        d.SQL_command = sql;
        d.Paramet_cm.Clear();
        d.Paramet_cm.Add("@DSDriver_DriverZaloID", zalodriverid);   // string

        d.DB_dr = d.DataReaderDB_parameters(d.SQL_command, d.Paramet_cm);

        // Nếu đã có thì lấy data bảng dk_DS ra -> đoạn này cần sửa để lấy đủ thông tin
        try
        {
            if (d.DB_dr.Read())
            {
                //companyname = d.DB_dr["DS_CompanyName"].ToString();
                txtCompany.Text = d.DB_dr["DSDriver_CompanyName"].ToString();
                txtDrivername.Text = d.DB_dr["DSDriver_DriverName"].ToString();
                txtDriverID.Text = d.DB_dr["DSDriver_DriverID"].ToString();
                txtPhone.Text = d.DB_dr["DSDriver_DriverPhone"].ToString();
                txtEmail.Text = d.DB_dr["DSDriver_DriverEmail"].ToString();
            }
        }
        finally
        {
            d.DataReader_Dispose();
        }
    }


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
                txtDeliveryID.Text = r1["Booking_ID"].ToString();
                //txtPurpose.Text = r1["Booking_Subject"].ToString();

                // Handle date and time formatting
                DateTime meetingDate;
                if (DateTime.TryParse(r1["Booking_MeetingDate"].ToString(), out meetingDate))
                {
                    //dtDate.Text = meetingDate.ToString("yyyy-MM-dd");
                }

                TimeSpan startTime, endTime;
                if (TimeSpan.TryParse(r1["Booking_StartTime"].ToString(), out startTime))
                {
                    //tmStart.Text = startTime.ToString(@"hh\:mm");
                }
                if (TimeSpan.TryParse(r1["Booking_EndTime"].ToString(), out endTime))
                {
                    //tmEnd.Text = endTime.ToString(@"hh\:mm");
                }

                string roomName = r1["Booking_Room"].ToString();

                txtCompany.Text = r1["Booking_CompanyName"].ToString();

                txtPhone.Text = r1["Booking_Phone"].ToString();
                txtEmail.Text = r1["Booking_Email"].ToString();



                // Get status of booking
                int status = Convert.ToInt32(r1["Booking_Status"]);
                //chkCancel.Checked = (status == 2);
                //chkDone.Checked = (status == 1);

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
            //participantsContainer.InnerHtml = participantsHtml.ToString();
        }
        finally
        {
            if (r2 != null && !r2.IsClosed) r2.Close();
        }
    }


    


    #endregion



    #region Add mode

    /// <summary>
    /// Dành cho add new ko có zalo: hàm này sau khi insert sẽ trả ra deliveryID của chính nó
    /// </summary>
    private string AddNew()
    {
        string deliveryCode = txtDeliveryID.Text.Trim(); // Get deliveryCode from txtDeliveryID

        DB_Action d1 = new DB_Action();
        d1.Paramet_cm.Clear();

        var sqlBuilder = new StringBuilder();

        sqlBuilder.AppendLine("SET NOCOUNT ON;");
        sqlBuilder.AppendLine("BEGIN TRY");
        sqlBuilder.AppendLine("  BEGIN TRAN;");

        // --- BƯỚC BẢO VỆ: KIỂM TRA TRÙNG LẶP DS_ID ---
        // --- Check duplicate DS_ID ---
        sqlBuilder.AppendLine(@"
        IF EXISTS (SELECT 1 FROM dk_DS WHERE DS_ID = @DS_ID)
        BEGIN
            -- if ID exists, alert and return
            RAISERROR('Duplicate DS_ID Error: The ID [%s] already exists.', 16, 1, @DS_ID);
            RETURN;
        END
        ");
        // --- Check duplicate DS_ID ---


        // --- Câu lệnh 1: INSERT into dk_DS ---
        sqlBuilder.AppendLine(@"
                    INSERT INTO dk_DS (
                        DS_ID, DS_Subject, DS_CompanyName, DS_DriverName,
                        DS_DriverID, DS_DriverPhone, DS_DriverEmail,
                        DS_VehicleNumber, DS_Goods, DS_OtherPerson,
                        DS_Status, DS_Date
                    ) VALUES (
                        @DS_ID, @DS_Subject, @DS_CompanyName, @DS_DriverName,
                        @DS_DriverID, @DS_DriverPhone, @DS_DriverEmail,
                        @DS_VehicleNumber, @DS_Goods, @DS_OtherPerson,
                        @DS_Status, getdate()
                    );");

        // Parameter
        d1.Paramet_cm.Add("@DS_ID", deliveryCode);
        d1.Paramet_cm.Add("@DS_Subject", ""); // use empty string because customer will not choose room
        d1.Paramet_cm.Add("@DS_CompanyName", txtCompany.Text.Trim());
        d1.Paramet_cm.Add("@DS_DriverName", txtDrivername.Text.Trim());
        d1.Paramet_cm.Add("@DS_DriverID", txtDriverID.Text.Trim());
        d1.Paramet_cm.Add("@DS_DriverPhone", txtPhone.Text.Trim());
        d1.Paramet_cm.Add("@DS_DriverEmail", txtEmail.Text.Trim());
        d1.Paramet_cm.Add("@DS_VehicleNumber", txtVehicleNumber.Text.Trim());
        d1.Paramet_cm.Add("@DS_Goods", txtGoods.Text.Trim());
        d1.Paramet_cm.Add("@DS_OtherPerson", txtOtherPerson.Text.Trim());
        d1.Paramet_cm.Add("@DS_Status", "0");



        // --- End insert ---
        sqlBuilder.AppendLine("  SELECT @DS_ID;"); // return Booking_ID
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
                Logger.Write(ex.Message, "DS_list");
            }
            tools.HtmEnd("Insert transaction exception: " + ex.Message, 2, "DS_list.aspx");
        }
        finally
        {
            if (r != null && !r.IsClosed) r.Close();
        }

        return null;
    }

    // hàm thêm mới thông tin khi driver login zalo
    private void InsertDriverByZalo(string zalo)
    {
        try
        {
            DB_Action dB = new DB_Action();
            string sql = @"Insert into dk_DSDriver (DSDriver_CompanyName, DSDriver_DriverName, DSDriver_DriverID, DSDriver_DriverPhone,
                                    DSDriver_DriverEmail, DSDriver_DriverZaloID) 
                        values (@DSDriver_CompanyName, @DSDriver_DriverName, @DSDriver_DriverID, @DSDriver_DriverPhone,
                                @DSDriver_DriverEmail, @DSDriver_DriverZaloID) ";
            dB.SQL_command = sql;
            dB.Paramet_cm.Clear();
            dB.Paramet_cm.Add("@DSDriver_CompanyName", txtCompany.Text);
            dB.Paramet_cm.Add("@DSDriver_DriverName", txtDrivername.Text);
            dB.Paramet_cm.Add("@DSDriver_DriverID", txtDriverID.Text);
            dB.Paramet_cm.Add("@DSDriver_DriverPhone", txtPhone.Text);
            dB.Paramet_cm.Add("@DSDriver_DriverEmail", txtEmail.Text);
            dB.Paramet_cm.Add("@DSDriver_DriverZaloID", zalo);
            dB.DataReaderUpdateAction_Parameter(dB.SQL_command, dB.Paramet_cm, 1);
        }
        catch (Exception ex)
        {
            if(WriteLog=="1")
            {
                Logger.Write(ex.Message,"DS_mode.aspx");
            }
        }


    }

    #endregion

    //login zalo
    #region login zalo

    
    /// <summary>
    /// Bắt đầu luồng OAuth Zalo
    /// </summary>
    private void HandleZaloLoginInit()
    {

        // === Cách 2: Mã hoá ReturnUrl trong state JSON ===
        // 1) Lấy ReturnUrl từ query nếu có
        string returnUrl = Request.QueryString["ReturnUrl"];

        // 2) Tạo object state
        var stateObj = new
        {
            id = Guid.NewGuid().ToString("N"),
            returnUrl = returnUrl
        };

        // 3) Serialize JSON || chuyển biến stateObj → JSON
        string stateJson = new JavaScriptSerializer().Serialize(stateObj);

        // 4) Encode Base64 để tránh lỗi ký tự
        string encodedState = Convert.ToBase64String(Encoding.UTF8.GetBytes(stateJson));

        // 5) Lưu state.id vào Session để chống CSRF
        Session["ZaloOAuthState"] = stateObj.id;

        // 6) Gửi encodedState sang Zalo
        var state = encodedState;

        // === Cách 2: Mã hoá ReturnUrl trong state JSON ===
        //var redirectUri = "https://fe0f-2402-800-6388-858a-38f0-1826-f1b7-210f.ngrok-free.app/DS_mode.aspx?zalo=callback";
        var redirectUri = ConfigurationManager.AppSettings["Zalo:DriverUri"] ?? "";

        // lấy mode=newdata từ query gán tiếp vào redirect
        mode = Request.QueryString["mode"];
        if (mode == "newdata")
        {
            redirectUri = redirectUri + "&mode=newdata";
        }



        // Lấy appId từ DB -> Get appId from DB
        var appId = "";

        string sql = @"SELECT Platform_API001
           FROM tk_Platform
           WHERE Platform_Code = 'THR_ZAL'";

        DB_Action d = new DB_Action();
        d.SQL_command = sql;
        d.Paramet_cm.Clear();
        d.DB_dr = d.DataReaderDB_parameters(d.SQL_command, d.Paramet_cm);
        if (d.DB_dr.HasRows)
        {
            while (d.DB_dr.Read())
            {
                appId = d.DB_dr["Platform_API001"].ToString().Trim();
            }
        }
        d.DataReader_Dispose();

        if (string.IsNullOrWhiteSpace(redirectUri))
            redirectUri = $"{Request.Url.Scheme}://{Request.Url.Authority}{ResolveUrl("DS_mode.aspx")}";
        //redirectUri = $"{Request.Url.Scheme}://{Request.Url.Authority}{ResolveUrl("login.aspx")}?zalo=callback&provider=zalo";


        if (string.IsNullOrWhiteSpace(appId))
        {
            var mock = $"{ResolveUrl("~/DS_mode.aspx")}?zalo=callback&provider=zalo&code=mock_code&state={HttpUtility.UrlEncode(state)}";
            Response.Redirect(mock, false);
            HttpContext.Current.ApplicationInstance.CompleteRequest();
            return;
        }

        var authorizeUrl = "https://oauth.zaloapp.com/v4/permission"
            + "?app_id=" + HttpUtility.UrlEncode(appId)
            + "&redirect_uri=" + HttpUtility.UrlEncode(redirectUri)
            + "&state=" + HttpUtility.UrlEncode(state);

        Response.Redirect(authorizeUrl, false);
        HttpContext.Current.ApplicationInstance.CompleteRequest();
    }

    /// <summary>
    /// Xử lý callback từ Zalo:
    /// </summary>
    private void HandleZaloCallback()
    {
        
        var code = Request.QueryString["code"];
        if (string.IsNullOrWhiteSpace(code))
        {
            ShowErrorAlert("Không nhận được code từ Zalo.");
            return;
        }

        ZaloTokenResponse token = null;

        try
        {
            token = ExchangeCodeForToken(code);
        }
        catch (WebException wex)
        {
            string err = "";
            try
            {
                using (var er = wex.Response?.GetResponseStream())
                using (var sr = new StreamReader(er))
                    err = sr.ReadToEnd();
            }
            catch { }

            ShowErrorAlert("Lỗi đổi token: " + err);
            return;
        }
        catch (Exception ex)
        {
            ShowErrorAlert("Lỗi đổi token: " + ex.Message);
            return;
        }

        if (token == null)
        {
            ShowErrorAlert("Token response = null");
            return;
        }

        if (!string.IsNullOrWhiteSpace(token.error) || !string.IsNullOrWhiteSpace(token.error_description))
        {
            ShowErrorAlert("Zalo trả lỗi: " + token.error + " - " + token.error_description);
            return;
        }

        if (string.IsNullOrWhiteSpace(token.access_token))
        {
            ShowErrorAlert("Không có access_token trong response.");
            return;
        }

        var profile = GetZaloProfile(token.access_token);
        if (profile == null || string.IsNullOrWhiteSpace(profile.id))
        {
            ShowErrorAlert("Không lấy được Zalo ID.");
            return;
        }


        // 3) Trường hợp thật (bước 3.x): đổi code→token, lấy profile, map user, set phiên
        try
        {
            var zaloId = profile.id; // đã có từ GetZaloProfile
            var name = profile.name;

            // lưu tạm zaloid vào session
            Session["PendingZaloId"] = zaloId;
            Session["ZaloName"] = name;

            var baseurl = ConfigurationManager.AppSettings["BasePublicUrl"] ?? "";


            // khi nhận callback tiếp tục lấy mode này truyền vào redirect
            mode = Request.QueryString["mode"];
            if (mode=="newdata")
            {
                // nếu cần giữ account
                string redirectUrl = "DS_mode.aspx?mode=newdata";
                string redirect = baseurl + redirectUrl;

                Response.Redirect(redirect, false);

                //Response.Redirect(redirectUrl, false);
                HttpContext.Current.ApplicationInstance.CompleteRequest();
                return;
            }
            else
            {
                // nếu cần giữ account
                string redirectUrl = "DS_mode.aspx";

                string redirect = baseurl + redirectUrl;

                Response.Redirect(redirect, false);
                //Response.Redirect(redirectUrl, false);
                HttpContext.Current.ApplicationInstance.CompleteRequest();
                return;
            }

            //string internalUserId = CheckExistData(zaloId); // kiểm tra xem tài xế này có data trong DB chưa
            ////string companyname = null;

            //// Nếu tài xế đã add zalo thì fill thông tin tương ứng
            //if (!string.IsNullOrEmpty(internalUserId))
            //{

            //    // lưu tạm zaloid vào session
            //    Session["PendingZaloId"] = zaloId;
            //    Session["ZaloName"] = name;


            //    // nếu cần giữ account
            //    string redirectUrl = "DS_mode.aspx";

            //    Response.Redirect(redirectUrl, false);
            //    HttpContext.Current.ApplicationInstance.CompleteRequest();
            //    return;

            //}
            //// Nếu tài xế add thông tin lần đầu
            //else
            //{
            //    //hidZaloID.Value = zaloId; // truyền zaloid ra hiden bên view
            //    //Response.Write(zaloId);
            //    //txtDeliveryID.Text = GenerateDailyCode_ByMax();

            //    // lưu tạm zaloid vào session
            //    Session["PendingZaloId"] = zaloId;
            //    Session["ZaloName"] = name;


            //    // nếu cần giữ account
            //    string redirectUrl = "DS_mode.aspx";

            //    Response.Redirect(redirectUrl, false);
            //    HttpContext.Current.ApplicationInstance.CompleteRequest();
            //    return;

            //}


        }
        catch (WebException wex)
        {
            string err = "";
            try
            {
                using (var er = wex.Response?.GetResponseStream())
                using (var sr = new StreamReader(er))
                    err = sr.ReadToEnd();
            }
            catch { /* ignore */ }

            WriteSimpleHtml("交換 Token 發生錯誤：" + HttpUtility.HtmlEncode(wex.Message + " " + err));
            return;
        }
        catch (Exception ex)
        {
            if (ex is ThreadAbortException)
            {
                throw; // Ném lỗi ra ngoài để dừng trang web đúng cách
            }
            // ---------------------
            ShowErrorAlert(ex.Message);
        }


    }

    /// <summary>
    /// Gửi trang HTML đơn giản hiển thị thông điệp; tùy chọn autoClose để đóng popup
    /// và reload opener khi cần (phục vụ flow popup OAuth).
    /// </summary>
    private void WriteSimpleHtml(string message, bool autoClose = false)
    {
        Response.Clear();
        Response.ContentType = "text/html; charset=utf-8";
        var autoCloseScript = autoClose
            ? @"<script>(function(){try{ if(window.opener && !window.opener.closed){ window.opener.location.reload(); } window.close(); }catch(e){} })();</script>"
            : "";
        var html = $@"<!DOCTYPE html>
            <html><head><meta charset='utf-8'><meta name='viewport' content='width=device-width,initial-scale=1'><title>Zalo OAuth</title></head>
            <body style='font-family:system-ui,Segoe UI,Roboto,Arial; padding:16px;'>{HttpUtility.HtmlEncode(message)}{autoCloseScript}</body></html>";
        Response.Write(html);
        Response.Flush();

        // ✨ Quan trọng: KHÔNG gọi Response.End()
        HttpContext.Current.ApplicationInstance.CompleteRequest();
    }


    /// <summary>
    /// Hàm này giúp bắn script JavaScript từ Server xuống Client an toàn
    /// </summary>
    private void ShowErrorAlert(string message)
    {
        // 1. Lấy ngôn ngữ từ Cookie
        string lang = GetLangFromCookie();
        string title = "";

        // 2. Định nghĩa tiêu đề theo ngôn ngữ
        switch (lang)
        {
            case "zh":
                title = "Zalo 登入 실패"; // Hoặc "Zalo 登入失敗"
                break;
            case "vi":
                title = "Đăng nhập Zalo thất bại";
                break;
            case "en":
            default:
                title = "Zalo Login Failed";
                break;
        }

        // 3. Xử lý chuỗi an toàn cho JavaScript
        string safeTitle = HttpUtility.JavaScriptStringEncode(title);
        string safeMsg = HttpUtility.JavaScriptStringEncode(message);

        // 4. Bắn Script Alert
        string script = $@"
        console.error('{safeTitle}:', '{safeMsg}');
        alert('{safeTitle}: \n{safeMsg}');
    "; // window.location = 'login.aspx';

        // 2. Chèn script vào trang web để chạy khi tải xong
        ClientScript.RegisterStartupScript(this.GetType(), "ZaloError", script, true);
    }


    /// <summary>
    /// Model phản hồi đổi token từ Zalo (access_token, refresh_token, expires_in, lỗi…).
    /// </summary>
    private class ZaloTokenResponse
    {
        public string access_token { get; set; }
        public string refresh_token { get; set; }
        public int expires_in { get; set; }
        public string token_type { get; set; }
        public string error { get; set; }
        public string error_description { get; set; }
    }

    /// <summary>
    /// Gọi /v4/access_token để đổi authorization code lấy access_token.
    /// Lưu ý: app_secret truyền qua header "secret_key" theo yêu cầu Zalo.
    /// </summary>
    private ZaloTokenResponse ExchangeCodeForToken(string code)
    {
        var redirectUri = ConfigurationManager.AppSettings["Zalo:DriverUri"] ?? "";
        //var redirectUri = "https://fe0f-2402-800-6388-858a-38f0-1826-f1b7-210f.ngrok-free.app/DS_mode.aspx?zalo=callback";

        var appId = "";
        var appSecret = "";

        // Get Key from database
        string sql = @"SELECT Platform_API001, Platform_API002 
           FROM tk_Platform
           WHERE Platform_Code = 'THR_ZAL'";

        DB_Action d = new DB_Action();
        d.SQL_command = sql;
        d.Paramet_cm.Clear();
        d.DB_dr = d.DataReaderDB_parameters(d.SQL_command, d.Paramet_cm);
        if (d.DB_dr.HasRows)
        {
            while (d.DB_dr.Read())
            {
                appId = d.DB_dr["Platform_API001"].ToString().Trim();
                appSecret = d.DB_dr["Platform_API002"].ToString().Trim();
            }
        }
        d.DataReader_Dispose();

        if (string.IsNullOrWhiteSpace(appId))
            throw new Exception("appId rỗng");

        if (string.IsNullOrWhiteSpace(appSecret))
            throw new Exception("appSecret rỗng");

        var tokenUrl = "https://oauth.zaloapp.com/v4/access_token";

        // Body x-www-form-urlencoded: KHÔNG gửi app_secret ở đây
        var form = $"app_id={HttpUtility.UrlEncode(appId)}" +
                   $"&code={HttpUtility.UrlEncode(code)}" +
                   $"&redirect_uri={HttpUtility.UrlEncode(redirectUri)}" +
                   $"&grant_type=authorization_code";

        var req = (HttpWebRequest)WebRequest.Create(tokenUrl);
        req.Method = "POST";
        req.ContentType = "application/x-www-form-urlencoded";

        // 🔑 Gửi secret qua HEADER theo yêu cầu mới
        if (!string.IsNullOrEmpty(appSecret))
            req.Headers["secret_key"] = appSecret;

        // Ghi dữ liệu (biến form) vào luồng gửi đi
        using (var sw = new StreamWriter(req.GetRequestStream()))
            sw.Write(form);

        // Nhận phản hồi từ Zalo
        using (var resp = (HttpWebResponse)req.GetResponse())
        using (var sr = new StreamReader(resp.GetResponseStream()))
        {
            var json = sr.ReadToEnd(); // Đọc kết quả JSON trả về
            var serializer = new JavaScriptSerializer();
            // Biến JSON thành Object C# (ZaloTokenResponse) để dùng
            return serializer.Deserialize<ZaloTokenResponse>(json);
        }
    }



    /// <summary>
    /// Model hồ sơ người dùng Zalo (rút gọn): id, name.
    /// </summary>
    private class ZaloProfile
    {
        public string id { get; set; }
        public string name { get; set; }
    }

    /// <summary>
    /// Model lỗi Zalo (để debug khi gọi API thất bại).
    /// </summary>
    private class ZaloError
    {
        public int error { get; set; }
        public string message { get; set; }
    }

    /// <summary>
    /// Gọi Graph API /v2.0/me?fields=id,name bằng access_token để lấy hồ sơ người dùng.
    /// Có xử lý parse lỗi để tiện debug trong môi trường dev.
    /// </summary>
    private ZaloProfile GetZaloProfile(string accessToken)
    {

        // 1. SỬA URL: Xóa đoạn "&access_token=..." đi, chỉ để lại các fields cần lấy
        var url = "https://graph.zalo.me/v2.0/me?fields=id,name";

        var req = (HttpWebRequest)WebRequest.Create(url);
        req.Method = "GET";
        //req.UserAgent = "Mozilla/5.0 (Windows NT 10.0; Win64; x64)";

        // 2. THÊM DÒNG NÀY: Gửi token qua Header theo yêu cầu mới của Zalo
        req.Headers.Add("access_token", accessToken);

        try
        {
            using (var resp = (HttpWebResponse)req.GetResponse())
            using (var sr = new StreamReader(resp.GetResponseStream()))
            {
                var json = sr.ReadToEnd();
                var serializer = new JavaScriptSerializer();

                // 1. Parse JSON để kiểm tra lỗi
                // Chúng ta deserialize thử về dạng ZaloError để xem có mã lỗi không
                ZaloError errObj = null;
                try
                {
                    errObj = serializer.Deserialize<ZaloError>(json);
                }
                catch { /* Bỏ qua nếu json không phải dạng lỗi */ }

                // 2. Logic kiểm tra lỗi CHUẨN:
                // Chỉ ném lỗi nếu object tồn tại VÀ mã lỗi KHÁC 0
                if (errObj != null && errObj.error != 0)
                {
                    string finalMsg = errObj.message;

                    // Dịch lỗi IP -501 sang tiếng địa phương
                    if (errObj.error == -501)
                    {
                        string lang = GetLangFromCookie();
                        if (lang == "vi") finalMsg = "Thông tin cá nhân bị hạn chế do địa chỉ IP nằm ngoài Việt Nam.";
                        else if (lang == "zh") finalMsg = "由於 IP 地址不在越南境内，個人信息受限。";
                    }

                    // Ném lỗi ra ngoài
                    throw new Exception(finalMsg);
                }

                // 3. Nếu error = 0 hoặc không có error -> Thành công -> Parse Profile
                return serializer.Deserialize<ZaloProfile>(json);
            }
        }
        catch (WebException wex)
        {
            // Debug nhẹ: đọc nội dung lỗi từ Zalo (nếu có)
            // Xử lý lỗi mạng/HTTP
            string responseText = "";
            if (wex.Response != null)
            {
                using (var errSr = new StreamReader(wex.Response.GetResponseStream()))
                {
                    // Đọc lỗi trả về từ Zalo
                    string errJson = errSr.ReadToEnd();
                    try
                    {
                        // Cố gắng lấy message sạch từ JSON lỗi
                        var serializer = new JavaScriptSerializer();
                        var errObj = serializer.Deserialize<ZaloError>(errJson);
                        if (errObj != null && !string.IsNullOrEmpty(errObj.message))
                        {
                            responseText = errObj.message;
                        }
                        else
                        {
                            responseText = errJson;
                        }
                    }
                    catch
                    {
                        responseText = errJson; // Nếu parse lỗi thì đành lấy text gốc
                    }
                }
            }
            // Ném lỗi sạch ra ngoài
            throw new Exception(responseText);
        }
        catch (Exception ex)
        {
            throw;
        }
    }



    /// <summary>
    /// Tìm ID người dùng nội bộ đã liên kết MXH:
    /// - Bảng dk_AccountSocial theo (AppPlatform, UserIdOnPlatform[, AppId]) và Status=1.
    /// Trả về AccountSocial_UserID (string) nếu có; null nếu chưa liên kết.
    /// </summary>
    private string CheckExistData(string driverzaloid)
    {
        // Nếu bạn không muốn lọc theo AppId, truyền "" ở providerAppId
        string sql = @"
        SELECT TOP (1) DSDriver_DriverZaloID
        FROM dbo.dk_DSDriver
        WHERE DSDriver_DriverZaloID = @DSDriver_DriverZaloID
        ORDER BY DSDriver_ID DESC;";

        DB_Action d = new DB_Action();
        d.SQL_command = sql;
        d.Paramet_cm.Clear();
        //d.Paramet_cm.Add("@DSDriver_DriverZaloID", (userid ?? "").ToLower());   // string
        d.Paramet_cm.Add("@DSDriver_DriverZaloID", (driverzaloid).ToLower());   // string



        d.DB_dr = d.DataReaderDB_parameters(d.SQL_command, d.Paramet_cm);
        try
        {
            if (d.DB_dr.HasRows && d.DB_dr.Read())
            {
                return d.DB_dr["DSDriver_DriverZaloID"] as string;
            }
            return null;
        }
        finally
        {
            d.DataReader_Dispose();
        }
    }


    #endregion



    // Submit button click
    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        string lang =
                Request.Cookies["lang"]?.Value
                ?? "en";


        if (mode == "newdata")
        {
            // Check empty fields -- Validate
            if (string.IsNullOrWhiteSpace(txtCompany.Text) && string.IsNullOrWhiteSpace(txtDrivername.Text)
                && string.IsNullOrWhiteSpace(txtDriverID.Text) && string.IsNullOrWhiteSpace(txtPhone.Text) && string.IsNullOrWhiteSpace(txtVehicleNumber.Text))
            {

                string null_value;
                switch (lang)
                {
                    case "zh":
                        null_value = "請填寫所有資訊!";
                        break;
                    case "vi":
                        null_value = "Vui lòng điền đầy đủ thông tin!";
                        break;
                    default:
                        null_value = "Please fill in all the information!";
                        break;
                }
                tools.HtmEnd(null_value, 1, ""); return;
            }

            string zaloid = hidZaloID.Value;

            //Response.Write(zaloid);
            //return;

            // Nếu người dùng có chọn login zalo
            if (!string.IsNullOrEmpty(zaloid))
            {
                string internalUserId = CheckExistData(zaloid); // kiểm tra xem tài xế này có data trong DB chưa
                // nếu chưa có
                if (string.IsNullOrEmpty(internalUserId))
                {
                    //insert vào dk_DSDriver 
                    InsertDriverByZalo(zaloid); // gọi hàm để insert vào dk_DSDriver

                    string txtsuccess;
                    switch (lang)
                    {
                        case "zh":
                            txtsuccess = "已成功註冊！";
                            break;
                        case "vi":
                            txtsuccess = "Đã đăng ký thông tin thành công!";
                            break;
                        default:
                            txtsuccess = "Your information has been successfully registered!";
                            break;
                    }

                    tools.HtmEnd(txtsuccess, 2,"");
                }
                // nếu đã có thì 
                else
                {
                    string txtalert;
                    switch (lang)
                    {
                        case "zh":
                            txtalert = "此 Zalo 帳號已連結！";
                            break;
                        case "vi":
                            txtalert = "Tài khoản Zalo này đã được liên kết!";
                            break;
                        default:
                            txtalert = "This Zalo account has been linked!";
                            break;
                    }

                    tools.HtmEnd(txtalert, 2, "");
                    // thêm code cập nhật thông tin nếu cần
                    //tools.HtmEnd("", 2, "");
                }
            }
            // nếu người dùng ko chọn login zalo thì ..
            else
            {
                // lưu data mà ko cần zalo - nếu cần thiết
            }
        }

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
            
        }
        // Add mode
        else
        {
            //Response.Write("aloo");

            // Check empty fields -- Validate
            if (string.IsNullOrWhiteSpace(txtCompany.Text) && string.IsNullOrWhiteSpace(txtDrivername.Text)
                && string.IsNullOrWhiteSpace(txtDriverID.Text) && string.IsNullOrWhiteSpace(txtPhone.Text) && string.IsNullOrWhiteSpace(txtVehicleNumber.Text)
                && string.IsNullOrWhiteSpace(txtGoods.Text) && string.IsNullOrWhiteSpace(txtOtherPerson.Text))
            {

                string null_value;
                switch (lang)
                {
                    case "zh":
                        null_value = "請填寫所有資訊!";
                        break;
                    case "vi":
                        null_value = "Vui lòng điền đầy đủ thông tin!";
                        break;
                    default:
                        null_value = "Please fill in all the information!";
                        break;
                }
                tools.HtmEnd(null_value, 1, ""); return;
            }

            string zaloid = hidZaloID.Value;

            //Response.Write(zaloid);
            //return;

            // Nếu người dùng có chọn login zalo
            if (!string.IsNullOrEmpty(zaloid))
            {
                string internalUserId = CheckExistData(zaloid); // kiểm tra xem tài xế này có data trong DB chưa
                // nếu chưa có
                if (string.IsNullOrEmpty(internalUserId))
                {
                    //insert vào dk_DSDriver rồi insert tiếp dk_DS
                    InsertDriverByZalo(zaloid); // gọi hàm để insert vào dk_DSDriver

                    // sau đó thì insert vào dk_DS
                    string resID = AddNew(); 

                    if (!string.IsNullOrEmpty(resID))
                    {
                        //Response.Write("aloo" + newCode);
                        // Send bookingID  to client -> show in modal
                        string configured = ConfigurationManager.AppSettings["BasePublicUrl"];
                        string absDetailUrl = new Uri(Request.Url, ResolveUrl(configured + "/DS_info.aspx?id=" + resID)).ToString();
                        hidDeliveryID.Value = resID;
                        hidDetailUrl.Value = absDetailUrl; // use for qr code link

                        ScriptManager.RegisterStartupScript(this, GetType(), "showSuccess", "showSuccessModal();", true);

                    }

                }
                // nếu đã có thì chỉ insert vào dk_DS
                else
                {
                    string resID = AddNew(); // call insert and get DS_ID as string 

                    if (!string.IsNullOrEmpty(resID))
                    {
                        //Response.Write("aloo" + newCode);
                        // Send bookingID  to client -> show in modal
                        string configured = ConfigurationManager.AppSettings["BasePublicUrl"];
                        string absDetailUrl = new Uri(Request.Url, ResolveUrl(configured + "/DS_info.aspx?id=" + resID)).ToString();
                        hidDeliveryID.Value = resID;
                        hidDetailUrl.Value = absDetailUrl; // use for qr code link

                        ScriptManager.RegisterStartupScript(this, GetType(), "showSuccess", "showSuccessModal();", true);

                    }
                }
            }
            // nếu người dùng ko chọn login zalo thì ..
            else
            {
                string resID = AddNew(); // call insert and get DS_ID as string 

                if (!string.IsNullOrEmpty(resID))
                {
                    //Response.Write("aloo" + newCode);
                    // Send bookingID  to client -> show in modal
                    string configured = ConfigurationManager.AppSettings["BasePublicUrl"];
                    string absDetailUrl = new Uri(Request.Url, ResolveUrl(configured + "/DS_info.aspx?id=" + resID)).ToString();
                    hidDeliveryID.Value = resID;
                    hidDetailUrl.Value = absDetailUrl; // use for qr code link

                    ScriptManager.RegisterStartupScript(this, GetType(), "showSuccess", "showSuccessModal();", true);

                }
            }

           
        }

        
    }





}


