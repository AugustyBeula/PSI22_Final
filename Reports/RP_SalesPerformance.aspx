<%@ Page Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false" CodeFile="RP_SalesPerformance.aspx.vb" Inherits="Reports_RP_SalesPerformance" Title="Sales Performance Report" %>

<%@ Register Assembly="CrystalDecisions.Web, Version=13.0.2000.0, Culture=neutral, PublicKeyToken=692fbea5521e1304" Namespace="CrystalDecisions.Web" TagPrefix="CR" %>
<%@ Register TagPrefix="usrctrl" TagName="Property" Src="~/Usr_Ctrl/UsrCtrk_ItemSearchQuery_Stock_SalesPerformance.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="SearchList" Src="~/Usr_Ctrl/UsrCtrl_SearchListVer2.ascx" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script language='javascript' src="../js/RP_Date_RequestHandler.js" type="text/javascript"></script>
    <script language='javascript' src="../js/calendar.js" type="text/javascript"></script>
    <script language='javascript' src="../js/calendar-en.js" type="text/javascript"></script>
    <script language='javascript' src="../js/calendar-setup.js" type="text/javascript"></script>
    <script language='javascript' src="../js/calendar1.js" type="text/javascript"></script>
    <script language='javascript' src="../js/ideavalidation.js" type="text/javascript"></script>
    <script language='javascript' src="../js/RP_SalesPerformance.js" type="text/javascript"></script>
    <script language='javascript' src="../js/RP_DateCompare.js" type="text/javascript"></script>

    <!-- Redesign: same look as Reports/RP_SalesOrderReg.aspx (qsx header, Filter card,
         Report card shown only while a report is loaded).
         Original markup: RP_SalesPerformance.aspx.bak_predesign. All control IDs unchanged. -->
    <link rel="stylesheet" href="../css/quotation-page.css?v=1" />
    <link rel="stylesheet" href="../css/report-redesign.css?v=7" />
    <style type="text/css">
        /* report-redesign.css hides a filter card that has no PnlDateFilter panel; keep it visible.
           Executive / Customer / property suggestion lists open over the Report card below. */
        .qtn-app .qsx-filtercard { display: block !important; position: relative; z-index: 20; overflow: visible !important; }
        .qtn-app .qsx-filtercard .qs-card__body { overflow: visible !important; }

        /* Two filter columns side by side, in the old order. Each column is a 4-track grid
           (label, field, label, field); Executive / Branch / Customer span the last three tracks.
           Both columns use the same row height and gap, so their rows line up. */
        .qtn-app .spf-cols { display: flex; justify-content: center; align-items: flex-start; gap: 40px; flex-wrap: wrap; }
        .qtn-app .spf-sub.qrg-fgrid { grid-template-columns: max-content 150px max-content 150px; justify-content: start; }
        .qtn-app .spf-sub > .qs-label { padding-left: 0; }
        .qtn-app .spf-sub > div { min-height: 26px; display: flex; align-items: center; }
        .qtn-app .spf-sub > div > * { flex: 1 1 auto; min-width: 0; }
        .qtn-app .spf-sub > .qrg-date > button.btn { flex: 0 0 auto; }
        .qtn-app .spf-sub .spf-wide { grid-column: span 3; }

        /* Property Group block (shared user control): light blue rounded box, centred. */
        .qtn-app .spf-prop { margin-top: 12px; }
        .qtn-app .spf-prop table { width: auto !important; margin-left: auto; margin-right: auto; }
        .qtn-app .spf-prop table[bgcolor] {
            min-width: 683px; border: 1px solid #7fa7d4; border-radius: 6px; overflow: hidden;
            padding: 6px 0;
        }
        .qtn-app .spf-prop td.lbl { width: auto !important; text-align: right; white-space: nowrap; padding: 4px 8px 4px 12px !important; }
        .qtn-app .spf-prop td.lbl + td { width: auto !important; padding: 4px 12px 4px 0 !important; }
        .qtn-app .spf-prop td.lbl + td select { width: 200px !important; height: 26px; box-sizing: border-box; }
        .qtn-app .spf-prop td[height] { height: 0; padding: 0; }

        /* Order By / Sort By row under the Property Group box. */
        .qtn-app .rbe-sort { margin-top: 12px; padding-top: 10px; border-top: 1px dashed #c9d8ee; }

        /* Crystal report: centred in its card, scrolls sideways if wider than the card. */
        .qtn-app .qrg-crystal { display: flex; flex-direction: column; align-items: safe center; overflow-x: auto; }
        /* Report card only while a report is shown: once loaded, the viewer renders child
           elements whose IDs start with "...crvSalesPerformance_" (toolbar, pages). Before
           Search and after Clear it renders none, so the card stays hidden. */
        .qtn-app .qrg-rptcard:not(:has([id*="crvSalesPerformance_"])) { display: none; }
    </style>

    <asp:ScriptManager ID="ScriptManager1" EnablePartialRendering="true" runat="server">
        <Services>
            <asp:ServiceReference Path="~/webservice/SearchList.asmx"></asp:ServiceReference>
        </Services>
    </asp:ScriptManager>

    <div id="qsxFitRoot">
    <div class="qsx-page qtn-app">
        <div class="qsx-header">
            <div class="qsx-header__left">
                <div class="qsx-header__icon">&#128200;</div>
                <div>
                    <div class="qs-title">Sales Performance Report</div>
                    <div class="qs-subtitle">Sales / Reports</div>
                </div>
            </div>
        </div>

    <table border="0" cellpadding="0" cellspacing="0" width="100%" align="center" class="bor_table qsx-maintable">
        <tr style="display: none;">
            <td>
                <asp:HiddenField ID="hidExecutiveID" runat="server" />
                <asp:HiddenField ID="hidExecName" runat="server" />
                <asp:HiddenField ID="hidCustID" runat="server" />
                <asp:HiddenField ID="hidCustName" runat="server" />
                <asp:HiddenField ID="Hid_postbackOn" runat="server"></asp:HiddenField>
                <asp:HiddenField ID="hidCurrDt" runat="server"></asp:HiddenField>
                <asp:HiddenField ID="hidIsSuperVisor" runat="server"></asp:HiddenField>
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
                        <%-- Field order kept from the old layout: left column Date From / To,
                             Executive, Report On / VS; right column Branch, Customer, Data / Qualifier. --%>
                        <div class="spf-cols">
                            <!--left-->
                            <div class="qrg-fgrid spf-sub">
                                <span class="qs-label">Date From</span>
                                <div class="qrg-date">
                                    <input id="txtDateFrom" runat="server" class="txtbox_date" enabled="false" maxlength="50"
                                        borderwidth="1px" type="text" readonly="readOnly" tabindex="1" />
                                    <button id="btndtfrm" type="reset" causesvalidation="false" class="btn" tabindex="2" title="Pick date">&#128197;</button>
                                </div>
                                <span class="qs-label">To</span>
                                <div class="qrg-date">
                                    <input id="txtDateTo" runat="server" borderwidth="1px" maxlength="50" enabled="false"
                                        class="txtbox_date" type="text" readonly="readOnly" tabindex="3" />
                                    <button id="btnreqdt" type="reset" causesvalidation="false" class="btn" tabindex="4" title="Pick date">&#128197;</button>
                                </div>

                                <span class="qs-label">Executive</span>
                                <div class="qrg-cust spf-wide">
                                    <usrctrl:SearchList ID="usrctrlExec" runat="server" MaxLength="50" UsrCtrlWidth="280" ListHeight="170"
                                        DelayTime="250" ItemSelectedJsFn="fnSelected_Executive();" ValidateJsFn="fnBrExecutiveSelected();"
                                        WebServiceName="SearchList" WebFunctionName="fnBranchExecutiveName" UsrCtrlListWidth="275" TabIndex="6"></usrctrl:SearchList>
                                </div>

                                <span class="qs-label">Report On</span>
                                <div>
                                    <asp:DropDownList ID="cboOn" runat="server" onChange="OnGroupByChange();" CssClass="txtbox" TabIndex="8">
                                        <asp:ListItem Text="Branch" Value="-1"></asp:ListItem>
                                        <asp:ListItem Text="Customer" Value="-2"></asp:ListItem>
                                        <asp:ListItem Text="Executive" Value="-3"></asp:ListItem>
                                        <asp:ListItem Text="Date" Value="-4"></asp:ListItem>
                                        <asp:ListItem Text="Month" Value="-5"></asp:ListItem>
                                        <asp:ListItem Text="Year" Value="-6"></asp:ListItem>
                                        <asp:ListItem Text="Invoice Type" Value="-7"></asp:ListItem>
                                        <asp:ListItem Text="Property Group" Value="-8"></asp:ListItem>
                                    </asp:DropDownList>
                                </div>
                                <span class="qs-label">VS</span>
                                <div>
                                    <asp:DropDownList ID="cboVS" onChange="cboVS_Click();" runat="server" CssClass="txtbox" TabIndex="9">
                                        <asp:ListItem Value="-1">Select</asp:ListItem>
                                        <asp:ListItem Value="1">Month</asp:ListItem>
                                        <asp:ListItem Value="2">Year</asp:ListItem>
                                    </asp:DropDownList>
                                </div>
                            </div>
                            <!--right-->
                            <div class="qrg-fgrid spf-sub">
                                <span class="qs-label">Branch</span>
                                <div class="spf-wide">
                                    <asp:DropDownList ID="cboBranch" onChange="fnbrchange();" runat="server" CssClass="txtbox" TabIndex="5">
                                        <asp:ListItem Text="All" Value="-1"></asp:ListItem>
                                    </asp:DropDownList>
                                </div>

                                <span class="qs-label">Customer</span>
                                <div class="qrg-cust spf-wide">
                                    <usrctrl:SearchList ID="usrctrlCustomer" UsrCtrlListWidth="450" runat="server" MaxLength="50" UsrCtrlWidth="280"
                                        ListHeight="170" DelayTime="250" ItemSelectedJsFn="fnSelected_Customer();" ValidateJsFn="fnBrCustomerSelected();"
                                        WebServiceName="SearchList" WebFunctionName="fnBranchCustomerName" TabIndex="7"></usrctrl:SearchList>
                                </div>

                                <span class="qs-label">Data</span>
                                <div>
                                    <asp:DropDownList ID="cboType" runat="server" CssClass="txtbox" TabIndex="10">
                                        <asp:ListItem Value="-1" Selected="True">All</asp:ListItem>
                                        <asp:ListItem Value="1">Qty</asp:ListItem>
                                        <asp:ListItem Value="2">Amount</asp:ListItem>
                                    </asp:DropDownList>
                                </div>
                                <span class="qs-label">Qualifier in %</span>
                                <div>
                                    <asp:TextBox ID="txtQualifier" MaxLength="5" onkeypress="return PrecessKeyDecimal(this,event)" runat="server"
                                        CssClass="txtbox" TabIndex="11"></asp:TextBox>
                                </div>
                            </div>
                        </div>

                        <div class="spf-prop">
                            <usrctrl:Property ID="GRID" runat="server"></usrctrl:Property>
                        </div>

                        <div class="rbe-sort">
                            <div class="qrg-fgrid" style="--qrg-cols:2; --qrg-fw:110px;">
                                <span class="qs-label">Order By</span>
                                <div>
                                    <asp:DropDownList ID="cboOrderBy" runat="server" CssClass="txtbox" TabIndex="13">
                                        <asp:ListItem Text="Select" Value="-1"></asp:ListItem>
                                        <asp:ListItem Text="Qty" Value="1"></asp:ListItem>
                                        <asp:ListItem Text="Amount" Value="2"></asp:ListItem>
                                    </asp:DropDownList>
                                </div>
                                <span class="qs-label">Sort By</span>
                                <div>
                                    <asp:DropDownList ID="cboDirection" runat="server" CssClass="txtbox" TabIndex="14">
                                        <asp:ListItem Text="ASC" Value="1"></asp:ListItem>
                                        <asp:ListItem Text="DESC" Value="2" Selected="True"></asp:ListItem>
                                    </asp:DropDownList>
                                </div>
                            </div>
                        </div>

                        <div class="qrg-actions">
                            <asp:Button ID="btnSearch" runat="server" Text="Search" OnClientClick="return fnValidate();" CssClass="btn" TabIndex="15" />
                            <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="btn" TabIndex="16" />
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
                        <CR:CrystalReportViewer ID="crvSalesPerformance" runat="server" AutoDataBind="true" ToolPanelView="None"
                            HasGotoPageButton="False" HasSearchButton="False" HasToggleGroupTreeButton="False" HyperlinkTarget="_blank" />
                    </div>
                </div>
            </td>
        </tr>
        <!--End Report-->
    </table>
    </div>
    </div>
</asp:Content>
