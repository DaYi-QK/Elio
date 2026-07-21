using Microsoft.SqlServer.Server;
using Newtonsoft.Json.Linq;
//using OlympusProject.App_Code;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;


    public partial class TemplateFields : System.Web.UI.Page
    {
        Now_date time_st = new Now_date(); //系統時間
        tool tools = new tool();
        string state = "";
        string id = "";
        bool itemShow = false;

        protected void Page_Load(object sender, EventArgs e)
        {
        if (Request["id"] != null)
        {
            id = tools.injection(Request["id"].ToString(), "", 0, "", 0, 1, 1);
        }

            if (!IsPostBack)
            {
                LoadCategory1();
                LoadFormName(id);
                Load_TemplateField(id);
                IsEdit(id, "1");
                FormId.Style.Add("display", "none");
            }
        }


        /// <summary>
        /// 載入[自訂欄位]修改內容
        /// </summary>
        /// <param name="formId">單別</param>
        public void Load_TemplateField(string formId)
        {
            //單頭
            string d1_st = "";
            int rowNum = 0;
            string disabled_r = "";
            string disabled_i = "";
            string d1_sql = @"SELECT * FROM dk_TemplateFields WHERE Form_Type = 1 AND Form_Id=@formId ORDER BY TemplateFields_Ord";

            string disabled = "";
            if (CheckDataTable(TableName.Text.ToString()))
            {
                disabled = " disabled";
            }

            DB_Action d1 = new DB_Action();
            d1.SQL_command = d1_sql;
            d1.Paramet_cm.Clear();
            d1.Paramet_cm.Add("@formId", formId);
            d1.DB_dr = d1.DataReaderDB_parameters(d1.SQL_command, d1.Paramet_cm);
            while (d1.DB_dr.Read())
            {
                string id = d1.DB_dr["TemplateFields_id"].ToString();
                string name = d1.DB_dr["TemplateFields_Name"].ToString();
                string title = d1.DB_dr["TemplateFields_Title"].ToString();
                string formType = d1.DB_dr["Form_Type"].ToString();
                string ord = d1.DB_dr["TemplateFields_Ord"].ToString();
                string isWork = d1.DB_dr["TemplateFields_IsWork"].ToString();
                string required = d1.DB_dr["TemplateFields_Required"].ToString();
                string type = d1.DB_dr["TemplateFields_Type"].ToString();
                string dataType = d1.DB_dr["TemplateFields_DataType"].ToString();
                string max = d1.DB_dr["TemplateFields_Max"].ToString();
                string decimalValue = d1.DB_dr["TemplateFields_Decimal"].ToString();
                //string canEdit = d1.DB_dr["TemplateFields_CanEdit"].ToString();

            // === BẮT ĐẦU ĐOẠN CODE THAY THẾ CHO canEdit ===
            string canEditValue = (required == "1") ? "1" : "0";

            string rule = d1.DB_dr["TemplateFields_Rule"].ToString();
                string tips = d1.DB_dr["TemplateFields_Tips"].ToString();
                string item = d1.DB_dr["TemplateFields_Item"].ToString();
                string defaultValue = d1.DB_dr["TemplateFields_Default"].ToString();
                string memo = d1.DB_dr["TemplateFields_Memo"].ToString();

                rowNum++;
                d1_st = d1_st + "<tr>";
                d1_st = d1_st + "<td class=\"num-1\">" + rowNum + "</td>";
                d1_st = d1_st + "<td><input class=\"form-control form-control-sm\" type=\"hidden\" value=\"" + id + "\"/></td>";
                d1_st = d1_st + "<td><input class=\"form-control form-control-sm\" type=\"text\" value=\"" + title + "\"/></td>";
                d1_st = d1_st + "<td><input class=\"form-control form-control-sm\" type=\"text\" value=\"" + name + "\" " + disabled + "/></td>";
                d1_st = d1_st + "<td><input class=\"form-control form-control-sm text-end\" type=\"text\" value=\"" + ord + "\" onkeyup=\"value=value.replace(/[^0-9]/g,'')\"/></td>";
                d1_st = d1_st + "<td><select>";
                if (isWork == "1")
                {
                    d1_st = d1_st + "<option value=\"1\" selected>啟用</option>";
                    d1_st = d1_st + "<option value=\"0\">停用</option>";
                }
                else
                {
                    d1_st = d1_st + "<option value=\"1\">啟用</option>";
                    d1_st = d1_st + "<option value=\"0\" selected>停用</option>";
                }
                d1_st = d1_st + "</select></td>";

                d1_st = d1_st + "<td><select" + disabled + ">";
                if (required == "1")
                {
                    d1_st = d1_st + "<option value=\"1\" selected>是</option>";
                    d1_st = d1_st + "<option value=\"0\">否</option>";
                }
                else
                {
                    d1_st = d1_st + "<option value=\"1\">是</option>";
                    d1_st = d1_st + "<option value=\"0\" selected>否</option>";
                }
                d1_st = d1_st + "</select></td>";

                d1_st = d1_st + "<td><select class=\"selectType\"" + disabled + ">";
                switch (type)
                {
                    case "1":
                        d1_st = d1_st + "<option value=\"1\" selected>單行輸入框(TextBox)</option>";
                        d1_st = d1_st + "<option value=\"2\">選項按鈕(Radio)</option>";
                        d1_st = d1_st + "<option value=\"3\">核取方塊(Checkbox)</option>";
                        d1_st = d1_st + "<option value=\"4\">多行輸入框(Textarea)</option>";
                        d1_st = d1_st + "<option value=\"5\">下拉選項(Select)</option>";

                        disabled_r = "";
                        disabled_i = "disabled";
                        break;
                    case "2":
                        d1_st = d1_st + "<option value=\"1\">單行輸入框(TextBox)</option>";
                        d1_st = d1_st + "<option value=\"2\" selected>選項按鈕(Radio)</option>";
                        d1_st = d1_st + "<option value=\"3\">核取方塊(Checkbox)</option>";
                        d1_st = d1_st + "<option value=\"4\">多行輸入框(Textarea)</option>";
                        d1_st = d1_st + "<option value=\"5\">下拉選項(Select)</option>";

                        disabled_r = "disabled";
                        disabled_i = "";
                        break;
                    case "3":
                        d1_st = d1_st + "<option value=\"1\">單行輸入框(TextBox)</option>";
                        d1_st = d1_st + "<option value=\"2\">選項按鈕(Radio)</option>";
                        d1_st = d1_st + "<option value=\"3\" selected>核取方塊(Checkbox)</option>";
                        d1_st = d1_st + "<option value=\"4\">多行輸入框(Textarea)</option>";
                        d1_st = d1_st + "<option value=\"5\">下拉選項(Select)</option>";

                        disabled_r = "disabled";
                        disabled_i = "";
                        break;
                    case "4":
                        d1_st = d1_st + "<option value=\"1\">單行輸入框(TextBox)</option>";
                        d1_st = d1_st + "<option value=\"2\">選項按鈕(Radio)</option>";
                        d1_st = d1_st + "<option value=\"3\">核取方塊(Checkbox)</option>";
                        d1_st = d1_st + "<option value=\"4\" selected>多行輸入框(Textarea)</option>";
                        d1_st = d1_st + "<option value=\"5\">下拉選項(Select)</option>";

                        disabled_r = "disabled";
                        disabled_i = "disabled";
                        break;
                    case "5":
                        d1_st = d1_st + "<option value=\"1\">單行輸入框(TextBox)</option>";
                        d1_st = d1_st + "<option value=\"2\">選項按鈕(Radio)</option>";
                        d1_st = d1_st + "<option value=\"3\">核取方塊(Checkbox)</option>";
                        d1_st = d1_st + "<option value=\"4\">多行輸入框(Textarea)</option>";
                        d1_st = d1_st + "<option value=\"5\" selected>下拉選項(Select)</option>";

                        disabled_r = "disabled";
                        disabled_i = "";
                        break;
                    default:
                        break;
                }
                d1_st = d1_st + "</select></td>";

                d1_st = d1_st + "<td><select class=\"selectDataType\"" + disabled + ">";
                switch (dataType)
                {
                    case "1":
                        d1_st = d1_st + "<option value=\"1\" selected>文字</option>";
                        d1_st = d1_st + "<option value=\"2\">數字</option>";
                        d1_st = d1_st + "<option value=\"3\">日期</option>";
                        d1_st = d1_st + "<option value=\"4\">日期+時間</option>";
                        d1_st = d1_st + "<option value=\"5\">時間</option>";
                        break;
                    case "2":
                        d1_st = d1_st + "<option value=\"1\">文字</option>";
                        d1_st = d1_st + "<option value=\"2\" selected>數字</option>";
                        d1_st = d1_st + "<option value=\"3\">日期</option>";
                        d1_st = d1_st + "<option value=\"4\">日期+時間</option>";
                        d1_st = d1_st + "<option value=\"5\">時間</option>";
                        break;
                    case "3":
                        d1_st = d1_st + "<option value=\"1\">文字</option>";
                        d1_st = d1_st + "<option value=\"2\">數字</option>";
                        d1_st = d1_st + "<option value=\"3\" selected>日期</option>";
                        d1_st = d1_st + "<option value=\"4\">日期+時間</option>";
                        d1_st = d1_st + "<option value=\"5\">時間</option>";
                        break;
                    case "4":
                        d1_st = d1_st + "<option value=\"1\">文字</option>";
                        d1_st = d1_st + "<option value=\"2\">數字</option>";
                        d1_st = d1_st + "<option value=\"3\">日期</option>";
                        d1_st = d1_st + "<option value=\"4\" selected>日期+時間</option>";
                        d1_st = d1_st + "<option value=\"5\">時間</option>";
                        break;
                    case "5":
                        d1_st = d1_st + "<option value=\"1\">文字</option>";
                        d1_st = d1_st + "<option value=\"2\">數字</option>";
                        d1_st = d1_st + "<option value=\"3\">日期</option>";
                        d1_st = d1_st + "<option value=\"4\">日期+時間</option>";
                        d1_st = d1_st + "<option value=\"5\" selected>時間</option>";
                        break;
                    default:
                        break;
                }
                d1_st = d1_st + "</select></td>";

                if (dataType == "3" || dataType == "4")//日期
                {
                    d1_st = d1_st + "<td><input class=\"form-control form-control-sm text-end inputMax\" type=\"text\" disabled value=\"" + max + "\" placeholder=\"0:不限制\" onkeyup=\"value=value.replace(/[^0-9]/g,'')\"/></td>";
                }
                else
                {
                    d1_st = d1_st + "<td><input class=\"form-control form-control-sm text-end inputMax\" type=\"text\" value=\"" + max + "\" placeholder=\"0:不限制\" onkeyup=\"value=value.replace(/[^0-9]/g,'')\"/></td>";
                }

                if (dataType == "2")//數字
                {
                    d1_st = d1_st + "<td><input class=\"form-control form-control-sm text-end inputMax\" type=\"text\" value=\"" + decimalValue + "\" onkeyup=\"value=value.replace(/[^0-9]/g,'')\"/></td>";
                    d1_st = d1_st + "<td><input class=\"form-control form-control-sm text-end\" type=\"text\" value=\"" + defaultValue + "\"/></td>";
                }
                else
                {
                    d1_st = d1_st + "<td><input class=\"form-control form-control-sm text-end\" type=\"text\" value=\"" + decimalValue + "\" disabled/></td>";
                    d1_st = d1_st + "<td><input class=\"form-control form-control-sm\" type=\"text\" value=\"" + defaultValue + "\"/></td>";
                }

            d1_st += "<td><input type=\"hidden\" class=\"hiddenCanEditValue\" value=\"" + canEditValue + "\"/>";
            //d1_st = d1_st + "<td><select class=\"selectCanEdit\">";
            //if (canEdit == "1")
            //{
            //    d1_st = d1_st + "<option value=\"1\" selected>可編輯</option>";
            //    d1_st = d1_st + "<option value=\"0\">不可編輯</option>";
            //}
            //else
            //{
            //    d1_st = d1_st + "<option value=\"1\">可編輯</option>";
            //    d1_st = d1_st + "<option value=\"0\" selected>不可編輯</option>";
            //}
            //d1_st = d1_st + "</select></td>";
            d1_st += "<select class=\"selectCanEdit\" disabled>";
            if (required == "1")
            {
                d1_st += "<option value=\"1\" selected>可編輯</option>";
                d1_st += "<option value=\"0\">不可編輯</option>";
            }
            else // required == "0"
            {
                d1_st += "<option value=\"1\">可編輯</option>";
                d1_st += "<option value=\"0\" selected>不可編輯</option>";
            }
            d1_st += "</select></td>";

            d1_st = d1_st + "<td><input class=\"form-control form-control-sm\" type=\"text\" value=\"" + rule + "\" " + disabled_r + "/></td>";
                d1_st = d1_st + "<td><input class=\"form-control form-control-sm\" type=\"text\" value=\"" + tips + "\" " + disabled_r + "/></td>";
                d1_st = d1_st + "<td><input class=\"form-control form-control-sm\" type=\"text\" value=\"" + item + "\" " + disabled_i + " placeholder=\"請使用,區隔\"/></td>";
                d1_st = d1_st + "<td><input class=\"form-control form-control-sm\" type=\"text\" value=\"" + memo + "\"/></td>";

                //檢查是否有資料表
                string table_sql = @"SELECT COUNT(TABLE_NAME)TABLE_NAME FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = @TableName";

                DB_Action table = new DB_Action();
                table.SQL_command = table_sql;
                table.Paramet_cm.Clear();
                table.Paramet_cm.Add("@TableName", TableName.Text);
                table.DB_dr = table.DataReaderDB_parameters(table.SQL_command, table.Paramet_cm);
                while (table.DB_dr.Read())
                {
                    if (table.DB_dr["TABLE_NAME"].ToString() == "0")
                    {
                        d1_st = d1_st + "<td><button type = \"button\" class=\"btn btn-sm btn-danger tableRow-remove\"><i class=\"fas fa-minus\"></i></button></td>";
                    }
                }
                table.DataReader_Dispose();


                d1_st = d1_st + "</tr>";

                Lit_Header.Text = d1_st;
            }
            d1.DataReader_Dispose();

            //單身
            string d2_st = "";
            rowNum = 0;
            string d2_sql = @"SELECT * FROM dk_TemplateFields WHERE Form_Type = 2 AND Form_Id=@formId ORDER BY TemplateFields_Ord";

            DB_Action d2 = new DB_Action();
            d2.SQL_command = d2_sql;
            d2.Paramet_cm.Clear();
            d2.Paramet_cm.Add("@formId", formId);
            d2.DB_dr = d2.DataReaderDB_parameters(d2.SQL_command, d2.Paramet_cm);
            while (d2.DB_dr.Read())
            {
                string id = d2.DB_dr["TemplateFields_id"].ToString();
                string name = d2.DB_dr["TemplateFields_Name"].ToString();
                string title = d2.DB_dr["TemplateFields_Title"].ToString();
                string formType = d2.DB_dr["Form_Type"].ToString();
                string ord = d2.DB_dr["TemplateFields_Ord"].ToString();
                string isWork = d2.DB_dr["TemplateFields_IsWork"].ToString();
                string required = d2.DB_dr["TemplateFields_Required"].ToString();
                string type = d2.DB_dr["TemplateFields_Type"].ToString();
                string dataType = d2.DB_dr["TemplateFields_DataType"].ToString();
                string max = d2.DB_dr["TemplateFields_Max"].ToString();
                string decimalValue = d2.DB_dr["TemplateFields_Decimal"].ToString();
                //string canEdit = d2.DB_dr["TemplateFields_CanEdit"].ToString();

            string canEditValue = (required == "1") ? "1" : "0";

            string rule = d2.DB_dr["TemplateFields_Rule"].ToString();
                string tips = d2.DB_dr["TemplateFields_Tips"].ToString();
                string item = d2.DB_dr["TemplateFields_Item"].ToString();
                string defaultValue = d2.DB_dr["TemplateFields_Default"].ToString();
                string memo = d2.DB_dr["TemplateFields_Memo"].ToString();

                rowNum++;
                d2_st = d2_st + "<tr>";
                d2_st = d2_st + "<td class=\"num-2\">" + rowNum + "</td>";
                d2_st = d2_st + "<td><input class=\"form-control form-control-sm\" type=\"hidden\" value=\"" + id + "\"/></td>";
                d2_st = d2_st + "<td><input class=\"form-control form-control-sm\" type=\"text\" value=\"" + title + "\"/></td>";
                d2_st = d2_st + "<td><input class=\"form-control form-control-sm\" type=\"text\" value=\"" + name + "\" readonly/></td>";
                d2_st = d2_st + "<td><input class=\"form-control form-control-sm text-end\" type=\"text\" value=\"" + ord + "\" onkeyup=\"value=value.replace(/[^0-9]/g,'')\"/></td>";
                d2_st = d2_st + "<td><select>";
                if (isWork == "1")
                {
                    d2_st = d2_st + "<option value=\"1\" selected>啟用</option>";
                    d2_st = d2_st + "<option value=\"0\">停用</option>";
                }
                else
                {
                    d2_st = d2_st + "<option value=\"1\">啟用</option>";
                    d2_st = d2_st + "<option value=\"0\" selected>停用</option>";
                }
                d2_st = d2_st + "</select></td>";

                d2_st = d2_st + "<td><select" + disabled + ">";
                if (required == "1")
                {
                    d2_st = d2_st + "<option value=\"1\" selected>是</option>";
                    d2_st = d2_st + "<option value=\"0\">否</option>";
                }
                else
                {
                    d2_st = d2_st + "<option value=\"1\">是</option>";
                    d2_st = d2_st + "<option value=\"0\" selected>否</option>";
                }
                d2_st = d2_st + "</select></td>";

                d2_st = d2_st + "<td><select class=\"selectType\"" + disabled + ">";
                switch (type)
                {
                    case "1":
                        d2_st = d2_st + "<option value=\"1\" selected>單行輸入框(TextBox)</option>";
                        d2_st = d2_st + "<option value=\"5\">下拉選項(Select)</option>";

                        disabled_r = "";
                        disabled_i = "disabled";
                        break;
                    case "5":
                        d2_st = d2_st + "<option value=\"1\">單行輸入框(TextBox)</option>";
                        d2_st = d2_st + "<option value=\"5\" selected>下拉選項(Select)</option>";

                        disabled_r = "disabled";
                        disabled_i = "";
                        break;
                    default:
                        break;
                }
                d2_st = d2_st + "</select></td>";

                d2_st = d2_st + "<td><select class=\"selectDataType\"" + disabled + ">";

                switch (dataType)
                {
                    case "1":
                        d2_st = d2_st + "<option value=\"1\" selected>文字</option>";
                        d2_st = d2_st + "<option value=\"2\">數字</option>";
                        d2_st = d2_st + "<option value=\"3\">日期</option>";
                        d2_st = d2_st + "<option value=\"4\">日期+時間</option>";
                        d2_st = d2_st + "<option value=\"5\">時間</option>";
                        break;
                    case "2":
                        d2_st = d2_st + "<option value=\"1\">文字</option>";
                        d2_st = d2_st + "<option value=\"2\" selected>數字</option>";
                        d2_st = d2_st + "<option value=\"3\">日期</option>";
                        d2_st = d2_st + "<option value=\"4\">日期+時間</option>";
                        d2_st = d2_st + "<option value=\"5\">時間</option>";
                        break;
                    case "3":
                        d2_st = d2_st + "<option value=\"1\">文字</option>";
                        d2_st = d2_st + "<option value=\"2\">數字</option>";
                        d2_st = d2_st + "<option value=\"3\" selected>日期</option>";
                        d2_st = d2_st + "<option value=\"4\">日期+時間</option>";
                        d2_st = d2_st + "<option value=\"5\">時間</option>";
                        break;
                    case "4":
                        d2_st = d2_st + "<option value=\"1\">文字</option>";
                        d2_st = d2_st + "<option value=\"2\">數字</option>";
                        d2_st = d2_st + "<option value=\"3\">日期</option>";
                        d2_st = d2_st + "<option value=\"4\" selected>日期+時間</option>";
                        d2_st = d2_st + "<option value=\"5\">時間</option>";
                        break;
                    case "5":
                        d2_st = d2_st + "<option value=\"1\">文字</option>";
                        d2_st = d2_st + "<option value=\"2\">數字</option>";
                        d2_st = d2_st + "<option value=\"3\">日期</option>";
                        d2_st = d2_st + "<option value=\"4\">日期+時間</option>";
                        d2_st = d2_st + "<option value=\"5\" selected>時間</option>";
                        break;
                    default:
                        break;
                }
                d2_st = d2_st + "</select></td>";

                if (dataType == "3" || dataType == "4")//日期
                {
                    d2_st = d2_st + "<td><input class=\"form-control form-control-sm text-end inputMax\" type=\"text\" disabled value=\"" + max + "\" placeholder=\"0:不限制\" onkeyup=\"value=value.replace(/[^0-9]/g,'')\"/></td>";
                }
                else
                {
                    d2_st = d2_st + "<td><input class=\"form-control form-control-sm text-end inputMax\" type=\"text\" value=\"" + max + "\" placeholder=\"0:不限制\" onkeyup=\"value=value.replace(/[^0-9]/g,'')\"/></td>";
                }

                if (dataType == "2")//數字
                {
                    d2_st = d2_st + "<td><input class=\"form-control form-control-sm text-end inputMax\" type=\"text\" value=\"" + decimalValue + "\" onkeyup=\"value=value.replace(/[^0-9]/g,'')\"/></td>";
                    d2_st = d2_st + "<td><input class=\"form-control form-control-sm text-end\" type=\"text\" value=\"" + defaultValue + "\"/></td>";
                }
                else
                {
                    d2_st = d2_st + "<td><input class=\"form-control form-control-sm text-end\" type=\"text\" value=\"" + decimalValue + "\" disabled/></td>";
                    d2_st = d2_st + "<td><input class=\"form-control form-control-sm\" type=\"text\" value=\"" + defaultValue + "\"/></td>";
                }


            d2_st += "<td><input type=\"hidden\" class=\"hiddenCanEditValue\" value=\"" + canEditValue + "\"/>";
            //d2_st = d2_st + "<td><select class=\"selectCanEdit\">";
            //    if (canEdit == "1")
            //    {
            //        d2_st = d2_st + "<option value=\"1\" selected>可編輯</option>";
            //        d2_st = d2_st + "<option value=\"0\">不可編輯</option>";
            //    }
            //    else
            //    {
            //        d2_st = d2_st + "<option value=\"1\">可編輯</option>";
            //        d2_st = d2_st + "<option value=\"0\" selected>不可編輯</option>";
            //    }
            //    d2_st = d2_st + "</select></td>";

            d2_st += "<select class=\"selectCanEdit\" disabled>";
            if (required == "1")
            {
                d2_st += "<option value=\"1\" selected>可編輯</option>";
                d2_st += "<option value=\"0\">不可編輯</option>";
            }
            else // required == "0"
            {
                d2_st += "<option value=\"1\">可編輯</option>";
                d2_st += "<option value=\"0\" selected>不可編輯</option>";
            }
            d2_st += "</select></td>";



            d2_st = d2_st + "<td><input class=\"form-control form-control-sm\" type=\"text\" value=\"" + rule + "\" " + disabled_r + "/></td>";
                d2_st = d2_st + "<td><input class=\"form-control form-control-sm\" type=\"text\" value=\"" + tips + "\" " + disabled_r + "/></td>";
                d2_st = d2_st + "<td><input class=\"form-control form-control-sm\" type=\"text\" value=\"" + item + "\" " + disabled_i + " placeholder=\"請使用,區隔\"/></td>";
                d2_st = d2_st + "<td><input class=\"form-control form-control-sm\" type=\"text\" value=\"" + memo + "\"/></td>";

                //檢查是否有資料表
                string table_sql = @"SELECT COUNT(TABLE_NAME)TABLE_NAME FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = @TableName";

                DB_Action table = new DB_Action();
                table.SQL_command = table_sql;
                table.Paramet_cm.Clear();
                table.Paramet_cm.Add("@TableName", TableName.Text);
                table.DB_dr = table.DataReaderDB_parameters(table.SQL_command, table.Paramet_cm);
                while (table.DB_dr.Read())
                {
                    if (table.DB_dr["TABLE_NAME"].ToString() == "0")
                    {
                        d2_st = d2_st + "<td><button type = \"button\" class=\"btn btn-sm btn-danger tableRow-remove\"><i class=\"fas fa-minus\"></i></button></td>";
                    }
                }
                table.DataReader_Dispose();


                d2_st = d2_st + "</tr>";

                Lit_Body.Text = d2_st; 
            }
            d2.DataReader_Dispose();
        }


        /// <summary>
        /// 檢查[欄位名稱]是否重複
        /// </summary>
        /// <param name="name">欄位名稱</param>
        /// <param name="formId">單別</param>
        /// <param name="formType">欄位類型</param>
        public static bool CheckRepeat(string name, string formId, string formType)
        {
            string d1_sql = "";
            bool isRepeat = false;
            d1_sql = @"
            SELECT COUNT(*)Count FROM dk_TemplateFields
            WHERE 
            TemplateFields_Name = @TemplateFields_Name
            AND Form_Id = @formId
            AND Form_Type = @Form_Type";

            DB_Action d1 = new DB_Action();
            d1.SQL_command = d1_sql;
            d1.Paramet_cm.Clear();
            d1.Paramet_cm.Add("@TemplateFields_Name", name);
            d1.Paramet_cm.Add("@formId", formId);
            d1.Paramet_cm.Add("@Form_Type", formType);
            d1.DB_dr = d1.DataReaderDB_parameters(d1.SQL_command, d1.Paramet_cm);
            while (d1.DB_dr.Read())
            {
                if (Convert.ToDecimal(d1.DB_dr["Count"]) == 0)
                    isRepeat = false;
                else
                    isRepeat = true;
            }
            d1.DataReader_Dispose();
            return isRepeat;
        }


        /// <summary>
        /// 載入[單別]、[資料表名稱]
        /// <summary>
        /// <param name="id">id</param>
        public void LoadFormName(string id)
        {
            string d1_sql = "";
            d1_sql = @"SELECT Forms_id,Forms_Name,Forms_Table,Forms_Cat1,Forms_Cat2,Forms_Subject,Forms_Memo FROM dk_Forms WHERE Forms_id=@id";

            DB_Action d1 = new DB_Action();
            d1.SQL_command = d1_sql;
            d1.Paramet_cm.Clear();
            d1.Paramet_cm.Add("@id", id);
            d1.DB_dr = d1.DataReaderDB_parameters(d1.SQL_command, d1.Paramet_cm);
            while (d1.DB_dr.Read())
            {
                FormId.Text = d1.DB_dr["Forms_id"].ToString();
                FormName.Text = d1.DB_dr["Forms_Name"].ToString();
                TableName.Text = d1.DB_dr["Forms_Table"].ToString();
                Subject.Text = d1.DB_dr["Forms_Subject"].ToString();
                Category1.SelectedValue = d1.DB_dr["Forms_Cat1"].ToString();
                Category1_SelectedIndexChanged(Category1.SelectedValue, null);
                Category2.SelectedValue = d1.DB_dr["Forms_Cat2"].ToString();
                Memo.Text = d1.DB_dr["Forms_Memo"].ToString();
            }
            d1.DataReader_Dispose();
        }


        /// <summary>
        /// 檢查[資料表]是否已建立
        /// </summary>
        /// <param name="tableName">資料表名稱</param>
        public static bool CheckDataTable(string tableName)
        {
            //檢查是否有資料表
            bool hasTable = false;
            string d1_sql = "";
            d1_sql = @"SELECT COUNT(TABLE_NAME)TABLE_NAME FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = @TableName";

            DB_Action d1 = new DB_Action();
            d1.SQL_command = d1_sql;
            d1.Paramet_cm.Clear();
            d1.Paramet_cm.Add("@TableName", tableName);
            d1.DB_dr = d1.DataReaderDB_parameters(d1.SQL_command, d1.Paramet_cm);
            while (d1.DB_dr.Read())
            {
                if (d1.DB_dr["TABLE_NAME"].ToString() == "0")
                {
                    hasTable = false;
                }
                else
                {
                    hasTable = true;
                }
            }
            d1.DataReader_Dispose();
            return hasTable;
        }


        /// <summary>
        /// 載入[目錄]主類別
        /// </summary>
        public void LoadCategory1()
        {
            try
            {
                string d1_sql = "";
                d1_sql += @" SELECT Menu_id,Menu_Name FROM dk_Menu WHERE 1=1 AND Menu_ParentId = 0";

                DB_Action d1 = new DB_Action();
                d1.SQL_command = d1_sql;
                d1.Paramet_cm.Clear();
                d1.DB_dr = d1.DataReaderDB_parameters(d1.SQL_command, d1.Paramet_cm);
                Category1.Items.Clear();
                while (d1.DB_dr.Read())
                {
                    Category1.Items.Add(new ListItem(d1.DB_dr["Menu_Name"].ToString(), d1.DB_dr["Menu_id"].ToString()));
                }
                d1.DataReader_Dispose();
            }
            catch (Exception e)
            {
                throw e;
            }
        }


        /// <summary>
        /// 載入[目錄]子類別
        /// </summary>
        protected void Category1_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                string cat1 = Category1.SelectedValue.ToString();
                string d1_sql = "";
                d1_sql += @" SELECT Menu_id,Menu_Name FROM dk_Menu WHERE 1=1 AND Menu_ParentId = @cat1";

                //string d1_st = "";
                DB_Action d1 = new DB_Action();
                d1.SQL_command = d1_sql;
                d1.Paramet_cm.Clear();
                d1.Paramet_cm.Add("@cat1", cat1);
                d1.DB_dr = d1.DataReaderDB_parameters(d1.SQL_command, d1.Paramet_cm);
                Category2.Items.Clear();
                while (d1.DB_dr.Read())
                {
                    Category2.Items.Add(new ListItem(d1.DB_dr["Menu_Name"].ToString(), d1.DB_dr["Menu_id"].ToString()));
                }
                d1.DataReader_Dispose();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        /// <summary>
        /// [自訂欄位]修改狀態
        /// </summary>
        /// <param name="id">單別</param>
        /// <param name="status">狀態</param>
        [WebMethod]
        public static void IsEdit(string id, string status)
        {
            try
            {
                string d1_sql = "UPDATE dk_TemplateFields SET Is_Edit = @Is_Edit WHERE Form_Id = @Form_Id";
                DB_Action d1 = new DB_Action();
                d1.SQL_command = d1_sql;
                d1.Paramet_cm.Clear();
                d1.Paramet_cm.Add("@Form_Id", id);
                d1.Paramet_cm.Add("@Is_Edit", status);
                d1.DB_dr = d1.DataReaderDB_parameters(d1.SQL_command, d1.Paramet_cm);
            }
            catch (Exception e)
            {
                throw e;
            }
        }


        /// <summary>
        /// [自訂欄位]存檔
        /// </summary>
        [WebMethod]
        public static string Save(Dictionary<string, object> postData)
        {
            Now_date time_st = new Now_date(); //系統時間
            Set_Cookies setCookies = new Set_Cookies();

            try
            {
                string formId = postData.Values.First().ToString();
                string formTable = postData.ElementAt(1).Value.ToString();
                string cat1 = postData.ElementAt(2).Value.ToString();
                string cat2 = postData.ElementAt(3).Value.ToString();
                string subject = postData.ElementAt(4).Value.ToString().Replace("[", "").Replace("]", "");
                string noSubject = postData.ElementAt(5).Value.ToString();
                string importance = postData.ElementAt(6).Value.ToString();
                string formMemo = postData.ElementAt(7).Value.ToString();
                var jsonData = new JavaScriptSerializer().Serialize(postData.Values.Last());
                string returnStr = "";

                //將JSON轉為JArray
                JArray arrayData = JArray.Parse(jsonData);

                for (int i = 0; i < arrayData.Count; i++)
                {
                    string id = arrayData[i]["id"].ToString();
                    string title = arrayData[i]["title"].ToString();
                    string name = arrayData[i]["name"].ToString();
                    string ord = arrayData[i]["ord"].ToString();
                    string isWork = arrayData[i]["isWork"].ToString();
                    string required = arrayData[i]["required"].ToString();
                    string type = arrayData[i]["type"].ToString();
                    string dataType = arrayData[i]["dataType"].ToString();
                    string max = arrayData[i]["max"].ToString();
                    string decimalValue = arrayData[i]["decimal"].ToString();
                    string defaultValue = arrayData[i]["default"].ToString();
                    string canEdit = arrayData[i]["canEdit"].ToString();
                    string rule = arrayData[i]["rule"].ToString();
                    string tips = arrayData[i]["tips"].ToString();
                    string item = arrayData[i]["item"].ToString();
                    string memo = arrayData[i]["memo"].ToString();
                    string formType = arrayData[i]["formType"].ToString();

                    string d1_sql = "";
                    DB_Action d1 = new DB_Action();
                    d1.Paramet_cm.Clear();
                    d1.Paramet_cm.Add("@id", id);
                    d1.Paramet_cm.Add("@TemplateFields_Title", title);
                    d1.Paramet_cm.Add("@TemplateFields_Name", name);
                    d1.Paramet_cm.Add("@Form_Id", formId);
                    d1.Paramet_cm.Add("@Form_Type", formType);
                    d1.Paramet_cm.Add("@TemplateFields_Ord", ord);
                    d1.Paramet_cm.Add("@TemplateFields_IsWork", isWork);
                    d1.Paramet_cm.Add("@TemplateFields_Required", required);
                    d1.Paramet_cm.Add("@TemplateFields_Type", type);
                    d1.Paramet_cm.Add("@TemplateFields_DataType", dataType);
                    d1.Paramet_cm.Add("@TemplateFields_Max", max);
                    d1.Paramet_cm.Add("@TemplateFields_Decimal", decimalValue);
                    d1.Paramet_cm.Add("@TemplateFields_CanEdit", canEdit);
                    d1.Paramet_cm.Add("@TemplateFields_Rule", rule);
                    d1.Paramet_cm.Add("@TemplateFields_Tips", tips);
                    d1.Paramet_cm.Add("@TemplateFields_Item", item);
                    d1.Paramet_cm.Add("@TemplateFields_Default", defaultValue);
                    d1.Paramet_cm.Add("@TemplateFields_Memo", memo);
                    d1.Paramet_cm.Add("@Is_Edit", "0");
                    d1.Paramet_cm.Add("@TemplateFields_CreateDate", time_st.Now_st());
                    d1.Paramet_cm.Add("@TemplateFields_Update_User", setCookies.GetFromCookie("LoginUser", "Account"));
                    d1.Paramet_cm.Add("@TemplateFields_UpdateDate", time_st.Now_st());

                    if (dataType == "2" && max == "0")
                    {
                        return "失敗：欄位名稱：「" + title + "」欄位長度不可為0";
                    }

                    //先判斷是否存在，若存在則先刪除再新增
                    if (CheckRepeatForms(formId))
                    {
                        string del_sql = @"DELETE dk_TemplateFields WHERE Form_Id = @Form_Id AND Is_Edit = 1";
                        DB_Action del = new DB_Action();
                        del.Paramet_cm.Clear();
                        del.Paramet_cm.Add("@Form_Id", formId);
                        del.SQL_command = del_sql;
                        del.DB_dr = del.DataReaderDB_parameters(del.SQL_command, del.Paramet_cm);
                    }

                    if (CheckRepeat(name, formId, formType))
                    {
                        return "失敗：欄位名稱：「" + title + "」已重複";
                    }

                    d1_sql = @"
                        INSERT INTO dk_TemplateFields
                            (TemplateFields_Title
                            ,TemplateFields_Name
                            ,Form_Id
                            ,Form_Type
                            ,TemplateFields_Ord
                            ,TemplateFields_IsWork
                            ,TemplateFields_Required
                            ,TemplateFields_Type
                            ,TemplateFields_DataType
                            ,TemplateFields_Max
                            ,TemplateFields_Decimal
                            ,TemplateFields_CanEdit
                            ,TemplateFields_Rule
                            ,TemplateFields_Tips
                            ,TemplateFields_Item
                            ,TemplateFields_Default
                            ,TemplateFields_Memo
                            ,Is_Edit
                            ,TemplateFields_CreateDate
                            ,TemplateFields_Update_User
                            ,TemplateFields_UpdateDate)
                        VALUES
                            (@TemplateFields_Title
                            ,@TemplateFields_Name
                            ,@Form_Id
                            ,@Form_Type
                            ,@TemplateFields_Ord
                            ,@TemplateFields_IsWork
                            ,@TemplateFields_Required
                            ,@TemplateFields_Type
                            ,@TemplateFields_DataType
                            ,@TemplateFields_Max
                            ,@TemplateFields_Decimal
                            ,@TemplateFields_CanEdit
                            ,@TemplateFields_Rule
                            ,@TemplateFields_Tips
                            ,@TemplateFields_Item
                            ,@TemplateFields_Default
                            ,@TemplateFields_Memo
                            ,@Is_Edit
                            ,@TemplateFields_CreateDate
                            ,@TemplateFields_Update_User
                            ,@TemplateFields_UpdateDate)";

                    d1.SQL_command = d1_sql;
                    d1.DB_dr = d1.DataReaderDB_parameters(d1.SQL_command, d1.Paramet_cm);
                }
                if (UpdateForms(formId, cat1, cat2, subject, noSubject, importance, formMemo) == "success")
                {
                    if (UpdateMenu(formTable, cat2) == "success")
                    {
                        if (returnStr == "")
                        {
                            returnStr = "更新成功";
                        }
                        return returnStr;
                    }
                    else
                    {
                        return "失敗";
                    }
                }
                else
                {
                    return "失敗";
                }
            }
            catch (Exception e)
            {
                return e.ToString();
            }

        }


        /// <summary>
        /// [自訂欄位]檢查是否存在
        /// </summary>
        public static bool CheckRepeatForms(string id)
        {
            bool isExist = false;
            string d1_sql = "";
            d1_sql = "SELECT COUNT(*)count FROM dk_TemplateFields WHERE Form_Id = @Form_Id";

            DB_Action d1 = new DB_Action();
            d1.SQL_command = d1_sql;
            d1.Paramet_cm.Clear();
            d1.Paramet_cm.Add("@Form_Id", id);
            d1.DB_dr = d1.DataReaderDB_parameters(d1.SQL_command, d1.Paramet_cm);
            while (d1.DB_dr.Read())
            {
                string count = d1.DB_dr["count"].ToString();
                if (count == "0") isExist = false;
                else isExist = true;
            }
            d1.DataReader_Dispose();

            return isExist;
        }


        /// <summary>
        /// 更新[單別]修改時間、自訂主旨
        /// </summary>
        /// <param name="formId">單別</param>
        /// <param name="subject">主旨</param>
        /// <param name="noSubject">不使用自訂主旨</param>

        public static string UpdateForms(string formId, string cat1, string cat2, string subject, string noSubject, string importance, string formMemo)
        {
            Now_date time_st = new Now_date(); //系統時間
            Set_Cookies setCookies = new Set_Cookies();

            try
            {
                string d1_sql = "";
                DB_Action d1 = new DB_Action();
                d1.Paramet_cm.Clear();
                d1.Paramet_cm.Add("@formId", formId);
                d1.Paramet_cm.Add("@Forms_Cat1", cat1);
                d1.Paramet_cm.Add("@Forms_Cat2", cat2);
                d1.Paramet_cm.Add("@Forms_Subject", subject);
                d1.Paramet_cm.Add("@Forms_NoSubject", noSubject);
                d1.Paramet_cm.Add("@Forms_Importance", importance);
                d1.Paramet_cm.Add("@Forms_Memo", formMemo);
                d1.Paramet_cm.Add("@Forms_Update_User", setCookies.GetFromCookie("LoginUser", "Account"));
                d1.Paramet_cm.Add("@Forms_UpdateDate", time_st.Now_st());

                d1_sql = @"
                UPDATE dk_Forms SET 
                    Forms_Cat1 = @Forms_Cat1
                    ,Forms_Cat2 = @Forms_Cat2
                    ,Forms_Subject = @Forms_Subject
                    ,Forms_NoSubject = @Forms_NoSubject
                    ,Forms_Importance = @Forms_Importance
                    ,Forms_Memo = @Forms_Memo
                    ,Forms_Update_User = @Forms_Update_User
                    ,Forms_UpdateDate = @Forms_UpdateDate
                WHERE Forms_id=@formId";

                d1.SQL_command = d1_sql;
                d1.DB_dr = d1.DataReaderDB_parameters(d1.SQL_command, d1.Paramet_cm);
                d1.DataReader_Dispose();

                return "success";
            }
            catch (Exception e)
            {
                return e.ToString();
            }
        }

        /// <summary>
        /// 更新[目錄]類別
        /// </summary>
        /// <param name="tableName">資料表名稱</param>
        public static string UpdateMenu(string tableName, string cat2)
        {
            Now_date time_st = new Now_date(); //系統時間
            Set_Cookies setCookies = new Set_Cookies();

            try
            {
                string d1_sql = "";
                DB_Action d1 = new DB_Action();
                d1.Paramet_cm.Clear();
                d1.Paramet_cm.Add("@Menu_ParentId", cat2);
                d1.Paramet_cm.Add("@Menu_Path", "Requisitions.aspx?form=" + tableName);
                d1.Paramet_cm.Add("@Menu_Update_User", setCookies.GetFromCookie("LoginUser", "Account"));
                d1.Paramet_cm.Add("@Menu_UpdateDate", time_st.Now_st());

                d1_sql = @"
                UPDATE dk_Menu SET 
                    Menu_ParentId = @Menu_ParentId
                    ,Menu_Update_User = @Menu_Update_User
                    ,Menu_UpdateDate = @Menu_UpdateDate
                WHERE Menu_Path=@Menu_Path";

                d1.SQL_command = d1_sql;
                d1.DB_dr = d1.DataReaderDB_parameters(d1.SQL_command, d1.Paramet_cm);
                d1.DataReader_Dispose();

                return "success";
            }
            catch (Exception e)
            {
                return e.ToString();
                throw;
            }
        }


        /// <summary>
        /// 載入[自訂主旨]可輸入欄位
        /// </summary>
        [WebMethod]
        public static List<string> GetSubjectFields(Dictionary<string, object> postData)
        {
            string formId = postData.Values.First().ToString();
            List<string> list = new List<string>();
            string d1_sql = "";
            DB_Action d1 = new DB_Action();
            d1.Paramet_cm.Clear();
            d1.Paramet_cm.Add("@formId", formId);

            d1_sql = @"SELECT TemplateFields_Title FROM dk_TemplateFields WHERE Form_Id=@formId AND Form_Type=1";

            d1.SQL_command = d1_sql;
            d1.DB_dr = d1.DataReaderDB_parameters(d1.SQL_command, d1.Paramet_cm);
            while (d1.DB_dr.Read())
            {
                list.Add("{" + d1.DB_dr["TemplateFields_Title"].ToString() + "}");
            }
            d1.DataReader_Dispose();
            return list;
        }


        /// <summary>
        /// 載入[共用欄位]可輸入欄位
        /// </summary>
        [WebMethod]
        public static List<Tuple<string, string>> GetCommonFields(Dictionary<string, object> postData)
        {
            List<Tuple<string, string>> list = new List<Tuple<string, string>>();
            string d1_sql = "";
            DB_Action d1 = new DB_Action();
            d1.Paramet_cm.Clear();
            d1_sql = @"SELECT CommonFields_Title,CommonFields_Name FROM dk_CommonFields";
            d1.SQL_command = d1_sql;
            d1.DB_dr = d1.DataReaderDB_parameters(d1.SQL_command, d1.Paramet_cm);
            while (d1.DB_dr.Read())
            {
                list.Add(new Tuple<string, string>(d1.DB_dr["CommonFields_Title"].ToString(), d1.DB_dr["CommonFields_Name"].ToString()));
            }
            d1.DataReader_Dispose();
            return list;
        }


        /// <summary>
        /// 載入[共用欄位]資訊
        /// </summary>
        [WebMethod]
        public static List<string> LoadCommonFields(Dictionary<string, object> postData)
        {
            List<string> list = new List<string>();
            string title = postData.Values.First().ToString();
            string d1_sql = "";
            DB_Action d1 = new DB_Action();
            d1.Paramet_cm.Clear();
            d1.Paramet_cm.Add("@title", title);

            d1_sql = @"SELECT * FROM dk_CommonFields WHERE CommonFields_Title=@title";
            d1.SQL_command = d1_sql;
            d1.DB_dr = d1.DataReaderDB_parameters(d1.SQL_command, d1.Paramet_cm);
            while (d1.DB_dr.Read())
            {
                list.Add(d1.DB_dr["CommonFields_Title"].ToString());
                list.Add(d1.DB_dr["CommonFields_Name"].ToString());
                list.Add(d1.DB_dr["CommonFields_Ord"].ToString());
                list.Add(d1.DB_dr["CommonFields_IsWork"].ToString());
                list.Add(d1.DB_dr["CommonFields_Required"].ToString());
                list.Add(d1.DB_dr["CommonFields_Type"].ToString());
                list.Add(d1.DB_dr["CommonFields_DataType"].ToString());
                list.Add(d1.DB_dr["CommonFields_Max"].ToString());
                list.Add(d1.DB_dr["CommonFields_Decimal"].ToString());
                list.Add(d1.DB_dr["CommonFields_Default"].ToString());
                list.Add(d1.DB_dr["CommonFields_Rule"].ToString());
                list.Add(d1.DB_dr["CommonFields_Tips"].ToString());
                list.Add(d1.DB_dr["CommonFields_Item"].ToString());
            }
            d1.DataReader_Dispose();
            return list;
        }
    }
