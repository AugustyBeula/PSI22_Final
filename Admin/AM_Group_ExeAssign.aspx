<%@ Page Language="VB" MasterPageFile="~/General/MasterPage.master" AutoEventWireup="false" CodeFile="AM_Group_ExeAssign.aspx.vb" Inherits="AM_Group_ExeAssign" Title="Executive Assign - User Group" %>

<%@ Register TagPrefix="usrctrl" TagName="AMDVC" Src="~/Usr_Ctrl/usrctrl_GENAMDVC.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="Color" Src="~/Usr_Ctrl/FocusColoring.ascx" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <br />
    <script language='JavaScript' src='../js/GroupAdministration.js' type='text/javascript'></script>
    <asp:ScriptReference Path="../Js/ideavalidation.js"></asp:ScriptReference>
    <asp:ScriptReference Path="../Js/UsrCtrl.js"></asp:ScriptReference>

    <asp:ScriptManager ID="ScriptManager1" runat="server">
        <Services>
            <asp:ServiceReference Path="~/webservice/GroupAdministrationService.asmx"></asp:ServiceReference>
        </Services>
    </asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <table class="bor_table" cellspacing="0" cellpadding="0" width="75%" align="center" bgcolor="#ebf3fb" border="0">
                <tbody>
                    <tr>
                        <td class="head" bgcolor="#3c7eae" colspan="2">Executive Group Assign</td>
                    </tr>
                    <tr>
                        <td colspan="2" height="20">
                            <asp:HiddenField ID="HiddendrpAvagroup" runat="server" OnValueChanged="cboAvailableGroups_SelectedIndexChanged"></asp:HiddenField>
                        </td>
                    </tr>
                    <tr>
                        <td class="lbl" width="40%">Available Groups</td>
                        <td>
                            <asp:DropDownList ID="cboAvailableGroups" runat="server" CssClass="txtbox" OnChange="fnSelectItem();"></asp:DropDownList>&nbsp;<asp:Button ID="btnNewUser" runat="server" CssClass="btn" Text="New Group"></asp:Button></td>
                    </tr>
                    <tr>
                        <td colspan="2" height="25"></td>
                    </tr>
                    <tr>
                        <td colspan="2">
                            <table cellspacing="0" cellpadding="0" width="90%" align="center" border="0">
                                <tbody>
                                    <tr>
                                        <td style="height: 19px" class="lbl_list">
                                            <asp:Label ID="lblavl" runat="server" Text="Available Users" __designer:wfdid="w1"></asp:Label></td>
                                        <td style="height: 19px" width="30"></td>
                                        <td style="height: 19px" class="lbl_list">
                                            <asp:Label ID="lblsel" runat="server" Text="Selected Users" __designer:wfdid="w2"></asp:Label></td>
                                    </tr>
                                    <tr>
                                        <td colspan="3" height="5"></td>
                                    </tr>
                                    <tr>
                                        <td class="listbox_pad" width="40%">
                                            <asp:ListBox ID="lstAvailableUsers" runat="server" CssClass="listbox" SelectionMode="Multiple"></asp:ListBox></td>
                                        <td>
                                            <div id="imgbtn">
                                                <table cellspacing="0" cellpadding="0" width="75%" align="center" border="0">
                                                    <tbody>
                                                        <tr>
                                                            <td>
                                                                <asp:ImageButton ID="btnLeft" runat="server" ImageUrl="../images/arrow.jpg"></asp:ImageButton></td>
                                                        </tr>
                                                        <tr>
                                                            <td height="15"></td>
                                                        </tr>
                                                        <tr>
                                                            <td>
                                                                <asp:ImageButton ID="btnRight" runat="server" ImageUrl="../images/arrow1.jpg"></asp:ImageButton></td>
                                                        </tr>
                                                    </tbody>
                                                </table>
                                            </div>
                                        </td>
                                        <td class="listbox_pad">
                                            <asp:ListBox ID="lstSelectedUsers" runat="server" CssClass="listbox" SelectionMode="Multiple"></asp:ListBox></td>
                                    </tr>
                                </tbody>
                            </table>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="2" height="15"></td>
                    </tr>
                    <tr>
                        <td align="center" colspan="2">
                            <usrctrl:AMDVC ID="AMDVC" runat="server"></usrctrl:AMDVC>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="2" height="20"></td>
                    </tr>
                </tbody>
            </table>
            <input id="hid_deleteID" type="hidden" runat="server" />
            <input id="hid_AddId" type="hidden" runat="server" />
        </ContentTemplate>
    </asp:UpdatePanel>
    <usrctrl:Color ID="GridColor" runat="server"></usrctrl:Color>
    <br />

</asp:Content>

