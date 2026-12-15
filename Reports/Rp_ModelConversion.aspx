<%@ Page Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false"
    CodeFile="Rp_ModelConversion.aspx.vb" Inherits="Reports_Rp_ModelConversion" Title="Untitled Page" %>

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
    <script language='javascript' src="../js/RP_DateCompare.js" type="text/javascript"></script>
    <script language='javascript' src="../js/ideavalidation.js" type="text/javascript"></script>
    <script language='javascript' src="../js/ModelConversion.js" type="text/javascript"></script>

    <!-- Redesign: same look as Reports/RP_StockRequest_Register.aspx (qsx header, Filter card,
         Result card with the Export controls in its heading, grids in the shared qfu-grid skin).
         Original markup: RP_ModelConversion.aspx.bak_predesign. All control IDs unchanged. -->
    <link rel="stylesheet" href="../css/quotation-page.css?v=1" />
    <link rel="stylesheet" href="../css/report-redesign.css?v=7" />
    <style type="text/css">
        /* report-redesign.css hides a filter card that has no PnlDateFilter panel; keep it visible.
           Search lists drop down over the Result card instead of being clipped. */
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

    <asp:ScriptManager ID="ScriptManager1" EnablePartialRendering="true" runat="server">
        <services>
            <asp:ServiceReference Path="../WebService/SearchList.asmx"></asp:ServiceReference>
        </services>
    </asp:ScriptManager>

    <div id="qsxFitRoot">
    <div class="qsx-page qtn-app">
        <div class="qsx-header">
            <div class="qsx-header__left">
                <div class="qsx-header__icon">&#128260;</div>
                <div>
                    <div class="qs-title">Item Conversion Report</div>
                    <div class="qs-subtitle">Stock / Reports</div>
                </div>
            </div>
        </div>

        <div style="display: none;">
            <asp:HiddenField ID="hidCurrDt" runat="server" EnableViewState="false"></asp:HiddenField>
            <asp:HiddenField ID="hidSrcName" runat="server"></asp:HiddenField>
            <asp:HiddenField ID="hidSrcId" runat="server" EnableViewState="false"></asp:HiddenField>
            <asp:HiddenField ID="hidInchargeId" runat="server"></asp:HiddenField>
            <asp:HiddenField ID="hidInchargeName" runat="server"></asp:HiddenField>
            <asp:HiddenField ID="HidDesName" runat="server"></asp:HiddenField>
            <asp:HiddenField ID="HidDesId" runat="server"></asp:HiddenField>
            <asp:HiddenField ID="hidFromDate" runat="server"></asp:HiddenField>
            <asp:HiddenField ID="hidToDate" runat="server"></asp:HiddenField>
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
                            maxlength="50" borderwidth="1px" type="text" readonly="readOnly" />
                        <button id="btndtfrm" type="reset" causesvalidation="false" class="btn" title="Pick date">&#128197;</button>
                    </div>
                    <span class="qs-label">To Date</span>
                    <div class="qrg-date">
                        <input id="txtDateTo" runat="server" borderwidth="1px" maxlength="50" width="81px"
                            enabled="false" class="txtbox_date" type="text" readonly="readOnly" />
                        <button id="btnreqdt" type="reset" causesvalidation="false" class="btn" title="Pick date">&#128197;</button>
                    </div>

                    <span class="qs-label">Incharge</span>
                    <div class="qrg-cust">
                        <usrctrl:SearchList ID="usrctrlIncharge" runat="server" MaxLength="50" UsrCtrlWidth="290"
                            ListHeight="170" DelayTime="250" WebFunctionName="fnExecutives" WebServiceName="SearchList"
                            UsrCtrlListWidth="290" TabIndex="7" ItemSelectedJsFn="fnIncharge();" ValidateJsFn="fnInchargeValid();"></usrctrl:SearchList>
                    </div>
                    <span class="qs-label">Branch</span>
                    <div>
                        <asp:DropDownList ID="cboBranch" runat="server" CssClass="txtbox" TabIndex="1">
                        </asp:DropDownList>
                    </div>

                    <span class="qs-label">S.PartNumber</span>
                    <div class="qrg-cust">
                        <usrctrl:SearchList ID="usrctrlSItemName" runat="server" MaxLength="50" UsrCtrlWidth="290"
                            ListHeight="170" DelayTime="250" WebServiceName="SearchList" WebFunctionName="GetItemData" ItemSelectedJsFn="fnItemSelectedsrc();"
                            UsrCtrlListWidth="290" TabIndex="7" ValidateJsFn="fnPartNumberValidate();"></usrctrl:SearchList>
                    </div>
                    <span class="qs-label">D.PartNumber</span>
                    <div class="qrg-cust">
                        <usrctrl:SearchList ID="usrctrlDItemName" runat="server" MaxLength="50" UsrCtrlWidth="290"
                            ListHeight="170" DelayTime="250" WebServiceName="SearchList" WebFunctionName="GetItemData"
                            UsrCtrlListWidth="290" TabIndex="7" ItemSelectedJsFn="fnItemSelectedDes();" ValidateJsFn="fnPartNumberDS();"></usrctrl:SearchList>
                    </div>
                </div>
                <div class="qrg-actions">
                    <asp:Button ID="btnSearch" CssClass="btn" runat="server" Text="Search" OnClientClick="return fnDtValidate();"></asp:Button>
                    <asp:Button runat="server" CssClass="btn" ID="btnClear" Text="Clear" UseSubmitBehavior="False"></asp:Button>
                </div>
            </div>
        </div>

        <!--Result-->
        <div class="qs-card qs-gap rx-rescard">
            <div class="qs-section-hd">
                <div class="qs-section-hd__dot"></div>Item Conversions
                <div class="rx-export">
                    <asp:Label ID="lblEMode" runat="server" Text="Export Mode"></asp:Label>
                    <asp:DropDownList ID="cboEMode" runat="server" CssClass="txtbox">
                        <asp:ListItem Value="0">Master</asp:ListItem>
                        <asp:ListItem Value="1">Master &amp; Detail</asp:ListItem>
                    </asp:DropDownList>
                    <asp:Label ID="lblEType" runat="server" Text="Export Type"></asp:Label>
                    <asp:DropDownList ID="cboExport" runat="server" CssClass="txtbox">
                        <asp:ListItem Text="Select" Value="-1"></asp:ListItem>
                        <asp:ListItem Text="Csv" Value="1"></asp:ListItem>
                        <asp:ListItem Text="Pdf" Value="2"></asp:ListItem>
                        <asp:ListItem Text="Xls" Value="3"></asp:ListItem>
                        <asp:ListItem Text="Rtf" Value="4"></asp:ListItem>
                    </asp:DropDownList>
                    <asp:Button ID="btn_Export" TabIndex="8" runat="server" CssClass="btn" Text="Export"
                        OnClick="btn_Export_Click"></asp:Button>
                </div>
            </div>
            <div class="qs-card__body rx-body">
                <dxwgv:ASPxGridView ID="Grd_ModelConversionMas" KeyFieldName="ItemConversionID" runat="server"
                    Width="100%" Visible="true" DataSourceID="SqlDs_ModelConvMas" AutoGenerateColumns="false" CssClass="qfu-grid">
                    <Columns>
                        <dxwgv:GridViewDataColumn Caption="S.No" FieldName="SNo" Width="50">
                        </dxwgv:GridViewDataColumn>
                        <dxwgv:GridViewDataTextColumn FieldName="VNO" Caption="V.No" Width="60">
                            <CellStyle HorizontalAlign="Center">
                            </CellStyle>
                            <DataItemTemplate>
                                <asp:HyperLink ID="HL_Vno" runat="Server" Text='<%#Eval("VNO")%>' Target="_blank">
                                </asp:HyperLink>
                            </DataItemTemplate>
                        </dxwgv:GridViewDataTextColumn>
                        <dxwgv:GridViewDataDateColumn Caption="Date" FieldName="Date" Width="90" PropertiesDateEdit-DisplayFormatString="dd-MMM-yyyy" Settings-AllowAutoFilter="false">
                        </dxwgv:GridViewDataDateColumn>
                        <dxwgv:GridViewDataColumn Caption="Stock Point" FieldName="StockPoint" Width="150">
                        </dxwgv:GridViewDataColumn>
                        <dxwgv:GridViewDataColumn Caption="Incharge" FieldName="Incharge" Width="100">
                        </dxwgv:GridViewDataColumn>
                        <dxwgv:GridViewDataColumn Caption="S.PartNumber" FieldName="SrcName" Width="100">
                        </dxwgv:GridViewDataColumn>
                        <dxwgv:GridViewDataColumn Caption="S.Qty" FieldName="SrcQty" Width="80">
                            <CellStyle HorizontalAlign="Right">
                            </CellStyle>
                        </dxwgv:GridViewDataColumn>
                        <dxwgv:GridViewDataColumn Caption="S.Value" FieldName="SrcValue" Width="100">
                            <CellStyle HorizontalAlign="Right">
                            </CellStyle>
                        </dxwgv:GridViewDataColumn>
                        <dxwgv:GridViewDataColumn Caption="D.PartNumber" FieldName="DesName" Width="100">
                        </dxwgv:GridViewDataColumn>
                        <dxwgv:GridViewDataColumn Caption="D.Qty" FieldName="DesQty" Width="60">
                            <CellStyle HorizontalAlign="Right">
                            </CellStyle>
                        </dxwgv:GridViewDataColumn>
                        <dxwgv:GridViewDataColumn Caption="D.Value" FieldName="DesValue" Width="80">
                            <CellStyle HorizontalAlign="Right">
                            </CellStyle>
                        </dxwgv:GridViewDataColumn>
                        <dxwgv:GridViewDataColumn Caption="Purpose" FieldName="Purpose" Width="80">
                        </dxwgv:GridViewDataColumn>
                        <dxwgv:GridViewDataColumn Caption="Remarks" FieldName="Remarks" Width="100">
                        </dxwgv:GridViewDataColumn>
                    </Columns>
                    <Templates>
                        <DetailRow>
                            <dxwgv:ASPxGridView ID="Grd_ModelConvDetail" runat="server" Visible="true" Width="900" OnBeforePerformDataSelect="OnBfDSConvDetail"
                                OnCustomColumnDisplayText="sb_DetailRecorNo" AutoGenerateColumns="false" CssClass="qfu-grid">
                                <Columns>
                                    <dxwgv:GridViewDataColumn Caption="S.No" Width="60">
                                    </dxwgv:GridViewDataColumn>
                                    <dxwgv:GridViewDataColumn Caption="Action Type" FieldName="ActionType" Width="100">
                                    </dxwgv:GridViewDataColumn>
                                    <dxwgv:GridViewDataColumn Caption="Part Number" FieldName="PartNumber" Width="100">
                                    </dxwgv:GridViewDataColumn>
                                    <dxwgv:GridViewDataColumn Caption="Item Name" FieldName="ItemName" Width="120">
                                    </dxwgv:GridViewDataColumn>
                                    <dxwgv:GridViewDataColumn Caption="UOM" FieldName="UOM" Width="50">
                                    </dxwgv:GridViewDataColumn>
                                    <dxwgv:GridViewDataColumn Caption="Cost" FieldName="CostPrice" Width="100">
                                    </dxwgv:GridViewDataColumn>
                                    <dxwgv:GridViewDataColumn Caption="Qty" FieldName="Quantity" Width="100">
                                        <CellStyle HorizontalAlign="Right">
                                        </CellStyle>
                                    </dxwgv:GridViewDataColumn>
                                    <dxwgv:GridViewDataColumn Caption="Value" FieldName="Value" Width="100">
                                        <CellStyle HorizontalAlign="Right">
                                        </CellStyle>
                                    </dxwgv:GridViewDataColumn>
                                </Columns>
                                <SettingsBehavior ColumnResizeMode="Control" />
                            </dxwgv:ASPxGridView>
                        </DetailRow>
                    </Templates>
                    <Settings ShowFilterBar="Visible" ShowFilterRow="true" ShowFilterRowMenu="true" ShowHeaderFilterButton="true" />
                    <SettingsDetail ShowDetailRow="true" />
                    <SettingsBehavior ColumnResizeMode="Control" />
                </dxwgv:ASPxGridView>
                <dxwgv:ASPxGridViewExporter ID="gvexport_ModelConv" GridViewID="Grd_ModelConversionMas" runat="server">
                </dxwgv:ASPxGridViewExporter>
            </div>
        </div>
    </div>
    </div>

    <asp:SqlDataSource ID="SqlDs_ModelConvMas" runat="server" SelectCommand="Rp_S_ModelConversion_Master"
        SelectCommandType="StoredProcedure" ConnectionString="<%$appSettings:ConnectionInfo %>"
        ProviderName="System.Data.OleDb" CancelSelectOnNullParameter="false">
        <SelectParameters>
            <asp:Parameter Name="FromDate" DbType="datetime" />
            <asp:Parameter Name="ToDate" DbType="datetime" />
            <asp:Parameter Name="Incharge" DbType="int64" />
            <asp:Parameter Name="Branch" DbType="int64" />
            <asp:Parameter Name="SrcId" DbType="int64" />
            <asp:Parameter Name="DesID" DbType="int64" />
        </SelectParameters>
    </asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlDS_ModelConvDet" runat="server" SelectCommand="RP_S_ModelConversion_Detail"
        SelectCommandType="StoredProcedure" ConnectionString="<%$appSettings:ConnectionInfo %>"
        ProviderName="System.Data.OleDb">
        <SelectParameters>
            <asp:Parameter Name="ItemConversionId" DbType="int64" />
        </SelectParameters>
    </asp:SqlDataSource>
</asp:Content>
