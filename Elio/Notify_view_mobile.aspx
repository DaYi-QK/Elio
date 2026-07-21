<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Notify_view_mobile.aspx.cs" Inherits="Notify_view_mobile" %>

<!DOCTYPE html> 
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
<meta name="viewport" content="width=device-width, initial-scale=1" />
<title>EIP｜公告內容</title>

    <script src="https://unpkg.com/jquery@3.6.0/dist/jquery.min.js"></script>
    <script src="https://unpkg.com/i18next@21.6.14/i18next.min.js"></script>
    <script src="https://unpkg.com/jquery-i18next@1.2.1/dist/umd/jquery-i18next.min.js"></script>
    <script src="https://unpkg.com/i18next-http-backend@1.4.5/i18nextHttpBackend.min.js"></script>

    <link rel="stylesheet" href="https://maxcdn.bootstrapcdn.com/bootstrap/3.4.1/css/bootstrap.min.css" />
    <script src="https://unpkg.com/jquery@3.6.0/dist/jquery.min.js"></script>
    <script src="https://kit.fontawesome.com/9a5346670e.js" crossorigin="anonymous"></script>

    <!-- Library scan QR -->
    <script src="https://cdn.jsdelivr.net/npm/jsqr@1.4.0/dist/jsQR.js"></script>

    <!-- Main CSS --->
    <style>
        html, body {
            height: 100%;
        }

        body {
            margin: 0;
            background: #f7f7f7;
            font-family: 'Noto Sans TC', sans-serif;
            color: #333;
        }

        .mobile-wrap {
            min-height: 100%;
            padding-bottom: 64px;
        }

        /* ===== 標題列 =====  */
        .content-header {
            padding: 12px 0px;
            background: #dcd6cf;
            border-bottom: 1px solid #cfc7bf;
            text-align: center;
            position: relative;
        }

            .content-header h1 {
                font-size: 20px;
                font-weight: 800;
                margin: 0;
                letter-spacing: .1em;
                color: #5f5f5f;
            }



        .header-menu-btn {
            position: absolute;
            left: 8px;
            top: 50%;
            transform: translateY(-50%);
            width: 40px;
            height: 40px;
            border: 1px solid #bfb8b1;
            border-radius: 8px;
            background: #f3f1ef;
            color: #4a4a4a;
            display: inline-flex;
            align-items: center;
            justify-content: center;
            padding: 0;
            line-height: 1;
            cursor: pointer;
        }



            .header-menu-btn:active {
                background: #e7e3df;
            }


        .header-menu-btn-right {
            position: absolute;
            right: 8px;
            top: 50%;
            transform: translateY(-50%);
            width: 40px;
            height: 40px;
            border: 1px solid #bfb8b1;
            border-radius: 8px;
            background: #f3f1ef;
            color: #4a4a4a;
            display: inline-flex;
            align-items: center;
            justify-content: center;
            padding: 0;
            line-height: 1;
            cursor: pointer;
        }

            .header-menu-btn-right:active {
                background: #e7e3df;
            }







        /* ===== 純麵包屑 ===== */
        .breadcrumb-lite {
            display: flex;
            align-items: center;
            gap: 8px;
            color: #666;
            background: #fff;
            border: 1px solid #e0e0e0;
            border-top: 0;
            padding: 10px 12px;
            margin: 0 10px 10px;
        }

            .breadcrumb-lite a {
                text-decoration: none;
                color: #000;
            }

                .breadcrumb-lite a:hover {
                    text-decoration: underline;
                }

                .breadcrumb-lite a.current {
                    color: #007bff;
                    font-weight: bold;
                }

            .breadcrumb-lite i {
                vertical-align: middle;
            }

        .announcement-article {
            background: #ffffff;
            border: 1px solid #dcdcdc;
            border-radius: 2px;
            margin: 10px;
            overflow: hidden;
        }

        .article-title-section {
            display: flex;
            justify-content: space-between;
            align-items: flex-start;
            padding: 16px;
            background: #dcd6cf;
            border-bottom: 1px solid #cfc7bf;
        }

            .article-title-section h1 {
                font-size: 20px;
                color: #333;
                margin: 0;
                flex-grow: 1;
                font-weight: 800;
                letter-spacing: .02em;
            }

        .article-meta {
            flex-shrink: 0;
            text-align: right;
            color: #555;
            font-size: 14px;
            padding-left: 16px;
        }

            .article-meta span {
                display: block;
            }

        .article-body-wrapper {
            padding: 18px;
        }

        .article-content {
            line-height: 1.8;
            color: #333;
            word-wrap: break-word;
        }

            .article-content h3 {
                font-size: 18px;
                margin: 1.2em 0 .6em;
            }

            .article-content p {
                margin: .3em 0 1em;
                text-align: justify;
            }



        /*.bottom-bar{
    position:fixed; left:0; right:0; bottom:0; height:64px;
    background:#111; color:#fff; display:flex; align-items:center; justify-content:flex-start;
    padding:0 12px; box-shadow:0 -2px 10px rgba(0,0,0,.25); z-index:999;
}*/

        .bottom-bar {
            position: fixed;
            left: 0;
            right: 0;
            bottom: 0;
            height: 64px;
            background: #111;
            color: #fff;
            display: flex;
            justify-content: space-between;
            align-items: center;
            padding: 0 12px;
            box-shadow: 0 -2px 10px rgba(0,0,0,.25);
            z-index: 999;
        }

        /* 左右區塊容器 */
        .bar-left, .bar-right {
            display: flex;
            align-items: center;
            gap: 8px;
        }

        .bottom-bar .btn-nav {
            display: flex;
            align-items: center;
            justify-content: center;
            min-width: 54px;
            height: 44px;
            padding: 0 14px;
            gap: 8px;
            border-radius: 8px;
            color: #fff;
            text-decoration: none;
            border: 1px solid rgba(255,255,255,.25);
            font-size: 16px;
            font-weight: 700;
            background: #1f1f1f;
        }

            .bottom-bar .btn-nav i {
                font-size: 18px;
            }

            .bottom-bar .btn-nav:active {
                background: rgba(255,255,255,.08);
            }

        @media (max-width:900px) {
            /*.content-header h1{ padding-left:48px; }*/
            .article-title-section {
                padding: 14px;
            }

                .article-title-section h1 {
                    font-size: 18px;
                }

            .article-meta {
                font-size: 13px;
                padding-left: 12px;
            }

            .article-body-wrapper {
                padding: 16px;
            }
        }
    </style>


    <!-- CSS searchbox and table --->
    <style>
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


        .data-table .td-index { text-align: center; color: #888; }

    </style>


    <!-- CSS for left and right panel -->
    <style>
    /* Xóa body.no-scroll cũ, thay bằng cái này */
    body.no-scroll {
        overflow: hidden;
    }

    html.no-scroll {
        overflow: hidden;
    }

    #imgLogo {
        width: 100px;
        height: 30px;
    }

    /* ===== Shared Slide Panel ===== */
    .slide-panel-overlay {
        position: fixed;
        inset: 0;
        background: rgba(0,0,0,.35);
        opacity: 0;
        visibility: hidden;
        transition: opacity .2s ease;
        z-index: 1001;
        /* ← thêm 2 dòng này */
        touch-action: none;
        overscroll-behavior: contain;
    }

        .slide-panel-overlay.show {
            opacity: 1;
            visibility: visible;
        }

    .slide-panel {
        position: fixed;
        top: 0;
        left: auto;
        bottom: 0;
        width: 280px;
        background: #fff;
        z-index: 1002;
        overflow: hidden;
        /* KHÔNG dùng flex */
    }

    .slide-panel__header {
        position: absolute;
        top: 0;
        left: 0;
        right: 0;
        height: 56px; /* chiều cao cố định */
        display: flex;
        align-items: center;
        justify-content: space-between;
        padding: 0 14px;
        border-bottom: 1px solid #eee;
        background: #dcd6cf;
        z-index: 1;
    }

    .slide-panel__title {
        margin: 0;
        font-size: 16px;
        font-weight: 800;
        letter-spacing: .1em;
        color: #5f5f5f;
    }

    .slide-panel__close {
        border: 0;
        background: transparent;
        padding: 6px;
        cursor: pointer;
        font-size: 18px;
        color: #666;
    }

    .slide-panel {
        position: fixed;
        top: 0;
        bottom: 0;
        width: 300px;
        height: 100vh;
        height: 100dvh;
        max-height: 100dvh;
        background: #fff;
        z-index: 1002;
        display: flex;
        flex-direction: column;
        overflow: hidden;
        overscroll-behavior: contain;
    }

    .slide-panel__body {
        position: absolute;
        top: 56px; /* bằng height của header */
        left: 0;
        right: 0;
        bottom: 0;
        padding: 12px;
        overflow-y: scroll; /* scroll thay vì auto */
        -webkit-overflow-scrolling: touch;
        overscroll-behavior: contain;
        /* ← ẩn scrollbar */
        scrollbar-width: none; /* Firefox */
        -ms-overflow-style: none; /* IE / Edge cũ */
    }

        /* ← ẩn scrollbar Chrome / Safari */
        .slide-panel__body::-webkit-scrollbar {
            display: none;
        }


    /* ===== Left Panel ===== */
    .left-panel {
        left: -280px;
        border-radius: 0 12px 12px 0;
        box-shadow: 4px 0 20px rgba(0,0,0,.2);
        transition: left .25s ease;
    }

        .left-panel.show {
            left: 0;
        }

    /* ===== Right Panel ===== */
    .right-panel {
        right: -280px;
        border-radius: 12px 0 0 12px;
        box-shadow: -4px 0 20px rgba(0,0,0,.2);
        transition: right .25s ease;
    }

        .right-panel.show {
            right: 0;
        }

    /* ===== Left Panel Menu Items ===== */
    .left-panel-menu {
        list-style: none;
        padding: 0;
        margin: 0;
    }

    .left-panel-menu-item {
        display: flex;
        align-items: center;
        gap: 12px;
        padding: 14px 12px;
        border-radius: 8px;
        color: #333;
        text-decoration: none;
        font-size: 15px;
        font-weight: 600;
        cursor: pointer;
        transition: background .15s ease;
        border-bottom: 1px solid #f0f0f0;
    }

        .left-panel-menu-item:hover {
            background: #f5f0ea;
            color: #333;
            text-decoration: none;
        }

        .left-panel-menu-item i {
            width: 20px;
            text-align: center;
            font-size: 16px;
            color: #7a7a7a;
        }

    /* ===== Left Panel Row (account + logout) ===== */
    .left-panel-row {
        display: flex;
        align-items: center;
        justify-content: space-between;
        padding: 14px 12px;
    }

    .left-panel-row__label {
        font-size: 15px;
        font-weight: 600;
        color: #333;
    }

    .left-panel-row__btn {
        width: 36px;
        height: 36px;
        border: 1px solid #ddd;
        border-radius: 8px;
        background: #f5f0ea;
        color: #7a7a7a;
        display: inline-flex;
        align-items: center;
        justify-content: center;
        cursor: pointer;
        font-size: 16px;
        transition: background .15s ease;
    }

        .left-panel-row__btn:hover {
            background: #efe7df;
            color: #333;
        }


    .bg_blue {
        background-color: #e8f0fe;
        border-radius: 8px;
    }
</style>

    

</head>
<body>
<form id="form1" runat="server">
    <div class="mobile-wrap">


        <!-- 公告內容標題 -->
        <header class="content-header">

            <!-- 左側漢堡鍵 - icon left hamburger -->
            <button type="button" class="header-menu-btn" id="btnHamburger" aria-label="主選單">
                <i class="fa fa-bars" aria-hidden="true"></i>
            </button>

            <h1 data-i18n="notify_content_title">公告內容</h1>

            <!-- ✅ icon right notify -->
            <button type="button" class="header-menu-btn-right" id="btnRight" aria-label="右側按鈕">
                <i class="fa fa-bell"></i>
            </button>

        </header>

        <!-- 麵包屑（改為動態：分類 + 標題） -->
        <nav class="breadcrumb-lite" aria-label="breadcrumb">
                <a href="#"><i class="fa-solid fa-house"></i></a>
            <span>&gt;</span>
                <a href="Notify_mobile.aspx" data-i18n="notify">公告資訊</a>
            <span>&gt;</span>
                <asp:HyperLink ID="hlCategoryBreadcrumb" runat="server"></asp:HyperLink>
            <span>&gt;</span>
                <asp:Literal ID="ltrBreadcrumbTitle" runat="server"></asp:Literal>
        </nav>

        <!-- 文章內容-->
        <article class="announcement-article">
            <div class="article-title-section">
                <h1><asp:Literal ID="ltrArticleTitle" runat="server"></asp:Literal></h1>
                <div class="article-meta text-start">
                    <span><label data-i18n="viewcount">觀看次數</label> : <asp:Literal ID="ltrViewCount" runat="server"></asp:Literal></span>
                    <span><label data-i18n="datepublish">發布日期</label> : <asp:Literal ID="ltrPublishDate" runat="server"></asp:Literal></span>
                </div>
            </div>
            <div class="article-body-wrapper">
                <div class="article-content">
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
                                    <th data-i18n="viewer" style="width: 37%;">User</th>
                                    <%--<th style="width: 25%;"></th>--%>
                                    <th data-i18n="lastview" style="width: 30%;">Watch at</th>
                                </tr>
                            </thead>
                            <tbody>
                                <asp:Repeater ID="rptViewLog" runat="server">
                                    <ItemTemplate>
                                        <tr>
                                            <td class="td-index"><%# Container.ItemIndex + 1 %></td>
                                            <td><%# Eval("UserName") %> (<%# Eval("UserID") %>)</td>
                                            <%--<td><%# Eval("ViewCount") %></td>--%>
                                            <td><%# Eval("LastViewTime", "{0:yyyy/MM/dd HH:mm:ss}") %></td>
                                        </tr>


                                    </ItemTemplate>
                                </asp:Repeater>
                                <asp:Literal ID="ltrEmptyMessage" runat="server" Visible="false"></asp:Literal>



                            </tbody>
                        </table>
                    </div>
                </div>
            </div>


        </article>
    </div>

    <!-- 底下黑色懸浮框 || Footer mobile -->
    <nav class="bottom-bar" role="navigation" aria-label="底部導覽">


        <div class="bar-left">
            <a href="javascript:void(0)" class="btn-nav" id="btnBack" title="返回">
                <i class="fa fa-angle-left" aria-hidden="true"></i><span data-i18n="back">返回</span>
            </a>

        </div>
        <%--<div class="bar-right">
            <a href="javascript:void(0)" class="btn-nav" id="btnPrev" title="上一頁">
                <i class="fa fa-angle-left"></i>
            </a>
            <a href="javascript:void(0)" class="btn-nav" id="btnNext" title="下一頁">
                <i class="fa fa-angle-right"></i>
            </a>
        </div>--%>


    </nav>


    <!-- Camera Modal -->
    <div id="cameraOverlay" style="display: none; position: fixed; inset: 0; background: rgba(0,0,0,0.85); z-index: 2000; flex-direction: column; align-items: center; justify-content: center;">
        <div style="position: relative; width: 100%; max-width: 480px;">
            <video id="cameraStream" autoplay playsinline style="width: 100%; border-radius: 12px;"></video>
            <!-- Khung ngắm QR -->
            <div style="position: absolute; inset: 0; display: flex; align-items: center; justify-content: center; pointer-events: none;">
                <div style="width: 200px; height: 200px; border: 3px solid #00ff88; border-radius: 12px; box-shadow: 0 0 0 9999px rgba(0,0,0,0.4);"></div>
            </div>
            <button id="btnCloseCamera" type="button" style="position: absolute; top: 10px; right: 10px; background: #fff; border: none; border-radius: 50%; width: 36px; height: 36px; font-size: 18px; cursor: pointer; display: flex; align-items: center; justify-content: center; padding: 0; line-height: 1;">
                <i class="fa fa-times"></i>
            </button>
        </div>
        <!-- Hướng dẫn -->
        <p id="qrHint" style="color: #fff; margin-top: 12px; font-size: 14px;" data-i18n="note">Đưa mã QR vào khung xanh</p>
        <!-- Kết quả QR -->
        <div id="qrResult" style="display: none; margin-top: 12px; background: #ffffff; border-radius: 12px; padding: 16px; width: 90%; max-width: 440px; text-align: center; box-shadow: 0 4px 20px rgba(0,0,0,0.5); position: relative; z-index: 10;">
            <p style="margin: 0 0 8px; font-size: 13px; color: #666;" data-i18n="result">Kết quả quét:</p>
            <p id="qrResultText" style="margin: 0 0 12px; font-size: 15px; font-weight: 600; word-break: break-all; color: #222;"></p>
            <a id="qrResultLink" href="#" style="display: none; padding: 10px 24px; background: #28a0eb; color: #fff; border-radius: 8px; text-decoration: none; font-weight: 600; opacity: 1 !important;" data-i18n="openlink">Mở link</a>
            <br />
            <button id="btnScanAgain" type="button" style="margin-top: 10px; padding: 8px 20px; background: #eeeeee; border: none; border-radius: 8px; cursor: pointer; font-size: 14px; color: #333; opacity: 1 !important;" data-i18n="scanagain">Quét lại</button>
        </div>
        <canvas id="captureCanvas" style="display: none;"></canvas>
    </div>

</form>


<%-- button back --%>
<script>
    // 返回鍵：先嘗試上一頁，否則回列表（保留 page/pageSize/keyword/category）
    (function ($) {
        function getParam(name) {
            var s = new URLSearchParams(window.location.search);
            return s.get(name) || "";
        }
        function buildListUrl() {
            var s = new URLSearchParams();
            var page = getParam('page');
            var pageSize = getParam('pageSize');
            var keyword = getParam('keyword');
            var category = getParam('category');

            if (page) s.set('page', page);
            if (pageSize) s.set('pageSize', pageSize);
            if (keyword) s.set('keyword', keyword);
            if (category && category.toLowerCase() !== 'all') s.set('category', category);

            var q = s.toString();
            return 'Notify_mobile.aspx' + (q ? ('?' + q) : '');
        }
        $('#btnBack').on('click', function () {
            if (document.referrer) { history.back(); return; }
            window.location.href = buildListUrl();
        });
    })(jQuery);
</script>



<script src="https://maxcdn.bootstrapcdn.com/bootstrap/3.4.1/js/bootstrap.min.js"></script>
</body>
</html>


<!-- Change language -->
<script>
    function getCookie(name) {
        var match = document.cookie.match(new RegExp("(^| )" + name + "=([^;]+)"));
        if (match) return match[2];
        return null;
    }

    var savedLang = getCookie("lang") || "en"; // default: en

    i18next.use(i18nextHttpBackend).init(
        {
            lng: savedLang,
            debug: true,
            fallbackLng: "en",
            backend: {
                loadPath: "locales/{{lng}}/notify_view.json",
            },
        },
        function (err, t) {
            jqueryI18next.init(i18next, $);
            console.log("i18next current lang:", i18next.language); // ✅ Đặt ở đây
            updateContent(); // dịch toàn trang + cập nhật label

        }
    );

    function updateContent() {
        $("[data-i18n]").localize();
        //$("#btnSubmit").val(i18next.t("save")); // áp dụng JSON giữ nguyên asp:Button
    }
</script>




    <%-- Redirect to setup webpush page (item 1 in left menu) --%>
    <script>
        function setupNotify() {
            let appendStr = '<%= ConfigurationManager.AppSettings["appendStr"] %>';
            appendStr = appendStr.startsWith("/") ? appendStr : "/" + appendStr;
            const baseUrl = window.location.origin; // "https://example.com"
            window.location.href = baseUrl + appendStr + 'WebPushSetup.aspx'; // redirect đến đích
            //alert("đã nhấn");
        }
    </script>

<%-- Icon Overlay (API) | Left side - Right side--%>
<script>

    // item logout
    function doLogout() {
        $.ajax({
            type: "POST",
            url: "Notify_mobile.aspx/DoLogout",
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            data: "{}",
            success: function (response) {
                if (response.d === "ok") {
                    window.location.href = "login.aspx";
                }
            },
            error: function (xhr, status, error) {
                console.error("Lỗi logout:", error);
            }
        });
    }


    // ===== Shared scroll lock =====
    var _scrollY = 0;

    // ===== Shared scroll lock =====
    function lockScroll() {
        document.body.style.overflow = 'hidden';
    }

    function unlockScroll() {
        document.body.style.overflow = '';
    }

    // ===== Left Panel =====
    (function ($) {
        var openCls = "show";

        function closeLeftPanel() {
            $("#leftPanel").removeClass(openCls).attr("aria-hidden", "true");
            $("#leftPanelOverlay").removeClass(openCls).attr("aria-hidden", "true");
            unlockScroll();
            setTimeout(function () {
                $("#leftPanel, #leftPanelOverlay").remove();
            }, 250);
        }

        $("#btnHamburger").on("click", function () {
            if ($("#leftPanel").length) {
                closeLeftPanel();
                return;
            }
            $.ajax({
                type: "POST",
                url: "Notify_mobile.aspx/GetLeftPanelContent",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                data: "{}",
                success: function (response) {
                    $("body").append(response.d);
                    setTimeout(function () {
                        $("#leftPanel").addClass(openCls).attr("aria-hidden", "false");
                        $("#leftPanelOverlay").addClass(openCls).attr("aria-hidden", "false");
                        lockScroll();
                        $("[data-i18n]").localize();
                    }, 10);
                    $(document).on("click", "#btnLeftPanelClose, #leftPanelOverlay", closeLeftPanel);
                },
                error: function (xhr, status, error) {
                    console.error("Lỗi:", error);
                }
            });
        });
    })(jQuery);

    // ===== Right Panel =====
    (function ($) {

        function closeRightPanel() {
            $("#rightPanel").removeClass("show").attr("aria-hidden", "true");
            $("#rightPanelOverlay").removeClass("show").attr("aria-hidden", "true");
            unlockScroll();
            setTimeout(function () {
                $("#rightPanel, #rightPanelOverlay").remove();
            }, 250);
        }

        $("#btnRight").on("click", function () {
            if ($("#rightPanel").length) {
                closeRightPanel();
                return;
            }
            $.ajax({
                type: "POST",
                url: "Notify_mobile.aspx/GetRightPanelContent",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                data: "{}",
                success: function (response) {
                    $("body").append(response.d);
                    setTimeout(function () {
                        $("#rightPanel").addClass("show").attr("aria-hidden", "false");
                        $("#rightPanelOverlay").addClass("show").attr("aria-hidden", "false");
                        lockScroll();
                        $("[data-i18n]").localize(); 
                    }, 10);
                    $(document).on("click", "#btnRightPanelClose, #rightPanelOverlay", closeRightPanel);
                },
                error: function (xhr, status, error) {
                    console.error("Lỗi:", error);
                }
            });
        });
    })(jQuery);
</script>



<%--open camera + QR scan--%>
<script>
    (function () {
        var stream = null;
        var scanActive = false;
        var animFrame = null;

        // ===== Mở camera =====
        $(document).on('click', '#btnCamera', function () {
            openCamera();
        });

        function openCamera() {
            var overlay = document.getElementById('cameraOverlay');
            var qrResult = document.getElementById('qrResult');
            var qrHint = document.getElementById('qrHint');
            if (!overlay) return;

            overlay.style.display = 'flex';
            qrResult.style.display = 'none';
            qrHint.style.display = 'block';
            scanActive = false;

            // ← Đảm bảo stream cũ đã release hoàn toàn trước khi mở mới
            var video = document.getElementById('cameraStream');
            video.srcObject = null;
            video.load();

            setTimeout(function () {
                navigator.mediaDevices.getUserMedia({ video: { facingMode: 'environment' }, audio: false })
                    .then(function (s) {
                        stream = s;
                        video.srcObject = s;

                        video.onloadedmetadata = function () {
                            video.play()
                                .then(function () {
                                    scanActive = true;
                                    requestAnimationFrame(scanQR);
                                })
                                .catch(function (e) {
                                    console.warn('play() failed, retrying...', e);
                                    setTimeout(function () {
                                        video.play().then(function () {
                                            scanActive = true;
                                            requestAnimationFrame(scanQR);
                                        });
                                    }, 100);
                                });
                        };
                    })
                    .catch(function (err) {
                        alert('Không thể truy cập camera: ' + err.message);
                        overlay.style.display = 'none';
                    });
            }, 400); // ← tăng lên 400ms để iOS kịp release stream cũ
        }

        // ===== Scan QR liên tục =====
        function scanQR() {
            if (!scanActive) return;

            var video = document.getElementById('cameraStream');
            var canvas = document.getElementById('captureCanvas');

            if (video.readyState === video.HAVE_ENOUGH_DATA) {
                canvas.width = video.videoWidth;
                canvas.height = video.videoHeight;
                var ctx = canvas.getContext('2d');
                ctx.drawImage(video, 0, 0, canvas.width, canvas.height);
                var imageData = ctx.getImageData(0, 0, canvas.width, canvas.height);

                var code = jsQR(imageData.data, imageData.width, imageData.height, {
                    inversionAttempts: 'dontInvert'
                });

                if (code) {
                    onQRFound(code.data);
                    return; // dừng scan
                }
            }

            animFrame = requestAnimationFrame(scanQR);
        }

        // ===== Khi tìm thấy QR =====
        function onQRFound(data) {
            scanActive = false;

            // Dừng camera
            if (stream) {
                stream.getTracks().forEach(function (t) { t.stop(); });
                stream = null;
            }

            var qrHint = document.getElementById('qrHint');
            var qrResult = document.getElementById('qrResult');
            var qrResultText = document.getElementById('qrResultText');
            var qrResultLink = document.getElementById('qrResultLink');

            qrHint.style.display = 'none';
            qrResultText.textContent = data;

            // Kiểm tra có phải URL không
            var isUrl = /^https?:\/\//i.test(data);
            if (isUrl) {
                qrResultLink.style.display = 'inline-block';
                qrResultLink.href = 'javascript:void(0)';
                qrResultLink.onclick = function () {
                    window.location.href = data; // mở trong app, không ra Safari
                };
            } else {
                qrResultLink.style.display = 'none';
            }

            qrResult.style.display = 'block';
        }

        // ===== Quét lại =====
        $(document).on('click', '#btnScanAgain', function () {
            var qrResult = document.getElementById('qrResult');
            var qrHint = document.getElementById('qrHint');
            qrResult.style.display = 'none';
            qrHint.style.display = 'block';
            scanActive = true;
            openCamera();
        });

        // ===== Đóng camera =====
        $(document).on('click', '#btnCloseCamera', closeCamera);
        $(document).on('click', '#cameraOverlay', function (e) {
            if (e.target === this) closeCamera();
        });



        function closeCamera() {
            scanActive = false;
            if (animFrame) cancelAnimationFrame(animFrame);

            var video = document.getElementById('cameraStream');

            // ← Release stream dứt điểm
            if (stream) {
                stream.getTracks().forEach(function (t) {
                    t.stop();
                    stream.removeTrack(t); // ← remove hẳn track khỏi stream
                });
                stream = null;
            }

            if (video) {
                video.onloadedmetadata = null; // ← clear event cũ
                video.pause();          // ← pause trước
                video.srcObject = null;
                video.load();           // ← reset element
            }

            var overlay = document.getElementById('cameraOverlay');
            var qrResult = document.getElementById('qrResult');
            var qrHint = document.getElementById('qrHint');

            if (overlay) overlay.style.display = 'none';
            if (qrResult) qrResult.style.display = 'none';
            if (qrHint) qrHint.style.display = 'block';
        }

        // Tự động dừng camera khi user tắt app / chuyển tab
        document.addEventListener('visibilitychange', function () {
            if (document.hidden) {
                // App bị background → dừng camera
                if (stream) {
                    closeCamera();
                }
            }
        });

    })();
</script>