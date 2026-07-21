using Newtonsoft.Json.Linq;
//using OlympusProject.App_Code;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;


public partial class Substitute_List : System.Web.UI.Page
{
    tool tools = new tool();
    Now_date time_st = new Now_date();
    JArray postlist_arr = new JArray();  //postlist的值為陣列
    JObject postlist_obj = new JObject();  //最外層物件之後會設定一個名為postlist的key
    Set_Cookies setCookies = new Set_Cookies();

    public int Substitute_PageSize = 10; //預設筆數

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

        //        Lit_Substitute.Text = Load_SubstituteList(getKey); //載入[簽核代理人]列表資訊
        //        SearchTitle.Text = getKey;
        //    }
        //    else
        //    {
        //        Lit_Substitute.Text = Load_SubstituteList(""); //載入[簽核代理人]列表資訊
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
        Lit_Substitute.Text = Load_SubstituteList(effectiveKey);
    }


    /// <summary>
    /// 載入[簽核代理人]列表資訊
    /// </summary>
    /// <param name="searchKey">查詢關鍵字</param>
    public string Load_SubstituteList(string searchKey)
    {
        string d1_st = "";

        // '↓取得分頁的號碼=======================
        //int Page = 1;
        //if (Request["Page"] != null)
        //{
        //    Page = Convert.ToInt16(tools.injection(Request["Page"], "", 1, "", 0, 1, 1));
        //}

        Substitute_PageSize = Convert.ToInt16(DropDownPageSize.SelectedValue);

        // '↑取得分頁的號碼=======================
        //string API_Domain = P_APIInfo.UrlInfo(7); //API網域
        //string sendUrl = API_Domain + "API/AuthorList.aspx";

        StringBuilder postDataSb = new StringBuilder();
        postDataSb.Append(" { ");
        postDataSb.Append("  \"PageSize\": " + Substitute_PageSize + ", ");
        postDataSb.Append("  \"Page\": " + thisPage + " ");
        postDataSb.Append(" } ");

        //string resultString = F_httpPost.get_RemoteDataHttpStatus(sendUrl, "application/json; charset=UTF-8", "", postDataSb.ToString(), "POST", "200");
        string resultString = Load_Substitute(thisPage.ToString(), Substitute_PageSize.ToString(), searchKey).ToString();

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
                        string AGU001 = item["AGU001"] == null ? "" : item["AGU001"].ToString();
                        string AGU002 = item["AGU002"] == null ? "" : item["AGU002"].ToString();
                        string AGU003 = item["AGU003"] == null ? "" : item["AGU003"].ToString();
                        string AGU004 = item["AGU004"] == null ? "" : item["AGU004"].ToString();
                        string AGU005 = item["AGU005"] == null ? "" : item["AGU005"].ToString();
                        string AGU006 = item["AGU006"] == null ? "" : item["AGU006"].ToString();
                        string AGU902 = item["AGU902"] == null ? "" : item["AGU902"].ToString();
                        string AGU903 = item["AGU903"] == null ? "" : item["AGU903"].ToString();
                        string AGU904 = item["AGU904"] == null ? "" : item["AGU904"].ToString();
                        string AGU999 = item["AGU999"] == null ? "" : item["AGU999"].ToString();
                        string AGU001_Name = item["AGU001_Name"] == null ? "" : item["AGU001_Name"].ToString();
                        string AGU005_Name = item["AGU005_Name"] == null ? "" : item["AGU005_Name"].ToString();
                        string Forms_Name = item["Forms_Name"] == null ? "" : item["Forms_Name"].ToString();

                        DateTime cDate = Convert.ToDateTime(AGU902);
                        AGU902 = cDate.ToString("yyyy/MM/dd HH:mm:ss");
                        DateTime uDate = Convert.ToDateTime(AGU904);
                        AGU904 = uDate.ToString("yyyy/MM/dd HH:mm:ss");

                        d1_st = d1_st + "<tr>";
                        d1_st = d1_st + "<td><a href = \"Substitute.aspx?id=" + AGU999 + "\" class=\"listStyle\">" + AGU001_Name + "</a></td>";
                        d1_st = d1_st + "<td>" + AGU002 + " ~ " + AGU003 + "</td>";
                        d1_st = d1_st + "<td>" + Forms_Name + "</td>";
                        d1_st = d1_st + "<td>" + AGU005_Name + "</td>";
                        d1_st = d1_st + "<td>" + AGU006 + "</td>";
                        d1_st = d1_st + "<td>" + AGU902 + "</td>";
                        d1_st = d1_st + "<td>" + AGU903 + "</td>";
                        d1_st = d1_st + "<td>" + AGU904 + "</td>";
                        d1_st = d1_st + "</tr>";
                    }
                }

                string url_st = "";

                int CurrentPage = 1;
                if (Request["Page"] != null)
                {
                    CurrentPage = Convert.ToInt16(tools.injection(Request["Page"], "", 1, "", 0, 1, 1));
                }


                Load_SubstitutePage(Convert.ToInt16(Total), Substitute_PageSize, CurrentPage, url_st, "Substitute_List.aspx", this.Lit_SubstitutePage, searchKey); // 載入[簽核代理人]頁碼
            }
        }

        return d1_st;
    }


    /// <summary>
    /// 載入[簽核代理人列表]
    /// </summary>
    /// <param name="Page">頁碼</param>
    /// <param name="PageSize">每頁筆數</param>
    /// <param name="searchKey">查詢關鍵字</param>
    public JObject Load_Substitute(string Page, string PageSize, string searchKey)
    {
        try
        {
            // account hiện tại
            var account = setCookies.GetFromCookie("LoginUser", "Account") ?? "";
            bool isAdmin = account.Equals("admin", StringComparison.OrdinalIgnoreCase);

            // điều kiện
            string sql = "";
            if (!isAdmin && !string.IsNullOrEmpty(account))
                sql += " AND (AGU001 = @account OR AGU005 = @account) ";

            if (!string.IsNullOrEmpty(searchKey))
            {
                sql += " AND ("
                     + " AGU002 LIKE '%' + @SearchKey + '%' OR"
                 + " AGU003 LIKE '%' + @SearchKey + '%' OR"
                 + " AGU006 LIKE '%' + @SearchKey + '%' OR"
                 + " A.USD002 LIKE '%' + @SearchKey + '%' OR"
                 + " B.USD002 LIKE '%' + @SearchKey + '%' OR"
                 + " Forms_Name LIKE '%' + @SearchKey + '%'"
                     + " )";
            }

            if (SearchList.SelectedValue == "Valid")
            {
                string today = time_st.NowDate_st().Replace("/", ""); // yyyymmdd
                sql += " AND (" + today + " BETWEEN AGU002 AND AGU003)";
                sql += " AND AGU007 = 'F'";
            }

            int page = Math.Max(1, Convert.ToInt32(Page));
            int pageSize = Math.Max(1, Convert.ToInt32(PageSize));
            int offset = pageSize * (page - 1);

            string d1_sql = @"
            SELECT AGU001,AGU002,AGU003,AGU004,AGU005,AGU006,
                   AGU902,AGU903,AGU904,AGU999,
                   A.USD002 AS AGU001_Name,
                   B.USD002 AS AGU005_Name,
                   Forms_Name
            FROM BASAGU
            LEFT JOIN BASUSD A ON A.USD001 = BASAGU.AGU001
            LEFT JOIN BASUSD B ON B.USD001 = BASAGU.AGU005
            LEFT JOIN dk_Forms ON dk_Forms.Forms_id = BASAGU.AGU004
            WHERE 1=1 " + sql + @"
            ORDER BY AGU902 DESC, AGU001
            OFFSET " + offset + @" ROWS
            FETCH NEXT " + pageSize + " ROWS ONLY";

            int count = 0;
            var arr = new JArray();
            var obj = new JObject();

            DB_Action d1 = new DB_Action();
            d1.SQL_command = d1_sql;
            d1.Paramet_cm.Clear();
            d1.Paramet_cm.Add("@SearchKey", searchKey ?? "");
            if (!isAdmin && !string.IsNullOrEmpty(account))
                d1.Paramet_cm.Add("@account", account);

            d1.DB_dr = d1.DataReaderDB_parameters(d1.SQL_command, d1.Paramet_cm);
            while (d1.DB_dr.Read())
            {
                count++;
                var item = new JObject
                {
                    ["AGU001"] = d1.DB_dr["AGU001"].ToString(),
                    ["AGU002"] = d1.DB_dr["AGU002"].ToString(),
                    ["AGU003"] = d1.DB_dr["AGU003"].ToString(),
                    ["AGU004"] = d1.DB_dr["AGU004"].ToString(),
                    ["AGU005"] = d1.DB_dr["AGU005"].ToString(),
                    ["AGU006"] = d1.DB_dr["AGU006"].ToString(),
                    ["AGU902"] = d1.DB_dr["AGU902"].ToString(),
                    ["AGU903"] = d1.DB_dr["AGU903"].ToString(),
                    ["AGU904"] = d1.DB_dr["AGU904"].ToString(),
                    ["AGU999"] = d1.DB_dr["AGU999"].ToString(),
                    ["AGU001_Name"] = d1.DB_dr["AGU001_Name"].ToString(),
                    ["AGU005_Name"] = d1.DB_dr["AGU005_Name"].ToString(),
                    ["Forms_Name"] = d1.DB_dr["Forms_Name"].ToString()
                };
                arr.Add(item);
            }
            d1.DataReader_Dispose();

            if (count > 0)
            {
                obj["Status"] = "Success";
                obj["Desc"] = "";
                obj["PageSize"] = pageSize.ToString();
                obj["Total"] = Load_SubstituteTotal(Page, PageSize, searchKey);
                obj["ITEM"] = arr;
            }
            else
            {
                obj["Status"] = "Fail";
                obj["Desc"] = "無資料!";
            }
            return obj;
        }
        catch
        {
            var err = new JObject();
            err["Status"] = "Fail";
            err["Desc"] = "無資料!";
            return err;
        }
    }



    /// <summary>
    /// 載入[簽核代理人總筆數]
    /// </summary>
    /// <param name="Page">頁碼</param>
    /// <param name="PageSize">每頁筆數</param>
    /// <param name="searchKey">查詢關鍵字</param>
    public string Load_SubstituteTotal(string Page, string PageSize, string searchKey)
    {
        var account = setCookies.GetFromCookie("LoginUser", "Account") ?? "";
        bool isAdmin = account.Equals("admin", StringComparison.OrdinalIgnoreCase);

        // Đoạn này để kiểm tra điều kiện lấy data ra
        // Nếu là admin sẽ xem được hết data
        // Nếu !admin thì xem theo account trong cookie
        string sql = "";
        if (!isAdmin && !string.IsNullOrEmpty(account))
            sql += " AND (AGU001 = @account OR AGU005 = @account) ";

        if (!string.IsNullOrEmpty(searchKey))
        {
            sql += " AND ("
                 + " AGU002 LIKE '%' + @SearchKey + '%' OR"
                 + " AGU003 LIKE '%' + @SearchKey + '%' OR"
                 + " AGU006 LIKE '%' + @SearchKey + '%' OR"
                 + " A.USD002 LIKE '%' + @SearchKey + '%' OR"
                 + " B.USD002 LIKE '%' + @SearchKey + '%' OR"
                 + " Forms_Name LIKE '%' + @SearchKey + '%'"
                 + " )";
        }

        if (SearchList.SelectedValue == "Valid")
        {
            string today = time_st.NowDate_st().Replace("/", "");
            sql += " AND (" + today + " BETWEEN AGU002 AND AGU003)";
            sql += " AND AGU007 = 'F'";
        }

        string d1_sql = @"
        SELECT COUNT(*) AS total
        FROM BASAGU
        LEFT JOIN BASUSD A ON A.USD001 = BASAGU.AGU001
        LEFT JOIN BASUSD B ON B.USD001 = BASAGU.AGU005
        LEFT JOIN dk_Forms ON dk_Forms.Forms_id = BASAGU.AGU004
        WHERE 1=1 " + sql;

        int total = 0;
        DB_Action d1 = new DB_Action();
        d1.SQL_command = d1_sql;
        d1.Paramet_cm.Clear();
        d1.Paramet_cm.Add("@SearchKey", searchKey ?? "");
        if (!isAdmin && !string.IsNullOrEmpty(account))
            d1.Paramet_cm.Add("@account", account);
        d1.DB_dr = d1.DataReaderDB_parameters(d1.SQL_command, d1.Paramet_cm);
        while (d1.DB_dr.Read())
            total = Convert.ToInt32(d1.DB_dr["total"].ToString());
        d1.DataReader_Dispose();

        return total.ToString();
    }




    /// <summary>
    /// 載入[簽核代理人]頁碼
    /// </summary>
    /// <param name="total">全部筆數</param>
    /// <param name="sizepg">當前分頁筆數</param>
    /// <param name="Page">目前頁碼</param>
    /// <param name="url_st">頁碼參數</param>
    /// <param name="WePageName">頁面名稱</param>
    /// <param name="Liter_Page">擺放[頁碼的容器]</param>
    /// <param name="getFormName">單別</param>
    public void Load_SubstitutePage(int total, int sizepg, int Page, string url_st, string WePageName, Literal Liter_Page, string getKey)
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
                page_St += "  <a class='page-link bg-transparent' href='" + BuildUrlForPage(Page - 1) + "'>";
                page_St += "    <i class='fas fa-angle-double-left me-2'>Previous</i>";
                page_St += "  </a>";
                page_St += "</li>";
            }
            else
            {
                page_St += "<li class='page-item disabled'>";
                //page_St += "  <a class='page-link bg-transparent' href='" + WePageName + "?Page=" + (Page - 1) + "&key=" + url_getKey + "'>";
                page_St += "  <a class='page-link bg-transparent' href='" + BuildUrlForPage(Page - 1) + "'>";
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
                    page_St += "  <a class='page-link bg-transparent' href='" + BuildUrlForPage(i) + "'>" + i + "</a>";
                    page_St += "</li>";
                }
            }
            // '↑↑page 內容==========================
            // '↑↑頁碼內容值====================================================================================================




            if (Page < pagecount)
            {
                page_St += "<li class='page-item'>";
                //page_St += "  <a class='page-link bg-transparent' href='" + WePageName + "?Page=" + (Page + 1) + "&key=" + url_getKey + "'>";
                page_St += "  <a class='page-link bg-transparent' href='" + BuildUrlForPage(Page + 1) + "'>";
                page_St += "    <i class='fas fa-angle-double-right ms-2'>Next</i>";
                page_St += "  </a>";
                page_St += "</li>";
            }
            else
            {
                page_St += "<li class='page-item disabled'>";
                //page_St += "  <a class='page-link bg-transparent' href='" + WePageName + "?Page=" + (Page + 1) + "&key=" + url_getKey + "'>";
                page_St += "  <a class='page-link bg-transparent' href='" + BuildUrlForPage(Page + 1) + "'>";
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
    /// [簽核代理人]查詢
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
        this.Lit_Substitute.Text = Load_SubstituteList(searchKey); //載入[簽核代理人]列表資訊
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
