<%@ Page Language="C#" AutoEventWireup="true" CodeFile="CalendarEvent.aspx.cs" Inherits="CalendarEvent" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">

    <div style="
        max-width:520px;
        margin:40px auto;
        padding:24px;
        background:#f9f9f9;
        border:1px solid #ddd;
        border-radius:8px;
        font-family:-apple-system,BlinkMacSystemFont,'Segoe UI',
                    'Microsoft JhengHei','Noto Sans TC',Arial,sans-serif;
    ">

        <h2 style="margin-top:0;">📅 Thêm vào Google Calendar</h2>

        <table style="width:100%;font-size:15px;line-height:1.8;">
            <tr>
                <td style="width:120px;color:#6c757d;">Tiêu đề</td>
                <td>
                    <strong id="lblTitle" runat="server"></strong>
                </td>
            </tr>

            <tr>
                <td style="color:#6c757d;">Ngày</td>
                <td>
                    <span id="lblDate" runat="server"></span>
                </td>
            </tr>

            <tr>
                <td style="color:#6c757d;">Thời gian</td>
                <td>
                    <span id="lblTime" runat="server"></span>
                </td>
            </tr>

            <tr runat="server" id="divroom">
                <td style="color:#6c757d;">Phòng</td>
                <td>
                    <span id="lblRoom" runat="server"></span>
                </td>
            </tr>

            <tr>
                <td style="color:#6c757d;">Người gặp</td>
                <td>
                    <span id="lblPeople" runat="server"></span>
                </td>
            </tr>

            <tr>
                <td style="color:#6c757d;">Mã booking</td>
                <td>
                    <span id="lblBookingCode" runat="server"></span>
                </td>
            </tr>
        </table>

        <div style="
            margin-top:24px;
            padding:12px;
            background:#fff3cd;
            border:1px solid #ffeeba;
            border-radius:4px;
            font-size:14px;
        ">
            ⚠️ Khi tiếp tục, bạn sẽ được yêu cầu đăng nhập Google  
            và cho phép hệ thống thêm sự kiện vào lịch của bạn.
        </div>

        <div style="margin-top:24px;text-align:center;">
            <asp:Button
                ID="btnAddCalendar"
                runat="server"
                Text="Thêm vào Google Calendar"
                OnClick="btnAddCalendar_Click"
                CssClass="btn"
                Style="
                    padding:10px 18px;
                    font-size:15px;
                    background:#1a73e8;
                    color:#fff;
                    border:none;
                    border-radius:4px;
                " />
        </div>

    </div>

</form>

</body>
</html>
