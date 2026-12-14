<%@ Page Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false" CodeFile="Physical_StockFinal.aspx.vb" Inherits="Maintenance_Physical_StockFinal" %>

<%@ Register TagPrefix="usrctrl" TagName="GRID" Src="~/Usr_Ctrl/IdeaGrid_Stock.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="AMDVC" Src="~/Usr_Ctrl/usrctrl_GENAMDVC_RightsVer2.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="Color" Src="~/Usr_Ctrl/FocusColoring.ascx" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceholder1" runat="Server">
    <br />
    <script language='javascript' src="../js/Physicalstock_Final.js?v=5.3"></script>
    <script language='javascript' src="../js/ideavalidation.js"></script>
    <script language='javascript' src="../js/calendar.js"></script>
    <script language='javascript' src="../js/calendar-en.js"></script>
    <script language='javascript' src="../js/calendar-setup.js"></script>
    <script language='javascript' src="../js/Usrctrl.js"></script>

    <!-- Redesign (matches Invoice / Item Conversion). Global look comes from
         css/psi-redesign.css (injected by the master for pages listed in
         App_Code/PSIRedesign.vb); this page-scoped sheet adds the card layout.
         Markup-only change: every server control ID, UpdatePanel and JS hook
         is the same as before (backup: Physical_StockFinal.aspx.bak_predesign_20261130). -->
    <link rel="stylesheet" href="../css/quotation-page.css?v=1" />
    <style type="text/css">
        /* Legacy 800 frame stretches to full width; drop the bor_table chrome so only the cards show. */
        .qtn-app table.bor_table[width="800"] {
            table-layout: fixed; width: 100% !important;
            background: transparent !important; border: none !important; box-shadow: none !important;
            -webkit-backdrop-filter: none !important; backdrop-filter: none !important;
        }
        /* The item grid scrolls inside its own card, never the page. */
        .qtn-app table.qsx-gridwrap { table-layout: fixed; width: 100% !important; }
        .qtn-app table.qsx-gridwrap > tbody > tr > td { max-width: 100%; }
        #qsxLineBody { overflow-x: auto; overflow-y: hidden; max-width: 100%; width: 100%; }
        .qtn-app .qsx-gridcard { overflow-x: auto; max-width: 100%; }
        /* Header Details: equal-height rows, every field fills its column. */
        .qtn-app .qsx-headcard .qs-form-row { min-height: 44px; align-items: center; }
        .qtn-app .qsx-headcard .qs-form-row__ctrl input,
        .qtn-app .qsx-headcard .qs-form-row__ctrl select { max-width: 100%; box-sizing: border-box; }
        .qtn-app .qsx-headcard .qs-form-row__ctrl select { width: 100% !important; }
        .qtn-app .qsx-igrp { display: flex; align-items: center; gap: 6px; flex-wrap: nowrap; }
        .qtn-app .qsx-igrp > input[id$="txtreqdt"] { flex: 1 1 auto; width: auto !important; min-width: 0; }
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
        /* Page-level message label. */
        .qtn-app span[id$="lblerr"]:empty { display: none; }
    </style>

    <div>

        <asp:ScriptManager ID="ScriptManager1" runat="server">
            <Services>
                <asp:ServiceReference Path="../webservice/PhysicalST.asmx"></asp:ServiceReference>
            </Services>


        </asp:ScriptManager>
        <asp:UpdatePanel ID="UpdatePanelSecond" runat="server" UpdateMode="Conditional" ChildrenAsTriggers="false">
            <ContentTemplate>
                <div id="qsxFitRoot"><div class="qsx-page qtn-app">
                <%-- Blue page-header card (matches the Invoice redesign) --%>
                <div class="qsx-header">
                    <div class="qsx-header__left">
                        <div class="qsx-header__icon">&#128203;</div>
                        <div>
                            <div class="qs-title">Physical Stock</div>
                            <div class="qs-subtitle">Stock / Physical Verification</div>
                        </div>
                    </div>
                    <div class="qsx-header__right">
                        <%-- Action bar (AMDVC: Save / List / Reset ...) relocated from the old bottom bar. --%>
                        <div class="qsx-header__actions">
                            <asp:UpdatePanel ID="UpdatePanelCtrl" runat="server" UpdateMode="conditional">
                                <ContentTemplate>
                                    <usrctrl:AMDVC ID="AMDVC" runat="server"></usrctrl:AMDVC>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </div>
                    </div>
                </div>
                <table class="bor_table" cellspacing="0" cellpadding="0" width="800" align="center" border="0">
                    <tbody>
                        <tr style="display: none;">
                            <td class="head">Physical Stock</td>
                        </tr>
                        <tr>
                            <td height="15">
                                <asp:HiddenField ID="hidGridFill" runat="server"></asp:HiddenField>
                                <asp:HiddenField ID="hidyear" runat="server"></asp:HiddenField>
                                <asp:HiddenField ID="hidMaxUomScale" runat="server"></asp:HiddenField>
                                <input id="hidDate" type="hidden" runat="server" />
                                <asp:HiddenField ID="hiddiv" runat="server"></asp:HiddenField>
                                <asp:HiddenField ID="hid_GridFormat" runat="server"></asp:HiddenField>
                                <asp:HiddenField ID="hidSessclr" runat="server"></asp:HiddenField>
                                <asp:HiddenField ID="HiddenSecondLevel" runat="server"></asp:HiddenField>
                                <asp:HiddenField ID="HidChangeIndex" runat="server"></asp:HiddenField>
                                <asp:HiddenField ID="hidSTkclr" runat="server"></asp:HiddenField>
                                <asp:HiddenField ID="hidGID" runat="Server"></asp:HiddenField>
                                <input id="Hi_PID" type="hidden" runat="server" />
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
                                            <div class="qs-form-row">
                                                <div class="qs-form-row__label"><span class="qs-label">Date</span></div>
                                                <div class="qs-form-row__ctrl">
                                                    <asp:UpdatePanel ID="UpdatePanel2" runat="server" UpdateMode="Conditional">
                                                        <ContentTemplate>
                                                            <div class="qsx-igrp">
                                                                <asp:TextBox ID="txtreqdt" TabIndex="1" runat="server" CssClass="txtbox_disable" BorderWidth="1px" MaxLength="50" Enabled="false"></asp:TextBox>
                                                                <div style="display: inline-block;" id="divdt" runat="server">
                                                                    <button id="btnreqdt" class="btn" tabindex="2" type="reset" causesvalidation="false" title="Pick date">&#128197;</button>
                                                                </div>
                                                            </div>
                                                        </ContentTemplate>
                                                    </asp:UpdatePanel>
                                                </div>
                                            </div>
                                        </div>
                                        <!--End Left-->
                                        <!--Right: Branch + Stock Point stay together in UpdatePanel1 (code-behind refreshes it as one) -->
                                        <div class="qsx-col">
                                            <asp:UpdatePanel ID="UpdatePanel1" runat="server" UpdateMode="Conditional">
                                                <ContentTemplate>
                                                    <div class="qs-form-row">
                                                        <div class="qs-form-row__label"><span class="qs-label">Branch</span></div>
                                                        <div class="qs-form-row__ctrl">
                                                            <asp:DropDownList ID="ddpBranch" TabIndex="3" runat="server" CssClass="txtbox" Width="115"></asp:DropDownList>
                                                        </div>
                                                    </div>
                                                    <div class="qs-form-row">
                                                        <div class="qs-form-row__label"><span class="qs-label">Stock Point</span></div>
                                                        <div class="qs-form-row__ctrl">
                                                            <asp:UpdatePanel ID="pnlstockpoint" runat="server" UpdateMode="conditional">
                                                                <ContentTemplate>
                                                                    <asp:DropDownList ID="ddpPhyStock" TabIndex="4" runat="server" CssClass="txtbox" onchange="fngridClear();">
                                                                    </asp:DropDownList>
                                                                </ContentTemplate>
                                                            </asp:UpdatePanel>
                                                            <asp:Button ID="btnLoadList" runat="server" CssClass="hiddencol" Text="Load List" OnClientClick="fn_ItemPopup();"></asp:Button>
                                                        </div>
                                                    </div>
                                                </ContentTemplate>
                                                <Triggers>
                                                    <asp:AsyncPostBackTrigger ControlID="txtreqdt"></asp:AsyncPostBackTrigger>
                                                </Triggers>
                                            </asp:UpdatePanel>
                                        </div>
                                        <!--End Right-->
                                    </div><%-- /qsx-head-grid --%>
                                    </div><%-- /qs-card__body --%>
                                </div><%-- /qs-card Header Details --%>
                            </td>
                        </tr>
                        <!--end top-->
                        <!--middle-->
                        <tr>
                            <td>
                                <table class="qsx-gridwrap" cellspacing="0" cellpadding="0" border="0">
                                    <tr>
                                        <td>
                                            <div class="qs-card qs-gap qsx-gridcard">
                                                <div class="qs-section-hd"><div class="qs-section-hd__dot"></div>Physical Stock Items</div>
                                                <div class="qs-card__body" id="qsxLineBody" style="padding: 10px 12px; overflow-x: auto; max-width: 100%;">
                                                    <asp:UpdatePanel ID="UpdateGrid" runat="server" UpdateMode="Conditional">
                                                        <ContentTemplate>
                                                            <usrctrl:GRID ID="THIRDLEVEL" runat="server"></usrctrl:GRID>
                                                        </ContentTemplate>
                                                    </asp:UpdatePanel>
                                                </div>
                                            </div>
                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                        <!--end middle-->
                        <tr>
                            <td>
                                <asp:Label ID="lblerr" runat="server"></asp:Label></td>
                        </tr>
                        <tr>
                            <td height="10"></td>
                        </tr>
                    </tbody>
                </table>
                </div></div><%-- /qsx-page /qsxFitRoot --%>
            </ContentTemplate>
        </asp:UpdatePanel>
    </div>
    <usrctrl:Color ID="GridColor" runat="server"></usrctrl:Color>
    <br />
</asp:Content>
