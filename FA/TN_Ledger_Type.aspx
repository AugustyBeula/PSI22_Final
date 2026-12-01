<%@ Page Language="VB" MasterPageFile="~/General/MasterPage.master" AutoEventWireup="false" CodeFile="TN_Ledger_Type.aspx.vb" Inherits="Fiance_TN_Ledger_Type" Title="Ledger Type" %>

<%@ Register TagPrefix="usrctrl" TagName="AMDVC" Src="~/Usr_Ctrl/usrctrl_GENAMDVC_RightsVer2.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="Color" Src="~/Usr_Ctrl/FocusColoring.ascx" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script language='JavaScript' src="../js/LedgerTypes.js?v=1.3" type='text/javascript'></script>
    <script language='javascript' src="../js/UsrCtrl.js"></script>
    <br />
    <div>
        <asp:ScriptManager ID="ScriptManager1" EnablePartialRendering="true" runat="server">
            <Services>
                <asp:ServiceReference Path="~/webservice/LedgerTypesService.asmx" />
            </Services>
        </asp:ScriptManager>
        <asp:UpdatePanel ID="UpdatePanelSecond" runat="server" UpdateMode="Conditional" ChildrenAsTriggers="false">
            <ContentTemplate>
                <table border="0" cellpadding="0" cellspacing="0" width="500" class="bor_table" align="center">
                    <tr>
                        <td class="head">Ledger Type</td>
                    </tr>
                    <tr>
                        <td height="20">
                            <input id="hidid" type="hidden" runat="server" /></td>
                    </tr>
                    <tr>
                        <td>
                            <table border="0" cellpadding="0" cellspacing="0" width="500">
                                <tr>
                                    <td class="lbl" width="125">Name</td>
                                    <td width="375">
                                        <asp:TextBox ID="txtName" runat="server" CssClass="txtbox" Width="246" MaxLength="25" TabIndex="1"></asp:TextBox></td>
                                </tr>
                                <tr>
                                    <td height="5" colspan="2"></td>
                                </tr>
                                <tr>
                                    <td class="lbl" width="125">Basic Type</td>
                                    <td width="375">
                                        <asp:DropDownList ID="cboBasicType" runat="server" CssClass="txtbox" Width="250" TabIndex="2"></asp:DropDownList></td>
                                </tr>
                                <tr>
                                    <td height="5" colspan="2"></td>
                                </tr>
                                <tr>
                                    <td width="125"></td>
                                    <td width="375">
                                        <asp:CheckBox ID="chkHasAddress" runat="server" CssClass="lbl_chk" Text="Has Address?" TabIndex="3"></asp:CheckBox></td>
                                </tr>
                                <tr>
                                    <td width="125"></td>
                                    <td width="375">
                                        <div id="divActive">
                                            <asp:CheckBox ID="chkIsActive" TabIndex="4" runat="server" CssClass="lbl_chk" Visible="false" Text="Active?"></asp:CheckBox>
                                        </div>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                    <tr>
                        <td height="15"></td>
                    </tr>
                    <tr>
                        <td align="center">
                            <asp:UpdatePanel ID="UpdatePanelCtrl" runat="server">
                                <ContentTemplate>
                                    <usrctrl:AMDVC ID="AMDVC" runat="server"></usrctrl:AMDVC>
                                     <input id="btnLedgerList" class="btn" tabindex="79" type="button" onclick="fnLedgerList();"
                                                                value="Ledger List" runat="server" />
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>
                    </tr>
                    <tr>
                        <td height="5"></td>
                    </tr>
                </table>
            </ContentTemplate>
        </asp:UpdatePanel>
    </div>
    <usrctrl:Color ID="GridColor" runat="server"></usrctrl:Color>
    <br />
</asp:Content>

