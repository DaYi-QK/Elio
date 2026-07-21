//using OlympusProject.App_Code;
using System;
using System.Collections.Generic;
using System.Text;
using System.Web.Services;
using System.Web.UI.WebControls;
using System.Web;
using System.Xml.Linq;
using Newtonsoft.Json.Linq;
using System.Linq;


public partial class TemplateFields_List : System.Web.UI.Page
{
    tool tools = new tool();
    Now_date time_st = new Now_date();
    JArray postlist_arr = new JArray();  //postlist的值為陣列
    JObject postlist_obj = new JObject();  //最外層物件之後會設定一個名為postlist的key

    public int TemplateField_PageSize = 10; //預設筆數
    public int thisPage = 1;//預設頁碼

    protected void Page_Load(object sender, EventArgs e)
    {
        //if (!IsPostBack)
        //{
        //    if (Request["form"] != null)
        //    {
        //        string getFormName = "";
        //    if (Request["form"] != null)
        //    {
        //        getFormName = tools.injection(Request["form"], "", 1, "", 0, 1, 1).ToString();
        //    }
        //        Lit_TemplateFields.Text = Load_TemplateFieldsList(getFormName); //載入[自訂欄位]列表資訊
        //        SearchTitle.Text = getFormName;
        //    }
        //    else
        //    {
        //        Lit_TemplateFields.Text = Load_TemplateFieldsList(""); //載入[自訂欄位]列表資訊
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
        Lit_TemplateFields.Text = Load_TemplateFieldsList(effectiveKey);
    }


    /// <summary>
    /// 載入[自訂欄位]列表資訊
    /// </summary>
    /// <param name="getFormName">單別</param>
    public string Load_TemplateFieldsList(string getFormName)
    {
        string d1_st = "";

        // '↓取得分頁的號碼=======================
        int Page = 1;
        if (Request["Page"] != null)
        {
            Page = Convert.ToInt16(tools.injection(Request["Page"], "", 1, "", 0, 1, 1));
        }

        TemplateField_PageSize = Convert.ToInt16(DropDownPageSize.SelectedValue);

        // '↑取得分頁的號碼=======================
        //string API_Domain = P_APIInfo.UrlInfo(7); //API網域
        //string sendUrl = API_Domain + "API/AuthorList.aspx";

        StringBuilder postDataSb = new StringBuilder();
        postDataSb.Append(" { ");
        postDataSb.Append("  \"PageSize\": " + TemplateField_PageSize + ", ");
        postDataSb.Append("  \"Page\": " + Page + " ");
        postDataSb.Append(" } ");

        //string resultString = F_httpPost.get_RemoteDataHttpStatus(sendUrl, "application/json; charset=UTF-8", "", postDataSb.ToString(), "POST", "200");
        string resultString = Load_TemplateField(Page.ToString(), TemplateField_PageSize.ToString(), getFormName).ToString();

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
                        string Name = item["Name"] == null ? "" : item["Name"].ToString();
                        string Table = item["Table"] == null ? "" : item["Table"].ToString();
                        string CreateDate = item["CreateDate"] == null ? "" : item["CreateDate"].ToString();
                        string Update_User = item["Update_User"] == null ? "" : item["Update_User"].ToString();
                        string UpdateDate = item["UpdateDate"] == null ? "" : item["UpdateDate"].ToString();

                        DateTime cDate = Convert.ToDateTime(CreateDate);
                        CreateDate = cDate.ToString("yyyy/MM/dd HH:mm:ss");
                        DateTime uDate = Convert.ToDateTime(UpdateDate);
                        UpdateDate = uDate.ToString("yyyy/MM/dd HH:mm:ss");

                        d1_st = d1_st + "<tr>";
                        d1_st = d1_st + "<td>" + Name + "</td>";
                        d1_st = d1_st + "<td>" + Table + "</td>";
                        d1_st = d1_st + "<td>" + CreateDate + "</td>";
                        d1_st = d1_st + "<td>" + Update_User + "</td>";
                        d1_st = d1_st + "<td>" + UpdateDate + "</td>";
                        d1_st = d1_st + "<td><button type=\"button\" class=\"btn btn-sm btn-secondary btn_edit\" id=\"" + id + "\"><i class=\"fas fa-pen\"></i>自訂欄位</button></td>";


                        //檢查是否有資料表
                        string d1_sql = "";
                        d1_sql = @"SELECT COUNT(TABLE_NAME)TABLE_NAME FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = @TableName";

                        DB_Action d1 = new DB_Action();
                        d1.SQL_command = d1_sql;
                        d1.Paramet_cm.Clear();
                        d1.Paramet_cm.Add("@TableName", Table);
                        d1.DB_dr = d1.DataReaderDB_parameters(d1.SQL_command, d1.Paramet_cm);
                        while (d1.DB_dr.Read())
                        {
                            if (d1.DB_dr["TABLE_NAME"].ToString() == "0")
                            {
                                d1_st = d1_st + "<td><button type=\"button\" id=\"" + Table + "\" class=\"btn btn-sm btn-secondary create-table\"><i class=\"fas fa-plus\"></i>產生資料表</button></td>";
                                d1_st = d1_st + "<td><button type=\"button\" id=\"" + id + "\" class=\"btn btn-sm btn-secondary delete-form\"><i class=\"fa fa-trash\"></i>刪除表單</button></td>";
                            }
                            else
                            {
                                d1_st = d1_st + "<td><button type=\"button\" id=\"" + Table + "\" class=\"btn btn-sm btn-secondary alter-table\"><i class=\"fas fa-pen\"></i>更新資料表</button></td>";
                            }
                        }
                        d1.DataReader_Dispose();


                        d1_st = d1_st + "</tr>";
                    }
                }

                string url_st = "";

                int CurrentPage = 1;
                if (Request["Page"] != null)
                {
                    CurrentPage = Convert.ToInt16(tools.injection(Request["Page"], "", 1, "", 0, 1, 1));
                }


                Load_TemplateFieldsPage(Convert.ToInt16(Total), TemplateField_PageSize, CurrentPage, url_st, "TemplateFields_List.aspx", this.Lit_TemplateFieldsPage, getFormName); // 載入[自訂欄位]頁碼
            }
        }

        return d1_st;
    }


    /// <summary>
    /// 載入[自訂欄位列表]
    /// </summary>
    /// <param name="Page">資料筆數</param>
    /// <param name="PageSize">頁碼</param>
    /// <param name="FormName">查詢單別</param>
    public JObject Load_TemplateField(string Page, string PageSize, string FormName)
    {
        // reset
        postlist_arr = new JArray();
        postlist_obj = new JObject();

        string sql = "";
        if (FormName != "")
        {
            sql += " AND Forms_Name LIKE '%' + @FormName +'%'";
        }

        string d1_sql = "";
        d1_sql = @"
            SELECT * FROM dk_Forms
            WHERE 1=1" + sql + @"
            ORDER BY Forms_Name
            OFFSET " + Convert.ToInt16(PageSize) * (Convert.ToInt16(Page) - 1) + @" ROWS
            FETCH FIRST " + PageSize + " ROWS ONLY";

        int d1_count = 0;
        DB_Action d1 = new DB_Action();
        d1.SQL_command = d1_sql;
        d1.Paramet_cm.Clear();
        d1.Paramet_cm.Add("@FormName", FormName);
        d1.DB_dr = d1.DataReaderDB_parameters(d1.SQL_command, d1.Paramet_cm);
        while (d1.DB_dr.Read())
        {
            d1_count += 1;

            JObject postlist_item = new JObject();
            postlist_item.Add("id", d1.DB_dr["Forms_id"].ToString());
            postlist_item.Add("Name", d1.DB_dr["Forms_Name"].ToString());
            postlist_item.Add("Table", d1.DB_dr["Forms_Table"].ToString());
            postlist_item.Add("CreateDate", d1.DB_dr["Forms_CreateDate"].ToString());
            postlist_item.Add("Update_User", d1.DB_dr["Forms_Update_User"].ToString());
            postlist_item.Add("UpdateDate", d1.DB_dr["Forms_UpdateDate"].ToString());
            postlist_arr.Add(postlist_item);
        }
        d1.DataReader_Dispose();

        if (d1_count > 0)
        {
            postlist_obj.Add("Status", "Success");
            postlist_obj.Add("Desc", "");
            postlist_obj.Add("PageSize", PageSize); //每頁筆數
            postlist_obj.Add("Total", Load_TemplateFieldTotal(Page, PageSize, FormName)); //總筆數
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
    /// 載入[自訂欄位總筆數]
    /// </summary>
    /// <param name="Page">頁碼</param>
    /// <param name="PageSize">每頁筆數</param>
    /// <param name="FormName">查詢單別</param>
    public string Load_TemplateFieldTotal(string Page, string PageSize, string FormName)
    {
        string sql = "";
        if (FormName != "")
        {
            sql += " AND Forms_Name LIKE '%' + @FormName + '%'";
        }

        string d1_sql = "";
        d1_sql += " SELECT COUNT(*) AS total FROM dk_Forms WHERE 1=1 " + sql;

        //string d1_st = "";
        int d1_count = 0;
        DB_Action d1 = new DB_Action();
        d1.SQL_command = d1_sql;
        d1.Paramet_cm.Clear();
        d1.Paramet_cm.Add("@FormName", FormName);
        d1.DB_dr = d1.DataReaderDB_parameters(d1.SQL_command, d1.Paramet_cm);
        while (d1.DB_dr.Read())
            d1_count = Convert.ToInt16(d1.DB_dr["total"].ToString());
        d1.DataReader_Dispose();

        return d1_count.ToString();
    }


    /// <summary>
    /// 載入[自訂欄位]頁碼
    /// </summary>
    /// <param name="total">全部筆數</param>
    /// <param name="sizepg">當前分頁筆數</param>
    /// <param name="Page">目前頁碼</param>
    /// <param name="url_st">頁碼參數</param>
    /// <param name="WePageName">頁面名稱</param>
    /// <param name="Liter_Page">擺放[頁碼的容器]</param>
    /// <param name="getFormName">單別</param>
    public void Load_TemplateFieldsPage(int total, int sizepg, int Page, string url_st, string WePageName, Literal Liter_Page, string getFormName)
    {
        // === BẮT ĐẦU SỬA ===
        // Hàm nội bộ để tạo URL chính xác
        string BuildUrlForPage(int pageNum)
        {
            var q = HttpUtility.ParseQueryString(string.Empty);
            q["Page"] = pageNum.ToString();
            q["key"] = getFormName;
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
        string url_getFormName = getFormName;

        if (Page > 0 & Page <= pagecount)
        {
            if (Page > 1)
            {
                page_St += "<li class='page-item'>";
                //page_St += "  <a class='page-link bg-transparent' href='" + WePageName + "?Page=" + (Page - 1) + "&form=" + url_getFormName + "'>";
                page_St += "  <a class='page-link bg-transparent' href='" + BuildUrlForPage(Page - 1) + "'>"; // SỬA Ở ĐÂY
                page_St += "    <i class='fas fa-angle-double-left me-2'>Previous</i>";
                page_St += "  </a>";
                page_St += "</li>";
            }
            else
            {
                page_St += "<li class='page-item disabled'>";
                //page_St += "  <a class='page-link bg-transparent' href='" + WePageName + "?Page=" + (Page - 1) + "&form=" + url_getFormName + "'>";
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
                    //page_St += "  <a class='page-link bg-transparent' href='" + WePageName + "?Page=" + i + "&form=" + url_getFormName + "'>" + i + "</a>";
                    page_St += "  <a class='page-link bg-transparent' href='" + BuildUrlForPage(i) + "'>" + i + "</a>"; // SỬA Ở 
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
    /// [自訂欄位]查詢
    /// </summary>
    protected void Search(object sender, EventArgs e)
    {
        string getFormName = SearchTitle.Text;
        this.Lit_TemplateFields.Text = Load_TemplateFieldsList(getFormName); //載入[自訂欄位]列表資訊
        SearchTitle.Text = getFormName;
    }


    /// <summary>
    /// 建立[資料表]
    /// </summary>
    [WebMethod]
    public static string CreateTable(Dictionary<string, string> postData)
    {
        string tableName = postData.Values.First().ToString();
        string str = "";
        try
        {
            //檢查是否有建立欄位
            string check_sql = "";
            check_sql = @"
                SELECT COUNT(Forms_Table)Forms_Table FROM dk_TemplateFields
                LEFT JOIN dk_Forms ON dk_Forms.Forms_id = dk_TemplateFields.Form_Id
                WHERE Forms_Table = @TableName";
            DB_Action check = new DB_Action();
            check.SQL_command = check_sql;
            check.Paramet_cm.Clear();
            check.Paramet_cm.Add("@TableName", tableName);
            check.DB_dr = check.DataReaderDB_parameters(check.SQL_command, check.Paramet_cm);
            while (check.DB_dr.Read())
            {
                if (check.DB_dr["Forms_Table"].ToString() == "0")
                {
                    str = "失敗：請先建立自訂欄位";
                    return str;
                }
            }
            check.DataReader_Dispose();

            //檢查是否有資料表
            string d1_sql = "";
            d1_sql = @"SELECT COUNT(TABLE_NAME)TABLE_NAME FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = @TableName";

            DB_Action d1 = new DB_Action();
            d1.SQL_command = d1_sql;
            d1.Paramet_cm.Clear();
            d1.Paramet_cm.Add("@TableName", tableName);
            d1.DB_dr = d1.DataReaderDB_parameters(d1.SQL_command, d1.Paramet_cm);

            //固定單頭欄位
            string create_sql1 = "";
            create_sql1 += @"CREATE TABLE [dbo].[" + tableName + @"](
                [" + tableName + @"_id][int] IDENTITY(1,1) NOT NULL,
                [Form_Id] [int] NOT NULL,
                [Form_No] [nvarchar](100) NOT NULL,
                [Subject] [nvarchar](200) NOT NULL,
                [Importance] [int] NOT NULL,
                [File_Name] [nvarchar](100) ,
                [Form_State] [int] NOT NULL ," + "\n";

            while (d1.DB_dr.Read())
            {
                if (d1.DB_dr["TABLE_NAME"].ToString() == "0")
                {
                    //單頭
                    string d2_sql = "";
                    d2_sql = @"
                        SELECT TemplateFields_Name ,TemplateFields_DataType ,TemplateFields_Max ,TemplateFields_Decimal ,TemplateFields_Required
                        FROM dk_TemplateFields 
                        LEFT JOIN dk_Forms ON dk_Forms.Forms_id = dk_TemplateFields.Form_Id
                        WHERE Forms_Table = @TableName AND Form_Type = 1 ORDER BY TemplateFields_Ord";

                    bool isTEXTIMAGE_ON = false;
                    string TEXTIMAGE_ON = "";

                    DB_Action d2 = new DB_Action();
                    d2.SQL_command = d2_sql;
                    d2.Paramet_cm.Clear();
                    d2.Paramet_cm.Add("@TableName", tableName);
                    d2.DB_dr = d2.DataReaderDB_parameters(d2.SQL_command, d2.Paramet_cm);
                    while (d2.DB_dr.Read())
                    {
                        //建立單頭資料表
                        string isRequire = "";
                        string name = d2.DB_dr["TemplateFields_Name"].ToString();
                        string dataType = d2.DB_dr["TemplateFields_DataType"].ToString();
                        string max = d2.DB_dr["TemplateFields_Max"].ToString();
                        string decimal_value = d2.DB_dr["TemplateFields_Decimal"].ToString();
                        string require = d2.DB_dr["TemplateFields_Required"].ToString();

                        if (require == "1")
                        {
                            isRequire = "NOT NULL,\n";
                        }
                        else
                        {
                            isRequire = "NULL,\n";
                        }

                        switch (dataType)
                        {
                            case "1"://文字
                                if (max == "0")//不限字數
                                {
                                    create_sql1 += "[" + name + "] [ntext]" + isRequire;
                                    isTEXTIMAGE_ON = true;
                                }
                                else
                                {
                                    create_sql1 += "[" + name + "] [nvarchar](" + max + ")" + isRequire;
                                }
                                break;
                            case "2"://數字
                                create_sql1 += "[" + name + "] [numeric](" + max + ", " + decimal_value + ")" + isRequire;
                                break;
                            case "3"://日期
                                create_sql1 += "[" + name + "] [date]" + isRequire;
                                break;
                            case "4"://日期+時間
                                create_sql1 += "[" + name + "] [datetime]" + isRequire;
                                break;
                            case "5"://時間
                                create_sql1 += "[" + name + "] [time]" + isRequire;
                                break;
                            default:
                                break;
                        }
                    }
                    create_sql1 += @"
                        [Form_IsSend] [int] NOT NULL,
                        [Form_IsDelete] [int] NOT NULL,
                        [Form_CreateDate] [datetime] NOT NULL,
                        [Form_Update_User] [nvarchar](20) NOT NULL,
                        [Form_UpdateDate] [datetime] NOT NULL," + "\n";
                    d2.DataReader_Dispose();

                    if (isTEXTIMAGE_ON)
                    {
                        TEXTIMAGE_ON = "TEXTIMAGE_ON [PRIMARY]";
                    }
                    create_sql1 += @"CONSTRAINT [PK_" + tableName + @"] PRIMARY KEY CLUSTERED
                        (
                            [" + tableName + @"_id] ASC
                        )WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
                        ) ON [PRIMARY] " + TEXTIMAGE_ON;

                    DB_Action create1 = new DB_Action();
                    create1.SQL_command = create_sql1;
                    create1.Paramet_cm.Clear();
                    create1.DB_dr = create1.DataReaderDB_parameters(create1.SQL_command, create1.Paramet_cm);
                    create1.DataReader_Dispose();


                    //單身
                    string d3_sql = "";
                    string create_sql2 = "";
                    d3_sql = @"
                        SELECT TemplateFields_Name ,TemplateFields_DataType ,TemplateFields_Max ,TemplateFields_Decimal ,TemplateFields_Required
                        FROM dk_TemplateFields 
                        LEFT JOIN dk_Forms ON dk_Forms.Forms_id = dk_TemplateFields.Form_Id
                        WHERE Forms_Table = @TableName AND Form_Type = 2 ORDER BY TemplateFields_Ord";

                    isTEXTIMAGE_ON = false;
                    TEXTIMAGE_ON = "";

                    //固定單身欄位
                    create_sql2 += @"CREATE TABLE [dbo].[" + tableName + @"_D](
                        [" + tableName + @"_D_id][int] IDENTITY(1,1) NOT NULL,
                        [Form_Id] [int] NOT NULL,
                        [Form_No] [nvarchar](100) NOT NULL,
                        [Is_Edit] [int] NOT NULL," + "\n";

                    DB_Action d3 = new DB_Action();
                    d3.SQL_command = d3_sql;
                    d3.Paramet_cm.Clear();
                    d3.Paramet_cm.Add("@TableName", tableName);
                    d3.DB_dr = d3.DataReaderDB_parameters(d3.SQL_command, d3.Paramet_cm);
                    while (d3.DB_dr.Read())
                    {
                        //建立單身資料表
                        string isRequire = "";
                        string name = d3.DB_dr["TemplateFields_Name"].ToString();
                        string dataType = d3.DB_dr["TemplateFields_DataType"].ToString();
                        string max = d3.DB_dr["TemplateFields_Max"].ToString();
                        string decimal_value = d3.DB_dr["TemplateFields_Decimal"].ToString();
                        string require = d3.DB_dr["TemplateFields_Required"].ToString();

                        if (require == "1")
                        {
                            isRequire = "NOT NULL,\n";
                        }
                        else
                        {
                            isRequire = "NULL,\n";
                        }

                        switch (dataType)
                        {
                            case "1"://文字
                                if (max == "0")//不限字數
                                {
                                    create_sql2 += "[" + name + "] [ntext]" + isRequire;
                                    isTEXTIMAGE_ON = true;
                                }
                                else
                                {
                                    create_sql2 += "[" + name + "] [nvarchar](" + max + ")" + isRequire;
                                }
                                break;
                            case "2"://數字
                                create_sql2 += "[" + name + "] [numeric](" + max + ", " + decimal_value + ")" + isRequire;
                                break;
                            case "3"://日期
                                create_sql2 += "[" + name + "] [date]" + isRequire;
                                break;
                            case "4"://日期+時間
                                create_sql2 += "[" + name + "] [datetime]" + isRequire;
                                break;
                            case "5"://時間
                                create_sql2 += "[" + name + "] [time]" + isRequire;
                                break;
                            default:
                                break;
                        }
                    }

                    d3.DataReader_Dispose();

                    if (isTEXTIMAGE_ON)
                    {
                        TEXTIMAGE_ON = "TEXTIMAGE_ON [PRIMARY]";
                    }
                    create_sql2 += @"CONSTRAINT [PK_" + tableName + @"_D] PRIMARY KEY CLUSTERED
                        (
                            [" + tableName + @"_D_id] ASC
                        )WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
                        ) ON [PRIMARY] " + TEXTIMAGE_ON;

                    DB_Action create2 = new DB_Action();
                    create2.SQL_command = create_sql2;
                    create2.Paramet_cm.Clear();
                    create2.DB_dr = create2.DataReaderDB_parameters(create2.SQL_command, create2.Paramet_cm);
                    create2.DataReader_Dispose();

                    str = "產生成功";
                }
                else
                {
                    str = "失敗：資料表已存在";
                }
            }
            d1.DataReader_Dispose();

            return str;
        }
        catch (Exception e)
        {
            return e.ToString();
        }
    }


    /// <summary>
    /// 更新[資料表]
    /// </summary>
    [WebMethod]
    public static string AlterTable(Dictionary<string, string> postData)
    {
        string tableName = postData.Values.First().ToString();

        try
        {
            //單頭
            string d1_sql = "";
            d1_sql = @"
                SELECT TemplateFields_Name ,TemplateFields_DataType ,TemplateFields_Max ,TemplateFields_Decimal ,TemplateFields_Required
                FROM dk_TemplateFields 
                LEFT JOIN dk_Forms ON dk_Forms.Forms_id = dk_TemplateFields.Form_Id
                WHERE Forms_Table = @TableName AND Form_Type = 1 ORDER BY TemplateFields_Ord";

            DB_Action d1 = new DB_Action();
            d1.SQL_command = d1_sql;
            d1.Paramet_cm.Clear();
            d1.Paramet_cm.Add("@TableName", tableName);
            d1.DB_dr = d1.DataReaderDB_parameters(d1.SQL_command, d1.Paramet_cm);
            while (d1.DB_dr.Read())
            {
                string name = d1.DB_dr["TemplateFields_Name"].ToString();
                string dataType = d1.DB_dr["TemplateFields_DataType"].ToString();
                string max = d1.DB_dr["TemplateFields_Max"].ToString();
                string decimal_value = d1.DB_dr["TemplateFields_Decimal"].ToString();
                string require = d1.DB_dr["TemplateFields_Required"].ToString();

                //檢查單頭資料表
                if (CheckColumn(tableName, name))
                {
                    //更新
                    AlterColumn(tableName, name, dataType, max, decimal_value);
                }
                else
                {
                    //新增
                    AddColumn(tableName, name, dataType, max, decimal_value, require);
                }

            }
            d1.DataReader_Dispose();


            //單身
            string d2_sql = "";
            d2_sql = @"
                SELECT TemplateFields_Name ,TemplateFields_DataType ,TemplateFields_Max ,TemplateFields_Decimal ,TemplateFields_Required
                FROM dk_TemplateFields 
                LEFT JOIN dk_Forms ON dk_Forms.Forms_id = dk_TemplateFields.Form_Id
                WHERE Forms_Table = @TableName AND Form_Type = 2 ORDER BY TemplateFields_Ord";

            DB_Action d2 = new DB_Action();
            d2.SQL_command = d2_sql;
            d2.Paramet_cm.Clear();
            d2.Paramet_cm.Add("@TableName", tableName);
            d2.DB_dr = d2.DataReaderDB_parameters(d2.SQL_command, d2.Paramet_cm);
            while (d2.DB_dr.Read())
            {
                string name = d2.DB_dr["TemplateFields_Name"].ToString();
                string dataType = d2.DB_dr["TemplateFields_DataType"].ToString();
                string max = d2.DB_dr["TemplateFields_Max"].ToString();
                string decimal_value = d2.DB_dr["TemplateFields_Decimal"].ToString();
                string require = d2.DB_dr["TemplateFields_Required"].ToString();

                //檢查單身資料表
                if (CheckColumn(tableName + "_D", name))
                {
                    //更新
                    AlterColumn(tableName + "_D", name, dataType, max, decimal_value);
                }
                else
                {
                    //新增
                    AddColumn(tableName + "_D", name, dataType, max, decimal_value, require);
                }
            }
            d2.DataReader_Dispose();
            return "更新成功";
        }
        catch (Exception e)
        {
            return e.ToString();
        }
    }


    /// <summary>
    /// 檢查[資料表]
    /// </summary>
    [WebMethod]
    public static bool CheckColumn(string tableName, string columnName)
    {
        //檢查是否有資料表
        bool isCount = false;
        string d1_sql = "";
        d1_sql = @"SELECT COUNT(name)name FROM syscolumns WHERE id=(SELECT id FROM sysobjects WHERE name=@tableName) AND name=@columnName";

        DB_Action d1 = new DB_Action();
        d1.SQL_command = d1_sql;
        d1.Paramet_cm.Clear();
        d1.Paramet_cm.Add("@tableName", tableName);
        d1.Paramet_cm.Add("@columnName", columnName);
        d1.DB_dr = d1.DataReaderDB_parameters(d1.SQL_command, d1.Paramet_cm);
        while (d1.DB_dr.Read())
        {
            if (d1.DB_dr["name"].ToString() == "1")
            {
                isCount = true;
            }
        }
        d1.DataReader_Dispose();
        return isCount;
    }


    /// <summary>
    /// 更新[資料表欄位]
    /// </summary>
    [WebMethod]
    public static void AlterColumn(string tableName, string columnName, string dataType, string max, string decimal_value)
    {
        string d1_sql = "";
        d1_sql = @"ALTER TABLE " + tableName + " ALTER COLUMN " + columnName;

        switch (dataType)
        {
            case "1"://文字
                if (max == "0")//不限字數
                {
                    d1_sql += " [ntext]";
                }
                else
                {
                    d1_sql += " [nvarchar](" + max + ")";
                }
                break;
            case "2"://數字
                d1_sql += " [numeric](" + max + ", " + decimal_value + ")";
                break;
            case "3"://日期
                d1_sql += " [date]";
                break;
            case "4"://日期+時間
                d1_sql += " [datetime]";
                break;
            case "5"://時間
                d1_sql += " [time]";
                break;
            default:
                break;
        }
        DB_Action d1 = new DB_Action();
        d1.SQL_command = d1_sql;
        d1.Paramet_cm.Clear();
        d1.DB_dr = d1.DataReaderDB_parameters(d1.SQL_command, d1.Paramet_cm);

        d1.DataReader_Dispose();
    }


    /// <summary>
    /// 新增[資料表欄位]
    /// </summary>
    [WebMethod]
    public static void AddColumn(string tableName, string columnName, string dataType, string max, string decimal_value, string require)
    {
        string d1_sql = "";
        d1_sql = @"ALTER TABLE [" + tableName + "] ADD [" + columnName + "]";
        string isRequire = "";

        //資料表已建立後，新增欄位不可為NOT NULL
        //if (require == "1")
        //{
        //    isRequire = "NOT NULL";
        //}
        //else
        //{
        isRequire = "NULL";
        //}

        switch (dataType)
        {
            case "1"://文字
                if (max == "0")//不限字數
                {
                    d1_sql += " [ntext] " + isRequire;
                }
                else
                {
                    d1_sql += " [nvarchar](" + max + ") " + isRequire;
                }
                break;
            case "2"://數字
                d1_sql += " [numeric](" + max + ", " + decimal_value + ") " + isRequire;
                break;
            case "3"://日期
                d1_sql += " [date] " + isRequire;
                break;
            case "4"://日期+時間
                d1_sql += " [datetime] " + isRequire;
                break;
            case "5"://時間
                d1_sql += " [time] " + isRequire;
                break;
            default:
                break;
        }
        DB_Action d1 = new DB_Action();
        d1.SQL_command = d1_sql;
        d1.Paramet_cm.Clear();
        d1.DB_dr = d1.DataReaderDB_parameters(d1.SQL_command, d1.Paramet_cm);

        d1.DataReader_Dispose();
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
            //自訂欄位
            string d1_sql = @"SELECT COUNT(*)Count FROM dk_TemplateFields WHERE Form_Id = @Form_Id";

            DB_Action d1 = new DB_Action();
            d1.SQL_command = d1_sql;
            d1.Paramet_cm.Clear();
            d1.Paramet_cm.Add("@Form_Id", id);
            d1.DB_dr = d1.DataReaderDB_parameters(d1.SQL_command, d1.Paramet_cm);
            while (d1.DB_dr.Read())
            {
                decimal Count = Convert.ToDecimal(d1.DB_dr["Count"]);
                if (Count > 0)
                {
                    string del1_sql = @"DELETE FROM TemplateFields WHERE Form_Id = @Form_Id";

                    DB_Action del1 = new DB_Action();
                    del1.SQL_command = del1_sql;
                    del1.Paramet_cm.Clear();
                    del1.Paramet_cm.Add("@Form_Id", id);
                    del1_status = del1.DataReaderUpdateAction_Parameter(del1.SQL_command, del1.Paramet_cm, 4);
                }
            }
            d1.DataReader_Dispose();


            //自訂表單
            string d2_sql = "";
            d2_sql = @"SELECT COUNT(*)Count FROM dk_Forms WHERE Forms_id = @Forms_id";

            DB_Action d2 = new DB_Action();
            d2.SQL_command = d2_sql;
            d2.Paramet_cm.Clear();
            d2.Paramet_cm.Add("@Forms_id", id);
            d2.DB_dr = d2.DataReaderDB_parameters(d2.SQL_command, d2.Paramet_cm);
            while (d2.DB_dr.Read())
            {
                decimal Count = Convert.ToDecimal(d2.DB_dr["Count"]);
                if (Count > 0)
                {
                    string del2_sql = @"DELETE FROM Forms WHERE Forms_id = @Forms_id";

                    DB_Action del2 = new DB_Action();
                    del2.SQL_command = del2_sql;
                    del2.Paramet_cm.Clear();
                    del2.Paramet_cm.Add("@Forms_id", id);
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


    // dropdown pagination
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

}
