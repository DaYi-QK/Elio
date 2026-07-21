<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Notify_view.aspx.cs" Inherits="Notify_view" %>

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

  <style>
    .flex-body label{flex:0 0 100px;}
  </style>



    <style>
        /* --- Vùng chứa chính --- */
.view-log-content {
    background-color: transparent;
    padding: 20px;
    font-family: 'Microsoft JhengHei', '微軟正黑體', sans-serif;
}

/* --- Header: Breadcrumb và Nút Back (Tái sử dụng) --- */
.page-top-header {
    display: flex; justify-content: space-between; align-items: center;
 font-size: 14px;
}
.breadcrumb { display: flex; align-items: center; gap: 8px; color: #666; background-color: transparent; }
.breadcrumb a { text-decoration: none; color: black; }
.breadcrumb a:hover { text-decoration: underline; }
.breadcrumb a.current { color: #007bff; font-weight: bold; }
.breadcrumb svg { vertical-align: middle; }
.back-button {
    display: flex; align-items: center; gap: 5px; padding: 6px 12px;
    background-color: #e0e0e0; border: 1px solid #c7c7c7; border-radius: 4px;
    text-decoration: none; color: #444; font-weight: bold;
}
.back-button:hover { background-color: #d1d1d1; }

/* --- Container chính của nội dung --- */
.log-container {
    background-color: #ffffff;
    border: 1px solid #dcdcdc;
}

/* --- Tiêu đề bài viết --- */
.article-title-section {
    display: flex; justify-content: space-between; align-items: flex-start;
    padding: 20px; background-color: #f0f0f0; border-bottom: 1px solid #dcdcdc;
}
.article-title-section h1 { font-size: 23pt;font-weight:bold;  color: #333; margin: 0; flex-grow: 1; }
.article-meta {
    flex-shrink: 0; text-align: right; color: #666; font-size: 14px; padding-left: 20px;
}
.article-meta span { display: block; }

/* --- Phần bảng dữ liệu --- */
.table-content-wrapper {
    padding: 20px;
}
.search-bar {
    display: flex; border: 1px solid #ccc; border-radius: 4px; overflow: hidden; margin-bottom: 15px;
}
.search-bar input {
    flex-grow: 1; border: none; outline: none; padding: 8px 12px; font-size: 14px;
}
.search-bar input::placeholder { color: #aaa; letter-spacing: 0.3em; }
.search-bar button {
    border: none; background-color: #f0f0f0; padding: 0 10px; cursor: pointer; border-left: 1px solid #ccc;
}
.search-bar svg { width: 16px; height: 16px; color: #555; }

/* --- Bảng có thanh cuộn --- */
.table-scroll-wrapper {
    height: 450px; /* Chiều cao cố định để có thanh cuộn */
    overflow-y: auto;
    /*border-top: 1px solid #ddd;*/
}
.table-scroll-wrapper::-webkit-scrollbar { width: 8px; }
.table-scroll-wrapper::-webkit-scrollbar-track { background: #f1f1f1; }
.table-scroll-wrapper::-webkit-scrollbar-thumb { background: #c1c1c1; border-radius: 4px; }
.table-scroll-wrapper::-webkit-scrollbar-thumb:hover { background: #a8a8a8; }

.data-table { width: 100%; border-collapse: collapse; }
.data-table thead th {
    background-color: transparent; padding: 12px 10px; text-align: left;
    font-weight: bold; color: #5f5f5f; font-size: 14px;
    border-bottom: 2px solid #ddd; position: sticky; top: 0; z-index: 1; cursor: pointer;
}
.data-table th .sort-arrows { display: inline-block; vertical-align: middle; margin-left: 5px; opacity: 0.5; }

.data-table tbody td {
    padding: 12px 10px; border-bottom: 1px solid #eee;
    vertical-align: middle; font-size: 14px;
}
.data-table .row-index {
    display: inline-block;
    width: 2em; /* Tạo khoảng cách đều cho số thứ tự */
    text-align: right;
    margin-right: 1em;
    color: #888;
}

/* --- Footer của bảng --- */
.table-summary-footer {
    /*display: flex;*/
    /*justify-content: space-between;*/
    padding: 15px 20px;
    border-top: 1px solid #ddd;
    background-color: #fafafa;
    font-weight: bold;
    color: #5f5f5f;
    text-align:center;
    font-size:20pt;
}

        .table-summary-footer span {
            padding-right: 40px;
        }

        .data-table .td-index {
    text-align: center;
    color: #888;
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

                <!-- BẮT ĐẦU PHẦN NỘI DUNG -->
                <div class="view-log-content">

                    <!-- Breadcrumb và nút Back -->
                    <header class="page-top-header">
                        <nav class="breadcrumb">
                            <a href="#">
                                <%--<svg xmlns="http://www.w3.org/2000/svg" width="16" height="16" fill="currentColor" viewBox="0 0 16 16">
                                    <path d="M6.5 14.5v-3.505c0-.245.25-.495.5-.495h2c.25 0 .5.25.5.5v3.5a.5.5 0 0 0 .5.5h4a.5.5 0 0 0 .5-.5v-7a.5.5 0 0 0-.146-.354L13 5.793V2.5a.5.5 0 0 0-.5-.5h-1a.5.5 0 0 0-.5.5v1.293L8.354 1.146a.5.5 0 0 0-.708 0l-6 6A.5.5 0 0 0 1.5 7.5v7a.5.5 0 0 0 .5.5h4a.5.5 0 0 0 .5-.5z" />
                                </svg>--%>
                                <i class="fa-solid fa-house"></i>
                            </a>
                            <span>&gt;</span>
                            <a href="#">公告資訊</a>
                            <span>&gt;</span>
                            <a href="#">最新公告</a>
                            <span>&gt;</span>
                            <a href="#" class="current">【公告】關於本公司近期業務進展之說明(瀏覽資料)</a>
                        </nav>
                        
                        <nav  class="breadcrumb">
                                              <a href="#" class="back-button">返回
<svg xmlns="http://www.w3.org/2000/svg" width="16" height="16" fill="currentColor" viewBox="0 0 16 16">
    <path fill-rule="evenodd" d="M8 3a5 5 0 1 0 4.546 2.914.5.5 0 0 1 .908-.417A6 6 0 1 1 8 2v1z" />
    <path d="M8 4.466V.534a.25.25 0 0 1 .41-.192l2.36 1.966c.12.1.12.284 0 .384L8.41 4.658A.25.25 0 0 1 8 4.466z" />
</svg>
                  </a>
                        </nav>

                    </header>

                    <!-- Container chính của nội dung -->
                    <div class="log-container">
                        <!-- Tiêu đề bài viết -->
                        <div class="article-title-section">
                            <h1>【公告】關於本公司近期業務進展之說明</h1>
                            <div class="article-meta">
                                <span>觀看次數 : 168</span>
                                <span>發布日期 : 2025/04/16</span>
                            </div>
                        </div>

                        <!-- Phần bảng dữ liệu -->
                        <div class="table-content-wrapper">
                            <!-- Thanh tìm kiếm trong bảng -->
                            <div class="search-bar">
                                <input type="text" placeholder="請 輸入 搜尋 關 鍵 字">
                                <button aria-label="Search">
                                    <svg xmlns="http://www.w3.org/2000/svg" width="16" height="16" fill="currentColor" viewBox="0 0 16 16">
                                        <path d="M11.742 10.344a6.5 6.5 0 1 0-1.397 1.398h-.001c.03.04.062.078.098.115l3.85 3.85a1 1 0 0 0 1.415-1.414l-3.85-3.85a1.007 1.007 0 0 0-.115-.1zM12 6.5a5.5 5.5 0 1 1-11 0 5.5 5.5 0 0 1 11 0z" />
                                    </svg>
                                </button>
                            </div>

                            <!-- Bảng có thanh cuộn -->
                            <div class="table-scroll-wrapper">
                                <table class="data-table">
                                    <thead>
                                        <tr>
                                            <!-- Cột mới cho STT, bạn có thể để trống hoặc dùng ký tự '#' -->
                                            <th style="width: 8%;">#</th>
                                            <!-- Điều chỉnh lại chiều rộng các cột còn lại -->
                                            <th style="width: 37%;">瀏覽人員 <span class="sort-arrows">↕</span></th>
                                            <th style="width: 25%;">瀏覽次數 <span class="sort-arrows">↕</span></th>
                                            <th style="width: 30%;">最近瀏覽時間 <span class="sort-arrows">↕</span></th>
                                        </tr>
                                    </thead>
                                    <tbody>
                                        <tr>
                                            <!-- 1. STT giờ nằm trong một <td> riêng -->
                                            <td class="td-index">1</td>
                                            <!-- 2. Dữ liệu tên không còn chứa span STT -->
                                            <td>張曉明(1679467)</td>
                                            <td>44</td>
                                            <td>2025/04/30 18:56:12</td>
                                        </tr>
                                        <tr>
                                            <td class="td-index">2</td>
                                            <td>劉惠君(4898732)</td>
                                            <td>54</td>
                                            <td>2025/04/23 09:28:56</td>
                                        </tr>
                                        <tr>
                                            <td class="td-index">3</td>
                                            <td>盧曉曉(7955493)</td>
                                            <td>38</td>
                                            <td>2025/04/21 13:35:45</td>
                                        </tr>
                                        <tr>
                                            <td class="td-index">4</td>
                                            <td>林義祥(5498722)</td>
                                            <td>32</td>
                                            <td>2025/04/21 15:50:44</td>
                                        </tr>
                                        <!-- Thêm dữ liệu mẫu nếu cần -->
                                    </tbody>
                                </table>
                            </div>
                        </div>

                        <!-- Footer của bảng -->
                        <footer class="table-summary-footer">
                            <span>瀏覽總人數 : 4</span>
                            <span>觀看總次數 : 168</span>
                        </footer>
                    </div>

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


    $('.menu-mini .list-group-item').on('click', function (e) {
        $('.menu-mini .list-group-item').removeClass('active');
        $(this).addClass('active');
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

