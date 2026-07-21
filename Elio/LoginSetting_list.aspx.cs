using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class LoginSetting_list : System.Web.UI.Page
{

    tool tools = new tool();
    Now_date time_st = new Now_date();
    JArray postlist_arr = new JArray();  //postlist的值為陣列
    JObject postlist_obj = new JObject();  //最外層物件之後會設定一個名為postlist的key

    public int Platform_PageSize = 10; //預設筆數

    public int thisPage = 1;//預設頁碼
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            if (Request["Page"] != null)
            {
                thisPage = Convert.ToInt16(tools.injection(Request["Page"], "", 1, "", 0, 1, 1));
                
            }
            Lit_Platform.Text = Load_PlatformList(); //載入[第三方登入設定]列表資訊
        }
    }

    /// <summary>
    /// 載入[第三方登入設定]列表資訊
    /// </summary>
    public string Load_PlatformList()
    {
        string d1_st = "";

        // '↓取得分頁的號碼=======================
        //int Page = 1;
        //if (Request["Page"] != null)
        //{
        //    Page = Convert.ToInt16(tools.injection(Request["Page"], "", 1, "", 0, 1, 1));
        //}

        Platform_PageSize = Convert.ToInt16(DropDownPageSize.SelectedValue);

        // '↑取得分頁的號碼=======================
        //string API_Domain = P_APIInfo.UrlInfo(7); //API網域
        //string sendUrl = API_Domain + "API/AuthorList.aspx";

        StringBuilder postDataSb = new StringBuilder();
        postDataSb.Append(" { ");
        postDataSb.Append("  \"PageSize\": " + Platform_PageSize + ", ");
        postDataSb.Append("  \"Page\": " + thisPage + " ");
        postDataSb.Append(" } ");

        //string resultString = F_httpPost.get_RemoteDataHttpStatus(sendUrl, "application/json; charset=UTF-8", "", postDataSb.ToString(), "POST", "200");
        string resultString = Load_Platform(thisPage.ToString(), Platform_PageSize.ToString()).ToString();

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
                        string Platform_ID = item["Platform_ID"] == null ? "" : item["Platform_ID"].ToString();
                        string Platform_Code = item["Platform_Code"] == null ? "" : item["Platform_Code"].ToString();
                        string Platform_Name = item["Platform_Name"] == null ? "" : item["Platform_Name"].ToString();
                        string Platform_CreateDate = item["Platform_CreateDate"] == null ? "" : item["Platform_CreateDate"].ToString();
                        string Platform_Update_User = item["Platform_Update_User"] == null ? "" : item["Platform_Update_User"].ToString();
                        string Platform_UpdateDate = item["Platform_UpdateDate"] == null ? "" : item["Platform_UpdateDate"].ToString();

                        string Platform_Updateusername = item["Platform_UpdateUserName"] == null ? "" : item["Platform_UpdateUserName"].ToString();


                        DateTime cDate = Convert.ToDateTime(Platform_CreateDate);
                        Platform_CreateDate = cDate.ToString("yyyy/MM/dd HH:mm:ss");
                        DateTime uDate = Convert.ToDateTime(Platform_UpdateDate);
                        Platform_UpdateDate = uDate.ToString("yyyy/MM/dd HH:mm:ss");

                        d1_st = d1_st + "<tr>";
                        d1_st = d1_st + "<td>" + Platform_Code + "</td>";
                        d1_st = d1_st + "<td><a href = \"LoginSetting.aspx?id=" + Platform_ID + "\" class=\"listStyle\">" + Platform_Name + "</a></td>";
                        d1_st = d1_st + "<td>" + Platform_CreateDate + "</td>";
                        d1_st = d1_st + "<td>" + Platform_Updateusername + "("+ (Platform_Update_User) +")"+ "</td>";
                        d1_st = d1_st + "<td>" + Platform_UpdateDate + "</td>";
                        d1_st = d1_st + "</tr>";

                    }
                }

                string url_st = "";

                int CurrentPage = 1;
                if (Request["Page"] != null)
                {
                    CurrentPage = Convert.ToInt16(tools.injection(Request["Page"], "", 1, "", 0, 1, 1));
                }


                Load_PlatformPage(Convert.ToInt16(Total), Platform_PageSize, CurrentPage, url_st, "/LoginSetting_list.aspx", this.Lit_PlatformPage); // 載入[第三方登入設定]頁碼
            }
        }

        return d1_st;
    }

    /// <summary>
    /// 載入[員工列表]
    /// </summary>
    /// <param name="Page">資料筆數</param>
    /// <param name="PageSize">頁碼</param>
    public JObject Load_Platform(string Page, string PageSize)
    {
        string sql = "";

        string d1_sql = "";
        d1_sql = @"
            SELECT 
                p.Platform_ID,
                p.Platform_Code,
                p.Platform_Name,
                p.Platform_CreateDate,
                p.Platform_Update_User,
                p.Platform_UpdateDate,
                u.USR002 AS Platform_UpdateUserName
            FROM tk_Platform p
            JOIN BASUSR u ON u.USR011 = p.Platform_Update_User
            WHERE p.Platform_Cate='2'" + sql + @"
            ORDER BY p.Platform_ID
            OFFSET " + Convert.ToInt16(PageSize) * (Convert.ToInt16(Page) - 1) + @" ROWS
            FETCH FIRST " + PageSize + " ROWS ONLY";

        int d1_count = 0;
        DB_Action d1 = new DB_Action();
        d1.SQL_command = d1_sql;
        d1.Paramet_cm.Clear();
        d1.DB_dr = d1.DataReaderDB_parameters(d1.SQL_command, d1.Paramet_cm);
        while (d1.DB_dr.Read())
        {
            d1_count += 1;

            JObject postlist_item = new JObject();
            postlist_item.Add("Platform_ID", d1.DB_dr["Platform_ID"].ToString());
            postlist_item.Add("Platform_Code", d1.DB_dr["Platform_Code"].ToString());
            postlist_item.Add("Platform_Name", d1.DB_dr["Platform_Name"].ToString());
            postlist_item.Add("Platform_CreateDate", d1.DB_dr["Platform_CreateDate"].ToString());
            postlist_item.Add("Platform_Update_User", d1.DB_dr["Platform_Update_User"].ToString());
            postlist_item.Add("Platform_UpdateDate", d1.DB_dr["Platform_UpdateDate"].ToString());

            postlist_item.Add("Platform_UpdateUserName", d1.DB_dr["Platform_UpdateUserName"].ToString());

            postlist_arr.Add(postlist_item);
        }
        d1.DataReader_Dispose();

        if (d1_count > 0)
        {
            postlist_obj.Add("Status", "Success");
            postlist_obj.Add("Desc", "");
            postlist_obj.Add("PageSize", PageSize); //每頁筆數
            postlist_obj.Add("Total", Load_PlatformTotal(Page, PageSize)); //總筆數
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
    /// 載入[第三方登入設定總筆數]
    /// </summary>
    /// <param name="Page">頁碼</param>
    /// <param name="PageSize">每頁筆數</param>
    public string Load_PlatformTotal(string Page, string PageSize)
    {
        string sql = "";


        string d1_sql = "";
        d1_sql += @" SELECT COUNT(*) AS total FROM tk_Platform 
            WHERE Platform_Cate='2' " + sql;

        //string d1_st = "";
        int d1_count = 0;
        DB_Action d1 = new DB_Action();
        d1.SQL_command = d1_sql;
        d1.Paramet_cm.Clear();
        d1.DB_dr = d1.DataReaderDB_parameters(d1.SQL_command, d1.Paramet_cm);
        while (d1.DB_dr.Read())
            d1_count = Convert.ToInt16(d1.DB_dr["total"].ToString());
        d1.DataReader_Dispose();

        return d1_count.ToString();
    }

    /// <summary>
    /// 載入[第三方登入設定]頁碼
    /// </summary>
    /// <param name="total">全部筆數</param>
    /// <param name="sizepg">當前分頁筆數</param>
    /// <param name="Page">目前頁碼</param>
    /// <param name="url_st">頁碼參數</param>
    /// <param name="WePageName">頁面名稱</param>
    /// <param name="Liter_Page">擺放[頁碼的容器]</param>
    public void Load_PlatformPage(int total, int sizepg, int Page, string url_st, string WePageName, Literal Liter_Page)
    {
        string page_St = "";
        int page_c = 10; // '頁碼[1~10]的限制筆數(不可小於2)
                         //int RV_MinValue = 1; // '最小的頁碼
        int RV_MaxValue = 1; // '最大的頁碼

        int pagecount = 0;
        pagecount = -Convert.ToInt16(Math.Floor(-total / (double)sizepg)); // '總頁數
        RV_MaxValue = pagecount; // '最大的頁碼

        //string url_getFormName = Convert.ToBase64String(System.Text.Encoding.Default.GetBytes(getFormName)).Replace("+", "%2B");

        if (Page > 0 & Page <= pagecount)
        {
            if (Page > 1)
            {
                page_St += "<li class='page-item'>";
                page_St += "  <a class='page-link bg-transparent' href='" + WePageName + "?Page=" + (Page - 1)  + "'>";
                page_St += "    <i class='fas fa-angle-double-left me-2'>Previous</i>";
                page_St += "  </a>";
                page_St += "</li>";
            }
            else
            {
                page_St += "<li class='page-item disabled'>";
                page_St += "  <a class='page-link bg-transparent' href='" + WePageName + "?Page=" + (Page - 1)  + "'>";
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
                    page_St += "  <a class='page-link bg-transparent' href='" + WePageName + "?Page=" + i + "'>" + i + "</a>";
                    page_St += "</li>";
                }
            }
            // '↑↑page 內容==========================
            // '↑↑頁碼內容值====================================================================================================




            if (Page < pagecount)
            {
                page_St += "<li class='page-item'>";
                page_St += "  <a class='page-link bg-transparent' href='" + WePageName + "?Page=" + (Page + 1) + "'>";
                page_St += "    <i class='fas fa-angle-double-right ms-2'>Next</i>";
                page_St += "  </a>";
                page_St += "</li>";
            }
            else
            {
                page_St += "<li class='page-item disabled'>";
                page_St += "  <a class='page-link bg-transparent' href='" + WePageName + "?Page=" + (Page + 1) + "'>";
                page_St += "    <i class='fas fa-angle-double-right ms-2'>Next</i>";
                page_St += "  </a>";
                page_St += "</li>";
            }


            Liter_Page.Text = page_St.ToString();
        }
        else if (Page <= 0)
        {
            HttpContext.Current.Response.Redirect("" + WePageName + "?Page=1" + url_st);
        }
        else if (Page > pagecount)
        {
            //HttpContext.Current.Response.Redirect("" + WePageName + "/" + pagecount + url_st);
        }

    }

    protected void Search(object sender, EventArgs e)
    {
        if (Request["Page"] != null)
        {
            if (Request["Page"] != null)
            {
                thisPage = Convert.ToInt16(tools.injection(Request["Page"], "", 1, "", 0, 1, 1));
            }
        }
        thisPage = 1;
        this.Lit_Platform.Text = Load_PlatformList(); //載入[第三方登入設定]列表資訊
    }
}