<%@ Page Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false" CodeFile="RP_ExecutiveTarget_Report.aspx.vb" Inherits="Reports_RP_ExecutiveTarget_Report" Title="Executives Target" %>

<%@ Register Assembly="CrystalDecisions.Web, Version=13.0.2000.0, Culture=neutral, PublicKeyToken=692fbea5521e1304" Namespace="CrystalDecisions.Web" TagPrefix="CR" %>
<%@ Register TagPrefix="usrctrl" TagName="SearchList" Src="~/Usr_Ctrl/UsrCtrl_SearchListVer2.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="AMDVC" Src="~/Usr_Ctrl/usrctrl_GENAMDVC_RightsVer2.ascx" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script language='javascript' src="../js/UsrCtrl.js" type="text/javascript"></script>
    <script language='javascript' src="../js/ideavalidation.js" type="text/javascript"></script>
    <script language='javascript' src="../js/RP_ExeutiveTarget_Report.js" type="text/javascript"></script>

    <!-- Redesign: qsx header, Filter card (old one-line layout), Report card shown once a report is rendered.
         Original markup: RP_ExecutiveTarget_Report.aspx.bak_predesign. All control IDs unchanged. -->
    <link rel="stylesheet" href="../css/quotation-page.css?v=1" />
    <link rel="stylesheet" href="../css/report-redesign.css?v=7" />
    <style type="text/css">
        /* report-redesign.css hides a filter card that has no PnlDateFilter panel; keep it visible.
           The Executive search list opens over the Report card below. */
        .qtn-app .qsx-filtercard { display: block !important; position: relative; z-index: 20; overflow: visible !important; }
        .qtn-app .qsx-filtercard .qs-card__body { overflow: visible !important; }
        .qtn-app .etr-grid.qrg-fgrid { grid-template-columns: max-content 170px max-content 290px max-content 140px auto; justify-content: center; column-gap: 14px; }
        .qtn-app .etr-grid select.txtbox { width: 100% !important; }
        .qtn-app .etr-grid select[id$="cboFyear"] { width: 120px !important; }
        .qtn-app .qrg-cust select[id$="lstitems"] { width: 290px !important; box-sizing: border-box; background: #fff; }
        /* Crystal report: centred in its card, scrolls sideways if wider than the card. */
        .qtn-app .qrg-crystal { display: flex; flex-direction: column; align-items: safe center; overflow-x: auto; }
        /* Report card only while a report is shown (viewer child IDs start with "...crvExecTarget_"). */
        .qtn-app .qrg-rptcard:not(:has([id*="crvExecTarget_"])) { display: none; }
    </style>

    <asp:ScriptManager ID="ScriptManager1" EnablePartialRendering="true" runat="server">
        <Services>
            <asp:ServiceReference Path="~/webservice/SearchList.asmx"></asp:ServiceReference>
        </Services>
    </asp:ScriptManager>

    <div style="display: none;">
        <asp:HiddenField ID="hidExecutiveID" runat="server" />
        <asp:HiddenField ID="hidExecutiveName" runat="server" />
        <usrctrl:AMDVC ID="AMDVC" runat="server"></usrctrl:AMDVC>
    </div>

    <div id="qsxFitRoot">
    <div class="qsx-page qtn-app">
        <div class="qsx-header">
            <div class="qsx-header__left">
                <div class="qsx-header__icon">&#127919;</div>
                <div>
                    <div class="qs-title">Executives Target Report</div>
                    <div class="qs-subtitle">Reports</div>
                </div>
            </div>
        </div>

        <div class="qrg-err">
            <asp:Label ID="lblerrmsg" runat="server" CssClass="error_msg"></asp:Label>
        </div>

        <!--Filter-->
        <div class="qs-card qs-gap qsx-filtercard">
            <div class="qs-section-hd"><div class="qs-section-hd__dot"></div>Filter</div>
            <div class="qs-card__body">
                <div class="qrg-fgrid etr-grid">
                    <span class="qs-label">Branch</span>
                    <div>
                        <asp:DropDownList ID="cboBranch" onChange="" runat="server" CssClass="txtbox" TabIndex="5">
                            <asp:ListItem Text="All" Value="-1"></asp:ListItem>
                        </asp:DropDownList>
                    </div>
                    <span class="qs-label">Executive</span>
                    <div class="qrg-cust">
                        <usrctrl:SearchList ID="usrctrlExecutive" TabIndex="3" runat="server" MaxLength="50" UsrCtrlListWidth="290" WebFunctionName="fnBranchExecutiveName" WebServiceName="SearchList" ItemSelectedJsFn="fnSelectItem();" DelayTime="250" ValidateJsFn="fnBranchingExecutiveSearch();" ListHeight="170" UsrCtrlWidth="290"></usrctrl:SearchList>
                    </div>
                    <span class="qs-label">Report In</span>
                    <div>
                        <asp:DropDownList ID="cboRptIn" onChange="" runat="server" CssClass="txtbox" TabIndex="5">
                            <asp:ListItem Value="-1" Text="Select"></asp:ListItem>
                            <asp:ListItem Value="10000" Text="TenThousand"></asp:ListItem>
                            <asp:ListItem Value="100000" Text="Lakh"></asp:ListItem>
                            <asp:ListItem Value="10000000" Text="Crore"></asp:ListItem>
                        </asp:DropDownList>
                    </div>
                    <div>
                        <asp:DropDownList ID="cboFyear" onChange="" runat="server" CssClass="txtbox" TabIndex="5"></asp:DropDownList>
                    </div>
                </div>
                <div class="qrg-actions">
                    <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="btn" TabIndex="15" />
                    <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="btn" TabIndex="16" />
                </div>
            </div>
        </div>

        <!--Report-->
        <div class="qs-card qs-gap qrg-rptcard">
            <div class="qs-section-hd"><div class="qs-section-hd__dot"></div>Report</div>
            <div class="qs-card__body qrg-crystal">
                <CR:CrystalReportViewer ID="crvExecTarget" runat="server" AutoDataBind="true" HasGotoPageButton="False" HasSearchButton="False" HasToggleGroupTreeButton="False" HyperlinkTarget="_blank" ToolPanelView="None" />
            </div>
        </div>
    </div>
    </div>
</asp:Content>