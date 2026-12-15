<%@ Page Language="VB" enableEventValidation="false" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false" CodeFile="RP_DaySummary.aspx.vb" Inherits="Reports_RP_DaySummary" title=""  %>
<%@ Register Assembly="CrystalDecisions.Web, Version=13.0.2000.0, Culture=neutral, PublicKeyToken=692fbea5521e1304" Namespace="CrystalDecisions.Web" TagPrefix="CR" %>
<%@ Register TagPrefix="usrctrl" TagName="Header" Src="~/usr_ctrl/UsrCtrk_ItemSearchQuery.ascx"%>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <script language='JavaScript' src="../js/RP_DaySummary.js" type='text/javascript'></script>
    <script language='javascript' src="../js/calendar.js" type="text/javascript"></script>
    <script language='javascript' src="../js/calendar-en.js" type="text/javascript"></script>
    <script language='javascript' src="../js/calendar-setup.js" type="text/javascript"></script>
    <script language='javascript' src="../js/RP_Date_RequestHandler.js" type="text/javascript"></script>

    <!-- Redesign: same look as Reports/RP_SalesOrderReg.aspx (qsx header, Filter card,
         Report card shown only while a report is loaded). The code-behind puts the title
         into lblTitle, which is now the header title.
         Original markup: RP_DaySummary.aspx.bak_predesign. All control IDs unchanged. -->
    <link rel="stylesheet" href="../css/quotation-page.css?v=1" />
    <link rel="stylesheet" href="../css/report-redesign.css?v=7" />
    <style type="text/css">
        /* report-redesign.css hides a filter card that has no PnlDateFilter panel; keep it visible. */
        .qtn-app .qsx-filtercard { display: block !important; }
        /* Progress message ("Day Summary calculation inprogress...") centred under the buttons. */
        .qtn-app .dsm-progress { text-align: center; margin-top: 8px; }
        .qtn-app .dsm-progress img { vertical-align: middle; }
        /* Crystal report: centred in its card, scrolls sideways if wider than the card. */
        .qtn-app .qrg-crystal { display: flex; flex-direction: column; align-items: safe center; overflow-x: auto; }
        /* Report card only while a report is shown: once loaded, the viewer renders child
           elements whose IDs start with "...DaySummary_" (toolbar, pages). Before Search and
           after Clear it renders none, so the card stays hidden. */
        .qtn-app .qrg-rptcard:not(:has([id*="DaySummary_"])) { display: none; }
    </style>

    <asp:ScriptManager ID="SM_DailySummary" runat="server" AsyncPostBackTimeOut="1000000">
        <Services>
        </Services>
    </asp:ScriptManager>

    <div id="qsxFitRoot">
    <div class="qsx-page qtn-app">
        <div class="qsx-header">
            <div class="qsx-header__left">
                <div class="qsx-header__icon">&#128197;</div>
                <div>
                    <div class="qs-title"><asp:Label ID="lblTitle" runat="Server"></asp:Label></div>
                    <div class="qs-subtitle">Sales / Reports</div>
                </div>
            </div>
        </div>

    <table border="0" cellpadding="0" cellspacing="0" width="100%" align="center" class="bor_table qsx-maintable">
        <!--Filter-->
        <tr>
            <td>
                <div class="qrg-err">
                    <asp:UpdatePanel ID="pnllabel" runat="server" UpdateMode="Conditional">
                        <ContentTemplate>
                            <asp:Label ID="lblerrmsg" runat="server" CssClass="error_msg"></asp:Label>
                        </ContentTemplate>
                        <Triggers>
                            <asp:AsyncPostBackTrigger ControlID="btnGenerate" EventName="Click"></asp:AsyncPostBackTrigger>
                        </Triggers>
                    </asp:UpdatePanel>
                </div>
                <div class="qs-card qs-gap qsx-filtercard">
                    <div class="qs-section-hd"><div class="qs-section-hd__dot"></div>Filter</div>
                    <div class="qs-card__body">
                        <div class="qrg-fgrid" style="--qrg-cols:3; --qrg-fw:200px;">
                            <span class="qs-label">Branch</span>
                            <div>
                                <asp:DropDownList ID="cboBranch" runat="server" CssClass="txtbox" TabIndex="5"></asp:DropDownList>
                            </div>
                            <span class="qs-label"><asp:Label ID="lblDateFrom" BorderStyle="none" runat="server">Date From</asp:Label></span>
                            <div class="qrg-date">
                                <input id="txtDtFrom" class="txtbox_date" type="text" runat="server" readonly="readOnly" width="80px" />
                                <button id="btnDtFrom" class="btn" onclick="return btnDt_onclick()" type="reset" causesvalidation="false" title="Pick date">&#128197;</button>
                            </div>
                            <span class="qs-label"><asp:Label ID="lblDateTo" BorderStyle="none" runat="server">Date To</asp:Label></span>
                            <div class="qrg-date">
                                <input id="txtDtTo" class="txtbox_date" type="text" runat="server" readonly="readOnly" width="80px" />
                                <button id="btnDtTo" class="btn" onclick="return btnDt_onclick()" type="reset" causesvalidation="false" title="Pick date">&#128197;</button>
                            </div>
                        </div>
                        <div class="qrg-actions">
                            <span class="hiddencol" style="display: none;">
                                <asp:Button ID="btnGenerate" OnClientClick="return fnValidate();" runat="server" CssClass="btn" Text="Generate"></asp:Button>
                            </span>
                            <asp:Button ID="btnSearch" OnClientClick="return fnValidate();" runat="server" CssClass="btn" Text="Search"></asp:Button>
                            <asp:Button ID="btnClear" runat="server" CssClass="btn" Text="Clear"></asp:Button>
                        </div>
                        <div class="dsm-progress">
                            <asp:UpdatePanel ID="pnlProgressImage" runat="server" UpdateMode="Conditional">
                                <ContentTemplate>
                                    <asp:UpdateProgress ID="udpMsg" runat="server">
                                        <ProgressTemplate>
                                            <span class="error_msg">Day Summary calculation inprogress...</span><img src="../images/Progress.gif" alt="" />
                                        </ProgressTemplate>
                                    </asp:UpdateProgress>
                                </ContentTemplate>
                                <Triggers>
                                    <asp:AsyncPostBackTrigger ControlID="btnGenerate" EventName="Click"></asp:AsyncPostBackTrigger>
                                </Triggers>
                            </asp:UpdatePanel>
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
                        <CR:CrystalReportViewer ID="DaySummary" runat="server" AutoDataBind="true" EnableDrillDown="false"
                            HasDrillUpButton="false" ToolPanelView="None" HasSearchButton="False" HasToggleGroupTreeButton="False"></CR:CrystalReportViewer>
                    </div>
                </div>
            </td>
        </tr>
        <!--End Report-->
    </table>
    </div>
    </div>
</asp:Content>
