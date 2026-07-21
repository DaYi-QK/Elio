using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.UI;

public partial class Zalo_AudNameCb : System.Web.UI.Page
{
    F_httpPost httpPost = new F_httpPost();
    tool tools = new tool();
    Set_Cookies setCookies = new Set_Cookies();
    Now_date time_st = new Now_date();

    //string usr001 = "";
    //string usd008 = "";
    //string pwd1 = "";

    protected void Page_Load(object sender, EventArgs e)
    {
        string code = Request.QueryString["code"];
        string state = Request.QueryString["state"];


        //var pre = Session["PRE_REG_" + state] as PreRegData;

        //var json = Session["PRE_REG_" + state] as string;
        //dynamic pre = Newtonsoft.Json.JsonConvert.DeserializeObject(json);
        //usr001 = (string)pre.USR001;
        //usd008 = (string)pre.USD008;
        //pwd1 = (string)pre.Pwd1;


        //usr001 = pre.USR001;
        //usd008 = pre.USD008;
        //pwd1 = pre.Pwd1;

        if (!IsPostBack && !string.IsNullOrEmpty(code))
        {
            GET_Zalo_AccessToken(code, state);
        }
    }


    public void GET_Zalo_AccessToken(string code, string state)
    {
        F_Zalo zalo = new F_Zalo();
        zalo.Load_ZaloInfo();

        // Debug nhẹ để chắc chắn app_id/redirect_uri đúng cái dùng ở bước authorize
        // Response.Write($"app_id={zalo.ZaloLogin_AppId}<br/>redirect_uri={zalo.ZaloLogin_CBAudNameCb}<hr/>");

        var tokenUrl = "https://oauth.zaloapp.com/v4/access_token";

        // Body x-www-form-urlencoded (KHÔNG để app_secret ở body)
        var form = "app_id=" + HttpUtility.UrlEncode(zalo.ZaloLogin_AppId)
                 + "&code=" + HttpUtility.UrlEncode(code)
                 + "&redirect_uri=" + HttpUtility.UrlEncode(zalo.ZaloLogin_CBAudNameCb)
                 + "&grant_type=authorization_code";

        var req = (HttpWebRequest)WebRequest.Create(tokenUrl);
        req.Method = "POST";
        req.ContentType = "application/x-www-form-urlencoded";

        // 🔑 YÊU CẦU: Zalo v4 đòi secret qua HEADER "secret_key"
        req.Headers["secret_key"] = zalo.ZaloLogin_AppSecret;

        using (var sw = new StreamWriter(req.GetRequestStream()))
            sw.Write(form);

        string json;
        try
        {
            using (var resp = (HttpWebResponse)req.GetResponse())
            using (var sr = new StreamReader(resp.GetResponseStream()))
                json = sr.ReadToEnd();
        }
        catch (WebException wex)
        {
            string body = "";
            try { using (var er = wex.Response?.GetResponseStream()) using (var sr = new StreamReader(er)) body = sr.ReadToEnd(); } catch { }
            Response.Write("Zalo 交換 Token 發生錯誤：" + HttpUtility.HtmlEncode(wex.Message + " " + body));
            return;
        }

        dynamic token = JsonConvert.DeserializeObject(json);

        // Nếu Zalo trả lỗi, in ra error + description
        if (!string.IsNullOrEmpty((string)token.error))
        {
            Response.Write("Zalo 交換 Token 失敗：「" + HttpUtility.HtmlEncode((string)token.error_description) + "」");
            return;
        }

        string access_token = token.access_token;
        //string id_token     = token.id_token;   // ⬅️ THÊM DÒNG NÀY
        //string grantedScope = (string)(token.scope ?? ""); // nếu Zalo trả về
        if (string.IsNullOrEmpty(access_token))
        {
            Response.Write("Zalo 交換 Token 失敗：không nhận được access_token");
            return;
        }

        GET_Zalo_profile(access_token, state);
        //GET_Zalo_profile(access_token, id_token, state);  // ⬅️ CẬP NHẬT CHỖ NÀY
    }


// ======================
// UPDATED: Ưu tiên dùng id_token để lấy zaloId (sub)
// access_token: dùng cho fallback gọi /me nếu cần name
// id_token: bắt buộc để lấy zaloId khi server không ở VN
// state: "loginCB" hoặc chứa USR001 để bind
// ======================
public void GET_Zalo_profile(string access_token, string state)
{
    try
    {
        // KHÔNG kèm access_token ở query
        string url = "https://graph.zalo.me/v2.0/me?fields=id,name";

        var req = (HttpWebRequest)WebRequest.Create(url);
        req.Method = "GET";

        // Zalo chấp nhận access token trong header:
        // cách 1 (được Zalo khuyến nghị theo warning):
        req.Headers["access_token"] = access_token;

        // cách 2 (chuẩn OAuth, phòng khi Zalo đổi/thắt chặt):
        //req.Headers["Authorization"] = "Bearer " + access_token;

        string result;
        using (var resp = (HttpWebResponse)req.GetResponse())
        using (var sr = new StreamReader(resp.GetResponseStream()))
        {
            result = sr.ReadToEnd();
        }

        if (string.IsNullOrEmpty(result))
        {
            Response.Write("使用者資料取得失敗（Zalo profile empty）");
            return;
        }

        dynamic jsonObj = JsonConvert.DeserializeObject(result);
        string zaloId = jsonObj.id;
        string displayName = jsonObj.name;

        if (!string.IsNullOrEmpty(zaloId))
        {
            switch (state)
            {
                case "loginCB":
                    // TODO: Ở nhánh này bạn đang gọi Load_ManagerInfo(state) 
                    // nhưng state = "loginCB" KHÔNG phải USR001.
                    // Nên map sang USR001 phù hợp hoặc xử lý đăng nhập theo zaloId.
                    // Load_ManagerInfo(state);
                    Response.Write($"[Zalo 授權成功] id={zaloId}, name={displayName}");
                    break;

                default:
                        {
                            //string USR001 = state;

                            // 1) Nếu zaloId đã tồn tại ở bất kỳ tài khoản nào -> dừng
                            if (ZaloIdAlreadyBound(zaloId))
                            {
                                Response.Write("此Zalo帳戶已關聯到另一個帳戶。");
                                return;
                            }

                            string accId = state;
                            if(CK_ManagerInfo_Id(accId)>0)
                            {
                                Update_ManagerInfo_ZaloID(accId, zaloId);
                            }
                            
                            //Response.Write("[Zalo 綁定成功] USR001=" + HttpUtility.HtmlEncode(usr001));
                            return;
                        }
            }
        }
        else
        {
            Response.Write("使用者資料取得失敗（không có id）");
        }
    }
    catch (WebException wex)
    {
        string body = "";
        try
        {
            using (var er = wex.Response?.GetResponseStream())
            using (var sr = new StreamReader(er))
                body = sr.ReadToEnd();
        }
        catch { }
        Response.Write("Error get profile: " + HttpUtility.HtmlEncode(wex.Message + " " + body));
    }
    catch (Exception ex)
    {
        Response.Write("Error get profile: " + HttpUtility.HtmlEncode(ex.Message));
    }
}


    // Kiểm tra zaloId đã được bind chưa
    private bool ZaloIdAlreadyBound(string zaloId)
    {
        if (string.IsNullOrWhiteSpace(zaloId)) return false;

        const string sql = @"
        SELECT TOP 1 1
        FROM BASUSR
        WHERE USR303 = @USR303";

        DB_Action db = new DB_Action();
        db.SQL_command = sql;
        db.Paramet_cm.Clear();
        db.Paramet_cm.Add("@USR303", zaloId);

        bool exists = false;
        db.DB_dr = db.DataReaderDB_parameters(db.SQL_command, db.Paramet_cm);
        if (db.DB_dr.Read())
        {
            exists = true; // tìm thấy bản ghi có USR303 = zaloId
        }
        db.DataReader_Dispose();
        return exists;
    }


    // Kiểm tra USR001 có tồn tại không
    public int CK_ManagerInfo_Id(string USR001)
    {
        string d1_sql = @"
            SELECT COUNT(*) AS count 
            FROM BASUSR
            WHERE USR001 = @USR001";

        DB_Action d1 = new DB_Action();
        d1.SQL_command = d1_sql;
        d1.Paramet_cm.Clear();
        d1.Paramet_cm.Add("@USR001", USR001);
        d1.DB_dr = d1.DataReaderDB_parameters(d1.SQL_command, d1.Paramet_cm);

        string d1_str = "0";
        while (d1.DB_dr.Read())
        {
            d1_str = d1.DB_dr["count"].ToString();
        }
        d1.DataReader_Dispose();

        return Convert.ToInt32(d1_str);
    }

    /// <summary>
    /// Bind ZaloId vào hồ sơ nội bộ (đổi cột USR302 tuỳ chuẩn của bạn) --> usr303
    /// </summary>
    public void Update_ManagerInfo_ZaloID(string USR001, string ZaloId)
    {
        string update_sql = @"
            UPDATE BASUSR SET
                USR303 = @USR303
            WHERE USR001 = @USR001";

        DB_Action update = new DB_Action();
        update.Paramet_cm.Clear();
        update.Paramet_cm.Add("@USR001", USR001);
        update.Paramet_cm.Add("@USR303", ZaloId);
        update.SQL_command = update_sql;
        update.DB_dr = update.DataReaderDB_parameters(update.SQL_command, update.Paramet_cm);

        Response.Write("[Zalo 授權成功]");
    }

    /// <summary>
    /// Đăng nhập vào hệ thống theo USR001 (giống class LINE mẫu)
    /// </summary>
    public void Load_ManagerInfo(string USR001)
    {
        string lang = GetLangFromCookie();
        string msg = "";

        string d1_sql = @"
            SELECT *
            FROM BASUSR
            WHERE USR001 = @USR001";

        DB_Action d1 = new DB_Action();
        d1.SQL_command = d1_sql;
        d1.Paramet_cm.Clear();
        d1.Paramet_cm.Add("@USR001", USR001);
        d1.DB_dr = d1.DataReaderDB_parameters(d1.SQL_command, d1.Paramet_cm);

        while (d1.DB_dr.Read())
        {
            string userName = d1.DB_dr["USR002"].ToString();

            // 寫入Cookie
            var keyValue = new Dictionary<string, string>();
            keyValue.Add("Account", USR001);
            var name64 = Convert.ToBase64String(Encoding.UTF8.GetBytes(userName ?? ""));
            keyValue.Add("Name", name64);

            setCookies.StoreInCookie("LoginUser", keyValue, DateTime.Now.AddDays(1));
            setCookies.StoreInCookie("RememberUser", keyValue, DateTime.Now.AddMonths(-1));

            switch (lang)
            {
                case "zh": msg = "登入成功！"; break;
                case "en": msg = "Login Success!"; break;
                case "vi": msg = "Đăng nhập thành công!"; break;

                default: msg = "Login Success!"; break;
            }

            string appRootPath = System.Configuration.ConfigurationManager.AppSettings["ApplicationRootPath"] ?? "/";
            string dashboardUrl = appRootPath.TrimEnd('/') + "/dashboard.aspx";
            string mobileUrl = appRootPath.TrimEnd('/') + "/Notify_mobile.aspx";

            string redirectTo;
            if (IsMobileRequest())
            {
                redirectTo = mobileUrl;
            }
            else
            {
                string returnUrl = Request.QueryString["ReturnUrl"];
                redirectTo = (!string.IsNullOrEmpty(returnUrl) && IsLocalUrl(returnUrl)) ? returnUrl : dashboardUrl;
            }
            tools.HtmEnd(msg, 2, redirectTo);
        }
        d1.DataReader_Dispose();
    }

    private string GetLangFromCookie()
    {
        HttpCookie cookie = Request.Cookies["lang"];
        return cookie != null ? cookie.Value : "en";
    }

    private bool IsLocalUrl(string url)
    {
        return !string.IsNullOrEmpty(url) &&
               (url.StartsWith("/") && !url.StartsWith("//") && !url.Contains("..")) ||
               (url.StartsWith("~/"));
    }

    private bool IsMobileRequest()
    {
        if (Request.Browser != null && Request.Browser.IsMobileDevice) return true;
        if (!string.IsNullOrEmpty(Request.ServerVariables["HTTP_X_WAP_PROFILE"])) return true;
        if (!string.IsNullOrEmpty(Request.ServerVariables["HTTP_X_OPERAMINI_PHONE"])) return true;

        var ua = (Request.UserAgent ?? string.Empty).ToLowerInvariant();
        string[] keywords = { "android", "iphone", "ipad", "ipod", "windows phone", "iemobile", "blackberry", "opera mini", "mobile", "mobi", "silk" };
        return keywords.Any(k => ua.Contains(k));
    }


}
