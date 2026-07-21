<%--<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="WUC_BottomJs.ascx.cs" Inherits="OlympusProject.WUC_BottomJs" %>--%>
<%@ Control Language="C#" AutoEventWireup="true" CodeFile="WUC_BottomJs.ascx.cs" Inherits="WUC_BottomJs" %>
<script src="js/jquery-3.6.4.min.js"></script>
<script src="js/bootstrap.bundle.js"></script>

<script src="https://code.jquery.com/jquery-1.11.1.min.js"></script>
<script src="https://code.jquery.com/ui/1.10.2/jquery-ui.min.js"></script>

<script src="js/jquery.mousewheel.js"></script>
<script src="js/jquery-ui.min.js"></script>

<%-- 左邊選單 --%>
<script>
    $('.hamburger').click(function () {
        $('.wrap-left').toggleClass("close");
        $('.feat-show').removeAttr("style");
    })

    $('.feat-btn').click(function () {
        $(this).next('.feat-show').slideToggle();
        $('.wrap-left').removeClass("close");
    })

    if (/Mobi|Android|iPhone/i.test(navigator.userAgent)) {
        $('.wrap-left').addClass('close');
    };
</script>

<%-- 左邊選單列表收合 --%>
<script>
    $(document).ready(function () {
        $('ul.menu-list a').on('click', function () {
            $('.active').removeClass('active');
            $(this).addClass('active');
        })
    })
</script>


<%-- 手機版登出選單 --%>
<script>
    $(document).ready(function () {
        $("body").on('click', function () {
            $(".other-menu").hide();
        });

        $(".other-menu").click(function (e) {
            e.stopPropagation();
        });

        $(".btn-other").click(function (e) {
            e.stopPropagation();
            $(".other-menu").toggle();
        });
    })
</script>


<%-- 取得首頁高度 --%>
<script>
    $(document).ready(function () {
        let wrapperHeight = $(".wrapper").outerHeight(true);
        $(".wrap-left").css('height', wrapperHeight);

        $(window).resize(function () {
            let browserHeight = $(window).height();
            let headerH = $("header").outerHeight(true);
            let footerH = $("footer").outerHeight(true);
            let total = browserHeight - headerH - footerH;
            $(".wrap-left").css('height', total + "px");
            $('iframe').css('height', total - 70 + "px");
        });
    });

</script>

<%-- 判斷表格高度 --%>
<script>
    $(document).ready(function () {

        tableHeightHandler();

        $(window).resize(function () {
            tableHeightHandler();
        });

        function tableHeightHandler() {
            let browserH = $(window).height();
            let cardBtnH = $(".card-btn").outerHeight(true);
            let cardTitleH = $(".table-Upcoming").outerHeight(true);
            let cardSearchH = $(".card-search").outerHeight(true);
            let pageH = $(".pageBox").outerHeight(true);
            let cardCount = $(".indexCard").length;
            let total = browserH - cardBtnH - cardTitleH - cardSearchH - pageH;
            if (cardCount > 0) {
                $(".table-index-h").css('height', total / 2.5 + "px");
            } else {
                $(".table-index-h").css('height', total + "px");
            }
        };
    });
</script>
