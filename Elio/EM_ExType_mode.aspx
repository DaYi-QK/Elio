<%@ Page Language="C#" AutoEventWireup="true" CodeFile="EM_ExType_mode.aspx.cs" Inherits="EM_ExType_mode" %>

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

    <!--css main page-->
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

    <!--css button -->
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

    <!--css content -->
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
  max-height: 240px;             /* giới hạn chiều cao tối đa */
  margin: 16px auto;             /* cách trên dưới 16px, căn giữa */
  border-radius: 6px;
  object-fit: contain;
  pointer-events: none;          /* click xuyên qua ảnh vẫn mở file dialog */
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


    <!-- css dropdown accounting code  -->
    <style>
        .suggest-box {
    position: absolute;
    background: #fff;
    border: 1px solid #ddd;
    border-radius: 6px;
    max-height: 220px;
    overflow-y: auto;
    width: 300px;
    z-index: 9999;
}

.suggest-item {
    padding: 8px 12px;
    cursor: pointer;
}

.suggest-item:hover {
    background: #f1f5ff;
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
                                <%--<link rel="stylesheet" href="petty-cash-form.css" />--%>

                                <div class="pcf-page">
                                    <!-- Header -->
                                    <div class="pcf-header">
                                        <div class="pcf-header-left">
                                            <h1 class="pcf-title"> 費用類別主檔設定 </h1>
                                            <%--<p class="pcf-subtitle"> 定義管理企業中帳務之類別，將會影響「收入」科目代碼與費用單據相關。</p>--%>
                                        </div>
                                        <div class="pcf-header-actions">
                                            <%--<button type="button" class="pcf-btn pcf-btn-secondary">取消並返回</button>--%>
                                        <a href="EM_ExType.aspx" class="pcf-btn pcf-btn-secondary" style="text-decoration: none;">取消並返回</a>

                                            <%--<button type="button" class="pcf-btn pcf-btn-primary">送出補充申請</button>--%>
                                            <asp:Button ID="btnSave" runat="server" CssClass="pcf-btn pcf-btn-primary" OnClick="btnSave_Click" Text="送出補充申請"/>
                                        </div>
                                    </div>

                                    <!-- Body -->
                                    <div class="pcf-body">

                                        <!-- Right Panel -->
                                        <div class="pcf-panel-right">
                                            <h2 class="pcf-section-title">申請類別資訊填寫指南</h2>

                                            <!-- Code and Name -->
                                            <div class="pcf-row">
                                                <div class="pcf-field">
                                                    <label class="pcf-label"> 類別代碼 (Cat Code) </label>
                                                    <%--<input type="text" class="pcf-input" value="REP-20260511-001" />--%>
                                                        <asp:TextBox ID="txt_Code" runat="server" CssClass="pcf-input" 
                                                            oninput="removeInvalidChars(this)"></asp:TextBox>
                                                </div>
                                                <div class="pcf-field">
                                                    <label class="pcf-label"> 類別名稱 (Cat Name) </label>
                                                    <asp:TextBox ID="txt_TypeName" runat="server" CssClass="pcf-input" oninput="this.value = this.value.replace(/[?;,.]/g, '')"></asp:TextBox>
                                                </div>
                                            </div>

                                            <!-- Money & Accounting code -->
                                            <%--<div class="pcf-field pcf-field-full">
                                                <label class="pcf-label pcf-label-required"> 單筆最高上限 (NT$) <span class="pcf-required">*</span></label>
                                                <div class="pcf-amount-wrapper">
                                                    <asp:TextBox ID="txt_Money" runat="server" CssClass="pcf-input pcf-input-amount" autocomplete="off"
                                                oninput="this.value = this.value.replace(/[^0-9.]/g, '').replace(/(\..*)\./g, '$1')"></asp:TextBox>
                                                    <asp:HiddenField ID="hidMoneyValue" runat="server" />
                                                </div>
                                            </div>--%>


                                            <!-- Money & Accounting code -->
                                            <div class="pcf-row">

                                                <!-- Accounting -->
                                                <div class="pcf-field" style="margin-top: 5px;">
                                                    <div class="row">

                                                        <!-- AccountingCode -->
                                                        <div class="col-6">
                                                            <label class="pcf-label">會計科目 <span class="pcf-required">*</span></label>
                                                            <asp:TextBox ID="txt_AccountingCode" runat="server" CssClass="pcf-input"
                                                                autocomplete="off"
                                                                oninput="searchSuggest(this)"></asp:TextBox>

                                                            <asp:HiddenField ID="hid_AccountingCode" runat="server" />

                                                            <div id="suggestBox" class="suggest-box" style="display:none;"></div>

                                                        </div>

                                                        <!-- AccountingName -->
                                                        <div class="col-6">
                                                            <label class="pcf-label">科目名稱</label>
                                                            <asp:TextBox ID="txt_AccountingName" runat="server" CssClass="pcf-input pcf-input-readonly" ReadOnly="true"></asp:TextBox>
                                                            <asp:HiddenField ID="hid_AccountingName" runat="server" />
                                                        </div>

                                                    </div>
                                                </div>

                                                <!-- Money -->
                                                <div class="pcf-field">
                                                    <label class="pcf-label pcf-label-required">單筆最高上限 (NT$) 
                                                        <span class="pcf-required">*</span>
                                                        <span id="moneyError" style="display: none; color: red;">金額必須大於 0</span>

                                                    </label>
                                                    <div class="pcf-amount-wrapper">
                                                        <asp:TextBox ID="txt_Money" runat="server" CssClass="pcf-input pcf-input-amount" autocomplete="off"
                                                            oninput="handlePositiveMoney(this)"></asp:TextBox>
                                                        <asp:HiddenField ID="hidMoneyValue" runat="server" />
                                                    </div>
                                                </div>

                                            </div>



                                            <!-- Setting & Status -->
                                            <div class="pcf-row">

                                                <!-- Setting -->
                                                <div class="pcf-field">
                                                    <label class="pcf-label">備註</label>
                                                    <%--<input type="text" class="pcf-input" value="REP-20260511-001" />--%>
                                                    <asp:TextBox ID="txt_Config" runat="server" CssClass="pcf-input"></asp:TextBox>
                                                </div>

                                                <!-- Status -->
                                                <div class="pcf-field">
                                                    <label class="pcf-label">帳戶狀態 (Status)</label>
                                                    <select class="form-select" style="background-color: #e8f5e9; color: #2e7d32; border-color: #a5d6a7;" id="dd_Status" runat="server">
                                                        <option value="1">啟用 (A)</option>
                                                        <option value="0">停用 (I)</option>
                                                    </select>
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


       <asp:HiddenField ID="hidMaxmoney" runat="server" />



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


<!-- Format code | loại bỏ kí tự đặc biệt -->
<script>
function removeInvalidChars(input) {
    input.value = input.value.replace(/[?;,.\s\[\]\/'"(){}~`+=-]/g, '');
}
</script>

<!-- Check số tiền khi user nhập vào -->
<script>
function handlePositiveMoney(input) {

    let btnsave = document.getElementById('<%= btnSave.ClientID %>');
    const hidmaxmoney = document.getElementById('<%= hidMaxmoney.ClientID %>');
    let error = document.getElementById('moneyError');

    // Chỉ giữ số
    let raw = input.value.replace(/,/g, '').replace(/[^0-9]/g, '');

    // Format tiền
    input.value = raw === '' ? '' : Number(raw).toLocaleString('en-US');

    let money = Number(raw);

    let maxMoneyText = hidmaxmoney ? hidmaxmoney.value : "0";
    let maxMoneyRaw = maxMoneyText.replace(/,/g, '').replace(/[^0-9]/g, '');
    let max_money = Number(maxMoneyRaw);

    let errorMessage = "";

    if (raw !== '' && money <= 0) {
        errorMessage = '金額必須大於 0'; // phải lớn hơn 0
    }
    else if (raw !== '' && money > max_money) {
        errorMessage = '超出限額的金額';   // đã vượt quá hạn mức
    }

    if (errorMessage !== "") {
        error.style.display = 'inline';
        error.textContent = errorMessage;
        btnsave.disabled = true;
    } else {
        error.style.display = 'none';
        error.textContent = '';
        btnsave.disabled = false;
    }
}
</script>


<!-- Format money on client view -->
<script>
document.addEventListener('DOMContentLoaded', function () {
        const txt = document.getElementById('<%= txt_Money.ClientID %>');
        const hid = document.getElementById('<%= hidMoneyValue.ClientID %>');

        txt.addEventListener('input', function () {
            let raw = txt.value.replace(/,/g, '').replace(/[^0-9]/g, '');

            hid.value = raw;
            txt.value = raw === '' ? '' : Number(raw).toLocaleString('en-US');
        });
    });
</script>



<!-- Xử lý data accounting code dropdown - search -->
<script>
    let suggestTimer = null;

    function searchSuggest(input) {
        clearTimeout(suggestTimer);

        const accName = document.getElementById('<%= txt_AccountingName.ClientID %>');

        let keyword = input.value.trim();
        let box = document.getElementById('suggestBox');

        if (keyword.length === 0) {
            box.style.display = 'none';
            box.innerHTML = '';
            document.getElementById('<%= hid_AccountingCode.ClientID %>').value = '';
            accName.value = '';
            return;
        }

        suggestTimer = setTimeout(function () {
            fetch('<%= ResolveUrl("EM_ExType_mode.aspx/SearchExType") %>', {
                method: 'POST',
                headers: {
                    'Content-Type': 'application/json; charset=utf-8'
                },
                body: JSON.stringify({ keyword: keyword })
            })
            .then(response => response.json())
            .then(result => {
                let data = result.d;
                box.innerHTML = '';

                if (!data || data.length === 0) {
                    box.style.display = 'none';
                    return;
                }

                data.forEach(item => {
                    let div = document.createElement('div');
                    div.className = 'suggest-item';
                    div.textContent = item.id + ' - ' + item.name;

                    div.onclick = function () {
                        input.value = item.id;
                        accName.value = item.name;
                        document.getElementById('<%= hid_AccountingCode.ClientID %>').value = item.id;
                        document.getElementById('<%= hid_AccountingName.ClientID %>').value = item.name;
                        box.style.display = 'none';
                        box.innerHTML = '';
                    };

                    box.appendChild(div);
                });

                box.style.display = 'block';
            });
        }, 300);
}
</script>