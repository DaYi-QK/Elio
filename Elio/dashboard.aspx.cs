//using OlympusProject.App_Code;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;


    public partial class dashboard : System.Web.UI.Page
    {
    protected void Page_Load(object sender, EventArgs e)
    {
        string favicon = ConfigurationManager.AppSettings["Company:Logo"];
        favicon_link.Attributes["href"] = "images/" + favicon + "?v=" + favicon;

        // Giả sử đây là đoạn code bạn dùng để kiểm tra session/cookie
        bool isLoggedIn = (Session["UserAccount"] != null || Request.Cookies["LoginUser"] != null);

        if (!isLoggedIn) // IF not login yet > will redirect to login page and keep ReturnUrl to transfer back after login
        {
            // === BẮT ĐẦU LOGIC TẠO RETURNURL ĐÃ SỬA LỖI ===

            // 1. Đọc đường dẫn gốc từ Web.config
            string appRootPath = System.Configuration.ConfigurationManager.AppSettings["appendStr"] ?? "/";

            // 2. Lấy đường dẫn và query của trang hiện tại (ví dụ: /dashboard.aspx?open=notify...)
            string pagePathAndQuery = Request.Url.PathAndQuery;

            // 3. Xóa bỏ appRootPath khỏi pagePathAndQuery để tránh lặp lại (nếu có)
            //    Ví dụ: nếu pagePathAndQuery là "/bpm/dashboard.aspx", nó sẽ trở thành "/dashboard.aspx"
            if (pagePathAndQuery.StartsWith(appRootPath, StringComparison.OrdinalIgnoreCase))
            {
                //pagePathAndQuery = pagePathAndQuery.Substring(appRootPath.Length - 1);
                pagePathAndQuery = pagePathAndQuery.Substring(appRootPath.Length);
            }
            if (!pagePathAndQuery.StartsWith("/"))
            {
                pagePathAndQuery = "/" + pagePathAndQuery;
            }

            // 4. Xây dựng lại URL một cách chính xác và đầy đủ
            string fullReturnUrl = appRootPath.TrimEnd('/') + pagePathAndQuery;

            // 5. Tạo URL login
            string loginUrl = $"{appRootPath.TrimEnd('/')}/login.aspx?ReturnUrl={HttpUtility.UrlEncode(fullReturnUrl)}";
            //string loginUrl = $"{appRootPath.TrimEnd('/')}/login.aspx";


            // 6. Chuyển hướng
            Response.Redirect(loginUrl);
            return;

        }

        // Check if mobile request > redirect to mobile layout else continue desktop logic
        if (IsMobileRequest())
        {
            // 1. Đọc "mệnh lệnh" detail_id
            string detailId = Request.QueryString["detail_id"];

            // 2. Lấy đường dẫn gốc của ứng dụng
            string configPath = System.Configuration.ConfigurationManager.AppSettings["appendStr"] ?? "";
            // Loại bỏ dấu / ở đầu và cuối để lấy tên thư mục sạch (ví dụ: "bpm")
            string cleanFolder = configPath.Trim('/');

            // Tạo tiền tố URL chuẩn: Nếu có thư mục thì thành "/bpm/", nếu rỗng thì thành "/"
            string urlPrefix = string.IsNullOrEmpty(cleanFolder) ? "/" : $"/{cleanFolder}/";

            string targetPage;

            // 3. Quyết định trang đích cho mobile
            if (!string.IsNullOrEmpty(detailId))
            {
                targetPage = $"{urlPrefix}Notify_detail_mobile.aspx?id={detailId}";
            }
            else
            {
                targetPage = $"{urlPrefix}Notify_mobile.aspx" + Request.Url.Query;
            }


            Response.Redirect(targetPage);

            return;

        }
        else
        {
            // Logic cũ của bạn: Nếu là desktop mà đang ở Notify_mobile thì chuyển về dashboard
            if (Request.Url.AbsolutePath.EndsWith("Notify_mobile.aspx", StringComparison.OrdinalIgnoreCase))
            {
                string appRootPath = System.Configuration.ConfigurationManager.AppSettings["appendStr"] ?? "/";
                string desktopUrl = $"{appRootPath}/dashboard.aspx";
                Response.Redirect(desktopUrl + Request.Url.Query);
                return;
            }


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
    /// 檢查[權限]
    /// </summary>
    [WebMethod]
        public static string CheckPermissions(Dictionary<string, string> postData)
        {
            ck cks = new ck();
            Set_Cookies setCookies = new Set_Cookies();
            try
            {
                string account = setCookies.GetFromCookie("LoginUser", "Account");
                string menu = postData.Values.First().ToString();
                int action = Convert.ToInt16(postData.Values.Last().ToString());

                if (cks.ck_Permissions(account, menu, action))
                    return "1";
                else
                    return "0";

            }
            catch (Exception e)
            {
                return e.Message.ToString();
                throw;
            }
        }
    }
