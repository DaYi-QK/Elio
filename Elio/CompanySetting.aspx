<%@ Page Language="C#" AutoEventWireup="true" CodeFile="CompanySetting.aspx.cs" Inherits="CompanySetting" %>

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



    <!-- Chèn đoạn CSS này vào trong thẻ head hoặc phía trên form -->
<style>
    /* Tổng thể khung form */
    .modern-form-container {
        background: #f8f9fa;
        border-radius: 12px;
        padding: 30px;
        border: 1px solid #e0e0e0;
        box-shadow: 0 4px 20px rgba(0,0,0,0.03);
    }

    /* Tiêu đề nhỏ phía trên */
    .form-header {
        border-left: 4px solid #007bff;
        padding-left: 15px;
        margin-bottom: 25px;
    }
    .form-header h5 {
        margin: 0;
        font-weight: 700;
        color: #333;
        text-transform: uppercase;
        letter-spacing: 0.5px;
    }

    /* Label tinh tế */
    .custom-label {
        font-weight: 600;
        font-size: 0.85rem;
        color: #555;
        margin-bottom: 8px;
        display: block;
    }

    /* Ô nhập liệu hiện đại */
    .input-wrapper {
        position: relative;
        margin-bottom: 20px;
    }

    .form-input-modern {
        width: 100%;
        padding: 12px 15px;
        border: 1px solid #dce1e6;
        border-radius: 8px;
        background-color: #fff;
        transition: all 0.3s ease;
        font-size: 0.95rem;
        color: #333;
    }

    .form-input-modern:focus {
        outline: none;
        border-color: #007bff;
        box-shadow: 0 0 0 4px rgba(0, 123, 255, 0.1);
        background-color: #fff;
    }

    /* Placeholder màu nhạt */
    .form-input-modern::placeholder {
        color: #adb5bd;
        font-size: 0.9rem;
    }



    /* image css *  */
    /* Khung chứa ảnh xem trước */
    /* Khung preview nhỏ gọn nhưng giữ đúng tỉ lệ */
    .image-preview-wrapper {
        width: 100%;
        max-width: 250px; /* Thu nhỏ chiều rộng lại để form gọn hơn */
        aspect-ratio: 467 / 171; /* Vẫn giữ nguyên tỉ lệ của ảnh gốc */
        border: 2px dashed #dce1e6;
        border-radius: 8px;
        display: flex;
        align-items: center;
        justify-content: center;
        overflow: hidden;
        background-color: #fdfdfd;
        position: relative;
    }

    .image-preview-wrapper img {
        width: 100%;
        height: 100%;
        object-fit: contain; /* Ảnh luôn nằm trọn trong khung nhỏ */
        display: none;
    }

    .placeholder-content {
        text-align: center;
        color: #adb5bd;
        line-height: 1;
    }

    .placeholder-content img {
        width: 30px; /* Thu nhỏ icon placeholder */
        opacity: 0.5;
        display: inline-block !important; /* Force hiển thị icon */
    }

    .placeholder-text {
        font-size: 11px;
        margin-top: 5px;
        display: block;
    }

    /* Nút chọn ảnh nhỏ gọn hơn */
    .btn-upload-sm {
        display: inline-block;
        padding: 5px 12px;
        background-color: #f8f9fa;
        color: #495057;
        border-radius: 6px;
        border: 1px solid #dce1e6;
        cursor: pointer;
        font-weight: 600;
        font-size: 0.8rem;
        transition: all 0.2s;
    }

    .btn-upload-sm:hover {
        background-color: #e9ecef;
    }

    /* Thêm dòng này vào cuối khu vực <style> để ẩn nút mặc định */
.hidden-file-input {
    display: none !important;
}
    /* Thêm một chút để nút "Chọn ảnh" và khung Preview thẳng hàng hơn */
    .upload-container {
        display: flex;
        align-items: center; /* Căn giữa theo chiều dọc */
        gap: 15px;
    }

    /* Làm mờ nút tải ảnh - disable button upload image */
.disabled-upload {
    background-color: #e9ecef !important;
    color: #adb5bd !important;
    border-color: #dee2e6 !important;
    cursor: not-allowed !important;
    pointer-events: none; /* Quan trọng nhất: Ngăn chặn mọi tương tác chuột */
    opacity: 0.7;
}

/* Làm mờ nút edit - disable icon edit after click */
.btn-dimmed {
    opacity: 0.5 !important;
    pointer-events: none !important; /* Không cho click */
    cursor: not-allowed !important;
    filter: grayscale(100%); /* Tùy chọn: làm nút thành màu xám hoàn toàn */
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

                                <!-- 2 Icon | Edit - Save -->
                                <div class="d-flex flex-row mb-3 custom-btn-group">

                                    <div class="me-2">
                                        <button type="button" id="btn_edit" class="btn btn-sm btn-outline-secondary">
                                            <img src="images/edit.png" width="20" /><spandata-i18n="icon_edit">修改</span>
                                        </button>
                                    </div>
                                    <div class="me-2">
                                        <asp:LinkButton ID="btn_save" runat="server" CssClass="btn btn-sm btn-outline-secondary btn-dimmed"
                                            OnClick="btn_save_Click">
                                            <img src="images/save.png" width="20" /><span data-i18n="icon_save">存檔</span>
                                        </asp:LinkButton>
                                    </div>

                                </div>

                                <!-- Company infomation -->
                                <div class="modern-form-container mt-3">
                                    <div class="form-header">
                                        <h5 data-i18n="update_title">THÔNG TIN CÔNG TY</h5>
                                    </div>

                                    <div class="row">
                                        <!-- txt_CompanyName -->
                                        <div class="col-md-6">
                                            <div class="input-wrapper">
                                                <label class="custom-label" data-i18n="company_name">Tên Công Ty</label>
                                                <asp:TextBox ID="txt_CompanyName" runat="server" CssClass="form-input-modern"></asp:TextBox>
                                            </div>
                                        </div>

                                        <!-- txt_Phone -->
                                        <div class="col-md-6">
                                            <div class="input-wrapper">
                                                <label class="custom-label" data-i18n="phone_number">Số Điện Thoại</label>
                                                <asp:TextBox ID="txt_Phone" runat="server" CssClass="form-input-modern"
                                                    ClientIDMode="Static" inputmode="numeric"
                                                    oninput="this.value=this.value.replace(/\D/g,'');"></asp:TextBox>
                                            </div>
                                        </div>

                                        <!-- txt_Address -->
                                        <div class="col-md-6">
                                            <div class="input-wrapper">
                                                <label class="custom-label" data-i18n="address">Địa chỉ</label>
                                                <asp:TextBox ID="txt_Address" runat="server" CssClass="form-input-modern"></asp:TextBox>
                                            </div>
                                        </div>

                                        <!-- txt_LinkAddress -->
                                        <div class="col-md-6">
                                            <div class="input-wrapper">
                                                <label class="custom-label" data-i18n="link_address">Link Maps Địa Chỉ (nếu có)</label>
                                                <asp:TextBox ID="txt_LinkAddress" runat="server" CssClass="form-input-modern" data-i18n="[Placeholder]linkggmaps"
                                                    placeholder="Dùng địa chỉ gg maps để dán vào đây"></asp:TextBox>
                                            </div>
                                        </div>

                                        <!-- Load image -->
                                        <div class="col-12 mt-3">
                                            <label class="custom-label" data-i18n="logo_image">Logo / Ảnh đại diện (467x171)</label>
                                            <div class="upload-container">

                                                <!-- block preview -->
                                                <div class="image-preview-wrapper" id="previewContainer">
                                                    <div class="placeholder-content" id="placeholderIcon" runat="server" ClientIDMode="Static">
                                                        <img src="https://img.icons8.com/ios/50/adb5bd/image-gallery.png" />
                                                        <span class="placeholder-text">Preview</span>
                                                    </div>
                                                    <img id="imgPreview" runat="server" ClientIDMode="Static" src="" alt="Preview" style="display:none;" />
                                                </div>

                                                <!-- Upload button and size allow -->
                                                <div>
                                                    <label id="lbl_upload" for="<%= FileUpload1.ClientID %>" class="btn-upload-sm mb-1 disabled-upload">
                                                        <img src="https://img.icons8.com/ios-filled/15/495057/upload.png" class="me-1" />
                                                        <span data-i18n="select_image">Chọn ảnh</span>
                                                    </label>

                                                    <!-- This contron whil be hide by class hidden-file-input | just allow file type [.jpg,.jpeg,.png,.gif] -->
                                                    <asp:FileUpload ID="FileUpload1" runat="server" CssClass="hidden-file-input" onchange="showPreview(this);" accept=".jpg,.jpeg,.png,.gif"  />

                                                    <div class="text-muted" style="font-size: 11px;">
                                                        <span data-i18n="size_image">Dung lượng < 2MB (JPG, PNG)</span>
                                                    </div>
                                                </div>

                                            </div>
                                        </div>



                                    </div>

                                </div>
                                <!-- end FORM -->

                            </div>
                        </div>
                    </div>
                </div>
            </article>
            
        </div>
    </form>
</body>
</html>

<uc1:WUC_BottomJs runat="server" ID="WUC_BottomJs" />

<!--multi language-->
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
                loadPath: "locales/{{lng}}/CompanySetting.json",
            },
        },
        function (err, t) {
            jqueryI18next.init(i18next, $);
            console.log("i18next current lang:", i18next.language); // ✅ Đặt ở đây
            updateContent(); // dịch toàn trang + cập nhật label
        }
    );

    function updateContent() {
        $("[data-i18n]").localize();
        //$('#PTY010').val(i18next.t('void'));  // áp dụng JSON giữ nguyên asp:Button
    }
</script>
<!--multi language-->

<!-- Show review image after upload -->
<script>
    function showPreview(input) {
        if (input.files && input.files[0]) {
            var reader = new FileReader();

            reader.onload = function (e) {
                var img = document.getElementById('imgPreview');
                var icon = document.getElementById('placeholderIcon');

                img.src = e.target.result;
                img.style.display = 'block'; // Hiện ảnh
                icon.style.display = 'none'; // Ẩn icon mặc định
            };

            reader.readAsDataURL(input.files[0]);
        }
    }
</script>


<!-- Handle 2 icon event (Edit - Save) -->
<script>
    $(document).ready(function () {

        // 1. When page load > icon save will disabled
        $('#btn_save').addClass('btn-dimmed').prop('disabled', true);

        //2. Edit event
        $('#btn_edit').click(function () {

            // 1. Open control
            $('#<%= txt_CompanyName.ClientID %>, #<%= txt_Phone.ClientID %>, #<%= txt_Address.ClientID %>, #<%= txt_LinkAddress.ClientID %>')
                .prop('disabled', false)
                .css('background-color', '#fff'); // Đổi lại màu nền trắng

            // 2. Open button upload file
            $('#lbl_upload').removeClass('disabled-upload');
            $('#<%= FileUpload1.ClientID %>').prop('disabled', false);

            // 3. disabled icon edit after click
            $(this).addClass('btn-dimmed');

            // 4. enabled icon save
            $('#<%= btn_save.ClientID %>').removeClass('btn-dimmed'); // Xóa class này là nút bấm được ngay

        });
    });
</script>
