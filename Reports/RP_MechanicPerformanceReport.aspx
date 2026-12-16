<%@ Page Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false" CodeFile="RP_MechanicPerformanceReport.aspx.vb" Inherits="Reports_RP_MechanicPerformanceReport" Title="Mechanic Performance Report" %>

<%@ Register Assembly="DevExpress.Web.v19.2" Namespace="DevExpress.Web"
    TagPrefix="dxe" %>
<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dxwgv" %>


<%@ Register TagPrefix="usrctrl" TagName="SearchList" Src="~/Usr_Ctrl/UsrCtrl_SearchListVer2.ascx" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script language='javascript' src="../js/RP_Date_RequestHandler.js" type="text/javascript"></script>
    <script language='javascript' src="../js/calendar.js" type="text/javascript"></script>
    <script language='javascript' src="../js/calendar-en.js" type="text/javascript"></script>
    <script language='javascript' src="../js/calendar-setup.js" type="text/javascript"></script>
    <script language='javascript' src="../js/calendar1.js" type="text/javascript"></script>
    <script language='javascript' src="../js/RP_DateCompare.js" type="text/javascript"></script>
    <script language="javascript" src="../js/RP_MechanicPerformanceReport.js" type="text/javascript">
    </script>

    <!-- Redesign: qsx header, Filter card laid out like the old page, Result card (Export in its heading)
         shown only while the code-behind makes the grid visible. Original markup:
         RP_MechanicPerformanceReport.aspx.bak_predesign. All control IDs unchanged. -->    <link rel="stylesheet" href="../css/quotation-page.css?v=1" />
    <link rel="stylesheet" href="../css/report-redesign.css?v=7" />
    <style type="text/css">
        /* report-redesign.css hides a filter card that has no PnlDateFilter panel; keep it visible.
           Search lists open over the cards below. */
        .qtn-app .qsx-filtercard { display: block !important; position: relative; z-index: 20; overflow: visible !important; }
        .qtn-app .qsx-filtercard .qs-card__body { overflow: visible !important; }
        .qtn-app .qrg-cust select[id$="lstitems"] { min-width: 300px; box-sizing: border-box; background: #fff; }
        .qtn-app .xr-hint { color: #dc2626; font-size: 11px; font-weight: 700; margin-top: -6px; }
        .qtn-app .xr-wide { grid-column: span 3; display: flex; align-items: center; gap: 6px; min-width: 0; }
        .qtn-app .xr-wide > :first-child { flex: 1 1 auto; min-width: 0; }
        .qtn-app .xr-wide input.btn { height: 30px; padding: 0 10px; border-radius: 6px; flex: 0 0 auto; }
        /* Crystal report: centred in its card, scrolls sideways if wider than the card. */
        .qtn-app .qrg-crystal { display: flex; flex-direction: column; align-items: safe center; overflow-x: auto; }        .qtn-app .mpr-grid.qrg-fgrid { grid-template-columns: max-content 160px max-content 160px max-content 180px; }
        .qtn-app .mpr-grid select.txtbox { width: 100% !important; }
        /* Result card: shown only while the grid is rendered (the code-behind sets Visible=False with no data). */
        .qtn-app .mpr-rescard:not(:has([id$="gvwMechanicPerformanceReportMaster"])) { display: none; }
        .qtn-app .mpr-rescard .qs-section-hd { display: flex; align-items: center; }
        .qtn-app .mpr-export { margin-left: auto; display: flex; align-items: center; text-transform: none; letter-spacing: 0; }
        .qtn-app .mpr-export .dxbButton, .qtn-app .mpr-export .dxbButton_Office2003Blue { height: 24px; border-radius: 6px; background: #fff !important; background-image: none !important;
            color: #2563eb !important; border: 1.5px solid #bfd3f6 !important; font-weight: 600; }
        .qtn-app .mpr-body { overflow-x: auto; }
        .qtn-app .mpr-body > [id$="gvwMechanicPerformanceReportMaster"] { margin-left: auto !important; margin-right: auto !important; }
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
                <div class="qsx-header__icon">&#128119;</div>
                <div>
                    <div class="qs-title">Mechanic Performance Report</div>
                    <div class="qs-subtitle">Services / Reports</div>
                </div>
            </div>
        </div>
        <div style="display: none;">
            <asp:HiddenField ID="hidMechanicName" runat="server" />
            <asp:HiddenField ID="hidMechanic" runat="server" />
            <asp:HiddenField ID="hidFinStartDate" runat="server" />
            <asp:HiddenField ID="hidFinEndDate" runat="server" />
            <asp:HiddenField ID="hidDefaultEndDate" runat="server" />
            <asp:HiddenField ID="hid_Date" runat="server" />
            <asp:HiddenField ID="hidCurrDt" runat="server" />
        </div>

        <div class="qrg-err">
            <asp:Label ID="lblErrMsg" runat="server" CssClass="error_msg"></asp:Label>
        </div>
        <!--Filter-->
        <div class="qs-card qs-gap qsx-filtercard">
            <div class="qs-section-hd"><div class="qs-section-hd__dot"></div>Filter</div>
            <div class="qs-card__body">                <div class="qrg-fgrid mpr-grid">
                    <span class="qs-label">Completed Date From</span>
                    <div class="qrg-date">
                        <input id="txtDtFrom" runat="server" maxlength="50" enabled="false" class="txtbox_date" type="text" readonly="readOnly" tabindex="1" />
                        <button id="btnDtFrom" type="reset" causesvalidation="false" class="btn" tabindex="2" title="Pick date">&#128197;</button>
                    </div>
                    <span class="qs-label">To</span>
                    <div class="qrg-date">
                        <input id="txtDtTo" runat="server" maxlength="50" enabled="false" class="txtbox_date" type="text" readonly="readOnly" tabindex="3" />
                        <button id="btnDtTo" type="reset" causesvalidation="false" class="btn" tabindex="4" title="Pick date">&#128197;</button>
                    </div>
                    <span class="qs-label">Branch</span>
                    <div>
                        <asp:DropDownList ID="ddBranch" CssClass="txtbox" runat="server" TabIndex="5"></asp:DropDownList>
                    </div>

                    <span class="qs-label">Mechanic</span>
                    <div class="qrg-cust">
                        <usrctrl:SearchList ID="usrctrlMechanic" UsrCtrlWidth="160" runat="server" ItemSelectedJsFn="fnExcutiveSelected();" TextOnChangeJSFn="fnCustomerClear();" UsrCtrlMaxLength="50" UsrCtrlListWidth="300" ListHeight="200" WebServiceName="SearchList" WebFunctionName="fnAllBranchExecutives" TabIndex="6"></usrctrl:SearchList>
                    </div>
                    <span class="qs-label">InvDate From</span>
                    <div class="qrg-date">
                        <input id="txtInvDateFrom" runat="server" maxlength="50" enabled="false" class="txtbox_date" type="text" readonly="readOnly" tabindex="6" />
                        <button id="btnInvDtFrom" type="reset" causesvalidation="false" class="btn" tabindex="7" title="Pick date">&#128197;</button>
                    </div>
                    <span class="qs-label">InvDate To</span>
                    <div class="qrg-date">
                        <input id="txtInvDateTo" runat="server" maxlength="50" enabled="false" class="txtbox_date" type="text" readonly="readOnly" tabindex="8" />
                        <button id="btnInvDtTo" type="reset" causesvalidation="false" class="btn" tabindex="9" title="Pick date">&#128197;</button>
                    </div>
                </div>
                <div class="qrg-actions">
                    <asp:Button runat="server" ID="btnSearch" CssClass="btn" Text="Search" TabIndex="7" OnClientClick="return fnvalidate();"></asp:Button>
                    <asp:Button runat="server" ID="btnClear" CssClass="btn" Text="Clear" TabIndex="8"></asp:Button>
                </div>
            </div>
        </div>

        <!--Result-->
        <div class="qs-card qs-gap mpr-rescard">
            <div class="qs-section-hd">
                <div class="qs-section-hd__dot"></div>Result
                <div class="mpr-export">
                    <dxe:ASPxButton ID="btnExport" runat="server" HorizontalAlign="Center" Text="Export" TabIndex="9" AutoPostBack="true">
                    </dxe:ASPxButton>
                </div>
            </div>
            <div class="qs-card__body mpr-body">                <dxwgv:ASPxGridView ID="gvwMechanicPerformanceReportMaster" runat="server" AutoGenerateColumns="false" Width="1150" ClientInstanceName="gvwMechanicPerformanceReportMaster" KeyFieldName="Completed_ExecutiveID" CssClass="qfu-grid">
                    <Columns>
                        <%--        <dxwgv:GridViewDataColumn Caption ="S.No" Visible ="true" VisibleIndex="0" Width ="30px">
        <HeaderStyle HorizontalAlign ="center" />
        <CellStyle HorizontalAlign ="Center" >
        </CellStyle>
        </dxwgv:GridViewDataColumn>--%>
                        <dxwgv:GridViewDataColumn FieldName="Mechanic" Caption="Mechanic" Visible="true" VisibleIndex="0" Width="100">
                            <HeaderStyle HorizontalAlign="Center" />
                            <CellStyle HorizontalAlign="Left">
                            </CellStyle>
                        </dxwgv:GridViewDataColumn>
                        <dxwgv:GridViewDataColumn FieldName="Completed_ExecutiveID" Caption="Completed_ExecutiveID" Visible="false" VisibleIndex="1" Width="100">
                            <HeaderStyle HorizontalAlign="Center" />
                            <CellStyle HorizontalAlign="Left">
                            </CellStyle>
                        </dxwgv:GridViewDataColumn>
                        <dxwgv:GridViewDataColumn FieldName="#JobsCompleted" Caption="#Job Completed" Visible="true" VisibleIndex="2" Width="120">
                            <HeaderStyle HorizontalAlign="Center" />
                            <CellStyle HorizontalAlign="Center">
                            </CellStyle>
                        </dxwgv:GridViewDataColumn>
                        <dxwgv:GridViewDataColumn FieldName="T.Labour Amt" Caption="T.Labour Amount" Visible="true" VisibleIndex="3" Width="140">
                            <HeaderStyle HorizontalAlign="Center" />
                            <CellStyle HorizontalAlign="Right">
                            </CellStyle>
                        </dxwgv:GridViewDataColumn>
                        <dxwgv:GridViewDataColumn FieldName="T.Spare Amt" Caption="T.Spare Amount" Visible="true" VisibleIndex="4" Width="120">
                            <HeaderStyle HorizontalAlign="Center" />
                            <CellStyle HorizontalAlign="Right">
                            </CellStyle>
                        </dxwgv:GridViewDataColumn>
                        <dxwgv:GridViewDataColumn FieldName="Grand Total" Caption="Grand Total Amount" Visible="true" VisibleIndex="5" Width="100">
                            <HeaderStyle HorizontalAlign="Center" />
                            <CellStyle HorizontalAlign="Right">
                            </CellStyle>
                        </dxwgv:GridViewDataColumn>

                    </Columns>
                    <SettingsBehavior ColumnResizeMode="Control" />
                    <Settings ShowFooter="True" ShowFilterBar="Visible" ShowFilterRowMenu="True" ShowFilterRow="True" ShowGroupPanel="True" ShowHeaderFilterButton="True" />
                    <SettingsDetail ShowDetailRow="true" AllowOnlyOneMasterRowExpanded="true" ExportMode="All" />
                    <Templates>
                        <DetailRow>
                            <dxwgv:ASPxGridView ID="gvwMechanicPerformanceReport" runat="server" AutoGenerateColumns="false" Width="500" CssClass="qfu-grid" OnBeforePerformDataSelect="gvwMechanicPerformanceReport_BeforePerformDataSelect">
                                <Columns>

                                    <dxwgv:GridViewDataColumn FieldName="JobID" Caption="JobID" Visible="false" VisibleIndex="0" Width="130Px">
                                        <HeaderStyle HorizontalAlign="Center" />
                                        <CellStyle HorizontalAlign="Left">
                                        </CellStyle>
                                    </dxwgv:GridViewDataColumn>
                                    <dxwgv:GridViewDataColumn FieldName="Mechanic" Caption="Mechanic" Visible="true" VisibleIndex="1" Width="70Px">
                                        <HeaderStyle HorizontalAlign="Center" />
                                        <CellStyle HorizontalAlign="left">
                                        </CellStyle>
                                    </dxwgv:GridViewDataColumn>
                                    <dxwgv:GridViewDataColumn FieldName="Branch" Caption="Branch" Visible="true" VisibleIndex="2" Width="60Px">
                                        <HeaderStyle HorizontalAlign="Center" />
                                        <CellStyle HorizontalAlign="Left">
                                        </CellStyle>
                                    </dxwgv:GridViewDataColumn>
                                    <dxwgv:GridViewDataColumn FieldName="JobNo" Caption="Job No" Visible="true" VisibleIndex="3" Width="60Px">
                                        <HeaderStyle HorizontalAlign="Center" />
                                        <CellStyle HorizontalAlign="Center">
                                        </CellStyle>
                                    </dxwgv:GridViewDataColumn>
                                    <dxwgv:GridViewDataDateColumn FieldName="JobDate" Caption="Job Date" Visible="true" VisibleIndex="4" Width="80Px" Settings-AllowAutoFilter="False">
                                        <HeaderStyle HorizontalAlign="Center" />
                                        <CellStyle HorizontalAlign="Center">
                                        </CellStyle>
                                    </dxwgv:GridViewDataDateColumn>
                                    <dxwgv:GridViewDataDateColumn FieldName="CompletedOn" Caption="Completed Date" Visible="true" VisibleIndex="5" Width="120Px" Settings-AllowAutoFilter="False">
                                        <HeaderStyle HorizontalAlign="Center" />
                                        <CellStyle HorizontalAlign="Center">
                                        </CellStyle>
                                    </dxwgv:GridViewDataDateColumn>
                                    <dxwgv:GridViewDataColumn FieldName="CustomerName" Caption="Customer" Visible="true" VisibleIndex="6" Width="120Px">
                                        <HeaderStyle HorizontalAlign="Center" />
                                        <CellStyle HorizontalAlign="Left">
                                        </CellStyle>
                                    </dxwgv:GridViewDataColumn>
                                    <dxwgv:GridViewDataColumn FieldName="Machine" Caption="Machine" Visible="true" VisibleIndex="7" Width="120Px">
                                        <HeaderStyle HorizontalAlign="Center" />
                                        <CellStyle HorizontalAlign="left">
                                        </CellStyle>
                                    </dxwgv:GridViewDataColumn>
                                    <dxwgv:GridViewDataColumn FieldName="LabourAmt" Caption="Labour Amt" Visible="true" VisibleIndex="8" Width="90Px">
                                        <HeaderStyle HorizontalAlign="Center" />
                                        <CellStyle HorizontalAlign="right">
                                        </CellStyle>
                                    </dxwgv:GridViewDataColumn>
                                    <dxwgv:GridViewDataColumn FieldName="SpareAmt" Caption="Spare Amt" Visible="true" VisibleIndex="9" Width="80Px">
                                        <HeaderStyle HorizontalAlign="Center" />
                                        <CellStyle HorizontalAlign="right">
                                        </CellStyle>
                                    </dxwgv:GridViewDataColumn>
                                    <dxwgv:GridViewDataColumn FieldName="TotalAmt" Caption="Total Amt" Visible="true" VisibleIndex="10" Width="80Px">
                                        <HeaderStyle HorizontalAlign="Center" />
                                        <CellStyle HorizontalAlign="right">
                                        </CellStyle>
                                    </dxwgv:GridViewDataColumn>
                                    <dxwgv:GridViewDataColumn FieldName="Supervisor" Caption="Supervisor" Visible="true" VisibleIndex="11" Width="80Px">
                                        <HeaderStyle HorizontalAlign="Center" />
                                        <CellStyle HorizontalAlign="Left">
                                        </CellStyle>
                                    </dxwgv:GridViewDataColumn>
                                    <dxwgv:GridViewDataColumn FieldName="InvNo" Caption="Inv No" Visible="true" VisibleIndex="12" Width="70Px">
                                        <HeaderStyle HorizontalAlign="Center" />
                                        <CellStyle HorizontalAlign="Left">
                                        </CellStyle>
                                    </dxwgv:GridViewDataColumn>
                                    <dxwgv:GridViewDataDateColumn FieldName="InvDate" Caption="Inv Date" Visible="true" VisibleIndex="13" Width="85Px" Settings-AllowAutoFilter="false">
                                        <HeaderStyle HorizontalAlign="Center" />
                                        <CellStyle HorizontalAlign="Center">
                                        </CellStyle>
                                    </dxwgv:GridViewDataDateColumn>
                                    <dxwgv:GridViewDataColumn FieldName="Delivered" Caption="Delivered" Visible="true" VisibleIndex="14" Width="70Px">
                                        <HeaderStyle HorizontalAlign="Center" />
                                        <CellStyle HorizontalAlign="Left">
                                        </CellStyle>
                                    </dxwgv:GridViewDataColumn>
                                </Columns>
                                <SettingsDetail IsDetailGrid="true" />
                                <Settings ShowFooter="True" ShowHeaderFilterButton="True" />
                                <SettingsBehavior ColumnResizeMode="Control" />
                            </dxwgv:ASPxGridView>
                        </DetailRow>
                    </Templates>
                </dxwgv:ASPxGridView>
                <dxwgv:ASPxGridViewExporter ID="gweMachanicPerformanceReport" GridViewID="gvwMechanicPerformanceReportMaster" runat="server">
                </dxwgv:ASPxGridViewExporter>
            </div>
        </div>
    </div>
    </div>
</asp:Content>