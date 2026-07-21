<%@ Page Language="C#" AutoEventWireup="true" CodeFile="DS_info.aspx.cs"
Inherits="DS_info" %> <%@ Register Src="~/WUC_Style.ascx" TagPrefix="uc1"
TagName="WUC_Style" %> <%@ Register Src="~/WUC_BottomJs.ascx" TagPrefix="uc1"
TagName="WUC_BottomJs" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
  <head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title>Ceasar - 預約申請</title>
    <uc1:WUC_Style runat="server" ID="WUC_Style" />

    <meta name="viewport" content="width=device-width, initial-scale=1.0" />

    <!-- multi language -->
    <script src="https://unpkg.com/jquery@3.6.0/dist/jquery.min.js"></script>
    <script src="https://unpkg.com/i18next@21.6.14/i18next.min.js"></script>
    <script src="https://unpkg.com/jquery-i18next@1.2.1/dist/umd/jquery-i18next.min.js"></script>
    <script src="https://unpkg.com/i18next-http-backend@1.4.5/i18nextHttpBackend.min.js"></script>
    <!-- /multi language -->

    <script
      src="https://kit.fontawesome.com/9a5346670e.js"
      crossorigin="anonymous"
    ></script>
    <link
      href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.0/dist/css/bootstrap.min.css"
      rel="stylesheet"
    />

      <style>
          /* ✅ THAY BẰNG CÁI NÀY */
          .center-stage {
              min-height: calc(100vh - 40px);
              display: flex;
              flex-direction: column; /* ✅ THÊM DÒNG NÀY */
              align-items: center;
              justify-content: center;
              padding: 16px;
              background: #f7f7f7;
              gap: 15px; /* ✅ THÊM DÒNG NÀY */
          }

          /* Tăng kích thước trên màn hình mobile */
          @media (max-width: 768px) {
              .center-stage {
                  min-height: calc(100vh - 20px); /* Giảm margin trên/dưới */
                  padding: 12px; /* Giảm padding để có nhiều không gian hơn */
              }
          }

          /* card look */
          .booking-card {
              width: 100%;
              max-width: 420px;
              background: #fff;
              border-radius: 12px;
              box-shadow: 0 10px 30px rgba(0, 0, 0, 0.08);
              overflow: hidden;
              border: 1px solid #e9e9e9;
          }

          .booking-header {
              padding: 16px 18px;
              background: #f4ebe9;
              border-bottom: 1px solid #eadedb;
          }

          .brand-row {
              display: flex;
              align-items: center;
              gap: 10px;
              font-weight: 600;
              color: #333;
          }

          .status {
              margin-top: 6px;
              color: #c23a3a;
              font-weight: 700;
          }

              .status .dot {
                  color: #d9534f;
              }

          .detail {
              padding: 12px 18px 2px;
              border-bottom: 1px solid #eee;
          }

              .detail h6 {
                  font-weight: 700;
                  margin: 8px 0 10px;
                  color: #333;
              }

              .detail .rowline {
                  display: grid;
                  grid-template-columns: 140px 1fr;
                  /*grid-template-columns: minmax(120px, auto) 1fr;*/ /* ✅ Tự động điều chỉnh */
                  gap: 8px;
                  margin: 6px 0;
                  font-size: 14px;
              }

          .rowline .label {
              color: #777;
          }

          .rowline .value {
              color: #333;
          }

          .bigcheck {
              display: flex;
              align-items: center;
              justify-content: center;
              padding: 10px 0 8px;
          }

          .confirm-title {
              text-align: center;
              font-weight: 800;
              font-size: 18px;
              /*margin-top: 6px;*/
          }

          .confirm-sub {
              text-align: center;
              color: #333;
              margin: 2px 0 18px;
              font-weight: 600;
          }

          .footer {
              background: #f1f1f1;
              padding: 12px 18px;
              font-size: 13px;
              color: #444;
              border-top: 1px solid #e5e5e5;
          }

              .footer .rowline {
                  grid-template-columns: 64px 1fr;
              }

          .text-primary-link {
              color: #0d6efd;
              text-decoration: none;
          }

          .icon {
              width: 100px;
          }

          .btnSave{
              padding: 10px 8px;
              background-color:  #1D9E75;    
              border-color: #1D9E75;
              border-radius: 5px;
              color: #fff;
              font-weight:bold;
              width: 20%;
          }

          @media (max-width: 768px) {
              .booking-info-page .wrapper {
                  padding: 0 !important;
              }

              .booking-info-page .wrap-right {
                  padding: 0 !important;
              }

              .booking-info-page .card-inner,
              .booking-info-page .card-body {
                  padding: 0 !important;
                  margin: 0 !important;
              }
          }
      </style>


      <%--// Css process --%>
      <style>
          /*body {
              font-family: sans-serif;
              background: #f5f5f5;
              display: flex;
              justify-content: center;
              align-items: center;
              min-height: 100vh;
              margin: 0;
          }*/

          .card1 {
              /*background: #fff;*/

              margin-top: 10px;
              border-radius: 16px;
              padding: 1rem 0;
              box-shadow: 0 2px 12px rgba(0,0,0,0.08);
              width: 100%;

              /* Màu nền với độ trong suốt (RGBA) */
  background-color: rgba(255, 255, 255, 0.3); /* Trắng, 30% độ mờ */
  
  /* Làm mờ phần nền phía sau */
  -webkit-backdrop-filter: blur(10px); /* Hỗ trợ Safari */
  backdrop-filter: blur(10px);

              /*max-width: 520px;*/
          }

          .stepper {
              position: relative;
              display: flex;
              justify-content: space-between;
              align-items: flex-start;
              
          }

          .stepper-track-bg {
              position: absolute;
              top: 13px;
              height: 2px;
              background: #e0e0e0;
              z-index: 0;
          }

          .stepper-track-fill {
              position: absolute;
              top: 13px;
              height: 2px;
              background: #1D9E75;
              z-index: 1;
              width: 0;
              transition: width 0.35s ease;
          }

          .step {
              position: relative;
              z-index: 2;
              display: flex;
              flex-direction: column;
              align-items: center;
              gap: 10px;
              flex: 1;
          }

          .dot {
              width: 28px;
              height: 28px;
              border-radius: 50%;
              border: 2px solid #e0e0e0;
              background: #fff;
              display: flex;
              align-items: center;
              justify-content: center;
              transition: all 0.2s;
              cursor: pointer;
          }

          .dot-inner {
              width: 10px;
              height: 10px;
              border-radius: 50%;
              background: #e0e0e0;
              transition: all 0.2s;
          }

          /* done: đã đi qua (i < cur) — filled xanh đậm */
          .step.done .dot {
              border-color: #1D9E75;
              background: #1D9E75;
          }

          .step.done .dot-inner {
              background: #fff;
          }

          /* active: đang xem (i == cur) — viền xanh, chấm xanh */
          .step.active .dot {
              border-color: #1D9E75;
              background: #fff;
              box-shadow: 0 0 0 4px rgba(29,158,117,0.15);
          }

          .step.active .dot-inner {
              background: #1D9E75;
          }

          /* reached: đã đạt nhưng đang xem lại (cur < i <= maxStep) — viền xanh, chấm ĐỎ */
          .step.reached .dot {
              border-color: #1D9E75;
              background: #fff;
          }

          .step.reached .dot-inner {
              background: #E24B4A;
          }

          .step-label {
              font-size: 12px;
              color: #888;
              text-align: center;
              max-width: 80px;
              line-height: 1.4;
          }

          .step.done .step-label,
          .step.active .step-label {
              color: #0F6E56;
              font-weight: 500;
          }

          .step.reached .step-label {
              color: #A32D2D;
              font-weight: 500;
          }

          /*.btn-group {
              display: flex;
              justify-content: center;
              gap: 2px;*/
              /*margin-top: 2rem;*/
          /*}

          button {
              padding: 8px 20px;
              border-radius: 8px;
              border: 1px solid #ccc;
              background: #fff;
              font-size: 14px;
              cursor: pointer;
              transition: background 0.15s;
          }

              button:hover:not(:disabled) {
                  background: #f0f0f0;
              }

              button:disabled {
                  opacity: 0.4;
                  cursor: default;
              }*/

          /* Debug panel — dùng để kiểm soát logic, có thể xoá khi production */
          /*.debug {
              margin-top: 1.5rem;
              padding: 0.75rem 1rem;
              background: #f9f9f9;
              border: 1px dashed #ddd;
              border-radius: 8px;
              font-size: 12px;
              color: #555;
              line-height: 1.8;
          }

              .debug span {
                  font-weight: 600;
                  color: #222;
              }*/
      </style>


      <%--//Dropdown language and logout--%>
      <style>
          /* Bottom controls container */
          .bottom-controls {
              width: 100%;
              max-width: 420px;
              display: flex;
              justify-content: space-between; /* Trái-phải */
              align-items: center;
              gap: 15px;
          }

          /* Language selector bên trái */
          .language-selector-bottom {
              display: flex;
              justify-content: flex-start;
          }

              .language-selector-bottom select {
                  width: auto;
                  min-width: 150px;
                  padding: 8px 15px;
                  font-size: 1rem;
                  border: 1px solid #ddd;
                  border-radius: 8px;
                  background: white;
                  cursor: pointer;
                  box-shadow: 0 2px 6px rgba(0, 0, 0, 0.08);
                  transition: all 0.2s ease;
              }

          /* Info section bên phải */
          .info-section-right {
              display: flex;
              align-items: center;
              gap: 6px;
              color: #666;
              font-size: 0.95rem;
              cursor: pointer;
              transition: color 0.2s ease;
          }

              .info-section-right:hover {
                  color: #0d6efd;
              }

          .info-icon {
              font-size: 1.2rem;
          }

          .info-text {
              font-weight: 500;
              white-space: nowrap;
          }

          /* Mobile adjustments */
          @media (max-width: 768px) {
              .bottom-controls {
                  max-width: 100%;
                  gap: 10px;
              }

              .language-selector-bottom select {
                  font-size: 1.05rem;
                  padding: 10px 16px;
                  min-width: 130px;
              }

              .info-section-right {
                  font-size: 1rem;
              }

              .info-icon {
                  font-size: 1.3rem;
              }
          }

          /* Very small screens - stack vertically */
          @media (max-width: 400px) {
              .bottom-controls {
                  flex-direction: column;
                  align-items: stretch;
              }

              .language-selector-bottom,
              .info-section-right {
                  justify-content: center;
              }
          }
      </style>


      <%--preview image--%>
      <style>
          .preview-wrap {
              width: 100%;
              min-height: 220px;
              max-height: 320px;
              border: 1px dashed #ddd;
              border-radius: 8px;
              background: #fafafa;
              display: flex;
              align-items: center;
              justify-content: center;
              overflow: hidden;
              padding: 10px;
              box-sizing: border-box;
          }

          #previewImage {
              display: none;
              max-width: 100%;
              max-height: 300px;
              width: auto;
              height: auto;
              object-fit: contain;
              border-radius: 8px;
              border: 1px solid #ddd;
          }
      </style>




  </head>
  <body class="booking-info-page">
    <form id="form1" runat="server" enctype="multipart/form-data">
      <div class="container-fluid h-100 d-flex flex-column p-0">
        <article class="wrapper">
          <div class="wrap-right">
            <div class="card cards card-inner">
              <div class="card-body p-3">
                <div class="container-fluid h-100 d-flex flex-column p-0">

                  <%-- content--%>
                  <div class="center-stage">
                    <div class="booking-card">

                      <!-- Header -->
                      <div class="booking-header">
                        <div class="brand-row">
                          <img
                            src="images/ceasar.png"
                            alt="QUICKIN"
                            style="height: 46px"
                            onerror="this.style.display = 'none'"
                          />
                          <div style="margin-left: auto"></div>
                        </div>

                          <!-- Process line -->
                          <div class="card1">
                              <div class="stepper" id="stepper">
                                  <div class="stepper-track-bg" id="trackBg"></div>
                                  <div class="stepper-track-fill" id="trackFill"></div>

                                  <!-- Label of point -->
                                  <div class="step" data-index="0">
                                      <div class="dot">
                                          <div class="dot-inner"></div>
                                      </div>
                                      <span class="step-label"></span></div>
                                  <div class="step" data-index="1">
                                      <div class="dot">
                                          <div class="dot-inner"></div>
                                      </div>
                                      <span class="step-label"></span></div>
                                  <div class="step" data-index="2">
                                      <div class="dot">
                                          <div class="dot-inner"></div>
                                      </div>
                                      <span class="step-label"></span></div>
                                  <div class="step" data-index="3">
                                      <div class="dot">
                                          <div class="dot-inner"></div>
                                      </div>
                                      <span class="step-label"></span></div>

                              </div>

                          </div>

                       </div>

                      <div class="d-flex align-items-center justify-content-center text-center" style="height: 40px; background-color: lightgray">
                        <h6 class="fw-bold mb-0" data-i18n="detail">
                          詳細資訊
                        </h6>
                      </div>

                      <!-- Detail -->
                      <div class="detail">

                        <!-- Delivery ID -->
                        <div class="rowline">
                            <div class="label">
                                <span data-i18n="deliveryno">預約編號</span>
                            </div>
                            <div class="value">
                                <span
                                    class="text-primary-link"
                                    id="bk_code"
                                    runat="server">20251013002</span>
                            </div>
                        </div>

                        <!-- Company name -->
                        <div class="rowline">
                          <div class="label">
                            <span class="icon">🏢</span>
                            <span data-i18n="companyName">公司名稱</span>
                          </div>
                          <div
                            class="value"
                            id="bk_companyName"
                            runat="server"
                          ></div>
                        </div>

                        <!-- Driver name -->
                        <div class="rowline">
                          <div class="label">
                            <span class="icon">👤</span>
                            <span data-i18n="driverName">客戶名稱</span>
                          </div>
                          <div
                            class="value"
                            id="bk_driverName"
                            runat="server"
                          ></div>
                        </div>

                        <!-- Driver ID -->
                        <div class="rowline">
                          <div class="label">
                            <span class="icon">🪪</span>
                            <span data-i18n="driverID">預約日期</span>
                          </div>
                          <div class="value" id="bk_driverID" runat="server">
                            2025/10/16
                          </div>
                        </div>

                        <!-- Driver Phone -->
                        <div class="rowline">
                          <div class="label">
                            <span class="icon">📞</span>
                            <span data-i18n="driverPhone">預約時間</span>
                          </div>
                          <div class="value" id="bk_driverPhone" runat="server">
                            15:00-17:00
                          </div>
                        </div>

                        <!-- Date -->
                        <div class="rowline">
                            <div class="label">
                                <span class="icon">🗓</span>
                                <span data-i18n="date">預約時間</span>
                            </div>
                            <div class="value" id="bk_date" runat="server">
                                15:00-17:00
                            </div>
                        </div>

                        <!-- Others join -->
                        <div class="rowline">
                          <div class="label">
                            <span class="icon">👥</span>
                            <span data-i18n="otherPerson">參與人員</span>
                          </div>
                          <div class="value">
                            <span id="bk_otherPerson" runat="server"></span>
                          </div>
                        </div>

                        <!-- Vehicle number -->
                        <div class="rowline">
                          <div class="label">
                            <span class="icon">🚙</span>
                            <span data-i18n="vehicleNumber">車牌號碼</span>
                          </div>
                          <div class="value">
                            <span id="bk_vehicleNumber" runat="server"></span>
                          </div>
                        </div>

                        <!-- Goods -->
                        <div class="rowline">
                            <div class="label">
                                <span class="icon">📦</span>
                                <span data-i18n="goods">預約時間</span>
                            </div>
                            <div class="value" id="bk_goods" runat="server">
                                15:00-17:00
                            </div>
                        </div>

                        <!-- Store image -->
                        <div class="rowline" id="receipt_image" runat="server">
                            <div class="label">
                                <span class="icon">📷</span>
                                <span data-i18n="receipt_image">Receipt</span>
                            </div>
                            <div class="value" >
                                <span id="bk_receipt_image" runat="server"></span>
                                <%--<span id="iconmodal" data-bs-toggle="modal" data-bs-target="#myModal" style="cursor: pointer;">✏</span>--%>
                                <span id="iconmodal" style="cursor: pointer;">✏</span>
                            </div>

                        </div>


                      </div>

                      <!-- Big check + confirm -->
                      <div class="bigcheck">
                        <!-- inline SVG check -->
                        <svg
                          width="100"
                          height="100"
                          viewBox="0 0 100 100"
                          aria-hidden="true"
                        >
                          <circle cx="50" cy="50" r="45" fill="#35b558" />
                          <path
                            d="M28 52 L44 66 L72 36"
                            fill="none"
                            stroke="#fff"
                            stroke-width="8"
                            stroke-linecap="round"
                            stroke-linejoin="round"
                          />
                        </svg>
                      </div>

                      <!-- Success text -->
                      <div class="confirm-title" data-i18n="txtsuccess">
                        確認已到達
                      </div>

                      <!-- Time in / time out -->
                      <div class="confirm-sub" id="bk_confirm_range">
                        <span data-i18n="timein">In: </span>
                        <span id="bk_timein" runat="server"></span>|

                          <span data-i18n="timereceived">Received: </span>
                          <span id="bk_timereceived" runat="server"></span>|

                        <span data-i18n="timeout">Out: </span>
                        <span id="bk_timeout" runat="server"></span>
                      </div>

                      <!-- Button save -->
                      <div class="confirm-sub">
                          <%--<button type="button" class="btnSave">submit</button>--%>
                          <asp:Button ID="btnSubmit" CssClass="btnSave" runat="server"
                              ClientIDMode="Static"
                              Text="儲存" UseSubmitBehavior="false"
                              OnClick="btnSubmit_Click" />
                      </div>


                      <!-- Footer -->
                      <div class="footer">
                        <div class="rowline">
                          <div class="label" style="text-align: right">
                            <i>Designed by
                              <a
                                href="https://www.quickin.com.tw/"
                                aria-label="Quickin website"
                                >Quickin</a
                              ></i>
                          </div>
                        </div>
                      </div>
                    </div>

                    <!-- DROPDOWN language AND Exit -->
                    <div class="bottom-controls">
                      <!-- Dropdown change language -->
                      <div class="language-selector-bottom">
                        <select id="languageSelect" class="form-control">
                          <option value="zh" selected>中文</option>
                          <option value="en">English</option>
                          <option value="vi">Tiếng Việt</option>
                        </select>
                      </div>

                      <!-- Icon + Text  -->
                        <a href="#" class="info-section-right" onclick='back()'>
                            <span class="info-icon"><i class="fa fa-right-from-bracket"></i></span>
                            <span class="info-text" data-i18n="logout">登出</span>
                        </a>
                    </div>


                  </div>
                </div>
              </div>
            </div>
          </div>
        </article>
      </div>


        <!-- Modal preview image -->
        <div class="modal fade" id="myModal" tabindex="-1" aria-labelledby="modalLabel" aria-hidden="true">
            <div class="modal-dialog modal-dialog-centered">
                <div class="modal-content">
                    <div class="modal-header">
                        <label class="modal-title" id="modalLabel" data-i18n="previewimg">Preview image</label>
                        <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close"></button>
                    </div>

                    <div class="modal-body">
                        <!-- Nút mở camera -->
                        <button type="button" class="btn btn-info w-100 mb-3" id="btnOpenCamera">
                            <span data-i18n="opencamera">Open camera</span>
                        </button>

                        <!-- Input file ẩn -->
                        <input type="file"
                            id="updbutton"
                            name="updbutton"
                            accept="image/*"
                            capture="environment"
                            style="display: none;" />

                        <!-- Vùng preview -->
                        <div class="text-center">
                            <div class="preview-wrap">
                                <img id="previewImage" src="" alt="Preview" />
                                <div id="previewEmpty" style="color: #888;"></div>
                            </div>
                        </div>
                    </div>

                    <div class="modal-footer">
                        <button id="btnsave" type="button" class="btn btn-primary" data-i18n="saveimg">Save</button>
                    </div>
                </div>
            </div>
        </div>


      <%-- Biến này dùng để nhận hidStatus từ backend --%>
      <asp:HiddenField ID="hidStatus" runat="server" ClientIDMode="Static" />

      <%-- Biến này dùng để lưu receipt image sau khi chọn để gửi server --%>
      <asp:HiddenField ID="hidReceiptImage" runat="server" ClientIDMode="Static" />


    </form>

    <uc1:WUC_BottomJs runat="server" ID="WUC_BottomJs" />


      <%-- Back to main page --%>
      <script>
          function back() {
              let appendStr = '<%= ConfigurationManager.AppSettings["appendStr"] %>';
              appendStr = appendStr.startsWith("/") ? appendStr : "/" + appendStr;
              const baseUrl = window.location.origin; // "https://example.com"
              window.location.href = baseUrl + appendStr + 'Notify_mobile.aspx'; // redirect đến đích
              //alert("đã nhấn");
          }
      </script>

      <!-- Bootstrap JS -->
      <script src="https://cdn.jsdelivr.net/npm/bootstrap@5.3.0/dist/js/bootstrap.bundle.min.js"></script>

  </body>
</html>

<%-- CHANGE language --%>
<script>
    function getCookie(name) {
        var match = document.cookie.match(new RegExp("(^| )" + name + "=([^;]+)"));
        if (match) return match[2];
        return null;
    }

    function updateContent() {
        $("[data-i18n]").localize();
        $("#btnSubmit").val(i18next.t("btnSubmit")); // áp dụng JSON giữ nguyên asp:Button
        renderStepLabels();
        update();
    }

    var savedLang = getCookie("lang") || "en";

    i18next.use(i18nextHttpBackend).init(
        {
            lng: savedLang,
            debug: true,
            fallbackLng: "en",
            backend: {
                loadPath: "locales/{{lng}}/DS_info.json"
            }
        },
        function (err, t) {
            jqueryI18next.init(i18next, $);

            // đồng bộ dropdown theo ngôn ngữ thật đang dùng
            $("#languageSelect").val(i18next.language);

            updateContent();
            uwRender();
        }
    );

    $("#languageSelect").on("change", function () {
        var selectedLang = $(this).val();

        i18next.changeLanguage(selectedLang, function () {
            document.cookie =
                "lang=" + selectedLang + "; path=/; max-age=" + 60 * 60 * 24 * 30;

            updateContent();
            uwRender();
        });
    });
</script>


<%-- Process line --%>
<script>
    // ─── STATE ───────────────────────────────────────────────
    let cur = 0;      // bước đang xem hiện tại
    let maxStep = 0;  // bước xa nhất đã đạt — CHỈ TĂNG, không bao giờ giảm


    function getStepLabels() {
        return [
            i18next.t("aa"),
            i18next.t("bb"),
            i18next.t("cc"),
            i18next.t("dd")
        ];
    }

    function renderStepLabels() {
        const steps = document.querySelectorAll('.step');
        const labels = getStepLabels();

        steps.forEach((step, i) => {
            const label = step.querySelector('.step-label');
            if (label) {
                label.textContent = labels[i] || '';
            }
        });
    }
    

    // ─── UPDATE UI ───────────────────────────────────────────
    function update() {
        const steps = Array.from(document.querySelectorAll('.step'));
        const total = steps.length - 1;
        const stepper = document.getElementById('stepper');

        // Gán class trạng thái cho từng bước
        steps.forEach((s, i) => {
            s.classList.remove('done', 'active', 'reached');
            if (i < cur) s.classList.add('done');     // đã đi qua
            else if (i === cur) s.classList.add('active');   // đang xem
            else if (i <= maxStep) s.classList.add('reached'); // đã đạt, đang nhìn lại
            // còn lại: chưa tới — không class
        });

        // Đo tâm các chấm
        const stepperLeft = stepper.getBoundingClientRect().left;
        const dotCenters = steps.map(s => {
            const r = s.querySelector('.dot').getBoundingClientRect();
            return r.left - stepperLeft + r.width / 2;
        });

        const trackStart = dotCenters[0];
        const trackEnd = dotCenters[total];

        // Gray track toàn bộ
        const bg = document.getElementById('trackBg');
        bg.style.left = trackStart + 'px';
        bg.style.width = (trackEnd - trackStart) + 'px';

        // Green fill — luôn kéo đến maxStep
        const fill = document.getElementById('trackFill');
        fill.style.left = trackStart + 'px';
        fill.style.width = (maxStep === 0 ? 0 : dotCenters[maxStep] - trackStart) + 'px';

        //document.getElementById('prev').disabled = cur === 0;
        //document.getElementById('next').disabled = cur === total;

        // Cập nhật debug panel
        //updateDebug();
    }

    function setStep(stepIndex) {
        const labels = getStepLabels();
        const step = Math.max(0, Math.min(labels.length - 1, Number(stepIndex) || 0));
        cur = step;
        maxStep = step;
        update();
    }

    // Gán status thật từ backend
    function getStepFromStatus(status) {
        const s = parseInt(status, 10);

        switch (s) {
            case 0: return 0; // check 1
            case 1: return 1; // check 2
            case 2: return 2; // check 3
            case 3: return 3; // check 4
            default: return 0;
        }
    }

    // ─── DEBUG / LOGIC PANEL ────────────────────────────────
    // Dùng getState() trong code của bạn để lấy state hiện tại
    function getState() {
        const labels = getStepLabels();

        return {
            currentStep: cur,
            currentLabel: labels[cur],
            maxReachedStep: maxStep,
            maxReachedLabel: labels[maxStep],
            isViewingPast: cur < maxStep,
            isAtLatest: cur === maxStep,
            isCompleted: maxStep === labels.length - 1,
            stepStatuses: labels.map((label, i) => ({
                index: i,
                label,
                status: i < cur ? 'done' : i === cur ? 'active' : i <= maxStep ? 'reached' : 'pending'
            }))
        };
    }


    window.addEventListener('load', function () {

        renderStepLabels();

        const status = document.getElementById('hidStatus').value;
        const step = getStepFromStatus(status);
        setStep(step);
    });
    window.addEventListener('resize', update);


    // bật đoạn này nếu cho phép user click các step trước đó

    //document.querySelectorAll('.step').forEach(step => {
    //    step.addEventListener('click', function () {
    //        const index = parseInt(this.dataset.index);

    //        // chặn click vào bước chưa đạt tới
    //        if (index > maxStep) return;

    //        cur = index;
    //        update();
    //    });
    //});


</script>


<%-- Update receipt image --%>
<script>
    document.addEventListener("DOMContentLoaded", function () {

        const icon = document.getElementById("iconmodal");
        const modalEl = document.getElementById("myModal");
        const btnOpenCamera = document.getElementById("btnOpenCamera");
        const fileInput = document.getElementById("updbutton");
        const previewImage = document.getElementById("previewImage");
        const previewEmpty = document.getElementById("previewEmpty");
        const btnSave = document.getElementById("btnsave");
        const receiptText = document.getElementById("bk_receipt_image");

        const status = document.getElementById("hidStatus").value;

        let selectedFile = null;
        let lastSavedFile = null;
        let lastPreviewData = null;

        function showPreview(base64) {
            previewImage.src = base64;
            previewImage.style.display = "block";
            previewEmpty.style.display = "none";
        }

        function showEmpty() {
            previewImage.src = "";
            previewImage.style.display = "none";
            previewEmpty.style.display = "block";
            previewEmpty.innerText = i18next.t("imagenull");
        }

        // ✔️ CONTROL theo status
        if (status == "0" || status == "1") {
            icon.style.display = "inline";
        } else {
            icon.style.display = "none";
            return; // ❗ stop toàn bộ logic phía dưới
        }

        // ✔️ Mở modal (chỉ khi status == 1)
        icon.addEventListener("click", function () {

            selectedFile = null;
            fileInput.value = "";

            if (lastPreviewData) {
                showPreview(lastPreviewData);
            } else {
                showEmpty();
            }

            const modal = bootstrap.Modal.getOrCreateInstance(modalEl);
            modal.show();
        });

        // mở camera
        btnOpenCamera.addEventListener("click", function () {
            fileInput.click();
        });

        // chọn ảnh
        fileInput.addEventListener("change", function () {

            if (!fileInput.files || fileInput.files.length === 0) return;

            selectedFile = fileInput.files[0];

            const reader = new FileReader();
            reader.onload = function (e) {
                showPreview(e.target.result);
            };
            reader.readAsDataURL(selectedFile);
        });

        // save
        btnSave.addEventListener("click", function () {

            if (selectedFile) {

                lastSavedFile = selectedFile;

                const reader = new FileReader();
                reader.onload = function (e) {
                    lastPreviewData = e.target.result;
                    showPreview(lastPreviewData);
                };
                reader.readAsDataURL(selectedFile);

                receiptText.innerText = selectedFile.name;
                document.getElementById("hidReceiptImage").value = selectedFile.name;
            }
            else {
                if (!lastSavedFile) {
                    //alert("Vui lòng chọn ảnh trước.");
                    alert(i18next.t("imgalert"));
                    return;
                }
            }

            const modal = bootstrap.Modal.getOrCreateInstance(modalEl);
            modal.hide();
        });

    });
</script>