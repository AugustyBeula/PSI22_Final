<%@ Page Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false"
    CodeFile="TN_Production_Return.aspx.vb" Inherits="Service_TN_Production_Return"
    Title="Production Return" %>

<%@ Register TagPrefix="usrctrl" TagName="GRID" Src="~/Usr_Ctrl/IdeaGrid_Manufacture.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="AMDVC" Src="~/Usr_Ctrl/usrctrl_GENAMDVC_RightsVer2.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="SearchList" Src="~/Usr_Ctrl/UsrCtrl_SearchListVer2.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="Color" Src="~/Usr_Ctrl/FocusColoring.ascx" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <br />

    <script language='javascript' type="text/jscript" src="../js/ideavalidation.js"></script>

    <script language='javascript' type="text/jscript" src="../js/calendar.js"></script>

    <script language='javascript' type="text/jscript" src="../js/calendar-en.js"></script>

    <script language='javascript' type="text/jscript" src="../js/calendar-setup.js"></script>

    <script language='javascript' type="text/jscript" src="../js/ProductionReturn.js?v=2.2"></script>

    <script language='javascript' type="text/jscript" src="../js/UsrCtrl.js"></script>

    <script language='javascript' type="text/jscript" src="../js/UOMConversion.js"></script>

    <!-- Redesign (matches Invoice / Work Order / Stock Out Stock Point). Global look comes from
         css/psi-redesign.css (injected by the master for pages listed in App_Code/PSIRedesign.vb);
         this page-scoped sheet adds the card layout. Markup-only change: every server control ID,
         UpdatePanel, TabIndex and JS hook is the same as before
         (backup: TN_Production_Return.aspx.bak_predesign_20261204). -->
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
           so the Issue No search list is not painted under the grid. */
        .qtn-app .qsx-headcard--top { position: relative; z-index: 40; } /* above the grid card (z 30) so header search lists show on top */
        /* Header / footer cards: equal-height rows so left/right line up; every field fills its column. */
        .qtn-app .qsx-headcard .qs-form-row { min-height: 44px; align-items: center; }
        .qtn-app .qsx-headcard .qs-form-row__ctrl input,
        .qtn-app .qsx-headcard .qs-form-row__ctrl select,
        .qtn-app .qsx-headcard .qs-form-row__ctrl textarea { max-width: 100%; box-sizing: border-box; }
        .qtn-app .qsx-headcard .qs-form-row__ctrl > input[type="text"],
        .qtn-app .qsx-headcard .qs-form-row__ctrl > div > select,
        .qtn-app .qsx-headcard .qs-form-row__ctrl textarea { width: 100% !important; }
        /* Issue No search list fills its column (LOAD button, when shown, sits beside it). */
        .qtn-app .qsx-pair { display: flex; align-items: center; gap: 8px; flex-wrap: nowrap; }
        .qtn-app .qsx-pair > .qsx-sl { flex: 1 1 auto; min-width: 0; }
        .qtn-app .qsx-sl > div,
        .qtn-app .qsx-sl table { width: 100% !important; }
        .qtn-app .qsx-sl input[id*="txtsearch"] { width: 100% !important; box-sizing: border-box; }
        /* Date box: text box + calendar button on one line. */
        .qtn-app .qsx-igrp { display: flex; align-items: center; gap: 6px; flex-wrap: nowrap; }
        .qtn-app .qsx-igrp > input[type="text"] { flex: 1 1 auto; width: auto !important; min-width: 0; }
        /* divdt is shown/hidden from VB (display table-cell / none); only fix its position. */
        .qtn-app .qsx-igrp > div[id$="divdt"] { flex: 0 0 auto; position: static !important; }
        .qtn-app .qsx-igrp button.btn { height: 28px; min-width: 38px; padding: 0 10px; }
        /* Against / Shift / Resource / Stage strip (was the #99CCFF bar). */
        .qtn-app table.qsx-infobar { width: 100% !important; margin-bottom: 10px; }
        .qtn-app table.qsx-infobar > tbody > tr > td {
            background: #eff6ff; border-top: 1px solid #dbeafe; border-bottom: 1px solid #dbeafe; color: #1e3a8a;
        }
        .qtn-app .qsx-jobdet { text-align: center; margin-bottom: 10px; }
        .qtn-app .qsx-jobdet table { margin: 0 auto; }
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
                <asp:ServiceReference Path="../webservice/ProductionReturnService.asmx" />
                <asp:ServiceReference Path="../WebService/SearchList.asmx"></asp:ServiceReference>
            </Services>
        </asp:ScriptManager>
        <asp:UpdatePanel ID="UpdatePanelSecond" runat="server" UpdateMode="Conditional" ChildrenAsTriggers="false">
            <ContentTemplate>
                <div id="qsxFitRoot"><div class="qsx-page qtn-app">
                <%-- Blue page-header card (matches the Invoice redesign) --%>
                <div class="qsx-header">
                    <div class="qsx-header__left">
                        <div class="qsx-header__icon">&#128229;</div>
                        <div>
                            <div class="qs-title">Production Return</div>
                            <div class="qs-subtitle">Manufacture / Transaction Entry</div>
                        </div>
                    </div>
                    <div class="qsx-header__right">
                        <%-- Action bar relocated from the old bottom bar. pnlAMDVC is shown/hidden server-side. --%>
                        <asp:Panel ID="pnlAMDVC" runat="server">
                            <div class="qsx-header__actions">
                                <asp:UpdatePanel ID="UpdatePanelCtrl" runat="server" UpdateMode="conditional">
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
                <table border="0" cellpadding="0" cellspacing="0" width="853" align="center" class="bor_table">
                    <tr style="display: none;">
                        <td class="head">
                            Production Return
                        </td>
                    </tr>
                    <tr>
                        <td height="20">
                            <asp:HiddenField ID="hidspiss" runat="server" />
                            <asp:HiddenField ID="hidFillInfo" runat="server" />
                            <asp:HiddenField ID="hidFillInfo1" runat="server" />
                            <asp:HiddenField ID="hidqtyoverride" runat="server" />
                            <asp:HiddenField ID="hidSessclr" runat="server"></asp:HiddenField>
                            <asp:HiddenField ID="hidjobno" runat="server"></asp:HiddenField>
                            <asp:HiddenField ID="hidjobid" runat="server"></asp:HiddenField>
                            <asp:HiddenField ID="HidJob_chk" runat="server"></asp:HiddenField>
                            <asp:HiddenField ID="HidJob_chkpop" runat="server"></asp:HiddenField>
                            <asp:HiddenField ID="hidDate" runat="server"></asp:HiddenField>
                            <asp:HiddenField ID="hidGridFormat" runat="server"></asp:HiddenField>
                            <asp:HiddenField ID="hiduomscale" runat="server"></asp:HiddenField>
                            <asp:HiddenField ID="hidyear" runat="server"></asp:HiddenField>
                            <asp:HiddenField ID="HidPopUp" runat="server"></asp:HiddenField>
                            <asp:HiddenField ID="hidGridFill" runat="server"></asp:HiddenField>
                            <asp:HiddenField ID="hid_JobDate" runat="server"></asp:HiddenField>
                            <asp:HiddenField ID="hid_ItemId" runat="server"></asp:HiddenField>
                                <asp:HiddenField ID="hidGID" runat="Server"></asp:HiddenField>
                        </td>
                    </tr>
                    <!--Top-->
                    <tr>
                        <td>
                            <div class="qs-card qs-gap qsx-headcard qsx-headcard--top">
                                <div class="qs-section-hd"><div class="qs-section-hd__dot"></div>Header Details</div>
                                <div class="qs-card__body">
                                <%-- Rows follow the tab order, left to right: V.No(1)|Date(2-3),
                                     Reference(4)|Stock Point(5), Returned By(6)|Issue No(7, LOAD 8),
                                     Received By(9)|message. TabIndex values are the original ones. --%>
                                <div class="qsx-head-grid">
                                    <!--Left-->
                                    <div class="qsx-col">
                                        <div class="qs-form-row">
                                            <div class="qs-form-row__label"><span class="qs-label">V.No</span></div>
                                            <div class="qs-form-row__ctrl">
                                                <asp:TextBox ID="txtVNo" TabIndex="1" runat="server" Width="100" CssClass="txtbox"
                                                    Enabled="false"></asp:TextBox>
                                            </div>
                                        </div>
                                        <div class="qs-form-row">
                                            <div class="qs-form-row__label"><span class="qs-label">Reference</span></div>
                                            <div class="qs-form-row__ctrl">
                                                <asp:TextBox ID="txtReference" TabIndex="4" runat="server" Width="250" CssClass="txtbox"></asp:TextBox>
                                            </div>
                                        </div>
                                        <div class="qs-form-row">
                                            <div class="qs-form-row__label"><span class="qs-label">Returned By</span></div>
                                            <div class="qs-form-row__ctrl">
                                                <asp:UpdatePanel ID="pnlReturnedBy" runat="server" UpdateMode="conditional">
                                                    <ContentTemplate>
                                                        <asp:DropDownList ID="cboReturnedBy" TabIndex="6" runat="server" CssClass="txtbox"
                                                            Width="255">
                                                        </asp:DropDownList>
                                                    </ContentTemplate>
                                                </asp:UpdatePanel>
                                            </div>
                                        </div>
                                        <div class="qs-form-row">
                                            <div class="qs-form-row__label"><span class="qs-label">Received By</span></div>
                                            <div class="qs-form-row__ctrl">
                                                <asp:UpdatePanel ID="pnlReceivedBy" runat="server" UpdateMode="conditional">
                                                    <ContentTemplate>
                                                        <asp:DropDownList ID="cboReceivedBy" TabIndex="9" runat="server" CssClass="txtbox"
                                                            Width="255">
                                                        </asp:DropDownList>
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
                                                            <asp:TextBox ID="txtreqdt" TabIndex="2" runat="server" CssClass="txtbox_disable"
                                                                Enabled="false" MaxLength="50" BorderWidth="1px"></asp:TextBox>
                                                            <div style="display: inline-block;" id="divdt" runat="server">
                                                                <button id="btnreqdt" class="btn" tabindex="3" type="reset" causesvalidation="false" title="Pick date">&#128197;</button>
                                                            </div>
                                                        </div>
                                                    </ContentTemplate>
                                                </asp:UpdatePanel>
                                            </div>
                                        </div>
                                        <div class="qs-form-row">
                                            <div class="qs-form-row__label"><span class="qs-label">Stock Point</span></div>
                                            <div class="qs-form-row__ctrl">
                                                <asp:UpdatePanel ID="pnlstockpoint" runat="server" UpdateMode="conditional">
                                                    <ContentTemplate>
                                                        <asp:DropDownList ID="cboStockPoint" TabIndex="5" runat="server" Width="261" CssClass="txtbox">
                                                        </asp:DropDownList>
                                                    </ContentTemplate>
                                                </asp:UpdatePanel>
                                            </div>
                                        </div>
                                        <div class="qs-form-row">
                                            <%-- lblJobNo is shown/hidden from ProductionReturn.js (display), keep it a server label. --%>
                                            <div class="qs-form-row__label"><span class="qs-label"><asp:Label ID="lblJobNo" Width="65" runat="server" Text="Issue No"></asp:Label></span></div>
                                            <div class="qs-form-row__ctrl">
                                                <div class="qsx-pair">
                                                    <div class="qsx-sl">
                                                        <usrctrl:SearchList ID="usrctrlIssueNo" TabIndex="7" runat="server" MaxLength="50"
                                                            UsrCtrlWidth="100" ListHeight="170" DelayTime="250" ItemSelectedJsFn="fnFill();"
                                                            WebServiceName="ProductionReturnService" WebFunctionName="GetIssueNo" ValidateJsFn="fnValidateSDNO()">
                                                        </usrctrl:SearchList>
                                                    </div>
                                                    <div id="divjobno" runat="server" visible="false">
                                                        <button id="btn_Jobno" class="btn" onclick="fnSelectPINO();" type="submit" causesvalidation="false"
                                                            tabindex="8">
                                                            LOAD</button>
                                                    </div>
                                                    <asp:HiddenField ID="txt_jobid" runat="server"></asp:HiddenField>
                                                </div>
                                            </div>
                                        </div>
                                        <div class="qs-form-row">
                                            <div class="qs-form-row__label"></div>
                                            <div class="qs-form-row__ctrl">
                                                <asp:Label ID="lblmsg" runat="server" CssClass="lbl_red"></asp:Label>
                                            </div>
                                        </div>
                                    </div>
                                    <!--End Right-->
                                </div><%-- /qsx-head-grid --%>
                                </div><%-- /qs-card__body --%>
                            </div><%-- /qs-card Header Details --%>
                        </td>
                    </tr>
                    <!--End Top-->
                    <!--Middle-->
                    <tr>
                        <td>
                            <table class="qsx-gridwrap" cellspacing="0" cellpadding="0" border="0">
                                <tr>
                                    <td>
                                        <div class="qs-card qs-gap qsx-gridcard">
                                            <div class="qs-section-hd"><div class="qs-section-hd__dot"></div>Return Items</div>
                                            <div class="qs-card__body" id="qsxLineBody" style="padding: 10px 12px; overflow-x: auto; max-width: 100%;">
                                                <%-- Against / Shift / Resource / Stage strip (was the #99CCFF bar). --%>
                                                <table border="0" cellpadding="0" cellspacing="0" width="853" class="qsx-infobar">
                                                    <tr height="25">
                                                        <td width="170">
                                                            <asp:UpdatePanel ID="UpdatepanelAgainst" runat="server" UpdateMode="conditional">
                                                                <ContentTemplate>
                                                                    <asp:Panel ID="Panel1" runat="server">
                                                                        <table border="0" cellpadding="5" cellspacing="0" width="170">
                                                                            <tr>
                                                                                <td width="170">
                                                                                    <asp:Label ID="lblAgainst1" Font-Size="Small" runat="server" Text="" Font-Name="Tahoma"
                                                                                        Font-Bold="true"></asp:Label>
                                                                                    <asp:HiddenField ID="hid_Against" runat="server"></asp:HiddenField>
                                                                                </td>
                                                                            </tr>
                                                                        </table>
                                                                    </asp:Panel>
                                                                </ContentTemplate>
                                                            </asp:UpdatePanel>
                                                        </td>
                                                        <td width="150">
                                                            <asp:UpdatePanel ID="pnlShift" runat="server" UpdateMode="conditional">
                                                                <ContentTemplate>
                                                                    <asp:Panel ID="shiftPanel" runat="server">
                                                                        <table border="0" cellpadding="5" cellspacing="0" width="150">
                                                                            <tr>
                                                                                <td width="150">
                                                                                    <asp:Label ID="lblShift1" Font-Size="small" runat="server" Text="" Font-Name="Tahoma"
                                                                                        Font-Bold="true"></asp:Label>
                                                                                </td>
                                                                                <asp:UpdatePanel ID="UpdatepanelShift" runat="server" UpdateMode="conditional">
                                                                                    <ContentTemplate>
                                                                                        <asp:Panel ID="Panel5" runat="server">
                                                                                            <td>
                                                                                            </td>
                                                                                        </asp:Panel>
                                                                                    </ContentTemplate>
                                                                                </asp:UpdatePanel>
                                                                            </tr>
                                                                        </table>
                                                                    </asp:Panel>
                                                                </ContentTemplate>
                                                            </asp:UpdatePanel>
                                                        </td>
                                                        <td width="266">
                                                            <asp:UpdatePanel ID="pnlResource" runat="server" UpdateMode="conditional">
                                                                <ContentTemplate>
                                                                    <asp:Panel ID="ResourcePanel" runat="server">
                                                                        <table border="0" cellpadding="5" cellspacing="0" width="266">
                                                                            <tr>
                                                                                <td width="266">
                                                                                    <asp:Label ID="lblResource1" Font-Size="small" runat="server" Text="" Font-Name="Tahoma"
                                                                                        Font-Bold="true"></asp:Label>
                                                                                </td>
                                                                                <asp:UpdatePanel ID="UpdatepanelResource" runat="server" UpdateMode="conditional">
                                                                                    <ContentTemplate>
                                                                                        <asp:Panel ID="Panel4" runat="server">
                                                                                            <td>
                                                                                            </td>
                                                                                        </asp:Panel>
                                                                                    </ContentTemplate>
                                                                                </asp:UpdatePanel>
                                                                            </tr>
                                                                        </table>
                                                                    </asp:Panel>
                                                                </ContentTemplate>
                                                            </asp:UpdatePanel>
                                                        </td>
                                                        <td width="266">
                                                            <asp:UpdatePanel ID="pnlStage" runat="server" UpdateMode="conditional">
                                                                <ContentTemplate>
                                                                    <asp:Panel ID="StagePanel" runat="server">
                                                                        <table border="0" cellpadding="5" cellspacing="0" width="266">
                                                                            <tr>
                                                                                <td width="266">
                                                                                    <asp:Label ID="lblStage1" Font-Size="small" runat="server" Text="" Font-Name="Tahoma"
                                                                                        Font-Bold="true"></asp:Label>
                                                                                </td>
                                                                                <asp:UpdatePanel ID="UpdatepanelStage" runat="server" UpdateMode="conditional">
                                                                                    <ContentTemplate>
                                                                                        <asp:Panel ID="Panel3" runat="server">
                                                                                            <td>
                                                                                            </td>
                                                                                        </asp:Panel>
                                                                                    </ContentTemplate>
                                                                                </asp:UpdatePanel>
                                                                            </tr>
                                                                        </table>
                                                                    </asp:Panel>
                                                                </ContentTemplate>
                                                            </asp:UpdatePanel>
                                                        </td>
                                                    </tr>
                                                </table>
                                                <%-- Job details (shown/hidden from VB via grdJobDetails display). --%>
                                                <div class="qsx-jobdet">
                                                    <asp:UpdatePanel ID="upnlGrdJobDet" runat="server" UpdateMode="Conditional">
                                                        <ContentTemplate>
                                                            <asp:GridView runat="server" ID="grdJobDetails" AutoGenerateColumns="false">
                                                                <Columns>
                                                                    <asp:BoundField HeaderText="ItemName" DataField="Name" ShowHeader="True">
                                                                        <ItemStyle HorizontalAlign="Left" VerticalAlign="Middle"></ItemStyle>
                                                                    </asp:BoundField>
                                                                    <asp:BoundField HeaderText="Batch Qty" DataField="Quantity" ShowHeader="True">
                                                                        <ItemStyle HorizontalAlign="Right" VerticalAlign="Middle"></ItemStyle>
                                                                    </asp:BoundField>
                                                                </Columns>
                                                                <RowStyle CssClass="grd_content"></RowStyle>
                                                                <HeaderStyle CssClass="grd_head"></HeaderStyle>
                                                                <AlternatingRowStyle CssClass="grd_altcolrs"></AlternatingRowStyle>
                                                            </asp:GridView>
                                                        </ContentTemplate>
                                                    </asp:UpdatePanel>
                                                </div>
                                                <asp:UpdatePanel ID="upnlGrid" runat="server" UpdateMode="conditional">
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
                    <!--End Middle-->
                    <!--Bottom-->
                    <tr>
                        <td>
                            <div class="qs-card qs-gap qsx-headcard">
                                <div class="qs-section-hd"><div class="qs-section-hd__dot"></div>Additional Details</div>
                                <div class="qs-card__body">
                                <div class="qsx-head-grid">
                                    <!--Left-->
                                    <div class="qsx-col">
                                        <div class="qs-form-row qs-form-row--top">
                                            <div class="qs-form-row__label"><span class="qs-label">Remarks</span></div>
                                            <div class="qs-form-row__ctrl">
                                                <asp:UpdatePanel ID="UpdatepanelRemark" runat="server" UpdateMode="conditional">
                                                    <ContentTemplate>
                                                        <asp:Panel ID="Panel2" runat="server">
                                                            <asp:TextBox ID="txtRemarks" TabIndex="40" runat="server" Width="257" CssClass="txtbox"
                                                                TextMode="MultiLine" Height="40"></asp:TextBox>
                                                        </asp:Panel>
                                                    </ContentTemplate>
                                                </asp:UpdatePanel>
                                            </div>
                                        </div>
                                    </div>
                                    <!--End Left-->
                                    <!--Right-->
                                    <div class="qsx-col">
                                    </div>
                                    <!--End Right-->
                                </div><%-- /qsx-head-grid --%>
                                </div><%-- /qs-card__body --%>
                            </div><%-- /qs-card Additional Details --%>
                        </td>
                    </tr>
                    <tr>
                        <td height="10">
                        </td>
                    </tr>
                    <!--End Bottom-->
                </table>
                </div></div><%-- /qsx-page /qsxFitRoot --%>
            </ContentTemplate>
        </asp:UpdatePanel>
        <usrctrl:Color ID="GridColor" runat="server"></usrctrl:Color>
    </div>
    <br />
</asp:Content>
