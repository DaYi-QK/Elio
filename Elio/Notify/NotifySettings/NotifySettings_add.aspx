<%@ Page Language="C#" AutoEventWireup="true" CodeFile="NotifySettings_add.aspx.cs" Inherits="NotifySettings_add" %>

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

    <!-- Thư viện Flatpickr cho Date Picker -->
<link rel="stylesheet" href="https://cdn.jsdelivr.net/npm/flatpickr/dist/flatpickr.min.css">
<script src="https://cdn.jsdelivr.net/npm/flatpickr"></script>


  <style>
    .flex-body label{flex:0 0 100px;}
  </style>

    <%--/* --- content --- */--%>
    <style>
/* --- Vùng chứa chính --- */
.add-publish-content {
    background-color: transparent;
    padding: 20px;
    font-family: 'Microsoft JhengHei', '微軟正黑體', sans-serif;
}

/* --- Tiêu đề trang (Tái sử dụng) --- */
.page-header {
    color: #5f5f5f; font-size: 22px; font-weight: bold; margin-bottom: 20px;
    display: flex; align-items: center; background-color: #d3d7e0; padding-left:20px; padding-top:10px;
}
.page-header::before {
    content: '»'; font-family: 'Times New Roman', Times, serif; font-size: 28px;
    margin-right: 10px; color: #888;
}

/* --- Container của Form --- */
.form-container {
    background-color: transparent;
    /*border: 1px solid #dcdcdc;*/
}

/* --- Thanh công cụ trên cùng --- */
.form-top-bar {
    display: flex; justify-content: space-between; align-items: center;
    padding: 10px 20px; background-color: transparent; border-bottom: 1px solid #dcdcdc;
}
.status-control { display: flex; align-items: center; gap: 15px; font-size: 16px; color: #5f5f5f; font-weight: bold; }
.action-buttons { display: flex; gap: 10px; }
.btn-draft, .btn-submit {
    padding: 8px 25px; border-radius: 4px; font-weight: bold;
    font-size: 15px; cursor: pointer; transition: background-color 0.2s;
}
.btn-draft { background-color: #d8d8d8; border: 1px solid #b8b8b8; color: #444; }
.btn-draft:hover { background-color: #c8c8c8; }
.btn-submit { background-color: #e6dcd3; border: 1px solid #c9bbae; color: #5f5f5f; }
.btn-submit:hover { background-color: #d8cec4; }

/* --- Phần thân của Form --- */
.form-body { padding: 25px; }
.form-row { display: flex; gap: 20px; margin-bottom: 20px; }
.form-group { display: flex; align-items: center; flex: 1; }
.form-group.full-width { flex-basis: 100%; }
/* CSS mới để làm ô ngày ngắn lại */
.form-group.date-group { flex: 0 0 50%; } /* Chỉ chiếm 50% chiều rộng */

.form-group label {
    flex: 0 0 120px; text-align: left; margin-right: 15px;
    color: #5f5f5f; font-size: 15px;
}
.form-group .required { color: red; margin-left: 4px; }
.input-wrapper { flex: 1; position: relative; } /* Thêm position: relative */
.input-wrapper input[type="text"], .input-wrapper select {
    width: 100%; padding: 10px 12px; border: 1px solid #ccc;
    border-radius: 4px; font-size: 15px; box-sizing: border-box;
}
.input-wrapper input[disabled] { background-color: #eeeeee; cursor: not-allowed; }
.input-wrapper select {
    -webkit-appearance: none; appearance: none;
    background-image: url("data:image/svg+xml;charset=UTF-8,%3csvg xmlns='http://www.w3.org/2000/svg' viewBox='0 0 24 24' fill='none' stroke='%23888' stroke-width='2' stroke-linecap='round' stroke-linejoin='round'%3e%3cpolyline points='6 9 12 15 18 9'%3e%3c/polyline%3e%3c/svg%3e");
    background-repeat: no-repeat; background-position: right 10px center;
    background-size: 1em; padding-right: 30px;
}
/* CSS để thêm icon lịch vào ô input ngày */
#publish-date {
    background-image: url('data:image/svg+xml;utf8,<svg xmlns="http://www.w3.org/2000/svg" width="16" height="16" fill="%23E97373" viewBox="0 0 16 16"><path d="M4 .5a.5.5 0 0 0-1 0V1H2a2 2 0 0 0-2 2v1h16V3a2 2 0 0 0-2-2h-1V.5a.5.5 0 0 0-1 0V1H4V.5zM16 14V5H0v9a2 2 0 0 0 2 2h12a2 2 0 0 0 2-2zM8.5 7.5h1v1h-1v-1zm2 2h1v1h-1v-1zm-4-2h1v1h-1v-1zm-2 2h1v1h-1v-1z"/></svg>');
    background-repeat: no-repeat;
    background-position: right 10px center;
    padding-right: 35px;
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

/* --- Trình soạn thảo văn bản --- */
.editor-section { margin-top: 10px; }
.editor-label { display: block; margin-bottom: 10px; font-weight: bold; color: #5f5f5f; }
/* Thư viện TinyMCE sẽ tự tạo giao diện, chúng ta chỉ cần đảm bảo nó không bị bể layout */
.tox-tinymce {
    border-radius: 4px;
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
            <div class="container-fluid">


                <!-- BẮT ĐẦU PHẦN NỘI DUNG -->
                <div class="add-publish-content">

                    <!-- Tiêu đề trang -->
                    <header class="page-header">
                        公告發布設定新增
                    </header>

                    <!-- Container của Form -->
                    <div class="form-container">

                        <div class="form-top-bar">
                            <div class="status-control">
                                <label for="publish-status">公告發布</label>
                                <label class="toggle-switch">
                                    <input type="checkbox" id="publish-status" checked>
                                    <span class="slider"></span>
                                </label>
                            </div>
                            <div class="action-buttons">
                                <button class="btn-draft">暫存</button>
                                <button class="btn-submit">送審</button>
                            </div>
                        </div>

                        <div class="form-body">
                            <form>
                                <!-- Hàng 1 -->
                                <div class="form-row">
                                    <div class="form-group">
                                        <label for="category-select">公告分類 <span class="required">*</span></label>
                                        <div class="input-wrapper">
                                            <select id="category-select" required>
                                                <option value="" disabled selected>請選擇公告分類</option>
                                                <option value="001">最新公告(001)</option>
                                                <option value="002">會計部公告(002)</option>
                                            </select>
                                        </div>
                                    </div>
                                    <div class="form-group">
                                        <label for="review-status">審核狀態</label>
                                        <div class="input-wrapper">
                                            <input type="text" id="review-status" value="暫存" readonly disabled>
                                        </div>
                                    </div>
                                </div>

                                <!-- Hàng 2 -->
                                <div class="form-row">
                                    <div class="form-group full-width">
                                        <label for="announcement-title">公告名稱(標題) <span class="required">*</span></label>
                                        <div class="input-wrapper">
                                            <input type="text" id="announcement-title" required>
                                        </div>
                                    </div>
                                </div>

                                <!-- Hàng 3: Date Picker ngắn hơn -->
                                <div class="form-row">
                                    <div class="form-group date-group">
                                        <label for="publish-date">發布日期 <span class="required">*</span></label>
                                        <div class="input-wrapper">
                                            <!-- Gắn ID "publish-date" để JS có thể tìm thấy -->
                                            <input type="text" id="publish-date" placeholder="YYYY/MM/DD" required>
                                        </div>
                                    </div>
                                </div>

                                <!-- Trình soạn thảo văn bản -->
                                <div class="editor-section">
                                    <label class="editor-label">發布內容編輯</label>
                                    <!-- Gắn ID "my-editor" để JS có thể tìm thấy -->
                                    <textarea id="my-editor"></textarea>
                                </div>
                            </form>
                        </div>
                    </div>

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
    <!-- Thư viện TinyMCE cho Rich Text Editor -->
<script src="https://cdn.tiny.cloud/1/g7w55c7vr2cdeu4hray82wnsfe1h3vq3pkphk1vnewp0cncq/tinymce/6/tinymce.min.js" referrerpolicy="origin"></script>

<script>
    // --- Khởi tạo Date Picker ---
    // Tìm ô input có ID là 'publish-date' và biến nó thành một date picker
    flatpickr("#publish-date", {
        dateFormat: "Y/m/d", // Định dạng ngày tháng giống như placeholder
    });

    // --- Khởi tạo Rich Text Editor ---
    tinymce.init({
        selector: 'textarea#my-editor', // Tìm textarea có ID là 'my-editor'
        height: 350,
        menubar: false, // Ẩn menu bar (File, Edit, View...)
        plugins: 'lists link image table code help wordcount',
        toolbar: 'undo redo | blocks | bold italic underline strikethrough | forecolor backcolor | alignleft aligncenter alignright alignjustify | bullist numlist outdent indent | link image table | code removeformat',
        content_style: 'body { font-family:Helvetica,Arial,sans-serif; font-size:14px }',
        placeholder: '輸入一些內容...'
    });
</script>

<script>
    // 重整
    $('#btn_refresh').click(function () { document.location.reload(); });


    //$('.menu-mini .list-group-item').on('click', function (e) {
    //    $('.menu-mini .list-group-item').removeClass('active');
    //    $(this).addClass('active');
    //});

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

