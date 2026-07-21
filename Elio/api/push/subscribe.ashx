<%@ WebHandler Language="C#" Class="SubscribeHandler" %>
using System;
using System.IO;
using System.Web;
using System.Web.Script.Serialization;
using System.Collections.Generic;

// NOTE: Dựa theo cách bạn đang dùng DB_Action (SQL_command, Paramet_cm, DataReaderDB_parameters, DB_dr, DataReader_Dispose)
public class SubscribeHandler : IHttpHandler
{
    JavaScriptSerializer _json = new JavaScriptSerializer(); // this variable to parse json from payload

    public void ProcessRequest(HttpContext context)
    {
        context.Response.ContentType = "application/json; charset=utf-8"; // return json always is utf-8
        try
        {
            // 1) Đọc body JSON | read payload of request post > parse to json
            context.Request.InputStream.Position = 0;
            string body = new StreamReader(context.Request.InputStream).ReadToEnd();
            var obj = _json.Deserialize<Dictionary<string, object>>(body ?? "{}");

            // 2) Parse các trường cần thiết | parse field
            string userId = GetString(obj, "userId");   // account
            string ua     = GetString(obj, "ua");       // user agent of device (mobile/pc)

            // Get object subscription from request
            // Đây là dữ liệu cốt lõi để server có thể gửi Web Push về thiết bị
            var sub   = GetDict(obj, "subscription");
            if (sub == null) throw new Exception("subscription is required");

            // endpoint of device > to get notification
            string endpoint = GetString(sub, "endpoint");
            if (string.IsNullOrWhiteSpace(endpoint)) throw new Exception("endpoint is required");

            // get key encoding 
            var keys  = GetDict(sub, "keys");
            string p256dh = keys != null ? GetString(keys, "p256dh") : null;
            string auth   = keys != null ? GetString(keys, "auth")   : null;
            if (string.IsNullOrWhiteSpace(p256dh) || string.IsNullOrWhiteSpace(auth))
                throw new Exception("subscription.keys (p256dh/auth) are required");

            // 3) Upsert vào dbo.dk_WebPush (unique theo WebPush_Endpoint)
            //    Dùng MERGE + OUTPUT để lấy WebPush_ID trả về.
            // Check info in Db > if exist then update, otherwise insert
            string sql = @"
MERGE dbo.dk_WebPush AS T
USING (SELECT @Endpoint AS WebPush_Endpoint) AS S
ON (T.WebPush_Endpoint = S.WebPush_Endpoint)
WHEN MATCHED THEN
  UPDATE SET
    WebPush_UserId    = COALESCE(NULLIF(@UserId, ''), T.WebPush_UserId),
    WebPush_P256dh    = @P256dh,
    WebPush_Auth      = @Auth,
    WebPush_Ua        = NULLIF(@Ua, ''),
    WebPush_IsActive  = 1,
    --WebPush_UpdatedAt = SYSUTCDATETIME(),
    WebPush_UpdatedAt = getdate(),
    WebPush_LastError = NULL
WHEN NOT MATCHED THEN
  INSERT (WebPush_UserId,             WebPush_Endpoint, WebPush_P256dh, WebPush_Auth, WebPush_Ua,      WebPush_IsActive, WebPush_CreatedAt)
  VALUES (NULLIF(@UserId, ''),        @Endpoint,        @P256dh,        @Auth,        NULLIF(@Ua, ''), 1, getdate())
OUTPUT inserted.WebPush_ID AS Id, inserted.WebPush_Endpoint AS Endpoint;";

            long newId = 0;
            string outEndpoint = null;

            DB_Action db = new DB_Action();
            db.SQL_command = sql;
            db.Paramet_cm.Clear();
            db.Paramet_cm.Add("@UserId",   userId   ?? "");   // <- KHÔNG dùng DBNull
            db.Paramet_cm.Add("@Endpoint", endpoint ?? "");
            db.Paramet_cm.Add("@P256dh",   p256dh   ?? "");
            db.Paramet_cm.Add("@Auth",     auth     ?? "");
            db.Paramet_cm.Add("@Ua",       ua       ?? "");


            db.DB_dr = db.DataReaderDB_parameters(db.SQL_command, db.Paramet_cm);
            if (db.DB_dr != null && db.DB_dr.HasRows && db.DB_dr.Read())
            {
                // Cột alias theo OUTPUT ở trên
                object idObj = db.DB_dr["Id"];
                if (idObj != null && idObj != DBNull.Value) newId = Convert.ToInt64(idObj);
                outEndpoint = db.DB_dr["Endpoint"] as string;
            }
            db.DataReader_Dispose();

            // 4) Trả về OK | return status to client side
            context.Response.StatusCode = 200;
            context.Response.Write(_json.Serialize(new {
                ok = true,
                id = newId,
                endpoint = outEndpoint ?? endpoint,
                userId = userId
            }));
        }
        catch (Exception ex)
        {
            context.Response.StatusCode = 400;
            context.Response.Write(_json.Serialize(new {
                ok = false,
                error = ex.Message
            }));
        }
    }

    private static string GetString(Dictionary<string, object> d, string key)
        => d != null && d.ContainsKey(key) && d[key] != null ? d[key].ToString() : null;

    private static Dictionary<string, object> GetDict(Dictionary<string, object> d, string key)
        => d != null && d.ContainsKey(key) && d[key] is Dictionary<string, object> ? (Dictionary<string, object>)d[key] : null;

    public bool IsReusable { get { return false; } }
}
