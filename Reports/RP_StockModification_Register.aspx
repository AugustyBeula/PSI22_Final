<%@ Page Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false"
    CodeFile="RP_StockModification_Register.aspx.vb" Inherits="Reports_RP_StockModification_Register"
    Title="Stock Modofication Register" %>

<%@ Register Assembly="DevExpress.Web.v19.2" Namespace="DevExpress.Web"
    TagPrefix="dxe" %>
<%@ Register TagPrefix="usrctrl" TagName="SearchList" Src="~/Usr_Ctrl/UsrCtrl_SearchListVer2.ascx" %>

<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dxwgv" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script language='javascript' src="../js/RP_Date_RequestHandler.js" type="text/javascript"></script>
    <script language='javascript' src="../js/calendar.js" type="text/javascript"></script>
    <script language='javascript' src="../js/calendar-en.js" type="text/javascript"></script>
    <script language='javascript' src="../js/calendar-setup.js" type="text/javascript"></script>
    <script language='javascript' src="../js/calendar1.js" type="text/javascript"></script>
    <script language='javascript' src="../js/RP_DateCompare.js" type="text/javascript"></script>
    <script language='javascript' src="../js/ideavalidation.js" type="text/javascript"></script>
    <script language='javascript' src="../js/Rp_StockModification.js" type="text/javascript"></script>

    <!-- Redesign: same look as Reports/RP_StockRequest_Register.aspx (qsx header, Filter card,
         Result card with the Export controls in its heading, grids in the shared qfu-grid skin).
         Original markup: RP_StockModification_Register.aspx.bak_predesign. All control IDs unchanged. -->
    <link rel="stylesheet" href="../css/quotation-page.css?v=1" />
    <link rel="stylesheet" href="../css/report-redesign.css?v=7" />
    <style type="text/css">
        /* report-redesign.css hides a filter card that has no PnlDateFilter panel; keep it visible.
           The Executive list drops down over the Result card instead of being clipped. */
        .qtn-app .qsx-filtercard { display: block !important; position: relative; z-index: 20; overflow: visible !important; }
        .qtn-app .qsx-filtercard .qs-card__body { overflow: visible !important; }
        .qtn-app .qrg-cust select[id$="lstitems"] { width: 290px !important; box-sizing: border-box; background: #fff; }
        /* Result card: Export tools on the right of the card heading; grid scrolls sideways. */
        .qtn-app .rx-rescard .qs-section-hd { display: flex; align-items: center; }
        .qtn-app .rx-export { margin-left: auto; display: flex; align-items: center; gap: 8px; font-weight: 600; text-transform: none; letter-spacing: 0; }
        .qtn-app .rx-export span { color: #fff; width: auto !important; }
        .qtn-app .rx-export select { height: 24px !important; width: auto !important; min-width: 90px; border-radius: 4px; border: 1px solid #c9d7e5; color: #1d3b5a; }
        .qtn-app .rx-export input.btn { height: 24px; padding: 0 14px; width: auto !important; border-radius: 6px;
            background: #fff !important; color: #2563eb !important; border: 1.5px solid #bfd3f6 !important; font-weight: 600; cursor: pointer; }
        .qtn-app .rx-body { overflow-x: auto; }
    </style>

    <asp:ScriptManager runat="server">
        <Services>
            <asp:ServiceReference Path="../WebService/StockModificationService.asmx"></asp:ServiceReference>
        </Services>
    </asp:ScriptManager>

    <div id="qsxFitRoot">
    <div class="qsx-page qtn-app">
        <div class="qsx-header">
            <div class="qsx-header__left">
                <div class="qsx-header__icon">&#128295;</div>
                <div>
                    <div class="qs-title">Stock Modification Report</div>
                    <div class="qs-subtitle">Stock / Reports</div>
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
            <asp:HiddenField ID="hidExecutiveId" runat="server"></asp:HiddenField>
            <asp:HiddenField ID="hidExecutive" runat="server"></asp:HiddenField>
        </div>

        <div class="qrg-err">
            <asp:Label ID="lblErrMsg" runat="server" CssClass="error_msg"></asp:Label>
        </div>

        <!--Filter-->
        <div class="qs-card qs-gap qsx-filtercard">
            <div class="qs-section-hd"><div class="qs-section-hd__dot"></div>Filter</div>
            <div class="qs-card__body">
                <div class="qrg-fgrid" style="--qrg-cols:2; --qrg-fw:290px;">
                    <span class="qs-label">Date From</span>
                    <div class="qrg-date">
                        <input id="txtDateFrom" runat="server" class="txtbox_date" enabled="false" width="81px"
                            maxlength="50" borderwidth="1px" type="text" readonly="readOnly" tabindex="1" />
                        <button id="btndtfrm" type="reset" causesvalidation="false" class="btn" tabindex="2" title="Pick date">&#128197;</button>
                    </div>
                    <span class="qs-label">To</span>
                    <div class="qrg-date">
                        <input id="txtDateTo" runat="server" borderwidth="1px" maxlength="50" width="81px"
                            enabled="false" class="txtbox_date" type="text" readonly="readOnly" tabindex="3" />
                        <button class="btn" id="btnreqdt" type="reset" causesvalidation="false" tabindex="4" title="Pick date">&#128197;</button>
                    </div>

                    <span class="qs-label">Executive</span>
                    <div class="qrg-cust">
                        <usrctrl:SearchList ID="usrctrlExec" runat="server" MaxLength="50" UsrCtrlWidth="290"
                            ListHeight="170" DelayTime="250" ItemSelectedJsFn="fnExecutiveSelected();" ValidateJsFn="ValidateExecutive();"
                            WebServiceName="StockModificationService" WebFunctionName="fnGetExeData" UsrCtrlListWidth="290"
                            TabIndex="11"></usrctrl:SearchList>
                    </div>
                </div>
                <div class="qrg-actions">
                    <asp:Button runat="server" ID="btnSearch" CssClass="btn" Text="Search"
                        TabIndex="6" OnClientClick="return fnDatevalidate();"></asp:Button>
                    <asp:Button runat="server" ID="btnClear" CssClass="btn" Text="Clear" TabIndex="7"
                        OnClientClick="clearAll();"></asp:Button>
                </div>
            </div>
        </div>

        <!--Result-->
        <div class="qs-card qs-gap rx-rescard">
            <div class="qs-section-hd">
                <div class="qs-section-hd__dot"></div>Stock Modifications
                <div class="rx-export">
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
                    <asp:Button ID="btn_export" runat="server" Text="Export" CssClass="btn" TabIndex="10"
                        OnClientClick="return fnExport();" />
                </div>
            </div>
            <div class="qs-card__body rx-body">
                <dxwgv:ASPxGridView ID="gv_StockModification" AutoGenerateColumns="false" runat="server"
                    KeyFieldName="StockModificationID" DataSourceID="SqlDS_StockModification" Width="100%" CssClass="qfu-grid">
                    <Columns>
                        <dxwgv:GridViewDataColumn Caption="S.No" Width="35Px" VisibleIndex="1">
                            <HeaderStyle HorizontalAlign="Center" />
                            <CellStyle HorizontalAlign="Left">
                            </CellStyle>
                        </dxwgv:GridViewDataColumn>
                        <dxwgv:GridViewDataColumn Caption="V.No" Width="50Px" FieldName="VNo" VisibleIndex="2">
                            <HeaderStyle HorizontalAlign="Center" />
                            <CellStyle HorizontalAlign="Left">
                            </CellStyle>
                        </dxwgv:GridViewDataColumn>
                        <dxwgv:GridViewDataDateColumn Caption="Date" FieldName="Date" Width="75Px" VisibleIndex="3"
                            PropertiesDateEdit-DisplayFormatString="dd-MMM-yyyy" Settings-AllowAutoFilter="false">
                            <HeaderStyle HorizontalAlign="Center" />
                            <CellStyle HorizontalAlign="Left">
                            </CellStyle>
                        </dxwgv:GridViewDataDateColumn>
                        <dxwgv:GridViewDataColumn Caption="Executive Name" FieldName="Executive" Width="180Px"
                            VisibleIndex="4">
                            <HeaderStyle HorizontalAlign="Center" />
                            <CellStyle HorizontalAlign="Left">
                            </CellStyle>
                        </dxwgv:GridViewDataColumn>
                        <dxwgv:GridViewDataColumn Caption="Reference" FieldName="Reference" Width="135Px"
                            VisibleIndex="5">
                            <HeaderStyle HorizontalAlign="Center" />
                            <CellStyle HorizontalAlign="Left">
                            </CellStyle>
                        </dxwgv:GridViewDataColumn>
                        <dxwgv:GridViewDataDateColumn Caption="As On Date" FieldName="AsOnDate" Width="85Px"
                            VisibleIndex="6" PropertiesDateEdit-DisplayFormatString="dd-MMM-yyyy" Settings-AllowAutoFilter="False">
                            <HeaderStyle HorizontalAlign="Center" />
                            <CellStyle HorizontalAlign="Left">
                            </CellStyle>
                        </dxwgv:GridViewDataDateColumn>
                        <dxwgv:GridViewDataColumn Caption="StockPoint" FieldName="StockPoint" Width="155Px"
                            VisibleIndex="7">
                            <HeaderStyle HorizontalAlign="Center" />
                            <CellStyle HorizontalAlign="Left">
                            </CellStyle>
                        </dxwgv:GridViewDataColumn>
                        <dxwgv:GridViewDataColumn Caption="Purpose" FieldName="Purpose" Width="75Px" VisibleIndex="8">
                            <HeaderStyle HorizontalAlign="Center" />
                            <CellStyle HorizontalAlign="Left">
                            </CellStyle>
                        </dxwgv:GridViewDataColumn>
                        <dxwgv:GridViewDataColumn Caption="Narration" FieldName="Narration" Width="125Px"
                            VisibleIndex="9">
                            <HeaderStyle HorizontalAlign="Center" />
                            <CellStyle HorizontalAlign="Left">
                            </CellStyle>
                        </dxwgv:GridViewDataColumn>
                    </Columns>
                    <Templates>
                        <DetailRow>
                            <dxwgv:ASPxGridView ID="gv_StockModificationItem" AutoGenerateColumns="false" runat="server"
                                DataSourceID="SqlDS_StockModifItem" OnBeforePerformDataSelect="sb_StockModifItem"
                                Width="880px" CssClass="qfu-grid">
                                <Columns>
                                    <dxwgv:GridViewDataColumn Caption="Part Number" FieldName="PartNumber" Width="135Px"
                                        VisibleIndex="1">
                                        <HeaderStyle HorizontalAlign="Center" />
                                        <CellStyle HorizontalAlign="Left">
                                        </CellStyle>
                                    </dxwgv:GridViewDataColumn>
                                    <dxwgv:GridViewDataColumn Caption="Item Name" Width="520Px" FieldName="ItemName" VisibleIndex="2">
                                        <HeaderStyle HorizontalAlign="Center" />
                                        <CellStyle HorizontalAlign="Left">
                                        </CellStyle>
                                    </dxwgv:GridViewDataColumn>
                                    <dxwgv:GridViewDataColumn Caption="UOM" Width="50Px" FieldName="UOM" VisibleIndex="3">
                                        <HeaderStyle HorizontalAlign="Center" />
                                        <CellStyle HorizontalAlign="Left">
                                        </CellStyle>
                                    </dxwgv:GridViewDataColumn>
                                    <dxwgv:GridViewDataColumn Caption="Current Stock" Width="75Px" FieldName="CurrentStock"
                                        VisibleIndex="4">
                                        <HeaderStyle HorizontalAlign="Center" />
                                        <CellStyle HorizontalAlign="Right">
                                        </CellStyle>
                                    </dxwgv:GridViewDataColumn>
                                    <dxwgv:GridViewDataColumn Caption="Modify To" Width="70Px" FieldName="ModifyTo" VisibleIndex="5">
                                        <HeaderStyle HorizontalAlign="Center" />
                                        <CellStyle HorizontalAlign="Right">
                                        </CellStyle>
                                    </dxwgv:GridViewDataColumn>
                                    <dxwgv:GridViewDataColumn Caption="Modify Qty" Width="70Px" FieldName="ModQty" VisibleIndex="6">
                                        <HeaderStyle HorizontalAlign="Center" />
                                        <CellStyle HorizontalAlign="Right">
                                        </CellStyle>
                                    </dxwgv:GridViewDataColumn>
                                    <dxwgv:GridViewDataColumn Caption="Rate" Width="70Px" FieldName="Rate" VisibleIndex="7">
                                        <HeaderStyle HorizontalAlign="Center" />
                                        <CellStyle HorizontalAlign="Right">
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
                <dxwgv:ASPxGridViewExporter runat="server" ID="gvExp_StockModification" GridViewID="gv_StockModification">
                </dxwgv:ASPxGridViewExporter>
            </div>
        </div>
    </div>
    </div>

    <asp:SqlDataSource ID="SqlDS_StockModification" runat="server" SelectCommand="RP_10502_S_StockModification"
        SelectCommandType="StoredProcedure" ProviderName="System.Data.OleDb" ConnectionString="<%$ appSettings:ConnectionInfo %>"
        CancelSelectOnNullParameter="false">
        <SelectParameters>
            <asp:Parameter Name="FromDate" DbType="DateTime" />
            <asp:Parameter Name="ToDate" DbType="DateTime" />
            <asp:Parameter Name="ExecutiveID" DbType="int64" />
            <asp:SessionParameter Name="BranchId" DbType="int64" />
        </SelectParameters>
    </asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlDS_StockModifItem" runat="server" SelectCommand="RP_10503_S_StkModifItem"
        SelectCommandType="StoredProcedure" ProviderName="System.Data.OleDb" ConnectionString="<%$ appSettings:ConnectionInfo %>"
        CancelSelectOnNullParameter="false">
        <SelectParameters>
            <asp:Parameter Name="StockModificationID" DbType="int64" />
        </SelectParameters>
    </asp:SqlDataSource>
</asp:Content>
