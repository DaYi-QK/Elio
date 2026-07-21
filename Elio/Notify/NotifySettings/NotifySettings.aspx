<%@ Page Language="C#" AutoEventWireup="true" CodeFile="NotifySettings.aspx.cs" Inherits="NotifySettings" %>

<%@ Register Src="../../WUC_Style.ascx" TagPrefix="uc1" TagName="WUC_Style" %>
<%@ Register Src="../../WUC_BottomJs.ascx" TagPrefix="uc1" TagName="WUC_BottomJs" %>
<%@ Register Src="~/WUC_Style.ascx" TagPrefix="uc2" TagName="WUC_Style" %>

<uc2:WUC_Style runat="server" ID="WUC_Style1" />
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

  <style>
    .flex-body label{flex:0 0 100px;}
  </style>

    <%--/* --- content --- */--%>
    <style>

/* --- Vùng chứa chính --- */
.publish-settings-content {
    background-color: transparent;
    /*border: 1px solid #dcdcdc;*/
    /*padding: 20px 25px;*/
    font-family: 'Microsoft JhengHei', '微軟正黑體', sans-serif;
    margin-top: -30px;
}

/* --- Tiêu đề trang (Tái sử dụng) --- */
.page-header {
    color: #5f5f5f;
    font-size: 22px;
    font-weight: bold;
    margin-bottom: 20px;
    display: flex;
    align-items: center;
    padding-left:20px;
    padding-top:10px;
    background-color: #d3d7e0;
}
.page-header::before {
    content: '»';
    font-family: 'Times New Roman', Times, serif;
    font-size: 28px;
    margin-right: 10px;
    color: #888;
}

/* --- Thanh công cụ (Tái sử dụng) --- */
.controls-bar {
    display: flex;
    justify-content: space-between;
    align-items: center;
    margin-bottom: 15px;
}
.controls-left { display: flex; align-items: center; gap: 10px; }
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
.search-box input { border: none; outline: none; }
.search-box button {
    border: none;
    background-color: #f0f0f0;
    padding: 0 10px;
    cursor: pointer;
    border-left: 1px solid #ccc;
}
.search-box button:hover { background-color: #e0e0e0; }
.search-box svg { width: 16px; height: 16px; color: #555; }
.btn-add-new {
    padding: 8px 16px;
    background-color: #e6dcd3;
    border: 1px solid #c9bbae;
    border-radius: 4px;
    color: #5f5f5f;
    font-weight: bold;
    cursor: pointer;
}
.btn-add-new:hover { background-color: #d8cec4; }

/* --- Bảng dữ liệu --- */
.table-wrapper {
    height: 500px;
    overflow-y: auto;
    /*border-top: 1px solid #ddd;*/
}
.table-wrapper::-webkit-scrollbar { width: 8px; }
.table-wrapper::-webkit-scrollbar-track { background: #f1f1f1; }
.table-wrapper::-webkit-scrollbar-thumb { background: #c1c1c1; border-radius: 4px; }
.table-wrapper::-webkit-scrollbar-thumb:hover { background: #a8a8a8; }

.data-table { width: 100%; border-collapse: collapse; }
.data-table thead th {
    background-color: transparent;
    padding: 12px 10px;
    text-align: left;
    font-weight: bold;
    color: #5f5f5f;
    font-size: 14px;
    border-bottom: 2px solid #ddd;
    position: sticky; top: 0; z-index: 1;
    cursor: pointer;
}
.data-table th .sort-arrows { display: inline-block; vertical-align: middle; margin-left: 5px; opacity: 0.5; }

.data-table tbody td {
    padding: 12px 10px;
    border-bottom: 1px solid #eee;
    vertical-align: middle;
    font-size: 14px;
}

/* Kiểu riêng cho link trong bảng */
.data-table .title-link {
    color: #007bff;
    text-decoration: none;
    font-weight: bold;
}
.data-table .title-link:hover {
    text-decoration: underline;
}

/* --- Công tắc (Toggle Switch) CSS (Tái sử dụng) --- */
.toggle-switch { position: relative; display: inline-block; width: 50px; height: 24px; vertical-align: middle; }
.toggle-switch input { opacity: 0; width: 0; height: 0; }
.slider {
    position: absolute; cursor: pointer; top: 0; left: 0; right: 0; bottom: 0;
    background-color: #ccc; transition: .4s; border-radius: 24px;
}
.slider:before {
    position: absolute; content: ""; height: 18px; width: 18px;
    left: 3px; bottom: 3px; background-color: white;
    transition: .4s; border-radius: 50%;
}
input:checked + .slider { background-color: #4CAF50; }
input:checked + .slider:before { transform: translateX(26px); }

/* --- Footer và Phân trang (Tái sử dụng) --- */
.page-footer {
    display: flex;
    justify-content: space-between;
    align-items: center;
    margin-top: 20px;
    padding: 10px 0;
    font-size: 14px;
    /*border-top: 1px solid #ddd;*/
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
                <div class="publish-settings-content">

                    <!-- Tiêu đề trang -->
                    <header class="page-header">
                        公告發布設定
                    </header>

                    <!-- Thanh công cụ: Filter, Search, Nút bấm -->
                    <div class="controls-bar">
                        <div class="controls-left">
                            <div class="filter-dropdown">
                                <select>
                                    <option>全部</option>
                                    <option>啟用</option>
                                    <option>停用</option>
                                </select>
                            </div>
                            <div class="search-box">
                                <input type="text" placeholder="搜尋...">
                                <button aria-label="Search">
                                    <svg xmlns="http://www.w3.org/2000/svg" width="16" height="16" fill="currentColor" viewBox="0 0 16 16">
                                        <path d="M11.742 10.344a6.5 6.5 0 1 0-1.397 1.398h-.001c.03.04.062.078.098.115l3.85 3.85a1 1 0 0 0 1.415-1.414l-3.85-3.85a1.007 1.007 0 0 0-.115-.1zM12 6.5a5.5 5.5 0 1 1-11 0 5.5 5.5 0 0 1 11 0z" />
                                    </svg>
                                </button>
                            </div>
                        </div>
                        <div class="controls-right">
                            <%--<button class="btn-add-new">新增公告</button>--%>
                            <a href="NotifySettings_add.aspx" class="btn-add-new" style="text-decoration: none">新增分類
                            </a>
                        </div>
                    </div>

                    <!-- Bảng dữ liệu có thanh cuộn -->
                    <div class="table-wrapper">
                        <table class="data-table">
                            <thead>
                                <tr>
                                    <th style="width: 10%;">啟用狀態 <span class="sort-arrows">↕</span></th>
                                    <th style="width: 15%;">分類 <span class="sort-arrows">↕</span></th>
                                    <th style="width: 25%;">公告名稱 <span class="sort-arrows">↕</span></th>
                                    <th style="width: 18%;">審核狀態 <span class="sort-arrows">↕</span></th>
                                    <th style="width: 16%;">發布日期 <span class="sort-arrows">↕</span></th>
                                    <th style="width: 16%;">建立日期 <span class="sort-arrows">↕</span></th>
                                </tr>
                            </thead>
                            <tbody>
                                <!-- Dữ liệu mẫu -->
                                <tr>
                                    <td>
                                        <label class="toggle-switch">
                                            <input type="checkbox" checked>
                                            <span class="slider"></span>
                                        </label>
                                    </td>
                                    <td>財務部公告(004)</td>
                                    <td><a href="#" class="title-link">近一年OOOOOOOOOO</a></td>
                                    <td>待審核</td>
                                    <td>2025/04/14</td>
                                    <td>2025/04/06</td>
                                </tr>
                                <tr>
                                    <td>
                                        <label class="toggle-switch">
                                            <input type="checkbox" checked>
                                            <span class="slider"></span>
                                        </label>
                                    </td>
                                    <td>會計部公告(002)</td>
                                    <td>會計公會OOOOOOOOOO</td>
                                    <td>第01關(直屬主管)何恬妮</td>
                                    <td>2025/04/10</td>
                                    <td>2025/04/02</td>
                                </tr>
                                <tr>
                                    <td>
                                        <label class="toggle-switch">
                                            <input type="checkbox" checked>
                                            <span class="slider"></span>
                                        </label>
                                    </td>
                                    <td>會計部公告(002)</td>
                                    <td>OOOOOOOOOOOOOO</td>
                                    <td>第02關(員工)吳恩憶</td>
                                    <td>2025/04/08</td>
                                    <td>2025/04/01</td>
                                </tr>
                                <tr>
                                    <td>
                                        <label class="toggle-switch">
                                            <input type="checkbox" checked>
                                            <span class="slider"></span>
                                        </label>
                                    </td>
                                    <td>最新公告(001)</td>
                                    <td>OOOOOOOOOOOOOO</td>
                                    <td>已發布</td>
                                    <td>2025/04/06</td>
                                    <td>2025/03/26</td>
                                </tr>
                                <!-- Thêm các hàng khác nếu cần -->
                            </tbody>
                        </table>
                    </div>

                    <!-- Footer và Phân trang -->
                    <footer class="page-footer">
                        <div class="show-per-page">
                            <label for="items-per-page">每頁顯示</label>
                            <select id="items-per-page">
                                <option value="20" selected>20</option>
                                <option value="50">50</option>
                                <option value="100">100</option>
                            </select>
                        </div>
                        <nav class="pagination">
                            <span class="current">1</span>
                            <a href="#">2</a>
                            <a href="#">3</a>
                            <a href="#">4</a>
                            <a href="#">5</a>
                            <a href="#" class="next">next &raquo;</a>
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

<script>
    // 重整
    $('#btn_refresh').click(function () { document.location.reload(); });


    //$('.menu-mini .list-group-item').on('click', function (e) {
    //    $('.menu-mini .list-group-item').removeClass('active');
    //    $(this).addClass('active');
    //});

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

