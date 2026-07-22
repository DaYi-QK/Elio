<%--<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="WUC_Header.ascx.cs" Inherits="OlympusProject.WUC_Header" %>--%>
<%-- KIỂU MỚI (ĐÚNG CHO WEB SITE PROJECT) --%>
<%@ Control Language="C#" AutoEventWireup="true" CodeFile="WUC_Header.ascx.cs" Inherits="WUC_Header" %>
<header class="pb-2 pt-2 d-flex justify-content-between align-items-center gap-3">
    <div>
        <div class="hamburger">
            <div class="bar1"></div>
            <div class="bar2"></div>
            <div class="bar3"></div>
        </div>
        <p class="text-white fw-bolder fs-25 d-inline-block align-middle mb-0">Elio25</p>
    </div>
                
    <div class="position-relative flex-fill">
        <input class="form-control input-search" type="text" />
        <a class="btn btn-sm btn-dark rounded-circle btn-search" role="button">
            <i class="fas fa-search"></i>
        </a>
    </div>

    <div>
        <a href="#" class="pe-2"><img src="images/user.png"  width="28"/></a> 
        <p class="username fs-20 fw-bold d-inline-block mb-0" style="color:white"><asp:Literal ID="Lit_UserName" runat="server"></asp:Literal></p>
        <a href="#" class="ps-3"><img src="images/consult.png" width="28" /></a> 
    </div>
</header>


<%-- 手機版 --%>
<%--<div class="remind">
                    
    <button type="button" class="btn-other"><i class="fas fa-info"></i></button>
    <div class="other-menu">
        <a href="#"><img src="images/message.png" width="50"/></a> 
        <a href="#"><img src="images/loginout.png" width="50"/></a> 
    </div>
</div>--%>