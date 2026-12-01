<%@ Page Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false" CodeFile="TN_Despatch_Advice.aspx.vb" Inherits="Sales_TN_Despatch_Advice" Title="Despatch Advice" %>

<%@ Register TagPrefix="usrctrl" TagName="AMDVC" Src="~/Usr_Ctrl/usrctrl_GENAMDVC_RightsVer2.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="Color" Src="~/Usr_Ctrl/FocusColoring.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="SearchList" Src="~/Usr_Ctrl/UsrCtrl_SearchListVer2.ascx" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <br />
    <br />
    <script language="javascript" src="../js/DespatchAdvice.js?ver1.2" type="text/javascript"></script>
    <script language='javascript' src="../js/calendar.js" type="text/javascript"></script>
    <script language='javascript' src="../js/calendar-en.js" type="text/javascript"></script>
    <script language='javascript' src="../js/calendar-setup.js" type="text/javascript"></script>
    <script language='javascript' src="../js/UsrCtrl.js"></script>

    <asp:ScriptManager ID="ScriptManager1" EnablePartialRendering="true" runat="server">
        <Services>
            <asp:ServiceReference Path="../WebService/DespatchAdvice.asmx" />
            <asp:ServiceReference Path="../WebService/SearchList.asmx" />
        </Services>
    </asp:ScriptManager>

    <table border="0" cellpadding="0" cellspacing="0" width="550" align="center" class="bor_table">
        <tr>
            <td class="head">Despatch Advice</td>
        </tr>
        <tr>
            <td height="20"></td>
        </tr>
        <asp:HiddenField ID="hidCurrentDt" runat="server"></asp:HiddenField>
        <asp:HiddenField ID="hidempid" runat="server"></asp:HiddenField>
        <input id="hidSaleID" type="hidden" runat="server" />
        <tr>
            <td>
                <table border="0" cellpadding="0" cellspacing="0" width="550">
                    <tr>
                        <td class="lbl" width="140">Invoice No</td>
                        <td width="120">
                            <usrctrl:SearchList ID="usrctrlInvoiceNo" TabIndex="1" runat="server" UsrCtrlWidth="100" UsrCtrlListWidth="105" MaxLength="50" ListHeight="170" DelayTime="250" ItemSelectedJsFn="fninvoicenoselected();" WebServiceName="DespatchAdvice" WebFunctionName="fnInvoiceNo"></usrctrl:SearchList>
                        </td>
                        <td class="lbl" width="90">Invoice Date</td>
                        <td width="220">
                            <asp:UpdatePanel ID="UpdatePaneldate" runat="server" UpdateMode="Conditional">
                                <ContentTemplate>
                                    <asp:TextBox ID="txtDate" TabIndex="2" runat="server" CssClass="txtbox_disable" MaxLength="50" Enabled="false"></asp:TextBox>&nbsp;
                                    <div style="position: absolute" id="divdt" runat="server"></div>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>
                    </tr>
                    <tr>
                        <td height="2" colspan="4"></td>
                    </tr>
                    <tr>
                        <td class="lbl" style="height: 23px">Customer</td>
                        <td colspan="3" style="height: 23px">
                            <asp:TextBox ID="txtCustomer" runat="server" CssClass="txtbox" TabIndex="4" Enabled="false" Width="309"></asp:TextBox></td>
                    </tr>
                    <tr>
                        <td height="4" colspan="4"></td>
                    </tr>
                    <tr>
                        <td class="lbl">Despatch Ref No</td>
                        <td>
                            <asp:TextBox ID="txtDespatchRefNo" runat="server" CssClass="txtbox" Width="100" TabIndex="5"></asp:TextBox></td>
                        <td class="lbl">Despatch Date</td>
                        <td>
                            <asp:UpdatePanel ID="UpdatePanelDespatchDate" runat="server" UpdateMode="Conditional">
                                <ContentTemplate>
                                    <table>
                                        <tr>
                                            <td>
                                                <asp:TextBox ID="txtDespatchDate" TabIndex="6" runat="server" CssClass="txtbox_disable" MaxLength="50" Enabled="false"></asp:TextBox>&nbsp;
                                            </td>
                                            <td style="padding-bottom: 20px;">
                                                <div style="position: absolute" id="divDespatchdt" runat="server">
                                                    <button id="btnDespatchreqdt" class="btn" tabindex="7" type="reset" causesvalidation="false">...</button>
                                                </div>
                                            </td>
                                        </tr>
                                    </table>


                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>
                    </tr>
                    <tr>
                        <td height="4" colspan="4"></td>
                    </tr>
                    <tr>
                        <td class="lbl">Despatch Thru</td>
                        <td colspan="3">
                            <asp:TextBox ID="txtDespatchThru" runat="server" CssClass="txtbox" TabIndex="8" Width="309"></asp:TextBox></td>
                    </tr>
                    <tr>
                        <td height="15" colspan="4"></td>
                    </tr>
                </table>
                <tr>
                    <td align="center">
                        <asp:UpdatePanel ID="UpdatePanelCtrl" runat="server" UpdateMode="Conditional">
                            <ContentTemplate>
                                <usrctrl:AMDVC ID="AMDVC" runat="server"></usrctrl:AMDVC>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                </tr>
                <tr>
                    <td height="5"></td>
                </tr>
            </td>
        </tr>
    </table>
    <usrctrl:Color ID="GridColor" runat="server"></usrctrl:Color>
    <br />
</asp:Content>

