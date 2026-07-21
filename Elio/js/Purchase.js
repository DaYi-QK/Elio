$(document).ready(function () {

    //計算金額
    $(document).on('change', 'input[name="PurchaseD_Qty"], input[name="PurchaseD_Price"]', function () {

        let qty = parseInt($(this).closest('tr').find('input[name="PurchaseD_Qty"]').val()) || 0;
        let price = parseInt($(this).closest('tr').find('input[name="PurchaseD_Price"]').val()) || 0;
        let subtotal = qty * price;

        $(this).closest('tr').find('input[name="PurchaseD_Subtotal"]').val(subtotal);

        let total = 0
        $('input[name="PurchaseD_Subtotal"]').each(function () {

            let subtotal = parseInt($(this).val());
            total += subtotal;
            $("#Purchase_Total").val(total);
        });
    });

    $(document).on('click', 'button.tableRow-remove', function () {

        let total = 0
        var count = $('input[name="PurchaseD_Subtotal"]').length;
        if (count == 0) {

            $("#Purchase_Total").val(total);
        } else {
            $('input[name="PurchaseD_Subtotal"]').each(function () {

                let subtotal = parseInt($(this).val());
                total += subtotal;
                $("#Purchase_Total").val(total);
            });
        }
    });

});

//取得採購類別
function getPurchaseType() {

    let account = $('#LoginAccount').val();

    postData = { account: account };

    $.ajax({
        type: "POST",
        url: "../Requisitions.aspx/GetPurchaseType",
        data: JSON.stringify({ 'postData': postData }),
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        success: function (result) {
            let purchaseType = result.d;
            $("#Purchase_Type").val(purchaseType);
        },
        error: (function (e) {
            alert("失敗");
            console.log(e);
        })
    });
}

//預設需求日期
function getPurchaseDate() {

    let purchaseDate = $('.table-req tbody tr:last input[name="PurchaseD_Date"]');

    let today = new Date().toISOString().split('T')[0];

    purchaseDate.val(today);
}