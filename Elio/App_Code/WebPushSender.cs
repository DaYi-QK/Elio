// File: ~/App_Code/WebPushSender.cs

using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Threading.Tasks;
using System.Web.Script.Serialization;
using WebPush;

/// <summary>
/// Lớp này chứa kết quả trả về của một lần gửi push.
/// </summary>
public class PushResult
{
    public int Targeted { get; set; }
    public int Pushed { get; set; }
    public int Failed { get; set; }
    public List<string> Errors { get; set; } = new List<string>();
}

/// <summary>
/// Lớp tĩnh (static) chứa logic để gửi Web Push, có thể tái sử dụng ở bất kỳ đâu.
/// </summary>
public static class WebPushSender
{
    // Class SubRow chỉ dùng nội bộ bên trong WebPushSender
    private class SubRow
    {
        public string Id { get; set; }
        public string Endpoint { get; set; }
        public string P256dh { get; set; }
        public string Auth { get; set; }
    }

    /// <summary>
    /// Hàm chính để gửi broadcast thông báo cho tất cả người dùng đang active.
    /// </summary>
    public static PushResult SendBroadcast(string title, string body, string url, string tag)
    {
        var result = new PushResult();
        var serializer = new JavaScriptSerializer();

        // 1. Lấy tất cả các subscription đang active
        var rows = new List<SubRow>();
        try
        {
            DB_Action d = new DB_Action();
            d.SQL_command = @"SELECT WebPush_ID, WebPush_Endpoint, WebPush_P256dh, WebPush_Auth 
                              FROM dbo.dk_WebPush WHERE WebPush_IsActive = 1 ORDER BY WebPush_ID ASC;";
            d.Paramet_cm.Clear();
            SqlDataReader reader = d.DataReaderDB_parameters(d.SQL_command, d.Paramet_cm);
            if (reader != null && reader.HasRows)
            {
                while (reader.Read())
                {
                    rows.Add(new SubRow
                    {
                        Id = reader["WebPush_ID"].ToString(),
                        Endpoint = reader["WebPush_Endpoint"].ToString(),
                        P256dh = reader["WebPush_P256dh"].ToString(),
                        Auth = reader["WebPush_Auth"].ToString()
                    });
                }
            }
            d.DataReader_Dispose();
        }
        catch (Exception ex)
        {
            result.Errors.Add("Database query failed: " + ex.Message);
            result.Failed = rows.Count > 0 ? rows.Count : -1; // -1 to indicate failure before targeting
            return result;
        }


        result.Targeted = rows.Count;
        if (result.Targeted == 0)
        {
            return result;
        }

        // 2. Chuẩn bị VAPID keys
        string subject = ConfigurationManager.AppSettings["VAPID.Subject"] ?? "mailto:admin@yourdomain.com";
        string vapidPub = ConfigurationManager.AppSettings["VAPID.PublicKey"];
        string vapidPri = ConfigurationManager.AppSettings["VAPID.PrivateKey"];
        if (string.IsNullOrWhiteSpace(vapidPub) || string.IsNullOrWhiteSpace(vapidPri))
        {
            result.Errors.Add("VAPID keys are missing in Web.config");
            result.Failed = result.Targeted;
            return result;
        }

        var vapid = new VapidDetails(subject, vapidPub, vapidPri);
        var client = new WebPushClient();

        // 3. Lặp và gửi
        foreach (var r in rows)
        {
            try
            {
                string payload;
                if (r.Endpoint != null && r.Endpoint.Contains("apple.com"))
                {
                    var applePayload = new Dictionary<string, object> {
                        { "aps", new Dictionary<string, object> { { "alert", new Dictionary<string, object> { { "title", title }, { "body", body } } } } },
                        { "url", url }, { "tag", tag }
                    };
                    payload = serializer.Serialize(applePayload);
                }
                else
                {
                    var standardPayload = new Dictionary<string, object> { { "title", title }, { "body", body }, { "url", url }, { "tag", tag } };
                    payload = serializer.Serialize(standardPayload);
                }

                var sub = new PushSubscription(r.Endpoint, r.P256dh, r.Auth);
                client.SendNotification(sub, payload, vapid);
                result.Pushed++;
            }
            catch (Exception ex)
            {
                result.Failed++;
                result.Errors.Add($"ID {r.Id}: {ex.Message}");
                // Nếu muốn, có thể thêm logic cập nhật lỗi vào DB ở đây
                // SetLastError(r.Id, ex.Message);
            }
        }

        return result;
    }





    // ... (class SubRow và hàm SendBroadcast giữ nguyên ở đây) ...

    /// <summary>
    /// Hàm mới: Gửi thông báo đến một danh sách người dùng cụ thể.
    /// </summary>
    /// <param name="userIds">Danh sách các Account/UserId cần gửi đến.</param>
    /// <param name="title">Tiêu đề thông báo.</param>
    /// <param name="body">Nội dung thông báo.</param>
    /// <param name="url">URL khi click.</param>
    /// <param name="tag">Tag của thông báo.</param>
    public static PushResult SendToList(List<string> userIds, string title, string body, string url, string tag)
    {
        var result = new PushResult();
        var serializer = new JavaScriptSerializer();

        // Kiểm tra đầu vào: nếu danh sách rỗng, không làm gì cả.
        if (userIds == null || userIds.Count == 0)
        {
            return result; // Trả về kết quả rỗng (targeted=0, pushed=0...)
        }

        // 1. Xây dựng câu lệnh SQL để lấy các subscription của những user trong danh sách.
        //    Sử dụng "WHERE IN" để lọc hiệu quả.
        var rows = new List<SubRow>();
        try
        {
            DB_Action d = new DB_Action();

            // Xây dựng các tham số @p0, @p1, @p2... cho mệnh đề IN
            var parameters = new List<string>();
            for (int i = 0; i < userIds.Count; i++)
            {
                string paramName = "@p" + i;
                parameters.Add(paramName);
                d.Paramet_cm.Add(paramName, userIds[i]);
            }

            // Tạo câu lệnh SQL động với các tham số đã tạo
            // Giả sử bảng dk_WebPush có cột WebPush_UserId để lưu Account người dùng
            d.SQL_command = $@"SELECT WebPush_ID, WebPush_UserId, WebPush_Endpoint, WebPush_P256dh, WebPush_Auth 
                               FROM dbo.dk_WebPush 
                               WHERE WebPush_IsActive = 1 AND WebPush_UserId IN ({string.Join(", ", parameters)})";

            SqlDataReader reader = d.DataReaderDB_parameters(d.SQL_command, d.Paramet_cm);
            if (reader != null && reader.HasRows)
            {
                while (reader.Read())
                {
                    rows.Add(new SubRow
                    {
                        Id = reader["WebPush_ID"].ToString(),
                        Endpoint = reader["WebPush_Endpoint"].ToString(),
                        P256dh = reader["WebPush_P256dh"].ToString(),
                        Auth = reader["WebPush_Auth"].ToString()
                    });
                }
            }
            d.DataReader_Dispose();
        }
        catch (Exception ex)
        {
            result.Errors.Add("Database query for user list failed: " + ex.Message);
            result.Failed = -1;
            return result;
        }

        result.Targeted = rows.Count;
        if (result.Targeted == 0)
        {
            return result;
        }

        // 2. Chuẩn bị VAPID keys (logic giống hệt SendBroadcast)
        string subject = ConfigurationManager.AppSettings["VAPID.Subject"] ?? "mailto:admin@yourdomain.com";
        string vapidPub = ConfigurationManager.AppSettings["VAPID.PublicKey"];
        string vapidPri = ConfigurationManager.AppSettings["VAPID.PrivateKey"];
        if (string.IsNullOrWhiteSpace(vapidPub) || string.IsNullOrWhiteSpace(vapidPri))
        {
            result.Errors.Add("VAPID keys are missing in Web.config");
            result.Failed = result.Targeted;
            return result;
        }

        var vapid = new VapidDetails(subject, vapidPub, vapidPri);
        var client = new WebPushClient();

        // 3. Lặp và gửi (logic giống hệt SendBroadcast)
        foreach (var r in rows)
        {
            try
            {
                string payload;
                if (r.Endpoint != null && r.Endpoint.Contains("apple.com"))
                {
                    var applePayload = new Dictionary<string, object> {
                        { "aps", new Dictionary<string, object> { { "alert", new Dictionary<string, object> { { "title", title }, { "body", body } } } } },
                        { "url", url }, { "tag", tag }
                    };
                    payload = serializer.Serialize(applePayload);
                }
                else
                {
                    var standardPayload = new Dictionary<string, object> { { "title", title }, { "body", body }, { "url", url }, { "tag", tag } };
                    payload = serializer.Serialize(standardPayload);
                }

                var sub = new PushSubscription(r.Endpoint, r.P256dh, r.Auth);
                client.SendNotification(sub, payload, vapid);
                result.Pushed++;
            }
            catch (Exception ex)
            {
                result.Failed++;
                result.Errors.Add($"ID {r.Id}: {ex.Message}");
            }
        }

        return result;
    }




}