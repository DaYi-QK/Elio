<%@ Page Language="C#" AutoEventWireup="true" CodeFile="login.aspx.cs"
    Inherits="login" %>

<%@ Register Src="~/WUC_Style.ascx" TagPrefix="uc1"
    TagName="WUC_Style" %>
<%@ Register Src="~/WUC_BottomJs.ascx" TagPrefix="uc1"
    TagName="WUC_BottomJs" %>
<%@ Register Src="~/WUC_Footer.ascx" TagPrefix="uc1"
    TagName="WUC_Footer" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <%--
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    --%> 

    <link id="favicon_link" rel="icon" type="image/x-icon" runat="server" />
    
    <%--máy dayi--%>
    <meta
        name="zalo-platform-site-verification"
        content="VSMt9AJZF19O_9GMhVWNDstJm3Q1fHTjEJ4u" />

    <%--máy khách--%> <%--
    <meta
      name="zalo-platform-site-verification"
      content="Hztk5v3nM0eGz8aLzujT7NUyzYgRoY5pCZ0v"
    />
    --%>

    <title>EIP簽核</title>
    <uc1:WUC_Style runat="server" ID="WUC_Style" />

    <%--change language--%> <%--
    <script src="https://unpkg.com/i18next@21.6.14/i18next.min.js"></script>
    <script src="https://unpkg.com/jquery@3.6.0/dist/jquery.min.js"></script>
    <script src="https://unpkg.com/jquery-i18next@1.2.1/dist/umd/jquery-i18next.min.js"></script>
    <script src="https://unpkg.com/i18next-http-backend@1.4.5/i18nextHttpBackend.min.js"></script>
    --%> <%--change language--%> <%--icon zalo--%>
    <script src="https://code.iconify.design/3/3.1.0/iconify.min.js"></script>

    <!-- Thêm thư viện qrcodejs -->
    <script src="https://cdnjs.cloudflare.com/ajax/libs/qrcodejs/1.0.0/qrcode.min.js"></script>

    <style>
        footer {
            position: relative;
            bottom: -9rem;
            right: 0;
        }

        .btn-line {
            background-color: #00c300;
            color: #ffffff;
            border: none;
            width: 100%;
        }

            .btn-line:hover {
                background-color: #00b000;
                color: #ffffff;
            }

        /*zalo icon*/
        .icon-zalo {
            width: 22px;
            height: 22px;
            object-fit: contain;
            border-radius: 4px;
        }
    </style>

    <style>
        /* ===== 綁定註冊 Modal (縮窄、QR 正方形) ===== */
        .reg-modal {
            background: #f3eeec;
            max-width: 500px;
            margin: 0 auto;
            border-radius: 10px;
        }

        .reg-modal-header {
            background: #efeae7;
            border-bottom: 1px solid #ddd;
            padding: 0.75rem 1rem;
            justify-content: center;
            position: relative;
        }

        .reg-modal-body {
            background: #f3eeec;
            padding: 1.5rem 1rem;
        }

        /* Tabs 樣式 */
        .reg-tabs {
            display: flex;
            justify-content: center;
            flex-wrap: nowrap;
            border-bottom: 1px solid #ddd;
        }

            .reg-tabs .nav-link {
                position: relative;
                border: 0 !important;
                background: transparent !important;
                color: #6f7ca8 !important;
                font-weight: 600;
                padding: 0.35rem 0.9rem;
            }

                .reg-tabs .nav-link:hover {
                    color: #4f5a83 !important;
                }

                .reg-tabs .nav-link::after {
                    content: "";
                    position: absolute;
                    left: 0.75rem;
                    right: 0.75rem;
                    bottom: -1px;
                    height: 2px;
                    background: transparent;
                    transition: background 0.15s;
                }

                .reg-tabs .nav-link.active {
                    color: #000 !important;
                }

                    .reg-tabs .nav-link.active::after {
                        background: #6f7ca8;
                    }

        /* === QR 容器 === */
        .reg-pane {
            max-width: 340px;
            margin: 0 auto;
            text-align: center;
        }

        .qr-wrap {
            display: flex;
            align-items: center;
            justify-content: center;
            margin: 0 auto;
        }

        .qr-img {
            width: 260px; /* 正方形大小 */
            height: 260px; /* 固定高度確保比例 */
            background: #fff;
            padding: 10px;
            border-radius: 6px;
            object-fit: contain;
            box-shadow: 0 2px 6px rgba(0, 0, 0, 0.08);
        }

        /* 小螢幕 */
        @media (max-width: 576px) {
            .qr-img {
                width: 220px;
                height: 220px;
            }

            .reg-modal {
                max-width: 360px;
            }
        }

        /* Input 區塊 */
        .reg-pane .input-group {
            margin: 0 auto;
            max-width: 300px;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="container-fluid h-100">
            <div class="row h-100">
                <div class="col-md-2 col-sm-12 pt-3">
                    <p class="text-white fw-bolder mb-0 fs-30">Trikeys25</p>
                </div>
                <div class="col-md-10 col-sm-12 login-right">
                    <!-- 標題列：會員登入 ｜ 新會員綁定註冊 -->
                    <div
                        class="d-flex align-items-center justify-content-between border-bottom border-dark pb-3 mb-5 mb-sm-3">
                        <div>
                            <p class="fs-4 fw-bolder mb-0">
                                <span data-i18n="title">會員登入</span>
                                <span class="mx-2">｜</span>
                                <a
                                    href="#"
                                    id="openBindRegister"
                                    class="link-primary fw-bolder"
                                    data-i18n="register">新會員綁定註冊</a>
                            </p>
                        </div>

                        <!-- Zalo 登入按鈕   d-inline-flex -->
                        <button
                            type="button"
                            class="btn btn-outline-primary align-items-center gap-2"
                            id="btnZaloLogin"
                            onclick="zaloLogin()"
                            aria-label="Login with Zalo"
                            style="display: none">
                            <img src="images/zalo.png" alt="Zalo" class="icon-zalo" />
                            <span class="fw-bold" data-i18n="login_with_zalo">使用 Zalo 登入</span>
                        </button>
                    </div>

                    <div class="mb-3">
                        <label for="" class="form-label fs-5 fw-bolder" data-i18n="userid">
                            帳號</label>
                        <asp:TextBox
                            ID="Account"
                            runat="server"
                            class="form-control fs-5"
                            data-i18n="[placeholder]enterAccount"
                            placeholder="請輸入帳號"></asp:TextBox>
                        <%--<input
                type="text"
                id="Account"
                name="Account"
                data-i18n="[placeholder]enterAccount"
                placeholder="請輸入帳號"
              />--%>
                    </div>
                    <div class="mb-3">
                        <label
                            for=""
                            class="form-label fs-5 fw-bolder"
                            data-i18n="password">
                            密碼</label>
                        <asp:TextBox
                            ID="Password"
                            runat="server"
                            class="form-control fs-5"
                            data-i18n="[placeholder]enterPassword"
                            TextMode="Password"></asp:TextBox>
                        <%--<input
                type="password"
                id="Password"
                name="password"
                class="form-control fs-5"
                data-i18n="[placeholder]enterPassword"
                placeholder="請輸入密碼"
              />--%>
                    </div>
                    <div class="mb-5 mb-sm-3">
                        <label
                            for=""
                            class="form-label fs-5 fw-bolder"
                            data-i18n="validatecode">
                            驗證碼</label>
                        <div class="position-relative">
                            <input
                                type="text"
                                class="form-control fs-5"
                                id=""
                                name=""
                                data-i18n="[placeholder]entervalidcode"
                                placeholder="請輸入驗證碼" />
                            <div class="verify-img">
                                <a
                                    href="javascript:void(0)"
                                    title="更換驗證碼"
                                    onclick="Change_ValidateCode();">
                                    <img
                                        id="capthcha_img"
                                        alt="驗證碼"
                                        src="ValidateCode.aspx?d=Now.ToString('yyyyMMddHHmmss')"
                                        height="40" />
                                </a>
                            </div>
                        </div>
                    </div>

                    <div>
                        <label
                            for=""
                            class="form-label fs-5 fw-bolder"
                            data-i18n="multilanguge">
                            Language</label>
                        <div>
                            <select id="languageSelect" class="form-control fs-5">
                                <option value="zh" selected>中文</option>
                                <option value="en">English</option>
                                <option value="vi">Vietnamese</option>
                            </select>
                        </div>
                    </div>

                    <div class="mb-3 mt-3">
                        <%--<asp:CheckBox
                ID="Remember"
                data-i18n="savelogin"
                runat="server"
                Text="記住帳號密碼"
              />--%>
                        <asp:CheckBox ID="Remember" runat="server" />
                        <label for="Remember" data-i18n="savelogin">記住帳號密碼</label>
                    </div>

                    <div class="mt-5 mt-sm-3">
                        <%--<asp:Button
                ID="btn_login"
                runat="server"
                data-i18n="login"
                Text="登入"
                CssClass="btn btn-light btn-brown fs-5 fw-bolder"
                OnClick="btn_login_Click"
              />--%>
                        <button
                            type="submit"
                            name="btn_login"
                            value="login"
                            class="btn btn-light btn-brown fs-5 fw-bolder">
                            <span data-i18n="login">登入</span>
                        </button>
                    </div>

                    <div class="mt-5 mt-sm-3">
                        <%--<asp:Button
                ID="btn_loginline"
                runat="server"
                data-i18n="login"
                Text="登入"
                CssClass="btn btn-light btn-brown fs-5 fw-bolder"
                OnClick="btn_login_Click"
              />--%> <%--<button
                type="submit"
                name="btn_loginline"
                value="login"
                class="btn btn-light btn-brown fs-5 fw-bolder"
              >
                <span data-i18n="linelogin">Line登入</span></button
              >--%>
                        <asp:Button
                            ID="btn_loginline"
                            runat="server"
                            CssClass="btn btn-line fs-5 fw-bolder"
                            Text="Line登入"
                            data-i18n="linelogin"
                            OnClick="btnLineLogin_Click"
                            Style="display: none" />
                    </div>

                    <uc1:WUC_Footer runat="server" ID="WUC_Footer" />
                </div>
            </div>
        </div>

        <!-- ===== 綁定註冊 Modal ===== -->
        <div
            class="modal fade"
            id="bindRegisterModal"
            tabindex="-1"
            aria-labelledby="bindRegisterLabel"
            aria-hidden="true"
            data-bs-backdrop="static"
            data-bs-keyboard="false">
            <div class="modal-dialog modal-dialog-centered modal-lg">
                <div class="modal-content reg-modal">
                    <!-- 頂部：Tabs + 關閉 -->
                    <div class="modal-header reg-modal-header">
                        <ul
                            class="nav nav-tabs card-header-tabs flex-nowrap me-2 reg-tabs"
                            id="regTabs"
                            role="tablist">
                            <li class="nav-item" role="presentation">
                                <button
                                    class="nav-link active js-nav"
                                    id="tab-line"
                                    data-bs-toggle="tab"
                                    data-bs-target="#pane-line"
                                    type="button"
                                    role="tab"
                                    aria-controls="pane-line"
                                    aria-selected="true"
                                    data-code="THR_LIN">
                                    LINE註冊
                                </button>
                            </li>
                            <li class="nav-item" role="presentation">
                                <button
                                    class="nav-link js-nav"
                                    id="tab-zalo"
                                    data-bs-toggle="tab"
                                    data-bs-target="#pane-zalo"
                                    type="button"
                                    role="tab"
                                    aria-controls="pane-zalo"
                                    aria-selected="false"
                                    data-i18n="res_zalo"
                                    data-code="THR_ZAL">
                                    Zalo註冊
                                </button>
                            </li>
                            <li class="nav-item" role="presentation">
                                <button
                                    class="nav-link js-nav"
                                    id="tab-google"
                                    data-bs-toggle="tab"
                                    data-bs-target="#pane-google"
                                    type="button"
                                    role="tab"
                                    aria-controls="pane-google"
                                    aria-selected="false">
                                    Google註冊
                                </button>
                            </li>
                        </ul>

                        <button
                            type="button"
                            class="btn-close"
                            data-bs-dismiss="modal"
                            aria-label="關閉">
                        </button>
                    </div>

                    <!-- 內文 -->
                    <div class="modal-body reg-modal-body">
                        <div class="tab-content" id="regTabsContent">
                            <!-- LINE -->
                            <div
                                class="tab-pane fade show active"
                                id="pane-line"
                                role="tabpanel"
                                aria-labelledby="tab-line">
                                <div class="reg-pane">
                                    <p class="text-center mb-3">掃描 QRcode 註冊</p>
                                    <div class="qr-wrap">
                                        <img
                                            id="imgLineQR"
                                            runat="server"
                                            alt="LINE 註冊 QR"
                                            class="img-fluid qr-img" />
                                    </div>

                                    <div class="mt-3">
                                        <label class="form-label fw-bold d-block text-center">
                                            註冊網址</label>
                                        <div class="input-group">
                                            <asp:TextBox
                                                ID="txtLineUrl"
                                                runat="server"
                                                CssClass="form-control"
                                                ReadOnly="true"
                                                Text="test"></asp:TextBox>
                                            <%--<input
                          type="text"
                          id="txtLineUrl"
                          class="form-control"
                          readonly
                          value="https://example.com/line/register"
                        />--%>
                                            <button
                                                type="button"
                                                class="btn btn-secondary"
                                                data-copy="#txtLineUrl">
                                                複製
                                            </button>
                                        </div>
                                    </div>
                                </div>
                            </div>

                            <!-- Zalo -->
                            <div
                                class="tab-pane fade"
                                id="pane-zalo"
                                role="tabpanel"
                                aria-labelledby="tab-zalo">
                                <div class="reg-pane">
                                    <p class="text-center mb-3" data-i18n="zaloqr">
                                        掃描 QRcode 註冊
                                    </p>
                                    <div class="qr-wrap">
                                        <%--<img
                        id="imgZaloQR"
                        runat="server"
                        alt="Zalo 註冊 QR"
                        class="img-fluid qr-img"
                      />--%>
                                        <div id="qrCodeContainer"></div>
                                    </div>

                                    <div class="mt-3">
                                        <label
                                            class="form-label fw-bold d-block text-center"
                                            data-i18n="url">
                                            註冊網址</label>
                                        <div class="input-group">
                                            <%--<input
                          type="text"
                          id="txtZaloUrl"
                          class="form-control"
                          readonly
                          value="https://example.com/zalo/register"
                        />--%>
                                            <asp:TextBox
                                                ID="txtZaloUrl"
                                                runat="server"
                                                CssClass="form-control"
                                                ReadOnly="true"
                                                Text="test"></asp:TextBox>

                                            <button
                                                type="button"
                                                class="btn btn-secondary"
                                                data-copy="#txtZaloUrl"
                                                data-i18n="copy">
                                                複製
                                            </button>
                                        </div>
                                    </div>
                                </div>
                            </div>

                            <!-- Google -->
                            <div
                                class="tab-pane fade"
                                id="pane-google"
                                role="tabpanel"
                                aria-labelledby="tab-google">
                                <div class="reg-pane">
                                    <p class="text-center mb-3">使用 Google 帳號註冊</p>

                                    <div class="qr-wrap">
                                        <img
                                            id="imgGoogleQR"
                                            runat="server"
                                            alt="Google 註冊 QR"
                                            class="img-fluid qr-img" />
                                    </div>

                                    <div class="mt-3">
                                        <label class="form-label fw-bold d-block text-center">
                                            註冊網址</label>
                                        <div class="input-group">
                                            <input
                                                type="text"
                                                id="txtGoogleUrl"
                                                class="form-control"
                                                readonly
                                                value="https://example.com/google/register" />
                                            <button
                                                type="button"
                                                class="btn btn-secondary"
                                                data-copy="#txtGoogleUrl">
                                                複製
                                            </button>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                        <!-- /tab-content -->
                    </div>
                    <!-- /modal-body -->
                </div>
            </div>
        </div>
    </form>
</body>
</html>

<uc1:WUC_BottomJs runat="server" ID="WUC_BottomJs" />


<%-- validate code --%>
<script type="text/javascript">
    function Change_ValidateCode() {
        var maxNum = 10000;
        var minNum = 100;
        var n = Math.floor(Math.random() * (maxNum - minNum + 1)) + minNum;
        document.getElementById("capthcha_img").src = "ValidateCode.aspx?sd=" + n;
    }
</script>

<%-- change language --%>
<script>
    i18next.use(i18nextHttpBackend).init(
        {
            lng: $("#languageSelect").val(),
            debug: true,
            fallbackLng: "en", // nếu không tìm thấy thì dùng en
            backend: {
                //resources
                loadPath: "locales/{{lng}}/login.json", // đường dẫn file
            },
        },
        function (err, t) {
            jqueryI18next.init(i18next, $);
            updateContent();
            var initialLang = $("#languageSelect").val();
            document.cookie =
                "lang=" + initialLang + "; path=/; max-age=" + 60 * 60 * 24 * 30;

            // ⭐ TẠO QR CODE LẦN ĐẦU
            updateZaloUrlWithLang(initialLang);
        }
    );

    function updateContent() {
        $("[data-i18n]").localize();
        //$('strong[data-i18n="greeting"]').text(i18next.t('greeting', { name: 'User' }));
        $("#btn_loginline").val(i18next.t("linelogin"));
        updateLanguageLabel();
    }

    $("#languageSelect").on("change", function () {
        //i18next.changeLanguage($(this).val(), updateContent);
        var selectedLang = $(this).val();
        i18next.changeLanguage(selectedLang, updateContent);

        // 🔹 Lưu ngôn ngữ vào cookie, ví dụ tồn tại 30 ngày
        document.cookie =
            "lang=" + selectedLang + "; path=/; max-age=" + 60 * 60 * 24 * 30;

        // ⭐ CẬP NHẬT URL TRONG TEXTBOX ZALO NGAY LẬP TỨC
        updateZaloUrlWithLang(selectedLang);
    });





    // ⭐ THÊM HÀM NÀY
    function updateZaloUrlWithLang(lang) {

        //var baseUrl = "https://398d-2402-800-6388-d9b7-849b-937f-f6bc-2bc4.ngrok-free.app/MemberBindRegister.aspx?Cate=Zalo";

        var baseA = '<%= System.Configuration.ConfigurationManager.AppSettings["BasePublicUrl"] %>';
        var baseUrl = baseA + "MemberBindRegister.aspx?Cate=Zalo";



        var newUrl = baseUrl + "&lang=" + lang;

        // Cập nhật textbox
        var txtZaloUrl = document.getElementById("<%= txtZaloUrl.ClientID %>");
        if (txtZaloUrl) {
            txtZaloUrl.value = newUrl;
        }

        // ⭐ TẠO LẠI QR CODE
        var qrContainer = document.getElementById("qrCodeContainer");
        if (qrContainer) {
            qrContainer.innerHTML = ""; // Xóa QR cũ
            new QRCode(qrContainer, {
                text: newUrl,
                width: 200,
                height: 200,
            });
        }
    }

    function updateLanguageLabel() {
        var lng = i18next.language; // ví dụ: 'en' hoặc 'zh'

        // Tùy ngôn ngữ hiện tại, hiển thị tên phù hợp
        var labelText = "";
        switch (lng) {
            case "en":
                labelText = "Language: English";
                break;
            case "zh":
                labelText = "語言：中文";
                break;
            //case 'vi':
            //    labelText = 'Ngôn ngữ: Tiếng Việt';
            //    break;
            default:
                labelText = "Language: " + lng;
        }

        $("#currentLanguageLabel").text(labelText);
    }
</script>

<%--login zalo--%>
<script>
    // Lấy ReturnUrl từ URL hiện tại của trang login
    const urlParams = new URLSearchParams(window.location.search);

    // Nếu URL có ?ReturnUrl=xxxx → lấy
    let currentReturnUrl = urlParams.get("ReturnUrl") || "";

    // Nếu không có → fallback về dashboard hoặc giữ rỗng tùy nhu cầu
    if (!currentReturnUrl) {
        //currentReturnUrl = "/bpm/dashboard.aspx"; // nếu muốn mặc định
        currentReturnUrl = "";
    }

    console.log("DEBUG ReturnUrl:", currentReturnUrl);

    function zaloLogin() {
        window.location =
            "login.aspx?zalo=login&ReturnUrl=" + encodeURIComponent(currentReturnUrl);
    }
</script>

<!-- 登入開窗 & Xử lý Ẩn/Hiện Tab động -->
<script>
    // ===== Helper lấy ngôn ngữ từ cookie =====
    function getLang() {
        const match = document.cookie.match(/(?:^|;\s*)lang=([^;]+)/);
        return match ? match[1].toLowerCase() : "en";
    }

    function showNoRegisterAlert() {
        const lang = getLang();

        let msg =
            "Hiện tại chưa có cổng đăng ký nào được mở. Vui lòng quay lại sau!";

        if (lang.startsWith("en")) {
            msg =
                "No registration platform is currently available. Please try again later!";
        } else if (lang.startsWith("zh")) {
            msg = "目前尚未開放任何註冊管道，請稍後再試！";
        }

        alert(msg);
    }
    // 開窗
    document
        .getElementById("openBindRegister")
        .addEventListener("click", function (e) {
            e.preventDefault();
            // var modal = new bootstrap.Modal(
            //   document.getElementById("bindRegisterModal")
            // );
            // modal.show();

            // ============================================================
            // LOGIC MỚI: KIỂM TRA VÀ ẨN HIỆN TAB DỰA TRÊN DB
            // ============================================================

            // Gọi AJAX lên Server để lấy dữ liệu mới nhất
            $.ajax({
                type: "POST",
                url: "login.aspx/GetActivePlatformsRealtime",
                data: "{}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (response) {
                    // 1. Lấy danh sách Code từ Server: ["THR_LIN", "THR_ZAL"]
                    var activeCodes = JSON.parse(response.d);
                    console.log("Active Codes:", activeCodes);

                    // 2. Lấy tất cả các nút Tab có class .js-nav (Class này bạn phải chắc chắn có trong HTML nhé)
                    var allTabs = document.querySelectorAll(".reg-tabs .js-nav");

                    var firstVisibleTab = null;
                    var hasAnyActive = false;

                    // 3. Quét và so sánh
                    allTabs.forEach(function (tabButton) {
                        // Lấy mã từ HTML
                        var htmlCode = tabButton.getAttribute("data-code");

                        // Lấy thẻ li cha để ẩn/hiện
                        var parentLi = tabButton.closest(".nav-item");

                        if (htmlCode) {
                            // Chuẩn hóa về chữ hoa để so sánh cho chắc ăn
                            if (activeCodes.includes(htmlCode.toUpperCase())) {
                                // ==> KHỚP: Hiện
                                if (parentLi) parentLi.style.display = "";
                                if (!firstVisibleTab) firstVisibleTab = tabButton;
                                hasAnyActive = true;
                            } else {
                                // ==> KHÔNG KHỚP: Ẩn
                                if (parentLi) parentLi.style.display = "none";
                                tabButton.classList.remove("active");

                                // Ẩn luôn nội dung pane
                                var targetPaneId = tabButton.getAttribute("data-bs-target");
                                var targetPane = document.querySelector(targetPaneId);
                                if (targetPane) targetPane.classList.remove("show", "active");
                            }
                        }
                    });

                    // 4. Mở Modal nếu có ít nhất 1 cái active
                    if (hasAnyActive && firstVisibleTab) {
                        // Xóa active rác (phòng hờ)
                        allTabs.forEach((el) => el.classList.remove("active"));
                        document
                            .querySelectorAll(".tab-content .tab-pane")
                            .forEach((el) => el.classList.remove("show", "active"));

                        // Active tab đầu tiên
                        firstVisibleTab.classList.add("active");
                        var firstPaneId = firstVisibleTab.getAttribute("data-bs-target");
                        var firstPane = document.querySelector(firstPaneId);
                        if (firstPane) firstPane.classList.add("show", "active");

                        var modal = new bootstrap.Modal(
                            document.getElementById("bindRegisterModal")
                        );
                        modal.show();
                    } else {
                        // alert(
                        //   "Hiện tại chưa có cổng đăng ký nào được mở. Vui lòng quay lại sau!"
                        // );
                        // ⭐ ALERT 3 NGÔN NGỮ
                        showNoRegisterAlert();
                    }
                },
                error: function (xhr, status, error) {
                    console.error(xhr.responseText);
                },
            });
        });

    // 複製按鈕
    (function () {
        document.querySelectorAll("[data-copy]").forEach(function (btn) {
            btn.addEventListener("click", function () {
                var sel = btn.getAttribute("data-copy");
                var el = document.querySelector(sel);
                if (!el) return;

                // 優先 Clipboard API
                var text = el.value || el.innerText || "";
                if (navigator.clipboard && navigator.clipboard.writeText) {
                    navigator.clipboard.writeText(text).then(function () {
                        btn.innerText = "已複製";
                        setTimeout(function () {
                            btn.innerText = "複製";
                        }, 1200);
                    });
                } else {
                    // 備援
                    el.select();
                    document.execCommand("copy");
                    btn.innerText = "已複製";
                    setTimeout(function () {
                        btn.innerText = "複製";
                    }, 1200);
                }
            });
        });
    })();
</script>

<%-- Show/Hide Login zalo | Change when reload --%>
<!-- <script>
  // Chạy hàm này khi trang tải xong
  $(document).ready(function () {
    ShowZaloButtonOnly();
  });

  function ShowZaloButtonOnly() {
    $.ajax({
      type: "POST",
      url: "login.aspx/CheckZaloActive", // Gọi hàm C# mới viết ở trên
      data: "{}",
      contentType: "application/json; charset=utf-8",
      dataType: "json",
      success: function (response) {
        // response.d trả về true hoặc false
        if (response.d === true) {
          // Nếu active: Hiện nút
          // Dùng 'inline-flex' để giữ icon và chữ thẳng hàng đẹp
          $("#btnZaloLogin").css("display", "inline-flex");
        } else {
          // Nếu không active: Ẩn nút
          $("#btnZaloLogin").hide();
        }
      },
      error: function (xhr, status, error) {
        console.log("Error checking Zalo status");
        // Lỗi thì ẩn nút luôn cho an toàn
        $("#btnZaloLogin").hide();
      },
    });
  }
</script> -->

<%-- Show/Hide Login zalo | Change realtime--%>
<script>
    // Biến lưu trạng thái hiện tại để tránh nháy giao diện không cần thiết
    var currentZaloState = null;

    $(document).ready(function () {
        // 1. Gọi ngay lập tức khi vừa vào trang
        ShowZaloButtonOnly();

        // 2. Thiết lập bộ đếm thời gian: Cứ 3 giây (3000ms) gọi lại hàm này 1 lần
        setInterval(function () {
            ShowZaloButtonOnly();
        }, 3000);
    });

    function ShowZaloButtonOnly() {
        $.ajax({
            type: "POST",
            url: "login.aspx/CheckZaloActive",
            data: "{}",
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (response) {
                var isActive = response.d; // true hoặc false

                // CHỈ cập nhật giao diện nếu trạng thái thay đổi (để tối ưu hiệu năng)
                if (currentZaloState !== isActive) {
                    currentZaloState = isActive; // Cập nhật trạng thái mới

                    if (isActive === true) {
                        // Nếu Server bật -> Hiện nút (FadeIn cho mượt)
                        $("#btnZaloLogin").css("display", "inline-flex").hide().fadeIn(300);
                    } else {
                        // Nếu Server tắt -> Ẩn nút (FadeOut cho mượt)
                        $("#btnZaloLogin").fadeOut(300, function () {
                            $(this).hide(); // Đảm bảo ẩn hẳn
                        });
                    }
                    console.log("Zalo status changed to: " + isActive);
                }
            },
            error: function (xhr, status, error) {
                // Nếu lỗi kết nối (ví dụ server stop), tạm thời ẩn nút
                if (currentZaloState !== false) {
                    $("#btnZaloLogin").hide();
                    currentZaloState = false;
                }
            },
        });
    }
</script>

<%-- Show/Hide Login Line | Change realtime--%>
<script>
    // Biến lưu trạng thái hiện tại để tránh nháy giao diện không cần thiết
    var currentLineState = null;

    $(document).ready(function () {
        // 1. Gọi ngay lập tức khi vừa vào trang
        ShowLineButtonOnly();

        // 2. Thiết lập bộ đếm thời gian: Cứ 3 giây (3000ms) gọi lại hàm này 1 lần
        setInterval(function () {
            ShowLineButtonOnly();
        }, 3000);
    });

    function ShowLineButtonOnly() {
        $.ajax({
            type: "POST",
            url: "login.aspx/CheckLineActive",
            data: "{}",
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (response) {
                var isActive = response.d; // true hoặc false

                // CHỈ cập nhật giao diện nếu trạng thái thay đổi (để tối ưu hiệu năng)
                if (currentLineState !== isActive) {
                    currentLineState = isActive; // Cập nhật trạng thái mới

                    if (isActive === true) {
                        // Nếu Server bật -> Hiện nút (FadeIn cho mượt)
                        $("#btn_loginline")
                            .css("display", "inline-flex")
                            .hide()
                            .fadeIn(300);
                    } else {
                        // Nếu Server tắt -> Ẩn nút (FadeOut cho mượt)
                        $("#btn_loginline").fadeOut(300, function () {
                            $(this).hide(); // Đảm bảo ẩn hẳn
                        });
                    }
                    console.log("Line status changed to: " + isActive);
                }
            },
            error: function (xhr, status, error) {
                // Nếu lỗi kết nối (ví dụ server stop), tạm thời ẩn nút
                if (currentLineState !== false) {
                    $("#btn_loginline").hide();
                    currentLineState = false;
                }
            },
        });
    }
</script>
