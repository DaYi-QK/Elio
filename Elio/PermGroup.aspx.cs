using Newtonsoft.Json.Linq;
//using OlympusProject.App_Code;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;


    public partial class PermGroup : System.Web.UI.Page
    {
        tool tools = new tool();
        string id = "";
        List<MenuClass> menuList = new List<MenuClass>();
        List<MenuClass> menuList1 = new List<MenuClass>();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
            if (Request["id"] != null)
            {
                id = tools.injection(Request["id"].ToString(), "", 0, "", 0, 1, 1);
                GroupTitle.Enabled = false;
                Load_MenuGroup(id);
            }
            else
            {
                Load_MenuGroup("");
            }
            }
        }


        /// <summary>
        /// 載入[群組權限]內容
        /// </summary>
        /// <param name="groupId">群組id</param>
        public void Load_MenuGroup(string groupId)
        {
            try
            {
                string title = "";
                string isWork = "";
                string str_isWork = "";
                if (groupId != "")
                {
                    //修改狀態
                    string title_sql = @"
                    SELECT PermGroup_Title,PermGroup_IsWork FROM dk_PermGroup
                    WHERE PermGroup_id = @PermGroup_id";

                    DB_Action t = new DB_Action();
                    t.SQL_command = title_sql;
                    t.Paramet_cm.Clear();
                    t.Paramet_cm.Add("@PermGroup_id", groupId);
                    t.DB_dr = t.DataReaderDB_parameters(t.SQL_command, t.Paramet_cm);
                    while (t.DB_dr.Read())
                    {
                        title = t.DB_dr["PermGroup_Title"].ToString();
                        isWork = t.DB_dr["PermGroup_IsWork"].ToString();
                    }
                    t.DataReader_Dispose();
                    GroupId.Text = groupId;
                    GroupTitle.Text = title;
                    if (isWork == "0")
                    {
                        str_isWork = "<input class=\"form-check-input ms-1\" type=\"checkbox\" role=\"switch\" id=\"IsWork\" name=\"IsWork\" />";
                    }
                    else
                    {
                        str_isWork = "<input class=\"form-check-input ms-1\" type=\"checkbox\" role=\"switch\" id=\"IsWork\" name=\"IsWork\" checked />";
                    }
                }
                else
                {
                    str_isWork = "<input class=\"form-check-input ms-1\" type=\"checkbox\" role=\"switch\" id=\"IsWork\" name=\"IsWork\" checked />";
                }
                Lit_IsWork.Text = str_isWork;

                string d1_sql = "";
                d1_sql = @"
                SELECT Menu_id,Menu_Name,Menu_Path,Menu_Icon FROM dk_Menu
                WHERE Menu_ParentId = 0
                ORDER BY Menu_Ord";

                string d1_st = "";

                menuList.Clear();

                DB_Action d1 = new DB_Action();
                d1.SQL_command = d1_sql;
                d1.Paramet_cm.Clear();
                d1.DB_dr = d1.DataReaderDB_parameters(d1.SQL_command, d1.Paramet_cm);
                while (d1.DB_dr.Read())
                {
                    //第0階
                    MenuClass menu = new MenuClass();
                    menu.id = d1.DB_dr["Menu_id"].ToString();
                    menu.name = d1.DB_dr["Menu_Name"].ToString();

                    menuList.Add(menu);
                }
                d1.DataReader_Dispose();

                string d2_sql = "";
                d2_sql = @"
                SELECT Menu_id,Menu_Name,Menu_Action FROM dk_Menu
                WHERE Menu_ParentId = @id
                ORDER BY Menu_Ord";


                for (int i = 0; i < menuList.Count; i++)
                {
                    string id = menuList[i].id;
                    string name = menuList[i].name;
                    string action = menuList[i].action;

                    d1_st += "<div class=\"card-header rounded-0 custom-card text-center\">";
                    d1_st += "<label for=\"\">" + name + "</label>";
                    d1_st += "</div>";

                    menuList1.Clear();

                    DB_Action d2 = new DB_Action();
                    d2.SQL_command = d2_sql;
                    d2.Paramet_cm.Clear();
                    d2.Paramet_cm.Add("@id", id);
                    d2.DB_dr = d2.DataReaderDB_parameters(d2.SQL_command, d2.Paramet_cm);
                    while (d2.DB_dr.Read())
                    {
                        //第1階
                        MenuClass menu = new MenuClass();
                        menu.id = d2.DB_dr["Menu_id"].ToString();
                        menu.name = d2.DB_dr["Menu_Name"].ToString();
                        menu.action = d2.DB_dr["Menu_Action"].ToString();

                        menuList1.Add(menu);

                    }
                    d2.DataReader_Dispose();

                    for (int o = 0; o < menuList1.Count; o++)
                    {
                        string id1 = menuList1[o].id;
                        string name1 = menuList1[o].name;
                        string action1 = menuList1[o].action;

                        if (action1 == null || action1 == "")
                        {
                            //無action 檢查是否還有下一層
                            d1_st += "<div class=\"card-header rounded-0 custom-card p-0\">";
                            d1_st += "<div class=\"cardTab\">";
                            d1_st += "<span class=\"cardTab_Text\">";
                            d1_st += "<label for=\"\">" + name1 + "</label>";
                            d1_st += "</span>";
                            d1_st += "</div>";
                            d1_st += "</div>";

                            d1_st += Load_MenuChild(id1, title);
                        }
                        else
                        {
                            string searchCheck = "";
                            string addCheck = "";
                            string editCheck = "";
                            string delCheck = "";
                            string tableCheck = "";
                            string reviewCheck = "";


                        //有action
                        if (title != "")
                            {
                                //修改狀態帶入值
                                string permissions_sql = @"
                                SELECT Permissions_Search,Permissions_Add,Permissions_Edit,Permissions_Del,Permissions_Table, Permissions_Review FROM dk_Permissions
                                WHERE Permissions_Title = @Permissions_Title AND Permissions_MenuId = @Permissions_MenuId AND Permissions_Cat = 1";

                                DB_Action permissions = new DB_Action();
                                permissions.SQL_command = permissions_sql;
                                permissions.Paramet_cm.Clear();
                                permissions.Paramet_cm.Add("@Permissions_Title", title);
                                permissions.Paramet_cm.Add("@Permissions_MenuId", id1);
                                permissions.DB_dr = permissions.DataReaderDB_parameters(permissions.SQL_command, permissions.Paramet_cm);
                                while (permissions.DB_dr.Read())
                                {
                                    searchCheck = permissions.DB_dr["Permissions_Search"].ToString();
                                    addCheck = permissions.DB_dr["Permissions_Add"].ToString();
                                    editCheck = permissions.DB_dr["Permissions_Edit"].ToString();
                                    delCheck = permissions.DB_dr["Permissions_Del"].ToString();
                                    tableCheck = permissions.DB_dr["Permissions_Table"].ToString();
                                    reviewCheck = permissions.DB_dr["Permissions_Review"].ToString();


                                if (searchCheck == "1")
                                        searchCheck = "checked";
                                    if (addCheck == "1")
                                        addCheck = "checked";
                                    if (editCheck == "1")
                                        editCheck = "checked";
                                    if (delCheck == "1")
                                        delCheck = "checked";
                                    if (tableCheck == "1")
                                        tableCheck = "checked";
                                if (reviewCheck == "1")
                                    reviewCheck = "checked";
                            }
                                permissions.DataReader_Dispose();
                            }

                            d1_st += "<div class=\"groupCheck\" id=\"" + id1 + "\">";
                            d1_st += "<label for=\"\">" + name1 + "</label>";
                            string[] str = action1.Split(',');
                            for (int k = 0; k < str.Length; k++)
                            {
                                string item = str[k].ToString();

                                switch (item)
                                {
                                    case "Search":
                                        d1_st += "<div class=\"form-check form-check-inline\">";
                                        d1_st += "<input class=\"form-check-input actionCheck\" type=\"checkbox\" id=\"Search_" + id1 + "\" value=\"Search_" + id + "\" " + searchCheck + ">";
                                        d1_st += "<label class=\"form-check-label\" for=\"Search_" + id1 + "\">瀏覽</label>";
                                        d1_st += "</div>";
                                        break;
                                    case "Add":
                                        d1_st += "<div class=\"form-check form-check-inline\">";
                                        d1_st += "<input class=\"form-check-input actionCheck\" type=\"checkbox\" id=\"Add_" + id1 + "\" value=\"Add_" + id + "\" " + addCheck + ">";
                                        d1_st += "<label class=\"form-check-label\" for=\"Add_" + id1 + "\">新增</label>";
                                        d1_st += "</div>";
                                        break;
                                    case "Edit":
                                        d1_st += "<div class=\"form-check form-check-inline\">";
                                        d1_st += "<input class=\"form-check-input actionCheck\" type=\"checkbox\" id=\"Edit_" + id1 + "\" value=\"Edit_" + id + "\" " + editCheck + ">";
                                        d1_st += "<label class=\"form-check-label\" for=\"Edit_" + id1 + "\">修改</label>";
                                        d1_st += "</div>";
                                        break;
                                    case "Del":
                                        d1_st += "<div class=\"form-check form-check-inline\">";
                                        d1_st += "<input class=\"form-check-input actionCheck\" type=\"checkbox\" id=\"Del_" + id1 + "\" value=\"Del_" + id + "\" " + delCheck + ">";
                                        d1_st += "<label class=\"form-check-label\" for=\"Del_" + id1 + "\">刪除</label>";
                                        d1_st += "</div>";
                                        break;
                                    case "Table":
                                        d1_st += "<div class=\"form-check form-check-inline\">";
                                        d1_st += "<input class=\"form-check-input actionCheck\" type=\"checkbox\" id=\"Table_" + id1 + "\" value=\"Table_" + id + "\" " + tableCheck + ">";
                                        d1_st += "<label class=\"form-check-label\" for=\"Table_" + id1 + "\">資料表異動</label>";
                                        d1_st += "</div>";
                                        break;
                                    case "Review":
                                        d1_st += "<div class=\"form-check form-check-inline\">";
                                        d1_st += "<input class=\"form-check-input actionCheck\" type=\"checkbox\" id=\"Review_" + id1 + "\" value=\"Review_" + id + "\" " + reviewCheck + ">";
                                        d1_st += "<label class=\"form-check-label\" for=\"Review_" + id1 + "\">覆核</label>";
                                        d1_st += "</div>";
                                        break;
                                default:
                                        break;
                                }
                            }
                            d1_st += "</div>";
                        }

                    }

                    Lit_PermGroup.Text = d1_st;
                }
            }
            catch (Exception e)
            {
                throw e;
            }
        }


        /// <summary>
        /// 載入[群組權限]子項目
        /// </summary>
        /// <param name="parentId">id</param>
        /// <param name="title">群組名稱</param>
        public string Load_MenuChild(string parentId, string title)
        {
            List<MenuClass> menuList2 = new List<MenuClass>();
            List<MenuClass> menuList3 = new List<MenuClass>();

            string d3_sql = "";
            d3_sql = @"
            SELECT Menu_id,Menu_Name,Menu_Action FROM dk_Menu
            WHERE Menu_ParentId = @id
            ORDER BY Menu_Ord";

            menuList2.Clear();
            string d1_st = "";

            DB_Action d3 = new DB_Action();
            d3.SQL_command = d3_sql;
            d3.Paramet_cm.Clear();
            d3.Paramet_cm.Add("@id", parentId);
            d3.DB_dr = d3.DataReaderDB_parameters(d3.SQL_command, d3.Paramet_cm);
            while (d3.DB_dr.Read())
            {
                MenuClass menu = new MenuClass();
                menu.id = d3.DB_dr["Menu_id"].ToString();
                menu.name = d3.DB_dr["Menu_Name"].ToString();
                menu.action = d3.DB_dr["Menu_Action"].ToString();

                menuList2.Add(menu);
            }
            d3.DataReader_Dispose();

            for (int i = 0; i < menuList2.Count; i++)
            {
                string id = menuList2[i].id;
                string name = menuList2[i].name;
                string action = menuList2[i].action;

                if (action.Length == 0)
                {
                    //無action 檢查是否還有下一層
                    d1_st += "<div class=\"card-header rounded-0 custom-card p-0\">";
                    d1_st += "<div class=\"cardTab\">";
                    d1_st += "<span class=\"cardTab_Text\">";
                    d1_st += "<label for=\"\">" + name + "</label>";
                    d1_st += "</span>";
                    d1_st += "</div>";
                    d1_st += "</div>";
                    d1_st += Load_MenuChild(id, title);
                }
                else
                {
                    string searchCheck = "";
                    string addCheck = "";
                    string editCheck = "";
                    string delCheck = "";
                    string tableCheck = "";
                    string reviewCheck = "";


                //有action
                if (title != "")
                    {
                        //修改狀態帶入值
                        string permissions_sql = @"
                        SELECT Permissions_Search,Permissions_Add,Permissions_Edit,Permissions_Del,Permissions_Table, Permissions_Review FROM dk_Permissions
                        WHERE Permissions_Title = @Permissions_Title AND Permissions_MenuId = @Permissions_MenuId AND Permissions_Cat = 1";

                        DB_Action permissions = new DB_Action();
                        permissions.SQL_command = permissions_sql;
                        permissions.Paramet_cm.Clear();
                        permissions.Paramet_cm.Add("@Permissions_Title", title);
                        permissions.Paramet_cm.Add("@Permissions_MenuId", id);
                        permissions.DB_dr = permissions.DataReaderDB_parameters(permissions.SQL_command, permissions.Paramet_cm);
                        while (permissions.DB_dr.Read())
                        {
                            searchCheck = permissions.DB_dr["Permissions_Search"].ToString();
                            addCheck = permissions.DB_dr["Permissions_Add"].ToString();
                            editCheck = permissions.DB_dr["Permissions_Edit"].ToString();
                            delCheck = permissions.DB_dr["Permissions_Del"].ToString();
                            tableCheck = permissions.DB_dr["Permissions_Table"].ToString();
                            reviewCheck = permissions.DB_dr["Permissions_Review"].ToString();


                        if (searchCheck == "1")
                                searchCheck = "checked";
                            if (addCheck == "1")
                                addCheck = "checked";
                            if (editCheck == "1")
                                editCheck = "checked";
                            if (delCheck == "1")
                                delCheck = "checked";
                            if (tableCheck == "1")
                                tableCheck = "checked";
                            if (reviewCheck == "1")
                                reviewCheck = "checked";
                    }
                        permissions.DataReader_Dispose();
                    }

                    d1_st += "<div class=\"groupCheck\" id=\"" + id + "\">";
                    d1_st += "<label for=\"\">" + name + "</label>";
                    string[] str = action.Split(',');
                    for (int k = 0; k < str.Length; k++)
                    {
                        string item = str[k].ToString();

                        switch (item)
                        {
                            case "Search":
                                d1_st += "<div class=\"form-check form-check-inline\">";
                                d1_st += "<input class=\"form-check-input actionCheck\" type=\"checkbox\" id=\"Search_" + id + "\" value=\"Search_" + id + "\" " + searchCheck + ">";
                                d1_st += "<label class=\"form-check-label\" for=\"Search_" + id + "\">瀏覽</label>";
                                d1_st += "</div>";
                                break;
                            case "Add":
                                d1_st += "<div class=\"form-check form-check-inline\">";
                                d1_st += "<input class=\"form-check-input actionCheck\" type=\"checkbox\" id=\"Add_" + id + "\" value=\"Add_" + id + "\" " + addCheck + ">";
                                d1_st += "<label class=\"form-check-label\" for=\"Add_" + id + "\">新增</label>";
                                d1_st += "</div>";
                                break;
                            case "Edit":
                                d1_st += "<div class=\"form-check form-check-inline\">";
                                d1_st += "<input class=\"form-check-input actionCheck\" type=\"checkbox\" id=\"Edit_" + id + "\" value=\"Edit_" + id + "\" " + editCheck + ">";
                                d1_st += "<label class=\"form-check-label\" for=\"Edit_" + id + "\">修改</label>";
                                d1_st += "</div>";
                                break;
                            case "Del":
                                d1_st += "<div class=\"form-check form-check-inline\">";
                                d1_st += "<input class=\"form-check-input actionCheck\" type=\"checkbox\" id=\"Del_" + id + "\" value=\"Del_" + id + "\" " + delCheck + ">";
                                d1_st += "<label class=\"form-check-label\" for=\"Del_" + id + "\">刪除</label>";
                                d1_st += "</div>";
                                break;
                            case "Table":
                                d1_st += "<div class=\"form-check form-check-inline\">";
                                d1_st += "<input class=\"form-check-input actionCheck\" type=\"checkbox\" id=\"Table_" + id + "\" value=\"Table_" + id + "\" " + tableCheck + ">";
                                d1_st += "<label class=\"form-check-label\" for=\"Table_" + id + "\">資料表異動</label>";
                                d1_st += "</div>";
                                break;
                            case "Review":
                                d1_st += "<div class=\"form-check form-check-inline\">";
                                d1_st += "<input class=\"form-check-input actionCheck\" type=\"checkbox\" id=\"Review_" + id + "\" value=\"Review_" + id + "\" " + reviewCheck + ">";
                                d1_st += "<label class=\"form-check-label\" for=\"Preview_" + id + "\">覆核</label>";
                                d1_st += "</div>";
                                break;
                        default:
                                break;
                        }
                    }
                    d1_st += "</div>";
                }

            }

            return d1_st;
        }


        /// <summary>
        /// 檢查[群組權限名稱]是否重複
        /// </summary>
        /// <param name="title">名稱</param>
        public static bool CheckRepeat(string title)
        {
            string d1_sql = "";
            bool isRepeat = false;

            d1_sql = @"
            SELECT COUNT(*)Count FROM dk_PermGroup
            WHERE 
            PermGroup_Title = @title";

            DB_Action d1 = new DB_Action();
            d1.SQL_command = d1_sql;
            d1.Paramet_cm.Clear();
            d1.Paramet_cm.Add("@title", title);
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
        /// [群組權限]存檔
        /// </summary>
        [WebMethod]
        public static string Save(Dictionary<string, object> postData)
        {
            Now_date time_st = new Now_date(); //系統時間

            try
            {
                string title = postData.ElementAt(1).Value.ToString();
                string isWork = postData.ElementAt(2).Value.ToString();
                var jsonData = new JavaScriptSerializer().Serialize(postData.Values.Last());
                string returnStr = "";

                if (isWork == "True")
                    isWork = "1";
                else if (isWork == "False")
                    isWork = "0";

                //檢查是否重複
                if (!CheckRepeat(title))
                {
                    string d1_sql = "";
                    DB_Action d1 = new DB_Action();
                    d1.Paramet_cm.Clear();
                    d1.Paramet_cm.Add("@PermGroup_Title", title);
                    d1.Paramet_cm.Add("@PermGroup_IsWork", isWork);
                    d1.Paramet_cm.Add("@PermGroup_CreateDate", time_st.Now_st());
                    d1.Paramet_cm.Add("@PermGroup_Update_User", "admin");
                    d1.Paramet_cm.Add("@PermGroup_UpdateDate", time_st.Now_st());
                    d1_sql = @"
                    INSERT INTO dk_PermGroup
                           (PermGroup_Title
                           ,PermGroup_IsWork
                           ,PermGroup_CreateDate
                           ,PermGroup_Update_User
                           ,PermGroup_UpdateDate)
                     VALUES
                           (@PermGroup_Title
                           ,@PermGroup_IsWork
                           ,@PermGroup_CreateDate
                           ,@PermGroup_Update_User
                           ,@PermGroup_UpdateDate)";

                    d1.SQL_command = d1_sql;
                    d1.DB_dr = d1.DataReaderDB_parameters(d1.SQL_command, d1.Paramet_cm);

                    //將JSON轉為JArray
                    JArray arrayData = JArray.Parse(jsonData);

                    for (int i = 0; i < arrayData.Count; i++)
                    {
                        string menuId = arrayData[i]["menuId"].ToString();
                        string search = "0";
                        string add = "0";
                        string edit = "0";
                        string del = "0";
                        string table = "0";
                        string review = "0";


                    if (arrayData[i]["search"] != null)
                            search = arrayData[i]["search"].ToString();
                        if (arrayData[i]["add"] != null)
                            add = arrayData[i]["add"].ToString();
                        if (arrayData[i]["edit"] != null)
                            edit = arrayData[i]["edit"].ToString();
                        if (arrayData[i]["del"] != null)
                            del = arrayData[i]["del"].ToString();
                        if (arrayData[i]["table"] != null)
                            table = arrayData[i]["table"].ToString();
                        if (arrayData[i]["review"] != null)
                            review = arrayData[i]["review"].ToString();

                    string d2_sql = "";
                        DB_Action d2 = new DB_Action();
                        d2.Paramet_cm.Clear();
                        d2.Paramet_cm.Add("@Permissions_Title", title);
                        d2.Paramet_cm.Add("@Permissions_Cat", "1");
                        d2.Paramet_cm.Add("@Permissions_MenuId", menuId);
                        d2.Paramet_cm.Add("@Permissions_Search", search);
                        d2.Paramet_cm.Add("@Permissions_Add", add);
                        d2.Paramet_cm.Add("@Permissions_Edit", edit);
                        d2.Paramet_cm.Add("@Permissions_Del", del);
                        d2.Paramet_cm.Add("@Permissions_Table", table);
                        d2.Paramet_cm.Add("@Permissions_Review", review);


                    d2_sql = @"
                        INSERT INTO dk_Permissions
                            (Permissions_Title
                            ,Permissions_Cat
                            ,Permissions_MenuId
                            ,Permissions_Search
                            ,Permissions_Add
                            ,Permissions_Edit
                            ,Permissions_Del
                            ,Permissions_Table
                            ,Permissions_Review)
                        VALUES
                            (@Permissions_Title
                            ,@Permissions_Cat
                            ,@Permissions_MenuId
                            ,@Permissions_Search
                            ,@Permissions_Add
                            ,@Permissions_Edit
                            ,@Permissions_Del
                            ,@Permissions_Table
                            ,@Permissions_Review)";

                        d2.SQL_command = d2_sql;
                        d2.DB_dr = d2.DataReaderDB_parameters(d2.SQL_command, d2.Paramet_cm);
                    }

                    returnStr = "新增成功";
                }
                else
                {
                    returnStr = "群組名稱已重複";
                }

                return returnStr;
            }
            catch (Exception e)
            {
                return e.Message.ToString();
            }
        }


        /// <summary>
        /// [群組權限]更新
        /// </summary>
        [WebMethod]
        public static string Update(Dictionary<string, object> postData)
        {
            Now_date time_st = new Now_date(); //系統時間

            try
            {
                string id = postData.Values.First().ToString();
                string title = postData.ElementAt(1).Value.ToString();
                string isWork = postData.ElementAt(2).Value.ToString();
                var jsonData = new JavaScriptSerializer().Serialize(postData.Values.Last());
                string returnStr = "";

                if (isWork == "True")
                    isWork = "1";
                else if (isWork == "False")
                    isWork = "0";

                //更新群組啟用狀態
                string update_sql = "";
                DB_Action update = new DB_Action();
                update.Paramet_cm.Clear();
                update.Paramet_cm.Add("@PermGroup_id", id);
                update.Paramet_cm.Add("@PermGroup_IsWork", isWork);
                update.Paramet_cm.Add("@PermGroup_Update_User", "admin");
                update.Paramet_cm.Add("@PermGroup_UpdateDate", time_st.Now_st());
                update_sql = @"
                UPDATE dk_PermGroup SET
                    PermGroup_IsWork = @PermGroup_IsWork
                    ,PermGroup_Update_User = @PermGroup_Update_User
                    ,PermGroup_UpdateDate = @PermGroup_UpdateDate
                WHERE PermGroup_id = @PermGroup_id";

                update.SQL_command = update_sql;
                update.DB_dr = update.DataReaderDB_parameters(update.SQL_command, update.Paramet_cm);

                //先刪除權限設定 再新增
                string delete_sql = "";
                DB_Action delete = new DB_Action();
                delete.Paramet_cm.Clear();
                delete.Paramet_cm.Add("@Permissions_Title", title);
                delete_sql = @"DELETE dk_Permissions WHERE Permissions_Title = @Permissions_Title AND Permissions_Cat = 1";

                delete.SQL_command = delete_sql;
                delete.DB_dr = delete.DataReaderDB_parameters(delete.SQL_command, delete.Paramet_cm);

                //將JSON轉為JArray
                JArray arrayData = JArray.Parse(jsonData);

                for (int i = 0; i < arrayData.Count; i++)
                {
                    string menuId = arrayData[i]["menuId"].ToString();
                    string search = "0";
                    string add = "0";
                    string edit = "0";
                    string del = "0";
                    string table = "0";
                    string review = "0";

                if (arrayData[i]["search"] != null)
                        search = arrayData[i]["search"].ToString();
                    if (arrayData[i]["add"] != null)
                        add = arrayData[i]["add"].ToString();
                    if (arrayData[i]["edit"] != null)
                        edit = arrayData[i]["edit"].ToString();
                    if (arrayData[i]["del"] != null)
                        del = arrayData[i]["del"].ToString();
                    if (arrayData[i]["table"] != null)
                        table = arrayData[i]["table"].ToString();
                    if (arrayData[i]["review"] != null)
                        review = arrayData[i]["review"].ToString();

                string d2_sql = "";
                    DB_Action d2 = new DB_Action();
                    d2.Paramet_cm.Clear();
                    d2.Paramet_cm.Add("@Permissions_Title", title);
                    d2.Paramet_cm.Add("@Permissions_Cat", "1");
                    d2.Paramet_cm.Add("@Permissions_MenuId", menuId);
                    d2.Paramet_cm.Add("@Permissions_Search", search);
                    d2.Paramet_cm.Add("@Permissions_Add", add);
                    d2.Paramet_cm.Add("@Permissions_Edit", edit);
                    d2.Paramet_cm.Add("@Permissions_Del", del);
                    d2.Paramet_cm.Add("@Permissions_Table", table);
                    d2.Paramet_cm.Add("@Permissions_Review", review);

                d2_sql = @"
                    INSERT INTO dk_Permissions
                        (Permissions_Title
                        ,Permissions_Cat
                        ,Permissions_MenuId
                        ,Permissions_Search
                        ,Permissions_Add
                        ,Permissions_Edit
                        ,Permissions_Del
                        ,Permissions_Table
                        ,Permissions_Review)
                    VALUES
                        (@Permissions_Title
                        ,@Permissions_Cat
                        ,@Permissions_MenuId
                        ,@Permissions_Search
                        ,@Permissions_Add
                        ,@Permissions_Edit
                        ,@Permissions_Del
                        ,@Permissions_Table
                        ,@Permissions_Review)";

                    d2.SQL_command = d2_sql;
                    d2.DB_dr = d2.DataReaderDB_parameters(d2.SQL_command, d2.Paramet_cm);
                }

                returnStr = "更新成功";

                return returnStr;
            }
            catch (Exception e)
            {
                return e.Message.ToString();
            }

        }
    }
