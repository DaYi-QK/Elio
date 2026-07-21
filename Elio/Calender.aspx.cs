using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Calender : System.Web.UI.Page
{
    tool tool = new tool();
    public string id = "";
    string af_Account = "";

    private readonly string WriteLog = ConfigurationManager.AppSettings["WriteLog"] ?? "0";


    protected void Page_Load(object sender, EventArgs e)
    {
        GetAccountFromCookie();
        if (!IsPostBack)
        {
            id = Request.QueryString["id"]; //Request["id"] != null
            // Edit mode
            if (id!=null)
            {
                // Load calendar data based on the provided id
                LoadCalendarData(id);
                //chkIswork.Enabled = false;
                txtTitle.Enabled = false;
                sDate.Enabled = false;
                eDate.Enabled = false;
                sTime.Enabled = false;
                eTime.Enabled = false;
                txtContent.Enabled = false;
            }
            // Add New calendar mode
            else
            {
                BindDepartment();
            }
        }
    }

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

    /// <summary>
    /// Load data of canlendar if id!= null => current not in use because edit mode run on Calender_List page
    /// </summary>
    /// <param name="calendarId"></param>
    public void LoadCalendarData(string calendarId)
    {
        DB_Action db = new DB_Action();

        string sqlcalendar = @"select * from dk_Calendar where Calendar_ID = @CalendarID";

        db.SQL_command = sqlcalendar;
        db.Paramet_cm.Clear();
        db.Paramet_cm.Add("@CalendarID", calendarId);
        db.DB_dr = db.DataReaderDB_parameters(db.SQL_command, db.Paramet_cm);
        if (db.DB_dr.Read())
        {
            //chkIswork.Value = db.DB_dr["Calendar_isPublic"].ToString();
            chkIspublic.Checked = Convert.ToInt32(db.DB_dr["Calendar_isPublic"]) == 1;

            txtTitle.Text   = db.DB_dr["Calendar_Title"].ToString();
            //sDate.Text      = db.DB_dr["Calendar_StartDate"].ToString();
            DateTime startdate;
            if(DateTime.TryParse(db.DB_dr["Calendar_StartDate"].ToString(), out startdate))
            {
                sDate.Text = startdate.ToString("yyyy-MM-dd");
            }
            DateTime enddate;
            if (DateTime.TryParse(db.DB_dr["Calendar_EndDate"].ToString(), out enddate))
            {
                eDate.Text = enddate.ToString("yyyy-MM-dd");
            }

            TimeSpan startTime, endTime;
            if (TimeSpan.TryParse(db.DB_dr["Calendar_StartTime"].ToString(), out startTime))
            {
                sTime.Text = startTime.ToString(@"hh\:mm");
            }
            if (TimeSpan.TryParse(db.DB_dr["Calendar_EndTime"].ToString(), out endTime))
            {
                eTime.Text = endTime.ToString(@"hh\:mm");
            }


            txtContent.Text = db.DB_dr["Calendar_Content"].ToString();
        }
        db.DataReader_Dispose();
    }



    private void BindDepartment()
    {
        //ddlDepartment.Items.Clear();
        //ddlDepartment.Items.Add(new ListItem("請選擇", ""));

        DB_Action db = new DB_Action();
        db.SQL_command = @"SELECT DISTINCT p.PTY001, p.PTY002
            FROM BASPTY p
            WHERE
            (
                /* Case 1: PTY009 = 2 → chỉ lấy đúng dòng đó */
                EXISTS (
                    SELECT 1
                    FROM BASUSR u
                    JOIN BASPTY bp ON u.USR005 = bp.PTY001
                    WHERE u.USR001 = @Account
                      AND bp.PTY009 = 2
                      AND p.PTY001 = bp.PTY001
                )
            
                OR
            
                /* Case 2: PTY009 ≠ 2 & PTY012 có giá trị → lấy các dòng con */
                EXISTS (
                    SELECT 1
                    FROM BASUSR u
                    JOIN BASPTY bp ON u.USR005 = bp.PTY001
                    WHERE u.USR001 = @Account
                      AND bp.PTY009 <> 2
                      AND bp.PTY012 IS NOT NULL
                      AND bp.PTY012 <> ''
                      AND p.PTY012 = bp.PTY001
                )
            
                OR
            
                /* Case 3: PTY009 ≠ 2 & PTY012 NULL → lấy toàn bộ */
                EXISTS (
                    SELECT 1
                    FROM BASUSR u
                    JOIN BASPTY bp ON u.USR005 = bp.PTY001
                    WHERE u.USR001 = @Account
                      AND bp.PTY009 <> 2
                      AND (bp.PTY012 IS NULL OR bp.PTY012 = '')
                )
            );

            ";
        db.Paramet_cm.Clear();
        db.Paramet_cm.Add("@Account",af_Account);
        SqlDataReader r = null;
        try
        {
            r = db.DataReaderDB_parameters(db.SQL_command, db.Paramet_cm);
            while (r.Read())
            {
                string id = r["PTY001"].ToString();
                string name = r["PTY002"].ToString();

                var item = new ListItem(name, id.ToString());   // value = Id
                ddlDepartment.Items.Add(item);
            }
        }
        finally { if (r != null && !r.IsClosed) r.Close(); }
    }

    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        //Validation and submission logic here
        if(string.IsNullOrEmpty(txtTitle.Text))
        {
            lbMessage.Style["color"] = "red";
            lbMessage.Attributes["data-i18n"] = "lbMessage";
            lbMessage.InnerText = "Calendar Name is required.";
           
            return;
        }
        if (string.IsNullOrEmpty(sDate.Text))
        {
            lbMessage.Style["color"] = "red";
            lbMessage.Attributes["data-i18n"] = "lbMessage";
            lbMessage.InnerText = "Calendar Name is required.";

            return;
        }
        if (string.IsNullOrEmpty(eDate.Text))
        {
            lbMessage.Style["color"] = "red";
            lbMessage.Attributes["data-i18n"] = "lbMessage";
            lbMessage.InnerText = "Calendar Name is required.";

            return;
        }
        if (string.IsNullOrEmpty(sTime.Text))
        {
            lbMessage.Style["color"] = "red";
            lbMessage.Attributes["data-i18n"] = "lbMessage";
            lbMessage.InnerText = "Calendar Name is required.";

            return;
        }
        if (string.IsNullOrEmpty(eTime.Text))
        {
            lbMessage.Style["color"] = "red";
            lbMessage.Attributes["data-i18n"] = "lbMessage";
            lbMessage.InnerText = "Calendar Name is required.";

            return;
        }


        //string depid = "";
        //string depname = "";

        // Parse dates and times

        //DateTime dateS = DateTime.Parse(sDate.Text);
        //DateTime dateE = DateTime.Parse(eDate.Text);
        TimeSpan timeS = TimeSpan.Parse(sTime.Text);
        TimeSpan timeE = TimeSpan.Parse(eTime.Text);

        DateTime selectedsDate;
        DateTime selectedeDate;
        string dateS = "";
        string dateE = "";


        if (DateTime.TryParse(sDate.Text, out selectedsDate))
        {
            // Sử dụng selectedDate
            dateS = selectedsDate.ToString("yyyy-MM-dd");
        }
        if (DateTime.TryParse(eDate.Text, out selectedeDate))
        {
            // Sử dụng selectedDate
            dateE = selectedeDate.ToString("yyyy-MM-dd");
        }


        // Edit mode
        if (Request["id"] != null)
        {
            // Update existing calendar logic here
        }
        // Add New calendar mode
        else
        {
            try
            {
                // Add new calendar logic here
                DB_Action db1 = new DB_Action();
                string d1_Status = "";

                string sqladd = @"Insert into dk_Calendar 
            (Calendar_isPublic, Calendar_Title, Calendar_StartDate, Calendar_EndDate, Calendar_StartTime, Calendar_EndTime, Calendar_Content, Calendar_BASPTY001, Calendar_BASPTY002, Calendar_CreateBy, Calendar_CreateAt) 
            values (@chkIspublic, @txtTitle, @sDate, @eDate, @sTime, @eTime, @txtContent, @pty001, @pty002, @createby, getdate())";

                int ispublic = chkIspublic.Checked ? 1 : 0;

                db1.SQL_command = sqladd;
                db1.Paramet_cm.Clear();
                db1.Paramet_cm.Add("@chkIspublic", ispublic.ToString());
                db1.Paramet_cm.Add("@txtTitle", txtTitle.Text);
                db1.Paramet_cm.Add("@sDate", dateS.ToString());
                db1.Paramet_cm.Add("@eDate", dateE.ToString());
                db1.Paramet_cm.Add("@sTime", timeS.ToString());
                db1.Paramet_cm.Add("@eTime", timeE.ToString());
                db1.Paramet_cm.Add("@txtContent", txtContent.Text);
                db1.Paramet_cm.Add("@pty001", ddlDepartment.SelectedValue);
                db1.Paramet_cm.Add("@pty002", ddlDepartment.SelectedItem.Text);
                db1.Paramet_cm.Add("@createby", af_Account);

                d1_Status = db1.DataReaderUpdateAction_Parameter(db1.SQL_command, db1.Paramet_cm, 1);

                int affectedRows;
                if (int.TryParse(d1_Status, out affectedRows) && affectedRows > 0)
                {
                    string lang =
                                Request.Cookies["lang"]?.Value
                                ?? "en";

                    // change status text depend lang
                    string txtsuccess;
                    switch (lang)
                    {
                        case "zh":
                            txtsuccess = "新增成功";
                            break;
                        case "vi":
                            txtsuccess = "Thêm lịch thành công";
                            break;
                        default:
                            txtsuccess = "Insert Success";
                            break;
                    }
                    tool.HtmEnd(txtsuccess, 2, "Calender_List.aspx");
                }
                else
                {
                    tool.HtmEnd("新增失敗 - Insert Error", 2, "");
                }
                db1.DataReader_Dispose();
            }
            catch (Exception ex)
            {
                // Write log into Dir /Logs/
                if (WriteLog == "1")
                {
                    Logger.Write(ex.Message, "Calender_List.aspx");
                }
                // ĐẨY LỖI SANG AJAX ERROR
                throw new Exception(ex.Message);
            }

        }

    }












}