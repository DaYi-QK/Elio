using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
using System.Security.Principal;
using System.Text;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Windows.Interop;


public partial class MemberBindRegister : System.Web.UI.Page
{
    tool tools = new tool();
    Now_date time_st = new Now_date();
    protected void Page_Load(object sender, EventArgs e)
    {

    }

    public static void Insert_Permissions(string USR001)
    {
        string d1_sql = @"SELECT * FROM dk_Permissions
                              WHERE Permissions_Title='user'  AND Permissions_Cat='1'";

        DB_Action d1 = new DB_Action();
        d1.SQL_command = d1_sql;
        d1.Paramet_cm.Clear();
        d1.DB_dr = d1.DataReaderDB_parameters(d1.SQL_command, d1.Paramet_cm);
        while (d1.DB_dr.Read())
        {
            string Permissions_MenuId = d1.DB_dr["Permissions_MenuId"].ToString();
            string Permissions_Search = d1.DB_dr["Permissions_Search"].ToString();
            string Permissions_Add = d1.DB_dr["Permissions_Add"].ToString();
            string Permissions_Edit = d1.DB_dr["Permissions_Edit"].ToString();
            string Permissions_Del = d1.DB_dr["Permissions_Del"].ToString();
            string Permissions_Table = d1.DB_dr["Permissions_Table"].ToString();
            string Permissions_Review = d1.DB_dr["Permissions_Review"].ToString();
            string Permissions_Upload = d1.DB_dr["Permissions_Upload"].ToString();
            string Permissions_Download = d1.DB_dr["Permissions_Download"].ToString();

            string d2_sql = @"
                 INSERT INTO dk_Permissions
                       (Permissions_Title
                       ,Permissions_Cat
                       ,Permissions_MenuId
                       ,Permissions_Search
                       ,Permissions_Add
                       ,Permissions_Edit
                       ,Permissions_Del
                       ,Permissions_Table
                       ,Permissions_Review
                       ,Permissions_Upload
                       ,Permissions_Download)
                 VALUES
                       (@Permissions_Title
                       ,@Permissions_Cat
                       ,@Permissions_MenuId
                       ,@Permissions_Search
                       ,@Permissions_Add
                       ,@Permissions_Edit
                       ,@Permissions_Del
                       ,@Permissions_Table
                       ,@Permissions_Review
                       ,@Permissions_Upload
                       ,@Permissions_Download)
                ";

            DB_Action d2 = new DB_Action();
            d2.SQL_command = d2_sql;
            d2.Paramet_cm.Clear();
            d2.Paramet_cm.Add("@Permissions_Title", USR001);
            d2.Paramet_cm.Add("@Permissions_Cat", "2");
            d2.Paramet_cm.Add("@Permissions_MenuId", Permissions_MenuId);
            d2.Paramet_cm.Add("@Permissions_Search", Permissions_Search);
            d2.Paramet_cm.Add("@Permissions_Add", Permissions_Add);
            d2.Paramet_cm.Add("@Permissions_Edit", Permissions_Edit);
            d2.Paramet_cm.Add("@Permissions_Del", Permissions_Del);
            d2.Paramet_cm.Add("@Permissions_Table", Permissions_Table);
            d2.Paramet_cm.Add("@Permissions_Review", Permissions_Review);
            d2.Paramet_cm.Add("@Permissions_Upload", Permissions_Upload);
            d2.Paramet_cm.Add("@Permissions_Download", Permissions_Download);
            d2.DB_dr = d2.DataReaderDB_parameters(d2.SQL_command, d2.Paramet_cm);
            d2.DataReader_Dispose();
        }
        d1.DataReader_Dispose();
    }

    public static int Chk_IsExist(string USD001)
    {
        int IsExist = 0;
        string d1_sql = @"SELECT count(*) as total FROM BASUSR
                              WHERE USR011=@USD001";

        DB_Action d1 = new DB_Action();
        d1.SQL_command = d1_sql;
        d1.Paramet_cm.Clear();
        d1.Paramet_cm.Add("@USD001", USD001);
        d1.DB_dr = d1.DataReaderDB_parameters(d1.SQL_command, d1.Paramet_cm);
        while (d1.DB_dr.Read())
        {
            IsExist = Convert.ToInt16(d1.DB_dr["total"]);
        }
        d1.DataReader_Dispose();

        return IsExist;
    }

    public static string Load_PermissionGroup(string Permissions_Title)
    {
        string Permissions_id = "";


        string d1_sql = @"SELECT PermGroup_id FROM dk_PermGroup
                              WHERE PermGroup_Title='user'  ";

        DB_Action d1 = new DB_Action();
        d1.SQL_command = d1_sql;
        d1.Paramet_cm.Clear();
        d1.DB_dr = d1.DataReaderDB_parameters(d1.SQL_command, d1.Paramet_cm);
        while (d1.DB_dr.Read())
        {
            Permissions_id = d1.DB_dr["PermGroup_id"].ToString();
        }
        d1.DataReader_Dispose();

        return Permissions_id;
    }


    [WebMethod]
    public static string Chk_Value(Dictionary<string, object> postData, string cate)
    {
        Now_date time_st = new Now_date(); //系統時間
        Set_Cookies setCookies = new Set_Cookies();
        string returnStr = "";

        try
        {

            string USD001 = postData.ElementAt(0).Value.ToString(); //員工編號
            string USD008 = postData.ElementAt(1).Value.ToString(); //員工出生年月日
            string pwd1 = postData.ElementAt(2).Value.ToString(); //員工密碼
            string pwd2 = postData.ElementAt(3).Value.ToString(); //員工確認密碼

            int IsExist = Chk_IsExist(USD001);

            if (IsExist == 0)
            {
                int count = 0;

                //↓↓↓↓確認員工編號↓↓↓↓

                string d1_sql = @"SELECT count(*) as total FROM BASUSD
                              WHERE USD001=@USD001";

                DB_Action d1 = new DB_Action();
                d1.SQL_command = d1_sql;
                d1.Paramet_cm.Clear();
                d1.Paramet_cm.Add("@USD001", USD001);
                d1.DB_dr = d1.DataReaderDB_parameters(d1.SQL_command, d1.Paramet_cm);
                while (d1.DB_dr.Read())
                {
                    count = Convert.ToInt16(d1.DB_dr["total"]);
                }
                d1.DataReader_Dispose();

                //↑↑↑↑確認員工編號↑↑↑↑

                if (count > 0)
                {
                    //↓↓↓↓確認員工出生年月日↓↓↓↓

                    int count2 = 0;

                    string d2_sql = @"SELECT count(*) as total FROM BASUSD
                                  WHERE USD001=@USD001 AND USD008=@USD008";

                    DB_Action d2 = new DB_Action();
                    d2.SQL_command = d2_sql;
                    d2.Paramet_cm.Clear();
                    d2.Paramet_cm.Add("@USD001", USD001);
                    d2.Paramet_cm.Add("@USD008", USD008);
                    d2.DB_dr = d2.DataReaderDB_parameters(d2.SQL_command, d2.Paramet_cm);
                    while (d2.DB_dr.Read())
                    {
                        count2 = Convert.ToInt16(d2.DB_dr["total"]);
                    }
                    d2.DataReader_Dispose();

                    if (count2 > 0)
                    {
                        string USD002 = "";  //員工名稱
                        string USD004 = "";  //部門代碼
                        string USD020 = "";  //E-MAIL

                        string d3_sql = @"
                        SELECT * FROM BASUSD
                        WHERE USD001=@USD001 AND USD008=@USD008
                        ";

                        DB_Action d3 = new DB_Action();
                        d3.SQL_command = d3_sql;
                        d3.Paramet_cm.Clear();
                        d3.Paramet_cm.Add("@USD001", USD001);
                        d3.Paramet_cm.Add("@USD008", USD008);
                        d3.DB_dr = d3.DataReaderDB_parameters(d3.SQL_command, d3.Paramet_cm);
                        while (d3.DB_dr.Read())
                        {
                            USD002 = d3.DB_dr["USD002"].ToString();  //員工名稱
                            USD004 = d3.DB_dr["USD004"].ToString();  //部門代碼
                            USD020 = d3.DB_dr["USD020"].ToString();  //E-MAIL
                        }
                        d3.DataReader_Dispose();


                        string USR001 = USD001;//使用者代號
                        string USR002 = USD002;//使用者名稱

                        var password = ToMD5(("*" + USR001 + "_" + pwd1 + "*"));
                        string USR004 = password; //使用者密碼

                        string USR005 = USD004; //部門代碼
                        string USR007 = "F"; //超級使用者
                        string USR008 = "F"; //成本權限
                        string USR009 = "F"; //售價權限
                        string USR010 = "F"; //售價權限
                        string USR351 = "T"; //離職
                        string USR011 = USD001; //員工編號
                        string USR350 = Load_PermissionGroup("user");

                        string d4_sql = @"
                            INSERT INTO BASUSR(
                                        USR001
                                       ,USR002
                                       ,USR004
                                       ,USR005
                                       ,USR007
                                       ,USR008
                                       ,USR009
                                       ,USR010
                                       ,USR351
                                       ,USR011
                                       ,USR901
                                       ,USR902
                                       ,USR903
                                       ,USR904
                                       ,USR350
                                 )VALUES(
                                        @USR001
                                       ,@USR002
                                       ,@USR004
                                       ,@USR005
                                       ,@USR007
                                       ,@USR008
                                       ,@USR009
                                       ,@USR010
                                       ,@USR351
                                       ,@USR011
                                       ,@USR901
                                       ,@USR902
                                       ,@USR903
                                       ,@USR904
                                       ,@USR350)
                        ";

                        DB_Action d4 = new DB_Action();
                        d4.SQL_command = d4_sql;
                        d4.Paramet_cm.Clear();
                        d4.Paramet_cm.Add("@USR001", USR001);
                        d4.Paramet_cm.Add("@USR002", USR002);
                        d4.Paramet_cm.Add("@USR004", USR004);
                        d4.Paramet_cm.Add("@USR005", USR005);
                        d4.Paramet_cm.Add("@USR007", USR007);
                        d4.Paramet_cm.Add("@USR008", USR008);
                        d4.Paramet_cm.Add("@USR009", USR009);
                        d4.Paramet_cm.Add("@USR010", USR010);
                        d4.Paramet_cm.Add("@USR351", USR351);
                        d4.Paramet_cm.Add("@USR011", USR011);
                        d4.Paramet_cm.Add("@USR901", "");
                        d4.Paramet_cm.Add("@USR902", time_st.Now_st());
                        d4.Paramet_cm.Add("@USR903", "");
                        d4.Paramet_cm.Add("@USR904", time_st.Now_st());
                        d4.Paramet_cm.Add("@USR350", USR350);
                        d4.DB_dr = d4.DataReaderDB_parameters(d4.SQL_command, d4.Paramet_cm);
                        d4.DataReader_Dispose();

                        Insert_Permissions(USR001);

                        //F_Line line = new F_Line();
                        //line.Load_LineInfo();

                        //string Link_st = "";
                        //Link_st = Link_st + "https://access.line.me/oauth2/v2.1/authorize?";
                        //Link_st = Link_st + "response_type=code&client_id=" + line.LineLogin_ChannelId;
                        //Link_st = Link_st + "&redirect_uri=" + line.LineLogin_CBAudNameCb;
                        //Link_st = Link_st + "&state=" + USR001;
                        //Link_st = Link_st + "&bot_prompt=normal&scope=profile%20openid%20email";

                        //returnStr = Link_st;
                        if (cate == "Line")
                        {
                            F_Line line = new F_Line();
                            line.Load_LineInfo();

                            string Link_st = "";
                            Link_st = Link_st + "https://access.line.me/oauth2/v2.1/authorize?";
                            Link_st = Link_st + "response_type=code&client_id=" + line.LineLogin_ChannelId;
                            Link_st = Link_st + "&redirect_uri=" + line.LineLogin_CBAudNameCb;
                            Link_st = Link_st + "&state=" + USR001;
                            Link_st = Link_st + "&bot_prompt=normal&scope=profile%20openid%20email";

                            returnStr = Link_st;
                        }
                        //else if (cate == "Zalo")
                        //{
                        //    F_Zalo zalo = new F_Zalo();
                        //    zalo.Load_ZaloInfo();

                        //    string authorizeUrl = "https://oauth.zaloapp.com/v4/permission"
                        //                          + "?app_id=" + HttpUtility.UrlEncode(zalo.ZaloLogin_AppId)
                        //                          + "&redirect_uri=" + HttpUtility.UrlEncode(zalo.ZaloLogin_CBAudNameCb)
                        //                          + "&state=" + HttpUtility.UrlEncode(USR001);

                        //    returnStr = authorizeUrl;
                        //}
                    }
                    else
                    {
                        returnStr = "員工出生年月日不相符";
                    }



                    //↑↑↑↑確認員工出生年月日↑↑↑↑
                }
                else
                {
                    returnStr = "員工編號不存在";
                }

            }
            else
            {
                returnStr = "帳號已存在，請勿重複註冊";
            }


        }
        catch (Exception e)
        {
            return e.Message.ToString() + "qqqqqqq";
        }

        return returnStr;
    }


    /// <summary>
    /// Băm MD5 cho mật khẩu theo chuẩn hệ thống: "*{Account}_{Password}*" rồi MD5(UTF8).
    /// Dùng để so khớp với USR004 trong DB.
    /// </summary>
    public static string ToMD5(string str)
    {
        using (var cryptoMD5 = System.Security.Cryptography.MD5.Create())
        {
            //將字串編碼成 UTF8 位元組陣列
            var bytes = Encoding.UTF8.GetBytes(str);

            //取得雜湊值位元組陣列
            var hash = cryptoMD5.ComputeHash(bytes);

            //取得 MD5
            var md5 = BitConverter.ToString(hash)
              .Replace("-", String.Empty)
              .ToUpper();

            return md5;
        }
    }



    //Zalo
    //[Serializable]
    //public class PreRegData
    //{
    //    public string USR001 { get; set; }
    //    public string USD008 { get; set; }
    //    public string Pwd1 { get; set; }
    //    public string Pwd2 { get; set; }
    //    public DateTime CreatedAt { get; set; }
    //}

    [WebMethod(EnableSession = true)]
    public static string Chk_Value2(Dictionary<string, object> postData)
    {
        Now_date time_st = new Now_date(); //系統時間
        string returnStr = "";
        try
        {
            // 1) Lấy input giống y như Chk_Value
            string USD001 = postData.ElementAt(0).Value.ToString(); //員工編號
            string USD008 = postData.ElementAt(1).Value.ToString(); //生日
            string pwd1 = postData.ElementAt(2).Value.ToString(); //密碼
            string pwd2 = postData.ElementAt(3).Value.ToString(); //確認密碼

            // (Tuỳ chọn) Các bước kiểm tra cần thiết bạn từng làm ở Chk_Value:
            // - Chk_IsExist(USD001)
            // - Kiểm tra tồn tại trong BASUSD
            // - Kiểm tra USD008 khớp ngày sinh
            // => Nếu muốn tối giản, bạn có thể dời các kiểm tra “nặng” sang callback.

            // Kiểm tra xem đã có account chưa
            int count = 0;

            //↓↓↓↓確認員工編號↓↓↓↓

            string d1_sql = @"SELECT count(*) as total FROM BASUSD
                              WHERE USD001=@USD001";

            DB_Action d1 = new DB_Action();
            d1.SQL_command = d1_sql;
            d1.Paramet_cm.Clear();
            d1.Paramet_cm.Add("@USD001", USD001);
            d1.DB_dr = d1.DataReaderDB_parameters(d1.SQL_command, d1.Paramet_cm);
            while (d1.DB_dr.Read())
            {
                count = Convert.ToInt16(d1.DB_dr["total"]);
            }
            d1.DataReader_Dispose();

            if (count > 0) // Nếu đã tồn tại -> if exist
            {
                int IsExist = Chk_IsExist(USD001); // Kiểm tra xem đã kết nối chưa

                if (IsExist == 0) // Chưa kết nối, cho phép tiếp tục
                {
                    int count2 = 0; // So sánh trùng mã account và ngày sinh

                    string d2_sql = @"SELECT count(*) as total FROM BASUSD
                                  WHERE USD001=@USD001 AND USD008=@USD008";

                    DB_Action d2 = new DB_Action();
                    d2.SQL_command = d2_sql;
                    d2.Paramet_cm.Clear();
                    d2.Paramet_cm.Add("@USD001", USD001);
                    d2.Paramet_cm.Add("@USD008", USD008);
                    d2.DB_dr = d2.DataReaderDB_parameters(d2.SQL_command, d2.Paramet_cm);
                    while (d2.DB_dr.Read())
                    {
                        count2 = Convert.ToInt16(d2.DB_dr["total"]);
                    }
                    d2.DataReader_Dispose();

                    if (count2 > 0) // Nếu trùng -> cho phép tiếp tục
                    {
                        string USD002 = "";  //員工名稱
                        string USD004 = "";  //部門代碼
                        string USD020 = "";  //E-MAIL

                        string d3_sql = @"
                        SELECT * FROM BASUSD
                        WHERE USD001=@USD001 AND USD008=@USD008
                        ";

                        DB_Action d3 = new DB_Action();
                        d3.SQL_command = d3_sql;
                        d3.Paramet_cm.Clear();
                        d3.Paramet_cm.Add("@USD001", USD001);
                        d3.Paramet_cm.Add("@USD008", USD008);
                        d3.DB_dr = d3.DataReaderDB_parameters(d3.SQL_command, d3.Paramet_cm);
                        while (d3.DB_dr.Read())
                        {
                            USD002 = d3.DB_dr["USD002"].ToString();  //員工名稱
                            USD004 = d3.DB_dr["USD004"].ToString();  //部門代碼
                            USD020 = d3.DB_dr["USD020"].ToString();  //E-MAIL
                        }
                        d3.DataReader_Dispose();


                        string USR001 = USD001;//使用者代號
                        string USR002 = USD002;//使用者名稱

                        var password = ToMD5(("*" + USR001 + "_" + pwd1 + "*"));
                        string USR004 = password; //使用者密碼

                        string USR005 = USD004; //部門代碼
                        string USR007 = "F"; //超級使用者
                        string USR008 = "F"; //成本權限
                        string USR009 = "F"; //售價權限
                        string USR010 = "F"; //售價權限
                        string USR351 = "T"; //離職
                        string USR011 = USD001; //員工編號
                        string USR350 = Load_PermissionGroup("user");

                        string d4_sql = @"
                            INSERT INTO BASUSR(
                                        USR001
                                       ,USR002
                                       ,USR004
                                       ,USR005
                                       ,USR007
                                       ,USR008
                                       ,USR009
                                        ,USR010
                                       ,USR351
                                       ,USR011
                                       ,USR901
                                       ,USR902
                                       ,USR903
                                       ,USR904
                                       ,USR350
                                 )VALUES(
                                        @USR001
                                       ,@USR002
                                       ,@USR004
                                       ,@USR005
                                       ,@USR007
                                       ,@USR008
                                       ,@USR009
                                        ,@USR010
                                       ,@USR351
                                       ,@USR011
                                       ,@USR901
                                       ,@USR902
                                       ,@USR903
                                       ,@USR904
                                       ,@USR350)
                        ";

                        DB_Action d4 = new DB_Action();
                        d4.SQL_command = d4_sql;
                        d4.Paramet_cm.Clear();
                        d4.Paramet_cm.Add("@USR001", USR001);
                        d4.Paramet_cm.Add("@USR002", USR002);
                        d4.Paramet_cm.Add("@USR004", USR004);
                        d4.Paramet_cm.Add("@USR005", USR005);
                        d4.Paramet_cm.Add("@USR007", USR007);
                        d4.Paramet_cm.Add("@USR008", USR008);
                        d4.Paramet_cm.Add("@USR009", USR009);
                        d4.Paramet_cm.Add("@USR010", USR010);
                        d4.Paramet_cm.Add("@USR351", USR351);
                        d4.Paramet_cm.Add("@USR011", USR011);
                        d4.Paramet_cm.Add("@USR901", "");
                        d4.Paramet_cm.Add("@USR902", time_st.Now_st());
                        d4.Paramet_cm.Add("@USR903", "");
                        d4.Paramet_cm.Add("@USR904", time_st.Now_st());
                        d4.Paramet_cm.Add("@USR350", USR350);
                        d4.DB_dr = d4.DataReaderDB_parameters(d4.SQL_command, d4.Paramet_cm);
                        d4.DataReader_Dispose();

                        Insert_Permissions(USR001);

                        // 4) Tạo authorize URL cho Zalo, chuyển hướng zalo (gọi Zalo_AudNameCb sau khi quét zalo)
                        F_Zalo zalo = new F_Zalo();
                        zalo.Load_ZaloInfo();

                        string authorizeUrl = "https://oauth.zaloapp.com/v4/permission"
                            + "?app_id=" + HttpUtility.UrlEncode(zalo.ZaloLogin_AppId)
                            + "&redirect_uri=" + HttpUtility.UrlEncode(zalo.ZaloLogin_CBAudNameCb)
                            + "&state=" + USR001;
                        //+ "&state=" + HttpUtility.UrlEncode(stateKey);

                        return authorizeUrl;

                        //returnStr = "OK"; // Trả về OK để client tiếp tục gọi authorize URL
                    }
                    else // Không trùng -> báo lỗi
                    {
                        returnStr = "員工出生年月日不相符";
                    }

                }
                else // Đã kết nối rồi, không cho tiếp tục
                {

                    return "帳號已存在，請勿重複註冊";
                }

                //returnStr = "Đã vào exist==0"; 
            }
            else // Nếu chưa tồn tại -> if not exist
            {
                returnStr = "員工編號不存在";
                //returnStr = "帳號已存在，請勿重複註冊";

            }

            // 2) Tạo stateKey (đừng dùng trực tiếp USR001 làm state)
            //var stateKey = Guid.NewGuid().ToString("N");

            //var json = Newtonsoft.Json.JsonConvert.SerializeObject(new
            //{
            //    USR001 = USD001,
            //    USD008 = USD008,
            //    Pwd1 = pwd1,
            //    Pwd2 = pwd2,
            //    CreatedAt = DateTime.UtcNow
            //});
            //HttpContext.Current.Session["PRE_REG_" + stateKey] = json;

            //// 4) Tạo authorize URL cho Zalo, truyền CHỈ stateKey
            //F_Zalo zalo = new F_Zalo();
            //zalo.Load_ZaloInfo();

            //string authorizeUrl = "https://oauth.zaloapp.com/v4/permission"
            //    + "?app_id=" + HttpUtility.UrlEncode(zalo.ZaloLogin_AppId)
            //    + "&redirect_uri=" + HttpUtility.UrlEncode(zalo.ZaloLogin_CBAudNameCb)
            //    + "&state=" + HttpUtility.UrlEncode(stateKey);

            //return authorizeUrl;
        }
        catch (Exception ex)
        {
            return "ERR: " + ex.Message;
        }

        return returnStr;

    }



}