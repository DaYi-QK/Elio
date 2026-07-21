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


    public partial class ProcessCat : System.Web.UI.Page
    {
        Now_date time_st = new Now_date(); //系統時間
        tool tools = new tool();
        string state = "";
        string id = "";
        bool itemShow = false;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
            // 1) Luôn nạp dữ liệu cho dropdown
            LoadForms();

            // 2) Nếu có id trên querystring thì chọn sẵn và nạp dữ liệu liên quan
            var idParam = Request["id"];
            if (!string.IsNullOrEmpty(idParam))
            {
                id = tools.injection(idParam.ToString(), "", 0, "", 0, 1, 1);

                FormId.Text = id;
                LoadPurchaseCat(id);
                IsEdit(id, "1");

                // Chọn đúng item, chỉ set SelectedValue khi có trong danh sách
                var li = FormNameList.Items.FindByValue(id);
                if (li != null)
                {
                    FormNameList.SelectedValue = id;
                    FormNameList.Enabled = false; // khóa dropdown khi đã có id
                }

                FormId.Style.Add("display", "none");
            }
            else
            {
                // Không có id => cho phép người dùng chọn
                FormNameList.Enabled = true;
            }
        }
        }


        /// <summary>
        /// 載入[單別]
        /// </summary>
        public void LoadForms()
        {
            try
            {
                string d1_sql = "";
                d1_sql += @" SELECT Forms_id,Forms_Name FROM dk_Forms WHERE 1=1";

                DB_Action d1 = new DB_Action();
                d1.SQL_command = d1_sql;
                d1.Paramet_cm.Clear();
                d1.DB_dr = d1.DataReaderDB_parameters(d1.SQL_command, d1.Paramet_cm);
                FormNameList.Items.Clear();
                FormNameList.Items.Add(new ListItem("請選擇", ""));
                while (d1.DB_dr.Read())
                {
                    FormNameList.Items.Add(new ListItem(d1.DB_dr["Forms_Name"].ToString(), d1.DB_dr["Forms_id"].ToString()));
                }
                d1.DataReader_Dispose();
            }
            catch (Exception e)
            {
                throw e;
            }
        }


        /// <summary>
        /// 載入[採購類別]
        /// </summary>
        /// <param name="formId">單別</param>
        public void LoadPurchaseCat(string formId)
        {
            try
            {
                string d1_st = "";
                string JS_st = "";
                //判斷是否有採購類別欄位
                string d1_sql = @"SELECT TemplateFields_Item,Forms_Table FROM dk_TemplateFields
                LEFT JOIN dk_Forms ON Forms_id = dk_TemplateFields.Form_Id
                WHERE Form_Id = @formId AND TemplateFields_Name = 'Purchase_Type'";

                Lit_PurchaseCat.Text = d1_st;
                Button_JS.Text = JS_st;

                string[] item = new string[0];

                DB_Action d1 = new DB_Action();
                d1.SQL_command = d1_sql;
                d1.Paramet_cm.Clear();
                d1.Paramet_cm.Add("@formId", formId);
                d1.DB_dr = d1.DataReaderDB_parameters(d1.SQL_command, d1.Paramet_cm);
                while (d1.DB_dr.Read())
                {
                    string purchaseCat = d1.DB_dr["TemplateFields_Item"].ToString();
                    item = purchaseCat.Split(',');
                    FormTable.Text = d1.DB_dr["Forms_Table"].ToString();
                }
                d1.DataReader_Dispose();

                //有採購類別欄位
                if (item.Length > 0)
                {
                    //判斷是否有總金額欄位
                    string d2_sql = @"SELECT TemplateFields_Item,Forms_Table FROM dk_TemplateFields
                    LEFT JOIN dk_Forms ON Forms_id = dk_TemplateFields.Form_Id
                    WHERE Form_Id = @formId AND TemplateFields_Name = 'Purchase_Total'";

                    int d2_count = 0;
                    DB_Action d2 = new DB_Action();
                    d2.SQL_command = d2_sql;
                    d2.Paramet_cm.Clear();
                    d2.Paramet_cm.Add("@formId", formId);
                    d2.DB_dr = d2.DataReaderDB_parameters(d2.SQL_command, d2.Paramet_cm);
                    while (d2.DB_dr.Read())
                    {
                        d2_count++;
                    }
                    d2.DataReader_Dispose();


                    if (d2_count > 0)
                    {
                        //有總金額欄位
                        for (int i = 0; i < item.Length; i++)
                        {
                            int count = i + 1;

                            string name = item[i];

                            d1_st += "<div class=\"processCard border border-secondary rounded-1 m-3\">";
                            d1_st += "<div class=\"card-body\">";

                            d1_st += "<div class=\"row\">";
                            d1_st += "<div class=\"col-md-6 mb-2\">";
                            d1_st += "<label for=\"\">採購類別：</label>";
                            d1_st += "<input type=\"text\" id=\"PurchaseCatName" + count + "\" name =\"PurchaseCatName\" value=\"" + name + "\" class=\"form-control form-control-sm\" disabled />";
                            d1_st += "</div>";
                            d1_st += "</div>";

                            d1_st += "<div class=\"row\">";
                            d1_st += "<p>總金額限制</p>";
                            d1_st += "<p class=\"text-danger\">如設定從 0 到 500 ，則不含 500 ；如設定從 500 到 0 ，則表示 500 以上</p>";
                            d1_st += "<p class=\"text-danger\">如無總金額限制，則輸入 0 到 0</p>";
                            d1_st += "</div>";

                            d1_st += "<div class=\"border-0 rounded-0\">";
                            d1_st += "<div id=\"table-req-" + count + "\" class=\"table-req table-responsive position-relative\">";
                            d1_st += "<button type=\"button\" id=\"tableRow-add-" + count + "\" class=\"tableRow-add btn btn-sm btn-secondary\">";
                            d1_st += "<i class=\"fas fa-plus\"></i>";
                            d1_st += "</button>";

                            d1_st += "<table id=\"table_data_" + count + "\" class=\"table table-index d-inline-flex \">";
                            d1_st += "<tbody>";

                            d1_st += LoadProcessCat(formId, name);

                            d1_st += "</tbody>";
                            d1_st += "</table>";
                            d1_st += "</div>";
                            d1_st += "</div>";
                            d1_st += "</div>";
                            d1_st += "</div>";

                            JS_st += @"
                            <script>

                            //增加列
                            $('#table-req-" + count + @"').on('click', '#tableRow-add-" + count + @"', () => {
                                let rownum = $('#table-req-" + count + @" tbody tr').length + 1;
                                let purchaseCat = $('#PurchaseCatName" + count + @"').val();
                                let lastValue = 0;

                                if (rownum > 1) {
                                    let hasValue = $('#table-req-" + count + @" tbody tr:last').find('input:eq(0)').val();
                                    lastValue = $('#table-req-" + count + @" tbody tr:last').find('input:eq(1)').val();

                                    if (hasValue == '') {
                                        alert('請輸入內容');
                                        return;
                                    }
                                    
                                    if (lastValue == '') {
                                        alert('請輸入內容');
                                        return;
                                    }
                                }

                                let newValue = parseInt(lastValue) + 1;

                                let newTr = `
                                <tr class=""d-flex align-items-center"">
                                    <td>從</td>
                                    <td>
                                        <input type=""number"" name=""range1"" value=""${newValue}"" class=""form-control form-control-sm text-end"" />
                                    </td>
                                    <td>元，到</td>
                                    <td>
                                        <input type=""number"" name=""range2"" value="""" class=""form-control form-control-sm text-end""/>
                                    </td>
                                    <td>元　設定${rownum}</td>
                                    <td>
                                        <button type = ""button"" class=""btn btn-sm btn-danger tableRow-remove"">
                                            <i class=""fas fa-minus""></i>
                                        </button>
                                    </td>
                                    <td>
                                        <input type=""hidden"" name=""purchaseCat"" value=""${purchaseCat}"" class=""form-control form-control-sm"" />
                                    </td>
                                    <td>
                                        <input type=""hidden"" name=""id"" value="""" class=""form-control form-control-sm"" />
                                    </td>
                                </tr>
                                    `;

                                $('#table-req-" + count + @" tbody').append(newTr);
                                $('#table-req-" + count + @" tbody tr:last input').eq(0).focus();
                            });

                            //刪除列
                            $('#table-req-" + count + @"').on('click', 'button.tableRow-remove', function () {
                                $(this).closest('tr').remove();
                            });
                            </script>";

                        }
                    }
                    else
                    {
                        //無總金額欄位
                        for (int i = 0; i < item.Length; i++)
                        {
                            int count = i + 1;

                            string name = item[i];

                            d1_st += "<div class=\"processCard border border-secondary rounded-1 m-3\">";
                            d1_st += "<div class=\"card-body\">";

                            d1_st += "<div class=\"row\">";
                            d1_st += "<div class=\"col-md-6 mb-2\">";
                            d1_st += "<label for=\"\">採購類別：</label>";
                            d1_st += "<input type=\"text\" id=\"PurchaseCatName" + count + "\" name =\"PurchaseCatName\" value=\"" + name + "\" class=\"form-control form-control-sm\" disabled />";
                            d1_st += "</div>";
                            d1_st += "</div>";

                            d1_st += "<div id=\"table-req-" + count + "\" class=\"table-req table-responsive position-relative\">";
                            d1_st += "<table id=\"table_data_" + count + "\" class=\"table table-index d-inline-flex \">";
                            d1_st += "<tbody>";

                            d1_st += "<tr class=\"d-none\">";
                            d1_st += "<td>從</td>";
                            d1_st += "<td>";
                            d1_st += "<input type=\"number\" name=\"range1\" value=\"0\" class=\"form-control form-control-sm text-end\"/>";
                            d1_st += "</td>";
                            d1_st += "<td>元，到</td>";
                            d1_st += "<td>";
                            d1_st += "<input type=\"number\" name=\"range2\" value=\"0\" class=\"form-control form-control-sm text-end\"/>";
                            d1_st += "</td>";
                            d1_st += "<td>元　設定</td>";
                            d1_st += "<td>";
                            d1_st += "<button type = \"button\" class=\"btn btn-sm btn-danger tableRow-remove\">";
                            d1_st += "<i class=\"fas fa-minus\"></i>";
                            d1_st += "</button>";
                            d1_st += "</td>";
                            d1_st += "<td>";
                            d1_st += "<input type=\"hidden\" name=\"purchaseCat\" value=\"" + name + "\" class=\"form-control form-control-sm\"/>";
                            d1_st += "</td>";
                            d1_st += "<td>";
                            d1_st += "<input type=\"hidden\" name=\"id\" value=\"\" class=\"form-control form-control-sm\" />";
                            d1_st += "</td>";
                            d1_st += "</tr>";

                            d1_st += "</tbody>";
                            d1_st += "</table>";
                            d1_st += "</div>";

                            d1_st += "</div>";
                            d1_st += "</div>";
                        }
                    }

                    Lit_PurchaseCat.Text = d1_st;
                    Button_JS.Text = JS_st;
                }
                else
                {
                    //無採購類別欄位
                    string d3_sql = @"SELECT Forms_Table FROM dk_Forms WHERE Forms_id = @formId";

                    DB_Action d3 = new DB_Action();
                    d3.SQL_command = d3_sql;
                    d3.Paramet_cm.Clear();
                    d3.Paramet_cm.Add("@formId", formId);
                    d3.DB_dr = d3.DataReaderDB_parameters(d3.SQL_command, d3.Paramet_cm);
                    while (d3.DB_dr.Read())
                    {
                        FormTable.Text = d3.DB_dr["Forms_Table"].ToString();
                    }
                    d3.DataReader_Dispose();

                    //判斷是否有總金額欄位
                    string d2_sql = @"SELECT TemplateFields_Item,Forms_Table FROM dk_TemplateFields
                    LEFT JOIN dk_Forms ON Forms_id = dk_TemplateFields.Form_Id
                    WHERE Form_Id = @formId AND TemplateFields_Name = 'Purchase_Total'";

                    int d2_count = 0;
                    DB_Action d2 = new DB_Action();
                    d2.SQL_command = d2_sql;
                    d2.Paramet_cm.Clear();
                    d2.Paramet_cm.Add("@formId", formId);
                    d2.DB_dr = d2.DataReaderDB_parameters(d2.SQL_command, d2.Paramet_cm);
                    while (d2.DB_dr.Read())
                    {
                        d2_count++;
                    }
                    d2.DataReader_Dispose();


                    if (d2_count > 0)
                    {
                        //有總金額欄位
                        int count = 1;

                        d1_st += "<div class=\"processCard border border-secondary rounded-1 m-3\">";
                        d1_st += "<div class=\"card-body\">";

                        d1_st += "<div class=\"row\">";
                        d1_st += "<div class=\"col-md-6 mb-2\" style=\"display:none;\">";
                        d1_st += "<label for=\"\">採購類別：</label>";
                        d1_st += "<input type=\"text\" id=\"PurchaseCatName" + count + "\" name =\"PurchaseCatName\" value=\"\" class=\"form-control form-control-sm\" disabled />";
                        d1_st += "</div>";
                        d1_st += "</div>";

                        d1_st += "<div class=\"row\">";
                        d1_st += "<p>總金額限制</p>";
                        d1_st += "<p class=\"text-danger\">如設定從 0 到 500 ，則不含 500 ；如設定從 500 到 0 ，則表示 500 以上</p>";
                        d1_st += "<p class=\"text-danger\">如無總金額限制，則輸入 0 到 0</p>";
                        d1_st += "</div>";

                        d1_st += "<div class=\"border-0 rounded-0\">";
                        d1_st += "<div id=\"table-req-" + count + "\" class=\"table-req table-responsive position-relative\">";
                        d1_st += "<button type=\"button\" id=\"tableRow-add-" + count + "\" class=\"tableRow-add btn btn-sm btn-secondary\">";
                        d1_st += "<i class=\"fas fa-plus\"></i>";
                        d1_st += "</button>";

                        d1_st += "<table id=\"table_data_" + count + "\" class=\"table table-index d-inline-flex \">";
                        d1_st += "<tbody>";

                        d1_st += LoadProcessCat(formId, "");

                        d1_st += "</tbody>";
                        d1_st += "</table>";
                        d1_st += "</div>";
                        d1_st += "</div>";
                        d1_st += "</div>";
                        d1_st += "</div>";

                        JS_st += @"
                        <script>

                        //增加列
                        $('#table-req-" + count + @"').on('click', '#tableRow-add-" + count + @"', () => {
                            let rownum = $('#table-req-" + count + @" tbody tr').length + 1;

                            let purchaseCat = $('#PurchaseCatName" + count + @"').val();

                            if (rownum > 1) {
                                let hasValue = $('#table-req-" + count + @" tbody tr:last').find('input:eq(0)').val();
                                if (hasValue == '') {
                                    alert('請輸入內容');
                                    return;
                                }
                            }

                            let newTr = `
                            <tr class=""d-flex align-items-center"">
                                <td>從</td>
                                <td>
                                    <input type=""number"" name=""range1"" value="""" class=""form-control form-control-sm text-end"" />
                                </td>
                                <td>元，到</td>
                                <td>
                                    <input type=""number"" name=""range2"" value="""" class=""form-control form-control-sm text-end""/>
                                </td>
                                <td>元　設定${rownum}</td>
                                <td>
                                    <button type = ""button"" class=""btn btn-sm btn-danger tableRow-remove"">
                                        <i class=""fas fa-minus""></i>
                                    </button>
                                </td>
                                <td>
                                    <input type=""hidden"" name=""purchaseCat"" value=""${purchaseCat}"" class=""form-control form-control-sm"" />
                                </td>
                                <td>
                                    <input type=""hidden"" name=""id"" value="""" class=""form-control form-control-sm"" />
                                </td>
                            </tr>
                                `;

                            $('#table-req-" + count + @" tbody').append(newTr);
                            $('#table-req-" + count + @" tbody tr:last input').eq(0).focus();
                        });

                        //刪除列
                        $('#table-req-" + count + @"').on('click', 'button.tableRow-remove', function () {
                            $(this).closest('tr').remove();
                        });
                        </script>";

                    }
                    else
                    {
                        //無總金額欄位
                        int count = 1;


                        d1_st += "<div class=\"processCard border border-secondary rounded-1 m-3\" style=\"display:none;\">";
                        d1_st += "<div class=\"card-body\">";

                        d1_st += "<div class=\"row\">";
                        d1_st += "<div class=\"col-md-6 mb-2\">";
                        d1_st += "<label for=\"\">採購類別：</label>";
                        d1_st += "<input type=\"text\" id=\"PurchaseCatName" + count + "\" name =\"PurchaseCatName\" value=\"\" class=\"form-control form-control-sm\" disabled />";
                        d1_st += "</div>";
                        d1_st += "</div>";

                        d1_st += "<div id=\"table-req-" + count + "\" class=\"table-req table-responsive position-relative\">";
                        d1_st += "<table id=\"table_data_" + count + "\" class=\"table table-index d-inline-flex \">";
                        d1_st += "<tbody>";

                        d1_st += "<tr class=\"d-none\">";
                        d1_st += "<td>從</td>";
                        d1_st += "<td>";
                        d1_st += "<input type=\"number\" name=\"range1\" value=\"0\" class=\"form-control form-control-sm text-end\"/>";
                        d1_st += "</td>";
                        d1_st += "<td>元，到</td>";
                        d1_st += "<td>";
                        d1_st += "<input type=\"number\" name=\"range2\" value=\"0\" class=\"form-control form-control-sm text-end\"/>";
                        d1_st += "</td>";
                        d1_st += "<td>元　設定</td>";
                        d1_st += "<td>";
                        d1_st += "<button type = \"button\" class=\"btn btn-sm btn-danger tableRow-remove\">";
                        d1_st += "<i class=\"fas fa-minus\"></i>";
                        d1_st += "</button>";
                        d1_st += "</td>";
                        d1_st += "<td>";
                        d1_st += "<input type=\"hidden\" name=\"purchaseCat\" value=\"\" class=\"form-control form-control-sm\"/>";
                        d1_st += "</td>";
                        d1_st += "<td>";
                        d1_st += "<input type=\"hidden\" name=\"id\" value=\"\" class=\"form-control form-control-sm\" />";
                        d1_st += "</td>";
                        d1_st += "</tr>";

                        d1_st += "</tbody>";
                        d1_st += "</table>";
                        d1_st += "</div>";

                        d1_st += "</div>";
                        d1_st += "</div>";
                    }
                }

                Lit_PurchaseCat.Text = d1_st;
                Button_JS.Text = JS_st;
            }
            catch (Exception e)
            {

                throw e;
            }
        }


        /// <summary>
        /// 載入[流程類別]
        /// </summary>
        /// <param name="formId">單別</param>
        /// <param name="purchase">採購類別</param>
        public string LoadProcessCat(string formId, string purchase)
        {
            string returnStr = "";
            try
            {
                string d1_st = "";
                string d1_sql = @"SELECT * FROM dk_ProcessCat WHERE Form_Id = @formId AND ProcessCat_Purchase = @purchase ORDER BY ProcessCat_id";

                int d1_count = 0;
                DB_Action d1 = new DB_Action();
                d1.SQL_command = d1_sql;
                d1.Paramet_cm.Clear();
                d1.Paramet_cm.Add("@formId", formId);
                d1.Paramet_cm.Add("@purchase", purchase);
                d1.DB_dr = d1.DataReaderDB_parameters(d1.SQL_command, d1.Paramet_cm);
                while (d1.DB_dr.Read())
                {
                    d1_count++;
                    string id = d1.DB_dr["ProcessCat_id"].ToString();
                    string range1 = d1.DB_dr["ProcessCat_Range1"].ToString();
                    string range2 = d1.DB_dr["ProcessCat_Range2"].ToString();

                    d1_st += "<tr class=\"d-flex align-items-center\">";
                    d1_st += "<td>從</td>";
                    d1_st += "<td>";
                    d1_st += "<input type=\"number\" name=\"range1\" value=\"" + range1 + "\" class=\"form-control form-control-sm text-end\"/>";
                    d1_st += "</td>";
                    d1_st += "<td>元，到</td>";
                    d1_st += "<td>";
                    d1_st += "<input type=\"number\" name=\"range2\" value=\"" + range2 + "\" class=\"form-control form-control-sm text-end\"/>";
                    d1_st += "</td>";
                    d1_st += "<td>元　設定" + d1_count + "</td>";
                    d1_st += "<td>";
                    d1_st += "<button type = \"button\" class=\"btn btn-sm btn-danger tableRow-remove\">";
                    d1_st += "<i class=\"fas fa-minus\"></i>";
                    d1_st += "</button>";
                    d1_st += "</td>";
                    d1_st += "<td>";
                    d1_st += "<input type=\"hidden\" name=\"purchaseCat\" value=\"" + purchase + "\" class=\"form-control form-control-sm\"/>";
                    d1_st += "</td>";
                    d1_st += "<td>";
                    d1_st += "<input type=\"hidden\" name=\"id\" value=\"" + id + "\" class=\"form-control form-control-sm\" />";
                    d1_st += "</td>";
                    d1_st += "</tr>";

                    returnStr = d1_st;
                }
                d1.DataReader_Dispose();
            }
            catch (Exception e)
            {
                returnStr = e.Message.ToString();
                throw;
            }
            return returnStr;
        }


        /// <summary>
        /// 更新[流程類別]修改狀態
        /// </summary>
        /// <param name="id">單別</param>
        /// <param name="status">狀態</param>
        [WebMethod]
        public static void IsEdit(string id, string status)
        {
            try
            {
                string d1_sql = @"UPDATE dk_ProcessCat SET Is_Edit = @Is_Edit WHERE Form_Id = @formId";

                DB_Action d1 = new DB_Action();
                d1.SQL_command = d1_sql;
                d1.Paramet_cm.Clear();
                d1.Paramet_cm.Add("@formId", id);
                d1.Paramet_cm.Add("@Is_Edit", status);
                d1.DB_dr = d1.DataReaderDB_parameters(d1.SQL_command, d1.Paramet_cm);
            }
            catch (Exception e)
            {
                throw e;
            }
        }


        /// <summary>
        /// 切換[單別]載入採購類別
        /// </summary>
        protected void FormNameList_SelectedIndexChanged(object sender, EventArgs e)
        {
            string formId = FormNameList.SelectedValue.ToString();
            LoadPurchaseCat(formId);
        }


        /// <summary>
        /// [流程類別]存檔
        /// </summary>
        [WebMethod]
        public static string SaveProcess(Dictionary<string, object> postData)
        {
            Now_date time_st = new Now_date(); //系統時間
            Set_Cookies setCookies = new Set_Cookies();

            try
            {
                string formId = postData.Values.First().ToString();
                string formTable = postData.ElementAt(1).Value.ToString();
                var jsonData = new JavaScriptSerializer().Serialize(postData.Values.Last());
                string returnStr = "";

                //將JSON轉為JArray
                JArray arrayData = JArray.Parse(jsonData);


                if (arrayData.Count > 0)
                {
                    //有採購類別
                    for (int i = 0; i < arrayData.Count; i++)
                    {
                        string id = arrayData[i]["id"].ToString();
                        string purchaseCat = arrayData[i]["purchaseCat"].ToString();
                        string range1 = arrayData[i]["range1"].ToString();
                        string range2 = arrayData[i]["range2"].ToString();

                        string d1_sql = "";
                        DB_Action d1 = new DB_Action();
                        d1.Paramet_cm.Clear();
                        d1.Paramet_cm.Add("@id", id);
                        d1.Paramet_cm.Add("@ProcessCat_Name", formTable + "_" + (i + 1));
                        d1.Paramet_cm.Add("@Form_Id", formId);
                        d1.Paramet_cm.Add("@ProcessCat_Purchase", purchaseCat);
                        d1.Paramet_cm.Add("@ProcessCat_Range1", range1);
                        d1.Paramet_cm.Add("@ProcessCat_Range2", range2);
                        d1.Paramet_cm.Add("@ProcessCat_AddSign", "0");
                        d1.Paramet_cm.Add("@Is_Edit", "0");
                        d1.Paramet_cm.Add("@ProcessCat_CreateDate", time_st.Now_st());
                        d1.Paramet_cm.Add("@ProcessCat_Update_User", setCookies.GetFromCookie("LoginUser", "Account"));
                        d1.Paramet_cm.Add("@ProcessCat_UpdateDate", time_st.Now_st());

                        if (id == "")
                        {
                            d1_sql = @"
                            INSERT INTO dk_ProcessCat
                                   (ProcessCat_Name
                                   ,Form_Id
                                   ,ProcessCat_Purchase
                                   ,ProcessCat_Range1
                                   ,ProcessCat_Range2
                                   ,ProcessCat_AddSign
                                   ,Is_Edit
                                   ,ProcessCat_CreateDate
                                   ,ProcessCat_Update_User
                                   ,ProcessCat_UpdateDate)
                             VALUES
                                   (@ProcessCat_Name
                                   ,@Form_Id
                                   ,@ProcessCat_Purchase
                                   ,@ProcessCat_Range1
                                   ,@ProcessCat_Range2
                                   ,@ProcessCat_AddSign
                                   ,@Is_Edit
                                   ,@ProcessCat_CreateDate
                                   ,@ProcessCat_Update_User
                                   ,@ProcessCat_UpdateDate)";

                            d1.SQL_command = d1_sql;
                            d1.DB_dr = d1.DataReaderDB_parameters(d1.SQL_command, d1.Paramet_cm);

                            returnStr = "新增成功";
                        }
                        else
                        {
                            d1_sql = @"
                            UPDATE dk_ProcessCat SET 
                                ProcessCat_Name = @ProcessCat_Name
                                ,Form_Id = @Form_Id
                                ,ProcessCat_Purchase = @ProcessCat_Purchase
                                ,ProcessCat_Range1 = @ProcessCat_Range1
                                ,ProcessCat_Range2 = @ProcessCat_Range2
                                ,Is_Edit = @Is_Edit
                                ,ProcessCat_Update_User = @ProcessCat_Update_User
                                ,ProcessCat_UpdateDate = @ProcessCat_UpdateDate
                            WHERE ProcessCat_id = @id";

                            d1.SQL_command = d1_sql;
                            d1.DB_dr = d1.DataReaderDB_parameters(d1.SQL_command, d1.Paramet_cm);
                        }
                    }
                }
                else
                {
                    if (!CheckRepeat(formId))
                    {
                        //無採購類別
                        string d1_sql = "";
                        DB_Action d1 = new DB_Action();
                        d1.Paramet_cm.Clear();
                        d1.Paramet_cm.Add("@ProcessCat_Name", formTable + "_1");
                        d1.Paramet_cm.Add("@Form_Id", formId);
                        d1.Paramet_cm.Add("@ProcessCat_Purchase", "");
                        d1.Paramet_cm.Add("@ProcessCat_Range1", "");
                        d1.Paramet_cm.Add("@ProcessCat_Range2", "");
                        d1.Paramet_cm.Add("@ProcessCat_AddSign", "0");
                        d1.Paramet_cm.Add("@Is_Edit", "0");
                        d1.Paramet_cm.Add("@ProcessCat_CreateDate", time_st.Now_st());
                        d1.Paramet_cm.Add("@ProcessCat_Update_User", setCookies.GetFromCookie("LoginUser", "Account"));
                        d1.Paramet_cm.Add("@ProcessCat_UpdateDate", time_st.Now_st());

                        d1_sql = @"
                        INSERT INTO dk_ProcessCat
                                (ProcessCat_Name
                                ,Form_Id
                                ,ProcessCat_Purchase
                                ,ProcessCat_Range1
                                ,ProcessCat_Range2
                                ,ProcessCat_AddSign
                                ,Is_Edit
                                ,ProcessCat_CreateDate
                                ,ProcessCat_Update_User
                                ,ProcessCat_UpdateDate)
                            VALUES
                                (@ProcessCat_Name
                                ,@Form_Id
                                ,@ProcessCat_Purchase
                                ,@ProcessCat_Range1
                                ,@ProcessCat_Range2
                                ,@ProcessCat_AddSign
                                ,@Is_Edit
                                ,@ProcessCat_CreateDate
                                ,@ProcessCat_Update_User
                                ,@ProcessCat_UpdateDate)";

                        d1.SQL_command = d1_sql;
                        d1.DB_dr = d1.DataReaderDB_parameters(d1.SQL_command, d1.Paramet_cm);

                        returnStr = "新增成功";
                    }
                }

                if (DeleteIsEdit(formId) == "success")
                {
                    returnStr = "更新成功";
                }
                else
                {
                    returnStr = "更新失敗";
                }

                return returnStr;

            }
            catch (Exception e)
            {
                return e.ToString();
            }

        }


        /// <summary>
        /// 檢查無採購類別[流程類別]是否重複
        /// </summary>
        /// <param name="formId">單別</param>
        public static bool CheckRepeat(string formId)
        {
            bool isRepeat = false;

            string d1_sql = "";
            d1_sql = "SELECT COUNT(*)count FROM dk_ProcessCat WHERE Form_Id=@formId";

            DB_Action d1 = new DB_Action();
            d1.Paramet_cm.Clear();
            d1.Paramet_cm.Add("@formId", formId);
            d1.SQL_command = d1_sql;
            d1.DataReaderDB_parameters(d1.SQL_command, d1.Paramet_cm);
            while (d1.DB_dr.Read())
            {
                if (d1.DB_dr["count"].ToString() != "0")
                    isRepeat = true;
            }
            d1.DataReader_Dispose();

            return isRepeat;
        }


        /// <summary>
        /// 刪除[流程類別]
        /// </summary>
        /// <param name="formId">單別</param>
        public static string DeleteIsEdit(string formId)
        {
            string str = "";
            try
            {
                string d1_sql = "";
                d1_sql = "DELETE dk_ProcessCat WHERE Is_Edit=1 AND Form_Id=@formId";

                DB_Action d1 = new DB_Action();
                d1.Paramet_cm.Clear();
                d1.Paramet_cm.Add("@formId", formId);
                d1.SQL_command = d1_sql;
                d1.DataReaderDB_parameters(d1.SQL_command, d1.Paramet_cm);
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
        /// 刪除[採購類別]
        /// </summary>
        [WebMethod]
        public static string DeletePurchase(Dictionary<string, string> postData)
        {
            Now_date time_st = new Now_date(); //系統時間

            try
            {
                string id = postData.Values.First().ToString();
                string returnStr = "";

                string d1_sql = "";
                DB_Action d1 = new DB_Action();
                d1.Paramet_cm.Clear();
                d1.Paramet_cm.Add("@id", id);

                d1_sql = @"DELETE FROM dk_PurchaseCat WHERE PurchaseCat_id = @id";

                d1.SQL_command = d1_sql;
                d1.DB_dr = d1.DataReaderDB_parameters(d1.SQL_command, d1.Paramet_cm);
                returnStr = "刪除成功";

                return returnStr;
            }
            catch (Exception e)
            {
                return e.ToString();
            }

        }
    }
