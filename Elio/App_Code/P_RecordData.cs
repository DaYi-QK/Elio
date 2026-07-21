using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;


    public class P_RecordData
    {
        Now_date time_st = new Now_date();

        /// <summary>
        /// 新增[操作歷程](for 管理者)
        /// </summary>
        /// <param name="RecordData_Type">類型 1:新增 2:修改  3:刪除 4:登入 5:登出 6:匯入 7:匯出</param>
        /// <param name="RecordData_Content">修改內容</param>
        /// <param name="RecordData_Account">修改者</param>
        public void Insert_RecordData(int RecordData_Type, string RecordData_Content, string RecordData_Account)
        {
            Now_date time_st = new Now_date();

            string d1_sql = "";
            d1_sql += "Insert into RecordData ";
            d1_sql += " ( ";
            d1_sql += "   RecordData_Type,";
            d1_sql += "   RecordData_Content,";
            d1_sql += "   RecordData_Account,";
            d1_sql += "   RecordData_CrateDate ";
            d1_sql += " ) values ( ";
            d1_sql += "   @RecordData_Type,";
            d1_sql += "   @RecordData_Content,";
            d1_sql += "   @RecordData_Account,";
            d1_sql += "   @RecordData_CrateDate ";
            d1_sql += " ) ";


            string d1_status = "0";
            DB_Action d1 = new DB_Action();
            d1.SQL_command = d1_sql;
            d1.Paramet_cm.Clear();
            d1.Paramet_cm.Add("@RecordData_Type", RecordData_Type.ToString()); //類型 1:新增 2:修改  3:刪除 4:登入 5:登出 6:匯入 7:匯出
            d1.Paramet_cm.Add("@RecordData_Content", RecordData_Content); //修改內容
            d1.Paramet_cm.Add("@RecordData_Account", RecordData_Account); //修改者
            d1.Paramet_cm.Add("@RecordData_CrateDate", time_st.Now_st()); //修改時間(建立日期)
            d1_status = d1.DataReaderUpdateAction_Parameter(d1.SQL_command, d1.Paramet_cm, 1);

        }

    }
