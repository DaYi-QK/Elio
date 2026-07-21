<%@ Page Language="C#" AutoEventWireup="true" CodeFile="register.aspx.cs" Inherits="register" %>

<%@ Register Src="~/WUC_Style.ascx" TagPrefix="uc1" TagName="WUC_Style" %>
<%@ Register Src="~/WUC_BottomJs.ascx" TagPrefix="uc1" TagName="WUC_BottomJs" %>
<%@ Register Src="~/WUC_Footer.ascx" TagPrefix="uc1" TagName="WUC_Footer" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title>EIP簽核</title>
    <uc1:WUC_Style runat="server" ID="WUC_Style" />

    <%--change language--%>
    <%--<script src="https://unpkg.com/i18next@21.6.14/i18next.min.js"></script>
  <script src="https://unpkg.com/jquery@3.6.0/dist/jquery.min.js"></script>
  <script src="https://unpkg.com/jquery-i18next@1.2.1/dist/umd/jquery-i18next.min.js"></script>
  <script src="https://unpkg.com/i18next-http-backend@1.4.5/i18nextHttpBackend.min.js"></script>--%>
    <%--change language--%>

    <%--icon zalo--%>
    <script src="https://code.iconify.design/3/3.1.0/iconify.min.js"></script>

    <style>
        footer {
            position: relative;
            bottom: -9rem;
            right: 0;
        }

        /*zalo icon*/
        .icon-zalo { width:22px; height:22px; object-fit:contain; border-radius:4px; }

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
                    <%--<p class="fs-4 fw-bolder border-bottom border-dark pb-3 mb-5 mb-sm-3" data-i18n="title">會員登入</p>--%>

                    <div class="d-flex align-items-center justify-content-between border-bottom border-dark pb-3 mb-5 mb-sm-3">
                        <p class="fs-4 fw-bolder mb-0" data-i18n="title">會員登入</p>

                        <!-- Nút Zalo: cùng hàng với tiêu đề -->
                        <!-- ĐỔI id + onclick + text cho đúng ngữ cảnh đăng ký -->
                        <button type="button"
                            class="btn btn-outline-primary d-inline-flex align-items-center gap-2"
                            id="btnZaloRegister"
                            onclick="registerZalo()"
                            aria-label="Register with Zalo">
                            <img src="/images/zalo.png" alt="Zalo" class="icon-zalo">
                            <span class="fw-bold" data-i18n="register_with_zalo">使用 Zalo 註冊</span>
                        </button>


                    </div>

                    <!-- Thông báo -->
        <asp:Label ID="lblMessage" runat="server" CssClass="text-danger fw-bold d-block mb-3" EnableViewState="false"></asp:Label>




                    <div class="mb-3">
                        <label for="" class="form-label fs-5 fw-bolder" data-i18n="userid">帳號</label>
                        <asp:TextBox ID="Account" runat="server" class="form-control fs-5" data-i18n="[placeholder]enterAccount" placeholder="請輸入帳號"></asp:TextBox>
                        <%--<input type="text" id="Account" name="Account" data-i18n="[placeholder]enterAccount" placeholder="請輸入帳號" />--%>

                    </div>
                    <div class="mb-3">
                        <label for="" class="form-label fs-5 fw-bolder" data-i18n="password">密碼</label>
                        <asp:TextBox ID="Password" runat="server" class="form-control fs-5" data-i18n="[placeholder]enterPassword" TextMode="Password"></asp:TextBox>
                        <%--<input type="password" id="Password" name="password" class="form-control fs-5" data-i18n="[placeholder]enterPassword" placeholder="請輸入密碼" />--%>

                    </div>

                    <div class="mb-3">
                        <label for="" class="form-label fs-5 fw-bolder" data-i18n="cfmpassword">密碼</label>
                        <asp:TextBox ID="CfmPassword" runat="server" class="form-control fs-5" data-i18n="[placeholder]cfmPassword" TextMode="Password"></asp:TextBox>
                        <%--<input type="password" id="Password" name="password" class="form-control fs-5" data-i18n="[placeholder]enterPassword" placeholder="請輸入密碼" />--%>
                    </div>

                    <div class="mb-5 mb-sm-3">
                        <label for="" class="form-label fs-5 fw-bolder" data-i18n="validatecode">驗證碼</label>
                        <div class="position-relative">
                            <asp:TextBox ID="Captcha" runat="server" CssClass="form-control fs-5"
                                data-i18n="[placeholder]entervalidcode" placeholder="請輸入驗證碼"></asp:TextBox>

                            <div class="verify-img">
                                <a href="javascript:void(0)" title="更換驗證碼" onclick="Change_ValidateCode();">
                                    <img id="capthcha_img" alt="驗證碼" src="ValidateCode.aspx?d=Now.ToString('yyyyMMddHHmmss')" height="40" />
                                </a>
                            </div>
                        </div>
                    </div>

                    <div>
                         <label for="" class="form-label fs-5 fw-bolder" data-i18n="multilanguge">Language</label>
                         <div>
                             <select id="languageSelect" class="form-control fs-5">
                                 <option value="zh" selected>中文</option>
                                 <option value="en">English</option>
                             </select>
                         </div>
                    </div>


                    <div class="mb-3 mt-3">
                        <%--<asp:CheckBox ID="Remember" data-i18n="savelogin" runat="server" Text="記住帳號密碼"/>--%>
                        <%--<asp:CheckBox ID="Remember" runat="server" />
                        <label for="Remember" data-i18n="savelogin">記住帳號密碼</label>--%>
                    </div>

                    <div class="mt-5 mt-sm-3">
                        <%--<button type="submit" name="btn_login" value="login" class="btn btn-light btn-brown fs-5 fw-bolder">
                                <span data-i18n="login">登入</span>
                            </button>--%>

                        <asp:Button ID="btnRegister" runat="server" CssClass="btn btn-light btn-brown fs-5 fw-bolder"
                      Text="註冊" OnClick="btnRegister_Click" />
                    </div>

                    <uc1:WUC_Footer runat="server" ID="WUC_Footer" />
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

    i18next
        .use(i18nextHttpBackend)
        .init({
        lng: $('#languageSelect').val(),
            debug: true,
            fallbackLng: 'en', // nếu không tìm thấy thì dùng en
            backend: {
                //resources
                loadPath: '/locales/{{lng}}/register.json' // đường dẫn file
            }
    }, function (err, t) {
            jqueryI18next.init(i18next, $);
            updateContent();
            var initialLang = $('#languageSelect').val();
            document.cookie = "lang=" + initialLang + "; path=/; max-age=" + (60 * 60 * 24 * 30);
    });

    function updateContent() {
        $('[data-i18n]').localize();
        $('#btnRegister').val(i18next.t('register'));  // áp dụng JSON giữ nguyên asp:Button

        //$('strong[data-i18n="greeting"]').text(i18next.t('greeting', { name: 'User' }));
        updateLanguageLabel();
    }


    $('#languageSelect').on('change', function () {
        //i18next.changeLanguage($(this).val(), updateContent);
        var selectedLang = $(this).val();
        i18next.changeLanguage(selectedLang, updateContent);

        // 🔹 Lưu ngôn ngữ vào cookie, ví dụ tồn tại 30 ngày
        document.cookie = "lang=" + selectedLang + "; path=/; max-age=" + (60 * 60 * 24 * 30);
    });

    function updateLanguageLabel() {
        var lng = i18next.language; // ví dụ: 'en' hoặc 'zh'

        // Tùy ngôn ngữ hiện tại, hiển thị tên phù hợp
        var labelText = '';
        switch (lng) {
            case 'en':
                labelText = 'Language: English';
                break;
            case 'zh':
                labelText = '語言：中文';
                break;
            //case 'vi':
            //    labelText = 'Ngôn ngữ: Tiếng Việt';
            //    break;
            default:
                labelText = 'Language: ' + lng;
        }

        $('#currentLanguageLabel').text(labelText);
    }

</script>


<%--<script>
    function registerZalo() {
        // gọi StartZaloRegister() ở backend qua query ?zalo=start
        window.location.href = "register.aspx?zalo=start";
    }
</script>--%>

<script>
    // đọc cookie lang để i18n
    function readCookie(name) {
        const m = document.cookie.match(new RegExp('(?:^|; )' + name + '=([^;]*)'));
        return m ? decodeURIComponent(m[1]) : '';
    }

    function registerZalo() {
        var lang = readCookie('lang') || 'en';
        var msg = (lang === 'zh')
            ? '是否使用 Zalo 建立帳號？'
            : 'Do you want using your Zalo account to register?';

        if (confirm(msg)) {
            // người dùng đồng ý → bắt đầu OAuth
            window.location.href = 'register.aspx?zalo=start';
        } else {
            // người dùng không đồng ý → ở lại trang đăng ký
            window.location.href = 'register.aspx';
        }
    }
</script>
