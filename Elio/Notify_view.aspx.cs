using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using System.Web.UI.WebControls;
using System.Web;

public partial class Notify_view : System.Web.UI.Page
{
    // Biến toàn cục để lưu ID của thông báo
    private int notifyId = 0;

    protected void Page_Load(object sender, EventArgs e)
    {
        // Lấy ID từ URL và kiểm tra
        if (!int.TryParse(Request.QueryString["id"], out notifyId) || notifyId <= 0)
        {
            // Nếu không có ID, có thể chuyển hướng về trang danh sách
            Response.Redirect("Notify.aspx");
            return;
        }

        if (!IsPostBack)
        {
            // Tải thông tin cơ bản của bài viết (chỉ 1 lần)
            LoadArticleInfo();

            // Đặt thứ tự sắp xếp mặc định
            ViewState["SortExpression"] = "LastViewTime";
            ViewState["SortDirection"] = "DESC";

            // Tải và hiển thị dữ liệu log
            BindLogData();
        }
    }


    /// <summary>
    /// Tải thông tin chung của bài viết (Tiêu đề, Ngày đăng, và cả thông tin Danh mục)
    /// Load overview of this notify
    /// </summary>
    private void LoadArticleInfo()
    {
        DB_Action d1 = new DB_Action();

        // === CẬP NHẬT CÂU LỆNH SQL: Thêm LEFT JOIN để lấy thông tin category ===
        d1.SQL_command = @"
        SELECT 
            N.NotifyPublished_Title, 
            N.NotifyPublished_PublishDate, 
            N.NotifyPublished_ViewCount,
            C.NotifyCategory_Name,
            N.NotifyPublished_CategoryCode AS CategoryCode -- Lấy mã category để tạo link
        FROM dk_NotifyPublished N
        LEFT JOIN dk_NotifyCategory C ON N.NotifyPublished_CategoryCode = C.NotifyCategory_Code
        WHERE N.NotifyPublished_ID = @NotifyID";

        d1.Paramet_cm.Add("@NotifyID", notifyId.ToString());

        SqlDataReader reader = d1.DataReaderDB_parameters(d1.SQL_command, d1.Paramet_cm);
        if (reader.Read())
        {
            string title = reader["NotifyPublished_Title"].ToString();
            DateTime publishDate = Convert.ToDateTime(reader["NotifyPublished_PublishDate"]);

            // Lấy thông tin category từ reader. Dùng ?? để xử lý trường hợp không có category
            string categoryName = reader["NotifyCategory_Name"]?.ToString() ?? "Chưa phân loại";
            string categoryCode = reader["CategoryCode"]?.ToString() ?? "all";

            // === CẬP NHẬT GIAO DIỆN ===
            // 1. Điền thông tin cơ bản
            ltrBreadcrumbTitle.Text = HttpUtility.HtmlEncode(title) + "(瀏覽資料)";
            ltrArticleTitle.Text = "【公告】" + HttpUtility.HtmlEncode(title);
            ltrPublishDate.Text = publishDate.ToString("yyyy/MM/dd");

            // 2. Điền thông tin cho breadcrumb category động
            hlCategoryBreadcrumb.Text = categoryName;
            hlCategoryBreadcrumb.NavigateUrl = $"Notify.aspx?category={categoryCode}";

            // Thiết lập link quay lại trang danh sách, có thể giữ lại category đã chọn
            hlBack.NavigateUrl = $"Notify.aspx?category={categoryCode}";
        }
        else
        {
            Response.Redirect("Notify.aspx");
        }
        reader.Close();
    }



    /// <summary>
    /// Hàm chính để tải, lọc, sắp xếp và hiển thị dữ liệu log
    /// Load list user viewed this notify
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

            // cách khác bên dưới
            //sqlBuilder.Append(" AND (L.NotifyViewLog_UserID LIKE @Keyword OR U.USR002 LIKE @Keyword) ");
            //d1.Paramet_cm.Add("@Keyword", "%" + keyword + "%");

        }
        sqlBuilder.Append(" GROUP BY L.NotifyViewLog_UserID, ISNULL(U.USR002, L.NotifyViewLog_UserID) ");
        string sortExpression = ViewState["SortExpression"].ToString();
        string sortDirection = ViewState["SortDirection"].ToString();
        if (sortExpression == "UserName")
        {
            sqlBuilder.Append($" ORDER BY ISNULL(U.USR002, L.NotifyViewLog_UserID) {sortDirection} ");
        }
        else
        {
            sqlBuilder.Append($" ORDER BY {sortExpression} {sortDirection} ");
        }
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
        ltrTotalUsers.Text = dt.Rows.Count.ToString();
        ltrTotalViewsFooter.Text = totalViewsFromLog.ToString(); // <-- Sử dụng giá trị mới

        // **TÙY CHỌN**: Đồng bộ cả số ở header (khuyến khích)
        ltrTotalViews.Text = totalViewsFromLog.ToString();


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
    /// Xử lý sự kiện nhấn nút tìm kiếm
    /// </summary>
    protected void btnSearch_Click(object sender, EventArgs e)
    {
        // Chỉ cần gọi lại hàm BindLogData, nó sẽ tự đọc giá trị mới từ txtKeyword
        BindLogData();
    }

    /// <summary>
    /// Xử lý sự kiện nhấn vào tiêu đề cột để sắp xếp
    /// Sort when click header column
    /// </summary>
    protected void Sort_Click(object sender, EventArgs e)
    {
        LinkButton lnk = (LinkButton)sender;
        string newSortExpression = lnk.CommandArgument;
        string currentSortExpression = ViewState["SortExpression"].ToString();
        string currentSortDirection = ViewState["SortDirection"].ToString();

        // Nếu nhấn vào cùng một cột, đảo chiều sắp xếp
        if (newSortExpression == currentSortExpression)
        {
            ViewState["SortDirection"] = (currentSortDirection == "ASC") ? "DESC" : "ASC";
        }
        else // Nếu nhấn vào cột mới, sắp xếp giảm dần theo cột đó
        {
            ViewState["SortExpression"] = newSortExpression;
            ViewState["SortDirection"] = "DESC";
        }

        // Tải lại dữ liệu với thứ tự sắp xếp mới
        BindLogData();
    }
}