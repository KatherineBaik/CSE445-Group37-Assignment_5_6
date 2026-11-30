<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="StaffPage.aspx.cs" Inherits="CSE445_Group37_Assignment.Pages.StaffPage" %>

<%-- Work by: Dara --%>
<%-- Staff (administrator) page. Only staff accounts from Staff.xml can open it (Forms Security, see Web.config). --%>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Staff Page</title>
    <link rel="stylesheet" href="CSS/UserPage.css" />
</head>
<body>
    <form id="formStaffPage" runat="server">
        <div>
            <h2>Staff Page</h2>
            <p>Logged in as staff: <b><asp:Label ID="LabelStaffName" runat="server" /></b>
                <asp:Button ID="ButtonLogout" runat="server" Text="Logout" OnClick="ButtonLogout_Click" /></p>
            <p>
                This page lets staff manage member accounts. It lists every member stored in Member.xml,
                and lets you reset a member's password (it is encrypted with the team DLL before it is saved)
                or delete a member's account with all their recipes. Staff accounts are kept in Staff.xml.
            </p>
            <hr />

            <h3>Members</h3>
            <asp:GridView ID="GridViewMembers" runat="server" AutoGenerateColumns="False" CellPadding="6">
                <Columns>
                    <asp:BoundField DataField="Username" HeaderText="Username" />
                    <asp:BoundField DataField="EncryptedPassword" HeaderText="Password (as stored, encrypted)" />
                    <asp:BoundField DataField="Recipes" HeaderText="Recipes" />
                </Columns>
                <EmptyDataTemplate>There are no members.</EmptyDataTemplate>
            </asp:GridView>
            <hr />

            <h3>Manage a member</h3>
            <p>Member: <asp:DropDownList ID="DropDownListMembers" runat="server" /></p>
            <p>New password: <asp:TextBox ID="TextBoxNewPassword" runat="server" TextMode="Password" />
                <asp:Button ID="ButtonChangePassword" runat="server" Text="Reset Password" OnClick="ButtonChangePassword_Click" /></p>
            <p><asp:Button ID="ButtonDelete" runat="server" Text="Delete Account" OnClick="ButtonDelete_Click"
                    OnClientClick="return confirm('Delete this member and all their recipes?');" /></p>
            <p>Result: <asp:Label ID="LabelResult" runat="server" /></p>
        </div>
    </form>
</body>
</html>
