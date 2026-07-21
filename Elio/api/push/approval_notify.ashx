// File: approval_notify.ashx.cs

<%@ WebHandler Language="C#" Class="ApprovalNotifyHandler" %>

using System;
using System.Web;
using System.Web.Script.Serialization;
using System.Collections.Generic;
using System.IO;

public class ApprovalNotifyHandler : IHttpHandler
{
    public void ProcessRequest(HttpContext context)
    {
        var serializer = new JavaScriptSerializer();
        context.Response.ContentType = "application/json; charset=utf-8";

        try
        {
            string body;
            using (var reader = new StreamReader(context.Request.InputStream))
            {
                body = reader.ReadToEnd();
            }

            var obj = serializer.Deserialize<Dictionary<string, object>>(body ?? "{}");

            string title = obj.ContainsKey("title") ? obj["title"].ToString() : "Thông báo";
            string msg   = obj.ContainsKey("body")  ? obj["body"].ToString()  : "Nhấn để xem chi tiết.";
            string url   = obj.ContainsKey("url")   ? obj["url"].ToString()   : "/";
            string tag   = obj.ContainsKey("tag")   ? obj["tag"].ToString()   : "notify";

            // Gọi hàm gửi push từ lớp helper
            PushResult result = WebPushSender.SendBroadcast(title, msg, url, tag);

            // Trả về kết quả
            context.Response.Write(serializer.Serialize(new {
                ok = true,
                targeted = result.Targeted,
                pushed = result.Pushed,
                failed = result.Failed,
                errors = result.Errors
            }));
        }
        catch (Exception ex)
        {
            context.Response.StatusCode = 500;
            context.Response.Write(serializer.Serialize(new { ok = false, error = ex.Message }));
        }
    }

    public bool IsReusable { get { return false; } }
}