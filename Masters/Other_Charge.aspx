<%@ Page Language="VB" MasterPageFile="~/General/MasterPage.master" AutoEventWireup="false"
    CodeFile="Other_Charge.aspx.vb" Inherits="Masters_Other_Charge" Title="Other Charge" %>

<%@ Register TagPrefix="usrctrl" TagName="AMDVC" Src="~/Usr_Ctrl/usrctrl_GENAMDVC_RightsVer1.1.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="Color" Src="~/Usr_Ctrl/FocusColoring.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="SearchList" Src="~/Usr_Ctrl/UsrCtrl_SearchListVer2.ascx" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <script language='JavaScript' src='../js/OtherCharges.js?v=1.3' type='text/javascript'></script>

    <script language='javascript' type='text/javascript' src='../js/UsrCtrl.js'></script>

    <asp:ScriptManager ID="ScriptManager1" runat="server">
        <Services>
            <asp:ServiceReference Path="~/webservice/OtherChargeService.asmx" />
            <asp:ServiceReference Path="~/WebService/SearchList.asmx"></asp:ServiceReference>
        </Services>
    </asp:ScriptManager>
    <br />
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <table class="bor_table" cellspacing="0" cellpadding="0" width="500" align="center"
                border="0">
                <tbody>
                    <tr>
                        <td class="head">
                            Other Charge
                        </td>
                    </tr>
                    <tr>
                        <td height="20">
                            <input id="hidid" type="hidden" runat="server" /><asp:HiddenField ID="hid_LedgerID"
                                runat="server"></asp:HiddenField>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <table cellspacing="0" cellpadding="0" width="500" border="0">
                                <tbody>
                                    <tr>
                                        <td class="lbl" width="100">
                                            Name
                                        </td>
                                        <td width="300">
                                            <asp:TextBox ID="txtName" TabIndex="1" runat="server" Width="300" MaxLength="50"
                                                CssClass="txtbox_name"></asp:TextBox>
                                        </td>
                                        <td width="100">
                                            <div id="divActive">
                                                <asp:CheckBox ID="chkActive" TabIndex="2" runat="server" CssClass="lblchkbox" Text="Active?"
                                                    Visible="false"></asp:CheckBox></div>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td colspan="3" height="5">
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td class="lbl">
                                            Ledger
                                        </td>
                                        <td colspan="2">
                                            <usrctrl:SearchList ID="usrctrlLedger" TabIndex="1" runat="server" MaxLength="50"
                                                UsrCtrlWidth="300" ListHeight="75" DelayTime="250" ItemSelectedJsFn="fnLedgerselected();"
                                                WebFunctionName="GetLedgersForBinding" WebServiceName="SearchList" ValidateJsFn="fnLAIEParam();">
                                            </usrctrl:SearchList>
                                            <%--<asp:TextBox id="txtLedger" tabIndex=3 onkeypress="return PrecessKeyNumeric(this,event)" runat="server" CssClass="txtbox" MaxLength="10"></asp:TextBox>--%>&nbsp;<%--<asp:Button id="btnLedger" tabIndex=4 runat="server" CssClass="btn" Text="Search"></asp:Button>--%>
                                        </td>
                                    </tr>
                                        <tr>
                                        <td colspan="3" height="5">
                                        </td>
                                    </tr>
                                    <tr>
                                   <%-- <td>
                                    <table cellspacing="0" cellpadding="0" width="500" border="0">
                                    <tr>
                                    <td>
                                    </td>--%>
                                    <td class ="lbl" width="100">
                                    SAC Code
                                    </td>
                                    <td width="100">
                                    <asp:TextBox ID="txtSACCode" runat ="server" CssClass="txtbox_no" onkeypress="return ProcessKeyAlfaNumericNew(this,event)"  Width ="100" TabIndex="4" MaxLength ="8"></asp:TextBox>
                                    </td>
                                    <td width="100">
                                      <asp:CheckBox ID="chkTaxable" TabIndex="5" runat="server" CssClass="lblchkbox" Text="Taxable?"></asp:CheckBox></div>
                                    </td>
                                  <%--  </tr>
                                    </table>
                                    </td>--%>
                                    </tr>
                                </tbody>
                            </table>
                        </td>
                    </tr>
                     <tr>
                  
                </tr>
                    <tr>
                        <td height="20">
                        </td>
                    </tr>
                    <tr>
                        <td align="center">
                            <usrctrl:AMDVC ID="AMDVC" runat="server"></usrctrl:AMDVC>
                        </td>
                    </tr>
                    <tr>
                        <td height="5">
                        </td>
                    </tr>
                </tbody>
            </table>
        </ContentTemplate>
    </asp:UpdatePanel>
    <usrctrl:Color ID="GridColor" runat="server"></usrctrl:Color>
    <br />
</asp:Content>
