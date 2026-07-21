<%@ WebHandler Language="C#" Class="UploadHandler" %>

using System;
using System.Web;
using System.IO;
using System.Collections.Generic;
using System.Web.Script.Serialization; // Dùng để tạo chuỗi JSON trả về

public class UploadHandler : IHttpHandler
{
    public void ProcessRequest(HttpContext context)
    {
        // Kiểm tra xem có file gửi lên không
        if (context.Request.Files.Count > 0)
        {
            try
            {
                // 1. Lấy file từ request
                HttpPostedFile file = context.Request.Files[0];

                // 2. KIỂM TRA BẢO MẬT (Quan trọng)
                // Chỉ cho phép các đuôi file an toàn
                string fileExtension = Path.GetExtension(file.FileName).ToLower();
                List<string> allowedExtensions = new List<string> {
                    ".jpg", ".jpeg", ".png", ".gif",  // Ảnh
                    ".pdf", ".docx", ".docx", ".xls", ".xlsx", ".ppt", ".pptx", ".txt" // Tài liệu
                };

                if (!allowedExtensions.Contains(fileExtension))
                {
                    throw new Exception("File extension not allowed!");
                }

                // 3. Đặt tên file mới (Dùng GUID để không bao giờ trùng tên)
                // Ví dụ: bao-cao.pdf -> 560c87a0-0d02-4d01.pdf
                //string newFileName = Guid.NewGuid().ToString() + fileExtension;


                // 1. Lấy tên gốc và loại bỏ ký tự đặc biệt để tránh lỗi đường dẫn
                string originalName = Path.GetFileNameWithoutExtension(file.FileName);
                // Thay khoảng trắng bằng gạch dưới, bỏ dấu tiếng Việt nếu cần (ở đây mình làm đơn giản)
                originalName = System.Text.RegularExpressions.Regex.Replace(originalName, @"[^a-zA-Z0-9_\-\u00C0-\u1EF9]", "_");

                // 2. Ghép GUID + Dấu gạch dưới + Tên gốc + Đuôi file
                /// 3. Tạo 2 phần: Ngày và Giờ riêng biệt
                string datePart = DateTime.Now.ToString("yyyyMMdd"); // Ví dụ: 20251217
                string timePart = DateTime.Now.ToString("HHmmss"); // Ví dụ: 164439
                
                // 4. Ghép lại: Ngày_Giờ_TênGốc.ext
                // Kết quả: 20251217_164439_Taiwan_Travel.docx
                string newFileName = datePart + "_" + timePart + "_" + originalName + fileExtension;

                // 4. Xác định đường dẫn thư mục TẠM (Temp)
                //string tempFolderPath = "~/Uploads/Temp/";
                string tempFolderPath = "Uploads/Temp/";

                string physicalPath = context.Server.MapPath(tempFolderPath);

                // Nếu thư mục chưa có thì tự tạo
                if (!Directory.Exists(physicalPath))
                {
                    Directory.CreateDirectory(physicalPath);
                }

                // 5. Lưu file vào ổ cứng
                string savePath = Path.Combine(physicalPath, newFileName);
                file.SaveAs(savePath);

                // 6. Trả kết quả về cho TinyMCE (JSON Format)
                // TinyMCE cần format: { "location": "/Uploads/Temp/ten-file.pdf" }

                // Lấy đường dẫn tương đối để web hiển thị được
                string fileUrl = context.Request.ApplicationPath.TrimEnd('/') + "Uploads/Temp/" + newFileName;

                var response = new { location = fileUrl };

                JavaScriptSerializer js = new JavaScriptSerializer();
                context.Response.ContentType = "application/json";
                context.Response.Write(js.Serialize(response));
            }
            catch (Exception ex)
            {
                // Báo lỗi về cho TinyMCE nếu có sự cố
                context.Response.StatusCode = 500;
                context.Response.Write("{ \"error\": { \"message\": \"" + ex.Message + "\" } }");
            }
        }
    }

    public bool IsReusable
    {
        get { return false; }
    }
}