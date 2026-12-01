<%@ Page Language="VB" MasterPageFile="~/General/Transaction.master" EnableViewState="true"
    AutoEventWireup="false" CodeFile="RP_PurchaseOrderReg.aspx.vb" Inherits="Reports_RP_PurchaseOrderReg"
    Title="Purchase Order Register Report" %>

<%@ Register Assembly="CrystalDecisions.Web, Version=13.0.2000.0, Culture=neutral, PublicKeyToken=692fbea5521e1304"
    Namespace="CrystalDecisions.Web" TagPrefix="CR" %>
<%@ Register TagPrefix="usrctrl" TagName="SearchList" Src="~/Usr_Ctrl/UsrCtrl_SearchListVer2.ascx" %>
<asp:Content ID="Content" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <script language='javascript' src="../js/calendar.js" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar-en.js" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar-setup.js" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar1.js" type="text/javascript"></script>

    <script language='javascript' src="../js/ideavalidation.js" type="text/javascript"></script>

    <script language='javascript' src="../js/RP_DateCompare.js?v=1" type="text/javascript"></script>

    <script language='javascript' src="../js/RP_Date_RequestHandler.js" type="text/javascript"></script>

    <%--<script language='javascript' src="../js/RP_Date_Purchase.js" type="text/javascript"></script>--%>

    <script language='javascript' src="../js/RP_ReportSearch.js" type="text/javascript"></script>

    <script type="text/javascript">   
       
    </script>

    <br />
    <asp:ScriptManager ID="ScriptManager1" EnablePartialRendering="true" runat="server">
        <Services>
            <asp:ServiceReference Path="~/webservice/SearchList.asmx"></asp:ServiceReference>
        </Services>
    </asp:ScriptManager>
    <table border="0" cellpadding="0" cellspacing="0" width="75%" bgcolor="#EBF3FB" class="bor_table"
        align="center">
        <tr>
            <td bgcolor="#3C7EAE" class="head" colspan="4">Purchase Order Register Report
            </td>
        </tr>
        <tr>
            <td height="20" colspan="4"></td>
        </tr>
        <tr>
            <td>
                <table border="0" cellpadding="0" cellspacing="0" width="80%" align="center">
                    <tr>
                        <td colspan="6">
                            <asp:Label ID="lblErrMsg" runat="server" CssClass="error_msg"></asp:Label><asp:HiddenField
                                ID="hidCurrDt" runat="server" />
                        </td>
                    </tr>
                    <tr>
                        <td class="lbl">Supplier
                        </td>
                        <td>
                            <%--<asp:TextBox runat="server" ID="txtSupplier" CssClass="txtbox"></asp:TextBox>--%>
                            <usrctrl:SearchList ID="usrctrlSupplier" runat="server" MaxLength="50" UsrCtrlWidth="280"
                                ListHeight="170" DelayTime="250" ItemSelectedJsFn="fnSupplierSelected();" WebServiceName="SearchList"
                                WebFunctionName="GetSuppData" UsrCtrlListWidth="275" TabIndex="7"></usrctrl:SearchList>
                            <asp:HiddenField ID="hidSupplier" runat="server" />
                            <asp:HiddenField ID="hidSupplierID" runat="server" />
                        </td>
                        <td class="lbl">Status
                        </td>
                        <td style="height: 23px" colspan="3">
                            <asp:DropDownList runat="server" ID="cboStatus" CssClass="txtbox">
                                <asp:ListItem Value="-1">All</asp:ListItem>
                                <asp:ListItem Value="1">Active</asp:ListItem>
                                <asp:ListItem Value="0">InActive</asp:ListItem>
                            </asp:DropDownList>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="6" height="5"></td>
                    </tr>
                    <tr>
                        <td class="lbl">Part Number
                        </td>
                        <td>
                            <usrctrl:SearchList ID="usrctrlPartNumber" runat="server" MaxLength="50" UsrCtrlWidth="280"
                                ListHeight="170" DelayTime="250" ItemSelectedJsFn="fnItemselectedPartNumber();"
                                WebServiceName="SearchList" WebFunctionName="GetItemData" UsrCtrlListWidth="275"
                                TabIndex="10" ValidateJsFn="fnPartNumberValidate();"></usrctrl:SearchList>
                            <asp:HiddenField ID="hidPartNumber" runat="server" />
                        </td>
                        <td class="lbl">Item
                        </td>
                        <td colspan="3">
                            <asp:TextBox ID="txtItem" runat="server" Width="280" Enabled="false" CssClass="txtbox"></asp:TextBox>
                            <%--<usrctrl:SearchList id="usrctrlPOItem" runat="server" WebServiceName="SearchList" WebFunctionName="UsrctrlItemName" ItemSelectedJsFn="fnPOItemSelected();" DelayTime="250" ListHeight="75" MaxLength="50" UsrCtrlWidth="230"></usrctrl:SearchList>
                            --%><asp:HiddenField ID="hiditem" runat="server" />
                            <asp:HiddenField ID="hidItemId" runat="server" />
                        </td>
                    </tr>
                    <tr>
                        <td colspan="6" height="5"></td>
                    </tr>
                    <tr>
                        <td class="lbl" style="height: 26px">Date From
                        </td>
                        <td style="height: 26px">
                            <input id="txtDate" runat="server" width="81px" maxlength="50" readonly="readonly"
                                borderwidth="1px" class="txtbox_date" type="text" style="width: 88px" />&nbsp
                            <button id="btnreqdt" class="btn" type="reset" causesvalidation="false">
                                ...</button>
                        </td>
                        <td class="lbl" style="height: 26px">Date To
                        </td>
                        <td colspan="3" style="height: 26px">
                            <input id="txtDateTo" runat="server" width="81px" maxlength="50" readonly="readonly"
                                borderwidth="1px" class="txtbox_date" type="text" style="width: 88px" />&nbsp
                            <button id="btnDateTo" class="btn" type="reset" causesvalidation="false">
                                ...</button>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="6" height="5"></td>
                    </tr>
                    <tr>
                        <td class="lbl">Due Date From
                        </td>
                        <td>
                            <input id="txtDueDate" runat="server" width="81px" maxlength="50" borderwidth="1px"
                                cssclass="txtbox_date" type="text" style="width: 88px" class="txtbox_date" readonly="readOnly" />&nbsp
                            <button id="btnDueDate" class="btn" type="reset" causesvalidation="false">
                                ...</button>
                        </td>
                        <td class="lbl">Due Date To
                        </td>
                        <td colspan="3">
                            <input id="txtDueDateTo" runat="server" width="81px" maxlength="50" borderwidth="1px"
                                cssclass="txtbox_date" type="text" style="width: 88px" class="txtbox_date" readonly="readOnly" />&nbsp
                            <button id="btnDueDateTo" class="btn" type="reset" causesvalidation="false">
                                ...</button>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="6" height="5"></td>
                    </tr>
                    <tr>
                        <td>&nbsp;
                        </td>
                        <td colspan="5">
                            <asp:CheckBox ID="chkIsDetailed" runat="server" CssClass="lbl_chk" onClick="fnchkDetail();"
                                Text="Detailed" />
                        </td>
                    </tr>
                    <tr>
                        <td colspan="6" height="15"></td>
                    </tr>
                    <tr>
                        <td colspan="6" align="center" style="height: 19px">
                            <asp:Button ID="btnSearch" runat="server" CssClass="btn" Text="Search"></asp:Button>&nbsp;
                            <asp:Button ID="btnClear" runat="server" CssClass="btn" Text="Clear"></asp:Button>
                        </td>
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

<CR:CrystalReportViewer id="CRVPurchaseOrderReg" EnableDrillDown="False" runat="server" AutoDataBind="true" HasSearchButton="False" HasToggleGroupTreeButton="False" ToolPanelView ="None" CssFilename="../css/stylz_rept.css"></CR:CrystalReportViewer> 
 
</contenttemplate>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
    </table>
    <br />
</asp:Content>
