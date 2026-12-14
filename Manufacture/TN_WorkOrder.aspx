<%@ Page Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false"
    CodeFile="TN_WorkOrder.aspx.vb" Inherits="Sales_TN_WorkOrder" Title="Work Order" %>

<%@ Register TagPrefix="usrctrl" TagName="GRID" Src="~/Usr_Ctrl/IdeaGrid_Manufacture.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="AMDVC" Src="~/Usr_Ctrl/usrctrl_GENAMDVC_RightsVer2.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="Color" Src="~/Usr_Ctrl/FocusColoring.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="SearchList" Src="~/Usr_Ctrl/UsrCtrl_SearchListVer2.ascx" %>
<%@ Register Assembly="System.Web.Extensions, Version=1.0.61025.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35"
    Namespace="System.Web.UI" TagPrefix="asp" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <br />

    <script type="text/javascript" language='javascript' src="../js/ideavalidation.js"></script>

    <script type="text/javascript" language='javascript' src="../js/calendar.js"></script>

    <script type="text/javascript" language='javascript' src="../js/calendar-en.js"></script>

    <script type="text/javascript" language='javascript' src="../js/calendar-setup.js"></script>

    <script type="text/javascript" language='javascript' src="../js/Usrctrl.js"></script>

    <script type="text/javascript" language='javascript' src="../js/UOMConversion.js"></script>

    <script type="text/javascript" language='javascript' src="../js/WorkOrder.js?ver=1.3"></script>

    <!-- Redesign (matches Invoice / Stock Out Stock Point). Global look comes from
         css/psi-redesign.css (injected by the master for pages listed in App_Code/PSIRedesign.vb);
         this page-scoped sheet adds the card layout. Markup-only change: every server control ID,
         UpdatePanel, TabIndex and JS hook is the same as before
         (backup: TN_WorkOrder.aspx.bak_predesign_20261203). -->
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
           so the Customer / SO No drop-down lists are not painted under the grid. */
        .qtn-app .qsx-headcard--top { position: relative; z-index: 40; } /* above the grid card (z 30) so header search lists show on top */
        /* Same for the footer card: the Approved By / Prepared By lists open over the page bottom. */
        .qtn-app .qsx-headcard--foot { position: relative; z-index: 20; }
        /* Header / footer cards: equal-height rows so left/right line up; every field fills its column. */
        .qtn-app .qsx-headcard .qs-form-row { min-height: 44px; align-items: center; }
        .qtn-app .qsx-headcard .qs-form-row__ctrl input,
        .qtn-app .qsx-headcard .qs-form-row__ctrl select,
        .qtn-app .qsx-headcard .qs-form-row__ctrl textarea { max-width: 100%; box-sizing: border-box; }
        .qtn-app .qsx-headcard .qs-form-row__ctrl > input[type="text"],
        .qtn-app .qsx-headcard .qs-form-row__ctrl > textarea,
        .qtn-app .qsx-headcard .qs-form-row__ctrl > select { width: 100% !important; }
        /* Search lists (Customer, Approved By, Prepared By) fill their column. */
        .qtn-app .qsx-sl > div,
        .qtn-app .qsx-sl table { width: 100% !important; }
        .qtn-app .qsx-sl input[id*="txtsearch"] { width: 100% !important; box-sizing: border-box; }
        /* Date boxes: text box + calendar button on one line. */
        .qtn-app .qsx-igrp { display: flex; align-items: center; gap: 6px; flex-wrap: nowrap; }
        .qtn-app .qsx-igrp > input[type="text"] { flex: 1 1 auto; width: auto !important; min-width: 0; }
        /* divdt / divDelDate / div2 are shown/hidden from VB/JS (visibility); only fix their position. */
        .qtn-app .qsx-igrp > div[id$="divdt"],
        .qtn-app .qsx-igrp > div[id$="divDelDate"],
        .qtn-app .qsx-igrp > div[id$="div2"] { flex: 0 0 auto; position: static !important; }
        .qtn-app .qsx-igrp button.btn { height: 28px; min-width: 38px; padding: 0 10px; }
        /* Property Group + SO No on one line. */
        .qtn-app .qsx-pair { display: flex; align-items: center; gap: 8px; flex-wrap: nowrap; }
        .qtn-app .qsx-pair > select { flex: 1 1 auto; min-width: 0; width: auto !important; }
        .qtn-app .qsx-pair > .qsx-so { flex: 0 0 auto; }
        /* Is Approved? check box + its caption. */
        .qtn-app .qsx-chk { display: inline-flex; align-items: center; gap: 6px; }
        .qtn-app .qsx-chk .lbl { padding: 0 !important; }
        /* Short Close / Cancelled side by side. */
        .qtn-app .qsx-flags { display: flex; align-items: center; gap: 24px; flex-wrap: wrap; }
        /* Status (Approved / Cancelled ...) text. */
        .qtn-app span[id$="lblStatus"]:not(:empty) { font-weight: 600; }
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
                <asp:ServiceReference Path="../webservice/WorkOrderService.asmx" />
                <asp:ServiceReference Path="../webservice/SearchList.asmx" />
            </Services>
        </asp:ScriptManager>
        <asp:UpdatePanel ID="uplMain" runat="server" UpdateMode="Conditional" ChildrenAsTriggers="false">
            <ContentTemplate>
                <div id="qsxFitRoot"><div class="qsx-page qtn-app">
                <%-- Blue page-header card (matches the Invoice redesign) --%>
                <div class="qsx-header">
                    <div class="qsx-header__left">
                        <div class="qsx-header__icon">&#128203;</div>
                        <div>
                            <div class="qs-title">Work Order</div>
                            <div class="qs-subtitle">Manufacture / Transaction Entry</div>
                        </div>
                    </div>
                    <div class="qsx-header__right">
                        <%-- Action bar relocated from the old bottom bar. --%>
                        <div class="qsx-header__actions">
                            <asp:UpdatePanel ID="UpdatePanelCtrl" runat="server" UpdateMode="Conditional">
                                <ContentTemplate>
                                    <usrctrl:AMDVC ID="AMDVC" runat="server"></usrctrl:AMDVC>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </div>
                        <%-- Last Work Order number pill (was the Last_VNO / arrow images). --%>
                        <span class="qsx-lastno" title="Last work order number">Last:&nbsp;
                            <asp:UpdatePanel ID="pnlLastWONO" runat="server" UpdateMode="Conditional" RenderMode="Inline">
                                <ContentTemplate>
                                    <asp:Label ID="lblLastWONO" runat="server" Text="0" CssClass="lbl_invoice"></asp:Label>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </span>
                    </div>
                </div>
                <table border="0" cellpadding="0" cellspacing="0" width="853" align="center" class="bor_table">
                    <tr style="display: none;">
                        <td class="head">
                            Work Order
                        </td>
                    </tr>
                    <tr>
                        <td height="20">
                            <asp:HiddenField ID="hidDate" runat="Server"></asp:HiddenField>
                            <asp:HiddenField ID="hidWorkOrderID" runat="Server"></asp:HiddenField>
                            <asp:HiddenField ID="hidYear" runat="server"></asp:HiddenField>
                            <asp:HiddenField ID="hidSessClear" runat="server"></asp:HiddenField>
                            <asp:HiddenField ID="hidGridFill" runat="server"></asp:HiddenField>
                            <asp:HiddenField ID="hidGridFormat" runat="server"></asp:HiddenField>
                            <asp:HiddenField ID="hidSONOSel" runat="server"></asp:HiddenField>
                            <asp:HiddenField ID="hidSONO" runat="server"></asp:HiddenField>
                            <asp:HiddenField ID="hidSOID" runat="server"></asp:HiddenField>
                            <asp:HiddenField ID="hidAgainstChange" runat="server"></asp:HiddenField>
                            <asp:HiddenField ID="hidOptWOVsManufact" runat="server"></asp:HiddenField>
                            <asp:HiddenField ID="hidOptWOVsItem" runat="server"></asp:HiddenField>
                            <asp:HiddenField ID="hidOptWOVsSO" runat="server"></asp:HiddenField>
                            <asp:HiddenField ID="hidOptWOVsCustomer" runat="server"></asp:HiddenField>
                            <asp:HiddenField ID="hidOptWOName" runat="server"></asp:HiddenField>
                            <asp:HiddenField ID="hidOptWOApproval" runat="server"></asp:HiddenField>
                            <asp:HiddenField ID="hidOptWODelDate" runat="server"></asp:HiddenField>
                            <asp:HiddenField ID="hidEmpID" runat="server"></asp:HiddenField>
                            <asp:HiddenField ID="hidEmpName" runat="server"></asp:HiddenField>
                            <asp:HiddenField ID="hidUserRole" runat="server"></asp:HiddenField>
                            <asp:HiddenField ID="hidQtyOverRide" runat="server"></asp:HiddenField>
                            <asp:HiddenField ID="hidGridFillPoP" runat="server"></asp:HiddenField>
                            <asp:HiddenField ID="hidGID" runat="Server"></asp:HiddenField>
                            <%--<asp:HiddenField id="hidCustomer" runat="server"></asp:HiddenField>
<asp:HiddenField id="hidCustomerID" runat="server"></asp:HiddenField>
<asp:HiddenField id="hidPreparedUser" runat="server"></asp:HiddenField>
<asp:HiddenField id="hidPreparedUserID" runat="server"></asp:HiddenField>
<asp:HiddenField id="hidApprovedUser" runat="server"></asp:HiddenField>
<asp:HiddenField id="hidApprovedUserID" runat="server"></asp:HiddenField>--%>
                        </td>
                    </tr>
                    <!--top-->
                    <tr>
                        <td>
                            <div class="qs-card qs-gap qsx-headcard qsx-headcard--top">
                                <div class="qs-section-hd"><div class="qs-section-hd__dot"></div>Header Details</div>
                                <div class="qs-card__body">
                                <%-- Rows follow the tab order, left to right: WO No(1)|Date(2-3),
                                     Against(4)|Property Group(5) + SO No(5), Customer(6)|Status.
                                     TabIndex values are the original ones. --%>
                                <div class="qsx-head-grid">
                                    <!--left-->
                                    <div class="qsx-col">
                                        <div class="qs-form-row">
                                            <div class="qs-form-row__label"><span class="qs-label"><asp:Label ID="lblWONO" runat="Server"></asp:Label></span></div>
                                            <div class="qs-form-row__ctrl">
                                                <asp:TextBox ID="txtWONO" Enabled="False" TabIndex="1" runat="server" CssClass="txtbox_no"></asp:TextBox>
                                            </div>
                                        </div>
                                        <div class="qs-form-row">
                                            <div class="qs-form-row__label"><span class="qs-label">Against</span></div>
                                            <div class="qs-form-row__ctrl">
                                                <asp:DropDownList ID="cboAgainst" onchange="Against_Change()" TabIndex="4" runat="server"
                                                    CssClass="txtbox" Width="120">
                                                    <asp:ListItem Value="1">Direct</asp:ListItem>
                                                </asp:DropDownList>
                                            </div>
                                        </div>
                                        <div class="qs-form-row">
                                            <div class="qs-form-row__label"><span class="qs-label"><asp:Label ID="lblCustomer" runat="Server" Text="Customer"></asp:Label></span></div>
                                            <div class="qs-form-row__ctrl qsx-sl">
                                                <usrctrl:SearchList ID="usrctrlCustomer" UsrCtrlListWidth="450" ValidateJsFn="ValidateCustomer();"
                                                    TabIndex="6" runat="server" WebFunctionName="fnCustomers" WebServiceName="SearchList"
                                                    ItemSelectedJsFn="fnCustomerSelected();" DelayTime="250" ListHeight="170" MaxLength="50"
                                                    UsrCtrlWidth="276"></usrctrl:SearchList>
                                            </div>
                                        </div>
                                    </div>
                                    <!--end Left-->
                                    <!--Right-->
                                    <div class="qsx-col">
                                        <div class="qs-form-row">
                                            <div class="qs-form-row__label"><span class="qs-label">Date</span></div>
                                            <div class="qs-form-row__ctrl">
                                                <asp:UpdatePanel ID="UpdatePaneldate" runat="server" UpdateMode="Conditional">
                                                    <ContentTemplate>
                                                        <div class="qsx-igrp">
                                                            <asp:TextBox ID="txtDate" TabIndex="2" runat="server" CssClass="txtbox_disable" MaxLength="50"
                                                                Enabled="false"></asp:TextBox>
                                                            <div style="display: inline-block;" id="divdt" runat="server">
                                                                <button id="btnreqdt" class="btn" tabindex="3" type="reset" causesvalidation="false" title="Pick date">&#128197;</button>
                                                            </div>
                                                        </div>
                                                    </ContentTemplate>
                                                </asp:UpdatePanel>
                                            </div>
                                        </div>
                                        <div class="qs-form-row">
                                            <div class="qs-form-row__label"><span class="qs-label">Property Group</span></div>
                                            <div class="qs-form-row__ctrl">
                                                <div class="qsx-pair">
                                                    <asp:DropDownList ID="cboProperty" TabIndex="5" runat="Server" CssClass="txtbox"
                                                        Width="100">
                                                        <asp:ListItem Value="-1">Select</asp:ListItem>
                                                    </asp:DropDownList>
                                                    <%--<td class="lbl" width="50"><asp:label ID="lblSoNo" runat="server" Text="SO No"></asp:label></td>--%>
                                                    <div class="qsx-so">
                                                        <usrctrl:SearchList ID="usrctrlSONO" TabIndex="5" runat="server" ValidateJsFn="ValidateSONO();"
                                                            WebFunctionName="GetSONO" WebServiceName="WorkOrderService" ItemSelectedJsFn="fnSONOSelected();"
                                                            ItemScrollJsFn="fnSONOChange();" DelayTime="250" ListHeight="170" MaxLength="10"
                                                            UsrCtrlWidth="85" UsrCtrlListWidth="90"></usrctrl:SearchList>
                                                    </div>
                                                </div>
                                            </div>
                                        </div>
                                        <div class="qs-form-row">
                                            <div class="qs-form-row__label"><span class="qs-label">Status</span></div>
                                            <div class="qs-form-row__ctrl">
                                                <asp:Label ID="lblStatus" CssClass="status_lbl" runat="server"></asp:Label>
                                            </div>
                                        </div>
                                    </div>
                                    <!--end right-->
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
                                            <div class="qs-section-hd"><div class="qs-section-hd__dot"></div>Work Order Items</div>
                                            <div class="qs-card__body" id="qsxLineBody" style="padding: 10px 12px; overflow-x: auto; max-width: 100%;">
                                                <usrctrl:GRID ID="grdWOItems" runat="server"></usrctrl:GRID>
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
                            <div class="qs-card qs-gap qsx-headcard qsx-headcard--foot">
                                <div class="qs-section-hd"><div class="qs-section-hd__dot"></div>Additional Details</div>
                                <div class="qs-card__body">
                                <%-- Same order as before: left column Delivery Date(34-35), Is Approved(36),
                                     Approval Date(37-38), Approved By(39); right column Prepared By(40),
                                     Remarks(41), Short Close(42), Cancelled(43). --%>
                                <div class="qsx-head-grid">
                                    <!--left-->
                                    <div class="qsx-col">
                                        <div class="qs-form-row">
                                            <div class="qs-form-row__label"><span class="qs-label"><asp:Label ID="lblDeliveryDate" Text="Delivery Date" runat="Server"></asp:Label></span></div>
                                            <div class="qs-form-row__ctrl">
                                                <asp:UpdatePanel ID="uplDeliverydate" runat="server" UpdateMode="Conditional">
                                                    <ContentTemplate>
                                                        <div class="qsx-igrp">
                                                            <asp:TextBox ID="txtDeliveryDate" TabIndex="34" runat="server" CssClass="txtbox_disable"
                                                                MaxLength="50" Enabled="false"></asp:TextBox>
                                                            <div style="display: inline-block;" id="divDelDate" runat="server">
                                                                <button id="btnDelDate" class="btn" tabindex="35" type="reset" causesvalidation="false" title="Pick date">&#128197;</button>
                                                            </div>
                                                        </div>
                                                    </ContentTemplate>
                                                </asp:UpdatePanel>
                                            </div>
                                        </div>
                                        <%-- pnlApproval keeps the approval rows together (shown/hidden by VB/JS as before). --%>
                                        <asp:Panel ID="pnlApproval" runat="Server">
                                            <div class="qs-form-row">
                                                <div class="qs-form-row__label">
                                                    <span class="qsx-chk">
                                                        <asp:CheckBox ID="chkIsApproved" onclick="ResetAppControls();" TabIndex="36" runat="server"
                                                            CssClass="lblchkbox"></asp:CheckBox><asp:Label ID="lblIsApproved" Text="Is Approved?"
                                                                runat="Server" class="lbl"></asp:Label>
                                                    </span>
                                                </div>
                                                <div class="qs-form-row__ctrl">
                                                    <div class="qsx-igrp">
                                                        <asp:Label ID="lblApprovedDate" Text="Date" runat="Server" class="lbl"></asp:Label>
                                                        <asp:UpdatePanel ID="uplApprovaldate" runat="server" UpdateMode="Conditional">
                                                            <ContentTemplate>
                                                                <div class="qsx-igrp">
                                                                    <asp:TextBox ID="txtApprovaldate" TabIndex="37" runat="server" CssClass="txtbox_disable"
                                                                        MaxLength="50" Enabled="false"></asp:TextBox>
                                                                    <div style="display: inline-block;" id="div2" runat="server">
                                                                        <button id="btnAppDate" class="btn" tabindex="38" type="reset" causesvalidation="false" title="Pick date">&#128197;</button>
                                                                    </div>
                                                                </div>
                                                            </ContentTemplate>
                                                        </asp:UpdatePanel>
                                                    </div>
                                                </div>
                                            </div>
                                            <div class="qs-form-row">
                                                <div class="qs-form-row__label"><span class="qs-label"><asp:Label ID="lblApprovedBy" Text="Approved By" runat="Server"></asp:Label></span></div>
                                                <div class="qs-form-row__ctrl qsx-sl">
                                                    <usrctrl:SearchList ID="usrctrlApprovedUser" TabIndex="39" runat="server" WebFunctionName="fnExecutives"
                                                        WebServiceName="SearchList" ItemSelectedJsFn="fnApprovedUserSelected();" DelayTime="250"
                                                        ListHeight="170" MaxLength="50" UsrCtrlWidth="276"></usrctrl:SearchList>
                                                </div>
                                            </div>
                                        </asp:Panel>
                                    </div>
                                    <!--end left-->
                                    <!--right-->
                                    <div class="qsx-col">
                                        <div class="qs-form-row">
                                            <div class="qs-form-row__label"><span class="qs-label">Prepared By</span></div>
                                            <div class="qs-form-row__ctrl qsx-sl">
                                                <usrctrl:SearchList ID="usrctrlPreparedUser" TabIndex="40" runat="server" WebFunctionName="fnExecutives"
                                                    WebServiceName="SearchList" ItemSelectedJsFn="fnPreparedUserSelected();" DelayTime="250"
                                                    ListHeight="170" MaxLength="50" UsrCtrlWidth="277"></usrctrl:SearchList>
                                            </div>
                                        </div>
                                        <div class="qs-form-row qs-form-row--top">
                                            <div class="qs-form-row__label"><span class="qs-label">Remarks</span></div>
                                            <div class="qs-form-row__ctrl">
                                                <asp:TextBox ID="txtRemarks" TabIndex="41" runat="server" CssClass="txtbox" Width="277"
                                                    TextMode="MultiLine" Height="40px"></asp:TextBox>
                                            </div>
                                        </div>
                                        <div class="qs-form-row">
                                            <div class="qs-form-row__label"></div>
                                            <div class="qs-form-row__ctrl">
                                                <div class="qsx-flags">
                                                    <asp:Panel ID="pnlShortClose" runat="server">
                                                        <asp:CheckBox ID="chkshortclose" TabIndex="42" runat="server" CssClass="lbl_chk"
                                                            Text="Short Close"></asp:CheckBox>
                                                    </asp:Panel>
                                                    <asp:Panel ID="pnlCancel" runat="server">
                                                        <asp:CheckBox ID="chkCancel" TabIndex="43" runat="server" CssClass="lbl_chk" Text="Cancelled">
                                                        </asp:CheckBox>
                                                    </asp:Panel>
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                    <!--end right-->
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
                                                <td class="head">
                                                    Available New Part Number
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
                                                            <td height="20">
                                                            </td>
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
                                                <td height="20">
                                                </td>
                                            </tr>
                                        </table>
                                    </asp:Panel>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>
                    </tr>
                    <!--Part Number Panel-->
                    <tr>
                        <td height="10">
                        </td>
                    </tr>
                    <!--end bottom-->
                </table>
                </div></div><%-- /qsx-page /qsxFitRoot --%>
            </ContentTemplate>
        </asp:UpdatePanel>
    </div>
    <usrctrl:Color ID="GridColor" runat="server"></usrctrl:Color>
    <br />
</asp:Content>
