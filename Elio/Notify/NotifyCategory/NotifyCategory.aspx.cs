//using OlympusProject.App_Code;
using System;
using System.Collections.Generic;
using System.Data.SqlClient; // Cần cho SqlDataReader
using System.Linq;
using System.Text; // Cần cho StringBuilder
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class NotifyCategory : System.Web.UI.Page
{
    string id = "";
    tool tools = new tool();

    // Cấu hình
    private int sizepg = 10; // Số mục trên mỗi trang
    private int totalRecords = 0;
    private int totalPages = 0;

    protected void Page_Load(object sender, EventArgs e)
    {
        // THAY ĐỔI 2: Đọc và gán giá trị sizepg mỗi khi trang tải
        // Dùng ViewState để lưu lại lựa chọn của người dùng qua các lần postback
        //if (ViewState["PageSize"] != null)
        //{
        //    sizepg = Convert.ToInt32(ViewState["PageSize"]);
        //    ddlPageSize.SelectedValue = sizepg.ToString();
        //}
        //else
        //{
        //    sizepg = 10; // Giá trị mặc định
        //    ViewState["PageSize"] = sizepg;
        //}
        if (!IsPostBack)
        {
            BindData();
        }
    }

    protected void Search_Click(object sender, EventArgs e)
    {
        BindData();
    }

    protected void FilterChanged(object sender, EventArgs e)
    {
        BindData();
    }

    private void BindData()
    {
        // Luôn đọc giá trị sizepg trực tiếp từ DropDownList
        int sizepg = Convert.ToInt32(ddlPageSize.SelectedValue);


        // === BƯỚC 1: LẤY CÁC THAM SỐ TỪ GIAO DIỆN ===
        int page = 1;
        //if (!string.IsNullOrEmpty(Request.QueryString["page"]))
        //{
        //    int.TryParse(Request.QueryString["page"], out page);
        //}

        string eventTarget = Request.Params["__EVENTTARGET"];
        if (eventTarget != ddlPageSize.UniqueID)
        {
            if (!string.IsNullOrEmpty(Request.QueryString["page"]))
            {
                int.TryParse(Request.QueryString["page"], out page);
            }
        }

        if (page < 1) page = 1;

        string keyword = txtKeyword.Text.Trim();
        string statusFilter = ddlFilter.SelectedValue;

        // === BƯỚC 2: ĐẾM TỔNG SỐ BẢN GHI ===
        string whereClause = "";
        DB_Action dbCounter = new DB_Action();
        dbCounter.Paramet_cm.Clear();

        if (!string.IsNullOrEmpty(keyword))
        {
            whereClause += " AND (NotifyCategory_Code LIKE @keyword OR NotifyCategory_Name LIKE @keyword) ";
            dbCounter.Paramet_cm.Add("@keyword", "%" + keyword + "%");
        }
        if (statusFilter != "all")
        {
            whereClause += " AND NotifyCategory_Status = @status ";
            dbCounter.Paramet_cm.Add("@status", statusFilter);
        }

        string countSql = string.Format("SELECT COUNT(*) FROM dk_NotifyCategory WHERE 1=1 {0}", whereClause);
        dbCounter.SQL_command = countSql;
        dbCounter.DB_dr = dbCounter.DataReaderDB_parameters(dbCounter.SQL_command, dbCounter.Paramet_cm);
        if (dbCounter.DB_dr.Read())
        {
            totalRecords = Convert.ToInt32(dbCounter.DB_dr[0]);
        }
        dbCounter.DataReader_Dispose();
        totalPages = (int)Math.Ceiling((double)totalRecords / sizepg);

        // === BƯỚC 3: LẤY DỮ LIỆU CHO TRANG HIỆN TẠI ===
        DB_Action db = new DB_Action();
        db.Paramet_cm.Clear();

        if (!string.IsNullOrEmpty(keyword))
        {
            db.Paramet_cm.Add("@keyword", "%" + keyword + "%");
        }
        if (statusFilter != "all")
        {
            db.Paramet_cm.Add("@status", statusFilter);
        }

        string sql = string.Format(@"
            WITH PagedResults AS (
                SELECT *, ROW_NUMBER() OVER (ORDER BY NotifyCategory_SortOrder ASC, NotifyCategory_ID DESC) AS RowNum
                FROM dk_NotifyCategory WHERE 1=1 {0}
            )
            SELECT * FROM PagedResults WHERE RowNum BETWEEN @StartRow AND @EndRow", whereClause);

        db.SQL_command = sql;
        db.Paramet_cm.Add("@StartRow", ((page - 1) * sizepg + 1).ToString());
        db.Paramet_cm.Add("@EndRow", (page * sizepg).ToString());

        // === BƯỚC 4: TẠO CHUỖI HTML VÀ RENDER RA VIEW ===
        StringBuilder tableRowsHtml = new StringBuilder(); // Chuỗi cho các dòng <tr>
        try
        {
            db.DB_dr = db.DataReaderDB_parameters(db.SQL_command, db.Paramet_cm);
            if (db.DB_dr.HasRows)
            {
                while (db.DB_dr.Read())
                {
                    string id = db.DB_dr["NotifyCategory_ID"].ToString();
                    string code = db.DB_dr["NotifyCategory_Code"].ToString();
                    string name = db.DB_dr["NotifyCategory_Name"].ToString();
                    string sortOrder = db.DB_dr["NotifyCategory_SortOrder"].ToString();
                    bool status = Convert.ToBoolean(db.DB_dr["NotifyCategory_Status"]);
                    string createDate = Convert.ToDateTime(db.DB_dr["NotifyCategory_CreateDate"]).ToString("yyyy/MM/dd HH:mm:ss");
                    string updateDate = Convert.ToDateTime(db.DB_dr["NotifyCategory_UpdateDate"]).ToString("yyyy/MM/dd HH:mm:ss"); // Thay bằng cột ngày sửa nếu có

                    tableRowsHtml.AppendFormat("<tr data-id='{0}'>", id);
                    tableRowsHtml.Append("<td>");
                    tableRowsHtml.Append("<label class='toggle-switch'>");
                    //tableRowsHtml.AppendFormat("<input type='checkbox' {0} disabled />", status ? "checked" : "");
                    tableRowsHtml.AppendFormat("<input type='checkbox' class='status-toggle' data-id='{0}' {1} />",
    id, status ? "checked" : "");
                    tableRowsHtml.Append("<span class='slider'></span>");
                    tableRowsHtml.Append("</label>");
                    tableRowsHtml.Append("</td>");
                    tableRowsHtml.AppendFormat("<td>{0}</td>", code);
                    tableRowsHtml.AppendFormat("<td><a href='NotifyCategory_edit.aspx?id={0}'>{1}</a></td>", id, name);
                    tableRowsHtml.AppendFormat("<td>{0}</td>", sortOrder);
                    tableRowsHtml.AppendFormat("<td>{0}</td>", createDate);
                    tableRowsHtml.AppendFormat("<td>{0}</td>", updateDate);
                    tableRowsHtml.Append("</tr>");
                }
            }
            else
            {
                tableRowsHtml.Append("<tr><td colspan='6' style='text-align:center;'>No data found.</td></tr>");
            }
        }
        finally
        {
            db.DataReader_Dispose();
        }

        // Gán ĐÚNG chuỗi HTML vào ĐÚNG Literal
        ltrCategoryList.Text = tableRowsHtml.ToString();
        //CreatePagination(page, keyword, statusFilter);
        CreatePagination(page, totalPages, keyword, statusFilter);
    }

    // hàm này đang ko dùng đến có thể xóa đi
    private void CreatePagination(int currentPage, string keyword, string statusFilter)
    {
        //if (totalPages <= 1)
        //{
        //    ltrPagination.Text = ""; // Không hiển thị gì cả nếu chỉ có 1 trang
        //    return;
        //}

        StringBuilder paginationHtml = new StringBuilder();
        paginationHtml.Append("<nav class='pagination'>");

        // Xây dựng URL cơ bản, giữ lại các tham số filter và keyword
        string baseUrl = "NotifyCategory.aspx?";
        if (!string.IsNullOrEmpty(keyword))
        {
            baseUrl += "keyword=" + Server.UrlEncode(keyword) + "&";
        }
        if (statusFilter != "all")
        {
            baseUrl += "status=" + statusFilter + "&";
        }

        // Nút Previous (chỉ hiển thị nếu không phải trang đầu)
        if (currentPage > 1)
        {
            paginationHtml.AppendFormat("<a href='{0}page={1}'>&laquo; prev</a>", baseUrl, currentPage - 1);
        }

        // Các nút số
        for (int i = 1; i <= totalPages; i++)
        {
            if (i == currentPage)
            {
                paginationHtml.AppendFormat("<span class='current'>{0}</span>", i);
            }
            else
            {
                paginationHtml.AppendFormat("<a href='{0}page={1}'>{1}</a>", baseUrl, i);
            }
        }

        // Nút Next (chỉ hiển thị nếu không phải trang cuối)
        if (currentPage < totalPages)
        {
            paginationHtml.AppendFormat("<a href='{0}page={1}' class='next'>next &raquo;</a>", baseUrl, currentPage + 1);
        }

        paginationHtml.Append("</nav>");

        // Gán chuỗi HTML của phân trang vào đúng Literal
        ltrPagination.Text = paginationHtml.ToString();
    }

    // Phân trang
    private void CreatePagination(int currentPage, int totalPages, string keyword, string statusFilter)
    {
        if (totalPages <= 1)
        {
            ltrPagination.Text = "";
            return;
        }

        StringBuilder paginationHtml = new StringBuilder();
        paginationHtml.Append("<nav class='pagination'>");

        string baseUrl = "NotifyCategory.aspx?";
        if (!string.IsNullOrEmpty(keyword))
        {
            baseUrl += "keyword=" + Server.UrlEncode(keyword) + "&";
        }
        if (statusFilter != "all")
        {
            baseUrl += "status=" + statusFilter + "&";
        }

        if (currentPage > 1)
        {
            paginationHtml.AppendFormat("<a href='{0}page={1}'>&laquo; prev</a>", baseUrl, currentPage - 1);
        }

        for (int i = 1; i <= totalPages; i++)
        {
            if (i == currentPage)
            {
                paginationHtml.AppendFormat("<span class='current'>{0}</span>", i);
            }
            else
            {
                paginationHtml.AppendFormat("<a href='{0}page={1}'>{1}</a>", baseUrl, i);
            }
        }

        if (currentPage < totalPages)
        {
            paginationHtml.AppendFormat("<a href='{0}page={1}' class='next'>next &raquo;</a>", baseUrl, currentPage + 1);
        }

        paginationHtml.Append("</nav>");
        ltrPagination.Text = paginationHtml.ToString();
    }


    // HÀM MỚI ĐỂ CẬP NHẬT TRẠNG THÁI QUA AJAX > Switch check
    [WebMethod]
    public static string UpdateCategoryStatus(string categoryId, bool newStatus)
    {
        // 1. Kiểm tra quyền hạn (Giả sử action 3 là "Sửa")
        //ck cks = new ck();
        //Set_Cookies setCookies = new Set_Cookies();
        //string account = setCookies.GetFromCookie("LoginUser", "Account");

        // Bạn cần thay thế "NotifyCategory_List.aspx" bằng tên menu đúng nếu cần
        //if (!cks.ck_Permissions(account, "NotifyCategory_List.aspx", 3))
        //{
        //    return "NoPermission"; // Trả về mã lỗi không có quyền
        //}

        try
        {
            // 2. Cập nhật vào Database
            DB_Action d1 = new DB_Action();
            string sql = "UPDATE dk_NotifyCategory SET NotifyCategory_Status = @Status WHERE NotifyCategory_ID = @ID";

            d1.SQL_command = sql;
            d1.Paramet_cm.Clear();
            d1.Paramet_cm.Add("@Status", (newStatus ? 1 : 0).ToString());
            d1.Paramet_cm.Add("@ID", categoryId);

            // Dùng action = 3 cho việc "Sửa"
            string updateResult = d1.DataReaderUpdateAction_Parameter(d1.SQL_command, d1.Paramet_cm, 3);

            int affectedRows;
            if (int.TryParse(updateResult, out affectedRows) && affectedRows > 0)
            {
                return "Success"; // Thành công
            }
            else
            {
                return "Error: Update failed."; // Lỗi
            }
        }
        catch (Exception ex)
        {
            return "Error: " + ex.Message;
        }
    }



    // THAY ĐỔI 3: Thêm sự kiện mới cho DropDownList > Chọn số dòng xuất hiện trên trang
    protected void PageSize_Changed(object sender, EventArgs e)
    {
        // Lấy giá trị mới từ DropDownList
        sizepg = Convert.ToInt32(ddlPageSize.SelectedValue);

        // Lưu lại lựa chọn vào ViewState
        ViewState["PageSize"] = sizepg;

        // Tải lại dữ liệu (sẽ tự động quay về trang 1)
        BindData();
    }

}
