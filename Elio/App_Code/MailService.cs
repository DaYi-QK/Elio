using System;
using System.Collections.Generic;
using System.Configuration;
using System.Net;
using System.Net.Mail;
using System.Text;

using System.Net.Mime;

public class MailService
{
    private readonly string _smtpHost;
    private readonly int _smtpPort;
    private readonly string _smtpUser;
    private readonly string _smtpPassword;
    private readonly bool _enableSsl;
    private readonly string _fromMail;
    private readonly string _fromName;

    public MailService()
    {
        _smtpHost = ConfigurationManager.AppSettings["SmtpHost"];
        _smtpPort = int.Parse(ConfigurationManager.AppSettings["SmtpPort"] ?? "25");
        _smtpUser = ConfigurationManager.AppSettings["SmtpUser"];
        _smtpPassword = ConfigurationManager.AppSettings["SmtpPassword"];
        _enableSsl = (ConfigurationManager.AppSettings["SmtpEnableSsl"] ?? "false") == "true";
        _fromMail = ConfigurationManager.AppSettings["MailFrom"];
        _fromName = ConfigurationManager.AppSettings["MailFromName"];
    }

    public void Send(
        List<MailAddress> to,
        List<MailAddress> cc,
        List<MailAddress> bcc,
        string subject,
        string htmlBody,
        List<LinkedResource> inlineResources)
    {
        using (var smtp = new SmtpClient(_smtpHost, _smtpPort))
        {
            smtp.EnableSsl = _enableSsl;
            smtp.Credentials = new NetworkCredential(_smtpUser, _smtpPassword);

            using (var msg = new MailMessage())
            {
                msg.From = new MailAddress(_fromMail, _fromName, Encoding.UTF8);
                msg.Subject = subject;
                msg.SubjectEncoding = Encoding.UTF8;

                foreach (var x in to) msg.To.Add(x);
                foreach (var x in cc) msg.CC.Add(x);
                foreach (var x in bcc) msg.Bcc.Add(x);

                var htmlView = AlternateView.CreateAlternateViewFromString(
                    htmlBody,
                    Encoding.UTF8,
                    MediaTypeNames.Text.Html
                );

                if (inlineResources != null)
                {
                    foreach (var r in inlineResources)
                        htmlView.LinkedResources.Add(r);
                }

                msg.AlternateViews.Add(htmlView);

                smtp.Send(msg);
            }
        }
    }

    public void Send2(
        List<MailAddress> to,
        List<MailAddress> cc,
        List<MailAddress> bcc,
        string subject,
        string htmlBody)
    {
        using (var smtp = new SmtpClient(_smtpHost, _smtpPort))
        {
            smtp.EnableSsl = _enableSsl;
            smtp.Credentials = new NetworkCredential(_smtpUser, _smtpPassword);

            using (var msg = new MailMessage())
            {
                msg.From = new MailAddress(_fromMail, _fromName, Encoding.UTF8);
                msg.Subject = subject;
                msg.SubjectEncoding = Encoding.UTF8;

                foreach (var x in to) msg.To.Add(x);
                foreach (var x in cc) msg.CC.Add(x);
                foreach (var x in bcc) msg.Bcc.Add(x);

                var htmlView = AlternateView.CreateAlternateViewFromString(
                    htmlBody,
                    Encoding.UTF8,
                    MediaTypeNames.Text.Html
                );

                msg.AlternateViews.Add(htmlView);

                smtp.Send(msg);
            }
        }
    }

}
