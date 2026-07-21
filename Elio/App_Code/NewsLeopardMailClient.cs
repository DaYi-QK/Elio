using System;
using System.Collections.Generic;
using System.Configuration;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Web.Script.Serialization;

public class NewsLeopardMailClient
{
    private readonly string _apiUrl;
    private readonly string _apiKey;
    private readonly string _apiSecret;
    private readonly string _fromMail;
    private readonly string _fromName;

    public NewsLeopardMailClient()
    {
        _apiUrl = ConfigurationManager.AppSettings["NewsLeopard.ApiUrl"];
        _apiKey = ConfigurationManager.AppSettings["NewsLeopard.ApiKey"];
        _apiSecret = ConfigurationManager.AppSettings["NewsLeopard.ApiSecret"];
        _fromMail = ConfigurationManager.AppSettings["NewsLeopard.FromMail"];
        _fromName = ConfigurationManager.AppSettings["NewsLeopard.FromName"];
    }

    public void Send(
        List<string> toEmails,
        string subject,
        string htmlBody)
    {
        if (toEmails == null || toEmails.Count == 0)
            throw new Exception("NewsLeopard: ToEmails is empty.");

        var payload = new
        {
            apiKey = _apiKey,
            apiSecret = _apiSecret,
            from = new
            {
                email = _fromMail,
                name = _fromName
            },
            to = toEmails,
            subject = subject,
            html = htmlBody
        };

        var json = new JavaScriptSerializer().Serialize(payload);

        using (var client = new HttpClient())
        {
            client.Timeout = TimeSpan.FromSeconds(15);
            client.DefaultRequestHeaders.Accept.Add(
                new MediaTypeWithQualityHeaderValue("application/json"));

            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var resp = client.PostAsync(_apiUrl, content).Result;

            if (!resp.IsSuccessStatusCode)
            {
                var err = resp.Content.ReadAsStringAsync().Result;
                throw new Exception("NewsLeopard send failed: " + err);
            }
        }
    }
}
