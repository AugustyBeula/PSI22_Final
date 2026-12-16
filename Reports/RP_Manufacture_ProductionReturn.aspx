<%@ Page Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false" CodeFile="RP_Manufacture_ProductionReturn.aspx.vb" Inherits="Reports_RP_Manufacture_ProductionReturn" Title="Production Return Report" %>

<%@ Register Assembly="DevExpress.Web.v19.2" Namespace="DevExpress.Web" TagPrefix="dxe" %>

<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dxwgv" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <script language='javascript' src="../js/RP_Date_RequestHandler.js" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar.js" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar-en.js" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar-setup.js" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar1.js" type="text/javascript"></script>

    <script language='javascript' src="../js/RP_DateCompare.js" type="text/javascript"></script>

    <script language='javascript' src="../js/ideavalidation.js" type="text/javascript"></script>

    <script language='javascript' src="../js/Rp_ProductionReturn.js" type="text/javascript"></script>

    <!-- Redesign: qsx header, Filter card, Result card with the Export tools in its heading and the
         grid in the shared qfu-grid skin. Original markup: RP_Manufacture_ProductionReturn.aspx.bak_predesign. All control IDs unchanged. -->
    <link rel="stylesheet" href="../css/quotation-page.css?v=1" />
    <link rel="stylesheet" href="../css/report-redesign.css?v=7" />
    <style type="text/css">
        /* report-redesign.css hides a filter card that has no PnlDateFilter panel; keep it visible.
           Search lists open over the Result card below. */
        .qtn-app .qsx-filtercard { display: block !important; position: relative; z-index: 20; overflow: visible !important; }
        .qtn-app .qsx-filtercard .qs-card__body { overflow: visible !important; }
        .qtn-app .xmf-dates.qrg-fgrid { grid-template-columns: max-content 180px max-content 180px; justify-content: center; }


        /* Result card: Export tools on the right of the card heading; grid scrolls sideways. */
        .qtn-app .xmf-rescard .qs-section-hd { display: flex; align-items: center; }
        .qtn-app .xmf-export { margin-left: auto; display: flex; align-items: center; gap: 8px; font-weight: 600; text-transform: none; letter-spacing: 0; }
        .qtn-app .xmf-export span { color: #fff; width: auto !important; }
        .qtn-app .xmf-export select { height: 24px !important; width: auto !important; min-width: 90px; border-radius: 4px; border: 1px solid #c9d7e5; color: #1d3b5a; }
        .qtn-app .xmf-export input.btn { height: 24px; padding: 0 14px; width: auto !important; border-radius: 6px;
            background: #fff !important; color: #2563eb !important; border: 1.5px solid #bfd3f6 !important; font-weight: 600; cursor: pointer; }
        .qtn-app .xmf-body { overflow-x: auto; }
        /* Grid as wide as its columns, centred in the card. */
        .qtn-app .xmf-body [id$="gv_ProdReturn"] { margin-left: auto !important; margin-right: auto !important; }
    </style>

    <asp:ScriptManager ID="Scrpt_ProdReturn" runat="server">
        <Services>
        </Services>
    </asp:ScriptManager>

    <div id="qsxFitRoot">
    <div class="qsx-page qtn-app">
        <div class="qsx-header">
            <div class="qsx-header__left">
                <div class="qsx-header__icon">&#8617;</div>
                <div>
                    <div class="qs-title">Production Return Report</div>
                    <div class="qs-subtitle">Manufacture / Reports</div>
                </div>
            </div>
        </div>

        <div style="display: none;">
                        <asp:HiddenField ID="hidFinStartDate" runat="server" />
            <asp:HiddenField ID="hidDefaultEndDate" runat="server" />
            <asp:HiddenField ID="hidFinEndDate" runat="server" />
            <asp:HiddenField ID="hidCurrDt" runat="server" />
            <asp:HiddenField ID="hidFromDte" runat="server" />
            <asp:HiddenField ID="hidToDte" runat="server" />
        </div>

        <div class="qrg-err">
            <asp:Label ID="lblerrmsg" runat="server" CssClass="error_msg"></asp:Label>
        </div>

        <!--Filter-->
        <div class="qs-card qs-gap qsx-filtercard">
            <div class="qs-section-hd"><div class="qs-section-hd__dot"></div>Filter</div>
            <div class="qs-card__body">
                <div class="qrg-fgrid xmf-dates">
                    <span class="qs-label">Date From</span>
                    <div class="qrg-date">
                        <input id="txtDateFrom" runat="server" class="txtbox_date" enabled="false" maxlength="50" type="text" readonly="readOnly" tabindex="1" />
                        <button id="btndtfrm" type="reset" causesvalidation="false" class="btn" tabindex="2" title="Pick date">&#128197;</button>
                    </div>
                    <span class="qs-label">To</span>
                    <div class="qrg-date">
                        <input id="txtDateTo" runat="server" maxlength="50" enabled="false" class="txtbox_date" type="text" readonly="readOnly" tabindex="3" />
                        <button id="btnreqdt" type="reset" causesvalidation="false" class="btn" tabindex="4" title="Pick date">&#128197;</button>
                    </div>
                </div>
                <div class="qrg-actions">
                    <asp:Button runat="server" ID="btnSearch" CssClass="btn" Text="Search" TabIndex="5" OnClientClick="return fnDatevalidate();"></asp:Button>
                    <asp:Button runat="server" ID="btnClear" CssClass="btn" Text="Clear" TabIndex="6" OnClientClick="clearAll();"></asp:Button>
                </div>
            </div>
        </div>

        <!--Result-->
        <div class="qs-card qs-gap xmf-rescard">
            <div class="qs-section-hd">
                <div class="qs-section-hd__dot"></div>Result
                <div class="xmf-export">
                    <asp:Label ID="lblEMode" runat="server" Text="Export Option"></asp:Label>
                    <asp:DropDownList ID="cboEMode" runat="server" CssClass="txtbox" TabIndex="8">
                                <asp:ListItem Value="0">Master</asp:ListItem>
                                <asp:ListItem Value="1">Master &amp; Detail</asp:ListItem>
                            </asp:DropDownList>
                    <asp:Label ID="lblEType" runat="server" Text="Export Type"></asp:Label>
                    <asp:DropDownList ID="cboExport" runat="server" CssClass="txtbox" TabIndex="9">
                                <asp:ListItem Text="Select" Value="-1"></asp:ListItem>
                                <asp:ListItem Text="Csv" Value="1"></asp:ListItem>
                                <asp:ListItem Text="Pdf" Value="2"></asp:ListItem>
                                <asp:ListItem Text="Xls" Value="3"></asp:ListItem>
                                <asp:ListItem Text="Rtf" Value="4"></asp:ListItem>
                            </asp:DropDownList>
                    <asp:Button ID="btn_export" runat="server" Text="Export" CssClass="btn" TabIndex="10" OnClientClick="return fnExport();" />
                </div>
            </div>
            <div class="qs-card__body xmf-body">
                <asp:Panel ID="pnlGrid" runat="server">
                <dxwgv:ASPxGridView ID="gv_ProdReturn" AutoGenerateColumns="false" runat="server" KeyFieldName="ProductionReturnID" DataSourceID="SqlDS_ProdReturnMas"
                                    Width="1492px" CssClass="qfu-grid">
                                    <Columns>
                                        <dxwgv:GridViewDataColumn Caption="S.No" Width="50Px" VisibleIndex="1">
                                            <HeaderStyle HorizontalAlign="Center" />
                                            <CellStyle HorizontalAlign="Left">
                                            </CellStyle>
                                        </dxwgv:GridViewDataColumn>
                                        <dxwgv:GridViewDataColumn Caption="V.No" FieldName="VNo" Width="50Px" VisibleIndex="2">
                                            <HeaderStyle HorizontalAlign="Center" />
                                            <CellStyle HorizontalAlign="Left">
                                            </CellStyle>
                                        </dxwgv:GridViewDataColumn>

                                        <dxwgv:GridViewDataDateColumn Caption="Date" FieldName="Date" Width="80Px" VisibleIndex="3" PropertiesDateEdit-DisplayFormatString="dd-MMM-yyyy" Settings-AllowAutoFilter="False">
                                            <HeaderStyle HorizontalAlign="Center" />
                                            <CellStyle HorizontalAlign="Left">
                                            </CellStyle>
                                        </dxwgv:GridViewDataDateColumn>

                                        <dxwgv:GridViewDataColumn Caption="Issue No" FieldName="IssueNo" Width="70Px" VisibleIndex="4">
                                            <HeaderStyle HorizontalAlign="Center" />
                                            <CellStyle HorizontalAlign="Left">
                                            </CellStyle>
                                        </dxwgv:GridViewDataColumn>
                                        <dxwgv:GridViewDataColumn Caption="Stock Point" FieldName="StockPoint" Width="150Px" VisibleIndex="5">
                                            <HeaderStyle HorizontalAlign="Center" />
                                            <CellStyle HorizontalAlign="Left">
                                            </CellStyle>
                                        </dxwgv:GridViewDataColumn>
                                        <dxwgv:GridViewDataColumn Caption="Against" FieldName="AGAINST" Width="80Px" VisibleIndex="6">
                                            <HeaderStyle HorizontalAlign="Center" />
                                            <CellStyle HorizontalAlign="Left">
                                            </CellStyle>
                                        </dxwgv:GridViewDataColumn>
                                        <dxwgv:GridViewDataColumn Caption="Shift" FieldName="SHIFT" Width="80Px" VisibleIndex="7">
                                            <HeaderStyle HorizontalAlign="Center" />
                                            <CellStyle HorizontalAlign="Left">
                                            </CellStyle>
                                        </dxwgv:GridViewDataColumn>
                                        <dxwgv:GridViewDataColumn Caption="Resource" FieldName="Resource" Width="80Px" VisibleIndex="8">
                                            <HeaderStyle HorizontalAlign="Center" />
                                            <CellStyle HorizontalAlign="Left">
                                            </CellStyle>
                                        </dxwgv:GridViewDataColumn>
                                        <dxwgv:GridViewDataColumn Caption="Reference" FieldName="Reference" Width="150Px" VisibleIndex="9">
                                            <HeaderStyle HorizontalAlign="Center" />
                                            <CellStyle HorizontalAlign="Left">
                                            </CellStyle>
                                        </dxwgv:GridViewDataColumn>
                                        <dxwgv:GridViewDataColumn Caption="Returned By" FieldName="ReturnedBy" Width="200Px" VisibleIndex="10">
                                            <HeaderStyle HorizontalAlign="Center" />
                                            <CellStyle HorizontalAlign="Left">
                                            </CellStyle>
                                        </dxwgv:GridViewDataColumn>
                                        <dxwgv:GridViewDataColumn Caption="Received By" FieldName="ReceivedBy" Width="200Px" VisibleIndex="11">
                                            <HeaderStyle HorizontalAlign="Center" />
                                            <CellStyle HorizontalAlign="Left">
                                            </CellStyle>
                                        </dxwgv:GridViewDataColumn>
                                        <dxwgv:GridViewDataColumn Caption="Remarks" FieldName="Remarks" Width="280Px" VisibleIndex="12">
                                            <HeaderStyle HorizontalAlign="Center" />
                                            <CellStyle HorizontalAlign="Left">
                                            </CellStyle>
                                        </dxwgv:GridViewDataColumn>
                                    </Columns>
                                    <Templates>
                                        <DetailRow>
                                            <dxwgv:ASPxGridView ID="gv_ProdReturnItem" AutoGenerateColumns="false" runat="server" CssClass="qfu-grid" DataSourceID="SqlDS_ProdReturnItem"
                                                OnBeforePerformDataSelect="sb_ProdReturnItem" Width="700px">
                                                <Columns>
                                                    <dxwgv:GridViewDataColumn Caption="Part Number" FieldName="PartNumber" Width="150Px" VisibleIndex="1">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                        <CellStyle HorizontalAlign="Left">
                                                        </CellStyle>
                                                    </dxwgv:GridViewDataColumn>
                                                    <dxwgv:GridViewDataColumn Caption="Item Name" FieldName="ItemName" Width="500Px" VisibleIndex="2">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                        <CellStyle HorizontalAlign="Left">
                                                        </CellStyle>
                                                    </dxwgv:GridViewDataColumn>
                                                    <dxwgv:GridViewDataColumn Caption="Qty" FieldName="Quantity" Width="100Px" VisibleIndex="3">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                        <CellStyle HorizontalAlign="RIGHT">
                                                        </CellStyle>
                                                    </dxwgv:GridViewDataColumn>
                                                    <dxwgv:GridViewDataColumn Caption="UOM" FieldName="UOM" Width="80Px" VisibleIndex="4">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                        <CellStyle HorizontalAlign="Left">
                                                        </CellStyle>
                                                    </dxwgv:GridViewDataColumn>
                                                </Columns>
                                                <SettingsBehavior ColumnResizeMode="Control" />
                                            </dxwgv:ASPxGridView>
                                        </DetailRow>
                                    </Templates>
                                    <Settings ShowFilterRow="true" ShowGroupPanel="true" ShowFilterRowMenu="true" ShowFooter="true"
                                        ShowFilterBar="Visible" ShowHeaderFilterButton="true" />
                                    <SettingsBehavior ColumnResizeMode="Control" />
                                    <SettingsDetail ShowDetailRow="True" AllowOnlyOneMasterRowExpanded="True" ExportMode="All" />
                                </dxwgv:ASPxGridView>
                </asp:Panel>
                <dxwgv:ASPxGridViewExporter runat="server" ID="gvExp_Prodreturn" GridViewID="gv_ProdReturn">
                            </dxwgv:ASPxGridViewExporter>
            </div>
        </div>

        <div style="display: none;">
            <asp:SqlDataSource ID="SqlDS_ProdReturnMas" runat="server" SelectCommand="RP_10495_S_ProductionReturnReport"
                    SelectCommandType="StoredProcedure" ProviderName="System.Data.OleDb" ConnectionString="<%$ appSettings:ConnectionInfo %>"
                    CancelSelectOnNullParameter="false">
                    <SelectParameters>
                        <asp:Parameter Name="DateFrom" DbType="datetime" />
                        <asp:Parameter Name="DateTo" DbType="datetime" />
                        <asp:SessionParameter Name="BranchId" DbType="Int64" />
                    </SelectParameters>
                </asp:SqlDataSource>
            </td>
            <td>
                <asp:SqlDataSource ID="SqlDS_ProdReturnItem" runat="server" SelectCommand="RP_10496_S_ProdReturnItem"
                    SelectCommandType="StoredProcedure" ProviderName="System.Data.OleDb" ConnectionString="<%$ appSettings:ConnectionInfo %>"
                    CancelSelectOnNullParameter="false">
                    <SelectParameters>
                        <asp:Parameter Name="ProductionReturnID" DbType="int64" />
                    </SelectParameters>
                </asp:SqlDataSource>
        </div>
    </div>
    </div>
</asp:Content>