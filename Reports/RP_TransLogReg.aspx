<%@ Page Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false" CodeFile="RP_TransLogReg.aspx.vb" Inherits="Reports_RP_TransLogReg" title="Transaction Log" %>
<%@ Register Assembly="CrystalDecisions.Web, Version=13.0.2000.0, Culture=neutral, PublicKeyToken=692fbea5521e1304" Namespace="CrystalDecisions.Web" TagPrefix="CR" %>
<%@ Register TagPrefix="usrctrl" TagName="SearchList" Src="~/Usr_Ctrl/UsrCtrl_SearchListVer2.ascx"%>    
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
<script language='javascript' src="../js/RP_Date_RequestHandler.js" type="text/javascript"></script>
<script language='javascript' src="../js/calendar.js" type="text/javascript"></script>
<script language='javascript' src="../js/calendar-en.js" type="text/javascript"></script>
<script language='javascript' src="../js/calendar-setup.js" type="text/javascript" ></script>
<script language='javascript' src="../js/calendar1.js" type="text/javascript" ></script>
<script language='javascript' src="../js/RP_DateCompare.js" type="text/javascript" ></script>
<script language='javascript' src="../js/ideavalidation.js" type="text/javascript" ></script>
<script language='javascript' src="../js/RP_ReportSearch.js" type="text/javascript" ></script>

    <!-- Redesign: qsx header, Filter card laid out like the old page, Report card shown only while a
         report is loaded. Original markup: RP_TransLogReg.aspx.bak_predesign. All control IDs unchanged. -->
    <link rel="stylesheet" href="../css/quotation-page.css?v=1" />
    <link rel="stylesheet" href="../css/report-redesign.css?v=7" />
    <style type="text/css">
        /* report-redesign.css hides a filter card that has no PnlDateFilter panel; keep it visible.
           Search lists open over the Report card below. */
        .qtn-app .qsx-filtercard { display: block !important; position: relative; z-index: 20; overflow: visible !important; }
        .qtn-app .qsx-filtercard .qs-card__body { overflow: visible !important; }        /* Filter laid out like the old page:
             Date From [..] To [..]          V.No From [..] To [..]
             Transaction [..] Activity [..]            Ex:12/2008      Ex:12/2008
             Executive [...............]     Branch [...............] */
        .qtn-app .tlg-grid.qrg-fgrid { grid-template-columns: max-content 150px max-content 150px max-content 130px max-content 130px; }
        .qtn-app .tlg-grid > .tlg-right { padding-left: 40px; }
        .qtn-app .tlg-grid > .tlg-to { padding-left: 0; }
        .qtn-app .tlg-wide { grid-column: span 3; min-width: 0; }
        .qtn-app .tlg-wide > select.txtbox { width: 100% !important; }
        .qtn-app .tlg-hint { color: #dc2626; font-size: 11px; font-weight: 700; margin-top: -6px; }
        .qtn-app .qrg-cust select[id$="lstitems"] { min-width: 275px; box-sizing: border-box; background: #fff; }        /* Crystal report: centred in its card, scrolls sideways if wider than the card. */
        .qtn-app .qrg-crystal { display: flex; flex-direction: column; align-items: safe center; overflow-x: auto; }
        /* Report card only while a report is shown (viewer child IDs start with "...TransLog_"). */
        .qtn-app .qrg-rptcard:not(:has([id*="TransLog_"])) { display: none; }
    </style>

    <asp:ScriptManager ID="ScriptManager1" EnablePartialRendering="true" runat="server">
        <Services>
            <asp:ServiceReference Path="~/webservice/SearchList.asmx"></asp:ServiceReference>
        </Services>
    </asp:ScriptManager>

    <div id="qsxFitRoot">
    <div class="qsx-page qtn-app">        <div class="qsx-header">
            <div class="qsx-header__left">
                <div class="qsx-header__icon">&#128221;</div>
                <div>
                    <div class="qs-title">Transaction Log Report</div>
                    <div class="qs-subtitle">Stock / Reports</div>
                </div>
            </div>
        </div>
        <div style="display: none;">
            <asp:HiddenField ID="hidCurrDt" runat="server" />
            <asp:HiddenField ID="hidExecname" runat="server" />
            <asp:HiddenField ID="hidExec" runat="server" />
            <asp:HiddenField ID="hidFormID" runat="server" />
            <asp:HiddenField ID="hidForm" runat="server" />
        </div>

        <div class="qrg-err">
            <asp:Label ID="lblErrMsg" runat="server" CssClass="error_msg"></asp:Label>
        </div>

        <!--Filter-->
        <div class="qs-card qs-gap qsx-filtercard">
            <div class="qs-section-hd"><div class="qs-section-hd__dot"></div>Filter</div>
            <div class="qs-card__body">                <div class="qrg-fgrid tlg-grid">
                    <span class="qs-label">Date From</span>
                    <div class="qrg-date">
                        <input id="txtDateFrom" runat="server" width="90px" maxlength="50" readonly="readonly" borderwidth="1px" class="txtbox_date" type="text" tabindex="1" />
                        <button id="btndtfrm" type="reset" causesvalidation="false" class="btn" tabindex="2" title="Pick date">&#128197;</button>
                    </div>
                    <span class="qs-label tlg-to">To</span>
                    <div class="qrg-date">
                        <input id="txtDateTo" runat="server" width="90px" maxlength="50" readonly="readonly" borderwidth="1px" class="txtbox_date" type="text" tabindex="3" />
                        <button id="btnreqdt" type="reset" causesvalidation="false" class="btn" tabindex="4" title="Pick date">&#128197;</button>
                    </div>
                    <span class="qs-label tlg-right">V.No From</span>
                    <div>
                        <asp:TextBox runat="server" ID="txtVoucherFrom" CssClass="txtbox" TabIndex="5"></asp:TextBox>
                    </div>
                    <span class="qs-label tlg-to">To</span>
                    <div>
                        <asp:TextBox runat="server" ID="txtVoucherTo" CssClass="txtbox" TabIndex="6"></asp:TextBox>
                    </div>

                    <span class="qs-label">Transaction</span>
                    <div class="qrg-cust">
                        <usrctrl:SearchList ID="usrctrlForm" runat="server" MaxLength="50" UsrCtrlWidth="150" ListHeight="170" DelayTime="250" ItemSelectedJsFn="fnFormSelected();" WebServiceName="SearchList" WebFunctionName="fnFormName" UsrCtrlListWidth="275" TabIndex="7"></usrctrl:SearchList>
                    </div>
                    <span class="qs-label tlg-to">Activity</span>
                    <div>
                        <asp:DropDownList ID="cboActivity" runat="server" CssClass="txtbox" TabIndex="8">
                            <asp:ListItem Text="All" Value="0"></asp:ListItem>
                            <asp:ListItem Text="ADD" Value="1"></asp:ListItem>
                            <asp:ListItem Text="UPDATE" Value="2"></asp:ListItem>
                            <asp:ListItem Text="DELETE" Value="3"></asp:ListItem>
                        </asp:DropDownList>
                    </div>
                    <span></span>
                    <div class="tlg-hint">Ex:12/2008</div>
                    <span></span>
                    <div class="tlg-hint">Ex:12/2008</div>

                    <span class="qs-label">Executive</span>
                    <div class="tlg-wide qrg-cust">
                        <usrctrl:SearchList ID="usrctrlExec" runat="server" MaxLength="50" UsrCtrlWidth="370" ListHeight="170" DelayTime="250" ItemSelectedJsFn="fnExecutiveSelected();" WebServiceName="SearchList" WebFunctionName="fnBranchExecutiveName" UsrCtrlListWidth="370" TabIndex="9" ValidateJsFn="fnBrExecutiveSelected();"></usrctrl:SearchList>
                    </div>
                    <span class="qs-label tlg-right">Branch</span>
                    <div class="tlg-wide">
                        <asp:DropDownList ID="cboBranch" runat="server" CssClass="txtbox" TabIndex="10" onchange="fnbrchange();"></asp:DropDownList>
                    </div>
                </div>                <div class="qrg-actions">
                    <asp:Button ID="btnSearch" runat="server" CssClass="btn" Text="Search" TabIndex="11"></asp:Button>
                    <asp:Button runat="server" CssClass="btn" ID="btnClear" Text="Clear" UseSubmitBehavior="False" TabIndex="12"></asp:Button>
                </div>
            </div>
        </div>

        <!--Report-->
        <div class="qs-card qs-gap qrg-rptcard">
            <div class="qs-section-hd"><div class="qs-section-hd__dot"></div>Report</div>
            <div class="qs-card__body qrg-crystal">
                <CR:CrystalReportViewer ID="TransLog" runat="server" AutoDataBind="true" HasSearchButton="False" HasToggleGroupTreeButton="False"
                    CssFilename="../css/stylz_rept.css" EnableDrillDown="False" ToolPanelView="None"></CR:CrystalReportViewer>
            </div>
        </div>
    </div>
    </div>
</asp:Content>