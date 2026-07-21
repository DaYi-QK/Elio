using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;


    public class ck
    {
        // <summary>
        // 權限判斷
        // </summary>
        // <param name="Account_name">Session</param>
        // <param name="Auditing_name">稽核名稱</param>
        // <param name="action_status_SIUD">1:瀏覽 2:新增 3:修改 4:刪除 5:審核 6:匯出 7:匯入 8:API更新</param>
        public int ck_Auditing(string Account_name, string Auditing_name, int action_status_SIUD)     //驗證權限
        {
            int ck_Auditing_status = 0;
            DB_Action ck1 = new DB_Action();

            switch (action_status_SIUD)
            {
                case 1:  //瀏覽
                    {
                        ck1.SQL_command = "select count(*) as total from dbo.Menu_Action where Menu_Action_class='1' and Menu_Auditing_Name=@Menu_Auditing_Name and Menu_Action_Gname=@Menu_Action_Gname and Menu_Action_Search=1";
                        ck1.Paramet_cm.Clear();
                        ck1.Paramet_cm.Add("@Menu_Auditing_Name", Auditing_name);
                        ck1.Paramet_cm.Add("@Menu_Action_Gname", Account_name);
                        break;
                    }

                case 2: //新增
                    {
                        ck1.SQL_command = "select count(*) as total from dbo.Menu_Action where Menu_Action_class='1' and Menu_Auditing_Name=@Menu_Auditing_Name and Menu_Action_Gname=@Menu_Action_Gname and Menu_Action_Add_New=1";
                        ck1.Paramet_cm.Clear();
                        ck1.Paramet_cm.Add("@Menu_Auditing_Name", Auditing_name);
                        ck1.Paramet_cm.Add("@Menu_Action_Gname", Account_name);
                        break;
                    }

                case 3: //修改
                    {
                        ck1.SQL_command = "select count(*) as total from dbo.Menu_Action where Menu_Action_class='1' and Menu_Auditing_Name=@Menu_Auditing_Name and Menu_Action_Gname=@Menu_Action_Gname and Menu_Action_Edit=1";
                        ck1.Paramet_cm.Clear();
                        ck1.Paramet_cm.Add("@Menu_Auditing_Name", Auditing_name);
                        ck1.Paramet_cm.Add("@Menu_Action_Gname", Account_name);
                        break;
                    }

                case 4: //刪除
                    {
                        ck1.SQL_command = "select count(*) as total from dbo.Menu_Action where Menu_Action_class='1' and Menu_Auditing_Name=@Menu_Auditing_Name and Menu_Action_Gname=@Menu_Action_Gname and Menu_Action_Del=1";
                        ck1.Paramet_cm.Clear();
                        ck1.Paramet_cm.Add("@Menu_Auditing_Name", Auditing_name);
                        ck1.Paramet_cm.Add("@Menu_Action_Gname", Account_name);
                        break;
                    }

                case 5: //審核
                    {
                        ck1.SQL_command = "select count(*) as total from dbo.Menu_Action where Menu_Action_class='1' and Menu_Auditing_Name=@Menu_Auditing_Name and Menu_Action_Gname=@Menu_Action_Gname and Menu_Action_Chk=1";
                        ck1.Paramet_cm.Clear();
                        ck1.Paramet_cm.Add("@Menu_Auditing_Name", Auditing_name);
                        ck1.Paramet_cm.Add("@Menu_Action_Gname", Account_name);
                        break;
                    }

                case 6: //匯出
                    {
                        ck1.SQL_command = "select count(*) as total from dbo.Menu_Action where Menu_Action_class='1' and Menu_Auditing_Name=@Menu_Auditing_Name and Menu_Action_Gname=@Menu_Action_Gname and Menu_Action_Export=1";
                        ck1.Paramet_cm.Clear();
                        ck1.Paramet_cm.Add("@Menu_Auditing_Name", Auditing_name);
                        ck1.Paramet_cm.Add("@Menu_Action_Gname", Account_name);
                        break;
                    }

                case 7: //匯入
                    {
                        ck1.SQL_command = "select count(*) as total from dbo.Menu_Action where Menu_Action_class='1' and Menu_Auditing_Name=@Menu_Auditing_Name and Menu_Action_Gname=@Menu_Action_Gname and Menu_Action_Import=1";
                        ck1.Paramet_cm.Clear();
                        ck1.Paramet_cm.Add("@Menu_Auditing_Name", Auditing_name);
                        ck1.Paramet_cm.Add("@Menu_Action_Gname", Account_name);
                        break;
                    }

                case 8: //匯入
                    {
                        ck1.SQL_command = "select count(*) as total from dbo.Menu_Action where Menu_Action_class='1' and Menu_Auditing_Name=@Menu_Auditing_Name and Menu_Action_Gname=@Menu_Action_Gname and Menu_Action_CronAPI=1";
                        ck1.Paramet_cm.Clear();
                        ck1.Paramet_cm.Add("@Menu_Auditing_Name", Auditing_name);
                        ck1.Paramet_cm.Add("@Menu_Action_Gname", Account_name);
                        break;
                    }
            }


            ck1.DB_dr = ck1.DataReaderDB_parameters(ck1.SQL_command, ck1.Paramet_cm);
            while ((ck1.DB_dr.Read()))
            {
                if (Convert.ToInt16(ck1.DB_dr["total"]) > 0)
                    ck_Auditing_status = 1;
            }
            ck1.DataReader_Dispose();

            return ck_Auditing_status;
        }


        //A = 10 台北市 J = 18 新竹縣 S = 26 高雄縣
        //B = 11 台中市 K= 19 苗栗縣 T = 27 屏東縣
        //C = 12 基隆市 L = 20 台中縣 U = 28 花蓮縣
        //D = 13 台南市 M= 21 南投縣 V = 29 台東縣
        //E = 14 高雄市 N = 22 彰化縣 *W = 32 金門縣
        //F = 15 台北縣 *O= 35 新竹市 X = 30 澎湖縣
        //G = 16 宜蘭縣 P = 23 雲林縣 Y = 31 陽明山
        //H = 17 桃園縣 Q= 24 嘉義縣 *Z = 33 連江縣
        //* I = 34 嘉義市 R = 25 台南縣
        public bool cert_check(string certNumber)
        {

            int a2, a3, a4, a5, a6, a7, a8, a9, a10;

            a2 = System.Convert.ToInt32(certNumber.Substring(1, 1)) * 8;
            a3 = System.Convert.ToInt32(certNumber.Substring(2, 1)) * 7;
            a4 = System.Convert.ToInt32(certNumber.Substring(3, 1)) * 6;
            a5 = System.Convert.ToInt32(certNumber.Substring(4, 1)) * 5;
            a6 = System.Convert.ToInt32(certNumber.Substring(5, 1)) * 4;
            a7 = System.Convert.ToInt32(certNumber.Substring(6, 1)) * 3;
            a8 = System.Convert.ToInt32(certNumber.Substring(7, 1)) * 2;
            a9 = System.Convert.ToInt32(certNumber.Substring(8, 1)) * 1;
            a10 = System.Convert.ToInt32(certNumber.Substring(9, 1));


            string asc = null;



            switch (certNumber.Substring(0, 1).ToLower())
            {
                case "a":
                    {
                        asc = "10";
                        break;
                    }

                case "b":
                    {
                        asc = "11";
                        break;
                    }

                case "c":
                    {
                        asc = "12";
                        break;
                    }

                case "d":
                    {
                        asc = "13";
                        break;
                    }

                case "e":
                    {
                        asc = "14";
                        break;
                    }

                case "f":
                    {
                        asc = "15";
                        break;
                    }

                case "g":
                    {
                        asc = "16";
                        break;
                    }

                case "h":
                    {
                        asc = "17";
                        break;
                    }

                case "i":
                    {
                        asc = "34";
                        break;
                    }

                case "j":
                    {
                        asc = "18";
                        break;
                    }

                case "k":
                    {
                        asc = "19";
                        break;
                    }

                case "l":
                    {
                        asc = "20";
                        break;
                    }

                case "m":
                    {
                        asc = "21";
                        break;
                    }

                case "n":
                    {
                        asc = "22";
                        break;
                    }

                case "o":
                    {
                        asc = "35";
                        break;
                    }

                case "p":
                    {
                        asc = "23";
                        break;
                    }

                case "q":
                    {
                        asc = "24";
                        break;
                    }

                case "r":
                    {
                        asc = "25";
                        break;
                    }

                case "s":
                    {
                        asc = "26";
                        break;
                    }

                case "t":
                    {
                        asc = "27";
                        break;
                    }

                case "u":
                    {
                        asc = "28";
                        break;
                    }

                case "v":
                    {
                        asc = "29";
                        break;
                    }

                case "w":
                    {
                        asc = "32";
                        break;
                    }

                case "x":
                    {
                        asc = "30";
                        break;
                    }

                case "y":
                    {
                        asc = "31";
                        break;
                    }

                case "z":
                    {
                        asc = "33";
                        break;
                    }
            }
            asc = (10 - ((System.Convert.ToInt32(asc.Substring(0, 1)) + System.Convert.ToInt32(asc.Substring(asc.Length - 1, 1)) * 9 + a2 + a3 + a4 + a5 + a6 + a7 + a8 + a9) % 10)).ToString();


            if (asc.Length > 1)
                asc = asc.Substring(asc.Length - 1, 1);
            if (Convert.ToInt16(asc) == a10)
            {
                return true;
            }
            else
            {
                return false;
            }
        }


        /// <summary>
        /// 權限判斷
        /// </summary>
        /// <param name="account">帳號</param>
        /// <param name="menuId">稽核id</param>
        /// <param name="action">1:瀏覽 2:新增 3:修改 4:刪除 5:資料表異動</param>
        public bool ck_Permissions(string account, string menu, int action)
        {
            bool hasPermission = false;
            string d1_sql = @"
            SELECT COUNT(*)Count FROM dk_Permissions
            LEFT JOIN dk_Menu ON dk_Menu.Menu_id = dk_Permissions.Permissions_MenuId
            WHERE Permissions_Title = @Permissions_Title 
            AND Menu_Path = @Menu_Path ";

            if (action == 1)
            {
                d1_sql += "AND Permissions_Search = 1";
            }
            else if (action == 2)
            {
                d1_sql += "AND Permissions_Add = 1";
            }
            else if (action == 3)
            {
                d1_sql += "AND Permissions_Edit = 1";
            }
            else if (action == 4)
            {
                d1_sql += "AND Permissions_Del = 1";
            }
            else if (action == 5)
            {
                d1_sql += "AND Permissions_Table = 1";
            }
            else if (action == 6)
            {
                d1_sql += "AND Permissions_Review = 1";
            }
            else if (action == 7)
            {
                d1_sql += "AND Permissions_Upload = 1";
            }
            else if (action == 8)
            {
                d1_sql += "AND Permissions_Download = 1";
            }

        DB_Action d1 = new DB_Action();
            d1.SQL_command = d1_sql;
            d1.Paramet_cm.Clear();
            d1.Paramet_cm.Add("@Permissions_Title", account);
            d1.Paramet_cm.Add("@Menu_Path", menu);
            d1.DB_dr = d1.DataReaderDB_parameters(d1.SQL_command, d1.Paramet_cm);
            while (d1.DB_dr.Read())
            {
                string Count = d1.DB_dr["Count"].ToString();
                if (Count == "0")
                    hasPermission = false;
                else
                    hasPermission = true;
            }

            return hasPermission;
        }
    }
