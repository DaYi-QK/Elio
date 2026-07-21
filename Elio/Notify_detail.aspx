<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Notify_detail.aspx.cs" Inherits="Notify_detail" %>

<%@ Register Src="~/WUC_Style.ascx" TagPrefix="uc1" TagName="WUC_Style" %>
<%@ Register Src="~/WUC_BottomJs.ascx" TagPrefix="uc1" TagName="WUC_BottomJs" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title>奧林巴斯</title>
    <uc1:WUC_Style runat="server" ID="WUC_Style" />

    <script src="https://unpkg.com/jquery@3.6.0/dist/jquery.min.js"></script>
    <script src="https://unpkg.com/i18next@21.6.14/i18next.min.js"></script>
    <script src="https://unpkg.com/jquery-i18next@1.2.1/dist/umd/jquery-i18next.min.js"></script>
    <script src="https://unpkg.com/i18next-http-backend@1.4.5/i18nextHttpBackend.min.js"></script>

    <%-- Các script và CSS khác giữ nguyên --%>
    <script src="https://unpkg.com/jquery@3.6.0/dist/jquery.min.js"></script>
    <link rel="stylesheet" href="https://maxcdn.bootstrapcdn.com/bootstrap/3.4.1/css/bootstrap.min.css">
    <script src="https://kit.fontawesome.com/9a5346670e.js" crossorigin="anonymous"></script>

    <style>
        /* đảm bảo thừa kế chiều cao */
.container-fluid,
.wrapper,
.wrap-right,
.card-inner {
    min-height: 100vh;
}

        .flex-body label {
            flex: 0 0 100px;
        
            }

    </style>
    <%--/* --- Toàn bộ CSS của bạn giữ nguyên --- */--%>
    <!-- 電腦版樣式 -->
    <style>
        .main-content {
            flex: 1;
            background-color: transparent;
            font-family: 'Microsoft JhengHei', '微軟正黑體', sans-serif;
        }

        .article-header {
            display: flex;
            justify-content: space-between;
            align-items: center;
            font-size: 14px;
        }

        .breadcrumb {
            display: flex;
            align-items: center;
            gap: 8px;
            color: #666;
            background-color: transparent;
        }

            .breadcrumb a {
                text-decoration: none;
                color: black;
            }

                .breadcrumb a:hover {
                    text-decoration: underline;
                }

                .breadcrumb a.current {
                    color: #007bff;
                    font-weight: bold;
                }

            .breadcrumb svg {
                vertical-align: middle;
            }

        .back-button {
            display: flex;
            align-items: center;
            gap: 5px;
            padding: 6px 12px;
            background-color: #e0e0e0;
            border: 1px solid #c7c7c7;
            border-radius: 4px;
            text-decoration: none;
            color: #444;
            font-weight: bold;
        }

            .back-button:hover {
                background-color: #d1d1d1;
            }

        .announcement-article {
            background-color: #ffffff;
            border: 1px solid #dcdcdc;
        }

        .article-title-section {
            display: flex;
            justify-content: space-between;
            align-items: flex-start;
            padding: 20px;
            background-color: #f0f0f0;
            border-bottom: 1px solid #dcdcdc;
        }

            .article-title-section h1 {
                font-size: 22px;
                color: #333;
                margin: 0;
                flex-grow: 1;
            }

        .article-meta {
            flex-shrink: 0;
            text-align: right;
            color: #666;
            font-size: 14px;
            padding-left: 20px;
        }

            .article-meta span {
                display: block;
            }

        .article-body-wrapper {
            height: 600px;
            overflow-y: auto;
            padding: 25px;
        }

            .article-body-wrapper::-webkit-scrollbar {
                width: 8px;
            }

            .article-body-wrapper::-webkit-scrollbar-track {
                background: #f1f1f1;
            }

            .article-body-wrapper::-webkit-scrollbar-thumb {
                background: #c1c1c1;
                border-radius: 4px;
            }

                .article-body-wrapper::-webkit-scrollbar-thumb:hover {
                    background: #a8a8a8;
                }

        .article-content {
            line-height: 1.8;
            color: #333;
        }

            .article-content h3 {
                font-size: 18px;
                margin-top: 2em;
                margin-bottom: 0.8em;
            }

            .article-content p {
                margin-top: 0;
                margin-bottom: 1em;
                text-align: justify;
            }
    </style>

    <!-- 手機版樣式 -->
    <style>
        /* === 手機版（<=900px） === */
        @media (max-width:900px) {

            /* 左右改直式，各自佔滿寬度 */
            .col-sm-3, .col-sm-9 {
                width: 100% !important;
                float: none !important;
            }

            /* 公告資訊外框 */
            .panel-soft {
                background: #fff;
                border: 1px solid #e0e0e0;
                border-radius: 8px;
                margin-bottom: 15px;
            }

                .panel-soft .panel-title {
                    font-weight: 700;
                    font-size: 18px;
                    letter-spacing: 2px;
                    color: #777;
                    text-align: center;
                    background: #dcd6cf;
                    border-radius: 8px 8px 0 0;
                    padding: 8px 0;
                }

            /*  分類清單 按鈕 5,1fr  */
            .menu-mini {
                display: grid !important;
                grid-template-columns: repeat(5, 1fr);
                gap: 8px;
                padding: 10px;
            }

                /* 每個分類按鈕 */
                .menu-mini .list-group-item {
                    display: flex;
                    align-items: center;
                    justify-content: center;
                    background: #fff;
                    color: #111;
                    border: 1px solid #ddd;
                    border-radius: 4px;
                    padding: 10px 6px;
                    font-size: 13px;
                    font-weight: normal;
                    text-align: center;
                    white-space: nowrap;
                    overflow: hidden;
                    text-overflow: ellipsis;
                    position: relative;
                }

                    /* 移除箭頭與徽章 */
                    .menu-mini .list-group-item .menu-arrow,
                    .menu-mini .list-group-item .badge {
                        display: none !important;
                    }

                    /* hover / active 效果 */
                    .menu-mini .list-group-item:hover {
                        background: #f5f5f5;
                    }

                    .menu-mini .list-group-item.active {
                        color: #1976d2 !important;
                        font-weight: bold;
                        background: #fff !important;
                    }

            /* 搜尋與分頁 */
            .search-container {
                flex-direction: column;
                align-items: stretch;
                gap: 8px;
                margin-top: 12px;
            }

            .page-footer {
                flex-direction: column;
                gap: 10px;
                align-items: stretch;
            }

            .pagination {
                justify-content: center;
                flex-wrap: wrap;
            }

            /* === 手機：分類輪播 Start === */
            #catMenuRaw {
                display: none !important;
            }

            #catCarousel {
                display: block !important;
                padding: 10px;
            }

                #catCarousel .menu-viewport {
                    overflow: hidden;
                    position: relative;
                }

                #catCarousel .menu-track {
                    display: flex;
                    will-change: transform;
                    transition: transform 300ms ease;
                }

                #catCarousel .menu-page {
                    flex: 0 0 100%;
                    padding: 0;
                }

                    #catCarousel .menu-page .menu-mini {
                        display: grid !important;
                        grid-template-columns: repeat(5, 1fr); /* 只顯示一列5顆 */
                        gap: 8px;
                    }

                /* 圓點頁碼 */
                #catCarousel .menu-dots {
                    display: flex;
                    justify-content: center;
                    gap: 6px;
                    padding: 8px 0 2px;
                }

                    #catCarousel .menu-dots .dot {
                        width: 8px;
                        height: 8px;
                        border-radius: 50%;
                        background: #cfcfcf;
                    }

                        #catCarousel .menu-dots .dot.active {
                            background: #8a8a8a;
                        }
            /* === 手機：分類輪播 End === */
        }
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
                                <main class="main-content">

                                    <!--  手機版顯示 公告資訊 Start  -->
                                    <div class="row visible-xs visible-sm">
                                        <div class="col-sm-3">
                                            <div class="panel-soft">
                                                <div class="panel-title">公 告 資 訊</div>
                                                <div class="menu-mini list-group" id="catMenuRaw">
                                                    <asp:Repeater ID="rptCategories" runat="server" OnItemCommand="rptCategories_ItemCommand">
                                                        <ItemTemplate>
                                                            <asp:LinkButton ID="lnkCategory" runat="server"
                                                                CssClass='<%# "list-group-item " + (Eval("IsActive").ToString() == "True" ? "active" : "") %>'
                                                                CommandName="SelectCategory"
                                                                CommandArgument='<%# Eval("CategoryCode") %>'>
                                  <%# Eval("CategoryName") %>
                                  <i class="fa-solid fa-chevron-right menu-arrow"></i>
                                                            </asp:LinkButton>
                                                        </ItemTemplate>
                                                    </asp:Repeater>
                                                </div>

                                                <!-- 手機分類 輪播 UI -->
                                                <div id="catCarousel" class="menu-carousel" aria-hidden="true" style="display: none;">
                                                    <div class="menu-viewport">
                                                        <div class="menu-track" id="catTrack">
                                                            <!-- JS .menu-page -->
                                                        </div>
                                                    </div>
                                                    <div class="menu-dots" id="catDots">
                                                        <!-- JS 圓點 -->
                                                    </div>
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                    <!--  手機版顯示 公告資訊 End  -->

                                    <!--  內容 Start  -->
                                    <!-- 麵包屑與返回按鈕 -->
                                    <header class="article-header">
                                        <nav class="breadcrumb">
                                            <a href="#"><i class="fa-solid fa-house"></i></a>
                                            <span>&gt;</span>
                                            <a href="Notify.aspx" data-i18n="notify">公告資訊</a>
                                            <span>&gt;</span>
                                            <asp:HyperLink ID="hlCategoryBreadcrumb" runat="server"></asp:HyperLink>
                                            <span>&gt;</span>
                                            <a href="#" class="current">
                                                <asp:Literal ID="ltrBreadcrumbTitle" runat="server"></asp:Literal>
                                            </a>
                                        </nav>
                                        <nav class="breadcrumb">
                                            <asp:HyperLink ID="hlBack" runat="server" CssClass="back-button">
                                <span data-i18n="return">返回</span>
                                <svg xmlns="http://www.w3.org/2000/svg" width="16" height="16" fill="currentColor" viewBox="0 0 16 16"><path fill-rule="evenodd" d="M8 3a5 5 0 1 0 4.546 2.914.5.5 0 0 1 .908-.417A6 6 0 1 1 8 2v1z" /><path d="M8 4.466V.534a.25.25 0 0 1 .41-.192l2.36 1.966c.12.1.12.284 0 .384L8.41 4.658A.25.25 0 0 1 8 4.466z" /></svg>
                                            </asp:HyperLink>
                                        </nav>
                                    </header>

                                    <!-- 文章內容 -->
                                    <article class="announcement-article">
                                        <div class="article-title-section">
                                            <h1>
                                                <asp:Literal ID="ltrArticleTitle" runat="server"></asp:Literal></h1>
                                            <div class="article-meta text-start">
                                                <span>
                                                    <label data-i18n="viewcount">觀看次數</label>
                                                    :
                                                    <asp:Literal ID="ltrViewCount" runat="server"></asp:Literal></span>
                                                <span>
                                                    <label data-i18n="datepublish">發布日期</label>
                                                    :
                                                    <asp:Literal ID="ltrPublishDate" runat="server"></asp:Literal></span>
                                                <span id="blockread" runat="server">
                                                    <button type="button" class="back-button" data-i18n="markread" id="markread">Read</button>
                                                </span>
                                            </div>
                                        </div>
                                        <div class="article-body-wrapper">
                                            <div class="article-content">
                                                <asp:Literal ID="ltrArticleContent" runat="server"></asp:Literal>
                                            </div>
                                        </div>
                                    </article>
                                    <!--  內容 End  -->
                                </main>
                            </div>
                        </div>
                    </div>
                </div>
            </article>
        </div>

        <asp:HiddenField ID="hidNotifyId" runat="server" ClientIDMode="Static" />


    </form>

    <uc1:WUC_BottomJs runat="server" ID="WUC_BottomJs" />
    <script src="https://maxcdn.bootstrapcdn.com/bootstrap/3.4.1/js/bootstrap.min.js"></script>



    <%-- Các script khác giữ nguyên --%>
    <script type="text/javascript">
        $(document).ready(function () {
            // Tìm tất cả thẻ a nằm trong vùng nội dung (notify-body)
            // Loại trừ các link nội bộ hoặc nút quay lại nếu cần
            $(".article-content a").each(function () {
                var href = $(this).attr("href");

                // Chỉ xử lý nếu có đường dẫn và đường dẫn bắt đầu bằng http (link ngoài)
                if (href && (href.startsWith("http://") || href.startsWith("https://"))) {
                    $(this).attr("target", "_blank"); // Ép mở tab mới
                    $(this).attr("rel", "noopener noreferrer"); // Bảo mật & Hiệu năng
                }
            });
        });
    </script>


</body>
</html>



<!-- 手機版公告選單 輪播功能 -->
<script>
    /* 手機分類選單：2×5 分頁滑動＋圓點 */
    jQuery(function ($) {

        var PAGE_SIZE = 5;   // 每頁個數 自定義 5的倍數 優先
        var cur = 0;          // 目前頁索引（0-based）
        var pages = 0;        // 總頁數
        var startX = 0, deltaX = 0, isTouching = false;

        function isMobile() { return window.matchMedia('(max-width:900px)').matches; }

        function buildPages() {
            var $raw = $('#catMenuRaw');
            var $items = $raw.children('.list-group-item');
            if ($items.length === 0) { return; }

            // 只在手機分頁；桌機恢復原樣
            if (!isMobile()) {
                $('#catCarousel').hide().attr('aria-hidden', 'true');
                $raw.show();
                return;
            }

            // 生成 page 結構
            var $track = $('#catTrack').empty();
            var $dots = $('#catDots').empty();

            pages = Math.ceil($items.length / PAGE_SIZE);
            for (var p = 0; p < pages; p++) {
                var $page = $('<div class="menu-page"></div>');
                var $grid = $('<div class="menu-mini list-group"></div>');
                var start = p * PAGE_SIZE;
                var end = Math.min(start + PAGE_SIZE, $items.length);

                // slice 並搬移節點（clone 會丟失事件，這裡用 detach/append 保留 LinkButton 產物）
                for (var i = start; i < end; i++) {
                    $grid.append($items.eq(i));
                }
                $page.append($grid);
                $track.append($page);

                var $dot = $('<span class="dot"></span>').attr('data-i', p);
                $dots.append($dot);
            }

            // 顯示輪播、隱藏原清單
            $('#catCarousel').show().attr('aria-hidden', 'false');
            $raw.hide();

            cur = Math.min(cur, pages - 1); // 若重建後頁數變少
            updateUI(true);
            bindDots();
        }

        function updateUI(instant) {
            var $track = $('#catTrack');
            var w = $('#catCarousel .menu-viewport').innerWidth();
            var x = -cur * w;
            if (instant) { $track.css('transition', 'none'); }
            $track.css('transform', 'translateX(' + x + 'px)');
            if (instant) {
                // 下一幀恢復 transition
                requestAnimationFrame(function () { $track[0].offsetHeight; $track.css('transition', 'transform 300ms ease'); });
            }
            // dots
            $('#catDots .dot').removeClass('active').eq(cur).addClass('active');
        }

        function bindDots() {
            $('#catDots .dot').off('click').on('click', function () {
                cur = parseInt($(this).attr('data-i'), 10) || 0;
                updateUI(false);
            });
        }

        // 觸控滑動
        (function bindTouch() {
            var $vp = $('#catCarousel .menu-viewport');
            $vp.off('.swp'); // 命名空間清除

            $vp.on('touchstart.swp', function (e) {
                if (!isMobile()) return;
                isTouching = true;
                startX = e.originalEvent.touches[0].clientX;
                deltaX = 0;
                $('#catTrack').css('transition', 'none'); // 拖曳時取消動畫
            });

            $vp.on('touchmove.swp', function (e) {
                if (!isMobile() || !isTouching) return;
                var x = e.originalEvent.touches[0].clientX;
                deltaX = x - startX;
                var w = $vp.innerWidth();
                var base = -cur * w;
                $('#catTrack').css('transform', 'translateX(' + (base + deltaX) + 'px)');
            });

            $vp.on('touchend.swp', function () {
                if (!isMobile() || !isTouching) return;
                isTouching = false;
                var w = $vp.innerWidth();
                // 門檻：滑動超過 25% 或快速 flick 可切頁
                if (Math.abs(deltaX) > w * 0.25) {
                    if (deltaX < 0 && cur < pages - 1) cur++;
                    if (deltaX > 0 && cur > 0) cur--;
                }
                $('#catTrack').css('transition', 'transform 300ms ease');
                updateUI(false);
            });
        })();

        // 初始化 & 監聽尺寸改變
        buildPages();
        $(window).on('resize', function () {
            // 尺寸改變時重建（從 raw 重新切頁）
            if (isMobile()) {
                // 重新把所有項目放回 raw 後再 build，避免重複搬運
                var $trackItems = $('#catTrack .list-group-item');
                if ($trackItems.length) {
                    $('#catMenuRaw').append($trackItems);
                }
            }
            buildPages();
        });

    });
</script>


<!-- Change language -->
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
                loadPath: 'locales/{{lng}}/notify_detail.json'
            }
        }, function (err, t) {
            jqueryI18next.init(i18next, $);
            console.log("i18next current lang:", i18next.language); // ✅ Đặt ở đây
            updateContent(); // dịch toàn trang + cập nhật label
        });

    function updateContent() {
        $('[data-i18n]').localize();
        $('#markread').val(i18next.t('markread'));
    }
</script>

<!-- Handle button read -->
<script>
    document.addEventListener("DOMContentLoaded", function () {
        const btn = document.getElementById("markread");

        btn.addEventListener("click", function (e) {

            e.preventDefault();

            const notifyid = document.getElementById("hidNotifyId").value;
            const labelasread = document.getElementById("blockread");

            if (notifyid === "") {
                alert("ID is empty");
                return;
            }


            $.ajax({
                type: "POST",
                url: "Notify_detail.aspx/MarkAsRead",

                contentType: "application/json; charset=utf-8",
                dataType: "json",
                data: JSON.stringify({ id: notifyid }),
                success: function (res) {
                    if (res.d === "OK") {
                        alert(i18next.t("alert.asread"));
                        labelasread.innerHTML = "✅ " + "<i style='color:red'>" + i18next.t("asread") +"</i>";
                    }
                },
                error: function (xhr) {
                    //let msg = i18next.t("alert.emailFailed");
                    //let msg = i18next.t("Error");
                    //try {
                    //    const j = JSON.parse(xhr.responseText);
                    //    if (j && j.Message) msg += ":\n" + j.Message;
                    //} catch {
                    //    msg += ":\n" + (xhr.responseText || "");
                    //}
                    //alert(msg);
                    console.error(xhr.responseText);
                }
            });

            //console.log(notifyid);
        });
    });
</script>
