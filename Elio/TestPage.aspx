<%@ Page Language="C#" Async="true" AutoEventWireup="true" CodeFile="TestPage.aspx.cs" Inherits="TestPage" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>

    <style>
        /* Reset để trang chiếm toàn màn hình */
    /** {
      margin: 0;
      padding: 0;
      box-sizing: border-box;
    }

    body {
      display: flex;
      justify-content: center;
      align-items: center;
      height: 100vh;*/ /* chiều cao = 100% màn hình */
    /*}*/

    .blue {
        width: 200px;
        height:200px;
    }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <asp:Button
            ID="btnSubmit"
            runat="server"
            ClientIDMode="Static"
            Text="Load"
            CssClass="btn btn-blue"
            UseSubmitBehavior="false"
            OnClick="btnSubmit_Click" />





    </form>


</body>
</html>
