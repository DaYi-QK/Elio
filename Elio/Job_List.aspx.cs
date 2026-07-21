using Newtonsoft.Json.Linq;
//using OlympusProject.App_Code;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;


    public partial class Job_List : System.Web.UI.Page
    {
        tool tools = new tool();
        Now_date time_st = new Now_date();
        JArray postlist_arr = new JArray();  //postlist的值為陣列
        JObject postlist_obj = new JObject();  //最外層物件之後會設定一個名為postlist的key

        public int Job_PageSize = 10; //預設筆數

        public int thisPage = 1;//預設頁碼

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Request["key"] != null || Request["Page"] != null)
                {
                    string getKey = "";
                if (Request["key"] != null)
                {
                    getKey = tools.injection(Request["key"], "", 1, "", 0, 1, 1).ToString();
                }

                    if (Request["Page"] != null)
                    {
                        thisPage = Convert.ToInt16(tools.injection(Request["Page"], "", 1, "", 0, 1, 1));
                    }

                    Lit_Job.Text = Load_JobList(getKey); //載入[職務]列表資訊
                    SearchTitle.Text = getKey;
                }
                else
                {
                    Lit_Job.Text = Load_JobList(""); //載入[職務]列表資訊
                }
            }
        }


        /// <summary>
        /// 載入[職務]列表資訊
        /// </summary>
        /// <param name="searchKey">查詢關鍵字</param>
        public string Load_JobList(string searchKey)
        {
            string d1_st = "";

            // '↓取得分頁的號碼=======================
            //int Page = 1;
            //if (Request["Page"] != null)
            //{
            //    Page = Convert.ToInt16(tools.injection(Request["Page"], "", 1, "", 0, 1, 1));
            //}

            Job_PageSize = Convert.ToInt16(DropDownPageSize.SelectedValue);

            // '↑取得分頁的號碼=======================
            //string API_Domain = P_APIInfo.UrlInfo(7); //API網域
            //string sendUrl = API_Domain + "API/AuthorList.aspx";

            StringBuilder postDataSb = new StringBuilder();
            postDataSb.Append(" { ");
            postDataSb.Append("  \"PageSize\": " + Job_PageSize + ", ");
            postDataSb.Append("  \"Page\": " + thisPage + " ");
            postDataSb.Append(" } ");

            //string resultString = F_httpPost.get_RemoteDataHttpStatus(sendUrl, "application/json; charset=UTF-8", "", postDataSb.ToString(), "POST", "200");
            string resultString = Load_Job(thisPage.ToString(), Job_PageSize.ToString(), searchKey).ToString();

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
                            string PSN001 = item["PSN001"] == null ? "" : item["PSN001"].ToString();
                            string PSN002 = item["PSN002"] == null ? "" : item["PSN002"].ToString();
                            string PSN003 = item["PSN003"] == null ? "" : item["PSN003"].ToString();
                            string PSN902 = item["PSN902"] == null ? "" : item["PSN902"].ToString();
                            string PSN903 = item["PSN903"] == null ? "" : item["PSN903"].ToString();
                            string PSN904 = item["PSN904"] == null ? "" : item["PSN904"].ToString();

                            DateTime cDate = Convert.ToDateTime(PSN902);
                            PSN902 = cDate.ToString("yyyy/MM/dd HH:mm:ss");
                            DateTime uDate = Convert.ToDateTime(PSN904);
                            PSN904 = uDate.ToString("yyyy/MM/dd HH:mm:ss");

                            d1_st = d1_st + "<tr>";
                            d1_st = d1_st + "<td><a href = \"Job.aspx?id=" + PSN001 + "\" class=\"listStyle\">" + PSN001 + "</a></td>";
                            d1_st = d1_st + "<td>" + PSN002 + "</td>";
                            d1_st = d1_st + "<td>" + PSN003 + "</td>";
                            d1_st = d1_st + "<td>" + PSN902 + "</td>";
                            d1_st = d1_st + "<td>" + PSN903 + "</td>";
                            d1_st = d1_st + "<td>" + PSN904 + "</td>";
                            d1_st = d1_st + "</tr>";

                        }
                    }

                    string url_st = "";

                    int CurrentPage = 1;
                    if (Request["Page"] != null)
                    {
                        CurrentPage = Convert.ToInt16(tools.injection(Request["Page"], "", 1, "", 0, 1, 1));
                    }


                    Load_JobPage(Convert.ToInt16(Total), Job_PageSize, CurrentPage, url_st, "/Job_List.aspx", this.Lit_JobPage, searchKey); // 載入[職務]頁碼
                }
            }

            return d1_st;
        }


        /// <summary>
        /// 載入[職務列表]
        /// </summary>
        /// <param name="Page">資料筆數</param>
        /// <param name="PageSize">頁碼</param>
        /// <param name="searchKey">查詢關鍵字</param>
        public JObject Load_Job(string Page, string PageSize, string searchKey)
        {
            string sql = "";
            if (searchKey != "")
            {
                sql += "AND (";
                sql += " PSN001 LIKE '%' + @SearchKey +'%' OR";
                sql += " PSN003 LIKE '%' + @SearchKey +'%'";
                sql += ")";
            }

            string d1_sql = "";
            d1_sql = @"
            SELECT PSN001,
            CASE
                WHEN PSN002 = '1' THEN '物管'
                WHEN PSN002 = '2' THEN '生管'
                WHEN PSN002 = '3' THEN '業務'
                WHEN PSN002 = '4' THEN '採購'
                WHEN PSN002 = '5' THEN '會計'
                WHEN PSN002 = '6' THEN '出納'
                WHEN PSN002 = '7' THEN '倉管'
                WHEN PSN002 = '8' THEN '研發'
                WHEN PSN002 = '9' THEN '製造'
                WHEN PSN002 = 'A' THEN '品管'
                WHEN PSN002 = 'B' THEN '管理'
                WHEN PSN002 = 'C' THEN '工程'
                WHEN PSN002 = 'D' THEN '生技'
                WHEN PSN002 = 'E' THEN '船務'
                WHEN PSN002 = 'F' THEN '廠務'
                WHEN PSN002 = 'G' THEN '貿易'
                WHEN PSN002 = 'H' THEN '總務'
                WHEN PSN002 = 'I' THEN '人事'
                WHEN PSN002 = 'J' THEN '保稅'
                WHEN PSN002 = 'L' THEN '企劃'
                WHEN PSN002 = 'M' THEN '文管'
                WHEN PSN002 = 'N' THEN '產品'
                WHEN PSN002 = 'O' THEN '行政'
                WHEN PSN002 = 'Z' THEN '其他'
            END PSN002,
            PSN003,PSN902,PSN903,PSN904
            FROM BASPSN
            WHERE 1=1" + sql + @"
            ORDER BY PSN001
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
                postlist_item.Add("PSN001", d1.DB_dr["PSN001"].ToString());
                postlist_item.Add("PSN002", d1.DB_dr["PSN002"].ToString());
                postlist_item.Add("PSN003", d1.DB_dr["PSN003"].ToString());
                postlist_item.Add("PSN902", d1.DB_dr["PSN902"].ToString());
                postlist_item.Add("PSN903", d1.DB_dr["PSN903"].ToString());
                postlist_item.Add("PSN904", d1.DB_dr["PSN904"].ToString());
                postlist_arr.Add(postlist_item);
            }
            d1.DataReader_Dispose();

            if (d1_count > 0)
            {
                postlist_obj.Add("Status", "Success");
                postlist_obj.Add("Desc", "");
                postlist_obj.Add("PageSize", PageSize); //每頁筆數
                postlist_obj.Add("Total", Load_JobTotal(Page, PageSize, searchKey)); //總筆數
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
        /// 載入[職務總筆數]
        /// </summary>
        /// <param name="Page">頁碼</param>
        /// <param name="PageSize">每頁筆數</param>
        /// <param name="searchKey">查詢關鍵字</param>
        public string Load_JobTotal(string Page, string PageSize, string searchKey)
        {
            string sql = "";
            if (searchKey != "")
            {
                sql += "AND (";
                sql += " PSN001 LIKE '%' + @SearchKey +'%' OR";
                sql += " PSN003 LIKE '%' + @SearchKey +'%'";
                sql += ")";
            }

            string d1_sql = "";
            d1_sql += @" SELECT COUNT(*) AS total FROM BASPSN WHERE 1=1 " + sql;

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
        /// 載入[職務]頁碼
        /// </summary>
        /// <param name="total">全部筆數</param>
        /// <param name="sizepg">當前分頁筆數</param>
        /// <param name="Page">目前頁碼</param>
        /// <param name="url_st">頁碼參數</param>
        /// <param name="WePageName">頁面名稱</param>
        /// <param name="Liter_Page">擺放[頁碼的容器]</param>
        /// <param name="getFormName">單別</param>
        public void Load_JobPage(int total, int sizepg, int Page, string url_st, string WePageName, Literal Liter_Page, string getKey)
        {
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
                    page_St += "  <a class='page-link bg-transparent' href='" + WePageName + "?Page=" + (Page - 1) + "&key=" + url_getKey + "'>";
                    page_St += "    <i class='fas fa-angle-double-left me-2'>Previous</i>";
                    page_St += "  </a>";
                    page_St += "</li>";
                }
                else
                {
                    page_St += "<li class='page-item disabled'>";
                    page_St += "  <a class='page-link bg-transparent' href='" + WePageName + "?Page=" + (Page - 1) + "&key=" + url_getKey + "'>";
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
                        page_St += "  <a class='page-link bg-transparent' href='" + WePageName + "?Page=" + i + "&key=" + url_getKey + "'>" + i + "</a>";
                        page_St += "</li>";
                    }
                }
                // '↑↑page 內容==========================
                // '↑↑頁碼內容值====================================================================================================




                if (Page < pagecount)
                {
                    page_St += "<li class='page-item'>";
                    page_St += "  <a class='page-link bg-transparent' href='" + WePageName + "?Page=" + (Page + 1) + "&key=" + url_getKey + "'>";
                    page_St += "    <i class='fas fa-angle-double-right ms-2'>Next</i>";
                    page_St += "  </a>";
                    page_St += "</li>";
                }
                else
                {
                    page_St += "<li class='page-item disabled'>";
                    page_St += "  <a class='page-link bg-transparent' href='" + WePageName + "?Page=" + (Page + 1) + "&key=" + url_getKey + "'>";
                    page_St += "    <i class='fas fa-angle-double-right ms-2'>Next</i>";
                    page_St += "  </a>";
                    page_St += "</li>";
                }


                Liter_Page.Text = page_St.ToString();
            }
            else if (Page <= 0)
            {
                HttpContext.Current.Response.Redirect("" + WePageName + "?Page=1&key=" + url_getKey + url_st);
            }
            else if (Page > pagecount)
            {
                //HttpContext.Current.Response.Redirect("" + WePageName + "/" + pagecount + url_st);
            }

        }


        /// <summary>
        /// [職務]查詢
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
            this.Lit_Job.Text = Load_JobList(searchKey); //載入[職務]列表資訊
            SearchTitle.Text = searchKey;
        }
    }
