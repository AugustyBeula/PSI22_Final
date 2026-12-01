<%@ Page Language="VB" MasterPageFile="~/General/MasterPage.master" AutoEventWireup="false" CodeFile="TN_Ledger_Binding.aspx.vb" Inherits="FA_TN_Ledger_Binding" Title="Ledger Binding" %>

<%@ Register TagPrefix="usrctrl" TagName="AMDVC" Src="~/Usr_Ctrl/usrctrl_GENAMDVC_RightsVer2.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="Color" Src="~/Usr_Ctrl/FocusColoring.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="SearchList" Src="~/Usr_Ctrl/UsrCtrl_SearchListVer2.ascx" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div>
        <br />
        <script language='JavaScript' src='../js/Ledger_Binding.js?v=1.7' type='text/javascript'></script>
        <script language='javascript' type='text/javascript' src='../js/UsrCtrl.js'></script>
        <asp:ScriptManager ID="ScriptManager1" EnablePartialRendering="true" runat="server">
            <Services>
                <asp:ServiceReference Path="~/webservice/LedgerBindingService.asmx" />
                <asp:ServiceReference Path="~/WebService/SearchList.asmx"></asp:ServiceReference>
            </Services>
        </asp:ScriptManager>
        <asp:UpdatePanel ID="UpdatePanelSecond" runat="server" UpdateMode="conditional">
            <ContentTemplate>
                <table class="bor_table" cellspacing="0" cellpadding="0" width="500" align="center" border="0">
                    <tbody>
                        <tr>
                            <td class="head">Ledger Binding</td>
                        </tr>
                        <tr>
                            <td height="20">
                                <asp:HiddenField ID="hidServTaxLedgerID" runat="server"></asp:HiddenField>
                                <asp:HiddenField ID="hidRoundOffLedgerID" runat="server"></asp:HiddenField>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <table cellspacing="0" cellpadding="0" width="500" border="0">
                                    <tbody>
                                        <tr>
                                            <td class="lbl" width="170">Cash Ledger</td>
                                            <td>
                                                <asp:DropDownList ID="cboCashLedger" TabIndex="1" runat="server" Width="175" CssClass="txtbox">
                                                    <asp:ListItem Value="-1">Select</asp:ListItem>
                                                </asp:DropDownList>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td colspan="2" height="5"></td>
                                        </tr>
                                        <tr>
                                            <td class="lbl">Credit Card Ledger</td>
                                            <td>
                                                <asp:DropDownList ID="cboCreditCardLedger" TabIndex="2" runat="server" Width="175" CssClass="txtbox">
                                                    <asp:ListItem Value="-1">Select</asp:ListItem>
                                                </asp:DropDownList>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td colspan="2" height="5"></td>
                                        </tr>
                                        <tr>
                                            <td class="lbl">Labour Charges</td>
                                            <td>
                                                <asp:DropDownList ID="cboLabourCharges" TabIndex="3" runat="server" Width="175" CssClass="txtbox">
                                                    <asp:ListItem Value="-1">Select</asp:ListItem>
                                                </asp:DropDownList>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td colspan="2" height="5"></td>
                                        </tr>
                                        <tr>
                                            <td class="lbl">Service Tax</td>
                                            <td>
                                                <usrctrl:SearchList ID="usrctrlServiceTax" TabIndex="4" runat="server" MaxLength="50" UsrCtrlWidth="170" ListHeight="170" DelayTime="250" ItemSelectedJsFn="fnServTaxLedgerSelected();" WebServiceName="SearchList" WebFunctionName="GetLedgersForBinding" ValidateJsFn="fnServTaxParam();"></usrctrl:SearchList>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td colspan="2" height="3"></td>
                                        </tr>
                                        <tr>
                                            <td class="lbl">STC Purchase</td>
                                            <td>
                                                <asp:DropDownList ID="cboSTCPurchase" TabIndex="5" runat="server" Width="175" CssClass="txtbox">
                                                    <asp:ListItem Value="-1">Select</asp:ListItem>
                                                </asp:DropDownList>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td colspan="2" height="5"></td>
                                        </tr>
                                        <tr>
                                            <td class="lbl">STC Sales</td>
                                            <td>
                                                <asp:DropDownList ID="cboSTCSales" TabIndex="6" runat="server" Width="175" CssClass="txtbox">
                                                    <asp:ListItem Value="-1">Select</asp:ListItem>
                                                </asp:DropDownList>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td colspan="2" height="5"></td>
                                        </tr>
                                        <tr>
                                            <td class="lbl">Round Off</td>
                                            <td>
                                                <usrctrl:SearchList ID="usrctrlRoundoff" TabIndex="7" runat="server" MaxLength="50" UsrCtrlWidth="170" ListHeight="170" DelayTime="250" ItemSelectedJsFn="fnRoundOffLedgerSelected();" WebServiceName="SearchList" WebFunctionName="GetLedgersForBinding" ValidateJsFn="fnRoundOffParam();"></usrctrl:SearchList>
                                            </td>
                                        </tr>
                                    </tbody>
                                </table>
                            </td>
                        </tr>
                        <tr>
                            <td style="height: 20px"></td>
                        </tr>
                        <tr>
                            <td align="center">
                                <asp:UpdatePanel ID="UpdatePanelCtrl" runat="server" UpdateMode="conditional">
                                    <ContentTemplate>
                                        <usrctrl:AMDVC ID="AMDVC" runat="server"></usrctrl:AMDVC>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </td>
                        </tr>
                    </tbody>
                </table>
            </ContentTemplate>
        </asp:UpdatePanel>
        <usrctrl:Color ID="GridColor" runat="server"></usrctrl:Color>
    </div>
    <br />
</asp:Content>

