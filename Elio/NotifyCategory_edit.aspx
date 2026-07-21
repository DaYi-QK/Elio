<%@ Page Language="C#" AutoEventWireup="true" CodeFile="NotifyCategory_edit.aspx.cs" Inherits="NotifyCategory_edit" %>

<%@ Register Src="~/WUC_Style.ascx" TagPrefix="uc1" TagName="WUC_Style" %>
<%@ Register Src="~/WUC_BottomJs.ascx" TagPrefix="uc1" TagName="WUC_BottomJs" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title>奧林巴斯 - 編輯公告分類</title>
    <uc1:WUC_Style runat="server" ID="WUC_Style" />

    <%-- i18n --%>
    <script src="https://unpkg.com/jquery@3.6.0/dist/jquery.min.js"></script>
    <script src="https://unpkg.com/i18next@21.6.14/i18next.min.js"></script>
    <script src="https://unpkg.com/jquery-i18next@1.2.1/dist/umd/jquery-i18next.min.js"></script>
    <script src="https://unpkg.com/i18next-http-backend@1.4.5/i18nextHttpBackend.min.js"></script>

    <link rel="stylesheet" href="https://maxcdn.bootstrapcdn.com/bootstrap/3.4.1/css/bootstrap.min.css" />
    <script src="https://kit.fontawesome.com/9a5346670e.js" crossorigin="anonymous"></script>

    <style>
        /* Toàn bộ CSS của bạn giữ nguyên */
        .add-form-content { background-color: transparent; font-family: 'Microsoft JhengHei', '微軟正黑體', sans-serif; margin-top: -30px; }
        .page-header { color: #5f5f5f; font-size: 22px; font-weight: bold; margin-bottom: 20px; padding-top: 10px; display: flex; align-items: center; background-color: #d3d7e0; padding-left:20px; }
        .page-header::before { content: '»'; font-family: 'Times New Roman', Times, serif; font-size: 28px; margin-right: 10px; color: #888; }
        .form-container { background-color: transparent; min-height: 500px; }
        .form-top-bar { display: flex; justify-content: space-between; align-items: center; padding: 10px 20px; background-color: transparent; border-bottom: 1px solid #dcdcdc; }
        .status-control { display: flex; align-items: center; gap: 15px; font-size: 16px; color: #5f5f5f; font-weight: bold; }
        .btn-save { padding: 8px 25px; background-color: blue; border: 1px solid #c9bbae; border-radius: 4px; color: white; font-weight: bold; font-size: 15px; cursor: pointer; transition: background-color 0.2s; }
        .btn-save:hover { background-color: blue;color: white; }
        .form-body { padding: 25px; }
        .form-row { display: flex; gap: 20px; margin-bottom: 20px; }
        .form-group { display: flex; align-items: center; flex: 1; }
        .form-group.full-width { flex-basis: 100%; }
        .form-group label { flex: 0 0 120px; text-align: left; margin-right: 15px; color: #5f5f5f; font-size: 15px; }
        .form-group .required { color: red; margin-left: 4px; }
        .input-wrapper { flex: 1; }
        .input-wrapper input[type="text"] { width: 100%; padding: 10px 12px; border: 1px solid #ccc; border-radius: 4px; font-size: 15px; box-sizing: border-box; }
        
        /* Style cho ô ReadOnly */
        .readonly-input { background-color: #eeeeee; cursor: not-allowed; }
        
        /* Toggle Switch CSS */
        .toggle-switch { position: relative; display: inline-block; width: 50px; height: 24px; }
        .toggle-switch input[type="checkbox"] { opacity: 0; width: 0; height: 0; }
        .slider { position: absolute; cursor: pointer; top: 0; left: 0; right: 0; bottom: 0; background-color: #ccc; transition: .4s; border-radius: 24px; }
        .slider:before { position: absolute; content: ""; height: 18px; width: 18px; left: 3px; bottom: 3px; background-color: white; transition: .4s; border-radius: 50%; }
        input:checked + .slider { background-color: #4CAF50; }
        input:checked + .slider:before { transform: translateX(26px); }

        /*
 css cho textbox sort*/
.readonly-input {
    background-color: #eeeeee;
    cursor: not-allowed;
}
    </style>
</head>
<body>
<form id="form1" runat="server">
    <div class="h-100 d-flex flex-column custom-wrap">
        <article class="wrapper">
            <div class="wrap-right">
                <div class="card cards card-inner">
                    <div class="card-body p-0">
                        <div class="container-fluid">
                            <div class="add-form-content">
                                <!-- Tiêu đề trang -->
                                <header class="page-header" data-i18n="newnotify">
                                    公告分類設定編輯
                                </header>

                                <!-- Container của Form -->
                                <div class="form-container">
                                    <div class="form-top-bar">
                                        <div class="status-control">
                                            <asp:Label ID="lblStatus" runat="server" AssociatedControlID="chkStatus" data-i18n="status">公告分類</asp:Label>
                                            <label class="toggle-switch">
                                                <asp:CheckBox ID="chkStatus" runat="server" />
                                                <span class="slider"></span>
                                            </label>
                                        </div>
                                        <div>
                                            <a href="NotifyCategory.aspx" class="btn-save" style="background-color:#e6dcd3; color: #5f5f5f" data-i18n="return">返回列表</a>
                                            <asp:Button ID="btnSave" runat="server" Text="存檔" CssClass="btn-save" OnClick="btnSave_Click" OnClientClick="return validateForm();" />
                                        </div>
                                    </div>

                                    <!-- Nội dung chính của form -->
                                    <div class="form-body">
                                        <!-- Hàng 1: Mã loại & Thứ tự -->
                                        <div class="form-row">
                                            <div class="form-group">
                                                <label><span data-i18n="typecode">分類代號</span> <span class="required">*</span></label>
                                                <div class="input-wrapper">
                                                    <asp:TextBox ID="txtCategoryCode" runat="server" required="true" MaxLength="10"></asp:TextBox>
                                                </div>
                                            </div>
                                            <div class="form-group">
                                                <label style="text-align:right;" data-i18n="sort">順序</label>
                                                <div class="input-wrapper">
                                                    <asp:TextBox ID="txtSortOrder" runat="server"></asp:TextBox>
                                                    <%--<asp:TextBox ID="txtSortOrder" runat="server" ReadOnly="true" CssClass="readonly-input"></asp:TextBox>--%>
                                                </div>
                                            </div>
                                        </div>

                                        <!-- Hàng 2: Tên loại -->
                                        <div class="form-row">
                                            <div class="form-group full-width">
                                                <label><span data-i18n="titlename">分類名稱(標題)</span> <span class="required">*</span></label>
                                                <div class="input-wrapper">
                                                    <asp:TextBox ID="txtCategoryName" runat="server" required="true"></asp:TextBox>
                                                </div>
                                            </div>
                                        </div>


                                        <!-- Hàng 3: Phòng ban - Department -->
                                        <div class="form-row">
                                            <div class="form-group">
                                                <label for="departmentname">
                                                    <span data-i18n="department">Department</span>
                                                </label>
                                                <div class="input-wrapper">
                                                    <asp:DropDownList ID="ddlDeparment" runat="server" CssClass="form-control" Style="width: 15%; height: 40px; cursor: pointer">
                                                    </asp:DropDownList>
                                                </div>

                                            </div>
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

<uc1:WUC_BottomJs runat="server" ID="WUC_BottomJs" />
<script src="https://maxcdn.bootstrapcdn.com/bootstrap/3.4.1/js/bootstrap.min.js"></script>

<script type="text/javascript">
    function validateForm() {
        var categoryCodeId = '<%= txtCategoryCode.ClientID %>';
        var categoryNameId = '<%= txtCategoryName.ClientID %>';

        var categoryCode = document.getElementById(categoryCodeId).value.trim();
        var categoryName = document.getElementById(categoryNameId).value.trim();

        if (categoryCode === "") {
            alert("請輸入分類代號");
            document.getElementById(categoryCodeId).focus();
            return false;
        }
        if (categoryName === "") {
            alert("請輸入分類名稱");
            document.getElementById(categoryNameId).focus();
            return false;
        }

        return true;
    }
</script>

<%-- i18n script giữ nguyên --%>
<script>
    function getCookie(name) {
        var m = document.cookie.match(new RegExp('(^| )' + name + '=([^;]+)')); return m ? m[2] : null;
    }
    var savedLang = getCookie("lang") || "en";
    i18next.use(i18nextHttpBackend).init({
        lng: savedLang, debug: true, fallbackLng: 'en',
        backend: { loadPath: 'locales/{{lng}}/NotifyCategory_edit.json' }
    }, function () {
        jqueryI18next.init(i18next, $);
        updateContent();
    });
    function updateContent() {
        $('[data-i18n]').localize();
        $('#btnSave').val(i18next.t('save'));
    }
</script>
</body>
</html>