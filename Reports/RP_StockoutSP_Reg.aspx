<%@ Page Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false"
    CodeFile="RP_StockoutSP_Reg.aspx.vb" Inherits="Reports_RP_StockoutSP_Reg" Title="Stockout StockPoint Register" %>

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
    <script language='javascript' src="../js/RP_StockReportsSearch.js?v=1.1" type="text/javascript"></script>

    <!-- Redesign: same look as Reports/RP_SalesOrderReg.aspx (qsx header, Filter card,
         Report card shown only while a report is loaded).
         Original markup: RP_StockoutSP_Reg.aspx.bak_predesign. All control IDs unchanged. -->
    <link rel="stylesheet" href="../css/quotation-page.css?v=1" />
    <link rel="stylesheet" href="../css/report-redesign.css?v=7" />
    <style type="text/css">
        /* report-redesign.css hides a filter card that has no PnlDateFilter panel; keep it visible.
           Search lists drop down over the Report card instead of being clipped. */
        .qtn-app .qsx-filtercard { display: block !important; position: relative; z-index: 20; overflow: visible !important; }
        .qtn-app .qsx-filtercard .qs-card__body { overflow: visible !important; }
        .qtn-app .qrg-cust select[id$="lstitems"] { width: 290px !important; box-sizing: border-box; background: #fff; }
        .qtn-app .ssp-item input.txtbox { width: 100% !important; height: 26px; box-sizing: border-box; }
        /* Crystal report: centred in its card, scrolls sideways if wider than the card. */
        .qtn-app .qrg-crystal { display: flex; flex-direction: column; align-items: safe center; overflow-x: auto; }
        /* Report card only while a report is shown: once loaded, the viewer renders child
           elements whose IDs start with "...crvStockOutSP_" (toolbar, pages). */
        .qtn-app .qrg-rptcard:not(:has([id*="crvStockOutSP_"])) { display: none; }
    </style>

    <asp:ScriptManager ID="ScriptManager1" EnablePartialRendering="true" runat="server">
        <services>
             <asp:ServiceReference Path="~/webservice/SearchList.asmx">
             </asp:ServiceReference>
        </services>
    </asp:ScriptManager>

    <div id="qsxFitRoot">
    <div class="qsx-page qtn-app">
        <div class="qsx-header">
            <div class="qsx-header__left">
                <div class="qsx-header__icon">&#128228;</div>
                <div>
                    <div class="qs-title">Stockout StockPoint Register</div>
                    <div class="qs-subtitle">Stock / Reports</div>
                </div>
            </div>
        </div>

        <div style="display: none;">
            <asp:HiddenField ID="hidCurrDt" runat="server" />
        </div>

        <div class="qrg-err">
            <asp:Label runat="server" ID="lblErrMsg" CssClass="error_msg"></asp:Label>
        </div>

        <!--Filter-->
        <div class="qs-card qs-gap qsx-filtercard">
            <div class="qs-section-hd"><div class="qs-section-hd__dot"></div>Filter</div>
            <div class="qs-card__body">
                <div class="qrg-fgrid" style="--qrg-cols:2; --qrg-fw:290px;">
                    <span class="qs-label">V.No From</span>
                    <div><asp:TextBox ID="txtVNOFrom" runat="server" CssClass="txtbox"></asp:TextBox></div>
                    <span class="qs-label">V.No To</span>
                    <div><asp:TextBox ID="txtVNOTo" runat="server" CssClass="txtbox"></asp:TextBox></div>

                    <span class="qs-label">Date From</span>
                    <div class="qrg-date">
                        <input type="text" id="txtDateFrom" runat="server" class="txtbox_date" readonly="readOnly" />
                        <button id="btnFromDt" class="btn" type="reset" causesvalidation="false" title="Pick date">&#128197;</button>
                    </div>
                    <span class="qs-label">Date To</span>
                    <div class="qrg-date">
                        <input type="text" id="txtDateTo" runat="server" class="txtbox_date" readonly="readOnly" />
                        <button id="btntoDt" class="btn" type="reset" causesvalidation="false" title="Pick date">&#128197;</button>
                    </div>

                    <span class="qs-label">Stock Point From</span>
                    <div>
                        <asp:DropDownList ID="cboSPFrom" CssClass="txtbox" runat="server">
                        </asp:DropDownList>
                    </div>
                    <span class="qs-label">Stock Point To</span>
                    <div>
                        <asp:DropDownList ID="cboSPTo" CssClass="txtbox" runat="server">
                        </asp:DropDownList>
                    </div>

                    <span class="qs-label">Incharge</span>
                    <div class="qrg-cust">
                        <usrctrl:SearchList ID="usrctrlIncharge" runat="server" WebServiceName="SearchList"
                            WebFunctionName="fnExecutives_GenDlyReg" ValidateJsFn="fnInchargeVal();" ItemSelectedJsFn="fnInchargeSelected();"
                            DelayTime="250" ListHeight="150" MaxLength="50" UsrCtrlWidth="290"></usrctrl:SearchList>
                        <asp:HiddenField ID="hidIncharge" runat="server"></asp:HiddenField>
                        <asp:HiddenField ID="hidInchargeID" runat="server"></asp:HiddenField>
                    </div>
                    <span class="qs-label">Order By</span>
                    <div>
                        <asp:DropDownList ID="cboOrderBy" CssClass="txtbox" runat="server">
                            <asp:ListItem Value="0">VNo</asp:ListItem>
                            <asp:ListItem Value="1">Date</asp:ListItem>
                            <asp:ListItem Value="2">StockPoint</asp:ListItem>
                        </asp:DropDownList>
                    </div>

                    <span class="qs-label">Part Number</span>
                    <div class="qrg-cust">
                        <usrctrl:SearchList ID="usrctrlPartNumber" runat="server" maxlength="50" UsrCtrlWidth="290"
                            ListHeight="170" DelayTime="250" ItemSelectedJsFn="fnItemselectedPartNumber();"
                            WebServiceName="SearchList" WebFunctionName="GetItemData" UsrCtrlListWidth="290"
                            TabIndex="10" ValidateJsFn="fnPartNumberValidate();"></usrctrl:SearchList>
                        <asp:HiddenField ID="hidPartNumber" runat="server" />
                    </div>
                    <span class="qs-label">Item</span>
                    <div class="ssp-item">
                        <asp:TextBox ID="txtItem" Enabled="false" CssClass="txtbox" runat="server"></asp:TextBox>
                        <asp:HiddenField ID="hiditem" runat="server" />
                        <asp:HiddenField ID="hidItemId" runat="server" />
                    </div>

                    <span></span>
                    <div></div>
                    <span></span>
                    <div>
                        <asp:CheckBox ID="chkDetailed" runat="server" onClick="fnchkDetail();" Text="Detailed" CssClass="lbl_chk"></asp:CheckBox>
                    </div>
                </div>
                <div class="qrg-actions">
                    <asp:Button ID="btnSearch" runat="server" CssClass="btn" Text="Search" OnClientClick="return fnvalidate();"></asp:Button>
                    <asp:Button ID="btnClear" runat="server" CssClass="btn" Text="Clear"></asp:Button>
                </div>
            </div>
        </div>

        <!--Report-->
        <div class="qs-card qs-gap qrg-rptcard">
            <div class="qs-section-hd"><div class="qs-section-hd__dot"></div>Report</div>
            <div class="qs-card__body qrg-crystal">
                <CR:CrystalReportViewer ID="crvStockOutSP" runat="server" AutoDataBind="true"
                    EnableDrillDown="False" HasToggleGroupTreeButton="False" ToolPanelView="None" />
            </div>
        </div>
    </div>
    </div>
</asp:Content>
