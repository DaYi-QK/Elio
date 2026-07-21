using Newtonsoft.Json.Linq;
//using OlympusProject.App_Code;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml.Linq;
using UglyToad.PdfPig.Content;


    public partial class index : System.Web.UI.Page
    {
        tool tools = new tool();
        Now_date time_st = new Now_date();
        JArray postlist_arr = new JArray();  //postlist的值為陣列
        JObject postlist_obj = new JObject();  //最外層物件之後會設定一個名為postlist的key
        JArray postlist_arr2 = new JArray();  //postlist的值為陣列
        JObject postlist_obj2 = new JObject();  //最外層物件之後會設定一個名為postlist的key
        Set_Cookies setCookies = new Set_Cookies();

        //public int Index_PageSize = 5; //預設筆數

        public int thisPage1 = 1;//預設頁碼
        public int thisPage2 = 1;//預設頁碼
    public int PageSize1;
    public int PageSize2;
    protected void Page_Load(object sender, EventArgs e)
        {
        //if (Request["key"] != null || Request["Page1"] != null || Request["Page2"] != null)
        //{
        //    string getKey = "";
        //if (Request["key"] != null)
        //{
        //    getKey = tools.injection(Request["key"], "", 1, "", 0, 1, 1).ToString();

        //}
        //    if (Request["Page1"] != null)
        //    {
        //        thisPage1 = Convert.ToInt16(tools.injection(Request["Page1"], "", 1, "", 0, 1, 1));
        //    }

        //    if (Request["Page2"] != null)
        //    {
        //        thisPage2 = Convert.ToInt16(tools.injection(Request["Page2"], "", 1, "", 0, 1, 1));
        //    }

        //    Lit_Index.Text = Load_IndexList(getKey); //載入[首頁]列表資訊
        //    Lit_Index2.Text = Load_IndexList2(getKey); //載入[首頁]列表資訊
        //    //SearchTitle.Text = getKey;
        //}
        //else
        //{
        //    Lit_Index.Text = Load_IndexList(""); //載入[首頁]列表資訊
        //    Lit_Index2.Text = Load_IndexList2(""); //載入[首頁]列表資訊
        //}
        // === BẮT ĐẦU PHẦN TÁI CẤU TRÚC ===

        // 1. Xử lý PageSize khi tải trang lần đầu (không phải PostBack)
        if (!IsPostBack)
        {
            // Lưới 1
            var qsSize1 = Request["size1"];
            if (!string.IsNullOrEmpty(qsSize1) && DropDownPageSize.Items.FindByValue(qsSize1) != null)
            {
                DropDownPageSize.SelectedValue = qsSize1;
            }

            // Lưới 2
            var qsSize2 = Request["size2"];
            if (!string.IsNullOrEmpty(qsSize2) && DropDownPageSize2.Items.FindByValue(qsSize2) != null)
            {
                DropDownPageSize2.SelectedValue = qsSize2;
            }

            // (Tùy chọn) Xử lý Search Key nếu có
            // var searchKey = Request["key"] ?? "";
            // SearchTitle.Text = searchKey;
        }

        // 2. Lấy các giá trị hiện tại từ querystring hoặc control, với giá trị mặc định
        // Luôn thực hiện việc này trong mỗi lần tải trang để đảm bảo tính nhất quán
        if (!int.TryParse(Request["Page1"], out thisPage1) || thisPage1 < 1)
            thisPage1 = 1;

        if (!int.TryParse(Request["Page2"], out thisPage2) || thisPage2 < 1)
            thisPage2 = 1;

        PageSize1 = Convert.ToInt32(DropDownPageSize.SelectedValue);
        PageSize2 = Convert.ToInt32(DropDownPageSize2.SelectedValue);

        // Giả sử searchKey chỉ lấy từ querystring, vì control SearchTitle đã bị vô hiệu hóa
        var effectiveKey = Request["key"] ?? "";

        // 3. Luôn luôn bind dữ liệu cho cả hai lưới
        // Điều này đảm bảo rằng khi một DropDownList thay đổi (gây ra PostBack), 
        // cả hai lưới sẽ được render lại với các giá trị PageSize mới nhất.
        Lit_Index.Text = Load_IndexList(effectiveKey);
        Lit_Index2.Text = Load_IndexList2(effectiveKey);

        // === KẾT THÚC PHẦN TÁI CẤU TRÚC ===
    }


    /// <summary>
    /// 載入[首頁]列表資訊
    /// </summary>
    /// <param name="searchKey">查詢關鍵字</param>
    public string Load_IndexList(string searchKey)
        {
            string d1_st = "";

            // '↓取得分頁的號碼=======================
            //int Page = 1;
            //if (Request["Page"] != null)
            //{
            //    Page = Convert.ToInt16(tools.injection(Request["Page"], "", 1, "", 0, 1, 1));
            //}

            //Index_PageSize = Convert.ToInt16(DropDownPageSize.SelectedValue);

            // '↑取得分頁的號碼=======================
            //string API_Domain = P_APIInfo.UrlInfo(7); //API網域
            //string sendUrl = API_Domain + "API/AuthorList.aspx";

            //StringBuilder postDataSb = new StringBuilder();
            //postDataSb.Append(" { ");
            //postDataSb.Append("  \"PageSize\": " + Index_PageSize + ", ");
            //postDataSb.Append("  \"Page\": " + thisPage1 + " ");
            //postDataSb.Append(" } ");

            //string resultString = F_httpPost.get_RemoteDataHttpStatus(sendUrl, "application/json; charset=UTF-8", "", postDataSb.ToString(), "POST", "200");
            //string resultString = Load_Index(thisPage1.ToString(), Index_PageSize.ToString(), searchKey).ToString();
        string resultString = Load_Index(thisPage1.ToString(), PageSize1.ToString(), searchKey).ToString();

        string Status = ""; // '取得狀態；Success 為成功、Fail 為失敗
            //string Desc = ""; // '失敗原因
            //string PageSize = ""; // '每頁筆數
            string Total = ""; // '總筆數

            ////string OutSN_st = ""; // '要過濾的ID
            if (resultString != "")
            {
                JObject json = JObject.Parse(resultString);
                Status = json["Status"] == null ? "" : json["Status"].ToString(); //取得狀態；Success 為成功、Fail 為失敗
                //Desc = json["Desc"] == null ? "" : json["Desc"].ToString(); //失敗原因

                //PageSize = json["PageSize"] == null ? "" : json["PageSize"].ToString(); // '每頁筆數
                //Total = json["Total"] == null ? "0" : json["Total"].ToString(); // '總筆數

                if (Status == "Success")
                {
                Total = json["Total"] == null ? "0" : json["Total"].ToString(); // '總筆數
                JToken ITEM_ar = json["ITEM"];
                    if (ITEM_ar != null && ITEM_ar.Count() > 0)
                    {
                        foreach (var item in json["ITEM"].Children())
                        {
                            string Record_id = item["Record_id"] == null ? "" : item["Record_id"].ToString();
                            string Record_Check = item["Record_Check"] == null ? "" : item["Record_Check"].ToString();
                            string Forms_Name = item["Forms_Name"] == null ? "" : item["Forms_Name"].ToString();
                            string Forms_Table = item["Forms_Table"] == null ? "" : item["Forms_Table"].ToString();
                            string Apply = item["Apply"] == null ? "" : item["Apply"].ToString();
                            string Substitute = item["Substitute"] == null ? "" : item["Substitute"].ToString();
                            string Record_Level = item["Record_Level"] == null ? "" : item["Record_Level"].ToString();
                            string Form_No = item["Form_No"] == null ? "" : item["Form_No"].ToString();
                            string Subject = item["Subject"] == null ? "" : item["Subject"].ToString();
                            string Form_CreateDate = item["Form_CreateDate"] == null ? "" : item["Form_CreateDate"].ToString();
                            string BackFrom = item["BackFrom"] == null ? "" : item["BackFrom"].ToString();

                            DateTime cDate = Convert.ToDateTime(Form_CreateDate);
                            Form_CreateDate = cDate.ToString("yyyy/MM/dd HH:mm:ss");

                            string level = "";
                            if (BackFrom != "")
                            {
                                level = "第" + BackFrom.Substring(0, 2) + "關 <span class=\"text-danger fw-bolder\">退回</span>";
                            }
                            else
                            {
                                level = "第" + Record_Level.Substring(0, 2) + "關";
                            }


                            d1_st = d1_st + "<tr>";
                            d1_st = d1_st + "<td>內部簽核作業</td>";
                            d1_st = d1_st + "<td>" + Forms_Name + "</td>";
                            //d1_st = d1_st + "<td><a href = \"Requisitions.aspx?form=" + Forms_Table + "&id=" + Form_No + "&forCheck=" + Record_Check + "&recordId=" + Record_id + "\" class=\"listStyle forms\">" + Form_No + "</a></td>";
                            d1_st = d1_st + "<td><a class=\"listStyle forms\">" + Form_No + "</a></td>";
                            d1_st = d1_st + "<td>" + level + "</td>";
                            d1_st = d1_st + "<td>" + Apply + "</td>";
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
                    if (Request["Page1"] != null)
                    {
                        CurrentPage = Convert.ToInt16(tools.injection(Request["Page1"], "", 1, "", 0, 1, 1));
                    }

                // Chuyển trang hiện tại vào hàm render pagination
                //Load_IndexPage(Convert.ToInt32(Total), PageSize1, thisPage1, "index.aspx", this.Lit_IndexPage, searchKey); // 載入[首頁]頁碼
                //Load_IndexPage(Convert.ToInt16(Total), Index_PageSize, CurrentPage, url_st, "index.aspx", this.Lit_IndexPage, searchKey); // 載入[首頁]頁碼
                Load_IndexPage(Convert.ToInt32(Total), PageSize1, thisPage1, url_st, "index.aspx", this.Lit_IndexPage, searchKey);
            }
            }

            return d1_st;
        }


        /// <summary>
        /// 載入[首頁列表]
        /// </summary>
        /// <param name="Page">資料筆數</param>
        /// <param name="PageSize">頁碼</param>
        /// <param name="searchKey">查詢關鍵字</param>
        public JObject Load_Index(string Page, string PageSize, string searchKey)
        {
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
            SELECT Record_id,Record_Check,Forms_Name,dk_Forms.Forms_Table,A.USD002 Apply,S.USD002 Substitute,Form_No,Subject='',
                ISNULL(
                    (SELECT Top 1 Record_Level FROM dk_Record 
                    WHERE Record_Result = 0 AND Form_No = R.Form_No AND Form_Id = R.Form_Id ORDER BY Record_id)
                ,'') Record_Level,

                ISNULL(
                    (SELECT Top 1 Record_Level FROM dk_Record 
                    WHERE Record_Result = 2 AND Form_No = R.Form_No AND Form_Id = R.Form_Id AND LEN(Record_BackLevel) > 0 ORDER BY Record_id)
                ,'') BackFrom

            FROM dk_Record R
            LEFT JOIN dk_Forms ON dk_Forms.Forms_id = R.Form_Id
            LEFT JOIN BASUSD A ON A.USD001 = R.Record_Apply
            LEFT JOIN BASUSD S ON S.USD001 = R.Record_Substitute
            WHERE Record_Result = 0 AND Record_CanCheck = 1 AND Record_Role = '02' AND (SELECT USD135 FROM BASUSD WHERE USD001 = R.Record_Apply) = @account --直屬主管

            UNION

            SELECT Record_id,Record_Check,Forms_Name,dk_Forms.Forms_Table,A.USD002 Apply,S.USD002 Substitute,Form_No,Subject='',
                ISNULL(
                    (SELECT Top 1 Record_Level FROM dk_Record 
                    WHERE Record_Result = 0 AND Form_No = R.Form_No AND Form_Id = R.Form_Id ORDER BY Record_id)
                ,'') Record_Level,

                ISNULL(
                    (SELECT Top 1 Record_Level FROM dk_Record 
                    WHERE Record_Result = 2 AND Form_No = R.Form_No AND Form_Id = R.Form_Id AND LEN(Record_BackLevel) > 0 ORDER BY Record_id)
                ,'') BackFrom

            FROM dk_Record R
            LEFT JOIN dk_Forms ON dk_Forms.Forms_id = R.Form_Id
            LEFT JOIN BASUSD A ON A.USD001 = R.Record_Apply
            LEFT JOIN BASUSD S ON S.USD001 = R.Record_Substitute
            WHERE Record_Result = 0 AND Record_CanCheck = 1 AND Record_Role = '04' AND Record_Person = (SELECT USD006 FROM BASUSD WHERE USD001= @account) --部門職務
            
            UNION

            SELECT Record_id,Record_Check,Forms_Name,dk_Forms.Forms_Table,A.USD002 Apply,S.USD002 Substitute,Form_No,Subject='',
                ISNULL(
                    (SELECT Top 1 Record_Level FROM dk_Record 
                    WHERE Record_Result = 0 AND Form_No = R.Form_No AND Form_Id = R.Form_Id ORDER BY Record_id)
                ,'') Record_Level,

                ISNULL(
                    (SELECT Top 1 Record_Level FROM dk_Record 
                    WHERE Record_Result = 2 AND Form_No = R.Form_No AND Form_Id = R.Form_Id AND LEN(Record_BackLevel) > 0 ORDER BY Record_id)
                ,'') BackFrom

            FROM dk_Record R
            LEFT JOIN dk_Forms ON dk_Forms.Forms_id = R.Form_Id
            LEFT JOIN BASUSD A ON A.USD001 = R.Record_Apply
            LEFT JOIN BASUSD S ON S.USD001 = R.Record_Substitute
            WHERE Record_Result = 0 AND Record_CanCheck = 1 AND Record_Role = '05' AND Record_Person = @account --部門成員

            UNION

            SELECT Record_id,Record_Check,Forms_Name,dk_Forms.Forms_Table,A.USD002 Apply,S.USD002 Substitute,Form_No,Subject='',
                ISNULL(
                    (SELECT Top 1 Record_Level FROM dk_Record 
                    WHERE Record_Result = 0 AND Form_No = R.Form_No AND Form_Id = R.Form_Id ORDER BY Record_id)
                ,'') Record_Level,

                ISNULL(
                    (SELECT Top 1 Record_Level FROM dk_Record 
                    WHERE Record_Result = 2 AND Form_No = R.Form_No AND Form_Id = R.Form_Id AND LEN(Record_BackLevel) > 0 ORDER BY Record_id)
                ,'') BackFrom

            FROM dk_Record R
            LEFT JOIN dk_Forms ON dk_Forms.Forms_id = R.Form_Id
            LEFT JOIN BASUSD A ON A.USD001 = R.Record_Apply
            LEFT JOIN BASUSD S ON S.USD001 = R.Record_Substitute
            WHERE Record_Result = 0 AND Record_CanCheck = 1 AND Record_Role = '06' AND Record_Person = @account --員工

            UNION

            SELECT Record_id,Record_Check,Forms_Name,dk_Forms.Forms_Table,A.USD002 Apply,S.USD002 Substitute,Form_No,Subject='',
                ISNULL(
                    (SELECT Top 1 Record_Level FROM dk_Record 
                    WHERE Record_Result = 0 AND Form_No = R.Form_No AND Form_Id = R.Form_Id ORDER BY Record_id)
                ,'') Record_Level,

                ISNULL(
                    (SELECT Top 1 Record_Level FROM dk_Record 
                    WHERE Record_Result = 2 AND Form_No = R.Form_No AND Form_Id = R.Form_Id AND LEN(Record_BackLevel) > 0 ORDER BY Record_id)
                ,'') BackFrom

            FROM dk_Record R
            LEFT JOIN dk_Forms ON dk_Forms.Forms_id = R.Form_Id
            LEFT JOIN BASUSD A ON A.USD001 = R.Record_Apply
            LEFT JOIN BASUSD S ON S.USD001 = R.Record_Substitute
            WHERE Record_Result = 0 AND Record_CanCheck = 1 AND Record_Substitute = @account --代理人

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
            d2.DataReader_Dispose(); // Thêm dòng này để giải phóng tài nguyên

            postlist_item.Add("Record_id", d1.DB_dr["Record_id"].ToString());
                postlist_item.Add("Record_Check", d1.DB_dr["Record_Check"].ToString());
                postlist_item.Add("Forms_Name", d1.DB_dr["Forms_Name"].ToString());
                postlist_item.Add("Forms_Table", d1.DB_dr["Forms_Table"].ToString());
                postlist_item.Add("Apply", d1.DB_dr["Apply"].ToString());
                postlist_item.Add("Substitute", d1.DB_dr["Substitute"].ToString());
                postlist_item.Add("Record_Level", d1.DB_dr["Record_Level"].ToString());
                postlist_item.Add("Form_No", d1.DB_dr["Form_No"].ToString());
                postlist_item.Add("BackFrom", d1.DB_dr["BackFrom"].ToString());
                postlist_arr.Add(postlist_item);
            }
            d1.DataReader_Dispose();

            if (d1_count > 0)
            {
                postlist_obj.Add("Status", "Success");
                postlist_obj.Add("Desc", "");
                postlist_obj.Add("PageSize", PageSize); //每頁筆數
                postlist_obj.Add("Total", Load_IndexTotal(Page, PageSize, searchKey)); //總筆數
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
        /// 載入[首頁總筆數]
        /// </summary>
        /// <param name="Page">頁碼</param>
        /// <param name="PageSize">每頁筆數</param>
        /// <param name="searchKey">查詢關鍵字</param>
        public string Load_IndexTotal(string Page, string PageSize, string searchKey)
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
            d1_sql += @" SELECT COUNT(*) AS total FROM (

            SELECT Record_id FROM dk_Record
            LEFT JOIN dk_Forms ON dk_Forms.Forms_id = dk_Record.Form_Id
            LEFT JOIN BASUSD ON BASUSD.USD001 = dk_Record.Record_Apply
            WHERE Record_Result = 0 AND Record_CanCheck = 1 AND Record_Role = '02' AND (SELECT USD135 FROM BASUSD WHERE USD001 = dk_Record.Record_Apply) = @account --直屬主管

            UNION

            SELECT Record_id FROM dk_Record
            LEFT JOIN dk_Forms ON dk_Forms.Forms_id = dk_Record.Form_Id
            LEFT JOIN BASUSD ON BASUSD.USD001 = dk_Record.Record_Apply
            WHERE Record_Result = 0 AND Record_CanCheck = 1 AND Record_Role = '04' AND Record_Person = (SELECT USD006 FROM BASUSD WHERE USD001= @account) --部門職務
            
            UNION

            SELECT Record_id FROM dk_Record
            LEFT JOIN dk_Forms ON dk_Forms.Forms_id = dk_Record.Form_Id
            LEFT JOIN BASUSD ON BASUSD.USD001 = dk_Record.Record_Apply
            WHERE Record_Result = 0 AND Record_CanCheck = 1 AND Record_Role = '05' AND Record_Person = @account --部門成員

            UNION

            SELECT Record_id FROM dk_Record
            LEFT JOIN dk_Forms ON dk_Forms.Forms_id = dk_Record.Form_Id
            LEFT JOIN BASUSD ON BASUSD.USD001 = dk_Record.Record_Apply
            WHERE Record_Result = 0 AND Record_CanCheck = 1 AND Record_Role = '06' AND Record_Person = @account --員工

            UNION

            SELECT Record_id FROM dk_Record
            LEFT JOIN dk_Forms ON dk_Forms.Forms_id = dk_Record.Form_Id
            LEFT JOIN BASUSD ON BASUSD.USD001 = dk_Record.Record_Apply
            WHERE Record_Result = 0 AND Record_CanCheck = 1 AND Record_Substitute = @account --代理人
            )AS A" + sql;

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
        /// 載入[首頁]頁碼
        /// </summary>
        /// <param name="total">全部筆數</param>
        /// <param name="sizepg">當前分頁筆數</param>
        /// <param name="Page">目前頁碼</param>
        /// <param name="url_st">頁碼參數</param>
        /// <param name="WePageName">頁面名稱</param>
        /// <param name="Liter_Page">擺放[頁碼的容器]</param>
        /// <param name="getFormName">單別</param>
        public void Load_IndexPage(int total, int sizepg, int Page, string url_st, string WePageName, Literal Liter_Page, string getKey)
        {
        // === HÀM TRỢ GIÚP ĐỂ TẠO URL CHÍNH XÁC ===
        string BuildUrlForPage1(int pageNum)
        {
            var q = HttpUtility.ParseQueryString(string.Empty);
            q["Page1"] = pageNum.ToString();
            q["size1"] = sizepg.ToString();
            q["key"] = getKey;

            // Quan trọng: Giữ lại trạng thái của lưới 2
            q["Page2"] = thisPage2.ToString();
            q["size2"] = DropDownPageSize2.SelectedValue;

            return BuildCorrectUrl(q);
        }
        // === KẾT THÚC HÀM TRỢ GIÚP ===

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
                    //page_St += "  <a class='page-link bg-transparent' href='" + WePageName + "?Page1=" + (Page - 1) + "&key=" + url_getKey + "&Page2=" + thisPage2 + "'>";
                page_St += $"  <a class='page-link bg-transparent' href='{BuildUrlForPage1(Page - 1)}'>";
                page_St += "    <i class='fas fa-angle-double-left me-2'>Previous</i>";
                    page_St += "  </a>";
                    page_St += "</li>";
                }
                else
                {
                    page_St += "<li class='page-item disabled'>";
                    //page_St += "  <a class='page-link bg-transparent' href='" + WePageName + "?Page1=" + (Page - 1) + "&key=" + url_getKey + "&Page2=" + thisPage2 + "'>";
                page_St += "  <a class='page-link bg-transparent' href='javascript:void(0);'>";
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
                        //page_St += "  <a class='page-link bg-transparent' href='" + WePageName + "?Page1=" + i + "&key=" + url_getKey + "&Page2=" + thisPage2 + "'>" + i + "</a>";
                    page_St += $"  <a class='page-link bg-transparent' href='{BuildUrlForPage1(i)}'>{i}</a></li>";
                    page_St += "</li>";
                    }
                }
                // '↑↑page 內容==========================
                // '↑↑頁碼內容值====================================================================================================




                if (Page < pagecount)
                {
                    page_St += "<li class='page-item'>";
                    //page_St += "  <a class='page-link bg-transparent' href='" + WePageName + "?Page1=" + (Page + 1) + "&key=" + url_getKey + "&Page2=" + thisPage2 + "'>";
                page_St += $"  <a class='page-link bg-transparent' href='{BuildUrlForPage1(Page + 1)}'>";
                page_St += "    <i class='fas fa-angle-double-right ms-2'>Next</i>";
                    page_St += "  </a>";
                    page_St += "</li>";
                }
                else
                {
                    page_St += "<li class='page-item disabled'>";
                    //page_St += "  <a class='page-link bg-transparent' href='" + WePageName + "?Page1=" + (Page + 1) + "&key=" + url_getKey + "&Page2=" + thisPage2 + "'>";
                page_St += "  <a class='page-link bg-transparent' href='javascript:void(0);'>";
                page_St += "    <i class='fas fa-angle-double-right ms-2'>Next</i>";
                    page_St += "  </a>";
                    page_St += "</li>";
                }


                Liter_Page.Text = page_St.ToString();
            }
            else if (Page <= 0)
            {
                //HttpContext.Current.Response.Redirect("" + WePageName + "?Page1=1&key=" + url_getKey + "&Page2=" + thisPage2 + url_st);
            HttpContext.Current.Response.Redirect(BuildUrlForPage1(pagecount));

        }
            else if (Page > pagecount)
            {
            //HttpContext.Current.Response.Redirect("" + WePageName + "/" + pagecount + url_st);
            HttpContext.Current.Response.Redirect(BuildUrlForPage1(pagecount));
        }

        }


        /// <summary>
        /// 載入[首頁]列表資訊
        /// </summary>
        /// <param name="searchKey">查詢關鍵字</param>
        public string Load_IndexList2(string searchKey)
        {
            string d1_st = "";

            // '↓取得分頁的號碼=======================
            //int Page = 1;
            //if (Request["Page"] != null)
            //{
            //    Page = Convert.ToInt16(tools.injection(Request["Page"], "", 1, "", 0, 1, 1));
            //}

            //Index_PageSize = Convert.ToInt16(DropDownPageSize2.SelectedValue);

            // '↑取得分頁的號碼=======================
            //string API_Domain = P_APIInfo.UrlInfo(7); //API網域
            //string sendUrl = API_Domain + "API/AuthorList.aspx";

            //StringBuilder postDataSb = new StringBuilder();
            //postDataSb.Append(" { ");
            //postDataSb.Append("  \"PageSize\": " + Index_PageSize + ", ");
            //postDataSb.Append("  \"Page\": " + thisPage2 + " ");
            //postDataSb.Append(" } ");

            //string resultString = F_httpPost.get_RemoteDataHttpStatus(sendUrl, "application/json; charset=UTF-8", "", postDataSb.ToString(), "POST", "200");
            //string resultString = Load_Index2(thisPage2.ToString(), Index_PageSize.ToString(), searchKey).ToString();
        string resultString = Load_Index2(thisPage2.ToString(), PageSize2.ToString(), searchKey).ToString();


        string Status = ""; // '取得狀態；Success 為成功、Fail 為失敗
            //string Desc = ""; // '失敗原因
            //string PageSize = ""; // '每頁筆數
            string Total = ""; // '總筆數

            ////string OutSN_st = ""; // '要過濾的ID
            if (resultString != "")
            {
                JObject json = JObject.Parse(resultString);
                Status = json["Status"] == null ? "" : json["Status"].ToString(); //取得狀態；Success 為成功、Fail 為失敗
                //Desc = json["Desc"] == null ? "" : json["Desc"].ToString(); //失敗原因

                //PageSize = json["PageSize"] == null ? "" : json["PageSize"].ToString(); // '每頁筆數
                //Total = json["Total"] == null ? "0" : json["Total"].ToString(); // '總筆數

                if (Status == "Success")
                {
                Total = json["Total"] == null ? "0" : json["Total"].ToString();
                JToken ITEM_ar = json["ITEM"];
                    if (ITEM_ar.Count() > 0)
                    {
                        foreach (var item in json["ITEM"].Children())
                        {
                            string Forms_Name = item["Forms_Name"] == null ? "" : item["Forms_Name"].ToString();
                            string Forms_Table = item["Forms_Table"] == null ? "" : item["Forms_Table"].ToString();
                            string Form_No = item["Form_No"] == null ? "" : item["Form_No"].ToString();
                            string Subject = item["Subject"] == null ? "" : item["Subject"].ToString();
                            string Record_Update_User = item["Record_Update_User"] == null ? "" : item["Record_Update_User"].ToString();
                            string Record_UpdateDate = item["Record_UpdateDate"] == null ? "" : item["Record_UpdateDate"].ToString();
                            string BackFrom = item["BackFrom"] == null ? "" : item["BackFrom"].ToString();

                            DateTime uDate = Convert.ToDateTime(Record_UpdateDate);
                            Record_UpdateDate = uDate.ToString("yyyy/MM/dd HH:mm:ss");

                            string level = "";
                            //level = "第" + BackFrom.Substring(0, 2) + "關 <span class=\"text-danger fw-bolder\">退回</span>";
                            if (!string.IsNullOrEmpty(BackFrom) && BackFrom.Length >= 2)
                            {
                                level = "第" + BackFrom.Substring(0, 2) + "關 <span class=\"text-danger fw-bolder\">退回</span>";
                            }

                            d1_st = d1_st + "<tr>";
                            d1_st = d1_st + "<td>內部簽核作業</td>";
                            d1_st = d1_st + "<td>" + Forms_Name + "</td>";
                            //d1_st = d1_st + "<td><a href = \"Requisitions.aspx?form=" + Forms_Table + "&id=" + Form_No + "&forCheck=" + Record_Check + "&recordId=" + Record_id + "\" class=\"listStyle forms\">" + Form_No + "</a></td>";
                            d1_st = d1_st + "<td><a class=\"listStyle forms\">" + Form_No + "</a></td>";
                            d1_st = d1_st + "<td>" + level + "</td>";
                            d1_st = d1_st + "<td>" + Record_Update_User + "</td>";
                            d1_st = d1_st + "<td>" + Subject + "</td>";
                            d1_st = d1_st + "<td>" + uDate + "</td>";
                            d1_st = d1_st + "<td class=\"tableName\" style=\"display:none;\">" + Forms_Table + "</td>";
                            d1_st = d1_st + "</tr>";
                        }
                    }

                    string url_st = "";

                    int CurrentPage = 1;
                    if (Request["Page2"] != null)
                    {
                        CurrentPage = Convert.ToInt16(tools.injection(Request["Page2"], "", 1, "", 0, 1, 1));
                    }

                //Load_IndexPage2(Convert.ToInt32(Total), PageSize2, thisPage2, "index.aspx", this.Lit_IndexPage2, searchKey);
                //Load_IndexPage2(Convert.ToInt16(Total), Index_PageSize, CurrentPage, url_st, "index.aspx", this.Lit_IndexPage2, searchKey); // 載入[首頁]頁碼
                Load_IndexPage2(Convert.ToInt32(Total), PageSize2, thisPage2, url_st, "index.aspx", this.Lit_IndexPage2, searchKey);
            }
            }

            return d1_st;
        }


        /// <summary>
        /// 載入[首頁列表]
        /// </summary>
        /// <param name="Page">資料筆數</param>
        /// <param name="PageSize">頁碼</param>
        /// <param name="searchKey">查詢關鍵字</param>
        public JObject Load_Index2(string Page, string PageSize, string searchKey)
        {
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
            SELECT Forms_Name,dk_Forms.Forms_Table,Form_No,Subject='',

                (SELECT Top 1 USD002 Record_Update_User
                FROM dk_Record
	            LEFT JOIN BASUSD ON BASUSD.USD001 = dk_Record.Record_Update_User
                WHERE Record_Result = 2 AND Form_No = R.Form_No AND Form_Id = R.Form_Id ORDER BY Record_id)Record_Update_User,

                (SELECT Top 1 Record_UpdateDate
                FROM dk_Record
                WHERE Record_Result = 2 AND Form_No = R.Form_No AND Form_Id = R.Form_Id ORDER BY Record_id)Record_UpdateDate,

                (SELECT Top 1 Record_Level
                FROM dk_Record
                WHERE Record_Result = 2 AND Form_No = R.Form_No AND Form_Id = R.Form_Id AND LEN(Record_BackLevel) > 0 ORDER BY Record_id)BackFrom

            FROM dk_Record R
            LEFT JOIN dk_Forms ON dk_Forms.Forms_id = R.Form_Id
            LEFT JOIN BASUSD S ON S.USD001 = R.Record_Substitute
            WHERE Record_Apply = @account
            AND   R.Record_Result = 2
            GROUP BY Form_Id,Forms_Name,dk_Forms.Forms_Table,Form_No,S.USD002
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

                string d2_sql = "SELECT Subject FROM " + table + " WHERE Form_No = @Form_No";

                DB_Action d2 = new DB_Action();
                d2.SQL_command = d2_sql;
                d2.Paramet_cm.Clear();
                d2.Paramet_cm.Add("@Form_No", formNo);
                d2.DB_dr = d2.DataReaderDB_parameters(d2.SQL_command, d2.Paramet_cm);
                while (d2.DB_dr.Read())
                {
                    postlist_item.Add("Subject", d2.DB_dr["Subject"].ToString());
                }
            d2.DataReader_Dispose(); // Thêm dòng này

            postlist_item.Add("Forms_Name", d1.DB_dr["Forms_Name"].ToString());
                postlist_item.Add("Forms_Table", d1.DB_dr["Forms_Table"].ToString());
                postlist_item.Add("Form_No", d1.DB_dr["Form_No"].ToString());
                postlist_item.Add("Record_Update_User", d1.DB_dr["Record_Update_User"].ToString());
                postlist_item.Add("Record_UpdateDate", d1.DB_dr["Record_UpdateDate"].ToString());
                postlist_item.Add("BackFrom", d1.DB_dr["BackFrom"].ToString());
                postlist_arr2.Add(postlist_item);
            }
            d1.DataReader_Dispose();

            if (d1_count > 0)
            {
                postlist_obj2.Add("Status", "Success");
                postlist_obj2.Add("Desc", "");
                postlist_obj2.Add("PageSize", PageSize); //每頁筆數
                postlist_obj2.Add("Total", Load_IndexTotal2(Page, PageSize, searchKey)); //總筆數
                postlist_obj2.Add("ITEM", postlist_arr2);
            }
            else
            {
                postlist_obj2.Add("Status", "Fail");
                postlist_obj2.Add("Desc", "無資料!");
            }

            return postlist_obj2;
        }


        /// <summary>
        /// 載入[首頁總筆數]
        /// </summary>
        /// <param name="Page">頁碼</param>
        /// <param name="PageSize">每頁筆數</param>
        /// <param name="searchKey">查詢關鍵字</param>
        public string Load_IndexTotal2(string Page, string PageSize, string searchKey)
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
            SELECT COUNT(A.Form_No)total FROM
            (
                SELECT Forms_Name,dk_Forms.Forms_Table,Form_No,Subject=''

                FROM dk_Record R
                LEFT JOIN dk_Forms ON dk_Forms.Forms_id = R.Form_Id
                LEFT JOIN BASUSD S ON S.USD001 = R.Record_Substitute
                WHERE Record_Apply = @account
                AND   R.Record_Result = 2
                GROUP BY Form_Id,Forms_Name,dk_Forms.Forms_Table,Form_No,S.USD002
            )A" + sql;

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
        /// 載入[首頁]頁碼
        /// </summary>
        /// <param name="total">全部筆數</param>
        /// <param name="sizepg">當前分頁筆數</param>
        /// <param name="Page">目前頁碼</param>
        /// <param name="url_st">頁碼參數</param>
        /// <param name="WePageName">頁面名稱</param>
        /// <param name="Liter_Page">擺放[頁碼的容器]</param>
        /// <param name="getFormName">單別</param>
        public void Load_IndexPage2(int total, int sizepg, int Page, string url_st, string WePageName, Literal Liter_Page, string getKey)
        {
        // === HÀM TRỢ GIÚP ĐỂ TẠO URL CHÍNH XÁC ===
        string BuildUrlForPage2(int pageNum)
        {
            var q = HttpUtility.ParseQueryString(string.Empty);
            q["Page2"] = pageNum.ToString();
            q["size2"] = sizepg.ToString();
            q["key"] = getKey;

            // Quan trọng: Giữ lại trạng thái của lưới 1
            q["Page1"] = thisPage1.ToString();
            q["size1"] = DropDownPageSize.SelectedValue;

            return BuildCorrectUrl(q);
        }
        // === KẾT THÚC HÀM TRỢ GIÚP ===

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
                    //page_St += "  <a class='page-link bg-transparent' href='" + WePageName + "?Page1=" + thisPage1 + "&key=" + url_getKey + "&Page2=" + (Page - 1) + "'>";
                page_St += $"  <a class='page-link bg-transparent' href='{BuildUrlForPage2(Page - 1)}'>";
                page_St += "    <i class='fas fa-angle-double-left me-2'>Previous</i>";
                    page_St += "  </a>";
                    page_St += "</li>";
                }
                else
                {
                    page_St += "<li class='page-item disabled'>";
                    //page_St += "  <a class='page-link bg-transparent' href='" + WePageName + "?Page1=" + thisPage1 + "&key=" + url_getKey + "&Page2=" + (Page - 1) + "'>";
                page_St += "  <a class='page-link bg-transparent' href='javascript:void(0);'>";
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
                        //page_St += "  <a class='page-link bg-transparent' href='" + WePageName + "?Page1=" + thisPage1 + "&key=" + url_getKey + "&Page2=" + i + "'>" + i + "</a>";
                    page_St += $"  <a class='page-link bg-transparent' href='{BuildUrlForPage2(i)}'>{i}</a></li>";
                    page_St += "</li>";
                    }
                }
                // '↑↑page 內容==========================
                // '↑↑頁碼內容值====================================================================================================




                if (Page < pagecount)
                {
                    page_St += "<li class='page-item'>";
                    //page_St += "  <a class='page-link bg-transparent' href='" + WePageName + "?Page1=" + thisPage1 + "&key=" + url_getKey + "&Page2=" + (Page + 1) + "'>";
                page_St += $"  <a class='page-link bg-transparent' href='{BuildUrlForPage2(Page + 1)}'>";
                page_St += "    <i class='fas fa-angle-double-right ms-2'>Next</i>";
                    page_St += "  </a>";
                    page_St += "</li>";
                }
                else
                {
                    page_St += "<li class='page-item disabled'>";
                    //page_St += "  <a class='page-link bg-transparent' href='" + WePageName + "?Page1=" + thisPage1 + "&key=" + url_getKey + "&Page2=" + (Page + 1) + "'>";
                page_St += "  <a class='page-link bg-transparent' href='javascript:void(0);'>";
                page_St += "    <i class='fas fa-angle-double-right ms-2'>Next</i>";
                    page_St += "  </a>";
                    page_St += "</li>";
                }


                Liter_Page.Text = page_St.ToString();
            }
            else if (Page <= 0)
            {
                //HttpContext.Current.Response.Redirect("" + WePageName + "?Page1=" + thisPage1 + "&key=" + url_getKey + "&Page2=1" + url_st);
            HttpContext.Current.Response.Redirect(BuildUrlForPage2(pagecount));
        }
            else if (Page > pagecount)
            {
            //HttpContext.Current.Response.Redirect("" + WePageName + "/" + pagecount + url_st);
            HttpContext.Current.Response.Redirect(BuildUrlForPage2(pagecount));
        }

        }


        /// <summary>
        /// [首頁]查詢
        /// </summary>
        protected void Search(object sender, EventArgs e)
        {
        //return;
        //string searchKey = SearchTitle.Text;
        //if (Request["Page1"] != null)
        //{
        //    if (Request["Page1"] != null)
        //    {
        //        thisPage1 = Convert.ToInt16(tools.injection(Request["Page1"], "", 1, "", 0, 1, 1));
        //    }
        //}
        //if (Request["Page2"] != null)
        //{
        //    if (Request["Page2"] != null)
        //    {
        //        thisPage1 = Convert.ToInt16(tools.injection(Request["Page2"], "", 1, "", 0, 1, 1));
        //    }
        //}
        //thisPage1 = 1;
        //thisPage2 = 1;
        //this.Lit_Index.Text = Load_IndexList(searchKey); //載入[首頁]列表資訊
        //SearchTitle.Text = searchKey;
        // Hàm này nên được kích hoạt bởi một nút bấm, không phải từ Page_Load
        // Nó sẽ xây dựng URL mới và redirect, tương tự như DropDownList_Changed
        var q = HttpUtility.ParseQueryString(string.Empty);

        // Reset cả hai lưới về trang 1 khi tìm kiếm
        q["Page1"] = "1";
        q["Page2"] = "1";

        // Lấy key từ control (ví dụ: một TextBox tên là SearchTitle)
        // q["key"] = SearchTitle.Text?.Trim() ?? ""; 

        // Giữ lại PageSize hiện tại
        q["size1"] = DropDownPageSize.SelectedValue;
        q["size2"] = DropDownPageSize2.SelectedValue;

        Response.Redirect(BuildCorrectUrl(q));
    }


    /// <summary>
    /// Xử lý sự kiện thay đổi PageSize cho Lưới 1
    /// </summary>
    protected void DropDownPageSize_SelectedIndexChanged(object sender, EventArgs e)
    {
        var q = HttpUtility.ParseQueryString(string.Empty);
        q["Page1"] = "1"; // Khi đổi size thì quay về trang 1
        q["size1"] = DropDownPageSize.SelectedValue;
        q["key"] = Request["key"] ?? ""; // Giữ lại key

        // Giữ lại trạng thái của lưới 2
        q["Page2"] = thisPage2.ToString();
        q["size2"] = DropDownPageSize2.SelectedValue;

        string correctUrl = BuildCorrectUrl(q);
        Response.Redirect(correctUrl, true);
    }

    /// <summary>
    /// Xử lý sự kiện thay đổi PageSize cho Lưới 2
    /// </summary>
    protected void DropDownPageSize2_SelectedIndexChanged(object sender, EventArgs e)
    {
        var q = HttpUtility.ParseQueryString(string.Empty);
        q["Page2"] = "1"; // Khi đổi size thì quay về trang 1
        q["size2"] = DropDownPageSize2.SelectedValue;
        q["key"] = Request["key"] ?? ""; // Giữ lại key

        // Giữ lại trạng thái của lưới 1
        q["Page1"] = thisPage1.ToString();
        q["size1"] = DropDownPageSize.SelectedValue;

        string correctUrl = BuildCorrectUrl(q);
        Response.Redirect(correctUrl, true);
    }


    /// <summary>
    /// Hàm tiện ích để xây dựng URL chính xác, hoạt động trên cả localhost và production
    /// </summary>
    //private string BuildCorrectUrl(System.Collections.Specialized.NameValueCollection queryStringCollection)
    //{
    //    // --> Cách mới:
    //    // 1️⃣ Lấy scheme thực (ưu tiên lấy từ reverse proxy → ngrok, cloudflare, nginx...)
    //    string scheme = Request.Headers["X-Forwarded-Proto"] ?? Request.Url.Scheme;

    //    // 2️⃣ Lấy authority thực (IP/host + port)
    //    // X-Forwarded-Host nếu có → dùng cho proxy
    //    string authority = Request.Headers["X-Forwarded-Host"] ?? Request.Url.Authority;

    //    string prefixPath = ConfigurationManager.AppSettings["appendStr"];
    //    if (!string.IsNullOrEmpty(prefixPath))
    //    {
    //        prefixPath = "/" + prefixPath.Trim('/') + "/";
    //    }
    //    else
    //    {
    //        prefixPath = "/";
    //    }

    //    string pageFileName = Path.GetFileName(Request.Path);
    //    string fullPath = prefixPath + pageFileName;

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
