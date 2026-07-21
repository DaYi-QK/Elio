<%@ Page Language="C#" AutoEventWireup="true" CodeFile="dashboard.aspx.cs" Inherits="dashboard" %>

<%@ Register Src="~/WUC_Style.ascx" TagPrefix="uc1" TagName="WUC_Style" %>
<%@ Register Src="~/WUC_BottomJs.ascx" TagPrefix="uc1" TagName="WUC_BottomJs" %>
<%@ Register Src="~/WUC_Footer.ascx" TagPrefix="uc1" TagName="WUC_Footer" %>
<%@ Register Src="~/WUC_Header.ascx" TagPrefix="uc1" TagName="WUC_Header" %>
<%@ Register Src="~/WUC_LeftMenu.ascx" TagPrefix="uc1" TagName="WUC_LeftMenu" %>
<%@ Register Src="~/WUC_Msginfo.ascx" TagPrefix="uc1" TagName="WUC_Msginfo" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title>EIP簽核</title>
    
        <link id="favicon_link" rel="icon" type="image/x-icon" runat="server" />

<%--    <meta name="viewport" content="width=device-width, initial-scale=1, viewport-fit=cover">--%>

    <uc1:WUC_Style runat="server" ID="WUC_Style" />


    <script src="https://unpkg.com/jquery@3.6.0/dist/jquery.min.js"></script>
    <script src="https://unpkg.com/i18next@21.6.14/i18next.min.js"></script>
    <script src="https://unpkg.com/jquery-i18next@1.2.1/dist/umd/jquery-i18next.min.js"></script>
    <script src="https://unpkg.com/i18next-http-backend@1.4.5/i18nextHttpBackend.min.js"></script>

    <%--Load xong ngôn ngữ mới hiện body--%>
    <style>
        body { visibility: hidden; }
    </style>


    <style>
        #global-loading-overlay {
            position: fixed;
            top: 0;
            left: 0;
            width: 100vw;
            height: 100vh;
            background-color: rgba(255,255,255,0.7);
            display: none;
            align-items: center;
            justify-content: center;
            z-index: 9999;
        }

            #global-loading-overlay.show {
                display: flex;
            }

        .lds-spinner {
            display: inline-block;
            position: relative;
            width: 120px; /* tăng từ 80px */
            height: 120px; /* tăng từ 80px */
        }

            .lds-spinner div {
                transform-origin: 60px 60px; /* chỉnh từ 40px 40px */
                animation: lds-spinner 1.2s linear infinite;
            }

                .lds-spinner div:after {
                    content: " ";
                    position: absolute;
                    top: 5px; /* từ 3px */
                    left: 57px; /* từ 37px */
                    width: 8px; /* từ 6px */
                    height: 24px; /* từ 18px */
                    border-radius: 20%;
                    background: #333;
                }

                .lds-spinner div:nth-child(1) {
                    transform: rotate(0deg);
                    animation-delay: -1.1s;
                }

                .lds-spinner div:nth-child(2) {
                    transform: rotate(30deg);
                    animation-delay: -1.0s;
                }

                .lds-spinner div:nth-child(3) {
                    transform: rotate(60deg);
                    animation-delay: -0.9s;
                }

                .lds-spinner div:nth-child(4) {
                    transform: rotate(90deg);
                    animation-delay: -0.8s;
                }

                .lds-spinner div:nth-child(5) {
                    transform: rotate(120deg);
                    animation-delay: -0.7s;
                }

                .lds-spinner div:nth-child(6) {
                    transform: rotate(150deg);
                    animation-delay: -0.6s;
                }

                .lds-spinner div:nth-child(7) {
                    transform: rotate(180deg);
                    animation-delay: -0.5s;
                }

                .lds-spinner div:nth-child(8) {
                    transform: rotate(210deg);
                    animation-delay: -0.4s;
                }

                .lds-spinner div:nth-child(9) {
                    transform: rotate(240deg);
                    animation-delay: -0.3s;
                }

                .lds-spinner div:nth-child(10) {
                    transform: rotate(270deg);
                    animation-delay: -0.2s;
                }

                .lds-spinner div:nth-child(11) {
                    transform: rotate(300deg);
                    animation-delay: -0.1s;
                }

                .lds-spinner div:nth-child(12) {
                    transform: rotate(330deg);
                    animation-delay: 0s;
                }

        @keyframes lds-spinner {
            0% {
                opacity: 1;
            }

            100% {
                opacity: 0;
            }
        }
    </style>



</head>
<body>
    <!-- Spinner overlay -->
    <div id="global-loading-overlay">
        <div class="lds-spinner">
            <div></div>
            <div></div>
            <div></div>
            <div></div>
            <div></div>
            <div></div>
            <div></div>
            <div></div>
            <div></div>
            <div></div>
            <div></div>
            <div></div>
        </div>
    </div>

    <form id="form1" runat="server">
        <div class="container-fluid h-100 d-flex flex-column">
            <uc1:WUC_Header runat="server" ID="WUC_Header" />
            <article class="wrapper">


                <uc1:WUC_LeftMenu runat="server" ID="WUC_LeftMenu" />

                <div class="wrap-right">
                    <div class="card cards">
                        <div class="card-body p-0">
                            <div class="container-fluid h-100 d-flex flex-column">

                                <div id="tabs" class="btngroup">
                                    <%--<a class="custom-btn" id="tabPrev"><</a>--%>

                                    <ul class="d-flex flex-row scrollmenu mb-2">
                                        <%--<li class="custom-li static" id="index">
                                            <a href="#index.aspx">首頁</a>
                                        </li>--%>
                                    </ul>
                                    <%--<a class="custom-btn" id="tabNext">></a>--%>

                                    <%--<div id="index.aspx">
                                        <iframe src="index.aspx" height="800px" width="100%"></iframe>
                                    </div>--%>
                                </div>

                            </div>
                        </div>
                    </div>
                </div>

                <uc1:WUC_Msginfo runat="server" ID="WUC_Msginfo" />


            </article>

            <uc1:WUC_Footer runat="server" ID="WUC_Footer" />


        </div>


    </form>


</body>
</html>
<uc1:WUC_BottomJs runat="server" ID="WUC_BottomJs" />






<%--multi-language || Call file json --%>
<script>
    document.getElementById("global-loading-overlay").classList.add("show");

    function getCookie(name) {
        var match = document.cookie.match(new RegExp('(^| )' + name + '=([^;]+)'));
        if (match) return match[2];
        return null;
    }

    var savedLang = getCookie("lang") || "en"; // default: en

    //i18next
    //    .use(i18nextHttpBackend)
    //    .init({
    //        lng: savedLang,
    //        debug: true,
    //        fallbackLng: 'en',
    //        backend: {
    //            //loadPath: '/locales/{{lng}}/dashboard.json'
    //            //loadPath: '/locales/{{lng}}/WUC_LeftMenu.json'
    //            loadPath: '/locales/{{lng}}/{{ns}}.json'

    //        },
    //        ns: [
    //            'common',
    //            'dashboard',
    //            'WUC_LeftMenu',
    //            'WUC_Right',
    //            'WUC_Header',
    //            'WUC_Footer',
    //            'WUC_Msginfo'
    //        ],
    //    }, function (err, t) {
    //        jqueryI18next.init(i18next, $);
    //        console.log("i18next current lang:", i18next.language); // ✅ Đặt ở đây
    //        updateContent(); // dịch toàn trang + cập nhật label
    //    });

    i18next
        .use(i18nextHttpBackend)
        .init({
            lng: savedLang,
            debug: true,
            fallbackLng: 'en',

            ns: [
                'common',
                'dashboard',
                'WUC_LeftMenu',
                'WUC_Right',
                'WUC_Header',
                'WUC_Footer',
                'WUC_Msginfo'
            ],
            defaultNS: 'common',

            backend: {
                loadPath: 'locales/{{lng}}/{{ns}}.json'
            }
        }, function (err, t) {
            jqueryI18next.init(i18next, $);
            updateContent();
            document.getElementById("global-loading-overlay").classList.remove("show");

            // hiện trang sau khi dịch xong
            document.body.style.visibility = "visible";

        });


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
            case 'vi':
                labelText = 'Ngôn ngữ：Tiếng Việt';
                break;
            default:
                labelText = 'Language: ' + lng;
        }

        $('#currentLanguageLabel').text(labelText);
    }


</script>



<%--Clear cache badge--%>
<script>
    (function () {
        async function setBadge(value) {
            try {
                if (navigator.setAppBadge) {
                    if (typeof value === 'number') await navigator.setAppBadge(value);
                    else await navigator.setAppBadge(); // chấm nếu ko có số
                }
            } catch (e) { /* ignore */ }
        }
        async function clearBadgeEverywhere() {
            try { if (navigator.clearAppBadge) await navigator.clearAppBadge(); } catch (e) { }
            try {
                const reg = await navigator.serviceWorker?.getRegistration?.();
                reg?.active?.postMessage?.({ action: 'clearBadge' }); // sync SW + DB
            } catch (e) { }
        }

        // nhận message từ SW
        //if (navigator.serviceWorker && navigator.serviceWorker.addEventListener) {
        //    navigator.serviceWorker.addEventListener('message', (e) => {
        //        const a = e.data?.action;
        //        if (a === 'setBadge') setBadge(e.data?.value);
        //        if (a === 'clearBadge') clearBadgeEverywhere();
        //    });
        //}

        // Clear khi mở từ notification (SW sẽ thêm ?clearBadge=1)
        const sp = new URL(location.href).searchParams;
        if (sp.get('clearBadge') === '1') {
            clearBadgeEverywhere().then(() => {
                history.replaceState({}, '', location.pathname + location.hash);
            });
        }

        // Clear khi tab về foreground & khi load (đề phòng)
        document.addEventListener('visibilitychange', () => { if (!document.hidden) clearBadgeEverywhere(); });
        window.addEventListener('load', clearBadgeEverywhere);
    })();
</script>


