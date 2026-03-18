<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Student.aspx.cs" Inherits="Demo.Student" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <h2>XML Data Display</h2>
            <p>
                <asp:Button ID="btnLoad" runat="server" Text="Load XML Data" OnClick="btnLoad_Click" />
            </p>
            <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="true">
            </asp:GridView>
            <p>
                &nbsp;</p>
            <p>&nbsp;</p>

        </div>
    </form>
</body>
</html>