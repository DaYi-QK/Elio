using Microsoft.SqlServer.Server;
using Newtonsoft.Json.Linq;
//using OlympusProject.App_Code;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Drawing;
using System.EnterpriseServices.CompensatingResourceManager;
using System.IO;
using System.Linq;
using System.Reflection.Emit;
using System.Text.RegularExpressions;
using System.Threading;
using System.Web;
using System.Web.Configuration;
using System.Web.Script.Serialization;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Windows.Controls.Primitives;


    public partial class Requisitions : System.Web.UI.Page
    {
        string form = "";
        string id = "";
        tool tools = new tool();
        Set_Cookies setCookies = new Set_Cookies();

        protected void Page_Load(object sender, EventArgs e)
        {
        if (Request["form"] != null)
        {
            form = tools.injection(Request["form"].ToString(), "", 0, "", 0, 1, 1);

        }
            if (Request["id"] != null)
            {
                id = tools.injection(Request["id"].ToString(), "", 0, "", 0, 1, 1);
            }

            if (!IsPostBack)
            {
                TableName.Text = form;
                Lit_Header.Text = LoadFieldsHeader(form, id);
                Lit_BodyTitle.Text = LoadFieldsBodyTitle(form);
                if (FieldsBodyCount(form) == "0")
                    cardBody.Visible = false;
                else
                    Lit_Body.Text = LoadFieldsBody(form, id);

                LoadSubjectFields(form, id);
                LoadMemo(form);
                //LoadFormula(form);
                FormId.Style.Add("display", "none");
                SubjectFields.Style.Add("display", "none");
                SubjectFields_old.Style.Add("display", "none");
                TableName.Style.Add("display", "none");
                IsSend.Style.Add("display", "none");
                IsDelete.Style.Add("display", "none");
                FileName.Style.Add("display", "none");
                LoginAccount.Style.Add("display", "none");
                LoginName.Style.Add("display", "none");
                LoginAccount.Text = setCookies.GetFromCookie("LoginUser", "Account");
                LoginName.Text = setCookies.GetFromCookie("LoginUser", "Name");
            }
        }


        /// <summary>
        /// 載入[表頭欄位]控制項
        /// </summary>
        /// <param name="form">單別</param>
        /// <param name="id">單號</param>
        public string LoadFieldsHeader(string form, string id)
        {
            try
            {
                string d1_sql = "";
                d1_sql = @"
                SELECT dk_TemplateFields.* FROM dk_TemplateFields
                LEFT JOIN dk_Forms ON dk_Forms.Forms_id = dk_TemplateFields.Form_Id
                WHERE 
                Forms_Table = @formtable
                AND Form_Type = 1
                AND TemplateFields_IsWork = 1
                ORDER BY TemplateFields_Ord";

                string formId = "";

                string d1_st = "";
                string JS_st = "";
                JS_st += @"<script>
                function checkRequired() {";

                DB_Action d1 = new DB_Action();
                d1.SQL_command = d1_sql;
                d1.Paramet_cm.Clear();
                d1.Paramet_cm.Add("@formtable", form);
                d1.DB_dr = d1.DataReaderDB_parameters(d1.SQL_command, d1.Paramet_cm);
                while (d1.DB_dr.Read())
                {
                    formId = d1.DB_dr["Form_Id"].ToString();
                    FormId.Text = formId;

                    string title = d1.DB_dr["TemplateFields_Title"].ToString();
                    string name = d1.DB_dr["TemplateFields_Name"].ToString();
                    int type = Convert.ToInt16(d1.DB_dr["TemplateFields_Type"]);
                    int dataType = Convert.ToInt16(d1.DB_dr["TemplateFields_DataType"]);
                    int max = Convert.ToInt16(d1.DB_dr["TemplateFields_Max"].ToString());
                    string item = d1.DB_dr["TemplateFields_Item"].ToString();
                    string defaultValue = d1.DB_dr["TemplateFields_Default"].ToString();
                    string required = d1.DB_dr["TemplateFields_Required"].ToString();
                    string memo = d1.DB_dr["TemplateFields_memo"].ToString();
                    int canEdit = Convert.ToInt16(d1.DB_dr["TemplateFields_CanEdit"]);

                    #region 判斷單據狀態(新增/修改)
                    string value = "";
                    string[] str = new string[0];
                    string isChecked = "";
                    int strCount = 0;
                    string disabled_st = "";

                    if (id != "")
                    {
                        //修改狀態帶入值
                        string d2_sql = "";
                        d2_sql = @"SELECT " + form + ".*,Forms_Name FROM " + form + @" 
                        LEFT JOIN dk_Forms ON dk_Forms.Forms_id = " + form + @".Form_Id
                        WHERE Form_No = @id";

                        DB_Action d2 = new DB_Action();
                        d2.SQL_command = d2_sql;
                        d2.Paramet_cm.Clear();
                        d2.Paramet_cm.Add("@id", id);
                        d2.DB_dr = d2.DataReaderDB_parameters(d2.SQL_command, d2.Paramet_cm);
                        while (d2.DB_dr.Read())
                        {
                            this.FormName.Text = d2.DB_dr["Forms_Name"].ToString();
                            this.TableName.Text = form;
                            this.FormNo.Text = d2.DB_dr["Form_No"].ToString();
                            this.Subject.Text = d2.DB_dr["Subject"].ToString();
                            this.Importance.Text = d2.DB_dr["Importance"].ToString();
                            this.IsSend.Text = d2.DB_dr["Form_IsSend"].ToString();
                            this.IsDelete.Text = d2.DB_dr["Form_IsDelete"].ToString();
                            this.FileName.Text = d2.DB_dr["File_Name"].ToString();

                            switch (d2.DB_dr["Form_State"].ToString())
                            {
                                case "1":
                                    this.FormState.Text = "暫存";
                                    break;

                                case "2":
                                    this.FormState.Text = "申請中";
                                    break;

                                case "3":
                                    this.FormState.Text = "簽核中";
                                    break;

                                case "4":
                                    this.FormState.Text = "退簽中";
                                    break;

                                case "5":
                                    this.FormState.Text = "退回申請人";
                                    break;

                                case "6":
                                    this.FormState.Text = "作廢";
                                    break;

                                case "7":
                                    this.FormState.Text = "結案";
                                    break;

                                default:
                                    break;
                            }

                            for (int i = 0; i < d2.DB_dr.FieldCount; i++)
                            {
                                string column = d2.DB_dr.GetName(i);

                                if (column == name)
                                {
                                    value = d2.DB_dr[column].ToString();
                                }
                            }
                        }
                    }
                    else
                    {
                        //新增狀態帶預設值
                        value = defaultValue;
                    }
                    #endregion


                    string cssRequired = "";

                    if (required == "1")
                    {
                        cssRequired = "requiredLine";


                        if (type == 1 || type == 4 || type == 5)
                        {
                            JS_st += @"
                            if ($('#" + name + @"').val() == '') {

                                alert('請填寫 " + title + @"');
                                return 'error';
                            }";
                        }
                        else if (type == 2 || type == 3)
                        {
                            JS_st += @"
                            if ($(`input[name='" + name + @"']:checked`).length == 0) {

                                alert('請填寫 " + title + @"');
                                return 'error';
                            }";

                        }
                    }

                    d1_st = d1_st + "<div class=\"mb-10 flex-body\">";

                    //required error
                    if (type == 1 || type == 4)
                    {
                        d1_st = d1_st + "<div style=\"display: none;\" id=\"" + name + "_error\">請填寫</div>";
                    }
                    else
                    {
                        d1_st = d1_st + "<div style=\"display: none;\" id=\"" + name + "_error\">請選取</div>";
                    }
                    char space = char.Parse("　");
                    d1_st = d1_st + "<label for=\"" + name + "\">" + title.PadRight(7, space) + "</label>";

                    if (memo != "")
                    {
                        d1_st = d1_st + "<i class=\"far fa-question-circle pe-2\" style=\"color:#D3D3D3\" title=\"" + memo + "\"></i>";
                    }

                    if (canEdit == 0)
                    {
                        disabled_st = " inputDisabled";
                    }
                    else
                    {
                        disabled_st = "";
                    }

                    switch (type)
                    {
                        case 1://TextBox
                            if (dataType == 1)//文字
                            {
                                if (max > 0 && max != 0)//有限制長度
                                {
                                    if (name == "Apply_Person")
                                    {   //申請人員清單
                                        d1_st = d1_st + "<input list=\"dataList\" name=\"" + name + "\" type=\"text\" id=\"" + name + "\" maxlength=\"" + max + "\" value=\"" + value + "\" class=\"form-control form-control-sm " + cssRequired + disabled_st + " tableHead\">";
                                    }
                                    else
                                    {
                                        d1_st = d1_st + "<input name=\"" + name + "\" type=\"text\" id=\"" + name + "\" maxlength=\"" + max + "\" value=\"" + value + "\" class=\"form-control form-control-sm " + cssRequired + disabled_st + " tableHead\">";
                                    }
                                }
                                else
                                {
                                    if (name == "Apply_Person")
                                    {   //申請人員清單
                                        d1_st = d1_st + "<input list=\"dataList\" name=\"" + name + "\" type=\"text\" id=\"" + name + "\" value=\"" + value + "\" class=\"form-control form-control-sm " + cssRequired + disabled_st + " tableHead\">";
                                    }
                                    else
                                    {
                                        d1_st = d1_st + "<input name=\"" + name + "\" type=\"text\" id=\"" + name + "\" value=\"" + value + "\" class=\"form-control form-control-sm " + cssRequired + disabled_st + " tableHead\">";
                                    }
                                }

                                if (name == "Apply_Person")//申請人員名稱
                                {
                                    d1_st = d1_st + "<datalist id=\"dataList\"></datalist>";
                                    d1_st = d1_st + "<label id=\"applyName\"></label>";
                                }
                            }
                            else if (dataType == 2) //數字
                            {
                                if (value == "")
                                    value = "0";
                                if (max > 0 && max != 0)//有限制長度
                                {
                                    d1_st = d1_st + "<input name=\"" + name + "\" type=\"number\" id=\"" + name + "\" maxlength=\"" + max + "\" value=\"" + value + "\" class=\"form-control form-control-sm " + cssRequired + disabled_st + " text-end tableHead\">";
                                }
                            }
                            else if (dataType == 3)//日期
                            {
                                if (value != "")
                                {
                                    DateTime dateValue = Convert.ToDateTime(value);
                                    value = dateValue.ToString("yyyy-MM-dd");
                                }

                                d1_st = d1_st + "<input name=\"" + name + "\" type=\"date\" id=\"" + name + "\" value=\"" + value + "\" class=\"form-control form-control-sm " + cssRequired + disabled_st + " tableHead\">";
                            }
                            else if (dataType == 4)//日期+時間
                            {
                                if (value != "")
                                {
                                    DateTime dateValue = Convert.ToDateTime(value);
                                    value = dateValue.ToString("yyyy-MM-dd HH:mm:ss");
                                }

                                d1_st = d1_st + "<input name=\"" + name + "\" type=\"datetime-local\" id=\"" + name + "\" value=\"" + value + "\" class=\"form-control form-control-sm " + cssRequired + disabled_st + " tableHead\">";
                            }
                            else if (dataType == 5)//時間
                            {
                                //if (value != "")
                                //{
                                //    DateTime dateValue = Convert.ToDateTime(value);
                                //    value = dateValue.ToString("yyyy-MM-dd HH:mm:ss");
                                //}

                                d1_st = d1_st + "<input name=\"" + name + "\" type=\"time\" id=\"" + name + "\" value=\"" + value + "\" class=\"form-control form-control-sm " + cssRequired + disabled_st + " tableHead\">";
                            }
                            break;
                        case 2://Radio
                            if (id != "")
                            {   //修改狀態
                                str = item.Split(',');
                            }
                            else
                            {
                                if (item.Length > 0)
                                {
                                    str = item.Split(',');
                                }
                            }

                            strCount = 0;
                            foreach (var s in str)
                            {
                                strCount++;
                                if (value == s)
                                {
                                    isChecked = "checked=\"true\"";
                                }
                                else
                                {
                                    isChecked = "";
                                }
                                d1_st = d1_st + "<input id=\"" + name + "_" + strCount + "\" type=\"radio\" name=\"" + name + "\" value=\"" + s + "\" " + isChecked + "class=\"" + cssRequired + disabled_st + " tableHead\">";
                                d1_st = d1_st + "<label for=\"" + name + "_" + strCount + "\">" + s + "</label>";
                            }

                            break;
                        case 3://Checkbox
                            if (id != "")
                            {   //修改狀態
                                string itemValue = value.Substring(0, value.Length - 1);

                                str = item.Split(',');
                                strCount = 0;
                                foreach (var s in str)
                                {
                                    strCount++;
                                    if (itemValue.Contains(s))
                                    {
                                        isChecked = "checked=\"true\"";
                                    }
                                    else
                                    {
                                        isChecked = "";
                                    }

                                    d1_st = d1_st + "<input id=\"" + name + "_" + strCount + "\" type=\"checkbox\" name=\"" + name + "\" value=\"" + s + "\" " + isChecked + " class=\"tableHead " + cssRequired + disabled_st + "\">";
                                    d1_st = d1_st + "<label for=\"" + name + "_" + strCount + "\">" + s + "</label>";

                                }

                            }
                            else
                            {
                                if (item.Length > 0)
                                {
                                    str = item.Split(',');
                                    strCount = 0;
                                    foreach (var s in str)
                                    {
                                        strCount++;
                                        if (defaultValue == s)
                                        {
                                            isChecked = "checked=\"true\"";
                                        }
                                        else
                                        {
                                            isChecked = "";
                                        }
                                        d1_st = d1_st + "<input id=\"" + name + "_" + strCount + "\" type=\"checkbox\" name=\"" + name + "\" value=\"" + s + "\" " + isChecked + " class=\"tableHead " + cssRequired + disabled_st + "\">";
                                        d1_st = d1_st + "<label for=\"" + name + "_" + strCount + "\">" + s + "</label>";
                                    }
                                }
                            }
                            break;
                        case 4://Textarea
                            if (max > 0 && max != 0)
                            {
                                d1_st = d1_st + "<textarea id=\"" + name + "\"rows=\"3\" cols=\"20\" maxlength=\"" + max + "\" name=\"" + name + "\" class=\"form-control d-inline-block custom-w align-middle " + cssRequired + disabled_st + " tableHead\">" + value + "</textarea>";
                            }
                            else
                            {
                                d1_st = d1_st + "<textarea id=\"" + name + "\"rows=\"3\" cols=\"20\" maxlength=\"" + 300 + "\" name=\"" + name + "\" class=\"form-control d-inline-block custom-w align-middle " + cssRequired + disabled_st + " tableHead\">" + value + "</textarea>";
                            }
                            break;
                        case 5://Select
                            if (id != "")
                            {   //修改狀態
                                str = item.Split(',');
                            }
                            else
                            {
                                if (item.Length > 0)
                                {
                                    str = item.Split(',');
                                }
                            }

                            d1_st = d1_st + "<select name = \"" + name + "\" id = \"" + name + "\" class=\"" + cssRequired + disabled_st + " tableHead\"> ";
                            d1_st = d1_st + "<option value = \"\">請選擇</option>";

                            string isSelected = "";
                            foreach (var s in str)
                            {
                                if (value == s)
                                {
                                    isSelected = "Selected";
                                }
                                else
                                {
                                    isSelected = "";
                                }
                                d1_st = d1_st + "<option value=\"" + s + "\" " + isSelected + ">" + s + "</option>";
                            }
                            d1_st = d1_st + "</select>";

                            break;
                        default:
                            break;
                    }
                    d1_st = d1_st + "</div>";

                }
                d1.DataReader_Dispose();

                JS_st += @"
                }
                </script>";

                Required_JS.Text = JS_st;

                LoadFileData(formId, id);

                return d1_st;

            }
            catch (Exception e)
            {
                return e.Message.ToString();
                throw;
            }
        }


        /// <summary>
        /// 檢查[表身]是否有建檔
        /// </summary>
        /// <param name="form">單別</param>
        public string FieldsBodyCount(string form)
        {
            try
            {
                string fieldsCount = "0";
                string d1_sql = "";
                d1_sql = @"
                SELECT COUNT(*)Count FROM dk_TemplateFields
                LEFT JOIN dk_Forms ON dk_Forms.Forms_id = dk_TemplateFields.Form_Id
                WHERE 
                Forms_Table = @formtable
                AND Form_Type = 2";

                DB_Action d1 = new DB_Action();
                d1.SQL_command = d1_sql;
                d1.Paramet_cm.Clear();
                d1.Paramet_cm.Add("@formtable", form);
                d1.DB_dr = d1.DataReaderDB_parameters(d1.SQL_command, d1.Paramet_cm);
                while (d1.DB_dr.Read())
                {
                    fieldsCount = d1.DB_dr["Count"].ToString();
                }

                return fieldsCount;
            }
            catch (Exception e)
            {
                return e.Message.ToString();
                throw;
            }
        }


        /// <summary>
        /// 載入[表身欄位]標題
        /// </summary>
        /// <param name="form">單別</param>
        public string LoadFieldsBodyTitle(string form)
        {
            try
            {
                string d1_sql = "";
                d1_sql = @"
                SELECT dk_TemplateFields.* FROM dk_TemplateFields
                LEFT JOIN dk_Forms ON dk_Forms.Forms_id = dk_TemplateFields.Form_Id
                WHERE 
                Forms_Table = @formtable
                AND Form_Type = 2
                AND TemplateFields_IsWork = 1
                ORDER BY TemplateFields_Ord";

                string d1_st = "";
                string JS_st = "";

                JS_st += @"<script>
                function checkRequiredDetail() {
                    let isError=''; ";

                DB_Action d1 = new DB_Action();
                d1.SQL_command = d1_sql;
                d1.Paramet_cm.Clear();
                d1.Paramet_cm.Add("@formtable", form);
                d1.DB_dr = d1.DataReaderDB_parameters(d1.SQL_command, d1.Paramet_cm);
                while (d1.DB_dr.Read())
                {
                    string title = d1.DB_dr["TemplateFields_Title"].ToString();
                    string name = d1.DB_dr["TemplateFields_Name"].ToString();
                    int type = Convert.ToInt16(d1.DB_dr["TemplateFields_Type"]);
                    int dataType = Convert.ToInt16(d1.DB_dr["TemplateFields_DataType"]);
                    int max = Convert.ToInt16(d1.DB_dr["TemplateFields_Max"].ToString());
                    string item = d1.DB_dr["TemplateFields_Item"].ToString();
                    string default_value = d1.DB_dr["TemplateFields_Default"].ToString();
                    string required = d1.DB_dr["TemplateFields_Required"].ToString();
                    string memo = d1.DB_dr["TemplateFields_Memo"].ToString();

                    if (required == "1")
                    {
                        if (type == 1)
                        {
                            JS_st += @"
                            if (isError==''){
                                $(`input[name='" + name + @"']`).each(function () {
                                    if ($(this).val().length == 0) {

                                        alert('請填寫 " + title + @"');
                                        isError = 'error';
                                    }
                                });
                            }";
                        }
                        else if (type == 5)
                        {
                            JS_st += @"
                            if (isError==''){
                                $(`select[name='" + name + @"']`).each(function () {
                                    if ($(this).val().length == 0) {

                                        alert('請填寫 " + title + @"');
                                        isError = 'error';
                                    }
                                });
                            }";
                        }
                    }
                    d1_st = d1_st + "<th scope = \"col\">" + title;

                    if (memo != "")
                    {
                        d1_st = d1_st + "<i class=\"far fa-question-circle ps-2\" style=\"color:#D3D3D3\" title=\"" + memo + "\"></i>";
                    }

                    d1_st = d1_st + "</th>";
                }
                d1.DataReader_Dispose();

                d1_st = d1_st + "<th scope = \"col\"></th>";//id
                d1_st = d1_st + "<th scope = \"col\"></th>";//button


                JS_st += @"
                    return isError;
                }
                </script>";

                Required_Detail_JS.Text = JS_st;
                return d1_st;
            }
            catch (Exception e)
            {
                return e.Message.ToString();
                throw;
            }
        }


        /// <summary>
        /// 載入[表身欄位]控制項
        /// </summary>
        /// <param name="form">單別</param>
        /// <param name="id">單號</param>
        public string LoadFieldsBody(string form, string id)
        {
            try
            {
                string d1_sql = "";
                d1_sql = @"SELECT * FROM " + form + @"_D WHERE Form_No=@id";
            //d1_sql = $@"SELECT * FROM {form}_D WHERE Form_No = @id";

            


                string d1_st = "";
                int rowNum = 0;
                string value = "";
                string[] str = new string[0];
                string disabled_st = "";

                DB_Action d1 = new DB_Action();
                d1.SQL_command = d1_sql;
                d1.Paramet_cm.Clear();
                d1.Paramet_cm.Add("@id", id);
                d1.DB_dr = d1.DataReaderDB_parameters(d1.SQL_command, d1.Paramet_cm);
                while (d1.DB_dr.Read())
                {
                    rowNum++;
                    d1_st = d1_st + "<tr>";
                    d1_st = d1_st + "<td class=\"num-1\">" + rowNum + "</td>";

                    string d2_sql = "";
                    d2_sql = @"
                    SELECT dk_TemplateFields.* FROM dk_TemplateFields
                    LEFT JOIN dk_Forms ON dk_Forms.Forms_id = dk_TemplateFields.Form_Id
                    WHERE 
                    Forms_Table = @formtable
                    AND Form_Type = 2
                    AND TemplateFields_IsWork = 1
                    ORDER BY TemplateFields_Ord";

                    DB_Action d2 = new DB_Action();
                    d2.SQL_command = d2_sql;
                    d2.Paramet_cm.Clear();
                    d2.Paramet_cm.Add("@formtable", form);
                    d2.DB_dr = d2.DataReaderDB_parameters(d2.SQL_command, d2.Paramet_cm);
                    while (d2.DB_dr.Read())
                    {
                        string title = d2.DB_dr["TemplateFields_Title"].ToString();
                        string name = d2.DB_dr["TemplateFields_Name"].ToString();
                        int type = Convert.ToInt16(d2.DB_dr["TemplateFields_Type"]);
                        int dataType = Convert.ToInt16(d2.DB_dr["TemplateFields_DataType"]);
                        int max = Convert.ToInt16(d2.DB_dr["TemplateFields_Max"].ToString());
                        string item = d2.DB_dr["TemplateFields_Item"].ToString();
                        string required = d2.DB_dr["TemplateFields_Required"].ToString();
                        int canEdit = Convert.ToInt16(d2.DB_dr["TemplateFields_CanEdit"]);


                        for (int i = 0; i < d1.DB_dr.FieldCount; i++)
                        {
                            string column = d1.DB_dr.GetName(i);

                            if (column == name)
                            {
                                value = d1.DB_dr[column].ToString();

                                string cssRequired = "";
                                if (required == "1")
                                {
                                    cssRequired = "requiredLine";
                                }

                                if (canEdit == 0)
                                {
                                    disabled_st = " inputDisabled";
                                }
                                else
                                {
                                    disabled_st = "";
                                }

                                switch (type)
                                {
                                    case 1://TextBox
                                        if (dataType == 1)//文字
                                        {
                                            if (max > 0 && max != 0)//有限制長度
                                            {
                                                d1_st = d1_st + "<td><input name=\"" + name + "\" type=\"text\" maxlength=\"" + max + "\" value=\"" + value + "\" class=\"form-control form-control-sm " + cssRequired + disabled_st + "\"> ";
                                            }
                                            else
                                            {
                                                d1_st = d1_st + "<td><input name=\"" + name + "\" type=\"text\" value=\"" + value + "\" class=\"form-control form-control-sm " + cssRequired + disabled_st + "\">";
                                            }
                                        }
                                    //else if (dataType == 2) //數字
                                    //{
                                    //    if (max > 0 && max != 0)//有限制長度
                                    //    {
                                    //        d1_st = d1_st + "<td><input name=\"" + name + "\" type=\"number\" maxlength=\"" + max + "\" value=\"" + value + "\" class=\"form-control form-control-sm " + cssRequired + disabled_st + " text-end\">";
                                    //    }
                                    //}

                                    else if (dataType == 2) // 數字
                                    {
                                        if (string.IsNullOrEmpty(value)) value = "0";

                                        d1_st += "<td><input name=\"" + name + "\" type=\"number\" " +
                                                 (max > 0 ? $"maxlength=\"{max}\" " : "") +
                                                 "value=\"" + value + "\" class=\"form-control form-control-sm " +
                                                 cssRequired + disabled_st + " text-end\"></td>";
                                    }

                                    //else if (dataType == 3)//日期
                                    //    {
                                    //        DateTime dateValue = Convert.ToDateTime(value);
                                    //        value = dateValue.ToString("yyyy-MM-dd");

                                    //        d1_st = d1_st + "<td><input name=\"" + name + "\" type=\"date\" value=\"" + value + "\" class=\"form-control form-control-sm " + cssRequired + disabled_st + "\">";
                                    //    }

                                    else if (dataType == 3) // 日期
                                    {
                                        if (DateTime.TryParse(value, out var dt))
                                            value = dt.ToString("yyyy-MM-dd");
                                        else
                                            value = "";
                                        d1_st += "<td><input name=\"" + name + "\" type=\"date\" value=\"" + value + "\" class=\"form-control form-control-sm " + cssRequired + disabled_st + "\"></td>";
                                    }

                                    else if (dataType == 4)//日期+時間
                                        {
                                            DateTime dateValue = Convert.ToDateTime(value);
                                            value = dateValue.ToString("yyyy-MM-dd HH:mm:ss");

                                            d1_st = d1_st + "<td><input name=\"" + name + "\" type=\"datetime-local\" value=\"" + value + "\" class=\"form-control form-control-sm " + cssRequired + disabled_st + "\">";
                                        }
                                        else if (dataType == 5)//時間
                                        {
                                            //DateTime dateValue = Convert.ToDateTime(value);
                                            //value = dateValue.ToString("yyyy-MM-dd HH:mm:ss");

                                            d1_st = d1_st + "<td><input name=\"" + name + "\" type=\"time\" value=\"" + value + "\" class=\"form-control form-control-sm " + cssRequired + disabled_st + "\">";
                                        }
                                        break;
                                    case 5://Select
                                        if (id != "")
                                        {   //修改狀態
                                            str = item.Split(',');
                                        }
                                        else
                                        {
                                            if (item.Length > 0)
                                            {
                                                str = item.Split(',');
                                            }
                                        }

                                        d1_st = d1_st + "<td><select name = \"" + name + "\" class=\"form-select form-select-sm " + cssRequired + disabled_st + "\">";
                                        d1_st = d1_st + "<option value = \"\">請選擇</option>";

                                        string isSelected = "";
                                        foreach (var s in str)
                                        {
                                            if (value == s)
                                            {
                                                isSelected = "Selected";
                                            }
                                            else
                                            {
                                                isSelected = "";
                                            }
                                            d1_st = d1_st + "<option value=\"" + s + "\" " + isSelected + ">" + s + "</option>";
                                        }
                                        d1_st = d1_st + "</select></td>";

                                        break;
                                    default:
                                        break;
                                }
                            }
                        }
                    }
                    d2.DataReader_Dispose();

                //string idValue = d1.DB_dr[form + "_D_id"].ToString();
                //d1_st = d1_st + "<td><input name=\"id\" class=\"form-control form-control-sm\" type=\"hidden\" value=\"" + idValue + "\"/></td>";

                // tìm cột id trong record chi tiết
                string idCol = null;
                for (int i = 0; i < d1.DB_dr.FieldCount; i++)
                {
                    var col = d1.DB_dr.GetName(i);
                    if (col.EndsWith("_D_id", StringComparison.OrdinalIgnoreCase))
                    {
                        idCol = col;
                        break;
                    }
                }

                string idValue = idCol != null ? d1.DB_dr[idCol].ToString() : "";
                d1_st += "<td><input name=\"id\" class=\"form-control form-control-sm\" type=\"hidden\" value=\"" + idValue + "\"/></td>";


                d1_st = d1_st + "<td><button type = \"button\" class=\"btn btn-sm btn-danger tableRow-remove\">";
                    d1_st = d1_st + "<i class=\"fas fa-minus\"></i>";
                    d1_st = d1_st + "</button></td>";
                    d1_st = d1_st + "</tr>";
                }
                d1.DataReader_Dispose();

            // Nếu không có dòng nào -> render 1 dòng trống theo template
            if (rowNum == 0)
            {
                d1_st += "<tr>";
                d1_st += "<td class=\"num-1\">1</td>";

                string tSql = @"
        SELECT TemplateFields_Title,TemplateFields_Name,TemplateFields_Type,
               TemplateFields_DataType,TemplateFields_Max,TemplateFields_Decimal,
               TemplateFields_Item,TemplateFields_Default,TemplateFields_Required,TemplateFields_CanEdit
        FROM dk_TemplateFields
        LEFT JOIN dk_Forms ON dk_Forms.Forms_id = dk_TemplateFields.Form_Id
        WHERE Forms_Table = @formtable AND Form_Type = 2 AND TemplateFields_IsWork = 1
        ORDER BY TemplateFields_Ord";

                DB_Action tf = new DB_Action();
                tf.SQL_command = tSql;
                tf.Paramet_cm.Clear();
                tf.Paramet_cm.Add("@formtable", form);
                tf.DB_dr = tf.DataReaderDB_parameters(tf.SQL_command, tf.Paramet_cm);

                while (tf.DB_dr.Read())
                {
                    var name = tf.DB_dr["TemplateFields_Name"].ToString();
                    var type = Convert.ToInt32(tf.DB_dr["TemplateFields_Type"]);
                    var dataType = Convert.ToInt32(tf.DB_dr["TemplateFields_DataType"]);
                    var max = Convert.ToInt32(tf.DB_dr["TemplateFields_Max"]);
                    var item = tf.DB_dr["TemplateFields_Item"].ToString();
                    var defVal = tf.DB_dr["TemplateFields_Default"].ToString();
                    var required = tf.DB_dr["TemplateFields_Required"].ToString() == "1";
                    var canEdit = Convert.ToInt32(tf.DB_dr["TemplateFields_CanEdit"]) == 1;

                    var cssRequired = required ? "requiredLine" : "";
                    var disabled_st2 = canEdit ? "" : " inputDisabled";

                    if (type == 1) // TextBox
                    {
                        if (dataType == 1) // text
                            d1_st += $"<td><input name=\"{name}\" type=\"text\" {(max > 0 ? $"maxlength=\"{max}\"" : "")} value=\"{defVal}\" class=\"form-control form-control-sm {cssRequired}{disabled_st2}\"></td>";
                        else if (dataType == 2) // number
                            d1_st += $"<td><input name=\"{name}\" type=\"number\" value=\"{(string.IsNullOrEmpty(defVal) ? "0" : defVal)}\" class=\"form-control form-control-sm {cssRequired}{disabled_st2} text-end\"></td>";
                        else if (dataType == 3) // date
                            d1_st += $"<td><input name=\"{name}\" type=\"date\" value=\"\" class=\"form-control form-control-sm {cssRequired}{disabled_st2}\"></td>";
                        else if (dataType == 4) // datetime
                            d1_st += $"<td><input name=\"{name}\" type=\"datetime-local\" value=\"\" class=\"form-control form-control-sm {cssRequired}{disabled_st2}\"></td>";
                        else if (dataType == 5) // time
                            d1_st += $"<td><input name=\"{name}\" type=\"time\" value=\"\" class=\"form-control form-control-sm {cssRequired}{disabled_st2}\"></td>";
                    }
                    else if (type == 5) // Select
                    {
                        d1_st += $"<td><select name=\"{name}\" class=\"{cssRequired}{disabled_st2}\"><option value=\"\">請選擇</option>";
                        foreach (var s in item.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries))
                        {
                            var sel = (defVal == s) ? " selected" : "";
                            d1_st += $"<option value=\"{s}\"{sel}>{s}</option>";
                        }
                        d1_st += "</select></td>";
                    }
                }

                tf.DataReader_Dispose();

                d1_st += "<td><input name=\"id\" type=\"hidden\" class=\"form-control form-control-sm\"/></td>";
                d1_st += "<td><button type=\"button\" class=\"btn btn-sm btn-danger tableRow-remove\"><i class=\"fas fa-minus\"></i></button></td>";
                d1_st += "</tr>";
            }

            return d1_st;
            }
            catch (Exception e)
            {
                return e.Message.ToString();
                throw;
            }

        }


        /// <summary>
        /// 載入[自訂主旨]欄位
        /// </summary>
        /// <param name="form">單別</param>
        /// <param name="id">單號</param>
        public void LoadSubjectFields(string form, string id)
        {
            try
            {
                string d1_sql = "";
                d1_sql = @"SELECT Forms_Name,Forms_Subject,Forms_NoSubject FROM dk_Forms WHERE Forms_Table = @form";

                DB_Action d1 = new DB_Action();
                d1.SQL_command = d1_sql;
                d1.Paramet_cm.Clear();
                d1.Paramet_cm.Add("@form", form);
                d1.DB_dr = d1.DataReaderDB_parameters(d1.SQL_command, d1.Paramet_cm);
                while (d1.DB_dr.Read())
                {
                    FormName.Text = d1.DB_dr["Forms_Name"].ToString();
                    if (id.Length == 0)
                    {
                        Subject.Text = d1.DB_dr["Forms_Subject"].ToString().Replace(",", "");
                    }
                    SubjectFields.Text = d1.DB_dr["Forms_Subject"].ToString();
                    SubjectFields_old.Text = d1.DB_dr["Forms_Subject"].ToString();
                    string noSubject = d1.DB_dr["Forms_NoSubject"].ToString();
                    Lit_HeaderName.Text = d1.DB_dr["Forms_Name"].ToString();
                    Lit_BodyName.Text = d1.DB_dr["Forms_Name"].ToString() + "明細";

                    if (noSubject == "1")//不使用自訂主旨
                    {
                        Subject.ReadOnly = false;
                    }
                    else
                    {
                        Subject.ReadOnly = true;
                    }
                }
                d1.DataReader_Dispose();
            }
            catch (Exception)
            {
                throw;
            }
        }


        /// <summary>
        /// 載入[備註]資訊
        /// </summary>
        /// <param name="form">單別</param>
        public void LoadMemo(string form)
        {
            try
            {
                string d1_sql = "";
                d1_sql = @"SELECT Forms_Memo FROM dk_Forms WHERE Forms_Table = @form";

                DB_Action d1 = new DB_Action();
                d1.SQL_command = d1_sql;
                d1.Paramet_cm.Clear();
                d1.Paramet_cm.Add("@form", form);
                d1.DB_dr = d1.DataReaderDB_parameters(d1.SQL_command, d1.Paramet_cm);
                while (d1.DB_dr.Read())
                {
                    Lit_HeaderMemo.Text = d1.DB_dr["Forms_Memo"].ToString();
                }
                d1.DataReader_Dispose();
            }
            catch (Exception)
            {
                throw;
            }
        }


        /// <summary>
        /// 載入[附件檔案]
        /// </summary>
        /// <param name="form">單別</param>
        /// <param name="id">單號</param>
        public void LoadFileData(string form, string id)
        {
            string d1_st = "";
            int d1_count = 0;

            Uri requestUrl = HttpContext.Current.Request.Url;

            string filePath = requestUrl.Scheme + "://" + requestUrl.Host + ":" + requestUrl.Port + "/FileData/";

            try
            {
                string d1_sql = "";
                d1_sql = @"SELECT Files_id,Files_Name,Files_NewName,Files_CreateDate FROM dk_Files
                WHERE Form_Id = @Form_Id AND Form_No = @Form_No";

                DB_Action d1 = new DB_Action();
                d1.SQL_command = d1_sql;
                d1.Paramet_cm.Clear();
                d1.Paramet_cm.Add("@Form_Id", form);
                d1.Paramet_cm.Add("@Form_No", id);
                d1.DB_dr = d1.DataReaderDB_parameters(d1.SQL_command, d1.Paramet_cm);
                while (d1.DB_dr.Read())
                {
                    d1_count++;

                    d1_st += "<tr>";
                    d1_st += "  <th scope=\"row\">" + d1_count + "</th>";
                    d1_st += "  <td><a href=\"" + filePath + d1.DB_dr["Files_NewName"].ToString() + "\" target=\"_blank\">" + d1.DB_dr["Files_Name"].ToString() + "</a></td>";
                    d1_st += "  <td>" + d1.DB_dr["Files_CreateDate"].ToString() + "</td>";
                    d1_st += "  <td><a href=\"javascript:void(0)\" class=\"removeFile d-none\" data-id=\"" + d1.DB_dr["Files_id"].ToString() + "\" >移除</a></td>";
                    d1_st += "</tr>";
                }
                d1.DataReader_Dispose();

                Lit_FileData.Text = d1_st;
            }
            catch (Exception)
            {
                throw;
            }
        }



        /// <summary>
        /// 載入[運算公式]
        /// </summary>
        /// <param name="form">單別</param>
        //public void LoadFormula(string form)
        //{
        //    string d1_sql = "";
        //    d1_sql = @"SELECT CommonFormula_Name,CommonFormula_Formula,CommonFormula_Type,TemplateFields_Decimal,TemplateFields_Type
        //    FROM CommonFormula
        //    INNER JOIN TemplateFields ON TemplateFields.TemplateFields_Name = CommonFormula.CommonFormula_Name
        //    WHERE Form_Table = @form";

        //    string JS_st = "";

        //    JS_st += @"<script>";

        //    DB_Action d1 = new DB_Action();
        //    d1.SQL_command = d1_sql;
        //    d1.Paramet_cm.Clear();
        //    d1.Paramet_cm.Add("@form", form);
        //    d1.DB_dr = d1.DataReaderDB_parameters(d1.SQL_command, d1.Paramet_cm);
        //    while (d1.DB_dr.Read())
        //    {
        //        string name = d1.DB_dr["CommonFormula_Name"].ToString();
        //        string formula = d1.DB_dr["CommonFormula_Formula"].ToString();
        //        string formType = d1.DB_dr["CommonFormula_Type"].ToString();
        //        string d = d1.DB_dr["TemplateFields_Decimal"].ToString();
        //        string type = d1.DB_dr["TemplateFields_Type"].ToString();

        //        switch (type)
        //        {
        //            case "1":
        //                type = "input";
        //                break;
        //            case "2":
        //                type = "";
        //                break;
        //            case "3":
        //                type = "";
        //                break;
        //            case "4":
        //                type = "textarea";
        //                break;
        //            case "5":
        //                type = "select";
        //                break;
        //            default:
        //                break;
        //        }

        //        if (type != "")
        //        {
        //            if (formType == "1" || formula.Contains("{A."))
        //            {
        //                //單頭公式
        //                JS_st += "$(document).on('change', '" + type + "', function () {";

        //                JS_st += "});";
        //            }
        //            else if (formType == "2" || formula.Contains("{B."))
        //            {
        //                //單身公式
        //                JS_st += "$(document).on('change', 'input', function () {";
        //                JS_st += "let row = $(this).closest('tr');";
        //                JS_st += "$('.table-req tbody').each(function () {";
        //                JS_st += "//" + formType + ":" + name + "=" + formula;//公式說明
        //                JS_st += "";

        //                JS_st += "});";
        //            }
        //        }



        //    }
        //    //Formula_JS.Text = JS_st;
        //}


        /// <summary>
        /// [單身]新增列
        /// </summary>
        [WebMethod]
        public static string AddRow(Dictionary<string, string> postData)
        {
            string formName = postData.Values.First().ToString();
            string rowNum = postData.Values.Last().ToString();
            string d1_sql = "";
            string disabled_st = "";
            d1_sql = @"
            SELECT dk_TemplateFields.* FROM dk_TemplateFields
            LEFT JOIN dk_Forms ON dk_Forms.Forms_id = dk_TemplateFields.Form_Id
            WHERE 
            Forms_Name = @formName
            AND Form_Type = 2
            AND TemplateFields_IsWork = 1
            ORDER BY TemplateFields_Ord";

            string d1_st = "";
            DB_Action d1 = new DB_Action();
            d1.SQL_command = d1_sql;
            d1.Paramet_cm.Clear();
            d1.Paramet_cm.Add("formName", formName);
            d1.DB_dr = d1.DataReaderDB_parameters(d1.SQL_command, d1.Paramet_cm);

            d1_st = d1_st + "<tr id=\"" + rowNum + "\">";
            d1_st = d1_st + "<td class=\"num\">" + rowNum + "</td>";

            while (d1.DB_dr.Read())
            {
                string title = d1.DB_dr["TemplateFields_Title"].ToString();
                string name = d1.DB_dr["TemplateFields_Name"].ToString();
                int type = Convert.ToInt16(d1.DB_dr["TemplateFields_Type"]);
                int dataType = Convert.ToInt16(d1.DB_dr["TemplateFields_DataType"]);
                int max = Convert.ToInt16(d1.DB_dr["TemplateFields_Max"].ToString());
                int decimalValue = Convert.ToInt16(d1.DB_dr["TemplateFields_Decimal"].ToString());
                string item = d1.DB_dr["TemplateFields_Item"].ToString();
                string defaultValue = d1.DB_dr["TemplateFields_Default"].ToString();
                string required = d1.DB_dr["TemplateFields_Required"].ToString();
                int canEdit = Convert.ToInt16(d1.DB_dr["TemplateFields_CanEdit"]);

                string cssRequired = "";

                if (required == "1")
                {
                    cssRequired = "requiredLine";
                }

                if (canEdit == 0)
                {
                    disabled_st = "disabled";
                }
                else
                {
                    disabled_st = "";
                }

                switch (type)
                {
                    case 1://TextBox
                        if (dataType == 1)//文字
                        {
                            if (max > 0 && max != 0)//有限制長度
                            {
                                d1_st = d1_st + "<td><input name=\"" + name + "\" type=\"text\" maxlength=\"" + max + "\" value=\"" + defaultValue + "\" class=\"form-control form-control-sm " + cssRequired + "\" " + disabled_st + "></td>";
                            }
                            else
                            {
                                d1_st = d1_st + "<td><input name=\"" + name + "\" type=\"text\" maxlength=\"" + 200 + "\" value=\"" + defaultValue + "\" class=\"form-control form-control-sm " + cssRequired + "\" " + disabled_st + "></td>";
                            }
                        }
                        else if (dataType == 2) //數字
                        {
                            if (defaultValue == "")
                                defaultValue = "0";
                            if (max > 0 && max != 0)//有限制長度
                            {
                                d1_st = d1_st + "<td><input name=\"" + name + "\" type=\"number\" value=\"" + defaultValue + "\" class=\"form-control form-control-sm " + cssRequired + " text-end\"  " + disabled_st + "></td>";
                                //d1_st = d1_st + "<td><input name=\"" + name + "\" type=\"text\" value=\"" + defaultValue + "\" class=\"form-control form-control-sm " + cssRequired + " text-end\"  " + disabled_st + " oninput=\"validateNumeric(this," + max + "," + decimalValue + ")\"></td>";
                                //d1_st = d1_st + "<td><input name=\"" + name + "\" type=\"number\" value=\"" + defaultValue + "\" class=\"form-control form-control-sm " + cssRequired + " text-end\"  " + disabled_st + " onFocus=\"this.type='number'; this.value=this.lastValue;\" onBlur=\"this.type='text'; this.lastValue=this.value; formatNumberInput(this, " + max + ", " + decimalValue + ")\"></td>";
                            }
                        }
                        else if (dataType == 3)//日期
                        {
                            d1_st = d1_st + "<td><input name=\"" + name + "\" type=\"date\" class=\"form-control form-control-sm " + cssRequired + "\" " + disabled_st + "></td>";
                        }
                        else if (dataType == 4)//日期+時間
                        {
                            d1_st = d1_st + "<td><input name=\"" + name + "\" type=\"datetime-local\" class=\"form-control form-control-sm " + cssRequired + "\" " + disabled_st + "></td>";
                        }
                        else if (dataType == 5)//時間
                        {
                            d1_st = d1_st + "<td><input name=\"" + name + "\" type=\"time\" class=\"form-control form-control-sm " + cssRequired + "\" " + disabled_st + "></td>";
                        }
                        break;
                    case 5://Select
                        if (item.Length > 0)
                        {
                            d1_st = d1_st + "<td><select name = \"" + name + "\" class=\"" + cssRequired + "\" " + disabled_st + ">";
                            d1_st = d1_st + "<option value = \"\">請選擇</option>";
                            string[] str = item.Split(',');
                            int i = 0;
                            string isSelected = "";
                            foreach (var s in str)
                            {
                                i++;
                                if (defaultValue == s)
                                {
                                    isSelected = "Selected";
                                }
                                else
                                {
                                    isSelected = "";
                                }
                                d1_st = d1_st + "<option value=\"" + s + "\" " + isSelected + ">" + s + "</option>";
                            }
                            d1_st = d1_st + "</select></td>";
                        }
                        break;
                    default:
                        break;
                }
            }
            d1.DataReader_Dispose();

            d1_st = d1_st + "<td><input name=\"id\" class=\"form-control form-control-sm\" type=\"hidden\"/></td>";//id
            d1_st = d1_st + "<td><button type = \"button\" class=\"btn btn-sm btn-danger tableRow-remove\">";
            d1_st = d1_st + "<i class=\"fas fa-minus\"></i>";
            d1_st = d1_st + "</button></td>";
            d1_st = d1_st + "</tr>";

            return d1_st;
        }


        /// <summary>
        /// [表單]存檔(新增)
        /// </summary>
        [WebMethod]
        public static string Save(Dictionary<string, object> postData)
        {
            Now_date time_st = new Now_date(); //系統時間
            Set_Cookies setCookies = new Set_Cookies();
            string str = "";
            string purchase_cat = ""; //採購類別
            string total = "0"; //總金額

            ResponseData responseData = new ResponseData(); //回傳結果

            SqlTransaction tn = null;
            using (SqlConnection cn = new SqlConnection(WebConfigurationManager.ConnectionStrings["DBConnectionString"].ConnectionString))
            using (SqlCommand cmd = cn.CreateCommand())
            {
                try
                {
                    cn.Open();
                    tn = cn.BeginTransaction();
                    cmd.Transaction = tn;

                    //單頭
                    string tableName = postData.Values.First().ToString();
                    string formId = postData.ElementAt(1).Value.ToString();
                    string formNo = postData.ElementAt(2).Value.ToString();
                    string subject = postData.ElementAt(3).Value.ToString();
                    string importance = postData.ElementAt(4).Value.ToString();

                    object[] fileNameArray = postData.ElementAt(5).Value as object[];
                    object[] fileNewNameArray = postData.ElementAt(6).Value as object[];
                    List<string> fileNameList = fileNameArray.Cast<string>().ToList();
                    List<string> fileNewNameList = fileNewNameArray.Cast<string>().ToList();

                    string isSend = postData.ElementAt(7).Value.ToString();
                    string formState = postData.ElementAt(8).Value.ToString();

                    //新增流程紀錄
                    for (int i = 9; i < postData.Count - 1; i++)
                    {
                        string parameterValue = postData.ElementAt(i).Value.ToString();//欄位值
                        string parameterName = postData.ElementAt(i).Key.ToString();//欄位名稱

                        if (parameterName == "Purchase_Type")
                        {
                            purchase_cat = parameterValue;
                        }

                        if (parameterName == "Purchase_Total")
                        {
                            total = parameterValue;
                        }
                    }
                    string processCat = GetProcessCat(formId, purchase_cat, Convert.ToDecimal(total));

                    if (processCat == "")
                    {
                        responseData.State = "Error";
                        responseData.Msg = "請建立流程類別";

                        str = new JavaScriptSerializer().Serialize(responseData);
                        return str;
                    }
                    else
                    {
                        string processCount = GetProcess(processCat);

                        if (processCount == "0")
                        {
                            responseData.State = "Error";
                            responseData.Msg = "請建立流程設定";

                            str = new JavaScriptSerializer().Serialize(responseData);
                            return str;
                        }
                        else
                        {
                            formNo = InsertFormNumber(cmd, formId);//新增[單據單號]

                            string str_Record = InsertReocrd(cmd, processCat, formId, formNo, isSend);//新增[簽核紀錄]

                            if (str_Record == "請設定直屬主管")
                            {
                                tn.Rollback();

                                responseData.State = "Error";
                                responseData.Msg = "請設定直屬主管";

                                str = new JavaScriptSerializer().Serialize(responseData);
                                return str;
                            }

                            string insert_str = "";
                            insert_str = "INSERT INTO " + tableName + "(";
                            insert_str += "Form_Id,";
                            insert_str += "Form_No,";
                            insert_str += "Subject,";
                            insert_str += "Importance,";
                            //insert_str += "File_Name,";
                            insert_str += "Form_State,";
                            insert_str += "Form_IsSend,";
                            insert_str += "Form_IsDelete,";
                            insert_str += "Form_CreateDate,";
                            insert_str += "Form_Update_User,";
                            insert_str += "Form_UpdateDate,";

                            DB_Action insert = new DB_Action();
                            insert.Paramet_cm.Clear();
                            insert.Paramet_cm.Add("@Form_Id", formId);
                            insert.Paramet_cm.Add("@Form_No", formNo);
                            insert.Paramet_cm.Add("@Subject", subject);
                            insert.Paramet_cm.Add("@Importance", importance);
                            //insert.Paramet_cm.Add("@File_Name", fileName);
                            if (isSend == "0")
                            {
                                insert.Paramet_cm.Add("@Form_State", "1");
                            }
                            else if (isSend == "1")
                            {
                                insert.Paramet_cm.Add("@Form_State", "2");
                            }
                            insert.Paramet_cm.Add("@Form_IsSend", isSend);
                            insert.Paramet_cm.Add("@Form_IsDelete", "0");
                            insert.Paramet_cm.Add("@Form_CreateDate", time_st.Now_st());
                            insert.Paramet_cm.Add("@Form_Update_User", setCookies.GetFromCookie("LoginUser", "Account"));
                            insert.Paramet_cm.Add("@Form_UpdateDate", time_st.Now_st());

                            for (int i = 9; i < postData.Count - 1; i++)
                            {
                                string parameterValue = postData.ElementAt(i).Value.ToString();//欄位值
                                string parameterName = postData.ElementAt(i).Key.ToString();//欄位名稱

                                insert_str += parameterName + ",";
                                insert.Paramet_cm.Add("@" + parameterName, parameterValue);
                            }

                            insert_str = insert_str.Substring(0, insert_str.Length - 1);
                            insert_str += ")";
                            insert_str += "VALUES (";
                            insert_str += "@Form_Id,";
                            insert_str += "@Form_No,";
                            insert_str += "@Subject,";
                            insert_str += "@Importance,";
                            //insert_str += "@File_Name,";
                            insert_str += "@Form_State,";
                            insert_str += "@Form_IsSend,";
                            insert_str += "@Form_IsDelete,";
                            insert_str += "@Form_CreateDate,";
                            insert_str += "@Form_Update_User,";
                            insert_str += "@Form_UpdateDate,";

                            for (int i = 9; i < postData.Count - 1; i++)
                            {
                                string parameterName = postData.ElementAt(i).Key.ToString();//欄位名稱
                                insert_str += "@" + parameterName + ",";
                            }

                            insert_str = insert_str.Substring(0, insert_str.Length - 1);
                            insert_str += ")";

                            //insert.SQL_command = insert_str;
                            //insert.DB_dr = insert.DataReaderDB_parameters(insert.SQL_command, insert.Paramet_cm);

                            cmd.Parameters.Clear();
                            cmd.CommandText = insert_str;
                            insert.SqlUpdateAction_Parameter(cmd, insert_str, insert.Paramet_cm, 2);


                            //單身
                            var jsonData = new JavaScriptSerializer().Serialize(postData.Values.Last());
                            //將JSON轉為JArray
                            JArray arrayData = JArray.Parse(jsonData);

                            for (int i = 0; i < arrayData.Count; i++)
                            {
                                string insert_str_D = "";
                                insert_str_D = "INSERT INTO " + tableName + "_D (";
                                insert_str_D += "Form_Id,";
                                insert_str_D += "Form_No,";
                                insert_str_D += "Is_Edit,";

                                DB_Action insert_D = new DB_Action();
                                insert_D.Paramet_cm.Clear();
                                insert_D.Paramet_cm.Add("@Form_Id", formId);
                                insert_D.Paramet_cm.Add("@Form_No", formNo);
                                insert_D.Paramet_cm.Add("@Is_Edit", "0");

                                var columns = arrayData.Children<JObject>().ElementAt(i);

                                foreach (var item in columns.Properties())
                                {
                                    string parameterValue = item.Value.ToString();//欄位值
                                    string parameterName = item.Name.ToString();//欄位名稱

                                    if (parameterName == "id" || parameterName == "Is_Edit" || parameterName == "Is_Send") continue;

                                    insert_str_D += parameterName + ",";
                                    insert_D.Paramet_cm.Add("@" + parameterName, parameterValue);
                                }

                                insert_str_D = insert_str_D.Substring(0, insert_str_D.Length - 1);
                                insert_str_D += ") VALUES (";
                                insert_str_D += "@Form_Id,";
                                insert_str_D += "@Form_No,";
                                insert_str_D += "@Is_Edit,";

                                foreach (var item in columns.Properties())
                                {
                                    string parameterName = item.Name;//欄位名稱

                                    if (parameterName == "id" || parameterName == "Is_Edit" || parameterName == "Is_Send") continue;

                                    insert_str_D += "@" + parameterName + ",";
                                }

                                insert_str_D = insert_str_D.Substring(0, insert_str_D.Length - 1);
                                insert_str_D += ")";

                                //insert_D.SQL_command = insert_str_D;
                                //insert_D.DB_dr = insert_D.DataReaderDB_parameters(insert_D.SQL_command, insert_D.Paramet_cm);

                                cmd.Parameters.Clear();
                                cmd.CommandText = insert_str_D;
                                insert_D.SqlUpdateAction_Parameter(cmd, insert_str_D, insert_D.Paramet_cm, 2);
                            }

                            //附件檔案
                            if (InsertFileData(cmd, formId, formNo, fileNameList, fileNewNameList) == "success")
                            {
                                string addSign = GetAddSign(processCat);

                                responseData.State = "Success";
                                responseData.FormNo = formNo;
                                responseData.AddSign = addSign;

                                str = new JavaScriptSerializer().Serialize(responseData);

                                tn.Commit();
                            }
                        }
                    }
                }
                catch (Exception e)
                {
                    tn.Rollback();

                    responseData.State = "Error";
                    responseData.Msg = e.Message.ToString();

                    str = new JavaScriptSerializer().Serialize(responseData);
                    throw;
                }
            }
            return str;
        }


        /// <summary>
        /// 回傳結果
        /// </summary>
        public class ResponseData
        {
            public string State { get; set; }
            public string Msg { get; set; }
            public string FormNo { get; set; }
            public string AddSign { get; set; }
        }

        /// <summary>
        /// 更新[表單]修改狀態
        /// </summary>
        [WebMethod]
        public static string IsEdit(Dictionary<string, string> postData)
        {
            string tableName = postData.ElementAt(0).Value.ToString();
            string formNo = postData.ElementAt(1).Value.ToString();
            string isEdit = postData.ElementAt(2).Value.ToString();

            string str = "";
            try
            {
                string d1_sql = "";
                d1_sql = @"UPDATE " + tableName + @"_D SET Is_Edit=@isEdit
                WHERE Form_No=@formNo";

                DB_Action d1 = new DB_Action();
                d1.SQL_command = d1_sql;
                d1.Paramet_cm.Clear();
                d1.Paramet_cm.Add("formNo", formNo);
                d1.Paramet_cm.Add("isEdit", isEdit);
                d1.DB_dr = d1.DataReaderDB_parameters(d1.SQL_command, d1.Paramet_cm);
                d1.DataReader_Dispose();
                str = "success";
            }
            catch (Exception e)
            {
                str = e.Message.ToString();
                throw;
            }
            return str;
        }


    /// <summary>
    /// [表單]存檔(修改)
    /// </summary>
    [WebMethod]
    public static string Update(Dictionary<string, object> postData)
    {
        Now_date time_st = new Now_date();
        Set_Cookies setCookies = new Set_Cookies();
        ResponseData responseData = new ResponseData();

        SqlTransaction tn = null;
        using (SqlConnection cn = new SqlConnection(WebConfigurationManager.ConnectionStrings["DBConnectionString"].ConnectionString))
        using (SqlCommand cmd = cn.CreateCommand())
        {
            try
            {
                cn.Open();
                tn = cn.BeginTransaction();
                cmd.Transaction = tn;

                // Đọc dữ liệu từ postData
                string tableName = postData["TableName"].ToString();
                string formId = postData["FormId"].ToString();
                string formNo = postData["FormNo"].ToString();
                string subject = postData["Subject"].ToString();
                string importance = postData["Importance"].ToString();
                string isSend = postData["Form_IsSend"].ToString();

                // Xử lý quy trình
                string purchase_cat = postData.ContainsKey("Purchase_Type") ? postData["Purchase_Type"].ToString() : "";
                string total = postData.ContainsKey("Purchase_Total") ? postData["Purchase_Total"].ToString() : "0";
                string processCat = GetProcessCat(formId, purchase_cat, Convert.ToDecimal(total));

                if (string.IsNullOrEmpty(processCat))
                {
                    tn.Rollback();
                    responseData.State = "Error";
                    responseData.Msg = "請建立流程類別";
                    return new JavaScriptSerializer().Serialize(responseData);
                }

                // Xóa và tạo lại bản ghi quy trình
                if (DeleteRecord(cmd, formId, formNo) == "success")
                {
                    string str_Record = InsertReocrd(cmd, processCat, formId, formNo, isSend);
                    if (str_Record == "請設定直屬主管")
                    {
                        tn.Rollback();
                        responseData.State = "Error";
                        responseData.Msg = "請設定直屬主管";
                        return new JavaScriptSerializer().Serialize(responseData);
                    }
                }

                // 1. CẬP NHẬT BẢNG CHÍNH (HEADER)
                string update_fields = "Subject=@Subject, Importance=@Importance, Form_State=@Form_State, Form_IsSend=@Form_IsSend, Form_Update_User=@Form_Update_User, Form_UpdateDate=@Form_UpdateDate";
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@Subject", subject);
                cmd.Parameters.AddWithValue("@Importance", importance);
                cmd.Parameters.AddWithValue("@Form_State", (isSend == "0" ? "1" : "2"));
                cmd.Parameters.AddWithValue("@Form_IsSend", isSend);
                cmd.Parameters.AddWithValue("@Form_Update_User", setCookies.GetFromCookie("LoginUser", "Account"));
                cmd.Parameters.AddWithValue("@Form_UpdateDate", time_st.Now_st());
                cmd.Parameters.AddWithValue("@Form_No", formNo);
                cmd.Parameters.AddWithValue("@Form_Id", formId);

                foreach (var item in postData)
                {
                    // Chỉ thêm các trường dữ liệu thực tế, bỏ qua các trường hệ thống
                    if (new[] { "TableName", "FormId", "FormNo", "Subject", "Importance", "FileName", "FileNewName", "Form_IsSend", "Form_State", "dataRow" }.Contains(item.Key)) continue;
                    update_fields += $", {item.Key}=@{item.Key}";
                    cmd.Parameters.AddWithValue($"@{item.Key}", item.Value);
                }
                cmd.CommandText = $"UPDATE {tableName} SET {update_fields} WHERE Form_No=@Form_No AND Form_Id=@Form_Id";
                cmd.ExecuteNonQuery();


                // 2. CẬP NHẬT BẢNG CHI TIẾT (DETAILS)
                var jsonData = new JavaScriptSerializer().Serialize(postData["dataRow"]);
                JArray arrayData = JArray.Parse(jsonData);

                foreach (JObject row in arrayData)
                {
                    string id = row.ContainsKey("id") ? row["id"].ToString() : "";

                    if (!string.IsNullOrEmpty(id))
                    {
                        // UPDATE dòng đã có
                        string update_detail_fields = "Is_Edit = 0";
                        cmd.Parameters.Clear();
                        cmd.Parameters.AddWithValue("@id", id);
                        foreach (var prop in row.Properties())
                        {
                            if (new[] { "id", "Is_Edit", "Is_Send" }.Contains(prop.Name)) continue;
                            update_detail_fields += $", {prop.Name}=@{prop.Name}";
                            cmd.Parameters.AddWithValue($"@{prop.Name}", prop.Value.ToString());
                        }

                        // Tự động loại bỏ "dk_" khỏi tableName khi xây dựng tên cột ID
                        string idColumnName = (tableName.StartsWith("dk_") ? tableName.Substring(3) : tableName) + "_D_id";
                        cmd.CommandText = $"UPDATE {tableName}_D SET {update_detail_fields} WHERE {idColumnName}=@id";
                        cmd.ExecuteNonQuery();
                    }
                    else
                    {
                        // INSERT dòng mới
                        string insert_cols = "Form_Id, Form_No, Is_Edit";
                        string insert_vals = "@Form_Id, @Form_No, @Is_Edit";
                        cmd.Parameters.Clear();
                        cmd.Parameters.AddWithValue("@Form_Id", formId);
                        cmd.Parameters.AddWithValue("@Form_No", formNo);
                        cmd.Parameters.AddWithValue("@Is_Edit", "0");
                        foreach (var prop in row.Properties())
                        {
                            if (new[] { "id", "Is_Edit", "Is_Send" }.Contains(prop.Name)) continue;
                            insert_cols += $", {prop.Name}";
                            insert_vals += $", @{prop.Name}";
                            cmd.Parameters.AddWithValue($"@{prop.Name}", prop.Value.ToString());
                        }
                        cmd.CommandText = $"INSERT INTO {tableName}_D ({insert_cols}) VALUES ({insert_vals})";
                        cmd.ExecuteNonQuery();
                    }
                }

                // 3. Xử lý file và xóa các dòng đánh dấu
                object[] fileNameArray = postData["FileName"] as object[];
                object[] fileNewNameArray = postData["FileNewName"] as object[];
                if (fileNameArray != null && fileNewNameArray != null)
                {
                    InsertFileData(cmd, formId, formNo, fileNameArray.Cast<string>().ToList(), fileNewNameArray.Cast<string>().ToList());
                }

                DeleteIsEdit(cmd, tableName, formNo);

                responseData.State = "Success";
                responseData.FormNo = formNo;
                responseData.AddSign = GetAddSign(processCat);

                tn.Commit();
                return new JavaScriptSerializer().Serialize(responseData);
            }
            catch (Exception e)
            {
                if (tn != null) tn.Rollback();
                responseData.State = "Error";
                responseData.Msg = "Lỗi Server: " + e.Message;
                return new JavaScriptSerializer().Serialize(responseData);
            }
        }
    }


    /// <summary>
    /// [表單]作廢
    /// </summary>
    [WebMethod]
        public static string Delete(Dictionary<string, object> postData)
        {
            string str = "";
            Now_date time_st = new Now_date(); //系統時間
            Set_Cookies setCookies = new Set_Cookies();

            SqlTransaction tn = null;
            using (SqlConnection cn = new SqlConnection(WebConfigurationManager.ConnectionStrings["DBConnectionString"].ConnectionString))
            using (SqlCommand cmd = cn.CreateCommand())
            {
                try
                {
                    cn.Open();
                    tn = cn.BeginTransaction();
                    cmd.Transaction = tn;

                    string tableName = postData.ElementAt(0).Value.ToString();
                    string formNo = postData.ElementAt(1).Value.ToString();
                    string formId = postData.ElementAt(2).Value.ToString();
                    string recordId = postData.ElementAt(3).Value.ToString();
                    string memo = postData.ElementAt(4).Value.ToString();

                    //取得目前關卡
                    string levelCurrent = "";
                    string numCurrent = "";
                    string selectCurrent_sql = "";
                    selectCurrent_sql = @"SELECT Record_Level,Record_Num FROM dk_Record WHERE Record_id = @recordId";

                    DB_Action selectCurrent = new DB_Action();
                    selectCurrent.SQL_command = selectCurrent_sql;
                    selectCurrent.Paramet_cm.Clear();
                    selectCurrent.Paramet_cm.Add("@recordId", recordId);
                    selectCurrent.DB_dr = selectCurrent.DataReaderDB_parameters(selectCurrent.SQL_command, selectCurrent.Paramet_cm);
                    while (selectCurrent.DB_dr.Read())
                    {
                        levelCurrent = selectCurrent.DB_dr["Record_Level"].ToString();
                        numCurrent = selectCurrent.DB_dr["Record_Num"].ToString();
                    }
                    selectCurrent.DataReader_Dispose();

                    //更新單據狀態
                    string delete_str = "";
                    delete_str = "UPDATE " + tableName + @" SET Form_State = 6 WHERE Form_No=@Form_No";

                    DB_Action delete = new DB_Action();
                    delete.Paramet_cm.Clear();
                    delete.Paramet_cm.Add("@Form_No", formNo);
                    delete.SQL_command = delete_str;
                    delete.DB_dr = delete.DataReaderDB_parameters(delete.SQL_command, delete.Paramet_cm);

                    //更新流程結果
                    string updateResult_str = "";
                    updateResult_str = @"UPDATE dk_Record SET
                    Record_Result = 3,
                    Record_Memo = @Record_Memo,
                    Record_BackLevel = @Record_BackLevel,
                    Record_Update_User = @Record_Update_User,
                    Record_UpdateDate = @Record_UpdateDate
                    WHERE Record_id = @Record_id";

                    DB_Action updateResult = new DB_Action();
                    updateResult.Paramet_cm.Clear();
                    updateResult.Paramet_cm.Add("@Record_id", recordId);
                    updateResult.Paramet_cm.Add("@Record_Memo", memo);
                    updateResult.Paramet_cm.Add("@Record_BackLevel", levelCurrent);
                    updateResult.Paramet_cm.Add("@Record_Update_User", setCookies.GetFromCookie("LoginUser", "Account"));
                    updateResult.Paramet_cm.Add("@Record_UpdateDate", time_st.Now_st());
                    updateResult.SQL_command = updateResult_str;
                    updateResult.DB_dr = updateResult.DataReaderDB_parameters(updateResult.SQL_command, updateResult.Paramet_cm);

                    //更新後面流程狀態
                    string updateAll_str = "";
                    updateAll_str = @"UPDATE dk_Record SET
                    Record_Result = 3,
                    Record_Update_User = @Record_Update_User,
                    Record_UpdateDate = @Record_UpdateDate
                    WHERE Form_No = @Form_No
                    AND   Form_Id = @Form_Id
                    AND Record_id > @Record_id";

                    DB_Action updateAll = new DB_Action();
                    updateAll.Paramet_cm.Clear();
                    updateAll.Paramet_cm.Add("@Form_No", formNo);
                    updateAll.Paramet_cm.Add("@Form_Id", formId);
                    updateAll.Paramet_cm.Add("@Record_id", recordId);
                    updateAll.Paramet_cm.Add("@Record_Update_User", setCookies.GetFromCookie("LoginUser", "Account"));
                    updateAll.Paramet_cm.Add("@Record_UpdateDate", time_st.Now_st());
                    updateAll.SQL_command = updateAll_str;
                    updateAll.DB_dr = updateAll.DataReaderDB_parameters(updateAll.SQL_command, updateAll.Paramet_cm);

                    InsertReocrdLog(cmd, formId, formNo, levelCurrent, numCurrent);

                    tn.Commit();
                    str = "success";
                }
                catch (Exception e)
                {
                    tn.Rollback();

                    str = e.Message.ToString();
                    throw;
                }
            }
            return str;
        }


        /// <summary>
        /// 刪除[單據明細]
        /// </summary>
        /// <param name="tableName">資料表名稱</param>
        /// <param name="formNo">單號</param>
        public static string DeleteIsEdit(SqlCommand cmd, string tableName, string formNo)
        {
            string str = "";
            try
            {
                string d1_sql = "";
                d1_sql = "DELETE " + tableName + "_D WHERE Is_Edit=1 AND Form_No=@Form_No";

                DB_Action d1 = new DB_Action();
                d1.Paramet_cm.Clear();
                d1.Paramet_cm.Add("@Form_No", formNo);
                d1.SQL_command = d1_sql;
                //d1.DataReaderDB_parameters(d1.SQL_command, d1.Paramet_cm);
                //d1.DataReader_Dispose();

                cmd.Parameters.Clear();
                cmd.CommandText = d1_sql;
                d1.SqlUpdateAction_Parameter(cmd, d1_sql, d1.Paramet_cm, 4);
                str = "success";
            }
            catch (Exception e)
            {
                str = e.Message.ToString();
                throw;
            }
            return str;
        }


        /// <summary>
        /// 刪除[簽核流程]
        /// </summary>
        /// <param name="formId">單別</param>
        /// <param name="formNo">單號</param>
        public static string DeleteRecord(SqlCommand cmd, string formId, string formNo)
        {
            string str = "";
            try
            {
                string d1_sql = "";
                d1_sql = "DELETE dk_Record WHERE Form_Id=@Form_Id AND Form_No=@Form_No";

                DB_Action d1 = new DB_Action();
                d1.Paramet_cm.Clear();
                d1.Paramet_cm.Add("@Form_Id", formId);
                d1.Paramet_cm.Add("@Form_No", formNo);
                d1.SQL_command = d1_sql;
                //d1.DataReaderDB_parameters(d1.SQL_command, d1.Paramet_cm);
                //d1.DataReader_Dispose();

                cmd.Parameters.Clear();
                cmd.CommandText = d1_sql;
                d1.SqlUpdateAction_Parameter(cmd, d1_sql, d1.Paramet_cm, 4);
                str = "success";
            }
            catch (Exception e)
            {
                str = e.Message.ToString();
                throw;
            }
            return str;
        }


        /// <summary>
        /// 新增[單據單號]
        /// </summary>
        /// <param name="formId">單別</param>
        public static string InsertFormNumber(SqlCommand cmd, string formId)
        {
            Now_date time_st = new Now_date(); //系統時間
            string formNo = "";
            string newFormNo = "";
            int no = 0;
            string str = "";
            try
            {
                formNo = GetLastFormNumber(formId);// 取得[最後一筆單號]

                if (formNo != "")
                {
                    no = Convert.ToInt16(formNo.Substring(8, 4));
                    if (no > 0 && no < 9999)
                    {
                        no++;
                        newFormNo = formNo.Substring(0, 8) + no.ToString().PadLeft(4, '0');
                    }
                }
                else
                {
                    no++;
                    newFormNo = time_st.NowDate_st().ToString().Replace("/", "") + no.ToString().PadLeft(4, '0');
                }

                string d1_sql = "";
                d1_sql = @"
                INSERT INTO dk_FormNumber
                    (FormNumber_id,
                    Form_Id,
                    FormNumber_CreateDate)
                VALUES
                    (@FormNumber_id,
                    @Form_Id,
                    @FormNumber_CreateDate)";

                DB_Action d1 = new DB_Action();
                //d1.SQL_command = d1_sql;
                d1.Paramet_cm.Clear();
                d1.Paramet_cm.Add("@FormNumber_id", newFormNo);
                d1.Paramet_cm.Add("@Form_Id", formId);
                d1.Paramet_cm.Add("@FormNumber_CreateDate", time_st.Now_st());
                //d1.DB_dr = d1.DataReaderDB_parameters(d1.SQL_command, d1.Paramet_cm);
                //d1.DataReader_Dispose();

                cmd.Parameters.Clear();
                cmd.CommandText = d1_sql;
                d1.SqlUpdateAction_Parameter(cmd, d1_sql, d1.Paramet_cm, 2);
                str = newFormNo;
            }
            catch (Exception e)
            {
                str = e.Message.ToString();
                throw;
            }

            return str;
        }


        /// <summary>
        /// 取得[最後一筆單號]
        /// </summary>
        /// <param name="formId">單別</param>
        public static string GetLastFormNumber(string formId)
        {
            Now_date time_st = new Now_date(); //系統時間
            string str = "";

            try
            {
                string d1_sql = "";
                d1_sql = @"
                SELECT TOP(1)FormNumber_id FROM dk_FormNumber
                WHERE 
                FormNumber_CreateDate>=@SDate
                AND FormNumber_CreateDate<=@EDate
                AND Form_Id = @formId
                ORDER BY FormNumber_id DESC";

                string lastNo = "";

                DB_Action d1 = new DB_Action();
                d1.SQL_command = d1_sql;
                d1.Paramet_cm.Clear();
                d1.Paramet_cm.Add("@SDate", time_st.NowDate_st() + " 00:00:00");
                d1.Paramet_cm.Add("@EDate", time_st.NowDate_st() + " 23:59:59");
                d1.Paramet_cm.Add("@formId", formId);
                d1.DB_dr = d1.DataReaderDB_parameters(d1.SQL_command, d1.Paramet_cm);
                while (d1.DB_dr.Read())
                {
                    lastNo = d1.DB_dr["FormNumber_id"].ToString();
                }
                d1.DataReader_Dispose();
                str = lastNo;
            }
            catch (Exception e)
            {
                str = e.Message.ToString();
                throw;
            }
            return str;
        }


        /// <summary>
        /// 取得[流程類別]
        /// </summary>
        /// <param name="formId">單別</param>
        /// <param name="purchase_cat">採購類別</param>
        /// <param name="total">總金額</param>
        public static string GetProcessCat(string formId, string purchase_cat, decimal total)
        {
            string str = "";

            try
            {
                string d1_sql = "";
                d1_sql = @"
                SELECT ProcessCat_id FROM dk_ProcessCat
                WHERE 
                Form_Id = @formId
                AND ProcessCat_Purchase = @purchase_cat
                AND (ProcessCat_Range1 <= CAST(@total AS NUMERIC))
                AND (ProcessCat_Range2 >= CAST(@total AS NUMERIC) OR ProcessCat_Range2 = 0 )";
                string ProcessCat_id = "";

                DB_Action d1 = new DB_Action();
                d1.SQL_command = d1_sql;
                d1.Paramet_cm.Clear();
                d1.Paramet_cm.Add("@formId", formId);
                d1.Paramet_cm.Add("@purchase_cat", purchase_cat);
                d1.Paramet_cm.Add("@total", total.ToString());
                d1.DB_dr = d1.DataReaderDB_parameters(d1.SQL_command, d1.Paramet_cm);
                while (d1.DB_dr.Read())
                {
                    ProcessCat_id = d1.DB_dr["ProcessCat_id"].ToString();
                }
                d1.DataReader_Dispose();

                str = ProcessCat_id;
            }
            catch (Exception e)
            {
                str = e.Message.ToString();
                throw;
            }
            return str;
        }

        /// <summary>
        /// 取得[流程設定]
        /// </summary>
        /// <param name="ProcessCat_id">流程類別</param>
        public static string GetProcess(string ProcessCat_id)
        {
            string str = "";

            try
            {
                //流程設定
                string d1_sql = "";
                d1_sql = @"
                SELECT COUNT(*)count FROM dk_Process
                WHERE 
                ProcessCat_Id = @ProcessCat_Id";

                string count = "";

                DB_Action d1 = new DB_Action();
                d1.SQL_command = d1_sql;
                d1.Paramet_cm.Clear();
                d1.Paramet_cm.Add("@ProcessCat_Id", ProcessCat_id);
                d1.DB_dr = d1.DataReaderDB_parameters(d1.SQL_command, d1.Paramet_cm);
                while (d1.DB_dr.Read())
                {
                    count = d1.DB_dr["count"].ToString();
                }
                d1.DataReader_Dispose();

                str = count;
            }
            catch (Exception e)
            {
                str = e.Message.ToString();
                throw;
            }
            return str;
        }


        /// <summary>
        /// 取得[是否加簽]
        /// </summary>
        /// <param name="ProcessCat_id">流程類別</param>
        public static string GetAddSign(string ProcessCat_id)
        {
            string str = "";

            try
            {
                //流程設定
                string d1_sql = "";
                d1_sql = @"
                SELECT ProcessCat_AddSign FROM dk_ProcessCat
                WHERE 
                ProcessCat_id = @ProcessCat_id";

                string AddSign = "";

                DB_Action d1 = new DB_Action();
                d1.SQL_command = d1_sql;
                d1.Paramet_cm.Clear();
                d1.Paramet_cm.Add("@ProcessCat_id", ProcessCat_id);
                d1.DB_dr = d1.DataReaderDB_parameters(d1.SQL_command, d1.Paramet_cm);
                while (d1.DB_dr.Read())
                {
                    AddSign = d1.DB_dr["ProcessCat_AddSign"].ToString();
                }
                d1.DataReader_Dispose();

                str = AddSign;
            }
            catch (Exception e)
            {
                str = e.Message.ToString();
                throw;
            }
            return str;
        }


        /// <summary>
        /// 新增[簽核紀錄]
        /// </summary>
        /// <param name="ProcessCat_id">流程類別</param>
        /// <param name="formId">單別</param>
        /// <param name="formNo">單號</param>
        /// <param name="isSend">傳送狀態</param>
        public static string InsertReocrd(SqlCommand cmd, string ProcessCat_id, string formId, string formNo, string isSend)
        {
            Now_date time_st = new Now_date(); //系統時間
            Set_Cookies setCookies = new Set_Cookies();
            string str = "";

            try
            {
                string d1_sql = "";
                d1_sql = @"
                SELECT * FROM dk_Process
                WHERE
                ProcessCat_Id = @ProcessCat_id
                ORDER BY Process_Level ASC ,Process_Num ASC";

                DB_Action d1 = new DB_Action();
                d1.SQL_command = d1_sql;
                d1.Paramet_cm.Clear();
                d1.Paramet_cm.Add("@ProcessCat_id", ProcessCat_id);
                d1.DB_dr = d1.DataReaderDB_parameters(d1.SQL_command, d1.Paramet_cm);
                while (d1.DB_dr.Read())
                {
                    string processCat = d1.DB_dr["ProcessCat_Id"].ToString();
                    string level = d1.DB_dr["Process_Level"].ToString();
                    string num = d1.DB_dr["Process_Num"].ToString();
                    string type = d1.DB_dr["Process_Type"].ToString();
                    string role = d1.DB_dr["Process_Role"].ToString();
                    string person = d1.DB_dr["Process_Person"].ToString();
                    string check = d1.DB_dr["Process_Check"].ToString();
                    string substisute = "";

                    //檢查是否有代理人
                    if (role == "02" || role == "04" || role == "05" || role == "06")
                    {
                        substisute = CheckSubstisute(role, formId, person);

                        if (substisute == "請設定直屬主管")
                            return substisute;
                    }

                    string insert_sql = "";
                    DB_Action insert = new DB_Action();
                    insert.Paramet_cm.Clear();
                    insert.Paramet_cm.Add("@Record_Apply", setCookies.GetFromCookie("LoginUser", "Account"));
                    insert.Paramet_cm.Add("@Form_Id", formId);
                    insert.Paramet_cm.Add("@Form_No", formNo);
                    insert.Paramet_cm.Add("@ProcessCat_Id", processCat);
                    insert.Paramet_cm.Add("@Record_Level", level);
                    insert.Paramet_cm.Add("@Record_Num", num);
                    insert.Paramet_cm.Add("@Record_Type", type);
                    insert.Paramet_cm.Add("@Record_Role", role);
                    insert.Paramet_cm.Add("@Record_Person", person);
                    insert.Paramet_cm.Add("@Record_Substitute", substisute);
                    insert.Paramet_cm.Add("@Record_Check", check);
                    if (isSend == "0")
                    {
                        //暫存
                        insert.Paramet_cm.Add("@Record_CanCheck", "0");
                    }
                    else
                    {
                        //傳送

                        if (type == "1" && level == "0100")
                        {
                            //串簽第一關
                            insert.Paramet_cm.Add("@Record_CanCheck", "1");
                        }
                        else if (type == "2" && level == "0100")
                        {
                            //會簽第一關
                            insert.Paramet_cm.Add("@Record_CanCheck", "1");
                        }
                        else
                        {
                            insert.Paramet_cm.Add("@Record_CanCheck", "0");
                        }
                    }

                    insert.Paramet_cm.Add("@Record_Result", "0");
                    insert.Paramet_cm.Add("@Record_AddSign", "0");
                    insert.Paramet_cm.Add("@Record_CreateDate", time_st.Now_st());
                    insert.Paramet_cm.Add("@Record_Update_User", setCookies.GetFromCookie("LoginUser", "Account"));
                    insert.Paramet_cm.Add("@Record_UpdateDate", time_st.Now_st());

                    insert_sql = @"
                    INSERT INTO dk_Record
                       (Record_Apply
                       ,Form_Id
                       ,Form_No
                       ,ProcessCat_Id
                       ,Record_Level
                       ,Record_Num
                       ,Record_Type
                       ,Record_Role
                       ,Record_Person
                       ,Record_Substitute
                       ,Record_Check
                       ,Record_CanCheck
                       ,Record_Result
                       ,Record_AddSign
                       ,Record_CreateDate
                       ,Record_Update_User
                       ,Record_UpdateDate)
                     VALUES
                       (@Record_Apply
                       ,@Form_Id
                       ,@Form_No
                       ,@ProcessCat_Id
                       ,@Record_Level
                       ,@Record_Num
                       ,@Record_Type
                       ,@Record_Role
                       ,@Record_Person
                       ,@Record_Substitute
                       ,@Record_Check
                       ,@Record_CanCheck
                       ,@Record_Result
                       ,@Record_AddSign
                       ,@Record_CreateDate
                       ,@Record_Update_User
                       ,@Record_UpdateDate)";

                    //insert.SQL_command = insert_sql;
                    //insert.DB_dr = insert.DataReaderDB_parameters(insert.SQL_command, insert.Paramet_cm);

                    cmd.Parameters.Clear();
                    cmd.CommandText = insert_sql;
                    insert.SqlUpdateAction_Parameter(cmd, insert_sql, insert.Paramet_cm, 2);
                }
                d1.DataReader_Dispose();

                InsertReocrdLog(cmd, formId, formNo, "0000", "0000");

                str = "success";
            }
            catch (Exception e)
            {
                str = e.Message.ToString();
                throw;
            }
            return str;
        }

        /// <summary>
        /// 新增[簽核紀錄Log]
        /// </summary>
        /// <param name="formId">單別</param>
        /// <param name="formNo">單號</param>
        /// <param name="level">關號</param>
        /// <param name="num">支號</param>
        public static string InsertReocrdLog(SqlCommand cmd, string formId, string formNo, string level, string num)
        {
            Now_date time_st = new Now_date(); //系統時間
            Set_Cookies setCookies = new Set_Cookies();
            string str = "";

            try
            {
                string insert_sql = "";
                DB_Action insert = new DB_Action();
                insert.Paramet_cm.Clear();
                insert.Paramet_cm.Add("@Form_Id", formId);
                insert.Paramet_cm.Add("@Form_No", formNo);
                insert.Paramet_cm.Add("@RecordLog_Level", level);
                insert.Paramet_cm.Add("@RecordLog_Num", num);
                insert.Paramet_cm.Add("@RecordLog_CreateDate", time_st.Now_st());
                insert.Paramet_cm.Add("@RecordLog_Update_User", setCookies.GetFromCookie("LoginUser", "Account"));
                insert.Paramet_cm.Add("@RecordLog_UpdateDate", time_st.Now_st());

                insert_sql = @"
                INSERT INTO dk_RecordLog
                    (Form_Id
                    ,Form_No
                    ,RecordLog_Level
                    ,RecordLog_Num
                    ,RecordLog_CreateDate
                    ,RecordLog_Update_User
                    ,RecordLog_UpdateDate)
                    VALUES
                    (@Form_Id
                    ,@Form_No
                    ,@RecordLog_Level
                    ,@RecordLog_Num
                    ,@RecordLog_CreateDate
                    ,@RecordLog_Update_User
                    ,@RecordLog_UpdateDate)";

                cmd.Parameters.Clear();
                cmd.CommandText = insert_sql;
                insert.SqlUpdateAction_Parameter(cmd, insert_sql, insert.Paramet_cm, 2);

                str = "success";
            }
            catch (Exception e)
            {
                str = e.Message.ToString();
                throw;
            }
            return str;
        }

        /// <summary>
        /// 新增[附件檔案]
        /// </summary>
        /// <param name="formId">單別</param>
        /// <param name="formNo">單號</param>
        /// <param name="fileNameList">原始檔名</param>
        /// <param name="fileNewNameList">新檔名</param>
        public static string InsertFileData(SqlCommand cmd, string formId, string formNo, List<string> fileNameList, List<string> fileNewNameList)
        {
            Now_date time_st = new Now_date(); //系統時間
            Set_Cookies setCookies = new Set_Cookies();
            string str = "";

            try
            {
                for (int i = 0; i < fileNameList.Count; i++)
                {
                    string fileName = fileNameList[i];
                    string fileNewName = fileNewNameList[i];

                    string insert_sql = "";
                    DB_Action insert = new DB_Action();
                    insert.Paramet_cm.Clear();
                    insert.Paramet_cm.Add("@Form_Id", formId);
                    insert.Paramet_cm.Add("@Form_No", formNo);
                    insert.Paramet_cm.Add("@Files_Name", fileName);
                    insert.Paramet_cm.Add("@Files_NewName", fileNewName);
                    insert.Paramet_cm.Add("@Files_CreateDate", time_st.Now_st());
                    insert.Paramet_cm.Add("@Files_Update_User", setCookies.GetFromCookie("LoginUser", "Account"));
                    insert.Paramet_cm.Add("@Files_UpdateDate", time_st.Now_st());

                    insert_sql = @"
                    INSERT INTO dk_Files
                        (Form_Id
                        ,Form_No
                        ,Files_Name
                        ,Files_NewName
                        ,Files_CreateDate
                        ,Files_Update_User
                        ,Files_UpdateDate)
                        VALUES
                        (@Form_Id
                        ,@Form_No
                        ,@Files_Name
                        ,@Files_NewName
                        ,@Files_CreateDate
                        ,@Files_Update_User
                        ,@Files_UpdateDate)";

                    cmd.Parameters.Clear();
                    cmd.CommandText = insert_sql;
                    insert.SqlUpdateAction_Parameter(cmd, insert_sql, insert.Paramet_cm, 2);

                    //將檔案從temp移至FileData
                    string tempPath = HttpContext.Current.Server.MapPath("~/FileData/temp/");
                    string newPath = HttpContext.Current.Server.MapPath("~/FileData/"); ;

                    // 檢查目標檔案是否存在
                    if (File.Exists(tempPath + fileNewName))
                    {
                        File.Move(tempPath + fileNewName, newPath + fileNewName);
                    }
                }
                str = "success";
            }
            catch (Exception e)
            {
                str = e.Message.ToString();
                throw;
            }
            return str;
        }


        /// <summary>
        /// 取得[是否並簽]
        /// </summary>
        [WebMethod]
        public static string GetSignTogether(Dictionary<string, string> postData)
        {

            string str = "";
            Set_Cookies setCookies = new Set_Cookies();
            string account = setCookies.GetFromCookie("LoginUser", "Account");

            string recordId = postData.ElementAt(0).Value.ToString();
            string memo = postData.ElementAt(1).Value.ToString();
            string result = postData.ElementAt(2).Value.ToString();
            string tableName = postData.ElementAt(3).Value.ToString();
            string formId = postData.ElementAt(4).Value.ToString();
            string formNo = postData.ElementAt(5).Value.ToString();
            string backId = postData.ElementAt(6).Value.ToString();

            try
            {
                
                //查出此簽核單的資料
                string d1_sql = "";
                d1_sql = @"SELECT * FROM dk_Record WHERE Record_id = @Record_id";

                DB_Action d1 = new DB_Action();
                d1.SQL_command = d1_sql;
                d1.Paramet_cm.Clear();
                d1.Paramet_cm.Add("@Record_id", recordId);
                d1.DB_dr = d1.DataReaderDB_parameters(d1.SQL_command, d1.Paramet_cm);
                while (d1.DB_dr.Read())
                {
                    string level = d1.DB_dr["Record_Level"].ToString();

                    //查詢此關是否簽核完畢
                    bool canUpdate = false;
                    string finishCheck_sql = "";
                    finishCheck_sql = @"SELECT Record_Result, Count(Record_Result)-1 Count
                                FROM dk_Record 
                                WHERE Record_Level = @Record_Level AND Form_No = @Form_No AND Form_Id = @Form_Id
                                GROUP BY Record_Result ORDER BY Count DESC";

                    DB_Action finishCheck = new DB_Action();
                    finishCheck.SQL_command = finishCheck_sql;
                    finishCheck.Paramet_cm.Clear();
                    finishCheck.Paramet_cm.Add("@Record_Level", level);
                    finishCheck.Paramet_cm.Add("@Form_No", formNo);
                    finishCheck.Paramet_cm.Add("@Form_Id", formId);
                    finishCheck.DB_dr = finishCheck.DataReaderDB_parameters(finishCheck.SQL_command, finishCheck.Paramet_cm);

                    while (finishCheck.DB_dr.Read())
                    {
                        string Count = finishCheck.DB_dr["Count"].ToString();
                        string Record_Result = finishCheck.DB_dr["Record_Result"].ToString();

                        if (Record_Result == "0" && Count == "0")
                        {

                            canUpdate = true;
                        }
                        else
                        {
                            canUpdate = false;
                        }
                    }
                    finishCheck.DataReader_Dispose();
                    
                    str = "null";

                    if (canUpdate) {

                        string nextLevel = (Int32.Parse(level) + 100).ToString().PadLeft(4, '0');
                        //查詢下一關簽核單資訊
                        string check_sql = "";
                        check_sql = @"
                        SELECT *
                        FROM dk_Record
                        WHERE Form_Id = @Form_Id AND Form_No = @Form_No AND Record_Level=@Record_Level";

                        DB_Action check = new DB_Action();
                        check.Paramet_cm.Clear();
                        check.Paramet_cm.Add("@Form_Id", formId);
                        check.Paramet_cm.Add("@Form_No", formNo);
                        check.Paramet_cm.Add("@Record_Level", nextLevel);

                        check.SQL_command = check_sql;
                        check.DB_dr = check.DataReaderDB_parameters(check.SQL_command, check.Paramet_cm);

                        
                        while (check.DB_dr.Read())
                        {

                            string id_tmp = check.DB_dr["Record_id"].ToString();
                            string person = check.DB_dr["Record_Person"].ToString();
                            string apply = check.DB_dr["Record_Apply"].ToString();
                            string role = check.DB_dr["Record_Role"].ToString();

                            if (role == "02")
                            {
                                //查詢申請人直屬主管(USD135)
                                str = "02";
                                string role_sql = "";
                                role_sql = @"
                                SELECT USD135
                                FROM BASUSD
                                WHERE USD001 = @Record_Apply";

                                DB_Action role_db = new DB_Action();
                                role_db.Paramet_cm.Clear();
                                role_db.Paramet_cm.Add("@Record_Apply", apply);

                                role_db.SQL_command = role_sql;
                                role_db.DB_dr = role_db.DataReaderDB_parameters(role_db.SQL_command, role_db.Paramet_cm);

                                while (role_db.DB_dr.Read())
                                {
                                    string director = role_db.DB_dr["USD135"].ToString();
                                    //判斷申請人直屬主管(USD135)跟登入帳號account是否相等
                                    if (director == account)
                                    {
                                        str = id_tmp;
                                    }
                                }
                                role_db.DataReader_Dispose();
                            }
                            else if (role == "06")
                            {
                                if (person == account)
                                {
                                    str = id_tmp;
                                }
                            }
                            else
                            {
                                //查詢登入帳號的職務編號

                                string role_sql = "";
                                role_sql = @"
                                SELECT USD006
                                FROM BASUSD
                                WHERE USD001 = @accout";

                                DB_Action role_db = new DB_Action();
                                role_db.Paramet_cm.Clear();
                                role_db.Paramet_cm.Add("@accout", account);

                                role_db.SQL_command = role_sql;
                                role_db.DB_dr = role_db.DataReaderDB_parameters(role_db.SQL_command, role_db.Paramet_cm);

                                while (role_db.DB_dr.Read())
                                {
                                    string director = role_db.DB_dr["USD006"].ToString();
                                    //判斷登入帳號的職務編號跟person是否相等
                                    if (director == person)
                                    {
                                        str = id_tmp;
                                    }
                                }
                                role_db.DataReader_Dispose();
                            }
                        }
                        check.DataReader_Dispose();
                    }
                }
                d1.DataReader_Dispose();
            }
            catch (Exception e)
            {
                str = "Error";

                throw; 
            }

            return str;
        }


    /// <summary>
    /// 更新[簽核紀錄]
    /// </summary>
    [WebMethod]
    public static string UpdateReocrd(Dictionary<string, object> postData)
    {
        Now_date time_st = new Now_date();
        Set_Cookies setCookies = new Set_Cookies();

        // Đọc các tham số một cách an toàn hơn
        string recordId = postData.ContainsKey("recordId") ? postData["recordId"].ToString() : "";
        string memo = postData.ContainsKey("memo") ? postData["memo"].ToString() : "";
        string result = postData.ContainsKey("result") ? postData["result"].ToString() : "";
        string tableName = postData.ContainsKey("tableName") ? postData["tableName"].ToString() : "";
        string formId = postData.ContainsKey("formId") ? postData["formId"].ToString() : "";
        string formNo = postData.ContainsKey("formNo") ? postData["formNo"].ToString() : "";
        string backId = postData.ContainsKey("backId") ? postData["backId"].ToString() : "";


        // Xử lý cho trường hợp gộp duyệt (signtogether)
        string newRecordId = postData.ContainsKey("nextId") ? postData["nextId"].ToString() : "";
        string signtogether = postData.ContainsKey("signtogether") ? postData["signtogether"].ToString() : "";

        if (string.IsNullOrEmpty(recordId))
        {
            return "Error: Server not get Record ID.";
        }

        SqlTransaction tn = null;
        using (SqlConnection cn = new SqlConnection(WebConfigurationManager.ConnectionStrings["DBConnectionString"].ConnectionString))
        {
            try
            {
                cn.Open();
                tn = cn.BeginTransaction();

                using (SqlCommand cmd = cn.CreateCommand())
                {
                    cmd.Transaction = tn;

                    // --- BƯỚC 1: CẬP NHẬT BẢN GHI DUYỆT HIỆN TẠI ---
                    cmd.CommandText = @"UPDATE dk_Record SET 
                                    Record_Memo = @memo, Record_Result = @result, 
                                    Record_Update_User = @user, Record_UpdateDate = @date 
                                  WHERE Record_id = @id";
                    cmd.Parameters.AddWithValue("@memo", memo);
                    cmd.Parameters.AddWithValue("@result", result);
                    cmd.Parameters.AddWithValue("@user", setCookies.GetFromCookie("LoginUser", "Account"));
                    cmd.Parameters.AddWithValue("@date", time_st.Now_st());
                    cmd.Parameters.AddWithValue("@id", recordId);
                    cmd.ExecuteNonQuery();
                    cmd.Parameters.Clear();

                    // Xử lý gộp duyệt nếu có
                    if (signtogether == "signtogether" && !string.IsNullOrEmpty(newRecordId))
                    {
                        cmd.CommandText = @"UPDATE dk_Record SET 
                                        Record_CanCheck = 1, Record_Memo = @memo, Record_Result = @result, 
                                        Record_Update_User = @user, Record_UpdateDate = @date 
                                      WHERE Record_id = @id";
                        cmd.Parameters.AddWithValue("@memo", memo);
                        cmd.Parameters.AddWithValue("@result", result);
                        cmd.Parameters.AddWithValue("@user", setCookies.GetFromCookie("LoginUser", "Account"));
                        cmd.Parameters.AddWithValue("@date", time_st.Now_st());
                        cmd.Parameters.AddWithValue("@id", newRecordId);
                        cmd.ExecuteNonQuery();
                        cmd.Parameters.Clear();

                        // Gán lại recordId để logic tiếp theo xử lý từ bước đã gộp
                        recordId = newRecordId;
                    }

                    // --- BƯỚC 2: XỬ LÝ LOGIC TIẾP THEO DỰA TRÊN KẾT QUẢ ---
                    if (result == "1") // ĐỒNG Ý
                    {
                        string levelCurrent = "", type = "";

                        // Lấy thông tin của bước vừa duyệt
                        cmd.CommandText = "SELECT Record_Level, Record_Type FROM dk_Record WHERE Record_id = @id";
                        cmd.Parameters.AddWithValue("@id", recordId);
                        using (var reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                levelCurrent = reader["Record_Level"].ToString();
                                type = reader["Record_Type"].ToString();
                            }
                        }
                        cmd.Parameters.Clear();

                        bool canProceed = false; // Cờ để xác định có chuyển sang bước tiếp theo không

                        if (type == "1") // Trường hợp "Nối tiếp" (串簽)
                        {
                            canProceed = true;
                        }
                        else // Trường hợp "Hội ký" (會簽)
                        {
                            // Kiểm tra xem tất cả mọi người trong cấp này đã duyệt xong chưa
                            cmd.CommandText = @"SELECT 
                                            (SELECT COUNT(*) FROM dk_Record WHERE Form_No = @formNo AND Record_Level = @level) as Total,
                                            (SELECT COUNT(*) FROM dk_Record WHERE Form_No = @formNo AND Record_Level = @level AND Record_Result = '1') as Approved";
                            cmd.Parameters.AddWithValue("@formNo", formNo);
                            cmd.Parameters.AddWithValue("@level", levelCurrent);
                            int totalInLevel = 0, approvedInLevel = 0;
                            using (var reader = cmd.ExecuteReader())
                            {
                                if (reader.Read())
                                {
                                    totalInLevel = Convert.ToInt32(reader["Total"]);
                                    approvedInLevel = Convert.ToInt32(reader["Approved"]);
                                }
                            }
                            cmd.Parameters.Clear();

                            if (totalInLevel > 0 && totalInLevel == approvedInLevel)
                            {
                                canProceed = true;
                            }
                        }

                        // Nếu có thể đi tiếp
                        if (canProceed)
                        {
                            string nextLevel = (Int32.Parse(levelCurrent) + 100).ToString("D4");

                            // Kiểm tra xem có bước tiếp theo không
                            cmd.CommandText = "SELECT COUNT(*) FROM dk_Record WHERE Form_No = @formNo AND Record_Level = @nextLevel";
                            cmd.Parameters.AddWithValue("@formNo", formNo);
                            cmd.Parameters.AddWithValue("@nextLevel", nextLevel);
                            int nextLevelCount = (int)cmd.ExecuteScalar();
                            cmd.Parameters.Clear();

                            if (nextLevelCount > 0)
                            {
                                // Kích hoạt bước tiếp theo
                                cmd.CommandText = @"UPDATE dk_Record SET Record_CanCheck = 1, Record_Result = 0, Record_Memo = '' 
                                                WHERE Form_No = @formNo AND Record_Level = @nextLevel";
                                cmd.Parameters.AddWithValue("@formNo", formNo);
                                cmd.Parameters.AddWithValue("@nextLevel", nextLevel);
                                cmd.ExecuteNonQuery();
                                cmd.Parameters.Clear();

                                // Cập nhật trạng thái phiếu thành "Đang duyệt"
                                cmd.CommandText = "UPDATE " + tableName + " SET Form_State = 3 WHERE Form_No = @formNo";
                            }
                            else
                            {
                                // Không còn bước nào, kết thúc quy trình
                                cmd.CommandText = "UPDATE " + tableName + " SET Form_State = 7 WHERE Form_No = @formNo";
                            }
                            cmd.Parameters.AddWithValue("@formNo", formNo);
                            cmd.ExecuteNonQuery();
                            cmd.Parameters.Clear();
                        }
                    }
                    else // result == "2" (Từ chối / Reject)
                    {
                        string levelCurrent = "", numCurrent = "", backLevel = "";

                        // Lấy thông tin level hiện tại
                        cmd.CommandText = "SELECT Record_Level, Record_Num FROM dk_Record WHERE Record_id = @id";
                        cmd.Parameters.AddWithValue("@id", recordId);
                        using (var reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                levelCurrent = reader["Record_Level"].ToString();
                                numCurrent = reader["Record_Num"].ToString();
                            }
                        }
                        cmd.Parameters.Clear();

                        // Lấy thông tin level cần trả về
                        if (backId == "0")
                        {
                            backLevel = "0000";
                        }
                        else
                        {
                            cmd.CommandText = "SELECT Record_Level FROM dk_Record WHERE Record_id = @id";
                            cmd.Parameters.AddWithValue("@id", backId);
                            var lvl = cmd.ExecuteScalar();
                            if (lvl != null) backLevel = lvl.ToString();
                            cmd.Parameters.Clear();
                        }

                        // 1. Cập nhật bản ghi của người duyệt (bạn)
                        cmd.CommandText = @"UPDATE dk_Record SET 
                                        Record_Memo = @memo, Record_Result = @result, Record_BackLevel = @backLevel, 
                                        Record_Update_User = @user, Record_UpdateDate = @date 
                                      WHERE Record_id = @id";
                        cmd.Parameters.AddWithValue("@memo", memo);
                        cmd.Parameters.AddWithValue("@result", result);
                        cmd.Parameters.AddWithValue("@backLevel", backLevel);
                        cmd.Parameters.AddWithValue("@user", setCookies.GetFromCookie("LoginUser", "Account"));
                        cmd.Parameters.AddWithValue("@date", time_st.Now_st());
                        cmd.Parameters.AddWithValue("@id", recordId);
                        cmd.ExecuteNonQuery();
                        cmd.Parameters.Clear();

                        // 2. Chỉ reset các bước duyệt khi trả về một bước cụ thể
                        if (backId != "0")
                        {
                            // 2a. Reset bước được trả về
                            cmd.CommandText = @"UPDATE dk_Record SET Record_Result = '0', Record_Update_User = @user, Record_UpdateDate = @date 
                                            WHERE Form_No = @formNo AND Form_Id = @formId AND Record_Level = @level";
                            cmd.Parameters.AddWithValue("@user", setCookies.GetFromCookie("LoginUser", "Account"));
                            cmd.Parameters.AddWithValue("@date", time_st.Now_st());
                            cmd.Parameters.AddWithValue("@formNo", formNo);
                            cmd.Parameters.AddWithValue("@formId", formId);
                            cmd.Parameters.AddWithValue("@level", backLevel);
                            cmd.ExecuteNonQuery();
                            cmd.Parameters.Clear();

                            // 2b. Reset các bước ở giữa
                            cmd.CommandText = @"UPDATE dk_Record SET Record_CanCheck = '0', Record_Result = '0', Record_Update_User = @user, Record_UpdateDate = @date 
                                            WHERE Form_No = @formNo AND Form_Id = @formId AND Record_Level > @levelBack AND Record_Level < @levelNow";
                            cmd.Parameters.AddWithValue("@user", setCookies.GetFromCookie("LoginUser", "Account"));
                            cmd.Parameters.AddWithValue("@date", time_st.Now_st());
                            cmd.Parameters.AddWithValue("@formNo", formNo);
                            cmd.Parameters.AddWithValue("@formId", formId);
                            cmd.Parameters.AddWithValue("@levelBack", backLevel);
                            cmd.Parameters.AddWithValue("@levelNow", levelCurrent);
                            cmd.ExecuteNonQuery();
                            cmd.Parameters.Clear();
                        }

                        // 3. Cập nhật trạng thái phiếu
                        if (backId == "0")
                        {
                            cmd.CommandText = "UPDATE " + tableName + " SET Form_State = 5 WHERE Form_No = @formNo";
                        }
                        else
                        {
                            cmd.CommandText = "UPDATE " + tableName + " SET Form_State = 4 WHERE Form_No = @formNo";
                        }
                        cmd.Parameters.AddWithValue("@formNo", formNo);
                        cmd.ExecuteNonQuery();
                        cmd.Parameters.Clear();

                        InsertReocrdLog(cmd, formId, formNo, levelCurrent, numCurrent);
                    }
                }
                tn.Commit();
                return "簽核成功";
            }
            catch (Exception e)
            {
                if (tn != null) tn.Rollback();
                return "Server Error: " + e.Message;
            }
        }
    }

    /// <summary>
    /// 載入[簽核流程紀錄]
    /// </summary>
    [WebMethod]
        public static string LoadReocrdProcess(Dictionary<string, string> postData)
        {
            Set_Cookies setCookies = new Set_Cookies();

            string str = "";

            string tableName = postData.ElementAt(0).Value.ToString();
            string formNo = postData.ElementAt(1).Value.ToString();
            string apply = postData.ElementAt(2).Value.ToString();
            string recordId = postData.ElementAt(3).Value.ToString();

            try
            {
                string select_sql = "";
                select_sql = @"
                SELECT Record_id,Record_Level,Record_BackLevel,ProcessCat_Id,
                    CASE Record_Role
                    WHEN '01' THEN '董事會'
                    WHEN '02' THEN '直屬主管'
                    WHEN '03' THEN '部門主管'
                    WHEN '04' THEN '部門職務'
                    WHEN '05' THEN '部門成員'
                    WHEN '06' THEN '員工'
                    END Record_Role,
                    CASE Record_Role
                    WHEN '02' THEN (SELECT S.USD002 FROM BASUSD LEFT JOIN BASUSD S on BASUSD.USD135 = S.USD001 WHERE BASUSD.USD001 = @account )
                    WHEN '04' THEN PSN003 
                    ELSE P.USD002 END Record_Person,
                    Record_Check,Record_Result,Record_AddSign,Record_Memo,Forms_Name,dk_Forms.Forms_Table,Form_No,S.USD002 Substitute,
                    CASE Record_Result
                    WHEN '0' THEN ''
                    WHEN '3' THEN ''
                    ELSE U.USD002
                    END UpdateUser
                FROM dk_Record
                LEFT JOIN dk_Forms ON dk_Forms.Forms_id = dk_Record.Form_Id
                LEFT JOIN BASUSD P ON P.USD001 = dk_Record.Record_Person
                LEFT JOIN BASPSN ON BASPSN.PSN001 = dk_Record.Record_Person
                LEFT JOIN BASUSD S ON S.USD001 = dk_Record.Record_Substitute
                LEFT JOIN BASUSD U ON U.USD001 = dk_Record.Record_Update_User
                WHERE Record_Apply = @account AND Forms_Table = @Forms_Table AND Form_No = @Form_No
                ORDER BY Record_id ASC";

                int rowNum = 1;
                string processCat = "";

                str += "<tr>";
                str += "<th scope=\"row\">" + rowNum + "<input type=\"radio\" name=\"backRadio\" class=\"d-none\" value=\"0\"></th>";
                str += "<td>－</td>";
                str += "<td>申請人</td>";
                str += "<td>－</td>";
                str += "<td>－</td>";
                str += "<td>－</td>";
                str += "<td>－</td>";
                str += "<td>－</td>";

                DB_Action select = new DB_Action();
                select.Paramet_cm.Clear();
                //select.Paramet_cm.Add("@account", setCookies.GetFromCookie("LoginUser", "Account"));
                select.Paramet_cm.Add("@account", apply);
                select.Paramet_cm.Add("@Forms_Table", tableName);
                select.Paramet_cm.Add("@Form_No", formNo);
                select.SQL_command = select_sql;
                select.DB_dr = select.DataReaderDB_parameters(select.SQL_command, select.Paramet_cm);
                while (select.DB_dr.Read())
                {
                    string level = select.DB_dr["Record_Level"].ToString();
                    string backLevel = select.DB_dr["Record_BackLevel"].ToString();
                    string role = select.DB_dr["Record_Role"].ToString();
                    string person = select.DB_dr["Record_Person"].ToString();
                    string substitute = select.DB_dr["Substitute"].ToString();
                    string check = select.DB_dr["Record_Check"].ToString();
                    string result = select.DB_dr["Record_Result"].ToString();
                    string addSign = select.DB_dr["Record_AddSign"].ToString();
                    string memo = select.DB_dr["Record_Memo"].ToString();
                    string updateUser = select.DB_dr["UpdateUser"].ToString();
                    processCat = select.DB_dr["ProcessCat_Id"].ToString();

                    if (result == "0")
                    {
                        result = "未簽核";
                    }
                    else if (result == "1")
                    {
                        if (check == "1")
                        {
                            result = "准";
                        }
                        else
                        {
                            result = "同意";
                        }
                    }
                    else if (result == "2")
                    {
                        string backResult = "";
                        if (backLevel == "0000")
                        {
                            backResult = "退回申請人";
                        }
                        else
                        {
                            backResult = "退回第" + backLevel.Substring(0, 2) + "關";
                        }

                        if (check == "1")
                        {
                            result = "不准 <span class=\"text-danger fw-bolder\">" + backResult + "</span>";
                        }
                        else
                        {
                            result = "不同意 <span class=\"text-danger fw-bolder\">" + backResult + "</span>";
                        }
                    }
                    else if (result == "3")
                    {
                        result = "作廢";
                    }

                    if (addSign == "1")
                    {
                        addSign = "(加簽)";
                    }
                    else
                    {
                        addSign = "";
                    }

                    if (substitute == "")
                    {
                        substitute = "－";
                    }

                    rowNum++;

                    if (recordId == "")
                    {
                        str += "<tr>";
                        str += "<th scope=\"row\">" + rowNum + "</th>";
                        str += "<td>" + level.Substring(0, 2) + "</td>";
                        str += "<td>" + role + "</td>";
                        str += "<td>" + person + addSign + "</td>";
                        str += "<td>" + substitute + "</td>";
                        str += "<td>" + result + "</td>";
                        str += "<td>" + updateUser + "</td>";
                        str += "<td>" + memo + "</td>";
                    }
                    else
                    {
                        if (Convert.ToInt16(recordId) < Convert.ToInt16(select.DB_dr["Record_id"]))
                        {
                            str += "<tr class=\"bg-secondary bg-gradient opacity-50\">";
                            str += "<th scope=\"row\">" + rowNum + "</th>";
                        }
                        else if (Convert.ToInt16(recordId) == Convert.ToInt16(select.DB_dr["Record_id"]))
                        {
                            str += "<tr class=\"fw-bold\">";
                            str += "<th scope=\"row\">" + rowNum + "</th>";
                        }
                        else
                        {
                            str += "<tr>";
                            str += "<th scope=\"row\">" + rowNum + "<input type=\"radio\" name=\"backRadio\" class=\"d-none\" value=\"" + select.DB_dr["Record_id"] + "\"></th>";
                        }
                        str += "<td>" + level.Substring(0, 2) + "</td>";
                        str += "<td>" + role + "</td>";
                        str += "<td>" + person + addSign + "</td>";
                        str += "<td>" + substitute + "</td>";
                        str += "<td>" + result + "</td>";
                        str += "<td>" + updateUser + "</td>";
                        str += "<td>" + memo + "</td>";
                    }


                }
                select.DataReader_Dispose();

                bool isNotify = true;                

                string notify_sql = "";
                notify_sql = @"
                SELECT Process_Level,Process_Num,
                    CASE Process_Role
                    WHEN '01' THEN '董事會'
                    WHEN '02' THEN '直屬主管'
                    WHEN '03' THEN '部門主管'
                    WHEN '04' THEN '部門職務'
                    WHEN '05' THEN '部門成員'
                    WHEN '06' THEN '員工'
                    WHEN '07' THEN '申請人'
                    END Process_Role,
                    CASE Process_Role
                    WHEN '02' THEN (SELECT S.USD002 FROM BASUSD LEFT JOIN BASUSD S on BASUSD.USD135 = S.USD001 WHERE BASUSD.USD001 = @account )
                    WHEN '04' THEN PSN003 
	                WHEN '07' THEN (SELECT USD002 FROM BASUSD WHERE BASUSD.USD001 = @account )
                    ELSE P.USD002 END Process_Person
                FROM dk_Process
                LEFT JOIN BASUSD P ON P.USD001 = dk_Process.Process_Person
                LEFT JOIN BASPSN ON BASPSN.PSN001 = dk_Process.Process_Person
                WHERE ProcessCat_Id = @ProcessCat_Id AND Process_Type = 3 
                ORDER BY Process_id ASC";

                rowNum = 1;
                

                DB_Action notify_db = new DB_Action();
                notify_db.Paramet_cm.Clear();
                notify_db.Paramet_cm.Add("@account", apply);
                notify_db.Paramet_cm.Add("@ProcessCat_Id", processCat);
                notify_db.SQL_command = notify_sql;
                notify_db.DB_dr = notify_db.DataReaderDB_parameters(notify_db.SQL_command, notify_db.Paramet_cm);
                while (notify_db.DB_dr.Read())
                {

                    if (isNotify)
                    {
                        //通知欄
                        str += "<tr class=\"fw-bold\">";
                        str += "<th scope=\"row\">通知</th>";
                        str += "<td></td>";
                        str += "<td></td>";
                        str += "<td></td>";
                        str += "<td></td>";
                        str += "<td></td>";
                        str += "<td></td>";
                        str += "<td></td>";

                        isNotify = false;
                    }

                    string num = notify_db.DB_dr["Process_Num"].ToString();
                    string role = notify_db.DB_dr["Process_Role"].ToString();
                    string person = notify_db.DB_dr["Process_Person"].ToString();

                    str += "<tr>";
                    str += "<th scope=\"row\">" + rowNum + "<input type=\"radio\" name=\"backRadio\" class=\"d-none\" value=\"0\"></th>";
                    str += "<td>"+ num + "</td>";
                    str += "<td>"+ role + "</td>";
                    str += "<td>" + person + "</td>";

                    rowNum++;

                }

                notify_db.DataReader_Dispose();
            }
            catch (Exception e)
            {
                //str = e.Message.ToString();
                //throw;
                return "Lỗi Server: " + e.Message.ToString();
                //return "";
            }
            return str;
        }


        /// <summary>
        /// 檢查[簽核結果]
        /// </summary>
        [WebMethod]
        public static string LoadReocrdResult(Dictionary<string, string> postData)
        {
            string str = "";

            string recordId = postData.ElementAt(0).Value.ToString();

            try
            {
                string select_sql = "";
                DB_Action select = new DB_Action();
                select.Paramet_cm.Clear();
                select.Paramet_cm.Add("@Record_id", recordId);

                select_sql = @"SELECT Record_Result FROM dk_Record WHERE Record_id = @Record_id";

                select.SQL_command = select_sql;
                select.DB_dr = select.DataReaderDB_parameters(select.SQL_command, select.Paramet_cm);
                while (select.DB_dr.Read())
                {
                    string result = select.DB_dr["Record_Result"].ToString();

                    str = result;
                }
                select.DataReader_Dispose();
            }
            catch (Exception e)
            {
                str = e.Message.ToString();
                throw;
            }
            return str;
        }


        /// <summary>
        /// 載入[申請人員]可輸入欄位
        /// </summary>
        [WebMethod]
        public static List<Tuple<string, string>> GetEmployee(Dictionary<string, object> postData)
        {
            List<Tuple<string, string>> list = new List<Tuple<string, string>>();
            string d1_sql = "";
            DB_Action d1 = new DB_Action();
            d1.Paramet_cm.Clear();
            d1_sql = @"SELECT USD001,USD002 FROM BASUSD";
            d1.SQL_command = d1_sql;
            d1.DB_dr = d1.DataReaderDB_parameters(d1.SQL_command, d1.Paramet_cm);
            while (d1.DB_dr.Read())
            {
                list.Add(new Tuple<string, string>(d1.DB_dr["USD001"].ToString(), d1.DB_dr["USD002"].ToString()));
            }
            d1.DataReader_Dispose();
            return list;
        }


        ///// <summary>
        ///// 檢查[加簽]
        ///// </summary>
        //[WebMethod]
        //public static string CheckAddSign(Dictionary<string, string> postData)
        //{
        //    string str = "";
        //    try
        //    {
        //        string formId = postData.ElementAt(0).Value.ToString();
        //        string formNo = postData.ElementAt(1).Value.ToString();

        //        DB_Action select = new DB_Action();
        //        select.Paramet_cm.Clear();
        //        select.Paramet_cm.Add("@Form_Id", formId);
        //        select.Paramet_cm.Add("@Form_No", formNo);

        //        string select_sql = @"SELECT ProcessCat_AddSign FROM ProcessCat
        //        LEFT JOIN Record ON Record.ProcessCat_Id = ProcessCat.ProcessCat_id
        //        WHERE ProcessCat.Form_Id = @Form_Id AND Form_No = @Form_No
        //        GROUP BY ProcessCat_AddSign";

        //        select.SQL_command = select_sql;
        //        select.DB_dr = select.DataReaderDB_parameters(select.SQL_command, select.Paramet_cm);
        //        while (select.DB_dr.Read())
        //        {
        //            string addSign = select.DB_dr["ProcessCat_AddSign"].ToString();
        //            if (addSign == "1")
        //            {   //流程設定可加簽
        //                str = CheckRecordResule(formId, formNo);
        //            }
        //            else
        //            {   //流程設定不可加簽
        //                str = addSign;
        //            }
        //        }
        //        select.DataReader_Dispose();
        //        return str;
        //    }
        //    catch (Exception e)
        //    {
        //        return e.Message.ToString();
        //        throw;
        //    }
        //}


        ///// <summary>
        ///// 檢查[簽核紀錄]
        ///// </summary>
        //public static string CheckRecordResule(string formId, string formNo)
        //{
        //    string canAddSign = "1";
        //    try
        //    {
        //        DB_Action select = new DB_Action();
        //        select.Paramet_cm.Clear();
        //        select.Paramet_cm.Add("@Form_Id", formId);
        //        select.Paramet_cm.Add("@Form_No", formNo);

        //        string select_sql = @"SELECT Record_Result FROM Record
        //        WHERE Form_Id = @Form_Id AND Form_No = @Form_No";

        //        select.SQL_command = select_sql;
        //        select.DB_dr = select.DataReaderDB_parameters(select.SQL_command, select.Paramet_cm);
        //        while (select.DB_dr.Read())
        //        {
        //            string result = select.DB_dr["Record_Result"].ToString();

        //            if (result != "0")
        //            {   //有簽核紀錄
        //                canAddSign = "0";
        //                break;
        //            }
        //        }
        //        select.DataReader_Dispose();
        //        return canAddSign;
        //    }
        //    catch (Exception e)
        //    {
        //        return e.Message.ToString();
        //        throw;
        //    }
        //}


        /// <summary>
        /// 檢查[簽核紀錄]
        /// </summary>
        /// <param name="role">流程角色</param>
        /// <param name="formId">單別</param>
        /// <param name="person">簽核人員</param>
        public static string CheckSubstisute(string role, string formId, string person)
        {
            Now_date time_st = new Now_date();
            Set_Cookies setCookies = new Set_Cookies();
            string AGU005 = "";
            try
            {
                string select_sql = "";
                if (role == "04")
                {
                    //職務
                    select_sql = @"SELECT AGU005 FROM BASAGU
                    LEFT JOIN BASUSD ON BASUSD.USD001 = BASAGU.AGU001
                    WHERE AGU004 = @AGU004 AND AGU002 <= @today AND AGU003 >= @today AND AGU007 = 'F' AND USD006 = @person";
                }
                else if (role == "05" || role == "06")
                {
                    //部門成員、員工
                    select_sql = @"SELECT AGU005 FROM BASAGU
                    WHERE AGU004 = @AGU004 AND AGU002 <= @today AND AGU003 >= @today AND AGU007 = 'F' AND AGU001 = @person";
                }
                else if (role == "02")
                {
                    //直屬主管 先檢查是否有直屬主管
                    string select_USD_sql = @"SELECT USD135 FROM BASUSD WHERE USD001 = @USD001";

                    DB_Action select_USD = new DB_Action();
                    select_USD.Paramet_cm.Clear();
                    select_USD.Paramet_cm.Add("@USD001", setCookies.GetFromCookie("LoginUser", "Account"));
                    select_USD.SQL_command = select_USD_sql;
                    select_USD.DB_dr = select_USD.DataReaderDB_parameters(select_USD.SQL_command, select_USD.Paramet_cm);
                    while (select_USD.DB_dr.Read())
                    {
                        person = select_USD.DB_dr["USD135"].ToString();
                    }
                    select_USD.DataReader_Dispose();

                    if (person.Trim() != "")
                    {
                        select_sql = @"SELECT AGU005 FROM BASAGU
                        WHERE AGU004 = @AGU004 AND AGU002 <= @today AND AGU003 >= @today AND AGU007 = 'F' AND AGU001 = @person";
                    }
                    else
                    {
                        return "請設定直屬主管";
                    }
                }

                if (person.Trim() != "")
                {
                    DB_Action select = new DB_Action();
                    select.Paramet_cm.Clear();
                    select.Paramet_cm.Add("@person", person);
                    select.Paramet_cm.Add("@AGU004", formId);
                    select.Paramet_cm.Add("@today", time_st.NowDate_st().Replace("/", ""));
                    select.SQL_command = select_sql;
                    select.DB_dr = select.DataReaderDB_parameters(select.SQL_command, select.Paramet_cm);
                    while (select.DB_dr.Read())
                    {
                        AGU005 = select.DB_dr["AGU005"].ToString();
                    }
                    select.DataReader_Dispose();
                }

                return AGU005;
            }
            catch (Exception e)
            {
                return e.Message.ToString();
                throw;
            }
        }


        /// <summary>
        /// 檢查[是否可修改單據]
        /// </summary>
        [WebMethod]
        public static string CheckCanEdit(Dictionary<string, string> postData)
        {
            string str = "";
            try
            {
                string tableName = postData.ElementAt(0).Value.ToString();
                string formNo = postData.ElementAt(1).Value.ToString();

                DB_Action select = new DB_Action();
                select.Paramet_cm.Clear();
                select.Paramet_cm.Add("@Form_No", formNo);

                string select_sql = @"SELECT Form_State FROM " + tableName + " WHERE Form_No = @Form_No";

                select.SQL_command = select_sql;
                select.DB_dr = select.DataReaderDB_parameters(select.SQL_command, select.Paramet_cm);
                while (select.DB_dr.Read())
                {
                    string state = select.DB_dr["Form_State"].ToString();

                    str = state;
                }
                select.DataReader_Dispose();

                return str;
            }
            catch (Exception e)
            {
                return e.Message.ToString();
                throw;
            }
        }


        /// <summary>
        /// 雜項採購單-載入[採購類別]
        /// </summary>
        [WebMethod]
        public static string GetPurchaseType(Dictionary<string, string> postData)
        {
            string str = "";
            Dictionary<string, string> purchaseType = new Dictionary<string, string>();

            purchaseType.Add("001", "一般");
            purchaseType.Add("002", "一般");
            purchaseType.Add("0021", "一般");
            purchaseType.Add("0022", "一般");
            purchaseType.Add("003", "一般");
            purchaseType.Add("0031", "一般");
            purchaseType.Add("0032", "一般");
            purchaseType.Add("004", "IT");
            purchaseType.Add("0041", "IT");
            purchaseType.Add("0042", "IT");
            purchaseType.Add("0043", "IT");

            try
            {
                string USD001 = postData.ElementAt(0).Value.ToString();

                DB_Action select = new DB_Action();
                select.Paramet_cm.Clear();
                select.Paramet_cm.Add("@USD001", USD001);

                string select_sql = @"SELECT USD004 FROM BASUSD 
                WHERE USD001 = @USD001";

                select.SQL_command = select_sql;
                select.DB_dr = select.DataReaderDB_parameters(select.SQL_command, select.Paramet_cm);
                while (select.DB_dr.Read())
                {
                    string USD004 = select.DB_dr["USD004"].ToString();

                    if (purchaseType.ContainsKey(USD004))
                    {
                        str = purchaseType[USD004];
                    }

                }
                select.DataReader_Dispose();

                return str;

            }
            catch (Exception e)
            {
                return e.Message.ToString();
                throw;
            }
        }


        /// <summary>
        /// 刪除[附件]
        /// </summary>
        [WebMethod]
        public static string RemoveFile(Dictionary<string, object> postData)
        {
            string str = "";
            Now_date time_st = new Now_date(); //系統時間
            Set_Cookies setCookies = new Set_Cookies();

            SqlTransaction tn = null;
            using (SqlConnection cn = new SqlConnection(WebConfigurationManager.ConnectionStrings["DBConnectionString"].ConnectionString))
            using (SqlCommand cmd = cn.CreateCommand())
            {
                try
                {
                    cn.Open();
                    tn = cn.BeginTransaction();
                    cmd.Transaction = tn;

                    string fileId = postData.ElementAt(0).Value.ToString();

                    string select_sql = "";
                    select_sql = @"SELECT Files_NewName FROM dk_Files WHERE Files_id = @Files_id";

                    DB_Action select = new DB_Action();
                    select.SQL_command = select_sql;
                    select.Paramet_cm.Clear();
                    select.Paramet_cm.Add("@Files_id", fileId);
                    select.DB_dr = select.DataReaderDB_parameters(select.SQL_command, select.Paramet_cm);
                    while (select.DB_dr.Read())
                    {
                        string Files_NewName = select.DB_dr["Files_NewName"].ToString();

                        string filePath = HttpContext.Current.Server.MapPath("~/FileData/"); ;

                        // 檢查目標檔案是否存在
                        if (File.Exists(filePath + Files_NewName))
                        {
                            File.Delete(filePath + Files_NewName);
                        }

                    }
                    select.DataReader_Dispose();

                    string delete_str = "";
                    delete_str = "Delete FROM dk_Files WHERE Files_id = @Files_id";

                    DB_Action delete = new DB_Action();
                    delete.Paramet_cm.Clear();
                    delete.Paramet_cm.Add("@Files_id", fileId);
                    delete.SQL_command = delete_str;
                    delete.DB_dr = delete.DataReaderDB_parameters(delete.SQL_command, delete.Paramet_cm);

                    tn.Commit();
                    str = "success";
                }
                catch (Exception e)
                {
                    tn.Rollback();

                    str = e.Message.ToString();
                    throw;
                }
            }
            return str;
        }

    }
