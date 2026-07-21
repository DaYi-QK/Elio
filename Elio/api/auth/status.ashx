<%@ WebHandler Language="C#" Class="status" %>

using System;
using System.Web;
using System.Web.Script.Serialization;
using System.Text.RegularExpressions;
using System.Configuration;

// /api/auth/status.ashx
public class status : IHttpHandler {
    
    

    // Check login status > return json
    public void ProcessRequest(HttpContext ctx) {

        ctx.Response.ContentType = "application/json";

        var c = ctx.Request.Cookies["LoginUser"]; // get cookie with name LoginUser


        // get appendStr value from webconfig
        string appendStr = ConfigurationManager.AppSettings["appendStr"]; // "/" or "bpm/"
        if (!appendStr.StartsWith("/")) // if not start with / then add /
            appendStr = "/" + appendStr;
        
        // Avoid error NullReferenceException
        bool isAuth = c != null && !string.IsNullOrEmpty(c["Account"]);
        string accountValue = isAuth ? c["Account"] : null;
        
        // check request to guess device (mobile or PC)
        bool isMobile = Regex.IsMatch(ctx.Request.UserAgent ?? "", "(iphone|ipad|ipod|android)", RegexOptions.IgnoreCase);
        //string defaultUrl = isMobile ? "~/Notify_mobile.aspx" : "~/dashboard.aspx"; 
        string defaultUrl = isMobile ? "~" + appendStr + "Notify_mobile.aspx" : "~" + appendStr + "dashboard.aspx"; 


        var serializer = new JavaScriptSerializer();
        var json = serializer.Serialize(new {
            isAuth = isAuth,
            account = accountValue,
            defaultUrl = VirtualPathUtility.ToAbsolute(defaultUrl)
        });

        ctx.Response.Write(json); // return json to client
    }
 

    // Do not reuse instance handlers between requests
    public bool IsReusable {
        get {
            return false;
        }
    }
}