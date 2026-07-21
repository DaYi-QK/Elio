<%@ Page Language="C#" AutoEventWireup="true" CodeFile="MeetingRes_list.aspx.cs" Inherits="MeetingRes_list" %>

<%@ Register Src="~/WUC_Style.ascx" TagPrefix="uc1" TagName="WUC_Style" %>
<%@ Register Src="~/WUC_BottomJs.ascx" TagPrefix="uc1" TagName="WUC_BottomJs" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
  <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
  <title>奧林巴斯 - 預約列表</title>
  <uc1:WUC_Style runat="server" ID="WUC_Style" />

  <!-- multi language -->
  <script src="https://unpkg.com/jquery@3.6.0/dist/jquery.min.js"></script>
  <script src="https://unpkg.com/i18next@21.6.14/i18next.min.js"></script>
  <script src="https://unpkg.com/jquery-i18next@1.2.1/dist/umd/jquery-i18next.min.js"></script>
  <script src="https://unpkg.com/i18next-http-backend@1.4.5/i18nextHttpBackend.min.js"></script>
  <!-- /multi language -->

    <!-- css page -->
    <style>
        html, body {
            height: 100%;
        }

        form,
        .wrapper,
        .wrap-right,
        .card.cards.card-inner,
        .card.card-inner,
        .card-body,
        .container-fluid {
            height: 100%;
        }


        /* Bọc bảng + footer chung một khối để footer cố định ở đáy khối */
        .tableFootGrid {
            display: grid;
            grid-template-rows: 1fr auto; /* 1fr: vùng cuộn, auto: footer */
            height: 100%;
            min-height: 0; /* rất quan trọng để phần 1fr co/giãn đúng */
        }

        /* Vùng cuộn cho bảng */
        .table-wrapper {
            overflow-y: auto;
            min-height: 0; /* không để min-height lớn cản trở co/giãn */
            max-height: none;
            position: relative;
            background: #F2EEEC; /* cho đồng bộ với trang trên */
        }

        /* Thead sticky như trang NotifySettings */
        .table-sticky thead th {
            position: sticky;
            top: 0;
            z-index: 10;
            background: #F2EEEC;
            background-clip: padding-box;
            border-bottom: 0;
        }

            .table-sticky thead th::after {
                content: "";
                position: absolute;
                left: 0;
                right: 0;
                bottom: 0;
                height: 2px;
                background: #ddd;
                pointer-events: none;
            }

        /* Footer của bảng (bỏ sticky cũ) */
        .pageBox {
            position: static; /* bỏ sticky */
            padding: .5rem .75rem;
            z-index: 10;
            background: #F2EEEC;
            border-top: 1px solid #ddd;
        }

            /* (tuỳ chọn) tinh gọn nút trang */
            .pageBox .pagination .page-link {
                padding: .25rem .5rem;
            }

        /* Xoá hoặc ghi đè những giới hạn cũ để khối grid làm việc chuẩn */
        .table-index-h {
            /* bỏ các dòng cũ:
     min-height: 400px;
     max-height: 500px;
     overflow-y: auto;
  */
            min-height: 0 !important;
            max-height: none !important;
            overflow: visible !important;
            border-top: none !important;
            margin-top: 0 !important;
            padding-top: 0 !important;
        }
    </style>


    <!--css button-->
    <style>
        /*.btn-blue{background-color:blue;color:white;}
    .btn-blue:hover{background-color:blue;color:white;}
    .btn-red{background-color:red;color:white;}
    .btn-red:hover{background-color:red;color:white;}*/

        .btn-blue, .btn-red, .btn-green {
            display: inline-flex;
            align-items: center;
            justify-content: center;
            padding: .45rem 1rem;
            font-weight: 700;
            border-radius: .375rem;
            border: 1px solid transparent;
            color: #000;
        }

        .btn-blue {
            background: rgba(13,110,253,.5);
            border-color: rgba(13,110,253,.7);
        }

        .btn-red {
            background: rgba(220,53,69,.5);
            border-color: rgba(220,53,69,.7);
        }

        .btn-green {
            background: rgba(54, 184, 82, 0.8);
            border-color: rgba(1, 113, 26, 0.8);
        }

        .btn-blue:hover {
            background: rgba(13,110,253,.7);
        }

        .btn-red:hover {
            background: rgba(220,53,69,.7);
        }

        .btn-green:hover {
            background: rgba(37, 155, 63, 0.8);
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
                    <%--<asp:DropDownList ID="ddlFilterAll" runat="server" ClientIDMode="Static"
                                      CssClass="form-select" AutoPostBack="true"
                                      OnSelectedIndexChanged="FilterChanged">
                      <asp:ListItem Text="全部" Value=""></asp:ListItem>
                    </asp:DropDownList>--%>
                  </div>

                  <!-- 狀態下拉 -->
                  <div class="me-2">
                    <asp:DropDownList ID="ddlStatus" runat="server" ClientIDMode="Static"
                                      CssClass="form-select" AutoPostBack="true"
                                      OnSelectedIndexChanged="FilterChanged">
                      <asp:ListItem Text="狀態" Value="" data-i18n="status"></asp:ListItem>
                      <asp:ListItem Text="已確認" Value="1" data-i18n="done"></asp:ListItem>
                      <asp:ListItem Text="待確認" Value="0" data-i18n="pending"></asp:ListItem>
                      <asp:ListItem Text="已取消" Value="2" data-i18n="cancel"></asp:ListItem>
                    </asp:DropDownList>
                  </div>

                  <!-- 搜尋框 -->
                  <div class="input-group me-2" style="max-width: 300px;">
                    <asp:TextBox ID="searchTxt" runat="server" ClientIDMode="Static"
                                 CssClass="form-control" placeholder="搜尋會議" data-i18n="[Placeholder]keyword"/>
                    <%--<asp:Button ID="searchBtn" runat="server" ClientIDMode="Static"
                                CssClass="btn btn-outline-secondary btn-icon"
                                Text="<i class='fa fa-search'></i>"
                                OnClick="Search" UseSubmitBehavior="false" />--%>
                      <!-- HtmlButton để render icon -->
                      <button id="searchBtn" runat="server" clientidmode="Static"
                          class="btn btn-outline-secondary btn-icon" type="button"
                          onserverclick="Search">
                          <i class="fa fa-search"></i>
                      </button>
                  </div>

                  <!-- 功能按鈕 -->
                    
                  <div class="ms-auto">
                      <%--<button type="button" class="btn btn-green me-2"><i class="fa fa-download"></i> Export</button>--%>
                      
                      <%--<asp:Button ID="btnExport" runat="server" ClientIDMode="Static"
                          CssClass="btn btn-green me-2" Text="Export"
                          OnClick="btnExport_Click" />--%>
                      <button id="btnExport" runat="server" clientidmode="Static"
                          class="btn btn-green me-2"
                          onserverclick="btnExport_Click3">
                          <i class="fa fa-download"></i> <span data-i18n="export" style="margin-left:10px;">匯出文件</span>
                      </button>

                    <asp:Button ID="btnDelete" runat="server" ClientIDMode="Static"
                                CssClass="btn btn-red me-2" Text="刪除"
                                OnClick="DeleteSelected" UseSubmitBehavior="false" />
                    <%--<asp:Button ID="btnCreate" runat="server" ClientIDMode="Static"
                                CssClass="btn btn-blue" Text="新增預約"
                                OnClick="GoCreate" UseSubmitBehavior="false" />--%>
                      <%--<button id="btn_add" type="button" class="btn btn-blue" onclick="location.href='MeetingRes_add.aspx'">新增預約</button>--%>
                      <button id="btn_add" type="button" class="btn btn-blue" data-i18n="new">新增預約</button>

                  </div>
                </div>

                <!-- 第二行：日期篩選 -->
                <div class="col-6">
                  <div class="row g-2 align-items-center">
                    
                      <div class="col">
                          <asp:TextBox ID="dateStart" runat="server" ClientIDMode="Static"
                              TextMode="Date" CssClass="form-control"
                              AutoPostBack="true" OnTextChanged="FilterChanged" />
                      </div>
                      <div class="col-auto px-0"><span class="mx-1">～</span></div>
                      <div class="col">
                          <asp:TextBox ID="dateEnd" runat="server" ClientIDMode="Static"
                              TextMode="Date" CssClass="form-control"
                              AutoPostBack="true" OnTextChanged="FilterChanged" />
                      </div>

                  </div>
                </div>
              </div>

              <!-- 資料顯示區 表格區 -->
              <div class="tableFootGrid flex-fill">

                    <!-- 表格區 -->
                  <div class="table-wrapper">
                      <table class="table table-index table-sticky">
                          <thead>
                              <tr>
                                  <th scope="col">
                                      <input type="checkbox" id="chk_all" /></th>
                                  <th scope="col" data-i18n="th.room">會議室</th>
                                  <th scope="col" data-i18n="th.topic">會議主題</th>
                                  <th scope="col" data-i18n="th.companyname">公司名稱</th>
                                  <th scope="col" data-i18n="th.datetime">日期與時間</th>
                                  <th scope="col" data-i18n="th.applicant">申請人</th>
                                  <th scope="col" data-i18n="th.headcount">人數</th>
                                  <th scope="col" data-i18n="th.status">狀態</th>
                              </tr>
                          </thead>
                          <tbody>
                              <asp:Repeater ID="rptMeetingRes" runat="server">
                                  <ItemTemplate>
                                      <tr>
                                          <td>
                                              <input type="checkbox" class="row-check" name="row-check"
                                                  value='<%# Eval("MRBooking_ID") %>' />
                                          </td>
                                          <td><%# Eval("MRBooking_Room") %></td>
                                          <td>
                                              <a id="<%# Eval("MRBooking_ID") %>" style="color: blue; cursor:pointer;" class="btn_edit" data-status="<%# Eval("MRBooking_Status") %>">
                                                  <%# Eval("MRBooking_Subject") %>
                                              </a>
                                          </td>
                                          <td><%# Eval("MRBooking_CompanyName") %></td>
                                          <%--<td>
                                              <%# Eval("MRBooking_MeetingDate","{0:yyyy/MM/dd}") %>
                                              <%# " " + Eval("StartHHmm") + "~" + Eval("EndHHmm") %>
                                          </td>--%>
                                          <td>
                                              <%#
                                                Eval("IsLongTerm") != null && Eval("IsLongTerm").ToString() == "1"
                                                ? string.Format(
                                                    "{0:yyyy/MM/dd} ~ {1:yyyy/MM/dd}",
                                                    Eval("StartDate"),
                                                    Eval("EndDate")
                                                  )
                                                : string.Format(
                                                    "{0:yyyy/MM/dd} {1}~{2}",
                                                    Eval("MRBooking_MeetingDate"),
                                                    Eval("StartHHmm"),
                                                    Eval("EndHHmm")
                                                  )
                                              %>
                                          </td>

                                          <td>
                                              <%# Eval("ApplicantName") %>
                                              (<%# Eval("MRBooking_Applicant") %>)
                                          </td>
                                          <td>
                                              <%# Eval("TotalParticipants") ?? "" %>
                                          </td>
                                          
                                          <td>
  <span
    style='color: <%#
    (Eval("StatusCount") != DBNull.Value && Eval("StatusCount") != null && Convert.ToInt32(Eval("StatusCount")) > 0)
    || (Eval("MRBooking_Status")!=null && Eval("MRBooking_Status").ToString()=="pending")
    ? "red" : "black"
%>; font-weight:bold; cursor:pointer;'
    data-revid='<%# Eval("MRBooking_ID") %>'
    class="btn_status"
    data-status='<%# Eval("MRBooking_Status") %>'>

    <!-- Trường hợp có count -->
  <span runat="server"
        visible='<%# Eval("StatusCount") != DBNull.Value && Eval("StatusCount") != null %>'>
    (<%# Eval("StatusCount").ToString() %>&nbsp;
    <span data-i18n='<%# "booking.status." + Eval("MRBooking_Status") %>'></span>)
  </span>

  <!-- Trường hợp không có count -->
  <span runat="server"
        visible='<%# !(Eval("StatusCount") != DBNull.Value && Eval("StatusCount") != null) %>'>
    <span data-i18n='<%# "booking.status." + Eval("MRBooking_Status") %>'></span>
  </span>
    
  </span>
</td>

                                      </tr>
                                  </ItemTemplate>
                                  <AlternatingItemTemplate>
                                      <tr class="table-light">
                                          <td>
                                              <input type="checkbox" class="row-check" name="row-check"
                                                  value='<%# Eval("MRBooking_ID") %>' />
                                          </td>
                                          <td><%# Eval("MRBooking_Room") %></td>
                                          <td>
                                              <%--<a href='<%# "MeetingRes_detail.aspx?id=" + Eval("MRBooking_ID") %>' style="color: blue">
                                                  <%# Eval("MRBooking_Subject") %>
                                              </a>--%>
                                              <a id="<%# Eval("MRBooking_ID") %>" style="color: blue; cursor:pointer;"  class="btn_edit" data-status="<%# Eval("MRBooking_Status") %>">
                                                  <%# Eval("MRBooking_Subject") %>
                                              </a>
                                          </td>
                                          <td><%# Eval("MRBooking_CompanyName") %></td>
                                          <%--<td>
                                              <%# Eval("MRBooking_MeetingDate","{0:yyyy/MM/dd}") %>

                                              <%# " " + Eval("StartHHmm") + "~" + Eval("EndHHmm") %>
                                          </td>--%>
                                          <td>
                                              <%#
                                                Eval("IsLongTerm") != null && Eval("IsLongTerm").ToString() == "1"
                                                ? string.Format(
                                                    "{0:yyyy/MM/dd} ~ {1:yyyy/MM/dd}",
                                                    Eval("StartDate"),
                                                    Eval("EndDate")
                                                  )
                                                : string.Format(
                                                    "{0:yyyy/MM/dd} {1}~{2}",
                                                    Eval("MRBooking_MeetingDate"),
                                                    Eval("StartHHmm"),
                                                    Eval("EndHHmm")
                                                  )
                                              %>
                                          </td>


                                          <td>
                                              <%# Eval("ApplicantName") %>
                                              (<%# Eval("MRBooking_Applicant") %>)
                                          </td>
                                          <td>
                                              <%# Eval("TotalParticipants") ?? "" %>
                                          </td>
                                          


                                                                                    <td>
  <span
    style='color: <%#
    (Eval("StatusCount") != DBNull.Value && Eval("StatusCount") != null && Convert.ToInt32(Eval("StatusCount")) > 0)
    || (Eval("MRBooking_Status")!=null && Eval("MRBooking_Status").ToString()=="pending")
    ? "red" : "black"
%>; font-weight:bold; cursor:pointer;'
    data-revid='<%# Eval("MRBooking_ID") %>'
    class="btn_status"
    data-status='<%# Eval("MRBooking_Status") %>'>

    <!-- Trường hợp có count -->
  <span runat="server"
        visible='<%# Eval("StatusCount") != DBNull.Value && Eval("StatusCount") != null %>'>
    (<%# Eval("StatusCount").ToString() %>&nbsp;
    <span data-i18n='<%# "booking.status." + Eval("MRBooking_Status") %>'></span>)
  </span>

  <!-- Trường hợp không có count -->
  <span runat="server"
        visible='<%# !(Eval("StatusCount") != DBNull.Value && Eval("StatusCount") != null) %>'>
    <span data-i18n='<%# "booking.status." + Eval("MRBooking_Status") %>'></span>
  </span>
    
  </span>
</td>

                                      </tr>
                                  </AlternatingItemTemplate>
                              </asp:Repeater>
                          </tbody>
                      </table>
                  </div>

                  <!-- 頁碼 (footer) -->
                  <div class="pageBox">
                      <div class="">
                          <label class="mb-0" data-i18n="page">每頁顯示</label>
                          <asp:DropDownList ID="DropDownPageSize" runat="server"
                              AutoPostBack="True" OnSelectedIndexChanged="Search" style="cursor:pointer">
                              <asp:ListItem Text="10" Value="10" />
                              <asp:ListItem Text="20" Value="20" />
                              <asp:ListItem Text="50" Value="50" />
                          </asp:DropDownList>
                          <span class="align-middle" data-i18n="perpage">筆</span>
                      </div>

                      <nav aria-label="Page navigation example">
                          <ul class="pagination pagination-sm mb-0">
                              <asp:Literal ID="Lit_MeetingResPage" runat="server"></asp:Literal>
                          </ul>
                      </nav>
                  </div>

              </div>

              

            </div>
          </div>
        </div>
      </div>
    </article>
  </div>

        <asp:HiddenField ID="hdStatus" runat="server" />


</form>

<uc1:WUC_BottomJs runat="server" ID="WUC_BottomJs" />

<!-- 搜尋功能 (Enter) enter search -->
<script>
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

<!-- 打勾框 全選/單選 - Checkall -->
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


</body>
</html>

<!-- change language -->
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
                loadPath: 'locales/{{lng}}/MeetingRes_list.json'
            }
        }, function (err, t) {
            jqueryI18next.init(i18next, $);
            console.log("i18next current lang:", i18next.language); // ✅ Đặt ở đây
            updateContent(); // dịch toàn trang + cập nhật label
        });

    function updateContent() {
        $('[data-i18n]').localize();
        $('#btnDelete').val(i18next.t('delete'));  // áp dụng JSON giữ nguyên asp:Button
        //$('#btnExport').val(i18next.t('export'));  // áp dụng JSON giữ nguyên asp:Button

    }
</script>

<!-- Check permissions -- Button -->
<script>

    //新增群組 - Add
    $('#btn_add').click(function () {
        //檢查權限
        let postData = { menu: "MeetingRes_list.aspx", action: 2 };
        let t = $(this);
        $.ajax({
            type: "POST",
            url: "dashboard.aspx/CheckPermissions",
            data: JSON.stringify({ 'postData': postData }),
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (result) {
                if (result.d == "1")
                    window.location.href = "MeetingRes_detail.aspx";
                else
                    //alert("無權限！");
                   alert(i18next.t("alert.notallow"));
            },
            error: (function (e) {
                console.log(e);
            })
        });
    });


    //修改群組 - Edit
    $('.btn_edit').click(function () {

        let id = $(this).attr("id");

        let status = $(this).data("status");
        console.log(status);

        //檢查權限
        let postData = { menu: "MeetingRes_list.aspx", action: 3 };
        $.ajax({
            type: "POST",
            url: "dashboard.aspx/CheckPermissions",
            data: JSON.stringify({ 'postData': postData }),
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (result) {
                if (result.d == "1")
                    //window.location.href = "MeetingRes_detail.aspx?id=" + id;
                {
                    if (status === "pending" || status === "reservation_pending") {
                        window.location.href = "MeetingRes_detail.aspx?id=" + id + "&mode=edit";
                    }
                    else {
                        //console.log("This meeting was " + status + "! Cannot open detail");
                        // if was cancel or approved > just can view (can not edit or approved)
                        window.location.href = "MeetingRes_detail.aspx?id=" + id + "&mode=view";
                        //console.log("This meeting was " + id); return;

                    }
                }
                else
                    //alert("無權限！");
                    alert(i18next.t("alert.notallow"));
            },
            error: (function (e) {
                console.log(e);
            })
        });
    });

    // click to status
    $('.btn_status').click(function () {

        let id = $(this).data("revid");
         
        let status = $(this).data("status");
        console.log(status);

        //檢查權限
        let postData = { menu: "MeetingRes_list.aspx", action: 6 };
        $.ajax({
            type: "POST",
            url: "dashboard.aspx/CheckPermissions",
            data: JSON.stringify({ 'postData': postData }),
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (result) {
                if (result.d == "1")
                {
                    if (status === "pending" || status === "reservation_pending") {
                        window.location.href = "MeetingRes_detail.aspx?id=" + id + "&mode=review";
                    }
                    else {
                        console.log("This meeting was " + status + "! Cannot open detail");
                    }
                }
                else
                    alert(i18next.t("alert.notallow"));
            },
            error: (function (e) {
                console.log(e);
            })
        });
    });

    // Delete
    $('#btnDelete').click(function () {

        // CHẶN MỌI POSTBACK MẶC ĐỊNH
        e.preventDefault();
        e.stopPropagation();
        e.stopImmediatePropagation();

        //檢查權限
        let postData = { menu: "MeetingRes_list.aspx", action: 4 };
        $.ajax({
            type: "POST",
            url: "dashboard.aspx/CheckPermissions",
            data: JSON.stringify({ 'postData': postData }),
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (result) {
                if (result.d == "1")
                    __doPostBack('<%= btnDelete.UniqueID %>', '');
                else
                    //alert("無權限！");
                    alert(i18next.t("alert.notallow"));
            },
            error: (function (e) {
                console.log(e);
            })
        });
    });

    // Export Excel
    //$('#btnExportClient').on('click', function () {
    //    // kiểm tra quyền giống các nút khác
    //    let postData = { menu: "MeetingRes_list.aspx", action: 2 }; // tuỳ bạn gán action code cho Export
    //    $.ajax({
    //        type: "POST",
    //        url: "dashboard.aspx/CheckPermissions",
    //        data: JSON.stringify({ 'postData': postData }),
    //        contentType: "application/json; charset=utf-8",
    //        dataType: "json",
    //        success: function (result) {
    //            if (result && result.d === "1") {
    //                // Gọi postback đến nút server ẩn
    //                __doPostBack('btnExport', '');
    //            } else {
    //                alert("無權限！");
    //            }
    //        },
    //        error: function (e) {
    //            console.log(e);
    //            alert("系統錯誤，請稍後再試。");
    //        }
    //    });
    //});

</script>