using ClosedXML.Excel;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using Newtonsoft.Json.Linq;
using System;
using System.Activities.Expressions;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Text;
using System.Threading;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;
using UglyToad.PdfPig.PdfFonts;


public partial class EM_ExAdd : System.Web.UI.Page
{
    // === 基本參數（對齊 Auditing_Group_list 寫法） ===
    public int PageSize = 10;   // 預設每頁筆數（對齊另一頁）
    public int thisPage = 1;    // 目前頁碼
    tool tool = new tool();
    ck cks = new ck();
    string af_Account = "";

    // ĐỌC GIÁ TRỊ TỪ WEB.CONFIG VÀ LƯU VÀO BIẾN NÀY
    private readonly string appRoot = ConfigurationManager.AppSettings["ApplicationRootPath"] ?? "/";
    private readonly string subPath = ConfigurationManager.AppSettings["appendStr"] ?? "/";


    protected void Page_Load(object sender, EventArgs e)
    {
        GetAccountFromCookie();

        if (!IsPostBack)
        {
            //decimal moneyused = checkusedmoney();
            //if(moneyused > 0)
            //{
            //    p2.Visible = false; p1.Visible = true;
            //    newbutien.Visible = true;

            //    butien.Style["display"] = "none";
            //    trong.Style["display"] = "block";

            divpdf.Style["display"] = "none";
            divupload.Style["display"] = "flex";

            block4.Style["display"] = "none";
            btnSave.Visible = true;

            account.InnerText = af_Account;
            dateadd.InnerText = DateTime.Now.ToString("yyyy-MM-dd");

            LoadData();
            //}
            //else
            //{
            //    p1.Visible = false; p2.Visible = true;
            //    newbutien.Visible = false;

            //    butien.Style["display"] = "none";
            //    trong.Style["display"] = "block";
            //}    

            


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

    private bool CheckUserPermission(string account)
    {
        // QUAN TRỌNG: Nơi định nghĩa quyền.
        // Dù chúng ta đang ở trang review, nhưng quyền được set trên trang danh sách (Menu_id = 95).
        string permissionPage = "MeetingRes_list.aspx"; // change page phù hợp

        DB_Action db = new DB_Action();

        // Câu lệnh SQL kết hợp 2 bảng để lấy thẳng giá trị quyền
        // Bạn hãy thay tên bảng và cột cho đúng
        db.SQL_command = @"
            SELECT 
                P.Permissions_Del
            FROM 
                dk_Permissions AS P
            INNER JOIN 
                dk_Menu AS M ON P.Permissions_MenuId = M.Menu_id
            WHERE 
                P.Permissions_Title = @Account 
                AND M.Menu_Path = @PageName";

        db.Paramet_cm.Clear();
        db.Paramet_cm.Add("@Account", af_Account);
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
                bool hasPermission = Convert.ToBoolean(reader["Permissions_Del"]);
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



    // check used money
    private decimal checkusedmoney()
    {
        DB_Action db = new DB_Action();
        string sql = @"SELECT ExSetup_Used as moneyused FROM dk_ExSetup";
        db.DB_SQLcommand = sql;
        db.Paramet_cm.Clear();
        SqlDataReader rd = db.DataReaderDB_parameters(db.DB_SQLcommand, db.Paramet_cm);
        if (rd.Read())
        {

            if (rd["moneyused"] == DBNull.Value)
            {
                return 0;
            }
            else
            {
                return Convert.ToDecimal(rd["moneyused"]);
            }

            //return Convert.ToDecimal(rd["moneyused"]);
        }
        rd.Close();
        return 0; // Nếu không có dữ liệu nào
    }


    // Get money
    private void LoadData()
    {
        try
        {
            decimal tongtien = 0;
            decimal conlai = 0;
            //decimal canbu = 0;
            decimal dadung = 0;


            DB_Action db = new DB_Action();

            string sql = @"SELECT * FROM dk_ExSetup";

            db.DB_SQLcommand = sql;
            db.Paramet_cm.Clear();

            SqlDataReader rd = db.DataReaderDB_parameters(db.DB_SQLcommand, db.Paramet_cm);

            if (rd.Read())
            {
                //tongtien = rd["ExSetup_MaxMoney"].ToString();
                tongtien = Convert.ToDecimal(rd["ExSetup_MaxMoney"]);
                dadung = Convert.ToDecimal(rd["ExSetup_Used"]);

            }
            rd.Close();

            conlai = tongtien - dadung;

            summoney.InnerText = tongtien.ToString("N0");
            curentmoney.InnerText = conlai.ToString("N0");
            needadd.InnerText = dadung.ToString("N0");

        }
        catch (Exception ex)
        {
            //tool.HtmEnd("Đã có lỗi xảy ra: " + ex.Message, 2 ,"");
            tool.HtmEnd("請先設定預算!", 2, "EM_ExSetup.aspx");

        }


    }


    // Load application info
    private void LoadApplication()
    {
        try
        {
            DB_Action db = new DB_Action();

            string sql = @"SELECT * FROM dk_ExAdd";

            db.DB_SQLcommand = sql;
            db.Paramet_cm.Clear();

            SqlDataReader rd = db.DataReaderDB_parameters(db.DB_SQLcommand, db.Paramet_cm);

            if (rd.Read())
            {
                txt_Note.InnerText = rd["ExAdd_Note"].ToString();
                pdfname.InnerText = rd["ExAdd_FileAttach"].ToString();
                dateadd.InnerText = rd["ExAdd_Date"].ToString();
                account.InnerText = rd["ExAdd_Account"].ToString();

                dateadd2.InnerText = rd["ExAdd_Date"].ToString();
                account2.InnerText = rd["ExAdd_Account"].ToString();

            }
            rd.Close();


        }
        catch (Exception ex)
        {
            tool.HtmEnd("Đã có lỗi xảy ra: " + ex.Message, 2, "");
        }


    }

    // check have application or not
    //private int checkdata()
    //{
    //    try
    //    {
    //        DB_Action db = new DB_Action();
    //        string sql = @"SELECT count(*) as count FROM dk_ExAdd where ExAdd_Status = 0";
    //        db.DB_SQLcommand = sql;
    //        db.Paramet_cm.Clear();
    //        SqlDataReader rd = db.DataReaderDB_parameters(db.DB_SQLcommand, db.Paramet_cm);
    //        if (rd.Read())
    //        {
    //            return Convert.ToInt32(rd["count"]);
    //        }
    //        rd.Close();
    //        return 0; // Nếu không có dữ liệu nào

    //    }
    //    catch (Exception ex)
    //    {
    //        tool.HtmEnd("Đã có lỗi xảy ra: " + ex.Message, 2, "");
    //        return -1; // Trả về -1 nếu có lỗi
    //    }

    //}



    // Hanlde save button
    protected void btnSave_Click(object sender, EventArgs e)
    {

        // Validate decimal cho needadd (số tiền cần bổ sung)
        string moneyget = needadd.InnerText;
        moneyget = moneyget.Replace(",", "");

        decimal needmoney;
        if (!decimal.TryParse(moneyget, out needmoney))
        {
            tool.HtmEnd("金額無效！", 2, "");
            return;
        }

        if (needmoney <= 0)
        {
            tool.HtmEnd("需補充的金額必須大於 0！", 2, "");
            return;
        }

        // Check file attach
        string fileName = "";
        if (pcfFileInput.HasFile)
        {
            fileName = pcfFileInput.FileName; // file name
            //string mimeType = pcfFileInput.PostedFile.ContentType; // loại file
            string folderPath = Server.MapPath("~/ExpenseManagement/ExAdd/");

            // if not have folder yet then create it first
            if (!Directory.Exists(folderPath))
            {
                Directory.CreateDirectory(folderPath);
            }
            string fullPath = Path.Combine(folderPath, fileName);

            pcfFileInput.SaveAs(fullPath);

        }


        //string moneyget = needadd.InnerText;
        //moneyget = moneyget.Replace(",","");
        //decimal needmoney = Convert.ToDecimal(moneyget);

        try
        {

            // Block 1: Add data to dk_ExAdd
            DB_Action db = new DB_Action();

            string sql = @"INSERT INTO dk_ExAdd (ExAdd_Account, ExAdd_Money, ExAdd_Date, ExAdd_Note, ExAdd_FileAttach, ExAdd_Status) 
                                         VALUES (@ExAdd_Account, @ExAdd_Money, getdate(), @ExAdd_Note, @ExAdd_FileAttach, 0)";
                                                 
            db.SQL_command = sql;              
            db.Paramet_cm.Clear();        
            db.Paramet_cm.Add("@ExAdd_Account", af_Account);
            //db.Paramet_cm.Add("@ExAdd_Money", needadd.ToString());
            db.Paramet_cm.Add("@ExAdd_Note", txt_Note.Value);
            //db.Paramet_cm.Add("@ExAdd_FileAttach", fileName);

            //db.Paramet_cm.Add("@ExAdd_Account", "admin");
            db.Paramet_cm.Add("@ExAdd_Money", needmoney.ToString());
            //db.Paramet_cm.Add("@ExAdd_Note", "no");
            db.Paramet_cm.Add("@ExAdd_FileAttach", fileName);


            Response.Write("Before insert<br>");
            db.DataReaderUpdateAction_Parameter(sql, db.Paramet_cm, 1);
            Response.Write("After insert<br>");
            //Response.End();


            // Block 2: Update current money column of dk_ExSetup
            DB_Action db2 = new DB_Action();

            string sql2 = @"update dk_ExSetup set ExSetup_Used=0";

            db2.SQL_command = sql2;
            db2.Paramet_cm.Clear();

            db2.DataReaderUpdateAction_Parameter(sql2, db2.Paramet_cm, 3);


            tool.HtmEnd("「補充預備金申請」已成功建立!", 2, "");


        }
        catch (Exception ex)
        {
            //tool.HtmEnd("Đã có lỗi xảy ra: " + ex.Message, 2, "");

            string safeMessage = System.Web.HttpUtility.JavaScriptStringEncode(ex.Message);

            // log lỗi nếu cần
            //tool.HtmEnd("儲存失敗，請稍後再試: " + ex.Message, 2, "");
            tool.HtmEnd(safeMessage, 2, "");
        }

    }



}
