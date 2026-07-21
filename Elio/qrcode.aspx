<%@ Page Language="C#" AutoEventWireup="true" CodeFile="qrcode.aspx.cs" Inherits="qrcode" %>

<%@ Register Src="~/WUC_Style.ascx" TagPrefix="uc1" TagName="WUC_Style" %>
<%@ Register Src="~/WUC_BottomJs.ascx" TagPrefix="uc1" TagName="WUC_BottomJs" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title>奧林巴斯</title>
    <uc1:WUC_Style runat="server" ID="WUC_Style" />

    <!-- multi language -->
    <script src="https://unpkg.com/jquery@3.6.0/dist/jquery.min.js"></script>
    <script src="https://unpkg.com/i18next@21.6.14/i18next.min.js"></script>
    <script src="https://unpkg.com/jquery-i18next@1.2.1/dist/umd/jquery-i18next.min.js"></script>
    <script src="https://unpkg.com/i18next-http-backend@1.4.5/i18nextHttpBackend.min.js"></script>
    <!-- /multi language -->

    <!-- QRCode.js (client-side) -->
    <script src="https://cdn.jsdelivr.net/npm/qrcodejs/qrcode.min.js"></script>

    <%--<style>
        .qr-wrap { max-width: 420px; }
        .qr-box { min-height: 220px; display:flex; align-items:center; justify-content:center; background:#fafafa; border:1px dashed #ddd; border-radius:.5rem; }
        .mono { font-family: ui-monospace, SFMono-Regular, Menlo, Consolas, "Liberation Mono", monospace; }
    </style>--%>

    <style>
        :root {
            --brand: #4e7cf0;
            --bg: #f6f5f4;
            --card: #ffffff;
            --border: #e6e6e6;
            --text: #2b2b2b;
        }

        .qr-wrap {
            max-width: 800px;
            margin: 12px auto;
            padding: 16px;
            background: var(--bg);
            border: 1px solid var(--border);
            border-radius: 14px;
        }

        .qr-mode {
            display: flex;
            gap: 18px;
            align-items: center;
            margin-bottom: 12px;
        }

            .qr-mode input[type="radio"] {
                accent-color: var(--brand);
            }

        .qr-card {
            background: var(--card);
            border: 1px solid var(--border);
            border-radius: 14px;
            padding: 16px;
            box-shadow: 0 6px 20px rgba(0,0,0,.06);
        }

        .qr-controls {
            display: flex;
            flex-wrap: wrap;
            gap: 12px;
            align-items: center;
            margin-bottom: 12px;
        }

        .qr-size {
            min-width: 96px;
            padding: 8px 10px;
            border: 1px solid var(--border);
            border-radius: 10px;
            background: #fff;
        }

        .btn {
            padding: 9px 14px;
            border-radius: 10px;
            border: 1px solid var(--border);
            background: #fff;
            cursor: pointer;
            transition: transform .15s ease, box-shadow .15s ease, background .15s ease;
        }

            .btn:hover {
                transform: translateY(-1px);
                box-shadow: 0 8px 22px rgba(0,0,0,.08);
            }

        .btn-primary {
            background: var(--brand);
            color: #fff;
            border-color: var(--brand);
        }

        .btn-outline {
            background: #fff;
        }

        .qr-img {
            display: block;
            max-width: 100%;
            height: auto;
            border: 1px dashed #d8d8d8;
            padding: 8px;
            border-radius: 12px;
            background-image: linear-gradient(45deg,#fafafa 25%,transparent 25%), linear-gradient(-45deg,#fafafa 25%,transparent 25%), linear-gradient(45deg,transparent 75%,#fafafa 75%), linear-gradient(-45deg,transparent 75%,#fafafa 75%);
            background-size: 20px 20px;
            background-position: 0 0,0 10px,10px -10px,-10px 0;
        }

        .qr-url {
            width: 100%;
            padding: 10px 12px;
            border: 1px solid var(--border);
            border-radius: 10px;
            background: #fcfcfc;
            font-family: ui-monospace, SFMono-Regular, Menlo, Consolas, "Liberation Mono", monospace;
        }

        .qr-actions {
            display: flex;
            gap: 8px;
            align-items: center;
            margin-top: 8px;
        }

        /* Responsive */
        @media (min-width: 700px) {
            .qr-grid {
                display: grid;
                grid-template-columns: 260px 1fr;
                gap: 16px;
                align-items: start;
            }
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

                                <!-- QR via backend handler -->

                                <!-- Radio chọn chế độ -->
                                <div class="qr-wrap">
                                    <!-- Radio chọn chế độ -->
                                    <div class="qr-mode">
                                        <%--<label style="cursor: pointer">
                                            <input type="radio" name="qrMode" value="A" checked>
                                            A – Register </label>--%>

                                        <label style="cursor: pointer">
                                            <input type="radio" name="qrMode" value="A" checked>
                                            A – Driver Register
                                        </label>
                                        <label style="cursor: pointer">
                                            <input type="radio" name="qrMode" value="B">
                                            B – Delivery </label>
                                        <label style="cursor: pointer">
                                            <input type="radio" name="qrMode" value="C">
                                            C - Booking </label>
                                    </div>

                                    <!-- Panel A -->
                                    <div id="panelA" class="qr-card" style="display: none; margin-top: 12px;">
                                        <div class="qr-controls">
                                            <label>Size:</label>
                                            <select id="qrSizeA" class="qr-size">
                                                <option>160</option>
                                                <option selected>240</option>
                                                <option>320</option>
                                                <%--<option>400</option>--%>
                                            </select>

                                            <!-- Panel A -->
                                            <button type="button" id="btnDownloadA" class="btn btn-outline-primary" disabled>
                                                Download PNG
                                            </button>

                                        </div>

                                        <div class="qr-grid">
                                            <img id="qrImgA" alt="QR A" class="qr-img">
                                            <div>
                                                <input id="qrUrlA" type="text" readonly class="qr-url">
                                                <div class="qr-actions">
                                                    <button id="btnCopyA" type="button" class="btn btn-outline">Copy URL</button>
                                                </div>
                                            </div>
                                        </div>
                                    </div>

                                    <!-- Panel B -->
                                    <div id="panelB" class="qr-card" style="display: none; margin-top: 12px;">
                                        <div class="qr-controls">
                                            <label>Size:</label>
                                            <select id="qrSizeB" class="qr-size">
                                                <option>160</option>
                                                <option selected>240</option>
                                                <option>320</option>
                                                <%--<option>400</option>--%>
                                            </select>

                                            <!-- Panel B -->
                                            <button type="button" id="btnDownloadB" class="btn btn-outline-primary" disabled>
                                                Download PNG
                                            </button>

                                        </div>

                                        <div class="qr-grid">
                                            <img id="qrImgB" alt="QR B" class="qr-img">
                                            <div>
                                                <input id="qrUrlB" type="text" readonly class="qr-url">
                                                <div class="qr-actions">
                                                    <button id="btnCopyB" type="button" class="btn btn-outline">Copy URL</button>
                                                </div>

                                                <%--<input id="qrUrlB_add" type="text" readonly class="qr-url">--%>
                                            </div>
                                        </div>
                                    </div>

                                    <!-- Panel C -->
                                    <div id="panelC" class="qr-card" style="display: none; margin-top: 12px;">
                                        <div class="qr-controls">
                                            <label>Size:</label>
                                            <select id="qrSizeC" class="qr-size">
                                                <option>160</option>
                                                <option selected>240</option>
                                                <option>320</option>
                                                <%--<option>400</option>--%>
                                            </select>

                                            <!-- Panel C -->
                                            <button type="button" id="btnDownloadC" class="btn btn-outline-primary" disabled>
                                                Download PNG
                                            </button>

                                        </div>

                                        <div class="qr-grid">
                                            <img id="qrImgC" alt="QR C" class="qr-img">
                                            <div>
                                                <input id="qrUrlC" type="text" readonly class="qr-url">
                                                <div class="qr-actions">
                                                    <button id="btnCopyC" type="button" class="btn btn-outline">Copy URL</button>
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
    </form>






    <%--script get correct url--%>
    <script>
        function getAppBasePath() {
            const path = window.location.pathname;
            // /bpm/Booking_detail.aspx → /bpm/
            return path.substring(0, path.lastIndexOf("/") + 1);
        }

    </script>


    <%--QRcode Đăng ký - Đặt lịch --%>
    <%
     //var baseA = System.Configuration.ConfigurationManager.AppSettings["TargetAOpen"] ?? "https://www.google.com/";
     var baseA = "http://localhost:64658/";

     if (!baseA.EndsWith("/")) baseA += "/";
     var registerUrl = new Uri(new Uri(baseA), "register.aspx").ToString();
     var jsRegisterUrl = new System.Web.Script.Serialization.JavaScriptSerializer().Serialize(registerUrl);
    %>
    <script type="text/javascript">
             // ==== ENDPOINTS ====
            //const QR_GO_URL = '<%= ResolveUrl("qrgo.ashx") %>';
            //const QR_PNG_URL = '<%= ResolveUrl("qrcode.ashx") %>';

            const QR_GO_URL = window.location.origin + getAppBasePath() + "qrgo.ashx";
            const QR_PNG_URL = window.location.origin + getAppBasePath() + "qrcode.ashx";

            // ==== TARGET A (open mode) từ web.config ====
            // URL: https://www.google.com/bpm/login
            const currentPath = window.location.pathname; // "/bpm/login"
            const basePath = currentPath.substring(0, currentPath.lastIndexOf('/')); // "/bpm"
            const TARGET_A_OPEN = window.location.origin + basePath;
            // Kết quả: "https://www.google.com/bpm"
            //const TARGET_A_OPEN = window.location.origin;
            console.log("Base URL:", TARGET_A_OPEN);

             // ==== TARGET B cố định (đặt lịch) ====
            //const lastBUrl = '<%= ResolveUrl("~/MeetingRes_add.aspx") %>'; // thay nếu bạn muốn domain public
             function joinUrl(base, path) {
                 return base.replace(/\/+$/, '') + '/' + path.replace(/^\/+/, '');
            }

            // Get account from backend
            var accountName = '<%= af_Account %>';
            console.log("Account is: " + accountName);

             // TARGET_A_OPEN đã có ở trên (đọc từ web.config)
            //const lastBUrl = joinUrl(TARGET_A_OPEN, 'MeetingRes_detail.aspx');
            const lastAUrl = joinUrl(TARGET_A_OPEN, 'DS_mode.aspx?mode=newdata'); // tài xế đăng ký
            const lastBUrl = joinUrl(TARGET_A_OPEN, 'DS_mode.aspx');
            const lastCUrl = joinUrl(TARGET_A_OPEN, 'Booking_detail.aspx?account=' + accountName); // add account to query

             // ==== STATE ====
             //let lastAUrl = null; // URL đang hiển thị của panel A (token hoặc open)
             //const lastBUrl = joinUrl(TARGET_A_OPEN, 'MeetingRes_add.aspx');
             // 👉 URL ĐÍCH CỐ ĐỊNH CHO A:
             const REGISTER_URL = <%= jsRegisterUrl %>; // ví dụ: https://www.google.com/register.aspx

             // ==== HELPERS ====
             function renderQr(imgId, urlPayload, size) {
                 const qs = new URLSearchParams({ t: urlPayload, s: String(size), _: Date.now() });
                 document.getElementById(imgId).src = `${QR_PNG_URL}?${qs.toString()}`;
             }

             async function mintOneTimeUrl(params = {}) {
                 const body = new URLSearchParams({ action: 'mint' });
                 if (params.ttl) body.set('ttl', String(params.ttl));
                 if (params.uses) body.set('uses', String(params.uses));
                 if (params.target) body.set('target', params.target);

                 const res = await fetch(`${QR_GO_URL}?action=mint`, {
                     method: 'POST',
                     headers: { 'Content-Type': 'application/x-www-form-urlencoded' },
                     body: body.toString(),
                     cache: 'no-store'
                 });
                 if (!res.ok) throw new Error('Mint failed');
                 return await res.json(); // { url, token, ... }
             }

             function copyInput(inpId) {
                 const el = document.getElementById(inpId);
                 el.select(); el.setSelectionRange(0, 99999);
                 document.execCommand('copy');
             }

             async function downloadPng(currentUrl, size, filenamePrefix = 'qr') {
                 const qs = new URLSearchParams({ t: currentUrl, s: String(size), _: Date.now() });
                 const url = `${QR_PNG_URL}?${qs.toString()}`;
                 const resp = await fetch(url, { cache: 'no-store' });
                 if (!resp.ok) { alert('Không tải được ảnh QR'); return; }
                 const blob = await resp.blob();
                 const a = document.createElement('a');
                 a.href = URL.createObjectURL(blob);
                 a.download = `${filenamePrefix}_${size}px.png`;
                 document.body.appendChild(a);
                 a.click();
                 setTimeout(() => { URL.revokeObjectURL(a.href); a.remove(); }, 0);
             }

             // ==== PANELS ====
             function togglePanels(mode) {
                 const a = document.getElementById('panelA');
                 const b = document.getElementById('panelB');
                 const c = document.getElementById('panelC');

                 if (mode === 'A') {
                     a.style.display = '';
                     b.style.display = 'none';
                     c.style.display = 'none';

                     const sizeA = document.getElementById('qrSizeA').value;
                     document.getElementById('qrUrlA').value = lastAUrl;

                     // thêm fill ra qrUrlB_add
                     //document.getElementById('qrUrlB_add').value = lastBUrl +"?mode=newdata";


                     renderQr('qrImgA', lastAUrl, sizeA);
                     const btnA = document.getElementById('btnDownloadA');
                     if (btnA) btnA.disabled = false;

                 } else if (mode === 'B') {
                     a.style.display = 'none';
                     b.style.display = '';
                     c.style.display = 'none';
                     // render ngay B với kích thước hiện tại & enable download
                     const sizeB = document.getElementById('qrSizeB').value;
                     document.getElementById('qrUrlB').value = lastBUrl;

                     // thêm fill ra qrUrlB_add
                     //document.getElementById('qrUrlB_add').value = lastBUrl +"?mode=newdata";


                     renderQr('qrImgB', lastBUrl, sizeB);
                     const btnB = document.getElementById('btnDownloadB');
                     if (btnB) btnB.disabled = false;
                 }
                 else if (mode === 'C') {
                     a.style.display = 'none';
                     b.style.display = 'none';
                     c.style.display = '';
                     // render ngay B với kích thước hiện tại & enable download
                     const sizeC = document.getElementById('qrSizeC').value;
                     document.getElementById('qrUrlC').value = lastCUrl;
                     renderQr('qrImgC', lastCUrl, sizeC);
                     const btnC = document.getElementById('btnDownloadC');
                     if (btnC) btnC.disabled = false;
                 }
             }

             // ==== WIRE EVENTS ====
             document.addEventListener('DOMContentLoaded', function () {
                 // radio A/B
                 togglePanels('A');
                 document.querySelectorAll('input[name="qrMode"]').forEach(r => {
                     r.addEventListener('change', e => togglePanels(e.target.value));
                 });

                 // === Panel A ===
                 //document.getElementById('btnMintA').addEventListener('click', async () => {
                 //    try {
                 //        const sizeA = document.getElementById('qrSizeA').value;
                 //        const open = document.getElementById('chkOpenA').checked;

                 //        if (open) {
                 //            // OPEN: dùng TARGET_A_OPEN vô hạn
                 //            //lastAUrl = TARGET_A_OPEN;
                 //            lastAUrl = REGISTER_URL;
                 //            document.getElementById('qrUrlA').value = lastAUrl;
                 //            renderQr('qrImgA', lastAUrl, sizeA);
                 //            const btnA = document.getElementById('btnDownloadA');
                 //            if (btnA) btnA.disabled = false;
                 //            return;
                 //        }

                 //        // CHECKED MODE: mint token (tuỳ đặt ttl/uses)
                 //        //const { url } = await mintOneTimeUrl({ /* ttl:600, uses:1 */ });
                 //        const { url } = await mintOneTimeUrl({ target: REGISTER_URL /*, ttl:600*/ /*, uses:2*/ });

                 //        lastAUrl = url;
                 //        document.getElementById('qrUrlA').value = url;
                 //        renderQr('qrImgA', url, sizeA);
                 //        const btnA = document.getElementById('btnDownloadA');
                 //        if (btnA) btnA.disabled = false;
                 //    } catch (err) {
                 //        alert('Tạo mã thất bại: ' + err.message);
                 //    }
                 //});

                 //document.getElementById('qrSizeA').addEventListener('change', () => {
                 //    if (lastAUrl) renderQr('qrImgA', lastAUrl, document.getElementById('qrSizeA').value);
                 //});

                 //document.getElementById('btnCopyA').addEventListener('click', () => copyInput('qrUrlA'));
                 //document.getElementById('btnDownloadA')?.addEventListener('click', async () => {
                 //    if (!lastAUrl) return;
                 //    await downloadPng(lastAUrl, document.getElementById('qrSizeA').value, 'qrA');
                 //});

                 // === Panel A ===
                 document.getElementById('qrSizeA').addEventListener('change', () => {
                     renderQr('qrImgA', lastAUrl, document.getElementById('qrSizeA').value);
                 });
                 document.getElementById('btnCopyA').addEventListener('click', () => copyInput('qrUrlA'));
                 document.getElementById('btnDownloadA')?.addEventListener('click', async () => {
                     await downloadPng(lastAUrl, document.getElementById('qrSizeA').value, 'qrA');
                 });

                 // === Panel B ===
                 document.getElementById('qrSizeB').addEventListener('change', () => {
                     renderQr('qrImgB', lastBUrl, document.getElementById('qrSizeB').value);
                 });
                 document.getElementById('btnCopyB').addEventListener('click', () => copyInput('qrUrlB'));
                 document.getElementById('btnDownloadB')?.addEventListener('click', async () => {
                     await downloadPng(lastBUrl, document.getElementById('qrSizeB').value, 'qrB');
                 });

                 // === Panel C ===
                 document.getElementById('qrSizeC').addEventListener('change', () => {
                     renderQr('qrImgC', lastCUrl, document.getElementById('qrSizeC').value);
                 });
                 document.getElementById('btnCopyC').addEventListener('click', () => copyInput('qrUrlC'));
                 document.getElementById('btnDownloadC')?.addEventListener('click', async () => {
                     await downloadPng(lastCUrl, document.getElementById('qrSizeC').value, 'qrC');
                 });
             });
    </script>


</body>
</html>

<uc1:WUC_BottomJs runat="server" ID="WUC_BottomJs" />
