<%@ Page Language="C#" AutoEventWireup="true" CodeFile="ProcessCat.aspx.cs" Inherits="ProcessCat" %>

<%@ Register Src="~/WUC_Style.ascx" TagPrefix="uc1" TagName="WUC_Style" %>
<%@ Register Src="~/WUC_BottomJs.ascx" TagPrefix="uc1" TagName="WUC_BottomJs" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title>奧林巴斯</title>
    <uc1:WUC_Style runat="server" ID="WUC_Style" />

            <%--packed multi language--%>
<script src="https://unpkg.com/jquery@3.6.0/dist/jquery.min.js"></script>
<script src="https://unpkg.com/i18next@21.6.14/i18next.min.js"></script>
<script src="https://unpkg.com/jquery-i18next@1.2.1/dist/umd/jquery-i18next.min.js"></script>
<script src="https://unpkg.com/i18next-http-backend@1.4.5/i18nextHttpBackend.min.js"></script>
<%--packed multi language--%>

</head>
<body>
    <form id="form1" runat="server">
        <div class="container-fluid h-100 d-flex flex-column p-0">
            <%--<uc1:WUC_Header runat="server" ID="WUC_Header" />--%>

            <article class="wrapper">
                <%--<uc1:WUC_LeftMenu runat="server" ID="WUC_LeftMenu" />--%>

                <div class="wrap-right">
                    <div class="card cards card-inner">
                        <div class="card-body p-0">
                            <div class="container-fluid">
                                <%--<div class="btngroup">
                                    <a class="custom-btn" href="index.aspx" role="button">首頁</a>
                                    <a class="custom-btn btn-1" href="#" role="button">雜項請購單<div class="btn del-item-btn"><i class="fas fa-times"></i></div>
                                    </a>
                                    <a class="custom-btn btn-1" href="#" role="button">國內出差請款<div class="btn del-item-btn"><i class="fas fa-times"></i></div>
                                    </a>
                                    <a class="custom-btn btn-1" href="#" role="button">ERP權限申請表<div class="btn del-item-btn"><i class="fas fa-times"></i></div>
                                    </a>
                                    <a class="custom-btn btn-1" href="#" role="button">海外出差費用簽呈<div class="btn del-item-btn"><i class="fas fa-times"></i></div>
                                    </a>
                                </div>--%>

                                <div class="row">
                                    <div class="col-md-9 mb-2">
                                        <div class="pt-2 d-flex custom-btn-group">
                                            <div class="me-2">
                                                <button type="button" id="btn_browse" onclick="location.href='ProcessCat_List.aspx'" class="btn btn-outline-secondary">
                                                    <img src="images/browse-b.png" width="20" /><span data-i18n="browse">瀏覽</span>
                                                </button>
                                                <%--<img id="img_browse" src="images/browse-b.png" width="30" />
                                                <a href="ProcessCat_List.aspx" id="btn_browse">瀏覽</a><sub class="text-danger fw-bolder">1</sub>--%>
                                            </div>

                                            <div class="me-2">
                                                <button type="button" id="btn_saveProcess" class="btn btn-outline-secondary">
                                                    <img src="images/save.png" width="20" /><span data-i18n="archive">存檔</span>
                                                </button>
                                                <%--<img src="images/save.png" alt="save" width="20" />
                                                <a id="btn_saveProcess" href="javascript:void(0)">存檔</a>--%>
                                            </div>

                                            <div class="me-2">
                                                <button type="button" id="btn_refresh" class="btn btn-outline-secondary">
                                                    <img src="images/sync.png" width="20" /><span data-i18n="reorganize">重整</span>
                                                </button>
                                                <%--<img src="images/sync.png" alt="sync" width="20" />
                                                <a id="btn_refresh" href="javascript:void(0)">重整</a>--%>
                                            </div>
                                        </div>
                                    </div>
                                </div>

                                <div class="row">
                                    <div class="col-md-6 mb-2">
                                        <label for="" data-i18n="single_category">單別</label>
                                        <asp:DropDownList ID="FormNameList" runat="server" AutoPostBack="true" OnSelectedIndexChanged="FormNameList_SelectedIndexChanged"></asp:DropDownList>
                                        <asp:TextBox ID="FormTable" runat="server" disabled="disabled"></asp:TextBox>
                                        <asp:TextBox ID="FormId" runat="server" disabled="disabled"></asp:TextBox>
                                    </div>
                                </div>

                                <div class="row">
                                    <div class="col-md-6 mb-2">
                                        <%--<button type="button" id="btn_saveProcess" class="btn btn-sm btn-secondary">
                                            <i class="fas fa-save"></i>
                                        </button>--%>
                                    </div>
                                </div>

                            </div>

                            <asp:Literal ID="Lit_PurchaseCat" runat="server" />

                            <%--<div class="border border-secondary rounded-1 m-3">
                                <div class="card-body">

                                    <div class="row">
                                        <div class="col-md-6 mb-2">
                                            <label for="">採購類別：</label>
                                            <input type="text" name="name" value="" class="form-control form-control-sm" disabled />
                                        </div>
                                    </div>

                                    <div class="row">
                                        <p>總金額限制</p>
                                        <p>(說明說明)</p>
                                    </div>

                                    <div class="border-0 rounded-0">
                                        <div id="table-req-1" class="table-responsive position-relative">
                                            <button type="button" id="tableRow-add-1" class="btn btn-sm btn-secondary">
                                                <i class="fas fa-plus"></i>
                                            </button>
                                            <table id="table_data_1" class="table table-index d-inline-flex ">
                                                <tbody>
                                                    <tr>
                                                        <td>從</td>
                                                        <td>
                                                            <input type="text" name="name" value="" />
                                                        </td>
                                                        <td>元，到</td>
                                                        <td>
                                                            <input type="text" name="name" value="" />
                                                        </td>
                                                        <td>元　設定一</td>
                                                        <td>
                                                            <i class="fas fa-trash"></i>
                                                        </td>
                                                    </tr>
                                                </tbody>
                                            </table>
                                        </div>
                                    </div>

                                </div>
                            </div>--%>
                        </div>
                    </div>
                </div>

                <%--<uc1:WUC_Msginfo runat="server" ID="WUC_Msginfo" />--%>
            </article>
            <%--<uc1:WUC_Footer runat="server" ID="WUC_Footer" />--%>
        </div>
    </form>
</body>
</html>

<uc1:WUC_BottomJs runat="server" ID="WUC_BottomJs" />

<asp:Literal ID="Button_JS" runat="server"></asp:Literal>

<script>

    $(document).ready(function () {
    });

    //存檔流程類別
    $('#btn_saveProcess').click(function () {
        var postData = {};
        var dataRows = [];

        let formId = $('#FormNameList').val();
        let formTable = $('#FormTable').val();

        $(".table-req tbody tr").each(function () {

            let obj = {};
            obj['range1'] = $(this).find(`td:eq(1) input`).val();
            obj['range2'] = $(this).find(`td:eq(3) input`).val();
            obj['purchaseCat'] = $(this).find(`td:eq(6) input`).val();
            obj['id'] = $(this).find(`td:eq(7) input`).val();

            if (obj['range1'] == "" || obj['range2'] == "") {
                alert('內容不可為空');
                return false;
            }

            dataRows.push(obj)
        });

        postData['formId'] = formId;
        postData['formTable'] = formTable;
        postData['dataRow'] = dataRows;

        //console.log(postData);

        $.ajax({
            type: "POST",
            url: "ProcessCat.aspx/SaveProcess",
            data: JSON.stringify({ 'postData': postData }),
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (result) {
                alert(result.d);
                //window.location.href = "ProcessCat_List.aspx";
                window.location.href =
                     '<%= ResolveUrl("~/" + System.Configuration.ConfigurationManager.AppSettings["appendStr"] + "ProcessCat_List.aspx") %>';

            },
            error: (function (e) {
                alert("失敗");
                console.log(e);
            })
        });
    });

    //回流程類別列表
    $('#btn_browse').click(function () {

        $.ajax({
            type: "POST",
            url: "ProcessCat.aspx/IsEdit",
            data: JSON.stringify({ 'id': $("#FormId").val(), 'status': '0' }),
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (result) {
                //window.location.href = "ProcessCat_List.aspx";
                window.location.href =
                    '<%= ResolveUrl("~/" + System.Configuration.ConfigurationManager.AppSettings["appendStr"] + "ProcessCat_List.aspx") %>';

            },
            error: (function (e) {
                alert("失敗");
                console.log(e);
            })
        });
    });

    //畫面重整
    $('#btn_refresh').click(function () {
        document.location.reload();
    })

</script>

<%--multi language--%>
<script>
    function getCookie(name) {
        var match = document.cookie.match(new RegExp('(^| )' + name + '=([^;]+)'));
        if (match) return match[2];
        return null;
    }


    var savedLang = getCookie("lang") || "en"; // default: en

    i18next
        .use(i18nextHttpBackend)
        .init({
            lng: savedLang,
            debug: true,
            fallbackLng: 'en',
            backend: {
                loadPath: 'locales/{{lng}}/ProcessCat.json'
            }
        }, function (err, t) {
            jqueryI18next.init(i18next, $);
            console.log("i18next current lang:", i18next.language); // ✅ Đặt ở đây
            updateContent(); // dịch toàn trang + cập nhật label
        });

    function updateContent() {
        $('[data-i18n]').localize();
        //$('#PTY010').val(i18next.t('void'));  // áp dụng JSON giữ nguyên asp:Button
    }
</script>
<%--multi language--%>