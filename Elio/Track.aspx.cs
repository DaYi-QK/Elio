using Newtonsoft.Json.Linq;
//using OlympusProject.App_Code;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;


    public partial class Track : System.Web.UI.Page
    {
        tool tools = new tool();
        Now_date time_st = new Now_date();
        JArray postlist_arr = new JArray();  //postlist的值為陣列
        JObject postlist_obj = new JObject();  //最外層物件之後會設定一個名為postlist的key
        Set_Cookies setCookies = new Set_Cookies();
        User user = new User();

        public int Track_PageSize = 10; //預設筆數

        public int thisPage = 1;//預設頁碼

        protected void Page_Load(object sender, EventArgs e)
        {
        //if (Request["key"] != null || Request["Page"] != null)
        //{
        //    string getKey = "";
        //if (Request["key"] != null)
        //{
        //    getKey = tools.injection(Request["key"], "", 1, "", 0, 1, 1).ToString();

        //}
        //    if (Request["Page"] != null)
        //    {
        //        thisPage = Convert.ToInt16(tools.injection(Request["Page"], "", 1, "", 0, 1, 1));
        //    }

        //    Lit_Track.Text = Load_TrackList(getKey); //載入[簽核流程追蹤]列表資訊
        //    //SearchTitle.Text = getKey;
        //}
        //else
        //{
        //    Lit_Track.Text = Load_TrackList(""); //載入[簽核流程追蹤]列表資訊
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
        Lit_Track.Text = Load_TrackList(effectiveKey);

    }


    /// <summary>
    /// 載入[簽核流程追蹤]列表資訊
    /// </summary>
    /// <param name="searchKey">查詢關鍵字</param>
    public string Load_TrackList(string searchKey)
        {
            string d1_st = "";

            // '↓取得分頁的號碼=======================
            //int Page = 1;
            //if (Request["Page"] != null)
            //{
            //    Page = Convert.ToInt16(tools.injection(Request["Page"], "", 1, "", 0, 1, 1));
            //}

            Track_PageSize = Convert.ToInt16(DropDownPageSize.SelectedValue);

            // '↑取得分頁的號碼=======================
            //string API_Domain = P_APIInfo.UrlInfo(7); //API網域
            //string sendUrl = API_Domain + "API/AuthorList.aspx";

            StringBuilder postDataSb = new StringBuilder();
            postDataSb.Append(" { ");
            postDataSb.Append("  \"PageSize\": " + Track_PageSize + ", ");
            postDataSb.Append("  \"Page\": " + thisPage + " ");
            postDataSb.Append(" } ");

            //string resultString = F_httpPost.get_RemoteDataHttpStatus(sendUrl, "application/json; charset=UTF-8", "", postDataSb.ToString(), "POST", "200");
            string resultString = Load_Track(thisPage.ToString(), Track_PageSize.ToString(), searchKey).ToString();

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
                            string Record_Type = item["Record_Type"] == null ? "" : item["Record_Type"].ToString();
                            string Record_id = item["Record_id"] == null ? "" : item["Record_id"].ToString();
                            string Record_Check = item["Record_Check"] == null ? "" : item["Record_Check"].ToString();
                            string Apply = item["Apply"] == null ? "" : item["Apply"].ToString();
                            string Record_Level = item["Record_Level"] == null ? "" : item["Record_Level"].ToString();
                            string Record_Role = item["Record_Role"] == null ? "" : item["Record_Role"].ToString();
                            string Record_Person = item["Record_Person"] == null ? "" : item["Record_Person"].ToString();
                            string Substitute = item["Substitute"] == null ? "" : item["Substitute"].ToString();
                            string Forms_Name = item["Forms_Name"] == null ? "" : item["Forms_Name"].ToString();
                            string Forms_Table = item["Forms_Table"] == null ? "" : item["Forms_Table"].ToString();
                            string Form_No = item["Form_No"] == null ? "" : item["Form_No"].ToString();
                            string Subject = item["Subject"] == null ? "" : item["Subject"].ToString();
                            string Form_CreateDate = item["Form_CreateDate"] == null ? "" : item["Form_CreateDate"].ToString();
                            string BackFrom = item["BackFrom"] == null ? "" : item["BackFrom"].ToString();
                            string IsVoid = item["IsVoid"] == null ? "" : item["IsVoid"].ToString(); 

                            DateTime cDate = Convert.ToDateTime(Form_CreateDate);
                            Form_CreateDate = cDate.ToString("yyyy/MM/dd HH:mm:ss");

                            string level = "";
                            if (BackFrom != "")
                            {
                                level = "第" + BackFrom.Substring(0, 2) + "關 <span class=\"text-danger fw-bolder\">退回</span>";
                            }
                            else if (IsVoid != "")
                            {
                                level = "第" + IsVoid.Substring(0, 2) + "關 <span class=\"text-danger fw-bolder\">作廢</span>";
                            }
                            else
                            {
                                if (Record_Type == "1")
                                {
                                    //串簽
                                    level = "第" + Record_Level.Substring(0, 2) + "關(" + Record_Role + ")" + Record_Person;
                                }
                                else if (Record_Type == "2")
                                {
                                    //會簽
                                    level = "第" + Record_Level.Substring(0, 2) + "關";
                                }
                                else if (Record_Type == "")
                                {
                                    level = "結案";
                                }
                            }

                            if (user.Load_Approver(Record_id))
                            {
                                //有簽核權限
                            }
                            else
                            {
                                Record_Check = "0";
                            }

                            d1_st = d1_st + "<tr>";
                            d1_st = d1_st + "<td>內部簽核作業</td>";
                            d1_st = d1_st + "<td>" + Forms_Name + "</td>";
                            d1_st = d1_st + "<td><a href = \"Requisitions.aspx?form=" + Forms_Table + "&id=" + Form_No + "&forCheck=" + Record_Check + "&recordId=" + Record_id + "\" class=\"listStyle forms\">" + Form_No + "</a></td>";
                            //d1_st = d1_st + "<td><a class=\"listStyle forms\">" + Form_No + "</a></td>";
                            d1_st = d1_st + "<td>" + Apply + "</td>";
                            d1_st = d1_st + "<td>" + level + "</td>";
                            d1_st = d1_st + "<td>" + Subject + "</td>";
                            d1_st = d1_st + "<td>" + Substitute + "</td>";
                            d1_st = d1_st + "<td>" + cDate + "</td>";
                            d1_st = d1_st + "<td class=\"tableName\" style=\"display:none;\">" + Forms_Table + "</td>";
                            d1_st = d1_st + "<td class=\"recordCheck\" style=\"display:none;\">" + Record_Check + "</td>";
                            d1_st = d1_st + "<td class=\"recordId\" style=\"display:none;\">" + Record_id + "</td>";
                            d1_st = d1_st + "</tr>";
                        }
                    }

                    string url_st = "";

                    int CurrentPage = 1;
                    if (Request["Page"] != null)
                    {
                        CurrentPage = Convert.ToInt16(tools.injection(Request["Page"], "", 1, "", 0, 1, 1));
                    }


                    Load_TrackPage(Convert.ToInt16(Total), Track_PageSize, CurrentPage, url_st, "Track.aspx", this.Lit_TrackPage, searchKey); // 載入[簽核流程追蹤]頁碼
                }
            }

            return d1_st;
        }


        /// <summary>
        /// 載入[簽核流程追蹤列表]
        /// </summary>
        /// <param name="Page">資料筆數</param>
        /// <param name="PageSize">頁碼</param>
        /// <param name="searchKey">查詢關鍵字</param>
        public JObject Load_Track(string Page, string PageSize, string searchKey)
        {
        // reset
        postlist_arr = new JArray();
        postlist_obj = new JObject();

        string sql = "";
            if (searchKey != "")
            {
                //sql += "AND (";
                //sql += " PTY001 LIKE '%' + @SearchKey +'%' OR";
                //sql += " PTY002 LIKE '%' + @SearchKey +'%'";
                //sql += ")";
            }

            string d1_sql = "";
            d1_sql = @"
            SELECT Apply.USD002 Apply,Forms_Name,dk_Forms.Forms_Table,Form_No,Subject='',
                ISNULL(
                    (SELECT Top 1 Record_Level FROM dk_Record 
                    WHERE Record_Result = 0 AND Record_CanCheck = 1 AND Form_No = R.Form_No AND Form_Id = R.Form_Id ORDER BY Record_id)
                ,'') Record_Level,

                (SELECT Top 1 CASE Record_Role
                    WHEN '01' THEN '董事會'
                    WHEN '02' THEN '直屬主管'
                    WHEN '03' THEN '部門主管'
                    WHEN '04' THEN '部門職務'
                    WHEN '05' THEN '部門成員'
                    WHEN '06' THEN '員工'
                    END Record_Role 
                FROM dk_Record WHERE Record_Result = 0 AND Record_CanCheck = 1 AND Form_No = R.Form_No AND Form_Id = R.Form_Id ORDER BY Record_id)Record_Role,

                (SELECT Top 1 CASE Record_Role
                    WHEN '02' THEN (SELECT S.USD002 FROM BASUSD LEFT JOIN BASUSD S on BASUSD.USD135 = S.USD001 WHERE BASUSD.USD001 = Record_Apply )
                    WHEN '04' THEN PSN003
                    ELSE USD002 END Record_Person
                FROM dk_Record
                LEFT JOIN BASUSD ON BASUSD.USD001 = dk_Record.Record_Person
                LEFT JOIN BASPSN ON BASPSN.PSN001 = dk_Record.Record_Person
                WHERE Record_Result = 0 AND Record_CanCheck = 1 AND Form_No = R.Form_No AND Form_Id = R.Form_Id ORDER BY Record_id)Record_Person,

	            (SELECT Top 1 Record_Type
                FROM dk_Record
                WHERE Record_Result = 0 AND Record_CanCheck = 1 AND Form_No = R.Form_No AND Form_Id = R.Form_Id ORDER BY Record_id)Record_Type,

                (SELECT Top 1 Record_id
                FROM dk_Record
                WHERE Record_Result = 0 AND Record_CanCheck = 1 AND Form_No = R.Form_No AND Form_Id = R.Form_Id ORDER BY Record_id)Record_id,

                (SELECT Top 1 Record_Check
                FROM dk_Record
                WHERE Record_Result = 0 AND Record_CanCheck = 1 AND Form_No = R.Form_No AND Form_Id = R.Form_Id ORDER BY Record_id)Record_Check,

                (SELECT Top 1 Record_Level
                FROM dk_Record
                WHERE Record_Result = 2 AND Form_No = R.Form_No AND Form_Id = R.Form_Id AND LEN(Record_BackLevel) > 0 ORDER BY Record_id)BackFrom,

                (SELECT Top 1 Record_BackLevel
                FROM dk_Record
                WHERE Record_Result = 3 AND Form_No = R.Form_No AND Form_Id = R.Form_Id ORDER BY Record_id)IsVoid,

                S.USD002 Substitute
            FROM dk_Record R
            LEFT JOIN dk_Forms ON dk_Forms.Forms_id = R.Form_Id
            LEFT JOIN BASUSD Apply ON Apply.USD001 = R.Record_Apply
            LEFT JOIN BASUSD S ON S.USD001 = R.Record_Substitute
            WHERE 0=0
            AND   R.Record_CanCheck = 1
            GROUP BY Apply.USD002,Form_Id,Forms_Name,dk_Forms.Forms_Table,Form_No,S.USD002
            ORDER BY Form_No DESC,Forms_Name ASC
            OFFSET " + Convert.ToInt16(PageSize) * (Convert.ToInt16(Page) - 1) + @" ROWS
            FETCH FIRST " + PageSize + " ROWS ONLY";

            int d1_count = 0;
            DB_Action d1 = new DB_Action();
            d1.SQL_command = d1_sql;
            d1.Paramet_cm.Clear();
            d1.Paramet_cm.Add("@account", setCookies.GetFromCookie("LoginUser", "Account"));
            d1.DB_dr = d1.DataReaderDB_parameters(d1.SQL_command, d1.Paramet_cm);
            while (d1.DB_dr.Read())
            {
                d1_count += 1;

                JObject postlist_item = new JObject();
                string table = d1.DB_dr["Forms_Table"].ToString();
                string formNo = d1.DB_dr["Form_No"].ToString();

                string d2_sql = "SELECT Subject,Form_CreateDate FROM " + table + " WHERE Form_No = @Form_No";

                DB_Action d2 = new DB_Action();
                d2.SQL_command = d2_sql;
                d2.Paramet_cm.Clear();
                d2.Paramet_cm.Add("@Form_No", formNo);
                d2.DB_dr = d2.DataReaderDB_parameters(d2.SQL_command, d2.Paramet_cm);
                while (d2.DB_dr.Read())
                {
                    postlist_item.Add("Subject", d2.DB_dr["Subject"].ToString());
                    postlist_item.Add("Form_CreateDate", d2.DB_dr["Form_CreateDate"].ToString());
                }

                postlist_item.Add("Record_Type", d1.DB_dr["Record_Type"].ToString());
                postlist_item.Add("Record_id", d1.DB_dr["Record_id"].ToString());
                postlist_item.Add("Record_Check", d1.DB_dr["Record_Check"].ToString());
                postlist_item.Add("Apply", d1.DB_dr["Apply"].ToString());
                postlist_item.Add("Record_Level", d1.DB_dr["Record_Level"].ToString());
                postlist_item.Add("Record_Role", d1.DB_dr["Record_Role"].ToString());
                postlist_item.Add("Record_Person", d1.DB_dr["Record_Person"].ToString());
                postlist_item.Add("Substitute", d1.DB_dr["Substitute"].ToString());
                postlist_item.Add("Forms_Name", d1.DB_dr["Forms_Name"].ToString());
                postlist_item.Add("Forms_Table", d1.DB_dr["Forms_Table"].ToString());
                postlist_item.Add("Form_No", d1.DB_dr["Form_No"].ToString());
                postlist_item.Add("BackFrom", d1.DB_dr["BackFrom"].ToString());
                postlist_item.Add("IsVoid", d1.DB_dr["IsVoid"].ToString());
                postlist_arr.Add(postlist_item);
            }
            d1.DataReader_Dispose();

            if (d1_count > 0)
            {
                postlist_obj.Add("Status", "Success");
                postlist_obj.Add("Desc", "");
                postlist_obj.Add("PageSize", PageSize); //每頁筆數
                postlist_obj.Add("Total", Load_TrackTotal(Page, PageSize, searchKey)); //總筆數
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
        /// 載入[簽核流程追蹤總筆數]
        /// </summary>
        /// <param name="Page">頁碼</param>
        /// <param name="PageSize">每頁筆數</param>
        /// <param name="searchKey">查詢關鍵字</param>
        public string Load_TrackTotal(string Page, string PageSize, string searchKey)
        {
            string sql = "";
            //if (searchKey != "")
            //{
            //    sql += "AND (";
            //    sql += " PTY001 LIKE '%' + @SearchKey +'%' OR";
            //    sql += " PTY002 LIKE '%' + @SearchKey +'%'";
            //    sql += ")";
            //}

            string d1_sql = "";
            d1_sql += @"
            SELECT COUNT(A.Record_Level)total FROM
            (
                SELECT Apply.USD002 Apply,Forms_Name,dk_Forms.Forms_Table,Form_No,Subject='',
                ISNULL(
                    (SELECT Top 1 Record_Level FROM dk_Record 
                    WHERE Record_Result = 0 AND Record_CanCheck = 1 AND Form_No = R.Form_No AND Form_Id = R.Form_Id ORDER BY Record_id)
                ,'') Record_Level,

                    (SELECT Top 1 CASE Record_Role
                        WHEN '01' THEN '董事會'
                        WHEN '02' THEN '直屬主管'
                        WHEN '03' THEN '部門主管'
                        WHEN '04' THEN '部門職務'
                        WHEN '05' THEN '部門成員'
                        WHEN '06' THEN '員工'
                        END Record_Role 
                    FROM dk_Record WHERE Record_Result = 0 AND Record_CanCheck = 1 AND Form_No = R.Form_No AND Form_Id = R.Form_Id ORDER BY Record_id)Record_Role,

                    (SELECT Top 1 CASE Record_Role
                        WHEN '02' THEN (SELECT S.USD002 FROM BASUSD LEFT JOIN BASUSD S on BASUSD.USD135 = S.USD001 WHERE BASUSD.USD001 = Record_Apply )
                        WHEN '04' THEN PSN003
                        ELSE USD002 END Record_Person
                    FROM dk_Record
                    LEFT JOIN BASUSD ON BASUSD.USD001 = dk_Record.Record_Person
                    LEFT JOIN BASPSN ON BASPSN.PSN001 = dk_Record.Record_Person
                    WHERE Record_Result = 0 AND Record_CanCheck = 1 AND Form_No = R.Form_No AND Form_Id = R.Form_Id ORDER BY Record_id)Record_Person,

	                (SELECT Top 1 Record_Type
                    FROM dk_Record
                    WHERE Record_Result = 0 AND Record_CanCheck = 1 AND Form_No = R.Form_No AND Form_Id = R.Form_Id ORDER BY Record_id)Record_Type,

                    S.USD002 Substitute
                FROM dk_Record R
                LEFT JOIN dk_Forms ON dk_Forms.Forms_id = R.Form_Id
                LEFT JOIN BASUSD Apply ON Apply.USD001 = R.Record_Apply
                LEFT JOIN BASUSD S ON S.USD001 = R.Record_Substitute
                WHERE 0=0
                AND R.Record_CanCheck = 1
                GROUP BY Apply.USD002,Form_Id,Forms_Name,dk_Forms.Forms_Table,Form_No,S.USD002

            )A";

            //string d1_st = "";
            int d1_count = 0;
            DB_Action d1 = new DB_Action();
            d1.SQL_command = d1_sql;
            d1.Paramet_cm.Clear();
            d1.Paramet_cm.Add("@account", setCookies.GetFromCookie("LoginUser", "Account"));
            d1.DB_dr = d1.DataReaderDB_parameters(d1.SQL_command, d1.Paramet_cm);
            while (d1.DB_dr.Read())
                d1_count = Convert.ToInt16(d1.DB_dr["total"].ToString());
            d1.DataReader_Dispose();

            return d1_count.ToString();
        }


        /// <summary>
        /// 載入[個人簽核追蹤]頁碼
        /// </summary>
        /// <param name="total">全部筆數</param>
        /// <param name="sizepg">當前分頁筆數</param>
        /// <param name="Page">目前頁碼</param>
        /// <param name="url_st">頁碼參數</param>
        /// <param name="WePageName">頁面名稱</param>
        /// <param name="Liter_Page">擺放[頁碼的容器]</param>
        /// <param name="getFormName">單別</param>
        public void Load_TrackPage(int total, int sizepg, int Page, string url_st, string WePageName, Literal Liter_Page, string getKey)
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
                page_St += "  <a class='page-link bg-transparent' href='" + BuildUrlForPage(Page - 1) + "'>";
                page_St += "    <i class='fas fa-angle-double-left me-2'>Previous</i>";
                    page_St += "  </a>";
                    page_St += "</li>";
                }
                else
                {
                    page_St += "<li class='page-item disabled'>";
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
                    page_St += "  <a class='page-link bg-transparent' href='" + BuildUrlForPage(i) + "'>" + i + "</a>";
                    page_St += "</li>";
                    }
                }
                // '↑↑page 內容==========================
                // '↑↑頁碼內容值====================================================================================================




                if (Page < pagecount)
                {
                    page_St += "<li class='page-item'>";
                page_St += "  <a class='page-link bg-transparent' href='" + BuildUrlForPage(Page + 1) + "'>";
                page_St += "    <i class='fas fa-angle-double-right ms-2'>Next</i>";
                    page_St += "  </a>";
                    page_St += "</li>";
                }
                else
                {
                    page_St += "<li class='page-item disabled'>";
                page_St += "  <a class='page-link bg-transparent' href='" + BuildUrlForPage(Page + 1) + "'>";
                page_St += "    <i class='fas fa-angle-double-right ms-2'>Next</i>";
                    page_St += "  </a>";
                    page_St += "</li>";
                }


                Liter_Page.Text = page_St.ToString();
            }
            else if (Page <= 0)
            {
            HttpContext.Current.Response.Redirect(BuildUrlForPage(1));
        }
            else if (Page > pagecount)
            {
                //HttpContext.Current.Response.Redirect("" + WePageName + "/" + pagecount + url_st);
            }

        }


        /// <summary>
        /// [簽核流程追蹤]查詢
        /// </summary>
        protected void Search(object sender, EventArgs e)
        {
            return;
            string searchKey = SearchTitle.Text;
            if (Request["Page"] != null)
            {
                if (Request["Page"] != null)
                {
                    thisPage = Convert.ToInt16(tools.injection(Request["Page"], "", 1, "", 0, 1, 1));
                }
            }
            thisPage = 1;
            this.Lit_Track.Text = Load_TrackList(searchKey); //載入[簽核流程追蹤]列表資訊
            SearchTitle.Text = searchKey;
        }

    //Dropdown pagination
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
