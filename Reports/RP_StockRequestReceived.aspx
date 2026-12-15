<%@ Page Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false" CodeFile="RP_StockRequestReceived.aspx.vb" Inherits="Reports_RP_StockRequestReceived" Title="Stock Request Received" %>

<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dxw" %>

<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dxtc" %>

<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dxwgv" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script language="javascript" type="text/javascript" src="../js/ideavalidation.js"></script>
    <script language="javascript" type="text/javascript" src="../js/calendar.js"></script>
    <script language='javascript' type="text/javascript" src="../js/calendar-en.js"></script>
    <script language='javascript' type="text/javascript" src="../js/calendar-setup.js"></script>
    <script language='javascript' type="text/javascript" src="../js/calendar1.js"></script>
    <script language="javascript" type="text/javascript" src="../js/StockRequestReceived.js"></script>

    <!-- Redesign: qsx header, Filter card, Result card with the grid (and its stock-out detail rows)
         in the shared qfu-grid skin. Original markup: RP_StockRequestReceived.aspx.bak_predesign. All control IDs unchanged. -->    <link rel="stylesheet" href="../css/quotation-page.css?v=1" />
    <link rel="stylesheet" href="../css/report-redesign.css?v=7" />
    <style type="text/css">
        /* report-redesign.css hides a filter card that has no PnlDateFilter panel; keep it visible. */
        .qtn-app .qsx-filtercard { display: block !important; }
        /* Result card: Export tools on the right of the card heading; grid scrolls sideways. */
        .qtn-app .rx-rescard .qs-section-hd { display: flex; align-items: center; }
        .qtn-app .rx-export { margin-left: auto; display: flex; align-items: center; gap: 8px; font-weight: 600; text-transform: none; letter-spacing: 0; }
        .qtn-app .rx-export span { color: #fff; width: auto !important; }
        .qtn-app .rx-export select { height: 24px !important; width: auto !important; min-width: 90px; border-radius: 4px; border: 1px solid #c9d7e5; color: #1d3b5a; }
        .qtn-app .rx-export input.btn { height: 24px; padding: 0 14px; width: auto !important; border-radius: 6px;
            background: #fff !important; color: #2563eb !important; border: 1.5px solid #bfd3f6 !important; font-weight: 600; cursor: pointer; }
        .qtn-app .rx-body { overflow-x: auto; }
        /* Result card only after Search: Search adds rx-shown to the page wrapper (outside the update
           panels, so partial refreshes keep it); Clear removes it. */
        .qtn-app:not(.rx-shown) .rx-rescard { display: none; }
        /* Filter laid out like the old page: Rq From / Rq To, Branch / Bal.Qty, Rq.Status. */
        .qtn-app .srg2-grid.qrg-fgrid { grid-template-columns: max-content 220px max-content 220px; }
        .qtn-app .qrg-date input.txtbox_disable { flex: 1 1 auto; min-width: 0; width: 100% !important; height: 26px; padding: 0 8px; box-sizing: border-box; }
    </style>
    <script type="text/javascript">
        function fnRxShowResult(show) {
            var pg = document.querySelector('.qsx-page.qtn-app');
            if (pg) { if (show) pg.classList.add('rx-shown'); else pg.classList.remove('rx-shown'); }
        }
    </script>
    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>

    <div id="qsxFitRoot">
    <div class="qsx-page qtn-app">
    <asp:UpdatePanel ID="UPlStockRequest" UpdateMode="Conditional" runat="server" ChildrenAsTriggers="false">
        <ContentTemplate>        <div class="qsx-header">
            <div class="qsx-header__left">
                <div class="qsx-header__icon">&#128229;</div>
                <div>
                    <div class="qs-title">Stock Request Received</div>
                    <div class="qs-subtitle">Stock / Reports</div>
                </div>
            </div>
        </div>
            <div style="display: none;">
                <asp:HiddenField ID="hidCurrDt" runat="server" />
                <asp:HiddenField ID="hidFinStartDate" runat="server" />
                <asp:HiddenField ID="hidFinEndDate" runat="server" />
                <asp:HiddenField ID="hidDefaultEndDate" runat="server" />
                <asp:HiddenField ID="hidClear" runat="server" />
            </div>

            <div class="qrg-err">
                <asp:Label ID="lblerrmsg" CssClass="error_msg" runat="server" Text=""></asp:Label>
            </div>

            <!--Filter-->
            <div class="qs-card qs-gap qsx-filtercard">
                <div class="qs-section-hd"><div class="qs-section-hd__dot"></div>Filter</div>
                <div class="qs-card__body">
                    <div class="qrg-fgrid srg2-grid">
                        <span class="qs-label">Rq From</span>
                        <div class="qrg-date">
                            <asp:TextBox ID="txtDtFrom" TabIndex="1" runat="server" CssClass="txtbox_disable" MaxLength="50" Enabled="false"></asp:TextBox>
                            <button id="btnDtFrom" class="btn" tabindex="2" type="reset" causesvalidation="false" title="Pick date">&#128197;</button>
                        </div>
                        <span class="qs-label">Rq To</span>
                        <div class="qrg-date">
                            <asp:TextBox ID="txtDtTo" TabIndex="3" runat="server" CssClass="txtbox_disable" MaxLength="50" Enabled="false"></asp:TextBox>
                            <button id="btnDtTo" class="btn" tabindex="4" type="reset" causesvalidation="false" title="Pick date">&#128197;</button>
                        </div>

                        <span class="qs-label">Branch</span>
                        <div>
                            <asp:UpdatePanel ID="uplBranch" runat="server" UpdateMode="Conditional">
                                <ContentTemplate>
                                    <asp:DropDownList ID="cboBranch" TabIndex="5" runat="server" CssClass="txtbox"></asp:DropDownList>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </div>
                        <span class="qs-label">Bal.Qty</span>
                        <div>
                            <asp:DropDownList ID="cboBalQty" TabIndex="6" runat="server" CssClass="txtbox">
                                <asp:ListItem Selected="True" Value="-1" Text="ALL"></asp:ListItem>
                                <asp:ListItem Value="1" Text=">0"></asp:ListItem>
                                <asp:ListItem Value="2" Text="=0"></asp:ListItem>
                            </asp:DropDownList>
                        </div>

                        <span class="qs-label">Rq.Status</span>
                        <div>
                            <asp:DropDownList ID="cboRqStatus" TabIndex="7" runat="server" CssClass="txtbox">
                                <asp:ListItem Selected="True" Value="-1" Text="ALL"></asp:ListItem>
                                <asp:ListItem Value="0" Text="Open"></asp:ListItem>
                                <asp:ListItem Value="1" Text="Completed"></asp:ListItem>
                                <asp:ListItem Value="2" Text="Cancelled"></asp:ListItem>
                                <asp:ListItem Value="3" Text="ShortClosed"></asp:ListItem>
                            </asp:DropDownList>
                        </div>
                        <span></span>
                        <div></div>
                    </div>
                    <asp:UpdatePanel ID="UplCtrl" runat="server" UpdateMode="Conditional">
                        <ContentTemplate>
                            <div class="qrg-actions">
                                <asp:Button ID="btnSearch" runat="server" CssClass="btn" Text="Search" TabIndex="8" OnClientClick="if (!fnvalidate()) return false; fnRxShowResult(true);"></asp:Button>
                                <asp:Button ID="btnClear" runat="server" CssClass="btn" Text="Clear" TabIndex="9" OnClientClick="fnRxShowResult(false); fnClear();"></asp:Button>
                            </div>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </div>
            </div>

            <!--Result-->
            <div class="qs-card qs-gap rx-rescard">
                <div class="qs-section-hd"><div class="qs-section-hd__dot"></div>Result</div>
                <div class="qs-card__body rx-body">
                    <asp:UpdatePanel ID="UplSR" runat="server" UpdateMode="Conditional">
                        <ContentTemplate>
                            <dxwgv:ASPxGridView ID="gvwStockRequest" ClientInstanceName="gvwStockRequest" AutoGenerateColumns="false" KeyFieldName="StockRequestDetailID" runat="server" Width="100%" CssClass="qfu-grid">                                                <Columns>

                                                    <dxwgv:GridViewDataTextColumn Caption="S.NO" Visible="true" VisibleIndex="0" Width="30px">
                                                    </dxwgv:GridViewDataTextColumn>
                                                    <dxwgv:GridViewDataColumn FieldName="StockRequestDetailID" Caption="RqDID" Visible="False" VisibleIndex="1" Width="30px">
                                                    </dxwgv:GridViewDataColumn>
                                                    <dxwgv:GridViewDataColumn FieldName="StockRequestID" Caption="RqID" Visible="False" VisibleIndex="2" Width="30px">
                                                    </dxwgv:GridViewDataColumn>
                                                    <dxwgv:GridViewDataColumn FieldName="RqFrom" Caption="Rq From" Visible="true" VisibleIndex="3" Width="120px">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                        <CellStyle HorizontalAlign="Left"></CellStyle>
                                                    </dxwgv:GridViewDataColumn>
                                                    <dxwgv:GridViewDataColumn FieldName="RqNo" Caption="Rq No" Visible="true" VisibleIndex="4" Width="50px">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                        <CellStyle HorizontalAlign="Left"></CellStyle>
                                                    </dxwgv:GridViewDataColumn>
                                                    <dxwgv:GridViewDataDateColumn FieldName="RqDate" Caption="Rq Date" Visible="true" VisibleIndex="5" Width="75px" PropertiesDateEdit-DisplayFormatString="dd-MMM-yyyy" Settings-AllowAutoFilter="False">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                        <CellStyle HorizontalAlign="Left"></CellStyle>
                                                    </dxwgv:GridViewDataDateColumn>
                                                    <dxwgv:GridViewDataColumn FieldName="RqTo" Caption="Rq To" Visible="true" VisibleIndex="6" Width="120px">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                        <CellStyle HorizontalAlign="Left"></CellStyle>
                                                    </dxwgv:GridViewDataColumn>
                                                    <dxwgv:GridViewDataColumn FieldName="RqBy" Caption="Rq By" Visible="true" VisibleIndex="7" Width="100px">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                        <CellStyle HorizontalAlign="Left"></CellStyle>
                                                    </dxwgv:GridViewDataColumn>
                                                    <dxwgv:GridViewDataColumn FieldName="Purpose" Caption="Purpose" Visible="true" VisibleIndex="8" Width="140px">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                        <CellStyle HorizontalAlign="Left"></CellStyle>
                                                    </dxwgv:GridViewDataColumn>
                                                    <dxwgv:GridViewDataColumn FieldName="PartNum" Caption="Part Num" Visible="true" VisibleIndex="9" Width="150px">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                        <CellStyle HorizontalAlign="Left"></CellStyle>
                                                    </dxwgv:GridViewDataColumn>
                                                    <dxwgv:GridViewDataColumn FieldName="Item" Caption="Item" Visible="true" VisibleIndex="10" Width="160px">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                        <CellStyle HorizontalAlign="Left"></CellStyle>
                                                    </dxwgv:GridViewDataColumn>
                                                    <dxwgv:GridViewDataColumn FieldName="RqQty" Caption="Rq.Qty" Visible="true" VisibleIndex="11" Width="70px">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                        <CellStyle HorizontalAlign="Right"></CellStyle>
                                                    </dxwgv:GridViewDataColumn>
                                                    <dxwgv:GridViewDataColumn FieldName="DlvdQty" Caption="DlvdQty" Visible="true" VisibleIndex="12" Width="70px">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                        <CellStyle HorizontalAlign="Right"></CellStyle>
                                                    </dxwgv:GridViewDataColumn>
                                                    <dxwgv:GridViewDataColumn FieldName="BalQty" Caption="Bal.Qty" Visible="true" VisibleIndex="13" Width="70px">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                        <CellStyle HorizontalAlign="Right"></CellStyle>
                                                    </dxwgv:GridViewDataColumn>
                                                    <dxwgv:GridViewDataDateColumn FieldName="DueDate" Caption="DueDate" Visible="true" VisibleIndex="14" Width="75px" PropertiesDateEdit-DisplayFormatString="dd-MMM-yyyy" Settings-AllowAutoFilter="false">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                        <CellStyle HorizontalAlign="Left"></CellStyle>
                                                    </dxwgv:GridViewDataDateColumn>
                                                    <dxwgv:GridViewDataColumn FieldName="RqStatus" Caption="Rq.Status" Visible="true" VisibleIndex="15" Width="100px">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                        <CellStyle HorizontalAlign="Left"></CellStyle>
                                                    </dxwgv:GridViewDataColumn>
                                                </Columns>
                                                <Templates>
                                                    <DetailRow>
                                                        <dxtc:ASPxPageControl ID="pclStockRequest" runat="server">
                                                            <TabPages>
                                                                <dxtc:TabPage Text="Details" Visible="true">
                                                                    <ContentCollection>
                                                                        <dxw:ContentControl runat="server">
                                                                            <dxwgv:ASPxGridView ID="gvwStockOut" ClientInstanceName="gvwStockOut" AutoGenerateColumns="false" OnBeforePerformDataSelect="sbStockOut" Width="950" CssClass="qfu-grid" runat="server">
                                                                                <Columns>
                                                                                    <dxwgv:GridViewDataColumn FieldName="OutBr" Caption="OutBr" Visible="true" VisibleIndex="0" Width="150px">
                                                                                        <HeaderStyle HorizontalAlign="Center" />
                                                                                        <CellStyle HorizontalAlign="Left"></CellStyle>
                                                                                    </dxwgv:GridViewDataColumn>

                                                                                    <dxwgv:GridViewDataColumn FieldName="OutNo" Caption="OutNo" Visible="true" VisibleIndex="1" Width="50px">
                                                                                        <HeaderStyle HorizontalAlign="Center" />
                                                                                        <CellStyle HorizontalAlign="Left"></CellStyle>
                                                                                    </dxwgv:GridViewDataColumn>

                                                                                    <dxwgv:GridViewDataDateColumn FieldName="OutDt" Caption="OutDt" Visible="true" VisibleIndex="2" Width="100px" PropertiesDateEdit-DisplayFormatString="dd-MMM-yyyy">
                                                                                        <HeaderStyle HorizontalAlign="Center" />
                                                                                        <CellStyle HorizontalAlign="Left"></CellStyle>
                                                                                    </dxwgv:GridViewDataDateColumn>

                                                                                    <dxwgv:GridViewDataColumn FieldName="SbIncharge" Caption="Incharge" Visible="true" VisibleIndex="3" Width="170px">
                                                                                        <HeaderStyle HorizontalAlign="Center" />
                                                                                        <CellStyle HorizontalAlign="Left"></CellStyle>
                                                                                    </dxwgv:GridViewDataColumn>

                                                                                    <dxwgv:GridViewDataColumn FieldName="Transport" Caption="Transport" Visible="true" VisibleIndex="4" Width="130px">
                                                                                        <HeaderStyle HorizontalAlign="Center" />
                                                                                        <CellStyle HorizontalAlign="Left"></CellStyle>
                                                                                    </dxwgv:GridViewDataColumn>

                                                                                    <dxwgv:GridViewDataColumn FieldName="FormJJNo" Caption="FormJJNo" Visible="true" VisibleIndex="5" Width="50px">
                                                                                        <HeaderStyle HorizontalAlign="Center" />
                                                                                        <CellStyle HorizontalAlign="Left"></CellStyle>
                                                                                    </dxwgv:GridViewDataColumn>

                                                                                    <dxwgv:GridViewDataColumn FieldName="OutQty" Caption="OutQty" Visible="true" VisibleIndex="6" Width="70px">
                                                                                        <HeaderStyle HorizontalAlign="Center" />
                                                                                        <CellStyle HorizontalAlign="Right"></CellStyle>
                                                                                    </dxwgv:GridViewDataColumn>

                                                                                    <dxwgv:GridViewDataColumn FieldName="InQty" Caption="InQty" Visible="true" VisibleIndex="7" Width="70px">
                                                                                        <HeaderStyle HorizontalAlign="Center" />
                                                                                        <CellStyle HorizontalAlign="Right"></CellStyle>
                                                                                    </dxwgv:GridViewDataColumn>

                                                                                    <dxwgv:GridViewDataColumn FieldName="InNo" Caption="InNo" Visible="true" VisibleIndex="8" Width="50px">
                                                                                        <HeaderStyle HorizontalAlign="Center" />
                                                                                        <CellStyle HorizontalAlign="Left"></CellStyle>
                                                                                    </dxwgv:GridViewDataColumn>

                                                                                    <dxwgv:GridViewDataDateColumn FieldName="InDt" Caption="InDt" Visible="true" VisibleIndex="9" Width="120px" PropertiesDateEdit-DisplayFormatString="dd-MMM-yyyy">
                                                                                        <HeaderStyle HorizontalAlign="Center" />
                                                                                        <CellStyle HorizontalAlign="Left"></CellStyle>
                                                                                    </dxwgv:GridViewDataDateColumn>

                                                                                    <dxwgv:GridViewDataColumn FieldName="RqIncharge" Caption="Incharge" Visible="true" VisibleIndex="10" Width="180px">
                                                                                        <HeaderStyle HorizontalAlign="Center" />
                                                                                        <CellStyle HorizontalAlign="Left"></CellStyle>
                                                                                    </dxwgv:GridViewDataColumn>
                                                                                </Columns>

                                                                            </dxwgv:ASPxGridView>
                                                                        </dxw:ContentControl>
                                                                    </ContentCollection>
                                                                </dxtc:TabPage>
                                                            </TabPages>

                                                            <TabPages>
                                                                <dxtc:TabPage Text="Stock" Visible="true">
                                                                    <ContentCollection>
                                                                        <dxw:ContentControl runat="server">
                                                                            <dxwgv:ASPxGridView ID="gvwStock" Caption="Stock" ClientInstanceName="gvwStock" AutoGenerateColumns="true" runat="server">
                                                                            </dxwgv:ASPxGridView>
                                                                        </dxw:ContentControl>
                                                                    </ContentCollection>
                                                                </dxtc:TabPage>
                                                            </TabPages>
                                                        </dxtc:ASPxPageControl>
                                                    </DetailRow>
                                                </Templates>
                                                <Settings ShowFooter="True" ShowFilterBar="Visible" ShowFilterRowMenu="True" ShowFilterRow="True" ShowGroupPanel="True" ShowHeaderFilterButton="True"/>
                                                <SettingsBehavior ColumnResizeMode="Control" />
                                                <SettingsDetail ShowDetailRow="True" AllowOnlyOneMasterRowExpanded="True" ExportMode="All" />
                            </dxwgv:ASPxGridView>
                        </ContentTemplate>
                        <Triggers>
                            <asp:AsyncPostBackTrigger ControlID="btnSearch" EventName="Click" />
                            <asp:AsyncPostBackTrigger ControlID="btnClear" EventName="Click" />
                        </Triggers>
                    </asp:UpdatePanel>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
    </div>
    </div>
</asp:Content>