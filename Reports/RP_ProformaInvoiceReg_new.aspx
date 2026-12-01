<%@ Page Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false"
    CodeFile="RP_ProformaInvoiceReg_new.aspx.vb" Inherits="Reports_RP_ProformaInvoiceRegNew"
    Title="Proforma Invoice Register" %>

<%@ Register Assembly="CrystalDecisions.Web, Version=13.0.2000.0, Culture=neutral, PublicKeyToken=692fbea5521e1304"
    Namespace="CrystalDecisions.Web" TagPrefix="CR" %>
<%@ Register TagPrefix="usrctrl" TagName="SearchList" Src="~/Usr_Ctrl/UsrCtrl_SearchListVer2.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="CustomerProperty" Src="~/Usr_Ctrl/UsrCtrk_CustProperty_Search.ascx" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <script language='javascript' src="../js/RP_Date_RequestHandler.js" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar.js" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar-en.js" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar-setup.js" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar1.js" type="text/javascript"></script>

    <%--<script language='javascript' src="../js/RP_DateCompare.js" type="text/javascript"></script>--%>

    <script language='javascript' src="../js/ideavalidation.js" type="text/javascript"></script>

    <%--<script language='javascript' src="../js/RP_ProformaInvoice_new.js" type="text/javascript"></script>--%>

    <script language='javascript' src="../js/UsrCtrlCustProperty.js" type="text/javascript"></script>

    <script language='javascript' src="../js/ProformainvoicedateNo.js" type="text/javascript"></script>

    <br />
    <asp:ScriptManager ID="ScriptManager1" EnablePartialRendering="true" runat="server">
        <Services>
            <asp:ServiceReference Path="~/webservice/SearchList.asmx"></asp:ServiceReference>
        </Services>
    </asp:ScriptManager>
    <table border="0" cellpadding="0" cellspacing="0" width="900" class="bor_table" align="center">
        <tr>
            <td class="head">
                Proforma Invoice Register Report
            </td>
        </tr>
        <tr>
            <td height="20">
                <asp:HiddenField ID="hidCurrDt" runat="server" />
                <asp:HiddenField ID="hiditem" runat="server" />
                <asp:HiddenField ID="hidCustomer" runat="server" />
                <asp:HiddenField ID="hidExec" runat="server" />
                <asp:HiddenField ID="hidExecname" runat="server" />
                <asp:HiddenField ID="hidItemID" runat="server" />
                <asp:HiddenField ID="hidoption" runat="server" />
                <asp:HiddenField runat="server" ID="hidPartNumber" />
                <asp:HiddenField ID="hidCustID" runat="server" />
                <asp:HiddenField ID="hidCustName" runat="server" />
            </td>
        </tr>
        <tr>
            <td>
                <table border="0" cellpadding="0" cellspacing="0" width="900">
                    <tr>
                        <!--left-->
                        <td width="450" valign="top">
                            <table border="0" cellpadding="0" cellspacing="0" width="450">
                                <tr>
                                    <td class="lbl" width="100">
                                        V.Date From
                                    </td>
                                    <td width="150">
                                        <input id="txtDateFrom" runat="server" class="txtbox_date" enabled="false" width="80px"
                                            maxlength="50" borderwidth="1px" type="text" readonly="readOnly" tabindex="1" />&nbsp;
                                        <button id="btndtfrm" type="reset" causesvalidation="false" class="btn" tabindex="2">
                                                ...</button>
                                    </td>
                                    <td class="lbl" width="30">
                                        To
                                    </td>
                                    <td width="170">
                                        <input id="txtDateTo" runat="server" borderwidth="1px" maxlength="50" width="80px"
                                            enabled="false" class="txtbox_date" type="text" readonly="readOnly" tabindex="3" />&nbsp;
                                        <button class="btn" id="btnreqdt" type="reset" causesvalidation="false" tabindex="4">
                                                ...</button>
                                    </td>
                                </tr>
                                <tr>
                                    <td height="4" colspan="4">
                                    </td>
                                </tr>
                                <tr>
                                    <td class="lbl" width="100">
                                        Customer
                                    </td>
                                    <td colspan="3" width="350">
                                        <table border="0" cellpadding="0" cellspacing="0" width="350">
                                            <td width="293">
                                                <usrctrl:SearchList ID="usrctrlCustomer" runat="server" MaxLength="50" UsrCtrlWidth="284"
                                                    ListHeight="170" DelayTime="250" ItemSelectedJsFn="fnCustomerSelected();" ValidateJsFn="fnCustomerValidate();"
                                                    WebServiceName="SearchList" WebFunctionName="GetCustData" UsrCtrlListWidth="450"
                                                    TabIndex="7"></usrctrl:SearchList>
                                            </td>
                                            <td width="57">
                                                <input id="btnCustSearch" class="btn" tabindex="0" onclick="fnCustomerSearch(1);"
                                                    type="button" value="..." runat="server" />
                                            </td>
                                        </table>
                                    </td>
                                </tr>
                                <tr>
                                    <td height="4" colspan="4">
                                    </td>
                                </tr>
                                <tr>
                                    <td class="lbl">
                                        Part Number
                                    </td>
                                    <td colspan="3">
                                        <usrctrl:SearchList ID="usrctrlPartNumber" runat="server" MaxLength="50" UsrCtrlWidth="284"
                                            ListHeight="170" DelayTime="250" ItemSelectedJsFn="fnItemselectedPart();" WebServiceName="SearchList"
                                            WebFunctionName="GetItemData" UsrCtrlListWidth="275" TabIndex="9" ValidateJsFn="fnPartNumberValidate();">
                                        </usrctrl:SearchList>
                                    </td>
                                </tr>
                                <tr>
                                    <td height="4" colspan="4">
                                    </td>
                                </tr>
                                <tr>
                                    <td class="lbl">
                                        S.Executive
                                    </td>
                                    <td colspan="3">
                                        <usrctrl:SearchList ID="usrctrlExec" runat="server" MaxLength="50" UsrCtrlWidth="284"
                                            ListHeight="170" DelayTime="250" ItemSelectedJsFn="fnExecutiveSelected();" ValidateJsFn="fnExecutiveValidate();"
                                            WebServiceName="SearchList" WebFunctionName="fnAllBranchExecutives" UsrCtrlListWidth="275"
                                            TabIndex="11"></usrctrl:SearchList>
                                    </td>
                                </tr>
                                <tr>
                                    <td height="4" colspan="4">
                                    </td>
                                </tr>
                                <tr>
                                    <td class="lbl">
                                        Against
                                    </td>
                                    <td>
                                        <asp:DropDownList ID="cboBillAgainst" runat="server" CssClass="txtbox" TabIndex="13"
                                            Width="103" onchange="return fnTypechange(1);">
                                            <asp:ListItem Value="0">All</asp:ListItem>
                                            <asp:ListItem Value="1">Direct</asp:ListItem>
                                            <asp:ListItem Value="2">Sales Order</asp:ListItem>
                                            <asp:ListItem Value="3">DC Sales </asp:ListItem>
                                            <asp:ListItem Value="4">Job No</asp:ListItem>
                                            <asp:ListItem Value="5">AMC</asp:ListItem>
                                        </asp:DropDownList>
                                    </td>
                                    <td>
                                        <asp:Label ID="lblChargeType" runat="server" Text="Option" CssClass="lbl"></asp:Label>
                                    </td>
                                    <td>
                                        <asp:DropDownList ID="cbochargetype" runat="server" CssClass="txtbox" Width="103"
                                            TabIndex="13">
                                            <asp:ListItem Value="0">All</asp:ListItem>
                                            <asp:ListItem Value="1">Spare</asp:ListItem>
                                            <asp:ListItem Value="2">Labour Charge</asp:ListItem>
                                            <asp:ListItem Value="3">Both</asp:ListItem>
                                        </asp:DropDownList>
                                    </td>
                                </tr>
                            </table>
                        </td>
                        <!--endleft-->
                        <!--right-->
                        <td width="450" valign="top">
                            <table border="0" cellspacing="0" cellpadding="0" width="450">
                                <tr>
                                    <td class="lbl" width="100">
                                        V.No From
                                    </td>
                                    <td width="115" onkeypress="if ( isNaN( String.fromCharCode(event.keyCode) )) return false;">
                                        <asp:TextBox runat="server" ID="txtVoucherFrom" CssClass="txtbox" Width="100" TabIndex="5"></asp:TextBox>
                                    </td>
                                    <td class="lbl" width="70">
                                        To
                                    </td>
                                    <td width="150" onkeypress="if ( isNaN( String.fromCharCode(event.keyCode) )) return false;">
                                        <asp:TextBox runat="server" ID="txtVoucherTo" CssClass="txtbox" Width="102" TabIndex="6"></asp:TextBox>
                                    </td>
                                </tr>
                                <%-- <tr>
                                    <td height="5" colspan="4">
                                    </td>
                                </tr>--%>
                                <%-- <tr>
                                    <td class="lbl" width="100">
                                        Stock Point</td>
                                    <td colspan="3" width="325">
                                        <asp:DropDownList ID="cboStockPoint" runat="server" CssClass="txtbox" TabIndex="8"
                                            Width="298">
                                        </asp:DropDownList></td>
                                </tr>--%>
                                <tr>
                                    <td height="5" colspan="4">
                                    </td>
                                </tr>
                                <tr>
                                    <td class="lbl" width="100">
                                        Item
                                    </td>
                                    <td colspan="3" width="325">
                                        <usrctrl:SearchList ID="usrctrlItem" runat="server" MaxLength="50" UsrCtrlWidth="294"
                                            ListHeight="170" DelayTime="250" ItemSelectedJsFn="fnItemselected();" WebServiceName="SearchList"
                                            WebFunctionName="GetUsrCtrlItemName" UsrCtrlListWidth="275" TabIndex="10"></usrctrl:SearchList>
                                    </td>
                                </tr>
                                <tr>
                                    <td height="3" colspan="4">
                                    </td>
                                </tr>
                                <tr>
                                    <td class="lbl" width="100">
                                        Tax
                                    </td>
                                    <td colspan="3" width="325">
                                        <asp:DropDownList runat="server" CssClass="txtbox" ID="CboTax" TabIndex="12" Width="298">
                                        </asp:DropDownList>
                                    </td>
                                </tr>
                                <%-- <tr>
                                    <td height="5" colspan="4">
                                    </td>
                                </tr>
                                <tr>--%>
                                <%--<td class="lbl">Type</td>
<td>
<asp:DropDownList ID="cboInvoiceType" runat="server" CssClass="txtbox" Width="103" TabIndex="14">
<asp:ListItem Value="0">All</asp:ListItem>
<asp:ListItem Value="1">Cash</asp:ListItem>
<asp:ListItem Value="2">Credit</asp:ListItem>
<asp:ListItem Value="3">Card</asp:ListItem>
</asp:DropDownList>
</td>
<td class="lbl">Sale Type</td>
<td>
<asp:DropDownList ID="cboSaleVoucherType" runat="server" CssClass="txtbox" Width="106" TabIndex="15">
<asp:ListItem>All</asp:ListItem>
<asp:ListItem Value="1">Default</asp:ListItem>
<asp:ListItem Value="2">E1 Sales</asp:ListItem>
</asp:DropDownList>
</td>
</tr>--%>
                            </table>
                        </td>
                        <!--end right-->
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td height="20">
            </td>
        </tr>
        <tr>
            <td align="center">
                <table border="0" cellpadding="0" cellspacing="0">
                    <tr>
                        <td class="bor_table">
                            <usrctrl:CustomerProperty ID="CustomerPropertyGRID" runat="server"></usrctrl:CustomerProperty>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td height="10" colspan="2">
            </td>
        </tr>
        <tr>
            <td>
                <table border="0" cellpadding="0" cellspacing="0" width="300" align="center" class="bor_table">
                    <tr>
                        <td height="10" colspan="2">
                        </td>
                        <td width="1" bgcolor="#3c7eae">
                        </td>
                        <td>
                        </td>
                    </tr>
                    <tr>
                        <td class="lbl">
                            Order By
                        </td>
                        <td>
                            <asp:DropDownList ID="cboOrderBy" runat="server" CssClass="txtbox" TabIndex="17">
                                <asp:ListItem Value="1">Voucher No</asp:ListItem>
                                <asp:ListItem Value="2">Voucher Date</asp:ListItem>
                                <asp:ListItem Value="3">Customer</asp:ListItem>
                            </asp:DropDownList>
                        </td>
                        <td width="1" bgcolor="#3c7eae">
                        </td>
                        <td>
                            <asp:CheckBox ID="chkReportType" runat="server" CssClass="lbl_chk" Text="Detailed"
                                Checked="True" TabIndex="18" OnClick="fnchkchange(2);" />
                        </td>
                    </tr>
                    <tr>
                        <td height="10" colspan="2">
                        </td>
                        <td width="1" bgcolor="#3c7eae">
                        </td>
                        <td>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td height="15">
            </td>
        </tr>
        <tr>
            <td>
                <table border="0" cellpadding="0" cellspacing="0" width="120" align="center">
                    <tr>
                        <td>
                            <asp:Button ID="btnSearch" CssClass="btn" runat="server" Text="Search" Width="55"
                                TabIndex="19" OnClientClick="return fnproformainvvoucherdate();"></asp:Button>
                        </td>
                        <td>
                            <asp:Button runat="server" CssClass="btn" ID="btnClear" Text="Clear" UseSubmitBehavior="False"
                                Width="55" TabIndex="20"></asp:Button>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td align="center">
                <asp:Label ID="lblErrMsg" runat="server" CssClass="error_msg"></asp:Label>
            </td>
        </tr>
        <tr>
            <td height="15">
            </td>
        </tr>
        <tr>
            <td style="height: 83px">
                <table border="0" cellpadding="0" cellspacing="0" width="860">
                    <tr>
                        <td width="50">
                        </td>
                        <td>
                            <CR:CrystalReportViewer ID="CRVSalesInvoiceReg" runat="server" AutoDataBind="true"
                                 HasSearchButton="False" HasToggleGroupTreeButton="False"
                                CssFilename="../css/stylz_rept.css" ToolPanelView ="None"></CR:CrystalReportViewer>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td height="15">
            </td>
        </tr>
    </table>
    <br />
</asp:Content>
