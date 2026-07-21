<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Demo_A.aspx.cs" Inherits="Demo_A" %>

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

    <!--css page-->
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


        /* Bọc bảng + footer chung một khối để footer cố định ở đáy khối */
        .tableFootGrid {
            display: grid;
            grid-template-rows: 1fr auto; /* 1fr: vùng cuộn, auto: footer */
            height: 100%;
            min-height: 0; /* rất quan trọng để phần 1fr co/giãn đúng */
        }

        /* Vùng cuộn cho bảng */
        .table-wrapper {
            overflow-y: auto;
            min-height: 0; /* không để min-height lớn cản trở co/giãn */
            max-height: none;
            position: relative;
            background: #F2EEEC; /* cho đồng bộ với trang trên */
        }

        /* Thead sticky như trang NotifySettings */
        .table-sticky thead th {
            position: sticky;
            top: 0;
            z-index: 10;
            background: #F2EEEC;
            background-clip: padding-box;
            border-bottom: 0;
        }

            .table-sticky thead th::after {
                content: "";
                position: absolute;
                left: 0;
                right: 0;
                bottom: 0;
                height: 2px;
                background: #ddd;
                pointer-events: none;
            }

        /* Footer của bảng (bỏ sticky cũ) */
        .pageBox {
            position: static; /* bỏ sticky */
            padding: .5rem .75rem;
            z-index: 10;
            background: #F2EEEC;
            border-top: 1px solid #ddd;
        }

            /* (tuỳ chọn) tinh gọn nút trang */
            .pageBox .pagination .page-link {
                padding: .25rem .5rem;
            }

        /* Xoá hoặc ghi đè những giới hạn cũ để khối grid làm việc chuẩn */
        .table-index-h {
            /* bỏ các dòng cũ:
     min-height: 400px;
     max-height: 500px;
     overflow-y: auto;
  */
            min-height: 0 !important;
            max-height: none !important;
            /*overflow: visible !important;*/
            border-top: none !important;
            margin-top: 0 !important;
            padding-top: 0 !important;
        }

        #ddlStatus {
    cursor:pointer;
}
    </style>


    <!--css button-->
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


    <!--css modal-->
    <style>
        .detail-modal-overlay {
    position: fixed;
    inset: 0;
    background: rgba(0, 0, 0, 0.6);
    display: flex;
    align-items: center;
    justify-content: center;
    z-index: 1000;
}

.detail-modal-content {
    background: white;
    padding: 24px 28px;
    border-radius: 12px;
    box-shadow: 0 5px 15px rgba(0,0,0,.3);
    width: min(72vw, 760px);
    font-size: 1rem;
}

.detail-modal-body {
    margin-bottom: 20px;
}

/* ===== Khối text phía trên ===== */
.detail-top-grid {
    display: grid;
    grid-template-columns: 1fr 1fr;
    gap: 24px;
}

.detail-col {
    display: flex;
    flex-direction: column;
}

.detail-row {
    display: flex;
    align-items: flex-start;
    margin-bottom: 14px;
    line-height: 1.6;
}

.detail-label {
    flex-shrink: 0;
    width: 130px;
    color: #6c757d;
}

.detail-value {
    font-weight: 500;
    color: #333;
    word-break: break-word;
}

.text-blue {
    color: #007bff;
    font-weight: bold;
}

.text-red {
    color: #dc3545;
    font-weight: bold;
}

.detail-separator {
    margin: 22px 0;
    border-color: #bfbfbf;
}

/* ===== Khối ảnh phía dưới ===== */
.detail-image-grid {
    display: grid;
    grid-template-columns: 1fr 1fr;
    gap: 24px;
}

.detail-image-col {
    display: flex;
    flex-direction: column;
}

.detail-image-label {
    margin-bottom: 10px;
    color: #6c757d;
    font-weight: 500;
}

.detail-image-box {
    height: 220px;
    border: 1px solid #dcdcdc;
    border-radius: 10px;
    background: #fafafa;
    display: flex;
    align-items: center;
    justify-content: center;
    overflow: hidden;
    position: relative;
    padding: 10px;
    box-sizing: border-box;
}

.detail-preview-image {
    max-width: 100%;
    max-height: 100%;
    width: auto;
    height: auto;
    object-fit: contain;
    display: none;
}

.detail-image-empty {
    color: #999;
    font-size: 14px;
    text-align: center;
}

.detail-modal-footer {
    text-align: center;
}
    </style>



</head>
<body>
    <form id="form1" runat="server">

        <asp:ScriptManager ID="ScriptManager1" runat="server" EnablePageMethods="true"></asp:ScriptManager>

        <div class="container-fluid h-100 d-flex flex-column p-0">
            <article class="wrapper">
                <div class="wrap-right">
                    <div class="card cards card-inner">
                        <div class="card-body p-0">
                            <div class="container-fluid h-100 d-flex flex-column p-0">

                                <!-- 功能執行區 -->
                                <div class="row my-3">
                                    <!-- 第一行：下拉 + 搜尋 + 功能鈕 -->
                                    <div class="col-12 d-flex flex-wrap align-items-center mb-2">

                                        <!-- 狀態下拉 | Dropdown Status -->
                                        <div class="me-2">
                                            <asp:DropDownList ID="ddlStatus" runat="server" ClientIDMode="Static"
                                                CssClass="form-select" AutoPostBack="true"
                                                OnSelectedIndexChanged="FilterChanged">
                                                <asp:ListItem Text="狀態" Value=""  data-i18n="status"></asp:ListItem>
                                                <asp:ListItem Text="待處理" Value="0" data-i18n="pending"></asp:ListItem>
                                                <asp:ListItem Text="已到達" Value="1" data-i18n="arrived"></asp:ListItem>
                                                <asp:ListItem Text="已收貨" Value="2" data-i18n="received"></asp:ListItem>
                                                <asp:ListItem Text="已離開" Value="3" data-i18n="leave"></asp:ListItem>
                                            </asp:DropDownList>
                                        </div>

                                        <!-- 搜尋框 | Search box -->
                                        <div class="input-group me-2" style="max-width: 300px;">
                                            <asp:TextBox ID="searchTxt" runat="server" ClientIDMode="Static"
                                                CssClass="form-control" placeholder="搜尋會議" data-i18n="[Placeholder]enterTitle"/>
                                            <!-- HtmlButton để render icon -->
                                            <button id="searchBtn" runat="server" clientidmode="Static"
                                                class="btn btn-outline-secondary btn-icon" type="button"
                                                onserverclick="Search">
                                                <i class="fa fa-search"></i>
                                            </button>
                                        </div>

                                        <!-- 功能按鈕 || Button Delete & download excel -->
                                        <div class="ms-auto">

                                            <button id="btnExport" runat="server" clientidmode="Static"
                                                class="btn btn-green me-2 js-export"
                                                onserverclick="btnExport_Click3"
                                                onclick="showAlert();"
                                                >
                                                <i class="fa fa-download"></i><span data-i18n="export" style="margin-left:10px;">匯出文件</span>
                                            </button>


                                        </div>
                                    </div>

                                    <!-- 第二行：日期篩選 | Date search -->
                                    <div class="col-6">
                                        <div class="row g-2 align-items-center">

                                            <div class="col">
                                                <asp:TextBox ID="dateStart" runat="server" ClientIDMode="Static"
                                                    TextMode="Date" CssClass="form-control"
                                                    AutoPostBack="true" OnTextChanged="FilterChanged" />
                                            </div>
                                            <div class="col-auto px-0"><span class="mx-1">～</span></div>
                                            <div class="col">
                                                <asp:TextBox ID="dateEnd" runat="server" ClientIDMode="Static"
                                                    TextMode="Date" CssClass="form-control"
                                                    AutoPostBack="true" OnTextChanged="FilterChanged" />
                                            </div>

                                        </div>
                                    </div>
                                </div>

                                <!-- 資料顯示區 表格區 | Table content -->
                                <div class="tableFootGrid flex-fill">

                                    <!-- 表格區 -->
                                    <div class="table-wrapper">
                                        <table class="table table-index table-sticky" id="mainTable">
                                            <thead>
                                                <tr>
                                                    <th scope="col">
                                                        <input type="checkbox" id="chk_all" /></th>
                                                    <th scope="col" data-i18n="th-Sort"></th>
                                                    <th scope="col" data-i18n="th-DeliveryNo"></th>
                                                    <th scope="col" data-i18n="th-date"></th>
                                                    <th scope="col" data-i18n="th-companyname"></th>
                                                    <th scope="col" data-i18n="th-goods"></th>
                                                    <th scope="col" data-i18n="th-Headcount"></th>
                                                    <th scope="col" data-i18n="th-security">bảo vệ</th>
                                                    <th scope="col" data-i18n="th-InOut"></th>
                                                    <th scope="col" data-i18n="th-userreceived"></th>
                                                    <th scope="col" data-i18n="th-Status"></th>
                                                </tr>
                                            </thead>
                                            <tbody>
                                                <asp:Repeater ID="rptDelivery" runat="server">
                                                    <ItemTemplate>
                                                        <tr>
                                                            <%--<td>
                                                                <input type="checkbox" class="row-check" name="row-check"
                                                                    value='<%# Eval("DS_ID") %>' />
                                                            </td>--%>

                                                            <td><i class='fas fa-angle-down'  style='cursor:pointer'></i></td>


                                                            <td><%# Eval("rn") %></td>

                                                            <td>
                                                                <a id="<%# Eval("PMP003") %>" style="color: blue; cursor:pointer" class="btn_modal fw-bold">
                                                                    <%# Eval("PMP003") %>
                                                                </a>
                                                            </td>
                                                            <%--<td><%# Eval("Booking_Subject") %></td>--%>
                                                            <td>
                                                                <%# Eval("PMP047","{0:yyyy/MM/dd}") %>
                                                                
                                                            </td>
                                                            <td>
                                                                <%# Eval("PMP011") %>
                                                            </td>
                                                            <td>
                                                                <%# Eval("PMP006") %>
                                                            </td>
                                                            <td><%# Eval("PMP005") %></td>
                                                            <td><%# Eval("PMP004") %></td> 

                                                        </tr>
                                                    </ItemTemplate>
                                                    <AlternatingItemTemplate>
                                                        <tr class="table-light">
                                                            <%--<td>
                                                                <input type="checkbox" class="row-check" name="row-check"
                                                                    value='<%# Eval("DS_ID") %>' />
                                                            </td>--%>

                                                            <td><i class='fas fa-angle-down' style='cursor: pointer'></i></td>


                                                            <td><%# Eval("rn") %></td>

                                                            <td>
                                                                <a id="<%# Eval("PMP003") %>" style="color: blue; cursor: pointer" class="btn_modal fw-bold">
                                                                    <%# Eval("PMP003") %>
                                                                </a>
                                                            </td>
                                                            <%--<td><%# Eval("Booking_Subject") %></td>--%>
                                                            <td>
                                                                <%# Eval("PMP047","{0:yyyy/MM/dd}") %>
    
                                                            </td>
                                                            <td>
                                                                <%# Eval("PMP011") %>
                                                            </td>
                                                            <td>
                                                                <%# Eval("PMP006") %>
                                                            </td>
                                                            <td><%# Eval("PMP005") %></td>
                                                            <td><%# Eval("PMP004") %></td>

                                                        </tr>
                                                    </AlternatingItemTemplate>
                                                </asp:Repeater>
                                            </tbody>
                                        </table>
                                    </div>

                                    <!-- 頁碼 (footer) -->
                                    <div class="pageBox">
                                        <div class="">
                                            <label class="mb-0" data-i18n="page">每頁顯示</label>
                                            <asp:DropDownList ID="DropDownPageSize" runat="server"
                                                AutoPostBack="True" OnSelectedIndexChanged="Search" Style="cursor: pointer">
                                                <asp:ListItem Text="10" Value="10" />
                                                <asp:ListItem Text="20" Value="20" />
                                                <asp:ListItem Text="50" Value="50" />
                                            </asp:DropDownList>
                                            <span class="align-middle" data-i18n="perpage">筆</span>
                                        </div>

                                        <nav aria-label="Page navigation example">
                                            <ul class="pagination pagination-sm mb-0">
                                                <asp:Literal ID="Lit_Delivery" runat="server"></asp:Literal>
                                            </ul>
                                        </nav>
                                    </div>

                                </div>



                            </div>
                        </div>
                    </div>
                </div>
            </article>
        </div>


        <!-- Modal chi tiết Delivery Delivery detail when click to ID number -->
        <div id="detailModal" class="detail-modal-overlay" style="display: none;">
            <div class="detail-modal-content">
                <div class="detail-modal-body">

                    <!-- Khối trên: 2 cột text -->
                    <div class="detail-top-grid">
                        <!-- Cột trái -->
                        <div class="detail-col">
                            <div class="detail-row">
                                <span class="detail-label" data-i18n="modalDeliveryId"></span>
                                <span id="modalDeliveryId" class="detail-value text-blue"></span>
                            </div>
                            <div class="detail-row">
                                <span class="detail-label" data-i18n="modalCompany"></span>
                                <span id="modalCompany" class="detail-value"></span>
                            </div>
                            <div class="detail-row">
                                <span class="detail-label" data-i18n="modalDriverName"></span>
                                <span id="modalDriverName" class="detail-value"></span>
                            </div>
                            <div class="detail-row">
                                <span class="detail-label" data-i18n="modalDriverPhone"></span>
                                <span id="modalDriverPhone" class="detail-value"></span>
                            </div>
                            <div class="detail-row">
                                <span class="detail-label" data-i18n="modalStatus"></span>
                                <span id="modalStatus" class="detail-value text-red"></span>
                            </div>
                        </div>

                        <!-- Cột phải -->
                        <div class="detail-col">
                            <div class="detail-row">
                                <span class="detail-label" data-i18n="modalDriverID"></span>
                                <span id="modalDriverID" class="detail-value"></span>
                            </div>
                            <div class="detail-row">
                                <span class="detail-label" data-i18n="modalOtherPerson"></span>
                                <span id="modalOtherPerson" class="detail-value"></span>
                            </div>
                            <div class="detail-row">
                                <span class="detail-label" data-i18n="modalVehicleNumber"></span>
                                <span id="modalVehicleNumber" class="detail-value"></span>
                            </div>
                            <div class="detail-row">
                                <span class="detail-label" data-i18n="modalGoods"></span>
                                <span id="modalGoods" class="detail-value"></span>
                            </div>
                        </div>
                    </div>

                    <hr class="detail-separator" />

                    <!-- Khối dưới: 2 cột ảnh -->
                    <div class="detail-image-grid">
                        <!-- Ảnh trái -->
                        <div class="detail-image-col">
                            <div class="detail-image-label" data-i18n="modalOtherImage">a</div>
                            <div class="detail-image-box">
                                <img id="modalOtherImage" class="detail-preview-image" src="" alt="Security Image" />
                                <div id="modalOtherEmpty" class="detail-image-empty" data-i18n="imagenull"></div>
                            </div>
                        </div>

                        <!-- Ảnh phải -->
                        <div class="detail-image-col">
                            <div class="detail-image-label" data-i18n="modalReceiptImage">b</div>
                            <div class="detail-image-box">
                                <img id="modalReceiptImage" class="detail-preview-image" src="" alt="Receipt Image" />
                                <div id="modalReceiptEmpty" class="detail-image-empty" data-i18n="imagenull"></div>
                            </div>
                        </div>
                    </div>

                </div>

                <div class="detail-modal-footer">
                    <button type="button" id="btnCloseModal" class="btn btn-secondary" data-i18n="closebtn"></button>
                </div>
            </div>
        </div>





    </form>


    <uc1:WUC_BottomJs runat="server" ID="WUC_BottomJs" />

    <!-- 搜尋功能 (Enter) enter search -->
    <script>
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

    <!-- 打勾框 全選/單選 - Checkall -->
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

    <!-- event show modal detail -->
    <script>
        $(document).ready(function () {
            // Bắt sự kiện click vào link DeliveryID
            $('.btn_modal').on('click', function (e) {
                e.preventDefault(); // Ngăn link chuyển trang

                var deliveryId = $(this).attr('id'); // Lấy DeliveryID từ id của thẻ a
                var modal = $('#detailModal');

                // Xóa dữ liệu cũ và hiển thị modal với trạng thái loading
                //modal.find('.detail-value').text('Loading...');
                modal.show();

                bindImage("#modalReceiptImage", "#modalReceiptEmpty", "");
                bindImage("#modalOtherImage", "#modalOtherEmpty", "");

                // Gọi WebMethod bằng AJAX
                $.ajax({
                    type: "POST",
                    url: "DS_list.aspx/GetDeliveryDetails", 
                    data: JSON.stringify({ deliveryId: deliveryId }),
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (response) {
                        var data = JSON.parse(response.d); 

                        // Điền dữ liệu mới vào modal
                        $('#modalDeliveryId').text(data.DeliveryID);
                        $('#modalCompany').text(data.Company);
                        $('#modalDriverName').text(data.DriverName);
                        $('#modalDriverPhone').text(data.DriverPhone);
                        $('#modalDriverID').text(data.DriverID);
                        const statusText = i18next.t(`deliveryStatus.${data.Status}`);
                        $('#modalStatus').text(statusText);
                        $('#modalOtherPerson').text(data.OtherPerson);
                        $('#modalVehicleNumber').text(data.VehicleNumber);
                        $('#modalGoods').text(data.Goods);

                        // bind ảnh ra modal
                        bindImage('#modalReceiptImage', '#modalReceiptEmpty', data.ImgReceipt);
                        bindImage('#modalOtherImage', '#modalOtherEmpty', data.ImgSecurity);

                    },
                    error: function (xhr, status, error) {
                        alert("Lỗi khi tải dữ liệu: " + error);
                        modal.hide(); // Ẩn modal nếu có lỗi
                    }
                });
            });

            // Xử lý đóng modal
            $('#btnCloseModal').on('click', function () {
                $('#detailModal').hide();
            });

            // Cho phép đóng modal khi click ra ngoài
            $('#detailModal').on('click', function (e) {
                if ($(e.target).is('#detailModal')) {
                    $(this).hide();
                }
            });

            function bindImage(imgSelector, emptySelector, imageUrl) {
                const $img = $(imgSelector);
                const $empty = $(emptySelector);

                if (imageUrl == null || imageUrl === "") {
                    $img.removeAttr("src").hide();
                    $empty.show();
                    return;
                }

                $img.attr("src", imageUrl).show();
                $empty.hide();
            }

        });
    </script>


</body>
</html>




<!-- i18n | Change language -->
<script>
    function getCookie(name) {
        var m = document.cookie.match(new RegExp('(^| )' + name + '=([^;]+)')); return m ? m[2] : null;
    }
    var savedLang = getCookie("lang") || "en";
    i18next.use(i18nextHttpBackend).init({
        lng: savedLang, debug: true, fallbackLng: 'en',
        backend: { loadPath: 'locales/{{lng}}/DS_list.json' }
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


<script>
    function showAlert() {
        //alert("Đang xuất excel vui lòng chờ đến khi tải xong!");
        alert(i18next.t("alert_waiting"));
    }
</script>


<!-- Hiện bảng con -->
    <script>

        // HÀM onGetDetailsSuccess ĐÃ SỬA LẠI VỚI "WRAPPER DIV"
        function onGetDetailsSuccess(result) {
            const loadingRow = document.querySelector('.loading-row');
            if (loadingRow) {
                loadingRow.remove();
            }

            const detailItems = JSON.parse(result);
            const openedRow = document.querySelector('.main-row.opened');
            if (!openedRow) return;

            if (detailItems.length === 0) {
                const noDataTr = document.createElement('tr');
                noDataTr.className = 'detail-row';
                noDataTr.innerHTML = `<td colspan="10" class="text-center text-muted p-3">Không có dữ liệu chi tiết.</td>`;
                openedRow.after(noDataTr);
                return;
            }

            let tableBodyHtml = '';
            let sequenceNumber = 1;
            detailItems.forEach(function (item) {
                // (Code tạo các dòng <tr> của bạn giữ nguyên)
                tableBodyHtml += `
        <tr>
            <td>${sequenceNumber.toString().padStart(3, '0')}</td>
            <td>${item.TENSP}</td>
            <td style="text-align:center">${item.SL}</td>
            <td style="text-align:right">${item.DONGIA}đ</td>
            <td style="text-align:right">${item.THANHTIEN}đ</td>
        </tr>`;
                sequenceNumber++;
            });

            // === PHẦN SỬA ĐỔI QUAN TRỌNG BẮT ĐẦU TỪ ĐÂY ===

            // Tạo nội dung chi tiết như cũ
            const detailContent = `
        <div class="table-responsive">
            <table class="table table-bordered table-sm mb-0">
                <thead>
                    <tr>
                        <th>序號</th>
                        <th>產品名稱</th>
                        <th style="text-align:center">數量</th>
                        <th style="text-align:right">單價</th>
                        <th style="text-align:right">金額</th>
                    </tr>
                </thead>
                <tbody>${tableBodyHtml}</tbody>
            </table>
        </div>`;

            // Bọc nội dung chi tiết vào trong một thẻ div.slide-container
            const detailHtml = `
    <td colspan="10" style="padding: 10px; background-color: #f7faff;">
        <div class="slide-container">
            ${detailContent}
        </div>
    </td>`;

            // === KẾT THÚC PHẦN SỬA ĐỔI ===

            const detailTr = document.createElement('tr');
            detailTr.className = 'detail-row';
            detailTr.innerHTML = detailHtml;

            openedRow.after(detailTr);

            setTimeout(function () {
                detailTr.classList.add('show');
            }, 10);
        }


        // Hàm được gọi khi WebMethod GetOrderDetails bị lỗi
        function onGetDetailsError(error) {
            const loadingRow = document.querySelector('.loading-row');
            if (loadingRow) {
                loadingRow.remove();
            }
            console.error("Lỗi khi gọi PageMethod: ", error.get_message());
            alert("Đã có lỗi xảy ra khi tải dữ liệu chi tiết.");
        }


        // HÀM TÌM KIẾM MỚI (được gọi bởi nút tìm kiếm)
        function searchOrders() {
            var keyword = document.getElementById('<%= searchTxt.ClientID %>').value;
            // Chuyển hướng trang với tham số keyword
            window.location.href = 'Live_list.aspx?keyword=' + encodeURIComponent(keyword);
        }

        // Chạy khi trang đã sẵn sàng
        $(document).ready(function () {
            // QUAN TRỌNG: Sửa lại selector để trỏ đúng vào bảng của bạn
            const mainTableBody = $('#mainTable tbody');

            // Sự kiện click mở bảng con (ủy quyền cho tbody)
            mainTableBody.on('click', '.fa-angle-down', function () {

                console.log("Đã gọi nút");

                const clickedRow = $(this).closest('.main-row');
                const detailRow = clickedRow.next('.detail-row');

                // Nếu đã có dòng chi tiết -> xóa nó đi (đóng lại)
                if (detailRow.length > 0) {
                    detailRow.remove();
                    clickedRow.removeClass('opened');
                    return;
                }

                // Đóng tất cả các dòng chi tiết khác trước khi mở dòng mới
                $('.detail-row').remove();
                $('.main-row').removeClass('opened');

                // Mở dòng mới
                clickedRow.addClass('opened');
                //const orderId = clickedRow.data('order-id');
                const orderId = "HDB_03062026_1";
                //const orderId = clickedRow.data('HDB_03062026_1');

                //HDB_03062026_1
                //showLoadingRow(clickedRow[0]);

                // Gọi hàm trong code-behind
                PageMethods.GetOrderDetails(orderId, onGetDetailsSuccess, onGetDetailsError);
            });

            // Gán sự kiện nhấn Enter trong ô tìm kiếm
            $('#<%= searchTxt.ClientID %>').on('keypress', function (e) {
                if (e.which === 13) { // 13 là mã phím Enter
                    e.preventDefault(); // Ngăn form submit
                    searchOrders();
                }
            });
        });
    </script>