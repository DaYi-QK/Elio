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


    public partial class CommonFields : System.Web.UI.Page
    {
        string id = "";
        tool tools = new tool();
        protected void Page_Load(object sender, EventArgs e)
        {
        if (!IsPostBack)
        {
            Load_CommonField();
            Load_CommonFormula();
        }
        }


        /// <summary>
        /// 載入[共用欄位]修改內容
        /// </summary>
        public void Load_CommonField()
        {
            //單頭
            string d1_st = "";
            int rowNum = 0;
            string d1_sql = @"SELECT * FROM dk_CommonFields ORDER BY CommonFields_Ord,CommonFields_Title";

            DB_Action d1 = new DB_Action();
            d1.SQL_command = d1_sql;
            d1.Paramet_cm.Clear();
            d1.DB_dr = d1.DataReaderDB_parameters(d1.SQL_command, d1.Paramet_cm);
            while (d1.DB_dr.Read())
            {
                string id = d1.DB_dr["CommonFields_id"].ToString();
                string name = d1.DB_dr["CommonFields_Name"].ToString();
                string title = d1.DB_dr["CommonFields_Title"].ToString();
                string table = d1.DB_dr["CommonFields_Table"].ToString();
                string ord = d1.DB_dr["CommonFields_Ord"].ToString();
                string iswork = d1.DB_dr["CommonFields_IsWork"].ToString();
                string required = d1.DB_dr["CommonFields_Required"].ToString();
                string type = d1.DB_dr["CommonFields_Type"].ToString();
                string dataType = d1.DB_dr["CommonFields_DataType"].ToString();
                string max = d1.DB_dr["CommonFields_Max"].ToString();
                string decimal_value = d1.DB_dr["CommonFields_Decimal"].ToString();
                string rule = d1.DB_dr["CommonFields_Rule"].ToString();
                string tips = d1.DB_dr["CommonFields_Tips"].ToString();
                string item = d1.DB_dr["CommonFields_Item"].ToString();
                string default_value = d1.DB_dr["CommonFields_Default"].ToString();
                string memo = d1.DB_dr["CommonFields_Memo"].ToString();

                rowNum++;
                d1_st = d1_st + "<tr>";
                d1_st = d1_st + "<td class=\"num-1\">" + rowNum + "</td>";
                d1_st = d1_st + "<td><input class=\"form-control form-control-sm\" type=\"hidden\" value=\"" + id + "\"/></td>";
                d1_st = d1_st + "<td><input class=\"form-control form-control-sm\" type=\"text\" value=\"" + title + "\"/></td>";
                d1_st = d1_st + "<td><input class=\"form-control form-control-sm\" type=\"text\" value=\"" + name + "\"/></td>";
                d1_st = d1_st + "<td><input class=\"form-control form-control-sm\" type=\"text\" value=\"" + table + "\"/></td>";
                d1_st = d1_st + "<td><input class=\"form-control form-control-sm text-end\" type=\"text\" value=\"" + ord + "\" onkeyup=\"value=value.replace(/[^0-9]/g,'')\"/></td>";
                d1_st = d1_st + "<td><select>";
                if (iswork == "1")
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

                d1_st = d1_st + "<td><select>";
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

                d1_st = d1_st + "<td><select class=\"selectType\">";
                switch (type)
                {
                    case "1":
                        d1_st = d1_st + "<option value=\"1\" selected>單行輸入框(TextBox)</option>";
                        d1_st = d1_st + "<option value=\"2\">選項按鈕(Radio)</option>";
                        d1_st = d1_st + "<option value=\"3\">核取方塊(Checkbox)</option>";
                        d1_st = d1_st + "<option value=\"4\">多行輸入框(Textarea)</option>";
                        d1_st = d1_st + "<option value=\"5\">下拉選項(Select)</option>";
                        break;
                    case "2":
                        d1_st = d1_st + "<option value=\"1\">單行輸入框(TextBox)</option>";
                        d1_st = d1_st + "<option value=\"2\" selected>選項按鈕(Radio)</option>";
                        d1_st = d1_st + "<option value=\"3\">核取方塊(Checkbox)</option>";
                        d1_st = d1_st + "<option value=\"4\">多行輸入框(Textarea)</option>";
                        d1_st = d1_st + "<option value=\"5\">下拉選項(Select)</option>";
                        break;
                    case "3":
                        d1_st = d1_st + "<option value=\"1\">單行輸入框(TextBox)</option>";
                        d1_st = d1_st + "<option value=\"2\">選項按鈕(Radio)</option>";
                        d1_st = d1_st + "<option value=\"3\" selected>核取方塊(Checkbox)</option>";
                        d1_st = d1_st + "<option value=\"4\">多行輸入框(Textarea)</option>";
                        d1_st = d1_st + "<option value=\"5\">下拉選項(Select)</option>";
                        break;
                    case "4":
                        d1_st = d1_st + "<option value=\"1\">單行輸入框(TextBox)</option>";
                        d1_st = d1_st + "<option value=\"2\">選項按鈕(Radio)</option>";
                        d1_st = d1_st + "<option value=\"3\">核取方塊(Checkbox)</option>";
                        d1_st = d1_st + "<option value=\"4\" selected>多行輸入框(Textarea)</option>";
                        d1_st = d1_st + "<option value=\"5\">下拉選項(Select)</option>";
                        break;
                    case "5":
                        d1_st = d1_st + "<option value=\"1\">單行輸入框(TextBox)</option>";
                        d1_st = d1_st + "<option value=\"2\">選項按鈕(Radio)</option>";
                        d1_st = d1_st + "<option value=\"3\">核取方塊(Checkbox)</option>";
                        d1_st = d1_st + "<option value=\"4\">多行輸入框(Textarea)</option>";
                        d1_st = d1_st + "<option value=\"5\" selected>下拉選項(Select)</option>";
                        break;
                    default:
                        break;
                }
                d1_st = d1_st + "</select></td>";

                d1_st = d1_st + "<td><select class=\"selectDataType\">";
                switch (dataType)
                {
                    case "1":
                        d1_st = d1_st + "<option value=\"1\" selected>文字</option>";
                        d1_st = d1_st + "<option value=\"2\">數字</option>";
                        d1_st = d1_st + "<option value=\"3\">日期</option>";
                        d1_st = d1_st + "<option value=\"4\">日期+時間</option>";
                        break;
                    case "2":
                        d1_st = d1_st + "<option value=\"1\">文字</option>";
                        d1_st = d1_st + "<option value=\"2\" selected>數字</option>";
                        d1_st = d1_st + "<option value=\"3\">日期</option>";
                        d1_st = d1_st + "<option value=\"4\">日期+時間</option>";
                        break;
                    case "3":
                        d1_st = d1_st + "<option value=\"1\">文字</option>";
                        d1_st = d1_st + "<option value=\"2\">數字</option>";
                        d1_st = d1_st + "<option value=\"3\" selected>日期</option>";
                        d1_st = d1_st + "<option value=\"4\">日期+時間</option>";
                        break;
                    case "4":
                        d1_st = d1_st + "<option value=\"1\">文字</option>";
                        d1_st = d1_st + "<option value=\"2\">數字</option>";
                        d1_st = d1_st + "<option value=\"3\">日期</option>";
                        d1_st = d1_st + "<option value=\"4\" selected>日期+時間</option>";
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
                    d1_st = d1_st + "<td><input class=\"form-control form-control-sm text-end inputMax\" type=\"text\" value=\"" + decimal_value + "\" onkeyup=\"value=value.replace(/[^0-9]/g,'')\"/></td>";
                    d1_st = d1_st + "<td><input class=\"form-control form-control-sm text-end\" type=\"text\" value=\"" + default_value + "\"/></td>";
                }
                else
                {
                    d1_st = d1_st + "<td><input class=\"form-control form-control-sm text-end\" type=\"text\" value=\"" + decimal_value + "\" disabled/></td>";
                    d1_st = d1_st + "<td><input class=\"form-control form-control-sm\" type=\"text\" value=\"" + default_value + "\"/></td>";
                }
                d1_st = d1_st + "<td><input class=\"form-control form-control-sm\" type=\"text\" value=\"" + rule + "\"/></td>";
                d1_st = d1_st + "<td><input class=\"form-control form-control-sm\" type=\"text\" value=\"" + tips + "\"/></td>";
                d1_st = d1_st + "<td><input class=\"form-control form-control-sm\" type=\"text\" value=\"" + item + "\" placeholder=\"請使用,區隔\"/></td>";
                d1_st = d1_st + "<td><input class=\"form-control form-control-sm\" type=\"text\" value=\"" + memo + "\"/></td>";

                d1_st = d1_st + "</tr>";

                Lit_Fields.Text = d1_st;
            }

            d1.DataReader_Dispose();
        }


        /// <summary>
        /// 載入[運算公式]修改內容
        /// </summary>
        public void Load_CommonFormula()
        {
            //單頭
            string d1_st = "";
            int rowNum = 0;
            string d1_sql = @"SELECT * FROM dk_CommonFormula ORDER BY CommonFormula_id";

            DB_Action d1 = new DB_Action();
            d1.SQL_command = d1_sql;
            d1.Paramet_cm.Clear();
            d1.DB_dr = d1.DataReaderDB_parameters(d1.SQL_command, d1.Paramet_cm);
            while (d1.DB_dr.Read())
            {
                string id = d1.DB_dr["CommonFormula_id"].ToString();
                string name = d1.DB_dr["CommonFormula_Name"].ToString();
                string title = d1.DB_dr["CommonFormula_Title"].ToString();
                string type = d1.DB_dr["CommonFormula_Type"].ToString();
                string formula = d1.DB_dr["CommonFormula_Formula"].ToString();
                string memo = d1.DB_dr["CommonFormula_Memo"].ToString();

                rowNum++;
                d1_st = d1_st + "<tr>";
                d1_st = d1_st + "<td class=\"num-2\">" + rowNum + "</td>";
                d1_st = d1_st + "<td><input class=\"form-control form-control-sm\" type=\"hidden\" value=\"" + id + "\"/></td>";
                d1_st = d1_st + "<td><input class=\"form-control form-control-sm fieldsTitle\" type=\"text\" value=\"" + title + "\"/></td>";
                d1_st = d1_st + "<td><input class=\"form-control form-control-sm\" type=\"text\" value=\"" + name + "\" disabled/></td>";
                d1_st = d1_st + "<td><select class=\"selectType\">";
                switch (type)
                {
                    case "1":
                        d1_st = d1_st + "<option value=\"1\" selected>單頭</option>";
                        d1_st = d1_st + "<option value=\"2\">單身</option>";
                        break;
                    case "2":
                        d1_st = d1_st + "<option value=\"1\">單頭</option>";
                        d1_st = d1_st + "<option value=\"2\" selected>單身</option>";
                        break;
                    default:
                        break;
                }
                d1_st = d1_st + "</select></td>";
                d1_st = d1_st + "<td><input class=\"form-control form-control-sm\" type=\"text\" value=\"" + formula + "\"/></td>";
                d1_st = d1_st + "<td><input class=\"form-control form-control-sm\" type=\"text\" value=\"" + memo + "\"/></td>";

                d1_st = d1_st + "</tr>";

                Lit_Formula.Text = d1_st;
            }

            d1.DataReader_Dispose();
        }


        /// <summary>
        /// 檢查[欄位名稱]是否重複
        /// </summary>
        /// <param name="name">欄位名稱</param>
        /// <param name="type">共用欄位/運算公式</param>
        public static bool CheckRepeat(string name, int type)
        {
            string d1_sql = "";
            bool isRepeat = false;

            DB_Action d1 = new DB_Action();
            if (type == 1)
            {
                d1_sql = @"
                SELECT COUNT(*)Count FROM dk_CommonFields
                WHERE 
                CommonFields_Name = @CommonFields_Name";

                d1.SQL_command = d1_sql;
                d1.Paramet_cm.Clear();
                d1.Paramet_cm.Add("@CommonFields_Name", name);
                d1.DB_dr = d1.DataReaderDB_parameters(d1.SQL_command, d1.Paramet_cm);

                while (d1.DB_dr.Read())
                {
                    if (Convert.ToDecimal(d1.DB_dr["Count"]) == 0)
                        isRepeat = false;
                    else
                        isRepeat = true;
                }
            }
            else
            {
                d1_sql = @"
                SELECT COUNT(*)Count FROM dk_CommonFormula
                WHERE 
                CommonFormula_Name = @CommonFormula_Name";

                d1.SQL_command = d1_sql;
                d1.Paramet_cm.Clear();
                d1.Paramet_cm.Add("@CommonFormula_Name", name);
                d1.DB_dr = d1.DataReaderDB_parameters(d1.SQL_command, d1.Paramet_cm);

                while (d1.DB_dr.Read())
                {
                    if (Convert.ToDecimal(d1.DB_dr["Count"]) == 0)
                        isRepeat = false;
                    else
                        isRepeat = true;
                }
            }
            d1.DataReader_Dispose();
            return isRepeat;
        }


        /// <summary>
        /// [共用欄位]、[運算公式]存檔
        /// </summary>
        [WebMethod]
        public static string Save(Dictionary<string, object> postData)
        {
            Now_date time_st = new Now_date(); //系統時間

            try
            {
                var jsonDataFields = new JavaScriptSerializer().Serialize(postData.Values.First());
                var jsonDataFormula = new JavaScriptSerializer().Serialize(postData.Values.Last());

                //將JSON轉為JArray
                string strFields = "";
                string strFormula = "";

                strFields = SaveFields(JArray.Parse(jsonDataFields));

                if (strFields.Contains("已重複"))
                {
                    return strFields;
                }
                else
                {
                    strFormula = SaveFormula(JArray.Parse(jsonDataFormula));

                    if (strFields.Contains("已重複"))
                    {
                        return strFields;
                    }
                    else
                    {
                        return "存檔成功";
                    }
                }

            }
            catch (Exception e)
            {
                return e.ToString();
            }

        }

        /// <summary>
        /// [共用欄位]存檔
        /// </summary>
        public static string SaveFields(JArray arrayData)
        {
            Now_date time_st = new Now_date(); //系統時間
            Set_Cookies setCookies = new Set_Cookies();
            string returnStr = "";
            try
            {
                for (int i = 0; i < arrayData.Count; i++)
                {
                    string id = arrayData[i]["id"].ToString();
                    string title = arrayData[i]["title"].ToString();
                    string name = arrayData[i]["name"].ToString();
                    string table = arrayData[i]["table"].ToString();
                    string ord = arrayData[i]["ord"].ToString();
                    string isWork = arrayData[i]["isWork"].ToString();
                    string required = arrayData[i]["required"].ToString();
                    string type = arrayData[i]["type"].ToString();
                    string dataType = arrayData[i]["dataType"].ToString();
                    string max = arrayData[i]["max"].ToString();
                    string decimal_value = arrayData[i]["decimal"].ToString();
                    string default_value = arrayData[i]["default"].ToString();
                    string rule = arrayData[i]["rule"].ToString();
                    string tips = arrayData[i]["tips"].ToString();
                    string item = arrayData[i]["item"].ToString();
                    string memo = arrayData[i]["memo"].ToString();

                    string d1_sql = "";
                    DB_Action d1 = new DB_Action();
                    d1.Paramet_cm.Clear();
                    d1.Paramet_cm.Add("@id", id);
                    d1.Paramet_cm.Add("@CommonFields_Title", title);
                    d1.Paramet_cm.Add("@CommonFields_Name", name);
                    d1.Paramet_cm.Add("@CommonFields_Table", table);
                    d1.Paramet_cm.Add("@CommonFields_Ord", ord);
                    d1.Paramet_cm.Add("@CommonFields_IsWork", isWork);
                    d1.Paramet_cm.Add("@CommonFields_Required", required);
                    d1.Paramet_cm.Add("@CommonFields_Type", type);
                    d1.Paramet_cm.Add("@CommonFields_DataType", dataType);
                    d1.Paramet_cm.Add("@CommonFields_Max", max);
                    d1.Paramet_cm.Add("@CommonFields_Decimal", decimal_value);
                    d1.Paramet_cm.Add("@CommonFields_Rule", rule);
                    d1.Paramet_cm.Add("@CommonFields_Tips", tips);
                    d1.Paramet_cm.Add("@CommonFields_Item", item);
                    d1.Paramet_cm.Add("@CommonFields_Default", default_value);
                    d1.Paramet_cm.Add("@CommonFields_Memo", memo);
                    d1.Paramet_cm.Add("@CommonFields_CreateDate", time_st.Now_st());
                    d1.Paramet_cm.Add("@CommonFields_Update_User", setCookies.GetFromCookie("LoginUser", "Account"));
                    d1.Paramet_cm.Add("@CommonFields_UpdateDate", time_st.Now_st());

                    if (id == "")
                    {
                        if (CheckRepeat(name, 1))
                        {
                            return returnStr = "欄位名稱：「" + title + "」已重複";
                        }
                        else
                        {
                            d1_sql = @"
                            INSERT INTO dk_CommonFields
                                (CommonFields_Title
                                ,CommonFields_Name
                                ,CommonFields_Table
                                ,CommonFields_Ord
                                ,CommonFields_IsWork
                                ,CommonFields_Required
                                ,CommonFields_Type
                                ,CommonFields_DataType
                                ,CommonFields_Max
                                ,CommonFields_Decimal
                                ,CommonFields_Rule
                                ,CommonFields_Tips
                                ,CommonFields_Item
                                ,CommonFields_Default
                                ,CommonFields_Memo
                                ,CommonFields_CreateDate
                                ,CommonFields_Update_User
                                ,CommonFields_UpdateDate)
                            VALUES
                                (@CommonFields_Title
                                ,@CommonFields_Name
                                ,@CommonFields_Table
                                ,@CommonFields_Ord
                                ,@CommonFields_IsWork
                                ,@CommonFields_Required
                                ,@CommonFields_Type
                                ,@CommonFields_DataType
                                ,@CommonFields_Max
                                ,@CommonFields_Decimal
                                ,@CommonFields_Rule
                                ,@CommonFields_Tips
                                ,@CommonFields_Item
                                ,@CommonFields_Default
                                ,@CommonFields_Memo
                                ,@CommonFields_CreateDate
                                ,@CommonFields_Update_User
                                ,@CommonFields_UpdateDate)";
                            d1.SQL_command = d1_sql;
                            d1.DB_dr = d1.DataReaderDB_parameters(d1.SQL_command, d1.Paramet_cm);
                        }
                    }
                    else
                    {
                        d1_sql = @"
                        UPDATE dk_CommonFields SET
                            CommonFields_Title = @CommonFields_Title
                            ,CommonFields_Name = @CommonFields_Name
                            ,CommonFields_Table = @CommonFields_Table
                            ,CommonFields_Ord = @CommonFields_Ord
                            ,CommonFields_IsWork = @CommonFields_IsWork
                            ,CommonFields_Required = @CommonFields_Required
                            ,CommonFields_Type = @CommonFields_Type
                            ,CommonFields_DataType = @CommonFields_DataType
                            ,CommonFields_Max = @CommonFields_Max
                            ,CommonFields_Decimal = @CommonFields_Decimal
                            ,CommonFields_Rule = @CommonFields_Rule
                            ,CommonFields_Tips = @CommonFields_Tips
                            ,CommonFields_Item = @CommonFields_Item
                            ,CommonFields_Default = @CommonFields_Default
                            ,CommonFields_Memo = @CommonFields_Memo
                            ,CommonFields_Update_User = @CommonFields_Update_User
                            ,CommonFields_UpdateDate = @CommonFields_UpdateDate
                        WHERE CommonFields_id = @id";

                        d1.SQL_command = d1_sql;
                        d1.DB_dr = d1.DataReaderDB_parameters(d1.SQL_command, d1.Paramet_cm);

                    }
                    returnStr = "共用欄位存檔成功";
                }
            }
            catch (Exception e)
            {
                returnStr = e.Message.ToString();
                throw;
            }
            return returnStr;
        }


        /// <summary>
        /// [運算公式]存檔
        /// </summary>
        public static string SaveFormula(JArray arrayData)
        {

            Now_date time_st = new Now_date(); //系統時間
            Set_Cookies setCookies = new Set_Cookies();
            string returnStr = "";
            try
            {
                for (int i = 0; i < arrayData.Count; i++)
                {
                    string id = arrayData[i]["id"].ToString();
                    string title = arrayData[i]["title"].ToString();
                    string name = arrayData[i]["name"].ToString();
                    string type = arrayData[i]["type"].ToString();
                    string formula = arrayData[i]["formula"].ToString();
                    string memo = arrayData[i]["memo"].ToString();

                    string d1_sql = "";
                    DB_Action d1 = new DB_Action();
                    d1.Paramet_cm.Clear();
                    d1.Paramet_cm.Add("@id", id);
                    d1.Paramet_cm.Add("@CommonFormula_Title", title);
                    d1.Paramet_cm.Add("@CommonFormula_Name", name);
                    d1.Paramet_cm.Add("@CommonFormula_Type", type);
                    d1.Paramet_cm.Add("@CommonFormula_Formula", formula);
                    d1.Paramet_cm.Add("@CommonFormula_Memo", memo);
                    d1.Paramet_cm.Add("@CommonFormula_CreateDate", time_st.Now_st());
                    d1.Paramet_cm.Add("@CommonFormula_Update_User", setCookies.GetFromCookie("LoginUser", "Account"));
                    d1.Paramet_cm.Add("@CommonFormula_UpdateDate", time_st.Now_st());

                    if (id == "")
                    {
                        if (CheckRepeat(name, 2))
                        {
                            return returnStr = "公式名稱：「" + title + "」已重複";
                        }
                        else
                        {
                            d1_sql = @"
                            INSERT INTO dk_CommonFormula
                                (CommonFormula_Title
                                ,CommonFormula_Name
                                ,CommonFormula_Type
                                ,CommonFormula_Formula
                                ,CommonFormula_Memo
                                ,CommonFormula_CreateDate
                                ,CommonFormula_Update_User
                                ,CommonFormula_UpdateDate)
                            VALUES
                                (@CommonFormula_Title
                                ,@CommonFormula_Name
                                ,@CommonFormula_Type
                                ,@CommonFormula_Formula
                                ,@CommonFormula_Memo
                                ,@CommonFormula_CreateDate
                                ,@CommonFormula_Update_User
                                ,@CommonFormula_UpdateDate)";
                            d1.SQL_command = d1_sql;
                            d1.DB_dr = d1.DataReaderDB_parameters(d1.SQL_command, d1.Paramet_cm);
                        }
                    }
                    else
                    {
                        d1_sql = @"
                        UPDATE dk_CommonFormula SET
                            CommonFormula_Title = @CommonFormula_Title
                            ,CommonFormula_Name = @CommonFormula_Name
                            ,CommonFormula_Type = @CommonFormula_Type
                            ,CommonFormula_Formula = @CommonFormula_Formula
                            ,CommonFormula_Memo = @CommonFormula_Memo
                            ,CommonFormula_Update_User = @CommonFormula_Update_User
                            ,CommonFormula_UpdateDate = @CommonFormula_UpdateDate
                        WHERE CommonFormula_id = @id";

                        d1.SQL_command = d1_sql;
                        d1.DB_dr = d1.DataReaderDB_parameters(d1.SQL_command, d1.Paramet_cm);
                    }
                    returnStr = "運算公式存檔成功";
                }
            }
            catch (Exception e)
            {
                returnStr = e.Message.ToString();
                throw;
            }
            return returnStr;
        }
    }
