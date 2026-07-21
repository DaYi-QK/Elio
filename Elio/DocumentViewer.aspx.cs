using Org.BouncyCastle.Asn1.Ocsp;
using PdfSharp.Drawing;
using PdfSharp.Pdf;
using PdfSharp.Pdf.IO;
using System;
using System.Activities.Expressions;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class DocumentViewer : System.Web.UI.Page
{
    string af_Account = ""; // varable to get account from cookie to use in log action

    private readonly static string logo = ConfigurationManager.AppSettings["Company:Logo"] ?? "";


    protected void Page_Load(object sender, EventArgs e)
    {
        GetAccountFromCookie();


        if (!IsPostBack)
        {
            // 1. Check query string to get DocId
            string docId = Request.QueryString["DocId"];
            if (!string.IsNullOrEmpty(docId))
            {
                SaveLogView(docId,af_Account); // save log "view" action with docId and account when user access the page

                lblFileID.Text = docId; // assign docId to a label
                LoadFileName(docId);    // load file name to display
            }

        }
    }

    /// <summary>
    /// Hàm đọc cookie để lấy tài khoản người dùng đã đăng nhập.
    /// Get account from cookie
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
            // if cookie is missing or expired, redirect to login page
            Response.Redirect("login.aspx");
        }
    }

    #region Load data

    // lấy tên file để hiển thị (dựa theo docid truyền vào)
    // Get file name to display (based on the docid passed in)
    private void LoadFileName(string docid)
    {
        string lang = Request.Cookies["lang"]?.Value ?? "en";

        if (string.IsNullOrEmpty(docid))
        {
            string nofilename;
            switch (lang)
            {
                case "zh":
                    nofilename = "文件未確定。";
                    break;
                case "vi":
                    nofilename = "Không xác định tài liệu.";
                    break;
                default:
                    nofilename = "Document not identified.";
                    break;
            }
            lbFileName.Text = nofilename;
            return;
        }
        try
        {
            DB_Action db = new DB_Action();
            db.SQL_command = "SELECT Doc_FileName FROM dk_Doc WHERE Doc_ID = @DocID";
            db.Paramet_cm.Clear();
            db.Paramet_cm.Add("@DocID", docid.Trim());
            db.DB_dr = db.DataReaderDB_parameters(db.SQL_command, db.Paramet_cm);
            if (db.DB_dr.Read())
            {
                lbFileName.Text = db.DB_dr["Doc_FileName"].ToString();
            }
            else
            {
                string nofilename;
                switch (lang)
                {
                    case "zh":
                        nofilename = "找不到該文件。";
                        break;
                    case "vi":
                        nofilename = "Không tìm thấy tài liệu.";
                        break;
                    default:
                        nofilename = "No documents found.";
                        break;
                }
                lbFileName.Text = nofilename;
            }
            db.DataReader_Dispose();
        }
        catch (Exception ex)
        {
            lbFileName.Text = "undefined";
            content.InnerText = "Lỗi khi tải tài liệu: " + ex.Message;
        }

    }


    // Reuse hoàn toàn từ Manual_list.aspx.cs
    public class FileDownloadResult
    {
        public bool HasPermission { get; set; }
        public string ErrorMessage { get; set; }
        public string FileName { get; set; }
        public string MimeType { get; set; }
        public string FileContentBase64 { get; set; }
    }

    [WebMethod]
    public static FileDownloadResult GetFileForView(string docId)
    {
        try
        {
            if (string.IsNullOrEmpty(docId))
                return new FileDownloadResult { HasPermission = false, ErrorMessage = "DocId invalid." };

            byte[] fileBytes = null;
            string fileName = string.Empty;
            string mimeType = string.Empty;

            DB_Action db = new DB_Action();
            db.SQL_command = @"
                SELECT v.DocVersion_Content, d.Doc_FileName, v.DocVersion_Mime
                FROM dk_DocVersion v
                JOIN dk_Doc d ON v.DocVersion_DocID = d.Doc_ID
                WHERE v.DocVersion_DocID = @DocID";
            //WHERE v.DocVersion_DocID = @DocID AND v.DocVersion_IsCurrent = 1";

            db.Paramet_cm.Clear();
            db.Paramet_cm.Add("@DocID", docId);
            db.DB_dr = db.DataReaderDB_parameters(db.SQL_command, db.Paramet_cm);

            if (db.DB_dr.Read())
            {
                string base64 = db.DB_dr["DocVersion_Content"] as string;
                if (!string.IsNullOrWhiteSpace(base64))
                {
                    // Xử lý prefix nếu có: "data:...;base64,..."
                    int commaIndex = base64.IndexOf(',');
                    if (commaIndex >= 0 && base64.Substring(0, commaIndex).Contains("base64"))
                        base64 = base64.Substring(commaIndex + 1);

                    base64 = base64.Trim();
                    try { fileBytes = Convert.FromBase64String(base64); }
                    catch (FormatException) { fileBytes = null; }
                }
                fileName = db.DB_dr["Doc_FileName"].ToString();
                mimeType = db.DB_dr["DocVersion_Mime"].ToString();
            }
            db.DataReader_Dispose();

            if (fileBytes == null)
                return new FileDownloadResult { HasPermission = false, ErrorMessage = "Not found content of file." };

            // ✅ Convert Word to PDF
            if (IsWordDocument(fileName, mimeType))
            {
                try
                {
                    fileBytes = ConvertDocxToPdf(fileBytes);
                    fileName = Path.GetFileNameWithoutExtension(fileName) + ".pdf";
                    mimeType = "application/pdf";
                }
                catch (Exception exConvert)
                {
                    return new FileDownloadResult
                    {
                        HasPermission = false,
                        ErrorMessage = "Can not convert file to PDF: " + exConvert.Message
                    };
                }
            }


            // watermark
            bool isPdf =(!string.IsNullOrEmpty(mimeType) && mimeType.ToLower().Contains("pdf"))
                            || (!string.IsNullOrEmpty(fileName) && fileName.ToLower().EndsWith(".pdf"));

            //string logoPath = HttpContext.Current.Server.MapPath("~/images/ceasar.png");
            string logoPath = HttpContext.Current.Server.MapPath("~/images/" + logo);


            // logo
            if (!File.Exists(logoPath))
            {
                return new FileDownloadResult
                {
                    HasPermission = false,
                    ErrorMessage = "Logo not found: " + logoPath
                };
            }

            // text
            if (isPdf)
            {
                //string watermarkText =
                //    "PREVIEW ONLY\n" +
                //    "User: " + HttpContext.Current.Session["UserID"] + "\n" +
                //    DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                string watermarkText =
                        "PREVIEW ONLY\n" +
                        "CAESAR\n";

                //"User: " + HttpContext.Current.Session["UserID"] + "\n" +
                //DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

                fileBytes = AddPdfWatermark(fileBytes, watermarkText, logoPath);
            }


            return new FileDownloadResult
            {
                HasPermission = true,
                FileName = fileName,
                MimeType = mimeType,
                FileContentBase64 = Convert.ToBase64String(fileBytes)
            };
        }
        catch (Exception ex)
        {
            return new FileDownloadResult { HasPermission = false, ErrorMessage = "SERVER ERROR: " + ex.ToString() };
        }
    }

    #endregion


    // Xử lý lưu account xem || Save record when user view document, action = 5 (view)
    private void SaveLogView(string docId, string account)
    {
        try
        {
            DB_Action db1 = new DB_Action();
            db1.SQL_command = @"SELECT d.Doc_ID, d.Doc_MenuId, d.Doc_FileName, d.Doc_Sort, d.Doc_Status, v.DocVersion_VersionNo 
                FROM dk_DocVersion v           
                JOIN dk_Doc d ON v.DocVersion_DocID = d.Doc_ID   
                WHERE v.DocVersion_DocID = @DocID
                ";      
            db1.Paramet_cm.Clear();
            db1.Paramet_cm.Add("@DocID", docId);
            db1.DB_dr = db1.DataReaderDB_parameters(db1.SQL_command, db1.Paramet_cm);
            if (db1.DB_dr.Read())
            {
                string versionNo = db1.DB_dr["DocVersion_VersionNo"].ToString();
                string menuid    = db1.DB_dr["Doc_MenuId"].ToString();
                string sort      = db1.DB_dr["Doc_Sort"].ToString();
                string createby  = af_Account;
                string status    = db1.DB_dr["Doc_Status"].ToString();
                string docid     = db1.DB_dr["Doc_ID"].ToString();
                string filename  = db1.DB_dr["Doc_FileName"].ToString();

                // lấy parentid theo docid  || Get parentid by docid to log action with groupid = parentid
                string parentid = "";
                DB_Action d1 = new DB_Action();
                d1.SQL_command = @"SELECT Doc_ParentID FROM dk_Doc WHERE Doc_ID = @docid";
                d1.Paramet_cm.Clear();
                d1.Paramet_cm.Add("@docid", docId);
                SqlDataReader rd = d1.DataReaderDB_parameters(d1.SQL_command, d1.Paramet_cm);
                while (rd.Read())
                {
                    parentid = rd["Doc_ParentID"] == DBNull.Value ? "" : rd["Doc_ParentID"].ToString();
                }

                // ** insert to record **
                string logTable = "dk_DocRecord";
                string sql = $@"
            INSERT INTO {logTable} 
                (DocRecord_DocID, DocRecord_MenuId, DocRecord_FileName, DocRecord_Sort, DocRecord_CreatedAt,DocRecord_CreatedBy,DocRecord_Status,DocRecord_VersionNo,DocRecord_Action, DocRecord_GroupID)
            VALUES 
                (@DocRecord_DocID, @DocRecord_MenuId, @DocRecord_FileName, @DocRecord_Sort, GETDATE() ,@DocRecord_CreatedBy,@DocRecord_Status,@DocRecord_VersionNo,@DocRecord_Action, @DocRecord_GroupID);
        ";

                DB_Action db = new DB_Action();
                db.SQL_command = sql;
                db.Paramet_cm.Clear();
                db.Paramet_cm.Add("@DocRecord_DocID", docId);
                db.Paramet_cm.Add("@DocRecord_MenuId", menuid);
                db.Paramet_cm.Add("@DocRecord_FileName", filename);
                db.Paramet_cm.Add("@DocRecord_Sort", sort);
                db.Paramet_cm.Add("@DocRecord_CreatedBy", createby);
                db.Paramet_cm.Add("@DocRecord_Status", status);
                db.Paramet_cm.Add("@DocRecord_VersionNo", versionNo);
                db.Paramet_cm.Add("@DocRecord_Action", "5"); // 5: view
                db.Paramet_cm.Add("@DocRecord_GroupID", parentid); // truyền parenid thay vì docid

                db.DataReaderUpdateAction_Parameter(db.SQL_command, db.Paramet_cm, 1);

            }
            db1.DataReader_Dispose();
        }
        catch (Exception ex)
        {
            // Log lỗi nếu cần thiết
            throw new Exception("Error saving log view: " + ex.Message);
        }
    }



    #region Watermark

    // Hàm thêm watermark - Chỉ sử dụng cho PDF
    // Function to add watermark - Only for PDF
    private static byte[] AddPdfWatermark(byte[] inputPdfBytes, string watermarkText, string logoPath)
    {
        using (MemoryStream inputStream = new MemoryStream(inputPdfBytes))
        {
            PdfDocument document = PdfReader.Open(inputStream, PdfDocumentOpenMode.Modify);

            foreach (PdfPage page in document.Pages)
            {
                XGraphics gfx = XGraphics.FromPdfPage(page, XGraphicsPdfPageOptions.Append);

                double pageWidth = page.Width.Point;
                double pageHeight = page.Height.Point;
                double centerX = pageWidth / 2;
                double centerY = pageHeight / 2;

                // =========================
                // 1. Vẽ logo trước || Watermark logo first
                // =========================
                if (!string.IsNullOrEmpty(logoPath) && File.Exists(logoPath))
                {
                    string transparentLogoPath = CreateTransparentLogo(logoPath, 0.30f); // giảm: mờ; tăng: rõ; vd: 0.15f: mờ hơn

                    using (XImage logo = XImage.FromFile(transparentLogoPath))
                    {
                        double logoWidth = 50;
                        double logoHeight = logo.PixelHeight * logoWidth / logo.PixelWidth;

                        // x là chiều ngang
                        // y là chiều dọc
                        // chỉnh góc phải trên thì dùng: x = pageWidth - logoWidth - 30;
                        // chỉnh góc trái dưới thì dùng: y = pageHeight - logoHeight - 30;

                        // logo góc trái trên - Logo in the top-left corner
                        //double logoX = 30;
                        //double logoY = 30;

                        // logo chính giữa - Logo in the center of the page
                        //double logoX = (pageWidth - logoWidth) / 2; // + thêm vào để hiện tùy ý
                        //double logoY = (pageHeight - logoHeight) / 2; // vd: + 100

                        // logo góc phải dưới - Logo in the bottom right corner - > vị trí hiện lolo
                        double logoX = pageWidth - logoWidth - 30;
                        double logoY = pageHeight - logoHeight - 30;

                        // Xử lý xoay logo theo tâm của logo
                        double logoCenterX = logoX + logoWidth / 2;
                        double logoCenterY = logoY + logoHeight / 2;

                        XGraphicsState logoState = gfx.Save();

                        gfx.TranslateTransform(logoCenterX, logoCenterY);
                        gfx.RotateTransform(0); // chỉnh độ nghiêng của logo nếu muốn, vd: 45
                        gfx.TranslateTransform(-logoCenterX, -logoCenterY);

                        gfx.DrawImage(logo, logoX, logoY, logoWidth, logoHeight);

                        gfx.Restore(logoState); // khôi phục trạng thái ban đầu sau khi vẽ logo

                    }

                    if (File.Exists(transparentLogoPath))
                    {
                        File.Delete(transparentLogoPath);
                    }
                }

                // =========================
                // 2. Vẽ chữ watermark xoay ngang - dọc || Draw watermark text diagonal
                // =========================
                XGraphicsState state = gfx.Save();

                gfx.TranslateTransform(centerX, centerY);
                gfx.RotateTransform(-45); // chỉnh độ nghiêng của chữ

                XFont font = new XFont("Arial", 40, XFontStyle.Bold); // chỉnh font chữ và size
                XBrush brush = new XSolidBrush(XColor.FromArgb(60, 255, 0, 0)); // chỉnh màu chữ

                // -- 1. Nếu chỉ muốn hiện 1 dòng - just one line
                //gfx.DrawString(
                //    watermarkText,
                //    font,
                //    brush,
                //    new XRect(-centerX, -50, page.Width.Point, 100),
                //    XStringFormats.Center
                //);

                // -- 2. Nếu muốn hiện nhiều dòng - if want to show multiple lines
                string[] lines = watermarkText.Split('\n');
                double lineHeight = font.GetHeight();
                double startY = -(lines.Length * lineHeight) / 2;

                for (int i = 0; i < lines.Length; i++)
                {
                    gfx.DrawString(
                        lines[i],
                        font,
                        brush,
                        new XRect(-centerX, startY + (i * lineHeight), pageWidth, lineHeight),
                        XStringFormats.Center
                    );
                }

                gfx.Restore(state);
                gfx.Dispose();
            }

            using (MemoryStream outputStream = new MemoryStream())
            {
                document.Save(outputStream, false);
                document.Close();
                return outputStream.ToArray();
            }
        }
    }

    // Hàm phụ để làm mờ ảnh (Watermark)
    // Helper function to create a transparent version of the logo for watermarking
    private static string CreateTransparentLogo(string logoPath, float opacity)
    {
        string tempPath = Path.Combine(
            Path.GetTempPath(),
            "wm_logo_" + Guid.NewGuid().ToString("N") + ".png"
        );

        using (Bitmap original = new Bitmap(logoPath))
        using (Bitmap transparent = new Bitmap(original.Width, original.Height))
        using (Graphics g = Graphics.FromImage(transparent))
        {
            ColorMatrix matrix = new ColorMatrix();
            matrix.Matrix33 = opacity; // 0.1 ~ 1.0

            ImageAttributes attributes = new ImageAttributes();
            attributes.SetColorMatrix(matrix, ColorMatrixFlag.Default, ColorAdjustType.Bitmap);

            g.DrawImage(
                original,
                new Rectangle(0, 0, original.Width, original.Height),
                0,
                0,
                original.Width,
                original.Height,
                GraphicsUnit.Pixel,
                attributes
            );

            transparent.Save(tempPath, ImageFormat.Png);
        }

        return tempPath;
    }

    #endregion


    #region Convert to PDF

    // hàm convert file thành pdf trước khi render ra view
    // function to convert file to pdf before rendering to view
    private static byte[] ConvertDocxToPdf(byte[] inputBytes)
    {
        using (MemoryStream inputStream = new MemoryStream(inputBytes))
        using (MemoryStream outputStream = new MemoryStream())
        {
            Spire.Doc.Document doc = new Spire.Doc.Document();
            doc.LoadFromStream(inputStream, Spire.Doc.FileFormat.Docx);
            doc.SaveToStream(outputStream, Spire.Doc.FileFormat.PDF);
            return outputStream.ToArray();
        }
    }

    // check xem có phải file word ko
    // check if it's a word file by extension or mime type
    private static bool IsWordDocument(string fileName, string mimeType)
    {
        if (!string.IsNullOrEmpty(fileName))
        {
            string ext = Path.GetExtension(fileName).ToLower();
            if (ext == ".doc" || ext == ".docx") return true;
        }
        if (!string.IsNullOrEmpty(mimeType))
        {
            if (mimeType.ToLower().Contains("word") ||
                mimeType.ToLower().Contains("officedocument.wordprocessingml"))
                return true;
        }
        return false;
    }

    #endregion





}