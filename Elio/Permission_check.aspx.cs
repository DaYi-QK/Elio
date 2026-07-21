using Newtonsoft.Json.Linq;
using QRCoder;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Permission_check : System.Web.UI.Page
{

    tool tools = new tool();
    Now_date time_st = new Now_date();
    public string id = "";
    List<MenuClass> menuList = new List<MenuClass>();
    List<MenuClass> menuList1 = new List<MenuClass>();

    protected void Page_Load(object sender, EventArgs e)
    {
        
        if (!IsPostBack)
        {
            // 1. Fill Group dropdown
            Load_Group();

            if (Request["id"] != null)
            {
                // Edit mode
                id = tools.injection(Request["id"].ToString(), "", 0, "", 0, 1, 1);

                // Block account & name fields, open password fields
                USR001.Enabled = false;
                USR002.Enabled = false;
                txtpass.Enabled = true;
                txtconfirmpass.Enabled = true;

                // Fill account info
                Load_AccountName(id);
            }
            else
            {
                // Add new mode
                id = "";
                USR001.Enabled = true;
                //USR001.Attributes["placeholder"] = "Nhập tài khoản";
                USR002.Enabled = true;
                //USR002.Attributes["placeholder"] = "Nhập tên người dùng";

                // Hide button Line Auth because dont have id from query string
                btnLineAuth.Visible = false;

                Load_AccountName("");
            }
        }
    }



    /// <summary>
    /// 載入[名稱]
    /// </summary>
    public void Load_AccountName(string account)
    {
        try
        {
            string accName = "";
            string groupId = "";
            string passHash = "";
            //帶入名稱
            string name_sql = @"SELECT USR002,USR350, USR004 FROM BASUSR WHERE USR001 = @USR001";

            DB_Action n = new DB_Action();
            n.SQL_command = name_sql;
            n.Paramet_cm.Clear();
            n.Paramet_cm.Add("@USR001", account);
            n.DB_dr = n.DataReaderDB_parameters(n.SQL_command, n.Paramet_cm);
            while (n.DB_dr.Read())
            {
                accName = n.DB_dr["USR002"]?.ToString();
                groupId = n.DB_dr["USR350"].ToString();
                passHash = n.DB_dr["USR004"]?.ToString();
            }
            n.DataReader_Dispose();
            USR001.Text = account;
            USR002.Text = accName;
            txtpass.Attributes["value"] = passHash;
            txtconfirmpass.Attributes["value"] = passHash;

            //GroupList.Items.FindByValue(group).Selected = true;
            //Load_Permissions(groupId, id);
            //Load_Permissions(groupId, account);

            // --- ĐOẠN CẦN SỬA ĐỂ HIỆN ĐÚNG DROP DOWN ---
            if (!string.IsNullOrEmpty(groupId))
            {
                // Xóa các lựa chọn trước đó để tránh lỗi chọn nhiều cái cùng lúc
                GroupList.ClearSelection();

                // Tìm và chọn giá trị tương ứng trong Dropdown
                ListItem item = GroupList.Items.FindByValue(groupId);
                if (item != null)
                {
                    item.Selected = true;
                }
            }
            // ------------------------------------------

            Load_Link_LineID(account);

        }
        catch (Exception e)
        {
            throw e;
            //throw;   // đừng dùng throw e;
        }
    }


    public void Load_Link_LineID(string account)
    {
        F_Line line = new F_Line();
        line.Load_LineInfo();

        string Link_st = "";
        Link_st = Link_st + "https://access.line.me/oauth2/v2.1/authorize?";
        Link_st = Link_st + "response_type=code&client_id=" + line.LineLogin_ChannelId;
        Link_st = Link_st + "&redirect_uri=" + line.LineLogin_CBAudNameCb;
        Link_st = Link_st + "&state=" + account;
        Link_st = Link_st + "&bot_prompt=normal&scope=profile%20openid%20email";

        txtLineToken.Text = Link_st;

        using (QRCodeGenerator qrGenerator = new QRCodeGenerator())
        using (QRCodeData qrCodeData = qrGenerator.CreateQrCode(Link_st, QRCodeGenerator.ECCLevel.Q))
        using (QRCode qrCode = new QRCode(qrCodeData))
        using (Bitmap qrCodeImage = qrCode.GetGraphic(20))
        using (MemoryStream ms = new MemoryStream())
        {
            qrCodeImage.Save(ms, ImageFormat.Png);
            string base64 = Convert.ToBase64String(ms.ToArray());
            imgLineQR.Src = "data:image/png;base64," + base64;
        }

    }


    /// <summary>
    /// 載入[群組]項目
    /// Load Group for dropdown list
    /// </summary>
    public void Load_Group()
    {
        try
        {
            string d1_sql = "";
            d1_sql += @"SELECT PermGroup_id,PermGroup_Title FROM dk_PermGroup WHERE 1=1 AND PermGroup_IsWork = 1";

            //string d1_st = "";
            DB_Action d1 = new DB_Action();
            d1.SQL_command = d1_sql;
            d1.Paramet_cm.Clear();
            d1.DB_dr = d1.DataReaderDB_parameters(d1.SQL_command, d1.Paramet_cm);
            GroupList.Items.Clear();
            GroupList.Items.Add(new ListItem("請選擇", ""));
            while (d1.DB_dr.Read())
            {
                GroupList.Items.Add(new ListItem(d1.DB_dr["PermGroup_Title"].ToString(), d1.DB_dr["PermGroup_id"].ToString()));
            }
            d1.DataReader_Dispose();
        }
        catch (Exception e)
        {
            throw e;
        }
    }

    /// <summary>
    /// 載入[群組]項目
    /// </summary>
    protected void GroupList_SelectedIndexChanged(object sender, EventArgs e)
    {
        //string groupId = GroupList.SelectedValue.ToString();
        //Load_Permissions(groupId, id);
    }


    // Handle status True/False for Search, Add... into MenuData
    private static void FillPermissions(MenuData item, string account, string groupTitle)
    {
        // 1. Thử đọc quyền Cá nhân (Cat = 2)
        string sql = @"SELECT Permissions_Search, Permissions_Add, Permissions_Edit, Permissions_Del, 
                          Permissions_Table, Permissions_Review, Permissions_Upload, Permissions_Download 
                   FROM dk_Permissions 
                   WHERE Permissions_Title = @Title AND Permissions_MenuId = @MenuId AND Permissions_Cat = 2";

        DB_Action db = new DB_Action();
        db.Paramet_cm.Add("@Title", account);
        db.Paramet_cm.Add("@MenuId", item.MenuId);
        db.DB_dr = db.DataReaderDB_parameters(sql, db.Paramet_cm);

        bool hasUserSetting = false;
        if (db.DB_dr.Read())
        {
            hasUserSetting = true;
            item.Search = db.DB_dr["Permissions_Search"].ToString() == "1";
            item.Add = db.DB_dr["Permissions_Add"].ToString() == "1";
            item.Edit = db.DB_dr["Permissions_Edit"].ToString() == "1";
            item.Del = db.DB_dr["Permissions_Del"].ToString() == "1";
            item.Table = db.DB_dr["Permissions_Table"].ToString() == "1";
            item.Review = db.DB_dr["Permissions_Review"]?.ToString() == "1";
            item.Upload = db.DB_dr["Permissions_Upload"].ToString() == "1";
            item.Download = db.DB_dr["Permissions_Download"].ToString() == "1";
        }
        db.DataReader_Dispose();

        // 2. Nếu Cat 2 không có dữ liệu và có tên Nhóm -> Thử đọc quyền Nhóm (Cat = 1)
        if (!hasUserSetting && !string.IsNullOrEmpty(groupTitle))
        {
            string sqlGrp = sql.Replace("Permissions_Cat = 2", "Permissions_Cat = 1");
            DB_Action dbGrp = new DB_Action();
            dbGrp.Paramet_cm.Add("@Title", groupTitle);
            dbGrp.Paramet_cm.Add("@MenuId", item.MenuId);
            dbGrp.DB_dr = dbGrp.DataReaderDB_parameters(sqlGrp, dbGrp.Paramet_cm);

            if (dbGrp.DB_dr.Read())
            {
                item.Search = dbGrp.DB_dr["Permissions_Search"].ToString() == "1";
                item.Add = dbGrp.DB_dr["Permissions_Add"].ToString() == "1";
                item.Edit = dbGrp.DB_dr["Permissions_Edit"].ToString() == "1";
                item.Del = dbGrp.DB_dr["Permissions_Del"].ToString() == "1";
                item.Table = dbGrp.DB_dr["Permissions_Table"].ToString() == "1";
                item.Review = dbGrp.DB_dr["Permissions_Review"]?.ToString() == "1";
                item.Upload = dbGrp.DB_dr["Permissions_Upload"].ToString() == "1";
                item.Download = dbGrp.DB_dr["Permissions_Download"].ToString() == "1";
            }
            dbGrp.DataReader_Dispose();
        }
    }



    [WebMethod]
    public static List<MenuData> GetPermissionsData(string userId)
    {
        List<MenuData> result = new List<MenuData>();
        string groupTitle = "";

        try
        {
            // 1. Lấy Group Title từ BASUSR và dk_PermGroup (Để phục vụ logic Fallback Cat=1)
            string groupSql = @"SELECT b.PermGroup_Title FROM BASUSR a 
                            JOIN dk_PermGroup b ON a.USR350 = b.PermGroup_id 
                            WHERE a.USR001 = @USR001";

            DB_Action dbGrp = new DB_Action();
            dbGrp.Paramet_cm.Add("@USR001", userId);
            dbGrp.DB_dr = dbGrp.DataReaderDB_parameters(groupSql, dbGrp.Paramet_cm);
            if (dbGrp.DB_dr.Read())
            {
                groupTitle = dbGrp.DB_dr["PermGroup_Title"].ToString();
            }
            dbGrp.DataReader_Dispose();

            // 2. Lấy danh sách Menu cấp cao nhất (ParentId = 0)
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

                // 3. Gọi hàm đệ quy để tìm các con bên trong
                LoadSubMenuData(parent, userId, groupTitle);

                result.Add(parent);
            }
            dbMenu.DataReader_Dispose();
        }
        catch (Exception ex)
        {
            // Bạn có thể log lỗi ở đây nếu cần
        }

        return result;
    }


    // Get menu child and fill appropriate permissions
    private static void LoadSubMenuData(MenuData parent, string account, string groupTitle)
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

            // Nếu Menu này có Action (có checkbox) -> Nạp trạng thái quyền (Search, Add...)
            if (!string.IsNullOrEmpty(child.MenuAction))
            {
                FillPermissions(child, account, groupTitle);
            }

            // Tiếp tục tìm con của Menu này (đệ quy)
            LoadSubMenuData(child, account, groupTitle);

            parent.MenuChild.Add(child);
        }
        db.DataReader_Dispose();

        // Trường hợp đặc biệt: Menu cha không có con nhưng bản thân nó lại có Action
        if (!parent.HasChild && !string.IsNullOrEmpty(parent.MenuAction))
        {
            FillPermissions(parent, account, groupTitle);
        }
    }



    /// <summary>
    /// [帳號權限]存檔
    /// </summary>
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

        Now_date time_st = new Now_date(); //系統時間

        try
        {

            // Get data
            string id = postData.ContainsKey("USR001") ? postData["USR001"].ToString() : "";
            string group = postData.ContainsKey("USR350") ? postData["USR350"].ToString() : "";
            string name = postData.ContainsKey("USR002") ? postData["USR002"].ToString() : "";
            string pass = postData.ContainsKey("txtpass") ? postData["txtpass"].ToString() : "";
            string conf = postData.ContainsKey("txtconfirmpass") ? postData["txtconfirmpass"].ToString() : "";
            //string pwdHash = ToMD5("*" + name + "_" + pass + "*");
            string pwdHash = ToMD5("*" + id + "_" + pass + "*");

            string returnStr = "";

            // 1) If account not exists ⇒ INSERT into BASUSR
            if (!AccountExists(id))
            {
                // Check required fields
                if (string.IsNullOrWhiteSpace(name))
                    return "請輸入名稱(USR002)";
                if (string.IsNullOrWhiteSpace(pass) || string.IsNullOrWhiteSpace(conf))
                    return "請輸入密碼與確認密碼";
                if (!string.Equals(pass, conf))
                    return "密碼與確認密碼不一致";

                
                string insertUserSql = @"
                            BEGIN TRY
                                BEGIN TRAN
                                    INSERT INTO BASUSR(USR001, USR002, USR004, USR010, USR011,  USR351, USR901, USR902, USR903, USR904, USR350)
                                    VALUES(@USR001, @USR002, @USR004, 'F', @USR011, 'T', @USR901, @USR902, @USR903, @USR904, @USR350);
                            
                                    INSERT INTO BASUSD (USD001, USD002) 
                                    VALUES (@USD001, @USD002);
                                COMMIT TRAN
                            END TRY
                            BEGIN CATCH
                                IF @@TRANCOUNT > 0 ROLLBACK TRAN;
                                THROW;
                            END CATCH";

                DB_Action ins = new DB_Action();
                ins.Paramet_cm.Clear();
                ins.Paramet_cm.Add("@USR001", id);
                ins.Paramet_cm.Add("@USR011", id);


                ins.Paramet_cm.Add("@USR002", name);
                ins.Paramet_cm.Add("@USR004", pwdHash);   
                ins.Paramet_cm.Add("@USR350", group ?? "1");

                ins.Paramet_cm.Add("@USR901", account);                   
                ins.Paramet_cm.Add("@USR902", time_st.Now_st());
                ins.Paramet_cm.Add("@USR903", account);                  
                ins.Paramet_cm.Add("@USR904", time_st.Now_st());

                ins.Paramet_cm.Add("@USD001", id);                   
                ins.Paramet_cm.Add("@USD002", name);                 

                ins.SQL_command = insertUserSql;
                ins.DB_dr = ins.DataReaderDB_parameters(ins.SQL_command, ins.Paramet_cm);
            }
            else
            {
                // 2) If account in DB ⇒ UPDATE account 
                string update_sql = @"UPDATE BASUSR SET USR350=@USR350 WHERE USR001=@USR001";
                DB_Action update = new DB_Action();
                update.Paramet_cm.Clear();
                update.Paramet_cm.Add("@USR001", id);
                update.Paramet_cm.Add("@USR350", group);
                update.SQL_command = update_sql;
                update.DB_dr = update.DataReaderDB_parameters(update.SQL_command, update.Paramet_cm);

                // name - password
                if (!string.IsNullOrWhiteSpace(name))
                {
                    var u1 = new DB_Action();
                    u1.Paramet_cm.Clear();
                    u1.Paramet_cm.Add("@USR001", id);
                    u1.Paramet_cm.Add("@USR002", name);
                    u1.SQL_command = "UPDATE BASUSR SET USR002=@USR002 WHERE USR001=@USR001";
                    u1.DB_dr = u1.DataReaderDB_parameters(u1.SQL_command, u1.Paramet_cm);
                }
                if (!string.IsNullOrWhiteSpace(pass) && pass == conf)
                {
                    var u2 = new DB_Action();
                    u2.Paramet_cm.Clear();
                    u2.Paramet_cm.Add("@USR001", id);
                    u2.Paramet_cm.Add("@USR004", pwdHash);

                    u2.SQL_command = "UPDATE BASUSR SET USR004=@USR004 WHERE USR001=@USR001";
                    u2.DB_dr = u2.DataReaderDB_parameters(u2.SQL_command, u2.Paramet_cm);
                }
            }

            // Get permission detail array
            var jsonData = new JavaScriptSerializer().Serialize(postData["detail"]);
            JArray arrayData = JArray.Parse(jsonData);

            //檢查是否存在
            if (!IsExist(id)) // if not have permission (Title) yet => insert
            {
                for (int i = 0; i < arrayData.Count; i++)
                {
                    string menuId = arrayData[i]["menuId"].ToString();
                    string search = "0";
                    string add = "0";
                    string edit = "0";
                    string del = "0";
                    string table = "0";
                    string review = "0";
                    string upload = "0";
                    string download = "0";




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
                    if (arrayData[i]["upload"] != null)
                        upload = arrayData[i]["upload"].ToString();
                    if (arrayData[i]["download"] != null)
                        download = arrayData[i]["download"].ToString();

                    string d1_sql = "";
                    DB_Action d1 = new DB_Action();
                    d1.Paramet_cm.Clear();
                    d1.Paramet_cm.Add("@Permissions_Title", id);
                    d1.Paramet_cm.Add("@Permissions_Cat", "2");
                    d1.Paramet_cm.Add("@Permissions_MenuId", menuId);
                    d1.Paramet_cm.Add("@Permissions_Search", search);
                    d1.Paramet_cm.Add("@Permissions_Add", add);
                    d1.Paramet_cm.Add("@Permissions_Edit", edit);
                    d1.Paramet_cm.Add("@Permissions_Del", del);
                    d1.Paramet_cm.Add("@Permissions_Table", table);
                    d1.Paramet_cm.Add("@Permissions_Review", review);
                    d1.Paramet_cm.Add("@Permissions_Upload", upload);
                    d1.Paramet_cm.Add("@Permissions_Download", download);




                    d1_sql = @"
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
                            ,@Permissions_Download)";




                    d1.SQL_command = d1_sql;
                    d1.DB_dr = d1.DataReaderDB_parameters(d1.SQL_command, d1.Paramet_cm);
                }

                returnStr = "新增成功";
            }
            else // if was have permission (Title) => delete then insert again
            {
                //先刪除權限設定 再新增
                string delete_sql = "";
                DB_Action delete = new DB_Action();
                delete.Paramet_cm.Clear();
                delete.Paramet_cm.Add("@Permissions_Title", id);
                delete_sql = @"DELETE dk_Permissions WHERE Permissions_Title = @Permissions_Title AND Permissions_Cat = 2";

                delete.SQL_command = delete_sql;
                delete.DB_dr = delete.DataReaderDB_parameters(delete.SQL_command, delete.Paramet_cm);

                for (int i = 0; i < arrayData.Count; i++)
                {
                    string menuId = arrayData[i]["menuId"].ToString();
                    string search = "0";
                    string add = "0";
                    string edit = "0";
                    string del = "0";
                    string table = "0";
                    string review = "0";
                    string upload = "0";
                    string download = "0";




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
                    if (arrayData[i]["upload"] != null)
                        upload = arrayData[i]["upload"].ToString();
                    if (arrayData[i]["download"] != null)
                        download = arrayData[i]["download"].ToString();

                    string d2_sql = "";
                    DB_Action d2 = new DB_Action();
                    d2.Paramet_cm.Clear();
                    d2.Paramet_cm.Add("@Permissions_Title", id);
                    d2.Paramet_cm.Add("@Permissions_Cat", "2");
                    d2.Paramet_cm.Add("@Permissions_MenuId", menuId);
                    d2.Paramet_cm.Add("@Permissions_Search", search);
                    d2.Paramet_cm.Add("@Permissions_Add", add);
                    d2.Paramet_cm.Add("@Permissions_Edit", edit);
                    d2.Paramet_cm.Add("@Permissions_Del", del);
                    d2.Paramet_cm.Add("@Permissions_Table", table);
                    d2.Paramet_cm.Add("@Permissions_Review", review);
                    d2.Paramet_cm.Add("@Permissions_Upload", upload);
                    d2.Paramet_cm.Add("@Permissions_Download", download);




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
                            ,@Permissions_Download)";




                    d2.SQL_command = d2_sql;
                    d2.DB_dr = d2.DataReaderDB_parameters(d2.SQL_command, d2.Paramet_cm);
                }

                returnStr = "更新成功";
            }

            return returnStr;
        }
        catch (Exception e)
        {
            return e.Message.ToString();
        }
    }



    [WebMethod]
    public static string Update(Dictionary<string, object> postData)
    {

        Now_date time_st = new Now_date(); //系統時間

        try
        {
            // Get data
            string id = postData.ContainsKey("USR001") ? postData["USR001"].ToString() : "";
            string group = postData.ContainsKey("USR350") ? postData["USR350"].ToString() : "";
            string name = postData.ContainsKey("USR002") ? postData["USR002"].ToString() : "";
            string pass = postData.ContainsKey("txtpass") ? postData["txtpass"].ToString() : "";
            string conf = postData.ContainsKey("txtconfirmpass") ? postData["txtconfirmpass"].ToString() : "";
            //string pwdHash = ToMD5("*" + name + "_" + pass + "*");
            string pwdHash = ToMD5("*" + id + "_" + pass + "*");



            if (string.IsNullOrWhiteSpace(pass) || string.IsNullOrWhiteSpace(conf))
                return "請輸入密碼與確認密碼";
            if (!string.Equals(pass, conf))
                return "密碼與確認密碼不一致";

            // 1) Update group for user
            string update_sql = "";
            DB_Action update = new DB_Action();
            update.Paramet_cm.Clear();
            update.Paramet_cm.Add("@USR001", id);
            update.Paramet_cm.Add("@USR350", group);

            update_sql = @"UPDATE BASUSR SET USR350=@USR350 WHERE USR001=@USR001";
            update.SQL_command = update_sql;
            update.DB_dr = update.DataReaderDB_parameters(update.SQL_command, update.Paramet_cm);

            // Update name if provided -- Current not in use becase we bloked name field in edit mode
            if (!string.IsNullOrWhiteSpace(name))
            {
                var u1 = new DB_Action();
                u1.Paramet_cm.Clear();
                u1.Paramet_cm.Add("@USR001", id);
                u1.Paramet_cm.Add("@USR002", name);
                u1.SQL_command = "UPDATE BASUSR SET USR002=@USR002 WHERE USR001=@USR001";
                u1.DB_dr = u1.DataReaderDB_parameters(u1.SQL_command, u1.Paramet_cm);
            }

            // Get present password hash from DB
            string currentHash = GetCurrentPasswordHash(id);

            // This variables help logic below - change password or not
            bool wantChange = !string.IsNullOrWhiteSpace(pass);
            // Keep old password if new one is empty
            bool sameAsCurrent = !string.IsNullOrEmpty(currentHash)
                                 && string.Equals(pass, currentHash, StringComparison.OrdinalIgnoreCase);


            if (wantChange && !sameAsCurrent)
            {
                if (string.IsNullOrWhiteSpace(conf))
                    return "請輸入確認密碼";
                if (!string.Equals(pass, conf))
                    return "密碼與確認密碼不一致";

                // Update password 
                var u2 = new DB_Action();
                u2.Paramet_cm.Clear();
                u2.Paramet_cm.Add("@USR001", id);
                u2.Paramet_cm.Add("@USR004", pwdHash);

                u2.SQL_command = "UPDATE BASUSR SET USR004=@USR004 WHERE USR001=@USR001";
                u2.DB_dr = u2.DataReaderDB_parameters(u2.SQL_command, u2.Paramet_cm);
            }


            // 2) Get permission detail array
            var jsonData = new JavaScriptSerializer().Serialize(postData["detail"]);
            JArray arrayData = JArray.Parse(jsonData);

            // 3) Update permission - Upsert từng menu quyền vào dk_Permissions (Permissions_Cat = 2)
            for (int i = 0; i < arrayData.Count; i++)
            {
                string menuId = arrayData[i]["menuId"].ToString();

                // Lấy cờ, default "0". Nếu client gửi "True"/"False", chuyển về "1"/"0"
                string ToBit(string v)
                {
                    if (string.IsNullOrWhiteSpace(v)) return "0";
                    v = v.Trim();
                    if (v.Equals("1") || v.Equals("True", StringComparison.OrdinalIgnoreCase)) return "1";
                    return "0";
                }

                string search   = ToBit(arrayData[i]["search"]?.ToString());
                string add      = ToBit(arrayData[i]["add"]?.ToString());
                string edit     = ToBit(arrayData[i]["edit"]?.ToString());
                string del      = ToBit(arrayData[i]["del"]?.ToString());
                string table    = ToBit(arrayData[i]["table"]?.ToString());
                string review   = ToBit(arrayData[i]["review"]?.ToString());
                string upload   = ToBit(arrayData[i]["upload"]?.ToString());
                string download = ToBit(arrayData[i]["download"]?.ToString());



                string mergeSql = @"
MERGE dk_Permissions AS tgt
USING (
    SELECT 
        @Permissions_Title AS Permissions_Title,
        @Permissions_Cat   AS Permissions_Cat,
        @Permissions_MenuId AS Permissions_MenuId
) AS src
ON (
    tgt.Permissions_Title = src.Permissions_Title
    AND tgt.Permissions_Cat = src.Permissions_Cat
    AND tgt.Permissions_MenuId = src.Permissions_MenuId
)
WHEN MATCHED THEN UPDATE SET
    Permissions_Search  = @Permissions_Search,
    Permissions_Add     = @Permissions_Add,
    Permissions_Edit    = @Permissions_Edit,
    Permissions_Del     = @Permissions_Del,
    Permissions_Table   = @Permissions_Table,
    Permissions_Review  = @Permissions_Review,
    Permissions_Upload  = @Permissions_Upload,
    Permissions_Download  = @Permissions_Download

WHEN NOT MATCHED THEN
    INSERT (
        Permissions_Title,
        Permissions_Cat,
        Permissions_MenuId,
        Permissions_Search,
        Permissions_Add,
        Permissions_Edit,
        Permissions_Del,
        Permissions_Table,
        Permissions_Review,
        Permissions_Upload,
        Permissions_Download

    )
    VALUES (
        @Permissions_Title,
        @Permissions_Cat,
        @Permissions_MenuId,
        @Permissions_Search,
        @Permissions_Add,
        @Permissions_Edit,
        @Permissions_Del,
        @Permissions_Table,
        @Permissions_Review,
        @Permissions_Upload,
        @Permissions_Download
    );";

                DB_Action upsert = new DB_Action();
                upsert.Paramet_cm.Clear();
                upsert.Paramet_cm.Add("@Permissions_Title", id);
                upsert.Paramet_cm.Add("@Permissions_Cat", "2");
                upsert.Paramet_cm.Add("@Permissions_MenuId", menuId);
                upsert.Paramet_cm.Add("@Permissions_Search", search);
                upsert.Paramet_cm.Add("@Permissions_Add", add);
                upsert.Paramet_cm.Add("@Permissions_Edit", edit);
                upsert.Paramet_cm.Add("@Permissions_Del", del);
                upsert.Paramet_cm.Add("@Permissions_Table", table);
                upsert.Paramet_cm.Add("@Permissions_Review", review);
                upsert.Paramet_cm.Add("@Permissions_Upload", upload);
                upsert.Paramet_cm.Add("@Permissions_Download", download);



                upsert.SQL_command = mergeSql;
                upsert.DB_dr = upsert.DataReaderDB_parameters(upsert.SQL_command, upsert.Paramet_cm);
            }

            return "更新成功";
        }
        catch (Exception e)
        {
            return e.Message.ToString();
        }
    }



    // Get current password hash from BASUSR
    private static string GetCurrentPasswordHash(string usr001)
    {
        string sql = "SELECT USR004 FROM BASUSR WHERE USR001=@USR001";
        DB_Action d = new DB_Action();
        d.SQL_command = sql;
        d.Paramet_cm.Clear();
        d.Paramet_cm.Add("@USR001", usr001 ?? "");
        d.DB_dr = d.DataReaderDB_parameters(d.SQL_command, d.Paramet_cm);
        string h = null;
        if (d.DB_dr.Read()) h = d.DB_dr["USR004"]?.ToString();
        d.DataReader_Dispose();
        return h;
    }

    private static string GetFrom(Dictionary<string, object> data, params string[] keys)
    {
        foreach (var k in keys)
        {
            var kv = data.FirstOrDefault(p =>
                string.Equals(p.Key, k, StringComparison.OrdinalIgnoreCase));
            if (!kv.Equals(default(KeyValuePair<string, object>)))
                return kv.Value?.ToString();
        }
        return null;
    }


    // MD5 加密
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


    // Check if account exists in BASUSR
    private static bool AccountExists(string usr001)
    {
        string sql = "SELECT COUNT(1) Cnt FROM BASUSR WHERE USR001=@USR001";
        DB_Action d = new DB_Action();
        d.SQL_command = sql;
        d.Paramet_cm.Clear();
        d.Paramet_cm.Add("@USR001", usr001 ?? "");
        d.DB_dr = d.DataReaderDB_parameters(d.SQL_command, d.Paramet_cm);
        int cnt = 0;
        if (d.DB_dr.Read()) cnt = Convert.ToInt32(d.DB_dr["Cnt"]);
        d.DataReader_Dispose();
        return cnt > 0;
    }

    /// <summary>
    /// 檢查[帳號權限]是否存在
    /// </summary>
    /// <param name="title">帳號</param>
    public static bool IsExist(string title)
    {
        string d1_sql = "";
        bool isExist = false;

        d1_sql = @"
            SELECT COUNT(*)Count FROM dk_Permissions
            WHERE 
            Permissions_Title = @title AND Permissions_Cat = 2";

        DB_Action d1 = new DB_Action();
        d1.SQL_command = d1_sql;
        d1.Paramet_cm.Clear();
        d1.Paramet_cm.Add("@title", title);
        d1.DB_dr = d1.DataReaderDB_parameters(d1.SQL_command, d1.Paramet_cm);

        while (d1.DB_dr.Read())
        {
            if (Convert.ToDecimal(d1.DB_dr["Count"]) == 0)
                isExist = false;
            else
                isExist = true;
        }
        d1.DataReader_Dispose();
        return isExist;
    }



    #region Class DTO
    // Đối tượng đại diện cho một mục Menu (Tab cha hoặc Tab con)
    public class MenuData
    {
        public string MenuId { get; set; }
        public string MenuName { get; set; }
        public string MenuAction { get; set; } // Contains "Search,Add,Edit..."
        public bool HasChild { get; set; }

        // List menu level 2
        public List<MenuData> MenuChild { get; set; }

        // Permissions (Checkbox) - Fill depend on logic Cat 1/Cat 2
        public bool Search { get; set; }
        public bool Add { get; set; }
        public bool Edit { get; set; }
        public bool Del { get; set; }
        public bool Table { get; set; }
        public bool Review { get; set; }
        public bool Upload { get; set; }
        public bool Download { get; set; }

        public MenuData()
        {
            MenuChild = new List<MenuData>();
        }
    }

    #endregion

}