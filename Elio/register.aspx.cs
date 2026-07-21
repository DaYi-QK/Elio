//using OlympusProject.App_Code;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Net;
using System.Security.Principal;
using System.Text;
using System.Web;
using System.Web.Script.Serialization; // có sẵn trong .NET Framework
using System.Web.UI;
using System.Web.UI.WebControls;


public partial class register : System.Web.UI.Page
{
    tool tools = new tool();
    Set_Cookies setCookies = new Set_Cookies();

    protected void Page_Load(object sender, EventArgs e)
    {

        // ✅ 1) Bắt callback Zalo trên cùng trang này
        if (string.Equals(Request.QueryString["zalo"], "callback", StringComparison.OrdinalIgnoreCase))
        {
            HandleZaloCallback(); // đã viết ở bước 2.2 (kiểm tra state + lưu code vào Session)
            return;
        }

        // ✅ 2) Điểm tiếp tục sau khi đã lưu code (làm sạch URL)
        if (string.Equals(Request.QueryString["zalo"], "continue", StringComparison.OrdinalIgnoreCase))
        {
            var code = Session["zalo_auth_code"] as string;
            if (string.IsNullOrEmpty(code))
            {
                tools.HtmEnd("Missing auth code. Please try again.", 1, "register.aspx");
                return;
            }

            try
            {
                var token = ExchangeCodeForToken(code);
                Session["zalo_access_token"] = token.access_token;
                Session["zalo_token_expires_in"] = token.expires_in;
                Session["zalo_refresh_token"] = token.refresh_token;
                Session.Remove("zalo_auth_code");

                // ⛳️ Không hiện alert nữa
                Response.Redirect("register.aspx?zalo=profile", endResponse: true);
                return;
            }
            catch (Exception ex)
            {
                tools.HtmEnd("Get token failed: " + Server.HtmlEncode(ex.Message), 1, "register.aspx");
                return;
            }
        }


        if (string.Equals(Request.QueryString["zalo"], "profile", StringComparison.OrdinalIgnoreCase))
        {
            var accessToken = Session["zalo_access_token"] as string;
            if (string.IsNullOrEmpty(accessToken))
            {
                tools.HtmEnd("Missing access token. Please start again.", 1, "register.aspx");
                return;
            }

            try
            {
                var prof = GetZaloProfile(accessToken);
                Session["zalo_user_id"] = prof.id;
                Session["zalo_name"] = prof.name;
                Session["zalo_avatar"] = prof.picture as string;

                // 🔎 BẮT TRÙNG NGAY SAU KHI QUÉT MÃ
                DB_Action dFind = new DB_Action();
                dFind.SQL_command = @"SELECT TOP 1 AccountSocial_UserID
                              FROM dbo.dk_AccountSocial WITH (NOLOCK)
                              WHERE AccountSocial_AppPlatform='zalo'
                                AND AccountSocial_UserIdOnPlatform=@ZUID
                                AND AccountSocial_Status=1";
                dFind.Paramet_cm.Clear();
                dFind.Paramet_cm.Add("@ZUID", prof.id);
                dFind.DB_dr = dFind.DataReaderDB_parameters(dFind.SQL_command, dFind.Paramet_cm);

                bool existed = dFind.DB_dr.HasRows;
                dFind.DataReader_Dispose();

                if (existed)
                {
                    // dọn session tạm
                    Session.Remove("zalo_access_token");
                    Session.Remove("zalo_token_expires_in");
                    Session.Remove("zalo_refresh_token");
                    Session.Remove("zalo_user_id");
                    Session.Remove("zalo_name");
                    Session.Remove("zalo_avatar");

                    // ✅ Chỉ hiện 1 alert: already linked
                    //string msg = "This Zalo is already linked. Please log in with Zalo.";

                    // i18n theo cookie
                    string lang = GetLangFromCookie();
                    string msgAlready;
                    switch (lang)
                    {
                        case "zh":
                            msgAlready = "此 Zalo 已綁定帳號，請直接以 Zalo 登入。";
                            break;
                        case "en":
                        default:
                            msgAlready = "This Zalo is already linked. Please log in with Zalo.";
                            break;
                    }
                    tools.HtmEnd(msgAlready, 2, "login.aspx?via=zalo&exists=1");
                    //tools.HtmEnd(msg, 2, "login.aspx?via=zalo&exists=1");
                    return;
                }

                // ❇️ Chưa có → đi tạo trong ?zalo=provision (không alert trung gian)
                Response.Redirect("register.aspx?zalo=provision", endResponse: true);
                return;
            }
            catch (Exception ex)
            {
                tools.HtmEnd("Get profile failed: " + Server.HtmlEncode(ex.Message), 1, "register.aspx");
                return;
            }
        }


        if (string.Equals(Request.QueryString["zalo"], "provision", StringComparison.OrdinalIgnoreCase))
        {
            string lang = GetLangFromCookie();

            var zaloUserId = Session["zalo_user_id"] as string;
            var zaloName = Session["zalo_name"] as string;
            var zaloAvatar = Session["zalo_avatar"] as string;
            string appId = ConfigurationManager.AppSettings["Zalo:AppId"];

            if (string.IsNullOrEmpty(zaloUserId))
            {
                tools.HtmEnd("Missing Zalo profile. Please start again.", 1, "register.aspx");
                return;
            }

            try
            {
                var result = ProvisionZaloAccount(zaloUserId, zaloName, zaloAvatar, appId);
                //bool createdNew = result.createdNew;
                //string acc = result.acc;

                // dọn session tạm
                Session.Remove("zalo_access_token");
                Session.Remove("zalo_token_expires_in");
                Session.Remove("zalo_refresh_token");
                Session.Remove("zalo_user_id");
                Session.Remove("zalo_name");
                Session.Remove("zalo_avatar");

                //string msg;
                //if (createdNew)
                //{
                //    msg = (lang == "zh") ? "註冊成功！" : "Registration successful!";
                //    tools.HtmEnd(msg, 2, "login.aspx?via=zalo&created=1");
                //}
                //else
                //{
                //    // đã có mapping → nhắn rõ để user hiểu
                //    msg = (lang == "zh") ? "此 Zalo 已綁定帳號，請直接以 Zalo 登入。"
                //                         : "This Zalo is already linked. Please log in with Zalo.";
                //    tools.HtmEnd(msg, 2, "login.aspx?via=zalo&exists=1");
                //}
                //return;

                string msgSuccess;
                switch (lang)
                {
                    case "zh":
                        msgSuccess = "註冊成功！";
                        break;
                    case "en":
                    default:
                        msgSuccess = "Registration successful!";
                        break;
                }

                tools.HtmEnd(msgSuccess, 2, "login.aspx?via=zalo&created=1");
                //string msg = (lang == "zh") ? "註冊成功！" : "Registration successful!";
                //tools.HtmEnd(msg, 2, "login.aspx?via=zalo&created=1");
                return;
            }
            catch (Exception ex)
            {
                tools.HtmEnd("Provision failed: " + Server.HtmlEncode(ex.Message), 1, "register.aspx");
                return;
            }
        }


        if (!IsPostBack)
        {
            HttpCookie cookies = Request.Cookies["RememberUser"];
            if (cookies != null && cookies.HasKeys)
            {
                Account.Text = cookies["Account"];
                //Remember.Checked = true;
            }

            //string loginBtn = Request.Form["btn_login"];
            //if (loginBtn == "login")
            //{
            //    Login();
            //}

            // nếu có query zalo=start → bắt đầu flow đăng ký qua Zalo
            var zalo = Request.QueryString["zalo"];
            var flow = Request.QueryString["flow"]; // optional
            if (!IsPostBack && string.Equals(zalo, "start", StringComparison.OrdinalIgnoreCase))
            {
                // flow bạn đang dùng là register
                StartZaloRegister();
                return; // đảm bảo không chạy tiếp trang
            }


        }

    }


    // [Crypto] Băm MD5 theo quy ước hệ thống (*{account}_{password}*) 
    public static string ToMD5(string str)
    {
        using (var cryptoMD5 = System.Security.Cryptography.MD5.Create())
        {
            //將字串編碼成 UTF8 位元組陣列
            var bytes = Encoding.UTF8.GetBytes(str);

            //取得雜湊值位元組陣列
            var hash = cryptoMD5.ComputeHash(bytes);

            //取得 MD5
            var md5 = BitConverter.ToString(hash)
              .Replace("-", String.Empty)
              .ToUpper();

            return md5;
        }
    }

    // [i18n] Lấy ngôn ngữ từ cookie "lang" (mặc định en)
    private string GetLangFromCookie()
    {
        HttpCookie cookie = Request.Cookies["lang"];
        return cookie != null ? cookie.Value : "en"; // mặc định en
    }

    // [Register (form thường)] Xử lý submit form đăng ký: validate → chèn BASUSD+BASUSR (TRAN) → chuyển login
    protected void btnRegister_Click(object sender, EventArgs e)
    {
        string lang = GetLangFromCookie();
        string msg;

        string account = (Account.Text ?? "").Trim();
        string pwd = (Password.Text ?? "").Trim();
        string cfm = (CfmPassword.Text ?? "").Trim();
        // Nếu bạn có textbox tên riêng: string userName = (UserName.Text ?? "").Trim();
        string userName = account; // fallback: dùng account làm tên hiển thị

        // 1) Validate
        if (string.IsNullOrWhiteSpace(account))
        {
            msg = (lang == "zh") ? "請輸入帳號。" : "Please enter account.";
            tools.HtmEnd(msg, 1, "register.aspx");
            return;
        }
        if (string.IsNullOrWhiteSpace(pwd) || string.IsNullOrWhiteSpace(cfm))
        {
            msg = (lang == "zh") ? "請輸入密碼與確認密碼。" : "Please enter password and confirm password.";
            tools.HtmEnd(msg, 1, "register.aspx");
            return;
        }
        if (!pwd.Equals(cfm))
        {
            msg = (lang == "zh") ? "兩次密碼輸入不一致。" : "Passwords do not match.";
            tools.HtmEnd(msg, 1, "register.aspx");
            return;
        }
        if (pwd.Length < 4)
        {
            msg = (lang == "zh") ? "密碼長度至少 6 碼。" : "Password must be at least 6 characters.";
            tools.HtmEnd(msg, 1, "register.aspx");
            return;
        }

        // 2) Hash theo đúng login
        string pwdHash = ToMD5("*" + account + "_" + pwd + "*");

        try
        {
            // 3) Kiểm tra trùng tài khoản (BASUSD.USD001)
            string checkSql = @"SELECT COUNT(1) AS Cnt FROM BASUSD WHERE USD001=@USD001";
            DB_Action dCheck = new DB_Action();
            dCheck.SQL_command = checkSql;
            dCheck.Paramet_cm.Clear();
            dCheck.Paramet_cm.Add("@USD001", account);
            dCheck.DB_dr = dCheck.DataReaderDB_parameters(dCheck.SQL_command, dCheck.Paramet_cm);

            int exists = 0;
            if (dCheck.DB_dr.HasRows && dCheck.DB_dr.Read())
            {
                exists = Convert.ToInt32(dCheck.DB_dr["Cnt"]);
            }
            dCheck.DataReader_Dispose();

            if (exists > 0)
            {
                msg = (lang == "zh") ? "此帳號已存在，請改用其它帳號。" : "Account already exists.";
                tools.HtmEnd(msg, 1, "register.aspx");
                return;
            }

            // 4) Đăng ký: chèn BASUSD + BASUSR trong 1 TRAN
            string insertSql = @"
BEGIN TRY
  BEGIN TRAN;
    INSERT INTO BASUSD (USD001) VALUES (@USD001);

    INSERT INTO BASUSR (USR001, USR011, USR002, USR004, USR901, USR903, USR904, USR350)
    VALUES (@USR001, @USD001, @USR002, @USR004,N'admin',N'admin',GETDATE(),'1');

    INSERT INTO dbo.dk_Permissions (Permissions_Title, Permissions_Cat, Permissions_MenuId, Permissions_Search,Permissions_Add,
                                    Permissions_Edit,Permissions_Del,Permissions_Table,Permissions_Review, Permissions_Upload,Permissions_Download)
        VALUES (@Permissions_Title, '2', '89', '1','0','0','0','0','0','0','0');

  COMMIT TRAN;
END TRY
BEGIN CATCH
  IF @@TRANCOUNT > 0 ROLLBACK TRAN;
  DECLARE @Err nvarchar(4000) = ERROR_MESSAGE();
  RAISERROR(@Err, 16, 1);
END CATCH;
";

            DB_Action dIns = new DB_Action();
            dIns.SQL_command = insertSql;
            dIns.Paramet_cm.Clear();
            dIns.Paramet_cm.Add("@USR001", account);   // <== THÊM DÒNG NÀY
            dIns.Paramet_cm.Add("@USD001", account);
            dIns.Paramet_cm.Add("@USR002", userName);
            dIns.Paramet_cm.Add("@USR004", pwdHash);
            dIns.Paramet_cm.Add("@Permissions_Title", account);



            // Tùy DB_Action của bạn: nếu có hàm ExecuteDB_parameters / ExecuteNonQuery tương tự thì dùng hàm đó.
            // Ví dụ:
            dIns.DataReaderDB_parameters(dIns.SQL_command, dIns.Paramet_cm);
            // Nếu class bạn chỉ có DataReaderDB_parameters, bạn vẫn có thể gọi cho batch không SELECT,
            // nhưng chuẩn nhất là dùng hàm ExecuteNonQuery tương ứng trong DB_Action của bạn.

            // 5) Xong: điều hướng về trang đăng nhập
            msg = (lang == "zh") ? "註冊成功！" : "Registration successful!";
            tools.HtmEnd(msg, 2, "login.aspx");
        }
        catch (Exception ex)
        {
            // Thông điệp lỗi an toàn người dùng
            string safe = Server.HtmlEncode(ex.Message);
            msg = (lang == "zh") ? ("系統發生錯誤，請稍後再試。錯誤：" + safe) : ("System error, please try again later. " + safe);
            tools.HtmEnd(msg, 1, "register.aspx");
        }
    }

    private void ShowError(string msg)
    {
        lblMessage.CssClass = "text-danger fw-bold d-block mb-3";
        lblMessage.Text = msg;
    }




    // đăng ký zalo

    #region đăng ký zalo
    // [Zalo OAuth v4 - Step 1] Bắt đầu flow ủy quyền đăng ký Zalo (redirect sang Zalo)
    // scope=profile, lưu state chống CSRF
    private void StartZaloRegister()
    {
        string appId = ConfigurationManager.AppSettings["Zalo:AppId"];
        // ✅ dùng key mới bạn vừa thêm
        string redirectUri = ConfigurationManager.AppSettings["Zalo:RedirectUriRegister"];

        if (string.IsNullOrWhiteSpace(appId) || string.IsNullOrWhiteSpace(redirectUri))
        {
            tools.HtmEnd("Zalo config missing (AppId/RedirectUriRegister).", 1, "register.aspx");
            return;
        }

        string state = Guid.NewGuid().ToString("N") + "_register";
        Session["oauth_state"] = state;

        string authorizeUrl =
            "https://oauth.zaloapp.com/v4/permission" +
            "?app_id=" + HttpUtility.UrlEncode(appId) +
            "&redirect_uri=" + HttpUtility.UrlEncode(redirectUri) +
            "&state=" + HttpUtility.UrlEncode(state) +
            "&scope=profile";   // <-- thêm dòng này

        Response.Redirect(authorizeUrl, endResponse: true);

        // 🔀 Phân nhánh theo thiết bị
        //        if (IsMobileRequest(Request))
        //        {
        //            Response.Clear();
        //            Response.ContentType = "text/html; charset=utf-8";

        //            // i18n rất ngắn dựa trên cookie
        //            var lang = GetLangFromCookie();
        //            string tip = lang == "zh"
        //                ? "若未自動開啟，請點擊下方按鈕於 Zalo 中繼續。"
        //                : "If it doesn't open automatically, tap the button to continue in Zalo.";

        //            Response.Write($@"
        //<!DOCTYPE html><html><head><meta charset='utf-8'>
        //<meta name='viewport' content='width=device-width,initial-scale=1'>
        //<title>Open Zalo</title>
        //</head><body style='font-family:system-ui,Segoe UI,Roboto,Arial;padding:20px;'>
        //  <p style='margin:0 0 12px 0;'>{HttpUtility.HtmlEncode(tip)}</p>
        //  <a href='{authorizeUrl}' target='_self'
        //     style='display:inline-block;padding:10px 14px;border:1px solid #ccc;border-radius:8px;text-decoration:none;'>
        //     Open in Zalo
        //  </a>
        //</body></html>");
        //            Response.Flush();
        //            HttpContext.Current.ApplicationInstance.CompleteRequest();
        //            return;
        //        }
        //        else
        //        {
        //            Response.Redirect(authorizeUrl, endResponse: true);
        //        }


    }

    // [Zalo OAuth v4 - Step 2] Nhận callback từ Zalo, kiểm tra state & code, lưu vào Session rồi điều hướng tiếp
    private void HandleZaloCallback()
    {
        // Zalo sẽ trả về các query: code, state, error, error_description (nếu có)
        string code = Request.QueryString["code"];
        string state = Request.QueryString["state"];
        string err = Request.QueryString["error"];
        string errDesc = Request.QueryString["error_description"];

        // 1) Nếu có lỗi từ Zalo
        if (!string.IsNullOrEmpty(err))
        {
            // bạn có thể log err/errDesc
            tools.HtmEnd("Zalo authorization failed: " + Server.HtmlEncode(errDesc ?? err), 1, "register.aspx");
            return;
        }

        // 2) Kiểm tra state (anti-CSRF)
        string stateInSession = Session["oauth_state"] as string;
        if (string.IsNullOrEmpty(state) || string.IsNullOrEmpty(stateInSession) || !string.Equals(state, stateInSession, StringComparison.Ordinal))
        {
            tools.HtmEnd("Invalid OAuth state. Please start again.", 1, "register.aspx");
            return;
        }

        // 3) Kiểm tra code
        if (string.IsNullOrEmpty(code))
        {
            tools.HtmEnd("Missing authorization code.", 1, "register.aspx");
            return;
        }

        // 4) Lưu tạm code & flow để bước sau dùng (đổi code → token)
        Session["zalo_auth_code"] = code;
        Session["zalo_flow"] = "register"; // vì ta đang đi flow register

        // 5) Dọn state để tránh reuse
        Session.Remove("oauth_state");

        // 6) Chuyển hướng nhẹ về chính trang này (clean URL) để chuẩn bị bước 2.3
        Response.Redirect("register.aspx?zalo=continue", endResponse: true);
    }


    // [Zalo OAuth v4 - Step 3] Đổi authorization code → access_token (gửi secret_key ở header)
    private sealed class ZaloTokenResponse
    {
        public string access_token { get; set; }
        public int? expires_in { get; set; }
        public string refresh_token { get; set; }
        public int? refresh_expires_in { get; set; }
        public string token_type { get; set; }
        public int? error { get; set; }
        public string error_description { get; set; }
    }

    private ZaloTokenResponse ExchangeCodeForToken(string code)
    {
        string appId = ConfigurationManager.AppSettings["Zalo:AppId"];
        string appSecret = ConfigurationManager.AppSettings["Zalo:AppSecret"];
        string redirectUri = ConfigurationManager.AppSettings["Zalo:RedirectUriRegister"];

        if (string.IsNullOrWhiteSpace(appId) || string.IsNullOrWhiteSpace(appSecret) || string.IsNullOrWhiteSpace(redirectUri))
            throw new InvalidOperationException("Zalo config missing (AppId/AppSecret/RedirectUriRegister).");

        var tokenUrl = "https://oauth.zaloapp.com/v4/access_token";

        // Body x-www-form-urlencoded: KHÔNG gửi app_secret ở đây
        var form = $"app_id={HttpUtility.UrlEncode(appId)}" +
                   $"&code={HttpUtility.UrlEncode(code)}" +
                   $"&redirect_uri={HttpUtility.UrlEncode(redirectUri)}" +
                   $"&grant_type=authorization_code";

        var req = (HttpWebRequest)WebRequest.Create(tokenUrl);
        req.Method = "POST";
        req.ContentType = "application/x-www-form-urlencoded";

        // 🔑 Gửi secret qua HEADER (chuẩn v4)
        req.Headers["secret_key"] = appSecret.Trim();

        using (var sw = new StreamWriter(req.GetRequestStream()))
            sw.Write(form);

        using (var resp = (HttpWebResponse)req.GetResponse())
        using (var sr = new StreamReader(resp.GetResponseStream()))
        {
            var json = sr.ReadToEnd();
            var js = new JavaScriptSerializer();
            var dto = js.Deserialize<ZaloTokenResponse>(json);

            if (dto == null)
                throw new Exception("Empty token response.");
            if (dto.error.HasValue && dto.error.Value != 0)
                throw new Exception("Token error: " + (dto.error_description ?? dto.error.ToString()));
            if (string.IsNullOrEmpty(dto.access_token))
                throw new Exception("Missing access_token.");

            return dto;
        }
    }


    // [Zalo Profile] Model phản hồi /me và helper trích avatar URL (nếu có)
    private sealed class ZaloProfileResponse
    {
        public string id { get; set; }      // zalo_user_id
        public string name { get; set; }    // có khi null nếu user không cấp quyền
        public object picture { get; set; } // Zalo có thể trả string/obj; ta sẽ trích URL linh hoạt
    }

    private string ExtractAvatarUrl(object picture)
    {
        if (picture == null) return null;

        // picture có thể là string hoặc object { data: { url: "..." } } tuỳ API/phiên bản
        // ta parse linh hoạt
        if (picture is string s) return s;

        try
        {
            var js = new JavaScriptSerializer();
            // serialize lại rồi đọc như dictionary
            var json = js.Serialize(picture);
            var any = js.Deserialize<Dictionary<string, object>>(json);

            // thử các đường thường gặp
            if (any.TryGetValue("data", out var dataObj))
            {
                var data = js.Deserialize<Dictionary<string, object>>(js.Serialize(dataObj));
                if (data.TryGetValue("url", out var urlObj)) return urlObj as string;
            }
            if (any.TryGetValue("url", out var url2)) return url2 as string;

            return null;
        }
        catch { return null; }
    }


    // [Zalo Profile] Gọi API /me (fields=id,name,picture) bằng access_token → trả profile
    private ZaloProfileResponse GetZaloProfile(string accessToken)
    {
        if (string.IsNullOrWhiteSpace(accessToken))
            throw new ArgumentException("access_token is required.");

        // truyền token qua query cho chắc (giống login)
        var meUrl = "https://graph.zalo.me/v2.0/me?fields=id,name,picture&access_token="
                    + HttpUtility.UrlEncode(accessToken);

        var req = (HttpWebRequest)WebRequest.Create(meUrl);
        req.Method = "GET";

        try
        {
            using (var resp = (HttpWebResponse)req.GetResponse())
            using (var sr = new StreamReader(resp.GetResponseStream()))
            {
                string json = sr.ReadToEnd();
                var js = new JavaScriptSerializer();
                var dto = js.Deserialize<ZaloProfileResponse>(json);
                if (dto == null || string.IsNullOrEmpty(dto.id))
                    throw new Exception("Cannot read Zalo profile.");
                dto.picture = ExtractAvatarUrl(dto.picture);
                return dto;
            }
        }
        catch (WebException wex)
        {
            string body = null;
            try
            {
                using (var er = wex.Response?.GetResponseStream())
                using (var sr = new StreamReader(er))
                    body = sr.ReadToEnd();
            }
            catch { }
            throw new Exception("Get /me error: " + (body ?? wex.Message));
        }
    }


    // [ID Utils] Chuyển số sang base36 (dùng cho generator ACC)
    private static string ToBase36(ulong value)
    {
        const string alphabet = "0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZ";
        if (value == 0) return "0";
        var sb = new StringBuilder(16);
        while (value > 0)
        {
            sb.Insert(0, alphabet[(int)(value % 36)]);
            value /= 36;
        }
        return sb.ToString();
    }

    // [ID Utils] Sinh mã account nội bộ 10 ký tự: 'Z' + 9 ký tự base36 (tránh trùng)
    private static string GenerateAccZ()
    {
        ulong ticks = (ulong)DateTime.UtcNow.Ticks;
        // 10 bit ngẫu nhiên để giảm va chạm
        ushort r;
        using (var rng = System.Security.Cryptography.RandomNumberGenerator.Create())
        {
            var b = new byte[2]; rng.GetBytes(b); r = BitConverter.ToUInt16(b, 0);
        }
        ulong x = (ticks << 10) ^ (ulong)(r & 0x03FF);

        string b36 = ToBase36(x).ToUpperInvariant();
        if (b36.Length > 9) b36 = b36.Substring(b36.Length - 9);
        else b36 = b36.PadLeft(9, '0');

        return "Z" + b36; // ví dụ: Z0000000AB
    }

    // [Security Utils] Sinh chuỗi ngẫu nhiên mạnh (dùng làm mật khẩu ẩn khi provision)
    private static string RandomStrongString(int len = 40)
    {
        const string chars = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789_-@#%&*!?";
        var bytes = new byte[len];
        using (var rng = System.Security.Cryptography.RandomNumberGenerator.Create()) rng.GetBytes(bytes);
        var sb = new StringBuilder(len);
        for (int i = 0; i < len; i++) sb.Append(chars[bytes[i] % chars.Length]);
        return sb.ToString();
    }


    // [Provision] Tạo tài khoản nội bộ từ Zalo profile:
    // - Nếu đã map trong dk_AccountSocial → trả về (acc, createdNew=false)
    // - Nếu chưa: sinh ACC → chèn BASUSD + BASUSR + dk_AccountSocial (TRAN) → (acc, true)
    private (string acc, bool createdNew) ProvisionZaloAccount(
        string zaloUserId, string displayNameOrNull, string avatarUrlOrNull, string appIdOrNull)
    {
        if (string.IsNullOrWhiteSpace(zaloUserId))
            throw new ArgumentException("zaloUserId is required.");

        // 1) Đã map chưa?
        DB_Action dFind = new DB_Action();
        dFind.SQL_command = @"SELECT TOP 1 AccountSocial_UserID 
                          FROM dbo.dk_AccountSocial WITH (NOLOCK)
                          WHERE AccountSocial_AppPlatform='zalo'
                            AND AccountSocial_UserIdOnPlatform=@ZUID
                            AND AccountSocial_Status=1";
        dFind.Paramet_cm.Clear();
        dFind.Paramet_cm.Add("@ZUID", zaloUserId);
        dFind.DB_dr = dFind.DataReaderDB_parameters(dFind.SQL_command, dFind.Paramet_cm);
        if (dFind.DB_dr.HasRows && dFind.DB_dr.Read())
        {
            string accFound = dFind.DB_dr["AccountSocial_UserID"].ToString();
            dFind.DataReader_Dispose();
            return (accFound, false); // ❗ đã tồn tại → createdNew=false
        }
        dFind.DataReader_Dispose();

        // 2) Sinh ACC (tránh trùng BASUSD) — giữ nguyên như bạn đang có
        string acc = null;
        for (int i = 0; i < 5; i++)
        {
            string candidate = GenerateAccZ();

            DB_Action dChk = new DB_Action();
            dChk.SQL_command = "SELECT 1 FROM dbo.BASUSD WITH (NOLOCK) WHERE USD001=@A";
            dChk.Paramet_cm.Clear();
            dChk.Paramet_cm.Add("@A", candidate);
            dChk.DB_dr = dChk.DataReaderDB_parameters(dChk.SQL_command, dChk.Paramet_cm);
            bool exists = dChk.DB_dr.HasRows;
            dChk.DataReader_Dispose();

            if (!exists) { acc = candidate; break; }
        }
        if (acc == null) throw new Exception("Cannot generate unique account code.");

        string usr002 = string.IsNullOrWhiteSpace(displayNameOrNull) ? acc : displayNameOrNull;
        string randomPwd = RandomStrongString(40);
        string usr004 = ToMD5($"*{acc}_{randomPwd}*");

        string sql = @"
BEGIN TRY
  BEGIN TRAN;

    INSERT INTO dbo.BASUSD (USD001) VALUES (@ACC);

    INSERT INTO dbo.BASUSR (USR001, USR011, USR002, USR004, USR901, USR903, USR904, USR350)
    VALUES (@ACC, @ACC, @USR002, @USR004, N'admin', N'admin', GETDATE(), '1');

    INSERT INTO dbo.dk_AccountSocial (
        AccountSocial_UserID,
        AccountSocial_AppPlatform,
        AccountSocial_AppId,
        AccountSocial_UserIdOnPlatform,
        AccountSocial_Status,
        AccountSocial_DisplayNameSnapshot,
        AccountSocial_AvatarUrlSnapshot
    ) VALUES (
        @ACC,
        N'zalo',
        NULLIF(@APPID, N''),
        @ZUID,
        1,
        NULLIF(@SNAP_NAME, N''),
        NULLIF(@SNAP_AVATAR, N'')
    );
    
    INSERT INTO dbo.dk_Permissions (Permissions_Title, Permissions_Cat, Permissions_MenuId, Permissions_Search,Permissions_Add,
                                    Permissions_Edit,Permissions_Del,Permissions_Table,Permissions_Review, Permissions_Upload,Permissions_Download)
        VALUES (@Permissions_Title, '2', '89', '1','0','0','0','0','0','0','0');


  COMMIT TRAN;
END TRY
BEGIN CATCH
  IF @@TRANCOUNT > 0 ROLLBACK TRAN;
  DECLARE @Err nvarchar(4000) = ERROR_MESSAGE();
  RAISERROR(@Err, 16, 1);
END CATCH;";

        DB_Action dIns = new DB_Action();
        dIns.SQL_command = sql;
        dIns.Paramet_cm.Clear();
        dIns.Paramet_cm.Add("@ACC", acc);
        dIns.Paramet_cm.Add("@USR002", usr002);
        dIns.Paramet_cm.Add("@USR004", usr004);
        dIns.Paramet_cm.Add("@APPID", appIdOrNull ?? "");
        dIns.Paramet_cm.Add("@ZUID", zaloUserId);
        dIns.Paramet_cm.Add("@SNAP_NAME", displayNameOrNull ?? "");
        dIns.Paramet_cm.Add("@SNAP_AVATAR", avatarUrlOrNull ?? "");
        dIns.Paramet_cm.Add("@Permissions_Title", acc);

        dIns.DataReaderDB_parameters(dIns.SQL_command, dIns.Paramet_cm);
        dIns.DataReader_Dispose();

        return (acc, true); // ❗ tạo mới → createdNew=true
    }



    // [Device Detection] Kiểm tra request đến từ trình duyệt di động hay không
    private static bool IsMobileRequest(HttpRequest request)
    {
        if (request == null) return false;

        // Ưu tiên cờ sẵn có của ASP.NET
        try { if (request.Browser != null && request.Browser.IsMobileDevice) return true; } catch { /* ignore */ }

        // Fallback theo User-Agent phổ biến
        string ua = (request.UserAgent ?? "").ToLowerInvariant();
        if (ua.Length == 0) return false;

        // Danh sách mẫu UA đơn giản, đủ dùng
        string[] markers =
        {
        "iphone","ipad","ipod","android","windows phone","iemobile","mobile",
        "blackberry","opera mini","opera mobi","silk","kindle","palm","symbian"
    };

        foreach (var m in markers)
            if (ua.Contains(m)) return true;

        return false;
    }
    #endregion



    //đăng ký zalo





}
