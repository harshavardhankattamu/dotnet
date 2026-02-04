<%@ Page Title="" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="Search.aspx.cs" Inherits="WebApplication.Search" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:SqlDataSource ID="SqlDataSource1" runat="server" ConnectionString="<%$ ConnectionStrings:onlineConnectionString2 %>" ProviderName="<%$ ConnectionStrings:onlineConnectionString2.ProviderName %>" SelectCommand="SELECT * FROM [products] WHERE ([pname] LIKE '%' + @pname + '%')">
    <SelectParameters>
        <asp:QueryStringParameter Name="pname" QueryStringField="ser" Type="String" />
    </SelectParameters>
</asp:SqlDataSource>
<asp:GridView ID="GridView1" runat="server" Height="249px" Width="460px" AutoGenerateColumns="False" DataKeyNames="pid" DataSourceID="SqlDataSource1">
    <Columns>
        <asp:BoundField DataField="pid" HeaderText="pid" ReadOnly="True" SortExpression="pid" />
        <asp:BoundField DataField="pname" HeaderText="pname" SortExpression="pname" />
        <asp:BoundField DataField="description" HeaderText="description" SortExpression="description" />
        <asp:BoundField DataField="price" HeaderText="price" SortExpression="price" />
        <asp:ImageField DataImageUrlField="pimage">
        </asp:ImageField>
    </Columns>
</asp:GridView>
</asp:Content>
