<%@ Control Language="C#" AutoEventWireup="true" CodeFile="WUC_LeftMenu_Moblie.ascx.cs" Inherits="WUC_LeftMenu_Moblie" %>

<!-- 1. Lớp mờ nền đen -->
<div id="mobMenuOverlay" class="mob-menu-overlay"></div>

<!-- 2. Khung Menu trượt bên trái -->
<div id="mobMenuSheet" class="mob-menu-sheet">
    
    <!-- Phần đầu menu: Tiêu đề + Nút đóng -->
    <div class="mob-menu-header">
        <span class="menu-title">MENU</span>
        <button type="button" id="btnCloseMenuInner" class="btn-close-menu">
            <i class="fa fa-times"></i>
        </button>
    </div>

    <!-- Nút Đăng xuất -->
    <div class="mob-menu-actions">
        <a href="logout.aspx" class="logout-mini" title="登出">
            <i class="fa fa-sign-out"></i> <span>登出</span>
        </a>
    </div>

    <!-- Nội dung danh sách menu -->
    <div id="mobMenuBody" class="mob-menu-body">
        <ul class="menu menu-file p-3">
            <asp:Literal ID="Literal_Menu" runat="server" />
        </ul>
    </div>
</div>

<style>
    /* --- CSS CHO MENU TRƯỢT TRÁI --- */
    .mob-menu-overlay {
        position: fixed; top: 0; left: 0; right: 0; bottom: 0;
        background: rgba(0,0,0,0.5); z-index: 1001;
        opacity: 0; visibility: hidden; transition: all 0.3s ease;
    }
    .mob-menu-overlay.show { opacity: 1; visibility: visible; }

    .mob-menu-sheet {
        position: fixed; top: 0; bottom: 0;
        left: -280px; /* Ẩn sang trái */
        width: 280px; background: #fff; z-index: 1002;
        transition: left 0.3s cubic-bezier(0.25, 1, 0.5, 1);
        box-shadow: 2px 0 12px rgba(0,0,0,0.15);
        display: flex; flex-direction: column;
    }
    .mob-menu-sheet.expanded { left: 0; }

    /* Nội dung bên trong */
    .mob-menu-header { display: flex; align-items: center; justify-content: space-between; padding: 15px; background: #f8f8f8; border-bottom: 1px solid #eee; }
    .menu-title { font-weight: bold; font-size: 18px; color: #333; }
    .btn-close-menu { border: none; background: transparent; font-size: 20px; color: #999; cursor: pointer; }

    .mob-menu-actions { padding: 10px 15px; border-bottom: 1px solid #eee; }
    .logout-mini { display: inline-flex; align-items: center; gap: 6px; color: #d9534f; font-weight: 600; text-decoration: none; font-size: 14px; }

    .mob-menu-body { flex: 1; overflow-y: auto; padding: 10px 0; }

    /* List Menu Styles */
    .menu.menu-file { list-style: none; padding: 0; margin: 0; }
    .menu.menu-file > li > a.feat-btn { display: block; padding: 12px 15px; color: #333; text-decoration: none; border-bottom: 1px solid #f0f0f0; font-size: 15px; }
    .menu.menu-file > li > a.feat-btn:hover { background: #f9f9f9; }
    .menu.menu-file ul { display: none; background: #fafafa; }
    .menu.menu-file ul li a { padding-left: 30px; }

    body.no-scroll { overflow: hidden; }
</style>

<script type="text/javascript">
    (function ($) {
        $(document).ready(function () {
            var $sheet = $("#mobMenuSheet");
            var $overlay = $("#mobMenuOverlay");
            var $closeBtn = $("#btnCloseMenuInner");
            var $hamburger = $("#btnHamburger");

            function closeMenu() {
                $sheet.removeClass("expanded");
                $overlay.removeClass("show");
                $("body").removeClass("no-scroll");
            }
            function openMenu() {
                $sheet.addClass("expanded");
                $overlay.addClass("show");
                $("body").addClass("no-scroll");
            }

            // Sự kiện click hamburger
            $hamburger.off("click").on("click", function (e) {
                e.preventDefault();
                if ($sheet.hasClass("expanded")) closeMenu(); else openMenu();
            });

            // Sự kiện đóng
            $overlay.add($closeBtn).on("click", function () { closeMenu(); });

            // Sự kiện Accordion Menu
            $("#mobMenuBody").off("click.mobmenu").on("click.mobmenu", ".menu.menu-file > li > a.feat-btn", function (e) {
                var $li = $(this).closest("li");
                var $sub = $li.children("ul.menu.menu-file");
                if ($sub.length) {
                    e.preventDefault();
                    // Đóng menu khác cùng cấp
                    $li.siblings().find("ul.menu.menu-file").slideUp(200);
                    // Mở menu này
                    $sub.slideToggle(200);
                }
            });
        });
    })(jQuery);
</script>