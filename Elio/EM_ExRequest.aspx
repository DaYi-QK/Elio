<%@ Page Language="C#" AutoEventWireup="true" CodeFile="EM_ExRequest.aspx.cs" Inherits="EM_ExRequest" %>

<%@ Register Src="~/WUC_Style.ascx" TagPrefix="uc1" TagName="WUC_Style" %>
<%@ Register Src="~/WUC_BottomJs.ascx" TagPrefix="uc1" TagName="WUC_BottomJs" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title>奧林巴斯 - 預約列表</title>
    <uc1:WUC_Style runat="server" ID="WUC_Style" />

    <!-- multi language -->
    <script src="https://unpkg.com/jquery@3.6.0/dist/jquery.min.js"></script>
    <script src="https://unpkg.com/i18next@21.6.14/i18next.min.js"></script>
    <script src="https://unpkg.com/jquery-i18next@1.2.1/dist/umd/jquery-i18next.min.js"></script>
    <script src="https://unpkg.com/i18next-http-backend@1.4.5/i18nextHttpBackend.min.js"></script>
    <!-- /multi language -->

    <!-- css main page -->
    <style>
        html, body {
            height: 100%;
        }

        form,
        .wrapper,
        .wrap-right,
        .card.cards.card-inner,
        .card.card-inner,
        .card-body,
        .container-fluid {
            height: 100%;
        }


        
    </style>

    <!-- css button -->
    <style>
        .btn-save {
            display: inline-flex;
            align-items: center;
            justify-content: center;
            padding: .45rem 1rem;
            font-weight: 700;
            border-radius: .375rem;
            border: 1px solid transparent;
            color: #000;
            float:right; 
            margin-top: 10px
        }

        .btn-save {
            background: rgba(13,110,253,.5);
            border-color: rgba(13,110,253,.7);
        }


            .btn-save:hover {
                background: rgba(13,110,253,.7);
            }

            #btnSave:disabled,
#btnSave[disabled] {
    opacity: 0.5;
    cursor: not-allowed;
    pointer-events: none;
}
    </style>

    <!-- css content -->
    <style>
        /* =============================================
   Petty Cash Form (備用金補充申請單)
   Scoped CSS — all rules prefixed with .pcf-
   ============================================= */

        /* ---------- Layout ---------- */
        .pcf-page {
            font-family: 'Noto Sans TC', 'Microsoft JhengHei', sans-serif;
            font-size: 14px;
            color: #333;
            padding: 24px 28px;
            background: #f5f6f8;
            /*min-height: 100%;*/
            min-height: fit-content;
            box-sizing: border-box;
        }

        /* ---------- Header ---------- */
        .pcf-header {
            display: flex;
            align-items: flex-start;
            justify-content: space-between;
            margin-bottom: 24px;
            gap: 16px;
            flex-wrap: wrap;
        }

        .pcf-title {
            font-size: 22px;
            font-weight: 700;
            color: #1a1a2e;
            margin: 0 0 6px 0;
        }

        .pcf-subtitle {
            font-size: 13px;
            color: #6b7280;
            margin: 0;
        }

        .pcf-header-actions {
            display: flex;
            gap: 10px;
            align-items: center;
            flex-shrink: 0;
        }

        /* ---------- Buttons ---------- */
        .pcf-btn {
            padding: 9px 20px;
            border-radius: 6px;
            font-size: 14px;
            font-weight: 500;
            cursor: pointer;
            border: none;
            transition: background 0.18s, box-shadow 0.18s;
            white-space: nowrap;
        }

        .pcf-btn-secondary {
            background: #fff;
            color: #374151;
            border: 1px solid #d1d5db;
        }

            .pcf-btn-secondary:hover {
                background: #f3f4f6;
            }

        .pcf-btn-primary {
            background: #2563eb;
            color: #fff;
        }

            .pcf-btn-primary:hover {
                background: #1d4ed8;
                box-shadow: 0 2px 8px rgba(37, 99, 235, 0.35);
            }

        /* ---------- Body Two-Column ---------- */
        .pcf-body {
            display: flex;
            gap: 20px;
            align-items: flex-start;
            flex-wrap: wrap;
        }

        /* ---------- Left Panel ---------- */
        .pcf-panel-left {
            flex: 0 0 240px;
            display: flex;
            flex-direction: column;
            gap: 14px;
        }

        .pcf-account-card {
            background: linear-gradient(145deg, #1e3a8a, #2563eb);
            border-radius: 12px;
            padding: 18px 16px;
            color: #fff;
        }

        .pcf-account-label {
            font-size: 12px;
            color: rgba(255,255,255,0.75);
            margin: 0 0 8px 0;
        }

        /* Select inside card */
        .pcf-select-wrapper {
            position: relative;
            margin-bottom: 16px;
        }

        .pcf-select {
            width: 100%;
            appearance: none;
            background: rgba(255,255,255,0.15);
            border: 1px solid rgba(255,255,255,0.3);
            border-radius: 6px;
            color: #fff;
            font-size: 13px;
            padding: 8px 30px 8px 10px;
            cursor: pointer;
            outline: none;
        }

            .pcf-select option {
                background: #1e3a8a;
                color: #fff;
            }

        .pcf-select-wrapper::after {
            content: '▾';
            position: absolute;
            right: 10px;
            top: 50%;
            transform: translateY(-50%);
            color: rgba(255,255,255,0.7);
            pointer-events: none;
            font-size: 13px;
        }

        /* Balance display */
        .pcf-balance-box {
            background: rgba(255,255,255,0.1);
            border-radius: 8px;
            padding: 12px;
        }

        .pcf-balance-label {
            font-size: 11px;
            color: rgba(255,255,255,0.7);
            margin: 0 0 4px 0;
        }

        .pcf-balance-amount {
            font-size: 26px;
            font-weight: 700;
            margin: 0 0 6px 0;
            letter-spacing: 0.5px;
        }

        .pcf-balance-limit {
            font-size: 11px;
            color: rgba(255,255,255,0.65);
            margin: 0;
        }

        /* Suggestion box */
        .pcf-suggestion-box {
            background: #fffbeb;
            border: 1px solid #fcd34d;
            border-radius: 8px;
            padding: 12px 14px;
            display: flex;
            gap: 8px;
            align-items: flex-start;
        }

        .pcf-suggestion-icon {
            color: #d97706;
            font-size: 14px;
            flex-shrink: 0;
            margin-top: 1px;
        }

        .pcf-suggestion-text {
            font-size: 12px;
            color: #78350f;
            margin: 0;
            line-height: 1.6;
        }

            .pcf-suggestion-text strong {
                color: #92400e;
            }

        /* ---------- Right Panel ---------- */
        .pcf-panel-right {
            flex: 1;
            min-width: 280px;
            background: #fff;
            border-radius: 12px;
            padding: 24px;
            box-shadow: 0 1px 4px rgba(0,0,0,0.07);
        }

        .pcf-section-title {
            font-size: 15px;
            font-weight: 600;
            color: #111827;
            margin: 0 0 20px 0;
        }

        /* ---------- Form Fields ---------- */
        .pcf-row {
            display: flex;
            gap: 16px;
            margin-bottom: 16px;
            flex-wrap: wrap;
        }

            .pcf-row .pcf-field {
                flex: 1;
                min-width: 140px;
            }

        .pcf-field {
            display: flex;
            flex-direction: column;
            gap: 6px;
        }

        .pcf-field-full {
            margin-bottom: 16px;
        }

        .pcf-label {
            font-size: 13px;
            font-weight: 500;
            color: #374151;
        }

        .pcf-required {
            color: #ef4444;
            margin-left: 2px;
        }

        .pcf-input {
            border: 1px solid #d1d5db;
            border-radius: 6px;
            padding: 9px 12px;
            font-size: 14px;
            color: #111827;
            outline: none;
            transition: border-color 0.15s, box-shadow 0.15s;
            width: 100%;
            box-sizing: border-box;
            background: #fff;
        }

            .pcf-input:focus {
                border-color: #2563eb;
                box-shadow: 0 0 0 3px rgba(37, 99, 235, 0.12);
            }

        .pcf-input-readonly {
            background: #f9fafb;
            color: #9ca3af;
            cursor: default;
        }

        /* Amount input with spinner */
        .pcf-amount-wrapper {
            display: flex;
            border: 1px solid #d1d5db;
            border-radius: 6px;
            overflow: hidden;
            transition: border-color 0.15s, box-shadow 0.15s;
        }

            .pcf-amount-wrapper:focus-within {
                border-color: #2563eb;
                box-shadow: 0 0 0 3px rgba(37, 99, 235, 0.12);
            }

        .pcf-input-amount {
            flex: 1;
            border: none;
            border-radius: 0;
            padding: 9px 12px;
            font-size: 14px;
            font-weight: 500;
            color: #111827;
            outline: none;
            width: 100%;
            box-sizing: border-box;
            -moz-appearance: textfield;
        }

            .pcf-input-amount::-webkit-outer-spin-button,
            .pcf-input-amount::-webkit-inner-spin-button {
                -webkit-appearance: none;
            }

        .pcf-amount-spinners {
            display: flex;
            flex-direction: column;
            border-left: 1px solid #e5e7eb;
        }

        .pcf-spinner {
            background: #f9fafb;
            border: none;
            cursor: pointer;
            font-size: 9px;
            padding: 0 8px;
            flex: 1;
            color: #6b7280;
            transition: background 0.12s;
            line-height: 1;
        }

            .pcf-spinner:hover {
                background: #e5e7eb;
                color: #111827;
            }

        .pcf-hint {
            font-size: 11px;
            color: #6b7280;
            margin: 4px 0 0 0;
        }

        /* Textarea */
        .pcf-textarea {
            border: 1px solid #d1d5db;
            border-radius: 6px;
            padding: 10px 12px;
            font-size: 13px;
            color: #374151;
            font-family: inherit;
            resize: vertical;
            outline: none;
            transition: border-color 0.15s, box-shadow 0.15s;
            width: 100%;
            box-sizing: border-box;
            line-height: 1.6;
        }

            .pcf-textarea:focus {
                border-color: #2563eb;
                box-shadow: 0 0 0 3px rgba(37, 99, 235, 0.12);
            }

        /* Upload area */
        .pcf-upload-area {
            border: 2px dashed #d1d5db;
            border-radius: 8px;
            padding: 28px 20px;
            text-align: center;
            cursor: pointer;
            transition: border-color 0.18s, background 0.18s;
            background: #fafafa;
        }

            .pcf-upload-area:hover {
                border-color: #2563eb;
                background: #eff6ff;
            }

        .pcf-upload-icon {
            color: #2563eb;
            margin-bottom: 8px;
            display: inline-block;
        }

        .pcf-upload-text {
            font-size: 14px;
            font-weight: 500;
            color: #2563eb;
            margin: 0 0 4px 0;
        }

        .pcf-upload-hint {
            font-size: 11px;
            color: #9ca3af;
            margin: 0;
        }

        /* ---------- Responsive ---------- */
        @media (max-width: 640px) {
            .pcf-panel-left {
                flex: 0 0 100%;
            }

            .pcf-header {
                flex-direction: column;
                align-items: flex-start;
            }

            .pcf-row {
                flex-direction: column;
            }
        }
    </style>


    <!-- file attach  -->
    <style>
        #pcfUploadText {
            overflow: hidden;
            text-overflow: ellipsis;
            white-space: nowrap;
            max-width: 100%;
        }

        .pcf-preview-img {
            display: block;
            max-width: calc(100% - 32px); /* cách trái phải 16px mỗi bên */
            max-height: 240px; /* giới hạn chiều cao tối đa */
            margin: 16px auto; /* cách trên dưới 16px, căn giữa */
            border-radius: 6px;
            object-fit: contain;
            pointer-events: none; /* click xuyên qua ảnh vẫn mở file dialog */
        }


        .pcf-preview-name {
            text-align: center;
            font-size: 12px;
            color: #6b7280;
            margin: 0 0 12px 0;
            overflow: hidden;
            text-overflow: ellipsis;
            white-space: nowrap;
            max-width: calc(100% - 32px);
            margin-left: auto;
            margin-right: auto;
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
                            <div class="container-fluid h-100 d-flex flex-column p-0">


                                <!-- Content page -->
                                <div class="pcf-page">

                                    <!-- Header -->
                                    <div class="pcf-header">
                                        <div class="pcf-header-left">
                                            <h1 class="pcf-title">支出費用申請單</h1>
                                            <%--<p class="pcf-subtitle">當零用金帳戶餘額不足時，可向部門財務提出現金挹補申請。</p>--%>
                                        </div>
                                        <div class="pcf-header-actions">
                                            <%--<button type="button" class="pcf-btn pcf-btn-secondary">取消並返回</button>--%>
                                        <a href="EM_ExList.aspx" class="pcf-btn pcf-btn-secondary" style="text-decoration: none;">取消並返回</a>

                                            <%--<button type="button" class="pcf-btn pcf-btn-primary">送出補充申請</button>--%>
                                            <asp:Button ID="btnSave" runat="server" CssClass="pcf-btn pcf-btn-primary" 
                                                OnClick="btnSave_Click" Text="送出補充申請"/>


                                        </div>
                                    </div>

                                    <!-- Body -->
                                    <div class="pcf-body">

                                        <!-- Left Panel -->
                                        <div class="pcf-panel-left">
                                            <div class="pcf-account-card">
                                                <p class="pcf-account-label">申請零用金帳戶</p>
                                                <div class="pcf-select-wrapper">
                                                    <%--<select class="pcf-select" disabled>
                                                        <option>總公司 - 總務部零用金</option>
                                                        <option>分公司 - 業務部零用金</option>
                                                    </select>--%>

                                                    <asp:TextBox ID="txtAccountName" runat="server" CssClass="pcf-input pcf-input-readonly" readonly>fs</asp:TextBox>

                                                </div>
                                                <div class="pcf-balance-box">
                                                    <p class="pcf-balance-label">目前帳戶餘額款額</p>
                                                    <p class="pcf-balance-amount">NT$ <label id="lb_money_current" runat="server"></label></p>
                                                    <p class="pcf-balance-limit">核定額度上限：NT$ <label id="lb_max_money" runat="server"></label></p>
                                                </div>
                                            </div>

                                            <%--<div class="pcf-suggestion-box">
                                                <span class="pcf-suggestion-icon">⚠</span>
                                                <p class="pcf-suggestion-text">
                                                    系統偵測到目前餘額已低於安全水位（30%），建議本次申請補充金額為
                                                    <strong>NT$ <span id="needbu" runat="server">17,550</span></strong>，以維持穩定額度。
                                                </p>
                                            </div>--%>

                                        </div>

                                        <!-- Right Panel -->
                                        <div class="pcf-panel-right">
                                            <h2 class="pcf-section-title">申請內容填寫</h2>

                                            <!-- Code and Date -->
                                            <div class="pcf-row">
                                                <div class="pcf-field">
                                                    <label class="pcf-label">單號（自動編碼）</label>
                                                    <%--<input type="text" class="pcf-input" value="REP-20260511-001" />--%>
                                                        <asp:TextBox ID="txt_Code" runat="server" CssClass="pcf-input pcf-input-readonly" readonly></asp:TextBox>
                                                </div>
                                                <div class="pcf-field">
                                                    <label class="pcf-label">申請日期</label>
                                                    <%--<input type="text" class="pcf-input pcf-input-readonly" value="2026 / 05 / 11" readonly />--%>
                                                    <asp:TextBox ID="txt_Date" runat="server" CssClass="pcf-input pcf-input-readonly" readonly></asp:TextBox>
                                                </div>
                                            </div>

                                            <!-- Expense --> <%--oninput="this.value = this.value.replace(/[^0-9.]/g, '').replace(/(\..*)\./g, '$1')"--%>
                                            <div class="pcf-field pcf-field-full">
                                                <label class="pcf-label pcf-label-required">費用金額（NT$）<span class="pcf-required">*</span>
                                                    <span id="moneyWarning" runat="server" style="color:red; display:none;"></span>

                                                </label>
                                                <div class="pcf-amount-wrapper">
                                                    <%--<input type="number" class="pcf-input pcf-input-amount" value="17550" />--%>
                                                    <asp:TextBox ID="txt_Money" runat="server" CssClass="pcf-input pcf-input-amount" autocomplete="off"
                                                        
                                                        oninput="handleMoneyInput(this)"></asp:TextBox>
                                                    <asp:HiddenField ID="hidMoneyValue" runat="server" />
                                                </div>
                                                <%--<p class="pcf-hint">※ 挹補後預計帳戶餘額為 NT$ 20,000</p>--%>
                                            </div>

                                            <!-- User request and user create -->
                                            <div class="pcf-row">

                                                <!-- user request -->
                                                <div class="pcf-field">
                                                    <label class="pcf-label">申請人</label>
                                                    <%--<input type="text" class="pcf-input" value="REP-20260511-001"/>--%>
                                                    <asp:TextBox ID="txt_UserRequest" runat="server" CssClass="pcf-input"></asp:TextBox>
                                                </div>

                                                <!-- user create -->
                                                <div class="pcf-field">
                                                    <label class="pcf-label">建檔人</label>
                                                    <%--<input type="text" class="pcf-input" value="2026 / 05 / 11" />--%>
                                                    <asp:TextBox ID="txt_CreateBy" runat="server" CssClass="pcf-input pcf-input-readonly" readonly></asp:TextBox>
                                                </div>

                                            </div>

                                            <!-- Accounting and InvoiceNumber -->
                                            <div class="pcf-row">

                                                <!-- Accounting -->
                                                <div class="pcf-field" style="margin-top: 5px;">
                                                    <div class="row">

                                                        <!-- Accounting code -->
                                                        <div class="col-6">
                                                            <label class="pcf-label">會計科目</label>
                                                            <asp:TextBox ID="txt_AccountingCode" runat="server" CssClass="pcf-input pcf-input-readonly"  ReadOnly="true"></asp:TextBox>
                                                            <asp:HiddenField ID="hid_AccountingCode" runat="server" />
                                                        </div>

                                                        <!-- Accounting name -->
                                                        <div class="col-6">
                                                            <label class="pcf-label">科目名稱</label>
                                                            <asp:TextBox ID="txt_AccountingName" runat="server" CssClass="pcf-input pcf-input-readonly"  ReadOnly="true"></asp:TextBox>
                                                            <asp:HiddenField ID="hid_AccountingName" runat="server" />
                                                        </div>

                                                    </div>
                                                </div>

                                                <!-- InvoiceNumber -->
                                                <div class="pcf-field">
                                                    <label class="pcf-label">發票號碼</label>
                                                    <%--<input type="text" class="pcf-input" value="2026 / 05 / 11" />--%>
                                                    <asp:TextBox ID="txt_InvoiceNumber" runat="server" CssClass="pcf-input"></asp:TextBox>
                                                </div>

                                            </div>

                                            <!-- Number .. and Expense type -->
                                            <div class="pcf-row">

                                                <!-- số chứng từ -->
                                                <div class="pcf-field">
                                                    <label class="pcf-label">傳票號碼</label>
                                                    <%--<input type="text" class="pcf-input" value="REP-20260511-001" />--%>
                                                    <asp:TextBox ID="txt_DocNumber" runat="server" CssClass="pcf-input"></asp:TextBox>
                                                </div>

                                                <!-- Expense type -->
                                                <div class="pcf-field">
                                                    <label class="pcf-label">費用類別</label>
                                                    <%--<select class="form-select" id="dd_ExType" runat="server">
                                                        <option value="EAT">EAT</option>
                                                        <option value="TRANS">TRANS</option>
                                                        <option value="OFFICE">OFFICE</option>
                                                    </select>--%>


                                                    <asp:DropDownList ID="dd_ExType" runat="server"
                                                                 ClientIDMode="Static" CssClass="form-select">
                                                    </asp:DropDownList>

                                                </div>

                                            </div>

                                            <!-- Reason -->
                                            <div class="pcf-field pcf-field-full">
                                                <label class="pcf-label">費用申請內容 <%--<span class="pcf-required">*</span>--%></label>
                                                <textarea id="txt_Note" runat="server" class="pcf-textarea" rows="4" style="resize: none;" placeholder="請輸入支出內容..."></textarea>
                                            </div>

                                            <!-- File upload -->
                                            <div class="pcf-field pcf-field-full">
                                                <label class="pcf-label">附件上傳（選填）</label>

                                                <asp:FileUpload ID="pcfFileInput" runat="server" style="display:none" onchange="pcfHandleFiles(this.files)"
                                                accept=".pdf,image/jpeg,image/png,image/gif,image/webp" />

                                                <div class="pcf-upload-area" onclick="document.getElementById('pcfFileInput').click()">

                                                    <!-- Preview (ẩn mặc định) -->
                                                    <img id="pcfPreviewImg" class="pcf-preview-img" src="" alt="" style="display:none" />
                                                    <p id="pcfPreviewName" class="pcf-preview-name" style="display:none"></p>

                                                    <%--<div class="pcf-upload-icon">
                                                        <svg width="36" height="36" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.5" stroke-linecap="round" stroke-linejoin="round">
                                                            <polyline points="16 16 12 12 8 16"></polyline>
                                                            <line x1="12" y1="12" x2="12" y2="21"></line>
                                                            <path d="M20.39 18.39A5 5 0 0 0 18 9h-1.26A8 8 0 1 0 3 16.3"></path>
                                                        </svg>
                                                    </div>
                                                    <p class="pcf-upload-text" id="pcfUploadText">點擊上傳檔案</p>
                                                    <p class="pcf-upload-hint">支援 PDF, JPG, PNG 格式，可於上日後病充單之頁面進行任意證</p>--%>


                                                    <div id="pcfUploadPlaceholder">
                                                        <div class="pcf-upload-icon">
                                                            <svg width="36" height="36" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.5" stroke-linecap="round" stroke-linejoin="round">
                                                                <polyline points="16 16 12 12 8 16"></polyline>
                                                                <line x1="12" y1="12" x2="12" y2="21"></line>
                                                                <path d="M20.39 18.39A5 5 0 0 0 18 9h-1.26A8 8 0 1 0 3 16.3"></path>
                                                            </svg>
                                                        </div>
                                                        <p class="pcf-upload-text">點擊上傳檔案</p>
                                                        <p class="pcf-upload-hint">支援 PDF, JPG, PNG 格式</p>
                                                    </div>


                                                </div>

                                                

                                            </div>

                                        </div>

                                    </div>

                                </div>
 

                            </div>
                        </div>
                    </div>
                </div>
            </article>
        </div>


        <asp:HiddenField ID="hidMaxMoneyofType" runat="server" />



    </form>


    <uc1:WUC_BottomJs runat="server" ID="WUC_BottomJs" />


</body>
</html>



<!-- i18n | Change language -->
<script>
    // @ts-nocheck

    function getCookie(name) {
        var m = document.cookie.match(new RegExp('(^| )' + name + '=([^;]+)')); return m ? m[2] : null;
    }
    var savedLang = getCookie("lang") || "en";
    i18next.use(i18nextHttpBackend).init({
        lng: savedLang, debug: true, fallbackLng: 'en',
        backend: { loadPath: 'locales/{{lng}}/Booking_list.json' }
    }, function () {
        jqueryI18next.init(i18next, $);
        console.log("i18next current lang:", i18next.language);
        updateContent();
    });
    function updateContent() {
        $('[data-i18n]').localize();
        $('#btnDelete').val(i18next.t('delete'));
    }
</script>


<!-- API fill accounting -->
<script>
$(document).ready(function () {
    const ddl = $("#dd_ExType");

    if (ddl.length === 0) return;

    // Load trang xong, nếu dropdown đã có value thì gọi AJAX fill dữ liệu ngay
    if (ddl.val() !== "") {
        fillExTypeInfo(ddl.val());
    }

    // Khi user đổi dropdown
    ddl.on("change", function () {
        fillExTypeInfo($(this).val());
    });
});

function fillExTypeInfo(exTypeId) {
    if (!exTypeId) {
        $("#txt_AccountingCode").val("");
        $("#txt_Money").val("");
        return;
    }

    $.ajax({
        type: "POST",
        url: "EM_ExRequest.aspx/GetExTypeInfo",
        data: JSON.stringify({
            exTypeId: exTypeId
        }),
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        success: function (result) {
            const data = result.d;

            if (!data || !data.success) {
                $("#txt_AccountingCode").val("");
                $("#txt_Money").val("");
                return;
            }

            $("#txt_AccountingCode").val(data.accountingCode || "");
            $("#hid_AccountingCode").val(data.accountingCode || "");

            $("#txt_AccountingName").val(data.accountingName || "");
            $("#hid_AccountingName").val(data.accountingName || "");

            $("#hidMaxMoneyofType").val(data.money || "");

        },
        error: function (xhr, status, error) {
            console.log("GetExTypeInfo error:", error);
            console.log(xhr.responseText);
        }
    });
}
</script>

<!-- Format money on client view -->
<script>
document.addEventListener('DOMContentLoaded', function () {
        const txt = document.getElementById('<%= txt_Money.ClientID %>');
        const hid = document.getElementById('<%= hidMoneyValue.ClientID %>');

        <%--const needbu = document.getElementById('<%= needbu.ClientID %>');--%>


            txt.addEventListener('input', function () {
                let raw = txt.value.replace(/,/g, '').replace(/[^0-9]/g, '');
               //let raw2 = needbu.value.replace(/,/g, '').replace(/[^0-9]/g, '');


                hid.value = raw;
                txt.value = raw === '' ? '' : Number(raw).toLocaleString('en-US');
                //needbu.value = raw2 === '' ? '' : Number(raw2).toLocaleString('en-US');

            });

        // tính toán số tiền cần bổ sung dựa trên số tiền hiện tại và số tiền tối đa, sau đó hiển thị ở phần gợi ý
        let curMoneyElement = document.getElementById('<%= lb_money_current.ClientID %>');
        let lb_max_money = document.getElementById('<%= lb_max_money.ClientID %>'); 

        // 取得目前餘額文字，並移除 NT$、逗號、空白等非數字
        let curMoneyText = curMoneyElement ? curMoneyElement.innerText : "0";
        let curMoneyRaw = curMoneyText.replace(/,/g, '').replace(/[^0-9]/g, '');
        let cur_money = Number(curMoneyRaw);

        let maxmoney = lb_max_money ? lb_max_money.innerText : "0";
        let maxmoneyRaw = maxmoney.replace(/,/g, '').replace(/[^0-9]/g, '');
        let max_money = Number(maxmoneyRaw);

        //needbu.value = (max_money - cur_money).toLocaleString('en-US');
        //needbu.innerText = (max_money - cur_money).toLocaleString('en-US');

    });
</script>

<!-- Check money request || Warning -->
<script>
function handleMoneyInput(input) {

    let raw = input.value.replace(/,/g, '').replace(/[^0-9]/g, '');

    let hidmoneytype = document.getElementById('<%= hidMaxMoneyofType.ClientID %>'); // max money of type
    let maxmoney = document.getElementById('<%= lb_max_money.ClientID %>');      // max money setup
    let hid = document.getElementById('<%= hidMoneyValue.ClientID %>');     // request money hidden value
    let warning = document.getElementById('<%= moneyWarning.ClientID %>');      // warning label
    let btnsave = document.getElementById('<%= btnSave.ClientID %>');           // save button

    if (!warning) {
        console.log('找不到 moneyWarning');
        return;
    }

    if (hid) {
        hid.value = raw;
    }

    input.value = raw === '' ? '' : Number(raw).toLocaleString('en-US');

    let money = Number(raw);

    // 取得類別限額
    let maxMoneyTypeText = hidmoneytype ? hidmoneytype.value : "0";
    let maxMoneyTypeRaw = maxMoneyTypeText.replace(/,/g, '').replace(/[^0-9]/g, '');
    let max_money_type = Number(maxMoneyTypeRaw);

    // 取得總限額
    let maxMoneyText = maxmoney ? maxmoney.innerText : "0";
    let maxMoneyRaw = maxMoneyText.replace(/,/g, '').replace(/[^0-9]/g, '');
    let max_money = Number(maxMoneyRaw);

    let errorMessage = "";

    // Check 0: 空值不警告，但可依需求 disable
    if (raw === '') {
        errorMessage = "";
    }
    // Check 1: 金額必須大於 0
    else if (money <= 0) {
        errorMessage = '* 金額必須大於 0。';
    }
    // Check 2: 超出該類別限額
    else if (max_money_type > 0 && money > max_money_type) {
        errorMessage = '* 預先提款金額超出該類別的限額。';
    }
    // Check 3: 超出總限額
    else if (max_money > 0 && money > max_money) {
        errorMessage = '* 預先提款金額超過限額，請重新確認。';
    }

    if (errorMessage !== "") {
        warning.style.display = 'inline';
        warning.textContent = errorMessage;
        btnsave.disabled = true;
    } else {
        warning.style.display = 'none';
        warning.textContent = '';
        btnsave.disabled = false;
    }
}
</script>

<!-- Handle File Attach -->
<script>
function pcfHandleFiles(files) {
    var file = files[0];
    if (!file) return;
    var preview = document.getElementById('pcfPreviewImg');
    var placeholder = document.getElementById('pcfUploadPlaceholder');

    if (file.type.startsWith('image/')) {
        var reader = new FileReader();
        reader.onload = function (e) {
            preview.src = e.target.result;
            preview.style.display = 'block';
            placeholder.style.display = 'none';

            // thêm 2 dòng này
            document.getElementById('pcfPreviewName').textContent = file.name;
            document.getElementById('pcfPreviewName').style.display = 'block';
        };
        reader.readAsDataURL(file);
    } else {
        // PDF: show pdf name not show preview
        preview.style.display = 'none';
        placeholder.style.display = 'block';
        document.querySelector('#pcfUploadPlaceholder .pcf-upload-text').textContent = '📄 ' + file.name;
    }
}
</script>



