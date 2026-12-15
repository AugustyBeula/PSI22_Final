<%@ Page Language="VB" AutoEventWireup="false" MasterPageFile="~/General/Transaction.master"  CodeFile="RP_FA_TrialBalance.aspx.vb" Inherits="RP_FA_TrialBalance" Title="Trial Balance" %>
<%@ Register Assembly="CrystalDecisions.Web, Version=13.0.2000.0, Culture=neutral, PublicKeyToken=692fbea5521e1304" Namespace="CrystalDecisions.Web" TagPrefix="CR" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <script language='javascript' src="../js/RP_Date_RequestHandler.js" type="text/javascript"></script>
    <script language='javascript' src="../js/calendar.js" type="text/javascript"></script>
    <script language='javascript' src="../js/calendar-en.js" type="text/javascript"></script>
    <script language='javascript' src="../js/calendar-setup.js" type="text/javascript"></script>
    <script language='javascript' src="../js/calendar1.js" type="text/javascript"></script>
    <script language='javascript' src="../js/ideavalidation.js" type="text/javascript"></script>
    <script language='javascript' src="../js/RepFATrialBalance.js" type="text/javascript"></script>

    <!-- Redesign: same look as Reports/RP_SalesOrderReg.aspx (qsx header, Filter card,
         Report card shown only while a report is loaded). The option checkboxes sit in one
         bordered strip, as on the old page.
         Original markup: RP_FA_TrialBalance.aspx.bak_predesign. All control IDs unchanged. -->
    <link rel="stylesheet" href="../css/quotation-page.css?v=1" />
    <link rel="stylesheet" href="../css/report-redesign.css?v=7" />
    <style type="text/css">
        /* report-redesign.css hides a filter card that has no PnlDateFilter panel; keep it visible. */
        .qtn-app .qsx-filtercard { display: block !important; }
        /* Option checkboxes: one bordered strip with dividers between the options. */
        .qtn-app .fa-opts { display: flex; justify-content: center; margin-top: 12px; }
        .qtn-app .fa-opts__box { display: inline-flex; align-items: center; border: 1px solid #c9d7e5; border-radius: 8px; background: #f7fafd; }
        .qtn-app .fa-opts__box > * { padding: 6px 14px; }
        .qtn-app .fa-opts__box > * + * { border-left: 1px solid #c9d7e5; }
        .qtn-app .fa-opts .lbl_chk { display: inline-flex; align-items: center; white-space: nowrap; }
        .qtn-app .fa-opts .lbl_chk input { margin: 0 .4em 0 0; }
        /* Crystal report: centred in its card, scrolls sideways if wider than the card. */
        .qtn-app .qrg-crystal { display: flex; flex-direction: column; align-items: safe center; overflow-x: auto; }
        /* Report card only while a report is shown: once loaded, the viewer renders child
           elements whose IDs start with "...crvBalanceSheet_" (toolbar, pages). */
        .qtn-app .qrg-rptcard:not(:has([id*="crvBalanceSheet_"])) { display: none; }
    </style>

    <asp:ScriptManager ID="ScriptManager1" EnablePartialRendering="true" runat="server">
    </asp:ScriptManager>

    <div id="qsxFitRoot">
    <div class="qsx-page qtn-app">
        <div class="qsx-header">
            <div class="qsx-header__left">
                <div class="qsx-header__icon">&#9878;</div>
                <div>
                    <div class="qs-title">Trial Balance</div>
                    <div class="qs-subtitle">Finance / Reports</div>
                </div>
            </div>
        </div>

    <table border="0" cellpadding="0" cellspacing="0" width="100%" align="center" class="bor_table qsx-maintable">
        <tr style="display: none;">
            <td>
                <asp:HiddenField ID="hidFinStartDate" runat="server" />
                <asp:HiddenField ID="hidFinEndDate" runat="server" />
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
                        <div class="qrg-fgrid" style="--qrg-cols:2; --qrg-fw:240px;">
                            <span class="qs-label">As on Date</span>
                            <div class="qrg-date">
                                <input id="txtDate" runat="server" class="txtbox_date" enabled="false" maxlength="50"
                                    borderwidth="1px" type="text" readonly="readOnly" tabindex="1" />
                                <button id="btndtfrm" type="reset" causesvalidation="false" class="btn" tabindex="2" title="Pick date">&#128197;</button>
                            </div>
                            <span class="qs-label">Branch</span>
                            <div>
                                <asp:DropDownList ID="cboBranch" runat="server" CssClass="txtbox" TabIndex="3">
                                    <asp:ListItem Text="All" Value="-1"></asp:ListItem>
                                </asp:DropDownList>
                            </div>
                        </div>
                        <div class="fa-opts">
                            <div class="fa-opts__box">
                                <asp:CheckBox ID="chkHideZeroValues" runat="server" Text="Hide Zero Values" TabIndex="4" CssClass="lbl_chk" />
                                <asp:CheckBox ID="chkRepOpBalance" runat="server" Text="Report Opening Balance" TabIndex="5" CssClass="lbl_chk" />
                                <asp:CheckBox ID="chkDetailed" runat="server" Text="Detailed" CssClass="lbl_chk" TabIndex="6" />
                                <asp:CheckBox ID="chkBranchWise" runat="server" Text="Branch Wise" onclick="fnChkBranchwiseChanged();" CssClass="lbl_chk" TabIndex="7" />
                            </div>
                        </div>
                        <div class="qrg-actions">
                            <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="btn" TabIndex="7" />
                            <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="btn" TabIndex="8" />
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
                        <CR:CrystalReportViewer ID="crvBalanceSheet" runat="server" AutoDataBind="true" HasGotoPageButton="True"
                            HasSearchButton="False" HasToggleGroupTreeButton="False" HyperlinkTarget="_blank" ToolPanelView="None" />
                    </div>
                </div>
            </td>
        </tr>
        <!--End Report-->
    </table>
    </div>
    </div>
</asp:Content>
