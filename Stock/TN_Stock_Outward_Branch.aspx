<%@ Page Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false"
    CodeFile="TN_Stock_Outward_Branch.aspx.vb" Inherits="Stock_TN_Stock_Outward_Branch"
    Title="Stock Outward Branch" %>

<%@ Register TagPrefix="usrctrl" TagName="Color" Src="~/Usr_Ctrl/FocusColoring.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="GRID" Src="~/Usr_Ctrl/IdeaGrid_Stock.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="AMDVC" Src="~/Usr_Ctrl/usrctrl_GENAMDVC_RightsVer2.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="SearchList" Src="~/Usr_Ctrl/UsrCtrl_SearchListVer2.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="SeraialNOGRID" Src="~/Usr_Ctrl/IdeaSerialNo.ascx" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <script language='javascript' src="../js/calendar.js" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar-en.js" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar-setup.js" type="text/javascript"></script>

    <script language="JavaScript" type="text/javascript">
        window.onunload = function () {
            postBackHiddenField(pageCtrlStr + 'hidpageUnload');
        }
    </script>

    <!-- Redesign (matches Invoice / Stock In Stock Point). Global look comes from
         css/psi-redesign.css (injected by the master for pages listed in App_Code/PSIRedesign.vb);
         this page-scoped sheet adds the card layout. Markup-only change: every server control ID,
         UpdatePanel, TabIndex and JS hook is the same as before
         (backup: TN_Stock_Outward_Branch.aspx.bak_predesign_20261201). -->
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
        .qtn-app .qsx-headcard .qs-form-row__ctrl > div > input[type="text"] { width: 100% !important; }
        .qtn-app .qsx-igrp { display: flex; align-items: center; gap: 6px; flex-wrap: nowrap; }
        .qtn-app .qsx-igrp > input[id$="txtDate"] { flex: 1 1 auto; width: auto !important; min-width: 0; }
        /* divdt is shown/hidden from VB (display table-cell / none); only fix its position. */
        .qtn-app .qsx-igrp > div[id$="divdt"] { flex: 0 0 auto; position: static !important; }
        .qtn-app .qsx-headcard button#btnreqdt { height: 28px; min-width: 38px; padding: 0 10px; }
        /* Against + (hidden) Request-On sit on one line. */
        .qtn-app .qsx-against { display: flex; align-items: center; gap: 8px; }
        .qtn-app .qsx-against select[id$="cboAgainst"] { width: 120px !important; }
        /* SearchList boxes (Prepared / Checked by) fill their column. */
        .qtn-app .qsx-headcard .qsx-sl > div,
        .qtn-app .qsx-headcard .qsx-sl table { width: 100% !important; }
        .qtn-app .qsx-headcard .qsx-sl input[id*="txtsearch"] { width: 100% !important; box-sizing: border-box; }
        /* Form JJ / 57F3 line. */
        .qtn-app .qsx-forms { display: flex; align-items: center; gap: 8px; flex-wrap: wrap; }
        .qtn-app .qsx-forms input[type="text"] { width: 130px !important; }
        /* Status label (e.g. "Audited") in the header. */
        .qtn-app .qsx-header span[id$="lblStatus"]:not(:empty) {
            margin-left: 10px; padding: 3px 10px; border-radius: 20px;
            background: #fee2e2; color: #b91c1c !important; font-weight: 700;
        }
        /* Available-New-Part-Number popup -> modern modal card (same as Purchase Order). */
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
        /* Serial No popup -> card look (VB toggles display, so never set it here). */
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

    <br />
    <div>
        <asp:ScriptManager ID="ScriptManager1" EnablePartialRendering="true" runat="server">
            <Services>
                <asp:ServiceReference Path="../WebService/StockSOBService.asmx"></asp:ServiceReference>
                <asp:ServiceReference Path="../WebService/SearchList.asmx"></asp:ServiceReference>
            </Services>
            <Scripts>
                <asp:ScriptReference Path="../js/UsrCtrl.js"></asp:ScriptReference>
                <asp:ScriptReference Path="../js/StockOutB.js?v=1.8"></asp:ScriptReference>
                <asp:ScriptReference Path="../js/UOMConversion.js"></asp:ScriptReference>
            </Scripts>
        </asp:ScriptManager>
        <asp:UpdatePanel ID="UpdatePanelSecond" runat="server" UpdateMode="Conditional" ChildrenAsTriggers="false">
            <ContentTemplate>
                <div id="qsxFitRoot"><div class="qsx-page qtn-app">
                <%-- Blue page-header card (matches the Invoice redesign) --%>
                <div class="qsx-header">
                    <div class="qsx-header__left">
                        <div class="qsx-header__icon">&#128228;</div>
                        <div>
                            <div class="qs-title">Stock Out Branch <asp:Label ID="lblStatus" runat="server" CssClass="status_lbl"></asp:Label></div>
                            <div class="qs-subtitle">Stock / Transaction Entry</div>
                        </div>
                    </div>
                    <div class="qsx-header__right">
                        <%-- Action bar (AMDVC + CheckList) relocated from the old bottom bar. pnlAMDVC is shown/hidden server-side. --%>
                        <asp:Panel ID="pnlAMDVC" runat="server">
                            <div class="qsx-header__actions">
                                <asp:UpdatePanel ID="UpdatePanelCtrl" runat="server" UpdateMode="Conditional">
                                    <ContentTemplate>
                                        <usrctrl:AMDVC ID="AMDVC" runat="server"></usrctrl:AMDVC>
                                        <input id="btnChkList" class="btn" onclick="fnChkList();" type="button" value="CheckList"
                                            runat="server" width="70" />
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
                        <td class="head">Stock Outward Branch
                        </td>
                    </tr>
                    <tr>
                        <td height="15">
                            <asp:UpdatePanel ID="pnlhid" runat="server" UpdateMode="conditional">
                                <ContentTemplate>
                                    <asp:HiddenField ID="hid_Formjj" runat="server"></asp:HiddenField>
                                    <asp:HiddenField ID="hid_Form57F3" runat="server"></asp:HiddenField>
                                    <asp:HiddenField ID="hid_FormRight" runat="server"></asp:HiddenField>
                                    <input id="hidid" type="hidden" runat="server" />
                                    <input id="hiddate" type="hidden" runat="server" />
                                    <input id="hidyear" type="hidden" runat="server" />
                                    <asp:HiddenField ID="hidqtyoverridable" runat="server"></asp:HiddenField>
                                    <asp:HiddenField ID="hidGridFormat" runat="server"></asp:HiddenField>
                                    <asp:HiddenField ID="hidGridFill" runat="server"></asp:HiddenField>
                                    <asp:HiddenField ID="hidSessclr" runat="server"></asp:HiddenField>
                                    <asp:HiddenField ID="hidreateoverride" runat="Server"></asp:HiddenField>
                                    <asp:HiddenField ID="hidAoptions" runat="server" />
                                    <asp:HiddenField ID="Hid_against" runat="server" />
                                    <asp:HiddenField ID="hidAdhocStkOutBranch" runat="Server"></asp:HiddenField>
                                    <asp:HiddenField ID="HidSNoSessionClear" runat="server"></asp:HiddenField>
                                    <asp:HiddenField ID="HidStkInBDetailID" runat="Server"></asp:HiddenField>
                                    <asp:HiddenField ID="HidSIBQty" runat="Server"></asp:HiddenField>
                                    <asp:HiddenField ID="HidSNoType" runat="Server"></asp:HiddenField>
                                    <asp:HiddenField ID="HidItemID" runat="Server"></asp:HiddenField>
                                    <asp:HiddenField ID="HidSerialNo" runat="Server"></asp:HiddenField>
                                    <asp:HiddenField ID="hidShowAllItems" runat="server"></asp:HiddenField>
                                    <asp:HiddenField ID="hidSerialSessClear" runat="server"></asp:HiddenField>
                                    <asp:HiddenField ID="HidSNoSessionAdd" runat="Server"></asp:HiddenField>
                                    <asp:HiddenField ID="hidOtherDelete" runat="server"></asp:HiddenField>
                                    <asp:HiddenField ID="HidPartNumber" runat="Server"></asp:HiddenField>
                                    <asp:HiddenField ID="hidpageUnload" runat="Server"></asp:HiddenField>
                                    <asp:HiddenField ID="hidGID" runat="Server"></asp:HiddenField>
                                    <asp:UpdatePanel ID="uplHidden" runat="server" UpdateMode="Conditional">
                                        <ContentTemplate>
                                            <asp:HiddenField ID="HidSerialFlag" runat="Server"></asp:HiddenField>
                                            <asp:HiddenField ID="HidSerialType" runat="Server"></asp:HiddenField>
                                            <asp:HiddenField ID="hid_RowEdit" runat="Server"></asp:HiddenField>
                                            <asp:HiddenField ID="hidStkfocus" runat="server" />
                                            <asp:HiddenField ID="hidfcs" runat="server" />
                                        </ContentTemplate>
                                    </asp:UpdatePanel>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>
                    </tr>
                    <!--Top-->
                    <tr>
                        <td>
                            <div class="qs-card qs-gap qsx-headcard">
                                <div class="qs-section-hd"><div class="qs-section-hd__dot"></div>Header Details</div>
                                <div class="qs-card__body">
                                <%-- Rows follow the tab order, left to right: V.No(1)|Date(2), Reference(4)|Stock Point(5),
                                     Incharge(6)|Branch To(7), Purpose(8)|Against(9), Duration(11). TabIndex values are the original ones. --%>
                                <div class="qsx-head-grid">
                                    <!--Left-->
                                    <div class="qsx-col">
                                        <div class="qs-form-row">
                                            <div class="qs-form-row__label"><span class="qs-label">V.No</span></div>
                                            <div class="qs-form-row__ctrl">
                                                <asp:TextBox ID="txtVNO" TabIndex="1" runat="server" CssClass="txtbox_no" Enabled="false"></asp:TextBox>
                                            </div>
                                        </div>
                                        <div class="qs-form-row">
                                            <div class="qs-form-row__label"><span class="qs-label">Reference</span></div>
                                            <div class="qs-form-row__ctrl">
                                                <asp:UpdatePanel ID="pnlReference" runat="server" UpdateMode="conditional">
                                                    <ContentTemplate>
                                                        <asp:TextBox ID="txtReference" CssClass="txtbox" MaxLength="50" runat="server" Width="256"
                                                            TabIndex="4"></asp:TextBox>
                                                    </ContentTemplate>
                                                </asp:UpdatePanel>
                                            </div>
                                        </div>
                                        <div class="qs-form-row">
                                            <div class="qs-form-row__label"><span class="qs-label">Incharge</span></div>
                                            <div class="qs-form-row__ctrl">
                                                <asp:UpdatePanel ID="pnlIncharge" runat="server" UpdateMode="conditional">
                                                    <ContentTemplate>
                                                        <asp:DropDownList ID="cboIncharge" TabIndex="6" runat="server" CssClass="txtbox"
                                                            Width="260">
                                                        </asp:DropDownList>
                                                    </ContentTemplate>
                                                </asp:UpdatePanel>
                                            </div>
                                        </div>
                                        <div class="qs-form-row">
                                            <div class="qs-form-row__label"><span class="qs-label">Purpose</span></div>
                                            <div class="qs-form-row__ctrl">
                                                <asp:UpdatePanel ID="UpnlPurpose" runat="server" UpdateMode="Conditional">
                                                    <ContentTemplate>
                                                        <asp:DropDownList ID="cboPurpose" runat="server" CssClass="txtbox" Width="260" TabIndex="8">
                                                            <asp:ListItem Value="-1">Select</asp:ListItem>
                                                            <asp:ListItem Value="1">For Sale/Purchase</asp:ListItem>
                                                            <asp:ListItem Value="2">Shipment</asp:ListItem>
                                                            <asp:ListItem Value="3">Transfer to branch/head office/consignment</asp:ListItem>
                                                            <asp:ListItem Value="4">For execution of works contract</asp:ListItem>
                                                            <asp:ListItem Value="5">For labour work/processing</asp:ListItem>
                                                            <asp:ListItem Value="6">For processing</asp:ListItem>
                                                        </asp:DropDownList>
                                                    </ContentTemplate>
                                                </asp:UpdatePanel>
                                            </div>
                                        </div>
                                        <div class="qs-form-row">
                                            <div class="qs-form-row__label"><span class="qs-label">Duration</span></div>
                                            <div class="qs-form-row__ctrl">
                                                <asp:TextBox ID="txtDuration" TabIndex="11" runat="server" CssClass="txtbox" MaxLength="50"
                                                    Width="256"></asp:TextBox>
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
                                                            <asp:TextBox ID="txtDate" TabIndex="2" runat="server" Enabled="false" MaxLength="50"
                                                                CssClass="txtbox_disable" BorderWidth="1px"></asp:TextBox>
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
                                                        <asp:DropDownList ID="cboStockPoint" TabIndex="5" runat="server" CssClass="txtbox"
                                                            Width="239">
                                                        </asp:DropDownList>
                                                    </ContentTemplate>
                                                </asp:UpdatePanel>
                                            </div>
                                        </div>
                                        <div class="qs-form-row">
                                            <div class="qs-form-row__label"><span class="qs-label">Branch To</span></div>
                                            <div class="qs-form-row__ctrl">
                                                <asp:UpdatePanel ID="pnlBranchTO" runat="server" UpdateMode="conditional">
                                                    <ContentTemplate>
                                                        <asp:DropDownList ID="cboBranchT0" TabIndex="7" runat="server" onchange="SelectBranchchange()"
                                                            CssClass="txtbox" Width="239">
                                                        </asp:DropDownList>
                                                    </ContentTemplate>
                                                </asp:UpdatePanel>
                                            </div>
                                        </div>
                                        <div class="qs-form-row">
                                            <div class="qs-form-row__label"><span class="qs-label">Against</span></div>
                                            <div class="qs-form-row__ctrl">
                                                <div class="qsx-against">
                                                    <asp:UpdatePanel ID="pnlAgainst" runat="server" UpdateMode="Conditional" RenderMode="Inline">
                                                        <ContentTemplate>
                                                            <asp:DropDownList ID="cboAgainst" TabIndex="9" runat="server" CssClass="txtbox" onChange="SelectTextChange()"
                                                                Width="79" Enabled="False">
                                                                <asp:ListItem Value="1" Text="Direct"></asp:ListItem>
                                                                <asp:ListItem Value="2" Text="Request"></asp:ListItem>
                                                            </asp:DropDownList>
                                                        </ContentTemplate>
                                                    </asp:UpdatePanel>
                                                    <%-- Request-On: shown/hidden from VB/JS; its cell stays hidden as before. --%>
                                                    <asp:Panel ID="pRequestOn" runat="server">
                                                        <table border="0" cellpadding="0" cellspacing="0">
                                                            <tr>
                                                                <td class="hiddencol">
                                                                    <asp:UpdatePanel ID="uplRequestOn" runat="server" UpdateMode="Conditional">
                                                                        <ContentTemplate>
                                                                            <asp:DropDownList ID="cboRequestOn" TabIndex="10" runat="server" CssClass="txtbox"
                                                                                Width="105">
                                                                            </asp:DropDownList>
                                                                        </ContentTemplate>
                                                                    </asp:UpdatePanel>
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </asp:Panel>
                                                </div>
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
                    <!--middle-->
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
                    <!--end middle-->
                    <!--Bottom-->
                    <tr>
                        <td>
                            <div class="qs-card qs-gap qsx-headcard">
                                <div class="qs-section-hd"><div class="qs-section-hd__dot"></div>Additional Details</div>
                                <div class="qs-card__body">
                                <div class="qsx-head-grid">
                                    <!--Left-->
                                    <div class="qsx-col">
                                        <div class="qs-form-row">
                                            <div class="qs-form-row__label"><span class="qs-label">Transport</span></div>
                                            <div class="qs-form-row__ctrl">
                                                <asp:TextBox ID="txtTransport" TabIndex="35" runat="server" CssClass="txtbox" MaxLength="50"
                                                    Width="235"></asp:TextBox>
                                            </div>
                                        </div>
                                        <div class="qs-form-row">
                                            <div class="qs-form-row__label"><span class="qs-label">Process To Do</span></div>
                                            <div class="qs-form-row__ctrl">
                                                <asp:TextBox ID="txtNatureProcess" TabIndex="37" runat="server" CssClass="txtbox"
                                                    MaxLength="50" Width="235"></asp:TextBox>
                                            </div>
                                        </div>
                                        <div class="qs-form-row">
                                            <div class="qs-form-row__label"><span class="qs-label">Prepared by</span></div>
                                            <div class="qs-form-row__ctrl">
                                                <div class="qsx-sl">
                                                    <usrctrl:SearchList ID="Preparedby" TabIndex="38" runat="server" DelayTime="250"
                                                        ListHeight="200" UsrCtrlWidth="233" UsrCtrlMaxLength="50" ItemSelectedJsFn=""
                                                        WebFunctionName="fnExecutives" WebServiceName="SearchList"></usrctrl:SearchList>
                                                </div>
                                            </div>
                                        </div>
                                        <div class="qs-form-row">
                                            <div class="qs-form-row__label"><span class="qs-label">Checked by</span></div>
                                            <div class="qs-form-row__ctrl">
                                                <div class="qsx-sl">
                                                    <usrctrl:SearchList ID="Checkedby" TabIndex="39" runat="server" DelayTime="250" ListHeight="200"
                                                        UsrCtrlWidth="233" UsrCtrlMaxLength="50" ItemSelectedJsFn="" WebFunctionName="fnExecutives"
                                                        WebServiceName="SearchList"></usrctrl:SearchList>
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                    <!--End Left-->
                                    <!--Right-->
                                    <div class="qsx-col">
                                        <div class="qs-form-row qs-form-row--top">
                                            <div class="qs-form-row__label"><span class="qs-label">Remarks</span></div>
                                            <div class="qs-form-row__ctrl">
                                                <asp:TextBox ID="txtRemarks" TabIndex="40" runat="server" CssClass="txtbox" MaxLength="1000"
                                                    TextMode="multiline" Height="45" Width="256"></asp:TextBox>
                                            </div>
                                        </div>
                                        <div class="qs-form-row">
                                            <div class="qs-form-row__label"><span class="qs-label">Form JJ</span></div>
                                            <div class="qs-form-row__ctrl">
                                                <div class="qsx-forms">
                                                    <asp:CheckBox ID="chkFormJJ" runat="server" CssClass="lbl_chk" Text="Form JJ" TabIndex="41"></asp:CheckBox>
                                                    <asp:TextBox ID="txtFormJJ" TabIndex="42" runat="server" CssClass="txtbox" MaxLength="50"
                                                        Width="100"></asp:TextBox>
                                                    <div id="div2" runat="server">
                                                        <input id="btnFormJJ" class="btn" width="110px" onclick="fnFormJJPrint();" type="button"
                                                            value="Print Form JJ" runat="Server" tabindex="43" />
                                                    </div>
                                                </div>
                                            </div>
                                        </div>
                                        <%-- Form 57F3 line: hidden, as on the previous page. --%>
                                        <div class="qs-form-row hiddencol">
                                            <div class="qs-form-row__label"><span class="qs-label">Form 57F3</span></div>
                                            <div class="qs-form-row__ctrl">
                                                <div class="qsx-forms">
                                                    <asp:CheckBox ID="chkForm57f3" runat="server" CssClass="lbl_chk" Text="Form 57F3"
                                                        TabIndex="44"></asp:CheckBox>
                                                    <asp:TextBox ID="txtForm57f3" TabIndex="45" runat="server" CssClass="txtbox" MaxLength="50"
                                                        Width="100"></asp:TextBox>
                                                    <div id="div1" runat="server">
                                                        <input id="btnForm57f3" class="btn" onclick="fnForm57Print();" width="110px" type="button"
                                                            value="Print Form 57F3" runat="Server" tabindex="46" />
                                                    </div>
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                    <!--End Right-->
                                </div><%-- /qsx-head-grid --%>
                                </div><%-- /qs-card__body --%>
                            </div><%-- /qs-card Additional Details --%>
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
                                                <td class="head">Available New Part Number
                                                </td>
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
                                                                            <input id="btnOk" class="btn" onclick="fnPartnoSelect(1);" type="button" value="OK"
                                                                                runat="Server" style="width: 80px;" tabindex="32" />
                                                                        </td>
                                                                        <td>
                                                                            <input id="btnCancel" class="btn" onclick="fnPartnoSelect(0);" type="button" value="Cancel"
                                                                                runat="Server" style="width: 80px;" tabindex="33" />
                                                                        </td>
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
                    <!--Serial No popup-->
                    <tr>
                        <td>
                            <asp:UpdatePanel ID="upnlSerialNo" runat="server" UpdateMode="Conditional">
                                <ContentTemplate>
                                    <asp:HiddenField ID="HidAllowedSNQty" runat="Server"></asp:HiddenField>
                                    <asp:HiddenField ID="hidStkOutBPack" runat="Server"></asp:HiddenField>
                                    <asp:Panel ID="pnlSerialNo" runat="server" CssClass="serialno">
                                        <table class="bor_table" cellspacing="0" cellpadding="0" width="250" border="0" align="right">
                                            <tbody>
                                                <tr>
                                                    <td class="head">Serial No
                                                    </td>
                                                </tr>
                                                <tr align="center">
                                                    <td height="20">
                                                        <asp:Panel ID="pnlShowAllItems" Style="display: none" runat="server">
                                                            <asp:CheckBox ID="chkShowAllBatch" Text="Show All Batch Items" runat="server" CssClass="lbl_red"></asp:CheckBox>
                                                        </asp:Panel>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <asp:GridView ID="grdSerialNo" runat="server" AutoGenerateColumns="False">
                                                            <RowStyle CssClass="grd_content"></RowStyle>
                                                            <Columns>
                                                                <asp:BoundField DataField="VoucherSerialID" HeaderText="StkOutBDetailID" HeaderStyle-CssClass="hiddencol"
                                                                    ItemStyle-CssClass="hiddencol"></asp:BoundField>
                                                                <asp:BoundField DataField="VoucherDetailID" HeaderText="StkInBDetailID" HeaderStyle-CssClass="hiddencol"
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
                                                                            runat="server" WebFunctionName="GetSerialNoDatawithRights" WebServiceName="SearchList"
                                                                            ItemSelectedJsFn="fnSerialNoselected();" TextOnChangeJSFn="fnSerialNochange();"
                                                                            DelayTime="250" ListHeight="170" MaxLength="50" UsrCtrlWidth="220"></usrctrl:SearchList>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                                <asp:TemplateField HeaderText="SerialNo" HeaderStyle-CssClass="hiddencol" ItemStyle-CssClass="hiddencol">
                                                                    <ItemTemplate>
                                                                        <asp:TextBox ID="txtSerialNo" runat="server" CssClass="txtbox" Width="220" Enabled="false"
                                                                            MaxLength="50"></asp:TextBox>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                                <asp:TemplateField HeaderText="Quantity">
                                                                    <ItemTemplate>
                                                                        <asp:TextBox ID="txtQuantity" runat="server" CssClass="txtbox" Width="75" onkeypress="return PrecessKeyDecimal(this,event)"
                                                                            MaxLength="9"></asp:TextBox>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                                <asp:TemplateField HeaderText="EHSerialID" HeaderStyle-CssClass="hiddencol" ItemStyle-CssClass="hiddencol">
                                                                    <ItemTemplate>
                                                                        <asp:TextBox ID="txtEHSerialID" runat="server" CssClass="txtbox" Width="75" Enabled="false"
                                                                            MaxLength="9"></asp:TextBox>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                                <asp:BoundField DataField="HSerialID" HeaderText="HSerialID" HeaderStyle-CssClass="hiddencol"
                                                                    ItemStyle-CssClass="hiddencol"></asp:BoundField>
                                                                <asp:BoundField DataField="AllowDeletion" HeaderText="AllowDeletion" HeaderStyle-CssClass="hiddencol"
                                                                    ItemStyle-CssClass="hiddencol"></asp:BoundField>
                                                                <asp:BoundField DataField="ICURRENT_AMD" HeaderText="ICURRENT_AMD" HeaderStyle-CssClass="hiddencol"
                                                                    ItemStyle-CssClass="hiddencol"></asp:BoundField>
                                                                <asp:BoundField DataField="PartNumber" HeaderText="PartNumber" HeaderStyle-CssClass="hiddencol"
                                                                    ItemStyle-CssClass="hiddencol"></asp:BoundField>
                                                                <asp:TemplateField HeaderText="HidQuantity" HeaderStyle-CssClass="hiddencol" ItemStyle-CssClass="hiddencol">
                                                                    <ItemTemplate>
                                                                        <asp:TextBox ID="HidQuantity" runat="server" CssClass="txtbox" Width="75" MaxLength="50"></asp:TextBox>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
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
                                                        <table cellspacing="0" cellpadding="0" width="95" align="center" border="0">
                                                            <tbody>
                                                                <tr>
                                                                    <td>
                                                                        <asp:Button ID="btnSave" runat="server" Text="Add" align="right" CssClass="btn" Width="50"
                                                                            OnClientClick="fnSnoAdd();"></asp:Button>
                                                                    </td>
                                                                    <td>
                                                                        <asp:Button ID="btnClear" runat="server" Text="Clear" align="right" CssClass="btn"
                                                                            Width="50" OnClientClick="fnSnoAddClear();"></asp:Button>
                                                                    </td>
                                                                </tr>
                                                            </tbody>
                                                        </table>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td align="center">
                                                        <asp:Label ID="lblQtyErrMsg" class="error_msg" runat="server"></asp:Label>
                                                    </td>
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
                            <asp:UpdatePanel ID="upnlSNOSummary" runat="server" UpdateMode="Conditional">
                                <ContentTemplate>
                                    <asp:GridView ID="grdSNOSummary" runat="server" AutoGenerateColumns="False">
                                        <RowStyle CssClass="grd_content"></RowStyle>
                                        <Columns>
                                            <asp:BoundField DataField="VoucherSerialID" HeaderStyle-CssClass="hiddencol" HeaderText="StkOutBDetailID">
                                                <ItemStyle CssClass="hiddencol"></ItemStyle>
                                            </asp:BoundField>
                                            <asp:BoundField DataField="VoucherDetailID" HeaderStyle-CssClass="hiddencol" HeaderText="StkInBDetailID">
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
                                            <asp:BoundField DataField="EHSerialID" HeaderStyle-CssClass="hiddencol" HeaderText="EHSerialID">
                                                <ItemStyle CssClass="hiddencol"></ItemStyle>
                                            </asp:BoundField>
                                            <asp:BoundField DataField="HSerialID" HeaderStyle-CssClass="hiddencol" HeaderText="HSerialID">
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
                                        <HeaderStyle CssClass="grd_head"></HeaderStyle>
                                        <AlternatingRowStyle CssClass="grd_altcolrs"></AlternatingRowStyle>
                                    </asp:GridView>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>
                    </tr>
                    <!--end Bottom-->
                    <tr>
                        <td height="10"></td>
                    </tr>
                </table>
                </div></div><%-- /qsx-page /qsxFitRoot --%>
            </ContentTemplate>
        </asp:UpdatePanel>
        <usrctrl:Color ID="GridColor" runat="server"></usrctrl:Color>
        <br />
        <usrctrl:SeraialNOGRID ID="IDSerialNoGrid" runat="server" />
    </div>
</asp:Content>
