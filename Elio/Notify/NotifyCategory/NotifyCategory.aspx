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

<%--  <style>
    .flex-body label{flex:0 0 100px;}
  </style>--%>

    <%--/* --- content --- */--%>
<style>
    /* --- CÀI ĐẶT CHUNG --- */
    .flex-body label { flex: 0 0 100px; }

    /* --- GIAO DIỆN CHÍNH --- */
    .settings-content {
        background-color: transparent; /* Giữ nguyên, để layout gốc quyết định màu nền */
        font-family: 'Microsoft JhengHei', '微軟正黑體', sans-serif;
        
    }

    /* --- TIÊU ĐỀ TRANG --- */
    .page-header {
        color: #5f5f5f; font-size: 22px; font-weight: bold; margin-bottom: 20px;
        display: flex; align-items: center; background-color: gainsboro;
        padding-left: 20px; padding-top: 10px;
    }
    .page-header::before {
        content: '»'; font-family: 'Times New Roman', Times, serif; font-size: 28px;
        margin-right: 10px; color: #888;
    }

    /* --- THANH CÔNG CỤ --- */
    .controls-bar { display: flex; justify-content: space-between; align-items: center; margin-bottom: 15px; }
    .controls-left { display: flex; align-items: center; gap: 10px; }
    .filter-dropdown select, .search-box input {
        padding: 8px 12px; border: 1px solid #ccc; border-radius: 4px; font-size: 14px; background-color: #fff;
    }
    .search-box { display: flex; border: 1px solid #ccc; border-radius: 4px; overflow: hidden; }
    .search-box input { border: none; outline: none; }
    .search-box input[type="submit"], .search-box input[type="button"] {
        border: none; background-color: #f0f0f0; padding: 0 10px; cursor: pointer; border-left: 1px solid #ccc;
    }
    .btn-add-new {
        display: inline-block; text-decoration: none !important; padding: 8px 16px; background-color: #e6dcd3;
        border: 1px solid #c9bbae; border-radius: 4px; color: #5f5f5f; font-weight: bold;
    }
    .btn-add-new:hover { background-color: #d8cec4; }

    /* --- BẢNG DỮ LIỆU --- */
    /* SỬA LỖI TẠI ĐÂY */
    .table-wrapper {
            height: 380px !important;       /* CỐ ĐỊNH CỨNG chiều cao */
    min-height: 380px !important;   /* Đảm bảo chiều cao tối thiểu */
    max-height: 380px !important;   /* Ngăn không cho nó dãn ra thêm */
    overflow-y: auto !important;    /* BẮT BUỘC hiển thị thanh cuộn khi cần */
    }
    .data-table { width: 100%; border-collapse: collapse; }
    .data-table thead th {
        background-color: transparent; padding: 12px 10px; text-align: left;
        font-weight: bold; color: black; font-size: 18px;
        border-bottom: 2px solid #ddd; position: sticky; top: 0; z-index: 1; cursor: pointer;
    }
    .data-table tbody td {
        padding: 12px 10px; border-bottom: 1px solid #eee;
        vertical-align: middle; font-size: 16px; font-weight: bold;
    }

    /* --- FOOTER & PHÂN TRANG --- */
    .page-footer {
        display: flex; justify-content: space-between; align-items: center;
        margin-top: 20px; padding: 10px 0; font-size: 14px;
    }
    .show-per-page { display: flex; align-items: center; }
    .show-per-page label { margin-right: 8px; }
    .show-per-page select { padding: 5px; border: 1px solid #ccc; border-radius: 4px; }
    .pagination { display: flex; align-items: center; gap: 5px; }
    .pagination a, .pagination span {
        color: #5f5f5f; text-decoration: none; padding: 5px 10px;
        border: 1px solid #ddd; background-color: #fff;
    }
    .pagination a:hover { background-color: #f0f0f0; }
    .pagination .current { background-color: #f0f0f0; font-weight: bold; }

    /* --- TOGGLE SWITCH & SORT ICON transition: .4s;transition: .4s; --- */
/* --- TOGGLE SWITCH & SORT ICON --- */
.toggle-switch { position: relative; display: inline-block; width: 50px; height: 24px; vertical-align: middle; }
.toggle-switch input { opacity: 0; width: 0; height: 0; }

.slider {
    position: absolute; cursor: pointer; top: 0; left: 0; right: 0; bottom: 0;
    background-color: #ccc; border-radius: 24px;
}
.slider:before {
    position: absolute; content: ""; height: 18px; width: 18px;
    left: 3px; bottom: 3px; background-color: white; border-radius: 50%;
}

/* SỬA LỖI Ở ĐÂY: Mặc định tắt transition */
.slider, .slider:before {
    transition: none !important;
}

/* CHỈ KÍCH HOẠT transition KHI body đã có class 'page-loaded' */
.page-loaded .slider,
.page-loaded .slider:before {
    transition: transform .4s, background-color .4s !important;
}

input:checked + .slider { background-color: #4CAF50; }
input:checked + .slider:before { transform: translateX(26px); }

/* ... (CSS cho sort-arrows giữ nguyên) ... */
.sort-arrows {
    display: inline-flex !important; flex-direction: column !important;
    vertical-align: middle; margin-left: 5px; line-height: 0.7; justify-content: center;
}
.sort-arrows span { color: #ccc; font-size: 12px; }
.sort-arrows .sort-up { margin-bottom: 2px; }
.data-table thead th.sort-asc .sort-up { color: #000; }
.data-table thead th.sort-desc .sort-down { color: #000; }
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
                                    <asp:ListItem Text="全部" Value="all"></asp:ListItem>
                                    <asp:ListItem Text="啟用" Value="1"></asp:ListItem>
                                    <asp:ListItem Text="停用" Value="0"></asp:ListItem>
                                </asp:DropDownList>
                            </div>
                            <div class="search-box">
                                <%--<input type="text" placeholder="搜尋...">
                                <button aria-label="Search">
                                    <svg xmlns="http://www.w3.org/2000/svg" width="16" height="16" fill="currentColor" viewBox="0 0 16 16">
                                        <path d="M11.742 10.344a6.5 6.5 0 1 0-1.397 1.398h-.001c.03.04.062.078.098.115l3.85 3.85a1 1 0 0 0 1.415-1.414l-3.85-3.85a1.007 1.007 0 0 0-.115-.1zM12 6.5a5.5 5.5 0 1 1-11 0 5.5 5.5 0 0 1 11 0z" />
                                    </svg>
                                </button>--%>

                                <asp:TextBox ID="txtKeyword" runat="server" placeholder="搜尋..."></asp:TextBox>
                                <asp:Button ID="btnSearch" runat="server" Text="🔍" OnClick="Search_Click" />
                            </div>
                        </div>
                        <div class="controls-right">

                            <%--<button class="btn-add-new">
                                <a href="NotifyCategory_add.aspx" role="button">新增分類</a>
                            </button>--%>

                            <a href="NotifyCategory_add.aspx" class="btn-add-new" style="text-decoration:none">
                                新增分類
                            </a>

                        </div>
                    </div>

                    <!-- Bảng dữ liệu có thanh cuộn -->
                    <div class="table-wrapper">
                        <table class="data-table">
                            <thead>
                                <tr>
                                    <%-- Thêm thuộc tính data-sort để JavaScript biết cột này có thể sắp xếp --%>
                                    <%-- Thêm các span cho icon mũi tên lên/xuống --%>
                                    <th data-sort="status">啟用狀態 
                                        <span class="sort-arrows">
                                            <span class="sort-up">▲</span><span class="sort-down">▼</span>
                                        </span>
                                    </th>
                                    <th data-sort="code">分類代號 
                                        <span class="sort-arrows">
                                            <span class="sort-up">▲</span><span class="sort-down">▼</span>
                                        </span>
                                    </th>
                                    <th data-sort="name">分類名稱 
                                        <span class="sort-arrows">
                                            <span class="sort-up">▲</span><span class="sort-down">▼</span>
                                        </span>
                                    </th>
                                    <th data-sort="order">順序 
                                        <span class="sort-arrows">
                                            <span class="sort-up">▲</span><span class="sort-down">▼</span>
                                        </span>
                                    </th>
                                    <th data-sort="createdate">建立日期 
                                        <span class="sort-arrows">
                                            <span class="sort-up">▲</span><span class="sort-down">▼</span>
                                        </span>
                                    </th>
                                    <th data-sort="updatedate">修改日期 
                                        <span class="sort-arrows">
                                            <span class="sort-up">▲</span><span class="sort-down">▼</span>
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
                            <label for="items-per-page">每頁顯示</label>
                            <%--<select id="items-per-page">
                                <option value="20" selected>20</option>
                                <option value="50">50</option>
                                <option value="100">100</option>
                            </select>--%>
                            <asp:DropDownList ID="ddlPageSize" runat="server"
                                AutoPostBack="true"
                                OnSelectedIndexChanged="PageSize_Changed">
                                <asp:ListItem Text="1" Value="1"></asp:ListItem>
                                <%-- Thêm giá trị 1 để test --%>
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




<%-- JS xử lý khi thay đổi switch --%>
<%-- THAY THẾ TẤT CẢ CÁC KHỐI SCRIPT CŨ BẰNG KHỐI NÀY --%>
<script type="text/javascript">
    // Chạy tất cả code jQuery bên trong một khối ready duy nhất
    $(document).ready(function () {

        // --- LOGIC 1: KHẮC PHỤC HIỆU ỨNG NHÁY CỦA TOGGLE SWITCH ---
        // Thêm class vào body để kích hoạt transition CSS
        $('body').addClass('page-loaded');

        // --- LOGIC 2: XỬ LÝ SỰ KIỆN THAY ĐỔI STATUS ---
        $('.data-table tbody').on('change', '.status-toggle', function () {
            const checkbox = $(this);
            const categoryId = checkbox.data('id');
            const newStatus = checkbox.is(':checked');
            const postData = { categoryId: categoryId.toString(), newStatus: newStatus };

            $.ajax({
                type: "POST",
                url: "NotifyCategory.aspx/UpdateCategoryStatus",
                data: JSON.stringify(postData),
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (response) {
                    if (response.d !== "Success") {
                        alert("Update Fail! Error: " + response.d);
                        checkbox.prop('checked', !newStatus);
                    } else {
                        alert("Update Status Success!");
                    }
                },
                error: function (xhr) {
                    alert("Error connect to server.");
                    console.error(xhr.responseText);
                    checkbox.prop('checked', !newStatus);
                }
            });
        });

        // --- LOGIC 3: XỬ LÝ SỰ KIỆN SẮP XẾP BẢNG ---
        $('.data-table thead th[data-sort]').on('click', function () {
            const $th = $(this);
            const $table = $th.closest('table');
            const $tbody = $table.find('tbody');
            const colIndex = $th.index();
            const rows = $tbody.find('tr').get();

            const currentSortDir = $th.hasClass('sort-asc') ? 'asc' : ($th.hasClass('sort-desc') ? 'desc' : '');
            const newSortDir = (currentSortDir === 'asc') ? 'desc' : 'asc';

            rows.sort(function (rowA, rowB) {
                let valA, valB;
                if (colIndex === 0) {
                    valA = $(rowA).find('input[type="checkbox"]').is(':checked');
                    valB = $(rowB).find('input[type="checkbox"]').is(':checked');
                } else {
                    valA = $(rowA).children('td').eq(colIndex).text().trim();
                    valB = $(rowB).children('td').eq(colIndex).text().trim();
                }
                let comparison = 0;
                if (valA > valB) { comparison = 1; }
                else if (valA < valB) { comparison = -1; }
                return (newSortDir === 'desc') ? (comparison * -1) : comparison;
            });

            $table.find('thead th').removeClass('sort-asc sort-desc');
            $th.addClass('sort-' + newSortDir);
            $.each(rows, function (index, row) {
                $tbody.append(row);
            });
        });

        // --- LOGIC 4: CÁC SCRIPT KHÁC CỦA BẠN ---
        $('#btn_refresh').click(function () { document.location.reload(); });

    });
</script>








<%-- i18n --%>
<script>
    function getCookie(name) {
        var m = document.cookie.match(new RegExp('(^| )' + name + '=([^;]+)')); return m ? m[2] : null;
    }
    var savedLang = getCookie("lang") || "en";
    i18next.use(i18nextHttpBackend).init({
        lng: savedLang, debug: true, fallbackLng: 'en',
        backend: { loadPath: '/locales/{{lng}}/Department.json' }
    }, function () {
        jqueryI18next.init(i18next, $);
        console.log("i18next current lang:", i18next.language);
        updateContent();
    });
    function updateContent() {
        $('[data-i18n]').localize();
        $('#PTY010').val(i18next.t('void'));
    }
</script>
</body>
</html>

