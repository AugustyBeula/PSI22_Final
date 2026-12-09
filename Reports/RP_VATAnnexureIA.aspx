<%@ Page Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false"
    CodeFile="RP_VATAnnexureIA.aspx.vb" Inherits="Reports_ComodityCodeReport" Title="VAT Annexure - IA" %>

<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dxtc" %>
<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dxwgv" %>

<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dxe" %>
<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dxw" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <script type="text/javascript" language="javascript" src="../js/RP_Date_RequestHandler.js"></script>

    <script language='javascript' src="../js/RP_Date_RequestHandler.js" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar.js" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar-en.js" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar-setup.js" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar1.js" type="text/javascript"></script>

    <script language='javascript' src="../js/RP_DateCompare.js" type="text/javascript"></script>

    <script language='javascript' src="../js/ideavalidation.js" type="text/javascript"></script>

    <script language='javascript' src="../js/RP_VAT_ Annexure_IA.js" type="text/javascript"></script>
    <!-- Redesign: same look as Reports/Rp_vatPercentReport.aspx (VAT Annexure-A1).
         Original markup: RP_VATAnnexureIA.aspx.bak_predesign. All control IDs unchanged. -->
    <link rel="stylesheet" href="../css/quotation-page.css?v=1" />
    <link rel="stylesheet" href="../css/report-redesign.css?v=7" />
    <style type="text/css">
        /* report-redesign.css hides a filter card that has no PnlDateFilter panel (that's
           how the Filter checkbox works on other pages). This page has neither, so keep
           the card visible. */
        .qtn-app .qsx-filtercard { display: block !important; }
        /* Grid panel: full card width (pnlGvw isn't covered by report-redesign.css). */
        .qtn-app div[id$="pnlGvw"] { display: block !important; width: 100% !important; }
    </style>
    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>

    <div id="qsxFitRoot">
    <div class="qsx-page qtn-app">
        <%-- Blue page header. The Export controls (were at the bottom) live here. --%>
        <div class="qsx-header">
            <div class="qsx-header__left">
                <div class="qsx-header__icon">&#129534;</div>
                <div>
                    <div class="qs-title">VAT Annexure - IA</div>
                    <div class="qs-subtitle">Tax / Reports</div>
                </div>
            </div>
            <div class="qsx-header__right">
                <div class="qrg-tools">
                    <asp:Label ID="lblEType" runat="server" Text="Export Type"></asp:Label>
                    <asp:DropDownList ID="cboExport" runat="server" CssClass="txtbox" Width="125" TabIndex="7">
                        <asp:ListItem Text="Select" Value="-1"></asp:ListItem>
                        <asp:ListItem Text="Csv" Value="1"></asp:ListItem>
                        <asp:ListItem Text="Pdf" Value="2"></asp:ListItem>
                        <asp:ListItem Text="Xls" Value="3"></asp:ListItem>
                        <asp:ListItem Text="Rtf" Value="4"></asp:ListItem>
                    </asp:DropDownList>
                    <asp:Button runat="server" ID="btn_Export" CssClass="btn" Text="Export" TabIndex="8"></asp:Button>
                </div>
            </div>
        </div>

    <table border="0" cellpadding="0" cellspacing="0" width="100%" align="center" class="bor_table qsx-maintable">
        <tr style="display: none;">
            <td class="head">VAT Annexure - IA</td>
        </tr>
        <tr>
            <td>
                <asp:HiddenField ID="hidSuppName" runat="server" />
                <asp:HiddenField ID="hidSuppID" runat="server" />
                <asp:HiddenField ID="hidCurrDt" runat="server" />
                <asp:HiddenField ID="hidFinStartDate" runat="server" />
                <asp:HiddenField ID="hidFinEndDate" runat="server" />
                <asp:HiddenField ID="hidDefaultEndDate" runat="server" />
                <asp:HiddenField ID="hidClear" runat="server" />
                <asp:HiddenField ID="hidFromDate" runat="server" />
                <asp:HiddenField ID="hidToDate" runat="server" />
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
                                <input id="txtDateFrom" runat="server" class="txtbox_date" enabled="false" width="81px"
                                    maxlength="50" borderwidth="1px" type="text" readonly="readOnly" />
                                <button id="btndtfrm" value="..." type="reset" causesvalidation="false" class="btn" tabindex="1" title="Pick date">&#128197;</button>
                            </div>
                            <span class="qs-label">Date To</span>
                            <div class="qrg-date">
                                <input id="txtDateTo" runat="server" borderwidth="1px" maxlength="50" width="81px"
                                    enabled="false" class="txtbox_date" type="text" readonly="readOnly" />
                                <button class="btn" id="btnreqdt" type="reset" value="..." causesvalidation="false" tabindex="2" title="Pick date">&#128197;</button>
                            </div>
                            <span class="qs-label">Tax Area</span>
                            <div>
                                <asp:DropDownList ID="cboTaxArea" runat="server" CssClass="txtbox" Width="275" TabIndex="3">
                                </asp:DropDownList>
                            </div>
                            <span class="qs-label">Branch</span>
                            <div>
                                <asp:DropDownList ID="cboBranch" runat="server" CssClass="txtbox" Width="275" TabIndex="4">
                                </asp:DropDownList>
                            </div>
                        </div>
                        <div class="qrg-actions">
                            <asp:Button ID="btnSearch" CssClass="btn" runat="server" Text="Search" OnClientClick="return btnSearch_Click();"
                                Width="55" TabIndex="5"></asp:Button>
                            <asp:Button runat="server" CssClass="btn" ID="btnClear" Text="Clear" UseSubmitBehavior="False"
                                Width="55" TabIndex="6"></asp:Button>
                        </div>
                    </div>
                </div>
                <asp:UpdatePanel ID="UplComodity" runat="server" UpdateMode="Conditional" ChildrenAsTriggers="false">
                    <ContentTemplate>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </td>
        </tr>
        <!--Report-->
        <tr>
            <td>
                <div class="qs-card qs-gap">
                    <div class="qs-section-hd"><div class="qs-section-hd__dot"></div>Purchase Details</div>
                    <div class="qs-card__body" id="qsxRepBody">
                            <asp:UpdatePanel ID="UplGrid" runat="server" UpdateMode="Conditional" >
                                <ContentTemplate>
                                    <asp:Panel runat="server" ID="pnlGvw">
                                        <dxwgv:ASPxGridView ID="gvwComodity" runat="server" KeyFieldName="ID" AutoGenerateColumns="false"
                                            SettingsPager-PageSize="10" Width="100%" CssClass="qfu-grid">
                                            <Columns>
                                                <dxwgv:GridViewDataTextColumn Caption="S.No" VisibleIndex="0" Width="30" UnboundType="String">
                                                </dxwgv:GridViewDataTextColumn>
                                                <%-- <dxwgv:GridViewDataColumn FieldName="serial_no" Caption="S.no" VisibleIndex="0" Width="30">
       <HeaderStyle HorizontalAlign="Center" />
       <CellStyle HorizontalAlign="Left"></CellStyle>      
       </dxwgv:GridViewDataColumn>--%>
                                                <dxwgv:GridViewDataColumn FieldName="Name_of_seller" Caption="Name_of_seller" VisibleIndex="1"    
                                                    Width="110">
                                                    <HeaderStyle HorizontalAlign="Center" />
                                                    <CellStyle HorizontalAlign="Left">
                                                    </CellStyle>
                                                </dxwgv:GridViewDataColumn>
                                                <dxwgv:GridViewDataColumn FieldName="Supllier Address" Caption="Address_of_seller"
                                                    VisibleIndex="2" Width="110">
                                                    <HeaderStyle HorizontalAlign="Center" />
                                                    <CellStyle HorizontalAlign="Left">
                                                    </CellStyle>
                                                </dxwgv:GridViewDataColumn>
                                                <dxwgv:GridViewDataColumn FieldName="Seller_TIN" Caption="Seller_TIN" VisibleIndex="3"
                                                    Width="60">
                                                    <HeaderStyle HorizontalAlign="Center" />
                                                    <CellStyle HorizontalAlign="Left">
                                                    </CellStyle>
                                                </dxwgv:GridViewDataColumn>
                                                <dxwgv:GridViewDataColumn FieldName="Commoditity_co" Caption="Commoditity_code" VisibleIndex="4"
                                                    Width="85">
                                                    <HeaderStyle HorizontalAlign="Center" />
                                                    <CellStyle HorizontalAlign="Left">
                                                    </CellStyle>
                                                </dxwgv:GridViewDataColumn>
                                                <dxwgv:GridViewDataColumn FieldName="Invoice_No" Caption="Invoice_No" VisibleIndex="5"
                                                    Width="80">
                                                    <HeaderStyle HorizontalAlign="Center" />
                                                    <CellStyle HorizontalAlign="Left">
                                                    </CellStyle>
                                                </dxwgv:GridViewDataColumn>
                                                <dxwgv:GridViewDataColumn FieldName="Invoice_Date" Caption="Invoice_Date" VisibleIndex="6"
                                                    Width="90" Settings-AllowAutoFilter="False" >
                                                    <HeaderStyle HorizontalAlign="Center" />
                                                    <CellStyle HorizontalAlign="Left">
                                                    </CellStyle>
                                                </dxwgv:GridViewDataColumn>
                                                <dxwgv:GridViewDataColumn FieldName="PurchaseOrder_No" Caption="PurchaseOrder_No"
                                                    VisibleIndex="7" Width="90">
                                                    <HeaderStyle HorizontalAlign="Center" />
                                                    <CellStyle HorizontalAlign="Left">
                                                    </CellStyle>
                                                </dxwgv:GridViewDataColumn>
                                                <dxwgv:GridViewDataColumn FieldName="PurchaseOrder_Date" Caption="PurchaseOrder_Date"
                                                    VisibleIndex="8" Width="100" Settings-AllowAutoFilter="False">
                                                    <HeaderStyle HorizontalAlign="Center" />
                                                    <CellStyle HorizontalAlign="Left">
                                                    </CellStyle>
                                                </dxwgv:GridViewDataColumn>
                                                <dxwgv:GridViewDataColumn FieldName="Purchase_Value" Caption="Purchase_Value" VisibleIndex="9"
                                                    Width="90">
                                                    <HeaderStyle HorizontalAlign="Center" />
                                                    <CellStyle HorizontalAlign="right">
                                                    </CellStyle>
                                                </dxwgv:GridViewDataColumn>
                                                <dxwgv:GridViewDataColumn FieldName="Tax_Rate" Caption="Tax_rate" VisibleIndex="10"
                                                    Width="80">
                                                    <HeaderStyle HorizontalAlign="Center" />
                                                    <CellStyle HorizontalAlign="right">
                                                    </CellStyle>
                                                </dxwgv:GridViewDataColumn>
                                                <dxwgv:GridViewDataColumn FieldName="VAT_CST_paid" Caption="VAT_CST_paid" VisibleIndex="11"
                                                    Width="90">
                                                    <HeaderStyle HorizontalAlign="Center" />
                                                    <CellStyle HorizontalAlign="right">
                                                    </CellStyle>
                                                </dxwgv:GridViewDataColumn>
                                                <dxwgv:GridViewDataColumn FieldName="Category" Caption="Category" VisibleIndex="12"
                                                    Width="60">
                                                    <HeaderStyle HorizontalAlign="Center" />
                                                    <CellStyle HorizontalAlign="Left">
                                                    </CellStyle>
                                                </dxwgv:GridViewDataColumn>
                                                <dxwgv:GridViewDataColumn FieldName="Quantity" Caption="Quantity" VisibleIndex="13"
                                                    Width="60">
                                                    <HeaderStyle HorizontalAlign="Center" />
                                                    <CellStyle HorizontalAlign="right">
                                                    </CellStyle>
                                                </dxwgv:GridViewDataColumn>
                                                <dxwgv:GridViewDataColumn FieldName="Unit" Caption="Unit" VisibleIndex="14" Width="50">
                                                    <HeaderStyle HorizontalAlign="Center" />
                                                    <CellStyle HorizontalAlign="Left">
                                                    </CellStyle>
                                                </dxwgv:GridViewDataColumn>
                                                <dxwgv:GridViewDataColumn FieldName="Dispatched_Place" Caption="Dispatched_Place"
                                                    VisibleIndex="15" Width="90">
                                                    <HeaderStyle HorizontalAlign="Center" />
                                                    <CellStyle HorizontalAlign="Left">
                                                    </CellStyle>
                                                </dxwgv:GridViewDataColumn>
                                                <dxwgv:GridViewDataColumn FieldName="lorry_receipt" Caption="lorry_receipt" VisibleIndex="16"
                                                    Width="70">
                                                    <HeaderStyle HorizontalAlign="Center" />
                                                    <CellStyle HorizontalAlign="Left">
                                                    </CellStyle>
                                                </dxwgv:GridViewDataColumn>
                                                <dxwgv:GridViewDataColumn FieldName="Delivery_Date" Caption="Delivery_Date" VisibleIndex="17"
                                                    Width="70" Settings-AllowAutoFilter="False">
                                                    <HeaderStyle HorizontalAlign="Center" />
                                                    <CellStyle HorizontalAlign="Left">
                                                    </CellStyle>
                                                </dxwgv:GridViewDataColumn>
                                                <dxwgv:GridViewDataColumn FieldName="Desc_Of_Goods" Caption="Desc_Of_Goods" VisibleIndex="17"
                                                    Width="73">
                                                    <HeaderStyle HorizontalAlign="Center" />
                                                    <CellStyle HorizontalAlign="Left">
                                                    </CellStyle>
                                                </dxwgv:GridViewDataColumn>
                                            </Columns>
                                            <Settings ShowFooter="True" ShowFilterRow="True" ShowFilterBar="Visible" ShowFilterRowMenu="True" 
                                                ShowGroupPanel="True" ShowHeaderFilterButton="True" HorizontalScrollBarMode="Auto" />
                                            <SettingsBehavior ColumnResizeMode="Control"  />
                                            <Styles>
                                                <Header Font-Bold="True" ForeColor="White" Wrap="False"></Header>
                                                <AlternatingRow Enabled="True"></AlternatingRow>
                                                <Footer HorizontalAlign="Right" ForeColor="White" Font-Bold="true"></Footer>
                                            </Styles>
                                        </dxwgv:ASPxGridView>
                                    </asp:Panel>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                    </div>
                </div>
            </td>
        </tr>
        <!--End Report-->
    </table>
    <dxwgv:ASPxGridViewExporter ID="gweComodity" GridViewID="gvwComodity" MaxColumnWidth="100"
        runat="server">
    </dxwgv:ASPxGridViewExporter>
    <asp:SqlDataSource ID="MasterDataSource" runat="server" ConnectionString="<%$ appSettings:ConnectionInfo %>"
        ProviderName="System.Data.OleDb" SelectCommand="RP_01234_PurchaseRec_PurchaseBill"
        SelectCommandType="StoredProcedure">
        <SelectParameters>
            <asp:SessionParameter Name="BranchID" DbType="int32" DefaultValue="" />
            <asp:SessionParameter Name="FinYear" DbType="int32" DefaultValue="" />
            <asp:SessionParameter Name="FromDt" DbType="date" DefaultValue="" />
            <asp:SessionParameter Name="ToDt" DbType="date" DefaultValue="" />
            <asp:SessionParameter Name="TaxAreaID" DbType="int32" DefaultValue="" />
        </SelectParameters>
    </asp:SqlDataSource>
    </div>
    </div>
</asp:Content>
