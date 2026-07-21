using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;



// ===== CÁC LỚP MODEL DỮ LIỆU =====

public sealed class OaSendSummary
{
    public int Success { get; set; }
    public int Failed { get; set; }
    public string Message { get; set; }
}

public sealed class SendResult
{
    public bool IsSuccess { get; private set; }
    public string Info { get; private set; }
    public static SendResult Success(string info) => new SendResult { IsSuccess = true, Info = info };
    public static SendResult Failed(string info) => new SendResult { IsSuccess = false, Info = info };
    public static SendResult Skipped(string info) => new SendResult { IsSuccess = true, Info = info };
}

public sealed class BulkResult { public int Success; public int Failed; }

// ===== CLASS CHÍNH: ZaloOaClient =====

public class ZaloOaClient : IDisposable
{
    private readonly HttpClient _http;
    private readonly Action<string> _logger;

    // --- Các thông tin cấu hình ---
    private readonly string _sendUrl;
    private readonly string _appId;
    private readonly string _secretKey;
    private const string OAUTH_BASE_URL = "https://oauth.zaloapp.com/v4/oa";


    #region Constructors (Hàm khởi tạo)

    /// <summary>
    /// Constructor chính, nhận Access Token từ bên ngoài. Dùng cho Production.
    /// </summary>
    public ZaloOaClient(string accessToken, Action<string> logger = null)
    {
        if (string.IsNullOrWhiteSpace(accessToken))
        {
            throw new ArgumentException("Access token cannot be empty.", nameof(accessToken));
        }

        _logger = logger ?? (_ => { });

        // Đọc cấu hình từ web.config
        _sendUrl = ConfigurationManager.AppSettings["Zalo.OA.SendUrl"];
        //_appId = ConfigurationManager.AppSettings["Zalo:AppId"];
        //_secretKey = ConfigurationManager.AppSettings["Zalo:AppSecret"];

        string sql = @"SELECT Platform_API001, Platform_API002 
           FROM [A01].[dbo].[tk_Platform] 
           WHERE Platform_Code = 'THR_ZAL'";

        DB_Action d = new DB_Action();
        d.SQL_command = sql;
        d.Paramet_cm.Clear();
        d.DB_dr = d.DataReaderDB_parameters(d.SQL_command, d.Paramet_cm);
        if (d.DB_dr.HasRows)
        {
            while (d.DB_dr.Read())
            {
                _appId = d.DB_dr["Platform_API001"].ToString().Trim();
                _secretKey = d.DB_dr["Platform_API002"].ToString().Trim();
            }
        }
        d.DataReader_Dispose();

        _http = new HttpClient();
        _http.Timeout = TimeSpan.FromSeconds(15);
        // Dùng token được truyền vào
        _http.DefaultRequestHeaders.TryAddWithoutValidation("access_token", accessToken.Trim());
    }

    /// <summary>
    /// Constructor phụ, tự đọc Access Token từ web.config. Dùng cho Test nhanh.
    /// </summary>
    //public ZaloOaClient(Action<string> logger = null)
    //    : this(ConfigurationManager.AppSettings["Zalo.OA.AccessToken"], logger)
    //{
    //}

    // Trong ZaloOaClient.cs

    // Thêm constructor này vào bên dưới các constructor khác
    private ZaloOaClient(bool forRefreshOnly, Action<string> logger = null)
    {
        _logger = logger ?? (_ => { });

        // Đọc các cấu hình cần thiết
        _sendUrl = ConfigurationManager.AppSettings["Zalo.OA.SendUrl"];
        //_appId = ConfigurationManager.AppSettings["Zalo:AppId"];
        //_secretKey = ConfigurationManager.AppSettings["Zalo:AppSecret"];

        string sql = @"SELECT Platform_API001, Platform_API002 
           FROM [A01].[dbo].[tk_Platform] 
           WHERE Platform_Code = 'THR_ZAL'";

        DB_Action d = new DB_Action();
        d.SQL_command = sql;
        d.Paramet_cm.Clear();
        d.DB_dr = d.DataReaderDB_parameters(d.SQL_command, d.Paramet_cm);
        if (d.DB_dr.HasRows)
        {
            while (d.DB_dr.Read())
            {
                _appId = d.DB_dr["Platform_API001"].ToString().Trim();
                _secretKey = d.DB_dr["Platform_API002"].ToString().Trim();
            }
        }
        d.DataReader_Dispose();

        _http = new HttpClient();
        _http.Timeout = TimeSpan.FromSeconds(15);
        // KHÔNG THÊM BẤT KỲ HEADER NÀO Ở ĐÂY
    }

    // Sửa lại constructor này
    public ZaloOaClient(Action<string> logger = null)
    {
        // Dòng CŨ:
        // : this(ConfigurationManager.AppSettings["Zalo.OA.AccessToken"], logger)

        // Sửa thành Dòng MỚI:
        // Gọi đến constructor nội bộ để tạo client "sạch"
        _logger = logger ?? (_ => { });
        _sendUrl = ConfigurationManager.AppSettings["Zalo.OA.SendUrl"];
        //_appId = ConfigurationManager.AppSettings["Zalo:AppId"];
        //_secretKey = ConfigurationManager.AppSettings["Zalo:AppSecret"];

        string sql = @"SELECT Platform_API001, Platform_API002 
           FROM [A01].[dbo].[tk_Platform] 
           WHERE Platform_Code = 'THR_ZAL'";

        DB_Action d = new DB_Action();
        d.SQL_command = sql;
        d.Paramet_cm.Clear();
        d.DB_dr = d.DataReaderDB_parameters(d.SQL_command, d.Paramet_cm);
        if (d.DB_dr.HasRows)
        {
            while (d.DB_dr.Read())
            {
                _appId = d.DB_dr["Platform_API001"].ToString().Trim();
                _secretKey = d.DB_dr["Platform_API002"].ToString().Trim();
            }
        }
        d.DataReader_Dispose();

        _http = new HttpClient();
        _http.Timeout = TimeSpan.FromSeconds(15);
    }

    #endregion

    #region OAuth & Token Handling (Các hàm xử lý Token)

    /// <summary>
    /// [SERVER-SIDE] Đổi authorization code lấy cặp token đầu tiên.
    /// </summary>
    // Trong file ZaloOaClient.cs
    public async Task<(string accessToken, string refreshToken)> ExchangeCodeForTokensAsync(string code)
    {
        var formContent = new FormUrlEncodedContent(new[]
        {
        new KeyValuePair<string, string>("app_id", _appId),
        new KeyValuePair<string, string>("code", code),
        new KeyValuePair<string, string>("grant_type", "authorization_code")
    });

        var request = new HttpRequestMessage(HttpMethod.Post, $"{OAUTH_BASE_URL}/access_token");
        request.Content = formContent;
        request.Headers.Add("secret_key", _secretKey);

        DebugLog($"Exchanging code for tokens...");
        using (var response = await _http.SendAsync(request))
        {
            var body = await response.Content.ReadAsStringAsync();
            DebugLog($"Token exchange response: {body}");

            response.EnsureSuccessStatusCode();

            var tokens = JsonConvert.DeserializeObject<Dictionary<string, object>>(body);

            // Kiểm tra xem Zalo có trả về lỗi không
            if (tokens.ContainsKey("error"))
            {
                // Lấy error_description một cách an toàn
                string errorDescription = "N/A";
                if (tokens.ContainsKey("error_description"))
                {
                    errorDescription = tokens["error_description"].ToString();
                }
                throw new Exception($"Zalo returned an error while exchanging code. Error: {tokens["error"]}, Message: {errorDescription}");
            }

            // Kiểm tra xem các key token có tồn tại không
            if (!tokens.ContainsKey("access_token") || !tokens.ContainsKey("refresh_token"))
            {
                throw new KeyNotFoundException("The response from Zalo did not contain the expected access_token or refresh_token keys. Full response: " + body);
            }

            return (tokens["access_token"].ToString(), tokens["refresh_token"].ToString());
        }
    }

    /// <summary>
    /// [SERVER-SIDE] Dùng refresh token để lấy access token mới.
    /// </summary>
    // Trong file ZaloOaClient.cs

    public async Task<(string accessToken, string refreshToken)> RefreshTokensAsync(string refreshToken)
    {
        var formContent = new FormUrlEncodedContent(new[]
        {
        new KeyValuePair<string, string>("app_id", _appId),
        new KeyValuePair<string, string>("refresh_token", refreshToken),
        new KeyValuePair<string, string>("grant_type", "refresh_token")
    });

        var request = new HttpRequestMessage(HttpMethod.Post, $"{OAUTH_BASE_URL}/access_token");
        request.Content = formContent;
        request.Headers.Add("secret_key", _secretKey);

        DebugLog($"Refreshing tokens with refresh_token starting with: {refreshToken.Substring(0, 5)}...");
        using (var response = await _http.SendAsync(request))
        {
            var body = await response.Content.ReadAsStringAsync();
            DebugLog($"Token refresh response: {body}");

            response.EnsureSuccessStatusCode();

            var tokens = JsonConvert.DeserializeObject<Dictionary<string, object>>(body);

            // Kiểm tra xem Zalo có trả về lỗi không
            if (tokens.ContainsKey("error"))
            {
                string errorDescription = "N/A";
                if (tokens.ContainsKey("error_description"))
                {
                    errorDescription = tokens["error_description"].ToString();
                }
                throw new Exception($"Zalo returned an error while refreshing token. Error: {tokens["error"]}, Message: {errorDescription}");
            }

            if (!tokens.ContainsKey("access_token") || !tokens.ContainsKey("refresh_token"))
            {
                throw new KeyNotFoundException("The response from Zalo did not contain the expected access_token or refresh_token keys. Full response: " + body);
            }

            return (tokens["access_token"].ToString(), tokens["refresh_token"].ToString());
        }
    }

    #endregion

    #region Send Messages (Các hàm gửi tin)

    /// <summary>
    /// Gửi tin nhắn văn bản thuần túy.
    /// </summary>
    public async Task<OaSendSummary> PublishAsync(string title, string url, CancellationToken ct, List<string> targetUserIds = null)
    {
        DebugLog($"OA PublishAsync begin. title='{title}', url='{url}'");

        //var ids = GetAllZaloUserIds();
        //var idList = (ids ?? Enumerable.Empty<string>()).ToList();
        //DebugLog("Resolved " + idList.Count + " recipients from DB.");


        List<string> idList;

        // --- LOGIC MỚI THÊM VÀO ---
        if (targetUserIds != null && targetUserIds.Count > 0)
        {
            // Nếu có danh sách chỉ định (theo phòng ban) thì dùng danh sách đó
            idList = targetUserIds;
            DebugLog("Sending to SPECIFIC list of " + idList.Count + " recipients.");
        }
        else
        {
            // Nếu không (gửi All), thì dùng hàm lấy tất cả như cũ
            var ids = GetAllZaloUserIds();
            idList = (ids ?? Enumerable.Empty<string>()).ToList();
            DebugLog("Sending to ALL " + idList.Count + " recipients from DB.");
        }
        // ---------------------------


        int ok = 0, fail = 0;
        Exception firstSeriousException = null; // Biến để lưu lỗi nghiêm trọng đầu tiên

        foreach (var uid in idList)
        {
            //var payload = new { recipient = new { user_id = uid }, message = new { text = title + "\n" + url } };
            // Đảm bảo title và url không rỗng
            // Đảm bảo title và url không rỗng
            string displayTitle = string.IsNullOrWhiteSpace(title) ? "Thông báo mới" : title;
            string imageUrl = "https://www.erpking.com.tw/images/logo.png";

            var payload = new
            {
                recipient = new { user_id = uid },
                message = new
                {
                    // Đưa URL vào đây để bản PC không có nút vẫn click được
                    text = displayTitle + "\nLink chi tiết: " + url,
                    //    attachment = new
                    //    {
                    //        type = "template",
                    //        payload = new
                    //        {
                    //            template_type = "media",
                    //            elements = new object[]
                    //{
                    //    new {
                    //        media_type = "image",
                    //        url = imageUrl
                    //    }
                    //},
                    //            buttons = new object[]
                    //{
                    //    new {
                    //        title = "Xem chi tiết",
                    //        type = "oa.open.url",
                    //        payload = new { url = url }
                    //    },
                    //    new {
                    //        title = "Xác nhận đã nhận",
                    //        type = "oa.query.show",
                    //        payload = "Tôi đã nhận được: " + displayTitle
                    //    }
                    //}
                    //        }
                    //    }

                    attachment = new
                    {
                        type = "template",
                        payload = new
                        {
                            template_type = "media",
                            elements = new object[] {
                                new { media_type = "image", url = imageUrl }
                            },
                            buttons = new object[] {
                                new {
                                    title = "Xác nhận đã nhận", // Nút quan trọng nhất
                                    type = "oa.query.show",
                                    payload = "Đã nhận: " + displayTitle
                                }
                            }
                        }
                    }

                }
            };

            var json = JsonConvert.SerializeObject(payload);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            try
            {
                DebugLog("POST -> " + _sendUrl + " uid=" + uid);
                using (var resp = await _http.PostAsync(_sendUrl, content, ct).ConfigureAwait(false))
                {
                    var body = await resp.Content.ReadAsStringAsync().ConfigureAwait(false);
                    DebugLog("RESP uid=" + uid + " status=" + (int)resp.StatusCode + " body=" + body);

                    if (resp.IsSuccessStatusCode && (body.Contains("\"error\":0") || body.Contains("\"err\":0")))
                        ok++;
                    else
                    {
                        fail++;
                        // Nếu lỗi là do token, hãy lưu lại để ném ra ngoài sau
                        //if (body.Contains("-216") || (int)resp.StatusCode == 401)
                        //{
                        //    if (firstSeriousException == null)
                        //    {
                        //        firstSeriousException = new HttpRequestException($"Zalo API returned a token-related error. Status: {(int)resp.StatusCode}, Body: {body}");
                        //    }
                        //}

                        if (firstSeriousException == null)
                        {
                            firstSeriousException = new HttpRequestException($"Zalo API Error: {body}");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                DebugLog("EX uid=" + uid + " ex=" + ex);
                fail++;
                if (firstSeriousException == null)
                {
                    firstSeriousException = ex; // Lưu lại lỗi mạng hoặc lỗi khác
                }
            }
        }

        // --- NÉM LỖI RA NGOÀI NẾU CẦN ---
        // Nếu tất cả các request đều thất bại và có lỗi nghiêm trọng, hãy ném nó ra ngoài
        // để logic refresh token có thể bắt được.
        if (fail > 0 && ok == 0 && firstSeriousException != null)
        {
            DebugLog("PublishAsync failed with a serious error. Throwing exception to trigger refresh logic.");
            throw firstSeriousException;
        }
        // ===================================

        DebugLog("OA PublishAsync done. success=" + ok + ", failed=" + fail);
        return new OaSendSummary { Success = ok, Failed = fail, Message = "" };
    }

    /// <summary>
    /// Gửi tin nhắn dạng List Template có nút bấm.
    /// </summary>
    /// <summary>
    /// Gửi tin nhắn dạng List Template có nút bấm. (PHIÊN BẢN SỬA LỖI CUỐI CÙNG)
    /// </summary>
    // Trong ZaloOaClient.cs
    public async Task<OaSendSummary> PublishAsMediaTemplateAsync(string title, string url, string thumbUrl, string subtitle, CancellationToken ct)
    {
        DebugLog($"OA PublishAsMediaTemplateAsync begin. title='{title}', url='{url}'");

        var ids = GetAllZaloUserIds();
        var idList = (ids ?? Enumerable.Empty<string>()).ToList();

        int ok = 0, fail = 0;
        foreach (var uid in idList)
        {
            // === PAYLOAD CHO MEDIA TEMPLATE - ĐƠN GIẢN VÀ ĐÁNG TIN CẬY HƠN ===
            var payload = new
            {
                recipient = new { user_id = uid },
                message = new
                {
                    attachment = new
                    {
                        type = "template",
                        payload = new
                        {
                            template_type = "media",
                            elements = new[]
                            {
                        new
                        {
                            title = title,
                                subtitle = subtitle,
                                thumb_url = thumbUrl,
                                default_action = new
                                {
                                    type = "oa.open.url",
                                    url = url
                                }
                        }
                    }
                        }
                    }
                }
            };
            // =================================================================

            var json = JsonConvert.SerializeObject(payload);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            try
            {
                DebugLog("FINAL JSON SENT -> " + json);
                using (var resp = await _http.PostAsync(_sendUrl, content, ct).ConfigureAwait(false))
                {
                    var body = await resp.Content.ReadAsStringAsync().ConfigureAwait(false);
                    DebugLog("RESP uid=" + uid + " status=" + (int)resp.StatusCode + " body=" + body);
                    if (resp.IsSuccessStatusCode && body.Contains("\"error\":0"))
                        ok++;
                    else
                        fail++;
                }
            }
            catch (Exception ex)
            {
                DebugLog("EX uid=" + uid + " ex=" + ex);
                fail++;
            }
        }
        DebugLog("OA PublishAsMediaTemplateAsync done. success=" + ok + ", failed=" + fail);
        return new OaSendSummary { Success = ok, Failed = fail };
    }


    #endregion

    #region Helpers - Get user ID

    private void DebugLog(string msg)
    {
        var line = $"[{DateTime.Now:HH:mm:ss.fff}] {msg}";
        Debug.WriteLine(line);
        _logger(line);
    }

    //private IEnumerable<string> GetAllZaloUserIds()
    //{
    //    var list = new List<string>();

    //    // === TẠM THỜI HARDCODE USER ID CỦA BẠN ĐỂ TEST ===
    //    // Thay thế chuỗi số bên dưới bằng Zalo ID chính xác của bạn,
    //    // cái mà bạn đã test thành công trên API Explorer.
    //    string myTestZaloId = "7313422410493237134";
    //    list.Add(myTestZaloId);

    //    DebugLog("GetAllZaloUserIds -> TESTING with 1 hardcoded user ID: " + myTestZaloId);

    //    return list;
    //}

    private IEnumerable<string> GetAllZaloUserIds()
    {
        var list = new List<string>();

        DB_Action d1 = new DB_Action();
        // === CÂU LỆNH SQL ĐÃ ĐƯỢC CẢI TIẾN ===
        d1.SQL_command = @"
        SELECT s.USR303
        FROM dbo.BASUSR s
        WHERE 
            -- Điều kiện 1: Chỉ lấy những người có Zalo ID (không rỗng)
            s.USR303 IS NOT NULL AND s.USR303 != '' 
            
            -- Điều kiện 2 (Gợi ý): Chỉ lấy những người dùng đang hoạt động
            -- AND s.UserStatus = 1  -- <<< HÃY THAY 'UserStatus' BẰNG TÊN CỘT TRẠNG THÁI THỰC TẾ TRONG BẢNG BASUSR CỦA BẠN
    ";
        d1.Paramet_cm.Clear();

        d1.DB_dr = d1.DataReaderDB_parameters(d1.SQL_command, d1.Paramet_cm);
        if (d1.DB_dr.HasRows)
        {
            while (d1.DB_dr.Read())
            {
                var uid = Convert.ToString(d1.DB_dr["USR303"]);
                // Kiểm tra IsNullOrWhiteSpace vẫn nên giữ lại để đảm bảo an toàn
                if (!string.IsNullOrWhiteSpace(uid))
                    list.Add(uid);
            }
        }
        d1.DataReader_Dispose();

        DebugLog("GetAllZaloUserIds -> Found " + list.Count + " valid recipients from DB.");
        return list;
    }

    public void Dispose()
    {
        _http?.Dispose();
    }

    #endregion
}