<%@ Page Language="C#" Theme="Skin1" AutoEventWireup="true" CodeBehind="Hello.aspx.cs" Inherits="WebApplication.Hello" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <style type="text/css">
        #Checkbox1 {
            height: 165px;
            width: 373px;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <p>
            <asp:TextBox ID="TextBox1" runat="server"></asp:TextBox>
            <asp:TextBox ID="TextBox2" runat="server" BackColor="White" BorderColor="#FF9999" ForeColor="#FF9999"></asp:TextBox>
            <asp:Label ID="Label1" runat="server" Text="Label" BackColor="#FF9966"></asp:Label>
        </p>
        <p>
            <asp:Button ID="Button1" runat="server" Text="Button" OnClick="Button1_Click1" />
            <asp:Button ID="Button2" runat="server" OnClick="Button2_Click" Text="Button" />
            <asp:TextBox ID="TextBox3" runat="server"></asp:TextBox>
        </p>
        <p>
            <asp:ScriptManager ID="ScriptManager1" runat="server">
            </asp:ScriptManager>
        </p>
        <asp:UpdatePanel ID="UpdatePanel1" runat="server">
            <ContentTemplate>
                <asp:Timer ID="Timer1" runat="server" Interval="5000">
                </asp:Timer>
                <asp:XmlDataSource ID="XmlDataSource2" runat="server" DataFile="~/MyAds.xml"></asp:XmlDataSource>
                <asp:AdRotator ID="AdRotator1" runat="server" DataSourceID="XmlDataSource2" />
            </ContentTemplate>
        </asp:UpdatePanel>
        <p>
        </p>
        <p>
            &nbsp;</p>
    </form>
</body>
</html>
