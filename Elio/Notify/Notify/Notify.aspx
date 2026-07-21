<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Notify.aspx.cs" Inherits="Notify" %>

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
    /* ===== Left panel mini ===== */
    .panel-soft .panel-title{
      font-weight:700;font-size:20px;letter-spacing:3px;color:#777;text-align:center;
      background:#dcd6cf;border-radius:8px 8px 0 0;padding:8px 0
    }

    .list-group-item{
font-weight:bold;            /* nếu muốn không có viền item */
}



    /* bỏ style cũ của badge/icon nếu còn */
.menu-mini .list-group-item .badge,
.menu-mini .list-group-item i.fa-circle-caret-right { display:none; }

/* chừa khoảng bên phải cho icon tròn */
.menu-mini .list-group-item{
  position: relative;
  padding-right: 38px;  /* để không đè lên chữ */
  background: white;
  color: #111;
  border: 0;
}

/* icon tròn phải */
.menu-mini .list-group-item .menu-arrow{
  position: absolute;
  right: 12px;
  top: 50%;
  transform: translateY(-50%);
  width: 22px;
  height: 22px;
  line-height: 22px;
  text-align: center;
  border-radius: 50%;
  background: #555;     /* xám khi không active */
  color: #fff;          /* mũi tên trắng */
  font-size: 12px;      /* kích thước mũi tên */
}

/* hover (tuỳ chọn) */
.menu-mini .list-group-item:hover .menu-arrow{ background:#666; }

/* trạng thái ACTIVE: text xanh + icon nền xanh */
.menu-mini .list-group-item.active,
.menu-mini .list-group-item.active:focus,
.menu-mini .list-group-item.active:hover{
  background: white !important;
  color: #1976d2 !important;
}
.menu-mini .list-group-item.active .menu-arrow{
  background: #1976d2;
  color: #fff;
}



  </style>

    <style>
        /* --- Cài đặt chung cho vùng nội dung --- */
.announcement-content {
    /*background-color: #f5f2ed;*/ /* Màu nền hơi ngà */
    /*padding: 10px 30px 30px 30px;*/
    font-family: 'Microsoft JhengHei', '微軟正黑體', Arial, sans-serif;
    color: #4a4a4a;
    margin-top: -30px;
}

/* --- Tiêu đề và Thanh tìm kiếm --- */
.content-header .title-container {
    position: relative;
    padding-left: 20px;
    /*margin: 25px 0;*/
}

.content-header .title-container::before {
    content: '';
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

.search-box button {
    border: none;
    border-left: 2px solid #b3b3b3;
    background-color: transparent;
    padding: 0 12px;
    cursor: pointer;
    display: flex;
    align-items: center;
    justify-content: center;
}
.search-box button:hover { background-color: #f0f0f0; }
.search-box button svg { color: #777; width: 16px; height: 16px; }

/* --- Bảng dữ liệu --- */
.table-wrapper {
    background-color: #ffffff;
    border: 1px solid #e0e0e0;
    height: 485px; /* Chiều cao cố định để hiện thanh cuộn */
    overflow-y: auto; /* Kích hoạt thanh cuộn dọc */
}

/* CSS cho thanh cuộn tùy chỉnh (chỉ hoạt động trên trình duyệt Webkit) */
.table-wrapper::-webkit-scrollbar { width: 8px; }
.table-wrapper::-webkit-scrollbar-track { background: #f1f1f1; }
.table-wrapper::-webkit-scrollbar-thumb { background: #c1c1c1; border-radius: 4px; }
.table-wrapper::-webkit-scrollbar-thumb:hover { background: #a8a8a8; }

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
    position: sticky; /* Giữ header khi cuộn */
    top: 0;
    z-index: 1; /* Đảm bảo header nằm trên nội dung */
}

.announcement-table tbody td {
    padding: 12px 10px;
    border-bottom: 1px solid #e8e8e8;
    vertical-align: middle;
    font-size: 14px;
}

.announcement-table tbody tr:hover { background-color: #f9f9f9; }
.announcement-table tbody tr:last-child td { border-bottom: none; }

.announcement-table .col-title { width: 60%; text-align: left; }
.announcement-table .col-date { width: 20%; text-align: center; }
.announcement-table .col-views { width: 20%; text-align: center; }

.announcement-table .col-title a { text-decoration: none; color: #4a4a4a; }
.announcement-table .col-title a:hover { text-decoration: underline; }
.announcement-table .col-title span { color: #007bff; } /* Màu cho chữ [公告] */

.new-icon {
    display: inline-block;
    vertical-align: middle;
    margin-left: 5px;
    width: 16px;
    opacity: 0.7;
}

.highlight-views { color: #007bff; font-weight: bold; }

/* --- Footer và Phân trang --- */
.page-footer {
    display: flex;
    justify-content: space-between;
    align-items: center;
    margin-top: 20px;
    padding: 0 5px;
    font-size: 14px;
}

.show-per-page { display: flex; align-items: center; }
.show-per-page label { margin-right: 8px; }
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
    border-color: #ccc;
}

.pagination .current {
    background-color: #f0f0f0;
    border-color: #ccc;
    font-weight: bold;
    color: #333;
}

.pagination .next { font-family: Arial, sans-serif; }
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
                  <!-- Left mini menu -->
                  <div class="col-sm-3">
                    <div class="panel-soft">
                      <div class="panel-title">公 告 資 訊</div>
                      <div class="menu-mini list-group">
                        <a class="list-group-item" href="#">最新公告   <i class="fa-solid fa-chevron-right menu-arrow"></i>
                        <a class="list-group-item" href="#">會計部公告 <i class="fa-solid fa-chevron-right menu-arrow"></i>
                        <a class="list-group-item" href="#">行政部公告 <i class="fa-solid fa-chevron-right menu-arrow"></i>
                        <a class="list-group-item" href="#">財務部公告 <i class="fa-solid fa-chevron-right menu-arrow"></i><%--<span class="badge">●</span>--%></a>
                      </div>
                    </div>
                  </div>

                  <!-- Right content -->
                  <div class="col-sm-9">
                    
                      <!-- BẮT ĐẦU PHẦN NỘI DUNG CỦA BẠN -->
                      <div class="announcement-content">

                          <!-- Tiêu đề và Thanh tìm kiếm -->
                          <header class="content-header">
                              <div class="title-container">
                                  <h1>最新公告</h1>
                              </div>
                              <div class="search-container">
                                  <label for="keyword-search">關鍵字搜尋：</label>
                                  <div class="search-box">
                                      <input type="text" id="keyword-search" placeholder="請 輸入 關鍵 字">
                                      <button aria-label="Tìm kiếm">
                                          <svg xmlns="http://www.w3.org/2000/svg" width="16" height="16" fill="currentColor" viewBox="0 0 16 16">
                                              <path d="M11.742 10.344a6.5 6.5 0 1 0-1.397 1.398h-.001c.03.04.062.078.098.115l3.85 3.85a1 1 0 0 0 1.415-1.414l-3.85-3.85a1.007 1.007 0 0 0-.115-.1zM12 6.5a5.5 5.5 0 1 1-11 0 5.5 5.5 0 0 1 11 0z" />
                                          </svg>
                                      </button>
                                  </div>
                              </div>
                          </header>

                          <!-- Bảng dữ liệu có thanh cuộn -->
                          <div class="table-wrapper">
                              <table class="announcement-table">
                                  <thead>
                                      <tr>
                                          <th class="col-title" scope="col">標題</th>
                                          <th class="col-date" scope="col">發佈日期</th>
                                          <th class="col-views" scope="col">觀看次數</th>
                                      </tr>
                                  </thead>
                                  <tbody>
                                      <!-- Dữ liệu mẫu -->
                                      <tr>
                                          <td class="col-title">
                                              <a href="#"><span>【公告】</span>關於本公司近期業務進展之說明</a>
                                          </td>
                                          <td class="col-date">2025/04/16</td>
                                          <td class="col-views">168</td>
                                      </tr>
                                      <tr>
                                          <td class="col-title"><a href="#"><span>【公告】</span>本公司召開股東臨時會公告</a></td>
                                          <td class="col-date">2025/04/15</td>
                                          <td class="col-views">250</td>
                                      </tr>
                                      <tr>
                                          <td class="col-title"><a href="#"><span>【公告】</span>公告重要人事異動事宜</a></td>
                                          <td class="col-date">2025/04/15</td>
                                          <td class="col-views">1850</td>
                                      </tr>
                                      <tr>
                                          <td class="col-title"><a href="#"><span>【公告】</span>澄清媒體報導內容</a></td>
                                          <td class="col-date">2025/04/13</td>
                                          <td class="col-views">2125</td>
                                      </tr>
                                      <tr>
                                          <td class="col-title"><a href="#"><span>【公告】</span>重大訊息發布：策略合作案簽訂完成</a></td>
                                          <td class="col-date">2025/04/12</td>
                                          <td class="col-views">5</td>
                                      </tr>
                                      <tr>
                                          <td class="col-title"><a href="#"><span>【公告】</span>財務報表公告與說明事項</a></td>
                                          <td class="col-date">2025/04/12</td>
                                          <td class="col-views">24</td>
                                      </tr>
                                      <tr>
                                          <td class="col-title"><a href="#"><span>【公告】</span>關於本公司內部控制制度調整之公告</a></td>
                                          <td class="col-date">2025/04/10</td>
                                          <td class="col-views highlight-views">2125</td>
                                      </tr>
                                      <tr>
                                          <td class="col-title"><a href="#"><span>【公告】</span>說明市場傳聞與公司立場</a></td>
                                          <td class="col-date">2025/04/10</td>
                                          <td class="col-views">1579</td>
                                      </tr>
                                      <tr>
                                          <td class="col-title"><a href="#"><span>【公告】</span>年度股東常會召開通知</a></td>
                                          <td class="col-date">2025/04/10</td>
                                          <td class="col-views">876</td>
                                      </tr>
                                      <tr>
                                          <td class="col-title"><a href="#"><span>【公告】</span>重大投資計畫進度更新公告</a></td>
                                          <td class="col-date">2025/04/08</td>
                                          <td class="col-views">686</td>
                                      </tr>
                                      <tr>
                                          <td class="col-title"><a href="#"><span>【公告】</span>關於本公司近期業務進展之說明</a></td>
                                          <td class="col-date">2025/04/06</td>
                                          <td class="col-views">784</td>
                                      </tr>
                                      <tr>
                                          <td class="col-title"><a href="#"><span>【公告】</span>本公司召開股東臨時會公告</a></td>
                                          <td class="col-date">2025/03/24</td>
                                          <td class="col-views">14</td>
                                      </tr>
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

