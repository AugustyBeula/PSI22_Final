<%@ Page Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false"
    CodeFile="TN_GoodsReceivedNote.aspx.vb" Inherits="Service_TN_GoodsReceivedNote"
    Title="Finished Goods Receipt" %>

<%@ Register TagPrefix="usrctrl" TagName="SearchList" Src="~/Usr_Ctrl/UsrCtrl_SearchListVer2.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="GRID" Src="~/Usr_Ctrl/IdeaGrid_Service.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="AMDVC" Src="~/Usr_Ctrl/usrctrl_GENAMDVC_RightsVer2.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="Color" Src="~/Usr_Ctrl/FocusColoring.ascx" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <br />

    <script language='javascript' src="../js/ideavalidation.js"></script>

    <script language='javascript' src="../js/calendar.js"></script>

    <script language='javascript' src="../js/calendar-en.js"></script>

    <script language='javascript' src="../js/calendar-setup.js"></script>

    <script language='javascript' src="../js/UsrCtrl.js"></script>

    <script language='javascript' src="../js/UOMConversion.js"></script>

    <script language='javascript' src="../js/GoodsReceivedNote.js?ver=2.2"></script>

    <!-- Global redesign CSS is in css/stylz.css (loaded by the master); this
         page-scoped sheet makes Finished Goods Receipt match the Sales Order redesign. -->
    <link rel="stylesheet" href="../css/quotation-page.css?v=1" />
    <style type="text/css">
        .qtn-app table.bor_table[width="853"] {
            table-layout: fixed; width: 100% !important;
            background: transparent !important; border: none !important;
            box-shadow: none !important;
            -webkit-backdrop-filter: none !important; backdrop-filter: none !important;
        }
        .qtn-app table.qsx-gridwrap { table-layout: fixed; width: 100% !important; }
        #qsxLineBody { overflow-x: auto; overflow-y: hidden; max-width: 100%; width: 100%; }
        .qtn-app .grd_head, .qtn-app td.grd_head, .qtn-app th.grd_head {
            background: #2563eb !important; background-image: none !important;
        }
        .qtn-app .qsx-headcard .qsx-col,
        .qtn-app .qsx-headcard .qs-form-row__ctrl,
        .qtn-app .qsx-headcard .qsx-igrp,
        .qtn-app .qsx-headcard .qsx-sl { min-width: 0; }
        .qtn-app .qsx-headcard .qs-form-row__ctrl select,
        .qtn-app .qsx-headcard .qs-form-row__ctrl input,
        .qtn-app .qsx-headcard .qs-form-row__ctrl textarea { max-width: 100%; box-sizing: border-box; }
        .qtn-app .qsx-headcard .qs-form-row__ctrl > input.txtbox { width: 100% !important; }
        .qtn-app .qsx-headcard .qsx-igrp { flex-wrap: nowrap; }
        .qtn-app .qsx-headcard .qsx-igrp > input.txtbox_disable { flex: 1 1 auto; min-width: 0; }
        .qtn-app .qsx-headcard .qsx-igrp > .btn,
        .qtn-app .qsx-headcard .qsx-igrp .btn,
        .qtn-app .qsx-headcard .qsx-igrp > div[id*="divdt"] { flex: 0 0 auto; }
    </style>

    <asp:ScriptManager ID="ScriptManager1" EnablePartialRendering="true" runat="server">
        <Services>
            <asp:ServiceReference Path="../webservice/GoodsReceivedNoteService.asmx" />
            <asp:ServiceReference Path="../WebService/SearchList.asmx"></asp:ServiceReference>
        </Services>
    </asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanelSecond" runat="server" UpdateMode="Conditional" ChildrenAsTriggers="false">
        <ContentTemplate>
            <div id="qsxFitRoot"><div class="qsx-page qtn-app">
            <%-- Blue page-header card (matches the Sales Order redesign). The
                 action bar and Last number were moved up here. --%>
            <div class="qsx-header">
                <div class="qsx-header__left">
                    <div class="qsx-header__icon">&#127981;</div>
                    <div>
                        <div class="qs-title">Finished Goods Receipt</div>
                        <div class="qs-subtitle">Manufacture / Transaction Entry</div>
                    </div>
                </div>
                <div class="qsx-header__right">
                    <asp:Panel ID="pnlAMDVC" runat="server">
                        <div class="qsx-header__actions">
                            <asp:UpdatePanel ID="UpdatePanelCtrl" runat="server" UpdateMode="conditional">
                                <ContentTemplate>
                                    <usrctrl:AMDVC ID="AMDVC" runat="server"></usrctrl:AMDVC>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </div>
                    </asp:Panel>
                    <span class="qsx-lastno" title="Last voucher number">
                        Last:&nbsp;
                        <asp:UpdatePanel ID="pnlLastVoucherNo" runat="server" UpdateMode="conditional">
                            <ContentTemplate>
                                <asp:Label ID="lblLastVoucherNo" runat="server" Text="12" CssClass="lbl_invoice"></asp:Label>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </span>
                </div>
            </div>
            <table class="bor_table" cellspacing="0" cellpadding="0" width="853" align="center"
                border="0">
                <tbody>
                    <tr style="display:none;">
                        <td class="head">
                            Finished Goods Receipt
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:HiddenField ID="hidID" runat="server"></asp:HiddenField>
                            <asp:HiddenField ID="hidyear" runat="server"></asp:HiddenField>
                            <asp:HiddenField ID="hidDate" runat="server"></asp:HiddenField>
                            <asp:HiddenField ID="hidqtyoverride" runat="server"></asp:HiddenField>
                            <asp:HiddenField ID="hidSessclr" runat="server"></asp:HiddenField>
                            <asp:HiddenField ID="hidReceivedBy" runat="server"></asp:HiddenField>
                            <asp:HiddenField ID="hidcboReceivedType" runat="server"></asp:HiddenField>
                            <asp:HiddenField ID="hidGridFormat" runat="server"></asp:HiddenField>
                            <asp:HiddenField ID="hidSupervisor" runat="server"></asp:HiddenField>
                            <asp:HiddenField ID="HidSTkClear" runat="server"></asp:HiddenField>
                                <asp:HiddenField ID="hidGID" runat="Server"></asp:HiddenField>
                        </td>
                    </tr>
                    <!--top-->
                    <tr>
                        <td>
                            <div class="qs-card qs-gap qsx-headcard">
                                <div class="qs-section-hd"><div class="qs-section-hd__dot"></div>Header Details</div>
                                <div class="qs-card__body">
                                <div class="qsx-head-grid">
                                    <!--Left-->
                                    <div class="qsx-col">
                                        <div class="qsx-topgrid">
                                            <div class="qs-form-row">
                                                <div class="qs-form-row__label"><span class="qs-label">V.No</span></div>
                                                <div class="qs-form-row__ctrl">
                                                    <asp:TextBox ID="txtVNo" TabIndex="1" runat="server" Enabled="false" CssClass="txtbox" Width="75"></asp:TextBox>
                                                </div>
                                            </div>
                                            <div class="qs-form-row">
                                                <div class="qs-form-row__label"><span class="qs-label">Date</span></div>
                                                <div class="qs-form-row__ctrl">
                                                    <asp:UpdatePanel ID="UpdatePaneldate" runat="server" UpdateMode="Conditional">
                                                        <ContentTemplate>
                                                            <div class="qsx-igrp">
                                                                <asp:TextBox ID="txtreqdt" TabIndex="2" runat="server" CssClass="txtbox_disable" BorderWidth="1px" MaxLength="50" Enabled="false"></asp:TextBox>
                                                                <div style="position: relative; display: inline-block;" id="divdt" runat="server">
                                                                    <button id="btnreqdt" class="btn" tabindex="3" type="reset" causesvalidation="false" title="Pick date">&#128197;</button>
                                                                </div>
                                                            </div>
                                                        </ContentTemplate>
                                                    </asp:UpdatePanel>
                                                </div>
                                            </div>
                                        </div>
                                        <div class="qs-form-row">
                                            <div class="qs-form-row__label"><span class="qs-label">Received Type</span></div>
                                            <div class="qs-form-row__ctrl">
                                                <asp:DropDownList ID="cboReceivedType" TabIndex="4" runat="server" Width="239" CssClass="txtbox">
                                                    <asp:ListItem Value="-1">Select</asp:ListItem>
                                                    <asp:ListItem Value="1">Finished Goods</asp:ListItem>
                                                    <asp:ListItem Value="2">SemiFinished Goods</asp:ListItem>
                                                </asp:DropDownList>
                                            </div>
                                        </div>
                                    </div>
                                    <!--End Left-->
                                    <!--Right-->
                                    <div class="qsx-col">
                                        <div class="qs-form-row">
                                            <div class="qs-form-row__label"><span class="qs-label">Received By</span></div>
                                            <div class="qs-form-row__ctrl">
                                                <div class="qsx-sl">
                                                    <asp:UpdatePanel ID="uplReceivedby" runat="server" UpdateMode="Conditional">
                                                        <ContentTemplate>
                                                            <usrctrl:SearchList ID="usrctrlReceivedBy" TabIndex="5" runat="server" ValidateJsFn="" ItemSelectedJsFn="fnExecutiveselected();" WebFunctionName="fnExecutives" WebServiceName="GoodsReceivedNoteService"></usrctrl:SearchList>
                                                        </ContentTemplate>
                                                    </asp:UpdatePanel>
                                                </div>
                                            </div>
                                        </div>
                                        <div class="qs-form-row">
                                            <div class="qs-form-row__label"><asp:Label ID="lblStockPoint" Text="Stock Point" runat="server" CssClass="qs-label"></asp:Label></div>
                                            <div class="qs-form-row__ctrl">
                                                <asp:UpdatePanel ID="pnlstockpoint" runat="server" UpdateMode="conditional">
                                                    <ContentTemplate>
                                                        <asp:DropDownList ID="cboStockPoint" TabIndex="4" runat="server" onchange="fnValidateReceivedBy()" Width="254" CssClass="txtbox"></asp:DropDownList>
                                                    </ContentTemplate>
                                                </asp:UpdatePanel>
                                            </div>
                                        </div>
                                    </div>
                                    <!--End Right-->
                                </div><%-- /qsx-head-grid --%>
                                </div><%-- /qs-card__body --%>
                            </div><%-- /qs-card Header Details --%>
                        </td>
                    </tr>
                    <!--End top-->
                    <!--Middle-->
                    <tr>
                        <td>
                            <table class="qsx-gridwrap" cellspacing="0" cellpadding="0" width="853" border="0">
                                <tbody>
                                    <tr>
                                        <td>
                                            <div class="qs-card qs-gap">
                                                <div class="qs-section-hd"><div class="qs-section-hd__dot"></div>Line Items</div>
                                                <div class="qs-card__body" id="qsxLineBody" style="padding: 8px; overflow-x: auto; max-width: 100%;">
                                                    <asp:UpdatePanel ID="upnlGrid" runat="server" UpdateMode="conditional">
                                                        <ContentTemplate>
                                                            <usrctrl:GRID ID="THIRDLEVEL" runat="server"></usrctrl:GRID>
                                                        </ContentTemplate>
                                                    </asp:UpdatePanel>
                                                </div>
                                            </div>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td height="20">
                                        </td>
                                    </tr>
                                    <tr>
                                        <td align="center">
                                            <asp:UpdatePanel ID="pnlSummaryGrid" runat="server" UpdateMode="conditional" Visible="false">
                                                <ContentTemplate>
                                                    <asp:GridView ID="grdSummaryGrid" runat="server" AutoGenerateColumns="False" ForeColor="#333333"
                                                        CellPadding="4" GridLines="None">
                                                        <FooterStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White"></FooterStyle>
                                                        <RowStyle BackColor="#F7F6F3" ForeColor="#333333"></RowStyle>
                                                        <Columns>
                                                            <asp:BoundField DataField="JobID" Visible="False"></asp:BoundField>
                                                            <asp:BoundField DataField="JobNo" HeaderText="Job No"></asp:BoundField>
                                                            <asp:BoundField DataField="JobDetID" Visible="False"></asp:BoundField>
                                                            <asp:BoundField DataField="PartNumber" HeaderText="PartNumber"></asp:BoundField>
                                                            <asp:BoundField DataField="ItemId" Visible="False"></asp:BoundField>
                                                            <asp:BoundField DataField="Item" HeaderText="Item"></asp:BoundField>
                                                            <asp:BoundField DataField="Qty" HeaderText="Qty"></asp:BoundField>
                                                            <asp:BoundField DataField="Pack" HeaderText="Pack"></asp:BoundField>
                                                            <asp:BoundField DataField="UOM" HeaderText="UOM"></asp:BoundField>
                                                        </Columns>
                                                        <PagerStyle HorizontalAlign="Center" BackColor="#284775" ForeColor="White"></PagerStyle>
                                                        <SelectedRowStyle BackColor="#E2DED6" Font-Bold="True" ForeColor="#333333"></SelectedRowStyle>
                                                        <HeaderStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White"></HeaderStyle>
                                                        <EditRowStyle BackColor="#999999"></EditRowStyle>
                                                        <AlternatingRowStyle BackColor="White" ForeColor="#284775"></AlternatingRowStyle>
                                                    </asp:GridView>
                                                </ContentTemplate>
                                            </asp:UpdatePanel>
                                        </td>
                                    </tr>
                                </tbody>
                            </table>
                        </td>
                    </tr>
                    <!--End Middle-->
                    <!--Bottom-->
                    <tr>
                        <td>
                            <div class="qs-card qs-gap qsx-headcard">
                                <div class="qs-section-hd"><div class="qs-section-hd__dot"></div>Remarks</div>
                                <div class="qs-card__body">
                                <div class="qsx-head-grid">
                                    <div class="qsx-col">
                                        <div class="qs-form-row qs-form-row--top">
                                            <div class="qs-form-row__label"><span class="qs-label">Remarks</span></div>
                                            <div class="qs-form-row__ctrl">
                                                <asp:TextBox ID="txtRemarks" TabIndex="40" runat="server" CssClass="txtbox" Width="233" Height="40" TextMode="MultiLine"></asp:TextBox>
                                            </div>
                                        </div>
                                    </div>
                                    <div class="qsx-col"></div>
                                </div>
                                </div>
                            </div>
                        </td>
                    </tr>
                    <tr>
                        <td height="10">
                        </td>
                    </tr>
                    <tr>
                        <td align="center">
                            <asp:UpdatePanel ID="upnlSNOSummary" runat="server" UpdateMode="Conditional">
                                <ContentTemplate>
                                    <asp:GridView ID="grdSNOSummary" AutoGenerateColumns="False" runat="server">
                                        <RowStyle CssClass="grd_content"></RowStyle>
                                        <HeaderStyle CssClass="grd_head"></HeaderStyle>
                                        <AlternatingRowStyle CssClass="grd_altcolrs"></AlternatingRowStyle>
                                        <Columns>
                                            <asp:BoundField DataField="PartNumber" HeaderText="Part Number">
                                                <ItemStyle CssClass="pad_width"></ItemStyle>
                                            </asp:BoundField>
                                            <asp:BoundField DataField="VoucherSerialID" HeaderText="JobCardSerialID" HeaderStyle-CssClass="hiddencol">
                                                <ItemStyle CssClass="hiddencol"></ItemStyle>
                                            </asp:BoundField>
                                            <asp:BoundField DataField="VoucherDetailID" HeaderText="OrderDetailID" HeaderStyle-CssClass="hiddencol">
                                                <ItemStyle CssClass="hiddencol"></ItemStyle>
                                            </asp:BoundField>
                                            <asp:BoundField DataField="VoucherID" HeaderText="VoucherID" HeaderStyle-CssClass="hiddencol">
                                                <ItemStyle CssClass="hiddencol"></ItemStyle>
                                            </asp:BoundField>
                                            <asp:BoundField DataField="VoucherLineID" HeaderText="VoucherLineID" HeaderStyle-CssClass="hiddencol">
                                                <ItemStyle CssClass="hiddencol"></ItemStyle>
                                            </asp:BoundField>
                                            <asp:BoundField DataField="ItemID" HeaderText="ItemID" HeaderStyle-CssClass="hiddencol">
                                                <ItemStyle CssClass="hiddencol"></ItemStyle>
                                            </asp:BoundField>
                                            <asp:BoundField DataField="SerialNo" HeaderText="SerialNo">
                                                <ItemStyle CssClass="pad_width"></ItemStyle>
                                            </asp:BoundField>
                                            <asp:BoundField DataField="Quantity" HeaderText="Quantity">
                                                <ItemStyle CssClass="pad_width"></ItemStyle>
                                            </asp:BoundField>
                                            <asp:BoundField DataField="HSerialID" HeaderText="HSerialID" HeaderStyle-CssClass="hiddencol">
                                                <ItemStyle CssClass="hiddencol"></ItemStyle>
                                            </asp:BoundField>
                                            <asp:BoundField DataField="AllowDeletion" HeaderText="AllowDeletion">
                                                <ItemStyle CssClass="pad_width"></ItemStyle>
                                            </asp:BoundField>
                                            <asp:BoundField DataField="ICURRENT_AMD" HeaderText="ICURRENT_AMD" HeaderStyle-CssClass="hiddencol">
                                                <ItemStyle CssClass="hiddencol"></ItemStyle>
                                            </asp:BoundField>
                                            <asp:BoundField DataField="RowNo" HeaderText="RowNo" HeaderStyle-CssClass="hiddencol">
                                                <ItemStyle CssClass="hiddencol"></ItemStyle>
                                            </asp:BoundField>
                                        </Columns>
                                    </asp:GridView>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>
                    </tr>
                    <tr>
                        <td height="10">
                        </td>
                    </tr>
                    <!--End Bottom-->
                </tbody>
            </table>
            </div></div><%-- /qsx-page /qsxFitRoot --%>
        </ContentTemplate>
    </asp:UpdatePanel>
    <usrctrl:Color ID="GridColor" runat="server"></usrctrl:Color>
    <br />
</asp:Content>
