<%@ Page Language="C#" AutoEventWireup="true" CodeFile="TemplateFields.aspx.cs" Inherits="TemplateFields" %>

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

                                <div class="row">
                                    <div class="col-md-9 mb-2">
                                        <div class="pt-2 d-flex custom-btn-group">
                                            <div class="me-2">
                                                <button type="button" id="btn_browse" onclick="location.href='/TemplateFields_List.aspx'" class="btn btn-outline-secondary">
                                                    <img src="images/browse-b.png" width="20" /><span data-i18n="browse">瀏覽</span>
                                                </button>
                                            </div>

                                            <div class="me-2">
                                                <button type="button" id="btn_save" class="btn btn-outline-secondary">
                                                    <img src="images/save.png" width="20" /><span data-i18n="archive">存檔</span>
                                                </button>
                                            </div>

                                            <div class="me-2">
                                                <button type="button" id="btn_refresh" class="btn btn-outline-secondary">
                                                    <img src="images/sync.png" width="20" /><span data-i18n="reorganize">重整</span>
                                                </button>
                                            </div>

                                        </div>
                                    </div>
                                </div>

                                <div class="row">
                                    <div class="col-md-6 mb-10 flex-head">
                                        <label for="" data-i18n="doc_type">單別：</label>
                                        <asp:TextBox ID="FormName" runat="server" CssClass="form-control form-control-sm" Enabled="False"></asp:TextBox>
                                    </div>

                                    <div class="col-md-6 mb-10 flex-head">
                                        <label for="" data-i18n="table_name">資料表名稱：</label>
                                        <asp:TextBox ID="TableName" runat="server" CssClass="form-control form-control-sm" Enabled="False"></asp:TextBox>
                                        <asp:TextBox ID="FormId" runat="server" Enabled="False"></asp:TextBox>
                                    </div>
                                </div>

                                <div class="row">
                                    <div class="col-md-6 mb-10 flex-head">
                                        <label for="" data-i18n="main_category">主目錄類別：</label>
                                        <asp:DropDownList ID="Category1" CssClass="form-select form-select-sm d-inline-block" runat="server" AutoPostBack="True" OnSelectedIndexChanged="Category1_SelectedIndexChanged"></asp:DropDownList>
                                    </div>

                                    <div class="col-md-6 mb-10 flex-head">
                                        <label for="" data-i18n="sub_category">次目錄類別：</label>
                                        <asp:DropDownList ID="Category2" CssClass="form-select form-select-sm d-inline-block" runat="server"></asp:DropDownList>
                                    </div>
                                </div>

                                <div class="row">
                                    <div class="col-md-6 mb-10 flex-head">
                                        <label for="" data-i18n="importance">重要性：</label>
                                        <asp:DropDownList ID="Importance" runat="server" CssClass="form-select form-select-sm d-inline-block">
                                            <asp:ListItem Value="" data-i18n="please_select">請選擇</asp:ListItem>
                                            <asp:ListItem Value="1" data-i18n="low">低</asp:ListItem>
                                            <asp:ListItem Value="2" Selected="True" data-i18n="normal">普通</asp:ListItem>
                                            <asp:ListItem Value="3" data-i18n="high">高</asp:ListItem>
                                        </asp:DropDownList>
                                    </div>
                                </div>

                                <div class="row">
                                    <div class="col-md-12 mb-10 flex-head">
                                        <label for="" data-i18n="custom_subject">自訂主旨：</label>
                                        <asp:TextBox ID="Subject" runat="server" MaxLength="200"></asp:TextBox>
                                        <asp:CheckBox ID="ck_subject" runat="server" CssClass="ms-2" Text="不使用自訂主旨"></asp:CheckBox>
                                    </div>
                                </div>

                                <div class="row">

                                    <div class="col-md-12 mb-10 flex-head">
                                        <label for="" data-i18n="notes">備註：</label>
                                        <asp:TextBox ID="Memo" CssClass="form-control form-control-sm" runat="server" TextMode="MultiLine"></asp:TextBox>
                                    </div>
                                </div>

                            </div>

                            <div class="card border-0 rounded-0">
                                <div class="card-header rounded-0 custom-card text-center">
                                    <span data-i18n="single_head">單頭</span>
                                </div>
                                <div class="card-body">
                                    <div id="table-req-1" class="table-responsive position-relative">
                                        <button type="button" id="tableRow-add-1" class="btn btn-sm btn-secondary">
                                            <i class="fas fa-plus"></i>
                                        </button>
                                        <table id="table_data_1" class="table table-index">
                                            <thead>
                                                <tr>
                                                    <th data-i18n="serial_number">序號</th>
                                                    <th></th>
                                                    <%--id--%>
                                                    <%--<th data-i18n="primary_key">主鍵</th>--%>
                                                    <th data-i18n="custom_field_title">自訂欄位標題</th>
                                                    <th data-i18n="custom_field_name">自訂欄位名稱</th>
                                                    <th data-i18n="display_order">顯示順序</th>
                                                    <th data-i18n="is_enabled">是否啟用</th>
                                                    <th data-i18n="is_required">是否必填</th>
                                                    <th data-i18n="control_type">控制項類型</th>
                                                    <th data-i18n="data_type">資料類型</th>
                                                    <th data-i18n="field_length">欄位長度</th>
                                                    <th data-i18n="decimal_places">小數位數</th>
                                                    <th data-i18n="default_value">預設值</th>
                                                    <th data-i18n="is_editable">是否可編輯</th>
                                                    <th data-i18n="validation_rule">驗證規則</th>
                                                    <th data-i18n="validation_message">驗證規則提示訊息</th>
                                                    <th data-i18n="custom_field_options">自訂欄位選項</th>
                                                    <th data-i18n="notes">備註</th>
                                                    <th></th>
                                                    <%--button--%>
                                                </tr>
                                            </thead>
                                            <tbody>
                                                <asp:Literal ID="Lit_Header" runat="server"></asp:Literal>
                                            </tbody>
                                        </table>
                                    </div>
                                </div>
                            </div>

                            <div class="card border-0 rounded-0">
                                <div class="card-header rounded-0 custom-card p-0">
                                    <div class="cardTab">
                                        <span class="cardTab_Text" data-i18n="single">單身</span>
                                    </div>
                                </div>
                                <div class="card-body">
                                    <div id="table-req-2" class="table-responsive position-relative">
                                        <button type="button" id="tableRow-add-2" class="btn btn-sm btn-secondary">
                                            <i class="fas fa-plus"></i>
                                        </button>
                                        <table id="table_data_2" class="table table-index">
                                            <thead>
                                                <tr>
                                                    <th data-i18n="serial_number">序號</th>
                                                    <th></th>
                                                    <%--id--%>
                                                    <%--<th data-i18n="primary_key">主鍵</th>--%>
                                                    <th data-i18n="custom_field_title">自訂欄位標題</th>
                                                    <th data-i18n="custom_field_name">自訂欄位名稱</th>
                                                    <th data-i18n="display_order">顯示順序</th>
                                                    <th data-i18n="is_enabled">是否啟用</th>
                                                    <th data-i18n="is_required">是否必填</th>
                                                    <th data-i18n="control_type">控制項類型</th>
                                                    <th data-i18n="data_type">資料類型</th>
                                                    <th data-i18n="field_length">欄位長度</th>
                                                    <th data-i18n="decimal_places">小數位數</th>
                                                    <th data-i18n="default_value">預設值</th>
                                                    <th data-i18n="is_editable">是否可編輯</th>
                                                    <th data-i18n="validation_rule">驗證規則</th>
                                                    <th data-i18n="validation_message">驗證規則提示訊息</th>
                                                    <th data-i18n="custom_field_options">自訂欄位選項</th>
                                                    <th data-i18n="notes">備註</th>

                                                    <th></th>
                                                    <%--button--%>
                                                </tr>
                                            </thead>
                                            <tbody>
                                                <asp:Literal ID="Lit_Body" runat="server"></asp:Literal>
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

<link href="/plugins/jQuery-tagEditor/css/jquery.tag-editor.css" rel="stylesheet" type="text/css" />
<script src="/plugins/jQuery-tagEditor/js/jquery.caret.min.js"></script>
<script src="/plugins/jQuery-tagEditor/js/jquery.tag-editor.min.js"></script>

<script>
    $(document).ready(function () {

        //主旨
        var source = [];
        var formId = $("#FormId").val();
        var postData = { formId: formId };

        $.ajax({
            type: "POST",
            url: "TemplateFields.aspx/GetSubjectFields",
            data: JSON.stringify({ 'postData': postData }),
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (result) {
                source = result.d;

                $("#Subject").tagEditor({
                    maxTags: 99, //限制Tag數量
                    delimiter: ', ',
                    forceLowercase: false, //是否強制小寫 false:不要強制
                    sortable: true, //是否可排序 true:可排序
                    removeDuplicates: false,

                    autocomplete: {
                        delay: 0, // show suggestions immediately
                        position: { collision: 'flip' }, // automatic menu position up/down
                        source: source
                    },

                    //placeholder: '請輸入選項',
                });
            },
            error: (function (e) {
                console.log(e);
            })
        });

        $("#ck_subject").on('click', function () {
            if ($("#ck_subject").is(":checked")) {
                // Remove all tags
                var tags = $('#Subject').tagEditor('getTags')[0].tags;
                for (i = 0; i < tags.length; i++) {
                    $('#Subject').tagEditor('removeTag', tags[i]);
                }
                $(".tag-editor").css("pointer-events", "none");
                $("#ck_subject").focus();
            } else {
                $(".tag-editor").css("pointer-events", "");
            }
        });

        // ===== 必填 ↔ 可編輯：khởi tạo cho các dòng đã render =====
        $('#table-req-1 tbody tr, #table-req-2 tbody tr').each(function () {
            syncRequiredAndEditable($(this));
        });
    });

    // ===== Helper: 同步「是否必填」與「是否可編輯」 trong cùng 1 dòng =====
    function syncRequiredAndEditable(tr) {
        // 注意：dùng chỉ số theo code gốc: td:eq(6) = 是否必填, td:eq(12) = 是否可編輯
        var $req = tr.find('td:eq(6) select');
        var $edit = tr.find('td:eq(12) select');

        if ($req.length === 0 || $edit.length === 0) return;

        var required = ($req.val() === '1'); // 1=是, 0=否
        if (required) {
            $edit.val('1'); // 可編輯
            $edit.find('option[value="0"]').prop('disabled', true); // khóa 不可編輯
        } else {
            $edit.find('option[value="0"]').prop('disabled', false); // mở lại 不可編輯
            // giữ nguyên lựa chọn hiện tại của người dùng
        }
    }

    // Khi đổi 「是否必填」 → đồng bộ 「是否可編輯」
    $(document).on(
        'change',
        '#table-req-1 tbody tr td:nth-child(7) select, #table-req-2 tbody tr td:nth-child(7) select',
        function () {
            syncRequiredAndEditable($(this).closest('tr'));
        }
    );

    // Khi đổi 「是否可編輯」 trong khi 「是否必填」=是 → ngăn chọn 不可編輯
    $(document).on(
        'change',
        '#table-req-1 tbody tr td:nth-child(13) select, #table-req-2 tbody tr td:nth-child(13) select',
        function () {
            var tr = $(this).closest('tr');
            var required = tr.find('td:nth-child(7) select').val();
            if (required === '1' && $(this).val() === '0') {
                $(this).val('1'); // revert về 可編輯
            }
        }
    );

    //控制項類型
    $(document).on('change', ".selectType", function () {
        let type = $(this).val();
        var tr = $(this).closest("tr");//get row

        switch (type) {
            case "1": {//TextBox
                tr.find("td:eq(8) select").prop('disabled', false);//資料類型
                tr.find("td:eq(13) input").prop('disabled', false);//驗證規則
                tr.find("td:eq(14) input").prop('disabled', false);//驗證規則提示訊息
                tr.find("td:eq(15) input").prop('disabled', true);//自訂欄位選項
                tr.find("td:eq(15) input").val("");//清空自訂欄位選項
                break;
            }
            case "2": {//RadioBox
                tr.find("td:eq(8) select").prop('disabled', true);//資料類型
                tr.find("td:eq(8) select").val("1");
                tr.find("td:eq(13) input").prop('disabled', true);//驗證規則
                tr.find("td:eq(14) input").prop('disabled', true);//驗證規則提示訊息
                tr.find("td:eq(15) input").prop('disabled', false);//自訂欄位選項
                break;
            }
            case "3": {//CheckBox
                tr.find("td:eq(8) select").prop('disabled', true);//資料類型
                tr.find("td:eq(8) select").val("1");
                tr.find("td:eq(13) input").prop('disabled', true);//驗證規則
                tr.find("td:eq(14) input").prop('disabled', true);//驗證規則提示訊息
                tr.find("td:eq(15) input").prop('disabled', false);//自訂欄位選項
                break;
            }
            case "4": {//Textarea
                tr.find("td:eq(8) select").prop('disabled', true);//資料類型
                tr.find("td:eq(8) select").val("1");
                tr.find("td:eq(13) input").prop('disabled', true);//驗證規則
                tr.find("td:eq(14) input").prop('disabled', true);//驗證規則提示訊息
                tr.find("td:eq(15) input").prop('disabled', true);//自訂欄位選項
                break;
            }
            case "5": {//Select
                tr.find("td:eq(8) select").prop('disabled', true);//資料類型
                tr.find("td:eq(8) select").val("1");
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
                tr.find("td:eq(9) input").prop('disabled', false);//欄位長度
                tr.find("td:eq(10) input").prop('disabled', true);//小數位數
                tr.find("td:eq(11) input").removeClass('text-end');//預設值
                tr.find("td:eq(11) input").val("");
                tr.find("td:eq(11) input").removeAttr("onkeyup");//移除事件
                break;
            }
            case "2": {//數字
                tr.find("td:eq(9) input").prop('disabled', false);//欄位長度
                tr.find("td:eq(10) input").prop('disabled', false);//小數位數
                tr.find("td:eq(11) input").addClass('text-end');//預設值
                tr.find("td:eq(11) input").val("");
                tr.find("td:eq(11) input").attr("onkeyup", "value=value.replace(/[^0-9]/g,'')");//新增事件
                break;
            }
            case "3": {//日期
                tr.find("td:eq(9) input").prop('disabled', true);//欄位長度
                tr.find("td:eq(10) input").prop('disabled', true);//小數位數
                tr.find("td:eq(11) input").removeClass('text-end');//預設值
                tr.find("td:eq(11) input").val("");
                tr.find("td:eq(11) input").removeAttr("onkeyup");//移除事件
                break;
            }
            case "4": {//日期+時間
                tr.find("td:eq(9) input").prop('disabled', true);//欄位長度
                tr.find("td:eq(10) input").prop('disabled', true);//小數位數
                tr.find("td:eq(11) input").removeClass('text-end');//預設值
                tr.find("td:eq(11) input").val("");
                tr.find("td:eq(11) input").removeAttr("onkeyup");//移除事件
                break;
            }
            default:
                break
        }
    });

    //紀錄原本欄位長度
    $(".inputMax").focusin(function () {
        $(this).data('oldMaxValue', $(this).val());
    });

    //判斷舊欄位長度與新欄位長度
    $(".inputMax").change(function () {
        let oldMaxValue = parseInt($(this).data('oldMaxValue'));
        let newValue = $(this).val();

        if (oldMaxValue != 0 && newValue < oldMaxValue) {
            alert("欄位長度不可縮短");
            $(this).val(oldMaxValue);
        }
    });

    //產生共用欄位datalist
    function dataListInit() {
        let postData = { "": "" };
        let fieldsList = [];
        $.ajax({
            type: "POST",
            url: "TemplateFields.aspx/GetCommonFields",
            data: JSON.stringify({ 'postData': postData }),
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (result) {
                fieldsList = result.d;
                //console.log(fieldsList);
                $('#dataList-1').empty();
                $('#dataList-2').empty();
                fieldsList.forEach(function (item) {
                    $("#dataList-1").append($("<option>").attr('value', item["Item1"]).text(item["Item2"]));
                    $("#dataList-2").append($("<option>").attr('value', item["Item1"]).text(item["Item2"]));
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
        let postData = { "postData": title };
        let tr = $(this).closest("tr");

        $.ajax({
            type: "POST",
            url: "TemplateFields.aspx/LoadCommonFields",
            data: JSON.stringify({ 'postData': postData }),
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (result) {
                //console.log(result.d.length);

                if (result.d.length > 0) {
                    tr.find("td:eq(3) input").val(result.d[1]);//name
                    tr.find("td:eq(4) input").val(result.d[2]);//ord
                    tr.find("td:eq(5) select").val(result.d[3]);//isWork
                    tr.find("td:eq(6) select").val(result.d[4]);//required
                    tr.find("td:eq(7) select").val(result.d[5]);//type
                    tr.find("td:eq(8) select").val(result.d[6]);//datatype
                    tr.find("td:eq(9) input").val(result.d[7]);//max
                    tr.find("td:eq(10) input").val(result.d[8]);//deciaml
                    tr.find("td:eq(11) input").val(result.d[9]);//default
                    tr.find("td:eq(12) select").val("1");//canEdit
                    tr.find("td:eq(13) input").val(result.d[10]);//rule
                    tr.find("td:eq(14) input").val(result.d[11]);//tips
                    tr.find("td:eq(15) input").val(result.d[12]);//item

                    //控制項類型
                    switch (result.d[5]) {
                        case "1": {//TextBox
                            tr.find("td:eq(8) select").prop('disabled', false);//資料類型
                            tr.find("td:eq(13) input").prop('disabled', false);//驗證規則
                            tr.find("td:eq(14) input").prop('disabled', false);//驗證規則提示訊息
                            tr.find("td:eq(15) input").prop('disabled', true);//自訂欄位選項
                            tr.find("td:eq(14) input").val("");//清空自訂欄位選項
                            break;
                        }
                        case "2": {//RadioBox
                            tr.find("td:eq(8) select").prop('disabled', true);//資料類型
                            tr.find("td:eq(8) select").val("1");
                            tr.find("td:eq(13) input").prop('disabled', true);//驗證規則
                            tr.find("td:eq(14) input").prop('disabled', true);//驗證規則提示訊息
                            tr.find("td:eq(15) input").prop('disabled', false);//自訂欄位選項
                            break;
                        }
                        case "3": {//CheckBox
                            tr.find("td:eq(8) select").prop('disabled', true);//資料類型
                            tr.find("td:eq(8) select").val("1");
                            tr.find("td:eq(13) input").prop('disabled', true);//驗證規則
                            tr.find("td:eq(14) input").prop('disabled', true);//驗證規則提示訊息
                            tr.find("td:eq(15) input").prop('disabled', false);//自訂欄位選項
                            break;
                        }
                        case "4": {//Textarea
                            tr.find("td:eq(8) select").prop('disabled', true);//資料類型
                            tr.find("td:eq(8) select").val("1");
                            tr.find("td:eq(13) input").prop('disabled', true);//驗證規則
                            tr.find("td:eq(14) input").prop('disabled', true);//驗證規則提示訊息
                            tr.find("td:eq(15) input").prop('disabled', true);//自訂欄位選項
                            break;
                        }
                        case "5": {//Select
                            tr.find("td:eq(8) select").prop('disabled', true);//資料類型
                            tr.find("td:eq(8) select").val("1");
                            tr.find("td:eq(13) input").prop('disabled', true);//驗證規則
                            tr.find("td:eq(14) input").prop('disabled', true);//驗證規則提示訊息
                            tr.find("td:eq(15) input").prop('disabled', false);//自訂欄位選項
                            break;
                        }
                        default:
                            break
                    }

                    //資料類型
                    switch (result.d[6]) {
                        case "1": {//文字
                            tr.find("td:eq(9) input").prop('disabled', false);//欄位長度
                            tr.find("td:eq(10) input").prop('disabled', true);//小數位數
                            tr.find("td:eq(11) input").removeClass('text-end');//預設值
                            tr.find("td:eq(11) input").val("");
                            tr.find("td:eq(11) input").removeAttr("onkeyup");//移除事件
                            break;
                        }
                        case "2": {//數字
                            tr.find("td:eq(9) input").prop('disabled', false);//欄位長度
                            tr.find("td:eq(10) input").prop('disabled', false);//小數位數
                            tr.find("td:eq(11) input").addClass('text-end');//預設值
                            tr.find("td:eq(11) input").val("");
                            tr.find("td:eq(11) input").attr("onkeyup", "value=value.replace(/[^0-9]/g,'')");//新增事件
                            break;
                        }
                        case "3": {//日期
                            tr.find("td:eq(9) input").prop('disabled', true);//欄位長度
                            tr.find("td:eq(10) input").prop('disabled', true);//小數位數
                            tr.find("td:eq(11) input").removeClass('text-end');//預設值
                            tr.find("td:eq(11) input").val("");
                            tr.find("td:eq(11) input").removeAttr("onkeyup");//移除事件
                            break;
                        }
                        case "4": {//日期+時間
                            tr.find("td:eq(9) input").prop('disabled', true);//欄位長度
                            tr.find("td:eq(10) input").prop('disabled', true);//小數位數
                            tr.find("td:eq(11) input").removeClass('text-end');//預設值
                            tr.find("td:eq(11) input").val("");
                            tr.find("td:eq(11) input").removeAttr("onkeyup");//移除事件
                            break;
                        }
                        default:
                            break
                    }

                    // >>> đảm bảo ràng buộc sau khi đổ dữ liệu
                    syncRequiredAndEditable(tr);
                }
            },
            error: (function (e) {
                console.log(e);
            })
        });
    });

    /********************************/

    //單頭序號
    function rowsLength_1() {
        let index = 1;
        var num;
        $('.num-1').each(function () {
            num = $(this).html(index++);
        });
    }

    //單頭增加列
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
            <td>
                <input list="dataList-1" class="form-control form-control-sm fieldsTitle" type="text"/>
                <datalist id="dataList-1"></datalist>
            </td>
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
                    <option value="5">時間</option>
                </select>
            </td>
            <td><input class="form-control form-control-sm text-end" type="text" placeholder="0:不限制" onkeyup="value=value.replace(/[^0-9]/g,'')"/></td>
            <td><input class="form-control form-control-sm text-end" type="text" value="0" onkeyup="value=value.replace(/[^0-9]/g,'')" disabled/></td>
            <td><input class="form-control form-control-sm text-end" type="text"/></td>
            <td>
                <select class="selectCanEdit">
                   <option value="1">可編輯</option>
                   <option value="0">不可編輯</option>
                </select>
            </td>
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
        dataListInit();

        // Áp dụng ràng buộc ngay cho dòng mới
        syncRequiredAndEditable($('#table-req-1 tbody tr:last'));
    });

    //單頭刪除列
    $("#table-req-1").on('click', 'button.tableRow-remove', function () {
        $(this).closest('tr').remove();
        rowsLength_1();
    });

    /********************************/

    //單身序號
    function rowsLength_2() {
        let index = 1;
        var num;
        $('.num-2').each(function () {
            num = $(this).html(index++);
        });
    }

    //單身增加列
    $('#table-req-2').on('click', '#tableRow-add-2', () => {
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
                <input list="dataList-2" class="form-control form-control-sm fieldsTitle" type="text"/>
                <datalist id="dataList-2"></datalist>
            </td>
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
	                <option value="5">下拉選項(Select)</option>
                </select>
            </td>
            <td>
                <select class="selectDataType">
                    <option value="1">文字</option>
                    <option value="2">數字</option>
                    <option value="3">日期</option>
                    <option value="4">日期+時間</option>
                    <option value="5">時間</option>
                </select>
            </td>
            <td><input class="form-control form-control-sm text-end" type="text" placeholder="0:不限制" onkeyup="value=value.replace(/[^0-9]/g,'')"/></td>
            <td><input class="form-control form-control-sm text-end" type="text" value="0" onkeyup="value=value.replace(/[^0-9]/g,'')" disabled/></td>
            <td><input class="form-control form-control-sm" type="text"/></td>
            <td>
                <select class="selectCanEdit">
                   <option value="1">可編輯</option>
                   <option value="0">不可編輯</option>
                </select>
            </td>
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

        $('#table-req-2 tbody').append(newTr);
        $('#table-req-2 tbody tr:last input').eq(1).focus();
        rowsLength_2();
        dataListInit();

        // Áp dụng ràng buộc ngay cho dòng mới
        syncRequiredAndEditable($('#table-req-2 tbody tr:last'));
    });

    //單身刪除列
    $("#table-req-2").on('click', 'button.tableRow-remove', function () {
        $(this).closest('tr').remove();
        rowsLength_2();
    });

    /********************************/

    //存檔
    $('#btn_save').click(function () {

        let formName = $('#FormName').val();
        if (formName == '') {
            alert("單別不可為空");
            return;
        }
        let formId = $('#FormId').val();
        let cat1 = $('#Category1').val();
        let cat2 = $('#Category2').val();

        let formTable = $('#TableName').val();
        let subject = $('#Subject').val();
        let noSubject = $('#ck_subject:checked').val();

        if (noSubject == 'on') {
            noSubject = '1';//不使用自訂主旨
        }
        else {
            noSubject = '0';
        }
        let importance = $('#Importance').val();
        let formMemo = $('#Memo').val();

        var dataRows = [];
        var error = false;

        // 單頭 loop
        $('#table-req-1 tbody tr').each(function () {
            var obj = {} //create obj
            obj['id'] = $(this).find('td:eq(1) input').val();
            obj['title'] = $(this).find('td:eq(2) input').val();
            obj['name'] = $(this).find('td:eq(3) input').val();
            obj['ord'] = $(this).find('td:eq(4) input').val();
            obj['isWork'] = $(this).find('td:eq(5) select').val();
            obj['required'] = $(this).find('td:eq(6) select').val();
            obj['type'] = $(this).find('td:eq(7) select').val();
            obj['dataType'] = $(this).find('td:eq(8) select').val();
            obj['max'] = $(this).find('td:eq(9) input').val();
            obj['decimal'] = $(this).find('td:eq(10) input').val();
            obj['default'] = $(this).find('td:eq(11) input').val();
            obj['canEdit'] = $(this).find('td:eq(12) select').val();
            obj['rule'] = $(this).find('td:eq(13) input').val();
            obj['tips'] = $(this).find('td:eq(14) input').val();
            obj['item'] = $(this).find('td:eq(15) input').val();
            obj['memo'] = $(this).find('td:eq(16) input').val();
            obj['formType'] = '1';

            // hard-guard: 必填=是 thì buộc 可編輯=可編輯
            if (obj['required'] === '1') {
                obj['canEdit'] = '1';
            }

            if (obj['title'] == '') {
                alert('自訂欄位標題不可為空');
                error = true;
            } else if (obj['name'] == '') {
                alert('自訂欄位名稱不可為空');
                error = true;
            }
            dataRows.push(obj)
        });

        if (error) return;

        // 單身 loop
        $('#table-req-2 tbody tr').each(function () {
            var obj = {} //create obj
            obj['id'] = $(this).find('td:eq(1) input').val();
            obj['title'] = $(this).find('td:eq(2) input').val();
            obj['name'] = $(this).find('td:eq(3) input').val();
            obj['ord'] = $(this).find('td:eq(4) input').val();
            obj['isWork'] = $(this).find('td:eq(5) select').val();
            obj['required'] = $(this).find('td:eq(6) select').val();
            obj['type'] = $(this).find('td:eq(7) select').val();
            obj['dataType'] = $(this).find('td:eq(8) select').val();
            obj['max'] = $(this).find('td:eq(9) input').val();
            obj['decimal'] = $(this).find('td:eq(10) input').val();
            obj['default'] = $(this).find('td:eq(11) input').val();
            obj['canEdit'] = $(this).find('td:eq(12) select').val();
            obj['rule'] = $(this).find('td:eq(13) input').val();
            obj['tips'] = $(this).find('td:eq(14) input').val();
            obj['item'] = $(this).find('td:eq(15) input').val();
            obj['memo'] = $(this).find('td:eq(16) input').val();
            obj['formType'] = '2';

            // hard-guard: 必填=是 thì buộc 可編輯=可編輯
            if (obj['required'] === '1') {
                obj['canEdit'] = '1';
            }

            if (obj['title'] == '') {
                alert('自訂欄位標題不可為空');
                error = true;
            } else if (obj['name'] == '') {
                alert('自訂欄位名稱不可為空');
                error = true;
            } else if (obj['type'] == '' || obj['type'] == null) {
                alert('控制項類型不可為空');
                error = true;
            }
            dataRows.push(obj)
        });

        if (error) return;

        var postData = { formId: formId, formTable: formTable, cat1: cat1, cat2: cat2, subject: subject, noSubject: noSubject, importance: importance, formMemo: formMemo, dataRow: dataRows };

        $.ajax({
            type: "POST",
            url: "TemplateFields.aspx/Save",
            data: JSON.stringify({ 'postData': postData }),
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (result) {
                alert(result.d);
                if (result.d.includes("成功")) {
                    window.location.href = "TemplateFields_List.aspx";
                }
            },
            error: (function (e) {
                alert("失敗");
                console.log(e);
            })
        });
    });

    //回自訂欄位列表
    $('#btn_browse').click(function () {
        $.ajax({
            type: "POST",
            url: "TemplateFields.aspx/IsEdit",
            data: JSON.stringify({ 'id': $("#FormId").val(), 'status': '0' }),
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (result) {
                window.location.href = "TemplateFields_List.aspx";
            },
            error: (function (e) {
                alert("失敗");
                console.log(e);
            })
        });
    });

    //畫面重整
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
                loadPath: '/locales/{{lng}}/TemplateFields.json'
            }
        }, function (err, t) {
            jqueryI18next.init(i18next, $);
            console.log("i18next current lang:", i18next.language); // ✅ Đặt ở đây
            updateContent(); // dịch toàn trang + cập nhật label
        });

    function updateContent() {
        $('[data-i18n]').localize();
        //$('#PTY010').val(i18next.t('void'));  // áp dụng JSON giữ nguyên asp:Button
    }
</script>
<%--multi language--%>