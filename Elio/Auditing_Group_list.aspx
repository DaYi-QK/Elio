<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Auditing_Group_list.aspx.cs" Inherits="Auditing_Group_list" %>

<%@ Register Src="~/WUC_Style.ascx" TagPrefix="uc1" TagName="WUC_Style" %>
<%@ Register Src="~/WUC_BottomJs.ascx" TagPrefix="uc1" TagName="WUC_BottomJs" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title>奧林巴斯</title>
    <uc1:WUC_Style runat="server" ID="WUC_Style" />

    <!-- multi language -->
    <script src="https://unpkg.com/jquery@3.6.0/dist/jquery.min.js"></script>
    <script src="https://unpkg.com/i18next@21.6.14/i18next.min.js"></script>
    <script src="https://unpkg.com/jquery-i18next@1.2.1/dist/umd/jquery-i18next.min.js"></script>
    <script src="https://unpkg.com/i18next-http-backend@1.4.5/i18nextHttpBackend.min.js"></script>
    <!-- /multi language -->
</head>
<body>
<form id="form1" runat="server">
    <div class="container-fluid h-100 d-flex flex-column p-0">
        <article class="wrapper">
            <div class="wrap-right">
                <div class="card cards card-inner">
                    <div class="card-body p-0">
                        <div class="container-fluid h-100 d-flex flex-column p-0">

                            <!-- UI切換區 -->
                            <div class="col-md-auto mt-1">
                              <div class="glass-switch">
                                <a class="switch-item" href="Auditing_Group_list.aspx">群組管理</a>
                                <a class="switch-item" href="Auditing_Name_list.aspx">權限管理</a>
                              </div>
                            </div>

                            <!-- 功能執行區 -->
                            <div class="row my-3">
                                <!-- 搜尋框 -->
                                <div class="col-lg-3 col-md-8 col-sm-12">
                                    <div class="input-group">
                                        <input type="text" id="searchTxt" class="form-control" />
                                        <button type="button" id="searchBtn" class="btn btn-outline-secondary">
                                            <i class="fas fa-search"></i>
                                        </button>
                                    </div>
                                </div>
                                <!-- 新增按鈕 -->
                                <div class="col-lg-9 col-md-6 col-sm-12 text-end">
                                    <button type="button" class="btn btn-blue" id="Btn_All">刪除</button>
                                    <button type="button" class="btn btn-red" onclick="location.href='Auditing_Group_add.aspx'">新增</button>
                                </div>
                            </div>

                            <!-- 資料顯示區 表格區 -->
                            <div class="table-index-h flex-fill">
                                <table class="table table-index table-sticky">
                                    <!-- 表頭內容 -->
                                    <thead>
                                        <tr>
                                            <th scope="col"><input type="checkbox" id="chk_all" /></th>
                                            <th scope="col" data-i18n="enabled_status">啟用狀態</th>
                                            <th scope="col" data-i18n="group_name">群組名稱</th>
                                            <th scope="col" data-i18n="created_time">建立時間</th>
                                            <th scope="col" data-i18n="modified_by">修改者</th>
                                            <th scope="col" data-i18n="modified_time">修改時間</th>
                                        </tr>
                                    </thead>
                                    <!-- 表身資料 -->
                                    <tbody>
                                        <!-- <asp:Literal ID="Lit_PermGroup" runat="server"></asp:Literal> -->

                                        <!-- 假資料 Mockdata -->
                                        <tr>
                                        <td><input type="checkbox" class="row-check" /></td>
                                        <td>
                                            <label class="switch">
                                            <input type="checkbox" class="toggle-iswork" checked="checked" />
                                            <span class="slider round"></span>
                                            </label>
                                        </td>
                                        <td>稽核管理群組</td>
                                        <td>2024/08/01 10:30:00</td>
                                        <td>admin</td>
                                        <td>2024/08/15 14:12:09</td>
                                        </tr>
                                        <tr>
                                        <td><input type="checkbox" class="row-check" /></td>
                                        <td>
                                            <label class="switch">
                                            <input type="checkbox" class="toggle-iswork" />
                                            <span class="slider round"></span>
                                            </label>
                                        </td>
                                        <td>一般使用者群組</td>
                                        <td>2024/07/10 09:12:00</td>
                                        <td>mary</td>
                                        <td>2024/07/18 17:05:42</td>
                                        </tr>
                                    </tbody>
                                </table>
                            </div>

                            <!-- 頁碼 start -->
                            <div class="pageBox">
                                <div class="">
                                    <label class="mb-0" data-i18n="page">每頁顯示</label>
                                    <asp:DropDownList ID="DropDownPageSize" runat="server"
                                        AutoPostBack="True"
                                        OnSelectedIndexChanged="Search">
                                        <asp:ListItem Text="10" Value="10" />
                                        <asp:ListItem Text="50" Value="50" />
                                        <asp:ListItem Text="100" Value="100" />
                                    </asp:DropDownList>
                                    <span class="align-middle" data-i18n="perpage">筆</span>
                                </div>

                                <nav aria-label="Page navigation example">
                                    <ul class="pagination pagination-sm mb-0">
                                        <asp:Literal ID="Lit_PermGroupPage" runat="server"></asp:Literal>
                                    </ul>
                                </nav>
                            </div>
                            <!-- 頁碼 end -->

                        </div>
                    </div>
                </div>
            </div>
        </article>
    </div>
</form>
</body>
</html>

<uc1:WUC_BottomJs runat="server" ID="WUC_BottomJs" />

<!-- 權限管理 -->
<script>
    // 新增
    $('#btn_add').on('click', function () {
        var postData = { menu: "Auditing_Group_list.aspx", action: 2 }; // Add
        $.ajax({
            type: "POST",
            url: "dashboard.aspx/CheckPermissions",
            data: JSON.stringify({ postData: postData }),
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (result) {
                if (result.d == "1") {
                    // 依你要求，不引入其他檔名，導回本頁（若有新增頁面，自己換連結即可）
                    window.location.href = "Auditing_Group_list.aspx";
                } else {
                    alert("無權限！");
                }
            },
            error: function (e) { console.log(e); }
        });
    });

    // 修改
    $(document).on('click', '.btn_edit, .btn_editCat, .btn_editSet', function () {
        var id = $(this).attr("id");
        var postData = { menu: "Auditing_Group_list.aspx", action: 3 }; // Edit
        $.ajax({
            type: "POST",
            url: "dashboard.aspx/CheckPermissions",
            data: JSON.stringify({ postData: postData }),
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (result) {
                if (result.d == "1") {
                    window.location.href = "Auditing_Group_list.aspx?id=" + id;
                } else {
                    alert("無權限！");
                }
            },
            error: function (e) { console.log(e); }
        });
    });

    // 多語
    function getCookie(name) {
        var match = document.cookie.match(new RegExp('(^| )' + name + '=([^;]+)'));
        if (match) return match[2];
        return null;
    }

    var savedLang = getCookie("lang") || "en";

    i18next
        .use(i18nextHttpBackend)
        .init({
            lng: savedLang,
            debug: true,
            fallbackLng: 'en',
            backend: {
                loadPath: 'locales/{{lng}}/Auditing_Group_list.json'
            }
        }, function () {
            jqueryI18next.init(i18next, $);
            updateContent();
        });

    function updateContent() {
        $('[data-i18n]').localize();
        $('#btnSearch').val(i18next.t('Query'));
    }
</script>

<!-- UI網址切換區 -->
<script>
    document.addEventListener('DOMContentLoaded', function () {
        const links = document.querySelectorAll('.glass-switch .switch-item');
        links.forEach(a => a.classList.remove('is-active'));

        const cur = Array.from(links).find(a => {
            const to = a.getAttribute('href') || '';
            return location.pathname.toLowerCase().endsWith(to.toLowerCase());
        });

        if (cur) cur.classList.add('is-active');
    });
</script>


<!-- 搜尋功能 -->
<script>
    // 點擊 Enter 搜尋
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

<!-- 打勾框 全選/單選 -->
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

<!-- 啟用狀態切換 -->
<script>
    document.addEventListener('change', function (e) {
        if (e.target.classList.contains('toggle-iswork')) {
            const isWork = e.target.checked ? 1 : 2;
        }
    });
</script>