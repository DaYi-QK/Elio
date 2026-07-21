<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Manual_list.aspx.cs" Inherits="Manual_list" %>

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


    <style>
        /* Chuỗi cha cao 100% để flex tính toán */
        html, body, form {
            height: 100%;
        }

        .wrapper, .wrap-right, .card.cards.card-inner {
            height: 100%;
        }

        /* Card = cột: toolbars (auto) + bảng (flex:1) + footer (auto) */
        .cards.card-inner .card-body {
            display: flex;
            flex-direction: column;
            height: 100%;
            min-height: 0; /* rất quan trọng để con được overflow */
        }

            /* Lớp container bên trong card-body cũng là cột và cho phép con overflow */
            .cards.card-inner .card-body > .container-fluid {
                display: flex;
                flex-direction: column;
                flex: 1 1 auto;
                min-height: 0;
            }

        /* Khu bảng chiếm phần còn lại và CUỘN trong chính nó */
        /*.table-index-h{
  flex:1 1 auto;
  min-height:0;
  overflow:auto;
  background:#F2EEEC;*/ /* trùng màu header để khỏi thấy vệt */
        /*}*/

        /* khung cuộn của bảng: không chừa khoảng trống & nền trùng màu header */
        .table-index-h {
            padding-top: 0 !important;
            background: #F2EEEC !important; /* cùng màu thead để không thấy vệt */
            border-top: 0 !important;
        }

        /* Bảng không đẩy footer xuống */
        .table-index {
            margin-bottom: 0;
        }

        /* Header bảng sticky + che khe 1px nếu có */
        .table-sticky thead th {
            position: sticky;
            top: -1px; /* nếu không cần có thể đổi về 0 */
            z-index: 2;
            background: #F2EEEC;
        }

        /* Footer (page size + pagination) dính đáy card */
        .pageBox {
            flex: 0 0 auto;
            position: sticky;
            bottom: 0;
            z-index: 3;
            background: #F2EEEC;
            border-top: 1px solid #e9ecef;
            padding: .5rem .75rem;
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

                                <!-- 功能執行區 -->
                                <div class="row my-3">
                                    <!-- 第一行 -->
                                    <div class="col-12 d-flex flex-wrap align-items-center mb-2">
                                        <!-- 全部下拉框 -->
                                        <div class="me-2">
                                            <asp:DropDownList ID="ddlDepartment" runat="server"
                                                CssClass="form-select"
                                                AutoPostBack="False"
                                                OnSelectedIndexChanged="Search"
                                                EnableViewState="true">
                                                <%-- ListItem sẽ được fill từ code-behind --%>
                                            </asp:DropDownList>
                                        </div>


                                        <%--<div class="me-2">

                                            <asp:DropDownList ID="ddlFileType" runat="server"
                                                CssClass="form-select"
                                                AutoPostBack="True"
                                                OnSelectedIndexChanged="Search"
                                                EnableViewState="true">
                                                <asp:ListItem Text="全部" Value="" data-i18n="all" />
                                                <asp:ListItem Text=".pdf" Value=".pdf" />
                                                <asp:ListItem Text=".doc" Value=".doc" />
                                                <asp:ListItem Text=".docx" Value=".docx" />
                                                <asp:ListItem Text=".xls" Value=".xls" />
                                                <asp:ListItem Text=".xlsx" Value=".xlsx" />
                                            </asp:DropDownList>

                                        </div>--%>


                                        <div  class="me-2">
                                            <asp:DropDownList ID="ddlFileType" runat="server"
                                                CssClass="form-select"
                                                AutoPostBack="False"
                                                EnableViewState="true">
                                                <asp:ListItem Text="全部" Value="" data-i18n="all" />
                                                <asp:ListItem Text=".pdf" Value=".pdf" />
                                                <asp:ListItem Text=".doc" Value=".doc" />
                                                <asp:ListItem Text=".docx" Value=".docx" />
                                                <asp:ListItem Text=".xls" Value=".xls" />
                                                <asp:ListItem Text=".xlsx" Value=".xlsx" />
                                            </asp:DropDownList>
                                        </div>


                                        <!-- 搜尋框 -->
                                        <div class="input-group me-2" style="max-width: 300px;">
                                            <asp:TextBox ID="txtKeyword" runat="server" CssClass="form-control" />
                                            <asp:LinkButton ID="btnSearch" runat="server"
                                                CssClass="btn btn-outline-secondary btn-icon"
                                                OnClick="Search">
                                                <i class="fa fa-search"></i>
                                            </asp:LinkButton>
                                        </div>

                                        <!-- 功能按鈕 -->
                                        <div class="ms-auto">
                                            <button type="button" class="btn btn-danger me-2" id="Btn_All" data-i18n="delete">刪除</button>
                                        </div>
                                    </div>

                                    <!-- 第二行：日期篩選 -->
                                    <div class="col-6">
                                        <div class="row g-2 align-items-center">
                                            <div class="col">
                                                <asp:TextBox ID="txtStartDate" runat="server" CssClass="form-control" TextMode="Date" />
                                            </div>
                                            <div class="col-auto px-0"><span class="mx-1">～</span></div>
                                            <div class="col">
                                                <asp:TextBox ID="txtEndDate" runat="server" CssClass="form-control" TextMode="Date" />
                                            </div>
                                        </div>
                                    </div>
                                </div>


                                <!-- 資料顯示區 表格區 -->
                                <div class="table-index-h flex-fill">
                                    <table class="table table-index table-sticky">
                                        <!-- 表頭內容 -->
                                        <thead>
                                            <tr>
                                                <th scope="col">
                                                    <input type="checkbox" id="chk_all" /></th>
                                                <th scope="col" data-i18n="group">分類名稱</th>
                                                <th scope="col" data-i18n="filename">檔案名稱</th>
                                                <th scope="col" data-i18n="type">排序</th>
                                                <th scope="col" data-i18n="createat">上傳日期</th>
                                                <th scope="col" data-i18n="createby">最近開啟</th>
                                                <th scope="col" data-i18n="state"></th>
                                            </tr>
                                        </thead>
                                        <!-- 表身資料 -->
                                        <tbody>
                                            <!-- 假資料 Mockdata -->
                                            <asp:PlaceHolder ID="phNoData" runat="server" Visible="false">
                                                <tr>
                                                    <td colspan="7" class="text-center text-muted py-4" data-i18n="nodata">無資料</td>
                                                </tr>
                                            </asp:PlaceHolder>

                                            <asp:Repeater ID="rptDocs" runat="server">
                                                <ItemTemplate>
                                                    <tr>
                                                        <!-- checkbox: value = Doc_ID để thao tác xóa/hàng loạt -->
                                                        <td>
                                                            <input type="checkbox" class="row-check" value='<%# Eval("Doc_ID") %>' />
                                                        </td>

                                                        <!-- 分類名稱 (từ dk_Menu.Menu_Name) -->
                                                        <td data-i18n='<%# "menu_" + Eval("Menu_id") %>'><%# Eval("Menu_Name") %></td>

                                                        <td>
                                                            <%# Eval("Doc_FileName") %>
                                                        </td>

                                                        <!-- 排序 -->
                                                        <td><%# Eval("Doc_Sort") %></td>

                                                        <td><%# string.Format("{0:yyyy/MM/dd HH:mm:ss}", Eval("DocVersion_UploadedAt")) %></td>

                                                        <!-- 上傳人員 -->
                                                        <td>
                                                            <a href="#" class="text-primary fw-bold js-version-history"
                                                                data-docid='<%# Eval("Doc_ID") %>'
                                                                data-filename='<%# Eval("Doc_FileName") %>'>

                                                                <%# Eval("UploadedByName") %>
                                                               (<%# Eval("DocVersion_UploadedBy") %>)

                                                            </a>
                                                        </td>

                                                        <!-- 狀態 -->
                                                        <td class="text-nowrap">

                                                            <!-- Cụm icon và button mặc định -->
                                                            <div class="action-view" style='display: <%# IsValueTrue(Eval("Doc_isUpload")) ? "none" : "block" %>;'>
                                                                <a href="javascript:void(0)" class="me-3 js-edit" title="編輯"><i class="fas fa-pen"></i></a>
                                                                <a href="javascript:void(0)"
                                                                    class="me-3 js-download"
                                                                    title="下載"
                                                                    data-file='<%# Eval("Doc_FileName") %>'
                                                                    data-vid='<%# Eval("DocVersion_ID") %>'>
                                                                    <i class="fas fa-download"></i>
                                                                </a>
                                                                <a href="javascript:void(0)" class="js-view"><i class="fas fa-eye"></i></a>
                                                            </div>

                                                            <!-- Cụm button ẩn khi vào chế độ sửa -->
                                                            <div class="action-edit" style="display: none;">
                                                                <button type="button" class="btn btn-sm btn-primary me-2 js-update" title="上傳" data-i18n="upload">上傳</button>
                                                                <button type="button" class="btn btn-sm btn-secondary js-cancel" title="取消" data-i18n="return">取消</button>
                                                            </div>

                                                            <!-- Text thông báo khi file bị khóa -->
                                                            <span class="small text-danger" style='display: <%# IsValueTrue(Eval("Doc_isUpload")) ? "block" : "none" %>;'
                                                                data-i18n="isupload">編輯中
                                                            </span>

                                                        </td>
                                                    </tr>
                                                </ItemTemplate>
                                            </asp:Repeater>
                                        </tbody>
                                    </table>
                                </div>

                                <!-- 頁碼 start || Phân trang -->
                                <div class="pageBox">
                                    <div class="">
                                        <label class="mb-0" data-i18n="page">每頁顯示</label>
                                        <asp:DropDownList ID="DropDownPageSize" runat="server"
                                            AutoPostBack="False"
                                            OnSelectedIndexChanged="Search">
                                            <asp:ListItem Text="10" Value="10" />
                                            <asp:ListItem Text="50" Value="50" />
                                            <asp:ListItem Text="100" Value="100" />
                                        </asp:DropDownList>
                                        <span class="align-middle" data-i18n="perpage">筆</span>
                                    </div>

                                    <nav aria-label="Page navigation example">
                                        <ul class="pagination pagination-sm mb-0">
                                            <asp:Literal ID="Lit_ManualPage" runat="server"></asp:Literal>
                                        </ul>
                                    </nav>
                                </div>
                                <!-- 頁碼 end -->

                            </div>
                        </div>
                    </div>
                </div>
            </article>
        </div>
    </form>

    <!-- 下載開窗 | Modal download-->
    <div class="modal fade" id="downloadOptionsModal" data-bs-backdrop="static" data-bs-keyboard="false" tabindex="-1" aria-hidden="true">
        <div class="modal-dialog modal-dialog-centered modal-sm">
            <div class="modal-content">
                <div class="modal-body py-4">
                    <div class="text-center mb-3">
                        <div class="small text-secondary mb-1"><span data-i18n="file">檔案</span></div>
                        <div id="dlFileName" class="fw-bold"></div>
                    </div>
                    <div class="d-flex justify-content-center gap-3">
                        <button type="button" class="btn btn-outline-secondary px-4" data-bs-dismiss="modal" data-i18n="cancel">取消</button>
                        <button type="button" class="btn btn-primary px-4" id="btnDownload" data-i18n="download">下載</button>
                    </div>
                </div>
            </div>
        </div>
    </div>


    <!-- 版本紀錄 彈窗  || Modal xem history action -->
    <div class="modal fade" id="versionModal" data-bs-backdrop="static" data-bs-keyboard="false" tabindex="-1" aria-hidden="true">
        <div class="modal-dialog modal-dialog-centered modal-lg">
            <div class="modal-content">
                <div class="modal-body py-4">
                    <div class="container-fluid">

                        <!-- 主標題 -->
                        <h5 id="vmFileTitle" class="text-center fw-bold mb-3">...</h5>

                        <!-- 上方說明 -->
                        <div class="small text-muted mb-1">
                            <span data-i18n="uploadby">上傳人</span>：<span id="vmUploader" class="text-dark">...</span>
                        </div>
                        <div class="small text-muted mb-2">
                            <span data-i18n="datetime">上傳日期</span>：<span id="vmUploadTime" class="text-dark">...</span>
                        </div>

                        <!-- 紅字小題 -->
                        <a href="javascript:void(0)" class="d-inline-flex align-items-center text-danger mb-2">
                            <i class="far fa-clock me-2"></i>
                            <span class="fw-semibold" data-i18n="labelred">近一個月瀏覽紀錄</span>
                        </a>
                        <hr class="mt-0 mb-3" />

                        <!-- 表格 -->
                        <div class="table-responsive">
                            <table class="table table-sm align-middle mb-2">
                                <thead>
                                    <tr>
                                        <th style="width: 25%" data-i18n="user">人員</th>
                                        <th style="width: 45%" data-i18n="datetime">日期與時間</th>
                                        <th style="width: 15%" data-i18n="version">版本</th>
                                        <th style="width: 15%" data-i18n="status">狀態</th>
                                    </tr>
                                </thead>
                                <tbody id="vmTbody">
                                    <!-- JavaScript fill content -->
                                </tbody>
                            </table>
                        </div>

                        <!-- 分頁 -->
                        <nav class="mt-2">
                            <ul id="vmPagination" class="pagination pagination-sm justify-content-center mb-0">
                                  <!-- JavaScript fill content -->
                            </ul>
                        </nav>

                        <!-- 關閉 -->
                        <div class="text-center mt-3">
                            <button type="button" class="btn btn-outline-secondary px-4" data-bs-dismiss="modal" data-i18n="close">關閉</button>
                        </div>

                    </div>
                </div>
            </div>
        </div>
    </div>

</body>
</html>

<uc1:WUC_BottomJs runat="server" ID="WUC_BottomJs" />

<!-- Change language -->
<script>
    // 多語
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
                loadPath: 'locales/{{lng}}/Manual_list.json'
            }
        }, function () {
            jqueryI18next.init(i18next, $);
            updateContent();
        });

    function updateContent() {
        $('[data-i18n]').localize();
        //$('#btnCancel').val(i18next.t('cancel'));
        //$('#btnUpload').val(i18next.t('upload'));

    }
</script>


<!-- 搜尋功能 | Search -->
<script>
    $(function () {
        $('#<%= txtKeyword.ClientID %>').on('keypress', function (e) {
            if (e.which === 13) {
                $('#<%= btnSearch.ClientID %>').click();
                return false;
            }
        });
    });

</script>

<!-- 打勾框 全選/單選  ||  Checkall -->
<script>
    (function () {
        var $all = document.getElementById('chk_all');
        if ($all) {
            $all.addEventListener('change', function () {
                document.querySelectorAll('.row-check').forEach(function (cb) {
                    cb.checked = $all.checked;
                });
            });
        }
    })();
</script>


<%--filter with file type--%>
<script>
    // Thay AutoPostBack bằng JS redirect để tránh Mixed Content
    $(function () {
        $('#<%= ddlFileType.ClientID %>').on('change', function () {
        var url = new URL(window.location.href);
        url.searchParams.set('type', $(this).val());
        url.searchParams.set('p', '1');
        window.location.href = url.toString();
    });

    $('#<%= ddlDepartment.ClientID %>').on('change', function () {
        var url = new URL(window.location.href);
        url.searchParams.set('depart', $(this).val());
        url.searchParams.set('p', '1');
        window.location.href = url.toString();
    });

    // DropDownPageSize - thêm mới
    $('#<%= DropDownPageSize.ClientID %>').on('change', function () {
        var url = new URL(window.location.href);
        url.searchParams.set('ps', $(this).val());
        url.searchParams.set('p', '1');
        window.location.href = url.toString();
    });

});
</script>



<!-- xử lý mở modal khi nhấn vào user -->
<script>
    $(document).ready(function () {
        const MODAL_PAGE_SIZE = 5; 
        var versionModal = new bootstrap.Modal(document.getElementById('versionModal'));

        // Hàm gọi AJAX để lấy dữ liệu lịch sử phiên bản cho một trang cụ thể
        function fetchVersionHistoryPage(docId, page) {
            $('#vmTbody').html('<tr><td colspan="3" class="text-center text-muted">正在載入...</td></tr>');
            $('#vmPagination').empty();
            $('#vmUploader').text('...');
            $('#vmUploadTime').text('...');

            $.ajax({
                type: "POST",
                url: "Manual_list.aspx/GetVersionHistory",
                data: JSON.stringify({
                    docId: docId.toString(),
                    page: page,
                    pageSize: MODAL_PAGE_SIZE
                }),
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (response) {
                    // --- ĐIỂM SỬA LỖI QUAN TRỌNG ---
                    var payload = response.d;
                    if (!payload) {
                        console.error("Payload from server is null or undefined.", response);
                        $('#vmTbody').html('<tr><td colspan="3" class="text-center text-danger" data-i18n="loaderror">讀取失敗，資料格式錯誤</td></tr>');
                        return;
                    }

                    // 2. Lấy và hiển thị thông tin header
                    var headerInfo = payload.HeaderInfo || payload.headerInfo;
                    if (headerInfo) {
                        $('#vmUploader').text(headerInfo.LatestUploader || 'N/A');
                        $('#vmUploadTime').text(headerInfo.LatestUploadDate || 'N/A');
                    }


                    // Lấy dữ liệu một cách an toàn, chấp nhận cả PascalCase và camelCase
                    var versions = payload.Versions || payload.versions || [];
                    var totalRecords = payload.TotalRecords || payload.totalRecords || 0;

                    // Thêm dòng này để debug trong Console (F12)
                    console.log('Total records received:', totalRecords);

                    var $tbody = $('#vmTbody');
                    $tbody.empty();

                    if (versions && versions.length > 0) {
                        $.each(versions, function (i, version) {
                            var rowHtml = '<tr>' +
                                '<td>' + (version.UploaderName || '') + '</td>' +
                                '<td>' + (version.UploadTime || '') + '</td>' +

                                '<td>' + (version.VersionNo || '') + '</td>' +
                                //'<td><a href="' + (version.DownloadUrl || '#') + '" class="text-danger fw-bold">' + (version.VersionNo || '') + '</a></td>' +
                                '<td class="text-danger fw-bold" data-i18n="recordstatus.' + version.Action +'">' + (version.Action || '') + '</td>' +

                                '</tr>';
                            $tbody.append(rowHtml);
                        });

                        // Call i18next to update language of status
                        if (typeof i18next !== 'undefined') {
                            $('#vmTbody').localize();
                            $('#vmUploader').localize();
                            $('#vmUploadTime').localize();
                        }

                        buildVersionPagination(totalRecords, page, docId);
                    } else {
                        $tbody.html('<tr><td colspan="3" class="text-center text-muted" data-i18n="noversion">無版本紀錄</td></tr>');
                    }
                },
                error: function (xhr, status, error) {
                    $('#vmTbody').html('<tr><td colspan="3" class="text-center text-danger" data-i18n="readerror">讀取失敗，請重試</td></tr>');
                }
            });
        }

        // Hàm xây dựng các nút bấm phân trang (Không thay đổi)
        function buildVersionPagination(totalRecords, currentPage, docId) {
            var $pagination = $('#vmPagination');
            $pagination.empty();

            if (totalRecords <= MODAL_PAGE_SIZE) {
                return;
            }

            var totalPages = Math.ceil(totalRecords / MODAL_PAGE_SIZE);
            for (let i = 1; i <= totalPages; i++) {
                var liClass = (i === currentPage) ? 'page-item active' : 'page-item';
                var linkHtml = '<a class="page-link" href="#" data-page="' + i + '" data-docid="' + docId + '">' + i + '</a>';
                $pagination.append('<li class="' + liClass + '">' + linkHtml + '</li>');
            }
        }

        // Sự kiện khi click vào link phiên bản trong bảng chính (Không thay đổi)
        $(document).on('click', '.js-version-history', function (e) {
            e.preventDefault();
            var $link = $(this);
            var docId = $link.data('docid');
            var fileName = $link.data('filename');
            if (!docId) return;
            $('#vmFileTitle').text(fileName || '版本紀錄');
            versionModal.show();
            fetchVersionHistoryPage(docId, 1);
        });

        // Sự kiện khi click vào một nút trên thanh phân trang của modal (Không thay đổi)
        $(document).on('click', '#vmPagination a', function (e) {
            e.preventDefault();
            var $link = $(this);
            var page = parseInt($link.data('page'));
            var docId = parseInt($link.data('docid'));
            if ($link.parent().hasClass('active')) return;
            fetchVersionHistoryPage(docId, page);
        });
    });
</script>


<!-- 下載開窗邏輯 -->
<!-- Xử lý nút Edit và Download với AJAX kiểm tra quyền và chuyển đổi giao diện -->
<script>
    // View mode > So 2 icon edit/download
    function switchToViewMode(rowElement) {
        const viewDiv = rowElement.querySelector('.action-view');
        const editDiv = rowElement.querySelector('.action-edit');
        if (viewDiv) viewDiv.style.display = 'block';
        if (editDiv) editDiv.style.display = 'none';
    }

    // Edit mode > will so button update file
    function switchToEditMode(rowElement) {
        document.querySelectorAll('.action-edit').forEach(div => div.style.display = 'none');
        document.querySelectorAll('.action-view').forEach(div => div.style.display = 'block');
        const viewDiv = rowElement.querySelector('.action-view');
        const editDiv = rowElement.querySelector('.action-edit');
        if (viewDiv) viewDiv.style.display = 'none';
        if (editDiv) editDiv.style.display = 'block';
    }

    // Hàm mới để chuyển Base64 thành Blob
    function base64ToBlob(base64, mimeType) {
        const byteCharacters = atob(base64);
        const byteNumbers = new Array(byteCharacters.length);
        for (let i = 0; i < byteCharacters.length; i++) {
            byteNumbers[i] = byteCharacters.charCodeAt(i);
        }
        const byteArray = new Uint8Array(byteNumbers);
        return new Blob([byteArray], { type: mimeType });
    }

    // Hàm mới để kích hoạt download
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


    // Lắng nghe sự kiện click trên toàn bộ tài liệu
    document.addEventListener('click', function (e) {
        const clickedElement = e.target;
        const row = clickedElement.closest('tr');
        if (!row) return;
        const docId = row.querySelector('.row-check')?.value;

        // --- 1. XỬ LÝ NÚT SỬA | Handle icon edit (js-edit) ---
        const editButton = clickedElement.closest('.js-edit');
        if (editButton) {
            e.preventDefault();
            console.log('Clicked Edit button for Doc ID:', docId);
            if (!docId) return;

            $.ajax({
                type: "POST",
                url: "Manual_list.aspx/CheckPermission",
                data: JSON.stringify({ docId: docId, action: 'edit' }),
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (response) {
                    if (response.d) {
                        switchToEditMode(row);
                    } else {
                        //alert('無權限!');
                        alert(i18next.t("alert.notallow"));
                    }
                },
                error: function () { alert('Error when check permission.'); }
            });
            return; // Dừng lại sau khi xử lý
        }

        // --- 2. XỬ LÝ NÚT TẢI VỀ | Handle download button (js-download) ---
        const downloadButton = clickedElement.closest('.js-download');
        if (downloadButton) {
            e.preventDefault();
            if (!docId) return;

            // icon spinner cho item
            downloadButton.innerHTML = '<i class="fas fa-spinner fa-spin"></i>';

            $.ajax({
                type: "POST",
                url: "Manual_list.aspx/CheckPermission",
                data: JSON.stringify({ docId: docId, action: 'download' }),
                contentType: "application/json; charset=utf-8",
                dataType: "json"
            }).done(function (response) {
                if (!response?.d) {
                    //alert('無權限！You dont have permissions on this file!');
                    alert(i18next.t("alert.notallow"));
                    return;
                }

                const modalEl = document.getElementById('downloadOptionsModal');
                const $btnDownload = $('#btnDownload');          // nhớ: type="button"
                const $name = $('#dlFileName');

                // 1) Hiện tên file ngay từ data-file của link (server đã render sẵn)
                const clientFileName = downloadButton.getAttribute('data-file') || '';
                $name.text(clientFileName || '（未提供檔名）');

                // 2) GỠ sạch mọi handler cũ (kể cả có namespace khác/đã delegate)
                //    - off trên chính nút
                $btnDownload.off('.manualDl').off('click');
                //    - off mọi delegate có thể còn tồn tại (phòng xa)
                $(document).off('click.manualDlBtn', '#btnDownload');

                // 3) Cờ chặn gọi sớm & chỉ cho phép gọi SAU khi modal đã show
                let readyToDownload = false;
                $(modalEl).off('.manualDl')
                    .one('shown.bs.modal.manualDl', function () { readyToDownload = true; })
                    .one('hidden.bs.modal.manualDl', function () { readyToDownload = false; });

                // 4) Gắn handler CHỈ 1 LẦN, có guard
                $btnDownload.one('click.manualDl', function (evt) {
                    evt.preventDefault();
                    if (!readyToDownload) return; // chưa sẵn sàng => KHÔNG gọi API

                    const $this = $(this);
                    const oldHtml = $this.html();
                    $this.prop('disabled', true).html('<i class="fas fa-spinner fa-spin"></i>');

                    $.ajax({
                        type: "POST",
                        url: "Manual_list.aspx/GetFileForDownload",
                        data: JSON.stringify({ docId: docId }),
                        contentType: "application/json; charset=utf-8",
                        dataType: "json"
                    }).done(function (res2) {
                        const result = res2?.d;
                        if (result?.HasPermission) {
                            // cập nhật tên file nếu server trả về tên “chuẩn”
                            const finalName = result.FileName || clientFileName || ('file_' + docId);
                            if (result.FileName) $name.text(result.FileName);

                            const blob = base64ToBlob(result.FileContentBase64, result.MimeType);
                            triggerDownload(blob, finalName);

                            (bootstrap.Modal.getInstance(modalEl) || new bootstrap.Modal(modalEl)).hide();
                        } else {
                            alert(result?.ErrorMessage || 'Dont have permission or an error.');
                        }
                    }).fail(function (xhr) {
                        console.error('GetFileForDownload error:', xhr.responseText);
                        alert('Error to connect server when download file.');
                    }).always(function () {
                        $this.prop('disabled', false).html(oldHtml);
                    });
                });

                // 5) Mở modal SAU khi đã chuẩn bị xong mọi thứ
                (bootstrap.Modal.getInstance(modalEl) || new bootstrap.Modal(modalEl)).show();

            }).fail(function (xhr) {
                console.error("Error AJAX (CheckPermission):", xhr.responseText);
                alert('Error when check permissions.');
            }).always(function () {
                // trả icon của link danh sách
                downloadButton.innerHTML = '<i class="fas fa-download"></i>';
            });

            return;
        }

        // --- 3. XỬ LÝ NÚT Upload | Handle update file button (js-update) ---
        const updateButton = clickedElement.closest('.js-update');
        if (updateButton) {
            e.preventDefault();
            if (!docId) return;

            $.ajax({
                type: "POST",
                url: "Manual_list.aspx/SaveAndLockFile",
                data: JSON.stringify({ docId: docId }),
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (response) {
                    if (response.d) {
                        //window.location.href = 'DocumentReview_detail.aspx?Docid=' + docId;
                        window.location.href = 'DocumentUpload_detail.aspx?UpdateDocID=' + docId;

                    } else {
                        //alert('Sorry, This file being edited by another person.');
                        alert(i18next.t("alert_uploading"));
                        window.location.reload();
                    }
                },
                error: function () { alert('Error system when try to lock file.'); }
            });
            return; // Stop after handle
        }

        // --- 4. XỬ LÝ NÚT HỦY | Handle cancel button (js-cancel) ---
        const cancelButton = clickedElement.closest('.js-cancel');
        if (cancelButton) {
            e.preventDefault();
            switchToViewMode(row);
            return; //  Stop after handle
        }

        // --- 5. XỬ LÝ NÚT XEM | Handle view button (js-view) ---
        const viewButton = clickedElement.closest('.js-view');
        if (viewButton) {
            e.preventDefault();
            if (!docId) return;

            window.open('DocumentViewer.aspx?DocId=' + docId, '_blank');
            return;
        }

    });
</script>


<!--（可選）icon 小樣式，讓外觀更像工具列 -->
<style>
    td .js-edit, td .js-download, td .js-view {
        color: #6c757d;
        text-decoration: none;
    }

    td .js-edit:hover, td .js-download:hover, td .js-view:hover {
        color: #212529;
    }
</style>



