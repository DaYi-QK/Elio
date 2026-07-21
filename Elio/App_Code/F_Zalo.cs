using Org.BouncyCastle.Asn1.Ocsp;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for F_Zalo
/// </summary>
public class F_Zalo
{



    // [Line] 資訊
    public string ZaloLogin_AppId { get; set; }
    public string ZaloLogin_AppSecret { get; set; }
    //public int LineLogin_IsWork { get; set; }

    //public string LineMessage_ChannelSecret { get; set; }
    //public string LineMessage_token { get; set; }
    //public int LineMessage_IsWork { get; set; }

    public string ZaloLogin_CBAudNameCb { get; set; }
    //public string LineLogin_CBMemberInfo { get; set; }
    //public string LineLogin_MemberInfo { get; set; }
    //public string LineLogin_Member { get; set; }

    private readonly string _domain;

    //private static readonly string logPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "logs");


    public F_Zalo()
    {

        //string domain = GetRootDomain();
        //_domain = domain;

        ////string AppendStr = ConfigurationManager.AppSettings["appendStr"];

        ////ZaloLogin_CBAudNameCb = $"{_domain}{AppendStr}ZaloLogin/Zalo_AudNameCb.aspx"; //[後台-管理者]回調網址
        //ZaloLogin_CBAudNameCb = $"{_domain}ZaloLogin/Zalo_AudNameCb.aspx"; //[後台-管理者]回調網址

        // 1. Lấy domain và xóa dấu / ở cuối
        string domain = GetRootDomain().TrimEnd('/');

        // 2. ÉP BUỘC HTTPS: Nếu domain lấy ra là http, hãy đổi nó thành https
        if (domain.ToLower().StartsWith("http://"))
        {
            domain = "https://" + domain.Substring(7);
        }
        else if (!domain.ToLower().StartsWith("https://"))
        {
            // Trường hợp domain không có protocol (hiếm gặp)
            domain = "https://" + domain;
        }

        _domain = domain;

        // 3. Lấy bpm từ config
        string appendStr = (ConfigurationManager.AppSettings["appendStr"] ?? "").Trim('/');

        // 4. Nối chuỗi chuẩn
        if (!string.IsNullOrEmpty(appendStr))
        {
            ZaloLogin_CBAudNameCb = _domain + "/" + appendStr + "/ZaloLogin/Zalo_AudNameCb.aspx";
        }
        else
        {
            ZaloLogin_CBAudNameCb = _domain + "/ZaloLogin/Zalo_AudNameCb.aspx";
        }


    }


    //===============================================
    // 載入 [LineLogin] 資訊
    //===============================================
    public void Load_ZaloInfo()
    {
        //ZaloLogin_AppId = "1396646635603656195";
        //ZaloLogin_AppSecret = "hBBJP2U38cvtvQ5MOHIU";
        // Lấy tất cả các mã đang IsWork = 1
        string sql = @"SELECT Platform_API001, Platform_API002 
           FROM tk_Platform
           WHERE Platform_Code = 'THR_ZAL'";

        DB_Action d = new DB_Action();
        d.SQL_command = sql;
        d.Paramet_cm.Clear();
        d.DB_dr = d.DataReaderDB_parameters(d.SQL_command, d.Paramet_cm);
        if (d.DB_dr.HasRows)
        {
            while (d.DB_dr.Read())
            {
                ZaloLogin_AppId = d.DB_dr["Platform_API001"].ToString().Trim();
                ZaloLogin_AppSecret = d.DB_dr["Platform_API002"].ToString().Trim();
            }
        }
        d.DataReader_Dispose();
        // ZaloLogin_AppId = "2580455107848369371";
        // ZaloLogin_AppSecret = "Fr2awuEuBP6h6XvtsowD";
    }

    //public static string GetRootDomain()
    //{
    //    var request = HttpContext.Current.Request;
    //    if (request == null) return string.Empty;

    //    string scheme = request.Url.Scheme;                // http or https
    //    string authority = request.Url.Authority;          // mydomain.com 或 localhost:60696
    //    string rootUrl = $"{scheme}://{authority}/";       // 最終結果

    //    return rootUrl;
    //}

    public static string GetRootDomain()
    {
        string scheme = null;
        var ctx = HttpContext.Current; // Get the current HTTP context like https://abc.com/
        var req = ctx?.Request;        // Separate out the request object -> scheme, host, headers, etc.
        if (req == null) return string.Empty;

        string cfVisitor = req.Headers["CF-Visitor"];
        if (!string.IsNullOrEmpty(cfVisitor))
        {
            // CF-Visitor: {"scheme":"https"}
            if (cfVisitor.Contains("https"))
                scheme = "https";
            else
                scheme = "http";
        }
        // Ưu tiên scheme từ proxy headers |-> Proxy send attached headers (ex: https)
        scheme = req.Headers["X-Forwarded-Proto"]
                        ?? req.Headers["X-Original-Proto"]
                        ?? req.Url.Scheme;

        // Ưu tiên host từ proxy headers |-> Proxy send attached headers (ex: abc.com)
        string host = req.Headers["X-Forwarded-Host"]
                      ?? req.Headers["X-Original-Host"]
                      ?? req.Headers["Host"]
                      ?? req.Url.Authority;

        // Nếu proxy để nhiều host (comma-separated), lấy cái đầu |-> get first one only (host)
        if (host.Contains(",")) host = host.Split(',')[0].Trim();

        // Nếu có cổng forward riêng |-> If have port in request headers
        string fwdPort = req.Headers["X-Forwarded-Port"];
        string authority = host;
        if (!string.IsNullOrEmpty(fwdPort) && !host.Contains(":"))
        {
            bool isDefault = (scheme == "http" && fwdPort == "80")
                          || (scheme == "https" && fwdPort == "443");
            if (!isDefault) authority = $"{host}:{fwdPort}";
        }

        return $"{scheme}://{authority}/";
    }

}