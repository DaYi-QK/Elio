//using OlympusProject.App_Code;
using System;
using System.Collections.Generic;
using System.EnterpriseServices.CompensatingResourceManager;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

using System.Data.SqlClient; // Cần cho SqlDataReader



public partial class NotifyCategory_edit : System.Web.UI.Page
{
    // Biến để lưu ID từ URL
    private string categoryId = "";
    string id = "";
    tool tool = new tool();

    // Các biến để kiểm tra quyền
    string af_Account = "";
    string Auditing_Name_st = "NotifyCategoryModule";

    protected void Page_Load(object sender, EventArgs e)
    {
        // Lấy tài khoản từ cookie (giống trang Add)
        GetAccountFromCookie();

        // Lấy ID từ QueryString
        if (Request.QueryString["id"] != null)
        {
            // Dùng tool.injection của bạn để làm sạch ID
            categoryId = tool.injection(Request.QueryString["id"], "", 1, "", 0, 1, 1).ToString();
        }

        if (string.IsNullOrEmpty(categoryId))
        {
            // Nếu không có ID, không thể sửa, chuyển hướng về trang danh sách
            tool.HtmEnd("無效的ID - Invalid ID", 2, "NotifyCategory.aspx");
            return;
        }

        if (!IsPostBack)
        {
            // Chỉ load dữ liệu vào form khi trang được tải lần đầu
            LoadCategoryData();
        }
    }

    /// <summary>
    /// Hàm để tải dữ liệu của một bản ghi và đổ vào các control trên form.
    /// </summary>
    private void LoadCategoryData()
    {
        // 1. Kiểm tra quyền "Xem" hoặc "Sửa" trước khi load (Giả sử action 1 là xem)
        //if (check.ck_Auditing(af_Account, Auditing_Name_st, 1) == 0)
        //{
        //    tool.HtmEnd("您沒有[查詢]權限!", 1, "");
        //    return;
        //}

        DB_Action d1 = new DB_Action();
        string sql = "SELECT * FROM dk_NotifyCategory WHERE NotifyCategory_ID = @ID";

        d1.SQL_command = sql;
        d1.Paramet_cm.Clear();
        d1.Paramet_cm.Add("@ID", categoryId);

        try
        {
            d1.DB_dr = d1.DataReaderDB_parameters(d1.SQL_command, d1.Paramet_cm);
            if (d1.DB_dr.Read())
            {
                // 2. Đổ dữ liệu vào các control
                // DropDownList mã loại
                ddlCategoryCode.SelectedValue = d1.DB_dr["NotifyCategory_Code"].ToString();

                // TextBox tên loại
                txtCategoryName.Text = d1.DB_dr["NotifyCategory_Name"].ToString();

                // TextBox thứ tự
                txtSortOrder.Text = d1.DB_dr["NotifyCategory_SortOrder"].ToString();

                // CheckBox trạng thái
                chkStatus.Checked = Convert.ToBoolean(d1.DB_dr["NotifyCategory_Status"]);
            }
            else
            {
                // Không tìm thấy bản ghi với ID này
                tool.HtmEnd("找不到資料 - Data not found", 2, "NotifyCategory.aspx");
            }
        }
        finally
        {
            d1.DataReader_Dispose();
        }
    }

    /// <summary>
    /// Sự kiện được gọi khi người dùng bấm nút "Lưu" (hoặc "Cập nhật").
    /// </summary>
    protected void btnSave_Click(object sender, EventArgs e)
    {
        // 1. Kiểm tra quyền "Sửa" (Giả sử action 3 là sửa)
        //if (check.ck_Auditing(af_Account, Auditing_Name_st, 3) == 1)
        //{
        //    // Nếu có quyền, gọi hàm để cập nhật vào DB
        //    DB_Update_NotifyCategory();
        //}
        //else
        //{
        //    tool.HtmEnd("您沒有[修改]權限!", 1, "");
        //}
        DB_Update_NotifyCategory();
    }

    /// <summary>
    /// Hàm này cập nhật dữ liệu từ form vào CSDL.
    /// </summary>
    private void DB_Update_NotifyCategory()
    {
        DB_Action d1 = new DB_Action();
        string sql = "";
        int status = 0;

        // 2. Xây dựng câu lệnh SQL UPDATE
        sql += " UPDATE dk_NotifyCategory SET ";
        sql += "   NotifyCategory_Code = @CategoryCode, ";
        sql += "   NotifyCategory_Name = @CategoryName, ";
        sql += "   NotifyCategory_SortOrder = @SortOrder, ";
        sql += "   NotifyCategory_Status = @Status, ";
        // (Tùy chọn) Cập nhật thêm người và ngày sửa
        sql += "   NotifyCategory_UpdateDate = GETDATE(), ";
        sql += "   NotifyCategory_CreateUser = @UpdateUser ";
        sql += " WHERE NotifyCategory_ID = @ID ";

        d1.SQL_command = sql;
        d1.Paramet_cm.Clear();

        // 3. Lấy giá trị từ các control và thêm vào Parameters
        d1.Paramet_cm.Add("@CategoryCode", ddlCategoryCode.SelectedValue);
        d1.Paramet_cm.Add("@CategoryName", txtCategoryName.Text.Trim());

        int orderNum;
        if (int.TryParse(txtSortOrder.Text.Trim(), out orderNum))
        {
            d1.Paramet_cm.Add("@SortOrder", orderNum.ToString());
        }
        else
        {
            d1.Paramet_cm.Add("@SortOrder", null);
        }

        d1.Paramet_cm.Add("@Status", (chkStatus.Checked ? 1 : 0).ToString());
        d1.Paramet_cm.Add("@UpdateUser", af_Account);
        d1.Paramet_cm.Add("@ID", categoryId); // Tham số quan trọng cho mệnh đề WHERE

        // 4. Thực thi câu lệnh (dùng action = 3 cho việc "Sửa")
        string updateResult = d1.DataReaderUpdateAction_Parameter(d1.SQL_command, d1.Paramet_cm, 3);

        int.TryParse(updateResult, out status);

        if (status > 0)
        {
            tool.HtmEnd("更新成功 - Update Success", 2, "NotifyCategory.aspx");
        }
        else
        {
            // Ở lại trang sửa nếu thất bại
            tool.HtmEnd("更新失敗 - Update Error", 2, "NotifyCategory_edit.aspx?id=" + categoryId);
        }
    }

    /// <summary>
    /// Hàm đọc cookie (giữ nguyên như trang Add)
    /// </summary>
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
            Response.Redirect("login.aspx");
        }
    }

}
