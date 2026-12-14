<%@ Page Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false"
    CodeFile="TN_Stock_Inward_Stock.aspx.vb" Inherits="Stock_TN_Stock_Inward_Stock"
    Title="Stock Inward Stock Point" %>

<%@ Register TagPrefix="usrctrl" TagName="Color" Src="~/Usr_Ctrl/FocusColoring.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="GRID" Src="~/Usr_Ctrl/IdeaGrid_Stock.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="AMDVC" Src="~/Usr_Ctrl/usrctrl_GENAMDVC_RightsVer2.ascx" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <br />

    <script language='javascript' src="../js/ideavalidation.js"></script>

    <script language='javascript' src="../js/calendar.js"></script>

    <script language='javascript' src="../js/calendar-en.js"></script>

    <script language='javascript' src="../js/calendar-setup.js"></script>

    <script language='javascript' src="../js/Stockinward.js?v=1"></script>

    <script language='javascript' src="../js/UsrCtrl.js"></script>

    <!-- Redesign (matches Invoice / Item Conversion / Physical Stock). Global look comes from
         css/psi-redesign.css (injected by the master for pages listed in App_Code/PSIRedesign.vb);
         this page-scoped sheet adds the card layout. Markup-only change: every server control ID,
         UpdatePanel and JS hook is the same as before
         (backup: TN_Stock_Inward_Stock.aspx.bak_predesign_20261201). -->
    <link rel="stylesheet" href="../css/quotation-page.css?v=1" />
    <style type="text/css">
        /* Legacy 853 frame stretches to full width; drop the bor_table chrome so only the cards show. */
        .qtn-app table.bor_table[width="853"] {
            table-layout: fixed; width: 100% !important;
            background: transparent !important; border: none !important; box-shadow: none !important;
            -webkit-backdrop-filter: none !important; backdrop-filter: none !important;
        }
        /* The item grid scrolls inside its own card, never the page. */
        .qtn-app table.qsx-gridwrap { table-layout: fixed; width: 100% !important; }
        .qtn-app table.qsx-gridwrap > tbody > tr > td { max-width: 100%; }
        #qsxLineBody { overflow-x: auto; overflow-y: hidden; max-width: 100%; width: 100%; }
        .qtn-app .qsx-gridcard { overflow-x: auto; max-width: 100%; }
        /* Header / footer cards: equal-height rows so left/right line up; every field fills its column. */
        .qtn-app .qsx-headcard .qs-form-row { min-height: 44px; align-items: center; }
        .qtn-app .qsx-headcard .qs-form-row__ctrl input,
        .qtn-app .qsx-headcard .qs-form-row__ctrl select,
        .qtn-app .qsx-headcard .qs-form-row__ctrl textarea { max-width: 100%; box-sizing: border-box; }
        .qtn-app .qsx-headcard .qs-form-row__ctrl > input,
        .qtn-app .qsx-headcard .qs-form-row__ctrl > select,
        .qtn-app .qsx-headcard .qs-form-row__ctrl > textarea { width: 100% !important; }
        .qtn-app .qsx-igrp { display: flex; align-items: center; gap: 6px; flex-wrap: nowrap; }
        .qtn-app .qsx-igrp > input[id$="txtreqdt"] { flex: 1 1 auto; width: auto !important; min-width: 0; }
        /* divdt is shown/hidden from VB (display table-cell / none); only fix its position. */
        .qtn-app .qsx-igrp > div[id$="divdt"] { flex: 0 0 auto; position: static !important; }
        .qtn-app .qsx-headcard button#btnreqdt { height: 28px; min-width: 38px; padding: 0 10px; }
        /* Item grid column headings: each header <th> is <span.lable/><br><hr>[entry box];
           normalise so every heading and every entry box sits on one line (same fix as Item Conversion). */
        html body .qtn-app #qsxLineBody [id*="GV_IdeaGrid"] > tbody > tr.grd_head > th {
            vertical-align: top !important;
            padding-top: 8px !important; padding-bottom: 8px !important;
        }
        #qsxLineBody [id*="GV_IdeaGrid"] tr.grd_head > th > span.lable {
            display: block; height: 18px; line-height: 18px; white-space: nowrap; text-align: center;
        }
        #qsxLineBody [id*="GV_IdeaGrid"] tr.grd_head > th > br { display: none; }
        #qsxLineBody [id*="GV_IdeaGrid"] tr.grd_head > th > hr {
            margin: 4px 0 6px !important; height: 0; border: 0; border-top: 1px solid rgba(255,255,255,.55);
        }
        #qsxLineBody [id*="GV_IdeaGrid"] tr.grd_head > th table {
            margin: 0 !important; border-spacing: 0 !important; border-collapse: collapse !important;
        }
        #qsxLineBody [id*="GV_IdeaGrid"] tr.grd_head > th table td {
            padding: 0 2px !important; vertical-align: top !important; border: 0 !important;
        }
        #qsxLineBody [id*="GV_IdeaGrid"] tr.grd_head > th input[type="text"],
        #qsxLineBody [id*="GV_IdeaGrid"] tr.grd_head > th select {
            height: 26px !important; box-sizing: border-box; margin: 0 !important; vertical-align: top;
        }
        #qsxLineBody [id*="GV_IdeaGrid"] tr.grd_head > th input[type="submit"] {
            height: 26px !important; min-width: 26px; padding: 0 6px !important; margin: 0 !important;
        }
        /* Flat blue grid headers (no legacy gradient), same as Invoice. */
        .qtn-app .grd_head,
        .qtn-app td.grd_head,
        .qtn-app th.grd_head { background: #2563eb !important; background-image: none !important; }
    </style>

    <div>
        <asp:ScriptManager ID="ScriptManager1" EnablePartialRendering="true" runat="server">
            <Services>
                <asp:ServiceReference Path="~/webservice/STInService.asmx" />
            </Services>
        </asp:ScriptManager>
        <asp:UpdatePanel ID="UpdatePanelSecond" runat="server" UpdateMode="Conditional">
            <ContentTemplate>
                <div id="qsxFitRoot"><div class="qsx-page qtn-app">
                <%-- Blue page-header card (matches the Invoice redesign) --%>
                <div class="qsx-header">
                    <div class="qsx-header__left">
                        <div class="qsx-header__icon">&#128229;</div>
                        <div>
                            <div class="qs-title">Stock In Stock Point</div>
                            <div class="qs-subtitle">Stock / Transaction Entry</div>
                        </div>
                    </div>
                    <div class="qsx-header__right">
                        <%-- Action bar (AMDVC) relocated from the old bottom bar. pnlAMDVC is shown/hidden server-side. --%>
                        <asp:Panel ID="pnlAMDVC" runat="server">
                            <div class="qsx-header__actions">
                                <asp:UpdatePanel ID="UpdatePanelCtrl" runat="server">
                                    <ContentTemplate>
                                        <usrctrl:AMDVC ID="AMDVC" runat="server"></usrctrl:AMDVC>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </div>
                        </asp:Panel>
                        <%-- Last voucher number pill (was the Last_VNO / arrow images). --%>
                        <span class="qsx-lastno" title="Last voucher number">Last:&nbsp;
                            <asp:UpdatePanel ID="pnlLastVoucherNo" runat="server" UpdateMode="conditional" RenderMode="Inline">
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
                        <tr style="display: none;">
                            <td class="head">Stock Inward Stock Point
                            </td>
                        </tr>
                        <tr>
                            <td height="15">
                                <asp:HiddenField ID="hidStockPoint" runat="server"></asp:HiddenField>
                                <asp:HiddenField ID="hidDate" runat="server"></asp:HiddenField>
                                <asp:HiddenField ID="hidGridFormat" runat="server"></asp:HiddenField>
                                <asp:HiddenField ID="HidGridChangeIndex" runat="server"></asp:HiddenField>
                                <asp:HiddenField ID="hidqtyoverridable" runat="server"></asp:HiddenField>
                                <input id="hidsisp" type="hidden" runat="server" />
                                <input id="hidsosp" type="hidden" runat="server" />
                                <input id="Hidstockoutspid" type="hidden" runat="server" />
                                <asp:HiddenField ID="hidinchargeid" runat="server"></asp:HiddenField>
                                <asp:HiddenField ID="hidGridFill" runat="server"></asp:HiddenField>
                                <asp:HiddenField ID="hidyear" runat="server"></asp:HiddenField>
                                <asp:HiddenField ID="HidPartNumber" runat="Server"></asp:HiddenField>
                                <asp:HiddenField ID="hidGID" runat="Server"></asp:HiddenField>
                            </td>
                        </tr>
                        <!--top-->
                        <tr>
                            <td>
                                <div class="qs-card qs-gap qsx-headcard">
                                    <div class="qs-section-hd"><div class="qs-section-hd__dot"></div>Header Details</div>
                                    <div class="qs-card__body">
                                    <%-- Both columns have 4 rows so each row lines up left/right. --%>
                                    <div class="qsx-head-grid">
                                        <!--Left-->
                                        <div class="qsx-col">
                                            <div class="qs-form-row">
                                                <div class="qs-form-row__label"><span class="qs-label">V.No</span></div>
                                                <div class="qs-form-row__ctrl">
                                                    <asp:TextBox ID="txtVNO" TabIndex="1" runat="server" Width="75" CssClass="txtbox_no"
                                                        Enabled="False"></asp:TextBox>
                                                </div>
                                            </div>
                                            <div class="qs-form-row">
                                                <div class="qs-form-row__label"><span class="qs-label">Stock Point</span></div>
                                                <div class="qs-form-row__ctrl">
                                                    <asp:DropDownList ID="cboStockPoint" TabIndex="5" runat="server" Width="245" CssClass="txtbox">
                                                    </asp:DropDownList>
                                                </div>
                                            </div>
                                            <div class="qs-form-row">
                                                <div class="qs-form-row__label"><span class="qs-label">Stock Point From</span></div>
                                                <div class="qs-form-row__ctrl">
                                                    <asp:DropDownList ID="cboStockPointFrom" TabIndex="7" runat="server" Width="245"
                                                        CssClass="txtbox">
                                                    </asp:DropDownList>
                                                </div>
                                            </div>
                                            <div class="qs-form-row">
                                                <div class="qs-form-row__label"><span class="qs-label">Reference No</span></div>
                                                <div class="qs-form-row__ctrl">
                                                    <asp:TextBox ID="txtReferenceNo" TabIndex="8" runat="server" Width="50" CssClass="txtbox_no"></asp:TextBox>
                                                </div>
                                            </div>
                                        </div>
                                        <!--End Left-->
                                        <!--Right-->
                                        <div class="qsx-col">
                                            <div class="qs-form-row">
                                                <div class="qs-form-row__label"><span class="qs-label">Date</span></div>
                                                <div class="qs-form-row__ctrl">
                                                    <asp:UpdatePanel ID="UpdatePaneldate" runat="server" UpdateMode="Conditional">
                                                        <ContentTemplate>
                                                            <div class="qsx-igrp">
                                                                <asp:TextBox ID="txtreqdt" TabIndex="2" runat="server" Enabled="false" MaxLength="50"
                                                                    BorderWidth="1px" CssClass="txtbox_disable"></asp:TextBox>
                                                                <div style="display: inline-block;" id="divdt" runat="server">
                                                                    <button id="btnreqdt" class="btn" tabindex="3" type="reset" causesvalidation="false" title="Pick date">&#128197;</button>
                                                                </div>
                                                            </div>
                                                        </ContentTemplate>
                                                    </asp:UpdatePanel>
                                                </div>
                                            </div>
                                            <div class="qs-form-row">
                                                <div class="qs-form-row__label"><span class="qs-label">Reference</span></div>
                                                <div class="qs-form-row__ctrl">
                                                    <asp:TextBox ID="txtReference" TabIndex="4" runat="server" Width="273" CssClass="txtbox"
                                                        MaxLength="50"></asp:TextBox>
                                                </div>
                                            </div>
                                            <div class="qs-form-row">
                                                <div class="qs-form-row__label"><span class="qs-label">Incharge</span></div>
                                                <div class="qs-form-row__ctrl">
                                                    <asp:DropDownList ID="cboIncharge" TabIndex="6" runat="server" Width="278" CssClass="txtbox">
                                                    </asp:DropDownList>
                                                </div>
                                            </div>
                                            <div class="qs-form-row">
                                                <div class="qs-form-row__label"><span class="qs-label">From Incharge</span></div>
                                                <div class="qs-form-row__ctrl">
                                                    <asp:TextBox ID="txtInchargeFrom" TabIndex="9" runat="server" Width="100" CssClass="txtbox"></asp:TextBox>
                                                </div>
                                            </div>
                                        </div>
                                        <!--End Right-->
                                    </div><%-- /qsx-head-grid --%>
                                    </div><%-- /qs-card__body --%>
                                </div><%-- /qs-card Header Details --%>
                            </td>
                        </tr>
                        <!--end top-->
                        <!--Middle-->
                        <tr>
                            <td>
                                <table class="qsx-gridwrap" cellspacing="0" cellpadding="0" border="0">
                                    <tr>
                                        <td>
                                            <div class="qs-card qs-gap qsx-gridcard">
                                                <div class="qs-section-hd"><div class="qs-section-hd__dot"></div>Stock Items</div>
                                                <div class="qs-card__body" id="qsxLineBody" style="padding: 10px 12px; overflow-x: auto; max-width: 100%;">
                                                    <usrctrl:GRID ID="THIRDLEVEL" runat="server"></usrctrl:GRID>
                                                </div>
                                            </div>
                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                        <!--End middle-->
                        <!--Bottom-->
                        <tr>
                            <td>
                                <div class="qs-card qs-gap qsx-headcard">
                                    <div class="qs-section-hd"><div class="qs-section-hd__dot"></div>Additional Details</div>
                                    <div class="qs-card__body">
                                    <div class="qsx-head-grid">
                                        <div class="qsx-col">
                                            <div class="qs-form-row qs-form-row--top">
                                                <div class="qs-form-row__label"><span class="qs-label">Remarks</span></div>
                                                <div class="qs-form-row__ctrl">
                                                    <asp:TextBox ID="txtRemarks" TabIndex="28" runat="server" Width="240" CssClass="txtbox"
                                                        MaxLength="1000" TextMode="MultiLine" Height="40"></asp:TextBox>
                                                </div>
                                            </div>
                                        </div>
                                        <div class="qsx-col"></div>
                                    </div><%-- /qsx-head-grid --%>
                                    </div><%-- /qs-card__body --%>
                                </div><%-- /qs-card Additional Details --%>
                            </td>
                        </tr>
                        <tr align="center">
                            <td>
                                <%-- Serial-number summary (kept as before). --%>
                                <asp:UpdatePanel ID="upnlSNOSummary" runat="server" Visible="true" UpdateMode="Conditional">
                                    <ContentTemplate>
                                        <asp:GridView ID="grdSNOSummary" AutoGenerateColumns="False" runat="server">
                                            <RowStyle CssClass="grd_content"></RowStyle>
                                            <HeaderStyle CssClass="grd_head"></HeaderStyle>
                                            <AlternatingRowStyle CssClass="grd_altcolrs"></AlternatingRowStyle>
                                            <Columns>
                                                <asp:BoundField DataField="PartNumber" HeaderText="Part Number">
                                                    <ItemStyle CssClass="pad_width"></ItemStyle>
                                                </asp:BoundField>
                                                <asp:BoundField DataField="VoucherSerialID" HeaderStyle-CssClass="hiddencol" HeaderText="VoucherSerialID">
                                                    <ItemStyle CssClass="hiddencol"></ItemStyle>
                                                </asp:BoundField>
                                                <asp:BoundField DataField="VoucherDetailID" HeaderStyle-CssClass="hiddencol" HeaderText="VoucherDetailID">
                                                    <ItemStyle CssClass="hiddencol"></ItemStyle>
                                                </asp:BoundField>
                                                <asp:BoundField DataField="VoucherID" HeaderStyle-CssClass="hiddencol" HeaderText="VoucherID">
                                                    <ItemStyle CssClass="hiddencol"></ItemStyle>
                                                </asp:BoundField>
                                                <asp:BoundField DataField="VoucherLineID" HeaderStyle-CssClass="hiddencol" HeaderText="VoucherLineID">
                                                    <ItemStyle CssClass="hiddencol"></ItemStyle>
                                                </asp:BoundField>
                                                <asp:BoundField DataField="ItemID" HeaderStyle-CssClass="hiddencol" HeaderText="ItemID">
                                                    <ItemStyle CssClass="hiddencol"></ItemStyle>
                                                </asp:BoundField>
                                                <asp:BoundField DataField="SerialNo" HeaderText="SerialNo">
                                                    <ItemStyle CssClass="pad_width"></ItemStyle>
                                                </asp:BoundField>
                                                <asp:BoundField DataField="Quantity" HeaderText="Quantity">
                                                    <ItemStyle CssClass="pad_width"></ItemStyle>
                                                </asp:BoundField>
                                                <asp:BoundField DataField="EHSerialID" HeaderStyle-CssClass="hiddencol" HeaderText="EHSerialID">
                                                    <ItemStyle CssClass="hiddencol"></ItemStyle>
                                                </asp:BoundField>
                                                <asp:BoundField DataField="HSerialID" HeaderStyle-CssClass="hiddencol" HeaderText="HSerialID">
                                                    <ItemStyle CssClass="hiddencol"></ItemStyle>
                                                </asp:BoundField>
                                                <asp:BoundField DataField="AllowDeletion" HeaderStyle-CssClass="hiddencol" HeaderText="AllowDeletion">
                                                    <ItemStyle CssClass="hiddencol"></ItemStyle>
                                                </asp:BoundField>
                                                <asp:BoundField DataField="ICURRENT_AMD" HeaderStyle-CssClass="hiddencol" HeaderText="ICURRENT_AMD">
                                                    <ItemStyle CssClass="hiddencol"></ItemStyle>
                                                </asp:BoundField>
                                            </Columns>
                                        </asp:GridView>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </td>
                        </tr>
                        <tr>
                            <td height="15"></td>
                        </tr>
                        <!--End bottom-->
                    </tbody>
                </table>
                </div></div><%-- /qsx-page /qsxFitRoot --%>
            </ContentTemplate>
        </asp:UpdatePanel>
        <usrctrl:Color ID="GridColor" runat="server"></usrctrl:Color>
        <br />
    </div>
</asp:Content>
