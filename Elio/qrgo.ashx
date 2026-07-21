<%@ WebHandler Language="C#" Class="qrgo" %>
using System;
using System.Web;
using System.Web.Caching;
using System.Text.RegularExpressions;

public class qrgo : IHttpHandler
{
    private const string KEY_PREFIX = "qr:tok:";

    private static string CreateOneTimeToken(string target, TimeSpan ttl)
    {
        var tok = Guid.NewGuid().ToString("N");
        HttpRuntime.Cache.Insert(
            KEY_PREFIX + tok,
            target,
            null,
            DateTime.UtcNow.Add(ttl),
            Cache.NoSlidingExpiration
        );
        return tok;
    }

    private static bool ConsumeOneTimeToken(string token, out string target)
    {
        target = null;
        if (string.IsNullOrWhiteSpace(token)) return false;
        string key = KEY_PREFIX + token;
        var val = HttpRuntime.Cache.Get(key) as string;
        if (val == null) return false;
        HttpRuntime.Cache.Remove(key); // one-time
        target = val;
        return true;
    }


    private static bool LooksLikePrefetchOrBot(HttpRequest req)
{
    var h  = req.Headers;
    string ua = h["User-Agent"] ?? "";

    // 1) User-Agent của preview/bot
    if (Regex.IsMatch(ua, "(facebookexternalhit|Twitterbot|Slackbot|Discordbot|WhatsApp|Line|Zalo|Telegram|Preview|bot|crawler|spider|okhttp)", RegexOptions.IgnoreCase))
        return true;

    // 2) Header 'Purpose'/'X-Purpose'/'X-Moz' báo prefetch/preview
    string purpose = h["Purpose"] ?? h["X-Purpose"] ?? h["X-Moz"] ?? "";
    if (purpose.Equals("prefetch", StringComparison.OrdinalIgnoreCase) ||
        purpose.Equals("preview",  StringComparison.OrdinalIgnoreCase))
        return true;

    // 3) Trình duyệt thật khi điều hướng sẽ có Sec-Fetch-Mode: navigate
    string secMode = h["Sec-Fetch-Mode"] ?? "";
    if (!string.IsNullOrEmpty(secMode))
        return !secMode.Equals("navigate", StringComparison.OrdinalIgnoreCase); // khác 'navigate' → xem là prefetch

    return false; // không có dấu hiệu → cho là điều hướng thật
}


    public void ProcessRequest(HttpContext ctx)
    {
        // chống cache ở mọi nhánh
        ctx.Response.Cache.SetCacheability(HttpCacheability.NoCache);
        ctx.Response.Cache.SetNoStore();
        ctx.Response.Cache.SetRevalidation(HttpCacheRevalidation.AllCaches);
        ctx.Response.Cache.SetExpires(DateTime.UtcNow.AddSeconds(-1));
        ctx.Response.Headers["X-qrgo"] = "diag-1"; // để chắc đang dùng đúng file

        try
        {
            string method = ctx.Request.HttpMethod;
            string action = (ctx.Request["action"] ?? "").ToLowerInvariant();
            string tokenQ = ctx.Request.QueryString["t"];

            // ===== 1) MINT: cho phép cả GET & POST để test tay =====
            bool isMint = (action == "mint") && (method == "POST" || method == "GET");
            if (isMint)
            {
                //string target = (ctx.Request["target"] ?? "https://www.google.com/").Trim();
                string target = (ctx.Request["target"] ?? "https://66b089456b35.ngrok-free.app/register.aspx").Trim();

                int ttlSec = 600; int.TryParse(ctx.Request["ttl"], out ttlSec);
                if (ttlSec <= 0 || ttlSec > 86400) ttlSec = 600;

                string token = CreateOneTimeToken(target, TimeSpan.FromSeconds(ttlSec));

                // Build URL theo host hiện tại hoặc BasePublicUrl nếu có
                string configured = System.Configuration.ConfigurationManager.AppSettings["BasePublicUrl"];
                string origin = !string.IsNullOrEmpty(configured)
                    ? configured.TrimEnd('/')
                    : ctx.Request.Url.GetLeftPart(UriPartial.Authority);

                string path = VirtualPathUtility.ToAbsolute("~/qrgo.ashx");
                string url  = origin + path + "?t=" + HttpUtility.UrlEncode(token);

                ctx.Response.ContentType = "application/json; charset=utf-8";
                ctx.Response.Write("{\"url\":\"" + url + "\",\"token\":\"" + token + "\"}");
                return;
            }

            // ===== 2) CONSUME: chỉ khi có ?t=... =====
            if (method == "GET" && !string.IsNullOrEmpty(tokenQ))
{
    // BỎ QUA prefetch/preview/bot: KHÔNG consume token
    if (LooksLikePrefetchOrBot(ctx.Request))
    {
        ctx.Response.Clear();
        ctx.Response.StatusCode = 204;                 // No Content
        ctx.Response.SuppressContent = true;           // không render body
        ctx.Response.Cache.SetCacheability(HttpCacheability.NoCache);
        ctx.ApplicationInstance.CompleteRequest();     // kết thúc pipeline, KHÔNG ném exception
        return;
    }

    string targetUrl;
    if (ConsumeOneTimeToken(tokenQ, out targetUrl))
    {
        // 302 redirect thủ công → không ném ThreadAbortException
        ctx.Response.Clear();
        ctx.Response.StatusCode = 302;
        ctx.Response.RedirectLocation = targetUrl;
        ctx.Response.Cache.SetCacheability(HttpCacheability.NoCache);
        ctx.ApplicationInstance.CompleteRequest();
        return;
    }

    // token sai/đã dùng/hết hạn
    ctx.Response.StatusCode = 410;
    ctx.Response.ContentType = "text/html; charset=utf-8";
    ctx.Response.Write("<!doctype html><html><head><meta charset='utf-8'><title>QR 已失效</title>");
    ctx.Response.Write("<style>body{font-family:system-ui,-apple-system,Segoe UI,Roboto;line-height:1.6;padding:2rem;} .card{max-width:640px;margin:auto;border:1px solid #eee;border-radius:12px;padding:24px;background:#fff}</style></head><body>");
    ctx.Response.Write("<div class='card'><h2>此 QR Code 已被使用或已過期</h2><p>請向發送者索取新的 QR。</p></div></body></html>");
    return;
}


            // ===== 3) Neither mint nor consume → trả DIAG để bạn thấy method/action/qs =====
            ctx.Response.StatusCode = 200;
            ctx.Response.ContentType = "application/json; charset=utf-8";
            ctx.Response.Write("{\"diag\":{\"method\":\"" + method + "\",\"action\":\"" + action + "\",\"t\":\"" + (tokenQ ?? "") + "\"}}");
        }
        catch (Exception ex)
        {
            ctx.Response.StatusCode = 500;
            ctx.Response.ContentType = "text/plain; charset=utf-8";
            ctx.Response.Write("qrgo error: " + ex.Message);
        }
    }

    public bool IsReusable { get { return true; } }
}
