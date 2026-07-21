using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.IdentityModel.Protocols.WSTrust;
using System.Linq;
using System.Security.Cryptography;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.Script.Services;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Booking_info : System.Web.UI.Page
{
    private int id;
    tool tool = new tool();
    //tool tools = new tool();
    Set_Cookies setCookies = new Set_Cookies();
    string af_Account = "";

    protected void Page_Load(object sender, EventArgs e)
    {
        //if (!int.TryParse(Request.QueryString["id"], out id) || id <= 0)
        //{
        //    tool.HtmEnd("無效的ID - Invalid ID", 2, "");
        //    return;
        //}
        CheckLogin();

        if (!IsPostBack)
        {
            var idStr = Request.QueryString["id"]; // Booking_ID là nvarchar(50)
            if (string.IsNullOrWhiteSpace(idStr))
            {
                tool.HtmEnd("無效的ID - Invalid ID", 2, "");
                return;
            }
            DB_Update_StatusOnly(idStr.Trim());
            LoadBookingAndBind(idStr.Trim());

        }
    }

    // Load data depend on bookingid
    protected void LoadBookingAndBind(string id)
    {
        // --- SQL 1: lấy thông tin booking theo Booking_ID (nvarchar) ---
        string sql = @"
        SELECT 
            *, USR002
        FROM dk_Booking
        JOIN BASUSR on BASUSR.USR011 = dk_Booking.Booking_MeetPeople
        WHERE LTRIM(RTRIM(Booking_ID)) = LTRIM(RTRIM(@id));
    ";

        // --- SQL 2: danh sách người tham dự từ bảng phụ, khóa theo Booking_ID ---
        string sql2 = @"
        SELECT BookingOP_Name
        FROM dk_BookingOP
        WHERE LTRIM(RTRIM(BookingOP_Code)) = LTRIM(RTRIM(@id))
        ORDER BY BookingOP_Name;
    ";

        DB_Action d1 = new DB_Action();
        d1.SQL_command = sql;
        d1.Paramet_cm.Clear();
        d1.Paramet_cm.Add("@id", id);

        DB_Action d2 = new DB_Action();
        d2.SQL_command = sql2;
        d2.Paramet_cm.Clear();
        d2.Paramet_cm.Add("@id", id);

        SqlDataReader r = null;
        SqlDataReader r2 = null;

        try
        {
            // Query 1
            r = d1.DataReaderDB_parameters(d1.SQL_command, d1.Paramet_cm);
            if (r == null || !r.Read())
            {
                //tool.HtmEnd("查無資料 - No data found", 2, "Booking_list.aspx");
                //return;

                // 1️⃣ Alert (ghi thẳng ra response)
                Response.Write("<script>alert('查無資料 - No data found - Không có dữ liệu');</script>");

                // 2️⃣ Ẩn toàn bộ form (trang trắng)
                form1.Visible = false;

                return;
            }

            //string stt = r["Booking_Status"].ToString();

            // đọc an toàn
            string bookingId    = SafeStr(r, "Booking_ID");
            string company      = SafeStr(r, "Booking_CompanyName");
            string customer     = SafeStr(r, "Booking_CustomerName");

            string statusText   = SafeStr(r, "Booking_Status");
            string purpose      = SafeStr(r, "Booking_Subject");     
            DateTime? meetDate  = SafeDate(r, "Booking_MeetingDate");
            string startRaw     = SafeStr(r, "Booking_StartTime");
            string endRaw       = SafeStr(r, "Booking_EndTime");
            string roomName     = SafeStr(r, "Booking_Room");
            //string meetTargets  = SafeStr(r, "Booking_MeetPeople");
            string meetTargets  = SafeStr(r, "USR002");

            string phone        = SafeStr(r, "Booking_Phone");
            string vehicleno    = SafeStr(r, "Booking_VehicleNumber");

            string arrive       = SafeStr(r, "Booking_TimeIn");
            string leave        = SafeStr(r, "Booking_TimeOut");


            string tStart       = ToHHmm(startRaw);
            string tEnd         = ToHHmm(endRaw);

            string timein       = ToHHmm(arrive);
            string timeout      = ToHHmm(leave);


            // Query 2: lấy people từ bảng phụ
            var peopleList = new List<string>();
            r2 = d2.DataReaderDB_parameters(d2.SQL_command, d2.Paramet_cm);
            if (r2 != null)
            {
                while (r2.Read())
                {
                    var name = SafeStr(r2, "BookingOP_Name");
                    if (!string.IsNullOrWhiteSpace(name))
                        peopleList.Add(name);
                }
            }

            // gộp thêm người từ chuỗi trong bảng chính (nếu bạn muốn giữ)
            //peopleList.AddRange(SplitNames(meetTargets));

            // distinct + sạch
            peopleList = peopleList
                .Where(s => !string.IsNullOrWhiteSpace(s))
                .Select(s => s.Trim())
                .Distinct(StringComparer.Ordinal)
                .ToList();

            string peopleNames = string.Join("、", peopleList);
            int peopleCount = peopleList.Count;

            string statusbk;
            switch(statusText)
            {
                case "3":
                    statusbk = "arrived";
                    break;
                case "5":
                    statusbk = "meet";
                    break;
                default:
                    statusbk = "leave";
                    break;
            }

            // --- Bind ra view ---
            bk_code.InnerText       = string.IsNullOrEmpty(bookingId) ? id : bookingId; // hiển thị Booking_ID
            bk_company.InnerText    = company;
            bk_customer.InnerText   = customer;

            bk_status.InnerHtml     = $"<span data-i18n='booking.status.{statusbk}'>{statusbk}</span>";
            bk_status.Attributes["data-status"] = statusText;

            bk_purpose.InnerText    = purpose;
            bk_date.InnerText       = meetDate.HasValue ? meetDate.Value.ToString("yyyy/MM/dd") : "";
            bk_time.InnerText       = $"{tStart}-{tEnd}";
            bk_targets.InnerText    = meetTargets;   // đối tượng gặp
            bk_room.InnerText       = roomName;

            if(roomName=="")
            {
                divroom.InnerText = "";
            }

            // nếu HTML của bạn KHÔNG có phần tử id="bk_peopleCount" thì hãy comment 2 dòng dưới
            //if (bk_peopleCount != null) bk_peopleCount.InnerText = $"({peopleCount})";
            //bk_people.InnerText = peopleNames;

            bk_vehicleno.InnerText = vehicleno;

            // nếu cần:
            // bk_confirm_range.InnerText = meetDate.HasValue ? $"{meetDate:yyyy/MM/dd} {tStart}~{tEnd}" : $"{tStart}~{tEnd}";
            // bk_phone.InnerText = phone;

            // TimeIn/TimeOut
            bk_timein.InnerText = timein;
            bk_timeout.InnerText = timeout;
        }
        catch (Exception ex)
        {
            tool.HtmEnd("Load error: " + ex.Message, 2, "");
        }
        finally
        {
            if (r2 != null && !r2.IsClosed) r2.Close();
            if (r != null && !r.IsClosed) r.Close();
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

    /// Tách chuỗi tên với nhiều kiểu phân tách: 、 , ; | và xuống dòng
    private static IEnumerable<string> SplitNames(string raw)
    {
        if (string.IsNullOrWhiteSpace(raw)) yield break;

        var seps = new[] { '、', ',', ';', '|', '\n', '\r' };
        foreach (var p in raw.Split(seps, StringSplitOptions.RemoveEmptyEntries))
        {
            var name = p.Trim();
            if (!string.IsNullOrWhiteSpace(name))
                yield return name;
        }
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


        if (string.IsNullOrEmpty(af_Account))
        {
            tool.HtmEnd("請登入！", 2, "login.aspx");
        }
    }


    // UPDATE STATUS OF BOOKING AFTER SCAN
    private bool DB_Update_StatusOnly(string bookingCode)
    {
        string status = "";

        // 1️⃣ LẤY STATUS
        DB_Action db = new DB_Action();
        db.SQL_command = "SELECT Booking_Status FROM dk_Booking WHERE Booking_ID = @Booking_ID";
        db.Paramet_cm.Clear();
        db.Paramet_cm.Add("@Booking_ID", bookingCode);

        try
        {
            using (SqlDataReader r = db.DataReaderDB_parameters(db.SQL_command, db.Paramet_cm))
            {
                if (!r.Read())
                    return false;

                status = r["Booking_Status"].ToString();
            }

            // 2️⃣ XÁC ĐỊNH UPDATE
            string sql = "";
            DB_Action dbUpdate = new DB_Action();

            if (status == "1")
            {
                sql = @"UPDATE dk_Booking
                    SET Booking_Status = '3',
                        Booking_TimeIn = GETDATE(),
                        Booking_UpdatedAt = GETDATE(),
                        Booking_UserScan3 = @By
                    WHERE Booking_ID = @ID";
            }
            else if (status == "3")
            {
                sql = @"UPDATE dk_Booking
                    SET Booking_Status = '5',
                        --Booking_TimeOut = GETDATE(),
                        Booking_UpdatedAt = GETDATE(),
                        Booking_UserScan5 = @By,
                        Booking_Met = GETDATE()
                    WHERE Booking_ID = @ID";
            }
            else if (status == "5")
            {
                sql = @"UPDATE dk_Booking
                    SET Booking_Status = '4',
                        Booking_TimeOut = GETDATE(),
                        Booking_UpdatedAt = GETDATE(),
                        Booking_UserScan4 = @By
                    WHERE Booking_ID = @ID";
            }
            else if (status == "4")
            {
                sql = @"UPDATE dk_Booking
                    SET Booking_TimeOut = GETDATE(),
                        Booking_UpdatedAt = GETDATE(),
                        Booking_UserScan4 = @By
                    WHERE Booking_ID = @ID";
            }
            else
            {
                return false;
            }

            dbUpdate.SQL_command = sql;
            dbUpdate.Paramet_cm.Clear();
            dbUpdate.Paramet_cm.Add("@By", af_Account);
            dbUpdate.Paramet_cm.Add("@ID", bookingCode);

            int affected;
            string result = dbUpdate.DataReaderUpdateAction_Parameter(sql, dbUpdate.Paramet_cm, 3);
            return int.TryParse(result, out affected) && affected > 0;
        }
        catch (Exception ex)
        {
            ShowSafeErrorAndRedirect(ex, "Error when update status", "Booking_Info.aspx?id=" + bookingCode);
            return false;
        }
    }



    #region API for AJAX call

    // This function will update vehicle number after scan, only when status = 3 (arrived)
    [WebMethod]
    public static string UpdateVehicleNumber(string bookingCode, string number)
    {
        string newnumber = "";

        // 1️⃣ LẤY STATUS
        DB_Action db = new DB_Action();
        db.SQL_command = "Update dk_Booking SET Booking_VehicleNumber = @number, Booking_UpdatedAt = GETDATE()" +
            "WHERE Booking_ID = @Booking_ID And Booking_Status = 3";
        db.Paramet_cm.Clear();
        db.Paramet_cm.Add("@Booking_ID", bookingCode);
        db.Paramet_cm.Add("@number", number);



        string result = db.DataReaderUpdateAction_Parameter(db.SQL_command, db.Paramet_cm, 3);

        if (result !="0")
        {
            DB_Action db2 = new DB_Action();
            db2.SQL_command = "SELECT Booking_VehicleNumber FROM dk_Booking WHERE Booking_ID = @Booking_ID";
            db2.Paramet_cm.Clear();
            db2.Paramet_cm.Add("@Booking_ID", bookingCode);

            using (SqlDataReader r = db2.DataReaderDB_parameters(db2.SQL_command, db2.Paramet_cm))
            {
                if (r.Read())
                {
                    newnumber = r["Booking_VehicleNumber"].ToString();
                }
            }
        }


        return newnumber;
    }



    // this function will show other user in modal
    [WebMethod]
    public static object OtherUser(string bookingCode)
    {
        try
        {
            var result = new List<object>();
            DB_Action db = new DB_Action();
            db.SQL_command = "SELECT BookingOP_ID, BookingOP_Name FROM dk_BookingOP WHERE BookingOP_Code = @BookingOP_Code";
            db.Paramet_cm.Clear();
            db.Paramet_cm.Add("@BookingOP_Code", bookingCode);

            using (SqlDataReader r = db.DataReaderDB_parameters(db.SQL_command, db.Paramet_cm))
            {
                while (r.Read())
                {
                    result.Add(new
                    {
                        id = r["BookingOP_ID"].ToString(),
                        name = r["BookingOP_Name"].ToString()
                    });
                }
            }
            return new { success = true, data = result };
        }
        catch (Exception ex)
        {
            return new { success = false, message = ex.Message };
        }
    }



    // this function will update other user after edit in modal
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
    public static object SaveOtherUsers(string bookingCode, List<string> userNames)
    {
        try
        {
            // 1. Xóa hết user cũ theo bookingCode | Delete all old users by bookingCode
            DB_Action db1 = new DB_Action();
            string deleteSql = "DELETE FROM dk_BookingOP WHERE BookingOP_Code = @bookingCode";
            db1.SQL_command = deleteSql;
            db1.Paramet_cm.Clear();
            db1.Paramet_cm.Add("@bookingCode", bookingCode);
            db1.DataReaderUpdateAction_Parameter(deleteSql, db1.Paramet_cm, 4);

            // 2. Insert lại danh sách mới | Re-insert new list
            if (userNames != null && userNames.Count > 0)
            {
                
                string insertSql = "INSERT INTO dk_BookingOP (BookingOP_Code, BookingOP_Name) VALUES (@BookingOP_Code, @BookingOP_Name)";

                foreach (var name in userNames)
                {
                    DB_Action db2 = new DB_Action(); // tạo mới mỗi vòng lặp
                    db2.SQL_command = insertSql;
                    db2.Paramet_cm.Clear();
                    db2.Paramet_cm.Add("@BookingOP_Code", bookingCode);
                    db2.Paramet_cm.Add("@BookingOP_Name", name);
                    db2.DataReaderUpdateAction_Parameter(insertSql, db2.Paramet_cm, 2);
                }

            }

            return new { success = true, message = "" };

        }
        catch (Exception ex)
        {
            return new { success = false, message = ex.Message };
        }
    }





    #endregion




    #region Get language and logout button
    protected void Logout_Click(object sender, EventArgs e)
    {
        string lang = GetLangFromCookie();
        string msg = "";

        setCookies.RemoveCookie("LoginUser", "Account");
        setCookies.RemoveCookie("LoginUser", "Name");
        setCookies.RemoveCookie("LoginUser", ""); //清除cookie集合

        switch (lang)
        {
            case "zh":
                msg = "登出成功！";
                break;
            case "en":
                msg = "Logout Success!";
                break;
            case "vi":
                msg = "Đăng xuất thành công!";
                break;
            default:
                msg = "Logout Success!";
                break;
        }

        tool.HtmEnd(msg, 2, "login.aspx");

    }

    private string GetLangFromCookie()
    {
        HttpCookie cookie = Request.Cookies["lang"];
        return cookie != null ? cookie.Value : "en"; // mặc định en
    }

    #endregion

}