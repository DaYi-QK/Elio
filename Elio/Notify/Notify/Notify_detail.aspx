<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Notify_detail.aspx.cs" Inherits="Notify_detail" %>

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

    <%--/* --- content --- */--%>
    <style>
        .main-content {
    flex: 1; /* Chiếm hết không gian còn lại */
    padding: 20px 30px;
    background-color: transparent;
    font-family: 'Microsoft JhengHei', '微軟正黑體', sans-serif;
}

/* Header: Breadcrumb và Nút Back */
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
.breadcrumb a:hover { text-decoration: underline; }
.breadcrumb a.current { color: #007bff; font-weight: bold; }
.breadcrumb svg { vertical-align: middle; }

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
.back-button:hover { background-color: #d1d1d1; }

/* Nội dung bài viết */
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
.article-meta span { display: block; }

.article-body-wrapper {
    height: 600px; /* Chiều cao cố định để có thanh cuộn */
    overflow-y: auto;
    padding: 25px;
}

/* Tùy chỉnh thanh cuộn cho đẹp hơn */
.article-body-wrapper::-webkit-scrollbar { width: 8px; }
.article-body-wrapper::-webkit-scrollbar-track { background: #f1f1f1; }
.article-body-wrapper::-webkit-scrollbar-thumb { background: #c1c1c1; border-radius: 4px; }
.article-body-wrapper::-webkit-scrollbar-thumb:hover { background: #a8a8a8; }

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

</head>
<body>
<form id="form1" runat="server">
  <div class="container-fluid h-100 d-flex flex-column p-0">
    <article class="wrapper">
      <div class="wrap-right">
        <div class="card cards card-inner">
          <div class="card-body p-0">
            <div class="container-fluid">


                    <!-- Nội dung thông báo -->
                    <main class="main-content">
                        <!-- Breadcrumb và nút Back -->
                        <header class="article-header">
                            <nav class="breadcrumb">
                                <a href="#">
                                    <%--<svg xmlns="http://www.w3.org/2000/svg" width="16" height="16" fill="currentColor" viewBox="0 0 16 16">
                                        <path d="M6.5 14.5v-3.505c0-.245.25-.495.5-.495h2c.25 0 .5.25.5.5v3.5a.5.5 0 0 0 .5.5h4a.5.5 0 0 0 .5-.5v-7a.5.5 0 0 0-.146-.354L13 5.793V2.5a.5.5 0 0 0-.5-.5h-1a.5.5 0 0 0-.5.5v1.293L8.354 1.146a.5.5 0 0 0-.708 0l-6 6A.5.5 0 0 0 1.5 7.5v7a.5.5 0 0 0 .5.5h4a.5.5 0 0 0 .5-.5z" />
                                    </svg>--%>
                                    <i class="fa-solid fa-house"></i>
                                </a>
                                <%--<span>&gt;</span>--%> >
                                <a href="#">公告資訊</a>
                                <span>&gt;</span>
                                <a href="#">最新公告</a>
                                <span>&gt;</span>
                                <a href="#" class="current">【公告】關於本公司近期業務進展之說明</a>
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

                        <!-- Nội dung bài viết -->
                        <article class="announcement-article">
                            <div class="article-title-section">
                                <h1>【公告】關於本公司近期業務進展之說明</h1>
                                <div class="article-meta">
                                    <span>觀看次數 : 168</span>
                                    <span>發布日期 : 2025/04/16</span>
                                </div>
                            </div>
                            <div class="article-body-wrapper">
                                <div class="article-content">
                                    <p>親愛的投資人及利害關係人您好：</p>
                                    <p>本公司一向秉持誠信原則，重視資訊揭露，為使大眾瞭解公司最新營運情況，特此公告近期業務之相關進展如下：</p>

                                    <h3>一、業務拓展情形</h3>
                                    <p>本公司近期積極拓展市場版圖，已成功與數家國內外策略夥伴洽談合作事宜，並於本季初完成兩項重點專案的簽約作業，有助於提升未來營收與品牌能見度。</p>

                                    <h3>二、產品與服務更新</h3>
                                    <p>本公司持續投入研發資源，優化既有產品線，並預計於下季度推出全新服務方案，目前已進入測試與市場預熱階段，反應正面。</p>

                                    <h3>三、營運績效簡要</h3>
                                    <p>雖整體市場環境仍具挑戰性，但在內部營運效率提升與成本控管下，初步營收數據顯示穩健成長趨勢。詳細財務數據將依規定公告於定期財報中。</p>

                                    <h3>四、未來展望</h3>
                                    <p>本公司將持續秉持穩健經營策略，靈活應對市場變化，強化核心競爭力，以期為股東與所有利害關係人創造長期價值。</p>
                                </div>
                            </div>
                        </article>
                    </main>
                          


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

