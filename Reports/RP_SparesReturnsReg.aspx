<%@ Page Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false" CodeFile="RP_SparesReturnsReg.aspx.vb" Inherits="Reports_RP_SparesReturnsReg" title="Spares Returns Reg" %>
<%@ Register Assembly="CrystalDecisions.Web, Version=13.0.2000.0, Culture=neutral, PublicKeyToken=692fbea5521e1304"
    Namespace="CrystalDecisions.Web" TagPrefix="CR" %>
<%@ Register TagPrefix="usrctrl" TagName="SearchList" Src="~/Usr_Ctrl/UsrCtrl_SearchListVer2.ascx"  %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

<script language='javascript' src="../js/RP_Date_RequestHandler.js" type="text/javascript"></script>
<script language='javascript' src="../js/calendar.js" type="text/javascript"></script>
<script language='javascript' src="../js/calendar-en.js" type="text/javascript"></script>
<script language='javascript' src="../js/calendar-setup.js" type="text/javascript" ></script>
<script language='javascript' src="../js/calendar1.js" type="text/javascript" ></script>
<script language='javascript' src="../js/RP_DateCompare.js" type="text/javascript" ></script>
<script language='javascript' src="../js/ideavalidation.js" type="text/javascript" ></script>
<script language='javascript' src="../js/RP_SparesReturnReg.js" type="text/javascript" ></script>
<!-- Redesign: qsx header, Filter card, Report card shown only while a report is loaded.
         Original markup: .bak_predesign next to this page. All control IDs unchanged. -->
    <link rel="stylesheet" href="../css/quotation-page.css?v=1" />
    <link rel="stylesheet" href="../css/report-redesign.css?v=7" />
    <style type="text/css">
        /* report-redesign.css hides a filter card that has no PnlDateFilter panel; keep it visible.
           Search lists open over the Report card below. */
        .qtn-app .qsx-filtercard { display: block !important; position: relative; z-index: 20; overflow: visible !important; }
        .qtn-app .qsx-filtercard .qs-card__body { overflow: visible !important; }
        .qtn-app .qrg-cust select[id$="lstitems"] { width: 290px !important; box-sizing: border-box; background: #fff; }
        /* Item (tdlblItm / tdItem) is shown only with Detail ticked: the server and RP_SparesReturnReg.js
           set display none / table-cell on them; show them as normal grid cells when not hidden. */
        .qtn-app [id$="tdlblItm"]:not([style*="none"]), .qtn-app [id$="tdItem"]:not([style*="none"]) { display: block !important; }
        .qtn-app [id$="tdlblItm"][style*="none"], .qtn-app [id$="tdItem"][style*="none"] { visibility: hidden; display: block !important; }
        /* Crystal report: centred in its card, scrolls sideways if wider than the card. */
        .qtn-app .qrg-crystal { display: flex; flex-direction: column; align-items: safe center; overflow-x: auto; }
        /* Report card only while a report is shown (viewer child IDs start with "...crvSparesReturnsReg_"). */
        .qtn-app .qrg-rptcard:not(:has([id*="crvSparesReturnsReg_"])) { display: none; }
    </style>
    <div style="display: none;">
        <asp:HiddenField ID="hidCurrDt" runat="server" />
        <asp:HiddenField ID="hidDtFrom" runat="server" />
        <asp:HiddenField ID="hidDtTo" runat="server" />
        <asp:HiddenField ID="hidItem" runat="server"></asp:HiddenField>
    </div>

    <asp:ScriptManager ID="ScriptManager1" EnablePartialRendering="true" runat="server">
        <Services>
            <asp:ServiceReference Path="~/WebService/SearchList.asmx"></asp:ServiceReference>
        </Services>
    </asp:ScriptManager>
    <div id="qsxFitRoot">
    <div class="qsx-page qtn-app">
        <div class="qsx-header">
            <div class="qsx-header__left">
                <div class="qsx-header__icon">&#8617;</div>
                <div>
                    <div class="qs-title">Spares Returns Register</div>
                    <div class="qs-subtitle">Services / Reports</div>
                </div>
            </div>
        </div>

        <div class="qrg-err">
            <asp:Label runat="server" ID="lblErrMsg" CssClass="error_msg"></asp:Label>
        </div>

        <!--Filter-->
        <div class="qs-card qs-gap qsx-filtercard">
            <div class="qs-section-hd"><div class="qs-section-hd__dot"></div>Filter</div>
            <div class="qs-card__body">
                <div class="qrg-fgrid" style="--qrg-cols:2; --qrg-fw:290px;">                    <span class="qs-label">V.No From</span>
                    <div>
                        <asp:TextBox ID="txtVNOFrom" runat="server" CssClass="txtbox"></asp:TextBox>
                    </div>
                    <span class="qs-label">V.No To</span>
                    <div>
                        <asp:TextBox ID="txtVNOTo" runat="server" CssClass="txtbox"></asp:TextBox>
                    </div>

                    <span class="qs-label">Date From</span>
                    <div class="qrg-date">
                        <input type="text" id="txtDateFrom" runat="server" class="txtbox_date" />
                        <button id="btndtfrm" class="btn" type="reset" causesvalidation="false" title="Pick date">&#128197;</button>
                    </div>
                    <span class="qs-label">Date To</span>
                    <div class="qrg-date">
                        <input type="text" id="txtDateTo" runat="server" class="txtbox_date" />
                        <button id="btndtto" class="btn" type="reset" causesvalidation="false" title="Pick date">&#128197;</button>
                    </div>

                    <span class="qs-label">Job No From</span>
                    <div>
                        <asp:TextBox ID="txtJobNOFrom" runat="server" CssClass="txtbox"></asp:TextBox>
                    </div>
                    <span class="qs-label">Job No To</span>
                    <div>
                        <asp:TextBox ID="txtJobNOTo" runat="server" CssClass="txtbox"></asp:TextBox>
                    </div>

                    <span class="qs-label">Returned By</span>
                    <div>
                        <asp:DropDownList ID="cboReturnedBy" runat="server" CssClass="txtbox"></asp:DropDownList>
                    </div>
                    <span class="qs-label">Recd By</span>
                    <div>
                        <asp:DropDownList ID="cboRecdBy" runat="server" CssClass="txtbox"></asp:DropDownList>
                    </div>

                    <span class="qs-label">Stock Point</span>
                    <div>
                        <asp:DropDownList ID="cboStockPoint" runat="server" CssClass="txtbox"></asp:DropDownList>
                    </div>
                    <div class="qs-label" id="tdlblItm" runat="server">Item</div>
                    <div class="qrg-cust" id="tdItem" runat="server">
                        <usrctrl:SearchList ID="usrctrlItem" runat="server" WebServiceName="SearchList" WebFunctionName="UsrctrlItemName" ItemSelectedJsFn="fnItemSelected();" DelayTime="250" ListHeight="75" MaxLength="50" UsrCtrlWidth="290"></usrctrl:SearchList>
                    </div>

                    <span class="qs-label">Order By</span>
                    <div>
                        <asp:DropDownList ID="cboOrderBy" runat="server" CssClass="txtbox">
                            <asp:ListItem Value="0">VNo</asp:ListItem>
                            <asp:ListItem Value="1">Date</asp:ListItem>
                        </asp:DropDownList>
                    </div>
                    <span class="qs-label"></span>
                    <div>
                        <asp:CheckBox ID="chkDetail" runat="server" onClick="fnchkDetail();" CssClass="lbl_chk" Text="Detail"></asp:CheckBox>
                    </div>
                </div>
                <div class="qrg-actions">
                    <asp:Button runat="server" ID="btnSearch" CssClass="btn" Text="Search"></asp:Button>
                    <asp:Button runat="server" ID="btnClear" CssClass="btn" Text="Clear"></asp:Button>
                </div>
            </div>
        </div>

        <!--Report-->
        <div class="qs-card qs-gap qrg-rptcard">
            <div class="qs-section-hd"><div class="qs-section-hd__dot"></div>Report</div>
            <div class="qs-card__body qrg-crystal">
                <CR:CrystalReportViewer ID="crvSparesReturnsReg" runat="server" AutoDataBind="true" HasSearchButton="False" HasToggleGroupTreeButton="False" EnableDrillDown="False" ToolPanelView="None" />
            </div>
        </div>
    </div>
    </div>
</asp:Content>