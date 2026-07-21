<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Menu_List.aspx.cs" Inherits="Menu_List" %>

<%@ Register Src="~/WUC_Style.ascx" TagPrefix="uc1" TagName="WUC_Style" %>
<%@ Register Src="~/WUC_BottomJs.ascx" TagPrefix="uc1" TagName="WUC_BottomJs" %>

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
                                        <div class="">
                                            <button type="button" class="btn btn-sm btn-outline-secondary">
                                                <img src="images/add-b.png" width="20" /><span data-i18n="new">新增</span>
                                            </button>
                                        </div>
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
                                                <th scope="col" data-i18n="th-id">id</th>
                                                <th scope="col" data-i18n="th-parentnode">父節點</th>
                                                <th scope="col" data-i18n="th-Name">名稱</th>
                                                <th scope="col" data-i18n="th-Path">路徑</th>
                                                <th scope="col" data-i18n="th-Order">排序</th>
                                                <th scope="col" data-i18n="th-Enabled">啟用</th>
                                                <th scope="col" data-i18n="th-Group">群組</th>
                                                <th scope="col" data-i18n="th-Action">執行動作</th>
                                                <th scope="col" data-i18n="th-Icon">圖示</th>
                                                <th scope="col" data-i18n="th-Language">語系</th>
                                                <th scope="col" data-i18n="th-CreatedTime">建立時間</th>
                                                <th scope="col" data-i18n="th-ModifiedBy">修改者</th>
                                                <th scope="col" data-i18n="th-ModifiedTime">修改時間</th>
                                                <th scope="col" data-i18n="th-Delete">刪除</th>
                                            </tr>
                                        </thead>
                                        <tbody>
                                            <asp:Literal ID="Lit_Menu" runat="server"></asp:Literal>
                                        </tbody>
                                    </table>
                                </div>

                                <%-- 頁碼 start --%>
                                <div class="pageBox">
                                    <div class="">
                                        <label for="" class="mb-0" data-i18n="page">每頁顯示</label>
                                        <asp:DropDownList ID="DropDownPageSize" runat="server" AutoPostBack="True" OnSelectedIndexChanged="DropDownPageSize_SelectedIndexChanged">
                                            <asp:ListItem Text="10" Value="10" />
                                            <asp:ListItem Text="50" Value="50" />
                                            <asp:ListItem Text="100" Value="100" />
                                        </asp:DropDownList>

                                        <span class="align-middle" data-i18n="perpage">筆</span>
                                    </div>


                                    <nav aria-label="Page navigation example">
                                        <ul class="pagination pagination-sm mb-0">
                                            <asp:Literal ID="Lit_MenuPage" runat="server"></asp:Literal>
                                        </ul>
                                    </nav>

                                </div>
                                <%-- 頁碼 end --%>

                                <!-- Modal -->
                                <div class="modal fade" id="menuModal" tabindex="-1" aria-labelledby="ModalLabel" aria-hidden="true">
                                    <div class="modal-dialog modal-lg">
                                        <div class="modal-content">
                                            <div class="modal-header">
                                                <h1 class="modal-title fs-5" id="ModalLabel"> <span data-i18n="title_detail">新增目錄</span> </h1>
                                                <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close"></button>
                                            </div>
                                            <div class="modal-body">
                                                <h1 class="modal-title fs-5 modalContent"></h1>

                                                <input type="hidden" id="Id" name="Id" value="" class="form-control form-control-sm d-inline-block custom-w text-end" />

                                                <div class="my-3">
                                                    <label for=""><span data-i18n="menu_parentid">父節點</span>　：</label>
                                                    <input type="number" id="ParentId" name="ParentId" value="" class="form-control form-control-sm d-inline-block custom-w text-end" />
                                                </div>

                                                <div class="my-3">
                                                    <label for=""><span data-i18n="menu_name">名稱</span>　　：</label>
                                                    <input type="text" id="Name" name="Name" value="" class="form-control form-control-sm d-inline-block custom-w" />
                                                </div>

                                                <div class="my-3">
                                                    <label for=""> <span data-i18n="menu_path">路徑</span>　　：</label>
                                                    <input type="text" id="Path" name="Path" value="" class="form-control form-control-sm d-inline-block custom-w" />
                                                </div>

                                                <div class="my-3">
                                                    <label for=""><span data-i18n="menu_ord">排序</span>　　：</label>
                                                    <input type="number" id="Ord" name="Ord" value="" class="form-control form-control-sm d-inline-block custom-w text-end" />
                                                </div>

                                                <div class="form-check form-switch p-0 my-3">
                                                    <div class="d-inline-flex flex-row-reverse gap-1">
                                                        <input class="form-check-input ms-1" type="checkbox" role="switch" id="IsWork" name="IsWork" />
                                                        <label class="form-check-label" for="IsWork"><span data-i18n="menu_iswork">啟用</span>　　：</label>
                                                    </div>
                                                </div>

                                                <div class="my-3">
                                                    <label for=""><span data-i18n="menu_icon">圖示</span>　　：</label>
                                                    <input type="text" id="Icon" name="Group" value="" class="form-control form-control-sm d-inline-block custom-w" />
                                                </div>

                                                <div class="my-3">
                                                    <label for=""><span data-i18n="menu_group">群組</span>　　：</label>
                                                    <input type="text" id="Group" name="Group" value="" class="form-control form-control-sm d-inline-block custom-w" />
                                                </div>

                                                <div class="my-3">
                                                    <label for=""><span data-i18n="menu_action">執行動作</span>：</label>
                                                    <input type="text" id="Action" name="Action" value="" class="form-control form-control-sm d-inline-block custom-w" />
                                                </div>

                                                <div class="my-3">
                                                    <label for=""><span data-i18n="menu_lang">語系</span>　　：</label>
                                                    <input type="text" id="Lang" name="Lang" value="" class="form-control form-control-sm d-inline-block custom-w" />
                                                </div>

                                            </div>
                                            <div class="modal-footer">
                                                <button type="button" class="btn btn-secondary" data-bs-dismiss="modal" data-i18n="btn_cancel">取消</button>
                                                <button type="button" class="btn btn-primary" id="btn_save" data-i18n="btn_save">存檔</button>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                                <!-- Modal -->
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

    //新增
    $('#btn_add').click(function () {

        //檢查權限
        let postData = { menu: "Menu_List.aspx", action: 2 };
        $.ajax({
            type: "POST",
            url: "dashboard.aspx/CheckPermissions",
            data: JSON.stringify({ 'postData': postData }),
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (result) {
                if (result.d == "1")
                    AddMenu();
                else {
                    //alert("無權限！");
                    console.warn("權限不足:", result.d);
                }
            },
            error: (function (e) {
                console.log(e);
            })
        });

    });

    function AddMenu() {

        $('#menuModal').modal('show');

        $('#Id').val('');
        $('#ParentId').val('');
        $('#Name').val('');
        $('#Path').val('');
        $('#Ord').val('');
        $("#IsWork").prop("checked", false);
        $('#Group').val('');
        $('#Action').val('');
        $('#Icon').val('');
        $('#Lang').val('');
    }

    //修改
    $('.editMenu').on('click', function () {
        //檢查權限
        let postData = { menu: "Menu_List.aspx", action: 3 };
        let t = $(this);
        $.ajax({
            type: "POST",
            url: "dashboard.aspx/CheckPermissions",
            data: JSON.stringify({ 'postData': postData }),
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (result) {
                if (result.d == "1")
                    EditMenu(t);
                else
                    //alert("無權限！");
                    console.warn("權限不足:", result.d);

            },
            error: (function (e) {
                console.log(e);
            })
        });

    });

    function EditMenu(t) {

        let row = t.closest("tr");
        console.log(t);
        let id = row.find(`td:eq(0)`).text();
        let parentId = row.find(`td:eq(1)`).text();
        let name = row.find(`td:eq(2)`).text();
        let path = row.find(`td:eq(3)`).text();
        let ord = row.find(`td:eq(4)`).text();
        let isWork = row.find(`td:eq(5)`).text();
        let group = row.find(`td:eq(6)`).text();
        let action = row.find(`td:eq(7)`).text();
        let icon = row.find(`td:eq(8)`).text();
        let lang = row.find(`td:eq(9)`).text();

        $('#Id').val(id);
        $('#ParentId').val(parentId);
        $('#Name').val(name);
        $('#Path').val(path);
        $('#Ord').val(ord);
        if (isWork == 1)
            $("#IsWork").prop("checked", true);
        $('#Group').val(group);
        $('#Action').val(action);
        $('#Icon').val(icon);
        $('#Lang').val(lang);

        $('#ModalLabel').text('修改目錄');
        $('#menuModal').modal('show');
    }

    //存檔
    $('#btn_save').click(function () {
        let postData = {};

        let id = $('#Id').val();
        let parentId = $('#ParentId').val();
        let name = $('#Name').val();
        let path = $('#Path').val();
        let ord = $('#Ord').val();
        let isWork = '';
        let group = $('#Group').val();
        let action = $('#Action').val();
        let icon = $('#Icon').val();
        let lang = $('#Lang').val();

        if ($('#IsWork').is(":checked")) {
            isWork = 1;
        }
        else {
            isWork = 0;
        }

        postData['id'] = id;
        postData['parentId'] = parentId;
        postData['name'] = name;
        postData['path'] = path;
        postData['ord'] = ord;
        postData['isWork'] = isWork;
        postData['group'] = group;
        postData['action'] = action;
        postData['icon'] = icon;
        postData['lang'] = lang;

        if (name == '') {
            alert('請輸入名稱！');
            return;
        }

        //console.log(postData);

        $.ajax({
            type: "POST",
            url: "Menu_List.aspx/Save",
            data: JSON.stringify({ 'postData': postData }),
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (result) {
                if (result.d == "success") {
                    $('#sendModal').modal('hide');
                    alert("存檔成功");
                    location.reload();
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
    });

    //刪除表單
    $('.delete-form').click(function () {
        //檢查權限
        let postData = { menu: "Menu_List.aspx", action: 4 };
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
                //alert("無權限！");
                    console.warn("權限不足:", result.d);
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
                url: "Menu_List.aspx/DeleteForm",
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
                loadPath: 'locales/{{lng}}/Menu_List.json'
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