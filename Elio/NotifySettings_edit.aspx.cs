using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class NotifySettings_edit : System.Web.UI.Page
{
    // Biến toàn cục để lưu ID của thông báo đang được sửa
    private int notifyId = 0;
    tool tools = new tool();
    string af_Account = "";

    protected void Page_Load(object sender, EventArgs e)
    {
        GetAccountFromCookie();

        // get id from query then assign to notifyId
        int.TryParse(Request.QueryString["id"], out notifyId);

        if (!IsPostBack)
        {
            if (notifyId > 0) // Edit mode
            {
                LoadCategories(); // Tải danh sách danh mục
                LoadNotificationData(); // Tải dữ liệu của thông báo để fill vào form
            }
            else // new mode
            {
                LoadCategories();
            }
        }
    }


    #region Global Function: GetAccount | Permissions

    // get account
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
        string permissionPage = "NotifySettings.aspx"; // change page phù hợp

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

    #endregion

    private void LoadCategories2()
    {
        DB_Action db = new DB_Action();
        db.SQL_command = @"SELECT NotifyCategory_ID, (NotifyCategory_Name + ' (' + NotifyCategory_Code + ')') AS DisplayName 
                       FROM dk_NotifyCategory 
                       WHERE NotifyCategory_Status = 1 
                       ORDER BY NotifyCategory_SortOrder ASC, NotifyCategory_Name ASC";

        // Xóa dòng này: db.Paramet_cm.Clear(); vì nó không cần thiết khi Paramet_cm mới được khởi tạo và rỗng.

        // SỬA Ở ĐÂY:
        // Gọi DataReaderDB_parameters và truyền vào db.Paramet_cm (lúc này đang rỗng)
        db.DB_dr = db.DataReaderDB_parameters(db.SQL_command, db.Paramet_cm);

        ddlCategory.DataSource = db.DB_dr;
        ddlCategory.DataTextField = "DisplayName";
        ddlCategory.DataValueField = "NotifyCategory_ID";
        ddlCategory.DataBind();

        ddlCategory.Items.Insert(0, new ListItem("請選擇公告分類", ""));

        db.DataReader_Dispose();
    }

    // Load category depend on account
    private void LoadCategories()
    {
        DB_Action d1 = new DB_Action();
        string d1_sql = "";

        d1_sql += @"
            SELECT 
                C.NotifyCategory_Code, 
                (C.NotifyCategory_Name + ' (' + C.NotifyCategory_Code + ')') AS CategoryDisplayText,
                C.NotifyCategory_DepartmentID
            FROM 
                BASUSR A
            INNER JOIN BASPTY B ON A.USR005 = B.PTY001 
            INNER JOIN dk_NotifyCategory C ON 
                             (C.NotifyCategory_DepartmentID = B.PTY001
                        OR C.NotifyCategory_DepartmentID = '0')
            WHERE 
                C.NotifyCategory_Status = 1 AND A.USR011 = @Account";

        d1.SQL_command = d1_sql;
        d1.Paramet_cm.Add("@Account", af_Account);

        // Gọi hàm đúng trả về SqlDataReader
        SqlDataReader reader = d1.DataReaderDB_parameters(d1.SQL_command, d1.Paramet_cm);

        // Kiểm tra xem reader có dữ liệu không
        if (reader.HasRows)
        {
            ddlCategory.DataSource = reader; // Gán trực tiếp SqlDataReader vào DataSource
            ddlCategory.DataTextField = "CategoryDisplayText";
            ddlCategory.DataValueField = "NotifyCategory_Code";
            ddlCategory.DataBind(); // Thực hiện binding dữ liệu
        }

        // Rất quan trọng: Luôn đóng DataReader sau khi dùng xong để giải phóng kết nối
        reader.Close();

        // Thêm lại dòng mặc định "請選擇..." vào vị trí đầu tiên
        ddlCategory.Items.Insert(0, new ListItem("請選擇公告分類", ""));
    }



    #region Edit mode
    // Load data depend on id in query
    private void LoadNotificationData()
    {
        DB_Action db = new DB_Action();
        db.SQL_command = "SELECT * FROM dk_Notify WHERE Notify_ID = @NotifyID";
        db.Paramet_cm.Add("@NotifyID", notifyId.ToString());

        SqlDataReader mainReader = db.DataReaderDB_parameters(db.SQL_command, db.Paramet_cm);

        if (mainReader.Read())
        {
            // Lấy dữ liệu từ database
            string title = mainReader["Notify_Title"].ToString();
            string content = mainReader["Notify_Content"].ToString();
            string categorycode = mainReader["Notify_CategoryCode"].ToString();
            string reviewStatusFromDB = mainReader["Notify_ReviewStatus"].ToString();
            bool isPublished = Convert.ToBoolean(mainReader["Notify_IsPublished"]);
            DateTime publishDate = Convert.ToDateTime(mainReader["Notify_PublishDate"]);

            // --- BẮT ĐẦU PHẦN SỬA LỖI ---

            // Chuyển đổi trạng thái sang tiếng Trung để hiển thị
            string statusToDisplay;
            switch (reviewStatusFromDB)
            {
                //case "Pending": statusToDisplay = "送審中"; break;
                //case "Draft": statusToDisplay = "暫存"; break;
                case "1":
                    statusToDisplay = "草稿"; break;
                //return "草稿";
                case "2":
                    statusToDisplay = "待審核"; break;
                //return "待審核";
                case "3":
                    statusToDisplay = "已審核"; break;
                //return "已審核";
                case "4":
                    statusToDisplay = "退回"; break;
                //return "退回";
                case "5":
                    statusToDisplay = "退件草稿"; break;
                //return "退件草稿";
                default: statusToDisplay = reviewStatusFromDB; break;
            }

            // Fill dữ liệu vào các controls
            txtTitle.Text = title;
            txtContent.Text = content;
            txtReviewStatus.Text = statusToDisplay;
            chkIsPublished.Checked = isPublished;
            txtPublishDate.Text = publishDate.ToString("yyyy/MM/dd");

            // Kiểm tra xem CategoryID hiện tại có trong DropDownList không
            ListItem selectedCategoryItem = ddlCategory.Items.FindByValue(categorycode);

            if (selectedCategoryItem != null)
            {
                // Nếu có (danh mục đang hoạt động), chỉ cần chọn nó
                ddlCategory.ClearSelection();
                selectedCategoryItem.Selected = true;
            }
            else
            {
                // Nếu không có (danh mục đã bị vô hiệu hóa), chúng ta cần lấy thông tin của nó
                db.DataReader_Dispose(); // Đóng DataReader cũ trước khi mở cái mới

                DB_Action dbCategory = new DB_Action();
                dbCategory.SQL_command = "SELECT (NotifyCategory_Name + ' (' + NotifyCategory_Code + ')') AS DisplayName FROM dk_NotifyCategory WHERE NotifyCategory_Code = @CategoryCode";
                dbCategory.Paramet_cm.Add("@CategoryCode", categorycode);

                SqlDataReader categoryReader = dbCategory.DataReaderDB_parameters(dbCategory.SQL_command, dbCategory.Paramet_cm);
                if (categoryReader.Read())
                {
                    string inactiveCategoryName = categoryReader["DisplayName"].ToString();

                    // Tạo một ListItem mới cho danh mục bị vô hiệu hóa
                    ListItem inactiveItem = new ListItem(inactiveCategoryName, categorycode);

                    // (Tùy chọn) Thêm style để người dùng biết đây là một lựa chọn không hợp lệ
                    inactiveItem.Attributes["style"] = "color: red; font-style: italic;";

                    ddlCategory.Items.Add(inactiveItem);

                    // Bây giờ chọn nó
                    ddlCategory.ClearSelection();
                    inactiveItem.Selected = true;
                }
                dbCategory.DataReader_Dispose(); // Đóng DataReader của danh mục
                return; // Thoát khỏi hàm vì chúng ta đã đóng mainReader rồi
            }
        }
        else
        {
            Response.Redirect("NotifySettings.aspx");
        }

        db.DataReader_Dispose(); // Đóng mainReader nếu không vào nhánh "else" ở trên
    }

    #endregion


    #region Add mode

    /// <summary>
    /// Hàm chính để chèn dữ liệu thông báo vào bảng dk_Notify.
    /// (Tuân thủ cấu trúc của hàm DB_Insert_NotifyCategory trong file mẫu)
    /// </summary>
    private void SaveNotification(string reviewStatus)
    {
        // ===== KIỂM TRA QUYỀN HẠN (GIỮ NGUYÊN CẤU TRÚC TỪ FILE MẪU) =====
        // string Auditing_Name_st = "NotifySettingsModule"; // Tên module để kiểm tra quyền
        // if (check.ck_Auditing(af_Account, Auditing_Name_st, 2) == 1) { ... }
        // Hiện tại bỏ qua để thực hiện chức năng chính trước

        DB_Action d1 = new DB_Action();
        string d1_sql = "";
        string d1_Status = "";

        // Xây dựng câu lệnh SQL INSERT cho bảng dk_Notify
        d1_sql += " INSERT INTO dk_Notify ( ";
        d1_sql += "   Notify_Title, Notify_Content, Notify_CategoryCode, Notify_PublishDate, ";
        d1_sql += "   Notify_ReviewStatus, Notify_IsPublished, Notify_CreatedBy, Notify_CreatedDate ";
        d1_sql += " ) VALUES ( ";
        d1_sql += "   @Notify_Title, @Notify_Content, @Notify_CategoryCode, @Notify_PublishDate, ";
        d1_sql += "   @Notify_ReviewStatus, @Notify_IsPublished, @Notify_CreatedBy, GETDATE() ";
        d1_sql += " ) ";

        d1.SQL_command = d1_sql;

        // Thêm các tham số (parameters) vào command
        d1.Paramet_cm.Add("@Notify_Title", txtTitle.Text.Trim());
        //d1.Paramet_cm.Add("@Notify_Content", txtContent.Text); // Lấy từ control ẩn đã được JS gán giá trị

        string finalContent = ProcessUploadedFiles(txtContent.Text);
        d1.Paramet_cm.Add("@Notify_Content", finalContent);

        d1.Paramet_cm.Add("@Notify_CategoryCode", ddlCategory.SelectedValue);
        d1.Paramet_cm.Add("@Notify_PublishDate", txtPublishDate.Text);
        d1.Paramet_cm.Add("@Notify_ReviewStatus", reviewStatus); // Lấy từ tham số truyền vào
        d1.Paramet_cm.Add("@Notify_IsPublished", (chkIsPublished.Checked ? "1" : "0"));
        d1.Paramet_cm.Add("@Notify_CreatedBy", af_Account);

        // Thực thi câu lệnh SQL
        d1_Status = d1.DataReaderUpdateAction_Parameter(d1.SQL_command, d1.Paramet_cm, 1);

        // Xử lý kết quả và thông báo cho người dùng
        int affectedRows;
        if (int.TryParse(d1_Status, out affectedRows) && affectedRows > 0)
        {
            string lang = Request.Cookies["lang"]?.Value ?? "en";

            string alert_ok;
            switch (lang)
            {
                case "zh":
                    alert_ok = "新增成功";
                    break;
                case "vi":
                    alert_ok = "Tạo thông báo thành công";
                    break;
                default:
                    alert_ok = "Insert Success";
                    break;
            }

            // Nếu thành công, chuyển hướng về trang danh sách
            tools.HtmEnd(alert_ok, 2, "NotifySettings.aspx");
        }
        else
        {
            // Nếu thất bại, ở lại trang thêm mới
            tools.HtmEnd("新增失敗 - Insert Error - Thất bại", 2, "NotifySettings_edit.aspx");
        }
    }


    /// <summary>
    /// Hàm này quét nội dung HTML, tìm các file đang ở thư mục Temp,
    /// di chuyển chúng sang thư mục chính thức (theo Năm/Tháng)
    /// và trả về nội dung HTML đã được cập nhật đường dẫn mới.
    /// </summary>
    private string ProcessUploadedFiles(string htmlContent)
    {

        string appRoot = (ConfigurationManager.AppSettings["appendStr"] ?? "");

        if (string.IsNullOrEmpty(htmlContent)) return htmlContent;

        try
        {
            // 1. Thư mục Temp (Nguồn)
            string tempPhysicalDir = Server.MapPath("~/Uploads/Temp/");

            // 2. Thư mục Chính thức (Đích)
            string yearMonth = DateTime.Now.ToString("yyyy/MM");
            string officialPhysicalDir = Server.MapPath("~/Uploads/" + yearMonth + "/");

            if (!Directory.Exists(officialPhysicalDir)) Directory.CreateDirectory(officialPhysicalDir);

            // 3. Regex MỚI: Bắt toàn bộ nội dung trong src="..." hoặc href="..." 
            // Miễn là bên trong đó có chứa chữ "Uploads/Temp/"
            string pattern = @"(src|href)\s*=\s*([""'])([^""']*Uploads/Temp/([^""']+))\2";

            string newContent = Regex.Replace(htmlContent, pattern, match =>
            {
                string attrName = match.Groups[1].Value;   // "src" hoặc "href"
                string quote = match.Groups[2].Value;      // Dấu nháy " hoặc '
                string fileName = match.Groups[4].Value;   // Tên file (Vd: abc.png)

                // Giải mã URL (phòng trường hợp file có khoảng trắng)
                fileName = Server.UrlDecode(fileName);

                // Đường dẫn vật lý để chuyển file
                string sourceFile = Path.Combine(tempPhysicalDir, fileName);
                string destFile = Path.Combine(officialPhysicalDir, fileName);

                // Di chuyển file (như cũ)
                if (File.Exists(sourceFile))
                {
                    if (!File.Exists(destFile))
                    {
                        try { File.Move(sourceFile, destFile); }
                        catch { return match.Value; } // Lỗi thì giữ nguyên cụm cũ
                    }
                }

                // =========================================================
                // ĐÂY LÀ CHÌA KHÓA GIẢI QUYẾT VẤN ĐỀ BPM:
                // Dịch dấu ~ thành đường dẫn ảo tuyệt đối.
                // Localhost sinh ra: "/Uploads/2025/12/abc.png"
                // Server thật sinh ra: "/bpm/Uploads/2025/12/abc.png" (Có dấu / ở đầu)
                // =========================================================
                // Cố gắng lấy thư mục ảo tự động
                string virtualFolder = HttpContext.Current.Request.ApplicationPath;
                if (virtualFolder == "/") virtualFolder = ""; // Xóa dấu / nếu ở localhost

                // NẾU C# VẪN KHÔNG TỰ NHẬN RA "/bpm" TRÊN SERVER (NHƯ HÌNH BẠN GỬI)
                // THÌ BẠN BỎ COMMENT DÒNG DƯỚI ĐÂY ĐỂ ÉP NÓ NHẬN DIỆN NHÉ:
                //virtualFolder = "/bpm";
                virtualFolder = "/" + appRoot.TrimEnd('/');

                if(appRoot=="/") virtualFolder = "/" + appRoot.TrimEnd('/');
                else
                {
                    virtualFolder = "/" + appRoot;
                }


                // Ghép nối thủ công thay vì dùng ToAbsolute
                // Kết quả sẽ ra: "/bpm/Uploads/2026/03/abc.png"
                string newUrl = virtualFolder + "Uploads/" + yearMonth + "/" + fileName;

                // Trả về đoạn HTML mới
                return attrName + "=" + quote + newUrl + quote;
            });

            return newContent;
        }
        catch (Exception ex)
        {
            return htmlContent;
        }
    }


    #endregion 




    protected void btnSaveChanges_Click(object sender, EventArgs e)
    {
        // Edit mode
        if (notifyId > 0) 
        {
            try
            {
                DB_Action db = new DB_Action();
                db.SQL_command = @"UPDATE dk_Notify SET
                            Notify_Title = @Title,
                            Notify_Content = @Content,
                            Notify_CategoryCode = @CategoryCode,
                            Notify_ReviewStatus = @Notify_ReviewStatus,
                            Notify_IsPublished = @IsPublished,
                            Notify_PublishDate = @PublishDate,
                            Notify_ModifiedDate = GETDATE()
                          WHERE Notify_ID = @NotifyID";

                db.Paramet_cm.Add("@Title", txtTitle.Text);
                db.Paramet_cm.Add("@Content", txtContent.Text);
                db.Paramet_cm.Add("@CategoryCode", ddlCategory.SelectedValue);
                db.Paramet_cm.Add("@Notify_ReviewStatus", "1");

                db.Paramet_cm.Add("@IsPublished", (chkIsPublished.Checked ? "1" : "0"));
                db.Paramet_cm.Add("@PublishDate", txtPublishDate.Text);
                db.Paramet_cm.Add("@NotifyID", notifyId.ToString());

                string result = db.DataReaderUpdateAction_Parameter(db.SQL_command, db.Paramet_cm, 3);

                int rowsAffected;
                if (int.TryParse(result, out rowsAffected) && rowsAffected > 0)
                {
                    string lang = Request.Cookies["lang"]?.Value ?? "en";

                    string alert_ok;
                    switch (lang)
                    {
                        case "zh":
                            alert_ok = "公告已成功更新！";
                            break;
                        case "vi":
                            alert_ok = "Thông báo đã được cập nhật thành công!";
                            break;
                        default:
                            alert_ok = "The notification has been successfully updated!";
                            break;
                    }

                    // THAY ĐỔI Ở ĐÂY: Dùng ClientScript thay vì Response.Redirect
                    string script = "alert('"+ alert_ok + "'); window.location='NotifySettings.aspx';";
                    ClientScript.RegisterStartupScript(this.GetType(), "UpdateSuccess", script, true);
                }
                else
                {
                    string lang = Request.Cookies["lang"]?.Value ?? "en";

                    string alert_fail;
                    switch (lang)
                    {
                        case "zh":
                            alert_fail = "儲存失敗，沒有任何資料被更新！";
                            break;
                        case "vi":
                            alert_fail = "Lưu trữ thất bại, không có dữ liệu nào được cập nhật!";
                            break;
                        default:
                            alert_fail = "Update failed, no data was updated!";
                            break;
                    }

                    ClientScript.RegisterStartupScript(this.GetType(), "UpdateFail", "alert('"+ alert_fail + "');", true);
                }
            }
            catch (Exception ex)
            {
                ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('發生錯誤: " + ex.Message.Replace("'", "\\'") + "');", true);
            }
        }
        // New mode
        else
        {
            SaveNotification("1");
        }
    }


    protected void btnSaveDraft_Click(object sender, EventArgs e)
    {
        // Edit mode
        if(notifyId > 0)
        {
            try
            {
                DB_Action db = new DB_Action();

                // --- THAY ĐỔI CÂU LỆNH SQL Ở ĐÂY ---
                // Sử dụng CASE để đặt giá trị cho Notify_ReviewStatus một cách linh động
                db.SQL_command = @"UPDATE dk_Notify SET
                        Notify_Title = @Title,
                        Notify_Content = @Content,
                        Notify_CategoryCode = @CategoryCode,
                        Notify_ReviewStatus = CASE Notify_ReviewStatus 
                                                WHEN 2 THEN 0
                                                WHEN 3 THEN 0
                                                ELSE 0
                                              END,
                        Notify_IsPublished = @IsPublished,
                        Notify_PublishDate = @PublishDate,
                        Notify_ModifiedDate = GETDATE()
                      WHERE Notify_ID = @NotifyID";

                // --- THAY ĐỔI DANH SÁCH THAM SỐ Ở ĐÂY ---
                // Bỏ dòng .Add("@Notify_ReviewStatus", "1") đi vì SQL đã tự xử lý
                db.Paramet_cm.Clear(); // Thói quen tốt
                db.Paramet_cm.Add("@Title", txtTitle.Text);
                db.Paramet_cm.Add("@Content", txtContent.Text);
                db.Paramet_cm.Add("@CategoryCode", ddlCategory.SelectedValue);
                // Dòng db.Paramet_cm.Add("@Notify_ReviewStatus", "1"); đã được xóa
                db.Paramet_cm.Add("@IsPublished", (chkIsPublished.Checked ? "1" : "0"));
                db.Paramet_cm.Add("@PublishDate", txtPublishDate.Text);
                db.Paramet_cm.Add("@NotifyID", notifyId.ToString());

                string result = db.DataReaderUpdateAction_Parameter(db.SQL_command, db.Paramet_cm, 3);

                // Phần còn lại của hàm giữ nguyên
                if (int.TryParse(result, out int rowsAffected) && rowsAffected > 0)
                {
                    string lang = Request.Cookies["lang"]?.Value ?? "en";

                    string alert_ok;
                    switch (lang)
                    {
                        case "zh":
                            alert_ok = "公告已成功更新！";
                            break;
                        case "vi":
                            alert_ok = "Thông báo đã được cập nhật thành công!";
                            break;
                        default:
                            alert_ok = "The notification has been successfully updated!";
                            break;
                    }

                    string script = "alert('"+ alert_ok + "'); window.location='NotifySettings.aspx';";
                    ClientScript.RegisterStartupScript(this.GetType(), "UpdateSuccess", script, true);
                }
                else
                {
                    string lang = Request.Cookies["lang"]?.Value ?? "en";

                    string alert_fail;
                    switch (lang)
                    {
                        case "zh":
                            alert_fail = "儲存失敗，沒有任何資料被更新！";
                            break;
                        case "vi":
                            alert_fail = "Lưu trữ thất bại, không có dữ liệu nào được cập nhật!";
                            break;
                        default:
                            alert_fail = "Update failed, no data was updated!";
                            break;
                    }

                    ClientScript.RegisterStartupScript(this.GetType(), "UpdateFail", "alert('"+ alert_fail + "');", true);
                }
            }
            catch (Exception ex)
            {
                ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('發生錯誤: " + ex.Message.Replace("'", "\\'") + "');", true);
            }
        }
        // Add mode
        else
        {
            SaveNotification("0"); 
        }
    }




    //protected void btnDelete_Click(object sender, EventArgs e)
    //{
    //    try
    //    {
    //        DB_Action db = new DB_Action();
    //        db.SQL_command = "DELETE FROM dk_Notify WHERE Notify_ID = @NotifyID";
    //        db.Paramet_cm.Add("@NotifyID", notifyId.ToString());

    //        string result = db.DataReaderUpdateAction_Parameter(db.SQL_command, db.Paramet_cm, 4); // Giả sử 4 là action xóa

    //        int rowsAffected;
    //        if (int.TryParse(result, out rowsAffected) && rowsAffected > 0)
    //        {
    //            // THAY ĐỔI Ở ĐÂY: Dùng ClientScript thay vì Response.Redirect
    //            string script = "alert('公告已成功刪除！'); window.location='NotifySettings.aspx';";
    //            ClientScript.RegisterStartupScript(this.GetType(), "DeleteSuccess", script, true);
    //        }
    //        else
    //        {
    //            ClientScript.RegisterStartupScript(this.GetType(), "DeleteFail", "alert('刪除失敗，請重試。');", true);
    //        }
    //    }
    //    catch (Exception ex)
    //    {
    //        ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('發生錯誤: " + ex.Message.Replace("'", "\\'") + "');", true);
    //    }
    //}

}