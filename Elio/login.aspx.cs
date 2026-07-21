//using OlympusProject.App_Code;
using QRCoder;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Configuration;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Net;
using System.Security.Principal;
using System.Text;
using System.Web;
using System.Web.Script.Serialization; // có sẵn trong .NET Framework
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Windows.Interop;


public partial class login : System.Web.UI.Page
{
    tool tools = new tool();
    Set_Cookies setCookies = new Set_Cookies();
    //private const string PLATFORM_ZALO = "zalo";

    // 1. Khai báo biến public để View có thể đọc được
    public string JsonActivePlatforms = "[]";

    /// <summary>
    /// Trang khởi động: điều phối các luồng (Zalo login init/callback, refresh, logout),
    /// chuyển HTTP→HTTPS, tự vào dashboard nếu đã signed-in, và xử lý PostBack nút login.
    /// </summary>
    protected void Page_Load(object sender, EventArgs e)
    {
        string favicon = ConfigurationManager.AppSettings["Company:Logo"];
        string appendStr = ConfigurationManager.AppSettings["appendStr"] ?? "";
        appendStr = appendStr.StartsWith("/") ? appendStr : "/" + appendStr;
        favicon_link.Attributes["href"] = appendStr + "images/" + favicon + "?v=" + favicon;
        // 2. Gọi hàm lấy cấu hình Tab ngay khi tải trang
        //JsonActivePlatforms = GetActivePlatforms();

        Load_LineQR();
        Load_ZaloQR();


        // login zalo
        var zaloAction = Request.QueryString["zalo"];
        if (!string.IsNullOrEmpty(zaloAction))
        {
            // Its accept all query like "LOGIN, login, Login"
            if (string.Equals(zaloAction, "login", StringComparison.OrdinalIgnoreCase))
            {
                HandleZaloLoginInit();
                return; // rất quan trọng
            }
            if (string.Equals(zaloAction, "callback", StringComparison.OrdinalIgnoreCase))
            {
                HandleZaloCallback();
                return; // rất quan trọng
            }
        }

        var authAction = Request.QueryString["auth"];
        if (!string.IsNullOrEmpty(authAction))
        {
            if (string.Equals(authAction, "refresh", StringComparison.OrdinalIgnoreCase))
            {
                // Nếu còn refresh token khớp Session → cấp lại access mới
                var r = Request.Cookies["AppRefresh"];
                if (r != null && (Session["AppRefreshToken"] as string) == r.Value)
                {
                    // phát hành lại access (giữ uid)
                    var uid = (Session["AppRefreshUid"] as string) ?? "unknown";
                    IssueAppSessionTokens(uid, accessMinutes: 15, refreshDays: REFRESH_DAYS_DEFAULT);
                    tools.HtmEnd("Refreshed", 1, "dashboard.aspx"); // hoặc Response.Redirect
                }
                else
                {
                    tools.HtmEnd("Refresh expired. Please login.", 1, "login.aspx");
                }
                return;
            }
            if (string.Equals(authAction, "logout", StringComparison.OrdinalIgnoreCase))
            {
                ClearAppSessionTokens();
                tools.HtmEnd("已登出", 1, "login.aspx");
                return;
            }
        }


        // (2) ⛔ Block auto-redirect when doing OAuth Zalo
        if (Request.QueryString["zalo"] == "login"
           || Request.QueryString["zalo"] == "callback")
        {
            return; // cho HandleZaloLoginInit() và HandleZaloCallback() xử lý
        }

        // Nếu muốn nhớ đăng nhập trên điện thoại và redirect trực tiếp vào notify_mobile
        // If device remerber account login will be redirect to page
        if (!IsPostBack && IsSignedIn())
        {
            Load_ZaloQR();


            string returnUrl = Request.QueryString["ReturnUrl"] ?? Session["OAuthReturnUrl"] as string;

            if (!string.IsNullOrEmpty(returnUrl))
            {
                if (!returnUrl.StartsWith("/"))
                    returnUrl = "/" + returnUrl;

                Response.Redirect(returnUrl);
                return;
            }

            string appRootPath = System.Configuration.ConfigurationManager.AppSettings["ApplicationRootPath"] ?? "/";
            string dashboardUrl = appRootPath.TrimEnd('/') + "/dashboard.aspx";
            string mobileUrl = appRootPath.TrimEnd('/') + "/Notify_mobile.aspx";

            Response.Redirect(IsMobileRequest() ? mobileUrl : dashboardUrl);
            return;
        }



        //login zalo

        if (!IsPostBack)
        {
            HttpCookie cookies = Request.Cookies["RememberUser"];
            if (cookies != null && cookies.HasKeys)
            {
                Account.Text = cookies["Account"];
                Remember.Checked = true;
            }
        }
        else // ✅ Đây mới là PostBack – dữ liệu nhập đã có
        {
            string loginBtn = Request.Form["btn_login"];
            if (loginBtn == "login")
            {
                Login(); // Gọi tại đúng thời điểm
            }
        }
    }




    /// <summary>
    /// Băm MD5 cho mật khẩu theo chuẩn hệ thống: "*{Account}_{Password}*" rồi MD5(UTF8).
    /// Dùng để so khớp với USR004 trong DB.
    /// </summary>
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




    /// <summary>
    /// Nhận diện request đến từ device di động hay không (nhiều tiêu chí).
    /// Chỉ dùng trong trang này, không phụ thuộc file khác.
    /// </summary>
    private bool IsMobileRequest()
    {
        // 1) Dựa trên ASP.NET Browser caps
        if (Request.Browser != null && Request.Browser.IsMobileDevice)
            return true;

        // 2) Một số header đặc thù cho mobile gateway
        if (!string.IsNullOrEmpty(Request.ServerVariables["HTTP_X_WAP_PROFILE"])) return true;
        if (!string.IsNullOrEmpty(Request.ServerVariables["HTTP_X_OPERAMINI_PHONE"])) return true;

        // 3) Fallback: soi chuỗi User-Agent
        var ua = (Request.UserAgent ?? string.Empty).ToLowerInvariant();
        string[] keywords = {
        "android","iphone","ipad","ipod","windows phone","iemobile",
        "blackberry","opera mini","mobile","mobi","silk"
    };
        return keywords.Any(k => ua.Contains(k));
    }


    /// <summary>
    /// Đăng nhập nội bộ bằng tài khoản/mật khẩu:
    /// - Đọc ngôn ngữ cookie để hiển thị thông báo đa ngữ
    /// - Kiểm tra thông tin trong BASUSR/BASUSD
    /// - Ghi cookie LoginUser/RememberUser
    /// - Phát hành AppAccess/AppRefresh (phiên website)
    /// - Điều hướng về dashboard.
    /// </summary>
    public void Login()
    {

        try
        {
            string lang = GetLangFromCookie();
            string msg = "";

            string account = Account.Text.ToString().Trim();
            //string passwordText = Request.Form["Password"];
            //string tr = Password.Text.ToString();


            var password = ToMD5("*" + account + "_" + Password.Text + "*");

            //Response.Write(account); // để biết chuỗi MD5 tạo ra có khớp không
            //Response.Write(Password.Text); // để biết chuỗi MD5 tạo ra có khớp không
            //Response.Write(password); // để biết chuỗi MD5 tạo ra có khớp không
            //
            //return;



            string d1_sql = "";
            d1_sql += @" SELECT USR002 FROM BASUSR 
                LEFT JOIN BASUSD ON BASUSD.USD001 = BASUSR.USR011
                WHERE USD001=@USD001 AND USR004=@USR004 AND USR010='F' AND USR351='T'";

            DB_Action d1 = new DB_Action();
            d1.SQL_command = d1_sql;
            d1.Paramet_cm.Clear();
            d1.Paramet_cm.Add("@USD001", account);
            d1.Paramet_cm.Add("@USR004", password);
            d1.DB_dr = d1.DataReaderDB_parameters(d1.SQL_command, d1.Paramet_cm);
            if (d1.DB_dr.HasRows)
            {
                while (d1.DB_dr.Read())
                {
                    string userName = d1.DB_dr["USR002"].ToString();

                    // === THAY THẾ đoạn setCookies.StoreInCookie("LoginUser", ...) bằng khối dưới ===
                    // Xoá cookie cũ nếu có (tránh trùng thuộc tính khác nhau)
                    if (Request.Cookies["LoginUser"] != null)
                    {
                        var old = new HttpCookie("LoginUser");
                        old.Expires = DateTime.UtcNow.AddDays(-1);
                        old.Path = "/";                // phải khớp Path để xoá triệt để
                        Response.Cookies.Add(old);
                    }

                    void ExpireLoginCookie(string path = "/", string domain = null)
                    {
                        var dead = new HttpCookie("LoginUser");
                        dead.Expires = DateTime.UtcNow.AddDays(-1);
                        dead.Path = path ?? "/";
                        if (!string.IsNullOrEmpty(domain)) dead.Domain = domain;
                        Response.Cookies.Add(dead);
                    }

                    // 1) Xoá mọi biến thể cũ
                    ExpireLoginCookie("/");                                 // root
                    ExpireLoginCookie(VirtualPathUtility.ToAbsolute("~/")); // app root (vd. /bpm/)

                    var ck = new HttpCookie("LoginUser");
                    ck.Values["Account"] = account;
                    ck.Values["Name"] = Convert.ToBase64String(Encoding.UTF8.GetBytes(userName ?? ""));

                    ck.Path = "/";                           // rất quan trọng để dùng cho toàn site
                    ck.HttpOnly = true;
                    ck.Secure = true;                          // yêu cầu HTTPS (ngrok OK)
                    //ck.SameSite = System.Web.SameSiteMode.None;  // để mở từ notification/A2HS không rớt phiên
                    ck.SameSite = System.Web.SameSiteMode.Lax; // đổi từ None → Lax
                    ck.Expires = DateTime.UtcNow.AddDays(30);   // cookie bền 30 ngày

                    // Nếu dùng subdomain cố định, mới set Domain. Với ngrok thì BỎ:
                    //  ck.Domain  = ".yourdomain.com";

                    if (Request.IsSecureConnection)
                    {
                        ck.Secure = true;
                        ck.SameSite = System.Web.SameSiteMode.None;
                    }
                    else
                    {
                        ck.Secure = false;
                        ck.SameSite = SameSiteMode.Lax;
                    }


                    Response.Cookies.Add(ck);
                    // === HẾT KHỐI THAY THẾ ===

                    // Giữ nguyên RememberUser nếu bạn muốn:
                    if (Remember.Checked)
                    {
                        setCookies.StoreInCookie("LoginUser",
                            new Dictionary<string, string> {
                                { "Account", account },
                                { "Name", Convert.ToBase64String(Encoding.UTF8.GetBytes(userName ?? "")) }
                            },
                            DateTime.Now.AddMonths(6));
                    }
                    else
                    {
                        setCookies.StoreInCookie("LoginUser", null, DateTime.Now.AddMonths(-1));
                    }

                    // Giữ nguyên các phần còn lại:
                    IssueAppSessionTokens(account, accessMinutes: 15, refreshDays: 30);

                    // Redirect như hiện tại (nhớ fix tên param ReturnUrl nếu bạn đã đổi ở AppStart)
                    string appRootPath = ConfigurationManager.AppSettings["ApplicationRootPath"] ?? "/";
                    string dashboardUrl = appRootPath.TrimEnd('/') + "dashboard.aspx";
                    string mobileUrl = appRootPath.TrimEnd('/') + "Notify_mobile.aspx";

                    //string returnUrl = Request.QueryString["ReturnUrl"] ?? Request.QueryString["returnUrl"];
                    //string redirectTo = !string.IsNullOrEmpty(returnUrl) && IsLocalUrl(returnUrl)
                    //                    ? returnUrl
                    //                    : (IsMobileRequest() ? mobileUrl : dashboardUrl);

                    string returnUrl = Request.QueryString["ReturnUrl"];
                    if (!string.IsNullOrEmpty(returnUrl))
                    {
                        // đảm bảo ReturnUrl luôn hợp lệ
                        if (!returnUrl.StartsWith("/"))
                            returnUrl = "/" + returnUrl;

                        tools.HtmEnd("Login Success!", 2, returnUrl);
                        return;
                    }


                    //string msg2 = (lang == "zh") ? "登入成功！" : "Login Success!";
                    string msg2;
                    switch (lang)
                    {
                        case "zh": msg2 = "登入成功！"; break;
                        case "en": msg2 = "Login success!"; break;
                        case "vi": msg2 = "Đăng nhập thành công!"; break;
                        default: msg2 = "Login success!"; break;
                    }
                    //tools.HtmEnd(msg2, 2, redirectTo);
                    // Không có ReturnUrl → dùng logic hiện tại
                    string redirectTo = IsMobileRequest() ? mobileUrl : dashboardUrl;
                    tools.HtmEnd(msg2, 2, redirectTo);
                }

            }
            else
            {
                //tools.HtmEnd("登入失敗！", 1, "login.aspx");
                //msg = (lang == "zh") ? "登入失敗！" : "Login Failed!";
                switch (lang)
                {
                    case "zh": msg = "登入失敗！"; break;
                    case "en": msg = "Login Failed!"; break;
                    case "vi": msg = "Đăng nhập thất bại!"; break;
                    default: msg = "Login Failed!"; break;
                }
                tools.HtmEnd(msg, 1, "login.aspx");
            }
            d1.DataReader_Dispose();
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    protected void btnLineLogin_Click(object sender, EventArgs e)
    {
        F_Line line = new F_Line();
        line.Load_LineInfo();

        string Link_st = "";
        Link_st = Link_st + "https://access.line.me/oauth2/v2.1/authorize?";
        Link_st = Link_st + "response_type=code&client_id=" + line.LineLogin_ChannelId;
        Link_st = Link_st + "&redirect_uri=" + line.LineLogin_CBAudNameCb;
        Link_st = Link_st + "&state=loginCB";
        Link_st = Link_st + "&bot_prompt=normal&scope=profile%20openid%20email";
        Response.Redirect(Link_st);
    }



    /// <summary>
    /// Hàm bảo mật để kiểm tra xem URL có phải là một URL nội bộ của website hay không.
    /// Vui lòng thêm hàm này vào bên dưới hàm Login() trong file login.aspx.cs.
    /// </summary>
    private bool IsLocalUrl(string url)
    {
        // Kiểm tra xem URL có rỗng không và nó có phải là một đường dẫn tương đối an toàn không
        // Ngăn chặn các cuộc tấn công chuyển hướng mở (Open Redirect Attacks)
        return !string.IsNullOrEmpty(url) &&
               (url.StartsWith("/") && !url.StartsWith("//") && !url.Contains("..")) ||
               (url.StartsWith("~/"));
    }



    /// <summary>
    /// Lấy mã ngôn ngữ từ cookie "lang". Mặc định "en" nếu không có.
    /// </summary>
    private string GetLangFromCookie()
    {
        HttpCookie cookie = Request.Cookies["lang"];
        return cookie != null ? cookie.Value : "en"; // mặc định en
    }


    //login zalo
    #region login zalo

    private string GetRedirectUrlAfterLogin(string returnUrl)
    {
        // lấy app root
        string appRootPath = ConfigurationManager.AppSettings["ApplicationRootPath"] ?? "/";
        string dashboardUrl = appRootPath.TrimEnd('/') + "dashboard.aspx";
        string mobileUrl = appRootPath.TrimEnd('/') + "Notify_mobile.aspx";

        // TH1: có ReturnUrl và hợp lệ
        if (!string.IsNullOrEmpty(returnUrl) && IsLocalUrl(returnUrl))
            return returnUrl;

        // bảo đảm là URL bắt đầu bằng /
        if (!returnUrl.StartsWith("/"))
            returnUrl = "/" + returnUrl;

        // TH2: không có ReturnUrl -> xét mobile hay desktop
        return IsMobileRequest() ? mobileUrl : dashboardUrl;
    }


    /// <summary>
    /// Bắt đầu luồng OAuth Zalo:
    /// - Lưu provider vào Session
    /// - Sinh state chống CSRF
    /// - Xây URL /permission (app_id, redirect_uri, state) và chuyển hướng.
    /// Nếu thiếu AppId thì mock callback để dev thử nhanh.
    /// </summary>
    private void HandleZaloLoginInit()
    {
        // === Cách 1: Dùng ReturnUrl truyền vào login ===
        //         var state = Guid.NewGuid().ToString("N");
        //         Session["ZaloOAuthState"] = state;

        //         // Lưu ReturnUrl (nếu có) để dùng sau khi callback
        //         var returnUrl = Request.QueryString["ReturnUrl"];
        // if (!string.IsNullOrEmpty(returnUrl))
        // {
        //     returnUrl = HttpUtility.UrlDecode(returnUrl);
        //     if (!returnUrl.StartsWith("/"))
        //         returnUrl = "/" + returnUrl;

        //     Session["OAuthReturnUrl"] = returnUrl;
        // }
        // === Cách 1: Dùng ReturnUrl truyền vào login ===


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

        //var appId = ConfigurationManager.AppSettings["Zalo:AppId"] ?? "";
        var redirectUri = ConfigurationManager.AppSettings["Zalo:RedirectUri"];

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
            redirectUri = $"{Request.Url.Scheme}://{Request.Url.Authority}{ResolveUrl("login.aspx")}";
        //redirectUri = $"{Request.Url.Scheme}://{Request.Url.Authority}{ResolveUrl("login.aspx")}?zalo=callback&provider=zalo";


        if (string.IsNullOrWhiteSpace(appId))
        {
            var mock = $"{ResolveUrl("~/login.aspx")}?zalo=callback&provider=zalo&code=mock_code&state={HttpUtility.UrlEncode(state)}";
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
    /// - Kiểm tra state
    /// - Đổi code → access_token (header secret_key)
    /// - Gọi /me lấy profile
    /// - Tra map tài khoản nội bộ (dk_AccountSocial)
    ///   • Nếu có: set cookie + phát hành phiên → dashboard
    ///   • Nếu chưa: alert đa ngữ và chuyển sang register liên kết.
    /// </summary>
    private void HandleZaloCallback()
    {
        var code = Request.QueryString["code"];

        //=== Cách 1: Dùng ReturnUrl truyền vào login ===
        //var state = Request.QueryString["state"];
        //var stateInSession = Session["ZaloOAuthState"] as string;

        //// 1) Kiểm tra state (ngăn CSRF / reload sai ngữ cảnh)
        //if (string.IsNullOrEmpty(state) || string.IsNullOrEmpty(stateInSession) ||
        //    !string.Equals(state, stateInSession, StringComparison.Ordinal))
        //{
        //    Response.StatusCode = 400;
        //    return;
        //}

        //=== Cách 1: Dùng ReturnUrl truyền vào login ===

        // === Cách 2: Mã hoá ReturnUrl trong state JSON ===
        string encodedState = Request.QueryString["state"];
        string stateJson = Encoding.UTF8.GetString(Convert.FromBase64String(encodedState));

        // Parse JSON -> Object
        var serializer = new JavaScriptSerializer();
        dynamic stateObj = serializer.Deserialize<dynamic>(stateJson);

        // Kiểm tra CSRF
        string stateId = stateObj["id"];
        string stateInSession = Session["ZaloOAuthState"] as string;

        // if State returned from Zalo not match the one in Session, reject the request
        if (stateId != stateInSession)
        {
            Response.StatusCode = 400;
            return;
        }

        // Lấy ReturnUrl
        string returnUrl = stateObj.ContainsKey("returnUrl") ? stateObj["returnUrl"] : null;
        // === Cách 2: Mã hoá ReturnUrl trong state JSON ===

        // 2) Mock: nếu chưa có AppId
        if (code == "mock_code")
        {
            Session["MockZaloLogin"] = true;

            // TẠM coi như userId = "zalo:mock" (bước 3.x sẽ map ID thật)
            IssueAppSessionTokens("zalo:mock", accessMinutes: 15, refreshDays: 30);

            WriteSimpleHtml("已模擬完成 Zalo 登入並建立網站登入狀態。此視窗將自動關閉…", autoClose: true);
            return;
        }

        // 3) Trường hợp thật (bước 3.x): đổi code→token, lấy profile, map user, set phiên
        try
        {
            var token = ExchangeCodeForToken(code);

            if (!string.IsNullOrEmpty(token?.error))
            {
                WriteSimpleHtml($"交換 Token 失敗：{HttpUtility.HtmlEncode(token.error)} - {HttpUtility.HtmlEncode(token.error_description)}");
                return;
            }
            if (string.IsNullOrEmpty(token?.access_token))
            {
                WriteSimpleHtml("交換 Token 失敗：không nhận được access_token.");
                return;
            }

            // LƯU TẠM vào Session để bước 3.3.2 dùng lấy profile
            Session["ZaloAccessToken_V4"] = token.access_token;
            Session["ZaloRefreshToken_V4"] = token.refresh_token;
            Session["ZaloAccessExp_V4"] = DateTime.UtcNow.AddSeconds(token.expires_in);

            // 3. Lấy profile người dùng Zalo
            var profile = GetZaloProfile(token.access_token);
            if (profile == null || string.IsNullOrEmpty(profile.id))
            {
                ShowErrorAlert("Không lấy được thông tin người dùng (Profile ID null).");
                return;
            }

            //var appId = ConfigurationManager.AppSettings["Zalo:AppId"] ?? null; // có thể null nếu bạn không dùng cột AppId
            var zaloId = profile.id; // đã có từ GetZaloProfile

            string internalUserId = FindInternalUserIdBySocial(zaloId);
            string usr001 = null;
            if (!string.IsNullOrEmpty(internalUserId))
            {
                // Nếu bạn không muốn lọc theo AppId, truyền "" ở providerAppId
                string sql = @"
                    SELECT USR001
                    FROM dbo.BASUSR
                    WHERE USR303 = @USR303";

                DB_Action d = new DB_Action();
                d.SQL_command = sql;
                d.Paramet_cm.Clear();
                d.Paramet_cm.Add("@USR303", internalUserId);   // string

                d.DB_dr = d.DataReaderDB_parameters(d.SQL_command, d.Paramet_cm);

                try
                {
                    if (d.DB_dr.Read())
                    {
                        usr001 = d.DB_dr["USR001"].ToString();
                    }
                }
                finally
                {
                    d.DataReader_Dispose();
                }

                if (string.IsNullOrEmpty(usr001))
                {
                    // TODO: chuyển hướng sang trang register/link hoặc báo alert và return
                    return;
                }

                var (internalAccount, internalName) = GetInternalAccountAndName(usr001.ToString());

                // Check account is valid or not 
                string checkvalid = @"
                    SELECT *
                    FROM dbo.BASUSR
                    WHERE USR001 = @USR001 AND USR010='F' and USR351 ='T'";
                DB_Action d2 = new DB_Action();
                d2.SQL_command = checkvalid;
                d2.Paramet_cm.Clear();
                d2.Paramet_cm.Add("@USR001", usr001);   // string

                d2.DB_dr = d2.DataReaderDB_parameters(d2.SQL_command, d2.Paramet_cm);
                //string usr001;
                try
                {
                    if (!d2.DB_dr.Read())
                    {
                        var lang2 = GetLangFromCookie(); // trả 'zh' | 'en' | mặc định 'en'
                        string alertMsg2;
                        switch (lang2)
                        {
                            case "zh":
                                alertMsg2 = "帳戶已停用。\nAccount is disabled。";
                                break;
                            case "en":
                                alertMsg2 = "This Account is disabled.\nAccount is disabled.";
                                break;
                            default: // vi
                                alertMsg2 = "Tài khoản đã bị vô hiệu hóa.\nAccount is disabled.";
                                break;
                        }
                        // Encode để chèn an toàn vào JavaScript
                        var alertMsgJs2 = HttpUtility.JavaScriptStringEncode(alertMsg2);
                        // Hỗ trợ cả popup & redirect toàn trang + hiện alert trước khi đi
                        Response.Clear();
                        Response.ContentType = "text/html; charset=utf-8";
                        Response.Write($@"
                            <!DOCTYPE html><html><head><meta charset='utf-8'></head><body>
                            <script>
                            (function(){{
                              var msg = '{alertMsgJs2}';
                              try {{
                                alert(msg);
                                window.location.href = 'login.aspx'; 
                              }} catch(e) {{
                                alert(msg);
                              }}
                            }})();
                            </script>
                            </body></html>");
                        Response.Flush();
                        HttpContext.Current.ApplicationInstance.CompleteRequest();
                        return;
                    }
                }
                finally
                {
                    d.DataReader_Dispose();
                }


                // 1) Set cookie giống luồng login thường
                var kv = new Dictionary<string, string>();
                kv.Add("Account", internalAccount);
                var name64 = Convert.ToBase64String(Encoding.UTF8.GetBytes(internalName ?? ""));
                kv.Add("Name", name64);

                setCookies.StoreInCookie("LoginUser", kv, DateTime.Now.AddDays(1));

                // 2) Phát hành phiên website bằng account nội bộ
                IssueAppSessionTokens(internalAccount, accessMinutes: 15, refreshDays: 30);

                // 3) Vào dashboard (hỗ trợ cả popup & redirect)
                // 1) Thử lấy ReturnUrl từ Session
                string finalUrl = Session["OAuthReturnUrl"] as string;

                string appendStr = ConfigurationManager.AppSettings["appendStr"] ?? "";
                if (!appendStr.EndsWith("/")) // if not end with / then add /
                    appendStr += "/";

                if (!appendStr.StartsWith("/")) // if not start with / then add /
                    appendStr = "/" + appendStr;

                // 2) Nếu Session bị reset → thử lấy từ query
                if (string.IsNullOrEmpty(finalUrl))
                    finalUrl = Request.QueryString["ReturnUrl"];

                // 3) Nếu vẫn không có → trả về dashboard
                if (string.IsNullOrEmpty(finalUrl))
                    //finalUrl = "/bpm/dashboard.aspx";
                    //finalUrl = "/" + appendStr + "dashboard.aspx";
                    finalUrl = appendStr + "dashboard.aspx";

                


                // 4) Encode an toàn để đưa vào JS
                string safeUrl = HttpUtility.JavaScriptStringEncode(finalUrl);


                Response.ContentType = "text/html; charset=utf-8";
                Response.Write($@"
                                <!DOCTYPE html><html><head><meta charset='utf-8'></head><body>
                                <script>
                                (function(){{
                                  try {{
                                    var url = '{safeUrl}';
                                    if(window.opener && !window.opener.closed){{
                                      window.opener.location = url;
                                      window.close();
                                    }} else {{
                                      window.location = url;
                                    }}
                                  }} catch(e) {{
                                    window.location = '{safeUrl}';
                                  }}
                                }})();
                                </script>
                                </body></html>");

                Response.Flush();
                HttpContext.Current.ApplicationInstance.CompleteRequest();
                return;
            }

            // 🔹 Lấy ngôn ngữ từ cookie và tạo thông điệp theo ngôn ngữ
            var lang = GetLangFromCookie(); // trả 'zh' | 'en' | mặc định 'en'
            string alertMsg;
            switch (lang)
            {
                case "zh":
                    alertMsg = "此 Zalo 帳號尚未與內部帳號連結。\n請先註冊／連結後再繼續。";
                    break;
                case "en":
                    alertMsg = "This Zalo account isn’t linked to an internal account yet.\nPlease register/link to continue.";
                    break;
                default: // vi
                    alertMsg = "Tài khoản Zalo này hiện chưa được liên kết với tài khoản nội bộ.\nVui lòng đăng ký/ liên kết để tiếp tục.";
                    break;
            }
            // Encode để chèn an toàn vào JavaScript
            var alertMsgJs = HttpUtility.JavaScriptStringEncode(alertMsg);

            // Hỗ trợ cả popup & redirect toàn trang + hiện alert trước khi đi
            Response.Clear();
            Response.ContentType = "text/html; charset=utf-8";
            Response.Write($@"
                            <!DOCTYPE html><html><head><meta charset='utf-8'></head><body>
                            <script>
                            (function(){{
                              var msg = '{alertMsgJs}';
                              try {{
                                alert(msg);
                                window.location = 'dashboard.aspx';
                              }} catch(e) {{
                                alert(msg);
                                window.location = 'dashboard.aspx';
                              }}
                            }})();
                            </script>
                            </body></html>");
            Response.Flush();
            HttpContext.Current.ApplicationInstance.CompleteRequest();
            return;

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
            if (ex is System.Threading.ThreadAbortException)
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
        window.location = 'login.aspx';
    ";

        // 2. Chèn script vào trang web để chạy khi tải xong
        ClientScript.RegisterStartupScript(this.GetType(), "ZaloError", script, true);
    }



    // remember account
    // ==== Helpers cho phiên website (KHÔNG phải token của Zalo) ====
    // AccessToken: sống ngắn (mặc định 15 phút) – dùng để xác định đã đăng nhập
    // RefreshToken: sống dài (mặc định 30 ngày) – dùng để cấp lại access âm thầm

    private const int ACCESS_MINUTES_DEFAULT = 15;
    private const int REFRESH_DAYS_DEFAULT = 30;

    /// <summary>
    /// Phát hành cặp cookie phiên website:
    /// - AppAccess (ngắn hạn, mặc định 15') + uid
    /// - AppRefresh (dài hạn, mặc định 30 ngày) + uid
    /// Đồng thời lưu token vào Session (môi trường dev/mock).
    /// </summary>
    private void IssueAppSessionTokens(string userIdOrAccount, int accessMinutes = ACCESS_MINUTES_DEFAULT, int refreshDays = REFRESH_DAYS_DEFAULT)
    {
        // 1) Access token ngắn hạn (đơn giản: GUID) – thực tế bạn có thể thay bằng FormsAuth ticket/JWT
        var accessToken = Guid.NewGuid().ToString("N");
        var access = new HttpCookie("AppAccess", accessToken)
        {
            HttpOnly = true,
            Secure = Request.IsSecureConnection,       // luôn true trên HTTPS
            SameSite = SameSiteMode.Lax,
            Expires = DateTime.UtcNow.AddMinutes(accessMinutes)
        };
        // gắn thêm user id (nếu cần tra cứu nhanh ở server)
        access.Values["uid"] = HttpUtility.UrlEncode(userIdOrAccount);

        // 2) Refresh token dài hạn
        var refreshToken = Guid.NewGuid().ToString("N");
        var refresh = new HttpCookie("AppRefresh", refreshToken)
        {
            HttpOnly = true,
            //Secure = Request.IsSecureConnection,
            //SameSite = SameSiteMode.Lax,
            Secure = true, // bắt buộc HTTPS
            //SameSite = SameSiteMode.None, // ✅ cho phép cross-site redirect
            SameSite = SameSiteMode.Lax,
            Expires = DateTime.UtcNow.AddDays(refreshDays)
        };
        refresh.Values["uid"] = HttpUtility.UrlEncode(userIdOrAccount);

        // (TÙY CHỌN) Lưu “token family” vào Session để mock – sản xuất nên lưu DB
        Session["AppAccessToken"] = accessToken;
        Session["AppAccessUid"] = userIdOrAccount;
        Session["AppRefreshToken"] = refreshToken;
        Session["AppRefreshUid"] = userIdOrAccount;

        Response.Cookies.Add(access);
        Response.Cookies.Add(refresh);
    }

    /// <summary>
    /// Xóa cookie AppAccess/AppRefresh và dọn Session cho phiên website.
    /// </summary>
    private void ClearAppSessionTokens()
    {
        // Xóa cookie bằng cách set quá hạn
        void Expire(string name)
        {
            var c = new HttpCookie(name, "")
            {
                HttpOnly = true,
                Secure = Request.IsSecureConnection,
                SameSite = SameSiteMode.Lax,
                Expires = DateTime.UtcNow.AddDays(-1)
            };
            Response.Cookies.Add(c);
        }
        Expire("AppAccess");
        Expire("AppRefresh");

        Session.Remove("AppAccessToken");
        Session.Remove("AppAccessUid");
        Session.Remove("AppRefreshToken");
        Session.Remove("AppRefreshUid");
    }

    /// <summary>
    /// Kiểm tra còn đăng nhập hay không bằng cách so token trong cookie AppAccess với Session.
    /// (Sản xuất nên kiểm tra DB/Redis thay vì Session.)
    /// </summary>
    private bool IsSignedIn()
    {
        var c = Request.Cookies["AppAccess"];
        if (c == null) return false;
        var token = c.Value;
        var tokenInSession = Session["AppAccessToken"] as string;
        return !string.IsNullOrEmpty(token) && token == tokenInSession;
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
        // var appId = ConfigurationManager.AppSettings["Zalo:AppId"] ?? "";
        // var appSecret = ConfigurationManager.AppSettings["Zalo:AppSecret"] ?? "";

        var redirectUri = ConfigurationManager.AppSettings["Zalo:RedirectUri"] ?? "";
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
        // Truyền token bằng query string + fields
        // var url = "https://graph.zalo.me/v2.0/me?fields=id,name&access_token=" + HttpUtility.UrlEncode(accessToken);

        // var req = (HttpWebRequest)WebRequest.Create(url);
        // req.Method = "GET";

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
    private string FindInternalUserIdBySocial(string userid)
    {
        // Nếu bạn không muốn lọc theo AppId, truyền "" ở providerAppId
        string sql = @"
        SELECT TOP (1) USR303
        FROM dbo.BASUSR
        WHERE USR303 = @USR303
        ORDER BY USR001 DESC;";

        DB_Action d = new DB_Action();
        d.SQL_command = sql;
        d.Paramet_cm.Clear();
        d.Paramet_cm.Add("@USR303", (userid ?? "").ToLower());   // string


        d.DB_dr = d.DataReaderDB_parameters(d.SQL_command, d.Paramet_cm);
        try
        {
            if (d.DB_dr.HasRows && d.DB_dr.Read())
            {
                // cột trong DB là NVARCHAR -> parse về int nếu cần, còn không thì trả luôn null vì hàm đang int?
                // Nếu AccountSocial_UserID của bạn cũng NVARCHAR nhưng bạn vẫn muốn return int?,
                // bạn có thể map kiểu khác. Ở đây mình giữ nguyên Convert.ToInt32 để phù hợp với code cũ.
                return d.DB_dr["USR303"] as string;
            }
            return null;
        }
        finally
        {
            d.DataReader_Dispose();
        }
    }




    /// <summary>
    /// Từ InternalUserId (BASUSR.USR001) lấy:
    /// - USD001 (account nội bộ, từ BASUSD)
    /// - USR002 (tên hiển thị)
    /// Trả về (account, displayName); null nếu không thấy.
    /// </summary>
    private (string account, string displayName) GetInternalAccountAndName(string internalUserId)
    {
        string sql = @"
        SELECT TOP (1)
               BASUSD.USD001 AS Account,
               BASUSR.USR002 AS DisplayName
        FROM BASUSR
        LEFT JOIN BASUSD ON BASUSD.USD001 = BASUSR.USR011
        WHERE BASUSR.USR001 = @UserId;";   // USR001 là NVARCHAR theo mô tả của bạn

        DB_Action d = new DB_Action();
        d.SQL_command = sql;
        d.Paramet_cm.Clear();
        d.Paramet_cm.Add("@UserId", internalUserId ?? "");  // string

        d.DB_dr = d.DataReaderDB_parameters(d.SQL_command, d.Paramet_cm);
        try
        {
            if (d.DB_dr.HasRows && d.DB_dr.Read())
                return (d.DB_dr["Account"] as string, d.DB_dr["DisplayName"] as string);
            return (null, null);
        }
        finally { d.DataReader_Dispose(); }
    }


    /// <summary>
    /// Danh sách provider hỗ trợ (case-insensitive). Hiện mới implement Zalo; google/facebook để mở rộng sau.
    /// </summary>
    private static readonly HashSet<string> SupportedProviders =
        new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "zalo", "google", "facebook" };

    /// <summary>
    /// Lấy provider đang dùng: ưu tiên ?provider=…, fallback Session["OAuthProvider"], mặc định "zalo".
    /// </summary>
    //private string GetProvider()
    //{
    //    var fromReq = (Request["provider"] ?? "").Trim().ToLowerInvariant();
    //    if (SupportedProviders.Contains(fromReq))
    //        return fromReq;

    //    var fromSession = (Session["OAuthProvider"] as string ?? "").Trim().ToLowerInvariant();
    //    if (SupportedProviders.Contains(fromSession))
    //        return fromSession;

    //    // Mặc định tạm thời
    //    return "zalo";
    //}




    #endregion



    #region Load Qrcode for register
    public void Load_LineQR()
    {
        string lineUrl = GetRootDomain() + "/bpm/MemberBindRegister.aspx?Cate=Line";

        string Link_st = "";
        Link_st = Link_st + lineUrl;
        txtLineUrl.Text = Link_st;

        using (QRCodeGenerator qrGenerator = new QRCodeGenerator())
        using (QRCodeData qrCodeData = qrGenerator.CreateQrCode(Link_st, QRCodeGenerator.ECCLevel.Q))
        using (QRCode qrCode = new QRCode(qrCodeData))
        using (Bitmap qrCodeImage = qrCode.GetGraphic(20))
        using (MemoryStream ms = new MemoryStream())
        {
            qrCodeImage.Save(ms, ImageFormat.Png);
            string base64 = Convert.ToBase64String(ms.ToArray());
            imgLineQR.Src = "data:image/png;base64," + base64;
        }
    }

    public static string GetRootDomain()
    {
        var request = HttpContext.Current?.Request;
        if (request == null) return string.Empty;

        string scheme = "https";
        string host = request.Url.Host;


        if (request.Url.Host.Contains("localhost") || request.Url.Host.StartsWith("127."))
        {
            scheme = request.Url.Scheme;

            int port = request.Url.Port;
            host = $"{host}:{port}";
        }

        string rootUrl = $"{scheme}://{host}/";
        return rootUrl;

    }


    public void Load_ZaloQR()
    {
        // Lấy ngôn ngữ từ cookie
        string currentLang = GetLangFromCookie();

        //string lineUrl = GetRootDomain() + "MemberBindRegister.aspx?Cate=Zalo";
        string lineUrl = "https://847c4a51bb47.ngrok-free.app/MemberBindRegister.aspx?Cate=Zalo";

        // ⭐ THÊM THAM SỐ lang VÀO URL
        string Link_st = lineUrl + "&lang=" + currentLang; // Chú ý dùng & vì đã có ?Cate=Zalo

        //string Link_st = "";
        //Link_st = Link_st + lineUrl;
        txtZaloUrl.Text = Link_st;

        using (QRCodeGenerator qrGenerator = new QRCodeGenerator())
        using (QRCodeData qrCodeData = qrGenerator.CreateQrCode(Link_st, QRCodeGenerator.ECCLevel.Q))
        using (QRCode qrCode = new QRCode(qrCodeData))
        using (Bitmap qrCodeImage = qrCode.GetGraphic(20))
        using (MemoryStream ms = new MemoryStream())
        {
            qrCodeImage.Save(ms, ImageFormat.Png);
            string base64 = Convert.ToBase64String(ms.ToArray());
            //imgZaloQR.Src = "data:image/png;base64," + base64;
        }
    }

    #endregion



    #region Show - Off Tab (QR code register) ->> iswork or not


    [System.Web.Services.WebMethod]
    public static string GetActivePlatformsRealtime()
    {
        try
        {
            // Lấy tất cả các mã đang IsWork = 1
            string sql = @"SELECT Platform_Code 
                       FROM tk_Platform
                       WHERE Platform_IsWork = 1";

            DB_Action d = new DB_Action();
            d.SQL_command = sql;
            d.Paramet_cm.Clear();
            d.DB_dr = d.DataReaderDB_parameters(d.SQL_command, d.Paramet_cm);

            var listCode = new System.Collections.Generic.List<string>();

            if (d.DB_dr != null && d.DB_dr.HasRows)
            {
                while (d.DB_dr.Read())
                {
                    // Trả về nguyên bản mã trong DB (chỉ cắt khoảng trắng thừa)
                    // Ví dụ: "THR_LIN", "THR_ZAL", "THR_FB"
                    listCode.Add(d.DB_dr["Platform_Code"].ToString().Trim().ToUpper());
                }
            }

            d.DataReader_Dispose();
            return new System.Web.Script.Serialization.JavaScriptSerializer().Serialize(listCode);
        }
        catch
        {
            return "[]";
        }
    }


    [System.Web.Services.WebMethod]
    public static bool CheckZaloActive()
    {
        bool isActive = false;
        try
        {
            // Câu lệnh SQL kiểm tra Zalo có đang mở (isWork = 1) không
            string sql = @"SELECT Platform_Code 
                       FROM tk_Platform
                       WHERE Platform_Code = 'THR_ZAL' AND Platform_IsWork = 1";

            DB_Action d = new DB_Action();
            d.SQL_command = sql;
            d.Paramet_cm.Clear();

            // Gọi hàm DataReader theo đúng chuẩn class của bạn
            d.DB_dr = d.DataReaderDB_parameters(d.SQL_command, d.Paramet_cm);

            if (d.DB_dr != null && d.DB_dr.HasRows)
            {
                // Nếu có dòng dữ liệu trả về -> Có hoạt động
                isActive = true;
            }

            // Nhớ đóng kết nối
            d.DataReader_Dispose();
        }
        catch
        {
            // Nếu lỗi thì mặc định là false (ẩn nút)
            isActive = false;
        }

        return isActive;
    }

    [System.Web.Services.WebMethod]
    public static bool CheckLineActive()
    {
        bool isActive = false;
        try
        {
            // Câu lệnh SQL kiểm tra Zalo có đang mở (isWork = 1) không
            string sql = @"SELECT Platform_Code 
                       FROM tk_Platform
                       WHERE Platform_Code = 'THR_LIN' AND Platform_IsWork = 1";

            DB_Action d = new DB_Action();
            d.SQL_command = sql;
            d.Paramet_cm.Clear();

            // Gọi hàm DataReader theo đúng chuẩn class của bạn
            d.DB_dr = d.DataReaderDB_parameters(d.SQL_command, d.Paramet_cm);

            if (d.DB_dr != null && d.DB_dr.HasRows)
            {
                // Nếu có dòng dữ liệu trả về -> Có hoạt động
                isActive = true;
            }

            // Nhớ đóng kết nối
            d.DataReader_Dispose();
        }
        catch
        {
            // Nếu lỗi thì mặc định là false (ẩn nút)
            isActive = false;
        }

        return isActive;
    }

    #endregion
}
