<%@ Page Language="C#" AutoEventWireup="true" CodeFile="PermGroup.aspx.cs"
Inherits="PermGroup" %> <%@ Register Src="~/WUC_Style.ascx" TagPrefix="uc1"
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
      <div class="container-fluid h-100 d-flex flex-column p-0 custom-wrap">
        <%--<uc1:WUC_Header runat="server" ID="WUC_Header" />--%>

        <article class="wrapper">
          <%--<uc1:WUC_LeftMenu runat="server" ID="WUC_LeftMenu" />--%>

          <div class="wrap-right">
            <div class="card cards card-inner">
              <div class="card-body p-0">
                <div class="container-fluid">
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

                  <div class="row">
                    <div class="col-md-9 mb-2">
                      <div class="pt-2 d-flex custom-btn-group">
                        <div class="me-2">
                          <button
                            type="button"
                            id="btn_browse"
                            onclick="location.href = '/PermGroup_List.aspx'"
                            class="btn btn-outline-secondary"
                          >
                            <img src="images/browse-b.png" width="20" /><span
                              data-i18n="browse"
                              >瀏覽</span
                            >
                          </button>
                          <%--<img
                            id="img_browse"
                            src="images/browse-b.png"
                            width="30"
                          />
                          <a id="btn_browse" href="PermGroup_List.aspx">瀏覽</a
                          ><sub class="text-danger fw-bolder">1</sub>--%>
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
                          <%--<img
                            src="images/check.png"
                            alt="save"
                            width="20"
                          />
                          <a id="btn_check" href="javascript:void(0)">全選</a
                          >--%>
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
                          <%--<img
                            src="images/uncheck.png"
                            alt="save"
                            width="20"
                          />
                          <a id="btn_uncheck" href="javascript:void(0)"
                            >全取消</a
                          >--%>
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
                          <%--<img
                            src="images/save.png"
                            alt="save"
                            width="20"
                          />
                          <a id="btn_save" href="javascript:void(0)">存檔</a
                          >--%>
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
                          <%--<img
                            src="images/sync.png"
                            alt="sync"
                            width="20"
                          />
                          <a id="btn_refresh" href="javascript:void(0)">重整</a
                          >--%>
                        </div>
                      </div>
                    </div>
                  </div>

                  <div class="row">
                    <div class="col-md-6 mb-2 flex-body">
                      <label for="" data-i18n="group_id">群組ID：</label>
                      <asp:TextBox
                        ID="GroupId"
                        runat="server"
                        CssClass="form-control form-control-sm d-inline-block custom-w"
                        disabled="disabled"
                      ></asp:TextBox>
                    </div>

                    <div class="col-md-6 mb-2 flex-body">
                      <label for="" data-i18n="group_name">群組名稱：</label>
                      <asp:TextBox
                        ID="GroupTitle"
                        runat="server"
                        CssClass="form-control form-control-sm d-inline-block custom-w"
                      ></asp:TextBox>
                    </div>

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
                  </div>
                </div>

                <div class="card border-0 rounded-0">
                  <asp:Literal ID="Lit_PermGroup" runat="server"></asp:Literal>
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

<script>
  //全選
  $("#btn_check").click(function () {
    $("input.actionCheck").each(function () {
      $(this).prop("checked", true);
    });
  });

  //全取消
  $("#btn_uncheck").click(function () {
    $("input.actionCheck").each(function () {
      $(this).prop("checked", false);
    });
  });

  //存檔
  $("#btn_save").click(function () {
    let id = $("#GroupId").val();
    let title = $("#GroupTitle").val();
    let isWork = $("#IsWork").prop("checked");
    let postData = {};
    let dataRows = [];
    if (title.length == 0) {
      alert("請輸入群組名稱");
      return;
    }

    $(".groupCheck").each(function () {
      let groupId = $(this).attr("id");
      //console.log(groupId);

      let obj = {};
      obj["menuId"] = groupId;

      $("input.actionCheck").each(function () {
        let checkActionId = $(this).attr("id");

        let index = checkActionId.indexOf("_");
        let checkId = checkActionId.substr(index + 1);
        if (checkId == groupId) {
          if (checkActionId.includes("Search_")) {
            if ($(this)[0].checked == true) obj["search"] = 1;
            else obj["search"] = 0;
          } else if (checkActionId.includes("Add_")) {
            if ($(this)[0].checked == true) obj["add"] = 1;
            else obj["add"] = 0;
          } else if (checkActionId.includes("Edit_")) {
            if ($(this)[0].checked == true) obj["edit"] = 1;
            else obj["edit"] = 0;
          } else if (checkActionId.includes("Del_")) {
            if ($(this)[0].checked == true) obj["del"] = 1;
            else obj["del"] = 0;
          } else if (checkActionId.includes("Table_")) {
            if ($(this)[0].checked == true) obj["table"] = 1;
            else obj["table"] = 0;
          } else if (checkActionId.includes("Review_")) {
            if ($(this)[0].checked == true) obj["review"] = 1;
            else obj["review"] = 0;
          }
        }
      });

      dataRows.push(obj);
    });

    postData["id"] = id;
    postData["title"] = title;
    postData["isWork"] = isWork;
    postData["dataRows"] = dataRows;
    //console.log(postData);

    if (id.length == 0) {
      $.ajax({
        type: "POST",
        url: "PermGroup.aspx/Save",
        data: JSON.stringify({ postData: postData }),
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        success: function (result) {
          alert(result.d);
          window.location.href = "PermGroup_List.aspx";
        },
        error: function (e) {
          alert("失敗");
          console.log(e);
        },
      });
    } else {
      $.ajax({
        type: "POST",
        url: "PermGroup.aspx/Update",
        data: JSON.stringify({ postData: postData }),
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        success: function (result) {
          alert(result.d);
          window.location.href = "PermGroup_List.aspx";
        },
        error: function (e) {
          alert("失敗");
          console.log(e);
        },
      });
    }
  });

  //畫面重整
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
        loadPath: "/locales/{{lng}}/PermGroup.json",
      },
    },
    function (err, t) {
      jqueryI18next.init(i18next, $);
      console.log("i18next current lang:", i18next.language); // ✅ Đặt ở đây
      updateContent(); // dịch toàn trang + cập nhật label
    },
  );

  function updateContent() {
    $("[data-i18n]").localize();
    //$('#PTY010').val(i18next.t('void'));  // áp dụng JSON giữ nguyên asp:Button
  }
</script>
<%--multi language--%>
