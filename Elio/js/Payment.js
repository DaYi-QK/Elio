$(document).ready(function () {

    //計算金額
    $(document).on('change', 'input[name="PaymentD_Cost"]', function () {

        let total = 0
        $('input[name="PaymentD_Cost"]').each(function () {

            let cost = parseInt($(this).val());
            total += cost;
            $("#Payment_Total").val(total);
        });
    });

    $(document).on('click', 'button.tableRow-remove', function () {

        let total = 0
        var count = $('input[name="PaymentD_Cost"]').length;
        if (count == 0) {

            $("#Payment_Total").val(total);
        } else {
            $('input[name="PaymentD_Cost"]').each(function () {

                let cost = parseInt($(this).val());
                total += cost;
                $("#Payment_Total").val(total);
            });
        }
    });

    //出差時間
    $('#Payment_TotalTime').prop('type', 'text');

    //計算出差時間
    $("#Payment_SDate").change(function () {

        let sDate = $("#Payment_SDate").val();

        let parts = sDate.split('T');
        let datePart = parts[0];
        let timePart = parts[1] + ':00';

        let formattedDateTime = datePart + ' ' + timePart;

        $('#Payment_SDate').attr('data-date', datePart);
        $('#Payment_SDate').attr('data-time', timePart);

        setSubject(datePart,"Payment_SDate");
        timeCalculate();
    });

    $("#Payment_EDate").change(function () {

        let eDate = $("#Payment_EDate").val();

        let parts = eDate.split('T');
        let datePart = parts[0];
        let timePart = parts[1] + ':00';

        let formattedDateTime = datePart + ' ' + timePart;

        $('#Payment_EDate').attr('data-date', datePart);
        $('#Payment_EDate').attr('data-time', timePart);

        setSubject(datePart,"Payment_EDate");
        timeCalculate();
    });

    function timeCalculate() {

        let sDate = $("#Payment_SDate").val();
        let eDate = $("#Payment_EDate").val();

        if (sDate != "" && eDate != "") {

            if (eDate < sDate) {

                $('#Payment_EDate').val("");
                alert('結束日不可早於出發日');
                return;
            } else if (eDate == sDate) {

                $('#Payment_EDate').val("");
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
            daysDiff = Math.floor(daysDiff);

            $("#Payment_TotalDay").val(daysDiff);

            if (daysDiff > 0) {
                date2.setHours(date2.getHours() - 8);
                date2.setMinutes(date2.getMinutes() - 30);

                let getTime = ('0' + date2.getHours()).slice(-2) + ':' + ('0' + date2.getMinutes()).slice(-2);

                $("#Payment_TotalTime").val(getTime);

                $("#Payment_Type").val("需過夜Stay Night");
            } else {

                // Calculate remaining milliseconds after removing days
                let seconds = timeDiff % (1000 * 3600 * 24);

                // Convert remaining milliseconds to hours
                let hoursDiff = Math.floor(seconds / (1000 * 3600));

                // Calculate remaining milliseconds after removing hours
                seconds %= (1000 * 3600);

                // Convert remaining milliseconds to minutes
                let minutesDiff = Math.floor(seconds / (1000 * 60));

                let totalTime = `${hoursDiff.toString().padStart(2, '0')}:${minutesDiff.toString().padStart(2, '0')}`;

                $("#Payment_TotalTime").val(totalTime);

                $("#Payment_Type").val("當日往返Day Trip");
            }

        }
    }

});
