<%@ Page Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false" CodeFile="RP_SalesPerformance.aspx.vb" Inherits="Reports_RP_SalesPerformance" Title="Sales Performance Report" %>

<%@ Register Assembly="CrystalDecisions.Web, Version=13.0.2000.0, Culture=neutral, PublicKeyToken=692fbea5521e1304" Namespace="CrystalDecisions.Web" TagPrefix="CR" %>
<%@ Register TagPrefix="usrctrl" TagName="Property" Src="~/Usr_Ctrl/UsrCtrk_ItemSearchQuery_Stock_SalesPerformance.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="SearchList" Src="~/Usr_Ctrl/UsrCtrl_SearchListVer2.ascx" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script language='javascript' src="../js/RP_Date_RequestHandler.js" type="text/javascript"></script>
    <script language='javascript' src="../js/calendar.js" type="text/javascript"></script>
    <script language='javascript' src="../js/calendar-en.js" type="text/javascript"></script>
    <script language='javascript' src="../js/calendar-setup.js" type="text/javascript"></script>
    <script language='javascript' src="../js/calendar1.js" type="text/javascript"></script>
    <script language='javascript' src="../js/ideavalidation.js" type="text/javascript"></script>
    <script language='javascript' src="../js/RP_SalesPerformance.js" type="text/javascript"></script>
    <script language='javascript' src="../js/RP_DateCompare.js" type="text/javascript"></script>
    <asp:ScriptManager ID="ScriptManager1" EnablePartialRendering="true" runat="server">
        <Services>
            <asp:ServiceReference Path="~/webservice/SearchList.asmx"></asp:ServiceReference>
        </Services>
    </asp:ScriptManager>
    <br />
    <table border="0" cellpadding="0" cellspacing="0" width="853" align="center" class="bor_table">
        <tr>
            <td class="head">Sales Performance Report</td>
        </tr>
        <tr>
            <td height="20">
                <asp:HiddenField ID="hidExecutiveID" runat="server" />
                <asp:HiddenField ID="hidExecName" runat="server" />
                <asp:HiddenField ID="hidCustID" runat="server" />
                <asp:HiddenField ID="hidCustName" runat="server" />
                <asp:HiddenField ID="Hid_postbackOn" runat="server"></asp:HiddenField>
                <asp:HiddenField ID="hidCurrDt" runat="server"></asp:HiddenField>
                <asp:HiddenField ID="hidIsSuperVisor" runat="server"></asp:HiddenField>
            </td>
        </tr>
        <tr>
            <td>
                <table border="0" cellpadding="0" cellspacing="0" width="853">
                    <tr>
                        <!--left-->
                        <td valign="top" width="453">
                            <table border="0" cellpadding="0" cellspacing="0" width="453">
                                <tr>
                                    <td class="lbl" width="100">Date From</td>
                                    <td width="145">
                                        <input id="txtDateFrom" runat="server" class="txtbox_date" enabled="false" maxlength="50" borderwidth="1px" type="text" readonly="readOnly" tabindex="1" />&nbsp;
                                        <button id="btndtfrm" type="reset" causesvalidation="false" class="btn" tabindex="2">...</button></td>
                                    <td class="lbl" width="30">To</td>
                                    <td width="183">
                                        <input id="txtDateTo" runat="server" borderwidth="1px" maxlength="50" enabled="false" class="txtbox_date" type="text" readonly="readOnly" tabindex="3">&nbsp;
                                        <button id="btnreqdt" type="reset" causesvalidation="false" class="btn" tabindex="4">...</button></td>
                                </tr>
                                <tr>
                                    <td height="4" colspan="4"></td>
                                </tr>
                                <tr>
                                    <td class="lbl">Executive</td>
                                    <td colspan="3">
                                        <usrctrl:SearchList ID="usrctrlExec" runat="server" MaxLength="50" UsrCtrlWidth="273" ListHeight="170" DelayTime="250" ItemSelectedJsFn="fnSelected_Executive();" ValidateJsFn="fnBrExecutiveSelected();" WebServiceName="SearchList" WebFunctionName="fnBranchExecutiveName" UsrCtrlListWidth="275" TabIndex="6"></usrctrl:SearchList>
                                    </td>
                                </tr>
                                <tr>
                                    <td height="3" colspan="4"></td>
                                </tr>
                                <tr>
                                    <td class="lbl">Report On</td>
                                    <td>
                                        <asp:DropDownList ID="cboOn" runat="server" onChange="OnGroupByChange();" CssClass="txtbox" Width="105" TabIndex="8">
                                            <asp:ListItem Text="Branch" Value="-1"></asp:ListItem>
                                            <asp:ListItem Text="Customer" Value="-2"></asp:ListItem>
                                            <asp:ListItem Text="Executive" Value="-3"></asp:ListItem>
                                            <asp:ListItem Text="Date" Value="-4"></asp:ListItem>
                                            <asp:ListItem Text="Month" Value="-5"></asp:ListItem>
                                            <asp:ListItem Text="Year" Value="-6"></asp:ListItem>
                                            <asp:ListItem Text="Invoice Type" Value="-7"></asp:ListItem>
                                            <asp:ListItem Text="Property Group" Value="-8"></asp:ListItem>
                                        </asp:DropDownList>
                                    </td>
                                    <td class="lbl">VS</td>
                                    <td>
                                        <asp:DropDownList ID="cboVS" onChange="cboVS_Click();" runat="server" CssClass="txtbox" Width="104" TabIndex="9">
                                            <asp:ListItem Value="-1">Select</asp:ListItem>
                                            <asp:ListItem Value="1">Month</asp:ListItem>
                                            <asp:ListItem Value="2">Year</asp:ListItem>
                                        </asp:DropDownList>
                                    </td>
                                </tr>
                            </table>
                        </td>
                        <!--end left-->
                        <!--right-->
                        <td valign="top" width="400">
                            <table border="0" cellpadding="0" cellspacing="0" width="400" align="right">
                                <tr>
                                    <td class="lbl">Branch</td>
                                    <td colspan="3">
                                        <asp:DropDownList ID="cboBranch" onChange="fnbrchange();" runat="server" CssClass="txtbox" Width="258" TabIndex="5">
                                            <asp:ListItem Text="All" Value="-1"></asp:ListItem>
                                        </asp:DropDownList>
                                    </td>
                                </tr>
                                <tr>
                                    <td height="5" colspan="2"></td>
                                </tr>
                                <tr>
                                    <td class="lbl">Customer</td>
                                    <td colspan="3">
                                        <usrctrl:SearchList ID="usrctrlCustomer" UsrCtrlListWidth="450" runat="server" MaxLength="50" UsrCtrlWidth="254" ListHeight="170" DelayTime="250" ItemSelectedJsFn="fnSelected_Customer();" ValidateJsFn="fnBrCustomerSelected();" WebServiceName="SearchList" WebFunctionName="fnBranchCustomerName" TabIndex="7"></usrctrl:SearchList>
                                    </td>
                                </tr>
                                <tr>
                                    <td height="2" colspan="2"></td>
                                </tr>
                                <tr>
                                    <td class="lbl" width="90">Data</td>
                                    <td width="110">
                                        <asp:DropDownList ID="cboType" runat="server" CssClass="txtbox" Width="105" TabIndex="10">
                                            <asp:ListItem Value="-1" Selected="True">All</asp:ListItem>
                                            <asp:ListItem Value="1">Qty</asp:ListItem>
                                            <asp:ListItem Value="2">Amount</asp:ListItem>
                                        </asp:DropDownList>
                                    </td>
                                    <td class="lbl" width="85">Qualifier in %</td>
                                    <td width="120">
                                        <asp:TextBox ID="txtQualifier" MaxLength="5" onkeypress="return PrecessKeyDecimal(this,event)" runat="server" CssClass="txtbox" Width="58" TabIndex="11"></asp:TextBox></td>
                                </tr>
                            </table>
                        </td>
                        <!--end right-->
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td height="15"></td>
        </tr>
        <tr>
            <td>
                <table border="0" cellpadding="0" cellspacing="0" width="853">
                    <tr>
                        <td width="120"></td>
                        <td>
                            <table border="0" cellpadding="0" cellspacing="0" width="683" class="bor_table">
                                <tr>
                                    <td height="10" bgcolor="#9dc7f6"></td>
                                </tr>
                                <tr>
                                    <td>
                                        <usrctrl:Property ID="GRID" runat="server"></usrctrl:Property>
                                    </td>
                                </tr>
                            </table>
                        </td>
                        <td width="80"></td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td height="15"></td>
        </tr>
        <tr>
            <td>
                <table border="0" cellpadding="0" cellspacing="0" width="300" align="center" class="bor_table">
                    <tr>
                        <td height="10" colspan="2"></td>
                        <td width="1" bgcolor="#3c7eae"></td>
                        <td colspan="2"></td>
                    </tr>
                    <tr>
                        <td class="lbl">Order By</td>
                        <td>
                            <asp:DropDownList ID="cboOrderBy" runat="server" CssClass="txtbox" Width="70" TabIndex="13">
                                <asp:ListItem Text="Select" Value="-1"></asp:ListItem>
                                <asp:ListItem Text="Qty" Value="1"></asp:ListItem>
                                <asp:ListItem Text="Amount" Value="2"></asp:ListItem>
                            </asp:DropDownList>
                        </td>
                        <td width="1" bgcolor="#3c7eae"></td>
                        <td class="lbl">Sort By</td>
                        <td>
                            <asp:DropDownList ID="cboDirection" runat="server" CssClass="txtbox" Width="70" TabIndex="14">
                                <asp:ListItem Text="ASC" Value="1"></asp:ListItem>
                                <asp:ListItem Text="DESC" Value="2" Selected="True"></asp:ListItem>
                            </asp:DropDownList>
                        </td>
                    </tr>
                    <tr>
                        <td height="10" colspan="2"></td>
                        <td width="1" bgcolor="#3c7eae"></td>
                        <td colspan="2"></td>
                        <td></td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td height="15"></td>
        </tr>
        <tr>
            <td>
                <table border="0" cellpadding="0" cellspacing="0" width="120" align="center">
                    <tr>
                        <td>
                            <asp:Button ID="btnSearch" runat="server" Text="Search" OnClientClick="return fnValidate();" CssClass="btn" Width="55" TabIndex="15" /></td>
                        <td>
                            <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="btn" Width="55" TabIndex="16" /></td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td height="15"></td>
        </tr>
        <tr>
            <td align="center">
                <asp:Label ID="lblerrmsg" runat="server" CssClass="error_msg"></asp:Label></td>
        </tr>
        <tr>
            <td>
                <table border="0" cellpadding="0" cellspacing="0" width="853">
                    <tr>
                        <td width="50"></td>
                        <td width="803">
                            <CR:CrystalReportViewer ID="crvSalesPerformance" runat="server" AutoDataBind="true" ToolPanelView="None" HasGotoPageButton="False" HasSearchButton="False" HasToggleGroupTreeButton="False" HyperlinkTarget="_blank" />
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
    </table>
    <br />
</asp:Content>
