<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Department.aspx.cs" Inherits="Department" %>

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
        .flex-body label {
            flex: 0 0 100px;
        }
    </style>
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


                                <div class="row">
                                    <div class="col-md-9 mb-2">
                                        <div class="pt-2 d-flex custom-btn-group">
                                            <div class="me-2">
                                                <button type="button" id="btn_browse" onclick="location.href='/Department_List.aspx'" class="btn btn-outline-secondary">
                                                    <img src="images/browse-b.png" width="20" /><span data-i18n="browse">瀏覽</span>
                                                </button>
                                                <%--<img id="img_browse" src="images/browse-b.png" width="30" />
                                                <a id="btn_browse" href="Department_List.aspx">瀏覽</a><sub class="text-danger fw-bolder">1</sub>--%>
                                            </div>
                                            <div class="me-2">
                                                <button type="button" id="btn_refresh" class="btn btn-outline-secondary">
                                                    <img src="images/sync.png" width="20" /><span data-i18n="reorganize">重整</span>
                                                </button>
                                                <%--<img id="img_refresh" src="images/sync.png" width="30" />
                                                <a id="btn_refresh" href="javascript:void(0)">重整</a>--%>
                                            </div>
                                        </div>
                                    </div>
                                </div>

                                <div class="row">
                                    <div class="col-md-6 mb-10 flex-body">
                                        <label for="" data-i18n="department_code">部門代號：</label>
                                        <asp:TextBox ID="PTY001" runat="server" CssClass="form-control form-control-sm d-inline-block" disabled="disabled"></asp:TextBox>
                                    </div>
                                    <div class="col-md-6 mb-10 flex-body">
                                        <label for="" data-i18n="department_name">部門名稱：</label>
                                        <asp:TextBox ID="PTY002" runat="server" CssClass="form-control form-control-sm d-inline-block" disabled="disabled"></asp:TextBox>
                                    </div>
                                </div>

                                <div class="row">
                                    <div class="col-md-6 mb-10 flex-body">
                                        <label for="" data-i18n="department_fullname">部門全名：</label>
                                        <asp:TextBox ID="PTY014" runat="server" CssClass="form-control form-control-sm d-inline-block" disabled="disabled"></asp:TextBox>
                                    </div>
                                    <div class="col-md-6 mb-10 flex-body">
                                        <label for="" data-i18n="english_name">英文名稱：</label>
                                        <asp:TextBox ID="PTY011" runat="server" CssClass="form-control form-control-sm d-inline-block" disabled="disabled"></asp:TextBox>
                                    </div>
                                </div>

                                <div class="row">
                                    <div class="col-md-6 mb-10 flex-body">
                                        <label for="" data-i18n="remark">備註：</label>
                                        <asp:TextBox ID="PTY003" runat="server" CssClass="form-control form-control-sm d-inline-block" disabled="disabled"></asp:TextBox>
                                    </div>
                                    <div class="col-md-6 mb-10 flex-body">
                                        <label for="" data-i18n="department_level">部門層級：</label>
                                        <asp:TextBox ID="PTY009" runat="server" CssClass="form-control form-control-sm d-inline-block" disabled="disabled"></asp:TextBox>
                                    </div>
                                </div>

                                <div class="row">
                                    <div class="col-md-6 mb-10 flex-body">
                                        <label for="" data-i18n="up_level">上層部門代號</label>
                                        <asp:TextBox ID="PTY012" runat="server" CssClass="form-control form-control-sm d-inline-block" disabled="disabled"></asp:TextBox>
                                    </div>
                                    <div class="col-md-6 mb-10 flex-body">
                                        <asp:CheckBox ID="PTY010" Text="作廢" runat="server" Enabled="false" />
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
                loadPath: '/locales/{{lng}}/Department.json'
            }
        }, function (err, t) {
            jqueryI18next.init(i18next, $);
            console.log("i18next current lang:", i18next.language); // ✅ Đặt ở đây
            updateContent(); // dịch toàn trang + cập nhật label
        });

    function updateContent() {
        $('[data-i18n]').localize();
        $('#PTY010').val(i18next.t('void'));  // áp dụng JSON giữ nguyên asp:Button
    }
</script>
<%--multi language--%>