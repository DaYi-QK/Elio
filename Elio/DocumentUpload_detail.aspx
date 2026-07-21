<%@ Page Language="C#" AutoEventWireup="true" CodeFile="DocumentUpload_detail.aspx.cs" Inherits="DocumentUpload_detail" %>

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

    <!-- fontawesome library -->
    <script src="https://kit.fontawesome.com/9a5346670e.js" crossorigin="anonymous"></script>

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


    <!-- Css modal alert -->
    <style>
        .modal-overlay {
            position: fixed;
            inset: 0;
            background: rgba(0, 0, 0, 0.45);
            z-index: 9999;
            display: flex;
            align-items: center;
            justify-content: center;
        }

        .modal-content {
            width: 400px;
            max-width: calc(100% - 32px);
            background: #fff;
            border-radius: 8px;
            padding: 24px;
            box-shadow: 0 8px 24px rgba(0, 0, 0, 0.2);
        }

            .modal-content h3 {
                margin: 0 0 12px;
                font-size: 20px;
            }

            .modal-content p {
                margin: 0 0 24px;
            }

        .modal-actions {
            display: flex;
            justify-content: flex-end;
            gap: 12px;
        }
    </style>


</head>
<body>
<form id="form1" runat="server"  enctype="multipart/form-data">
    <div class="container-fluid h-100 d-flex flex-column p-0">
        <article class="wrapper">
            <div class="wrap-right">
                <div class="card cards card-inner">
                    <div class="card-body p-0">
                        <div class="container-fluid h-100 d-flex flex-column p-0">

                            <!-- 功能執行區 Start -->
                            <div class="row mb-3 gy-3">

                                <!-- Mã file || File Code -->
                                <div class="col-12 d-flex align-items-center">
                                    <label class="col-form-label mb-0 me-2 fw-normal nowrap">
                                        <i class="fa fa-asterisk text-danger" aria-hidden="true"></i>
                                        <span data-i18n="filecode">File code</span>：
                                    </label>

                                    <asp:Label ID="lblFileID" runat="server" CssClass="text-primary fw-bold" Text="Hello World"></asp:Label>

                                </div>


                                <!-- 第一行 狀態選單 | Type file -->
                                <div class="col-12 d-flex align-items-center">
                                    <label class="col-form-label mb-0 me-2 fw-normal nowrap">
                                        <i class="fa fa-asterisk text-danger" aria-hidden="true"></i>
                                        <span data-i18n="typename">分類名稱</span>：
                                    </label>

                                    <asp:DropDownList ID="ddlMenuChildren" runat="server"
                                        ClientIDMode="Static" CssClass="form-select" style="width: 240px;">
                                    </asp:DropDownList>


                                    <!-- 按鈕區 || Button cancel & upload -->
                                    <div class="ms-auto">

                                        <asp:Button ID="btnCancel"
                                            runat="server"
                                            Text="取消"
                                            CssClass="btn btn-red me-2"
                                            OnClick="btnCancel_Click"
                                            CausesValidation="false" />

                                        <asp:Button ID="btnUpload" runat="server" CssClass="btn btn-blue" Text="上傳"
                                                OnClick="btnUpload_Click" />

                                    </div>
                                </div>

                                <!-- 第二行：選擇檔案 | Button upload -->
                                <div class="col-12 d-flex align-items-start">
                                    <label class="col-form-label mb-0 me-2 fw-normal nowrap">
                                    <i class="fa fa-asterisk text-danger" aria-hidden="true"></i>
                                        <span data-i18n="file">選擇檔案</span>：
                                       
                                    </label>
                                    <div class="col-4 px-0">
                                        <div class="d-flex align-items-center">
                                            <label for="uploadFile" class="btn btn-file me-2 px-3" data-i18n="choosefile">選擇檔案</label>
                                            <span id="fileName" class="text-muted fw-bold" data-i18n="nofile">未選擇檔案</span>
                                        </div>
                                        <div class="small text-secondary mt-1 fw-bold">
                                            <span data-i18n="allowfile">支援</span>：
                                            <span id="filetype">.pdf, .doc, .docx, .xls, .xlsx</span></div>

                                         <asp:FileUpload ID="uploadFile" runat="server"
                                                CssClass="visually-hidden" ClientIDMode="Static" accept=".pdf,.doc,.docx,.xls,.xlsx"/>
                                      </div>
                                </div>

                                <!-- 第三行：預覽區 || Preview area -->
                                <div class="col-12 d-flex">
                                    <label class="col-form-label mb-0 me-2 fw-normal nowrap" data-i18n="preview">預覽 </label>
                                    <div class="col-8 px-0">
                                        <div id="previewContainer"
                                            class="border rounded"
                                            style="height: 70vh; background: #f8f9fa; display: flex; align-items: center; justify-content: center;">
                                            <span class="text-muted" data-i18n="nodata">尚未選擇檔案</span>
                                        </div>
                                    </div>
                                </div>



                            </div> 
                            <!-- 功能執行區 END -->

                        </div>
                    </div>
                </div>
            </div>
        </article>
    </div>

    <%-- this value will check the olf file type when upload a new one --%>
    <asp:HiddenField ID="hidOriginalFileExtension" runat="server" Value="" />

    <%-- hidden lấy mode hiện tại || Get current mode --%>
    <asp:HiddenField ID="hidMode" runat="server" Value="" />

    <%-- hidden lấy docid cũ || Get old docid --%>
    <asp:HiddenField ID="hidDocID" runat="server" Value="" />

    <%-- hidden lấy mode hiện tại || Get current mode --%>
    <asp:HiddenField ID="hidCate" runat="server" Value="" />


    <%-- modal alert when time upload too long (Just for update mode) --%>
    <div id="updateConfirmModal" class="modal-overlay" style="display: none;">
        <div class="modal-content">
            <h3 style="color:orange"><i class="fas fa-triangle-exclamation"></i><span data-i18n="confirmupload" style="margin-left: 10px"> Xác nhận tiếp tục cập nhật</span></h3>

            <p data-i18n="askconfirm">Bạn có còn đang chỉnh sửa tài liệu này không?</p>

            <div class="modal-actions">
                <!-- Button continue -->
                <button type="button" id="btnContinueUpdate" data-i18n="btncontinue" class="btn btn-blue">
                    Tiếp tục
                </button>

                <!-- Button stop -->
                <asp:Button ID="btnStop"
                    runat="server"
                    Text="Dừng"
                    CssClass="btn btn-red me-2"
                    OnClick="btnCancel_Click"
                    CausesValidation="false" />
            </div>
        </div>
    </div>


</form>

    <!-- Xử lý hiển thị preview file doc | Library for preview .docx file -->
    <script src="https://cdn.jsdelivr.net/npm/jszip@3.10.1/dist/jszip.min.js"></script>
    <script src="https://cdn.jsdelivr.net/npm/docx-preview@0.3.7/dist/docx-preview.min.js"></script>

    <!-- Xử lý hiển thị preview file excel | Library for preview .xlsx file -->
    <script src="https://unpkg.com/xlsx@0.18.5/dist/xlsx.full.min.js"></script>

    <!-- Xử lý hiển thị preview file pdf | Library for preview .pdf file -->
    <script src="https://cdnjs.cloudflare.com/ajax/libs/pdf.js/3.11.174/pdf.min.js"></script>
    <script>
        pdfjsLib.GlobalWorkerOptions.workerSrc =
            "https://cdnjs.cloudflare.com/ajax/libs/pdf.js/3.11.174/pdf.worker.min.js";
    </script>

    <!-- Old file and new file have to same type Ex: pdf->pdf NOT: docs->pdf -->
    <script>
        $(document).ready(function () {
            var fileInput = $('#<%= uploadFile.ClientID %>');
            var originalExtField = $('#<%= hidOriginalFileExtension.ClientID %>');
            const type = document.getElementById("filetype");

            // Just check condition when file is updating , not add new
            if (originalExtField.val()) {

                // Assign attributes to input file to show newest file name
                fileInput.attr('accept', originalExtField.val());
                type.innerHTML = originalExtField.val();

                fileInput.on('change', function () {
                    var selectedFile = this.files[0];
                    if (selectedFile) {
                        var fileName = selectedFile.name;
                        var fileExt = '.' + fileName.split('.').pop().toLowerCase();
                        var originalExt = originalExtField.val().toLowerCase();

                        if (fileExt !== originalExt) {
                            alert('上傳失敗：文件類型必須與原始文件相同 (' + originalExt + ').\nUpload failed: The file type must be the same as the original file (' + originalExt + ').');
                            // Delete for user not submit wrong file
                            $(this).val('');
                        }
                    }
                });
            }
        });
    </script>


</body>
</html>

<uc1:WUC_BottomJs runat="server" ID="WUC_BottomJs" />

<!-- Language -->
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
        $('#btnCancel').val(i18next.t('cancel'));
        $('#btnUpload').val(i18next.t('upload'));
        $('#btnStop').val(i18next.t('stop')); 
    }

</script>


<!-- Handle call modal to alert continue upload? for update mode -->
<script>
    var checkTimer = null; // keep id của settimeout - when mark was reset this value can clear old timer
    var isChecking = false; // avoid call api duplicate when it is running
    var isRunning = false; // know check mark run or not . lile flag when user click continue or stop
    var isModalShowing = false; // check modal isshow or not
    var modalTimer = null; // count time modal show

    //const LIMIT_MS = 1 * 60 * 1000; // ví dụ 1 phút
    const LIMIT_MS = 4 * 60 * 1000; // check limit time depend on mark ex: 10:00 + limit >> 10:01 (after 4 min will check again)
    const MODAL_WAIT_MS = 1 * 60 * 1000;   // limit time modal show (1 min)

    // Run when pageload
    $(function () {
        // get current mode of page
        var modenow = $('#<%= hidMode.ClientID %>').val();

        // just update mode run this logic | add mode dont use this
        if (modenow === "Update") {
            isRunning = true;
            checkUploadMark();
        }
    });

    // cal api to get mark from db
    function checkUploadMark() {
        if (!isRunning || isChecking || isModalShowing) return;

        isChecking = true;

        var oldid = $('#<%= hidDocID.ClientID %>').val();

        $.ajax({
            type: "POST",
            url: "DocumentUpload_detail.aspx/CheckUpload",
            data: JSON.stringify({
                docid: oldid
            }),
            contentType: "application/json; charset=utf-8",
            dataType: "json",

            success: function (response) {
                var result = response.d; // mark, ví dụ "2026-05-05 10:00:00"

                if (!result || result === "notfound" || result.startsWith("error")) {
                    return;
                }

                var markTime = new Date(result.replace(' ', 'T')); // parse

                scheduleNextCheck(markTime);
            },

            error: function (xhr) {
                console.error("API error:", xhr.responseText);
            },

            complete: function () {
                isChecking = false;
            }
        });
    }

    // this function will canculator next check
    function scheduleNextCheck(markTime) {
        clearTimeout(checkTimer);

        if (!isRunning || isModalShowing) return;

        var nextCheckTime = markTime.getTime() + LIMIT_MS;
        var delay = nextCheckTime - Date.now();

        if (delay <= 0) {
            showUpdateModal();
            return;
        }

        checkTimer = setTimeout(function () {
            checkUploadMark();
        }, delay);
    }

    // show modal and pause check time
    function showUpdateModal() {
        isModalShowing = true;
        clearTimeout(checkTimer);
        clearTimeout(modalTimer);

        var modal = document.getElementById('updateConfirmModal');
        if (modal) {
            modal.style.display = 'flex';
        }

        // Nếu sau 1 phút user không chọn gì thì tự xử lý như bấm Stop
        // after 1 min if user not confirm > auto handle as STOP
        modalTimer = setTimeout(function () {
            //stopUpdateFlow();   // gọi qua hàm
            document.getElementById('<%= btnStop.ClientID %>').click(); // cách gọi trực tiếp nhấn nút
        }, MODAL_WAIT_MS);
    }

    // call api to reset new mark
    document.getElementById('btnContinueUpdate').addEventListener('click', function () {
        clearTimeout(checkTimer);
        clearTimeout(modalTimer);

        var oldid = $('#<%= hidDocID.ClientID %>').val();
        var modal = document.getElementById('updateConfirmModal');

        $.ajax({
            type: "POST",
            url: "DocumentUpload_detail.aspx/ContinueUpload",
            data: JSON.stringify({
                docid: oldid
            }),
            contentType: "application/json; charset=utf-8",
            dataType: "json",

            success: function () {
                if (modal) {
                    modal.style.display = 'none';
                }

                isModalShowing = false; // close modal

                //clearTimeout(checkTimer);
                //clearTimeout(modalTimer);

                // call api to get new mark after reset
                checkUploadMark();
            },

            error: function (xhr) {
                console.error("API error:", xhr.responseText);
            }
        });
    });

    // if after 1 min user not confirm > call this function
    function stopUpdateFlow() {
        isRunning = false;

        clearTimeout(checkTimer);
        clearTimeout(modalTimer);

        var btnStop = document.getElementById('<%= btnStop.ClientID %>');

        if (btnStop) {
            btnStop.click(); // sẽ trigger postback và chạy btnCancel_Click bên C#
        }
    }

    // xử lý nút dừng || Handle button stop, current use same button cancel so dont need to add code here
    document.getElementById('btnStopUpdate').addEventListener('click', async function () {
        // nếu bấm dừng thì redirect luôn và trả lại flag = 0 và mark = null
        // nút này có thể làm thành postback như cancel ko cần dùng ở đây
    });

</script>


<!-- 檔案選擇 + 預覽 || Upload file và preview -->
<script>
    (function () {
        const input = document.getElementById('uploadFile');
        const nameEl = document.getElementById('fileName');
        const wrap = document.getElementById('previewContainer');

        function resetPreview(msg) {
            wrap.innerHTML = '<span class="text-muted">' + (msg || '尚未選擇檔案') + '</span>';
        }

        async function showPdf(file) {
            // Đọc file thành Uint8Array để nạp vào PDF.js
            const ab = await file.arrayBuffer();
            const data = new Uint8Array(ab);

            // Tạo container cuộn cho các trang
            const pagesBox = document.createElement('div');
            pagesBox.className = 'pdf-pages';
            pagesBox.style.height = '100%';
            pagesBox.style.overflow = 'auto';
            pagesBox.style.padding = '8px 12px';
            wrap.appendChild(pagesBox);

            // Nạp PDF
            const pdf = await pdfjsLib.getDocument({ data }).promise;

            // Tính scale “fit width” theo chiều rộng container
            // (trừ padding 24px để canvas không dính sát viền)
            const containerWidth = () => wrap.clientWidth - 24;

            for (let p = 1; p <= pdf.numPages; p++) {
                const page = await pdf.getPage(p);
                const viewport0 = page.getViewport({ scale: 1 });
                const scale = containerWidth() / viewport0.width; // fit-width
                const viewport = page.getViewport({ scale });

                const canvas = document.createElement('canvas');
                const ctx = canvas.getContext('2d');
                canvas.width = Math.floor(viewport.width);
                canvas.height = Math.floor(viewport.height);
                canvas.style.display = 'block';
                canvas.style.margin = '0 auto 12px';

                pagesBox.appendChild(canvas);
                await page.render({ canvasContext: ctx, viewport }).promise;
            }

            // (tuỳ chọn) render lại khi resize để luôn fit-width
            let raf;
            window.addEventListener('resize', () => {
                cancelAnimationFrame(raf);
                raf = requestAnimationFrame(async () => {
                    // re-render nhanh: xoá nội dung và vẽ lại
                    pagesBox.innerHTML = '';
                    const pdf2 = await pdfjsLib.getDocument({ data }).promise;
                    for (let p = 1; p <= pdf2.numPages; p++) {
                        const page = await pdf2.getPage(p);
                        const viewport0 = page.getViewport({ scale: 1 });
                        const scale = containerWidth() / viewport0.width;
                        const viewport = page.getViewport({ scale });

                        const canvas = document.createElement('canvas');
                        const ctx = canvas.getContext('2d');
                        canvas.width = Math.floor(viewport.width);
                        canvas.height = Math.floor(viewport.height);
                        canvas.style.display = 'block';
                        canvas.style.margin = '0 auto 12px';

                        pagesBox.appendChild(canvas);
                        await page.render({ canvasContext: ctx, viewport }).promise;
                    }
                });
            }, { passive: true });
        }

        //async function showDocx(file) {
        //    try {
        //        const ab = await file.arrayBuffer();
        //        //const result = await window.mammoth.convertToHtml({ arrayBuffer: ab });

        //        // Thay bằng
        //        const result = await window.mammoth.convertToHtml({
        //            arrayBuffer: ab,
        //            styleMap: [
        //                "p[style-name='Normal'] => p:fresh",
        //                "r[style-name='Strong'] => strong",
        //            ],
        //            convertImage: mammoth.images.imgElement(function (image) {
        //                return image.read("base64").then(function (imageBuffer) {
        //                    return { src: "data:" + image.contentType + ";base64," + imageBuffer };
        //                });
        //            })
        //        });

        //        const scroller = document.createElement('div');
        //        scroller.style.height = '100%';
        //        scroller.style.overflow = 'auto';
        //        scroller.className = 'docx-preview px-3';
        //        scroller.innerHTML = result.value;
        //        wrap.appendChild(scroller);
        //    } catch (e) {
        //        resetPreview('無法預覽 DOCX：' + (e && e.message ? e.message : e));
        //    }
        //}

        async function showDocx(file) {
            try {
                const ab = await file.arrayBuffer();

                const scroller = document.createElement('div');
                scroller.className = 'docx-scroll';
                scroller.style.width = '100%';
                scroller.style.height = '100%';
                scroller.style.overflow = 'auto';
                scroller.style.background = '#e9ecef';
                scroller.style.padding = '12px';
                scroller.style.boxSizing = 'border-box';

                wrap.innerHTML = '';
                wrap.appendChild(scroller);

                await docx.renderAsync(ab, scroller, null, {
                    className: "docx",
                    inWrapper: true,
                    ignoreWidth: false,
                    ignoreHeight: false,
                    ignoreFonts: false,
                    breakPages: true,
                    renderHeaders: true,
                    renderFooters: true,
                    renderFootnotes: true,
                    renderEndnotes: true,
                    useBase64URL: true,
                    experimental: true
                });

            } catch (e) {
                resetPreview('無法預覽 DOCX：' + (e && e.message ? e.message : e));
            }
        }

        

        //async function showExcel(file) {
        //    try {
        //        const ab = await file.arrayBuffer();
        //        const wb = XLSX.read(ab, { type: 'array' });
        //        const ws = wb.Sheets[wb.SheetNames[0]];

        //        // thêm id để dễ bắt, bỏ header/footer
        //        const html = XLSX.utils.sheet_to_html(ws, { header: "", footer: "", id: "xlsx-table" });

        //        const scroller = document.createElement('div');
        //        scroller.className = 'xlsx-wrap';
        //        scroller.innerHTML = html;
        //        wrap.appendChild(scroller);

        //        // ép table full width + gỡ width cứng
        //        const table = scroller.querySelector('#xlsx-table');
        //        if (table) {
        //            table.classList.add('xlsx');
        //            table.removeAttribute('width');
        //            table.style.width = '100%';
        //            table.style.maxWidth = '100%';
        //            table.style.margin = '0';
        //        }
        //        // nhiều bản xlsx thêm <col width="..."> – gỡ để CSS điều khiển
        //        scroller.querySelectorAll('col').forEach(c => {
        //            c.removeAttribute('width');
        //            c.style.width = 'auto';
        //        });
        //    } catch (e) {
        //        resetPreview('無法預覽 Excel：' + (e && e.message ? e.message : e));
        //    }
        //}

        async function showExcel(file) {
            try {
                const ab = await file.arrayBuffer();
                const wb = XLSX.read(new Uint8Array(ab), { type: 'array' });

                wrap.innerHTML = '';

                if (!wb.SheetNames || wb.SheetNames.length === 0) {
                    resetPreview('Excel không có sheet để hiển thị.');
                    return;
                }

                // Container chính
                const excelBox = document.createElement('div');
                excelBox.className = 'excel-preview-box';
                wrap.appendChild(excelBox);

                // Thanh tab sheet
                const tabBar = document.createElement('div');
                tabBar.className = 'excel-sheet-tabs';
                excelBox.appendChild(tabBar);

                // Khu vực hiển thị nội dung sheet
                const tableArea = document.createElement('div');
                tableArea.className = 'excel-sheet-body';
                excelBox.appendChild(tableArea);

                function setActiveTab(index) {
                    tabBar.querySelectorAll('.sheet-tab').forEach(function (tab) {
                        const isActive = tab.dataset.index === String(index);
                        tab.classList.toggle('active', isActive);
                    });
                }

                function renderSheet(index) {
                    const sheetName = wb.SheetNames[index];
                    const ws = wb.Sheets[sheetName];

                    setActiveTab(index);

                    if (!ws || !ws['!ref']) {
                        tableArea.innerHTML = '<div class="text-muted p-3">Sheet này không có dữ liệu.</div>';
                        return;
                    }

                    const html = XLSX.utils.sheet_to_html(ws, {
                        header: '',
                        footer: '',
                        id: 'xlsx-table'
                    });

                    tableArea.innerHTML = html;

                    const table = tableArea.querySelector('#xlsx-table');

                    if (table) {
                        table.classList.add('xlsx');
                        table.removeAttribute('width');
                        table.style.margin = '0';
                    }

                    // Gỡ width cứng của col để CSS điều khiển
                    tableArea.querySelectorAll('col').forEach(function (col) {
                        col.removeAttribute('width');
                        col.style.width = 'auto';
                    });
                }

                // Tạo tab cho từng sheet
                wb.SheetNames.forEach(function (sheetName, index) {
                    const tab = document.createElement('button');

                    // Quan trọng: để tránh button submit form ASP.NET
                    tab.type = 'button';

                    tab.className = 'sheet-tab';
                    tab.dataset.index = String(index);
                    tab.textContent = sheetName;

                    tab.addEventListener('click', function () {
                        renderSheet(index);
                    });

                    tabBar.appendChild(tab);
                });

                // Mặc định render sheet đầu tiên
                renderSheet(0);

            } catch (e) {
                console.error('Excel preview error:', e);
                resetPreview('無法預覽 Excel：' + (e && e.message ? e.message : e));
            }
        }

        input?.addEventListener('change', async function () {
            const file = this.files && this.files[0];
            nameEl.textContent = file ? file.name : '未選擇檔案';

            if (!file) { resetPreview(); return; }

            const ext = (file.name.split('.').pop() || '').toLowerCase();
            wrap.innerHTML = ''; // clear preview

            if (ext === 'pdf' || file.type === 'application/pdf') {
                showPdf(file);
            } else if (ext === 'docx') {
                await showDocx(file);
            } else if (ext === 'xls' || ext === 'xlsx') {
                await showExcel(file);
            } else if (ext === 'doc') {
                resetPreview('DOC 目前不支援即時預覽，請改用 DOCX 或直接上傳儲存。');
            } else {
                resetPreview('此檔案格式暫不支援預覽。');
            }
        });
    })();
</script>


<!-- Phần css cho preview || CSS for preview content -->
<style>
    /* 選擇檔案 按鈕 || Nút chọn file tải lên */
    .btn-file {
        background-color: #e2e6ea;
        border: 1px solid #111;
        color: #000;
    }

        .btn-file:hover {
            background-color: #d9dde1;
            border-color: #000;
        }

    /* css for preview table - th - td */
    #previewContainer table {
        width: 100%;
        border-collapse: collapse;
    }

    #previewContainer th, #previewContainer td {
        border: 1px solid #dee2e6;
        padding: 4px 8px;
    }


    /* Kích thước vùng preview */
    #previewContainer {
        width: 140%; /* hoặc 80%, 1200px, v.v. */
        /*height: 160vh;*/ /* đổi 60vh -> 70vh/80vh tùy thích */
        background: #f8f9fa;
        display: flex;
        align-items: center;
        justify-content: center;
    }
        /* Bất kỳ phần tử con hiển thị toàn khung */
        #previewContainer iframe,
        #previewContainer .docx-preview,
        #previewContainer .pdf-pages {
            width: 100%;
            height: 100%;
        }


        /* Excel preview layout */
        #previewContainer .excel-preview-box {
            width: 100%;
            height: 100%;
            display: flex;
            flex-direction: column;
            background: #fff;
        }

        /* Sheet tabs */
        #previewContainer .excel-sheet-tabs {
            display: flex;
            gap: 4px;
            padding: 6px 8px 0;
            background: #e9ecef;
            border-bottom: 1px solid #adb5bd;
            overflow-x: auto;
            flex-shrink: 0;
        }

        /* Sheet tab button */
        #previewContainer .sheet-tab {
            padding: 5px 14px;
            border: 1px solid #adb5bd;
            border-bottom: none;
            border-radius: 4px 4px 0 0;
            background: #dee2e6;
            cursor: pointer;
            font-size: 13px;
            white-space: nowrap;
        }

            /* Active sheet tab */
            #previewContainer .sheet-tab.active {
                background: #fff;
                font-weight: bold;
            }

        /* Sheet body */
        #previewContainer .excel-sheet-body {
            flex: 1;
            overflow: auto;
            padding: 8px;
            background: #fff;
        }

        /* Excel table */
        #previewContainer .excel-sheet-body table.xlsx {
            width: max-content !important;
            min-width: 100%;
            table-layout: auto;
            border-collapse: collapse;
            margin: 0;
        }

        #previewContainer .excel-sheet-body table.xlsx th,
        #previewContainer .excel-sheet-body table.xlsx td {
            border: 1px solid #dee2e6;
            padding: 4px 8px;
            white-space: pre;
            vertical-align: top;
        }

        #previewContainer .excel-sheet-body table.xlsx col {
            width: auto !important;
        }
</style>
