using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Security;
using System.Net;
using System.Security.Cryptography.X509Certificates;
using System.Web;


    /// <summary>
    /// F_httpPost 的摘要描述
    /// </summary>
    public class F_httpPost
    {
        /// <summary>
        /// 解決SSL憑證問題
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="certificate"></param>
        /// <param name="chain"></param>
        /// <param name="errors"></param>
        /// <returns></returns>
        private bool CheckValidationResult(object sender, X509Certificate certificate, X509Chain chain, SslPolicyErrors errors)
        {
            return true;
        }


        /// <summary>
        /// HttpPost
        /// </summary>
        /// <param name="url">網址</param>
        /// <param name="ContentType">型態</param>
        /// <param name="Authorization">授權</param>
        /// <param name="post_paramtrs">參數</param>
        /// <param name="http_Method">動作(POST、GET、PUT、DELETE)等等</param>
        /// <param name="http_code">狀態碼</param>
        public string get_RemoteDataHttpStatus(string url, string ContentType, string Authorization, string post_paramtrs, string http_Method, string http_code = "200")
        {
            string result = "";


            if (url.StartsWith("https", StringComparison.OrdinalIgnoreCase))
            {
                ServicePointManager.ServerCertificateValidationCallback = CheckValidationResult;
                // ServicePointManager.SecurityProtocol = System.Net.ServicePointManager.SecurityProtocol Or SecurityProtocolType.Tls11 Or SecurityProtocolType.Tls12
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Ssl3 | SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;
            }
            // ServicePointManager.SecurityProtocol = SecurityProtocolType.Ssl3 Or SecurityProtocolType.Tls Or SecurityProtocolType.Tls11 Or SecurityProtocolType.Tls12

            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(new Uri(url));


            request.Method = http_Method;
            request.UserAgent = "Mozilla/5.0 (Windows NT 6.1; rv:33.0) Gecko/20100101 Firefox/33.0";
            request.Accept = "*/*";
            request.ContentType = ContentType;

            if (Authorization != "")
                request.Headers.Add("Authorization", Authorization);



            switch (http_Method)
            {
                case "POST":
                    {
                        byte[] bs = System.Text.Encoding.UTF8.GetBytes(post_paramtrs);
                        request.ContentLength = bs.Length;
                        request.GetRequestStream().Write(bs, 0, bs.Length);
                        break;
                    }

                case "GET":
                    {
                        break;
                    }

                case "PUT":
                    {
                        break;
                    }

                case "DELETE":
                    {
                        break;
                    }

                default:
                    {
                        break;
                    }
            }



            int Status = 0;
            string wRespStatusCode = ""; // '狀態碼
            HttpWebResponse responseA = null/* TODO Change to default(_) if this is not a reference type */;

            try
            {
                responseA = (HttpWebResponse)request.GetResponse();

                Status = (int)responseA.StatusCode;
            }
            catch (WebException ex)
            {
                responseA = (HttpWebResponse)ex.Response;
                Status = (int)responseA.StatusCode;
            }

            if (responseA != null)
            {
                StreamReader sr = new StreamReader(responseA.GetResponseStream(), System.Text.Encoding.UTF8);
                result = sr.ReadToEnd();
            }

            if (Status == 200)
            {
            }
            else
            {
                result = Status.ToString();
            }


            return result;
        }

    }
