using Microsoft.SqlServer.Server;
using Newtonsoft.Json.Linq;
//using OlympusProject.App_Code;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml.Linq;


    public partial class ProcessSetting : System.Web.UI.Page
    {
        Now_date time_st = new Now_date(); //系統時間
        tool tools = new tool();
        string id = "";
        protected void Page_Load(object sender, EventArgs e)
        {
        if (Request["id"] != null)
        {
            id = tools.injection(Request["id"].ToString(), "", 0, "", 0, 1, 1);

        }
            if (!IsPostBack)
            {
                Load_ProcessCat(id);
                Load_Process(id);
                IsEdit(id, "1");
                CatId.Style.Add("display", "none");
            }
        }


        /// <summary>
        /// 載入[流程類別]
        /// </summary>
        /// <param name="id">流程類別</param>
        /// 
        public void Load_ProcessCat(string id)
        {
            try
            {
                string d1_sql = @"SELECT dk_ProcessCat.*,Forms_Name FROM dk_ProcessCat
                LEFT JOIN dk_Forms ON dk_Forms.Forms_id = Form_Id
                WHERE ProcessCat_id = @ProcessCat_id";

                DB_Action d1 = new DB_Action();
                d1.SQL_command = d1_sql;
                d1.Paramet_cm.Clear();
                d1.Paramet_cm.Add("@ProcessCat_id", id);
                d1.DB_dr = d1.DataReaderDB_parameters(d1.SQL_command, d1.Paramet_cm);
                while (d1.DB_dr.Read())
                {
                    string formName = d1.DB_dr["Forms_Name"].ToString();
                    string catName = d1.DB_dr["ProcessCat_Purchase"].ToString();
                    string range = d1.DB_dr["ProcessCat_Range1"].ToString() + " - " + d1.DB_dr["ProcessCat_Range2"].ToString();
                    string catId = d1.DB_dr["ProcessCat_id"].ToString();
                    string addSign = d1.DB_dr["ProcessCat_addSign"].ToString();

                    FormName.Text = formName;
                    string rangeString = "";
                    if (range == "0 - 0")
                        rangeString = "";
                    else
                        rangeString = " 金額 " + range;
                    if (d1.DB_dr["ProcessCat_Purchase"].ToString().Length > 0)
                        CatName.Text = "採購類別 " + catName + rangeString;
                    else
                        CatName.Text = rangeString;
                    CatId.Text = catId;

                    if (addSign == "1")
                        AddSign.Checked = true;
                    else
                        AddSign.Checked = false;
                }
            }
            catch (Exception e)
            {
                throw e;
            }
        }


        /// <summary>
        /// 載入[流程]
        /// </summary>
        /// <param name="id">流程類別</param>
        /// 
        public void Load_Process(string id)
        {
            try
            {
                
                string d1_st = "";  //簽核區塊
                string d2_st = "";  //通知區塊

                string d1_sql = @"SELECT Process_Level FROM dk_Process
                WHERE ProcessCat_Id = @ProcessCat_id
                GROUP BY Process_Level";

                int d1_count = 0;
                DB_Action d1 = new DB_Action();
                d1.SQL_command = d1_sql;
                d1.Paramet_cm.Clear();
                d1.Paramet_cm.Add("@ProcessCat_id", id);
                d1.DB_dr = d1.DataReaderDB_parameters(d1.SQL_command, d1.Paramet_cm);
                while (d1.DB_dr.Read())
                {
                    string level = d1.DB_dr["Process_Level"].ToString();
                    //簽核區塊
                    if (level != "00")
                    {
                        d1_count++;


                        string d2_sql = @"SELECT Process_Num,Process_Role,Process_Person,Process_Check,
                        CASE WHEN Process_Role = '04' THEN PSN003 ELSE USD002 END USD002
                        FROM dk_Process
                        LEFT JOIN BASUSD ON BASUSD.USD001 = dk_Process.Process_Person
                        LEFT JOIN BASPSN ON BASPSN.PSN001 = dk_Process.Process_Person
                        WHERE ProcessCat_Id = @ProcessCat_id AND Process_Level = @Process_Level";

                        d1_st += "<div class=\"sign-region\">";
                        d1_st += "  <div class=\"sign-first\" oncontextmenu=\"customContextMenu(event)\">串簽</div>";
                        d1_st += "  <div class=\"sign-people caretA caret-down\">";
                        d1_st += "      <div class=\"d-flex align-items-center\">";
                        d1_st += "      <p class=\"mb-0 fw-bold num-1\">第" + d1_count + "關<span class=\"text-secondary pe-3\">(關號" + level + ")</span></p>";
                        d1_st += "      <div class=\"sign-second\" oncontextmenu=\"customContextMenu(event)\">會簽</div>";
                        d1_st += "  </div>";
                        d1_st += "      <div class=\"sign-nested nestedActive\">";
                        d1_st += "          <div class=\"d-flex align-items-start\">";
                        d1_st += "              <img src=\"images/user-circle.png\" alt=\"user\" width=\"40\" class=\"d-block pe-2\" />";
                        d1_st += "              <div class=\"caretB_group\">";

                        DB_Action d2 = new DB_Action();
                        d2.SQL_command = d2_sql;
                        d2.Paramet_cm.Clear();
                        d2.Paramet_cm.Add("@ProcessCat_id", id);
                        d2.Paramet_cm.Add("@Process_Level", level);
                        d2.DB_dr = d2.DataReaderDB_parameters(d2.SQL_command, d2.Paramet_cm);
                        while (d2.DB_dr.Read())
                        {
                            string num = d2.DB_dr["Process_Num"].ToString();
                            string role = d2.DB_dr["Process_Role"].ToString();
                            string person = d2.DB_dr["Process_Person"].ToString();
                            string name = d2.DB_dr["USD002"].ToString();
                            string check = d2.DB_dr["Process_Check"].ToString();

                            string roleName = "";
                            switch (role)
                            {
                                case "01":
                                    roleName = "董事會"; break;
                                case "02":
                                    roleName = "直屬主管"; name = "直屬主管"; break;
                                case "03":
                                    roleName = "部門主管"; break;
                                case "04":
                                    roleName = "部門職務"; break;
                                case "05":
                                    roleName = "部門成員"; break;
                                case "06":
                                    roleName = "員工"; break;
                                default:
                                    break;
                            }

                            d1_st += "<p class=\"mb-0 fw-bold caretB\" oncontextmenu=\"customContextMenu(event)\">";
                            d1_st += "(支號<span class=\"num-2\">" + num + "</span>) <span class=\"insertRole\">" + role + "</span> <span class=\"insertRoleName\">" + roleName + "</span>：<span class=\"insertEmp\">" + person + "</span> <span class=\"insertEmpName\">" + name + "</span> <span class=\"insertCheck\">" + check + "</span> </p>";
                        }
                        d2.DataReader_Dispose();

                        d1_st += "</div>";
                        d1_st += "</div>";
                        d1_st += "</div>";
                        d1_st += "</div>";
                        d1_st += "</div>";
                    }
                    else 
                    {
                        //通知區塊
                        string d2_sql = @"SELECT Process_Num,Process_Role,Process_Person,Process_Check,
                        CASE WHEN Process_Role = '04' THEN PSN003 ELSE USD002 END USD002
                        FROM dk_Process
                        LEFT JOIN BASUSD ON BASUSD.USD001 = dk_Process.Process_Person
                        LEFT JOIN BASPSN ON BASPSN.PSN001 = dk_Process.Process_Person
                        WHERE ProcessCat_Id = @ProcessCat_id AND Process_Level = @Process_Level";


                        DB_Action d2 = new DB_Action();
                        d2.SQL_command = d2_sql;
                        d2.Paramet_cm.Clear();
                        d2.Paramet_cm.Add("@ProcessCat_id", id);
                        d2.Paramet_cm.Add("@Process_Level", level);
                        d2.DB_dr = d2.DataReaderDB_parameters(d2.SQL_command, d2.Paramet_cm);
                        while (d2.DB_dr.Read())
                        {
                            string num = d2.DB_dr["Process_Num"].ToString();
                            string role = d2.DB_dr["Process_Role"].ToString();
                            string person = d2.DB_dr["Process_Person"].ToString();
                            string name = d2.DB_dr["USD002"].ToString();
                            string check = d2.DB_dr["Process_Check"].ToString();

                            string roleName = "";
                            switch (role)
                            {
                                case "01":
                                    roleName = "董事會"; break;
                                case "02":
                                    roleName = "直屬主管"; name = "直屬主管"; break;
                                case "03":
                                    roleName = "部門主管"; break;
                                case "04":
                                    roleName = "部門職務"; break;
                                case "05":
                                    roleName = "部門成員"; break;
                                case "06":
                                    roleName = "員工"; break;
                                case "07":
                                    roleName = "申請人"; name = "申請人"; break;
                                default:
                                    break;
                            }

                            d2_st += "<p class=\"mb-0 fw-bold caretB\" oncontextmenu=\"customContextMenu(event)\">";
                            d2_st += "(支號<span class=\"num-2\">" + num + "</span>)<span class=\"insertRole\">" + role + "</span> <span class=\"insertRoleName\">" + roleName + "</span>：<span class=\"insertEmp\">" + person + "</span> <span class=\"insertEmpName\">" + name + "</span> </p>";

                        }
                        d2.DataReader_Dispose();

                    }
                    
                }
                d1.DataReader_Dispose();

                Lit_Process.Text = d1_st;
                //if (d2_st=="")
                //{
                //    d2_st += "<p class=\"mb-0 fw-bold caretB\" oncontextmenu=\"customContextMenu(event)\">";
                //    d2_st += "(支號<span class=\"num-2\">01</span>)<span class=\"insertRole\">07</span> <span class=\"insertRoleName\">申請人</span>：<span class=\"insertEmp\">07</span> <span class=\"insertEmpName\">申請人</span> </p>";
                //}
                Lit_Notify.Text = d2_st;
            }
            catch (Exception e)
            {
                throw e;
            }
        }


        /// <summary>
        /// [流程設定]修改狀態
        /// </summary>
        /// <param name="id">流程類別</param>
        /// <param name="status">狀態</param>
        [WebMethod]
        public static void IsEdit(string id, string status)
        {
            try
            {
                string d1_sql = "UPDATE dk_Process SET Is_Edit = @Is_Edit WHERE ProcessCat_Id = @ProcessCat_id";
                DB_Action d1 = new DB_Action();
                d1.SQL_command = d1_sql;
                d1.Paramet_cm.Clear();
                d1.Paramet_cm.Add("@ProcessCat_id", id);
                d1.Paramet_cm.Add("@Is_Edit", status);
                d1.DB_dr = d1.DataReaderDB_parameters(d1.SQL_command, d1.Paramet_cm);
            }
            catch (Exception e)
            {
                throw e;
            }
        }


        /// <summary>
        /// [流程設定]存檔
        /// </summary>
        [WebMethod]
        public static string Save(Dictionary<string, object> postData)
        {
            Now_date time_st = new Now_date(); //系統時間
            Set_Cookies setCookies = new Set_Cookies();
            string returnStr = "";

            try
            {
                string processCat = postData.ElementAt(0).Value.ToString();
                var jsonData = new JavaScriptSerializer().Serialize(postData.ElementAt(1).Value);
                string addSign = postData.ElementAt(2).Value.ToString();

                string update_sql = "";
                DB_Action update = new DB_Action();
                update.Paramet_cm.Clear();
                update.Paramet_cm.Add("@id", processCat);
                update.Paramet_cm.Add("@ProcessCat_AddSign", addSign);
                update.Paramet_cm.Add("@ProcessCat_Update_User", setCookies.GetFromCookie("LoginUser", "Account"));
                update.Paramet_cm.Add("@ProcessCat_UpdateDate", time_st.Now_st());
                update_sql = @"
                UPDATE dk_ProcessCat SET 
                     ProcessCat_AddSign = @ProcessCat_AddSign
                    ,ProcessCat_Update_User = @ProcessCat_Update_User
                    ,ProcessCat_UpdateDate = @ProcessCat_UpdateDate
                WHERE ProcessCat_id = @id";

                update.SQL_command = update_sql;
                update.DB_dr = update.DataReaderDB_parameters(update.SQL_command, update.Paramet_cm);

                //將JSON轉為JArray
                JArray arrayData = JArray.Parse(jsonData);

                for (int i = 0; i < arrayData.Count; i++)
                {
                    string level = arrayData[i]["level"].ToString();
                    string num = arrayData[i]["num"].ToString();
                    string type = arrayData[i]["type"].ToString();
                    string role = arrayData[i]["role"].ToString();
                    string person = arrayData[i]["person"].ToString();
                    string check = arrayData[i]["check"].ToString();

                    string insert_sql = "";
                    DB_Action insert = new DB_Action();
                    insert.Paramet_cm.Clear();
                    insert.Paramet_cm.Add("@ProcessCat_Id", processCat);
                    insert.Paramet_cm.Add("@Process_Level", level);
                    insert.Paramet_cm.Add("@Process_Num", num);
                    insert.Paramet_cm.Add("@Process_Type", type);
                    insert.Paramet_cm.Add("@Process_Role", role);
                    insert.Paramet_cm.Add("@Process_Person", person);
                    insert.Paramet_cm.Add("@Process_Check", check);
                    insert.Paramet_cm.Add("@Is_Edit", "0");
                    insert.Paramet_cm.Add("@Process_CreateDate", time_st.Now_st());
                    insert.Paramet_cm.Add("@Process_Update_User", setCookies.GetFromCookie("LoginUser", "Account"));
                    insert.Paramet_cm.Add("@Process_UpdateDate", time_st.Now_st());

                    //先判斷是否存在，若存在則先刪除再新增
                    if (CheckRepeat(processCat))
                    {
                        string del_sql = @"DELETE dk_Process WHERE ProcessCat_Id = @ProcessCat_Id AND Is_Edit = 1";
                        DB_Action del = new DB_Action();
                        del.Paramet_cm.Clear();
                        del.Paramet_cm.Add("@ProcessCat_Id", processCat);
                        del.SQL_command = del_sql;
                        del.DB_dr = del.DataReaderDB_parameters(del.SQL_command, del.Paramet_cm);
                    }

                    insert_sql = @"
                    INSERT INTO dk_Process
                        (ProcessCat_Id
                        ,Process_Level
                        ,Process_Num
                        ,Process_Type
                        ,Process_Role
                        ,Process_Person
                        ,Process_Check
                        ,Is_Edit
                        ,Process_CreateDate
                        ,Process_Update_User
                        ,Process_UpdateDate)
                     VALUES
                        (@ProcessCat_Id
                        ,@Process_Level
                        ,@Process_Num
                        ,@Process_Type
                        ,@Process_Role
                        ,@Process_Person
                        ,@Process_Check
                        ,@Is_Edit
                        ,@Process_CreateDate
                        ,@Process_Update_User
                        ,@Process_UpdateDate)";

                    insert.SQL_command = insert_sql;
                    insert.DB_dr = insert.DataReaderDB_parameters(insert.SQL_command, insert.Paramet_cm);

                    returnStr = "更新成功";

                }
            }
            catch (Exception e)
            {
                return e.Message.ToString();
            }
            return returnStr;
        }


        /// <summary>
        /// [流程設定]檢查是否存在
        /// </summary>
        public static bool CheckRepeat(string id)
        {
            bool isExist = false;
            string d1_sql = "";
            d1_sql = "SELECT COUNT(*)count FROM dk_Process WHERE ProcessCat_Id = @ProcessCat_Id";

            DB_Action d1 = new DB_Action();
            d1.SQL_command = d1_sql;
            d1.Paramet_cm.Clear();
            d1.Paramet_cm.Add("@ProcessCat_Id", id);
            d1.DB_dr = d1.DataReaderDB_parameters(d1.SQL_command, d1.Paramet_cm);
            while (d1.DB_dr.Read())
            {
                string count = d1.DB_dr["count"].ToString();
                if (count == "0") isExist = false;
                else isExist = true;
            }
            d1.DataReader_Dispose();

            return isExist;
        }


        /// <summary>
        /// 載入[流程角色]
        /// </summary>
        [WebMethod]
        public static string LoadEmp(Dictionary<string, string> postData)
        {
            string roleType = postData.Values.First().ToString();
            string d1_st = "";
            string d1_sql = "";
            Set_Cookies setCookies = new Set_Cookies();
            string Account = setCookies.GetFromCookie("LoginUser", "Account");
            DB_Action d1 = new DB_Action();

            switch (roleType)
            {
                case "role01"://董事會
                    break;

                case "role02"://直屬主管

                    d1_st += "<li><div id=\"02\">直屬主管</div></li>";
                    break;

                case "role03"://部門主管
                    break;

                case "role04"://部門職務

                    d1_sql = @"SELECT PSN001,PSN003 FROM BASPSN";

                    d1.SQL_command = d1_sql;
                    d1.Paramet_cm.Clear();
                    d1.DB_dr = d1.DataReaderDB_parameters(d1.SQL_command, d1.Paramet_cm);
                    while (d1.DB_dr.Read())
                    {
                        string PSN001 = d1.DB_dr["PSN001"].ToString();
                        string PSN003 = d1.DB_dr["PSN003"].ToString();

                        d1_st += "<li><div id=\"" + PSN001 + "\">" + PSN003 + "</div></li>";
                    }
                    d1.DataReader_Dispose();
                    break;

                case "role05"://部門成員

                    d1_sql = @"SELECT USD001,USD002 FROM BASUSD
                    WHERE USD004 = (SELECT USD004 FROM BASUSD WHERE USD001 = @USD001)";

                    d1.SQL_command = d1_sql;
                    d1.Paramet_cm.Clear();
                    d1.Paramet_cm.Add("@USD001", Account);
                    d1.DB_dr = d1.DataReaderDB_parameters(d1.SQL_command, d1.Paramet_cm);
                    while (d1.DB_dr.Read())
                    {
                        string USD001 = d1.DB_dr["USD001"].ToString();
                        string USD002 = d1.DB_dr["USD002"].ToString();

                        d1_st += "<li><div id=\"" + USD001 + "\">" + USD002 + "</div></li>";
                    }
                    d1.DataReader_Dispose();
                    break;

                case "role06"://員工

                    d1_sql = "SELECT USD001,USD002 FROM BASUSD";

                    d1.SQL_command = d1_sql;
                    d1.Paramet_cm.Clear();
                    d1.DB_dr = d1.DataReaderDB_parameters(d1.SQL_command, d1.Paramet_cm);
                    while (d1.DB_dr.Read())
                    {
                        string USD001 = d1.DB_dr["USD001"].ToString();
                        string USD002 = d1.DB_dr["USD002"].ToString();

                        d1_st += "<li><div id=\"" + USD001 + "\">" + USD002 + "</div></li>";
                    }
                    d1.DataReader_Dispose();
                    break;

                case "role07"://申請人

                    d1_st += "<li><div id=\"07\">申請人</div></li>";
                    break;

                default:
                    break;
            }

            return d1_st;
        }
    }
