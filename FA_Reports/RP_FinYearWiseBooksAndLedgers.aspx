<%@ Page Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false"
    CodeFile="RP_FinYearWiseBooksAndLedgers.aspx.vb" Inherits="FA_Reports_RP_FinYearWiseBooksAndLedgers"
    Title="FinYearWise Books & Ledgers" %>

<%@ Register Assembly="CrystalDecisions.Web, Version=13.0.2000.0, Culture=neutral, PublicKeyToken=692fbea5521e1304"
    Namespace="CrystalDecisions.Web" TagPrefix="CR" %>
<%@ Register TagPrefix="usrctrl" TagName="SearchList" Src="~/Usr_Ctrl/UsrCtrl_SearchListVer2.ascx" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <script language='javascript' src="../js/FARepBooksAndLedgers.js?v=1.2" type='text/javascript'></script>

    <script language='JavaScript' src="../js/UsrCtrl.js" type='text/javascript'></script>

    <script language='javascript' src="../js/calendar.js" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar-en.js" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar-setup.js" type="text/javascript"></script>

    <br />
    <asp:ScriptManager ID="ScriptManager1" EnablePartialRendering="true" runat="server">
        <Services>
            <asp:ServiceReference Path="~/webservice/FARepSearchList.asmx"></asp:ServiceReference>
        </Services>
    </asp:ScriptManager>
    <table border="0" cellpadding="0" cellspacing="0" width="950" align="center" class="bor_table">
        <tr>
            <td class="head">
                <asp:Label ID="lblHeader" runat="server" CssClass="head"></asp:Label>
            </td>
        </tr>
        <tr>
            <td height="20">
                <asp:HiddenField ID="hidButtunStatus" runat="server" />
                <asp:HiddenField ID="hidLedger" runat="server" />
                <asp:HiddenField ID="hidLedgerID" runat="server" />
                <asp:HiddenField ID="hidAgainstLedgerID" runat="server" />
                <asp:HiddenField ID="hidAgainstLedger" runat="server" />

                <asp:HiddenField ID="hidCusGroupLedger" runat="server" />
                <asp:HiddenField ID="hidCusGroupLedgerID" runat="server" />
            </td>
        </tr>
        <tr>
            <td>
                <table border="0" cellpadding="0" cellspacing="0" width="950" align="center">
                    <tr>
                        <td width="600" valign="top">
                            <table border="0" cellpadding="0" cellspacing="0" width="600">
                                <tr>
                                    <td width="600" valign="top">
                                        <table border="0" cellpadding="0" cellspacing="0" width="600">
                                            <tr>
                                                <td class="lbl">Month
                                                </td>
                                                <td>

                                                    <asp:DropDownList ID="ddlmonth" runat="server" CssClass="txtbox" TabIndex="1" AutoPostBack="true">
                                                        <asp:ListItem Text="Select" Value="-1"></asp:ListItem>
                                                        <asp:ListItem Text="Jan" Value="1"></asp:ListItem>
                                                        <asp:ListItem Text="Feb" Value="2"></asp:ListItem>
                                                        <asp:ListItem Text="Mar" Value="3"></asp:ListItem>
                                                        <asp:ListItem Text="Apr" Value="4"></asp:ListItem>
                                                        <asp:ListItem Text="May" Value="5"></asp:ListItem>
                                                        <asp:ListItem Text="Jun" Value="6"></asp:ListItem>
                                                        <asp:ListItem Text="Jul" Value="7"></asp:ListItem>
                                                        <asp:ListItem Text="Aug" Value="8"></asp:ListItem>
                                                        <asp:ListItem Text="Sep" Value="9"></asp:ListItem>
                                                        <asp:ListItem Text="Oct" Value="10"></asp:ListItem>
                                                        <asp:ListItem Text="Nov" Value="11"></asp:ListItem>
                                                        <asp:ListItem Text="Dec" Value="12"></asp:ListItem>
                                                    </asp:DropDownList>

                                                </td>
                                            </tr>
                                            <tr>
                                                <td height="5" colspan="3"></td>
                                            </tr>
                                            <tr >
                                                
                                                <td class="lbl" width="400px" colspan="2" style="padding-right:50px">Date From
                                                
                                                    <input id="txtDateFrom" runat="server" class="txtbox_date" enabled="false"
                                                        maxlength="50" borderwidth="1px" type="text" readonly="readOnly" tabindex="1" />&nbsp;
                                                        <button id="btnDtFrom" type="reset" causesvalidation="false" class="btn" tabindex="2">
                                                     ...</button> &nbsp &nbsp &nbsp &nbsp
                                               To
                                                
                                                    <input id="txtDateTo" runat="server" class="txtbox_date" enabled="false"
                                                        maxlength="50" borderwidth="1px" type="text" readonly="readOnly" tabindex="3" />&nbsp;
                                        <button id="btnDtTo" type="reset" causesvalidation="false" class="btn" tabindex="4">
                                            ...</button>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td height="5" colspan="4"></td>
                                            </tr>
                                            <tr>
                                                <td class="lbl">Book
                                                </td>
                                                <td colspan="3">
                                                    <asp:DropDownList ID="cboBook" onchange="cboBook_Click();" runat="server" CssClass="txtbox"
                                                        Width="271" TabIndex="6">
                                                    </asp:DropDownList>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td height="5" colspan="4"></td>
                                            </tr>
                                            <tr>
                                                <td class="lbl">Ledger Group
                                                </td>
                                                <td colspan="3">
                                                    <asp:DropDownList ID="cboLedgerGroup" onchange="cboLedgerGroup_Click();" runat="server"
                                                        CssClass="txtbox" Width="271" TabIndex="8">
                                                    </asp:DropDownList>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td height="5" colspan="4"></td>
                                            </tr>
                                            <tr>
                                                <td class="lbl">Voucher Type
                                                </td>
                                                <td colspan="3">
                                                    <asp:DropDownList ID="cboVoucherType" runat="server" CssClass="txtbox" Width="271"
                                                        TabIndex="10">
                                                    </asp:DropDownList>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td height="5" colspan="4"></td>
                                            </tr>
                                            <tr>
                                                <td class="lbl">Amount
                                                </td>
                                                <td colspan="3">
                                                    <table border="0" cellpadding="0" cellspacing="0" width="300">
                                                        <tr>
                                                            <td width="80">
                                                                <asp:DropDownList ID="cboAmount" onchange="CboAmount_Click();" CssClass="txtbox"
                                                                    runat="server" Width="70" TabIndex="12">
                                                                    <asp:ListItem Value="-1">All</asp:ListItem>
                                                                    <asp:ListItem Value="1">></asp:ListItem>
                                                                    <asp:ListItem Value="2">=</asp:ListItem>
                                                                    <asp:ListItem Value="3"><</asp:ListItem>
                                                                    <asp:ListItem Value="4"><=</asp:ListItem>
                                                                    <asp:ListItem Value="5">>=</asp:ListItem>
                                                                    <asp:ListItem Value="6"><></asp:ListItem>
                                                                </asp:DropDownList>
                                                            </td>
                                                            <td>
                                                                <asp:TextBox ID="txtAmount" onkeypress="return PrecessKeyDecimal(this,event)" CssClass="txtbox"
                                                                    runat="server" Width="186" TabIndex="13"></asp:TextBox>
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td height="5" colspan="4"></td>
                                            </tr>
                                            <tr>
                                                <td colspan="4" style="padding-left:150px">
                                                    <asp:Label ID="lblRef" runat="server" CssClass="lbl_red" Text="(Ex : Supp Ref No,Invoice Reference,Cheque Number)"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td height="5" colspan="4"></td>
                                            </tr>
                                            <tr>
                                                <td class="lbl">Reference No
                                                </td>
                                                <td colspan="3">
                                                    <asp:TextBox ID="txtReferenceNo" runat="server" CssClass="txtbox" Width="266" TabIndex="14"
                                                        MaxLength="100" AutoCompleteType="Disabled"></asp:TextBox>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td height="5" colspan="4"></td>
                                            </tr>
                                            <tr>
                                                <td class="lbl">Customer Group
                                                </td>
                                                <td colspan="2">
                                                    <usrctrl:SearchList ID="usrctrlCustomerGroup" TabIndex="15" runat="server" MaxLength="50"
                                                        UsrCtrlWidth="261" ListHeight="170" DelayTime="250" ItemSelectedJsFn="fnCusGroupLedgerSelected();"
                                                        WebServiceName="FARepSearchList" WebFunctionName="GetGroupBasedLedgerList" ValidateJsFn="fnValidateLedger();"
                                                        TextOnChangeJSFn="fnCusGroupLedgerChanged();" UsrCtrlListWidth="400"></usrctrl:SearchList>

                                                </td>
                                            </tr>

                                        </table>
                                    </td>
                                    <td width="600" valign="top">
                                        <table border="0" cellpadding="0" cellspacing="0" width="600">
                                            <tr>
                                                <td width="10"></td>
                                                <td class="lbl">Branch
                                                </td>
                                                <td colspan="2">
                                                    <asp:DropDownList ID="cboBranch" runat="server" CssClass="txtbox" Width="265" TabIndex="5">
                                                    </asp:DropDownList>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td height="5" colspan="3"></td>
                                            </tr>
                                            <tr>
                                                <td width="10"></td>
                                                <td class="lbl">Ledger
                                                </td>
                                                <td colspan="2">
                                                    <usrctrl:SearchList ID="usrctrlLedger" TabIndex="7" runat="server" MaxLength="50"
                                                        UsrCtrlWidth="261" ListHeight="170" DelayTime="250" ItemSelectedJsFn="fnLedgerSelected();"
                                                        WebServiceName="FARepSearchList" WebFunctionName="GetLedgerList" ValidateJsFn="fnValidateLedger();"
                                                        TextOnChangeJSFn="fnLedgerChanged();" UsrCtrlListWidth="420"></usrctrl:SearchList>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td height="2" colspan="3"></td>
                                            </tr>
                                            <tr>
                                                <td width="10"></td>
                                                <td class="lbl">Against Ledger
                                                </td>
                                                <td colspan="2">
                                                    <usrctrl:SearchList ID="usrctrlAgainstLedger" TabIndex="9" runat="server" MaxLength="50"
                                                        UsrCtrlWidth="261" ListHeight="170" DelayTime="250" ItemSelectedJsFn="fnAgainstLedgerSelected();"
                                                        WebServiceName="FARepSearchList" WebFunctionName="GetAgainstLedgerList" ValidateJsFn="fnValidateAgainstLedger();"
                                                        TextOnChangeJSFn="fnAgainstLedgerChanged();" UsrCtrlListWidth="261"></usrctrl:SearchList>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td height="3" colspan="3"></td>
                                            </tr>
                                            <tr>
                                                <td width="10"></td>
                                                <td class="lbl">Totals By
                                                </td>
                                                <td colspan="2">
                                                    <asp:DropDownList ID="cboTotalsBy" runat="server" CssClass="txtbox" Width="265" TabIndex="11">
                                                        <asp:ListItem Value="1">No Totals</asp:ListItem>
                                                        <asp:ListItem Value="2">Every Day</asp:ListItem>
                                                        <asp:ListItem Value="3">Every Week</asp:ListItem>
                                                        <asp:ListItem Value="4">Every Month</asp:ListItem>
                                                    </asp:DropDownList>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td colspan="3" height="5"></td>
                                            </tr>
                                            <tr>
                                                <td width="10"></td>
                                                <td class="lbl">Narration
                                                </td>
                                                <td colspan="2">
                                                    <asp:TextBox ID="txtNarration" CssClass="txtbox" oncopy="return false;" onpaste="return false;"
                                                        runat="server" Enabled="true" Width="261" TabIndex="12" TextMode="multiline"
                                                        Height="60"></asp:TextBox>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td width="10"></td>
                                                <td width="100"></td>
                                                <td>
                                                    <table border="0" cellpadding="0" cellspacing="0" width="350">
                                                        <tr>
                                                            <td width="115">
                                                                <asp:CheckBox ID="chkNarrationRequired" runat="server" Text="Show Narration" CssClass="lbl_chk"
                                                                    TabIndex="16"></asp:CheckBox>
                                                            </td>
                                                            <td colspan="2">
                                                                <asp:CheckBox ID="chkOnNewPage" runat="server" Text="Each Ledger in New Page" CssClass="lbl_chk"
                                                                    TabIndex="17"></asp:CheckBox>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td>
                                                                <asp:CheckBox ID="chkRefNo" runat="server" Text="Show Ref No" CssClass="lbl_chk" TabIndex="18"></asp:CheckBox>
                                                            </td>
                                                            <td>
                                                                <asp:CheckBox ID="chkAsPerDetailsRequired" runat="server" Text="Show As Per Details Breakup"
                                                                    CssClass="lbl_chk" TabIndex="19"></asp:CheckBox>
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                    <tr>
                        <td height="20"></td>
                    </tr>
                    <tr>
                        <td>
                            <table border="0" cellpadding="0" cellspacing="0" width="120" align="center">
                                <tr>
                                    <td>
                                        <asp:Button ID="btnSearch" OnClientClick="return btnSearchBLFinYear_Click();" CssClass="btn"
                                            runat="server" Text="Search" Width="55" TabIndex="20"></asp:Button>
                                    </td>
                                    <td>
                                        <asp:Button ID="btnClear" OnClientClick="buttonStatus(2);" CssClass="btn" runat="server"
                                            Text="Clear" Width="55" TabIndex="21"></asp:Button>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                    <tr>
                        <td height="20"></td>
                    </tr>
                    <tr>
                        <td align="center">
                            <asp:Label ID="lblErrMsg" runat="server" CssClass="error_msg"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <table border="0" cellpadding="0" cellspacing="0" width="1200">
                                <tr>
                                    <td width="60"></td>
                                    <td>
                                        <CR:CrystalReportViewer ID="BooksAndLedgers" runat="server" HyperlinkTarget="_blank" AutoDataBind="true" EnableDrillDown="False" HasDrillUpButton="False" HasSearchButton="False" HasToggleGroupTreeButton="False" ToolPanelView="None"></CR:CrystalReportViewer>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                    <tr>
                        <td height="20"></td>
                    </tr>
                </table>
                <br />
</asp:Content>
