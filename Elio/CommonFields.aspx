<%@ Page Language="C#" AutoEventWireup="true" CodeFile="CommonFields.aspx.cs" Inherits="CommonFields" %>

<%@ Register Src="~/WUC_Style.ascx" TagPrefix="uc1" TagName="WUC_Style" %>
<%@ Register Src="~/WUC_BottomJs.ascx" TagPrefix="uc1" TagName="WUC_BottomJs" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title>奧林巴斯</title>
    <uc1:WUC_Style runat="server" ID="WUC_Style" />

    <%--packed multi language--%>
    <script src="https://unpkg.com/jquery@3.6.0/dist/jquery.min.js"></script>
    <script src="https://unpkg.com/i18next@21.6.14/i18next.min.js"></script>
    <script src="https://unpkg.com/jquery-i18next@1.2.1/dist/umd/jquery-i18next.min.js"></script>
    <script src="https://unpkg.com/i18next-http-backend@1.4.5/i18nextHttpBackend.min.js"></script>
    <%--packed multi language--%>

    
</head>
<body>
    <form id="form1" runat="server">
        <div class="container-fluid h-100 d-flex flex-column p-0 custom-wrap">
            <%--<uc1:WUC_Header runat="server" ID="WUC_Header" />--%>

            <article class="wrapper">
                <%--<uc1:WUC_LeftMenu runat="server" ID="WUC_LeftMenu" />--%>

                <div class="wrap-right">
                    <div class="card cards card-inner">
                        <div class="card-body p-0">
                            <div class="container-fluid">
                                <%--<div class="btngroup">
                                    <a class="custom-btn" href="index.aspx" role="button">首頁</a>
                                    <a class="custom-btn btn-1" href="#" role="button">雜項請購單<div class="btn del-item-btn"><i class="fas fa-times"></i></div>
                                    </a>
                                    <a class="custom-btn btn-1" href="#" role="button">國內出差請款<div class="btn del-item-btn"><i class="fas fa-times"></i></div>
                                    </a>
                                    <a class="custom-btn btn-1" href="#" role="button">ERP權限申請表<div class="btn del-item-btn"><i class="fas fa-times"></i></div>
                                    </a>
                                    <a class="custom-btn btn-1" href="#" role="button">海外出差費用簽呈<div class="btn del-item-btn"><i class="fas fa-times"></i></div>
                                    </a>
                                </div>--%>
                            </div>

                            <div class="d-flex flex-row mb-3 custom-btn-group">
                                <div class="px-2">
                                    <button type="button" id="btn_save" class="btn btn-outline-secondary">
                                        <img src="images/save.png" width="20" /><span data-i18n="save">存檔</span>
                                    </button>
                                    <%--<img src="images/save.png" alt="save" width="20" />
                                    <a id="btn_save" href="javascript:void(0)">存檔</a>--%>
                                </div>
                                <div class="px-2">
                                    <button type="button" id="btn_refresh" class="btn btn-outline-secondary">
                                        <img src="images/sync.png" width="20" /><span data-i18n="reorganize">重整</span>
                                    </button>
                                    <%--<img src="images/sync.png" alt="sync" width="20" />
                                    <a id="btn_refresh" href="javascript:void(0)">重整</a>--%>
                                </div>
                            </div>

                            <div class="card border-0 rounded-0">
                                <div class="card-header rounded-0 custom-card text-center">
                                    <span data-i18n="sfs">共用欄位設定</span>
                                </div>
                                <div class="card-body">
                                    <div id="table-req-1" class="table-responsive position-relative sw-thin">
                                        <button type="button" id="tableRow-add-1" class="btn btn-sm btn-secondary">
                                            <i class="fas fa-plus"></i>
                                        </button>
                                        <table id="table_data-1" class="table table-index">
                                            <thead>
                                                <tr>
                                                    <th data-i18n="serial_no">          序號          </th>
                                                    <th data-i18n="actions"></th>
                                                    <th data-i18n="custom_field_label"> 自訂欄位標題　　</th>
                                                    <th data-i18n="custom_field_name">  自訂欄位名稱　　</th>
                                                    <th data-i18n="mapped_table_name">  對應資料表名稱  </th>
                                                    <th data-i18n="display_order">      顯示順序        </th>
                                                    <th data-i18n="enabled">            是否啟用        </th>
                                                    <th data-i18n="required">           是否必填        </th>
                                                    <th data-i18n="control_type">       控制項類型       </th>
                                                    <th data-i18n="data_type">          資料類型        </th>
                                                    <th data-i18n="field_length">       欄位長度        </th>
                                                    <th data-i18n="decimal_places">     小數位數        </th>
                                                    <th data-i18n="default_value">      預設值　　　      </th>
                                                    <th data-i18n="validation_rule">    驗證規則            </th>
                                                    <th data-i18n="validation_message"> 驗證規則提示訊息    </th>
                                                    <th data-i18n="custom_field_options">自訂欄位選項　　　　</th>
                                                    <th data-i18n="notes">              備註　　　　　　　　</th>
                                                    <th></th>
                                                </tr>
                                            </thead>
                                            <tbody>
                                                <asp:Literal ID="Lit_Fields" runat="server"></asp:Literal>
                                            </tbody>
                                        </table>
                                    </div>
                                </div>
                            </div>

                            <div class="card border-0 rounded-0">
                                <div class="card-header rounded-0 custom-card text-center">
                                    <span data-i18n="cfs">運算公式設定</span>
                                </div>
                                <div class="card-body">
                                    <div id="table-req-2" class="table-responsive position-relative">
                                        <button type="button" id="tableRow-add-2" class="btn btn-sm btn-secondary">
                                            <i class="fas fa-plus"></i>
                                        </button>
                                        <table id="table_data-2" class="table table-index">
                                            <thead>
                                                <tr>
                                                    <th data-i18n="serial_no">序號</th>
                                                    <th data-i18n="actions"></th>
                                                    <th data-i18n="custom_field_label">自訂欄位標題</th>
                                                    <th data-i18n="custom_field_name">自訂欄位名稱</th>
                                                    <th data-i18n="header_or_detail">單頭/單身</th>
                                                    <th data-i18n="formula">公式</th>
                                                    <th data-i18n="notes">備註</th>
                                                    <th></th>
                                                </tr>
                                            </thead>
                                            <tbody>
                                                <asp:Literal ID="Lit_Formula" runat="server"></asp:Literal>
                                            </tbody>
                                        </table>
                                    </div>
                                </div>
                            </div>

                        </div>
                    </div>
                </div>
                <%--<uc1:WUC_Msginfo runat="server" ID="WUC_Msginfo" />--%>
            </article>
            <%--<uc1:WUC_Footer runat="server" ID="WUC_Footer" />--%>
        </div>
    </form>
</body>
</html>

<uc1:WUC_BottomJs runat="server" ID="WUC_BottomJs" />

<script>

    let fieldsTitleArray = [];
    $(document).ready(function () {

        $('.fieldsTitle').each(function () {
            fieldsTitleArray.push($(this).val());
        });
    });


    //控制項類型
    $(document).on('change', ".selectType", function () {
        let type = $(this).val();

        var tr = $(this).closest("tr");//get row

        switch (type) {
            case "1": {//TextBox
                tr.find("td:eq(9) select").prop('disabled', false);//資料類型
                tr.find("td:eq(13) input").prop('disabled', false);//驗證規則
                tr.find("td:eq(14) input").prop('disabled', false);//驗證規則提示訊息
                tr.find("td:eq(15) input").prop('disabled', true);//自訂欄位選項

                tr.find("td:eq(15) input").val("");//清空自訂欄位選項
                break;
            }
            case "2": {//RadioBox
                tr.find("td:eq(9) select").prop('disabled', true);//資料類型
                tr.find("td:eq(9) select").val("1");
                tr.find("td:eq(13) input").prop('disabled', true);//驗證規則
                tr.find("td:eq(14) input").prop('disabled', true);//驗證規則提示訊息
                tr.find("td:eq(15) input").prop('disabled', false);//自訂欄位選項
                break;
            }
            case "3": {//CheckBox
                tr.find("td:eq(9) select").prop('disabled', true);//資料類型
                tr.find("td:eq(9) select").val("1");
                tr.find("td:eq(13) input").prop('disabled', true);//驗證規則
                tr.find("td:eq(14) input").prop('disabled', true);//驗證規則提示訊息
                tr.find("td:eq(15) input").prop('disabled', false);//自訂欄位選項
                break;
            }
            case "4": {//Textarea
                tr.find("td:eq(9) select").prop('disabled', true);//資料類型
                tr.find("td:eq(9) select").val("1");
                tr.find("td:eq(13) input").prop('disabled', true);//驗證規則
                tr.find("td:eq(14) input").prop('disabled', true);//驗證規則提示訊息
                tr.find("td:eq(15) input").prop('disabled', true);//自訂欄位選項
                break;
            }
            case "5": {//Select
                tr.find("td:eq(9) select").prop('disabled', true);//資料類型
                tr.find("td:eq(9) select").val("1");
                tr.find("td:eq(13) input").prop('disabled', true);//驗證規則
                tr.find("td:eq(14) input").prop('disabled', true);//驗證規則提示訊息
                tr.find("td:eq(15) input").prop('disabled', false);//自訂欄位選項
                break;
            }

            default:
                break
        }

    });

    //資料類型
    $(document).on('change', ".selectDataType", function () {

        let type = $(this).val();
        var tr = $(this).closest("tr");//get row

        switch (type) {
            case "1": {//文字
                tr.find("td:eq(10) input").prop('disabled', false);//欄位長度
                tr.find("td:eq(11) input").prop('disabled', true);//小數位數
                tr.find("td:eq(12) input").removeClass('text-end');//預設值
                tr.find("td:eq(12) input").val("");
                tr.find("td:eq(12) input").removeAttr("onkeyup");//移除事件
                break;
            }
            case "2": {//數字
                tr.find("td:eq(10) input").prop('disabled', false);//欄位長度
                tr.find("td:eq(11) input").prop('disabled', false);//小數位數
                tr.find("td:eq(12) input").addClass('text-end');//預設值
                tr.find("td:eq(12) input").val("");
                tr.find("td:eq(12) input").attr("onkeyup", "value=value.replace(/[^0-9]/g,'')");//新增事件
                break;
            }
            case "3": {//日期
                tr.find("td:eq(10) input").prop('disabled', true);//欄位長度
                tr.find("td:eq(11) input").prop('disabled', true);//小數位數
                tr.find("td:eq(12) input").removeClass('text-end');//預設值
                tr.find("td:eq(12) input").val("");
                tr.find("td:eq(12) input").removeAttr("onkeyup");//移除事件
                break;
            }
            case "4": {//日期+時間
                tr.find("td:eq(10) input").prop('disabled', true);//欄位長度
                tr.find("td:eq(11) input").prop('disabled', true);//小數位數
                tr.find("td:eq(12) input").removeClass('text-end');//預設值
                tr.find("td:eq(12) input").val("");
                tr.find("td:eq(12) input").removeAttr("onkeyup");//移除事件
                break;
            }
            default:
                break
        }
    });

    //產生共用欄位datalist
    function dataListInit() {
        let postData = { "": "" };
        let fieldsList = [];
        $.ajax({
            type: "POST",
            url: "TemplateFields_add.aspx/GetCommonFields",
            data: JSON.stringify({ 'postData': postData }),
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (result) {
                fieldsList = result.d;
                //console.log(fieldsList);
                $('#dataList').empty();
                fieldsList.forEach(function (item) {
                    $("#dataList").append($("<option>").attr('value', item["Item1"]).text(item["Item2"]));
                });
            },
            error: (function (e) {
                console.log(e);
            })
        });
    }

    //載入共用欄位
    $(document).on('change', ".fieldsTitle", function () {

        let title = $(this).val();

        for (var i = 0; i < fieldsTitleArray.length; i++) {

            if (fieldsTitleArray[i] == title) {
                alert("此欄位公式已存在");
                $(this).val('');
                return;
            }
        }

        let tr = $(this).closest("tr");

        if (title == '') {
            tr.find("td:eq(3) input").val('');//name
            tr.find("td:eq(4) input").val('');//formula
            tr.find("td:eq(5) input").val('');//memo

            fieldsTitleArray = [];
            $('.fieldsTitle').each(function () {
                if ($(this).val() != '')
                    fieldsTitleArray.push($(this).val());
            });
        }
        else {

            fieldsTitleArray.push(title);
        }

        let postData = { "postData": title };

        $.ajax({
            type: "POST",
            url: "TemplateFields_add.aspx/LoadCommonFields",
            data: JSON.stringify({ 'postData': postData }),
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (result) {
                //console.log(result.d.length);

                if (result.d.length > 0) {
                    tr.find("td:eq(3) input").val(result.d[1]);//name
                }
            },
            error: (function (e) {
                console.log(e);
            })
        });

    });


    /********************************/


    //共用欄位序號
    function rowsLength_1() {
        let index = 1;
        var num;
        $('.num-1').each(function () {
            num = $(this).html(index++);
        });
    }

    //共用欄位增加列
    $('#tableRow-add-1').click(function () {
        //event.preventDefault();
        let rownum = $('#table-req-1 tbody tr').length + 1;

        if (rownum > 1) {
            let title = $('#table-req-1 tbody tr:last').find('input:eq(1)').val();
            let name = $('#table-req-1 tbody tr:last').find('input:eq(2)').val();

            if (title == "") {
                alert('請輸入自訂欄位標題');
                return;
            } else if (name == "") {
                alert('請輸入自訂欄位名稱');
                return;
            }
        }

        let newTr = `
        <tr>
            <td class="num-1">${rownum}</td>
            <td><input class="form-control form-control-sm" type="hidden"/></td>
            <td><input class="form-control form-control-sm" type="text"/></td>
            <td><input class="form-control form-control-sm" type="text" title="請輸入大小寫英文、底線" onChange="value=value.replace(/[^A-Za-z_]/g,'').replace(/^_*/,'')"/></td>
            <td><input class="form-control form-control-sm" type="text" title="請輸入大小寫英文、底線" onChange="value=value.replace(/[^A-Za-z_]/g,'').replace(/^_*/,'')"/></td>
            <td><input class="form-control form-control-sm text-end" type="text" value="${rownum}" onkeyup="value=value.replace(/[^0-9]/g,'')"/></td>
            <td>
                <select>
                    <option value="1">啟用</option>
                    <option value="0">停用</option>
                </select>
            </td>
            <td>
                <select>
                    <option value="1">是</option>
                    <option value="0">否</option>
                </select>
            </td>
            <td>
                <select class="selectType">
	                <option value="1">單行輸入框(TextBox)</option>
	                <option value="2">選項按鈕(Radio)</option>
	                <option value="3">核取方塊(Checkbox)</option>
	                <option value="4">多行輸入框(Textarea)</option>
	                <option value="5">下拉選項(Select)</option>
                </select>
            </td>
            <td>
                <select class="selectDataType">
                    <option value="1">文字</option>
                    <option value="2">數字</option>
                    <option value="3">日期</option>
                    <option value="4">日期+時間</option>
                </select>
            </td>
            <td><input class="form-control form-control-sm text-end" type="text" placeholder="0:不限制" onkeyup="value=value.replace(/[^0-9]/g,'')"/></td>
            <td><input class="form-control form-control-sm text-end" type="text" value="0" onkeyup="value=value.replace(/[^0-9]/g,'')" disabled/></td>
            <td><input class="form-control form-control-sm text-end" type="text"/></td>
            <td><input class="form-control form-control-sm" type="text"/></td>
            <td><input class="form-control form-control-sm" type="text"/></td>
            <td><input class="form-control form-control-sm" type="text" placeholder="請使用,區隔" disabled/></td>
            <td><input class="form-control form-control-sm" type="text"/></td>
            <td>
                <button type = "button" class="btn btn-sm btn-danger tableRow-remove">
                <i class="fas fa-minus"></i>
                </button>
            </td>
        </tr>
            `;

        $('#table-req-1 tbody').append(newTr);
        $('#table-req-1 tbody tr:last input').eq(1).focus();
        rowsLength_1();
    });

    //共用欄位刪除列
    $("#table-req-1").on('click', 'button.tableRow-remove', function () {
        $(this).closest('tr').remove();
        rowsLength_1();
    });


    /********************************/


    //運算欄位序號
    function rowsLength_2() {
        let index = 1;
        var num;
        $('.num-2').each(function () {
            num = $(this).html(index++);
        });
    }

    //運算欄位增加列
    $('#tableRow-add-2').click(function () {
        //event.preventDefault();
        let rownum = $('#table-req-2 tbody tr').length + 1;

        if (rownum > 1) {
            let title = $('#table-req-2 tbody tr:last').find('input:eq(1)').val();
            let name = $('#table-req-2 tbody tr:last').find('input:eq(2)').val();

            if (title == "") {
                alert('請輸入自訂欄位標題');
                return;
            } else if (name == "") {
                alert('請輸入自訂欄位名稱');
                return;
            }
        }

        let newTr = `
        <tr>
            <td class="num-2">${rownum}</td>
            <td><input class="form-control form-control-sm" type="hidden"/></td>
            <td>
                <input list="dataList" class="form-control form-control-sm fieldsTitle" type="text"/>
                <datalist id="dataList">
                </datalist>
            </td>
            <td><input class="form-control form-control-sm" type="text" disabled/></td>
            <td>
                <select>
                    <option value="1">單頭</option>
                    <option value="2">單身</option>
                </select>
            </td>
            <td><input class="form-control form-control-sm" type="text"/></td>
            <td><input class="form-control form-control-sm" type="text"/></td>
            <td>
                <button type = "button" class="btn btn-sm btn-danger tableRow-remove">
                <i class="fas fa-minus"></i>
                </button>
            </td>
        </tr>
            `;

        $('#table-req-2 tbody').append(newTr);
        $('#table-req-2 tbody tr:last input').eq(1).focus();
        rowsLength_2();
        dataListInit();

    });

    //運算欄位刪除列
    $("#table-req-2").on('click', 'button.tableRow-remove', function () {
        $(this).closest('tr').remove();
        rowsLength_2();

        fieldsTitleArray = [];
        $('.fieldsTitle').each(function () {
            if ($(this).val() != '')
                fieldsTitleArray.push($(this).val());
        });
    });


    //存檔
    $('#btn_save').click(function () {

        var dataRows1 = [];
        var canSave = true;
        //loop through tr
        $('#table-req-1 tbody tr').each(function () {
            var obj = {} //create obj
            //add value to it
            obj["id"] = $(this).find("td:eq(1) input").val();
            obj["title"] = $(this).find("td:eq(2) input").val();
            obj["name"] = $(this).find("td:eq(3) input").val();
            obj["table"] = $(this).find("td:eq(4) input").val();
            obj["ord"] = $(this).find("td:eq(5) input").val();
            obj["isWork"] = $(this).find("td:eq(6) select").val();
            obj["required"] = $(this).find("td:eq(7) select").val();
            obj["type"] = $(this).find("td:eq(8) select").val();
            obj["dataType"] = $(this).find("td:eq(9) select").val();
            obj["max"] = $(this).find("td:eq(10) input").val();
            obj["decimal"] = $(this).find("td:eq(11) input").val();
            obj["default"] = $(this).find("td:eq(12) input").val();
            obj["rule"] = $(this).find("td:eq(13) input").val();
            obj["tips"] = $(this).find("td:eq(14) input").val();
            obj["item"] = $(this).find("td:eq(15) input").val();
            obj["memo"] = $(this).find("td:eq(16) input").val();

            if (obj["title"] == "") {
                alert("自訂欄位標題不可為空");
                canSave = false;
            } else if (obj["name"] == "") {
                alert("自訂欄位名稱不可為空");
                canSave = false;
            }
            dataRows1.push(obj) //push obj to array
        });
        if (!canSave) return;

        var dataRows2 = [];
        var canSave = true;
        $('#table-req-2 tbody tr').each(function () {
            var obj = {} //create obj
            //add value to it
            obj["id"] = $(this).find("td:eq(1) input").val();
            obj["title"] = $(this).find("td:eq(2) input").val();
            obj["name"] = $(this).find("td:eq(3) input").val();
            obj["type"] = $(this).find("td:eq(4) select").val();
            obj["formula"] = $(this).find("td:eq(5) input").val();
            obj["memo"] = $(this).find("td:eq(6) input").val();

            if (obj["title"] == "") {
                alert("自訂欄位標題不可為空");
                canSave = false;
            } else if (obj["name"] == "") {
                alert("自訂欄位名稱不可為空");
                canSave = false;
            }
            dataRows2.push(obj) //push obj to array
        });
        if (!canSave) return;

        //console.log(JSON.stringify(dataRows));

        var postData = { dataRow1: dataRows1, dataRow2: dataRows2 };

        //console.log(postData);

        $.ajax({
            type: "POST",
            url: "CommonFields.aspx/Save",
            data: JSON.stringify({ 'postData': postData }),
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (result) {

                if (result.d.includes("成功")) {
                    alert(result.d);
                    window.location.href = "CommonFields.aspx";
                } else {
                    alert(result.d)
                    console.log(result.d)
                }
            },
            error: (function (e) {
                alert("失敗");
                console.log(e);
            })
        });
    });

    //重整
    $('#btn_refresh').click(function () {
        document.location.reload();
    });

</script>

<%--multi language--%>
<script>
    function getCookie(name) {
        var match = document.cookie.match(new RegExp('(^| )' + name + '=([^;]+)'));
        if (match) return match[2];
        return null;
    }


    var savedLang = getCookie("lang") || "en"; // default: en

    i18next
        .use(i18nextHttpBackend)
        .init({
            lng: savedLang,
            debug: true,
            fallbackLng: 'en',
            backend: {
                loadPath: '/locales/{{lng}}/CommonFields.json'
            }
        }, function (err, t) {
            jqueryI18next.init(i18next, $);
            console.log("i18next current lang:", i18next.language); // ✅ Đặt ở đây
            updateContent(); // dịch toàn trang + cập nhật label
        });

    function updateContent() {
        $('[data-i18n]').localize();
        //$('#btnSearch').val(i18next.t('Query'));  // áp dụng JSON giữ nguyên asp:Button
    }
</script>
<%--multi language--%>
