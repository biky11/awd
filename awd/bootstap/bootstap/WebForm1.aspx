<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="WebForm1.aspx.cs" Inherits="bootstap.WebForm1" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <link href="Content/bootstrap.css" rel="stylesheet"/>
    <link href="Content/bootstrap.min.css" rel="stylesheet"/>

</head>
<body>
    <form id="form1" runat="server">
        <div style="height: 145px">

            

            <asp:Button ID="Button1" runat="server" Text="Button" CssClass="btn btn-primary" />
            <asp:Label ID="Label1" runat="server" Text="Label"></asp:Label>
            <asp:Label ID="Label2" runat="server" Text="Label"></asp:Label>

        </div>
    </form>

             <script src="Scripts/jquery-3.7.0.min.js"></script>
            <script src="Scripts/bootstrap.min.js"></script>
    <script>
        $(document).ready(function () {
            $("#Button1").on('click', function (e) {
                e.preventDefault(); // prevent postback
                $(this).removeClass("btn-primary").addClass("btn-danger");
                $("#Label1").text("Bootstrap Active!");
            });
        });
    </script>

</body>
</html>
