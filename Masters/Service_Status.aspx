<%@ Page Language="VB" MasterPageFile="~/General/MasterPage.master" AutoEventWireup="false" CodeFile="Service_Status.aspx.vb" Inherits="Masters_Service_Status" Title="Service Status" %>

<%@ Register TagPrefix="usrctrl" TagName="Color" Src="~/Usr_Ctrl/FocusColoring.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="AMDVC" Src="~/Usr_Ctrl/usrctrl_GENAMDVC_RightsVer1.1.ascx" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script language='javascript' type='text/javascript' src='../js/ServiceStatus.js?v=1.3'></script>
    <script language='javascript' type='text/javascript' src='../js/UsrCtrl.js'></script>
    <asp:ScriptManager ID="ScriptManager1" runat="server">
        <Services>
            <asp:ServiceReference Path="~/webservice/ServiceStatus.asmx"></asp:ServiceReference>
        </Services>
    </asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <br />
            <table border="0" cellpadding="0" cellspacing="0" width="500" class="bor_table" align="center">
                <tr>
                    <td class="head">Service Status</td>
                </tr>
                <tr>
                    <td height="20">
                        <input id="hid_id" type="hidden" runat="server" /></td>
                </tr>
                <tr>
                    <td>
                        <table border="0" cellpadding="0" cellspacing="0" width="500">
                            <tr>
                                <td class="lbl" width="100">Name</td>
                                <td width="300">
                                    <asp:TextBox ID="txtName" runat="server" MaxLength="50" CssClass="txtbox_name" TabIndex="1" Width="300"></asp:TextBox></td>
                                <td width="100">
                                    <div id="divActive">
                                        <asp:CheckBox ID="chkActive" runat="server" Visible="false" CssClass="lblchkbox" Text="Active?" TabIndex="2"></asp:CheckBox></div>
                                </td>
                            </tr>
                            <tr>
                                <td height="5" colspan="3"></td>
                            </tr>
                            <tr>
                                <td class="lbl">Description</td>
                                <td colspan="2">
                                    <asp:TextBox ID="textarea_Description" runat="server" CssClass="txtbox" TextMode="MultiLine" Width="300" Height="40" TabIndex="3"></asp:TextBox></td>
                            </tr>
                            <tr>
                                <td height="5" colspan="3"></td>
                            </tr>
                            <tr>
                                <td class="lbl">Priority Level</td>
                                <td colspan="3">
                                    <asp:DropDownList ID="cboPriorityLevel" runat="server" CssClass="txtbox" Width="85" TabIndex="4">
                                        <asp:ListItem Value="0">Select</asp:ListItem>
                                        <asp:ListItem Value="10">High-10</asp:ListItem>
                                        <asp:ListItem Value="5">Medium-5</asp:ListItem>
                                        <asp:ListItem Value="1">Low-1</asp:ListItem>
                                    </asp:DropDownList></td>
                            </tr>
                        </table>
                    </td>
                </tr>
                <tr>
                    <td height="20"></td>
                </tr>
                <tr>
                    <td align="center">
                        <usrctrl:AMDVC ID="AMDVC" runat="server"></usrctrl:AMDVC>
                    </td>
                </tr>
                <tr>
                    <td height="5"></td>
                </tr>
            </table>
        </ContentTemplate>
    </asp:UpdatePanel>
    <br />
    <usrctrl:Color ID="GridColor" runat="server"></usrctrl:Color>
</asp:Content>





