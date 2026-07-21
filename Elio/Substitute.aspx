<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Substitute.aspx.cs" Inherits="Substitute" %>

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
        <div class="container-fluid h-100 d-flex flex-column p-0">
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
                                                <button type="button" id="btn_browse" onclick="location.href='/Substitute_List.aspx'" class="btn btn-outline-secondary">
                                                    <img src="images/browse-b.png" width="20" /><span data-i18n="browse">瀏覽</span>
                                                </button>
                                            </div>

                                            <div class="me-2">
                                                <button type="button" id="btn_save" class="btn btn-outline-secondary">
                                                    <img src="images/save.png" width="20" /><span data-i18n="archive">存檔</span>
                                                </button>
                                            </div>

                                            <div class="me-2" id="div_del">
                                                <button type="button" id="btn_delete" class="btn btn-outline-secondary">
                                                    <img id="img_delete" src="images/delete-b.png" width="20" /><span data-i18n="delete">刪除</span>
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
                                    <div class="col-md-6 mb-10 flex-body">
                                        <label for="" data-i18n="employee">員　　工：</label>
                                        <asp:TextBox ID="AGU001" runat="server" list="dataList1" CssClass="form-control form-control-sm d-inline-block"></asp:TextBox>
                                        <label id="AGU001_Name" class="form-control-sm d-inline-block"></label>
                                        <datalist id="dataList1"></datalist>
                                    </div>
                                    <div class="col-md-6 mb-10 flex-body">
                                        <label for="" data-i18n="agent">代理人員：</label>
                                        <asp:TextBox ID="AGU005" runat="server" list="dataList2" CssClass="form-control form-control-sm d-inline-block"></asp:TextBox>
                                        <label id="AGU005_Name" class="form-control-sm d-inline-block"></label>
                                        <datalist id="dataList2"></datalist>
                                    </div>
                                </div>

                                <div class="row">
                                    <div class="col-md-6 mb-10 flex-body">
                                        <label for="" data-i18n="start_date">起始日期：</label>
                                        <asp:TextBox ID="AGU002" runat="server" TextMode="Date" CssClass="form-control form-control-sm d-inline-block"></asp:TextBox>
                                    </div>
                                    <div class="col-md-6 mb-10 flex-body">
                                        <label for="" data-i18n="end_date">結束日期：</label>
                                        <asp:TextBox ID="AGU003" runat="server" TextMode="Date" CssClass="form-control form-control-sm d-inline-block"></asp:TextBox>
                                    </div>
                                </div>

                                <div class="row">
                                    <div id="formDiv" class="col-md-12 mb-10 flex-body">
                                        <label for="" data-i18n="form">表　　單：</label>
                                        <asp:Literal ID="Lit_FormList" runat="server"></asp:Literal>
                                        <asp:DropDownList ID="FormList" runat="server" CssClass="form-select form-select-sm d-inline-block">
                                        </asp:DropDownList>
                                    </div>
                                </div>

                                <div class="row">
                                    <div class="col-md-6 mb-10 flex-body">
                                        <label for="" data-i18n="notes">備　　註：</label>
                                        <asp:TextBox ID="AGU006" runat="server" CssClass="form-control form-control-sm d-inline-block"></asp:TextBox>
                                    </div>
                                    <div class="col-md-6 mb-10 form-check">
                                        <asp:CheckBox ID="AGU007" Text="註銷代理" runat="server" Enabled="true" />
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
    var state = '';
    var empList = [];//人員清單

    $(document).ready(function () {
        dataListInit();
        var thisUrl = $(location).attr('href');
        if (thisUrl.includes('?id=')) {
            state = 'edit';
            $('#formDiv').removeClass('col-md-12');
            $('#formDiv').addClass('col-md-6');
        } else {
            state = 'add';
            $('#div_del').css('display', 'none');
        }
    });

    $(document).on('change', "#AGU001", function () {
        let Item1 = $(this).val();
        let filterList = empList.filter(function (item) {
            return Item1 == item["Item1"];
        });

        let name = filterList[0]["Item2"]
        $('#AGU001_Name').text(name);

    });

    $(document).on('change', "#AGU005", function () {
        let Item1 = $(this).val();
        let filterList = empList.filter(function (item) {
            return Item1 == item["Item1"];
        });

        let name = filterList[0]["Item2"]
        $('#AGU005_Name').text(name);

    });

    //載入人員清單
    function dataListInit() {
        let postData = { "": "" };
        $.ajax({
            type: "POST",
            url: "Requisitions.aspx/GetEmployee",
            data: JSON.stringify({ 'postData': postData }),
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (result) {
                empList = result.d;
                //console.log(empList);
                $('#dataList1').empty();
                $('#dataList2').empty();
                empList.forEach(function (item) {
                    $("#dataList1").append($("<option>").attr('value', item["Item1"]).text(item["Item2"]));
                    $("#dataList2").append($("<option>").attr('value', item["Item1"]).text(item["Item2"]));
                });

                if (state != 'add') {
                    let Item1 = $('#AGU001').val();
                    let filterList1 = empList.filter(function (item) {
                        return Item1 == item["Item1"];
                    });

                    let name1 = filterList1[0]["Item2"];
                    $('#AGU001_Name').text(name1);

                    let Item2 = $('#AGU005').val();
                    let filterList2 = empList.filter(function (item) {
                        return Item2 == item["Item1"];
                    });

                    let name2 = filterList2[0]["Item2"];
                    $('#AGU005_Name').text(name2);
                }
            },
            error: (function (e) {
                console.log(e);
            })
        });
    }

    //存檔
    $('#btn_save').click(function () {

        if ($('#AGU001').val() == "") {
            alert("請填寫員工");
            return;
        }

        if ($('#AGU005').val() == "") {
            alert("請填寫代理人員");
            return;
        }

        if ($('#AGU002').val() == "" || $('#AGU003').val() == "") {
            alert("請填寫起訖時間");
            return;
        }

        if (compareTime($('#AGU002').val(), $('#AGU003').val())) {
            alert("結束時間不可早於起始時間");
            return;
        }

        let ckList = [];
        $('input[name=AGU004]').each(function () {
            if (this.checked) {
                let obj = {};
                obj['AGU004'] = $(this).val();
                ckList.push(obj);
            }
        });

        if (state == 'add' && ckList.length == 0) {
            alert("請選擇表單");
            return;
        }

        let postData = {};

        if (state == 'add') {
            postData['AGU001'] = $('#AGU001').val();
            postData['AGU002'] = $('#AGU002').val();
            postData['AGU003'] = $('#AGU003').val();
            postData['AGU004'] = ckList;
            postData['AGU005'] = $('#AGU005').val();
            postData['AGU006'] = $('#AGU006').val();
            console.log(postData);

            $.ajax({
                type: "POST",
                url: "Substitute.aspx/Save",
                data: JSON.stringify({ 'postData': postData }),
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (result) {
                    alert(result.d);
                    if (result.d == "新增成功") {
                        window.location.href = "Substitute_List.aspx";
                    }
                },
                error: (function (e) {
                    alert("失敗");
                    console.log(e);
                })
            });
        } else {
            postData['AGU001'] = $('#AGU001').val();
            postData['AGU002'] = $('#AGU002').val();
            postData['AGU003'] = $('#AGU003').val();
            postData['AGU004'] = $("#FormList option:selected").val();
            postData['AGU005'] = $('#AGU005').val();
            postData['AGU006'] = $('#AGU006').val();
            let AGU007 = $('#AGU007').is(":checked");
            if (AGU007 == 'true')
                AGU007 = "T";
            else
                AGU007 = "F";
            postData['AGU007'] = AGU007;

            let queryString = window.location.search;
            let urlParams = new URLSearchParams(queryString);
            let id = urlParams.get('id');
            postData['AGU999'] = id;
            console.log(postData);

            $.ajax({
                type: "POST",
                url: "Substitute.aspx/Update",
                data: JSON.stringify({ 'postData': postData }),
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (result) {
                    alert(result.d);
                    if (result.d == "更新成功") {
                        window.location.href = "Substitute_List.aspx";
                    }
                },
                error: (function (e) {
                    alert("失敗");
                    console.log(e);
                })
            });
        }

    });

    function compareTime(time1, time2) {
        return new Date(time1) > new Date(time2);
    }

    //刪除
    $('#btn_delete').click(function () {
        let isDelete = confirm('請確定是否刪除');

        if (isDelete) {
            let postData = {};
            let queryString = window.location.search;
            let urlParams = new URLSearchParams(queryString);
            let id = urlParams.get('id');
            postData['AGU999'] = id;

            $.ajax({
                type: "POST",
                url: "Substitute.aspx/Delete",
                data: JSON.stringify({ 'postData': postData }),
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (result) {
                    alert(result.d);
                    window.location.href = "Substitute_List.aspx";
                },
                error: (function (e) {
                    alert("失敗");
                    console.log(e);
                })
            });
        }

    });

    //全選
    $('#btn_all').click(function () {
        $("input[name='AGU004']").each(function () {
            $(this).prop("checked", true);
        });
    });

    //反選
    $('#btn_cancel').click(function () {
        $("input[name='AGU004']").each(function () {
            $(this).prop("checked", false);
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
                loadPath: '/locales/{{lng}}/Substitute.json'
            }
        }, function (err, t) {
            jqueryI18next.init(i18next, $);
            console.log("i18next current lang:", i18next.language); // ✅ Đặt ở đây
            updateContent(); // dịch toàn trang + cập nhật label
        });

    function updateContent() {
        $('[data-i18n]').localize();
        $('#AGU007').val(i18next.t('checkbox'));  // áp dụng JSON giữ nguyên asp:Button
    }
</script>
<%--multi language--%>