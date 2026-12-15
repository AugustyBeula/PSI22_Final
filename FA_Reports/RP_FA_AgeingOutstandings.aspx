<%@ Page Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false"
    CodeFile="RP_FA_AgeingOutstandings.aspx.vb" Inherits="RP_FA_AgeingOutstandings"
    Title="FA - Ageing Outstandings" %>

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
    <script language='javascript' src="../js/FARepAgeingOutstandings.js" type="text/javascript"></script>

    <!-- Redesign: same look as Reports/RP_SalesOrderReg.aspx (qsx header, Filter card,
         Report card shown only while a report is loaded). Fields keep the old order.
         Original markup: RP_FA_AgeingOutstandings.aspx.bak_predesign. All control IDs unchanged. -->
    <link rel="stylesheet" href="../css/quotation-page.css?v=1" />
    <link rel="stylesheet" href="../css/report-redesign.css?v=7" />
    <style type="text/css">
        /* report-redesign.css hides a filter card that has no PnlDateFilter panel; keep it visible.
           The Customer Group suggestion list opens over the Report card below. */
        .qtn-app .qsx-filtercard { display: block !important; position: relative; z-index: 20; overflow: visible !important; }
        .qtn-app .qsx-filtercard .qs-card__body { overflow: visible !important; }
        /* One grid, fixed columns: As on Date | Branch, Outstandings | Show?, then the wide fields
           (Ledger Group, Ledger, Customer Group, Age Definition) spanning both columns.
           The pnlLedgerGroup UpdatePanel div uses display:contents so its fields join the grid. */
        .qtn-app .age-grid.qrg-fgrid { grid-template-columns: max-content 170px 70px 200px; }
        /* Labels inside the UpdatePanel are not direct children of the grid, so the shared
           right-align rule misses them; apply it to every label in the grid. */
        .qtn-app .age-grid .qs-label { padding-left: 0; text-align: right; white-space: nowrap; }
        .qtn-app .age-grid div[id$="pnlLedgerGroup"] { display: contents; }
        .qtn-app .age-wide { grid-column: span 3; min-width: 0; }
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
                <div class="qsx-header__icon">&#9203;</div>
                <div>
                    <div class="qs-title">FA - Ageing Outstandings</div>
                    <div class="qs-subtitle">Finance / Reports</div>
                </div>
            </div>
        </div>

    <table border="0" cellpadding="0" cellspacing="0" width="100%" align="center" class="bor_table qsx-maintable">
        <tr style="display: none;">
            <td>
                <asp:HiddenField ID="hidFinStartDate" runat="server" />
                <asp:HiddenField ID="hidFinEndDate" runat="server" />
                <asp:HiddenField ID="hidLedger" runat="server" />
                <asp:HiddenField ID="hidLedgerID" runat="server" />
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
                        <div class="qrg-fgrid age-grid">
                            <span class="qs-label">As on Date</span>
                            <div class="qrg-date">
                                <input id="txtDate" runat="server" class="txtbox_date" enabled="false" maxlength="50"
                                    borderwidth="1px" type="text" readonly="readOnly" tabindex="1" />
                                <button id="btndate" type="reset" causesvalidation="false" class="btn" tabindex="2" title="Pick date">&#128197;</button>
                            </div>
                            <span class="qs-label">Branch</span>
                            <div>
                                <asp:DropDownList ID="cboBranch" runat="server" CssClass="txtbox" TabIndex="3">
                                    <asp:ListItem Text="All" Value="-1"></asp:ListItem>
                                </asp:DropDownList>
                            </div>

                            <span class="qs-label">Outstandings</span>
                            <div>
                                <asp:DropDownList ID="cboOutstandings" runat="server" CssClass="txtbox" TabIndex="4">
                                    <asp:ListItem Text="Receivable" Value="1"></asp:ListItem>
                                    <asp:ListItem Text="Payable" Value="2"></asp:ListItem>
                                </asp:DropDownList>
                            </div>
                            <span class="qs-label">Show?</span>
                            <div>
                                <asp:DropDownList ID="cboShow" runat="server" CssClass="txtbox" TabIndex="5" AutoPostBack="True">
                                    <asp:ListItem Text="All" Value="-1"></asp:ListItem>
                                    <asp:ListItem Text="Receivable Parties" Value="4"></asp:ListItem>
                                    <asp:ListItem Text="Payable Parties" Value="3"></asp:ListItem>
                                </asp:DropDownList>
                            </div>

                            <asp:UpdatePanel ID="pnlLedgerGroup" runat="Server" UpdateMode="Conditional">
                                <ContentTemplate>
                                    <span class="qs-label">Ledger Group</span>
                                    <div class="age-wide">
                                        <asp:DropDownList ID="cboLedgerGroup" TabIndex="6" runat="server" CssClass="txtbox" onchange="cboLedgerGroup_Click();">
                                            <asp:ListItem Text="All" Value="-1"></asp:ListItem>
                                        </asp:DropDownList>
                                    </div>

                                    <span class="qs-label">Ledger</span>
                                    <div class="age-wide">
                                        <asp:TextBox ID="txtLedgerName" runat="Server" CssClass="txtbox" MaxLength="50"></asp:TextBox>
                                    </div>

                                    <span class="qs-label">Customer Group</span>
                                    <div class="age-wide qrg-cust">
                                        <usrctrl:SearchList ID="usrctrlCustomerGroup" runat="server" DelayTime="250" ItemSelectedJsFn="fnCusGroupLedgerSelected();"
                                            ListHeight="170" MaxLength="50" TabIndex="7" TextOnChangeJSFn="fnCusGroupLedgerChanged();"
                                            UsrCtrlListWidth="400" UsrCtrlWidth="460" ValidateJsFn="fnValidateLedger();"
                                            WebFunctionName="GetGroupBasedLedgerList" WebServiceName="FARepSearchList" />
                                    </div>

                                    <span class="qs-label">Age Definition</span>
                                    <div class="age-wide">
                                        <asp:DropDownList ID="cboAgedefinition" runat="server" CssClass="txtbox" TabIndex="9">
                                            <asp:ListItem Text="All" Value="-1"></asp:ListItem>
                                        </asp:DropDownList>
                                    </div>
                                </ContentTemplate>
                                <Triggers>
                                    <asp:AsyncPostBackTrigger ControlID="cboShow" EventName="SelectedIndexChanged"></asp:AsyncPostBackTrigger>
                                </Triggers>
                            </asp:UpdatePanel>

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
                            <asp:Button ID="btnSearch" OnClientClick="return fnValidate();" runat="server" Text="Search" CssClass="btn" TabIndex="9" />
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
                            HyperlinkTarget="_blank" EnableToolTips="True" ToolPanelView="None" />
                    </div>
                </div>
            </td>
        </tr>
        <!--End Report-->
    </table>
    </div>
    </div>
</asp:Content>
