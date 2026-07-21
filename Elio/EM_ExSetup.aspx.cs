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


public partial class EM_ExSetup : System.Web.UI.Page
{
    // === 基本參數（對齊 Auditing_Group_list 寫法） ===
    public int PageSize = 10;   // 預設每頁筆數（對齊另一頁）
    public int thisPage = 1;    // 目前頁碼
    tool tool = new tool();
    ck cks = new ck();
    string af_Account = "";



    protected void Page_Load(object sender, EventArgs e)
    {
        GetAccountFromCookie();

        if (!IsPostBack)
        {
            LoadData();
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


    private void LoadData()
    {
        // Load dữ liệu để hiển thị lên form (nếu cần)
        // Ví dụ: load danh sách manager, currency, status vào dropdown
        try
        {
            DB_Action db = new DB_Action();

            string sql = @"SELECT * FROM dk_ExSetup"; // Thay bằng câu SQL thực tế để lấy danh sách manager

            db.DB_SQLcommand = sql;
            db.Paramet_cm.Clear();

            SqlDataReader rd = db.DataReaderDB_parameters(db.DB_SQLcommand, db.Paramet_cm);

            if (rd.Read())
            {
                txt_AccountCode.Text = rd["ExSetup_Code"].ToString();
                txt_AccountName.Text = rd["ExSetup_AccountName"].ToString();
                dd_Manager.Value = rd["ExSetup_User"].ToString();
                dd_Currency.Value = rd["ExSetup_Currency"].ToString();

                decimal maxmoney = Convert.ToDecimal(rd["ExSetup_MaxMoney"]);
                txt_MaxMoney.Text = maxmoney.ToString("#,##0");
                decimal minmoney = Convert.ToDecimal(rd["ExSetup_MinMoney"]);
                txt_MinMoney.Text = minmoney.ToString("#,##0");

                //txt_MaxMoney.Text = rd["ExSetup_MaxMoney"].ToString();
                //txt_MinMoney.Text = rd["ExSetup_MinMoney"].ToString();

                txt_AccountingCode.Text = rd["ExSetup_AccountingCode"].ToString();
                dd_Status.Value = rd["ExSetup_Status"].ToString();

                // clock textbox
                txt_AccountCode.Enabled = false; // Mã tài khoản không được phép sửa sau khi đã tạo
                txt_AccountName.Enabled = false;
                dd_Manager.Disabled = true;
                dd_Currency.Disabled = true;
                txt_MaxMoney.Enabled = false;
                txt_MinMoney.Enabled = false;
                txt_AccountingCode.Enabled = false;
                dd_Status.Disabled = true;
                btnSave.Visible = false;

            }
            else
            {
                // open form
                txt_AccountCode.Enabled = true; // Mã tài khoản không được phép sửa sau khi đã tạo
                txt_AccountName.Enabled = true;
                dd_Manager.Disabled = false;
                dd_Currency.Disabled = false;
                txt_MaxMoney.Enabled = true;
                txt_MinMoney.Enabled = true;
                txt_AccountingCode.Enabled = true;
                dd_Status.Disabled = false;
                btnSave.Visible = true;
            }
            rd.Close();

        }
        catch (Exception ex) 
        { 
            tool.HtmEnd("Error loading data: " + ex.Message, 1, "");
        }
    }



    protected void btnSave_Click(object sender, EventArgs e)
    {
        // get value from dropdown control
        string manager = dd_Manager.Value;
        string currency = dd_Currency.Value;
        string status = dd_Status.Value;


        // Validate
        if (
            string.IsNullOrEmpty(txt_AccountCode.Text) ||
            string.IsNullOrEmpty(txt_AccountName.Text) ||
            string.IsNullOrEmpty(manager) ||
            string.IsNullOrEmpty(currency) ||
            string.IsNullOrEmpty(txt_MaxMoney.Text) ||
            string.IsNullOrEmpty(txt_MinMoney.Text) ||
            string.IsNullOrEmpty(status)
            )
        {
            tool.HtmEnd("请确保所有字段都已填写！", 1,"");
        }


        // Validate decimal 
        decimal maxMoney, minMoney;

        bool isMaxValid = decimal.TryParse(hidMoneyMax.Value, out maxMoney);
        bool isMinValid = decimal.TryParse(hidMoneyMin.Value, out minMoney);

        if (!isMaxValid || !isMinValid)
        {
            tool.HtmEnd("金額無效！", 1, "");
        }

        if (minMoney > maxMoney)
        {
            tool.HtmEnd("Min Money 的值不得大於 Max Money！", 1, "");
        }


        // insert data
        try
        {
            DB_Action db = new DB_Action();

            // ---- Lưu liên tục giá trị mới ko check
            //string sql = @"
            //                 insert into dk_ExSetup (ExSetup_Code, ExSetup_AccountName, ExSetup_Department, ExSetup_User, ExSetup_Currency, ExSetup_MaxMoney, 
            //                                            ExSetup_MinMoney, ExSetup_AccountingCode,ExSetup_Status) 
            //                            values (@ExSetup_Code, @ExSetup_AccountName, @ExSetup_Department, @ExSetup_User, @ExSetup_Currency, @ExSetup_MaxMoney, 
            //                                            @ExSetup_MinMoney, @ExSetup_AccountingCode, @ExSetup_Status)";


            //-- Chỉ insert nếu chưa tồn tại, nếu đã tồn tại thì update (đảm bảo chỉ có 1 record cho mỗi ExSetup_Code)
            string sql = @"
IF EXISTS (
    SELECT 1 
    FROM dk_ExSetup 
    WHERE ExSetup_Code = @ExSetup_Code
)
BEGIN
    UPDATE dk_ExSetup
    SET 
        ExSetup_AccountName = @ExSetup_AccountName,
        ExSetup_Department = @ExSetup_Department,
        ExSetup_User = @ExSetup_User,
        ExSetup_Currency = @ExSetup_Currency,
        ExSetup_MaxMoney = @ExSetup_MaxMoney,
        ExSetup_MinMoney = @ExSetup_MinMoney,
        ExSetup_AccountingCode = @ExSetup_AccountingCode,
        ExSetup_Status = @ExSetup_Status
    WHERE ExSetup_Code = @ExSetup_Code
END
ELSE
BEGIN
    INSERT INTO dk_ExSetup (
        ExSetup_Code,
        ExSetup_AccountName,
        ExSetup_Department,
        ExSetup_User,
        ExSetup_Currency,
        ExSetup_MaxMoney,
        ExSetup_MinMoney,
        ExSetup_AccountingCode,
        ExSetup_Status
    )
    VALUES (
        @ExSetup_Code,
        @ExSetup_AccountName,
        @ExSetup_Department,
        @ExSetup_User,
        @ExSetup_Currency,
        @ExSetup_MaxMoney,
        @ExSetup_MinMoney,
        @ExSetup_AccountingCode,
        @ExSetup_Status
    )
END
";

            db.SQL_command = sql;

            db.Paramet_cm.Clear();
            db.Paramet_cm.Add("@ExSetup_Code", txt_AccountCode.Text);
            db.Paramet_cm.Add("@ExSetup_AccountName", txt_AccountName.Text);
            db.Paramet_cm.Add("@ExSetup_Department", "");
            db.Paramet_cm.Add("@ExSetup_User", manager);
            db.Paramet_cm.Add("@ExSetup_Currency", currency);
            db.Paramet_cm.Add("@ExSetup_MaxMoney", maxMoney.ToString());
            db.Paramet_cm.Add("@ExSetup_MinMoney", minMoney.ToString());
            //db.Paramet_cm.Add("@ExSetup_MaxMoney", hidMoneyMax.Value);
            //db.Paramet_cm.Add("@ExSetup_MinMoney", hidMoneyMin.Value);
            db.Paramet_cm.Add("@ExSetup_AccountingCode", txt_AccountingCode.Text);
            db.Paramet_cm.Add("@ExSetup_Status", status);

            db.DataReaderUpdateAction_Parameter(db.SQL_command, db.Paramet_cm, 1);

            tool.HtmEnd("更新成功", 2, "");

        }
        catch (Exception ex)
        {
            //ScriptManager.RegisterStartupScript(this, GetType(), "alert", $"alert('Error: {ex.Message.Replace("'", "")}');", true);
            string safeMessage = System.Web.HttpUtility.JavaScriptStringEncode(ex.Message);

            // log lỗi nếu cần
            //tool.HtmEnd("儲存失敗，請稍後再試: " + ex.Message, 2, "");
            tool.HtmEnd(safeMessage, 2, "");
        }

    }






}
