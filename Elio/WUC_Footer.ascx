<%--<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="WUC_Footer.ascx.cs" Inherits="OlympusProject.WUC_Footer" %>--%>
<%@ Control Language="C#" AutoEventWireup="true" CodeFile="WUC_Footer.ascx.cs" Inherits="WUC_Footer" %>
<header>
    <!-- i18next & jQuery -->
<script src="https://unpkg.com/jquery@3.6.0/dist/jquery.min.js"></script>
<script src="https://unpkg.com/i18next@21.6.14/i18next.min.js"></script>
<script src="https://unpkg.com/jquery-i18next@1.2.1/dist/umd/jquery-i18next.min.js"></script>
<script src="https://unpkg.com/i18next-http-backend@1.4.5/i18nextHttpBackend.min.js"></script>

</header>
<footer>
    <div class="row">
        <div class="col-md-8 text-start">
            <label id="currentLanguageLabel">語言: </label>
        </div>
        <div class="col-md-4">
            <p class="mt-1 mb-1">&copy; ooooo All Rights Reserved .Design by <a href="https://www.erpking.com.tw/index">Quickin</a></p>
        </div>
    </div>
</footer>


<%--multi-language - use for all page--%>
<script>
    function getCookie(name) {
        var match = document.cookie.match(new RegExp('(^| )' + name + '=([^;]+)'));
        if (match) return match[2];
        return null;
    }

    function updateContent() {
        $('[data-i18n]').localize();
        updateLanguageLabel(); // gọi cập nhật label
    }

    function updateLanguageLabel() {
        var lng = i18next.language;
        var labelText = '';
        switch (lng) {
            case 'en':
                labelText = 'Language: English';
                break;
            case 'zh':
                labelText = '語言：中文';
                break;
            default:
                labelText = 'Language: ' + lng;
        }

        $('#currentLanguageLabel').text(labelText);
    }
</script>