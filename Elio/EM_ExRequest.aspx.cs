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
using System.Globalization;
using System.IO;
using System.Text;
using System.Threading;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;
using UglyToad.PdfPig.PdfFonts;


public partial class EM_ExRequest : System.Web.UI.Page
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
            int check = CheckDataSetup();
            int type = CheckExType();

            if(check == 0)
            {
                tool.HtmEnd("請先設定預算!", 2, "EM_ExList.aspx");
            }
            else
            {
                
                if(type==0)
                {
                    tool.HtmEnd("請先設定預付款類別!", 2, "EM_ExList.aspx");
                }
                else
                {
                    CallData();
                    txt_Date.Text = DateTime.Now.ToString("yyyy-MM-dd");
                    txt_Code.Text = GenerateDailyCode_ByMax();
                    txt_CreateBy.Text = af_Account;
                    BindExType();
                }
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


    // create auto code to textbox
    private string GenerateDailyCode_ByMax(DateTime? dateOverride = null)
    {
        // 1) Get date key: yyyyMMdd
        DateTime dt = dateOverride ?? DateTime.Now;
        string dateKey = dt.ToString("yyyyMMdd");

        // 2) Select MAX(ExRequest_ID) from dk_ExRequest with UPDLOCK, HOLDLOCK
        string sql = @"
        SELECT MAX(ExRequest_ID) AS MaxCode
        FROM dk_ExRequest WITH (UPDLOCK, HOLDLOCK)
        WHERE ExRequest_ID LIKE @DateKey + '%';
    ";

        // 3) DB_Action
        DB_Action d1 = new DB_Action();
        d1.SQL_command = sql;
        d1.Paramet_cm.Clear();
        d1.Paramet_cm.Add("@DateKey", dateKey);

        SqlDataReader r = null;
        string maxCode = null;

        try
        {
            r = d1.DataReaderDB_parameters(d1.SQL_command, d1.Paramet_cm);
            if (r != null && r.Read() && r[0] != DBNull.Value)
            {
                maxCode = r[0].ToString();
            }
        }
        finally
        {
            if (r != null && !r.IsClosed) r.Close();
        }

        // 4) Create nextSeq
        int nextSeq = 1;
        if (!string.IsNullOrEmpty(maxCode))
        {
            // get maxcode's last 3 digits and increment
            if (maxCode.Length >= 11)
            {
                int lastSeq;
                if (int.TryParse(maxCode.Substring(8, 3), out lastSeq))
                {
                    nextSeq = lastSeq + 1;
                }
            }
        }

        // 5) Combine key by date + nextSeq
        string newCode = dateKey + nextSeq.ToString("D3");
        return newCode;
    }


    private void ShowError(string message)
    {
        string safeMessage =
            HttpUtility.JavaScriptStringEncode(message ?? "");

        tool.HtmEnd(safeMessage, 2, "");
    }

    #endregion


    #region Check Data


    // check data setup 
    private int CheckDataSetup()
    {
        try
        {
            DB_Action db = new DB_Action();
            string sql = @"SELECT TOP 1 1 FROM dk_ExSetup";
            db.SQL_command = sql;
            db.Paramet_cm.Clear();
            SqlDataReader rd = db.DataReaderDB_parameters(db.SQL_command, db.Paramet_cm);
            if (rd.Read())
            {
                return 1;
            }
            else
            {
                rd.Close();
                return 0;
            }
        }
        catch (Exception ex)
        {
            tool.HtmEnd("讀取金額失敗：" + ex.Message, 1, "");
            return 0;
        }
    }



    // check data expense type
    private int CheckExType()
    {
        try
        {
            DB_Action db = new DB_Action();
            string sql = @"SELECT TOP 1 1 FROM dk_ExType";
            db.SQL_command = sql;
            db.Paramet_cm.Clear();
            SqlDataReader rd = db.DataReaderDB_parameters(db.SQL_command, db.Paramet_cm);
            if (rd.Read())
            {
                return 1;
            }
            else
            {
                rd.Close();
                return 0;
            }
        }
        catch (Exception ex)
        {
            tool.HtmEnd("讀取金額失敗：" + ex.Message, 1, "");
            return 0;
        }
    }


    #endregion


    #region Call Data


    // call data to show money
    private void CallData()
    {
        try
        {
            decimal maxMoney = 0;
            decimal currentMoney = 0;

            DB_Action db = new DB_Action();
            db.SQL_command = "SELECT * FROM dk_ExSetup";
            db.Paramet_cm.Clear();
            SqlDataReader rd = db.DataReaderDB_parameters(db.SQL_command, db.Paramet_cm);
            if (rd.Read())
            {
                // parse numeric to decimal
                //decimal maxMoney = 0;
                //decimal currentMoney = 0;

                maxMoney = Convert.ToDecimal(rd["ExSetup_MaxMoney"]);
                //currentMoney = Convert.ToDecimal(rd["ExSetup_MaxMoney"]);

                //lb_money_current.InnerText = maxMoney.ToString("#,##0.00");
                lb_max_money.InnerText = maxMoney.ToString("#,##0");

                //lb_money_current.InnerText = "NT$ " + maxMoney.ToString("#,##0.00"); //nếu muốn hiện có

                txtAccountName.Text = rd["ExSetup_AccountName"].ToString();

            }
            rd.Close();


            decimal sumrequest = 0;
            // tính số tiền còn lại
            DB_Action db2 = new DB_Action();
            //db2.SQL_command = "SELECT sum(ExRequest_RequestMoney) as money FROM dk_ExRequest where ExRequest_Status = 1";
            db2.SQL_command = "SELECT ExSetup_Used as money FROM dk_ExSetup";

            db2.Paramet_cm.Clear();
            SqlDataReader rd2 = db2.DataReaderDB_parameters(db2.SQL_command, db2.Paramet_cm);
            if (rd2.Read())
            {
                // parse numeric to decimal
                //decimal sumrequest = 0;
                //decimal currentMoney = 0;

                //sumrequest = Convert.ToDecimal(rd2["money"]);
                //currentMoney = maxMoney - sumrequest;

                //lb_money_current.InnerText = currentMoney.ToString("#,##0");


                //lb_money_current.InnerText = "NT$ " + maxMoney.ToString("#,##0.00"); //nếu muốn hiện có
                if (rd2["money"] == DBNull.Value)
                {
                    sumrequest = 0;
                }
                else
                {
                    sumrequest = Convert.ToDecimal(rd2["money"]);
                }

                currentMoney = maxMoney - sumrequest;
                lb_money_current.InnerText = currentMoney.ToString("#,##0");

            }

            rd2.Close();
        }
        catch (Exception ex)
        {
            // log lỗi nếu cần
            //tool.HtmEnd("讀取資料失敗，請稍後再試: " + ex.Message, 2, "");
            //tool.HtmEnd("請先設定預算!", 2, "EM_ExList.aspx");

        }
    }



    // Fill data for ex type
    private void BindExType()
    {
        try
        {
            string sql = @"SELECT ExType_ID, ExType_Name from dk_ExType where ExType_Status = 1";

            DB_Action d1 = new DB_Action();
            d1.SQL_command = sql;
            d1.Paramet_cm.Clear();

            var dt = new DataTable();
            d1.DB_dr = d1.DataReaderDB_parameters(d1.SQL_command, d1.Paramet_cm);
            dt.Load(d1.DB_dr);
            d1.DataReader_Dispose();

            dd_ExType.DataSource = dt;
            dd_ExType.DataTextField = "ExType_Name"; // menu name
            dd_ExType.DataValueField = "ExType_ID";  // menu id
            dd_ExType.DataBind();
        }
        catch (Exception ex) 
        {
            tool.HtmEnd("請設定預付款類型!", 2, "EM_ExList.aspx");
        }

        // first item
        //dd_ExType.Items.Insert(0, new ListItem("-- 請選擇 --", ""));

        // Nếu muốn kèm đường dẫn để điều hướng sau này:
        //for (int i = 0; i < dt.Rows.Count; i++)
        //{
        //    dd_ExType.Items[i + 1].Attributes["data-path"] = dt.Rows[i]["Menu_Path"].ToString();
        //}
    }



    #endregion



    #region Save Data

    // Sự kiện cho nút lưu
    protected void btnSave_Click(object sender, EventArgs e)
    {

        // validate
        //if(
        //    string.IsNullOrEmpty(txt_Code.Text) ||
        //     string.IsNullOrEmpty(txt_Money.Text) ||
        //    string.IsNullOrEmpty(txt_UserRequest.Text) ||
        //    string.IsNullOrEmpty(txt_CreateBy.Text) ||
        //    string.IsNullOrEmpty(txt_AccountingCode.Text) ||
        //    string.IsNullOrEmpty(txt_InvoiceNumber.Text) ||
        //    string.IsNullOrEmpty(txt_DocNumber.Text) ||
        //    string.IsNullOrEmpty(dd_ExType.SelectedValue) ||
        //    string.IsNullOrEmpty(txt_Note.Value)
        //    )
        if (
        string.IsNullOrEmpty(txt_Code.Text) ||
        string.IsNullOrEmpty(txt_Money.Text) ||
        string.IsNullOrEmpty(dd_ExType.SelectedValue)
        )
            {
            tool.HtmEnd("請填寫完整資料",2,"");
            return;
        }

        // check numberinvoice phải là int
        //if (!int.TryParse(
        //        txt_InvoiceNumber.Text,
        //        NumberStyles.Integer,
        //        CultureInfo.InvariantCulture,
        //        out int exType))
        //{
        //    ShowError("發票編號的資料類型格式錯誤。");
        //    return;
        //}

        // Check file attach
        string fileName = "";
        if (pcfFileInput.HasFile)
        {
            fileName = pcfFileInput.FileName; // file name
            //string mimeType = pcfFileInput.PostedFile.ContentType; // loại file
            string folderPath = Server.MapPath("~/ExpenseManagement/Application/");

            // if not have folder yet then create it first
            if (!Directory.Exists(folderPath))
            {
                Directory.CreateDirectory(folderPath);
            }
            string fullPath = Path.Combine(folderPath, fileName);

            pcfFileInput.SaveAs(fullPath);

        }


        // insert
        try
        {
            DB_Action db = new DB_Action();
            string sql = @"insert into dk_ExRequest (ExRequest_ID, ExRequest_Date,ExRequest_RequestMoney,ExRequest_UserRequest,ExRequest_UserCreate,ExRequest_AccountingCode
                                    ,ExRequest_InvoiceNumber,ExRequest_ExType,ExRequest_DocNumber,ExRequest_Note,ExRequest_FileAttach,ExRequest_Status,ExRequest_Action, ExRequest_AccountingName)
                            values (@ExRequest_ID, @ExRequest_Date, @ExRequest_RequestMoney, @ExRequest_UserRequest, @ExRequest_UserCreate, @ExRequest_AccountingCode,
                             @ExRequest_InvoiceNumber, @ExRequest_ExType, @ExRequest_DocNumber, @ExRequest_Note, @ExRequest_FileAttach, @ExRequest_Status, @ExRequest_Action, @ExRequest_AccountingName)";
            db.SQL_command = sql;
            db.Paramet_cm.Clear();
            db.Paramet_cm.Add("@ExRequest_ID", txt_Code.Text);
            db.Paramet_cm.Add("@ExRequest_Date", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
            db.Paramet_cm.Add("@ExRequest_RequestMoney", hidMoneyValue.Value);
            db.Paramet_cm.Add("@ExRequest_UserRequest", txt_UserRequest.Text);
            db.Paramet_cm.Add("@ExRequest_UserCreate", txt_CreateBy.Text);
            db.Paramet_cm.Add("@ExRequest_AccountingCode", txt_AccountingCode.Text);
            db.Paramet_cm.Add("@ExRequest_InvoiceNumber", txt_InvoiceNumber.Text);
            db.Paramet_cm.Add("@ExRequest_ExType", dd_ExType.SelectedValue);
            db.Paramet_cm.Add("@ExRequest_DocNumber", txt_DocNumber.Text);
            db.Paramet_cm.Add("@ExRequest_Note", txt_Note.Value);
            db.Paramet_cm.Add("@ExRequest_FileAttach", fileName);
            db.Paramet_cm.Add("@ExRequest_Status", "0");
            db.Paramet_cm.Add("@ExRequest_Action", "0");
            db.Paramet_cm.Add("@ExRequest_AccountingName", hid_AccountingName.Value);

            db.DataReaderUpdateAction_Parameter(sql, db.Paramet_cm, 1); // 1 là action insert, 2 là update, 3 là delete

            tool.HtmEnd("已成功建立申請單!", 2, "EM_ExList.aspx");

        }
        catch (Exception ex)
        {
            string safeMessage = System.Web.HttpUtility.JavaScriptStringEncode(ex.Message);

            // log lỗi nếu cần
            //tool.HtmEnd("儲存失敗，請稍後再試: " + ex.Message, 2, "");
            tool.HtmEnd(safeMessage, 2, "");

        }


    }




    #endregion



    #region API

    // api lấy tài khoản kế toán theo loại chi
    [System.Web.Services.WebMethod]
    public static object GetExTypeInfo(string exTypeId)
    {
        if (string.IsNullOrWhiteSpace(exTypeId))
        {
            return new
            {
                success = false,
                message = "empty"
            };
        }

        DB_Action db = new DB_Action();

        db.SQL_command = @"
        SELECT TOP 1
            ExType_ID,
            ExType_Name,
            ExType_Money,
            ExType_AccountingCode,
            ExType_AccountingName
        FROM dk_ExType
        WHERE ExType_ID = @ExType_ID
          AND ExType_Status = '1'
    ";

        db.Paramet_cm.Clear();
        db.Paramet_cm.Add("@ExType_ID", exTypeId);

        SqlDataReader rd = null;

        try
        {
            rd = db.DataReaderDB_parameters(db.SQL_command, db.Paramet_cm);

            if (rd.Read())
            {
                string money = "";

                if (rd["ExType_Money"] != DBNull.Value)
                {
                    decimal moneyValue = Convert.ToDecimal(rd["ExType_Money"]);
                    money = moneyValue.ToString("#,##0");
                }

                return new
                {
                    success = true,
                    id = rd["ExType_ID"].ToString(),
                    name = rd["ExType_Name"].ToString(),
                    money = money,
                    accountingCode = rd["ExType_AccountingCode"].ToString(),
                    accountingName = rd["ExType_AccountingName"].ToString()

                };
            }

            return new
            {
                success = false,
                message = "not found"
            };
        }
        finally
        {
            if (rd != null && !rd.IsClosed)
            {
                rd.Close();
            }
        }
    }




    #endregion




}
