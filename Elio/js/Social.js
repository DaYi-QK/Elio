$(document).ready(function () {

    //計算金額
    $(document).on('change', 'input[name="SocialD_Subtotal"]', function () {

        let total = 0;
        $('input[name="SocialD_Subtotal"]').each(function () {
            total += parseFloat($(this).val());
        });

        $("#Social_Total").val(total);

        setSubject(total, "Social_Total");
        $('.tableHead').change();
    });

    $(document).on('click', 'button.tableRow-remove', function () {

        let total = 0
        var count = $('input[name="SocialD_Subtotal"]').length;
        if (count == 0) {

            $("#Social_Total").val(total);
        } else {
            $('input[name="SocialD_Subtotal"]').each(function () {

                let costNT = parseFloat($(this).val());
                total += costNT;
                $("#Social_Total").val(total);

                setSubject(total, "Social_Total");
                $('.tableHead').change();
            });
        }
    });

});
