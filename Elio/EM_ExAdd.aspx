<%@ Page Language="C#" AutoEventWireup="true" CodeFile="EM_ExAdd.aspx.cs" Inherits="EM_ExAdd" %>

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
        /*.btn-blue{background-color:blue;color:white;}
    .btn-blue:hover{background-color:blue;color:white;}
    .btn-red{background-color:red;color:white;}
    .btn-red:hover{background-color:red;color:white;}*/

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

        .btn-green{  background: rgba(54, 184, 82, 0.8); border-color: rgba(1, 113, 26, 0.8); font-weight:700; }
        .btn-green:hover{  background: rgba(37, 155, 63, 0.8); }
    </style>


    <!-- css content -->
    <style>
        .pcr-wrap {
            padding: 24px;
        }

        .pcr-header {
            background: #1e2a38;
            border-radius: 12px 12px 0 0;
            padding: 20px 24px;
            display: flex;
            justify-content: space-between;
            align-items: flex-start;
        }

        .pcr-header-left h2 {
            color: #fff;
            font-size: 18px;
            font-weight: 500;
            margin: 0 0 6px;
        }

        .pcr-header-left p {
            color: rgba(255,255,255,0.65);
            font-size: 13px;
            margin: 0;
        }

        .pcr-header-right {
            text-align: right;
        }

            .pcr-header-right .label {
                color: rgba(255,255,255,0.55);
                font-size: 12px;
                margin: 0 0 4px;
            }

            .pcr-header-right .amount {
                color: #4ecfa0;
                font-size: 26px;
                font-weight: 500;
                margin: 0;
            }

        .content_below {
            padding: 20px 24px;
            background: white;
        }

        .pcr-card {
            background: #fff;
            padding: 16px 20px;
            border: 1px solid #e5e7eb;
            border-radius: 12px;
            margin-bottom: 15px;
        }

        .pcr-card2 {
            background: azure;
            padding: 16px 20px;
            border: 1px solid #e5e7eb;
            border-radius: 12px;
            margin-bottom: 15px;
        }


        .pcr-account-grid {
            display: grid;
            grid-template-columns: 1fr 1fr 1fr;
            gap: 16px;
        }

            .pcr-account-grid > div:not(:last-child) {
                border-right: 1px solid #d1d5db;
                padding-right: 20px;
            }

            .pcr-account-grid > div:not(:first-child) {
                padding-left: 20px;
            }

        .pcr-field-label {
            font-size: 12px;
            color: #6b7280;
            margin: 0 0 6px;
        }

        .pcr-field-value {
            font-size: 14px;
            font-weight: 500;
            color: #111827;
            margin: 0;
        }

        .pcr-badge-progress {
            display: inline-flex;
            align-items: center;
            gap: 6px;
            background: #fef3cd;
            color: #856404;
            font-size: 12px;
            font-weight: 500;
            padding: 4px 10px;
            border-radius: 20px;
        }

        .pcr-badge-dot {
            width: 6px;
            height: 6px;
            border-radius: 50%;
            background: #f0a500;
            display: inline-block;
        }

        .pcr-section-title {
            font-size: 13px;
            color: #6b7280;
            margin: 0 0 10px;
        }

        .pcr-description {
            font-size: 14px;
            line-height: 1.7;
            color: #111827;
            margin: 0;
        }

        .pcr-attachment {
            display: flex;
            align-items: center;
            gap: 12px;
            padding: 12px 14px;
            border: 1px solid #e5e7eb;
            border-radius: 8px;
            cursor: pointer;
        }

        .pcr-attachment2 {
            display: flex;
            align-items: center;
            gap: 12px;
            padding: 12px 14px;
            border: 1px solid #e5e7eb;
            border-radius: 8px;
            cursor: pointer;
            width: 20%;
        }

        .pcr-pdf-icon {
            width: 36px;
            height: 36px;
            background: #e53e3e;
            border-radius: 6px;
            display: flex;
            align-items: center;
            justify-content: center;
            color: #fff;
            font-size: 11px;
            font-weight: 700;
            flex-shrink: 0;
        }

        .pcr-attachment-name {
            font-size: 13px;
            font-weight: 500;
            color: #111827;
            margin: 0;
        }

        .pcr-attachment-size {
            font-size: 12px;
            color: #6b7280;
            margin: 0;
        }

        .pcr-timeline {
            display: flex;
            flex-direction: column;
        }

        .pcr-timeline-item {
            display: flex;
            align-items: flex-start;
            gap: 12px;
            padding-bottom: 18px;
            position: relative;
        }

            .pcr-timeline-item:not(:last-child)::before {
                content: '';
                position: absolute;
                left: 13px;
                top: 28px;
                width: 1.5px;
                height: calc(100% - 10px);
                background: #e5e7eb;
            }

        .pcr-timeline-icon {
            width: 28px;
            height: 28px;
            border-radius: 50%;
            display: flex;
            align-items: center;
            justify-content: center;
            flex-shrink: 0;
        }

            .pcr-timeline-icon.done {
                background: #e6f7f0;
                color: #1a9a6e;
            }

            .pcr-timeline-icon.pending {
                background: #fff3e0;
                color: #e65c00;
                border: 1.5px solid #f0a500;
            }

        .pcr-timeline-actor {
            font-size: 13px;
            font-weight: 500;
            color: #111827;
            margin: 0;
        }

        .pcr-timeline-time {
            font-size: 12px;
            color: #6b7280;
            margin: 2px 0 0;
        }

        .pcr-timeline-status {
            display: inline-block;
            font-size: 11px;
            font-weight: 600;
            padding: 2px 8px;
            border-radius: 20px;
            margin-left: 6px;
        }

        .pcr-status-inprogress {
            background: #fff3e0;
            color: #b94e00;
        }

        .pcr-timeline-sub {
            font-size: 12px;
            color: #6b7280;
            margin: 2px 0 0;
        }




        /* Textarea */
        .pcf-textarea {
            /*border: 1px solid #d1d5db;*/
            border: none;
            border-radius: 6px;
            /*padding: 10px 12px;*/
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

        .pcf-upload-icon {
            color: #2563eb;
            margin-bottom: 8px;
            display: inline-block;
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

                                <%--<div id="trong" runat="server"
                                    style="display: flex; flex-direction: column; justify-content: center; align-items: center; text-align: center; width: 100%; min-height: 150px; gap: 12px;">

                                    <p style="margin: 0;" id="p1" runat="server">目前尚未收到任何費用申請</p>

                                    <p style="margin: 0;" id="p2" runat="server">目前餘額已達到上限</p>


                                    <button type="button" class="btn btn-primary mt-1" id="newbutien" runat="server">
                                        點擊新增
                                    </button>
                                </div>--%>

                                <!-- content -->
                                <div class="pcr-wrap" id="butien" runat="server">  

                                    <!-- header -->
                                    <div class="pcr-header">
                                        <div class="pcr-header-left">
                                            <h2>備用金撥補申請</h2>
                                            <p>申請人：<span id="account" runat="server">林美玲</span>（<span id="department" runat="server">總務部</span>）｜ 
                                                申請日期：<span id="dateadd" runat="server">2026-05-11</span></p>
                                        </div>
                                        <div class="pcr-header-right">
                                            <p class="label">申請撥補金額</p>
                                            <p class="amount">
                                                NT$ <span class="fw-bold" id="needadd" runat="server">17,550</span>
                                            </p>
                                        </div>
                                    </div>

                                    <!-- content below -->
                                    <div class="content_below" >

                                        <!-- Block 1 | Money infor -->
                                        <div class="pcr-card2">
                                            <div class="pcr-account-grid">
                                                <div>
                                                    <p class="pcr-field-label text-primary">目標帳戶</p>
                                                    <p class="pcr-field-value fw-bold">總公司 - 總務部零用金帳戶</p>
                                                </div>
                                                

                                                <div>
                                                    <p class="pcr-field-label text-primary">目前餘額 / 額度上限</p>
                                                    <p class="pcr-field-value">
                                                        <span class=" fw-bold" id="curentmoney" runat="server">$2,450</span> / <span id="summoney" runat="server">$20,000</span>

                                                    </p>
                                                </div>
                                                <%--<div>
                                                    <p class="pcr-field-label text-primary">系統判定</p>
                                                    <span class="pcr-badge-progress">
                                                        
                                                    </span>
                                                </div>--%>
                                            </div>
                                        </div>

                                        <!-- Block 2 | Note -->
                                        <p class="pcr-section-title">申請說明</p>
                                        <div class="pcr-card">

                                            <%--<p class="pcr-description">本月差旅費與零星快遞費用支出較多，現金水位已不足，申請補足額度以便後續繼續作業。已將本月前半核銷清單彙總表作為附件夾帶。</p>--%>

                                            <textarea id="txt_Note" runat="server" class="pcf-textarea" rows="3" style="resize: none;" placeholder="請輸入補款費用原因..."></textarea>

                                        </div>

                                        <!-- Block 3 | PDF -->
                                        <p class="pcr-section-title">附件資料</p>
                                        <div class="pcr-attachment2" style="margin-bottom:15px;" id="divpdf" runat="server">
                                            <div class="pcr-pdf-icon">PDF</div>
                                            <div>
                                                <p class="pcr-attachment-name fw-bold">
                                                    <span id="pdfname" runat="server">5月上半月核銷彙總報表.pdf</span>
                                                </p>
                                                <p class="pcr-attachment-size">
                                                    <span id="pdfsize"></span>
                                                </p>
                                            </div>
                                        </div>

                                        <asp:FileUpload ID="pcfFileInput" runat="server" style="display:none" onchange="pcfHandleFiles(this.files)"
                                                accept=".pdf" />
                                        <div class="pcr-attachment2" style="margin-bottom: 15px;" id="divupload" runat="server" onclick="document.getElementById('pcfFileInput').click()">

                                            <div class="pcf-upload-icon">
                                                <svg width="36" height="36" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.5" stroke-linecap="round" stroke-linejoin="round">
                                                    <polyline points="16 16 12 12 8 16"></polyline>
                                                    <line x1="12" y1="12" x2="12" y2="21"></line>
                                                    <path d="M20.39 18.39A5 5 0 0 0 18 9h-1.26A8 8 0 1 0 3 16.3"></path>
                                                </svg>
                                            </div>
                                            <div>
                                                <p class="pcr-attachment-name fw-bold">上傳檔案</p>
                                                <p class="pcr-attachment-size">.pdf</p>
                                            </div>
                                        </div>

                                        <!-- Block 4 | Status -->
                                        <div id="block4" runat="server">
                                            <p class="pcr-section-title">審核流程</p>
                                            <div class="pcr-timeline">
                                                <div class="pcr-timeline-item">
                                                    <div class="pcr-timeline-icon done">✓</div>
                                                    <div>
                                                        <p class="pcr-timeline-actor">提出申請</p>
                                                        <p class="pcr-timeline-time"><span id="dateadd2" runat="server">2026-05-11 09:30</span> ｜ 
                                                            <span id="account2" runat="server">林美玲</span>（<span id="department2" runat="server">總務部</span>）</p>
                                                    </div>
                                                </div>
                                                <div class="pcr-timeline-item">
                                                    <div class="pcr-timeline-icon pending">◷</div>
                                                    <div>
                                                        <p class="pcr-timeline-actor">
                                                            財務部審核 <span class="pcr-timeline-status pcr-status-inprogress">進行中</span>
                                                        </p>
                                                        <p class="pcr-timeline-sub">財務部主管（您的節點）</p>
                                                    </div>
                                                </div>
                                            </div>
                                        </div>

                                    </div>

                                        <asp:Button ID="btnSave" runat="server" CssClass="btn-save" OnClick="btnSave_Click" Text="存檔"/>

                                    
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
//@ts-nocheck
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


<!-- Open from when click button -->
<script>
document.addEventListener("DOMContentLoaded", function () {
    const btn = document.getElementById("newbutien");
    const div1 = document.getElementById("trong");
    const div2 = document.getElementById("butien");


    btn.addEventListener("click", function () {
        //alert("Bạn vừa nhấn nút新增申請");

        div1.style.display = "none";
        div2.style.display = "block";


    });
});
</script>


<!-- Handle File Attach -->
<script>
function pcfHandleFiles(files) {
    var file = files[0];
    if (!file) return;
    var preview = document.getElementById('divpdf');
    var upload = document.getElementById('divupload');

    var pdfname = document.getElementById('pdfname');
    var pdfsize = document.getElementById('pdfsize');



    // PDF: show pdf file name
    upload.style.display = 'none';
    preview.style.display = 'flex';
    //document.querySelector('#divpdf .pcr-attachment-name').textContent = file.name;
    pdfname.innerText = file.name;
    pdfsize.innerText = (file.size / 1024 / 1024).toFixed(2) + ' MB';
}
</script>
