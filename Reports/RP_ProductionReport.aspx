<%@ Page Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false" CodeFile="RP_ProductionReport.aspx.vb" Inherits="Reports_RP_ProductionReport" Title="Production Report" %>

<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dxtc" %>

<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dxwgv" %>



<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dxe" %>

<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dxw" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script language='JavaScript' src="../js/RP_ProductionReport.js?v=1" type='text/javascript'></script>
    <script language="javascript" type="text/javascript" src="../js/ideavalidation.js"></script>
    <script language="javascript" type="text/javascript" src="../js/calendar.js"></script>
    <script language="javascript" type="text/javascript" src="../js/calendar-en.js"></script>
    <script language="javascript" type="text/javascript" src="../js/calendar-setup.js"></script>
    <script language="javascript" type="text/javascript" src="../js/calendar1.js"></script>

    <!-- Redesign: qsx header, Filter card, Result card with the grid in the shared qfu-grid skin and the
         detail-row tabs styled like Quotation Followup. Original markup: RP_ProductionReport.aspx.bak_predesign.
         All control IDs unchanged. -->
    <link rel="stylesheet" href="../css/quotation-page.css?v=1" />
    <link rel="stylesheet" href="../css/report-redesign.css?v=7" />
    <style type="text/css">
        /* report-redesign.css hides a filter card that has no PnlDateFilter panel; keep it visible. */
        .qtn-app .qsx-filtercard { display: block !important; }
        .qtn-app .xps-grid.qrg-fgrid { justify-content: center; column-gap: 14px; }
        .qtn-app .qrg-date input.txtbox_disable { height: 30px; box-sizing: border-box; width: 120px; }
        .qtn-app .xps-body { overflow-x: auto; }
        .qtn-app .xps-body > div > table.qfu-grid, .qtn-app .xps-body table[id$="gvwJobItems"] { margin-left: auto !important; margin-right: auto !important; }
        /* ===== Detail-row tabs (Item Details / Other Details / Contacts / FollowUp History) =====
           Restyled to the grid's look: inactive tabs light blue with steel-blue text, the active
           tab the grid-header blue (#24598c) with white text, thin header-blue line under the
           strip. Covers both DevExpress renders (lightweight li.dxtc-* and classic td.dxtc*). */
        .qfu-grid [class*="dxtc"] li.dxtc-tab,
        .qfu-grid [class*="dxtc"] td[class*="dxtcTab"]:not([class*="dxtcTabs"]) {
            background: #eef4fa !important; background-image: none !important;
            border: 1px solid #c9d7e5 !important; border-bottom: 0 !important;
            border-radius: 6px 6px 0 0 !important; margin-right: 3px !important;
        }
        .qfu-grid [class*="dxtc"] li.dxtc-tab a, .qfu-grid [class*="dxtc"] li.dxtc-tab span,
        .qfu-grid [class*="dxtc"] td[class*="dxtcTab"]:not([class*="dxtcTabs"]),
        .qfu-grid [class*="dxtc"] td[class*="dxtcTab"]:not([class*="dxtcTabs"]) a,
        .qfu-grid [class*="dxtc"] td[class*="dxtcTab"]:not([class*="dxtcTabs"]) span {
            color: #24598c !important; font-weight: 600; font-size: 12px; text-decoration: none !important;
        }
        .qfu-grid [class*="dxtc"] li.dxtc-tab:hover,
        .qfu-grid [class*="dxtc"] td[class*="dxtcTabHover"] { background: #dbe9f8 !important; }
        .qfu-grid [class*="dxtc"] li.dxtc-activeTab,
        .qfu-grid [class*="dxtc"] td[class*="dxtcActiveTab"] {
            background: #24598c !important; background-image: none !important;
            border: 1px solid #24598c !important; border-bottom: 0 !important;
            border-radius: 6px 6px 0 0 !important; margin-right: 3px !important;
        }
        .qfu-grid [class*="dxtc"] li.dxtc-activeTab a, .qfu-grid [class*="dxtc"] li.dxtc-activeTab span,
        .qfu-grid [class*="dxtc"] td[class*="dxtcActiveTab"],
        .qfu-grid [class*="dxtc"] td[class*="dxtcActiveTab"] a,
        .qfu-grid [class*="dxtc"] td[class*="dxtcActiveTab"] span {
            color: #fff !important; font-weight: 600; font-size: 12px; text-decoration: none !important;
        }
        /* the dark band under the strip -> thin grid-header-blue line; content box light border */
        .qfu-grid [class*="dxtc"] .dxtc-content,
        .qfu-grid [class*="dxtc"] td[class*="dxtcPageContent"],
        .qfu-grid [class*="dxtc"] td[class*="dxtcContent"] {
            border: 1px solid #c9d7e5 !important; border-top: 2px solid #24598c !important;
            border-radius: 0 6px 6px 6px; background: #fff !important;
        }
        .qfu-grid [class*="dxtc"] .dxtc-strip, .qfu-grid [class*="dxtc"] .dxtc-stripContainer,
        .qfu-grid [class*="dxtc"] td[class*="dxtcTabsCell"], .qfu-grid [class*="dxtc"] [class*="dxtcLeftAlignCell"],
        .qfu-grid [class*="dxtc"] td[class*="dxtcSpacer"], .qfu-grid [class*="dxtc"] td[class*="dxtcTabSpacer"] {
            background: transparent !important; background-image: none !important; border-color: transparent !important;
        }

    </style>

    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>

    <div id="qsxFitRoot">
    <div class="qsx-page qtn-app">
    <asp:UpdatePanel ID="UplWorkOrReg" runat="server" UpdateMode="Conditional" ChildrenAsTriggers="false">
        <ContentTemplate>
            <div class="qsx-header">
                <div class="qsx-header__left">
                    <div class="qsx-header__icon">&#128203;</div>
                    <div>
                        <div class="qs-title">Job Status Report</div>
                        <div class="qs-subtitle">Manufacture / Reports</div>
                    </div>
                </div>
            </div>

            <div style="display: none;">
                <asp:HiddenField ID="hidSuppName" runat="server" />
                <asp:HiddenField ID="hidSuppID" runat="server" />
                <asp:HiddenField ID="hidCurrDt" runat="server" />
                <asp:HiddenField ID="hidFinStartDate" runat="server" />
                <asp:HiddenField ID="hidFinEndDate" runat="server" />
                <asp:HiddenField ID="hidDefaultEndDate" runat="server" />
                <asp:HiddenField ID="hidClear" runat="server" />
            </div>

            <!--Filter-->
            <div class="qs-card qs-gap qsx-filtercard">
                <div class="qs-section-hd"><div class="qs-section-hd__dot"></div>Filter</div>
                <div class="qs-card__body">
                    <div class="qrg-fgrid xps-grid" style="grid-template-columns: max-content 160px max-content 170px max-content 170px;">
                        <span class="qs-label">JobStatus</span>
                        <div>
                            <asp:DropDownList ID="cboJobStatus" TabIndex="12" runat="server" CssClass="txtbox">
                                <asp:ListItem Value="-1">All</asp:ListItem>
                                <asp:ListItem Value="0" Text="Open"></asp:ListItem>
                                <asp:ListItem Value="1" Text="Completed"></asp:ListItem>
                            </asp:DropDownList>
                        </div>
                        <span class="qs-label">Date From</span>
                        <div class="qrg-date">
                            <asp:TextBox ID="txtDtFrom" TabIndex="3" runat="server" CssClass="txtbox_disable" MaxLength="50" Enabled="false"></asp:TextBox>
                            <button id="btnDtFrom" class="btn" tabindex="4" type="reset" causesvalidation="false" title="Pick date">&#128197;</button>
                        </div>
                        <span class="qs-label">Date To</span>
                        <div class="qrg-date">
                            <asp:TextBox ID="txtDtTo" TabIndex="5" runat="server" CssClass="txtbox_disable" MaxLength="50" Enabled="false"></asp:TextBox>
                            <button id="btnDtTo" class="btn" tabindex="6" type="reset" causesvalidation="false" title="Pick date">&#128197;</button>
                        </div>
                    </div>
                    <div class="qrg-actions">
                        <asp:Button ID="btnSearch" runat="server" CssClass="btn" Text="Search" TabIndex="11" OnClientClick="return fnvalidate();"></asp:Button>
                        <asp:Button ID="btnClear" runat="server" CssClass="btn" Text="Clear" TabIndex="12" OnClientClick="fnClear();"></asp:Button>
                    </div>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>

    <div class="qrg-err">
        <asp:Label runat="server" ID="lblErrMsg" CssClass="error_msg"></asp:Label>
    </div>

    <!--Result: UplGrid is refreshed by the code-behind (UplGrid.Update()) after Search / Clear. -->
    <div class="qs-card qs-gap">
        <div class="qs-section-hd"><div class="qs-section-hd__dot"></div>Result</div>
        <div class="qs-card__body xps-body">
            <asp:UpdatePanel ID="UplGrid" runat="server" UpdateMode="Conditional">
                                        <ContentTemplate>
                                            <dxwgv:ASPxGridView ID="gvwJobItems" runat="server" CssClass="qfu-grid" AutoGenerateColumns="false" KeyFieldName="JobDetailID" SettingsPager-PageSize="10" ClientInstanceName="gvwJobItems">
                                                <Columns>
                                                    <dxwgv:GridViewDataColumn FieldName="JobType" Caption="JobType" VisibleIndex="0" Width="60">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                        <CellStyle HorizontalAlign="Left"></CellStyle>
                                                    </dxwgv:GridViewDataColumn>
                                                    <dxwgv:GridViewDataColumn FieldName="JobNo" Caption="JobNo" VisibleIndex="1" Width="50">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                        <CellStyle HorizontalAlign="Left"></CellStyle>
                                                    </dxwgv:GridViewDataColumn>
                                                    <dxwgv:GridViewDataDateColumn FieldName="Date" Caption="Date" PropertiesDateEdit-DisplayFormatString="dd-MMM-yyyy" VisibleIndex="2" Width="90" 
Settings-AllowAutoFilter="False">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                        <CellStyle HorizontalAlign="Left"></CellStyle>
                                                    </dxwgv:GridViewDataDateColumn>
                                                    <dxwgv:GridViewDataColumn FieldName="Against" Caption="Against" VisibleIndex="3" Width="80">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                        <CellStyle HorizontalAlign="Left"></CellStyle>
                                                    </dxwgv:GridViewDataColumn>
                                                    <dxwgv:GridViewDataColumn FieldName="Ag.Ref" Caption="Ag.Ref" VisibleIndex="4" Width="60">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                        <CellStyle HorizontalAlign="Left"></CellStyle>
                                                    </dxwgv:GridViewDataColumn>
                                                    <dxwgv:GridViewDataColumn FieldName="Customer" Caption="Customer" VisibleIndex="5" Width="200">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                        <CellStyle HorizontalAlign="Left"></CellStyle>
                                                    </dxwgv:GridViewDataColumn>
                                                    <dxwgv:GridViewDataColumn FieldName="PartNumber" Caption="PartNo" VisibleIndex="6" Width="70">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                        <CellStyle HorizontalAlign="Left"></CellStyle>
                                                    </dxwgv:GridViewDataColumn>
                                                    <dxwgv:GridViewDataColumn FieldName="Item" Caption="Item" VisibleIndex="7" Width="200">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                        <CellStyle HorizontalAlign="Left"></CellStyle>
                                                    </dxwgv:GridViewDataColumn>
                                                    <dxwgv:GridViewDataColumn FieldName="Spec" Caption="Spec" VisibleIndex="8" Width="200">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                        <CellStyle HorizontalAlign="Left"></CellStyle>
                                                    </dxwgv:GridViewDataColumn>
                                                    <dxwgv:GridViewDataColumn FieldName="UOM" Caption="UOM" VisibleIndex="9" Width="60">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                        <CellStyle HorizontalAlign="Left"></CellStyle>
                                                    </dxwgv:GridViewDataColumn>
                                                    <dxwgv:GridViewDataColumn FieldName="JobQty" Caption="JobQty" VisibleIndex="10" Width="60">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                        <CellStyle HorizontalAlign="Right"></CellStyle>
                                                    </dxwgv:GridViewDataColumn>
                                                    <dxwgv:GridViewDataColumn FieldName="FinQty" Caption="Fin.Qty" VisibleIndex="11" Width="60">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                        <CellStyle HorizontalAlign="Right"></CellStyle>
                                                        <%-- <DataItemTemplate>      
            <asp:HyperLink ID="aFinQty" runat="server" Text='<%#Eval("FinQty")%>' Target="_blank">
            </asp:HyperLink>
       </DataItemTemplate>--%>
                                                    </dxwgv:GridViewDataColumn>
                                                    <dxwgv:GridViewDataColumn FieldName="BalQty" Caption="BalQty" VisibleIndex="12" Width="60">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                        <CellStyle HorizontalAlign="Right"></CellStyle>
                                                    </dxwgv:GridViewDataColumn>
                                                    <dxwgv:GridViewDataColumn FieldName="JobStatus" Caption="JobStatus" VisibleIndex="13" Width="60">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                        <CellStyle HorizontalAlign="Right"></CellStyle>
                                                    </dxwgv:GridViewDataColumn>
                                                    <dxwgv:GridViewDataColumn FieldName="JobID" Visible="false" VisibleIndex="12">
                                                    </dxwgv:GridViewDataColumn>
                                                    <dxwgv:GridViewDataColumn FieldName="JobDetailID" Visible="false" VisibleIndex="13">
                                                    </dxwgv:GridViewDataColumn>

                                                </Columns>
                                                <Templates>
                                                    <DetailRow>
                                                        <dxtc:ASPxPageControl ID="pclProductionReport" runat="server" EnableCallBacks="true">
                                                            <TabPages>
                                                                <dxtc:TabPage Text="JobItem" Visible="true">
                                                                    <ContentCollection>
                                                                        <dxw:ContentControl runat="server">
                                                                            <dxwgv:ASPxGridView ID="gvwStages" runat="server" CssClass="qfu-grid" AutoGenerateColumns="false" OnBeforePerformDataSelect="sbStages" Width="100%">
                                                                                <Columns>
                                                                                    <dxwgv:GridViewDataTextColumn FieldName="Name" Caption="Stage" VisibleIndex="0" Width="100">
                                                                                        <HeaderStyle HorizontalAlign="Center" />
                                                                                        <CellStyle HorizontalAlign="Left"></CellStyle>
                                                                                    </dxwgv:GridViewDataTextColumn>
                                                                                    <dxwgv:GridViewDataTextColumn FieldName="Qty" Caption="Qty" VisibleIndex="1" Width="100">
                                                                                        <HeaderStyle HorizontalAlign="Center" />
                                                                                        <CellStyle HorizontalAlign="Left"></CellStyle>
                                                                                    </dxwgv:GridViewDataTextColumn>

                                                                                    <%--<dxwgv:GridViewDataHyperLinkColumn FieldName="Qty" Caption="Qty" VisibleIndex="1" Width="60">                    
                    <HeaderStyle HorizontalAlign="Center" />
                    <CellStyle HorizontalAlign="Right"></CellStyle>
                    <DataItemTemplate>                    
                    <asp:HyperLink ID="aQty" runat="server" Text='<%#Eval("Qty")%>' Target="_blank">                  
                    </asp:HyperLink>
                    </DataItemTemplate>                  
                    </dxwgv:GridViewDataHyperLinkColumn> --%>
                                                                                </Columns>
                                                                                <SettingsDetail IsDetailGrid="true" />
                                                                                <SettingsBehavior ColumnResizeMode="Control" />
                                                                            </dxwgv:ASPxGridView>
                                                                        </dxw:ContentControl>
                                                                    </ContentCollection>
                                                                </dxtc:TabPage>
                                                                <%--<dxtc:TabPage Text="RMItem" Visible="true">
                <ContentCollection>
                  <dxw:ContentControl runat="server">
                     <dxwgv:ASPxGridView ID="gvwRMItems" runat="server" CssClass="qfu-grid" AutoGenerateColumns="false" OnBeforePerformDataSelect="sbRMItems" Width="100%">
                      <Columns>
                       <dxwgv:GridViewDataTextColumn FieldName="RM Item" Caption="RM Item" VisibleIndex="0" Width="200">
                       <HeaderStyle HorizontalAlign="Center" />
                       <CellStyle HorizontalAlign="Left"></CellStyle>
                       </dxwgv:GridViewDataTextColumn>      
                       <dxwgv:GridViewDataTextColumn FieldName="PlanQty" Caption="Plan.Qty" VisibleIndex="1" Width="60">
                       <HeaderStyle HorizontalAlign="Center" />
                       <CellStyle HorizontalAlign="Right"></CellStyle>
                       </dxwgv:GridViewDataTextColumn>         
                       <dxwgv:GridViewDataHyperLinkColumn FieldName="IssQty" Caption="Iss.Qty" VisibleIndex="2" Width="60">                    
                       <HeaderStyle HorizontalAlign="Center" />
                       <CellStyle HorizontalAlign="Right"></CellStyle>
                       <DataItemTemplate>
                       <asp:HyperLink ID="aIssQty" runat="server" Text='<%#Eval("IssQty")%>' Target="_blank">
                       </asp:HyperLink>
                       </DataItemTemplate>                   
                       </dxwgv:GridViewDataHyperLinkColumn>                            
                       <dxwgv:GridViewDataTextColumn FieldName="Rtn.Qty" Caption="Rtn.Qty" VisibleIndex="3" Width="60">
                       <HeaderStyle HorizontalAlign="Center" />
                       <CellStyle HorizontalAlign="Right"></CellStyle>
                       </dxwgv:GridViewDataTextColumn>                   
                       <dxwgv:GridViewDataTextColumn FieldName="Nett.Iss" Caption="Nett.Iss" VisibleIndex="4" Width="80">
                       <HeaderStyle HorizontalAlign="Center" />
                       <CellStyle HorizontalAlign="Left"></CellStyle>
                       </dxwgv:GridViewDataTextColumn>                   
                      </Columns>
                      <SettingsDetail IsDetailGrid="true" />
                      <SettingsBehavior ColumnResizeMode="Control"/>              
                     </dxwgv:ASPxGridView>                     
                  </dxw:ContentControl> 
                </ContentCollection>
               </dxtc:TabPage>         --%>
                                                            </TabPages>
                                                        </dxtc:ASPxPageControl>
                                                    </DetailRow>
                                                </Templates>
                                                <Settings ShowFooter="True" ShowFilterRow="True" ShowFilterBar="Visible" ShowFilterRowMenu="True" ShowGroupPanel="True" ShowHeaderFilterButton="True" />
                                                <SettingsDetail ShowDetailRow="True" AllowOnlyOneMasterRowExpanded="True" ExportMode="All" />
                                                <SettingsBehavior ColumnResizeMode="Control" />
                                            </dxwgv:ASPxGridView>
                                        </ContentTemplate>
                                    </asp:UpdatePanel>
        </div>
    </div>
    </div>
    </div>
</asp:Content>