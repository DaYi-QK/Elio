<%@ Page Language="C#" AutoEventWireup="true"
CodeFile="Permissions_List.aspx.cs" Inherits="Permissions_List" %> <%@ Register
Src="~/WUC_Style.ascx" TagPrefix="uc1" TagName="WUC_Style" %> <%@ Register
Src="~/WUC_BottomJs.ascx" TagPrefix="uc1" TagName="WUC_BottomJs" %>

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
    <%--packed multi language--%> <%--css for toggle switch enable/disable
    account--%>
    <style>
      /* --- TOGGLE SWITCH & SORT ICON --- */
      .toggle-switch {
        position: relative;
        display: inline-block;
        width: 50px;
        height: 24px;
        vertical-align: middle;
      }
      .toggle-switch input {
        opacity: 0;
        width: 0;
        height: 0;
      }
      .slider {
        position: absolute;
        cursor: pointer;
        top: 0;
        left: 0;
        right: 0;
        bottom: 0;
        background-color: #ccc;
        border-radius: 24px;
      }
      .slider:before {
        position: absolute;
        content: "";
        height: 18px;
        width: 18px;
        left: 3px;
        bottom: 3px;
        background-color: white;
        border-radius: 50%;
      }
      /* tắt transition lúc đầu để khỏi nháy */
      .slider,
      .slider:before {
        transition: none !important;
      }
      /* khi trang load xong mới bật transition */
      .page-loaded .slider,
      .page-loaded .slider:before {
        transition: transform 0.4s, background-color 0.4s !important;
      }
      input:checked + .slider {
        background-color: #4caf50;
      }
      input:checked + .slider:before {
        transform: translateX(26px);
      }
    </style>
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
                  <%--
                  <div class="btngroup">
                    <a class="custom-btn" href="index.aspx" role="button"
                      >首頁</a
                    >
                    <a class="custom-btn btn-1" href="#" role="button"
                      >雜項請購單
                      <div class="btn del-item-btn">
                        <i class="fas fa-times"></i>
                      </div>
                    </a>
                    <a class="custom-btn btn-1" href="#" role="button"
                      >國內出差請款
                      <div class="btn del-item-btn">
                        <i class="fas fa-times"></i>
                      </div>
                    </a>
                    <a class="custom-btn btn-1" href="#" role="button"
                      >ERP權限申請表
                      <div class="btn del-item-btn">
                        <i class="fas fa-times"></i>
                      </div>
                    </a>
                    <a class="custom-btn btn-1" href="#" role="button"
                      >海外出差費用簽呈
                      <div class="btn del-item-btn">
                        <i class="fas fa-times"></i>
                      </div>
                    </a>
                  </div>
                  --%>

                  <div class="mb-2 card-btn text-end">
                    <div class="">
                      <%--<img src="images/edit-g.png" width="30" />
                      <a href="PermGroup.aspx">新增群組</a>--%>
                      <button
                        type="button"
                        id="btn_add"
                        class="btn btn-sm btn-outline-secondary"
                      >
                        <img src="images/add-b.png" width="20" /> <span idd="add" data-i18n="add">新增</span>
                      </button>
                    </div>
                  </div>

                  <div class="card-search">
                    <div class="position-relative d-flex">
                      <asp:TextBox
                        ID="SearchTitle"
                        runat="server"
                        data-i18n="[placeholder]enterTitle"
                        placeholder="請輸入標題"
                        class="form-control form-control-sm w-100"
                        TextMode="Search"
                      ></asp:TextBox>
                      <asp:Button
                        ID="btnSearch"
                        runat="server"
                        Text="查詢"
                        OnClick="Search"
                        class="btn btn-sm btn-outline-secondary"
                      />
                    </div>
                  </div>

                  <div class="table-index-h flex-fill">
                    <table class="table table-index table-sticky">
                      <thead>
                        <tr>
                          <th scope="col" data-i18n="isvalid"></th>
                          <th scope="col" data-i18n="account">帳號</th>
                          <th scope="col" data-i18n="name">名稱</th>
                          <th scope="col" data-i18n="created_time">建立時間</th>
                          <th scope="col" data-i18n="modified_by">修改者</th>
                          <th scope="col" data-i18n="modified_time">
                            修改時間
                          </th>
                        </tr>
                      </thead>
                      <tbody>
                        <asp:Literal
                          ID="Lit_Permissions"
                          runat="server"
                        ></asp:Literal>
                      </tbody>
                    </table>
                  </div>

                  <%-- 頁碼 start --%>
                  <div class="pageBox">
                    <div class="">
                      <label for="" class="mb-0" data-i18n="page"
                        >每頁顯示</label
                      >
                      <%--
                      <div class="btn-group dropup">
                        <button
                          type="button"
                          class="btn btn-outline-dark dropdown-toggle btn-sm"
                          data-bs-toggle="dropdown"
                          aria-expanded="false"
                        >
                          100
                        </button>
                        <ul class="dropdown-menu">
                          <li><a class="dropdown-item" href="#">10</a></li>
                          <li><a class="dropdown-item" href="#">50</a></li>
                          <li><a class="dropdown-item" href="#">1000</a></li>
                        </ul>
                      </div>
                      --%>
                      <asp:DropDownList
                        ID="DropDownPageSize"
                        runat="server"
                        AutoPostBack="True"
                        OnSelectedIndexChanged="DropDownPageSize_SelectedIndexChanged"
                      >
                        <asp:ListItem Text="10" Value="10" />
                        <asp:ListItem Text="50" Value="50" />
                        <asp:ListItem Text="100" Value="100" />
                      </asp:DropDownList>

                      <span class="align-middle" data-i18n="perpage">筆</span>
                    </div>

                    <nav aria-label="Page navigation example">
                      <ul class="pagination pagination-sm mb-0">
                        <asp:Literal
                          ID="Lit_PermissionsPage"
                          runat="server"
                        ></asp:Literal>
                      </ul>
                      <%--
                      <ul class="pagination justify-content-end">
                        <li class="page-item disabled">
                          <a class="page-link bg-transparent">
                            <i class="fas fa-angle-double-left me-2"></i
                            >Previous</a
                          >
                        </li>
                        <li class="page-item">
                          <a class="page-link bg-transparent" href="#">1</a>
                        </li>
                        <li class="page-item">
                          <a class="page-link bg-transparent" href="#">2</a>
                        </li>
                        <li class="page-item">
                          <a class="page-link bg-transparent" href="#">3</a>
                        </li>
                        <li class="page-item">
                          <a class="page-link bg-transparent" href="#"
                            >Next
                            <i class="fas fa-angle-double-right ms-2"></i>
                          </a>
                        </li>
                      </ul>
                      --%>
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

<%--kiểm tra quyền--%>
<script>
  //新增群組
  $("#btn_add").click(function () {
    //檢查權限
    let postData = { menu: "Permissions_List.aspx", action: 2 };
    let t = $(this);
    $.ajax({
      type: "POST",
      url: "dashboard.aspx/CheckPermissions",
      data: JSON.stringify({ postData: postData }),
      contentType: "application/json; charset=utf-8",
      dataType: "json",
      success: function (result) {
        if (result.d == "1") window.location.href = "Permission_check.aspx";
        else alert("無權限！");
      },
      error: function (e) {
        console.log(e);
      },
    });
  });

  //修改帳號
  $(".btn_edit").click(function () {
    let id = $(this).attr("id");
    //檢查權限
    let postData = { menu: "Permissions_List.aspx", action: 3 };
    $.ajax({
      type: "POST",
      url: "dashboard.aspx/CheckPermissions",
      data: JSON.stringify({ postData: postData }),
      contentType: "application/json; charset=utf-8",
      dataType: "json",
      success: function (result) {
        //if (result.d == "1") window.location.href = "Permissions.aspx?id=" + id;
        if (result.d == "1") window.location.href = "Permission_check.aspx?id=" + id;
        else alert("無權限！");
      },
      error: function (e) {
        console.log(e);
      },
    });
  });
</script>

<%--multi language--%>
<script>
  function getCookie(name) {
    var match = document.cookie.match(new RegExp("(^| )" + name + "=([^;]+)"));
    if (match) return match[2];
    return null;
  }

  var savedLang = getCookie("lang") || "en"; // default: en

  i18next.use(i18nextHttpBackend).init(
    {
      lng: savedLang,
      debug: true,
      fallbackLng: "en",
      backend: {
        loadPath: "locales/{{lng}}/Permissions_List.json",
      },
    },
    function (err, t) {
      jqueryI18next.init(i18next, $);
      console.log("i18next current lang:", i18next.language); // ✅ Đặt ở đây
      updateContent(); // dịch toàn trang + cập nhật label
    }
  );

  function updateContent() {
    $("[data-i18n]").localize();
    $("#btnSearch").val(i18next.t("Query")); // áp dụng JSON giữ nguyên asp:Button
  }
</script>
<%--multi language--%>

<script>
  // Gọi hàm check quyền
  // Gọi dashboard.aspx/CheckPermissions
  function checkPerm(menu, action) {
    return $.ajax({
      type: "POST",
      url: "dashboard.aspx/CheckPermissions",
      data: JSON.stringify({ postData: { menu: menu, action: action } }),
      contentType: "application/json; charset=utf-8",
      dataType: "json",
    }).then(
      function (res) {
        return res && res.d === "1";
      },
      function () {
        return false;
      }
    );
  }

  $(function () {
    // Bật transition sau khi load để tránh nháy
    $("body").addClass("page-loaded");

    // Event delegation -> event occur inside table -> its keep single change on .status-toggle (show status directly)
    $(".table tbody").on("change", ".status-toggle", function () {
      const $cb = $(this);
      const id = $cb.data("id"); // Lấy id hiện tại của dòng > ở đây là data-id='USR001'
      const desiredChecked = $cb.is(":checked"); // Lấy trạng thái mới của toggle
      const desiredVal = desiredChecked ? "T" : "F"; // map thành 1:0 để gửi về server
      const prev = $cb.data("valid") === "T" ? true : false; // fallback > Lấy trang thái toggle hiện tại để trả lại khi cập nhật fail

      // khóa checkbox để tránh spam // double click
      $cb.prop("disabled", true); // khóa lại dòng data

      // Kiểm quyền Edit (action=3)
      checkPerm("Permissions_List.aspx", 3)
        .then(function (allowed) {
          if (!allowed) {
            // revert
            $cb.prop("checked", !desiredChecked);
            alert("無權限！");
            // reject để nhảy xuống fail - ngắt
            return $.Deferred().reject("no-permission");
          }

          // Có quyền -> gọi WebMethod cập nhật DB
          return $.ajax({
            type: "POST",
            url: "Permissions_List.aspx/UpdateAccountStatus", // <== đổi nếu khác
            data: JSON.stringify({ usr001: String(id), usr351: desiredVal }), // <== tham số WebMethod
            contentType: "application/json; charset=utf-8",
            dataType: "json",
          });
        })
        .then(function (resp) {
          // nếu bị reject do no-permission sẽ không vào đây
          // WebForms WebMethod thường trả về { d: "Success" | "Lỗi..." }
          if (!resp || resp.d !== "Success") {
            // thất bại -> revert
            $cb.prop("checked", prev); // Trả về giá trị 1: F; 0: T depend on old value
            alert(
              "Update Fail! " + (resp && resp.d ? "Reason: " + resp.d : "")
            );
            return;
          }

          // Thành công -> cập nhật data-valid để đồng bộ trạng thái mới
          // cập nhật giá trị mới
          $cb.data("valid", desiredVal);
          $cb.attr("aria-checked", desiredChecked ? "true" : "false");

          // Thông báo i18n (nếu có)
          var msg =
            window.i18next && i18next.t
              ? i18next.t("Update Success") || "Update Success!"
              : "Update Success!";
          alert(msg);
        })
        .fail(function (err) {
          if (err !== "no-permission") {
            // lỗi mạng/server -> revert
            $cb.prop("checked", prev); // Trả về giá trị 1: F; 0: T depend on old value
            alert("Fail to connect to server.");
          }
        })
        .always(function () {
          $cb.prop("disabled", false); // mở khóa lại dòng data
        });
    });
  });
</script>
