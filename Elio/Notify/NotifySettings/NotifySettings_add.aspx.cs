//using OlympusProject.App_Code;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;


    public partial class NotifySettings_add : System.Web.UI.Page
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
                //Load_Employee(id);
            }
            }
        }


        /// <summary>
        /// 載入[部門資料]內容
        /// </summary>
        /// <param name="id">id</param>
        //public void Load_Employee(string id)
        //{
        //    string d1_sql = @"SELECT PTY001,PTY002,PTY003,PTY009,PTY010,PTY011,PTY012,PTY014
        //    FROM BASPTY
        //    WHERE PTY001=@PTY001";

        //    DB_Action d1 = new DB_Action();
        //    d1.SQL_command = d1_sql;
        //    d1.Paramet_cm.Clear();
        //    d1.Paramet_cm.Add("@PTY001", id);
        //    d1.DB_dr = d1.DataReaderDB_parameters(d1.SQL_command, d1.Paramet_cm);
        //    while (d1.DB_dr.Read())
        //    {
        //        PTY001.Text = d1.DB_dr["PTY001"].ToString();
        //        PTY002.Text = d1.DB_dr["PTY002"].ToString();
        //        PTY003.Text = d1.DB_dr["PTY003"].ToString();
        //        PTY009.Text = d1.DB_dr["PTY009"].ToString();
        //        if (d1.DB_dr["PTY010"].ToString() == "T")
        //            PTY010.Checked = true;
        //        else
        //            PTY010.Checked = false;
        //        PTY011.Text = d1.DB_dr["PTY011"].ToString();
        //        PTY012.Text = d1.DB_dr["PTY012"].ToString();
        //        PTY014.Text = d1.DB_dr["PTY014"].ToString();
        //    }

        //    d1.DataReader_Dispose();
        //}
    }
