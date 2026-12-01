<%@ Page Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false"
    CodeFile="RP_BooksandLedgersGroupedMultiYear.aspx.vb" Inherits="RP_BooksandLedgersGroupedMultiYear"
    Title="Books And Ledgers Grouped Multi Year" %>

<%@ Register Assembly="CrystalDecisions.Web, Version=13.0.2000.0, Culture=neutral, PublicKeyToken=692fbea5521e1304"
    Namespace="CrystalDecisions.Web" TagPrefix="CR" %>
<%@ Register TagPrefix="usrctrl" TagName="SearchList" Src="~/Usr_Ctrl/UsrCtrl_SearchListVer2.ascx" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <%--<script language='javascript' src="../js/FARepListSearch.js" type='text/javascript' ></script>--%>

    <script language="javascript" src="../js/FARepBooksandLedgersGroupedMultiYr.js?v=1.2"
        type="text/javascript"></script>

    <%--<script language='javascript' src="../js/FARepBooksAndLedgers.js" type='text/javascript'></script>--%>
    <%--<script language='JavaScript' src="../js/UsrCtrl.js" type='text/javascript'><   /script>--%>

    <script language='JavaScript' src="../js/RP_Date_RequestHandler.js" type='text/javascript'></script>

    <script language='javascript' src="../js/calendar.js" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar-en.js" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar-setup.js" type="text/javascript"></script>

    <br />
    <asp:ScriptManager ID="ScriptManager1" EnablePartialRendering="true" runat="server">
        <Services>
            <asp:ServiceReference Path="~/webservice/FARepSearchList.asmx"></asp:ServiceReference>
        </Services>
    </asp:ScriptManager>
    <%-- <asp:UpdatePanel ID="udplMaster" runat="server" ChildrenAsTriggers="false" UpdateMode="Conditional">
   <ContentTemplate>--%>
    <table border="0" cellpadding="0" cellspacing="0" width="950" align="center" class="bor_table">
        <tr>
            <td class="head">
                <asp:Label ID="lblHeader" runat="server"></asp:Label>
            </td>
        </tr>
        <tr>
            <td height="20">
                <asp:HiddenField ID="hidButtunStatus" runat="server" />
                <asp:HiddenField ID="hidLedger" runat="server" />
                <asp:HiddenField ID="hidLedgerID" runat="server" />
                <asp:HiddenField ID="hidCusGroupLedger" runat="server" />
                <asp:HiddenField ID="hidCusGroupLedgerID" runat="server" />
                <asp:HiddenField ID="hidlist_ledger" runat="server" />
            </td>
        </tr>
        <tr>
            <td>
                <%--  <asp:UpdatePanel ID="udplFilters" runat="server" UpdateMode="Conditional">
            <ContentTemplate>--%>
                <table border="0" cellpadding="0" cellspacing="0" width="950">
                    <tr>
                        <!--left-->
                        <td width="500" valign="top">
                            <table border="0" cellpadding="0" cellspacing="0" width="500">
                                <tr>
                                    <td width="400" valign="top">
                                        <table border="0" cellpadding="0" cellspacing="0" width="400">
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
                                                <td height="5" colspan="4"></td>
                                            </tr>
                                            <tr>
                                                <td class="lbl" width="120">Date From
                                                </td>
                                                <td width="130">
                                                    <input id="txtDateFrom" runat="server" class="txtbox_date" enabled="false" width="70px"
                                                        maxlength="50" borderwidth="1px" type="text" readonly="readOnly" tabindex="1" />&nbsp;
                                                    <button id="btnDtFrom" type="reset" causesvalidation="false" class="btn" tabindex="2">
                                                        ...</button>
                                                </td>
                                                <td class="lbl" width="40">To
                                                </td>
                                                <td width="210">
                                                    <input id="txtDateTo" runat="server" class="txtbox_date" enabled="false" width="70px"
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
                                                        Width="279" TabIndex="7">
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
                                                    <asp:DropDownList ID="cboVoucherType" runat="server" CssClass="txtbox" Width="279"
                                                        TabIndex="8">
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
                                                                    runat="server" Width="70" TabIndex="9">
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
                                                                    runat="server" Width="195" TabIndex="10"></asp:TextBox>
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td height="5" colspan="4"></td>
                                            </tr>
                                            <tr>
                                                <td class="lbl">Customer Group
                                                </td>
                                                <td colspan="3">
                                                    <table border="0" cellpadding="0" cellspacing="0" width="330">
                                                        <tr>
                                                            <td width="285">
                                                                <usrctrl:SearchList ID="usrctrlCustomer" TabIndex="11" runat="server" MaxLength="50"
                                                                    UsrCtrlWidth="275" ListHeight="170" DelayTime="250" ItemSelectedJsFn="fnCusGroupLedgerSelected();"
                                                                    WebServiceName="FARepSearchList" WebFunctionName="GetGroupBasedLedgerList" ValidateJsFn="fnValidateCusGroupLedger();"
                                                                    TextOnChangeJSFn="fnCusGroupLedgerChanged();" UsrCtrlListWidth="276"></usrctrl:SearchList>
                                                            </td>
                                                            <td>
                                                                <asp:Button ID="btnAdd_Custom" CssClass="btn" runat="server" Text="Add" Width="40" OnClientClick="fnAddCustomerValidation();"
                                                                    TabIndex="12"></asp:Button>
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td height="5" colspan="4"></td>
                                            </tr>
                                            <tr>
                                                <td class="lbl">Ledger
                                                </td>
                                                <td colspan="3">
                                                    <table border="0" cellpadding="0" cellspacing="0" width="380">
                                                        <tr>
                                                            <td width="280">
                                                                <usrctrl:SearchList ID="usrctrlLedger" TabIndex="14" runat="server" MaxLength="50"
                                                                    UsrCtrlWidth="275" ListHeight="170" DelayTime="250" ItemSelectedJsFn="fnLedgerSelected();"
                                                                    WebServiceName="FARepSearchList" WebFunctionName="GetLedgerCustomerList" ValidateJsFn="fnValidateLedger();"
                                                                    TextOnChangeJSFn="fnLedgerChanged();" UsrCtrlListWidth="420"></usrctrl:SearchList>
                                                            </td>
                                                            <td width="3"></td>
                                                            <td>
                                                                <asp:Button ID="btnAdd" CssClass="btn" runat="server" Text="Add" Width="40" OnClientClick="fnAddLedgerValidation();" TabIndex="15"></asp:Button>
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td height="5" colspan="4"></td>
                                            </tr>
                                            <tr>
                                                <td class="lbl">Narration
                                                </td>
                                                <td colspan="3">
                                                    <asp:TextBox ID="txtNarration" CssClass="txtbox" oncopy="return false;" onpaste="return false;"
                                                        runat="server" Width="275" Enabled="true" TabIndex="20" TextMode="multiline"
                                                        MaxLength="500" Height="60"></asp:TextBox>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td height="5" colspan="4"></td>
                                            </tr>
                                            <tr>
                                                <td></td>
                                                <td width="320" colspan="3"></td>
                                            </tr>
                                        </table>
                                    </td>
                                    <!--End Left-->
                                    <!--Right-->
                                    <td width="450" valign="top">
                                        <table border="0" cellpadding="0" cellspacing="0" width="450">
                                            <tr>
                                                <td class="lbl" width="50">Branch
                                                </td>
                                                <td width="200">
                                                    <asp:DropDownList ID="cboBranch" runat="server" CssClass="txtbox" 
                                                        Width="180" TabIndex="5">
                                                    </asp:DropDownList>
                                                </td>
                                                <td class="lbl" width="150">Totals By
                                                </td>
                                                <td width="185">
                                                    <asp:DropDownList ID="cboTotalsBy" runat="server" CssClass="txtbox" Width="145" TabIndex="6">
                                                        <asp:ListItem Value="1">No Totals</asp:ListItem>
                                                        <asp:ListItem Value="2">Every Day</asp:ListItem>
                                                        <asp:ListItem Value="3">Every Week</asp:ListItem>
                                                        <asp:ListItem Value="4">Every Month</asp:ListItem>
                                                    </asp:DropDownList>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td height="5" colspan="4"></td>
                                            </tr>
                                            <tr>
                                                <td class="lbl" style="padding-top: 105px;">
                                                    <asp:Button ID="btnRemove" CssClass="btn" runat="server" Text="Remove" Width="60"
                                                        TabIndex="13"></asp:Button>
                                                </td>
                                                <td colspan="3" valign="top">
                                                    <table border="0" cellpadding="0" cellspacing="0" width="400">
                                                        <tr>
                                                            <td>
                                                                <asp:Panel ID="Panel1" runat="server" Height="166" Width="392" ScrollBars="Horizontal">
                                                                    <asp:ListBox ID="lstbox_ledger" runat="server" TabIndex="19" Width="393" Height="166px"></asp:ListBox>
                                                                </asp:Panel>
                                                            </td>
                                                        </tr>
                                                    </table>

                                                </td>
                                            </tr>
                                            <tr>
                                                <td height="5" colspan="4"></td>
                                            </tr>
                                            <tr>
                                                <td height="5" colspan="4"></td>
                                            </tr>
                                            <tr>
                                                <td height="5" colspan="4"></td>
                                            </tr>
                                            <tr>
                                                <td></td>
                                                <td colspan="3">
                                                    <table border="0" cellpadding="0" cellspacing="0" width="320">
                                                        <tr>
                                                            <td width="120">
                                                                <asp:CheckBox ID="chkNarrationRequired" runat="server" Text="Show Narration" CssClass="lbl_chk"
                                                                    TabIndex="16"></asp:CheckBox>
                                                            </td>
                                                            <td colspan="2">
                                                                <asp:CheckBox ID="chkAsPerDetailsRequired" runat="server" Text="Show As Per Details Breakup"
                                                                    CssClass="lbl_chk" TabIndex="17"></asp:CheckBox>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td colspan="3">
                                                                <asp:RadioButton ID="chkCombinedLedger" runat="server" CssClass="lbl_chk" Text="Combined Ledgers"
                                                                    value="1" TabIndex="18" GroupName="optpaymode" Checked="true"></asp:RadioButton>
                                                                <asp:RadioButton ID="chkSeparateLedger" runat="server" CssClass="lbl_chk" Text="Separate Ledgers"
                                                                    value="2" TabIndex="19" GroupName="optpaymode" Checked="false"></asp:RadioButton>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td>
                                                                <asp:CheckBox ID="chkRefNo" runat="server" CssClass="lbl_chk" Text="Show RefNo" TabIndex="20"></asp:CheckBox>
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                    <!--End Right-->
                                </tr>
                            </table>
                            <%--  </ContentTemplate>--%>
                            <%-- <Triggers>
            <asp:AsyncPostBackTrigger ControlID="btnRemove" EventName="Click" />
            </Triggers>--%>
                            <%--</asp:UpdatePanel>--%>
                        </td>
                    </tr>
                    <tr>
                        <td height="20"></td>
                    </tr>
                    <tr>
                        <td>
                            <%--   <asp:UpdatePanel ID="udplCtrlBut" runat="server" UpdateMode="Conditional">
            <ContentTemplate>--%>
                            <table border="0" cellpadding="0" cellspacing="0" width="120" align="center">
                                <tr>
                                    <td>
                                        <asp:Button ID="btnSearch" OnClientClick="return btnSearchBLFinYear_Click();" CssClass="btn"
                                            runat="server" Text="Search" Width="55" TabIndex="21"></asp:Button>
                                    </td>
                                    <td>
                                        <asp:Button ID="btnClear" OnClientClick="buttonStatus(2);" CssClass="btn" runat="server"
                                            Text="Clear" Width="55" TabIndex="22"></asp:Button>
                                    </td>
                                </tr>
                            </table>
                            <%--  </ContentTemplate>
            </asp:UpdatePanel>--%>
                        </td>
                    </tr>
                    <tr>
                        <td height="10"></td>
                    </tr>
                    <tr>
                        <td align="center">
                            <asp:Label ID="lblErrMsg" runat="server" CssClass="error_msg" Visible="False"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <%--<asp:UpdatePanel ID="udplCry" runat="server" UpdateMode="Conditional" >
            <ContentTemplate>--%>
                            <table border="0" cellpadding="0" cellspacing="0" width="900">
                                <tr>
                                    <td width="60"></td>
                                    <td>
                                        <CR:CrystalReportViewer ID="BooksAndLedgersGrouped" runat="server" HyperlinkTarget="_blank" AutoDataBind="true"
                                            EnableDrillDown="False" HasDrillUpButton="False" HasSearchButton="False"
                                            HasToggleGroupTreeButton="False" ToolPanelView="None"></CR:CrystalReportViewer>
                                    </td>
                                </tr>
                            </table>
                            <%--   </ContentTemplate>
            </asp:UpdatePanel>--%>
                        </td>
                    </tr>
                </table>
                <%--  </ContentTemplate>
   </asp:UpdatePanel>--%>
                <br />
</asp:Content>
