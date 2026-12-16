<%@ Page Language="VB" MasterPageFile="~/General/MasterPage.master" AutoEventWireup="false" CodeFile="RP_PriceComparisonMIS.aspx.vb" Inherits="Reports_RP_PriceComparisonMIS" title="Price Comparison Report" %>
<%@ Register Assembly="System.Web.Extensions" Namespace="System.Web.UI" TagPrefix="asp" %>
<%@ Register Assembly="CrystalDecisions.Web, Version=13.0.2000.0, Culture=neutral, PublicKeyToken=692fbea5521e1304" Namespace="CrystalDecisions.Web" TagPrefix="CR" %>
<%@ Register TagPrefix="usrctrl" TagName="Header"	Src="~/usr_ctrl/UsrCtrk_ItemSearchQuery.ascx"%>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <!-- Redesign: qsx header + Report card. Original markup: RP_PriceComparisonMIS.aspx.bak_predesign. IDs unchanged. -->
    <link rel="stylesheet" href="../css/quotation-page.css?v=1" />
    <link rel="stylesheet" href="../css/report-redesign.css?v=7" />
    <style type="text/css">
        /* Crystal report: centred in its card, scrolls sideways if wider than the card. */
        .qtn-app .qrg-crystal { display: flex; flex-direction: column; align-items: safe center; overflow-x: auto; }
    </style>

    <asp:ScriptManager id="SM_PriceComparisonMIS" runat="server">
        <services>
            <asp:ServiceReference Path="..\WebService\SearchList.asmx"></asp:ServiceReference>
        </services>
    </asp:ScriptManager>

    <div id="qsxFitRoot">
    <div class="qsx-page qtn-app">
        <div class="qsx-header">
            <div class="qsx-header__left">
                <div class="qsx-header__icon">&#128200;</div>
                <div>
                    <div class="qs-title">Price Comparison Report</div>
                    <div class="qs-subtitle">Reports</div>
                </div>
            </div>
        </div>

        <div class="qrg-err">
            <asp:Label ID="lblerrmsg" runat="server"></asp:Label>
        </div>

        <!--Report-->
        <div class="qs-card qs-gap qrg-rptcard">
            <div class="qs-section-hd"><div class="qs-section-hd__dot"></div>Report</div>
            <div class="qs-card__body qrg-crystal">
                <CR:CrystalReportViewer ID="PriceComparisonReportViewer" runat="server" AutoDataBind="true"
                    CssFilename="../css/stylz_rept.css" HasSearchButton="False"
                    HasToggleGroupTreeButton="False" ToolPanelView="None" />
            </div>
        </div>
    </div>
    </div>
</asp:Content>