<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Permissions.aspx.cs"
Inherits="Permissions" %> <%@ Register Src="~/WUC_Style.ascx" TagPrefix="uc1"
TagName="WUC_Style" %> <%@ Register Src="~/WUC_BottomJs.ascx" TagPrefix="uc1"
TagName="WUC_BottomJs" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
  <head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title>奧林巴斯</title>
    <uc1:WUC_Style runat="server" ID="WUC_Style1" />

    <%--packed multi language--%>
    <script src="https://unpkg.com/jquery@3.6.0/dist/jquery.min.js"></script>
    <script src="https://unpkg.com/i18next@21.6.14/i18next.min.js"></script>
    <script src="https://unpkg.com/jquery-i18next@1.2.1/dist/umd/jquery-i18next.min.js"></script>
    <script src="https://unpkg.com/i18next-http-backend@1.4.5/i18nextHttpBackend.min.js"></script>
    <%--packed multi language--%>
  </head>
  <body>
    <form id="form1" runat="server">
      <asp:ScriptManager runat="server" ID="sm" />

      <div class="container-fluid h-100 d-flex flex-column p-0 custom-wrap">
        <%--<uc1:WUC_Header runat="server" ID="WUC_Header" />--%>

        <article class="wrapper">
          <%--<uc1:WUC_LeftMenu runat="server" ID="WUC_LeftMenu" />--%>

          <div class="wrap-right">
            <div class="card cards card-inner">
              <div class="card-body p-0">
                <div class="container-fluid">
                  <div class="row align-items-center">
                    <div class="col-md-9 mb-2">
                      <div
                        class="pt-2 d-flex custom-btn-group align-items-center flex-wrap"
                      >
                        <div class="me-2">
                          <button
                            type="button"
                            id="btn_browse"
                            onclick="location.href='/Permissions_List.aspx'"
                            class="btn btn-outline-secondary"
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
                            id="btn_check"
                            class="btn btn-outline-secondary"
                          >
                            <img src="images/check.png" width="20" /><span
                              data-i18n="select_all"
                              >全選</span
                            >
                          </button>
                        </div>
                        <div class="me-2">
                          <button
                            type="button"
                            id="btn_uncheck"
                            class="btn btn-outline-secondary"
                          >
                            <img src="images/uncheck.png" width="20" /><span
                              data-i18n="cancel_all"
                              >全取消</span
                            >
                          </button>
                        </div>

                        <div class="me-2">
                          <button
                            type="button"
                            id="btn_save"
                            class="btn btn-outline-secondary"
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
                            id="btn_refresh"
                            class="btn btn-outline-secondary"
                          >
                            <img src="images/sync.png" width="20" /><span
                              data-i18n="reorganize"
                              >重整</span
                            >
                          </button>
                        </div>
                      </div>
                    </div>

                    <div class="col-md-3 mb-2 d-flex justify-content-end">

                      <button
                        id="btnLineAuth"
                        runat="server"
                        type="button"
                        class="btn btn-success"
                        data-bs-toggle="modal"
                        data-bs-target="#lineAuthModal"
                      >
                        Line授權
                      </button>
                    </div>
                  </div>

                  <%--disabled="disabled"--%>
                  <div class="row">
                    <div class="col-md-6 mb-2">
                      <label for="" data-i18n="account">帳號：</label>
                      <asp:TextBox
                        ID="USR001"
                        runat="server"
                        CssClass="form-control form-control-sm d-inline-block custom-w"
                      ></asp:TextBox>
                    </div>

                    <div class="col-md-6 mb-2">
                      <label for="" data-i18n="name">名稱：</label>
                      <asp:TextBox
                        ID="USR002"
                        runat="server"
                        CssClass="form-control form-control-sm d-inline-block custom-w"
                      ></asp:TextBox>
                    </div>

                    <%--mật khẩu--%>
                    <div class="col-md-6 mb-2">
                      <label for="" data-i18n="pass">新增：</label>
                      <asp:TextBox
                        ID="txtpass"
                        runat="server"
                        CssClass="form-control form-control-sm d-inline-block custom-w"
                        TextMode="Password"
                      ></asp:TextBox>
                    </div>

                    <div class="col-md-6 mb-2">
                      <label for="" data-i18n="confirmpass">密碼確認：</label>
                      <asp:TextBox
                        ID="txtconfirmpass"
                        runat="server"
                        CssClass="form-control form-control-sm d-inline-block custom-w"
                        TextMode="Password"
                      ></asp:TextBox>
                    </div>

                    <%--
                    <div class="col-md-6 mb-2">
                      <asp:Label ID="L_Group" runat="server" data-i18n="group"
                        >群組：</asp:Label
                      >
                      <asp:DropDownList
                        ID="GroupList"
                        runat="server"
                        AutoPostBack="true"
                        OnSelectedIndexChanged="GroupList_SelectedIndexChanged"
                      ></asp:DropDownList>
                    </div>
                    --%>

                    <asp:UpdatePanel
                      runat="server"
                      ID="up"
                      UpdateMode="Conditional"
                    >
                      <ContentTemplate>
                        <div class="col-md-6 mb-2">
                          <asp:Label
                            ID="L_Group"
                            runat="server"
                            data-i18n="group"
                            >群組：</asp:Label
                          >
                          <asp:DropDownList
                            ID="GroupList"
                            runat="server"
                            AutoPostBack="true"
                            OnSelectedIndexChanged="GroupList_SelectedIndexChanged"
                          />
                        </div>

                        <!-- Modal -->
                        <div
                          class="modal fade"
                          id="lineAuthModal"
                          tabindex="-1"
                          aria-labelledby="lineAuthModalLabel"
                          aria-hidden="true"
                          data-bs-backdrop="static"
                          data-bs-keyboard="false"
                        >
                          <div class="modal-dialog modal-dialog-centered">
                            <div class="modal-content">
                              <div class="modal-header justify-content-center">
                                <h5
                                  class="modal-title text-center w-100"
                                  id="lineAuthModalLabel"
                                >
                                  Line授權
                                </h5>
                                <button
                                  type="button"
                                  class="btn-close position-absolute end-0 me-3"
                                  data-bs-dismiss="modal"
                                  aria-label="關閉"
                                ></button>
                              </div>
                              <div class="modal-body text-center">
                                <!-- QR 圖片 -->
                                <img
                                  id="imgLineQR"
                                  runat="server"
                                  alt="Line授權 QR"
                                  class="img-fluid"
                                  style="
                                    max-width: 360px;
                                    max-height: 360px;
                                    object-fit: contain;
                                  "
                                />

                                <!-- URL 區塊 -->
                                <div class="mt-3 text-start">
                                  <label
                                    for="txtLineToken"
                                    class="form-label fw-bold d-block text-center"
                                    >Token</label
                                  >
                                  <%--<input
                                    type="text"
                                    id="txtLineToken"
                                    runat="server"
                                    class="form-control"
                                    readonly
                                    value="test"
                                  />--%>
                                  <asp:TextBox
                                    ID="txtLineToken"
                                    runat="server"
                                    CssClass="form-control"
                                    ReadOnly="true"
                                    Text="test"
                                  ></asp:TextBox>
                                  <button
                                    type="button"
                                    id="btnCopyLineToken"
                                    class="btn btn-primary w-100 mt-2"
                                  >
                                    複製Token
                                  </button>
                                </div>
                              </div>
                            </div>
                          </div>
                        </div>
                        <!-- ===== Line授權 Modal ===== -->

                        <div class="card border-0 rounded-0">
                          <asp:Literal
                            ID="Literal1"
                            runat="server"
                          ></asp:Literal>
                        </div>
                      </ContentTemplate>
                      <Triggers>
                        <asp:AsyncPostBackTrigger
                          ControlID="GroupList"
                          EventName="SelectedIndexChanged"
                        />
                      </Triggers>
                    </asp:UpdatePanel>
                  </div>
                </div>

                <div class="card border-0 rounded-0">
                  <asp:Literal ID="Lit_Permission" runat="server"></asp:Literal>
                </div>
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
        loadPath: "locales/{{lng}}/Permissions.json",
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

<script>
  $(function () {
    // 全選
    $("#btn_check").on("click", function () {
      $("input.actionCheck").prop("checked", true);
    });

    // 全取消
    $("#btn_uncheck").on("click", function () {
      $("input.actionCheck").prop("checked", false);
    });

    // 存檔
    $("#btn_save").on("click", function () {
      const id = $("#<%= USR001.ClientID %>").val().trim();
      const name = $("#<%= USR002.ClientID %>").val().trim();
      const pass = $("#<%= txtpass.ClientID %>").val();
      const conf = $("#<%= txtconfirmpass.ClientID %>").val();
      const group = $("#<%= GroupList.ClientID %>").val();

      // Gom quyền
      const dataRows = [];
      $(".groupCheck").each(function () {
        const groupId = $(this).attr("id");
        const obj = { menuId: groupId };

        $("input.actionCheck").each(function () {
          const checkActionId = this.id;
          const idx = checkActionId.indexOf("_");
          const checkId = checkActionId.substr(idx + 1);
          if (checkId === groupId) {
            if (checkActionId.includes("Search_"))
              obj.search = this.checked ? 1 : 0;
            else if (checkActionId.includes("Add_"))
              obj.add = this.checked ? 1 : 0;
            else if (checkActionId.includes("Edit_"))
              obj.edit = this.checked ? 1 : 0;
            else if (checkActionId.includes("Del_"))
              obj.del = this.checked ? 1 : 0;
            else if (checkActionId.includes("Table_"))
              obj.table = this.checked ? 1 : 0;
            else if (checkActionId.includes("Review_"))
              obj.review = this.checked ? 1 : 0;
            else if (checkActionId.includes("Upload_"))
              obj.upload = this.checked ? 1 : 0;
            else if (checkActionId.includes("Download_"))
              obj.download = this.checked ? 1 : 0;
          }
        });

        dataRows.push(obj);
      });

      // Chế độ: có querystring id => Update; không => Save
      //var hasQueryId = '<%= (Request["id"] ?? "") %>' !== '';
      var hasQueryId = '<%= (Request["id"] ?? "") %>' !== "";
      if (!hasQueryId) {
        if (!pass || !conf) {
          alert("請輸入密碼與確認密碼");
          return;
        }
        if (pass !== conf) {
          alert("密碼與確認密碼不一致");
          return;
        }
      } else {
        // Đang update: cho phép để trống (không đổi), nhưng nếu đã nhập thì phải khớp
        if ((pass || conf) && pass !== conf) {
          alert("密碼與確認密碼不一致");
          return;
        }
      }
      var url = hasQueryId
        ? "Permissions.aspx/Update"
        : "Permissions.aspx/Save";

      // Tạo payload: giữ thứ tự thuộc tính (USR001, USR350, ..., detail)
      const postData = {};
      postData["id"] = id; // nếu server vẫn đọc theo key 'id'
      postData["group"] = group; // nếu server vẫn đọc theo key 'group'
      // đồng thời add theo cặp key mà WebMethod đã hỗ trợ:
      postData["USR001"] = id;
      postData["USR350"] = group;
      postData["USR002"] = name; // cập nhật tên
      postData["txtpass"] = pass; // mật khẩu mới (nếu có)
      postData["txtconfirmpass"] = conf; // xác nhận mật khẩu
      postData["detail"] = dataRows; // để CUỐI CÙNG (server đang lấy Values.Last() hoặc key 'detail')

      $.ajax({
        type: "POST",
        url: url,
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        data: JSON.stringify({ postData: postData }),
        success: function (res) {
          var msg = res && typeof res.d === "string" ? res.d : "";
          if (msg.indexOf("成功") !== -1) {
            alert(msg);
            window.location.href = "Permissions_List.aspx";
          } else {
            // Lỗi/validation message → chỉ báo và ở lại trang
            alert(msg || "發生未知錯誤");
          }
        },
        error: function (xhr) {
          // Lỗi HTTP thực sự (500, v.v.) → cũng ở lại trang
          var msg =
            (xhr.responseJSON && xhr.responseJSON.d) ||
            xhr.responseText ||
            "失敗";
          alert(msg);
        },
      });
    });

    // 畫面重整
    $("#btn_refresh").on("click", function () {
      location.reload();
    });
  });
</script>

<!-- Line授權 -->
<script>
  // 複製 Token
  $(document).on("click", "#btnCopyLineToken", function () {
    var $inp = $("#txtLineToken");
    $inp[0].select();
    $inp[0].setSelectionRange(0, 99999); // for mobile
    try {
      document.execCommand("copy");
      alert("已複製");
    } catch (e) {
      alert("複製失敗");
    }
  });
</script>
