<%@ Page Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false"
    CodeFile="RP_DCPurchaseBillStatus.aspx.vb" Inherits="Reports_RP_DCPurchaseBillStatus"
    Title="DC Purchase Bill Status " %>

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
    <script language='javascript' src="../js/RP_DCPurchaseBillStatusVoucherno.js" type="text/javascript"></script>
    <script language='javascript' src="../js/RP_ReportSearch.js" type="text/javascript"></script>

    <!-- Redesign: same look as Reports/RP_PurchaseOrderReg.aspx (qsx header, Filter card,
         Report card shown only while a report is loaded).
         Original markup: RP_DCPurchaseBillStatus.aspx.bak_predesign. All control IDs unchanged. -->
    <link rel="stylesheet" href="../css/quotation-page.css?v=1" />
    <link rel="stylesheet" href="../css/report-redesign.css?v=7" />
    <style type="text/css">
        /* report-redesign.css hides a filter card that has no PnlDateFilter panel; keep it visible.
           Part Number / Item / Supplier suggestion lists open over the Report card below. */
        .qtn-app .qsx-filtercard { display: block !important; position: relative; z-index: 20; overflow: visible !important; }
        .qtn-app .qsx-filtercard .qs-card__body { overflow: visible !important; }
        /* Crystal report: centred in its card, scrolls sideways if wider than the card. */
        .qtn-app .qrg-crystal { display: flex; flex-direction: column; align-items: safe center; overflow-x: auto; }
        /* Report card only while a report is shown: once loaded, the viewer renders child
           elements whose IDs start with "...DCPurchaseBillStatus_" (toolbar, pages). Before
           Search and after Clear it renders none, so the card stays hidden. */
        .qtn-app .qrg-rptcard:not(:has([id*="DCPurchaseBillStatus_"])) { display: none; }
    </style>

    <asp:ScriptManager ID="ScriptManager1" EnablePartialRendering="true" runat="server">
        <Services>
            <asp:ServiceReference Path="~/WebService/SearchList.asmx"></asp:ServiceReference>
        </Services>
    </asp:ScriptManager>

    <div id="qsxFitRoot">
    <div class="qsx-page qtn-app">
        <div class="qsx-header">
            <div class="qsx-header__left">
                <div class="qsx-header__icon">&#128203;</div>
                <div>
                    <div class="qs-title">DC Purchase Bill Status</div>
                    <div class="qs-subtitle">Purchase / Reports</div>
                </div>
            </div>
        </div>

    <table border="0" cellpadding="0" cellspacing="0" width="100%" align="center" class="bor_table qsx-maintable">
        <tr style="display: none;">
            <td>
                <asp:HiddenField ID="hidCurrDt" runat="server" />
                <asp:HiddenField ID="hidSupplier" runat="server" />
                <asp:HiddenField ID="hidItem" runat="server" />
                <asp:HiddenField ID="hidPartNumber" runat="server" />
                <asp:HiddenField ID="hidItemId" runat="server" />
            </td>
        </tr>
        <!--Filter-->
        <tr>
            <td>
                <div class="qrg-err">
                    <asp:Label runat="server" ID="lblErrMsg" CssClass="error_msg"></asp:Label>
                </div>
                <div class="qs-card qs-gap qsx-filtercard">
                    <div class="qs-section-hd"><div class="qs-section-hd__dot"></div>Filter</div>
                    <div class="qs-card__body">
                        <div class="qrg-fgrid" style="--qrg-cols:2; --qrg-fw:290px;">
                            <span class="qs-label">DCP No From</span>
                            <div>
                                <asp:TextBox ID="txtNoFrom" runat="server" onkeypress="if (isNaN( String.fromCharCode(event.keyCode) )) return false;" CssClass="txtbox" TabIndex="1"></asp:TextBox>
                            </div>
                            <span class="qs-label">DCP No To</span>
                            <div>
                                <asp:TextBox ID="txtTo" runat="server" onkeypress="if (isNaN( String.fromCharCode(event.keyCode) )) return false;" CssClass="txtbox" TabIndex="2"></asp:TextBox>
                            </div>

                            <span class="qs-label">Date From</span>
                            <div class="qrg-date">
                                <input id="txtDateFrom" runat="server" borderwidth="1px" maxlength="50" width="90px"
                                    enabled="false" class="txtbox_date" type="text" readonly="readOnly" tabindex="3" />
                                <button id="btndtfrm" type="reset" causesvalidation="false" class="btn" tabindex="4" title="Pick date">&#128197;</button>
                            </div>
                            <span class="qs-label">Date To</span>
                            <div class="qrg-date">
                                <input id="txtDateTo" runat="server" borderwidth="1px" maxlength="50" width="90px"
                                    enabled="false" class="txtbox_date" type="text" readonly="readOnly" tabindex="5" />
                                <button id="btndtto" type="reset" causesvalidation="false" class="btn" tabindex="6" title="Pick date">&#128197;</button>
                            </div>

                            <span class="qs-label">Part Number</span>
                            <div class="qrg-cust">
                                <usrctrl:SearchList ID="usrctrlPartNumber" runat="server" MaxLength="50" UsrCtrlWidth="280"
                                    ListHeight="170" DelayTime="250" ItemSelectedJsFn="fnItemselectedPart();" WebServiceName="SearchList"
                                    WebFunctionName="GetItemData" UsrCtrlListWidth="275" TabIndex="7" ValidateJsFn="fnPartNumberValidate();">
                                </usrctrl:SearchList>
                            </div>
                            <span class="qs-label">Item</span>
                            <div class="qrg-cust">
                                <usrctrl:SearchList ID="usrctrlItem" runat="server" MaxLength="50" UsrCtrlWidth="280"
                                    ListHeight="170" DelayTime="250" ItemSelectedJsFn="fnItemselected();" WebServiceName="SearchList"
                                    WebFunctionName="GetUsrCtrlItemName" UsrCtrlListWidth="275" TabIndex="8"></usrctrl:SearchList>
                            </div>

                            <span class="qs-label">Supplier</span>
                            <div class="qrg-cust">
                                <usrctrl:SearchList ID="usrctrlSupplier" runat="server" MaxLength="50" UsrCtrlWidth="280"
                                    ListHeight="170" DelayTime="250" ItemSelectedJsFn="fnSupplierSelected();" WebServiceName="SearchList"
                                    WebFunctionName="GetSuppData" UsrCtrlListWidth="275" TabIndex="9"></usrctrl:SearchList>
                            </div>
                            <span class="qs-label">Bal Qty</span>
                            <div>
                                <asp:DropDownList runat="server" ID="cboBalQty" CssClass="txtbox" TabIndex="10">
                                    <asp:ListItem Value="0">All</asp:ListItem>
                                    <asp:ListItem Value="1">>0</asp:ListItem>
                                    <asp:ListItem Value="2">=0</asp:ListItem>
                                </asp:DropDownList>
                            </div>

                            <span class="qs-label">Order By</span>
                            <div>
                                <asp:DropDownList ID="cboOrderBy" runat="server" CssClass="txtbox" TabIndex="11">
                                    <asp:ListItem Text="No" Value="1"></asp:ListItem>
                                    <asp:ListItem Text="Date" Value="2"></asp:ListItem>
                                    <asp:ListItem Text="Supplier" Value="3"></asp:ListItem>
                                </asp:DropDownList>
                            </div>
                        </div>
                        <div class="qrg-actions">
                            <asp:Button runat="server" ID="btnSearch" CssClass="btn" Text="Search"
                                TabIndex="12" OnClientClick="return fntxtVnoSelected();"></asp:Button>
                            <asp:Button runat="server" ID="btnClear" CssClass="btn" Text="Clear" TabIndex="13">
                            </asp:Button>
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
                        <CR:CrystalReportViewer ID="DCPurchaseBillStatus" runat="server" AutoDataBind="true"
                            HasSearchButton="False" HasToggleGroupTreeButton="False" ToolPanelView="None">
                        </CR:CrystalReportViewer>
                    </div>
                </div>
            </td>
        </tr>
        <!--End Report-->
    </table>
    </div>
    </div>
</asp:Content>
