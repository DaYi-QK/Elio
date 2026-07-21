<%@ Page Language="C#" AutoEventWireup="true" CodeFile="LoginSetting_list.aspx.cs" Inherits="LoginSetting_list" %>

<%@ Register Src="~/WUC_Style.ascx" TagPrefix="uc1" TagName="WUC_Style" %>
<%@ Register Src="~/WUC_BottomJs.ascx" TagPrefix="uc1" TagName="WUC_BottomJs" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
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
    <article class="wrapper">
        <div class="wrap-right">
            <div class="card cards card-inner">
                <div class="card-body p-0">
                    <div class="container-fluid h-100 d-flex flex-column p-0">
                        <div class="row">
                            <div class="col-mb-2">
                            </div>
                        </div>

                        <div class="table-index-h flex-fill">
                            <table class="table table-index table-sticky">
                                <thead>
                                    <tr>
                                        <th scope="col" data-i18n="platform_code">平台代號</th>
                                        <th scope="col" data-i18n="platform_name">平台名稱</th>
                                        <th scope="col" data-i18n="created_time">建立時間</th>
                                        <th scope="col" data-i18n="modified_by">修改者</th>
                                        <th scope="col" data-i18n="modified_time">修改時間</th>
                                    </tr>
                                </thead>
                                <tbody>
                                    <asp:Literal ID="Lit_Platform" runat="server"></asp:Literal>
                                </tbody>
                            </table>
                        </div>

                        <div class="pageBox">
                            <div class="">
                                <label for="" class="mb-0" data-i18n="page">每頁顯示</label>
                                <%--<div class="btn-group dropup">
                                    <button type="button" class="btn btn-outline-dark dropdown-toggle btn-sm" data-bs-toggle="dropdown" aria-expanded="false">
                                        100
                                    </button>
                                    <ul class="dropdown-menu">
                                        <li><a class="dropdown-item" href="#">10</a></li>
                                        <li><a class="dropdown-item" href="#">50</a></li>
                                        <li><a class="dropdown-item" href="#">1000</a></li>
                                    </ul>
                                </div>--%>
                                <asp:DropDownList ID="DropDownPageSize" runat="server" AutoPostBack="True" OnSelectedIndexChanged="Search">
                                    <asp:ListItem Text="10" Value="10" />
                                    <asp:ListItem Text="50" Value="50" />
                                    <asp:ListItem Text="100" Value="100" />
                                </asp:DropDownList>

                                <span class="align-middle" data-i18n="perpage">筆</span>
                            </div>


                            <nav aria-label="Page navigation example">
                                <ul class="pagination pagination-sm mb-0">
                                    <asp:Literal ID="Lit_PlatformPage" runat="server"></asp:Literal>
                                </ul>
                                <%--<ul class="pagination justify-content-end">
                                    <li class="page-item disabled">
                                        <a class="page-link bg-transparent">
                                            <i class="fas fa-angle-double-left me-2"></i>Previous</a>
                                    </li>
                                    <li class="page-item"><a class="page-link bg-transparent" href="#">1</a></li>
                                    <li class="page-item"><a class="page-link bg-transparent" href="#">2</a></li>
                                    <li class="page-item"><a class="page-link bg-transparent" href="#">3</a></li>
                                    <li class="page-item">
                                        <a class="page-link bg-transparent" href="#">Next
                                            <i class="fas fa-angle-double-right ms-2"></i>
                                        </a>
                                    </li>
                                </ul>--%>
                            </nav>

                        </div>
                    </div>
                </div>
            </div>
        </div>
    </article>
</div>
    </form>
</body>
</html>

<uc1:WUC_BottomJs runat="server" ID="WUC_BottomJs" />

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
                loadPath: '/locales/{{lng}}/LoginSetting_list.json'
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
