<%@ Page Language="C#" AutoEventWireup="true" CodeFile="MemberBindRegister.aspx.cs" Inherits="MemberBindRegister" %>

<%@ Register Src="~/WUC_Style.ascx" TagPrefix="uc1" TagName="WUC_Style" %>
<%@ Register Src="~/WUC_BottomJs.ascx" TagPrefix="uc1" TagName="WUC_BottomJs" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
  <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
  <meta name="viewport" content="width=device-width, initial-scale=1" />
  <title>新會員綁定註冊</title>

  <!-- 專案統一樣式 -->
  <uc1:WUC_Style runat="server" ID="WUC_Style" />

    <!-- multi language -->
    <script src="https://unpkg.com/jquery@3.6.0/dist/jquery.min.js"></script>
    <script src="https://unpkg.com/i18next@21.6.14/i18next.min.js"></script>
    <script src="https://unpkg.com/jquery-i18next@1.2.1/dist/umd/jquery-i18next.min.js"></script>
    <script src="https://unpkg.com/i18next-http-backend@1.4.5/i18nextHttpBackend.min.js"></script>
    <!-- /multi language -->

  <!-- 電腦版 樣式-->
  <style>
    /* ===== 版型骨架 ===== */
    html, body { 
        height:100%;
    }
    body {
        background: #d8ccc6;
    }

    /* 手機版 / 電腦版 切換  */
    .desktop-wrap { display:block; }
    .mobile-wrap  { display:none; }

    .bind-shell{
        background:#F2EEEC;
        border-radius:10px;
        padding:12px;
        margin:12px;
    }
    .bind-stage{
        background:#fff;
        border-radius:10px;
        overflow:hidden;
    }
    .bind-header{
        background:#e9e5e6;
        padding:12px 16px;
        border-bottom:1px solid #ddd;
        display:flex; align-items:center; gap:.5rem;
        font-weight:800; font-size:22px; color:#1a1a1a;
    }
    .bind-header .chev{
        display:inline-block; margin-right:.25rem;
    }

    .bind-body{
        background:#F9F6F5;
        padding:20px;
        min-height:60vh;
    }

    /* ===== 表單切版 ===== */
    .form-row{
        display:flex; align-items:center;
        gap:.75rem;
        margin-bottom:22px;
        flex-wrap:wrap;
    }
    .form-label{
        min-width: 140px;
        font-weight:700;
        color:#333;
        white-space:nowrap;
        display:flex; align-items:center; gap:.35rem;
    }
    .form-label .req{
        color:#d9534f;
        font-weight:900;
    }
    .form-ctrl{
        width: 260px;
    }
    .form-ctrl .form-control{
        height: 36px;
        font-size: 16px;
    }
    .form-hint{
        color:#888; white-space:nowrap;
        margin-left:.5rem;
    }

    /* 密碼相符 / 不相符 提示 */
    .pwd-indicator{
        display:inline-flex; align-items:center; gap:.4rem;
        font-weight:700;
    }
    .dot{
        width:18px; height:18px; border-radius:999px;
        display:inline-block;
    }
    .dot.ok{ background:#28a745; }
    .dot.err{ background:#dc3545; }

    .btn-area{
      margin-top: 30px;
      padding-top: 20px;
      border-top: 1px solid #ddd;
    }
    .btn-wrapper{
      display: flex;
      align-items: center;
      gap: .75rem;
      margin-left: calc(140px + .75rem);
    }
    .btn-save{
      background: #007bff;
      color: #fff;
      border: none;
      padding: 10px 40px;
      font-size: 16px;
      font-weight: 700;
      border-radius: 5px;
      cursor: pointer;
      transition: background 0.3s;
    }
    .btn-save:hover{
      background: #0056b3;
    }

    /* 響應式 */
    @media (max-width: 576px){
      .form-ctrl{ width:100%; }
      .form-hint{ margin-left:0; }
    }

    /* 在小螢幕時隱藏桌機版，顯示手機版 */
    @media (max-width:900px){
        .desktop-wrap { display:none; }
        .mobile-wrap  { display:block; }
    }
  </style>

  <!-- 手機版樣式 -->
  <style>
    /* 手機容器 */
    .mobile-wrap{
        min-height:100%;
        padding-bottom:64px;
        background:#f7f7f7;
        font-family:'Microsoft JhengHei','微軟正黑體',Arial,sans-serif;
        color:#333;
    }

    /* 手機 header */
    .mob-header{
        padding:12px 16px;
        background:#dcd6cf;
        border-bottom:1px solid #cfc7bf;
        text-align:center;
        position:relative;
    }
    .mob-header h1{
        font-size:20px;
        font-weight:800;
        margin:0;
        letter-spacing:.1em;
        color:#5f5f5f;
    }
    .mob-header-btn{
        position:absolute;
        left:8px; top:50%;
        transform:translateY(-50%);
        width:40px; height:40px;
        border:1px solid #bfb8b1;
        border-radius:8px;
        background:#f3f1ef;
        color:#4a4a4a;
        display:inline-flex;
        align-items:center;
        justify-content:center;
        padding:0;
        line-height:1;
        cursor:pointer;
    }
    .mob-header-btn:active{
        background:#e7e3df;
    }
    @media (max-width:900px){
        .mob-header h1{ padding-left:48px; }
    }

    /* 表單外框 */
    .mob-form-card{
        background:#ffffff;
        border:1px solid #dcdcdc;
        border-radius:2px;
        margin:10px;
        overflow:hidden;
    }

    /* 卡片內header */
    .mob-form-card-head{
        background:#e9e5e6;
        border-bottom:1px solid #cfc7bf;
        padding:14px 16px;
        font-size:18px;
        font-weight:800;
        color:#333;
        letter-spacing:.02em;
        display:flex;
        align-items:center;
        gap:8px;
    }
    .mob-form-card-head .chev-m{
        color:#333;
        font-weight:800;
    }

    .mob-form-card-body{
        background:#F9F6F5;
        padding:16px;
    }

    /* 手機欄位一列一列堆疊 */
    .mob-field-block{
        display:block;
        margin-bottom:20px;
    }
    .mob-field-label{
        font-size:15px;
        font-weight:700;
        color:#333;
        margin-bottom:6px;
        display:flex;
        align-items:center;
        gap:4px;
        line-height:1.4;
    }
    .mob-field-label .req-m{
        color:#d9534f;
        font-weight:900;
        font-size:14px;
    }
    .mob-field-ctrl .form-control{
        width:100%;
        height:40px;
        font-size:16px;
    }
    .mob-hint{
        font-size:13px;
        color:#888;
        margin-top:4px;
    }

    /* 手機 密碼一致提示 */
    .mob-pwd-indicator{
        margin-top:6px;
        display:inline-flex;
        align-items:center;
        gap:.4rem;
        font-weight:700;
        font-size:14px;
    }
    .mob-dot{
        width:16px; height:16px; border-radius:999px; display:inline-block;
    }
    .mob-dot.ok{ background:#28a745; }
    .mob-dot.err{ background:#dc3545; }

    /* 儲存按鈕區 */
    .mob-btn-area{
        padding-top:8px;
    }
    .mob-btn-save{
        display:inline-flex;
        align-items:center;
        justify-content:center;
        min-width:120px;
        height:44px;
        padding:0 20px;
        font-size:16px;
        font-weight:700;
        color:#fff;
        background:#1f1f1f;
        border:1px solid rgba(0,0,0,.8);
        border-radius:6px;
        text-decoration:none;
        cursor:pointer;
        line-height:1.2;
        width:100%;
        border-color:#000;
    }
    .mob-btn-save:active{
        background:#000;
    }

    /* 底部固定黑色導覽列 */
    .bottom-bar{
        position:fixed;
        left:0; right:0; bottom:0;
        height:64px;
        background:#111;
        color:#fff;
        display:flex;
        justify-content:flex-start;
        align-items:center;
        padding:0 12px;
        box-shadow:0 -2px 10px rgba(0,0,0,.25);
        z-index:999;
    }
    .bottom-bar .btn-nav{
        display:flex;
        align-items:center;
        justify-content:center;
        min-width:54px;
        height:44px;
        padding:0 14px;
        gap:8px;
        border-radius:8px;
        color:#fff;
        text-decoration:none;
        border:1px solid rgba(255,255,255,.25);
        font-size:16px;
        font-weight:700;
        background:#1f1f1f;
        line-height:1.2;
    }
    .bottom-bar .btn-nav i{ font-size:18px; }
    .bottom-bar .btn-nav:active{
        background:rgba(255,255,255,.08);
    }

  </style>
</head>

<body>
<form id="form1" runat="server">

  <!-- ================= 桌機版區塊 ================= -->
  <div class="desktop-wrap">
    <div class="container-fluid p-0">
      <div class="bind-shell">
        <div class="bind-stage">
          <!-- 標題列 -->
          <div class="bind-header">
            <span class="chev">»</span>
            <span data-i18n="filldata">新會員綁定註冊</span>
          </div>

          <!-- 內容 -->
          <div class="bind-body">

            <!-- 員工編號 -->
            <div class="form-row">
              <label class="form-label">
                <i class="fa fa-asterisk req" aria-hidden="true"></i> <span data-i18n="empcode">員工編號</span>
              </label>
              <div class="form-ctrl">
                <asp:TextBox ID="txtEmpNo" runat="server" CssClass="form-control" ClientIDMode="Static" />
              </div>
            </div>

            <!-- 出生年/月/日 -->
            <div class="form-row">
              <label class="form-label">
                <i class="fa fa-asterisk req" aria-hidden="true"></i> <span data-i18n="birthday">出生年月日</span>
              </label>
              <div class="form-ctrl">
                <asp:TextBox ID="txtBirth" runat="server" CssClass="form-control" ClientIDMode="Static" placeholder="YYYYMMDD" />
              </div>
              <span class="form-hint"><span data-i18n="ex">例</span>：19991023</span>
            </div>

            <!-- 密碼 -->
            <div class="form-row">
              <label class="form-label">
                  <i class="fa fa-asterisk req" aria-hidden="true"></i><span data-i18n="pass">密碼</span>
              </label>
              <div class="form-ctrl">
                <asp:TextBox ID="txtPwd" runat="server" CssClass="form-control" ClientIDMode="Static" TextMode="Password" />
              </div>
            </div>

            <!-- 密碼確認 -->
            <div class="form-row">
              <label class="form-label">
                <i class="fa fa-asterisk req" aria-hidden="true"></i> <span data-i18n="cfmpass">密碼確認</span>
              </label>
              <div class="form-ctrl">
                <asp:TextBox ID="txtPwd2" runat="server" CssClass="form-control" ClientIDMode="Static" TextMode="Password" />
              </div>
              <span id="pwdMatchHint" class="pwd-indicator">
                <span class="dot ok"></span>
                <span id="pwdMatchText" data-i18n="matchpass">密碼相符</span>
              </span>
            </div>

            <div class="btn-area">
              <asp:Button ID="btnSave" runat="server" Text="儲存" CssClass="btn-save"  ClientIDMode="Static" />
            </div>

          </div>
        </div>
      </div>
    </div>
  </div>
  <!-- ================= /桌機版區塊 ================= -->

  <!-- ================= 手機版區塊 ================= -->
  <div class="mobile-wrap">
    <!-- header -->
    <header class="mob-header">
      <button type="button" class="mob-header-btn" id="btnHamburger" aria-label="主選單">
        <i class="fa fa-bars" aria-hidden="true"></i>
      </button>
      <h1 data-i18n="restitle">新會員綁定註冊</h1>
    </header>

    <!-- 表單卡片 -->
    <section class="mob-form-card">
      <div class="mob-form-card-head">
        <span class="chev-m">»</span>
        <span data-i18n="filldata">請填寫以下資料</span>
      </div>

      <div class="mob-form-card-body">
        <!-- 員工編號 -->
        <div class="mob-field-block">
          <label class="mob-field-label">
            <span class="req-m">*</span><span data-i18n="empcode">員工編號</span>
          </label>
          <div class="mob-field-ctrl">
            <asp:TextBox ID="txtEmpNo_M" runat="server" CssClass="form-control" ClientIDMode="Static" />
          </div>
        </div>

        <!-- 出生年月日 -->
        <div class="mob-field-block">
          <label class="mob-field-label">
            <span class="req-m">*</span><span data-i18n="birthday">出生年月日</span>
          </label>
          <div class="mob-field-ctrl">
            <asp:TextBox ID="txtBirth_M" runat="server" CssClass="form-control" placeholder="YYYYMMDD" ClientIDMode="Static" />
          </div>
          <div class="mob-hint"><span data-i18n="ex">例</span>：19991023</div>
        </div>

        <!-- 密碼 -->
        <div class="mob-field-block">
          <label class="mob-field-label">
            <span class="req-m">*</span><span data-i18n="pass">密碼</span>
          </label>
          <div class="mob-field-ctrl">
            <asp:TextBox ID="txtPwd_M" runat="server" CssClass="form-control" TextMode="Password" ClientIDMode="Static" />
          </div>
        </div>

        <!-- 確認密碼 -->
        <div class="mob-field-block">
          <label class="mob-field-label">
            <span class="req-m">*</span><span data-i18n="cfmpass">密碼確認</span>
          </label>
          <div class="mob-field-ctrl">
            <asp:TextBox ID="txtPwd2_M" runat="server" CssClass="form-control" TextMode="Password" ClientIDMode="Static" />
          </div>

          <!-- 手機版密碼提示 -->
          <div id="pwdMatchHint_M" class="mob-pwd-indicator">
            <span class="mob-dot ok"></span>
            <span id="pwdMatchText_M" data-i18n="matchpass">密碼相符</span>
          </div>
        </div>

        <!-- 送出按鈕 -->
        <div class="mob-field-block mob-btn-area">
          <asp:Button ID="btnSaveMobile" runat="server" Text="儲存" CssClass="mob-btn-save" ClientIDMode="Static" />
        </div>
      </div>
    </section>

    <!-- 底部固定導覽列 -->
    <nav class="bottom-bar" role="navigation" aria-label="底部導覽">
      <a href='<%= ResolveUrl("~/login.aspx") %>' class="btn-nav" id="btnBack" title="返回">
          <i class="fa fa-angle-left" aria-hidden="true"></i><span data-i18n="return">返回</span>
      </a>
    </nav>
  </div>
  <!-- ================= /手機版區塊 ================= -->

  <uc1:WUC_BottomJs runat="server" ID="WUC_BottomJs" />
</form>

<script>
    $("#form1").on("submit", function (e) {
        e.preventDefault();
    });

    $("#form1").on("keydown", function (e) {
        if (e.key === "Enter") {
            e.preventDefault();
            return false;
        }
    });


</script>


    <!-- change language -->
<script>
    // 多語
    function getCookie(name) {
        var match = document.cookie.match(new RegExp('(^| )' + name + '=([^;]+)'));
        if (match) return match[2];
        return null;
    }

    // ⭐ LẤY NGÔN NGỮ TỪ URL (ưu tiên cao nhất)
    function getLanguageFromUrl() {
        var urlParams = new URLSearchParams(window.location.search);
        return urlParams.get('lang'); // Lấy ?lang=vi từ URL
    }

    // ⭐ Thứ tự ưu tiên: URL > Cookie > Default
    var langFromUrl = getLanguageFromUrl();        // Từ URL ?lang=vi
    var langFromCookie = getCookie("lang");        // Từ cookie
    var savedLang = langFromUrl || langFromCookie || "en"; // Ưu tiên URL trước

    // ⭐ NẾU CÓ LANG TRONG URL, LƯU VÀO COOKIE LUÔN (để lần sau không cần URL)
    if (langFromUrl) {
        document.cookie = "lang=" + langFromUrl + "; path=/; max-age=31536000"; // Lưu 1 năm
    }

    //var savedLang = getCookie("lang") || "en";

    i18next
        .use(i18nextHttpBackend)
        .init({
            lng: savedLang,
            debug: true,
            fallbackLng: 'en',
            backend: {
                loadPath: 'locales/{{lng}}/MemberBindRegister.json'
            }
        }, function () {
            jqueryI18next.init(i18next, $);
            updateContent();
            
        });

    function updateContent() {
        $('[data-i18n]').localize();
        $('#btnSave').val(i18next.t('save'));
        $('#btnSaveMobile').val(i18next.t('save'));
        //updateHint(); // Gọi lại để cập nhật text
        updatePasswordHintText();
    }

    // ⭐ THÊM FUNCTION NÀY
    function updatePasswordHintText() {
        // Desktop version
        var text = document.getElementById('pwdMatchText');
        if (text) {
            var currentKey = text.getAttribute('data-i18n') || 'matchpass';
            text.textContent = i18next.t(currentKey);
        }

        // Mobile version
        var textM = document.getElementById('pwdMatchText_M');
        if (textM) {
            var currentKeyM = textM.getAttribute('data-i18n') || 'matchpass';
            textM.textContent = i18next.t(currentKeyM);
        }
    }

    // ⭐ LẮNG NGHE SỰ KIỆN ĐỔI NGÔN NGỮ (nếu bạn có button đổi ngôn ngữ)
    // Ví dụ: khi user click button đổi ngôn ngữ
    function changeLanguage(lang) {
        //i18next.changeLanguage(lang, function () {
        //    updateContent(); // Gọi lại updateContent để cập nhật toàn bộ
        //});
        document.cookie = "lang=" + lang + "; path=/; max-age=31536000";
        i18next.changeLanguage(lang, function () {
            updateContent();
        });
    }
</script>

<!-- 前端互動 (電腦版) -->
<script>
    (function () {
        // 使用固定用戶端 ID（已設 ClientIDMode="Static"）
        var pwd1 = document.getElementById('txtPwd');
        var pwd2 = document.getElementById('txtPwd2');
        var hint = document.getElementById('pwdMatchHint');
        var text = document.getElementById('pwdMatchText');

        function updateHint() {
            var v1 = (pwd1.value || '').trim();
            var v2 = (pwd2.value || '').trim();
            var dot = hint.querySelector('.dot');

            if (!v1 && !v2) {
                dot.className = 'dot ok';
                text.setAttribute('data-i18n', 'matchpass');
                text.textContent = i18next.t('matchpass'); // ⭐ SỬA DỤNG i18next.t()
                //text.textContent = '密碼相符';
                return;
            }

            if (v1 === v2) {
                dot.className = 'dot ok';
                text.setAttribute('data-i18n', 'matchpass');
                text.textContent = i18next.t('matchpass'); // ⭐ SỬA DỤNG i18next.t()
                //text.textContent = '密碼相符';
            } else {
                dot.className = 'dot err';
                text.setAttribute('data-i18n', 'mismatch');
                text.textContent = i18next.t('mismatch'); // ⭐ SỬA DỤNG i18next.t()
                //text.textContent = '密碼不相符';
            }
        }

        if (pwd1 && pwd2) {
            pwd1.addEventListener('input', updateHint);
            pwd2.addEventListener('input', updateHint);
        }

        // ⭐ Expose function để gọi từ ngoài
        window.updateHint = updateHint;

    })();

    function getCate() {
        return new URLSearchParams(location.search).get('Cate') || '';
    }

    $('#btnSave').on('click', function () {
        var flag = true;
        const cate = new URLSearchParams(window.location.search).get('Cate');

        // SỬA: Lấy giá trị (.val()) và cắt khoảng trắng (.trim())
        var txtEmpNoVal = $('#txtEmpNo').val().trim();
        var txtBirthVal = $('#txtBirth').val().trim();
        var pwd1Val = $('#txtPwd').val().trim();
        var pwd2Val = $('#txtPwd2').val().trim();

        // Kiểm tra Mã nhân viên
        if (txtEmpNoVal == '') {
            flag = false;
            alert(i18next.t('alert_empno_empty'));
        }

        // Kiểm tra Ngày sinh
        // Lưu ý: logic cũ dùng else if ở đây có thể khiến thông báo ngày sinh bị bỏ qua nếu mã NV trống
        // Tốt nhất là dùng if riêng lẻ nếu muốn báo từng cái, hoặc giữ nguyên logic dòng chảy của bạn.
        // Dưới đây mình giữ logic kiểm tra tuần tự:

        if (flag && txtBirthVal == '') {
            flag = false;
            alert(i18next.t('alert_birth_empty'));
        }

        // Kiểm tra Mật khẩu
        if (flag && pwd1Val == '') {
            flag = false;
            alert(i18next.t('alert_pwd_empty'));
        }
        else if (flag && pwd2Val == '') {
            flag = false;
            alert(i18next.t('alert_pwd2_empty'));
        }
        else if (flag) {
            // Kiểm tra mật khẩu khớp nhau
            if (pwd1Val != pwd2Val) {
                flag = false;
                alert(i18next.t('alert_pwd_mismatch'));
            }
        }

        // Gửi Ajax nếu mọi thứ ok
        if (flag) {
            let postData = {};
            postData['txtEmpNo'] = txtEmpNoVal; // Dùng luôn biến đã lấy giá trị
            postData['txtBirth'] = txtBirthVal;
            postData['pwd1'] = pwd1Val;
            postData['pwd2'] = pwd2Val;

            if (cate == "Line") {
                $.ajax({
                    type: "POST",
                    url: "MemberBindRegister.aspx/Chk_Value",
                    data: JSON.stringify({ 'postData': postData, cate: getCate() }),
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (result) {
                        var link = result.d;
                        if (link && /^https?:\/\//i.test(link)) {
                            window.location.href = link;
                        } else {
                            alert(link || i18next.t('alert_register_success'));
                        }
                    },
                    error: (function (e) {
                        alert(e);
                        console.log(e);
                        window.location.reload();
                    })
                });
            }
            else if (cate == "Zalo") {
                $.ajax({
                    type: "POST",
                    url: "MemberBindRegister.aspx/Chk_Value2",
                    data: JSON.stringify({ 'postData': postData, cate: getCate() }),
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (result) {
                        var link = result.d;
                        if (link && /^https?:\/\//i.test(link)) {
                            window.location.href = link;
                        } else {
                            alert(link || i18next.t('alert_register_success'));
                        }
                    },
                    error: (function (e) {
                        alert(e);
                        console.log(e);
                        window.location.reload();
                    })
                });
            }
            return false;
        }

        // Quan trọng: Phải return false để chặn postback của button ASP.NET nếu validation sai
        return false;
    });
</script>

<!-- 前端互動 (手機版) -->
<script>
    (function () {
        var pwd1M = document.getElementById('txtPwd_M');
        var pwd2M = document.getElementById('txtPwd2_M');
        var hintM = document.getElementById('pwdMatchHint_M');
        var textM = document.getElementById('pwdMatchText_M');

        function updateHintMobile() {
            if (!pwd1M || !pwd2M || !hintM || !textM) { return; }

            var v1 = (pwd1M.value || '').trim();
            var v2 = (pwd2M.value || '').trim();

            var dotM = hintM.querySelector('.mob-dot');

            if (!v1 && !v2) {
                if (dotM) { dotM.className = 'mob-dot ok'; }
                textM.setAttribute('data-i18n', 'matchpass');
                textM.textContent = i18next.t('matchpass');
                //textM.textContent = '密碼相符';
                return;
            }

            if (v1 === v2) {
                if (dotM) { dotM.className = 'mob-dot ok'; }
                textM.setAttribute('data-i18n', 'matchpass');
                textM.textContent = i18next.t('matchpass');
                //textM.textContent = '密碼相符';
            } else {
                if (dotM) { dotM.className = 'mob-dot err'; }
                textM.setAttribute('data-i18n', 'mismatch');
                textM.textContent = i18next.t('mismatch');
                //textM.textContent = '密碼不相符';
            }
        }

        // 綁 input 事件
        if (pwd1M && pwd2M) {
            pwd1M.addEventListener('input', updateHintMobile);
            pwd2M.addEventListener('input', updateHintMobile);
        }

        // ⭐ Expose function
        window.updateHintMobile = updateHintMobile;
    })();


    // 手機版儲存按鈕行為
    $('#btnSaveMobile').on('click', function () {
        var flag = true;

        // 欄位（手機版用 _M 結尾）
        var txtEmpNoM = document.getElementById('txtEmpNo_M');   // 員工編號
        var txtBirthM = document.getElementById('txtBirth_M');   // 出生年月日
        var pwd1M = document.getElementById('txtPwd_M');     // 密碼
        var pwd2M = document.getElementById('txtPwd2_M');    // 密碼確認

        // 必填檢查
        if (!txtEmpNoM || (txtEmpNoM.value || '').trim() === '') {
            flag = false;
            //alert("員工編號空白，請輸入員工編號！");
            alert(i18next.t('alert_empno_empty')); // ⭐ SỬA ĐỔI
        }

        if (flag && (!txtBirthM || (txtBirthM.value || '').trim() === '')) {
            flag = false;
            //alert("員工出生年月日，請輸入員工出生年月日！");
            alert(i18next.t('alert_birth_empty')); // ⭐ SỬA ĐỔI
        }

        if (flag && (!pwd1M || (pwd1M.value || '').trim() === '')) {
            flag = false;
            //alert("員工密碼，請輸入員工密碼！");
            alert(i18next.t('alert_pwd_empty')); // ⭐ SỬA ĐỔI
        }

        if (flag && (!pwd2M || (pwd2M.value || '').trim() === '')) {
            flag = false;
            //alert("員工密碼確認，請輸入員工密碼確認！");
            alert(i18next.t('alert_pwd2_empty')); // ⭐ SỬA ĐỔI
        }

        if (flag) {
            var v1 = (pwd1M.value || '').trim();
            var v2 = (pwd2M.value || '').trim();
            if (v1 !== v2) {
                flag = false;
                //alert("密碼不相同，請重新輸入！");
                alert(i18next.t('alert_pwd_mismatch')); // ⭐ SỬA ĐỔI
            }
        }


        const cate = new URLSearchParams(window.location.search).get('Cate'); 

        if (flag) {

            let postData = {};
            // postData[0] = 員工編號
            // postData[1] = 出生年月日
            // postData[2] = 密碼
            // postData[3] = 密碼確認
            postData['txtEmpNo'] = $('#txtEmpNo_M').val();
            postData['txtBirth'] = $('#txtBirth_M').val();
            postData['pwd1'] = $('#txtPwd_M').val();
            postData['pwd2'] = $('#txtPwd2_M').val();

            if (cate == "Line") {
                $.ajax({
                    type: "POST",
                    url: "MemberBindRegister.aspx/Chk_Value",
                    data: JSON.stringify({ 'postData': postData }),
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (result) {

                        if (result.d.includes("line")) {
                            window.location.href = result.d;
                        } else {
                            alert(result.d);
                        }
                    },
                    error: (function (e) {
                        alert(e);
                        console.log(e);
                        window.location.reload();
                    })
                });
            }
            else if (cate == "Zalo") {
                $.ajax({
                    type: "POST",
                    url: "MemberBindRegister.aspx/Chk_Value2",
                    data: JSON.stringify({ 'postData': postData }),
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (result) {

                        //if (result.d.includes("line")) {
                        //    window.location.href = result.d;
                        //} else {
                        //    alert(result.d);
                        //}

                        var link = result.d;
                        if (link && /^https?:\/\//i.test(link)) {
                            window.location.href = link;          // chuyển sang Zalo/LINE
                        } else {
                            //alert(link || '註冊成功，請使用帳號密碼登入');
                            alert(link || i18next.t('alert_register_success')); // ⭐ SỬA ĐỔI
                        }

                    },
                    error: (function (e) {
                        alert(e);
                        console.log(e);
                        window.location.reload();
                    })
                });
            }

            return false;
        }

        return false;
    });
</script>
</body>
</html>


