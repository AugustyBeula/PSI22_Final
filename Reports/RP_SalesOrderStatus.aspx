<%@ Page Language="VB" AutoEventWireup="false" MasterPageFile="~/General/Transaction.master" CodeFile="RP_SalesOrderStatus.aspx.vb" Inherits="Reports_RP_SalesOrderStatus" %>

<%@ Register Assembly="CrystalDecisions.Web, Version=13.0.2000.0, Culture=neutral, PublicKeyToken=692fbea5521e1304" Namespace="CrystalDecisions.Web" TagPrefix="CR" %>
<%@ Register TagPrefix="usrctrl" TagName="SearchList" Src="~/Usr_Ctrl/UsrCtrl_SearchListVer2.ascx" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script language='javascript' src="../js/RP_Date_RequestHandler.js" type="text/javascript"></script>
    <script language='javascript' src="../js/calendar.js" type="text/javascript"></script>
    <script language='javascript' src="../js/calendar-en.js" type="text/javascript"></script>
    <script language='javascript' src="../js/calendar-setup.js" type="text/javascript"></script>
    <script language='javascript' src="../js/calendar1.js" type="text/javascript"></script>
    <%--<script language='javascript' src="../js/RP_DateCompare.js" type="text/javascript" ></script>--%>
    <script language='javascript' src="../js/ideavalidation.js" type="text/javascript"></script>
    <script language='javascript' src="../js/RP_ReportSearch.js" type="text/javascript"></script>
    <script language='javascript' src="../js/SalesordStatusDateno.js" type="text/javascript"></script>

    <br />
    <asp:ScriptManager ID="ScriptManager1" EnablePartialRendering="true" runat="server">
        <Services>
            <asp:ServiceReference Path="~/webservice/SearchListReport.asmx"></asp:ServiceReference>
            <asp:ServiceReference Path="~/WebService/SearchList.asmx"></asp:ServiceReference>
        </Services>
    </asp:ScriptManager>
    <table border="0" cellpadding="0" cellspacing="0" width="850" align="center" class="bor_table">
        <tr>
            <td class="head">Sales Order Status Report</td>
        </tr>
        <tr>
            <td height="20">
                <asp:HiddenField ID="hidCurrDt" runat="server" />
                <asp:HiddenField ID="hidCustomer" runat="server" />
                <asp:HiddenField ID="hidItem" runat="server" />
                <asp:HiddenField ID="hidPartNumber" runat="server" />
                <asp:HiddenField ID="hidSupplier" runat="server" />
                <asp:HiddenField ID="hidItemId" runat="server" />
            </td>
        </tr>
        <tr>
            <td>
                <table border="0" cellpadding="0" cellspacing="0" width="800" align="center">
                    <tr>
                        <!--left-->
                        <td width="400" valign="top">
                            <table border="0" cellpadding="0" cellspacing="0" width="400">
                                <tr>
                                    <td class="lbl">SO No From</td>
                                    <td onkeypress="if ( isNaN( String.fromCharCode(event.keyCode) )) return false;">
                                        <asp:TextBox ID="txtSONoFrom" runat="server" CssClass="txtbox" TabIndex="1" Width="100"></asp:TextBox></td>
                                    <td class="lbl">To</td>
                                    <td onkeypress="if ( isNaN( String.fromCharCode(event.keyCode) )) return false;">
                                        <asp:TextBox ID="txtSOTo" runat="server" CssClass="txtbox" TabIndex="2" Width="100"></asp:TextBox></td>
                                </tr>
                                <tr>
                                    <td height="3" colspan="4"></td>
                                </tr>
                                <tr>
                                    <td class="lbl">Customer</td>
                                    <td colspan="3">
                                        <usrctrl:SearchList ID="usrctrlCustomer" UsrCtrlListWidth="450" runat="server" MaxLength="50" UsrCtrlWidth="269" ListHeight="170" DelayTime="250" ItemSelectedJsFn="fnCustomerSelected();" WebServiceName="SearchList" WebFunctionName="GetCustData" TabIndex="7"></usrctrl:SearchList>
                                    </td>
                                </tr>
                                <tr>
                                    <td height="1" colspan="4"></td>
                                </tr>
                                <tr>
                                    <td class="lbl">Part Number</td>
                                    <td colspan="3">
                                        <usrctrl:SearchList ID="usrctrlPartNumber" runat="server" MaxLength="50" UsrCtrlWidth="269" ListHeight="170" DelayTime="250" ItemSelectedJsFn="fnItemselectedPart();" WebServiceName="SearchList" WebFunctionName="GetItemData" UsrCtrlListWidth="275" TabIndex="10" ValidateJsFn="fnPartNumberValidate();"></usrctrl:SearchList>
                                    </td>
                                </tr>
                            </table>
                        </td>
                        <!--end left-->
                        <!--right-->
                        <td width="400" valign="top">
                            <table border="0" cellpadding="0" cellspacing="0" width="400">
                                <tr>
                                    <td class="lbl">SO Date From</td>
                                    <td>
                                        <input id="txtDateFrom" runat="server" borderwidth="1px" maxlength="50" width="90px" enabled="false" class="txtbox_date" type="text" readonly="readOnly" tabindex="3">&nbsp;
                                        <button id="btndtfrm" type="reset" causesvalidation="false" class="btn" tabindex="4">...</button></td>
                                    <td class="lbl">To</td>
                                    <td>
                                        <input id="txtDateTo" runat="server" borderwidth="1px" maxlength="50" width="90px" enabled="false" class="txtbox_date" type="text" readonly="readOnly" tabindex="5">&nbsp;
                                        <button id="btndtto" type="reset" causesvalidation="false" class="btn" tabindex="6">...</button></td>
                                </tr>
                                <tr>
                                    <td height="5" colspan="4"></td>
                                </tr>
                                <tr>
                                    <td class="lbl">Bal Qty</td>
                                    <td>
                                        <asp:DropDownList runat="server" ID="cboBalQty" CssClass="txtbox" TabIndex="8" Width="104">
                                            <asp:ListItem Value="0">All</asp:ListItem>
                                            <asp:ListItem Value="1">>0</asp:ListItem>
                                            <asp:ListItem Value="2">=0</asp:ListItem>
                                        </asp:DropDownList>
                                    </td>
                                    <td class="lbl">Status</td>
                                    <td>
                                        <asp:DropDownList runat="server" ID="cboStatus" CssClass="txtbox" TabIndex="9" Width="104">
                                            <asp:ListItem Value="0">All</asp:ListItem>
                                            <asp:ListItem Value="1">Open</asp:ListItem>
                                            <asp:ListItem Value="2">Completed</asp:ListItem>
                                            <asp:ListItem Value="3">ShortClosed</asp:ListItem>
                                            <asp:ListItem Value="4">Cancelled</asp:ListItem>
                                        </asp:DropDownList>
                                    </td>
                                </tr>
                                <tr>
                                    <td height="5" colspan="4"></td>
                                </tr>
                                <tr>
                                    <td class="lbl">Item</td>
                                    <td colspan="3">
                                        <usrctrl:SearchList ID="usrctrlItem" runat="server" MaxLength="50" UsrCtrlWidth="275" ListHeight="170" DelayTime="250" ItemSelectedJsFn="fnItemselected();" WebServiceName="SearchList" WebFunctionName="GetUsrCtrlItemName" UsrCtrlListWidth="275" TabIndex="11"></usrctrl:SearchList>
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
                            <asp:DropDownList ID="cboOrderBy" runat="server" CssClass="txtbox" Width="100" TabIndex="12">
                                <asp:ListItem Text="No" Value="1"></asp:ListItem>
                                <asp:ListItem Text="Customer" Value="2"></asp:ListItem>
                            </asp:DropDownList>
                        </td>
                        <td width="1" bgcolor="#3c7eae"></td>
                        <td class="lbl">Sort By</td>
                        <td>
                            <asp:DropDownList ID="cboSortBy" runat="server" CssClass="txtbox" Width="75" TabIndex="13">
                                <asp:ListItem Text="Asc" Value="1"></asp:ListItem>
                                <asp:ListItem Text="Desc" Value="2"></asp:ListItem>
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
                            <asp:Button runat="server" ID="btnSearch" CssClass="btn" Text="Search" Width="55" TabIndex="14" OnClientClick="return fnFromToDateCompare();"></asp:Button></td>
                        <td>
                            <asp:Button runat="server" ID="btnClear" CssClass="btn" Text="Clear" Width="55" TabIndex="15"></asp:Button></td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td height="15"></td>
        </tr>
        <tr>
            <td align="center">
                <asp:Label runat="server" ID="lblErrMsg" CssClass="error_msg"></asp:Label></td>
        </tr>
        <tr>
            <td>
                <table border="0" cellpadding="0" cellspacing="0" width="853">
                    <tr>
                        <td width="100"></td>
                        <td width="753">
                            <CR:CrystalReportViewer ID="SalesOrderStatus" runat="server" AutoDataBind="true" ToolPanelView="None" HasSearchButton="False" HasToggleGroupTreeButton="False"></CR:CrystalReportViewer>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td height="20" colspan="4"></td>
        </tr>
    </table>
    <br />
</asp:Content>


