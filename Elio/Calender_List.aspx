<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Calender_List.aspx.cs" Inherits="Calender_List" %>
<%@ Register Src="~/WUC_Style.ascx" TagPrefix="uc1" TagName="WUC_Style" %>
<%@ Register Src="~/WUC_BottomJs.ascx" TagPrefix="uc1" TagName="WUC_BottomJs" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <title>奧林巴斯</title>
    <uc1:WUC_Style runat="server" ID="WUC_Style" />

    <%--packed multi language--%>
    <script src="https://unpkg.com/jquery@3.6.0/dist/jquery.min.js"></script>
    <script src="https://unpkg.com/i18next@21.6.14/i18next.min.js"></script>
    <script src="https://unpkg.com/jquery-i18next@1.2.1/dist/umd/jquery-i18next.min.js"></script>
    <script src="https://unpkg.com/i18next-http-backend@1.4.5/i18nextHttpBackend.min.js"></script>
    <%--packed multi language--%>

    <style>
        /* #region General CSS */
        .flex-head label {
            flex: 0 0 100px;
        }

        .flex-body label {
            flex: 0 0 70px;
        }

        .top-container {
            margin-bottom: 15px;
            display: flex;
            align-items: center;
            column-gap: 1.5rem;
        }

        .search-wrapper {
            position: relative;
            flex-shrink: 0;
        }

            .search-wrapper input {
                padding-right: 35px;
            }

            .search-wrapper .search-btn {
                padding: 0;
                border: none;
                background: transparent;
                position: absolute;
                top: 50%;
                right: 10px;
                transform: translateY(-50%);
            }

                .search-wrapper .search-btn img {
                    width: 22px;
                    height: 22px;
                    filter: invert(57%) sepia(4%) saturate(340%) hue-rotate(180deg);
                }

        .filter-wrapper {
            display: flex;
            align-items: center;
            column-gap: 1.5rem;
            flex-wrap: wrap;
        }

            .filter-wrapper .filter-item {
                font-weight: bold;
            }

        .form-check-label {
            cursor: pointer;
        }

        .calendar-container {
            position: relative;
        }

        /* 週、日下拉樣式 */
        .view-wrapper {
            position: absolute;
        }

        .view-select {
            position: relative;
            font-size: 15px;
        }

        .view-btn {
            padding: 4px 15px;
            display: flex;
            align-items: center;
            gap: 6px;
            border: 1px solid #dcdfe4;
            border-radius: 6px;
            background: #fff;
            cursor: pointer;
        }

            .view-btn .arrow {
                font-size: 10px;
            }

        .view-menu {
            display: none;
            margin: 0;
            padding: 0;
            min-width: 100px;
            position: absolute;
            top: 110%;
            left: 0;
            border: 1px solid #dcdfe4;
            border-radius: 6px;
            background: #fff;
            box-shadow: 0 8px 20px rgba(0,0,0,0.08);
            list-style: none;
            z-index: 10;
        }

            .view-menu li {
                padding: 6px 12px;
                cursor: pointer;
            }

                .view-menu li:hover {
                    background: #f5f6f8;
                }

        /* 新增按鈕 */
        .action-wrapper {
            position: absolute;
            right: 0;
        }

        .custom-sm-btn {
            padding: 4px 12px;
            font-size: 15px;
        }

        @media (max-width: 767.98px) {
            .action-wrapper {
                position: static;
                margin-bottom: 5px;
                text-align: right;
            }
        }

        /* 年+月+箭頭切換樣式 */
        #calendar-list .fc-toolbar.fc-header-toolbar {
            margin-bottom: 2rem;
        }

        #calendar-list > .fc-header-toolbar > .fc-toolbar-chunk > div:has(.fc-prev-button) {
            display: flex;
            align-items: center;
            column-gap: 5px;
            transform: translateY(4px);
        }

        #calendar-list .fc-header-toolbar .fc-prev-button,
        #calendar-list .fc-header-toolbar .fc-next-button {
            padding: 0;
            border: none;
            box-shadow: none;
            background-color: #fff;
            color: #000;
        }

        #calendar-list .fc-header-toolbar .fc-toolbar-title {
            font-size: 1.25rem;
            font-weight: bold;
        }

        @media (max-width: 991.98px) {
            .top-container {
                display: block;
            }

            .search-wrapper {
                margin-bottom: 10px;
            }

            #calendar-list .fc-toolbar.fc-header-toolbar {
                margin-bottom: 1rem;
            }

            #calendar-list > .fc-header-toolbar > .fc-toolbar-chunk > div:has(.fc-prev-button) {
                transform: translateY(0);
            }
        }

        /* 行事曆日期 */
        #calendar-list .fc-col-header-cell-cushion {
            text-decoration: none;
        }

        .custom-day-header {
            color: #333;
            font-size: 14px;
        }

            .custom-day-header .top {
                margin-bottom: 5px;
            }

        @media (max-width: 767.98px) {
            .custom-day-header {
                padding: 3px 0;
                display: flex;
                column-gap: 5px;
            }

                .custom-day-header .top {
                    margin-bottom: 0;
                }
        }

        /* 行事曆代辦事項 */
        .custom-event {
            font-size: 13px;
        }

            .custom-event .title {
                overflow: hidden;
            }

            .custom-event .time {
                white-space: nowrap;
                overflow: hidden;
            }

        /* #endregion */

        /* #region Css for column time */
        /* 1. Ép độ rộng cho thẻ cột (colgroup) - Đây là phần quan trọng nhất để không bị đè vạch */
        .fc-timegrid colgroup col:first-child {
            width: 100px !important; /* Bạn có thể tăng lên 110px hoặc 120px nếu muốn rộng hơn */
        }

        /* 2. Đảm bảo các ô tiêu đề và ô giờ nhận đúng độ rộng */
        .fc .fc-timegrid-axis,
        .fc .fc-timegrid-slot-label {
            width: 100px !important;
            min-width: 100px !important;
            padding: 0 !important;
        }

        /* 3. Căn giữa nội dung chữ (giờ và chữ Toàn thiên) */
        .fc-timegrid-slot-label-cushion,
        .fc-timegrid-axis-cushion {
            display: block !important;
            text-align: center !important;
            width: 100% !important;
            text-transform: uppercase !important;
            white-space: nowrap !important;
        }

        /* 4. Đảm bảo khung chứa không bị lệch */
        .fc-timegrid-axis-frame,
        .fc-timegrid-slot-label-frame {
            justify-content: center !important;
            width: 100% !important;
        }

        /* 5. Căn giữa chữ "Cả ngày" (All day) */
        .fc-timegrid-axis-cushion {
            padding: 5px 0 !important;
        }
        /* #endregion */

        /* #region CSS for Event in calendar */
        /* Chỉnh chữ trong sự kiện thành màu đen, đậm và dễ đọc hơn */
        .fc-event-main,
        .fc-event-title,
        .fc-event-time {
            color: #333 !important; /*Màu xám đậm/đen */
            font-weight: 600 !important; /* Độ đậm vừa phải */
            font-size: 13px !important;
            padding: 1px 3px !important;
        }

        /* Loại bỏ viền trắng mặc định của FullCalendar để khối màu trông mượt hơn */
        .fc-v-event, .fc-h-event {
            border: none !important;
            box-shadow: 0 1px 2px rgba(0,0,0,0.1) !important; /*Đổ bóng nhẹ cho khối sự kiện nổi lên */
        }
        /* #endregion */

        /* #region Css for checkbox department */
        /* Ép checkbox hiển thị mã màu từ thuộc tính data-bg */
        .filter-item .form-check-input {
            appearance: none; /* Vô hiệu hóa giao diện mặc định của trình duyệt */
            -webkit-appearance: none;
            width: 18px;
            height: 18px;
            border: 1px solid #dee2e6;
            border-radius: 4px;
            cursor: pointer;
            vertical-align: middle;
            position: relative;
            transition: all 0.2s;
        }

            /* Hiển thị dấu tích trắng khi được chọn */
            .filter-item .form-check-input:checked::after {
                content: "✓";
                color: #fff;
                position: absolute;
                top: 50%;
                left: 50%;
                transform: translate(-50%, -50%);
                font-size: 12px;
                font-weight: bold;
            }
        /* #endregion */

        /* #region CSS for modal */
        /* --- CSS CHO MODAL THỦ CÔNG --- */
        /* 1. Container bao quanh Modal */
.custom-modal {
    display: none;
    position: fixed;
    z-index: 9999;
    left: 0;
    top: 0;
    width: 100%;
    height: 100%;
    /* QUAN TRỌNG: Cho phép cuộn dọc khi nội dung dài hơn màn hình */
    overflow-y: auto; 
    /* QUAN TRỌNG: Đảm bảo padding để Modal không dính sát mép trên/dưới */
    padding: 30px 10px; 
}

/* 2. Lớp nền mờ phía sau */
.modal-overlay {
    position: fixed; /* Đổi từ absolute sang fixed để nó luôn che phủ khi cuộn */
    top: 0;
    left: 0;
    width: 100%;
    height: 100%;
    background-color: rgba(0,0,0,0.5);
    z-index: -1; /* Nằm dưới modal-content */
}

/* 3. Khung trắng chứa nội dung */
.modal-content {
    position: relative;
    background-color: #fff;
    /* QUAN TRỌNG: Chỉnh margin cho cân đối khi cuộn */
    margin: 0 auto; 
    padding: 0;
    width: 100%;
    max-width: 500px; /* Độ rộng tối đa */
    border-radius: 8px;
    box-shadow: 0 4px 20px rgba(0,0,0,0.2);
    /* Giữ nguyên animation của bro */
    animation: slideDown 0.3s ease-out;
}

        @keyframes slideDown {
            from {
                transform: translateY(-50px);
                opacity: 0;
            }

            to {
                transform: translateY(0);
                opacity: 1;
            }
        }

        .modal-header {
            padding: 15px 20px;
            border-bottom: 1px solid #eee;
            display: flex;
            justify-content: space-between;
            align-items: center;
        }

            .modal-header h5 {
                margin: 0;
                font-size: 1.1rem;
                color: #333;
            }

        .close-modal {
            cursor: pointer;
            font-size: 24px;
            color: #999;
        }

        .modal-body {
                padding: 20px;
    max-height: 70vh; /* Giới hạn chiều cao tối đa của vùng nội dung là 70% màn hình */
    overflow-y: auto; /* Nếu nội dung vẫn quá dài thì chỉ cuộn riêng phần body */
        }

        .info-group {
            margin-bottom: 15px;
        }

            .info-group label {
                display: block;
                font-weight: bold;
                color: #666;
                font-size: 0.85rem;
                margin-bottom: 3px;
            }

            .info-group p {
                margin: 0;
                color: #333;
                font-size: 1rem;
                padding: 5px 0;
            }

        .modal-footer {
            padding: 15px 20px;
            border-top: 1px solid #eee;
            text-align: right;
            display: flex;
            justify-content: center;
            gap: 10px;
        }

        .custom-modal textarea.form-control:disabled {
    background-color: #fdfdfd;
    border: 1px solid #ced4da;
    color: #555;
}


        .info-row { display: flex; gap: 15px; }
.flex-1 { flex: 1; }
.gap-2 { gap: 10px; }
.d-flex { display: flex; }
.mt-3 { margin-top: 1rem; }

/* Tùy chỉnh giao diện input khi bị disabled */
.custom-modal .form-control:disabled {
    background-color: #f8f9fa;
    border: 1px solid #ddd;
    color: #333;
    opacity: 1; /* Giúp chữ không bị mờ quá trên một số trình duyệt */
    cursor: not-allowed;
}

/* Đảm bảo icon lịch và đồng hồ vẫn hiện diện */
input[type="date"]::-webkit-calendar-picker-indicator,
input[type="time"]::-webkit-calendar-picker-indicator {
    opacity: 0.5;
}



/* CSS cho các ô Input trong Modal khi bị khóa */
.custom-modal .form-control:disabled {
    background-color: #fdfdfd; /* Màu nền trắng xám rất nhẹ */
    color: #333;               /* Giữ màu chữ đậm cho dễ đọc */
    border: 1px solid #ced4da; /* Viền rõ ràng */
    opacity: 1;                /* Chống bị mờ trên iOS/Safari */
    cursor: default;           /* Đổi con trỏ chuột về mặc định thay vì not-allowed nếu muốn */
}

/* Làm cho nhãn (label) trông "pro" hơn */
.info-group label {
    font-size: 12px;
    text-transform: uppercase;
    letter-spacing: 1px;
    color: #888;
    margin-bottom: 5px;
}

        /*#endregion*/

        /*#region Css for switch */
        /* Toggle Switch */
.switch {
    position: relative;
    display: inline-block;
    width: 45px;
    height: 22px;
}

.switch input { display: none; }

.slider {
    position: absolute;
    cursor: pointer;
    top: 0; left: 0; right: 0; bottom: 0;
    background-color: #ccc;
    transition: .4s;
    border-radius: 34px;
}

.slider:before {
    position: absolute;
    content: "";
    height: 16px; width: 16px;
    left: 3px; bottom: 3px;
    background-color: white;
    transition: .4s;
    border-radius: 50%;
}

input:checked + .slider { background-color: #4caf50; }
input:checked + .slider:before { transform: translateX(23px); }


/* 1. Khi Switch bị disabled: Ép phông nền về màu xám nhạt */
.switch input:disabled + .slider {
    background-color: #d5d5d5 !important; /* Màu xám */
    opacity: 1; /* Hoặc 0.7 nếu muốn mờ đi một chút */
    cursor: not-allowed;
}

/* 2. Đảm bảo cái nút tròn (knob) bên trong vẫn hiện rõ */
.switch input:disabled + .slider:before {
    background-color: #f5f5f5 !important; /* Màu trắng xám cho nút tròn */
}

/* 3. Tùy chọn: Nếu bro vẫn muốn người ta nhận ra nó đang "On" nhưng bị xám, 
      có thể dùng màu xanh lá cực nhạt (desaturated green) như sau: */
/*
.switch input:checked:disabled + .slider {
    background-color: #a5d6a7 !important; 
}
*/

/*#endregion */


        /* Đổi màu đường kẻ chỉ giờ hiện tại */
.fc .fc-now-indicator-line {
    border-color: blue !important; /* Màu đỏ đậm */
    border-width: 2px !important;    /* Làm đường kẻ dày hơn một chút */
}

/* Đổi màu dấu chấm nhỏ ở đầu đường kẻ */
.fc .fc-now-indicator-arrow {
    border-top-color: blue !important;
    border-bottom-color: blue !important;
}

    </style>

</head>
<body>
    <form id="form1" runat="server">
        <div class="container-fluid h-100 d-flex flex-column p-0 custom-wrap">
          <article class="wrapper">
            <div class="wrap-right">
              <div class="card cards card-inner">
                <div class="card-body p-0">
                  <div class="container-fluid"> 
                         <section class='content bg-white-raduis'>
                             <div class='container-fluid'>

                                 <div class='top-container'>
                                     <div class='search-wrapper'>
                                         <input id="keyword" name="keyword" class='form-control' type='search' placeholder='' />
                                         <button id='span_Send' class='search-btn' type='button'><img src='images/glass.png' alt='搜尋'></button>
                                     </div>

                                     
                                     <!-- Label - checkbox department -->
                                     <div class='filter-wrapper'>
                                         <asp:Repeater ID="rptDepartments" runat="server">
                                             <ItemTemplate>
                                                 <div class='filter-item form-check'>
                                                     <%-- Sử dụng Eval để đổ dữ liệu từ Backend vào các thuộc tính --%>
                                                     <input id='<%# Eval("ID") %>'
                                                         value='<%# Eval("Name") %>'
                                                         type='checkbox'
                                                         class='form-check-input'
                                                         data-bg='<%# Eval("ColorCode") %>'
                                                         checked>
                                                     <label for='<%# Eval("ID") %>' class='form-check-label'>
                                                         <%# Eval("Name") %>
                                                     </label>
                                                 </div>
                                             </ItemTemplate>
                                         </asp:Repeater>
                                     </div>

                                 </div>


                                 <div class="calendar-container">
                                     <div class="view-wrapper">
                                         <div class="view-select">
                                             <button id="viewBtn" class="view-btn" type="button"><span data-i18n="view_week">週</span><span class="arrow">▼</span></button>

                                             <ul id="viewMenu" class="view-menu">
                                                 <li data-view="timeGridWeek" data-i18n="view_week">週</li>
                                                 <li data-view="timeGridDay" data-i18n="view_day">日</li>
                                             </ul>
                                         </div>
                                     </div>

                                     <div class="action-wrapper">
                                         <input id="btn_add" name="btn_add" type="button" class="btn btn-red custom-sm-btn"
                                             data-i18n="[value]btn.add">
                                     </div>
             
                                     <!-- 行事曆 value="+ 新增"  -->
                                     <div id='calendar-list'></div>
                                 </div>


                             </div>
                         </section>
                  </div>
                </div>
              </div>
            </div>
          </article>
        </div>



        <!-- Modal detail of event -->
        <div id="eventModal" class="custom-modal">
            <div class="modal-overlay"></div>
            <div class="modal-content">
                <div class="modal-header">
                    <h5 data-i18n="tt_info">Info event title</h5>
                    <span class="close-modal">&times;</span>

                    

                </div>
                <div class="modal-body">

                    <div class="info-group">
                        <label class="switch">
                            <input type="checkbox" id="chkIspublic" runat="server" ClientIDMode="Static">
                            <span class="slider"></span>
                        </label>
                    </div>

                    <div class="info-group">
                        <label data-i18n="tt_title">title of event</label>
                        <input type="text" id="md-title" class="form-control" disabled/>
                    </div>
                    <div class="info-group">
                        <label data-i18n="tt_dept">department</label>
                        <p id="md-dept"></p>
                    </div>
                    <div class="info-group">
                        <label data-i18n="tt_start">start from</label>
                        <div class="d-flex gap-2">
                            <input type="date" id="md-start-date" class="form-control" onkeydown="return false;" disabled/>
                            <input type="time" id="md-start-time" class="form-control" onkeydown="return false;" disabled/>
                        </div>
                    </div>
                    <div class="info-group">
                        <label data-i18n="tt_end">End</label>
                        <div class="d-flex gap-2">
                            <input type="date" id="md-end-date" class="form-control" onkeydown="return false;" disabled/>
                            <input type="time" id="md-end-time" class="form-control" onkeydown="return false;" disabled/>
                        </div>
                    </div>
                    <div class="info-group mt-3">
                        <label data-i18n="tt_content">Content</label>
                        <textarea id="md-content" class="form-control" rows="3" disabled style="resize: none;"></textarea>
                    </div>
                </div>
                <div class="modal-footer">

                    <!-- Nhóm 1: View mode -> when user click to event, this block will show -->
                    <div id="group-view">
                        <button type="button" class="btn btn-blue" id="btn-edit-event" data-i18n="btn.edit">Edit</button>
                        <button type="button" class="btn btn-red" id="btn-delete-event" data-i18n="btn.delete">Delete</button>
                    </div>

                    <!-- Nhóm 2: Edit mode (auto hide) -> this block will show when user click to edit -->
                    <div id="group-edit" style="display: none;">
                        <button type="button" class="btn btn-success" id="btn-save-event" data-i18n="btn.save">Save</button>
                        <button type="button" class="btn btn-secondary" id="btn-cancel-edit" data-i18n="btn.cancel">Cancel</button>
                    </div>

                </div>
            </div>
        </div>


    </form>
</body>
</html>

<script src="<%= ResolveUrl("~/js/index.global.min.js") %>"></script>


<!-- Change language -->
<script>
    function getCookie(name) {
        var match = document.cookie.match(new RegExp("(^| )" + name + "=([^;]+)"));
        if (match) return match[2];
        return null;
    }

    var savedLang = getCookie("lang") || "en"; // default: en

    i18next.use(i18nextHttpBackend).init(
        {
            lng: savedLang,
            debug: true,
            fallbackLng: "en",
            backend: {
                loadPath: "locales/{{lng}}/Calender_List.json",
            },
        },
        function (err, t) {
            jqueryI18next.init(i18next, $);
            console.log("i18next current lang:", i18next.language); // ✅ Đặt ở đây
            updateContent(); // dịch toàn trang + cập nhật label
        }
    );

    function updateContent() {
        $("[data-i18n]").localize();
        //$("#btnSubmit").val(i18next.t("save")); // áp dụng JSON giữ nguyên asp:Button
        $("#btn_add").val(i18next.t("btn.add"));

        // Thêm dòng này để cập nhật lại giao diện lịch khi đổi ngôn ngữ
        // Add this block to change language in Calender
        //if (typeof calendar !== 'undefined') {
        //    // Cập nhật locale của FullCalendar (nếu cần)
        //    calendar.setOption('locale', i18next.language === 'zh' ? 'zh-tw' : 'en');
        //    calendar.render();
        //}
        // 2. Kiểm tra biến calendar toàn cục (window.calendar)
        if (window.myCalendar) {
            let lang = i18next.language;
            let fcLocale = lang === 'zh' ? 'zh-tw' : (lang === 'vi' ? 'vi' : 'en');

            window.myCalendar.setOption('locale', fcLocale);
            window.myCalendar.setOption('allDayText', i18next.t('all_day'));

            // Cập nhật lại màu sắc checkbox khi đổi ngôn ngữ (nếu cần)
            updateCheckboxBg();

            window.myCalendar.render();
        }
    }
</script>


<!-- Permission helper -->
<script>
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

    // 新增 -- Add
    $('#btn_add').on('click', function (e) {
        e.preventDefault();
        checkPerm("Calender_List.aspx", 2).then(function (allowed) {
            if (allowed) {
                window.location.href = "Calender.aspx";
            }
            else //alert("無權限！");
            {
                alert(i18next.t("alert.notallow"));
            }
        });
    });

</script>


<!-- Handle calendar -->
<script>
    //#region Helper function

    //行事曆結束日期須再加一天(套件結束日不會計算)
    function endDate(dateString) {
        let endDate = new Date(dateString);
        endDate.setDate(endDate.getDate() + 1);
        endDate = endDate.toISOString().split('T')[0];
        return endDate;
    }


    //判斷部門是否checked改變顏色
    function updateCheckboxBg() {
        $(".filter-item input[type='checkbox']").each(function () {
            let color = $(this).data('bg');
            if ($(this).is(":checked")) {
                $(this).css({ 'backgroundColor': color, 'borderColor': color });
            } else {
                $(this).css({ 'backgroundColor': '#fff', 'borderColor': '#dee2e6' });
            }
        });
    }


    // function control limit day
    function addDays(dateStr, days) {
        let result = new Date(dateStr);
        result.setDate(result.getDate() + days);
        return result.toISOString().split('T')[0];
    }



    //#endregion

    $(document).ready(function(){

        //行事曆
        const isMobile = $(window).width() < 768;
        const calendarEl = document.getElementById('calendar-list');
        window.myCalendar = new FullCalendar.Calendar(calendarEl, {
            initialView: isMobile ? 'timeGridDay' : 'timeGridWeek', // mobile see day. pc see week
            nowIndicator: true,  // red line display present time
            contentHeight: 'auto',
            headerToolbar: {
                left: '',
                center: 'prev,title,next',
                right: '' 
            },
            firstDay: 1,    // day star of the week is monday -> remove or change it to '0' to start with sunday
            slotMinTime: '07:00:00', // from time
            slotMaxTime: '20:00:00', // to time
            events: [],  // Event list will be fill by ajax
            // Format column Time -> en: 8AM/PM, vi: 8H
            slotLabelContent: function (arg) {
                let hour = arg.date.getHours();
                let lang = i18next.language;

                // vi
                if (lang === 'vi') {
                    let suffix = hour < 12 ? " SA" : " CH"; // use it if want to show SA\CH not use 'H'
                    return { html: `<div>${hour < 10 ? '0' + hour : hour} H</div>` };
                }

                // en
                return arg.text;
            },

            // Logic hide-show event depend on checkbox department and keyword
            eventClassNames: function (info) {
                let keyword = $('#keyword').val().trim();
                if (keyword !== "") return []; 

                let projects = [];

                // 1. Quét tất cả checkbox đang được chọn, lấy giá trị (tên phòng ban) bỏ vào mảng projects
                // 1. Scan all checkbox, get value of checked box put in projects array
                $(".filter-item input[type='checkbox']:checked").each(function () {
                    projects.push($(this).val());
                });

                // 2. Kiểm tra xem 'project' của sự kiện này có nằm trong danh sách đang chọn không
                // 2. let check attribute 'project' of event exist in project array or not
                let isVisible = projects.length > 0 && projects.includes(info.event.extendedProps.project);

                // 3. Nếu không nằm trong danh sách chọn, thêm class 'd-none' (ẩn đi)
                // 3. If it not exits in projects arry then add class 'd-none' (hide it)
                return isVisible ? [] : ['d-none'];
            },
            windowResize: function() {
                //手機版預設會變有滾軸，設定高度自適應
                window.myCalendar.setOption('contentHeight', 'auto');
                window.myCalendar.updateSize();
            },
            // Customize header (date/day/month) depend on language
            dayHeaderContent: function (arg) {
                const date = arg.date;
                const lang = i18next.language; // get current language

                // Tự động lấy tên Thứ (short: Mon, long: Monday)
                const week = date.toLocaleDateString(lang, { weekday: 'long' });

                // Tự động lấy tên Tháng (short: Jan, long: January)
                const month = date.toLocaleDateString(lang, { month: 'short' });

                const day = date.getDate();

                return {
                    html: `
                        <div class="custom-day-header">
                            <div class="top">${week}</div>
                            <div class="middle">${day}</div>
                            <div class="bottom">${month}</div>
                        </div>
                    `
                }
            },
            // Show tool when hover in event
            eventDidMount: function (info) {
                let lang = i18next.language; // get current language

                // 1. Lấy dữ liệu gốc đã lưu trong extendedProps
                let originalStart = info.event.extendedProps.originalStart; // get start time from ajax
                let originalEnd = info.event.extendedProps.originalEnd;     // get end time from ajax

                // 2. Định dạng lại Ngày + Giờ theo ngôn ngữ  -- format display
                let displayStart = formatDateTimeByLang(originalStart, lang);
                let displayEnd = formatDateTimeByLang(originalEnd, lang);

                // 3. Lấy nhãn từ i18next -- get language by key
                let lblTitle = i18next.t('tt_title');
                let lblDept = i18next.t('tt_dept');
                let lblStart = i18next.t('tt_start');
                let lblEnd = i18next.t('tt_end');


                // 4. Tạo nội dung Tooltip -- Build content of tooltip
                let tooltipText = `${lblTitle}: ${info.event.title}\n` +
                    `${lblDept}: ${info.event.extendedProps.project}\n` +
                    `${lblStart}: ${displayStart}\n` +
                    `${lblEnd}: ${displayEnd}`;

                // Gán vào Tooltip -- Assing to tooltip
                info.el.setAttribute('title', tooltipText);
            },
            eventClick: function (info) {
                let lang = i18next.language;
                let event = info.event;

                // TRUY CẬP VÀO extendedProps
                let props = event.extendedProps;

                // Kiểm tra lại logic dựa trên props
                let status = (props.ispublic === true || props.ispublic === "True" || props.ispublic === "1" || props.ispublic === 1);

                console.log("Giá trị ispublic thực tế:", props.ispublic); // Kiểm tra giá trị thô
                console.log("Trạng thái sau khi check logic:", status);  // Sẽ ra true nếu DB là 1

                // Gán vào Switch
                $('#chkIspublic').prop('checked', status);
                // 1. Reset: Luôn khóa tất cả input khi vừa mở Modal
                // 1. Always disabled control date & time when open modal   
                // 2. Khóa Switch (Chế độ xem)
                $('#chkIspublic').prop('disabled', true);
                $('.modal-body .form-control').prop('disabled', true);
                $('#group-view').show();  // show button edit - delete
                $('#group-edit').hide();  // hide button save - cancel

                // RESET NÚT XÓA: Trả lại chữ "Xóa" và mở khóa nút
                $('#btn-delete-event')
                    .prop('disabled', false)
                    .text(i18next.t('btn.delete') || "Xóa") // Dùng i18next để lấy lại chữ "Xóa"
                    .removeClass('btn-secondary').addClass('btn-red'); 


                // 2. Lấy chuỗi gốc từ extendedProps (Ví dụ: "2026-01-30T10:00:00")
                // 2. Get original string from server (data was called by loadEventsFromServer)
                let originalStart = event.extendedProps.originalStart;
                let originalEnd = event.extendedProps.originalEnd;

                // 3. Tách Ngày và Giờ - Split date and time depend on 'T'
                // Split theo chữ 'T'
                let startParts = originalStart.split('T');
                let endParts = originalEnd.split('T');


                // Get today
                let today = new Date();
                today.setHours(0, 0, 0, 0);

                // get end date of event
                let eventEndDate = new Date(originalEnd.split('T')[0]);
                eventEndDate.setHours(0, 0, 0, 0);

                // if this event was done before today > hide button edit and delete
                if (eventEndDate < today) {
                    $('#btn-edit-event').hide();   
                    $('#btn-delete-event').hide(); 
                } else {
                    $('#btn-edit-event').show();   
                    $('#btn-delete-event').show();
                }


                // 4. Gán vào các Input tương ứng
                // 4. Assign to control
                $('#md-title').val(event.title);
                $('#md-dept').text(event.extendedProps.project);

                // Gán Ngày (YYYY-MM-DD) -- assign date
                $('#md-start-date').val(startParts[0]);
                $('#md-end-date').val(endParts[0]);

                // Gán Giờ (HH:mm) - Lấy 5 ký tự đầu của phần giờ -- assign time, get 5 character
                $('#md-start-time').val(startParts[1].substring(0, 5));
                $('#md-end-time').val(endParts[1].substring(0, 5));

                // Gán nội dung vào textarea -- assign to content
                $('#md-content').val(event.extendedProps.content || "");

                // control content will be disabled when modal open
                $('#md-content').prop('disabled', true);


                // --- SỰ KIỆN NÚT CHỈNH SỬA || Edit Event ---
                $('#btn-edit-event').off('click').on('click', function () {

                    // check permission
                    checkPerm("Calender_List.aspx", 3).then(function (allowed) {
                        if (allowed) {

                            let today = new Date().toISOString().split('T')[0]; // YYYY-MM-DD
                            let sDateVal = $('#md-start-date').val();
                            let eDateVal = $('#md-end-date').val();

                            // Show block button save - cancel, hide block button edit - delete
                            $('#group-view').hide();
                            $('#group-edit').show();
                            $('#md-title, #md-content, .switch').prop('disabled', false); // open control title and content for modify
                            $('#chkIspublic').prop('disabled', false);

                            // --- XỬ LÝ 3 CASE NHƯ BRO MÔ TẢ ---
                            // --- Handle 3 case
                            if (sDateVal < today) {
                                // CASE A: Sự kiện đã bắt đầu từ trước (1/2 < 3/2)
                                // Case A: event was started
                                $('#md-start-date, #md-start-time').prop('disabled', true); // disabled start date and start time
                                $('#md-end-date, #md-end-time').prop('disabled', false);    // open end date and end time

                                // Picker ngày kết thúc: min là hôm nay, max là StartDate + 30 ngày
                                // end date can choose today, but it cannot choose end date more than 30 days from start date
                                $('#md-end-date').attr('min', today);
                                $('#md-end-date').attr('max', addDays(sDateVal, 30)); //--> control 30 days
                            }
                            else if (sDateVal === today && eDateVal === today) {
                                // CASE B: Sự kiện trong ngày hôm nay (3/2 === 3/2)
                                // Case B: Event in today
                                $('#md-start-date, #md-end-date').prop('disabled', true);   // disable 2 control date
                                $('#md-start-time, #md-end-time').prop('disabled', false);  // open 2 control time
                            }
                            else {
                                // CASE C: Sự kiện tương lai (10/2 > 3/2)
                                // Case C: Event not yet occurred
                                $('.modal-body .form-control').prop('disabled', false);     // show all control

                                // Ngày bắt đầu min là hôm nay - start date can not choose before today
                                $('#md-start-date').attr('min', today);
                                // Ngày kết thúc min là Ngày bắt đầu, max là StartDate + 30 ngày
                                // max end date is 30 days, user can choose end date is today
                                $('#md-end-date').attr('min', sDateVal);
                                $('#md-end-date').attr('max', addDays(sDateVal, 30));
                            }

                            $('#md-title').focus();

                        }
                        else //alert("無權限！");
                        {
                            alert(i18next.t("alert.notallow"));
                        }
                    })                 
                });

                // --- SỰ KIỆN NÚT HỦY || Cancel button ---
                $('#btn-cancel-edit').off('click').on('click', function () {
                    // --- 1. Reset giao diện nút và khóa input ---
                    $('.modal-body .form-control').prop('disabled', true);
                    $('#chkIspublic').prop('disabled', true);
                    $('#group-view').show();
                    $('#group-edit').hide();

                    // --- 2. Lấy dữ liệu gốc từ đối tượng event ---
                    // Chú ý: event ở đây được lấy từ hàm eventClick cha
                    let data = event.extendedProps;

                    // DEBUG: Bro nhấn F12, chọn tab Console để xem dòng này có hiện dữ liệu ko nhé
                    console.log("Dữ liệu gốc khi nhấn Hủy:", data);

                    // --- 3. Trả lại giá trị cho các control ---

                    // Tiêu đề và Nội dung
                    $('#md-title').val(event.title);
                    $('#md-content').val(data.content || "");

                    // Xử lý Checkbox (ispublic)
                    // Kiểm tra đa luồng: hỗ trợ cả kiểu boolean true/false và string "True"/"1"
                    let isChecked = (data.ispublic === true || data.ispublic === "True" || data.ispublic === "1" || data.ispublic === 1);
                    $('#chkIspublic').prop('checked', isChecked);

                    // Xử lý Ngày và Giờ (Tách chuỗi ISO)
                    if (data.originalStart && data.originalEnd) {
                        let startParts = data.originalStart.split('T');
                        let endParts = data.originalEnd.split('T');

                        // Gán ngày
                        $('#md-start-date').val(startParts[0]);
                        $('#md-end-date').val(endParts[0]);

                        // Gán giờ (Lấy đúng 5 ký tự HH:mm)
                        //if (startParts[1]) $('#md-start-time').val(startParts[1].substring(0, 5));
                        //if (endParts[1]) $('#md-end-time').val(endParts[1].substring(0, 5));

                        if (startParts.length > 1) {
                            $('#md-start-time').val(startParts[1].substring(0, 5));
                        }
                        if (endParts.length > 1) {
                            $('#md-end-time').val(endParts[1].substring(0, 5));
                        }
                    }
                });

                // --- SỰ KIỆN NÚT LƯU | Save button ---
                $('#btn-save-event').off('click').on('click', function () {
                    // 1. Lấy ID của sự kiện
                    // 1. Get id of event
                    let eventId = event.id;

                    var isPublic = $('#chkIspublic').is(':checked') ? 1 : 0;


                    // 2. Thu thập dữ liệu từ các Input trong Modal
                    // 2. Get data from control
                    let updateData = {
                        id: eventId,
                        ispublic: isPublic,
                        title: $('#md-title').val().trim(),
                        content: $('#md-content').val().trim(),
                        startDate: $('#md-start-date').val(),
                        startTime: $('#md-start-time').val(),
                        endDate: $('#md-end-date').val(),
                        endTime: $('#md-end-time').val()
                    };

                    // 3. Kiểm tra nhanh (Validation)
                    // 3. Validate value
                    if (updateData.title === "") {
                        alert(i18next.t('alert.empty_title') || "Vui lòng nhập tiêu đề!");
                        $('#md-title').focus();
                        return;
                    }

                    // 4. Gọi AJAX gửi dữ liệu về Backend
                    // 4. Call function update on backend by ajax
                    $.ajax({
                        type: "POST",
                        url: "Calender_List.aspx/UpdateEvent", 
                        data: JSON.stringify({ data: updateData }), // send data
                        contentType: "application/json; charset=utf-8",
                        dataType: "json",
                        beforeSend: function () {
                            // Khóa nút và hiện trạng thái chờ
                            //$('#btn-save-event').prop('disabled', true).text("...");
                        },
                        success: function (response) {
                            // Giả sử Backend trả về "1" nếu thành công
                            if (response.d === "1") {
                                alert(i18next.t('update_success') || "Đã cập nhật sự kiện thành công!");

                                // Đóng modal - Close modal
                                $('#eventModal').fadeOut(200);

                                // Reload to update new event ui
                                loadEventsFromServer();
                            } else {
                                alert(i18next.t('update_fail') || "Lỗi: Không thể cập nhật sự kiện.");
                                $('#btn-save-event').prop('disabled', false).text(i18next.t('btn.save'));
                            }
                        },
                        error: function (xhr, status, error) {
                            console.error("Lỗi AJAX Lưu:", error);
                            alert("Đã xảy ra lỗi khi kết nối với máy chủ.");
                            $('#btn-save-event').prop('disabled', false).text(i18next.t('btn.save'));
                        }
                    });
                });

                // --- SỰ KIỆN NÚT XÓA || Delete button ---
                $('#btn-delete-event').off('click').on('click', function () {

                    // get event id
                    let eventId = event.id; 
                    console.log(eventId);

                    // Check permission of account
                    checkPerm("Calender_List.aspx", 4).then(function (allowed) {
                        if (allowed) {
                            if (confirm(i18next.t('confirm_delete') || "Bạn có chắc chắn muốn xóa sự kiện này?")) {
                                //  Gọi AJAX gửi ID về Backend
                                // Call delete function on server by ajax
                                $.ajax({
                                    type: "POST",
                                    url: "Calender_List.aspx/DeleteEvent", 
                                    data: JSON.stringify({ id: eventId }), 
                                    contentType: "application/json; charset=utf-8",
                                    dataType: "json",
                                    beforeSend: function () {
                                        // Có thể hiện loading ở đây nếu muốn
                                        //$('#btn-delete-event').prop('disabled', true).text("...");
                                    },
                                    success: function (response) {
                                        // Backend trả về kết quả thành công (giả sử trả về "1")
                                        if (response.d === "1") {
                                            alert(i18next.t('delete_success') || "Đã xóa sự kiện thành công!");

                                            // Đóng modal mượt mà - close modal
                                            $('#eventModal').fadeOut(200);

                                            // Reload to update new event ui
                                            loadEventsFromServer();
                                        } else {
                                            alert(i18next.t('delete_fail') || "Lỗi: Không thể xóa sự kiện này.");
                                            $('#btn-delete-event').prop('disabled', false).text(i18next.t('btn.delete'));
                                        }
                                    },
                                    error: function (xhr) {
                                        // Message từ backend
                                        var msg = xhr.responseJSON
                                            ? xhr.responseJSON.Message
                                            : xhr.responseText;

                                        alert("Error: " + msg);
                                        $('#btn-delete-event').prop('disabled', false).text(i18next.t('btn.delete'));
                                    }
                                });
                            }
                        }
                        else //alert("無權限！");
                        {
                            alert(i18next.t("alert.notallow"));
                        }
                    });

                    
                });

                // 4. Hiện modal - show modal
                $('#eventModal').fadeIn(200);
            }


        });

        window.myCalendar.render();
        
        loadEventsFromServer();  // Call funtion load event from DB

        updateCheckboxBg();

        //#region Event on UI

        //部門切換 -- when change checkbox department
        $(document).on("change", ".filter-item input[type='checkbox']", function() {
            //calendar.render();
            window.myCalendar.render();
            updateCheckboxBg();
        });


        //週、日切換 -- dropdown change see by day or week
        $('.calendar-container').on('click', '.view-btn', function(e) {
            e.stopPropagation();
            $('.view-menu').toggle();
        });

        $('.calendar-container').on('click', '.view-menu li', function(e) {
            const view = $(this).data('view');
            const text = $(this).text();
            window.myCalendar.changeView(view); 

            $('.view-btn').html(text + ' <span class="arrow">▼</span>');
            $('.view-menu').hide();
        });

        $(document).on('click', function () {
            $('.view-menu').hide();
        });

        //手機版只顯示日
        if (isMobile) {
            $('.view-wrapper').hide();
        }

        // Sự kiện click nút kính lúp -- event when click search icon
        $(document).on('click', '#span_Send', function (e) {
            e.preventDefault();
            loadEventsFromServer();
        });

        // Sự kiện nhấn phím Enter trong ô input tìm kiếm -- event when enter after fill keyword
        $(document).on('keypress', '#keyword', function (e) {
            if (e.which == 13) { // 13 là mã phím Enter
                e.preventDefault();
                loadEventsFromServer();
            }
        });

        //#endregion


        // Close modal when click 'X'
        $(document).on('click', '.close-modal, .modal-overlay', function () {
            $('#eventModal').fadeOut(200);
        });

        // Ngăn việc click vào nội dung modal làm đóng modal
        $(document).on('click', '.modal-content', function (e) {
            e.stopPropagation();
        });


        //#region Control time and date picker
        // Get date of today with format YYYY-MM-DD
        const todayStr = new Date().toISOString().split('T')[0];

        // --- CẢM BIẾN NGÀY BẮT ĐẦU | Control start date ---
        $(document).on('change', '#md-start-date', function () {
            let sDate = $(this).val();

            // 1. CHỐNG CLEAR: Nếu user xóa trắng, tự động điền lại ngày hôm nay
            // 1. Avoid clear: Auto fill today if user clear in picker date
            if (!sDate) {
                sDate = todayStr;
                $(this).val(sDate);
            }

            // 2. Cập nhật giới hạn cho Ngày kết thúc (như cũ)
            // 2. Limit date is 30
            $('#md-end-date').attr('min', sDate);
            $('#md-end-date').attr('max', addDays(sDate, 30));

            // 3. Nếu Ngày kết thúc < Ngày bắt đầu mới -> Cân bằng lại
            // 3. If end date < start date -> set end date = start date
            if ($('#md-end-date').val() < sDate) {
                $('#md-end-date').val(sDate);
            }
        });

        // --- CẢM BIẾN NGÀY KẾT THÚC | Control End date ---
        $(document).on('change', '#md-end-date', function () {
            let sDate = $('#md-start-date').val();
            let eDate = $(this).val();

            // 1. CHỐNG CLEAR: Nếu user xóa trắng, tự động điền bằng Ngày bắt đầu
            // 1. Avoid clear: auto fill end date = start date if user click clear
            if (!eDate) {
                eDate = sDate;
                $(this).val(eDate);
            }

            // 2. Tự động sửa nếu nhỏ hơn ngày bắt đầu
            // 3. Auto fill end date = start date if user chose end date < start date
            if (eDate < sDate) {
                $(this).val(sDate);
                eDate = sDate;
            }

            // 3. Tự động sửa nếu quá 30 ngày
            // 3. Auto fix if user chose end date more than 30 days
            let maxDate = addDays(sDate, 30);
            if (eDate > maxDate) {
                $(this).val(maxDate);
                alert(i18next.t('alert.max_30_days') || "Chỉ được chọn tối đa 30 ngày!");
            }
        });

        // --- CẢM BIẾN GIỜ BẮT ĐẦU | Control start time ---
        $(document).on('change', '#md-start-time', function () {
            let val = $(this).val();

            // 1. CHỐNG CLEAR: Nếu xóa trắng giờ, mặc định về 07:00
            // 1. Auto fill 07:00 if user clear
            if (!val) {
                val = "07:00";
                $(this).val(val);
            }

            // 2. Chặn biên 07:00 - 20:00 (như cũ)
            // 2. Block time slot
            if (val < "07:00") $(this).val("07:00");
            if (val > "20:00") $(this).val("20:00");

            // 3. Cân bằng giờ kết thúc nếu cùng ngày
            // 3. if user chose end time < start time -> auto set end time = start time
            if ($('#md-start-date').val() === $('#md-end-date').val()) {
                if ($('#md-end-time').val() < $(this).val()) {
                    $('#md-end-time').val($(this).val());
                }
            }
        });

        // --- CẢM BIẾN GIỜ KẾT THÚC | Control end time ---
        $(document).on('change', '#md-end-time', function () {
            let val = $(this).val();

            // 1. CHỐNG CLEAR: Nếu xóa trắng giờ, mặc định về 08:00 (hoặc bằng giờ bắt đầu)
            // 1. Avoid clear: auto set 8PM if user click clear (or = start time)
            if (!val) {
                val = $('#md-start-time').val() || "08:00";
                $(this).val(val);
            }

            // 2. Chặn biên và logic Start-End (như cũ)
            // 2. Block time slot
            if (val < "07:00") $(this).val("07:00");
            if (val > "20:00") $(this).val("20:00");

            if ($('#md-start-date').val() === $('#md-end-date').val()) {
                if (val < $('#md-start-time').val()) {
                    $(this).val($('#md-start-time').val());
                }
            }
        });

        //#endregion

    });


    // Load real event from database by ajax
    function loadEventsFromServer() {
        // 1. Lấy và làm sạch keyword -- get keyword from texbox
        let keyword = $('#keyword').val() ? $('#keyword').val().trim() : "";

        // 2. when pageload or keyword null -> auto tick all checkbox department
        if (keyword === "") {
            $(".filter-item input[type='checkbox']").prop('checked', true);
            updateCheckboxBg();
        }

        // ajax call function in backend to load list event
        $.ajax({
            type: "POST",
            url: "Calender_List.aspx/GetEvents",
            data: JSON.stringify({ keyword: keyword }),
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (response) {
                let eventsFromDb = response.d;
                let processedEvents = [];
                let resultProjects = [];

                eventsFromDb.forEach(function (item) {
                    let projectValue = item.project ? item.project.trim() : "";
                    if (!resultProjects.includes(projectValue)) {
                        resultProjects.push(projectValue);
                    }

                    let $deptCheckbox = $(".filter-item input[value='" + projectValue + "']");
                    let deptColor = $deptCheckbox.data('bg') || '#cccccc';

                    processedEvents.push({
                        id: item.id,
                        title: item.title,
                        backgroundColor: deptColor,
                        borderColor: deptColor,
                        allDay: item.allDay,
                        start: item.allDay ? item.start.split('T')[0] : item.start,
                        end: (function () {
                            if (item.allDay) {
                                let d = new Date(item.end.split('T')[0]);
                                d.setDate(d.getDate() + 1);
                                return d.toISOString().split('T')[0];
                            }
                            return item.end;
                        })(),
                        extendedProps: {
                            project: projectValue,
                            content: item.content,
                            ispublic: item.ispublic,
                            originalStart: item.start,
                            originalEnd: item.end
                        }
                    });
                });

                // --- ĐỒNG BỘ CHECKBOX KHI TÌM KIẾM ---
                // -- after search event active -> just checkbox have in event will be checked
                if (keyword !== "") {
                    $(".filter-item input[type='checkbox']").each(function () {
                        let val = $(this).val();
                        $(this).prop('checked', resultProjects.includes(val));
                    });
                    updateCheckboxBg();
                }

                // Filter ui
                window.myCalendar.removeAllEventSources();
                window.myCalendar.addEventSource(processedEvents);

                // --- CHỈ NHẢY NGÀY NẾU CÓ KEYWORD (Tránh nhảy khi load trang) ---
                // -- Go to the event with the closest date matching the keyword
                if (keyword !== "" && processedEvents.length > 0) {
                    processedEvents.sort((a, b) => new Date(a.start) - new Date(b.start));
                    let today = new Date();
                    today.setHours(0, 0, 0, 0);

                    let futureEvent = processedEvents.find(e => new Date(e.start) >= today);
                    let targetDate = futureEvent ? futureEvent.start : processedEvents[0].start;

                    window.myCalendar.gotoDate(targetDate);
                }
            }
        });
    }

    // format time to show in tooltip
    function formatDateTimeByLang(isoString, lang) {
        if (!isoString) return "";

        let date = new Date(isoString);
        let yyyy = date.getFullYear();
        let mm = String(date.getMonth() + 1).padStart(2, '0');
        let dd = String(date.getDate()).padStart(2, '0');

        let hours = date.getHours();
        let minutes = date.getMinutes();
        let timeStr = "";

        if (lang === 'vi') {
            // Định dạng Tiếng Việt: 30/01/2026 10 H 30
            let hDisplay = hours < 10 ? '0' + hours : hours;
            let mDisplay = minutes > 0 ? (minutes < 10 ? '0' + minutes : minutes) : "";
            timeStr = `${hDisplay} H ${mDisplay}`.trim();
        } else {
            // Định dạng quốc tế (EN, ZH): 01/30/2026 10:30 AM
            timeStr = date.toLocaleTimeString(lang, {
                hour: 'numeric',
                minute: '2-digit',
                hour12: true
            }).toUpperCase();
        }

        // Trả về Ngày + Giờ tùy biến
        return `${dd}/${mm}/${yyyy} ${timeStr}`;
    }


    // function handle save
    function saveEventChange(id) {
        let updateData = {
            id: id,
            title: $('#md-title').val(),
            startDate: $('#md-start-date').val(),
            startTime: $('#md-start-time').val(),
            endDate: $('#md-end-date').val(),
            endTime: $('#md-end-time').val()
        };

        console.log("Dữ liệu sẽ gửi về server:", updateData);

        // GỌI AJAX UPDATE Ở ĐÂY
        /*
        $.ajax({
            type: "POST",
            url: "Calender_List.aspx/UpdateEvent",
            data: JSON.stringify({ data: updateData }),
            ...
            success: function() {
                $('#eventModal').fadeOut(200);
                loadEventsFromServer(); // Load lại lịch
            }
        });
        */

        // Tạm thời đóng modal và báo thành công
        alert("Đã lưu thay đổi thành công!");
        $('#eventModal').fadeOut(200);
    }


</script>
