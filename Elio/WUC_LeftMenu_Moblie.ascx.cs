using System;
using System.Collections.Generic;
using System.Text;
using System.Web.UI;

public partial class WUC_LeftMenu_Moblie : System.Web.UI.UserControl
{
    // Class chứa dữ liệu menu (Dùng nội bộ để tránh lỗi thiếu class)
    public class MobileMenuData
    {
        public string id { get; set; }
        public string name { get; set; }
        public string path { get; set; }
        public string icon { get; set; }
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            this.Literal_Menu.Text = LoadMenu();
        }
    }

    /// <summary>
    /// Tải danh sách Menu cấp cha (Parent)
    /// </summary>
    public string LoadMenu()
    {
        try
        {
            StringBuilder html = new StringBuilder();

            string sqlParent = @"
                SELECT Menu_id, Menu_Name, Menu_Path, Menu_Icon 
                FROM dk_Menu
                WHERE Menu_IsWork = 1 AND Menu_ParentId = 0
                ORDER BY Menu_Ord";

            // 1. Lấy dữ liệu vào List
            List<MobileMenuData> parentList = new List<MobileMenuData>();

            DB_Action db = new DB_Action();
            db.SQL_command = sqlParent;
            db.Paramet_cm.Clear();
            db.DB_dr = db.DataReaderDB_parameters(db.SQL_command, db.Paramet_cm);

            while (db.DB_dr.Read())
            {
                parentList.Add(new MobileMenuData
                {
                    id = db.DB_dr["Menu_id"].ToString(),
                    name = db.DB_dr["Menu_Name"].ToString(),
                    path = db.DB_dr["Menu_Path"].ToString(),
                    icon = db.DB_dr["Menu_Icon"].ToString()
                });
            }
            db.DataReader_Dispose(); // Đóng kết nối ngay

            // 2. Duyệt List để tạo HTML
            foreach (var menu in parentList)
            {
                // Lấy HTML menu con
                string childHtml = GetChildHtml(menu.id);
                bool hasChild = !string.IsNullOrEmpty(childHtml);

                html.Append("<li>");

                // Xử lý link: Mobile dùng href để chuyển trang
                string hrefUrl = "javascript:void(0);";
                if (!hasChild && !string.IsNullOrEmpty(menu.path))
                {
                    hrefUrl = menu.path;
                }

                html.AppendFormat("<a href='{0}' class='feat-btn'>", hrefUrl);

                if (!string.IsNullOrEmpty(menu.icon))
                    html.AppendFormat("<img src='images/{0}' width='24' style='margin-right:8px; vertical-align:middle;' />", menu.icon);

                html.AppendFormat("<span class='fw-bold fs-17 align-middle'>{0}</span>", menu.name);

                //if (hasChild)
                //    html.Append("<i class='fa fa-angle-down' style='float:right; margin-top:4px; color:#999;'></i>");

                html.Append("</a>");

                if (hasChild)
                    html.Append(childHtml);

                html.Append("</li>");
            }

            return html.ToString();
        }
        catch (Exception)
        {
            return "";
        }
    }

    /// <summary>
    /// Đệ quy lấy Menu con (Child)
    /// </summary>
    private string GetChildHtml(string parentId)
    {
        StringBuilder sb = new StringBuilder();
        string sqlChild = @"
            SELECT Menu_id, Menu_Name, Menu_Path, Menu_Icon 
            FROM dk_Menu
            WHERE Menu_IsWork = 1 AND Menu_ParentId = @parentId
            ORDER BY Menu_Ord";

        // 1. Lấy dữ liệu con vào List
        List<MobileMenuData> childList = new List<MobileMenuData>();

        DB_Action db = new DB_Action();
        db.SQL_command = sqlChild;
        db.Paramet_cm.Clear();
        db.Paramet_cm.Add("@parentId", parentId);
        db.DB_dr = db.DataReaderDB_parameters(db.SQL_command, db.Paramet_cm);

        while (db.DB_dr.Read())
        {
            childList.Add(new MobileMenuData
            {
                id = db.DB_dr["Menu_id"].ToString(),
                name = db.DB_dr["Menu_Name"].ToString(),
                path = db.DB_dr["Menu_Path"].ToString(),
                icon = db.DB_dr["Menu_Icon"].ToString()
            });
        }
        db.DataReader_Dispose(); // Đóng kết nối ngay

        if (childList.Count == 0) return "";

        // 2. Tạo HTML
        sb.Append("<ul class='menu menu-file mt-2' style='display:none;'>");

        foreach (var item in childList)
        {
            string grandChild = GetChildHtml(item.id);
            bool hasGrandChild = !string.IsNullOrEmpty(grandChild);

            string hrefUrl = "javascript:void(0);";
            if (!hasGrandChild && !string.IsNullOrEmpty(item.path)) hrefUrl = item.path;

            sb.Append("<li>");
            sb.AppendFormat("<a href='{0}' class='feat-btn' style='padding-left:30px;'>", hrefUrl);

            if (!string.IsNullOrEmpty(item.icon))
                sb.AppendFormat("<img src='images/{0}' width='20' style='margin-right:6px; vertical-align:middle;' />", item.icon);

            sb.AppendFormat("<span class='fw-bold fs-17 align-middle'>{0}</span>", item.name);

            if (hasGrandChild)
                sb.Append("<i class='fa fa-angle-down' style='float:right; margin-top:4px; color:#999;'></i>");

            sb.Append("</a>");

            if (hasGrandChild) sb.Append(grandChild);

            sb.Append("</li>");
        }
        sb.Append("</ul>");

        return sb.ToString();
    }
}