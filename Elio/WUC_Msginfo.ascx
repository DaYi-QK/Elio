<%--<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="WUC_Msginfo.ascx.cs" Inherits="OlympusProject.WUC_Msginfo" %>--%>
<%@ Control Language="C#" AutoEventWireup="true" CodeFile="WUC_Msginfo.ascx.cs" Inherits="WUC_Msginfo" %>

<div class="d-flex flex-column gap-1 other-side">
    <img src="images/message.png" alt="訊息通知" width="30" />
    <asp:ImageButton ID="btn_logout" runat="server" src="images/loginout.png" alt="登出" width="30" OnClick="btn_logout_Click"/>
</div>