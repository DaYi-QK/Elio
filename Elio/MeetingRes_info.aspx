<%@ Page Language="C#" AutoEventWireup="true" CodeFile="MeetingRes_info.aspx.cs" Inherits="MeetingRes_info" %>
<%@ Register Src="~/WUC_Style.ascx" TagPrefix="uc1" TagName="WUC_Style" %>
<%@ Register Src="~/WUC_BottomJs.ascx" TagPrefix="uc1" TagName="WUC_BottomJs" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
  <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
  <title>奧林巴斯 - 預約申請</title>
  <uc1:WUC_Style runat="server" ID="WUC_Style" />

  <!-- multi language -->
  <script src="https://unpkg.com/jquery@3.6.0/dist/jquery.min.js"></script>
  <script src="https://unpkg.com/i18next@21.6.14/i18next.min.js"></script>
  <script src="https://unpkg.com/jquery-i18next@1.2.1/dist/umd/jquery-i18next.min.js"></script>
  <script src="https://unpkg.com/i18next-http-backend@1.4.5/i18nextHttpBackend.min.js"></script>
  <!-- /multi language -->

  <style>
    html, body, form { height: 100%; }
    .container-fluid.h-100 { height: 100% !important; }
    .wrapper, .wrap-right, .card.cards.card-inner { height: 100%; }
    .cards.card-inner .card-body{ display:flex; flex-direction:column; height:100%; min-height:0; }
    .cards.card-inner .card-body > .container-fluid{ display:flex; flex-direction:column; flex:1 1 auto; min-height:0; }
    .form-row { display:flex; align-items:center; gap:.75rem; margin-bottom:.75rem; flex-wrap:wrap; }
    .form-label { white-space:nowrap; min-width:max-content; }
    .w-240 { width:240px; }
    .w-200 { width:200px; }
    .w-160 { width:160px; }
    .w-120 { width:120px; }
    .btn-icon { display:inline-flex; align-items:center; justify-content:center; width:36px; height:36px; border:1px solid rgba(0,0,0,.2); border-radius:.375rem; background:#fff; line-height:1; }
    .action-bar { display:flex; gap:.5rem; margin-left:auto; }
    .btn-blue, .btn-red{ display:inline-flex; align-items:center; justify-content:center; padding:.45rem 1rem; font-weight:700; border-radius:.375rem; border:1px solid transparent; color:#000; }
    .btn-blue{ background: rgba(13,110,253,.5); border-color: rgba(13,110,253,.7); }
    .btn-red{  background: rgba(220,53,69,.5); border-color: rgba(220,53,69,.7); }
    .btn-blue:hover{ background: rgba(13,110,253,.7); }
    .btn-red:hover{  background: rgba(220,53,69,.7); }
    .block-title{ font-weight:700; margin:1rem 0 .5rem; }
    .input-group.w-240 { width: 240px; }
    .input-group .form-control { border-top-right-radius: 0; border-bottom-right-radius: 0; }
    .input-group .btn { border-top-left-radius: 0; border-bottom-left-radius: 0; border-left: 0; }
    @media (max-width: 900px){
      .w-240, .w-200, .w-160, .w-120 { width:100%; }
      .form-row { align-items:flex-start; }
      .action-bar { width:100%; justify-content:flex-end; }
    }
  </style>


    <%--css cho div qrcode--%>
    <style>
        
.form-qr-grid{
  display:grid;
  grid-template-columns: minmax(0,1fr) 320px; /* trái = form, phải = QR 320px */
  column-gap:16px;
  align-items:start;
}
.qr-col{ justify-self:end; align-self:start; }
.qr-box{
  background:#fff; border-radius:12px; padding:10px;
  box-shadow:0 8px 24px rgba(0,0,0,.08);
}
.qr-img{ display:block; width:100%; height:auto; }

@media (max-width: 991.98px){
  .form-qr-grid{ display:block; }
  .qr-col{ width:240px; max-width:60vw; margin-left:auto; margin-bottom:12px; }
}



    </style>
</head>
<body>
<form id="form1" runat="server">
  <div class="container-fluid h-100 d-flex flex-column p-0">
    <article class="wrapper">
      <div class="wrap-right">
        <div class="card cards card-inner">
          <div class="card-body p-3">
            <div class="container-fluid h-100 d-flex flex-column p-0">

              <!-- 頂部操作列 取消 / 申請 -->

              <!-- 基本資訊 -->
              <div class="card border-0 rounded-0 p-3 pt-2" style="background:rgba(255,255,255,.66);">

                  <!-- GRID 2 CỘT: TRÁI = FIELD, PHẢI = QR -->
                  <div class="form-qr-grid">

                      <!-- Cột trái: GIỮ NGUYÊN các field phía trên (tới 外部人員) -->
                      <div class="form-col-left">
                          <!-- 會議主題 -->
                          <div class="form-row">
                              <label class="form-label"><span data-i18n="topic">會議主題</span>：</label>
                              <asp:Label ID="txtTopic" runat="server" ClientIDMode="Static" CssClass="form-control w-240"></asp:Label>
                          </div>

                          <!-- 會議室 -->
                          <div class="form-row">
                              <label class="form-label"><span data-i18n="room">會議室</span>：</label>
                              <asp:Label ID="ddlRoom" runat="server" ClientIDMode="Static" CssClass="form-control w-240"></asp:Label>
                          </div>

                          <!-- 日期與時間 -->
                          <div class="form-row">
                              <label class="form-label"><span data-i18n="room">日期與時間</span>：</label>
                              <div class="d-flex align-items-center gap-2 flex-wrap">
                                  <div class="d-flex align-items-center gap-2">
                                      <asp:Label ID="dtDate" runat="server" ClientIDMode="Static" TextMode="Date" CssClass="form-control w-200" ></asp:Label>
                                  </div>
                                  <div class="d-flex align-items-center gap-2">
                                      <asp:Label ID="tmStart" runat="server" ClientIDMode="Static" TextMode="Time" CssClass="form-control w-160"></asp:Label>
                                      <span class="mx-1">～</span>
                                      <asp:Label ID="tmEnd" runat="server" ClientIDMode="Static" TextMode="Time" CssClass="form-control w-160"></asp:Label>
                                  </div>
                              </div>
                          </div>

                          <!-- 參與人員 -->
                          <div class="block-title"><span data-i18n="people">參與人員</span>：</div>

                          <!-- 內部人員 -->
                          <div class="form-row">
                              <label class="form-label" data-i18n="appicant">內部人員</label>
                              <div class="input-group w-240">
                                  <asp:Label ID="txtMembersIn" runat="server" ClientIDMode="Static" CssClass="form-control"></asp:Label>
                              </div>
                          </div>

                          <!-- 外部人員 -->
                          <div class="form-row">
                              <label class="form-label" data-i18n="other">外部人員</label>
                              <asp:Label ID="txtMembersOut" runat="server" ClientIDMode="Static" CssClass="form-control w-240"></asp:Label>
                          </div>
                      </div>
                      <!-- /form-col-left -->

                      <!-- Cột phải: QR NẰM TRONG CARD TRẮNG -->
                      <aside class="qr-col">
                          <div class="qr-box">
                              <asp:Image ID="imgQr" runat="server" CssClass="qr-img"/>
                          </div>
                          <div class="text-center mt-1">
                              <small class="text-muted" data-i18n="qr">掃描 QR 開啟本頁</small>
                          </div>
                      </aside>

                  </div>
                  <!-- /form-qr-grid -->

                <hr class="my-3" />

                <!-- 公司名稱 -->
                <div class="form-row">
                  <label class="form-label" data-i18n="companyname"> 公司名稱
                  </label>
                    <asp:Label ID="txtCompany" runat="server" ClientIDMode="Static"
             CssClass="form-control w-240" />
                </div>

                <!-- 聯絡人 -->
                <div class="form-row">
                  <label class="form-label" data-i18n="contactto">聯絡人
                  </label>
                    <asp:Label ID="txtContact" runat="server" ClientIDMode="Static"
             CssClass="form-control w-200" />
                </div>

                <!-- 聯絡電話 -->
                <div class="form-row">
                  <label class="form-label" data-i18n="phone">聯絡電話
                  </label>
                    <asp:Label ID="txtPhone" runat="server" ClientIDMode="Static"
             CssClass="form-control w-200" />
                </div>

              </div><!-- /card -->


            </div>
          </div>
        </div>
      </div>
    </article>
  </div>
</form>

<uc1:WUC_BottomJs runat="server" ID="WUC_BottomJs" />
</body>
</html>


<%-- change language --%>
<script>
    function getCookie(name) {
        var match = document.cookie.match(new RegExp('(^| )' + name + '=([^;]+)'));
        if (match) return match[2];
        return null;
    }


    var savedLang = getCookie("lang") || "en"; // default: en

    i18next
        .use(i18nextHttpBackend)
        .init({
            lng: savedLang,
            debug: true,
            fallbackLng: 'en',
            backend: {
                loadPath: 'locales/{{lng}}/MeetingRes_info.json'
            }
        }, function (err, t) {
            jqueryI18next.init(i18next, $);
            console.log("i18next current lang:", i18next.language); // ✅ Đặt ở đây
            updateContent(); // dịch toàn trang + cập nhật label
        });

    function updateContent() {
        $('[data-i18n]').localize();
        //$('#btnSubmit').val(i18next.t('save'));  // áp dụng JSON giữ nguyên asp:Button
    }
</script>


