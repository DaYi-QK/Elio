<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Demo_B.aspx.cs" Inherits="Demo_B" %>

<%@ Register Src="~/WUC_Style.ascx" TagPrefix="uc1" TagName="WUC_Style" %>
<%@ Register Src="~/WUC_BottomJs.ascx" TagPrefix="uc1" TagName="WUC_BottomJs" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title>奧林巴斯 - 預約列表</title>
    <uc1:WUC_Style runat="server" ID="WUC_Style" />

    <!-- multi language -->
    <script src="https://unpkg.com/jquery@3.6.0/dist/jquery.min.js"></script>
    <script src="https://unpkg.com/i18next@21.6.14/i18next.min.js"></script>
    <script src="https://unpkg.com/jquery-i18next@1.2.1/dist/umd/jquery-i18next.min.js"></script>
    <script src="https://unpkg.com/i18next-http-backend@1.4.5/i18nextHttpBackend.min.js"></script>
    <!-- /multi language -->

    <!--css page-->
    <style>
        html, body {
            height: 100%;
        }

        form,
        .wrapper,
        .wrap-right,
        .card.cards.card-inner,
        .card.card-inner,
        .card-body,
        .container-fluid {
            height: 100%;
        }


        /* Bọc bảng + footer chung một khối để footer cố định ở đáy khối */
        .tableFootGrid {
            display: grid;
            grid-template-rows: 1fr auto; /* 1fr: vùng cuộn, auto: footer */
            height: 100%;
            min-height: 0; /* rất quan trọng để phần 1fr co/giãn đúng */
        }

        /* Vùng cuộn cho bảng */
        .table-wrapper {
            overflow-y: auto;
            min-height: 0; /* không để min-height lớn cản trở co/giãn */
            max-height: none;
            position: relative;
            background: #F2EEEC; /* cho đồng bộ với trang trên */
        }

        /* Thead sticky như trang NotifySettings */
        .table-sticky thead th {
            position: sticky;
            top: 0;
            z-index: 10;
            background: #F2EEEC;
            background-clip: padding-box;
            border-bottom: 0;
        }

            .table-sticky thead th::after {
                content: "";
                position: absolute;
                left: 0;
                right: 0;
                bottom: 0;
                height: 2px;
                background: #ddd;
                pointer-events: none;
            }

        /* Footer của bảng (bỏ sticky cũ) */
        .pageBox {
            position: static; /* bỏ sticky */
            padding: .5rem .75rem;
            z-index: 10;
            background: #F2EEEC;
            border-top: 1px solid #ddd;
        }

            /* (tuỳ chọn) tinh gọn nút trang */
            .pageBox .pagination .page-link {
                padding: .25rem .5rem;
            }

        /* Xoá hoặc ghi đè những giới hạn cũ để khối grid làm việc chuẩn */
        .table-index-h {
            /* bỏ các dòng cũ:
     min-height: 400px;
     max-height: 500px;
     overflow-y: auto;
  */
            min-height: 0 !important;
            max-height: none !important;
            /*overflow: visible !important;*/
            border-top: none !important;
            margin-top: 0 !important;
            padding-top: 0 !important;
        }

        #ddlStatus {
    cursor:pointer;
}
    </style>


    <!--css button-->
    <style>
        /*.btn-blue{background-color:blue;color:white;}
    .btn-blue:hover{background-color:blue;color:white;}
    .btn-red{background-color:red;color:white;}
    .btn-red:hover{background-color:red;color:white;}*/

        .btn-blue, .btn-red {
            display: inline-flex;
            align-items: center;
            justify-content: center;
            padding: .45rem 1rem;
            font-weight: 700;
            border-radius: .375rem;
            border: 1px solid transparent;
            color: #000;
        }

        .btn-blue {
            background: rgba(13,110,253,.5);
            border-color: rgba(13,110,253,.7);
        }

        .btn-red {
            background: rgba(220,53,69,.5);
            border-color: rgba(220,53,69,.7);
        }

        .btn-blue:hover {
            background: rgba(13,110,253,.7);
        }

        .btn-red:hover {
            background: rgba(220,53,69,.7);
        }

        .btn-green{  background: rgba(54, 184, 82, 0.8); border-color: rgba(1, 113, 26, 0.8); font-weight:700; }
        .btn-green:hover{  background: rgba(37, 155, 63, 0.8); }
    </style>


    <!--css modal-->
    <style>
        .detail-modal-overlay {
    position: fixed;
    inset: 0;
    background: rgba(0, 0, 0, 0.6);
    display: flex;
    align-items: center;
    justify-content: center;
    z-index: 1000;
}

.detail-modal-content {
    background: white;
    padding: 24px 28px;
    border-radius: 12px;
    box-shadow: 0 5px 15px rgba(0,0,0,.3);
    width: min(72vw, 760px);
    font-size: 1rem;
}

.detail-modal-body {
    margin-bottom: 20px;
}

/* ===== Khối text phía trên ===== */
.detail-top-grid {
    display: grid;
    grid-template-columns: 1fr 1fr;
    gap: 24px;
}

.detail-col {
    display: flex;
    flex-direction: column;
}

.detail-row {
    display: flex;
    align-items: flex-start;
    margin-bottom: 14px;
    line-height: 1.6;
}

.detail-label {
    flex-shrink: 0;
    width: 130px;
    color: #6c757d;
}

.detail-value {
    font-weight: 500;
    color: #333;
    word-break: break-word;
}

.text-blue {
    color: #007bff;
    font-weight: bold;
}

.text-red {
    color: #dc3545;
    font-weight: bold;
}

.detail-separator {
    margin: 22px 0;
    border-color: #bfbfbf;
}

/* ===== Khối ảnh phía dưới ===== */
.detail-image-grid {
    display: grid;
    grid-template-columns: 1fr 1fr;
    gap: 24px;
}

.detail-image-col {
    display: flex;
    flex-direction: column;
}

.detail-image-label {
    margin-bottom: 10px;
    color: #6c757d;
    font-weight: 500;
}

.detail-image-box {
    height: 220px;
    border: 1px solid #dcdcdc;
    border-radius: 10px;
    background: #fafafa;
    display: flex;
    align-items: center;
    justify-content: center;
    overflow: hidden;
    position: relative;
    padding: 10px;
    box-sizing: border-box;
}

.detail-preview-image {
    max-width: 100%;
    max-height: 100%;
    width: auto;
    height: auto;
    object-fit: contain;
    display: none;
}

.detail-image-empty {
    color: #999;
    font-size: 14px;
    text-align: center;
}

.detail-modal-footer {
    text-align: center;
}
    </style>



</head>
<body>
    <form id="form1" runat="server">

        <asp:ScriptManager ID="ScriptManager1" runat="server" EnablePageMethods="true"></asp:ScriptManager>

        <div class="container-fluid h-100 d-flex flex-column p-0">
            <article class="wrapper">
                <div class="wrap-right">
                    <div class="card cards card-inner">
                        <div class="card-body p-0">
                            <div class="container-fluid h-100 d-flex flex-column p-0"  style="overflow-x: hidden;">


                            </div>
                        </div>
                    </div>
                </div>
            </article>
        </div>


    </form>


    <uc1:WUC_BottomJs runat="server" ID="WUC_BottomJs" />

    <!-- 搜尋功能 (Enter) enter search -->
    <script>
        $(document).ready(function () {
            $("#searchTxt").keypress(function (e) {
                var key = window.event ? e.keyCode : e.which;
                if (key == 13) {
                    $("#searchBtn").click();
                    return false;
                }
            });
        });
    </script>

    <!-- 打勾框 全選/單選 - Checkall -->
    <script>
        (function () {
            var $all = document.getElementById('chk_all');
            if ($all) {
                $all.addEventListener('change', function () {
                    document.querySelectorAll('.row-check').forEach(function (cb) {
                        cb.checked = $all.checked;
                    });
                });
            }
        })();
    </script>


</body>
</html>




<!-- i18n | Change language -->
<script>
    function getCookie(name) {
        var m = document.cookie.match(new RegExp('(^| )' + name + '=([^;]+)')); return m ? m[2] : null;
    }
    var savedLang = getCookie("lang") || "en";
    i18next.use(i18nextHttpBackend).init({
        lng: savedLang, debug: true, fallbackLng: 'en',
        backend: { loadPath: 'locales/{{lng}}/DS_list.json' }
    }, function () {
        jqueryI18next.init(i18next, $);
        console.log("i18next current lang:", i18next.language);
        updateContent();
    });
    function updateContent() {
        $('[data-i18n]').localize();
        $('#btnDelete').val(i18next.t('delete'));
    }
</script>

