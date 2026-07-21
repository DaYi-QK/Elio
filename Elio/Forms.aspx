<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Forms.aspx.cs" Inherits="Forms" %>

<%@ Register Src="~/WUC_Style.ascx" TagPrefix="uc1" TagName="WUC_Style" %>
<%@ Register Src="~/WUC_BottomJs.ascx" TagPrefix="uc1" TagName="WUC_BottomJs" %>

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
        .flex-body span {
            flex: 0 0 85px;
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
                            <div class="container-fluid h-100 d-flex flex-column">

                                <div class="d-flex flex-row mb-3 custom-btn-group">
                                    <div class="pe-2">
                                        <asp:LinkButton ID="btn_add" runat="server" OnClick="Insert" class="btn btn-outline-secondary">
                                            <img src="images/browse-b.png" width="20" /><span data-i18n="new">新增</span>
                                        </asp:LinkButton>
                                    </div>
                                    <div class="pe-2">
                                        <button type="button" id="btn_back" class="btn btn-outline-secondary">
                                            <img src="images/browse-b.png" width="20" /><span data-i18n="browse">瀏覽</span>
                                        </button>
                                    </div>
                                    <div class="pe-2">
                                        <button type="button" id="btn_refresh" class="btn btn-outline-secondary">
                                            <img src="images/sync.png" width="20" /><span data-i18n="reorganize">重整</span>
                                        </button>
                                    </div>
                                </div>

                                <div class="row">
                                    <div class="col-md-6 mb-10 flex-body">
                                        <asp:Label ID="Label1" runat="server" data-i18n="doc_type">單別</asp:Label>
                                        <asp:TextBox ID="Forms_Name" CssClass="form-control form-control-sm" runat="server"></asp:TextBox>
                                    </div>
                                   <div class="col-md-6 mb-10 flex-body">
                                        <asp:Label ID="Label2" runat="server" data-i18n="table_name">資料表名稱</asp:Label>
                                        <asp:TextBox ID="Forms_Table" CssClass="form-control form-control-sm" runat="server"></asp:TextBox>
                                    </div>
                                </div>

                                <!-- Language: zh - vi - en -->
                                <div class="row">
                                    <div class="col-md-6 mb-10 flex-body">
                                        <asp:Label ID="Label5" runat="server" data-i18n="itemname_en">Tên EN</asp:Label>
                                        <asp:TextBox ID="FName_en" CssClass="form-control form-control-sm" runat="server"></asp:TextBox>
                                    </div>
                                    <div class="col-md-6 mb-10 flex-body">
                                        <asp:Label ID="Label6" runat="server" data-i18n="itemname_vi">Tên VI</asp:Label>
                                        <asp:TextBox ID="FName_vi" CssClass="form-control form-control-sm" runat="server"></asp:TextBox>
                                    </div>
                                </div>

                                <div class="row">
                                    <div class="col-md-6 mb-10 flex-body">
                                        <asp:Label ID="Label3" runat="server" data-i18n="main_category">主目錄類別</asp:Label>
                                        <asp:DropDownList ID="Category1" CssClass="form-select form-select-sm d-inline-block" runat="server" AutoPostBack="True" OnSelectedIndexChanged="Category1_SelectedIndexChanged"></asp:DropDownList>
                                    </div>

                                    <div class="col-md-6 mb-10 flex-body">
                                        <asp:Label ID="Label4" runat="server" data-i18n="sub_category">次目錄類別</asp:Label>
                                        <asp:DropDownList ID="Category2" CssClass="form-select form-select-sm d-inline-block" runat="server"></asp:DropDownList>
                                    </div>
                                </div>

                                

                                <div class="row">
                                    <div class="col-md-6 mb-10">
                                        <%--<asp:CheckBox ID="PermOn" Text="預設開啟所有使用者權限" runat="server" data-i18n="checkbox"/>--%>
                                        <asp:CheckBox ID="PermOn" runat="server"/>
                                        <span data-i18n="checkbox">預設開啟所有使用者權限</span>
                                    </div>
                                </div>

                                <div class="col-md-3 align-self-center text-end mb-2">
                                </div>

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

<script>
    //返回自訂表單列表
    $('#btn_back').click(function () {
        window.location.href = "TemplateFields_List.aspx";
    });

    //畫面重整
    $('#btn_refresh').click(function () {
        document.location.reload();
    });
</script>


<%--multi language--%>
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
                loadPath: 'locales/{{lng}}/Forms.json'
            }
        }, function (err, t) {
            jqueryI18next.init(i18next, $);
            console.log("i18next current lang:", i18next.language); // ✅ Đặt ở đây
            updateContent(); // dịch toàn trang + cập nhật label
        });

    function updateContent() {
        $('[data-i18n]').localize();
        $('#PermOn').val(i18next.t('checkbox'));  // áp dụng JSON giữ nguyên asp:Button
    }
</script>
<%--multi language--%>


<!-- Auto fill dk_ in front -->
<script>
    const txtInput = document.getElementById('<%= Forms_Table.ClientID %>');
    const prefix = 'dk_';

    // Set giá trị ban đầu
    //txtInput.value = prefix;

    // Chỉ set prefix nếu textbox rỗng (trang Add)
    if (txtInput.value === '') {
        txtInput.value = prefix;
    }

    // Đặt con trỏ sau prefix
    txtInput.addEventListener('focus', function () {
        if (this.selectionStart < prefix.length) {
            this.setSelectionRange(prefix.length, prefix.length);
        }
    });

    // Ngăn xóa prefix
    txtInput.addEventListener('keydown', function (e) {
        const pos = this.selectionStart;
        const value = this.value;

        // Ngăn xóa khi ở vị trí prefix
        if ((e.key === 'Backspace' && pos <= prefix.length) ||
            (e.key === 'Delete' && pos < prefix.length)) {
            e.preventDefault();
        }
    });

    // Kiểm tra lại sau mỗi thay đổi
    txtInput.addEventListener('input', function () {
        if (!this.value.startsWith(prefix)) {
            this.value = prefix;
            this.setSelectionRange(prefix.length, prefix.length);
        }
    });
</script>