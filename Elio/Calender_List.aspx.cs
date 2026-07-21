using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Calender_List : System.Web.UI.Page
{

    public static string af_Account = "";
    Set_Cookies ck = new Set_Cookies();

    private static readonly string WriteLog = ConfigurationManager.AppSettings["WriteLog"] ?? "0";

    protected void Page_Load(object sender, EventArgs e)
    {
        af_Account = ck.GetFromCookie("LoginUser", "Account");

        if (!IsPostBack)
        {
            //LoadDepartmentFilters();
            LoadDepartmentFilters2();

        }
    }

    #region Class helper

    // Class to get data for label Department
    public class Department
    {
        public string ID { get; set; }
        public string Name { get; set; }
        public string ColorCode { get; set; }
    }

    // Class to get data from DB to fill in view -> Event
    public class EventObj
    {
        public string id { get; set; } // Phải có thuộc tính id
        public int ispublic { get; set; }
        public string title { get; set; }
        public string start { get; set; }
        public string end { get; set; }
        public string project { get; set; }
        public bool allDay { get; set; } // Thêm thuộc tính này
        public string content { get; set; }

    }

    // Class to get data from Client to update in DB
    public class UpdateDataObj
    {
        public string id { get; set; }
        public int ispublic { get; set; }
        public string title { get; set; }
        public string content { get; set; }
        public string startDate { get; set; }
        public string startTime { get; set; }
        public string endDate { get; set; }
        public string endTime { get; set; }
    }

    #endregion

    // This function will fill label checkbox in view depend on data in dk_Calendar and this department is 'F'
    private void LoadDepartmentFilters()
    {
        DB_Action db = new DB_Action();
        string sqlcalendar = @"select distinct c.Calendar_BASPTY001, c.Calendar_BASPTY002 from dk_Calendar c 
                                left join BASPTY p on p.PTY001 = c.Calendar_BASPTY001 
                                where p.PTY010 = 'F'";

        // 1. Chuẩn bị bảng màu (Bạn có thể thêm bớt mã màu tùy ý ở đây)
        // 1. Create array color for department
        string[] colorPalette = {
        "#dd7871", // Đỏ nhạt
        "#e8defe", // Tím nhạt
        "#d8f1d3", // Xanh lá nhạt
        "#f6dcce", // Cam nhạt
        "#fef4d4", // Vàng nhạt
        "#cfe2f3", // Xanh dương nhạt
        "#d9ead3"  // Xanh lục nhạt
    };

        db.SQL_command = sqlcalendar;
        db.Paramet_cm.Clear();

        List<Department> departments = new List<Department>();
        int colorIndex = 0; // Biến đếm để lấy màu - variable get color

        try
        {
            db.DB_dr = db.DataReaderDB_parameters(db.SQL_command, db.Paramet_cm);

            // 2. Dùng WHILE để lấy tất cả các dòng dữ liệu
            // 2. Use while to get data match
            while (db.DB_dr.Read())
            {
                string id = db.DB_dr["Calendar_BASPTY001"].ToString();
                string name = db.DB_dr["Calendar_BASPTY002"].ToString();

                // 3. Gán màu từ bảng màu (dùng phép chia lấy dư % để xoay vòng nếu hết màu)
                // 3. Get color > set to list
                string color = colorPalette[colorIndex % colorPalette.Length];

                departments.Add(new Department
                {
                    ID = id,
                    Name = name,
                    ColorCode = color
                });

                colorIndex++; // Tăng chỉ số để dòng tiếp theo lấy màu tiếp theo - next department will get next color
            }
        }
        catch (Exception ex)
        {
            // Xử lý lỗi nếu có - Alert if have error
        }
        finally
        {
            db.DataReader_Dispose();
        }

        // 4. Bind toàn bộ danh sách vào Repeater
        // 4. Bind data to Repeater in view
        rptDepartments.DataSource = departments;
        rptDepartments.DataBind();
    }


    //load department này sẽ ẩn luôn checkbox trong trường hợp event ko thỏa so với account > nếu có ít nhất 1 event thỏa điều kiện thì checkbox mới hiện
    // hàm này hiện tại chưa real time sau khi public = 0 hay 1, user kia vẫn phải reload trang
    private void LoadDepartmentFilters2()
    {
        DB_Action db = new DB_Action();
        // Thêm logic lọc: Chỉ lấy phòng ban có sự kiện Public HOẶC sự kiện Private của chính mình
        string sqlcalendar = @"SELECT DISTINCT c.Calendar_BASPTY001, c.Calendar_BASPTY002 
                            FROM dk_Calendar c 
                            LEFT JOIN BASPTY p ON p.PTY001 = c.Calendar_BASPTY001 
                            WHERE p.PTY010 = 'F' 
                            AND (c.Calendar_isPublic = 1 OR c.Calendar_CreateBy = @currentUser)";

        string[] colorPalette = { "#dd7871", "#e8defe", "#d8f1d3", "#f6dcce", "#fef4d4", "#cfe2f3", "#d9ead3" };

        db.SQL_command = sqlcalendar;
        db.Paramet_cm.Clear();
        // Dùng biến af_Account được gán ở Page_Load
        db.Paramet_cm.Add("@currentUser", af_Account);

        List<Department> departments = new List<Department>();
        int colorIndex = 0;

        try
        {
            // Sử dụng DataReader để lấy dữ liệu
            using (SqlDataReader dr = db.DataReaderDB_parameters(db.SQL_command, db.Paramet_cm))
            {
                while (dr.Read())
                {
                    string id = dr["Calendar_BASPTY001"].ToString();
                    string name = dr["Calendar_BASPTY002"].ToString();
                    string color = colorPalette[colorIndex % colorPalette.Length];

                    departments.Add(new Department { ID = id, Name = name, ColorCode = color });
                    colorIndex++;
                }
            }
        }
        catch (Exception ex) { /* Log lỗi nếu cần */ }
        finally { db.DataReader_Dispose(); }

        rptDepartments.DataSource = departments;
        rptDepartments.DataBind();
    }

    // This function call Event for ajax in view
    /// <summary>
    /// Event will be control by Calendar_Iswork and Calendar_CreateBy
    /// if Calendar_Iswork = 1: All account will see this event
    /// if Calendar_Iswork = 0: Just account who create it can see this event
    /// </summary> 
    /// <param name="keyword"></param>
    /// <returns></returns>
    [WebMethod]
    public static List<EventObj> GetEvents(string keyword)
    {
        Set_Cookies ck = new Set_Cookies();
        string current_User = ck.GetFromCookie("LoginUser", "Account");

        DB_Action db = new DB_Action();
        // 1. Query to get date of event
        //string sql = @"SELECT Calendar_ID, Calendar_isPublic, Calendar_Title, 
        //                  -- Lấy 10 ký tự đầu: YYYY-MM-DD
        //                  CONVERT(VARCHAR(10), Calendar_StartDate, 120) as SDate,
        //                  -- Lấy 8 ký tự đầu của giờ: HH:mm:ss
        //                  LEFT(CAST(Calendar_StartTime AS VARCHAR), 8) as STime,

        //                  CONVERT(VARCHAR(10), Calendar_EndDate, 120) as EDate,
        //                  LEFT(CAST(Calendar_EndTime AS VARCHAR), 8) as ETime,
        //                  Calendar_BASPTY002,
        //                  Calendar_Content
        //           FROM dk_Calendar 
        //           WHERE (Calendar_isPublic = 1 OR (Calendar_isPublic = 0 AND Calendar_CreateBy = @currentUser))";
        string sql = @"SELECT Calendar_ID, Calendar_isPublic, Calendar_Title, 
                          -- Lấy 10 ký tự đầu: YYYY-MM-DD
                          CONVERT(VARCHAR(10), Calendar_StartDate, 120) as SDate,
                          -- Lấy 8 ký tự đầu của giờ: HH:mm:ss
                          CONVERT(VARCHAR(8), Calendar_StartTime, 108) as STime,
                          
                          CONVERT(VARCHAR(10), Calendar_EndDate, 120) as EDate,
                          CONVERT(VARCHAR(8), Calendar_EndTime, 108) as ETime,
                          Calendar_BASPTY002,
                          Calendar_Content
                   FROM dk_Calendar 
                   WHERE (Calendar_isPublic = 1 OR (Calendar_isPublic = 0 AND Calendar_CreateBy = @currentUser))";

        // Thêm tham số current_User để so sánh với Calendar_CreateBy
        db.Paramet_cm.Add("@currentUser", current_User);


        // 2. Add condition if keyword not null
        if (!string.IsNullOrEmpty(keyword))
        {
            // filter by title and department
            sql += " and (UPPER(Calendar_Title) LIKE UPPER(@keyword) OR UPPER(Calendar_BASPTY002) LIKE UPPER(@keyword))";
            db.Paramet_cm.Add("@keyword", "%" + keyword.Trim() + "%");
        }

        db.SQL_command = sql;

        DataTable dt = new DataTable();
        SqlDataReader drList = db.DataReaderDB_parameters(db.SQL_command, db.Paramet_cm);
        dt.Load(drList);
        db.DataReader_Dispose();

        List<EventObj> eventList = new List<EventObj>();

        foreach (DataRow dr in dt.Rows)
        {
            string sTime = dr["STime"].ToString();
            string eTime = dr["ETime"].ToString();
            string sDate = dr["SDate"].ToString();
            string eDate = dr["EDate"].ToString();

            // LOGIC CỦA BẠN: 
            // 1. if start time and end time is from 7am-8pm -> event all day
            // or end date > start date -> event all day
            bool isAllDay = (sTime == "07:00:00" && eTime == "20:00:00") || (sDate != eDate);

            eventList.Add(new EventObj
            {
                id = dr["Calendar_ID"].ToString(),
                ispublic = Convert.ToInt32(dr["Calendar_isPublic"]),
                title = dr["Calendar_Title"].ToString(),
                start = sDate + "T" + sTime,
                end = eDate + "T" + eTime,
                project = dr["Calendar_BASPTY002"].ToString(),
                allDay = isAllDay,
                content = dr["Calendar_Content"].ToString(),
            });
        }

        return eventList;
    }



    // Ajax handle delete event
    [WebMethod]
    public static string DeleteEvent(string id)
    {
        try
        {
            DB_Action db = new DB_Action();

            string sql = @"Delete from dk_Calendar where Calendar_ID = @id";

            db.SQL_command = sql;
            db.Paramet_cm.Clear();
            db.Paramet_cm.Add("@id", id);

            db.DataReaderUpdateAction_Parameter(db.SQL_command, db.Paramet_cm, 4);
            //db.DataReader_Dispose();
            return "1";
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

        //return "";
    }




    // Ajax handle update event
    [WebMethod]
    public static string UpdateEvent(UpdateDataObj data)
    {
        try
        {
            Set_Cookies ck = new Set_Cookies();
            string current_User = ck.GetFromCookie("LoginUser", "Account");

            if (data == null || string.IsNullOrEmpty(data.id)) return "0";

            TimeSpan timeS = TimeSpan.Parse(data.startTime);
            TimeSpan timeE = TimeSpan.Parse(data.endTime);

            DateTime selectedsDate;
            DateTime selectedeDate;
            string dateS = "";
            string dateE = "";


            if (DateTime.TryParse(data.startDate, out selectedsDate))
            {
                // Sử dụng selectedDate
                dateS = selectedsDate.ToString("yyyy-MM-dd");
            }
            if (DateTime.TryParse(data.endDate, out selectedeDate))
            {
                // Sử dụng selectedDate
                dateE = selectedeDate.ToString("yyyy-MM-dd");
            }

            DB_Action db = new DB_Action();

            string sql = @"Update dk_Calendar set Calendar_isPublic = @isPublic,
                            Calendar_Title = @title, Calendar_StartDate = @sdate, Calendar_EndDate = @edate, 
                            Calendar_StartTime = @stime, Calendar_EndTime = @etime, Calendar_Content = @content, 
                            Calendar_UpdateBy = @updateby, Calendar_UpdateAt = getdate() 
                            where Calendar_ID = @id";


            db.SQL_command = sql;
            db.Paramet_cm.Clear();
            db.Paramet_cm.Add("@id", data.id);
            db.Paramet_cm.Add("@isPublic", data.ispublic.ToString());
            db.Paramet_cm.Add("@title", data.title);
            db.Paramet_cm.Add("@sdate", dateS);
            db.Paramet_cm.Add("@edate", dateE);
            db.Paramet_cm.Add("@stime", timeS.ToString());
            db.Paramet_cm.Add("@etime", timeE.ToString());
            db.Paramet_cm.Add("@content", data.content);
            db.Paramet_cm.Add("@updateby", current_User);

            db.DataReaderUpdateAction_Parameter(db.SQL_command, db.Paramet_cm, 3);
            //db.DataReader_Dispose();

            return "1";
        }
        catch (Exception ex)
        {
            // Write log into Dir /Logs/
            if (WriteLog == "1")
            {
                Logger.Write(ex.Message, "Calender_List.aspx");
            }
            // ĐẨY LỖI SANG AJAX ERROR
            //throw new Exception(ex.Message);
            return "Lỗi Server: " + ex.Message + " | Chi tiết: " + ex.StackTrace;
        }

        //return "";
    }


}