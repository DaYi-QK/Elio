using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI.WebControls;


    public class P_PageTool
    {
        /// <summary>
        /// 載入[分頁選項]
        /// </summary>
        /// <param name="PageName">'網頁名稱</param>
        /// <param name="PageSize">當前分頁的筆數</param>
        /// <param name="page_url_st">表單參數</param>
        public string Load_PageItem(string PageName, int PageSize, string page_url_st)
        {
            string[] Page_Item = { "10", "25", "50", "100" } ;

            string Page_Item_st = "";
            for (int i = 0; i <= Page_Item.Length - 1; i++)
            {
                if (i == PageSize)
                    Page_Item_st = Page_Item_st + "<li class='active' ><a href='" + PageName + "?sp=" + Page_Item[i] + page_url_st + "'>" + Page_Item[i] + "</a></li>";
                else
                    Page_Item_st = Page_Item_st + "<li><a href='" + PageName + "?sp=" + Page_Item[i] + page_url_st + "'>" + Page_Item[i] + "</a></li>";
            }

            return Page_Item_st;
        }


        /// <summary>
        /// 列表頁面的頁碼
        /// </summary>
        /// <param name="total">全部筆數</param>
        /// <param name="sizepg">當前分頁筆數</param>
        /// <param name="Page">目前頁碼</param>
        /// <param name="url_st">頁碼參數</param>
        /// <param name="WePageName">頁面名稱</param>
        /// <param name="Liter_Page">擺放[頁碼的容器]</param>
        public void PageItem(int total, int sizepg, int Page, string url_st, string WePageName, Literal Liter_Page)
        {
            string page_St = "";
            int page_c = 10; //頁碼[1~10]的限制筆數(不可小於2)
            //int RV_MinValue = 1; //最小的頁碼
            int RV_MaxValue = 1; //最大的頁碼


            int pagecount = 0;
            pagecount = Convert.ToInt16(-total / (double)sizepg); //總頁數
            RV_MaxValue = pagecount; //最大的頁碼


            if (Page > 0 & Page <= pagecount)
            {
                if (Page > 1)
                {
                    page_St += "<a href='" + WePageName + "?Page=1" + url_st + "' title='第一頁' class='paginate_button previous' >第一頁</a>"; //上一頁
                    page_St += "<a href='" + WePageName + "?Page=" + (Page - 1) + url_st + "' title='上一頁' class='paginate_button previous' >上一頁</a>"; //上一頁
                }

                //↓↓頁碼內容值====================================================================================================
                int y = 1; //起始值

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

                page_St += "<span>";

                //↓↓page 內容===========================
                for (int i = y; i <= pagecount; i++) //起始值 to 最後一個的頁碼
                {
                    if (Page == i)
                        //該頁面
                        page_St += "<a  href='" + WePageName + "?Page=" + i + url_st + "'   title='" + i + "' class='paginate_button current' >" + i + "</a>";
                    else
                        page_St += "<a  href='" + WePageName + "?Page=" + i + url_st + "'   title='" + i + "' class='paginate_button' >" + i + "</a>";
                }
                //↑↑page 內容==========================
                //↑↑頁碼內容值====================================================================================================

                page_St += "</span>";


                if (Page < pagecount)
                {
                    page_St += "<a  href='" + WePageName + "?Page=" + (Page + 1) + url_st + "'  title='下一頁' class='paginate_button next' >下一頁</a> "; //下一頁
                    page_St += "<a  href='" + WePageName + "?Page=" + RV_MaxValue + url_st + "' title='最後一頁' class='paginate_button next' >最後一頁</a> "; //下一頁
                }


                Liter_Page.Text = page_St.ToString();
            }
            else if (Page <= 0)
                HttpContext.Current.Response.Redirect("" + WePageName + "?Page=1" + url_st);
            else if (Page > pagecount)
                HttpContext.Current.Response.Redirect("" + WePageName + "?Page=" + pagecount + url_st);
        }

    }
