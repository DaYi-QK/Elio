using Org.BouncyCastle.Asn1.X509;
using System;
using System.Activities.Expressions;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Security.Cryptography;
using System.Text;
using System.Web;
using System.Web.UI.WebControls;

public partial class Notify : System.Web.UI.Page
{
    // 全域變數：紀錄分頁所需的總筆數與總頁數
    private int totalRecords = 0;
    private int totalPages = 0;

    Set_Cookies setCookies = new Set_Cookies();
    string af_Account = "";

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            // Open detail notify if query have id parameter
            // 1. Get "id" from query string
            string detailId = Request.QueryString["id"];

            if (!string.IsNullOrEmpty(detailId))
            {
                // 1. Get key appendStr from config ("/" or "/bpm")
                string configStr = System.Configuration.ConfigurationManager.AppSettings["appendStr"] ?? "";

                // 2. Clean "/" (Ví dụ: "/bpm/" thành "bpm")
                string cleanPath = configStr.Trim('/');

                string redirectUrl;

                // 3. Create redirect URL
                if (string.IsNullOrEmpty(cleanPath))
                {
                    // if not have key appendStr, redirect to /Notify_detail.aspx
                    redirectUrl = $"/Notify_detail.aspx?id={detailId}";
                }
                else
                {
                    // If have key appendStr, redirect to /{appendStr}/Notify_detail.aspx
                    redirectUrl = $"/{cleanPath}/Notify_detail.aspx?id={detailId}";
                }

                // 4. Redirect to detail page
                Response.Redirect(redirectUrl, false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }
            // Open detail notify if query have id parameter

            // 步驟 1：載入左側分類清單（綁定 Repeater）
            BindCategories(); // -> menu category

            // 步驟 2：自 URL 還原狀態（包含 pageSize、keyword、category）
            RestoreStateFromUrl(); //-> Restore query from URL (pageSize, keyword, category)

            // 步驟 3：依目前狀態載入公告列表（支援分類與關鍵字）
            BindAnnouncements(); //-> Load announcement list depending on current state
        }
    }


    /// <summary>
    /// 從資料庫讀取公告分類，綁定到左側選單 Repeater
    /// </summary>
    private void BindCategories()
    {
        //get account from cookie
        string accountFromCookie = setCookies.GetFromCookie("LoginUser", "Account");

        if (!string.IsNullOrEmpty(accountFromCookie))
        {
            af_Account = accountFromCookie; // Set it to af_Account
        }

        DB_Action d1 = new DB_Action();
        // 假設 dk_NotifyCategory 為分類資料表
        //d1.SQL_command = @"
        //    SELECT NotifyCategory_Code AS CategoryCode, NotifyCategory_Name AS CategoryName 
        //    FROM dk_NotifyCategory 
        //    WHERE NotifyCategory_Status = 1 
        //    ORDER BY NotifyCategory_SortOrder";

        d1.SQL_command = @"
            SELECT A.NotifyCategory_Code AS CategoryCode, A.NotifyCategory_Name AS CategoryName  
            FROM dk_NotifyCategory A JOIN BASUSR B ON B.USR005 = A.NotifyCategory_DepartmentID
            WHERE NotifyCategory_Status = 1 AND B.USR011 = @account";
        //ORDER BY NotifyCategory_SortOrder";
        d1.Paramet_cm.Clear();
        d1.Paramet_cm.Add("@account", af_Account);

        SqlDataReader reader = d1.DataReaderDB_parameters(d1.SQL_command, d1.Paramet_cm);

        DataTable dt = new DataTable();
        dt.Load(reader);

        // 於清單最前插入「最新公告」（特殊代碼 all）
        DataRow dr = dt.NewRow();
        dr["CategoryCode"] = "all";          // 特殊值：all
        //dr["CategoryName"] = "最新公告";      // 顯示名稱
        dr["CategoryName"] = "<span data-i18n='latestAnn'>最新公告</span>";
        dt.Rows.InsertAt(dr, 0);

        // 加入 IsActive 欄位，用來標示當前被選取的分類
        dt.Columns.Add("IsActive", typeof(bool));

        // 由 URL 取得目前選取的分類，預設為 all
        //string selectedCategory = Request.QueryString["category"] ?? "all";
        string rawCategory = Request.QueryString["category"];
        string selectedCategory = string.IsNullOrWhiteSpace(rawCategory)
            ? "all"
            : rawCategory.Trim();



        // 逐筆設定是否為 Active，並同步更新右側標題 Literal
        foreach (DataRow row in dt.Rows)
        {
            if (row["CategoryCode"].ToString().Equals(selectedCategory, StringComparison.OrdinalIgnoreCase))
            {
                row["IsActive"] = true;
                // 更新右側頁面標題
                if (selectedCategory == "all")
                {
                    HttpCookie cookie = Request.Cookies["lang"];
                    string lan = cookie.Value;

                    if(lan=="en")
                    {
                        ltrCategoryTitle.Text = "Latest Announcement";
                    }
                    else if(lan=="vi")
                    {
                        ltrCategoryTitle.Text = "Thông báo mới nhất";
                    }
                    else
                    {
                        ltrCategoryTitle.Text = "最新公告";
                    }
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

        rptCategories.DataSource = dt;
        rptCategories.DataBind();
    }

    /// <summary>
    /// 自 URL 還原頁面狀態（pageSize、keyword）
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
    /// 依當前條件（分類、關鍵字、頁碼、每頁筆數）載入公告並分頁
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

        //  步驟 1：組 WHERE 與參數 
        //string whereClause = " WHERE Notify_IsPublished = 1 AND Notify_PublishDate <= GETDATE() ";
        string whereClause = " WHERE n.NotifyPublished_IsPublished = 1 ";
        string whereForCount = " WHERE n.NotifyPublished_IsPublished = 1 ";

        DB_Action dbParams = new DB_Action();

        if (!string.IsNullOrEmpty(category) && category != "all")
        {
            whereClause += " AND n.NotifyPublished_CategoryCode = @CategoryCode";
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

        //  步驟 2：計算總筆數 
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

        //  步驟 3：抓取目前頁面的資料 
        // 說明：在 CTE 內套用 WHERE，並以 ROW_NUMBER() 實作分頁
        string selectSql = string.Format(@"
        WITH PagedResults AS (
            SELECT 
                n.NotifyPublished_ID, 
                n.NotifyPublished_Title, 
                n.NotifyPublished_CreatedBy,
                n.NotifyPublished_PublishDate, 
                n.NotifyPublished_ViewCount,
                n.NotifyPublished_CategoryCode,
                ROW_NUMBER() OVER (ORDER BY n.NotifyPublished_PublishDate DESC, n.NotifyPublished_ID DESC) AS RowNum,
                u.USR002 AS CreatedByName  
            FROM dk_NotifyPublished n
            JOIN BASUSR u ON u.USR011 = n.NotifyPublished_CreatedBy
            JOIN dk_NotifyCategory nc ON nc.NotifyCategory_Code = n.NotifyPublished_CategoryCode
            {0}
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

        //  步驟 4：處理空資料提示 
        if (rptAnnouncements.Items.Count == 0)
        {
            ltrEmptyMessage.Text = "<tr><td colspan='3' style='text-align:center; padding: 20px;'>查無資料 (No data found)</td></tr>";
            ltrEmptyMessage.Visible = true;
        }
        else
        {
            ltrEmptyMessage.Visible = false;
        }

        // 產生分頁導覽
        RenderPagination(pageIndex);
    }

    //  事件處理：左側分類點擊（Repeater 的 Command） 
    protected void rptCategories_ItemCommand(object source, RepeaterCommandEventArgs e)
    {
        if (e.CommandName == "SelectCategory")
        {
            string selectedCategory = e.CommandArgument.ToString();
            // 切換分類時，頁碼回到第 1 頁
            RedirectWithCurrentState(1, selectedCategory);
        }
    }

    //  事件處理：右側關鍵字搜尋 
    protected void btnSearch_Click(object sender, EventArgs e)
    {
        // 搜尋時保留目前的分類，頁碼回到第 1 頁
        string category = Request.QueryString["category"] ?? "all";
        RedirectWithCurrentState(1, category);
    }

    // --- 事件處理：每頁筆數變更 ---
    protected void ddlPageSize_Changed(object sender, EventArgs e)
    {
        // 更換 PageSize 時保留目前分類，頁碼回到第 1 頁
        string category = Request.QueryString["category"] ?? "all";
        RedirectWithCurrentState(1, category);
    }

    /// <summary>
    /// 依目前狀態組成相對 URL 並重新導向（保留 page/pageSize/category/keyword）
    /// </summary>
    private void RedirectWithCurrentState(int page, string category)
    {
        string url = BuildFinalUrl(page: page, category: category, pageSize: ddlPageSize.SelectedValue, keyword: txtKeyword.Text.Trim());
        Response.Redirect(url, false);
        Context.ApplicationInstance.CompleteRequest();
    }

    /// <summary>
    /// 產生分頁 HTML（保留既有 QueryString，僅變更 page）
    /// </summary>
    private void RenderPagination(int pageIndex)
    {
        if (totalPages <= 1) { ltrPagination.Text = ""; return; }

        var sb = new StringBuilder();
        string category = Request.QueryString["category"] ?? "all";

        //string UrlOf(int p) => BuildAbsoluteUrl(p, category);
        string UrlOf(int p) => BuildFinalUrl(page: p);


        if (pageIndex > 1)
            sb.AppendFormat("<a href='{0}'>&laquo; prev</a> ", UrlOf(pageIndex - 1));

        // (giữ kiểu hiển thị full trang 1..N như bạn đang có)
        for (int i = 1; i <= totalPages; i++)
        {
            if (i == pageIndex) sb.AppendFormat("<span class='current'>{0}</span> ", i);
            else sb.AppendFormat("<a href='{0}'>{1}</a> ", UrlOf(i), i);
        }

        if (pageIndex < totalPages)
            sb.AppendFormat("<a href='{0}' class='next'>next &raquo;</a>", UrlOf(pageIndex + 1));

        ltrPagination.Text = sb.ToString();
    }

    public string BuildCategoryUrl(string categoryCode)
    {
        return BuildFinalUrl(page: 1, category: categoryCode);
    }

    public string BuildFinalUrl(int? page = null, string category = null, string pageSize = null, string keyword = null)
    {
        var qs = HttpUtility.ParseQueryString(Request.QueryString.ToString());

        if (page != null) qs["page"] = page.ToString();
        //if (!string.IsNullOrEmpty(category)) qs["category"] = category;
        //else if (qs["category"] == null) qs["category"] = "all";

        // category
        //qs["category"] = !string.IsNullOrEmpty(category)
        //    ? category
        //    : "all";
        // 🔑 FIX CATEGORY
        if (!string.IsNullOrEmpty(category) &&
            !category.Equals("all", StringComparison.OrdinalIgnoreCase))
        {
            qs["category"] = category;
        }
        else
        {
            qs.Remove("category");
        }

        if (!string.IsNullOrEmpty(pageSize)) qs["pageSize"] = pageSize;
        if (!string.IsNullOrEmpty(keyword)) qs["keyword"] = keyword;

        // --- SCHEME ---
        string scheme =
            Request.Headers["X-Forwarded-Proto"] ??
            (Request.IsSecureConnection ? "https" : "http");

        // --- HOST ---
        string host =
            Request.Headers["X-Forwarded-Host"] ??
            Request.Headers["Host"] ??
            Request.Url.Host;

        // --- BPM Path ---
        string bpmPath = ConfigurationManager.AppSettings["appendStr"];
        bpmPath = "/" + bpmPath.Trim('/') + "/";

        return $"{scheme}://{host}{bpmPath}Notify.aspx?{qs}";
    }



}
