using System;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class NotifyCategory_edit : System.Web.UI.Page
{
    private string categoryId = "";
    tool tool = new tool();
    string af_Account = "";

    protected void Page_Load(object sender, EventArgs e)
    {
        GetAccountFromCookie();
        categoryId = Request.QueryString["id"];

        if (!IsPostBack)
        {
            // Edit mode
            if(categoryId != null && categoryId != "")
            {
                LoadDepartment();
                LoadCategoryData();
            }
            // Add mode
            else
            {
                SetNextSortOrder();
                LoadDepartment();

            }

        }
    }


    #region Global Function: getaccount & permissions & sortorder & load department

    private void GetAccountFromCookie()
    {
        // ... (hàm này giữ nguyên) ...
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


    // Check quyền của account trước khi đi đến trang review page
    private bool CheckUserPermission(string account)
    {
        // QUAN TRỌNG: Nơi định nghĩa quyền.
        // Dù chúng ta đang ở trang review, nhưng quyền được set trên trang danh sách (Menu_id = 95).
        string permissionPage = "NotifyCategory.aspx"; // change page phù hợp

        DB_Action db = new DB_Action();

        // Câu lệnh SQL kết hợp 2 bảng để lấy thẳng giá trị quyền
        // Bạn hãy thay tên bảng và cột cho đúng
        db.SQL_command = @"
            SELECT 
                P.Permissions_Edit
            FROM 
                dk_Permissions AS P
            INNER JOIN 
                dk_Menu AS M ON P.Permissions_MenuId = M.Menu_id
            WHERE 
                P.Permissions_Title = @Account 
                AND M.Menu_Path = @PageName";

        db.Paramet_cm.Clear();
        db.Paramet_cm.Add("@Account", account);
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
                bool hasPermission = Convert.ToBoolean(reader["Permissions_Edit"]);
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


    /// <summary>
    /// Hàm mới: Lấy thứ tự sắp xếp (SortOrder) lớn nhất hiện có, cộng thêm 1,
    /// và gán vào TextBox.
    /// </summary>
    private void SetNextSortOrder()
    {
        DB_Action d1 = new DB_Action();
        // Câu lệnh SQL để lấy giá trị SortOrder lớn nhất
        d1.SQL_command = "SELECT MAX(NotifyCategory_SortOrder) FROM dk_NotifyCategory";

        int nextSortOrder = 1; // Giá trị mặc định nếu bảng trống

        SqlDataReader reader = d1.DataReaderDB_parameters(d1.SQL_command, d1.Paramet_cm);
        if (reader.Read())
        {
            // Kiểm tra xem kết quả có phải là NULL không (trường hợp bảng trống)
            if (reader[0] != DBNull.Value)
            {
                int maxSortOrder = Convert.ToInt32(reader[0]);
                nextSortOrder = maxSortOrder + 1;
            }
        }
        reader.Close();

        // Gán giá trị tính toán được vào TextBox
        txtSortOrder.Text = nextSortOrder.ToString();
    }


    // Load department to dropdownlist
    private void LoadDepartment()
    {
        // Get lang from cookie
        string lang =
            Request.Cookies["lang"]?.Value
            ?? "en";

        string choosedept;
        switch (lang)
        {
            case "zh":
                choosedept = "-- 选择部门 --";
                break;
            case "en":
                choosedept = "-- Choose Department --";
                break;
            case "vi":
                choosedept = "-- Chọn phòng ban --";
                break;
            default:
                choosedept = "-- 选择部门 --";
                break;
        }

        DB_Action d1 = new DB_Action();
        string sql = "SELECT PTY001, PTY002 FROM BASPTY WHERE PTY010 = 'F' ORDER BY PTY001 ASC";

        d1.SQL_command = sql;
        SqlDataReader reader = d1.DataReaderDB_parameters(d1.SQL_command, d1.Paramet_cm);

        if (reader.HasRows)
        {
            ddlDeparment.DataSource = reader;
            ddlDeparment.DataTextField = "PTY002";
            ddlDeparment.DataValueField = "PTY001";
            ddlDeparment.DataBind();
        }
        reader.Close();

        ddlDeparment.Items.Insert(0, new ListItem(choosedept, "0"));
    }


    #endregion


    #region LoadData of category


    private void LoadCategoryData()
    {
        DB_Action d1 = new DB_Action();
        string sql = "SELECT * FROM dk_NotifyCategory WHERE NotifyCategory_ID = @ID";
        d1.SQL_command = sql;
        d1.Paramet_cm.Add("@ID", categoryId);
        SqlDataReader reader = d1.DataReaderDB_parameters(d1.SQL_command, d1.Paramet_cm);
        if (reader.Read())
        {
            txtCategoryCode.Text = reader["NotifyCategory_Code"].ToString();
            txtCategoryName.Text = reader["NotifyCategory_Name"].ToString();
            chkStatus.Checked = Convert.ToBoolean(reader["NotifyCategory_Status"]);
            txtSortOrder.Text = reader["NotifyCategory_SortOrder"].ToString();

            string departID = reader["NotifyCategory_DepartmentID"].ToString();

            // Set selected value cho dropdown
            ddlDeparment.SelectedValue = departID;
        }
        else
        {
            tool.HtmEnd("找不到資料 - Data not found", 2, "NotifyCategory.aspx");
        }
        reader.Close();
    }


    #endregion

    
    #region Edit mode

    /// <summary>
    /// Hàm mới: Kiểm tra xem mã danh mục đã được sử dụng bởi một BẢN GHI KHÁC chưa.
    /// </summary>
    /// <param name="categoryCode">Mã cần kiểm tra.</param>
    /// <param name="currentRecordId">ID của bản ghi hiện tại đang được sửa.</param>
    /// <returns>True nếu mã đã tồn tại ở bản ghi khác, False nếu chưa.</returns>
    private bool CheckIfCategoryCodeExistsForOtherRecord(string categoryCode, string currentRecordId)
    {
        DB_Action d1 = new DB_Action();
        // Câu lệnh SQL kiểm tra sự tồn tại, loại trừ ID hiện tại
        d1.SQL_command = "SELECT COUNT(*) FROM dk_NotifyCategory WHERE NotifyCategory_Code = @Code AND NotifyCategory_ID != @CurrentID";
        d1.Paramet_cm.Add("@Code", categoryCode);
        d1.Paramet_cm.Add("@CurrentID", currentRecordId);

        SqlDataReader reader = d1.DataReaderDB_parameters(d1.SQL_command, d1.Paramet_cm);
        if (reader.Read())
        {
            int count = Convert.ToInt32(reader[0]);
            reader.Close();
            return count > 0;
        }
        reader.Close();
        return false;
    }

    private bool CheckIfCategorySortExistsForOtherRecord(string sortorder, string currentRecordId)
    {
        DB_Action d1 = new DB_Action();
        // Câu lệnh SQL kiểm tra sự tồn tại, loại trừ ID hiện tại
        d1.SQL_command = "SELECT COUNT(*) FROM dk_NotifyCategory WHERE NotifyCategory_SortOrder = @sort AND NotifyCategory_ID != @CurrentID";
        d1.Paramet_cm.Add("@sort", sortorder);
        d1.Paramet_cm.Add("@CurrentID", currentRecordId);

        SqlDataReader reader = d1.DataReaderDB_parameters(d1.SQL_command, d1.Paramet_cm);
        if (reader.Read())
        {
            int count = Convert.ToInt32(reader[0]);
            reader.Close();
            return count > 0;
        }
        reader.Close();
        return false;
    }


    /// <summary>
    /// Hàm cập nhật đã được nâng cấp với logic kiểm tra mã trùng lặp.
    /// </summary>
    private void DB_Update_NotifyCategory()
    {
        string newCategoryCode = txtCategoryCode.Text.Trim();
        string newSortOrder = txtSortOrder.Text.Trim();


        // === BƯỚC KIỂM TRA MỚI ===
        if (CheckIfCategoryCodeExistsForOtherRecord(newCategoryCode, categoryId))
        {
            string lang = Request.Cookies["lang"]?.Value ?? "en";
            string msg;
            switch (lang)
            {
                case "zh":
                    msg = "分類代號已存在，請使用其他代號。";
                    break;
                case "vi":
                    msg = "Mã danh mục đã tồn tại";
                    break;
                default:
                    msg = "Category code already exists";
                    break;
            }
            tool.HtmEnd(msg, 1, "");
            return;
        }


        if (CheckIfCategorySortExistsForOtherRecord(newSortOrder, categoryId))
        {
            // Nếu mã đã tồn tại ở một bản ghi khác, báo lỗi
            tool.HtmEnd("(SortOrder already exists.)", 1, "");
            return;
        }

        // Nếu kiểm tra thành công, tiếp tục cập nhật
        DB_Action d1 = new DB_Action();
        string sql = "";

        // Thêm lại NotifyCategory_Code vào câu lệnh UPDATE
        sql += " UPDATE dk_NotifyCategory SET ";
        sql += "   NotifyCategory_Code = @CategoryCode, ";
        sql += "   NotifyCategory_Name = @CategoryName, ";
        sql += "   NotifyCategory_SortOrder = @SortOrder, ";
        sql += "   NotifyCategory_Status = @Status, ";
        sql += "   NotifyCategory_UpdateDate = GETDATE(), ";
        sql += "   NotifyCategory_DepartmentID = @depart ";

        // += "   NotifyCategory_UpdateUser = @UpdateUser ";
        sql += " WHERE NotifyCategory_ID = @ID ";

        d1.SQL_command = sql;

        d1.Paramet_cm.Add("@CategoryCode", newCategoryCode); // Thêm tham số mới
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

        d1.Paramet_cm.Add("@Status", (chkStatus.Checked ? "1" : "0"));
        d1.Paramet_cm.Add("@depart", ddlDeparment.SelectedValue);
        d1.Paramet_cm.Add("@ID", categoryId);

        // Logic xử lý kết quả giữ nguyên như phiên bản đã sửa lỗi trước đó
        try
        {
            string updateResult = d1.DataReaderUpdateAction_Parameter(d1.SQL_command, d1.Paramet_cm, 3);
            int affectedRows;
            bool isNumericResult = int.TryParse(updateResult, out affectedRows);

            if (!isNumericResult)
            {
                tool.HtmEnd("更新失敗 - Update Error", 2, "NotifyCategory_edit.aspx?id=" + categoryId);
            }
            else
            {
                string lang = Request.Cookies["lang"]?.Value ?? "en";
                string msg;
                switch (lang)
                {
                    case "zh":
                        msg = "更新成功。";
                        break;
                    case "vi":
                        msg = "Cập nhật thành công";
                        break;
                    default:
                        msg = "Update Success";
                        break;
                }
                tool.HtmEnd(msg, 2, "NotifyCategory.aspx");
            }
        }
        catch (Exception)
        {
            tool.HtmEnd("更新時發生嚴重錯誤 - A critical error occurred during update.", 2, "NotifyCategory_edit.aspx?id=" + categoryId);
        }
    }



    #endregion


    #region Add mode

    // kiểm tra xem categorycode đã có trong db chưa? nếu đã có ko cho thêm
    private bool CheckIfCategoryCodeExists(string categoryCode)
    {
        // ... (hàm này giữ nguyên) ...
        DB_Action d1 = new DB_Action();
        d1.SQL_command = "SELECT COUNT(*) FROM dk_NotifyCategory WHERE NotifyCategory_Code = @Code";
        d1.Paramet_cm.Add("@Code", categoryCode);
        SqlDataReader reader = d1.DataReaderDB_parameters(d1.SQL_command, d1.Paramet_cm);
        if (reader.Read())
        {
            int count = Convert.ToInt32(reader[0]);
            reader.Close();
            return count > 0;
        }
        reader.Close();
        return false;
    }


    // kiểm tra xem category_sort đã có trong db chưa? nếu đã có ko cho thêm 
    private bool CheckIfCategorySortExists(string categoryCode)
    {
        // ... (hàm này giữ nguyên) ...
        DB_Action d1 = new DB_Action();
        d1.SQL_command = "SELECT COUNT(*) FROM dk_NotifyCategory WHERE NotifyCategory_SortOrder = @Sort";
        d1.Paramet_cm.Add("@Sort", categoryCode);
        SqlDataReader reader = d1.DataReaderDB_parameters(d1.SQL_command, d1.Paramet_cm);
        if (reader.Read())
        {
            int count = Convert.ToInt32(reader[0]);
            reader.Close();
            return count > 0;
        }
        reader.Close();
        return false;
    }


    private void DB_Insert_NotifyCategory()
    {
        string categoryCode = txtCategoryCode.Text.Trim();
        string sortorder = txtSortOrder.Text.Trim();


        if (CheckIfCategoryCodeExists(categoryCode))
        {
            string lang = Request.Cookies["lang"]?.Value ?? "en";
            string msg;
            switch (lang)
            {
                case "zh":
                    msg = "分類代號已存在，請使用其他代號。";
                    break;
                case "vi":
                    msg = "Mã danh mục đã tồn tại";
                    break;
                default:
                    msg = "Category code already exists";
                    break;
            }
            tool.HtmEnd(msg, 1, "");
            return;
        }

        if (CheckIfCategorySortExists(sortorder))
        {
            //string lang = Request.Cookies["lang"]?.Value ?? "en";
            //string msg;
            //switch (lang)
            //{
            //    case "zh":
            //        msg = "分類代號已存在，請使用其他代號。";
            //        break;
            //    case "vi":
            //        msg = "Mã danh mục đã tồn tại";
            //        break;
            //    default:
            //        msg = "Category code already exists";
            //        break;
            //}
            tool.HtmEnd("(SortOrder already exists.)", 1, "");
            return;
        }

        DB_Action d1 = new DB_Action();
        string d1_sql = "";
        string d1_Status = "";

        d1_sql += " INSERT INTO dk_NotifyCategory ( ";
        d1_sql += "   NotifyCategory_Code, NotifyCategory_Name, NotifyCategory_SortOrder, NotifyCategory_Status, NotifyCategory_CreateDate, NotifyCategory_CreateUser, NotifyCategory_DepartmentID ";
        d1_sql += " ) VALUES ( ";
        d1_sql += "   @NotifyCategory_Code, @NotifyCategory_Name, @NotifyCategory_SortOrder, @NotifyCategory_Status, GETDATE(), @NotifyCategory_CreateUser, @NotifyCategory_DepartmentID ";
        d1_sql += " ) ";

        d1.SQL_command = d1_sql;

        d1.Paramet_cm.Add("@NotifyCategory_Code", categoryCode);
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

        d1.Paramet_cm.Add("@NotifyCategory_Status", (chkStatus.Checked ? "1" : "0"));

        d1.Paramet_cm.Add("@NotifyCategory_CreateUser", af_Account);

        d1.Paramet_cm.Add("@NotifyCategory_DepartmentID", ddlDeparment.SelectedValue);


        d1_Status = d1.DataReaderUpdateAction_Parameter(d1.SQL_command, d1.Paramet_cm, 1);

        int affectedRows;
        if (int.TryParse(d1_Status, out affectedRows) && affectedRows > 0)
        {
            string lang = Request.Cookies["lang"]?.Value ?? "en";
            string msg;
            switch (lang)
            {
                case "zh":
                    msg = "新增成功。";
                    break;
                case "vi":
                    msg = "Thêm thành công";
                    break;
                default:
                    msg = "Insert Success";
                    break;
            }

            tool.HtmEnd(msg, 2, "NotifyCategory.aspx");
        }
        else
        {
            tool.HtmEnd("新增失敗 - Insert Error", 2, "NotifyCategory_add.aspx");
        }
    }

    #endregion




    protected void btnSave_Click(object sender, EventArgs e)
    {
        // Edit mode
        if (categoryId != null && categoryId != "")
        {
            DB_Update_NotifyCategory();
        }
        // Add mode
        else
        {
            DB_Insert_NotifyCategory();
        }
    }


}