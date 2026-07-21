<%@ Page Language="C#" AutoEventWireup="true" CodeFile="TemplateFields_List.aspx.cs" Inherits="TemplateFields_List" %>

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

                                <div class="mb-2 card-btn text-end">
                                    <div class="">
                                        <button type="button" id="btn_add" class="btn btn-sm btn-outline-secondary">
                                            <img src="images/add-b.png" width="20" /><span data-i18n="new">新增</span>
                                        </button>
                                    </div>
                                </div>

                                <div class="card-search">
                                    <div class="position-relative d-flex">
                                        <asp:TextBox ID="SearchTitle" runat="server" data-i18n="[placeholder]enterTitle" placeholder="請輸入標題" class="form-control form-control-sm w-100" TextMode="Search"></asp:TextBox>
                                        <asp:Button ID="btnSearch" runat="server" Text="查詢" OnClick="Search" class="btn btn-sm btn-outline-secondary" />
                                    </div>
                                </div>

                                <div class="table-index-h flex-fill">
                                    <table class="table table-index table-sticky">
                                        <thead>
                                            <tr>
                                                
                                                <th scope="col" data-i18n="doc_type">單別</th>
                                                <th scope="col" data-i18n="table_name">資料表名稱</th>
                                                <th scope="col" data-i18n="created_time">建立時間</th>
                                                <th scope="col" data-i18n="modified_by">修改者</th>
                                                <th scope="col" data-i18n="modified_time">修改時間</th>

                                            </tr>
                                        </thead>
                                        <tbody>
                                            <asp:Literal ID="Lit_TemplateFields" runat="server"></asp:Literal>
                                        </tbody>
                                    </table>
                                </div>

                                <%-- 頁碼 start --%>
                                <div class="pageBox">
                                    <div class="">
                                        <label for="" class="mb-0"  data-i18n="page">每頁顯示</label>
                                        <asp:DropDownList ID="DropDownPageSize" runat="server" AutoPostBack="True" OnSelectedIndexChanged="DropDownPageSize_SelectedIndexChanged">
                                            <asp:ListItem Text="10" Value="10" />
                                            <asp:ListItem Text="50" Value="50" />
                                            <asp:ListItem Text="100" Value="100" />
                                        </asp:DropDownList>

                                        <span class="align-middle"  data-i18n="perpage">筆</span>
                                    </div>


                                    <nav aria-label="Page navigation example">
                                        <ul class="pagination pagination-sm mb-0">
                                            <asp:Literal ID="Lit_TemplateFieldsPage" runat="server"></asp:Literal>
                                        </ul>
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

    //新增表單
    $('#btn_add').click(function () {
        //檢查權限
        let postData = { menu: "TemplateFields_List.aspx", action: 2 };
        let t = $(this);
        $.ajax({
            type: "POST",
            url: "dashboard.aspx/CheckPermissions",
            data: JSON.stringify({ 'postData': postData }),
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (result) {
                if (result.d == "1")
                    window.location.href = "Forms.aspx";
                else
                    alert("無權限！");
            },
            error: (function (e) {
                console.log(e);
            })
        });
    });

    //修改自訂欄位
    $('.btn_edit').click(function () {
        let id = $(this).attr("id");
        //檢查權限
        let postData = { menu: "TemplateFields_List.aspx", action: 3 };
        $.ajax({
            type: "POST",
            url: "dashboard.aspx/CheckPermissions",
            data: JSON.stringify({ 'postData': postData }),
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (result) {
                if (result.d == "1")
                    window.location.href = "TemplateFields.aspx?id=" + id;
                else
                    alert("無權限！");
            },
            error: (function (e) {
                console.log(e);
            })
        });
    });

    //產生資料表
    $('.create-table').click(function () {
        //檢查權限
        let postData = { menu: "TemplateFields_List.aspx", action: 5 };
        let t = $(this);
        $.ajax({
            type: "POST",
            url: "dashboard.aspx/CheckPermissions",
            data: JSON.stringify({ 'postData': postData }),
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (result) {
                if (result.d == "1")
                    CreateTable(t);
                else
                    alert("無權限！");
            },
            error: (function (e) {
                console.log(e);
            })
        });
    });

    function CreateTable(t) {
        let id = t.attr("id");

        var dialog = confirm('確定產生資料表？');

        if (dialog) {

            var postData = { id: id };

            $.ajax({
                type: "POST",
                url: "TemplateFields_List.aspx/CreateTable",
                data: JSON.stringify({ 'postData': postData }),
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (result) {
                    if (result.d.includes("成功")) {
                        alert(result.d);
                        location.reload(true);
                    }
                    else if (result.d.includes("失敗")) {
                        alert(result.d);
                    }
                    else {
                        alert("失敗");
                        console.log(result.d);
                    }
                },
                error: (function (e) {
                    alert("失敗");
                    console.log(e);
                })
            });
        }
    }

    //更新資料表
    $('.alter-table').click(function () {
        //檢查權限
        let postData = { menu: "TemplateFields_List.aspx", action: 5 };
        console.log(postData);
        let t = $(this);
        $.ajax({
            type: "POST",
            url: "dashboard.aspx/CheckPermissions",
            data: JSON.stringify({ 'postData': postData }),
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (result) {
                if (result.d == "1")
                    AlterTable(t);
                else
                    alert("無權限！");
            },
            error: (function (e) {
                console.log(e);
            })
        });
    });

    function AlterTable(t) {

        let id = t.attr("id");
        var dialog = confirm('確定更新資料表？');

        if (dialog) {

            var postData = { id: id };

            $.ajax({
                type: "POST",
                url: "TemplateFields_List.aspx/AlterTable",
                data: JSON.stringify({ 'postData': postData }),
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (result) {
                    if (result.d.includes("成功")) {
                        alert(result.d);
                        location.reload(true);
                    }
                    else {
                        alert("失敗");
                        console.log(result.d);
                    }
                },
                error: (function (e) {
                    alert("失敗");
                    console.log(e);
                })
            });
        }
    }

    //刪除表單
    $('.delete-form').click(function () {
        //檢查權限
        let postData = { menu: "TemplateFields_List.aspx", action: 4 };
        console.log(postData);
        let t = $(this);
        $.ajax({
            type: "POST",
            url: "dashboard.aspx/CheckPermissions",
            data: JSON.stringify({ 'postData': postData }),
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (result) {
                if (result.d == "1")
                    DeleteForm(t);
                else
                    alert("無權限！");
            },
            error: (function (e) {
                console.log(e);
            })
        });
    });

    function DeleteForm(t) {

        let id = t.attr("id");
        var dialog = confirm('確定刪除表單？');

        if (dialog) {

            var postData = { id: id };

            $.ajax({
                type: "POST",
                url: "TemplateFields_List.aspx/DeleteForm",
                data: JSON.stringify({ 'postData': postData }),
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (result) {
                    if (result.d.includes("成功")) {
                        alert(result.d);
                        location.reload(true);
                    }
                    else {
                        alert("失敗");
                        console.log(result.d);
                    }
                },
                error: (function (e) {
                    alert("失敗");
                    console.log(e);
                })
            });
        }
    }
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
                loadPath: 'locales/{{lng}}/TemplateFields_List.json'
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