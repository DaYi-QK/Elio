<%@ Page Language="C#" AutoEventWireup="true" CodeFile="DocumentReview_list.aspx.cs" Inherits="DocumentReview_list" %>

<%@ Register Src="~/WUC_Style.ascx" TagPrefix="uc1" TagName="WUC_Style" %>
<%@ Register Src="~/WUC_BottomJs.ascx" TagPrefix="uc1" TagName="WUC_BottomJs" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title>奧林巴斯</title>
    <uc1:WUC_Style runat="server" ID="WUC_Style" />

    <!-- multi language -->
    <%--<script src="https://unpkg.com/jquery@3.6.0/dist/jquery.min.js"></script>
    <script src="https://unpkg.com/i18next@21.6.14/i18next.min.js"></script>
    <script src="https://unpkg.com/jquery-i18next@1.2.1/dist/umd/jquery-i18next.min.js"></script>
    <script src="https://unpkg.com/i18next-http-backend@1.4.5/i18nextHttpBackend.min.js"></script>--%>
    <!-- /multi language -->


    <!-- Css for page-->
    <style>
        /* Cho chuỗi cha có chiều cao đúng để flex tính toán */
        html, body, form {
            height: 100%;
        }

        .container-fluid.h-100 {
            height: 100% !important;
        }

        /* Bảo đảm các lớp bao ngoài cao 100% */
        .wrapper, .wrap-right, .card.cards.card-inner {
            height: 100%;
        }

        /* Card = cột: bộ lọc (auto) + bảng (flex:1) + footer (auto) */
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

        /* Xoá margin mặc định của table để không đẩy footer */
        .table-index {
            margin-bottom: 0;
        }

        /* Footer cố định đáy vùng card (không chạy theo số dòng) */
        .pageBox {
            flex: 0 0 auto;
            position: sticky; /* dính đáy vùng cuộn cha (card) */
            bottom: 0;
            z-index: 3;
            background: transparent;
            border-top: 1px solid #e9ecef;
            padding: .5rem .75rem;
        }

        /* header sticky dán sát mép trên (che mọi khe 1px nếu có) */
        .table-sticky thead th {
            position: sticky;
            top: -1px; /* nếu vẫn thấy line 1px thì giữ -1px, còn không thì 0 */
            z-index: 2;
            background: #F2EEEC;
        }
    </style>

    <!-- Css for 2 button | Button search -->
    <style>
        /* Base cho hai nút màu */
        .btn-blue, .btn-red {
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

        .btn-blue {
            background: #8fc0ff;
            border-color: #5ea2ff;
        }

        .btn-blue:hover {
            background: #7bb4ff;
        }

        .btn-blue:active {
            transform: translateY(1px);
        }

        .btn-red {
            background: #ef9a9a;
            border-color: #d96b6b;
        }

        .btn-red:hover {
            background: #e98989;
        }

        .btn-red:active {
            transform: translateY(1px);
        }

        .btn-blue:disabled, .btn-red:disabled {
            opacity: .6;
            cursor: not-allowed;
            transform: none;
        }

        /* Button search */
        .btn-icon {
            line-height: 1;
            padding-top: 10px
        }


        /* Button return file */
        .btn-gray {
            font-weight:bold;
            background: #EEEEEE;
            border-color: #808080;
            padding: 0px 4px;
            border-radius: 4px;
            margin-left: 5px;
            border: 2px solid black;
        }

        /* RadioButtonList (trạng thái) canh thẳng hàng, nằm ngang */
    </style>

    <!-- Css cho radio button trạng thái || Css radio status -> current not in use -->
    <style>
        /* Nhóm radio: nằm ngang, khoảng cách chuẩn */
        .rbl-status {
            display: inline-flex;
            align-items: center;
            gap: 0; /* khoảng giữa các mục 全部／待核／... */
        }

        /* Tùy biến radio cho giống hình 1 */
        .rbl-status input[type=radio] {
            -webkit-appearance: none;
            appearance: none; /* bỏ style mặc định */
            width: 18px;
            height: 18px;
            border: 2px solid #2f6cff; /* viền xanh */
            border-radius: 50%;
            background: #fff;
            position: relative;
            margin: 0; /* cách chữ bên phải */
            vertical-align: middle;
            outline: none;
        }

        .rbl-status input[type=radio]::after {
            content: "";
            position: absolute;
            top: 50%;
            left: 50%;
            width: 10px;
            height: 10px; /* chấm giữa */
            background: #2f6cff;
            border-radius: 50%;
            transform: translate(-50%,-50%) scale(0);
            transition: transform .12s ease-in-out;
        }
        
        .rbl-status input[type=radio]:checked::after {
            transform: translate(-50%,-50%) scale(1);
        }
        /* vầng sáng xanh nhạt quanh radio khi được chọn */
        .rbl-status input[type=radio]:checked {
            box-shadow: 0 0 0 6px rgba(47,108,255,.18);
        }

        .rbl-status label {
            margin: 0;
            cursor: pointer;
        }

        /* label ngay sau radio */
        .rbl-status input[type=radio] + label {
            margin: 0 20px 0 4px; /* trái 4px (chữ sát radio), phải 20px (khoảng tới radio tiếp theo) */
        }
    </style>

    <!-- Css for status in table-->
    <style>
        .status-pending {
            color: #dc3545;
            font-weight: 700;
        }
        /* 待核 紅 */
        .status-approved {
            color: #0d6efd;
            font-weight: 700;
        }
        /* 已審核 藍 */
        .status-rejected {
            color: #212529;
            font-weight: 700;
        }
        /* 退回 黑 */
    </style>

    <!-- Css modal return -->
    <style>
        .info-grid {
            display: grid;
            grid-template-columns: max-content 1fr; /* ⭐ key ở đây */
            column-gap: 10px; /* giảm gap để value sát hơn */
            row-gap: 8px;
            align-items: start;
        }

        .info-grid .label {
            min-width: 100px; /* width mặc định */
            color: #6c757d;
            font-weight: 500;
            line-height: 1.4;
            white-space: normal; /* cho xuống dòng nếu dài */
        }

        /* thêm dấu : bằng CSS → không ảnh hưởng width */
        .info-grid .label::after {
            content: " :";
        }

        .info-grid .value {
            font-weight: 600;
            word-break: break-word;
        }

        /* ⭐ KEY FIX */
        .info-grid .full-row {
            grid-column: 1 / -1; /* chiếm cả 2 cột */
            margin-top: 4px;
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

                                        <!-- 全部下拉框 || Menu file -->
                                        <div class="me-2">

                                            <asp:DropDownList ID="ddlFilterMenu" runat="server"
                                                CssClass="form-select"
                                                AutoPostBack="False"
                                                OnSelectedIndexChanged="Search"
                                                EnableViewState="true">
                                                <asp:ListItem Text="全部" Value="" data-i18n="all"/>
                                            </asp:DropDownList>

                                        </div>


                                        <%--<div class="me-2">

                                            <asp:DropDownList ID="ddlFileType" runat="server"
                                                CssClass="form-select"
                                                AutoPostBack="True"
                                                OnSelectedIndexChanged="Search"
                                                EnableViewState="true">
                                                <asp:ListItem Text="全部" Value="" data-i18n="all"/>
                                                <asp:ListItem Text=".pdf" Value=".pdf" />
                                                <asp:ListItem Text=".doc" Value=".doc" />
                                                <asp:ListItem Text=".docx" Value=".docx" />
                                                <asp:ListItem Text=".xls" Value=".xls" />
                                                <asp:ListItem Text=".xlsx" Value=".xlsx" />
                                            </asp:DropDownList>

                                        </div>--%>

                                        <!-- File type -->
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



                                        <!-- 搜尋框 || Keyword -->
                                        <div class="input-group me-2" style="max-width: 300px;">
                                            <asp:TextBox ID="txtKeyword" runat="server" CssClass="form-control" />
                                            <asp:LinkButton ID="btnSearch" runat="server"
                                                CssClass="btn btn-outline-secondary btn-icon"
                                                OnClick="Search">
                                            <i class="fa fa-search"></i>
                                            </asp:LinkButton>
                                        </div>

                                        <!-- 狀態篩選 || Status -->
                                        <%--<div class="ms-2 me-3">
                                        <asp:RadioButtonList ID="rblStatus" runat="server"
                                            RepeatLayout="Flow" RepeatDirection="Horizontal"
                                            CssClass="rbl-status"
                                            AutoPostBack="True"    
                                            OnSelectedIndexChanged="Search"
                                            OnPreRender="rblStatus_PreRender">
                                            <asp:ListItem Text="全部" Value="" Selected="True"/>
                                            <asp:ListItem Text="待核" Value="pending"/>
                                            <asp:ListItem Text="已審核" Value="approved" />
                                            <asp:ListItem Text="退回" Value="rejected"/>
                                        </asp:RadioButtonList>
                                    </div>--%>


                                        <!-- 功能按鈕 || Delete button -->
                                        <div class="ms-auto">
                                            <asp:Button ID="btnDelete" runat="server" CssClass="btn btn-red" Text="刪除" OnClick="btnDelete_Click" OnClientClick="return confirmDeleteSelected();" />
                                            <button id="btn_add" type="button" class="btn btn-blue" data-i18n="upload">文件上傳</button>
                                        </div>

                                    </div>

                                    <!-- 第二行：日期篩選 || Date filter -->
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
                                                <th scope="col" data-i18n="group">文件上傳</th>
                                                <th scope="col" data-i18n="filename">檔案名稱</th>
                                                <th scope="col" data-i18n="type">排序</th>
                                                <th scope="col" data-i18n="modified_time">上傳日期</th>
                                                <th scope="col" data-i18n="modified_by">上傳人員</th>
                                                <th scope="col" data-i18n="state">狀態</th>
                                            </tr>
                                        </thead>
                                        <!-- 表身資料 -->
                                        <tbody>
                                            <asp:PlaceHolder ID="phNoData" runat="server" Visible="false">
                                                <tr>
                                                    <td colspan="7" class="text-center text-muted py-4">無資料 (No Data)</td>
                                                </tr>
                                            </asp:PlaceHolder>

                                            <asp:Repeater ID="rptDocs" runat="server">
                                                <ItemTemplate>
                                                    <tr>
                                                        <!-- checkbox: value = Doc_ID để thao tác xóa/hàng loạt | Checkall -->
                                                        <td>
                                                            <input name="chkDelete" type="checkbox" class="row-check" value='<%# Eval("Doc_ID") %>' />
                                                        </td>

                                                        <!-- 分類名稱 (từ dk_Menu.Menu_Name) -->
                                                        <td data-i18n='<%# "menu_" + Eval("Doc_MenuId") %>'>
                                                            <%# Eval("Menu_Name") %>

                                                        </td>

                                                        <!-- 檔案名稱: click để下載/預覽 (sau này backend build url theo DocVersion_ID hoặc Doc_ID) -->
                                                        <%--<td>

                                                            <%# Eval("DocVersion_UploadedBy").ToString() == af_Account
                                                                    && Eval("StatusText").ToString() == "pending"
                                                            ? $"<a href='DocumentUpload_detail.aspx?UpdateDocID={Eval("Doc_ID")}'>{Eval("Doc_FileName")}</a>"
                                                            : Eval("Doc_FileName") %>

                                                        </td>--%>
                                                        <td>
                                                             <%# Eval("Doc_FileName") %>
                                                        </td>

                                                        <!-- 排序 -->
                                                        <td><%# Eval("Doc_Sort") %></td>

                                                        <!-- 上傳日期 (DocVersion_UploadedAt | format yyyy/MM/dd HH:mm:ss) -->
                                                        <td><%# string.Format("{0:yyyy/MM/dd HH:mm:ss}", Eval("DocVersion_UploadedAt")) %></td>

                                                        <!-- 上傳人員 -->
                                                        <td>
                                                            <%# Eval("UploadedByName") %>
                                                            (<%# Eval("DocVersion_UploadedBy") %>)
                                                        </td>

                                                        <!-- 狀態 -->
                                                        <td>
                                                            <span class='<%# Eval("StatusCss") %> js-status'  style="cursor: pointer"
                                                                data-docid='<%# Eval("Doc_ID") %>'
                                                                data-i18n='<%# "status." + Eval("StatusText") %>'>
                                                            </span>

                                                            <%--button withdraw -> just show for owner--%>
                                                            <%# Eval("DocVersion_UploadedBy").ToString() == af_Account
                                                                && Eval("StatusText").ToString() == "pending"
                                                                ? $"<span class='btn-gray js-getback' data-docid='{Eval("Doc_ID")}' " +
                                                                $"data-i18n='getback' style='cursor: pointer'>抽單</span>"
                                                                : "" %>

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
                                            <%--<asp:ListItem Text="1" Value="1" />--%>

                                            <asp:ListItem Text="10" Value="10" />
                                            <asp:ListItem Text="50" Value="50" />
                                            <asp:ListItem Text="100" Value="100" />
                                        </asp:DropDownList>
                                        <span class="align-middle" data-i18n="perpage">筆</span>
                                    </div>

                                    <nav aria-label="Page navigation example">
                                        <ul class="pagination pagination-sm mb-0">
                                            <asp:Literal ID="Lit_DocumentPage" runat="server"></asp:Literal>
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

    <!-- 退回 狀態 彈窗 || Modal return preview -->
    <div class="modal fade" id="auditModal" data-bs-backdrop="static" data-bs-keyboard="false" tabindex="-1" aria-hidden="true">
        <div class="modal-dialog modal-dialog-centered">
            <div class="modal-content">
                <div class="modal-body py-4">
                    <div class="container-fluid">
                        <div class="info-grid">
                            <div class="label" data-i18n="filename">Tên tệp</div>
                            <div class="value" id="amFile"></div>

                            <div class="label" data-i18n="reviewer">Người phê duyệt</div>
                            <div class="value" id="amReviewer"></div>

                            <div class="label" data-i18n="newstatus">Trạng thái</div>
                            <div class="value fw-bold text-warning" id="amStatus"></div>

                            <div class="label" data-i18n="content">Nội dung</div>
                            <div class="value full-row">
                                <textarea id="amNote" class="form-control" rows="6"></textarea>
                            </div>
                        </div>

                        <div class="text-center mt-3">
                            <button type="button" data-i18n="close" class="btn btn-outline-secondary px-4" data-bs-dismiss="modal">關閉</button>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>

    
</body>
</html>

<uc1:WUC_BottomJs runat="server" ID="WUC_BottomJs" />


<!-- 1. Thư viện phụ thuộc (ĐẶT SAU WUC_BottomJs) -->
<script src="https://unpkg.com/i18next@21.6.14/i18next.min.js"></script>
<script src="https://unpkg.com/jquery-i18next@1.2.1/dist/umd/jquery-i18next.min.js"></script>
<script src="https://unpkg.com/i18next-http-backend@1.4.5/i18nextHttpBackend.min.js"></script>
<!-- Bootstrap JS phải đặt sau cùng của nhóm thư viện -->
<script src="https://cdn.jsdelivr.net/npm/bootstrap@4.6.2/dist/js/bootstrap.min.js"></script>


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


<!-- Language | event status | add | search | withdraw -->
<script>
    $(document).ready(function () {
        console.log("=== Khởi động hệ thống với jQuery: " + $.fn.jquery + " ===");

        // --- I. KHỞI TẠO ĐA NGÔN NGỮ (i18n) || Multi Language ---
        var savedLang = (document.cookie.match(new RegExp('(^| )lang=([^;]+)')) || [])[2] || "en";

        i18next.use(i18nextHttpBackend).init({
            lng: savedLang,
            debug: false,
            fallbackLng: 'en',
            backend: { loadPath: 'locales/{{lng}}/DocumentReview_list.json' }
        }, function (err, t) {
            if (typeof jqueryI18next !== 'undefined') {
                jqueryI18next.init(i18next, $);
                updateContent();
            }
        });

        function updateContent() {
            $('[data-i18n]').localize();
            // Xử lý nút xóa (Sửa lỗi ID mangled của ASP.NET)
            $('[id*="btnDelete"]').val(i18next.t('delete'));
            $('[id*="txtKeyword"]').attr('placeholder', i18next.t('search'));
        }

        // --- II. XỬ LÝ CLICK RÚT ĐƠN (js-getback) || Handle withdraw (抽單) ---
        $(document).off('click', '.js-getback').on('click', '.js-getback', function (e) {
            e.preventDefault();
            e.stopPropagation();
            e.stopImmediatePropagation();

            var docID = $(this).data('docid');
            console.log("Đang click Rút đơn ID:", docID);

            // check quyền (sử dụng quyền edit)
            checkPerm("DocumentReview_list.aspx", 3).then(function (allowed) {
                if (allowed) // nếu có quyền
                {

                    var confirmMsg = "Bạn có chắc chắn muốn rút đơn này?";

                    if (typeof i18next !== 'undefined' && i18next.isInitialized) {
                        confirmMsg = i18next.t('confirm_getback') || confirmMsg;
                    }

                    if (confirm(confirmMsg)) {
                        $.ajax({
                            type: "POST",
                            //url: window.location.pathname + "/GetBackFile",
                            url: "DocumentReview_list.aspx/GetBackFile",
                            data: JSON.stringify({ data: docID.toString() }),
                            contentType: "application/json; charset=utf-8",
                            dataType: "json",
                            success: function (res) {
                                if (res.d === "2")
                                {
                                    //alert("Tệp này đã được duyệt, do đó không thể trả lại được nữa");
                                    alert(i18next.t("was_approve"));
                                    location.reload();
                                }
                                else if (res.d === "1") {
                                    alert(i18next.t("alert_success"));
                                    location.reload();
                                } else {
                                    alert(i18next.t("alert_fail"));

                                }
                            },
                            error: function (xhr) {
                                console.error("Error AJAX:", xhr.responseText);
                                alert("Error to connect server!");
                            }
                        });
                    }
                }
                else alert(i18next.t("alert.notallow"));
            });

            
            return false;
        });

        // --- III. CÁC XỬ LÝ KHÁC (Status, Add, Search) || Event handle for search - add - status ---
        $(document).on('click', '.js-status', function () {
            var id = $(this).data('docid');
            var lan = $(this).data('i18n');
            if (lan === "status.return") {
                $('#auditModal').modal('show');
                // Call ajax
                $.ajax({
                    type: "POST",
                    url: "DocumentReview_list.aspx/GetReturnDetails",
                    data: JSON.stringify({ docId: id }),
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (response) {
                        var data = JSON.parse(response.d);

                        // Fill data to modal
                        $('#amFile').text(data.filename);
                        $('#amReviewer').text(data.reviewer);
                        var status = data.returnstatus;
                        $('#amStatus').text(i18next.t("status." + status));
                        $('#amNote').text(data.content);
                    },
                    error: function (xhr, status, error) {
                        alert("Error load data -> Code: " + error);
                        $('#auditModal').modal('hide'); // hide modal if error
                    }
                });

            } else if (lan === "status.pending") {
                if (!id) return;
                checkPerm("DocumentReview_list.aspx", 6).then(function (allowed) {
                    if (allowed) window.location.href = "DocumentReview_detail.aspx?DocId=" + encodeURIComponent(id);
                    else alert(i18next.t("alert.notallow"));
                });
            }
        });

        $('#btn_add').on('click', function (e) {
            e.preventDefault();
            checkPerm("DocumentReview_list.aspx", 7).then(function (allowed) {
                if (allowed) window.location.href = "DocumentUpload_detail.aspx";
                else alert(i18next.t("alert.notallow")); 
            });
        });
    });

    // Permission helper
    function checkPerm(menu, action) {
        return $.ajax({
            type: "POST",
            url: "dashboard.aspx/CheckPermissions",
            data: JSON.stringify({ postData: { menu: menu, action: action } }),
            contentType: "application/json; charset=utf-8",
            dataType: "json"
        }).then(function (res) {
            return res && res.d === "1";
        }, function () { return false; });
    }
</script>


<%--i18n cho các radio -> hiện tại ko dùng vì chỉ hiện mỗi pending--%>
<%--<script>
    (function () {
        function translateRbl() {
            var root = document.getElementById('<%= rblStatus.ClientID %>');
            if (!root) return;

            // Mỗi item do WebForms render: <span data-i18n-key="..."><input ...><label ...>...</label></span>
            var wraps = root.querySelectorAll('span[data-i18n-key]');
            wraps.forEach(function (wrap) {
                var key = wrap.getAttribute('data-i18n-key');
                var label = wrap.querySelector('label');
                if (!label || !key) return;

                if (window.i18next && i18next.isInitialized) {
                    label.textContent = i18next.t(key);
                } else if (window.i18next) {
                    // chưa init xong: gắn data-i18n lên label để lần localize() sau tự áp
                    label.setAttribute('data-i18n', key);
                } else {
                    // fallback thủ công (nếu bạn test chưa bật i18next)
                    var map = {
                        'all': '全部',
                        'pending': '待核',
                        'approved': '已審核',
                        'rejected': '退回'
                    };
                    label.textContent = map[key] || label.textContent;
                }
            });
        }

        // chạy sau DOM ready
        document.addEventListener('DOMContentLoaded', function () {
            if (window.i18next) {
                // đảm bảo chạy SAU khi i18next init
                if (i18next.isInitialized) translateRbl();
                else i18next.on('initialized', translateRbl);
            } else {
                translateRbl();
            }
        });
    })();
</script>--%>



<!-- 搜尋功能 || txtSearch -->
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

<!-- 打勾框 全選/單選  || checkall -->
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

<!-- Event Delete  -->
<script>
    function getSelectedIds() {
        return Array.from(document.querySelectorAll('tbody input[name="chkDelete"]:checked'))
            .map(el => el.value);
    }
    function confirmDeleteSelected() {
        const ids = getSelectedIds();
        if (ids.length === 0)
        {
            //alert('請先選擇要刪除的項目');
            alert(i18next.t("alert.deleteselect"));
            return false;
        }
        //return confirm('確定要刪除選擇的項目嗎？');
        return confirm(i18next.t("alert.confirmdelete"));
    }
</script>


<!-- 啟用狀態切換 -->
<%--<script>
    document.addEventListener('change', function (e) {
        if (e.target.classList.contains('toggle-iswork')) {
            const isWork = e.target.checked ? 1 : 2;
        }
    });
</script>--%>


<!-- 退回 彈窗邏輯 // chuyển color text cho trạng thái khác -->
<%--<script>
    // 點「狀態」開窗並帶入資料
    document.addEventListener('click', function (e) {
        const el = e.target.closest('.js-audit-detail');
        if (!el) return;

        // 讀取 data-* 當作變數
        const file = el.dataset.file || '';
        const reviewer = el.dataset.reviewer || '';
        const status = el.dataset.status || '';
        const note = el.dataset.note || '';

        // 狀態顏色：退回=紅、已審核=藍、待核=灰（可自行調整）
        const statusClass =
            status === '退回' ? 'text-danger' :
                status === '已審核' ? 'text-primary' :
                    'text-secondary';

        // 填入到 Modal
        document.getElementById('amFile').textContent = file;
        document.getElementById('amReviewer').textContent = reviewer;

        const amStatus = document.getElementById('amStatus');
        amStatus.textContent = status;
        amStatus.className = 'fw-bold ' + statusClass; // 保留粗體 + 顏色

        document.getElementById('amNote').value = note;

        // 顯示 Modal
        const modal = new bootstrap.Modal(document.getElementById('auditModal'));
        modal.show();
    });
</script>--%>
