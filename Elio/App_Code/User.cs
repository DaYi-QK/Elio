using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;


    public class User
    {
        Set_Cookies setCookies = new Set_Cookies();

        public bool Load_Approver(string recordId)
        {
            bool canCheck = false;

            string d1_sql = @"SELECT Record_Role,Record_Person,Record_Apply FROM dk_Record
            WHERE Record_id = @Record_id";

            DB_Action d1 = new DB_Action();
            d1.SQL_command = d1_sql;
            d1.Paramet_cm.Clear();
            d1.Paramet_cm.Add("@Record_id", recordId);
            d1.DB_dr = d1.DataReaderDB_parameters(d1.SQL_command, d1.Paramet_cm);
            while (d1.DB_dr.Read())
            {
                string role = d1.DB_dr["Record_Role"].ToString();
                string person = d1.DB_dr["Record_Person"].ToString();
                string apply = d1.DB_dr["Record_Apply"].ToString();
                string account = setCookies.GetFromCookie("LoginUser", "Account");

                if (role == "02")
                {
                    //直屬主管
                    string d2_sql = @"SELECT USD135 FROM BASUSD WHERE USD001 = @USD001";

                    DB_Action d2 = new DB_Action();
                    d2.SQL_command = d2_sql;
                    d2.Paramet_cm.Clear();
                    d2.Paramet_cm.Add("@USD001", apply);
                    d2.DB_dr = d2.DataReaderDB_parameters(d2.SQL_command, d2.Paramet_cm);
                    while (d2.DB_dr.Read())
                    {
                        string USD135 = d2.DB_dr["USD135"].ToString();//申請人直屬主管

                        if (USD135 == account)
                        {
                            canCheck = true;
                        }
                        else
                        {
                            canCheck = false;
                        }

                    }
                    d2.DataReader_Dispose();
                }
                else if (role == "04")
                {
                    //部門職務
                    string d2_sql = @"SELECT USD006 FROM BASUSD WHERE USD001 = @USD001";

                    DB_Action d2 = new DB_Action();
                    d2.SQL_command = d2_sql;
                    d2.Paramet_cm.Clear();
                    d2.Paramet_cm.Add("@USD001", setCookies.GetFromCookie("LoginUser", "Account"));
                    d2.DB_dr = d2.DataReaderDB_parameters(d2.SQL_command, d2.Paramet_cm);
                    while (d2.DB_dr.Read())
                    {
                        string USD006 = d2.DB_dr["USD006"].ToString();//審核人員部門

                        if (USD006 == person)
                        {
                            canCheck = true;
                        }
                        else
                        {
                            canCheck = false;
                        }

                    }
                    d2.DataReader_Dispose();
                }
                else if (role == "05" || role == "06")
                {
                    if (person == account)
                    {
                        canCheck = true;
                    }
                    else
                    {
                        canCheck = false;
                    }
                }

            }
            d1.DataReader_Dispose();

            return canCheck;
        }
    }
