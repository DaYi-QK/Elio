<%@ Page Language="C#" AutoEventWireup="true" CodeFile="SubstituteAll_List.aspx.cs" Inherits="SubstituteAll_List" %>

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
        <div class="h-100 d-flex flex-column">
            <%--<uc1:WUC_Header runat="server" ID="WUC_Header" />--%>
            <article class="wrapper">
                <%--<uc1:WUC_LeftMenu runat="server" ID="WUC_LeftMenu" />--%>


                <div class="wrap-right">
                    <div class="card cards card-inner">
                        <div class="card-body p-0">
                            <div class="container-fluid h-100 d-flex flex-column p-0">

                                <div class="card-search">
                                    <div class="position-relative d-flex">
                                        <asp:DropDownList ID="SearchList" runat="server" CssClass="form-select form-select-sm d-inline-block w-25" OnSelectedIndexChanged="Search" AutoPostBack="True">
                                            <asp:ListItem Text="僅顯示有效" Value="Valid" />
                                            <asp:ListItem Text="顯示全部" Value="All" />
                                        </asp:DropDownList>
                                        <asp:TextBox ID="AGU001" runat="server" data-i18n="[placeholder]enterEmpCode" placeholder="請輸入員工編號" class="form-control form-control-sm w-100" TextMode="Search"/>
                                        <asp:TextBox ID="AGU005" runat="server" data-i18n="[placeholder]enterAgentCode" placeholder="請輸入代理人員編號" class="form-control form-control-sm w-100" TextMode="Search"/>
                                        <asp:TextBox ID="AGU002" runat="server" class="form-control form-control-sm w-100" TextMode="Date"/>
                                        ~
                                        <asp:TextBox ID="AGU003" runat="server" class="form-control form-control-sm w-100" TextMode="Date"/>
                                        <asp:TextBox ID="SearchTitle" runat="server" data-i18n="[placeholder]enterTitle" placeholder="請輸入標題" class="form-control form-control-sm w-100" TextMode="Search"></asp:TextBox>
                                        <asp:Button ID="btnSearch" runat="server" Text="查詢" OnClick="Search" class="btn btn-sm btn-outline-secondary" />
                                    </div>
                                </div>

                                <div class="table-index-h flex-fill">
                                    <table class="table table-index table-sticky">
                                        <thead>
                                            <tr>
                                                <th scope="col" data-i18n="employee_name">員工名稱</th>
                                                <th scope="col" data-i18n="date_range">起訖日期</th>
                                                <th scope="col" data-i18n="form">表單</th>
                                                <th scope="col" data-i18n="agent">代理人員</th>
                                                <th scope="col" data-i18n="notes">備註</th>
                                                <th scope="col" data-i18n="created_time">建立時間</th>
                                                <th scope="col" data-i18n="modified_by">修改者</th>
                                                <th scope="col" data-i18n="modified_time">修改時間</th>

                                            </tr>
                                        </thead>
                                        <tbody>
                                            <asp:Literal ID="Lit_Substitute" runat="server"></asp:Literal>
                                        </tbody>
                                    </table>
                                </div>

                                <%-- 頁碼 start --%>
                                <div class="pageBox">
                                    <div class="">
                                        <label for="" class="mb-0" data-i18n="page">每頁顯示</label>
                                        <asp:DropDownList ID="DropDownPageSize" runat="server" AutoPostBack="True" OnSelectedIndexChanged="DropDownPageSize_SelectedIndexChanged">
                                            <asp:ListItem Text="10" Value="10" />
                                            <asp:ListItem Text="50" Value="50" />
                                            <asp:ListItem Text="100" Value="100" />
                                        </asp:DropDownList>

                                        <span class="align-middle" data-i18n="perpage">筆</span>
                                    </div>


                                    <nav aria-label="Page navigation example">
                                        <ul class="pagination pagination-sm mb-0">
                                            <asp:Literal ID="Lit_SubstitutePage" runat="server"></asp:Literal>
                                        </ul>
                                    </nav>

                                </div>
                                <%-- 頁碼 end --%>
                            </div>
                        </div>
                    </div>
                </div>
            </article>
            <%--<uc1:WUC_Footer runat="server" ID="WUC_Footer" />--%>
        </div>
    </form>
</body>
</html>

<uc1:WUC_BottomJs runat="server" ID="WUC_BottomJs" />

<script>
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
                loadPath: 'locales/{{lng}}/SubstituteAll_List.json'
            }
        }, function (err, t) {
            jqueryI18next.init(i18next, $);
            console.log("i18next current lang:", i18next.language); // ✅ Đặt ở đây
            updateContent(); // dịch toàn trang + cập nhật label
        });

    function updateContent() {
        $('[data-i18n]').localize();
        $('#btnSearch').val(i18next.t('Query'));  // áp dụng JSON giữ nguyên asp:Button
    }
</script>
<%--multi language--%>
