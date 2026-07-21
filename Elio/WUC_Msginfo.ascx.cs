using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
//using OlympusProject.App_Code;


    public partial class WUC_Msginfo : System.Web.UI.UserControl
    {
        Set_Cookies setCookies = new Set_Cookies();
        tool tools = new tool();
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btn_logout_Click(object sender, ImageClickEventArgs e)
        {
        string lang = GetLangFromCookie();
        string msg = "";

        setCookies.RemoveCookie("LoginUser", "Account");
            setCookies.RemoveCookie("LoginUser", "Name");
            setCookies.RemoveCookie("LoginUser", ""); //清除cookie集合

        switch (lang)
        {
            case "zh":
                msg = "登出成功！";
                break;
            case "en":
                msg = "Logout Success!";
                break;
            case "vi":
                msg = "Đăng xuất thành công!";
                break;
            default:
                msg = "Logout Success!";
                break;
        }

        tools.HtmEnd(msg, 2, "login.aspx");

        }

    private string GetLangFromCookie()
    {
        HttpCookie cookie = Request.Cookies["lang"];
        return cookie != null ? cookie.Value : "en"; // mặc định en
    }
}
