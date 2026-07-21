<%@ Page Language="C#" AutoEventWireup="true" CodeFile="LoginSetting.aspx.cs"
Inherits="LoginSetting" %> <%@ Register Src="~/WUC_Style.ascx" TagPrefix="uc1"
TagName="WUC_Style" %> <%@ Register Src="~/WUC_BottomJs.ascx" TagPrefix="uc1"
TagName="WUC_BottomJs" %>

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

    <style>
      .flex-head label {
        flex: 0 0 100px;
      }

      .flex-body label {
        flex: 0 0 70px;
      }
    </style>
  </head>
  <body>
    <form id="form1" runat="server">
      <div class="container-fluid h-100 d-flex flex-column p-0 custom-wrap">
        <article class="wrapper">
          <div class="wrap-right">
            <div class="card cards card-inner">
              <div class="card-body p-0">
                <div class="container-fluid">
                  <div class="row">
                    <div class="col-md-9 mb-2">
                      <div class="pt-2 d-flex custom-btn-group">
                        <div class="me-2">
                          <button
                            type="button"
                            id="btn_edit"
                            class="btn btn-sm btn-outline-secondary"
                          >
                            <img src="images/edit.png" width="20" /><span
                              data-i18n="revise"
                              >修改</span
                            >
                          </button>
                        </div>
                        <div class="me-2">
                          <button
                            type="button"
                            id="btn_save"
                            class="btn btn-sm btn-outline-secondary"
                            disabled
                          >
                            <img src="images/save.png" width="20" /><span
                              data-i18n="archive"
                              >存檔</span
                            >
                          </button>
                        </div>
                        <div class="me-2">
                          <button
                            type="button"
                            id="btn_browse"
                            onclick="location.href='LoginSetting_list.aspx'"
                            class="btn btn-sm btn-outline-secondary"
                          >
                            <img src="images/browse-b.png" width="20" /><span
                              data-i18n="browse"
                              >瀏覽</span
                            >
                          </button>
                        </div>
                        <div class="me-2">
                          <button
                            type="button"
                            id="btn_refresh"
                            class="btn btn-sm btn-outline-secondary"
                          >
                            <img src="images/sync.png" width="20" /><span
                              data-i18n="reorganize"
                              >重整</span
                            >
                          </button>
                        </div>
                      </div>
                    </div>
                  </div>
                  <div class="row">
                    <div class="col-md-6 mb-10 flex-head">
                      <label for="" data-i18n="platform_code">平台代號：</label>
                      <asp:TextBox
                        ID="platform_code"
                        runat="server"
                        CssClass="form-control form-control-sm d-inline-block"
                        disabled="disabled"
                      ></asp:TextBox>
                    </div>
                    <div class="col-md-6 mb-10 flex-head">
                      <label for="" data-i18n="platform_name">平台名稱：</label>
                      <asp:TextBox
                        ID="platform_name"
                        runat="server"
                        CssClass="form-control form-control-sm d-inline-block"
                        disabled="disabled"
                      ></asp:TextBox>
                    </div>
                  </div>
                  <div class="row">
                    <div class="col-md-6 mb-10 flex-head">
                      <label for="" data-i18n="platform_API001"
                        >Channel ID：</label
                      >
                      <asp:TextBox
                        ID="platform_API001"
                        runat="server"
                        CssClass="form-control form-control-sm d-inline-block"
                        disabled="disabled"
                      ></asp:TextBox>
                    </div>
                    <div class="col-md-6 mb-10 flex-head">
                      <label for="" data-i18n="platform_API002"
                        >Channel Secret：</label
                      >
                      <asp:TextBox
                        ID="platform_API002"
                        runat="server"
                        CssClass="form-control form-control-sm d-inline-block"
                        disabled="disabled"
                      ></asp:TextBox>
                    </div>

                    <%--
                    <div class="col-md-6 mb-2 flex-body">
                      <div class="form-check form-switch p-0">
                        <div class="d-inline-flex flex-row-reverse gap-1">
                          <asp:Literal
                            ID="Lit_IsWork"
                            runat="server"
                          ></asp:Literal>
                          <label
                            class="form-check-label"
                            for="IsWork"
                            data-i18n="enabled"
                            >啟用　：</label
                          >
                        </div>
                      </div>
                    </div>
                    --%>

                    <div class="col-md-6 mb-2 flex-body">
                      <div class="form-check form-switch p-0">
                        <div class="d-inline-flex flex-row-reverse gap-1">
                          <!-- Thay thế Literal bằng Input trực tiếp -->
                          <input class="form-check-input ms-1" type="checkbox"
                          role="switch" id="IsWork" name="IsWork" <%=
                          (IsWorkActive == 1) ? "checked" : "" %>
                          style="cursor:pointer" disabled />

                          <label
                            class="form-check-label"
                            for="IsWork"
                            data-i18n="enabled"
                            >啟用　：</label
                          >
                        </div>
                      </div>
                    </div>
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

<script>
  //修改
  $("#btn_edit").click(function () {
    $("#btn_save").removeAttr("disabled");
    $("#platform_name").removeAttr("disabled");
    $("#platform_API001").removeAttr("disabled");
    $("#platform_API002").removeAttr("disabled");

    // --- THÊM MỚI: Mở khóa nút Switch để người dùng gạt được ---
    $("#IsWork").removeAttr("disabled");
  });

  //存檔
  $("#btn_save").click(function () {
    let postData = {};
    postData["platform_code"] = $("#platform_code").val();
    postData["platform_name"] = $("#platform_name").val();
    postData["platform_API001"] = $("#platform_API001").val();
    postData["platform_API002"] = $("#platform_API002").val();

    // --- THÊM MỚI: Lấy trạng thái Switch ---
    // Nếu được check thì lấy "1", ngược lại lấy "0"
    // Key 'isWork' này phải trùng với tên bạn check trong file C# (postData.ContainsKey("isWork"))
    postData["isWork"] = $("#IsWork").is(":checked") ? "1" : "2";

    $.ajax({
      type: "POST",
      url: "LoginSetting.aspx/Save",
      data: JSON.stringify({ postData: postData }),
      contentType: "application/json; charset=utf-8",
      dataType: "json",
      success: function (result) {
        alert(result.d);
        if (result.d.includes("成功")) {
          window.location.href = "LoginSetting_list.aspx";
        }
      },
      error: function (e) {
        alert("失敗");
        console.log(e);
      },
    });
  });

  //重整
  $("#btn_refresh").click(function () {
    document.location.reload();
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
        loadPath: "/locales/{{lng}}/LoginSetting.json",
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
    //$('#PTY010').val(i18next.t('void'));  // áp dụng JSON giữ nguyên asp:Button
  }
</script>
<%--multi language--%>
