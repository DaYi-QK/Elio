using Newtonsoft.Json.Linq;
//using OlympusProject.App_Code;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;


public partial class Requisitions_List : System.Web.UI.Page
{
    tool tools = new tool();
    Now_date time_st = new Now_date();
    JArray postlist_arr = new JArray();  //postlist的值為陣列
    JObject postlist_obj = new JObject();  //最外層物件之後會設定一個名為postlist的key

    public int Forms_PageSize = 10; //預設筆數
    public List<string> columnList = new List<string>();

    public int thisPage = 1;//預設頁碼
    protected void Page_Load(object sender, EventArgs e)
    {
        //if (!IsPostBack)
        //{
        //    if (Request["form"] != null)
        //    {
        //        string getFormName = "";
        //        if (Request["form"] != null)
        //        {
        //            getFormName = tools.injection(Request["form"], "", 1, "", 0, 1, 1).ToString();
        //        if (getFormName != "")
        //        {
        //            Load_SearchList(getFormName);
        //            Lit_Forms.Text = Load_Formslist(getFormName, "", ""); //載入[表單]列表資訊
        //        }
        //        }
        //        //SearchTitle.Text = getFormName;
        //    }
        //    else
        //    {
        //        //Lit_Forms.Text = Load_Formslist(""); //載入[表單]列表資訊
        //    }
        //}
        // 1) Lấy FormName từ querystring
        var formName = Request["form"];
        if (string.IsNullOrEmpty(formName))
        {
            // Tùy bạn: có thể show message "缺少單別" rồi return
            return;
        }

        if (!IsPostBack)
        {
            var qsSize = Request["size"];
            if (!string.IsNullOrEmpty(qsSize) &&
                DropDownPageSize.Items.FindByValue(qsSize) != null)
            {
                DropDownPageSize.SelectedValue = qsSize;
            }

            var searchKey = Request["key"] ?? "";
            SearchTitle.Text = searchKey;

            // Đừng quên load danh sách cột tìm kiếm
            Load_SearchList(formName);
        }

        if (!int.TryParse(Request["Page"], out thisPage) || thisPage < 1)
            thisPage = 1;

        // 2) Dùng formName làm tên table, key là từ khóa tìm kiếm
        var key = SearchTitle.Text?.Trim() ?? "";
        var column = SearchList.SelectedValue ?? "";

        Lit_Forms.Text = Load_Formslist(formName, column, key);
    }


    /// <summary>
    /// 載入[表單]列表資訊
    /// </summary>
    /// <param name="getFormName">單別</param>
    /// <param name="getColumn">查詢類別</param>
    /// <param name="getKey">查詢關鍵字</param>
    public string Load_Formslist(string getFormName, string getColumn, string getKey)
    {
        string d1_st = "";

        // '↓取得分頁的號碼=======================
        int Page = 1;
        if (Request["Page"] != null)
        {
            Page = Convert.ToInt16(tools.injection(Request["Page"], "", 1, "", 0, 1, 1));
        }

        Forms_PageSize = Convert.ToInt16(DropDownPageSize.SelectedValue);

        // '↑取得分頁的號碼=======================
        //string API_Domain = P_APIInfo.UrlInfo(7); //API網域
        //string sendUrl = API_Domain + "API/AuthorList.aspx";

        StringBuilder postDataSb = new StringBuilder();
        postDataSb.Append(" { ");
        postDataSb.Append("  \"PageSize\": " + Forms_PageSize + ", ");
        postDataSb.Append("  \"Page\": " + Page + " ");
        postDataSb.Append(" } ");

        //string resultString = F_httpPost.get_RemoteDataHttpStatus(sendUrl, "application/json; charset=UTF-8", "", postDataSb.ToString(), "POST", "200");
        string resultString = Load_Forms(Page.ToString(), Forms_PageSize.ToString(), getFormName, getColumn, getKey).ToString();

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
                        string No = item["No"] == null ? "" : item["No"].ToString();
                        string Subject = item["Subject"] == null ? "" : item["Subject"].ToString();
                        string Importance = item["Importance"] == null ? "" : item["Importance"].ToString();
                        string Form_State = item["Form_State"] == null ? "" : item["Form_State"].ToString();
                        string CreateDate = item["CreateDate"] == null ? "" : item["CreateDate"].ToString();
                        string Update_User = item["Update_User"] == null ? "" : item["Update_User"].ToString();
                        string UpdateDate = item["UpdateDate"] == null ? "" : item["UpdateDate"].ToString();
                        string Is_Send = item["Form_IsSend"] == null ? "" : item["Form_IsSend"].ToString();
                        string Is_Delete = item["Form_IsDelete"] == null ? "" : item["Form_IsDelete"].ToString();
                        string id = item["id"] == null ? "" : item["id"].ToString();

                        string state = "";
                        DateTime cDate = Convert.ToDateTime(CreateDate);
                        CreateDate = cDate.ToString("yyyy/MM/dd HH:mm:ss");
                        DateTime uDate = Convert.ToDateTime(UpdateDate);
                        UpdateDate = uDate.ToString("yyyy/MM/dd HH:mm:ss");

                        switch (Importance)
                        {
                            case "1":
                                Importance = "低";
                                break;
                            case "2":
                                Importance = "普通";
                                break;
                            case "3":
                                Importance = "高";
                                break;
                            default:
                                break;
                        }

                        switch (Form_State)
                        {
                            case "1":
                                state = "暫存";
                                break;

                            case "2":
                                state = "申請中";
                                break;

                            case "3":
                                state = "簽核中";
                                break;

                            case "4":
                                state = "退簽中";
                                break;

                            case "5":
                                state = "退回申請人";
                                break;

                            case "6":
                                state = "作廢";
                                break;

                            case "7":
                                state = "結案";
                                break;

                            default:
                                break;
                        }

                        d1_st = d1_st + "<tr>";
                        d1_st = d1_st + "<td><a href = \"Requisitions.aspx?form=" + getFormName + "&id=" + No + "&state=" + Form_State + "\" class=\"listStyle\">" + No + "</a></td>";
                        d1_st = d1_st + "<td>" + Subject + "</td>";
                        d1_st = d1_st + "<td>" + Importance + "</td>";
                        d1_st = d1_st + "<td>" + CreateDate + "</td>";
                        d1_st = d1_st + "<td>" + Update_User + "</td>";
                        d1_st = d1_st + "<td>" + UpdateDate + "</td>";
                        d1_st = d1_st + "<td>" + state + "</td>";
                        d1_st = d1_st + "</tr>";
                    }
                }

                string url_st = "";

                int CurrentPage = 1;
                if (Request["Page"] != null)
                {
                    CurrentPage = Convert.ToInt16(tools.injection(Request["Page"], "", 1, "", 0, 1, 1));
                }


                Load_FormsPage(Convert.ToInt16(Total), Forms_PageSize, CurrentPage, url_st, "Requisitions_List.aspx", this.Lit_FormsPage, getFormName); // 載入[表單]頁碼
            }
        }

        return d1_st;
    }


    /// <summary>
    /// 載入[表單列表]
    /// </summary>
    /// <param name="Page">資料筆數</param>
    /// <param name="PageSize">頁碼</param>
    /// <param name="FormName">查詢單別</param>
    /// <param name="SearchColumn">查詢類別</param>
    /// <param name="SearchKey">查詢關鍵字</param>
    public JObject Load_Forms(string Page, string PageSize, string FormName, string SearchColumn, string SearchKey)
    {
        // reset
        postlist_arr = new JArray();
        postlist_obj = new JObject();

        string sql = "";

        try
        {
            if (SearchColumn == "Importance")
            {
                sql += " AND " + SearchColumn + " LIKE '%' + @SearchKey +'%'";
            }
            else
            {
                if (columnList.Count > 0)
                {
                    if (SearchColumn == "" && SearchKey != "")
                    {
                        sql += "AND (";

                        for (int i = 0; i < columnList.Count; i++)
                        {
                            sql += columnList[i].ToString() + " LIKE '%' + @SearchKey + '%' OR ";
                        }
                        sql = sql.Substring(0, sql.Length - 3);
                        sql += ") ";
                    }
                    else if (SearchColumn != "" && SearchKey != "")
                    {
                        sql += " AND " + SearchColumn + " LIKE '%' + @SearchKey +'%'";
                    }
                }
            }

            string d1_sql = "";
            //d1_sql = @"
            //SELECT * FROM " + FormName + @"
            //WHERE 1=1" + sql + @"
            //ORDER BY Form_No DESC
            //OFFSET " + Convert.ToInt16(PageSize) * (Convert.ToInt16(Page) - 1) + @" ROWS
            //FETCH FIRST " + PageSize + " ROWS ONLY";

            d1_sql = $@"
            SELECT * FROM [{FormName}]
            WHERE 1=1 {sql}
            ORDER BY Form_No DESC
            OFFSET {Convert.ToInt32(PageSize) * (Convert.ToInt32(Page) - 1)} ROWS
            FETCH NEXT {Convert.ToInt32(PageSize)} ROWS ONLY;";

            int d1_count = 0;
            DB_Action d1 = new DB_Action();
            d1.SQL_command = d1_sql;
            d1.Paramet_cm.Clear();
            d1.Paramet_cm.Add("@FormName", FormName);
            d1.Paramet_cm.Add("@SearchKey", SearchKey);
            d1.DB_dr = d1.DataReaderDB_parameters(d1.SQL_command, d1.Paramet_cm);
            while (d1.DB_dr.Read())
            {
                d1_count += 1;
                string formID = FormName + "_id";



                JObject postlist_item = new JObject();
                postlist_item.Add("No", d1.DB_dr["Form_No"].ToString());
                postlist_item.Add("Subject", d1.DB_dr["Subject"].ToString());
                postlist_item.Add("Importance", d1.DB_dr["Importance"].ToString());
                postlist_item.Add("Form_State", d1.DB_dr["Form_State"].ToString());
                postlist_item.Add("CreateDate", d1.DB_dr["Form_CreateDate"].ToString());
                postlist_item.Add("Update_User", d1.DB_dr["Form_Update_User"].ToString());
                postlist_item.Add("UpdateDate", d1.DB_dr["Form_UpdateDate"].ToString());
                postlist_item.Add("Form_IsSend", d1.DB_dr["Form_IsSend"].ToString());
                postlist_item.Add("Form_IsDelete", d1.DB_dr["Form_IsDelete"].ToString());
                //postlist_item.Add("id", d1.DB_dr[formID].ToString());

                // id: thử lần lượt dk_*_id, * _id, Form_Id, id
                postlist_item["id"] = GetFirstExisting(
                    d1.DB_dr,
                    FormName + "_id",
                    FormName.Replace("dk_", "") + "_id",
                    "Form_Id",
                    "id"
                );

                postlist_arr.Add(postlist_item);
            }
            d1.DataReader_Dispose();

            if (d1_count > 0)
            {
                postlist_obj.Add("Status", "Success");
                postlist_obj.Add("Desc", "");
                postlist_obj.Add("PageSize", PageSize); //每頁筆數
                postlist_obj.Add("Total", Load_FormsTotal(Page, PageSize, FormName, SearchColumn, SearchKey)); //總筆數
                postlist_obj.Add("ITEM", postlist_arr);
            }
            else
            {
                postlist_obj.Add("Status", "Fail");
                postlist_obj.Add("Desc", "無資料!");
            }

            return postlist_obj;

        }
        catch (Exception e)
        {
            postlist_obj.Add("Status", "Fail");
            postlist_obj.Add("Desc", "無資料!");

            return postlist_obj;
            throw e;
            //postlist_obj = new JObject
            //{
            //    ["Status"] = "Fail",
            //    ["Desc"] = e.Message   // tạm log lỗi
            //};
            //return postlist_obj;
        }
    }


    private bool HasColumn(IDataRecord r, string col)
    {
        for (int i = 0; i < r.FieldCount; i++)
            if (r.GetName(i).Equals(col, StringComparison.OrdinalIgnoreCase)) return true;
        return false;
    }

    private string GetFirstExisting(IDataRecord r, params string[] candidates)
    {
        foreach (var c in candidates)
            if (HasColumn(r, c)) return r[c]?.ToString() ?? "";
        return "";
    }

    /// <summary>
    /// 載入[表單]
    /// </summary>
    /// <param name="Page">頁碼</param>
    /// <param name="PageSize">每頁筆數</param>
    /// <param name="FormName">查詢單別</param>
    /// <param name="SearchColumn">查詢類別</param>
    /// <param name="SearchKey">查詢關鍵字</param>
    public string Load_FormsTotal(string Page, string PageSize, string FormName, string SearchColumn, string SearchKey)
    {
        string sql = "";

        try
        {
            if (SearchColumn == "Importance")
            {
                sql += " AND " + SearchColumn + " LIKE '%' + @SearchKey +'%'";
            }
            else
            {
                if (columnList.Count > 0)
                {
                    if (SearchColumn == "" && SearchKey != "")
                    {
                        sql += "AND (";

                        for (int i = 0; i < columnList.Count; i++)
                        {
                            sql += columnList[i].ToString() + " LIKE '%' + @SearchKey + '%' OR ";
                        }
                        sql = sql.Substring(0, sql.Length - 3);
                        sql += ") ";
                    }
                    else if (SearchColumn != "" && SearchKey != "")
                    {
                        sql += " AND " + SearchColumn + " LIKE '%' + @SearchKey +'%'";
                    }
                }
            }

            //string d1_sql = "";
            //d1_sql += " SELECT COUNT(*) AS total FROM " + FormName + " WHERE 1=1 " + sql;
            string d1_sql = $@"SELECT COUNT(*) AS total FROM [{FormName}] WHERE 1=1 {sql}";


            //string d1_st = "";
            int d1_count = 0;
            DB_Action d1 = new DB_Action();
            d1.SQL_command = d1_sql;
            d1.Paramet_cm.Clear();
            d1.Paramet_cm.Add("@FormName", FormName);
            d1.Paramet_cm.Add("@SearchKey", SearchKey);
            d1.DB_dr = d1.DataReaderDB_parameters(d1.SQL_command, d1.Paramet_cm);
            while (d1.DB_dr.Read())
                d1_count = Convert.ToInt16(d1.DB_dr["total"].ToString());
            d1.DataReader_Dispose();

            return d1_count.ToString();

        }
        catch (Exception e)
        {
            return e.Message.ToString();
            throw;
        }

    }


    /// <summary>
    /// 載入[表單]頁碼
    /// </summary>
    /// <param name="total">全部筆數</param>
    /// <param name="sizepg">當前分頁筆數</param>
    /// <param name="Page">目前頁碼</param>
    /// <param name="url_st">頁碼參數</param>
    /// <param name="WePageName">頁面名稱</param>
    /// <param name="Liter_Page">擺放[頁碼的容器]</param>
    /// <param name="getFormName">單別</param>
    public void Load_FormsPage(int total, int sizepg, int Page, string url_st, string WePageName, Literal Liter_Page, string getFormName)
    {
        // === BẮT ĐẦU SỬA ===
        // Hàm nội bộ để tạo URL chính xác
        string BuildUrlForPage(int pageNum)
        {
            //var q = HttpUtility.ParseQueryString(string.Empty);
            //q["Page"] = pageNum.ToString();
            //q["key"] = getFormName;
            //q["size"] = sizepg.ToString();
            //return BuildCorrectUrl(q);
            // Lấy query hiện tại (bao gồm form, key, column...)
            var q = HttpUtility.ParseQueryString(Request.QueryString.ToString());
            q["Page"] = pageNum.ToString();
            q["size"] = sizepg.ToString();   // hoặc giữ size cũ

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
        string url_getFormName = getFormName;

        if (Page > 0 & Page <= pagecount)
        {
            if (Page > 1)
            {
                page_St += "<li class='page-item'>";
                //page_St += "  <a class='page-link bg-transparent' href='" + WePageName + "?Page=" + (Page - 1) + "&form=" + url_getFormName + "'>";
                page_St += "  <a class='page-link bg-transparent' href='" + BuildUrlForPage(Page - 1) + "'>";
                page_St += "    <i class='fas fa-angle-double-left me-2'>Previous</i>";
                page_St += "  </a>";
                page_St += "</li>";
            }
            else
            {
                page_St += "<li class='page-item disabled'>";
                //page_St += "  <a class='page-link bg-transparent' href='" + WePageName + "?Page=" + (Page - 1) + "&form=" + url_getFormName + "'>";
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
                    //page_St += "  <a class='page-link bg-transparent' href='" + WePageName + "?Page=" + i + "&form=" + url_getFormName + "'>" + i + "</a>";
                    page_St += "  <a class='page-link bg-transparent' href='" + BuildUrlForPage(i) + "'>" + i + "</a>";
                    page_St += "</li>";
                }
            }
            // '↑↑page 內容==========================
            // '↑↑頁碼內容值====================================================================================================




            if (Page < pagecount)
            {
                page_St += "<li class='page-item'>";
                //page_St += "  <a class='page-link bg-transparent' href='" + WePageName + "?Page=" + (Page + 1) + "&form=" + url_getFormName + "'>";
                page_St += "  <a class='page-link bg-transparent' href='" + BuildUrlForPage(Page + 1) + "'>";
                page_St += "    <i class='fas fa-angle-double-right ms-2'>Next</i>";
                page_St += "  </a>";
                page_St += "</li>";
            }
            else
            {
                page_St += "<li class='page-item disabled'>";
                //page_St += "  <a class='page-link bg-transparent' href='" + WePageName + "?Page=" + (Page + 1) + "&form=" + url_getFormName + "'>";
                page_St += "  <a class='page-link bg-transparent' href='" + BuildUrlForPage(Page + 1) + "'>";
                page_St += "    <i class='fas fa-angle-double-right ms-2'>Next</i>";
                page_St += "  </a>";
                page_St += "</li>";
            }


            Liter_Page.Text = page_St.ToString();
        }
        else if (Page <= 0)
        {
            //HttpContext.Current.Response.Redirect("" + WePageName + "?Page=1&from=" + getFormName + url_st);
            HttpContext.Current.Response.Redirect(BuildUrlForPage(1));
        }
        else if (Page > pagecount)
        {
            //HttpContext.Current.Response.Redirect("" + WePageName + "/" + pagecount + url_st);
        }

    }


    /// <summary>
    /// 載入[查詢類別]清單
    /// </summary>
    protected void Load_SearchList(string FormName)
    {
        try
        {
            string d1_sql = "";
            d1_sql += @" SELECT TemplateFields_Title,TemplateFields_Name FROM dk_TemplateFields
                LEFT JOIN dk_Forms ON dk_Forms.Forms_id = dk_TemplateFields.Form_Id
                WHERE Form_Type = 1 AND TemplateFields_IsWork = 1 AND Forms_Table=@FormName 
                ORDER BY TemplateFields_Ord";

            DB_Action d1 = new DB_Action();
            d1.SQL_command = d1_sql;
            d1.Paramet_cm.Clear();
            d1.Paramet_cm.Add("@FormName", FormName);
            d1.DB_dr = d1.DataReaderDB_parameters(d1.SQL_command, d1.Paramet_cm);
            SearchList.Items.Clear();
            SearchList.Items.Add(new ListItem("請選擇", ""));
            SearchList.Items.Add(new ListItem("單號", "Form_No"));
            SearchList.Items.Add(new ListItem("主旨", "Subject"));
            SearchList.Items.Add(new ListItem("重要性", "Importance"));
            columnList.Clear();
            columnList.Add("Form_No");
            columnList.Add("Subject");
            while (d1.DB_dr.Read())
            {
                SearchList.Items.Add(new ListItem(d1.DB_dr["TemplateFields_Title"].ToString(), d1.DB_dr["TemplateFields_Name"].ToString()));
                columnList.Add(d1.DB_dr["TemplateFields_Name"].ToString());
            }
            d1.DataReader_Dispose();
        }
        catch (Exception e)
        {
            throw;
            //postlist_obj = new JObject
            //{
            //    ["Status"] = "Fail",
            //    ["Desc"] = e.Message
            //};
            //return postlist_obj;
        }

    }


    /// <summary>
    /// 表單查詢
    /// </summary>
    protected void Search(object sender, EventArgs e)
    {
        string url = HttpContext.Current.Request.Url.AbsoluteUri;
        Uri uri = new Uri(url);
        string getFormName = HttpUtility.ParseQueryString(uri.Query).Get("form");
        string getColumn = SearchList.SelectedValue.ToString();
        string getKey = SearchTitle.Text.ToString();
        Load_SearchList(getFormName);
        this.Lit_Forms.Text = Load_Formslist(getFormName, getColumn, getKey); //載入[表單]列表資訊
    }


    /// <summary>
    /// 表單[重要性]查詢 UI切換
    /// </summary>
    protected void ChangeImportance(object sender, EventArgs e)
    {
        string value = SearchList.SelectedValue.ToString();
        if (value == "Importance")
        {
            this.ImportanceList.Visible = true;
            this.SearchTitle.Visible = false;
        }
        else
        {
            this.ImportanceList.Visible = false;
            this.SearchTitle.Visible = true;
        }
    }


    /// <summary>
    /// 表單[重要性]查詢
    /// </summary>
    protected void SearchImportance(object sender, EventArgs e)
    {
        string url = HttpContext.Current.Request.Url.AbsoluteUri;
        Uri uri = new Uri(url);
        string getFormName = HttpUtility.ParseQueryString(uri.Query).Get("form");
        string getColumn = SearchList.SelectedValue.ToString();
        string getKey = ImportanceList.Text.ToString();
        this.Lit_Forms.Text = Load_Formslist(getFormName, "Importance", getKey); //載入[表單]列表資訊
    }

    // Dropdown pagination
    protected void DropDownPageSize_SelectedIndexChanged(object sender, EventArgs e)
    {
        //var q = HttpUtility.ParseQueryString(string.Empty);
        //q["Page"] = "1"; // Khi đổi size thì quay về trang 1
        //q["size"] = DropDownPageSize.SelectedValue;
        //q["key"] = SearchTitle.Text?.Trim() ?? "";

        //string correctUrl = BuildCorrectUrl(q);
        //Response.Redirect(correctUrl, true);
        var q = HttpUtility.ParseQueryString(Request.QueryString.ToString());
        q["Page"] = "1"; // đổi size thì quay về trang 1
        q["size"] = DropDownPageSize.SelectedValue;
        q["key"] = SearchTitle.Text?.Trim() ?? "";

        string correctUrl = BuildCorrectUrl(q);
        Response.Redirect(correctUrl, true);
    }


    // Đừng quên using System.IO; và using System.Configuration; ở đầu file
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
