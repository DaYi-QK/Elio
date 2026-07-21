using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.Common.CommandTrees;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Net.Mail;
using System.ServiceModel.Activities;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Web;
using System.Web.Configuration;
using System.Web.Script.Serialization;
using System.Web.UI;
using System.Web.UI.WebControls;


public partial class NotifyPreview_review : System.Web.UI.Page
{
    tool tools = new tool();
    string af_Account = "";

    string notifyIdStr = "";
    int review;

    // 2 key control sending options
    string webpush = ConfigurationManager.AppSettings["Notify.SendWebPush"];
    string zalo = ConfigurationManager.AppSettings["Notify.SendZalo"];

    protected void Page_Load(object sender, EventArgs e)
    {
        //if (webpush != "1") sendwebpush.Visible = false;
        //if (zalo != "1") sendzalo.Visible = false;

        // Temporarily hide both options to use zalo only
        if (zalo == "1")
        {
            sendwebpush.Visible = false;
            sendzalo.Visible = false;
        }

        notifyIdStr = Request.QueryString["id"];

        if (notifyIdStr != null && notifyIdStr != "")
        {
            review = checkIsPublish(notifyIdStr);
        }
        else
        {

        }

        // Lấy tài khoản người dùng từ cookie ngay khi tải trang
        GetAccountFromCookie();

        if (!IsPostBack)
        {

            // Was reviewed
            if (review == 1)
            {
                LoadNotificationDetails2(int.Parse(notifyIdStr));
                LoadNotificationDetails_Published2(int.Parse(notifyIdStr));

                notpublish.Visible = false;         // hide ui of first review
                publish.Visible = true;             // show ui of published
                divReviewControls.Visible = false;  // 2 checkbox aprrove and cancel

            }
            // Fisrt review
            else
            {
                LoadNotificationDetails(int.Parse(notifyIdStr));
                notpublish.Visible = true;  // show ui of first review
                publish.Visible = false;    // hide ui of published
                divReviewControls.Visible = true;
            }

            //LoadNotificationDetails(notifyId);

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


    // Check quyền của account trước khi phê duyệt thông báo
    private bool CheckUserPermission(string account)
    {
        // QUAN TRỌNG: Nơi định nghĩa quyền.
        // Dù chúng ta đang ở trang review, nhưng quyền được set trên trang danh sách (Menu_id = 95).
        string permissionPage = "NotifyPreview.aspx";

        DB_Action db = new DB_Action();

        // Câu lệnh SQL kết hợp 2 bảng để lấy thẳng giá trị quyền
        // Bạn hãy thay tên bảng và cột cho đúng
        db.SQL_command = @"
            SELECT 
                P.Permissions_Review
            FROM 
                dk_Permissions AS P
            INNER JOIN 
                dk_Menu AS M ON P.Permissions_MenuId = M.Menu_id
            WHERE 
                P.Permissions_Title = @Account 
                AND M.Menu_Path = @PageName";

        db.Paramet_cm.Clear();
        db.Paramet_cm.Add("@Account", account);
        db.Paramet_cm.Add("@PageName", permissionPage);

        SqlDataReader reader = null;
        try
        {
            reader = db.DataReaderDB_parameters(db.SQL_command, db.Paramet_cm);

            // Nếu tìm thấy một dòng kết quả
            if (reader.Read())
            {
                // Lấy giá trị từ cột Permissions_Review và chuyển sang kiểu boolean
                // Convert.ToBoolean sẽ coi 1 là true, 0 là false.
                bool hasPermission = Convert.ToBoolean(reader["Permissions_Review"]);
                return hasPermission;
            }
        }
        catch (Exception ex)
        {
            // Nếu có lỗi CSDL, an toàn nhất là không cho phép
            // Bạn có thể ghi log lỗi ở đây
            return false;
        }
        finally
        {
            if (reader != null && !reader.IsClosed)
            {
                reader.Close();
            }
        }

        // Nếu không tìm thấy dòng nào (người dùng này chưa được phân quyền cho trang này)
        // -> Mặc định là không có quyền
        return false;
    }

    private void DebugLog(string message)
    {
        Debug.WriteLine($"[{DateTime.Now:HH:mm:ss.fff}] {message}");
        //Console.WriteLine(message);
    }


    // Check notify id exists in table publish or not
    private int checkIsPublish(string notifyid)
    {
        DB_Action d1 = new DB_Action();
        d1.SQL_command = @"select COUNT(*) FROM dk_NotifyPublished WHERE NotifyPublished_ID = @Value";
        d1.Paramet_cm.Clear();
        d1.Paramet_cm.Add("@Value",notifyid);
        SqlDataReader r = d1.DataReaderDB_parameters(d1.SQL_command, d1.Paramet_cm);
        if (r.Read())
        {
            int count = Convert.ToInt32(r[0]);
            r.Close();
            return count > 0 ? 1 : 0;
        }
        r.Close();

        return 0;
    }



    #endregion


    #region Load notify

    // Notify not publish yet -> first time review
    private void LoadNotificationDetails(int notifyId)
    {
        DB_Action d1 = new DB_Action();

        // === CẬP NHẬT CÂU LỆNH SQL: Thêm LEFT JOIN để lấy thông tin category ===
        d1.SQL_command = @"
        SELECT 
            N.Notify_Title, 
            N.Notify_Content, 
            N.Notify_PublishDate, 
            N.Notify_CreatedBy,
            N.Notify_ViewCount,
            C.NotifyCategory_Name,
            N.Notify_CategoryCode AS CategoryCode
        FROM dk_Notify N
        LEFT JOIN dk_NotifyCategory C ON N.Notify_CategoryCode = C.NotifyCategory_Code
        WHERE N.Notify_ID = @Notify_ID 
          AND N.Notify_IsPublished = 1"; // AND N.Notify_PublishDate <= GETDATE() -- (Bạn đã bỏ điều kiện này, tôi giữ nguyên)

        d1.Paramet_cm.Add("@Notify_ID", notifyId.ToString());

        SqlDataReader reader = d1.DataReaderDB_parameters(d1.SQL_command, d1.Paramet_cm);

        if (reader.Read())
        {
            // Lấy dữ liệu cơ bản
            string title = reader["Notify_Title"].ToString();
            string content = reader["Notify_Content"].ToString();
            DateTime publishDate = Convert.ToDateTime(reader["Notify_PublishDate"]);
            int viewCount = Convert.ToInt32(reader["Notify_ViewCount"]);

            // Lấy dữ liệu category
            string categoryName = reader["NotifyCategory_Name"]?.ToString() ?? "最新公告"; // Mặc định là "Thông báo mới nhất"
            string categoryCode = reader["CategoryCode"]?.ToString() ?? "all";

            // === GÁN DỮ LIỆU VÀO GIAO DIỆN ===
            // 1. Điền thông tin bài viết
            ltrBreadcrumbTitle.Text = HttpUtility.HtmlEncode(title);
            //txtUserCreate.Text = af_Account;
            txtUserCreate.Text = reader["Notify_CreatedBy"].ToString();

            ltrArticleContent.Text = content;
        }
        else
        {
            //ShowError("Thông báo bạn tìm kiếm không tồn tại hoặc chưa được phát hành.");
        }
        reader.Close();
    }



    // notify was modify
    private void LoadNotificationDetails2(int notifyId)
    {
        DB_Action d1 = new DB_Action();

        // === CẬP NHẬT CÂU LỆNH SQL: Thêm LEFT JOIN để lấy thông tin category ===
        d1.SQL_command = @"
        SELECT 
            N.Notify_Title, 
            N.Notify_Content,
            N.Notify_CreatedBy
        FROM dk_Notify N
        WHERE N.Notify_ID = @Notify_ID 
          AND N.Notify_IsPublished = 1"; // AND N.Notify_PublishDate <= GETDATE() -- (Bạn đã bỏ điều kiện này, tôi giữ nguyên)

        d1.Paramet_cm.Add("@Notify_ID", notifyId.ToString());

        SqlDataReader reader = d1.DataReaderDB_parameters(d1.SQL_command, d1.Paramet_cm);

        if (reader.Read())
        {
            string title = reader["Notify_Title"].ToString();
            string content = reader["Notify_Content"].ToString();

            ltrBreadcrumbTitle.Text = HttpUtility.HtmlEncode(title);
            ltrModifiedContent.Text = content;
            //txtUserCreate.Text = af_Account;
            txtUserCreate.Text = reader["Notify_CreatedBy"].ToString();
            //ltrOriginalContent.Text = content; // Bạn sẽ thay đổi nguồn dữ liệu cho cột này sau
        }
        else
        {
            //ShowError("Thông báo bạn tìm kiếm không tồn tại hoặc chưa được phát hành.");
            ltrBreadcrumbTitle.Text = "Notify not valid.";
            //txtUserCreate.Text = "<p>Notify not valid.</p>";
            ltrModifiedContent.Text = "<p>Notify not valid.</p>";
            ltrOriginalContent.Text = "<p>Notify not valid.</p>";
        }
        reader.Close();
    }

    // notify was publish before
    private void LoadNotificationDetails_Published2(int notifyId)
    {
        DB_Action d1 = new DB_Action();

        // === CẬP NHẬT CÂU LỆNH SQL: Thêm LEFT JOIN để lấy thông tin category ===
        d1.SQL_command = @"
        SELECT 
            N.NotifyPublished_Content
        FROM dk_NotifyPublished N
        WHERE N.NotifyPublished_ID = @Notify_ID 
          AND N.NotifyPublished_IsPublished = 1"; // AND N.Notify_PublishDate <= GETDATE() -- (Bạn đã bỏ điều kiện này, tôi giữ nguyên)

        d1.Paramet_cm.Add("@Notify_ID", notifyId.ToString());

        SqlDataReader reader = d1.DataReaderDB_parameters(d1.SQL_command, d1.Paramet_cm);

        if (reader.Read())
        {
            // Lấy dữ liệu cơ bản
            string content = reader["NotifyPublished_Content"].ToString();

            //ltrModifiedContent.Text = content;
            ltrOriginalContent.Text = content; // Bạn sẽ thay đổi nguồn dữ liệu cho cột này sau
        }
        else
        {
            //ShowError("Thông báo bạn tìm kiếm không tồn tại hoặc chưa được phát hành.");
            ltrBreadcrumbTitle.Text = "Notify not valid.";
            txtUserCreate.Text = "Notify not valid.";
            ltrModifiedContent.Text = "<p>Notify not valid.</p>";
            ltrOriginalContent.Text = "<p>Notify not valid.</p>";
        }
        reader.Close();
    }





    #endregion


    #region Sendmail - Get zalo id from db

    private List<string> GetZaloIdsByDepartment(int notifyID)
    {
        List<string> list = new List<string>();
        DB_Action d1 = new DB_Action();

        // Get zalo IDs of users whose department matches the notification's category department
        // Also include users if the category department is '0' (all departments)
        d1.SQL_command = @"SELECT A.USR303 FROM BASUSR A
                           WHERE 
                                 A.USR303 IS NOT NULL   
                                AND LTRIM(RTRIM(A.USR303)) <> ''
                                AND (
                                        EXISTS (
                                            SELECT 1 FROM dk_Notify B
                                            INNER JOIN dk_NotifyCategory C ON B.Notify_CategoryCode = C.NotifyCategory_Code
                                            WHERE B.Notify_ID = @id
                                            AND C.NotifyCategory_DepartmentID ='0'
                                        ) 
                                        OR A.USR005 IN (
                                            SELECT C.NotifyCategory_DepartmentID FROM dk_Notify B
                                            INNER JOIN dk_NotifyCategory C ON B.Notify_CategoryCode = C.NotifyCategory_Code
                                            WHERE B.Notify_ID = @id AND C.NotifyCategory_DepartmentID <>'0'
                                        )
                                )"; // Chỉ lấy người đã có Zalo ID

        d1.Paramet_cm.Clear();
        d1.Paramet_cm.Add("@id", notifyID.ToString());

        d1.DB_dr = d1.DataReaderDB_parameters(d1.SQL_command, d1.Paramet_cm);
        if (d1.DB_dr.HasRows)
        {
            while (d1.DB_dr.Read())
            {
                list.Add(d1.DB_dr["USR303"].ToString());
            }
        }
        d1.DataReader_Dispose();

        return list;
    }


    private List<string> GetEmailByDepartment(int notifyID)
    {
        List<string> list = new List<string>();
        DB_Action d1 = new DB_Action();

        // Get zalo IDs of users whose department matches the notification's category department
        // Also include users if the category department is '0' (all departments)
        d1.SQL_command = @"SELECT A.USD020 FROM BASUSD A
                           JOIN BASUSR D on D.USR001 = A.USD001
                           WHERE 
                                 A.USD020 IS NOT NULL   
                                AND LTRIM(RTRIM(A.USD020)) <> ''
                                AND (
                                        EXISTS (
                                            SELECT 1 FROM dk_Notify B
                                            INNER JOIN dk_NotifyCategory C ON B.Notify_CategoryCode = C.NotifyCategory_Code
                                            WHERE B.Notify_ID = @id
                                            AND C.NotifyCategory_DepartmentID ='0'
                                        ) 
                                        OR D.USR005 IN (
                                            SELECT C.NotifyCategory_DepartmentID FROM dk_Notify B
                                            INNER JOIN dk_NotifyCategory C ON B.Notify_CategoryCode = C.NotifyCategory_Code
                                            WHERE B.Notify_ID = @id AND C.NotifyCategory_DepartmentID <>'0'
                                        )
                                )"; // Chỉ lấy người đã có Zalo ID

        d1.Paramet_cm.Clear();
        d1.Paramet_cm.Add("@id", notifyID.ToString());

        d1.DB_dr = d1.DataReaderDB_parameters(d1.SQL_command, d1.Paramet_cm);
        if (d1.DB_dr.HasRows)
        {
            while (d1.DB_dr.Read())
            {
                list.Add(d1.DB_dr["USD020"].ToString());
            }
        }
        d1.DataReader_Dispose();

        return list;
    }



    /// <summary>
    /// Lấy danh sách các WebPush_UserId cần nhận thông báo,
    /// dựa trên phòng ban được cấu hình trong category của thông báo đó.
    /// </summary>
    /// <param name="notifyID">ID của thông báo (từ bảng dk_Notify).</param>
    /// <returns>Một danh sách các Account/UserId để gửi push.</returns>
    private List<string> GetPushUserIdsByNotifyDepartment(int notifyID)
    {
        var userIds = new List<string>();
        DB_Action db = new DB_Action();

        // Câu lệnh SQL này thực hiện toàn bộ logic bạn đã mô tả.
        // Nó bao gồm cả trường hợp đặc biệt khi DepartmentID là '0' (gửi cho tất cả).
        db.SQL_command = @"
        -- Lấy ra DepartmentID của thông báo trước
        DECLARE @TargetDepartmentID NVARCHAR(50);
        SELECT @TargetDepartmentID = C.NotifyCategory_DepartmentID
        FROM dk_Notify B
        JOIN dk_NotifyCategory C ON B.Notify_CategoryCode = C.NotifyCategory_Code
        WHERE B.Notify_ID = @NotifyID;

        -- Dựa vào DepartmentID, tìm tất cả các USR001 (Account) tương ứng
        -- Sau đó JOIN với bảng dk_WebPush để chỉ lấy những user đã đăng ký nhận WebPush
        SELECT DISTINCT
            WP.WebPush_UserId
        FROM 
            BASUSR D
        JOIN
            dk_WebPush WP ON D.USR001 = WP.WebPush_UserId
        WHERE
            WP.WebPush_IsActive = 1
            AND (
                -- Trường hợp 1: Gửi cho tất cả phòng ban
                @TargetDepartmentID = '0'
                OR
                -- Trường hợp 2: Gửi cho phòng ban cụ thể
                D.USR005 = @TargetDepartmentID
            );
    ";

        db.Paramet_cm.Clear();
        db.Paramet_cm.Add("@NotifyID", notifyID.ToString());

        SqlDataReader reader = null;
        try
        {
            reader = db.DataReaderDB_parameters(db.SQL_command, db.Paramet_cm);
            if (reader != null && reader.HasRows)
            {
                while (reader.Read())
                {
                    userIds.Add(reader["WebPush_UserId"].ToString());
                }
            }
        }
        catch (Exception ex)
        {
            // Ghi log lỗi ở đây nếu cần
            // Ví dụ: DebugLog("Error in GetPushUserIdsByNotifyDepartment: " + ex.Message);
        }
        finally
        {
            db.DataReader_Dispose(); // Đảm bảo reader và connection được đóng
        }

        return userIds;
    }






    private static string BuildEmailHtml(
string noidung, string notifyurl)
    {
        string viewdetail = Resources.Mail.ViewDetail;

        string baseUrl = "";
        // ====================================================================
        // BẮT ĐẦU XỬ LÝ: CHUYỂN ĐƯỜNG DẪN TƯƠNG ĐỐI THÀNH TUYỆT ĐỐI
        // ====================================================================
        if (!string.IsNullOrEmpty(noidung) && HttpContext.Current != null)
        {
            // 1. Get Domain
            string originalurl = ConfigurationManager.AppSettings["BasePublicUrl"].TrimEnd('/');
            string path = ConfigurationManager.AppSettings["appendStr"].TrimEnd('/');
            
            baseUrl = originalurl + path;

            // 2. REGEX "MÁY CHÉM": Tìm chữ Uploads/ và CẮT BỎ MỌI THỨ phía trước nó
            // cut prefix
            string pattern = @"(href|src)\s*=\s*([""']).*?Uploads/([^""']+)";

            // 3. ĐẮP LẠI THÀNH HÌNH HÀI MỚI HOÀN HẢO
            // Kết quả sẽ luôn luôn là: src="https://casear.58017888.com/bpm/Uploads/2026/03/abc.png"
            string replacement = "$1=$2" + originalurl + "/Uploads/$3";

            // 4. Thực thi
            noidung = Regex.Replace(noidung, pattern, replacement, RegexOptions.IgnoreCase);

        }
        // ====================================================================

        return $@"
<!DOCTYPE html>
<html>
<head>
  <meta charset=""utf-8"">
</head>
<body style=""
  margin:0;
  padding:0;
  background:#f3f3f3;
  font-family:-apple-system,BlinkMacSystemFont,'Segoe UI',
               'Microsoft JhengHei','PingFang TC','Noto Sans TC',
               Arial,sans-serif;
  color:#333;
"">
    <div>
        <a href=""{notifyurl}"" > {viewdetail} </a>
        {noidung}
    </div>
</body>
</html>
";

    }


    private static void SendConfirmEmailCore(EmailReq p)
    {
        // ===== SET CULTURE =====
        Thread.CurrentThread.CurrentUICulture =
            new CultureInfo(p.Lang ?? "en"); // for language
        Thread.CurrentThread.CurrentCulture =
            new CultureInfo(p.Lang ?? "en"); // for date, number format 

        System.Net.ServicePointManager.SecurityProtocol =
            System.Net.SecurityProtocolType.Tls12;


        string html = BuildEmailHtml(
            p.Purpose,
            p.NotifyUrl
        );


        var tos = new List<MailAddress>
        {
            new MailAddress(p.To, p.ToName)
        };

        var ccs = new List<MailAddress>();
        var bccs = new List<MailAddress>();

        if (p.Participants != null)
        {
            foreach (var x in p.Participants)
            {
                if (p.SendMode == "to") tos.Add(new MailAddress(x.email, x.name));
                else if (p.SendMode == "cc") ccs.Add(new MailAddress(x.email, x.name));
                else bccs.Add(new MailAddress(x.email, x.name));
            }
        }

        var mailService = new MailService();
        try
        {
            //mailService.Send(tos, ccs, bccs, p.Subject, html, resources);
            mailService.Send2(tos, ccs, bccs, p.Subject, html);

        }
        finally
        {
            //if (File.Exists(qrTempPath))
            //    File.Delete(qrTempPath);
        }
    }



    #endregion






    // Tạo một hàm async Task mới để chứa toàn bộ logic của bạn
    /// <summary>
    /// Hàm xử lý sự kiện click đồng bộ.
    /// Nhiệm vụ duy nhất của nó là đăng ký tác vụ bất đồng bộ DoSaveAsync.
    /// </summary>
    protected void btnSave_Click(object sender, EventArgs e)
    {
        // Was review
        if(review == 1)
        {
            // Đăng ký tác vụ async với ASP.NET để quản lý vòng đời chính xác.
            RegisterAsyncTask(new PageAsyncTask(DoSaveAsync2));
        }
        // First review
        else
        {
            // Đăng ký tác vụ async với ASP.NET. 
            // ASP.NET sẽ quản lý nó một cách chính xác, tránh lỗi ThreadAbortException.
            RegisterAsyncTask(new PageAsyncTask(DoSaveAsync));
        }
    }

    /// <summary>
    /// Hàm bất đồng bộ thực hiện toàn bộ logic nghiệp vụ:
    /// Cập nhật CSDL, gửi tin nhắn Zalo, và chuẩn bị script để client chuyển hướng.
    /// </summary>
    public async Task DoSaveAsync()
    { 
    
        // === BƯỚC 0: CHUẨN BỊ BIẾN CHO KẾT QUẢ ===
        string finalMessage = "An unexpected error occurred.";
        string redirectUrl = "NotifyPreview.aspx"; // Defsult return page
        bool success = false;
        string warningMessage = ""; // this variable to show warning message if employee not have Zalo ID in department be choosen
        try
        {
            // B1: Get id of notify from query string
            if (!int.TryParse(Request.QueryString["id"], out int notifyId))
            {
                finalMessage = "ID of notify not valid!";
                return; // Dùng return vì chưa vào khối try-catch chính
            }

            // Load detail of notify 
            LoadNotificationDetails(notifyId);


            // B2: IF neither checkbox is checked, just redirect back
            if (!chkPass.Checked && !chkFail.Checked)
            {
                Response.Redirect(redirectUrl, false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }

            // B3: Determine specific status
            bool isPass = chkPass.Checked;
            int reviewStatus = isPass ? 2 : 3;

            // B4: Get account from cookie
            if (string.IsNullOrEmpty(af_Account))
            {
                finalMessage = "Can not identify this user.";
                return;
            }


            // Get title of notify by id
            string articleTitle = string.Empty;
            DB_Action dGet = new DB_Action();
            dGet.SQL_command = @"SELECT TOP 1 Notify_Title FROM dk_Notify WHERE Notify_ID = @Notify_ID";
            dGet.Paramet_cm.Clear();
            dGet.Paramet_cm.Add("@Notify_ID", notifyId.ToString());
            SqlDataReader reader = dGet.DataReaderDB_parameters(dGet.SQL_command, dGet.Paramet_cm);
            if (reader != null && reader.Read())
            {
                articleTitle = reader["Notify_Title"].ToString();
            }
            dGet.DataReader_Dispose();


            string title = "";
            //string rawContent = HttpUtility.HtmlDecode(ltrArticleContent.Text ?? "");
            //string plain = Regex.Replace(rawContent, "<.*?>", "").Trim();

            string rawContent = HttpUtility.HtmlDecode(articleTitle ?? "");
            string plain = Regex.Replace(rawContent, "<.*?>", "").Trim();

            // Get title from content to make Zalo message title (max 50 chars)
            if (plain.Length > 50)
            {
                title = plain.Substring(0, 50);
            }
            else
            {
                title = plain;
            }



            // B6: Update Satus and reviewer in dk_Notify table
            DB_Action db = new DB_Action();
            db.SQL_command = @"
                                UPDATE dk_Notify 
                                SET 
                                    Notify_ReviewStatus = @ReviewStatus,
                                    Notify_Reviewer = @ReviewerAccount,
                                    Notify_ReviewDate = GETDATE()
                                WHERE Notify_ID = @Notify_ID";
            db.Paramet_cm.Clear();
            db.Paramet_cm.Add("@ReviewStatus", reviewStatus.ToString());
            db.Paramet_cm.Add("@ReviewerAccount", af_Account);
            db.Paramet_cm.Add("@Notify_ID", notifyId.ToString());
            string updateResult = db.DataReaderUpdateAction_Parameter(db.SQL_command, db.Paramet_cm, 3);
            DebugLog("Update dk_Notify result=" + updateResult);

            // If update success and is approved, insert into dk_NotifyPublished
            if (updateResult == "1" && isPass)
            {
                db.SQL_command = @"INSERT INTO dk_NotifyPublished (
                                    NotifyPublished_ID,
                                    NotifyPublished_Title,
                                    NotifyPublished_Content,
                                    NotifyPublished_CategoryCode,
                                    NotifyPublished_PublishDate,
                                    NotifyPublished_ReviewStatus,
                                    NotifyPublished_IsPublished,
                                    NotifyPublished_CreatedBy,
                                    NotifyPublished_CreatedDate,
                                    NotifyPublished_ModifiedBy,
                                    NotifyPublished_ModifiedDate,
                                    NotifyPublished_ViewCount,
                                    NotifyPublished_Reviewer,
                                    NotifyPublished_ReviewDate
                                )
                                SELECT
                                    Notify_ID,
                                    Notify_Title,
                                    Notify_Content,
                                    Notify_CategoryCode,
                                    Notify_PublishDate,
                                    Notify_ReviewStatus,
                                    Notify_IsPublished,
                                    Notify_CreatedBy,
                                    Notify_CreatedDate,
                                    Notify_ModifiedBy,
                                    Notify_ModifiedDate,
                                    Notify_ViewCount,
                                    Notify_Reviewer,
                                    Notify_ReviewDate
                                FROM dk_Notify
                                WHERE Notify_ID = @Notify_ID";

                db.Paramet_cm.Clear();
                db.Paramet_cm.Add("@Notify_ID", notifyId.ToString());
                var insResult = db.DataReaderUpdateAction_Parameter(db.SQL_command, db.Paramet_cm, 3);
                DebugLog("Update dk_NotifyPublished result=" + insResult);

                if (insResult == "1")
                {
                    string lang1 = Request.Cookies["lang"]?.Value ?? "en";


                    // URL - get host from config
                    string configured = ConfigurationManager.AppSettings["BasePublicUrl"];


                    // Build detail URL to access notify detail page
                    string detailUrl = $"{configured.TrimEnd('/')}/dashboard.aspx?open=notify&menu={HttpUtility.UrlEncode("Notify.aspx")}&detail_id={notifyId}";


                    // 1. Xác định danh sách người nhận --> Create targetIds list who will receive Zalo message
                    List<string> targetIds = null; // Mặc định là null (Gửi tất cả) | Default to null (send to all)

                    //targetIds = GetZaloIdsByDepartment(notifyId);
                    //targetIds = GetEmailByDepartment(notifyId); 
                    targetIds = GetPushUserIdsByNotifyDepartment(notifyId);




                    // ---------- Send by email of employee ------ Start
                    //var participants = new List<MiniPerson>();

                    //List<MiniPerson> participants = targetIds.Select(z => new MiniPerson
                    //{
                    //    email = z  // gán USR303 vào Email
                    //}).ToList();

                    ////ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", $"alert('Giá trị: {participants}');", true);
                    ////return;

                    //var req = new EmailReq
                    //{
                    //    To = "no-reply@caesar.com.vn",
                    //    ToName = "Caesar",
                    //    //Subject = "Cập nhật trạng thái Đặt lịch #" + txtID.Value,
                    //    //Subject = ltrBreadcrumbTitle.Text,
                    //    Subject = HttpUtility.HtmlDecode(ltrBreadcrumbTitle.Text),
                    //    Purpose = ltrArticleContent.Text,
                    //    NotifyUrl = detailUrl,
                    //    Participants = participants
                    //    .Where(x => !string.IsNullOrWhiteSpace(x.email))
                    //    .ToList(),

                    //    SendMode = "bcc",
                    //    Lang = lang1
                    //};
                    //SendConfirmEmailCore(req);

                    // Send by email of employee - End



                    //------------------------------- Send Zalo Action (if token was expried, auto refresh token and retry send)
                    //try
                    //{
                    //    string accessToken = ConfigurationManager.AppSettings["Zalo.OA.AccessToken"];
                    //    var oaClient = new ZaloOaClient(accessToken, msg => DebugLog("[OA] " + msg));

                    //    try
                    //    {
                    //        // First attempt to send message
                    //        DebugLog("Attempting to send message with current Access Token...");
                    //        await oaClient.PublishAsync(title, detailUrl, CancellationToken.None, targetIds);
                    //        DebugLog("Zalo message sent successfully on the first attempt.");
                    //    }
                    //    catch (Exception exFirstAttempt)
                    //    {
                    //        // === BẮT ĐẦU PHẦN DEBUG CHI TIẾT EXCEPTION ===
                    //        DebugLog("--- BEGIN DETAILED EXCEPTION INFO ---");
                    //        DebugLog($"FIRST ATTEMPT FAILED. Exception Type: {exFirstAttempt.GetType().Name}");
                    //        DebugLog($"Message: {exFirstAttempt.Message}");
                    //        DebugLog("Stack Trace:");
                    //        DebugLog(exFirstAttempt.StackTrace);

                    //        // Kiểm tra Inner Exception (lỗi gốc) - rất quan trọng!
                    //        if (exFirstAttempt.InnerException != null)
                    //        {
                    //            DebugLog("--- INNER EXCEPTION ---");
                    //            DebugLog($"Inner Exception Type: {exFirstAttempt.InnerException.GetType().Name}");
                    //            DebugLog($"Inner Message: {exFirstAttempt.InnerException.Message}");
                    //            DebugLog("Inner Stack Trace:");
                    //            DebugLog(exFirstAttempt.InnerException.StackTrace);
                    //        }
                    //        DebugLog("--- END DETAILED EXCEPTION INFO ---");
                    //        // ===============================================

                    //        // Refesh token and retry sending
                    //        DebugLog("Assuming token is expired. Refreshing token...");
                    //        string refreshToken = ConfigurationManager.AppSettings["Zalo.OA.RefreshToken"];
                    //        if (string.IsNullOrEmpty(refreshToken))
                    //        {
                    //            DebugLog("CRITICAL: No Refresh Token available.");
                    //            throw; // Error if does not have refresh token
                    //        }

                    //        var refreshClient = new ZaloOaClient(logger: msg => DebugLog("[OA-Refresh] " + msg));
                    //        try
                    //        {
                    //            var (newAccessToken, newRefreshToken) = await refreshClient.RefreshTokensAsync(refreshToken);

                    //            Configuration webConfig = WebConfigurationManager.OpenWebConfiguration("~");
                    //            webConfig.AppSettings.Settings["Zalo.OA.AccessToken"].Value = newAccessToken;
                    //            webConfig.AppSettings.Settings["Zalo.OA.RefreshToken"].Value = newRefreshToken;
                    //            webConfig.Save(ConfigurationSaveMode.Modified);
                    //            DebugLog("Successfully refreshed and saved new tokens.");

                    //            var freshOaClient = new ZaloOaClient(newAccessToken, msg => DebugLog("[OA] " + msg));
                    //            DebugLog("Retrying to send message with the new Access Token...");
                    //            await freshOaClient.PublishAsync(title, detailUrl, CancellationToken.None, targetIds);
                    //            DebugLog("Zalo message sent successfully on the second attempt.");
                    //        }
                    //        catch (Exception exRefreshAndRetry)
                    //        {
                    //            DebugLog($"CRITICAL: Refreshing token or retrying send failed. Error: {exRefreshAndRetry.ToString()}");
                    //            throw; // Ném lại lỗi để khối catch bên ngoài xử lý
                    //        }
                    //    }
                    //}
                    //catch (Exception exSend)
                    //{
                    //    DebugLog("Zalo send process failed completely: " + exSend);
                    //}
                    // Task of sending Zalo notifications -> End

                    //string title2 = "EIP thông báo";

                    // ----------- send by app icon ---------- WEB PUSH
                    if (targetIds.Count > 0)
                    {
                        try
                        {
                            string msg2;
                            switch (lang1)
                            {
                                case "zh": msg2 = "點擊查看詳情！"; break;
                                case "en": msg2 = "Click to see detail!"; break;
                                case "vi": msg2 = "Nhấn để xem chi tiết!"; break;
                                default: msg2 = "Login success!"; break;
                            }


                            // Gủi theo phòng ban
                            // 2. Gọi hàm SendToList
                            PushResult pushResult = WebPushSender.SendToList(
                                targetIds,
                                title,
                                msg2,
                                detailUrl,
                                //"group_notify_xyz"
                                "new_notify_" + notifyId
                            );


                            // 3. Xử lý kết quả như bình thường
                            finalMessage = $"Update Success (WebPush to list: targeted={pushResult.Targeted}, pushed={pushResult.Pushed}).";

                        }
                        catch (Exception exPush)
                        {
                            // Lỗi này chỉ xảy ra nếu chính hàm SendBroadcast bị crash (rất hiếm)
                            DebugLog("WebPushSender call error: " + exPush);
                            finalMessage = "Update Success (WebPush failed with an exception).";
                        }
                    }
                    else
                    {
                        warningMessage = "(No users in the target department have subscribed to notifications).";
                    }
                    // === DRY-RUN WEB PUSH: chỉ kiểm tra số thiết bị đã đăng ký, chưa gửi push ===


                }
            }

            // If dont have any erro until here, set success = true
            success = true;


            string lang = Request.Cookies["lang"]?.Value ?? "en";
            string txtsuccess;
            switch (lang)
            {
                case "zh":
                    txtsuccess = "更新成功!";
                    break;
                case "en":
                    txtsuccess = "Update Success!";
                    break;
                case "vi":
                    txtsuccess = "Cập nhật thành công!";
                    break;
                default:
                    txtsuccess = "Update Success!";
                    break;
            }


            finalMessage = (finalMessage?.StartsWith(txtsuccess) == true ? finalMessage : txtsuccess) + warningMessage;

        }
        catch (Exception ex)
        {
            DebugLog("DoSaveAsync exception: " + ex);
            finalMessage = "An error occurred: " + ex.Message;
            success = false;
        }
        finally
        {
            // === Last step: Alert and redirect ===
            string script = $@"
            <script type='text/javascript'>
                alert('{HttpUtility.JavaScriptStringEncode(finalMessage)}');
                window.location.href = '{redirectUrl}';
            </script>";

            // Register the script to run on client side
            if (Page != null)
            {
                Page.ClientScript.RegisterStartupScript(Page.GetType(), "RedirectAfterAction", script);
            }
        }
    }




    /// <summary>
    /// Hàm bất đồng bộ thực hiện toàn bộ logic nghiệp vụ:
    /// Cập nhật CSDL, gửi tin nhắn Zalo, và chuẩn bị script để client chuyển hướng.
    /// </summary>
    public async Task DoSaveAsync2()
    {

        // === BƯỚC 0: CHUẨN BỊ BIẾN CHO KẾT QUẢ ===
        string finalMessage = "An unexpected error occurred.";
        string redirectUrl = "NotifyPreview.aspx"; // Trang mặc định để quay về

        string warningMessage = ""; // this variable to show warning message if employee not have Zalo ID in department be choosen

        try
        {
            // B1: Lấy ID và kiểm tra hợp lệ
            if (!int.TryParse(Request.QueryString["id"], out int notifyId))
            {
                finalMessage = "ID of notify not valid!";
                // Dừng sớm và chuẩn bị script ở khối finally
                return;
            }
            LoadNotificationDetails(notifyId);

            // B2: Nếu không check gì thì không làm gì cả
            if (!chkPass.Checked && !chkFail.Checked)
            {
                // Không làm gì, chỉ cần chuyển hướng về trang preview
                Response.Redirect(redirectUrl, false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }

            // B3: Xác định trạng thái
            //bool isPass = chkPass.Checked;
            bool isPass = chkApprove.Checked;

            //int reviewStatus = isPass ? 2 : 3;
            int reviewStatus = isPass ? 2 : 3;


            //ScriptManager.RegisterStartupScript(this, GetType(), "alert", $"alert('{reviewStatus}');", true);
            //return;

            // B4: Lấy và kiểm tra tài khoản người dùng
            if (string.IsNullOrEmpty(af_Account))
            {
                finalMessage = "Can not identify this user.";
                return;
            }
            if (!CheckUserPermission(af_Account))
            {
                finalMessage = "您沒有執行此操作的權限!"; // "Bạn không có quyền thực hiện thao tác này!"
                return;
            }

            // B5: Thực thi các thao tác với CSDL
            DB_Action db = new DB_Action();

            // Update bản ghi dk_Notify trước
            db.SQL_command = @"
                                UPDATE dk_Notify 
                                SET 
                                    Notify_ReviewStatus = @ReviewStatus,
                                    Notify_Reviewer = @ReviewerAccount,
                                    Notify_ReviewDate = GETDATE()
                                WHERE Notify_ID = @Notify_ID";
            db.Paramet_cm.Clear();
            db.Paramet_cm.Add("@ReviewStatus", reviewStatus.ToString());
            db.Paramet_cm.Add("@ReviewerAccount", af_Account);
            db.Paramet_cm.Add("@Notify_ID", notifyId.ToString());
            string updateResult = db.DataReaderUpdateAction_Parameter(db.SQL_command, db.Paramet_cm, 3);

            // Nếu duyệt Pass và update thành công, tiếp tục update bảng published và gửi Zalo
            if (updateResult == "1" && isPass)
            {
                db.SQL_command = @"Update dk_NotifyPublished 
                               Set NotifyPublished_Content = @NotifyPublished_Content,
                                NotifyPublished_Reviewer = @NotifyPublished_Reviewer,
                                NotifyPublished_ReviewDate = getdate()
                                WHERE NotifyPublished_ID = @Notify_ID";
                db.Paramet_cm.Clear();
                db.Paramet_cm.Add("@NotifyPublished_Content", ltrModifiedContent.Text);
                db.Paramet_cm.Add("@NotifyPublished_Reviewer", af_Account);
                db.Paramet_cm.Add("@Notify_ID", notifyId.ToString());
                var insResult = db.DataReaderUpdateAction_Parameter(db.SQL_command, db.Paramet_cm, 3);

                if (insResult == "1" && isPass)
                {

                    string lang1 = Request.Cookies["lang"]?.Value ?? "en";

                    // Get title of notify by id
                    string articleTitle = string.Empty;
                    DB_Action dGet = new DB_Action();
                    dGet.SQL_command = @"SELECT TOP 1 Notify_Title FROM dk_Notify WHERE Notify_ID = @Notify_ID";
                    dGet.Paramet_cm.Clear();
                    dGet.Paramet_cm.Add("@Notify_ID", notifyId.ToString());
                    SqlDataReader reader = dGet.DataReaderDB_parameters(dGet.SQL_command, dGet.Paramet_cm);
                    if (reader != null && reader.Read())
                    {
                        articleTitle = reader["Notify_Title"].ToString();
                    }
                    dGet.DataReader_Dispose();

                    // Lấy tiêu đề để đưa vào tin nhắn
                    string title = "";

                    //string rawContent = HttpUtility.HtmlDecode(ltrModifiedContent.Text ?? ""); 
                    string rawContent = HttpUtility.HtmlDecode(articleTitle ?? ""); 

                    string plain = Regex.Replace(rawContent, "<.*?>", "").Trim();

                    if (plain.Length > 50)
                        title = plain.Substring(0, 50);
                    else
                        title = plain;


                    string configured = ConfigurationManager.AppSettings["BasePublicUrl"];
                    //string detailUrl = configured + "dashboard.aspx?open=notify&menu=" + HttpUtility.UrlEncode("Notify.aspx");
                    string detailUrl = $"{configured.TrimEnd('/')}/dashboard.aspx?open=notify&menu={HttpUtility.UrlEncode("Notify.aspx")}&detail_id={notifyId}";


                    DebugLog("detailUrl = " + detailUrl);
                    //string detailUrl = ConfigurationManager.AppSettings["BasePublicUrl"] + "/dashboard.aspx..."; // (Code tạo detailUrl của bạn)

                    // 1. Xác định danh sách người nhận
                    List<string> targetIds = null; // Mặc định là null (Gửi tất cả)

                    // Nếu chọn phòng ban cụ thể -> Lấy list ID
                    //targetIds = GetZaloIdsByDepartment(notifyId);
                    //targetIds = GetEmailByDepartment(notifyId);
                    targetIds = GetPushUserIdsByNotifyDepartment(notifyId);


                    // ------------ Send by email of employee ---------------- Start
                    //var participants = new List<MiniPerson>();

                    //List<MiniPerson> participants = targetIds.Select(z => new MiniPerson
                    //{
                    //    email = z  // gán USR303 vào Email
                    //}).ToList();

                    ////ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", $"alert('Giá trị: {participants}');", true);
                    ////return;

                    //var req = new EmailReq
                    //{
                    //    To = "no-reply@caesar.com.vn",
                    //    ToName = "Caesar",
                    //    //Subject = "Cập nhật trạng thái Đặt lịch #" + txtID.Value,
                    //    Subject = HttpUtility.HtmlDecode(ltrBreadcrumbTitle.Text),
                    //    //Subject = ltrBreadcrumbTitle.Text,
                    //    Purpose = ltrModifiedContent.Text,
                    //    NotifyUrl = detailUrl,
                    //    Participants = participants
                    //    .Where(x => !string.IsNullOrWhiteSpace(x.email))
                    //    .ToList(),

                    //    SendMode = "bcc",
                    //    Lang = lang1


                    //};
                    //SendConfirmEmailCore(req);

                    // Send by email of employee - End

                    //---------------- Send by Zalo  -------------------
                    //try
                    //{
                    //    string accessToken = ConfigurationManager.AppSettings["Zalo.OA.AccessToken"];
                    //    var oaClient = new ZaloOaClient(accessToken, msg => DebugLog("[OA] " + msg));

                    //    try
                    //    {
                    //        DebugLog("Attempting to send message with current Access Token...");
                    //        await oaClient.PublishAsync(title, detailUrl, CancellationToken.None, targetIds);
                    //        DebugLog("Zalo message sent successfully on the first attempt.");
                    //    }
                    //    catch (Exception exFirstAttempt)
                    //    {
                    //        // === BẮT ĐẦU PHẦN DEBUG CHI TIẾT EXCEPTION ===
                    //        DebugLog("--- BEGIN DETAILED EXCEPTION INFO ---");
                    //        DebugLog($"FIRST ATTEMPT FAILED. Exception Type: {exFirstAttempt.GetType().Name}");
                    //        DebugLog($"Message: {exFirstAttempt.Message}");
                    //        DebugLog("Stack Trace:");
                    //        DebugLog(exFirstAttempt.StackTrace);

                    //        // Kiểm tra Inner Exception (lỗi gốc) - rất quan trọng!
                    //        if (exFirstAttempt.InnerException != null)
                    //        {
                    //            DebugLog("--- INNER EXCEPTION ---");
                    //            DebugLog($"Inner Exception Type: {exFirstAttempt.InnerException.GetType().Name}");
                    //            DebugLog($"Inner Message: {exFirstAttempt.InnerException.Message}");
                    //            DebugLog("Inner Stack Trace:");
                    //            DebugLog(exFirstAttempt.InnerException.StackTrace);
                    //        }
                    //        DebugLog("--- END DETAILED EXCEPTION INFO ---");
                    //        // ===============================================

                    //        // Bây giờ mới tiếp tục logic refresh
                    //        DebugLog("Assuming token is expired. Refreshing token...");
                    //        string refreshToken = ConfigurationManager.AppSettings["Zalo.OA.RefreshToken"];
                    //        if (string.IsNullOrEmpty(refreshToken))
                    //        {
                    //            DebugLog("CRITICAL: No Refresh Token available.");
                    //            throw; // Ném lại lỗi gốc nếu không có refresh token
                    //        }

                    //        var refreshClient = new ZaloOaClient(logger: msg => DebugLog("[OA-Refresh] " + msg));
                    //        try
                    //        {
                    //            var (newAccessToken, newRefreshToken) = await refreshClient.RefreshTokensAsync(refreshToken);

                    //            Configuration webConfig = WebConfigurationManager.OpenWebConfiguration("~");
                    //            webConfig.AppSettings.Settings["Zalo.OA.AccessToken"].Value = newAccessToken;
                    //            webConfig.AppSettings.Settings["Zalo.OA.RefreshToken"].Value = newRefreshToken;
                    //            webConfig.Save(ConfigurationSaveMode.Modified);
                    //            DebugLog("Successfully refreshed and saved new tokens.");

                    //            var freshOaClient = new ZaloOaClient(newAccessToken, msg => DebugLog("[OA] " + msg));
                    //            DebugLog("Retrying to send message with the new Access Token...");
                    //            await freshOaClient.PublishAsync(title, detailUrl, CancellationToken.None, targetIds);
                    //            DebugLog("Zalo message sent successfully on the second attempt.");
                    //        }
                    //        catch (Exception exRefreshAndRetry)
                    //        {
                    //            DebugLog($"CRITICAL: Refreshing token or retrying send failed. Error: {exRefreshAndRetry.ToString()}");
                    //            throw; // Ném lại lỗi để khối catch bên ngoài xử lý
                    //        }
                    //    }
                    //}
                    //catch (Exception exSend)
                    //{
                    //    DebugLog("Zalo send process failed completely: " + exSend);
                    //    // Có thể gán một thông báo lỗi cụ thể hơn ở đây nếu muốn
                    //    // finalMessage = "Cập nhật thành công nhưng gửi Zalo thất bại: " + exSend.Message;
                    //}
                    // Gửi Zalo


                    // -------------- send by app icon----------- - WEB PUSH
                    if(targetIds.Count > 0)
                    {
                        try
                        {
                            string msg2;
                            switch (lang1)
                            {
                                case "zh": msg2 = "點擊查看詳情！"; break;
                                case "en": msg2 = "Click to see detail!"; break;
                                case "vi": msg2 = "Nhấn để xem chi tiết!"; break;
                                default: msg2 = "Login success!"; break;
                            }


                            // Gủi theo phòng ban
                            // 2. Gọi hàm SendToList
                            PushResult pushResult = WebPushSender.SendToList(
                                targetIds,
                                title,
                                msg2,
                                detailUrl,
                                //"group_notify_xyz"
                                "new_notify_" + notifyId
                            );


                            // 3. Xử lý kết quả như bình thường
                            finalMessage = $"Update Success (WebPush to list: targeted={pushResult.Targeted}, pushed={pushResult.Pushed}).";

                        }
                        catch (Exception exPush)
                        {
                            // Lỗi này chỉ xảy ra nếu chính hàm SendBroadcast bị crash (rất hiếm)
                            DebugLog("WebPushSender call error: " + exPush);
                            finalMessage = "Update Success (WebPush failed with an exception).";
                        }
                    }    
                    else
                    {
                        warningMessage = "(No users in the target department have subscribed to notifications).";
                    }
                    // thông báo điện thoại - WEB PUSH

                }
            }

            string lang = Request.Cookies["lang"]?.Value ?? "en";
            string txtsuccess;
            switch (lang)
            {
                case "zh":
                    txtsuccess = "更新成功!";
                    break;
                case "en":
                    txtsuccess = "Update Success!";
                    break;
                case "vi":
                    txtsuccess = "Cập nhật thành công!";
                    break;
                default:
                    txtsuccess = "Update Success!";
                    break;
            }

            finalMessage = txtsuccess + warningMessage;
        }
        catch (Exception ex)
        {
            DebugLog("DoSaveAsync exception: " + ex);
            finalMessage = "An error occurred: " + ex.Message;
        }
        finally
        {
            // === BƯỚC CUỐI: ĐĂNG KÝ SCRIPT ĐỂ HIỂN THỊ THÔNG BÁO VÀ CHUYỂN HƯỚNG ===
            string script = $@"
            <script type='text/javascript'>
                alert('{HttpUtility.JavaScriptStringEncode(finalMessage)}');
                window.location.href = '{redirectUrl}';
            </script>";

            if (Page != null)
            {
                Page.ClientScript.RegisterStartupScript(Page.GetType(), "RedirectAfterAction", script);
            }
        }
    }






}