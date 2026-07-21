<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Calender.aspx.cs" Inherits="Calender" %>
<%@ Register Src="~/WUC_Style.ascx" TagPrefix="uc1" TagName="WUC_Style" %>
<%@ Register Src="~/WUC_BottomJs.ascx" TagPrefix="uc1" TagName="WUC_BottomJs" %>
<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title>CAESAR | 行事曆</title>
    <uc1:WUC_Style runat="server" ID="WUC_Style" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />

    <!-- Multi language -->
    <script src="https://unpkg.com/jquery@3.6.0/dist/jquery.min.js"></script>
    <script src="https://unpkg.com/i18next@21.6.14/i18next.min.js"></script>
    <script src="https://unpkg.com/jquery-i18next@1.2.1/dist/umd/jquery-i18next.min.js"></script>
    <script src="https://unpkg.com/i18next-http-backend@1.4.5/i18nextHttpBackend.min.js"></script>
    <!-- Multi language -->

    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.4.0/css/all.min.css">

    <!-- Css page -->
    <style>
        body {
            font-family: "Microsoft JhengHei", Arial, sans-serif;
            background-color: #f2f0ed;
            margin: 0;
            /*padding: 20px;*/
            color: #333;
        }

/*        .container {
            max-width: 900px;
            margin: 0 auto;
            background-color: #f2f0ed;
        }*/

        /* Header Bar */
        .header-bar {
            background-color: #e0dbd7;
            padding: 10px 20px;
            display: flex;
            align-items: center;
            font-weight: bold;
            font-size: 1.2rem;
            margin-bottom: 20px;
        }

        .header-bar span {
            color: #333;
        }

        /* Form Row */
        .form-group {
            display: flex;
            margin-bottom: 15px;
            align-items: flex-start;
            padding: 0 20px;
        }

        .label-column {
            width: 120px;
            display: flex;
            align-items: center;
            padding-top: 8px;
        }

        .required {
            color: red;
            margin-right: 5px;
            font-weight: bold;
        }

        .input-column {
            flex: 1;
            display: flex;
            align-items: center;
            gap: 10px;
        }

        /* Buttons Top Right */
        .button-group {
            display: flex;
            gap: 10px;
            margin-left: auto;
        }

        .btn {
            padding: 6px 20px;
            border-radius: 4px;
            border: 1px solid #ccc;
            cursor: pointer;
            font-size: 14px;
        }


        /* Inputs Styling */
        input[type="text"], textarea {
            border: 1px solid #ccc;
            border-radius: 5px;
            padding: 8px 10px;
            outline: none;
            background: white;
        }

        input[type="text"]:focus, textarea:focus {
            border-color: #999;
        }

        .input-subject { width: 250px; }

        /* Date/Time Inputs with Icons */
        .input-with-icon {
            position: relative;
            display: flex;
            align-items: center;
            background: white;
            border: 1px solid #ccc;
            border-radius: 5px;
            width: 180px;
        }

        .input-with-icon input {
            border: none;
            padding: 8px 10px;
            width: 100%;
            background: transparent;
            outline: none;
        }

        .input-with-icon i {
            padding-right: 10px;
            color: #666;
        }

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

        /* Textarea Content */
        .textarea-content {
/*            width: 100%;
            height: 200px;
            resize: vertical;*/

                width: 100%;
    height: 200px;       /* Độ cao mặc định ban đầu */
    min-height: 200px;   /* Không cho phép thu nhỏ hơn 200px */
    min-width: 100%;    /* Không cho phép bóp nhỏ chiều ngang hơn 100% */
    
    /* Các tùy chọn resize: */
    resize: vertical;    /* Chỉ cho phép kéo dài thêm theo chiều dọc (khuyên dùng) */
    /* Nếu bạn muốn kéo to được cả chiều ngang và dọc thì dùng: resize: both; */
    
    border: 1px solid #ccc;
    border-radius: 5px;
    padding: 10px;
    box-sizing: border-box; /* Đảm bảo padding không làm tràn khung */

        }

        /* Separator ~ */
        .sep { font-weight: bold; }
    </style>


    <!-- Css for 2 button | cancel - submit -->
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

                                
                                <!-- Header -->
                                <div class="header-bar">
                                    <span>&raquo; </span> <span data-i18n="header" style="margin-left:10px">行事曆</span>
                                </div>

                                <!-- Public Switch & Buttons -->
                                <div class="form-group">
                                    <div class="label-column"><span data-i18n="public">公開</span></div>
                                    <div class="input-column">
                                        <label class="switch">
                                            <%--<input type="checkbox" id="chkIswork" ClientIDMode="Static" runat="server" checked>--%>
                                            <asp:CheckBox
                                                ID="chkIspublic"
                                                runat="server"
                                                Checked="true" />
                                            <span class="slider"></span>
                                        </label>

                                        <div class="button-group">
                                            <label id="lbMessage" runat="server"></label>
                                            <button type="button" class="btn btn-red" onclick="window.location.href='Calender_List.aspx'">
                                                <span data-i18n="cancel">取消</span>
                                            </button>
                                            <asp:Button
                                            ID="btnSubmit"
                                            runat="server"
                                            ClientIDMode="Static"
                                            Text="新增"
                                            CssClass="btn btn-blue"
                                            UseSubmitBehavior="false"
                                            OnClick="btnSubmit_Click"/>
                                        </div>
                                    </div>
                                </div>

                                <!-- Title -->
                                <div class="form-group">
                                    <div class="label-column"><span class="required">*</span><span data-i18n="title">主旨</span></div>
                                    <div class="input-column">
                                        <asp:TextBox
                                            ID="txtTitle"
                                            runat="server"
                                            ClientIDMode="Static"
                                            CssClass="form-control input-subject" />
                                    </div>
                                </div>

                                <!-- Department -->
                                <div class="form-group">
                                    <div class="label-column"><span class="required">*</span><span data-i18n="department">Department</span></div>
                                    <div class="input-column">
                                        <asp:DropDownList ID="ddlDepartment" runat="server" required="required" CssClass="form-select input-subject"></asp:DropDownList>
                                    </div>
                                </div>


                                <!-- Date -->
                                <div class="form-group">
                                    <div class="label-column"><span class="required">*</span><span data-i18n="date">日期</span></div>
                                    <div class="input-column">
                                        <div class="input-with-icon">

                                            <asp:TextBox
                                                    ID="sDate"
                                                    runat="server"
                                                    ClientIDMode="Static"
                                                    TextMode="Date"
                                                    CssClass="form-control w-200" onkeydown="return false;"/>
                                        </div>
                                        <span class="sep">~</span>
                                        <div class="input-with-icon">
                                            <asp:TextBox
                                                ID="eDate"
                                                runat="server"
                                                ClientIDMode="Static"
                                                TextMode="Date"
                                                CssClass="form-control w-200" onkeydown="return false;"/>
                                        </div>
                                    </div>
                                </div>

                                <!-- Time -->
                                <div class="form-group">
                                    <div class="label-column"><span class="required">*</span><span data-i18n="time">時間</span></div>
                                    <div class="input-column">
                                        <div class="input-with-icon">
                                            <asp:TextBox
                                                    ID="sTime"
                                                    runat="server"
                                                    ClientIDMode="Static"
                                                    TextMode="Time"
                                                    CssClass="form-control w-160" onkeydown="return false;"/>
                                        </div>
                                        <span class="sep">~</span>
                                        <div class="input-with-icon">
                                            <asp:TextBox
                                                    ID="eTime"
                                                    runat="server"
                                                    ClientIDMode="Static"
                                                    TextMode="Time"
                                                    CssClass="form-control w-160" onkeydown="return false;"/>
                                        </div>
                                    </div>
                                </div>

                                <!-- Content -->
                                <div class="form-group">
                                    <div class="label-column"><span data-i18n="content">內容</span></div>
                                    <div class="input-column">
                                        <%--<textarea class="textarea-content"></textarea>--%>
                                        <asp:TextBox ID="txtContent" runat="server" TextMode="MultiLine" CssClass="textarea-content"></asp:TextBox>
                                    </div>
                                </div>


                            </div>
                        </div>
                    </div>
                </div>
            </article>
        </div>
    </form>

       <uc1:WUC_BottomJs runat="server" ID="WUC_BottomJs" />

</body>
</html>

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
                loadPath: "locales/{{lng}}/Calender.json",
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
        $("#btnSubmit").val(i18next.t("btnSubmit"));
    }
</script>


<!-- Date time control picker -->
<script>
    document.addEventListener("DOMContentLoaded", function () {
        // --- 1. KHAI BÁO BIẾN: Lấy các thành phần HTML từ ID ---
        // --- 1. Declare variable to get value from control html by id
        const sDate = document.getElementById('sDate'); // Ngày bắt đầu - Start date
        const eDate = document.getElementById('eDate'); // Ngày kết thúc - End Date
        const sTime = document.getElementById('sTime'); // Giờ bắt đầu - Start Time
        const eTime = document.getElementById('eTime'); // Giờ kết thúc - End Time

        // --- 2. CẤU HÌNH THỜI GIAN LÀM VIỆC ---
        // --- 2. CONFIGURATE WORKING HOURS ---
        const MIN_WORK_TIME = "07:00"; // Giờ mở cửa sớm nhất - Open Time
        const MAX_WORK_TIME = "20:00"; // Giờ đóng cửa muộn nhất - Close Time

        // --- 3. CÁC HÀM TIỆN ÍCH (HELPER FUNCTIONS) ---

        // Hàm lấy giờ hiện tại định dạng HH:mm (VD: 14:30)
        // Get present time
        function getNowTime() {
            const now = new Date();
            return now.getHours().toString().padStart(2, '0') + ":" +
                now.getMinutes().toString().padStart(2, '0');
        }

        // Hàm lấy ngày hiện tại định dạng YYYY-MM-DD theo múi giờ địa phương
        // Get present date
        function getTodayDate() {
            const now = new Date();
            const offset = now.getTimezoneOffset() * 60000;
            return (new Date(now - offset)).toISOString().split('T')[0];
        }

        // --- 4. HÀM XỬ LÝ LOGIC NGÀY (DATE VALIDATION) ---
        function validateDates() {
            const today = getTodayDate();

            // Không cho phép chọn ngày bắt đầu trước ngày hôm nay
            // Can not select start date previous today
            sDate.setAttribute('min', today);

            if (sDate.value) {
                // Ngày kết thúc (eDate) không được nhỏ hơn ngày bắt đầu (sDate)
                // end date have to later or equal start date
                eDate.setAttribute('min', sDate.value);

                // Tính toán giới hạn tối đa (ở đây bạn đang để 30 ngày)
                // Calculate max end date possible -> now set is 30 day
                let startDate = new Date(sDate.value);
                let maxDate = new Date(startDate);
                maxDate.setDate(startDate.getDate() + 30); // from start date to end date is 30 day

                let maxDateStr = maxDate.toISOString().split('T')[0];
                eDate.setAttribute('max', maxDateStr);

                // Nếu lỡ chọn ngày kết thúc sai logic (nhỏ hơn bắt đầu hoặc quá 30 ngày) thì tự động sửa lại
                // if choose end date wrong config -> end date will be reset
                if (eDate.value < sDate.value) eDate.value = sDate.value;
                if (eDate.value > maxDateStr) eDate.value = maxDateStr;
            }
            // Sau khi kiểm tra ngày, gọi kiểm tra giờ để cập nhật ràng buộc giờ tương ứng
            // after check validate date, call function to update validate time
            validateTimes();
        }

        // --- 5. HÀM XỬ LÝ LOGIC GIỜ (TIME VALIDATION) ---
        function validateTimes() {
            const today = getTodayDate();
            const nowTime = getNowTime();

            // --- XỬ LÝ GIỜ BẮT ĐẦU (sTime) ---
            let sTimeMin = MIN_WORK_TIME; // Mặc định là 08:00 - default is 08:00

            // Nếu ngày bắt đầu là hôm nay, giờ bắt đầu không được nhỏ hơn giờ hiện tại
            // If start date is today, start time can not previous present time
            if (sDate.value === today && nowTime > MIN_WORK_TIME) {
                sTimeMin = nowTime;
            }

            sTime.setAttribute('min', sTimeMin);      // Khóa giờ tối thiểu - Minimum lock time
            sTime.setAttribute('max', MAX_WORK_TIME); // Khóa giờ tối đa (17:00) - Maximum lock time (17:00)

            // Tự động sửa giá trị sTime nếu người dùng chọn ngoài vùng cho phép
            // Reset start time if user choose wrong config
            if (sTime.value && sTime.value < sTimeMin) sTime.value = sTimeMin;
            if (sTime.value && sTime.value > MAX_WORK_TIME) sTime.value = MAX_WORK_TIME;


            // --- XỬ LÝ GIỜ KẾT THÚC (eTime) ---
            let eTimeMin = MIN_WORK_TIME; // Mặc định là 17:00 - default is 17:00

            // Nếu ngày bắt đầu và ngày kết thúc trùng nhau: giờ kết thúc phải >= giờ bắt đầu
            // If start date = end date then start time >= end time
            if (sDate.value === eDate.value) {
                eTimeMin = sTime.value || sTimeMin;
            }
            // Nếu ngày kết thúc là hôm nay (nhưng bắt đầu từ ngày trước đó): giờ kết thúc phải >= giờ hiện tại
            // If end date is today (but startdate is previous) then end time >= present time
            else if (eDate.value === today && nowTime > MIN_WORK_TIME) {
                eTimeMin = nowTime;
            }

            eTime.setAttribute('min', eTimeMin);      // Khóa giờ tối thiểu cho eTime - Minimum time lock for eTime
            eTime.setAttribute('max', MAX_WORK_TIME); // Khóa giờ tối đa cho eTime (17:00) - Maximum time limit for eTime (17:00)

            // Tự động sửa giá trị eTime nếu chọn lố giờ hoặc sớm hơn giờ bắt đầu
            // Reset end time if user choose after 17:00 or before start time
            if (eTime.value && eTime.value < eTimeMin) eTime.value = eTimeMin;
            if (eTime.value && eTime.value > MAX_WORK_TIME) eTime.value = MAX_WORK_TIME;
        }

        // --- 6. THIẾT LẬP GIÁ TRỊ MẶC ĐỊNH KHI VỪA LOAD TRANG ---
        // --- 6. SET DEFAULT VALUES WHEN THE PAGE FIRST LOADS ---
        const today = getTodayDate();
        const nowTime = getNowTime();

        // Mặc định điền ngày hôm nay vào cả 2 ô ngày
        // Default assign today value for sDate and eDate
        if (!sDate.value) sDate.value = today;
        if (!eDate.value) eDate.value = today;

        // Mặc định sTime: Nếu hiện tại chưa đến 8h thì lấy 8h, nếu quá 8h thì lấy giờ hiện tại
        // default sTime: if prensent time not 8AM yet then fill 8:00. if over 8AM then set present time
        if (!sTime.value) {
            sTime.value = (nowTime < MIN_WORK_TIME) ? MIN_WORK_TIME : nowTime;
        }

        // Mặc định eTime luôn là 17:00
        // Default end time is 17:00
        if (!eTime.value) {
            eTime.value = MAX_WORK_TIME;
        }

        // --- 7. ĐĂNG KÝ SỰ KIỆN (EVENT LISTENERS) ---
        // Khi bất kỳ ô nào thay đổi giá trị, hệ thống sẽ chạy lại các hàm kiểm tra ngay lập tức
        // If any control change > call validate time again
        sDate.addEventListener('change', validateDates);
        eDate.addEventListener('change', validateTimes);
        sTime.addEventListener('change', validateTimes);
        eTime.addEventListener('change', validateTimes);

        // Kích hoạt kiểm tra lần đầu tiên khi trang vừa tải xong
        // Check when page first load
        validateDates();
    });
</script>
