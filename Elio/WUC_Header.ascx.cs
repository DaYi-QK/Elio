using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
//using OlympusProject.App_Code;


public partial class WUC_Header : System.Web.UI.UserControl
{
    tool tools = new tool();
    Set_Cookies setCookies = new Set_Cookies();

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            CheckLogin();
        }
    }


    /// <summary>
    /// 檢查是否有登入
    /// </summary>
    public void CheckLogin()
    {
        string LoginName = setCookies.GetFromCookie("LoginUser", "Name");

        if (string.IsNullOrEmpty(LoginName))
        {
            tools.HtmEnd("請登入！", 2, "login.aspx");
        }
        else
        {
            //this.Lit_UserName.Text = LoginName;
            var name64 = LoginName;
            this.Lit_UserName.Text = Encoding.UTF8.GetString(Convert.FromBase64String(name64 ?? ""));

        }
    }
}
