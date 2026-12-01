<%@ Page Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false"
    CodeFile="RP_PurchaseReturnReg.aspx.vb" Inherits="Reports_RP_PurchaseReturnReg"
    Title="Purchase Return Register Report" %>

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

    <script language='javascript' src="../js/RP_PurchaseReturnVoucherno.js" type="text/javascript"></script>

    <script language='javascript' src="../js/RP_ReportSearch.js?v=1" type="text/javascript"></script>


    <asp:HiddenField ID="hidCurrDt" runat="server" />
    <br />
    <asp:ScriptManager ID="ScriptManager1" EnablePartialRendering="true" runat="server">
        <Services>
            <asp:ServiceReference Path="~/webservice/SearchList.asmx"></asp:ServiceReference>
        </Services>
    </asp:ScriptManager>
    <table border="0" cellpadding="0" cellspacing="0" width="75%" bgcolor="#EBF3FB" class="bor_table"
        align="center">
        <tr>
            <td bgcolor="#3C7EAE" class="head" colspan="4">Purchase Return Register Report</td>
        </tr>
        <tr>
            <td height="20" colspan="4"></td>
        </tr>
        <tr>
            <td>
                <table border="0" cellpadding="0" cellspacing="0" width="80%" align="center">
                    <tr>
                        <td colspan="6">
                            <asp:Label ID="lblErrMsg" runat="server" CssClass="error_msg"></asp:Label></td>
                    </tr>
                    <tr>
                        <td class="lbl">Date From
                        </td>
                        <td>
                            <input id="txtDateFrom" runat="server" width="81px" maxlength="50" readonly="readonly"
                                borderwidth="1px" class="txtbox_date" type="text" />&nbsp;
                            <button style="width: 21px; height: 17px" id="btnreqdt" type="reset" causesvalidation="false"
                                class="btn">
                                ...</button>
                        </td>
                        <td class="lbl">Date To</td>
                        <td colspan="3">
                            <input id="txtDateTo" runat="server" width="81px" maxlength="50" readonly="readonly"
                                borderwidth="1px" class="txtbox_date" type="text" />&nbsp;
                            <button style="width: 21px; height: 17px" id="btnDateTo" type="reset" causesvalidation="false"
                                class="btn">
                                ...</button>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="6" height="5"></td>
                    </tr>
                    <tr>
                        <td class="lbl">V.No From</td>
                        <td>
                            <asp:TextBox ID="txtVoucherFrom" runat="server" BorderWidth="1px" onkeypress="if (isNaN( String.fromCharCode(event.keyCode) )) return false;" CssClass="txtbox"
                                MaxLength="50" Width="81px"></asp:TextBox>
                        </td>
                        <td class="lbl">V.No To</td>
                        <td colspan="3">
                            <asp:TextBox ID="txtVoucherTo" runat="server" BorderWidth="1px" onkeypress="if (isNaN( String.fromCharCode(event.keyCode) )) return false;" CssClass="txtbox_date"
                                MaxLength="50" Width="81px"></asp:TextBox>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="6" height="5"></td>
                    </tr>
                    <tr>
                        <td class="lbl">Supplier</td>
                        <td>
                            <usrctrl:SearchList ID="usrctrlSupplier" runat="server" MaxLength="50" UsrCtrlWidth="280"
                                ListHeight="170" DelayTime="250" ItemSelectedJsFn="fnSupplierSelected();" WebServiceName="SearchList"
                                WebFunctionName="GetSuppData" UsrCtrlListWidth="275" TabIndex="7"></usrctrl:SearchList>
                            <asp:HiddenField ID="hidSupplier" runat="server" />
                            <%--<asp:TextBox runat="server" ID="txtSupplier" CssClass="txtbox"></asp:TextBox>--%>
                        </td>
                        <td class="lbl">Status</td>
                        <td style="height: 23px" colspan="3">
                            <asp:DropDownList runat="server" ID="cboStatus" CssClass="txtbox">
                                <asp:ListItem Value="-1">All</asp:ListItem>
                                <asp:ListItem Value="1">Active</asp:ListItem>
                                <asp:ListItem Value="0">InActive</asp:ListItem>
                            </asp:DropDownList></td>
                    </tr>
                    <tr>
                        <td colspan="6" height="5"></td>
                    </tr>
                    <tr>
                        <td class="lbl">Part Number</td>
                        <td>
                            <usrctrl:SearchList ID="usrctrlPartNumber" runat="server" MaxLength="50" UsrCtrlWidth="280"
                                ListHeight="170" DelayTime="250" ItemSelectedJsFn="fnItemselectedPartNumber();"
                                WebServiceName="SearchList" WebFunctionName="GetItemData" UsrCtrlListWidth="275"
                                TabIndex="10" ValidateJsFn="fnPartNumberValidate();"></usrctrl:SearchList>
                            <asp:HiddenField ID="hidPartNumber" runat="server" />
                        </td>
                        <td class="lbl">Item</td>
                        <td colspan="3">
                            <asp:TextBox ID="txtItem" CssClass="txtbox" Width="280" runat="server" Enabled="False"></asp:TextBox>
                            <asp:HiddenField ID="hiditem" runat="server" />
                            <asp:HiddenField ID="hidItemId" runat="server" />
                        </td>
                    </tr>
                    <tr>
                        <td colspan="6" height="5"></td>
                    </tr>
                    <tr>
                        <td class="lbl">Stock Point</td>
                        <td>
                            <asp:DropDownList ID="cboStockPoint" runat="server" CssClass="txtbox">
                            </asp:DropDownList></td>
                        <td colspan="1" height="20"></td>
                        <td colspan="1">
                            <asp:CheckBox ID="chkIsDetailed" onClick="fnchkDetail();" runat="server" CssClass="lbl_chk"
                                Text=" Detailed" />
                        </td>
                    </tr>
                    <tr>
                        <td colspan="6" height="15"></td>
                    </tr>
                    <tr>
                        <td colspan="6" align="center" style="height: 19px">
                            <asp:Button runat="server" ID="btnSearch" CssClass="btn" OnClientClick="return fntxtVnoSelected();" Text="Search" />&nbsp;
                          <asp:Button runat="server" ID="btnClear" CssClass="btn" Text="Clear" /></td>
                    </tr>
                    <tr>
                        <td height="15" colspan="6"></td>
                    </tr>
                </table>
            </td>
        </tr>
        <!--Report-->
        <tr>
            <td colspan="3">
                <table cellpadding="0" cellspacing="0" width="100%" border="0" align="center">
                    <tr>
                        <td width="120px"></td>
                        <td align="left">
                            <contenttemplate>
<CR:CrystalReportViewer id="CRVPurchaseReturnReg" EnableDrillDown="False" ToolPanelView ="None" runat="server" AutoDataBind="true" HasGotoPageButton="True" HasSearchButton="False" HasToggleGroupTreeButton="False" EnableDatabaseLogonPrompt="False" ></CR:CrystalReportViewer> 
</contenttemplate>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
    </table>
    <br />
</asp:Content>
