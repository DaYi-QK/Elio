<%@ Page Language="C#" AutoEventWireup="true"
    CodeFile="NotifySettings_edit.aspx.cs" Inherits="NotifySettings_edit"
    ValidateRequest="false" %>

<%@ Register Src="~/WUC_Style.ascx" TagPrefix="uc1"
    TagName="WUC_Style" %>
<%@ Register Src="~/WUC_BottomJs.ascx" TagPrefix="uc1"
    TagName="WUC_BottomJs" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title>奧林巴斯 - 編輯公告</title>
    <uc1:WUC_Style runat="server" ID="WUC_Style" />

    <%-- Các thư viện JS và CSS (giữ nguyên) --%> 
    <%--
    <script src="https://unpkg.com/jquery@3.6.0/dist/jquery.min.js"></script>
    --%>
    <script src="https://unpkg.com/i18next@21.6.14/i18next.min.js"></script>
    <script src="https://unpkg.com/jquery-i18next@1.2.1/dist/umd/jquery-i18next.min.js"></script>
    <script src="https://unpkg.com/i18next-http-backend@1.4.5/i18nextHttpBackend.min.js"></script>

    <script src="https://unpkg.com/jquery@3.6.0/dist/jquery.min.js"></script>
    <link
        rel="stylesheet"
        href="https://maxcdn.bootstrapcdn.com/bootstrap/3.4.1/css/bootstrap.min.css" />
    <script
        src="https://kit.fontawesome.com/9a5346670e.js"
        crossorigin="anonymous"></script>
    <link
        rel="stylesheet"
        href="https://cdn.jsdelivr.net/npm/flatpickr/dist/flatpickr.min.css" />
    <script src="https://cdn.jsdelivr.net/npm/flatpickr"></script>

    <style>
        /* --- Giữ nguyên tất cả CSS từ trang Add --- */
        .add-publish-content {
            background-color: transparent;
            font-family: "Microsoft JhengHei", "微軟正黑體", sans-serif;
            margin-top: -30px;
        }

        .page-header {
            color: #5f5f5f;
            font-size: 22px;
            font-weight: bold;
            margin-bottom: 20px;
            display: flex;
            align-items: center;
            background-color: #d3d7e0;
            padding-left: 20px;
            padding-top: 10px;
        }

            .page-header::before {
                content: "»";
                font-family: "Times New Roman", Times, serif;
                font-size: 28px;
                margin-right: 10px;
                color: #888;
            }

        .form-container {
            background-color: transparent;
        }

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

        .action-buttons {
            display: flex;
            gap: 10px;
        }

        .form-body {
            padding: 25px;
        }

        .form-row {
            display: flex;
            gap: 20px;
            margin-bottom: 20px;
        }

        .form-group {
            display: flex;
            align-items: center;
            flex: 1;
        }

            .form-group.full-width {
                flex-basis: 100%;
            }

            .form-group.date-group {
                flex: 0 0 50%;
            }

            .form-group label {
                flex: 0 0 120px;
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
            flex: 1;
            position: relative;
        }

            .input-wrapper input[type="text"],
            .input-wrapper select {
                width: 100%;
                padding: 10px 12px;
                border: 1px solid #ccc;
                border-radius: 4px;
                font-size: 15px;
                box-sizing: border-box;
            }

            .input-wrapper input[disabled] {
                background-color: #eeeeee;
                cursor: not-allowed;
            }

            .input-wrapper select {
                -webkit-appearance: none;
                appearance: none;
                background-image: url("data:image/svg+xml;charset=UTF-8,%3csvg xmlns='http://www.w3.org/2000/svg' viewBox='0 0 24 24' fill='none' stroke='%23888' stroke-width='2' stroke-linecap='round' stroke-linejoin='round'%3e%3cpolyline points='6 9 12 15 18 9'%3e%3c/polyline%3e%3c/svg%3e");
                background-repeat: no-repeat;
                background-position: right 10px center;
                background-size: 1em;
                padding-right: 30px;
            }

        .flatpickr-input {
            background-image: url('data:image/svg+xml;utf8,<svg xmlns="http://www.w3.org/2000/svg" width="16" height="16" fill="%23E97373" viewBox="0 0 16 16"><path d="M4 .5a.5.5 0 0 0-1 0V1H2a2 2 0 0 0-2 2v1h16V3a2 2 0 0 0-2-2h-1V.5a.5.5 0 0 0-1 0V1H4V.5zM16 14V5H0v9a2 2 0 0 0 2 2h12a2 2 0 0 0 2-2zM8.5 7.5h1v1h-1v-1zm2 2h1v1h-1v-1zm-4-2h1v1h-1v-1zm-2 2h1v1h-1v-1z"/></svg>');
            background-repeat: no-repeat;
            background-position: right 10px center;
            padding-right: 35px;
        }

        .toggle-switch {
            position: relative;
            display: inline-block;
            width: 50px;
            height: 24px;
            vertical-align: middle;
        }

            .toggle-switch input {
                opacity: 0;
                width: 0;
                height: 0;
            }

        .slider {
            position: absolute;
            cursor: pointer;
            top: 0;
            left: 0;
            right: 0;
            bottom: 0;
            background-color: #ccc;
            transition: 0.4s;
            border-radius: 24px;
        }

            .slider:before {
                position: absolute;
                content: "";
                height: 18px;
                width: 18px;
                left: 3px;
                bottom: 3px;
                background-color: white;
                transition: 0.4s;
                border-radius: 50%;
            }

        input:checked + .slider {
            background-color: #4caf50;
        }

            input:checked + .slider:before {
                transform: translateX(26px);
            }

        .editor-section {
            margin-top: 10px;
        }

        .editor-label {
            display: block;
            margin-bottom: 10px;
            font-weight: bold;
            color: #5f5f5f;
        }

        /* --- CSS THAY ĐỔI VÀ BỔ SUNG CHO TRANG EDIT --- */
        .btn-submit {
            /* Nút Lưu */
            padding: 8px 25px;
            border-radius: 4px;
            font-weight: bold;
            font-size: 15px;
            cursor: pointer;
            background-color: blue;
            border: 1px solid #c9bbae;
            color: white;
            transition: background-color 0.2s;
        }

            .btn-submit:hover {
                background-color: blue;
            }

        /*.btn-draft { background-color: #d8d8d8; border: 1px solid #b8b8b8; color: #444; }
.btn-draft:hover { background-color: #c8c8c8; }
*/

        .btn-draf {
            /* Nút Xóa */
            padding: 8px 25px;
            border-radius: 4px;
            font-weight: bold;
            font-size: 15px;
            cursor: pointer;
            background-color: lightseagreen;
            color: black;
            transition: background-color 0.2s;
        }

            .btn-draf:hover {
                background-color: lightseagreen;
            }

        .btn-back {
            /* Nút Quay lại */
            padding: 8px 25px;
            border-radius: 4px;
            font-weight: bold;
            font-size: 15px;
            cursor: pointer;
            background-color: #f0f0f0;
            border: 1px solid #ccc;
            color: #333;
            text-decoration: none;
            display: inline-block;
            line-height: normal;
            vertical-align: middle;
        }

            .btn-back:hover {
                background-color: #e0e0e0;
                text-decoration: none;
                color: #333;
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
                                <div class="add-publish-content">
                                    <%-- THAY ĐỔI 1: Cập nhật tiêu đề trang --%>
                                    <header class="page-header" data-i18n="editnotify">
                                        公告發布設定編輯
                                    </header>
                                    <div class="form-container">
                                        <div class="form-top-bar">
                                            <div class="status-control">
                                                <label data-i18n="iswork">公告發布</label>
                                                <label class="toggle-switch">
                                                    <input
                                                        type="checkbox"
                                                        id="chkIsPublished"
                                                        runat="server" />
                                                    <span class="slider"></span>
                                                </label>
                                            </div>
                                            <%-- THAY ĐỔI 2: Cập nhật các nút hành động --%>
                                            <div class="action-buttons">
                                                <a
                                                    href="NotifySettings.aspx"
                                                    class="btn-back"
                                                    data-i18n="return">返回列表</a>
                                                <%--<asp:Button
                            ID="btnDelete"
                            runat="server"
                            Text="刪除"
                            CssClass="btn-delete"
                            OnClick="btnDelete_Click"
                            OnClientClick="return confirm('您確定要刪除此公告嗎？此操作無法復原。');"
                          />--%>
                                                <asp:Button
                                                    ID="btnSaveDraft"
                                                    runat="server"
                                                    Text="暫存"
                                                    CssClass="btn-draf"
                                                    OnClick="btnSaveDraft_Click"
                                                    OnClientClick="return prepareDataForPostback('Draft');" />
                                                <asp:Button
                                                    ID="btnSaveChanges"
                                                    runat="server"
                                                    Text="送審"
                                                    CssClass="btn-submit"
                                                    OnClick="btnSaveChanges_Click"
                                                    OnClientClick="return prepareDataForPostback();" />
                                            </div>
                                        </div>

                                        <div class="form-body">
                                            <%-- Toàn bộ cấu trúc form giữ nguyên như trang Add. Dữ
                        liệu sẽ được fill từ backend. --%>
                                            <div class="form-row">
                                                <div class="form-group">
                                                    <label>
                                                        <span data-i18n="notifytype">公告分類</span>
                                                        <span class="required">*</span></label>
                                                    <div class="input-wrapper">
                                                        <asp:DropDownList
                                                            ID="ddlCategory"
                                                            runat="server"
                                                            required="required">
                                                        </asp:DropDownList>
                                                    </div>
                                                </div>
                                                <div class="form-group">
                                                    <label class="text-end" data-i18n="status">
                                                        審核狀態</label>
                                                    <div class="input-wrapper">
                                                        <asp:TextBox
                                                            ID="txtReviewStatus"
                                                            runat="server"
                                                            ReadOnly="true"
                                                            Enabled="false"></asp:TextBox>
                                                    </div>
                                                </div>
                                            </div>
                                            <div class="form-row">
                                                <div class="form-group full-width">
                                                    <label>
                                                        <span data-i18n="notifytitle">公告名稱(標題)</span>
                                                        <span class="required">*</span></label>
                                                    <div class="input-wrapper">
                                                        <asp:TextBox
                                                            ID="txtTitle"
                                                            runat="server"
                                                            required="required"></asp:TextBox>
                                                    </div>
                                                </div>
                                            </div>
                                            <div class="form-row">
                                                <div class="form-group date-group">
                                                    <label>
                                                        <span data-i18n="datepublish">發布日期</span>
                                                        <span class="required">*</span></label>
                                                    <div class="input-wrapper">
                                                        <asp:TextBox
                                                            ID="txtPublishDate"
                                                            runat="server"
                                                            placeholder="YYYY/MM/DD"
                                                            required="required"></asp:TextBox>
                                                    </div>
                                                </div>
                                            </div>
                                            <div class="editor-section">
                                                <label class="editor-label" data-i18n="content">
                                                    發布內容編輯</label>
                                                <asp:TextBox
                                                    ID="txtContent"
                                                    runat="server"
                                                    TextMode="MultiLine"
                                                    Style="display: none;"></asp:TextBox>
                                                <textarea id="my-editor-placeholder"></textarea>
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
    <script
        src="https://cdn.tiny.cloud/1/g7w55c7vr2cdeu4hray82wnsfe1h3vq3pkphk1vnewp0cncq/tinymce/6/tinymce.min.js"
        referrerpolicy="origin"></script>

    <script type="text/javascript">


        function initTinyMCE() {
            tinymce.init({
                selector: 'textarea#my-editor-placeholder',
                height: 350,
                menubar: true, // Bật menu bar lên để dễ thao tác Insert > Link
                entity_encoding: 'raw',
                plugins: 'lists link image table code help wordcount',
                toolbar: 'undo redo | blocks | bold italic underline strikethrough | forecolor backcolor | alignleft aligncenter alignright alignjustify | bullist numlist outdent indent | link image table | code removeformat',
                content_style: 'body { font-family:Helvetica,Arial,sans-serif; font-size:14px }',
                //placeholder: '輸入一些內容...',
                placeholder: i18next.t('noidung'),

                // load data for edit mode
                setup: function (editor) {
                    editor.on("init", function (e) {
                        // Lấy nội dung từ TextBox ẩn (được fill bởi C# khi load dữ liệu Edit)
                        var initialContent = $("#<%= txtContent.ClientID %>").val();

                    // Nếu có nội dung (Trang Edit), thì nhét vào Editor. 
                    // Nếu không có (Trang Add), nó nhét chuỗi rỗng vào (bình thường).
                    editor.setContent(initialContent);
                });
            },

            // --- PHẦN CẤU HÌNH UPLOAD MỚI ---

            // 1. Cấu hình tự động upload khi kéo thả ảnh hoặc dùng tab Upload của Image
            images_upload_url: 'UploadHandler.ashx',

            // 2. Cấu hình nút "Duyệt file" (Folder icon) trong hộp thoại Link/Image
            file_picker_types: 'file image media', // Cho phép chọn mọi loại file
            file_picker_callback: function (callback, value, meta) {
                // Tạo một input file ẩn
                var input = document.createElement('input');
                input.setAttribute('type', 'file');

                // Nếu đang đứng ở hộp thoại chèn Ảnh -> chỉ cho chọn ảnh
                if (meta.filetype === 'image') {
                    input.setAttribute('accept', 'image/*');
                }
                // Nếu đang đứng ở hộp thoại chèn Link -> cho chọn PDF, Doc, Excel...
                else if (meta.filetype === 'file') {
                    input.setAttribute('accept', '.pdf, .doc, .docx, .xls, .xlsx, .ppt, .pptx, .txt');
                }

                // Sự kiện khi người dùng chọn xong file
                input.onchange = function () {
                    var file = this.files[0];

                    // Chuẩn bị dữ liệu gửi đi
                    var formData = new FormData();
                    formData.append('file', file);

                    // Gửi AJAX lên UploadHandler.ashx
                    var xhr = new XMLHttpRequest();
                    xhr.open('POST', 'UploadHandler.ashx', true);

                    // Khi upload xong
                    xhr.onload = function () {
                        if (xhr.status === 200) {
                            // Parse kết quả JSON trả về từ server
                            // Ví dụ: { "location": "/Uploads/Temp/abc-123.pdf" }
                            var json = JSON.parse(xhr.responseText);

                            if (!json || typeof json.location != 'string') {
                                alert('Invalid JSON: ' + xhr.responseText);
                                return;
                            }

                            // Gọi callback của TinyMCE để điền link vào ô
                            // Tham số thứ 2 { text: ... } giúp hiển thị tên file đẹp thay vì đường dẫn loằng ngoằng
                            callback(json.location, { text: file.name, title: file.name });
                        } else {
                            alert('Upload thất bại. Mã lỗi: ' + xhr.status);
                        }
                    };

                    // Gửi đi
                    xhr.send(formData);
                };

                // Kích hoạt nút chọn file
                input.click();
            }
        });
        };

        function updateContent() {
            $("[data-i18n]").localize();
            $("#btnSaveDraft").val(i18next.t("draf"));
            $("#btnSaveChanges").val(i18next.t("submit"));
        }



        // THAY ĐỔI 3: Đơn giản hóa hàm này cho trang Edit
        function prepareDataForPostback() {
            // Lấy nội dung từ TinyMCE và gán vào asp:TextBox ẩn
            var content = tinymce.get("my-editor-placeholder").getContent();
            $("#<%= txtContent.ClientID %>").val(content);

    // Validate các trường bắt buộc
    var title = $("#<%= txtTitle.ClientID %>").val();
  var category = $("#<%= ddlCategory.ClientID %>").val();
    var publishDate = $("#<%= txtPublishDate.ClientID %>").val();

    if (!title || !category || !publishDate) {
        alert("請填寫所有必填欄位 (*)");
        return false; // Hủy postback nếu validate thất bại
    }
    return true; // Cho phép postback
}


        
        

        $(document).ready(function () {
            // Khởi tạo Date Picker
            flatpickr("#<%= txtPublishDate.ClientID %>", {
              dateFormat: "Y/m/d",
        });

        // Khởi tạo Rich Text Editor
        <%--tinymce.init({
            selector: "textarea#my-editor-placeholder",
            height: 350,
            menubar: false,
            entity_encoding: "raw",
            plugins: "lists link image table code help wordcount",
            toolbar:
                "undo redo | blocks | bold italic underline strikethrough | forecolor backcolor | alignleft aligncenter alignright alignjustify | bullist numlist outdent indent | link image table | code removeformat",
            content_style:
                "body { font-family:Helvetica,Arial,sans-serif; font-size:14px }",

            // THAY ĐỔI 4: Thêm 'setup' để fill dữ liệu vào editor sau khi nó được khởi tạo
            setup: function (editor) {
                editor.on("init", function (e) {
                    // Lấy nội dung từ TextBox ẩn (được fill bởi C#) và đặt nó vào editor
                    var initialContent = $("#<%= txtContent.ClientID %>").val();
                    editor.setContent(initialContent);
                  });
            },
        });--%>

            function getCookie(name) {
                var m = document.cookie.match(new RegExp("(^| )" + name + "=([^;]+)"));
                return m ? m[2] : null;
            }
            var savedLang = getCookie("lang") || "en";
            i18next.use(i18nextHttpBackend).init(
                {
                    lng: savedLang,
                    debug: true,
                    fallbackLng: "en",
                    backend: { loadPath: "locales/{{lng}}/NotifySettings_edit.json" },
                },
                function () {
                    jqueryI18next.init(i18next, $);
                    console.log("i18next current lang:", i18next.language);
                    updateContent();
                    initTinyMCE();
                }
            );

      });
    </script>

    <%-- i18n --%>
<%--    <script>
        function getCookie(name) {
            var m = document.cookie.match(new RegExp("(^| )" + name + "=([^;]+)"));
            return m ? m[2] : null;
        }
        var savedLang = getCookie("lang") || "en";
        i18next.use(i18nextHttpBackend).init(
            {
                lng: savedLang,
                debug: true,
                fallbackLng: "en",
                backend: { loadPath: "locales/{{lng}}/NotifySettings_edit.json" },
            },
            function () {
                jqueryI18next.init(i18next, $);
                console.log("i18next current lang:", i18next.language);
                updateContent();
                initTinyMCE();
            }
        );
        function updateContent() {
            $("[data-i18n]").localize();
            $("#btnSaveDraft").val(i18next.t("draf"));
            $("#btnSaveChanges").val(i18next.t("submit"));
        }
    </script>--%>
</body>
</html>
