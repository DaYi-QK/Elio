using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Configuration;


    public class tool
    {
        public string vbCrLf = "\r\n";

        // ===============================================
        // ################ 輸出訊息視窗與轉頁 ###########
        // ===============================================

        public void HtmEnd(string info, int isback, string dir)
        {
            // info:訊息
            // isback:轉頁 1:回上一頁 2:自定頁面 3:回首頁
            if (info != "")
            {
                HttpContext.Current.Response.Write("<script language=\"javascript\">alert('" + info + "');</script><noscript>抱歉您的瀏覽器不支援Javascript或VBscript，請使用IE6.0或Netscape7.1以上瀏覽~請按ALT+F4離開視窗</noscript>");


                switch (isback)
                {
                    case 1:
                        {
                            HttpContext.Current.Response.Write("<script language=\"javascript\">history.back();</script><noscript>抱歉您的瀏覽器不支援Javascript或VBscript，請使用IE6.0或Netscape7.1以上瀏覽~請按ALT+F4離開視窗</noscript>");
                            break;
                        }

                    case 2:
                        {
                            HttpContext.Current.Response.Write("<script language=\"javascript\">location.href='" + dir + "';</script><noscript>抱歉您的瀏覽器不支援Javascript或VBscript，請使用IE6.0或Netscape7.1以上瀏覽~請按ALT+F4離開視窗</noscript>");
                            break;
                        }

                    case 3:
                        {
                            HttpContext.Current.Response.Write("<SCRIPT Language=javaScript>window.open (../manager.asp,_top)</script><noscript>抱歉您的瀏覽器不支援Javascript或VBscript，請使用IE6.0或Netscape7.1以上瀏覽~請按ALT+F4離開視窗</noscript>");
                            break;
                        }
                }
            }


            HttpContext.Current.Response.End();
        }



        // ===============================================
        // ###### 從資料庫撈出資料時要過濾掉HTML碼 #######
        // ===============================================
        public string showinjection(string str, int html, int br) // 字串,過濾HTML,斷行
        {
            if (Convert.IsDBNull(str) || str != null || str == "")
            {
                str = "";
                return str;
            }



            str = System.Text.RegularExpressions.Regex.Replace(str, @"(<script){1,}[^<>]*>[^\0]*(<\/script>){1,}", "");
            str = System.Text.RegularExpressions.Regex.Replace(str, @"(<iframe){1,}[^<>]*>[^\0]*(<\/iframe>){1,}", "");
            str = System.Text.RegularExpressions.Regex.Replace(str, "<object.*?/object>", "");



            if (html == 1)
            {
                str = System.Text.RegularExpressions.Regex.Replace(str, @"(<[a-zA-Z].*?>)|(<[\/][a-zA-Z].*?>)", "");
                str = str.Replace("<", "<");
                str = str.Replace(">", ">");
            }
            string browser;

            browser = HttpContext.Current.Request.ServerVariables["HTTP_USER_AGENT"].ToLower(); //LCase:將字串轉換為小寫
                                                                                                //Request.ServerVariables("HTTP_USER_AGENT") :判斷用戶端使用的瀏覽器的相關資訊
                                                                                                //http://support.microsoft.com/kb/272413/zh-tw


            if (br == 1)
            {
                if (browser.IndexOf("msie", 0) != -1)
                    str = str.Replace(vbCrLf, "<br />");
                else
                    str = str.Replace(vbCrLf, "<br />");
            }
            //else
            //{
            //    str = str;
            //}



            return str;
        }




        // ===============================================
        // ################ REQUEST過濾 ##################
        // ===============================================
        public string injection(string str, string names, int types, string flen, int nlen, int html, int alert)
        {
            // 資料,      名稱,         型態,      判斷長度,   長度,   過濾HTML(0:關閉 1:開啟 2:過濾非英語繁中),警告方式(0:轉頁 1:警告回上一頁)
            // injection(Request("plan_id"), "", 1, "", "", 1, 1)
            // ※空值要另外做判斷
            str = str.Trim();



            // injection = True
            string msg = null;
            bool sInjection;

            if (flen == "" && nlen == 0)
            {
                if (Convert.IsDBNull(str) || str != null || str == "")
                {
                    return str;

                }
            }

            sInjection = true;

            // =================================================================
            // 判斷資料型態 0:不限制 1:數字 2:英文 3:日期 4:網址 5:信箱 6:身分證
            // =================================================================

            string pausestr;

            switch (types)
            {
                case 1: // 數字
                    {
                        pausestr = str.Replace(".", "");

                        sInjection = IsNumeric(pausestr);
                        msg = "請輸入數字";
                        break;
                    }

                case 2: // 英文
                    {
                        if (Asc(str) > 90 | 65 > Asc(str))
                            sInjection = false;
                        msg = "請輸入英文";
                        break;
                    }

                case 3: // 日期
                    {
                        sInjection = IsDateTime(str);
                        msg = "請輸入日期";
                        break;
                    }

                case 5: // 信箱
                    {
                        int Estrleng;
                        // If InStr(str, "@") = 0 Or InStr(str, ".") = 0 Then injection = False
                        // If InStr(str, "@.") > 0 Or InStr(str, ".@") > 0 Then injection = False
                        // If Mid(str, 1, 1) = "@" Or Mid(str, 1, 1) = "." Then injection = False
                        Estrleng = System.Text.RegularExpressions.Regex.Match(str, @"\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*").ToString().Length;

                        if (Estrleng == 0)
                            sInjection = false;
                        msg = "請輸入正確的電子信箱";
                        break;
                    }
            }

            if (sInjection == false)
            {
                switch (alert)
                {
                    case 0:
                        {
                            HttpContext.Current.Response.Write("<script language=\"javascript\">history.back(-1);</script><noscript>抱歉您的瀏覽器不支援Javascript或VBscript，請使用IE6.0或Netscape7.1以上瀏覽~請按ALT+F4離開視窗</noscript>");
                            break;
                        }

                    case 1:
                        {
                            HtmEnd("" + names + "只能輸入【" + msg + "】，請檢查是否輸入正確。", 1, "");
                            break;
                        }
                }
            }

            // ====================================
            // 判斷字元長度
            // ====================================

            if (flen != "" & nlen != 0)
            {
                switch (flen)
                {
                    case ">":
                        {
                            if (alert == 1)
                            {
                                if (str.Length <= nlen)
                                    HtmEnd("" + names + "需大於【" + nlen + "個字】，請檢查是否輸入正確。", 1, "");
                            }
                            else if (str.Length <= nlen)
                                HttpContext.Current.Response.Write("<script language=\"javascript\">history.back(-1);</script><noscript>抱歉您的瀏覽器不支援Javascript或VBscript，請使用IE6.0或Netscape7.1以上瀏覽~請按ALT+F4離開視窗</noscript>");
                            break;
                        }

                    case "<":
                        {
                            if (alert == 1)
                            {
                                if (str.Length >= nlen)
                                    HtmEnd("" + names + "需小於【" + nlen + "個字】，請檢查是否輸入正確。", 1, "");
                            }
                            else if (str.Length >= nlen)
                                HttpContext.Current.Response.Write("<script language=\"javascript\">history.back(-1);</script><noscript>抱歉您的瀏覽器不支援Javascript或VBscript，請使用IE6.0或Netscape7.1以上瀏覽~請按ALT+F4離開視窗</noscript>");
                            break;
                        }

                    case "=":
                        {
                            if (alert == 1)
                            {
                                if (str.Length != nlen)
                                    HtmEnd("" + names + "需等於【" + nlen + "個字】，請檢查是否輸入正確。", 1, "");
                            }
                            else if (str.Length != nlen)
                                HttpContext.Current.Response.Write("<script language=\"javascript\">history.back(-1);</script><noscript>抱歉您的瀏覽器不支援Javascript或VBscript，請使用IE6.0或Netscape7.1以上瀏覽~請按ALT+F4離開視窗</noscript>");
                            break;
                        }

                    case ">=":
                        {
                            if (alert == 1)
                            {
                                if (str.Length < nlen)
                                    HtmEnd("" + names + "需大於等於【" + nlen + "個字】，請檢查是否輸入正確。", 1, "");
                            }
                            else if (str.Length < nlen)
                                HttpContext.Current.Response.Write("<script language=\"javascript\">history.back(-1);</script><noscript>抱歉您的瀏覽器不支援Javascript或VBscript，請使用IE6.0或Netscape7.1以上瀏覽~請按ALT+F4離開視窗</noscript>");
                            break;
                        }

                    case "<=":
                        {
                            if (alert == 1)
                            {
                                if (str.Length > nlen)
                                    HtmEnd("" + names + "需小於等於【" + nlen + "個字】，請檢查是否輸入正確。", 1, "");
                            }
                            else if (str.Length > nlen)
                                HttpContext.Current.Response.Write("<script language=\"javascript\">history.back(-1);</script><noscript>抱歉您的瀏覽器不支援Javascript或VBscript，請使用IE6.0或Netscape7.1以上瀏覽~請按ALT+F4離開視窗</noscript>");
                            break;
                        }

                    case "<>":
                        {
                            if (alert == 1)
                            {
                                if (str.Length == nlen)
                                    HtmEnd("" + names + "需不等於【" + nlen + "個字】，請檢查是否輸入正確。", 1, "");
                            }
                            else if (str.Length == nlen)
                                HttpContext.Current.Response.Write("<script language=\"javascript\">history.back(-1);</script><noscript>抱歉您的瀏覽器不支援Javascript或VBscript，請使用IE6.0或Netscape7.1以上瀏覽~請按ALT+F4離開視窗</noscript>");
                            break;
                        }
                }
            }

            // =============================================
            // 過濾HTML 0:僅過濾SCRIPT IFRAME OBJECT 1:過濾所有HTML
            // =============================================

            if (html == 1 | html == 2)
            {
                str = System.Text.RegularExpressions.Regex.Replace(str, @"(<[a-zA-Z].*?>)|(<[\/][a-zA-Z].*?>)", "");
                str = str.Replace("<", "<");
                str = str.Replace(">", ">");
            }



            str = System.Text.RegularExpressions.Regex.Replace(str, @"(<script){1,}[^<>]*>[^\0]*(<\/script>){1,}", "");
            str = System.Text.RegularExpressions.Regex.Replace(str, @"(<iframe){1,}[^<>]*>[^\0]*(<\/iframe>){1,}", "");
            str = System.Text.RegularExpressions.Regex.Replace(str, "<object.*?/object>", "");

            // =============================================
            // 過濾特殊符號 0:不過濾 OBJECT 1:過濾
            // =============================================

            if (html == 1)
            {
                string[] errorchar;
                switch (types)
                {
                    case 3: // 日期
                        {
                            errorchar = new string[] { "'", @"\", "*", "?", "&", "|", "<", ">", "#", "@", "-", "+", "=", "!", "\"" };
                            break;
                        }

                    case 4: // 網址
                        {
                            errorchar = new string[] { "'", @"\", "*", "&", "|", "<", ">", "@", "+", "!", "\"" };
                            break;
                        }

                    case 5: // 信箱
                        {
                            errorchar = new string[] { "'", @"\", "/", "*", "?", "&", "|", "<", ">", "#", "-", "+", "=", "!", "\"" };
                            break;
                        }

                    default:
                        {
                            errorchar = new string[] { "'", @"\", "/", "*", "?", "&", "|", "<", ">", "#", "@", "-", "+", "=", "!", "\"" };
                            break;
                        }
                }


                string errorchar_single = null;
                string errorchar_multi = null;



                for (int str_counter = 1; str_counter <= str.Length; str_counter++)
                {
                    for (int errorchar_counter = 0; errorchar_counter <= errorchar.Length; errorchar_counter++)
                    {
                        string errorchar_single_2;
                        errorchar_single_2 = str.Substring(str_counter, 1);


                        if (errorchar_single_2 == errorchar[errorchar_counter])
                        {
                            errorchar_single = HttpContext.Current.Server.HtmlEncode(errorchar[errorchar_counter]);
                            break;
                        }
                        else
                            errorchar_single = errorchar_single_2;
                    }


                    if (errorchar_multi == "")
                        errorchar_multi = errorchar_single;
                    else
                        errorchar_multi = errorchar_multi + errorchar_single;
                }
                str = errorchar_multi;
            }
            else
            {
                str = str.Replace("'", "''");
                str = str.Replace("--", "－");
            }

            //sInjection = str;
            return str;
        }


        // 回傳0 代表OK
        // 回傳1 代表字數不到10  
        // 回傳2代表第二碼非1,2  
        // 回傳3 代表首碼有誤  
        // 回傳4代表檢查碼不對  
        public string IDChk(string vid)
        {
            List<string> FirstEng = new List<string>();
            FirstEng.Add("A");
            FirstEng.Add("B");
            FirstEng.Add("C");
            FirstEng.Add("D");
            FirstEng.Add("E");
            FirstEng.Add("F");
            FirstEng.Add("G");
            FirstEng.Add("H");
            FirstEng.Add("J");
            FirstEng.Add("K");
            FirstEng.Add("L");
            FirstEng.Add("M");
            FirstEng.Add("N");
            FirstEng.Add("P");
            FirstEng.Add("Q");
            FirstEng.Add("R");
            FirstEng.Add("S");
            FirstEng.Add("T");
            FirstEng.Add("U");
            FirstEng.Add("V");
            FirstEng.Add("X");
            FirstEng.Add("Y");
            FirstEng.Add("W");
            FirstEng.Add("Z");
            FirstEng.Add("I");
            FirstEng.Add("O");

            string aa = vid.ToUpper();
            bool chackFirstEnd = false;
            if (aa.Trim().Length == 10)
            {
                byte firstNo = Convert.ToByte(aa.Trim().Substring(1, 1));
                if (firstNo > 2 || firstNo < 1)
                    return "2";
                else
                {
                    int x;
                    for (x = 0; x <= FirstEng.Count - 1; x++)
                    {
                        if (aa.Substring(0, 1) == FirstEng[x])
                        {
                            aa = string.Format("{0}{1}", x + 10, aa.Substring(1, 9));
                            chackFirstEnd = true;
                            break;
                        }
                    }
                    if (!chackFirstEnd)
                        return "3";

                    int i = 1;
                    int ss = int.Parse(aa.Substring(0, 1));
                    while (aa.Length > i)
                    {
                        ss += (int.Parse(aa.Substring(i, 1)) * (10 - i));
                        i += 1;
                    }
                    aa = ss.ToString();
                    if (vid.Substring(9, 1) == "0")
                    {
                        if (aa.Substring(aa.Length - 1, 1) == "0")
                            return "0";
                        else
                            return "4";
                    }
                    else if (vid.Substring(9, 1) == (10 - int.Parse(aa.Substring(aa.Length - 1, 1))).ToString())
                        return "0";
                    else
                        return "4";
                }
            }
            else
                return "1";
        }



        /// <summary>
        /// 抓取編輯器的檔名
        /// </summary>
        /// <param name="type">1:抓取[img]標籤 2:抓取[a]標籤</param>
        /// <param name="htmlSource">內容</param>
        public static string GetAllFilePath(int type, string htmlSource)
        {
            string DOCUMENT_ROOT = "";
            DOCUMENT_ROOT = WebConfigurationManager.ConnectionStrings["DOCUMENT_ROOT"].ConnectionString; //文件路徑


            string regex_st = ""; //正規表示式

            switch (type)
            {
                case 1: //1:抓取[img]標籤
                    {
                        regex_st = "<img.*?src=[\"'](" + DOCUMENT_ROOT + ".+?)[\"'].*?>";
                        break;
                    }

                case 2: // 2:抓取[a]標籤
                    {
                        regex_st = "<a.*?href=[\"'](" + DOCUMENT_ROOT + ".+?)[\"'].*?>";
                        break;
                    }

                default:
                    {
                        break;
                    }
            }

            var regex = new Regex(regex_st, RegexOptions.IgnoreCase);
            MatchCollection matches = regex.Matches(htmlSource);

            string d1 = "";
            foreach (Match match in matches)
                d1 = d1 + match.Groups[1].Value + ",";

            return d1;
        }


        /// <summary>
        /// 氣泡排序
        /// </summary>
        /// <param name="type">1:(大至小) 2:(小至大)</param>
        /// <param name="list"></param>
        /// <remarks></remarks>
        public static void bubbleSort(int type, ref string[] list)
        {
            int n = list.Length;
            int temp;
            int Flag = 1; //旗標
            int i;
            i = 1;
            while (i <= n - 1 && Flag == 1)
            {
                // 外層迴圈控制比較回數
                Flag = 0;
                for (int j = 1; j <= n - i; j++)
                {
                    switch (type) //排序方式
                    {
                        case 1: //(大至小)
                            {
                                if (System.Convert.ToInt32(list[j]) > System.Convert.ToInt32(list[j - 1]))
                                {
                                    temp = Convert.ToInt32(list[j]);
                                    list[j] = list[j - 1];
                                    list[j - 1] = temp.ToString();
                                    Flag = 1;
                                }

                                break;
                            }

                        case 2: //(小至大)	
                            {
                                if (System.Convert.ToInt32(list[j]) < System.Convert.ToInt32(list[j - 1]))
                                {
                                    temp = Convert.ToInt32(list[j]);
                                    list[j] = list[j - 1];
                                    list[j - 1] = temp.ToString();
                                    Flag = 1;
                                }

                                break;
                            }

                        default:
                            {
                                break;
                            }
                    }
                }
                i += 1;
            }
        }



        // 判斷數字
        public bool IsNumeric(object Expression)
        {
            bool isNum;
            double retNum;

            isNum = Double.TryParse(Convert.ToString(Expression), System.Globalization.NumberStyles.Any,
                System.Globalization.NumberFormatInfo.InvariantInfo, out retNum);

            return isNum;
        }

        // 判斷日期
        public bool IsDateTime(string strDateTime)
        {
            bool boolreturn;
            try
            {
                DateTime dt = DateTime.Parse(strDateTime);
                boolreturn = true;
            }
            catch
            {
                boolreturn = false;
            }
            return boolreturn;
        }


        // 字元轉換
        public int Asc(string character)
        {
            if (character.Length == 1)
            {
                System.Text.ASCIIEncoding asciiEncoding = new System.Text.ASCIIEncoding();
                int intAsciiCode = (int)asciiEncoding.GetBytes(character)[0];
                return (intAsciiCode);
            }
            else
            {
                throw new ApplicationException("Character is not valid.");
            }
        }

    }
