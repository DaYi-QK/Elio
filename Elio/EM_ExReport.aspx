<%@ Page Language="C#" AutoEventWireup="true" CodeFile="EM_ExReport.aspx.cs" Inherits="EM_ExReport" %>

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

        .btn-green {
            background: rgba(54, 184, 82, 0.8);
            border-color: rgba(1, 113, 26, 0.8);
            font-weight: 700;
        }

            .btn-green:hover {
                background: rgba(37, 155, 63, 0.8);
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
        /* ===== R04 Dashboard CSS ===== */

        .r04-page {
            background: #f3f4f6;
            padding: 1.5rem;
            min-height: 100%;
            font-family: sans-serif;
            box-sizing: border-box;
        }

        /* Header */
        .r04-header {
            display: flex;
            align-items: center;
            justify-content: space-between;
            flex-wrap: wrap;
            gap: 12px;
            margin-bottom: 1.25rem;
        }

        .r04-title h1 {
            font-size: 20px;
            font-weight: 600;
            color: #111827;
            margin: 0;
        }

        .r04-title p {
            font-size: 12px;
            color: #6b7280;
            margin: 3px 0 0;
        }

        .r04-controls {
            display: flex;
            align-items: center;
            gap: 8px;
            flex-wrap: wrap;
        }

        .r04-select {
            font-size: 13px;
            padding: 5px 10px;
            border: 1px solid #d1d5db;
            border-radius: 8px;
            background: #ffffff;
            color: #374151;
            cursor: pointer;
            outline: none;
        }

        .r04-btn-pdf {
            font-size: 13px;
            padding: 6px 14px;
            border-radius: 8px;
            border: none;
            background: #2563eb;
            color: #ffffff;
            cursor: pointer;
            font-weight: 500;
        }

            .r04-btn-pdf:hover {
                background: #1d4ed8;
            }

        /* KPI Cards — compact height */
        .r04-kpi-grid {
            display: grid;
            grid-template-columns: repeat(3, 1fr);
            gap: 12px;
            margin-bottom: 1.25rem;
        }

        @media (max-width: 640px) {
            .r04-kpi-grid {
                grid-template-columns: 1fr;
            }
        }

        .r04-kpi-card {
            background: #ffffff;
            border: 1px solid #e5e7eb;
            border-radius: 12px;
            padding: 0.75rem 1.25rem; /* giảm padding trên/dưới */
        }

        .r04-kpi-label {
            font-size: 11px;
            color: #6b7280;
            margin-bottom: 4px;
        }

        .r04-kpi-value {
            font-size: 24px;
            font-weight: 600;
            color: #111827;
            line-height: 1.2;
        }

        .r04-kpi-value--sm {
            font-size: 17px;
        }

        .r04-unit {
            font-size: 13px;
            font-weight: 400;
            color: #6b7280;
            margin-left: 4px;
        }

        .r04-kpi-sub {
            font-size: 11px;
            margin-top: 4px;
        }

            .r04-kpi-sub.up {
                color: #16a34a;
            }

            .r04-kpi-sub.muted {
                color: #6b7280;
            }

        /* Charts Grid */
        .r04-chart-grid {
            display: grid;
            grid-template-columns: 1fr 2fr;
            gap: 16px;
        }

        @media (max-width: 640px) {
            .r04-chart-grid {
                grid-template-columns: 1fr;
            }
        }

        .r04-chart-card {
            background: #ffffff;
            border: 1px solid #e5e7eb;
            border-radius: 12px;
            padding: 1rem 1.25rem;
        }

        .r04-chart-title {
            font-size: 12px;
            font-weight: 500;
            color: #6b7280;
            margin-bottom: 0.75rem;
        }

        /* Donut */
        .r04-donut-wrap {
            display: flex;
            flex-direction: column;
            align-items: center;
            gap: 0.75rem;
        }

        .r04-legend {
            width: 100%;
            display: flex;
            flex-direction: column;
            gap: 6px;
        }

        .r04-legend-item {
            display: flex;
            align-items: center;
            justify-content: space-between;
            font-size: 12px;
            color: #374151;
        }

        .r04-legend-left {
            display: flex;
            align-items: center;
            gap: 7px;
        }

        .r04-dot {
            display: inline-block;
            width: 9px;
            height: 9px;
            border-radius: 50%;
            flex-shrink: 0;
        }

        /* Bar chart SVG container — responsive, no clipping */
        .r04-bar-svg {
            display: block;
            width: 100%;
            height: auto;
            overflow: visible;
        }
    </style>


    <!-- css chart cột -->
    <style>
        /* Bar scroll wrapper */
        .r04-bar-scroll {
            overflow-x: auto;
            overflow-y: hidden;
            -webkit-overflow-scrolling: touch; /* smooth scroll mobile */
            padding-bottom: 4px;
        }

            /* Ẩn scrollbar nhưng vẫn scroll được */
            .r04-bar-scroll::-webkit-scrollbar {
                height: 4px;
            }

            .r04-bar-scroll::-webkit-scrollbar-track {
                background: #f3f4f6;
                border-radius: 2px;
            }

            .r04-bar-scroll::-webkit-scrollbar-thumb {
                background: #d1d5db;
                border-radius: 2px;
            }

        .r04-bar-svg-dynamic {
            display: block;
            height: 210px; /* chiều cao cố định */
            min-width: 100%; /* ít nhất full width */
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

                                <!-- content -->
                                <div class="r04-page">

                                    <!-- Header -->
                                    <div class="r04-header">
                                        <div class="r04-title">
                                            <h1>費用類別統計分析</h1>
                                            <%--<p>分析各部門費用金支出結構與歷史趨勢</p>--%>
                                        </div>
                                        <div class="r04-controls">
                                            <%--<select class="r04-select">
                                                <option>loai ung</option>
                                            </select>--%>
                                            <asp:DropDownList ID="dd_ExType" runat="server"
                                                ClientIDMode="Static" CssClass="r04-select"
                                                AutoPostBack="False"
                                                OnSelectedIndexChanged="FilterChanged"
                                                EnableViewState="true">
                                                <asp:ListItem Text="所有費用類別" Value="" />
                                            </asp:DropDownList>

                                            <%--<select class="r04-select">
                                                <option>2026年 4月</option>
                                            </select>--%>
                                            <asp:DropDownList ID="dd_MonthFrom" runat="server"
                                                ClientIDMode="Static" CssClass="r04-select"
                                                EnableViewState="true"
                                                AutoPostBack="False"
                                                OnSelectedIndexChanged="FilterChanged" />

                                            <asp:DropDownList ID="dd_MonthTo" runat="server"
                                                ClientIDMode="Static" CssClass="r04-select"
                                                EnableViewState="true"
                                                AutoPostBack="False"
                                                OnSelectedIndexChanged="FilterChanged" />


                                            <select class="r04-select" disabled>
                                                <option>全部分公司/部門</option>
                                            </select>
                                            <button class="r04-btn-pdf" type="button" id="btnSave" disabled>匯出 PDF 報告</button>
                                        </div>
                                    </div>

                                    <!-- KPI Cards -->
                                    <div class="r04-kpi-grid">
                                        <div class="r04-kpi-card">
                                            <div class="r04-kpi-label">本月應核銷金額</div>
                                            <div class="r04-kpi-value">
                                                NT$
                                                <label id="sum_money" runat="server">124,500</label>
                                            </div>
                                            <div class="r04-kpi-sub up">
                                                <span id="mom_diff" runat="server">↑ 12% 較上月高出</span>
                                            </div>
                                        </div>
                                        <div class="r04-kpi-card">
                                            <div class="r04-kpi-label">本月單據筆數</div>
                                            <div class="r04-kpi-value">
                                                <label id="sum_request" runat="server">42 </label>
                                                <span class="r04-unit">張</span>

                                            </div>
                                        </div>
                                        <div class="r04-kpi-card">
                                            <div class="r04-kpi-label">最高支出科目</div>
                                            <div class="r04-kpi-value r04-kpi-value--sm">
                                                <span id="top_category" runat="server">交通差旅費</span>
                                            </div>
                                            <div class="r04-kpi-sub muted">
                                                <span id="top_category_pct" runat="server">45%</span>
                                            </div>
                                        </div>
                                    </div>


                                    <span id="donut_json" runat="server" style="display: none"></span>
                                    <span id="bar_json" runat="server" style="display: none"></span>

                                    <!-- Charts -->
                                    <div class="r04-chart-grid">





                                        <!-- Donut -->
                                        <%--<div class="r04-chart-card">
                                            <div class="r04-chart-title">費用類別分佈</div>
                                            <div class="r04-donut-wrap">
                                                <svg viewBox="0 0 160 160" width="130" height="130">
                                                    <circle cx="80" cy="80" r="55" fill="none" stroke="#e5e7eb" stroke-width="22" />
                                                    <circle cx="80" cy="80" r="55" fill="none" stroke="#f97316" stroke-width="22"
                                                        stroke-dasharray="155.51 345.58" stroke-dashoffset="86.39" transform="rotate(-90 80 80)" />
                                                    <circle cx="80" cy="80" r="55" fill="none" stroke="#60a5fa" stroke-width="22"
                                                        stroke-dasharray="86.39 345.58" stroke-dashoffset="-69.12" transform="rotate(-90 80 80)" />
                                                    <circle cx="80" cy="80" r="55" fill="none" stroke="#34d399" stroke-width="22"
                                                        stroke-dasharray="69.12 345.58" stroke-dashoffset="-155.51" transform="rotate(-90 80 80)" />
                                                    <text x="80" y="76" text-anchor="middle" font-size="12" fill="#6b7280" font-family="sans-serif">Total</text>
                                                    <text x="80" y="92" text-anchor="middle" font-size="10" fill="#9ca3af" font-family="sans-serif">NT$124,500</text>
                                                </svg>
                                                <div class="r04-legend">
                                                    <div class="r04-legend-item">
                                                        <div class="r04-legend-left"><span class="r04-dot" style="background: #f97316"></span>交通差旅</div>
                                                        <span>45%</span>
                                                    </div>
                                                    <div class="r04-legend-item">
                                                        <div class="r04-legend-left"><span class="r04-dot" style="background: #60a5fa"></span>交際費</div>
                                                        <span>25%</span>
                                                    </div>
                                                    <div class="r04-legend-item">
                                                        <div class="r04-legend-left"><span class="r04-dot" style="background: #34d399"></span>辦公文具</div>
                                                        <span>20%</span>
                                                    </div>
                                                </div>
                                            </div>
                                        </div>--%>
                                        <div class="r04-chart-card">
                                            <div class="r04-chart-title">費用類別分佈</div>
                                            <div class="r04-donut-wrap">

                                                <svg id="donut_svg" viewBox="0 0 160 160" width="130" height="130">
                                                    <!-- Vòng nền xám — giữ cố định -->
                                                    <circle cx="80" cy="80" r="55" fill="none" stroke="#e5e7eb" stroke-width="22" />
                                                    <!-- Các segment và label center sẽ được JS inject vào đây -->
                                                </svg>

                                                <!-- Legend động — JS sẽ render vào đây -->
                                                <div id="donut_legend" class="r04-legend"></div>

                                            </div>
                                        </div>


                                        <!-- Bar chart — viewBox có padding đủ để cột không bị khuất -->
                                        <%--<div class="r04-chart-card">
                                            <div class="r04-chart-title">近 6 個月核銷趨勢</div>
                                            <!--
        viewBox: x bắt đầu từ 0, width=480 (rộng hơn), height=210
        Mỗi nhóm cột rộng 60px, 6 nhóm = 360px + padding 2 bên 40px = 440px tổng
        Cột cuối kết thúc tại x=440, còn dư 40px → không bị khuất
      -->
                                            <svg class="r04-bar-svg" viewBox="0 0 480 210" preserveAspectRatio="xMidYMid meet">
                                                <!-- Trục Y -->
                                                <line x1="38" y1="8" x2="38" y2="168" stroke="#e5e7eb" stroke-width="1" />
                                                <!-- Trục X -->
                                                <line x1="38" y1="168" x2="472" y2="168" stroke="#e5e7eb" stroke-width="1" />

                                                <!-- Gridlines ngang (tuỳ chọn) -->
                                                <line x1="38" y1="48" x2="472" y2="48" stroke="#f3f4f6" stroke-width="0.8" stroke-dasharray="4 3" />
                                                <line x1="38" y1="88" x2="472" y2="88" stroke="#f3f4f6" stroke-width="0.8" stroke-dasharray="4 3" />
                                                <line x1="38" y1="128" x2="472" y2="128" stroke="#f3f4f6" stroke-width="0.8" stroke-dasharray="4 3" />

                                                <!-- Cột + label — spacing đều: mỗi nhóm 72px, cột rộng 44px -->
                                                <!-- 11月  center=76 -->
                                                <rect x="54" y="108" width="44" height="60" rx="4" fill="#93c5fd" />
                                                <text x="76" y="185" text-anchor="middle" font-size="11" fill="#6b7280" font-family="sans-serif">11月</text>

                                                <!-- 12月  center=148 -->
                                                <rect x="126" y="83" width="44" height="85" rx="4" fill="#60a5fa" />
                                                <text x="148" y="185" text-anchor="middle" font-size="11" fill="#6b7280" font-family="sans-serif">12月</text>

                                                <!-- 1月   center=220 -->
                                                <rect x="198" y="103" width="44" height="65" rx="4" fill="#93c5fd" />
                                                <text x="220" y="185" text-anchor="middle" font-size="11" fill="#6b7280" font-family="sans-serif">1月</text>

                                                <!-- 2月   center=292 -->
                                                <rect x="270" y="48" width="44" height="120" rx="4" fill="#2563eb" />
                                                <text x="292" y="185" text-anchor="middle" font-size="11" fill="#6b7280" font-family="sans-serif">2月</text>

                                                <!-- 3月   center=364 -->
                                                <rect x="342" y="58" width="44" height="110" rx="4" fill="#3b82f6" />
                                                <text x="364" y="185" text-anchor="middle" font-size="11" fill="#6b7280" font-family="sans-serif">3月</text>

                                                <!-- 本月  center=428 — cột cuối cùng, cách trục phải 44px -->
                                                <rect x="406" y="98" width="44" height="70" rx="4" fill="#10b981" />
                                                <text x="428" y="185" text-anchor="middle" font-size="11" fill="#6b7280" font-family="sans-serif">本月</text>
                                            </svg>
                                        </div>--%>

                                        <div class="r04-chart-card r04-bar-card">
                                            <div class="r04-chart-title">近 6 個月核銷趨勢</div>
                                            <!-- scroll wrapper -->
                                            <div id="bar_scroll_wrap" class="r04-bar-scroll">
                                                <svg id="bar_svg" class="r04-bar-svg-dynamic">
                                                    <!-- trục và cột sẽ được JS inject -->
                                                </svg>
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


<!-- Handle chart -->
<!-- Handle chart — GỘP cả donut + bar vào 1 script -->
<script>
(function () {

    var COLORS = ['#f97316', '#60a5fa', '#34d399', '#a78bfa', '#fb7185', '#fbbf24', '#38bdf8', '#4ade80', '#f472b6', '#94a3b8'];
    var BAR_COLORS = ['#93c5fd', '#60a5fa', '#93c5fd', '#2563eb', '#3b82f6', '#93c5fd', '#60a5fa', '#3b82f6', '#2563eb', '#60a5fa', '#3b82f6', '#93c5fd'];
    var LAST_COLOR = '#10b981';
    var NS = 'http://www.w3.org/2000/svg';

    // ── Helper tạo SVG element ──
    function svgEl(tag, attrs) {
        var e = document.createElementNS(NS, tag);
        Object.keys(attrs).forEach(function (k) { e.setAttribute(k, attrs[k]); });
        return e;
    }

    // ══════════════════════════════
    // DONUT CHART
    // ══════════════════════════════
    function drawDonut() {
        var el = document.getElementById('donut_json');
        if (!el) return;

        var raw = (el.innerText || el.textContent || '').trim();
        if (!raw || raw === '[]' || raw === '') { showDonutEmpty(); return; }

        var data;
        try { data = JSON.parse(raw); } catch (e) { showDonutEmpty(); return; }
        if (!data.length) { showDonutEmpty(); return; }

        var svg = document.getElementById('donut_svg');
        var legend = document.getElementById('donut_legend');
        if (!svg || !legend) return;

        var cx = 80, cy = 80, r = 55, strokeW = 22;
        var circumference = 2 * Math.PI * r;

        // Xóa segment + label cũ
        svg.querySelectorAll('circle.seg, text.donut-label').forEach(function (n) { n.parentNode.removeChild(n); });

        var offset = 0;
        data.forEach(function (item, i) {
            var dashLen = (item.pct / 100) * circumference;
            var dashGap = circumference - dashLen;
            var c = svgEl('circle', {
                cx: cx, cy: cy, r: r,
                fill: 'none',
                stroke: COLORS[i % COLORS.length],
                'stroke-width': strokeW,
                'stroke-dasharray': dashLen + ' ' + dashGap,
                'stroke-dashoffset': -offset,
                transform: 'rotate(-90 ' + cx + ' ' + cy + ')'
            });
            c.classList.add('seg');
            svg.appendChild(c);
            offset += dashLen;
        });

        // Text giữa
        var t1 = document.createElementNS(NS, 'text');
        t1.setAttribute('x', cx); t1.setAttribute('y', cy - 5);
        t1.setAttribute('text-anchor', 'middle'); t1.setAttribute('font-size', '12');
        t1.setAttribute('fill', '#6b7280'); t1.setAttribute('font-family', 'sans-serif');
        t1.classList.add('donut-label'); t1.textContent = 'Total';
        svg.appendChild(t1);

        var total = data.reduce(function (s, d) { return s + d.money; }, 0);
        var t2 = document.createElementNS(NS, 'text');
        t2.setAttribute('x', cx); t2.setAttribute('y', cy + 11);
        t2.setAttribute('text-anchor', 'middle'); t2.setAttribute('font-size', '10');
        t2.setAttribute('fill', '#9ca3af'); t2.setAttribute('font-family', 'sans-serif');
        t2.classList.add('donut-label');
        t2.textContent = 'NT$' + Math.round(total).toLocaleString();
        svg.appendChild(t2);

        // Legend
        legend.innerHTML = '';
        data.forEach(function (item, i) {
            var row = document.createElement('div');
            row.className = 'r04-legend-item';
            row.innerHTML = '<div class="r04-legend-left"><span class="r04-dot" style="background:' + COLORS[i % COLORS.length] + '"></span><span>' + item.name + '</span></div><span>' + item.pct + '%</span>';
            legend.appendChild(row);
        });
    }

    function showDonutEmpty() {
        var legend = document.getElementById('donut_legend');
        if (legend) legend.innerHTML = '<div style="font-size:12px;color:#9ca3af;text-align:center;padding:8px 0;">暫無資料</div>';
    }

    // ══════════════════════════════
    // BAR CHART
    // ══════════════════════════════
    function drawBar() {
        var el = document.getElementById('bar_json');
        if (!el) return;

        var raw = (el.innerText || el.textContent || '').trim();
        if (!raw || raw === '') return;

        var parsed;
        try { parsed = JSON.parse(raw); } catch (e) { return; }

        var needScroll = parsed.scroll === true;
        var data = parsed.data;
        if (!data || !data.length) return;

        var svg = document.getElementById('bar_svg');
        var wrap = document.getElementById('bar_scroll_wrap');
        if (!svg || !wrap) return;

        var colW = 44, gap = 30, padL = 44, padR = 20, padT = 10, padB = 42, chartH = 160;
        var totalH = chartH + padT + padB;
        var n = data.length;
        var unitW = colW + gap;
        var totalW = padL + n * unitW + padR;

        var containerW = wrap.clientWidth || 400;
        if (!needScroll && totalW < containerW) {
            unitW = Math.floor((containerW - padL - padR) / n);
            totalW = containerW;
            colW = Math.min(44, unitW - 10);
        }

        svg.setAttribute('viewBox', '0 0 ' + totalW + ' ' + totalH);
        svg.setAttribute('width', totalW + 'px');
        svg.setAttribute('height', totalH + 'px');
        svg.style.minWidth = totalW + 'px';

        var maxMoney = 0;
        data.forEach(function (d) { if (d.money > maxMoney) maxMoney = d.money; });
        if (maxMoney === 0) maxMoney = 1;

        // ── Tính nice max cho trục Y (làm tròn lên đẹp) ──
        function niceMax(val) {
            var exp = Math.floor(Math.log10(val));
            var base = Math.pow(10, exp);
            var ratio = val / base;
            var nice;
            if (ratio <= 1) nice = 1;
            else if (ratio <= 2) nice = 2;
            else if (ratio <= 2.5) nice = 2.5;
            else if (ratio <= 5) nice = 5;
            else nice = 10;
            return nice * base;
        }

        var yMax = niceMax(maxMoney * 1.05); // thêm 15% headroom || tickStep * yTicks;
        var yTicks = 4; // số vạch ngang
        var tickStep = yMax / yTicks; // có thể thay đổi thành 100000 là 100k nếu muôn dùng cố định

        svg.innerHTML = '';

        // Trục Y
        svg.appendChild(svgEl('line', { x1: padL, y1: padT, x2: padL, y2: padT + chartH, stroke: '#e5e7eb', 'stroke-width': '1' }));
        // Trục X
        svg.appendChild(svgEl('line', { x1: padL, y1: padT + chartH, x2: totalW - padR, y2: padT + chartH, stroke: '#e5e7eb', 'stroke-width': '1' }));

        // ── Gridlines + Y labels ──
        for (var t = 1; t <= yTicks; t++) {
            var tickVal = tickStep * t;
            var y = padT + chartH - (tickVal / yMax) * chartH;

            // Gridline ngang
            svg.appendChild(svgEl('line', {
                x1: padL, y1: y, x2: totalW - padR, y2: y,
                stroke: '#f3f4f6', 'stroke-width': '0.8', 'stroke-dasharray': '4 3'
            }));

            // Label trục Y
            var yLbl = document.createElementNS(NS, 'text');
            yLbl.setAttribute('x', padL - 6);
            yLbl.setAttribute('y', y + 4);
            yLbl.setAttribute('text-anchor', 'end');
            yLbl.setAttribute('font-size', '9');
            yLbl.setAttribute('fill', '#9ca3af');
            yLbl.setAttribute('font-family', 'sans-serif');
            yLbl.textContent = formatMoney(tickVal);
            svg.appendChild(yLbl);
        }

        // ── Cột + label — scale theo yMax thay vì maxMoney ──
        data.forEach(function (item, i) {
            var isLast = (i === n - 1);
            var color = isLast ? LAST_COLOR : BAR_COLORS[i % BAR_COLORS.length];
            var colH = Math.max(4, Math.round((item.money / yMax) * chartH)); // ← dùng yMax
            var cx = padL + i * unitW + unitW / 2;
            var x = cx - colW / 2;
            var y = padT + chartH - colH;

            svg.appendChild(svgEl('rect', { x: x, y: y, width: colW, height: colH, rx: '4', fill: color }));

            // Label tháng/type
            var txt = document.createElementNS(NS, 'text');
            txt.setAttribute('x', cx); txt.setAttribute('y', padT + chartH + 18);
            txt.setAttribute('text-anchor', 'middle'); txt.setAttribute('font-size', '11');
            txt.setAttribute('fill', '#6b7280'); txt.setAttribute('font-family', 'sans-serif');
            txt.textContent = item.label;
            svg.appendChild(txt);

            // Giá trị trên đầu cột
            if (colH > 20) {
                var vt = document.createElementNS(NS, 'text');
                vt.setAttribute('x', cx); vt.setAttribute('y', y - 4);
                vt.setAttribute('text-anchor', 'middle'); vt.setAttribute('font-size', '9');
                vt.setAttribute('fill', '#6b7280'); vt.setAttribute('font-family', 'sans-serif');
                vt.textContent = formatMoney(item.money);
                svg.appendChild(vt);
            }
        });
    }

    function formatMoney(val) {
        if (val >= 1000000) return (val / 1000000).toFixed(1) + 'M';

        // dùng cái này nếu muốn n hiện 0.0K
        //if (val >= 1000) return (val / 1000).toFixed(1) + 'K';
        //return val.toString();

        // dùng cái này nếu muốn hiện 0,000
        return val.toLocaleString(); // → 6,400
    }

    // ── Chạy cả 2 sau khi DOM ready ──
    function init() {
        drawDonut();
        drawBar();
    }

    if (document.readyState === 'loading') {
        document.addEventListener('DOMContentLoaded', init);
    } else {
        init();
    }

})();
</script>


<!-- Handle date picker -->
<script>
(function () {
    var dd1 = document.getElementById('dd_MonthFrom');
    var dd2 = document.getElementById('dd_MonthTo');
    var ddType = document.getElementById('dd_ExType');
    if (!dd1 || !dd2) return;

    // Lưu toàn bộ option gốc của dd2
    var allOptions = [];
    for (var i = 0; i < dd2.options.length; i++) {
        allOptions.push({ value: dd2.options[i].value, text: dd2.options[i].text });
    }

    var serverVal2 = dd2.value; // lưu trước khi rebuild

    function ymToInt(ym) {
        if (!ym) return 0;
        var p = ym.split('-');
        return parseInt(p[0]) * 100 + parseInt(p[1]);
    }

    function updateDd2(restoreValue) {
        var val1 = dd1.value;
        if (!val1) {
            dd2.disabled = true;
            //dd2.innerHTML = '<option value="">結束月份</option>';
            dd2.innerHTML = '<option value="">年/月</option>';

            return;
        }
        dd2.disabled = false;
        var int1 = ymToInt(val1);
        dd2.innerHTML = '';
        allOptions.forEach(function (opt) {
            if (!opt.value || ymToInt(opt.value) > int1) {
                var el = document.createElement('option');
                el.value = opt.value;
                el.text = opt.text;
                dd2.appendChild(el);
            }
        });
        dd2.value = (restoreValue && ymToInt(restoreValue) > int1) ? restoreValue : '';
    }

    // Hàm redirect với toàn bộ giá trị hiện tại
    function applyFilter() {
        var extype = ddType ? ddType.value : '';
        var mf = dd1.value;
        var mt = dd2.value;

        // Nếu mf rỗng → xóa mt khỏi URL luôn
        if (!mf) mt = '';

        var qs = '?extype=' + encodeURIComponent(extype)
            + '&mf=' + encodeURIComponent(mf)
            + '&mt=' + encodeURIComponent(mt);

        window.location.href = window.location.pathname + qs;
    }

    // dd1 thay đổi → rebuild dd2 rồi redirect
    dd1.addEventListener('change', function () {
        updateDd2(''); // reset dd2 khi đổi dd1
        applyFilter();
    });

    // dd2 thay đổi → redirect với giá trị hiện tại
    dd2.addEventListener('change', function () {
        applyFilter();
    });

    // ddType thay đổi → redirect giữ nguyên mf/mt
    if (ddType) {
        ddType.addEventListener('change', function () {
            applyFilter();
        });
    }

    // Load trang lần đầu → chỉ rebuild dd2, không redirect
    updateDd2(serverVal2);

})();
</script>
