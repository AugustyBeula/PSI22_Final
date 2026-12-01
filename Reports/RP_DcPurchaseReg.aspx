<%@ Page Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false"
    CodeFile="RP_DcPurchaseReg.aspx.vb" Inherits="Reports_RP_DcPurchaseReg" Title="Dc Purchase Register Report" %>

<%@ Register Assembly="System.Web.Extensions, Version=1.0.61025.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35"
    Namespace="System.Web.UI" TagPrefix="asp" %>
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

    <script language='javascript' src="../js/RP_DCPurchaseVoucherno.js?v=1" type="text/javascript"></script>

    <script language='javascript' src="../js/RP_ReportSearch.js" type="text/javascript"></script>

    <asp:HiddenField ID="hidCurrDt" runat="server" />
    <br />
    <asp:ScriptManager ID="ScriptManager1" EnablePartialRendering="true" runat="server">
        <Services>
            <asp:ServiceReference Path="~/webservice/SearchList.asmx"></asp:ServiceReference>
        </Services>
    </asp:ScriptManager>
    <table border="0" cellpadding="0" cellspacing="0" width="85%" align="center" bgcolor="#ebf3fb"
        class="bor_table">
        <tr>
            <td class="head" bgcolor="#3c7eae" style="height: 20px">
                DC Purchase Register Report
            </td>
        </tr>
        <tr>
            <td height="20">
            </td>
        </tr>
        <tr>
            <td align="center">
                <asp:Label ID="lblErrMsg" runat="server" CssClass="error_msg"></asp:Label>
            </td>
        </tr>
        <tr>
            <td>
                <table border="0" cellpadding="0" cellspacing="0" width="70%" align="center">
                    <tr>
                        <td class="lbl">
                            Voucher Date From
                        </td>
                        <td style="width: 220px">
                            <input id="txtDateFrom" runat="server" class="txtbox_date" enabled="false" width="81px"
                                maxlength="50" borderwidth="1px" type="text" readonly="readOnly" />&nbsp;
                            <button style="width: 21px; height: 17px" id="btndtfrm" type="reset" causesvalidation="false"
                                class="btn">
                                ...</button>
                        </td>
                        <td class="lbl">
                            Voucher Date To
                        </td>
                        <td>
                            <input id="txtDateTo" runat="server" borderwidth="1px" maxlength="50" width="81px"
                                enabled="false" class="txtbox_date" type="text" readonly="readOnly">&nbsp;
                            <button style="width: 21px; height: 17px" id="btnreqdt" type="reset" causesvalidation="false"
                                class="btn">
                                ...</button>
                        </td>
                    </tr>
                    <tr>
                        <td height="5" colspan="4">
                        </td>
                    </tr>
                    <tr>
                        <td class="lbl">
                            V.No From
                        </td>
                        <td style="width: 220px">
                            <asp:TextBox runat="server" ID="txtVoucherFrom" onkeypress="if (isNaN( String.fromCharCode(event.keyCode) )) return false;"
                                CssClass="txtbox"></asp:TextBox>
                        </td>
                        <td class="lbl">
                            V.No To
                        </td>
                        <td>
                            <asp:TextBox runat="server" ID="txtVoucherTo" onkeypress="if (isNaN( String.fromCharCode(event.keyCode) )) return false;"
                                CssClass="txtbox"></asp:TextBox>
                        </td>
                    </tr>
                    <tr>
                        <td height="5" colspan="4">
                        </td>
                    </tr>
                    <tr>
                        <td class="lbl">
                            Supplier
                        </td>
                        <%--<td style="width: 220px"><asp:TextBox ID="txtSupplier" runat="server" CssClass="txtbox"></asp:TextBox></td>--%>
                        <td>
                            <usrctrl:SearchList ID="usrctrlSupplier" runat="server" MaxLength="50" UsrCtrlWidth="280"
                                ListHeight="170" DelayTime="250" ItemSelectedJsFn="fnSupplierSelected();" WebServiceName="SearchList"
                                WebFunctionName="GetSuppData" UsrCtrlListWidth="275" TabIndex="7"></usrctrl:SearchList>
                            <asp:HiddenField ID="hidSupplier" runat="server" />
                        </td>
                        <td class="lbl">
                            Supplier Reference No
                        </td>
                        <td>
                            <asp:TextBox ID="txtSuppRefNo" runat="server" CssClass="txtbox"></asp:TextBox>
                        </td>
                    </tr>
                    <tr>
                        <td height="5" colspan="4">
                        </td>
                    </tr>
                    <tr>
                        <td class="lbl">
                            Status
                        </td>
                        <td style="height: 23px" colspan="1">
                            <asp:DropDownList runat="server" ID="cboStatus" CssClass="txtbox">
                                <asp:ListItem Value="-1">All</asp:ListItem>
                                <asp:ListItem Value="1">Active</asp:ListItem>
                                <asp:ListItem Value="0">InActive</asp:ListItem>
                            </asp:DropDownList>
                        </td>
                        <td class="lbl">
                            Stock Point
                        </td>
                        <td style="width: 220px">
                            <asp:DropDownList ID="cboStockPoint" runat="server" CssClass="txtbox">
                            </asp:DropDownList>
                        </td>
                    </tr>
                    <tr>
                        <td height="5" colspan="4">
                        </td>
                    </tr>
                    <tr>
                        <td class="lbl">
                            Part Number
                        </td>
                        <td>
                            <usrctrl:SearchList ID="usrctrlPartNumber" runat="server" MaxLength="50" UsrCtrlWidth="280"
                                ListHeight="170" DelayTime="250" ItemSelectedJsFn="fnItemselectedPartNumber();"
                                WebServiceName="SearchList" WebFunctionName="GetItemData" UsrCtrlListWidth="275"
                                TabIndex="10" ValidateJsFn="fnPartNumberValidate();"></usrctrl:SearchList>
                            <asp:HiddenField ID="hidPartNumber" runat="server" />
                        </td>
                        <td class="lbl">
                            Item
                        </td>
                        <td colspan="3">
                            <asp:TextBox ID="txtItem" CssClass="txtbox" Width="280" runat="server" Enabled="False"></asp:TextBox>
                            <asp:HiddenField ID="hiditem" runat="server" />
                            <asp:HiddenField ID="hidItemId" runat="server" />
                        </td>
                    </tr>
                    <tr>
                        <td height="5" colspan="4">
                        </td>
                    </tr>
                    <tr>
                        <td class="lbl">
                            Order By
                        </td>
                        <td colspan="2">
                            <asp:DropDownList ID="cboOrderBy" runat="server" CssClass="txtbox">
                                <asp:ListItem Value="1">Voucher No</asp:ListItem>
                                <asp:ListItem Value="2">Voucher Date</asp:ListItem>
                                <asp:ListItem Value="3">Supplier</asp:ListItem>
                            </asp:DropDownList>
                        </td>
                        <td>
                            <asp:CheckBox ID="chkIsDetailed" runat="server" CssClass="lbl_chk" Text="Detailed"
                                onClick="fnchkDetail();" />
                        </td>
                    </tr>
                    <tr>
                        <td height="15" colspan="4">
                        </td>
                    </tr>
                    <tr>
                        <td colspan="4" align="center">
                            <asp:Button ID="btnSearch" CssClass="btn" runat="server" OnClientClick="return fntxtVnoSelected();"
                                Text="Search"></asp:Button>&nbsp;
                            <asp:Button runat="server" CssClass="btn" ID="btnClear" Text="Clear" UseSubmitBehavior="False">
                            </asp:Button>
                        </td>
                    </tr>
                    <tr>
                        <td height="15" colspan="4">
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <!---Report-->
        <tr>
            <td colspan="3">
                <table cellpadding="0" cellspacing="0" width="100%" border="0" align="center">
                    <tr>
                        <td width="120px">
                        </td>
                        <td align="left">
                            <CR:CrystalReportViewer ID="CRVDcPurchaseReg" runat="server" EnableDrillDown="False"
                                AutoDataBind="true"  HasSearchButton="False" HasToggleGroupTreeButton="False"
                                CssFilename="../css/stylz_rept.css" ToolPanelView ="None"></CR:CrystalReportViewer>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <!--End Report-->
    </table>
    <br />
</asp:Content>
