using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

public partial class MeetingSet_detail : System.Web.UI.Page
{
    private int id;
    tool tool = new tool();
    string af_Account = "";

    string roomid = "";

    protected void Page_Load(object sender, EventArgs e)
    {
        GetAccountFromCookie();

        //if (!int.TryParse(Request.QueryString["id"], out id) || id <= 0)
        //{
        //    tool.HtmEnd("無效的ID - Invalid ID", 2, "MeetingRes_list.aspx");
        //    return;
        //}

        roomid = Request.QueryString["id"];

        if (!IsPostBack)
        {
            // Edit mode
            if(roomid != null && roomid != "")
            {
                LoadBooking(int.Parse(roomid));
            }
            else
            {
                
            }


        }
    }

    #region Global function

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


    #endregion


    #region Helpers

    /// <summary>
    /// SafeStr: đọc string từ SqlDataReader, trả "" nếu null/DBNull
    /// </summary>
    private string SafeStr(SqlDataReader dr, string field)
    {
        int idx = dr.GetOrdinal(field);
        return dr.IsDBNull(idx) ? "" : dr[field].ToString();
    }

    /// <summary>
    /// TimeToText: chuyển cột TIME/STRING thành "HH:mm" (nếu có giây thì vẫn hiển thị được)
    /// </summary>
    private string TimeToText(SqlDataReader dr, string field)
    {
        string raw = SafeStr(dr, field);
        if (string.IsNullOrWhiteSpace(raw)) return "";
        // Cố gắng parse về TimeSpan để format HH:mm, nếu không được thì trả raw
        TimeSpan ts;
        if (TimeSpan.TryParse(raw, out ts))
        {
            // Nếu có giây khác 00 thì hiển thị HH:mm:ss, còn không thì HH:mm
            return ts.Seconds != 0 ? ts.ToString(@"hh\:mm\:ss") : ts.ToString(@"hh\:mm");
        }
        return raw;
    }



    /// <summary>
    /// Lấy Enable (int) từ chkEnable (checkbox) hoặc ddlEnable (dropdown)
    /// </summary>
    private int GetEnableInt()
    {
        // Ưu tiên HtmlInputCheckBox vì bạn đang dùng <input runat="server">
        var hck = this.FindControl("chkIsPublished") as System.Web.UI.HtmlControls.HtmlInputCheckBox;
        if (hck != null) return hck.Checked ? 1 : 0;

        //// Nếu có DropDownList
        //var ddl = this.FindControl("ddlEnable") as DropDownList;
        //if (ddl != null && int.TryParse(ddl.SelectedValue, out var v)) return v;

        // Mặc định
        return 0;
    }

    /// <summary>
    /// Gom ngày đã chọn thành CSV '1,3,5'
    /// - Hỗ trợ CheckBoxList (ID=cblWeekdays) hoặc 7 checkbox rời (w1..w7)
    /// </summary>
    private string GetSelectedDaysCsv()
    {
        // Ưu tiên CheckBoxList nếu có
        var cbl = this.FindControl("cblWeekdays") as CheckBoxList;
        if (cbl != null)
        {
            var vals = cbl.Items.Cast<ListItem>()
                         .Where(i => i.Selected)
                         .Select(i => i.Value.Trim())
                         .Where(v => !string.IsNullOrEmpty(v));
            return string.Join(",", vals);
        }

        // 7 checkbox rời
        var days = new List<string>();
        var map = new[] { "w1", "w2", "w3", "w4", "w5", "w6", "w7" };
        foreach (var id in map)
        {
            var ck = this.FindControl(id) as CheckBox;
            // Nếu là <input runat="server"> kiểu HtmlInputCheckBox:
            if (ck != null)
            {
                if (ck.Checked) days.Add(id.Substring(1)); // "w1" -> "1"
            }
            else
            {
                var hck = this.FindControl(id) as System.Web.UI.HtmlControls.HtmlInputCheckBox;
                if (hck != null && hck.Checked)
                {
                    // ưu tiên Value nếu đã set, fallback từ id
                    var val = string.IsNullOrWhiteSpace(hck.Value) ? id.Substring(1) : hck.Value.Trim();
                    days.Add(val);
                }
            }
        }
        return string.Join(",", days);
    }






    #endregion



    #region Edit mode

    /// <summary>
    /// LoadBooking:
    /// - Lấy dữ liệu 1 record từ dk_SetRoom theo SetRoom_ID
    /// - Gán vào các control trên form: 
    /// </summary>
    private void LoadBooking(int id)
    {
        var d1 = new DB_Action();
        d1.Paramet_cm.Clear();
        d1.Paramet_cm.Add("@ID", id.ToString());

        d1.SQL_command = @"
            SELECT
                SetRoom_Enable,
                SetRoom_Name,
                SetRoom_Days,
                --SetRoom_StartTime,
                --SetRoom_EndTime,
                CONVERT(varchar(5), SetRoom_StartTime, 108) AS StartHHmm,
                CONVERT(varchar(5), SetRoom_EndTime,   108) AS EndHHmm,
                SetRoom_Capacity
            FROM dk_SetRoom
            WHERE SetRoom_ID = @ID
        ";

        SqlDataReader dr = null;
        bool hasReader = false;
        try
        {
            dr = d1.DataReaderDB_parameters(d1.SQL_command, d1.Paramet_cm);
            hasReader = true;

            if (dr != null && dr.Read())
            {
                // phòng
                txtRoomName.Text = SafeStr(dr, "SetRoom_Name");

                // 1) SetRoom_Enable
                int enableVal = 0;
                int.TryParse(SafeStr(dr, "SetRoom_Enable"), out enableVal);
                var chk = this.FindControl("chkIsPublished") as HtmlInputCheckBox;
                if (chk != null)
                {
                    chk.Checked = (enableVal != 0);
                }
                //chkIsPublished.Checked = (enableVal != 0);

                // 2) SetRoom_Days -> tick 7 checkbox rời
                string daysCsv = SafeStr(dr, "SetRoom_Days");
                var selected = (daysCsv ?? "")
                    .Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                    .Select(s => s.Trim())
                    .ToHashSet(StringComparer.OrdinalIgnoreCase);

                w1.Checked = selected.Contains("1");
                w2.Checked = selected.Contains("2");
                w3.Checked = selected.Contains("3");
                w4.Checked = selected.Contains("4");
                w5.Checked = selected.Contains("5");
                w6.Checked = selected.Contains("6");
                w7.Checked = selected.Contains("7");

                // Giờ bắt đầu/kết thúc (time -> HH:mm:ss hoặc HH:mm)
                //tmOpenStart.Text = TimeToText(dr, "SetRoom_StartTime");
                //tmOpenEnd.Text = TimeToText(dr, "SetRoom_EndTime");
                tmOpenStart.Text = SafeStr(dr, "StartHHmm");
                tmOpenEnd.Text = SafeStr(dr, "EndHHmm");

                // Người tham gia
                txtCapacity.Text = SafeStr(dr, "SetRoom_Capacity");


            }
            else
            {
                // Không tìm thấy id -> quay lại list nếu muốn
                // Response.Redirect("MeetingRes_list.aspx");
            }
        }
        finally
        {
            if (hasReader) d1.DataReader_Dispose(); // dùng đúng pattern hiện có
        }
    }


    #endregion




    #region Add mode


    // kiểm tra phòng trùng phía server sau khi nhấn submit
    private bool RoomNameExists(string name)
    {
        var d = new DB_Action();
        d.SQL_command = @"
        SELECT 1
        FROM dbo.dk_SetRoom
        WHERE LTRIM(RTRIM(SetRoom_Name)) = LTRIM(RTRIM(@name))";
        d.Paramet_cm.Clear();
        d.Paramet_cm.Add("@name", name?.Trim() ?? "");
        using (var dr = d.DataReaderDB_parameters(d.SQL_command, d.Paramet_cm))
            return dr != null && dr.Read();
    }



    // hàm này gọi bên client để kiểm tra phòng trùng sau khi điền
    [WebMethod]
    public static string CheckRoomNameUnique(string name, int id /*=0 cho trang Add*/)
    {
        name = (name ?? "").Trim();
        if (string.IsNullOrEmpty(name)) return "empty"; // để client hiển thị “bắt buộc nhập”

        var d = new DB_Action();
        d.SQL_command = @"
        SELECT 1
        FROM dbo.dk_SetRoom
        WHERE LTRIM(RTRIM(SetRoom_Name)) = LTRIM(RTRIM(@name))
          AND (@id = 0 OR SetRoom_ID <> @id)"; // nếu id=0 => trang Add
        d.Paramet_cm.Clear();
        d.Paramet_cm.Add("@name", name);
        d.Paramet_cm.Add("@id", id.ToString());

        using (var dr = d.DataReaderDB_parameters(d.SQL_command, d.Paramet_cm))
        {
            bool exists = (dr != null && dr.Read());
            return exists ? "duplicate" : "ok";
        }
    }


    /// <summary>
    /// InsertBooking: thêm mới một bản ghi vào bảng dk_MRBooking
    /// dựa trên dữ liệu nhập từ form (Add mode).
    /// </summary>
    private void DB_Insert_SetRoom()
    {
        var days = new List<string>();
        if (w1.Checked) days.Add("1");
        if (w2.Checked) days.Add("2");
        if (w3.Checked) days.Add("3");
        if (w4.Checked) days.Add("4");
        if (w5.Checked) days.Add("5");
        if (w6.Checked) days.Add("6");
        if (w7.Checked) days.Add("7");

        string setRoomDays = string.Join(",", days);

        DB_Action d1 = new DB_Action();
        // 1) Kiểm tra tồn tại trước
        var check = new DB_Action();
        check.SQL_command = @"
        SELECT 1
        FROM dbo.dk_SetRoom
        WHERE LTRIM(RTRIM(SetRoom_Name)) = LTRIM(RTRIM(@SetRoom_Name))";
        check.Paramet_cm.Clear();
        check.Paramet_cm.Add("@SetRoom_Name", txtRoomName.Text.Trim());

        using (var dr = check.DataReaderDB_parameters(check.SQL_command, check.Paramet_cm))
        {
            if (dr != null && dr.Read())
            {
                tool.HtmEnd("會議室名稱已存在 (Room name already exists)", 2, "");
                return;
            }
        }

        string sql = @"
        INSERT INTO dk_SetRoom (
            SetRoom_Enable, SetRoom_Name, SetRoom_Days,
            SetRoom_StartTime, SetRoom_EndTime, SetRoom_Capacity,
            SetRoom_CreateAt, SetRoom_CreateBy
        )
        VALUES (
            @SetRoom_Enable, @SetRoom_Name, @SetRoom_Days,
            @SetRoom_StartTime, @SetRoom_EndTime, @SetRoom_Capacity,
            GETDATE(), @SetRoom_CreateBy
        );";

        d1.SQL_command = sql;
        d1.Paramet_cm.Clear();

        d1.Paramet_cm.Add("@SetRoom_Enable", chkIsPublished.Checked ? "1" : "0");
        d1.Paramet_cm.Add("@SetRoom_Name", txtRoomName.Text.Trim());
        d1.Paramet_cm.Add("@SetRoom_Days", setRoomDays);
        d1.Paramet_cm.Add("@SetRoom_StartTime", tmOpenStart.Text.Trim());
        d1.Paramet_cm.Add("@SetRoom_EndTime", tmOpenEnd.Text.Trim());
        d1.Paramet_cm.Add("@SetRoom_Capacity", txtCapacity.Text.Trim());
        d1.Paramet_cm.Add("@SetRoom_CreateBy", af_Account);

        d1.DataReaderUpdateAction_Parameter(d1.SQL_command, d1.Paramet_cm, 1);
        //string affected = d1.DataReaderUpdateAction_Parameter(d1.SQL_command, d1.Paramet_cm, 1);
        //return affected;
    }



    #endregion


    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        // 1) Validate cơ bản
        if (string.IsNullOrWhiteSpace(txtRoomName.Text))
        {
            tool.HtmEnd("請輸入會議室名稱 (Please input room name)", 1, "");
            return;
        }

        // Ít nhất 1 ngày được chọn
        string daysCsv = GetSelectedDaysCsv();
        if (string.IsNullOrEmpty(daysCsv))
        {
            tool.HtmEnd("請選擇至少一個日期 (Please select at least one day)", 1, "");
            return;
        }

        // Time HH:mm
        if (string.IsNullOrWhiteSpace(tmOpenStart.Text) || string.IsNullOrWhiteSpace(tmOpenEnd.Text))
        {
            tool.HtmEnd("請輸入開放時間 (Please select time)", 1, "");
            return;
        }

        if (!TimeSpan.TryParseExact(tmOpenStart.Text.Trim(), "hh\\:mm", CultureInfo.InvariantCulture, out var startTs) ||
            !TimeSpan.TryParseExact(tmOpenEnd.Text.Trim(), "hh\\:mm", CultureInfo.InvariantCulture, out var endTs))
        {
            tool.HtmEnd("時間格式不正確 / Wrong time format (HH:mm)", 1, "");
            return;
        }

        // (Tuỳ chọn) Ràng buộc start < end
        if (startTs >= endTs)
        {
            tool.HtmEnd("開始時間需早於結束時間 (Start must be earlier than End)", 1, "");
            return;
        }

        // Capacity
        if (!int.TryParse(txtCapacity.Text.Trim(), out var capacity) || capacity < 0)
        {
            tool.HtmEnd("可容納人數需為非負整數 (Capacity must be a non-negative integer)", 1, "");
            return;
        }

        // 2) Lấy trạng thái Enable (int) từ chkEnable hoặc ddlEnable
        int enableInt = GetEnableInt();


        // Edit mode
        if (roomid != null && roomid != "")
        {
            // 3) Chuẩn bị UPDATE
            var d1 = new DB_Action();
            d1.SQL_command = @"
                UPDATE dk_SetRoom
                SET
                    SetRoom_Enable     = @SetRoom_Enable,
                    SetRoom_Name       = @SetRoom_Name,
                    SetRoom_Days       = @SetRoom_Days,
                    SetRoom_StartTime  = @SetRoom_StartTime,
                    SetRoom_EndTime    = @SetRoom_EndTime,
                    SetRoom_Capacity   = @SetRoom_Capacity,
                    SetRoom_UpdateAt   = GETDATE(),
                    SetRoom_UpdateBy   = @SetRoom_UpdateBy
                WHERE SetRoom_ID = @SetRoom_ID;
            ";

            d1.Paramet_cm.Clear();
            d1.Paramet_cm.Add("@SetRoom_Enable", enableInt.ToString());                     // INT
            d1.Paramet_cm.Add("@SetRoom_Name", txtRoomName.Text.Trim());       // NVARCHAR
            d1.Paramet_cm.Add("@SetRoom_Days", daysCsv);                        // NVARCHAR '1,3,5'
            d1.Paramet_cm.Add("@SetRoom_StartTime", startTs.ToString(@"hh\:mm")); // TIME - truyền "HH:mm" ok
            d1.Paramet_cm.Add("@SetRoom_EndTime", endTs.ToString(@"hh\:mm"));   // TIME
            d1.Paramet_cm.Add("@SetRoom_Capacity", capacity.ToString());                     // INT
            d1.Paramet_cm.Add("@SetRoom_UpdateBy", af_Account);                   // NVARCHAR
            d1.Paramet_cm.Add("@SetRoom_ID", roomid);                                 // INT (id đọc từ QueryString ở Page_Load)

            try
            {
                string result = d1.DataReaderUpdateAction_Parameter(d1.SQL_command, d1.Paramet_cm, 3);

                if (int.TryParse(result, out var rows) && rows > 0)
                {
                    tool.HtmEnd("更新成功", 2, "MeetingSet_list.aspx");
                }
                else
                {
                    // Debug chi tiết
                    string debugInfo = "Result: " + result + "\n";
                    debugInfo += "ID: " + id + "\n";
                    debugInfo += "Room Name: " + txtRoomName.Text.Trim() + "\n";

                    Response.Write("<pre>" + debugInfo + "</pre>");
                    Response.End();
                }
            }
            catch (SqlException sx)
            {
                // FULL SQL ERROR
                Response.Write("<h3 style='color:red;'>SQL Exception:</h3>");
                Response.Write("<pre style='background:#ffe6e6; padding:15px;'>");
                Response.Write(Server.HtmlEncode(sx.ToString()));
                Response.Write("</pre>");
                Response.End();
            }
            catch (Exception ex)
            {
                // FULL GENERAL ERROR
                Response.Write("<h3 style='color:orange;'>General Exception:</h3>");
                Response.Write("<pre style='background:#fff3cd; padding:15px;'>");
                Response.Write(Server.HtmlEncode(ex.ToString()));
                Response.Write("</pre>");
                Response.End();
            }
        }
        // Add new mode
        else
        {
            //DB_Insert_SetRoom();
            try
            {
                DB_Insert_SetRoom(); // ném lỗi nếu thất bại
                tool.HtmEnd("新增成功 (Created successfully)", 2, "MeetingSet_list.aspx"); // báo thành công
            }
            catch (Exception ex)
            {
                // TODO: log ex (ex.ToString())
                tool.HtmEnd("發生錯誤，請稍後再試 (Error occurred)" + ex, 1, "MeetingSet_add.aspx");
            }
        }



    }



}