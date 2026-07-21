using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class qrcode : System.Web.UI.Page
{
    // === 基本參數 ===
    //public int PageSize = 10;   // 預設每頁筆數
    //public int thisPage = 1;    // 預設頁碼
    public string af_Account = "";
    tool tools = new tool();

    protected void Page_Load(object sender, EventArgs e)
    {
        //GetAccountFromCookie();
        if (!IsPostBack)
        {
            GetAccountFromCookie();
        }
    }

    private void GetAccountFromCookie()
    {
        Set_Cookies setCookies = new Set_Cookies();
        string accountFromCookie = setCookies.GetFromCookie("LoginUser", "Account");

        if (!string.IsNullOrEmpty(accountFromCookie))
        {
            af_Account = accountFromCookie;
        }
        else
        {
            // Nếu không có cookie, chuyển hướng về trang đăng nhập
            Response.Redirect("login.aspx");
        }
    }

    // Check quyền của account trước khi đi đến trang review page
    private bool CheckUserPermission(string account)
    {
        // QUAN TRỌNG: Nơi định nghĩa quyền.
        // Dù chúng ta đang ở trang review, nhưng quyền được set trên trang danh sách (Menu_id = 95).
        string permissionPage = "DocumentReview_list.aspx"; // change page phù hợp

        DB_Action db = new DB_Action();

        // Câu lệnh SQL kết hợp 2 bảng để lấy thẳng giá trị quyền
        // Bạn hãy thay tên bảng và cột cho đúng
        db.SQL_command = @"
            SELECT 
                P.Permissions_Del
            FROM 
                dk_Permissions AS P
            INNER JOIN 
                dk_Menu AS M ON P.Permissions_MenuId = M.Menu_id
            WHERE 
                P.Permissions_Title = @Account 
                AND M.Menu_Path = @PageName";

        db.Paramet_cm.Clear();
        db.Paramet_cm.Add("@Account", af_Account);
        db.Paramet_cm.Add("@PageName", permissionPage);

        SqlDataReader reader = null;
        try
        {
            reader = db.DataReaderDB_parameters(db.SQL_command, db.Paramet_cm);

            // Nếu tìm thấy một dòng kết quả
            if (reader.Read())
            {
                // Lấy giá trị từ cột Permissions_Review và chuyển sang kiểu boolean
                // Convert.ToBoolean sẽ coi 1 là true, 0 là false.
                bool hasPermission = Convert.ToBoolean(reader["Permissions_Del"]);
                return hasPermission;
            }
        }
        catch (Exception ex)
        {
            // Nếu có lỗi CSDL, an toàn nhất là không cho phép
            // Bạn có thể ghi log lỗi ở đây
            return false;
        }
        finally
        {
            if (reader != null && !reader.IsClosed)
            {
                reader.Close();
            }
        }

        // Nếu không tìm thấy dòng nào (người dùng này chưa được phân quyền cho trang này)
        // -> Mặc định là không có quyền
        return false;
    }








}
