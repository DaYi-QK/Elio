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


public partial class EM_ExType_mode : System.Web.UI.Page
{
    // === 基本參數（對齊 Auditing_Group_list 寫法） ===
    public int PageSize = 10;   // 預設每頁筆數（對齊另一頁）
    public int thisPage = 1;    // 目前頁碼
    tool tool = new tool();
    ck cks = new ck();
    string af_Account = "";

    string mode = "";
    string id = "";

    protected void Page_Load(object sender, EventArgs e)
    {
        GetAccountFromCookie();

         mode = Request.QueryString["mode"];
         id = Request.QueryString["id"];

        int check = CheckDataSetup();

        if (!IsPostBack)
        {
            if(check == 0)
            {
                tool.HtmEnd("請先設定預算!", 1, "");
            }
            else
            {
                if (mode == "add")
                {
                    CallData_Money();
                    // 目前只有新增，所以不需要特別處理
                    // 如果未來有 edit 模式，可以在這裡加上對 edit 的處理邏輯
                }

                if (mode == "edit")
                {
                    CallData_Money();
                    // call data
                    CallData(id);
                    txt_Code.Enabled = false; // Khóa không cho sửa mã khi ở chế độ edit
                    txt_Code.CssClass = "pcf-input pcf-input-readonly"; // Thêm class để giữ nguyên style khi disabled
                    txt_AccountingCode.Enabled = false;
                    txt_Config.Enabled = false;
                    txt_TypeName.Enabled = false;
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


    #endregion

    #region Call Data


    // call data to show money
    private void CallData(string id)
    {
        // nếu có edit mode thì sẽ xử lý ở đây
        try
        {
            DB_Action db = new DB_Action();
            string sql = @"select ExType_ID, ExType_Name, ExType_Money, ExType_AccountingCode, ExType_Config, ExType_Status, ExType_AccountingName
                            from dk_ExType
                            where ExType_ID = @ExType_ID";
            db.SQL_command = sql;
            db.Paramet_cm.Clear();
            db.Paramet_cm.Add("@ExType_ID", id);

            SqlDataReader rd = db.DataReaderDB_parameters(db.SQL_command, db.Paramet_cm);

            string stt= ""; 
            string money = "";

            if (rd.Read())
            {
                txt_Code.Text = rd["ExType_ID"].ToString();
                txt_TypeName.Text = rd["ExType_Name"].ToString();
                money = rd["ExType_Money"].ToString();
                if (rd["ExType_Money"] != DBNull.Value)
                {
                    decimal moneyValue = Convert.ToDecimal(rd["ExType_Money"]);
                    txt_Money.Text = moneyValue.ToString("#,##0");
                }
                else
                {
                    txt_Money.Text = "";
                }

                txt_AccountingCode.Text = rd["ExType_AccountingCode"].ToString();
                txt_AccountingName.Text = rd["ExType_AccountingName"].ToString();

                txt_Config.Text = rd["ExType_Config"].ToString();
                stt = rd["ExType_Status"].ToString();
                if (stt == "1")
                {
                    dd_Status.Value = "1";

                }
                else if (stt == "0")
                {
                    dd_Status.Value = "0";
                }

            }

            rd.Close();


        }
        catch (Exception ex) 
        {
            tool.HtmEnd("讀取清單失敗：" + ex.Message, 1, "");
            return;
        }
    }



    private void CallData_Money()
    {
        // nếu có edit mode thì sẽ xử lý ở đây
        try
        {
            DB_Action db = new DB_Action();
            string sql = @"select ExSetup_MaxMoney from dk_ExSetup";
            db.SQL_command = sql;
            db.Paramet_cm.Clear();
            SqlDataReader rd = db.DataReaderDB_parameters(db.SQL_command, db.Paramet_cm);
            if (rd.Read())
            {
                if (rd["ExSetup_MaxMoney"] != DBNull.Value)
                {
                    decimal moneyValue = Convert.ToDecimal(rd["ExSetup_MaxMoney"]);
                    hidMaxmoney.Value = moneyValue.ToString("#,##0");

                    //hidMaxmoney.Value = rd["ExSetup_MaxMoney"].ToString();
                }
                else
                {
                    hidMaxmoney.Value = "0";
                }
            }
            rd.Close();
        }
        catch (Exception ex)
        {
            tool.HtmEnd("讀取金額失敗：" + ex.Message, 1, "");
            return;
        }
    }


    #endregion


    #region Save Data

        // Sự kiện cho nút lưu
    protected void btnSave_Click(object sender, EventArgs e)
    {
        // validate
        if(
            string.IsNullOrEmpty(txt_Code.Text) ||
            string.IsNullOrEmpty(txt_TypeName.Text) ||
            //string.IsNullOrEmpty(txt_Money.Text) ||
            string.IsNullOrEmpty(txt_AccountingCode.Text) 
            )
        {
            tool.HtmEnd("請填寫完整資料",2,"");
            return;
        }


        // Validate decimal cho hidMoneyValue (cho phép rỗng, vì SQL dùng NULLIF để lưu NULL khi rỗng)
        string moneyValue = hidMoneyValue.Value;
        if (!string.IsNullOrEmpty(moneyValue))
        {
            decimal moneyParsed;
            if (!decimal.TryParse(moneyValue, out moneyParsed))
            {
                tool.HtmEnd("Money 的值不合法！", 2, "");
                return;
            }

            if (moneyParsed < 0)
            {
                tool.HtmEnd("Money 的值不得為負數！", 2, "");
                return;
            }
        }


        // insert
        if (mode=="add")
        {
            string money = hidMoneyValue.Value; // Lấy giá trị từ hidden field, nếu null thì mặc định là "0"
            try
            {
                DB_Action db = new DB_Action();
                string sql = @"insert into dk_ExType (ExType_ID, ExType_Name, ExType_Money, ExType_AccountingCode, ExType_Config, ExType_Status, ExType_CreateAt, ExType_CreateBy, ExType_AccountingName)
                            values (@ExType_ID, @ExType_Name, NULLIF(@ExType_Money, ''), @ExType_AccountingCode, @ExType_Config, @ExType_Status, getdate(), @ExType_CreateBy, @ExType_AccountingName)";

                db.SQL_command = sql;
                db.Paramet_cm.Clear();
                db.Paramet_cm.Add("@ExType_ID", txt_Code.Text);
                db.Paramet_cm.Add("@ExType_Name", txt_TypeName.Text);
                //db.Paramet_cm.Add("@ExType_Money", hidMoneyValue.Value);
                db.Paramet_cm.Add("@ExType_Money", moneyValue.ToString());

                db.Paramet_cm.Add("@ExType_AccountingCode", txt_AccountingCode.Text);
                db.Paramet_cm.Add("@ExType_Config", txt_Config.Text);
                db.Paramet_cm.Add("@ExType_Status", dd_Status.Value);

                db.Paramet_cm.Add("@ExType_CreateBy", af_Account);
                db.Paramet_cm.Add("@ExType_AccountingName", hid_AccountingName.Value);



                db.DataReaderUpdateAction_Parameter(sql, db.Paramet_cm, 1); // 1 là action insert, 2 là update, 3 là delete

                tool.HtmEnd("已成功新增應用類型!", 2, "EM_ExType.aspx");

            }
            catch (Exception ex)
            {
                // log lỗi nếu cần
                //tool.HtmEnd("儲存失敗，請稍後再試: " + ex.Message, 2, "");
                string safeMessage = System.Web.HttpUtility.JavaScriptStringEncode(ex.Message);

                // log lỗi nếu cần
                //tool.HtmEnd("儲存失敗，請稍後再試: " + ex.Message, 2, "");
                tool.HtmEnd(safeMessage, 2, "");
            }
        }
        // edit
        else if (mode == "edit")
        {
            // nếu có edit mode thì sẽ xử lý ở đây
            try
            {
                DB_Action db = new DB_Action();
                string sql = @"update dk_ExType 
                            set --ExType_ID = @ExType_ID, 
                                --ExType_Name     = @ExType_Name, 
                                ExType_Money    = NULLIF(@ExType_Money, ''), 
                                --ExType_AccountingCode = @ExType_AccountingCode, 
                                --ExType_Config   = @ExType_Config, 
                                ExType_Status   = @ExType_Status, 
                                ExType_UpdateAt = getdate(), 
                                ExType_UpdateBy = @ExType_UpdateBy

                            where ExType_ID = @ExType_ID";

                db.SQL_command = sql;
                db.Paramet_cm.Clear();
                db.Paramet_cm.Add("@ExType_ID", txt_Code.Text);
                //db.Paramet_cm.Add("@ExType_Name", txt_TypeName.Text);
                //db.Paramet_cm.Add("@ExType_Money", hidMoneyValue.Value);
                db.Paramet_cm.Add("@ExType_Money", moneyValue.ToString());

                // db.Paramet_cm.Add("@ExType_AccountingCode", txt_AccountingCode.Text);
                //db.Paramet_cm.Add("@ExType_Config", txt_Config.Text);
                db.Paramet_cm.Add("@ExType_Status", dd_Status.Value);
                db.Paramet_cm.Add("@ExType_UpdateBy", af_Account);


                db.DataReaderUpdateAction_Parameter(sql, db.Paramet_cm, 3); // 1 là action insert, 2 là update, 3 là delete

                tool.HtmEnd("更新成功!", 2, "EM_ExType.aspx");
            }
            catch (Exception ex)
            {
                // log lỗi nếu cần
                //tool.HtmEnd("儲存失敗，請稍後再試: " + ex.Message, 2, "");
                string safeMessage = System.Web.HttpUtility.JavaScriptStringEncode(ex.Message);

                // log lỗi nếu cần
                //tool.HtmEnd("儲存失敗，請稍後再試: " + ex.Message, 2, "");
                tool.HtmEnd(safeMessage, 2, "");
            }
        }


    }




    #endregion


    #region API



    [System.Web.Services.WebMethod]
    public static List<object> SearchExType(string keyword)
    {
        List<object> list = new List<object>();

        if (string.IsNullOrWhiteSpace(keyword))
            return list;

        DB_Action db = new DB_Action();

        db.SQL_command = @"
        SELECT 
            ACT001,
            ACT002
        FROM ACTACT
        WHERE ACT001 LIKE @kw
        ORDER BY ACT001
    ";

        db.Paramet_cm.Clear();
        db.Paramet_cm.Add("@kw", "%" + keyword.Trim() + "%");

        SqlDataReader rd = db.DataReaderDB_parameters(db.SQL_command, db.Paramet_cm);

        while (rd.Read())
        {
            list.Add(new
            {
                id = rd["ACT001"].ToString(),
                name = rd["ACT002"].ToString()
            });
        }

        rd.Close();

        return list;
    }






    #endregion






}
