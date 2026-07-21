<%@ WebHandler Language="C#" Class="qrcode" %>
using System;
using System.Web;
using QRCoder;

public class qrcode : IHttpHandler
{
    public void ProcessRequest(HttpContext context)
    {
        context.Response.TrySkipIisCustomErrors = true;
        try
        {
            string text = (context.Request["t"] ?? "").Trim();
            if (string.IsNullOrEmpty(text)) text = "QR demo - provide ?t=...";
            int size; if (!int.TryParse(context.Request["s"], out size) || size < 100 || size > 1000) size = 256;

            using (var gen = new QRCodeGenerator())
            {
                var data = gen.CreateQrCode(text, QRCodeGenerator.ECCLevel.M);
                var png  = new PngByteQRCode(data);

                int modules = data.ModuleMatrix.Count;
                int margin  = 2;
                int ppm     = Math.Max(1, size / (modules + margin * 2));

                byte[] bytes = png.GetGraphic(ppm);
                context.Response.ContentType = "image/png";
                context.Response.Cache.SetCacheability(HttpCacheability.NoCache);
                context.Response.BinaryWrite(bytes);
            }
        }
        catch (Exception ex)
        {
            context.Response.StatusCode = 500;
            context.Response.ContentType = "text/plain; charset=utf-8";
            context.Response.Write("qrcode error: " + ex.Message);
        }
    }
    public bool IsReusable { get { return true; } }
}
