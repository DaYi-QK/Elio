using Microsoft.SqlServer.Server;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;


//using OlympusProject.App_Code;
using System;
using System.Activities.Statements;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;


    public partial class Forms : System.Web.UI.Page
    {
        Now_date time_st = new Now_date(); //系統時間
        Set_Cookies setCookies = new Set_Cookies();
        tool tools = new tool();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadCategory1();
                Category1_SelectedIndexChanged(null, null);
            }
        }


        /// <summary>
        /// 載入[目錄]主類別
        /// </summary>
        public void LoadCategory1()
        {
            try
            {
                string sql = "";

                string d1_sql = "";
                d1_sql += @" SELECT Menu_id,Menu_Name FROM dk_Menu WHERE 1=1 AND Menu_ParentId = 0";

                //string d1_st = "";
                int d1_count = 0;
                DB_Action d1 = new DB_Action();
                d1.SQL_command = d1_sql;
                d1.Paramet_cm.Clear();
                d1.DB_dr = d1.DataReaderDB_parameters(d1.SQL_command, d1.Paramet_cm);
                Category1.Items.Clear();
                while (d1.DB_dr.Read())
                {
                    Category1.Items.Add(new ListItem(d1.DB_dr["Menu_Name"].ToString(), d1.DB_dr["Menu_id"].ToString()));
                }
                d1.DataReader_Dispose();
            }
            catch (Exception e)
            {
                throw;
            }
        }


        /// <summary>
        /// 載入[目錄]子類別
        /// </summary>
        protected void Category1_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                string sql = "";
                string cat1 = Category1.SelectedValue.ToString();
                string d1_sql = "";
                d1_sql += @" SELECT Menu_id,Menu_Name FROM dk_Menu WHERE 1=1 AND Menu_ParentId = @cat1";

                //string d1_st = "";
                int d1_count = 0;
                DB_Action d1 = new DB_Action();
                d1.SQL_command = d1_sql;
                d1.Paramet_cm.Clear();
                d1.Paramet_cm.Add("@cat1", cat1);
                d1.DB_dr = d1.DataReaderDB_parameters(d1.SQL_command, d1.Paramet_cm);
                Category2.Items.Clear();
                while (d1.DB_dr.Read())
                {
                    Category2.Items.Add(new ListItem(d1.DB_dr["Menu_Name"].ToString(), d1.DB_dr["Menu_id"].ToString()));
                }
                d1.DataReader_Dispose();
            }
            catch (Exception ex)
            {
                throw;
            }
        }


    /// <summary>
    /// 新增[單別/資料表]
    /// </summary>
    public void Insert(Object sender, EventArgs e)
    {
        string lang = Request.Cookies["lang"]?.Value ?? "en";
        try
        {
            string alert_null;
            if (Forms_Name.Text == "")
            {
                alert_null = "";
                switch (lang)
                {
                    case "zh":
                        alert_null = "單別不可為空！";
                        break;
                    case "vi":
                        alert_null = "Không được để trống!";
                        break;
                    default:
                        alert_null = "The name item cannot be empty!";
                        break;
                }
                tools.HtmEnd(alert_null, 1, "");
                return;
            }
            else if (Forms_Table.Text == "")
            {
                alert_null = "";
                switch (lang)
                {
                    case "zh":
                        alert_null = "資料表名稱不可為空！";
                        break;
                    case "vi":
                        alert_null = "Tên bảng dữ liệu không được để trống!";
                        break;
                    default:
                        alert_null = "The table name cannot be empty!";
                        break;
                }
                tools.HtmEnd(alert_null, 1, "");
                return;
            }

            if (CheckRepeat(Forms_Name.Text, 1))
            {
                alert_null = "";
                switch (lang)
                {
                    case "zh":
                        alert_null = "單別已重複！";
                        break;
                    case "vi":
                        alert_null = "Tên danh mục đã tồn tại!";
                        break;
                    default:
                        alert_null = "Single entries have been duplicated!";
                        break;
                }
                tools.HtmEnd(alert_null, 1, "");
                return;
            }

            if (CheckRepeat(Forms_Table.Text, 2))
            {
                alert_null = "";
                switch (lang)
                {
                    case "zh":
                        alert_null = "資料表名稱已重複！";
                        break;
                    case "vi":
                        alert_null = "Tên bảng dữ liệu đã tồn tại!";
                        break;
                    default:
                        alert_null = "The table name is duplicated!";
                        break;
                }
                tools.HtmEnd(alert_null, 1, "");
                return;
            }

            //新增表單 - Insert to dk_Forms
            string d1_sql = "";
            d1_sql = @"
        INSERT INTO dk_Forms
            (Forms_Name
            ,Forms_Table
            ,Forms_Cat1
            ,Forms_Cat2
            ,Forms_Subject
            ,Forms_NoSubject
            ,Forms_Importance
            ,Forms_PermOn
            ,Forms_CreateDate
            ,Forms_Update_User
            ,Forms_UpdateDate)
        VALUES
            (@Forms_Name
            ,@Forms_Table
            ,@Forms_Cat1
            ,@Forms_Cat2
            ,@Forms_Subject
            ,@Forms_NoSubject
            ,@Forms_Importance
            ,@Forms_PermOn
            ,@Forms_CreateDate
            ,@Forms_Update_User
            ,@Forms_UpdateDate)";

            DB_Action d1 = new DB_Action();
            d1.SQL_command = d1_sql;
            d1.Paramet_cm.Clear();
            d1.Paramet_cm.Add("@Forms_Name", Forms_Name.Text);
            d1.Paramet_cm.Add("@Forms_Table", Forms_Table.Text);
            d1.Paramet_cm.Add("@Forms_Cat1", Category1.SelectedValue.ToString());
            d1.Paramet_cm.Add("@Forms_Cat2", Category2.SelectedValue.ToString());
            d1.Paramet_cm.Add("@Forms_Subject", "");
            d1.Paramet_cm.Add("@Forms_NoSubject", "0");
            d1.Paramet_cm.Add("@Forms_Importance", "2");
            d1.Paramet_cm.Add("@Forms_PermOn", (PermOn.Checked) ? "1" : "0");
            d1.Paramet_cm.Add("@Forms_CreateDate", time_st.Now_st());
            d1.Paramet_cm.Add("@Forms_Update_User", setCookies.GetFromCookie("LoginUser", "Account"));
            d1.Paramet_cm.Add("@Forms_UpdateDate", time_st.Now_st());
            //d1.DB_dr = d1.DataReaderDB_parameters(d1.SQL_command, d1.Paramet_cm);
            string formId = d1.DataReaderUpdateAction_Parameter(d1.SQL_command, d1.Paramet_cm, 1);


            //新增目錄 -- Insert into dk_Menu
            string parentId = Category2.SelectedValue.ToString();
            string d2_sql = "";
            d2_sql = @"
        INSERT INTO dk_Menu 
            (Menu_ParentId
            ,Menu_Name
            ,Menu_Path
            ,Menu_Ord
            ,Menu_IsWork
            ,Menu_Group
            ,Menu_Action
            ,Menu_Icon
            ,Menu_Lang
            ,Menu_CreateDate
            ,Menu_Update_User
            ,Menu_UpdateDate
            ,Menu_AuditingTitle)
        VALUES
            (@Menu_ParentId
            ,@Menu_Name
            ,@Menu_Path
            ,@Menu_Ord
            ,@Menu_IsWork
            ,@Menu_Group
            ,@Menu_Action
            ,@Menu_Icon
            ,@Menu_Lang
            ,@Menu_CreateDate
            ,@Menu_Update_User
            ,@Menu_UpdateDate
            ,@Menu_AuditingTitle)";

            DB_Action d2 = new DB_Action();
            d2.SQL_command = d2_sql;
            d2.Paramet_cm.Clear();
            d2.Paramet_cm.Add("@Menu_ParentId", parentId);
            d2.Paramet_cm.Add("@Menu_Name", Forms_Name.Text);
            d2.Paramet_cm.Add("@Menu_Path", "Requisitions.aspx?form=" + Forms_Table.Text);
            d2.Paramet_cm.Add("@Menu_Ord", GetLastOrd(parentId));
            d2.Paramet_cm.Add("@Menu_IsWork", "1");
            d2.Paramet_cm.Add("@Menu_Group", "");
            d2.Paramet_cm.Add("@Menu_Action", "Search,Add,Edit,Del");
            d2.Paramet_cm.Add("@Menu_Icon", "list.png");
            d2.Paramet_cm.Add("@Menu_Lang", "");
            d2.Paramet_cm.Add("@Menu_CreateDate", time_st.Now_st());
            d2.Paramet_cm.Add("@Menu_Update_User", setCookies.GetFromCookie("LoginUser", "Account"));
            d2.Paramet_cm.Add("@Menu_UpdateDate", time_st.Now_st());
            d2.Paramet_cm.Add("@Menu_AuditingTitle", Forms_Table.Text);

            //d2.DB_dr = d2.DataReaderDB_parameters(d2.SQL_command, d2.Paramet_cm);
            string MenuId = d2.DataReaderUpdateAction_Parameter(d2.SQL_command, d2.Paramet_cm, 1);//回傳MenuId

            // Write json language
            try
            {
                string key = Forms_Table.Text.Trim();

                // Map ngôn ngữ với giá trị
                Dictionary<string, string> languageValues = new Dictionary<string, string>
                {
                    { "zh", Forms_Name.Text.Trim() },
                    { "en", FName_en.Text.Trim() },
                    { "vi", FName_vi.Text.Trim() }
                };

                foreach (var lan in languageValues)
                {
                    string filePath = Server.MapPath($"~/locales/{lan.Key}/WUC_LeftMenu.json");
                    UpdateJsonFile(filePath, key, lan.Value);
                }

                //Response.Write("Lưu thành công!");
            }
            catch (Exception ex)
            {
                Response.Write("Lỗi: " + ex.Message);
            }


            //判斷是否預設新增權限
            if (PermOn.Checked)
            {
                //預設群組權限
                string d3_sql = "SELECT PermGroup_Title FROM dk_PermGroup";

                DB_Action d3 = new DB_Action();
                d3.SQL_command = d3_sql;
                d3.Paramet_cm.Clear();
                d3.DB_dr = d3.DataReaderDB_parameters(d3.SQL_command, d3.Paramet_cm);
                while (d3.DB_dr.Read())
                {
                    string PermGroup_Title = d3.DB_dr["PermGroup_Title"].ToString();

                    string d4_sql = "";
                    DB_Action d4 = new DB_Action();
                    d4.Paramet_cm.Clear();
                    d4.Paramet_cm.Add("@Permissions_Title", PermGroup_Title);
                    d4.Paramet_cm.Add("@Permissions_Cat", "1");
                    d4.Paramet_cm.Add("@Permissions_MenuId", MenuId);
                    d4.Paramet_cm.Add("@Permissions_Search", "1");
                    d4.Paramet_cm.Add("@Permissions_Add", "1");
                    d4.Paramet_cm.Add("@Permissions_Edit", "1");
                    d4.Paramet_cm.Add("@Permissions_Del", "1");
                    d4.Paramet_cm.Add("@Permissions_Table", "0");

                    d4_sql = @"
                INSERT INTO dk_Permissions
                    (Permissions_Title
                    ,Permissions_Cat
                    ,Permissions_MenuId
                    ,Permissions_Search
                    ,Permissions_Add
                    ,Permissions_Edit
                    ,Permissions_Del
                    ,Permissions_Table)
                VALUES
                    (@Permissions_Title
                    ,@Permissions_Cat
                    ,@Permissions_MenuId
                    ,@Permissions_Search
                    ,@Permissions_Add
                    ,@Permissions_Edit
                    ,@Permissions_Del
                    ,@Permissions_Table)";

                    d4.SQL_command = d4_sql;
                    d4.DB_dr = d4.DataReaderDB_parameters(d4.SQL_command, d4.Paramet_cm);
                }
                d3.DataReader_Dispose();


                //預設使用者權限
                string d5_sql = "SELECT USR001 FROM BASUSR";

                DB_Action d5 = new DB_Action();
                d5.SQL_command = d5_sql;
                d5.Paramet_cm.Clear();
                d5.DB_dr = d5.DataReaderDB_parameters(d5.SQL_command, d5.Paramet_cm);
                while (d5.DB_dr.Read())
                {
                    string USR001 = d5.DB_dr["USR001"].ToString();

                    string d6_sql = "";
                    DB_Action d6 = new DB_Action();
                    d6.Paramet_cm.Clear();
                    d6.Paramet_cm.Add("@Permissions_Title", USR001);
                    d6.Paramet_cm.Add("@Permissions_Cat", "2");
                    d6.Paramet_cm.Add("@Permissions_MenuId", MenuId);
                    d6.Paramet_cm.Add("@Permissions_Search", "1");
                    d6.Paramet_cm.Add("@Permissions_Add", "1");
                    d6.Paramet_cm.Add("@Permissions_Edit", "1");
                    d6.Paramet_cm.Add("@Permissions_Del", "1");
                    d6.Paramet_cm.Add("@Permissions_Table", "0");

                    d6_sql = @"
                INSERT INTO dk_Permissions
                    (Permissions_Title
                    ,Permissions_Cat
                    ,Permissions_MenuId
                    ,Permissions_Search
                    ,Permissions_Add
                    ,Permissions_Edit
                    ,Permissions_Del
                    ,Permissions_Table)
                VALUES
                    (@Permissions_Title
                    ,@Permissions_Cat
                    ,@Permissions_MenuId
                    ,@Permissions_Search
                    ,@Permissions_Add
                    ,@Permissions_Edit
                    ,@Permissions_Del
                    ,@Permissions_Table)";

                    d6.SQL_command = d6_sql;
                    d6.DB_dr = d6.DataReaderDB_parameters(d6.SQL_command, d6.Paramet_cm);
                }
                d5.DataReader_Dispose();
            }

            alert_null = "";
            switch (lang)
            {
                case "zh":
                    alert_null = "新增成功！";
                    break;
                case "vi":
                    alert_null = "Thêm thành công!";
                    break;
                default:
                    alert_null = "Added successfully!";
                    break;
            }

            tools.HtmEnd(alert_null, 2, "TemplateFields.aspx?id=" + formId);
        }
        catch (Exception ex)
        {
            tools.HtmEnd(ex.Message.ToString(), 2, "TemplateFields_List.aspx");
            throw;
        }

    }

    private void UpdateJsonFile(string filePath, string key, string value)
    {
        string jsonContent = File.ReadAllText(filePath);
        JObject jsonObject = JObject.Parse(jsonContent);
        jsonObject[key] = value;
        string updatedJson = JsonConvert.SerializeObject(jsonObject, Formatting.Indented);
        File.WriteAllText(filePath, updatedJson);
    }


    /// <summary>
    /// 檢查[單別/資料表]是否重複
    /// </summary>
    /// <param name="name">名稱</param>
    /// <param name="type">1:單別 2:資料表</param>
    public bool CheckRepeat(string name, int type)
        {
            string d1_sql = "";
            bool isRepeat = false;
            if (type == 1)
            {
                d1_sql = @"
                SELECT COUNT(*)Count FROM dk_Forms
                WHERE 
                Forms_Name = @name";
            }
            else if (type == 2)
            {
                d1_sql = @"
                SELECT COUNT(*)Count FROM dk_Forms
                WHERE 
                Forms_Table = @name";
            }

            DB_Action d1 = new DB_Action();
            d1.SQL_command = d1_sql;
            d1.Paramet_cm.Clear();
            d1.Paramet_cm.Add("@name", name);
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
        /// 取得[目錄]最後一筆排序
        /// </summary>
        /// <param name="parentId">父節點</param>
        public string GetLastOrd(string parentId)
        {
            int lastOrder = 0;
            string d1_sql = "";
            d1_sql = @"SELECT TOP(1)Menu_Ord FROM dk_Menu WHERE Menu_ParentId = @parentId ORDER BY Menu_Ord DESC";

            DB_Action d1 = new DB_Action();
            d1.SQL_command = d1_sql;
            d1.Paramet_cm.Clear();
            d1.Paramet_cm.Add("@parentId", parentId);
            d1.DB_dr = d1.DataReaderDB_parameters(d1.SQL_command, d1.Paramet_cm);
            while (d1.DB_dr.Read())
            {
                lastOrder = Convert.ToInt16(d1.DB_dr["Menu_Ord"].ToString());
            }
            d1.DataReader_Dispose();
            return (lastOrder + 1).ToString();
        }
    }
