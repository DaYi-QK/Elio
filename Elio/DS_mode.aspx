<%@ Page Language="C#" AutoEventWireup="true"
    CodeFile="DS_mode.aspx.cs" Inherits="DS_mode" %>
<%--Async="true" --%>
<%@ Register
    Src="~/WUC_Style.ascx" TagPrefix="uc1" TagName="WUC_Style" %>
<%@ Register
    Src="~/WUC_BottomJs.ascx" TagPrefix="uc1" TagName="WUC_BottomJs" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />

    <!-- Thêm dòng này để ui đúng mode mobile -->
    <meta name="viewport" content="width=device-width, initial-scale=1, viewport-fit=cover" />
    <title>Caesar - 預約申請</title>
      
    <link id="favicon_link" rel="icon" type="image/x-icon" runat="server" />

    <link rel="stylesheet" href="https://cdn.jsdelivr.net/npm/flatpickr/dist/flatpickr.min.css" />
    <script src="https://cdn.jsdelivr.net/npm/flatpickr"></script>

    <uc1:WUC_Style runat="server" ID="WUC_Style" />

    <!-- multi language -->
    <script src="https://unpkg.com/jquery@3.6.0/dist/jquery.min.js"></script>
    <script src="https://unpkg.com/i18next@21.6.14/i18next.min.js"></script>
    <script src="https://unpkg.com/jquery-i18next@1.2.1/dist/umd/jquery-i18next.min.js"></script>
    <script src="https://unpkg.com/i18next-http-backend@1.4.5/i18nextHttpBackend.min.js"></script>
    <!-- /multi language -->

    <!-- Css page -->
    <style>
        html,
        body,
        form {
            height: 100%;
        }

        .container-fluid.h-100 {
            height: 100% !important;
        }

        .wrapper,
        .wrap-right,
        .card.cards.card-inner {
            height: 100%;
        }

        .cards.card-inner .card-body {
            display: flex;
            flex-direction: column;
            height: 100%;
            min-height: 0;
        }

            .cards.card-inner .card-body > .container-fluid {
                display: flex;
                flex-direction: column;
                flex: 1 1 auto;
                min-height: 0;
            }

        .form-row {
            display: flex;
            align-items: center;
            gap: 0.75rem;
            margin-bottom: 0.75rem;
            flex-wrap: wrap;
        }

        .form-label {
            white-space: nowrap;
            min-width: max-content;
        }

        .w-240 {
            width: 240px;
        }

        .w-200 {
            width: 200px;
        }

        .w-160 {
            width: 160px;
        }

        .w-120 {
            width: 120px;
        }

        .btn-icon {
            display: inline-flex;
            align-items: center;
            justify-content: center;
            width: 36px;
            height: 36px;
            border: 1px solid rgba(0, 0, 0, 0.2);
            border-radius: 0.375rem;
            background: #fff;
            line-height: 1;
        }

        .action-bar {
            display: flex;
            gap: 0.5rem;
            margin-left: auto;
        }

        .action-zalo {
            display: flex;
            gap: 0.5rem;
            margin-right: auto;
        } 

        .btnzalo {
            height: 50px;
        }

        /*zalo icon*/
        .icon-zalo {
            width: 22px;
            height: 22px;
            object-fit: contain;
            border-radius: 4px;
        }


        .btn-blue,
        .btn-red {
            display: inline-flex;
            align-items: center;
            justify-content: center;
            padding: 0.45rem 1rem;
            font-weight: 700;
            border-radius: 0.375rem;
            border: 1px solid transparent;
            color: #000;
        }

        .btn-blue {
            background: rgba(13, 110, 253, 0.5);
            border-color: rgba(13, 110, 253, 0.7);
        }

        .btn-red {
            background: rgba(220, 53, 69, 0.5);
            border-color: rgba(220, 53, 69, 0.7);
        }

        .btn-blue:hover {
            background: rgba(13, 110, 253, 0.7);
        }

        .btn-red:hover {
            background: rgba(220, 53, 69, 0.7);
        }

        .block-title {
            font-weight: 700;
            margin: 1rem 0 0.5rem;
        }

        .input-group.w-240 {
            width: 240px;
        }

        .input-group .form-control {
            border-top-right-radius: 0;
            border-bottom-right-radius: 0;
        }

        .input-group .btn {
            border-top-left-radius: 0;
            border-bottom-left-radius: 0;
            border-left: 0;
        }

        @media (max-width: 900px) {
            .w-240,
            .w-200,
            .w-160,
            .w-120 {
                width: 100%;
            }

            .form-row {
                align-items: flex-start;
            }

            .action-bar {
                width: 100%;
                justify-content: flex-end;
            }

            .action-zalo {
    width: 100%;
    justify-content: flex-start;
}
        }

        .indam {
            font-weight: bold;
        }

/* Reset bootstrap */
/*.form-check-input {
    background-image: none !important;
}*/

/* Cancel */
.form-check-input.chk-cancel:checked {
    background-color: #dc3545 !important;
    border-color: #dc3545 !important;
    accent-color: #dc3545;
}

/* Done */
.form-check-input.chk-done:checked {
    background-color: #0d6efd !important;
    border-color: #0d6efd !important;
    accent-color: #0d6efd;
}

.lbfooter
{
    font-size:10pt;
    float:right;
}

.lbfooter i {
    float:right;
}

.lbfooter a {
    color: blue;
}



/* ===== FIX: Date & Time inputs - mobile + PC ===== */
/* ===== FIX: Date & Time inputs - mobile + PC ===== */
input[type="date"],
input[type="time"] {
    min-height: 38px;
    line-height: 1.2;
    background-color: #fff;
    pointer-events: auto;
    touch-action: manipulation;
}

/* KHÔNG ép appearance none cho iPhone */
input[type="date"]::-webkit-calendar-picker-indicator,
input[type="time"]::-webkit-calendar-picker-indicator {
    opacity: 1;
    display: block;
}

#roomPolicyHint {
    pointer-events: none;
}

@media (max-width: 900px) {
    #dtDate,
    #tmStart,
    #tmEnd {
        width: 100% !important;
    }

    .room-hint {
        display: block;
        width: 100%;
        margin-left: 0;
        margin-top: 4px;
    }
}

    </style>

    <!-- CSS for new QR Modal -> after submit approve -->
    <style>
        .qr-modal {
            position: fixed;
            inset: 0;
            background: rgba(0, 0, 0, 0.5);
            display: none;
            align-items: flex-start; /* Canh lề trên */
            justify-content: center;
            z-index: 1050;
            overflow-y: auto; /* Cho phép cuộn nếu nội dung dài */
            padding: 2rem 0;
        }

        .qr-card-new {
            background: #f5f1eb; /* Màu nền giống trong hình */
            border-radius: 8px;
            width: min(96vw, 480px);
            box-shadow: 0 10px 30px rgba(0, 0, 0, 0.2);
            font-family: "Microsoft JhengHei", sans-serif; /* Font chữ phổ biến */
            color: #333;
            text-align: left;
            border: 1px solid #ddd;
        }

        .qr-header {
            text-align: right;
            padding: 12px 16px;
        }

            .qr-header img {
                max-height: 30px;
            }

        .qr-body {
            padding: 0 16px 16px 16px;
        }

        .qr-line {
            display: flex;
            margin-bottom: 8px;
            font-size: 1rem;
            line-height: 1.5;
        }

        .text-blue {
            color: #007bff;
            font-weight: bold;
        }

        .text-red {
            color: #dc3545;
            font-weight: bold;
        }

        .qr-section-header {
            background-color: #e9ecef;
            color: #495057;
            font-weight: bold;
            text-align: center;
            padding: 8px;
            margin: 1.5rem 0 1rem 0; /* Tăng khoảng cách trên dưới */
            border-radius: 4px;
        }

        .qr-detail-row {
            display: flex;
            margin-bottom: 8px;
            font-size: 1rem;
            line-height: 1.5;
        }

        .qr-detail-label {
            flex-shrink: 0;
            min-width: 110px; /* Cố định chiều rộng của nhãn */
            /*color: #6c757d;*/ /* Màu xám cho nhãn */
        }

        .qr-detail-value {
            font-weight: 500;
        }

        .qr-code-section {
            text-align: center;
            margin: 1.5rem 0;
        }

        .qr-code-section img {
            width: 200px;
            height: 200px;
            display: block;
            margin: 0 auto 12px auto;
        }

        .qr-img {
            width: 240px;
            height: 240px;
            display: block;
            margin: 0 auto;
            pointer-events: auto;
            -webkit-touch-callout: default;
            -webkit-user-select: auto;
            user-select: auto;
        }

        .qr-code-caption {
            font-weight: bold;
            color: #555;
        }

        .qr-actions {
            text-align: center;
            margin-top: 1.5rem;
        }

        .success-check {
    display: flex;
    flex-direction: column;
    align-items: center;
    justify-content: center;
    padding: 22px 0 6px
}

.success-text {
    margin-top: .5rem;
    font-weight: 700;
    color: #28a745
}

.qr-hint-mobile {
    margin-top: 10px;
    font-size: 14px;
    color: #6c757d;
    text-align: center;
    line-height: 1.4;
}

    </style>

    <!-- Css for delivery info -->
    <style>
        /* ===== CUSINFO - Desktop ===== */
        body .cusinfo .form-row {
            display: flex;
            flex-wrap: wrap;
            align-items: center;
            gap: 8px 12px;
            margin-bottom: 12px;
        }

        body .cusinfo .form-label {
            white-space: nowrap;
            margin: 0;
            min-width: 110px;
            text-align: right;
        }

            body .cusinfo .form-label i.fa-asterisk {
                font-size: 8px;
                vertical-align: super;
                margin-right: 3px;
            }

        body .cusinfo .form-control {
            width: 240px;
        }

        body .cusinfo .form-check {
            display: flex;
            align-items: center;
            gap: 8px;
            white-space: nowrap;
        }

            body .cusinfo .form-check .form-label {
                text-align: left;
                margin: 0;
            }

        body .cusinfo .form-check-input {
            flex-shrink: 0;
            margin: 0;
        }

        /* ===== CUSINFO - Mobile (dưới 768px) ===== */
        @media (max-width: 768px) {

            body .cusinfo .form-row {
                display: flex !important;
                flex-direction: column !important;
                align-items: flex-start !important;
                gap: 4px !important;
                margin-bottom: 16px !important;
                width: 100% !important;
            }

                /* ẩn row spacer rỗng */
                body .cusinfo .form-row:empty {
                    display: none !important;
                    margin: 0 !important;
                    padding: 0 !important;
                }

            body .cusinfo .form-label {
                text-align: left !important;
                min-width: unset !important;
                font-size: 14px !important;
                font-weight: 600 !important;
                white-space: normal !important;
            }

            body .cusinfo .form-control,
            body .cusinfo input.form-control,
            body .cusinfo textarea.form-control,
            body .cusinfo select.form-control,
            body .cusinfo .w-240,
            body .cusinfo .w-200,
            body .cusinfo .w-160,
            body .cusinfo .w-120 {
                width: 100% !important;
                max-width: 100% !important;
                box-sizing: border-box !important;
                min-width: 0 !important;
            }

            body .cusinfo .form-check {
                padding-left: 0 !important;
            }

            /* hint text CCCD */
            body .cusinfo small {
                width: 100% !important;
                display: block !important;
                margin-top: 4px !important;
            }
        }
    </style>

    <!-- Handle show Popup modal after successfully - show QR code -->
    <script>

        // Get path
        function getAppBasePath() {
            const path = window.location.pathname;
            return path.substring(0, path.lastIndexOf("/") + 1);
        }

        // Check device access
        function isMobileDevice() {
            return /Android|iPhone|iPad|iPod|Mobile/i.test(navigator.userAgent);
        }

        // hàm này để kiểm tra thiết bị
        function shouldShowQrHint() {
            const ua = navigator.userAgent || "";
            const isPhoneUA = /Android|iPhone|iPad|iPod|Mobile/i.test(ua);
            const isTouch = ("ontouchstart" in window) || (navigator.maxTouchPoints > 0);

            return isPhoneUA && isTouch;
        }

        // ====== Download QR từ modal ======
        async function downloadQrModal() {
            const imgEl = document.getElementById("qrImgAdd");
            const src = imgEl.src;
            if (!src) return;

            try {
                const urlParams = new URLSearchParams(new URL(src).search);
                const t = urlParams.get("t");
                const s = urlParams.get("s") || "200";

                const basePath = getAppBasePath();
                const QR_PNG_URL = window.location.origin + basePath + "qrcode.ashx";

                const qs = new URLSearchParams({ t: t, s: s, _: Date.now() });
                const resp = await fetch(`${QR_PNG_URL}?${qs.toString()}`, { cache: 'no-store' });

                if (!resp.ok) { alert('Không tải được ảnh QR'); return; }

                const blob = await resp.blob();
                const a = document.createElement('a');
                a.href = URL.createObjectURL(blob);
                a.download = `qr_delivery_${s}px.png`;
                document.body.appendChild(a);
                a.click();
                setTimeout(() => { URL.revokeObjectURL(a.href); a.remove(); }, 0);

            } catch (err) {
                alert('Lỗi download: ' + err.message);
            }
        }

        function showSuccessModal() {
            // 1) lấy dữ liệu trên form (giữ nguyên như bạn đang làm)
            const DeliveryID = document.getElementById("hidDeliveryID").value;
            //const DetailUrl = document.getElementById("hidDetailUrl").value;            

            // 2) đổ vào modal (giữ nguyên)
            //document.getElementById("qrVisitorName_add").textContent = visitorName;
            //document.getElementById("qrBookingCode_add").textContent = bookingCode;

            const infoUrl =
                window.location.origin +
                getAppBasePath() +
                "DS_info.aspx?id=" +
                encodeURIComponent(DeliveryID);

            const basePath = getAppBasePath();
            document.getElementById("qrImgAdd").src =
                basePath +
                "qrcode.ashx?t=" +
            encodeURIComponent(infoUrl) +
                "&s=240";

            // Enable nút download
            //const btnDownload = document.getElementById("btnDownload");
            //if (btnDownload) btnDownload.disabled = false;

            // Đoạn này check thiết bị nếu là pc thì hiện button, nếu là mobile thì hiện hint
            const btnDownload = document.getElementById("btnDownload");
            const qrHintMobile = document.getElementById("qrHintMobile");
            if (shouldShowQrHint()) {
                if (btnDownload) btnDownload.style.display = "none";
                if (qrHintMobile) qrHintMobile.style.display = "block";
            } else {
                if (btnDownload) {
                    btnDownload.style.display = "inline-block";
                    btnDownload.disabled = false;
                }
                if (qrHintMobile) qrHintMobile.style.display = "none";
            }


            // 3) KHÔNG còn QR/caption gì cả -> chỉ mở modal
            document.getElementById("qrModal_add").style.display = "flex";


            if (window.jQuery && window.i18next && $.fn.localize) {
                $("[data-i18n]").localize();
            }
        }


        function closeQr() {
            document.getElementById("qrModal_add").style.display = "none";
            //window.location.replace(listUrl); // hoặc tới Booking_list.aspx nếu muốn
            window.location.replace(window.location.pathname + window.location.search); // keep query from url ?account if u dont want use it in listUrl above
        }

        // ====== Gắn sự kiện khi DOM load xong ======
        document.addEventListener("DOMContentLoaded", function () {
            const btnDownload = document.getElementById("btnDownload");
            if (btnDownload) {
                btnDownload.addEventListener("click", downloadQrModal);
            }
        });


    </script>

    <!-- css for dropdown change language -->
    <style>
        .select-wrapper {
            position: relative;
            display: flex;
            align-items: center;
            border: 1px solid #ccc;
            border-radius: 999px; /* bo tròn 2 đầu */
            overflow: hidden;
            width: fit-content;
            background: #fff;
        }

        .select-icon {
            display: flex;
            align-items: center;
            justify-content: center;
            padding: 6px 12px;
            border-right: 1px solid #ccc; /* đường kẻ dọc ngăn cách */
            background: #fff;
            pointer-events: none;
            font-size: 20px;
            color: #4db8ff;
        }

        .select-wrapper .form-control {
            border: none;
            outline: none;
            box-shadow: none;
            padding: 6px 12px;
            background: transparent;
            cursor: pointer;
            appearance: none; /* ẩn mũi tên mặc định */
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
                                <div class="d-flex mb-3">
                                    <!-- Button login zalo -->
                                    <div class="ms-auto action-zalo">
                                        
                                        <!-- Zalo 登入按鈕   d-inline-flex -->
                                        <button
                                            type="button"
                                            class="btn btn-blue"
                                            id="btnZalo"
                                            onclick="zaloLogin()"
                                            aria-label="Login with Zalo"
                                            >
                                            <img src="images/zalo.png" alt="Zalo" class="icon-zalo" />
                                            <span style="padding-left: 5px;" class="fw-bold" data-i18n="loginzalo">使用 Zalo 登入</span>
                                        </button>

                                    </div>

                                    <!-- dropdown change language and button submit -->
                                    <div class="ms-auto action-bar">

                                        <!-- Dropdown change language for customer -->
                                        <div class="language-selector-bottom" id="chooselanguage" runat="server">
                                            <div class="select-wrapper">
                                                <span class="select-icon">
                                                    <i class="fa fa-globe"></i>
                                                </span>
                                                <select id="languageSelect" class="form-control">
                                                    <option value="zh" selected>中文</option>
                                                    <option value="en">English</option>
                                                    <option value="vi">Tiếng Việt</option>
                                                </select>
                                            </div>
                                        </div>


                                        <!-- Button submit form -->
                                        <asp:Button
                                            ID="btnSubmit"
                                            runat="server"
                                            ClientIDMode="Static"
                                            Text="儲存"
                                            CssClass="btn btn-blue"
                                            UseSubmitBehavior="false"
                                            OnClick="btnSubmit_Click" 
                                            />
                                    </div>

                                </div>

                                <!-- 基本資訊 -->
                                <div class="card border-0 rounded-0 p-3 pt-2" style="background: rgba(255, 255, 255, 0.66)">

                                    <!-- 預約編號 | delivery ID -->
                                    <div class="d-flex align-items-center mt-2 gap-3 ps-5">
                                        <label class="form-label fw-bold" data-i18n="deliveryno"  style="font-size: 1.1rem;" id="lbDeliveryID" runat="server">
                                            預約編號：
                                        </label>
                                        <asp:Label
                                            ID="txtDeliveryID"
                                            runat="server"
                                            ClientIDMode="Static"
                                            Text="25031999"
                                            CssClass="w-240 text-primary form-label fw-bold  fs-5"></asp:Label>


                                        
                                    </div>

                                    <!-- 客戶資訊 | Delivery info -->
                                    <div class="cusinfo">

                                        <!-- 拜訪目的 | Subject -->
                                        <%--<div class="form-row">
                                            <label class="form-label">
                                                <i class="fa fa-asterisk text-danger"></i>
                                                <span data-i18n="subject">拜訪目的</span>
                                            </label>
                                            <asp:TextBox
                                                ID="txtSubject"
                                                runat="server"
                                                ClientIDMode="Static"
                                                CssClass="form-control w-240"
                                                />
                                        </div>


                                        <div class="form-row"></div>--%>
                                        <%--<hr class="my-3" />--%>
                                        <%--<div class="form-row"></div>--%>

                                        <!-- Company - Driver name -->
                                        <div class="form-row">
                                            <label class="form-label">
                                                <i class="fa fa-asterisk text-danger"></i>
                                                <span data-i18n="company">公司名稱</span>
                                            </label>
                                            <asp:TextBox
                                                ID="txtCompany"
                                                runat="server"
                                                ClientIDMode="Static"
                                                CssClass="form-control w-240"
                                                />

                                            <!-- Driver name -->
                                            <label class="form-label">
                                                <i class="fa fa-asterisk text-danger"></i>
                                                <span data-i18n="drivername">Drivername</span>
                                            </label>
                                            <asp:TextBox
                                                ID="txtDrivername"
                                                runat="server"
                                                ClientIDMode="Static"
                                                CssClass="form-control w-240"
                                                />
                                        </div>

                                        <div class="form-row"></div>

                                        <!-- Driver ID -->
                                        <div class="form-row">
                                            <label class="form-label">
                                                <i class="fa fa-asterisk text-danger"></i>
                                                <span data-i18n="driverID">CCCD</span>
                                            </label>
                                            <asp:TextBox
                                                ID="txtDriverID"
                                                runat="server"
                                                ClientIDMode="Static"
                                                CssClass="form-control w-240"
                                                />
                                            <%--<small class="text-muted" style="white-space: normal;">
                                                <span data-i18n="customerIDhint">※提供當天出入時要填寫的證件號碼（身分證／護照號碼）</span>
                                            </small>--%>

                                            <small class="text-muted" style="white-space: normal;">
                                                <span data-i18n="IDhint">※提供當天出入時需要填寫的證件號碼（身分證／護照號碼）</span>
                                            </small>

                                        </div>

                                        <div class="form-row"></div>

                                        <!-- Driver Phone & email -->
                                        <div class="form-row">

                                            <!-- Phone -->
                                            <label class="form-label">
                                                <i class="fa fa-asterisk text-danger"></i>
                                                <span data-i18n="phone">聯絡電話</span>
                                            </label>

                                            <asp:TextBox
                                                ID="txtPhone"
                                                runat="server"
                                                ClientIDMode="Static"
                                                CssClass="form-control w-200"
                                                TextMode="Phone"
                                                MaxLength="15"
                                                inputmode="numeric"
                                                pattern="[0-9]*"
                                                oninput="this.value = this.value.replace(/[^0-9]/g,'')"
                                                />

                                            <!-- Email -->
                                            <label class="form-label">
                                                <%--<i class="fa fa-asterisk text-danger"></i>--%>
                                                <span data-i18n="email">E-mail</span>
                                            </label>
                                            <asp:TextBox
                                                ID="txtEmail"
                                                runat="server"
                                                ClientIDMode="Static"
                                                CssClass="form-control w-200"
                                                />

                                        </div>

                                        <div class="form-row"></div>

                                        <!-- Vehicle number -->
                                        <div class="form-row">

                                            <!-- Vehicle number -->
                                            <label class="form-label" id="lbVehicleNumber" runat="server">
                                                <i class="fa fa-asterisk text-danger"></i>
                                                <span data-i18n="vehiclecumber">Vehicle number</span>
                                            </label>
                                            <asp:TextBox
                                                ID="txtVehicleNumber"
                                                runat="server"
                                                ClientIDMode="Static"
                                                CssClass="form-control w-240"
                                                />
                                        </div>

                                        <div class="form-row"></div>

                                        <!-- Goods -->
                                        <div class="form-row">
                                            <!-- Note -->
                                            <label class="form-label" id="lbGoods" runat="server">
                                                <i class="fa fa-asterisk text-danger"></i>
                                                <span data-i18n="goods">Goods</span>
                                            </label>
                                            <asp:TextBox
                                                ID="txtGoods"
                                                runat="server"
                                                ClientIDMode="Static"
                                                CssClass="form-control w-240"
                                                TextMode="MultiLine"
                                                Rows="3"
                                                />
                                        </div>

                                        <div class="form-row"></div>

                                        <!-- 拜訪目的 | Other Person -->
                                        <div class="form-row">
                                            <label class="form-label" id="lbOtherPerson" runat="server">
                                                <i class="fa fa-asterisk text-danger"></i>
                                                <span data-i18n="otherperson">người đi cùng</span>
                                            </label>
                                            <asp:TextBox
                                                ID="txtOtherPerson"
                                                runat="server"
                                                ClientIDMode="Static"
                                                CssClass="form-control w-240"
                                                TextMode="Phone"
                                                MaxLength="1"
                                                inputmode="numeric"
                                                pattern="[0-9]*"
                                                oninput="this.value = this.value.replace(/[^0-9]/g,'')" />
                                        </div>

                                    </div>

                                    <div class="lbfooter">
                                        <i>Designed by
                                                <a href="https://www.quickin.com.tw/"  aria-label="Quickin website" target="_blank">Quickin</a>
                                        </i>
                                    </div>
                                    
                                </div>
                                <!-- /card -->


                            </div>
                        </div>
                    </div>
                </div>
            </article>
        </div>

        <%-- Biến này dùng để nhận DeliveryID từ backend sau khi insert thành công --%>
        <asp:HiddenField ID="hidDeliveryID" runat="server" ClientIDMode="Static" />

        <%-- Biến này dùng để nhận hidDetailUrl từ backend sau khi insert thành công --%>
        <asp:HiddenField ID="hidDetailUrl" runat="server" ClientIDMode="Static" />

        <%-- Biến này dùng để nhận zaloid từ backend sau khi insert thành công --%>
        <asp:HiddenField ID="hidZaloID" runat="server" ClientIDMode="Static" />
        

        <!-- Popup QR code - Add mode -->
        <div id="qrModal_add" class="qr-modal">
            <div class="qr-card-new">
                <div class="qr-header" style="text-align:center">
                    <h4 data-i18n="showQR">Đưa mã QR này cho bảo vệ</h4>
                    <h6><i style="color:red" data-i18n="warningtext">※ Bạn cần phải chụp màn hình hoặc tải mã QR này xuống vì sau khi đóng lại sẽ bị mất đi</i></h6>
                </div>
                <div class="qr-body">

                    <!-- (qrcode) -->
                    <div
                        class="success-check"
                        aria-label="Booking created successfully">

                        <!-- QR code img -->
                        <img id="qrImgAdd" alt="QR img" class="qr-img" draggable="false"  />

                        <!-- Hint chỉ hiện trên mobile -->
                        <div id="qrHintMobile" class="qr-hint-mobile" style="display: none;">
                            <span data-i18n="labeldownload">Nhấn giữ mã QR để tải</span>
                        </div>


                        <div class="success-text">

                            <button type="button" id="btnDownload" data-i18n="btnDownload" class="btn btn-outline-primary" disabled>
                                Download PNG
                            </button>
                        </div>

                    </div>

                    <!-- Close button -->
                    <div class="qr-actions">
                        <button
                            type="button"
                            class="btn btn-outline-secondary"
                            onclick="closeQr()"
                            data-i18n="close">
                            關閉
                        </button>
                    </div>
                </div>
            </div>
        </div>

        <!-- QR Popup || detail mode (approve)  -->
        <div id="qrModal" class="qr-modal">
            <div class="qr-card-new">
                <div class="qr-header">
                    <h4>Đưa mã QR này cho bảo vệ</h4>
                </div>
                <div class="qr-body">
                    <!-- Information overview -->
                    <div class="qr-line">
                        <span id="qrVisitorName" style="margin-left: 8px; margin-right:8px;"></span>
                        <span data-i18n="welcome">先生您好</span>
                    </div>
                    <div class="qr-line">
                        <span data-i18n="bookingno" class="qr-detail-label">預約編號</span>
                        <span id="qrBookingCode" class="text-blue"></span>
                    </div>
                    <div class="qr-line">
                        <span id="qrStatusChange" class="text-red"></span>
                    </div>
                    <div class="qr-line">
                        <span data-i18n="company" class="qr-detail-label">公司名稱</span>
                        <span id="qrCompanyName"></span>
                    </div>
                    <div class="qr-line">
                        <span data-i18n="address" class="qr-detail-label">地址</span>
                        <span id="qrAddress"></span>
                    </div>
                    <div class="qr-line">
                        <span data-i18n="phonecompany" class="qr-detail-label">聯絡電話</span>
                        <span id="qrPhone"></span>
                    </div>

                    <!-- Line: Details -->
                    <div class="qr-section-header">
                        <span data-i18n="detail">詳細資訊</span>
                    </div>

                    <!-- Detail of booking -->
                    <div class="qr-detail-row">
                        <span class="qr-detail-label" data-i18n="purpose">拜訪目的：</span>
                        <span id="qrPurpose" class="qr-detail-value"></span>
                    </div>
                    <div class="qr-detail-row">
                        <span class="qr-detail-label" data-i18n="date">預約日期：</span>
                        <span id="qrBookingDate" class="qr-detail-value"></span>
                    </div>
                    <div class="qr-detail-row">
                        <span class="qr-detail-label" data-i18n="time">預約時間：</span>
                        <span id="qrBookingTime" class="qr-detail-value"></span>
                    </div>
                    <div class="qr-detail-row">
                        <span class="qr-detail-label" data-i18n="meetpeople">拜訪對象：</span>
                        <span id="qrMeetPeople" class="qr-detail-value"></span>
                    </div>
                    <div class="qr-detail-row">
                        <span class="qr-detail-label" data-i18n="status">狀態：</span>
                        <span id="qrStatus" class="qr-detail-value text-blue"></span>
                    </div>
                    <div class="qr-detail-row">
                        <span class="qr-detail-label" data-i18n="otherpeople">同行人員</span>(<span id="qrParticipantCount"></span>)
                        <span id="qrParticipantList" class="qr-detail-value"></span>
                    </div>

                    <!-- Line : QR Code -->
                    <div class="qr-section-header">
                        <span data-i18n="info">到訪時，請出示以下畫面</span>
                    </div>

                    <div class="qr-code-section">
                        <img id="qrImg" alt="Meeting QR" src="" />
                        <div id="qrCodeCaption" class="qr-code-caption"></div>
                    </div>

                    <!-- Nút đóng -->
                    <div class="qr-actions">
                        <%-- This buuton will active send mail --%>
                        <button type="button" id="btnPreviewSend" class="btn btn-primary">
                            <span
                                class="spinner-border spinner-border-sm"
                                role="status"
                                aria-hidden="true"
                                style="display: none"></span>
                            <span data-i18n="send">確認並發送郵件</span>
                        </button>
                    </div>
                </div>
            </div>
        </div>

        <!-- Get correct url-->
        <script>
            function getAppBasePath() {
                const path = window.location.pathname;
                // /bpm/Booking_detail.aspx → /bpm/
                return path.substring(0, path.lastIndexOf("/") + 1);
            }

        </script>


    </form>

    <uc1:WUC_BottomJs runat="server" ID="WUC_BottomJs" />

    <asp:Literal ID="litBookingData" runat="server" />



</body>
</html>
<!-- Change language -->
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
                loadPath: "locales/{{lng}}/DS_mode.json",
            },
        },
        function (err, t) {
            jqueryI18next.init(i18next, $);
            console.log("i18next current lang:", i18next.language); // ✅ Đặt ở đây
            updateContent(); // dịch toàn trang + cập nhật label
            //updateGreetingOrder(savedLang);
            //updateGreetingOrder2(savedLang);

            updateGreetingOrderInModal("qrModal", i18next.language);
            updateGreetingOrderInModal("qrModal_add", i18next.language);


        }
    );

    function updateContent() {
        $("[data-i18n]").localize();
        $("#btnSubmit").val(i18next.t("save")); // áp dụng JSON giữ nguyên asp:Button
        //$("#btnZalo").val(i18next.t("loginzalo")); // áp dụng JSON giữ nguyên asp:Button

    }
</script>

<!-- Dropdown CHANGE language -->
<script>

    function applyLang(lang) {
        // 1) đồng bộ dropdown
        const ddl = document.getElementById("languageSelect");
        if (ddl && ddl.value !== lang) ddl.value = lang;

        // 2) set html lang
        document.documentElement.setAttribute("lang", lang);

        // 3) ✅ Lưu vào COOKIE thay vì localStorage để postback vẫn giữ đúng ngôn ngữ
        document.cookie = "lang=" + lang + "; path=/; max-age=" + (60 * 60 * 24 * 30);

        // 4) đổi ngôn ngữ i18next
        if (window.i18next) {
            i18next.changeLanguage(lang).then(() => {
                // nếu bạn dùng jquery-i18next:
                if ($ && $.fn && $.fn.localize) {
                    $("body").localize();
                    $("#btnSubmit").val(i18next.t("save"));
                    //$("#btnZalo").val(i18next.t("loginzalo"));
                } else {
                    // hoặc bạn tự render text theo key của bạn
                }
            });
        }
    }

    function getLangOnLoad() {
        //const ddl = document.getElementById("languageSelect");
        //if (ddl && ddl.value) return ddl.value;          // ✅ ưu tiên dropdown
        //const saved = localStorage.getItem("lang");
        //if (saved) return saved;
        //return "vi";                                     // fallback cuối


        // Get lang from cookie
        const cookie = document.cookie.split("; ").find(row => row.startsWith("lang="));
        const cookieLang = cookie ? cookie.split("=")[1] : null;
        if (cookieLang) return cookieLang; // ✅

        return "vi";

    }

    document.addEventListener("DOMContentLoaded", function () {
        const lang = getLangOnLoad();
        applyLang(lang);

        // khi user đổi dropdown
        const ddl = document.getElementById("languageSelect");
        if (ddl) {
            ddl.addEventListener("change", function () {
                applyLang(this.value);
            });
        }
    });


</script>

<%--login zalo--%>
<script>
    // Lấy ReturnUrl từ URL hiện tại của trang login
    const urlParams = new URLSearchParams(window.location.search);

    // Nếu URL có ?ReturnUrl=xxxx → lấy
    let currentReturnUrl = urlParams.get("ReturnUrl") || "";

    // Nếu không có → fallback về dashboard hoặc giữ rỗng tùy nhu cầu
    if (!currentReturnUrl) {
        //currentReturnUrl = "/bpm/dashboard.aspx"; // nếu muốn mặc định
        currentReturnUrl = "";
    }

    console.log("DEBUG ReturnUrl:", currentReturnUrl);

    //function zaloLogin() {
    //    window.location =
    //        "DS_mode.aspx?zalo=login&ReturnUrl=" + encodeURIComponent(currentReturnUrl);
    //    console.log("DEBUG ReturnUrl:", currentReturnUrl);
    //}

    // get mode from query string to keep it when redirect
    let mode = urlParams.get("mode") || "";

    // mode=newdata is driver fill info before arrived company
    function zaloLogin() {
        if (mode === "newdata") {
            window.location.href = "DS_mode.aspx?zalo=login&mode=newdata";
        }
        else {
            window.location.href = "DS_mode.aspx?zalo=login";
        }
    }


</script>


