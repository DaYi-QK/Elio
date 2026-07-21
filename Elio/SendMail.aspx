<%@ Page Language="C#" AutoEventWireup="true" CodeFile="SendMail.aspx.cs" Inherits="SendMail" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <!-- Email -->
        <div class="form-row">
            <label class="form-label">
                <i class="fa fa-asterisk text-danger"></i><span data-i18n="email">Email</span>
            </label>
            <asp:TextBox
                ID="txtEmail"
                runat="server"
                ClientIDMode="Static"
                CssClass="form-control w-200" />

            <asp:Button
                ID="btnSubmit"
                runat="server"
                ClientIDMode="Static"
                Text="申請"
                CssClass="btn btn-blue"
                UseSubmitBehavior="false"
                OnClick="btnSubmit_Click"
                />
            <!-- warning -->
<small class="text-danger email-warning" style="display: none;color:red;">Email format is invalid or duplicated
</small>

        </div>

        

    </form>
</body>
</html>

<!-- Format Email & Warning -->
<script>
    document.addEventListener("DOMContentLoaded", function () {

        const submitBtn = document.getElementById("btnSubmit");
        const mainEmailInput = document.getElementById("txtEmail");

        const emailRegex = /^[^\s@]+@[^\s@]+\.[^\s@]{2,}$/;

        function setSubmitEnabled(enabled) {
            submitBtn.disabled = !enabled;
            submitBtn.classList.toggle("disabled", !enabled);
        }

        function validateAllEmails() {
            let isValid = true;

            // ===== 0. VALIDATE EMAIL CHÍNH (⭐ ADD) =====
            const mainEmail = mainEmailInput?.value.trim().toLowerCase() || "";
            const mainWarning = mainEmailInput
                ?.closest(".form-row")
                ?.querySelector(".email-warning");

            if (mainWarning) {
                mainWarning.style.display = "none";
            }
            mainEmailInput.setCustomValidity("");

            if (mainEmail !== "" && !emailRegex.test(mainEmail)) {
                if (mainWarning) {
                    mainWarning.textContent = "Email format is invalid";
                    //mainWarning.textContent = "Invalid email";
                    mainWarning.style.display = "block";
                }
                mainEmailInput.setCustomValidity("Invalid email");
                isValid = false;
            }

            setSubmitEnabled(isValid);
            return isValid;
        }


        // ===== Realtime validate =====
        document.addEventListener("input", function (e) {
            if (
                e.target.id === "txtEmail" ||
                e.target.classList.contains("participant-email")
            ) {
                validateAllEmails();
            }
        });

        // ===== Khi xóa participant =====
        document.addEventListener("click", function (e) {
            if (e.target.classList.contains("remove-participant-btn")) {
                setTimeout(validateAllEmails, 0);
            }
        });

        // init
        validateAllEmails();
    });
</script>   
