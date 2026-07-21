<%@ WebHandler Language="C#" Class="DocumentContent" %>

using System;
using System.Web;
using System.Data.SqlClient;

public class DocumentContent : IHttpHandler
{
    public void ProcessRequest(HttpContext context)
    {
        context.Response.Buffer = true;
        context.Response.Clear();
        context.Response.Cache.SetCacheability(HttpCacheability.NoCache);

        var vid = context.Request["vid"];   // DocVersion_ID
        var id  = context.Request["id"];    // Doc_ID (optional)

        if (string.IsNullOrEmpty(vid) && string.IsNullOrEmpty(id))
        {
            context.Response.StatusCode = 400;
            context.Response.Write("Missing id/vid");
            return;
        }

        DB_Action d1 = new DB_Action();
        if (!string.IsNullOrEmpty(vid))
        {
            d1.SQL_command = @"
SELECT TOP 1 d.Doc_FileName, d.Doc_Ext, v.DocVersion_Content
FROM dk_DocVersion v
JOIN dk_Doc d ON d.Doc_ID = v.DocVersion_DocID
WHERE v.DocVersion_ID = @vid";
            d1.Paramet_cm.Add("@vid", vid);
        }
        else
        {
            d1.SQL_command = @"
SELECT TOP 1 d.Doc_FileName, d.Doc_Ext, v.DocVersion_Content
FROM dk_Doc d
JOIN dk_DocVersion v ON v.DocVersion_DocID = d.Doc_ID AND v.DocVersion_IsCurrent = 1
WHERE d.Doc_ID = @id";
            d1.Paramet_cm.Add("@id", id);
        }

        try
        {
            var dr = d1.DataReaderDB_parameters(d1.SQL_command, d1.Paramet_cm);
            if (!dr.Read())
            {
                d1.DataReader_Dispose();
                context.Response.StatusCode = 404;
                context.Response.Write("Not found");
                return;
            }

            string fileName = Convert.ToString(dr["Doc_FileName"] ?? "file");
            string ext      = Convert.ToString(dr["Doc_Ext"] ?? "").ToLowerInvariant();
            if (!ext.StartsWith(".")) ext = "." + ext;

            //byte[] bytes = dr["DocVersion_Content"] as byte[];
                string base64 = dr["DocVersion_Content"].ToString();
                byte[] bytes = Convert.FromBase64String(base64);

            d1.DataReader_Dispose();

            if (bytes == null || bytes.Length == 0)
            {
                context.Response.StatusCode = 204; // no content
                return;
            }

            // MIME theo đuôi
            string mime = "application/octet-stream";
            switch (ext)
            {
                case ".pdf":  mime = "application/pdf"; break;
                case ".docx": mime = "application/vnd.openxmlformats-officedocument.wordprocessingml.document"; break;
                case ".xlsx": mime = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet"; break;
                case ".doc":  mime = "application/msword"; break;
                case ".xls":  mime = "application/vnd.ms-excel"; break;
            }

            context.Response.ContentType = mime;
            context.Response.AddHeader("Content-Length", bytes.Length.ToString());
            // inline để iframe/fetch dùng được
            context.Response.AddHeader("Content-Disposition", $"inline; filename=\"{fileName}\"");
            context.Response.BinaryWrite(bytes);
            context.Response.Flush();
            context.ApplicationInstance.CompleteRequest();
        }
        catch (Exception ex)
        {
            context.Response.StatusCode = 500;
            context.Response.Write("Error: " + ex.Message);
        }
    }

    public bool IsReusable => false;
}
