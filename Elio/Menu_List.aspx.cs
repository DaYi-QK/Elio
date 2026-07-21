using Newtonsoft.Json.Linq;
//using OlympusProject.App_Code;
using System;
using System.Collections.Generic;
using System.Data.Common.CommandTrees.ExpressionBuilder;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Services;
using System.Web.UI.WebControls;
using System.Windows.Documents;
using static System.Net.Mime.MediaTypeNames;


public partial class Menu_List : System.Web.UI.Page
{
    tool tools = new tool();
    Now_date time_st = new Now_date();
    JArray postlist_arr = new JArray();  //postlist的值為陣列
    JObject postlist_obj = new JObject();  //最外層物件之後會設定一個名為postlist的key

    public int Menu_PageSize = 10; //預設筆數

    public int thisPage = 1;//預設頁碼

    protected void Page_Load(object sender, EventArgs e)
    {
        // 1) Giữ PageSize khi chuyển trang bằng cách đọc querystring
        //var qsSize = Request["size"];
        //if (!string.IsNullOrEmpty(qsSize))
        //{
        //    // đảm bảo giá trị hợp lệ với option của DropDownPageSize
        //    DropDownPageSize.SelectedValue = qsSize;
        //}
        //if (!IsPostBack)
        //{

        //    if (Request["key"] != null || Request["Page"] != null)
        //    {
        //        string getKey = "";
        //        if (Request["key"] != null)
        //        {
        //            getKey = tools.injection(Request["key"], "", 1, "", 0, 1, 1).ToString();

        //        }
        //        if (Request["Page"] != null)
        //        {
        //            thisPage = Convert.ToInt16(tools.injection(Request["Page"], "", 1, "", 0, 1, 1));
        //        }

        //        Lit_Menu.Text = Load_MenuList(getKey); //載入[目錄]列表資訊
        //        SearchTitle.Text = getKey;
        //    }
        //    else
        //    {
        //        Lit_Menu.Text = Load_MenuList(""); //載入[目錄]列表資訊
        //    }
        //}
        // 2) Lấy page & key hiện tại (ưu tiên querystring)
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
        Lit_Menu.Text = Load_MenuList(effectiveKey);

    }


    /// <summary>
    /// 載入[目錄]列表資訊
    /// </summary>
    /// <param name="searchKey">查詢關鍵字</param>
    public string Load_MenuList(string searchKey)
    {
        string d1_st = "";

        // '↓取得分頁的號碼=======================
        //int Page = 1;
        //if (Request["Page"] != null)
        //{
        //    Page = Convert.ToInt16(tools.injection(Request["Page"], "", 1, "", 0, 1, 1));
        //}

        Menu_PageSize = Convert.ToInt16(DropDownPageSize.SelectedValue);

        // '↑取得分頁的號碼=======================
        //string API_Domain = P_APIInfo.UrlInfo(7); //API網域
        //string sendUrl = API_Domain + "API/AuthorList.aspx";

        StringBuilder postDataSb = new StringBuilder();
        postDataSb.Append(" { ");
        postDataSb.Append("  \"PageSize\": " + Menu_PageSize + ", ");
        postDataSb.Append("  \"Page\": " + thisPage + " ");
        postDataSb.Append(" } ");

        //string resultString = F_httpPost.get_RemoteDataHttpStatus(sendUrl, "application/json; charset=UTF-8", "", postDataSb.ToString(), "POST", "200");
        string resultString = Load_Menu(thisPage.ToString(), Menu_PageSize.ToString(), searchKey).ToString();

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
                        string id = item["id"] == null ? "" : item["id"].ToString();
                        string parentId = item["ParentId"] == null ? "" : item["ParentId"].ToString();
                        string name = item["Name"] == null ? "" : item["Name"].ToString();
                        string path = item["Path"] == null ? "" : item["Path"].ToString();
                        string ord = item["Ord"] == null ? "" : item["Ord"].ToString();
                        string isWork = item["IsWork"] == null ? "" : item["IsWork"].ToString();
                        string group = item["Group"] == null ? "" : item["Group"].ToString();
                        string action = item["Action"] == null ? "" : item["Action"].ToString();
                        string icon = item["Icon"] == null ? "" : item["Icon"].ToString();
                        string lang = item["Lang"] == null ? "" : item["Lang"].ToString();
                        string createDate = item["CreateDate"] == null ? "" : item["CreateDate"].ToString();
                        string updateUser = item["Update_User"] == null ? "" : item["Update_User"].ToString();
                        string updateDate = item["UpdateDate"] == null ? "" : item["UpdateDate"].ToString();

                        DateTime cDate = Convert.ToDateTime(createDate);
                        createDate = cDate.ToString("yyyy/MM/dd HH:mm:ss");
                        DateTime uDate = Convert.ToDateTime(updateDate);
                        updateDate = uDate.ToString("yyyy/MM/dd HH:mm:ss");

                        d1_st = d1_st + "<tr>";
                        d1_st = d1_st + "<td>" + id + "</td>";
                        d1_st = d1_st + "<td>" + parentId + "</td>";
                        d1_st = d1_st + "<td><a href=\"javascript:void(0)\" class=\"listStyle editMenu\" data-bs-target=\"#menuModal\">" + name + "</a></td>";
                        d1_st = d1_st + "<td>" + path + "</td>";
                        d1_st = d1_st + "<td>" + ord + "</td>";
                        d1_st = d1_st + "<td>" + isWork + "</td>";
                        d1_st = d1_st + "<td>" + group + "</td>";
                        d1_st = d1_st + "<td>" + action + "</td>";
                        d1_st = d1_st + "<td>" + icon + "</td>";
                        d1_st = d1_st + "<td>" + lang + "</td>";
                        d1_st = d1_st + "<td>" + createDate + "</td>";
                        d1_st = d1_st + "<td>" + updateUser + "</td>";
                        d1_st = d1_st + "<td>" + updateDate + "</td>";


                        if (path.Length > 0)
                        {
                            //檢查表單是否已建立
                            string tableName = "";
                            if (path.Contains("Requisitions.aspx?form="))
                            {
                                tableName = path.Replace("Requisitions.aspx?form=", "");

                                string d1_sql = @"SELECT COUNT(*)Count FROM dk_Forms WHERE Forms_Table = @Forms_Table";

                                DB_Action d1 = new DB_Action();
                                d1.SQL_command = d1_sql;
                                d1.Paramet_cm.Clear();
                                d1.Paramet_cm.Add("@Forms_Table", tableName);
                                d1.DB_dr = d1.DataReaderDB_parameters(d1.SQL_command, d1.Paramet_cm);
                                while (d1.DB_dr.Read())
                                {
                                    if (d1.DB_dr["Count"].ToString() == "0")
                                    {
                                        //d1_st = d1_st + "<td><button type=\"button\" id=\"" + id + "\" class=\"btn btn-sm btn-secondary delete-form\" data-i18n=\"btnDelete\"><i class=\"fa fa-trash\"></i>刪除表單</button></td>";
                                        // Backend
                                        d1_st += "<td><button type=\"button\" id=\"" + id + "\" class=\"btn btn-sm btn-secondary delete-form\">";
                                        d1_st += "<i class=\"fa fa-trash\"></i> <span data-i18n=\"btnDelete\">刪除目錄</span></button></td>";

                                    }
                                }
                                d1.DataReader_Dispose();
                            }
                        }
                        else
                        {
                            //檢查目錄是否有下層
                            string d1_sql = @"SELECT COUNT(*)Count FROM dk_Menu WHERE Menu_ParentId = @Menu_ParentId";

                            DB_Action d1 = new DB_Action();
                            d1.SQL_command = d1_sql;
                            d1.Paramet_cm.Clear();
                            d1.Paramet_cm.Add("@Menu_ParentId", id);
                            d1.DB_dr = d1.DataReaderDB_parameters(d1.SQL_command, d1.Paramet_cm);
                            while (d1.DB_dr.Read())
                            {
                                if (d1.DB_dr["Count"].ToString() == "0")
                                {
                                    //d1_st = d1_st + "<td><button type=\"button\" id=\"" + id + "\" class=\"btn btn-sm btn-secondary delete-form\"><i class=\"fa fa-trash\"></i>刪除目錄</button></td>";
                                    // Backend
                                    d1_st += "<td><button type=\"button\" id=\"" + id + "\" class=\"btn btn-sm btn-secondary delete-form\">";
                                    d1_st += "<i class=\"fa fa-trash\"></i> <span data-i18n=\"btnDelete\">刪除目錄</span></button></td>";

                                }
                            }
                            d1.DataReader_Dispose();
                        }
                        d1_st = d1_st + "</tr>";

                        //d1_st = d1_st + "<td><a href = \"Employee.aspx?id=" + USD001 + "\" class=\"listStyle\">" + USD001 + "</a></td>";
                        //<a id="btn_add" href="javascript:void(0)" data-bs-toggle="modal" data-bs-target="#menuModal">新增</a>


                    }
                }

                string url_st = "";

                int CurrentPage = 1;
                if (Request["Page"] != null)
                {
                    CurrentPage = Convert.ToInt16(tools.injection(Request["Page"], "", 1, "", 0, 1, 1));
                }

                Load_MenuPage(Convert.ToInt16(Total), Menu_PageSize, CurrentPage, url_st, "Menu_List.aspx", this.Lit_MenuPage, searchKey); // 載入[員工]頁碼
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
    public JObject Load_Menu(string Page, string PageSize, string searchKey)
    {
        // reset
        postlist_arr = new JArray();
        postlist_obj = new JObject();

        string sql = "";
        if (searchKey != "")
        {
            sql += "AND (";
            sql += " Menu_Name LIKE '%' + @SearchKey +'%'";
            sql += ")";
        }

        //OFFSET " + Convert.ToInt16(PageSize) * (Convert.ToInt16(Page) - 1) + @" ROWS
        //    FETCH FIRST " + PageSize + " ROWS ONLY";

        string d1_sql = "";
        d1_sql = @"
            SELECT * FROM dk_Menu
            WHERE 1=1" + sql + @"
            ORDER BY Menu_ParentId,Menu_Ord
            OFFSET " + Convert.ToInt16(PageSize) * (Convert.ToInt16(Page) - 1) + @" ROWS
            FETCH NEXT " + PageSize + " ROWS ONLY";



        int d1_count = 0;
        DB_Action d1 = new DB_Action();
        d1.SQL_command = d1_sql;
        d1.Paramet_cm.Clear();
        d1.Paramet_cm.Add("@SearchKey", searchKey);
        //d1.Paramet_cm.Add("@PageSize", PageSize);
        //d1.Paramet_cm.Add("@Page", Page);

        d1.DB_dr = d1.DataReaderDB_parameters(d1.SQL_command, d1.Paramet_cm);
        while (d1.DB_dr.Read())
        {
            d1_count += 1;

            JObject postlist_item = new JObject();
            postlist_item.Add("id", d1.DB_dr["Menu_id"].ToString());
            postlist_item.Add("ParentId", d1.DB_dr["Menu_ParentId"].ToString());
            postlist_item.Add("Name", d1.DB_dr["Menu_Name"].ToString());
            postlist_item.Add("Path", d1.DB_dr["Menu_Path"].ToString());
            postlist_item.Add("Ord", d1.DB_dr["Menu_Ord"].ToString());
            postlist_item.Add("IsWork", d1.DB_dr["Menu_IsWork"].ToString());
            postlist_item.Add("Group", d1.DB_dr["Menu_Group"].ToString());
            postlist_item.Add("Action", d1.DB_dr["Menu_Action"].ToString());
            postlist_item.Add("Icon", d1.DB_dr["Menu_Icon"].ToString());
            postlist_item.Add("Lang", d1.DB_dr["Menu_Lang"].ToString());
            postlist_item.Add("CreateDate", d1.DB_dr["Menu_CreateDate"].ToString());
            postlist_item.Add("Update_User", d1.DB_dr["Menu_Update_User"].ToString());
            postlist_item.Add("UpdateDate", d1.DB_dr["Menu_UpdateDate"].ToString());
            postlist_arr.Add(postlist_item);
        }
        d1.DataReader_Dispose();

        if (d1_count > 0)
        {
            postlist_obj.Add("Status", "Success");
            postlist_obj.Add("Desc", "");
            postlist_obj.Add("PageSize", PageSize); //每頁筆數
            postlist_obj.Add("Total", Load_MenuTotal(Page, PageSize, searchKey)); //總筆數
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
    /// 載入[目錄總筆數]
    /// </summary>
    /// <param name="Page">頁碼</param>
    /// <param name="PageSize">每頁筆數</param>
    /// <param name="searchKey">查詢關鍵字</param>
    public string Load_MenuTotal(string Page, string PageSize, string searchKey)
    {
        string sql = "";
        if (searchKey != "")
        {
            sql += "AND (";
            sql += " Menu_Name LIKE '%' + @SearchKey +'%'";
            sql += ")";
        }

        string d1_sql = "";
        d1_sql += @" SELECT COUNT(*) AS total FROM dk_Menu WHERE 1=1 " + sql;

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
    /// 載入[目錄]頁碼
    /// </summary>
    /// <param name="total">全部筆數</param>
    /// <param name="sizepg">當前分頁筆數</param>
    /// <param name="Page">目前頁碼</param>
    /// <param name="url_st">頁碼參數</param>
    /// <param name="WePageName">頁面名稱</param>
    /// <param name="Liter_Page">擺放[頁碼的容器]</param>
    /// <param name="getFormName">單別</param>
    public void Load_MenuPage(int total, int sizepg, int Page, string url_st, string WePageName, Literal Liter_Page, string getKey)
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
                page_St += "  <a class='page-link bg-transparent' href='" + BuildUrlForPage(Page - 1) + "'>"; 
                page_St += "    <i class='fas fa-angle-double-left me-2'>Previous</i>";
                page_St += "  </a>";
                page_St += "</li>";
            }
            else
            {
                page_St += "<li class='page-item disabled'>";
                //page_St += "  <a class='page-link bg-transparent' href='" + WePageName + "?Page=" + (Page - 1) + "&key=" + url_getKey + sizeParam + "'>";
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
                    //page_St += "  <a class='page-link bg-transparent' href='" + WePageName + "?Page=" + i + "&key=" + url_getKey + sizeParam + "'>" + i + "</a>";
                    page_St += "  <a class='page-link bg-transparent' href='" + BuildUrlForPage(i) + "'>" + i + "</a>"; 
                    page_St += "</li>";
                }
            }
            // '↑↑page 內容==========================
            // '↑↑頁碼內容值====================================================================================================




            if (Page < pagecount)
            {
                page_St += "<li class='page-item'>";
                //page_St += "  <a class='page-link bg-transparent' href='" + WePageName + "?Page=" + (Page + 1) + "&key=" + url_getKey + sizeParam + "'>";
                page_St += "  <a class='page-link bg-transparent' href='" + BuildUrlForPage(Page + 1) + "'>"; 
                page_St += "    <i class='fas fa-angle-double-right ms-2'>Next</i>";
                page_St += "  </a>";
                page_St += "</li>";
            }
            else
            {
                page_St += "<li class='page-item disabled'>";
                //page_St += "  <a class='page-link bg-transparent' href='" + WePageName + "?Page=" + (Page + 1) + "&key=" + url_getKey + sizeParam + "'>";
                page_St += "  <a class='page-link bg-transparent' href='" + BuildUrlForPage(Page + 1) + "'>"; 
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
    /// [目錄]查詢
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
        this.Lit_Menu.Text = Load_MenuList(searchKey); //載入[目錄]列表資訊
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


    // Đừng quên using System.IO; và using System.Configuration; ở đầu file
    //private string BuildCorrectUrl(System.Collections.Specialized.NameValueCollection queryStringCollection)
    //{
    //    // --> Cách cũ:
    //    //string scheme;
    //    //string authority;

    //    //// Logic "vàng" xác định scheme và authority
    //    //if (Request.Url.Host.Equals("localhost", StringComparison.OrdinalIgnoreCase))
    //    //{
    //    //    scheme = "http";
    //    //    authority = Request.Url.Authority;
    //    //}
    //    //else
    //    //{
    //    //    scheme = "https";
    //    //    authority = Request.Url.Host;
    //    //}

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

    /// <summary>
    /// [目錄]存檔
    /// </summary>
    [WebMethod]
    public static string Save(Dictionary<string, object> postData)
    {
        Now_date time_st = new Now_date(); //系統時間
        Set_Cookies setCookies = new Set_Cookies();
        string str = "";
        try
        {
            string id = postData.Values.First().ToString();
            string parentId = postData.ElementAt(1).Value.ToString();
            string name = postData.ElementAt(2).Value.ToString();
            string path = postData.ElementAt(3).Value.ToString();
            string ord = postData.ElementAt(4).Value.ToString();
            string isWork = postData.ElementAt(5).Value.ToString();
            string group = postData.ElementAt(6).Value.ToString();
            string action = postData.ElementAt(7).Value.ToString();
            string icon = postData.ElementAt(8).Value.ToString();
            string lang = postData.ElementAt(9).Value.ToString();

            if (id != "")
            {
                string update_str = "";
                update_str = @"
                    UPDATE dk_Menu SET
                        Menu_ParentId = @Menu_ParentId
                        ,Menu_Name = @Menu_Name
                        ,Menu_Path = @Menu_Path
                        ,Menu_Ord = @Menu_Ord
                        ,Menu_IsWork = @Menu_IsWork
                        ,Menu_Group = @Menu_Group
                        ,Menu_Action = @Menu_Action
                        ,Menu_Icon = @Menu_Icon
                        ,Menu_Lang = @Menu_Lang
                        ,Menu_Update_User = @Menu_Update_User
                        ,Menu_UpdateDate = @Menu_UpdateDate
                     WHERE Menu_id=@Menu_id";

                DB_Action update = new DB_Action();
                update.Paramet_cm.Clear();
                update.Paramet_cm.Add("@Menu_id", id);
                update.Paramet_cm.Add("@Menu_ParentId", parentId);
                update.Paramet_cm.Add("@Menu_Name", name);
                update.Paramet_cm.Add("@Menu_Path", path);
                update.Paramet_cm.Add("@Menu_Ord", ord);
                update.Paramet_cm.Add("@Menu_IsWork", isWork);
                update.Paramet_cm.Add("@Menu_Group", group);
                update.Paramet_cm.Add("@Menu_Action", action);
                update.Paramet_cm.Add("@Menu_Icon", icon);
                update.Paramet_cm.Add("@Menu_Lang", lang);
                update.Paramet_cm.Add("@Menu_Update_User", setCookies.GetFromCookie("LoginUser", "Account"));
                update.Paramet_cm.Add("@Menu_UpdateDate", time_st.Now_st());
                update.SQL_command = update_str;
                update.DB_dr = update.DataReaderDB_parameters(update.SQL_command, update.Paramet_cm);

                str = "success";

            }
            else
            {
                string insert_str = "";
                insert_str = @"
                    INSERT INTO dk_Menu (
                        Menu_ParentId
                        ,Menu_Name
                        ,Menu_Path
                        ,Menu_Ord
                        ,Menu_IsWork
                        ,Menu_Group
                        ,Menu_Action
                        ,Menu_Icon
                        ,Menu_Lang
                        ,Menu_CreateDate
                        ,Menu_Update_User
                        ,Menu_UpdateDate)
                    VALUES
                        (@Menu_ParentId
                        ,@Menu_Name
                        ,@Menu_Path
                        ,@Menu_Ord
                        ,@Menu_IsWork
                        ,@Menu_Group
                        ,@Menu_Action
                        ,@Menu_Icon
                        ,@Menu_Lang
                        ,@Menu_CreateDate
                        ,@Menu_Update_User
                        ,@Menu_UpdateDate)";

                DB_Action insert = new DB_Action();
                insert.Paramet_cm.Clear();
                insert.Paramet_cm.Add("@Menu_ParentId", parentId);
                insert.Paramet_cm.Add("@Menu_Name", name);
                insert.Paramet_cm.Add("@Menu_Path", path);
                insert.Paramet_cm.Add("@Menu_Ord", ord);
                insert.Paramet_cm.Add("@Menu_IsWork", isWork);
                insert.Paramet_cm.Add("@Menu_Group", group);
                insert.Paramet_cm.Add("@Menu_Action", action);
                insert.Paramet_cm.Add("@Menu_Icon", icon);
                insert.Paramet_cm.Add("@Menu_Lang", lang);
                insert.Paramet_cm.Add("@Menu_CreateDate", time_st.Now_st());
                insert.Paramet_cm.Add("@Menu_Update_User", setCookies.GetFromCookie("LoginUser", "Account"));
                insert.Paramet_cm.Add("@Menu_UpdateDate", time_st.Now_st());
                insert.SQL_command = insert_str;
                insert.DB_dr = insert.DataReaderDB_parameters(insert.SQL_command, insert.Paramet_cm);

                str = "success";

            }
        }
        catch (Exception e)
        {
            str = e.Message.ToString();
            throw;
        }
        return str;
    }


    /// <summary>
    /// 刪除[表單]
    /// </summary>
    [WebMethod]
    public static string DeleteForm(Dictionary<string, string> postData)
    {
        string id = postData.Values.First().ToString();

        string del1_status = "0";
        string del2_status = "0";
        try
        {
            //權限
            string d1_sql = @"SELECT COUNT(*)Count FROM dk_Permissions WHERE Permissions_MenuId = @Permissions_MenuId";

            DB_Action d1 = new DB_Action();
            d1.SQL_command = d1_sql;
            d1.Paramet_cm.Clear();
            d1.Paramet_cm.Add("@Permissions_MenuId", id);
            d1.DB_dr = d1.DataReaderDB_parameters(d1.SQL_command, d1.Paramet_cm);
            while (d1.DB_dr.Read())
            {
                decimal Count = Convert.ToDecimal(d1.DB_dr["Count"]);
                if (Count > 0)
                {
                    string del1_sql = @"DELETE FROM dk_Permissions WHERE Permissions_MenuId = @Permissions_MenuId";

                    DB_Action del1 = new DB_Action();
                    del1.SQL_command = del1_sql;
                    del1.Paramet_cm.Clear();
                    del1.Paramet_cm.Add("@Permissions_MenuId", id);
                    del1_status = del1.DataReaderUpdateAction_Parameter(del1.SQL_command, del1.Paramet_cm, 4);
                }
            }
            d1.DataReader_Dispose();


            //目錄
            string d2_sql = "";
            d2_sql = @"SELECT COUNT(*)Count FROM dk_Menu WHERE Menu_id = @Menu_id";

            DB_Action d2 = new DB_Action();
            d2.SQL_command = d2_sql;
            d2.Paramet_cm.Clear();
            d2.Paramet_cm.Add("@Menu_id", id);
            d2.DB_dr = d2.DataReaderDB_parameters(d2.SQL_command, d2.Paramet_cm);
            while (d2.DB_dr.Read())
            {
                decimal Count = Convert.ToDecimal(d2.DB_dr["Count"]);
                if (Count > 0)
                {
                    string del2_sql = @"DELETE FROM dk_Menu WHERE Menu_id = @Menu_id";

                    DB_Action del2 = new DB_Action();
                    del2.SQL_command = del2_sql;
                    del2.Paramet_cm.Clear();
                    del2.Paramet_cm.Add("@Menu_id", id);
                    del2_status = del2.DataReaderUpdateAction_Parameter(del2.SQL_command, del2.Paramet_cm, 4);
                }

            }
            d2.DataReader_Dispose();

            if (del2_status != "0")
            {
                return "刪除成功";
            }
            else
            {
                return "刪除失敗";
            }
        }
        catch (Exception e)
        {
            return e.ToString();
        }
    }

}
