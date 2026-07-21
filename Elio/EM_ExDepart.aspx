<%@ Page Language="C#" AutoEventWireup="true" CodeFile="EM_ExDepart.aspx.cs" Inherits="EM_ExDepart" %>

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


        .btn-add-category:disabled {
    opacity: 0.5;
    cursor: not-allowed;
}
    </style>


    <!--css content-->
    <style>


        .ep {
    display: flex;
    flex-direction: column;
    height: 100vh;          /* hoặc 100% nếu parent đã có height */
    /*padding: 24px 28px;*/
    box-sizing: border-box;
    background:#f0f2f8;
}

  /* ---- Page Header ---- */
  .page-header {
    display: flex;
    align-items: flex-start;
    justify-content: space-between;
    padding: 24px 28px 16px;
    gap: 12px;
    background:#f0f2f8;
  }

  .page-header-left h2 {
    font-size: 22px;
    font-weight: 700;
    color: #1a2b45;
    margin: 0 0 4px;
    letter-spacing: 0.01em;
  }

  .page-header-left p {
    font-size: 12px;
    color: #8a97a8;
    margin: 0;
    line-height: 1.5;
  }

  /* ---- Button: 新增費用類別 ---- */
  .btn-add-category {
    display: inline-flex;
    align-items: center;
    gap: 6px;
    background-color: #3b7de8;
    color: #fff;
    border: none;
    border-radius: 6px;
    padding: 9px 18px;
    font-size: 13px;
    font-weight: 600;
    cursor: pointer;
    white-space: nowrap;
    transition: background 0.2s ease, box-shadow 0.2s ease;
    box-shadow: 0 2px 6px rgba(59, 125, 232, 0.35);
    flex-shrink: 0;
  }

  .btn-add-category:hover {
    background-color: #2d6bd4;
    box-shadow: 0 4px 12px rgba(59, 125, 232, 0.45);
  }

  .btn-add-category .icon-plus {
    font-size: 16px;
    line-height: 1;
    font-weight: 400;
  }

  /* ---- Table Layout: full height với scroll ---- */
        .cat-table-outer {
            display: flex;
            flex-direction: column;
            /*height: calc(100vh - 160px);*/ /*điều chỉnh 160px tuỳ theo chiều cao header/padding */
            height: 100%;
            padding: 0 28px 0;
            /*min-height: 0; */
        }

.cat-table-container {
  border-radius: 8px 8px 0 0;  /* chỉ bo góc trên, phần dưới liền với pagination */
  overflow: hidden;
  border: 1px solid #e4eaf2;
  border-bottom: none;
  display: flex;
  flex-direction: column;
  flex: 1;                      /* chiếm hết không gian còn lại */
  min-height: 0;                /* quan trọng để flex child scroll được */
}

.cat-table-scroll {
  overflow-y: auto;
  flex: 1;
  min-height: 0;
  background: #fff;
}

/* Thanh scroll tuỳ chỉnh */
.cat-table-scroll::-webkit-scrollbar {
  width: 6px;
}
.cat-table-scroll::-webkit-scrollbar-track {
  /*background: #f1f3f8;*/
  background: #fff;

}
.cat-table-scroll::-webkit-scrollbar-thumb {
  background: #c5cdd8;
  border-radius: 3px;
}
.cat-table-scroll::-webkit-scrollbar-thumb:hover {
  background: #a0aab6;
}

.cat-table {
  width: 100%;
  border-collapse: collapse;
  font-size: 13.5px;
  color: #2c3e50;
  background: white;
}

/* thead cố định khi scroll */
.cat-table thead {
  position: sticky;
  top: 0;
  z-index: 2;
  background-color: #f8f9fa;
}

.cat-table thead tr {
  border-bottom: 2px solid #e4eaf2;
}

.cat-table thead th {
  padding: 10px 14px;
  text-align: left;
  font-size: 12.5px;
  font-weight: 600;
  color: #6b7a8d;
  white-space: nowrap;
}

/* ---- Pagination Bar ---- */
.cat-pagination-bar {
  display: flex;
  align-items: center;
  justify-content: space-between; /* giữ nguyên */
  padding: 10px 16px;
  background: #fff;
  border: 1px solid #e4eaf2;
  border-top: 1px solid #e4eaf2;
  border-radius: 0 0 8px 8px;
  flex-shrink: 0;
}

.pagination-info {
  font-size: 12.5px;
  color: #8a97a8;
}

.pagination-controls {
  display: flex;
  align-items: center;
  gap: 4px;
}

.page-btn {
  display: inline-flex;
  align-items: center;
  justify-content: center;
  width: 32px;
  height: 32px;
  border: 1px solid #e4eaf2;
  background: #fff;
  border-radius: 6px;
  font-size: 13px;
  color: #4a5568;
  cursor: pointer;
  transition: all 0.15s ease;
  font-weight: 500;
  text-decoration: none;
}

.page-btn:hover {
  background: #f0f4ff;
  border-color: #3b7de8;
  color: #3b7de8;
}

.page-btn.active {
  background: #3b7de8;
  border-color: #3b7de8;
  color: #fff;
  font-weight: 600;
}

.page-btn:disabled,
.page-btn.disabled {
  color: #c5cdd8;
  border-color: #edf1f7;
  cursor: not-allowed;
  background: #fafbfc;
}

.page-btn.disabled:hover {
  background: #fafbfc;
  border-color: #edf1f7;
  color: #c5cdd8;
}

.pagination-size {
  display: flex;
  align-items: center;
  gap: 8px;
  font-size: 12.5px;
  color: #8a97a8;
}

.pagination-size select {
  border: 1px solid #e4eaf2;
  border-radius: 6px;
  padding: 4px 8px;
  font-size: 12.5px;
  color: #4a5568;
  background: #fff;
  cursor: pointer;
  outline: none;
}

.pagination-size select:focus {
  border-color: #3b7de8;
}


  .cat-table thead th.col-gl a,
  .cat-table thead th.col-gl {
    color: #3b7de8;
    text-decoration: none;
  }

  .cat-table tbody tr {
    border-bottom: 1px solid #edf1f7;
    transition: background 0.15s ease;
  }

  .cat-table tbody tr:hover {
    background-color: #f5f8ff;
  }

  .cat-table tbody td {
    padding: 14px 14px;
    vertical-align: middle;
  }

  /* ---- GL 科目 link ---- */
  .gl-link {
    color: #3b7de8;
    text-decoration: none;
    font-weight: 500;
    font-size: 13.5px;
    transition: color 0.15s;
    text-align: center;
  }

  .gl-link:hover {
    color: #2558c2;
    text-decoration: underline;
  }

  /* ---- 單筆最高上限 ---- */
  .limit-text {
    color: #3d4f63;
    font-size: 13.5px;
  }

  /* ---- 基礎設定 Badge ---- */
  .badge-required {
    display: inline-flex;
    align-items: center;
    gap: 3px;
    background-color: #fff0f0;
    color: #e03e3e;
    border: 1px solid #ffc9c9;
    border-radius: 4px;
    padding: 3px 8px;
    font-size: 11.5px;
    font-weight: 600;
    white-space: nowrap;
  }

  .badge-not-required {
    display: inline-flex;
    align-items: center;
    gap: 3px;
    background-color: #f4f6fa;
    color: #6b7a8d;
    border: 1px solid #dde3ec;
    border-radius: 4px;
    padding: 3px 8px;
    font-size: 11.5px;
    font-weight: 600;
    white-space: nowrap;
  }

  /* ---- 狀態 (Status) Badge ---- */
  .status-active {
    display: inline-block;
    background-color: #e6f9f0;
    color: #1a9e5c;
    border: 1px solid #a3e6c5;
    border-radius: 20px;
    padding: 3px 12px;
    font-size: 12px;
    font-weight: 600;
    white-space: nowrap;
  }

  .status-unactive {
  display: inline-block;
  background-color: #D7D7D7;
  color: #000000;
  border: 1px solid #898989;
  border-radius: 20px;
  padding: 3px 12px;
  font-size: 12px;
  font-weight: 600;
  white-space: nowrap;
}

  /* ---- Column widths ---- */
  .cat-table .col-code  { width: 100px; }
  .cat-table .col-name  { width: 100px; }
  .cat-table .col-gl    { width: 100px;}
  .cat-table .col-limit { width: 200px; text-align: left; }
  .cat-table .col-base  { width: 140px; }
  .cat-table .col-status{ width: 100px; }

  .cat-table tbody td.col-limit {
    text-align: left;
  }
</style>


    <!-- modal confirm -->
    <style>

        #confirmModal .confirm-dialog {
    max-width: 360px;
}

        /* modal khung chính */
#confirmModal .modal-content {
    border: none;
    border-radius: 16px;
    box-shadow: 0 12px 35px rgba(0, 0, 0, 0.18);
    overflow: hidden;
}

/* header */
#confirmModal .modal-header {
    padding: 20px 24px;
    border-bottom: 1px solid #eef0f3;
    background: #ffffff;
}

#confirmModal .modal-title {
    font-size: 22px;
    font-weight: 600;
    color: #2f3a4a;
}

/* nút X */
#confirmModal .btn-close {
    opacity: 0.55;
}

#confirmModal .btn-close:hover {
    opacity: 1;
}

/* body */
#confirmModal .modal-body {
    /*padding: 24px;*/
    font-size: 17px;
    color: #4a5568;
    line-height: 1;
    background: #ffffff;
}

/* footer */
#confirmModal .modal-footer {
    /*padding: 16px 20px 20px;*/
    border-top: 1px solid #eef0f3;
    background: #fafbfc;
    /*gap: 10px;*/
}

/* button chung */
#confirmModal .modal-footer .btn {
    min-width: 72px;
    height: 42px;
    border-radius: 10px;
    font-size: 16px;
    font-weight: 500;
}

/* nút 否 */
#confirmModal #btnOkConfirm {
    background: linear-gradient(135deg, #2563eb, #0d6efd);
    border: none;
}

#confirmModal #btnCancelConfirm:hover {
    background: #5c636a;
    border-color: #565e64;
}

/* nút 是 */
#confirmModal #btnCancelConfirm {
    background: #e5e7eb;
    border: none;
    color: #374151;
}

#confirmModal #btnCancelConfirm:hover {
    background: #d1d5db;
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

                                <!-- Content -->
                                <div class="ep">

                                    <!-- Page Header -->
                                    <div class="page-header">
                                        <div class="page-header-left">
                                            <h2>退款清單</h2>
                                        </div>
                                        <%--<button class="btn-add-category" type="button">
                                        <span class="icon-plus">+</span> 新增費用類別
                                    </button>--%>

                                        <button id="btnAdd" runat="server"
                                            class="btn-add-category" 
                                            style="color: white; text-decoration: none;"
                                            onclick="checklimit(); return false;">
                                            <span class="icon-plus">+</span> 新增費用類別
                                        </button>

                                    </div>

                                    <!-- Data Table -->
                                    <div class="cat-table-outer">

                                        <div class="cat-table-container">
                                            <div class="cat-table-scroll">
                                                <table class="cat-table">
                                                    <thead>
                                                        <tr>
                                                            <th class="col-code">申請人</th>
                                                            <th class="col-name">申請日期</th>
                                                            <th class="col-gl">撥補金額</th>
                                                            <th class="col-limit">備註</th>
                                                            <th class="col-base">附件</th>
                                                            <th class="col-status">狀態</th>
                                                        </tr>
                                                    </thead>

                                                    <tbody>

                                                        <asp:Repeater ID="rptExType" runat="server">

                                                            <ItemTemplate>
                                                                <tr>
                                                                    <td>
                                                                        <%# Eval("ExAdd_Account") %>
                                                                    </td>
                                                                    <td>
                                                                        <a href="#">
                                                                            <%# Eval("ExAdd_Date","{0:yyyy/MM/dd}") %>
                                                                        </a>
                                                                    </td>


                                                                    <td>
                                                                        <a class="gl-link" href="#" style="text-align: center">

                                                                            <%# Eval("ExAdd_Money") == DBNull.Value 
? "無限制" 
: String.Format("{0:#,##0}", Eval("ExAdd_Money")) %>
                                                                        </a>
                                                                    </td>
                                                                    <td class="col-limit">
                                                                        <span class="limit-text">
                                                                            <%# Eval("ExAdd_Note") %>
                                                                        </span>
                                                                    </td>
                                                                    <td>
                                                                        <span class="badge-required">
                                                                            <%# Eval("ExAdd_FileAttach") %>
                                                                        </span>
                                                                    </td>
                                                                    <td>
                                                                        <span class='<%# GetStatusCss(Eval("StatusText")) %>'>
                                                                            <%--<%# Convert.ToInt32(Eval("StatusText")) == 1 ? "啟用 (A)" : "停用 (I)" %>--%>
                                                                        </span>
                                                                    </td>
                                                                </tr>
                                                            </ItemTemplate>

                                                            <AlternatingItemTemplate>
                                                                <tr>
                                                                    <td>
                                                                        <%# Eval("ExAdd_Account") %>
                                                                    </td>
                                                                    <td>
                                                                        <a href="#">
                                                                            <%# Eval("ExAdd_Date","{0:yyyy/MM/dd}") %>
                                                                        </a>
                                                                    </td>


                                                                    <td>
                                                                        <a class="gl-link" href="#" style="text-align: center">

                                                                            <%# Eval("ExAdd_Money") == DBNull.Value 
? "無限制" 
: String.Format("{0:#,##0}", Eval("ExAdd_Money")) %>
                                                                        </a>
                                                                    </td>
                                                                    <td class="col-limit">
                                                                        <span class="limit-text">
                                                                            <%# Eval("ExAdd_Note") %>
                                                                        </span>
                                                                    </td>
                                                                    <td>
                                                                        <span class="badge-required">
                                                                            <%# Eval("ExAdd_FileAttach") %>
                                                                        </span>
                                                                    </td>
                                                                    <td>
                                                                        <span class='<%# GetStatusCss(Eval("StatusText")) %>'>
                                                                            <%--<%# Convert.ToInt32(Eval("StatusText")) == 1 ? "啟用 (A)" : "停用 (I)" %>--%>
                                                                        </span>
                                                                    </td>
                                                                </tr>
                                                            </AlternatingItemTemplate>

                                                        </asp:Repeater>

                                                        <%--<tr>
                                                            <td>EAT</td>
                                                            <td>餐飲交際費</td>
                                                            <td><a class="gl-link" href="#">6220100</a></td>
                                                            <td class="col-limit"><span class="limit-text">3,000</span></td>
                                                            <td><span class="badge-required">Y 必須憑證</span></td>
                                                            <td><span class="status-active">啟用 (A)</span></td>
                                                        </tr>
                                                        <tr>
                                                            <td>TRANS</td>
                                                            <td>交通差旅費</td>
                                                            <td><a class="gl-link" href="#">6220100</a></td>
                                                            <td class="col-limit"><span class="limit-text">無限制</span></td>
                                                            <td><span class="badge-required">Y 必須憑證</span></td>
                                                            <td><span class="status-active">啟用 (A)</span></td>
                                                        </tr>
                                                        <tr>
                                                            <td>OFFICE</td>
                                                            <td>辦公文具與雜支</td>
                                                            <td><a class="gl-link" href="#">6230100</a></td>
                                                            <td class="col-limit"><span class="limit-text">1,000</span></td>
                                                            <td><span class="badge-not-required">N 免附憑證</span></td>
                                                            <td><span class="status-active">啟用 (A)</span></td>
                                                        </tr>--%>
                                                        <!-- thêm nhiều row để test scroll -->
                                                    </tbody>


                                                </table>
                                            </div>
                                        </div>

                                        <!-- Pagination Bar — nằm ngoài scroll, cố định dưới bảng -->
                                        <div class="cat-pagination-bar">

                                            <!-- Trái: chọn số dòng/trang -->
                                            <div class="pagination-size">
                                                每頁顯示
                                                <%--<select>
                                                    <option value="10" selected>10</option>
                                                    <option value="20">20</option>
                                                    <option value="50">50</option>
                                                </select>--%>
                                                <asp:DropDownList ID="DropDownPageSize" runat="server"
                                                AutoPostBack="True" OnSelectedIndexChanged="Search" Style="cursor: pointer" class="page-size-select">
                                                    <asp:ListItem Text="10" Value="10" />
                                                    <asp:ListItem Text="20" Value="20" />
                                                    <asp:ListItem Text="50" Value="50" />
                                                </asp:DropDownList>
                                                筆
                                            </div>

                                            <!-- Phải: pagination controls -->
                                            <div class="pagination-controls">
                                                <%--<button class="page-btn disabled" disabled>«</button>
                                                <button class="page-btn disabled" disabled>‹</button>
                                                <button class="page-btn active">1</button>
                                                <button class="page-btn">2</button>
                                                <button class="page-btn">3</button>
                                                <button class="page-btn">›</button>
                                                <button class="page-btn">»</button>--%>
                                                <asp:Literal ID="Lit_ExType" runat="server"></asp:Literal>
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


        <!-- Modal | Confirm to continue add money -->
        <div class="modal fade" id="confirmModal" tabindex="-1">
            <div class="modal-dialog modal-dialog-centered confirm-dialog">
                <div class="modal-content">

                    <div class="modal-header">
                        <h5 class="modal-title">確認訊息</h5>
                        <button type="button" class="btn-close" data-bs-dismiss="modal"></button>
                    </div>

                    <div class="modal-body">
                        您是否確定補發？
                    </div>

                    <div class="modal-footer">
                        <button type="button" class="btn btn-secondary" id="btnCancelConfirm" data-bs-dismiss="modal">
                            否
                        </button>

                        <button type="button" class="btn btn-primary" id="btnOkConfirm">
                            是
                        </button>
                    </div>

                </div>
            </div>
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


<!-- Handle for button add -->
<script>

function showCustomConfirm() {
    var modalElement = document.getElementById('confirmModal');
    var modal = new bootstrap.Modal(modalElement);

    modal.show();

    document.getElementById('btnOkConfirm').onclick = function() {
        modal.hide();

        // User bấm 確定補發 thì chạy ở đây
        window.location.href = "EM_ExAdd.aspx";
    };

    document.getElementById('btnCancelConfirm').onclick = function() {
        modal.hide();

        // User bấm 不補發 thì chạy ở đây
        console.log("User cancelled");
        };
    }

function checklimit() {
        $.ajax({
            type: "POST",
            url: "EM_ExDepart.aspx/checkLimit",
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function(res) {
                if (res.d === "1") {
                    //alert("總金額超出限制");
                    // console.log(res.d);
                    // if (confirm("您是否確定補發？")) {
                    //     // 確認：cho chạy tiếp
                    //     window.location.href = "EM_ExAdd.aspx";
                    // } else {
                    // // 取消：không làm gì hoặc xử lý khác
                    //     alert("已取消操作");
                    // }
                    showCustomConfirm();
                }
                else if (res.d === "0") {
                    console.log(res.d);
                    window.location.href = 'EM_ExAdd.aspx';
                }
            },
            error: function (xhr) {
                console.log(xhr.responseText);
                alert("AJAX 發生錯誤");
            }
        });
    }
</script>
