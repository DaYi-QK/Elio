//using OlympusProject.App_Code;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;


    public partial class Job : System.Web.UI.Page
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
                Load_Job(id);
            }
            }
        }


        /// <summary>
        /// 載入[職務資料]內容
        /// </summary>
        /// <param name="id">id</param>
        public void Load_Job(string id)
        {
            string d1_sql = @"SELECT PSN001,
            CASE
                WHEN PSN002 = '1' THEN '物管'
                WHEN PSN002 = '2' THEN '生管'
                WHEN PSN002 = '3' THEN '業務'
                WHEN PSN002 = '4' THEN '採購'
                WHEN PSN002 = '5' THEN '會計'
                WHEN PSN002 = '6' THEN '出納'
                WHEN PSN002 = '7' THEN '倉管'
                WHEN PSN002 = '8' THEN '研發'
                WHEN PSN002 = '9' THEN '製造'
                WHEN PSN002 = 'A' THEN '品管'
                WHEN PSN002 = 'B' THEN '管理'
                WHEN PSN002 = 'C' THEN '工程'
                WHEN PSN002 = 'D' THEN '生技'
                WHEN PSN002 = 'E' THEN '船務'
                WHEN PSN002 = 'F' THEN '廠務'
                WHEN PSN002 = 'G' THEN '貿易'
                WHEN PSN002 = 'H' THEN '總務'
                WHEN PSN002 = 'I' THEN '人事'
                WHEN PSN002 = 'J' THEN '保稅'
                WHEN PSN002 = 'L' THEN '企劃'
                WHEN PSN002 = 'M' THEN '文管'
                WHEN PSN002 = 'N' THEN '產品'
                WHEN PSN002 = 'O' THEN '行政'
                WHEN PSN002 = 'Z' THEN '其他'
            END PSN002,
            PSN003,PSN004,PSN005
            FROM BASPSN
            WHERE PSN001=@PSN001";

            DB_Action d1 = new DB_Action();
            d1.SQL_command = d1_sql;
            d1.Paramet_cm.Clear();
            d1.Paramet_cm.Add("@PSN001", id);
            d1.DB_dr = d1.DataReaderDB_parameters(d1.SQL_command, d1.Paramet_cm);
            while (d1.DB_dr.Read())
            {
                PSN001.Text = d1.DB_dr["PSN001"].ToString();
                PSN002.Text = d1.DB_dr["PSN002"].ToString();
                PSN003.Text = d1.DB_dr["PSN003"].ToString();
                PSN004.Text = d1.DB_dr["PSN004"].ToString();
                PSN005.Text = d1.DB_dr["PSN005"].ToString();
            }

            d1.DataReader_Dispose();
        }
    }
