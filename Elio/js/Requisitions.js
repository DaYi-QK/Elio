// =================================================================
// KHAI BÁO BIẾN TOÀN CỤC
// =================================================================

var state = '';
var empList = [];
var fileNames = [];
var fileNewNames = [];
var allFiles = [];
var thisTabs = $(parent.document).find('#tabs');

// =================================================================
// HÀM CHÍNH - KHỞI TẠO TRANG
// =================================================================

$(document).ready(function () {
    console.log("Document ready. Delaying initialization to ensure all values are rendered.");
    // Sử dụng setTimeout để đảm bảo tất cả giá trị từ C# đã được render
    setTimeout(initializePage, 150);
});

/**
 * Hàm khởi tạo chính, chạy sau khi trang đã tải đầy đủ
 */
function initializePage() {
    console.log("Initializing page...");

    // 1. Thiết lập trang ở chế độ CHỈ XEM (mặc định)
    setupViewMode();

    // 2. Tải các script phụ thuộc vào loại form
    loadDynamicScripts();

    // 3. Khởi tạo các chức năng khác
    const url = window.location.href;
    if (url.includes('&id=')) {
        loadProcess();
    }

    // Đổi tên tham số cho nhất quán
    if (url.includes('&recordId=')) { // Đảm bảo URL param là 'recordId'
        let queryString = window.location.search;
        let urlParams = new URLSearchParams(queryString);
        let recordIdValue = urlParams.get('recordId'); // Lấy giá trị
        $('#recordId').val(recordIdValue); // Gán vào input
        console.log("Record ID from URL:", recordIdValue); // Thêm log để kiểm tra
        loadProcess();
    }

    if (url.includes('&forCheck=1')) checkProcessResult(1);
    else if (url.includes('&forCheck=2')) checkProcessResult(2);

    dataListInit();
    checkAttach();
    setSubject();

    console.log("Page initialized successfully.");
}


// =================================================================
// CÁC HÀM THIẾT LẬP GIAO DIỆN (UI)
// =================================================================

/**
 * Thiết lập trang ở chế độ CHỈ XEM (mặc định khi tải)
 */
//function setupViewMode() {
//    const url = window.location.href;

//    // SỬA LẠI LOGIC ƯU TIÊN Ở ĐÂY
//    if (url.includes('&forCheck')) {
//        state = 'check'; // Ưu tiên hàng đầu
//    } else if (url.includes('&id=')) {
//        state = 'edit';
//    } else {
//        state = 'add';
//    }

//    const formstate = $('#FormState').val();
//    console.log("Setting up View Mode. Page state:", state, "| Form state:", formstate);

//    disableAllFields();
//    const allButtons = $('[id^=btn_]');
//    allButtons.attr('disabled', true);

//    let canClick = [$('#btn_browse'), $('#btn_refresh')];
//    if (state === 'add') {
//        canClick.push($('#btn_add'));
//    } else if (state === 'edit') {
//        canClick.push($('#btn_copy'), $('#btn_attach'));
//        if (['暫存', '申請中', '退回申請人'].includes(formstate)) {
//            canClick.push($('#btn_edit'));
//        }
//        if (formstate === '暫存') {
//            canClick.push($('#btn_delete'));
//        }
//    } else if (state === 'check') {
//        // Ở chế độ duyệt, các nút duyệt sẽ được kích hoạt bởi hàm checkProcessResult
//        // Ở đây chỉ cần kích hoạt các nút chung
//        canClick.push($('#btn_attach'));
//    }

//    const loginUser = $('#LoginAccount').val();
//    const applyUser = $('#Apply_Person').val();
//    if (loginUser === applyUser && ['暫存', '申請中', '退回申請人'].includes(formstate)) {
//        canClick.push($('#btn_addSign'));
//    }

//    canClick.forEach(btn => { if (btn.length) btn.attr('disabled', false); });
//    $('#btn_browse').attr('onclick', "location.href='/Requisitions_List.aspx?form=" + $('#TableName').val() + "'");

//    allButtons.each(function () {
//        const btn = $(this);
//        const img = $('#' + btn.attr('id').replace('btn_', 'img_'));
//        if (img.length) {
//            const isEnabled = !btn.is(':disabled');
//            const iconName = btn.attr('id').substring(4);
//            img.attr('src', `images/${iconName}-${isEnabled ? 'b' : 'g'}.png`);
//        }
//    });
//}

/**
 * Thiết lập trang ở chế độ CHỈ XEM (mặc định khi tải)
 */
function setupViewMode() {
    const url = window.location.href;

    // LOGIC ƯU TIÊN ĐÚNG
    if (url.includes('&forCheck=1') || url.includes('&forCheck=2')) {
        // Nếu là link để duyệt phiếu (approve/reject) -> state là 'check'
        state = 'check';
    } else if (url.includes('&id=')) {
        // Nếu có ID (và không phải link duyệt) -> state là 'edit' (xem lại/sửa)
        state = 'edit';
    } else {
        // Không có ID -> state là 'add' (thêm mới)
        state = 'add';
    }

    const formstate = $('#FormState').val();
    console.log("Setting up View Mode. Page state:", state, "| Form state:", formstate);

    disableAllFields();
    const allButtons = $('[id^=btn_]');
    allButtons.attr('disabled', true);

    let canClick = [$('#btn_browse'), $('#btn_refresh')];
    if (state === 'add') {
        canClick.push($('#btn_add'));
    } else if (state === 'edit') {
        canClick.push($('#btn_copy'), $('#btn_attach'));
        if (['暫存', '申請中', '退回申請人'].includes(formstate)) {
            canClick.push($('#btn_edit'));
        }
        if (formstate === '暫存') {
            canClick.push($('#btn_delete'));
        }
    } else if (state === 'check') {
        // Ở chế độ duyệt, các nút duyệt sẽ được kích hoạt bởi hàm checkProcessResult
        // Ở đây chỉ cần kích hoạt các nút chung
        canClick.push($('#btn_attach'));
    }

    const loginUser = $('#LoginAccount').val();
    const applyUser = $('#Apply_Person').val();
    if (loginUser === applyUser && ['暫存', '申請中', '退回申請人'].includes(formstate)) {
        canClick.push($('#btn_addSign'));
    }

    canClick.forEach(btn => { if (btn.length) btn.attr('disabled', false); });
    $('#btn_browse').attr('onclick', "location.href='/Requisitions_List.aspx?form=" + $('#TableName').val() + "'");

    allButtons.each(function () {
        const btn = $(this);
        const img = $('#' + btn.attr('id').replace('btn_', 'img_'));
        if (img.length) {
            const isEnabled = !btn.is(':disabled');
            const iconName = btn.attr('id').substring(4);
            img.attr('src', `images/${iconName}-${isEnabled ? 'b' : 'g'}.png`);
        }
    });
}





/**
 * Chuyển trang sang chế độ SỬA
 */
function setupEditMode() {
    state = 'edit_mode';
    console.log("Switching to Edit Mode.");
    enableAllFields();

    const allButtons = $('[id^=btn_]');
    allButtons.attr('disabled', true);

    let canClick = [$('#btn_attach'), $('#btn_send'), $('#btn_cancel'), $('#btn_refresh')];
    const formstate = $('#FormState').val();
    if (formstate === '暫存' || formstate === '退回申請人') {
        canClick.push($('#btn_temp'));
    }
    canClick.forEach(btn => { if (btn.length) btn.attr('disabled', false); });

    allButtons.each(function () {
        const btn = $(this);
        const img = $('#' + btn.attr('id').replace('btn_', 'img_'));
        if (img.length) {
            const isEnabled = !btn.is(':disabled');
            const iconName = btn.attr('id').substring(4);
            img.attr('src', `images/${iconName}-${isEnabled ? 'b' : 'g'}.png`);
        }
    });

    let tableName = $('#TableName').val();
    let formNo = $('#FormNo').val();
    $.ajax({
        type: "POST", url: "../Requisitions.aspx/IsEdit",
        data: JSON.stringify({ 'postData': { tableName: tableName, formNo: formNo, isEdit: "1" } }),
        contentType: "application/json; charset=utf-8", dataType: "json",
        error: (e) => console.error("Error marking form as editing:", e)
    });
}

// Các hàm helper
function disableAllFields() {
    $('#Subject, #Importance').attr('disabled', true);
    $(".tableHead, .table-req input, .table-req select").attr('disabled', true);
    $('.tableRow-add').attr('disabled', true);
    $('.table-req button.tableRow-remove').hide();
    $('#fileUpload').addClass('d-none');
}

function enableAllFields() {
    $('#Subject, #Importance').attr('disabled', false);
    $(".tableHead:not(.inputDisabled), .table-req input:not(.inputDisabled), .table-req select:not(.inputDisabled)").attr('disabled', false);
    $('.tableRow-add').attr('disabled', false);
    $('.table-req button.tableRow-remove').show();
    $('#fileUpload').removeClass('d-none');
    $('.removeFile').removeClass('d-none');
}

// =================================================================
// XỬ LÝ SỰ KIỆN CÁC NÚT BẤM
// =================================================================

$("#btn_add").on('click', function () {
    let tableName = window.location.search.replace('?form=', '').split('&')[0];
    let postData = { menu: "Requisitions.aspx?form=" + tableName, action: 2 };
    $.ajax({
        type: "POST", url: "../dashboard.aspx/CheckPermissions",
        data: JSON.stringify({ 'postData': postData }), contentType: "application/json; charset=utf-8", dataType: "json",
        success: (result) => { if (result.d == "1") addInit(); else alert("無權限！"); },
        error: (e) => console.log(e)
    });
});

$("#btn_edit").on('click', function () {
    setupEditMode();
});

$('#btn_copy').click(function () {
    let tableName = window.location.search.split('&')[0].replace('?form=', '');
    let postData = { menu: "Requisitions.aspx?form=" + tableName, action: 2 };
    $.ajax({
        type: "POST", url: "../dashboard.aspx/CheckPermissions",
        data: JSON.stringify({ 'postData': postData }), contentType: "application/json; charset=utf-8", dataType: "json",
        success: (result) => { if (result.d == "1") copyInit(); else alert("無權限！"); },
        error: (e) => console.log(e)
    });
});

$('#btn_delete').on('click', function () {
    let tableName = window.location.search.split('&')[0].replace('?form=', '');
    let postData = { menu: "Requisitions.aspx?form=" + tableName, action: 4 };
    $.ajax({
        type: "POST", url: "../dashboard.aspx/CheckPermissions",
        data: JSON.stringify({ 'postData': postData }), contentType: "application/json; charset=utf-8", dataType: "json",
        success: (result) => { if (result.d == "1") voidForm(); else alert("無權限！"); },
        error: (e) => console.log(e)
    });
});

$("#btn_temp").on('click', () => Save(0));
$('#btn_send').click(() => Save(1));
$('#btn_cancel').on('click', () => document.location.reload());
$('#btn_refresh').click(() => document.location.reload());

// =================================================================
// CÁC HÀM LOGIC VÀ NGHIỆP VỤ
// =================================================================

function loadDynamicScripts() {
    let TableName = $("#TableName").val();
    if (!TableName) return;
    let jsVersion = Date.now();
    let scriptPath = '';
    if (TableName == "dk_Purchase") scriptPath = `js/Purchase.js?v=${jsVersion}`;
    else if (TableName == "dk_Payment") scriptPath = `js/Payment.js?v=${jsVersion}`;
    else if (TableName == "dk_PaymentF") scriptPath = `js/PaymentF.js?v=${jsVersion}`;
    else if (TableName == "Social") scriptPath = `js/Social.js?v=${jsVersion}`;
    if (scriptPath) {
        $.getScript(scriptPath);
    }
}

function addInit() {
    state = 'add';
    enableAllFields();
    $('.removeFile').addClass('d-none');
    $('#FormNo, #FormState').val('');
    $('#Subject').val($("#SubjectFields_old").val().replaceAll(",", " "));
    $('#Importance').val('2');
    $(".tableHead").each(function () {
        if ($(this).prop("type") == 'number') $(this).val('0');
        else if (['text', 'date', 'datetime-local', 'textarea'].includes($(this).prop("type"))) $(this).val('');
    });
    $(".table-req tbody").empty();

    const allButtons = $('[id^=btn_]');
    allButtons.attr('disabled', true);
    let canClick = [$('#btn_temp'), $('#btn_attach'), $('#btn_send'), $('#btn_cancel'), $('#btn_refresh')];
    canClick.forEach(btn => btn.attr('disabled', false));

    allButtons.each(function () {
        const btn = $(this);
        const img = $('#' + btn.attr('id').replace('btn_', 'img_'));
        if (img.length) {
            const isEnabled = !btn.is(':disabled');
            const iconName = btn.attr('id').substring(4);
            img.attr('src', `images/${iconName}-${isEnabled ? 'b' : 'g'}.png`);
        }
    });

    getApplyPerson();
    if ($("#TableName").val() == "Purchase") {
        getPurchaseType();
    }
}

function copyInit() {
    state = 'copy';
    enableAllFields();
    $('.removeFile').addClass('d-none');
    $('#FormNo, #FormState').val('');
    $('#inputFile').val('');
    $('#fileList, #fileTable tbody').empty();

    const allButtons = $('[id^=btn_]');
    allButtons.attr('disabled', true);
    let canClick = [$('#btn_temp'), $('#btn_attach'), $('#btn_send'), $('#btn_cancel'), $('#btn_refresh')];
    canClick.forEach(btn => btn.attr('disabled', false));

    allButtons.each(function () {
        const btn = $(this);
        const img = $('#' + btn.attr('id').replace('btn_', 'img_'));
        if (img.length) {
            const isEnabled = !btn.is(':disabled');
            const iconName = btn.attr('id').substring(4);
            img.attr('src', `images/${iconName}-${isEnabled ? 'b' : 'g'}.png`);
        }
    });
}

function getApplyPerson() {
    let account = $('#LoginAccount').val();
    let name = $('#LoginName').val();

    $('#Apply_Person').val(account);
    $('#applyName').text(name);
    $('#applyName').css('padding-left', '10px');

    $('.tableHead').trigger('change');
}

function Save(isSend) {
    if (typeof checkRequired === 'function' && checkRequired() === 'error') return;
    if (typeof checkRequiredDetail === 'function' && checkRequiredDetail() === 'error') return;

    let noBody = $('#cardBody').hasClass('d-none');
    if (!noBody && $('.table-req tbody tr').length > 0 && !$('.table-req tbody tr:first').find('input:first').val()) {
        alert('明細不可為空');
        return;
    }

    var postData = {};
    var dataRows = [];
    var checkName = "";

    postData['TableName'] = $('#TableName').val();
    postData['FormId'] = $('#FormId').val();
    postData['FormNo'] = $('#FormNo').val();
    postData['Subject'] = $('#Subject').val();
    postData['Importance'] = $('#Importance').val();
    postData['FileName'] = fileNames;
    postData['FileNewName'] = fileNewNames;
    postData['Form_IsSend'] = isSend;
    postData['Form_State'] = $('#FormState').val();

    $(".tableHead").each(function (i) {
        let elementType = $(this).prop("type");
        let name = $(this).prop("name");
        let id = $(this).prop("id");
        let value = $(this).val();
        if (elementType == "radio") {
            if ($(this).prop("checked")) {
                postData[name] = value;
            }
        } else if (elementType == "checkbox") {
            if ($(this).prop("checked")) {
                if (name === checkName) postData[name] += value + ",";
                else postData[name] = value + ",";
                checkName = name;
            }
        } else if (elementType == "datetime-local") {
            postData[id] = value.replace("T", " ");
        } else {
            postData[id] = value;
        }
    });

    if (!noBody) {
        $('.table-req tbody tr').each(function () {
            let obj = {};
            $(this).find('input, select').each(function () {
                let name = $(this).attr('name');
                if (name) {
                    if ($(this).prop('type') === 'datetime-local') {
                        obj[name] = $(this).val().replace("T", " ");
                    } else {
                        obj[name] = $(this).val();
                    }
                }
            });
            dataRows.push(obj);
        });
    }
    postData['dataRow'] = dataRows;
    console.log("Saving data:", postData);

    let url = "../Requisitions.aspx/Update";
    if (state === 'add' || state === 'copy' || $('#FormNo').val() === '') {
        url = "../Requisitions.aspx/Save";
    }

    $.ajax({
        type: "POST", url: url,
        data: JSON.stringify({ 'postData': postData }),
        contentType: "application/json; charset=utf-8", dataType: "json",
        success: function (result) {
            let r = JSON.parse(result.d);
            if (r.State == "Error") {
                alert(r.Msg);
            } else {
                $('#modalFormNo').text(r.FormNo);
                $('#FormNo').val(r.FormNo);
                if (isSend == 0) $('#ModalLabel').text('暫存成功！');
                else $('#ModalLabel').text('已發送成功！');
                $('#sendModal').modal('show');
            }
        },
        error: (e) => { alert("失敗"); console.log(e); }
    });
}

function reloadForm() {
    //if (state !== 'edit') {
    //    location.href = '/Requisitions.aspx?form=' + $('#TableName').val() + "&id=" + $('#modalFormNo').text();
    //} else {
    //    //document.location.reload();
    //    //$('#btn_browse').attr('onclick', "location.href='/Requisitions_List.aspx?form=" + $('#TableName').val() + "'");
    //    location.href = 'Requisitions_List.aspx?form=' + $('#TableName').val() + "'";
    //}
    console.log("Reloading to list page...");
    location.href = 'Requisitions_List.aspx?form=' + $('#TableName').val();

    //if (state === 'add' || state === 'copy' || state === 'edit_mode') {
    //    // Sau khi tạo mới hoặc sửa, người dùng thường muốn xem lại phiếu đó
    //    // nên chúng ta sẽ tải lại trang chi tiết với ID mới
    //    location.href = '/Requisitions.aspx?form=' + $('#TableName').val() + '&id=' + $('#modalFormNo').text();
    //} else {
    //    // Trong tất cả các trường hợp khác, quay về trang danh sách
    //    location.href = '/Requisitions_List.aspx?form=' + $('#TableName').val();
    //}
}

$('#btn_allow').click(function () {
    $('#checkModal').modal('show');
    $('.backCheck').addClass('d-none');
    $('.allowText').removeClass('d-none');
    $('#checkResult').val("1");
    $('#isVoid').addClass('d-none');
});

$('#btn_notAllow').click(function () {
    $('#checkModal').modal('show');
    $('.backCheck').removeClass('d-none');
    $('.allowText').addClass('d-none');
    $('#checkResult').val("2");
    $('#isVoid').removeClass('d-none');
    let formNo = $('#FormNo').val();
    let tableName = $('#TableName').val();
    let apply = $('#Apply_Person').val();
    let recordId = $('#recordId').val();
    let postData = { tableName: tableName, formNo: formNo, apply: apply, recordId: recordId };
    $.ajax({
        type: "POST", url: "../Requisitions.aspx/LoadReocrdProcess",
        data: JSON.stringify({ 'postData': postData }),
        contentType: "application/json; charset=utf-8", dataType: "json",
        success: (result) => $('#checkModal table tbody').html(result.d),
        error: (e) => { alert("失敗"); console.log(e); }
    });
});

$('#backTable').on('click', 'tr', function () {
    let radio = $(this).find('input[name="backRadio"]');
    if (radio.length > 0) {
        $('input[name="backRadio"]').prop('checked', false);
        $('#backTable tbody tr').removeClass('bg-danger bg-gradient');
        radio.prop('checked', true);
        $(this).addClass('bg-danger bg-gradient');
    }
});

function sendCheck() {
    let recordId = $('#recordId').val();
    let memo = $('#Memo').val();
    let tableName = $('#TableName').val();
    let formId = $('#FormId').val();
    let formNo = $('#FormNo').val();
    let result = $('#checkResult').val();
    let backId = "";

    if (result == 2) {
        backId = $('tbody tr input[name="backRadio"]:checked').val();
        if (!backId) {
            alert("請選擇要退回的關卡");
            return;
        }
        if (memo.trim() == "") {
            alert("請輸入簽核意見");
            return;
        }
    }

    var postData = { recordId, memo, result, tableName, formId, formNo, backId };

    $.ajax({
        type: "POST", url: "../Requisitions.aspx/GetSignTogether",
        data: JSON.stringify({ 'postData': postData }), contentType: "application/json; charset=utf-8", dataType: "json",
        success: function (result) {
            if (result.d == "Error") {
                alert("Error");
            } else {
                if (result.d != "null") {
                    if (confirm("下一關簽核也由您負責，您是否想要合併簽核?")) {
                        postData['nextId'] = result.d;
                        postData['signtogether'] = "signtogether";
                    }
                }
                $.ajax({
                    type: "POST", url: "../Requisitions.aspx/UpdateReocrd",
                    data: JSON.stringify({ 'postData': postData }), contentType: "application/json; charset=utf-8", dataType: "json",
                    success: function (result) {
                        alert(result.d);
                        //window.location.href = `Requisitions.aspx?form=${tableName}&id=${formNo}&forCheck=0`;
                        window.location.href = `Track.aspx`;

                        //location.href = '/Requisitions_List.aspx?form=' + tableName;
                    },
                    error: (e) => { alert("失敗"); console.log(e); }
                });
            }
        },
        error: (e) => { alert("失敗"); console.log(e.responseText); }
    });
}

function dataListInit() {
    $.ajax({
        type: "POST", url: "../Requisitions.aspx/GetEmployee",
        data: JSON.stringify({ 'postData': {} }), contentType: "application/json; charset=utf-8", dataType: "json",
        success: function (result) {
            empList = result.d;
            $('#dataList').empty();
            empList.forEach(item => $("#dataList").append($("<option>").attr('value', item.Item1).text(item.Item2)));
            if (state != 'add') {
                let applyVal = $('#Apply_Person').val();
                let employee = empList.find(item => item.Item1 === applyVal);
                if (employee) $('#applyName').text(employee.Item2);
            }
        },
        error: (e) => console.log(e)
    });
}

$(document).on('change', "#Apply_Person", function () {
    let Item1 = $(this).val();
    let employee = empList.find(item => item.Item1 === Item1);
    if (employee) $('#applyName').text(employee.Item2);
});

function loadProcess() {
    $('#btn_Process').removeAttr('hidden');
    // THÊM DÒNG NÀY ĐỂ KÍCH HOẠT NÚT
    $('#btn_Process').removeAttr('disabled');

    let formNo = $('#FormNo').val();
    let tableName = $('#TableName').val();
    let apply = $('#Apply_Person').val();
    let postData = { tableName: tableName, formNo: formNo, apply: apply, recordId: "" };
    $.ajax({
        type: "POST", url: "../Requisitions.aspx/LoadReocrdProcess",
        data: JSON.stringify({ 'postData': postData }), contentType: "application/json; charset=utf-8", dataType: "json",
        success: (result) => $('#processModal table tbody').html(result.d),
        error: (e) => { alert("失敗"); console.log(e); }
    });
}

function checkProcessResult(type) {
    let recordId = $('#recordId').val();
    let postData = { recordId: recordId };
    $.ajax({
        type: "POST", url: "../Requisitions.aspx/LoadReocrdResult",
        data: JSON.stringify({ 'postData': postData }), contentType: "application/json; charset=utf-8", dataType: "json",
        success: function (result) {
            if (result.d == 0) {
                $('#btn_allow, #btn_notAllow').removeAttr('hidden').removeAttr('disabled');
                // Cập nhật lại hình ảnh cho nút (quan trọng)
                $('#img_allow').attr('src', 'images/allow-b.png'); // Giả sử tên file là allow-b.png
                $('#img_notAllow').attr('src', 'images/notAllow-b.png'); // Giả sử tên file là notAllow-b.png

                if (type == 1) {
                    $('#btn_allow').html('<i class="fas fa-check"></i>准');
                    $('#btn_notAllow').html('<i class="fas fa-times"></i>不准');
                } else {
                    $('#btn_allow').html('<i class="fas fa-check"></i>同意');
                    $('#btn_notAllow').html('<i class="fas fa-times"></i>不同意');
                }
            } else {
                $('#btn_allow, #btn_notAllow').attr('hidden', 'hidden').attr('disabled', true);
            }
        },
        error: (e) => { alert("失敗"); console.log(e); }
    });
}

$('#btn_addSign').click(function () { addSign(); });

//加簽
function addSign() {

    let formId = $('#FormId').val();
    let formNo = $('#FormNo').val();

    let isExist = false;
    $(parent.document).find('#tabs >ul >li').each(function () {
        let thisText = $(this).prop('innerText');
        if (thisText == "加簽設定") {
            isExist = true;
        }
    });

    if (!isExist) {

        addTab("AddSign.aspx", formId, formNo);

    } else if (isExist) {

        //let dataScrollTo = $(this).attr('data-scroll-to');
        let dataScrollTo = "R_AddSign";
        let selectedItem = '';
        let selectTab = '#tab_AddSign';

        //載入單據
        url = "AddSign.aspx?formId=" + formId + "&formNo=" + formNo;
        $(parent.document).find('#frame_AddSign').attr('src', url);

        //$(`a[href="${selectTab}"]`).click();
        $(parent.document).find('#tabName').val(selectTab);
        $(parent.document).find('#btn_tabClick').trigger('click');

        //捲軸滾動
        let scroller = $(".scrollmenu");
        let scrollerWidth = scroller.width();
        let originalLeft = selectedItem.position().left;
        let scroll = originalLeft - (scrollerWidth / 2);
        scroller.stop().animate({
            scrollLeft: scroll
        }, 800);
    }

}

//增加分頁
function addTab(href, formid, formNo) {
    //let label = tabTitle || 'Tab ' + tabCounter;
    let label = "加簽設定";
    //let id = 'tabs-' + tabCounter;
    let id = href;
    let scroll = '';
    href = href + "?formId=" + formid + "&formNo=" + formNo;

    if (id.includes('.aspx'))
        scroll = id.replace('.aspx', '');

    let tabId = 'tab_' + scroll; //tab_R_purchase

    let frameId = 'frame_' + scroll;

    let tabOrder = $('#tabs >ul >li').size() + 1;

    var tabTemplate = '<li class="custom-li" id="' + scroll + '"><a href="#{href}">#{label}</a> <span class="ui-icon ui-icon-close btn del-tab-btn" role="presentation"><i class="fas fa-times"></i></span> </li>';

    var li = $(tabTemplate.replace(/#\{href\}/g, '#' + tabId).replace(/#\{label\}/g, label));

    var height = $(parent.document).find(".wrap-left").height() - 90;

    thisTabs.find('.ui-tabs-nav').append(li);
    thisTabs.append('<div id="' + tabId + '"><iframe id="' + frameId + '" src="' + href + '" height="' + height + 'px" width="100% "></iframe></div>');
    $(parent.document).find('#btn_tabRefresh').trigger('click');
    var tabCount = $(parent.document).find('#tabs >ul >li').size();

    //捲軸滾動
    let scroller = $(".scrollmenu");
    let scrollerWidth = scroller.width();
    scroller.stop().animate({
        scrollLeft: scrollerWidth
    }, 800);

    //tabCounter++;
}

function checkAttach() {
    if ($('#fileTable tbody tr').length > 0) {
        $('#img_attach').attr("src", "images/attach-r.png");
    }
}

//選擇檔案
$('#inputFile').on('change', function (event) {

    let ul = $('<ul></ul>');

    let fileList = $('#fileList');

    //獲取被選擇的文件
    let files = event.target.files;
    if (files.length === 0) {
        fileList.html('No files selected.');
        return;
    }

    allFiles = [...allFiles, ...Array.from(files)];


    $.each(allFiles, function (index, file) {
        let li = $('<li></li>').addClass('file-item');

        let fileName = $('<span></span>').text('名稱: ' + file.name);
        //let fileSize = $('<span></span>').text('大小: ' + (file.size / 1024).toFixed(2) + ' KB');
        //let fileType = $('<span></span>').text('類型: ' + file.type);

        let button = $('<button></button>')
            .addClass('btn btn-outline-secondary round-button ')
            .text('✖')
            .on('click', function () {
                li.remove();

                //將移除的項目從allFiles中過濾掉，更新allFiles陣列
                allFiles = allFiles.filter(f => f.name !== file.name);

                // 使用 DataTransfer 來更新 input 的檔案
                let dataTransfer = new DataTransfer();
                for (let f of allFiles) {
                    dataTransfer.items.add(f);
                }
                //更新#inputFile中的資料
                $('#inputFile')[0].files = dataTransfer.files;

            });

        li.append(fileName);
        li.append(button);
        ul.append(li);
    });

    fileList.empty().append(ul);

    // 使用 DataTransfer 來更新 input 的檔案
    let dataTransfer = new DataTransfer();
    for (let f of allFiles) {
        dataTransfer.items.add(f);
    }

    //更新#inputFile中的資料
    $('#inputFile')[0].files = dataTransfer.files;

});

//檔案上傳
$("body").on("click", "#btn_upload", function () {

    let inputFile = $('#inputFile')[0];

    if (inputFile.files.length === 0) {
        $("#lblMessage").html("請選擇要上傳的檔案");
        $("#lblMessage").removeClass("text-success");
        $("#lblMessage").addClass("text-danger");
        $("#inputFile").focus();
        return;
    }

    let formData = new FormData($('#form1')[0]);


    $.ajax({
        url: '../Upload.ashx',
        type: 'POST',
        data: formData,
        cache: false,
        contentType: false,
        processData: false,
        dataType: 'json',
        success: function (response) {

            fileNames = response.names;
            fileNewNames = response.newnames;
            setTimeout(function () {
                $(".progress").hide();
                $("#lblMessage").html("已上傳成功！");
                $("#lblMessage").removeClass("text-danger");
                $("#lblMessage").addClass("text-success");
            }, 1000);

        },
        error: function (xhr) {
            console.error('Error Status:', xhr.status);
            console.error('Response Text:', xhr.responseText);
            $("#lblMessage").html("上傳失敗：" + xhr.responseText);
            $("#lblMessage").removeClass("text-success");
            $("#lblMessage").addClass("text-danger");
        },
        xhr: function () {
            var fileXhr = $.ajaxSettings.xhr();
            if (fileXhr.upload) {
                $(".progress").show();
                fileXhr.upload.addEventListener("progress", function (e) {
                    if (e.lengthComputable) {
                        var percentage = Math.ceil(((e.loaded / e.total) * 100));
                        $('.progress-bar').text(percentage + '%');
                        $('.progress-bar').width(percentage + '%');
                        if (percentage == 100) {
                            $('.progress-bar').text('100%');
                        }
                    }
                }, false);
            }
            return fileXhr;
        }
    });
});

//刪除附件
$("body").on("click", ".removeFile", function () {

    let dialog = confirm('請確定是否移除？');
    let thisFile = $(this);

    if (dialog) {

        let fileId = $(this).data('id');
        let postData = { fileId: fileId };

        $.ajax({
            type: "POST",
            url: "../Requisitions.aspx/RemoveFile",
            data: JSON.stringify({ 'postData': postData }),
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (result) {
                if (result.d == "success") {
                    alert("移除成功！");

                    thisFile.closest('tr').remove();

                    $('#fileTable tbody tr').each(function (index) {
                        $(this).find('th').text(index + 1);
                    });
                }
            },
            error: (function (e) {
                alert('失敗');
                console.log(e);
            })
        });
    }
});

//主旨
function setSubject(getValue, getLabel) {
    $(document).on('change', ".tableHead", function () {
        $(".tableHead").each(function (index, element) {
            let val;
            let id = $(this).attr("id");
            let labelName = $("label[for='" + id + "']").text().trim();
            let elementType = $(this).prop("type");

            if (id == getLabel) {
                val = getValue;
            } else {

                if (elementType == "datetime-local") {

                    val = $(this).val().split('T')[0];
                } else {

                    val = $(this).val();
                }
            }

            let fieldsArray = $("#SubjectFields").val().split(",");
            let fieldsArray_old = $("#SubjectFields_old").val().split(",");//主旨公式

            if (fieldsArray != "") {

                let i = 0;
                fieldsArray_old.forEach(function (item) {

                    if (item.replace("{", "").replace("}", "") == labelName) {
                        if (item == "{申請人員}") {
                            let applyName = $('#applyName').text();
                            fieldsArray[i] = applyName + "(" + val + ")";
                        } else {
                            fieldsArray[i] = val;
                        }
                    }
                    i++;
                });

                $("#SubjectFields").val(fieldsArray.toString());
                $("#Subject").val(fieldsArray.toString().replaceAll(",", " "));

            }
        });
    });
}

$('.table-req').on('click', '.tableRow-add', () => {
    let rownum = $('.table-req tbody tr').length + 1;
    let formName = $("#FormName").val();
    var postData = { formName: formName, rowNum: rownum };
    $.ajax({
        type: "POST", url: "../Requisitions.aspx/AddRow",
        data: JSON.stringify({ 'postData': postData }), contentType: "application/json; charset=utf-8", dataType: "json",
        success: function (result) {
            $('.table-req tbody').append(result.d);
            $('.table-req tbody tr:last input:first').focus();
            if ($('#TableName').val() == 'Purchase') {
                getPurchaseDate();
            }
        },
        error: (e) => alert(e)
    });
    rowsLength();
});

$(".table-req").on('click', 'button.tableRow-remove', function () {
    $(this).closest('tr').remove();
    rowsLength();
});

function rowsLength() {
    let index = 1;
    $('.table-req tbody tr').each(function () {
        $(this).find('td:first, .num').text(index++);
    });
}

function voidForm() {
    if (confirm('請確定是否作廢？')) {
        let tableName = $('#TableName').val();
        let formNo = $('#FormNo').val();
        let formId = $('#FormId').val();
        let recordId = $('#recordId').val();
        let memo = $('#Memo').val();
        if (recordId != "" && memo.trim() == "") {
            alert("請輸入簽核意見");
            return;
        }
        let postData = { tableName, formNo, formId, recordId, memo };
        $.ajax({
            type: "POST", url: "../Requisitions.aspx/Delete",
            data: JSON.stringify({ 'postData': postData }),
            contentType: "application/json; charset=utf-8", dataType: "json",
            success: function (result) {
                if (result.d == "success") {
                    alert("作廢成功！");
                    window.location.href = `Requisitions.aspx?form=${tableName}&id=${formNo}&forCheck=0`;
                }
            },
            error: (e) => { alert('失敗'); console.log(e); }
        });
    }
}

