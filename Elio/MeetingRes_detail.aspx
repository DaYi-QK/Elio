<%@ Page Language="C#" AutoEventWireup="true" CodeFile="MeetingRes_detail.aspx.cs" Inherits="MeetingRes_detail" %>

<%@ Register Src="~/WUC_Style.ascx" TagPrefix="uc1" TagName="WUC_Style" %>
<%@ Register Src="~/WUC_BottomJs.ascx" TagPrefix="uc1" TagName="WUC_BottomJs" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title>Caesar - 預約申請</title>
      
    <link id="favicon_link" rel="icon" type="image/x-icon" runat="server" />

    <uc1:WUC_Style runat="server" ID="WUC_Style" />

    <script src="https://kit.fontawesome.com/9a5346670e.js" crossorigin="anonymous"></script>

    <!-- multi language -->
    <script src="https://unpkg.com/jquery@3.6.0/dist/jquery.min.js"></script>
    <script src="https://unpkg.com/i18next@21.6.14/i18next.min.js"></script>
    <script src="https://unpkg.com/jquery-i18next@1.2.1/dist/umd/jquery-i18next.min.js"></script>
    <script src="https://unpkg.com/i18next-http-backend@1.4.5/i18nextHttpBackend.min.js"></script>
    <!-- /multi language -->

    <!--css page-->
     <style>
        html, body, form {
            height: 100%;
        }

        .container-fluid.h-100 {
            height: 100% !important;
        }

        .wrapper, .wrap-right, .card.cards.card-inner {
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
            gap: .75rem;
            margin-bottom: .75rem;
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
            border: 1px solid rgba(0,0,0,.2);
            border-radius: .375rem;
            background: #fff;
            line-height: 1;
        }

        .action-bar {
            display: flex;
            gap: .5rem;
            margin-left: auto;
        }

        .btn-blue, .btn-red {
            display: inline-flex;
            align-items: center;
            justify-content: center;
            padding: .45rem 1rem;
            font-weight: 700;
            border-radius: .375rem;
            border: 1px solid transparent;
            color: #000;
        }

        .btn-blue {
            background: rgba(13,110,253,.5);
            border-color: rgba(13,110,253,.7);
        }

        .btn-red {
            background: rgba(220,53,69,.5);
            border-color: rgba(220,53,69,.7);
        }

        .btn-blue:hover {
            background: rgba(13,110,253,.7);
        }

        .btn-red:hover {
            background: rgba(220,53,69,.7);
        }

        .block-title {
            font-weight: 700;
            margin: 1rem 0 .5rem;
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
            .w-240, .w-200, .w-160, .w-120 {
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

        /*.ddl-lock {
            pointer-events: none;
            background-color: #e9ecef;
        }*/

        input[readonly] {
            background-color: #f1f3f5;
            cursor: not-allowed;
        }

        .lblong {
            cursor: pointer;
            color: blue;
            text-decoration: underline;
        }

        .indam {
            font-weight: bold;
        }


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
    </style>

    <!--css cho div qrcode-->
    <style>
        .form-qr-grid {
            display: grid;
            grid-template-columns: minmax(0,1fr) 320px; /* trái = form, phải = QR 320px */
            column-gap: 16px;
            align-items: start;
        }

        .qr-col {
            justify-self: end;
            align-self: start;
        }

        .qr-box {
            background: #fff;
            border-radius: 12px;
            padding: 10px;
            box-shadow: 0 8px 24px rgba(0,0,0,.08);
        }

        .qr-img {
            display: block;
            width: 100%;
            height: auto;
        }

        @media (max-width: 991.98px) {
            .form-qr-grid {
                display: block;
            }

            .qr-col {
                width: 240px;
                max-width: 60vw;
                margin-left: auto;
                margin-bottom: 12px;
            }
        }
    </style>

    <!-- css for information of customer -->
    <style>
        #info_customer .form-row {
            display: grid;
            grid-template-columns: 120px 240px 140px 240px 140px 240px 150px; /* Tăng cột cuối lên 150px */
            gap: 10px 15px;
            align-items: center;
            margin-bottom: 15px;
        }

        #info_customer .form-label {
            text-align: right;
            white-space: nowrap;
            margin: 0;
        }

            #info_customer .form-label i.fa-asterisk {
                font-size: 8px;
                vertical-align: super;
                margin-right: 3px;
            }

        #info_customer .form-control {
            width: 100%;
        }

        /* Checkbox IsTruck */
        #info_customer .form-check {
            display: flex;
            align-items: center;
            gap: 8px;
            white-space: nowrap;
            margin-left: 0; /* Bỏ margin-left */
        }

            #info_customer .form-check .form-label {
                text-align: left;
                margin: 0;
            }

        #info_customer .form-check-input {
            flex-shrink: 0;
        }

        /* Responsive */
        @media (max-width: 1400px) {
            #info_customer .form-row {
                grid-template-columns: 100px minmax(200px, 1fr) 120px minmax(200px, 1fr) 120px minmax(200px, 1fr) 150px;
            }
        }

        @media (max-width: 1200px) {
            #info_customer .form-row {
                grid-template-columns: 100px 1fr 120px 1fr;
            }

            /* IsTruck xuống hàng riêng */
            #info_customer .form-check {
                grid-column: 1 / -1;
                padding-left: 100px;
            }
        }

        @media (max-width: 768px) {
            #info_customer .form-row {
                grid-template-columns: 100px 1fr;
            }

            #info_customer .form-label {
                text-align: left;
            }

            #info_customer .form-check {
                padding-left: 0;
            }
        }

        /* CSS riêng cho participant rows */
        .participant-row {
            display: flex !important;
            align-items: center !important;
            gap: 0.75rem !important;
            margin-bottom: 0.75rem !important;
            flex-wrap: wrap !important;
            /* Reset grid nếu bị ảnh hưởng */
            grid-template-columns: unset !important;
        }

            .participant-row .w-160 {
                width: 160px !important;
            }

            .participant-row .w-240 {
                width: 240px !important;
            }
    </style>

    <!-- css for modal long-term -->
    <style>
        /* Modal overall */
        .lt-report-modal {
            border-radius: 12px;
            box-shadow: 0 20px 50px rgba(0, 0, 0, 0.25);
            font-size: 15px;
        }

            /* Header */
            .lt-report-modal .modal-header {
                border-bottom: 1px solid #e5e7eb;
                padding: 16px 20px;
            }

            .lt-report-modal .modal-title {
                font-weight: 700;
                display: flex;
                align-items: center;
                gap: 8px;
            }

        .lt-icon {
            font-size: 20px;
        }

        .lt-summary {
            margin-bottom: 16px;
        }

        .lt-row {
            display: flex;
            align-items: center;
            margin-bottom: 8px;
        }

        /* CỘT LABEL */
        .lt-label {
            width: 120px; /* cố định độ rộng */
            text-align: left; /* sát bên phải */
            font-weight: 600;
            color: #333;
            padding-right: 16px; /* tạo khoảng cách với value */
            white-space: nowrap;
        }

        /* CỘT VALUE */
        .lt-value {
            color: #444;
        }

        .lt-table thead {
            background: linear-gradient(135deg,#4facfe,#00f2fe);
        }

            .lt-table thead th {
                /*background: #f8f9fa;*/


                font-weight: 600;
                border-bottom: 1px solid #dee2e6;
            }

        .lt-table th,
        .lt-table td {
            padding: 10px 12px;
            vertical-align: middle;
        }

        .lt-table tbody tr:not(:last-child) {
            border-bottom: 1px solid #f0f0f0;
        }



        .lt-table tfoot {
            background: linear-gradient(135deg,#f5f7fa,#c3cfe2);
        }

            .lt-table tfoot th {
                /*background: #f8f9fa;*/
                font-weight: 700;
                border-top: 1px solid #dee2e6;
            }

        /* Footer */
        .lt-report-modal .modal-footer {
            border-top: 1px solid #e5e7eb;
            padding: 12px;
        }

        .lt-day {
            display: inline-flex; /* 👈 QUAN TRỌNG */
            align-items: center;
            justify-content: center;
            min-width: 36px; /* giống hình cũ */
            height: 28px;
            margin-right: 6px;
            margin-bottom: 4px;
            border-radius: 6px;
            background: #e7f0ff;
            color: #0d6efd;
            font-weight: 600;
            font-size: 14px;
        }
    </style>

    <!-- css for modal long-term | Edit mode -->
    <style>
        /* Tùy chỉnh màu sắc và viền cho bảng Date List */
        .date-list-table {
            width: 100%;
            border-collapse: collapse;
        }

            .date-list-table th,
            .date-list-table td {
                border: 1px solid #ffffff; /* Viền trắng giữa các cột */
                padding: 10px;
                vertical-align: middle;
            }

            /* Header màu xanh đậm */
            .date-list-table thead {
                background-color: #5b9bd5;
                color: white;
            }

            /* Hàng chẵn màu xanh nhạt */
            .date-list-table tbody tr:nth-child(even) {
                background-color: #eaf1f7;
            }

            /* Hàng lẻ màu xanh xám rất nhạt (hoặc trắng) */
            .date-list-table tbody tr:nth-child(odd) {
                background-color: #f4f8fb;
            }

            /* Màu chữ của cột Ngày */
            .date-list-table .date-text {
                color: #285b8a;
                font-weight: bold;
            }

            /* Footer tổng số ngày màu xanh xám */
            .date-list-table tfoot {
                background-color: #d1e0f1;
            }


        /* Review button */
        .btn-review-custom {
            background-color: #99FFFF;
            color: black;
            border: none;
            border-radius: 2px;
            padding: 6px 20px;
        }

            .btn-review-custom:hover {
                background-color: #33FFFF;
                color: black;
            }


        /* Nút xóa màu hồng đỏ */
        .btn-delete-custom {
            background-color: #e44c7f;
            color: white;
            border: none;
            border-radius: 2px;
            padding: 6px 20px;
        }

            .btn-delete-custom:hover {
                background-color: #cc3a68;
                color: white;
            }

        /* Chỉnh size của input radio cho giống ảnh */
        .date-list-table .form-check-input {
            width: 1.2em;
            height: 1.2em;
            margin-top: 0;
            cursor: pointer;
        }


        /* Review button : Status disabled when page load */
        .btn-review-custom:disabled {
            opacity: 0.5; /* Làm mờ đi 50% */
            background-color: #99FFFF !important; /* Bắt buộc giữ lại màu hồng đỏ */
            color: black !important; /* Giữ chữ màu trắng */
            cursor: not-allowed; /* Đổi icon chuột thành dấu cấm khi di chuột vào */
            border: none;
        }


        /* Delete button : Status disabled when page load */
        .btn-delete-custom:disabled {
            opacity: 0.5; /* Làm mờ đi 50% */
            background-color: #e44c7f !important; /* Bắt buộc giữ lại màu hồng đỏ */
            color: white !important; /* Giữ chữ màu trắng */
            cursor: not-allowed; /* Đổi icon chuột thành dấu cấm khi di chuột vào */
            border: none;
        }



        /* ========================================= */
        /* CSS CHO TRẠNG THÁI "ĐÃ HỦY" (CANCELED)    */
        /* ========================================= */

        /* 1. Badge "Đã hủy" */
        .badge-canceled {
            background-color: #DD0000; /* Nền xám nhạt */
            color: white; /* Chữ xám đậm */
            border: 1px solid #dee2e6; /* Viền xám mỏng */
            padding: 4px 8px;
            border-radius: 4px;
            font-size: 12px;
            font-weight: 500;
            display: inline-block;
            white-space: nowrap;
        }

        /* 2. Làm mờ toàn bộ dòng đã hủy và gạch ngang chữ */
        .row-canceled td {
            color: #868e96 !important; /* Chữ xám */
            background-color: #f8f9fa !important; /* Nền xám nhạt */
        }

        /* 3. Tắt style Link của cái ngày đã hủy (Không cho click) */
        .row-canceled .date-text-canceled {
            color: #868e96;
            font-weight: normal; /* Không in đậm nữa */
        }
    </style>

    <!-- css for modal long-term - detail single date | Edit mode -->
    <style>
        /* Tổng thể Modal */
        .lt-report-modal {
            border: none;
            border-radius: 12px;
            box-shadow: 0 10px 30px rgba(0,0,0,0.1);
            overflow: hidden;
        }

        .modal-header {
            background-color: #f8f9fa;
            border-bottom: 1px solid #eee;
            padding: 15px 25px;
        }

        .modal-title {
            font-size: 1.1rem;
            font-weight: 600;
            color: #333;
            display: flex;
            align-items: center;
        }

        .lt-icon {
            margin-right: 10px;
            font-size: 1.2rem;
        }

        /* Label tinh tế hơn */
        .detail-form-label {
            text-align: right;
            font-weight: 500;
            color: #555;
            font-size: 14px;
            padding-top: 8px;
        }

        /* Container cho Input và Icon */
        /*.input-with-icon {
            position: relative;
            width: 100%;
        }

            .input-with-icon i {
                position: absolute;
                right: 12px;
                top: 50%;
                transform: translateY(-50%);
                color: #999;
                pointer-events: none;
                font-size: 14px;
            }*/

        /* Container phải có relative để chứa icon */
        .input-with-icon {
            position: relative;
            display: flex;
            align-items: center;
        }

            /* Đẩy chữ trong input sang trái một chút để không bị icon đè lên chữ */
            .input-with-icon .form-control {
                padding-right: 35px; /* Chừa chỗ cho icon */
            }

            /* Cấu hình cho Icon nổi lên trên và click được */
            .input-with-icon i {
                position: absolute;
                right: 12px; /* Căn lề phải */
                top: 50%; /* Căn giữa theo chiều dọc */
                transform: translateY(-50%);
                z-index: 10; /* QUAN TRỌNG: Đẩy icon nổi lên trên thẻ input */
                cursor: pointer; /* QUAN TRỌNG: Đổi chuột thành hình bàn tay khi rà vào */
                pointer-events: auto; /* QUAN TRỌNG: Cho phép nhận sự kiện click */
                color: #6c757d; /* Màu xám cho icon */
                padding: 5px; /* Tăng diện tích vùng click cho dễ bấm */
            }

                /* Hiệu ứng khi hover vào icon cho sinh động */
                .input-with-icon i:hover {
                    color: #0d6efd; /* Đổi sang màu xanh khi di chuột */
                }

        /* Tùy chỉnh Input chuyên nghiệp */
        .detail-input {
            border-radius: 6px !important;
            border: 1px solid #ddd;
            height: 38px;
            font-size: 14px;
            color: #333;
            transition: all 0.2s ease;
            padding-right: 35px; /* Chừa chỗ cho icon */
        }

            .detail-input:focus {
                border-color: #4472c4;
                box-shadow: 0 0 0 3px rgba(68, 114, 196, 0.1);
                outline: none;
            }

            .detail-input:read-only {
                background-color: #fcfcfc;
            }

        /* Nút bấm hiện đại */
        .btn-save-custom {
            background: linear-gradient(135deg, #4472c4, #355da3);
            color: white;
            border-radius: 6px;
            border: none;
            min-width: 100px;
            font-weight: 500;
            padding: 8px 20px;
            transition: all 0.3s;
        }

            .btn-save-custom:hover {
                background: linear-gradient(135deg, #355da3, #2a4a84);
                transform: translateY(-1px);
                box-shadow: 0 4px 8px rgba(0,0,0,0.1);
                color: white;
            }

        .btn-close-custom {
            background-color: #fff;
            color: #666;
            border: 1px solid #ddd;
            border-radius: 6px;
            min-width: 100px;
            font-weight: 500;
            padding: 8px 20px;
        }

            .btn-close-custom:hover {
                background-color: #f5f5f5;
                color: #333;
            }

        /* Khoảng cách các dòng */
        .modal-body .row {
            margin-bottom: 1.2rem;
        }
    </style>

    <!-- CSS for modal send mail -->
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

                                <!-- 頂部操作列 取消 / 申請 / 儲存-->
                                <div class="d-flex mb-3">
                                    <div class="ms-auto action-bar">

                                        <asp:HiddenField
                                            ID="txtID"
                                            runat="server"
                                            ClientIDMode="Static" />

                                        <a href="MeetingRes_list.aspx" class="btn btn-red" data-i18n="return">取消</a>

                                        <%--<asp:Button ID="btnSubmit" runat="server" ClientIDMode="Static"
                                            Text="儲存" CssClass="btn btn-blue" OnClick="btnSubmit_Click" UseSubmitBehavior="true" 
                                            OnClientClick="showOverlay();"/>--%>

                                        <asp:Button ID="btnSubmit" runat="server" ClientIDMode="Static"
                                            Text="儲存" CssClass="btn btn-blue"
                                            OnClick="btnSubmit_Click"
                                            UseSubmitBehavior="true"
                                            OnClientClick="showOverlay(); return true;" />

                                    </div>
                                </div>

                                <!-- 基本資訊 -->
                                <div class="card border-0 rounded-0 p-3 pt-2" style="background: rgba(255,255,255,.66);">

                                    <!-- GRID 2 CỘT: TRÁI = FIELD, PHẢI = QR -->
                                    <div class="form-qr-grid">

                                        <!-- Cột trái: GIỮ NGUYÊN các field phía trên (tới 外部人員) -->
                                        <div class="form-col-left">

                                            <!-- 會議主題 | txtTopic -->
                                            <div class="form-row">
                                                <label class="form-label"><i class="fa fa-asterisk text-danger"></i><span data-i18n="topic">會議主題</span>：</label>
                                                <asp:TextBox ID="txtTopic" runat="server" ClientIDMode="Static" CssClass="form-control w-240" />

                                                <div id="block_checkbox" runat="server" style="display: flex; gap: 20px;">
                                                    <div class="form-check ms-3">
                                                        <input type="checkbox" id="chkCancel" runat="server" clientidmode="Static" class="form-check-input chk-cancel" />
                                                        <label class="form-check-label text-danger fw-bold" for="chkCancel" style="cursor: pointer" data-i18n="cancel">取消預約</label>
                                                    </div>
                                                    <div class="form-check ms-3">
                                                        <input type="checkbox" id="chkDone" runat="server" clientidmode="Static" class="form-check-input chk-done" />
                                                        <label class="form-check-label fw-bold text-primary" for="chkDone" style="cursor: pointer" data-i18n="done">完成/已確認</label>
                                                    </div>

                                                    <div class="form-check ms-3">
                                                        <input type="checkbox" id="chkSendMail" runat="server" clientidmode="Static" class="form-check-input" />
                                                        <label class="form-check-label fw-bold text-primary" for="chkSendMail" style="cursor: pointer" data-i18n="sendmail">Send Email</label>
                                                    </div>
                                                </div>

                                            </div>

                                            <!-- 會議室 | ddlRoom -->
                                            <div class="form-row">
                                                <label class="form-label"><i class="fa fa-asterisk text-danger"></i><span data-i18n="room">會議室</span>：</label>
                                                <asp:DropDownList ID="ddlRoom" runat="server" ClientIDMode="Static" CssClass="form-select w-200 ddl-lock"></asp:DropDownList>
                                                <%--<asp:HiddenField ID="hdRoomId" runat="server" />--%>

                                                <!-- hint policy cạnh dropdown -->
                                                <span id="roomPolicyHint" runat="server" class="room-hint" style="margin-left: 12px; color: #6c757d; font-size: .875rem; align-self: center; display: none;">
                                                    <span data-i18n="room.hintDays">可用日</span>:
                                                    <span id="roomPolicyDays"></span>
                                                    |
                                                    <span data-i18n="room.hintHours">時段</span>:
                                                    <span id="roomPolicyRange"></span>
                                                </span>

                                                <span id="roomConflictLabel" style="display: none; color: #dc3545; margin-left: 8px; font-size: 13px;"></span>

                                                <!-- Label thay cho Button -->
                                                <label class="btn btn-primary" onclick="openLongTerm()" data-i18n="IsLong" id="lbllongterm" runat="server">
                                                    Nhấn vào đây để mở Modal
                                                </label>


                                            </div>

                                            <!-- 日期與時間 || dtDate, tmStart, tmEnd  -->
                                            <div class="form-row">
                                                <label class="form-label"><i class="fa fa-asterisk text-danger"></i><span data-i18n="datetime">日期與時間</span>：</label>
                                                <div class="d-flex align-items-center gap-2 flex-wrap">
                                                    <div class="d-flex align-items-center gap-2">
                                                        <asp:TextBox ID="dtDate" runat="server" ClientIDMode="Static" TextMode="Date" CssClass="form-control w-200" onkeydown="return false;" />
                                                    </div>
                                                    <div class="d-flex align-items-center gap-2">
                                                        <asp:TextBox ID="tmStart" runat="server" ClientIDMode="Static" TextMode="Time" CssClass="form-control w-160" onkeydown="return false;" />
                                                        <span class="mx-1">～</span>
                                                        <asp:TextBox ID="tmEnd" runat="server" ClientIDMode="Static" TextMode="Time" CssClass="form-control w-160" onkeydown="return false;" />
                                                    </div>
                                                </div>

                                                <div class="form-check form-check-inline" id="checklong" runat="server">
                                                    <label class="form-label" for="IsLong" style="cursor: pointer">
                                                        <span data-i18n="IsLong">make a long-term appointment</span>
                                                    </label>

                                                    <%--<input id="IsLong" runat="server"
                                                        type="checkbox"
                                                        class="form-check-input"
                                                        style="cursor: pointer" onchange="handleCheckboxChange(this)" />--%>
                                                    <input id="IsLong" runat="server"
                                                        type="checkbox"
                                                        class="form-check-input"
                                                        style="cursor: pointer" />
                                                </div>

                                            </div>

                                            <!-- block to select long-term date | startDate, endDate -->
                                            <div id="chooselongterm" style="display: none;">
                                                <div class="form-row">
                                                    <label class="form-label"><i class="fa fa-asterisk text-danger"></i><span data-i18n="startdate">日期與時間</span>：</label>
                                                    <div class="d-flex align-items-center gap-2 flex-wrap">
                                                        <div class="d-flex align-items-center gap-2">
                                                            <asp:TextBox ID="startDate" runat="server" ClientIDMode="Static" TextMode="Date" CssClass="form-control w-200" />
                                                        </div>
                                                    </div>
                                                </div>
                                                <div class="form-row">
                                                    <label class="form-label"><i class="fa fa-asterisk text-danger"></i><span data-i18n="enddate">日期與時間</span>：</label>
                                                    <div class="d-flex align-items-center gap-2 flex-wrap">
                                                        <div class="d-flex align-items-center gap-2">
                                                            <asp:TextBox ID="endDate" runat="server" ClientIDMode="Static" TextMode="Date" CssClass="form-control w-200" onkeydown="return false;" />
                                                        </div>
                                                    </div>
                                                </div>
                                            </div>


                                            <!-- 參與人員 -->
                                            <div class="block-title"><span data-i18n="people">參與人員</span>：</div>

                                            <!-- 內部人員 | txtUserJoin -->
                                            <div class="form-row">
                                                <label class="form-label"><i class="fa fa-asterisk text-danger"></i><span data-i18n="applicant">內部人員</span></label>
                                                <div class="input-group w-240">
                                                    <asp:TextBox ID="txtUserJoin" runat="server" ClientIDMode="Static" CssClass="form-control" onfocus="this.blur();" />
                                                    <button id="btnPickIn" runat="server" class="btn btn-outline-secondary" title="挑選人員" type="button"
                                                        data-bs-toggle="modal" data-bs-target="#viewerModal" data-target-input="txtUserJoin">
                                                        <i class="fa fa-user"></i>
                                                    </button>
                                                </div>
                                            </div>

                                            <!-- 外部人員 | txtOther -->
                                            <div class="form-row">
                                                <label class="form-label"><span data-i18n="other">外部人員</span></label>
                                                <asp:TextBox ID="txtOther" runat="server" ClientIDMode="Static" CssClass="form-control w-240" />
                                            </div>
                                        </div>
                                        <!-- /form-col-left   onfocus="this.blur();" -->

                                    </div>
                                    <!-- /form-qr-grid -->

                                    <hr class="my-3" />

                                    <!-- Choose company was booking -->
                                    <div class="block-title" id="block_choosebooking" runat="server">
                                        <span data-i18n="choosecus">Choose Customer</span>：
                                        <!-- HtmlButton as server control to keep icon HTML -->
                                        <button id="btnCusSelect" runat="server" class="btn btn-outline-secondary" title="Open Booking list" type="button"
                                            data-bs-toggle="modal" data-bs-target="#cusSelectModal" style="width: 50px">
                                            <i class="fa fa-people-arrows"></i>
                                        </button>
                                    </div>


                                    <!-- Info of Company was booking -->
                                    <div id="info_customer" runat="server">

                                        <!-- 公司名稱 | Company name -->
                                        <div class="form-row">
                                            <!-- 公司名稱 | Company name -->
                                            <label class="form-label">
                                                <span data-i18n="companyname">公司名稱</span>
                                            </label>
                                            <asp:TextBox ID="txtCompany" runat="server" ClientIDMode="Static"
                                                CssClass="form-control w-240" onfocus="this.blur();" />

                                            <!-- Customer name -->
                                            <label class="form-label">
                                                <span data-i18n="customername">Customername</span>
                                            </label>
                                            <asp:TextBox
                                                ID="txtCusname"
                                                runat="server"
                                                ClientIDMode="Static"
                                                CssClass="form-control w-240" onfocus="this.blur();" />

                                            <!-- Customer ID -->
                                            <label class="form-label">
                                                <span data-i18n="customerID">CCCD</span>
                                            </label>
                                            <asp:TextBox
                                                ID="txtCusID"
                                                runat="server"
                                                ClientIDMode="Static"
                                                CssClass="form-control w-240" onfocus="this.blur();" />

                                        </div>

                                        <!-- 公司名稱 | Contact people -->
                                        <div class="form-row">

                                            <!-- 聯絡人 | Contact people -->
                                            <label class="form-label">
                                                <span data-i18n="contactto">聯絡人</span>
                                            </label>
                                            <asp:TextBox ID="txtContact" runat="server" ClientIDMode="Static"
                                                CssClass="form-control w-200" onfocus="this.blur();" />

                                            <!-- Vehicle type -->
                                            <label class="form-label">
                                                <span data-i18n="vehicletype">Vehicle type</span>
                                            </label>
                                            <asp:TextBox
                                                ID="txtVehicleType"
                                                runat="server"
                                                ClientIDMode="Static"
                                                CssClass="form-control w-240" onfocus="this.blur();" />

                                            <!-- Vehicle number -->
                                            <label class="form-label">
                                                <span data-i18n="vehiclecumber">Vehicle number</span>
                                            </label>
                                            <asp:TextBox
                                                ID="txtVehicalNumber"
                                                runat="server"
                                                ClientIDMode="Static"
                                                CssClass="form-control w-240" onfocus="this.blur();" />

                                            <!-- Vehicle is truck or not -->
                                            <div class="form-check form-check-inline">
                                                <label class="form-label">
                                                    <span data-i18n="IsTruck">IsTruck</span>
                                                </label>

                                                <input id="IsTruck" runat="server"
                                                    type="checkbox"
                                                    class="form-check-input"
                                                    style="cursor: pointer; margin-left: 10px;" onfocus="this.blur();" disabled />
                                            </div>

                                        </div>

                                        <!-- 聯絡電話 | Phone number -->
                                        <div class="form-row">

                                            <!-- 聯絡電話 | Phone number -->
                                            <label class="form-label">
                                                <span data-i18n="phone">聯絡電話</span>
                                            </label>
                                            <asp:TextBox ID="txtPhone" runat="server" ClientIDMode="Static"
                                                CssClass="form-control w-200" onfocus="this.blur();" />


                                            <!-- Note -->
                                            <label class="form-label">
                                                <span data-i18n="note">Note</span>
                                            </label>
                                            <asp:TextBox
                                                ID="txtNote"
                                                runat="server"
                                                ClientIDMode="Static"
                                                CssClass="form-control w-240" onfocus="this.blur();" />
                                        </div>

                                        <!-- Email -->
                                        <div class="form-row">
                                            <label class="form-label">
                                                <span data-i18n="email">Email</span>
                                            </label>
                                            <asp:TextBox
                                                ID="txtEmail"
                                                runat="server"
                                                ClientIDMode="Static"
                                                CssClass="form-control w-200" onfocus="this.blur();" />
                                        </div>

                                        <!-- Other people -->
                                        <div class="form-row">
                                            <label class="form-label" data-i18n="participant">
                                                同行人員
                                            </label>
                                        </div>

                                        <!-- Container contain data who go with -->
                                        <div id="participantsContainer" runat="server">
                                            <!-- data will be show here -->
                                        </div>


                                    </div>


                                </div>
                                <!-- /card -->

                            </div>
                        </div>
                    </div>
                </div>
            </article>
        </div>

        <asp:HiddenField ID="hdBookingGroupId" runat="server" />
        <asp:HiddenField ID="hidParticipants" runat="server" ClientIDMode="Static" />


        <!-- Add mode | Modal select employee -->
        <div
            class="modal fade"
            id="viewerModal"
            data-bs-backdrop="static"
            data-bs-keyboard="false"
            tabindex="-1"
            aria-hidden="true">
            <div class="modal-dialog modal-lg modal-dialog-centered">
                <div class="modal-content">
                    <div class="modal-body p-3">
                        <div class="container-fluid">
                            <!-- 功能列：部門下拉 + 搜尋 + 右側按鈕 -->
                            <div class="row my-3">
                                <!-- 部門（切版用 1~4） -->
                                <div class="col-lg-2 col-md-2 col-sm-12 mb-2">
                                    <!-- Đổi id từ "vmDept" thành "ddlDepartment" -->
                                    <select class="form-select" id="ddlDepartment">
                                        <option value="" data-i18n="department">部門</option>
                                        <!-- Giữ lại option mặc định này -->
                                    </select>
                                </div>

                                <!-- 搜尋框 -->
                                <div class="col-lg-6 col-md-6 col-sm-12 mb-2">
                                    <div class="input-group">
                                        <input
                                            type="text"
                                            id="vmSearchTxt"
                                            class="form-control"
                                            placeholder="" />
                                        <button
                                            type="button"
                                            id="vmSearchBtn"
                                            class="btn btn-outline-secondary">
                                            <i class="fas fa-search"></i>
                                        </button>
                                    </div>
                                </div>

                                <!-- 右側按鈕 -->
                                <div class="col-lg-4 col-md-4 col-sm-12 ms-auto text-end mb-2">
                                    <button
                                        type="button"
                                        class="btn btn-red me-2"
                                        data-bs-dismiss="modal"
                                        data-i18n="return">
                                        取消
                                    </button>
                                    <button
                                        type="button"
                                        class="btn btn-blue"
                                        id="vmSave"
                                        data-i18n="select">
                                        儲存
                                    </button>
                                </div>
                            </div>

                            <!-- 名單區：三個部門，超出給 X 捲軸、不改視窗大小 -->
                            <div class="people-wrap"></div>
                        </div>
                    </div>
                </div>
            </div>
        </div>

        <!-- Add mode | Modal select booking list -->
        <div class="modal fade" id="cusSelectModal" tabindex="-1" aria-hidden="true">
            <div class="modal-dialog modal-lg modal-dialog-centered">
                <div class="modal-content">
                    <div class="modal-header">
                        <h5 class="modal-title" data-i18n="cusbooking">Customer booking List</h5>
                        <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close"></button>
                    </div>
                    <div class="modal-body">
                        <!-- Search box -->
                        <div class="input-group mb-3">
                            <input type="text" id="cusSearchInput" class="form-control" placeholder="搜尋..." data-i18n="[Placeholder]search" />

                            <span class="input-group-text bg-white">
                                <i class="fas fa-search text-muted"></i>
                            </span>
                        </div>

                        <!-- Scroll if have many data -->
                        <div class="table-responsive" style="max-height: 400px; overflow-y: auto;">
                            <table class="table table-bordered table-hover align-middle" id="tblCusSelect">
                                <thead class="table-light" style="position: sticky; top: 0; z-index: 1;">
                                    <tr>
                                        <th style="width: 40px;" class="text-center"></th>
                                        <th data-i18n="mc-bookingid">Booking ID</th>
                                        <th data-i18n="mc-bookingsubject">Booking Subject</th>
                                        <th data-i18n="mc-companyname">Company Name</th>
                                        <th data-i18n="mc-bookingdate">Booking Date</th>
                                        <th data-i18n="mc-bookingtime">Booking Date</th>

                                        <th data-i18n="mc-meetpeople">Meet people</th>
                                    </tr>
                                </thead>
                                <tbody>
                                    <!-- Data will be load by ajax -->
                                </tbody>
                            </table>
                        </div>
                    </div>
                    <div class="modal-footer">
                        <button type="button" class="btn btn-secondary" data-bs-dismiss="modal" data-i18n="close">關閉</button>
                        <button type="button" class="btn btn-red" id="btnSaveCusSelection" data-i18n="select">儲存 (Select)</button>
                    </div>
                </div>
            </div>
        </div>

        <!-- Edit mode | Modal show long-term day -->
        <div class="modal fade" id="dateListModal" tabindex="-1" aria-hidden="true">
            <div class="modal-dialog modal-lg modal-dialog-centered">
                <div class="modal-content lt-report-modal">

                    <!-- Header -->
                    <div class="modal-header">
                        <h5 class="modal-title">
                            <span class="lt-icon">📊</span>
                            <span data-i18n="listdate_period">Thời gian đoạn nội đích nhật kỳ liệt biểu (Danh sách ngày trong khoảng thời gian)</span>
                        </h5>
                        <%--<button type="button" class="btn-close" data-bs-dismiss="modal"></button>--%>
                    </div>

                    <!-- Body -->
                    <div class="modal-body">

                        <!-- Action Bar (Nút Xóa) -->
                        <div class="d-flex justify-content-end mb-2">
                            <button type="button" class="btn btn-review-custom ms-1 fw-bold" id="btnReviewSelected" data-i18n="review" runat="server"
                                data-bs-toggle="modal"
                                data-bs-target="#reviewModal">
                                審核 (Review)
                            </button>
                            <button type="button" class="btn btn-delete-custom ms-1 fw-bold" id="btnDeleteSelected" data-i18n="delete" runat="server"
                                data-bs-toggle="modal"
                                data-bs-target="#deleteModal">
                                取消 (Hủy)
                            </button>
                        </div>

                        <!-- Report table -->
                        <div class="table-responsive">
                            <table class="table text-center date-list-table">
                                <thead>
                                    <tr>
                                        <th style="width: 10%;">
                                            <!-- Nút chọn tất cả (nếu là radio thì để rỗng hoặc icon hình tròn) -->
                                            <%--<input class="form-check-input" type="radio" disabled style="opacity: 0.7;">--%>
                                            <input class="form-check-input" type="checkbox" id="checkAllDates" style="border-radius: 50%; cursor: pointer;">
                                        </th>
                                        <th style="width: 20%" data-i18n="date_col">日期 (Ngày)</th>
                                        <th style="width: 25%" data-i18n="time_col">時間 (Thời gian)</th>
                                        <th style="width: 30%" data-i18n="location_col">地點 (Địa điểm)</th>
                                        <th style="width: 15%" data-i18n="status_col">狀態 (Trạng thái)</th>

                                    </tr>
                                </thead>
                                <tbody id="dateListTableBody">
                                    <!-- Dữ liệu mẫu (Render bằng JS sau) -->

                                </tbody>
                                <tfoot>
                                    <tr>
                                        <td data-i18n="total_days">總天數</td>
                                        <!-- Trộn 3 cột lại để căn giữa số tổng -->
                                        <td colspan="4" class="text-center" id="totalDaysCount">4</td>
                                    </tr>
                                </tfoot>
                            </table>
                        </div>

                    </div>

                    <!-- Footer -->
                    <div class="modal-footer justify-content-center">
                        <button type="button" class="btn btn-outline-secondary px-4" data-bs-dismiss="modal" data-i18n="close">
                            Đóng
                        </button>
                    </div>

                </div>
            </div>
        </div>

        <!-- Longterm modal - Delete | Modal show when user click button Cancel -->
        <div class="modal fade" id="deleteModal" tabindex="-1" aria-hidden="true" data-bs-backdrop="static" data-bs-keyboard="false">
            <div class="modal-dialog modal-dialog-centered">
                <div class="modal-content lt-report-modal">

                    <!-- Header -->
                    <div class="modal-header">
                        <h5 class="modal-title">
                            <span class="lt-icon">⚠</span>
                            <span data-i18n="del_header">Bạn có chắc muốn hủy không?</span>
                        </h5>
                    </div>

                    <!-- Body -->
                    <div class="modal-body">
                        <label data-i18n="lbReason">取消原因</label>:
                         <asp:TextBox ID="txtdel_Reason" runat="server" ClientIDMode="Static" CssClass="form-control" />
                    </div>
                    <!-- Footer -->
                    <div class="modal-footer justify-content-center">
                        <button type="button" class="btn btn-delete-custom ms-1" id="btnConfirmCancel" data-i18n="confirm" runat="server">
                            取消 (Hủy)
                        </button>
                        <button type="button" class="btn btn-outline-secondary px-4" id="btnReturn" data-bs-dismiss="modal" data-i18n="return">
                            Đóng
                        </button>
                    </div>

                </div>
            </div>
        </div>

        <!-- Longterm modal - Review | Modal show when user click button Review -->
        <div class="modal fade" id="reviewModal" tabindex="-1" aria-hidden="true" data-bs-backdrop="static" data-bs-keyboard="false">
            <div class="modal-dialog modal-dialog-centered">
                <div class="modal-content lt-report-modal">

                    <!-- Header -->
                    <div class="modal-header">
                        <h5 class="modal-title" style="display: flex; align-items: center; gap: 8px;">
                            <span class="lt-icon" style="display: flex;">
                                <i class="fas fa-circle-check" style="color: blue; font-size: 30px; vertical-align: middle;"></i>
                            </span>
                            <span data-i18n="rev_header" style="line-height: 1;">會議室審核</span>
                        </h5>
                    </div>


                    <!-- Body -->
                    <div class="modal-body" style="display: flex; flex-direction: column; gap: 8px;">
                        <label data-i18n="lb_confirm">請確認是否通過會議室預約申請？</label>
                        <label data-i18n="lb_alert">※ 審核後如需修改，需重新送審，請再次確認。</label>

                        <div style="display: flex; justify-content: center; gap: 8px;">
                            <%--<button type="button" class="btn btn-danger" id="btnNotApprove" data-i18n="notapprove" runat="server" style="width: 250px;">
                                審核不通過
                            </button>
                            <button type="button" class="btn btn-success" id="btnApprove" data-i18n="approve" runat="server" style="width: 250px;">
                                審核通過
                            </button>--%>
                            <asp:Button ID="btnNotApprove" runat="server"
                                Text="審核不通過"
                                CssClass="btn btn-danger"
                                Style="width: 250px;"
                                />

                            <asp:Button ID="btnApprove" runat="server"
                                Text="審核通過"
                                CssClass="btn btn-success"
                                Style="width: 250px;"
                                />
                        </div>
                    </div>

                    <!-- Footer -->
                    <div class="modal-footer justify-content-center">
                        <button type="button" id="btnClose" class="btn btn-outline-secondary px-4" data-bs-dismiss="modal" data-i18n="close">
                            關閉
                        </button>
                    </div>

                </div>
            </div>
        </div>

        <!-- Longterm modal - Modify | Modal show detail of single day -->
        <div class="modal fade" id="dateDetailModal" tabindex="-1" aria-hidden="true" data-bs-backdrop="static" data-bs-keyboard="false">
            <div class="modal-dialog modal-dialog-centered" style="max-width: 550px;">
                <div class="modal-content lt-report-modal">

                    <div class="modal-header">
                        <h5 class="modal-title">
                            <span class="lt-icon">📅</span>
                            <span data-i18n="listdate_period">時間段內的日期列表</span>
                        </h5>
                        <%--<button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close" style="font-size: 12px;"></button>--%>
                    </div>

                    <div class="modal-body px-4 py-4">

                        <!-- Variable take meeting id -->
                        <input type="hidden" id="hdDetailMeetingId" value="" runat="server" />

                        <!-- Row 1: Date -->
                        <div class="row align-items-center">
                            <div class="col-sm-2 detail-form-label">
                                <label data-i18n="date">日期：</label>
                            </div>
                            <div class="col-sm-9">
                                <div class="input-with-icon">

                                    <asp:TextBox ID="detailDateInput" runat="server" ClientIDMode="Static" TextMode="Date" CssClass="form-control w-200" onkeydown="return false;" />
                                    <%--<i class="far fa-calendar-alt"></i>--%>
                                </div>
                            </div>
                        </div>

                        <!-- Row 2: Time -->
                        <div class="row align-items-center">
                            <div class="col-sm-2 detail-form-label">
                                <label data-i18n="time">時間：</label>
                            </div>
                            <div class="col-sm-9">
                                <div class="d-flex align-items-center">

                                    <asp:TextBox ID="detailStartTime" runat="server" ClientIDMode="Static" TextMode="Time" CssClass="form-control w-160" onkeydown="return false;" />
                                    <%--<span class="mx-1">～</span>--%>
                                    <span class="mx-2 text-muted">~</span>
                                    <asp:TextBox ID="detailEndTime" runat="server" ClientIDMode="Static" TextMode="Time" CssClass="form-control w-160" onkeydown="return false;" />

                                </div>
                            </div>
                        </div>

                        <!-- Row 3: Room -->
                        <div class="row align-items-center">
                            <div class="col-sm-2 detail-form-label">
                                <label data-i18n="room">會議室：</label>
                            </div>
                            <div class="col-sm-9">

                                <asp:DropDownList ID="ddRoomDe" runat="server" ClientIDMode="Static" CssClass="form-select w-200 ddl-lock"></asp:DropDownList>

                            </div>
                        </div>

                        <!-- Row 3.1: Hint Room & policy & avaible time -->
                        <div class="row align-items-center" id="blockHint" runat="server">
                            <div class="col-sm-2 detail-form-label">
                            </div>
                            <div class="col-sm-9">

                                <!-- hint policy trong modal -->
                                <div id="roomPolicyHintDe" style="display: none; margin-top: 6px; font-size: 13px; color: #6c757d;">
                                    <span data-i18n="room.hintDays">可用日</span>:
                                    <span id="roomPolicyDaysDe"></span>
                                                            |
                                    <span data-i18n="room.hintHours">時段</span>:
                                    <span id="roomPolicyRangeDe"></span>
                                </div>

                                <!-- warning conflict trong modal -->
                                <div id="roomConflictLabelDe" style="display: none; margin-top: 6px; font-size: 13px; color: #dc3545;"></div>

                            </div>
                        </div>


                        <!-- Row 4: InternalUsers -->
                        <div class="row align-items-center">
                            <div class="col-sm-2 detail-form-label">
                                <label data-i18n="applicant">內部人員：</label>
                            </div>
                            <div class="col-sm-9">
                                <div class="input-with-icon">

                                    <asp:TextBox ID="detailInternalUsers" runat="server" ClientIDMode="Static" CssClass="form-control detail-input" onfocus="this.blur();" />
                                    <i class="fas fa-user-friends" data-bs-toggle="modal" data-bs-target="#viewerModal"
                                        data-target-input="detailInternalUsers" runat="server" id="iconuser"></i>
                                </div>
                            </div>
                        </div>

                        <!-- Row 5: ExternalUsers -->
                        <div class="row align-items-center">
                            <div class="col-sm-2 detail-form-label">
                                <label data-i18n="other">外部人員：</label>
                            </div>
                            <div class="col-sm-9">

                                <asp:TextBox ID="detailExternalUsers" runat="server" ClientIDMode="Static" CssClass="form-control detail-input" />
                            </div>
                        </div>
                    </div>

                    <div class="modal-footer justify-content-center border-top-0 pb-4">

                        <asp:Button ID="btnSaveDetail" runat="server" ClientIDMode="Static"
                            Text="儲存" CssClass="btn btn-blue btn-validate-save"
                            OnClick="btnSaveDetail_Click"
                            UseSubmitBehavior="true"
                            formnovalidate="formnovalidate"
                            OnClientClick="showOverlay(); return true;" />
                        <button type="button" class="btn btn-close-custom ms-3" id="btnBackToList" data-bs-dismiss="modal" data-i18n="return">
                            關閉
                        </button>
                    </div>

                </div>
            </div>
        </div>

        <!--overplay after user click submit > prevent click another control-->
        <div id="pageOverlay" style="display: none; position: fixed; top: 0; left: 0; width: 100%; height: 100%; background: rgba(0,0,0,0.35); z-index: 9999;">
            <div style="position: absolute; top: 50%; left: 50%; transform: translate(-50%,-50%); background: #fff; padding: 24px 32px; border-radius: 8px; font-size: 16px; box-shadow: 0 4px 12px rgba(0,0,0,.2); text-align: center;">
                ⏳ <span data-i18n="processing">Đang xử lý, vui lòng chờ...</span>
            </div>
        </div>

        <script>
            function showOverlay() {
                var ov = document.getElementById('pageOverlay');
                if (ov) ov.style.display = 'block';
            }

            function hideOverlay() {
                var ov = document.getElementById('pageOverlay');
                if (ov) ov.style.display = 'none';
            }
        </script>


        <asp:HiddenField ID="hidNewId" runat="server" ClientIDMode="Static" />
        <asp:HiddenField ID="hidBookingID" runat="server" ClientIDMode="Static" />
        <asp:HiddenField ID="hidMeetingID" runat="server" ClientIDMode="Static" />
        <asp:HiddenField ID="hidReviewmode" runat="server" ClientIDMode="Static" />


    </form>

    <uc1:WUC_BottomJs runat="server" ID="WUC_BottomJs" />
    <asp:Literal ID="litBookingData" runat="server" />


    <!-- #region Add mode  -->

    <!--// This script to declare mode to control this reserve have booking (customer) or not -->
    <script>
        // booking mode: 'manual' | 'fromBooking'
        window.__bookingMode = 'manual';

    </script>

    <!-- Handle logic pickup date & time -->
    <script>

        function showRoomConflict(params) {
            const lbl = document.getElementById('roomConflictLabel');
            if (!lbl) return;

            let msg = '';

            if (params.reason === 'invalid_day') {
                msg = window.i18next
                    ? i18next.t('room.invalid_day')
                    : '⚠️ Phòng bạn chọn không hoạt động trong ngày của khách hàng';

            } else if (params.reason === 'invalid_time') {
                msg = window.i18next
                    ? i18next.t('room.invalid_time')
                    : '⚠️ Thời gian đặt không nằm trong khung giờ hoạt động của phòng';

            } else {
                msg = window.i18next
                    ? i18next.t('room.conflict', params)
                    : `⚠️ Phòng ${params.room} đã có lịch ${params.start}–${params.end}`;
            }

            lbl.textContent = msg;
            lbl.style.display = 'inline';
        }
        function hideRoomConflict() {
            const lbl = document.getElementById('roomConflictLabel');
            if (!lbl) return;
            lbl.textContent = '';
            lbl.style.display = 'none';
        }
        // Handle show label warning when conflict


        // Function reset room after one booking was choose
        // ===== RESET ROOM STATE AFTER BOOKING CHANGE =====
        function resetRoomAfterBookingChange() {

            // 1. Reset room dropdown
            const ddlRoom = document.getElementById('ddlRoom');
            if (ddlRoom) {
                ddlRoom.value = ''; // về option mặc định
            }

            // 2. Hide warning label
            hideRoomConflict();

            // 3. Disable submit
            const btn = document.getElementById('btnSubmit');
            if (btn) {
                btn.disabled = true;
            }

            // 4. Hide room policy hint
            const hint = document.getElementById('roomPolicyHint');
            if (hint) {
                hint.style.display = 'none';
            }
        }

        // This function use check conflict just user choose booking
        function checkRoomConflictForBooking() {
            const ddl = document.getElementById('ddlRoom');
            const date = document.getElementById('dtDate');
            const start = document.getElementById('tmStart');
            const end = document.getElementById('tmEnd');

            if (!ddl || !date || !start || !end) return false;
            if (!ddl.value || !date.value || !start.value || !end.value) return false;

            const parseHm = s => {
                const m = /^(\d{1,2}):(\d{2})/.exec(s);
                if (!m) return null;
                return (+m[1]) * 60 + (+m[2]);
            };

            const sv = parseHm(start.value);
            const ev = parseHm(end.value);
            if (sv == null || ev == null) return false;

            const opt = ddl.options[ddl.selectedIndex];
            const roomKey = (opt.getAttribute('data-key') || opt.text || '').trim();
            const ymd = date.value;

            const all = window.__pendingBookings || {};
            const segs = (all[roomKey] && all[roomKey][ymd]) ? all[roomKey][ymd] : [];

            const overlap = (s, e, S, E) => s < E && e > S;

            for (const seg of segs) {
                const S = parseInt(seg[0], 10);
                const E = parseInt(seg[1], 10);
                if (overlap(sv, ev, S, E)) {
                    return {
                        room: roomKey,
                        start: start.value,
                        end: end.value
                    };
                }
            }
            return false;
        }

        // Reset date and time after choose another room
        function resetDateTime() {
            const date = document.getElementById('dtDate');
            const start = document.getElementById('tmStart');
            const end = document.getElementById('tmEnd');

            date.value = '';
            start.value = '';
            end.value = '';

            // ✅ DÙNG readonly nếu cần khóa
            start.readOnly = true;
            end.readOnly = true;

            start.classList.add('bg-light');
            end.classList.add('bg-light');
        }

        // block all picker date & time
        document.addEventListener('DOMContentLoaded', function () {

            const btn = document.getElementById('btnSubmit');
            if (!btn) return;

            // Get meeting id
            const hid = document.getElementById('hidMeetingID');
            const isEdit = !!(hid && hid.value);

            // Get booking id
            const hidbooking = document.getElementById('hidBookingID');
            const isEditbooking = !!(hidbooking && hidbooking.value);

            const ddlRoom = document.getElementById('ddlRoom');
            const date = document.getElementById('dtDate');
            const start = document.getElementById('tmStart');
            const end = document.getElementById('tmEnd');

            // ✅ EDIT MODE: If this reservation dont have booking of customer -> open control
            if (isEdit) {
                date.readOnly = false;
                start.readOnly = false;
                end.readOnly = false;

                date.classList.remove('bg-light');
                start.classList.remove('bg-light');
                end.classList.remove('bg-light');

                const p = getPolicy();
                setHint(p);
            }
            else {
                // Add mode > clock control date and time
                date.readOnly = true;
                start.readOnly = true;
                end.readOnly = true;

                date.classList.add('bg-light');
                start.classList.add('bg-light');
                end.classList.add('bg-light');
            }

            if (isEditbooking) // If this reservation have booking of customer -> clock control
            {
                console.log("Đã vào đây");

                date.readOnly = true;
                start.readOnly = true;
                end.readOnly = true;

                date.classList.add('bg-light');
                start.classList.add('bg-light');
                end.classList.add('bg-light');
            }
        });

        // Get policy
        function getPolicy() {
            const ddl = document.getElementById('ddlRoom');
            if (!ddl || ddl.selectedIndex < 0) return null;

            const opt = ddl.options[ddl.selectedIndex];
            if (!opt) return null;

            const parseHm = s => {
                if (!s) return null;
                const m = /^(\d{1,2}):(\d{2})/.exec(s);
                if (!m) return null;
                return (+m[1]) * 60 + (+m[2]);
            };

            const days = (opt.getAttribute('data-days') || '')
                .split(',')
                .map(s => parseInt(s, 10))
                .filter(n => n >= 1 && n <= 7);

            const openS = opt.getAttribute('data-open') || '00:00';
            const closeS = opt.getAttribute('data-close') || '23:59';

            return {
                days,
                open: parseHm(openS),
                close: parseHm(closeS),
                openS: openS.slice(0, 5),
                closeS: closeS.slice(0, 5)
            };
        }

        // Day label
        // ===== GLOBAL: render weekday label =====
        function dayLabel(n) {
            const key = 'dow.symbol.' + n;

            // fallback zh-TW
            const fb = { 1: '一', 2: '二', 3: '三', 4: '四', 5: '五', 6: '六', 7: '日' };

            // i18n
            if (window.i18next) {
                return document.createTextNode(
                    i18next.t(key, { defaultValue: fb[n] || String(n) })
                );
            }

            return document.createTextNode(fb[n] || String(n));
        }

        // Sethint
        function setHint(p) {
            const hintWrap = document.getElementById('roomPolicyHint');
            if (!hintWrap) return;
            const daysEl = document.getElementById('roomPolicyDays');
            const rangeEl = document.getElementById('roomPolicyRange');
            //if (!p) { hintWrap.style.display = 'none'; return; }
            //daysEl.textContent = (p.days || []).map(dayLabel).join(', ');
            daysEl.innerHTML = '';
            (p.days || []).forEach((n, idx) => {
                if (idx) daysEl.appendChild(document.createTextNode(', '));
                daysEl.appendChild(dayLabel(n));
            });

            rangeEl.textContent = `${p.openS}–${p.closeS}`;
            hintWrap.style.display = 'inline-block';
            // Nếu dùng jquery-i18next, localize lại phần vừa gắn
            if (window.$ && $.fn && $.fn.localize) {
                $(daysEl).localize();
            }

        }

        // after room choice > open picker date
        document.getElementById('ddlRoom').addEventListener('change', function () {

            // Get hidden field of meetingid > handle edit modde
            const hid = document.getElementById('hidMeetingID');
            const isEdit = !!(hid && hid.value);

            const btn = document.getElementById('btnSubmit');

            const date = document.getElementById('dtDate');
            const start = document.getElementById('tmStart');
            const end = document.getElementById('tmEnd');

            // 🔒 Booking mode → bỏ qua toàn bộ logic cũ
            if (window.__bookingMode === 'fromBooking') {
                // chưa chọn phòng → disable submit + ẩn warning
                if (!this.value) {
                    hideRoomConflict();
                    if (btn) btn.disabled = true;
                    return;
                }

                // ✅ [BƯỚC 1] LUÔN HIỆN HINT PHÒNG
                const p = getPolicy();
                setHint(p);

                // ===== [BƯỚC 2] CHECK POLICY NGÀY (thứ mấy) =====
                if (p && p.days && p.days.length && date.value) {
                    const d = new Date(date.value + 'T00:00:00');
                    const day = ((d.getDay() + 6) % 7) + 1; // 1=Mon ... 7=Sun

                    if (!p.days.includes(day)) {
                        // ⚠️ phòng không hoạt động ngày này
                        showRoomConflict({
                            room: this.options[this.selectedIndex].text,
                            reason: 'invalid_day'
                        });

                        if (btn) btn.disabled = true;
                        return; // ⛔ DỪNG, KHÔNG CHECK TRÙNG
                    }
                }

                // ===== [BƯỚC 3] CHECK POLICY GIỜ (open–close) =====
                if (p && date && start && end && start.value && end.value) {

                    const parseHm = s => {
                        const m = /^(\d{1,2}):(\d{2})/.exec(s);
                        if (!m) return null;
                        return (+m[1]) * 60 + (+m[2]);
                    };

                    const sv = parseHm(start.value);
                    const ev = parseHm(end.value);

                    if (sv != null && ev != null) {

                        // ngoài khung giờ phòng cho phép
                        if (
                            (p.open != null && sv < p.open) ||
                            (p.close != null && ev > p.close)
                        ) {
                            showRoomConflict({
                                room: this.options[this.selectedIndex].text,
                                reason: 'invalid_time'
                            });

                            if (btn) btn.disabled = true;
                            return; // ⛔ DỪNG – KHÔNG CHECK TRÙNG
                        }
                    }
                }




                // check trùng (KHÔNG chỉnh giờ)
                const conflict = checkRoomConflictForBooking();

                if (conflict) {
                    //showRoomConflict(
                    //    `⚠️ Phòng ${conflict.room} đã có lịch ${conflict.start}–${conflict.end}`
                    //);
                    showRoomConflict({
                        room: conflict.room,
                        start: conflict.start,
                        end: conflict.end
                    });

                    if (btn) btn.disabled = true;
                } else {
                    hideRoomConflict();
                    if (btn) btn.disabled = false;
                }

                return; // ⛔ không cho policy room chạy
            }

            if (this.value) {
                // always show hint when change room (both add & edit mode)
                const p = getPolicy();
                setHint(p);

                // ✅ ADD MODE mới unlock + reset
                if (!isEdit) {
                    date.readOnly = false;
                    date.classList.remove('bg-light');
                    resetDateTime(); // chỉ add-mode mới được reset (vì nó lock start/end)
                }
            } else {
                // ✅ ADD MODE mới khoá hết khi bỏ chọn phòng
                if (!isEdit) {
                    date.readOnly = true;
                    start.readOnly = true;
                    end.readOnly = true;
                }

                // edit mode: không cần khoá lại, chỉ ẩn hint/warning nếu bạn muốn
                hideRoomConflict?.();
                const hint = document.getElementById('roomPolicyHint');
                if (hint) hint.style.display = 'none';
            }

        });

        // after pick date > open starttime
        document.getElementById('dtDate').addEventListener('change', function () {
            const start = document.getElementById('tmStart');
            const end = document.getElementById('tmEnd');

            if (this.value) {
                start.readOnly = false;
                end.readOnly = false;

                start.classList.remove('bg-light');
                end.classList.remove('bg-light');
            }
        });


        (function () {

            if (window.__bookingMode === 'fromBooking') {
                return; // ⛔ KHÔNG CHẠY LOGIC AUTO CHECK
            }

            // get hidden field meeting id -> edit mode
            const hid = document.getElementById('hidMeetingID');
            const isEdit = !!(hid && hid.value);

            const ddl = document.getElementById('ddlRoom');
            const date = document.getElementById('dtDate');
            const start = document.getElementById('tmStart');
            const end = document.getElementById('tmEnd');
            const btn = document.getElementById('btnSubmit');
            if (!ddl || !date || !start || !end) return;


            // ✅ EDIT MODE: dont rnt auto clamp/snap off add-mode
            if (isEdit) {
                console.log('Edit mode - skip auto policy clamp');
                // return;
            }

            // allow typing by minute
            start.step = end.step = "60";

            // date min = today
            const pad = n => (n < 10 ? '0' : '') + n;
            const todayStr = () => {
                const d = new Date();
                return `${d.getFullYear()}-${pad(d.getMonth() + 1)}-${pad(d.getDate())}`;
            };
            date.min = todayStr();

            const parseHm = s => {
                if (!s) return null;
                const m = /^(\d{1,2}):(\d{2})(?::\d{2})?$/.exec(String(s).trim());
                if (!m) return null;
                const h = +m[1], mi = +m[2];
                if (h < 0 || h > 23 || mi < 0 || mi > 59) return null;
                return h * 60 + mi;
            };
            const fmtHm = (mins) => {
                mins = Math.max(0, Math.min(1439, mins | 0));
                const h = String((mins / 60 | 0)).padStart(2, '0');
                const m = String(mins % 60).padStart(2, '0');
                return `${h}:${m}`;
            };
            const weekMon1 = d => ((d.getDay() + 6) % 7) + 1;

            function getRoomKey() {
                const opt = ddl.options[ddl.selectedIndex];
                if (!opt) return '';
                // ưu tiên data-key (tên phòng), fallback text
                return (opt.getAttribute('data-key') || opt.text || '').trim();
            }


            // Sethint

            // lấy danh sách đã đặt sắp xếp tăng dần theo start: [[S,E],...], phút
            function getBookedSegments() {
                const all = window.__pendingBookings || {};
                const key = getRoomKey();
                const ymd = date.value || '';
                const raw = (all[key] && all[key][ymd]) ? all[key][ymd] : [];
                return raw
                    .map(a => [parseInt(a[0], 10), parseInt(a[1], 10)])
                    .filter(a => Number.isFinite(a[0]) && Number.isFinite(a[1]))
                    .sort((a, b) => a[0] - b[0]);
            }
            const overlap = (s, e, [S, E]) => s < E && e > S;

            // tìm start khả dụng đầu tiên ≥ base trong [open, close) với các khoảng đã đặt
            function nextAvailableStart(base, close, segs) {
                let t = base;
                for (const [S, E] of segs) {
                    if (t < S) break;     // có khoảng trống [t, S)
                    if (t < E) t = E;     // đang nằm trong [S,E) → nhảy tới E
                }
                return (t < close) ? t : null; // null = hết slot
            }
            // ranh giới kết thúc tối đa (trước segment kế tiếp hoặc close)
            function nextBoundary(s, close, segs) {
                for (const [S, _E] of segs) {
                    if (S > s) return Math.min(S, close);
                }
                return close;
            }

            // Kẹp theo policy + pending; auto nhảy vào slot trống đầu tiên
            function clampAndSnap() {

                // ⛔ BOOKING MODE: KHÔNG ĐƯỢC ĐỤNG DATE/TIME
                if (window.__bookingMode === 'fromBooking') {
                    return;
                }

                const p = getPolicy();
                setHint(p);

                // chưa chọn phòng ⇒ không ép nút
                if (!p) { if (btn) btn.disabled = false; return; }

                // ngày không thuộc policy ⇒ reset
                if (date.value) {
                    const d = new Date(date.value + 'T00:00:00');
                    if (p.days.length && !p.days.includes(weekMon1(d))) {
                        alert('所選日期不在此會議室可用日');
                        date.value = '';
                    }
                }

                // baseMin = max(open, now+30' nếu hôm nay)
                let baseMin = p.open ?? 0;
                if (date.value === todayStr()) {
                    const now = new Date();
                    baseMin = Math.max(baseMin, now.getHours() * 60 + now.getMinutes() + 30);
                }

                // nếu chưa có ngày ⇒ chỉ kẹp theo policy
                if (!date.value) {
                    start.min = fmtHm(baseMin);
                    start.max = fmtHm(p.close);
                    end.min = fmtHm(baseMin + 1);
                    end.max = fmtHm(p.close);
                    if (btn) btn.disabled = false;
                    return;
                }

                // có ngày & phòng: xét pending
                const segs = getBookedSegments();

                const snappedStart = nextAvailableStart(baseMin, p.close, segs);
                if (snappedStart === null) {
                    // hết slot trong ngày
                    start.value = ''; end.value = '';
                    start.setCustomValidity('本日無可用時段 / No available slot for this day');
                    if (btn) btn.disabled = true;
                    return;
                }

                // nếu user chọn s trước đó nhưng < snappedStart → ép nhảy tới snappedStart
                let sv = parseHm(start.value);
                if (sv == null || sv < snappedStart) sv = snappedStart;
                if (sv > p.close) sv = p.close;
                start.value = fmtHm(sv);

                // end giới hạn bởi: > sv và <= boundary (segment kế tiếp hoặc close)
                const maxEnd = nextBoundary(sv, p.close, segs);
                start.min = fmtHm(snappedStart);
                start.max = fmtHm(p.close);

                let ev = parseHm(end.value);
                const endMin = sv + 1;
                if (ev == null || ev <= sv) ev = Math.min(maxEnd, sv + (maxEnd - sv)); // mặc định sát biên
                if (ev > maxEnd) ev = maxEnd;

                end.min = fmtHm(endMin);
                end.max = fmtHm(maxEnd);
                end.value = fmtHm(ev);

                // clear lỗi form-field; bật submit
                start.setCustomValidity('');
                end.setCustomValidity('');
                if (btn) btn.disabled = false;
            }

            // kiểm tra trùng lần cuối (phòng hờ nếu user kéo end về lại)
            function checkConflicts() {

                // ⛔ BOOKING MODE: KHÔNG ĐƯỢC ĐỤNG SUBMIT
                if (window.__bookingMode === 'fromBooking') {
                    return;
                }

                const sv = parseHm(start.value), ev = parseHm(end.value);
                if (sv == null || ev == null || !date.value || !getRoomKey()) {
                    end.setCustomValidity('');
                    if (btn) btn.disabled = false;
                    return;
                }
                const p = getPolicy(); if (!p) return;
                const segs = getBookedSegments();
                const has = segs.some(seg => overlap(sv, ev, seg));
                if (has) {
                    end.setCustomValidity('時段與既有預約衝突 / Overlaps an existing booking');
                    if (btn) btn.disabled = true;
                } else {
                    end.setCustomValidity('');
                    if (btn) btn.disabled = false;
                }
            }

            ddl.addEventListener('change', () => { clampAndSnap(); checkConflicts(); });
            date.addEventListener('change', () => { clampAndSnap(); checkConflicts(); });
            start.addEventListener('input', () => { clampAndSnap(); checkConflicts(); });
            start.addEventListener('change', () => { clampAndSnap(); checkConflicts(); });
            end.addEventListener('input', () => { clampAndSnap(); checkConflicts(); });
            end.addEventListener('change', () => { clampAndSnap(); checkConflicts(); });

            if (window.i18next) {
                i18next.on('languageChanged', () => setHint(getPolicy()));
            }

            // init
            clampAndSnap();
            checkConflicts();
        })();
    </script>

    <!-- Handle when user click check islong term -->
    <script>
        (function () {
            function pad2(n) { return String(n).padStart(2, '0'); }
            function formatYMD(d) { return d.getFullYear() + '-' + pad2(d.getMonth() + 1) + '-' + pad2(d.getDate()); }
            function parseYMD(s) {
                if (!s) return null;
                const m = /^(\d{4})-(\d{2})-(\d{2})$/.exec(s);
                if (!m) return null;
                const y = +m[1], mo = +m[2] - 1, da = +m[3];
                const d = new Date(y, mo, da);
                if (d.getFullYear() !== y || d.getMonth() !== mo || d.getDate() !== da) return null;
                return d;
            }
            function addDays(d, days) {
                const x = new Date(d.getFullYear(), d.getMonth(), d.getDate());
                x.setDate(x.getDate() + days);
                return x;
            }
            function addMonthsSafe(date, months) {
                const d = new Date(date.getFullYear(), date.getMonth(), date.getDate());
                const day = d.getDate();
                d.setMonth(d.getMonth() + months);
                if (d.getDate() < day) d.setDate(0);
                return d;
            }

            function isAddModeById() {
                // txtID là HiddenField ClientIDMode="Static"
                const idEl = document.getElementById('txtID');
                // add mode thường chưa có id
                return !idEl || !idEl.value;
            }

            function init() {
                const chk = document.getElementById('IsLong');
                const wrap = document.getElementById('chooselongterm');
                const dtDate = document.getElementById('dtDate');
                const start = document.getElementById('startDate');
                const end = document.getElementById('endDate'); // ✅ đúng ID

                if (!chk || !wrap || !dtDate || !start || !end) return;

                // ✅ chỉ chạy cho ADD
                if (!isAddModeById()) return;

                // nếu booking mode thì khỏi cần
                if (window.__bookingMode === 'fromBooking') return;

                // khóa startdate (readonly + block click để Chrome không mở picker)
                start.readOnly = true;
                start.classList.add('bg-light');
                start.style.pointerEvents = 'none';
                start.addEventListener('focus', () => start.blur());

                function applyConstraints(keepEndIfValid) {
                    const baseStr = dtDate.value || '';
                    const base = parseYMD(baseStr);

                    if (!base) {
                        start.value = '';
                        end.min = '';
                        end.max = '';
                        if (!keepEndIfValid) end.value = '';
                        return;
                    }

                    start.value = baseStr;

                    // enddate: không được trùng/không được trước start
                    const minEnd = addDays(base, 1);
                    const maxEnd = addMonthsSafe(base, 3);

                    end.min = formatYMD(minEnd);
                    end.max = formatYMD(maxEnd);

                    if (end.value) {
                        if (end.value < end.min || end.value > end.max) {
                            end.value = '';
                        }
                    }
                }

                function showBlock() { wrap.style.display = 'block'; }
                function hideBlock() { wrap.style.display = 'none'; } // không clear value

                function onIsLongChange() {
                    if (chk.checked) {
                        // ✅ chặn nếu chưa có dtDate
                        if (!dtDate.value) {
                            //alert('請先選擇日期 / Vui lòng chọn ngày trước');
                            alert(i18next.t("alert_date"));
                            chk.checked = false;
                            hideBlock();
                            return;
                        }
                        showBlock();
                        applyConstraints(true);
                    } else {
                        hideBlock();
                    }
                }

                function onDtDateChange() {
                    if (!dtDate.value) {
                        start.value = '';
                        end.value = '';
                        end.min = '';
                        end.max = '';
                        chk.checked = false;
                        hideBlock();
                        return;
                    }

                    // dtDate đổi -> start sync + end clear
                    start.value = dtDate.value;
                    end.value = '';
                    applyConstraints(false);

                    if (chk.checked) showBlock();
                }

                chk.addEventListener('change', onIsLongChange);
                dtDate.addEventListener('change', onDtDateChange);
                end.addEventListener('change', () => applyConstraints(true));

                // init
                if (chk.checked) {
                    if (!dtDate.value) {
                        chk.checked = false;
                        hideBlock();
                    } else {
                        showBlock();
                        applyConstraints(true);
                    }
                } else {
                    hideBlock();
                    if (dtDate.value) applyConstraints(true);
                }
            }

            document.addEventListener('DOMContentLoaded', init);
        })();
    </script>

    <!-- Handle modal when user choose account of employee -->
    <script>
        $(document).ready(function () {

            var targetInputId = ""; // <--- THÊM DÒNG NÀY: Biến lưu trữ ID của ô Textbox cần đổ data

            var viewerModal = document.getElementById('viewerModal');
            var peopleWrap = $('#viewerModal .people-wrap');
            var ddlDepartment = $('#ddlDepartment'); // Lấy đối tượng dropdown

            // === Thêm các biến mới cho chức năng tìm kiếm ===
            var searchTxt = $('#vmSearchTxt');
            var searchBtn = $('#vmSearchBtn');

            // Bắt sự kiện khi modal sắp được hiển thị
            viewerModal.addEventListener('show.bs.modal', function (event) {

                // --- THÊM 3 DÒNG NÀY ---
                // event.relatedTarget chính là cái icon bạn vừa click
                var clickedIcon = event.relatedTarget;
                if (clickedIcon) {
                    // Đọc nhãn data-target-input và lưu vào biến
                    targetInputId = clickedIcon.getAttribute('data-target-input');
                }
                // -----------------------
                console.log(targetInputId);

                loadAndRenderPeople();
                loadDepartmentsDropdown();
            });


            // === HÀM LỌC TỔNG HỢP ===
            // Hàm này sẽ được gọi mỗi khi dropdown thay đổi hoặc người dùng tìm kiếm
            function filterUsers() {
                // 1. Lấy các giá trị hiện tại
                var selectedDeptId = ddlDepartment.val();
                var searchTerm = searchTxt.val().toLowerCase().trim(); // Lấy từ khóa tìm kiếm, chuyển thành chữ thường

                // 2. Lấy tất cả các checkbox nhân viên (label) và các khối phòng ban
                var allUsers = peopleWrap.find('.form-check-inline');
                var allDeptBlocks = peopleWrap.find('.dept-block');

                // 3. Ẩn tất cả mọi thứ trước để bắt đầu lọc
                allUsers.hide();
                allDeptBlocks.hide();
                peopleWrap.find('hr').hide();

                // 4. Lọc và hiển thị
                var visibleUserCount = 0; // Đếm số user được hiển thị

                // Vòng lặp qua từng khối phòng ban
                allDeptBlocks.each(function () {
                    var currentBlock = $(this);
                    var currentDeptId = currentBlock.data('dept-id').toString();
                    var shouldShowBlock = false; // Cờ để quyết định có hiển thị khối này không

                    // Kiểm tra xem phòng ban này có khớp với lựa chọn trong dropdown không
                    // Nếu dropdown là "tất cả" (value rỗng) thì luôn khớp
                    if (selectedDeptId === "" || selectedDeptId === currentDeptId) {

                        // Vòng lặp qua từng user trong khối này
                        currentBlock.find('.form-check-inline').each(function () {
                            var currentUserLabel = $(this);
                            var userName = currentUserLabel.find('span').text().toLowerCase();

                            // Kiểm tra xem tên user có chứa từ khóa tìm kiếm không
                            // Nếu ô tìm kiếm rỗng thì luôn khớp
                            if (searchTerm === "" || userName.includes(searchTerm)) {
                                currentUserLabel.show(); // Hiển thị user này
                                shouldShowBlock = true;  // Đánh dấu để hiển thị cả khối phòng ban
                            }
                        });
                    }

                    // Nếu có ít nhất 1 user trong khối này được hiển thị, thì hiển thị cả khối
                    if (shouldShowBlock) {
                        currentBlock.show();
                        visibleUserCount++; // Chỉ cần đếm 1 lần cho cả khối
                    }
                });

                // Hiển thị lại các đường kẻ <hr> một cách hợp lý
                var visibleBlocks = peopleWrap.find('.dept-block:visible');
                visibleBlocks.each(function (index) {
                    if (index < visibleBlocks.length - 1) {
                        $(this).next('hr').show();
                    }
                });

                // (Tùy chọn) Hiển thị thông báo nếu không tìm thấy kết quả
                $('#no-result-msg').remove(); // Xóa thông báo cũ
                if (visibleUserCount === 0) {
                    peopleWrap.append('<p id="no-result-msg" class="text-center text-muted">No matching users found.</p>');
                }
            }


            // === GẮN SỰ KIỆN ===

            // 1. Khi chọn dropdown, gọi hàm lọc
            ddlDepartment.on('change', filterUsers);

            // 2. Khi nhấn nút tìm kiếm, gọi hàm lọc
            searchBtn.on('click', filterUsers);

            // 3. Khi gõ vào ô tìm kiếm (sau 300ms không gõ nữa mới tìm), gọi hàm lọc
            var searchTimeout;
            searchTxt.on('keyup', function () {
                clearTimeout(searchTimeout);
                searchTimeout = setTimeout(filterUsers, 300); // Debounce để tránh lọc liên tục
            });



            // HÀM MỚI: Tải và điền dữ liệu cho DropDownList phòng ban
            function loadDepartmentsDropdown() {
                // Không xóa option đầu tiên ("部門")
                ddlDepartment.find('option:not(:first)').remove();

                $.ajax({
                    type: "POST",
                    url: "DocumentReview_detail.aspx/GetDepartmentList", // Vẫn gọi WebMethod cũ
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (response) {
                        var deptList = response.d; // Bây giờ deptList là một mảng các object

                        if (deptList && deptList.length > 0) {
                            // Duyệt qua danh sách các đối tượng phòng ban
                            deptList.forEach(function (dept) {
                                // dept.DeptName là TÊN hiển thị
                                // dept.DeptId là GIÁ TRỊ (value) của option
                                var option = new Option(dept.DeptName, dept.DeptId);
                                ddlDepartment.append(option);
                            });
                        }
                    },
                    error: function (xhr, status, error) {
                        console.error("Lỗi khi tải danh sách phòng ban:", error);
                    }
                });
            }

            // Tìm đến hàm loadAndRenderPeople()
            function loadAndRenderPeople() {
                peopleWrap.html('<p class="text-center">Loading data...</p>');

                $.ajax({
                    type: "POST",
                    url: "DocumentReview_detail.aspx/GetDepartmentDataFromDB",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    // === THAY THẾ TOÀN BỘ KHỐI SUCCESS BẰNG ĐOẠN NÀY ===
                    success: function (response) {
                        var departments = response.d;
                        peopleWrap.empty();

                        if (!departments || departments.length === 0) {
                            peopleWrap.html('<p class="text-center">No data available.</p>');
                            return;
                        }

                        // --- BƯỚC 1: Render toàn bộ HTML như cũ ---
                        departments.forEach(function (dept, index) {
                            let deptHtml = `
                <div class="dept-block" data-dept-id="${dept.DepartmentId}">
                    <div class="dept-title text-danger fw-bold mb-2">${dept.DepartmentName}</div>
                    <div class="dept-line">
            `;
                            if (dept.Users && dept.Users.length > 0) {
                                dept.Users.forEach(function (user) {
                                    deptHtml += `
                        <label class="form-check form-check-inline mb-2">
                            <input class="form-check-input" type="checkbox" value="${user.UserId}" />
                            <span class="ms-1">${user.UserName}</span>
                        </label>
                    `;
                                });
                            }
                            deptHtml += `</div></div>`;
                            if (index < departments.length - 1) {
                                deptHtml += '<hr class="my-3" />';
                            }
                            peopleWrap.append(deptHtml);
                        });

        // --- BƯỚC 2: Binding ngược lại từ textbox ---
        // Lấy chuỗi tên từ textbox, ví dụ: "admin, dayi"
                        //var existingNamesStr = $('#<%= txtUserJoin.ClientID %>').val();
                        var existingNamesStr = $('#' + targetInputId).val();
                        console.log(existingNamesStr);

                        if (existingNamesStr) {
                            // Tách chuỗi thành một mảng các tên
                            // .split(',') -> ["admin", " dayi"]
                            // .map(name => name.trim()) -> ["admin", "dayi"] (loại bỏ khoảng trắng thừa)
                            var existingNames = existingNamesStr.split(',').map(name => name.trim());

                            // Chuyển mảng thành một Set để tra cứu nhanh hơn
                            var nameSet = new Set(existingNames);

                            // Duyệt qua tất cả các checkbox vừa được tạo ra
                            peopleWrap.find('.form-check-input').each(function () {
                                var checkbox = $(this);
                                // Lấy tên người dùng từ thẻ <span> bên cạnh
                                var userName = checkbox.siblings('span').text().trim();

                                // Nếu tên này có trong Set, đánh dấu checkbox là đã chọn
                                if (nameSet.has(userName)) {
                                    checkbox.prop('checked', true);
                                }
                            });
                        }
                    },
                    // --- Phần error giữ nguyên ---
                    error: function (xhr, status, error) {
                        console.error("Error fetching department data:", error);
                        peopleWrap.html('<p class="text-center text-danger">Failed to load data. Please try again.</p>');
                    }
                });
            }

            // TODO: Xử lý sự kiện click nút "儲存" (Lưu)
            $('#vmSave').on('click', function () {
                let selectedNames = [];
                let selectedIds = [];

                // Lấy TẤT CẢ các checkbox đã được chọn trong modal, bất kể chúng đang bị ẩn hay hiện
                // Điều này đảm bảo lựa chọn của người dùng được giữ lại ngay cả khi họ đang lọc
                $('#viewerModal .people-wrap .form-check-input:checked').each(function () {
                    // Lấy User ID từ thuộc tính 'value'
                    selectedIds.push($(this).val());
                    // Lấy User Name từ span đi kèm
                    selectedNames.push($(this).siblings('span').text());
                });

            // 1. Gán tên người dùng vào textbox, ngăn cách bởi dấu phẩy và dấu cách
            //    ví dụ: "admin, dayi"
                //$('#<%= txtUserJoin.ClientID %>').val(selectedNames.join(', '));
                $('#' + targetInputId).val(selectedNames.join(', '));
                console.log(targetInputId);

                // 2. (Tùy chọn nâng cao) Nếu bạn cần gửi cả ID về server,
                //    bạn có thể tạo một HiddenField và lưu các ID vào đó.
                //    Ví dụ: <asp:HiddenField ID="hidSelectedUserIds" runat=join(','));
           <%--//$('#<%= hidSelectedUserIds.ClientID %>').val(selectedIds.join(','));   --%>

                // 3. Đóng modal sau khi đã lưu
                var modalEl = document.getElementById('viewerModal');
                var modalInstance = bootstrap.Modal.getInstance(modalEl);
                if (modalInstance) {
                    modalInstance.hide();
                }

                if (targetInputId === 'detailInternalUsers') {
                    $('#dateDetailModal').modal('show');
                }

            });

            // TODO: Thêm sự kiện 'change' cho dropdown để lọc danh sách nhân viên
            ddlDepartment.on('change', function () {
                // Lấy DeptId từ value của dropdown (ví dụ: "0042")
                var selectedDeptId = $(this).val();

                var allDeptBlocks = peopleWrap.find('.dept-block');

                if (selectedDeptId === "") {
                    // Nếu chọn "部門" (tất cả), hiển thị tất cả
                    allDeptBlocks.show();
                    peopleWrap.find('hr').show();
                } else {
                    // Ẩn tất cả trước
                    allDeptBlocks.hide();
                    peopleWrap.find('hr').hide();

                    // Chỉ hiển thị khối có data-dept-id khớp
                    // Dùng bộ lọc thuộc tính của jQuery `[data-attribute='value']`
                    var targetBlock = peopleWrap.find(`.dept-block[data-dept-id='${selectedDeptId}']`);
                    targetBlock.show();
                }
            });
        });
    </script>

    <!-- Handle in modal bookinglist -->
    <script>
        $(document).ready(function () {
            // 1. handle choose checkbox > just can choose one data (1 line)
            $(document).on('change', '.chk-cus-item', function () {
                if ($(this).is(':checked')) {
                    $('.chk-cus-item').not(this).prop('checked', false);
                }
            });

            // 2. if modal show > will be call function load data
            var cusSelectModal = document.getElementById('cusSelectModal');
            if (cusSelectModal) {
                cusSelectModal.addEventListener('show.bs.modal', function () {
                    loadBookingDataToTable();
                });
            }
        });

        // Load data function
        function loadBookingDataToTable() {
            // Get tbody of table
            var tbody = $('#tblCusSelect tbody');

            // show loading text
            tbody.html('<tr><td colspan="5" class="text-center">Loading data...</td></tr>');

            // Call API
            $.ajax({
                type: "POST",
                url: "MeetingRes_detail.aspx/LoadBookingList",
                data: '{}',
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (response) {
                    // parre json from backend
                    var data;
                    try {
                        data = (typeof response.d === 'string') ? JSON.parse(response.d) : response.d;
                    } catch (e) {
                        data = response.d;
                    }

                    console.log("Dữ liệu nhận được:", data);

                    // Empty table before fill data
                    tbody.empty();

                    // Check if not have data > show text
                    if (!data || (Array.isArray(data) && data.length === 0)) {
                        tbody.append('<tr><td colspan="5" class="text-center text-muted">No data available.</td></tr>');
                        return;
                    }

                    // --- Draw table UI ---
                    $.each(data, function (index, item) {
                        // 1. Format date (YYYY/MM/DD)
                        var dateDisplay = "";
                        if (item.MeetingDate) {
                            // ASP.NET JSON Date thường là "/Date(ms)/", cần lấy phần số
                            var ms = parseInt(item.MeetingDate.replace(/\/Date\(([-]?\d+)\)\//, '$1'));
                            if (!isNaN(ms)) {
                                var d = new Date(ms);
                                dateDisplay = d.getFullYear() + "/" +
                                    (d.getMonth() + 1).toString().padStart(2, '0') + "/" +
                                    d.getDate().toString().padStart(2, '0');
                            }
                        }

                        // 2. Create body data
                        // Column 1: Checkbox 
                        // Column 2: ID
                        // Column 3: Subject
                        // Column 4: Date
                        // Column 5: Meet people
                        var row = `
                        <tr>
                            <td class="text-center">
                                <input type="checkbox" class="form-check-input chk-cus-item" 
                                       value="${item.BookingID}" 
                                       data-id="${item.Subject}" />
                            </td>
                            <td>${item.BookingID}</td>
                            <td>${item.Subject}</td>
                            <td>${item.Companyname}</td>

                            <td class="text-nowrap">${dateDisplay}</td>
                            <td class="text-nowrap">${item.StartHHmm}-${item.EndHHmm}</td>

                            <td>${item.MeetPeople}</td>
                        </tr>`;

                        tbody.append(row);
                    });
                },
                error: function (xhr, status, error) {
                    console.error("Lỗi Ajax:", error);
                    tbody.html('<tr><td colspan="5" class="text-center text-danger">Error: Could not load data.</td></tr>');
                }
            });
        }

        // Get ID was choosen in modal
        function getSelectedBookingID() {
            // Find row was select
            var selectedCheckbox = $('.chk-cus-item:checked');

            if (selectedCheckbox.length > 0) {
                // Get ID of row by data-id
                var bookingID = selectedCheckbox.val();

                $('#hidBookingID').val(bookingID);

                console.log("ID đã chọn là: " + bookingID);
                return bookingID;
            } else {
                console.log("Chưa có dòng nào được chọn.");
                return null;
            }
        }

        // Handle button SAVE
        $('#btnSaveCusSelection').on('click', function () {
            // Get ID of row selected
            var selectedID = getSelectedBookingID();

            if (selectedID != null) {
                console.log('info_customer', document.getElementById('info_customer'));

                // Call data depend on ID was choosen
                fetchAndFillBookingDetail(selectedID);

                // close modal if have row was choosen
                var modalEl = document.getElementById('cusSelectModal');
                var modalInstance = bootstrap.Modal.getInstance(modalEl);
                if (modalInstance) {
                    modalInstance.hide();
                }
            } else {
                // if not any row was checked after click button save > show alert
                alert("請選擇 một dòng / Please select one row.");
            }
        });

        // Call data by ID after one row was choosen
        function fetchAndFillBookingDetail(id) {
            $.ajax({
                type: "POST",
                url: "MeetingRes_detail.aspx/GetBookingDetail",
                data: JSON.stringify({ bookingID: id }), // send id for backend
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (response) {
                    var data = response.d;
                    if (data) {
                        console.log("Toàn bộ dữ liệu:", data);

                        // ===== XỬ LÝ DỮ LIỆU BẢNG A (booking) =====
                        var detail = data.booking;

                        // Render data to textbox depend on column
                        $('#<%= txtCompany.ClientID %>').val(detail.Booking_CompanyName);
                        $('#<%= txtContact.ClientID %>').val(detail.Booking_CompanyName);
                        $('#<%= txtPhone.ClientID %>').val(detail.Booking_Phone);
                        $('#<%= txtCusname.ClientID %>').val(detail.Booking_CustomerName);
                        $('#<%= txtCusID.ClientID %>').val(detail.Booking_CustomerID);
                        $('#<%= txtVehicleType.ClientID %>').val(detail.Booking_VehicleType);
                        $('#<%= txtVehicalNumber.ClientID %>').val(detail.Booking_VehicleNumber);
                        //$('#<%= IsTruck.ClientID %>').val(detail.Booking_IsTruck);
                        $('#<%= IsTruck.ClientID %>').prop('checked', detail.Booking_IsTruck == 1);
                        $('#<%= txtNote.ClientID %>').val(detail.Booking_Note);
                        $('#<%= txtEmail.ClientID %>').val(detail.Booking_Email);




                        // Date
                        var meetingDate = toYMD(detail.Booking_MeetingDate);
                        if (meetingDate) {
                            $('#dtDate').val(meetingDate);
                        }


                        console.log('detail.Booking_StartTime raw =', detail.Booking_StartTime);
                        console.log('toHHmm(start)=', toHHmm(detail.Booking_StartTime));
                        console.log('tmStart element=', document.getElementById('tmStart'));

                        $('#tmStart').val(detail.StartHHmm || '');
                        $('#tmEnd').val(detail.EndHHmm || '');

                        // Start time
                        //var startTime = toHHmm(detail.Booking_StartTime);
                        //if (startTime) {
                        //    $('#tmStart').val(startTime);
                        //}

                        //// End time
                        //var endTime = toHHmm(detail.Booking_EndTime);
                        //if (endTime) {
                        //    $('#tmEnd').val(endTime);
                        //}

                        // Show div info of Customer
                        document.getElementById("info_customer").style.display = "block";

                        // ===== XỬ LÝ DỮ LIỆU BẢNG B (participants) =====
                        var participants = data.details; // Array of participants
                        var participantsHtml = '';

                        if (participants && participants.length > 0) {
                            participants.forEach(function (participant) {
                                // Thay tên cột cho đúng với bảng B của bạn
                                var name = participant.BookingOP_Name || '';
                                var email = participant.BookingOP_Email || '';

                                // Build HTML cho mỗi participant (giống như C# code bạn đưa)
                                participantsHtml +=
                                    "<div class='form-row participant-row'>" +
                                    "<div style='width: 110px; flex-shrink: 0;'></div>" +
                                    "<input type='text' name='participant_name' class='form-control w-160' readonly value='" + escapeHtml(name) + "'>" +
                                    "<input type='email' name='participant_email' class='form-control w-240' readonly value='" + escapeHtml(email) + "'>" +
                                    "</div>";
                            });

                            // Render vào container
                            $('#participantsContainer').html(participantsHtml);

                            console.log("Đã render " + participants.length + " participants");
                        } else {
                            // Nếu không có participants
                            //$('#participantsContainer').html("<p style='padding: 10px; color: #999;'>Chưa có người tham gia</p>");
                        }


                        // ===== SWITCH TO BOOKING MODE =====
                        window.__bookingMode = 'fromBooking';

                        // Hide IsLong block
                        hideIsLong();

                        // Lock date & time (readonly, KHÔNG disabled)
                        lockDateTime();

                        //// 🔓 đảm bảo cho submit
                        //const btn = document.getElementById('btnSubmit');
                        //if (btn) btn.disabled = false;

                        // 🔴 RESET ROOM STATE VÌ BOOKING ĐÃ ĐỔI
                        resetRoomAfterBookingChange();
                    }
                },
                error: function (xhr, status, error) {
                    console.error("Lỗi khi load chi tiết:", error);
                }
            });
        }

        // Helper function để escape HTML (tránh XSS)
        function escapeHtml(text) {
            if (!text) return '';
            var map = {
                '&': '&amp;',
                '<': '&lt;',
                '>': '&gt;',
                '"': '&quot;',
                "'": '&#039;'
            };
            return text.replace(/[&<>"']/g, function (m) { return map[m]; });
        }

        // Handle filter into searchbox (realtime after text was write)
        $('#cusSearchInput').on('keyup', function () {
            // 1. Lấy từ khóa tìm kiếm và chuyển về chữ thường
            var value = $(this).val().toLowerCase(); // *1

            // 2. Through each row (tr) in the table body (tbody).
            $('#tblCusSelect tbody tr').filter(function () {
                // 3. Get all data of this row
                // .text() to link all text in row become a string
                // .toLowerCase(); to similar to *1 above
                var rowText = $(this).text().toLowerCase();

                // 4. if keyword have in <tr> > show otherwise > hide
                // toggle(true) = show | indexOf > -1
                // toggle(false) = hide | indexOf = -1
                $(this).toggle(rowText.indexOf(value) > -1);
            });
        });


        // function convert time
        function toHHmm(val) {
            if (!val) return '';

            if (typeof val === 'string') {
                // ✅ support both /Date(123)/ and /Date(-123)/
                const m = /\/Date\((-?\d+)\)\//.exec(val);
                if (m) {
                    const d = new Date(parseInt(m[1], 10));
                    const hh = String(d.getHours()).padStart(2, '0');
                    const mm = String(d.getMinutes()).padStart(2, '0');
                    return `${hh}:${mm}`;
                }

                // ISO datetime: 2026-02-23T08:30:00
                if (val.includes('T')) {
                    const d = new Date(val);
                    if (!isNaN(d)) {
                        const hh = String(d.getHours()).padStart(2, '0');
                        const mm = String(d.getMinutes()).padStart(2, '0');
                        return `${hh}:${mm}`;
                    }
                }

                // "08:30:00" hoặc "08:30"
                const t = /^(\d{1,2}):(\d{2})/.exec(val.trim());
                if (t) return String(t[1]).padStart(2, '0') + ':' + t[2];

                return '';
            }

            return '';
        }


        // Convert ASP.NET JSON date to yyyy-MM-dd
        // function convert date
        function toYMD(val) {
            if (!val) return '';

            var m = /\/Date\((\d+)\)\//.exec(val);
            if (m) {
                var d = new Date(parseInt(m[1], 10));
                // ❗ DÙNG local date, KHÔNG dùng toISOString
                var yyyy = d.getFullYear();
                var mm = String(d.getMonth() + 1).padStart(2, '0');
                var dd = String(d.getDate()).padStart(2, '0');
                return yyyy + '-' + mm + '-' + dd;
            }

            // fallback
            var d2 = new Date(val);
            if (!isNaN(d2)) {
                var yyyy2 = d2.getFullYear();
                var mm2 = String(d2.getMonth() + 1).padStart(2, '0');
                var dd2 = String(d2.getDate()).padStart(2, '0');
                return yyyy2 + '-' + mm2 + '-' + dd2;
            }

            return '';
        }


        // lock datetime after choose booking
        function lockDateTime() {
            const date = document.getElementById('dtDate');
            const start = document.getElementById('tmStart');
            const end = document.getElementById('tmEnd');

            if (date) {
                date.readOnly = true;
                date.classList.add('bg-light');
            }

            if (start) {
                start.readOnly = true;
                start.classList.add('bg-light');
            }

            if (end) {
                end.readOnly = true;
                end.classList.add('bg-light');
            }
        }


        // Hide islong when choose booking
        function hideIsLong() {
            const chk = document.getElementById('IsLong');
            if (!chk) return;

            // clear trạng thái long-term nếu có
            chk.checked = false;

            // clear hidden long-term date
            //const sd = document.getElementById('startDate');
            //const ed = document.getElementById('endDate');
            //if (sd) sd.value = '';
            //if (ed) ed.value = '';

            //// hide cả block
            //const wrap = chk.closest('.form-check');
            //if (wrap) wrap.style.display = 'none';
        }


    </script>


    <!-- #endregion  -->


</body>
</html>


<!-- change language -->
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
                loadPath: 'locales/{{lng}}/MeetingRes_detail.json'
            }
        }, function (err, t) {
            jqueryI18next.init(i18next, $);
            console.log("i18next current lang:", i18next.language);
            updateContent();
        });

    function updateContent() {
        $('[data-i18n]').localize();
        $('#btnSubmit').val(i18next.t('save'));
        $('#btnSaveDetail').val(i18next.t('save'));
        $('#btnNotApprove').val(i18next.t('notapprove'));
        $('#btnApprove').val(i18next.t('approve'));
    }

</script>

<!-- #region Detail mode  -->

<!-- HANDLE CHECKBOX -->
<script>
    document.addEventListener('DOMContentLoaded', function () {
        var chkCancel = document.getElementById('chkCancel');
        var chkDone = document.getElementById('chkDone');
        var chkSendMail = document.getElementById('chkSendMail');

        const sendMailWrap = chkSendMail.closest('.form-check');

        //const hasCustomer = document.getElementById('info_customer') !== null;
        const hid = document.getElementById('hidBookingID');
        const hasCustomer = !!(hid && hid.value);


        function syncSendMail() {
            if (!hasCustomer || !chkDone.checked) {
                sendMailWrap.style.display = 'none';
                chkSendMail.checked = false;
            } else {
                sendMailWrap.style.display = 'block';
            }
        }

        chkDone.addEventListener('change', function () {
            chkCancel.checked = false;
            syncSendMail();
        });

        chkCancel.addEventListener('change', function () {
            chkDone.checked = false;
            syncSendMail();
        });

        // init khi load trang
        syncSendMail();


    });
</script>

<!-- handle data for modal long-term -> new ui modal can delete -->
<script>
    // 1. Open modal long-term when click to button long-term
    function openLongTerm() {
        const groupId = $('#hdBookingGroupId').val();
        if (!groupId) return;

        $('#dateListModal').modal('show');
        loadMeetingDateList(groupId); // Gọi hàm mới ở đây
        //testRenderBookingDateList();
    }

    // 1. Gọi AJAX để lấy dữ liệu từ hàm GetMeetingDateList
    function loadMeetingDateList(groupId) {
        $.ajax({
            url: 'MeetingRes_detail.aspx/GetMeetingDateList', // Tên hàm C# backend mới
            type: 'POST',
            contentType: 'application/json; charset=utf-8',
            data: JSON.stringify({ groupId: groupId }),
            dataType: 'json',
            success: function (res) {
                if (!res.d) return;
                renderMeetingDateList(res.d); // Đổ dữ liệu ra View
                //renderBookingDateList(res.d);
            },
            error: function (err) {
                console.error(err);
                alert('Tải dữ liệu danh sách ngày thất bại / Load date list failed');
            }
        });
    }

    // 2. Render UI attach data
    // 2.1 Css class to display correct status
    function getStatusDisplay(statusCode) {
        // Cấu hình mặc định
        //let display = { text: statusCode, cssClass: '', i18nKey: '' };
        let display = { text: statusCode, cssClass: '' };


        switch (statusCode.toString()) {
            case "0": // Pending
                display.text = "待審核";
                display.cssClass = "text-primary fw-bold"; // blue
                break;
            case "1": // Approved
                display.text = "審核通過";
                display.cssClass = "text-success fw-bold"; // green
                //display.i18nKey = "status_active";
                break;
            case "2": // Canceled
                display.text = "取消";
                display.cssClass = "text-danger fw-bold"; // badge-canceled
                //display.i18nKey = "status_canceled";
                break;
            case "3": // Not Approve
                display.text = "審核未通過";
                display.cssClass = "text-secondary fw-bold"; // Chữ xám
                //display.i18nKey = "status_completed";
                break;
            default:
                display.text = "未知"; // Không xác định
                display.cssClass = "text-secondary";
                //display.i18nKey = "status_unknown";
                break;
        }
        return display;
    }
    // 2.2 Render ui
    function renderMeetingDateList(data) {
        const $tbody = $('#dateListTableBody');
        $tbody.empty();

        let activeDaysCount = 0;

        // 🚀 THÊM DÒNG NÀY: Control 3 month
        if (data.items && data.items.length > 0) {
            // 1. Get start date then Cast "2026/03/01" to "2026-03-01" for JS 
            const safeDateStr = data.items[0].date.replace(/\//g, '-');

            // 2. Convert to date format
            const firstDate = new Date(safeDateStr + 'T00:00:00');


            // 3. Canculate the end date: 3 month from the start date
            const maxDate = new Date(firstDate.getFullYear(), firstDate.getMonth() + 3, firstDate.getDate());

            // 4. Cast to yyyy-mm-dd for assign to input <type="date">
            const pad2 = n => String(n).padStart(2, '0');
            window.__longTermMaxDate = `${maxDate.getFullYear()}-${pad2(maxDate.getMonth() + 1)}-${pad2(maxDate.getDate())}`;

        }
        // =========================================================

        // 🚀 THÊM MỚI: Lấy mốc 0h00 của ngày Hôm Nay để so sánh (cho chỉnh sừa nếu chưa tới hạn)
        const todayObj = new Date();
        todayObj.setHours(0, 0, 0, 0);

        if (data.items && data.items.length > 0) {
            data.items.forEach(function (item) {

                // Get meeting id & review mode
                const hid = document.getElementById('hidReviewmode');
                //const isReview = !!(hid && hid.value);
                const isReview = hid.value;

                console.log(hid.value);

                // --- handle status ---
                const statusInfo = getStatusDisplay(item.status);
                const translatedStatus = i18next.t("status_" + item.status) || statusInfo.text;
                const colStatusHtml = `<span class="${statusInfo.cssClass}">${translatedStatus}</span>`;

                // dont count status 2 and 3 (cancel and not approve)
                if (item.status.toString() !== "2" && item.status.toString() !== "3") {
                    activeDaysCount++;
                }
                // ==========================================

                // 🚀 Check date of this data is in the past?
                const itemDateStr = item.date.replace(/\//g, '-');
                const itemDateObj = new Date(itemDateStr + 'T00:00:00');
                const isPast = itemDateObj < todayObj; // True if date of data < today

                let colCheckbox = '';
                let colDate = '';
                let trClass = '';


                if (isPast) {
                    // ⛔ if is in the past -> clock checkbox
                    colCheckbox = `<input class="form-check-input row-checkbox" type="checkbox" disabled style="opacity: 0.3; border-radius: 50%;">`;
                    colDate = `<span class="date-text-canceled">${item.date}</span>`;
                    trClass = 'row-canceled';
                }
                else {
                    // if mode is view > clock checkbox
                    if (isReview=="view") {
                        colCheckbox = `<input class="form-check-input row-checkbox" type="radio" disabled style="opacity: 0.7; border-radius: 50%;">`;
                    }
                    else if (isReview === "review") // if mode is review > just open checkbox have status is 0 (pending) else clock it
                    {
                        if (item.status.toString() === "0") {
                            colCheckbox = `<input class="form-check-input row-checkbox" type="checkbox" name="dateSelect" value="${item.id}" style="border-radius: 50%;">`;
                        } else {
                            colCheckbox = `<input class="form-check-input row-checkbox" type="checkbox" disabled style="opacity: 0.3; border-radius: 50%;">`;
                        }

                    }  
                    else // if is edit mode > can click the day which was not expired
                    {
                        colCheckbox = `<input class="form-check-input row-checkbox" type="checkbox" name="dateSelect" value="${item.id}" style="border-radius: 50%;">`;
                    }

                    colDate = `
                        <a href="javascript:void(0);" class="date-link" data-date="${item.date}" data-id="${item.id}" style="color: #285b8a; font-weight: bold; text-decoration: underline;">
                            ${item.date}
                        </a>`;

                }

                // Render HTML
                let rowHtml = `
                    <tr class="${trClass}">
                        <td>${colCheckbox}</td>
                        <td class="date-text">${colDate}</td>
                        <td>${item.time}</td>
                        <td>${item.room}</td>
                        <td>${colStatusHtml}</td>
                    </tr>
                `;
                $tbody.append(rowHtml);
            });
        } else {
            $tbody.append(`
            <tr>
                <td colspan="5" class="text-center text-muted">Không có dữ liệu / 無資料</td>
            </tr>
        `);
        }

        // Update sum date valid
        $('#totalDaysCount').text(activeDaysCount);

        if (typeof handleCheckboxAndButtonLogic === "function") {
            handleCheckboxAndButtonLogic();
        }
    }

    // 3. Control checkbox and button
    function handleCheckboxAndButtonLogic() {
        // 1. Just get checkbox not disabled
        const $activeCheckboxes = $('.row-checkbox:not(:disabled)');
        const $btnReiew = $('#btnReviewSelected');
        const $btnDelete = $('#btnDeleteSelected');
        const $checkAll = $('#checkAllDates');

        // disabled button Review - Delete - Checkall when open modal
        $btnReiew.prop('disabled', true);
        $btnDelete.prop('disabled', true);
        $checkAll.prop('checked', false);

        // If all day was disabled
        if ($activeCheckboxes.length === 0) {
            $checkAll.prop('disabled', true); // disabled checkall
            return;
        } else {
            $checkAll.prop('disabled', false); // enabled checkall
        }

        // 2. Event when user check(tick) row
        $activeCheckboxes.on('change', function () {
            // count row was checked
            const checkedCount = $('.row-checkbox:not(:disabled):checked').length;
            const totalActiveCount = $activeCheckboxes.length;

            // if have row checked > open button delete
            $btnReiew.prop('disabled', checkedCount === 0);
            $btnDelete.prop('disabled', checkedCount === 0);

            // Checkall will auto checked if all row in table checked 
            $checkAll.prop('checked', checkedCount === totalActiveCount && totalActiveCount > 0);
        });

        // 3. Event check all
        // Dùng .off() để xóa sự kiện cũ trước khi gán (tránh lỗi click 1 cái chạy 2 lần)
        $checkAll.off('change').on('change', function () {
            const isChecked = $(this).is(':checked');

            // CHỈ tick/bỏ tick những ô HỢP LỆ
            $activeCheckboxes.prop('checked', isChecked);

            // Kích hoạt lại sự kiện change để tính toán lại trạng thái Nút Xóa
            if ($activeCheckboxes.length > 0) {
                $activeCheckboxes.first().trigger('change');
            }
        });
    }

    // 4. Ajax to get data of single date
    function loadMeetingDetail(meetingId) {
        $.ajax({
            url: 'MeetingRes_detail.aspx/GetMeetingDetail', // Tên hàm C# bạn vừa sửa
            type: 'POST',
            contentType: 'application/json; charset=utf-8',
            data: JSON.stringify({ meetingId: meetingId }), // Truyền tham số
            dataType: 'json',
            success: function (res) {
                // Kiểm tra xem có dữ liệu trả về không
                if (!res.d) {
                    alert("Không tìm thấy dữ liệu chi tiết! / 找不到詳細資料!");
                    return;
                }

                const data = res.d;

                // ==========================================
                // 🚀 THÊM MỚI: LƯU TRẠNG THÁI GỐC ĐỂ LOẠI TRỪ CHECK TRÙNG
                // ==========================================
                const parseHm = s => {
                    const m = /^(\d{1,2}):(\d{2})/.exec(s);
                    return m ? (+m[1]) * 60 + (+m[2]) : null;
                };
                window.__currentEditOrigin = {
                    room: data.room,
                    date: data.date,
                    startMin: parseHm(data.startTime),
                    endMin: parseHm(data.endTime)
                };
                // ==========================================


                // Đổ dữ liệu vào các ô input bằng ID đã đặt ở trên
                $('#detailDateInput').val(data.date);
                $('#detailStartTime').val(data.startTime);
                $('#detailEndTime').val(data.endTime);
                //$('#ddRoomDe').val(data.room);

                // Dùng đoạn này để tìm thẻ option có CHỮ giống với data.room và chọn nó
                $("#ddRoomDe option").filter(function () {
                    return $(this).text() === data.room;
                }).prop('selected', true);

                //$('#detailRoom').val(data.room);
                $('#detailInternalUsers').val(data.internalUsers);
                $('#detailExternalUsers').val(data.externalUsers);

                // 🚀 THÊM MỚI: Kích hoạt check lại UI ngay sau khi đổ data xong
                if (typeof clampAndSnapDe === "function") {
                    clampAndSnapDe();
                    checkConflictsDe();
                    validateAndToggleBtnDe();
                }

            },
            error: function (err) {
                console.error(err);
                alert('Lỗi tải dữ liệu chi tiết! / 載入詳細資料失敗!');
            }
        });
    }

    // 5. Ajax to change status = 2 (cancel)
    function updateItemsByIds(ids) {

        var delReason = document.getElementById('txtdel_Reason').value;

        $.ajax({
            url: 'MeetingRes_detail.aspx/UpdateByIds',
            type: 'POST',
            contentType: 'application/json; charset=utf-8',
            data: JSON.stringify({ ids: ids, reason: delReason }),
            dataType: 'json',
            success: function (response) {
                var result = response.d; // WebForms luôn wrap trong .d
                if (result.success) {
                    //console.log('Thành công:', result.message);
                    //alert("Cập nhật thành công!");
                    //$('#dateListModal').modal('hide');

                    alert(i18next.t("alert_success"));

                    // hide modal delete reason
                    $('#deleteModal').modal('hide');

                    // open again modal list long-term
                    //$('#dateListModal').modal('show');
                    const groupId = $('#hdBookingGroupId').val();
                    if (!groupId) return;

                    $('#dateListModal').modal('show');
                    loadMeetingDateList(groupId); // Gọi hàm mới ở đây
                } else {
                    console.error('Lỗi:', result.message);
                }
            },
            error: function (xhr) {
                console.error('AJAX Error:', xhr.responseText);
            }
        });
    }

    // 6. Ajax handle for Not Approve single date in long-term
    function NotApprove(ids) {

        $.ajax({
            url: 'MeetingRes_detail.aspx/NotApprove',
            type: 'POST',
            contentType: 'application/json; charset=utf-8',
            data: JSON.stringify({ ids: ids}),
            dataType: 'json',
            success: function (response) {
                var result = response.d; // WebForms luôn wrap trong .d
                if (result.success) {

                    alert(i18next.t("alert_success"));

                    // hide modal delete reason
                    $('#reviewModal').modal('hide');

                    const groupId = $('#hdBookingGroupId').val();
                    if (!groupId) return;

                    $('#dateListModal').modal('show');
                    loadMeetingDateList(groupId); 
                } else {
                    console.error('Lỗi:', result.message);
                }
            },
            error: function (xhr) {
                console.error('AJAX Error:', xhr.responseText);
            }
        });
    }

    // 7. Ajax handle for Approve single date in long-term
    function Approve(ids) {

        $.ajax({
            url: 'MeetingRes_detail.aspx/Approve',
            type: 'POST',
            contentType: 'application/json; charset=utf-8',
            data: JSON.stringify({ ids: ids }),
            dataType: 'json',
            success: function (response) {
                var result = response.d; // WebForms luôn wrap trong .d
                if (result.success) {

                    alert(i18next.t("alert_success"));

                    // hide modal delete reason
                    $('#reviewModal').modal('hide');

                    const groupId = $('#hdBookingGroupId').val();
                    if (!groupId) return;

                    $('#dateListModal').modal('show');
                    loadMeetingDateList(groupId);
                } else {
                    console.error('Lỗi:', result.message);
                }
            },
            error: function (xhr) {
                console.error('AJAX Error:', xhr.responseText);
            }
        });
    }

    // 8. This block control value in txtReason to enable or disable button confirm cancel #btnConfirmCancel (Modal delete)
    function toggleCancelBtn() {
        const reasonEl = document.getElementById('txtdel_Reason');
        const hasValue = reasonEl && reasonEl.value.trim() !== '';
        $('#btnConfirmCancel').prop('disabled', !hasValue);
    }

    // run when modal open / page load
    toggleCancelBtn();

    // run realtime when user type in
    $(document).on('input change', '#txtdel_Reason', toggleCancelBtn);
    // This block control value in txtReason to enable or disable button confirm (Modal delete)


    // ==========================================
    // Global - Handle event of button
    // ==========================================
    $(document).ready(function () {

        // 1. Bắt sự kiện khi click vào chữ Ngày (class .date-link)
        // Event when click into single date in modal
        $(document).on('click', '.date-link', function () {
            const selectedId = $(this).data('id');

            // 1. Gán ID vào thẻ ẩn
            $('#hdDetailMeetingId').val(selectedId);

            // 2. Clear (xóa trắng) data cũ trên form trước khi load data mới cho chuyên nghiệp
            $('#detailDateInput, #detailStartTime, #detailEndTime, #detailRoom, #detailInternalUsers, #detailExternalUsers').val('');

            // 3. Gọi AJAX để lấy và đổ dữ liệu mới
            loadMeetingDetail(selectedId);

            // Ẩn modal danh sách hiện tại
            $('#dateListModal').modal('hide');

            // Lấy ngày hôm nay định dạng yyyy-mm-dd
            let today = new Date().toISOString().split('T')[0];

            // Khóa không cho chọn ngày quá khứ trong ô Ngày của Modal
            $('#detailDateInput').attr('min', today);

            // Hiện modal chi tiết lên
            $('#dateDetailModal').modal('show');
        });

        // 2. validate form modify single date in long-term
        $('.btn-validate-save').on('click', function (e) {

            // Lấy giá trị các ô bắt buộc
            const dateValue = $('#detailDateInput').val().trim();
            const startValue = $('#detailStartTime').val().trim();
            const endValue = $('#detailEndTime').val().trim();
            const internalUsersValue = $('#detailInternalUsers').val().trim();

            // alert
            let errorMsg = "";


            if (!dateValue) errorMsg += (i18next.t("null_date") || "- Vui lòng chọn Ngày.\n");
            if (!startValue || !endValue) errorMsg += (i18next.t("null_time") || "- Vui lòng chọn Ngày.\n");
            if (!internalUsersValue) errorMsg += (i18next.t("null_employee") || "- Vui lòng chọn Người nội bộ.\n");


            // --- If error > alert ---
            if (errorMsg !== "") {
                hideOverlay(); // dont show overlay

                alert(errorMsg);

                // 🚨 prevent submit to server
                e.preventDefault();
                return false;
            }


        });

        // 3. Event delete single date - btnConfirmCancel
        $('#btnConfirmCancel').on('click', function () {

            // Tạo một mảng rỗng để chứa các giá trị được chọn
            let selectedValues = [];

            // Lặp qua tất cả các checkbox đang được tick (checked)
            $('input[name="dateSelect"]:checked').each(function () {
                selectedValues.push($(this).val()); // Push value vào mảng
            });

            // Kiểm tra nếu mảng rỗng (nghĩa là chưa chọn cái nào)
            if (selectedValues.length === 0) {
                alert("Vui lòng chọn ít nhất một ngày để xóa! / 請選擇要刪除的日期!");
                return;
            }

            // In ra console mảng các giá trị đã chọn để test
            console.log("Chuẩn bị xóa các dòng có giá trị: ", selectedValues);

            // Bạn có thể test nhanh bằng lệnh alert
            // alert("Sẽ thực hiện xóa: " + selectedValues.join(', '));

            updateItemsByIds(selectedValues);

        });

        // 4. Event not approve single date - btnNotApprove
        $('#btnNotApprove').on('click', function () {

            // Tạo một mảng rỗng để chứa các giá trị được chọn
            let selectedValues = [];

            // Lặp qua tất cả các checkbox đang được tick (checked)
            $('input[name="dateSelect"]:checked').each(function () {
                selectedValues.push($(this).val()); // Push value vào mảng
            });

            // Kiểm tra nếu mảng rỗng (nghĩa là chưa chọn cái nào)
            if (selectedValues.length === 0) {
                alert("Vui lòng chọn ít nhất một ngày để duyệt! / 請選擇要刪除的日期!");
                return;
            }

            // In ra console mảng các giá trị đã chọn để test
            console.log("Chuẩn bị không duyệt các dòng có giá trị: ", selectedValues);

            // Bạn có thể test nhanh bằng lệnh alert
            // alert("Sẽ thực hiện xóa: " + selectedValues.join(', '));

            NotApprove(selectedValues);

        });

        // 5. Event not approve single date - btnNotApprove
        $('#btnApprove').on('click', function () {

            // Tạo một mảng rỗng để chứa các giá trị được chọn
            let selectedValues = [];

            // Lặp qua tất cả các checkbox đang được tick (checked)
            $('input[name="dateSelect"]:checked').each(function () {
                selectedValues.push($(this).val()); // Push value vào mảng
            });

            // Kiểm tra nếu mảng rỗng (nghĩa là chưa chọn cái nào)
            if (selectedValues.length === 0) {
                alert("Vui lòng chọn ít nhất một ngày để duyệt! / 請選擇要刪除的日期!");
                return;
            }

            // In ra console mảng các giá trị đã chọn để test
            console.log("Chuẩn bị duyệt các dòng có giá trị: ", selectedValues);

            // Bạn có thể test nhanh bằng lệnh alert
            // alert("Sẽ thực hiện xóa: " + selectedValues.join(', '));

            Approve(selectedValues);

        });

        // 6. btnBackToList in dateDetailModal
        $('#btnBackToList').on('click', function () {
            // Ẩn modal chi tiết
            $('#dateDetailModal').modal('hide');

            // Mở lại modal danh sách
            $('#dateListModal').modal('show');
        });

        // 7. btnReturn in deleteModal
        $('#btnReturn').on('click', function () {
            // hide modal delete reason
            $('#deleteModal').modal('hide');

            // open again modal list long-term
            $('#dateListModal').modal('show');
        });

        // 8. btnClose in reviewModal
        $('#btnClose').on('click', function () {
            // hide modal review
            $('#reviewModal').modal('hide');

            // open again modal list long-term
            $('#dateListModal').modal('show');
        });
    });


    // ===============================
    // POLICY + CONFLICT FOR MODAL (dateDetailModal)
    // Apply for: #ddRoomDe, #detailDateInput, #detailStartTime, #detailEndTime
    // ===============================
    (function () {

        // create string format today yyyy-mm-dd
        const pad2 = n => String(n).padStart(2, '0');
        const todayStr = () => {
            const d = new Date();
            return `${d.getFullYear()}-${pad2(d.getMonth() + 1)}-${pad2(d.getDate())}`;
        };

        // Format time to compare
        const parseHm = s => {
            if (!s) return null;
            const m = /^(\d{1,2}):(\d{2})(?::\d{2})?$/.exec(String(s).trim());
            if (!m) return null;
            const h = +m[1], mi = +m[2];
            if (h < 0 || h > 23 || mi < 0 || mi > 59) return null;
            return h * 60 + mi;
        };

        // Format minute
        const fmtHm = mins => {
            mins = Math.max(0, Math.min(1439, mins | 0));
            const h = String((mins / 60 | 0)).padStart(2, '0');
            const m = String(mins % 60).padStart(2, '0');
            return `${h}:${m}`;
        };

        // Mon=1 ... Sun=7 (match code của bạn)
        const weekMon1 = d => ((d.getDay() + 6) % 7) + 1;

        // Show - Hide warning and info label
        function showRoomConflictDe(params) {
            const lbl = document.getElementById('roomConflictLabelDe');
            if (!lbl) return;

            let msg = '';

            // Reset màu mặc định là Đỏ (Lỗi)
            lbl.style.color = '#dc3545'; 

            if (params.type === 'info') {
                // 🟢 NẾU LÀ GỢI Ý (Màu xanh lá / Xanh dương)
                lbl.style.color = '#0d6efd'; // Màu xanh Bootstrap
                msg = window.i18next ? i18next.t('room.available_slots') + params.text : `💡 可用時段 (Trống): ${params.text}`;

            } else if (params.reason === 'invalid_day') {
                msg = window.i18next ? i18next.t('room.invalid_day') : '⚠️ Ngày không nằm trong ngày hoạt động của phòng';
            } else if (params.reason === 'invalid_time') {
                msg = window.i18next ? i18next.t('room.invalid_time') : '⚠️ Giờ đặt không nằm trong khung giờ hoạt động';
            } else if (params.reason === 'conflict') {
                msg = window.i18next
                    ? i18next.t('room.conflict', params)
                    : `⚠️ Phòng ${params.room} đã có lịch ${params.start}–${params.end}`;
            } else {
                msg = window.i18next ? i18next.t('room.conflict', params) : '⚠️ Conflict';
            }

            lbl.textContent = msg;
            lbl.style.display = 'block';
        }
        function hideRoomConflictDe() {
            const lbl = document.getElementById('roomConflictLabelDe');
            if (!lbl) return;
            lbl.textContent = '';
            lbl.style.display = 'none';
        }

        // Day label : convert to change language (date)
        function dayLabelNode(n) {
            const key = 'dow.symbol.' + n;
            const fb = { 1: '一', 2: '二', 3: '三', 4: '四', 5: '五', 6: '六', 7: '日' };

            if (window.i18next) {
                return document.createTextNode(i18next.t(key, { defaultValue: fb[n] || String(n) }));
            }
            return document.createTextNode(fb[n] || String(n));
        }

        // Read policy depend room was selected
        function getPolicyDe() {
            const ddl = document.getElementById('ddRoomDe');
            if (!ddl || ddl.selectedIndex < 0) return null;
            const opt = ddl.options[ddl.selectedIndex];
            if (!opt) return null;

            const days = (opt.getAttribute('data-days') || '')
                .split(',')
                .map(s => parseInt(s, 10))
                .filter(n => n >= 1 && n <= 7);

            const openS = opt.getAttribute('data-open') || '00:00';
            const closeS = opt.getAttribute('data-close') || '23:59';

            return {
                days,
                open: parseHm(openS),
                close: parseHm(closeS),
                openS: openS.slice(0, 5),
                closeS: closeS.slice(0, 5),
                roomKey: (opt.getAttribute('data-key') || opt.text || '').trim()
            };
        }

        // Show hint (which date and time avaible fot this room)
        function setHintDe(p) {
            const hintWrap = document.getElementById('roomPolicyHintDe');
            const daysEl = document.getElementById('roomPolicyDaysDe');
            const rangeEl = document.getElementById('roomPolicyRangeDe');
            if (!hintWrap || !daysEl || !rangeEl) return;

            if (!p) {
                hintWrap.style.display = 'none';
                return;
            }

            daysEl.innerHTML = '';
            (p.days || []).forEach((n, idx) => {
                if (idx) daysEl.appendChild(document.createTextNode(', '));
                daysEl.appendChild(dayLabelNode(n));
            });

            rangeEl.textContent = `${p.openS}–${p.closeS}`;
            hintWrap.style.display = 'block';

            if (window.$ && $.fn && $.fn.localize) {
                $(hintWrap).localize();
            }
        }

        // Get the time of room was booked to show in label (user can choose this time)
        function getBookedSegmentsDe(roomKey, ymd) {
            const all = window.__pendingBookings || {};
            const raw = (all[roomKey] && all[roomKey][ymd]) ? all[roomKey][ymd] : [];

            // Lấy thông tin gốc đã lưu ở Bước 1
            const origin = window.__currentEditOrigin || {};

            return raw
                .map(a => [parseInt(a[0], 10), parseInt(a[1], 10)])
                .filter(a => {
                    if (!Number.isFinite(a[0]) || !Number.isFinite(a[1])) return false;

                    // 🚀 BÍ QUYẾT TẠI ĐÂY: LOẠI TRỪ CHÍNH NÓ
                    // Nếu đang check đúng Phòng cũ, Ngày cũ, và cục thời gian này khớp y chang Giờ cũ
                    if (origin.room === roomKey &&
                        origin.date === ymd &&
                        origin.startMin === a[0] &&
                        origin.endMin === a[1]) {

                        return false; // Bỏ qua cục này, coi như phòng đang trống giờ này!
                    }

                    return true;
                })
                .sort((a, b) => a[0] - b[0]);
        }

        // overlap starttime < endtime
        const overlap = (s, e, [S, E]) => s < E && e > S;


        // 🚀 THÊM HÀM NÀY: check for all day to get available time
        function getAvailableTimeText(open, close, segs) {
            let freeSlots = [];
            let current = open;

            for (const [S, E] of segs) {
                if (current < S) {
                    // Nếu giờ hiện tại nhỏ hơn giờ bắt đầu của cục bị book -> Có khe trống!
                    freeSlots.push(`${fmtHm(current)}~${fmtHm(S)}`);
                }
                // Nhảy cóc qua cục bị book
                if (current < E) current = E;
            }

            // Kiểm tra khúc đuôi (từ cục book cuối cùng đến giờ đóng cửa)
            if (current < close) {
                freeSlots.push(`${fmtHm(current)}~${fmtHm(close)}`);
            }

            return freeSlots.length > 0 ? freeSlots.join(',  ') : 'Đã kín lịch (Full)';
        }


        // Get start time available
        function nextAvailableStart(base, close, segs) {
            let t = base;
            for (const [S, E] of segs) {
                if (t < S) break;
                if (t < E) t = E;
            }
            return (t < close) ? t : null;
        }

        // Get end time next
        function nextBoundary(s, close, segs) {
            for (const [S] of segs) {
                if (S > s) return Math.min(S, close);
            }
            return close;
        }

        // ✅ CLAMP & SNAP: set time avaible to ui - warning - info
        function clampAndSnapDe() {
            const ddl = document.getElementById('ddRoomDe');
            const date = document.getElementById('detailDateInput');
            const start = document.getElementById('detailStartTime');
            const end = document.getElementById('detailEndTime');

            if (!ddl || !date || !start || !end) return;

            start.step = end.step = "60";
            date.min = todayStr(); // can not choose the date before today

            // 🚀 date end max is 3 month depend on start date
            if (window.__longTermMaxDate) {
                date.max = window.__longTermMaxDate;
            }
            // Show hint and policy
            const p = getPolicyDe();
            setHintDe(p);
            hideRoomConflictDe();

            if (!p || !p.roomKey) return; // if not choose room yet > return
            if (!date.value) return;// if not choose date yet > return

            // 1. Check day follow policy (Date) -> if the date not available of this room | time control will not fill
            if (p.days && p.days.length) {
                const d = new Date(date.value + 'T00:00:00');
                const day = weekMon1(d);
                if (!p.days.includes(day)) {
                    showRoomConflictDe({ reason: 'invalid_day' });
                    start.value = ''; end.value = '';
                    return;
                }
            }

            // Get which time was book (except this reservation)
            const segs = getBookedSegmentsDe(p.roomKey, date.value);

            // 🚀 Get which time still available and show in label
            const freeText = getAvailableTimeText(p.open, p.close, segs);
            showRoomConflictDe({ type: 'info', text: freeText });

            // 2. Get start date suitable
            let baseMin = p.open ?? 0;
            const snappedStart = nextAvailableStart(baseMin, p.close, segs);

            // 3. IF this date was over booked -> warning label
            if (snappedStart === null) {
                showRoomConflictDe({ reason: 'conflict', room: p.roomKey, start: '-', end: '-' });
                start.value = ''; end.value = '';
                start.min = ''; start.max = '';
                end.min = ''; end.max = '';
                return;
            }

            // 4. NẮN GIỜ BẮT ĐẦU (Start Time)
            let sv = parseHm(start.value);

            // NẾU GIỜ CŨ LÀ RỖNG, HOẶC BỊ LỌT VÀO VÙNG CẤM -> ÉP LÊN SNAPPED START
            if (sv == null || sv < snappedStart || sv > p.close) {
                sv = snappedStart;
                start.value = fmtHm(sv);
            } else {
                // Nếu Giờ cũ đang nằm đè lên một cục đã book (do user gõ tay hoặc đổi ngày) -> Tự nhảy ra vùng trống
                const isOverlapStart = segs.some(([S, E]) => sv >= S && sv < E);
                if (isOverlapStart) {
                    sv = nextAvailableStart(sv, p.close, segs);
                    if (sv === null) sv = snappedStart; // Nếu nhảy tới mà hết ngày thì quay về đầu
                    start.value = fmtHm(sv);
                }
            }

            // 5. NẮN GIỜ KẾT THÚC (End Time)
            const maxEnd = nextBoundary(sv, p.close, segs); // Giới hạn bức tường phía trước
            const endMin = sv + 1; // Bét nhất phải họp 1 phút

            let ev = parseHm(end.value);

            // NẾU GIỜ KẾT THÚC CŨ RỖNG, HOẶC VƯỢT QUÁ BỨC TƯỜNG (ví dụ > 6pm) -> ÉP CHẶT LẠI BẰNG BỨC TƯỜNG (6pm)
            if (ev == null || ev <= sv || ev > maxEnd) {
                ev = maxEnd;
                end.value = fmtHm(ev);
            }

            // 6. KHÓA GIỚI HẠN LÊN THẺ HTML ĐỂ TRÌNH DUYỆT RÀNG BUỘC USER
            start.min = fmtHm(snappedStart);
            start.max = fmtHm(p.close);

            end.min = fmtHm(endMin);
            end.max = fmtHm(maxEnd);
        }

        // ✅ validate đầy đủ + bật/tắt button
        function validateAndToggleBtnDe() {
            const ddl = document.getElementById('ddRoomDe');
            const date = document.getElementById('detailDateInput');
            const start = document.getElementById('detailStartTime');
            const end = document.getElementById('detailEndTime');
            const btn = document.getElementById('btnSaveDetail');

            if (!ddl || !date || !start || !end || !btn) return;

            // default: khóa
            btn.disabled = true;

            const p = getPolicyDe();
            setHintDe(p);

            // bắt buộc chọn phòng + ngày + giờ
            if (!p || !p.roomKey) return;
            if (!date.value || !start.value || !end.value) return;

            // chặn ngày quá khứ
            if (date.value < todayStr()) return;

            // check day theo policy
            if (p.days && p.days.length) {
                const d = new Date(date.value + 'T00:00:00');
                const day = weekMon1(d);
                if (!p.days.includes(day)) return;
            }

            const sv = parseHm(start.value);
            const ev = parseHm(end.value);
            if (sv == null || ev == null) return;
            if (ev <= sv) return;

            // trong khung giờ
            if ((p.open != null && sv < p.open) || (p.close != null && ev > p.close)) return;

            // không conflict
            const segs = getBookedSegmentsDe(p.roomKey, date.value);
            const has = segs.some(seg => overlap(sv, ev, seg));
            if (has) return;

            // ✅ hợp lệ -> mở nút
            btn.disabled = false;
        }

        function checkConflictsDe() {
            const ddl = document.getElementById('ddRoomDe');
            const date = document.getElementById('detailDateInput');
            const start = document.getElementById('detailStartTime');
            const end = document.getElementById('detailEndTime');
            const btn = document.getElementById('btnSaveDetail');

            if (!ddl || !date || !start || !end) return;

            const p = getPolicyDe();
            if (!p || !p.roomKey || !date.value) {
                if (btn) btn.disabled = true;
                return;
            }

            const sv = parseHm(start.value);
            const ev = parseHm(end.value);
            if (sv == null || ev == null) {
                if (btn) btn.disabled = true;
                return;
            }

            const segs = getBookedSegmentsDe(p.roomKey, date.value);
            const has = segs.some(seg => overlap(sv, ev, seg));

            if (has) {
                showRoomConflictDe({
                    reason: 'conflict',
                    room: p.roomKey,
                    start: start.value,
                    end: end.value
                });
                if (btn) btn.disabled = true;
            } else {
                //hideRoomConflictDe();
                // đừng tự bật ở đây 100% — để validate tổng quyết định
                validateAndToggleBtnDe();
            }
        }

        // IMPORTANT: dùng event delegation vì modal DOM có thể render lại
        $(document).on('change', '#ddRoomDe', function () {
            const date = document.getElementById('detailDateInput');
            const start = document.getElementById('detailStartTime');
            const end = document.getElementById('detailEndTime');
            const btn = document.getElementById('btnSaveDetail');

            // ✅ 1) đổi phòng -> reset input (khuyến nghị reset cả date + time)
            if (date) date.value = '';
            if (start) start.value = '';
            if (end) end.value = '';


            // ✅ 2) khóa nút ngay
            if (btn) btn.disabled = true;

            // ✅ 3) update hint theo phòng mới + clear conflict label
            hideRoomConflictDe();
            const p = getPolicyDe();
            setHintDe(p);
        });

        $(document).on('change', '#detailDateInput', function () {
            clampAndSnapDe();
            checkConflictsDe();
            validateAndToggleBtnDe();
        });

        $(document).on('input change', '#detailStartTime, #detailEndTime', function () {
            clampAndSnapDe();
            checkConflictsDe();
            validateAndToggleBtnDe();
        });

        // Khi modal mở: set policy hint + constraints ngay
        $('#dateDetailModal').on('shown.bs.modal', function () {
            clampAndSnapDe();
            checkConflictsDe();
            validateAndToggleBtnDe();
        });

        // Nếu đổi ngôn ngữ thì update hint
        if (window.i18next) {
            i18next.on('languageChanged', () => {
                const p = getPolicyDe();
                setHintDe(p);
            });
        }

    })();
    

</script>


<%-- THIS SCRIPT FILL DATA TO MODAL | PREVIEW BEFORE SEND
    BUT THE SCRIPT SEND MAIL CONFIRM CURRENTLY NOT IN USE (SO THIS MODAL JUST INCLUDE WITH THAT SCRIPT) --%>
<script>

    // PHẢI là global để .NET gọi được
    window.showEmailPreviewModal = function (newStatusText) {

        const modal = document.getElementById("qrModal");

        // Fill data to modal send email

        // Applicant
        document.getElementById("qrVisitorName").textContent =
            document.getElementById("<%= txtCusname.ClientID %>").value;

        // Booking code
        document.getElementById("qrBookingCode").textContent =
            document.getElementById("<%= txtID.ClientID %>").value;

        // Status of booking
        document.getElementById("qrStatusChange").textContent =
            "【狀態已更新為：" + newStatusText + "】";

        // Company name (Cesar)
        document.getElementById("qrCompanyName").textContent = "CÔNG TY CỔ PHẦN THIẾT BỊ VỆ SINH CAESAR VIỆT NAM";

        // Company address (Ceasar)
        document.getElementById("qrAddress").textContent =
            "KHU CÔNG NGHIỆP NHƠN TRẠCH 1, XÃ NHƠN TRẠCH, TỈNH ĐỒNG NAI";

        // Company phone (Ceasar)
        document.getElementById("qrPhone").textContent = "02513569 090";

        // Purpose of booking
        document.getElementById("qrPurpose").textContent =
            document.getElementById("<%= txtTopic.ClientID %>").value;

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
            document.getElementById("<%= txtUserJoin.ClientID %>").value;


        // New staus
        document.getElementById("qrStatus").textContent = newStatusText;

        // Participant (who go with)
        const names = Array.from(
            document.querySelectorAll('#<%= participantsContainer.ClientID %> input[name="participant_name"]'))
            .map((i) => i.value)
            .filter(Boolean);

        document.getElementById("qrParticipantCount").textContent =
            (names.length || 0) + "人";
        document.getElementById("qrParticipantList").textContent =
            names.length ? names.join(", ") : "無";

        // QR code
                <%--const bookingCode = document.getElementById("<%= txtID.ClientID %>").textContent;--%>
        const bookingCode = document.getElementById("<%= txtID.ClientID %>").value;

        const infoUrl =
            window.location.origin + '<%= ResolveUrl("~/Booking_info.aspx?id=") %>' + encodeURIComponent(bookingCode);
        document.getElementById("qrImg").src = '<%= ResolveUrl("~/qrcode.ashx?t=") %>' + encodeURIComponent(infoUrl) + "&s=200";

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
<%-- THIS SCRIPT DONT USE AT THIS TIME
    IF NEED TO SEE PREVIEW MODAL YOU CAN USE IT LATER--%>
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
            const company = "CÔNG TY CỔ PHẦN THIẾT BỊ VỆ SINH CAESAR VIỆT NAM";
            const address = "KHU CÔNG NGHIỆP NHƠN TRẠCH 1, XÃ NHƠN TRẠCH, TỈNH ĐỒNG NAI";
            const phone = "02513569 090";

            //info of booking
            const recipientName = document.getElementById("<%= txtUserJoin.ClientID %>").value;
            const bookingCode = document.getElementById("<%= txtID.ClientID %>").textContent;
            const statusText = document.getElementById("qrStatus").textContent;
            const purpose = document.getElementById("<%= txtTopic.ClientID %>").value;
            const dateStr = document.getElementById("<%= dtDate.ClientID %>").value.replace(/-/g, "/");
            const timeStr = document.getElementById("<%= tmStart.ClientID %>").value + " ~ " +
                document.getElementById("<%= tmEnd.ClientID %>").value;
            const meetPeople = document.getElementById("<%= txtUserJoin.ClientID %>").value;
            const room = document.getElementById("<%= ddlRoom.ClientID %>").value;
            //const room = "A1.28.07";


            const names = Array.from(document.querySelectorAll('#<%= participantsContainer.ClientID %> input[name="participant_name"]'))
                .map((x) => x.value).filter(Boolean);
            const participantCount = names.length;
            const participantList = names.length ? names.join(", ") : "無";

            const baseUrl = window.location.origin + '<%= ResolveUrl("~") %>';
            const infoUrl = baseUrl + "Booking_info.aspx?id=" + encodeURIComponent(bookingCode);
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
                Subject: "Cập nhật trạng thái Đặt lịch #" + bookingCode,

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
                Room: room,
                ParticipantCount: participantCount,
                ParticipantList: participantList,
                //LogoUrl:          logoUrl,
                //QrImageUrl:       qrUrl,
                InfoUrl: infoUrl,
                QrCaption: qrCaption,
                Participants: participants,
                SendMode: "bcc", // 'to' | 'cc' | 'bcc'  (tuỳ bạn)

                Lang: i18next.language // send lang to backend to set in send mail
            };

            // Call function send email
            $.ajax({
                type: "POST",
                url: '<%= ResolveUrl("~/MeetingRes_detail.aspx/SendConfirmEmail") %>',
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                data: JSON.stringify({ p: payload }),
                //timeout: 15000, // 45s
                success: function () {
                    alert("郵件已成功發送");
                    window.location = '<%= ResolveUrl("~/MeetingRes_list.aspx") %>';
                },
                error: function (xhr) {
                    let msg = "發送郵件失敗";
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


<!-- #endregion  -->



