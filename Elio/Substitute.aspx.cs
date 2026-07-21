using Microsoft.SqlServer.Server;
using Newtonsoft.Json.Linq;
//using OlympusProject.App_Code;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml.Linq;


    public partial class Substitute : System.Web.UI.Page
    {
        string id = "";
        tool tools = new tool();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
            if (Request["id"] != null)
            {
                id = tools.injection(Request["id"], "", 1, "", 0, 1, 1).ToString();
                Load_Substitute(id);
                FormList.Visible = true;
            }
            else
            {
                Load_FormList();
                AGU007.Visible = false;
                FormList.Visible = false;
            }

            }
        }


        /// <summary>
        /// 載入[簽核代理人設定]內容
        /// </summary>
        /// <param name="id">id</param>
        public void Load_Substitute(string id)
        {
            string d1_sql = @"SELECT * FROM BASAGU WHERE AGU999=@AGU999";

            string str = "";
            DB_Action d1 = new DB_Action();
            d1.SQL_command = d1_sql;
            d1.Paramet_cm.Clear();
            d1.Paramet_cm.Add("AGU999", id);
            d1.DB_dr = d1.DataReaderDB_parameters(d1.SQL_command, d1.Paramet_cm);
            while (d1.DB_dr.Read())
            {
                string sDate = d1.DB_dr["AGU002"].ToString();
                sDate = sDate.Substring(0, 4) + "-" + sDate.Substring(4, 2) + "-" + sDate.Substring(6);
                string eDate = d1.DB_dr["AGU003"].ToString();
                eDate = eDate.Substring(0, 4) + "-" + eDate.Substring(4, 2) + "-" + eDate.Substring(6);

                AGU001.Text = d1.DB_dr["AGU001"].ToString();
                AGU002.Text = sDate;
                AGU003.Text = eDate;
                AGU005.Text = d1.DB_dr["AGU005"].ToString();
                AGU006.Text = d1.DB_dr["AGU006"].ToString();

                string formId = d1.DB_dr["AGU004"].ToString();
                Load_FormListEdit(formId);

                if (d1.DB_dr["AGU007"].ToString() == "T")
                    AGU007.Checked = true;
                else
                    AGU007.Checked = false;
            }
            d1.DataReader_Dispose();

        }


        /// <summary>
        /// 載入[表單列表資料]內容
        /// </summary>
        public void Load_FormList()
        {
            string d1_sql = @"SELECT Forms_id,Forms_Name FROM dk_Forms";

            string str = "";

            str += "<div class=\"processCard border border-secondary rounded-1 my-2 flex-grow-1\">";
            str += "<div class=\"card-body text-wrap\">";
            DB_Action d1 = new DB_Action();
            d1.SQL_command = d1_sql;
            d1.Paramet_cm.Clear();
            d1.DB_dr = d1.DataReaderDB_parameters(d1.SQL_command, d1.Paramet_cm);
            while (d1.DB_dr.Read())
            {
                string id = d1.DB_dr["Forms_id"].ToString();
                string name = d1.DB_dr["Forms_Name"].ToString();

                str += "<div class=\"form-check form-check-inline\">";
                str += "<input class=\"form-check-input\" type=\"checkbox\" name=\"AGU004\" value=\"" + id + "\" id=\"ck_" + id + "\">";
                str += "<label class=\"form-check-label\" for=\"ck_" + id + "\">";
                str += name;
                str += "</label>";
                str += "</div>";
            }
            d1.DataReader_Dispose();

            str += "<div class=\"text-end mt-2\">";
            str += "<input id=\"btn_all\" class=\"btn btn-sm btn-outline-secondary me-2\" type=\"button\" value=\"全選\">";
            str += "<input id=\"btn_cancel\" class=\"btn btn-sm btn-outline-secondary me-2\" type=\"button\" value=\"反選\">";
            str += "</div>";

            str += "</div>";
            str += "</div>";
            Lit_FormList.Text = str;
        }


        /// <summary>
        /// 載入[表單列表資料]內容
        /// </summary>
        /// <param name="formId">formId</param>
        public void Load_FormListEdit(string formId)
        {
            string d1_sql = @"SELECT Forms_id,Forms_Name FROM dk_Forms";

            string str = "";
            DB_Action d1 = new DB_Action();
            d1.SQL_command = d1_sql;
            d1.Paramet_cm.Clear();
            d1.DB_dr = d1.DataReaderDB_parameters(d1.SQL_command, d1.Paramet_cm);
            while (d1.DB_dr.Read())
            {
                FormList.Items.Add(new ListItem(d1.DB_dr["Forms_Name"].ToString(), d1.DB_dr["Forms_id"].ToString()));
            }
            FormList.SelectedValue = formId;
            d1.DataReader_Dispose();
        }

        /// <summary>
        /// 檢查是否重複
        /// </summary>
        public static bool CheckRepeat(string AGU001, string AGU002, string AGU003, string AGU004, string AGU005, string AGU999)
        {
            string d1_sql = "";
            bool isRepeat = false;
            d1_sql = @"
            SELECT COUNT(*)Count FROM BASAGU
            WHERE 
            AGU001 = @AGU001 AND (AGU002 BETWEEN @AGU002 AND @AGU003 OR AGU003 BETWEEN @AGU002 AND @AGU003) AND AGU004 = @AGU004 AND AGU005 = @AGU005";

            if (AGU999 != "")
            {
                d1_sql += " AND AGU999 != @AGU999";
            }

            DB_Action d1 = new DB_Action();
            d1.SQL_command = d1_sql;
            d1.Paramet_cm.Clear();
            d1.Paramet_cm.Add("@AGU001", AGU001);
            d1.Paramet_cm.Add("@AGU002", AGU002);
            d1.Paramet_cm.Add("@AGU003", AGU003);
            d1.Paramet_cm.Add("@AGU004", AGU004);
            d1.Paramet_cm.Add("@AGU005", AGU005);
            d1.Paramet_cm.Add("@AGU999", AGU999);
            d1.DB_dr = d1.DataReaderDB_parameters(d1.SQL_command, d1.Paramet_cm);

            while (d1.DB_dr.Read())
            {
                if (Convert.ToDecimal(d1.DB_dr["Count"]) == 0)
                    isRepeat = false;
                else
                    isRepeat = true;
            }
            d1.DataReader_Dispose();
            return isRepeat;
        }


        /// <summary>
        /// 存檔(新增)
        /// </summary>
        [WebMethod]
        public static string Save(Dictionary<string, object> postData)
        {
            Now_date time_st = new Now_date(); //系統時間
            Set_Cookies setCookies = new Set_Cookies();

            string str = "";
            try
            {
                string AGU001 = postData.ElementAt(0).Value.ToString();
                string AGU002 = postData.ElementAt(1).Value.ToString().Replace("-", "");
                string AGU003 = postData.ElementAt(2).Value.ToString().Replace("-", "");
                string AGU005 = postData.ElementAt(4).Value.ToString();
                string AGU006 = postData.ElementAt(5).Value.ToString();
                string jsonData = new JavaScriptSerializer().Serialize(postData.ElementAt(3).Value);
                string AGU901 = setCookies.GetFromCookie("LoginUser", "Account");
                string AGU902 = time_st.Now_st();
                string AGU903 = setCookies.GetFromCookie("LoginUser", "Account");
                string AGU904 = time_st.Now_st();

                //將JSON轉為JArray
                JArray arrayData = JArray.Parse(jsonData);

                for (int i = 0; i < arrayData.Count; i++)
                {
                    if (CheckRepeat(AGU001, AGU002, AGU003, arrayData[i]["AGU004"].ToString(), AGU005, ""))
                    {
                        str = "資料已重複";
                    }
                    else
                    {
                        DB_Action insert = new DB_Action();
                        insert.Paramet_cm.Clear();
                        insert.Paramet_cm.Add("@AGU001", AGU001);
                        insert.Paramet_cm.Add("@AGU002", AGU002);
                        insert.Paramet_cm.Add("@AGU003", AGU003);
                        insert.Paramet_cm.Add("@AGU004", arrayData[i]["AGU004"].ToString());
                        insert.Paramet_cm.Add("@AGU005", AGU005);
                        insert.Paramet_cm.Add("@AGU006", AGU006);
                        insert.Paramet_cm.Add("@AGU007", "F");
                        insert.Paramet_cm.Add("@AGU901", AGU901);
                        insert.Paramet_cm.Add("@AGU902", AGU902);
                        insert.Paramet_cm.Add("@AGU903", AGU903);
                        insert.Paramet_cm.Add("@AGU904", AGU904);
                        Guid guid = Guid.NewGuid();
                        insert.Paramet_cm.Add("@AGU999", guid.ToString("B"));

                        string insert_sql = @"
                        INSERT INTO BASAGU
                            (AGU001
                            ,AGU002
                            ,AGU003
                            ,AGU004
                            ,AGU005
                            ,AGU006
                            ,AGU007
                            ,AGU901
                            ,AGU902
                            ,AGU903
                            ,AGU904
                            ,AGU999)
                        VALUES
                            (@AGU001
                            ,@AGU002
                            ,@AGU003
                            ,@AGU004
                            ,@AGU005
                            ,@AGU006
                            ,@AGU007
                            ,@AGU901
                            ,@AGU902
                            ,@AGU903
                            ,@AGU904
                            ,@AGU999)";

                        insert.SQL_command = insert_sql;
                        insert.DB_dr = insert.DataReaderDB_parameters(insert.SQL_command, insert.Paramet_cm);
                        str = "新增成功";
                    }
                }
                return str;
            }
            catch (Exception e)
            {
                return e.Message.ToString();
                throw;
            }
        }


        /// <summary>
        /// 存檔(修改)
        /// </summary>
        [WebMethod]
        public static string Update(Dictionary<string, object> postData)
        {
            Now_date time_st = new Now_date(); //系統時間
            Set_Cookies setCookies = new Set_Cookies();

            string str = "";
            try
            {
                string AGU001 = postData.ElementAt(0).Value.ToString();
                string AGU002 = postData.ElementAt(1).Value.ToString().Replace("-", "");
                string AGU003 = postData.ElementAt(2).Value.ToString().Replace("-", "");
                string AGU004 = postData.ElementAt(3).Value.ToString();
                string AGU005 = postData.ElementAt(4).Value.ToString();
                string AGU006 = postData.ElementAt(5).Value.ToString();
                string AGU007 = postData.ElementAt(6).Value.ToString();
                string AGU999 = postData.ElementAt(7).Value.ToString();
                string AGU903 = setCookies.GetFromCookie("LoginUser", "Account");
                string AGU904 = time_st.Now_st();

                if (CheckRepeat(AGU001, AGU002, AGU003, AGU004, AGU005, AGU999))
                {
                    str = "資料已重複";
                }
                else
                {
                    DB_Action update = new DB_Action();
                    update.Paramet_cm.Clear();
                    update.Paramet_cm.Add("@AGU001", AGU001);
                    update.Paramet_cm.Add("@AGU002", AGU002);
                    update.Paramet_cm.Add("@AGU003", AGU003);
                    update.Paramet_cm.Add("@AGU004", AGU004);
                    update.Paramet_cm.Add("@AGU005", AGU005);
                    update.Paramet_cm.Add("@AGU006", AGU006);
                    update.Paramet_cm.Add("@AGU007", AGU007);
                    update.Paramet_cm.Add("@AGU903", AGU903);
                    update.Paramet_cm.Add("@AGU904", AGU904);
                    update.Paramet_cm.Add("@AGU999", AGU999);

                    string update_sql = @"
                    UPDATE BASAGU SET
                        AGU001 =  @AGU001,
                        AGU002 =  @AGU002,
                        AGU003 =  @AGU003,
                        AGU004 =  @AGU004,
                        AGU005 =  @AGU005,
                        AGU006 =  @AGU006,
                        AGU007 =  @AGU007,
                        AGU903 =  @AGU903,
                        AGU904 =  @AGU904
                    WHERE AGU999 =  @AGU999";

                    update.SQL_command = update_sql;
                    update.DB_dr = update.DataReaderDB_parameters(update.SQL_command, update.Paramet_cm);

                    str = "更新成功";
                }
                return str;
            }
            catch (Exception e)
            {
                return e.Message.ToString();
                throw;
            }
        }


        /// <summary>
        /// 刪除
        /// </summary>
        [WebMethod]
        public static string Delete(Dictionary<string, object> postData)
        {
            string str = "";
            try
            {
                string id = postData.ElementAt(0).Value.ToString();

                DB_Action delete = new DB_Action();
                delete.Paramet_cm.Clear();
                delete.Paramet_cm.Add("@AGU999", id);

                string delete_sql = @"
                DELETE FROM BASAGU WHERE AGU999 =  @AGU999";

                delete.SQL_command = delete_sql;
                delete.DB_dr = delete.DataReaderDB_parameters(delete.SQL_command, delete.Paramet_cm);

                str = "刪除成功";
                return str;
            }
            catch (Exception e)
            {
                return e.Message.ToString();
                throw;
            }
        }
    }
