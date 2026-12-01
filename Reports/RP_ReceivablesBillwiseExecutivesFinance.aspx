<%@ Page Language="VB" AutoEventWireup="false" MasterPageFile="~/General/Transaction.master"
    CodeFile="RP_ReceivablesBillwiseExecutivesFinance.aspx.vb" Inherits="RP_ReceivablesBillwiseExecutivesFinance" %>

<%@ Register Assembly="CrystalDecisions.Web, Version=13.0.2000.0, Culture=neutral, PublicKeyToken=692fbea5521e1304"
    Namespace="CrystalDecisions.Web" TagPrefix="CR" %>
<%@ Register TagPrefix="usrctrl" TagName="SearchList" Src="~/Usr_Ctrl/UsrCtrl_SearchListVer2.ascx" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <script language='javascript' src="../js/RP_Date_RequestHandler.js" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar.js" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar-en.js" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar-setup.js" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar1.js" type="text/javascript"></script>

    <script language='javascript' src="../js/RP_DateCompare.js" type="text/javascript"></script>

    <script language='javascript' src="../js/ideavalidation.js" type="text/javascript"></script>

    <script language='javascript' src="../js/RP_ReceivableExecutiveFinancewise.js" type="text/javascript"></script>

    <script language='javascript' src="../js/RP_TextListSearch.js" type="text/javascript"></script>

    <br />
    <asp:ScriptManager ID="ScriptManager1" EnablePartialRendering="true" runat="server">
        <Services>
            <asp:ServiceReference Path="~/webservice/SearchList.asmx"></asp:ServiceReference>
        </Services>
    </asp:ScriptManager>
    <table border="0" cellpadding="0" cellspacing="0" width="1000" align="center" class="bor_table">
        <tr>
            <td class="head">
                <asp:Label ID="lblHead" runat="server"></asp:Label>
            </td>
        </tr>
        <tr>
            <td height="20">
                <asp:HiddenField ID="hidCurrDt" runat="server" />
                <asp:HiddenField ID="hid_validatereturn" runat="server" />
                <asp:HiddenField ID="hid_WEFDate" runat="server" />
                <asp:HiddenField ID="hidExecutive" runat="server" />
                <asp:HiddenField ID="hidExecutiveID" runat="server" />
                <asp:HiddenField ID="hidCustomer" runat="server" />
                <asp:HiddenField ID="hidCustomerID" runat="server" />
            </td>
        </tr>
        <tr>
            <td align="center">
                <table border="0" cellpadding="0" cellspacing="0" width="1000">
                    <tr>
                        <!--left-->
                        <td width="427" valign="top">
                            <table border="0" cellpadding="0" cellspacing="0" width="500">
                                <tr>
                                    <td class="lbl" width="100">
                                        As on Date
                                    </td>
                                    <td width="150">
                                        <input id="txtDateFrom" runat="server" class="txtbox_date" enabled="false" width="81px"
                                            maxlength="50" borderwidth="1px" type="text" readonly="readOnly" tabindex="1" />&nbsp;
                                        <button id="btndtfrm" tabindex="2" type="reset" causesvalidation="false" class="btn">
                                            ...</button>
                                    </td>
                                    <td class="lbl" width="50">
                                        Branch
                                    </td>
                                    <td width="212">
                                        <asp:DropDownList ID="cboBranch" TabIndex="3" runat="server" CssClass="txtbox" Width="160"
                                            onchange="BranchChange()">
                                        </asp:DropDownList>
                                    </td>
                                </tr>
                                <tr>
                                    <td height="3" colspan="4">
                                    </td>
                                </tr>
                                <tr>
                                    <td class="lbl">
                                        Customer
                                    </td>
                                    <td colspan="3">
                                        <usrctrl:SearchList ID="usrctrlCustomer" UsrCtrlListWidth="450" runat="server" MaxLength="50"
                                            UsrCtrlWidth="341" TabIndex="6" ListHeight="170" DelayTime="250" ItemSelectedJsFn="fnCustomerSelected1();"
                                            ValidateJsFn="ValidateCustomer();" WebServiceName="SearchList" WebFunctionName="GetCustDataOfRanch"
                                            TextOnChangeJSFn="fnCustomerChanged1();"></usrctrl:SearchList>
                                    </td>
                                </tr>
                            </table>
                        </td>
                        <!--end Left-->
                        <!--right-->
                        <td width="426" valign="top">
                            <table border="0" cellpadding="0" cellspacing="0" width="500">
                                <tr>
                                    <td class="lbl" style="width: 60px">
                                        Executive
                                    </td>
                                    <td>
                                        <usrctrl:SearchList ID="usrctrlExecutive" TabIndex="5" runat="server" MaxLength="50"
                                            UsrCtrlWidth="200" ListHeight="170" DelayTime="250" ItemSelectedJsFn="fnExecutiveSelected1();"
                                            WebServiceName="SearchList" WebFunctionName="fnExecutives_BRandALL" ValidateJsFn="fnExecutiveValidate();"
                                            TextOnChangeJSFn="fnExecutiveChanged1();" UsrCtrlListWidth="205"></usrctrl:SearchList>
                                    </td>
                                </tr>
                                <tr>
                                    <td height="5" colspan="4">
                                    </td>
                                </tr>
                            </table>
                        </td>
                        <!--end right-->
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
                <table border="0" cellpadding="0" cellspacing="0" width="450" align="center" class="bor_table">
                    <tr>
                        <td height="10">
                        </td>
                        <td width="1" bgcolor="#0066FF">
                        </td>
                        <td>
                        </td>
                        <td>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <table border="0" cellpadding="0" cellspacing="0" width="100" align="center">
                                <tr>
                                    <td class="lbl">
                                        Executive
                                    </td>
                                    <td>
                                        <asp:DropDownList ID="cboExecutiveOrder" runat="server" CssClass="txtbox" TabIndex="7"
                                            Width="75">
                                            <asp:ListItem Text="ASC" Value="1"></asp:ListItem>
                                            <asp:ListItem Text="DESC" Value="2"></asp:ListItem>
                                        </asp:DropDownList>
                                    </td>
                                </tr>
                            </table>
                        </td>
                        <td width="1" bgcolor="#0066FF">
                        </td>
                        <td>
                            <table border="0" cellpadding="0" cellspacing="0" width="100" align="center">
                                <tr>
                                    <td class="lbl">
                                        Customer
                                    </td>
                                    <td>
                                        <asp:DropDownList ID="cboCustomerOrder" runat="server" CssClass="txtbox" TabIndex="8"
                                            Width="75">
                                            <asp:ListItem Text="ASC" Value="1"></asp:ListItem>
                                            <asp:ListItem Text="DESC" Value="2"></asp:ListItem>
                                        </asp:DropDownList>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                    <tr>
                        <td height="10">
                        </td>
                        <td width="1" bgcolor="#0066FF">
                        </td>
                        <td>
                        </td>
                        <td>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td style="height: 15px">
            </td>
        </tr>
        <tr>
            <td>
                <table border="0" cellpadding="0" cellspacing="0" width="120" align="center">
                    <tr>
                        <td>
                            <asp:Button ID="btnSearch" CssClass="btn" runat="server" Text="Search" OnClientClick="return fnValidate();"
                                Width="55" TabIndex="10"></asp:Button>
                        </td>
                        <td>
                            <asp:Button runat="server" CssClass="btn" ID="btnClear" Text="Clear" UseSubmitBehavior="False"
                                Width="55" TabIndex="11"></asp:Button>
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
            <td>
                <table border="0" cellpadding="0" cellspacing="0" width="1000">
                    <tr>
                        <td width="100">
                        </td>
                        <td>
                            <CR:CrystalReportViewer ID="ReceivableBillwise" runat="server" AutoDataBind="true"
                                 HasSearchButton="False" HasToggleGroupTreeButton="False" ToolPanelView ="None" />
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td height="20">
            </td>
        </tr>
    </table>
    <br />
</asp:Content>
