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
    <script language='javascript' src="../js/RP_ReportSearch.js" type="text/javascript"></script>

    <!-- Redesign: same look as Reports/RP_PurchaseOrderReg_Devexp.aspx (qsx header, Filter card)
         with the Crystal report in a Report card, like Reports/RP_StockPoint.aspx.
         Original markup: RP_PurchaseOrderReg.aspx.bak_predesign. All control IDs unchanged. -->
    <link rel="stylesheet" href="../css/quotation-page.css?v=1" />
    <link rel="stylesheet" href="../css/report-redesign.css?v=7" />
    <style type="text/css">
        /* report-redesign.css hides a filter card that has no PnlDateFilter panel; keep it visible.
           Supplier / Part Number suggestion lists open over the Report card below. */
        .qtn-app .qsx-filtercard { display: block !important; position: relative; z-index: 20; overflow: visible !important; }
        .qtn-app .qsx-filtercard .qs-card__body { overflow: visible !important; }
        /* Crystal report: centred in its card, scrolls sideways if wider than the card. */
        .qtn-app .qrg-crystal { display: flex; flex-direction: column; align-items: safe center; overflow-x: auto; }
        /* Report card only while a report is shown: once loaded, the viewer renders child
           elements whose IDs start with "...CRVPurchaseOrderReg_" (toolbar, pages). Before
           Search and after Clear it renders none, so the card stays hidden. */
        .qtn-app .qrg-rptcard:not(:has([id*="CRVPurchaseOrderReg_"])) { display: none; }
    </style>

    <asp:ScriptManager ID="ScriptManager1" EnablePartialRendering="true" runat="server">
        <Services>
            <asp:ServiceReference Path="~/webservice/SearchList.asmx"></asp:ServiceReference>
        </Services>
    </asp:ScriptManager>

    <div id="qsxFitRoot">
    <div class="qsx-page qtn-app">
        <div class="qsx-header">
            <div class="qsx-header__left">
                <div class="qsx-header__icon">&#128230;</div>
                <div>
                    <div class="qs-title">Purchase Order Register Report</div>
                    <div class="qs-subtitle">Purchase / Reports</div>
                </div>
            </div>
        </div>

    <table border="0" cellpadding="0" cellspacing="0" width="100%" align="center" class="bor_table qsx-maintable">
        <!--Filter-->
        <tr>
            <td>
                <div class="qrg-err">
                    <asp:Label ID="lblErrMsg" runat="server" CssClass="error_msg"></asp:Label>
                    <asp:HiddenField ID="hidCurrDt" runat="server" />
                </div>
                <div class="qs-card qs-gap qsx-filtercard">
                    <div class="qs-section-hd"><div class="qs-section-hd__dot"></div>Filter</div>
                    <div class="qs-card__body">
                        <div class="qrg-fgrid" style="--qrg-cols:2; --qrg-fw:290px;">
                            <span class="qs-label">Supplier</span>
                            <div class="qrg-cust">
                                <usrctrl:SearchList ID="usrctrlSupplier" runat="server" MaxLength="50" UsrCtrlWidth="280"
                                    ListHeight="170" DelayTime="250" ItemSelectedJsFn="fnSupplierSelected();" WebServiceName="SearchList"
                                    WebFunctionName="GetSuppData" UsrCtrlListWidth="275" TabIndex="7"></usrctrl:SearchList>
                                <asp:HiddenField ID="hidSupplier" runat="server" />
                                <asp:HiddenField ID="hidSupplierID" runat="server" />
                            </div>
                            <span class="qs-label">Status</span>
                            <div>
                                <asp:DropDownList runat="server" ID="cboStatus" CssClass="txtbox">
                                    <asp:ListItem Value="-1">All</asp:ListItem>
                                    <asp:ListItem Value="1">Active</asp:ListItem>
                                    <asp:ListItem Value="0">InActive</asp:ListItem>
                                </asp:DropDownList>
                            </div>

                            <span class="qs-label">Part Number</span>
                            <div class="qrg-cust">
                                <usrctrl:SearchList ID="usrctrlPartNumber" runat="server" MaxLength="50" UsrCtrlWidth="280"
                                    ListHeight="170" DelayTime="250" ItemSelectedJsFn="fnItemselectedPartNumber();"
                                    WebServiceName="SearchList" WebFunctionName="GetItemData" UsrCtrlListWidth="275"
                                    TabIndex="10" ValidateJsFn="fnPartNumberValidate();"></usrctrl:SearchList>
                                <asp:HiddenField ID="hidPartNumber" runat="server" />
                            </div>
                            <span class="qs-label">Item</span>
                            <div>
                                <asp:TextBox ID="txtItem" runat="server" Width="280" Enabled="false" CssClass="txtbox"></asp:TextBox>
                                <asp:HiddenField ID="hiditem" runat="server" />
                                <asp:HiddenField ID="hidItemId" runat="server" />
                            </div>

                            <span class="qs-label">Date From</span>
                            <div class="qrg-date">
                                <input id="txtDate" runat="server" width="81px" maxlength="50" readonly="readonly"
                                    borderwidth="1px" class="txtbox_date" type="text" />
                                <button id="btnreqdt" class="btn" type="reset" causesvalidation="false" title="Pick date">&#128197;</button>
                            </div>
                            <span class="qs-label">Date To</span>
                            <div class="qrg-date">
                                <input id="txtDateTo" runat="server" width="81px" maxlength="50" readonly="readonly"
                                    borderwidth="1px" class="txtbox_date" type="text" />
                                <button id="btnDateTo" class="btn" type="reset" causesvalidation="false" title="Pick date">&#128197;</button>
                            </div>

                            <span class="qs-label">Due Date From</span>
                            <div class="qrg-date">
                                <input id="txtDueDate" runat="server" width="81px" maxlength="50" borderwidth="1px"
                                    type="text" class="txtbox_date" readonly="readOnly" />
                                <button id="btnDueDate" class="btn" type="reset" causesvalidation="false" title="Pick date">&#128197;</button>
                            </div>
                            <span class="qs-label">Due Date To</span>
                            <div class="qrg-date">
                                <input id="txtDueDateTo" runat="server" width="81px" maxlength="50" borderwidth="1px"
                                    type="text" class="txtbox_date" readonly="readOnly" />
                                <button id="btnDueDateTo" class="btn" type="reset" causesvalidation="false" title="Pick date">&#128197;</button>
                            </div>

                            <span class="qs-label"></span>
                            <div>
                                <asp:CheckBox ID="chkIsDetailed" runat="server" CssClass="lbl_chk" onClick="fnchkDetail();"
                                    Text="Detailed" />
                            </div>
                        </div>
                        <div class="qrg-actions">
                            <asp:Button ID="btnSearch" runat="server" CssClass="btn" Text="Search"></asp:Button>
                            <asp:Button ID="btnClear" runat="server" CssClass="btn" Text="Clear"></asp:Button>
                        </div>
                    </div>
                </div>
            </td>
        </tr>
        <!--Report-->
        <tr>
            <td>
                <div class="qs-card qs-gap qrg-rptcard">
                    <div class="qs-section-hd"><div class="qs-section-hd__dot"></div>Report</div>
                    <div class="qs-card__body qrg-crystal">
                        <CR:CrystalReportViewer ID="CRVPurchaseOrderReg" EnableDrillDown="False" runat="server" AutoDataBind="true" HasSearchButton="False" HasToggleGroupTreeButton="False" ToolPanelView="None" CssFilename="../css/stylz_rept.css"></CR:CrystalReportViewer>
                    </div>
                </div>
            </td>
        </tr>
        <!--End Report-->
    </table>
    </div>
    </div>
</asp:Content>
