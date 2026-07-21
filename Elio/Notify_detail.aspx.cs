using System;
using System.Activities.Expressions;
using System.Data;
using System.Data.SqlClient;
using System.Web;
using System.Web.Services;
using System.Web.UI.WebControls;
using System.Windows.Controls;

public partial class Notify_detail : System.Web.UI.Page
{
    tool tool = new tool();
    //Set_Cookies setCookies = new Set_Cookies();

    protected void Page_Load(object sender, EventArgs e)
    {

        if (!IsPostBack)
        {
            // 先處理 QueryString 的 id
            string notifyIdStr = Request.QueryString["id"];
            if (string.IsNullOrEmpty(notifyIdStr) || !int.TryParse(notifyIdStr, out int notifyId))
            {
                ShowError("Notify not exists or not valid!");
                return;
            }

            // 從 Cookie 解析目前使用者
            string currentUserId = GetCurrentUserIdFromAccount();
            if (string.IsNullOrEmpty(currentUserId))
            {
                ShowError("Can not identify users.");
                return;
            }

            string notifyread = CheckIsRead(notifyIdStr);
            if (notifyread == "1")
            {
                //< !--Load label Read if user was click button before -->
                blockread.InnerHtml = "✅ <i style='color:red' data-i18n='asread'></i>";
            }

            // 記錄瀏覽數 + 寫入 View Log
            //LogNotificationView(notifyId, currentUserId);

            // 載入文章內容（含分類名稱與代碼）
            LoadNotificationDetails(notifyId);

            // 手機版 載入「公告資訊」分類清單
            BindCategories();
        }
    }

    /// <summary>
    /// 手機版：載入公告分類清單（來源與 Notify.aspx 相同），在 Repeater 顯示於麵包屑上方。
    /// 會插入一筆「最新公告」（CategoryCode=all），並根據 URL 的 category 做 Active 樣式。
    /// </summary>
    private void BindCategories()
    {
        DB_Action d1 = new DB_Action();
        d1.SQL_command = @"
        SELECT NotifyCategory_Code AS CategoryCode, NotifyCategory_Name AS CategoryName 
        FROM dk_NotifyCategory 
        WHERE NotifyCategory_Status = 1 
        ORDER BY NotifyCategory_SortOrder";

        SqlDataReader reader = d1.DataReaderDB_parameters(d1.SQL_command, d1.Paramet_cm);

        DataTable dt = new DataTable();
        dt.Load(reader);

        // 插入「最新公告」
        DataRow dr = dt.NewRow();
        dr["CategoryCode"] = "all";
        dr["CategoryName"] = "最新公告";
        dt.Rows.InsertAt(dr, 0);

        // 加入 IsActive 欄位
        dt.Columns.Add("IsActive", typeof(bool));

        // 先看 ViewState（文章分類），再看 URL 參數，最後預設 all 
        string selectedCategory =
            (ViewState["ActiveCategoryCode"] as string)
            ?? (Request.QueryString["category"] ?? "all");

        foreach (DataRow row in dt.Rows)
        {
            row["IsActive"] = row["CategoryCode"].ToString()
                                .Equals(selectedCategory, StringComparison.OrdinalIgnoreCase);
        }

        rptCategories.DataSource = dt;
        rptCategories.DataBind();
    }

    /// <summary>
    /// 手機版：點擊分類按鈕（Repeater 的 ItemCommand）→ 導回列表頁並保留所選分類。
    /// </summary>
    protected void rptCategories_ItemCommand(object source, RepeaterCommandEventArgs e)
    {
        if (e.CommandName == "SelectCategory")
        {
            string selectedCategory = e.CommandArgument.ToString();
            // 導回 Notify.aspx，僅帶入 category（若需保留 page/keyword/pageSize，可再補）
            Response.Redirect("Notify.aspx?category=" + HttpUtility.UrlEncode(selectedCategory), false);
            Context.ApplicationInstance.CompleteRequest();
        }
    }

    /// <summary>
    /// 由 Cookie 取得 Account，查出使用者 ID（字串）
    /// </summary>
    private static string GetCurrentUserIdFromAccount()
    {
        Set_Cookies setCookies = new Set_Cookies();
        string accountFromCookie = setCookies.GetFromCookie("LoginUser", "Account");

        if (string.IsNullOrEmpty(accountFromCookie))
        {
            return string.Empty;
        }

        string userId = string.Empty;
        DB_Action d1 = new DB_Action();
        d1.SQL_command = @"
            SELECT USR001 
            FROM BASUSR 
            LEFT JOIN BASUSD ON BASUSD.USD001 = BASUSR.USR011
            WHERE BASUSD.USD001 = @Account";

        d1.Paramet_cm.Add("@Account", accountFromCookie);

        SqlDataReader reader = d1.DataReaderDB_parameters(d1.SQL_command, d1.Paramet_cm);
        if (reader.Read())
        {
            userId = reader["USR001"].ToString();
        }
        reader.Close();

        return userId;
    }






    /// <summary>
    /// 寫入瀏覽數與檢視紀錄（UserID 為字串）
    /// </summary>
    private void LogNotificationView(int notifyId, string userId)
    {
        // 更新瀏覽次數
        DB_Action d1 = new DB_Action();
        d1.SQL_command = @"UPDATE dk_NotifyPublished SET NotifyPublished_ViewCount = ISNULL(NotifyPublished_ViewCount, 0) + 1 WHERE NotifyPublished_ID = @Notify_ID";
        d1.Paramet_cm.Add("@Notify_ID", notifyId.ToString());
        d1.DataReaderUpdateAction_Parameter(d1.SQL_command, d1.Paramet_cm, 0);

        // 寫入檢視紀錄
        DB_Action d2 = new DB_Action();
        d2.SQL_command = @"INSERT INTO dk_NotifyViewLog (NotifyViewLog_NotifyID, NotifyViewLog_UserID, NotifyViewLog_Timestamp) VALUES (@NotifyID, @UserID, GETDATE())";
        d2.Paramet_cm.Add("@NotifyID", notifyId.ToString());
        d2.Paramet_cm.Add("@UserID", userId);
        d2.DataReaderUpdateAction_Parameter(d2.SQL_command, d2.Paramet_cm, 0);
    }

    /// <summary>
    /// 載入公告內容（標題、內文、日期、瀏覽數、分類名稱與代碼），並更新麵包屑與返回連結。
    /// </summary>
    private void LoadNotificationDetails(int notifyId)
    {
        DB_Action d1 = new DB_Action();
        d1.SQL_command = @"
        SELECT 
            N.NotifyPublished_ID,
            N.NotifyPublished_Title, 
            N.NotifyPublished_Content, 
            N.NotifyPublished_PublishDate, 
            N.NotifyPublished_ViewCount,
            C.NotifyCategory_Name,
            C.NotifyCategory_DepartmentID,
            N.NotifyPublished_CategoryCode AS CategoryCode
        FROM dk_NotifyPublished N
        LEFT JOIN dk_NotifyCategory C ON N.NotifyPublished_CategoryCode = C.NotifyCategory_Code
        WHERE N.NotifyPublished_ID = @Notify_ID 
          AND N.NotifyPublished_IsPublished = 1";

        d1.Paramet_cm.Add("@Notify_ID", notifyId.ToString());

        SqlDataReader reader = d1.DataReaderDB_parameters(d1.SQL_command, d1.Paramet_cm);

        if (reader.Read())
        {
            // 文章基本資訊
            string title = reader["NotifyPublished_Title"].ToString();
            string content = reader["NotifyPublished_Content"].ToString();
            DateTime publishDate = Convert.ToDateTime(reader["NotifyPublished_PublishDate"]);
            int viewCount = Convert.ToInt32(reader["NotifyPublished_ViewCount"]);

            // 分類資訊
            string categoryName = reader["NotifyCategory_Name"]?.ToString() ?? "最新公告";
            string categoryCode = reader["CategoryCode"]?.ToString() ?? "all";
            string departmentId = reader["NotifyCategory_DepartmentID"]?.ToString();

            // ⭐ CORE LOGIC ⭐
            string activeCategory = departmentId == "0"
                ? "all"
                : categoryCode;

            // 文章分類代碼 記到ViewState 
            //ViewState["ActiveCategoryCode"] = categoryCode;

            ViewState["ActiveCategoryCode"] = activeCategory;

            HttpCookie cookie = Request.Cookies["lang"];
            string lan = cookie.Value;
            string titleText = string.Empty;

            if (lan == "en")
            {
                titleText = "Latest Announcement";
            }
            else if (lan == "vi")
            {
                titleText = "Thông báo mới nhất";
            }
            else
            {
                titleText = "最新公告";
            }


            hlCategoryBreadcrumb.Text = HttpUtility.HtmlEncode(
                activeCategory == "all" ? titleText : categoryName
            );

            hlCategoryBreadcrumb.NavigateUrl = $"Notify.aspx?category={activeCategory}";
            hlBack.NavigateUrl = $"Notify.aspx?category={activeCategory}";


            hidNotifyId.Value= reader["NotifyPublished_ID"]?.ToString();

            // 套入頁面
            ltrBreadcrumbTitle.Text = HttpUtility.HtmlEncode(title);
            ltrArticleTitle.Text = "【公告】" + HttpUtility.HtmlEncode(title);
            ltrViewCount.Text = viewCount.ToString();
            ltrPublishDate.Text = publishDate.ToString("yyyy/MM/dd");
            ltrArticleContent.Text = content; // 已是 HTML，照原樣輸出

            // 麵包屑與返回連結
            //hlCategoryBreadcrumb.Text = HttpUtility.HtmlEncode(categoryName);
            //hlCategoryBreadcrumb.NavigateUrl = $"Notify.aspx?category={categoryCode}";
            //hlBack.NavigateUrl = $"Notify.aspx?category={categoryCode}";
        }
        else
        {
            ShowError("Notify is not valid or not publish yet!");
        }
        reader.Close();
    }

    /// <summary>
    /// 顯示錯誤訊息：標題與內文置中，日期/瀏覽數以 "-" 顯示
    /// </summary>
    private void ShowError(string message)
    {
        ltrArticleTitle.Text = "Error";
        ltrArticleContent.Text = $"<p style='text-align:center; color:red;'>{HttpUtility.HtmlEncode(message)}</p>";
        ltrViewCount.Text = "-";
        ltrPublishDate.Text = "-";
    }




    // Check account was read or not => decide to show "Mark as Read" button or label text
    public static string CheckIsRead(string id)
    {
        string account = GetCurrentUserIdFromAccount();
        string isread = string.Empty;
        DB_Action d1 = new DB_Action();
        d1.SQL_command = @"
            SELECT NotifyPublished_IsRead 
            FROM dk_NotifyPublished 
            JOIN dk_NotifyViewLog ON dk_NotifyPublished.NotifyPublished_ID = dk_NotifyViewLog.NotifyViewLog_NotifyID
            WHERE NotifyPublished_ID = @id AND NotifyViewLog_UserID = @account";

        d1.Paramet_cm.Add("@id", id);
        d1.Paramet_cm.Add("@account", account);


        SqlDataReader reader = d1.DataReaderDB_parameters(d1.SQL_command, d1.Paramet_cm);
        if (reader.Read())
        {
            isread = reader["NotifyPublished_IsRead"].ToString();
        }
        reader.Close();

        return isread;
    }


    /// <summary>
    /// Function to mark notification as read when user click button
    /// </summary>
    [WebMethod]
    public static string MarkAsRead(string id)
    {
        string currentUserId = GetCurrentUserIdFromAccount();

        try
        {
            // 更新瀏覽次數
            DB_Action d1 = new DB_Action();
            d1.SQL_command = @"UPDATE dk_NotifyPublished SET NotifyPublished_ViewCount = ISNULL(NotifyPublished_ViewCount, 0) + 1,
                                 NotifyPublished_IsRead = 1  WHERE NotifyPublished_ID = @Notify_ID";
            d1.Paramet_cm.Add("@Notify_ID", id.ToString());
            d1.DataReaderUpdateAction_Parameter(d1.SQL_command, d1.Paramet_cm, 0);

            // 寫入檢視紀錄
            DB_Action d2 = new DB_Action();
            d2.SQL_command = @"INSERT INTO dk_NotifyViewLog (NotifyViewLog_NotifyID, NotifyViewLog_UserID, NotifyViewLog_Timestamp) VALUES (@NotifyID, @UserID, GETDATE())";
            d2.Paramet_cm.Add("@NotifyID", id.ToString());
            d2.Paramet_cm.Add("@UserID", currentUserId);
            d2.DataReaderUpdateAction_Parameter(d2.SQL_command, d2.Paramet_cm, 0);

            return "OK";
        }
        catch (Exception ex)
        {
            throw new Exception("MarkAsRead failed");
        }

        //return;
    }

}
