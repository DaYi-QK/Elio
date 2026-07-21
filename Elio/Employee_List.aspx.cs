using Newtonsoft.Json.Linq;
//using OlympusProject.App_Code;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;


    public partial class Employee_List : System.Web.UI.Page
    {
        tool tools = new tool();
        Now_date time_st = new Now_date();
        JArray postlist_arr = new JArray();  //postlist的值為陣列
        JObject postlist_obj = new JObject();  //最外層物件之後會設定一個名為postlist的key

        public int Employee_PageSize = 10; //預設筆數

        public int thisPage = 1;//預設頁碼

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            var qsSize = Request["size"];
            if (!string.IsNullOrEmpty(qsSize))
            {
                if (DropDownPageSize.Items.FindByValue(qsSize) != null)
                    DropDownPageSize.SelectedValue = qsSize;
            }

            // đẩy key lên ô tìm kiếm (nếu có)
            var initKey = Request["key"] ?? "";
            SearchTitle.Text = initKey;
        }

        // Lấy page hiện tại
        if (!int.TryParse(Request["Page"], out thisPage) || thisPage < 1)
            thisPage = 1;

        // LUÔN bind danh sách theo size/page hiện tại
        var searchKey = Request["key"] ?? SearchTitle.Text?.Trim() ?? "";
        Lit_Employee.Text = Load_EmployeeList(searchKey);
    }


    /// <summary>
    /// 載入[員工]列表資訊
    /// </summary>
    /// <param name="searchKey">查詢關鍵字</param>
    public string Load_EmployeeList(string searchKey)
        {
            string d1_st = "";

            // '↓取得分頁的號碼=======================
            //int Page = 1;
            //if (Request["Page"] != null)
            //{
            //    Page = Convert.ToInt16(tools.injection(Request["Page"], "", 1, "", 0, 1, 1));
            //}

            Employee_PageSize = Convert.ToInt16(DropDownPageSize.SelectedValue);

            // '↑取得分頁的號碼=======================
            //string API_Domain = P_APIInfo.UrlInfo(7); //API網域
            //string sendUrl = API_Domain + "API/AuthorList.aspx";

            StringBuilder postDataSb = new StringBuilder();
            postDataSb.Append(" { ");
            postDataSb.Append("  \"PageSize\": " + Employee_PageSize + ", ");
            postDataSb.Append("  \"Page\": " + thisPage + " ");
            postDataSb.Append(" } ");

            //string resultString = F_httpPost.get_RemoteDataHttpStatus(sendUrl, "application/json; charset=UTF-8", "", postDataSb.ToString(), "POST", "200");
            string resultString = Load_Employee(thisPage.ToString(), Employee_PageSize.ToString(), searchKey).ToString();

            string Status = ""; // '取得狀態；Success 為成功、Fail 為失敗
            string Desc = ""; // '失敗原因
            string PageSize = ""; // '每頁筆數
            string Total = ""; // '總筆數

            ////string OutSN_st = ""; // '要過濾的ID
            if (resultString != "")
            {
                JObject json = JObject.Parse(resultString);
                Status = json["Status"] == null ? "" : json["Status"].ToString(); //取得狀態；Success 為成功、Fail 為失敗
                Desc = json["Desc"] == null ? "" : json["Desc"].ToString(); //失敗原因

                PageSize = json["PageSize"] == null ? "" : json["PageSize"].ToString(); // '每頁筆數
                Total = json["Total"] == null ? "0" : json["Total"].ToString(); // '總筆數

                if (Status == "Success")
                {
                    JToken ITEM_ar = json["ITEM"];
                    if (ITEM_ar.Count() > 0)
                    {
                        foreach (var item in json["ITEM"].Children())
                        {
                            string USD001 = item["USD001"] == null ? "" : item["USD001"].ToString();
                            string USD002 = item["USD002"] == null ? "" : item["USD002"].ToString();
                            string PTY002 = item["PTY002"] == null ? "" : item["PTY002"].ToString();
                            string PSN003 = item["PSN003"] == null ? "" : item["PSN003"].ToString();
                            string USD007 = item["USD007"] == null ? "" : item["USD007"].ToString();
                            string USD902 = item["USD902"] == null ? "" : item["USD902"].ToString();
                            string USD903 = item["USD903"] == null ? "" : item["USD903"].ToString();
                            string USD904 = item["USD904"] == null ? "" : item["USD904"].ToString();

                            string USR002 = item["UpdateUserName"] == null ? "" : item["UpdateUserName"].ToString();


                            DateTime cDate = Convert.ToDateTime(USD902);
                            USD902 = cDate.ToString("yyyy/MM/dd HH:mm:ss");
                        //DateTime uDate = Convert.ToDateTime(USD904);
                        //USD904 = uDate.ToString("yyyy/MM/dd HH:mm:ss");

                        if (!string.IsNullOrEmpty(USD904))
                        {
                            DateTime uDate = Convert.ToDateTime(USD904);
                            USD904 = uDate.ToString("yyyy/MM/dd HH:mm:ss");
                        }
                        else
                        {
                            USD904 = "";
                        }

                        //DateTime uDate;

                        //if (DateTime.TryParse(USD904, out uDate))
                        //{
                        //    USD904 = uDate.ToString("yyyy/MM/dd HH:mm:ss");
                        //}
                        //else
                        //{
                        //    USD904 = "";
                        //}


                        d1_st = d1_st + "<tr>";
                            d1_st = d1_st + "<td><a href = \"Employee.aspx?id=" + USD001 + "\" class=\"listStyle\">" + USD001 + "</a></td>";
                            d1_st = d1_st + "<td>" + USD002 + "</td>";
                            d1_st = d1_st + "<td>" + PTY002 + "</td>";
                            d1_st = d1_st + "<td>" + PSN003 + "</td>";
                            d1_st = d1_st + "<td>" + USD007 + "</td>";
                            d1_st = d1_st + "<td>" + USD902 + "</td>";
                            d1_st = d1_st + "<td>" + USR002+ "("+ USD903 + ")"+ "</td>";
                            d1_st = d1_st + "<td>" + USD904 + "</td>";
                            d1_st = d1_st + "</tr>";

                        }
                    }

                    string url_st = "";

                    int CurrentPage = 1;
                    if (Request["Page"] != null)
                    {
                        CurrentPage = Convert.ToInt16(tools.injection(Request["Page"], "", 1, "", 0, 1, 1));
                    }


                    Load_EmployeePage(Convert.ToInt16(Total), Employee_PageSize, CurrentPage, url_st, "Employee_List.aspx", this.Lit_EmployeePage, searchKey); // 載入[員工]頁碼
                }
            }

            return d1_st;
        }


        /// <summary>
        /// 載入[員工列表]
        /// </summary>
        /// <param name="Page">資料筆數</param>
        /// <param name="PageSize">頁碼</param>
        /// <param name="searchKey">查詢關鍵字</param>
        public JObject Load_Employee(string Page, string PageSize, string searchKey)
        {
        // reset
        postlist_arr = new JArray();
        postlist_obj = new JObject();

        string sql = "";
            if (searchKey != "")
            {
                sql += "AND (";
                sql += " USD001 LIKE '%' + @SearchKey +'%' OR";
                sql += " USD002 LIKE '%' + @SearchKey +'%' OR";
                sql += " USD004 LIKE '%' + @SearchKey +'%' OR";
                sql += " PTY002 LIKE '%' + @SearchKey +'%'";
                sql += ")";
            }

            string d1_sql = "";
            d1_sql = @"
            SELECT USD001,USD002,USD004,PTY002,(CASE USD007 
            WHEN 1 THEN '男'
            WHEN 2 THEN '女'
            END)USD007,USD902,USD903,USD904,PSN003,
            U2.USR002 AS UpdateUserName 
            FROM BASUSD
            LEFT JOIN BASPTY ON BASUSD.USD004 = BASPTY.PTY001
			LEFT JOIN BASPSN ON BASUSD.USD006 = BASPSN.PSN001
            JOIN BASUSR ON BASUSD.USD001 = BASUSR.USR011
            LEFT JOIN BASUSR U2 ON BASUSR.USR903 = U2.USR011
            WHERE 1=1 AND BASUSR.USR010='F'" + sql + @"
            ORDER BY USD001
            OFFSET " + Convert.ToInt16(PageSize) * (Convert.ToInt16(Page) - 1) + @" ROWS
            FETCH FIRST " + PageSize + " ROWS ONLY";

            int d1_count = 0;
            DB_Action d1 = new DB_Action();
            d1.SQL_command = d1_sql;
            d1.Paramet_cm.Clear();
            d1.Paramet_cm.Add("@SearchKey", searchKey);
            d1.DB_dr = d1.DataReaderDB_parameters(d1.SQL_command, d1.Paramet_cm);
            while (d1.DB_dr.Read())
            {
                d1_count += 1;

                JObject postlist_item = new JObject();
                postlist_item.Add("USD001", d1.DB_dr["USD001"].ToString());
                postlist_item.Add("USD002", d1.DB_dr["USD002"].ToString());
                postlist_item.Add("PTY002", d1.DB_dr["PTY002"].ToString());
                postlist_item.Add("PSN003", d1.DB_dr["PSN003"].ToString());
                postlist_item.Add("USD007", d1.DB_dr["USD007"].ToString());
                postlist_item.Add("USD902", d1.DB_dr["USD902"].ToString());
                postlist_item.Add("USD903", d1.DB_dr["USD903"].ToString());
                postlist_item.Add("USD904", d1.DB_dr["USD904"].ToString());

                postlist_item.Add("UpdateUserName", d1.DB_dr["UpdateUserName"].ToString());

                postlist_arr.Add(postlist_item);
            }
            d1.DataReader_Dispose();

            if (d1_count > 0)
            {
                postlist_obj.Add("Status", "Success");
                postlist_obj.Add("Desc", "");
                postlist_obj.Add("PageSize", PageSize); //每頁筆數
                postlist_obj.Add("Total", Load_EmployeeTotal(Page, PageSize, searchKey)); //總筆數
                postlist_obj.Add("ITEM", postlist_arr);
            }
            else
            {
                postlist_obj.Add("Status", "Fail");
                postlist_obj.Add("Desc", "無資料!");
            }

            return postlist_obj;
        }


        /// <summary>
        /// 載入[員工總筆數]
        /// </summary>
        /// <param name="Page">頁碼</param>
        /// <param name="PageSize">每頁筆數</param>
        /// <param name="searchKey">查詢關鍵字</param>
        public string Load_EmployeeTotal(string Page, string PageSize, string searchKey)
        {
            string sql = "";
            if (searchKey != "")
            {
                sql += "AND (";
                sql += " USD001 LIKE '%' + @SearchKey +'%' OR";
                sql += " USD002 LIKE '%' + @SearchKey +'%' OR";
                sql += " USD004 LIKE '%' + @SearchKey +'%' OR";
                sql += " PTY002 LIKE '%' + @SearchKey +'%'";
                sql += ")";
            }

            string d1_sql = "";
            d1_sql += @" SELECT COUNT(*) AS total FROM BASUSD 
            LEFT JOIN BASPTY ON BASUSD.USD004 = BASPTY.PTY001
            JOIN BASUSR on BASUSD.USD001 = BASUSR.USR011 AND BASUSR.USR010='F'
            WHERE 1=1 " + sql;

            //string d1_st = "";
            int d1_count = 0;
            DB_Action d1 = new DB_Action();
            d1.SQL_command = d1_sql;
            d1.Paramet_cm.Clear();
            d1.Paramet_cm.Add("@SearchKey", searchKey);
            d1.DB_dr = d1.DataReaderDB_parameters(d1.SQL_command, d1.Paramet_cm);
            while (d1.DB_dr.Read())
                d1_count = Convert.ToInt16(d1.DB_dr["total"].ToString());
            d1.DataReader_Dispose();

            return d1_count.ToString();
        }


        /// <summary>
        /// 載入[員工]頁碼
        /// </summary>
        /// <param name="total">全部筆數</param>
        /// <param name="sizepg">當前分頁筆數</param>
        /// <param name="Page">目前頁碼</param>
        /// <param name="url_st">頁碼參數</param>
        /// <param name="WePageName">頁面名稱</param>
        /// <param name="Liter_Page">擺放[頁碼的容器]</param>
        /// <param name="getFormName">單別</param>
        public void Load_EmployeePage(int total, int sizepg, int Page, string url_st, string WePageName, Literal Liter_Page, string getKey)
        {
        // === BẮT ĐẦU SỬA ===
        // Hàm nội bộ để tạo URL chính xác
        string BuildUrlForPage(int pageNum)
        {
            var q = HttpUtility.ParseQueryString(string.Empty);
            q["Page"] = pageNum.ToString();
            q["key"] = getKey;
            q["size"] = sizepg.ToString();
            return BuildCorrectUrl(q);
        }
        // === KẾT THÚC SỬA ===

        string page_St = "";
            int page_c = 10; // '頁碼[1~10]的限制筆數(不可小於2)
                             //int RV_MinValue = 1; // '最小的頁碼
            int RV_MaxValue = 1; // '最大的頁碼

            int pagecount = 0;
            pagecount = -Convert.ToInt16(Math.Floor(-total / (double)sizepg)); // '總頁數
            RV_MaxValue = pagecount; // '最大的頁碼

            //string url_getFormName = Convert.ToBase64String(System.Text.Encoding.Default.GetBytes(getFormName)).Replace("+", "%2B");
            string url_getKey = getKey;
            string sizeParam = "&size=" + sizepg; // <— thêm dòng này

            if (Page > 0 & Page <= pagecount)
            {
                if (Page > 1)
                {
                    page_St += "<li class='page-item'>";
                    //page_St += "  <a class='page-link bg-transparent' href='" + WePageName + "?Page=" + (Page - 1) + "&key=" + url_getKey + sizeParam + "'>";
                    page_St += "  <a class='page-link bg-transparent' href='" + BuildUrlForPage(Page - 1) + "'>"; // SỬA Ở ĐÂY
                    page_St += "    <i class='fas fa-angle-double-left me-2'>Previous</i>";
                    page_St += "  </a>";
                    page_St += "</li>";
                }
                else
                {
                    page_St += "<li class='page-item disabled'>";
                    //page_St += "  <a class='page-link bg-transparent' href='" + WePageName + "?Page=" + (Page - 1) + "&key=" + url_getKey + sizeParam + "'>";
                    page_St += "  <a class='page-link bg-transparent' href='" + BuildUrlForPage(Page - 1) + "'>"; // SỬA Ở ĐÂY
                    page_St += "    <i class='fas fa-angle-double-left me-2'>Previous</i>";
                    page_St += "  </a>";
                    page_St += "</li>";
                }

                // '↓↓頁碼內容值====================================================================================================

                int y = 1; // '起始值

                if (Page > page_c - 1)
                {
                    if ((Page - 1) <= 0)
                        y = 1;
                    else
                        y = Page - 1;

                    pagecount = y + page_c - 1;
                }
                else
                {
                    y = 1;
                    pagecount = page_c;
                }


                if (pagecount > RV_MaxValue)
                {
                    if (RV_MaxValue - page_c + 1 <= 0)
                        y = 1;
                    else
                        y = RV_MaxValue - page_c + 1;

                    pagecount = RV_MaxValue;
                }



                // '↓↓page 內容===========================
                for (int i = y; i <= pagecount; i++) // '起始值 to 最後一個的頁碼
                {
                    if (Page == i)
                    {
                        // '該頁面


                        page_St += "<li class='page-item active'>";
                        page_St += "  <span class='page-link'  >" + i + "</span>";
                        page_St += "</li>";
                    }
                    else
                    {
                        page_St += "<li class='page-item'>";
                        //page_St += "  <a class='page-link bg-transparent' href='" + WePageName + "?Page=" + i + "&key=" + url_getKey + sizeParam + "'>" + i + "</a>";
                        page_St += "  <a class='page-link bg-transparent' href='" + BuildUrlForPage(i) + "'>" + i + "</a>"; // SỬA Ở 
                        page_St += "</li>";
                    }
                }
                // '↑↑page 內容==========================
                // '↑↑頁碼內容值====================================================================================================




                if (Page < pagecount)
                {
                    page_St += "<li class='page-item'>";
                    //page_St += "  <a class='page-link bg-transparent' href='" + WePageName + "?Page=" + (Page + 1) + "&key=" + url_getKey + sizeParam + "'>";
                    page_St += "  <a class='page-link bg-transparent' href='" + BuildUrlForPage(Page + 1) + "'>"; // SỬA Ở ĐÂY
                    page_St += "    <i class='fas fa-angle-double-right ms-2'>Next</i>";
                    page_St += "  </a>";
                    page_St += "</li>";
                }
                else
                {
                    page_St += "<li class='page-item disabled'>";
                    //page_St += "  <a class='page-link bg-transparent' href='" + WePageName + "?Page=" + (Page + 1) + "&key=" + url_getKey + sizeParam + "'>";
                    page_St += "  <a class='page-link bg-transparent' href='" + BuildUrlForPage(Page + 1) + "'>"; // SỬA Ở ĐÂY
                    page_St += "    <i class='fas fa-angle-double-right ms-2'>Next</i>";
                    page_St += "  </a>";
                    page_St += "</li>";
                }


                Liter_Page.Text = page_St.ToString();
            }
            else if (Page <= 0)
            {
                //HttpContext.Current.Response.Redirect("" + WePageName + "?Page=1&key=" + url_getKey + sizeParam + url_st);
                HttpContext.Current.Response.Redirect(BuildUrlForPage(1));
            }
            else if (Page > pagecount)
            {
                //HttpContext.Current.Response.Redirect("" + WePageName + "/" + pagecount + url_st);
            }

        }


        /// <summary>
        /// [員工]查詢
        /// </summary>
        protected void Search(object sender, EventArgs e)
        {
            string searchKey = SearchTitle.Text;
            if (Request["Page"] != null)
            {
                if (Request["Page"] != null)
                {
                    thisPage = Convert.ToInt16(tools.injection(Request["Page"], "", 1, "", 0, 1, 1));
                }
            }
            thisPage = 1;
            this.Lit_Employee.Text = Load_EmployeeList(searchKey); //載入[員工]列表資訊
            SearchTitle.Text = searchKey;
        }


    protected void DropDownPageSize_SelectedIndexChanged(object sender, EventArgs e)
    {
        var q = HttpUtility.ParseQueryString(string.Empty);
        q["Page"] = "1"; // Khi đổi size thì quay về trang 1
        q["size"] = DropDownPageSize.SelectedValue;
        q["key"] = SearchTitle.Text?.Trim() ?? "";

        string correctUrl = BuildCorrectUrl(q);
        Response.Redirect(correctUrl, true);
    }

    //private string BuildCorrectUrl(System.Collections.Specialized.NameValueCollection queryStringCollection)
    //{
    //    // --> Cách mới:
    //    // 1️⃣ Lấy scheme thực (ưu tiên lấy từ reverse proxy → ngrok, cloudflare, nginx...)
    //    string scheme = Request.Headers["X-Forwarded-Proto"] ?? Request.Url.Scheme;

    //    // 2️⃣ Lấy authority thực (IP/host + port)
    //    // X-Forwarded-Host nếu có → dùng cho proxy
    //    string authority = Request.Headers["X-Forwarded-Host"] ?? Request.Url.Authority;

    //    // Logic "vàng" để xây dựng lại path
    //    string prefixPath = System.Configuration.ConfigurationManager.AppSettings["appendStr"];
    //    if (!string.IsNullOrEmpty(prefixPath))
    //    {
    //        prefixPath = "/" + prefixPath.Trim('/') + "/";
    //    }
    //    else
    //    {
    //        prefixPath = "/";
    //    }

    //    // Lấy tên file từ Request.Path
    //    string pageFileName = System.IO.Path.GetFileName(Request.Path);
    //    string fullPath = prefixPath + pageFileName;

    //    // Ghép lại tất cả
    //    return $"{scheme}://{authority}{fullPath}?{queryStringCollection.ToString()}";
    //}

    private string BuildCorrectUrl(System.Collections.Specialized.NameValueCollection qs)
    {
        // ⭐ 1) Lấy scheme thực (Cloudflare ưu tiên CF-Visitor)
        string scheme = null;

        string cfVisitor = Request.Headers["CF-Visitor"];
        if (!string.IsNullOrEmpty(cfVisitor))
        {
            // CF-Visitor: {"scheme":"https"}
            if (cfVisitor.Contains("https"))
                scheme = "https";
            else
                scheme = "http";
        }

        // Nếu không phải CF → thử X-Forwarded-Proto
        if (scheme == null)
            scheme = Request.Headers["X-Forwarded-Proto"];

        // Nếu vẫn null → dùng Request.Url.Scheme
        if (string.IsNullOrEmpty(scheme))
            scheme = Request.IsSecureConnection ? "https" : "http";

        // ⭐ 2) Lấy host thực
        string host =
            Request.Headers["X-Forwarded-Host"] ??
            Request.Headers["Host"] ??
            Request.Url.Authority;

        // ⭐ 3) Lấy prefix thư mục (appendStr = "bpm")
        string prefix = System.Configuration.ConfigurationManager.AppSettings["appendStr"];
        prefix = string.IsNullOrEmpty(prefix) ? "/" : "/" + prefix.Trim('/') + "/";

        // ⭐ 4) Lấy tên file
        string page = System.IO.Path.GetFileName(Request.Path);

        // ⭐ 5) Build query string
        string qsText = qs.ToString();

        return $"{scheme}://{host}{prefix}{page}?{qsText}";
    }
}
