<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Notify_mobile.aspx.cs" Inherits="Notify_mobile" %>

<%@ Register Src="~/WUC_LeftMenu_Moblie.ascx" TagPrefix="uc1" TagName="WUC_LeftMenu_Moblie" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <title>Caesar</title>

        <%
    string appendStr = ConfigurationManager.AppSettings["appendStr"]; // lấy value từ webconfig
    if (!appendStr.StartsWith("/"))
        appendStr = "/" + appendStr;
%>
    <link rel="icon" href="<%= appendStr + "/icons/caesar-192.png" %>" type="image/x-icon">

    <script src="https://unpkg.com/jquery@3.6.0/dist/jquery.min.js"></script>
    <script src="https://unpkg.com/i18next@21.6.14/i18next.min.js"></script>
    <script src="https://unpkg.com/jquery-i18next@1.2.1/dist/umd/jquery-i18next.min.js"></script>
    <script src="https://unpkg.com/i18next-http-backend@1.4.5/i18nextHttpBackend.min.js"></script>

    <link rel="stylesheet" href="https://maxcdn.bootstrapcdn.com/bootstrap/3.4.1/css/bootstrap.min.css" />
    <script src="https://unpkg.com/jquery@3.6.0/dist/jquery.min.js"></script>
    <script src="https://kit.fontawesome.com/9a5346670e.js" crossorigin="anonymous"></script>

    <!-- Library scan QR -->
    <script src="https://cdn.jsdelivr.net/npm/jsqr@1.4.0/dist/jsQR.js"></script>

    <!-- Main Css -->
    <style>
        html, body {
            height: 100%;
        }

        body {
            margin: 0;
            background: #f7f7f7;
            /*font-family: 'Microsoft JhengHei','微軟正黑體',Arial,sans-serif; */
            font-family: 'Noto Sans TC', sans-serif; 

            color: #333;
        }

        .mobile-wrap {
            min-height: 100%;
            padding-bottom: 64px;
        }

        .content-header {
            padding: 12px 16px;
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

        .table-wrapper {
            background: #fff;
            border: 1px solid #e0e0e0;
        }

        .announcement-table {
            width: 100%;
            border-collapse: collapse;
        }

        .announcement-table thead th {
            background: #cfcaca;
            color: #5f5f5f;
            font-weight: 700;
            text-align: center;
            padding: 12px 10px;
            font-size: 15px;
            position: sticky;
            top: 0;
            z-index: 1;
        }

        .announcement-table tbody td {
            padding: 14px 10px;
            border-bottom: 1px solid #e8e8e8;
            font-size: 14px;
            vertical-align: middle;
        }

        .announcement-table tbody tr:hover {
            background: #f9f9f9;
        }

        .announcement-table .col-title {
            width: 60%;
            text-align: left;
        }

        .announcement-table .col-date {
            width: 20%;
            text-align: center;
            color: #666;
            white-space: nowrap;
        }

        .announcement-table .col-views {
            width: 20%;
            text-align: center;
        }

        .announcement-table .col-title a {
            color: #4a4a4a;
            text-decoration: none;
            font-weight: bold;
        }

        .announcement-table .col-title a:hover {
            text-decoration: underline;
        }

        .announcement-table .col-views a {
            color: #2a72c8;
            text-decoration: none;
        }

        .announcement-table .col-views a:hover {
            text-decoration: underline;
        }

        .announcement-table tbody tr:nth-child(odd) {
            background: #faf7f4;
        }

        .announcement-table tbody tr:nth-child(even) {
            background: #f5f0ea;
        }

        .announcement-table tbody tr:hover {
            background: #efe7df;
        }

        .page-footer {
            display: flex;
            justify-content: center;
            align-items: center;
            gap: 18px;
            padding: 10px 8px;
            background: #fff;
            border: 1px solid #e0e0e0;
            border-top: 0;
        }

        .show-per-page {
            display: flex;
            align-items: center;
            gap: 8px;
            font-size: 14px;
            color: #5f5f5f;
        }

        .show-per-page select {
            padding: 5px 8px;
            border: 1px solid #cfc7bf;
            border-radius: 4px;
            background: #fff;
        }

        .pagination-center {
            display: flex;
            align-items: center;
            gap: 6px;
        }

        .pagination-center a, .pagination-center span {
            color: #5f5f5f;
            text-decoration: none;
            padding: 5px 10px;
            border: 1px solid #ddd;
            background: #fff;
        }

        .pagination-center a:hover {
            background: #f0f0f0;
            border-color: #ccc;
        }

        .pagination-center .current {
            background: #f0f0f0;
            border-color: #ccc;
            font-weight: bold;
            color: #333;
        }

        @media (max-width: 900px) {
            /* 1. Thiết lập bảng cố định độ rộng 100% màn hình */
            .announcement-table {
                width: 100%;
                table-layout: fixed; /* Quan trọng: Ép bảng theo kích thước định sẵn, không tràn */
            }

                /* 2. Cài đặt chung cho các ô */
                .announcement-table th,
                .announcement-table td {
                    padding: 8px 4px; /* Giảm padding để tiết kiệm chỗ */
                    font-size: 13px; /* Font chữ nhỏ lại một chút */
                    vertical-align: middle; /* Canh giữa theo chiều dọc */
                    word-wrap: break-word; /* Cho phép xuống dòng nếu chữ dài */
                    white-space: normal; /* Cho phép xuống dòng */
                }

                /* 3. Cấu hình độ rộng từng cột */

                /* Cột 1: Tiêu đề - Cho chiếm phần lớn diện tích còn lại */
                .announcement-table .col-title {
                    width: auto;
                    font-weight: 700;
                    font-size: 14px;
                }

                /* Cột 2: Create by - ẨN ĐI trên mobile để bảng thoáng hơn */
                /* Vì trong HTML cột này không có class, ta dùng nth-child(2) */
                .announcement-table thead th:nth-child(2),
                .announcement-table tbody td:nth-child(2) {
                    /*display: none;*/
                    text-align: center;
                }

                /* Cột 3: Ngày - Cố định độ rộng vừa đủ */
                .announcement-table .col-date {
                    width: 80px;
                    font-size: 12px;
                    text-align: center;
                    color: #888;
                }

                /* Cột 4: View - Cố định độ rộng nhỏ */
                .announcement-table .col-views {
                    width: 40px;
                    font-size: 12px;
                    text-align: center;
                    color: #888;
                }

            /* Chỉnh footer */
            .page-footer {
                flex-direction: column;
                gap: 10px;
            }
        }

        /* ===== Bottom Floating Menu（黑底白字） ===== */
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

        /* 通用按鈕樣式 */
        .bottom-bar .btn-nav {
            display: flex;
            align-items: center;
            justify-content: center;
            width: 54px;
            height: 44px;
            border-radius: 8px;
            color: #fff;
            text-decoration: none;
            border: 1px solid rgba(255,255,255,.2);
            font-size: 20px;
        }

            .bottom-bar .btn-nav:active {
                background: rgba(255,255,255,.08);
            }

        /* 主選單按鈕（右側） */
        .bottom-bar .btn-nav--center {
            width: auto;
            padding: 0 18px;
            font-size: 16px;
            font-weight: 700;
            display: flex;
            gap: 8px;
            background: #1f1f1f;
            border: 1px solid rgba(255,255,255,.3);
            border-radius: 6px;
        }

        /* 抽屜選單 層級調整 (優於底層Menu) 
.mob-menu-overlay { z-index: 1001 !important; }
.mob-menu-sheet   { z-index: 1002 !important; } */
    </style>

    <!-- 右下選單 - Css for category left below corner -->
    <style>
        /* 浮層遮罩（層級比 .bottom-bar 高）*/
        .cat-panel-overlay {
            position: fixed;
            inset: 0;
            background: rgba(0,0,0,.35);
            opacity: 0;
            visibility: hidden;
            transition: opacity .2s ease;
            z-index: 1001;
        }

            .cat-panel-overlay.show {
                opacity: 1;
                visibility: visible;
            }

        /* 浮層面板卡片（固定在底部黑條正上方，左右內縮一點） */
        .cat-panel {
            position: fixed;
            left: 10px;
            right: 10px;
            bottom: 72px; /* 底部黑條 64px + 間距 8px */
            max-height: 64vh;
            background: #fff;
            border-radius: 12px;
            box-shadow: 0 10px 30px rgba(0,0,0,.25);
            z-index: 1002;
            display: flex;
            flex-direction: column;
            transform: translateY(12px);
            opacity: 0;
            visibility: hidden;
            transition: transform .22s ease, opacity .22s ease, visibility 0s linear .22s;
        }

            .cat-panel.show {
                transform: translateY(0);
                opacity: 1;
                visibility: visible;
                transition: transform .22s ease, opacity .22s ease, visibility 0s;
            }

        /* 標頭 */
        .cat-panel__header {
            display: flex;
            align-items: center;
            justify-content: space-between;
            padding: 10px 12px;
            border-bottom: 1px solid #eee;
        }

        .cat-panel__title {
            margin: 0;
            font-size: 16px;
            font-weight: 800;
            letter-spacing: .2em;
            color: #444;
        }

        .cat-panel__close {
            border: 0;
            background: transparent;
            padding: 6px;
            cursor: pointer;
            font-size: 18px;
            color: #666;
        }

        /* 內容 */
        .cat-panel__body {
            padding: 8px 10px;
            overflow: auto;
            -webkit-overflow-scrolling: touch;
        }

        /* 讓 list-group 樣式在卡片裡更易點擊   #f3f4f6  */
        .menu-mini.list-group .list-group-item {
            display: flex;
            align-items: center;
            justify-content: space-between;
            padding: 12px 12px;
            font-weight: 600;
            color: #333;
            border: 1px solid #eee;
            border-radius: 8px;
            margin-bottom: 8px;
            text-decoration: none;
        }

            .menu-mini.list-group .list-group-item.active {
                background: #28a0eb;
                border-color: #ddd;
                color: #000;
            }

        .menu-mini.list-group .menu-arrow {
            margin-left: 12px;
            color: #000;
        }

        /* 疊層：確保抽屜（1002）與這個面板不互蓋（我們用一樣 1002 + 較上層顯示順序即可） */
        .mob-menu-overlay {
            z-index: 1001 !important;
        }

        .mob-menu-sheet {
            z-index: 1002 !important;
        }

        /* 桌面隱藏（如果桌面不需要） */
        @media (min-width: 901px) {
            .cat-panel, .cat-panel-overlay {
                display: none !important;
            }
        }
    </style>

    <!-- 漢堡選單 - CSS for 2 button left-right in header & search box -->
    <style>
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



        /*@media (max-width: 900px) {
            .content-header h1 {
                padding-left: 48px;
            }
        }*/

        /* 手機搜尋列 */
        .search-container {
            display: flex;
            align-items: center;
            gap: 8px;
            padding: 10px;
            background: #fff;
            border: 1px solid #e0e0e0;
            border-top: 0;
        }

            .search-container label {
                margin: 0;
                color: #5f5f5f;
                font-size: 14px;
                white-space: nowrap;
            }

        .search-box {
            display: flex;
            flex: 1;
            border: 1px solid #b3b3b3;
            background: transparent;
        }

            .search-box input {
                flex: 1;
                border: none;
                outline: none;
                padding: 8px 10px;
                font-size: 14px;
                background: transparent;
            }

            .search-box a {
                border-left: 2px solid #b3b3b3;
                padding: 0 12px;
                display: flex;
                align-items: center;
                color: #777;
                text-decoration: none;
            }

                .search-box a:hover {
                    background: #f0f0f0;
                }
    </style>


    <!-- CSS for left area & right area (2 button icon above) -->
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

        
        <asp:ScriptManager ID="ScriptManager1" runat="server" EnablePageMethods="true" />

        <div class="mobile-wrap">
            <!-- 公告資訊標題 -->
            <header class="content-header">

                <!-- 左側漢堡鍵 -- left icon hamburger -->
                <button type="button" class="header-menu-btn" id="btnHamburger" aria-label="主選單">
                    <i class="fa fa-bars" aria-hidden="true"></i>
                </button>

                <h1>
                    <asp:Literal ID="ltrCategoryTitle" runat="server" />
                </h1>

                <!-- ✅ right icon notification -->
                <button type="button" class="header-menu-btn-right" id="btnRight" aria-label="右側按鈕">
                    <i class="fa fa-bell"></i>
                    <!-- Đổi icon tuỳ ý -->
                </button>

            </header>

            <!-- 搜尋功能 -- search box -->
            <div class="search-container">
                <label data-i18n="keyword">關鍵字</label>
                <div class="search-box">
                    <asp:TextBox ID="txtKeyword" runat="server" placeholder="請輸入關鍵字" data-i18n="[placeholder]enterTitle"></asp:TextBox>
                    <asp:LinkButton ID="btnSearch" runat="server" OnClick="btnSearch_Click">
                    <svg xmlns="http://www.w3.org/2000/svg" width="16" height="16" fill="currentColor" viewBox="0 0 16 16"><path d="M11.742 10.344a6.5 6.5 0 1 0-1.397 1.398h-.001c.03.04.062.078.098.115l3.85 3.85a1 1 0 0 0 1.415-1.414l-3.85-3.85a1.007 1.007 0 0 0-.115-.1zM12 6.5a5.5 5.5 0 1 1-11 0 5.5 5.5 0 0 1 11 0z" /></svg>
                    </asp:LinkButton>
                </div>
            </div>

            <!-- 表格與分頁區塊 -- content -->
            <section class="table-wrapper">
                <table class="announcement-table" id="annTbl">
                    <thead>
                        <tr>
                            <th class="col-title" scope="col" data-i18n="title">標題</th>
                            <th class="col-createby" scope="col" data-i18n="createby">建立人員</th>
                            <th class="col-date" scope="col" data-i18n="datepublish">發佈日期</th>
                            <th class="col-views" scope="col"></th>
                        </tr>
                    </thead>
                    <tbody>
                        <asp:Repeater ID="rptAnnouncements" runat="server">
                            <ItemTemplate>
                                <tr>
                                    <td class="col-title">
                                        <a href='<%# BuildDetailUrl(Container.DataItem) %>'>
                                            <%# Eval("NotifyPublished_Title") %>
                                        </a>
                                    </td>
                                    <td><%# Eval("NotifyPublished_CreatedBy") %></td>
                                    <td class="col-date"><%# Eval("NotifyPublished_PublishDate", "{0:yyyy/MM/dd}") %></td>
                                    <td class="col-views">
                                        <a href='Notify_view_mobile.aspx?id=<%# Eval("NotifyPublished_ID") %>'><%# Eval("NotifyPublished_ViewCount") %></a>
                                    </td>
                                </tr>
                            </ItemTemplate>
                        </asp:Repeater>
                        <asp:Literal ID="ltrEmptyMessage" runat="server" Visible="false"></asp:Literal>
                    </tbody>
                </table>
            </section>

            <!-- 每頁筆數 + 分頁 || Footer -->
            <footer style="display: flex; align-items: center; justify-content: space-between; flex-wrap: wrap; gap: 8px;">
                <div class="show-per-page">
                    <label data-i18n="showperpage">每頁顯示</label>
                    <asp:DropDownList ID="ddlPageSize" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlPageSize_Changed">
                        <asp:ListItem Text="10" Value="10"></asp:ListItem>
                        <asp:ListItem Text="20" Value="20" Selected="True"></asp:ListItem>
                        <asp:ListItem Text="50" Value="50"></asp:ListItem>
                        <asp:ListItem Text="100" Value="100"></asp:ListItem>
                    </asp:DropDownList>
                </div>
                <nav class="pagination-center" id="pager" aria-label="分頁" style="margin-left: auto; margin-right: 16px;">
                    <asp:Literal ID="ltrPagination" runat="server"></asp:Literal>
                </nav>
            </footer>
        </div>




        <!-- 浮層分類面板 || Menu category in footer (left corner) -->
        <div id="catPanelOverlay" class="cat-panel-overlay" aria-hidden="true"></div>

        <div id="catPanel" class="cat-panel" role="dialog" aria-modal="true" aria-labelledby="catPanelTitle" aria-hidden="true">
            <div class="cat-panel__header">
                <h2 id="catPanelTitle" class="cat-panel__title" data-i18n="an_info">公 告 資 訊</h2>
                <button type="button" class="cat-panel__close" id="btnCatClose" aria-label="關閉">
                    <i class="fa fa-times"></i>
                </button>
            </div>

            <div class="cat-panel__body">
                <!-- 手機：分類清單 -->
                <div class="menu-mini list-group" id="catMenuMobile">
                    <asp:Repeater ID="rptCategories_Mobile" runat="server" OnItemCommand="rptCategories_ItemCommand">
                        <ItemTemplate>
                            <asp:LinkButton ID="lnkCategoryMob" runat="server"
                                CssClass='<%# "list-group-item " + (Eval("IsActive").ToString() == "True" ? "active" : "") %>'
                                CommandName="SelectCategory"
                                CommandArgument='<%# Eval("CategoryCode") %>'>
                                    <%# Eval("CategoryName") %>
                                    <i class="fa-solid fa-chevron-right menu-arrow"></i>
                            </asp:LinkButton>
                        </ItemTemplate>
                    </asp:Repeater>
                </div>
            </div>
        </div>

        <!-- 底層懸浮 Menu | Footer layout -->
        <nav class="bottom-bar" role="navigation" aria-label="底部導覽">
            <div class="bar-left">
                <%--menu department notify--%>
                <a href="javascript:void(0)" class="btn-nav btn-nav--center" id="btnMenu" title="主選單">
                    <i class="fa fa-bars"></i><span data-i18n="menu_category">選單</span>
                </a>
            </div>
            <div class="bar-right">

                <!-- Dropdown change language for customer -->
                <div class="language-selector-bottom" id="chooselanguage" runat="server">
                    <select id="languageSelect" class="form-control">
                        <option value="zh" selected>中文</option>
                        <option value="en">English</option>
                        <option value="vi">Tiếng Việt</option>
                    </select>
                </div>

                <%--Button logout--%>
                <%--<asp:LinkButton ID="LinkButton1" runat="server"
                    CssClass="btn-nav"
                    Title="登出"
                    OnClick="btnLogout_Click">
                    <i class="fa fa-arrow-right-from-bracket"></i>
                </asp:LinkButton>--%>



            </div>
        </nav>


        <!-- 麵包屑（行動簡版 可依需求顯示） -->
        <asp:Literal ID="ltrCategoryBreadcrumb" runat="server" Visible="false"></asp:Literal>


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
            <p id="qrHint" style="color: #fff; margin-top: 12px; font-size: 14px;" ><span data-i18n="note">Đưa mã QR vào khung xanh</span></p>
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


    <%-- show item of category notify list --%>
    <script>
        // 分類面板：開/關
        (function ($) {
            var $overlay = $("#catPanelOverlay");
            var $panel = $("#catPanel");
            var openCls = "show";

            function openPanel() {
                $overlay.addClass(openCls).attr("aria-hidden", "false");
                $panel.addClass(openCls).attr("aria-hidden", "false");
                $("body").addClass("no-scroll");
            }
            function closePanel() {
                $overlay.removeClass(openCls).attr("aria-hidden", "true");
                $panel.removeClass(openCls).attr("aria-hidden", "true");
                $("body").removeClass("no-scroll");
            }

            $("#btnMenu").on("click", function (e) {
                e.preventDefault();
                if ($panel.hasClass(openCls)) closePanel(); else openPanel();
            });
            $("#btnCatClose, #catPanelOverlay").on("click", closePanel);

            // 若點 LinkButton（分類），PostBack 後會自動關閉；如需前端關閉可在 OnClientClick 加腳本
        })(jQuery);
    </script>


    <script src="https://maxcdn.bootstrapcdn.com/bootstrap/3.4.1/js/bootstrap.min.js"></script>



<%-- after data being render -> get list id of data and parse it to session storage => use for detail page--%>
<%-- dựa vào các tham số láy được sau khi load trang, hàm sẽ trả lại đúng chính xác các data đã được lọc--%>
<script>
    document.addEventListener("DOMContentLoaded", function () {
        var params = new URLSearchParams(window.location.search); // read param from query
        var category = params.get("category") || "all";
        var keyword = params.get("keyword") || "";

        // Lấy đúng base path của trang hiện tại
        var currentPath = window.location.pathname; // "/bpm/Notify_mobile.aspx"
        var basePath = currentPath.substring(0, currentPath.lastIndexOf('/') + 1); // "/bpm/"

        $.ajax({
            type: "POST",
            url: basePath + "Notify_mobile.aspx/GetAnnouncementIds",
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            data: JSON.stringify({ category: category, keyword: keyword }),
            success: function (response) {
                sessionStorage.setItem("announcementIdList", response.d);
            },
            error: function (err) {
                console.error("Lỗi:", err);
            }
        });

    });
</script>



</body>
</html>


<!-- Library i18next (language) -->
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
                loadPath: "locales/{{lng}}/notify_mobile.json",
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


<!-- Dropdown CHANGE language -->
<script>
    function applyLang(lang) {
        // 1) dropdown value will same with lang
        const ddl = document.getElementById("languageSelect");
        if (ddl && ddl.value !== lang) ddl.value = lang;

        // 2) set html lang
        document.documentElement.setAttribute("lang", lang);

        // 3) Save lang to cookie after dropdown change ✅
        document.cookie = `lang=${lang}; path=/; max-age=${30 * 24 * 60 * 60}`;

        // 4) i18next
        if (window.i18next) {
            i18next.changeLanguage(lang).then(() => {
                // nếu bạn dùng jquery-i18next:
                if ($ && $.fn && $.fn.localize) {
                    $("body").localize();
                } else {
                    // hoặc bạn tự render text theo key của bạn
                }
            });
        }
    }

    function getLangOnLoad() {
        
        // Get lang from cookie ->> Proirity ✅
        const cookie = document.cookie.split("; ").find(row => row.startsWith("lang="));
        const cookieLang = cookie ? cookie.split("=")[1] : null;
        if (cookieLang) return cookieLang; 

        // Value in dropdown
        const ddl = document.getElementById("languageSelect");
        if (ddl && ddl.value) return ddl.value; 

        return "vi";

    }

    // apply language when page load
    document.addEventListener("DOMContentLoaded", function () {
        const lang = getLangOnLoad();
        applyLang(lang);

        // khi user đổi dropdown
        const ddl = document.getElementById("languageSelect");
        if (ddl) {
            ddl.addEventListener("change", function () {
                applyLang(this.value);
            });
        }
    });


</script>


<%-- Icon Overlay (API) | Left side - Right side--%>
<script>

    // handle logout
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
                        $("[data-i18n]").localize();  // ← dịch các element mới inject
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



<%--open camera--%>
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