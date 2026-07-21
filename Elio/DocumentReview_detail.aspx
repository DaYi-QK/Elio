<%@ Page Language="C#" AutoEventWireup="true" CodeFile="DocumentReview_detail.aspx.cs" Inherits="DocumentReview_detail" %>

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

    <!-- CSS for button -->
    <style>
        /* Buttons */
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
    </style>

    <!-- Fixed preview + kill horizontal scroll -->
    <style>
        html, body {
            overflow-x: hidden;
        }

        .container-fluid.p-0 .row {
            --bs-gutter-x: 0;
            margin-left: 0 !important;
            margin-right: 0 !important;
        }

        .col-12.d-flex > .flex-grow-1 {
            min-width: 0;
        }

        .preview-shell {
            /*background:#FFF9D6;*/ /*#F2EEEC*/
            background: #F2EEEC;
            border-radius: 12px;
            padding: 12px;
            display: flex;
            justify-content: center;
            align-items: flex-start;
            overflow: hidden;
        }


        .preview-stage {
            background: #fff;
            border-radius: 10px;
            padding: 24px;
            box-sizing: border-box;
            width: min(100%, 1200px);
            height: 70vh;
            overflow: auto;
            flex-shrink: 0;
            overflow-x: hidden; /* thêm dòng này */
        }

        /* ===== DOCX: bỏ viền xám + fit full width ===== */
        #docxContainer {
            width: 100%;
            height: 100%;
            position: relative;
            /* để stage cuộn, container có thể co giãn theo chiều cao tính toán */
            overflow: visible;
        }
            /* Xóa nền xám và padding mặc định của docx-preview */
            #docxContainer .docx-wrapper {
                background: transparent !important;
                padding: 0 !important;
            }

            #docxContainer .docx {
                transform-origin: top center;
                margin: 0 auto;
                display: block;
            }


                /* Gộp các page, bỏ margin mặc định để nhìn liền mạch hơn */
                #docxContainer .docx .page {
                    margin: 0 auto !important;
                }

        /* PDF & XLSX fill khung trắng */
        #pdfContainer, #xlsxContainer {
            width: 100%;
            height: 100%;
            overflow: auto;
        }

            #pdfContainer canvas {
                display: block;
                width: 100% !important;
                height: auto !important;
                margin: 0 auto 16px;
            }

        #fallback a {
            text-decoration: underline;
        }


        /* Excel-like table */
        /* ===== XLS/XLSX preview with sheet tabs ===== */

        #xlsxContainer {
            width: 100%;
            height: 100%;
            overflow: hidden;
        }

            #xlsxContainer .excel-preview-box {
                width: 100%;
                height: 100%;
                display: flex;
                flex-direction: column;
                background: #fff;
            }

            /* Thanh tab sheet */
            #xlsxContainer .excel-sheet-tabs {
                display: flex;
                gap: 4px;
                padding: 6px 8px 0;
                background: #e9ecef;
                border-bottom: 1px solid #adb5bd;
                overflow-x: auto;
                flex-shrink: 0;
            }

            /* Nút tab sheet */
            #xlsxContainer .sheet-tab {
                padding: 5px 14px;
                border: 1px solid #adb5bd;
                border-bottom: none;
                border-radius: 4px 4px 0 0;
                background: #dee2e6;
                cursor: pointer;
                font-size: 13px;
                white-space: nowrap;
            }

                /* Tab đang được chọn */
                #xlsxContainer .sheet-tab.active {
                    background: #fff;
                    font-weight: bold;
                }

            /* Vùng chứa nội dung sheet */
            #xlsxContainer .excel-sheet-body {
                flex: 1;
                min-height: 0;
                overflow: hidden;
                background: #fff;
            }

            /* Vùng scroll của table */
            #xlsxContainer .excel-scroll {
                width: 100%;
                height: 100%;
                overflow: auto;
                padding: 8px;
                box-sizing: border-box;
            }

            /* Table Excel */
            #xlsxContainer .excel-table {
                border-collapse: collapse;
                table-layout: fixed;
                width: max-content;
                min-width: 100%;
                background: #fff;
            }

                #xlsxContainer .excel-table th,
                #xlsxContainer .excel-table td {
                    border: 1px solid #e5e7eb;
                    padding: 6px 8px;
                    white-space: nowrap;
                    overflow: hidden;
                    text-overflow: ellipsis;
                    font-variant-numeric: tabular-nums;
                    vertical-align: top;
                }


        /* Modal viewer */
        /*    #viewerModal .modal-content{ max-height:85vh; }
    #viewerModal .modal-body{ overflow-y:auto; }
    #viewerModal .people-wrap{ overflow-x:auto; white-space:nowrap; }
    #viewerModal .dept-block{ margin-bottom:.5rem; }
    #viewerModal .dept-line .form-check-inline{ margin-right:1rem; }*/

        /* Modal viewer */
        #viewerModal .modal-content {
            max-height: 85vh;
            display: flex;
            flex-direction: column;
        }

        #viewerModal .modal-body {
            overflow: hidden; /* bỏ overflow-y:auto ở đây */
            display: flex;
            flex-direction: column;
            height: 100%;
        }

            #viewerModal .modal-body .container-fluid {
                display: flex;
                flex-direction: column;
                height: 100%;
                overflow: hidden;
            }

            #viewerModal .modal-body .row.my-3 {
                flex-shrink: 0; /* cố định, không bị co */
            }

        #viewerModal .people-wrap {
            overflow-y: auto; /* thêm scroll dọc */
            overflow-x: auto;
            white-space: nowrap;
            flex: 1; /* chiếm phần còn lại */
            min-height: 0; /* quan trọng để flex scroll hoạt động */
        }

        #viewerModal .dept-block {
            margin-bottom: .5rem;
        }

        #viewerModal .dept-line .form-check-inline {
            margin-right: 1rem;
        }
    </style>

    <!-- CSS for checkbox 更新大版號 -->
    <style>
        /* Ẩn checkbox thật + cái hidden ngay sau nó do WebForms render */
        .real-check {
            position: absolute !important;
            left: -9999px !important;
            width: 1px !important;
            height: 1px !important;
            opacity: 0 !important;
        }

            .real-check + input[type="hidden"] { /* hidden field của WebForms */
                position: absolute !important;
                left: -9999px !important;
            }

        /* UI checkbox (ẩn input, vẽ bằng span) */
        .circle-ui-input {
            position: absolute;
            opacity: 0;
            width: 0;
            height: 0;
        }

        .circle-wrap {
            position: relative;
            padding-left: 28px;
            cursor: pointer;
            display: inline-flex;
            align-items: center;
            gap: .35rem;
        }

        /* Vòng tròn */
        .circle-ui {
            position: absolute;
            left: 0;
            top: 50%;
            width: 20px;
            height: 20px;
            border-radius: 50%;
            border: 2px solid #3b82f6;
            background: #fff;
            transform: translateY(-50%);
            transition: border-color .15s, box-shadow .2s;
            pointer-events: none; /* để click xuyên qua */
        }
            /* Chấm xanh */
            .circle-ui::after {
                content: "";
                position: absolute;
                inset: 4px;
                border-radius: 50%;
                background: #2563eb;
                transform: scale(0);
                transition: transform .15s;
            }

        /* Trạng thái (UI) */
        .circle-wrap.is-checked .circle-ui::after {
            transform: scale(1);
        }

        .circle-wrap.is-checked .circle-ui {
            box-shadow: 0 0 0 8px rgba(37,99,235,.18);
        }

        .circle-wrap:hover .circle-ui {
            border-color: #2563eb;
        }

        /* Focus & Disabled */
        .circle-ui-input:focus ~ .circle-ui {
            box-shadow: 0 0 0 3px rgba(37,99,235,.28);
        }

        .circle-ui-input:disabled ~ .circle-ui, .circle-ui-input:disabled ~ * {
            opacity: .55;
            cursor: not-allowed;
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

              <div class="row gx-0 mt-2">
                <div class="col-12">
                  <p class="mb-1"><span class="fw-bold"><span data-i18n="group">分類名稱</span>：</span><%--<asp:Literal ID="litMenuName" runat="server" />--%>
                      <asp:Label ID="lblMenuName" runat="server" />
                  </p>
                  <p class="mb-1"><span class="fw-bold"><span data-i18n="filename">檔案名稱</span>：</span><asp:Literal ID="litFileName" runat="server" /></p>
                  <p class="mb-1"><span class="fw-bold"><span data-i18n="createby">上傳人員</span>：</span><asp:Literal ID="litUploadedBy" runat="server" /></p>
                </div>
              </div>

              <asp:HiddenField ID="hidVid" runat="server" />
              <asp:HiddenField ID="hidExt" runat="server" />

                <asp:HiddenField ID="hidSelectedUserIds" runat="server" /> 

              <hr class="mb-3" />

              <div class="row gx-0 mb-3 gy-3">
                <div class="col-12 d-flex align-items-center">
                  <label class="col-form-label mb-0 me-2 fw-normal nowrap">
                    <i class="fa fa-asterisk text-danger" aria-hidden="true"></i> 
                      <span data-i18n="status">狀態</span>：
                  </label>
                  <asp:DropDownList ID="ddlStatus" runat="server" CssClass="form-select" Style="width: 120px;">
                    <asp:ListItem Text="待審核" Value="1" data-i18n="pending"/>
                    <asp:ListItem Text="已審核" Value="2" data-i18n="approve"/>
                    <asp:ListItem Text="退回" Value="3" data-i18n="reject"/>
                  </asp:DropDownList>
                  <div class="ms-auto">
                    <button type="button" class="btn btn-red me-2" onclick="location.href='DocumentReview_list.aspx'" data-i18n="cancel">取消</button>
                      <%--<asp:Button ID="btnCancel"
    runat="server"
    Text="取消"
    CssClass="btn btn-blue me-2"
    OnClick="btnCancel_Click"
    CausesValidation="false" />--%>

                    <asp:Button ID="btnSubmit" runat="server" CssClass="btn btn-blue" Text="送出" OnClick="btnSubmit_Click" />
                  </div>
                </div>

                <div class="col-12 d-flex align-items-center">
                  <label class="col-form-label mb-0 me-2 fw-normal nowrap">
                    <i class="fa fa-asterisk text-danger" aria-hidden="true"></i> 
                      <span data-i18n="filenametxt">檔案名稱</span>：
                  </label>
                  <div class="col-4 px-0">
                    <asp:TextBox ID="txtFileName" runat="server" CssClass="form-control" />
                  </div>
                  <div class="form-check ms-3">

                      <asp:Panel ID="pnlUpdateVersion" runat="server">

                          <label class="circle-wrap fw-bold">
                              <asp:CheckBox ID="chkVersion" runat="server" CssClass="circle-ui-input" />
                              <span class="circle-ui" aria-hidden="true"></span>
                              <span data-i18n="updatebigversion">更新大版號</span>
                          </label>

                      </asp:Panel>

                  </div>
                </div>

                <div class="col-12 d-flex align-items-center">
                  <label class="col-form-label mb-0 me-2 fw-normal nowrap">
                    <i class="fa fa-asterisk text-danger" aria-hidden="true"></i> 
                      <span data-i18n="allowuser">瀏覽對象</span>：
                  </label>
                  <div class="col-3 px-0">
                    <div class="input-group">
                      <asp:TextBox ID="txtViewTargets" runat="server" CssClass="form-control" />
                      <button type="button" class="btn btn-outline-secondary" data-bs-toggle="modal" data-bs-target="#viewerModal">
                        <i class="fa fa-user" aria-hidden="true"></i>
                      </button>
                    </div>
                  </div>
                </div>


                <!-- Show content of file -->
                <div class="col-12 d-flex">
                  <label class="col-form-label mb-0 me-2 fw-normal nowrap" data-i18n="content">內容</label>
                  <div class="flex-grow-1 px-0">
                    <!-- DOCX -->
                    <div id="docxWrap" class="preview-shell d-none">
                      <div class="preview-stage">
                        <div id="docxContainer"></div>
                      </div>
                    </div>

                    <!-- PDF -->
                    <div id="pdfWrap" class="preview-shell d-none">
                      <div class="preview-stage">
                        <div id="pdfContainer"></div>
                      </div>
                    </div>

                    <!-- XLSX -->
                    <div id="xlsxWrap" class="preview-shell d-none">
                      <div class="preview-stage">
                        <div id="xlsxContainer"></div>
                      </div>
                    </div>

                    <!-- Fallback -->
                    <div id="fallback" class="text-muted d-none">
                      此格式暫不支援預覽，請下載檔案。 <a id="dlLink" href="#" class="ms-2">下載原檔</a>
                    </div>
                  </div>
                </div>

                  <div class="col-12 d-flex">
                      <label class="col-form-label mb-0 me-2 fw-normal nowrap" data-i18n="comment">備註</label>
                      <div class="flex-grow-1 px-0">
                          <asp:TextBox ID="txtRemark" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="2" />
                      </div>
                  </div>
              </div><!-- /row -->
            </div><!-- /container-fluid -->
          </div>
        </div>
      </div>
    </article>
  </div>


    <%-- Hidden field để lưu IDs --%>
    <asp:HiddenField ID="hfViewTargetIds" runat="server" />


</form>

    <!-- 人員選擇 彈窗  || Select employee see this file  -->
    <div class="modal fade" id="viewerModal" data-bs-backdrop="static" data-bs-keyboard="false"
        tabindex="-1" aria-hidden="true">
        <div class="modal-dialog modal-lg modal-dialog-centered">
            <div class="modal-content">
                <div class="modal-body p-3">
                    <div class="container-fluid">

                        <!-- 功能列：部門下拉 + 搜尋 + 右側按鈕 -->
                        <div class="row my-3">
                            <!-- 部門（切版用 1~4） -->
                            <div class="col-lg-2 col-md-2 col-sm-12 mb-2">
                                <%--<select class="form-select" id="vmDept">
                <option value="">部門</option>
                <option>1</option>
                <option>2</option>
                <option>3</option>
                <option>4</option>
              </select>--%>
                                <!-- Đổi id từ "vmDept" thành "ddlDepartment" -->
                                <select class.="form-select" id="ddlDepartment">
                                    <option value="" data-i18n="department">部門</option>
                                    <!-- Giữ lại option mặc định này -->
                                </select>
                            </div>

                            <!-- 搜尋框 -->
                            <div class="col-lg-6 col-md-6 col-sm-12 mb-2">
                                <div class="input-group">
                                    <input type="text" id="vmSearchTxt" class="form-control" placeholder="" />
                                    <button type="button" id="vmSearchBtn" class="btn btn-outline-secondary">
                                        <i class="fas fa-search"></i>
                                    </button>
                                </div>
                            </div>

                            <!-- 右側按鈕 -->
                            <div class="col-lg-4 col-md-4 col-sm-12 ms-auto text-end mb-2">
                                <button type="button" class="btn btn-red me-2" data-bs-dismiss="modal" data-i18n="return">取消</button>
                                <button type="button" class="btn btn-blue" id="vmSave" data-i18n="select">儲存</button>
                            </div>
                        </div>

                        <!-- 名單區：三個部門，超出給 X 捲軸、不改視窗大小 -->
                        <div class="people-wrap">
                        </div>

                    </div>
                </div>
            </div>
        </div>
    </div>



    <!-- Libs preview word -->
    <script src="https://cdn.jsdelivr.net/npm/jszip@3.10.1/dist/jszip.min.js"></script>
    <script src="https://unpkg.com/docx-preview@0.3.1/dist/docx-preview.js"></script>

    <!-- Libs preview excel -->
    <script src="https://cdn.jsdelivr.net/npm/xlsx@0.18.5/dist/xlsx.full.min.js"></script>

    <!-- Libs preview excel - pdf.js: render content only -->
    <script src="https://cdn.jsdelivr.net/npm/pdfjs-dist@3.11.174/build/pdf.min.js"></script>
    <script>
        pdfjsLib.GlobalWorkerOptions.workerSrc =
            "https://cdn.jsdelivr.net/npm/pdfjs-dist@3.11.174/build/pdf.worker.min.js";
    </script>

    <!-- Bottom JS -->
    <uc1:WUC_BottomJs runat="server" ID="WUC_BottomJs" />


    <%--Xử lý cho viewermodal--%>
    <script>
        $(document).ready(function () {
            var viewerModal = document.getElementById('viewerModal');
            var peopleWrap = $('#viewerModal .people-wrap');
            var ddlDepartment = $('#ddlDepartment'); 

            // === declare variable for search event ===
            var searchTxt = $('#vmSearchTxt');
            var searchBtn = $('#vmSearchBtn');

            // Get data when modal show
            viewerModal.addEventListener('show.bs.modal', function () {
                loadAndRenderPeople();
                loadDepartmentsDropdown();
            });


            // === HÀM LỌC TỔNG HỢP ===
            // This function call data user after dropdown department choose
            function filterUsers() {
                // 1. Get present value
                var selectedDeptId = ddlDepartment.val();
                var searchTerm = searchTxt.val().toLowerCase().trim(); // get keyword

                // 2. Get data
                var allUsers = peopleWrap.find('.form-check-inline');
                var allDeptBlocks = peopleWrap.find('.dept-block');

                // 3. Hide before filters
                allUsers.hide();
                allDeptBlocks.hide();
                peopleWrap.find('hr').hide();

                // 4. Filter and display
                var visibleUserCount = 0; // Count account display

                // Loop to department
                allDeptBlocks.each(function () {
                    var currentBlock = $(this);
                    var currentDeptId = currentBlock.data('dept-id').toString();
                    var shouldShowBlock = false; // flag decide display

                    // Kiểm tra xem phòng ban này có khớp với lựa chọn trong dropdown không
                    // Nếu dropdown là "tất cả" (value rỗng) thì luôn khớp
                    if (selectedDeptId === "" || selectedDeptId === currentDeptId) {

                        // Loop to account in this department
                        currentBlock.find('.form-check-inline').each(function () {
                            var currentUserLabel = $(this);
                            var userName = currentUserLabel.find('span').text().toLowerCase();

                            // Kiểm tra xem tên user có chứa từ khóa tìm kiếm không | check keyword account
                            // Nếu ô tìm kiếm rỗng thì luôn khớp
                            if (searchTerm === "" || userName.includes(searchTerm)) {
                                currentUserLabel.show(); // show this account
                                shouldShowBlock = true;  // Đánh dấu để hiển thị cả khối phòng ban
                            }
                        });
                    }

                    // Nếu có ít nhất 1 user trong khối này được hiển thị, thì hiển thị cả khối
                    if (shouldShowBlock) {
                        currentBlock.show();
                        visibleUserCount++; // Chỉ cần đếm 1 lần cho cả khối
                    }
                });

                // display line hr
                var visibleBlocks = peopleWrap.find('.dept-block:visible');
                visibleBlocks.each(function (index) {
                    if (index < visibleBlocks.length - 1) {
                        $(this).next('hr').show();
                    }
                });

                // Alert if keyword not match
                $('#no-result-msg').remove(); // delete old alert
                if (visibleUserCount === 0) {
                    peopleWrap.append('<p id="no-result-msg" class="text-center text-muted">No matching users found.</p>');
                }
            }


            // === Event ===

            // 1. dropdown value change -> call filter function
            ddlDepartment.on('change', filterUsers);

            // 2. Click search -> call filter function
            searchBtn.on('click', filterUsers);

            // 3. After type to txt search 300ms -> call filter function
            var searchTimeout;
            searchTxt.on('keyup', function () {
                clearTimeout(searchTimeout);
                searchTimeout = setTimeout(filterUsers, 300); // Debounce to avoid continuous filtering
            });



            // Call ajax to fill data in dropdown department
            function loadDepartmentsDropdown() {
                // Dont clear first option ("部門")
                ddlDepartment.find('option:not(:first)').remove();

                $.ajax({
                    type: "POST",
                    url: "DocumentReview_detail.aspx/GetDepartmentList", 
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (response) {
                        var deptList = response.d; 

                        if (deptList && deptList.length > 0) {
                            // Duyệt qua danh sách các đối tượng phòng ban
                            deptList.forEach(function (dept) {
                                // dept.DeptName is Name display
                                // dept.DeptId is value of option
                                var option = new Option(dept.DeptName, dept.DeptId);
                                ddlDepartment.append(option);
                            });
                        }
                    },
                    error: function (xhr, status, error) {
                        console.error("Lỗi khi tải danh sách phòng ban:", error);
                    }
                });
            }

            // Call ajax to fill account
            function loadAndRenderPeople() {
                peopleWrap.html('<p class="text-center">Loading data...</p>');

                $.ajax({
                    type: "POST",
                    url: "DocumentReview_detail.aspx/GetDepartmentDataFromDB",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",

                    success: function (response) {
                        var departments = response.d;
                        peopleWrap.empty();

                        if (!departments || departments.length === 0) {
                            peopleWrap.html('<p class="text-center">No data available.</p>');
                            return;
                        }

                        // --- BƯỚC 1: Render toàn bộ HTML như cũ | Render html ---
                        departments.forEach(function (dept, index) {
                            let deptHtml = `
                         <div class="dept-block" data-dept-id="${dept.DepartmentId}"> 
                        <div class="dept-title text-danger fw-bold mb-2">${dept.DepartmentName}</div>
                        <div class="dept-line">
                            `;
                            if (dept.Users && dept.Users.length > 0) {
                                dept.Users.forEach(function (user) {
                                    deptHtml += `
                            <label class="form-check form-check-inline mb-2">
                                <input class="form-check-input" type="checkbox" value="${user.UserId}" />
                                <span class="ms-1">${user.UserName}</span>
                            </label>
                        `;
                                });
                            }
                            deptHtml += `</div></div>`;
                            if (index < departments.length - 1) {
                                deptHtml += '<hr class="my-3" />';
                            }
                            peopleWrap.append(deptHtml);
                        });

                        // --- BƯỚC 2: Binding ngược lại từ textbox || Bind again to textbox after choose ---
                        // Get current text exist
                        ////var existingNamesStr = $('#<%= txtViewTargets.ClientID %>').val();

                        //if (existingNamesStr) {
                        //    // Split the string into an array of names.
                        //    // .split(',') -> ["admin", " dayi"]
                        //    // .map(name => name.trim()) -> ["admin", "dayi"] (loại bỏ khoảng trắng thừa)
                        //    var existingNames = existingNamesStr.split(',').map(name => name.trim());

                        //    // Convert the array into a Set for faster lookup.
                        //    var nameSet = new Set(existingNames);

                        //    // Browse through all the checkboxes that have just been created.
                        //    peopleWrap.find('.form-check-input').each(function () {
                        //        var checkbox = $(this);
                        //        // Get the username from the <span> tag next to it.
                        //        var userName = checkbox.siblings('span').text().trim();

                        //        // If this name is in the Set, check the box to indicate it's selected.
                        //        if (nameSet.has(userName)) {
                        //            checkbox.prop('checked', true);
                        //        }
                        //    });
                        //}

                        // --- BƯỚC 2: Binding ngược lại từ hidden field (dùng IDs thay vì names) ---
                        var existingIdsStr = $('#<%= hfViewTargetIds.ClientID %>').val();

                        if (existingIdsStr) {
                            var existingIds = existingIdsStr.split(',').map(id => id.trim());
                            var idSet = new Set(existingIds);

                            peopleWrap.find('.form-check-input').each(function () {
                                var checkbox = $(this);
                                var userId = checkbox.val().trim(); // value của checkbox chính là UserId

                                if (idSet.has(userId)) {
                                    checkbox.prop('checked', true);
                                }
                            });
                        }


                    },
                    // --- Phần error giữ nguyên ---
                    error: function (xhr, status, error) {
                        console.error("Error fetching department data:", error);
                        peopleWrap.html('<p class="text-center text-danger">Failed to load data. Please try again.</p>');
                    }
                });
            }

            // TODO: Xử lý sự kiện click nút "儲存" (Lưu)
            $('#vmSave').on('click', function () {
                let selectedNames = [];
                let selectedIds = [];

                // Retrieve ALL selected checkboxes in the modal, regardless of whether they are hidden or visible.
                $('#viewerModal .people-wrap .form-check-input:checked').each(function () {
                    // Get User ID from the 'value' property
                    selectedIds.push($(this).val());
                    // Get the username from the included span.
                    selectedNames.push($(this).siblings('span').text());
                });

                // 1. Assign the username to the textbox, separated by commas and spaces.
                //    ví dụ: "admin, dayi"
                $('#<%= txtViewTargets.ClientID %>').val(selectedNames.join(', '));

                // Lưu IDs vào hidden field (dùng khi submit form chính)
                $('#<%= hfViewTargetIds.ClientID %>').val(selectedIds.join(','));
       

                // 3. Close the modal after saving.
                var modalEl = document.getElementById('viewerModal');
                var modalInstance = bootstrap.Modal.getInstance(modalEl);
                if (modalInstance) {
                    modalInstance.hide();
                }
            });

            // TODO: Add a 'change' event to the dropdown to filter the employee list.
            ddlDepartment.on('change', function () {
                // Get DeptId from the dropdown value (ví dụ: "0042")
                var selectedDeptId = $(this).val();

                var allDeptBlocks = peopleWrap.find('.dept-block');

                if (selectedDeptId === "") {
                    // If you select "部門" (all), all items will be displayed.
                    allDeptBlocks.show();
                    peopleWrap.find('hr').show();
                } else {
                    // Hide everything first.
                    allDeptBlocks.hide();
                    peopleWrap.find('hr').hide();

                    // Only display blocks with matching data-dept-id
                    // Use jQuery's attribute filter `[data-attribute='value']`
                    var targetBlock = peopleWrap.find(`.dept-block[data-dept-id='${selectedDeptId}']`);
                    targetBlock.show();
                }
            });
});
    </script>


    <!-- Handling for checkbox version -->
    <script>
        document.addEventListener('DOMContentLoaded', function () {
            var real = document.getElementById('<%= chkVersion.ClientID %>');
        var ui = document.getElementById('ui_chkVersion');
        if (!real || !ui) return;

        // Initialize UI state based on the actual state (after postback).
        ui.checked = !!real.checked;

        // When the user changes the UI, the actual checkbox is updated.
        ui.addEventListener('change', function () {
            real.checked = ui.checked;
            if (real.onclick || typeof real.click === 'function') {
                real.click();
            }
        });
    });
    </script>

    <script>
        $(document).ready(function () {
            // Tìm đến checkbox thật của ASP.NET
            var chk = $('#<%= chkVersion.ClientID %>');

        // Tìm đến thẻ label cha của nó
        var wrapper = chk.closest('.circle-wrap');

        // Một hàm nhỏ để cập nhật class cho thẻ cha
        function updateCheckboxUI() {
            if (chk.is(':checked')) {
                wrapper.addClass('is-checked');
            } else {
                wrapper.removeClass('is-checked');
            }
        }

        // Chạy hàm này ngay khi trang tải xong để có trạng thái đúng (quan trọng cho PostBack)
        updateCheckboxUI();

        // Gắn sự kiện 'change': mỗi khi người dùng tick hoặc bỏ tick, chạy lại hàm cập nhật
        chk.on('change', updateCheckboxUI);
    });
    </script>


    <!-- Preview logic -->
    <script>
        (function () {
            function show(id) { document.getElementById(id).classList.remove('d-none'); }
            function fallback() { show('fallback'); }

            const vid = document.getElementById('<%=hidVid.ClientID%>').value;
            const ext = (document.getElementById('<%=hidExt.ClientID%>').value || '').toLowerCase();
            if (!vid) return;

            const url = 'DocumentContent.ashx?vid=' + encodeURIComponent(vid);
            const dl = document.getElementById('dlLink'); if (dl) dl.href = url;

            /* ===== DOCX ===== */
            async function renderDocx() {
                show('docxWrap');
                const target = document.getElementById('docxContainer');
                target.innerHTML = '';
                try {
                    const ab = await (await fetch(url)).arrayBuffer();
                    await window.docx.renderAsync(ab, target, null, { inWrapper: true });

                    fitDocxToWidth();                 // fit ngay sau khi render
                    window.addEventListener('resize', debounce(fitDocxToWidth, 200));
                } catch (e) {
                    console.error(e); fallback();
                }
            }

            // Fit theo chiều ngang khung trắng, bỏ viền xám (đã làm trong CSS)
            function fitDocxToWidth() {
                const stage = document.querySelector('#docxWrap .preview-stage');
                const container = document.getElementById('docxContainer');
                const docEl = container && container.querySelector('.docx');
                const firstPage = container && container.querySelector('.docx .page');
                if (!stage || !container || !docEl || !firstPage) return;

                // Tạm bỏ scale để đo đúng kích thước gốc của trang
                const prev = docEl.style.transform;
                docEl.style.transform = 'scale(1)';

                const naturalWidth = firstPage.scrollWidth || firstPage.offsetWidth || 816; // width chuẩn của 1 trang
                const avail = stage.clientWidth - 2; // trừ sai số viền
                let scale = avail / naturalWidth;
                if (scale <= 0) scale = 1;

                // Áp scale cho TOÀN BỘ tài liệu => tất cả trang dùng chung 1 tỉ lệ
                docEl.style.transform = `scale(${scale})`;

                // Ước lượng chiều cao đã scale để container chiếm đúng chỗ (không sinh scroll ngang)
                const naturalHeight = docEl.scrollHeight || docEl.offsetHeight;
                container.style.height = Math.ceil(naturalHeight * scale) + 'px';

                // căn giữa
                docEl.style.margin = '0 auto';
            }

            /* ===== PDF ===== */
            async function renderPdf() {
                show('pdfWrap');
                const container = document.getElementById('pdfContainer');
                container.innerHTML = '';
                try {
                    const pdf = await pdfjsLib.getDocument(url).promise;
                    const draw = async () => {
                        container.innerHTML = '';
                        const viewWidth = container.clientWidth;
                        for (let i = 1; i <= pdf.numPages; i++) {
                            const page = await pdf.getPage(i);
                            const vp1 = page.getViewport({ scale: 1 });
                            const scale = viewWidth / vp1.width;
                            const vp = page.getViewport({ scale });
                            const canvas = document.createElement('canvas');
                            const ctx = canvas.getContext('2d');
                            canvas.width = Math.floor(vp.width);
                            canvas.height = Math.floor(vp.height);
                            container.appendChild(canvas);
                            await page.render({ canvasContext: ctx, viewport: vp }).promise;
                        }
                    };
                    const db = debounce(draw, 250);
                    await draw();
                    window.addEventListener('resize', db);
                } catch (e) {
                    console.error(e); fallback();
                }
            }

            /* ===== XLSX ===== */
            //async function renderXlsx() {
            //    show('xlsxWrap');
            //    const container = document.getElementById('xlsxContainer');
            //    container.innerHTML = '';

            //    try {
            //        const ab = await (await fetch(url)).arrayBuffer();
            //        const wb = XLSX.read(ab, {
            //            type: 'array',
            //            cellDates: true, cellNF: true, cellStyles: true
            //        });

            //        wb.SheetNames.forEach(name => {
            //            const ws = wb.Sheets[name];
            //            const ref = ws['!ref'] || 'A1';
            //            const rng = XLSX.utils.decode_range(ref);
            //            const cols = ws['!cols'] || [];
            //            const merges = ws['!merges'] || [];

            //            // tiêu đề sheet
            //            const h = document.createElement('h6');
            //            h.className = 'mt-3';
            //            h.textContent = name;
            //            container.appendChild(h);

            //            // vùng scroll (để có thanh scroll ngang/dọc trong khung trắng)
            //            const scroller = document.createElement('div');
            //            scroller.className = 'excel-scroll';
            //            container.appendChild(scroller);

            //            // bảng chính
            //            const table = document.createElement('table');
            //            table.className = 'excel-table';
            //            scroller.appendChild(table);

            //            // colgroup lấy độ rộng từ file (wpx hoặc wch)
            //            const colgroup = document.createElement('colgroup');
            //            for (let c = rng.s.c; c <= rng.e.c; ++c) {
            //                const spec = cols[c] || {};
            //                const wpx = spec.wpx || (spec.wch ? Math.round(spec.wch * 8) : 120); // fallback 120px
            //                const col = document.createElement('col');
            //                col.style.width = wpx + 'px';
            //                colgroup.appendChild(col);
            //            }
            //            table.appendChild(colgroup);

            //            // map skip cho ô bị merge che
            //            const skip = new Set();
            //            const key = (r, c) => r + ':' + c;

            //            // dựng từng hàng
            //            for (let r = rng.s.r; r <= rng.e.r; ++r) {
            //                const tr = document.createElement('tr');

            //                for (let c = rng.s.c; c <= rng.e.c; ++c) {
            //                    if (skip.has(key(r, c))) continue;

            //                    const addr = XLSX.utils.encode_cell({ r, c });
            //                    const cell = ws[addr];
            //                    const td = document.createElement('td');

            //                    if (cell) {
            //                        const txt = XLSX.utils.format_cell(cell);
            //                        td.textContent = txt;
            //                        td.title = txt; // tooltip full
            //                        // số thì căn phải
            //                        if (cell.t === 'n') td.style.textAlign = 'right';
            //                    }

            //                    // nếu là góc trên trái của 1 merge -> set rowspan/colspan + đánh dấu skip
            //                    const m = merges.find(mg => mg.s.r === r && mg.s.c === c);
            //                    if (m) {
            //                        const rs = m.e.r - m.s.r + 1;
            //                        const cs = m.e.c - m.s.c + 1;
            //                        if (rs > 1) td.rowSpan = rs;
            //                        if (cs > 1) td.colSpan = cs;
            //                        for (let rr = m.s.r; rr <= m.e.r; ++rr) {
            //                            for (let cc = m.s.c; cc <= m.e.c; ++cc) {
            //                                if (rr === r && cc === c) continue;
            //                                skip.add(key(rr, cc));
            //                            }
            //                        }
            //                    }

            //                    tr.appendChild(td);
            //                }

            //                table.appendChild(tr);
            //            }
            //        });
            //    } catch (e) {
            //        console.error(e);
            //        fallback();
            //    }
            //}
            /* ===== XLSX ===== */
            async function renderExcel() {
                show('xlsxWrap');

                const container = document.getElementById('xlsxContainer');
                container.innerHTML = '';

                try {
                    const ab = await (await fetch(url)).arrayBuffer();

                    const wb = XLSX.read(new Uint8Array(ab), {
                        type: 'array',
                        cellDates: true,
                        cellNF: true,
                        cellStyles: true
                    });

                    if (!wb.SheetNames || wb.SheetNames.length === 0) {
                        container.innerHTML = '<div class="text-muted p-3">Excel không có sheet để hiển thị.</div>';
                        return;
                    }

                    // Khung chính Excel
                    const excelBox = document.createElement('div');
                    excelBox.className = 'excel-preview-box';
                    container.appendChild(excelBox);

                    // Thanh tab sheet
                    const tabBar = document.createElement('div');
                    tabBar.className = 'excel-sheet-tabs';
                    excelBox.appendChild(tabBar);

                    // Vùng hiển thị nội dung sheet
                    const sheetBody = document.createElement('div');
                    sheetBody.className = 'excel-sheet-body';
                    excelBox.appendChild(sheetBody);

                    function setActiveTab(index) {
                        tabBar.querySelectorAll('.sheet-tab').forEach(function (tab) {
                            const active = tab.dataset.index === String(index);
                            tab.classList.toggle('active', active);
                        });
                    }

                    function renderSheet(index) {
                        const sheetName = wb.SheetNames[index];
                        const ws = wb.Sheets[sheetName];

                        setActiveTab(index);
                        sheetBody.innerHTML = '';

                        if (!ws || !ws['!ref']) {
                            sheetBody.innerHTML = '<div class="text-muted p-3">Sheet này không có dữ liệu.</div>';
                            return;
                        }

                        const ref = ws['!ref'];
                        const rng = XLSX.utils.decode_range(ref);
                        const cols = ws['!cols'] || [];
                        const rows = ws['!rows'] || [];
                        const merges = ws['!merges'] || [];

                        // Vùng scroll riêng cho sheet
                        const scroller = document.createElement('div');
                        scroller.className = 'excel-scroll';
                        sheetBody.appendChild(scroller);

                        const table = document.createElement('table');
                        table.className = 'excel-table';
                        scroller.appendChild(table);

                        // Colgroup để giữ độ rộng cột tương đối giống file Excel
                        const colgroup = document.createElement('colgroup');

                        for (let c = rng.s.c; c <= rng.e.c; c++) {
                            const spec = cols[c] || {};
                            const col = document.createElement('col');

                            if (spec.hidden) {
                                col.style.display = 'none';
                            } else {
                                const wpx = spec.wpx || (spec.wch ? Math.round(spec.wch * 8) : 120);
                                col.style.width = wpx + 'px';
                            }

                            colgroup.appendChild(col);
                        }

                        table.appendChild(colgroup);

                        // Map merge để tra nhanh
                        const key = function (r, c) {
                            return r + ':' + c;
                        };

                        const skip = new Set();
                        const mergeMap = new Map();

                        merges.forEach(function (m) {
                            mergeMap.set(key(m.s.r, m.s.c), m);
                        });

                        for (let r = rng.s.r; r <= rng.e.r; r++) {
                            const tr = document.createElement('tr');

                            if (rows[r] && rows[r].hidden) {
                                tr.style.display = 'none';
                            }

                            if (rows[r] && rows[r].hpx) {
                                tr.style.height = rows[r].hpx + 'px';
                            }

                            for (let c = rng.s.c; c <= rng.e.c; c++) {
                                if (skip.has(key(r, c))) continue;

                                const addr = XLSX.utils.encode_cell({ r: r, c: c });
                                const cell = ws[addr];

                                const td = document.createElement('td');

                                if (cols[c] && cols[c].hidden) {
                                    td.style.display = 'none';
                                }

                                if (cell) {
                                    const txt = XLSX.utils.format_cell(cell);
                                    td.textContent = txt;
                                    td.title = txt;

                                    // Căn phải cho số / ngày giống Excel hơn
                                    if (cell.t === 'n' || cell.t === 'd') {
                                        td.style.textAlign = 'right';
                                    }
                                }

                                // Xử lý merge cell
                                const merge = mergeMap.get(key(r, c));

                                if (merge) {
                                    const rowSpan = merge.e.r - merge.s.r + 1;
                                    const colSpan = merge.e.c - merge.s.c + 1;

                                    if (rowSpan > 1) td.rowSpan = rowSpan;
                                    if (colSpan > 1) td.colSpan = colSpan;

                                    for (let rr = merge.s.r; rr <= merge.e.r; rr++) {
                                        for (let cc = merge.s.c; cc <= merge.e.c; cc++) {
                                            if (rr === r && cc === c) continue;
                                            skip.add(key(rr, cc));
                                        }
                                    }
                                }

                                tr.appendChild(td);
                            }

                            table.appendChild(tr);
                        }
                    }

                    // Tạo tab cho từng sheet
                    wb.SheetNames.forEach(function (sheetName, index) {
                        const tab = document.createElement('button');

                        // Quan trọng: tránh button submit form ASP.NET
                        tab.type = 'button';

                        tab.className = 'sheet-tab';
                        tab.dataset.index = String(index);
                        tab.textContent = sheetName;

                        tab.addEventListener('click', function () {
                            renderSheet(index);
                        });

                        tabBar.appendChild(tab);
                    });

                    // Mặc định hiển thị sheet đầu tiên
                    renderSheet(0);

                } catch (e) {
                    console.error('XLSX preview error:', e);
                    fallback();
                }
            }


            function debounce(fn, t = 200) { let h; return (...a) => { clearTimeout(h); h = setTimeout(() => fn(...a), t); }; }

            if (ext === '.docx') renderDocx();
            else if (ext === '.pdf') renderPdf();
            else if (ext === '.xlsx' || ext === '.xls') renderExcel();
            else fallback();
        })();
    </script>

    

</body>
</html>

<!-- Đa ngôn ngữ  | Language -->
<script>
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
            backend: { loadPath: 'locales/{{lng}}/DocumentReview_detail.json' }
        }, function () {
            jqueryI18next.init(i18next, $);
            updateContent();
        });
    function updateContent() {
        $('[data-i18n]').localize();
        $('#btnSubmit').val(i18next.t('save'));
    }
</script>