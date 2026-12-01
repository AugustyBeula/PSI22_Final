<%@ Page Language="VB" MasterPageFile="~/General/MasterPage.master" AutoEventWireup="false" CodeFile="User_Group.aspx.vb" Inherits="Admin_User_Group" Title="User Group" %>

<%@ Register TagPrefix="usrctrl" TagName="AMDVC" Src="~/Usr_Ctrl/usrctrl_GENAMDVC.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="Color" Src="~/Usr_Ctrl/FocusColoring.ascx" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script language='JavaScript' src='../js/UserGroup.js?V=1.2' type='text/javascript'></script>
    <br />
    <asp:ScriptManager ID="ScriptManager1" runat="server">
        <Services>
            <asp:ServiceReference Path="~/webservice/UserGroupExeAssService.asmx"></asp:ServiceReference>
        </Services>
    </asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <table border="0" cellpadding="0" cellspacing="0" width="50%" bgcolor="#ebf3fb" align="center" class="bor_table">
                <tr>
                    <td class="head" bgcolor="#3c7eae" colspan="2">User Group</td>
                </tr>
                <tr>
                    <td height="15" colspan="2">
                        <input id="hid_ID" runat="server" type="hidden" /></td>
                </tr>
                <tr>
                    <td class="lbl" width="40%">User Group Name</td>
                    <td>
                        <asp:TextBox runat="server" MaxLength="50" ID="txtName" CssClass="txtbox"></asp:TextBox></td>
                </tr>
                <tr>
                    <td height="15" colspan="2"></td>
                </tr>
                <tr>
                    <td colspan="2" align="center">
                        <usrctrl:AMDVC ID="AMDVC" runat="server"></usrctrl:AMDVC>
                    </td>
                </tr>
                <tr>
                    <td height="20" colspan="2"></td>
                </tr>
            </table>
        </ContentTemplate>
    </asp:UpdatePanel>
    <usrctrl:Color ID="GridColor" runat="server"></usrctrl:Color>
    <br />
</asp:Content>

