//using OlympusProject.App_Code;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Net;
using System.Security.Principal;
using System.Text;
using System.Web;
using System.Web.Script.Serialization; // có sẵn trong .NET Framework
using System.Web.UI;
using System.Web.UI.WebControls;


public partial class WebPushSetup : System.Web.UI.Page
{

    /// <summary>
    /// Trang khởi động: điều phối các luồng (Zalo login init/callback, refresh, logout),
    /// chuyển HTTP→HTTPS, tự vào dashboard nếu đã signed-in, và xử lý PostBack nút login.
    /// </summary>
    protected void Page_Load(object sender, EventArgs e)
    {

    }


}
