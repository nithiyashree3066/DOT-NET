<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="HTML Control.aspx.cs" Inherits="Demo.HTML_Control" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>"HTML Control"</title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            Name: <input type="text" id="txtName" runat="server" /><br /><br />
Age: <input type="number" id="txtAge" runat="server" /><br /><br />
<input type="submit" value="Submit" <script runat="server"></script>
onserverclick="Submit_Click" /><br /><br />
<span id="lblOutput" runat="server" style="color:blue;"></span>
        </div>
    </form>
</body>
</html>
