using DocumentFormat.OpenXml.Wordprocessing;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net.Mail;
using System.Net.Mime;
using System.Threading;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.UI;
using System.Web.UI.WebControls;


using System.Net.Http;
using System.Text;
using System.Threading.Tasks;



public partial class TestPage : System.Web.UI.Page
{

    private static string _smartSignUserName = "0309612872-999-119";
    private static string _smartSignPassword = "0309612872-999-119";

    // biến này dùng class SmartSignTokenState để lưu các field token phù hợp
    private static SmartSignTokenState _currentTokenState = null;



    protected void Page_Load(object sender, EventArgs e)
    {

    }


    //string userName = "0309612872-999-119";
    //string password = "0309612872-999-119";

    protected async void btnSubmit_Click(object sender, EventArgs e)
    {
        try
        {
            string responseText = await CreateInvoiceAsync();

            Response.Write("<pre>");
            Response.Write("CreateInvoice thành công" + Environment.NewLine);
            Response.Write(Server.HtmlEncode(responseText));
            Response.Write("</pre>");
        }
        catch (Exception ex)
        {
            Response.Write("<pre style='color:red;'>");
            Response.Write("CreateInvoice thất bại" + Environment.NewLine);
            Response.Write(Server.HtmlEncode(ex.Message));
            Response.Write("</pre>");
        }
    }

    #region Token - refesh token - login

    private string ToShortToken(string token)
    {
        if (string.IsNullOrWhiteSpace(token))
            return "(rỗng)";

        if (token.Length <= 30)
            return token;

        return token.Substring(0, 15) + " ... " + token.Substring(token.Length - 15);
    }


    public class SmartSignSigninRequest
    {
        public string UserName { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }


    public class SmartSignSigninResponse
    {
        public object Customer { get; set; }
        public object User { get; set; }
        public SmartSignAuthorizationToken AuthorizationToken { get; set; }
    }

    public class SmartSignAuthorizationToken
    {
        public string AccessToken { get; set; } = string.Empty;
        public int AccessTokenExpiresIn { get; set; }
        public string RefreshToken { get; set; } = string.Empty;
    }


    public class SmartSignErrorResponse
    {
        public string Message { get; set; } = string.Empty;
    }


    public class SmartSignLoginResult
    {
        public string AccessToken { get; set; } = string.Empty;
        public string RefreshToken { get; set; } = string.Empty;
        public int ExpiresIn { get; set; }
    }


    // class này để lưu token so sánh khi gửi api
    public class SmartSignTokenState
    {
        public string AccessToken { get; set; } = string.Empty;
        public string RefreshToken { get; set; } = string.Empty;
        public DateTime AccessTokenExpiresAt { get; set; }
    }



    // hàm này để kiểm tra đăng nhập và lấy token
    private async Task<SmartSignSigninResponse> SigninSmartSignAsync(string userName, string password)
    {
        //string baseUrl = "https://apiehd.smartsign.com.vn/";    // real-api
        string baseUrl = "https://demo-apiehd.smartsign.com.vn/"; // demo=-api

        string endpoint = "api/Authenticate/Signin";
        string fullUrl = baseUrl.TrimEnd('/') + "/" + endpoint.TrimStart('/');

        using (var client = new HttpClient())
        using (var request = new HttpRequestMessage(HttpMethod.Post, fullUrl))
        {
            var formData = new List<KeyValuePair<string, string>>
        {
            new KeyValuePair<string, string>("UserName", userName),
            new KeyValuePair<string, string>("Password", password)
        };

            request.Content = new FormUrlEncodedContent(formData);

            HttpResponseMessage response = await client.SendAsync(request);
            string responseText = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                throw new Exception("Gọi API đăng nhập thất bại. HTTP Status: "
                    + (int)response.StatusCode + " - " + response.ReasonPhrase
                    + " | Response: " + responseText);
            }

            var serializer = new JavaScriptSerializer();

            // 1. Nếu response có Message thì xem là response lỗi
            SmartSignErrorResponse errorObj = null;
            try
            {
                errorObj = serializer.Deserialize<SmartSignErrorResponse>(responseText);
            }
            catch
            {
                errorObj = null;
            }

            if (errorObj != null && !string.IsNullOrWhiteSpace(errorObj.Message))
            {
                throw new Exception("SmartSign trả về lỗi: " + errorObj.Message);
            }

            // 2. Không phải lỗi thì mới parse theo response thành công
            SmartSignSigninResponse result = null;
            try
            {
                result = serializer.Deserialize<SmartSignSigninResponse>(responseText);
            }
            catch (Exception ex)
            {
                throw new Exception("Không parse được response đăng nhập. Raw response: " + responseText + " | " + ex.Message);
            }

            if (result == null)
            {
                throw new Exception("Response đăng nhập rỗng.");
            }

            if (result.AuthorizationToken == null ||
                string.IsNullOrWhiteSpace(result.AuthorizationToken.AccessToken))
            {
                throw new Exception("Response không có AuthorizationToken hợp lệ. Raw response: " + responseText);
            }

            return result;
        }
    }



    // hàm này dùng chung sau khi đã login để gọi các api khác
    private HttpRequestMessage CreateAuthorizedRequest(HttpMethod method, string url, string accessToken)
    {
        if (string.IsNullOrWhiteSpace(url))
            throw new Exception("URL request không được để trống.");

        if (string.IsNullOrWhiteSpace(accessToken))
            throw new Exception("AccessToken không được để trống.");

        var request = new HttpRequestMessage(method, url);
        request.Headers.Add("Authorization", "Token " + accessToken);

        return request;
    }



    // hàm trung gian để lấy kết quả của SigninSmartSignAsync (dùng trong button submit)
    private async Task<SmartSignLoginResult> LoginAndGetTokenAsync(string userName, string password)
    {
        SmartSignSigninResponse signinResponse = await SigninSmartSignAsync(userName, password);

        if (signinResponse == null)
            throw new Exception("Không nhận được dữ liệu đăng nhập từ SmartSign.");

        if (signinResponse.AuthorizationToken == null)
            throw new Exception("SmartSign không trả về AuthorizationToken.");

        if (string.IsNullOrWhiteSpace(signinResponse.AuthorizationToken.AccessToken))
            throw new Exception("SmartSign không trả về AccessToken hợp lệ.");

        return new SmartSignLoginResult
        {
            AccessToken = signinResponse.AuthorizationToken.AccessToken,
            RefreshToken = signinResponse.AuthorizationToken.RefreshToken ?? "",
            ExpiresIn = signinResponse.AuthorizationToken.AccessTokenExpiresIn
        };
    }



    private async Task<string> SendAuthorizedRequestAsync(HttpRequestMessage request)
    {
        if (request == null)
            throw new Exception("Request không được để null.");

        using (var client = new HttpClient())
        {
            HttpResponseMessage response = await client.SendAsync(request);
            string responseText = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                throw new Exception(
                    "Gọi API thất bại. HTTP Status: "
                    + (int)response.StatusCode + " - " + response.ReasonPhrase
                    + " | Response: " + responseText);
            }

            return responseText;
        }
    }



    // hàm này dùng để xác thực api token khi gửi request
    private async Task<string> CallAuthorizedApiAsync(
    string userName,
    string password,
    HttpMethod method,
    string fullUrl)
    {
        if (string.IsNullOrWhiteSpace(fullUrl))
            throw new Exception("URL API không được để trống.");

        SmartSignLoginResult loginResult = await LoginAndGetTokenAsync(userName, password); // check login và lấy token - tự gàn vào class

        HttpRequestMessage request = CreateAuthorizedRequest(method, fullUrl, loginResult.AccessToken); // nếu thành công thì tạo request

        string responseText = await SendAuthorizedRequestAsync(request); // gửi request lên api để xác thực

        return responseText;
    }




    // hàm này để lấy lại access token bằng refesh token (cả 2 giá trị này đều đã lấy được sau khi get từ login phía trên)
    private async Task<SmartSignAuthorizationToken> GetAccessTokenByRefreshTokenAsync(string refreshToken)
    {
        string baseUrl = "https://demo-apiehd.smartsign.com.vn/";
        string endpoint = "api/Authenticate/GetAccessToken";
        string fullUrl = baseUrl.TrimEnd('/') + "/" + endpoint.TrimStart('/');

        HttpRequestMessage request = CreateAuthorizedRequest(HttpMethod.Get, fullUrl, refreshToken);

        string responseText = await SendAuthorizedRequestAsync(request);

        var serializer = new JavaScriptSerializer();
        SmartSignAuthorizationToken result = serializer.Deserialize<SmartSignAuthorizationToken>(responseText);

        if (result == null || string.IsNullOrWhiteSpace(result.AccessToken))
        {
            throw new Exception("Không parse được dữ liệu GetAccessToken. Raw response: " + responseText);
        }

        return result;
    }


    // hàm này để tạo lại refesh token bằng refesh token cũ 
    private async Task<SmartSignAuthorizationToken> GetRefreshTokenAsync(string refreshToken)
    {
        string baseUrl = "https://demo-apiehd.smartsign.com.vn/";
        string endpoint = "api/Authenticate/GetRefreshToken";
        string fullUrl = baseUrl.TrimEnd('/') + "/" + endpoint.TrimStart('/');

        HttpRequestMessage request = CreateAuthorizedRequest(HttpMethod.Get, fullUrl, refreshToken);

        string responseText = await SendAuthorizedRequestAsync(request);

        var serializer = new JavaScriptSerializer();
        SmartSignAuthorizationToken result = serializer.Deserialize<SmartSignAuthorizationToken>(responseText);

        if (result == null || string.IsNullOrWhiteSpace(result.RefreshToken))
        {
            throw new Exception("Không parse được dữ liệu GetRefreshToken. Raw response: " + responseText);
        }

        return result;
    }




    // hàm này để check xem biến _currentTokenState có token chưa, nếu có thì còn hạn ko?
    // return: true > token expired ; false: token can still use, dont need call api refesh
    private bool IsAccessTokenExpiringSoon()
    {
        if (_currentTokenState == null)
            return true;

        if (string.IsNullOrWhiteSpace(_currentTokenState.AccessToken))
            return true;

        if (_currentTokenState.AccessTokenExpiresAt == DateTime.MinValue)
            return true;

        return DateTime.Now >= _currentTokenState.AccessTokenExpiresAt.AddMinutes(-2); // check expired before 2 minute
    }




    // Check token & token expired
    private async Task<SmartSignTokenState> EnsureValidTokenAsync(string userName, string password)
    {
        // 1. Chưa có token => login mới
        if (_currentTokenState == null || string.IsNullOrWhiteSpace(_currentTokenState.AccessToken))
        {
            SmartSignLoginResult loginResult = await LoginAndGetTokenAsync(userName, password);

            _currentTokenState = new SmartSignTokenState
            {
                AccessToken = loginResult.AccessToken,
                RefreshToken = loginResult.RefreshToken,
                AccessTokenExpiresAt = DateTime.Now.AddMinutes(loginResult.ExpiresIn)
            };

            return _currentTokenState;
        }

        // 2. Token sắp hết hạn => dùng RefreshToken xin AccessToken mới
        if (IsAccessTokenExpiringSoon())
        {
            SmartSignAuthorizationToken refreshResult =
                await GetAccessTokenByRefreshTokenAsync(_currentTokenState.RefreshToken);

            _currentTokenState = new SmartSignTokenState
            {
                AccessToken = refreshResult.AccessToken,
                RefreshToken = string.IsNullOrWhiteSpace(refreshResult.RefreshToken)
                    ? _currentTokenState.RefreshToken
                    : refreshResult.RefreshToken,
                AccessTokenExpiresAt = DateTime.Now.AddMinutes(refreshResult.AccessTokenExpiresIn)
            };
        }

        // 3. Token còn dùng được => trả lại luôn
        return _currentTokenState;
    }


    #endregion



    #region handle create invoice request

    public class SmartSignCreateInvoiceRequest
    {
        public SmartSignTTChung TTChung { get; set; }
        public SmartSignNMua NMua { get; set; }
        public SmartSignDSHHDVu DSHHDVu { get; set; }
        public SmartSignTToan TToan { get; set; }
    }

    public class SmartSignTTChung
    {
        public string MSTCNhanh { get; set; } = string.Empty;
        public string KHMSHDon { get; set; } = string.Empty;
        public string KHHDon { get; set; } = string.Empty;
        public int SHDon { get; set; }
        public string NLap { get; set; } = string.Empty;
        public string DVTTe { get; set; } = string.Empty;
        public string TGia { get; set; } = string.Empty;
        public string HTTToan { get; set; } = string.Empty;
        public string MBMat { get; set; } = string.Empty;
        public string MNBo { get; set; } = string.Empty;
        public string PTTToan { get; set; } = string.Empty;
        public string NgayChungTu { get; set; } = string.Empty;
    }

    public class SmartSignNMua
    {
        public string Ten { get; set; } = string.Empty;
        public string MST { get; set; } = string.Empty;
        public string HVTNMHang { get; set; } = string.Empty;
        public string DChi { get; set; } = string.Empty;
        public string SDThoai { get; set; } = string.Empty;
        public string DCTDTu { get; set; } = string.Empty;
        public string STKNHang { get; set; } = string.Empty;
        public string TNHang { get; set; } = string.Empty;
        public string CMND { get; set; } = string.Empty;
    }

    public class SmartSignDSHHDVu
    {
        public List<SmartSignHHDVuItem> HHDVu { get; set; } = new List<SmartSignHHDVuItem>();
    }

    public class SmartSignHHDVuItem
    {
        public int TChat { get; set; }
        public string MHHDVu { get; set; } = string.Empty;
        public string THHDVu { get; set; } = string.Empty;
        public string DVTinh { get; set; } = string.Empty;
        public string SLuong { get; set; } = string.Empty;
        public string DGia { get; set; } = string.Empty;
        public int TLCKhau { get; set; }
        public string STCKhau { get; set; } = string.Empty;
        public string ThTien { get; set; } = string.Empty;
        public int TSuat { get; set; }
    }


    public class SmartSignTToan
    {
        public string TSuat { get; set; } = string.Empty;

        public string TgTTTKCThue { get; set; } = string.Empty;
        public string TgTSKCThue { get; set; } = string.Empty;

        public string TgTTTThue0 { get; set; } = string.Empty;
        public string TgTSTCThue0 { get; set; } = string.Empty;

        public string TgTTTThue5 { get; set; } = string.Empty;
        public string TgTThue5 { get; set; } = string.Empty;
        public string TgTSTCThue5 { get; set; } = string.Empty;

        public string TgTTTThue8 { get; set; } = string.Empty;
        public string TgTThue8 { get; set; } = string.Empty;
        public string TgTSTCThue8 { get; set; } = string.Empty;

        public string TgTTTThue10 { get; set; } = string.Empty;
        public string TgTThue10 { get; set; } = string.Empty;
        public string TgTSTCThue10 { get; set; } = string.Empty;

        public string TgTCThue { get; set; } = string.Empty;
        public string TgTThue { get; set; } = string.Empty;
        public string TTCKTMai { get; set; } = string.Empty;
        public string TgTTTBSo { get; set; } = string.Empty;
        public string TgTTTBChu { get; set; } = string.Empty;
    }



    private SmartSignCreateInvoiceRequest BuildSampleCreateInvoiceRequest()
    {
        string mbmat = Guid.NewGuid().ToString("N");
        return new SmartSignCreateInvoiceRequest
        {

            TTChung = new SmartSignTTChung
            {
                KHMSHDon = "1",
                KHHDon = "C26TCX",
                SHDon = 0,
                NLap = DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ss"),
                DVTTe = "VND",
                TGia = "1",
                HTTToan = "TM/CK",
                MBMat = mbmat,
                //MNBo = "TEST_" + DateTime.Now.ToString("yyyyMMddHHmmss"),
                //MBMat = "SmartVasTest01",
                MNBo = mbmat,
                MSTCNhanh = "",
                PTTToan = "",
                NgayChungTu = DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ss")
            },
            NMua = new SmartSignNMua
            {
                Ten = "CÔNG TY TNHH J-STAR",
                MST = "0318666264",
                HVTNMHang = "",
                DChi = "118/40 Đường TX 38, Khu Phố 3, Phường Thới An, Thành phố Hồ Chí Minh, Việt Nam",
                SDThoai = "",
                DCTDTu = "",
                STKNHang = "",
                TNHang = "",
                CMND = ""
            },
            DSHHDVu = new SmartSignDSHHDVu
            {
                HHDVu = new List<SmartSignHHDVuItem>
                {
                    new SmartSignHHDVuItem
                    {
                        TChat = 1,
                        MHHDVu = "SP001",
                        THHDVu = "Sản phẩm test",
                        DVTinh = "Cái",
                        SLuong = "1",
                        DGia = "100000",
                        TLCKhau = 0,
                        STCKhau = "0",
                        ThTien = "100000",
                        TSuat = 8
                    }
                }
            },
            TToan = new SmartSignTToan
            {
                TSuat = "8",

                TgTTTKCThue = "0",
                TgTSKCThue = "0",

                TgTTTThue0 = "0",
                TgTSTCThue0 = "0",

                TgTTTThue5 = "0",
                TgTThue5 = "0",
                TgTSTCThue5 = "0",

                TgTTTThue8 = "100000",
                TgTThue8 = "8000",
                TgTSTCThue8 = "108000",

                TgTTTThue10 = "0",
                TgTThue10 = "0",
                TgTSTCThue10 = "0",

                TgTCThue = "100000",
                TgTThue = "8000",
                TTCKTMai = "0",
                TgTTTBSo = "108000",
                TgTTTBChu = "Một trăm lẻ tám nghìn đồng"
            }
        };
    }




    private async Task<string> SendAuthorizedPostJsonAsync(string fullUrl, string accessToken, string jsonBody)
    {
        if (string.IsNullOrWhiteSpace(fullUrl))
            throw new Exception("URL API không được để trống.");

        if (string.IsNullOrWhiteSpace(accessToken))
            throw new Exception("AccessToken không được để trống.");

        if (string.IsNullOrWhiteSpace(jsonBody))
            throw new Exception("JSON body không được để trống.");

        using (var client = new HttpClient())
        using (var request = new HttpRequestMessage(HttpMethod.Post, fullUrl))
        {
            request.Headers.Add("Authorization", "Token " + accessToken);
            request.Content = new StringContent(jsonBody, Encoding.UTF8, "application/json");

            HttpResponseMessage response = await client.SendAsync(request);
            string responseText = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                throw new Exception(
                    "Gọi POST JSON thất bại. HTTP Status: "
                    + (int)response.StatusCode + " - " + response.ReasonPhrase
                    + " | Response: " + responseText);
            }

            return responseText;
        }
    }



    private async Task<string> CreateInvoiceAsync()
    {
        string baseUrl = "https://demo-apiehd.smartsign.com.vn/";
        string endpoint = "api/HDon/CreateInvoice";
        string fullUrl = baseUrl.TrimEnd('/') + "/" + endpoint.TrimStart('/');

        SmartSignTokenState tokenState = await EnsureValidTokenAsync(_smartSignUserName, _smartSignPassword);

        SmartSignCreateInvoiceRequest requestData = BuildSampleCreateInvoiceRequest();

        var serializer = new JavaScriptSerializer();
        string jsonBody = serializer.Serialize(requestData);

        string responseText = await SendAuthorizedPostJsonAsync(fullUrl, tokenState.AccessToken, jsonBody);

        return responseText;
        //return jsonBody;
    }



    #endregion

}