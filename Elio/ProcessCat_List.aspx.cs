using Newtonsoft.Json.Linq;
//using OlympusProject.App_Code;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;


public partial class ProcessCat_List : System.Web.UI.Page
{
    tool tools = new tool();
    Now_date time_st = new Now_date();
    JArray postlist_arr = new JArray();  //postlist的值為陣列
    JObject postlist_obj = new JObject();  //最外層物件之後會設定一個名為postlist的key

    public int ProcessCat_PageSize = 10; //預設筆數

    public int thisPage = 1;//預設頁碼

    protected void Page_Load(object sender, EventArgs e)
    {
        //if (!IsPostBack)
        //{
        //    if (Request["key"] != null || Request["Page"] != null)
        //    {
        //        string getKey = "";
        //    if (Request["key"] != null)
        //    {
        //        getKey = tools.injection(Request["key"], "", 1, "", 0, 1, 1).ToString();

        //    }
        //        if (Request["Page"] != null)
        //        {
        //            thisPage = Convert.ToInt16(tools.injection(Request["Page"], "", 1, "", 0, 1, 1));
        //        }

        //        Lit_ProcessCat.Text = Load_ProcessCatList(getKey); //載入[流程類別]列表資訊
        //        SearchTitle.Text = getKey;
        //    }
        //    else
        //    {
        //        Lit_ProcessCat.Text = Load_ProcessCatList(""); //載入[流程類別]列表資訊
        //    }
        //}
        if (!IsPostBack)
        {
            var qsSize = Request["size"];
            if (!string.IsNullOrEmpty(qsSize))
            {
                // phòng lỗi nếu URL đưa size không có trong list
                if (DropDownPageSize.Items.FindByValue(qsSize) != null)
                    DropDownPageSize.SelectedValue = qsSize;
            }

            var searchKey = Request["key"] ?? "";
            SearchTitle.Text = searchKey;
        }

        // Lấy Page hiện tại
        if (!int.TryParse(Request["Page"], out thisPage) || thisPage < 1)
            thisPage = 1;

        // LUÔN bind danh sách (để khi đổi size bằng postback vẫn render theo size mới)
        var effectiveKey = Request["key"] ?? SearchTitle.Text?.Trim() ?? "";
        Lit_ProcessCat.Text = Load_ProcessCatList(effectiveKey);
    }


    /// <summary>
    /// 載入[流程類別]列表資訊
    /// </summary>
    /// <param name="searchKey">查詢關鍵字</param>
    public string Load_ProcessCatList(string searchKey)
    {
        string d1_st = "";

        // '↓取得分頁的號碼=======================
        //int Page = 1;
        //if (Request["Page"] != null)
        //{
        //    Page = Convert.ToInt16(tools.injection(Request["Page"], "", 1, "", 0, 1, 1));
        //}

        ProcessCat_PageSize = Convert.ToInt16(DropDownPageSize.SelectedValue);

        // '↑取得分頁的號碼=======================
        //string API_Domain = P_APIInfo.UrlInfo(7); //API網域
        //string sendUrl = API_Domain + "API/AuthorList.aspx";

        StringBuilder postDataSb = new StringBuilder();
        postDataSb.Append(" { ");
        postDataSb.Append("  \"PageSize\": " + ProcessCat_PageSize + ", ");
        postDataSb.Append("  \"Page\": " + thisPage + " ");
        postDataSb.Append(" } ");

        //string resultString = F_httpPost.get_RemoteDataHttpStatus(sendUrl, "application/json; charset=UTF-8", "", postDataSb.ToString(), "POST", "200");
        string resultString = Load_ProcessCat(thisPage.ToString(), ProcessCat_PageSize.ToString(), searchKey).ToString();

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
                        string id = item["ProcessCat_id"] == null ? "" : item["ProcessCat_id"].ToString();
                        string name = item["ProcessCat_Name"] == null ? "" : item["ProcessCat_Name"].ToString();
                        string formId = item["Form_Id"] == null ? "" : item["Form_Id"].ToString();
                        string formName = item["Forms_Name"] == null ? "" : item["Forms_Name"].ToString();
                        string formTable = item["Forms_Table"] == null ? "" : item["Forms_Table"].ToString();
                        string purchase = item["ProcessCat_Purchase"] == null ? "" : item["ProcessCat_Purchase"].ToString();
                        string range1 = item["ProcessCat_Range1"] == null ? "" : item["ProcessCat_Range1"].ToString();
                        string range2 = item["ProcessCat_Range2"] == null ? "" : item["ProcessCat_Range2"].ToString();

                        d1_st = d1_st + "<tr>";
                        d1_st = d1_st + "<td>" + name + "</td>";
                        d1_st = d1_st + "<td><a id=\"" + formId + "\" class=\"listStyle btn_editCat\">" + formName + "</a></td>";
                        d1_st = d1_st + "<td>" + purchase + "</td>";
                        d1_st = d1_st + "<td>" + range1 + " ~ " + range2 + "</td>";
                        d1_st = d1_st + "<td><a id=\"" + id + "\" class=\"listStyle btn_editSet\">流程設定</a></td>";
                        d1_st = d1_st + "</tr>";
                    }
                }

                string url_st = "";

                int CurrentPage = 1;
                if (Request["Page"] != null)
                {
                    CurrentPage = Convert.ToInt16(tools.injection(Request["Page"], "", 1, "", 0, 1, 1));
                }


                Load_ProcessCatPage(Convert.ToInt16(Total), ProcessCat_PageSize, CurrentPage, url_st, "ProcessCat_List.aspx", this.Lit_ProcessCatPage, searchKey); // 載入[流程類別]頁碼
            }
        }

        return d1_st;
    }


    /// <summary>
    /// 載入[流程類別列表]
    /// </summary>
    /// <param name="Page">資料筆數</param>
    /// <param name="PageSize">頁碼</param>
    /// <param name="searchKey">查詢關鍵字</param>
    public JObject Load_ProcessCat(string Page, string PageSize, string searchKey)
    {
        // reset
        postlist_arr = new JArray();
        postlist_obj = new JObject();

        string sql = "";
        if (searchKey != "")
        {
            sql += "AND (";
            sql += " ProcessCat_Name LIKE '%' + @SearchKey +'%' OR";
            sql += " Forms_Name LIKE '%' + @SearchKey +'%' OR";
            sql += " Forms_Table LIKE '%' + @SearchKey +'%' OR";
            sql += " ProcessCat_Purchase LIKE '%' + @SearchKey +'%'";
            sql += ")";
        }

        string d1_sql = "";
        d1_sql = @"
            SELECT dk_ProcessCat.*,Forms_Name,Forms_Table
            FROM dk_ProcessCat
            LEFT JOIN dk_Forms on dk_Forms.Forms_id = dk_ProcessCat.Form_Id
            WHERE 1=1" + sql + @"
            ORDER BY ProcessCat_Name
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
            postlist_item.Add("ProcessCat_id", d1.DB_dr["ProcessCat_id"].ToString());
            postlist_item.Add("ProcessCat_Name", d1.DB_dr["ProcessCat_Name"].ToString());
            postlist_item.Add("Form_Id", d1.DB_dr["Form_Id"].ToString());
            postlist_item.Add("Forms_Name", d1.DB_dr["Forms_Name"].ToString());
            postlist_item.Add("Forms_Table", d1.DB_dr["Forms_Table"].ToString());
            postlist_item.Add("ProcessCat_Purchase", d1.DB_dr["ProcessCat_Purchase"].ToString());
            postlist_item.Add("ProcessCat_Range1", d1.DB_dr["ProcessCat_Range1"].ToString());
            postlist_item.Add("ProcessCat_Range2", d1.DB_dr["ProcessCat_Range2"].ToString());
            postlist_arr.Add(postlist_item);
        }
        d1.DataReader_Dispose();

        if (d1_count > 0)
        {
            postlist_obj.Add("Status", "Success");
            postlist_obj.Add("Desc", "");
            postlist_obj.Add("PageSize", PageSize); //每頁筆數
            postlist_obj.Add("Total", Load_ProcessCatTotal(Page, PageSize, searchKey)); //總筆數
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
    /// 載入[流程類別總筆數]
    /// </summary>
    /// <param name="Page">頁碼</param>
    /// <param name="PageSize">每頁筆數</param>
    /// <param name="searchKey">查詢關鍵字</param>
    public string Load_ProcessCatTotal(string Page, string PageSize, string searchKey)
    {
        string sql = "";
        if (searchKey != "")
        {
            sql += "AND (";
            sql += " ProcessCat_Name LIKE '%' + @SearchKey +'%' OR";
            sql += " Forms_Name LIKE '%' + @SearchKey +'%' OR";
            sql += " Forms_Table LIKE '%' + @SearchKey +'%' OR";
            sql += " ProcessCat_Purchase LIKE '%' + @SearchKey +'%'";
            sql += ")";
        }

        string d1_sql = "";
        d1_sql += @" SELECT COUNT(*) AS total FROM dk_ProcessCat 
            LEFT JOIN dk_Forms on dk_Forms.Forms_id = dk_ProcessCat.Form_Id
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
    /// 載入[流程類別]頁碼
    /// </summary>
    /// <param name="total">全部筆數</param>
    /// <param name="sizepg">當前分頁筆數</param>
    /// <param name="Page">目前頁碼</param>
    /// <param name="url_st">頁碼參數</param>
    /// <param name="WePageName">頁面名稱</param>
    /// <param name="Liter_Page">擺放[頁碼的容器]</param>
    public void Load_ProcessCatPage(int total, int sizepg, int Page, string url_st, string WePageName, Literal Liter_Page, string getKey)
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

        if (Page > 0 & Page <= pagecount)
        {
            if (Page > 1)
            {
                page_St += "<li class='page-item'>";
                //page_St += "  <a class='page-link bg-transparent' href='" + WePageName + "?Page=" + (Page - 1) + "&key=" + url_getKey + "'>";
                page_St += "  <a class='page-link bg-transparent' href='" + BuildUrlForPage(Page - 1) + "'>"; // SỬA Ở ĐÂY
                page_St += "    <i class='fas fa-angle-double-left me-2'>Previous</i>";
                page_St += "  </a>";
                page_St += "</li>";
            }
            else
            {
                page_St += "<li class='page-item disabled'>";
                //page_St += "  <a class='page-link bg-transparent' href='" + WePageName + "?Page=" + (Page - 1) + "&key=" + url_getKey + "'>";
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
                    //page_St += "  <a class='page-link bg-transparent' href='" + WePageName + "?Page=" + i + "&key=" + url_getKey + "'>" + i + "</a>";
                    page_St += "  <a class='page-link bg-transparent' href='" + BuildUrlForPage(i) + "'>" + i + "</a>"; // SỬA Ở 
                    page_St += "</li>";
                }
            }
            // '↑↑page 內容==========================
            // '↑↑頁碼內容值====================================================================================================




            if (Page < pagecount)
            {
                page_St += "<li class='page-item'>";
                //page_St += "  <a class='page-link bg-transparent' href='" + WePageName + "?Page=" + (Page + 1) + "&key=" + url_getKey + "'>";
                page_St += "  <a class='page-link bg-transparent' href='" + BuildUrlForPage(Page + 1) + "'>"; // SỬA Ở ĐÂY
                page_St += "    <i class='fas fa-angle-double-right ms-2'>Next</i>";
                page_St += "  </a>";
                page_St += "</li>";
            }
            else
            {
                page_St += "<li class='page-item disabled'>";
                //page_St += "  <a class='page-link bg-transparent' href='" + WePageName + "?Page=" + (Page + 1) + "&key=" + url_getKey + "'>";
                page_St += "  <a class='page-link bg-transparent' href='" + BuildUrlForPage(Page + 1) + "'>"; // SỬA Ở ĐÂY
                page_St += "    <i class='fas fa-angle-double-right ms-2'>Next</i>";
                page_St += "  </a>";
                page_St += "</li>";
            }


            Liter_Page.Text = page_St.ToString();
        }
        else if (Page <= 0)
        {
            //HttpContext.Current.Response.Redirect("" + WePageName + "?Page=1&key=" + url_getKey + url_st);
            HttpContext.Current.Response.Redirect(BuildUrlForPage(1));
        }
        else if (Page > pagecount)
        {
            //HttpContext.Current.Response.Redirect("" + WePageName + "/" + pagecount + url_st);
        }

    }


    /// <summary>
    /// 載入[流程類別]查詢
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
        this.Lit_ProcessCat.Text = Load_ProcessCatList(searchKey); //載入[流程類別]列表資訊
        SearchTitle.Text = searchKey;
    }


    //dropdown pagination
    protected void DropDownPageSize_SelectedIndexChanged(object sender, EventArgs e)
    {
        var q = HttpUtility.ParseQueryString(string.Empty);
        q["Page"] = "1"; // Khi đổi size thì quay về trang 1
        q["size"] = DropDownPageSize.SelectedValue;
        q["key"] = SearchTitle.Text?.Trim() ?? "";

        string correctUrl = BuildCorrectUrl(q);
        Response.Redirect(correctUrl, true);
    }


    // Đừng quên using System.IO; và using System.Configuration; ở đầu file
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
