using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.IO;
using System.IO.Compression;   // <-- quan trọng
using System.IO.Packaging;     // thay cho ZipArchive
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml.Linq;
using UglyToad.PdfPig;

public partial class DocumentReview_detail : System.Web.UI.Page
{
    // === 基本參數 ===
    public int PageSize = 10;   // 預設每頁筆數
    public int thisPage = 1;    // 預設頁碼

    tool tools = new tool();
    string af_Account = "";

    private string docId = "";

    private static readonly string WriteLog = ConfigurationManager.AppSettings["WriteLog"] ?? "0";


    protected void Page_Load(object sender, EventArgs e)
    {
        string lang = Request.Cookies["lang"]?.Value ?? "en";

        // Lấy tài khoản người dùng từ cookie ngay khi tải trang
        GetAccountFromCookie();

        // nhận id từ query string: DocumentReview_detail.aspx?id=123
        docId = Request.QueryString["Docid"];

        if (string.IsNullOrEmpty(docId))
        {
            tools.HtmEnd("無效的ID - Invalid ID", 2, "DocumentReview_list.aspx");
            return;
        }

        // check current status of document -> avoid realtime update when user was review/withdraw at the same time
        string stt = NowStatus(docId);
        if(!string.IsNullOrEmpty(stt))
        {
            // Is status was changed to "withdraw" by uploader when reviewer is reviewing -> block and back to list
            if (stt != "1")
            {
                string txtalert;
                switch (lang)
                {
                    case "zh":
                        txtalert = "此檔案的狀態已變更";
                        break;
                    case "vi":
                        txtalert = "Tệp này đã thay đổi trạng thái";
                        break;
                    default:
                        txtalert = "The status of this file has changed";
                        break;
                }
                tools.HtmEnd(txtalert, 2, "DocumentReview_list.aspx");
                return;
            }
        }

        if (!IsPostBack)
        {

            docId = Request.QueryString["Docid"];
            if (string.IsNullOrEmpty(docId))
            {
                // id thiếu -> quay lại list
                Response.Redirect("DocumentReview_list.aspx");
                return;
            }

            // giữ qua postback
            //hidDocId.Value = docId.ToString();

            // nạp dữ liệu hiển thị
            BindDocDetail(docId);

            // Sau khi đã bind dữ liệu, kiểm tra phiên bản để quyết định có hiển thị checkbox không
            CheckVersionAndSetVisibility(docId);

        }
    }


    #region Global function

    /// <summary>
    /// Lấy Account từ cookie, sau đó truy vấn CSDL để lấy UserID (dạng chuỗi nvarchar).
    /// </summary>
    /// <returns>ID (dạng string) của người dùng, hoặc chuỗi rỗng nếu không tìm thấy.</returns>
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


    #endregion


    #region Helper

    //private string MapStatusText(object o)
    //{
    //    int v = 0; int.TryParse(Convert.ToString(o ?? "0"), out v);
    //    if (v == 1) return "已審核";
    //    if (v == 2) return "退回";
    //    return "待核";
    //}
    private string MapStatusValue(object o)
    {
        int v = 0; int.TryParse(Convert.ToString(o ?? "0"), out v);
        if (v == 1) return "approved";
        if (v == 2) return "rejected";
        return "pending";
    }

    // ================== EXTRACTORS ==================
    private string ExtractTextFromPdf(byte[] bytes)
    {
        var sb = new StringBuilder();
        using (var ms = new MemoryStream(bytes))
        using (var pdf = PdfDocument.Open(ms))
        {
            foreach (var page in pdf.GetPages())
                sb.AppendLine(page.Text);
        }
        return sb.ToString();
    }

    // DOCX bằng System.IO.Packaging (WindowsBase) — chạy được trên .NET cũ, có dấu xuống dòng cơ bản
    private string ExtractTextFromDocx(byte[] bytes)
    {
        using (var ms = new MemoryStream(bytes))
        using (var pkg = Package.Open(ms, FileMode.Open, FileAccess.Read))
        {
            var partUri = new Uri("/word/document.xml", UriKind.Relative);
            if (!pkg.PartExists(partUri)) return "";
            var part = pkg.GetPart(partUri);
            using (var s = part.GetStream(FileMode.Open, FileAccess.Read))
            {
                var xdoc = XDocument.Load(s);
                XNamespace w = "http://schemas.openxmlformats.org/wordprocessingml/2006/main";
                var sb = new StringBuilder();
                foreach (var p in xdoc.Descendants(w + "p"))
                {
                    var t = string.Concat(p.Descendants(w + "t").Select(x => x.Value));
                    if (!string.IsNullOrWhiteSpace(t)) sb.AppendLine(t);
                }
                return sb.ToString();
            }
        }
    }

    // XLSX bằng System.IO.Packaging — render text theo từng ô (tab-separated)
    private string ExtractTextFromXlsx(byte[] bytes)
    {
        using (var ms = new MemoryStream(bytes))
        using (var pkg = Package.Open(ms, FileMode.Open, FileAccess.Read))
        {
            XNamespace ns = "http://schemas.openxmlformats.org/spreadsheetml/2006/main";

            // sharedStrings
            var shared = new System.Collections.Generic.List<string>();
            var sstUri = new Uri("/xl/sharedStrings.xml", UriKind.Relative);
            if (pkg.PartExists(sstUri))
            {
                using (var s = pkg.GetPart(sstUri).GetStream(FileMode.Open, FileAccess.Read))
                {
                    var sdoc = XDocument.Load(s);
                    foreach (var si in sdoc.Descendants(ns + "si"))
                    {
                        string str = string.Concat(si.Descendants(ns + "t").Select(t => t.Value));
                        shared.Add(str);
                    }
                }
            }

            var sb = new StringBuilder();
            foreach (var part in pkg.GetParts()
                     .Where(p => p.Uri.OriginalString.StartsWith("/xl/worksheets/sheet")
                             && p.Uri.OriginalString.EndsWith(".xml")))
            {
                using (var s = part.GetStream(FileMode.Open, FileAccess.Read))
                {
                    var xdoc = XDocument.Load(s);
                    foreach (var row in xdoc.Descendants(ns + "row"))
                    {
                        bool first = true;
                        foreach (var c in row.Elements(ns + "c"))
                        {
                            if (!first) sb.Append('\t'); first = false;
                            string t = (string)c.Attribute("t");
                            var v = c.Element(ns + "v");
                            var isNode = c.Element(ns + "is");

                            string cell = "";
                            if (t == "s" && v != null)
                            {
                                if (int.TryParse(v.Value, out int idx) && idx >= 0 && idx < shared.Count)
                                    cell = shared[idx];
                            }
                            else if (isNode != null)
                            {
                                cell = string.Concat(isNode.Descendants(ns + "t").Select(tt => tt.Value));
                            }
                            else if (v != null)
                            {
                                cell = v.Value;
                            }
                            sb.Append(cell);
                        }
                        sb.AppendLine();
                    }
                    sb.AppendLine();
                }
            }
            return sb.ToString();
        }
    }

    #endregion


    #region Load data

    /// <summary>
    /// Đọc thông tin tài liệu + phiên bản hiện hành và bind lên view
    /// </summary>
    private void BindDocDetail(string docId)
    {
        DB_Action d1 = new DB_Action();
        d1.SQL_command = @"
SELECT TOP 1
    d.Doc_ID,
    d.Doc_MenuId,
    d.Doc_Title,
    d.Doc_FileName,
    d.Doc_Ext,
    d.Doc_Sort,
    d.Doc_Status,
    m.Menu_Name,
    v.DocVersion_ID,
    v.DocVersion_UploadedBy,
    v.DocVersion_UploadedAt,
    v.DocVersion_Content, 
    v.DocVersion_Note
FROM dk_Doc d
JOIN dk_Menu m ON m.Menu_id = d.Doc_MenuId
JOIN dk_DocVersion v ON v.DocVersion_DocID = d.Doc_ID AND v.DocVersion_IsCurrent = 1
WHERE d.Doc_ID = @docId;";

        d1.Paramet_cm.Clear();
        d1.Paramet_cm.Add("@docId", docId);

        var dr = d1.DataReaderDB_parameters(d1.SQL_command, d1.Paramet_cm);
        if (!dr.Read())
        {
            d1.DataReader_Dispose();
            Response.Redirect("DocumentReview_list.aspx");
            return;
        }

        // --- Bind view ---

        lblMenuName.Text = (dr["Menu_Name"] ?? "").ToString();
        lblMenuName.Attributes.Add("data-i18n", "menu_" + dr["Doc_MenuId"].ToString());

        //litMenuName.Text = (dr["Menu_Name"] ?? "").ToString();
        litFileName.Text = (dr["Doc_FileName"] ?? "").ToString();
        litUploadedBy.Text = (dr["DocVersion_UploadedBy"] ?? "").ToString();
        //litSummary.Text = "";

        string ext = (dr["Doc_Ext"] ?? "").ToString().ToLowerInvariant();
        if (!ext.StartsWith(".")) ext = "." + ext;
        hidVid.Value = (dr["DocVersion_ID"] ?? "").ToString();
        hidExt.Value = ext;

        txtFileName.Text = (dr["Doc_FileName"] ?? "").ToString();

        // Gán giá trị cho txtRemark từ cột DocVersion_Note
        txtRemark.Text = (dr["DocVersion_Note"] ?? "").ToString();


        // 状態下拉 (nếu bạn có DropDownList cho trạng thái)
        if (ddlStatus.Items.FindByValue(MapStatusValue(dr["Doc_Status"])) != null)
            ddlStatus.SelectedValue = MapStatusValue(dr["Doc_Status"]);

        // ----- trích text đổ vào txtContent -----
        string text = "";
        //byte[] blob = dr["DocVersion_Content"] as byte[];
        //d1.DataReader_Dispose();

        // ✅ ĐỌC CONTENT TỪ NVARCHAR (Base64 string)
        // Convert Base64 → byte array

        string base64Content = dr["DocVersion_Content"] as string;
        d1.DataReader_Dispose();

        byte[] blob = null;
        if (!string.IsNullOrWhiteSpace(base64Content))
        {
            try
            {
                blob = Convert.FromBase64String(base64Content);
            }
            catch (FormatException)
            {
                blob = null; // dữ liệu hỏng
            }
        }


        if (blob != null && blob.Length > 0)
        {
            if (ext == ".pdf") text = ExtractTextFromPdf(blob);
            else if (ext == ".docx") text = ExtractTextFromDocx(blob);   // dùng Packaging
            else if (ext == ".xlsx") text = ExtractTextFromXlsx(blob);   // dùng Packaging
            else text = "(此格式暫不支援文字擷取)";
        }

        //txtContent.Text = text;

        // === BƯỚC 2: LẤY DANH SÁCH NGƯỜI XEM TỪ dk_UserRevFile ===

        var userNames = new List<string>();
        DB_Action d2 = new DB_Action(); // Tạo một đối tượng DB_Action mới cho truy vấn thứ hai

        // TODO: Sửa lại tên cột và bảng cho đúng
        d2.SQL_command = @"SELECT b.USR002 
                       FROM dk_UserRevFile  u
                       Join BASUSR b on b.USR001 = u.UserRevFile_UserID
                       WHERE UserRevFile_DocID = @UserRevFile_DocID 
                       ORDER BY b.USR002;";
        d2.Paramet_cm.Clear();
        d2.Paramet_cm.Add("@UserRevFile_DocID", docId);

        var drUsers = d2.DataReaderDB_parameters(d2.SQL_command, d2.Paramet_cm);
        while (drUsers.Read())
        {
            userNames.Add((drUsers["USR002"] ?? "").ToString());
        }
        d2.DataReader_Dispose(); // Đóng DataReader thứ hai

        // Nối các tên người dùng lại và gán vào textbox
        if (userNames.Any())
        {
            txtViewTargets.Text = string.Join(", ", userNames);
        }
        else
        {
            txtViewTargets.Text = ""; // Nếu không có ai thì để trống
        }

    }


    #endregion



    // viewer modal
    #region ViewerModal

    // Đặt các class này trong file .cs của bạn, bên ngoài class chính hoặc trong một namespace riêng
    public class UserViewModel
    {
        public string UserId { get; set; }
        public string UserName { get; set; }
    }

    public class DepartmentViewModel
    {
        public string DepartmentId { get; set; } // <--- THÊM DÒNG NÀY
        public string DepartmentName { get; set; }
        public List<UserViewModel> Users { get; set; }
    }

    // Đặt class này cùng chỗ với UserViewModel và DepartmentViewModel
    public class DepartmentInfo
    {
        public string DeptId { get; set; }
        public string DeptName { get; set; }
    }

    [WebMethod]
    public static List<DepartmentViewModel> GetDepartmentDataFromDB()
    {
        // Bây giờ Key của Dictionary sẽ là DeptId (chuỗi)
        var departmentMap = new Dictionary<string, DepartmentViewModel>();
        DB_Action d1 = new DB_Action();
        try
        {
            // Thêm d.PTY001 vào câu SELECT
            d1.SQL_command = @"
        SELECT 
            d.PTY001,  -- Dept ID
            d.PTY002,  -- Dept Name
            e.USR001,  -- User ID
            e.USR002,  -- User Name
            e.USR010   -- Account is F or T
        FROM 
            BASUSR e
        JOIN 
            BASPTY d ON e.USR005 = d.PTY001
        WHERE
            e.USR010 = 'F'  -- Just F -> Show
        ORDER BY 
            d.PTY002, e.USR002;
        ";

            d1.Paramet_cm.Clear();
            var dr = d1.DataReaderDB_parameters(d1.SQL_command, d1.Paramet_cm);

            while (dr.Read())
            {
                string deptId = (dr["PTY001"] ?? "").ToString();
                string deptName = (dr["PTY002"] ?? "Unknow").ToString();
                string userId = (dr["USR001"] ?? "").ToString();
                string userName = (dr["USR002"] ?? "").ToString();

                if (string.IsNullOrEmpty(deptId) || string.IsNullOrEmpty(userId))
                {
                    continue;
                }

                // Dùng DeptId làm key để kiểm tra
                if (!departmentMap.ContainsKey(deptId))
                {
                    var newDept = new DepartmentViewModel
                    {
                        DepartmentId = deptId, // Gán DeptId
                        DepartmentName = deptName,
                        Users = new List<UserViewModel>()
                    };
                    departmentMap.Add(deptId, newDept);
                }

                departmentMap[deptId].Users.Add(new UserViewModel
                {
                    UserId = userId,
                    UserName = userName
                });
            }
        }
        catch (System.Exception ex)
        {
            System.Diagnostics.Debug.WriteLine("Lỗi trong GetDepartmentDataFromDB: " + ex.Message);
            return new List<DepartmentViewModel>();
        }
        finally
        {
            if (d1 != null)
            {
                d1.DataReader_Dispose();
            }
        }

        return departmentMap.Values.ToList();
    }


    // load data ra dropdown department
    // Đặt hàm này bên trong class DocumentReview_detail

    [WebMethod]
    public static List<DepartmentInfo> GetDepartmentList() // Thay đổi kiểu trả về
    {
        var departments = new List<DepartmentInfo>(); // Danh sách mới
        DB_Action d1 = new DB_Action();
        try
        {
            // Lấy cả PTY001 (ID) và PTY002 (Tên)
            d1.SQL_command = @"
            SELECT PTY001, PTY002
            FROM BASPTY
            GROUP BY PTY001, PTY002 -- Dùng GROUP BY thay cho DISTINCT khi lấy nhiều cột
            ORDER BY PTY002;
        ";

            d1.Paramet_cm.Clear();
            var dr = d1.DataReaderDB_parameters(d1.SQL_command, d1.Paramet_cm);

            while (dr.Read())
            {
                // Đọc cả ID và Tên từ database
                string deptId = (dr["PTY001"] ?? "").ToString();
                string deptName = (dr["PTY002"] ?? "").ToString();

                // Chỉ thêm vào danh sách nếu có cả ID và Tên
                if (!string.IsNullOrEmpty(deptId) && !string.IsNullOrEmpty(deptName))
                {
                    departments.Add(new DepartmentInfo
                    {
                        DeptId = deptId,
                        DeptName = deptName
                    });
                }
            }
        }
        catch (System.Exception ex)
        {
            System.Diagnostics.Debug.WriteLine("Lỗi khi lấy danh sách phòng ban: " + ex.Message);
            return new List<DepartmentInfo>();
        }
        finally
        {
            if (d1 != null)
            {
                d1.DataReader_Dispose();
            }
        }

        return departments;
    }

    #endregion


    // Check status of file before handle
    private string NowStatus(string docid)
    {
        DB_Action db = new DB_Action();
        string sql = @"select Doc_Status from dk_Doc where Doc_ID=@docid";
        db.SQL_command = sql;
        db.Paramet_cm.Clear();
        db.Paramet_cm.Add("@docid", docid);
        string stt = "";
        db.DB_dr = db.DataReaderDB_parameters(sql, db.Paramet_cm);
        if (db.DB_dr.Read())
        {
            stt = db.DB_dr["Doc_Status"].ToString();
        }
        db.DataReader_Dispose();
        return stt;
    }



    // hàm này để kiểm tra có phải đây là file tải lên lần đầu tiên hay ko?
    /// <summary>
    /// Check in db this file is firsttime or reupload -> decide show check big version
    /// </summary>
    /// <param name="documentId">ID của tài liệu cần kiểm tra.</param>
    private void CheckVersionAndSetVisibility(string documentId)
    {
        bool shouldBeVisible = false; // Mặc định là ẩn
        string parentId = "";
        DB_Action db = new DB_Action();
        SqlDataReader dr = null;

        try
        {
            // BƯỚC 1: Lấy Parent_ID của tài liệu hiện tại
            string sqlGetParent = "SELECT Doc_ParentID FROM dk_Doc WHERE Doc_ID = @DocID;";
            db.Paramet_cm.Clear();
            db.Paramet_cm.Add("@DocID", documentId);
            dr = db.DataReaderDB_parameters(sqlGetParent, db.Paramet_cm);
            if (dr.Read() && dr["Doc_ParentID"] != DBNull.Value)
            {
                parentId = dr["Doc_ParentID"].ToString();
            }
            db.DataReader_Dispose(); // Đóng kết nối sau khi dùng xong

            //if (parentId == 0)
            //{
            //    // Nếu không tìm thấy ParentID, coi như có lỗi, giữ nguyên trạng thái ẩn
            //    pnlUpdateVersion.Visible = false;
            //    return;
            //}
            if(string.IsNullOrEmpty(parentId))
            {
                // Nếu ParentID là null hoặc rỗng, cũng coi như có lỗi, giữ nguyên trạng thái ẩn
                pnlUpdateVersion.Visible = false;
                return;
            }

            // BƯỚC 2: Kiểm tra xem trong nhóm đã có phiên bản nào được duyệt chưa (khác '0')
            string sqlCheckGroupHistory = @"
            SELECT TOP 1 1 -- Chỉ cần biết là có tồn tại hay không
            FROM dk_DocVersion V
            JOIN dk_Doc D ON V.DocVersion_DocID = D.Doc_ID
            WHERE D.Doc_ParentID = @ParentID AND V.DocVersion_VersionNo != '0';";

            db.Paramet_cm.Clear();
            db.Paramet_cm.Add("@ParentID", parentId.ToString());
            dr = db.DataReaderDB_parameters(sqlCheckGroupHistory, db.Paramet_cm);

            // Nếu tìm thấy ít nhất một bản ghi đã được duyệt trong nhóm
            if (dr.Read())
            {
                shouldBeVisible = true; // Thì hiển thị checkbox
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine("Error in CheckVersionAndSetVisibility: " + ex.Message);
            shouldBeVisible = false; // An toàn là ẩn đi nếu có lỗi
        }
        finally
        {
            if (db.DB_Conn != null && db.DB_Conn.State == System.Data.ConnectionState.Open)
            {
                db.DataReader_Dispose();
            }
        }

        pnlUpdateVersion.Visible = shouldBeVisible;
    }



    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        // === ĐỌC DỮ LIỆU TỪ FORM (Giữ nguyên) ===
        string currentDocId         = this.docId;
        string newStatus            = ddlStatus.SelectedValue; // 1: pending .. 2:approve .. 3:reject
        string newFileName          = txtFileName.Text.Trim();
        string selectedUserNames    = txtViewTargets.Text.Trim(); // read value from textbox
        string selectedIds          = hfViewTargetIds.Value; // read value from hidden field
        string remark               = txtRemark.Text.Trim();
        string reviewerAccount      = this.af_Account;
        string userview             = txtViewTargets.Text.Trim();
        bool isCheckboxTicked       = chkVersion.Checked; // Chỉ đọc giá trị người dùng tick

        string lang = Request.Cookies["lang"]?.Value ?? "en";

        // === VALIDATE DỮ LIỆU (Giữ nguyên) ===
        if (string.IsNullOrEmpty(newFileName))
        {
            string txtalert;
            switch (lang)
            {
                case "zh":
                    txtalert = "檔案名稱不可為空。";
                    break;
                case "vi":
                    txtalert = "Tên tập tin không được để trống";
                    break;
                default:
                    txtalert = "File name cannot null.";
                    break;
            }
            tools.HtmEnd(txtalert, 1, "");
            return;
        }
        if (newStatus == "3" && string.IsNullOrEmpty(remark))
        {
            string txtalert;
            switch (lang)
            {
                case "zh":
                    txtalert = "退回狀態請填寫備註。";
                    break;
                case "vi":
                    txtalert = "Vui lòng điền lý do từ chối tập tin";
                    break;
                default:
                    txtalert = "Please write a note when return file.";
                    break;
            }
            tools.HtmEnd(txtalert, 1, "");
            return;
        }
        if (newStatus == "2" && string.IsNullOrEmpty(userview))
        {
            string txtalert;
            switch (lang)
            {
                case "zh":
                    txtalert = "請選擇瀏覽對象。";
                    break;
                case "vi":
                    txtalert = "Vui lòng chọn ai có thể xem tập tin này.";
                    break;
                default:
                    txtalert = "Please choose who can see this file.";
                    break;
            }
            tools.HtmEnd(txtalert, 1, "");
            return;
        }

        // Get present status of document -> avoid realtime update when user was withdraw
        string presentstatus = "";

        try
        {
            DB_Action dbstt = new DB_Action();

            string sqlstt = @"select Doc_Status from dk_Doc where Doc_ID=@docid";

            dbstt.SQL_command = sqlstt;
            dbstt.Paramet_cm.Clear();
            dbstt.Paramet_cm.Add("@docid", currentDocId);

            SqlDataReader rstt = dbstt.DataReaderDB_parameters(sqlstt, dbstt.Paramet_cm);
            if (rstt != null && rstt.Read())
            {
                presentstatus = rstt["Doc_Status"].ToString();
            }
            else
            {
                throw new Exception("Doc not found or no Doc_Status.");
            }
            dbstt.DataReader_Dispose();

            if (presentstatus == "4")
            {
                //string lang = Request.Cookies["lang"]?.Value ?? "en";

                // change status text depend lang
                string txtalert;
                switch (lang)
                {
                    case "zh":
                        txtalert = "此檔案已撤回。";
                        break;
                    case "vi":
                        txtalert = "Tập tin này đã được rút lại";
                        break;
                    default:
                        txtalert = "This file has been withdrawn.";
                        break;
                }
                tools.HtmEnd(txtalert, 2, "DocumentReview_list.aspx");
                return;
            }

        }
        catch (Exception ex)
        {
            if (WriteLog == "1")
            {
                Logger.Write(ex.Message, "DocumentReview_detail.aspx");
            }
            throw new Exception(ex.Message);
        }

        // handle review
        DB_Action db = new DB_Action();

        try
        {
            // BƯỚC 1: Lấy Parent_ID của tài liệu hiện tại
            string parentId = "";
            string sqlGetParent = "SELECT Doc_ParentID FROM dk_Doc WHERE Doc_ID = @DocID;";
            db.Paramet_cm.Clear();
            db.Paramet_cm.Add("@DocID", currentDocId);
            try
            {
                using (SqlDataReader dr = db.DataReaderDB_parameters(sqlGetParent, db.Paramet_cm))
                {
                    if (dr.Read() && dr["Doc_ParentID"] != DBNull.Value) parentId = dr["Doc_ParentID"].ToString();
                }
            }
            finally { if (db.DB_Conn.State == System.Data.ConnectionState.Open) db.DataReader_Dispose(); }
            //if (parentId == 0) throw new Exception("Not found ParentID.");
            if (string.IsNullOrEmpty(parentId)) throw new Exception("ParentID is null or empty.");

            // BƯỚC 2: Kiểm tra xem trong nhóm đã có phiên bản nào được duyệt chưa (khác '0')
            int approvedVersionCount = 0;
            // Chú ý: Cần loại trừ tài liệu hiện tại ra khỏi việc đếm, phòng trường hợp nó đã được duyệt rồi sửa lại
            string sqlCheckGroupHistory = @"SELECT COUNT(*) FROM dk_DocVersion V JOIN dk_Doc D ON V.DocVersion_DocID = D.Doc_ID WHERE D.Doc_ParentID = @ParentID AND V.DocVersion_VersionNo <> '0' AND D.Doc_ID <> @CurrentDocID;";
            db.Paramet_cm.Clear();
            db.Paramet_cm.Add("@ParentID", parentId.ToString());
            db.Paramet_cm.Add("@CurrentDocID", currentDocId); // Loại trừ chính nó
            try
            {
                using (SqlDataReader dr = db.DataReaderDB_parameters(sqlCheckGroupHistory, db.Paramet_cm))
                {
                    if (dr.Read()) approvedVersionCount = Convert.ToInt32(dr[0]);
                }
            }
            finally { if (db.DB_Conn.State == System.Data.ConnectionState.Open) db.DataReader_Dispose(); }

            // BƯỚC 3: Tìm phiên bản cao nhất trong nhóm (nếu có) -- AND V.DocVersion_VersionNo <> '0' 
            string highestPrevVersion = "";
            if (approvedVersionCount > 0)
            {
                string sqlGetHighestVersion = @"SELECT TOP 1 V.DocVersion_VersionNo 
                        FROM dk_DocVersion AS V JOIN dk_Doc AS D ON V.DocVersion_DocID = D.Doc_ID 
                        WHERE D.Doc_ParentID = @ParentID 
                            AND V.DocVersion_VersionNo <> '0' 
                            AND V.DocVersion_IsCurrent = 1
                            ORDER BY 
                                TRY_CAST(PARSENAME(V.DocVersion_VersionNo, 3) AS INT) DESC, 
                                TRY_CAST(PARSENAME(V.DocVersion_VersionNo, 2) AS INT) DESC, 
                                TRY_CAST(PARSENAME(V.DocVersion_VersionNo, 1) AS INT) DESC;";
                db.Paramet_cm.Clear();
                db.Paramet_cm.Add("@ParentID", parentId.ToString());
                try
                {
                    using (SqlDataReader dr = db.DataReaderDB_parameters(sqlGetHighestVersion, db.Paramet_cm))
                    {
                        if (dr.Read() && dr["DocVersion_VersionNo"] != DBNull.Value) highestPrevVersion = dr["DocVersion_VersionNo"].ToString();
                    }
                }
                finally { if (db.DB_Conn.State == System.Data.ConnectionState.Open) db.DataReader_Dispose(); }
            }
            else
            {
                highestPrevVersion = "0";
            }

            // BƯỚC 4: Tính toán số phiên bản tiếp theo

            // cách tính version cũ:
            //string newVersionString;
            //if (highestPrevVersion == "0")
            //{
            //    newVersionString = "1.0.0";
            //}
            //else
            //{
            //    var parts = highestPrevVersion.Split('.');
            //    int major = 0, minor = 0, patch = 0;
            //    if (parts.Length == 3)
            //    {
            //        int.TryParse(parts[0], out major);
            //        int.TryParse(parts[1], out minor);
            //        int.TryParse(parts[2], out patch);
            //    }
            //    newVersionString = isCheckboxTicked
            //        ? $"{major + 1}.0.0"           // Major
            //        : $"{major}.{minor}.{patch + 1}"; // Patch
            //}

            // cách tính version mới:
            string newVersionString;

            if (highestPrevVersion == "0")
            {
                // Lần đầu tiên có version
                newVersionString = "1.0.0";
            }
            else
            {
                var parts = highestPrevVersion.Split('.');

                // Validate format: chỉ cho phép x.x.x, mỗi x là 1 số từ 0 đến 9
                if (parts.Length != 3 ||
                    parts[0].Length != 1 ||
                    parts[1].Length != 1 ||
                    parts[2].Length != 1 ||
                    !char.IsDigit(parts[0][0]) ||
                    !char.IsDigit(parts[1][0]) ||
                    !char.IsDigit(parts[2][0]))
                {
                    //throw new Exception("Version hiện tại không hợp lệ. Version chỉ được phép có định dạng x.x.x, mỗi x từ 0 đến 9.");
                    tools.HtmEnd("Version hiện tại không hợp lệ. Version chỉ được phép có định dạng x.x.x, mỗi x từ 0 đến 9.", 1, "");
                    return;
                }

                int major = parts[0][0] - '0';
                int minor = parts[1][0] - '0';
                int patch = parts[2][0] - '0';

                if (isCheckboxTicked)
                {
                    // Có check: tăng major, giữ nguyên minor và patch
                    // Ví dụ: 1.1.9 -> 2.1.9
                    // Max major là 9, không cho 10.x.x
                    if (major >= 9)
                    {
                        //throw new Exception("Version hiện tại đã đạt giới hạn major 9.x.x, không thể tăng tiếp.");
                        tools.HtmEnd("Version hiện tại đã đạt giới hạn 9.x.x, không thể tăng tiếp.", 1, "");
                        return;
                    }

                    major++;

                    //newVersionString = $"{major}.{minor}.{patch}";
                    newVersionString = $"{major}.0.0";

                }
                else
                {
                    // Không check: tăng patch, nếu patch = 9 thì tăng minor và patch về 0
                    // Ví dụ: 1.1.9 -> 1.2.0
                    // Nhưng nếu đã là x.9.9 thì báo lỗi, không tự tăng major
                    if (minor == 9 && patch == 9)
                    {
                        //throw new Exception($"Version hiện tại đã đạt giới hạn {major}.9.9, không thể tăng tiếp nếu không tick checkbox.");
                        tools.HtmEnd($"Version hiện tại đã đạt giới hạn {major}.9.9, không thể tăng tiếp nếu không tick checkbox.", 1, "");
                        return;
                    }

                    if (patch < 9)
                    {
                        patch++;
                    }
                    else
                    {
                        patch = 0;
                        minor++;
                    }

                    newVersionString = $"{major}.{minor}.{patch}";
                }
            }


            // ---  CẬP NHẬT THÔNG TIN CHUNG (giữ nguyên) ---
            string sqlUpdateDoc = @"UPDATE dk_Doc SET Doc_Title = @Doc_Title, Doc_FileName = @Doc_FileName, Doc_Status = @Status, Doc_ModifiedBy = @Doc_ModifiedBy, Doc_ModifiedAt = GETDATE() WHERE Doc_ID = @DocID;";
            db.Paramet_cm.Clear();
            string title = Path.GetFileNameWithoutExtension(newFileName);
            db.Paramet_cm.Add("@Doc_Title", title);
            db.Paramet_cm.Add("@Doc_FileName", newFileName);
            db.Paramet_cm.Add("@Status", newStatus);
            db.Paramet_cm.Add("@DocID", currentDocId);
            db.Paramet_cm.Add("@Doc_ModifiedBy", af_Account);
            db.DataReaderUpdateAction_Parameter(sqlUpdateDoc, db.Paramet_cm, 3);

            string sqlUpdateDocVer = @"UPDATE dk_DocVersion SET DocVersion_Note = @DocVersion_Note WHERE DocVersion_DocID = @DocVersion_DocID AND DocVersion_IsCurrent = 1;";
            db.Paramet_cm.Clear();
            db.Paramet_cm.Add("@DocVersion_Note", remark);
            db.Paramet_cm.Add("@DocVersion_DocID", currentDocId);
            db.DataReaderUpdateAction_Parameter(sqlUpdateDocVer, db.Paramet_cm, 3);

            



            // BƯỚC 5: Cập nhật số phiên bản mới cho tài liệu HIỆN TẠI
            string sqlBumpVersion = "UPDATE dk_DocVersion SET DocVersion_VersionNo = @NewVersionNo WHERE DocVersion_DocID = @DocID AND DocVersion_IsCurrent = 1;";
            db.Paramet_cm.Clear();
            db.Paramet_cm.Add("@NewVersionNo", newVersionString);
            db.Paramet_cm.Add("@DocID", currentDocId);
            int updatedRows = Convert.ToInt32(db.DataReaderUpdateAction_Parameter(sqlBumpVersion, db.Paramet_cm, 3));
            if (updatedRows == 0) throw new Exception("Fail to update versionNo.");

            // BƯỚC 6: Ghi log
            string sqlInsertRecord = @"WITH LastRecord AS (SELECT r.DocRecord_MenuId, r.DocRecord_Sort, ROW_NUMBER() OVER(PARTITION BY r.DocRecord_DocID 
            ORDER BY r.DocRecord_CreatedAt DESC) as rn FROM dk_DocRecord r WHERE r.DocRecord_DocID = @DocID) 
            INSERT INTO dk_DocRecord (DocRecord_DocID, DocRecord_MenuId, DocRecord_FileName, DocRecord_Sort, DocRecord_CreatedAt, DocRecord_CreatedBy, 
                        DocRecord_Status, DocRecord_VersionNo, DocRecord_Action, DocRecord_GroupID) 
            SELECT d.Doc_ID, ISNULL(lr.DocRecord_MenuId, d.Doc_MenuId), @DocRecord_FileName, ISNULL(lr.DocRecord_Sort, 1), GETDATE(), @CreatedBy, @Status, 
                    @VersionNo, @DocRecord_Action, d.Doc_ParentID
            FROM dk_Doc d LEFT JOIN LastRecord lr ON d.Doc_ID = @DocID AND lr.rn = 1 WHERE d.Doc_ID = @DocID;";
            db.Paramet_cm.Clear();
            db.Paramet_cm.Add("@DocID", currentDocId);
            db.Paramet_cm.Add("@DocRecord_FileName", newFileName);
            db.Paramet_cm.Add("@CreatedBy", reviewerAccount);
            db.Paramet_cm.Add("@Status", newStatus);
            db.Paramet_cm.Add("@VersionNo", newVersionString); // Dùng phiên bản mới tính được
            //db.Paramet_cm.Add("@DocRecord_Action", "review"); // Dùng phiên bản mới tính được

            if (ddlStatus.SelectedValue == "1")
            {
                db.Paramet_cm.Add("@DocRecord_Action", "1"); // Review chưa hủy hay duyệt
            }
            else if (ddlStatus.SelectedValue == "2")
            {
                db.Paramet_cm.Add("@DocRecord_Action", "2"); // approve
            }
            else if (ddlStatus.SelectedValue == "3")
            {
                db.Paramet_cm.Add("@DocRecord_Action", "3"); // reject
            }

            string insertResult = db.DataReaderUpdateAction_Parameter(sqlInsertRecord, db.Paramet_cm, 2);
            if (Convert.ToInt32(insertResult) == 0) throw new Exception("Fail to write record.");


            

            // --- 2. CẬP NHẬT BẢNG dk_UserRevFile (giữ nguyên) ---
            List<string> userNames = new List<string>();
            if (!string.IsNullOrEmpty(selectedUserNames)) // if textbox account is !null
            {
                //userNames = selectedUserNames.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                //                             .Select(name => name.Trim())
                //                             .ToList();
                userNames = selectedIds.Split(',').ToList(); // read usr001 in hidden field

            }
            string sqlDeleteViewers = "DELETE FROM dk_UserRevFile WHERE UserRevFile_DocID = @UserRevFile_DocID;";
            db.Paramet_cm.Clear();
            db.Paramet_cm.Add("@UserRevFile_DocID", currentDocId);
            db.DataReaderUpdateAction_Parameter(sqlDeleteViewers, db.Paramet_cm, 4);
            if (userNames.Any())
            {
                string sqlInsertViewer = @"INSERT INTO dk_UserRevFile (UserRevFile_DocID, UserRevFile_UserID) VALUES (@UserRevFile_DocID, @UserRevFile_UserID);";
                foreach (string userName in userNames)
                {
                    db.Paramet_cm.Clear();
                    db.Paramet_cm.Add("@UserRevFile_DocID", currentDocId);
                    db.Paramet_cm.Add("@UserRevFile_UserID", userName);
                    db.DataReaderUpdateAction_Parameter(sqlInsertViewer, db.Paramet_cm, 2);
                }
            }
            string txtalert;
            switch (lang)
            {
                case "zh":
                    txtalert = "審核成功。";
                    break;
                case "vi":
                    txtalert = "Cập nhật thành công!";
                    break;
                default:
                    txtalert = "Update Success!";
                    break;
            }
            tools.HtmEnd(txtalert, 2, "DocumentReview_list.aspx");
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine("Error: " + ex.ToString());
            string err = "審核失敗: " + ex.Message;
            tools.HtmEnd(err, 2, "");
        }
    }


}
