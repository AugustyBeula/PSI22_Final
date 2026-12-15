<%@ Page Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false" CodeFile="Rp_vatPercentReport.aspx.vb" Inherits="Reports_Rp_vatPercentReport" Title="VAT Annexure-A1" %>

<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dxe" %>
<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dxwgv" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script language='javascript' src="../js/RP_Date_RequestHandler.js" type="text/javascript"></script>
    <script language='javascript' src="../js/calendar.js" type="text/javascript"></script>
    <script language='javascript' src="../js/calendar-en.js" type="text/javascript"></script>
    <script language='javascript' src="../js/calendar-setup.js" type="text/javascript"></script>
    <script language='javascript' src="../js/calendar1.js" type="text/javascript"></script>
    <script language='javascript' src="../js/RP_DateCompare.js" type="text/javascript"></script>
    <script language='javascript' src="../js/ideavalidation.js" type="text/javascript"></script>
    <script language="javascript" src="../js/VatPercent.js"></script>
    <!-- Redesign: same look as Reports/RP_PurchaseRatehistory.aspx (qsx header + cards,
         Quotation Followup grid skin).
         Original markup: Rp_vatPercentReport.aspx.bak_predesign. All control IDs unchanged. -->
    <link rel="stylesheet" href="../css/quotation-page.css?v=1" />
    <link rel="stylesheet" href="../css/report-redesign.css?v=7" />
    <style type="text/css">
        /* report-redesign.css hides a filter card that has no PnlDateFilter panel (that's
           how the Filter checkbox works on other pages). This page has neither, so keep
           the card visible. */
        .qtn-app .qsx-filtercard { display: block !important; }
        /* Grid panel: full card width (pnlGrid isn't covered by report-redesign.css). */
        .qtn-app div[id$="pnlGrid"] { display: block !important; width: 100% !important; }
        /* Export button: report-redesign.css styles "btn_Export"; this page's button is btn_export. */
        .qtn-app .qrg-tools input[id$="btn_export"] {
            height: 26px; padding: 0 16px; border: 0 !important; border-radius: 13px;
            background: #ffb547 !important; background-image: none !important; color: #2a1a00 !important;
            font-weight: 600; font-size: 13px; cursor: pointer; box-shadow: 0 1px 3px rgba(0,0,0,.2); width: auto !important;
        }
        .qtn-app .qrg-tools input[id$="btn_export"]:hover { background: #ffc66e !important; }
    </style>
    <asp:ScriptManager ID="Scrpt_VatPercent" runat="server">
    </asp:ScriptManager>

    <div id="qsxFitRoot">
    <div class="qsx-page qtn-app">
        <%-- Blue page header. The Export controls (were at the bottom) live here. --%>
        <div class="qsx-header">
            <div class="qsx-header__left">
                <div class="qsx-header__icon">&#129534;</div>
                <div>
                    <div class="qs-title">VAT Annexure-A1</div>
                    <div class="qs-subtitle">Tax / Reports</div>
                </div>
            </div>
            <div class="qsx-header__right">
                <div class="qrg-tools">
                    <asp:Label ID="lbl_export" runat="server" Text="Export Type"></asp:Label>
                    <asp:DropDownList ID="Cbo_Export" runat="server" CssClass="txtbox" Width="125" TabIndex="7">
                        <asp:ListItem Text="Select" Value="-1"></asp:ListItem>
                        <asp:ListItem Text="Csv" Value="1"></asp:ListItem>
                        <asp:ListItem Text="Pdf" Value="2"></asp:ListItem>
                        <asp:ListItem Text="Xls" Value="3"></asp:ListItem>
                        <asp:ListItem Text="Rtf" Value="4"></asp:ListItem>
                    </asp:DropDownList>
                    <asp:Button ID="btn_export" runat="server" Text="Export" CssClass="btn" TabIndex="8" />
                </div>
            </div>
        </div>

    <table border="0" cellpadding="0" cellspacing="0" width="100%" align="center" class="bor_table qsx-maintable">
        <tr style="display: none;">
            <td class="head">VAT Annexure-A1</td>
        </tr>
        <!--Filter-->
        <tr>
            <td>
                <div class="qrg-err">
                    <asp:Label ID="lblerrmsg" runat="server"></asp:Label>
                </div>
                <div class="qs-card qs-gap qsx-filtercard">
                    <div class="qs-section-hd"><div class="qs-section-hd__dot"></div>Filter</div>
                    <div class="qs-card__body">
                        <div class="qrg-fgrid">
                            <span class="qs-label">Date From</span>
                            <div class="qrg-date">
                                <input id="txtDateFrom" runat="server" class="txtbox_date" enabled="false" width="81px" maxlength="50" borderwidth="1px" type="text" readonly="readOnly" />
                                <button class="btn" id="btndtfrm" type="reset" causesvalidation="false" tabindex="1" title="Pick date">&#128197;</button>
                            </div>
                            <span class="qs-label">Date To</span>
                            <div class="qrg-date">
                                <input id="txtDateTo" runat="server" borderwidth="1px" maxlength="50" width="81px" enabled="false" class="txtbox_date" type="text" readonly="readOnly" />
                                <button class="btn" id="btnreqdt" type="reset" causesvalidation="false" tabindex="2" title="Pick date">&#128197;</button>
                            </div>
                            <span class="qs-label">Tax Area</span>
                            <div>
                                <asp:DropDownList ID="cboTaxArea" runat="server" CssClass="txtbox" Width="274" TabIndex="3"></asp:DropDownList>
                            </div>
                            <span class="qs-label">Branch</span>
                            <div>
                                <asp:DropDownList ID="cboBranch" runat="server" CssClass="txtbox" Width="274" TabIndex="4"></asp:DropDownList>
                            </div>
                        </div>
                        <div class="qrg-actions">
                            <asp:Button ID="btnSearch" OnClientClick="return fnDtValidate();" CssClass="btn" runat="server" Text="Search" Width="55" TabIndex="5"></asp:Button>
                            <asp:Button ID="btnClear" CssClass="btn" runat="server" Text="Clear" Width="55" TabIndex="6"></asp:Button>
                        </div>
                    </div>
                </div>
            </td>
        </tr>
        <!--Report-->
        <tr>
            <td>
                <div class="qs-card qs-gap">
                    <div class="qs-section-hd"><div class="qs-section-hd__dot"></div>Purchase Details</div>
                    <div class="qs-card__body" id="qsxRepBody">
                            <asp:Panel ID="pnlGrid" runat="server">
                                <dxwgv:ASPxGridView ID="gv_VatPercent" AutoGenerateColumns="false" runat="server" Width="100%" CssClass="qfu-grid">
                                    <Columns>
                                        <dxwgv:GridViewDataColumn Caption="Serial_No" Width="100Px">
                                            <HeaderStyle HorizontalAlign="Center" />
                                            <CellStyle HorizontalAlign="Left">
                                            </CellStyle>
                                        </dxwgv:GridViewDataColumn>
                                        <dxwgv:GridViewDataColumn Caption="Name_Of_Seller" FieldName="SupName" Width="200px">
                                            <HeaderStyle HorizontalAlign="Center" />
                                            <CellStyle HorizontalAlign="Left">
                                            </CellStyle>
                                        </dxwgv:GridViewDataColumn>
                                        <dxwgv:GridViewDataColumn Caption="Seller_Tin" FieldName="SupTin" Width="150px">
                                            <HeaderStyle HorizontalAlign="Center" />
                                            <CellStyle HorizontalAlign="Left">
                                            </CellStyle>
                                        </dxwgv:GridViewDataColumn>
                                        <dxwgv:GridViewDataColumn Caption="Commodity_Code" FieldName="Commodity_Code" Width="200px">
                                            <HeaderStyle HorizontalAlign="Center" />
                                            <CellStyle HorizontalAlign="Left">
                                            </CellStyle>
                                        </dxwgv:GridViewDataColumn>
                                        <dxwgv:GridViewDataColumn Caption="Invoice_No" FieldName="InvNo" Width="150px">
                                            <HeaderStyle HorizontalAlign="Center" />
                                            <CellStyle HorizontalAlign="Left">
                                            </CellStyle>
                                        </dxwgv:GridViewDataColumn>
                                        <dxwgv:GridViewDataColumn Caption="Invoice_Date" FieldName="InvDate" Width="100px" Settings-AllowAutoFilter="False">
                                            <HeaderStyle HorizontalAlign="Center" />
                                            <CellStyle HorizontalAlign="Left">
                                            </CellStyle>
                                        </dxwgv:GridViewDataColumn>
                                        <dxwgv:GridViewDataColumn Caption="Purchase_Value" FieldName="pur_value" Width="150Px">
                                            <HeaderStyle HorizontalAlign="Center" />
                                            <CellStyle HorizontalAlign="right">
                                            </CellStyle>
                                        </dxwgv:GridViewDataColumn>
                                        <dxwgv:GridViewDataColumn Caption="Tax_Rate" FieldName="TaxPrct" Width="150px">
                                            <HeaderStyle HorizontalAlign="Center" />
                                            <CellStyle HorizontalAlign="right">
                                            </CellStyle>
                                        </dxwgv:GridViewDataColumn>
                                        <dxwgv:GridViewDataColumn Caption="Vat_CST_Paid" FieldName="vat_Cst" Width="150px">
                                            <HeaderStyle HorizontalAlign="Center" />
                                            <CellStyle HorizontalAlign="right">
                                            </CellStyle>
                                        </dxwgv:GridViewDataColumn>
                                        <dxwgv:GridViewDataColumn Caption="Category" FieldName="Category" Width="150px">
                                            <HeaderStyle HorizontalAlign="Center" />
                                            <CellStyle HorizontalAlign="Left">
                                            </CellStyle>
                                        </dxwgv:GridViewDataColumn>
                                    </Columns>
                                    <%--<Settings ShowFilterRow="true" ShowFilterRowMenu="true" ShowFooter="true" ShowFilterBar ="Visible" ShowHeaderFilterButton="true" />--%>
                                    <Settings ShowFilterRow="true" ShowGroupPanel="true" ShowFilterRowMenu="true" ShowFooter="true" ShowFilterBar="Visible" ShowHeaderFilterButton="true" HorizontalScrollBarMode="Auto" />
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
        <tr>
            <td>
                <asp:SqlDataSource ID="Sqlsrc_VatPercent" runat="server" SelectCommand="STP_S_SupPurchaseDetails" SelectCommandType="StoredProcedure" ProviderName="System.Data.OleDb" ConnectionString="<%$ appSettings:ConnectionInfo %>">
                    <SelectParameters>
                        <asp:Parameter Name="FromDate" DbType="datetime" />
                        <asp:Parameter Name="ToDate" DbType="datetime" />
                        <asp:Parameter Name="BranchId" DbType="Int32" />
                        <asp:Parameter Name="TaxAreaId" DbType="int32" />
                        <asp:SessionParameter Name="Year" DbType="int32" />
                    </SelectParameters>
                </asp:SqlDataSource>
            </td>
        </tr>
    </table>
    <dxwgv:ASPxGridViewExporter ID="GvExp_VatPercent" GridViewID="gv_VatPercent" runat="server">
    </dxwgv:ASPxGridViewExporter>
    </div>
    </div>
</asp:Content>
