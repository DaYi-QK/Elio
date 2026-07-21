using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Security.Principal;
using System.Text;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Windows.Interop;

public partial class LineLogin_Line_AudNameCb : System.Web.UI.Page
{
    F_httpPost httpPost = new F_httpPost();
    tool tools = new tool();
    Set_Cookies setCookies = new Set_Cookies();
    protected void Page_Load(object sender, EventArgs e)
    {
        string code = Request.QueryString["code"];
        string state = Request.QueryString["state"];

        if (!IsPostBack && !string.IsNullOrEmpty(code))
        {
            GET_Line_AccessToken(code, state);

            //Response.Write("Access Token: " + tokenResult.AccessToken);
        }
    }

    public void GET_Line_AccessToken(string code, string state)
    {
        F_Line line = new F_Line();
        line.Load_LineInfo();

        string cur_url = "https://api.line.me/oauth2/v2.1/token"; //API位置-[取得AccessToken]
        string ContentType = "Content-Type: application/x-www-form-urlencoded; charset=utf-8";

        string post_data = "";
        post_data = post_data + "&grant_type=" + "authorization_code";
        post_data = post_data + "&code=" + code;
        post_data = post_data + "&redirect_uri=" + line.LineLogin_CBAudNameCb;
        post_data = post_data + "&client_id=" + line.LineLogin_ChannelId;
        post_data = post_data + "&client_secret=" + line.LineLogin_ChannelSecret;

        string result = "";
        result  = httpPost.get_RemoteDataHttpStatus(cur_url, ContentType,"", post_data,"POST","200");

        if (!string.IsNullOrEmpty(result))
        {
            string error_st = "";
            string access_token = "";
            string id_token = "";

            dynamic jsonObj = JsonConvert.DeserializeObject(result);

            if (!string.IsNullOrEmpty(jsonObj.error))
            {
                error_st = jsonObj.error;//取得錯誤訊息
            }
            else
            {
                access_token = jsonObj.access_token;//授權資料
                id_token = jsonObj.id_token;//當我們在OAuth轉址URL的scope中指明了openid與email之後，只要用戶同意你取得email，id_token就會跟包含編碼過後的email資訊

                GET_Line_profile(access_token, id_token, state);//查詢[Line使用者資訊]
            }



        }
        else
        {
            Response.Write("授權取得失敗");
        }

    }

    public void GET_Line_profile(string access_token, string id_token, string state)
    {
        string cur_url = "https://api.line.me/v2/profile"; //API位置-[取得AccessToken]
        string ContentType = "";
        string Authorization = "Authorization: Bearer "+ access_token;
        string post_data = "";

        string result = "";
        result = httpPost.get_RemoteDataHttpStatus(cur_url, ContentType, Authorization, post_data, "POST", "200");

        if (!string.IsNullOrEmpty(result)) {
            //↓↓取得Email參數=================================================================
            string userEmail_st = "";//Email
            if (!string.IsNullOrEmpty(id_token))
            {
                var tokens = id_token.Split('.');
                if (tokens.Length >= 2)
                {
                    string base64payload = tokens[1];

                    // 解析 JWT payload (Base64Url → JSON)
                    string payloadJson = Encoding.UTF8.GetString(Base64UrlDecode(base64payload));

                    var jss = new JavaScriptSerializer();
                    var payloadDict = jss.Deserialize<Dictionary<string, object>>(payloadJson);

                    if (payloadDict != null &&
                        payloadDict.TryGetValue("email", out var emailObj) &&
                        emailObj is string emailStr &&
                        !string.IsNullOrEmpty(emailStr))
                    {
                        userEmail_st = emailStr; // Email
                    }
                }
            }
            //↑↑取得Email參數=================================================================

            string error_st = "";

            dynamic jsonObj = JsonConvert.DeserializeObject(result);

            //↓↓「Request」參數=================================================================
            string userId_st = jsonObj.userId;        // 使用者ID
            string displayName_st = jsonObj.displayName;   // 姓名
            string pictureUrl_st = jsonObj.pictureUrl;    // 大頭照的圖片網址
            string statusMessage_st = jsonObj.statusMessage; // 用戶狀態消息
            //↑↑「Request」參數=================================================================

            if (!string.IsNullOrEmpty(userId_st))
            {
                switch (state)
                {
                    case "loginCB": // [後台-LineLogin]
                        Load_ManagerInfo(state);
                        break;

                    default:
                        string ManagerInfo_Id = state;
                        if (CK_ManagerInfo_Id(ManagerInfo_Id) >0)
                        {
                            Update_ManagerInfo_LineID(ManagerInfo_Id, userId_st);
                        }
                        break;
                }
            }
            else
            {
                Response.Write("使用者資料取得失敗!!");
            }
        }
        else
        {
            Response.Write("使用者資料取得失敗!!");
        }

    }

    public static byte[] Base64UrlDecode(string input)
    {
        if (string.IsNullOrEmpty(input)) return Array.Empty<byte>();

        // Base64URL → Base64
        string s = input.Replace('-', '+').Replace('_', '/');

        // 補齊 '=' padding
        int remainder = s.Length % 4;
        if (remainder > 0)
            s = s.PadRight(s.Length + (4 - remainder), '=');

        return Convert.FromBase64String(s);
    }

    public int CK_ManagerInfo_Id(string USR001)
    {
        string d1_sql = "";
        string d1_str = "";

        d1_sql = @"
            SELECT COUNT(*) AS count 
            FROM BASUSR
            WHERE 
                USR001 = @USR001";

        DB_Action d1 = new DB_Action();
        d1.SQL_command = d1_sql;
        d1.Paramet_cm.Clear();
        d1.Paramet_cm.Add("@USR001", USR001);
        d1.DB_dr = d1.DataReaderDB_parameters(d1.SQL_command, d1.Paramet_cm);

        while (d1.DB_dr.Read())
        {
            d1_str = d1.DB_dr["count"].ToString();
        }
        d1.DataReader_Dispose();

        return Convert.ToInt32(d1_str);
    }

    public void Update_ManagerInfo_LineID(string USR001, string LineId)
    {
        string update_sql = "";
        DB_Action update = new DB_Action();
        update.Paramet_cm.Clear();
        update.Paramet_cm.Add("@USR001", USR001);
        update.Paramet_cm.Add("@USR301", LineId);

        update_sql = @"
                UPDATE BASUSR SET
                    USR301 = @USR301
                WHERE USR001 = @USR001";

        update.SQL_command = update_sql;
        update.DB_dr = update.DataReaderDB_parameters(update.SQL_command, update.Paramet_cm);

        Response.Write("[Line授權成功]");

    }

    public void Load_ManagerInfo(string USR001)
    {
        string lang = GetLangFromCookie();
        string msg = "";

        string d1_sql = "";

        d1_sql = @"
            SELECT *
            FROM BASUSR
            WHERE 
                USR001 = @USR001";

        DB_Action d1 = new DB_Action();
        d1.SQL_command = d1_sql;
        d1.Paramet_cm.Clear();
        d1.Paramet_cm.Add("@USR001", USR001);
        d1.DB_dr = d1.DataReaderDB_parameters(d1.SQL_command, d1.Paramet_cm);

        while (d1.DB_dr.Read())
        {
            string userName = d1.DB_dr["USR002"].ToString();
            //寫入Cookie
            Dictionary<string, string> keyValue = new Dictionary<string, string>();
            keyValue.Add("Account", USR001);
            //keyValue.Add("Name", Server.UrlEncode(userName));
            //keyValue.Add("Name", userName);
            var name64 = Convert.ToBase64String(Encoding.UTF8.GetBytes(userName ?? ""));
            keyValue.Add("Name", name64);

            setCookies.StoreInCookie("LoginUser", keyValue, DateTime.Now.AddDays(1));
            setCookies.StoreInCookie("RememberUser", keyValue, DateTime.Now.AddMonths(-1));


            switch (lang)
            {
                case "zh":
                    msg = "登入成功！";
                    break;
                case "en":
                    msg = "Login Success!";
                    break;
                default:
                    msg = "Login Success!";
                    break;
            }

            string appRootPath = System.Configuration.ConfigurationManager.AppSettings["ApplicationRootPath"] ?? "/";
            string dashboardUrl = appRootPath.TrimEnd('/') + "/dashboard.aspx";
            string mobileUrl = appRootPath.TrimEnd('/') + "/Notify_mobile.aspx";

            string redirectTo;

            // Rule: nếu login từ mobile → luôn vào Notify_mobile (bỏ qua ReturnUrl)
            if (IsMobileRequest())
            {
                redirectTo = mobileUrl;
            }
            else
            {
                // Desktop: mới xét ReturnUrl; nếu hợp lệ thì dùng, ngược lại vào dashboard
                string returnUrl = Request.QueryString["ReturnUrl"];
                if (!string.IsNullOrEmpty(returnUrl) && IsLocalUrl(returnUrl))
                    redirectTo = returnUrl;
                else
                    redirectTo = dashboardUrl;
            }
            tools.HtmEnd(msg, 2, redirectTo);
        }
        d1.DataReader_Dispose();

        
    }

    private string GetLangFromCookie()
    {
        HttpCookie cookie = Request.Cookies["lang"];
        return cookie != null ? cookie.Value : "en"; // mặc định en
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


}