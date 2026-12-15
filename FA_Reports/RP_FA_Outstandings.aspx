<%@ Page Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false"
    CodeFile="RP_FA_Outstandings.aspx.vb" Inherits="FA_Reports_RP_FA_Outstandings"
    Title="FA - Outstandings" %>

<%@ Register Assembly="CrystalDecisions.Web, Version=13.0.2000.0, Culture=neutral, PublicKeyToken=692fbea5521e1304"
    Namespace="CrystalDecisions.Web" TagPrefix="CR" %>
<%@ Register TagPrefix="usrctrl" TagName="SearchList" Src="~/Usr_Ctrl/UsrCtrl_SearchListVer2.ascx" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <script language='javascript' src="../js/RP_Date_RequestHandler.js" type="text/javascript"></script>
    <script language='javascript' src="../js/calendar.js" type="text/javascript"></script>
    <script language='javascript' src="../js/calendar-en.js" type="text/javascript"></script>
    <script language='javascript' src="../js/calendar-setup.js" type="text/javascript"></script>
    <script language='javascript' src="../js/calendar1.js" type="text/javascript"></script>
    <script language='javascript' src="../js/ideavalidation.js" type="text/javascript"></script>
    <script language='javascript' src="../js/OutstandingcustomerGroup.js" type="text/javascript"></script>

    <!-- Redesign: same look as Reports/RP_SalesOrderReg.aspx (qsx header, Filter card,
         Report card shown only while a report is loaded). Fields keep the old row order.
         Original markup: RP_FA_Outstandings.aspx.bak_predesign. All control IDs unchanged. -->
    <link rel="stylesheet" href="../css/quotation-page.css?v=1" />
    <link rel="stylesheet" href="../css/report-redesign.css?v=7" />
    <style type="text/css">
        /* report-redesign.css hides a filter card that has no PnlDateFilter panel; keep it visible.
           The Customer Group suggestion list opens over the Report card below. */
        .qtn-app .qsx-filtercard { display: block !important; position: relative; z-index: 20; overflow: visible !important; }
        .qtn-app .qsx-filtercard .qs-card__body { overflow: visible !important; }
        /* Fixed column widths. Ledger Group and Ledger span into the Outstandings columns, as on the
           old page; with an auto-sized label column, those wide fields stretched the Outstandings
           label column and pushed Outstandings far from As on Date. A fixed 100px label column
           keeps Outstandings right next to the As on Date calendar button. */
        /* 140 + 10 + 100 + 10 + 180 = 440: the Outstandings drop-down ends where Ledger Group /
           Ledger end. The As on Date column is 140px (date box + calendar button). */
        .qtn-app .ost-grid.qrg-fgrid { grid-template-columns: max-content 140px 100px 180px max-content 210px; }
        .qtn-app .ost-grid > .ost-lbl { padding-left: 0; }
        .qtn-app .ost-wide { grid-column: span 3; justify-self: start; min-width: 0; width: 100%; overflow: hidden; }
        .qtn-app .ost-wide select.txtbox,
        .qtn-app .ost-wide input.txtbox { width: 440px !important; max-width: 100%; }
        /* Crystal report: centred in its card, scrolls sideways if wider than the card. */
        .qtn-app .qrg-crystal { display: flex; flex-direction: column; align-items: safe center; overflow-x: auto; }
        /* Report card only while a report is shown: once loaded, the viewer renders child
           elements whose IDs start with "...crvOutstandings_" (toolbar, pages). */
        .qtn-app .qrg-rptcard:not(:has([id*="crvOutstandings_"])) { display: none; }
    </style>

    <asp:ScriptManager ID="ScriptManager1" EnablePartialRendering="true" runat="server">
        <Services>
            <asp:ServiceReference Path="~/webservice/FARepSearchList.asmx"></asp:ServiceReference>
        </Services>
    </asp:ScriptManager>

    <div id="qsxFitRoot">
    <div class="qsx-page qtn-app">
        <div class="qsx-header">
            <div class="qsx-header__left">
                <div class="qsx-header__icon">&#9878;</div>
                <div>
                    <div class="qs-title">Outstandings</div>
                    <div class="qs-subtitle">Finance / Reports</div>
                </div>
            </div>
        </div>

    <table border="0" cellpadding="0" cellspacing="0" width="100%" align="center" class="bor_table qsx-maintable">
        <tr style="display: none;">
            <td>
                <asp:HiddenField ID="hidFinStartDate" runat="server" />
                <asp:HiddenField ID="hidFinEndDate" runat="server" />
                <asp:HiddenField ID="hidCusGroupLedger" runat="server" />
                <asp:HiddenField ID="hidCusGroupLedgerID" runat="server" />
            </td>
        </tr>
        <!--Filter-->
        <tr>
            <td>
                <div class="qrg-err">
                    <asp:Label ID="lblerrmsg" runat="server" CssClass="error_msg"></asp:Label>
                </div>
                <div class="qs-card qs-gap qsx-filtercard">
                    <div class="qs-section-hd"><div class="qs-section-hd__dot"></div>Filter</div>
                    <div class="qs-card__body">
                        <div class="qrg-fgrid ost-grid" style="--qrg-cols:3; --qrg-fw:210px;">
                            <span class="qs-label">As on Date</span>
                            <div class="qrg-date">
                                <input id="txtDateFrom" runat="server" class="txtbox_date" enabled="false" maxlength="50"
                                    borderwidth="1px" type="text" readonly="readOnly" tabindex="1" />
                                <button id="btndtfrm" type="reset" causesvalidation="false" class="btn" tabindex="2" title="Pick date">&#128197;</button>
                            </div>
                            <span class="qs-label ost-lbl">Outstandings</span>
                            <div>
                                <asp:DropDownList ID="cboOutstandings" runat="server" CssClass="txtbox" TabIndex="3">
                                    <asp:ListItem Text="Receivable" Value=">"></asp:ListItem>
                                    <asp:ListItem Text="Payable" Value="<"></asp:ListItem>
                                </asp:DropDownList>
                            </div>
                            <span class="qs-label">Branch</span>
                            <div>
                                <asp:DropDownList ID="cboBranch" runat="server" CssClass="txtbox" TabIndex="4">
                                    <asp:ListItem Text="All" Value="-1"></asp:ListItem>
                                </asp:DropDownList>
                            </div>

                            <span class="qs-label">Ledger Group</span>
                            <div class="ost-wide">
                                <asp:UpdatePanel ID="pnlLedgerGroup" runat="Server" UpdateMode="Conditional">
                                    <ContentTemplate>
                                        <asp:DropDownList ID="cboLedgerGroup" TabIndex="5" runat="server" CssClass="txtbox">
                                            <asp:ListItem Text="All" Value="-1"></asp:ListItem>
                                        </asp:DropDownList>
                                    </ContentTemplate>
                                    <Triggers>
                                        <asp:AsyncPostBackTrigger ControlID="cboShow" EventName="SelectedIndexChanged"></asp:AsyncPostBackTrigger>
                                    </Triggers>
                                </asp:UpdatePanel>
                            </div>
                            <span class="qs-label">Show ?</span>
                            <div>
                                <asp:DropDownList ID="cboShow" runat="server" CssClass="txtbox" TabIndex="6" AutoPostBack="True">
                                    <asp:ListItem Text="All" Value="-1"></asp:ListItem>
                                    <asp:ListItem Text="Receivable Parties" Value="4"></asp:ListItem>
                                    <asp:ListItem Text="Payable Parties" Value="3"></asp:ListItem>
                                </asp:DropDownList>
                            </div>

                            <span class="qs-label">Ledger</span>
                            <div class="ost-wide">
                                <asp:UpdatePanel ID="pnlLedger" runat="Server" UpdateMode="Conditional">
                                    <ContentTemplate>
                                        <asp:TextBox ID="txtLedger" runat="Server" CssClass="txtbox" TabIndex="7"></asp:TextBox>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </div>
                            <span class="qs-label">Customer Group</span>
                            <div class="qrg-cust">
                                <usrctrl:SearchList ID="usrctrlCustomer" TabIndex="8" runat="server" MaxLength="50"
                                    UsrCtrlWidth="210" ListHeight="170" DelayTime="250" ItemSelectedJsFn="fnCusGroupLedgerSelected();"
                                    WebServiceName="FARepSearchList" WebFunctionName="GetGroupBasedLedgerList" ValidateJsFn="fnValidateCusGroupLedger();"
                                    TextOnChangeJSFn="fnCusGroupLedgerChanged();" UsrCtrlListWidth="276"></usrctrl:SearchList>
                            </div>

                            <span class="qs-label">Order By</span>
                            <div>
                                <asp:DropDownList ID="cboOrderBy" runat="server" CssClass="txtbox" TabIndex="8">
                                    <asp:ListItem Text="Name" Value="1"></asp:ListItem>
                                    <asp:ListItem Text="Amount ASC" Value="2"></asp:ListItem>
                                    <asp:ListItem Text="Amount DESC" Value="3"></asp:ListItem>
                                </asp:DropDownList>
                            </div>
                        </div>
                        <div class="qrg-actions">
                            <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="btn" TabIndex="9" />
                            <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="btn" TabIndex="10" />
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
                        <CR:CrystalReportViewer ID="crvOutstandings" runat="server" AutoDataBind="true"
                            HasGotoPageButton="True" HasSearchButton="False" HasToggleGroupTreeButton="False"
                            HyperlinkTarget="_blank" ToolPanelView="None" />
                    </div>
                </div>
            </td>
        </tr>
        <!--End Report-->
    </table>
    </div>
    </div>
</asp:Content>
