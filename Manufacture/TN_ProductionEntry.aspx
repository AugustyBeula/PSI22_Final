<%@ Page Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false" CodeFile="TN_ProductionEntry.aspx.vb" Inherits="Service_TN_ProductionEntry" Title="Production Entry" %>

<%@ Register TagPrefix="usrctrl" TagName="AMDVC" Src="~/Usr_Ctrl/usrctrl_GENAMDVC_RightsVer2.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="GRID" Src="~/Usr_Ctrl/IdeaGrid_Manufacture.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="SearchList" Src="~/Usr_Ctrl/UsrCtrl_SearchListVer2.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="Color" Src="~/Usr_Ctrl/FocusColoring.ascx" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <br />
    <script type="text/javascript" language="javascript" src="../js/ideavalidation.js"></script>
    <script type="text/javascript" language="javascript" src="../js/calendar.js"></script>
    <script type="text/javascript" language="javascript" src="../js/calendar-en.js"></script>
    <script type="text/javascript" language="javascript" src="../js/calendar-setup.js"></script>
    <script type="text/javascript" language="javascript" src="../js/UsrCtrl.js"></script>
    <script type="text/javascript" language="javascript" src="../js/ProductionEntry.js?v=2.1"></script>
    <script type="text/javascript" language="javascript" src="../js/UOMConversion.js"></script>

    <!-- Redesign (matches Invoice / Work Order). Global look comes from
         css/psi-redesign.css (injected by the master for pages listed in App_Code/PSIRedesign.vb);
         this page-scoped sheet adds the card layout. Markup-only change: every server control ID,
         UpdatePanel, TabIndex and JS hook is the same as before
         (backup: TN_ProductionEntry.aspx.bak_predesign_20261204). -->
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
        /* The cards are separate layers (backdrop-filter): lift the Header card above the grid card
           so the Operator drop-down list is not painted under the grid. */
        .qtn-app .qsx-headcard--top { position: relative; z-index: 40; } /* above the grid card (z 30) so header search lists show on top */
        /* Header card: equal-height rows so left/right line up; every field fills its column. */
        .qtn-app .qsx-headcard .qs-form-row { min-height: 44px; align-items: center; }
        .qtn-app .qsx-headcard .qs-form-row__ctrl input,
        .qtn-app .qsx-headcard .qs-form-row__ctrl select { max-width: 100%; box-sizing: border-box; }
        .qtn-app .qsx-headcard .qs-form-row__ctrl > input[type="text"],
        .qtn-app .qsx-headcard .qs-form-row__ctrl select { width: 100% !important; }
        /* shiftPanel / MachinePanel are server "panel" elements, the wrappers around the Shift / Resource lists. */
        .qtn-app .qsx-headcard .qs-form-row__ctrl panel { display: block; }
        /* Operator search list fills its column. */
        .qtn-app .qsx-sl > div,
        .qtn-app .qsx-sl table { width: 100% !important; }
        .qtn-app .qsx-sl input[id*="txtsearch"] { width: 100% !important; box-sizing: border-box; }
        /* Date box: text box + calendar button on one line. */
        .qtn-app .qsx-igrp { display: flex; align-items: center; gap: 6px; flex-wrap: nowrap; }
        .qtn-app .qsx-igrp > input[type="text"] { flex: 1 1 auto; width: auto !important; min-width: 0; }
        /* divdt is shown/hidden from VB (Style display); only fix its position. */
        .qtn-app .qsx-igrp > div[id$="divdt"] { flex: 0 0 auto; position: static !important; }
        .qtn-app .qsx-igrp button.btn { height: 28px; min-width: 38px; padding: 0 10px; }
        /* Item grid column headings: each header <th> is <span.lable/><br><hr>[entry box];
           normalise so every heading and every entry box sits on one line (same fix as Work Order). */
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
                <asp:ServiceReference Path="../webservice/ProductionEntryService.asmx" />
                <asp:ServiceReference Path="../WebService/SearchList.asmx"></asp:ServiceReference>
            </Services>
        </asp:ScriptManager>
        <asp:UpdatePanel ID="UpdatePanelSecond" runat="server" UpdateMode="Conditional" ChildrenAsTriggers="false">
            <ContentTemplate>
                <div id="qsxFitRoot"><div class="qsx-page qtn-app">
                <%-- Blue page-header card (matches the Invoice redesign) --%>
                <div class="qsx-header">
                    <div class="qsx-header__left">
                        <div class="qsx-header__icon">&#127981;</div>
                        <div>
                            <div class="qs-title">Production Entry</div>
                            <div class="qs-subtitle">Manufacture / Transaction Entry</div>
                        </div>
                    </div>
                    <div class="qsx-header__right">
                        <%-- Action bar relocated from the old bottom bar. --%>
                        <div class="qsx-header__actions">
                            <asp:UpdatePanel ID="pnlRightsUsrCtrl" runat="server" UpdateMode="Conditional">
                                <ContentTemplate>
                                    <usrctrl:AMDVC ID="AMDVC" runat="server" />
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </div>
                        <%-- Last voucher number pill (was the Last_VNO / arrow images). --%>
                        <span class="qsx-lastno" title="Last voucher number">Last:&nbsp;
                            <asp:UpdatePanel ID="pnlLastVoucherNo" runat="server" UpdateMode="Conditional" RenderMode="Inline">
                                <ContentTemplate>
                                    <asp:Label ID="lblLastVoucherNo" runat="server" Text="" CssClass="lbl_invoice"></asp:Label>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </span>
                    </div>
                </div>
                <table border="0" cellpadding="0" cellspacing="0" width="853" align="center" class="bor_table">
                    <tr style="display: none;">
                        <td class="head">Production Entry</td>
                    </tr>

                    <tr>
                        <td height="20">
                            <asp:HiddenField ID="hidDate" runat="server" />
                            <asp:HiddenField ID="hidqtyoverride" runat="server" />
                            <asp:HiddenField ID="hidSessclr" runat="server" />
                            <asp:HiddenField ID="hidyear" runat="server" />
                            <asp:HiddenField ID="hidGridFill" runat="server" />
                            <asp:HiddenField ID="hidPEID" runat="server"></asp:HiddenField>
                            <asp:HiddenField ID="hidOperatorID" runat="server"></asp:HiddenField>
                            <asp:HiddenField ID="hidGridFormat" runat="server"></asp:HiddenField>
                             <asp:HiddenField ID="hidGID" runat="Server"></asp:HiddenField>
                        </td>
                    </tr>

                    <!--top-->
                    <tr>
                        <td>
                            <div class="qs-card qs-gap qsx-headcard qsx-headcard--top">
                                <div class="qs-section-hd"><div class="qs-section-hd__dot"></div>Header Details</div>
                                <div class="qs-card__body">
                                <%-- Rows follow the tab order, left to right: V.No(1)|Date(2-3),
                                     Department(4)|Shift(5), Resource(6)|Operator(7).
                                     TabIndex values are the original ones. --%>
                                <div class="qsx-head-grid">
                                    <!--Left-->
                                    <div class="qsx-col">
                                        <div class="qs-form-row">
                                            <div class="qs-form-row__label"><span class="qs-label">V.No</span></div>
                                            <div class="qs-form-row__ctrl">
                                                <asp:TextBox ID="txtVNo" TabIndex="1" runat="server" Width="75" CssClass="txtbox" Enabled="false"></asp:TextBox>
                                            </div>
                                        </div>
                                        <div class="qs-form-row">
                                            <div class="qs-form-row__label"><span class="qs-label">Department</span></div>
                                            <div class="qs-form-row__ctrl">
                                                <asp:UpdatePanel ID="pnlDepartment" runat="server" UpdateMode="conditional">
                                                    <ContentTemplate>
                                                        <asp:DropDownList ID="cboDepartment" runat="server" Width="200" CssClass="txtbox" TabIndex="4">
                                                        </asp:DropDownList>
                                                    </ContentTemplate>
                                                </asp:UpdatePanel>
                                            </div>
                                        </div>
                                        <div class="qs-form-row">
                                            <div class="qs-form-row__label"><span class="qs-label"><asp:Label ID="lblMachine" runat="server" Text="Resource"></asp:Label></span></div>
                                            <div class="qs-form-row__ctrl">
                                                <asp:UpdatePanel ID="pnlMachine" runat="server" UpdateMode="Conditional">
                                                    <ContentTemplate>
                                                        <panel id="MachinePanel" runat="server">
                                                            <asp:DropDownList ID="cboResource" runat="server" Width="200" CssClass="txtbox" TabIndex="6">
                                                                <asp:ListItem Value="0" Text="Select"></asp:ListItem>
                                                            </asp:DropDownList>
                                                        </panel>
                                                    </ContentTemplate>
                                                </asp:UpdatePanel>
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
                                                            <asp:TextBox ID="txtreqdt" TabIndex="2" runat="server" CssClass="txtbox_disable" Enabled="false" MaxLength="50" BorderWidth="1px"></asp:TextBox>
                                                            <div style="display: inline-block;" id="divdt" runat="server">
                                                                <button id="btnreqdt" class="btn" tabindex="3" type="reset" causesvalidation="false" title="Pick date">&#128197;</button>
                                                            </div>
                                                        </div>
                                                    </ContentTemplate>
                                                </asp:UpdatePanel>
                                            </div>
                                        </div>
                                        <div class="qs-form-row">
                                            <div class="qs-form-row__label"><span class="qs-label"><asp:Label ID="lblShift" runat="server" Text="Shift"></asp:Label></span></div>
                                            <div class="qs-form-row__ctrl">
                                                <asp:UpdatePanel ID="pnlShift" runat="server" UpdateMode="Conditional">
                                                    <ContentTemplate>
                                                        <panel id="shiftPanel" runat="server">
                                                            <asp:DropDownList ID="cboShift" runat="server" Width="200" CssClass="txtbox" TabIndex="5">
                                                                <asp:ListItem Value="0" Text="Select"></asp:ListItem>
                                                            </asp:DropDownList>
                                                        </panel>
                                                    </ContentTemplate>
                                                </asp:UpdatePanel>
                                            </div>
                                        </div>
                                        <div class="qs-form-row">
                                            <div class="qs-form-row__label"><span class="qs-label"><asp:Label ID="lblOperator" runat="server" Text="Operator"></asp:Label></span></div>
                                            <div class="qs-form-row__ctrl qsx-sl">
                                                <usrctrl:SearchList ID="usrctrlOperator" runat="server" WebServiceName="ProductionEntryService" WebFunctionName="fnOperators" ItemSelectedJsFn="fnSelectOperator()" TabIndex="7" ValidateJsFn="fnValidateOperators()" />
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
                            <table class="qsx-gridwrap" cellspacing="0" cellpadding="0" border="0">
                                <tr>
                                    <td>
                                        <div class="qs-card qs-gap qsx-gridcard">
                                            <div class="qs-section-hd"><div class="qs-section-hd__dot"></div>Production Items</div>
                                            <div class="qs-card__body" id="qsxLineBody" style="padding: 10px 12px; overflow-x: auto; max-width: 100%;">
                                                <asp:UpdatePanel ID="pnlIdeaGrid" runat="server">
                                                    <ContentTemplate>
                                                        <usrctrl:GRID ID="THIRDLEVEL" runat="server"></usrctrl:GRID>
                                                    </ContentTemplate>
                                                </asp:UpdatePanel>
                                            </div>
                                        </div>
                                    </td>
                                </tr>
                                <tr>
                                    <td align="center" class="hiddencol">
                                        <asp:UpdatePanel ID="pnlSummaryGrid" runat="server" UpdateMode="conditional">
                                            <ContentTemplate>
                                                <asp:GridView ID="grdSummaryGrid" runat="server" AutoGenerateColumns="false">
                                                    <Columns>
                                                        <asp:BoundField DataField="JobID" HeaderText="" Visible="false" />
                                                        <asp:BoundField DataField="JobNo" HeaderText="Job No" />
                                                        <asp:BoundField DataField="JobDetID" HeaderText="" Visible="false" />
                                                        <asp:BoundField DataField="PartNumber" HeaderText="PartNumber" />
                                                        <asp:BoundField DataField="ItemId" HeaderText="" Visible="false" />
                                                        <asp:BoundField DataField="Item" HeaderText="Item" />
                                                        <asp:BoundField DataField="StageID" HeaderText="Job No" Visible="false" />
                                                        <asp:BoundField DataField="Stage" HeaderText="Stage" />
                                                        <asp:BoundField DataField="Qty" HeaderText="Qty" />
                                                        <asp:BoundField DataField="UOM" HeaderText="UOM" />
                                                    </Columns>
                                                </asp:GridView>
                                            </ContentTemplate>
                                        </asp:UpdatePanel>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                    <!--End Middle-->

                    <tr>
                        <td height="10"></td>
                    </tr>

                </table>
                </div></div><%-- /qsx-page /qsxFitRoot --%>
            </ContentTemplate>
        </asp:UpdatePanel>
        <usrctrl:Color ID="GridColor" runat="server"></usrctrl:Color>
    </div>
    <br />
</asp:Content>
