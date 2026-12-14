<%@ Page Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false"
    CodeFile="TN_Stock_Modification.aspx.vb" Inherits="Stock_TN_Stock_Modification"
    Title="Stock Modification" %>

<%@ Register TagPrefix="usrctrl" TagName="AMDVC" Src="~/Usr_Ctrl/usrctrl_GENAMDVC_RightsVer2.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="GRID" Src="~/Usr_Ctrl/IdeaGrid_Stock.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="SearchList" Src="~/Usr_Ctrl/UsrCtrl_SearchListVer2.ascx" %>
<%@ Register Src="../Usr_Ctrl/FocusColoring.ascx" TagName="FocusColoring" TagPrefix="uc1" %>
<%@ Register TagPrefix="usrctrl" TagName="SeraialNOGRID" Src="~/Usr_Ctrl/IdeaSerialNo.ascx" %>
<%--<%@ Register TagPrefix="M_usrctrl" TagName="M_SeraialNOGRID" Src="~/Usr_Ctrl/IdeaSerialNo.ascx"  %>--%>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <br />

    <script language='javascript' src="../js/ideavalidation.js"></script>

    <script language='javascript' src="../js/calendar.js"></script>

    <script language='javascript' src="../js/calendar-en.js"></script>

    <script language='javascript' src="../js/calendar-setup.js"></script>

    <script language='javascript' src="../js/Grid_StockModification.js?v=1.3"></script>

    <script language='javascript' src="../js/StockModification.js?v=1.6"></script>

    <script language='javascript' src="../js/Usrctrl.js"></script>

    <!-- Redesign (matches Invoice / Stock Out Stock Point). Global look comes from
         css/psi-redesign.css (injected by the master for pages listed in App_Code/PSIRedesign.vb);
         this page-scoped sheet adds the card layout. Markup-only change: every server control ID,
         UpdatePanel, TabIndex and JS hook is the same as before
         (backup: TN_Stock_Modification.aspx.bak_predesign_20261202). -->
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
        .qtn-app .qsx-headcard .qs-form-row__ctrl > input[type="text"],
        .qtn-app .qsx-headcard .qs-form-row__ctrl > textarea,
        .qtn-app .qsx-headcard .qs-form-row__ctrl > div > select,
        .qtn-app .qsx-headcard .qs-form-row__ctrl > div > textarea,
        .qtn-app .qsx-headcard .qs-form-row__ctrl > div > input[type="text"] { width: 100% !important; }
        .qtn-app .qsx-headcard .qs-form-row__ctrl > select { width: 100% !important; }
        /* Date / As-on: text box + calendar button on one line. */
        .qtn-app .qsx-igrp { display: flex; align-items: center; gap: 6px; flex-wrap: nowrap; }
        .qtn-app .qsx-igrp > input[id$="txtDate"],
        .qtn-app .qsx-igrp > input[id$="txtAsOnDate"] { flex: 1 1 auto; width: auto !important; min-width: 0; }
        /* divdt / divdate are shown/hidden from VB/JS (display table-cell / none); only fix their position. */
        .qtn-app .qsx-igrp > div[id$="divdt"],
        .qtn-app .qsx-igrp > div[id$="divdate"] { flex: 0 0 auto; position: static !important; }
        .qtn-app .qsx-headcard input#btndt,
        .qtn-app .qsx-headcard input#btnAsOndt { height: 28px; min-width: 38px; padding: 0 10px; }
        /* Date-validation message under the Date box. */
        .qtn-app span[id$="lblDateValidation"]:not(:empty) { display: block; margin-top: 4px; color: #b91c1c; font-size: 12px; }
        /* Executive search + "..." + New on one line. */
        .qtn-app .qsx-exe { display: flex; align-items: center; gap: 6px; flex-wrap: nowrap; }
        .qtn-app .qsx-exe > .qsx-sl { flex: 1 1 auto; min-width: 0; }
        .qtn-app .qsx-exe .qsx-sl > div,
        .qtn-app .qsx-exe .qsx-sl table { width: 100% !important; }
        .qtn-app .qsx-exe .qsx-sl input[id*="txtsearch"] { width: 100% !important; box-sizing: border-box; }
        .qtn-app .qsx-exe input.btn { flex: 0 0 auto; height: 28px; padding: 0 10px; }
        /* The cards are separate layers (backdrop-filter), so the Executive drop-down list was painted
           under the grid card below it. Lift the Header Details card above the grid card. */
        .qtn-app .qsx-headcard--top { position: relative; z-index: 40; } /* above the grid card (z 30) so header search lists show on top */
        /* Authorized check box sits after the As-on date (it was its own row). */
        .qtn-app .qsx-auth { display: inline-flex; align-items: center; margin-left: 8px; }
        /* Qty error message above the grid. */
        .qtn-app span[id$="lblQtyError"]:not(:empty) { display: block; margin-bottom: 8px; }
        /* Available-New-Part-Number popup -> modern modal card (same as Stock Out Stock Point). */
        .qtn-app .ANewPartNo {
            position: fixed !important; left: 50% !important; top: 50% !important; right: auto !important; bottom: auto !important;
            transform: translate(-50%, -50%); z-index: 10000 !important; max-width: 94vw;
        }
        .qtn-app .ANewPartNo::before { content: ""; position: fixed; inset: 0; background: rgba(15, 23, 42, .45); z-index: -1; }
        .qtn-app .ANewPartNo > table.bor_table {
            background: #ffffff !important; border: none !important; border-radius: 14px !important;
            box-shadow: 0 24px 60px rgba(2, 20, 60, .35) !important;
        }
        .qtn-app .ANewPartNo td.head {
            background: linear-gradient(135deg, #2563eb 0%, #3b82f6 100%) !important; color: #fff !important;
            font-weight: 600; font-size: 15px; padding: 13px 20px !important; border: none !important; border-radius: 14px 14px 0 0;
        }
        /* Serial No popups -> card look (VB toggles display, so never set it here). */
        .qtn-app .serialno > table.bor_table {
            background: #ffffff !important; border: none !important; border-radius: 12px !important;
            box-shadow: 0 18px 48px rgba(2, 20, 60, .30) !important; overflow: hidden;
        }
        .qtn-app .serialno td.head {
            background: linear-gradient(135deg, #2563eb 0%, #3b82f6 100%) !important; color: #fff !important;
            font-weight: 600; padding: 10px 16px !important; border: none !important;
        }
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
                <asp:ServiceReference Path="../webservice/StockModificationService.asmx" />
                <asp:ServiceReference Path="../webservice/SearchList.asmx" />
            </Services>
        </asp:ScriptManager>
        <asp:UpdatePanel ID="UpdatePanelSecond" runat="server" UpdateMode="Conditional" ChildrenAsTriggers="false">
            <ContentTemplate>
                <div id="qsxFitRoot"><div class="qsx-page qtn-app">
                <%-- Blue page-header card (matches the Invoice redesign) --%>
                <div class="qsx-header">
                    <div class="qsx-header__left">
                        <div class="qsx-header__icon">&#128260;</div>
                        <div>
                            <div class="qs-title">Stock Modification</div>
                            <div class="qs-subtitle">Stock / Transaction Entry</div>
                        </div>
                    </div>
                    <div class="qsx-header__right">
                        <%-- Action bar relocated from the old bottom bar. pnlAMDVC is shown/hidden server-side. --%>
                        <asp:Panel ID="pnlAMDVC" runat="server">
                            <div class="qsx-header__actions">
                                <asp:UpdatePanel ID="UpdatePanelCtrl" runat="server" UpdateMode="Conditional">
                                    <ContentTemplate>
                                        <usrctrl:AMDVC ID="AMDVC" runat="server"></usrctrl:AMDVC>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </div>
                        </asp:Panel>
                    </div>
                </div>
                <table class="bor_table" cellspacing="0" cellpadding="0" width="853" align="center"
                    border="0">
                    <tbody>
                        <tr style="display: none;">
                            <td class="head">Stock Modification</td>
                        </tr>
                        <tr>
                            <td height="15">
                                <asp:HiddenField ID="hidDate" runat="server"></asp:HiddenField>
                                <asp:HiddenField ID="hidfinyear" runat="server"></asp:HiddenField>
                                <asp:HiddenField ID="hidStockModiClear" runat="server"></asp:HiddenField>
                                <asp:HiddenField ID="hidbranch" runat="server"></asp:HiddenField>
                                <asp:HiddenField ID="hidSMNo" runat="server"></asp:HiddenField>
                                <asp:HiddenField ID="hidExecutiveid" runat="server"></asp:HiddenField>
                                <asp:HiddenField ID="hiddelflg" runat="server"></asp:HiddenField>
                                <asp:HiddenField ID="HidPopUp" runat="server" Value="0"></asp:HiddenField>
                                <asp:HiddenField ID="hidGridFill" runat="server"></asp:HiddenField>
                                <asp:HiddenField ID="hidGridFormat" runat="server"></asp:HiddenField>
                                <asp:HiddenField ID="hidqtyoverride" runat="server" Value="0"></asp:HiddenField>
                                <asp:HiddenField ID="hidreateoverride" runat="server" Value="0"></asp:HiddenField>
                                <asp:HiddenField ID="hiduomscale" runat="server"></asp:HiddenField>
                                <asp:HiddenField ID="hid_SessionClear" runat="server"></asp:HiddenField>
                                <asp:HiddenField ID="hid_StockPoint" runat="server"></asp:HiddenField>
                                <asp:HiddenField ID="hidShowAllItems" runat="server"></asp:HiddenField>
                                <asp:HiddenField ID="HidSNoSessionClear" runat="server"></asp:HiddenField>
                                <asp:HiddenField ID="hidDateStatus" runat="Server" Value=""></asp:HiddenField>
                                <asp:HiddenField ID="hidIsSuperVisor" runat="Server" Value=""></asp:HiddenField>
                                <input id="hidOtherDelete" type="hidden" runat="server" />
                                <asp:HiddenField ID="HidPackCount" runat="Server"></asp:HiddenField>
                                <asp:HiddenField ID="HidSerialFlag" runat="Server"></asp:HiddenField>
                                <asp:HiddenField ID="HidPOPack" runat="Server"></asp:HiddenField>
                                <asp:HiddenField ID="HidPOQty" runat="Server"></asp:HiddenField>
                                <asp:HiddenField ID="HidItemID" runat="Server"></asp:HiddenField>
                                <asp:HiddenField ID="HidPODetailID" runat="Server"></asp:HiddenField>
                                <asp:HiddenField ID="HidSNoSessionAdd" runat="Server"></asp:HiddenField>
                                <asp:HiddenField ID="HidSerialNo" runat="Server"></asp:HiddenField>
                                <asp:HiddenField ID="hidSerialSessClear" runat="Server"></asp:HiddenField>
                                <asp:HiddenField ID="Hid_SNoType" runat="Server"></asp:HiddenField>
                                <asp:HiddenField ID="HidPartNumber" runat="Server"></asp:HiddenField>
                                <asp:HiddenField ID="HidSTkClear" runat="server"></asp:HiddenField>
                                <asp:HiddenField ID="hidGID" runat="Server"></asp:HiddenField>
                                <%--<asp:UpdatePanel id="pnlHidden" runat="server" RenderMode="Inline" ChildrenAsTriggers="False" UpdateMode="Conditional">--%>
                                <asp:UpdatePanel ID="pnlHidden" runat="server" UpdateMode="Conditional">
                                    <ContentTemplate>
                                        <asp:HiddenField ID="HidSerialType" runat="Server"></asp:HiddenField>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </td>
                        </tr>
                        <!--top-->
                        <tr>
                            <td>
                                <div class="qs-card qs-gap qsx-headcard qsx-headcard--top">
                                    <div class="qs-section-hd"><div class="qs-section-hd__dot"></div>Header Details</div>
                                    <div class="qs-card__body">
                                    <%-- Rows follow the tab order, left to right: V.No(1)|Date(2,3), Reference(4)|Executive(5),
                                         As on(9,10) + Authorized(11)|Stock Point(12). TabIndex values are the original ones. --%>
                                    <div class="qsx-head-grid">
                                        <!--Left-->
                                        <div class="qsx-col">
                                            <div class="qs-form-row">
                                                <div class="qs-form-row__label"><span class="qs-label">V.No</span></div>
                                                <div class="qs-form-row__ctrl">
                                                    <asp:TextBox ID="txtVNo" TabIndex="1" runat="server" Enabled="false" CssClass="txtbox_no"></asp:TextBox>
                                                </div>
                                            </div>
                                            <div class="qs-form-row">
                                                <div class="qs-form-row__label"><span class="qs-label">Reference</span></div>
                                                <div class="qs-form-row__ctrl">
                                                    <asp:TextBox ID="txtReference" TabIndex="4" runat="server" CssClass="txtbox" MaxLength="50"
                                                        Width="285"></asp:TextBox>
                                                </div>
                                            </div>
                                            <div class="qs-form-row">
                                                <div class="qs-form-row__label"><span class="qs-label">As on</span></div>
                                                <div class="qs-form-row__ctrl">
                                                    <div class="qsx-igrp">
                                                        <asp:UpdatePanel ID="UpdatePanelAsOndate" runat="server" UpdateMode="Conditional" RenderMode="Inline">
                                                            <ContentTemplate>
                                                                <span class="qsx-igrp">
                                                                    <asp:TextBox ID="txtAsOnDate" TabIndex="9" runat="server" Enabled="false" CssClass="txtbox_date"
                                                                        MaxLength="50" BorderWidth="1px"></asp:TextBox>
                                                                    <div style="display: inline-block;" id="divdate" onclick="fnDDSessClear();" runat="server">
                                                                        <input id="btnAsOndt" class="btn" tabindex="10" type="button" value="&#128197;" title="Pick date" causesvalidation="false" />
                                                                        <button id="btnAsOndt1" class="hiddencol" tabindex="10" type="reset" causesvalidation="false">
                                                                            ...</button>
                                                                    </div>
                                                                </span>
                                                            </ContentTemplate>
                                                        </asp:UpdatePanel>
                                                        <%-- Authorized (hidden unless the code shows it) - was its own row under Executive. --%>
                                                        <asp:UpdatePanel ID="pnlAuthorized" runat="server" UpdateMode="Conditional" RenderMode="Inline">
                                                            <ContentTemplate>
                                                                <span class="qsx-auth">
                                                                    <div id="divAuthorized" runat="server" class="hiddencol">
                                                                        <asp:CheckBox ID="chkAuthorized" runat="server" Text="Authorized" CssClass="lbl_chk"
                                                                            TabIndex="11"></asp:CheckBox>
                                                                    </div>
                                                                </span>
                                                            </ContentTemplate>
                                                        </asp:UpdatePanel>
                                                    </div>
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
                                                                <asp:TextBox ID="txtDate" TabIndex="2" runat="server" Enabled="false" CssClass="txtbox_date"
                                                                    MaxLength="50" BorderWidth="1px" ReadOnly="True"></asp:TextBox>
                                                                <div style="display: inline-block;" id="divdt" runat="server">
                                                                    <input id="btndt" class="btn" tabindex="3" type="button" value="&#128197;" title="Pick date" causesvalidation="false" />
                                                                    <button id="btndt1" class="hiddencol" tabindex="3" type="reset" causesvalidation="false">
                                                                        ...</button>
                                                                </div>
                                                            </div>
                                                        </ContentTemplate>
                                                    </asp:UpdatePanel>
                                                    <asp:Label ID="lblDateValidation" runat="server" CssClass="lbl"></asp:Label>
                                                </div>
                                            </div>
                                            <div class="qs-form-row">
                                                <div class="qs-form-row__label"><span class="qs-label">Executive</span></div>
                                                <div class="qs-form-row__ctrl">
                                                    <div class="qsx-exe">
                                                        <div class="qsx-sl">
                                                            <usrctrl:SearchList ID="ExecutiveSearch" TabIndex="5" runat="server" UsrCtrlWidth="283"
                                                                MaxLength="50" ListHeight="170" DelayTime="250" ItemSelectedJsFn="fnExecutiveselected();"
                                                                WebServiceName="StockModificationService" WebFunctionName="fnGetExeData"></usrctrl:SearchList>
                                                        </div>
                                                        <input id="btnSearch" class="btn" tabindex="0" onclick="fnExecutiveSearch(1);" type="button"
                                                            value="..." runat="server" />
                                                        <input id="btnnew" class="btn" tabindex="0" onclick="fnExecutiveSearch(2);" type="button"
                                                            value="New" runat="server" />
                                                    </div>
                                                </div>
                                            </div>
                                            <div class="qs-form-row">
                                                <div class="qs-form-row__label"><span class="qs-label">Stock Point</span></div>
                                                <div class="qs-form-row__ctrl">
                                                    <asp:UpdatePanel ID="pnlStockPoint" runat="server" UpdateMode="Conditional">
                                                        <ContentTemplate>
                                                            <asp:DropDownList ID="cboStockPoint" runat="server" onChange="fnDDSessClear();" CssClass="txtbox"
                                                                TabIndex="12">
                                                            </asp:DropDownList>
                                                        </ContentTemplate>
                                                    </asp:UpdatePanel>
                                                </div>
                                            </div>
                                            <!--<tr><td class="lbl"></td>
<td colSpan=3>
<asp:updatepanel id="pnlBranch" runat="server" updatemode="conditional"><contenttemplate>
<asp:DropDownList id="cboBranch" tabIndex=11 runat="server" CssClass="txtbox" onChange="fnStockPoint();fnDDSessClear();"></asp:DropDownList>
</contenttemplate> </asp:updatepanel>
</td>
</tr>-->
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
                                                <div class="qs-section-hd"><div class="qs-section-hd__dot"></div>Stock Items</div>
                                                <div class="qs-card__body" id="qsxLineBody" style="padding: 10px 12px; overflow-x: auto; max-width: 100%;">
                                                    <asp:UpdatePanel ID="pnlQtyErr" runat="server" UpdateMode="Conditional">
                                                        <ContentTemplate>
                                                            <asp:Label ID="lblQtyError" align="center" CssClass="error_msg" runat="server"></asp:Label>
                                                        </ContentTemplate>
                                                    </asp:UpdatePanel>
                                                    <usrctrl:GRID ID="THIRDLEVEL" runat="server"></usrctrl:GRID>
                                                </div>
                                            </div>
                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                        <!--end middle-->
                        <!--bottom-->
                        <tr>
                            <td>
                                <div class="qs-card qs-gap qsx-headcard">
                                    <div class="qs-section-hd"><div class="qs-section-hd__dot"></div>Additional Details</div>
                                    <div class="qs-card__body">
                                    <div class="qsx-head-grid">
                                        <!--Left-->
                                        <div class="qsx-col">
                                            <div class="qs-form-row">
                                                <div class="qs-form-row__label"><span class="qs-label">Purpose</span></div>
                                                <div class="qs-form-row__ctrl">
                                                    <asp:DropDownList ID="cbopurpose" TabIndex="35" runat="server" CssClass="txtbox">
                                                    </asp:DropDownList>
                                                </div>
                                            </div>
                                        </div>
                                        <!--End Left-->
                                        <!--Right-->
                                        <div class="qsx-col">
                                            <div class="qs-form-row qs-form-row--top">
                                                <div class="qs-form-row__label"><span class="qs-label">Narration</span></div>
                                                <div class="qs-form-row__ctrl">
                                                    <asp:UpdatePanel ID="uplNarration" runat="server" UpdateMode="Conditional">
                                                        <ContentTemplate>
                                                            <asp:TextBox ID="txtNarration" TabIndex="36" runat="server" CssClass="txtbox" MaxLength="1000"
                                                                Width="285" Height="40" TextMode="MultiLine"></asp:TextBox>
                                                        </ContentTemplate>
                                                    </asp:UpdatePanel>
                                                </div>
                                            </div>
                                        </div>
                                        <!--End Right-->
                                    </div><%-- /qsx-head-grid --%>
                                    </div><%-- /qs-card__body --%>
                                </div><%-- /qs-card Additional Details --%>
                            </td>
                        </tr>
                        <!--Serial No popup-->
                        <tr>
                            <td>
                                <asp:UpdatePanel ID="upnlSerialNo" runat="server" UpdateMode="Conditional">
                                    <ContentTemplate>
                                        <asp:HiddenField ID="HidAllowedPOQty" runat="Server"></asp:HiddenField>
                                        <asp:HiddenField ID="hid_RowEdit" runat="Server"></asp:HiddenField>
                                        <asp:Panel ID="pnlSerialNo" runat="server" CssClass="serialno">
                                            <table class="bor_table" cellspacing="0" cellpadding="0" width="245" border="0">
                                                <tbody>
                                                    <tr>
                                                        <td class="head">Serial No</td>
                                                    </tr>
                                                    <tr>
                                                        <td height="20"></td>
                                                    </tr>
                                                    <tr>
                                                        <td>
                                                            <asp:GridView ID="grdSerialNo" runat="server" AutoGenerateColumns="False">
                                                                <RowStyle CssClass="grd_content"></RowStyle>
                                                                <Columns>
                                                                    <asp:BoundField DataField="VoucherSerialID" HeaderText="SMSerialID" HeaderStyle-CssClass="hiddencol"
                                                                        ItemStyle-CssClass="hiddencol"></asp:BoundField>
                                                                    <asp:BoundField DataField="VoucherDetailID" HeaderText="SMDetailID" HeaderStyle-CssClass="hiddencol"
                                                                        ItemStyle-CssClass="hiddencol"></asp:BoundField>
                                                                    <asp:BoundField DataField="VoucherID" HeaderText="VoucherID" HeaderStyle-CssClass="hiddencol"
                                                                        ItemStyle-CssClass="hiddencol"></asp:BoundField>
                                                                    <asp:BoundField DataField="VoucherLineID" HeaderText="VoucherLineID" HeaderStyle-CssClass="hiddencol"
                                                                        ItemStyle-CssClass="hiddencol"></asp:BoundField>
                                                                    <asp:BoundField DataField="ItemID" HeaderText="ItemID" HeaderStyle-CssClass="hiddencol"
                                                                        ItemStyle-CssClass="hiddencol"></asp:BoundField>
                                                                    <asp:TemplateField HeaderText="SerialNo">
                                                                        <ItemTemplate>
                                                                            <asp:TextBox ID="txtSerialNo" runat="server" CssClass="txtbox" Width="220" TabIndex="0"
                                                                                MaxLength="50"></asp:TextBox>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                    <asp:TemplateField HeaderText="Quantity">
                                                                        <ItemTemplate>
                                                                            <asp:TextBox ID="txtQuantity" runat="server" CssClass="txtbox" Width="75" onkeypress="return PrecessKeyDecimal(this,event)"
                                                                                TabIndex="0" MaxLength="9"></asp:TextBox>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                    <asp:BoundField DataField="HSerialID" HeaderText="HSerialID" HeaderStyle-CssClass="hiddencol"
                                                                        ItemStyle-CssClass="hiddencol"></asp:BoundField>
                                                                    <asp:BoundField DataField="SNO_Type" HeaderText="SNO_Type" HeaderStyle-CssClass="hiddencol"
                                                                        ItemStyle-CssClass="hiddencol"></asp:BoundField>
                                                                    <asp:BoundField DataField="AllowDeletion" HeaderText="AllowDeletion" HeaderStyle-CssClass="hiddencol"
                                                                        ItemStyle-CssClass="hiddencol"></asp:BoundField>
                                                                    <asp:BoundField DataField="ICURRENT_AMD" HeaderText="ICURRENT_AMD" HeaderStyle-CssClass="hiddencol"
                                                                        ItemStyle-CssClass="hiddencol"></asp:BoundField>
                                                                    <asp:TemplateField HeaderText="HidQuantity" HeaderStyle-CssClass="hiddencol" ItemStyle-CssClass="hiddencol">
                                                                        <ItemTemplate>
                                                                            <asp:TextBox ID="HidQuantity" runat="server" CssClass="txtbox" Width="75" MaxLength="50"></asp:TextBox>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                    <asp:BoundField DataField="PartNumber" HeaderText="PartNumber" HeaderStyle-CssClass="hiddencol" ItemStyle-CssClass="hiddencol"></asp:BoundField>
                                                                    <asp:TemplateField HeaderText="New">
                                                                        <ItemTemplate>
                                                                            <asp:Button ID="btnNew" CssClass="btn" CommandName="ADD" OnClientClick="return fnBatch();"
                                                                                runat="server" Text="New" />
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                    <asp:CommandField ShowDeleteButton="True" HeaderText="Delete"></asp:CommandField>
                                                                </Columns>
                                                                <HeaderStyle CssClass="grd_head"></HeaderStyle>
                                                                <AlternatingRowStyle CssClass="grd_altcolrs"></AlternatingRowStyle>
                                                            </asp:GridView>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td height="15"></td>
                                                    </tr>
                                                    <tr>
                                                        <td>
                                                            <table cellspacing="0" cellpadding="0" width="85" align="center" border="0">
                                                                <tbody>
                                                                    <tr>
                                                                        <td>
                                                                            <asp:Button ID="btnSave" runat="server" align="right" Width="45" CssClass="btn" Text="Add"
                                                                                OnClientClick="fnSnoAdd();"></asp:Button>
                                                                        </td>
                                                                        <td>
                                                                            <input id="btnClear" class="btn" onclick="fnSnoAddClear();" type="button" value="Clear"
                                                                                runat="server" width="55" /></td>
                                                                    </tr>
                                                                </tbody>
                                                            </table>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td align="center">
                                                            <asp:Label ID="lblQtyErrMsg" class="error_msg" runat="server"></asp:Label></td>
                                                    </tr>
                                                    <tr>
                                                        <td height="10"></td>
                                                    </tr>
                                                </tbody>
                                            </table>
                                        </asp:Panel>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:UpdatePanel ID="M_upnlSerialNo" runat="server" UpdateMode="Conditional">
                                    <ContentTemplate>
                                        <asp:HiddenField ID="M_HidAllowedPOQty" runat="Server"></asp:HiddenField>
                                        <asp:HiddenField ID="M_hid_RowEdit" runat="Server"></asp:HiddenField>
                                        <asp:Panel ID="M_pnlSerialNo" runat="server" CssClass="serialno">
                                            <table class="bor_table" cellspacing="0" cellpadding="0" width="245" border="0">
                                                <tbody>
                                                    <tr>
                                                        <td class="head">Serial No</td>
                                                    </tr>
                                                    <tr align="center">
                                                        <td height="20">
                                                            <asp:Panel ID="pnlShowAllItems" Style="display: none" runat="server">
                                                                <table cellspacing="0" cellpadding="0" width="250" border="0">
                                                                    <tr align="center">
                                                                        <td>
                                                                            <asp:CheckBox ID="chkShowAllBatch" Text="Show All Batch Items" runat="server" CssClass="lbl_red"></asp:CheckBox>
                                                                        </td>
                                                                    </tr>
                                                                </table>
                                                            </asp:Panel>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td height="20"></td>
                                                    </tr>
                                                    <tr>
                                                        <td>
                                                            <asp:GridView ID="M_grdSerialNo" runat="server" AutoGenerateColumns="False">
                                                                <RowStyle CssClass="grd_content"></RowStyle>
                                                                <Columns>
                                                                    <asp:BoundField DataField="VoucherSerialID" HeaderText="SaleSerialID" HeaderStyle-CssClass="hiddencol"
                                                                        ItemStyle-CssClass="hiddencol"></asp:BoundField>
                                                                    <asp:BoundField DataField="VoucherDetailID" HeaderText="SaleOrderDetailID" HeaderStyle-CssClass="hiddencol"
                                                                        ItemStyle-CssClass="hiddencol"></asp:BoundField>
                                                                    <asp:BoundField DataField="VoucherID" HeaderText="VoucherID" HeaderStyle-CssClass="hiddencol"
                                                                        ItemStyle-CssClass="hiddencol"></asp:BoundField>
                                                                    <asp:BoundField DataField="VoucherLineID" HeaderText="VoucherLineID" HeaderStyle-CssClass="hiddencol"
                                                                        ItemStyle-CssClass="hiddencol"></asp:BoundField>
                                                                    <asp:BoundField DataField="ItemID" HeaderText="ItemID" HeaderStyle-CssClass="hiddencol"
                                                                        ItemStyle-CssClass="hiddencol"></asp:BoundField>
                                                                    <asp:TemplateField HeaderText="SerialListNo">
                                                                        <ItemTemplate>
                                                                            <usrctrl:SearchList ID="UsrCtrlSerialNo" ValidateJsFn="fnSeSNoItemValidation();"
                                                                                runat="server" WebFunctionName="sb_GetSerialNoDatawithRights" WebServiceName="StockModificationService"
                                                                                ItemSelectedJsFn="fnSerialNoselected();" TextOnChangeJSFn="fnSerialNochange();"
                                                                                DelayTime="250" ListHeight="170" MaxLength="50" UsrCtrlWidth="220"></usrctrl:SearchList>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                    <asp:TemplateField HeaderText="SerialNo" HeaderStyle-CssClass="hiddencol" ItemStyle-CssClass="hiddencol">
                                                                        <ItemTemplate>
                                                                            <asp:TextBox ID="M_txtSerialNo" runat="server" CssClass="txtbox" Width="220" TabIndex="0"
                                                                                MaxLength="50"></asp:TextBox>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                    <asp:TemplateField HeaderText="Quantity">
                                                                        <ItemTemplate>
                                                                            <asp:TextBox ID="M_txtQuantity" runat="server" CssClass="txtbox" Width="75" onkeypress="return PrecessKeyDecimal(this,event)"
                                                                                TabIndex="0" MaxLength="9"></asp:TextBox>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                    <asp:TemplateField HeaderText="EHSerialID" HeaderStyle-CssClass="hiddencol" ItemStyle-CssClass="hiddencol">
                                                                        <ItemTemplate>
                                                                            <asp:TextBox ID="txtEHSerialID" runat="server" CssClass="txtbox" Width="75" TabIndex="0"
                                                                                MaxLength="9"></asp:TextBox>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                    <asp:BoundField DataField="HSerialID" HeaderText="HSerialID" HeaderStyle-CssClass="hiddencol"
                                                                        ItemStyle-CssClass="hiddencol"></asp:BoundField>
                                                                    <asp:BoundField DataField="SNO_Type" HeaderText="SNO_Type" HeaderStyle-CssClass="hiddencol"
                                                                        ItemStyle-CssClass="hiddencol"></asp:BoundField>
                                                                    <asp:BoundField DataField="AllowDeletion" HeaderText="AllowDeletion" HeaderStyle-CssClass="hiddencol"
                                                                        ItemStyle-CssClass="hiddencol"></asp:BoundField>
                                                                    <asp:BoundField DataField="ICURRENT_AMD" HeaderText="ICURRENT_AMD" HeaderStyle-CssClass="hiddencol"
                                                                        ItemStyle-CssClass="hiddencol"></asp:BoundField>
                                                                    <asp:TemplateField HeaderText="HidQuantity" HeaderStyle-CssClass="hiddencol" ItemStyle-CssClass="hiddencol">
                                                                        <ItemTemplate>
                                                                            <asp:TextBox ID="M_HidQuantity" runat="server" CssClass="txtbox" Width="75" MaxLength="50"></asp:TextBox>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                    <asp:BoundField DataField="PartNumber" HeaderText="PartNumber" HeaderStyle-CssClass="hiddencol" ItemStyle-CssClass="hiddencol"></asp:BoundField>
                                                                    <asp:TemplateField HeaderText="New">
                                                                        <ItemTemplate>
                                                                            <asp:Button ID="M_btnNew" CssClass="btn" CommandName="ADD" runat="server" Text="New" />
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                    <asp:CommandField ShowDeleteButton="True" HeaderText="Delete"></asp:CommandField>
                                                                </Columns>
                                                                <HeaderStyle CssClass="grd_head"></HeaderStyle>
                                                                <AlternatingRowStyle CssClass="grd_altcolrs"></AlternatingRowStyle>
                                                            </asp:GridView>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td height="15"></td>
                                                    </tr>
                                                    <tr>
                                                        <td>
                                                            <table cellspacing="0" cellpadding="0" width="90" align="center" border="0">
                                                                <tbody>
                                                                    <tr>
                                                                        <td>
                                                                            <asp:Button ID="M_btnSave" runat="server" align="right" Width="45" CssClass="btn"
                                                                                Text="Add" OnClientClick="fnSnoAdd();"></asp:Button>
                                                                        </td>
                                                                        <td>
                                                                            <input id="M__btnClear" class="btn" onclick="fnSnoAddClear();" type="button" value="Clear"
                                                                                runat="server" width="55" /></td>
                                                                    </tr>
                                                                </tbody>
                                                            </table>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td align="center">
                                                            <asp:Label ID="M_lblQtyErrMsg" class="error_msg" runat="server"></asp:Label></td>
                                                    </tr>
                                                    <tr>
                                                        <td height="10"></td>
                                                    </tr>
                                                </tbody>
                                            </table>
                                        </asp:Panel>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </td>
                        </tr>
                        <tr>
                            <td align="center">
                                <%-- Serial-number summary (kept as before). --%>
                                <asp:UpdatePanel ID="upnlSNOSummary" runat="server" Visible="true" UpdateMode="Conditional">
                                    <ContentTemplate>
                                        <asp:GridView ID="grdSNOSummary" AutoGenerateColumns="False" runat="server">
                                            <RowStyle CssClass="grd_content"></RowStyle>
                                            <HeaderStyle CssClass="grd_head"></HeaderStyle>
                                            <AlternatingRowStyle CssClass="grd_altcolrs"></AlternatingRowStyle>
                                            <Columns>
                                                <asp:BoundField DataField="VoucherSerialID" HeaderStyle-CssClass="hiddencol" HeaderText="SMSerialID">
                                                    <ItemStyle CssClass="hiddencol"></ItemStyle>
                                                </asp:BoundField>
                                                <asp:BoundField DataField="VoucherDetailID" HeaderStyle-CssClass="hiddencol" HeaderText="SMDetailID">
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
                                                <asp:BoundField DataField="PartNumber" HeaderText="PartNumber">
                                                    <ItemStyle CssClass="pad_width"></ItemStyle>
                                                </asp:BoundField>
                                                <asp:BoundField DataField="SerialNo" HeaderText="SerialNo">
                                                    <ItemStyle CssClass="pad_width"></ItemStyle>
                                                </asp:BoundField>
                                                <asp:BoundField DataField="Quantity" HeaderText="Quantity">
                                                    <ItemStyle CssClass="pad_width"></ItemStyle>
                                                </asp:BoundField>
                                                <asp:BoundField DataField="HSerialID" HeaderStyle-CssClass="hiddencol" HeaderText="HSerialID">
                                                    <ItemStyle CssClass="hiddencol"></ItemStyle>
                                                </asp:BoundField>
                                                <asp:BoundField DataField="EHSerialID" HeaderStyle-CssClass="hiddencol" HeaderText="EHSerialID">
                                                    <ItemStyle CssClass="hiddencol"></ItemStyle>
                                                </asp:BoundField>
                                                <asp:BoundField DataField="SNO_Type" HeaderStyle-CssClass="hiddencol" HeaderText="SNO_Type">
                                                    <ItemStyle CssClass="hiddencol"></ItemStyle>
                                                </asp:BoundField>
                                                <asp:BoundField DataField="AllowDeletion" HeaderText="AllowDeletion">
                                                    <ItemStyle CssClass="pad_width"></ItemStyle>
                                                </asp:BoundField>
                                                <asp:BoundField DataField="ICURRENT_AMD" HeaderStyle-CssClass="hiddencol" HeaderText="ICURRENT_AMD">
                                                    <ItemStyle CssClass="hiddencol"></ItemStyle>
                                                </asp:BoundField>
                                                <asp:BoundField DataField="HidQuantity" HeaderStyle-CssClass="hiddencol" HeaderText="HidQuantity">
                                                    <ItemStyle CssClass="hiddencol"></ItemStyle>
                                                </asp:BoundField>
                                            </Columns>
                                        </asp:GridView>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </td>
                        </tr>
                        <!--Part Number Panel (modal popup)-->
                        <tr>
                            <td>
                                <asp:UpdatePanel ID="upnlPartNumber" runat="server" ChildrenAsTriggers="false" UpdateMode="Conditional">
                                    <ContentTemplate>
                                        <asp:Panel ID="pnlPartNumber" runat="server" CssClass="ANewPartNo">
                                            <table border="0" cellpadding="0" cellspacing="0" width="410" class="bor_table">
                                                <tr>
                                                    <td class="head">Available New Part Number</td>
                                                </tr>
                                                <tr>
                                                    <td height="20">
                                                        <asp:HiddenField ID="hidNewItemID" runat="Server"></asp:HiddenField>
                                                        <asp:HiddenField ID="hidNewPartNumber" runat="Server"></asp:HiddenField>
                                                        <asp:HiddenField ID="hidOLDItemID" runat="Server"></asp:HiddenField>
                                                        <asp:HiddenField ID="hidOLDPartNumber" runat="Server"></asp:HiddenField>
                                                        <asp:HiddenField ID="hidStockFlag" runat="Server" Value="1"></asp:HiddenField>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <table border="0" cellpadding="0" cellspacing="0" width="400">
                                                            <tr>
                                                                <td width="395" align="center">
                                                                    <asp:Label ID="lblItems" runat="server" CssClass="error_msg"></asp:Label>
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td height="20">
                                                                    <asp:UpdateProgress ID="udpMsg" runat="server">
                                                                        <ProgressTemplate>
                                                                            <span class="error_msg">Inprogress...</span><img src="../images/Progress.gif" />&nbsp;
                                                                        </ProgressTemplate>
                                                                    </asp:UpdateProgress>
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td width="395" align="center">
                                                                    <asp:Label ID="lblItemStock" runat="server" CssClass="msg_Green"></asp:Label>
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td height="20"></td>
                                                            </tr>
                                                            <tr>
                                                                <td align="center">
                                                                    <table border="0" cellpadding="0" cellspacing="0" width="170">
                                                                        <tr>
                                                                            <td>
                                                                                <input id="btnOk" class="btn" onclick="fnPartnoSelect(1);" type="button" value="OK" runat="Server" style="width: 80px;" tabindex="32" /></td>
                                                                            <td>
                                                                                <input id="btnCancel" class="btn" onclick="fnPartnoSelect(0);" type="button" value="Cancel" runat="Server" style="width: 80px;" tabindex="33" /></td>
                                                                        </tr>
                                                                    </table>
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td height="20"></td>
                                                </tr>
                                            </table>
                                        </asp:Panel>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </td>
                        </tr>
                        <tr>
                            <td height="10"></td>
                        </tr>
                        <!--end bottom-->
                    </tbody>
                </table>
                </div></div><%-- /qsx-page /qsxFitRoot --%>
                <uc1:FocusColoring ID="CtrlFocus" runat="server"></uc1:FocusColoring>
                <usrctrl:SeraialNOGRID ID="IDSerialNoGrid" runat="server" />
            </ContentTemplate>
        </asp:UpdatePanel>
    </div>
    <br />
</asp:Content>
