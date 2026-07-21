using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
//using OlympusProject.App_Code;


public partial class WUC_LeftMenu : System.Web.UI.UserControl
{
    List<MenuClass> menuList = new List<MenuClass>();

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            this.Lit_Menu.Text = LoadMenu();
        }
    }


    /// <summary>
    /// 載入[目錄]
    /// </summary>
    public string LoadMenu()
    {
        try
        {
            string d1_sql = "";
            d1_sql = @"
                SELECT Menu_id,Menu_Name,Menu_Path,Menu_Icon, Menu_AuditingTitle  FROM dk_Menu
                WHERE Menu_IsWork = 1 AND Menu_ParentId = 0
                ORDER BY Menu_Ord";

            string d1_st = "";
            //string JS_st = "";
            //JS_st += @"<script>";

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
                menu.path = d1.DB_dr["Menu_Path"].ToString();
                menu.icon = d1.DB_dr["Menu_Icon"].ToString();
                menu.lang = d1.DB_dr["Menu_AuditingTitle"].ToString(); // key for change language

                menuList.Add(menu);
            }
            d1.DataReader_Dispose();

            for (int i = 0; i < menuList.Count; i++)
            {
                string id = menuList[i].id;
                string name = menuList[i].name;
                string path = menuList[i].path;
                string icon = menuList[i].icon;
                string scroll = menuList[i].path;
                string lan = menuList[i].lang;


                if (scroll.Contains("Requisitions.aspx"))
                    scroll = scroll.Replace("Requisitions.aspx?form=", "R_");
                else if (scroll.Contains(".aspx"))
                    scroll = scroll.Replace(".aspx", "");

                d1_st += "<li>";

                if (path != "")
                    d1_st += "<a id=\"" + path + "\" class=\"feat-btn\" data-scroll-to=\"" + scroll + "\">";
                else
                    d1_st += "<a class=\"feat-btn\">";

                //d1_st += "<img src=\"images/" + icon + "\" /><span class=\"fw-bold fs-17 align-middle ps-1\">" + name + "</span>";
                d1_st += "<img src=\"images/" + icon + "\" width=\"30\" />" +
                //"<span class=\"fw-bold fs-17 align-middle ps-1\" data-i18n=\"WUC_LeftMenu:menu." + id + "\">" + name + "</span>";
                "<span class=\"fw-bold fs-17 align-middle ps-1\" data-i18n=\"WUC_LeftMenu:" + lan + "\">" + name + "</span>";


                d1_st += "</a>";

                d1_st += HasChild(id);

                d1_st += "</li>";
            }

            //JS_st += @"
            //</script>";

            //Required_JS.Text = JS_st;

            return d1_st;

        }
        catch (Exception e)
        {
            return e.Message.ToString();
            throw;
        }
    }


    /// <summary>
    /// 檢查是否有[子目錄]
    /// </summary>
    /// <param name="parentId">父節點</param>
    public string HasChild(string parentId)
    {
        string d1_sql = "";
        d1_sql = @"
            SELECT * FROM dk_Menu
            WHERE Menu_IsWork = 1
            AND Menu_ParentId = @parentId
            ORDER BY Menu_Ord";

        string d1_st = "";

        DB_Action d1 = new DB_Action();
        d1.SQL_command = d1_sql;
        d1.Paramet_cm.Clear();
        d1.Paramet_cm.Add("@parentId", parentId);
        d1.DB_dr = d1.DataReaderDB_parameters(d1.SQL_command, d1.Paramet_cm);

        d1_st += "<ul class=\"menu menu-file mt-2 feat-show\">";
        while (d1.DB_dr.Read())
        {
            string id = d1.DB_dr["Menu_id"].ToString();
            string name = d1.DB_dr["Menu_Name"].ToString();
            string path = d1.DB_dr["Menu_Path"].ToString();
            string ord = d1.DB_dr["Menu_Ord"].ToString();
            string icon = d1.DB_dr["Menu_Icon"].ToString();
            string scroll = d1.DB_dr["Menu_Path"].ToString();
            string lang = d1.DB_dr["Menu_AuditingTitle"].ToString();



            if (scroll.Contains("Requisitions.aspx"))
                scroll = scroll.Replace("Requisitions.aspx?form=", "R_");
            else if (scroll.Contains(".aspx"))
                scroll = scroll.Replace(".aspx", "");

            d1_st += "<li>";

            if (path != "")
                d1_st += "<a id=\"" + path + "\" class=\"feat-btn\" data-scroll-to=\"" + scroll + "\">";
            else
                d1_st += "<a class=\"feat-btn\">";

            //d1_st += "<img src=\"images/" + icon + "\" width=\"30\" /><span class=\"fw-bold fs-17 align-middle ps-1\"> " + name + "</span>";
            d1_st += "<img src=\"images/" + icon + "\" width=\"30\" />" +
            //"<span class=\"fw-bold fs-17 align-middle ps-1\" data-i18n=\"WUC_LeftMenu:menu." + id + "\">" + name + "</span>";
            "<span class=\"fw-bold fs-17 align-middle ps-1\" data-i18n=\"WUC_LeftMenu:" + lang + "\">" + name + "</span>";


            d1_st += "</a>";

            d1_st += HasChild(id);

            d1_st += "</li>";
        }
        d1.DataReader_Dispose();
        d1_st += "</ul>";

        return d1_st;
    }


}
