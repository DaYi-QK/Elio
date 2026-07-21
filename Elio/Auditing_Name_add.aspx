<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Auditing_Name_add.aspx.cs" Inherits="Auditing_Name_add" %>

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

                            <!-- 功能執行區 Start -->
                            <!-- 第一行 -->
                            <div class="row align-items-center mt-2">
                                <div class="col-auto d-flex align-items-center">
                                <label class="col-form-label mb-0 me-2 fw-normal nowrap">
                                    <i class="fa fa-asterisk text-danger"></i> 帳號：
                                </label>
                                <input type="text" id="account" class="form-control" style="width:200px;" />
                                </div>

                                <div class="col-auto d-flex align-items-center">
                                <label class="col-form-label mb-0 me-2 fw-normal nowrap">
                                    <i class="fa fa-asterisk text-danger"></i> 名稱：
                                </label>
                                <input type="text" id="name" class="form-control" style="width:200px;" />
                                </div>

                                <div class="col-auto d-flex align-items-center">
                                <label class="col-form-label mb-0 me-2 fw-normal nowrap">啟用：</label>
                                <label class="switch mb-0">
                                    <input type="checkbox" class="toggle-iswork" checked="checked" />
                                    <span class="slider round"></span>
                                </label>
                                </div>

                                <div class="col d-flex justify-content-end">
                                <button type="button" class="btn btn-blue me-2" onclick="location.href='Auditing_Name_list.aspx'">取消</button>
                                <button type="button" class="btn btn-red">存檔</button>
                                </div>
                            </div>

                            <!-- 第二行 -->
                            <div class="row align-items-center mt-2">
                                <div class="col-auto d-flex align-items-center">
                                <label class="col-form-label mb-0 me-2 fw-normal nowrap">
                                    <i class="fa fa-asterisk text-danger"></i> 部門：
                                </label>
                                <input type="text" id="ment" class="form-control" style="width:200px;" />
                                </div>
                            </div>


                            <!-- 第三行 -->
                            <div class="row align-items-center mt-2">
                                <div class="col-auto d-flex align-items-center">
                                <label class="col-form-label mb-0 me-2 fw-normal nowrap">
                                    <i class="fa fa-asterisk text-danger"></i> 群組：
                                </label>
                                <input type="text" id="group" class="form-control" style="width:200px;" />
                                </div>
                            </div>
                            <!-- 功能執行區 end -->


                            <!-- 權限面板 Start -->
                            <div class="perm-panel card border-0 rounded-0 mt-3">
                              <!-- 頂部：全選 & 全取消 -->
                              <div class="perm-head d-flex align-items-center gap-4">
                                <label class="form-check form-check-inline mb-0">
                                  <input class="form-check-input" type="radio" name="permMaster" id="permAll" />
                                  <span class="ms-1">全選</span>
                                </label>
                                <label class="form-check form-check-inline mb-0">
                                  <input class="form-check-input" type="radio" name="permMaster" id="permNone" />
                                  <span class="ms-1">全取消</span>
                                </label>
                              </div>

                              <!-- 勾選區域 Start -->
                              <div class="perm-body p-3">
                                <div class="row g-4">

                                  <!-- 左欄：群組管理 -->
                                  <div class="col-md-6">
                                    <div class="perm-block">
                                      <div class="perm-title">群組管理</div>
                                      <div class="perm-row">
                                        <label class="form-check form-check-inline">
                                          <input class="form-check-input actionCheck" type="checkbox" id="Search_group" />
                                          <span class="ms-1">瀏覽</span>
                                        </label>
                                        <label class="form-check form-check-inline">
                                          <input class="form-check-input actionCheck" type="checkbox" id="Add_group" />
                                          <span class="ms-1">新增</span>
                                        </label>
                                        <label class="form-check form-check-inline">
                                          <input class="form-check-input actionCheck" type="checkbox" id="Edit_group" />
                                          <span class="ms-1">編輯</span>
                                        </label>
                                        <label class="form-check form-check-inline">
                                          <input class="form-check-input actionCheck" type="checkbox" id="Del_group" />
                                          <span class="ms-1">刪除</span>
                                        </label>
                                      </div>
                                    </div>
                                  </div>

                                  <!-- 右欄：帳號管理 -->
                                  <div class="col-md-6">
                                    <div class="perm-block">
                                      <div class="perm-title">帳號管理</div>
                                      <div class="perm-row">
                                        <label class="form-check form-check-inline">
                                          <input class="form-check-input actionCheck" type="checkbox" id="Search_user" />
                                          <span class="ms-1">瀏覽</span>
                                        </label>
                                        <label class="form-check form-check-inline">
                                          <input class="form-check-input actionCheck" type="checkbox" id="Add_user" />
                                          <span class="ms-1">新增</span>
                                        </label>
                                        <label class="form-check form-check-inline">
                                          <input class="form-check-input actionCheck" type="checkbox" id="Edit_user" />
                                          <span class="ms-1">編輯</span>
                                        </label>
                                        <label class="form-check form-check-inline">
                                          <input class="form-check-input actionCheck" type="checkbox" id="Del_user" />
                                          <span class="ms-1">刪除</span>
                                        </label>
                                      </div>
                                    </div>
                                  </div>

                                  <!-- 左欄：部門管理 -->
                                  <div class="col-md-6">
                                    <div class="perm-block">
                                      <div class="perm-title">部門管理</div>
                                      <div class="perm-row">
                                        <label class="form-check form-check-inline">
                                          <input class="form-check-input actionCheck" type="checkbox" id="Search_ment" />
                                          <span class="ms-1">瀏覽</span>
                                        </label>
                                        <label class="form-check form-check-inline">
                                          <input class="form-check-input actionCheck" type="checkbox" id="Add_ment" />
                                          <span class="ms-1">新增</span>
                                        </label>
                                        <label class="form-check form-check-inline">
                                          <input class="form-check-input actionCheck" type="checkbox" id="Edit_ment" />
                                          <span class="ms-1">編輯</span>
                                        </label>
                                        <label class="form-check form-check-inline">
                                          <input class="form-check-input actionCheck" type="checkbox" id="Del_ment" />
                                          <span class="ms-1">刪除</span>
                                        </label>
                                      </div>
                                    </div>
                                  </div>

                                  <!-- 右欄：分類管理 -->
                                  <div class="col-md-6">
                                    <div class="perm-block">
                                      <div class="perm-title">分類管理</div>
                                      <div class="perm-row">
                                        <label class="form-check form-check-inline">
                                          <input class="form-check-input actionCheck" type="checkbox" id="Search_category" />
                                          <span class="ms-1">瀏覽</span>
                                        </label>
                                        <label class="form-check form-check-inline">
                                          <input class="form-check-input actionCheck" type="checkbox" id="Add_category" />
                                          <span class="ms-1">新增</span>
                                        </label>
                                        <label class="form-check form-check-inline">
                                          <input class="form-check-input actionCheck" type="checkbox" id="Edit_category" />
                                          <span class="ms-1">編輯</span>
                                        </label>
                                        <label class="form-check form-check-inline">
                                          <input class="form-check-input actionCheck" type="checkbox" id="Del_category" />
                                          <span class="ms-1">刪除</span>
                                        </label>
                                      </div>
                                    </div>
                                  </div>

                                  <!-- 左欄：文件管理 -->
                                  <div class="col-md-6">
                                    <div class="perm-block">
                                      <div class="perm-title">文件管理</div>
                                      <div class="perm-row">
                                        <label class="form-check form-check-inline">
                                          <input class="form-check-input actionCheck" type="checkbox" id="Search_doc" />
                                          <span class="ms-1">瀏覽</span>
                                        </label>
                                        <label class="form-check form-check-inline">
                                          <input class="form-check-input actionCheck" type="checkbox" id="Add_doc" />
                                          <span class="ms-1">新增</span>
                                        </label>
                                        <label class="form-check form-check-inline">
                                          <input class="form-check-input actionCheck" type="checkbox" id="Edit_doc" />
                                          <span class="ms-1">編輯</span>
                                        </label>
                                        <label class="form-check form-check-inline">
                                          <input class="form-check-input actionCheck" type="checkbox" id="Del_doc" />
                                          <span class="ms-1">刪除</span>
                                        </label>
                                      </div>
                                    </div>
                                  </div>
                                </div>
                              </div>
                              <!-- 勾選區域 End -->

                            </div>
                            <!-- 權限面板 End -->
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

<!-- 打勾框 全選/全取消 -->
<script>
    const allBox = document.getElementById('permAll');   // 「全選」勾選框
    const noneBox = document.getElementById('permNone');  // 「全取消」勾選框
    const items = () => document.querySelectorAll('.perm-body .actionCheck');

    function setAll(flag) { items().forEach(i => i.checked = flag); sync(); }

    function sync() {
        const list = [...items()];
        const total = list.length;
        const checked = list.filter(i => i.checked).length;

        // 狀態反映：全滿→全選=勾、非全滿→全選=不勾；全空→全取消=勾、非全空→全取消=不勾
        if (allBox) allBox.checked = (total > 0 && checked === total);
        if (noneBox) noneBox.checked = (checked === 0);
    }

    // 點「全選 / 全取消」→ 實際勾/清 & 同步兩顆的勾選狀態
    allBox?.addEventListener('change', e => { if (e.target.checked) setAll(true); else sync(); });
    noneBox?.addEventListener('change', e => { if (e.target.checked) setAll(false); else sync(); });

    // 任一個子項目被改變 → 同步兩顆狀態
    items().forEach(i => i.addEventListener('change', sync));

    document.addEventListener('DOMContentLoaded', sync);
</script>



<!-- 啟用狀態切換 -->
<script>
    document.addEventListener('change', function (e) {
        if (e.target.classList.contains('toggle-iswork')) {
            const isWork = e.target.checked ? 1 : 2;
        }
    });
</script>