<%@ Page Language="C#" AutoEventWireup="true" CodeFile="EM_ExSetup.aspx.cs" Inherits="EM_ExSetup" %>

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
            float: right;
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
                                <div style="background: #f8f9fa; border-radius: 12px; border: 0.5px solid var(--color-border-tertiary); padding: 1.5rem 2rem; font-family: inherit;">

                                    <div style="display: flex; justify-content: space-between; align-items: flex-start; margin-bottom: 0.25rem;">
                                        <div>
                                            <h2 style="font-size: 18px; font-weight: 500; margin: 0 0 4px;">零用金帳戶新增 / 編輯</h2>
                                            <%--<p style="font-size: 12px; color: #6c757d; margin: 0;">獨配各部門獨立的備用金錢箱，此提前須保管人的負地金額査</p>--%>
                                        </div>
                                        <%--<a href="#" style="font-size: 13px; color: #0d6efd; text-decoration: none; white-space: nowrap; margin-top: 4px;">
                                            <button class="btn-save">存檔</button>
                                        </a>--%>

                                        <asp:Button ID="btnSave" runat="server" CssClass="btn-save" OnClick="btnSave_Click" Text="存檔"/>
                                    </div>

                                    <hr style="border: none; border-top: 1px solid #dee2e6; margin: 1.25rem 0;">

                                    <div class="row g-3">
                                        <!-- Account Code -->
                                        <div class="col-6">
                                            <label class="form-label" style="font-size: 12px; color: #6c757d;">帳戶代號</label>
                                            <%--<input type="text" class="form-control" value="PCA-2026-015">--%>
                                            <asp:TextBox ID="txt_AccountCode" runat="server" CssClass="form-control"></asp:TextBox>
                                        </div>

                                        <!-- Account Name -->
                                        <div class="col-6">
                                            <label class="form-label" style="font-size: 12px; color: #6c757d;">帳戶名稱 (Account Name) <span class="text-danger">*</span></label>
                                            <%--<input type="text" class="form-control" placeholder="例：台中區業務部備用金">--%>
                                            <asp:TextBox ID="txt_AccountName" runat="server" CssClass="form-control" placeholder="例：台中區業務部備用金"></asp:TextBox>
                                        </div>

                                        <!-- Department -->
                                        <div class="col-6">
                                            <label class="form-label" style="font-size: 12px; color: #6c757d;">所屬部門 (Department) <span class="text-danger">*</span></label>
                                            <select class="form-select" disabled>
                                                <option value="">-- 選擇組織架構 --</option>
                                            </select>
                                        </div>

                                        <!-- User Manager -->
                                        <div class="col-6">
                                            <label class="form-label" style="font-size: 12px; color: #6c757d;">保管人員 (Custodian) <span class="text-danger">*</span></label>
                                            <select class="form-select" id="dd_Manager" runat="server">
                                                <option value="">-- 指派員工 ID --</option>
                                                <option value="admin"> admin </option>
                                            </select>
                                        </div>

                                        <!-- Currency -->
                                        <div class="col-4">
                                            <label class="form-label" style="font-size: 12px; color: #6c757d;">幣別 (Currency)</label>
                                            <select class="form-select" id="dd_Currency" runat="server">
                                                <option value="TWD">TWD (新台幣)</option>
                                                <%--<option>USD (美金)</option>
                                                <option>VND (越南盾)</option>--%>
                                            </select>
                                        </div>

                                        <!-- Max Money -->
                                        <div class="col-4">
                                            <label class="form-label" style="font-size: 12px; color: #0d6efd;">核定最高額度 (Max Limit) 
                                                <span class="text-danger">*</span>
                                                <span id="moneyError" style="display: none; color: red;">金額必須大於 0</span>
                                            </label>
                                            <asp:TextBox ID="txt_MaxMoney" runat="server" CssClass="form-control"  autocomplete="off"
                                                oninput="checkMoney(this)"></asp:TextBox>
                                                        <asp:HiddenField ID="hidMoneyMax" runat="server" />
                                            <%--this.value = this.value.replace(/[^0-9.]/g, '').replace(/(\..*)\./g, '$1')--%>
                                        </div>

                                        <!-- Min Money -->
                                        <div class="col-4">
                                            <label class="form-label" style="font-size: 12px; color: #6c757d;">補充金額下限 (Threshold)</label>
                                            <asp:TextBox ID="txt_MinMoney" runat="server" CssClass="form-control"  autocomplete="off"
                                                oninput="this.value = this.value.replace(/[^0-9.]/g, '').replace(/(\..*)\./g, '$1')"></asp:TextBox>
                                                        <asp:HiddenField ID="hidMoneyMin" runat="server" />

                                            <%--<div style="font-size: 11px; color: #6c757d; margin-top: 4px;">當比此金額時提醒補充</div>--%>
                                        </div>

                                        <!-- Accounting Code -->
                                        <div class="col-6">
                                            <label class="form-label" style="font-size: 12px; color: #6c757d;">對應總會計科目 <%--<span class="text-danger">*</span>--%></label>
                                            <%--<input type="text" class="form-control" placeholder="例：1113000（零用金）">--%>
                                            <asp:TextBox ID="txt_AccountingCode" runat="server" CssClass="form-control" placeholder="例：1113000（零用金）" 
                                                oninput="this.value = this.value.replace(/[^0-9]/g, '')"></asp:TextBox>
                                        </div>

                                        <!-- Status -->
                                        <div class="col-6">
                                            <label class="form-label" style="font-size: 12px; color: #6c757d;">帳戶狀態 (Status)</label>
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
            </article>
        </div>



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


<!-- Format money on client view -->
<script>
document.addEventListener('DOMContentLoaded', function () {
    const max = document.getElementById('<%= txt_MaxMoney.ClientID %>');
    const min = document.getElementById('<%= txt_MinMoney.ClientID %>');

    const hidmax = document.getElementById('<%= hidMoneyMax.ClientID %>');
    const hidmin = document.getElementById('<%= hidMoneyMin.ClientID %>');


    max.addEventListener('input', function () {
        let raw = max.value.replace(/,/g, '').replace(/[^0-9]/g, '');

        hidmax.value = raw;
        max.value = raw === '' ? '' : Number(raw).toLocaleString('en-US');
    });


    min.addEventListener('input', function () {
        let raw = min.value.replace(/,/g, '').replace(/[^0-9]/g, '');
    
        hidmin.value = raw;
        min.value = raw === '' ? '' : Number(raw).toLocaleString('en-US');
    });
});

</script>


<!-- Check số tiền khi user nhập vào -->
<script>
function checkMoney(input) {

    let btnsave = document.getElementById('<%= btnSave.ClientID %>');
    const hidmaxmoney = document.getElementById('<%= hidMoneyMax.ClientID %>');
    let error = document.getElementById('moneyError');

    // Chỉ giữ số
    let raw = input.value.replace(/,/g, '').replace(/[^0-9]/g, '');

    // Format tiền
    input.value = raw === '' ? '' : Number(raw).toLocaleString('en-US');

    let money = Number(raw);

    // let maxMoneyText = hidmaxmoney ? hidmaxmoney.value : "0";
    // let maxMoneyRaw = maxMoneyText.replace(/,/g, '').replace(/[^0-9]/g, '');
    // let max_money = Number(maxMoneyRaw);

    let errorMessage = "";

    if (raw !== '' && money <= 0) {
        errorMessage = '金額必須大於 0'; // phải lớn hơn 0
    }
    // else if (raw !== '' && money > max_money) {
    //     errorMessage = '超出限額的金額';   // đã vượt quá hạn mức
    // }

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