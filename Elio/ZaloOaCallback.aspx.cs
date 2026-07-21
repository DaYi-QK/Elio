using System;
using System.Configuration;
using System.Threading.Tasks;
using System.Web.Configuration;

public partial class ZaloOaCallback : System.Web.UI.Page
{
    // Đánh dấu Page_Load là async
    protected async void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            string code = Request.QueryString["code"];
            if (!string.IsNullOrEmpty(code))
            {
                try
                {
                    // Dùng constructor cũ để khởi tạo client (không cần token ở bước này)
                    using (var client = new ZaloOaClient())
                    {
                        // Đổi code lấy token
                        var (accessToken, refreshToken) = await client.ExchangeCodeForTokensAsync(code);

                        // Lưu vào file web.config (chỉ dành cho môi trường test)
                        Configuration webConfig = WebConfigurationManager.OpenWebConfiguration("~");
                        webConfig.AppSettings.Settings["Zalo.OA.AccessToken"].Value = accessToken;
                        webConfig.AppSettings.Settings["Zalo.OA.RefreshToken"].Value = refreshToken;
                        webConfig.Save(ConfigurationSaveMode.Modified);

                        // Phản hồi lại cho người dùng
                        Response.Write("<h1>Lấy Token Thành Công!</h1>");
                        Response.Write("<p>Đã lưu Access Token và Refresh Token vào web.config.</p>");
                        Response.Write($"<p><b>Access Token (dùng ngay, hết hạn sau 24h):</b> <textarea rows='5' cols='80' readonly>{accessToken}</textarea></p>");
                        Response.Write($"<p><b>Refresh Token (dùng để làm mới, hiệu lực ~3 tháng):</b> <textarea rows='5' cols='80' readonly>{refreshToken}</textarea></p>");
                        Response.Write("<p>Bây giờ bạn có thể quay lại trang chính để test gửi tin nhắn.</p>");
                    }
                }
                catch (Exception ex)
                {
                    Response.Write($"<h1>Lỗi khi lấy token:</h1><pre>{ex.ToString()}</pre>");
                }
            }
            else
            {
                Response.Write("<h1>Lỗi</h1><p>Không tìm thấy 'code' trong đường dẫn trả về từ Zalo.</p>");
            }
        }
    }
}