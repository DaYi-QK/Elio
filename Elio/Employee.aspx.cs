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


    public partial class Employee : System.Web.UI.Page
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
                Load_Employee(id);
            }
            }
        }


        /// <summary>
        /// 載入[員工資料]內容
        /// </summary>
        /// <param name="id">id</param>
        public void Load_Employee(string id)
        {
            string d1_sql = @"SELECT BASUSD.*,PTY002,USR001,USR004,PSN003,Supervisor.USD002 Supervisor FROM BASUSD
            LEFT JOIN BASPTY ON BASUSD.USD004 = BASPTY.PTY001
		    LEFT JOIN BASUSR ON BASUSD.USD001 = BASUSR.USR001
			LEFT JOIN BASPSN ON BASUSD.USD006 = BASPSN.PSN001
			LEFT JOIN BASUSD AS Supervisor ON BASUSD.USD135 = Supervisor.USD001
            WHERE BASUSD.USD001=@USD001";

            DB_Action d1 = new DB_Action();
            d1.SQL_command = d1_sql;
            d1.Paramet_cm.Clear();
            d1.Paramet_cm.Add("@USD001", id);
            d1.DB_dr = d1.DataReaderDB_parameters(d1.SQL_command, d1.Paramet_cm);
            while (d1.DB_dr.Read())
            {
                USD001.Text = d1.DB_dr["USD001"].ToString();
                USD002.Text = d1.DB_dr["USD002"].ToString();
                USD004.Text = d1.DB_dr["USD004"].ToString() + " " + d1.DB_dr["PTY002"].ToString();
                USD007.Text = d1.DB_dr["USD007"].ToString();
                USD008.Text = d1.DB_dr["USD008"].ToString();
                USD009.Text = d1.DB_dr["USD009"].ToString();
                USD015.Text = d1.DB_dr["USD015"].ToString();
                USD017.Text = d1.DB_dr["USD017"].ToString();
                USD019.Text = d1.DB_dr["USD019"].ToString();
                USD020.Text = d1.DB_dr["USD020"].ToString();
                USD021.Text = d1.DB_dr["USD021"].ToString();
                USD022.Text = d1.DB_dr["USD022"].ToString();
                USD046.Text = d1.DB_dr["USD046"].ToString();
                USD047.Text = d1.DB_dr["USD047"].ToString();
                USD076.Text = d1.DB_dr["USD076"].ToString();
                USD098.Text = d1.DB_dr["USD098"].ToString();
                USD135.Text = d1.DB_dr["USD135"].ToString();
                USD135_Name.Text = d1.DB_dr["Supervisor"].ToString();

                USR001.Text = d1.DB_dr["USR001"].ToString();
                USR004.Text = d1.DB_dr["USR004"].ToString();
                PSN003.Text = d1.DB_dr["USD006"].ToString() + " " + d1.DB_dr["PSN003"].ToString();

                if (d1.DB_dr["USD007"].ToString() == "1")
                    USD007.Text = "男";
                else
                    USD007.Text = "女";

                if (d1.DB_dr["USD014"].ToString() == "1")
                    USD014.Text = "已婚";
                else
                    USD014.Text = "未婚";

                switch (d1.DB_dr["USD082"].ToString())
                {
                    case "0":
                        USD082.Text = "試用";
                        break;
                    case "1":
                        USD082.Text = "正職";
                        break;
                    case "3":
                        USD082.Text = "產假";
                        break;
                    case "7":
                        USD082.Text = "留停";
                        break;
                    case "8":
                        USD082.Text = "退休";
                        break;
                    case "9":
                        USD082.Text = "離職";
                        break;
                    default:
                        break;
                }
            }

            d1.DataReader_Dispose();
        }


        /// <summary>
        /// [員工資料]存檔
        /// </summary>
        [WebMethod]
        public static string Save(Dictionary<string, object> postData)
        {
            Now_date time_st = new Now_date(); //系統時間
            Set_Cookies setCookies = new Set_Cookies();
            string returnStr = "";

            try
            {
                string USD001 = postData.ElementAt(0).Value.ToString();
                string USD135 = postData.ElementAt(1).Value.ToString();

                string update_sql = "";
                DB_Action update = new DB_Action();
                update.Paramet_cm.Clear();
                update.Paramet_cm.Add("@USD001", USD001);
                update.Paramet_cm.Add("@USD135", USD135);
                update.Paramet_cm.Add("@USD903", setCookies.GetFromCookie("LoginUser", "Account"));
                update.Paramet_cm.Add("@USD904", time_st.Now_st_dash());

                update_sql = @"
                UPDATE BASUSD SET
                    USD135 = @USD135,
                    USD903 = @USD903,
                    USD904 = @USD904
                WHERE USD001 = @USD001";

                update.SQL_command = update_sql;
                update.DB_dr = update.DataReaderDB_parameters(update.SQL_command, update.Paramet_cm);

                returnStr = "更新成功";
            }
            catch (Exception e)
            {
                return e.Message.ToString();
            }
            return returnStr;
        }

    }
