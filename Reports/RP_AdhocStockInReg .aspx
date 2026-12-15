
<%@ Page Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false"
    CodeFile="RP_AdhocStockInReg .aspx.vb" Inherits="Reports_AdhocStockInReg_" Title="Ad-hoc StockIn Register" %>

<%@ Register Assembly="CrystalDecisions.Web, Version=13.0.2000.0, Culture=neutral, PublicKeyToken=692fbea5521e1304"
    Namespace="CrystalDecisions.Web" TagPrefix="CR" %>
<%@ Register TagPrefix="usrctrl" TagName="SearchList" Src="~/Usr_Ctrl/UsrCtrl_SearchListVer2.ascx" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script language='javascript' src="../js/RP_Date_RequestHandler.js" type="text/javascript"></script>
    <script language='javascript' src="../js/calendar.js" type="text/javascript"></script>
    <script language='javascript' src="../js/calendar-en.js" type="text/javascript"></script>
    <script language='javascript' src="../js/calendar-setup.js" type="text/javascript"></script>
    <script language='javascript' src="../js/calendar1.js" type="text/javascript"></script>
    <script language='javascript' src="../js/RP_AdhocStock.js?v=1.3" type="text/javascript"></script>
    <script language='javascript' src="../js/ideavalidation.js" type="text/javascript"></script>

    <!-- Redesign: same look as Reports/RP_GeneralInwardReg.aspx (qsx header, Filter card,
         Report card shown only while a report is loaded).
         Original markup: "RP_AdhocStockInReg .aspx.bak_predesign". All control IDs unchanged. -->
    <link rel="stylesheet" href="../css/quotation-page.css?v=1" />
    <link rel="stylesheet" href="../css/report-redesign.css?v=7" />
    <style type="text/css">
        /* report-redesign.css hides a filter card that has no PnlDateFilter panel; keep it visible.
           Search lists open over the Report card below. */
        .qtn-app .qsx-filtercard { display: block !important; position: relative; z-index: 20; overflow: visible !important; }
        .qtn-app .qsx-filtercard .qs-card__body { overflow: visible !important; }
        .qtn-app .qrg-cust select[id$="lstitems"] { width: 290px !important; box-sizing: border-box; background: #fff; }
        /* Name: the page script shows either the plain text box (Others) or the search list. */
        .qtn-app .adh-name input.txtbox, .qtn-app .adh-item input.txtbox { width: 100% !important; height: 26px; box-sizing: border-box; }
        /* Ad-hoc stock out No (shown by the script only for Type = Return Receipt): under Type. */
        .qtn-app .adh-stkno table { width: auto !important; }
        .qtn-app .adh-stkno td.lbl { width: auto !important; padding: 0 8px 0 0 !important; white-space: nowrap; }
        .qtn-app .adh-stkno input.txtbox { width: 140px !important; height: 26px; box-sizing: border-box; }
        /* Crystal report: centred in its card, scrolls sideways if wider than the card. */
        .qtn-app .qrg-crystal { display: flex; flex-direction: column; align-items: safe center; overflow-x: auto; }
        /* Report card only while a report is shown: once loaded, the viewer renders child
           elements whose IDs start with "...crvAdhocStockInReg_" (toolbar, pages). */
        .qtn-app .qrg-rptcard:not(:has([id*="crvAdhocStockInReg_"])) { display: none; }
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
                <div class="qsx-header__icon">&#128229;</div>
                <div>
                    <div class="qs-title">Ad-hoc StockIn Reports</div>
                    <div class="qs-subtitle">Stock / Reports</div>
                </div>
            </div>
        </div>

        <div style="display: none;">
            <asp:HiddenField ID="hidCurrDt" runat="server" />
            <asp:HiddenField ID="hidName" runat="server"></asp:HiddenField>
            <asp:HiddenField ID="hidIncharge" runat="server"></asp:HiddenField>
        </div>

        <div class="qrg-err">
            <asp:Label ID="lblErrMsg" runat="server" CssClass="error_msg"></asp:Label>
        </div>

        <!--Filter-->
        <div class="qs-card qs-gap qsx-filtercard">
            <div class="qs-section-hd"><div class="qs-section-hd__dot"></div>Filter</div>
            <div class="qs-card__body">
                <div class="qrg-fgrid" style="--qrg-cols:2; --qrg-fw:290px;">
                    <span class="qs-label">Inw Date From</span>
                    <div class="qrg-date">
                        <input id="txtDateFrom" runat="server" class="txtbox_date" enabled="false" width="81px"
                            maxlength="50" borderwidth="1px" type="text" readonly="readOnly" tabindex="1" />
                        <button id="btndtfrm" type="reset" causesvalidation="false" class="btn" tabindex="2" title="Pick date">&#128197;</button>
                    </div>
                    <span class="qs-label">Inw Date To</span>
                    <div class="qrg-date">
                        <input id="txtDateTo" runat="server" borderwidth="1px" maxlength="50" width="81px"
                            enabled="false" class="txtbox_date" type="text" readonly="readOnly" tabindex="3" />
                        <button id="btnreqdt" type="reset" causesvalidation="false" class="btn" tabindex="4" title="Pick date">&#128197;</button>
                    </div>

                    <span class="qs-label">Inw No From</span>
                    <div>
                        <asp:TextBox runat="server" ID="txtInwNoFrom" CssClass="txtbox" MaxLength="50" TabIndex="5" onkeypress="return PrecessKeyDecimal(this,event)"></asp:TextBox>
                    </div>
                    <span class="qs-label">Inw No To</span>
                    <div>
                        <asp:TextBox runat="server" ID="txtInwNoTo" CssClass="txtbox" MaxLength="50" TabIndex="6" onkeypress="return PrecessKeyDecimal(this,event)"></asp:TextBox>
                    </div>

                    <span class="qs-label">Received From</span>
                    <div>
                        <asp:DropDownList ID="cboReceivedFrom" runat="server" onChange="fnReceivedFrom();" TabIndex="7"
                            CssClass="txtbox">
                            <asp:ListItem Value="1">Supplier</asp:ListItem>
                            <asp:ListItem Value="2">Customer</asp:ListItem>
                            <asp:ListItem Value="3">Executive</asp:ListItem>
                            <asp:ListItem Value="4">Others</asp:ListItem>
                        </asp:DropDownList>
                    </div>
                    <span class="qs-label">Name</span>
                    <div class="qrg-cust adh-name">
                        <asp:TextBox ID="txtName" runat="server" CssClass="txtbox" TabIndex="8"></asp:TextBox>
                        <usrctrl:SearchList ID="usrctrlName" runat="server" WebServiceName="SearchList" WebFunctionName="GetSupCusExeData"
                            ValidateJsFn="fnReceivedFromVal();" ItemSelectedJsFn="fnSupplierselected();" TabIndex="9"
                            DelayTime="250" ListHeight="75" MaxLength="50" UsrCtrlWidth="290"></usrctrl:SearchList>
                    </div>

                    <span class="qs-label">StockPoint</span>
                    <div>
                        <asp:DropDownList ID="cboStockPoint" runat="server" CssClass="txtbox" TabIndex="10">
                        </asp:DropDownList>
                    </div>
                    <span class="qs-label">Type</span>
                    <div>
                        <asp:DropDownList ID="cbotype" runat="server" CssClass="txtbox" onChange="fnstkoutNo();" TabIndex="11">
                            <asp:ListItem Value="0">Select</asp:ListItem>
                            <asp:ListItem Value="1">Return Receipt</asp:ListItem>
                            <asp:ListItem Value="2">Returnable</asp:ListItem>
                            <asp:ListItem Value="3">Non Returnable</asp:ListItem>
                        </asp:DropDownList>
                    </div>

                    <span></span>
                    <div></div>
                    <span></span>
                    <div class="adh-stkno">
                        <asp:UpdatePanel ID="upnladhocstkoutNo" runat="server" UpdateMode="Conditional">
                            <ContentTemplate>
                                <asp:Panel ID="pnladhocstkoutNo" runat="server">
                                    <table id="Table1" runat="server" cellpadding="0" cellspacing="0" border="0">
                                        <tr>
                                            <td class="lbl">
                                                <asp:Label ID="lbladhocstkoutno" runat="server" Text="Ad-hoc stock out No"></asp:Label>
                                            </td>
                                            <td align="left">
                                                <asp:TextBox runat="server" ID="txtadhocstkoutno" CssClass="txtbox" TabIndex="12" onkeypress="return PrecessKeyDecimal(this,event)"
                                                    MaxLength="50"></asp:TextBox>
                                            </td>
                                        </tr>
                                    </table>
                                </asp:Panel>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </div>

                    <span class="qs-label">Part Number</span>
                    <div class="qrg-cust">
                        <usrctrl:SearchList ID="usrctrlPartNumber" runat="server" maxlength="50" UsrCtrlWidth="290"
                            ListHeight="170" DelayTime="250" ItemSelectedJsFn="fnItemselectedPartNumber();"
                            WebServiceName="SearchList" WebFunctionName="GetItemData" UsrCtrlListWidth="290"
                            TabIndex="13" ValidateJsFn="fnPartNumberValidate();"></usrctrl:SearchList>
                        <asp:HiddenField ID="hidPartNumber" runat="server" />
                    </div>
                    <span class="qs-label">Item</span>
                    <div class="adh-item">
                        <asp:TextBox ID="txtItem" Enabled="false" CssClass="txtbox" runat="server" TabIndex="14"></asp:TextBox>
                        <asp:HiddenField ID="hiditem" runat="server" />
                        <asp:HiddenField ID="hidItemId" runat="server" />
                    </div>

                    <span class="qs-label">Incharge</span>
                    <div class="qrg-cust">
                        <usrctrl:SearchList ID="usrctrlIncharge" runat="server" WebServiceName="SearchList" TabIndex="15"
                            WebFunctionName="fnExecutives_GenDlyReg" ValidateJsFn="fnInchargeVal();" ItemSelectedJsFn="fnInchargeSelected();"
                            DelayTime="250" ListHeight="150" MaxLength="50" UsrCtrlWidth="290"></usrctrl:SearchList>
                    </div>
                    <span></span>
                    <div>
                        <asp:CheckBox ID="chkReportType" runat="server" onClick="fnAdHocchkDetail(1);" CssClass="lbl_chk"
                            Text="Detailed" TabIndex="16" />
                    </div>
                </div>
                <div class="qrg-actions">
                    <asp:Button ID="btnSearch" CssClass="btn" runat="server" Text="Search" TabIndex="17"></asp:Button>
                    <asp:Button runat="server" CssClass="btn" ID="btnClear" Text="Clear" UseSubmitBehavior="False" TabIndex="18"></asp:Button>
                </div>
            </div>
        </div>

        <!--Report-->
        <div class="qs-card qs-gap qrg-rptcard">
            <div class="qs-section-hd"><div class="qs-section-hd__dot"></div>Report</div>
            <div class="qs-card__body qrg-crystal">
                <CR:CrystalReportViewer ID="crvAdhocStockInReg" runat="server" AutoDataBind="true"
                    CssFilename="../css/stylz_rept.css" HasSearchButton="False"
                    HasToggleGroupTreeButton="False" ToolPanelView="None" />
            </div>
        </div>
    </div>
    </div>
</asp:Content>
