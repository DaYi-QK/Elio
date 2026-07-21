using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class LoginSetting : System.Web.UI.Page
{
    string id = "";
    tool tools = new tool();

    // 1. Khai báo biến int (Mặc định là 0 - Uncheck) - IsActive - IsWork of key
    public int IsWorkActive = 0;

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            if (Request["id"] != null)
            {
                id = tools.injection(Request["id"], "", 1, "", 0, 1, 1).ToString();
                Load_Employee(id);
            }
        }
    }

    /// <summary>
    /// 載入[第三方登入設定]內容
    /// </summary>
    /// <param name="id">id</param>
    public void Load_Employee(string id)
    {
        string d1_sql = @"
            SELECT * FROM tk_Platform
            WHERE Platform_ID=@Platform_ID AND Platform_Cate='2'";

        DB_Action d1 = new DB_Action();
        d1.SQL_command = d1_sql;
        d1.Paramet_cm.Clear();
        d1.Paramet_cm.Add("@Platform_ID", id);
        d1.DB_dr = d1.DataReaderDB_parameters(d1.SQL_command, d1.Paramet_cm);
        while (d1.DB_dr.Read())
        {
            platform_code.Text = d1.DB_dr["Platform_Code"].ToString();
            platform_name.Text = d1.DB_dr["Platform_Name"].ToString();
            platform_API001.Text = d1.DB_dr["Platform_API001"].ToString();
            platform_API002.Text = d1.DB_dr["Platform_API002"].ToString();

            // 2. Gán giá trị trực tiếp từ DB vào biến int
            // Dùng TryParse cho an toàn (tránh lỗi nếu DB null hoặc rỗng)
            int.TryParse(d1.DB_dr["Platform_IsWork"].ToString(), out IsWorkActive);
        }
        d1.DataReader_Dispose();
    }

    /// <summary>
    /// [第三方登入設定]存檔
    /// </summary>
    [WebMethod]
    public static string Save(Dictionary<string, object> postData)
    {
        Now_date time_st = new Now_date(); //系統時間
        Set_Cookies setCookies = new Set_Cookies();
        string returnStr = "";

        try
        {
            string platform_code = postData.ElementAt(0).Value.ToString();
            string platform_name = postData.ElementAt(1).Value.ToString();
            string platform_API001 = postData.ElementAt(2).Value.ToString();
            string platform_API002 = postData.ElementAt(3).Value.ToString();

            // --- THÊM MỚI: Lấy giá trị isWork ---
            // Lưu ý: Key "isWork" phải trùng với tên bạn đặt bên Javascript
            string platform_isWork = "1";
            if (postData.ContainsKey("isWork"))
            {
                platform_isWork = postData["isWork"].ToString();
            }
            // ------------------------------------

            string update_sql = "";
            DB_Action update = new DB_Action();
            update.Paramet_cm.Clear();
            update.Paramet_cm.Add("@platform_code", platform_code);
            update.Paramet_cm.Add("@platform_name", platform_name);
            update.Paramet_cm.Add("@platform_API001", platform_API001);
            update.Paramet_cm.Add("@platform_API002", platform_API002);

            // --- THÊM MỚI: Add tham số vào SQL ---
            update.Paramet_cm.Add("@platform_isWork", platform_isWork);
            // -------------------------------------

            string updateUser = setCookies.GetFromCookie("LoginUser", "Account");

            if (string.IsNullOrEmpty(updateUser))
            {
                return "登入已過期，請重新登入"; // Session expired
            }

            update.Paramet_cm.Add("@Platform_Update_User", updateUser);
            //update.Paramet_cm.Add("@Platform_Update_User", setCookies.GetFromCookie("LoginUser", "Account"));
            update.Paramet_cm.Add("@Platform_UpdateDate", time_st.Now_st_dash());

            update_sql = @"
                UPDATE tk_Platform SET
                    Platform_Name = @platform_name,
                    Platform_API001 = @platform_API001,
                    Platform_API002 = @platform_API002,
                    Platform_IsWork = @platform_isWork,
                    Platform_Update_User = @Platform_Update_User,
                    Platform_UpdateDate = @Platform_UpdateDate
                WHERE Platform_Code = @platform_code  AND Platform_Cate='2'";

            update.SQL_command = update_sql;
            //DB_Action update = new DB_Action();
            //update.SQL_command = update_sql;
            //update.Paramet_cm.Clear();
            //update.Paramet_cm.Add("@platform_code", platform_code);
            //update.Paramet_cm.Add("@platform_name", platform_name);
            //update.Paramet_cm.Add("@platform_API001", platform_API001);
            //update.Paramet_cm.Add("@platform_API002", platform_API002);

            //// --- THÊM MỚI: Add tham số vào SQL ---
            //update.Paramet_cm.Add("@platform_isWork", platform_isWork);
            //// -------------------------------------

            //update.Paramet_cm.Add("@Platform_Update_User", setCookies.GetFromCookie("LoginUser", "Account"));
            //update.Paramet_cm.Add("@Platform_UpdateDate", time_st.Now_st_dash());
            update.DB_dr = update.DataReaderDB_parameters(update.SQL_command, update.Paramet_cm);
            update.DataReader_Dispose();

            returnStr = "更新成功";
        }
        catch (Exception e)
        {
            return e.Message.ToString();
        }
        return returnStr;
    }


}