using System;
using System.Configuration;
using System.Web;

public partial class GrantPermission : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        // Lấy App ID từ web.config
        string appId = ConfigurationManager.AppSettings["Zalo:AppId"];

        // Lấy ngrok URL từ web.config (chúng ta sẽ thêm key này ngay sau đây)
        string ngrokUrl = ConfigurationManager.AppSettings["Zalo.Ngrok.Url"];

        if (string.IsNullOrEmpty(appId) || string.IsNullOrEmpty(ngrokUrl))
        {
            Response.Write("<h1>Lỗi Cấu hình</h1><p>Vui lòng kiểm tra lại Zalo.App.Id và Zalo.Ngrok.Url trong web.config.</p>");
            return;
        }

        // Tạo callback URL hoàn chỉnh
        string callbackUrl = ngrokUrl + "/ZaloOaCallback.aspx";

        // Tạo link ủy quyền
        string authUrl = $"https://oauth.zaloapp.com/v4/oa/permission?app_id={appId}&redirect_uri={HttpUtility.UrlEncode(callbackUrl)}";

        // Hiển thị link ra màn hình để bạn click vào
        Response.Write($"<h2>Bước 1: Cấp quyền cho Official Account</h2>");
        Response.Write($"<p>Click vào link dưới đây để cấp quyền cho ứng dụng của bạn truy cập vào OA. Bạn chỉ cần làm việc này 1 lần duy nhất (hoặc khi refresh token hết hạn sau vài tháng).</p>");
        Response.Write($"<p style='word-wrap:break-word;'><a href='{authUrl}' target='_blank'>{authUrl}</a></p>");
    }
}