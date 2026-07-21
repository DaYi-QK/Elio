using DocumentFormat.OpenXml.Office.Word;
using Org.BouncyCastle.Asn1.Ocsp;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class DocumentUpload_detail : System.Web.UI.Page
{

    tool tool = new tool();
    string af_Account = ""; 

    private string currentMode = "New"; // Default is add new mode
    private string docIdToUpdate = "";      // Current DocID
    private string originalMenuId = "";


    protected void Page_Load(object sender, EventArgs e)
    {
        GetAccountFromCookie();

        // 1. Check query string to get UpdateDocID
        if (!string.IsNullOrEmpty(Request.QueryString["UpdateDocID"]))
        {
            // Plan A: Have UpdateDocID -> Update mode
            this.currentMode = "Update";
            this.docIdToUpdate = Request.QueryString["UpdateDocID"];

            // truyền 2 biến này ra client
            // send current mode and doc id to client side (javascript) by hidden field
            hidMode.Value = currentMode;
            hidDocID.Value = docIdToUpdate;
        }
        else
        {
            // Plan B: UpdateDocID null -> Add new mode
            this.currentMode = "New";
        }


        if (!IsPostBack)
        {
            // Get menu child with parentid menu is 72
            BindMenuChildrenByParent("72");

            // Which format can upload
            uploadFile.Attributes["accept"] = ".pdf,.doc,.docx,.xls,.xlsx";

            lblFileID.Text = GenerateDailyCode_ByMax();


            // Get child menu fill to dropdown if it is update mode > can not change dropdown
            if (this.currentMode == "Update")
            {
                // Get child menu of old file
                DB_Action db = new DB_Action();
                string sqlGetMenuId = "SELECT Doc_MenuId FROM dk_Doc WHERE Doc_ID = @DocID";
                db.Paramet_cm.Clear();
                db.Paramet_cm.Add("@DocID", this.docIdToUpdate.ToString());

                //string originalMenuId = "";
                try
                {
                    using (SqlDataReader dr = db.DataReaderDB_parameters(sqlGetMenuId, db.Paramet_cm))
                    {
                        if (dr.Read() && dr["Doc_MenuId"] != DBNull.Value)
                        {
                            originalMenuId = dr["Doc_MenuId"].ToString();
                            hidCate.Value = originalMenuId; // send original menu id to client side by hidden field
                        }
                    }
                }
                finally
                {
                    if (db.DB_Conn.State == System.Data.ConnectionState.Open) db.DataReader_Dispose();
                }

                // Have MenuId
                if (!string.IsNullOrEmpty(originalMenuId))
                {
                    // Check this menuid have in dropdown or not
                    if (ddlMenuChildren.Items.FindByValue(originalMenuId) != null)
                    {
                        // 1. Assign values ​​to the dropdown menu
                        ddlMenuChildren.SelectedValue = originalMenuId;

                        // 2. Clock dropdown > Can not change value
                        ddlMenuChildren.Enabled = false;

                        // 3. Show tool text, Display the reason for the lock to the user.
                        ddlMenuChildren.ToolTip = "當更新文件版本時，無法變更分類。- Cannot change category when updating a document version.";
                    }
                    else
                    {
                        // If menuid in not exists in parent menu (72)
                        tool.HtmEnd("原始文件的分類無效。- The category of the original document is invalid.", 2, "DocumentReview_list.aspx");
                    }

                    // Assign old file type to HiddenField
                    string originalExt = GetOriginalFileExtension(this.docIdToUpdate);
                    hidOriginalFileExtension.Value = originalExt;

                }
                else
                {
                    // If dont have child menu
                    tool.HtmEnd("找不到原始文件。- Original document not found.", 2, "DocumentReview_list.aspx");
                }
            }

        }
    }



    #region Global function

    /// <summary>
    /// Hàm đọc cookie để lấy tài khoản người dùng đã đăng nhập.
    /// (Sao chép cấu trúc từ file mẫu)
    /// </summary>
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


    // get base url to redirect if cancel
    private void GetBaseUrl()
    {
        // 1. Xác định Scheme và Authority
        string scheme;
        string authority;

        // Check request
        string ngrokHost = Request.Headers["X-Original-Host"];
        if (!string.IsNullOrEmpty(ngrokHost))
        {
            scheme = "https";
            authority = ngrokHost; // -> use this host (ngrok)
        }
        else
        {
            // if host is localhost : http
            if (Request.Url.Host.Equals("localhost", StringComparison.OrdinalIgnoreCase))
            {
                scheme = "http";
                authority = Request.Url.Authority; // keep port in host -> Ex: localhost:80
            }
            else
            {
                scheme = "https";
                authority = Request.Url.Host; // Skip port
            }
        }

        // 2. Build path
        string prefixPath = ConfigurationManager.AppSettings["appendStr"];
        if (!string.IsNullOrEmpty(prefixPath))
        {
            prefixPath = "/" + prefixPath.Trim('/') + "/";
        }
        else
        {
            prefixPath = "/";
        }

        string targetPage = "";

        //string targetPage = "DocumentReview_list.aspx"; 
        //targetPage = "Manual_list.aspx?Cate="+ originalMenuId;
        if (!string.IsNullOrEmpty(hidCate.Value))
        {
            targetPage = "Manual_list.aspx?Cate=" + hidCate.Value;
        }
        else
        {
            targetPage = "DocumentReview_list.aspx";
        }

        string fullPath = prefixPath + targetPage;

        // 3. Build url
        string correctUrl = $"{scheme}://{authority}{fullPath}";

        // 4. Redirect
        Response.Redirect(correctUrl, false);

        Context.ApplicationInstance.CompleteRequest();
    }

    // auto generate code by date + max code in db + 1, format: yyyyMMddXXX (XXX is sequence by day, from 001 to 999)
    private string GenerateDailyCode_ByMax(DateTime? dateOverride = null)
    {
        // 1) Get date key: yyyyMMdd
        DateTime dt = dateOverride ?? DateTime.Now;
        string dateKey = dt.ToString("yyyyMMdd");

        // 2) Select MAX(Booking_ID) from dk_Booking with UPDLOCK, HOLDLOCK
        string sql = @"
        SELECT MAX(Doc_ID) AS MaxCode
        FROM dk_Doc WITH (UPDLOCK, HOLDLOCK)
        WHERE Doc_ID LIKE @DateKey + '%';
    ";

        // 3) DB_Action
        DB_Action d1 = new DB_Action();
        d1.SQL_command = sql;
        d1.Paramet_cm.Clear();
        d1.Paramet_cm.Add("@DateKey", dateKey);

        SqlDataReader r = null;
        string maxCode = null;

        try
        {
            r = d1.DataReaderDB_parameters(d1.SQL_command, d1.Paramet_cm);
            if (r != null && r.Read() && r[0] != DBNull.Value)
            {
                maxCode = r[0].ToString();
            }
        }
        finally
        {
            if (r != null && !r.IsClosed) r.Close();
        }

        // 4) Create nextSeq
        int nextSeq = 1;
        if (!string.IsNullOrEmpty(maxCode))
        {
            // get maxcode's last 3 digits and increment
            if (maxCode.Length >= 11)
            {
                int lastSeq;
                if (int.TryParse(maxCode.Substring(8, 3), out lastSeq))
                {
                    nextSeq = lastSeq + 1;
                }
            }
        }

        // 5) Combine key by date + nextSeq
        string newCode = dateKey + nextSeq.ToString("D3");
        return newCode;
    }


    #endregion


    #region Load data

    /// <summary>
    /// Get menu level 3 (children) to fill in dropdown depend on menu level 2 id (parent)
    /// </summary>
    private void BindMenuChildrenByParent(string parentId)
    {
        string sql = @"
        SELECT Menu_id, Menu_Name, Menu_Path, Menu_Ord
        FROM dk_Menu
        WHERE Menu_IsWork = 1 AND Menu_ParentId = @pid
        ORDER BY Menu_Ord, Menu_id;";

        DB_Action d1 = new DB_Action();
        d1.SQL_command = sql;
        d1.Paramet_cm.Clear();
        d1.Paramet_cm.Add("@pid", parentId);

        var dt = new System.Data.DataTable();
        d1.DB_dr = d1.DataReaderDB_parameters(d1.SQL_command, d1.Paramet_cm);
        dt.Load(d1.DB_dr);
        d1.DataReader_Dispose();

        ddlMenuChildren.DataSource = dt;
        ddlMenuChildren.DataTextField = "Menu_Name"; // menu name
        ddlMenuChildren.DataValueField = "Menu_id";  // menu id
        ddlMenuChildren.DataBind();

        // first item
        ddlMenuChildren.Items.Insert(0, new ListItem("-- 請選擇 --", ""));

        // Nếu muốn kèm đường dẫn để điều hướng sau này:
        for (int i = 0; i < dt.Rows.Count; i++)
        {
            ddlMenuChildren.Items[i + 1].Attributes["data-path"] = dt.Rows[i]["Menu_Path"].ToString();
        }
    }



    #endregion


    #region Helpers

    // Check file type
    private static string GuessMime(string ext, string fallback)
    {
        switch (ext)
        {
            case ".pdf": return "application/pdf";
            case ".doc": return "application/msword";
            case ".docx": return "application/vnd.openxmlformats-officedocument.wordprocessingml.document";
            case ".xls": return "application/vnd.ms-excel";
            case ".xlsx": return "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
            default: return string.IsNullOrWhiteSpace(fallback) ? "application/octet-stream" : fallback;
        }
    }


    #endregion



    #region Update mode


    // lấy ra định dạng file cũ trước đó truyền vào pageload
    private string GetOriginalFileExtension(string docId)
    {
        string originalExt = "";
        DB_Action db = new DB_Action();
        string sqlGetExt = "SELECT Doc_Ext FROM dk_Doc WHERE Doc_ID = @DocID";
        db.Paramet_cm.Clear();
        db.Paramet_cm.Add("@DocID", docId.ToString());
        try
        {
            using (SqlDataReader dr = db.DataReaderDB_parameters(sqlGetExt, db.Paramet_cm))
            {
                if (dr.Read() && dr["Doc_Ext"] != DBNull.Value)
                {
                    originalExt = dr["Doc_Ext"].ToString().ToLowerInvariant();
                }
            }
        }
        finally
        {
            if (db.DB_Conn.State == System.Data.ConnectionState.Open) db.DataReader_Dispose();
        }
        return originalExt;
    }




    #endregion



    protected void btnCancel_Click(object sender, EventArgs e)
    {
        // return Doc_isUpload = 0 and Doc_isUploadAt = NULL
        string currentDocId = this.docIdToUpdate.ToString();
        DB_Action db = new DB_Action();
        string sqlUpdateDoc = @"UPDATE dk_Doc 
                            SET Doc_isUpload = 0, 
                                Doc_isUploadAt = NULL
                            WHERE Doc_ID = @DocID;";
        db.Paramet_cm.Clear();
        db.Paramet_cm.Add("@DocID", currentDocId);
        string updateResult = db.DataReaderUpdateAction_Parameter(sqlUpdateDoc, db.Paramet_cm, 3);

        GetBaseUrl();

    }


    protected void btnUpload_Click(object sender, EventArgs e)
    {
        string lang = Request.Cookies["lang"]?.Value ?? "en";

        string newDocId = (lblFileID.Text ?? "").Trim();

        // ========== Validate ==========
        if (string.IsNullOrEmpty(ddlMenuChildren.SelectedValue))
        {
            string alert_null;
            switch (lang)
            {
                case "zh":
                    alert_null = "請先選擇【分類名稱】";
                    break;
                case "vi":
                    alert_null = "Vui lòng chọn trước 【Tên danh mục】";
                    break;
                default:
                    alert_null = "Please select 【Category Name】 first.";
                    break;
            }
            tool.HtmEnd(alert_null, 1, "");
            return;
        }

        // Lấy file: ưu tiên asp:FileUpload (fuDoc), nếu chưa thêm thì fallback input id="uploadFile"
        HttpPostedFile posted = null;
        if (FindControl("fuDoc") is FileUpload fu && fu.HasFile)
        {
            posted = fu.PostedFile;
        }
        else
        {
            posted = Request.Files["uploadFile"]; // name/id của input file trong .aspx
            if (posted != null && posted.ContentLength == 0) posted = null;
        }

        if (posted == null)
        {
            string alert_null;
            switch (lang)
            {
                case "zh":
                    alert_null = "請選擇要上傳的檔案";
                    break;
                case "vi":
                    alert_null = "Vui lòng chọn tệp tin muốn tải lên";
                    break;
                default:
                    alert_null = "Please select the file you want to upload.";
                    break;
            }
            tool.HtmEnd(alert_null, 1, "");
            return;
        }

        // Check format file
        string fileName = Path.GetFileName(posted.FileName);
        string ext = Path.GetExtension(fileName)?.ToLowerInvariant() ?? "";
        if (ext != ".pdf" && ext != ".doc" && ext != ".docx" && ext != ".xls" && ext != ".xlsx")
        {
            string alert_null;
            switch (lang)
            {
                case "zh":
                    alert_null = "僅支援 ";
                    break;
                case "vi":
                    alert_null = "Chỉ hỗ trợ các loại định dạng ";
                    break;
                default:
                    alert_null = "Only supports the following formats ";
                    break;
            }
            tool.HtmEnd(alert_null + " .pdf .doc .docx .xls .xlsx", 1, "");
            return;
        }
        string mime = GuessMime(ext, posted.ContentType);

        // Đọc bytes + hash
        byte[] bytes;
        using (var ms = new MemoryStream()) { posted.InputStream.CopyTo(ms); bytes = ms.ToArray(); }
        string base64 = Convert.ToBase64String(bytes);   // <-- gửi chuỗi này vào DB

        // ✅ THÊM ĐOẠN NÀY - Tính hash SHA256
        string fileHash = "";
        using (SHA256 sha256 = SHA256.Create())
        {
            byte[] hashBytes = sha256.ComputeHash(bytes);
            fileHash = BitConverter.ToString(hashBytes)
                                  .Replace("-", "")
                                  .ToUpperInvariant();
        }


        int menuId = int.Parse(ddlMenuChildren.SelectedValue);    // vd: 74/75/76... (menu child id)
        string user = af_Account;

        string title = Path.GetFileNameWithoutExtension(fileName);

        // ========== LOGIC SQL MỚI ==========
        DB_Action d1 = new DB_Action();
        string sqlScript = "";
        d1.Paramet_cm.Clear();

        // Add new mode
        if (this.currentMode == "New") // --- Plan 1: currentMode == "New" ---
        {  
            sqlScript = @"
            -- ========== NEW ==========
            SET XACT_ABORT ON;
            BEGIN TRAN;

            -- kiểm tra trùng mã file trước khi insert
            IF EXISTS (
                SELECT 1
                FROM dbo.dk_Doc WITH (UPDLOCK, HOLDLOCK)
                WHERE Doc_ID = @NewDocId
            )
            BEGIN
                ROLLBACK;
                SELECT '-1' AS ResultCode;
                RETURN;
            END;
            
            --DECLARE @NewDocId INT;
            DECLARE @NextSort INT;
            
            -- Lấy sort cao nhất toàn bảng và giữ khóa để tránh trùng khi concurrent
            SELECT @NextSort = ISNULL(MAX(Doc_Sort), 0) + 1
            FROM dbo.dk_Doc WITH (UPDLOCK, HOLDLOCK);
            
            -- 1) Insert tài liệu mới với Doc_Sort = @NextSort
            INSERT INTO dbo.dk_Doc
            (
                Doc_MenuId, Doc_Title, Doc_FileName, Doc_Ext,
                Doc_Sort, Doc_Status, Doc_CreatedBy, Doc_CreatedAt, Doc_isUpload, Doc_ID
            )
            VALUES
            (
                @Doc_MenuId, @Doc_Title, @Doc_FileName, @Doc_Ext,
                @NextSort, 1, @Doc_CreatedBy, GETDATE(), 0, @NewDocId
            );
            
            --SET @NewDocId = SCOPE_IDENTITY();
            
            -- 2) Set ParentID = chính nó
            UPDATE dbo.dk_Doc
            SET Doc_ParentID = @NewDocId
            WHERE Doc_ID = @NewDocId;
            
            -- 4) Phiên bản đầu tiên
            INSERT INTO dbo.dk_DocVersion
            (
              DocVersion_DocID, DocVersion_VersionNo, DocVersion_Mime,
              DocVersion_SizeBytes, DocVersion_Hash, DocVersion_Content, DocVersion_IsCurrent,
              DocVersion_UploadedBy, DocVersion_UploadedAt
            )
            VALUES
            (
              @NewDocId, '0', @DocVersion_Mime,
              @DocVersion_SizeBytes, @DocVersion_Hash, @DocVersion_ContentBase64, 1,
              @DocVersion_UploadedBy, GETDATE()
            );
            
            -- 5) Log
            INSERT INTO dbo.dk_DocRecord
            (
              DocRecord_DocID, DocRecord_MenuId, DocRecord_FileName, DocRecord_Sort,
              DocRecord_CreatedAt, DocRecord_CreatedBy, DocRecord_Status,
              DocRecord_VersionNo, DocRecord_Action, DocRecord_GroupID
            )
            VALUES
            (
              @NewDocId, @Doc_MenuId, @Doc_FileName, @NextSort,
              GETDATE(), @Doc_CreatedBy, 1,
              '0', 0, @NewDocId
            );
            
            COMMIT;
            --SELECT @NewDocId;
            SELECT @NewDocId AS ResultCode;

        ";
            //d1.Paramet_cm.Add("@NewDocId", lblFileID.Text);
            d1.Paramet_cm.Add("@NewDocId", newDocId);
            d1.Paramet_cm.Add("@Doc_MenuId", menuId.ToString());
            d1.Paramet_cm.Add("@Doc_Title", title);
            d1.Paramet_cm.Add("@Doc_FileName", fileName);
            d1.Paramet_cm.Add("@Doc_Ext", ext);
            d1.Paramet_cm.Add("@Doc_CreatedBy", user);

        }
        // Update mode
        else // currentMode == "Update"
        {
            // 1. Check old file type -> Ex: .pdf, .docs,..
            // Xác định loại file cũ để ép buộc người dùng phải upload cùng loại file khi cập nhật phiên bản mới
            string originalExt = "";
            DB_Action dbCheck = new DB_Action();
            string sqlGetExt = "SELECT Doc_Ext FROM dk_Doc WHERE Doc_ID = @DocID";
            dbCheck.Paramet_cm.Clear();
            dbCheck.Paramet_cm.Add("@DocID", this.docIdToUpdate.ToString());
            try
            {
                using (SqlDataReader dr = dbCheck.DataReaderDB_parameters(sqlGetExt, dbCheck.Paramet_cm))
                {
                    if (dr.Read() && dr["Doc_Ext"] != DBNull.Value)
                    {
                        originalExt = dr["Doc_Ext"].ToString().ToLowerInvariant();
                    }
                }
            }
            finally
            {
                if (dbCheck.DB_Conn.State == System.Data.ConnectionState.Open) dbCheck.DataReader_Dispose();
            }

            // Compare and alert when file type uploading not the same with old file
            if (!string.IsNullOrEmpty(originalExt) && ext != originalExt)
            {
                string alert_null;
                switch (lang)
                {
                    case "zh":
                        alert_null = "上傳失敗：文件類型必須與原始文件相同: ";
                        break;
                    case "vi":
                        alert_null = "Tải lên thất bại: Loại tệp phải giống với tệp gốc: ";
                        break;
                    default:
                        alert_null = "Upload failed: The file type must match the original file: ";
                        break;
                }
                string errorMessage = $"{alert_null} ({originalExt})。";
                //errorMessage += $"<br/>Upload failed: The file type must be the same as the original file ({originalExt}).";
                tool.HtmEnd(errorMessage, 1, ""); // Tăng thời gian hiển thị lỗi một chút
                return; // Stop
            }


            // --- 2. Get Doc_ParentID of old file  --- original file
            // -- > Lấy root parent id để gán cho file mới (nếu có) -> để đảm bảo các phiên bản của cùng 1 file sẽ có chung ParentID, dễ dàng quản lý
            string rootParentId = "";
            DB_Action dbInfo = new DB_Action();
            string sqlGetParent = "SELECT Doc_ParentID FROM dbo.dk_Doc WHERE Doc_ID = @DocID";
            dbInfo.Paramet_cm.Clear();
            dbInfo.Paramet_cm.Add("@DocID", this.docIdToUpdate.ToString());
            try
            {
                using (SqlDataReader dr = dbInfo.DataReaderDB_parameters(sqlGetParent, dbInfo.Paramet_cm))
                {
                    if (dr.Read() && dr["Doc_ParentID"] != DBNull.Value)
                        rootParentId = dr["Doc_ParentID"].ToString();
                }
            }
            finally
            {
                if (dbInfo.DB_Conn.State == System.Data.ConnectionState.Open) dbInfo.DataReader_Dispose();
            }
            //if (rootParentId == 0)
            //{
            //    tool.HtmEnd("找不到文件群組 (ParentID)。", 2, "");
            //    return;
            //}
            if(string.IsNullOrEmpty(rootParentId))
            {
                tool.HtmEnd("無法獲取文件群組 (ParentID)。", 2, "");
                return;
            }

            //--- 3. Get highest version of this old file
            // --> Lấy version cao nhất của file cũ để tăng lên cho phiên bản mới (nếu có) -> đảm bảo version của cùng 1 file sẽ tăng dần, dễ dàng quản lý
            string highestPrevVersion = null;
            DB_Action dbVer = new DB_Action();
            string sqlGetHighestVersion = @"
                    SELECT TOP 1 V.DocVersion_VersionNo
                    FROM dk_DocVersion AS V
                    JOIN dk_Doc AS D ON V.DocVersion_DocID = D.Doc_ID
                    WHERE D.Doc_ParentID = @ParentID
                      AND V.DocVersion_IsCurrent = 1
                      AND V.DocVersion_VersionNo <> '0'
                    ORDER BY
                      TRY_CAST(PARSENAME(V.DocVersion_VersionNo, 3) AS INT) DESC,
                      TRY_CAST(PARSENAME(V.DocVersion_VersionNo, 2) AS INT) DESC,
                      TRY_CAST(PARSENAME(V.DocVersion_VersionNo, 1) AS INT) DESC;";
            dbVer.Paramet_cm.Clear();
            dbVer.Paramet_cm.Add("@ParentID", rootParentId.ToString());
            try
            {
                using (SqlDataReader dr = dbVer.DataReaderDB_parameters(sqlGetHighestVersion, dbVer.Paramet_cm))
                {
                    if (dr.Read() && dr["DocVersion_VersionNo"] != DBNull.Value)
                        highestPrevVersion = dr["DocVersion_VersionNo"].ToString();
                }
            }
            finally
            {
                if (dbVer.DB_Conn.State == System.Data.ConnectionState.Open) dbVer.DataReader_Dispose();
            }

            // --- NEW VERSION ---
            string newVersionString;
            // If file not approved yet > user update new file will increase patch Ex: 0 -> 0.0.1
            if (string.IsNullOrEmpty(highestPrevVersion))
            {
                //--> use for keep old version
                newVersionString = "0";
            }
            else
            {
                //var parts = highestPrevVersion.Split('.');
                //int major = 0, minor = 0, patch = 0;
                //if (parts.Length == 3)
                //{
                //    int.TryParse(parts[0], out major);
                //    int.TryParse(parts[1], out minor);
                //    int.TryParse(parts[2], out patch);
                //}
                //// just increase patch
                //newVersionString = $"{major}.{minor}.{patch + 1}";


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
                    tool.HtmEnd("Version hiện tại không hợp lệ. Version chỉ được phép có định dạng x.x.x, mỗi x từ 0 đến 9.", 2, "");
                    return;
                }

                int major = parts[0][0] - '0';
                int minor = parts[1][0] - '0';
                int patch = parts[2][0] - '0';

                // Không check: tăng patch, nếu patch = 9 thì tăng minor và patch về 0
                // Ví dụ: 1.1.9 -> 1.2.0
                // Nhưng nếu đã là x.9.9 thì báo lỗi, không tự tăng major
                if (minor == 9 && patch == 9)
                {
                    //throw new Exception($"Version hiện tại đã đạt giới hạn {major}.9.9, không thể tăng tiếp nếu không tick checkbox.");
                    tool.HtmEnd($"Version hiện tại đã đạt giới hạn {major}.9.9, không thể cập nhật phiên bản tiếp theo!", 2, "");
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

            //--<


            // ---  CẬP NHẬT PHIÊN BẢN ---
            sqlScript = @"
            -- ========== UPDATE ==========
            SET XACT_ABORT ON;
            BEGIN TRAN;
            
            -- kiểm tra trùng mã file trước khi insert
            IF EXISTS (
                SELECT 1
                FROM dbo.dk_Doc WITH (UPDLOCK, HOLDLOCK)
                WHERE Doc_ID = @NewDocId
            )
            BEGIN
                ROLLBACK;
                SELECT '-1' AS ResultCode;
                RETURN;
            END;
            
            --DECLARE @NewDocId INT;
            DECLARE @RootParentID nvarchar(50);
            DECLARE @OrigSort INT;
            DECLARE @OldDocStatus INT;
            
            -- 1) Get ParentID + Sort + Status of old file
            SELECT
                @RootParentID = Doc_ParentID,
                @OrigSort     = Doc_Sort,
                @OldDocStatus = Doc_Status
            FROM dbo.dk_Doc
            WHERE Doc_ID = @OriginalDocID;
            
            -- 2) if old file status is (Doc_Status = 1 -> pending)
            --    then → update Doc_Status = 4 (withdraw)
            --    then → update DocRecord_Action = 7 (withdraw)
            IF (@OldDocStatus = 1)
            BEGIN
                -- 2.1 Update trạng thái doc cũ
                UPDATE dbo.dk_Doc
                SET Doc_Status = 4
                WHERE Doc_ID = @OriginalDocID;
            
                -- 2.2 Update log gần nhất của doc cũ
                UPDATE R
                SET R.DocRecord_Action = 7
                FROM dbo.dk_DocRecord R
                WHERE R.DocRecord_ID = (
                    SELECT TOP 1 DocRecord_ID
                    FROM dbo.dk_DocRecord
                    WHERE DocRecord_DocID = @OriginalDocID
                    ORDER BY DocRecord_CreatedAt DESC
                );
            
                -- 2.3 Update iscurrent of olf file
                update dk_DocVersion
                set DocVersion_IsCurrent = 0
                where DocVersion_DocID = @OriginalDocID;
            
            END
            
            
            -- 2.1) if old file status is (Doc_Status = 2 -> was approved)
            --    then → update Doc_Status = 5 (reupload)
            IF (@OldDocStatus = 2)
            BEGIN
                -- 2.1 Update trạng thái doc cũ
                UPDATE dbo.dk_Doc
                SET Doc_Status = 5
                WHERE Doc_ID = @OriginalDocID;
            
                -- 2.3 Update iscurrent of olf file
                update dk_DocVersion
                set DocVersion_IsCurrent = 0
                where DocVersion_DocID = @OriginalDocID;
            
            END
            
            -- 3) Trường hợp hiếm: bản cũ chưa có sort hợp lệ
            IF ISNULL(@OrigSort, 0) = 0
            BEGIN
                SELECT @OrigSort = ISNULL(MAX(Doc_Sort), 0) + 1
                FROM dbo.dk_Doc WITH (UPDLOCK, HOLDLOCK);
            END
            
            -- 4) Insert tài liệu mới (luôn là current)
            INSERT INTO dbo.dk_Doc
            (
                Doc_MenuId,
                Doc_Title,
                Doc_FileName,
                Doc_Ext,
                Doc_Sort,
                Doc_Status,
                Doc_CreatedBy,
                Doc_CreatedAt,
                Doc_ParentID,
                Doc_isUpload,
                Doc_ID
            )
            VALUES
            (
                @Doc_MenuId,
                @Doc_Title,
                @Doc_FileName,
                @Doc_Ext,
                @OrigSort,
                1,                  -- file mới luôn là current
                @Doc_CreatedBy,
                GETDATE(),
                @RootParentID,
                0,
                @NewDocId           -- Sử dụng Doc_ID do người dùng nhập vào (lblFileID)
            );
            
            --SET @NewDocId = SCOPE_IDENTITY();
            
            -- 6) Insert version cho file mới
            INSERT INTO dbo.dk_DocVersion
            (
                DocVersion_DocID,
                DocVersion_VersionNo,
                DocVersion_Mime,
                DocVersion_SizeBytes,
                DocVersion_Hash,
                DocVersion_Content,
                DocVersion_IsCurrent,
                DocVersion_UploadedBy,
                DocVersion_UploadedAt
            )
            VALUES
            (
                @NewDocId,
                @NewVersionNo,
                @DocVersion_Mime,
                @DocVersion_SizeBytes,
                @DocVersion_Hash,
                @DocVersion_ContentBase64,
                1,
                @DocVersion_UploadedBy,
                GETDATE()
            );
            
            -- 7) Ghi log cho file mới (Action = 5)
            INSERT INTO dbo.dk_DocRecord
            (
                DocRecord_DocID,
                DocRecord_MenuId,
                DocRecord_FileName,
                DocRecord_Sort,
                DocRecord_CreatedAt,
                DocRecord_CreatedBy,
                DocRecord_Status,
                DocRecord_VersionNo,
                DocRecord_Action,
                DocRecord_GroupID
            )
            VALUES
            (
                @NewDocId,
                @Doc_MenuId,
                @Doc_FileName,
                @OrigSort,
                GETDATE(),
                @Doc_CreatedBy,
                0,
                @DocRecord_VersionNo,
                0,                  -- 新版本
                @RootParentID
            );
            
            COMMIT;
            --SELECT @NewDocId;
            SELECT @NewDocId AS ResultCode;

        ";

            // Thêm tham số cho kịch bản Update
            //d1.Paramet_cm.Add("@NewDocId", lblFileID.Text); // ID mới
            d1.Paramet_cm.Add("@NewDocId", newDocId);
            //d1.Paramet_cm.Add("@RootParentID", this.docIdToUpdate.ToString()); // ID của tài liệu cũ
            d1.Paramet_cm.Add("@OriginalDocID", this.docIdToUpdate.ToString()); // ID của tài liệu cũ
            d1.Paramet_cm.Add("@Doc_MenuId", menuId.ToString());
            d1.Paramet_cm.Add("@Doc_Title", title);
            d1.Paramet_cm.Add("@Doc_FileName", fileName);
            d1.Paramet_cm.Add("@Doc_Ext", ext);
            d1.Paramet_cm.Add("@Doc_CreatedBy", user);
            d1.Paramet_cm.Add("@NewVersionNo", newVersionString);
            d1.Paramet_cm.Add("@DocRecord_VersionNo", newVersionString);

        }


        // --- Các tham số chung cho cả hai kịch bản ---
        d1.Paramet_cm.Add("@DocVersion_Mime", mime);
        d1.Paramet_cm.Add("@DocVersion_SizeBytes", bytes.LongLength.ToString());
        d1.Paramet_cm.Add("@DocVersion_ContentBase64", base64);
        d1.Paramet_cm.Add("@DocVersion_UploadedBy", user);
        d1.Paramet_cm.Add("@DocVersion_Hash", fileHash); // ← THÊM DÒNG NÀY

        string newDocIdResult = d1.DataReaderUpdateAction_Parameter(sqlScript, d1.Paramet_cm, 1);
        newDocIdResult = (newDocIdResult ?? "").Trim();

        if (newDocIdResult == "-1")
        {
            string msg;
            switch (lang)
            {
                case "zh":
                    msg = "上傳失敗：文件代碼已存在";
                    break;
                case "vi":
                    msg = "Tải lên thất bại: Mã file đã tồn tại.";
                    break;
                default:
                    msg = "Upload failed: File code already exists.";
                    break;
            }

            tool.HtmEnd(msg, 2, "");
            return;
        }

        if (newDocIdResult == newDocId)
        {
            string msg;
            switch (lang)
            {
                case "zh":
                    msg = "上傳成功";
                    break;
                case "vi":
                    msg = "Tải lên thành công";
                    break;
                default:
                    msg = "Upload successful";
                    break;
            }
            tool.HtmEnd(msg, 2, "DocumentReview_list.aspx");
        }
        else
        {
            string msg;
            switch (lang)
            {
                case "zh":
                    msg = "上傳失敗";
                    break;
                case "vi":
                    msg = "Lỗi CSDL.";
                    break;
                default:
                    msg = "Upload failed";
                    break;
            }
            tool.HtmEnd(msg, 2, "");
        }

    }



    #region modal check upload on update mode

    // ✅ API - Check mark time when user access page to update (limit time is 10 min) -> after 9 min will inform for user confirm
    [WebMethod]
    public static string CheckUpload(string docid)
    {
        try
        {
            // lấy ra flag và mark hiện tại
            DB_Action db = new DB_Action();
            string sql = "SELECT TOP 1 Doc_isUploadAt FROM dk_Doc WHERE Doc_ID = @DocID";
            db.Paramet_cm.Clear();
            db.Paramet_cm.Add("@DocID", docid);
            SqlDataReader rd = db.DataReaderDB_parameters(sql, db.Paramet_cm);
            if (rd != null)
            {
                return rd.Read() && rd["Doc_isUploadAt"] != DBNull.Value
                    ? Convert.ToDateTime(rd["Doc_isUploadAt"]).ToString("yyyy-MM-dd HH:mm:ss")
                    : "notfound";
            }
        }
        catch (Exception ex)
        {
            // Log lỗi nếu cần
            return "error" + ex.Message;
        }
        return "notfound";
    }


    // ✅ API - If user click continue upload after 10 min, system will update mark time to now + 10 min (extend time for user to upload)
    [WebMethod]
    public static void ContinueUpload(string docid)
    {
        try
        {
            DB_Action db = new DB_Action();
            string sql = @"
                UPDATE dk_Doc
                SET Doc_isUploadAt = GETDATE()
                WHERE Doc_ID = @DocID;
            ";
            db.Paramet_cm.Clear();
            db.Paramet_cm.Add("@DocID", docid);
            db.DataReaderUpdateAction_Parameter(sql, db.Paramet_cm, 3);
            
        }
        catch (Exception ex)
        {
            // Log lỗi nếu cần
            throw new Exception("Error: " + ex.Message);
        }
        
    }

    #endregion




}