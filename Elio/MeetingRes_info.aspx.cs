using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class MeetingRes_info : System.Web.UI.Page
{
    private int id;
    tool tool = new tool();
    //string af_Account = "";

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!int.TryParse(Request.QueryString["id"], out id) || id <= 0)
        {
            tool.HtmEnd("無效的ID - Invalid ID", 2, "");
            return;
        }

        if (!IsPostBack)
        {
            // CHỈ chạy khi lần đầu load trang
            LoadBooking(id);

            var abs = new Uri(Request.Url,
                ResolveUrl("https://4beceade9b25.ngrok-free.app/MeetingRes_info.aspx?id=" + id)).ToString();
            imgQr.ImageUrl = "qrcode.ashx?t=" + Server.UrlEncode(abs) + "&s=300";
            imgQr.AlternateText = "QR for booking " + id;
        }
    }



    /// <summary>
    /// LoadBooking:
    /// - Lấy dữ liệu 1 record từ dk_MRBooking theo MRBooking_ID
    /// - Gán vào các control trên form: txtTopic, ddlRoom, dtDate, tmStart, tmEnd, ...
    /// - chkCancel được tick nếu MRBooking_Status = "已取消"
    /// </summary>
    private void LoadBooking(int id)
    {
        var d1 = new DB_Action();
        d1.Paramet_cm.Clear();
        d1.Paramet_cm.Add("@ID", id.ToString());

        d1.SQL_command = @"
            SELECT
                MRBooking_Subject,
                MRBooking_Room,
                MRBooking_CompanyName,
                MRBooking_MeetingDate,
                MRBooking_StartTime,
                MRBooking_EndTime,
                MRBooking_Applicant,
                MRBooking_UserJoin,
                MRBooking_OtherUser,
                MRBooking_ContactPerson,
                MRBooking_ContactPhone,
                MRBooking_Status
            FROM dk_MRBooking
            WHERE MRBooking_ID = @ID
        ";

        SqlDataReader dr = null;
        bool hasReader = false;
        try
        {
            dr = d1.DataReaderDB_parameters(d1.SQL_command, d1.Paramet_cm);
            hasReader = true;

            if (dr != null && dr.Read())
            {
                // Chủ đề
                txtTopic.Text = SafeStr(dr, "MRBooking_Subject");

                // Phòng
                string room = SafeStr(dr, "MRBooking_Room");
                //if (ddlRoom.Items.FindByValue(room) == null && !string.IsNullOrEmpty(room))
                //    ddlRoom.Items.Add(new System.Web.UI.WebControls.ListItem(room, room));
                //ddlRoom.SelectedValue = room;
                ddlRoom.Text = room;

                // Ngày
                DateTime d;
                if (!dr.IsDBNull(dr.GetOrdinal("MRBooking_MeetingDate")) &&
                    DateTime.TryParse(dr["MRBooking_MeetingDate"].ToString(), out d))
                {
                    dtDate.Text = d.ToString("yyyy-MM-dd");
                }

                // Giờ bắt đầu/kết thúc (time -> HH:mm:ss hoặc HH:mm)
                tmStart.Text = TimeToText(dr, "MRBooking_StartTime");
                tmEnd.Text = TimeToText(dr, "MRBooking_EndTime");

                // Người tham gia
                txtMembersIn.Text = SafeStr(dr, "MRBooking_UserJoin");
                txtMembersOut.Text = SafeStr(dr, "MRBooking_OtherUser");

                // Công ty + liên hệ
                txtCompany.Text = SafeStr(dr, "MRBooking_CompanyName");
                txtContact.Text = SafeStr(dr, "MRBooking_ContactPerson");
                txtPhone.Text = SafeStr(dr, "MRBooking_ContactPhone");

                // Trạng thái -> checkbox hủy
                //string status = SafeStr(dr, "MRBooking_Status");
                //chkCancel.Checked = (status == "已取消");

                string status = SafeStr(dr, "MRBooking_Status");

                // Lưu trạng thái gốc để dùng khi update nếu user không tick gì
                ViewState["origStatus"] = status;

                // Set checkbox theo trạng thái hiện tại
                //chkCancel.Checked = (status == "已取消");
                //chkDone.Checked = (status == "已確認");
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








}