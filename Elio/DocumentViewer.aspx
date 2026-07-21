<%@ Page Language="C#" AutoEventWireup="true" CodeFile="DocumentViewer.aspx.cs" Inherits="DocumentViewer" %>

<%@ Register Src="~/WUC_Style.ascx" TagPrefix="uc1" TagName="WUC_Style" %>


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

    <!-- Css button -->
    <style>
        /* Base button */
        .btn {
            display: inline-flex;
            align-items: center;
            justify-content: center;
            padding: 8px 16px;
            font-weight: 700;
            font-size: 16px;
            line-height: 1;
            border-radius: 10px;
            border: 2px solid transparent;
            cursor: pointer;
            color: #1a1a1a;
            transition: background-color .15s ease, border-color .15s ease, transform .05s ease;
            user-select: none;
        }

        /* 取消 (xanh) */
        .btn-blue {
            background: #8fc0ff; /* xanh pastel */
            border-color: #5ea2ff; /* viền xanh đậm hơn */
        }

            .btn-blue:hover {
                background: #7bb4ff;
            }

            .btn-blue:active {
                transform: translateY(1px);
            }

        /* 上傳 (đỏ hồng) */
        .btn-red {
            background: #ef9a9a; /* đỏ hồng pastel */
            border-color: #d96b6b; /* viền đỏ đậm hơn */
        }

            .btn-red:hover {
                background: #e98989;
            }

            .btn-red:active {
                transform: translateY(1px);
            }

        /* Trạng thái disabled (nếu cần) */
        .btn:disabled {
            opacity: .6;
            cursor: not-allowed;
            transform: none;
        }
    </style>


</head>
<body>
<form id="form1" runat="server">
    <div class="container-fluid p-3">

        <!-- row File code -->
        <div class="mb-2">
            <span data-i18n="filecode">文件代碼</span>:
            <asp:Label ID="lblFileID" runat="server" CssClass="text-primary fw-bold" />

            <!-- 按鈕區 || Button download -->
            <div style="float:right">

                <button type="button" class="btn btn-blue js-download" > <i class="fas fa-download"></i> <span data-i18n="download"></span> </button>

            </div>
        </div>

        <!-- row File name -->
        <div class="mb-2">
            <span data-i18n="filename">文件名稱</span>:
            <asp:Label ID="lbFileName" runat="server" CssClass="text-primary fw-bold" />
        </div>

        <!-- Preview area -->
        <div id="previewContainer" class="border rounded"
             style="width:80%; background:#f8f9fa; min-height:200px;">
            <span class="text-muted" id="content" runat="server">尚未選擇檔案</span>
        </div>

    </div>
</form>

    <!-- library format word -->
    <script src="https://cdn.jsdelivr.net/npm/jszip@3.10.1/dist/jszip.min.js"></script>
    <script src="https://cdn.jsdelivr.net/npm/docx-preview@0.3.7/dist/docx-preview.min.js"></script>

    <!-- library format excel -->
    <script src="https://unpkg.com/xlsx@0.18.5/dist/xlsx.full.min.js"></script>

    <!-- library format pdf -->
    <script src="https://cdnjs.cloudflare.com/ajax/libs/pdf.js/3.11.174/pdf.min.js"></script>
    <script>
        pdfjsLib.GlobalWorkerOptions.workerSrc =
            "https://cdnjs.cloudflare.com/ajax/libs/pdf.js/3.11.174/pdf.worker.min.js";
    </script>


</body>
</html>

<!-- 權限管理 || Language -->
<script>

    // 多語 - language 
    function getCookie(name) {
        var match = document.cookie.match(new RegExp('(^| )' + name + '=([^;]+)'));
        if (match) return match[2];
        return null;
    }

    var savedLang = getCookie("lang") || "en";

    i18next
        .use(i18nextHttpBackend)
        .init({
            lng: savedLang,
            debug: true,
            fallbackLng: 'en',
            backend: {
                loadPath: 'locales/{{lng}}/DocumentUpload_detail.json'
            }
        }, function () {
            jqueryI18next.init(i18next, $);
            updateContent();
        });

    function updateContent() {
        $('[data-i18n]').localize();
        $('#btnDownload').val(i18next.t('download'));

    }
</script>


<!-- 核心：從DB載入並預覽檔案 || Show review file -->
<script>
    (function () {
        const wrap = document.getElementById('previewContainer');

        // ── Helper ──────────────────────────────────────────
        function resetPreview(msg) {
            wrap.innerHTML = '<span class="text-muted">' + (msg || '尚未選擇檔案') + '</span>';
        }

        function base64ToUint8Array(base64) {
            const binary = atob(base64);
            const bytes = new Uint8Array(binary.length);
            for (let i = 0; i < binary.length; i++) bytes[i] = binary.charCodeAt(i);
            return bytes;
        }

        // ── Render PDF ───────────────────────────────────────
        async function showPdf(data) {
            const pagesBox = document.createElement('div');
            pagesBox.className = 'pdf-pages';
            //pagesBox.style.cssText = 'height:100%;overflow:auto;padding:8px 12px;';
            pagesBox.style.cssText = 'height:auto;padding:8px 12px;';
            wrap.innerHTML = '';
            wrap.appendChild(pagesBox);

            const pdf = await pdfjsLib.getDocument({ data }).promise;
            const containerWidth = () => wrap.clientWidth - 24;

            async function renderAll(pdfDoc, box) {
                box.innerHTML = '';
                for (let p = 1; p <= pdfDoc.numPages; p++) {
                    const page = await pdfDoc.getPage(p);
                    const vp0 = page.getViewport({ scale: 1 });
                    const vp = page.getViewport({ scale: containerWidth() / vp0.width });
                    const canvas = document.createElement('canvas');
                    canvas.width = Math.floor(vp.width);
                    canvas.height = Math.floor(vp.height);
                    canvas.style.cssText = 'display:block;margin:0 auto 12px;';
                    box.appendChild(canvas);
                    await page.render({ canvasContext: canvas.getContext('2d'), viewport: vp }).promise;
                }
            }

            await renderAll(pdf, pagesBox);

            let raf;
            window.addEventListener('resize', () => {
                cancelAnimationFrame(raf);
                raf = requestAnimationFrame(() => renderAll(pdf, pagesBox));
            }, { passive: true });
        }


        // ── Render DOCX ──────────────────────────────────────
        async function showDocx(arrayBuffer) {
            try {
                if (!window.docx || typeof window.docx.renderAsync !== 'function') {
                    throw new Error('docx-preview chưa được load. Vui lòng kiểm tra script docx-preview.');
                }

                wrap.innerHTML = '';

                const scroller = document.createElement('div');
                scroller.className = 'docx-scroll';
                scroller.style.cssText = [
                    'width:100%',
                    'height:100%',
                    'overflow:auto',
                    'background:#e9ecef',
                    'padding:12px',
                    'box-sizing:border-box'
                ].join(';');

                wrap.appendChild(scroller);

                const blob = new Blob([arrayBuffer], {
                    type: 'application/vnd.openxmlformats-officedocument.wordprocessingml.document'
                });

                await window.docx.renderAsync(blob, scroller, null, {
                    className: 'docx',
                    inWrapper: true,

                    // Giữ kích thước, font, layout của file Word tốt hơn
                    ignoreWidth: false,
                    ignoreHeight: false,
                    ignoreFonts: false,

                    // Hiển thị theo trang
                    breakPages: true,

                    // Render các phần phụ nếu file có
                    renderHeaders: true,
                    renderFooters: true,
                    renderFootnotes: true,
                    renderEndnotes: true,

                    // Hỗ trợ hình ảnh trong file docx
                    useBase64URL: true,

                    experimental: true
                });

            } catch (e) {
                console.error('DOCX preview error:', e);
                resetPreview('無法預覽 DOCX：' + (e && e.message ? e.message : e));
            }
        }


        // ── Render Excel (có tab sheet) ──────────────────────
        function showExcel(arrayBuffer) {
            try {
                const wb = XLSX.read(new Uint8Array(arrayBuffer), { type: 'array' });

                // Container chính
                wrap.innerHTML = '';
                const container = document.createElement('div');
                container.style.cssText = 'display:flex;flex-direction:column;height:100%;width:100%;';
                wrap.appendChild(container);

                // Tab bar
                const tabBar = document.createElement('div');
                tabBar.style.cssText = 'display:flex;gap:4px;padding:6px 8px 0;background:#e9ecef;flex-shrink:0;overflow-x:auto;';
                container.appendChild(tabBar);

                // Vùng hiển thị bảng
                const tableArea = document.createElement('div');
                tableArea.style.cssText = 'flex:1;overflow:auto;padding:8px;background:#fff;';
                container.appendChild(tableArea);

                // Hàm render 1 sheet
                function renderSheet(sheetName) {
                    const ws = wb.Sheets[sheetName];
                    const html = XLSX.utils.sheet_to_html(ws, { header: '', footer: '', id: 'xlsx-table' });
                    tableArea.innerHTML = html;

                    const table = tableArea.querySelector('#xlsx-table');
                    if (table) {
                        table.classList.add('xlsx');
                        table.removeAttribute('width');
                        table.querySelectorAll('col').forEach(c => {
                            c.removeAttribute('width');
                            c.style.width = 'auto';
                        });
                    }

                    // Active tab
                    tabBar.querySelectorAll('.sheet-tab').forEach(t => {
                        t.style.background = t.dataset.sheet === sheetName ? '#fff' : '#dee2e6';
                        t.style.fontWeight = t.dataset.sheet === sheetName ? 'bold' : 'normal';
                    });
                }

                // Tạo tab cho từng sheet
                wb.SheetNames.forEach((name, idx) => {
                    const tab = document.createElement('button');
                    tab.type = 'button';
                    tab.className = 'sheet-tab';
                    tab.dataset.sheet = name;
                    tab.textContent = name;
                    tab.style.cssText = `
                    padding:4px 14px; border:1px solid #adb5bd; border-bottom:none;
                    border-radius:4px 4px 0 0; cursor:pointer; font-size:13px;
                    background:${idx === 0 ? '#fff' : '#dee2e6'};
                    font-weight:${idx === 0 ? 'bold' : 'normal'};
                `;
                    //tab.addEventListener('click', () => renderSheet(name));

                    tab.addEventListener('click', function (e) {
                        e.preventDefault();
                        e.stopPropagation();

                        renderSheet(name);
                    });
                    tabBar.appendChild(tab);
                });

                // Render sheet đầu tiên mặc định
                renderSheet(wb.SheetNames[0]);

            } catch (e) {
                resetPreview('無法預覽 Excel：' + (e && e.message ? e.message : e));
            }
        }

        // ── Main: lấy DocId từ URL → gọi API → render ────────
        function getQueryParam(name) {
            return new URLSearchParams(window.location.search).get(name);
        }

        const docId = getQueryParam('DocId');
        if (!docId) {
            resetPreview('URL thiếu DocId.');
            return;
        }

        // Hiện loading
        //wrap.innerHTML = '<span class="text-muted">載入中... <i class="fas fa-spinner fa-spin"></i></span>';
        wrap.innerHTML = '<span class="text-muted" data-i18n="loading">載入中... <i class="fas fa-spinner fa-spin"></i></span>';

        $.ajax({
            type: 'POST',
            url: 'DocumentViewer.aspx/GetFileForView',
            data: JSON.stringify({ docId: docId }),
            contentType: 'application/json; charset=utf-8',
            dataType: 'json',
            success: async function (response) {
                const result = response.d;
                if (!result || !result.HasPermission) {
                    resetPreview(result?.ErrorMessage || '無法載入檔案');
                    return;
                }

                // Cập nhật title trang || update File name 
                document.title = result.FileName || '文件預覽';

                // Chuyển Base64 → ArrayBuffer
                const uint8 = base64ToUint8Array(result.FileContentBase64);
                const arrayBuffer = uint8.buffer;
                const mime = (result.MimeType || '').toLowerCase();
                const fileName = (result.FileName || '').toLowerCase();

                wrap.innerHTML = ''; // clear loading

                if (mime.includes('pdf') || fileName.endsWith('.pdf')) {
                    await showPdf(uint8);
                } else if (fileName.endsWith('.docx')) {
                    await showDocx(arrayBuffer);
                } else if (fileName.endsWith('.xlsx') || fileName.endsWith('.xls')) {
                    showExcel(arrayBuffer);
                } else if (fileName.endsWith('.doc')) {
                    resetPreview('DOC 格式暫不支援預覽，請下載後開啟。');
                } else {
                    resetPreview('此檔案格式暫不支援預覽。');
                }
            },
            error: function (xhr) {
                console.error('GetFileForView error:', xhr.responseText);
                resetPreview('連接伺服器失敗，請重試。');
            }
        });

    })();
</script>


<%--css for review file--%>
<style>
    #previewContainer table {
        width: 100%;
        border-collapse: collapse;
    }

    #previewContainer th, #previewContainer td {
        border: 1px solid #dee2e6;
        padding: 4px 8px;
    }
</style>

<style>
    /* Kích thước vùng preview */
    #previewContainer {
        width: 140%; /* hoặc 80%, 1200px, v.v. */
        /*height: 160vh;*/ /* đổi 60vh -> 70vh/80vh tùy thích */
        background: #f8f9fa;
        display: flex;
        align-items: center;
        justify-content: center;
        margin: 0 auto;
    }
        /* Bất kỳ phần tử con hiển thị toàn khung */
        #previewContainer iframe,
        #previewContainer .docx-preview,
        #previewContainer .pdf-pages {
            width: 120%;
            height: 100%;
            /*height: auto;*/
        }

        /* Excel preview: ép table full bề ngang */
        /*#previewContainer .xlsx-wrap {
            height: 100%;
            overflow: auto;
        }

        #previewContainer table.xlsx {
            width: 100% !important;
            max-width: 100%;
            table-layout: fixed;*/ /* giúp cột co giãn đều */
            /*border-collapse: collapse;
            margin: 0;
        }

            #previewContainer table.xlsx th,
            #previewContainer table.xlsx td {
                white-space: pre-wrap;
                word-break: break-word;
                border: 1px solid #dee2e6;
                padding: 4px 8px;
            }*/
            /* Gạt bỏ width cột auto-gen */
            /*#previewContainer table.xlsx col {
                width: auto !important;
            }*/

            #previewContainer .excel-preview-box {
    width: 100%;
    height: 100%;
}

#previewContainer .excel-sheet-tabs {
    display: flex;
    gap: 4px;
    padding: 6px 8px 0;
    background: #e9ecef;
    border-bottom: 1px solid #adb5bd;
    overflow-x: auto;
}

#previewContainer .sheet-tab {
    padding: 4px 14px;
    border: 1px solid #adb5bd;
    border-bottom: none;
    border-radius: 4px 4px 0 0;
    background: #dee2e6;
    cursor: pointer;
    font-size: 13px;
    white-space: nowrap;
}

#previewContainer .excel-sheet-body {
    flex: 1;
    min-height: 0;
    overflow: auto;
    padding: 8px;
    background: #fff;
}

#previewContainer table.xlsx {
    width: 100% !important;
    border-collapse: collapse;
    table-layout: fixed;
    margin: 0;
}

#previewContainer table.xlsx th,
#previewContainer table.xlsx td {
    border: 1px solid #dee2e6;
    padding: 4px 8px;
    white-space: pre-wrap;
    word-break: break-word;
}
</style>

<!-- Handle for button download -->
<script>

    function base64ToBlob(base64, mimeType) {
        const byteCharacters = atob(base64);
        const byteNumbers = new Array(byteCharacters.length);
        for (let i = 0; i < byteCharacters.length; i++) {
            byteNumbers[i] = byteCharacters.charCodeAt(i);
        }
        return new Blob([new Uint8Array(byteNumbers)], { type: mimeType });
    }

    function triggerDownload(blob, fileName) {
        const url = window.URL.createObjectURL(blob);
        const a = document.createElement('a');
        a.style.display = 'none';
        a.href = url;
        a.download = fileName;
        document.body.appendChild(a);
        a.click();
        window.URL.revokeObjectURL(url);
        a.remove();
    }

    document.addEventListener('click', function (e) {
        const clickedElement = e.target;

        const docid = document.getElementById("<%=lblFileID.ClientID%>").innerText.trim();

        const downloadButton = clickedElement.closest('.js-download');
        if (downloadButton) {
            e.preventDefault();
            if (!docid) return;

            // icon spinner cho item
            downloadButton.innerHTML = '<i class="fas fa-spinner fa-spin"></i>';

            $.ajax({
                type: "POST",
                url: "Manual_list.aspx/CheckPermission",
                data: JSON.stringify({ docId: docid, action: 'download' }),
                contentType: "application/json; charset=utf-8",
                dataType: "json"
            }).done(function (response) {
                if (!response?.d) {
                    //alert('無權限！You dont have permissions on this file!');
                    alert(i18next.t("alert.notallow"));
                    return;
                }

                $.ajax({
                    type: "POST",
                    url: "Manual_list.aspx/GetFileForDownload",
                    data: JSON.stringify({ docId: docid }),
                    contentType: "application/json; charset=utf-8",
                    dataType: "json"
                }).done(function (res2) {
                    const result = res2?.d;
                    if (result?.HasPermission) {
                        const finalName = result.FileName || ('file_' + docid);
                        const blob = base64ToBlob(result.FileContentBase64, result.MimeType);
                        triggerDownload(blob, finalName);
                    } else {
                        alert(result?.ErrorMessage || 'Dont have permission or an error.');
                    }
                }).fail(function (xhr) {
                    console.error('GetFileForDownload error:', xhr.responseText);
                    alert('Error to connect server when download file.');
                }).always(function () {
                    $this.prop('disabled', false).html(oldHtml);
                });

            }).fail(function (xhr) {
                console.error("Error AJAX (CheckPermission):", xhr.responseText);
                alert('Error when check permissions.');
            }).always(function () {
                // trả icon của link danh sách
                downloadButton.innerHTML = '<i class="fas fa-download"></i>';
            });

            return;
        }
    });

</script>
