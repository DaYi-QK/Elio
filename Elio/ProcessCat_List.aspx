<%@ Page Language="C#" AutoEventWireup="true" CodeFile="ProcessCat_List.aspx.cs" Inherits="ProcessCat_List" %>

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
                            <div class="container-fluid h-100 d-flex flex-column p-0">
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

                                <div class="mb-2 text-end card-btn">
                                    <div class="">
                                        <button type="button" id="btn_add" class="btn btn-sm btn-outline-secondary">
                                            <img src="images/add-b.png" width="20" /><span data-i18n="new">存檔</span>
                                        </button>
                                        <%--<img src="images/edit-g.png" width="30" />
                                        <a id="btn_add">新增</a>--%>
                                    </div>
                                </div>

                                <div class="card-search">
                                    <div class="position-relative d-flex">
                                        <asp:TextBox ID="SearchTitle" runat="server"  data-i18n="[placeholder]enterTitle" placeholder="請輸入標題" class="form-control form-control-sm w-100" TextMode="Search"></asp:TextBox>
                                        <asp:Button ID="btnSearch" runat="server" Text="查詢" OnClick="Search" class="btn btn-sm btn-outline-secondary" />
                                    </div>
                                </div>

                                <div class="table-index-h flex-fill">
                                    <table class="table table-index table-sticky">
                                        <thead>
                                            <tr>
 
                                                <th scope="col" data-i18n="form_code">表單代號</th>
                                                <th scope="col" data-i18n="form_name">表單名稱</th>
                                                <th scope="col" data-i18n="purchase_category">採購類別</th>
                                                <th scope="col" data-i18n="amount_limit">金額限制</th>
                                                <th scope="col" data-i18n="workflow_settings">流程設定</th>

                                            </tr>
                                        </thead>
                                        <tbody>
                                            <asp:Literal ID="Lit_ProcessCat" runat="server"></asp:Literal>
                                        </tbody>
                                    </table>
                                </div>

                                <%-- 頁碼 start --%>
                                <div class="pageBox">
                                    <div class="">
                                        <label for="" class="mb-0"  data-i18n="page">每頁顯示</label>
                                        <%--<div class="btn-group dropup">
                                    <button type="button" class="btn btn-outline-dark dropdown-toggle btn-sm" data-bs-toggle="dropdown" aria-expanded="false">
                                        100
                                    </button>
                                    <ul class="dropdown-menu">
                                        <li><a class="dropdown-item" href="#">10</a></li>
                                        <li><a class="dropdown-item" href="#">50</a></li>
                                        <li><a class="dropdown-item" href="#">1000</a></li>
                                    </ul>
                                </div>--%>
                                        <asp:DropDownList ID="DropDownPageSize" runat="server" AutoPostBack="True" OnSelectedIndexChanged="DropDownPageSize_SelectedIndexChanged">
                                            <asp:ListItem Text="10" Value="10" />
                                            <asp:ListItem Text="50" Value="50" />
                                            <asp:ListItem Text="100" Value="100" />
                                        </asp:DropDownList>

                                        <span class="align-middle" data-i18n="perpage">筆</span>
                                    </div>


                                    <nav aria-label="Page navigation example">
                                        <ul class="pagination pagination-sm mb-0">
                                            <asp:Literal ID="Lit_ProcessCatPage" runat="server"></asp:Literal>
                                        </ul>
                                        <%--<ul class="pagination justify-content-end">
                                    <li class="page-item disabled">
                                        <a class="page-link bg-transparent">
                                            <i class="fas fa-angle-double-left me-2"></i>Previous</a>
                                    </li>
                                    <li class="page-item"><a class="page-link bg-transparent" href="#">1</a></li>
                                    <li class="page-item"><a class="page-link bg-transparent" href="#">2</a></li>
                                    <li class="page-item"><a class="page-link bg-transparent" href="#">3</a></li>
                                    <li class="page-item">
                                        <a class="page-link bg-transparent" href="#">Next
                                            <i class="fas fa-angle-double-right ms-2"></i>
                                        </a>
                                    </li>
                                </ul>--%>
                                    </nav>

                                </div>
                                <%-- 頁碼 end --%>
                            </div>
                        </div>
                    </div>
                </div>

            </article>
            <%--<uc1:WUC_Footer runat="server" ID="WUC_Footer" />--%>
        </div>
    </form>
</body>
</html>

<uc1:WUC_BottomJs runat="server" ID="WUC_BottomJs" />

<script>

    //新增流程類別
    $('#btn_add').click(function () {
        //檢查權限
        let postData = { menu: "ProcessCat_List.aspx", action: 2 };
        $.ajax({
            type: "POST",
            url: "dashboard.aspx/CheckPermissions",
            data: JSON.stringify({ 'postData': postData }),
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (result) {
                if (result.d == "1")
                    window.location.href = "ProcessCat.aspx";
                else
                    alert("無權限！");
            },
            error: (function (e) {
                console.log(e);
            })
        });
    });

    //修改流程類別
    $('.btn_editCat').click(function () {
        let id = $(this).attr("id");
        //檢查權限
        let postData = { menu: "ProcessCat_List.aspx", action: 3 };
        $.ajax({
            type: "POST",
            url: "dashboard.aspx/CheckPermissions",
            data: JSON.stringify({ 'postData': postData }),
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (result) {
                if (result.d == "1")
                    window.location.href = "ProcessCat.aspx?id=" + id;
                else
                    alert("無權限！");
            },
            error: (function (e) {
                console.log(e);
            })
        });
    });

    //修改流程設定
    $('.btn_editSet').click(function () {
        let id = $(this).attr("id");
        //檢查權限
        let postData = { menu: "ProcessCat_List.aspx", action: 3 };
        $.ajax({
            type: "POST",
            url: "dashboard.aspx/CheckPermissions",
            data: JSON.stringify({ 'postData': postData }),
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (result) {
                if (result.d == "1")
                    window.location.href = "ProcessSetting.aspx?id=" + id;
                else
                    alert("無權限！");
            },
            error: (function (e) {
                console.log(e);
            })
        });
    });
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
                loadPath: 'locales/{{lng}}/ProcessCat_List.json'
            }
        }, function (err, t) {
            jqueryI18next.init(i18next, $);
            console.log("i18next current lang:", i18next.language); // ✅ Đặt ở đây
            updateContent(); // dịch toàn trang + cập nhật label
        });

    function updateContent() {
        $('[data-i18n]').localize();
        $('#btnSearch').val(i18next.t('Query'));  // áp dụng JSON giữ nguyên asp:Button
    }
</script>
<%--multi language--%>