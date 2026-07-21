<%@ Page Language="C#" AutoEventWireup="true" CodeFile="NotifyCategory.aspx.cs" Inherits="NotifyCategory" %>

<%@ Register Src="~/WUC_Style.ascx" TagPrefix="uc1" TagName="WUC_Style" %>
<%@ Register Src="~/WUC_BottomJs.ascx" TagPrefix="uc1" TagName="WUC_BottomJs" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title>奧林巴斯</title>
    <uc1:WUC_Style runat="server" ID="WUC_Style" />

    <%-- i18n --%>
    <script src="https://unpkg.com/jquery@3.6.0/dist/jquery.min.js"></script>
    <script src="https://unpkg.com/i18next@21.6.14/i18next.min.js"></script>
    <script src="https://unpkg.com/jquery-i18next@1.2.1/dist/umd/jquery-i18next.min.js"></script>
    <script src="https://unpkg.com/i18next-http-backend@1.4.5/i18nextHttpBackend.min.js"></script>

    <link rel="stylesheet" href="https://maxcdn.bootstrapcdn.com/bootstrap/3.4.1/css/bootstrap.min.css">
    <script src="https://kit.fontawesome.com/9a5346670e.js" crossorigin="anonymous"></script>

    <!-- Css for page -->
    <style>
        /* --- CÀI ĐẶT CHUNG --- */
        .flex-body label {
            flex: 0 0 100px;
        }

        /* Cho layout flex hoạt động đúng chiều cao (giống trang Employee_List) */
        html, body, form {
            height: 100%;
        }

        .wrapper, .wrap-right, .card.cards.card-inner, .cards.card-inner .card-body {
            height: 100%;
        }

        .cards.card-inner .card-body {
            display: flex;
            flex-direction: column;
            min-height: 0;
        }
            /* container-fluid ngay trong card-body (nếu chưa thêm class ở HTML thì rule này vẫn ép) */
            .cards.card-inner .card-body > .container-fluid {
                display: flex;
                flex-direction: column;
                flex: 1 1 auto;
                min-height: 0;
            }

        /* --- GIAO DIỆN CHÍNH --- */
        .settings-content {
            background-color: transparent;
            font-family: 'Microsoft JhengHei','微軟正黑體',sans-serif;
            margin-top: -30px;
            /* để bảng & footer sắp xếp theo cột và bảng được overflow */
            display: flex;
            flex-direction: column;
            flex: 1 1 auto;
            min-height: 0;
        }

        /* --- TIÊU ĐỀ TRANG --- */
        .page-header {
            color: #5f5f5f;
            font-size: 22px;
            font-weight: bold;
            margin-bottom: 20px;
            display: flex;
            align-items: center;
            background-color: gainsboro;
            padding-left: 20px;
            padding-top: 10px;
        }

            .page-header::before {
                content: '»';
                font-family: 'Times New Roman',Times,serif;
                font-size: 28px;
                margin-right: 10px;
                color: #888;
            }

        /* --- THANH CÔNG CỤ --- */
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

        .filter-dropdown select, .search-box input {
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

                .search-box input[type="submit"], .search-box input[type="button"] {
                    border: none;
                    background-color: #f0f0f0;
                    padding: 0 10px;
                    cursor: pointer;
                    border-left: 1px solid #ccc;
                }

        .btn-delete {
            display: inline-block;
            text-decoration: none !important;
            padding: 8px 16px;
            background-color: red;
            border: 1px solid #c9bbae;
            border-radius: 4px;
            color: white;
            font-weight: bold;
        }

        .btn-add-new {
            display: inline-block;
            text-decoration: none !important;
            padding: 8px 16px;
            background-color: blue;
            border: 1px solid #c9bbae;
            border-radius: 4px;
            color: white;
            font-weight: bold;
        }

            .btn-add-new:hover {
                background-color: blue;
                color: white;
            }

        /* --- BẢNG DỮ LIỆU --- */
        /* QUAN TRỌNG: dùng flex-grow thay vì height cố định để không đẩy footer */
        .table-wrapper {
            flex: 1 1 auto;
            min-height: 0;
            overflow: auto; /* bảng cuộn ở đây */
            background: #F2EEEC; /* trùng màu thead để không thấy vệt trắng trên cùng */
        }

        .data-table {
            width: 100%;
            border-collapse: separate;
            border-spacing: 0;
            margin-bottom: 0;
        }

            /* Header sticky + che khe 1px */
            .data-table thead th {
                background-color: #F2EEEC;
                padding: 12px 10px;
                text-align: left;
                font-weight: bold;
                color: black;
                font-size: 18px;
                cursor: pointer;
                border-bottom: 2px solid #ddd;
                position: sticky;
                top: -1px;
                z-index: 2; /* top:-1px giúp che vạch 1px */
            }

            .data-table tbody td {
                padding: 12px 10px;
                border-bottom: 1px solid #eee;
                vertical-align: middle;
                font-size: 16px;
            }

        /* --- FOOTER & PHÂN TRANG --- font-weight:bold; */
        /* Footer dính đáy card giống trang Employee_List */
        .page-footer {
            display: flex;
            justify-content: space-between;
            align-items: center;
            padding: 10px 0;
            font-size: 14px;
            margin-top: 0;
            position: sticky;
            bottom: 0;
            z-index: 3;
            background: #F2EEEC;
            border-top: 1px solid #e9ecef;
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

            .pagination a, .pagination span {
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

        /* --- TOGGLE SWITCH & SORT ICON --- */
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
            cursor: pointer;
            top: 0;
            left: 0;
            right: 0;
            bottom: 0;
            background-color: #ccc;
            border-radius: 24px;
        }

            .slider:before {
                position: absolute;
                content: "";
                height: 18px;
                width: 18px;
                left: 3px;
                bottom: 3px;
                background-color: white;
                border-radius: 50%;
            }
            /* tắt transition lúc đầu để khỏi nháy */
            .slider, .slider:before {
                transition: none !important;
            }
        /* khi trang load xong mới bật transition */
        .page-loaded .slider, .page-loaded .slider:before {
            transition: transform .4s, background-color .4s !important;
        }

        input:checked + .slider {
            background-color: #4CAF50;
        }

            input:checked + .slider:before {
                transform: translateX(26px);
            }
    </style>

    <!-- Css for table header -->
    <style>
        th.sortable {
            cursor: pointer;
            user-select: none;
        }

            th.sortable.sorted {
                color: #007bff;
            }

        .sort-arrows {
            margin-left: 4px;
            font-size: 10px;
        }

            .sort-arrows span {
                opacity: 0.3;
            }

        .sort-arrows {
            display: inline-flex;
            flex-direction: column;
            margin-left: 6px;
            font-size: 12px;
            vertical-align: middle;
        }

            .sort-arrows i {
                line-height: 10px;
                opacity: .3;
            }

        th.sorted.asc .sort-up {
            opacity: 1;
        }

        th.sorted.desc .sort-down {
            opacity: 1;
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
        <div class="container-fluid h-100 d-flex flex-column p-0">
            <article class="wrapper">
                <div class="wrap-right">
                    <div class="card cards card-inner">
                        <div class="card-body p-0">
                            <div class="container-fluid h-100 d-flex flex-column p-0">


                                <!-- BẮT ĐẦU PHẦN NỘI DUNG -->
                                <div class="settings-content">

                                    <!-- Tiêu đề trang -->
                                    <header class="page-header">
                                        <span data-i18n="anncat_title">公告分類設定</span>
                                    </header>

                                    <!-- Thanh công cụ: Filter, Search, Nút bấm -->
                                    <div class="controls-bar">
                                        <div class="controls-left">
                                            <div class="filter-dropdown">
                                                <asp:DropDownList ID="ddlFilter" runat="server" AutoPostBack="true" OnSelectedIndexChanged="FilterChanged">
                                                    <asp:ListItem Text="全部" Value="all" data-i18n="all"></asp:ListItem>
                                                    <asp:ListItem Text="啟用" Value="1" data-i18n="enable"></asp:ListItem>
                                                    <asp:ListItem Text="停用" Value="0" data-i18n="disable"></asp:ListItem>
                                                </asp:DropDownList>
                                            </div>
                                            <div class="search-box">
                                                <asp:TextBox ID="txtKeyword" runat="server" placeholder="搜尋..." data-i18n="[placeholder]search"></asp:TextBox>
                                                <asp:Button ID="btnSearch" runat="server" Text="🔍" OnClick="Search_Click" />
                                            </div>
                                        </div>
                                        <div class="controls-right">

                                            <asp:Button ID="btnDeleteSelected"
                                                runat="server"
                                                CssClass="btn-delete"
                                                Text="刪除"
                                                OnClick="btnDeleteSelected_Click"
                                                OnClientClick="return confirmDeleteSelected();" />

                                            <a href="" id="btn_add" class="btn-add-new" style="text-decoration: none" data-i18n="addnew">新增分類
                                            </a>

                                        </div>
                                    </div>

                                    <!-- Bảng dữ liệu có thanh cuộn -->
                                    <div class="table-wrapper">
                                        <table class="data-table">
                                            <thead>
                                                <tr>
                                                    <th>
                                                        <label class="cbx">
                                                            <asp:CheckBox ID="chkSelectAll" runat="server" onclick="toggleAll(this);" />
                                                            <span class="cbx-ui" aria-hidden="true" style="cursor: pointer"></span>
                                                        </label>
                                                    </th>
                                                    <th data-sort="status" data-i18n="status" class="sortable"></th>
                                                    <th data-sort="code" class="sortable">
                                                        <span data-i18n="typecode"></span>
                                                        <span class="sort-arrows">
                                                            <i class="fa-solid fa-caret-up sort-up"></i>
                                                            <i class="fa-solid fa-caret-down sort-down"></i>
                                                        </span>
                                                    </th>
                                                    <th data-sort="name" class="sortable">
                                                        <span data-i18n="typename"></span>
                                                        <span class="sort-arrows">
                                                            <i class="fa-solid fa-caret-up sort-up"></i>
                                                            <i class="fa-solid fa-caret-down sort-down"></i>
                                                        </span>
                                                    </th>
                                                    <th data-sort="department" class="sortable">
                                                        <span data-i18n="department"></span>
                                                        <span class="sort-arrows">
                                                            <i class="fa-solid fa-caret-up sort-up"></i>
                                                            <i class="fa-solid fa-caret-down sort-down"></i>
                                                        </span>
                                                    </th>
                                                    <th data-sort="sortorder" class="sortable">
                                                        <span data-i18n="sort"></span>
                                                        <span class="sort-arrows">
                                                            <i class="fa-solid fa-caret-up sort-up"></i>
                                                            <i class="fa-solid fa-caret-down sort-down"></i>
                                                        </span>
                                                    </th>
                                                    <th data-sort="createdate" class="sortable">
                                                        <span data-i18n="createdate"></span>
                                                        <span class="sort-arrows">
                                                            <i class="fa-solid fa-caret-up sort-up"></i>
                                                            <i class="fa-solid fa-caret-down sort-down"></i>
                                                        </span>
                                                    </th>
                                                    <th data-sort="updatedate" class="sortable">
                                                        <span data-i18n="editdate"></span>
                                                        <span class="sort-arrows">
                                                            <i class="fa-solid fa-caret-up sort-up"></i>
                                                            <i class="fa-solid fa-caret-down sort-down"></i>
                                                        </span>
                                                    </th>
                                                </tr>
                                            </thead>
                                            <tbody>

                                                <%-- Dữ liệu sẽ được render vào đây --%>
                                                <asp:Literal ID="ltrCategoryList" runat="server"></asp:Literal>

                                            </tbody>
                                        </table>
                                    </div>

                                    <!-- Footer và Phân trang -->
                                    <footer class="page-footer">
                                        <div class="show-per-page">
                                            <label for="items-per-page" data-i18n="showperpage">每頁顯示</label>
                                            <asp:DropDownList ID="ddlPageSize" runat="server"
                                                AutoPostBack="true"
                                                OnSelectedIndexChanged="PageSize_Changed">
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
                                <!-- KẾT THÚC PHẦN NỘI DUNG -->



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


<!-- i18n init -->
<script>
    function getCookie(name) {
        var m = document.cookie.match(new RegExp('(^| )' + name + '=([^;]+)'));
        return m ? m[2] : null;
    }
    var savedLang = getCookie("lang") || "en";
    i18next
        .use(i18nextHttpBackend)
        .init({
            lng: savedLang,
            debug: true,
            fallbackLng: 'en',
            backend: { loadPath: 'locales/{{lng}}/NotifyCategory.json' }
        }, function () {
            jqueryI18next.init(i18next, $);
            updateContent();
        });

    function updateContent() {
        $('[data-i18n]').localize();
        // đổi text nút ASP.NET Button
        $('#btnDeleteSelected').val(i18next.t('delete'));
    }
</script>

<!-- Helpers: permission + checkbox tools -->
<script>
    // Gọi dashboard.aspx/CheckPermissions
    function checkPerm(menu, action) {
        return $.ajax({
            type: "POST",
            url: "dashboard.aspx/CheckPermissions",
            data: JSON.stringify({ 'postData': { menu: menu, action: action } }),
            contentType: "application/json; charset=utf-8",
            dataType: "json"
        }).then(function (res) {
            return res && res.d === "1";
        }, function () { return false; });
    }

    // Chọn tất cả (dùng cho OnClientClick confirm)
    function toggleAll(masterChk) {
        const boxes = document.querySelectorAll('tbody input[name="chkDelete"]');
        for (let i = 0; i < boxes.length; i++) {
            if (!boxes[i].disabled) boxes[i].checked = masterChk.checked;
        }
    }

    // Xác nhận xóa (được gắn vào OnClientClick của btnDeleteSelected)
    function getSelectedIds() {
        return Array.from(document.querySelectorAll('tbody input[name="chkDelete"]:checked'))
            .map(el => el.value);
    }
    function confirmDeleteSelected() {
        const ids = getSelectedIds();

        if (ids.length === 0) {
            alert(i18next.t("confirm_delete"));
            return false;
        }

        if (!confirm(i18next.t("confirm_delete") || '確定要刪除選擇的項目嗎？')) {
            return false;
        }

        // Kiểm tra quyền Delete (action = 4)
        checkPerm("NotifyCategory.aspx", 4).then(function (allowed) {
            if (allowed) {
                // Có quyền -> trigger postback
                __doPostBack('<%= btnDeleteSelected.UniqueID %>', '');
            } else {
                alert(i18next.t("alert.notallow") || "無權限！");
            }
        });

        // Chặn postback ban đầu, chờ checkPerm xong
        return false;
    }
</script>

<!-- Main UI logic (sorting, status toggle with permission, add/edit) -->
<script>
    $(function () {
        // Bật transition sau khi load để tránh nháy
        $('body').addClass('page-loaded');

        // ===== 1) Sửa trạng thái: CHỈ chạy nếu có quyền Edit (action=3) =====
        // YÊU CẦU: checkbox trong từng dòng phải có class "status-toggle" và data-id (số ID/Key)
        $('.data-table tbody').on('change', '.status-toggle', function () {
            const $cb = $(this);
            const id = $cb.data('id');
            const desired = $cb.is(':checked'); // boolean
            $cb.prop('disabled', true);

            checkPerm("NotifyCategory.aspx", 3).then(function (allowed) {
                if (!allowed) {
                    // revert
                    $cb.prop('checked', !desired);
                    //alert("無權限！");
                    alert(i18next.t("alert.notallow"));
                    return $.Deferred().reject("no-permission");
                }
                // Có quyền -> gọi API
                return $.ajax({
                    type: "POST",
                    url: "NotifyCategory.aspx/UpdateCategoryStatus",
                    data: JSON.stringify({ categoryId: id, newStatus: desired }),
                    contentType: "application/json; charset=utf-8",
                    dataType: "json"
                });
            }).then(function (resp) {
                if (!resp) return; // bị reject vì no-permission
                if (resp.d !== "Success") {
                    // thất bại -> revert
                    $cb.prop('checked', !desired);
                    alert("Update Fail! Reason: " + resp.d);
                } else {
                    // ✅ Alert thành công
                    var msg = (window.i18next && i18next.t) ? (i18next.t('update_success') || 'Update success!') : 'Update success!';
                    alert(msg);
                }
            }).fail(function (err) {
                if (err !== "no-permission") {
                    // lỗi mạng/server -> revert
                    $cb.prop('checked', !desired);
                    alert("Fail to connect to server.");
                }
            }).always(function () {
                $cb.prop('disabled', false);
            });
        });


        // ===== 3) Add / Edit event =====
        // Add
        $('#btn_add').on('click', function (e) {
            e.preventDefault();
            checkPerm("NotifyCategory.aspx", 2).then(function (allowed) {
                if (allowed) window.location.href = "NotifyCategory_edit.aspx";
                else alert(i18next.t("alert.notallow"));
            });
        });

        // Edit: 
        $(document).on('click', '.btn_edit', function () {
            const id = $(this).attr("id") || $(this).data("id");
            if (!id) return;
            checkPerm("NotifyCategory.aspx", 3).then(function (allowed) {
                if (allowed) window.location.href = "NotifyCategory_edit.aspx?id=" + encodeURIComponent(id);
                else alert(i18next.t("alert.notallow"));
            });
        });
    });
</script>

<!-- Sort header -->
<script>
    document.addEventListener("DOMContentLoaded", function () {

        const params = new URLSearchParams(window.location.search);
        const currentSort = params.get("sort");
        const currentDir = params.get("dir") || "asc";

        document.querySelectorAll("th.sortable").forEach(th => {

            const sortField = th.dataset.sort;

            // CLICK HEADER
            th.addEventListener("click", function () {

                let dir = "asc";

                if (currentSort === sortField && currentDir === "asc") {
                    dir = "desc";
                }

                params.set("sort", sortField);
                params.set("dir", dir);
                params.set("page", "1"); // reset về page 1

                window.location.search = params.toString();
            });

            // HIỂN THỊ ARROW
            if (currentSort === sortField) {
                //th.classList.add("sorted", currentDir);
                th.classList.add("sorted");
                th.classList.add(currentDir); // asc | desc

                const arrows = th.querySelector(".sort-arrows");
                if (arrows) {
                    arrows.querySelector(".sort-up").style.opacity =
                        currentDir === "asc" ? "1" : "0.3";
                    arrows.querySelector(".sort-down").style.opacity =
                        currentDir === "desc" ? "1" : "0.3";
                }
            }
        });
    });
</script>

