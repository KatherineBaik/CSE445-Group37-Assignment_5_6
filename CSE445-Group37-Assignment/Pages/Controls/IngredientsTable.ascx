<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="IngredientsTable.ascx.cs" Inherits="CSE445_Group37_Assignment.Controls.IngredientsTable" %>
<%-- Work by: Katherine Baik --%>

<p>
    <asp:Table ID="TableIngredientsView" runat="server" CellPadding="6" GridLines="Both" CssClass="table">
        <asp:TableRow ID="header">
            <asp:TableHeaderCell>Name</asp:TableHeaderCell>
            <asp:TableHeaderCell>Amount</asp:TableHeaderCell>
            <asp:TableHeaderCell></asp:TableHeaderCell>
        </asp:TableRow>
    </asp:Table>
</p>
<p>
    <asp:Button ID="buttonAddRow"  runat="server" Text="Add row" OnClick="ButtonAddRow_Click"/>
</p>
