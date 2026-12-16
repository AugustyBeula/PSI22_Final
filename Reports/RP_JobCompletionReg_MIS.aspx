<%@ Page Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false" CodeFile="RP_JobCompletionReg_MIS.aspx.vb" Inherits="Reports_RP_JobCompletionReg_MIS" title="Job Completion Register" %>
<%@ Register Assembly="CrystalDecisions.Web, Version=13.0.2000.0, Culture=neutral, PublicKeyToken=692fbea5521e1304" Namespace="CrystalDecisions.Web" TagPrefix="CR" %>
<%@ Register TagPrefix="usrctrl" TagName="SearchList" Src="~/Usr_Ctrl/UsrCtrl_SearchListVer2.ascx"  %>    
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
<script language='javascript' src="../js/RP_Date_RequestHandler.js" type="text/javascript"></script>
<script language='javascript' src="../js/calendar.js" type="text/javascript"></script>
<script language='javascript' src="../js/calendar-en.js" type="text/javascript"></script>
<script language='javascript' src="../js/calendar-setup.js" type="text/javascript" ></script>
<script language='javascript' src="../js/calendar1.js" type="text/javascript" ></script>
<script language='javascript' src="../js/RP_DateCompare_Job.js" type="text/javascript" ></script>
<script language='javascript' src="../js/ideavalidation.js" type="text/javascript" ></script>
<script language='javascript' src="../js/RP_JobAllocation_Comp.js" type="text/javascript" ></script>

    <!-- Redesign: qsx header, Filter card, Report card shown only while a report is loaded.
         Original markup: RP_JobCompletionReg_MIS.aspx.bak_predesign. All control IDs unchanged. -->    <link rel="stylesheet" href="../css/quotation-page.css?v=1" />
    <link rel="stylesheet" href="../css/report-redesign.css?v=7" />
    <style type="text/css">
        /* report-redesign.css hides a filter card that has no PnlDateFilter panel; keep it visible.
           Search lists open over the cards below. */
        .qtn-app .qsx-filtercard { display: block !important; position: relative; z-index: 20; overflow: visible !important; }
        .qtn-app .qsx-filtercard .qs-card__body { overflow: visible !important; }
        .qtn-app .qrg-cust select[id$="lstitems"] { min-width: 300px; box-sizing: border-box; background: #fff; }
        .qtn-app .xr-hint { color: #dc2626; font-size: 11px; font-weight: 700; margin-top: -6px; }
        .qtn-app .xr-wide { grid-column: span 3; display: flex; align-items: center; gap: 6px; min-width: 0; }
        .qtn-app .xr-wide > :first-child { flex: 1 1 auto; min-width: 0; }
        .qtn-app .xr-wide input.btn { height: 30px; padding: 0 10px; border-radius: 6px; flex: 0 0 auto; }
        /* Crystal report: centred in its card, scrolls sideways if wider than the card. */
        .qtn-app .qrg-crystal { display: flex; flex-direction: column; align-items: safe center; overflow-x: auto; }        .qtn-app .wac-grid.qrg-fgrid { grid-template-columns: max-content 180px max-content 300px; }
        .qtn-app .qrg-rptcard:not(:has([id*="CRVJobCompletionReg1_"])) { display: none; }
    </style>

    <asp:ScriptManager ID="ScriptManager1" EnablePartialRendering="true" runat="server">
        <Services>
            <asp:ServiceReference Path="../webservice/SearchList.asmx"></asp:ServiceReference>
        </Services>
    </asp:ScriptManager>
    <div id="qsxFitRoot">
    <div class="qsx-page qtn-app">
        <div class="qsx-header">
            <div class="qsx-header__left">
                <div class="qsx-header__icon">&#128197;</div>
                <div>
                    <div class="qs-title">Work Allocation and Completion Chart</div>
                    <div class="qs-subtitle">Services / Reports</div>
                </div>
            </div>
        </div>
        <div style="display: none;">
            <asp:HiddenField ID="hidCurrDt" runat="server" />
            <asp:HiddenField ID="hidMechanic" runat="server" />
        </div>

        <div class="qrg-err">
            <asp:Label runat="server" ID="lblErrMsg" CssClass="error_msg"></asp:Label>
        </div>
        <!--Filter-->
        <div class="qs-card qs-gap qsx-filtercard">
            <div class="qs-section-hd"><div class="qs-section-hd__dot"></div>Filter</div>
            <div class="qs-card__body">                <div class="qrg-fgrid wac-grid">
                    <span class="qs-label">Date</span>
                    <div class="qrg-date">
                        <input id="txtDateFrom" runat="server" class="txtbox_date" enabled="false" maxlength="50" type="text" readonly="readOnly" tabindex="1" />
                        <button id="btndtfrm" type="reset" causesvalidation="false" class="btn" tabindex="2" title="Pick date">&#128197;</button>
                    </div>
                    <span class="qs-label">Mechanic Name</span>
                    <div class="qrg-cust">
                        <usrctrl:SearchList ID="usrctrlCustomer" UsrCtrlListWidth="450" runat="server" MaxLength="50" UsrCtrlWidth="300" ListHeight="150" DelayTime="250" ItemSelectedJsFn="fnMechanicSelected();" WebServiceName="SearchList" WebFunctionName="GetMechanicData" TabIndex="3"></usrctrl:SearchList>
                    </div>
                </div>
                <div class="qrg-actions">
                    <asp:Button runat="server" ID="btnSearch" CssClass="btn" Text="Search" TabIndex="4"></asp:Button>
                    <asp:Button runat="server" ID="btnClear" CssClass="btn" Text="Clear" TabIndex="5"></asp:Button>
                </div>
            </div>
        </div>
        <!--Report-->
        <div class="qs-card qs-gap qrg-rptcard">
            <div class="qs-section-hd"><div class="qs-section-hd__dot"></div>Report</div>
            <div class="qs-card__body qrg-crystal">
                <CR:CrystalReportViewer ID="CRVJobCompletionReg1" runat="server" AutoDataBind="true" HasSearchButton="False" HasToggleGroupTreeButton="False" CssFilename="../css/stylz_rept.css" ToolPanelView="None"></CR:CrystalReportViewer>
            </div>
        </div>
    </div>
    </div>
</asp:Content>