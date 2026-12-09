<%@ Page Title="" Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false"
    CodeFile="RP_TaxReportOutput.aspx.vb" Inherits="RP_TaxReportOutput" %>  

<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dxwgv" %>

<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dxe" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <script language="javascript" type="text/javascript" src="../js/RP_Date_RequestHandler.js"></script>

    <script language="javascript" type="text/javascript" src="../js/Grid_TaxReportOutput.js"></script>

    <script language='javascript' src="../js/calendar.js" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar-en.js" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar-setup.js" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar1.js" type="text/javascript"></script>

    <!-- Redesign: same look as Reports/Rp_vatPercentReport.aspx (VAT Annexure-A1).
         Original markup: RP_TaxReportOutput.aspx.bak_predesign. All control IDs unchanged. -->
    <link rel="stylesheet" href="../css/quotation-page.css?v=1" />
    <link rel="stylesheet" href="../css/report-redesign.css?v=7" />
    <style type="text/css">
        /* report-redesign.css hides a filter card that has no PnlDateFilter panel (that's
           how the Filter checkbox works on other pages). This page has neither, so keep
           the card visible. */
        .qtn-app .qsx-filtercard { display: block !important; }
        /* Grid panel: full card width (pnlGrid isn't covered by report-redesign.css). */
        .qtn-app div[id$="pnlGrid"] { display: block !important; width: 100% !important; }
        /* Export button: report-redesign.css styles "btn_Export"; this page's button is btnPdfExports. */
        .qtn-app .qrg-tools input[id$="btnPdfExports"] {
            height: 26px; padding: 0 16px; border: 0 !important; border-radius: 13px;
            background: #ffb547 !important; background-image: none !important; color: #2a1a00 !important;
            font-weight: 600; font-size: 13px; cursor: pointer; box-shadow: 0 1px 3px rgba(0,0,0,.2); width: auto !important;
        }
        .qtn-app .qrg-tools input[id$="btnPdfExports"]:hover { background: #ffc66e !important; }
    </style>
    <asp:ScriptManager ID="ScriptManager1" EnablePartialRendering="true" runat="server">
        <Services>
        </Services>
    </asp:ScriptManager>

    <div id="qsxFitRoot">
    <div class="qsx-page qtn-app">
        <%-- Blue page header. The Export controls (were at the bottom) live here. --%>
        <div class="qsx-header">
            <div class="qsx-header__left">
                <div class="qsx-header__icon">&#129534;</div>
                <div>
                    <div class="qs-title">VAT Annexure-A2</div>
                    <div class="qs-subtitle">Tax / Reports</div>
                </div>
            </div>
            <div class="qsx-header__right">
                <div class="qrg-tools">
                    <asp:Label ID="lbl_export" runat="server" Text="Export Type"></asp:Label>
                    <asp:DropDownList ID="ddl_ExpFormat" runat="server" CssClass="txtbox" Width="125" TabIndex="7">
                        <asp:ListItem Value="0" Text="--Select--"></asp:ListItem>
                        <asp:ListItem Value="1" Text="PDF"></asp:ListItem>
                        <asp:ListItem Value="2" Text="XLS"></asp:ListItem>
                        <asp:ListItem Value="3" Text="RTF"></asp:ListItem>
                        <asp:ListItem Value="4" Text="CSV"></asp:ListItem>
                    </asp:DropDownList>
                    <asp:Button ID="btnPdfExports" runat="server" Text="Export" CssClass="btn" TabIndex="8" />
                </div>
            </div>
        </div>

    <table border="0" cellpadding="0" cellspacing="0" width="100%" align="center" class="bor_table qsx-maintable">
        <tr style="display: none;">
            <td class="head">VAT Annexure-A2</td>
        </tr>
        <tr>
            <td>
                <asp:HiddenField ID="hidButtunStatus" runat="server" />
            </td>
        </tr>
        <!--Filter-->
        <tr>
            <td>
                <div class="qrg-err">
                    <asp:Label runat="server" ID="lblErrMsg" CssClass="error_msg"></asp:Label>
                </div>
                <div class="qs-card qs-gap qsx-filtercard">
                    <div class="qs-section-hd"><div class="qs-section-hd__dot"></div>Filter</div>
                    <div class="qs-card__body">
                        <div class="qrg-fgrid">
                            <span class="qs-label">Date From</span>
                            <div class="qrg-date">
                                <input id="txtDateFrom" runat="server" class="txtbox_date" enabled="false" width="90px"
                                    maxlength="50" borderwidth="1px" type="text" readonly="readOnly" />
                                <button id="btnDtFrom" type="reset" causesvalidation="false" class="btn" tabindex="1" title="Pick date">&#128197;</button>
                            </div>
                            <span class="qs-label">Date To</span>
                            <div class="qrg-date">
                                <input id="txtDateTo" runat="server" class="txtbox_date" enabled="false" width="90px"
                                    maxlength="50" borderwidth="1px" type="text" readonly="readOnly" />
                                <button id="btnDtTo" type="reset" causesvalidation="false" class="btn" tabindex="2" title="Pick date">&#128197;</button>
                            </div>
                            <span class="qs-label">Tax Area</span>
                            <div>
                                <asp:DropDownList ID="ddl_taxarea" runat="server" CssClass="txtbox" Width="274" TabIndex="3">
                                </asp:DropDownList>
                            </div>
                            <span class="qs-label">Branch</span>
                            <div>
                                <asp:DropDownList ID="cboBranch" runat="server" CssClass="txtbox" Width="274" TabIndex="4">
                                </asp:DropDownList>
                            </div>
                        </div>
                        <div class="qrg-actions">
                            <asp:Button ID="btnSearch" OnClientClick="return btnSearch_Click();" CssClass="btn"
                                runat="server" Text="Search" Width="55" TabIndex="5"></asp:Button>
                            <asp:Button ID="btnClear" OnClientClick="buttonStatus(2);" CssClass="btn" runat="server"
                                Text="Clear" Width="55" TabIndex="6"></asp:Button>
                        </div>
                    </div>
                </div>
            </td>
        </tr>
        <!--Report-->
        <tr>
            <td>
                <div class="qs-card qs-gap">
                    <div class="qs-section-hd"><div class="qs-section-hd__dot"></div>Sales Details</div>
                    <div class="qs-card__body" id="qsxRepBody">
                            <asp:Panel ID="pnlGrid" runat="server">
                                <dxwgv:ASPxGridView ID="gvwTaxReportOutput" runat="server" AutoGenerateColumns="false"
                                    KeyFieldName="saleID" SettingsPager-PageSize="15" ClientInstanceName="gvwSalesInvoice"
                                    Width="100%" CssClass="qfu-grid">
                                    <Columns>
                                        <dxwgv:GridViewDataTextColumn Caption="serial_no" VisibleIndex="0" Width="100" UnboundType="String">
                                            <HeaderStyle HorizontalAlign="Center" />
                                            <CellStyle HorizontalAlign="Center">
                                            </CellStyle>
                                        </dxwgv:GridViewDataTextColumn>
                                        <dxwgv:GridViewDataColumn FieldName="Name_of_buyer" Caption="Name_of_buyer" VisibleIndex="1"
                                            Width="150">
                                            <HeaderStyle HorizontalAlign="Center" />
                                            <CellStyle HorizontalAlign="Left">
                                            </CellStyle>
                                        </dxwgv:GridViewDataColumn>
                                        <dxwgv:GridViewDataDateColumn FieldName="Buyer_TIN" Caption="Buyer_TIN" VisibleIndex="2"
                                            Width="150">
                                            <HeaderStyle HorizontalAlign="Center" />
                                            <CellStyle HorizontalAlign="Left">
                                            </CellStyle>
                                        </dxwgv:GridViewDataDateColumn>
                                        <dxwgv:GridViewDataColumn FieldName="commodity_code" Caption="commodity_code" VisibleIndex="3"
                                            Width="150">
                                            <HeaderStyle HorizontalAlign="Center" />
                                            <CellStyle HorizontalAlign="Left">
                                            </CellStyle>
                                        </dxwgv:GridViewDataColumn>
                                        <dxwgv:GridViewDataColumn FieldName="Invoice_No" Caption="Invoice_No" VisibleIndex="4"
                                            Width="150">
                                            <HeaderStyle HorizontalAlign="Center" />
                                            <CellStyle HorizontalAlign="Left">
                                            </CellStyle>
                                        </dxwgv:GridViewDataColumn>
                                        <dxwgv:GridViewDataDateColumn FieldName="Invoice_Date" Caption="Invoice_Date" PropertiesDateEdit-DisplayFormatString="dd/mm/yyyy"
                                            VisibleIndex="5" Width="150" Settings-AllowAutoFilter="False" >
                                            <HeaderStyle HorizontalAlign="Center" />
                                            <CellStyle HorizontalAlign="Left">
                                            </CellStyle>
                                        </dxwgv:GridViewDataDateColumn>
                                        <dxwgv:GridViewDataColumn FieldName="Sales_Value" Caption="Sales_Value" VisibleIndex="6"
                                            Width="150">
                                            <HeaderStyle HorizontalAlign="Center" />
                                            <CellStyle HorizontalAlign="Right">
                                            </CellStyle>
                                        </dxwgv:GridViewDataColumn>
                                        <dxwgv:GridViewDataColumn FieldName="Tax_rate" Caption="Tax_rate" VisibleIndex="7"
                                            Width="150">
                                            <HeaderStyle HorizontalAlign="Center" />
                                            <CellStyle HorizontalAlign="Right">
                                            </CellStyle>
                                        </dxwgv:GridViewDataColumn>
                                        <dxwgv:GridViewDataColumn FieldName="VAT_CST_paid" Caption="VAT_CST_paid" VisibleIndex="8"
                                            Width="150">
                                            <HeaderStyle HorizontalAlign="Center" />
                                            <CellStyle HorizontalAlign="Right">
                                            </CellStyle>
                                        </dxwgv:GridViewDataColumn>
                                        <dxwgv:GridViewDataColumn FieldName="Category" Caption="Category" VisibleIndex="9"
                                            Width="150">
                                            <HeaderStyle HorizontalAlign="Center" />
                                            <CellStyle HorizontalAlign="Left">
                                            </CellStyle>
                                        </dxwgv:GridViewDataColumn>
                                    </Columns>
                                    <Settings ShowFooter="True" ShowFilterRow="True" ShowFilterBar="Visible" ShowFilterRowMenu="True"
                                        ShowGroupPanel="True" ShowHeaderFilterButton="True" HorizontalScrollBarMode="Auto" />
                                    <SettingsBehavior ColumnResizeMode="Control" />
                                    <Styles>
                                        <Header Font-Bold="True" ForeColor="White" Wrap="False"></Header>
                                        <AlternatingRow Enabled="True"></AlternatingRow>
                                        <Footer HorizontalAlign="Right" ForeColor="White" Font-Bold="true"></Footer>
                                    </Styles>
                                </dxwgv:ASPxGridView>
                            </asp:Panel>
                    </div>
                </div>
            </td>
        </tr>
        <!--End Report-->
    </table>
    <dxwgv:ASPxGridViewExporter ID="btn_grdViewExporter" runat="server" GridViewID="gvwTaxReportOutput">
    </dxwgv:ASPxGridViewExporter>
    <asp:SqlDataSource ID="Vatdatasource" runat="server" ConnectionString="<%$ appSettings:ConnectionInfo %>"
        SelectCommandType="StoredProcedure" SelectCommand="RP_TaxReportOutput" ProviderName="System.Data.OleDb">
        <SelectParameters>
            <asp:Parameter Name="FromDate" DbType="DateTime" />
            <asp:Parameter Name="ToDate" DbType="DateTime" />
            <asp:Parameter Name="TaxAreaId" DbType="Int32" />
            <asp:Parameter Name="BranchID" DbType="Int32" />
            <asp:Parameter Name="FinYear" DbType="Int32" />
        </SelectParameters>
    </asp:SqlDataSource>
    </div>
    </div>
</asp:Content>
