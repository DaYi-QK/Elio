using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;

/// <summary>
/// Logger 的摘要描述
/// </summary>
public class Logger
{
    private static readonly object _lock = new object();
    public static void Write(string message, string PageName)
    {
        string logDir = HttpContext.Current.Server.MapPath("~/logs");
        string fileName = $"{PageName}_{DateTime.Now:yyyyMMdd}.log";
        string logPath = Path.Combine(logDir, fileName);

        if (!Directory.Exists(logDir))
        {
            Directory.CreateDirectory(logDir);
        }

        string log = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} - {message}";

        lock (_lock) // 避免多人同時寫入衝突
        {
            using (StreamWriter sw = new StreamWriter(logPath, true))
            {
                sw.WriteLine(log);
            }
        }
    }
}