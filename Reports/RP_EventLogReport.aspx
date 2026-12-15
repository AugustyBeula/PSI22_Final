<%@ Page Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false" CodeFile="RP_EventLogReport.aspx.vb" Inherits="Reports_RP_EventLogReport" %>

<%@ Register TagPrefix="usrctrl" TagName="Header" Src="~/Usr_Ctrl/UsrCtrk_ItemSearchQuery_Stock_Property.ascx" %>
<%@ Register Assembly="DevExpress.Web.v19.2" Namespace="DevExpress.Web"
    TagPrefix="dxe" %>
<%@ Register TagPrefix="usrctrl" TagName="SearchList" Src="~/Usr_Ctrl/UsrCtrl_SearchListVer2.ascx" %>

<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dxwgv" %>

<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dxtc" %>
<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dxw" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script language='javascript' src="../js/RP_Date_RequestHandler.js" type="text/javascript"></script>
    <script language='javascript' src="../js/calendar.js" type="text/javascript"></script>
    <script language='javascript' src="../js/calendar-en.js" type="text/javascript"></script>
    <script language='javascript' src="../js/calendar-setup.js" type="text/javascript"></script>
    <script language='javascript' src="../js/calendar1.js" type="text/javascript"></script>
    <script language='javascript' src="../js/RP_DateCompare.js" type="text/javascript"></script>
    <script language='javascript' src="../js/ideavalidation.js" type="text/javascript"></script>
    <script language='javascript' src="../js/RP_EventLogReport.js" type="text/javascript"></script>
    <!-- Redesign: qsx header, Filter card laid out like the old page, Result card with Export in its
         heading and the grid in the shared qfu-grid skin.
         Original markup: RP_EventLogReport.aspx.bak_predesign. All control IDs unchanged. -->
    <link rel="stylesheet" href="../css/quotation-page.css?v=1" />
    <link rel="stylesheet" href="../css/report-redesign.css?v=7" />
    <style type="text/css">
        /* report-redesign.css hides a filter card that has no PnlDateFilter panel; keep it visible.
           Search lists open over the Result card below. */
        .qtn-app .qsx-filtercard { display: block !important; position: relative; z-index: 20; overflow: visible !important; }
        .qtn-app .qsx-filtercard .qs-card__body { overflow: visible !important; }        /* Filter laid out like the old page:
             Date From [..] To [..]          V.No From [..] To [..]
             Transaction [..] Activity [..]            Ex:12/2008      Ex:12/2008
             Executive [...............]     Branch [...............] */
        .qtn-app .tlg-grid.qrg-fgrid { grid-template-columns: max-content 150px max-content 150px max-content 130px max-content 130px; }
        .qtn-app .tlg-grid > .tlg-right { padding-left: 40px; }
        .qtn-app .tlg-grid > .tlg-to { padding-left: 0; }
        .qtn-app .tlg-wide { grid-column: span 3; min-width: 0; }
        .qtn-app .tlg-wide > select.txtbox { width: 100% !important; }
        .qtn-app .tlg-hint { color: #dc2626; font-size: 11px; font-weight: 700; margin-top: -6px; }
        .qtn-app .qrg-cust select[id$="lstitems"] { min-width: 275px; box-sizing: border-box; background: #fff; }        /* Result card: Export tools on the right of the card heading; grid scrolls sideways. */
        .qtn-app .evl-rescard .qs-section-hd { display: flex; align-items: center; }
        .qtn-app .evl-export { margin-left: auto; display: flex; align-items: center; gap: 8px; font-weight: 600; text-transform: none; letter-spacing: 0; }
        .qtn-app .evl-export span { color: #fff; width: auto !important; }
        .qtn-app .evl-export select { height: 24px !important; width: auto !important; min-width: 90px; border-radius: 4px; border: 1px solid #c9d7e5; color: #1d3b5a; }
        .qtn-app .evl-export input.btn { height: 24px; padding: 0 14px; width: auto !important; border-radius: 6px;
            background: #fff !important; color: #2563eb !important; border: 1.5px solid #bfd3f6 !important; font-weight: 600; cursor: pointer; }
        .qtn-app .evl-body { overflow-x: auto; }
        /* Grid as wide as its columns (they add up to 1110px), centred in the card. */
        .qtn-app .evl-body [id$="gv_EventLogReportDetails"] { margin-left: auto !important; margin-right: auto !important; }
    </style>

    <asp:ScriptManager ID="ScriptManager1" EnablePartialRendering="true" runat="server">
        <Services>
            <asp:ServiceReference Path="~/webservice/SearchList.asmx"></asp:ServiceReference>
        </Services>
    </asp:ScriptManager>

    <div id="qsxFitRoot">
    <div class="qsx-page qtn-app">
    <asp:UpdatePanel ID="UpdatePanelSecond" runat="server" UpdateMode="Conditional" ChildrenAsTriggers="false">
        <ContentTemplate>        <div class="qsx-header">
            <div class="qsx-header__left">
                <div class="qsx-header__icon">&#128203;</div>
                <div>
                    <div class="qs-title">Event Log Report</div>
                    <div class="qs-subtitle">Stock / Reports</div>
                </div>
            </div>
        </div>
            <div style="display: none;">
                <asp:HiddenField ID="hidCurrDt" runat="server" />
                <asp:HiddenField ID="hidExecname" runat="server" />
                <asp:HiddenField ID="hidExec" runat="server" />
                <asp:HiddenField ID="hidFormID" runat="server" />
                <asp:HiddenField ID="hidForm" runat="server" />
                <asp:HiddenField ID="hidFinStartDate" runat="server" />
                <asp:HiddenField ID="hidFinEndDate" runat="server" />
                <asp:HiddenField ID="hidBranchID" runat="server" />
            </div>

            <div class="qrg-err">
                <asp:Label ID="lblErrMsg" runat="server" CssClass="error_msg"></asp:Label>
            </div>

            <!--Filter-->
            <div class="qs-card qs-gap qsx-filtercard">
                <div class="qs-section-hd"><div class="qs-section-hd__dot"></div>Filter</div>
                <div class="qs-card__body">                <div class="qrg-fgrid tlg-grid">
                    <span class="qs-label">Date From</span>
                    <div class="qrg-date">
                        <input id="txtDateFrom" runat="server" width="90px" maxlength="50" readonly="readonly" borderwidth="1px" class="txtbox_date" type="text" tabindex="1" />
                        <button id="btndtfrm" type="reset" causesvalidation="false" class="btn" tabindex="2" title="Pick date">&#128197;</button>
                    </div>
                    <span class="qs-label tlg-to">To</span>
                    <div class="qrg-date">
                        <input id="txtDateTo" runat="server" width="90px" maxlength="50" readonly="readonly" borderwidth="1px" class="txtbox_date" type="text" tabindex="3" />
                        <button id="btnreqdt" type="reset" causesvalidation="false" class="btn" tabindex="4" title="Pick date">&#128197;</button>
                    </div>
                    <span class="qs-label tlg-right">V.No From</span>
                    <div>
                        <asp:TextBox runat="server" ID="txtVoucherFrom" CssClass="txtbox" TabIndex="5"></asp:TextBox>
                    </div>
                    <span class="qs-label tlg-to">To</span>
                    <div>
                        <asp:TextBox runat="server" ID="txtVoucherTo" CssClass="txtbox" TabIndex="6"></asp:TextBox>
                    </div>

                    <span class="qs-label">Transaction</span>
                    <div class="qrg-cust">
                        <usrctrl:SearchList ID="usrctrlForm" runat="server" MaxLength="50" UsrCtrlWidth="150" ListHeight="170" DelayTime="250" ItemSelectedJsFn="fnFormSelected();" WebServiceName="SearchList" WebFunctionName="fnEventLogFormName" UsrCtrlListWidth="275" TabIndex="7"></usrctrl:SearchList>
                    </div>
                    <span class="qs-label tlg-to">Activity</span>
                    <div>
                        <asp:DropDownList ID="cboActivity" runat="server" CssClass="txtbox" TabIndex="8">
                            <asp:ListItem Text="All" Value="0"></asp:ListItem>
                            <asp:ListItem Text="ADD" Value="1"></asp:ListItem>
                            <asp:ListItem Text="UPDATE" Value="2"></asp:ListItem>
                            <asp:ListItem Text="DELETE" Value="3"></asp:ListItem>
                        </asp:DropDownList>
                    </div>
                    <span></span>
                    <div class="tlg-hint">Ex:12/2008</div>
                    <span></span>
                    <div class="tlg-hint">Ex:12/2008</div>

                    <span class="qs-label">Executive</span>
                    <div class="tlg-wide qrg-cust">
                        <usrctrl:SearchList ID="usrctrlExec" runat="server" MaxLength="50" UsrCtrlWidth="370" ListHeight="170" DelayTime="250" ItemSelectedJsFn="fnExecutiveSelected();" WebServiceName="SearchList" WebFunctionName="fnBranchExecutiveName" UsrCtrlListWidth="370" TabIndex="9" ValidateJsFn="fnBrExecutiveSelected();"></usrctrl:SearchList>
                    </div>
                    <span class="qs-label tlg-right">Branch</span>
                    <div class="tlg-wide">
                        <asp:DropDownList ID="cboBranch" runat="server" CssClass="txtbox" TabIndex="10" onchange="fnbrchange();"></asp:DropDownList>
                    </div>
                </div>                    <div class="qrg-actions">
                        <asp:Button ID="btnSearch" runat="server" CssClass="btn" Text="Search" TabIndex="11" OnClientClick="return fnvalidate();"></asp:Button>
                        <asp:Button runat="server" CssClass="btn" ID="btnClear" Text="Clear" TabIndex="12" OnClientClick="fnclear();"></asp:Button>
                    </div>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>

    <!--Result: outside UpdatePanelSecond so Export stays a full postback (file download). The grid's
        own UpdatePanel is refreshed by the code-behind after Search / Clear. -->
    <div class="qs-card qs-gap evl-rescard">
        <div class="qs-section-hd">
            <div class="qs-section-hd__dot"></div>Result
            <div class="evl-export">
                <asp:Label ID="lblEType" runat="server" Text="Export Type"></asp:Label>
                <asp:DropDownList ID="cboExport" runat="server" CssClass="txtbox" TabIndex="16">
                    <asp:ListItem Text="Pdf" Value="1"></asp:ListItem>
                    <asp:ListItem Text="Xls" Value="2"></asp:ListItem>
                </asp:DropDownList>
                <asp:Button ID="btn_export" TabIndex="17" runat="server" CssClass="btn" Text="Export"></asp:Button>
            </div>
        </div>
        <div class="qs-card__body evl-body">
            <asp:UpdatePanel ID="udppnlgrdEventLogctrl" runat="server" UpdateMode="Conditional">
                <ContentTemplate>
                    <asp:Panel ID="pnlPendingPoDetails" runat="server">
                        <dxwgv:ASPxGridView ID="gv_EventLogReportDetails" AutoGenerateColumns="false" ClientInstanceName="gv_EventLogReportDetails"
                            runat="server" KeyFieldName="ItemID" Width="1112px" CssClass="qfu-grid">
                            <settingscustomizationwindow enabled="true" />
                            <Styles Cell-Wrap="True" Cell-CssClass="wrapASPxGrid" Row-Wrap="True" PreviewRow-Wrap="True">
                            </Styles>
                            <SettingsPager AlwaysShowPager="true" AllButton-Visible="true" PageSize="10" />                                                    <Columns>
                                                        <dxwgv:GridViewDataColumn Caption="Transaction Name" FieldName="FormName" Width="140Px"
                                                            VisibleIndex="1">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Left">
                                                            </CellStyle>
                                                        </dxwgv:GridViewDataColumn>
                                                        <dxwgv:GridViewDataColumn Caption="Branch" FieldName="BranchName" Width="100Px" VisibleIndex="2">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Left">
                                                            </CellStyle>
                                                        </dxwgv:GridViewDataColumn>
                                                        <dxwgv:GridViewDataTextColumn FieldName="VNo" Caption="V.No / Year" VisibleIndex="3"
                                                            Width="100px">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Center">
                                                            </CellStyle>
                                                        </dxwgv:GridViewDataTextColumn>
                                                        <dxwgv:GridViewDataTextColumn Caption="Date &  Time" FieldName="DateTime" Width="100" VisibleIndex="4">
                                                            <Settings AllowAutoFilter="False" />
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Center">
                                                            </CellStyle>
                                                        </dxwgv:GridViewDataTextColumn>
                                                        <dxwgv:GridViewDataColumn Caption="Type of Activity" FieldName="Activity" Width="120Px"
                                                            VisibleIndex="5">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Left">
                                                            </CellStyle>
                                                        </dxwgv:GridViewDataColumn>
                                                        <dxwgv:GridViewDataColumn Caption="Executive Name" FieldName="ExecutiveName" Width="200Px" VisibleIndex="6">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Left">
                                                            </CellStyle>
                                                        </dxwgv:GridViewDataColumn>
                                                        <dxwgv:GridViewDataColumn Caption="Description" FieldName="Description" Width="350Px" VisibleIndex="7">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Left">
                                                            </CellStyle>
                                                        </dxwgv:GridViewDataColumn>
                                                    </Columns>
                            <Settings ShowFilterRow="true" ShowGroupPanel="true" ShowFilterRowMenu="true" ShowFooter="true"
                                ShowFilterBar="Visible" ShowHeaderFilterButton="true" />
                            <Settings ShowGroupPanel="true" ShowHeaderFilterButton="true" />
                            <SettingsBehavior ColumnResizeMode="Control" />
                        </dxwgv:ASPxGridView>
                    </asp:Panel>
                </ContentTemplate>
            </asp:UpdatePanel>
            <dxwgv:ASPxGridViewExporter ID="gvexp_EventLog" GridViewID="gv_EventLogReportDetails"
                TopMargin="19" LeftMargin="19" RightMargin="19" BottomMargin="19" runat="server">
                <PageHeader>
                    <Font Size="Smaller"></Font>
                </PageHeader>
                <PageFooter>
                    <Font Size="Smaller"></Font>
                </PageFooter>
            </dxwgv:ASPxGridViewExporter>
        </div>
    </div>
    </div>
    </div>
    <center>
        <table>
            <tr>
                <td>
                    <asp:UpdateProgress ID="udpMsg" runat="server" AssociatedUpdatePanelID="UpdatePanelSecond">
                        <ProgressTemplate>
                            <div id="progressBackgroundFilter">
                            </div>
                            <div id="processMessage">
                                Loading&#8230;<br />
                                <br />
                                <img src="../images/Progress.gif" alt="" id="Progress" /></div>
                            &nbsp;
                        </ProgressTemplate>
                    </asp:UpdateProgress>
                    &nbsp;
                </td>
            </tr>
        </table>
    </center>
</asp:Content>