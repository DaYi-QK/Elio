<%@ Page Language="C#" Async="true" AutoEventWireup="true"
    CodeFile="NotifyPreview_review.aspx.cs" Inherits="NotifyPreview_review" %>

<%@ Register
    Src="~/WUC_Style.ascx" TagPrefix="uc1" TagName="WUC_Style" %>
<%@ Register
    Src="~/WUC_BottomJs.ascx" TagPrefix="uc1" TagName="WUC_BottomJs" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title>奧林巴斯</title>
    <uc1:WUC_Style runat="server" ID="WUC_Style" />

    <script src="https://unpkg.com/jquery@3.6.0/dist/jquery.min.js"></script>
    <script src="https://unpkg.com/i18next@21.6.14/i18next.min.js"></script>
    <script src="https://unpkg.com/jquery-i18next@1.2.1/dist/umd/jquery-i18next.min.js"></script>
    <script src="https://unpkg.com/i18next-http-backend@1.4.5/i18nextHttpBackend.min.js"></script>

    <%-- Các script và CSS khác giữ nguyên --%>
    <script src="https://unpkg.com/jquery@3.6.0/dist/jquery.min.js"></script>
    <link
        rel="stylesheet"
        href="https://maxcdn.bootstrapcdn.com/bootstrap/3.4.1/css/bootstrap.min.css" />
    <script
        src="https://kit.fontawesome.com/9a5346670e.js"
        crossorigin="anonymous"></script>

    <style>
        html,
body {
    height: 100%;
}
/* đảm bảo thừa kế chiều cao */
.container-fluid,
.wrapper,
.wrap-right,
.card-inner {
    min-height: 100vh;
}

        .flex-body label {
            flex: 0 0 100px;
        }
    </style>
    <%--/* --- Toàn bộ CSS của bạn giữ nguyên --- */--%>
    <style>
        .main-content {
            flex: 1;
            background-color: transparent;
            font-family: "Microsoft JhengHei", "微軟正黑體", sans-serif;
        }

        .announcement-article {
            background-color: #ffffff;
            border: 1px solid #dcdcdc;
        }

        .article-body-wrapper {
            height: 600px;
            overflow-y: auto;
            padding: 25px;
        }

            .article-body-wrapper::-webkit-scrollbar {
                width: 8px;
            }

            .article-body-wrapper::-webkit-scrollbar-track {
                background: #f1f1f1;
            }

            .article-body-wrapper::-webkit-scrollbar-thumb {
                background: #c1c1c1;
                border-radius: 4px;
            }

                .article-body-wrapper::-webkit-scrollbar-thumb:hover {
                    background: #a8a8a8;
                }

        .article-content {
            line-height: 1.8;
            color: #333;
        }

            .article-content h3 {
                font-size: 18px;
                margin-top: 2em;
                margin-bottom: 0.8em;
            }

            .article-content p {
                margin-top: 0;
                margin-bottom: 1em;
                text-align: justify;
            }
    </style>

    <%-- div header --%>
    <style>
        .ann-review {
            background: #f2eeec;
            font: 14px/1.6 "Noto Sans TC", "Microsoft JhengHei", system-ui, sans-serif;
            color: #333;
        }

        .ann-review__head {
            display: flex;
            align-items: center;
            gap: 8px;
            padding: 8px 10px;
            font-weight: 600;
            background: linear-gradient(#ebe7e6, #dedad9);
            border-bottom: 1px solid #cfc8c5;
            border-radius: 6px 6px 0 0;
        }

        .ann-review__chev {
            color: #555;
            font-weight: 700;
        }

        .ann-review__body {
            padding: 12px;
        }

        .ann-row {
            display: flex;
            align-items: center;
            gap: 8px;
            margin-bottom: 8px;
        }

        .ann-pair {
            display: flex;
            align-items: baseline;
            gap: 8px;
            flex: 1;
            min-width: 0;
        }

        .ann-label {
            min-width: 72px;
            color: #666;
        }

        .ann-value {
            flex: 1;
            white-space: nowrap;
            overflow: hidden;
            text-overflow: ellipsis;
        }

        .ann-review__actions {
            margin-left: auto;
            display: flex;
            gap: 8px;
        }

        /*.ann-btn {
            padding: 6px 12px;
            font-size: 12px;
            cursor: pointer;
            border-radius: 6px;
            border: 1px solid #b5bcc3;
            background: #e6e9ed;
        }

        .ann-btn--primary {
            background: #f0c3b5;
            border-color: #c8a59b;
        }*/

        .btn-return {
    padding: 8px 16px;
    background-color: red;
    border: 1px solid #c9bbae;
    border-radius: 4px;
    color: white;
    font-weight: bold;
    cursor: pointer;
}

        .btn-return:hover{
            background-color: red;
            color: white;
        }

        .btn-save {
    padding: 8px 16px;
    background-color: blue;
    border: 1px solid #c9bbae;
    border-radius: 4px;
    color: white;
    font-weight: bold;
    cursor: pointer;
}

    .btn-add-new:hover {
        background-color: blue;
        color: white;
    }


        /* Checkbox nằm bên phải hàng 公告內容 */
        .ann-status {
            margin-left: auto; /* ✨ chìa khóa: đẩy cụm này sát phải */
            display: flex;
            align-items: center;
            gap: 14px;
            white-space: nowrap;
            padding-top: 0;
        }

            .ann-status label {
                display: flex;
                align-items: center;
                gap: 6px;
                font-size: 13px;
                user-select: none;
            }

            .ann-status input[type="checkbox"] {
                width: 16px;
                height: 16px;
            }

            .ann-status .pass input {
                accent-color: #d4423a;
            }

            .ann-status .fail input {
                accent-color: #5677c1;
            }

            .chksend input[type="checkbox"] {
                width: 16px;
                height: 16px;
                color:blue;
                margin-top:8px;
                cursor:pointer;
            }

    </style>

    <!-- Css for published -->
    <style>
        /* Container chính cho hai cột */
        .diff-container {
            display: flex;
            gap: 20px; /* Khoảng cách giữa hai cột */
            width: 100%;
        }

        /* Kiểu cho mỗi cột (panel) */
        .diff-panel {
            flex: 1; /* Mỗi cột chiếm 50% không gian */
            min-width: 0;
            border: 1px solid #dcdcdc;
            display: flex;
            flex-direction: column; /* Sắp xếp header và content theo chiều dọc */
        }

        /* CSS MỚI CHO HEADER CỦA TỪNG PANEL */
        .diff-panel__header {
            display: flex;
            justify-content: space-between; /* ✨ Chìa khóa để đẩy item ra 2 bên */
            align-items: center;
            padding: 10px 15px;
            font-size: 15px;
            font-weight: bold;
            background-color: #f5f5f5;
            border-bottom: 1px solid #dcdcdc;
        }

        /* Vùng nội dung có scrollbar */
        .article-body-wrapper {
            height: 600px;
            overflow-y: auto;
            padding: 25px;
            background-color: #fdfdfd;
            flex-grow: 1;
        }

            .article-body-wrapper::-webkit-scrollbar {
                width: 8px;
            }

            .article-body-wrapper::-webkit-scrollbar-track {
                background: #f1f1f1;
            }

            .article-body-wrapper::-webkit-scrollbar-thumb {
                background: #c1c1c1;
                border-radius: 4px;
            }

                .article-body-wrapper::-webkit-scrollbar-thumb:hover {
                    background: #a8a8a8;
                }

        .article-content {
            line-height: 1.8;
            color: #333;
        }
    </style>

</head>
<body>
    <form id="form1" runat="server">
        <div class="container-fluid h-100 d-flex flex-column p-0">
            <article class="wrapper">
                <div class="wrap-right">
                    <div class="card cards card-inner">
                        <div class="card-body p-0">
                            <div class="container-fluid">
                                <main class="main-content">
                                    <div class="ann-review">
                                        <div class="ann-review__head">
                                            <span class="ann-review__chev">»</span>
                                            <span data-i18n="approvenotify">公告審核</span>
                                        </div>

                                        <div class="ann-review__body">
                                            <!-- 公告名稱 + nút -->
                                            <div class="ann-row">
                                                <div class="ann-pair">
                                                    <span class="ann-label" data-i18n="titlenotify">公告名稱</span>
                                                    :
                                                    <span class="ann-value">
                                                        <asp:Literal
                                                            ID="ltrBreadcrumbTitle"
                                                            runat="server"></asp:Literal>
                                                    </span>
                                                </div>
                                                <div class="ann-review__actions">

                                                    <%--<button class="ann-btn">取消</button>--%>
                                                    <a
                                                        href="NotifyPreview.aspx"
                                                        class="btn-return"
                                                        style="text-decoration: none"
                                                        data-i18n="cancel">取消</a>
  
                                                    <asp:Button
                                                        ID="btnSave"
                                                        runat="server"
                                                        Text="儲存"
                                                        CssClass="btn-save"
                                                        OnClick="btnSave_Click"
                                                        UseSubmitBehavior="true" OnClientClick="showOverlay(); return true;"/>
                                                </div>
                                            </div>

                                            <!-- Create user -->
                                            <div class="ann-row">
                                                <span class="ann-label" data-i18n="createby">建立人員 </span>:
                                                <asp:Label
                                                    ID="txtUserCreate"
                                                    runat="server"
                                                    Class="ann-value"></asp:Label>
                                            </div>

                                            <!-- Select method send notify -> current not in use -->
                                            <div class="ann-row" runat="server" id="sendwebpush">
                                                <span class="ann-label" data-i18n="sendwebpush">Send webpush </span>:
                                                <div class="chksend">
                                                    <asp:CheckBox
                                                        ID="chkSendWP"
                                                        runat="server"
                                                        Checked="true" CssStyle="color:blue" />
                                                </div>
                                            </div>

                                            <div class="ann-row" runat="server" id="sendzalo">
                                                <span class="ann-label" data-i18n="sendzalo">send zalo </span>:
                                                <div class="chksend">
                                                        <asp:CheckBox
                                                            ID="chkSendZalo"
                                                            runat="server"
                                                            Checked="true" CssStyle="color:blue" />
                                                </div>
                                                
                                            </div>


                                            <!-- 公告內容 + checkbox  -->
                                            <div class="ann-row">
                                                <span class="ann-label" data-i18n="content">公告內容 </span>:

                                                 <div
                                                     class="ann-status"
                                                     id="divReviewControls"
                                                     runat="server">
                                                     <label class="pass" style="color: red; cursor:pointer">
                                                         <%-- Thay thế input bằng asp:CheckBox --%>
                                                         <asp:CheckBox
                                                             ID="chkPass"
                                                             runat="server"
                                                             Checked="true" />
                                                         <span data-i18n="approve">通過</span>
                                                     </label>
                                                     <label class="fail" style="color: blue; cursor:pointer">
                                                         <%-- Thay thế input bằng asp:CheckBox --%>
                                                         <asp:CheckBox ID="chkFail" runat="server" />
                                                         <span data-i18n="reject">不通過</span>
                                                     </label>
                                                 </div>
                                            </div>
                                        </div>
                                    </div>

                                    <!-- Content of notify ||-> UI for the first review -->
                                    <article class="announcement-article" id="notpublish" runat="server">
                                        <div class="article-body-wrapper">
                                            <div class="article-content">
                                                <!-- Load notify from server -->
                                                <asp:Literal
                                                    ID="ltrArticleContent"
                                                    runat="server"></asp:Literal>
                                            </div>
                                        </div>
                                    </article>

                                    <!-- Content of notify ||-> UI for the second review -->
                                    <div class="diff-container" id="publish" runat="server">
                                        <!-- Cột bên trái: Nội dung sửa đổi -->
                                        <section class="diff-panel">
                                            <div class="diff-panel__header">
                                                <span data-i18n="modifycontent">修改內容</span>
                                                <!-- Cụm checkbox đã được chuyển vào đây -->
                                                <div
                                                    class="ann-status"
                                                    id="div1"
                                                    runat="server">
                                                    <label class="pass" style="color: red; cursor:pointer">
                                                        <asp:CheckBox
                                                            ID="chkApprove"
                                                            runat="server"
                                                            Checked="true" />

                                                        <span data-i18n="approve">通過</span>
                                                    </label>
                                                    <label class="fail" style="color: blue; cursor:pointer">
                                                        <asp:CheckBox ID="chkReject" runat="server" />
                                                        <span data-i18n="reject">不通過</span>
                                                    </label>
                                                </div>
                                            </div>
                                            <div class="article-body-wrapper">
                                                <div class="article-content">
                                                    <asp:Literal
                                                        ID="ltrModifiedContent"
                                                        runat="server"></asp:Literal>
                                                </div>
                                            </div>
                                        </section>

                                        <!-- Cột bên phải: Bản gốc -->
                                        <section class="diff-panel">
                                            <div class="diff-panel__header">
                                                <span data-i18n="previous">原文</span>
                                            </div>
                                            <div class="article-body-wrapper">
                                                <div class="article-content">
                                                    <asp:Literal
                                                        ID="ltrOriginalContent"
                                                        runat="server"></asp:Literal>
                                                </div>
                                            </div>
                                        </section>
                                    </div>

                                </main>
                            </div>
                        </div>
                    </div>
                </div>
            </article>
        </div>



        <!--overplay after user click submit > prevent click another control-->
<div id="pageOverlay" style="display: none; position: fixed; top: 0; left: 0; width: 100%; height: 100%; background: rgba(0,0,0,0.35); z-index: 9999;">
    <div style="position: absolute; top: 50%; left: 50%; transform: translate(-50%,-50%); background: #fff; padding: 24px 32px; border-radius: 8px; font-size: 16px; box-shadow: 0 4px 12px rgba(0,0,0,.2); text-align: center;">
        ⏳ <span data-i18n="processing">Đang xử lý, vui lòng chờ...</span>
    </div>
</div>

<script>
    function showOverlay() {
        var ov = document.getElementById('pageOverlay');
        if (ov) ov.style.display = 'block';
    }

    function hideOverlay() {
        var ov = document.getElementById('pageOverlay');
        if (ov) ov.style.display = 'none';
    }
</script>


    </form>

    <uc1:WUC_BottomJs runat="server" ID="WUC_BottomJs" />
    <script src="https://maxcdn.bootstrapcdn.com/bootstrap/3.4.1/js/bootstrap.min.js"></script>
    <%-- Các script khác giữ nguyên --%> <%--script để chỉ chọn được 1
    checkbox--%>
    <script>
        document.addEventListener("DOMContentLoaded", function () {
            // Áp dụng cho mọi khối .ann-status trên trang (nếu có nhiều)
            document.querySelectorAll(".ann-status").forEach(function (group) {
                const boxes = group.querySelectorAll('input[type="checkbox"]');
                boxes.forEach(function (box) {
                    box.addEventListener("change", function () {
                        if (this.checked) {
                            boxes.forEach(function (b) {
                                if (b !== box) b.checked = false;
                            });
                        }
                    });
                });
            });
        });
    </script>
</body>
</html>

<%-- i18n --%>
<script>
    function getCookie(name) {
        var m = document.cookie.match(new RegExp("(^| )" + name + "=([^;]+)"));
        return m ? m[2] : null;
    }
    var savedLang = getCookie("lang") || "en";
    i18next.use(i18nextHttpBackend).init(
        {
            lng: savedLang,
            debug: true,
            fallbackLng: "en",
            backend: { loadPath: "locales/{{lng}}/NotifyPreview_review.json" },
        },
        function () {
            jqueryI18next.init(i18next, $);
            console.log("i18next current lang:", i18next.language);
            updateContent();
        }
    );
    function updateContent() {
        $("[data-i18n]").localize();
        $("#btnSave").val(i18next.t("btnsave"));
    }
</script>
