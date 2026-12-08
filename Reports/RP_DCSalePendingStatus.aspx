<%@ Page Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false"
    CodeFile="RP_DCSalePendingStatus.aspx.vb" Inherits="Reports_RP_DCSalePendingStatus"
    Title="DCSalePendingStatusReport" %>
    <%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dxwgv" %>


<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dxe" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <script language='javascript' src="../js/RP_Date_RequestHandler.js" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar.js" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar-en.js" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar-setup.js" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar1.js" type="text/javascript"></script>

    <script language='javascript' src="../js/RP_DateCompare.js" type="text/javascript"></script>

    <script language='javascript' src="../js/ideavalidation.js" type="text/javascript"></script>

    <script language='javascript' src="../js/RP_DcSalesPendingStatus.js?ver=1.1" type="text/javascript"></script>

    <script type="text/javascript">
   function RequestHandlerload()
  {
  
  }
function fnGeneral()
  {
  
  } 
    </script>

    <!-- Redesign: current qsx theme (same look as the other Sales report registers).
         Original markup: RP_DCSalePendingStatus.aspx.bak_predesign. All control IDs unchanged. -->
    <link rel="stylesheet" href="../css/quotation-page.css?v=1" />
    <link rel="stylesheet" href="../css/report-redesign.css?v=7" />
    <style type="text/css">
        /* Export button: report-redesign.css styles "btn_Export"; this page's button is btnExport. */
        .qtn-app .qrg-tools input[id$="btnExport"] {
            height: 26px; padding: 0 16px; border: 0 !important; border-radius: 13px;
            background: #ffb547 !important; background-image: none !important; color: #2a1a00 !important;
            font-weight: 600; font-size: 13px; cursor: pointer; box-shadow: 0 1px 3px rgba(0,0,0,.2); width: auto !important;
        }
        .qtn-app .qrg-tools input[id$="btnExport"]:hover { background: #ffc66e !important; }
        /* Single filter: centre the As On Date field. */
        .qtn-app .qrg-fgrid { justify-content: center; }
        /* Detail row + Item Details tab: same as Quotation Register — inactive light
           blue pill, active dark blue, white content box with a blue top line. */
        .qfu-grid td[class*="dxgvDetailCell"] { background: #f9fbfe !important; padding: 10px !important; }
        .qfu-grid [class*="dxtc-strip"],
        .qfu-grid [class*="dxtc-strip"] > li { background: transparent !important; border: none !important; }
        .qfu-grid [class*="dxtc-tab"]:not([class*="dxtc-tabs"]),
        .qfu-grid [class*="dxtcTab"] {
            background: #e8f1fb !important; background-image: none !important;
            border: 1px solid #c9dcf0 !important; border-bottom: none !important;
            border-radius: 6px 6px 0 0 !important;
            margin-right: 4px !important;
        }
        .qfu-grid [class*="dxtc-tab"]:not([class*="dxtc-tabs"]) a,
        .qfu-grid [class*="dxtc-tab"]:not([class*="dxtc-tabs"]) span,
        .qfu-grid [class*="dxtcTab"] a, .qfu-grid [class*="dxtcTab"] span {
            color: #1d4e7e !important; font-weight: 600; text-decoration: none !important;
        }
        .qfu-grid [class*="dxtc-tabHover"], .qfu-grid [class*="dxtcTabHover"] { background: #d3e5f8 !important; }
        .qfu-grid [class*="dxtc-activeTab"][class][class], .qfu-grid [class*="dxtcActiveTab"][class][class] {
            background: #24598c !important; background-image: none !important;
            border-color: #24598c !important;
        }
        .qfu-grid [class*="dxtc-activeTab"][class][class] a, .qfu-grid [class*="dxtc-activeTab"][class][class] span,
        .qfu-grid [class*="dxtcActiveTab"][class][class] a, .qfu-grid [class*="dxtcActiveTab"][class][class] span { color: #fff !important; }
        .qfu-grid [class*="dxtc-content"], .qfu-grid [class*="dxtcContent"] {
            background: #fff !important; background-image: none !important;
            border: 1px solid #d6e2ee !important; border-top: 2px solid #24598c !important;
            border-radius: 0 8px 8px 8px !important;
        }
        .qfu-grid [class*="dxtc-leftIndent"], .qfu-grid [class*="dxtc-rightIndent"],
        .qfu-grid [class*="dxtc-spacer"] { background: transparent !important; border: none !important; }
        /* Tab sizes to its item grid instead of stretching across the row. */
        .qfu-grid [id$="PR_Detail"] { width: auto !important; display: inline-table; }
        /* Keep the outer panel full width. */
        .qtn-app [id$="Panel1"] { display: block !important; width: 100% !important; }
    </style>

    <asp:HiddenField ID="hidFinStartDate" runat="server" />
    <asp:HiddenField ID="hidFinEndDate" runat="server" />
    <asp:HiddenField ID="hidCurDate" runat="server" />
    <div id="qsxFitRoot">
    <div class="qsx-page qtn-app">
        <%-- Blue page header. The Export controls (were at the bottom) live here. --%>
        <div class="qsx-header">
            <div class="qsx-header__left">
                <div class="qsx-header__icon">&#128666;</div>
                <div>
                    <div class="qs-title">DC Sale Pending Status Report</div>
                    <div class="qs-subtitle">Sales / Reports</div>
                </div>
            </div>
            <div class="qsx-header__right">
                <div class="qrg-tools">
                    <asp:Label ID="lblExport" runat="server" Text="Export Mode"></asp:Label>
                    <asp:DropDownList ID="ddlMode" runat="server" CssClass="txtbox" Width="116px">
                        <asp:ListItem Value="0">Master</asp:ListItem>
                        <asp:ListItem Value="1">Master &amp; Detail</asp:ListItem>
                    </asp:DropDownList>
                    <asp:Label ID="lblExportType" runat="server" Text="Export Type"></asp:Label>
                    <asp:DropDownList ID="ddlType" runat="server" CssClass="txtbox" Width="113px">
                        <asp:ListItem Value="0">Pdf</asp:ListItem>
                        <asp:ListItem Value="1">Xls</asp:ListItem>
                        <asp:ListItem Value="2">Csv</asp:ListItem>
                        <asp:ListItem Value="3">Rtf</asp:ListItem>
                    </asp:DropDownList>
                    <asp:Button ID="btnExport" runat="server" Text="Export" CssClass="btn" />
                </div>
            </div>
        </div>

    <asp:Panel ID="Panel1" runat="server">
        <table class="bor_table qsx-maintable" cellspacing="0" cellpadding="0" border="0" width="100%" align="center">
            <tr style="display: none;">
                <td class="head">DC Sale Pending Status Report</td>
            </tr>
            <tr>
                <td>
                    <div class="qrg-err">
                        <asp:Label ID="lblerrmsg" runat="server" CssClass="error_msg"></asp:Label>
                    </div>
                    <div class="qs-card qs-gap qsx-filtercard">
                        <div class="qs-section-hd"><div class="qs-section-hd__dot"></div>Filter</div>
                        <div class="qs-card__body">
                    <asp:Panel ID="PnlDateFilter" runat="server">
                        <div class="qrg-fgrid" style="--qrg-cols: 1;">
                            <span class="qs-label">As On Date</span>
                            <div class="qrg-date">
                                <input id="txtDate" runat="server" class="txtbox_date" enabled="false" maxlength="50"
                                    borderwidth="1px" type="text" readonly="readOnly" tabindex="1" />
                                <button id="btndtfrm" type="reset" causesvalidation="false" class="btn" tabindex="2" title="Pick date">&#128197;</button>
                            </div>
                        </div>
                        <div class="qrg-actions">
                            <asp:Button ID="btnSearch" CssClass="btn" runat="server" Text="Search"></asp:Button>
                            <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="btn" />
                        </div>
                    </asp:Panel>
                        </div>
                    </div>
                </td>
            </tr>
            <tr>
                <td>
                    <div class="qs-card qs-gap" id="qsxRepBody">
                        <div class="qs-section-hd"><div class="qs-section-hd__dot"></div>Pending DC Sales</div>
                        <div class="qs-card__body">
                    <div class="qrg-gridtools">
                    <dxe:ASPxButton ID="buttonToggleCustomWindow" runat="server" ClientInstanceName="btnToggleCustomWindow"
                        Text="Show Customization Window" AutoPostBack="false">
                        <ClientSideEvents Click="function(s,e) {OnBtnToggleCustomWindowClick(s,e);}" />
                    </dxe:ASPxButton>
                    </div>
                    <dxwgv:ASPxGridView ID="grdv_DCSalePending" runat="server" KeyFieldName="DcSaleID"
                        ClientInstanceName="grdv_DCSalePending" Width="100%" CssClass="qfu-grid" Settings-ShowHeaderFilterButton="true">
                        <Settings ShowFooter="True" ShowFilterRow="True" ShowFilterBar="Visible" ShowFilterRowMenu="True" HorizontalScrollBarMode="Auto"
                            ShowGroupPanel="true" />
                           <SettingsPager AllButton-Visible="true" Mode="ShowPager" ></SettingsPager>
                        <ClientSideEvents CustomizationWindowCloseUp="function(s,e) {OnCustomizationWindowCloseUp(s,e);}" />
                        <SettingsCustomizationWindow Enabled="true" />
                        <SettingsDetail AllowOnlyOneMasterRowExpanded="true" ExportMode="All" ShowDetailRow="true" />
                        <Columns>
                            <%--                        <dxwgv:GridViewDataColumn Visible="false" FieldName="DcSaleID" VisibleIndex="0" />--%>
                            <dxwgv:GridViewDataColumn Caption="S.No" FieldName="SNo" VisibleIndex="0" Settings-AllowAutoFilter="False" Settings-AllowSort="False">
                             <HeaderStyle HorizontalAlign="Center" />
                                                <CellStyle HorizontalAlign="Center">
                                                </CellStyle>
                            </dxwgv:GridViewDataColumn>
                            <dxwgv:GridViewDataColumn Width="50px" FieldName="SDNo" Caption="SD No" VisibleIndex="1" >
                             <HeaderStyle HorizontalAlign="Center" />
                                                <CellStyle HorizontalAlign="Center">
                                                </CellStyle>
                            </dxwgv:GridViewDataColumn>
                            
                            <dxwgv:GridViewDataColumn Width="100px" FieldName="Date" Caption="Date" VisibleIndex="2">
                            <Settings AllowAutoFilter="False" />
                             <HeaderStyle HorizontalAlign="Center" />
                                                <CellStyle HorizontalAlign="Left">
                                                </CellStyle>
                            </dxwgv:GridViewDataColumn>
                            <dxwgv:GridViewDataColumn FieldName="Branch" VisibleIndex="4" Caption="Branch" >
                             <HeaderStyle HorizontalAlign="Center" />
                                                <CellStyle HorizontalAlign="Left">
                                                </CellStyle>
                            </dxwgv:GridViewDataColumn>
                            <dxwgv:GridViewDataColumn Width="300px" FieldName="CustName" VisibleIndex="5" Caption="Customer" >
                             <HeaderStyle HorizontalAlign="Center" />
                                                <CellStyle HorizontalAlign="Left">
                                                </CellStyle>
                            </dxwgv:GridViewDataColumn>
                            <dxwgv:GridViewDataColumn FieldName="StockPoint" Width="100px" VisibleIndex="6" Caption="Stock Point" >
                             <HeaderStyle HorizontalAlign="Center" />
                                                <CellStyle HorizontalAlign="Left">
                                                </CellStyle>
                            </dxwgv:GridViewDataColumn>
                            <dxwgv:GridViewDataColumn Width="100px" FieldName="Against" VisibleIndex="7" Caption="Against" >
                             <HeaderStyle HorizontalAlign="Center" />
                                                <CellStyle HorizontalAlign="Left">
                                                </CellStyle>
                            </dxwgv:GridViewDataColumn>
                            <dxwgv:GridViewDataColumn Width="100px" FieldName="Reference" VisibleIndex="8" Caption="Reference">
                             <HeaderStyle HorizontalAlign="Center" />
                                                <CellStyle HorizontalAlign="Left">
                                                </CellStyle>
                            </dxwgv:GridViewDataColumn>
                            <dxwgv:GridViewDataColumn FieldName="Remarks" VisibleIndex="9" Width="500px" Caption="Remarks" >
                             <HeaderStyle HorizontalAlign="Center" />
                                                <CellStyle HorizontalAlign="Left">
                                                </CellStyle>
                            </dxwgv:GridViewDataColumn>
                          
                        </Columns>
                        
                        <Templates>
                        
                            <DetailRow>
                           <dxwgv:ASPxPageControl ID="PR_Detail" runat="server" EnableCallBacks="false">
                           <TabPages>
                           <dxwgv:TabPage Text=" Item Details" Visible="true">
                            <ContentCollection>
                            <dxwgv:ContentControl>
                                <dxwgv:ASPxGridView ID="grdv_DCSaleDetailPendingStatus" runat="server" KeyFieldName="SoNo"
                                    DataSourceID="SQL_DCSaleDetailPendingStatus" OnBeforePerformDataSelect="DCSaleDetailPendingStatus"
                                    OnCustomColumnDisplayText="grdvDetail_DCSalePending_CustomColumnDisplayText"
                                    SettingsBehavior-AllowSort="false" Settings-ShowHeaderFilterButton="false" Width="1100px">
                                   <SettingsPager Mode="ShowAllRecords" ></SettingsPager>
                                    <Styles>
                                        <Header Font-Bold="True" ForeColor="White">
                                        </Header>
                                        <AlternatingRow Enabled="True">
                                        </AlternatingRow>
                                        <Cell Wrap="True">
                                        </Cell>
                                        <Footer ForeColor="White" HorizontalAlign="Right">
                                        </Footer>
                                    </Styles>
                                    <Columns>
                                        <dxwgv:GridViewDataColumn Caption="S.No" Width="50px" FieldName="SNo" VisibleIndex="0">
                                        <HeaderStyle HorizontalAlign="Center" />
                                                <CellStyle HorizontalAlign="Center">
                                                </CellStyle>
                                        </dxwgv:GridViewDataColumn>
                                        <dxwgv:GridViewDataColumn Width="50px" FieldName="SoNo" VisibleIndex="0" Caption="So No" >
                                         <HeaderStyle HorizontalAlign="Center" />
                                                <CellStyle HorizontalAlign="Center">
                                                </CellStyle>
                                        </dxwgv:GridViewDataColumn>
                                        <dxwgv:GridViewDataColumn Width="175px" FieldName="PartNumber" VisibleIndex="1" Caption="Part Number" >
                                         <HeaderStyle HorizontalAlign="Center" />
                                                <CellStyle HorizontalAlign="Left">
                                                </CellStyle>
                                        </dxwgv:GridViewDataColumn>
                                        <dxwgv:GridViewDataColumn Width="300px" FieldName="ItemName" VisibleIndex="2" Caption="Item" >
                                         <HeaderStyle HorizontalAlign="Center" />
                                                <CellStyle HorizontalAlign="Left">
                                                </CellStyle>
                                        </dxwgv:GridViewDataColumn>
                                        <dxwgv:GridViewDataColumn Width="75px" FieldName="SaleRate" VisibleIndex="6" Caption="Sale Rate" >
                                         <HeaderStyle HorizontalAlign="Center" />
                                                <CellStyle HorizontalAlign="Right">
                                                </CellStyle>
                                        </dxwgv:GridViewDataColumn>
                                        <dxwgv:GridViewDataColumn Width="75px" FieldName="Quantity" VisibleIndex="7" Caption="Quanity">
                                         <HeaderStyle HorizontalAlign="Center" />
                                                <CellStyle HorizontalAlign="Right">
                                                </CellStyle>
                                        </dxwgv:GridViewDataColumn>
                                        <dxwgv:GridViewDataColumn Width="120px" FieldName="Amount" VisibleIndex="8" Caption="Amount" >
                                         <HeaderStyle HorizontalAlign="Center" />
                                                <CellStyle HorizontalAlign="Right">
                                                </CellStyle>
                                        </dxwgv:GridViewDataColumn>
                                        <dxwgv:GridViewDataColumn Width="100px" FieldName="ReturnedQty" VisibleIndex="9" Caption="Returned Qty" >
                                         <HeaderStyle HorizontalAlign="Center" />
                                                <CellStyle HorizontalAlign="Right">
                                                </CellStyle>
                                        </dxwgv:GridViewDataColumn>
                                        <dxwgv:GridViewDataColumn Width="75px" FieldName="BilledQty" VisibleIndex="10" Caption="Billed Qty" >
                                         <HeaderStyle HorizontalAlign="Center" />
                                                <CellStyle HorizontalAlign="Right">
                                                </CellStyle>
                                        </dxwgv:GridViewDataColumn>
                                        <dxwgv:GridViewDataColumn Width="75px" FieldName="BalQty" VisibleIndex="11" Caption="Bal Qty" >
                                         <HeaderStyle HorizontalAlign="Center" />
                                                <CellStyle HorizontalAlign="Right">
                                                </CellStyle>
                                        </dxwgv:GridViewDataColumn>
                                    </Columns>
                                    <SettingsBehavior ColumnResizeMode="Control" />
                                 </dxwgv:ASPxGridView>
                              </dxwgv:ContentControl>
                                                            </ContentCollection>
                                                        </dxwgv:TabPage>
                                </TabPages>
                                </dxwgv:ASPxPageControl>
                                
                            </DetailRow>
                        </Templates>
                        <Styles>
                            <Header Font-Bold="True" ForeColor="White" Wrap="False">
                            </Header>
                            <AlternatingRow Enabled="True">
                            </AlternatingRow>
                            <Cell Wrap="True">
                            </Cell>
                            <Footer HorizontalAlign="Right" ForeColor="White" Font-Bold="true">
                            </Footer>
                        </Styles>
                    </dxwgv:ASPxGridView>
                        </div>
                    </div>
                </td>
            </tr>
        </table>
    </asp:Panel>
    </div>
    </div>
    <asp:SqlDataSource ID="SQL_DCSalePending" runat="server" ConnectionString="<%$appSettings:ConnectionInfo %>"
        ProviderName="System.Data.OleDb" SelectCommand="USP_020001_S_DCSalePendingStatus"
        SelectCommandType="storedProcedure" DataSourceMode="dataset">
        <SelectParameters>
            <asp:Parameter Name="BranchID" DbType="int32" />
            <asp:Parameter Name="FYear" DbType="Int32" />
            <asp:Parameter Name="ExecutiveID" DbType="Int32" />
            <asp:Parameter Name="AsOndate" DbType="DateTime" />
        </SelectParameters>
    </asp:SqlDataSource>
    <asp:SqlDataSource ID="SQL_DCSaleDetailPendingStatus" runat="server" ConnectionString="<%$appSettings:ConnectionInfo %>"
        ProviderName="System.Data.OleDb" SelectCommand="USP_020002_S_DCSaleDetailPendingStatus"
        SelectCommandType="StoredProcedure" DataSourceMode="DataSet">
        <SelectParameters>
            <asp:Parameter Name="DcSaleID" DbType="int32" />
        </SelectParameters>
    </asp:SqlDataSource>
    
    <dxwgv:ASPxGridViewExporter ID="GridExport" MaxColumnWidth="200" TopMargin="19" LeftMargin="19" RightMargin="19" BottomMargin="19" runat="server">
     <PageHeader>
                                        <Font Size="Smaller"></Font>
                                    </PageHeader>
                                    <PageFooter>
                                        <Font Size="Smaller"></Font>
                                    </PageFooter>
    </dxwgv:ASPxGridViewExporter>
  
</asp:Content>

