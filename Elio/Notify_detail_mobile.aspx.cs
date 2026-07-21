using System;
using System.Data.SqlClient;
using System.Web;

public partial class Notify_detail_mobile : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            // 1) 驗證 QueryString: id
            string idStr = Request.QueryString["id"];
            if (string.IsNullOrEmpty(idStr) || !int.TryParse(idStr, out int notifyId))
            {
                ShowError("Notify not exists or not valid!");
                return;
            }

            // 2) 由 Cookie 取得目前使用者 ID（字串）
            string currentUserId = GetCurrentUserIdFromAccount();
            if (string.IsNullOrEmpty(currentUserId))
            {
                ShowError("Can not identify users.");
                return;
            }

            // check user read or not -> if was read then show label, otherwise show button -> current not in use
            //string notifyread = CheckIsRead(idStr);
            //if (notifyread == "1")
            //{
            //    //< !--Load label Read if user was click button before -->
            //    blockread.InnerHtml = "✅ <i style='color:red' data-i18n='asread'></i>";
            //}

            // 3) 記錄瀏覽（+1）與 View Log
            MarkIsRead(notifyId, currentUserId); // mark isread after user access detail page

            // 4) 載入文章內容 + 分類資訊，並更新麵包屑與返回連結
            LoadNotificationDetails(notifyId);
        }
    }

    /// <summary>
    /// 由 Cookie 取得 Account，查出使用者 ID（USR001）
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
    /// 讀取公告內容與分類，並設定頁面 Literal / 超連結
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
                (
                    SELECT COUNT(1)
                    FROM dk_NotifyViewLog V
                    WHERE V.NotifyViewLog_NotifyID = N.NotifyPublished_ID
                ) AS NotifyPublished_ViewCount,
                C.NotifyCategory_Name,
                N.NotifyPublished_CategoryCode AS CategoryCode
            FROM dk_NotifyPublished N
            LEFT JOIN dk_NotifyCategory C 
                   ON N.NotifyPublished_CategoryCode = C.NotifyCategory_Code
            WHERE N.NotifyPublished_ID = @Notify_ID 
              AND N.NotifyPublished_IsPublished = 1";
        d1.Paramet_cm.Add("@Notify_ID", notifyId.ToString());

        SqlDataReader reader = d1.DataReaderDB_parameters(d1.SQL_command, d1.Paramet_cm);
        if (reader.Read())
        {
            // 文章
            string title = reader["NotifyPublished_Title"].ToString();
            string content = reader["NotifyPublished_Content"].ToString(); // 已為 HTML
            DateTime publishDate = Convert.ToDateTime(reader["NotifyPublished_PublishDate"]);
            int viewCount = Convert.ToInt32(reader["NotifyPublished_ViewCount"]);

            // 分類
            string categoryName = reader["NotifyCategory_Name"]?.ToString() ?? "最新公告";
            string categoryCode = reader["CategoryCode"]?.ToString() ?? "all";

            hidNotifyId.Value = reader["NotifyPublished_ID"]?.ToString();

            // 寫入頁面
            ltrBreadcrumbTitle.Text = HttpUtility.HtmlEncode(title);
            ltrArticleTitle.Text = HttpUtility.HtmlEncode(title);
            ltrViewCount.Text = viewCount.ToString();
            ltrPublishDate.Text = publishDate.ToString("yyyy/MM/dd");
            ltrArticleContent.Text = content;

            // ===== 麵包屑連結：回行動列表，保留列表狀態 =====
            var qs = HttpUtility.ParseQueryString(string.Empty);

            string page = Request.QueryString["page"];
            string pageSize = Request.QueryString["pageSize"];
            string keyword = Request.QueryString["keyword"];

            if (!string.IsNullOrEmpty(page)) qs["page"] = page;
            if (!string.IsNullOrEmpty(pageSize)) qs["pageSize"] = pageSize;
            if (!string.IsNullOrEmpty(keyword)) qs["keyword"] = keyword;

            // all category will be into breadcrumb URL
            if (!string.IsNullOrEmpty(categoryCode))
            {
                qs["category"] = categoryCode; 
            }

            string listUrl = "Notify_mobile.aspx" + (qs.Count > 0 ? "?" + qs.ToString() : "");
            hlCategoryBreadcrumb.Text = HttpUtility.HtmlEncode(categoryName);
            hlCategoryBreadcrumb.NavigateUrl = listUrl;

            // ===== 可選：若網址尚未帶 category，補上（確保返回鈕判斷 category 可用）=====
            if (!string.IsNullOrEmpty(categoryCode))
            {

            }
        }
        else
        {
            ShowError("Notify is not valid or not publish yet!");
        }
        reader.Close();
    }

    /// <summary>
    /// 顯示錯誤：標題置為 Error，內容置中紅字，日期/瀏覽數為 "-"
    /// </summary>
    private void ShowError(string message)
    {
        ltrBreadcrumbTitle.Text = "Error";
        ltrArticleTitle.Text = "Error";
        ltrArticleContent.Text = "<p style='text-align:center;color:red;'>" + HttpUtility.HtmlEncode(message) + "</p>";
        ltrViewCount.Text = "-";
        ltrPublishDate.Text = "-";
    }



    // Check account was read or not => decide to show "Mark as Read" button or label text -> current not in use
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



    // This function will insert value to viewlog if user not read yet
    private void MarkIsRead(int notifyId, string userId)
    {
        // Check isread or not, if not then insert
        DB_Action d1 = new DB_Action();
        d1.SQL_command = @"
        IF NOT EXISTS (
            SELECT 1
            FROM dk_NotifyViewLog
            WHERE NotifyViewLog_NotifyID = @NotifyID
              AND NotifyViewLog_UserID = @UserID
        )
        BEGIN
            INSERT INTO dk_NotifyViewLog
            (NotifyViewLog_NotifyID, NotifyViewLog_UserID, NotifyViewLog_Timestamp)
            VALUES
            (@NotifyID, @UserID, GETDATE())
        END";

        d1.Paramet_cm.Add("@NotifyID", notifyId.ToString());
        d1.Paramet_cm.Add("@UserID", userId);
        d1.DataReaderUpdateAction_Parameter(d1.SQL_command, d1.Paramet_cm, 0);


    }

}
