<%@ Page Language="C#" AutoEventWireup="true" CodeFile="MeetingSet_list.aspx.cs" Inherits="MeetingSet_list" %>

<%@ Register Src="~/WUC_Style.ascx" TagPrefix="uc1" TagName="WUC_Style" %>
<%@ Register Src="~/WUC_BottomJs.ascx" TagPrefix="uc1" TagName="WUC_BottomJs" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
  <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
  <title>奧林巴斯 - 會議室設定列表</title>
  <uc1:WUC_Style runat="server" ID="WUC_Style" />

  <!-- multi language-->
  <script src="https://unpkg.com/jquery@3.6.0/dist/jquery.min.js"></script>
  <script src="https://unpkg.com/i18next@21.6.14/i18next.min.js"></script>
  <script src="https://unpkg.com/jquery-i18next@1.2.1/dist/umd/jquery-i18next.min.js"></script>
  <script src="https://unpkg.com/i18next-http-backend@1.4.5/i18nextHttpBackend.min.js"></script>
  <!-- /multi language -->

    <%--button--%>
<style>
    /*.btn-blue{background-color:blue;color:white;}
    .btn-blue:hover{background-color:blue;color:white;}
    .btn-red{background-color:red;color:white;}
    .btn-red:hover{background-color:red;color:white;}*/

        .btn-blue, .btn-red{ display:inline-flex; align-items:center; justify-content:center; padding:.45rem 1rem; font-weight:700; border-radius:.375rem; border:1px solid transparent; color:#000; }
.btn-blue{ background: rgba(13,110,253,.5); border-color: rgba(13,110,253,.7); }
.btn-red{  background: rgba(220,53,69,.5); border-color: rgba(220,53,69,.7); }
.btn-blue:hover{ background: rgba(13,110,253,.7); }
.btn-red:hover{  background: rgba(220,53,69,.7); }

  </style>

    <%--switch--%>
<style>
    /* 列表用小開關 */
    .switch { position: relative; display: inline-block; width: 36px; height: 20px; vertical-align: middle; }
    .switch input { opacity: 0; width: 0; height: 0; }
    .slider { position: absolute; cursor: pointer; inset: 0; background: #dc3545; transition: .2s; border-radius: 20px; }
    .slider:before { content:""; position:absolute; width:16px; height:16px; left:2px; top:2px; background:#fff; border-radius:50%; transition:.2s; }
    input:checked + .slider { background:#198754; }
    input:checked + .slider:before { transform: translateX(16px); }
  </style>

    <%--height table and pagination--%>
<style>
    html, body { height: 100%; }
form,
.wrapper,
.wrap-right,
.card.cards.card-inner,
.card.card-inner,
.card-body,
.container-fluid { height: 100%; }

/* Bọc TABLE + FOOTER thành 1 khối grid để table cuộn, footer cố định */
.tableFootGrid{
  display: grid;
  grid-template-rows: 1fr auto;  /* 1fr: vùng cuộn, auto: footer */
  height: 100%;
  min-height: 0;                 /* rất quan trọng để 1fr co/giãn đúng */
}

/* Vùng cuộn cho bảng */
.table-wrapper{
  overflow-y: auto;
  min-height: 0;
  max-height: none;
  position: relative;
  background: #F2EEEC;          /* cho đồng bộ với trang trên */
}

/* Thead sticky giống NotifySettings */
.table-sticky thead th{
  position: sticky;
  top: 0;
  z-index: 10;
  background: #F2EEEC;
  background-clip: padding-box;
  border-bottom: 0;
}
.table-sticky thead th::after{
  content: "";
  position: absolute;
  left: 0; right: 0; bottom: 0;
  height: 2px;
  background: #ddd;
  pointer-events: none;
}

/* Footer trong khối grid: bỏ sticky, để auto-row giữ ở đáy */
.pageBox{
  position: static;           /* bỏ position: sticky cũ */
  padding: .5rem .75rem;
  z-index: 10;
  background: #F2EEEC;
  border-top: 1px solid #ddd;
}

/* (tuỳ chọn) gọn nút trang */
.pageBox .pagination .page-link{ padding: .25rem .5rem; }

.table-index-h{
  min-height: 0 !important;
  max-height: none !important;
  overflow: visible !important;
  border-top: none !important;
  margin-top: 0 !important;
  padding-top: 0 !important;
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
            <div class="container-fluid h-100 d-flex flex-column p-0">

              <!-- 功能執行區 -->
              <div class="row my-3">
                <!-- 第一行：下拉 + 搜尋 + 功能鈕 -->
                <div class="col-12 d-flex flex-wrap align-items-center mb-2">
                  <!-- 全部下拉框 -->

                    <div class="me-2">
                        <asp:DropDownList ID="ddlStatus" runat="server"
                            AutoPostBack="true" OnSelectedIndexChanged="FilterChanged" CssClass="form-select">
                            <asp:ListItem Text="全部狀態" Value="" data-i18n="all"></asp:ListItem>
                            <asp:ListItem Text="啟用" Value="1" data-i18n="publish"></asp:ListItem>
                            <asp:ListItem Text="停用" Value="0" data-i18n="unpublish"></asp:ListItem>
                        </asp:DropDownList>
                    </div>

                  <!-- 搜尋框 -->
                  <div class="input-group me-2" style="max-width: 300px;">
                    <%--<input type="text" id="searchTxt" class="form-control" placeholder="搜尋會議室" />--%>
                      <asp:TextBox ID="searchTxt" runat="server" ClientIDMode="Static"
                                 CssClass="form-control" placeholder="搜尋會議室" data-i18n="[Placeholder]keyword"/>
                    <button type="button" id="searchBtn" class="btn btn-outline-secondary btn-icon"  runat="server" clientidmode="Static" onserverclick="Search">
                      <i class="fa fa-search"></i>
                    </button>

                  </div>

                  <!-- 功能按鈕 -->
                  <div class="ms-auto">
                    <%--<button type="button" class="btn btn-red me-2" id="Btn_All">刪除</button>--%>
                      <asp:Button ID="btnDelete" runat="server" ClientIDMode="Static"
                                CssClass="btn btn-red me-2" Text="刪除"
                                OnClick="DeleteSelected" UseSubmitBehavior="false" />
                    <button type="button" class="btn btn-blue" id="btn_add" data-i18n="new">新增</button>
                  </div>
                </div>
              </div>

              <!-- 資料顯示區 表格區 -->
              <div class="tableFootGrid flex-fill">
                  <div class="table-wrapper">
                    <table class="table table-index table-sticky">
                        <thead>
                            <tr>
                                <th scope="col">
                                    <input type="checkbox" id="chk_all" /></th>
                                <th scope="col" data-i18n="iswork">啟用狀態</th>
                                <th scope="col" data-i18n="room">會議室名稱</th>
                                <th scope="col" data-i18n="avaible">每周</th>
                                <th scope="col" data-i18n="time">開放時間</th>
                                <th scope="col" data-i18n="capacity">可容納人數</th>
                                <th scope="col" data-i18n="updateby">修改人</th>
                                <th scope="col" data-i18n="updateat">修改時間</th>
                            </tr>
                        </thead>
                        <tbody>
                            <asp:Repeater ID="rptMeetingSet" runat="server">
                                <ItemTemplate>
                                    <tr>
                                        <td>
                                            <input type="checkbox" class="row-check" name="row-check"
                                                value='<%# Eval("SetRoom_ID") %>' />
                                        </td>
                                        <%--<td><%# Eval("SetRoom_Enable") %></td>--%>
                                        <td>
                                            <label class="switch">
                                                <input type="checkbox" runat="server"
                                                    checked='<%# Convert.ToBoolean(Eval("SetRoom_Enable")) %>'
                                                    data-setroom-id='<%# Eval("SetRoom_ID") %>'
                                                    onchange="updateStatus(this)" class="status-toggle"/>
                                                <span class="slider"></span>
                                            </label>
                                        </td>
                                        <td>
                                            <a class="btn_edit" style="color: blue" id='<%# Eval("SetRoom_ID") %>'>
                                                <%# Eval("SetRoom_Name") %>
                                            </a>
                                        </td>
                                        <%--<td><%# Eval("SetRoom_Days") %></td>--%>
                                        <td><%# Eval("SetRoom_DaysText") %></td>

                                        <td>
                                            <%# " " + Eval("StartHHmm") + "~" + Eval("EndHHmm") %>
                                        </td>
                                        <td><%# Eval("SetRoom_Capacity") %>人</td>
                                        <td>
                                            <%# Eval("CreateByName")%>                                            
                                            (<%# Eval("SetRoom_CreateBy")%>)
                                        </td>
                                        <td>
                                            <%# Eval("SetRoom_CreateAt")%>
                                        </td>
                                    </tr>
                                </ItemTemplate>
                            </asp:Repeater>
                        </tbody>
                    </table>
                  </div>

                  <!-- 頁碼 start -->
                  <div class="pageBox">
                      <div class="">
                          <label class="mb-0" data-i18n="page">每頁顯示</label>
                          <asp:DropDownList ID="DropDownPageSize" runat="server" AutoPostBack="True" OnSelectedIndexChanged="Search">
                              <asp:ListItem Text="10" Value="10" />
                              <asp:ListItem Text="20" Value="20" />
                              <asp:ListItem Text="50" Value="50" />
                          </asp:DropDownList>
                          <span class="align-middle"  data-i18n="perpage">筆</span>
                      </div>

                      <nav aria-label="Page navigation example">
                          <ul class="pagination pagination-sm mb-0">
                              <asp:Literal ID="Lit_MeetingSetPage" runat="server"></asp:Literal>
                          </ul>
                      </nav>
                  </div>
                  <!-- 頁碼 end -->


              </div>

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

<!-- 搜尋功能 | txtSearch -->
<script>
  $(function () {
    $("#searchTxt").on("keypress", function (e) {
      var key = window.event ? e.keyCode : e.which;
      if (key == 13) { $("#searchBtn").click(); return false; }
    });
  });
</script>

<!-- 打勾框 全選/單選 | Checkall -->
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


<%-- change language --%>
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
                loadPath: 'locales/{{lng}}/MeetingSet_list.json'
            }
        }, function (err, t) {
            jqueryI18next.init(i18next, $);
            console.log("i18next current lang:", i18next.language); // ✅ Đặt ở đây
            updateContent(); // dịch toàn trang + cập nhật label
        });

    function updateContent() {
        $('[data-i18n]').localize();
        $('#btnDelete').val(i18next.t('delete'));  // áp dụng JSON giữ nguyên asp:Button
    }
</script>


<!-- Helpers: permission + checkbox tools -->
<script>
    // Gọi dashboard.aspx/CheckPermissions
    function checkPerm(menu, action) {
        return $.ajax({
            type: "POST",
            url: "dashboard.aspx/CheckPermissions",
            data: JSON.stringify({ 'postData': { menu: menu, action: action } }),
            contentType: "application/json; charset=utf-8",
            dataType: "json"
        }).then(function (res) {
            return res && res.d === "1";
        }, function () { return false; });
    }

    // Xác nhận xóa (được gắn vào OnClientClick của btnDeleteSelected)
    function getSelectedIds() {
        return Array.from(document.querySelectorAll('tbody input[name="row-check"]:checked'))
            .map(el => el.value);
    }
    function confirmDeleteSelected() {
        const ids = getSelectedIds();
        //if (ids.length === 0) { alert('請先選擇要刪除的項目'); return false; }
        //return confirm('確定要刪除選擇的項目嗎？');
        if (ids.length === 0) { alert(i18next.t("select_row")); return false; }
        return confirm(i18next.t("alert_sure"));
    }
</script>

<%-- Check permission --%>
<!-- Main UI logic (status toggle with permission, add/edit) -->
<script>
    $(function () {
        // Bật transition sau khi load để tránh nháy
        $('body').addClass('page-loaded');

        // ===== 1) Sửa trạng thái: CHỈ chạy nếu có quyền Edit (action=3) =====
        // YÊU CẦU: checkbox trong từng dòng phải có class "status-toggle" và data-id (số ID/Key)
        $('.table tbody').on('change', '.status-toggle', function () {
            const $cb = $(this);
            const id = $cb.data('setroom-id');
            const desired = $cb.is(':checked'); // boolean
            $cb.prop('disabled', true);

            checkPerm("MeetingSet_list.aspx", 3).then(function (allowed) {
                if (!allowed) {
                    // revert
                    $cb.prop('checked', !desired);
                    //alert("無權限！");
                    alert(i18next.t("alert_notallow"));
                    return $.Deferred().reject("no-permission");
                }
                // Có quyền -> gọi API
                return $.ajax({
                    type: "POST",
                    url: "MeetingSet_list.aspx/UpdatePublishStatus",
                    data: JSON.stringify({ setroomid: id, isPublished: desired ? 1 : 0 }),
                    contentType: "application/json; charset=utf-8",
                    dataType: "json"
                });
            }).then(function (resp) {
                if (!resp) return; // bị reject vì no-permission
                if (resp.d !== "Success") {
                    // thất bại -> revert
                    $cb.prop('checked', !desired);
                    //alert("Update Fail! Reason: " + resp.d);
                    alert(i18next.t("alert_fail") + resp.d);

                } else {
                    // ✅ Alert thành công
                    var msg = (window.i18next && i18next.t) ? (i18next.t('update_success') || 'Update success!') : 'Update success!';
                    alert(msg);
                }
            }).fail(function (err) {
                if (err !== "no-permission") {
                    // lỗi mạng/server -> revert
                    $cb.prop('checked', !desired);
                    //alert("Fail to connect to server.");
                    alert(i18next.t("alert_failconnect"));

                }
            }).always(function () {
                $cb.prop('disabled', false);
            });
        });


        // ===== 3) Add / Edit có kiểm quyền =====
        // Add
        $('#btn_add').on('click', function (e) {
            e.preventDefault();
            checkPerm("MeetingSet_list.aspx", 2).then(function (allowed) {
                if (allowed) window.location.href = "MeetingSet_detail.aspx";
                else alert(i18next.t("alert_notallow"));
            });
        });

        // Edit: 
        $(document).on('click', '.btn_edit', function () {
            const id = $(this).attr("id") || $(this).data("id");
            if (!id) return;
            checkPerm("MeetingSet_list.aspx", 3).then(function (allowed) {
                if (allowed) window.location.href = "MeetingSet_detail.aspx?id=" + encodeURIComponent(id);
                else alert(i18next.t("alert_notallow"));
            });
        });
    });
</script>