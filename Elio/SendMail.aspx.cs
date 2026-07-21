using DocumentFormat.OpenXml.Wordprocessing;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IdentityModel.Protocols.WSTrust;
using System.Linq;
using System.Net.Mail;
using System.Net.Mime;
using System.Threading;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class SendMail : System.Web.UI.Page
{
    static tool tool = new tool();

    protected void Page_Load(object sender, EventArgs e)
    {

    }

    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        var req = new EmailReq
        {
            To = txtEmail.Text,
            ToName = "ADMIN",
            //Subject = "Cập nhật trạng thái Đặt lịch #" + txtID.Value,
            Subject = "Test send email",

            SendMode = "bcc",

        };

        SendConfirmEmailCore(req);

        txtEmail.Text = "";
    }



    // THIS FUNCTION HANDLES THE ACTUAL SENDING EMAIL PROCESS
    private static void SendConfirmEmailCore(EmailReq p)
    {

        System.Net.ServicePointManager.SecurityProtocol =
            System.Net.SecurityProtocolType.Tls12;

        string html = "Test send mail by smtp";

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
            mailService.Send2(tos, ccs, bccs, p.Subject, html);
            tool.HtmEnd("電子郵件已成功寄出。.", 1,"");
        }
        finally
        {
            //if (File.Exists(qrTempPath))
            //    File.Delete(qrTempPath);
        }
    }

}