<%@ Page Language="C#" AutoEventWireup="true" CodeFile="NotifyCategory_add.aspx.cs" Inherits="NotifyCategory_add" %>

<%@ Register Src="~/WUC_Style.ascx" TagPrefix="uc1" TagName="WUC_Style" %>
<%@ Register Src="~/WUC_BottomJs.ascx" TagPrefix="uc1" TagName="WUC_BottomJs" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
  <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
  <title>奧林巴斯</title>
  <uc1:WUC_Style runat="server" ID="WUC_Style" />

  <%-- i18n --%>
  <script src="https://unpkg.com/jquery@3.6.0/dist/jquery.min.js"></script>
  <script src="https://unpkg.com/i18next@21.6.14/i18next.min.js"></script>
  <script src="https://unpkg.com/jquery-i18next@1.2.1/dist/umd/jquery-i18next.min.js"></script>
  <script src="https://unpkg.com/i18next-http-backend@1.4.5/i18nextHttpBackend.min.js"></script>

  <link rel="stylesheet" href="https://maxcdn.bootstrapcdn.com/bootstrap/3.4.1/css/bootstrap.min.css">
  <script src="https://kit.fontawesome.com/9a5346670e.js" crossorigin="anonymous"></script>

  <style>
    .flex-body label{flex:0 0 100px;}
  </style>

    <%--/* --- content --- */--%>
    <style>
/* --- Vùng chứa chính --- */
.add-form-content {
    background-color: transparent; /* Màu nền xám nhạt bên ngoài */
    padding: 20px;
    font-family: 'Microsoft JhengHei', '微軟正黑體', sans-serif;
}

/* --- Tiêu đề trang (Tái sử dụng từ các trang trước) --- */
.page-header {
    color: #5f5f5f;
    font-size: 22px;
    font-weight: bold;
    margin-bottom: 20px;
    padding-top: 10px;

    display: flex;
    align-items: center;
    background-color: #d3d7e0;
    padding-left:20px;
}
.page-header::before {
    content: '»';
    font-family: 'Times New Roman', Times, serif;
    font-size: 28px;
    margin-right: 10px;
    color: #888;
}

/* --- Container của Form --- */
.form-container {
    background-color: transparent;
    /*border: 1px solid #dcdcdc;*/
    min-height: 500px; /* Chiều cao tối thiểu để giống trong ảnh */
}

/* --- Thanh công cụ trên cùng --- */
.form-top-bar {
    display: flex;
    justify-content: space-between;
    align-items: center;
    padding: 10px 20px;
    background-color: transparent;
    border-bottom: 1px solid #dcdcdc;
}

.status-control {
    display: flex;
    align-items: center;
    gap: 15px;
    font-size: 16px;
    color: #5f5f5f;
    font-weight: bold;
}

.btn-save {
    padding: 8px 25px;
    background-color: #e6dcd3;
    border: 1px solid #c9bbae;
    border-radius: 4px;
    color: #5f5f5f;
    font-weight: bold;
    font-size: 15px;
    cursor: pointer;
    transition: background-color 0.2s;
}
.btn-save:hover {
    background-color: #d8cec4;
}

/* --- Phần thân của Form --- */
.form-body {
    padding: 25px;
}

.form-row {
    display: flex;
    gap: 20px; /* Khoảng cách giữa các cột */
    margin-bottom: 20px;
}

.form-group {
    display: flex;
    align-items: center;
    flex: 1; /* Mặc định mỗi group chiếm 1 nửa */
}
.form-group.full-width {
    flex-basis: 100%; /* Group này chiếm toàn bộ chiều rộng */
}

.form-group label {
    flex: 0 0 120px; /* Chiều rộng cố định cho label */
    text-align: left;
    margin-right: 15px;
    color: #5f5f5f;
    font-size: 15px;
}
.form-group .required {
    color: red;
    margin-left: 4px;
}

.input-wrapper {
    flex: 1; /* Ô input chiếm hết không gian còn lại */
}

/* --- Style chung cho input và select --- */
.input-wrapper input[type="text"],
.input-wrapper select {
    width: 100%;
    padding: 10px 12px;
    border: 1px solid #ccc;
    border-radius: 4px;
    font-size: 15px;
    box-sizing: border-box; /* Quan trọng để padding không làm tăng width */
}
.input-wrapper input::placeholder {
    color: #aaa;
}
.input-wrapper select {
    -webkit-appearance: none;
    -moz-appearance: none;
    appearance: none;
    background-image: url("data:image/svg+xml;charset=UTF-8,%3csvg xmlns='http://www.w3.org/2000/svg' viewBox='0 0 24 24' fill='none' stroke='%23888' stroke-width='2' stroke-linecap='round' stroke-linejoin='round'%3e%3cpolyline points='6 9 12 15 18 9'%3e%3c/polyline%3e%3c/svg%3e");
    background-repeat: no-repeat;
    background-position: right 10px center;
    background-size: 1em;
    padding-right: 30px; /* Tạo không gian cho mũi tên */
}

/* --- Công tắc (Toggle Switch) CSS (Tái sử dụng) --- */
.toggle-switch { position: relative; display: inline-block; width: 50px; height: 24px; vertical-align: middle; }
.toggle-switch input { opacity: 0; width: 0; height: 0; }
.slider {
    position: absolute; cursor: pointer; top: 0; left: 0; right: 0; bottom: 0;
    background-color: #ccc; transition: .4s; border-radius: 24px;
}
.slider:before {
    position: absolute; content: ""; height: 18px; width: 18px;
    left: 3px; bottom: 3px; background-color: white;
    transition: .4s; border-radius: 50%;
}
input:checked + .slider { background-color: #4CAF50; }
input:checked + .slider:before { transform: translateX(26px); }

/* --- Footer và Phân trang (Tái sử dụng) --- */
.page-footer {
    display: flex;
    justify-content: space-between;
    align-items: center;
    margin-top: 20px;
    padding: 10px 0;
    font-size: 14px;
    /*border-top: 1px solid #ddd;*/
}
.show-per-page { display: flex; align-items: center; }
.show-per-page label { margin-right: 8px; }
.show-per-page select { padding: 5px; border: 1px solid #ccc; border-radius: 4px; }

.pagination { display: flex; align-items: center; gap: 5px; }
.pagination a, .pagination span {
    color: #5f5f5f; text-decoration: none; padding: 5px 10px;
    border: 1px solid #ddd; background-color: #fff;
}
.pagination a:hover { background-color: #f0f0f0; }
.pagination .current { background-color: #f0f0f0; font-weight: bold; }
    </style>


   <%-- toggle switch--%>
    <style>
        /* Thẻ <label> chính là hình dáng của cái switch */
.toggle-switch {
    position: relative;
    display: inline-block;
    width: 50px;
    height: 24px;
}

/* ẨN checkbox gốc của ASP.NET đi */
.toggle-switch input[type="checkbox"] {
    opacity: 0;
    width: 0;
    height: 0;
}

/* Thanh trượt màu xám */
.slider {
    position: absolute;
    cursor: pointer;
    top: 0;
    left: 0;
    right: 0;
    bottom: 0;
    background-color: #ccc;
    transition: .4s;
    border-radius: 24px;
}

/* Nút tròn màu trắng */
.slider:before {
    position: absolute;
    content: "";
    height: 18px;
    width: 18px;
    left: 3px;
    bottom: 3px;
    background-color: white;
    transition: .4s;
    border-radius: 50%;
}

/* Khi checkbox được check, đổi màu thanh trượt và di chuyển nút tròn */
input:checked + .slider {
    background-color: #4CAF50; /* Màu xanh lá */
}

input:checked + .slider:before {
    transform: translateX(26px);
}
  </style>

</head>
<body>
<form id="form1" runat="server">

    <%-- 1. THÊM SCRIPTMANAGER VÀO ĐẦU FORM --%>
    <asp:ScriptManager ID="ScriptManager1" runat="server" EnablePageMethods="true"></asp:ScriptManager>

  <div class="container-fluid h-100 d-flex flex-column p-0">
    <article class="wrapper">
      <div class="wrap-right">
        <div class="card cards card-inner">
          <div class="card-body p-0">
            <div class="container-fluid">


                <!-- BẮT ĐẦU PHẦN NỘI DUNG -->
                <div class="add-form-content">

                    <!-- Tiêu đề trang -->
                    <header class="page-header">
                        公告分類設定新增
                    </header>

                    <!-- Container của Form -->
                    <div class="form-container">

                        <!-- Thanh công cụ trên cùng của form -->
                        <div class="form-top-bar">
                            <div class="status-control">
                                <%--<label for="category-status">公告分類</label>
                                <label class="toggle-switch">
                                    <input type="checkbox" id="category-status" checked>
                                    <span class="slider"></span>
                                </label>

                                <div class="toggle-checkbox-wrapper">
                                    <asp:CheckBox ID="chkStatus" runat="server" Checked="true" />
                                </div>--%>

                                    <asp:Label ID="lblStatus" runat="server" AssociatedControlID="chkStatus">公告分類</asp:Label>
    <label class="toggle-switch">
        <asp:CheckBox ID="chkStatus" runat="server" />
        <span class="slider"></span>
    </label>


                            </div>
                            <%--<button class="btn-save">新增</button>--%>
                            <asp:Button ID="btnSave" runat="server" Text="新增" CssClass="btn-save" OnClick="btnSave_Click" OnClientClick="return validateForm();" />
                        </div>

                        <!-- Nội dung chính của form -->
                        <div class="form-body">
                            <%--<form>--%>
                                <!-- Hàng 1: Mã loại & Thứ tự -->
                                <div class="form-row">
                                    <div class="form-group">
                                        <label for="category-code">分類代號 <span class="required">*</span></label>
                                        <div class="input-wrapper">
                                            <%--<select id="category-code" required>
                                                <option value="" disabled selected>請選擇公告分類</option>
                                                <option value="001">001 - 最新公告</option>
                                                <option value="002">002 - 會計部公告</option>
                                            </select>--%>

                                            <asp:DropDownList ID="ddlCategoryCode" runat="server" required="true">
                                                <asp:ListItem Text="請選擇公告分類" Value="" Disabled="true" Selected="True"></asp:ListItem>
                                                <asp:ListItem Text="001 - 最新公告" Value="001"></asp:ListItem>
                                                <asp:ListItem Text="002 - 會計部公告" Value="002"></asp:ListItem>
                                                <asp:ListItem Text="003 - TB FB+1" Value="003"></asp:ListItem>
                                                <asp:ListItem Text="004 - TB EIP" Value="004"></asp:ListItem>

                                            </asp:DropDownList>

                                        </div>
                                    </div>
                                    <div class="form-group">
                                        <label for="category-order" style="text-align:right;">順序</label>
                                        <div class="input-wrapper">
                                            <%--<input type="text" id="category-order" placeholder="可不填寫, 系統會依序排序">--%>

                                            <asp:TextBox ID="txtSortOrder" runat="server" placeholder="可不填寫, 系統會依序排序"></asp:TextBox>

                                        </div>
                                    </div>
                                </div>

                                <!-- Hàng 2: Tên loại -->
                                <div class="form-row">
                                    <div class="form-group full-width">
                                        <label for="category-name">分類名稱(標題) <span class="required">*</span></label>
                                        <div class="input-wrapper">
                                            <%--<input type="text" id="category-name" required>--%>

                                            <asp:TextBox ID="txtCategoryName" runat="server" required="true"></asp:TextBox>

                                        </div>
                                    </div>
                                </div>


                            <%--</form>--%>
                        </div>
                    </div>

                    <!-- Footer và Phân trang (Tùy chọn, có thể bạn không cần ở trang "Thêm mới") -->
                    <footer class="page-footer">
                        <div class="show-per-page">
                            <label for="items-per-page">每頁顯示</label>
                            <select id="items-per-page">
                                <option value="20" selected>20</option>
                                <option value="50">50</option>
                                <option value="100">100</option>
                            </select>
                        </div>
                        <nav class="pagination">
                            <span>1</span> <a href="#">2</a> <a href="#">3</a> <a href="#">4</a> <a href="#">5</a> <a href="#" class="next">next &raquo;</a>
                        </nav>
                    </footer>

                </div>
                <!-- KẾT THÚC PHẦN NỘI DUNG -->



            </div>
          </div>
        </div>
      </div>
    </article>
  </div>
</form>

<uc1:WUC_BottomJs runat="server" ID="WUC_BottomJs" />

<script src="https://maxcdn.bootstrapcdn.com/bootstrap/3.4.1/js/bootstrap.min.js"></script>

<script>
    // 重整
    $('#btn_refresh').click(function () { document.location.reload(); });

    // Check giá trị sau khi nhấn nút lưu
    function validateForm() {
        // --- Bước A: Kiểm tra dữ liệu nhập (Validation) ---
        var categoryCodeId = '<%= ddlCategoryCode.ClientID %>';
        var categoryNameId = '<%= txtCategoryName.ClientID %>';
        var categoryCode = document.getElementById(categoryCodeId).value;
        var categoryName = document.getElementById(categoryNameId).value.trim();

        if (categoryCode === "") {
            alert("請選擇分類代號"); // chọn giá trị dropdown
            return false; // Dừng lại ngay lập tức
        }
        if (categoryName === "") {
            alert("請輸入分類名稱"); // Chọn tên category
            document.getElementById(categoryNameId).focus();
            return false; // Dừng lại ngay lập tức
        }

        // --- Bước B: Nếu dữ liệu hợp lệ, gọi AJAX để kiểm tra quyền ---
        // Giả sử tên menu và action cho việc "Thêm mới" là như sau:
        // Bạn cần thay đổi cho đúng với hệ thống của mình
        <%--let postData = { menu: "NotifyCategory_add.aspx", action: 2 }; // action 2 = Thêm mới
        
        $.ajax({
            type: "POST",
            url: "dashboard.aspx/CheckPermissions", // URL đến WebMethod
            data: JSON.stringify({ 'postData': postData }),
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (response) {
                if (response.d === "1") {
                    // Có quyền, cho phép postback để thực hiện lưu
                    // __doPostBack là hàm của ASP.NET để trigger sự kiện server
                    __doPostBack('<%= btnSave.UniqueID %>', '');
                } else if (response.d === "0") {
                    // Không có quyền
                    alert("無權限 (No permission)");
                    console.warn("權限不足:", result.d);
                } else {
                    // Có lỗi xảy ra ở server
                    console.error("Permission check error: ", response.d);
                    alert("An error occurred while checking permissions.");
                }
            },
            error: function (e) {
                console.error("AJAX Error:", e);
                alert("Failed to contact the server.");
            }
        });--%>

        // --- Bước C: Luôn trả về false để ngăn chặn postback mặc định ---
        // Postback sẽ được trigger thủ công trong phần success của AJAX.
        return true;
    }

</script>

<%-- i18n --%>
<script>
    function getCookie(name) {
        var m = document.cookie.match(new RegExp('(^| )' + name + '=([^;]+)')); return m ? m[2] : null;
    }
    var savedLang = getCookie("lang") || "en";
    i18next.use(i18nextHttpBackend).init({
        lng: savedLang, debug: true, fallbackLng: 'en',
        backend: { loadPath: '/locales/{{lng}}/Department.json' }
    }, function () {
        jqueryI18next.init(i18next, $);
        console.log("i18next current lang:", i18next.language);
        updateContent();
    });
    function updateContent() {
        $('[data-i18n]').localize();
        $('#PTY010').val(i18next.t('void'));
    }
</script>
</body>
</html>

