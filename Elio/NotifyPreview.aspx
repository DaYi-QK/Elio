<%@ Page Language="C#" AutoEventWireup="true" CodeFile="NotifyPreview.aspx.cs" Inherits="NotifyPreview" %>

<%@ Register Src="~/WUC_Style.ascx" TagPrefix="uc1" TagName="WUC_Style" %>
<%@ Register Src="~/WUC_BottomJs.ascx" TagPrefix="uc1" TagName="WUC_BottomJs" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title>奧林巴斯</title>
    <uc1:WUC_Style runat="server" ID="WUC_Style" />

    <%-- Các thư viện JS và CSS --%>
    <script src="https://unpkg.com/jquery@3.6.0/dist/jquery.min.js"></script>
    <script src="https://unpkg.com/i18next@21.6.14/i18next.min.js"></script>
    <script src="https://unpkg.com/jquery-i18next@1.2.1/dist/umd/jquery-i18next.min.js"></script>
    <script src="https://unpkg.com/i18next-http-backend@1.4.5/i18nextHttpBackend.min.js"></script>
    <link rel="stylesheet" href="https://maxcdn.bootstrapcdn.com/bootstrap/3.4.1/css/bootstrap.min.css">
    <script src="https://kit.fontawesome.com/9a5346670e.js" crossorigin="anonymous"></script>


    <!-- Main css page -->
    <style>
        /* =========================
   1) XƯƠNG SỐNG CHIỀU CAO
========================= */
        html, body {
            height: 100%;
        }

        form,
        .custom-wrap,
        .wrapper,
        .wrap-right,
        .card.cards.card-inner,
        .card.card-inner,
        .card-body,
        .container-fluid {
            height: 100%;
        }

        /* =========================
   2) LAYOUT CHÍNH (GRID)
========================= */
        .settings-content {
            background-color: transparent;
            font-family: 'Microsoft JhengHei', '微軟正黑體', sans-serif;
            margin-top: -30px;
            display: grid;
            grid-template-rows: auto auto 1fr auto;
            height: 100%;
            min-height: 0; /* BẮT BUỘC cho vùng 1fr scroll */
        }

        /* =========================
   3) PAGE HEADER
========================= */
        .page-header {
            color: #5f5f5f;
            font-size: 22px;
            font-weight: bold;
            margin-bottom: 20px;
            display: flex;
            align-items: center;
            padding-left: 20px;
            padding-top: 10px;
            background-color: #d3d7e0;
        }

            .page-header::before {
                content: '»';
                font-family: 'Times New Roman', Times, serif;
                font-size: 28px;
                margin-right: 10px;
                color: #888;
            }

        /* =========================
   4) CONTROLS BAR
========================= */
        .controls-bar {
            display: flex;
            justify-content: space-between;
            align-items: center;
            margin-bottom: 15px;
        }

        .controls-left {
            display: flex;
            align-items: center;
            gap: 10px;
        }

        .filter-dropdown select,
        .search-box input {
            padding: 8px 12px;
            border: 1px solid #ccc;
            border-radius: 4px;
            font-size: 14px;
            background-color: #fff;
        }

        .search-box {
            display: flex;
            border: 1px solid #ccc;
            border-radius: 4px;
            overflow: hidden;
        }

            .search-box input {
                border: none;
                outline: none;
            }

                .search-box input[type="submit"],
                .search-box input[type="button"] {
                    border: none;
                    background-color: #f0f0f0;
                    padding: 0 10px;
                    cursor: pointer;
                    border-left: 1px solid #ccc;
                }

        .btn-add-new {
            padding: 8px 16px;
            background-color: #e6dcd3;
            border: 1px solid #c9bbae;
            border-radius: 4px;
            color: #5f5f5f;
            font-weight: bold;
            cursor: pointer;
        }

            .btn-add-new:hover {
                background-color: #d8cec4;
            }

        /* =========================
   5) TABLE WRAPPER (SCROLL)
========================= */
        .table-wrapper {
            position: relative;
            background: #F2EEEC;
            overflow-y: auto;
            min-height: 0;
        }

            /* scrollbar */
            .table-wrapper::-webkit-scrollbar {
                width: 8px;
            }

            .table-wrapper::-webkit-scrollbar-track {
                background: #f1f1f1;
            }

            .table-wrapper::-webkit-scrollbar-thumb {
                background: #c1c1c1;
                border-radius: 4px;
            }

                .table-wrapper::-webkit-scrollbar-thumb:hover {
                    background: #a8a8a8;
                }

        /* =========================
   6) TABLE + STICKY THEAD
========================= */
        .data-table {
            width: 100%;
            border-collapse: separate; /* BẮT BUỘC */
            border-spacing: 0;
        }

            .data-table thead th {
                position: sticky;
                top: 0;
                z-index: 10;
                background: #F2EEEC; /* KHÔNG transparent */
                padding: 12px 10px;
                text-align: left;
                font-weight: bold;
                font-size: 14px;
                color: #5f5f5f;
                cursor: pointer;
                background-clip: padding-box;
                border-bottom: 0;
            }

                /* đường kẻ header nằm trên tbody */
                .data-table thead th::after {
                    content: "";
                    position: absolute;
                    left: 0;
                    right: 0;
                    bottom: 0;
                    height: 2px;
                    background: #ddd;
                    pointer-events: none;
                }

            .data-table th .sort-arrows {
                display: inline-block;
                vertical-align: middle;
                margin-left: 5px;
                opacity: 0.5;
            }

            .data-table tbody td {
                padding: 12px 10px;
                border-bottom: 1px solid #eee;
                vertical-align: middle;
                font-size: 14px;
            }

            .data-table .title-link {
                color: #007bff;
                text-decoration: none;
                font-weight: bold;
            }

                .data-table .title-link:hover {
                    text-decoration: underline;
                }

        /* =========================
   7) TOGGLE SWITCH
========================= */
        .toggle-switch {
            position: relative;
            display: inline-block;
            width: 50px;
            height: 24px;
            vertical-align: middle;
        }

            .toggle-switch input {
                opacity: 0;
                width: 0;
                height: 0;
            }

        .slider {
            position: absolute;
            inset: 0;
            cursor: pointer;
            background-color: #ccc;
            transition: .4s;
            border-radius: 24px;
        }

            .slider:before {
                content: "";
                position: absolute;
                height: 18px;
                width: 18px;
                left: 3px;
                bottom: 3px;
                background-color: white;
                transition: .4s;
                border-radius: 50%;
            }

        .toggle-switch input:checked + .slider {
            background-color: #4CAF50;
        }

            .toggle-switch input:checked + .slider:before {
                transform: translateX(26px);
            }

        /* =========================
   8) FOOTER / PAGINATION
========================= */
        .page-footer {
            display: flex;
            justify-content: space-between;
            align-items: center;
            margin-top: 20px;
            padding: 10px 0;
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
                }

            .pagination .current {
                background-color: #f0f0f0;
                font-weight: bold;
            }
    </style>


    <!-- sort header -->
    <style>
        /* Thêm CSS cho sort-arrows */
        .sort-arrows {
            display: inline-flex !important;
            flex-direction: column !important;
            vertical-align: middle;
            margin-left: 5px;
            line-height: 0.7;
            justify-content: center;
        }

            .sort-arrows span {
                color: #ccc;
                font-size: 12px;
            }

            .sort-arrows .sort-up {
                margin-bottom: 2px;
            }

        .data-table thead th.sort-asc .sort-up {
            color: #000;
        }

        .data-table thead th.sort-desc .sort-down {
            color: #000;
        }
    </style>



    <!-- Css for checkbox -->
    <style>
        /* Ô checkbox trong bảng – làm to, bo góc, đổi màu tích */
        .data-table input[type="checkbox"] {
            width: 18px;
            height: 18px;
            accent-color: #22c55e; /* xanh lá nhã */
            border-radius: 4px;
            cursor: pointer;
            vertical-align: middle;
        }

        /* Cột checkbox căn giữa, đỡ chênh layout */
        .bs-checkbox {
            text-align: center;
            width: 44px; /* tuỳ bảng, có thể 36–48px */
        }

        /* Hover & Focus cho cảm giác tương tác tốt hơn */
        .data-table input[type="checkbox"]:hover {
            filter: brightness(0.95);
        }

        .data-table input[type="checkbox"]:focus-visible {
            outline: 2px solid #3b82f6; /* xanh dương */
            outline-offset: 2px;
        }

        /* Trạng thái disabled */
        .data-table input[type="checkbox"]:disabled {
            opacity: .5;
            cursor: not-allowed;
        }


        /* Khung bao checkbox */
        .cbx {
            --size: 18px;
            --bg: #fff;
            --bd: #cfd8dc;
            --checked: #22c55e; /* xanh lá */
            display: inline-flex;
            align-items: center;
            justify-content: center;
            line-height: 0;
            padding: 2px;
            position: relative;
        }

            /* Ẩn giao diện mặc định nhưng vẫn focus/keyboard được */
            .cbx > input {
                position: absolute;
                inset: 0;
                width: 100%;
                height: 100%;
                margin: 0;
                opacity: 0;
                cursor: pointer;
            }

            /* Ô vuông UI */
            .cbx .cbx-ui {
                position: relative;
                width: var(--size);
                height: var(--size);
                background: var(--bg);
                border: 2px solid var(--bd);
                border-radius: 6px;
                box-shadow: 0 1px 1px rgba(0,0,0,.05);
                transition: background-color .2s ease, border-color .2s ease, box-shadow .2s ease;
                display: inline-block;
            }

            /* Hover: vòng phát sáng nhẹ */
            .cbx > input:hover + .cbx-ui {
                box-shadow: 0 0 0 4px rgba(34,197,94,.15);
            }

            /* Focus bằng bàn phím: vòng outline chuẩn a11y */
            .cbx > input:focus-visible + .cbx-ui {
                outline: 2px solid #3b82f6;
                outline-offset: 2px;
            }

            /* Checked: đổi nền + viền xanh, hiện dấu check */
            .cbx > input:checked + .cbx-ui {
                border-color: var(--checked);
                background: var(--checked);
            }

                /* Dấu tick */
                .cbx > input:checked + .cbx-ui::after {
                    content: "";
                    position: absolute;
                    top: 1px; /* tinh chỉnh vị trí dấu tick */
                    left: 5px;
                    width: 6px;
                    height: 10px;
                    border: 2px solid #fff;
                    border-top: 0;
                    border-left: 0;
                    transform: rotate(45deg);
                }

            /* Disabled */
            .cbx > input:disabled + .cbx-ui {
                filter: grayscale(1);
                opacity: .6;
            }

        /* Canh giữa cột checkbox trong bảng */
        .bs-checkbox {
            text-align: center;
            width: 44px;
        }
    </style>



</head>
<body>
    <form id="form1" runat="server">
        <asp:ScriptManager ID="ScriptManager1" runat="server" EnablePageMethods="true"></asp:ScriptManager>

        <div class="h-100 d-flex flex-column custom-wrap">
            <article class="wrapper">
                <div class="wrap-right">
                    <div class="card cards card-inner">
                        <div class="card-body p-0">
                            <div class="container-fluid">
                                <div class="settings-content">
                                    <header class="page-header" data-i18n="publishnotify">
                                        公告發布設定
                                    </header>
                                    <div class="controls-bar">
                                        <div class="controls-left">
                                            <div class="filter-dropdown">
                                                <asp:DropDownList ID="ddlStatusFilter" runat="server" AutoPostBack="true" OnSelectedIndexChanged="FilterChanged">
                                                    <asp:ListItem Text="全部狀態" Value="All" data-i18n="all"></asp:ListItem>
                                                    <asp:ListItem Text="啟用" Value="Published" data-i18n="publish"></asp:ListItem>
                                                    <asp:ListItem Text="停用" Value="Unpublished" data-i18n="unpublish"></asp:ListItem>
                                                </asp:DropDownList>
                                            </div>
                                            <div class="search-box">
                                                <asp:TextBox ID="txtKeyword" runat="server" placeholder="搜尋..." data-i18n="[placeholder]search"></asp:TextBox>
                                                <asp:Button ID="btnSearch" runat="server" Text="🔍" OnClick="Search_Click" />
                                            </div>
                                        </div>

                                    </div>

                                    <div class="table-wrapper">
                                        <table class="data-table">
                                            <thead>
                                                <tr>
                                                    <th style="width: 10%;" data-sort="ispublished">
                                                        <span data-i18n="iswork">啟用狀態</span>
                                                        <span class="sort-arrows">
                                                            <span class="sort-up">▲</span><span class="sort-down">▼</span>
                                                        </span>
                                                    </th>
                                                    <th style="width: 15%;" data-sort="category">
                                                        <span data-i18n="department">分類</span>
                                                        <span class="sort-arrows">
                                                            <span class="sort-up">▲</span><span class="sort-down">▼</span>
                                                        </span>
                                                    </th>
                                                    <th style="width: 25%;" data-sort="title">
                                                        <span data-i18n="titlenotify">公告名稱</span>
                                                        <span class="sort-arrows">
                                                            <span class="sort-up">▲</span><span class="sort-down">▼</span>
                                                        </span>
                                                    </th>
                                                    <th style="width: 18%;" data-sort="reviewstatus">
                                                        <span data-i18n="status">狀態</span>
                                                        <span class="sort-arrows">
                                                            <span class="sort-up">▲</span><span class="sort-down">▼</span>
                                                        </span>
                                                    </th>
                                                    <th style="width: 16%;" data-sort="createdby">
                                                        <span data-i18n="createby">建立人員</span>
                                                        <span class="sort-arrows">
                                                            <span class="sort-up">▲</span><span class="sort-down">▼</span>
                                                        </span>
                                                    </th>
                                                    <th style="width: 16%;" data-sort="createdate">
                                                        <span data-i18n="createdate">建立時間</span>
                                                        <span class="sort-arrows">
                                                            <span class="sort-up">▲</span><span class="sort-down">▼</span>
                                                        </span>
                                                    </th>


                                                </tr>
                                            </thead>
                                            <asp:Repeater ID="rptNotifications" runat="server">
                                                <ItemTemplate>
                                                    <tr>
                                                        <td>
                                                            <label class="toggle-switch">
                                                                <input type="checkbox"
                                                                    class="status-toggle"
                                                                    data-id='<%# Eval("Notify_ID") %>'
                                                                    <%# Convert.ToBoolean(Eval("Notify_IsPublished")) ? "checked=\"checked\"" : "" %>
                                                                    onchange="updateStatus(this)" />
                                                                <span class="slider"></span>
                                                            </label>
                                                        </td>
                                                        <td><%# Eval("CategoryDisplayText") %></td>
                                                        <td>
                                                            <%--<a href='<%# String.Format("{0}?id={1}", Eval("TargetPage"), Eval("Notify_ID")) %>'
                                                                class="title-link review-link"
                                                                data-id='<%# Eval("Notify_ID") %>'>
                                                                <%# Eval("Notify_Title") %>
                                                            </a>--%>

                                                            <a href='NotifyPreview_review.aspx?id=<%# Eval("Notify_ID") %>'
                                                                class="title-link review-link"
                                                                data-id='<%# Eval("Notify_ID") %>'>
                                                                <%# Eval("Notify_Title") %>
                                                            </a>

                                                        </td>
                                                        <%--<td><%# Eval("Notify_ReviewStatus") %></td>--%>
                                                        <td><%# GetChineseStatus(Eval("Notify_ReviewStatus")) %></td>
                                                        <td>
                                                            <%# Eval("CreatedByName") %>                                                            
                                                            (<%# Eval("Notify_CreatedBy") %>)
                                                        </td>
                                                        <td><%# Eval("Notify_CreatedDate", "{0:yyyy/MM/dd}") %></td>
                                                    </tr>
                                                </ItemTemplate>
                                            </asp:Repeater>
                                            <asp:Literal ID="ltrEmptyMessage" runat="server" Visible="false"></asp:Literal>
                                        </table>
                                    </div>

                                    <footer class="page-footer">
                                        <div class="show-per-page">
                                            <label data-i18n="showperpage">每頁顯示</label>
                                            <asp:DropDownList ID="ddlPageSize" runat="server" AutoPostBack="true" OnSelectedIndexChanged="PageSize_Changed">
                                                <%--<asp:ListItem Text="1" Value="1"></asp:ListItem>--%>
                                                <asp:ListItem Text="10" Value="10"></asp:ListItem>
                                                <asp:ListItem Text="20" Value="20" Selected="True"></asp:ListItem>
                                                <asp:ListItem Text="50" Value="50"></asp:ListItem>
                                                <asp:ListItem Text="100" Value="100"></asp:ListItem>
                                            </asp:DropDownList>
                                        </div>
                                        <nav class="pagination">
                                            <asp:Literal ID="ltrPagination" runat="server"></asp:Literal>
                                        </nav>
                                    </footer>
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

<!-- i18n -->
<script>
    function getCookie(name) { var m = document.cookie.match(new RegExp('(^| )' + name + '=([^;]+)')); return m ? m[2] : null; }
    var savedLang = getCookie("lang") || "en";
    i18next.use(i18nextHttpBackend).init({
        lng: savedLang, debug: true, fallbackLng: 'en',
        backend: { loadPath: 'locales/{{lng}}/NotifyPreview.json' }
    }, function () {
        jqueryI18next.init(i18next, $);
        $('[data-i18n]').localize();
    });
</script>


<!-- Permission helper -->
<script>
    function checkPerm(menu, action) {
        return $.ajax({
            type: "POST",
            url: "dashboard.aspx/CheckPermissions",
            data: JSON.stringify({ postData: { menu: menu, action: action } }),
            contentType: "application/json; charset=utf-8",
            dataType: "json"
        }).then(function (res) {
            return res && res.d === "1";
        }, function () { return false; });
    }
</script>
<!-- Check user have permission Review or not -->
<script>
    $(document).on('click', 'a.review-link', function (e) {
        e.preventDefault();
        const $a = $(this);
        const targetUrl = $a.attr('href');
        const id = $a.data('id');

        checkPerm("NotifyPreview.aspx", 6).then(function (allowed) {
            if (allowed) {
                window.location.href = targetUrl;
            } else {
                alert(i18next.t("alert.notallow"));
            }
        });
    });
</script>



<!-- Toggle + Sort -->
<script>
    // Expose để gọi từ inline onchange
    function updateStatus(checkbox) {
        const $cb = $(checkbox);
        const id = $cb.data('id');
        const desired = $cb.is(':checked');

        $cb.prop('disabled', true);

        // 1) Kiểm quyền Edit (action=3) trên chính trang này
        checkPerm("NotifyPreview.aspx", 3).then(function (allowed) {
            if (!allowed) {
                $cb.prop('checked', !desired);
                alert(i18next.t("alert.notallow"));
                return $.Deferred().reject("no-permission");
            }
            // 2) Có quyền -> gọi API (bạn có thể đổi URL/params cho phù hợp server)
            return $.ajax({
                type: "POST",
                url: "NotifyPreview.aspx/UpdatePublishStatus",
                data: JSON.stringify({ notifyId: id, isPublished: desired }), // nếu server cần 0/1: dùng (desired?1:0)
                contentType: "application/json; charset=utf-8",
                dataType: "json"
            });
        }).then(function (resp) {
            if (!resp) return; // reject do no-permission
            if (resp.d !== "Success") {
                $cb.prop('checked', !desired);
                alert("Update Fail! Reason: " + resp.d);
            } else {
                // Alert thành công
                var msg = (window.i18next && i18next.t) ? (i18next.t('update_success') || 'Update success!') : 'Update success!';
                alert(msg);
            }
        }).fail(function (err) {
            if (err !== "no-permission") {
                $cb.prop('checked', !desired);
                alert("Fail to connect to server.");
            }
        }).always(function () {
            $cb.prop('disabled', false);
        });
    }
    window.updateStatus = updateStatus;

    // Sort header → đổi query string & reload
    $(function () {
        $('.data-table thead').on('click', 'th[data-sort]', function () {
            const $th = $(this);
            const sortBy = $th.data('sort');
            const next = $th.hasClass('sort-asc') ? 'desc' : 'asc';

            $th.closest('tr').find('th').removeClass('sort-asc sort-desc');
            $th.addClass('sort-' + next);

            const url = new URL(window.location.href);
            url.searchParams.set('sortBy', sortBy);
            url.searchParams.set('sortDirection', next);
            url.searchParams.set('page', '1');
            window.location.href = url.toString();
        });

        // Khôi phục mũi tên sort theo URL
        const p = new URLSearchParams(location.search);
        const sb = p.get('sortBy'), sd = p.get('sortDirection');
        if (sb && sd) $(`.data-table thead th[data-sort="${sb}"]`).addClass('sort-' + sd);
    });
</script>


