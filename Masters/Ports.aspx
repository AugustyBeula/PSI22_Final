<%@ Page Language="VB" MasterPageFile="~/General/MasterPage.master" AutoEventWireup="false" CodeFile="Ports.aspx.vb" Inherits="Masters_Ports" %>

<%@ Register TagPrefix="usrctrl" TagName="AMDVC" Src="~/Usr_Ctrl/usrctrl_GENAMDVC_RightsVer1.1.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="Color" Src="~/Usr_Ctrl/FocusColoring.ascx" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script language='JavaScript' src="../js/Ports.js?v=1" type='text/javascript'></script>
    <script language='javascript' src="../js/UsrCtrl.js"></script>
    <br />
    <br />
    <asp:ScriptManager ID="ScriptManager1" EnablePartialRendering="true" runat="server">
        <Services>
            <asp:ServiceReference Path="~/webservice/PortsService.asmx" />
        </Services>
    </asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <table border="0" cellpadding="0" cellspacing="0" width="500" align="center" class="bor_table">
                <tr>
                    <td class="head">Ports</td>
                </tr>
                <tr>
                    <td height="20">
                        <input id="hidid" type="hidden" runat="server" />
                    </td>
                </tr>
                <tr>
                    <td>
                        <table border="0" cellpadding="0" cellspacing="0" width="500">
                            <tr>
                                <td class="lbl" width="100">Name</td>
                                <td width="300">
                                    <asp:TextBox ID="txtName" runat="server" MaxLength="50" CssClass="txtbox_name" Width="300" TabIndex="1"></asp:TextBox></td>
                                <td width="100">
                                    <div id="divActive">
                                        <asp:CheckBox ID="chkActive" runat="server" Text="Active?" CssClass="lblchkbox" TabIndex="2"></asp:CheckBox></div>
                                </td>
                            </tr>
                             <tr>
                                <td height="5" colspan="3"></td>
                            </tr>
                            <tr>
                                <td class="lbl" width="100">
                                    Code
                                </td>
                                 <td colspan="2">
                                      <asp:TextBox ID="txtCode" runat="server" MaxLength="13" CssClass="txtbox_name" Width="300" TabIndex="3"></asp:TextBox></td>
                                     </td>
                            </tr>
                            <tr>
                                <td height="5" colspan="3"></td>
                            </tr>
                            <tr>
                                <td class="lbl">Country</td>
                                <td colspan="2">
                                    <asp:DropDownList ID="cboCountry" runat="server" CssClass="txtbox" TabIndex="4"></asp:DropDownList></td>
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
    <usrctrl:Color ID="GridColor" runat="server"></usrctrl:Color>
    <br />
</asp:Content>

