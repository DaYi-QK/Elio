using Microsoft.SqlServer.Server;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;


//using OlympusProject.App_Code;
using System;
using System.Activities.Statements;
using System.Collections.Generic;
using System.Configuration;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Web;
using System.Web.Configuration;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Windows.Interop;


public partial class CompanySetting : System.Web.UI.Page
{
    Now_date time_st = new Now_date(); //系統時間
    Set_Cookies setCookies = new Set_Cookies();
    tool tools = new tool();

    string appendStr = ConfigurationManager.AppSettings["appendStr"];

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            LoadCompanyInfo();

            // clock control
            txt_CompanyName.Enabled = false;
            txt_Phone.Enabled = false;
            txt_Address.Enabled = false;
            txt_LinkAddress.Enabled = false;
            FileUpload1.Enabled = false;

        }
    }


    // load company info from Web.config and display on form
    private void LoadCompanyInfo()
    {
        // Assign values from Web.config to textboxes
        txt_CompanyName.Text    = ConfigurationManager.AppSettings["Company:Name"];
        txt_Phone.Text          = ConfigurationManager.AppSettings["Company:Phone"];
        txt_Address.Text        = ConfigurationManager.AppSettings["Company:Address"];
        txt_LinkAddress.Text    = ConfigurationManager.AppSettings["Company:LinkAddress"];

        // get image name Web.config
        string imageName = ConfigurationManager.AppSettings["Company:Logo"];
        
        // create full path to check if file exists
        string imagePath = Server.MapPath("images/" + imageName);


        

        // Check if file exists and imageName is not empty
        if (File.Exists(imagePath) && !string.IsNullOrEmpty(imageName))
        {
            // Gán vào Image control
            string imageUrl = ResolveUrl(appendStr + "images/" + imageName);

            // 2. Assign to imgPreview
            imgPreview.Src = imageUrl;

            // 3. Show image in preview and hide placeholder
            imgPreview.Style["display"] = "block";
            placeholderIcon.Style["display"] = "none";

        }
        else
        {
            // if file does not exist, show placeholder and hide image preview
            imgPreview.Style["display"] = "none";
            placeholderIcon.Style["display"] = "block";
        }
    }


    protected void btn_save_Click(object sender, EventArgs e)
    {
        string lang = Request.Cookies["lang"]?.Value ?? "en";
        string folderPath = Server.MapPath("images/");

        // 1. Validation: Đảm bảo các trường thông tin không trống
        if (string.IsNullOrWhiteSpace(txt_CompanyName.Text) ||
            string.IsNullOrWhiteSpace(txt_Phone.Text) ||
            string.IsNullOrWhiteSpace(txt_Address.Text))
        {
            string msg;
            switch (lang)
            {
                case "zh":
                    msg = "请确保所有字段都已填写！";
                    break;
                case "vi":
                    msg = "Vui lòng đảm bảo tất cả các trường đã được điền!";
                    break;
                default:
                    msg = "Please ensure all fields are filled out!";
                    break;
            }
            string msgForAlert = msg.Replace("'", "\\'"); // Thoát dấu nháy đơn cho JS
            tools.HtmEnd(msgForAlert, 2, "");
            return;
        }

        // Lấy tên ảnh đang được lưu trong Config hiện tại (đây là ảnh cũ)
        string oldImageName = ConfigurationManager.AppSettings["Company:Logo"];
        string imageName = oldImageName; // Mặc định vẫn dùng tên cũ nếu không upload ảnh mới

        try
        {
            // 2. Xử lý Upload ảnh nếu người dùng chọn file mới
            if (FileUpload1.HasFile)
            {
                string uploadedFileName = FileUpload1.FileName;
                string fullPath = folderPath + uploadedFileName;

                // KIỂM TRA TRÙNG - Check duplicate
                if (File.Exists(fullPath))
                {
                    string mess;
                    switch (lang)
                    {
                        case "zh":
                            mess = $"檔案名稱 '{uploadedFileName}' 已存在於系統中。請重新命名檔案或選擇其他圖片！";
                            break;
                        case "vi":
                            mess = $"Tên file '{uploadedFileName}' đã tồn tại trong hệ thống. Vui lòng đổi tên file hoặc chọn ảnh khác!";
                            break;
                        default:
                            mess = $"The file name '{uploadedFileName}' already exists in the system. Please rename the file or select a different image!";
                            break;
                    }

                    string msgForAlert2 = mess.Replace("'", "\\'");
                    tools.HtmEnd(msgForAlert2, 2, "");
                    return;
                }

                // KIỂM TRA ĐỊNH DẠNG & DUNG LƯỢNG
                string extension = Path.GetExtension(uploadedFileName).ToLower();
                string[] allowedExtensions = { ".jpg", ".jpeg", ".png", ".gif" };
                int maxContentLength = 2 * 1024 * 1024; // 2MB

                if (Array.IndexOf(allowedExtensions, extension) < 0)
                {
                    // if file type is not allowed, alert user and stop processing
                    string mess2;
                    switch (lang)
                    {
                        case "zh":
                            mess2 = "檔案格式無效！請僅選擇圖片檔案（JPG、PNG、GIF）。！";
                            break;
                        case "vi":
                            mess2 = "Định dạng file không hợp lệ! Vui lòng chỉ chọn ảnh (JPG, PNG, GIF).!";
                            break;
                        default:
                            mess2 = "Invalid file format! Please select only images (JPG, PNG, GIF).!";
                            break;
                    }
                    tools.HtmEnd(mess2, 2, "");
                    return;
                }

                if (FileUpload1.PostedFile.ContentLength > maxContentLength)
                {
                    //string msg = "Dung lượng ảnh quá lớn! Vui lòng chọn ảnh dưới 2MB.";
                    string mess3;
                    switch (lang)
                    {
                        case "zh":
                            mess3 = "圖片檔案過大！請選擇小於2MB的圖片。！";
                            break;
                        case "vi":
                            mess3 = "Định dạng file không hợp lệ! Vui lòng chỉ chọn ảnh (JPG, PNG, GIF).!";
                            break;
                        default:
                            mess3 = "Image size is too large! Please select an image under 2MB.!";
                            break;
                    }
                    tools.HtmEnd(mess3, 2, "");
                    return;
                }

                // --- NẾU MỌI THỨ OK, TIẾN HÀNH LƯU FILE MỚI ---
                FileUpload1.SaveAs(fullPath);
                imageName = uploadedFileName; // Cập nhật tên mới để tí nữa lưu vào config

                // --- BƯỚC QUAN TRỌNG: XÓA FILE CŨ ---
                // Chỉ xóa nếu: có ảnh cũ, ảnh cũ tồn tại, và tên ảnh cũ khác tên ảnh mới vừa upload
                if (!string.IsNullOrEmpty(oldImageName) && oldImageName != imageName)
                {
                    string oldFilePath = folderPath + oldImageName;
                    if (File.Exists(oldFilePath))
                    {
                        try
                        {
                            File.Delete(oldFilePath); // Xóa file abc.png cũ đi
                        }
                        catch
                        {
                            // Có thể file đang bị hệ thống khóa, bạn có thể ignore hoặc log lỗi
                        }
                    }
                }
            }

            // 3. Ghi thông tin mới vào WEB.CONFIG
            Configuration config = WebConfigurationManager.OpenWebConfiguration("~");
            AppSettingsSection appSettings = (AppSettingsSection)config.GetSection("appSettings");

            if (appSettings != null)
            {
                appSettings.Settings["Company:Name"].Value = txt_CompanyName.Text.Trim();
                appSettings.Settings["Company:Phone"].Value = txt_Phone.Text.Trim();
                appSettings.Settings["Company:Address"].Value = txt_Address.Text.Trim();
                appSettings.Settings["Company:LinkAddress"].Value = txt_LinkAddress.Text.Trim();
                appSettings.Settings["Company:Logo"].Value = imageName;

                config.Save(ConfigurationSaveMode.Modified);
            }

            // 4. Alert thành công
            // 3. Alert and reload page to update new info
            string alert_success;
            switch (lang)
            {
                case "zh":
                    alert_success = "更新成功";
                    break;
                case "vi":
                    alert_success = "Cập nhật thành công";
                    break;
                default:
                    alert_success = "Update Success";
                    break;
            }
            tools.HtmEnd(alert_success, 2, "");

        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "alert", $"alert('Error: {ex.Message.Replace("'", "")}');", true);
        }
    }


    // tools.HtmEnd("update oke",2,"");
    // cách đọc file name mà ko cần hiển thị bên view
    //    if (FileUpload1.HasFile) // Kiểm tra xem người dùng có chọn file không
    //    {
    //        string fileName = FileUpload1.FileName; // Đây chính là tên file (VD: caesar.png)

    //    // Bạn có thể lưu vào database hoặc xử lý tiếp...
    //    // string path = Server.MapPath("~/Uploads/") + fileName;
    //    // FileUpload1.SaveAs(path);
    //}
}
