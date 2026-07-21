<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Notify_view.aspx.cs" Inherits="Notify_view" %>

<%@ Register Src="~/WUC_Style.ascx" TagPrefix="uc1" TagName="WUC_Style" %>
<%@ Register Src="~/WUC_BottomJs.ascx" TagPrefix="uc1" TagName="WUC_BottomJs" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title>奧林巴斯 - 瀏覽紀錄</title>
    <uc1:WUC_Style runat="server" ID="WUC_Style" />

        <script src="https://unpkg.com/jquery@3.6.0/dist/jquery.min.js"></script>
<script src="https://unpkg.com/i18next@21.6.14/i18next.min.js"></script>
<script src="https://unpkg.com/jquery-i18next@1.2.1/dist/umd/jquery-i18next.min.js"></script>
<script src="https://unpkg.com/i18next-http-backend@1.4.5/i18nextHttpBackend.min.js"></script>

    <%-- Các script và CSS của bạn giữ nguyên --%>
    <script src="https://unpkg.com/jquery@3.6.0/dist/jquery.min.js"></script>
    <link rel="stylesheet" href="https://maxcdn.bootstrapcdn.com/bootstrap/3.4.1/css/bootstrap.min.css" />
    <script src="https://kit.fontawesome.com/9a5346670e.js" crossorigin="anonymous"></script>


    <style>
        html,
        body {
            height: 100%;
        }
        /* đảm bảo thừa kế chiều cao */
        .container-fluid,
        .wrapper,
        .wrap-right,
        .card-inner {
            min-height: 100vh;
        }
    </style>

    <%-- Toàn bộ CSS của bạn giữ nguyên  padding: 20px; --%>
    <style>
        .view-log-content { background-color: transparent; font-family: 'Microsoft JhengHei', '微軟正黑體', sans-serif; }
        .page-top-header { display: flex; justify-content: space-between; align-items: center; font-size: 14px; }
        .breadcrumb { display: flex; align-items: center; gap: 8px; color: #666; background-color: transparent; }
        .breadcrumb a { text-decoration: none; color: black; }
        .breadcrumb a:hover { text-decoration: underline; }
        .breadcrumb a.current { color: #007bff; font-weight: bold; }
        .back-button { display: flex; align-items: center; gap: 5px; padding: 6px 12px; background-color: #e0e0e0; border: 1px solid #c7c7c7; border-radius: 4px; text-decoration: none; color: #444; font-weight: bold; }
        .back-button:hover { background-color: #d1d1d1; }
        .log-container { background-color: #ffffff; border: 1px solid #dcdcdc;margin-top: -20px; }
        .article-title-section { display: flex; justify-content: space-between; align-items: flex-start; padding: 20px; background-color: #f0f0f0; border-bottom: 1px solid #dcdcdc; }
        .article-title-section h1 { font-size: 23pt; font-weight: bold; color: #333; margin: 0; flex-grow: 1; }
        .article-meta { flex-shrink: 0; text-align: right; color: #666; font-size: 14px; padding-left: 20px; }
        .article-meta span { display: block; }
        .table-content-wrapper { padding: 20px; }
        .search-bar { display: flex; border: 1px solid #ccc; border-radius: 4px; overflow: hidden; margin-bottom: 15px; }
        .search-bar input { flex-grow: 1; border: none; outline: none; padding: 8px 12px; font-size: 14px; }
        .search-bar input::placeholder { color: #aaa; letter-spacing: 0.3em; }
        .search-bar button, .search-bar a { border: none; background-color: #f0f0f0; padding: 0 10px; cursor: pointer; border-left: 1px solid #ccc; display: flex; align-items: center; justify-content: center; color: #555; }
        .search-bar svg { width: 16px; height: 16px; }
        .table-scroll-wrapper { height: 350px; overflow-y: auto; }
        .table-scroll-wrapper::-webkit-scrollbar { width: 8px; }
        .table-scroll-wrapper::-webkit-scrollbar-track { background: #f1f1f1; }
        .table-scroll-wrapper::-webkit-scrollbar-thumb { background: #c1c1c1; border-radius: 4px; }
        .table-scroll-wrapper::-webkit-scrollbar-thumb:hover { background: #a8a8a8; }
        .data-table { width: 100%; border-collapse: collapse; }
        .data-table thead th { background-color: #fff; padding: 12px 10px; text-align: left; font-weight: bold; color: #5f5f5f; font-size: 14px; border-bottom: 2px solid #ddd; position: sticky; top: 0; z-index: 1; }
        .data-table thead th a { color: inherit; text-decoration: none; }
        .data-table th .sort-arrows { display: inline-block; vertical-align: middle; margin-left: 5px; opacity: 0.5; }
        .data-table tbody td { padding: 12px 10px; border-bottom: 1px solid #eee; vertical-align: middle; font-size: 14px; }
        .table-summary-footer { padding: 15px 20px; border-top: 1px solid #ddd; background-color: #fafafa; font-weight: bold; color: #5f5f5f; text-align: center; font-size: 20pt; }
        .table-summary-footer span { padding-right: 40px; }
        .data-table .td-index { text-align: center; color: #888; }
    </style>
</head>
<body>
<form id="form1" runat="server">
    <div class="container-fluid h-100 d-flex flex-column p-0">
        <article class="wrapper">
            <div class="wrap-right">
                <div class="card cards card-inner">
                    <div class="card-body p-0">
                        <div class="container-fluid">
                            <div class="view-log-content">
                                <!-- Breadcrumb và nút Back -->
                                <header class="page-top-header">
                                    <nav class="breadcrumb">
                                        <a href="dashboard.aspx"><i class="fa-solid fa-house"></i></a>
                                        <span>&gt;</span>
                                        <a href="Notify.aspx">公告資訊</a>
                                        <span>&gt;</span>
                                        <%--<a href="Notify.aspx">最新公告</a>--%>
                                        <asp:HyperLink ID="hlCategoryBreadcrumb" runat="server"></asp:HyperLink>
                                        <span>&gt;</span>
                                        <a href="#" class="current"><asp:Literal ID="ltrBreadcrumbTitle" runat="server"></asp:Literal></a>
                                    </nav>
                                    <nav class="breadcrumb">
                                        <asp:HyperLink ID="hlBack" runat="server" CssClass="back-button">
                                            <span data-i18n="return">返回</span>
                                            <svg xmlns="http://www.w3.org/2000/svg" width="16" height="16" fill="currentColor" viewBox="0 0 16 16"><path fill-rule="evenodd" d="M8 3a5 5 0 1 0 4.546 2.914.5.5 0 0 1 .908-.417A6 6 0 1 1 8 2v1z" /><path d="M8 4.466V.534a.25.25 0 0 1 .41-.192l2.36 1.966c.12.1.12.284 0 .384L8.41 4.658A.25.25 0 0 1 8 4.466z" /></svg>
                                        </asp:HyperLink>
                                    </nav>
                                </header>

                                <!-- Container chính -->
                                <div class="log-container">
                                    <!-- Tiêu đề và meta -->
                                    <div class="article-title-section">
                                        <h1><asp:Literal ID="ltrArticleTitle" runat="server"></asp:Literal></h1>
                                        <div class="article-meta text-start">
                                            <span><label data-i18n="viewcount">觀看次數</label> : <asp:Literal ID="ltrTotalViews" runat="server"></asp:Literal></span>
                                            <span><label data-i18n="datepublish">發布日期</label> : <asp:Literal ID="ltrPublishDate" runat="server"></asp:Literal></span>
                                        </div>
                                    </div>

                                    <!-- Bảng dữ liệu -->
                                    <div class="table-content-wrapper">
                                        <!-- Thanh tìm kiếm -->
                                        <div class="search-bar">
                                            <asp:TextBox ID="txtKeyword" runat="server" placeholder="請 輸入 搜尋 關 鍵 字" data-i18n="[placeholder]enterTitle"></asp:TextBox>
                                            <asp:LinkButton ID="btnSearch" runat="server" OnClick="btnSearch_Click">
                                                <svg xmlns="http://www.w3.org/2000/svg" width="16" height="16" fill="currentColor" viewBox="0 0 16 16"><path d="M11.742 10.344a6.5 6.5 0 1 0-1.397 1.398h-.001c.03.04.062.078.098.115l3.85 3.85a1 1 0 0 0 1.415-1.414l-3.85-3.85a1.007 1.007 0 0 0-.115-.1zM12 6.5a5.5 5.5 0 1 1-11 0 5.5 5.5 0 0 1 11 0z" /></svg>
                                            </asp:LinkButton>
                                        </div>

                                        <!-- Bảng có thanh cuộn -->
                                        <div class="table-scroll-wrapper">
                                            <table class="data-table">
                                                <thead>
                                                    <tr>
                                                        <th style="width: 8%;">#</th>
                                                        <th style="width: 37%;"><asp:LinkButton ID="lnkSortUser" runat="server" OnClick="Sort_Click" CommandArgument="UserName"><span data-i18n="viewer">瀏覽人員</span> <span class="sort-arrows">↕</span></asp:LinkButton></th>
                                                        <th style="width: 25%;"><asp:LinkButton ID="lnkSortViewCount" runat="server" OnClick="Sort_Click" CommandArgument="ViewCount"><span data-i18n="viewsum">瀏覽次數</span> <span class="sort-arrows">↕</span></asp:LinkButton></th>
                                                        <th style="width: 30%;"><asp:LinkButton ID="lnkSortLastView" runat="server" OnClick="Sort_Click" CommandArgument="LastViewTime"><span data-i18n="lastview">最近瀏覽時間</span> <span class="sort-arrows">↕</span></asp:LinkButton></th>
                                                    </tr>
                                                </thead>
                                                <tbody>
                                                    <asp:Repeater ID="rptViewLog" runat="server">
                                                        <ItemTemplate>
                                                            <tr>
                                                                <td class="td-index"><%# Container.ItemIndex + 1 %></td>
                                                                <td><%# Eval("UserName") %> (<%# Eval("UserID") %>)</td>
                                                                <td><%# Eval("ViewCount") %></td>
                                                                <td><%# Eval("LastViewTime", "{0:yyyy/MM/dd HH:mm:ss}") %></td>
                                                            </tr>
                                                        </ItemTemplate>
                                                    </asp:Repeater>
                                                    <asp:Literal ID="ltrEmptyMessage" runat="server" Visible="false"></asp:Literal>
                                                </tbody>
                                            </table>
                                        </div>
                                    </div>

                                    <!-- Footer -->
                                    <footer class="table-summary-footer">
                                        <span><label data-i18n="totaluser">瀏覽總人數</label> : <asp:Literal ID="ltrTotalUsers" runat="server"></asp:Literal></span>
                                        <span><label data-i18n="totalview">觀看總次數</label> : <asp:Literal ID="ltrTotalViewsFooter" runat="server"></asp:Literal></span>
                                    </footer>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </article>
    </div>
</form>
<uc1:WUC_BottomJs runat="server" ID="WUC_BottomJs" />
<script src="https://maxcdn.bootstrapcdn.com/bootstrap/3.4.1/js/bootstrap.min.js"></script>
<%-- Các script khác giữ nguyên --%>
</body>
</html>


<%-- change language --%>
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
                loadPath: 'locales/{{lng}}/notify_view.json'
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