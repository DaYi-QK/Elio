<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Employee.aspx.cs" Inherits="Employee" %>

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

    <style>
        .flex-head label {
            flex: 0 0 100px;
        }
        .flex-body label {
            flex: 0 0 70px;
        }
    </style>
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
                                                <button type="button" id="btn_edit" class="btn btn-sm btn-outline-secondary">
                                                    <img src="images/edit.png" width="20" /><span data-i18n="revise">修改</span>
                                                </button>
                                            </div>
                                            <div class="me-2">
                                                <button type="button" id="btn_save" class="btn btn-sm btn-outline-secondary" disabled>
                                                    <img src="images/save.png" width="20" /><span data-i18n="archive">存檔</span>
                                                </button>
                                            </div>
                                            <div class="me-2">
                                                <button type="button" id="btn_browse" onclick="location.href='/Employee_List.aspx'" class="btn btn-sm btn-outline-secondary">
                                                    <img src="images/browse-b.png" width="20" /><span data-i18n="browse">瀏覽</span>
                                                </button>
                                            </div>
                                            <div class="me-2">
                                                <button type="button" id="btn_refresh" class="btn btn-sm btn-outline-secondary">
                                                    <img src="images/sync.png" width="20" /><span data-i18n="reorganize">重整</span>
                                                </button>
                                            </div>
                                        </div>
                                    </div>
                                </div>

                                <div class="row">
                                    <div class="col-md-6 mb-10 flex-head">
                                        <label for="" data-i18n="employee_number">員工編號：</label>
                                        <asp:TextBox ID="USD001" runat="server" CssClass="form-control form-control-sm d-inline-block" disabled="disabled"></asp:TextBox>
                                    </div>
                                    <div class="col-md-6 mb-10 flex-head">
                                        <label for=""  data-i18n="employee_name">員工名稱：</label>
                                        <asp:TextBox ID="USD002" runat="server" CssClass="form-control form-control-sm d-inline-block" disabled="disabled"></asp:TextBox>
                                    </div>
                                </div>

                                <div class="row">
                                    <div class="col-md-6 mb-10 flex-head">
                                        <label for="" data-i18n="department">部門：</label>
                                        <asp:TextBox ID="USD004" runat="server" CssClass="form-control form-control-sm d-inline-block" disabled="disabled"></asp:TextBox>
                                    </div>
                                    <div class="col-md-6 mb-10 flex-head">
                                        <label for="" data-i18n="full_engname" >英文全名：</label>
                                        <asp:TextBox ID="USD047" runat="server" CssClass="form-control form-control-sm d-inline-block" disabled="disabled"></asp:TextBox>
                                    </div>
                                </div>

                                <div class="row">
                                    <div class="col-md-6 mb-10 flex-head">
                                        <label for="" data-i18n="user_id">使用者代號：</label>
                                        <asp:TextBox ID="USR001" runat="server" CssClass="form-control form-control-sm d-inline-block" disabled="disabled"></asp:TextBox>
                                    </div>
                                    <div class="col-md-6 mb-10 flex-head">
                                        <label for="" data-i18n="password">使用者密碼：</label>
                                        <asp:TextBox ID="USR004" runat="server" CssClass="form-control form-control-sm d-inline-block" disabled="disabled" TextMode="Password"></asp:TextBox>
                                    </div>
                                </div>
                            </div>

                            <div class="card border-0 rounded-0">
                                <div class="card-header rounded-0 custom-card text-center">
                                    <asp:Label Text="基本資料" runat="server" />
                                </div>
                                <div class="card-body">

                                    <div class="mb-10 flex-body">
                                        <label for="" data-i18n="position">職務</label>
                                        <asp:TextBox ID="PSN003" runat="server" CssClass="form-control form-control-sm requiredLine" disabled="disabled"></asp:TextBox>
                                    </div>

                                    <div class="mb-10 flex-body">
                                        <label for="" data-i18n="direct_supervisor">直屬上司</label>
                                        <asp:TextBox ID="USD135" runat="server" list="dataList" CssClass="form-control form-control-sm requiredLine" disabled="disabled"></asp:TextBox>
                                        <asp:Label ID="USD135_Name" CssClass="ps-2" runat="server" Text=""></asp:Label>
                                        <datalist id="dataList"></datalist>
                                    </div>

                                    <div class="mb-10 flex-body">
                                        <label for=""  data-i18n="id_number">身分證號</label>
                                        <asp:TextBox ID="USD009" runat="server" CssClass="form-control form-control-sm requiredLine" disabled="disabled"></asp:TextBox>
                                        <%--<img src="images/users.png" width="30" /><span class="ms-2">xxxx</span>--%>
                                    </div>

                                    <div class="mb-10 flex-body">
                                        <label for="" data-i18n="dateofbirth">出生日期</label>
                                        <asp:TextBox ID="USD008" runat="server" CssClass="form-control form-control-sm requiredLine" disabled="disabled"></asp:TextBox>
                                    </div>

                                    <div class="mb-10 flex-body">
                                        <label for="" data-i18n="age">年齡</label>
                                        <asp:TextBox ID="USD098" runat="server" CssClass="form-control form-control-sm requiredLine" disabled="disabled"></asp:TextBox>
                                    </div>

                                    <div class="mb-10 flex-body">
                                        <label for="" data-i18n="gender">性別</label>
                                        <asp:TextBox ID="USD007" runat="server" CssClass="form-control form-control-sm requiredLine" disabled="disabled"></asp:TextBox>
                                    </div>

                                    <div class="mb-10 flex-body">
                                        <label for="" data-i18n="marital_status">婚姻狀況</label>
                                        <asp:TextBox ID="USD014" runat="server" CssClass="form-control form-control-sm requiredLine" disabled="disabled"></asp:TextBox>
                                    </div>

                                    <div class="mb-10 flex-body">
                                        <label for="" data-i18n="contact_phone">連絡電話</label>
                                        <asp:TextBox ID="USD015" runat="server" CssClass="form-control form-control-sm requiredLine" disabled="disabled"></asp:TextBox>
                                    </div>

                                    <div class="mb-10 flex-body">
                                        <label for="" data-i18n="mobile">手機</label>
                                        <asp:TextBox ID="USD076" runat="server" CssClass="form-control form-control-sm requiredLine" disabled="disabled"></asp:TextBox>
                                    </div>

                                    <div class="mb-10 flex-body">
                                        <label for="" data-i18n="notes">備註</label>
                                        <asp:TextBox ID="USD046" runat="server" CssClass="form-control form-control-sm requiredLine" disabled="disabled"></asp:TextBox>
                                    </div>

                                    <div class="mb-10 flex-body">
                                        <label for="" data-i18n="household_address">戶籍地址</label>
                                        <asp:TextBox ID="USD017" runat="server" CssClass="form-control form-control-sm requiredLine" disabled="disabled"></asp:TextBox>
                                    </div>

                                    <div class="mb-10 flex-body">
                                        <label for="" data-i18n="contact_address">聯絡地址</label>
                                        <asp:TextBox ID="USD019" runat="server" CssClass="form-control form-control-sm requiredLine" disabled="disabled"></asp:TextBox>
                                    </div>

                                    <div class="mb-10 flex-body">
                                        <label for="" data-i18n="email">E-Mail</label>
                                        <asp:TextBox ID="USD020" runat="server" CssClass="form-control form-control-sm requiredLine" disabled="disabled"></asp:TextBox>
                                    </div>

                                    <div class="mb-10 flex-body">
                                        <label for="" data-i18n="employment_status">任職狀態</label>
                                        <asp:TextBox ID="USD082" runat="server" CssClass="form-control form-control-sm requiredLine" disabled="disabled"></asp:TextBox>
                                    </div>

                                    <div class="mb-10 flex-body">
                                        <label for="" data-i18n="start_date">到職日</label>
                                        <asp:TextBox ID="USD021" runat="server" CssClass="form-control form-control-sm requiredLine" disabled="disabled"></asp:TextBox>
                                    </div>

                                    <div class="mb-10 flex-body">
                                        <label for="" data-i18n="end_date">離職日</label>
                                        <asp:TextBox ID="USD022" runat="server" CssClass="form-control form-control-sm requiredLine" disabled="disabled"></asp:TextBox>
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

    var empList = [];//人員清單

    $(document).ready(function () {
        dataListInit();
    });

    //修改
    $('#btn_edit').click(function () {
        $('#btn_save').removeAttr('disabled');
        $('#USD135').removeAttr('disabled');
    });

    $(document).on('change', "#USD135", function () {
        let Item1 = $(this).val();
        let filterList = empList.filter(function (item) {
            return Item1 == item["Item1"];
        });

        let name = filterList[0]["Item2"]
        $('#USD135_Name').text(name);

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
                $('#dataList').empty();
                empList.forEach(function (item) {
                    $("#dataList").append($("<option>").attr('value', item["Item1"]).text(item["Item2"]));
                });

                let Item1 = $('#USD135').val();
                let filterList = empList.filter(function (item) {
                    return Item1 == item["Item1"];
                });

                let name = filterList[0]["Item2"];
                $('#USD135_Name').text(name);

            },
            error: (function (e) {
                console.log(e);
            })
        });
    }

    //存檔
    $('#btn_save').click(function () {

        let postData = {};
        postData['USD001'] = $('#USD001').val();
        postData['USD135'] = $('#USD135').val();

        $.ajax({
            type: "POST",
            url: "Employee.aspx/Save",
            data: JSON.stringify({ 'postData': postData }),
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (result) {
                alert(result.d);
                if (result.d.includes("成功")) {
                    window.location.href = "Employee_List.aspx";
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
                loadPath: '/locales/{{lng}}/Employee.json'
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