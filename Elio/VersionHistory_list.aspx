<%@ Page Language="C#" AutoEventWireup="true" CodeFile="VersionHistory_list.aspx.cs" Inherits="VersionHistory_list" %>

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
                                        <%--<asp:DropDownList ID="ddlDepartment" runat="server"
                                            CssClass="form-select"
                                            AutoPostBack="True"
                                            OnSelectedIndexChanged="Search"
                                            EnableViewState="true">
                                        </asp:DropDownList>--%>

                                        <asp:DropDownList ID="ddlFilterMenu" runat="server"
                                            CssClass="form-select"
                                            AutoPostBack="False"
                                            OnSelectedIndexChanged="Search"
                                            EnableViewState="true">
                                            <asp:ListItem Text="全部" Value="" data-i18n="all"/>
                                        </asp:DropDownList>

                                    </div>



                                    <div class="me-2">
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
                                        <asp:TextBox ID="txtKeyword" runat="server" CssClass="form-control" placeholder=""/>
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
                                        <div class="col-auto px-0">
                                            <span class="mx-1">～</span>
                                        </div>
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
                                            <th scope="col" data-i18n="date">日期</th>
                                            <th scope="col" data-i18n="user">人員</th>
                                            <th scope="col" data-i18n="status">狀態</th>
                                            <th scope="col" data-i18n="version">版本</th>
                                        </tr>
                                    </thead>

                                    <!-- 表身資料 -->
                                    <tbody>
                                        <asp:PlaceHolder ID="phNoData" runat="server" Visible="false">
                                            <tr>
                                                <td colspan="7" class="text-center text-muted py-4">無資料 - No data</td>
                                            </tr>
                                        </asp:PlaceHolder>

                                        <asp:Repeater ID="rptDocs" runat="server">
                                            <ItemTemplate>
                                                <tr>
                                                    <!-- checkbox: value = Doc_ID -> check to delete -->
                                                    <td>
                                                        <input type="checkbox" class="row-check" value='<%# Eval("DocRecord_DocID") %>' />
                                                    </td>

                                                    <!-- 分類名稱 (từ dk_Menu.Menu_Name) -->
                                                    <td  data-i18n='<%# "menu_" + Eval("DocRecord_MenuId") %>'><%# Eval("Menu_Name") %></td>

                                                    <!-- 檔案名稱: click để下載/預覽 (sau này backend build url theo DocVersion_ID hoặc Doc_ID) -->
                                                    <td>
                                                        <%# Eval("DocRecord_FileName") %>
                                                    </td>

                                                    <!-- 排序 -->
                                                    <td><%# Eval("DocRecord_Sort") %></td>

                                                    <td><%# string.Format("{0:yyyy/MM/dd HH:mm:ss}", Eval("DocRecord_CreatedAt")) %></td>

                                                    <!-- 上傳人員 -->
                                                    <td>
                                                        <%# Eval("CreatedByName") %>
                                                        (<%# Eval("DocRecord_CreatedBy") %>)
                                                    </td>

                                                    <!-- 狀態 -->
                                                    <td class="text-nowrap">
                                                        <span class='js-status js-action-history text-primary fw-bold'
                                                            data-docid='<%# Eval("DocRecord_DocID") %>'
                                                            data-filename='<%# Eval("DocRecord_FileName") %>'
                                                            data-i18n="<%# "recordstatus." + Eval("ActionText") %>"
                                                            style="cursor:pointer"
                                                            >
                                                            <%# Eval("ActionText") %></span>
                                                    </td>

                                                    <td>
                                                        <a href="#" class="text-primary fw-bold js-version-history"
                                                            data-docid='<%# Eval("DocRecord_DocID") %>'
                                                            data-filename='<%# Eval("DocRecord_FileName") %>'>
                                                            <%# Eval("DocRecord_VersionNo") %>

                                                        </a>
                                                    </td>

                                                </tr>
                                            </ItemTemplate>
                                        </asp:Repeater>
                                    </tbody>
                                </table>
                            </div>

                            <!-- 頁碼 start -->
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
                                        <asp:Literal ID="Lit_VersionPage" runat="server"></asp:Literal>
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

<!-- 版本紀錄 彈窗 | Version moal-->
<div class="modal fade" id="versionModal" data-bs-backdrop="static" data-bs-keyboard="false" tabindex="-1" aria-hidden="true">
  <div class="modal-dialog modal-dialog-centered  modal-lg">
    <div class="modal-content">

      <div class="modal-body py-4">
        <div class="container-fluid">

          <!-- 檔案主標題（置中） -->
          <h5 id="vmFileTitle" class="text-center fw-bold mb-3">五大操作手冊</h5>

          <!-- 小題＋分隔線 -->
          <div class="d-flex align-items-center text-danger mb-2">
            <i class="far fa-clock me-2"></i>
            <span class="fw-semibold" data-i18n="recordversion">版本紀錄</span>
          </div>
          <hr class="mt-0 mb-3" />

          <!-- 表格 -->
          <div class="table-responsive">
            <table class="table table-sm align-middle mb-2">
              <thead>
                <tr>
                  <th style="width:20%" data-i18n="user">人員</th>
                  <th style="width:40%" data-i18n="filename">檔案名稱</th>
                  <th style="width:25%" data-i18n="datetime">日期與時間</th>
                  <th style="width:15%" data-i18n="version">版本</th>
                </tr>
              </thead>
              <tbody id="vmTbody">

              </tbody>
            </table>
          </div>

          <!-- 頁碼 -->
          <nav class="mt-2">
              <ul id="vmPagination" class="pagination pagination-sm justify-content-center mb-0">
                   <!-- JavaScript Fill content -->
              </ul>
          </nav>

          <!-- 底部按鈕 -->
          <div class="text-center mt-3">
            <button type="button" class="btn btn-outline-secondary px-4" data-bs-dismiss="modal" data-i18n="close">關閉</button>
          </div>
        </div>
      </div>

    </div>
  </div>
</div>


<!-- Action modal -->
<div class="modal fade" id="actionModal" data-bs-backdrop="static" data-bs-keyboard="false" tabindex="-1" aria-hidden="true">
  <div class="modal-dialog modal-dialog-centered modal-lg">
    <div class="modal-content">
      <div class="modal-body py-4">
        <div class="container-fluid">

          <!-- 主標題 -->
          <h5 id="vmFileTitle2" class="text-center fw-bold mb-3">...</h5>

          <!-- 上方說明 -->
          <div class="small text-muted mb-1">
            <span data-i18n="uploadby">上傳人</span>：
              <span id="vmUploader2" class="text-dark">...</span>
          </div>
          <div class="small text-muted mb-2">
            <span data-i18n="datetime">上傳日期</span>：
              <span id="vmUploadTime2" class="text-dark">...</span>
          </div>

            <!-- Hàng chọn ngày -->
            <div class="row g-2 align-items-center mb-2">
                <div class="col">
                    <input type="date" id="vmStartDate" class="form-control" placeholder="mm/dd/yyyy" />
                </div>
                <div class="col-auto px-0">～</div>
                <div class="col">
                    <input type="date" id="vmEndDate" class="form-control" placeholder="mm/dd/yyyy" />
                </div>
            </div>


          <hr class="mt-0 mb-3" />

          <!-- 表格 -->
          <div class="table-responsive">
            <table class="table table-sm align-middle mb-2">
              <thead>
                <tr>
                  <th style="width:25%" data-i18n="user">人員</th>
                  <th style="width:45%" data-i18n="datetime">日期與時間</th>
                  <th style="width:15%" data-i18n="version">版本</th>
                  <th style="width:15%" data-i18n="status">狀態</th>
                </tr>
              </thead>
              <tbody id="vmTbody2">
                <!-- JavaScript fill content -->
              </tbody>
            </table>
          </div>

          <!-- 分頁 -->
          <nav class="mt-2">
            <ul id="vmPagination2" class="pagination pagination-sm justify-content-center mb-0">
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
                loadPath: 'locales/{{lng}}/VersionHistory_list.json'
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



<!-- 搜尋功能 || Search -->
<script>
    // 點擊 Enter 搜尋
    $(document).ready(function () {
        $("#searchTxt").keypress(function (e) {
            var key = window.event ? e.keyCode : e.which;
            if (key == 13) {
                $("#searchBtn").click();
                return false;
            }
        });
    });
</script>

<!-- 打勾框 全選/單選 || Check all -->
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

        $('#<%= ddlFilterMenu.ClientID %>').on('change', function () {
        var url = new URL(window.location.href);
        url.searchParams.set('menu', $(this).val());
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


<!-- Open Version modal  | Version history -->
<script>
    $(document).ready(function () {
        const MODAL_PAGE_SIZE = 5; // page size -> can set more or less to show data in modal
        var versionModal = new bootstrap.Modal(document.getElementById('versionModal'));

        // Call ajax to get version data
        function fetchVersionHistoryPage(docId, page) {
            $('#vmTbody').html('<tr><td colspan="3" class="text-center text-muted">正在載入...</td></tr>');
            $('#vmPagination').empty();

            $.ajax({
                type: "POST",
                url: "VersionHistory_list.aspx/GetVersionHistory",
                data: JSON.stringify({
                    docId: docId.toString(),
                    page: page,
                    pageSize: MODAL_PAGE_SIZE
                }),
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (response) {

                    var payload = response.d;
                    if (!payload) {
                        console.error("Payload from server is null or undefined.", response);
                        $('#vmTbody').html('<tr><td colspan="3" class="text-center text-danger">讀取失敗，資料格式錯誤</td></tr>');
                        return;
                    }

                    // Get data
                    var versions = payload.Versions || payload.versions || [];
                    var totalRecords = payload.TotalRecords || payload.totalRecords || 0;

                    // Use for debug Console (F12)
                    console.log('Total records received:', totalRecords);

                    var $tbody = $('#vmTbody');
                    $tbody.empty();

                    if (versions && versions.length > 0) {
                        // Nếu ko muốn check quyền thì dùng đoạn này
                        //$.each(versions, function (i, version) {
                        //    var rowHtml = '<tr>' +
                        //        '<td>' + (version.UploaderName || '') + '</td>' +
                        //        '<td> <a class="js-view" href="DocumentViewer.aspx?DocId=' + version.DocID + '" target="_blank">' + (version.FileName || '') + '</a></td>' +
                        //        '<td>' + (version.UploadTime || '') + '</td>' +
                        //        '<td class="text-danger fw-bold">' + (version.VersionNo || '') + '</td>' +

                        //        '</tr>';
                        //    $tbody.append(rowHtml);
                        //});

                        // Nếu muốn check quyền thì dùng đoạn này
                        $.each(versions, function (i, version) {
                            var versionDocId = version.DocID || version.docID || version.docId || '';
                            var viewUrl = 'DocumentViewer.aspx?DocId=' + encodeURIComponent(versionDocId);

                            var $tr = $('<tr/>');

                            $tr.append(
                                $('<td/>').text(version.UploaderName || '')
                            );

                            $tr.append(
                                $('<td/>').append(
                                    $('<a/>', {
                                        href: '#',
                                        class: 'js-view text-primary',
                                        text: version.FileName || ''
                                    })
                                        .attr('data-docid', versionDocId)
                                        .attr('data-url', viewUrl)
                                )
                            );

                            $tr.append(
                                $('<td/>').text(version.UploadTime || '')
                            );

                            $tr.append(
                                $('<td/>', {
                                    class: 'text-danger fw-bold',
                                    text: version.VersionNo || ''
                                })
                            );

                            $tbody.append($tr);
                        });
                        buildVersionPagination(totalRecords, page, docId);
                    } else {
                        $tbody.html('<tr><td colspan="3" class="text-center text-muted">無版本紀錄</td></tr>');
                    }
                },
                error: function (xhr, status, error) {
                    $('#vmTbody').html('<tr><td colspan="3" class="text-center text-danger">讀取失敗，請重試</td></tr>');
                }
            });
        }

        // Buil pagination button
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

        // Event click to version in table list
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

        // Event click to pagination button in action modal
        $(document).on('click', '#vmPagination a', function (e) {
            e.preventDefault();
            var $link = $(this);
            var page = parseInt($link.data('page'));
            var docId = parseInt($link.data('docid'));
            if ($link.parent().hasClass('active')) return;
            fetchVersionHistoryPage(docId, page);
        });
    });


    // check quyền xem nội dung phiên bản cũ
    $(document).off('click', '.js-view').on('click', '.js-view', function (e) {
        e.preventDefault();
        e.stopPropagation();

        var $link = $(this);

        // Dùng attr để giữ DocID dạng string, tránh jQuery tự convert số
        var docId = ($link.attr('data-docid') || '').trim();
        var viewUrl = ($link.attr('data-url') || '').trim();

        if (!docId || !viewUrl || viewUrl === '#') {
            console.error('Missing DocID or viewUrl.', {
                docId: docId,
                viewUrl: viewUrl
            });
            alert('Không tìm thấy mã file.');
            return false;
        }

        // Tránh user double click gọi AJAX nhiều lần
        if ($link.data('checking') === true) {
            return false;
        }

        $link.data('checking', true);

        let postData = {
            menu: "VersionHistory_list.aspx",
            action: 3
        };

        $.ajax({
            type: "POST",
            url: "dashboard.aspx/CheckPermissions",
            data: JSON.stringify({ postData: postData }),
            contentType: "application/json; charset=utf-8",
            dataType: "json",

            success: function (result) {
                if (result && result.d == "1") {
                    // Chỉ mở tab mới SAU KHI có quyền
                    var opened = window.open(viewUrl, '_blank');

                    // Nếu browser chặn popup thì báo cho user
                    if (!opened) {
                        alert('Trình duyệt đã chặn mở tab mới. Vui lòng cho phép popup hoặc mở lại.');
                    }
                } else {
                    // Không có quyền thì chỉ alert, không mở tab nào
                    alert(i18next.t('alert_notallow', {
                        defaultValue: '無權限！'
                    }));
                }
            },

            error: function (xhr) {
                console.error('Check permission error:', xhr.responseText || xhr);
                alert('Check permission failed.');
            },

            complete: function () {
                $link.data('checking', false);
            }
        });

        return false;
    });

</script>



<!-- Open action modal  | Status -->
<script>
    $(document).ready(function () {
        const MODAL_PAGE_SIZE = 5; // pagesize
        var actionModal = new bootstrap.Modal(document.getElementById('actionModal'));

        // ✅ BẮT BUỘC: khởi tạo để tránh undefined
        var currentDocId = null;
        var actionFilter = {
            startDate: null,
            endDate: null
        };

        $('#vmStartDate, #vmEndDate').on('change', function () {
            if (!currentDocId) return;

            actionFilter.startDate = $('#vmStartDate').val() || null; // yyyy-MM-dd
            actionFilter.endDate = $('#vmEndDate').val() || null;

            // Gọi lại trang 1 với điều kiện mới
            fetchActionHistoryPage(currentDocId, 1);
        });

        // Call ajax to get action history
        function fetchActionHistoryPage(docId, page) {
            $('#vmTbody2').html('<tr><td colspan="3" class="text-center text-muted">正在載入...</td></tr>');
            $('#vmPagination2').empty();
            $('#vmUploader2').text('...');
            $('#vmUploadTime2').text('...');

            console.log(docId);

            $.ajax({
                type: "POST",
                url: "VersionHistory_list.aspx/GetActionHistory",
                data: JSON.stringify({
                    docId: docId.toString(),
                    page: page,
                    pageSize: MODAL_PAGE_SIZE,
                    startDate: actionFilter.startDate || null,
                    endDate: actionFilter.endDate || null
                }),
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (response) {

                    var payload = response.d;

                    console.log("totalRecords:", payload.TotalRecords || payload.totalRecords);
                    console.log("actions.length:", (payload.Actions || payload.actions || []).length);

                    if (!payload) {
                        console.error("Payload from server is null or undefined.", response);
                        $('#vmTbody2').html('<tr><td colspan="3" class="text-center text-danger">讀取失敗，資料格式錯誤</td></tr>');
                        return;
                    }

                    // 2. Get data in header
                    var headerInfo = payload.HeaderInfo || payload.headerInfo;
                    if (headerInfo) {
                        $('#vmUploader2').text(headerInfo.LatestUploader || 'N/A');
                        $('#vmUploadTime2').text(headerInfo.LatestUploadDate || 'N/A');
                        console.log(headerInfo.LatestUploader);
                        console.log(headerInfo.LatestUploadDate);

                    }


                    // Getdata from payload
                    var actions = payload.Actions || payload.actions || [];
                    var totalRecords = payload.TotalRecords || payload.totalRecords || 0;

                    // Thêm dòng này để debug trong Console (F12)
                    console.log('Total records received:', totalRecords);

                    var $tbody = $('#vmTbody2');
                    $tbody.empty();

                    if (actions && actions.length > 0) {
                        $.each(actions, function (i, action) {
                            var rowHtml = '<tr>' +
                                '<td>' + (action.UploaderName || '') + '</td>' +
                                '<td>' + (action.UploadTime || '') + '</td>' +
                                '<td>' + (action.VersionNo || '') + '</td>' +
                                '<td class="text-danger fw-bold" data-i18n="recordstatus.'+ action.Action+'">' + (action.Action || '') + '</td>' +

                                '</tr>';
                            $tbody.append(rowHtml);
                        });

                        // Call i18next to update language of status
                        if (typeof i18next !== 'undefined') {
                            $('#vmTbody2').localize();
                            $('#vmUploader2').localize();
                            $('#vmUploadTime2').localize();
                        }

                        buildActionPagination(totalRecords, page, docId);
                    } else {
                        $tbody.html('<tr><td colspan="3" class="text-center text-muted">無版本紀錄</td></tr>');
                    }
                },
                error: function (xhr, status, error) {
                    $('#vmTbody2').html('<tr><td colspan="3" class="text-center text-danger">讀取失敗，請重試</td></tr>');
                }
            });
        }

        // Build pagination of action modal
        function buildActionPagination(totalRecords, currentPage, docId) {
            var $pagination = $('#vmPagination2');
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

        // Event click to status in table list
        $(document).on('click', '.js-action-history', function (e) {
            e.preventDefault();
            var $link = $(this);
            var docId = $link.data('docid');
            var fileName = $link.data('filename');


            if (!docId) return;

            currentDocId = docId;              
            $('#vmStartDate').val('');         
            $('#vmEndDate').val('');
            actionFilter.startDate = null;     
            actionFilter.endDate = null;

            $('#vmFileTitle2').text(fileName || '版本紀錄');
            actionModal.show();
            fetchActionHistoryPage(docId, 1);
        });

        // Event click pagination button in action modal
        $(document).on('click', '#vmPagination2 a', function (e) {
            e.preventDefault();
            var $link = $(this);
            var page = parseInt($link.data('page'));
            var docId = parseInt($link.data('docid'));
            if ($link.parent().hasClass('active')) return;
            fetchActionHistoryPage(docId, page);
        });
    });
</script>


