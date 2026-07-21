<%@ Page Language="C#" AutoEventWireup="true"
    CodeFile="Booking_detail.aspx.cs" Inherits="Booking_detail" %>
<%--Async="true" --%>
<%@ Register
    Src="~/WUC_Style.ascx" TagPrefix="uc1" TagName="WUC_Style" %>
<%@ Register
    Src="~/WUC_BottomJs.ascx" TagPrefix="uc1" TagName="WUC_BottomJs" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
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
    </style>

    <!--hint date & time of room-->
    <style>
        .room-hint {
            margin-left: 12px;
            color: #6c757d; /* text-muted */
            font-size: 0.875rem; /* small */
            white-space: nowrap; /* giữ 1 dòng nếu đủ chỗ */
            align-self: center; /* căn giữa theo hàng flex của .form-row */
        }

        @media (max-width: 900px) {
            .room-hint {
                white-space: normal;
                margin-left: 8px;
            }
        }
    </style>

    <!-- Css for customer info -->
    <style>
        .cusinfo .form-row {
            display: grid;
            grid-template-columns: 120px 240px 140px 240px 140px 240px 150px;
            gap: 10px 15px;
            align-items: center;
            margin-bottom: 15px;
        }

        .cusinfo .form-label {
            text-align: right;
            white-space: nowrap;
            margin: 0;
        }

            .cusinfo .form-label i.fa-asterisk {
                font-size: 8px;
                vertical-align: super;
                margin-right: 3px;
            }

        .cusinfo .form-control {
            width: 100%;
        }

        /* Checkbox IsTruck */
        .cusinfo .form-check {
            display: flex;
            align-items: center;
            gap: 8px;
            white-space: nowrap;
            min-width: 120px;
        }

            .cusinfo .form-check .form-label {
                text-align: left;
                margin: 0;
            }

        .cusinfo .form-check-input {
            flex-shrink: 0;
            margin: 0;
        }

        /* Row cuối chỉ có 2 cột (Email) */
        .cusinfo .form-row:last-child {
            grid-template-columns: 120px 240px;
        }

        /* Responsive */
        @media (max-width: 1400px) {
            .cusinfo .form-row {
                grid-template-columns: 120px minmax(200px, 1fr) 140px minmax( 200px, 1fr ) 140px minmax(200px, 1fr) 150px;
            }
        }

        @media (max-width: 1200px) {
            .cusinfo .form-row {
                grid-template-columns: 120px 1fr 140px 1fr;
            }

            /* IsTruck xuống hàng riêng */
            .cusinfo .form-check {
                grid-column: 1 / -1;
                padding-left: 120px;
            }

            .cusinfo .form-row:last-child {
                grid-template-columns: 120px 1fr;
            }
        }

        @media (max-width: 768px) {
            .cusinfo .form-row {
                grid-template-columns: 100px 1fr;
            }

            .cusinfo .form-label {
                text-align: left;
                font-size: 14px;
            }

            .cusinfo .form-check {
                padding-left: 0;
            }

            .cusinfo .form-row:last-child {
                grid-template-columns: 100px 1fr;
            }
        }
    </style>

    <!-- Handle show Popup modal booking success -->
    <script>
        function showSuccessModal() {
            // 1) lấy dữ liệu trên form (giữ nguyên như bạn đang làm)
            const visitorName = document.getElementById("txtCusname").value;
            const bookingCode = document.getElementById("hidNewId").value;
            const companyName = document.getElementById("txtCompany").value;
            const phone = document.getElementById("txtPhone").value;
            const purpose = document.getElementById("txtPurpose").value;

            const bookingDateFmt = document
                .getElementById("dtDate")
                .value.replace(/-/g, "/");
            const startTime = document.getElementById("tmStart").value;
            const endTime = document.getElementById("tmEnd").value;
            const meetPeople = document.getElementById("txtMeetPeople").value;
            const roomEl = document.getElementById("ddlRoom");

            // ƯU TIÊN lấy từ hidden
            let listArr = [];
            try {
                listArr = JSON.parse(
                    document.getElementById("hidParticipants").value || "[]"
                );
            } catch { }
            let participantCount = listArr.length;
            let participantList = listArr
                .map((x) => x.name)
                .filter(Boolean)
                .join(", ");

            // fallback (nếu bạn gọi modal ngay trước khi submit, chưa reload)
            if (!participantCount) {
                const participantInputs = document.querySelectorAll(
                    '#participantsContainer input[name="participant_name"]'
                );
                participantCount = participantInputs.length;
                participantList = participantCount
                    ? Array.from(participantInputs)
                        .map((i) => i.value.trim())
                        .join(", ")
                    : "";
            }

            // 2) đổ vào modal (giữ nguyên)
            document.getElementById("qrVisitorName_add").textContent = visitorName;
            document.getElementById("qrBookingCode_add").textContent = bookingCode;

            //document.getElementById('qrCompanyName').textContent = companyName; 
            //document.getElementById("qrCompanyName_add").textContent = "CÔNG TY CỔ PHẦN THIẾT BỊ VỆ SINH CAESAR VIỆT NAM";
            document.getElementById("qrCompanyName_add").textContent = '<%= ConfigurationManager.AppSettings["Company:Name"] %>';


            //document.getElementById("qrAddress_add").textContent =
            //    "KHU CÔNG NGHIỆP NHƠN TRẠCH 1, XÃ NHƠN TRẠCH, TỈNH ĐỒNG NAI";
            //document.getElementById("qrPhone_add").textContent = "02513569090";
            document.getElementById("qrAddress_add").textContent = '<%= ConfigurationManager.AppSettings["Company:Address"] %>';
            document.getElementById("qrPhone_add").textContent = '<%= ConfigurationManager.AppSettings["Company:Phone"] %>';

            document.getElementById("qrPurpose_add").textContent = purpose;
            document.getElementById("qrBookingDate_add").textContent = bookingDateFmt;
            document.getElementById("qrBookingTime_add").textContent =
                startTime + " - " + endTime;
            document.getElementById("qrMeetPeople_add").textContent = meetPeople;
            document.getElementById("qrParticipantCount_add").textContent =
                participantCount + "";
            document.getElementById("qrParticipantList_add").textContent =
                participantList;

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
                                    <div class="ms-auto action-bar">

                                        <!-- Dropdown change language for customer -->
                                        <%--<div class="language-selector-bottom" id="chooselanguage" runat="server">
                                            <select id="languageSelect" class="form-control">
                                                <option value="zh" selected>中文</option>
                                                <option value="en">English</option>
                                                <option value="vi">Tiếng Việt</option>
                                            </select>
                                        </div>--%>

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
                                            OnClientClick="if (!packParticipants()) return false;" />
                                    </div>
                                </div>

                                <!-- 基本資訊 -->
                                <div
                                    class="card border-0 rounded-0 p-3 pt-2"
                                    style="background: rgba(255, 255, 255, 0.66)">
                                    <!-- 預約編號 | Code ID -->
                                    <div class="d-flex align-items-center mb-3 mt-2 gap-3 ps-5">
                                        <label class="form-label fw-bold" data-i18n="bookingno"  style="font-size: 1.1rem;">
                                            預約編號：
                                        </label>
                                        <asp:Label
                                            ID="txtID"
                                            runat="server"
                                            ClientIDMode="Static"
                                            Text="25031999"
                                            CssClass="w-240 text-primary form-label fw-bold  fs-5"></asp:Label>

                                        <!-- 取消預約 -->
                                        <!-- Checkbox Approve - Cancel -->
                                        <div class="d-flex align-items-center ms-3" id="check2box" runat="server">
                                            <div class="form-check">
                                                <input
                                                    type="checkbox"
                                                    id="chkCancel"
                                                    runat="server"
                                                    clientidmode="Static"
                                                    class="form-check-input chk-cancel" />
                                                <label
                                                    class="form-check-label text-danger fw-bold"
                                                    for="chkCancel"
                                                    style="cursor: pointer"
                                                    data-i18n="reject">
                                                    取消預約</label>
                                            </div>
                                            <div class="form-check ms-4">
                                                <input
                                                    type="checkbox"
                                                    id="chkDone"
                                                    runat="server"
                                                    clientidmode="Static"
                                                    class="form-check-input chk-done" />
                                                <label
                                                    class="form-check-label fw-bold text-primary"
                                                    for="chkDone"
                                                    style="cursor: pointer"
                                                    data-i18n="confirm">
                                                    完成/已確認</label>
                                            </div>
                                        </div>
                                    </div>

                                    

                                    <!-- 會議室 | Room -->
                                    <%--
                    <div class="form-row">
                      <label class="form-label">
                        <span data-i18n="room">會議室</span>
                      </label>

                      <div class="input-group w-240">
                        <asp:TextBox
                          ID="ddlRoom"
                          runat="server"
                          ClientIDMode="Static"
                          CssClass="form-control"
                          ReadOnly="true"
                        />
                      </div>
                    </div>
                                    --%>

                                    <!-- 客戶資訊 | Customer info -->
                                    <div class="cusinfo">

                                        <!-- 拜訪目的 | Purpose -->
                                        <div class="form-row">
                                            <label class="form-label">
                                                <i class="fa fa-asterisk text-danger"></i>
                                                <span data-i18n="purpose">拜訪目的</span>
                                            </label>
                                            <asp:TextBox
                                                ID="txtPurpose"
                                                runat="server"
                                                ClientIDMode="Static"
                                                CssClass="form-control w-240"
                                                />
                                        </div>

                                        <div class="form-row"></div>

                                        <!-- 日期與時間 | date & time -->
                                        <div class="form-row" style="grid-template-columns: 120px 1fr;">
                                            <label class="form-label">
                                                <i class="fa fa-asterisk text-danger"></i>
                                                <span data-i18n="datetime">日期與時間</span>
                                            </label>
                                            <div class="d-flex align-items-center gap-2 flex-wrap">
                                                <div class="d-flex align-items-center gap-2">
                                                    <%--<asp:TextBox
                ID="dtDate"
                runat="server"
                ClientIDMode="Static"
                TextMode="Date"
                CssClass="form-control w-200"
                />--%>

                                                    <asp:TextBox
                                                        ID="dtDate"
                                                        runat="server"
                                                        ClientIDMode="Static"
                                                        TextMode="Date"
                                                        CssClass="form-control w-200 d-none" />

                                                    <input
                                                        type="text"
                                                        id="dtDatePicker"
                                                        class="form-control w-200"
                                                        runat="server"
                                                        autocomplete="off" />


                                                    <span id="roomPolicyHint" class="room-hint" runat="server">
                                                        <span data-i18n="room.hintHours">時段</span>:
                                                         <span id="roomPolicyRange"></span>
                                                    </span>

                                                </div>
                                                <div class="d-flex align-items-center gap-2">
                                                    <%--<asp:TextBox
                ID="tmStart"
                runat="server"
                ClientIDMode="Static"
                TextMode="Time"
                CssClass="form-control w-160"
                />
            <span class="mx-1">～</span>
            <asp:TextBox
                ID="tmEnd"
                runat="server"
                ClientIDMode="Static"
                TextMode="Time"
                CssClass="form-control w-160"
                />--%>

                                                    <asp:TextBox
                                                        ID="tmStart"
                                                        runat="server"
                                                        ClientIDMode="Static"
                                                        TextMode="Time"
                                                        CssClass="form-control w-200 d-none" />

                                                    <select id="tmStartPicker" class="form-control w-200" runat="server"></select>

                                                    <span class="mx-1">～</span>

                                                    <asp:TextBox
                                                        ID="tmEnd"
                                                        runat="server"
                                                        ClientIDMode="Static"
                                                        TextMode="Time"
                                                        CssClass="form-control w-200 d-none" />

                                                    <select id="tmEndPicker" class="form-control w-200" runat="server"></select>

                                                </div>
                                            </div>
                                        </div>

                                        <div class="form-row"></div>
                                        <!-- 拜訪對象 | meet people -->
                                        <div class="form-row">
                                            <label class="form-label">
                                                <i class="fa fa-asterisk text-danger"></i>
                                                <span data-i18n="meetpeople">拜訪對象</span>
                                            </label>
                                            <div class="input-group w-240">
                                                <asp:TextBox
                                                    ID="txtMeetPeople"
                                                    runat="server"
                                                    ClientIDMode="Static"
                                                    CssClass="form-control"
                                                    ReadOnly="true"/>
                                            </div>
                                        </div>

                                        <div class="form-row"></div>
                                        <hr class="my-3" />
                                        <div class="form-row"></div>

                                        <!-- Company name -->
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

                                            <!-- Customer name -->
                                            <label class="form-label">
                                                <i class="fa fa-asterisk text-danger"></i>
                                                <span data-i18n="customername">Customername</span>
                                            </label>
                                            <asp:TextBox
                                                ID="txtCusname"
                                                runat="server"
                                                ClientIDMode="Static"
                                                CssClass="form-control w-240"
                                                />
                                        </div>

                                        <div class="form-row"></div>

                                        <!-- Customer ID -->
                                        <div class="form-row">
                                            <label class="form-label">
                                                <i class="fa fa-asterisk text-danger"></i>
                                                <span data-i18n="customerID">CCCD</span>
                                            </label>
                                            <asp:TextBox
                                                ID="txtCusID"
                                                runat="server"
                                                ClientIDMode="Static"
                                                CssClass="form-control w-240"
                                                />
                                            <%--<small class="text-muted" style="white-space: normal;">
                                                <span data-i18n="customerIDhint">※提供當天出入時要填寫的證件號碼（身分證／護照號碼）</span>
                                            </small>--%>

                                            <small class="text-muted" style="grid-column: 3 / -1; white-space: normal;">
                                                <span data-i18n="customerIDhint">※提供當天出入時需要填寫的證件號碼（身分證／護照號碼）</span>
                                            </small>

                                        </div>

                                        <div class="form-row"></div>

                                        <!-- Who booking -->
                                        <div class="form-row">
                                            <label class="form-label">
                                                <i class="fa fa-asterisk text-danger"></i>
                                                <span data-i18n="name">聯絡人</span>
                                            </label>
                                            <asp:TextBox
                                                ID="txtCreateBy"
                                                runat="server"
                                                ClientIDMode="Static"
                                                CssClass="form-control w-240"
                                                />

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
                                                <i class="fa fa-asterisk text-danger"></i>
                                                <span data-i18n="email">E-mail</span>
                                            </label>
                                            <asp:TextBox
                                                ID="txtEmail"
                                                runat="server"
                                                ClientIDMode="Static"
                                                CssClass="form-control w-200"
                                                />

                                            <!-- warning -->
                                            <small class="text-danger email-warning" style="display: none;">Email format is invalid or duplicated
                                            </small>

                                        </div>

                                        <div class="form-row"></div>

                                        <!-- Vehicle type -->
                                        <div class="form-row">
                                            <!-- Vehicle type -->
                                            <label class="form-label">
                                                <i class="fa fa-asterisk text-danger"></i>
                                                <span data-i18n="vehicletype">Vehicle type</span>
                                            </label>
                                            <asp:TextBox
                                                ID="txtVehicleType"
                                                runat="server"
                                                ClientIDMode="Static"
                                                CssClass="form-control w-240"
                                                />


                                            <!-- Vehicle number -->
                                            <label class="form-label">
                                                <i class="fa fa-asterisk text-danger"></i>
                                                <span data-i18n="vehiclecumber">Vehicle number</span>
                                            </label>
                                            <asp:TextBox
                                                ID="txtVehicalNumber"
                                                runat="server"
                                                ClientIDMode="Static"
                                                CssClass="form-control w-240"
                                                />

                                            <label class="form-label">
                                                <span data-i18n="IsTruck">IsTruck</span>
                                            </label>

                                            <input
                                                id="IsTruck"
                                                runat="server"
                                                type="checkbox"
                                                class="form-check-input"
                                                style="cursor: pointer"
                                                />
                                        </div>

                                        <div class="form-row"></div>

                                        <!-- Note -->
                                        <div class="form-row">
                                            <!-- Note -->
                                            <label class="form-label">
                                                <span data-i18n="note">Note</span>
                                            </label>
                                            <asp:TextBox
                                                ID="txtNote"
                                                runat="server"
                                                ClientIDMode="Static"
                                                CssClass="form-control w-240"
                                                TextMode="MultiLine"
                                                Rows="3"
                                                />
                                        </div>

                                        <div class="form-row"></div>
                                    </div>

                                    <!-- Other people -->
                                    <div class="form-row">
                                        <label class="form-label  ps-5" data-i18n="otherpeople">
                                            同行人員
                                        </label>

                                        <i  runat="server"
                                            id="addParticipantBtn"
                                            class="fa fa-user-plus text-primary"
                                            style="cursor: pointer"
                                            title="新增同行人員"
                                            data-i18n="[title]tooltext"></i>

                                    </div>

                                    <!-- Container contain data who go with -->
                                    <div id="participantsContainer" runat="server">
                                        <!-- data will be show here -->
                                    </div>
                                </div>
                                <!-- /card -->
                            </div>
                        </div>
                    </div>
                </div>
            </article>
        </div>

        <asp:HiddenField ID="hidNewId" runat="server" ClientIDMode="Static" />
        <asp:HiddenField ID="hidDetailUrl" runat="server" ClientIDMode="Static" />
        <asp:HiddenField ID="hidParticipants" runat="server" ClientIDMode="Static" />



        <%--dùng cho gửi mail--%>
        <asp:HiddenField ID="hfSendEmail" runat="server" ClientIDMode="Static" />
        <asp:HiddenField ID="hfEmailHtml" runat="server" ClientIDMode="Static" />


        <!-- Popup - Add mode -->
        <div id="qrModal_add" class="qr-modal">
            <div class="qr-card-new">
                <div class="qr-header">
                    <asp:Image
                        ID="imgLogo"
                        runat="server"
                        AlternateText="Logo" />
                </div>
                <div class="qr-body">
                    <!-- General Information -->
                    <div class="qr-line">
                        <span id="qrVisitorName_add" style="margin-left: 8px; margin-right: 8px;"></span><span data-i18n="welcome">先生您好</span>
                    </div>
                    <div class="qr-line">
                        <span data-i18n="bookingno" class="qr-detail-label">預約編號</span>
                        <span id="qrBookingCode_add" class="text-blue"></span>
                    </div>
                    <div class="qr-line">
                        <span id="qrStatusChange_add" class="text-red" data-i18n="statusChange"></span>
                    </div>
                    <div class="qr-line">
                        <span data-i18n="company" class="qr-detail-label">公司名稱</span>
                        <span id="qrCompanyName_add"></span>
                    </div>
                    <div class="qr-line">
                        <span data-i18n="address" class="qr-detail-label">地址</span>
                        <span id="qrAddress_add"></span>
                    </div>
                    <div class="qr-line">
                        <span data-i18n="phonecompany" class="qr-detail-label">聯絡電話</span>
                        <span id="qrPhone_add"></span>
                    </div>

                    <!-- Line hr -->
                    <div class="qr-section-header">
                        <span data-i18n="detail">詳細資訊</span>
                    </div>

                    <!-- Details -->
                    <div class="qr-detail-row">
                        <span class="qr-detail-label" data-i18n="purpose">拜訪目的：</span>
                        <span id="qrPurpose_add" class="qr-detail-value"></span>
                    </div>
                    <div class="qr-detail-row">
                        <span class="qr-detail-label" data-i18n="date">預約日期：</span>
                        <span id="qrBookingDate_add" class="qr-detail-value"></span>
                    </div>
                    <div class="qr-detail-row">
                        <span class="qr-detail-label" data-i18n="time">預約時間：</span>
                        <span id="qrBookingTime_add" class="qr-detail-value"></span>
                    </div>
                    <div class="qr-detail-row">
                        <span class="qr-detail-label" data-i18n="meetpeople">拜訪對象：</span>
                        <span id="qrMeetPeople_add" class="qr-detail-value"></span>
                    </div>
                    <%--<div class="qr-detail-row">
                        <span class="qr-detail-label indam" data-i18n="room">會議室：</span>
                        <span id="qrRoom" class="qr-detail-value"></span>
                    </div>--%>
                    <%--<div class="qr-detail-row">
                        <span class="qr-detail-label" data-i18n="status">狀態：</span>
                        <span id="qrStatus" class="qr-detail-value text-blue"></span>
                    </div>--%>
                    <div class="qr-detail-row">
                        <span class="qr-detail-label" data-i18n="otherpeople">同行人員</span>
                        (<span class="indam" id="qrParticipantCount_add"></span>)
                        <span id="qrParticipantList_add" class="qr-detail-value"></span>
                    </div>

                    <!-- (svg success) -->
                    <div
                        class="success-check"
                        aria-label="Booking created successfully">
                        <!-- SVG check xanh -->
                        <svg
                            width="104"
                            height="104"
                            viewBox="0 0 100 100"
                            focusable="false"
                            aria-hidden="true">
                            <circle cx="50" cy="50" r="45" fill="#28a745" />
                            <path
                                d="M28 52 L44 66 L72 36"
                                fill="none"
                                stroke="#fff"
                                stroke-width="8"
                                stroke-linecap="round"
                                stroke-linejoin="round" />
                        </svg>
                        <div class="success-text">
                            <span data-i18n="txtsuccess">申請成功</span>
                        </div>
                        <!-- hoặc “申請已送出” -->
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
                    <img src="images/ceasar.png" alt="Ceasar Logo" />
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

        <!-- Modal > Send mail -->
        <script>

            // PHẢI là global để .NET gọi được
            window.showEmailPreviewModal = function (newStatusText) {

                // Kiểm tra i18next đã khởi tạo xong chưa
                if (!window.i18next || !i18next.isInitialized) {
                    console.warn("i18next chưa sẵn sàng, đợi 100ms...");
                    setTimeout(function () {
                        showEmailPreviewModal(newStatusText);
                    }, 100);
                    return;
                }

                const modal = document.getElementById("qrModal");

                // Fill data to modal send email

                // Applicant
                //const visitorName = document.getElementById("txtCusname").value;
                //document.getElementById("<%= txtCreateBy.ClientID %>").value;

                document.getElementById("qrVisitorName").textContent = document.getElementById("<%= txtCusname.ClientID %>").value;

                // Booking code
                document.getElementById("qrBookingCode").textContent =
                    document.getElementById("<%= txtID.ClientID %>").textContent;

                // Status of booking
                document.getElementById("qrStatusChange").textContent =
                    i18next.t("statusConfirm");

                // Company name (Cesar) 
                //document.getElementById("qrCompanyName").textContent = "CÔNG TY CỔ PHẦN THIẾT BỊ VỆ SINH CAESAR VIỆT NAM";
                document.getElementById("qrCompanyName").textContent = '<%= ConfigurationManager.AppSettings["Company:Name"] %>';


                // Company address (Ceasar)
                //document.getElementById("qrAddress").textContent =
                //    "KHU CÔNG NGHIỆP NHƠN TRẠCH 1, XÃ NHƠN TRẠCH, TỈNH ĐỒNG NAI";
                document.getElementById("qrAddress").textContent = '<%= ConfigurationManager.AppSettings["Company:Address"] %>';

                // Company phone (Ceasar)
                //document.getElementById("qrPhone").textContent = "0251 3569 090";
                document.getElementById("qrPhone").textContent = '<%= ConfigurationManager.AppSettings["Company:Phone"] %>';

                // Purpose of booking
                document.getElementById("qrPurpose").textContent =
                    document.getElementById("<%= txtPurpose.ClientID %>").value;

                // Booking date
                const dateStr = document
                    .getElementById("<%= dtDate.ClientID %>")
                    .value.replace(/-/g, "/");
                document.getElementById("qrBookingDate").textContent = dateStr;

                // Booking time
                const timeStr =
                    document.getElementById("<%= tmStart.ClientID %>").value +
                  " - " +
                  document.getElementById("<%= tmEnd.ClientID %>").value;
                document.getElementById("qrBookingTime").textContent = timeStr;

                // Want to meet people:
                document.getElementById("qrMeetPeople").textContent =
                    document.getElementById("<%= txtMeetPeople.ClientID %>").value;

                // New staus
                document.getElementById("qrStatus").textContent = newStatusText;

                // Participant (who go with)
                const names = Array.from(
                    document.querySelectorAll('#<%= participantsContainer.ClientID %> input[name="participant_name"]'))
                    .map((i) => i.value)
                    .filter(Boolean);
                document.getElementById("qrParticipantCount").textContent =
                    (names.length || 0) + "";
                if (names.length > 0) {
                    document.getElementById("qrParticipantList").textContent =
                        names.length ? names.join(", ") : "";
                }

                // QR code
                const bookingCode = document.getElementById("<%= txtID.ClientID %>").textContent;

                const infoUrl =
                    window.location.origin +
                    getAppBasePath() +
                    "Booking_info.aspx?id=" +
                    encodeURIComponent(bookingCode);

                const basePath = getAppBasePath();

                document.getElementById("qrImg").src =
                    basePath +
                    "qrcode.ashx?t=" +
                    encodeURIComponent(infoUrl) +
                    "&s=200";


                // confirm date & time
                document.getElementById("qrCodeCaption").textContent =
                    dateStr +
                    " " + document.getElementById("<%= tmStart.ClientID %>").value +
              "~" + document.getElementById("<%= tmEnd.ClientID %>").value;

                // Mở modal
                modal.style.display = "flex";
            };
        </script>

        <!-- Mail confirm -->
        <script>
            document.addEventListener("DOMContentLoaded", function () {
                const sendButton = document.getElementById("btnPreviewSend");
                if (!sendButton) return;

                function toAbs(path) {
                    const base = window.location.origin + '<%= ResolveUrl("~") %>';
                    return base.replace(/\/+$/, "") + "/" + path.replace(/^\/+/, "");
                }

                sendButton.addEventListener("click", function () {
                    const spinner = sendButton.querySelector(".spinner-border");
                    sendButton.disabled = true;
                    spinner.style.display = "inline-block";

                    // Info of our company
                    //const company = "CÔNG TY CỔ PHẦN THIẾT BỊ VỆ SINH CAESAR VIỆT NAM";
                    //const address = "KHU CÔNG NGHIỆP NHƠN TRẠCH 1, XÃ NHƠN TRẠCH, TỈNH ĐỒNG NAI";
                    //const phone = "0251 3569 090";
                    const company = '<%= ConfigurationManager.AppSettings["Company:Name"] %>';
                    const address = '<%= ConfigurationManager.AppSettings["Company:Address"] %>';
                    const phone   = '<%= ConfigurationManager.AppSettings["Company:Phone"] %>';

                    //info of booking
                    const recipientName = document.getElementById("<%= txtCusname.ClientID %>").value;
                    const bookingCode = document.getElementById("<%= txtID.ClientID %>").textContent;
                    const statusText = document.getElementById("qrStatus").textContent;
                    const purpose = document.getElementById("<%= txtPurpose.ClientID %>").value;
                    const dateStr = document.getElementById("<%= dtDate.ClientID %>").value.replace(/-/g, "/");
                    const timeStr = document.getElementById("<%= tmStart.ClientID %>").value + " ~ " +
                        document.getElementById("<%= tmEnd.ClientID %>").value;
                    const meetPeople = document.getElementById("<%= txtMeetPeople.ClientID %>").value;
                    <%--const room = document.getElementById("<%= ddlRoom.ClientID %>").value;--%>
                    //const room = "A1.28.07";


                    const names = Array.from(document.querySelectorAll('#<%= participantsContainer.ClientID %> input[name="participant_name"]'))
                        .map((x) => x.value).filter(Boolean);
                    const participantCount = names.length;
                    const participantList = names.length ? names.join(", ") : "";

                    //const baseUrl = window.location.origin + '<%= ResolveUrl("~") %>';
                    //const logoUrl = "https://www.erpking.com.tw/images/logo.png";
                    const baseUrl =
                        window.location.origin +
                        window.location.pathname.substring(
                            0,
                            window.location.pathname.lastIndexOf("/") + 1
                        );


                    //const infoUrl = baseUrl + "Booking_info.aspx?id=" + encodeURIComponent(bookingCode);
                    //const qrUrl = baseUrl + "qrcode.ashx?t=" + encodeURIComponent(infoUrl) + "&s=200";

                    const infoUrl =
                        baseUrl +
                        "Booking_info.aspx?id=" +
                        encodeURIComponent(bookingCode);

                    const qrUrl =
                        baseUrl +
                        "qrcode.ashx?t=" +
                        encodeURIComponent(infoUrl) +
                        "&s=200";


                const qrCaption = dateStr + " " + document.getElementById("<%= tmStart.ClientID %>").value +
                    "~" + document.getElementById("<%= tmEnd.ClientID %>").value;


                // Get list who go with
                const participants = Array.from(document.querySelectorAll("#<%= participantsContainer.ClientID %> .participant-row"))
                    .map((row) => ({
                        name: (
                            row.querySelector('input[name="participant_name"]')?.value ||
                            ""
                        ).trim(),
                        email: (
                            row.querySelector('input[name="participant_email"]')?.value ||
                            ""
                        ).trim(),
                    }))
                    .filter((p) => p.email);

                // packed json to payload
                const payload = {
                    To: document.getElementById("<%= txtEmail.ClientID %>").value,
                    ToName: recipientName,
                    //Subject: "Cập nhật trạng thái Đặt lịch #" + bookingCode,
                    Subject: i18next.t("subjectmail") + " #" + bookingCode,


                    RecipientName: recipientName,
                    BookingCode: bookingCode,
                    StatusText: statusText,
                    Company: company,
                    Address: address,
                    Phone: phone,
                    Purpose: purpose,
                    DateStr: dateStr,
                    TimeStr: timeStr,
                    MeetPeople: meetPeople,
                    //Room:             room,
                    ParticipantCount: participantCount,
                    ParticipantList: participantList,
                    //LogoUrl:          logoUrl,
                    //QrImageUrl:       qrUrl,
                    InfoUrl: infoUrl,
                    QrCaption: qrCaption,
                    Participants: participants,
                    SendMode: "bcc", // 'to' | 'cc' | 'bcc'  (tuỳ bạn)

                    BaseUrl: baseUrl,

                    Lang: i18next.language // send lang to backend to set in send mail
                };

                // Call function send email
                $.ajax({
                    type: "POST",
                    //url: '<%= ResolveUrl("~/Booking_detail.aspx/SendConfirmEmail") %>',
                    url: getAppBasePath() + "Booking_detail.aspx/SendConfirmEmail",

                  contentType: "application/json; charset=utf-8",
                  dataType: "json",
                  data: JSON.stringify({ p: payload }),
                  //timeout: 15000, // 45s
                  success: function () {
                      //alert("郵件已成功發送");
                      alert(i18next.t("alert.emailSent"));
                      //window.location = '<%= ResolveUrl("~/Booking_list.aspx") %>';
                      window.location = getAppBasePath() + "Booking_list.aspx";

                  },
                  error: function (xhr) {
                      //let msg = "發送郵件失敗";
                      let msg = i18next.t("alert.emailFailed");
                      try {
                          const j = JSON.parse(xhr.responseText);
                          if (j && j.Message) msg += ":\n" + j.Message;
                      } catch {
                          msg += ":\n" + (xhr.responseText || "");
                      }
                      alert(msg);
                      sendButton.disabled = false;
                      spinner.style.display = "none";
                  },
              });
            });
            });
        </script>

        <!-- Mail cancel -->
        <script>
            // Gửi mail hủy ngay sau khi server cập nhật trạng thái thành Cancelled
            function sendCancelEmailNow() {
                // wait for i18next load finish
                if (!window.i18next || !i18next.isInitialized) {
                    console.warn("waiting 100ms for library i18next loaded...");
                    setTimeout(sendCancelEmailNow, 100);
                    return;
                }

              const recipientName = document.getElementById("<%= txtCreateBy.ClientID %>").value;
                const bookingCode = document.getElementById("<%= txtID.ClientID %>").textContent;
                const statusText = i18next.t("sttcancel");
              //const company = "CÔNG TY CỔ PHẦN THIẾT BỊ VỆ SINH CAESAR VIỆT NAM"; 
              //const address = "KHU CÔNG NGHIỆP NHƠN TRẠCH 1, XÃ NHƠN TRẠCH, TỈNH ĐỒNG NAI";
              //  const phone = "0251 3569 090";
                const company = '<%= ConfigurationManager.AppSettings["Company:Name"] %>';
                const address = '<%= ConfigurationManager.AppSettings["Company:Address"] %>';
                const phone = '<%= ConfigurationManager.AppSettings["Company:Phone"] %>';
              const purpose = document.getElementById("<%= txtPurpose.ClientID %>").value;
              const dateStr = document.getElementById("<%= dtDate.ClientID %>").value.replace(/-/g, "/");
              const timeStr = document.getElementById("<%= tmStart.ClientID %>").value +
                                " ~ " +  document.getElementById("<%= tmEnd.ClientID %>").value;
              const meetPeople = document.getElementById("<%= txtMeetPeople.ClientID %>").value;

              <%--const names = Array.from(document.querySelectorAll('#<%= participantsContainer.ClientID %> input[name="participant_name"]'))
                                    .map((x) => x.value).filter(Boolean);
              const participantCount = names.length;
              const participantList = names.length ? names.join(", ") : "";

              // Lấy danh sách người đi cùng
              const participants = Array.from(document.querySelectorAll("#<%= participantsContainer.ClientID %> .participant-row"))
                  .map((row) => ({
                      name: (
                          row.querySelector('input[name="participant_name"]')?.value || ""
                      ).trim(),
                      email: (
                          row.querySelector('input[name="participant_email"]')?.value ||
                          ""
                      ).trim(),
                  }))
                  .filter((p) => p.email);--%>

              const payload = {
                  To: document.getElementById("<%= txtEmail.ClientID %>").value,
                  ToName: recipientName,
                  //Subject: "通知取消預約 #" + bookingCode,
                  Subject: i18next.t("subjectcancel") + " #" + bookingCode,


                  RecipientName: recipientName,
                  BookingCode: bookingCode,
                  StatusText: statusText,
                  Company: company,
                  Address: address,
                  Phone: phone,
                  Purpose: purpose,
                  DateStr: dateStr,
                  TimeStr: timeStr,
                  MeetPeople: meetPeople,
                  //ParticipantCount: participantCount,
                  //ParticipantList: participantList,
                  // mới thêm:
                  //Participants: participants, // [{name,email},...]
                  SendMode: "bcc", // 'to' | 'cc' | 'bcc'  (tuỳ bạn)
                  Lang: i18next.language
              };

              $.ajax({
                  type: "POST",
                  //url: '<%= ResolveUrl("~/Booking_detail.aspx/SendCancelEmail") %>',
                  url: getAppBasePath() + "Booking_detail.aspx/SendCancelEmail",

              contentType: "application/json; charset=utf-8",
              dataType: "json",
              data: JSON.stringify({ p: payload }),
              success: function () {
                  //alert("已寄出取消通知");
                  alert(i18next.t("alert.emailSent"));
                  //window.location = '<%= ResolveUrl("Booking_list.aspx") %>';
                  window.location = getAppBasePath() + "Booking_list.aspx";

              },
              error: function (xhr) {
                  //let msg = "寄送取消通知失敗";
                  let msg = i18next.t("alert.emailFailed");
                  try {
                      const j = JSON.parse(xhr.responseText);
                      if (j && j.Message) msg += ":\n" + j.Message;
                  } catch { }
                  alert(msg);
                  // Có thể vẫn redirect để quay lại danh sách
                  window.location = '<%= ResolveUrl("Booking_list.aspx") %>';
              },
          });
            }
        </script>

    </form>

    <uc1:WUC_BottomJs runat="server" ID="WUC_BottomJs" />

    <asp:Literal ID="litBookingData" runat="server" />


    <!--This script combine all date&time was selected to handle conflict-->
    <script>
        (function buildByDate() {
            // Nếu backend đã bơm sẵn __pendingByDate thì giữ nguyên.
            if (window.__pendingByDate) return;

            const src = window.__pendingBookings || {};
            const byDate = {}; // { 'yyyy-MM-dd': [[sMin,eMin], ...] }

            // Gom tất cả phòng vào cùng 1 ngày
            Object.keys(src).forEach(room => {
                const days = src[room] || {};
                Object.keys(days).forEach(ymd => {
                    (byDate[ymd] ||= []).push(...days[ymd]);
                });
            });

            // Merge các đoạn chồng lắp theo từng ngày
            function mergeRanges(ranges) {
                ranges.sort((a, b) => a[0] - b[0]);
                const out = [];
                for (const [s, e] of ranges) {
                    if (!out.length || s > out[out.length - 1][1]) out.push([s, e]);
                    else out[out.length - 1][1] = Math.max(out[out.length - 1][1], e);
                }
                return out;
            }
            Object.keys(byDate).forEach(ymd => byDate[ymd] = mergeRanges(byDate[ymd]));

            window.__pendingByDate = byDate;
        })();
    </script>


    <!-- Keep data of participant before postback-->
    <script>
        function packParticipants() {
            const rows = document.querySelectorAll(
                "#participantsContainer .participant-row"
            );
            const data = Array.from(rows)
                .map((r) => {
                    const name =
                        r.querySelector('input[name="participant_name"]')?.value.trim() ||
                        "";
                    const email =
                        r
                            .querySelector('input[name="participant_email"]')
                            ?.value.trim() || "";
                    return { name, email };
                })
                .filter((x) => x.name || x.email); // bỏ dòng trống

            document.getElementById("hidParticipants").value = JSON.stringify(data);
            return true; // cho phép postback tiếp tục
        }
    </script>


    <!-- Handle choose pickup date & time -->
    <script>
        document.addEventListener("DOMContentLoaded", function () {
            const dtDate = document.getElementById("dtDate");
            const dtDatePicker = document.getElementById("dtDatePicker");
            const tmStart = document.getElementById("tmStart");
            const tmEnd = document.getElementById("tmEnd");
            const tmStartPicker = document.getElementById("tmStartPicker");
            const tmEndPicker = document.getElementById("tmEndPicker");
            const roomPolicyRange = document.getElementById("roomPolicyRange");

            if (!dtDate || !dtDatePicker || !tmStart || !tmEnd || !tmStartPicker || !tmEndPicker) {
                return;
            }

            const STEP_MINUTES = 15;
            const SAME_DAY_BUFFER_MINUTES = 30;

            // edit mode: server đã disabled thì chỉ hiển thị dữ liệu backend
            const isEditLocked =
                dtDatePicker.disabled ||
                tmStartPicker.disabled ||
                tmEndPicker.disabled;

            function pad2(n) {
                return String(n).padStart(2, "0");
            }

            function todayStr() {
                const d = new Date();
                return `${d.getFullYear()}-${pad2(d.getMonth() + 1)}-${pad2(d.getDate())}`;
            }

            function nowMinutes() {
                const d = new Date();
                return d.getHours() * 60 + d.getMinutes();
            }

            function timeToMinutes(t) {
                if (!t) return null;
                const m = /^(\d{1,2}):(\d{2})(?::\d{2})?$/.exec(String(t).trim());
                if (!m) return null;
                const h = +m[1];
                const mi = +m[2];
                if (h < 0 || h > 23 || mi < 0 || mi > 59) return null;
                return h * 60 + mi;
            }

            function minutesToTime(minutes) {
                const h = Math.floor(minutes / 60);
                const m = minutes % 60;
                return `${pad2(h)}:${pad2(m)}`;
            }

            function ceilToStep(minutes, step) {
                return Math.ceil(minutes / step) * step;
            }

            function dispatchChange(el) {
                el.dispatchEvent(new Event("input", { bubbles: true }));
                el.dispatchEvent(new Event("change", { bubbles: true }));
            }

            function parsePolicyRange() {
                const text = (roomPolicyRange?.textContent || "").trim();
                const match = text.match(/(\d{2}:\d{2})\s*[–-]\s*(\d{2}:\d{2})/);

                if (match) {
                    return {
                        open: timeToMinutes(match[1]),
                        close: timeToMinutes(match[2])
                    };
                }

                return {
                    open: timeToMinutes("08:00"),
                    close: timeToMinutes("17:00")
                };
            }

            function getBookedSegmentsByDate(ymd) {
                const segs = (window.__pendingByDate && window.__pendingByDate[ymd]) || [];
                return [...segs]
                    .filter(x => Array.isArray(x) && x.length >= 2)
                    .map(x => [Number(x[0]), Number(x[1])])
                    .filter(x => !Number.isNaN(x[0]) && !Number.isNaN(x[1]))
                    .sort((a, b) => a[0] - b[0]);
            }

            function overlapsPoint(minute, seg) {
                return minute >= seg[0] && minute < seg[1];
            }

            function nextBoundary(startMinute, closeMinute, segs) {
                for (const [s, e] of segs) {
                    if (startMinute < s) return s;
                }
                return closeMinute;
            }

            function firstAvailableStart(baseMin, closeMinute, segs) {
                let cur = ceilToStep(baseMin, STEP_MINUTES);

                while (cur <= closeMinute - STEP_MINUTES) {
                    let moved = false;

                    for (const [s, e] of segs) {
                        if (overlapsPoint(cur, [s, e])) {
                            cur = ceilToStep(e, STEP_MINUTES);
                            moved = true;
                            break;
                        }
                    }

                    if (moved) continue;

                    const boundary = nextBoundary(cur, closeMinute, segs);
                    if (boundary >= cur + STEP_MINUTES) {
                        return cur;
                    }

                    cur += STEP_MINUTES;
                }

                return null;
            }

            function buildStartOptions(selectedDate, resetValue) {
                const policy = parsePolicyRange();
                const segs = getBookedSegmentsByDate(selectedDate);

                let baseMin = policy.open;
                if (selectedDate === todayStr()) {
                    baseMin = Math.max(baseMin, nowMinutes() + SAME_DAY_BUFFER_MINUTES);
                }
                baseMin = ceilToStep(baseMin, STEP_MINUTES);

                tmStartPicker.innerHTML = "";

                for (let cur = baseMin; cur <= policy.close - STEP_MINUTES; cur += STEP_MINUTES) {
                    if (segs.some(seg => overlapsPoint(cur, seg))) {
                        continue;
                    }

                    const boundary = nextBoundary(cur, policy.close, segs);
                    if (boundary < cur + STEP_MINUTES) {
                        continue;
                    }

                    const value = minutesToTime(cur);
                    const opt = document.createElement("option");
                    opt.value = value;
                    opt.textContent = value;
                    tmStartPicker.appendChild(opt);
                }

                if (resetValue) {
                    tmStart.value = "";
                }

                const values = [...tmStartPicker.options].map(o => o.value);

                if (tmStart.value && values.includes(tmStart.value)) {
                    tmStartPicker.value = tmStart.value;
                } else if (values.length > 0) {
                    tmStartPicker.value = values[0];
                    tmStart.value = values[0];
                } else {
                    tmStart.value = "";
                }
            }

            function buildEndOptions(selectedDate, resetValue) {
                const policy = parsePolicyRange();
                const segs = getBookedSegmentsByDate(selectedDate);
                const sv = timeToMinutes(tmStart.value);

                tmEndPicker.innerHTML = "";

                if (sv == null) {
                    tmEnd.value = "";
                    return;
                }

                const boundary = nextBoundary(sv, policy.close, segs);
                const endMin = ceilToStep(sv + STEP_MINUTES, STEP_MINUTES);
                const endMax = boundary;

                if (endMin > endMax) {
                    tmEnd.value = "";
                    return;
                }

                for (let cur = endMin; cur <= endMax; cur += STEP_MINUTES) {
                    const value = minutesToTime(cur);
                    const opt = document.createElement("option");
                    opt.value = value;
                    opt.textContent = value;
                    tmEndPicker.appendChild(opt);
                }

                if (resetValue) {
                    tmEnd.value = "";
                }

                const values = [...tmEndPicker.options].map(o => o.value);

                if (tmEnd.value && values.includes(tmEnd.value)) {
                    tmEndPicker.value = tmEnd.value;
                } else if (values.length > 0) {
                    tmEndPicker.value = values[0];
                    tmEnd.value = values[0];
                } else {
                    tmEnd.value = "";
                }
            }

            function applyDateRules() {
                const minDate = todayStr();
                dtDate.min = minDate;

                if (!dtDate.value || dtDate.value < minDate) {
                    dtDate.value = minDate;
                }

                if (dtDatePicker._flatpickr) {
                    dtDatePicker._flatpickr.set("minDate", minDate);
                    dtDatePicker._flatpickr.setDate(dtDate.value, false);
                }
            }

            function fullRefreshByDate(resetValues) {
                applyDateRules();

                const selectedDate = dtDate.value || todayStr();
                buildStartOptions(selectedDate, resetValues);
                buildEndOptions(selectedDate, resetValues);

                dispatchChange(dtDate);
                if (tmStart.value) dispatchChange(tmStart);
                if (tmEnd.value) dispatchChange(tmEnd);
            }

            function buildEditModeDisplay() {
                if (dtDate.value && dtDatePicker._flatpickr) {
                    dtDatePicker._flatpickr.setDate(dtDate.value, false);
                }

                tmStartPicker.innerHTML = "";
                if (tmStart.value) {
                    const opt = document.createElement("option");
                    opt.value = tmStart.value;
                    opt.textContent = tmStart.value;
                    tmStartPicker.appendChild(opt);
                    tmStartPicker.value = tmStart.value;
                }

                tmEndPicker.innerHTML = "";
                if (tmEnd.value) {
                    const opt = document.createElement("option");
                    opt.value = tmEnd.value;
                    opt.textContent = tmEnd.value;
                    tmEndPicker.appendChild(opt);
                    tmEndPicker.value = tmEnd.value;
                }
            }

            flatpickr("#dtDatePicker", {
                dateFormat: "Y-m-d",
                disableMobile: true,
                defaultDate: dtDate.value || todayStr(),
                minDate: todayStr(),
                clickOpens: !isEditLocked,
                onChange: function (selectedDates, dateStr) {
                    if (isEditLocked) return;

                    dtDate.value = dateStr;
                    fullRefreshByDate(true); // đổi ngày => reset start/end theo ngày mới
                }
            });

            if (isEditLocked) {
                buildEditModeDisplay();
                return;
            }

            tmStartPicker.addEventListener("change", function () {
                tmStart.value = tmStartPicker.value;
                buildEndOptions(dtDate.value, true); // đổi start => reset end theo slot mới
                dispatchChange(tmStart);
                if (tmEnd.value) dispatchChange(tmEnd);
            });

            tmEndPicker.addEventListener("change", function () {
                tmEnd.value = tmEndPicker.value;
                dispatchChange(tmEnd);
            });

            if (!dtDate.value) {
                dtDate.value = todayStr();
            }

            fullRefreshByDate(true);
        });
    </script>

</body>
</html>

<%--handle pickup date time for ui--%>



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
                loadPath: "locales/{{lng}}/Booking_detail.json",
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
    }
</script>

<!-- Dropdown CHANGE language -->
<script>

    //$("#languageSelect").on("change", function () {
    //    var selectedLang = $(this).val();
    //    i18next.changeLanguage(selectedLang, updateContent);

    //    // 🔹 Lưu ngôn ngữ vào cookie, ví dụ tồn tại 30 ngày
    //    document.cookie =
    //        "lang=" + selectedLang + "; path=/; max-age=" + 60 * 60 * 24 * 30;
    //});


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

<!--//-- just can check 1 checkbox-->
<script>
    document.addEventListener("DOMContentLoaded", function () {
        const cCancel = document.getElementById("<%= chkCancel.ClientID %>");
        const cDone = document.getElementById("<%= chkDone.ClientID %>");


      if (cCancel && cDone) {
          cCancel.addEventListener("change", (e) => {
              if (e.target.checked) cDone.checked = false;
          });
          cDone.addEventListener("change", (e) => {
              if (e.target.checked) cCancel.checked = false;
          });
        }


  });
</script>



<!-- Handle add mode -->

<!-- Setup worktime -->
<script>
    // HH:mm (24h).
    window.__workWindow = { open: '08:00', close: '17:00' };
</script>



<!-- Handle add participate -->
<script>
    document.addEventListener("DOMContentLoaded", function () {
        // 1. Lấy ra các đối tượng cần thao tác
        const addBtn = document.getElementById("addParticipantBtn");
        const container = document.getElementById("participantsContainer");

        // 2. Gắn sự kiện "click" cho nút thêm
        addBtn.addEventListener("click", function () {
            // 3. Tạo một thẻ div mới cho mỗi dòng
            const newRow = document.createElement("div");
            // Thêm class 'form-row' để có khoảng cách và 'participant-row' để định danh
            newRow.className = "form-row participant-row";

            // 4. Tạo nội dung HTML cho dòng mới
            //    - Dùng thẻ <input> tiêu chuẩn, không dùng <asp:TextBox>
            //    - Đặt thuộc tính 'name' để server có thể nhận dữ liệu khi form được gửi đi
            //    - Thêm một icon xóa với class 'remove-participant-btn'
            newRow.innerHTML = `
    <div style="width: 110px; flex-shrink: 0;"></div> <!-- Div rỗng để căn lề -->
    <input type="text" name="participant_name" class="form-control w-160" placeholder="姓名" data-i18n="[Placeholder]name2" required>
    <input type="email" name="participant_email" class="form-control w-240 participant-email" placeholder="E-mail" data-i18n="[Placeholder]email2">
    <span class="text-danger email-warning" style="display:none;">
            Email format is invalid or duplicated
        </span>
    <!-- THAY ĐỔI Ở DÒNG NÀY: fa-circle-xmark -> fa-times-circle -->
    <i class="fa fa-times-circle text-danger remove-participant-btn" style="cursor:pointer; font-size: 1.2rem; align-self: center;" title="移除此人員"></i>
`;

            // 5. Thêm dòng mới vào trong container
            container.appendChild(newRow);
        });

        // 3. Gắn sự kiện "click" cho container để xử lý nút XÓA (Event Delegation)
        container.addEventListener("click", function (event) {
            // Kiểm tra xem phần tử được click có class 'remove-participant-btn' không
            if (event.target.classList.contains("remove-participant-btn")) {
                // Nếu đúng, tìm 'cha' gần nhất có class 'participant-row' và xóa nó đi
                const rowToRemove = event.target.closest(".participant-row");
                if (rowToRemove) {
                    rowToRemove.remove();
                }
            }
        });
    });
</script>

<!-- Format Email & Warning -->
<script>
    document.addEventListener("DOMContentLoaded", function () {

        const submitBtn = document.getElementById("btnSubmit");
        const mainEmailInput = document.getElementById("txtEmail");

        const emailRegex = /^[^\s@]+@[^\s@]+\.[^\s@]{2,}$/;

        function setSubmitEnabled(enabled) {
            submitBtn.disabled = !enabled;
            submitBtn.classList.toggle("disabled", !enabled);
        }

        function validateAllEmails() {
            let isValid = true;

            // ===== 0. VALIDATE EMAIL CHÍNH (⭐ ADD) =====
            const mainEmail = mainEmailInput?.value.trim().toLowerCase() || "";
            const mainWarning = mainEmailInput
                ?.closest(".form-row")
                ?.querySelector(".email-warning");

            if (mainWarning) {
                mainWarning.style.display = "none";
            }
            mainEmailInput.setCustomValidity("");

            if (mainEmail !== "" && !emailRegex.test(mainEmail)) {
                if (mainWarning) {
                    //mainWarning.textContent = "Email format is invalid";
                    mainWarning.textContent = i18next.t("email.invalid");
                    mainWarning.style.display = "block";
                }
                mainEmailInput.setCustomValidity("Invalid email");
                isValid = false;
            }

            // ===== 1. EMAIL NGƯỜI ĐI CÙNG =====
            const participantInputs = document.querySelectorAll(".participant-email");
            const emailSet = new Set();

            participantInputs.forEach(input => {
                const val = input.value.trim().toLowerCase();
                const warning = input.parentElement.querySelector(".email-warning");

                if (warning) warning.style.display = "none";
                input.setCustomValidity("");

                if (val === "") return;

                if (!emailRegex.test(val)) {
                    //warning.textContent = "Email format is invalid";
                    warning.textContent = i18next.t("email.invalid");

                    warning.style.display = "block";
                    input.setCustomValidity("Invalid email");
                    isValid = false;
                    return;
                }

                if (mainEmail && val === mainEmail) {
                    //warning.textContent = "Email duplicated with main contact";
                    warning.textContent = i18next.t("email.duplicated");

                    warning.style.display = "block";
                    input.setCustomValidity("Duplicate email");
                    isValid = false;
                    return;
                }

                if (emailSet.has(val)) {
                    //warning.textContent = "Duplicated email";
                    warning.textContent = i18next.t("email.duplicated2");
                    warning.style.display = "block";
                    input.setCustomValidity("Duplicate email");
                    isValid = false;
                    return;
                }

                emailSet.add(val);
            });

            setSubmitEnabled(isValid);
            return isValid;
        }


        // ===== Realtime validate =====
        document.addEventListener("input", function (e) {
            if (
                e.target.id === "txtEmail" ||
                e.target.classList.contains("participant-email")
            ) {
                validateAllEmails();
            }
        });

        // ===== Khi xóa participant =====
        document.addEventListener("click", function (e) {
            if (e.target.classList.contains("remove-participant-btn")) {
                setTimeout(validateAllEmails, 0);
            }
        });

        // init
        validateAllEmails();
    });
</script>  

<!-- Handle change the location of span greeting depend on language -->
<script>
    function updateGreetingOrderInModal(modalId, lang) {
        const modal = document.getElementById(modalId);
        if (!modal) return;

        const line = modal.querySelector('.qr-line'); // ✅ chỉ trong modal này
        if (!line) return;

        const welcomeSpan = line.querySelector('[data-i18n="welcome"]');
        if (!welcomeSpan) return;

        // name span khác nhau theo modal
        const nameSpan = modal.querySelector(modalId === "qrModal" ? "#qrVisitorName" : "#qrVisitorName_add");
        if (!nameSpan) return;

        if (lang === "zh") line.insertBefore(nameSpan, welcomeSpan);
        else line.insertBefore(welcomeSpan, nameSpan);
    }

</script>

