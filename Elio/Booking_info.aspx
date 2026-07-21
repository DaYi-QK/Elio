<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Booking_info.aspx.cs" Inherits="Booking_info" %>

<%@ Register Src="~/WUC_Style.ascx" TagPrefix="uc1" TagName="WUC_Style" %>
<%@ Register Src="~/WUC_BottomJs.ascx" TagPrefix="uc1" TagName="WUC_BottomJs" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title>Ceasar - 預約申請</title>
    <uc1:WUC_Style runat="server" ID="WUC_Style" />

    <meta name="viewport" content="width=device-width, initial-scale=1.0">

    <!-- multi language -->
    <script src="https://unpkg.com/jquery@3.6.0/dist/jquery.min.js"></script>
    <script src="https://unpkg.com/i18next@21.6.14/i18next.min.js"></script>
    <script src="https://unpkg.com/jquery-i18next@1.2.1/dist/umd/jquery-i18next.min.js"></script>
    <script src="https://unpkg.com/i18next-http-backend@1.4.5/i18nextHttpBackend.min.js"></script>
    <!-- /multi language -->

    <script src="https://kit.fontawesome.com/9a5346670e.js" crossorigin="anonymous"></script>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.0/dist/css/bootstrap.min.css" rel="stylesheet">

    <%--css main page--%>
    <style>
        /* full center */
        /*.center-stage {
            min-height: calc(100vh - 40px);
            display: flex;
            align-items: center;
            justify-content: center;
            padding: 16px;
            background: #f7f7f7;
        }*/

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
            box-shadow: 0 10px 30px rgba(0,0,0,.08);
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
            padding: 22px 0 10px;
        }

        .confirm-title {
            text-align: center;
            font-weight: 800;
            font-size: 18px;
            margin-top: 6px;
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
                box-shadow: 0 2px 6px rgba(0,0,0,0.08);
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


    <%--css for modal update who go with--%>
    <style>
        /* ── Modal: who go with ── */
        .uw-overlay {
            position: fixed;
            inset: 0;
            background: rgba(0,0,0,0.45);
            display: flex;
            align-items: center;
            justify-content: center;
            padding: 24px;
            opacity: 0;
            pointer-events: none;
            transition: opacity 0.2s;
            z-index: 1060;
        }

            .uw-overlay.active {
                opacity: 1;
                pointer-events: all;
            }

        .uw-box {
            background: #fff;
            border-radius: 16px;
            border: 0.5px solid rgba(0,0,0,0.12);
            width: 100%;
            max-width: 480px;
            overflow: hidden;
            transform: translateY(8px);
            transition: transform 0.2s;
        }

        .uw-overlay.active .uw-box {
            transform: translateY(0);
        }

        .uw-head {
            display: flex;
            align-items: center;
            justify-content: space-between;
            padding: 20px 24px 16px;
        }

        .uw-title {
            font-size: 17px;
            font-weight: 500;
            color: #1a1a1a;
        }

        .uw-subtitle {
            font-size: 13px;
            color: #888;
            margin-top: 4px;
        }

        .uw-close {
            width: 32px;
            height: 32px;
            border-radius: 50%;
            border: 0.5px solid rgba(0,0,0,0.15);
            background: transparent;
            cursor: pointer;
            font-size: 18px;
            color: #888;
            display: flex;
            align-items: center;
            justify-content: center;
            flex-shrink: 0;
        }

            .uw-close:hover {
                background: #f5f5f5;
                color: #1a1a1a;
            }

        .uw-add {
            padding: 0 24px 16px;
            display: flex;
            gap: 10px;
        }

            .uw-add input {
                flex: 1;
                min-width: 0; /* thêm dòng này */
                height: 36px;
                padding: 0 12px;
                font-size: 16px; /* đổi từ 14px lên 16px */
                border: 0.5px solid rgba(0,0,0,0.2);
                border-radius: 8px;
                outline: none;
                color: #1a1a1a;
                background: #fff;
            }

                .uw-add input::placeholder {
                    color: #aaa;
                }

                .uw-add input:focus {
                    border-color: rgba(0,0,0,0.4);
                    box-shadow: 0 0 0 3px rgba(0,0,0,0.06);
                }

        .uw-add-btn {
            height: 36px;
            padding: 0 16px;
            font-size: 14px;
            /*background: #1a1a1a;*/
            background: #e9e9e9;
            color: #fff;
            border: none;
            border-radius: 8px;
            cursor: pointer;
            white-space: nowrap;
        }
        /*.uw-add-btn:hover { background: #333; }*/

        .uw-list {
            border-top: 0.5px solid rgba(0,0,0,0.08);
            max-height: 300px;
            overflow-y: auto;
        }

            .uw-list::-webkit-scrollbar {
                width: 4px;
            }

            .uw-list::-webkit-scrollbar-thumb {
                background: rgba(0,0,0,0.15);
                border-radius: 2px;
            }

        .uw-row {
            display: flex;
            align-items: center;
            gap: 12px;
            padding: 10px 24px;
            transition: background 0.15s;
        }

            .uw-row:hover {
                background: #f9f9f9;
            }

        .uw-avatar {
            width: 36px;
            height: 36px;
            border-radius: 50%;
            display: flex;
            align-items: center;
            justify-content: center;
            font-size: 13px;
            font-weight: 500;
            flex-shrink: 0;
        }

        .uw-name {
            font-size: 14px;
            color: #1a1a1a;
        }

        .uw-del {
            margin-left: auto;
            width: 28px;
            height: 28px;
            border-radius: 50%;
            border: 0.5px solid rgba(0,0,0,0.15);
            background: #fa5a5a;
            cursor: pointer;
            font-size: 14px;
            color: black;
            font-weight: bold;
            display: flex;
            align-items: center;
            justify-content: center;
            flex-shrink: 0;
        }

            .uw-del:hover {
                background: #fff0f0;
                color: #c0392b;
                border-color: #f5c6c6;
            }

        .uw-empty {
            padding: 24px;
            text-align: center;
            color: #aaa;
            font-size: 14px;
        }

        .uw-foot {
            padding: 16px 24px;
            border-top: 0.5px solid rgba(0,0,0,0.08);
            display: flex;
            justify-content: flex-end;
            gap: 8px;
        }

        .uw-btn-cancel {
            height: 36px;
            padding: 0 16px;
            font-size: 14px;
            background: transparent;
            color: #555;
            border: 0.5px solid rgba(0,0,0,0.2);
            border-radius: 8px;
            cursor: pointer;
        }

            .uw-btn-cancel:hover {
                background: #f5f5f5;
            }


        .uw-toast {
            position: fixed;
            bottom: 24px;
            left: 50%;
            transform: translateX(-50%) translateY(60px);
            background: #1a1a1a;
            color: #fff;
            padding: 8px 16px;
            border-radius: 8px;
            font-size: 13px;
            opacity: 0;
            transition: all 0.25s;
            pointer-events: none;
            white-space: nowrap;
            z-index: 1070;
        }

            .uw-toast.show {
                opacity: 1;
                transform: translateX(-50%) translateY(0);
            }
    </style>

</head>
<body class="booking-info-page">
    <form id="form1" runat="server">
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
                                                <img src="images/ceasar.png" alt="QUICKIN" style="height: 46px"
                                                    onerror="this.style.display='none'" />
                                                <div style="margin-left: auto;"></div>
                                            </div>

                                            <div style="margin-top: 8px;">
                                                <span data-i18n="bookingno">預約編號</span>
                                                <span class="text-primary-link" id="bk_code" runat="server">20251013002</span>
                                            </div>
                                            <div class="status">
                                                【<span data-i18n="status">狀態</span>：<span id="bk_status" runat="server">已確認</span>】
                                            </div>
                                        </div>

                                        <div class="d-flex align-items-center justify-content-center text-center" style="height: 40px; background-color: lightgray">
                                            <h6 class="fw-bold mb-0" data-i18n="detail">詳細資訊</h6>
                                        </div>


                                        <!-- Detail -->
                                        <div class="detail">
                                            
                                            <!-- Company name -->
                                            <div class="rowline">
                                                <div class="label"><span class="icon">🏢</span> <span data-i18n="company">公司名稱</span></div>
                                                <div class="value" id="bk_company" runat="server"></div>
                                            </div>

                                            <!-- Customer name -->
                                            <div class="rowline">
                                                <div class="label"><span class="icon">🛃</span> <span data-i18n="customer">客戶名稱</span></div>
                                                <div class="value" id="bk_customer" runat="server"></div>
                                            </div>

                                            <!-- Purpose -->
                                            <div class="rowline">
                                                <div class="label"><span class="icon">📍</span> <span data-i18n="purpose">拜訪目的</span></div>
                                                <div class="value" id="bk_purpose" runat="server">參觀</div>
                                            </div>

                                            <!-- Date -->
                                            <div class="rowline">
                                                <div class="label"><span class="icon">📆</span> <span data-i18n="date">預約日期</span></div>
                                                <div class="value" id="bk_date" runat="server">2025/10/16</div>
                                            </div>

                                            <!-- Time -->
                                            <div class="rowline">
                                                <div class="label"><span class="icon">⏱</span> <span data-i18n="time">預約時間</span></div>
                                                <div class="value" id="bk_time" runat="server">15:00-17:00</div>
                                            </div>

                                            <!-- Contact to -->
                                            <div class="rowline">
                                                <div class="label"><span class="icon">👤</span> <span data-i18n="meetpeople">拜訪對象</span></div>
                                                <div class="value" id="bk_targets" runat="server">eiptest(文管中心)、admin(品管課)</div>
                                            </div>

                                            <!-- Room -->
                                            <div class="rowline" id="divroom" runat="server">
                                                <div class="label"><span class="icon">🏢</span> <span data-i18n="room">會議室</span></div>
                                                <div class="value" id="bk_room" runat="server">3F - A室</div>
                                            </div>

                                            <%--<div class="rowline">
                                                <div class="label">
                                                    <span class="icon">👥</span> <span data-i18n="otherpeople">參與人員</span>
                                                    <span style="color: #c23a3a;" runat="server" id="bk_peopleCount">(2人)</span>
                                                </div>
                                                <div class="value" id="bk_people" runat="server">
                                                    王曉明、王大明
                                                </div>
                                            </div>--%>

                                            <!-- Others join -->
                                            <div class="rowline">
                                                <div class="label">
                                                    <span class="icon">👥</span> <span data-i18n="otherpeople">參與人員</span>
                                                    <%--<span style="color: #c23a3a;" runat="server" id="bk_peopleCount">(2人) ✏</span>--%>
                                                </div>
                                                <div class="value">
                                                    <span id="bk_peopleCount" runat="server"></span>
                                                    
                                                    <button type="button" onclick="uwOpenModal()" id="editpeople" runat="server"
                                                        style="background:none; border:none; padding:0; cursor:pointer; float:right;">
                                                        <i class="fa fa-user-pen"></i>
                                                    </button>

                                                </div>

                                                <!--  modal update Others join -->
                                                <div class="uw-overlay" id="uwOverlay" onclick="uwHandleOverlay(event)">
                                                    <div class="uw-box">
                                                        <div class="uw-head">
                                                            <div>
                                                                <p class="uw-title" data-i18n="otherpeople">Quản lý người dùng</p>
                                                                <p class="uw-subtitle" id="uwCount">0 người dùng</p>
                                                            </div>
                                                            <button type="button" class="uw-close" onclick="uwCloseModal()">×</button>
                                                        </div>
                                                        <div class="uw-add">
                                                            <input id="uwInput" type="text" data-i18n="[Placeholder]plh-otheruser" />
                                                            <button type="button" class="uw-add-btn" onclick="uwAddUser()">➕</button>
                                                        </div>
                                                        <div class="uw-list" id="uwList"></div>
                                                        <div class="uw-foot">
                                                            <button type="button" class="uw-btn-cancel" onclick="uwCloseModal()" data-i18n="btncancel">Huỷ</button>
                                                            <button type="button" class="btn btn-primary" onclick="uwSave()" data-i18n="btnsave">Lưu thay đổi</button>
                                                        </div>
                                                    </div>
                                                </div>

                                                <!--  Toast will show in below screen after add or delete -->
                                                <div class="uw-toast" id="uwToast"></div>

                                            </div>

                                            <!-- Vehicle number -->
                                            <div class="rowline">
                                                <div class="label">
                                                    <span class="icon">🚙</span> <span data-i18n="vehicleno">車牌號碼</span>
                                                </div>
                                                <div class="value">
                                                    <span id="bk_vehicleno" runat="server"></span>
                                                    <span id="iconmodal" data-bs-toggle="modal" data-bs-target="#myModal" style="cursor: pointer;">✏</span>
                                                </div>

                                                <!-- Modal edit vehicle number -->
                                                <div class="modal fade" id="myModal" tabindex="-1" aria-labelledby="modalLabel" aria-hidden="true">
                                                    <div class="modal-dialog modal-dialog-centered">
                                                        <div class="modal-content">
                                                            <div class="modal-header">
                                                                <label class="modal-title" data-i18n="upd-label">填寫正確的車牌號</label>
                                                                <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close"></button>
                                                            </div>
                                                            <div class="modal-body">
                                                                <input type="text" class="form-control" placeholder="輸入車號" data-i18n="[Placeholder]plh-vehiclenumber" id="newnumber" />
                                                            </div>
                                                            <div class="modal-footer">
                                                                <button id="updbutton" type="button" class="btn btn-primary" data-i18n="upd-button">申請</button>
                                                            </div>
                                                        </div>
                                                    </div>
                                                </div>

                                            </div>

                                        </div>

                                        <!-- Big check + confirm -->
                                        <div class="bigcheck">
                                            <!-- inline SVG check -->
                                            <svg width="100" height="100" viewBox="0 0 100 100" aria-hidden="true">
                                                <circle cx="50" cy="50" r="45" fill="#35b558" />
                                                <path d="M28 52 L44 66 L72 36" fill="none" stroke="#fff" stroke-width="8" stroke-linecap="round" stroke-linejoin="round" />
                                            </svg>
                                        </div>
                                        <div class="confirm-title" data-i18n="txtsuccess">確認已到達</div>
                                        <%--<div class="confirm-sub" id="bk_confirm_range">2025/10/16 15:00~17:00</div>--%>
                                        <div class="confirm-sub" id="bk_confirm_range">
                                            <span data-i18n="timein">In:    </span> <span id="bk_timein" runat="server"></span>|
                                            <span data-i18n="timeout">Out:  </span> <span id="bk_timeout" runat="server"></span>
                                        </div>


                                        <!-- Footer -->
                                        <div class="footer">
                                            <div class="rowline">
                                                <div class="label" style="text-align: right;">
                                                    <i>Designed by <a href="https://www.quickin.com.tw/" aria-label="Quickin website">Quickin</a></i>
                                                </div>
                                            </div>

                                        </div>

                                    </div>


                                    <!-- DROPDOWN AND LOGOUT -->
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
                                        <asp:LinkButton ID="btnLogout" runat="server"
                                            CssClass="info-section-right"
                                            OnClick="Logout_Click">
                                            <span class="info-icon"><i class="fa fa-right-from-bracket"></i></span>
                                            <span class="info-text" data-i18n="logout">登出</span>
                                        </asp:LinkButton>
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

    <!-- Bootstrap JS -->
    <script src="https://cdn.jsdelivr.net/npm/bootstrap@5.3.0/dist/js/bootstrap.bundle.min.js"></script>

</body>
</html>


<%-- LOAD language --%>
<script>
    function getCookie(name) {
        var match = document.cookie.match(new RegExp("(^| )" + name + "=([^;]+)"));
        if (match) return match[2];
        return null;
    }

    var savedLang = getCookie("lang") || "en"; // default: en

    i18next.use(i18nextHttpBackend).init(
        {
            lng: savedLang,
            debug: true,
            fallbackLng: "en",
            backend: {
                loadPath: "locales/{{lng}}/Booking_info.json",
            },
        },
        function (err, t) {
            jqueryI18next.init(i18next, $);
            console.log("i18next current lang:", i18next.language); // ✅ Đặt ở đây
            updateContent(); // dịch toàn trang + cập nhật label
            uwRender();
        }
    );

    function updateContent() {
        $("[data-i18n]").localize();
        //$("#btnSubmit").val(i18next.t("save")); // áp dụng JSON giữ nguyên asp:Button
    }
</script>


<%-- CHANGE language --%>
<script>
    i18next.use(i18nextHttpBackend).init(
        {
            lng: $("#languageSelect").val(),
            debug: true,
            fallbackLng: "en", // nếu không tìm thấy thì dùng en
            backend: {
                //resources
                loadPath: "locales/{{lng}}/Booking_info.json", // đường dẫn file
            },
        },
        function (err, t) {
            jqueryI18next.init(i18next, $);
            updateContent();
            var initialLang = $("#languageSelect").val();
            document.cookie =
                "lang=" + initialLang + "; path=/; max-age=" + 60 * 60 * 24 * 30;
        }
    );

    function updateContent() {
        $("[data-i18n]").localize();
        //updateLanguageLabel();
    }

    $("#languageSelect").on("change", function () {
        //i18next.changeLanguage($(this).val(), updateContent);
        var selectedLang = $(this).val();
        i18next.changeLanguage(selectedLang, updateContent);

        // 🔹 Lưu ngôn ngữ vào cookie, ví dụ tồn tại 30 ngày
        document.cookie =
            "lang=" + selectedLang + "; path=/; max-age=" + 60 * 60 * 24 * 30;
    });

    $('#myModal').on('show.bs.modal', function () {
        $(this).localize();
    });
</script>


<%--handle modal other user--%>
<script>

    document.addEventListener("DOMContentLoaded", function () {
        getOtherUser();

        // get status of booking
        const status = document.getElementById("bk_status").dataset.status;
        const icongowith = document.getElementById("editpeople"); // edit who go with


        // Hide 2 icon if status not = 3 (arrived)
        if (status !== "3") {
            icongowith.style.display = "none";
        }

    });

    // get current user from DB
    function getOtherUser() {

        const bookid = document.getElementById("bk_code").textContent.trim();
        //alert(bookid);

        $.ajax({
            url: 'Booking_info.aspx/OtherUser',
            method: 'POST',
            contentType: 'application/json; charset=utf-8',
            dataType: 'json',
            data: JSON.stringify({ bookingCode: bookid }),
            success: function (response) {
                var res = response.d;
                if (res.success) {
                    uwUsers = res.data.map(item => ({
                        id: parseInt(item.id),
                        name: item.name
                    }));
                    uwRender();
                } else {
                    console.error(res.message);
                }
            },
            error: function (xhr) {
                console.error('Lỗi:', xhr.responseText);
            }
        });
    }

    // variable color of circle name
    const UW_COLORS = [
        { bg: '#E6F1FB', text: '#0C447C' },
        { bg: '#E1F5EE', text: '#085041' },
        { bg: '#EEEDFE', text: '#3C3489' },
        { bg: '#FAEEDA', text: '#633806' },
        { bg: '#FBEAF0', text: '#72243E' },
    ];

    // next id
    let uwNextId = Date.now();

    // array user
    let uwUsers = [];

    function uwInitials(name) {
        const p = name.trim().split(' ');
        return p.length === 1 ? p[0][0].toUpperCase() : (p[0][0] + p[p.length - 1][0]).toUpperCase();
    }
    function uwColorFor(id) { return UW_COLORS[id % UW_COLORS.length]; }

    // Show toast after add or delete
    function uwShowToast(msg) {
        const t = document.getElementById('uwToast');
        t.textContent = msg;
        t.classList.add('show');
        setTimeout(() => t.classList.remove('show'), 1800);
    }

    // render ui
    function uwRender() {
        const list = document.getElementById('uwList');
        const count = document.getElementById('uwCount');
        count.textContent = `${uwUsers.length} ` + i18next.t("user");

        const bk_people = document.getElementById('bk_peopleCount');
        bk_people.textContent = `(${uwUsers.length})`;

        if (!uwUsers.length) {
            //list.innerHTML = '<div class="uw-empty">Chưa có người dùng nào</div>';
            list.innerHTML = '<div class="uw-empty">' + i18next.t("nouser") + '</div>';
            return;
        }
        list.innerHTML = uwUsers.map(u => {
            const c = uwColorFor(u.id);
            return `<div class="uw-row">
            <div class="uw-avatar" style="background:${c.bg};color:${c.text};">${uwInitials(u.name)}</div>
            <span class="uw-name">${u.name}</span>
            <button type="button" class="uw-del" onclick="uwDelete(${u.id})">×</button>
        </div>`;
        }).join('');
    }

    // handle delete user
    function uwDelete(id) {
        uwUsers = uwUsers.filter(u => u.id !== id);
        uwRender();
        //uwShowToast('Đã xoá người dùng');
        uwShowToast(i18next.t("deleted"));

    }

    // handle add user
    function uwAddUser() {
        const input = document.getElementById('uwInput');
        const name = input.value.trim();
        if (!name) return;
        uwUsers.push({ id: uwNextId++, name });
        input.value = '';
        uwRender();
        //uwShowToast('Đã thêm người dùng');
        uwShowToast(i18next.t("added"));

    }


    // handle for button save in modal
    function uwSave() {

        const bookid = document.getElementById("bk_code").textContent.trim();
        const userNames = uwUsers.map(u => u.name); // chỉ lấy name

        const bk_people = document.getElementById('bk_peopleCount');

        $.ajax({
            url: 'Booking_info.aspx/SaveOtherUsers',
            method: 'POST',
            contentType: 'application/json; charset=utf-8',
            dataType: 'json',
            data: JSON.stringify({ bookingCode: bookid, userNames: userNames }),
            success: function (response) {
                var res = response.d;
                if (res.success) {
                    uwShowToast(i18next.t("saved"));
                    uwCloseModal();
                    bk_people.textContent = `(${uwUsers.length})`;
                } else {
                    uwShowToast(res.message);
                }
            },
            error: function (xhr) {
                console.error('Lỗi:', xhr.responseText);
            }
        });

        //uwShowToast('Đã lưu thay đổi');
        //uwShowToast(i18next.t("saved"));
        //uwCloseModal();
    }

    // show modal
    function uwOpenModal() {
        document.getElementById('uwOverlay').classList.add('active');
        getOtherUser(); // load data mỗi lần mở
    }

    // close modal
    function uwCloseModal() {
        document.getElementById('uwOverlay').classList.remove('active');
        //document.body.style.overflow = '';      // ✅ restore scroll
        //document.body.style.paddingRight = '';  // ✅ restore padding Bootstrap đã thêm
        // Chỉ restore nếu Bootstrap modal không đang mở
        const bsModal = document.getElementById("myModal");
        if (!bsModal.classList.contains('show')) {
            document.body.style.overflow = '';
            document.body.style.paddingRight = '';
        }
    }
    function uwHandleOverlay(e) {
        if (e.target === document.getElementById('uwOverlay')) uwCloseModal();
    }

    // event when enter after fill username
    document.getElementById('uwInput').addEventListener('keydown', e => {
        if (e.key === 'Enter') uwAddUser();
    });

    // call render ui
    uwRender();

    // render will apply when language change
    i18next.on('languageChanged', function () {
        uwRender();
    });
</script>



<%-- Update vehicle number --%>
<script>
    document.addEventListener("DOMContentLoaded", function () {


        const updbtn = document.getElementById("updbutton");

        //const bookid = document.getElementById("bk_code").value;
        //const newnumber = document.getElementById("newnumber").value;
        //const updnumber = document.getElementById("bk_vehicleno").value;

        // get status of booking
        const status = document.getElementById("bk_status").dataset.status;
        const icon = document.getElementById("iconmodal");        // edit vehical number


        // Hide 2 icon if status not = 3 (arrived)
        if (status !== "3") {
            icon.style.display = "none";
        }


        // handle for event update vehical number
        updbtn.addEventListener("click", function () {

            // 1️⃣ LẤY BOOKING CODE (span → textContent)
            const bookid = document.getElementById("bk_code").textContent.trim();

            // 2️⃣ LẤY BIỂN SỐ TỪ INPUT (lấy lúc click)
            const newnumber = document.getElementById("newnumber").value.trim();

            if (newnumber === "") {
                alert("請輸入車牌號碼");
                return;
            }

            // 3️⃣ CALL WEBMETHOD
            $.ajax({
                type: "POST",
                url: "Booking_info.aspx/UpdateVehicleNumber",
                data: JSON.stringify({
                    bookingCode: bookid,
                    number: newnumber
                }),
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (res) {

                    if (res.d && res.d !== "") {
                        // 4️⃣ UPDATE VIEW (span → textContent)
                        document.getElementById("bk_vehicleno").textContent = res.d;

                        // 5️⃣ ĐÓNG MODAL
                        const modalEl = document.getElementById("myModal");
                        const modal = bootstrap.Modal.getInstance(modalEl);
                        modal.hide();

                        // Lắng nghe khi Bootstrap đã đóng modal hoàn toàn
                        modalEl.addEventListener('hidden.bs.modal', function () {
                            document.body.classList.remove('modal-open');
                            document.querySelectorAll('.modal-backdrop').forEach(b => b.remove());
                            document.body.style.overflow = '';
                            document.body.style.paddingRight = '';
                        }, { once: true });

                        //setTimeout(function () {
                        //    document.body.classList.remove('modal-open');
                        //    const backdrops = document.querySelectorAll('.modal-backdrop');
                        //    backdrops.forEach(b => b.remove());
                        //    document.body.style.overflow = '';      // ✅ restore scroll
                        //    document.body.style.paddingRight = '';  // ✅ restore padding Bootstrap đã thêm
                        //}, 200);

                    } else {
                        alert("更新失敗，請稍後再試");
                    }
                },
                error: function (err) {
                    console.error(err);
                    alert("系統錯誤，請稍後再試");
                }
            });


            

        });
    });
</script>