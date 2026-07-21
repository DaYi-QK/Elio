using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Globalization;
using System.Text;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class VersionHistory_list : System.Web.UI.Page
{
    // === 基本參數 ===
    //public int PageSize = 10;   // 預設每頁筆數
    public int thisPage = 1;    // 預設頁碼
    string af_Account = ""; // Biến lưu tài khoản người dùng đang đăng nhập

    // ĐỌC GIÁ TRỊ TỪ WEB.CONFIG VÀ LƯU VÀO BIẾN NÀY
    private readonly string appRoot = ConfigurationManager.AppSettings["ApplicationRootPath"] ?? "/";

    protected void Page_Load(object sender, EventArgs e)
    {
        GetAccountFromCookie();
        if (!IsPostBack)
        {
            // Lần tải trang đầu tiên
            if (string.IsNullOrEmpty(DropDownPageSize.SelectedValue))
                DropDownPageSize.SelectedValue = "10";

            RestoreFiltersFromQuery();
            LoadData(CurrentPage);     // Tải dữ liệu

        }
    }


    private void GetAccountFromCookie()
    {
        Set_Cookies setCookies = new Set_Cookies();
        string accountFromCookie = setCookies.GetFromCookie("LoginUser", "Account");

        if (!string.IsNullOrEmpty(accountFromCookie))
        {
            af_Account = accountFromCookie;
        }
        else
        {
            // Nếu không có cookie, chuyển hướng về trang đăng nhập
            Response.Redirect("login.aspx");
        }
    }



    #region Build Url and pagination
    private int CurrentPage
    {
        get
        {
            int p;
            return int.TryParse(Request.QueryString["p"], out p) && p > 0 ? p : 1;
        }
    }

    private int PageSize
    {
        get
        {
            int s;
            return int.TryParse(DropDownPageSize.SelectedValue, out s) && s > 0 ? s : 10;
        }
    }
    protected void Page_Init(object sender, EventArgs e)
    {
        // Bind dropdown list phòng ban mỗi khi trang được khởi tạo.
        // Điều này đảm bảo ddlDepartment có các item cần thiết cho RestoreFiltersFromQuery hoạt động.
        //BindDepartments();
        BindFilterMenus();
    }

    private void RestoreFiltersFromQuery()
    {
        var qs = Request.QueryString;

        // CateId đã được lấy ở Page_Load, không cần lấy lại ở đây
        string menu = qs["menu"] ?? ""; // Đã bị xóa, không dùng nữa
        string type = qs["type"] ?? ""; // Đã bị xóa, không dùng nữa


        string q = qs["q"] ?? "";
        string d1 = qs["d1"] ?? "";
        string d2 = qs["d2"] ?? "";
        string ps = qs["ps"] ?? "";


        // Restore filter menu (THÊM ĐOẠN NÀY)
        if (!string.IsNullOrEmpty(menu) && ddlFilterMenu.Items.FindByValue(menu) != null)
        {
            ddlFilterMenu.SelectedValue = menu;
        }

        // Restore filter menu (THÊM ĐOẠN NÀY)
        if (!string.IsNullOrEmpty(type) && ddlFileType.Items.FindByValue(type) != null)
        {
            ddlFileType.SelectedValue = type;
        }

        // Restore keyword, date filters
        if (!string.IsNullOrEmpty(q)) txtKeyword.Text = q;
        if (!string.IsNullOrEmpty(d1)) txtStartDate.Text = d1;
        if (!string.IsNullOrEmpty(d2)) txtEndDate.Text = d2;

        // Restore PageSize
        if (!string.IsNullOrEmpty(ps) && DropDownPageSize.Items.FindByValue(ps) != null)
            DropDownPageSize.SelectedValue = ps;
    }


    private string BuildUrl(int page)
    {
        var qs = System.Web.HttpUtility.ParseQueryString(string.Empty);

        qs["p"] = page.ToString();
        qs["ps"] = DropDownPageSize.SelectedValue;

        var menu = ddlFilterMenu.SelectedValue?.Trim();
        var type = ddlFileType.SelectedValue?.Trim();

        var q = txtKeyword.Text?.Trim();
        var d1 = txtStartDate.Text?.Trim();
        var d2 = txtEndDate.Text?.Trim();

        if (!string.IsNullOrEmpty(menu)) qs["menu"] = menu;

        if (!string.IsNullOrEmpty(type)) qs["type"] = type;
        if (!string.IsNullOrEmpty(q)) qs["q"] = q;
        if (!string.IsNullOrEmpty(d1)) qs["d1"] = d1;
        if (!string.IsNullOrEmpty(d2)) qs["d2"] = d2;

        return BuildCorrectUrl(qs);
    }

    private string BuildCorrectUrl(System.Collections.Specialized.NameValueCollection qs)
    {
        // 1️⃣ Host thật (Cloudflare / Docker / IIS)
        string host =
            Request.Headers["X-Forwarded-Host"] ??
            Request.Headers["Host"] ??
            Request.Url.Authority;

        // 2️⃣ Scheme thật
        //string scheme =
        //    Request.Headers["X-Forwarded-Proto"] ??
        //    (Request.IsSecureConnection ? "https" : "http");
        string scheme;
        if (host.StartsWith("localhost", StringComparison.OrdinalIgnoreCase) ||
            host.StartsWith("127.0.0.1"))
        {
            scheme = "http"; // localhost thì dùng http
        }
        else
        {
            scheme = "https"; // production luôn dùng https
        }

        // 3️⃣ Prefix thư mục (bpm)
        string prefix = ConfigurationManager.AppSettings["appendStr"];
        prefix = string.IsNullOrEmpty(prefix) ? "/" : "/" + prefix.Trim('/') + "/";

        // 4️⃣ Lấy file hiện tại
        string pageName = System.IO.Path.GetFileName(Request.Path);

        // 5️⃣ Ghép query
        string qsText = qs.ToString();

        return $"{scheme}://{host}{prefix}{pageName}?{qsText}";
    }

    /// <summary>
    /// Tạo HTML phân trang dựa trên tổng dòng, kích thước trang và trang hiện tại; link được build qua BuildUrl().
    /// </summary>
    private void BuildPagination_ByUrl(int totalRows, int pageSize, int currentPage)
    {
        if (pageSize <= 0) pageSize = 10;
        int totalPages = (int)Math.Ceiling(totalRows / (double)pageSize);
        if (totalPages <= 1) { Lit_VersionPage.Text = ""; return; }

        var sb = new StringBuilder();

        // Prev
        sb.AppendFormat("<li class='page-item {0}'><a class='page-link' href='{1}' aria-label='Previous'>&laquo;</a></li>",
            currentPage <= 1 ? "disabled" : "",
            currentPage <= 1 ? "#" : BuildUrl(currentPage - 1));

        // Window ±2
        int start = Math.Max(1, currentPage - 2);
        int end = Math.Min(totalPages, currentPage + 2);
        for (int i = start; i <= end; i++)
        {
            sb.AppendFormat("<li class='page-item {0}'><a class='page-link' href='{1}'>{2}</a></li>",
                i == currentPage ? "active" : "",
                BuildUrl(i),
                i);
        }

        // Next
        sb.AppendFormat("<li class='page-item {0}'><a class='page-link' href='{1}' aria-label='Next'>&raquo;</a></li>",
            currentPage >= totalPages ? "disabled" : "",
            currentPage >= totalPages ? "#" : BuildUrl(currentPage + 1));

        Lit_VersionPage.Text = sb.ToString();
    }



    #endregion


    #region Load data and dropdown
    // Load data for dropdown
    private void BindFilterMenus()
    {
        //ddlFilterMenu.Items.Clear();
        //ddlFilterMenu.Items.Add(new System.Web.UI.WebControls.ListItem("全部", ""));

        string sql = @"
                SELECT m.Menu_id, m.Menu_Name
                FROM dk_Menu m
                WHERE m.Menu_IsWork = 1 and m.Menu_ParentId=72
                  
                ORDER BY m.Menu_Ord, m.Menu_id;";

        DB_Action d1 = new DB_Action();
        d1.SQL_command = sql;
        d1.Paramet_cm.Clear();
        d1.DB_dr = d1.DataReaderDB_parameters(d1.SQL_command, d1.Paramet_cm);

        while (d1.DB_dr.Read())
        {
            //ddlFilterMenu.Items.Add(
            //    new ListItem(
            //        d1.DB_dr["Menu_Name"].ToString(),
            //        d1.DB_dr["Menu_id"].ToString()
            //    )
            //);

            string menuId = d1.DB_dr["Menu_id"].ToString();
            string menuName = d1.DB_dr["Menu_Name"].ToString();

            ListItem item = new ListItem(menuName, menuId);

            // Tự động tạo i18n key theo quy ước: menu_<id>
            // Hoặc: menu_<tên_không_dấu>
            item.Attributes.Add("data-i18n", "menu_" + menuId);

            ddlFilterMenu.Items.Add(item);
        }
        d1.DataReader_Dispose();
    }

    // Load data for table
    private void LoadData(int page)
    {
        string fMenu = (ddlFilterMenu.SelectedValue ?? "").Trim();
        string fType = (ddlFileType.SelectedValue ?? "").Trim();

        string keyword = (txtKeyword.Text ?? "").Trim();
        string d1Str = (txtStartDate.Text ?? "").Trim();
        string d2Str = (txtEndDate.Text ?? "").Trim();

        int rowStart = (page - 1) * PageSize + 1;
        int rowEnd = page * PageSize;

        // ----------- COUNT -----------
        // Đếm số lượng DocID duy nhất (mỗi Doc_ParentID chỉ đếm 1 lần)
        //    string sqlCount = @"
        //    SELECT COUNT(DISTINCT COALESCE(d.Doc_ParentID, d.Doc_ID)) AS Cnt
        //    FROM dk_Doc d
        //    JOIN dk_Menu m ON m.Menu_id = d.Doc_MenuId
        //    WHERE 1=1
        //      AND (@MenuId = '' OR d.Doc_MenuId = @MenuId)
        //      AND (@Keyword = '' OR d.Doc_FileName LIKE '%' + @Keyword + '%')
        //      AND (@DateStart = '' OR d.Doc_CreatedAt >= CONVERT(datetime2, @DateStart, 120))
        //      AND (@DateEnd = '' OR d.Doc_CreatedAt < DATEADD(day, 1, CONVERT(datetime2, @DateEnd, 120)));
        //";

        string sqlCount = @"
    SELECT COUNT(*) AS TotalCnt
FROM (
    -- Gộp tất cả GroupID từ cả 2 nguồn, dedup bằng UNION (không phải UNION ALL)
    SELECT COALESCE(d.Doc_ParentID, d.Doc_ID) AS GroupID
    FROM dk_Doc d
    JOIN dk_Menu m ON m.Menu_id = d.Doc_MenuId
    JOIN BASUSR u ON u.USR011 = d.Doc_CreatedBy
    WHERE 1=1
      AND (@MenuId = '' OR d.Doc_MenuId = @MenuId)
      AND (@Doc_Ext = '' OR d.Doc_Ext = @Doc_Ext)
      AND (@Keyword = '' 
            OR LOWER(d.Doc_FileName) LIKE N'%' + LOWER(@Keyword) + N'%' 
            OR LOWER(d.Doc_CreatedBy) LIKE N'%' + LOWER(@Keyword) + N'%' 
            OR LOWER(u.USR002) LIKE N'%' + LOWER(@Keyword) + N'%'
        )
      AND (@DateStart = '' OR d.Doc_CreatedAt >= CONVERT(datetime2, @DateStart, 120))
      AND (@DateEnd   = '' OR d.Doc_CreatedAt < DATEADD(day, 1, CONVERT(datetime2, @DateEnd, 120)))

    UNION  -- ← UNION thay vì UNION ALL, tự dedup GroupID trùng

    SELECT r.DocRecord_GroupID AS GroupID
    FROM dk_DocRecord r
    LEFT JOIN dk_Doc d ON d.Doc_ID = r.DocRecord_DocID
    WHERE d.Doc_ID IS NULL
      AND (@MenuId = '' OR r.DocRecord_MenuId = @MenuId)
      AND (@Keyword = '' OR r.DocRecord_FileName LIKE '%' + @Keyword + '%')
) AS Combined
";


        int totalRows = 0;
        DB_Action dc = new DB_Action();
        dc.SQL_command = sqlCount;
        dc.Paramet_cm.Clear();
        dc.Paramet_cm.Add("@MenuId", fMenu);
        dc.Paramet_cm.Add("@Doc_Ext", fType);
        dc.Paramet_cm.Add("@Keyword", keyword);
        dc.Paramet_cm.Add("@DateStart", d1Str);
        dc.Paramet_cm.Add("@DateEnd", d2Str);
        dc.DB_dr = dc.DataReaderDB_parameters(dc.SQL_command, dc.Paramet_cm);
        if (dc.DB_dr.Read())
            int.TryParse(dc.DB_dr[0].ToString(), out totalRows);
        dc.DataReader_Dispose();

        // ----------- PAGE DATA -----------
        // Lấy 1 Doc đại diện cho mỗi Doc_ParentID, NHƯNG TRẢ VỀ CÙNG TÊN CỘT NHƯ CŨ
        string sqlPage = @"WITH LatestDocs AS
(
  SELECT
      d.Doc_ID,
      d.Doc_FileName,
      d.Doc_Ext,
      d.Doc_Sort,
      d.Doc_Status,
      d.Doc_CreatedAt,
      d.Doc_CreatedBy,
      d.Doc_MenuId,
      COALESCE(d.Doc_ParentID, d.Doc_ID) AS GroupID,
      m.Menu_Name,
      u.USR002 AS CreatedByName,
      ROW_NUMBER() OVER (
          PARTITION BY COALESCE(d.Doc_ParentID, d.Doc_ID)
          ORDER BY d.Doc_CreatedAt DESC, d.Doc_ID DESC
      ) AS version_rn
  FROM dk_Doc d
  JOIN dk_Menu m ON m.Menu_id = d.Doc_MenuId
  JOIN BASUSR u ON u.USR011 = d.Doc_CreatedBy
  WHERE 1=1
    AND (@MenuId = '' OR d.Doc_MenuId = @MenuId)
    AND (@Doc_Ext = '' OR d.Doc_Ext = @Doc_Ext)
    --AND (@Keyword = '' OR d.Doc_FileName LIKE '%' + @Keyword + '%')
    AND (@Keyword = '' 
            OR LOWER(d.Doc_FileName) LIKE N'%' + LOWER(@Keyword) + N'%' 
            OR LOWER(d.Doc_CreatedBy) LIKE N'%' + LOWER(@Keyword) + N'%' 
            OR LOWER(u.USR002) LIKE N'%' + LOWER(@Keyword) + N'%'
        )
    AND (@DateStart = '' OR d.Doc_CreatedAt >= CONVERT(datetime2, @DateStart, 120))
    AND (@DateEnd = '' OR d.Doc_CreatedAt < DATEADD(day, 1, CONVERT(datetime2, @DateEnd, 120)))
),

-- ✅ THÊM: Lấy các record mồ côi (Doc đã bị xóa khỏi dk_Doc)
OrphanRecords AS
(
  SELECT
      r.DocRecord_DocID,
      r.DocRecord_FileName,
      r.DocRecord_Sort,
      NULL AS Doc_Status,
      r.DocRecord_CreatedAt AS Doc_CreatedAt,
      r.DocRecord_CreatedBy,
      r.DocRecord_MenuId,
      r.DocRecord_GroupID AS GroupID,
      m.Menu_Name,
      u.USR002 AS CreatedByName,
      1 AS version_rn,
      r.DocRecord_VersionNo,
      r.DocRecord_Action,
      ROW_NUMBER() OVER (
          PARTITION BY r.DocRecord_GroupID
          ORDER BY r.DocRecord_CreatedAt DESC
      ) AS record_rn
  FROM dk_DocRecord r
  LEFT JOIN dk_Doc d ON d.Doc_ID = r.DocRecord_DocID
  LEFT JOIN dk_Menu m ON m.Menu_id = r.DocRecord_MenuId
  LEFT JOIN BASUSR u ON u.USR011 = r.DocRecord_CreatedBy
  WHERE d.Doc_ID IS NULL  -- ✅ Chỉ lấy những doc KHÔNG còn trong dk_Doc
    AND (@MenuId = '' OR r.DocRecord_MenuId = @MenuId)
    AND (@Keyword = '' OR r.DocRecord_FileName LIKE '%' + @Keyword + '%')
),

-- Gộp 2 nguồn, đánh rank theo GroupID để dedup
Q_Raw AS
(
    -- Doc còn tồn tại trong dk_Doc
    SELECT
        ld.Doc_ID          AS DocRecord_DocID,
        ld.Doc_FileName    AS DocRecord_FileName,
        ld.Doc_Sort        AS DocRecord_Sort,
        ld.Doc_Status      AS DocRecord_Status,
        ld.Menu_Name,
        COALESCE(r.DocRecord_VersionNo, '1.0') AS DocRecord_VersionNo,
        COALESCE(r.DocRecord_CreatedAt, ld.Doc_CreatedAt) AS DocRecord_CreatedAt,
        ld.Doc_CreatedBy   AS DocRecord_CreatedBy,
        CASE COALESCE(r.DocRecord_Action, 0)
            WHEN 0 THEN N'Pending'
            WHEN 1 THEN N'Review'
            WHEN 2 THEN N'Approved'
            WHEN 3 THEN N'Rejected'
            WHEN 4 THEN N'Download'
            WHEN 5 THEN N'View'
            WHEN 6 THEN N'Delete'
            WHEN 7 THEN N'Getback'
            ELSE N'Unknown'
        END AS ActionText,
        ld.CreatedByName,
        ld.Doc_MenuId      AS DocRecord_MenuId,
        ld.GroupID,        -- ← giữ lại để dedup
        COALESCE(r.DocRecord_CreatedAt, ld.Doc_CreatedAt) AS SortTime  -- ← dùng để chọn mới nhất
    FROM LatestDocs ld
    LEFT JOIN (
        SELECT DocRecord_GroupID, DocRecord_VersionNo, DocRecord_CreatedAt, DocRecord_Action,
               ROW_NUMBER() OVER (
                   PARTITION BY DocRecord_GroupID
                   ORDER BY DocRecord_CreatedAt DESC, DocRecord_ID DESC
               ) AS record_rn
        FROM dk_DocRecord
    ) r ON r.DocRecord_GroupID = ld.GroupID AND r.record_rn = 1
    WHERE ld.version_rn = 1

    UNION ALL

    -- Doc đã bị xóa, chỉ còn trong dk_DocRecord
    SELECT
        o.DocRecord_DocID,
        o.DocRecord_FileName,
        o.DocRecord_Sort,
        o.Doc_Status       AS DocRecord_Status,
        o.Menu_Name,
        COALESCE(o.DocRecord_VersionNo, '1.0') AS DocRecord_VersionNo,
        o.Doc_CreatedAt    AS DocRecord_CreatedAt,
        o.DocRecord_CreatedBy,
        CASE o.DocRecord_Action
            WHEN 0 THEN N'Pending'
            WHEN 1 THEN N'Review'
            WHEN 2 THEN N'Approved'
            WHEN 3 THEN N'Rejected'
            WHEN 4 THEN N'Download'
            WHEN 5 THEN N'Edit'
            WHEN 6 THEN N'Delete'
            WHEN 7 THEN N'Getback'
            ELSE N'Unknown'
        END AS ActionText,
        o.CreatedByName,
        o.DocRecord_MenuId,
        o.GroupID,         -- ← giữ lại để dedup
        o.Doc_CreatedAt    AS SortTime
    FROM OrphanRecords o
    WHERE o.record_rn = 1
),

-- ← THÊM TẦNG NÀY: dedup theo GroupID, chỉ giữ record mới nhất
Q_Dedup AS
(
    SELECT *,
           ROW_NUMBER() OVER (
               PARTITION BY GroupID
               ORDER BY SortTime DESC, DocRecord_DocID DESC  -- mới nhất theo thời gian, tie-break bằng ID
           ) AS group_rn
    FROM Q_Raw
),

Q AS
(
    SELECT *,
           ROW_NUMBER() OVER (
               ORDER BY SortTime DESC, DocRecord_DocID DESC
           ) AS rn
    FROM Q_Dedup
    WHERE group_rn = 1  -- ← chỉ giữ 1 record mới nhất mỗi GroupID
)
SELECT
    DocRecord_DocID,
    DocRecord_FileName,
    DocRecord_Sort,
    DocRecord_Status,
    Menu_Name,
    DocRecord_VersionNo,
    DocRecord_CreatedAt,
    DocRecord_CreatedBy,
    ActionText,
    CreatedByName,
    DocRecord_MenuId
FROM Q
WHERE rn BETWEEN @RowStart AND @RowEnd
ORDER BY rn;";

        DB_Action dp = new DB_Action();
        dp.SQL_command = sqlPage;
        dp.Paramet_cm.Clear();
        dp.Paramet_cm.Add("@MenuId", fMenu);
        dp.Paramet_cm.Add("@Doc_Ext", fType);
        dp.Paramet_cm.Add("@Keyword", keyword);
        dp.Paramet_cm.Add("@DateStart", d1Str);
        dp.Paramet_cm.Add("@DateEnd", d2Str);
        dp.Paramet_cm.Add("@RowStart", rowStart.ToString());
        dp.Paramet_cm.Add("@RowEnd", rowEnd.ToString());

        var dt = new DataTable();
        dp.DB_dr = dp.DataReaderDB_parameters(dp.SQL_command, dp.Paramet_cm);
        dt.Load(dp.DB_dr);
        dp.DataReader_Dispose();

        // Bind
        phNoData.Visible = dt.Rows.Count == 0;
        rptDocs.DataSource = dt;
        rptDocs.DataBind();

        // Pagination
        BuildPagination_ByUrl(totalRows, PageSize, page);
    }

    #endregion


    /// <summary>
    /// 查詢事件
    /// </summary>
    protected void Search(object sender, EventArgs e)
    {
        Response.Redirect(BuildUrl(1));
    }


    #region Modal Version
    public class VersionViewModel
    {
        public string UploaderName { get; set; } // Người tải lên (DocRecord_CreatedBy)
        public string FileName { get; set; } // Người tải lên (DocRecord_CreatedBy)

        public string UploadTime { get; set; }   // Thời gian (DocRecord_CreatedAt)
        public string VersionNo { get; set; }    // Số phiên bản (DocRecord_VersionNo)
        //public string DownloadUrl { get; set; }  // URL để tải file
        public string DocID { get; set; }
    }
    public class VersionHistoryPayload
    {
        public List<VersionViewModel> Versions { get; set; }
        public int TotalRecords { get; set; }
    }


    // thay thế cho hàm kề trên
    [WebMethod]
    public static VersionHistoryPayload GetVersionHistory(string docId, int page, int pageSize)
    {
        var payload = new VersionHistoryPayload
        {
            Versions = new List<VersionViewModel>(),
            TotalRecords = 0
        };

        //if (docId <= 0)
        //{
        //    return payload; // Trả về rỗng nếu docId không hợp lệ
        //}
        if(string.IsNullOrEmpty(docId)) return payload;

        DB_Action db = new DB_Action();
        try
        {
            // ====== CHỌN 1 TRONG 2 OPTION DƯỚI ĐÂY ======
            // ====== OPTION A: ĐẾM + LẤY THEO BẢNG dk_DocVersion (mỗi phiên bản 1 dòng) ======
            //        string sqlCount = @"
            //    SELECT COUNT(1)
            //    FROM dk_DocVersion dv
            //    JOIN dk_Doc d ON dv.DocVersion_DocID = d.Doc_ID
            //    WHERE d.Doc_ParentID = (SELECT Doc_ParentID FROM dk_Doc WHERE Doc_ID = @DocID)
            //      AND dv.DocVersion_VersionNo <> '0';
            //";

            //// ====== OPTION B: ĐẾM + LẤY THEO BẢNG dk_DocRecord (lịch sử log đầy đủ) ======
            string sqlCount = @"
                SELECT COUNT(DISTINCT r.DocRecord_DocID)
                FROM dk_DocRecord r
                JOIN dk_Doc d ON r.DocRecord_DocID = d.Doc_ID
                WHERE d.Doc_ParentID = (SELECT Doc_ParentID FROM dk_Doc WHERE Doc_ID = @DocID)
                  AND r.DocRecord_VersionNo <> '0';
            ";

            db.SQL_command = sqlCount;
            db.Paramet_cm.Clear();
            db.Paramet_cm.Add("@DocID", docId.ToString());

            db.DB_dr = db.DataReaderDB_parameters(db.SQL_command, db.Paramet_cm);
            if (db.DB_dr.Read())
            {
                int.TryParse(db.DB_dr[0].ToString(), out int total);
                payload.TotalRecords = total;
            }
            db.DataReader_Dispose();

            if (payload.TotalRecords == 0)
            {
                return payload;
            }

            // ----- BƯỚC 2: Lấy dữ liệu phân trang -----
            int rowStart = (page - 1) * pageSize + 1;
            int rowEnd = page * pageSize;

            // ====== OPTION A: PHÂN TRANG THEO dk_DocVersion (mỗi phiên bản 1 dòng) ======
            //        string sqlPage = @"
            //    WITH CTE AS (
            //        SELECT
            //            dv.DocVersion_ID                   AS DocRecord_ID,          -- CHÚ Ý: là DocVersion_ID
            //            d.Doc_FileName                     AS DocRecord_FileName,
            //            dv.DocVersion_UploadedBy           AS DocRecord_CreatedBy,
            //            dv.DocVersion_UploadedAt           AS DocRecord_CreatedAt,
            //            dv.DocVersion_VersionNo            AS DocRecord_VersionNo,   -- giữ cho đủ cột, trùng với dưới
            //            dv.DocVersion_VersionNo            AS DocVersion_VersionNo,
            //            ROW_NUMBER() OVER (
            //                ORDER BY dv.DocVersion_UploadedAt DESC,
            //                         TRY_CAST(PARSENAME(dv.DocVersion_VersionNo, 3) AS INT) DESC,
            //                         TRY_CAST(PARSENAME(dv.DocVersion_VersionNo, 2) AS INT) DESC,
            //                         TRY_CAST(PARSENAME(dv.DocVersion_VersionNo, 1) AS INT) DESC
            //            ) AS rn
            //        FROM dk_DocVersion dv
            //        JOIN dk_Doc d ON dv.DocVersion_DocID = d.Doc_ID
            //        WHERE d.Doc_ParentID = (SELECT Doc_ParentID FROM dk_Doc WHERE Doc_ID = @DocID)
            //          AND dv.DocVersion_VersionNo <> '0'
            //    )
            //    SELECT
            //        DocRecord_ID,
            //        DocRecord_FileName,
            //        DocRecord_CreatedBy,
            //        DocRecord_CreatedAt,
            //        DocRecord_VersionNo,
            //        DocVersion_VersionNo
            //    FROM CTE
            //    WHERE rn BETWEEN @RowStart AND @RowEnd
            //    ORDER BY rn;
            //";

            //// ====== OPTION B: PHÂN TRANG THEO dk_DocRecord (lịch sử log đầy đủ) ======
            //string sqlPage = @"
            //    WITH CTE AS (
            //        SELECT
            //            r.DocRecord_ID,
            //            r.DocRecord_FileName,
            //            r.DocRecord_CreatedBy,
            //            r.DocRecord_CreatedAt,
            //            r.DocRecord_VersionNo,
            //            r.DocRecord_VersionNo         AS DocVersion_VersionNo, -- giữ cùng tên cột
            //            ROW_NUMBER() OVER (ORDER BY r.DocRecord_CreatedAt DESC, r.DocRecord_ID DESC) AS rn
            //        FROM dk_DocRecord r
            //        JOIN dk_Doc d ON r.DocRecord_DocID = d.Doc_ID
            //        WHERE d.Doc_ParentID = (SELECT Doc_ParentID FROM dk_Doc WHERE Doc_ID = @DocID)
            //          AND r.DocRecord_VersionNo <> '0'
            //    )
            //    SELECT
            //        DocRecord_ID,
            //        DocRecord_FileName,
            //        DocRecord_CreatedBy,
            //        DocRecord_CreatedAt,
            //        DocRecord_VersionNo,
            //        DocVersion_VersionNo
            //    FROM CTE
            //    WHERE rn BETWEEN @RowStart AND @RowEnd
            //    ORDER BY rn;
            //";

            //// ====== OPTION C: Chỉ lấy phiên bản cao nhất của từng phiên bản ======
            string sqlPage = @"
                WITH DocVersion_Latest AS (
    -- Lấy version mới nhất của từng Doc trong dk_DocVersion
    SELECT
        DocVersion_DocID,
        DocVersion_VersionNo,
        DocVersion_UploadedBy,
        DocVersion_UploadedAt,
        ROW_NUMBER() OVER (
            PARTITION BY DocVersion_DocID
            ORDER BY DocVersion_UploadedAt DESC
        ) AS rn_ver
    FROM dk_DocVersion
),
CTE_Latest AS (
    SELECT
        r.DocRecord_ID,
        r.DocRecord_FileName,
        v.DocVersion_UploadedBy,
        v.DocVersion_UploadedAt,
        r.DocRecord_VersionNo,
        v.DocVersion_VersionNo,
        v.DocVersion_DocID,
        ROW_NUMBER() OVER (
            PARTITION BY r.DocRecord_DocID
            ORDER BY r.DocRecord_CreatedAt DESC, r.DocRecord_ID DESC
        ) AS rn_doc
    FROM dk_DocRecord r
    JOIN dk_Doc d 
        ON r.DocRecord_DocID = d.Doc_ID
    JOIN DocVersion_Latest v 
        ON v.DocVersion_DocID = d.Doc_ID
       AND v.rn_ver = 1              -- version mới nhất của từng Doc
    WHERE d.Doc_ParentID = (
              SELECT Doc_ParentID FROM dk_Doc WHERE Doc_ID = @DocID
          )
      AND r.DocRecord_VersionNo <> '0'
),
CTE AS (
    SELECT
        DocRecord_ID,
        DocRecord_FileName,
        DocVersion_UploadedBy,
        DocVersion_UploadedAt,
        DocRecord_VersionNo,
        DocVersion_VersionNo,
        DocVersion_DocID,
        ROW_NUMBER() OVER (
            ORDER BY DocVersion_UploadedAt DESC, DocRecord_ID DESC
        ) AS rn
    FROM CTE_Latest
    WHERE rn_doc = 1
)
SELECT
    DocRecord_ID,
    DocRecord_FileName,
    DocVersion_UploadedBy,
    DocVersion_UploadedAt,
    DocRecord_VersionNo,
    DocVersion_VersionNo,
    DocVersion_DocID
FROM CTE
WHERE rn BETWEEN @RowStart AND @RowEnd
ORDER BY rn;
            ";

            db.SQL_command = sqlPage;
            db.Paramet_cm.Clear();
            db.Paramet_cm.Add("@DocID", docId.ToString());
            db.Paramet_cm.Add("@RowStart", rowStart.ToString());
            db.Paramet_cm.Add("@RowEnd", rowEnd.ToString());

            db.DB_dr = db.DataReaderDB_parameters(db.SQL_command, db.Paramet_cm);
            while (db.DB_dr.Read())
            {
                payload.Versions.Add(new VersionViewModel
                {
                    //UploaderName = db.DB_dr["DocRecord_CreatedBy"].ToString(),
                    FileName = db.DB_dr["DocRecord_FileName"].ToString(),
                    //UploadTime = Convert.ToDateTime(db.DB_dr["DocRecord_CreatedAt"]).ToString("yyyy/MM/dd HH:mm:ss"),
                    // ✅ ĐÚNG - khớp với tên cột trong query mới
                    UploaderName = db.DB_dr["DocVersion_UploadedBy"].ToString(),
                    UploadTime = Convert.ToDateTime(db.DB_dr["DocVersion_UploadedAt"]).ToString("yyyy/MM/dd HH:mm:ss"),

                    VersionNo = db.DB_dr["DocVersion_VersionNo"].ToString(),
                    // NOTE:
                    // OPTION A: DocRecord_ID = DocVersion_ID -> nếu cần download theo version, bạn đổi URL phù hợp:
                    // DownloadUrl = $"DownloadFile.aspx?vid={db.DB_dr["DocRecord_ID"]}"
                    // OPTION B: DocRecord_ID = DocRecord_ID như cũ:
                    //DownloadUrl = $"DownloadFile.aspx?id={db.DB_dr["DocRecord_ID"]}"
                    DocID = db.DB_dr["DocVersion_DocID"].ToString()

                });
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine("GetVersionHistory Error: " + ex.ToString());
        }
        finally
        {
            if (db.DB_dr != null && !db.DB_dr.IsClosed)
            {
                db.DataReader_Dispose();
            }
        }


        return payload;
    }
    #endregion


    #region Modal Action
    public class LatestActionInfo
    {
        public string LatestUploader { get; set; }
        public string LatestUploadDate { get; set; }
    }

    public class ActionViewModel
    {
        public string UploaderName { get; set; }

        public string Action { get; set; }
        public string UploadTime { get; set; }
        public string VersionNo { get; set; }
        public string DownloadUrl { get; set; }
    }
    public class ActionHistoryPayload
    {
        public List<ActionViewModel> Actions { get; set; }
        public int TotalRecords { get; set; }
        public LatestActionInfo HeaderInfo { get; set; } 
    }


    [WebMethod]
    public static ActionHistoryPayload GetActionHistory(
    string docId,
    int page,
    int pageSize,
    string startDate,
    string endDate)
    {
        var payload = new ActionHistoryPayload
        {
            Actions = new List<ActionViewModel>(),
            TotalRecords = 0,
            HeaderInfo = new LatestActionInfo()
        };

        //if (docId <= 0) return payload;

        DB_Action db = new DB_Action();

        try
        {
            // ===============================
            // BƯỚC 0: LẤY GROUPID TỪ DocRecord
            // ===============================
            string groupId = "";

            string sqlGroup = @"
            SELECT TOP 1 DocRecord_GroupID
            FROM dk_DocRecord
            WHERE DocRecord_DocID = @DocID
            ORDER BY DocRecord_CreatedAt DESC;
        ";

            db.SQL_command = sqlGroup;
            db.Paramet_cm.Clear();
            db.Paramet_cm.Add("@DocID", docId);

            db.DB_dr = db.DataReaderDB_parameters(db.SQL_command, db.Paramet_cm);
            if (db.DB_dr.Read())
            {
                groupId = db.DB_dr["DocRecord_GroupID"].ToString();
            }
            db.DataReader_Dispose();

            if (string.IsNullOrWhiteSpace(groupId)) return payload;

            // ===============================
            // HEADER: action mới nhất
            // ===============================
            //    string sqlHeader = @"
            //    SELECT TOP 1
            //        DocRecord_CreatedBy,
            //        DocRecord_CreatedAt
            //    FROM dk_DocRecord
            //    WHERE DocRecord_GroupID = @GroupID
            //    ORDER BY DocRecord_CreatedAt DESC;
            //";

            //== File : created by, created at từ bảng dk_Doc mới nhất trong nhóm record ==    
            string sqlHeader = @"
            SELECT TOP 1
                rc.DocRecord_CreatedBy,
                rc.DocRecord_CreatedAt,
                d.Doc_CreatedBy,
                d.Doc_CreatedAt
            FROM dk_DocRecord rc
            Left JOIN dk_Doc d ON rc.DocRecord_DocID = d.Doc_ID
            WHERE rc.DocRecord_DocID = d.Doc_ID AND rc.DocRecord_GroupID = @GroupID
            ORDER BY rc.DocRecord_CreatedAt DESC;
        ";

            db.SQL_command = sqlHeader;
            db.Paramet_cm.Clear();
            db.Paramet_cm.Add("@GroupID", groupId.ToString());

            db.DB_dr = db.DataReaderDB_parameters(db.SQL_command, db.Paramet_cm);
            if (db.DB_dr.Read())
            {
                //payload.HeaderInfo.LatestUploader =
                //    db.DB_dr["DocRecord_CreatedBy"].ToString();

                //payload.HeaderInfo.LatestUploadDate =
                //    Convert.ToDateTime(db.DB_dr["DocRecord_CreatedAt"])
                //        .ToString("yyyy/MM/dd HH:mm:ss");

                payload.HeaderInfo.LatestUploader =
                    db.DB_dr["Doc_CreatedBy"].ToString();

                payload.HeaderInfo.LatestUploadDate =
                    Convert.ToDateTime(db.DB_dr["Doc_CreatedAt"])
                        .ToString("yyyy/MM/dd HH:mm:ss");
            }
            db.DataReader_Dispose();

            // ===============================
            // CHUẨN HOÁ FILTER NGÀY
            // ===============================
            DateTime? start = null, end = null;

            if (!string.IsNullOrWhiteSpace(startDate) &&
                DateTime.TryParse(startDate, out var s))
            {
                start = s.Date;
            }

            if (!string.IsNullOrWhiteSpace(endDate) &&
                DateTime.TryParse(endDate, out var e))
            {
                end = e.Date.AddDays(1).AddTicks(-1);
            }

            if (start.HasValue && !end.HasValue)
                end = start.Value.Date.AddDays(1).AddTicks(-1);

            if (start.HasValue && end.HasValue && end < start)
            {
                var tmp = start.Value;
                start = end.Value.Date;
                end = tmp.Date.AddDays(1).AddTicks(-1);
            }

            string dateFilter = "";
            if (start.HasValue && end.HasValue)
                dateFilter = " AND DocRecord_CreatedAt BETWEEN @Start AND @End ";

            // ===============================
            // BƯỚC 1: COUNT
            // ===============================
            string sqlCount = @"
            SELECT COUNT(1)
            FROM dk_DocRecord
            WHERE DocRecord_GroupID = @GroupID
                AND DocRecord_CreatedAt >= DATEADD(DAY, -30, CAST(GETDATE() AS DATE))
        " + dateFilter;

            db.SQL_command = sqlCount;
            db.Paramet_cm.Clear();
            db.Paramet_cm.Add("@GroupID", groupId.ToString());

            if (start.HasValue && end.HasValue)
            {
                db.Paramet_cm.Add("@Start", start.Value.ToString("yyyy-MM-dd HH:mm:ss"));
                db.Paramet_cm.Add("@End", end.Value.ToString("yyyy-MM-dd HH:mm:ss"));
            }

            db.DB_dr = db.DataReaderDB_parameters(db.SQL_command, db.Paramet_cm);
            if (db.DB_dr.Read())
            {
                int.TryParse(db.DB_dr[0].ToString(), out int total);
                payload.TotalRecords = total;
            }

            db.DataReader_Dispose();

            if (payload.TotalRecords == 0) return payload;

            // ===============================
            // BƯỚC 2: PAGE DATA
            // ===============================
            int rowStart = (page - 1) * pageSize + 1;
            int rowEnd = page * pageSize;

            string sqlPage = @"
            WITH CTE AS (
                SELECT
                    DocRecord_ID,
                    DocRecord_CreatedBy,
                    DocRecord_CreatedAt,
                    DocRecord_VersionNo,
                    CASE DocRecord_Action
                        WHEN 0 THEN N'Pending'
                        WHEN 1 THEN N'Review'
                        WHEN 2 THEN N'Approved'
                        WHEN 3 THEN N'Rejected'
                        WHEN 4 THEN N'Download'
                        WHEN 5 THEN N'View'
                        WHEN 6 THEN N'Delete'
                        WHEN 7 THEN N'Getback'
                        ELSE N'Unknown'
                    END AS ActionText,
                    ROW_NUMBER() OVER (
                        ORDER BY DocRecord_CreatedAt DESC, DocRecord_ID DESC
                    ) AS rn
                FROM dk_DocRecord
                WHERE DocRecord_GroupID = @GroupID AND DocRecord_CreatedAt >= DATEADD(DAY, -30, CAST(GETDATE() AS DATE))
                " + dateFilter + @"
            )
            SELECT *
            FROM CTE
            WHERE rn BETWEEN @RowStart AND @RowEnd
            ORDER BY rn;
        ";

            db.SQL_command = sqlPage;
            db.Paramet_cm.Clear();
            db.Paramet_cm.Add("@GroupID", groupId.ToString());
            db.Paramet_cm.Add("@RowStart", rowStart.ToString());
            db.Paramet_cm.Add("@RowEnd", rowEnd.ToString());

            if (start.HasValue && end.HasValue)
            {
                db.Paramet_cm.Add("@Start", start.Value.ToString("yyyy-MM-dd HH:mm:ss"));
                db.Paramet_cm.Add("@End", end.Value.ToString("yyyy-MM-dd HH:mm:ss"));
            }

            db.DB_dr = db.DataReaderDB_parameters(db.SQL_command, db.Paramet_cm);
            while (db.DB_dr.Read())
            {
                payload.Actions.Add(new ActionViewModel
                {
                    UploaderName = db.DB_dr["DocRecord_CreatedBy"].ToString(),
                    Action = db.DB_dr["ActionText"].ToString(),
                    UploadTime = Convert.ToDateTime(db.DB_dr["DocRecord_CreatedAt"])
                                    .ToString("yyyy/MM/dd HH:mm:ss"),
                    VersionNo = db.DB_dr["DocRecord_VersionNo"].ToString(),
                    DownloadUrl = $"DownloadFile.aspx?id={db.DB_dr["DocRecord_ID"]}"
                });
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine("GetActionHistory Error: " + ex);
        }
        finally
        {
            if (db.DB_dr != null && !db.DB_dr.IsClosed)
                db.DataReader_Dispose();
        }

        return payload;
    }

    #endregion




}
