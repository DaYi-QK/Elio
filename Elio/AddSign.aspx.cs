using Microsoft.SqlServer.Server;
using Newtonsoft.Json.Linq;
//using OlympusProject.App_Code;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;


    public partial class AddSign : System.Web.UI.Page
    {
        Now_date time_st = new Now_date(); //系統時間
        tool tools = new tool();
        string formId = "";
        string formNo = "";
        protected void Page_Load(object sender, EventArgs e)
        {
        if (Request["formId"] != null)
        {
            formId = tools.injection(Request["formId"].ToString(), "", 0, "", 0, 1, 1);

        }
            if (Request["formNo"] != null)
            {
                formNo = tools.injection(Request["formNo"].ToString(), "", 0, "", 0, 1, 1);
            }

            if (!IsPostBack)
            {
                Load_ProcessCat(formId, formNo);
                Load_Process(formId, formNo);
                //IsEdit(id, "1");
                TableName.Style.Add("display", "none");
                CatId.Style.Add("display", "none");
            }
        }


        /// <summary>
        /// 載入[流程類別]
        /// </summary>
        /// <param name="id">流程類別</param>
        /// 
        public void Load_ProcessCat(string formId, string formNo)
        {
            try
            {
                string d1_sql = @"SELECT dk_ProcessCat.*,Forms_Name,Forms_Table FROM dk_Record
                LEFT JOIN dk_ProcessCat ON dk_ProcessCat.ProcessCat_id = dk_Record.Form_Id
                LEFT JOIN dk_Forms ON dk_Forms.Forms_id = dk_Record.Form_Id
                WHERE dk_Record.Form_Id = @Form_Id AND dk_Record.Form_No = @Form_No";

                DB_Action d1 = new DB_Action();
                d1.SQL_command = d1_sql;
                d1.Paramet_cm.Clear();
                d1.Paramet_cm.Add("@Form_Id", formId);
                d1.Paramet_cm.Add("@Form_No", formNo);
                d1.DB_dr = d1.DataReaderDB_parameters(d1.SQL_command, d1.Paramet_cm);
                while (d1.DB_dr.Read())
                {
                    string formName = d1.DB_dr["Forms_Name"].ToString();
                    string tableName = d1.DB_dr["Forms_Table"].ToString();
                    string catName = d1.DB_dr["ProcessCat_Purchase"].ToString();
                    string range = d1.DB_dr["ProcessCat_Range1"].ToString() + " - " + d1.DB_dr["ProcessCat_Range2"].ToString();
                    string catId = d1.DB_dr["ProcessCat_id"].ToString();
                    string addSign = d1.DB_dr["ProcessCat_addSign"].ToString();

                    FormName.Text = formName + " " + formNo;
                    TableName.Text = tableName;
                    if (d1.DB_dr["ProcessCat_Purchase"].ToString().Length > 0)
                        CatName.Text = "採購類別 " + catName + " 金額 " + range;
                    else
                        CatName.Text = "金額 " + range;
                    CatId.Text = catId;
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
        public void Load_Process(string formId, string formNo)
        {
            try
            {
                string d1_st = "";
                string d1_sql = @"SELECT Record_Level,Record_AddSign FROM dk_Record
                WHERE Form_Id = @Form_Id AND dk_Record.Form_No = @Form_No
                GROUP BY Record_Level,Record_AddSign";

                int d1_count = 0;
                DB_Action d1 = new DB_Action();
                d1.SQL_command = d1_sql;
                d1.Paramet_cm.Clear();
                d1.Paramet_cm.Add("@Form_Id", formId);
                d1.Paramet_cm.Add("@Form_No", formNo);
                d1.DB_dr = d1.DataReaderDB_parameters(d1.SQL_command, d1.Paramet_cm);
                while (d1.DB_dr.Read())
                {
                    d1_count++;
                    string level = d1.DB_dr["Record_Level"].ToString();
                    string addSign = d1.DB_dr["Record_AddSign"].ToString();

                    string d2_sql = @"SELECT Record_Num,Record_Role,Record_Person,Record_Check,Record_AddSign,
                    CASE WHEN Record_Role = '04' THEN PSN003 ELSE USD002 END USD002
                    FROM dk_Record
                    LEFT JOIN BASUSD ON BASUSD.USD001 = dk_Record.Record_Person
                    LEFT JOIN BASPSN ON BASPSN.PSN001 = dk_Record.Record_Person
                    WHERE Form_Id = @Form_Id AND dk_Record.Form_No = @Form_No AND Record_Level = @Record_Level";

                    d1_st += "<div class=\"sign-region\" data-addsign=\"" + addSign + "\">";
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
                    d2.Paramet_cm.Add("@Form_Id", formId);
                    d2.Paramet_cm.Add("@Form_No", formNo);
                    d2.Paramet_cm.Add("@Record_Level", level);
                    d2.DB_dr = d2.DataReaderDB_parameters(d2.SQL_command, d2.Paramet_cm);
                    while (d2.DB_dr.Read())
                    {
                        string num = d2.DB_dr["Record_Num"].ToString();
                        string role = d2.DB_dr["Record_Role"].ToString();
                        string person = d2.DB_dr["Record_Person"].ToString();
                        string name = d2.DB_dr["USD002"].ToString();
                        string check = d2.DB_dr["Record_Check"].ToString();

                        string addSign_st = "";
                        if (d2.DB_dr["Record_AddSign"].ToString() == "0")
                        {
                            addSign_st = "";
                        }
                        else
                        {
                            addSign_st = "(加簽)";
                        }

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
                        d1_st += "  (支號<span class=\"num-2\">" + num + "</span>) <span class=\"insertRole\">" + role + "</span>";
                        d1_st += "  <span class=\"insertRoleName\">" + roleName + "</span>：<span class=\"insertEmp\">" + person + "</span>";
                        d1_st += "  <span class=\"insertEmpName\">" + name + "</span> <span class=\"insertCheck\">" + check + "</span>";
                        d1_st += "  <span class=\"addSign\">" + addSign_st + "</span>";
                        d1_st += "</p>";
                    }
                    d2.DataReader_Dispose();

                    d1_st += "</div>";
                    d1_st += "</div>";
                    d1_st += "</div>";
                    d1_st += "</div>";
                    d1_st += "</div>";
                }
                d1.DataReader_Dispose();

                Lit_Process.Text = d1_st;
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
                string formId = postData.ElementAt(0).Value.ToString();
                string formNo = postData.ElementAt(1).Value.ToString();
                string processCat = postData.ElementAt(2).Value.ToString();
                var jsonData = new JavaScriptSerializer().Serialize(postData.ElementAt(3).Value);

                //先判斷是否存在，若存在則先刪除再新增
                if (CheckRepeat(formId, formNo))
                {
                    string del_sql = @"DELETE dk_Record WHERE Form_Id = @Form_Id AND Form_No = @Form_No ";
                    DB_Action del = new DB_Action();
                    del.Paramet_cm.Clear();
                    del.Paramet_cm.Add("@Form_Id", formId);
                    del.Paramet_cm.Add("@Form_No", formNo);
                    del.SQL_command = del_sql;
                    del.DB_dr = del.DataReaderDB_parameters(del.SQL_command, del.Paramet_cm);
                }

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
                    string addSign = arrayData[i]["addSign"].ToString();

                    string insert_sql = "";
                    DB_Action insert = new DB_Action();
                    insert.Paramet_cm.Clear();
                    insert.Paramet_cm.Add("@Record_Apply", setCookies.GetFromCookie("LoginUser", "Account"));
                    insert.Paramet_cm.Add("@Form_Id", formId);
                    insert.Paramet_cm.Add("@Form_No", formNo);
                    insert.Paramet_cm.Add("@ProcessCat_Id", processCat);
                    insert.Paramet_cm.Add("@Record_Level", level);
                    insert.Paramet_cm.Add("@Record_Num", num);
                    insert.Paramet_cm.Add("@Record_Type", type);
                    insert.Paramet_cm.Add("@Record_Role", role);
                    insert.Paramet_cm.Add("@Record_Person", person);
                    insert.Paramet_cm.Add("@Record_Check", check);
                    if (type == "1" && level == "0100")//串簽第一關
                        insert.Paramet_cm.Add("@Record_CanCheck", "1");
                    else if (type == "2" && level == "0100")//會簽第一關
                        insert.Paramet_cm.Add("@Record_CanCheck", "1");
                    else
                        insert.Paramet_cm.Add("@Record_CanCheck", "0");
                    insert.Paramet_cm.Add("@Record_Result", "0");
                    insert.Paramet_cm.Add("@Record_AddSign", addSign);
                    insert.Paramet_cm.Add("@Record_CreateDate", time_st.Now_st());
                    insert.Paramet_cm.Add("@Record_Update_User", setCookies.GetFromCookie("LoginUser", "Account"));
                    insert.Paramet_cm.Add("@Record_UpdateDate", time_st.Now_st());

                    insert_sql = @"
                    INSERT INTO dk_Record
                       (Record_Apply
                       ,Form_Id
                       ,Form_No
                       ,ProcessCat_Id
                       ,Record_Level
                       ,Record_Num
                       ,Record_Type
                       ,Record_Role
                       ,Record_Person
                       ,Record_Check
                       ,Record_CanCheck
                       ,Record_Result
                       ,Record_AddSign
                       ,Record_CreateDate
                       ,Record_Update_User
                       ,Record_UpdateDate)
                     VALUES
                       (@Record_Apply
                       ,@Form_Id
                       ,@Form_No
                       ,@ProcessCat_Id
                       ,@Record_Level
                       ,@Record_Num
                       ,@Record_Type
                       ,@Record_Role
                       ,@Record_Person
                       ,@Record_Check
                       ,@Record_CanCheck
                       ,@Record_Result
                       ,@Record_AddSign
                       ,@Record_CreateDate
                       ,@Record_Update_User
                       ,@Record_UpdateDate)";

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
        public static bool CheckRepeat(string formId, string formNo)
        {
            bool isExist = false;
            string d1_sql = "";
            d1_sql = "SELECT COUNT(*)count FROM dk_Record WHERE Form_Id = @Form_Id AND Form_No = @Form_No";

            DB_Action d1 = new DB_Action();
            d1.SQL_command = d1_sql;
            d1.Paramet_cm.Clear();
            d1.Paramet_cm.Add("@Form_Id", formId);
            d1.Paramet_cm.Add("@Form_No", formNo);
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
    }
