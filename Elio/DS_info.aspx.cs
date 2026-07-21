using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.IdentityModel.Protocols.WSTrust;
using System.IO;
using System.Linq;
using System.Net.NetworkInformation;
using System.Security.Cryptography;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.Script.Services;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Windows.Interop;

public partial class DS_info : System.Web.UI.Page
{
    private string id;
    tool tool = new tool();
    Set_Cookies setCookies = new Set_Cookies();

    string af_Account = "";
    string currentStatus = "";

    protected void Page_Load(object sender, EventArgs e)
    {
        CheckLogin();

        id = Request.QueryString["id"]; // Booking_ID là nvarchar(50)
        if (string.IsNullOrWhiteSpace(id))
        {
            tool.HtmEnd("無效的ID - Invalid ID", 2, "");
            return;
        }


        currentStatus = Request.QueryString["state"]; // nhận state từ query
        if (currentStatus == "1" || currentStatus == "2")
        {
            btnSubmit.Visible = false;
        }

        if (!IsPostBack)
        {
            //currentStatus = hidState.Value; // Lấy status hiện tại từ session (được set khi cập nhật)
            //if (!string.IsNullOrEmpty(currentStatus))
            //{
            //    if (currentStatus == "1" || currentStatus == "2")
            //    {
            //        btnSubmit.Visible = false;
            //    }
            //}

            string stt = CheckStatus(id);
            if(stt=="2" || stt=="3")
            {
                receipt_image.Visible = false;
            }
            LoadDeliveryInfo(id.Trim());
        }


    }



    #region Helpers

    private static string SafeStr(SqlDataReader r, string col)
    {
        int i = r.GetOrdinal(col);
        return r.IsDBNull(i) ? "" : r[i].ToString().Trim();
    }

    private static DateTime? SafeDate(SqlDataReader r, string col)
    {
        int i = r.GetOrdinal(col);
        if (r.IsDBNull(i)) return null;
        try
        {
            // hỗ trợ cả date/datetime/varchar
            return Convert.ToDateTime(r[i]);
        }
        catch { return null; }
    }

    private static string ToHHmm(string raw)
    {
        if (string.IsNullOrWhiteSpace(raw)) return "";
        // thử parse time/datetime hoặc HH:mm / HHmm
        if (TimeSpan.TryParse(raw, out var ts))
            return $"{(int)ts.TotalHours:00}:{ts.Minutes:00}";

        if (DateTime.TryParse(raw, out var dt))
            return dt.ToString("HH:mm");

        // HHmm (vd 1500) → 15:00
        var s = new string(raw.Where(char.IsDigit).ToArray());
        if (s.Length == 4)
            return s.Substring(0, 2) + ":" + s.Substring(2, 2);

        return raw; // fallback
    }



    // Alert and redirect
    private void ShowSafeErrorAndRedirect(Exception ex, string prefix, string redirectUrl)
    {
        // 1. Sử dụng JavaScriptSerializer để mã hóa an toàn toàn bộ thông báo lỗi.
        // Nó sẽ tự động xử lý các ký tự như ', ", \n, \r, v.v.
        string safeErrorMessage = new JavaScriptSerializer().Serialize(prefix + ":\n\n" + ex.Message);

        // 2. Tạo ra đoạn mã JavaScript để hiển thị alert
        string script = string.Format(
            "<script>alert({0}); window.location='{1}';</script>",
            safeErrorMessage, // Chuỗi đã được mã hóa an toàn
            ResolveUrl(redirectUrl) // Đảm bảo URL hợp lệ
        );

        // 3. Ghi script ra trang và kết thúc response
        Response.Write(script);
        //Response.End();
        HttpContext.Current.ApplicationInstance.CompleteRequest(); // thay cho Response.End()
    }

    #endregion


    // CHECK LOGIN ACCOUNT
    public void CheckLogin()
    {
        //string LoginName = setCookies.GetFromCookie("LoginUser", "Name");
        af_Account = setCookies.GetFromCookie("LoginUser", "Account");
        string lang = Request.Cookies["lang"]?.Value ?? "en";
        string alert;

        if (string.IsNullOrEmpty(af_Account))
        {
            switch (lang)
            {
                case "zh":
                    alert = "請登入!";
                    break;
                case "vi":
                    alert = "Vui lòng đăng nhập!";
                    break;
                default:
                    alert = "Please log in!";
                    break;
            }
            tool.HtmEnd(alert, 2, "login.aspx");
        }
    }


    // Hàm kiem tra status hiện tại của delivery
    private string CheckStatus(string ds_id)
    {
        string currentStatus = "";
        try
        {
            DB_Action dbSelect = new DB_Action();
            string sql = @"Select DS_Status from dk_DS WHERE DS_ID = @ID";
            dbSelect.SQL_command = sql;
            dbSelect.Paramet_cm.Clear();
            dbSelect.Paramet_cm.Add("@ID", id);
            SqlDataReader r = dbSelect.DataReaderDB_parameters(dbSelect.SQL_command, dbSelect.Paramet_cm);
            if (r != null && r.Read())
            {
                currentStatus = r["DS_Status"].ToString();
                return currentStatus;
            }
        }
        catch (Exception ex)
        {
            ShowSafeErrorAndRedirect(ex, "Error when saving image", "DS_info.aspx?id=" + id);
            return currentStatus;
        }

        return currentStatus;
    }


    // UPDATE STATUS 
    private string Update_Status(string deliveryID)
    {
        string status = "";
        string newstatus = "";


        // 1️⃣ LẤY STATUS
        DB_Action db = new DB_Action();
        db.SQL_command = "SELECT DS_Status FROM dk_DS WHERE DS_ID = @DS_ID";
        db.Paramet_cm.Clear();
        db.Paramet_cm.Add("@DS_ID", deliveryID);

        try
        {
            using (SqlDataReader r = db.DataReaderDB_parameters(db.SQL_command, db.Paramet_cm))
            {
                if (!r.Read())
                {
                    return "not_found";
                    //return false;
                }

                status = r["DS_Status"].ToString();
            }

            // 2️⃣ XÁC ĐỊNH UPDATE
            string sql = "";
            DB_Action dbUpdate = new DB_Action();

            // nều status hiện tại = 0 thì => 1
            if (status == "0")
            {
                newstatus = "1";
                sql = @"UPDATE dk_DS
                        SET DS_Status = @newstatus,
                            DS_TimeIn = GETDATE(),
                            DS_UserScanIn = @By
                        WHERE DS_ID = @ID";

            }
            // nều status hiện tại = 1 thì => 2
            else if (status == "1")
            {
                newstatus = "2";
                sql = @"UPDATE dk_DS
                        SET DS_Status = @newstatus,
                            DS_TimeReceived = GETDATE(),
                            DS_UserReceived = @By
                        WHERE DS_ID = @ID";

            }
            // nều status hiện tại = 2 thì => 3
            else if (status == "2")
            {
                newstatus = "3";
                sql = @"UPDATE dk_DS
                        SET DS_Status = @newstatus,
                            DS_TimeOut = GETDATE(),
                            DS_UserScanOut = @By
                        WHERE DS_ID = @ID";
            }
            // nều status hiện tại = 3 thì => cập nhật lại time và ng quét
            else if (status == "3")
            {
                sql = @"UPDATE dk_DS
                        SET 
                            DS_TimeOut = GETDATE(),
                            DS_UserScanOut = @By
                        WHERE DS_ID = @ID";
            }
            //else
            //{
            //    return false;
            //}

            dbUpdate.SQL_command = sql;
            dbUpdate.Paramet_cm.Clear();
            dbUpdate.Paramet_cm.Add("@newstatus", newstatus);
            dbUpdate.Paramet_cm.Add("@By", af_Account);
            dbUpdate.Paramet_cm.Add("@ID", deliveryID);


            int affected;
            string result = dbUpdate.DataReaderUpdateAction_Parameter(sql, dbUpdate.Paramet_cm, 3);
            //return int.TryParse(result, out affected) && affected > 0;

            return newstatus;

        }
        catch (Exception ex)
        {
            ShowSafeErrorAndRedirect(ex, "Error when update status", "DS_info.aspx?id=" + deliveryID);
            return "error";
        }
    }


    // Load data info 
    protected void LoadDeliveryInfo(string id)
    {
        // --- SQL 1: lấy thông tin booking theo Booking_ID (nvarchar) ---
        string sql = @"
        SELECT * FROM dk_DS
        WHERE DS_ID = @DS_ID ";

        DB_Action d1 = new DB_Action();
        d1.SQL_command = sql;
        d1.Paramet_cm.Clear();
        d1.Paramet_cm.Add("@DS_ID", id);

        SqlDataReader r = null;

        try
        {
            // Query 1
            r = d1.DataReaderDB_parameters(d1.SQL_command, d1.Paramet_cm);
            if (r == null || !r.Read())
            {
                // 1️⃣ Alert (ghi thẳng ra response)
                Response.Write("<script>alert('查無資料 - No data found - Không có dữ liệu');</script>");

                // 2️⃣ Ẩn toàn bộ form (trang trắng)
                form1.Visible = false;

                return;
            }


            // đọc an toàn
            string deliveryId = SafeStr(r, "DS_ID");
            string companyName = SafeStr(r, "DS_CompanyName");
            string driverName = SafeStr(r, "DS_DriverName");
            string driverID = SafeStr(r, "DS_DriverID");
            string driverPhone = SafeStr(r, "DS_DriverPhone");
            string vehicleNumber = SafeStr(r, "DS_VehicleNumber");
            string otherPerson = SafeStr(r, "DS_OtherPerson");
            string goods = SafeStr(r, "DS_Goods");
            DateTime? date = SafeDate(r, "DS_Date");
            string stt = SafeStr(r, "DS_Status");

            string arrive = SafeStr(r, "DS_TimeIn");
            string received = SafeStr(r, "DS_TimeReceived");
            string leave = SafeStr(r, "DS_TimeOut");

            string timein = ToHHmm(arrive);
            string timereceived = ToHHmm(received);
            string timeout = ToHHmm(leave);


            // --- Bind ra view ---
            bk_code.InnerText = string.IsNullOrEmpty(deliveryId) ? id : deliveryId; // hiển thị Booking_ID
            bk_companyName.InnerText = companyName;
            bk_driverName.InnerText = driverName;
            bk_driverID.InnerText = driverID;
            bk_driverPhone.InnerText = driverPhone;
            bk_vehicleNumber.InnerText = vehicleNumber;
            bk_otherPerson.InnerText = otherPerson;
            bk_goods.InnerText = goods;
            bk_date.InnerText = date.HasValue ? date.Value.ToString("yyyy/MM/dd") : "";
            hidStatus.Value = stt;

            // TimeIn/TimeOut
            bk_timein.InnerText = timein;
            bk_timereceived.InnerText = timereceived;
            bk_timeout.InnerText = timeout;
        }
        catch (Exception ex)
        {
            tool.HtmEnd("Load error: " + ex.Message, 2, "");
        }
        finally
        {
            //if (r2 != null && !r2.IsClosed) r2.Close();
            if (r != null && !r.IsClosed) r.Close();
        }
    }


    // Submit
    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        string lang = Request.Cookies["lang"]?.Value ?? "en";
        string alert;

        string status = hidStatus.Value; // Lấy status hiện tại từ hidden field (đã bind khi load page)


        // Xử lý cập nhật hình ảnh nếu status = 0 (bảo vệ chụp xe hàng)
        if (status == "0")
        {
            // Validate image - check hidden value -- Hiện tại chưa cần
            //if (string.IsNullOrWhiteSpace(hidReceiptImage.Value))
            //{
            //    switch (lang)
            //    {
            //        case "zh":
            //            alert = "請拍攝車輛照片!";
            //            break;
            //        case "vi":
            //            alert = "Vui lòng chụp ảnh xe hàng!";
            //            break;
            //        default:
            //            alert = "Please take a photo of the vehicle!";
            //            break;
            //    }
            //    tool.HtmEnd(alert, 2, "Notify_mobile.aspx");
            //    return;
            //}

            // Lưu image vào folder
            // lấy file từ request (id phải đúng với input file)
            var file = Request.Files["updbutton"];

            // Check xem chọn file chưa -- Hiện tại ko cần
            //if (file == null || file.ContentLength == 0)
            //{
            //    switch (lang)
            //    {
            //        case "zh":
            //            alert = "請選擇圖片!";
            //            break;
            //        case "vi":
            //            alert = "Vui lòng chọn ảnh!";
            //            break;
            //        default:
            //            alert = "Please select an image!";
            //            break;
            //    }

            //    tool.HtmEnd(alert, 2, "DS_info.aspx?id=" + id);
            //    // chưa chọn ảnh
            //    return;
            //}

            if (file != null && file.ContentLength > 0)
            {
                // chỉ khi có file thật mới lưu folder + update DB image
                string originalName = Path.GetFileNameWithoutExtension(file.FileName);
                string ext = Path.GetExtension(file.FileName);

                // format thời gian: yyyyMMdd_HHmmss
                string timeStamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");

                string fileName = $"{originalName}_{timeStamp}{ext}";

                // đường dẫn lưu
                string monthFolder = DateTime.Now.ToString("yyyyMM");
                string folderPath = Server.MapPath("~/Delivery/Security/" + monthFolder + "/");

                // nếu chưa có folder thì tạo
                if (!Directory.Exists(folderPath))
                {
                    Directory.CreateDirectory(folderPath);
                }

                string fullPath = Path.Combine(folderPath, fileName);

                // save file
                file.SaveAs(fullPath);

                // lưu DB
                string dbFileName = monthFolder + "/" + fileName;

                // Lưu image vào database (cột DS_Image)
                try
                {
                    DB_Action dbUpdate = new DB_Action();
                    string sql = @"UPDATE dk_DS
                           SET DS_ImageIn = @Image
                           WHERE DS_ID = @ID";
                    dbUpdate.SQL_command = sql;
                    dbUpdate.Paramet_cm.Clear();
                    dbUpdate.Paramet_cm.Add("@ID", id);
                    dbUpdate.Paramet_cm.Add("@Image", dbFileName);
                    dbUpdate.DataReaderUpdateAction_Parameter(sql, dbUpdate.Paramet_cm, 3);
                }
                catch (Exception ex)
                {
                    ShowSafeErrorAndRedirect(ex, "Error when saving image", "DS_info.aspx?id=" + id);
                    return;
                }
            }

            


        }

        // Xử lý cập nhật hình ảnh nếu status = 1 (người nhận hàng chụp hóa đơn)
        else if (status=="1")
        {
            // Validate image - check hidden value -- Hiện tại chưa cần
            //if (string.IsNullOrWhiteSpace(hidReceiptImage.Value))
            //{
            //    switch (lang)
            //    {
            //        case "zh":
            //            alert = "請拍攝收據!";
            //            break;
            //        case "vi":
            //            alert = "Vui lòng chụp biên nhận!";
            //            break;
            //        default:
            //            alert = "Please take a photo of the receipt!";
            //            break;
            //    }
            //    tool.HtmEnd(alert, 2, "DS_info.aspx?id=" + id);
            //    return;
            //}

            // Lưu image vào folder
            // lấy file từ request (id phải đúng với input file)
            var file = Request.Files["updbutton"];

            // Check xem chọn file chưa -- Hiện tại ko cần
            //if (file == null || file.ContentLength == 0)
            //{
            //    switch (lang)
            //    {
            //        case "zh":
            //            alert = "請選擇圖片!";
            //            break;
            //        case "vi":
            //            alert = "Vui lòng chọn ảnh!";
            //            break;
            //        default:
            //            alert = "Please select an image!";
            //            break;
            //    }

            //    tool.HtmEnd(alert, 2, "DS_info.aspx?id=" + id);
            //    // chưa chọn ảnh
            //    return;
            //}

            if (file != null && file.ContentLength > 0)
            {
                // chỉ khi có file thật mới lưu folder + update DB image
                string originalName = Path.GetFileNameWithoutExtension(file.FileName);
                string ext = Path.GetExtension(file.FileName);

                // format thời gian: yyyyMMdd_HHmmss
                string timeStamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");

                string fileName = $"{originalName}_{timeStamp}{ext}";

                // đường dẫn lưu
                string monthFolder = DateTime.Now.ToString("yyyyMM");
                string folderPath = Server.MapPath("~/Delivery/Receipt/" + monthFolder + "/");

                // nếu chưa có folder thì tạo
                if (!Directory.Exists(folderPath))
                {
                    Directory.CreateDirectory(folderPath);
                }

                string fullPath = Path.Combine(folderPath, fileName);

                // save file
                file.SaveAs(fullPath);

                // lưu DB
                string dbFileName = monthFolder + "/" + fileName;

                // Lưu image vào database (cột DS_Image)
                try
                {
                    DB_Action dbUpdate = new DB_Action();
                    string sql = @"UPDATE dk_DS
                           SET DS_ReceiptImage = @Image
                           WHERE DS_ID = @ID";
                    dbUpdate.SQL_command = sql;
                    dbUpdate.Paramet_cm.Clear();
                    dbUpdate.Paramet_cm.Add("@ID", id);
                    dbUpdate.Paramet_cm.Add("@Image", dbFileName);
                    dbUpdate.DataReaderUpdateAction_Parameter(sql, dbUpdate.Paramet_cm, 3);
                }
                catch (Exception ex)
                {
                    ShowSafeErrorAndRedirect(ex, "Error when saving image", "DS_info.aspx?id=" + id);
                    return;
                }
            }

            

        }



        // Cập nhật Status
        //Update_Status(id);

        // Xử lý logic
        string success = Update_Status(id);

        

        switch (lang)
        {
            case "zh":
                alert = "更新成功!";
                break;
            case "vi":
                alert = "Cập nhật thành công!";
                break;
            default:
                alert = "Update successful!";
                break;
        }
        //tool.HtmEnd(alert, 2, "Notify_mobile.aspx");
        //tool.HtmEnd(alert, 2, "DS_info.aspx?id=" + id);
        //tool.HtmEnd(alert, 2, "");


        //ScriptManager.RegisterStartupScript(
        //    this, this.GetType(), "alertMsg",
        //    $"alert('{alert}!');",
        //    true
        //);

        tool.HtmEnd(alert, 2, "DS_info.aspx?id=" + id +"&state="+success);


        //return;

    }



}