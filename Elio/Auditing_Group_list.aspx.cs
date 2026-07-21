using Newtonsoft.Json.Linq;
using System;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Auditing_Group_list : System.Web.UI.Page
{
    // === 基本參數 ===
    public int PageSize = 10;   // 預設每頁筆數
    public int thisPage = 1;    // 預設頁碼

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            if (Request["key"] != null || Request["Page"] != null)
            {
                // 預留：取得查詢字、頁碼
                string getKey = "";
                if (Request["key"] != null)
                {
                    getKey = Convert.ToString(Request["key"]);
                }

                if (Request["Page"] != null)
                {
                    int pg;
                    if (int.TryParse(Convert.ToString(Request["Page"]), out pg))
                        thisPage = pg;
                }

                // string html = Load_ProcessCatList(getKey);
            }
            else
            {
                // 首次進入預設狀態（保留空殼）
            }
        }
    }

    /// <summary>
    /// 載入列表
    /// </summary>
    public string Load_ProcessCatList(string searchKey)
    {
        // 待補充
        string d1_st = ""; 
        return d1_st;
    }

    /// <summary>
    /// 讀取資料
    /// </summary>
    public JObject Load_ProcessCat(string Page, string PageSize, string searchKey)
    {
        var postlist_arr = new JArray();
        var postlist_obj = new JObject
        {
            ["Status"] = "Success",
            ["Desc"] = "",
            ["PageSize"] = PageSize,
            ["Total"] = "0",
            ["ITEM"] = postlist_arr
        };
        return postlist_obj;
    }

    /// <summary>
    /// 總筆數
    /// </summary>
    public string Load_ProcessCatTotal(string Page, string PageSize, string searchKey)
    {
        return "0";
    }

    /// <summary>
    /// 分頁
    /// </summary>
    public void Load_ProcessCatPage(
        int total, int sizepg, int Page,
        string url_st, string WePageName, Literal Liter_Page, string getKey)
    {
        // 待補充
    }

    /// <summary>
    /// 查詢事件
    /// </summary>
    protected void Search(object sender, EventArgs e)
    {
        // 待補充
    }
}
