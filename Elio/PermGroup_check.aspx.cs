using Newtonsoft.Json.Linq;
using Org.BouncyCastle.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class PermGroup_check : System.Web.UI.Page
{

    tool tools = new tool();
    string id = "";


    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            if (Request["id"] != null)
            {
                // Edit mode
                id = tools.injection(Request["id"].ToString(), "", 0, "", 0, 1, 1);
                GroupTitle.Enabled = false; // disable editing group title
                Load_MenuGroup(id);
            }
            else
            {
                // Add new mode
                Load_MenuGroup("");
            }
        }
    }

    #region Class DTO
    public class MenuData
    {
        public string MenuId { get; set; }
        public string MenuName { get; set; }
        public string MenuAction { get; set; }
        public bool HasChild { get; set; }
        public List<MenuData> MenuChild { get; set; }

        // Các biến quyền
        public bool Search { get; set; }
        public bool Add { get; set; }
        public bool Edit { get; set; }
        public bool Del { get; set; }
        public bool Table { get; set; }
        public bool Review { get; set; }
        public bool Upload { get; set; }
        public bool Download { get; set; }

        public MenuData() { MenuChild = new List<MenuData>(); }
    }


    #endregion


    // Get permission of group (Cat = 1)
    private static void FillGroupPermissions(MenuData item, string groupTitle)
    {
        if (string.IsNullOrEmpty(groupTitle)) return;

        string sql = @"SELECT Permissions_Search, Permissions_Add, Permissions_Edit, Permissions_Del, 
                          Permissions_Table, Permissions_Review, Permissions_Upload, Permissions_Download 
                   FROM dk_Permissions 
                   WHERE Permissions_Title = @Title AND Permissions_MenuId = @MenuId AND Permissions_Cat = 1";

        DB_Action db = new DB_Action();
        db.Paramet_cm.Add("@Title", groupTitle);
        db.Paramet_cm.Add("@MenuId", item.MenuId);
        db.DB_dr = db.DataReaderDB_parameters(sql, db.Paramet_cm);

        if (db.DB_dr.Read())
        {
            item.Search = db.DB_dr["Permissions_Search"].ToString() == "1";
            item.Add = db.DB_dr["Permissions_Add"].ToString() == "1";
            item.Edit = db.DB_dr["Permissions_Edit"].ToString() == "1";
            item.Del = db.DB_dr["Permissions_Del"].ToString() == "1";
            item.Table = db.DB_dr["Permissions_Table"].ToString() == "1";
            item.Review = db.DB_dr["Permissions_Review"]?.ToString() == "1";
            item.Upload = db.DB_dr["Permissions_Upload"]?.ToString() == "1";
            item.Download = db.DB_dr["Permissions_Download"]?.ToString() == "1";
        }
        db.DataReader_Dispose();
    }


    [WebMethod]
    public static List<MenuData> GetGroupPermissionsData(string groupId)
    {
        List<MenuData> result = new List<MenuData>();
        string groupTitle = "";

        try
        {
            // 1. Tìm GroupTitle từ groupId (Vì bảng dk_Permissions lưu quyền theo Tên nhóm ở cột Permissions_Title)
            if (!string.IsNullOrEmpty(groupId))
            {
                string sqlFindTitle = "SELECT PermGroup_Title FROM dk_PermGroup WHERE PermGroup_id = @Gid";
                DB_Action dbFind = new DB_Action();
                dbFind.Paramet_cm.Add("@Gid", groupId);
                dbFind.DB_dr = dbFind.DataReaderDB_parameters(sqlFindTitle, dbFind.Paramet_cm);
                if (dbFind.DB_dr.Read())
                {
                    groupTitle = dbFind.DB_dr["PermGroup_Title"].ToString();
                }
                dbFind.DataReader_Dispose();
            }

            // 2. Lấy danh sách Menu cấp cha (ParentId = 0)
            string menuSql = "SELECT Menu_id, Menu_Name, Menu_Action FROM dk_Menu WHERE Menu_ParentId = 0 ORDER BY Menu_Ord";
            DB_Action dbMenu = new DB_Action();
            dbMenu.DB_dr = dbMenu.DataReaderDB_parameters(menuSql, dbMenu.Paramet_cm);

            while (dbMenu.DB_dr.Read())
            {
                MenuData parent = new MenuData
                {
                    MenuId = dbMenu.DB_dr["Menu_id"].ToString(),
                    MenuName = dbMenu.DB_dr["Menu_Name"].ToString(),
                    MenuAction = dbMenu.DB_dr["Menu_Action"]?.ToString()
                };

                // 3. Gọi hàm đệ quy để tìm các con và nạp quyền nhóm
                LoadGroupSubMenuData(parent, groupTitle);

                result.Add(parent);
            }
            dbMenu.DataReader_Dispose();
        }
        catch (Exception ex)
        {
            // Log lỗi nếu cần
        }

        return result;
    }

    // Load menu
    private static void LoadGroupSubMenuData(MenuData parent, string groupTitle)
    {
        string sql = "SELECT Menu_id, Menu_Name, Menu_Action FROM dk_Menu WHERE Menu_ParentId = @Pid ORDER BY Menu_Ord";
        DB_Action db = new DB_Action();
        db.Paramet_cm.Add("@Pid", parent.MenuId);
        db.DB_dr = db.DataReaderDB_parameters(sql, db.Paramet_cm);

        while (db.DB_dr.Read())
        {
            MenuData child = new MenuData
            {
                MenuId = db.DB_dr["Menu_id"].ToString(),
                MenuName = db.DB_dr["Menu_Name"].ToString(),
                MenuAction = db.DB_dr["Menu_Action"]?.ToString()
            };

            parent.HasChild = true;

            // Nếu là menu có action (checkbox) -> Nạp quyền Cat=1
            if (!string.IsNullOrEmpty(child.MenuAction))
            {
                FillGroupPermissions(child, groupTitle);
            }

            // Đệ quy sâu hơn
            LoadGroupSubMenuData(child, groupTitle);
            parent.MenuChild.Add(child);
        }
        db.DataReader_Dispose();

        // Trường hợp Menu cha không có con nhưng chính nó có action
        if (!parent.HasChild && !string.IsNullOrEmpty(parent.MenuAction))
        {
            FillGroupPermissions(parent, groupTitle);
        }
    }


    /// <summary>
    /// 載入[群組基本資訊] - Đã lược bỏ phần build HTML Menu
    /// </summary>
    public void Load_MenuGroup(string groupId)
    {
        try
        {
            string title = "";
            string isWork = "1"; // Mặc định là cho phép hoạt động
            string str_isWork = "";

            if (!string.IsNullOrEmpty(groupId))
            {
                // Lấy thông tin nhóm từ Database
                string sql = "SELECT PermGroup_Title, PermGroup_IsWork FROM dk_PermGroup WHERE PermGroup_id = @Gid";
                DB_Action db = new DB_Action();
                db.Paramet_cm.Add("@Gid", groupId);
                db.DB_dr = db.DataReaderDB_parameters(sql, db.Paramet_cm);
                if (db.DB_dr.Read())
                {
                    title = db.DB_dr["PermGroup_Title"].ToString();
                    isWork = db.DB_dr["PermGroup_IsWork"].ToString();
                }
                db.DataReader_Dispose();

                GroupId.Text = groupId;
                GroupTitle.Text = title;
            }

            // Vẽ nút gạt Switch IsWork (Giữ nguyên phong cách của trang mẫu)
            string @checked = (isWork == "1") ? "checked" : "";
            str_isWork = "<input class=\"form-check-input ms-1\" type=\"checkbox\" role=\"switch\" id=\"IsWork\" name=\"IsWork\" " + @checked + " />";
            Lit_IsWork.Text = str_isWork;

            // LƯU Ý: Toàn bộ phần code SQL lấy Menu và cộng chuỗi d1_st cũ bạn hãy XÓA HẾT 
            // vì phần đó đã có WebMethod GetGroupPermissionsData đảm nhận rồi.
        }
        catch (Exception e)
        {
            throw e;
        }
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



    [WebMethod]
    public static string Save(Dictionary<string, object> postData)
    {
        string account = ""; // Get account from cookie
        HttpCookie loginCookie = HttpContext.Current.Request.Cookies["LoginUser"];


        if (loginCookie != null && !string.IsNullOrEmpty(loginCookie.Values["Account"]))
        {
            // Framework đã tự động URL-decode giá trị trong collection .Values
            account = loginCookie.Values["Account"];
        }

        Now_date time_st = new Now_date();
        try
        {
            // 1. GEt data from postData
            string title = postData.ContainsKey("title") ? postData["title"].ToString() : "";
            string isWork = (postData.ContainsKey("isWork") && postData["isWork"].ToString().ToLower() == "true") ? "1" : "0";

            // Chuyển mảng quyền chi tiết từ JSON sang JArray
            // Converting a detailed permission array from JSON to JArray
            var jsonData = new JavaScriptSerializer().Serialize(postData["detail"]);
            JArray arrayData = JArray.Parse(jsonData);

            // 2. Check for duplicate group title
            if (!CheckRepeat(title))
            {
                // A. Add new group into dk_PermGroup
                string sqlGrp = @"INSERT INTO dk_PermGroup (PermGroup_Title, PermGroup_IsWork, PermGroup_CreateDate, PermGroup_Update_User, PermGroup_UpdateDate)
                              VALUES (@Title, @IsWork, @Date, @User, @Date)";

                DB_Action dbGrp = new DB_Action();
                dbGrp.Paramet_cm.Add("@Title", title);
                dbGrp.Paramet_cm.Add("@IsWork", isWork);
                dbGrp.Paramet_cm.Add("@User", account); 
                dbGrp.Paramet_cm.Add("@Date", time_st.Now_st());
                dbGrp.DataReaderDB_parameters(sqlGrp, dbGrp.Paramet_cm);

                // B. Insert permissions (Cat = 1)
                InsertPermissions(arrayData, title);

                return "新增成功";
            }
            else
            {
                return "群組名稱已重複";
            }
        }
        catch (Exception e) { return e.Message; }
    }

    [WebMethod]
    public static string Update(Dictionary<string, object> postData)
    {
        Now_date time_st = new Now_date();
        try
        {
            // 1. Get data from postData
            string id = postData.ContainsKey("id") ? postData["id"].ToString() : "";
            string title = postData.ContainsKey("title") ? postData["title"].ToString() : "";
            string isWork = (postData.ContainsKey("isWork") && postData["isWork"].ToString().ToLower() == "true") ? "1" : "0";

            var jsonData = new JavaScriptSerializer().Serialize(postData["detail"]);
            JArray arrayData = JArray.Parse(jsonData);

            // 2. Update group info (IsWork, UpdateDate)
            string sqlUpdateGrp = @"UPDATE dk_PermGroup SET PermGroup_IsWork = @IsWork, 
                                       PermGroup_Update_User = @User, PermGroup_UpdateDate = @Date 
                                WHERE PermGroup_id = @Id";

            DB_Action dbUp = new DB_Action();
            dbUp.Paramet_cm.Add("@Id", id);
            dbUp.Paramet_cm.Add("@IsWork", isWork);
            dbUp.Paramet_cm.Add("@User", "admin");
            dbUp.Paramet_cm.Add("@Date", time_st.Now_st());
            dbUp.DataReaderDB_parameters(sqlUpdateGrp, dbUp.Paramet_cm);

            // 3. Delete existing permissions (Cat = 1) for this group and re-insert
            string sqlDelete = "DELETE dk_Permissions WHERE Permissions_Title = @Title AND Permissions_Cat = 1";
            DB_Action dbDel = new DB_Action();
            dbDel.Paramet_cm.Add("@Title", title);
            dbDel.DataReaderDB_parameters(sqlDelete, dbDel.Paramet_cm);

            InsertPermissions(arrayData, title);

            return "更新成功";
        }
        catch (Exception e) { return e.Message; }
    }

    // Insert permissions into dk_Permissions
    private static void InsertPermissions(JArray arrayData, string title)
    {
        foreach (var row in arrayData)
        {
            string menuId = row["menuId"].ToString();

            string sqlIns = @"INSERT INTO dk_Permissions (Permissions_Title, Permissions_Cat, Permissions_MenuId, 
                                                      Permissions_Search, Permissions_Add, Permissions_Edit, Permissions_Del, 
                                                      Permissions_Table, Permissions_Review, Permissions_Upload, Permissions_Download)
                          VALUES (@Title, 1, @MenuId, @S, @A, @E, @D, @T, @R, @U, @Dl)";

            DB_Action db = new DB_Action();
            db.Paramet_cm.Add("@Title", title);
            db.Paramet_cm.Add("@MenuId", menuId);
            db.Paramet_cm.Add("@S", row["search"]?.ToString() ?? "0");
            db.Paramet_cm.Add("@A", row["add"]?.ToString() ?? "0");
            db.Paramet_cm.Add("@E", row["edit"]?.ToString() ?? "0");
            db.Paramet_cm.Add("@D", row["del"]?.ToString() ?? "0");
            db.Paramet_cm.Add("@T", row["table"]?.ToString() ?? "0");
            db.Paramet_cm.Add("@R", row["review"]?.ToString() ?? "0");
            db.Paramet_cm.Add("@U", row["upload"]?.ToString() ?? "0");
            db.Paramet_cm.Add("@Dl", row["download"]?.ToString() ?? "0");

            db.DataReaderDB_parameters(sqlIns, db.Paramet_cm);
        }
    }



}