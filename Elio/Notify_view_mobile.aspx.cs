using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using System.Web;

public partial class Notify_view_mobile : System.Web.UI.Page
{

    private int notifyId = 0;


    protected void Page_Load(object sender, EventArgs e)
    {

        // Parse notifyId TRƯỚC, ngoài IsPostBack ✅
        if (!int.TryParse(Request.QueryString["id"], out notifyId) || notifyId <= 0)
        {
            ShowError("Notify not exists or not valid!");
            return;
        }

        if (!IsPostBack)
        {
            // 1) 驗證 QueryString: id
            if (!int.TryParse(Request.QueryString["id"], out notifyId) || notifyId <= 0)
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

            // 3) 記錄瀏覽（+1）與 View Log
            BindLogData();

            // 4) 載入文章內容 + 分類資訊，並更新麵包屑與返回連結
            LoadNotificationDetails(notifyId);
        }
    }

    /// <summary>
    /// 由 Cookie 取得 Account，查出使用者 ID（USR001）
    /// </summary>
    private string GetCurrentUserIdFromAccount()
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
    /// 更新瀏覽次數並寫入檢視紀錄
    /// </summary>
    private void BindLogData()
    {
        // Phần xây dựng câu lệnh SQL giữ nguyên như cũ
        DB_Action d1 = new DB_Action();
        var sqlBuilder = new StringBuilder();
        sqlBuilder.Append(@"
        SELECT 
            L.NotifyViewLog_UserID AS UserID,
            ISNULL(U.USR002, L.NotifyViewLog_UserID) AS UserName, 
            COUNT(L.NotifyViewLog_ID) AS ViewCount,
            MAX(L.NotifyViewLog_Timestamp) AS LastViewTime
        FROM dk_NotifyViewLog L
        LEFT JOIN BASUSR U ON L.NotifyViewLog_UserID = U.USR001
        WHERE L.NotifyViewLog_NotifyID = @NotifyID ");
        d1.Paramet_cm.Add("@NotifyID", notifyId.ToString());
        string keyword = txtKeyword.Text.Trim();
        if (!string.IsNullOrEmpty(keyword)) // tìm theo account và id
        {
            
            sqlBuilder.Append(" AND (ISNULL(U.USR002, L.NotifyViewLog_UserID) LIKE @Keyword) ");
            d1.Paramet_cm.Add("@Keyword", "%" + keyword + "%");
            ///Response.Write(keyword); return;
            // cách khác bên dưới
            //sqlBuilder.Append(" AND (L.NotifyViewLog_UserID LIKE @Keyword OR U.USR002 LIKE @Keyword) ");
            //d1.Paramet_cm.Add("@Keyword", "%" + keyword + "%");

        }
        sqlBuilder.Append(" GROUP BY L.NotifyViewLog_UserID, ISNULL(U.USR002, L.NotifyViewLog_UserID) ");
        d1.SQL_command = sqlBuilder.ToString();

        // Đọc dữ liệu vào DataTable (giữ nguyên)
        DataTable dt = new DataTable();
        SqlDataReader reader = d1.DataReaderDB_parameters(d1.SQL_command, d1.Paramet_cm);
        dt.Load(reader);

        // === THAY ĐỔI NẰM Ở ĐÂY: TÍNH TỔNG LƯỢT XEM TỪ DATATABLE ===
        long totalViewsFromLog = 0;
        foreach (DataRow row in dt.Rows)
        {
            // Lấy giá trị từ cột "ViewCount" và cộng dồn
            totalViewsFromLog += Convert.ToInt64(row["ViewCount"]);
        }

        // Binding dữ liệu vào Repeater (giữ nguyên)
        rptViewLog.DataSource = dt;
        rptViewLog.DataBind();

        // Cập nhật footer với các giá trị tính toán được
        //ltrTotalUsers.Text = dt.Rows.Count.ToString();
        //ltrTotalViewsFooter.Text = totalViewsFromLog.ToString(); // <-- Sử dụng giá trị mới

        // **TÙY CHỌN**: Đồng bộ cả số ở header (khuyến khích)
        ltrViewCount.Text = totalViewsFromLog.ToString();


        // Hiển thị thông báo nếu không có dữ liệu (giữ nguyên)
        if (dt.Rows.Count == 0)
        {
            ltrEmptyMessage.Visible = true;
            ltrEmptyMessage.Text = "<tr><td colspan='4' style='text-align:center; padding: 20px;'>查無資料 (No data found)</td></tr>";
        }
        else
        {
            ltrEmptyMessage.Visible = false;
        }
    }

    /// <summary>
    /// 讀取公告內容與分類，並設定頁面 Literal / 超連結
    /// </summary>
    private void LoadNotificationDetails(int notifyId)
    {
        DB_Action d1 = new DB_Action();
        d1.SQL_command = @"
            SELECT 
                N.NotifyPublished_Title, 
                N.NotifyPublished_Content, 
                N.NotifyPublished_PublishDate, 
                --N.NotifyPublished_ViewCount,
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
            //int viewCount = Convert.ToInt32(reader["NotifyPublished_ViewCount"]);

            // 分類
            string categoryName = reader["NotifyCategory_Name"]?.ToString() ?? "最新公告";
            string categoryCode = reader["CategoryCode"]?.ToString() ?? "all";

            // 寫入頁面
            ltrBreadcrumbTitle.Text = HttpUtility.HtmlEncode(title);
            ltrArticleTitle.Text = HttpUtility.HtmlEncode(title);
            //ltrViewCount.Text = viewCount.ToString();
            ltrPublishDate.Text = publishDate.ToString("yyyy/MM/dd");
            //ltrArticleContent.Text = content;

            // ===== 麵包屑連結：回行動列表，保留列表狀態 =====
            var qs = HttpUtility.ParseQueryString(string.Empty);

            string page = Request.QueryString["page"];
            string pageSize = Request.QueryString["pageSize"];
            string keyword = Request.QueryString["keyword"];

            if (!string.IsNullOrEmpty(page)) qs["page"] = page;
            if (!string.IsNullOrEmpty(pageSize)) qs["pageSize"] = pageSize;
            if (!string.IsNullOrEmpty(keyword)) qs["keyword"] = keyword;

            // 分類：不是 all 才帶
            if (!string.IsNullOrEmpty(categoryCode) &&
                !string.Equals(categoryCode, "all", StringComparison.OrdinalIgnoreCase))
            {
                qs["category"] = categoryCode;
            }

            string listUrl = "Notify_mobile.aspx" + (qs.Count > 0 ? "?" + qs.ToString() : "");
            //hlListBreadcrumb.NavigateUrl = listUrl;

            hlCategoryBreadcrumb.Text = HttpUtility.HtmlEncode(categoryName);
            hlCategoryBreadcrumb.NavigateUrl = listUrl;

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
        //ltrArticleContent.Text = "<p style='text-align:center;color:red;'>" + HttpUtility.HtmlEncode(message) + "</p>";
        ltrViewCount.Text = "-";
        ltrPublishDate.Text = "-";
    }



    protected void btnSearch_Click(object sender, EventArgs e)
    {
        BindLogData();
    }
}
