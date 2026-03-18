<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="DataControlsIUDAspx.aspx.cs" Inherits="WebApplication.DataControlsIUDAspx" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>CRUD Operations</title>
</head>
<body>
<form id="form1" runat="server">

<h2>Student Database Operations</h2>

ID :
<asp:TextBox ID="txtId" runat="server"></asp:TextBox>
<br/><br/>

Name :
<asp:TextBox ID="txtName" runat="server"></asp:TextBox>
<br/><br/>

Department :
<asp:TextBox ID="txtDept" runat="server"></asp:TextBox>
<br/><br/>

<asp:Button ID="btnInsert" runat="server" Text="Insert" OnClick="InsertData"/>
<asp:Button ID="btnUpdate" runat="server" Text="Update" OnClick="UpdateData"/>
<asp:Button ID="btnDelete" runat="server" Text="Delete" OnClick="DeleteData"/>

<br/><br/>

<asp:GridView ID="GridView1"
    runat="server"
    AutoGenerateColumns="true"
    AllowPaging="true"
    PageSize="5"
    AllowSorting="true"
    OnPageIndexChanging="GridView1_PageIndexChanging">
</asp:GridView>

</form>
</body>
</html>