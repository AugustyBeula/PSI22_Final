<%@ Page Title="Ageing Outstanding OLD DevEx" Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false" CodeFile="RP_AgeingOutstandingOLD_DevEx.aspx.vb" Inherits="FA_Reports_RP_AgeingOutstandingOLD_DevEx" %>

<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dxwgv" %>
<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dxe" %>

<%@ Register TagPrefix="usrctrl" TagName="SearchList" Src="~/Usr_Ctrl/UsrCtrl_SearchListVer2.ascx" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <script language='javascript' src="../js/RP_Date_RequestHandler.js" type="text/javascript"></script>
    <script language='javascript' src="../js/calendar.js" type="text/javascript"></script>
    <script language='javascript' src="../js/calendar-en.js" type="text/javascript"></script>
    <script language='javascript' src="../js/calendar-setup.js" type="text/javascript"></script>
    <script language='javascript' src="../js/calendar1.js" type="text/javascript"></script>
    <script language='javascript' src="../js/ideavalidation.js" type="text/javascript"></script>
    <script language='javascript' src="../js/RP_AgeingOutstandingOLD_DevEx.js?v=1.1" type="text/javascript"></script>

    <!-- Redesign: qsx header, Filter card (same layout as RP_FA_AgeingOutstandings.aspx) and a
         Result card holding the DevExpress grid (grid itself unchanged) with Export at its top right.
         Original markup: RP_AgeingOutstandingOLD_DevEx.aspx.bak_predesign. All control IDs unchanged. -->
    <link rel="stylesheet" href="../css/quotation-page.css?v=1" />
    <link rel="stylesheet" href="../css/report-redesign.css?v=7" />
    <style type="text/css">
        /* report-redesign.css hides a filter card that has no PnlDateFilter panel; keep it visible.
           The Customer Group suggestion list opens over the Result card below. */
        .qtn-app .qsx-filtercard { display: block !important; position: relative; z-index: 20; overflow: visible !important; }
        .qtn-app .qsx-filtercard .qs-card__body { overflow: visible !important; }
        /* One grid, fixed columns; the pnlLedgerGroup UpdatePanel div uses display:contents so its
           fields join the grid. Wide fields span both columns. */
        .qtn-app .age-grid.qrg-fgrid { grid-template-columns: max-content 170px 70px 200px; }
        /* Labels inside the UpdatePanel are not direct children of the grid, so the shared
           right-align rule misses them; apply it to every label in the grid. */
        .qtn-app .age-grid .qs-label { padding-left: 0; text-align: right; white-space: nowrap; }
        .qtn-app .age-grid div[id$="pnlLedgerGroup"] { display: contents; }
        .qtn-app .age-wide { grid-column: span 3; min-width: 0; }
        /* Result card: Export tools on the right of the card heading, grid centred, sideways scroll. */
        .qtn-app .age-rescard .qs-section-hd { display: flex; align-items: center; }
        .qtn-app .age-export { margin-left: auto; display: flex; align-items: center; gap: 8px; font-weight: 600; text-transform: none; letter-spacing: 0; }
        .qtn-app .age-export select { height: 24px; min-width: 80px; border-radius: 4px; border: 1px solid #c9d7e5; color: #1d3b5a; }
        .qtn-app .age-export input.btn { height: 24px; padding: 0 14px; width: auto !important; border-radius: 6px;
            background: #fff !important; color: #2563eb !important; border: 1.5px solid #bfd3f6 !important; font-weight: 600; cursor: pointer; }
        .qtn-app .age-grid-body { display: flex; flex-direction: column; align-items: safe center; overflow-x: auto; }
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
                    <div class="qs-title">Ageing Outstandings OLD DevEx</div>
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
                <asp:HiddenField ID="hidrights" runat="server" />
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
                                        <asp:TextBox ID="txtLedgerName" runat="Server" TabIndex="7" CssClass="txtbox" MaxLength="50"></asp:TextBox>
                                    </div>

                                    <span class="qs-label">Customer Group</span>
                                    <div class="age-wide qrg-cust">
                                        <usrctrl:SearchList ID="usrctrlCustomer" TabIndex="8" runat="server" maxlength="50"
                                            UsrCtrlWidth="460" ListHeight="170" DelayTime="250" ItemSelectedJsFn="fnCusGroupLedgerSelected();"
                                            WebServiceName="FARepSearchList" WebFunctionName="GetGroupBasedLedgerList" ValidateJsFn="fnValidateCusGroupLedger();"
                                            TextOnChangeJSFn="fnCusGroupLedgerChanged();" UsrCtrlListWidth="276"></usrctrl:SearchList>
                                    </div>

                                    <span class="qs-label">Age Definition</span>
                                    <div class="age-wide">
                                        <asp:DropDownList ID="cboAgedefinition" TabIndex="9" runat="server" CssClass="txtbox">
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
                                <asp:DropDownList ID="cboOrderBy" runat="server" CssClass="txtbox" TabIndex="10">
                                    <asp:ListItem Text="Name" Value="1"></asp:ListItem>
                                    <asp:ListItem Text="Amount ASC" Value="2"></asp:ListItem>
                                    <asp:ListItem Text="Amount DESC" Value="3"></asp:ListItem>
                                </asp:DropDownList>
                            </div>
                        </div>
                        <div class="qrg-actions">
                            <asp:Button ID="btnSearch" OnClientClick="return fnValidate();" runat="server" Text="Search" CssClass="btn" TabIndex="11" />
                            <asp:Button ID="btnClear" runat="server" OnClientClick="return fnctrlclear();" Text="Clear" CssClass="btn" TabIndex="12" />
                        </div>
                    </div>
                </div>
            </td>
        </tr>
        <!--Result-->
        <tr>
            <td>
                <div class="qs-card qs-gap age-rescard">
                    <div class="qs-section-hd">
                        <div class="qs-section-hd__dot"></div>Result
                        <div class="age-export">
                            <asp:Label ID="lblEType" runat="server" Text="Export"></asp:Label>
                            <asp:DropDownList ID="cboExport" runat="server" CssClass="txtbox" TabIndex="14">
                                <asp:ListItem Text="Pdf" Value="1"></asp:ListItem>
                                <asp:ListItem Text="Xls" Value="2"></asp:ListItem>
                            </asp:DropDownList>
                            <asp:Button ID="btn_Export" TabIndex="15" runat="server" CssClass="btn" Text="Export"></asp:Button>
                        </div>
                    </div>
                    <div class="qs-card__body age-grid-body">
                        <dxwgv:ASPxGridView ID="Grd_AgeingOutstandingOLD" KeyFieldName="FA_LedgerID" runat="server"
                            Width="1000px" DataSourceID="Sql_DSAgeingOutstandingOLD" ClientInstanceName="Grd_AgeingOutstandingOLD" ShowDetailbutton="False" CssClass="qfu-grid">
                            <Settings ShowFilterBar="Visible" ShowFilterRow="True" ShowFilterRowMenu="True" ShowFooter="True"
                                ShowHeaderFilterButton="True" />
                            <SettingsBehavior ColumnResizeMode="Control" />
                            <Settings ShowFooter="True" ShowFilterRow="True" ShowFilterBar="Visible" ShowFilterRowMenu="True"
                                ShowGroupPanel="True" ShowHeaderFilterButton="True" />
                            <SettingsBehavior ColumnResizeMode="Control" />
                            <Settings ShowHeaderFilterButton="true" />
                            <SettingsPager AllButton-Visible="true" PrevPageButton-Visible="true" PageSize="10"
                                NextPageButton-Visible="true">
                            </SettingsPager>
                            <%-- Colours now come from the shared qfu-grid skin in report-redesign.css (same as
                                 Sales Delivery Return Register); the old inline colours would override it. --%>
                            <Styles>
                                <Header Font-Bold="True" HorizontalAlign="Center">
                                </Header>
                                <Cell Wrap="True">
                                </Cell>
                                <Footer Font-Bold="true" HorizontalAlign="Right">
                                </Footer>
                            </Styles>
                        </dxwgv:ASPxGridView>

                        <asp:SqlDataSource runat="server" ID="Sql_DSAgeingOutstandingOLD" SelectCommandType="StoredProcedure"
                            SelectCommand="RP_FA_00027_AgeingOutstanding_DevEx" CancelSelectOnNullParameter="false"
                            ConnectionString="<%$appSettings:ConnectionInfo %>" ProviderName="System.Data.OleDb">
                            <SelectParameters>
                                <asp:SessionParameter Name="CompanyID" DbType="int16" />
                                <asp:Parameter Name="FA_BranchID" DbType="int64" />
                                <asp:Parameter Name="Date" DbType="DateTime" />
                                <asp:Parameter Name="Basic_FA_LedgerTypeID" DbType="Int16" />
                                <asp:Parameter Name="FA_LedgerGroupID" DbType="int64" />
                                <asp:Parameter Name="FA_LedgerID" DbType="int64" />
                                <asp:Parameter Name="FA_LedgerName" DbType="String" />
                                <asp:Parameter Name="Outstandings" DbType="int64" />
                                <asp:Parameter Name="CustGroup" DbType="String" />
                                <asp:Parameter Name="AgeBucketID" DbType="int64" />
                            </SelectParameters>
                        </asp:SqlDataSource>

                        <dx:ASPxGridViewExporter ID="gvExport_AgeingOutstanding" TopMargin="19" LeftMargin="19"
                            RightMargin="19" BottomMargin="19" runat="server">
                            <PageHeader>
                                <Font Size="Smaller"></Font>
                            </PageHeader>
                            <PageFooter>
                                <Font Size="Smaller"></Font>
                            </PageFooter>
                        </dx:ASPxGridViewExporter>
                    </div>
                </div>
            </td>
        </tr>
    </table>
    </div>
    </div>
</asp:Content>
