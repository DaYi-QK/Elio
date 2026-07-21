//using OlympusProject.App_Code;
using System;
using System.Collections.Generic;
using System.EnterpriseServices.CompensatingResourceManager;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;


    public partial class NotifyCategory_add : System.Web.UI.Page
    {
        string id = "";
        tool tool = new tool();
        ck check = new ck();

    // Giả sử các biến này được lấy từ Session hoặc context hiện tại
    string af_Account = ""; // << THAY BẰNG CÁCH LẤY TÀI KHOẢN NGƯỜI DÙNG THỰC TẾ
        //string Auditing_Name_st = "NotifyCategoryModule"; // << TÊN MODULE ĐỂ KIỂM TRA QUYỀN

    protected void Page_Load(object sender, EventArgs e)
        {
        GetAccountFromCookie(); // gọi cookie lấy account login

        if (!IsPostBack)
            {
            if (Request["id"] != null)
            {
                id = tool.injection(Request["id"], "", 1, "", 0, 1, 1).ToString();
                //Load_Employee(id);
            }
            }
        }


    /// <summary>
    /// Hàm mới để đọc cookie và gán giá trị vào biến af_Account.
    /// </summary>
    private void GetAccountFromCookie()
    {
        // 1. Khởi tạo đối tượng Set_Cookies (giống như trong hàm Login)
        Set_Cookies setCookies = new Set_Cookies();

        // 2. Gọi hàm để đọc cookie
        // Tên cookie là "LoginUser", key cần lấy là "Account"
        string accountFromCookie = setCookies.GetFromCookie("LoginUser", "Account");

        // 3. Kiểm tra xem có đọc được cookie không
        if (!string.IsNullOrEmpty(accountFromCookie))
        {
            // Nếu có, gán vào biến af_Account
            af_Account = accountFromCookie;
        }
        else
        {
            // Nếu không tìm thấy cookie (chưa đăng nhập hoặc cookie hết hạn)
            // Chuyển hướng người dùng về trang đăng nhập để đảm bảo an toàn
            Response.Redirect("login.aspx");
        }
    }



    protected void btnSave_Click(object sender, EventArgs e)
    {
        // 1. Kiểm tra validation của các control ASP.NET
        //Page.Validate();
        //Page.Validate("SaveCategory"); // Chỉ định rõ nhóm cần kiểm tra
        //if (!Page.IsValid)
        //{
        //    return; // Dừng lại nếu dữ liệu nhập không hợp lệ
        //}

        //// 2. Kiểm tra quyền hạn người dùng
        //// Giả sử bạn có một class 'check' đã được khởi tạo
        //if (check.ck_Auditing(af_Account, Auditing_Name_st, 2) == 1)
        //{
        //    // Nếu có quyền, gọi hàm để lưu vào DB
        //    DB_Insert_NotifyCategory();
        //}
        //else
        //{
        //    // Nếu không có quyền, thông báo lỗi
        //    // Giả sử bạn có một class 'tool' đã được khởi tạo
        //    tool.HtmEnd("您沒有[新增]權限!", 1, "");
        //}
        DB_Insert_NotifyCategory();
    }

    /// <summary>
    /// Hàm này chèn dữ liệu vào bảng dk_NotifyCategory với cấu trúc cột mới.
    /// </summary>
    private void DB_Insert_NotifyCategory()
    {
        DB_Action d1 = new DB_Action();
        string d1_sql = "";
        string d1_Status = "";

        // THAY ĐỔI 1: Tên bảng mới là "dk_NotifyCategory"
        // THAY ĐỔI 2: Danh sách cột mới theo hình ảnh bạn cung cấp
        d1_sql += " INSERT INTO dk_NotifyCategory ( ";
        d1_sql += "   NotifyCategory_Code, NotifyCategory_Name, NotifyCategory_SortOrder, NotifyCategory_Status, NotifyCategory_CreateDate, NotifyCategory_CreateUser ";
        d1_sql += " ) VALUES ( ";
        // THAY ĐỔI 3: Tên các tham số (parameters) cũng được cập nhật cho nhất quán
        d1_sql += "   @NotifyCategory_Code, @NotifyCategory_Name, @NotifyCategory_SortOrder, @NotifyCategory_Status, GETDATE(), @NotifyCategory_CreateUser ";
        d1_sql += " ) ";

        d1.SQL_command = d1_sql;

        // THAY ĐỔI 4: Cập nhật tên các tham số khi thêm vào collection
        d1.Paramet_cm.Add("@NotifyCategory_Code", ddlCategoryCode.SelectedValue);
        d1.Paramet_cm.Add("@NotifyCategory_Name", txtCategoryName.Text.Trim());

        int orderNum;
        if (int.TryParse(txtSortOrder.Text.Trim(), out orderNum))
        {
            d1.Paramet_cm.Add("@NotifyCategory_SortOrder", orderNum.ToString());
        }
        else
        {
            d1.Paramet_cm.Add("@NotifyCategory_SortOrder", null);
        }

        d1.Paramet_cm.Add("@NotifyCategory_Status", (chkStatus.Checked ? 1 : 0).ToString());
        d1.Paramet_cm.Add("@NotifyCategory_CreateUser", af_Account);

        // Thực thi câu lệnh
        d1_Status = d1.DataReaderUpdateAction_Parameter(d1.SQL_command, d1.Paramet_cm, 1);

        // Xử lý kết quả và thông báo cho người dùng
        int affectedRows;
        if (int.TryParse(d1_Status, out affectedRows) && affectedRows > 0)
        {
            tool.HtmEnd("新增成功 - Insert Success", 2, "NotifyCategory.aspx");
        }
        else
        {
            tool.HtmEnd("新增失敗 - Insert Error", 2, "NotifyCategory_add.aspx");
        }
    }

}
