$(document).ready(function () {

    //計算金額
    $(document).on('change', 'input[name="PaymentFD_Cost"], input[name="PaymentFD_Rate"]', function () {

        let cost = $(this).closest('tr').find('input[name="PaymentFD_Cost"]').val() || 0;
        let rate = $(this).closest('tr').find('input[name="PaymentFD_Rate"]').val() || 0;

        let costNT = Math.round(cost * rate);

        $(this).closest('tr').find('input[name="PaymentFD_CostNT"]').val(costNT);

        let total = 0;
        $('input[name="PaymentFD_CostNT"]').each(function () {
            total += parseFloat($(this).val());
        });

        $("#PaymentF_Total").val(total);

    });

    $(document).on('click', 'button.tableRow-remove', function () {

        let total = 0
        var count = $('input[name="PaymentFD_CostNT"]').length;
        if (count == 0) {

            $("#PaymentF_Total").val(total);
        } else {
            $('input[name="PaymentFD_CostNT"]').each(function () {

                let costNT = parseFloat($(this).val());
                total += costNT;
                $("#PaymentF_Total").val(total);
            });
        }
    });

    //計算出差時間
    $("#PaymentF_SDate").change(function () {

        let sDate = $("#PaymentF_SDate").val();

        $('#PaymentF_SDate').attr('data-date', sDate);

        timeCalculate();
    });

    $("#PaymentF_EDate").change(function () {

        let eDate = $("#PaymentF_EDate").val();

        $('#PaymentF_EDate').attr('data-date', eDate);

        timeCalculate();
    });

    function timeCalculate() {

        let sDate = $("#PaymentF_SDate").val();
        let eDate = $("#PaymentF_EDate").val();

        if (sDate != "" && eDate != "") {

            if (eDate < sDate) {

                $('#PaymentF_EDate').val("");
                alert('結束日不可早於出發日');
                return;
            } else if (eDate == sDate) {

                $('#PaymentF_EDate').val("");
                alert('結束日不可等於出發日');
                return;
            }

            let date1 = new Date(sDate);
            let date2 = new Date(eDate);

            // Calculate the time difference in milliseconds
            let timeDiff = date2.getTime() - date1.getTime();

            // Convert time difference from milliseconds to days
            let daysDiff = timeDiff / (1000 * 3600 * 24);

            // Round off the days difference to handle any fractional values
            daysDiff = Math.round(daysDiff);

            $("#PaymentF_TotalDay").val(daysDiff);
        }
    }

});
