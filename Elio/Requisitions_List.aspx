<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Requisitions_List.aspx.cs" Inherits="Requisitions_List" %>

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
                            <div class="container-fluid h-100 d-flex flex-column">

                                <div class="row mb-2 card-btn">
                                    <div class="col-md-12">
                                        <div class="d-flex justify-content-end">
                                            <div class="">
                                                <button type="button" id="btn_add" class="btn btn-sm btn-outline-secondary">
                                                    <img src="images/add-b.png" width="20" /><span data-i18n="new">新增</span>
                                                </button>
                                            </div>
                                        </div>
                                    </div>
                                </div>

                                <div class="card-search">
                                    <div class="position-relative d-flex">
                                        <asp:DropDownList ID="SearchList" runat="server" CssClass="form-select form-select-sm d-inline-block w-25" AutoPostBack="True" OnSelectedIndexChanged="ChangeImportance">
                                            <asp:ListItem Text="全部" Value="" data-i18n="all" />

                                        </asp:DropDownList>
                                        <asp:TextBox ID="SearchTitle" runat="server" data-i18n="[placeholder]enterTitle" placeholder="請輸入標題" class="form-control form-control-sm w-100" TextMode="Search"></asp:TextBox>
                                        <asp:DropDownList ID="ImportanceList" runat="server" Visible="false" AutoPostBack="True" OnSelectedIndexChanged="SearchImportance">
                                            <asp:ListItem Text="請選擇" Value="" data-i18n="please_select" />
                                            <asp:ListItem Text="低" Value="1" data-i18n="low" />
                                            <asp:ListItem Text="普通" Value="2" data-i18n="normal" />
                                            <asp:ListItem Text="高" Value="3" data-i18n="high" />
                                        </asp:DropDownList>
                                        <asp:Button ID="btnSearch" runat="server" Text="查詢" OnClick="Search" class="btn btn-sm btn-outline-secondary" />
                                    </div>
                                </div>

                                <div class="table-index-h flex-fill">
                                    <table class="table table-index table-sticky">
                                        <thead>
                                            <tr>
                                                <th scope="col" data-i18n="document_number">單號</th>
                                                <th scope="col" data-i18n="subject">主旨</th>
                                                <th scope="col" data-i18n="importance">重要性</th>
                                                <th scope="col" data-i18n="created_date">建立日期</th>
                                                <th scope="col" data-i18n="modified_by">修改者</th>
                                                <th scope="col" data-i18n="modified_date">修改日期</th>
                                                <th scope="col" data-i18n="status">狀態</th>

                                            </tr>
                                        </thead>
                                        <tbody>
                                            <asp:Literal ID="Lit_Forms" runat="server"></asp:Literal>
                                        </tbody>
                                    </table>
                                </div>


                                <%-- 頁碼 start --%>
                                <div class="pageBox">
                                    <div class="">
                                        <label for="" class="mb-0"  data-i18n="page">每頁顯示</label>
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
                                        <asp:DropDownList ID="DropDownPageSize" runat="server" AutoPostBack="True" OnSelectedIndexChanged="DropDownPageSize_SelectedIndexChanged">
                                            <asp:ListItem Text="10" Value="10" />
                                            <asp:ListItem Text="50" Value="50" />
                                            <asp:ListItem Text="100" Value="100" />
                                        </asp:DropDownList>

                                        <span class="align-middle"  data-i18n="perpage">筆</span>
                                    </div>


                                    <nav aria-label="Page navigation example">
                                        <%--<ul class="pagination justify-content-end">
                                            <li class="page-item disabled">
                                                <a class="page-link bg-transparent"><i class="fas fa-angle-double-left me-2"></i>Previous</a>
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
                                        <ul class="pagination pagination-sm mb-0">
                                            <asp:Literal ID="Lit_FormsPage" runat="server"></asp:Literal>
                                        </ul>
                                    </nav>

                                </div>
                                <%-- 頁碼 end --%>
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

    $(document).ready(function () {

        var thisUrl = $(location).attr('href');

        var tableName = thisUrl.substr(thisUrl.indexOf('?')).replace('?form=', '');

        $('#btn_add').attr('onclick', "location.href='/Requisitions.aspx?form=" + tableName + "'");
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
                loadPath: '/locales/{{lng}}/Requisitions_List.json'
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