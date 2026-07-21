using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Notify_mobile : System.Web.UI.Page
{

    Set_Cookies setCookies = new Set_Cookies();
    tool tools = new tool();

    // 全域：分頁資訊
    private int totalRecords = 0;
    private int totalPages = 0;

    // Account from cookie
    static string af_Account = "";

    // get image name from webconfig
    static string company_logo = ConfigurationManager.AppSettings["Company:Logo"];


    protected void Page_Load(object sender, EventArgs e)
    {

        if (!IsPostBack)
        {

            // 1) 載入分類 
            BindCategories();

            // 2) URL 還原（pageSize / keyword）
            RestoreStateFromUrl();

            // 3) 載入公告（分類 + 關鍵字 + 分頁）
            BindAnnouncements();

            // 4) 麵包屑（行動頁先保留 Literal；若要顯示可在 .aspx 打開）
            UpdateBreadcrumb();
        }
    }


    // Button logout
    [WebMethod]
    public static string DoLogout()
    {

        Set_Cookies setCookies = new Set_Cookies();
        setCookies.RemoveCookie("LoginUser", "Account");
        setCookies.RemoveCookie("LoginUser", "Name");
        setCookies.RemoveCookie("LoginUser", ""); //清除cookie集合

        //HttpContext.Current.Session.Clear();
        //HttpContext.Current.Session.Abandon();
        return "ok";
    }

    // This function cuurent not in use
    protected void btnLogout_Click(object sender, EventArgs e)
    {
        string lang = GetLangFromCookie();
        string msg = "";

        setCookies.RemoveCookie("LoginUser", "Account");
        setCookies.RemoveCookie("LoginUser", "Name");
        setCookies.RemoveCookie("LoginUser", ""); //清除cookie集合

        switch (lang)
        {
            case "zh":
                msg = "登出成功！";
                break;
            case "en":
                msg = "Logout Success!";
                break;
            case "vi":
                msg = "Đăng xuất thành công!";
                break;
            default:
                msg = "Logout Success!";
                break;
        }

        tools.HtmEnd(msg, 2, "login.aspx");
    }

    private string GetLangFromCookie()
    {
        HttpCookie cookie = Request.Cookies["lang"];
        return cookie != null ? cookie.Value : "en"; // mặc định en
    }



    /// <summary>
    /// 麵包屑顯示（此頁暫不顯示，僅設值）
    /// </summary>
    private void UpdateBreadcrumb()
    {
        string selectedCategory = Request.QueryString["category"] ?? "all";
        string categoryName = "最新公告";
        if (!selectedCategory.Equals("all", StringComparison.OrdinalIgnoreCase))
        {
            DB_Action d1 = new DB_Action();
            d1.SQL_command = "SELECT TOP 1 NotifyCategory_Name FROM dk_NotifyCategory WHERE NotifyCategory_Code = @CategoryCode";
            d1.Paramet_cm.Add("@CategoryCode", selectedCategory);
            SqlDataReader reader = d1.DataReaderDB_parameters(d1.SQL_command, d1.Paramet_cm);
            if (reader.Read())
            {
                categoryName = reader["NotifyCategory_Name"].ToString();
            }
            reader.Close();
        }
        ltrCategoryBreadcrumb.Text = HttpUtility.HtmlEncode(categoryName);
    }

    /// <summary>
    /// 載入分類清單（插入「最新公告」= all），並標示 IsActive；同時更新頁面標題
    /// </summary>
    private void BindCategories()
    {
        ltrCategoryTitle.Text = "<span data-i18n='latestAnn'>最新公告</span>";

        //get account from cookie
        string accountFromCookie = setCookies.GetFromCookie("LoginUser", "Account");

        if (!string.IsNullOrEmpty(accountFromCookie))
        {
            af_Account = accountFromCookie; // Set it to af_Account
        }

        DB_Action d1 = new DB_Action();
        //d1.SQL_command = @"
        //    SELECT NotifyCategory_Code AS CategoryCode, NotifyCategory_Name AS CategoryName 
        //    FROM dk_NotifyCategory 
        //    WHERE NotifyCategory_Status = 1 
        //    ORDER BY NotifyCategory_SortOrder";
        d1.SQL_command = @"
            SELECT A.NotifyCategory_Code AS CategoryCode, A.NotifyCategory_Name AS CategoryName  
            FROM dk_NotifyCategory A JOIN BASUSR B ON B.USR005 = A.NotifyCategory_DepartmentID
            WHERE NotifyCategory_Status = 1 AND B.USR011 = @account";
        d1.Paramet_cm.Clear();
        d1.Paramet_cm.Add("@account", af_Account);

        SqlDataReader reader = d1.DataReaderDB_parameters(d1.SQL_command, d1.Paramet_cm);

        DataTable dt = new DataTable();
        dt.Load(reader);

        // 插入「最新公告」
        DataRow dr = dt.NewRow();
        dr["CategoryCode"] = "all";
        //dr["CategoryName"] = "最新公告";
        dr["CategoryName"] = "<span data-i18n='latestAnn'>最新公告</span>";
        dt.Rows.InsertAt(dr, 0);

        // 加入 IsActive 欄位
        if (!dt.Columns.Contains("IsActive"))
            dt.Columns.Add("IsActive", typeof(bool));

        //string selectedCategory = Request.QueryString["category"] ?? "all";
        string rawCategory = Request.QueryString["category"];
        string selectedCategory = string.IsNullOrWhiteSpace(rawCategory)
            ? "all"
            : rawCategory.Trim();

        foreach (DataRow row in dt.Rows)
        {

            if (row["CategoryCode"].ToString().Equals(selectedCategory, StringComparison.OrdinalIgnoreCase))
            {
                row["IsActive"] = true;
                // 更新右側頁面標題
                if (selectedCategory == "all")
                {
                    ltrCategoryTitle.Text = "<span data-i18n='latestAnn'></span>";
                }
                else
                {
                    ltrCategoryTitle.Text = row["CategoryName"].ToString();

                }
            }
            else
            {
                row["IsActive"] = false;
            }

        }

        // 綁定到（隱藏）桌機 repeater 與手機面板 repeater
        //rptCategories.DataSource = dt;
        //rptCategories.DataBind();

        rptCategories_Mobile.DataSource = dt;
        rptCategories_Mobile.DataBind();
    }

    /// <summary>
    /// 從 URL 還原 pageSize 與 keyword
    /// </summary>
    private void RestoreStateFromUrl()
    {
        var ps = Request.QueryString["pageSize"];
        if (!string.IsNullOrEmpty(ps) && ddlPageSize.Items.FindByValue(ps) != null)
        {
            ddlPageSize.SelectedValue = ps;
        }

        var kw = Request.QueryString["keyword"];
        if (!string.IsNullOrEmpty(kw))
        {
            txtKeyword.Text = kw;
        }
    }

    /// <summary>
    /// 依分類/關鍵字做分頁查詢，產生列表與分頁列
    /// </summary>
    private void BindAnnouncements()
    {
        int pageSize = Convert.ToInt32(ddlPageSize.SelectedValue);
        string keyword = txtKeyword.Text.Trim();
        string category = Request.QueryString["category"] ?? "all";

        int pageIndex = 1;
        if (!string.IsNullOrEmpty(Request.QueryString["page"]))
        {
            int.TryParse(Request.QueryString["page"], out pageIndex);
        }
        if (pageIndex < 1) pageIndex = 1;

        // WHERE 與參數
        string whereClause = " WHERE NotifyPublished_IsPublished = 1 ";
        string whereForCount = " WHERE n.NotifyPublished_IsPublished = 1 ";

        DB_Action dbParams = new DB_Action();

        if (!string.IsNullOrEmpty(category) && !category.Equals("all", StringComparison.OrdinalIgnoreCase))
        {
            whereClause += " AND NotifyPublished_CategoryCode = @CategoryCode ";
            whereForCount += " AND n.NotifyPublished_CategoryCode = @CategoryCode";
            dbParams.Paramet_cm.Add("@CategoryCode", category);
        }
        else
        {
            // 最新公告 → chỉ lấy category có IDPTY = 0
            whereClause += " AND nc.NotifyCategory_DepartmentID = '0'";
            whereForCount += " AND nc.NotifyCategory_DepartmentID = '0'";
        }

        if (!string.IsNullOrEmpty(keyword))
        {
            whereClause += " AND NotifyPublished_Title LIKE @Keyword ";
            whereForCount += " AND n.NotifyPublished_Title LIKE @Keyword";
            dbParams.Paramet_cm.Add("@Keyword", "%" + keyword + "%");
        }

        // 計數
        //string countSql = "SELECT COUNT(NotifyPublished_ID) FROM dk_NotifyPublished" + whereClause;
        string countSql = "SELECT COUNT(n.NotifyPublished_ID) " +
            "FROM dk_NotifyPublished n " +
            "JOIN dk_NotifyCategory nc ON nc.NotifyCategory_Code = n.NotifyPublished_CategoryCode" + whereForCount;
        DB_Action dbCounter = new DB_Action();
        dbCounter.SQL_command = countSql;
        dbCounter.Paramet_cm = dbParams.Paramet_cm;
        SqlDataReader countReader = dbCounter.DataReaderDB_parameters(dbCounter.SQL_command, dbCounter.Paramet_cm);
        if (countReader.Read())
        {
            totalRecords = Convert.ToInt32(countReader[0]);
        }
        countReader.Close();
        totalPages = (int)Math.Ceiling((double)totalRecords / pageSize);

        // 分頁資料
        //string selectSql = string.Format(@"
        //WITH PagedResults AS (
        //    SELECT 
        //        n.NotifyPublished_ID, 
        //        n.NotifyPublished_Title, 
        //        n.NotifyPublished_CreatedBy,
        //        n.NotifyPublished_PublishDate, 
        //        n.NotifyPublished_ViewCount,
        //        n.NotifyPublished_CategoryCode,
        //        ROW_NUMBER() OVER (ORDER BY n.NotifyPublished_PublishDate DESC, n.NotifyPublished_ID DESC) AS RowNum,
        //        u.USR002 AS CreatedByName  
        //    FROM dk_NotifyPublished n
        //    JOIN BASUSR u ON u.USR011 = n.NotifyPublished_CreatedBy
        //    JOIN dk_NotifyCategory nc ON nc.NotifyCategory_Code = n.NotifyPublished_CategoryCode
        //    {0}
        //)
        //SELECT * 
        //FROM PagedResults 
        //WHERE RowNum BETWEEN @StartRow AND @EndRow", whereClause);

        string selectSql = string.Format(@"
        WITH PagedResults AS (
            SELECT 
                n.NotifyPublished_ID, 
                n.NotifyPublished_Title, 
                n.NotifyPublished_CreatedBy,
                n.NotifyPublished_PublishDate, 
                COUNT(v.NotifyViewLog_NotifyID) AS NotifyPublished_ViewCount,
                n.NotifyPublished_CategoryCode,
                ROW_NUMBER() OVER (
                    ORDER BY n.NotifyPublished_PublishDate DESC, n.NotifyPublished_ID DESC
                ) AS RowNum,
                u.USR002 AS CreatedByName
            FROM dk_NotifyPublished n
            JOIN BASUSR u 
                ON u.USR011 = n.NotifyPublished_CreatedBy
            JOIN dk_NotifyCategory nc 
                ON nc.NotifyCategory_Code = n.NotifyPublished_CategoryCode
            LEFT JOIN dk_NotifyViewLog v
                ON v.NotifyViewLog_NotifyID = n.NotifyPublished_ID
            {0}
            GROUP BY
                n.NotifyPublished_ID, 
                n.NotifyPublished_Title, 
                n.NotifyPublished_CreatedBy,
                n.NotifyPublished_PublishDate, 
                n.NotifyPublished_CategoryCode,
                u.USR002
        )
        SELECT * 
        FROM PagedResults
        WHERE RowNum BETWEEN @StartRow AND @EndRow", whereClause);


        DB_Action dbSelect = new DB_Action();
        dbSelect.SQL_command = selectSql;
        dbSelect.Paramet_cm = dbParams.Paramet_cm;
        dbSelect.Paramet_cm.Add("@StartRow", ((pageIndex - 1) * pageSize + 1).ToString());
        dbSelect.Paramet_cm.Add("@EndRow", (pageIndex * pageSize).ToString());

        SqlDataReader dataReader = dbSelect.DataReaderDB_parameters(dbSelect.SQL_command, dbSelect.Paramet_cm);
        rptAnnouncements.DataSource = dataReader;
        rptAnnouncements.DataBind();
        dataReader.Close();

        // 空資料提示
        if (rptAnnouncements.Items.Count == 0)
        {
            //ltrEmptyMessage.Text = "<tr><td colspan='4' style='text-align:center; padding: 20px;'>查無資料 (No data found)</td></tr>";
            ltrEmptyMessage.Text = "<tr><td colspan='4' style='text-align:center; padding: 20px;'><span data-i18n='nodata'>查無資料 (No data found)</span></td></tr>";

            ltrEmptyMessage.Visible = true;
        }
        else
        {
            ltrEmptyMessage.Visible = false;
        }

        // 產生分頁導覽
        RenderPagination(pageIndex);
    }




    /// <summary>
    /// Repeater 分類點擊（行動面板與隱藏桌機共用）
    /// </summary>
    protected void rptCategories_ItemCommand(object source, RepeaterCommandEventArgs e)
    {
        if (e.CommandName == "SelectCategory")
        {
            string selectedCategory = e.CommandArgument.ToString();
            // 切換分類 → 回第 1 頁，保留 pageSize/keyword
            RedirectWithCurrentState(1, selectedCategory);
        }
    }




    /// <summary>
    /// 關鍵字搜尋：保留目前分類，回第 1 頁
    /// </summary>
    protected void btnSearch_Click(object sender, EventArgs e)
    {
        string category = Request.QueryString["category"] ?? "all";
        RedirectWithCurrentState(1, category);
    }

    /// <summary>
    /// 每頁筆數變更：保留目前分類，回第 1 頁
    /// </summary>
    protected void ddlPageSize_Changed(object sender, EventArgs e)
    {
        string category = Request.QueryString["category"] ?? "all";
        RedirectWithCurrentState(1, category);
    }





    /// <summary>
    /// 依目前狀態組成相對 URL 並重新導向（page/pageSize/category/keyword）
    /// </summary>
    private void RedirectWithCurrentState(int page, string category)
    {
        var qs = HttpUtility.ParseQueryString(string.Empty);
        qs["page"] = page.ToString();
        qs["pageSize"] = ddlPageSize.SelectedValue;

        // ★ Sửa: always set category, kể cả "all"
        if (!string.IsNullOrEmpty(category))
            qs["category"] = category; // bỏ điều kiện != "all"

        if (!string.IsNullOrWhiteSpace(txtKeyword.Text))
        {
            qs["keyword"] = txtKeyword.Text.Trim();
        }
        string appendStr = ConfigurationManager.AppSettings["appendStr"];

        //var target = Request.Path + "?" + qs.ToString();
        var target = ResolveUrl(appendStr + "Notify_mobile.aspx") + "?" + qs.ToString();

        Response.Redirect(target, false);
        Context.ApplicationInstance.CompleteRequest();
    }

    /// <summary>
    /// 產生分頁 HTML（保留既有 QueryString，僅變更 page）
    /// 同時把總頁數寫到 #pager[data-totalpages] 給底部上一頁/下一頁用
    /// </summary>
    private void RenderPagination(int pageIndex)
    {
        if (totalPages <= 0)
        {
            ltrPagination.Text = "";
            // 仍加上 data-totalpages 供 JS 判斷
            AddPagerTotalPagesAttribute(0);
            return;
        }

        var sb = new StringBuilder();

        string appendStr = ConfigurationManager.AppSettings["appendStr"];
        appendStr = appendStr.StartsWith("/") ? "" : appendStr;

        string BuildUrl(int page)
        {
            var qs = HttpUtility.ParseQueryString(Request.QueryString.ToString());
            qs["page"] = page.ToString();
            //return Request.Path + "?" + qs.ToString();
            //return ResolveUrl("~/Notify_mobile.aspx") + "?" + qs.ToString();
            return ResolveUrl(appendStr + "Notify_mobile.aspx") + "?" + qs.ToString();


        }

        if (pageIndex > 1) sb.AppendFormat("<a href='{0}'>&laquo; prev</a> ", BuildUrl(pageIndex - 1));
        for (int i = 1; i <= totalPages; i++)
        {
            if (i == pageIndex) sb.AppendFormat("<span class='current'>{0}</span> ", i);
            else sb.AppendFormat("<a href='{0}'>{1}</a> ", BuildUrl(i), i);
        }
        if (pageIndex < totalPages) sb.AppendFormat("<a href='{0}' class='next'>next &raquo;</a>", BuildUrl(pageIndex + 1));

        ltrPagination.Text = sb.ToString();
        AddPagerTotalPagesAttribute(totalPages);
    }

    /// <summary>
    /// 把總頁數寫入頁面（供行動前端 JS 使用）
    /// </summary>
    private void AddPagerTotalPagesAttribute(int pages)
    {
        // 以 Literal 注入一段簡單腳本，把 data-totalpages 寫入 #pager
        // 若你已在母版/其他處統一處理，也可改成在前端取值。
        string js = @"<script>(function(){ try{ var p=document.getElementById('pager'); if(p){ p.setAttribute('data-totalpages','" + pages.ToString() + @"'); } }catch(e){} })();</script>";
        ltrPagination.Text += js;
    }

    /// <summary>
    /// 行動版詳細頁連結跳轉
    /// </summary>
    protected string BuildDetailUrl(object dataItem)
    {
        // 取出列表資料欄位
        var idObj = DataBinder.Eval(dataItem, "NotifyPublished_ID");
        var catObj = DataBinder.Eval(dataItem, "NotifyPublished_CategoryCode");

        var qs = HttpUtility.ParseQueryString(string.Empty);

        // 必帶：id
        if (idObj != null) qs["id"] = idObj.ToString();

        // 類別：不是 all 才帶，all 可省略
        //if (catObj != null && !string.Equals(catObj.ToString(), "all", StringComparison.OrdinalIgnoreCase))
        //    qs["category"] = catObj.ToString();

        // ★ Sửa: luôn set category kể cả "all"
        if (catObj != null)
            qs["category"] = catObj.ToString(); // bỏ điều kiện != "all"

        // 保留列表狀態：page / pageSize / keyword
        var page = Request.QueryString["page"];
        var pageSize = Request.QueryString["pageSize"];
        var keyword = Request.QueryString["keyword"];

        if (!string.IsNullOrEmpty(page)) qs["page"] = page;
        if (!string.IsNullOrEmpty(pageSize)) qs["pageSize"] = pageSize;
        if (!string.IsNullOrEmpty(keyword)) qs["keyword"] = keyword;

        return "Notify_detail_mobile.aspx" + (qs.Count > 0 ? "?" + qs.ToString() : "");
    }





    // this function will get all id of data after filter, search to a session storage
    [WebMethod]
    public static string GetAnnouncementIds(string category, string keyword)
    {
        string whereClause = " WHERE n.NotifyPublished_IsPublished = 1 ";

        DB_Action dbParams = new DB_Action();

        if (!string.IsNullOrEmpty(category) && !category.Equals("all", StringComparison.OrdinalIgnoreCase))
        {
            whereClause += " AND n.NotifyPublished_CategoryCode = @CategoryCode ";
            dbParams.Paramet_cm.Add("@CategoryCode", category);
        }
        else
        {
            whereClause += " AND nc.NotifyCategory_DepartmentID = '0'";
        }

        if (!string.IsNullOrEmpty(keyword))
        {
            whereClause += " AND n.NotifyPublished_Title LIKE @Keyword ";
            dbParams.Paramet_cm.Add("@Keyword", "%" + keyword + "%");
        }

        string sql = @"
        SELECT n.NotifyPublished_ID
        FROM dk_NotifyPublished n
        JOIN dk_NotifyCategory nc ON nc.NotifyCategory_Code = n.NotifyPublished_CategoryCode
        " + whereClause + @"
        ORDER BY n.NotifyPublished_PublishDate DESC, n.NotifyPublished_ID DESC";

        DB_Action dbSelect = new DB_Action();
        dbSelect.SQL_command = sql;
        dbSelect.Paramet_cm = dbParams.Paramet_cm;

        List<int> ids = new List<int>();
        SqlDataReader reader = dbSelect.DataReaderDB_parameters(dbSelect.SQL_command, dbSelect.Paramet_cm);
        while (reader.Read())
        {
            ids.Add(Convert.ToInt32(reader["NotifyPublished_ID"]));
        }
        reader.Close();

        return new System.Web.Script.Serialization.JavaScriptSerializer().Serialize(ids);
    }




    // This function will render html for left menu | LEFT SIDE 
    [WebMethod]
    public static string GetLeftPanelContent()
    {
        // Lấy thông tin user từ Session
        Set_Cookies setCookies = new Set_Cookies();
        string accountFromCookie = setCookies.GetFromCookie("LoginUser", "Account");
        string username = accountFromCookie;
        string logoUrl = "images/" + company_logo; // đường dẫn logo tuỳ bạn

        var sb = new StringBuilder();

        // Overlay
        sb.Append("<div id='leftPanelOverlay' class='slide-panel-overlay' aria-hidden='true'></div>");

        // Panel
        sb.Append("<div id='leftPanel' class='slide-panel left-panel' role='dialog' aria-modal='true' aria-hidden='true'>");

        // Header
        sb.Append("  <div class='slide-panel__header'>");
        sb.AppendFormat("    <img src='{0}' alt='Logo' style='width:100px; height:30px;' />", logoUrl);
        sb.Append("    <button type='button' class='slide-panel__close' id='btnLeftPanelClose' aria-label='關閉'><i class='fa fa-times'></i></button>");
        sb.Append("  </div>");

        // Body
        sb.Append("  <div class='slide-panel__body'>");
        sb.Append("    <ul class='left-panel-menu'>");
        sb.Append("      <li><a href='#' class='left-panel-menu-item' onclick='setupNotify()'><i class='fa fa-bell'></i><span data-i18n='notify_settings'>Cài đặt thông báo</span></a></li>");
        sb.Append("      <li><a href='javascript:void(0)' class='left-panel-menu-item' id='btnCamera' title='Camera'><i class='fa fa-camera'></i><span>Camera</span></a></li>");
        sb.Append("    </ul>");
        sb.Append("    <div class='left-panel-row'>");
        sb.AppendFormat("      <span class='left-panel-row__label'><i class='fa fa-user' style='margin-right: 5px;'></i>{0}</span>", username);
        sb.Append("      <button type='button' class='left-panel-row__btn' onclick='doLogout()'><i class='fa fa-arrow-right-from-bracket'></i></button>");
        sb.Append("    </div>");
        sb.Append("  </div>");

        sb.Append("</div>");

        return sb.ToString();
    }



    // This function will render html notifications | RIGHT SIDE 
    [WebMethod]
    public static string GetRightPanelContent()
    {
        // === Step 1: Get Account and department of account ===
        string currentUserAccount = string.Empty;
        if (HttpContext.Current.Request.Cookies["LoginUser"] != null)
        {
            currentUserAccount = HttpContext.Current.Request.Cookies["LoginUser"]["Account"] ?? "";
        }

        if (string.IsNullOrEmpty(currentUserAccount))
        {
            return "<!-- User not authenticated -->";
        }

        // Lấy Department ID (USR005) của người dùng hiện tại từ bảng BASUSR
        string userDepartmentId = string.Empty;
        DB_Action dUser = new DB_Action();
        dUser.SQL_command = "SELECT USR005 FROM BASUSR WHERE USR001 = @Account";
        dUser.Paramet_cm.Add("@Account", currentUserAccount);
        SqlDataReader userReader = dUser.DataReaderDB_parameters(dUser.SQL_command, dUser.Paramet_cm);
        if (userReader != null && userReader.Read())
        {
            userDepartmentId = userReader["USR005"]?.ToString() ?? "";
        }
        dUser.DataReader_Dispose();


        var sb = new StringBuilder();
        DB_Action db = new DB_Action();

        // === Step 2: Query to get data ===
        db.SQL_command = @"
        SELECT TOP 20
            N.NotifyPublished_ID,
            N.NotifyPublished_Title,
            N.NotifyPublished_PublishDate,
            -- Kiểm tra xem bản ghi đã đọc có tồn tại trong dk_NotifyViewLog không
            CASE WHEN VL.NotifyViewLog_ID IS NOT NULL THEN 1 ELSE 0 END AS IsRead
        FROM 
            dk_NotifyPublished AS N
        JOIN 
            dk_NotifyCategory AS C ON N.NotifyPublished_CategoryCode = C.NotifyCategory_Code
        LEFT JOIN 
            dk_NotifyViewLog AS VL ON N.NotifyPublished_ID = VL.NotifyViewLog_NotifyID AND VL.NotifyViewLog_UserID = @CurrentUserAccount
        WHERE
            -- Điều kiện để người dùng có quyền xem thông báo:
            -- 1. Thông báo thuộc category 'Chung' (DepartmentID = '0')
            -- 2. HOẶC thông báo thuộc category có DepartmentID trùng với phòng ban của người dùng
            (C.NotifyCategory_DepartmentID = '0' OR C.NotifyCategory_DepartmentID = @UserDepartmentID)
        ORDER BY
            N.NotifyPublished_PublishDate DESC;
    ";

        db.Paramet_cm.Clear();
        db.Paramet_cm.Add("@CurrentUserAccount", currentUserAccount);
        db.Paramet_cm.Add("@UserDepartmentID", userDepartmentId);


        // === Step 3: Build HTML ===
        sb.Append("<div id='rightPanelOverlay' class='slide-panel-overlay' aria-hidden='true'></div>");
        sb.Append("<div id='rightPanel' class='slide-panel right-panel' role='dialog' aria-modal='true' aria-hidden='true'>");
        sb.Append("  <div class='slide-panel__header'>");
        sb.Append("    <button type='button' class='slide-panel__close' id='btnRightPanelClose' aria-label='關閉'><i class='fa fa-times'></i></button>");
        sb.Append("    <h2 class='slide-panel__title' data-i18n='notifications'>Notifications</h2>");
        sb.Append("  </div>");
        sb.Append("  <div class='slide-panel__body'>");
        sb.Append("    <ul class='left-panel-menu'>");

        try
        {
            SqlDataReader reader = db.DataReaderDB_parameters(db.SQL_command, db.Paramet_cm);
            if (reader != null && reader.HasRows)
            {
                while (reader.Read())
                {
                    // Render data to <li>
                    string notifyId = reader["NotifyPublished_ID"].ToString();
                    string title = reader["NotifyPublished_Title"].ToString();
                    DateTime publishDate = Convert.ToDateTime(reader["NotifyPublished_PublishDate"]);
                    bool isRead = Convert.ToInt32(reader["IsRead"]) == 1;

                    string itemClass = isRead ? "notification-item read" : "bg_blue";
                    string detailUrl = $"Notify_detail_mobile.aspx?id={notifyId}"; // Giả sử đây là trang chi tiết

                    sb.Append($"<li class='{itemClass}'>");
                    sb.Append($"  <a href='{detailUrl}' class='left-panel-menu-item' data-id='{notifyId}'>");
                    sb.Append($"      <i class='fa fa-bell'></i><span>{title}</span>");
                    sb.Append("  </a>");
                    sb.Append("</li>");
                }
            }
            else
            {
                sb.Append("<li class='no-notifications' data-i18n='nothavenotify'>Không có thông báo nào.</li>");
            }
        }
        finally
        {
            db.DataReader_Dispose();
        }

        sb.Append("    </ul>");
        sb.Append("  </div>");
        sb.Append("</div>");

        return sb.ToString();
    }


}
