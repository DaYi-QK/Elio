<%@ Page Language="C#" AutoEventWireup="true" CodeFile="MeetingSet_detail.aspx.cs" Inherits="MeetingSet_detail" %>
<%@ Register Src="~/WUC_Style.ascx" TagPrefix="uc1" TagName="WUC_Style" %>
<%@ Register Src="~/WUC_BottomJs.ascx" TagPrefix="uc1" TagName="WUC_BottomJs" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
  <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
  <title>奧林巴斯 - 會議室設定</title>
  <uc1:WUC_Style runat="server" ID="WUC_Style" />

  <!-- multi language -->
  <script src="https://unpkg.com/jquery@3.6.0/dist/jquery.min.js"></script>
  <script src="https://unpkg.com/i18next@21.6.14/i18next.min.js"></script>
  <script src="https://unpkg.com/jquery-i18next@1.2.1/dist/umd/jquery-i18next.min.js"></script>
  <script src="https://unpkg.com/i18next-http-backend@1.4.5/i18nextHttpBackend.min.js"></script>
  <!-- /multi language -->

  <style>
    /* 版型微調：與 MeetingRes_detail 同步 */
    html, body, form { height: 100%; }
    .container-fluid.h-100 { height: 100% !important; }
    .wrapper, .wrap-right, .card.cards.card-inner { height: 100%; }
    .cards.card-inner .card-body{ display:flex; flex-direction:column; height:100%; min-height:0; }
    .cards.card-inner .card-body > .container-fluid{ display:flex; flex-direction:column; flex:1 1 auto; min-height:0; }

    /* 列排版 */
    .form-row { display:flex; align-items:center; gap:.75rem; margin-bottom:.9rem; flex-wrap:wrap; }
    .form-label { white-space:nowrap; min-width:max-content; }
    .w-280 { width:280px; }
    .w-240 { width:240px; }
    .w-200 { width:200px; }
    .w-160 { width:160px; }

    /* 頂部右側操作 */
    .action-bar { display:flex; gap:.5rem; margin-left:auto; }
    .btn-blue, .btn-red{
      display:inline-flex; align-items:center; justify-content:center;
      padding:.45rem 1rem; font-weight:700; border-radius:.375rem; border:1px solid transparent; color:#000;
    }
    .btn-blue{ background: rgba(13,110,253,.5); border-color: rgba(13,110,253,.7); }
    .btn-red{  background: rgba(220,53,69,.5); border-color: rgba(220,53,69,.7); }
    .btn-blue:hover{ background: rgba(13,110,253,.7); }
    .btn-red:hover{  background: rgba(220,53,69,.7); }

    /* 開關 switch */
    .switch { position: relative; display: inline-block; width: 36px; height: 20px; vertical-align: middle; }
    .switch input { opacity: 0; width: 0; height: 0; }
    .slider { position: absolute; cursor: pointer; inset: 0; background: #dc3545; transition: .2s; border-radius: 20px; }
    .slider:before { content:""; position:absolute; width:16px; height:16px; left:2px; top:2px; background:#fff; border-radius:50%; transition:.2s; }
    input:checked + .slider { background:#198754; }
    input:checked + .slider:before { transform: translateX(16px); }

    /* 每週 checkbox 排版 */
    .week-wrap { display:flex; align-items:center; gap:1rem; flex-wrap:wrap; }
    .week-box { display:flex; align-items:center; gap:.5rem; }
    .week-box .form-check { margin-right:.5rem; }

    /* 時間區段：一體式 */
    .input-group .form-control { border-top-right-radius: 0; border-bottom-right-radius: 0; }
    .input-group .form-control + .form-control { border-radius: 0; border-left:0; }
    .input-group .input-group-text { border-top-left-radius:0; border-bottom-left-radius:0; }

    /* 輕微提示字 */
    .hint { color:#888; font-size:.95rem; }

    /* 行動版 */
    @media (max-width: 900px){
      .w-280, .w-240, .w-200, .w-160 { width:100%; }
      .form-row { align-items:flex-start; }
      .action-bar { width:100%; justify-content:flex-end; }
    }
  </style>


</head>
<body>
<form id="form1" runat="server">
  <div class="container-fluid h-100 d-flex flex-column p-0">
    <article class="wrapper">
      <div class="wrap-right">
        <div class="card cards card-inner">
          <div class="card-body p-3">
            <div class="container-fluid h-100 d-flex flex-column p-0">

              <!-- 頂部操作列：取消 / 新增 -->
              <div class="d-flex mb-3">
                <div class="ms-auto action-bar">
                  <button type="button" class="btn btn-red" onclick="location.href='MeetingSet_list.aspx'"  data-i18n="return">取消</button>
                  <%--<button type="button" class="btn btn-red">新增</button>--%>
                    <asp:Button ID="btnSubmit" runat="server" ClientIDMode="Static"
                              Text="新增" CssClass="btn btn-blue" OnClick="btnSubmit_Click" UseSubmitBehavior="true" />
                </div>
              </div>

              <!-- 內容卡片 -->
              <div class="card border-0 rounded-0 p-3 pt-2" style="background:rgba(255,255,255,.66);">

                <!-- 啟用 -->
                <div class="form-row">
                  <label class="form-label"  data-i18n="enable">啟用</label>
                  <label class="switch mb-0">
                    <input type="checkbox" id="chkIsPublished" runat="server"/>
                    <span class="slider"></span>
                  </label>
                </div>

                <!-- 會議室名稱 -->
                <div class="form-row">
                  <label class="form-label">
                    <i class="fa fa-asterisk text-danger"></i> <span data-i18n="room">會議室名稱</span>
                  </label>
                  <%--<input type="text" class="form-control w-280" id="txtRoomName" placeholder="" />--%>
                    <asp:TextBox ID="txtRoomName" runat="server" ClientIDMode="Static" CssClass="form-control w-280" Placeholder=""/>
                </div>

                <!-- 每周 -->
                <div class="form-row">
                  <label class="form-label">
                    <i class="fa fa-asterisk text-danger"></i> <span data-i18n="avaible">每周</span>
                  </label>
                  <div class="week-wrap">
                    <!-- 週一到週日 -->
                    <div class="week-box">
                      <div class="form-check">
                        <input class="form-check-input" type="checkbox" id="w1" runat="server" clientidmode="Static"/>
                        <label class="form-check-label" for="w1" style="cursor: pointer" data-i18n="mon">一</label>
                      </div>
                      <div class="form-check">
                        <input class="form-check-input" type="checkbox" id="w2"  runat="server" clientidmode="Static"/>
                        <label class="form-check-label" for="w2" style="cursor: pointer" data-i18n="tue">二</label>
                      </div>
                      <div class="form-check">
                        <input class="form-check-input" type="checkbox" id="w3"  runat="server" clientidmode="Static"/>
                        <label class="form-check-label" for="w3" style="cursor: pointer" data-i18n="web">三</label>
                      </div>
                      <div class="form-check">
                        <input class="form-check-input" type="checkbox" id="w4"  runat="server" clientidmode="Static"/>
                        <label class="form-check-label" for="w4" style="cursor: pointer" data-i18n="thu">四</label>
                      </div>
                      <div class="form-check">
                        <input class="form-check-input" type="checkbox" id="w5"  runat="server" clientidmode="Static"/>
                        <label class="form-check-label" for="w5" style="cursor: pointer" data-i18n="fri">五</label>
                      </div>
                      <div class="form-check">
                        <input class="form-check-input" type="checkbox" id="w6"  runat="server" clientidmode="Static"/>
                        <label class="form-check-label" for="w6" style="cursor: pointer" data-i18n="sar">六</label>
                      </div>
                      <div class="form-check">
                        <input class="form-check-input" type="checkbox" id="w7"  runat="server" clientidmode="Static"/>
                        <label class="form-check-label" for="w7" style="cursor: pointer" data-i18n="sun">日</label>
                      </div>
                    </div>
                  </div>
                </div>

                <!-- 開放時間（起迄） -->
                <div class="form-row">
                  <label class="form-label">
                    <i class="fa fa-asterisk text-danger"></i> <span data-i18n="time">開放時間</span>
                  </label>

                  <div class="input-group" style="max-width: 360px;">
                    <%--<input type="time" class="form-control w-160" id="tmOpenStart" />--%>
                      <asp:TextBox ID="tmOpenStart" runat="server" ClientIDMode="Static"
                                   TextMode="Time" CssClass="form-control w-160" onkeydown="return false;"/>

                    <%--<input type="time" class="form-control w-160" id="tmOpenEnd" />--%>
                      <asp:TextBox ID="tmOpenEnd" runat="server" ClientIDMode="Static"
                                   TextMode="Time" CssClass="form-control w-160" onkeydown="return false;"/>

                    <span class="input-group-text">
                      <i class="fa fa-clock-o"></i>
                    </span>
                  </div>
                </div>

                <!-- 可容納人數 -->
                <div class="form-row">
                  <label class="form-label">
                    <i class="fa fa-asterisk text-danger"></i> <span data-i18n="capacity">可容納人數</span>
                  </label>
                  <%--<input type="text" class="form-control w-160" id="txtCapacity" placeholder="" />--%>
                    <asp:TextBox ID="txtCapacity" runat="server" ClientIDMode="Static"
                               CssClass="form-control w-160" Placeholder="" TextMode="Number" min="0" step="1" />
                  <span class="hint" data-i18n="number">輸入數字即可</span>
                </div>

              </div><!-- /card -->

            </div>
          </div>
        </div>
      </div>
    </article>
  </div>
</form>

<uc1:WUC_BottomJs runat="server" ID="WUC_BottomJs" />
</body>
</html>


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
                loadPath: 'locales/{{lng}}/MeetingSet_detail.json'
            }
        }, function (err, t) {
            jqueryI18next.init(i18next, $);
            console.log("i18next current lang:", i18next.language); // ✅ Đặt ở đây
            updateContent(); // dịch toàn trang + cập nhật label
        });

    function updateContent() {
        $('[data-i18n]').localize();
        $('#btnSubmit').val(i18next.t('save'));  // áp dụng JSON giữ nguyên asp:Button
    }
</script>


<!-- control type data input in capacity textbox -->
<script>
document.addEventListener("DOMContentLoaded", function() {
    const txt = document.getElementById("txtCapacity");
    txt.addEventListener("input", function() {
        // chỉ giữ lại số nguyên >= 0
        this.value = this.value.replace(/[^0-9]/g, "");
    });
});
</script>


<%--kiểm tra trùng room sau khi điền--%>
<script>
    (function () {
        var tb = document.getElementById("<%= txtRoomName.ClientID %>");
        var currentId = <%= (Request.QueryString["id"] ?? "0") %>; // 0 = Add, khác 0 = Detail

  tb.addEventListener("blur", function() {
    var name = (tb.value || "").trim();
    if (!name) {
        //alert("請輸入會議室名稱 (Please input room name)");
        alert(i18next.t("alert_chooseroom"));

      return;
    }

    $.ajax({
      type: "POST",
      url: "<%= ResolveUrl(Request.Path) %>/CheckRoomNameUnique",
        data: JSON.stringify({ name: name, id: parseInt(currentId, 10) }),
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        success: function (res) {
            if (res.d === "duplicate") {
                //alert("會議室名稱已存在 (Room name already exists)");
                alert(i18next.t("alert_exits"));

                // Optional: clear textbox hoặc focus lại
                // tb.focus();
            }
        },
        error: function () {
            alert("檢查失敗，請稍後再試 (Check failed, please try again later)");
        }
    });
  });
    })();
</script>


<!-- logic control room - time - date -->
<script>
    (function () {
        // ====== cấu hình | Config room availble when set up room ======
        var WINDOW_MIN = "00:00";   // hoặc "08:00"
        var WINDOW_MAX = "23:59";   // hoặc "17:00"
        var MIN_GAP_MIN = 15;       // tối thiểu cách nhau 15 phút

        var start = document.getElementById("<%= tmOpenStart.ClientID %>");
        var end   = document.getElementById("<%= tmOpenEnd.ClientID %>");
        if (!start || !end) return;

        // Bước 1 phút để spinner hiển thị đẹp (không chặn gõ tay)
        start.step = end.step = "60";


        function toMin(hhmm) {
            if (!hhmm || !/^\d{2}:\d{2}$/.test(hhmm)) return null;
            var [h, m] = hhmm.split(":").map(Number);
            return h * 60 + m;
        }
        function toHHMM(mins) {
            mins = Math.max(0, Math.min(23 * 60 + 59, mins | 0));
            var h = ("0" + Math.floor(mins / 60)).slice(-2);
            var m = ("0" + (mins % 60)).slice(-2);
            return h + ":" + m;
        }
        function clamp(hhmm, lo, hi) {
            var m = toMin(hhmm), L = toMin(lo), H = toMin(hi);
            if (m == null) return lo;
            if (m < L) return lo;
            if (m > H) return hi;
            return hhmm;
        }

        start.min = WINDOW_MIN; start.max = WINDOW_MAX;
        end.min = WINDOW_MIN; end.max = WINDOW_MAX;

        if (!start.value) start.value = WINDOW_MIN;
        if (!end.value) end.value = WINDOW_MAX;

        // tính "end tối thiểu" = start + MIN_GAP_MIN
        function recomputeEndMin() {
            var sMin = toMin(start.value);
            if (sMin == null) return WINDOW_MIN;
            var eMin = sMin + MIN_GAP_MIN;
            var maxM = toMin(WINDOW_MAX);
            if (eMin > maxM) eMin = maxM; // nếu quá khung thì ghim ở MAX
            return toHHMM(eMin);
        }

        function enforce() {
            // chuẩn hoá trong khung
            start.value = clamp(start.value, WINDOW_MIN, WINDOW_MAX);
            // end.min phải = start + GAP
            var eMinHHMM = recomputeEndMin();
            end.min = eMinHHMM;

            // chuẩn hoá end theo khung và theo min mới
            end.value = clamp(end.value, eMinHHMM, WINDOW_MAX);

            // nếu end < (start+GAP) thì kéo end lên đúng min
            if (toMin(end.value) < toMin(eMinHHMM)) {
                end.value = eMinHHMM;
            }
        }

        // init
        enforce();

        start.addEventListener("input", enforce);
        end.addEventListener("input", function () {
            // người dùng đổi end → vẫn phải ≥ start+GAP
            var eMinHHMM = recomputeEndMin();
            if (toMin(end.value) < toMin(eMinHHMM)) {
                end.value = eMinHHMM;
                //alert("結束時間須晚於開始時間至少 " + MIN_GAP_MIN + " 分鐘。");
                alert(i18next.t("control_time") + MIN_GAP_MIN + i18next.t("minute"));
            }
        });

        // chặn submit nếu chưa đạt GAP
        var form = start.closest("form");
        if (form) {
            form.addEventListener("submit", function (e) {
                var s = toMin(start.value), ed = toMin(end.value);
                if (s == null || ed == null) {
                    //alert("時間格式不正確 / Wrong time format."); e.preventDefault(); return;
                    alert(i18next.t("error_time")); e.preventDefault(); return;
                }
                if (s < toMin(WINDOW_MIN) || ed > toMin(WINDOW_MAX)) {
                    //alert("時間需在允許區間內 (" + WINDOW_MIN + " ~ " + WINDOW_MAX + ").");
                    alert(i18next.t("valid_time")+ "(" + WINDOW_MIN + " ~ " + WINDOW_MAX + ").");

                    e.preventDefault(); return;
                }
                if (ed - s < MIN_GAP_MIN) {
                    //alert("結束時間須晚於開始時間至少 " + MIN_GAP_MIN + " 分鐘。");
                    alert(i18next.t("alert_timeend") + MIN_GAP_MIN + i18next.t("minute"));

                    e.preventDefault(); return;
                }
            });
        }
    })();
</script>


