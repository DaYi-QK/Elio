using DocumentFormat.OpenXml.Math;
using DocumentFormat.OpenXml.Spreadsheet;
using Newtonsoft.Json.Linq;
using QRCoder;
//using OlympusProject.App_Code;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Net;
using System.Security.Cryptography;
using System.Security.Principal;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.Security; // để dùng FormsAuthentication.HashPasswordForStoringInConfigFile
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Windows.Controls;
using System.Xml.Linq;



public partial class Permissions : System.Web.UI.Page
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
            if (Request["id"] != null)
            {
                id = tools.injection(Request["id"].ToString(), "", 0, "", 0, 1, 1);

                USR001.Enabled = false;
                USR002.Enabled = false;
                txtpass.Enabled = true;
                txtconfirmpass.Enabled = true;

                Load_Group(); //帶入群組權限
                Load_AccountName(id);
                //txtpass.Attributes["value"] = "****";
                //txtconfirmpass.Attributes["value"] = "****";

            }
            else
            {
                USR001.Enabled = true;
                USR001.Attributes["placeholder"] = "Fill your account";
                USR002.Enabled = true;
                USR002.Attributes["placeholder"] = "Fill your name";
                txtpass.Attributes["placeholder"] = "Password";
                txtconfirmpass.Attributes["placeholder"] = "Confirm password";

                Load_Group(); //帶入群組權限
                Load_AccountName("");

                bool canShow = false;
                btnLineAuth.Visible = canShow;
            }
        }
        else
        {
            if (Request["id"] != null)
            {
                id = tools.injection(Request["id"].ToString(), "", 0, "", 0, 1, 1);
                Load_AccountName(id);
            }
            else
            {
                Load_AccountName("");
            }
        }
    }



    // Bật/tắt fallback: true = nếu user (Cat=2) không có thì đọc Group (Cat=1); 
    // false = CHỈ đọc Cat=2 (đúng logic bạn nói).
    //private const bool FALLBACK_TO_GROUP_IF_USER_EMPTY = true;

    //// Trả về "checked"/"" theo thứ tự: Search, Add, Edit, Del, Table, Preview.
    //// Ưu tiên Cat=2 theo account; nếu không có & flag = true thì đọc Cat=1 theo groupTitle.
    //private string[] GetPermChecksPreferUser(string account, string groupTitle, string menuId)
    //{
    //    string s = "0", a = "0", e = "0", d = "0", t = "0", p = "0";
    //    string ck(string v) => v == "1" ? "checked" : "";

    //    // 1) Thử đọc quyền cá nhân (Cat=2)
    //    string sqlUser = @"
    //    SELECT Permissions_Search,Permissions_Add,Permissions_Edit,
    //           Permissions_Del,Permissions_Table,Permissions_Preview
    //    FROM dk_Permissions
    //    WHERE Permissions_Title = @Account
    //      AND Permissions_Cat   = 2
    //      AND Permissions_MenuId= @MenuId";

    //    DB_Action u = new DB_Action();
    //    u.SQL_command = sqlUser;
    //    u.Paramet_cm.Clear();
    //    u.Paramet_cm.Add("@Account", account ?? "");
    //    u.Paramet_cm.Add("@MenuId", menuId ?? "");
    //    u.DB_dr = u.DataReaderDB_parameters(u.SQL_command, u.Paramet_cm);
    //    if (u.DB_dr.Read())
    //    {
    //        s = u.DB_dr["Permissions_Search"].ToString();
    //        a = u.DB_dr["Permissions_Add"].ToString();
    //        e = u.DB_dr["Permissions_Edit"].ToString();
    //        d = u.DB_dr["Permissions_Del"].ToString();
    //        t = u.DB_dr["Permissions_Table"].ToString();
    //        // Nếu DB nhóm chưa có cột Preview thì ở Cat=2 vẫn có; nếu null → coi như "0"
    //        p = u.DB_dr["Permissions_Preview"]?.ToString() ?? "0";
    //        u.DataReader_Dispose();
    //        return new[] { ck(s), ck(a), ck(e), ck(d), ck(t), ck(p) };
    //    }
    //    u.DataReader_Dispose();

    //    // 2) Không có Cat=2 → tuỳ chọn fallback Cat=1
    //    if (FALLBACK_TO_GROUP_IF_USER_EMPTY && !string.IsNullOrEmpty(groupTitle))
    //    {
    //        string sqlGrp = @"
    //        SELECT Permissions_Search,Permissions_Add,Permissions_Edit,
    //               Permissions_Del,Permissions_Table,Permissions_Preview
    //        FROM dk_Permissions
    //        WHERE Permissions_Title = @GroupTitle
    //          AND Permissions_Cat   = 1
    //          AND Permissions_MenuId= @MenuId";

    //        DB_Action g = new DB_Action();
    //        g.SQL_command = sqlGrp;
    //        g.Paramet_cm.Clear();
    //        g.Paramet_cm.Add("@GroupTitle", groupTitle);
    //        g.Paramet_cm.Add("@MenuId", menuId ?? "");
    //        g.DB_dr = g.DataReaderDB_parameters(g.SQL_command, g.Paramet_cm);
    //        if (g.DB_dr.Read())
    //        {
    //            s = g.DB_dr["Permissions_Search"].ToString();
    //            a = g.DB_dr["Permissions_Add"].ToString();
    //            e = g.DB_dr["Permissions_Edit"].ToString();
    //            d = g.DB_dr["Permissions_Del"].ToString();
    //            t = g.DB_dr["Permissions_Table"].ToString();
    //            p = g.DB_dr["Permissions_Preview"]?.ToString() ?? "0";
    //        }
    //        g.DataReader_Dispose();
    //    }

    //    return new[] { ck(s), ck(a), ck(e), ck(d), ck(t), ck(p) };
    //}




    /// <summary>
    /// 載入[帳號權限]內容
    /// </summary>
    /// <param name="groupId">群組id</param>
    /// <param name="account">帳號</param>
    public void Load_Permissions(string groupId, string account)
    {
        try
        {
            string title = "";
            if (!string.IsNullOrEmpty(groupId))
            {
                // Lấy tên nhóm (để fallback Cat=1 khi user chưa có Cat=2)
                string title_sql = @"
                SELECT PermGroup_Title FROM dk_PermGroup
                WHERE PermGroup_id = @PermGroup_id";

                DB_Action t = new DB_Action();
                t.SQL_command = title_sql;
                t.Paramet_cm.Clear();
                t.Paramet_cm.Add("@PermGroup_id", groupId);
                t.DB_dr = t.DataReaderDB_parameters(t.SQL_command, t.Paramet_cm);
                while (t.DB_dr.Read())
                {
                    title = t.DB_dr["PermGroup_Title"].ToString();
                }
                t.DataReader_Dispose();

                if (!IsPostBack)
                {
                    GroupList.Items.FindByValue(groupId).Selected = true;
                }
            }

            // Menu cấp 0
            string d1_sql = @"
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
                MenuClass menu = new MenuClass();
                menu.id = d1.DB_dr["Menu_id"].ToString();
                menu.name = d1.DB_dr["Menu_Name"].ToString();
                menuList.Add(menu);
            }
            d1.DataReader_Dispose();

            string d2_sql = @"
            SELECT Menu_id,Menu_Name,Menu_Action FROM dk_Menu
            WHERE Menu_ParentId = @id
            ORDER BY Menu_Ord";

            // Cho phép fallback hay không (true = có; false = chỉ đọc Cat=2)
            bool fallbackToGroup = true;

            for (int i = 0; i < menuList.Count; i++)
            {
                string id = menuList[i].id;
                string name = menuList[i].name;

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

                    if (string.IsNullOrEmpty(action1))
                    {
                        // Không có action → kiểm tra cấp con
                        d1_st += "<div class=\"card-header rounded-0 custom-card p-0\">";
                        d1_st += "<div class=\"cardTab\">";
                        d1_st += "<span class=\"cardTab_Text\">";
                        d1_st += "<label for=\"\">" + name1 + "</label>";
                        d1_st += "</span>";
                        d1_st += "</div>";
                        d1_st += "</div>";

                        if (!string.IsNullOrEmpty(title))
                            d1_st += Load_MenuChild(id1, title, account);  // có nhóm → vẫn truyền để fallback
                        else
                            d1_st += Load_MenuChild(id1, "", account);
                    }
                    else
                    {
                        // —— Ưu tiên Cat=2 (user), nếu không có & cho phép thì fallback Cat=1 (group) ——
                        string searchCheck = "", addCheck = "", editCheck = "", delCheck = "", tableCheck = "", reviewCheck = "", uploadCheck = "", downloadCheck = "";

                        // Thử đọc Cat=2 (user)
                        string sqlUser = @"
                        SELECT Permissions_Search,Permissions_Add,Permissions_Edit,Permissions_Del,Permissions_Table, Permissions_Review, Permissions_Upload, Permissions_Download
                        FROM dk_Permissions
                        WHERE Permissions_Title = @Account AND Permissions_MenuId = @MenuId AND Permissions_Cat = 2";

                        bool hasUser = false;
                        DB_Action permissions = new DB_Action();
                        permissions.SQL_command = sqlUser;
                        permissions.Paramet_cm.Clear();
                        permissions.Paramet_cm.Add("@Account", account);
                        permissions.Paramet_cm.Add("@MenuId", id1);
                        permissions.DB_dr = permissions.DataReaderDB_parameters(permissions.SQL_command, permissions.Paramet_cm);
                        if (permissions.DB_dr.Read())
                        {
                            hasUser = true;
                            string s = permissions.DB_dr["Permissions_Search"].ToString();
                            string a = permissions.DB_dr["Permissions_Add"].ToString();
                            string e = permissions.DB_dr["Permissions_Edit"].ToString();
                            string dlt = permissions.DB_dr["Permissions_Del"].ToString();
                            string t = permissions.DB_dr["Permissions_Table"].ToString();
                            string r = permissions.DB_dr["Permissions_Review"] == null ? "0" : permissions.DB_dr["Permissions_Review"].ToString();
                            string u = permissions.DB_dr["Permissions_Upload"].ToString();
                            string d = permissions.DB_dr["Permissions_Download"].ToString();



                            searchCheck = (s == "1") ? "checked" : "";
                            addCheck = (a == "1") ? "checked" : "";
                            editCheck = (e == "1") ? "checked" : "";
                            delCheck = (dlt == "1") ? "checked" : "";
                            tableCheck = (t == "1") ? "checked" : "";
                            reviewCheck = (r == "1") ? "checked" : "";
                            uploadCheck = (u == "1") ? "checked" : "";
                            downloadCheck = (d == "1") ? "checked" : "";


                        }
                        permissions.DataReader_Dispose();

                        // Fallback Cat=1 nếu không có Cat=2
                        if (!hasUser && fallbackToGroup && !string.IsNullOrEmpty(title))
                        {
                            string sqlGrp = @"
                            SELECT Permissions_Search,Permissions_Add,Permissions_Edit,Permissions_Del,Permissions_Table, Permissions_Review, Permissions_Upload, Permissions_Download
                            FROM dk_Permissions
                            WHERE Permissions_Title = @GroupTitle AND Permissions_MenuId = @MenuId AND Permissions_Cat = 1";

                            DB_Action permGrp = new DB_Action();
                            permGrp.SQL_command = sqlGrp;
                            permGrp.Paramet_cm.Clear();
                            permGrp.Paramet_cm.Add("@GroupTitle", title);
                            permGrp.Paramet_cm.Add("@MenuId", id1);
                            permGrp.DB_dr = permGrp.DataReaderDB_parameters(permGrp.SQL_command, permGrp.Paramet_cm);
                            if (permGrp.DB_dr.Read())
                            {
                                string s = permGrp.DB_dr["Permissions_Search"].ToString();
                                string a = permGrp.DB_dr["Permissions_Add"].ToString();
                                string e = permGrp.DB_dr["Permissions_Edit"].ToString();
                                string dlt = permGrp.DB_dr["Permissions_Del"].ToString();
                                string t = permGrp.DB_dr["Permissions_Table"].ToString();
                                string r = permGrp.DB_dr["Permissions_Review"] == null ? "0" : permGrp.DB_dr["Permissions_Review"].ToString();
                                string u = permGrp.DB_dr["Permissions_Upload"].ToString();
                                string d = permGrp.DB_dr["Permissions_Download"].ToString();



                                searchCheck = (s == "1") ? "checked" : "";
                                addCheck = (a == "1") ? "checked" : "";
                                editCheck = (e == "1") ? "checked" : "";
                                delCheck = (dlt == "1") ? "checked" : "";
                                tableCheck = (t == "1") ? "checked" : "";
                                reviewCheck = (r == "1") ? "checked" : "";
                                uploadCheck = (u == "1") ? "checked" : "";
                                downloadCheck = (d == "1") ? "checked" : "";

                            }
                            permGrp.DataReader_Dispose();
                        }

                        // Render checkbox — dùng đúng id1 cho value/for
                        d1_st += "<div class=\"groupCheck\" id=\"" + id1 + "\">";
                        d1_st += "<label for=\"\">" + name1 + "</label>";
                        string[] str = action1.Split(',');
                        for (int k = 0; k < str.Length; k++)
                        {
                            string item = str[k];

                            switch (item)
                            {
                                case "Search":
                                    d1_st += "<div class=\"form-check form-check-inline\">";
                                    d1_st += "<input class=\"form-check-input actionCheck\" type=\"checkbox\" id=\"Search_" + id1 + "\" value=\"Search_" + id1 + "\" " + searchCheck + ">";
                                    d1_st += "<label class=\"form-check-label\" for=\"Search_" + id1 + "\">瀏覽</label>";
                                    d1_st += "</div>";
                                    break;
                                case "Add":
                                    d1_st += "<div class=\"form-check form-check-inline\">";
                                    d1_st += "<input class=\"form-check-input actionCheck\" type=\"checkbox\" id=\"Add_" + id1 + "\" value=\"Add_" + id1 + "\" " + addCheck + ">";
                                    d1_st += "<label class=\"form-check-label\" for=\"Add_" + id1 + "\">新增</label>";
                                    d1_st += "</div>";
                                    break;
                                case "Edit":
                                    d1_st += "<div class=\"form-check form-check-inline\">";
                                    d1_st += "<input class=\"form-check-input actionCheck\" type=\"checkbox\" id=\"Edit_" + id1 + "\" value=\"Edit_" + id1 + "\" " + editCheck + ">";
                                    d1_st += "<label class=\"form-check-label\" for=\"Edit_" + id1 + "\">修改</label>";
                                    d1_st += "</div>";
                                    break;
                                case "Del":
                                    d1_st += "<div class=\"form-check form-check-inline\">";
                                    d1_st += "<input class=\"form-check-input actionCheck\" type=\"checkbox\" id=\"Del_" + id1 + "\" value=\"Del_" + id1 + "\" " + delCheck + ">";
                                    d1_st += "<label class=\"form-check-label\" for=\"Del_" + id1 + "\">刪除</label>";
                                    d1_st += "</div>";
                                    break;
                                case "Table":
                                    d1_st += "<div class=\"form-check form-check-inline\">";
                                    d1_st += "<input class=\"form-check-input actionCheck\" type=\"checkbox\" id=\"Table_" + id1 + "\" value=\"Table_" + id1 + "\" " + tableCheck + ">";
                                    d1_st += "<label class=\"form-check-label\" for=\"Table_" + id1 + "\">資料表異動</label>";
                                    d1_st += "</div>";
                                    break;
                                case "Review":
                                    d1_st += "<div class=\"form-check form-check-inline\">";
                                    d1_st += "<input class=\"form-check-input actionCheck\" type=\"checkbox\" id=\"Review_" + id1 + "\" value=\"Review_" + id1 + "\" " + reviewCheck + ">";
                                    d1_st += "<label class=\"form-check-label\" for=\"Review_" + id1 + "\">覆核</label>";
                                    d1_st += "</div>";
                                    break;
                                case "Upload":
                                    d1_st += "<div class=\"form-check form-check-inline\">";
                                    d1_st += "<input class=\"form-check-input actionCheck\" type=\"checkbox\" id=\"Upload_" + id1 + "\" value=\"Upload_" + id1 + "\" " + uploadCheck + ">";
                                    d1_st += "<label class=\"form-check-label\" for=\"Upload_" + id1 + "\">上傳</label>";
                                    d1_st += "</div>";
                                    break;
                                case "Download":
                                    d1_st += "<div class=\"form-check form-check-inline\">";
                                    d1_st += "<input class=\"form-check-input actionCheck\" type=\"checkbox\" id=\"Download_" + id1 + "\" value=\"Download_" + id1 + "\" " + downloadCheck + ">";
                                    d1_st += "<label class=\"form-check-label\" for=\"Download_" + id1 + "\">下載</label>";
                                    d1_st += "</div>";
                                    break;
                                default:
                                    break;
                            }
                        }
                        d1_st += "</div>";
                    }
                }

                Lit_Permission.Text = d1_st;
            }
        }
        catch (Exception e)
        {
            throw e;
            //throw;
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
    /// 載入[群組權限]子項目
    /// </summary>
    /// <param name="parentId">id</param>
    /// <param name="title">群組名稱</param>
    public string Load_MenuChild(string parentId, string title, string account)
    {
        List<MenuClass> menuList2 = new List<MenuClass>();
        string d3_sql = @"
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

        // Cho phép fallback hay không (true = có; false = chỉ đọc Cat=2)
        bool fallbackToGroup = true;

        for (int i = 0; i < menuList2.Count; i++)
        {
            string id = menuList2[i].id;
            string name = menuList2[i].name;
            string action = menuList2[i].action;

            if (string.IsNullOrEmpty(action))
            {
                // Không có action → kiểm tra cấp con
                d1_st += "<div class=\"card-header rounded-0 custom-card p-0\">";
                d1_st += "<div class=\"cardTab\">";
                d1_st += "<span class=\"cardTab_Text\">";
                d1_st += "<label for=\"\">" + name + "</label>";
                d1_st += "</span>";
                d1_st += "</div>";
                d1_st += "</div>";
                d1_st += Load_MenuChild(id, title, account);
            }
            else
            {
                // —— Ưu tiên Cat=2 (user), nếu không có & cho phép thì fallback Cat=1 (group) ——
                string searchCheck = "", addCheck = "", editCheck = "", delCheck = "", tableCheck = "", reviewCheck = "", uploadCheck = "", downloadCheck = "";

                // Thử đọc Cat=2
                string sqlUser = @"
                SELECT Permissions_Search,Permissions_Add,Permissions_Edit,Permissions_Del,Permissions_Table, Permissions_Review, Permissions_Upload, Permissions_Download
                FROM dk_Permissions
                WHERE Permissions_Title = @Account AND Permissions_MenuId = @MenuId AND Permissions_Cat = 2";

                bool hasUser = false;
                DB_Action permissions = new DB_Action();
                permissions.SQL_command = sqlUser;
                permissions.Paramet_cm.Clear();
                permissions.Paramet_cm.Add("@Account", account);
                permissions.Paramet_cm.Add("@MenuId", id);
                permissions.DB_dr = permissions.DataReaderDB_parameters(permissions.SQL_command, permissions.Paramet_cm);
                if (permissions.DB_dr.Read())
                {
                    hasUser = true;
                    string s = permissions.DB_dr["Permissions_Search"].ToString();
                    string a = permissions.DB_dr["Permissions_Add"].ToString();
                    string e = permissions.DB_dr["Permissions_Edit"].ToString();
                    string dlt = permissions.DB_dr["Permissions_Del"].ToString();
                    string t = permissions.DB_dr["Permissions_Table"].ToString();
                    string r = permissions.DB_dr["Permissions_Review"] == null ? "0" : permissions.DB_dr["Permissions_Review"].ToString();
                    string u = permissions.DB_dr["Permissions_Upload"].ToString();
                    string d = permissions.DB_dr["Permissions_Download"].ToString();



                    searchCheck = (s == "1") ? "checked" : "";
                    addCheck = (a == "1") ? "checked" : "";
                    editCheck = (e == "1") ? "checked" : "";
                    delCheck = (dlt == "1") ? "checked" : "";
                    tableCheck = (t == "1") ? "checked" : "";
                    reviewCheck = (r == "1") ? "checked" : "";
                    uploadCheck = (u == "1") ? "checked" : "";
                    downloadCheck = (d == "1") ? "checked" : "";


                }
                permissions.DataReader_Dispose();

                // Fallback Cat=1 nếu không có Cat=2
                if (!hasUser && fallbackToGroup && !string.IsNullOrEmpty(title))
                {
                    string sqlGrp = @"
                    SELECT Permissions_Search,Permissions_Add,Permissions_Edit,Permissions_Del,Permissions_Table, Permissions_Review, Permissions_Upload, Permissions_Download
                    FROM dk_Permissions
                    WHERE Permissions_Title = @GroupTitle AND Permissions_MenuId = @MenuId AND Permissions_Cat = 1";

                    DB_Action permGrp = new DB_Action();
                    permGrp.SQL_command = sqlGrp;
                    permGrp.Paramet_cm.Clear();
                    permGrp.Paramet_cm.Add("@GroupTitle", title);
                    permGrp.Paramet_cm.Add("@MenuId", id);
                    permGrp.DB_dr = permGrp.DataReaderDB_parameters(permGrp.SQL_command, permGrp.Paramet_cm);
                    if (permGrp.DB_dr.Read())
                    {
                        string s = permGrp.DB_dr["Permissions_Search"].ToString();
                        string a = permGrp.DB_dr["Permissions_Add"].ToString();
                        string e = permGrp.DB_dr["Permissions_Edit"].ToString();
                        string dlt = permGrp.DB_dr["Permissions_Del"].ToString();
                        string t = permGrp.DB_dr["Permissions_Table"].ToString();
                        string r = permGrp.DB_dr["Permissions_Review"] == null ? "0" : permGrp.DB_dr["Permissions_Review"].ToString();
                        string u = permGrp.DB_dr["Permissions_Upload"].ToString();
                        string d = permGrp.DB_dr["Permissions_Download"].ToString();



                        searchCheck = (s == "1") ? "checked" : "";
                        addCheck = (a == "1") ? "checked" : "";
                        editCheck = (e == "1") ? "checked" : "";
                        delCheck = (dlt == "1") ? "checked" : "";
                        tableCheck = (t == "1") ? "checked" : "";
                        reviewCheck = (r == "1") ? "checked" : "";
                        uploadCheck = (u == "1") ? "checked" : "";
                        downloadCheck = (d == "1") ? "checked" : "";


                    }
                    permGrp.DataReader_Dispose();
                }

                // Render checkbox — dùng đúng id cho value/for
                d1_st += "<div class=\"groupCheck\" id=\"" + id + "\">";
                d1_st += "<label for=\"\">" + name + "</label>";
                string[] str = action.Split(',');
                for (int k = 0; k < str.Length; k++)
                {
                    string item = str[k];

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
                            d1_st += "<label class=\"form-check-label\" for=\"Review_" + id + "\">覆核</label>";
                            d1_st += "</div>";
                            break;
                        case "Upload":
                            d1_st += "<div class=\"form-check form-check-inline\">";
                            d1_st += "<input class=\"form-check-input actionCheck\" type=\"checkbox\" id=\"Upload_" + id + "\" value=\"Upload_" + id + "\" " + uploadCheck + ">";
                            d1_st += "<label class=\"form-check-label\" for=\"Upload_" + id + "\">上傳</label>";
                            d1_st += "</div>";
                            break;
                        case "Download":
                            d1_st += "<div class=\"form-check form-check-inline\">";
                            d1_st += "<input class=\"form-check-input actionCheck\" type=\"checkbox\" id=\"Download_" + id + "\" value=\"Download_" + id + "\" " + downloadCheck + ">";
                            d1_st += "<label class=\"form-check-label\" for=\"Download_" + id + "\">下載</label>";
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
            Load_Permissions(groupId, account);
            Load_Link_LineID(account);

        }
        catch (Exception e)
        {
            throw e;
            //throw;   // đừng dùng throw e;
        }
    }


    /// <summary>
    /// 載入[群組]項目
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
        string groupId = GroupList.SelectedValue.ToString();
        Load_Permissions(groupId, id);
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


    /// <summary>
    /// [帳號權限]存檔
    /// </summary>
    [WebMethod]
    public static string Save(Dictionary<string, object> postData)
    {
        string account = ""; // lấy account từ cookie
        HttpCookie loginCookie = HttpContext.Current.Request.Cookies["LoginUser"];

        // Kiểm tra cookie có tồn tại không và có chứa key "Account" không
        if (loginCookie != null && !string.IsNullOrEmpty(loginCookie.Values["Account"]))
        {
            // Framework đã tự động URL-decode giá trị trong collection .Values
            account = loginCookie.Values["Account"];
        }

        Now_date time_st = new Now_date(); //系統時間

        try
        {
            //string id = postData.Values.First().ToString();
            //string group = postData.ElementAt(1).Value.ToString();
            //var jsonData = new JavaScriptSerializer().Serialize(postData.Values.Last());

            // giữ nguyên thứ tự cũ, nhưng bổ sung lấy thêm tên & mật khẩu khi tạo mới
            string id = postData.Values.First().ToString();                  // USR001
            string group = postData.ElementAt(1).Value?.ToString() ?? "";    // GroupId
            var jsonData = new JavaScriptSerializer().Serialize(postData.Values.Last()); // mảng quyền
            //var jsonData = new JavaScriptSerializer().Serialize(
            //    postData.ContainsKey("detail") ? postData["detail"] : postData.Values.Last()
            //);

            // optional fields khi tạo mới:
            string userid = GetFrom(postData, "USR001", "id", "id");
            string name = GetFrom(postData, "USR002", "name", "name");
            string pass = GetFrom(postData, "txtpass", "password", "pass");
            string conf = GetFrom(postData, "txtconfirmpass", "confirm", "confirmpass");
            // 2) Hash theo đúng login
            //string pwdHash = MD5Hash("*" + name + "_" + pass + "*",32);
            string pwdHash = ToMD5("*" + userid + "_" + pass + "*");
            string returnStr = "";

            //if (isWork == "True")
            //    isWork = "1";
            //else if (isWork == "False")
            //    isWork = "0";


            //更新群組
            //string update_sql = "";
            //DB_Action update = new DB_Action();
            //update.Paramet_cm.Clear();
            //update.Paramet_cm.Add("@USR001", id);
            //update.Paramet_cm.Add("@USR_GroupId", group);

            //update_sql = @"UPDATE BASUSR SET USR_GroupId=@USR_GroupId WHERE USR001=@USR001";

            //update.SQL_command = update_sql;
            //update.DB_dr = update.DataReaderDB_parameters(update.SQL_command, update.Paramet_cm);

            // 1) Nếu user chưa tồn tại ⇒ INSERT mới vào BASUSR
            if (!AccountExists(id))
            {
                // tối thiểu cần tên & mật khẩu (tuỳ chính sách bạn)
                if (string.IsNullOrWhiteSpace(name))
                    return "請輸入名稱(USR002)";
                if (string.IsNullOrWhiteSpace(pass) || string.IsNullOrWhiteSpace(conf))
                    return "請輸入密碼與確認密碼";
                if (!string.Equals(pass, conf))
                    return "密碼與確認密碼不一致";

                // TODO: nếu cột mật khẩu không phải USR003, đổi tên cột cho đúng
                // TRONG NHÁNH INSERT (không có Request["id"]) – thay chuỗi SQL và thêm @USD001
                string insertUserSql = @"
                            BEGIN TRY
                                BEGIN TRAN
                                    INSERT INTO BASUSR(USR001, USR002, USR004, USR010, USR011, USR351, USR901, USR902, USR903, USR904, USR350)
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
                //ins.Paramet_cm.Add("@USR002", id);

                ins.Paramet_cm.Add("@USR011", id);

                ins.Paramet_cm.Add("@USR002", name);
                ins.Paramet_cm.Add("@USR004", pwdHash);   // MD5 32 ký tự cho USR004
                ins.Paramet_cm.Add("@USR350", group ?? "1");

                ins.Paramet_cm.Add("@USR901", account);                   // ví dụ: dùng cùng mã với USR001
                ins.Paramet_cm.Add("@USR902", time_st.Now_st());
                ins.Paramet_cm.Add("@USR903", account);                   // ví dụ: dùng cùng mã với USR001
                ins.Paramet_cm.Add("@USR904", time_st.Now_st());

                ins.Paramet_cm.Add("@USD001", id);                   // ví dụ: dùng cùng mã với USR001
                ins.Paramet_cm.Add("@USD002", name);                   // ví dụ: dùng cùng mã với USR001

                ins.SQL_command = insertUserSql;
                ins.DB_dr = ins.DataReaderDB_parameters(ins.SQL_command, ins.Paramet_cm);
            }
            else
            {
                // 2) User đã tồn tại ⇒ UPDATE group (giữ logic cũ)
                string update_sql = @"UPDATE BASUSR SET USR350=@USR350 WHERE USR001=@USR001";
                DB_Action update = new DB_Action();
                update.Paramet_cm.Clear();
                update.Paramet_cm.Add("@USR001", id);
                update.Paramet_cm.Add("@USR350", group);
                update.SQL_command = update_sql;
                update.DB_dr = update.DataReaderDB_parameters(update.SQL_command, update.Paramet_cm);

                // (tuỳ chọn) nếu bạn muốn cho phép đổi tên / mật khẩu khi update:
                // nếu có 'name' hoặc 'pass' gửi lên thì update thêm:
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
                    //u2.Paramet_cm.Add("@USR004", MD5Hash(pass, 32));
                    u2.Paramet_cm.Add("@USR004", pwdHash);

                    u2.SQL_command = "UPDATE BASUSR SET USR004=@USR004 WHERE USR001=@USR001";
                    u2.DB_dr = u2.DataReaderDB_parameters(u2.SQL_command, u2.Paramet_cm);
                }
            }

            //將JSON轉為JArray
            JArray arrayData = JArray.Parse(jsonData);

            //檢查是否存在
            if (!IsExist(id))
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
            else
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
        //string account = ""; // lấy account từ cookie
        //HttpCookie loginCookie = HttpContext.Current.Request.Cookies["LoginUser"];

        //// Kiểm tra cookie có tồn tại không và có chứa key "Account" không
        //if (loginCookie != null && !string.IsNullOrEmpty(loginCookie.Values["Account"]))
        //{
        //    // Framework đã tự động URL-decode giá trị trong collection .Values
        //    account = loginCookie.Values["Account"];
        //}

        Now_date time_st = new Now_date(); //系統時間

        try
        {
            // Giữ đúng “phong cách” hàm Save: lấy theo thứ tự phần tử trong Dictionary
            string id = postData.Values.First().ToString();
            string group = postData.ElementAt(1).Value.ToString();
            var jsonData = new JavaScriptSerializer().Serialize(postData.Values.Last());

            string name = GetFrom(postData, "USR002", "name", "usr002");
            string userid = GetFrom(postData, "USR001", "id", "id");

            string pass = GetFrom(postData, "txtpass", "password", "pass");
            string conf = GetFrom(postData, "txtconfirmpass", "confirm", "confirmpass");
            //string pwdHash = MD5Hash("*" + name + "_" + pass + "*", 32);
            string pwdHash = ToMD5("*" + userid + "_" + pass + "*");

            if (string.IsNullOrWhiteSpace(pass) || string.IsNullOrWhiteSpace(conf))
                return "請輸入密碼與確認密碼";
            if (!string.Equals(pass, conf))
                return "密碼與確認密碼不一致";

            // 1) Cập nhật Group cho user
            string update_sql = "";
            DB_Action update = new DB_Action();
            update.Paramet_cm.Clear();
            update.Paramet_cm.Add("@USR001", id);
            update.Paramet_cm.Add("@USR350", group);

            update_sql = @"UPDATE BASUSR SET USR350=@USR350 WHERE USR001=@USR001";
            update.SQL_command = update_sql;
            update.DB_dr = update.DataReaderDB_parameters(update.SQL_command, update.Paramet_cm);

            // (tuỳ chọn) cập nhật tên nếu có
            //string name = GetFrom(postData, "USR002", "name", "usr002");
            if (!string.IsNullOrWhiteSpace(name))
            {
                var u1 = new DB_Action();
                u1.Paramet_cm.Clear();
                u1.Paramet_cm.Add("@USR001", id);
                u1.Paramet_cm.Add("@USR002", name);
                u1.SQL_command = "UPDATE BASUSR SET USR002=@USR002 WHERE USR001=@USR001";
                u1.DB_dr = u1.DataReaderDB_parameters(u1.SQL_command, u1.Paramet_cm);
            }

            // Lấy hash hiện tại trong DB
            string currentHash = GetCurrentPasswordHash(id);

            // Quyết định đổi password hay không
            bool wantChange = !string.IsNullOrWhiteSpace(pass);
            // Trường hợp bạn bind sẵn USR004 vào textbox: pass == currentHash => KHÔNG đổi
            bool sameAsCurrent = !string.IsNullOrEmpty(currentHash)
                                 && string.Equals(pass, currentHash, StringComparison.OrdinalIgnoreCase);


            if (wantChange && !sameAsCurrent)
            {
                if (string.IsNullOrWhiteSpace(conf))
                    return "請輸入確認密碼";
                if (!string.Equals(pass, conf))
                    return "密碼與確認密碼不一致";

                // Đổi mật khẩu: hash mới và cập nhật USR004
                var u2 = new DB_Action();
                u2.Paramet_cm.Clear();
                u2.Paramet_cm.Add("@USR001", id);
                //u2.Paramet_cm.Add("@USR004", MD5Hash(pass, 32));  // cùng chuẩn MD5 32 ký tự bạn đang dùng
                u2.Paramet_cm.Add("@USR004", pwdHash);

                u2.SQL_command = "UPDATE BASUSR SET USR004=@USR004 WHERE USR001=@USR001";
                u2.DB_dr = u2.DataReaderDB_parameters(u2.SQL_command, u2.Paramet_cm);
            }
            // cập nhật mật khẩu nếu người dùng nhập mới và xác nhận khớp → MD5 32 ký tự
            //if (!string.IsNullOrWhiteSpace(pass) && pass == conf)
            //{
            //    var u2 = new DB_Action();
            //    u2.Paramet_cm.Clear();
            //    u2.Paramet_cm.Add("@USR001", id);
            //    u2.Paramet_cm.Add("@USR004", pwdHash);
            //    u2.SQL_command = "UPDATE BASUSR SET USR004=@USR004 WHERE USR001=@USR001";
            //    u2.DB_dr = u2.DataReaderDB_parameters(u2.SQL_command, u2.Paramet_cm);
            //}



            // 2) Parse mảng quyền chi tiết
            JArray arrayData = JArray.Parse(jsonData);

            // 3) Upsert từng menu quyền vào dk_Permissions (Permissions_Cat = 2)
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

                string search = ToBit(arrayData[i]["search"]?.ToString());
                string add = ToBit(arrayData[i]["add"]?.ToString());
                string edit = ToBit(arrayData[i]["edit"]?.ToString());
                string del = ToBit(arrayData[i]["del"]?.ToString());
                string table = ToBit(arrayData[i]["table"]?.ToString());
                string review = ToBit(arrayData[i]["review"]?.ToString());
                string upload = ToBit(arrayData[i]["upload"]?.ToString());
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





    // kiểm tra user đã tồn tại trong BASUSR chưa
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

    // lấy giá trị mềm dẻo từ postData (không chắc key client gửi là gì)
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

    // MD5 giống VB: code=16 trả 16 ký tự (8..23), code=32 trả đủ 32 ký tự
    //private static string MD5Hash(string str, int code = 32)
    //{
    //    if (string.IsNullOrEmpty(str))
    //        return "00000000000000000000000000000000";

    //    // .NET Framework: hợp lệ. (Nếu bạn dùng .NET Core/5+, mình sẽ đưa bản thay thế thuần MD5.Create)
    //    string md5 = FormsAuthentication
    //        .HashPasswordForStoringInConfigFile(str, "MD5")
    //        .ToLowerInvariant().ToUpper();

    //    if (code == 16) return md5.Substring(8, 16);
    //    if (code == 32) return md5;
    //    return "00000000000000000000000000000000";
    //}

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



}
