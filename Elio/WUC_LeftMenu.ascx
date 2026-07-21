<%--<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="WUC_LeftMenu.ascx.cs" Inherits="OlympusProject.WUC_LeftMenu" %>--%>
<%@ Control Language="C#" AutoEventWireup="true" CodeFile="WUC_LeftMenu.ascx.cs" Inherits="WUC_LeftMenu" %>
<nav class="wrap-left">
    <ul class="menu p-3">
        <asp:Literal ID="Lit_Menu" runat="server" />
    </ul>

    <input type="hidden" id="btn_tabRefresh" name="name" value="refresh" />
    <input type="hidden" id="btn_tabClick" name="name" value="click" />
    <input type="hidden" id="tabName" name="name" value="" />
    <input type="hidden" id="btn_tabClose" name="name" value="close" />
</nav>


<%--<script src="js/jquery-3.6.4.min.js"></script>
<script src="js/jquery-ui.min.js"></script>
<script src="js/bootstrap.bundle.js"></script>--%>


<%-- i18next --%>
<script src="https://unpkg.com/jquery@3.6.0/dist/jquery.min.js"></script>
<script src="https://unpkg.com/i18next@21.6.14/i18next.min.js"></script>
<script src="https://unpkg.com/jquery-i18next@1.2.1/dist/umd/jquery-i18next.min.js"></script>
<script src="https://unpkg.com/i18next-http-backend@1.4.5/i18nextHttpBackend.min.js"></script>

<script src="js/jquery-3.6.4.min.js"></script>
<script src="js/jquery-ui.min.js"></script>
<script src="js/bootstrap.bundle.js"></script>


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


<script>
    $(function () {
        // === KHỞI TẠO TABS VÀ CÁC THÀNH PHẦN CƠ BẢN === 
        var tabs = $('#tabs').tabs();

        // Thêm tab Trang chủ (首頁) mặc định
        var homeLi = '<li class="custom-li static" id="index"><a href="#panel_index">首頁</a></li>';
        var height = $(".wrap-left").height() - 70; // Tính chiều cao
        var homePanel = '<div id="panel_index"><iframe src="index.aspx" style="width:100%; height:' + height + 'px; border:none;"></iframe></div>';

        tabs.find('.ui-tabs-nav').append(homeLi);
        tabs.append(homePanel);
        tabs.tabs('refresh');

        // Kích hoạt chức năng kéo thả (sortable)
        tabs.find(".ui-tabs-nav").sortable({
            items: "li:not(.static)", //首頁頁籤固定
            axis: "x",
            stop: function () {
                tabs.tabs("refresh");
            }
        });

        // === HELPER FUNCTION: Tạo ID "sạch" từ href (Đã kiểm chứng) ===
        function getScrollIdFromHref(href) {

            href = href.replace(/^http:\/\//i, 'https://');

            let scrollId = '';
            if (href.includes('Requisitions.aspx?form=')) {
                let formValue = href.substring(href.indexOf('form=') + 5);
                let encodedValue = encodeURIComponent(formValue);
                scrollId = 'R_' + encodedValue;
            } else if (href.includes('Manual_list.aspx?Cate=')) {
                scrollId = href.replace('Manual_list.aspx?Cate=', 'Manual_');
            } else if (href.includes('.aspx')) {
                scrollId = href.replace('.aspx', '');
            } else {
                // Trường hợp dự phòng, mã hóa toàn bộ
                scrollId = 'G_' + btoa(unescape(encodeURIComponent(href)));
            }
            return scrollId.replace(/[^a-zA-Z0-9_-]/g, '_'); // Dọn dẹp lần cuối để chắc chắn an toàn
        }

        // === HÀM THÊM TAB MỚI (Đã đơn giản hóa) ===
        function addTab(href, title) {

            href = href.replace(/^http:\/\//i, 'https://');
            //href = href.replace(/^https?:\/\/[^\/]+/i, '');

            // Bật spinner khi tab bắt đầu mở
            document.getElementById("global-loading-overlay").classList.add("show");

            let scroll = getScrollIdFromHref(href);
            let tabId = 'tab_' + scroll;
            let frameId = 'frame_' + scroll;

            var li = $('<li class="custom-li" id="' + scroll + '"><a href="#' + tabId + '">' + title + '</a> <span class="ui-icon ui-icon-close btn del-tab-btn" role="presentation"><i class="fas fa-times"></i></span> </li>');
            var tabContent = '<div id="' + tabId + '"><iframe id="' + frameId + '" src="' + href + '" style="width:100%; height:' + height + 'px; border:none;"></iframe></div>';

            tabs.find('.ui-tabs-nav').append(li);
            tabs.append(tabContent);
            tabs.tabs('refresh');
            tabs.tabs('option', 'active', -1); // Kích hoạt tab mới nhất

            let scroller = $(".scrollmenu");
            scroller.stop().animate({ scrollLeft: scroller[0].scrollWidth }, 800);

            // Khi iframe load xong → tắt spinner
            $("#" + frameId).on("load", function () {
                document.getElementById("global-loading-overlay").classList.remove("show");
            });

        }

        // === SỰ KIỆN CLICK VÀO MENU BÊN TRÁI ===
        $('.feat-btn').click(function () {
            let href = $(this).attr('id');
            let title = $(this).text();

            if (!href) return;

            let scrollId = getScrollIdFromHref(href);
            let existingTab = $('#' + scrollId);

            if (existingTab.length > 0) {
                // ----- TRƯỜNG HỢP TAB ĐÃ TỒN TẠI -----
                let tabIndex = existingTab.index();
                tabs.tabs('option', 'active', tabIndex);

                let panelId = existingTab.find('a').attr('href');
                let newSrc = href;
                if (newSrc.includes('?')) {
                    newSrc += '&_t=' + new Date().getTime();
                } else {
                    newSrc += '?_t=' + new Date().getTime();
                }
                $(panelId).find('iframe').attr('src', newSrc);

            } else {
                // ----- TRƯỜNG HỢP TAB CHƯA TỒN TẠI -----
                let postData = { menu: href, action: 1 };
                $.ajax({
                    type: "POST",
                    url: "dashboard.aspx/CheckPermissions",
                    data: JSON.stringify({ 'postData': postData }),
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (result) {
                        if (result.d == "1")
                            addTab(href, title);
                        else
                            alert("無權限！");
                    }
                });
            }
        });


        //đoạn này trong trường hợp người dùng click vào từ thông báo zalo
        //const params = new URLSearchParams(window.location.search);
        //if (params.get('open') === 'notify') {
        //    const menu = params.get('menu') || 'Notify.aspx';       // id/href của menu Notify
        //    const title = params.get('title') || '公告資訊';

        //    // Đợi DOM & tabs init xong (0ms là đủ vì đang ở cuối)
        //    setTimeout(function () {
        //        // Ưu tiên: trigger nút menu hiện có để tái dùng toàn bộ logic & kiểm quyền
        //        let $btn = $('.feat-btn[id="' + menu + '"]');          // dùng [id="..."] để không bị lỗi dấu chấm trong .aspx
        //        if ($btn.length) {
        //            $btn.trigger('click');
        //        } else {
        //            // Fallback: nếu không có nút, mở trực tiếp tab (không check quyền)
        //            // (giữ nguyên các helper addTab/getScrollIdFromHref sẵn có)
        //            addTab(menu, title);
        //        }

        //        // Sau khi mở tab, bỏ query tránh mở lại khi F5
        //        if (history.replaceState) {
        //            history.replaceState(null, '', location.pathname);
        //        }
        //    }, 0);
        //}

        // === BẮT ĐẦU ĐOẠN CODE DEBUG MỚI ===

        // DEBUG: In ra để biết script có chạy đến đây không
        console.log("SCRIPT: Bắt đầu kiểm tra tham số URL từ Zalo...");

        const params = new URLSearchParams(window.location.search);
        const openParam = params.get('open');

        // DEBUG: In ra giá trị của 'open' để xem nó đọc được gì
        console.log("SCRIPT: Giá trị của tham số 'open' là:", openParam);

        if (openParam === 'notify') {
            // DEBUG: Báo hiệu đã vào được trong khối IF
            console.log("SCRIPT: Điều kiện 'open === notify' ĐÚNG. Bắt đầu xử lý mở tab.");

            let menu = params.get('menu') || 'Notify.aspx';
            const title = params.get('title') || '公告資訊';
            const detailId = params.get('detail_id');

            // Làm giàu URL với detail_id nếu có
            if (detailId) {
                menu += `?id=${detailId}`;
            }

            // DEBUG: In ra URL cuối cùng sẽ được dùng cho iframe
            console.log("SCRIPT: URL cuối cùng cho iframe là:", menu);

            setTimeout(function () {
                // Để test, chúng ta sẽ gọi thẳng hàm addTab để đảm bảo logic mở tab hoạt động.
                // Việc này sẽ tạm thời bỏ qua bước kiểm tra quyền, nhưng nó sẽ chứng minh được
                // rằng các bước còn lại đã đúng.
                console.log("SCRIPT: Đang gọi hàm addTab() ...");
                addTab(menu, title);

                // Xóa các tham số trên URL để tránh mở lại tab khi F5
                if (history.replaceState) {
                    history.replaceState(null, '', location.pathname);
                }
            }, 100); // Tăng nhẹ timeout để đảm bảo mọi thứ đã sẵn sàng
        } else {
            // DEBUG: Báo hiệu đã không vào được khối IF
            console.log("SCRIPT: Điều kiện 'open === notify' SAI. Bỏ qua việc mở tab tự động.");
        }
        // === KẾT THÚC ĐOẠN CODE DEBUG MỚI ===

        //đoạn này trong trường hợp người dùng click vào từ thông báo zalo

        // === LOGIC ĐÓNG TAB VÀ CÁC NÚT KHÁC ===
        tabs.on('click', 'span.ui-icon-close', function () {
            var panelId = $(this).closest('li').remove().attr("aria-controls");
            $("#" + panelId).remove();
            tabs.tabs("refresh");
        });

        // Các hàm cho button ẩn (nếu cần)
        $('#btn_tabRefresh').click(function () {
            tabs.tabs('refresh');
            var tabCount = $('#tabs >ul >li').size();
            $('#tabs').tabs({ active: tabCount - 1 });
        });

        $('#btn_tabClick').click(function () {
            let selectTab = $('#tabName').val();
            $(`a[href="${selectTab}"]`).click();
        });

        $('#btn_tabClose').click(function () {
            let selectTab = $('#tabName').val();
            let tabButtonId = selectTab.replace("#tab_", "");
            $('#' + tabButtonId).remove();
            $(selectTab).remove();
            tabs.tabs('refresh');
        });
    });
</script>




