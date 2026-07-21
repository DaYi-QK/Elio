using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

/// <summary>
/// F_Line 的摘要描述
/// </summary>
public class F_Line
{
    // [Line] 資訊
    public string LineLogin_ChannelId { get; set; }
    public string LineLogin_ChannelSecret { get; set; }
    public int LineLogin_IsWork { get; set; }

    public string LineMessage_ChannelSecret { get; set; }
    public string LineMessage_token { get; set; }
    public int LineMessage_IsWork { get; set; }

    public string LineLogin_CBAudNameCb { get; set; }
    public string LineLogin_CBMemberInfo { get; set; }
    public string LineLogin_MemberInfo { get; set; }
    public string LineLogin_Member { get; set; }

    private readonly string _domain;

    public F_Line()
    {

        string domain = GetRootDomain();
        _domain = domain;

        LineLogin_CBAudNameCb = $"{_domain}LineLogin/Line_AudNameCb.aspx"; //[後台-管理者]回調網址
        LineLogin_CBMemberInfo = $"{_domain}LineLogin/Line_MemberInfoCb.php"; //[後台-會員資訊]回調網址
    }

    //===============================================
    // 載入 [LineLogin] 資訊
    //===============================================
    public void Load_LineInfo()
    {
        LineLogin_ChannelId = "2008241971";
        LineLogin_ChannelSecret = "d0c456831eb0aca74debe584d185fa95";
        LineLogin_IsWork = 1;
    }

    public static string GetRootDomain()
    {
        var request = HttpContext.Current.Request;
        if (request == null) return string.Empty;

        string scheme = request.Url.Scheme;                // http or https
        string authority = request.Url.Authority;          // mydomain.com 或 localhost:60696
        string rootUrl = $"{scheme}://{authority}/";       // 最終結果

        return rootUrl;
    }
}