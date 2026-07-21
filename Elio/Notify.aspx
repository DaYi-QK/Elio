<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Notify.aspx.cs"
    Inherits="Notify" %>

<%@ Register Src="~/WUC_Style.ascx" TagPrefix="uc1"
    TagName="WUC_Style" %>
<%@ Register Src="~/WUC_BottomJs.ascx" TagPrefix="uc1"
    TagName="WUC_BottomJs" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title>奧林巴斯 - 公告資訊</title>
    <uc1:WUC_Style runat="server" ID="WUC_Style" />

    <script src="https://unpkg.com/jquery@3.6.0/dist/jquery.min.js"></script>
    <script src="https://unpkg.com/i18next@21.6.14/i18next.min.js"></script>
    <script src="https://unpkg.com/jquery-i18next@1.2.1/dist/umd/jquery-i18next.min.js"></script>
    <script src="https://unpkg.com/i18next-http-backend@1.4.5/i18nextHttpBackend.min.js"></script>

    <script src="https://unpkg.com/jquery@3.6.0/dist/jquery.min.js"></script>
    <link
        rel="stylesheet"
        href="https://maxcdn.bootstrapcdn.com/bootstrap/3.4.1/css/bootstrap.min.css" />
    <script
        src="https://kit.fontawesome.com/9a5346670e.js"
        crossorigin="anonymous"></script>
    <!-- 電腦版樣式 -->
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
        /* kéo nền khối chính tới đáy màn hình */
        .panel-soft .panel-title {
            font-weight: 700;
            font-size: 20px;
            letter-spacing: 3px;
            color: #777;
            text-align: center;
            background: #dcd6cf;
            border-radius: 8px 8px 0 0;
            padding: 8px 0;
        }

        .list-group-item {
            font-weight: bold;
        }

        .menu-mini .list-group-item .badge,
        .menu-mini .list-group-item i.fa-circle-caret-right {
            display: none;
        }

        .menu-mini .list-group-item {
            position: relative;
            padding-right: 38px;
            background: white;
            color: #111;
            border: 0;
            display: block;
            padding: 10px 15px;
            text-decoration: none;
        }

            .menu-mini .list-group-item .menu-arrow {
                position: absolute;
                right: 12px;
                top: 50%;
                transform: translateY(-50%);
                width: 22px;
                height: 22px;
                line-height: 22px;
                text-align: center;
                border-radius: 50%;
                background: #555;
                color: #fff;
                font-size: 12px;
            }

            .menu-mini .list-group-item:hover {
                background-color: #f5f5f5;
            }

                .menu-mini .list-group-item:hover .menu-arrow {
                    background: #666;
                }

            .menu-mini .list-group-item.active,
            .menu-mini .list-group-item.active:focus,
            .menu-mini .list-group-item.active:hover {
                background: white !important;
                color: #1976d2 !important;
                text-decoration: none;
            }

                .menu-mini .list-group-item.active .menu-arrow {
                    background: #1976d2;
                    color: #fff;
                }

        .announcement-content {
            font-family: "Microsoft JhengHei", "微軟正黑體", Arial, sans-serif;
            color: #4a4a4a;
        }

        .breadcrumb-mobile-only {
            display: none;
        }
        /* 桌機隱藏麵包屑 */

        .content-header .title-container {
            position: relative;
            padding-left: 20px;
        }

            .content-header .title-container::before {
                content: "";
                position: absolute;
                left: 0;
                top: 0;
                bottom: 0;
                width: 8px;
                background-color: #8a8a8a;
            }

        .content-header h1 {
            font-size: 28px;
            color: #5f5f5f;
            font-weight: bold;
            letter-spacing: 0.2em;
            margin: 0;
        }

        .search-container {
            display: flex;
            align-items: center;
            margin-bottom: 20px;
            margin-top: 20px;
        }

            .search-container label {
                color: #5f5f5f;
                font-size: 15px;
                margin-right: 10px;
                white-space: nowrap;
            }

        .search-box {
            display: flex;
            flex-grow: 1;
            border: 1px solid #b3b3b3;
            background-color: transparent;
        }

            .search-box input {
                flex-grow: 1;
                border: none;
                outline: none;
                padding: 8px 15px;
                font-size: 14px;
                background-color: transparent;
            }

                .search-box input::placeholder {
                    color: #c0c0c0;
                    letter-spacing: 0.3em;
                }

            .search-box a {
                border: none;
                border-left: 2px solid #b3b3b3;
                background-color: transparent;
                padding: 0 12px;
                cursor: pointer;
                display: flex;
                align-items: center;
                justify-content: center;
                color: #777;
            }

                .search-box a:hover {
                    background-color: #f0f0f0;
                    text-decoration: none;
                }

        .table-wrapper {
            background-color: #ffffff;
            border: 1px solid #e0e0e0;
            min-height: 485px;
            overflow-y: auto;
        }

        .announcement-table {
            width: 100%;
            border-collapse: collapse;
        }

            .announcement-table thead th {
                background-color: #cfcaca;
                padding: 12px 10px;
                text-align: center;
                font-weight: bold;
                font-size: 15px;
                color: #5f5f5f;
                position: sticky;
                top: 0;
                z-index: 1;
            }

            .announcement-table tbody td {
                padding: 12px 10px;
                border-bottom: 1px solid #e8e8e8;
                vertical-align: middle;
                font-size: 14px;
            }

            .announcement-table tbody tr:hover {
                background-color: #f9f9f9;
            }

            .announcement-table .col-title {
                width: 50%;
                text-align: left;
            }

            .announcement-table .col-createby {
                width: 20%;
                text-align: center;
            }

            .announcement-table .col-date {
                width: 20%;
                text-align: center;
            }

            .announcement-table .col-views {
                width: 10%;
                text-align: center;
            }

            .announcement-table .col-title a {
                text-decoration: none;
                color: #4a4a4a;
            }

                .announcement-table .col-title a:hover {
                    text-decoration: underline;
                }

        .page-footer {
            display: flex;
            justify-content: space-between;
            align-items: center;
            margin-top: 5px;
            padding: 0 5px;
            font-size: 14px;
        }

        .show-per-page {
            display: flex;
            align-items: center;
        }

            .show-per-page label {
                margin-right: 8px;
            }

            .show-per-page select {
                padding: 5px;
                border: 1px solid #ccc;
                border-radius: 4px;
            }

        .pagination {
            display: flex;
            align-items: center;
            gap: 5px;
        }

            .pagination a,
            .pagination span {
                color: #5f5f5f;
                text-decoration: none;
                padding: 5px 10px;
                border: 1px solid #ddd;
                background-color: #fff;
            }

                .pagination a:hover {
                    background-color: #f0f0f0;
                    border-color: #ccc;
                }

            .pagination .current {
                background-color: #f0f0f0;
                border-color: #ccc;
                font-weight: bold;
                color: #333;
            }
    </style>
    <!-- 手機版樣式 -->
    <style>
        /* === 手機版（<=900px） === */
        @media (max-width: 900px) {
            /* 左右改直式，各自佔滿寬度 */
            .col-sm-3,
            .col-sm-9 {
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

            /* 麵包屑 Start */
            .breadcrumb-mobile-only {
                display: block;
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
            /* 麵包屑 End */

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
                                <div class="center-wrap">
                                    <div class="row">
                                        <!--  左側內容 & 手機版上 Start -->
                                        <div class="col-sm-3">
                                            <div class="panel-soft">
                                                <div class="panel-title" data-i18n="an_info">
                                                    公 告 資 訊
                                                </div>
                                                <div class="menu-mini list-group" id="catMenuRaw">
                                                    <asp:Repeater
                                                        ID="rptCategories"
                                                        runat="server"
                                                        OnItemCommand="rptCategories_ItemCommand">
                                                        <ItemTemplate>
                                                            <a href='<%# BuildCategoryUrl(Eval("CategoryCode").ToString()) %>'
                                                                class='list-group-item <%# (Eval("IsActive").ToString() == "True" ? "active" : "") %>'>
                                                                <%# Eval("CategoryName") %>
                                                                <i class="fa-solid fa-chevron-right menu-arrow"></i>
                                                            </a>
                                                        </ItemTemplate>
                                                    </asp:Repeater>
                                                </div>

                                                <!-- 手機分類 輪播 UI -->
                                                <div
                                                    id="catCarousel"
                                                    class="menu-carousel"
                                                    aria-hidden="true"
                                                    style="display: none">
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
                                        <!--  左側內容 & 手機版上 End -->

                                        <!-- 右側內容 & 手機版下 Start -->
                                        <div class="col-sm-9">
                                            <!-- 麵包屑 Start -->
                                            <%--
                        <header class="article-header breadcrumb-mobile-only">
                          <nav class="breadcrumb">
                            <a href="#"><i class="fa-solid fa-house"></i></a>
                            <span>&gt;</span>
                            <a href="Notify.aspx">公告資訊</a>
                            <span>&gt;</span>
                            <a href="#" class="current">
                              <asp:Literal
                                ID="ltrCategoryBreadcrumb"
                                runat="server"
                              ></asp:Literal>
                            </a>
                          </nav>
                        </header>
                                            --%>
                                            <!-- 麵包屑 End -->
                                            <div class="announcement-content">
                                                <header class="content-header">
                                                    <div class="title-container">
                                                        <!-- 最新公告 -->
                                                        <h1>
                                                            <asp:Literal
                                                                ID="ltrCategoryTitle"
                                                                runat="server"></asp:Literal>
                                                        </h1>
                                                    </div>
                                                    <div class="search-container">
                                                        <label data-i18n="keyword">關鍵字搜尋：</label>
                                                        <div class="search-box">
                                                            <asp:TextBox
                                                                ID="txtKeyword"
                                                                runat="server"
                                                                placeholder="請輸入關鍵字"
                                                                data-i18n="[placeholder]enterTitle"></asp:TextBox>
                                                            <%--<asp:LinkButton
                                  ID="btnSearch"
                                  runat="server"
                                  OnClick="btnSearch_Click"
                                  CssClass="search-link-button"
                                >
                                  <svg
                                    xmlns="http://www.w3.org/2000/svg"
                                    width="16"
                                    height="16"
                                    fill="currentColor"
                                    viewBox="0 0 16 16"
                                  >
                                    <path
                                      d="M11.742 10.344a6.5 6.5 0 1 0-1.397 1.398h-.001c.03.04.062.078.098.115l3.85 3.85a1 1 0 0 0 1.415-1.414l-3.85-3.85a1.007 1.007 0 0 0-.115-.1zM12 6.5a5.5 5.5 0 1 1-11 0 5.5 5.5 0 0 1 11 0z"
                                    />
                                  </svg> </asp:LinkButton
                                >--%>

                                                            <button
                                                                type="button"
                                                                id="btnSearch"
                                                                class="search-link-button">
                                                                <svg
                                                                    xmlns="http://www.w3.org/2000/svg"
                                                                    width="35"
                                                                    height="16"
                                                                    fill="currentColor"
                                                                    viewBox="0 0 16 16">
                                                                    <path
                                                                        d="M11.742 10.344a6.5 6.5 0 1 0-1.397 1.398h-.001c.03.04.062.078.098.115l3.85 3.85a1 1 0 0 0 1.415-1.414l-3.85-3.85a1.007 1.007 0 0 0-.115-.1zM12 6.5a5.5 5.5 0 1 1-11 0 5.5 5.5 0 0 1 11 0z" />
                                                                </svg>
                                                            </button>
                                                        </div>
                                                    </div>
                                                </header>

                                                <!-- 表格與分頁區塊 -->
                                                <div class="table-wrapper">
                                                    <table class="announcement-table">
                                                        <thead>
                                                            <tr>
                                                                <th
                                                                    class="col-title"
                                                                    scope="col"
                                                                    data-i18n="title">標題
                                                                </th>
                                                                <th
                                                                    class="col-createby"
                                                                    scope="col"
                                                                    data-i18n="createby">Create by
                                                                </th>

                                                                <th
                                                                    class="col-date"
                                                                    scope="col"
                                                                    data-i18n="datepublish">發佈日期
                                                                </th>
                                                                <th
                                                                    class="col-views"
                                                                    scope="col"
                                                                    data-i18n="view">觀看次數
                                                                </th>
                                                            </tr>
                                                        </thead>
                                                        <tbody>
                                                            <asp:Repeater
                                                                ID="rptAnnouncements"
                                                                runat="server">
                                                                <ItemTemplate>
                                                                    <tr>
                                                                        <td class="col-title">
                                                                            <a
                                                                                href='Notify_detail.aspx?id=<%# Eval("NotifyPublished_ID") %>'><%# Eval("NotifyPublished_Title")
                                                                                %></a>
                                                                        </td>
                                                                        <td class="col-createby">
                                                                            <%# Eval("CreatedByName") %>
                                                                            (<%# Eval("NotifyPublished_CreatedBy") %>)
                                                                        </td>
                                                                        <td class="col-date">
                                                                            <%# Eval("NotifyPublished_PublishDate","{0:yyyy/MM/dd}") %>
                                                                        </td>
                                                                        <td class="col-views">
                                                                            <a
                                                                                href='Notify_view.aspx?id=<%# Eval("NotifyPublished_ID") %>'><%# Eval("NotifyPublished_ViewCount")
                                                                                %></a>
                                                                        </td>
                                                                    </tr>
                                                                </ItemTemplate>
                                                            </asp:Repeater>
                                                            <asp:Literal
                                                                ID="ltrEmptyMessage"
                                                                runat="server"
                                                                Visible="false"></asp:Literal>
                                                        </tbody>
                                                    </table>
                                                </div>

                                                <footer class="page-footer">
                                                    <div class="show-per-page">
                                                        <label data-i18n="showperpage">每頁顯示</label>
                                                        <asp:DropDownList
                                                            ID="ddlPageSize"
                                                            runat="server"
                                                            OnSelectedIndexChanged="ddlPageSize_Changed">
                                                            <asp:ListItem
                                                                Text="10"
                                                                Value="10"></asp:ListItem>
                                                            <asp:ListItem
                                                                Text="20"
                                                                Value="20"
                                                                Selected="True"></asp:ListItem>
                                                            <asp:ListItem
                                                                Text="50"
                                                                Value="50"></asp:ListItem>
                                                            <asp:ListItem
                                                                Text="100"
                                                                Value="100"></asp:ListItem>
                                                        </asp:DropDownList>
                                                    </div>
                                                    <nav class="pagination">
                                                        <asp:Literal
                                                            ID="ltrPagination"
                                                            runat="server"></asp:Literal>
                                                    </nav>
                                                </footer>
                                            </div>
                                        </div>
                                        <!-- 右側內容 & 手機版下 End -->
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
</body>
</html>

<%--pagesize--%>
<!-- Cập nhật lại script xử lý PageSize -->
<script>
    $(function () {
        $("#<%= ddlPageSize.ClientID %>").on("change", function () {
            var newSize = this.value;

            // 1. Lấy URL hiện tại của trình duyệt (đảm bảo đúng domain/port dù ở docker hay đâu)
            var currentUrl = new URL(window.location.href);

            // 2. Cập nhật tham số pageSize
            currentUrl.searchParams.set("pageSize", newSize);

            // 3. Reset về trang 1 khi đổi số lượng hiển thị
            currentUrl.searchParams.set("page", "1");

            // 4. Nếu đang có category hoặc keyword, nó sẽ tự được giữ nguyên do ta lấy từ currentUrl
            // Chuyển hướng
            window.location.href = currentUrl.toString();
        });
    });
</script>

<%--search--%>
<script>
    document.getElementById("btnSearch").addEventListener("click", function () {
        const params = new URLSearchParams(window.location.search);

        params.set(
            "keyword",
            document.getElementById("<%= txtKeyword.ClientID %>").value
        );
        params.set("page", 1);

        window.location.search = params.toString();
    });
</script>

<!-- 手機版公告選單 輪播功能 -->
<script>
    /* 手機分類選單：2×5 分頁滑動＋圓點 */
    jQuery(function ($) {
        var PAGE_SIZE = 5; // 每頁個數 自定義 5的倍數 優先
        var cur = 0; // 目前頁索引（0-based）
        var pages = 0; // 總頁數
        var startX = 0,
            deltaX = 0,
            isTouching = false;

        function isMobile() {
            return window.matchMedia("(max-width:900px)").matches;
        }

        function buildPages() {
            var $raw = $("#catMenuRaw");
            var $items = $raw.children(".list-group-item");
            if ($items.length === 0) {
                return;
            }

            // 只在手機分頁；桌機恢復原樣
            if (!isMobile()) {
                $("#catCarousel").hide().attr("aria-hidden", "true");
                $raw.show();
                return;
            }

            // 生成 page 結構
            var $track = $("#catTrack").empty();
            var $dots = $("#catDots").empty();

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

                var $dot = $('<span class="dot"></span>').attr("data-i", p);
                $dots.append($dot);
            }

            // 顯示輪播、隱藏原清單
            $("#catCarousel").show().attr("aria-hidden", "false");
            $raw.hide();

            cur = Math.min(cur, pages - 1); // 若重建後頁數變少
            updateUI(true);
            bindDots();
        }

        function updateUI(instant) {
            var $track = $("#catTrack");
            var w = $("#catCarousel .menu-viewport").innerWidth();
            var x = -cur * w;
            if (instant) {
                $track.css("transition", "none");
            }
            $track.css("transform", "translateX(" + x + "px)");
            if (instant) {
                // 下一幀恢復 transition
                requestAnimationFrame(function () {
                    $track[0].offsetHeight;
                    $track.css("transition", "transform 300ms ease");
                });
            }
            // dots
            $("#catDots .dot").removeClass("active").eq(cur).addClass("active");
        }

        function bindDots() {
            $("#catDots .dot")
                .off("click")
                .on("click", function () {
                    cur = parseInt($(this).attr("data-i"), 10) || 0;
                    updateUI(false);
                });
        }

        // 觸控滑動
        (function bindTouch() {
            var $vp = $("#catCarousel .menu-viewport");
            $vp.off(".swp"); // 命名空間清除

            $vp.on("touchstart.swp", function (e) {
                if (!isMobile()) return;
                isTouching = true;
                startX = e.originalEvent.touches[0].clientX;
                deltaX = 0;
                $("#catTrack").css("transition", "none"); // 拖曳時取消動畫
            });

            $vp.on("touchmove.swp", function (e) {
                if (!isMobile() || !isTouching) return;
                var x = e.originalEvent.touches[0].clientX;
                deltaX = x - startX;
                var w = $vp.innerWidth();
                var base = -cur * w;
                $("#catTrack").css(
                    "transform",
                    "translateX(" + (base + deltaX) + "px)"
                );
            });

            $vp.on("touchend.swp", function () {
                if (!isMobile() || !isTouching) return;
                isTouching = false;
                var w = $vp.innerWidth();
                // 門檻：滑動超過 25% 或快速 flick 可切頁
                if (Math.abs(deltaX) > w * 0.25) {
                    if (deltaX < 0 && cur < pages - 1) cur++;
                    if (deltaX > 0 && cur > 0) cur--;
                }
                $("#catTrack").css("transition", "transform 300ms ease");
                updateUI(false);
            });
        })();

        // 初始化 & 監聽尺寸改變
        buildPages();
        $(window).on("resize", function () {
            // 尺寸改變時重建（從 raw 重新切頁）
            if (isMobile()) {
                // 重新把所有項目放回 raw 後再 build，避免重複搬運
                var $trackItems = $("#catTrack .list-group-item");
                if ($trackItems.length) {
                    $("#catMenuRaw").append($trackItems);
                }
            }
            buildPages();
        });
    });
</script>

<%-- change language --%> <%--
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
        loadPath: "locales/{{lng}}/notify.json",
      },
    },
    function (err, t) {
      jqueryI18next.init(i18next, $);
      console.log("i18next current lang:", i18next.language); // ✅ Đặt ở đây
      updateContent(); // dịch toàn trang + cập nhật label

      // 🔥 Đổi tiêu đề lớn 最新公告 nằm ở trên cùng
      const titleEl = document.getElementById(
        "<%= ltrCategoryTitle.ClientID %>"
      );
      if (titleEl && titleEl.innerHTML.includes("最新公告")) {
        titleEl.innerHTML = i18next.t("latestAnn");
      }
    }
  );

  function updateContent() {
    $("[data-i18n]").localize();
    //$('#btnSearch').val(i18next.t('Query'));  // áp dụng JSON giữ nguyên asp:Button
    // Chỉ dịch 1 mục này
    translateLatestCategory();
  }

  function translateLatestCategory() {
    document.querySelectorAll(".list-group-item").forEach(function (el) {
      let t = el.textContent.trim();
      if (t === "最新公告") {
        el.childNodes[0].nodeValue = i18next.t("latestAnn");
      }
    });
  }

  window.addEventListener("load", function () {
    const titleEl = document.getElementById("ltrCategoryTitle");

    if (titleEl && titleEl.innerHTML.includes("最新公告")) {
      titleEl.innerHTML = i18next.t("latestAnn");
    }
  });
</script>
--%>

<script>
    // Hàm lấy cookie ngôn ngữ (giữ nguyên của bạn)
    function getCookie(name) {
        var match = document.cookie.match(new RegExp("(^| )" + name + "=([^;]+)"));
        if (match) return match[2];
        return null;
    }

    var savedLang = getCookie("lang") || "en";

    i18next.use(i18nextHttpBackend).init(
        {
            lng: savedLang,
            debug: true,
            fallbackLng: "en",
            backend: {
                loadPath: "locales/{{lng}}/notify.json",
            },
        },
        function (err, t) {
            // Khởi tạo jquery-i18next
            jqueryI18next.init(i18next, $);

            // --- QUAN TRỌNG NHẤT ---
            // Chỉ cần gọi dòng này, nó sẽ tự tìm mọi thẻ có data-i18n (bao gồm thẻ span ta vừa tạo từ C#)
            // và dịch sang ngôn ngữ tương ứng.
            $("body").localize();
        }
    );
</script>
