<%@ Page Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false"
    CodeFile="TN_JobCard.aspx.vb" Inherits="Maintenance_TN_JobCard" Title="Job Card" %>

<%@ Register TagPrefix="usrctrl" TagName="TAB" Src="~/Usr_Ctrl/MfgJob_Tab.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="GRID" Src="~/Usr_Ctrl/IdeaGrid_Sales.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="GRIDRM" Src="~/Usr_Ctrl/IdeaGrid_Master.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="GRIDSP" Src="~/Usr_Ctrl/IdeaGrid_Stock.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="AMDVC" Src="~/Usr_Ctrl/usrctrl_GENAMDVC_RightsVer2.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="Color" Src="~/Usr_Ctrl/FocusColoring.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="SearchList" Src="~/Usr_Ctrl/UsrCtrl_SearchListVer2.ascx" %>
<%@ Register Assembly="System.Web.Extensions, Version=1.0.61025.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35"
    Namespace="System.Web.UI" TagPrefix="asp" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <br />

    <script language='javascript' src="../js/ideavalidation.js"></script>

    <script language='javascript' src="../js/calendar.js"></script>

    <script language='javascript' src="../js/calendar-en.js"></script>

    <script language='javascript' src="../js/calendar-setup.js"></script>

    <script language='javascript' src="../js/Usrctrl.js"></script>

    <script language='javascript' src="../js/UOMConversion.js"></script>

    <script language='javascript' src="../js/MfgJobCard.js?ver=3.4"></script>

    <script language='javascript' src="../js/Grid_JobCardStagePlan.js?ver=3.1"></script>

    <script lang="ja" src="../js/Grid_JobCardItemGrid.js?v=2"></script>

    <!-- Page-scoped sheet: makes Job Card match the Sales Order redesign. -->
    <link rel="stylesheet" href="../css/quotation-page.css?v=1" />
    <style type="text/css">
        .qtn-app table.bor_table[width="853"] {
            table-layout: fixed; width: 100% !important;
            background: transparent !important; border: none !important;
            box-shadow: none !important;
            -webkit-backdrop-filter: none !important; backdrop-filter: none !important;
        }
        /* Every legacy 853px-wide layout table stretches to the full page width
           so the cards align with the header banner (matches Sales Order). */
        .qtn-app table[width="853"] { width: 100% !important; }
        .qtn-app table.qsx-gridwrap { table-layout: fixed; width: 100% !important; }
        /* Grids keep the app-wide styling from stylz.css (gradient headers,
           striped rows) — exactly like the Sales Order form. The card just
           gives them a white container that scrolls sideways when wide. */
        /* Grid cards must NOT clip vertically, or the Ref.NO / Part No search
           list (an absolutely-positioned <select> popup) gets cut off. Note:
           overflow-x:auto forces overflow-y to auto (spec), which clipped it —
           so use overflow:visible on both the card and its inner body. */
        .qtn-app .qsx-gridcard,
        .qtn-app .qsx-gridcard > .qs-card__body { overflow: visible !important; max-width: 100%; }
        /* The search-list popup escapes the card now, but the NEXT card paints
           over it. Lift whichever grid card is active (has focus inside it) so
           its popup floats above the cards below. Pure CSS, no JS. */
        .qtn-app .qsx-gridcard { position: relative; }
        .qtn-app .qsx-gridcard:focus-within { z-index: 1000; }
        /* Rounder, cleaner data-entry inputs inside the grid header row (the
           add-new row is the GridView HeaderRow, so its cells are <th>). */
        .qtn-app .qsx-gridcard th.grd_head input[type="text"],
        .qtn-app .qsx-gridcard th.grd_head textarea,
        .qtn-app .qsx-gridcard th.grd_head select {
            border: 1px solid #cbd5e1 !important; border-radius: 6px !important;
            background: #fff !important; box-sizing: border-box; max-width: 100%;
        }
        .qtn-app .qsx-gridcard th.grd_head input.hiddencol { border: none !important; }
        html[data-theme="dark"] .qtn-app .qsx-gridcard th.grd_head input[type="text"],
        html[data-theme="dark"] .qtn-app .qsx-gridcard th.grd_head textarea,
        html[data-theme="dark"] .qtn-app .qsx-gridcard th.grd_head select {
            background: var(--qs-surface-raised) !important; color: var(--qs-text) !important; border-color: var(--qs-border) !important;
        }
        /* Header Details ctrl guards. */
        .qtn-app .qsx-headcard .qsx-col,
        .qtn-app .qsx-headcard .qs-form-row__ctrl,
        .qtn-app .qsx-headcard .qsx-igrp,
        .qtn-app .qsx-headcard .qsx-sl { min-width: 0; }
        .qtn-app .qsx-headcard .qs-form-row__ctrl select,
        .qtn-app .qsx-headcard .qs-form-row__ctrl input,
        .qtn-app .qsx-headcard .qs-form-row__ctrl textarea { max-width: 100%; box-sizing: border-box; }
        .qtn-app .qsx-headcard .qsx-igrp { display: flex; align-items: center; gap: 6px; flex-wrap: nowrap; }
        .qtn-app .qsx-headcard .qsx-igrp > input.txtbox_disable { flex: 1 1 auto; min-width: 0; }
        .qtn-app .qsx-headcard .qsx-igrp > div[id*="divdt"],
        .qtn-app .qsx-headcard .qsx-igrp .btn { flex: 0 0 auto; position: static !important; }
        /* Available New Part Number popup → modern modal card. */
        .qtn-app .ANewPartNo {
            position: fixed !important;
            left: 50% !important; top: 50% !important; right: auto !important; bottom: auto !important;
            transform: translate(-50%, -50%);
            z-index: 10000 !important; max-width: 94vw;
        }
        .qtn-app .ANewPartNo::before {
            content: ""; position: fixed; inset: 0;
            background: rgba(15, 23, 42, .45); z-index: -1;
        }
        .qtn-app .ANewPartNo > table.bor_table {
            background: #ffffff !important; border: none !important;
            border-radius: 14px !important; box-shadow: 0 24px 60px rgba(2, 20, 60, .35) !important;
        }
        .qtn-app .ANewPartNo td.head {
            background: linear-gradient(135deg, #2563eb 0%, #3b82f6 100%) !important;
            color: #fff !important; font-weight: 600; font-size: 15px;
            padding: 13px 20px !important; border: none !important; border-radius: 14px 14px 0 0;
        }
    </style>

    <div>
        <asp:ScriptManager ID="ScriptManager1" EnablePartialRendering="true" runat="server">
            <Services>
                <asp:ServiceReference Path="../webservice/JobCardService.asmx" />
                <asp:ServiceReference Path="../webservice/SearchList.asmx" />
            </Services>
        </asp:ScriptManager>
        <asp:UpdatePanel ID="uplMain" runat="server" UpdateMode="Conditional" ChildrenAsTriggers="false">
            <ContentTemplate>
                <div id="qsxFitRoot"><div class="qsx-page qtn-app">
                <%-- Blue page-header card. Action bar (AMDVC) and Last number moved up here. --%>
                <div class="qsx-header">
                    <div class="qsx-header__left">
                        <div class="qsx-header__icon">&#128203;</div>
                        <div>
                            <div class="qs-title">Job Card</div>
                            <div class="qs-subtitle">Manufacture / Transaction Entry</div>
                        </div>
                    </div>
                    <div class="qsx-header__right">
                        <div class="qsx-header__actions">
                            <asp:UpdatePanel ID="UpdatePanelCtrl" runat="server" UpdateMode="Conditional">
                                <ContentTemplate>
                                    <usrctrl:AMDVC ID="AMDVC" runat="server"></usrctrl:AMDVC>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </div>
                        <span class="qsx-lastno" title="Last Job Card number">
                            Last:&nbsp;
                            <asp:UpdatePanel ID="pnlLastJCNO" runat="server" UpdateMode="Conditional">
                                <ContentTemplate>
                                    <asp:Panel ID="panelVNO" runat="server">
                                        <asp:Label ID="lblLastJobCardNO" runat="server" Text="0" CssClass="lbl_invoice"></asp:Label>
                                    </asp:Panel>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </span>
                    </div>
                </div>
                <table border="0" cellpadding="0" cellspacing="0" width="100%">
                    <tr>
                        <td colspan="2">
                            <asp:UpdatePanel ID="pnlTabs" runat="server" UpdateMode="Conditional">
                                <ContentTemplate>
                                    <usrctrl:TAB ID="TAB" runat="server"></usrctrl:TAB>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="2">
                            <table cellspacing="0" cellpadding="0" width="853" border="0" class="bor_table">
                                <tbody>
                                    <tr style="display: none;">
                                        <td class="head" colspan="2">Job Card
                                        </td>
                                    </tr>
                                    <%--</tr>--%>
                                    <tr>
                                        <td height="20" colspan="2">
                                            <asp:HiddenField ID="hidIsSupervisor" runat="server"></asp:HiddenField>
                                            <asp:HiddenField ID="hidDate" runat="server"></asp:HiddenField>
                                            <asp:HiddenField ID="hidreateoverride" runat="server" Value="0"></asp:HiddenField>
                                            <asp:HiddenField ID="hidQtyOverRide" runat="server" Value="0"></asp:HiddenField>
                                            <asp:HiddenField ID="hidApproval" runat="server" Value="0"></asp:HiddenField>
                                            <asp:HiddenField ID="hidpyear" runat="server"></asp:HiddenField>
                                            <asp:HiddenField ID="hidid" runat="server"></asp:HiddenField>
                                            <asp:HiddenField ID="hiddelflg" runat="server"></asp:HiddenField>
                                            <asp:HiddenField ID="HidPopUp" runat="server" Value="0"></asp:HiddenField>
                                            <asp:HiddenField ID="hidGridFill" runat="server"></asp:HiddenField>
                                            <asp:HiddenField ID="hidItemGridFormat" runat="server"></asp:HiddenField>
                                            <asp:HiddenField ID="hidRMGridFormat" runat="server"></asp:HiddenField>
                                            <asp:HiddenField ID="hiduomscale" runat="server"></asp:HiddenField>
                                            <asp:HiddenField ID="hid_SessClear" runat="server"></asp:HiddenField>
                                            <asp:HiddenField ID="hidCustomer" runat="server"></asp:HiddenField>
                                            <asp:HiddenField ID="hidCustomerID" runat="server"></asp:HiddenField>
                                            <asp:HiddenField ID="hidRefNo" runat="server"></asp:HiddenField>
                                            <asp:HiddenField ID="hidRefID" runat="server"></asp:HiddenField>
                                            <asp:HiddenField ID="hidFillRefInfo" runat="server"></asp:HiddenField>
                                            <asp:HiddenField ID="hidAgainstChange" runat="server"></asp:HiddenField>
                                            <asp:HiddenField ID="hidRefNOSel" runat="server"></asp:HiddenField>
                                            <asp:HiddenField ID="hidFillRMGrid" runat="server"></asp:HiddenField>
                                            <asp:HiddenField ID="hidUpdatePkgPlan" runat="server"></asp:HiddenField>
                                            <asp:HiddenField ID="hidJobcardApproval" runat="server"></asp:HiddenField>
                                            <asp:HiddenField ID="hidJobcardVsItems" runat="server"></asp:HiddenField>
                                            <asp:HiddenField ID="hidJobcardVsSalesOrder" runat="server"></asp:HiddenField>
                                            <asp:HiddenField ID="hidJobcardVsWorkOrder" runat="server"></asp:HiddenField>
                                            <asp:HiddenField ID="hidJobcardVsCustomer" runat="server"></asp:HiddenField>
                                            <asp:HiddenField ID="hidJobcardVsJob" runat="server"></asp:HiddenField>
                                            <asp:HiddenField ID="hidJobcardJobType" runat="server"></asp:HiddenField>
                                            <asp:HiddenField ID="hidJCJobTypeDependency" runat="server"></asp:HiddenField>
                                            <asp:HiddenField ID="hidLoginID" runat="server"></asp:HiddenField>
                                            <asp:HiddenField ID="hidLoginName" runat="server"></asp:HiddenField>
                                            <asp:HiddenField ID="hidGridFillPoP" runat="server"></asp:HiddenField>
                                            <asp:HiddenField ID="hidFillPropertyGroup" runat="server"></asp:HiddenField>
                                            <asp:HiddenField ID="hidCopyItems" runat="server"></asp:HiddenField>
                                            <asp:HiddenField ID="hidRefnoPrefix" runat="server" Value="0"></asp:HiddenField>
                                            <asp:HiddenField ID="hidPrint" runat="server"></asp:HiddenField>
                                            <asp:HiddenField ID="hidGID" runat="Server"></asp:HiddenField>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td colspan="2">
                                            <div class="qs-card qs-gap qsx-headcard">
                                                <div class="qs-section-hd"><div class="qs-section-hd__dot"></div>Header Details</div>
                                                <div class="qs-card__body">
                                                <div class="qsx-head-grid">
                                                    <!--Left-->
                                                    <div class="qsx-col">
                                                        <asp:Panel ID="pnlJobType" runat="Server" CssClass="qs-form-row">
                                                            <div class="qs-form-row__label"><asp:Label ID="lblJobType" Text="Job Type" runat="Server" CssClass="qs-label"></asp:Label></div>
                                                            <div class="qs-form-row__ctrl">
                                                                <asp:DropDownList ID="cboJobType" onchange="fnChangeJobType();" TabIndex="1" runat="server" CssClass="txtbox" Width="257"></asp:DropDownList>
                                                            </div>
                                                        </asp:Panel>
                                                        <div class="qsx-topgrid">
                                                            <div class="qs-form-row">
                                                                <div class="qs-form-row__label"><asp:Label ID="lblNo" runat="Server" CssClass="qs-label"></asp:Label></div>
                                                                <div class="qs-form-row__ctrl">
                                                                    <asp:TextBox ID="txtJCNO" TabIndex="4" runat="server" Enabled="False" CssClass="txtbox_no" Width="75"></asp:TextBox>
                                                                </div>
                                                            </div>
                                                            <div class="qs-form-row">
                                                                <div class="qs-form-row__label"><span class="qs-label">Date</span></div>
                                                                <div class="qs-form-row__ctrl">
                                                                    <asp:UpdatePanel ID="UpdatePaneldate" runat="server" UpdateMode="Conditional">
                                                                        <ContentTemplate>
                                                                            <div class="qsx-igrp">
                                                                                <asp:TextBox ID="txtDate" TabIndex="5" runat="server" CssClass="txtbox_disable" MaxLength="50" Enabled="false"></asp:TextBox>
                                                                                <div style="position: relative; display: inline-block;" id="divdt" runat="server">
                                                                                    <button id="btnreqdt" class="btn" tabindex="6" type="reset" causesvalidation="false" title="Pick date">&#128197;</button>
                                                                                </div>
                                                                            </div>
                                                                        </ContentTemplate>
                                                                    </asp:UpdatePanel>
                                                                </div>
                                                            </div>
                                                        </div>
                                                        <div class="qs-form-row">
                                                            <div class="qs-form-row__label"><asp:Panel ID="pnlCustomerLbl" runat="Server"><asp:Label ID="lblCustomer" Text="Customer" runat="Server" CssClass="qs-label"></asp:Label></asp:Panel></div>
                                                            <div class="qs-form-row__ctrl">
                                                                <asp:Panel ID="pnlCustomer" runat="Server">
                                                                    <usrctrl:SearchList ID="usrctrlCustomer" UsrCtrlListWidth="450" TabIndex="7" runat="server" WebFunctionName="fnCustomers" WebServiceName="SearchList" ItemSelectedJsFn="fncustomerselected();" DelayTime="250" ListHeight="170" MaxLength="50" UsrCtrlWidth="277"></usrctrl:SearchList>
                                                                </asp:Panel>
                                                            </div>
                                                        </div>
                                                    </div>
                                                    <!--End Left-->
                                                    <!--Right-->
                                                    <div class="qsx-col">
                                                        <div class="qs-form-row">
                                                            <div class="qs-form-row__label"><span class="qs-label">Reference</span></div>
                                                            <div class="qs-form-row__ctrl">
                                                                <asp:TextBox ID="txtReference" TabIndex="2" runat="server" Width="250" CssClass="txtbox" MaxLength="50"></asp:TextBox>
                                                            </div>
                                                        </div>
                                                        <div class="qs-form-row">
                                                            <div class="qs-form-row__label"><span class="qs-label">Against</span></div>
                                                            <div class="qs-form-row__ctrl">
                                                                <div class="qsx-igrp" style="flex-wrap: wrap;">
                                                                    <asp:UpdatePanel ID="uplAgainst" runat="server" UpdateMode="Conditional">
                                                                        <ContentTemplate>
                                                                            <asp:DropDownList ID="cboAgainst" onchange="Against_Change()" TabIndex="3" runat="server" CssClass="txtbox" Width="120">
                                                                                <asp:ListItem Value="1">Direct</asp:ListItem>
                                                                                <asp:ListItem Value="2">Sale Order</asp:ListItem>
                                                                                <asp:ListItem Value="3">Work Order</asp:ListItem>
                                                                                <asp:ListItem Value="4">Job Card</asp:ListItem>
                                                                            </asp:DropDownList>
                                                                        </ContentTemplate>
                                                                    </asp:UpdatePanel>
                                                                    <asp:Panel ID="pnlRefNo" CssClass="hiddencol" runat="Server">
                                                                        <usrctrl:SearchList ID="usrctrlRefNo" UsrCtrlVisibility="false" TabIndex="4" runat="server" WebFunctionName="GetRefNoForJobCard" WebServiceName="JobCardService" ItemSelectedJsFn="fnSelectRefNo();" ValidateJsFn="ValidateRefNO();" DelayTime="250" ListHeight="170" UsrCtrlListWidth="105" MaxLength="50" UsrCtrlWidth="100"></usrctrl:SearchList>
                                                                    </asp:Panel>
                                                                </div>
                                                            </div>
                                                        </div>
                                                        <asp:UpdatePanel ID="udpPropertyGroup" runat="server" UpdateMode="Conditional">
                                                            <ContentTemplate>
                                                                <asp:Panel ID="pnlPropertyGroup" runat="Server" CssClass="qs-form-row">
                                                                    <div class="qs-form-row__label"><asp:Label ID="lblPropertyGroup" runat="server" CssClass="qs-label" Text="Property Group"></asp:Label></div>
                                                                    <div class="qs-form-row__ctrl">
                                                                        <asp:DropDownList ID="cboProperty" TabIndex="8" runat="Server" CssClass="txtbox" Width="257">
                                                                            <asp:ListItem Value="-1">Select</asp:ListItem>
                                                                        </asp:DropDownList>
                                                                    </div>
                                                                </asp:Panel>
                                                            </ContentTemplate>
                                                        </asp:UpdatePanel>
                                                    </div>
                                                    <!--End Right-->
                                                </div><%-- /qsx-head-grid --%>
                                                </div><%-- /qs-card__body --%>
                                            </div><%-- /qs-card Header Details --%>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td align="center" colspan="2">
                                            <asp:UpdatePanel ID="pnlItemStock" runat="server" UpdateMode="Conditional" Visible="false">
                                                <ContentTemplate>
                                                    <asp:GridView ID="grdItemStock" runat="Server" AutoGenerateColumns="False">
                                                        <RowStyle CssClass="grd_content"></RowStyle>
                                                        <HeaderStyle CssClass="grd_head"></HeaderStyle>
                                                        <AlternatingRowStyle CssClass="grd_altcolrs"></AlternatingRowStyle>
                                                        <Columns>
                                                            <asp:BoundField DataField="StockPoint" HeaderText="StockPoint"></asp:BoundField>
                                                            <asp:BoundField DataField="Stock" HeaderText="Stock"></asp:BoundField>
                                                        </Columns>
                                                    </asp:GridView>
                                                </ContentTemplate>
                                            </asp:UpdatePanel>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td height="15" colspan="2"></td>
                                    </tr>
                                    <tr>
                                        <td colspan="2">
                                            <div class="qs-card qs-gap qsx-gridcard">
                                                <div class="qs-card__body" style="padding: 10px 12px; overflow-x: auto; max-width: 100%;">
                                                    <asp:UpdatePanel ID="uplItemsGrid" runat="server" UpdateMode="Conditional">
                                                        <ContentTemplate>
                                                            <usrctrl:GRID ID="grdItemsGrid" runat="server"></usrctrl:GRID>
                                                        </ContentTemplate>
                                                    </asp:UpdatePanel>
                                                </div>
                                            </div>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td height="15" colspan="2"></td>
                                    </tr>
                                    <tr>
                                        <td colspan="2">
                                            <table cellspacing="0" cellpadding="0" width="853" border="0">
                                                <tbody>
                                                    <tr>
                                                        <td valign="top" width="427">
                                                            <table cellspacing="0" cellpadding="0" width="600" border="0">
                                                                <tbody>
                                                                    <tr>
                                                                        <td class="lbl">Job Items
                                                                        </td>
                                                                        <td>
                                                                            <asp:UpdatePanel ID="uplBaseItems" runat="server" UpdateMode="Conditional">
                                                                                <ContentTemplate>
                                                                                    <asp:DropDownList ID="cboBaseItems" OnChange="fnBaseItemChange()" TabIndex="40" runat="server"
                                                                                        CssClass="txtbox">
                                                                                        <asp:ListItem Value="-1">Select</asp:ListItem>
                                                                                    </asp:DropDownList>
                                                                                </ContentTemplate>
                                                                            </asp:UpdatePanel>
                                                                        </td>
                                                                        <td width="50px"></td>
                                                                        <td>
                                                                            <asp:UpdatePanel ID="uplbtnItems" runat="server" UpdateMode="conditional">
                                                                                <ContentTemplate>
                                                                                    <asp:Panel ID="pnlCopyItems" runat="server">
                                                                                        <table cellspacing="0" cellpadding="0" width="325" border="0">
                                                                                            <tr>
                                                                                                <td class="lbl">Copy Items
                                                                                                </td>
                                                                                                <td>
                                                                                                    <asp:UpdatePanel ID="uplCopyItems" runat="server" UpdateMode="Conditional">
                                                                                                        <ContentTemplate>
                                                                                                            <asp:CheckBoxList ID="cklCopyItems" CssClass="txtbox" Width="200" RepeatColumns="2"
                                                                                                                BorderStyle="Solid" runat="server">
                                                                                                            </asp:CheckBoxList>
                                                                                                        </ContentTemplate>
                                                                                                    </asp:UpdatePanel>
                                                                                                    <%--<asp:CheckBoxList ID="cklCopyItems" CssClass="txtbox" Width="200" RepeatColumns="2" BorderStyle="Solid" runat="server"></asp:CheckBoxList>--%>
                                                                                                </td>
                                                                                                <td>
                                                                                                    <asp:Button ID="btnCopyItems" OnClientClick="return fnValidateCopyItems();" runat="Server"
                                                                                                        CssClass="btn" Text="Copy" />
                                                                                                </td>
                                                                                            </tr>
                                                                                        </table>
                                                                                    </asp:Panel>
                                                                                </ContentTemplate>
                                                                            </asp:UpdatePanel>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td height="15" colspan="6"></td>
                                                                    </tr>
                                                                </tbody>
                                                            </table>
                                                        </td>
                                                        <td valign="top" width="426"></td>
                                                    </tr>
                                                </tbody>
                                            </table>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td colspan="2">
                                            <div class="qs-card qs-gap qsx-gridcard">
                                                <div class="qs-card__body" style="padding: 10px 12px; overflow-x: auto; max-width: 100%;">
                                                    <asp:Panel ID="pnlStagePlan" runat="Server">
                                                        <usrctrl:GRIDSP ID="grdStagePlan" runat="server"></usrctrl:GRIDSP>
                                                    </asp:Panel>
                                                </div>
                                            </div>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td height="15"></td>
                                    </tr>
                                    <%--<tr>
<asp:Label id="lblmsgdisplay" runat="server" cssclass="error_msg"></asp:Label>
<td align="center"><usrctrl:GRIDRM id="grdRMGrid" runat="server"></usrctrl:GRIDRM></td>
</tr>--%>
                                    <tr>
                                        <td colspan="2">
                                            <div class="qs-card qs-gap qsx-gridcard">
                                                <div class="qs-card__body" style="padding: 10px 12px; overflow-x: auto; max-width: 100%;">
                                                    <asp:UpdatePanel ID="uplRMGrid" runat="server" UpdateMode="Conditional">
                                                        <ContentTemplate>
                                                            <asp:Label ID="lblmsgdisplay" runat="server" class="error_msg"></asp:Label>
                                                            <usrctrl:GRIDRM ID="grdRMGrid" runat="server"></usrctrl:GRIDRM>
                                                        </ContentTemplate>
                                                    </asp:UpdatePanel>
                                                </div>
                                            </div>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td height="15"></td>
                                    </tr>
                                    <tr>
                                        <td colspan="2">
                                            <div class="qs-card qs-gap qsx-gridcard">
                                                <div class="qs-card__body" style="padding: 10px 12px; overflow-x: auto; max-width: 100%;">
                                            <asp:UpdatePanel ID="uplInvRMGrid" runat="server" UpdateMode="Conditional">
                                                <ContentTemplate>
                                                    <asp:Panel ID="pnlInvGrids" runat="Server">
                                                        <asp:GridView ID="grdInvRMGrid" runat="Server" AutoGenerateColumns="False">
                                                            <Columns>
                                                                <asp:BoundField DataField="Name"></asp:BoundField>
                                                                <asp:BoundField DataField="Code"></asp:BoundField>
                                                                <asp:BoundField DataField="StageID"></asp:BoundField>
                                                                <asp:BoundField DataField="RefDetailID"></asp:BoundField>
                                                                <asp:BoundField DataField="BaseItemID"></asp:BoundField>
                                                                <asp:BoundField DataField="PartNumber"></asp:BoundField>
                                                                <asp:BoundField DataField="Item"></asp:BoundField>
                                                                <asp:BoundField DataField="ItemID"></asp:BoundField>
                                                                <asp:BoundField DataField="RMDetailId"></asp:BoundField>
                                                                <asp:BoundField DataField="DesignID"></asp:BoundField>
                                                                <asp:BoundField DataField="TransUOM"></asp:BoundField>
                                                                <asp:BoundField DataField="BaseUOMName"></asp:BoundField>
                                                                <asp:BoundField DataField="BaseUOMId"></asp:BoundField>
                                                                <asp:BoundField DataField="Qty"></asp:BoundField>
                                                                <asp:BoundField DataField="SPGravity"></asp:BoundField>
                                                                <asp:BoundField DataField="TransQty"></asp:BoundField>
                                                                <asp:BoundField DataField="TransUOMId"></asp:BoundField>
                                                                <asp:BoundField DataField="AllowDeletion"></asp:BoundField>
                                                                <asp:BoundField DataField="UOMScale"></asp:BoundField>
                                                                <asp:BoundField DataField="OrdNo"></asp:BoundField>
                                                                <asp:BoundField DataField="ICURRENT_AMD"></asp:BoundField>
                                                            </Columns>
                                                        </asp:GridView>
                                                        <br />
                                                        <asp:GridView ID="grdInvJobStage" runat="Server" AutoGenerateColumns="False">
                                                            <Columns>
                                                                <asp:BoundField DataField="JobStageID"></asp:BoundField>
                                                                <asp:BoundField DataField="RefDetailID"></asp:BoundField>
                                                                <asp:BoundField DataField="BaseItemID"></asp:BoundField>
                                                                <asp:BoundField DataField="Name"></asp:BoundField>
                                                                <asp:BoundField DataField="Code"></asp:BoundField>
                                                                <asp:BoundField DataField="StageID"></asp:BoundField>
                                                                <asp:BoundField DataField="JobStageID"></asp:BoundField>
                                                                <asp:BoundField DataField="ProductionType"></asp:BoundField>
                                                                <asp:BoundField DataField="ProductionType_id"></asp:BoundField>
                                                                <asp:BoundField DataField="ProductionPoint"></asp:BoundField>
                                                                <asp:BoundField DataField="ProductionPointID"></asp:BoundField>
                                                                <asp:BoundField DataField="AllowDeletion"></asp:BoundField>
                                                                <asp:BoundField DataField="ICURRENT_AMD"></asp:BoundField>
                                                            </Columns>
                                                        </asp:GridView>
                                                        <br />
                                                    </asp:Panel>
                                                    <span class="lbl_gridHeading">Raw Material Summary</span>
                                                    <asp:GridView ID="grdRMSummaryGrid" runat="Server" AutoGenerateColumns="False">
                                                        <RowStyle CssClass="grd_content"></RowStyle>
                                                        <HeaderStyle CssClass="grd_head"></HeaderStyle>
                                                        <AlternatingRowStyle CssClass="grd_altcolrs"></AlternatingRowStyle>
                                                        <Columns>
                                                            <asp:BoundField DataField="JobRMPlanSummaryID" HeaderText="JobRMPlanSummaryID" Visible="False"></asp:BoundField>
                                                            <asp:BoundField DataField="PartNumber" HeaderText="Part Number"></asp:BoundField>
                                                            <asp:BoundField DataField="ItemID" HeaderText="Item" Visible="false"></asp:BoundField>
                                                            <asp:BoundField DataField="Item" HeaderText="Item"></asp:BoundField>
                                                            <asp:BoundField DataField="UOM" HeaderText="UOM"></asp:BoundField>
                                                            <asp:BoundField DataField="Quantity" HeaderText="Quantity"></asp:BoundField>
                                                            <asp:TemplateField HeaderText="SubJob Applicable">
                                                                <ItemTemplate>
                                                                    <asp:CheckBox ID="chkIsAppSubJob" runat="server" AutoPostBack="true" OnCheckedChanged="chkIsAppSubJob_CheckedChanged"
                                                                        Checked='<%# Eval("IsSubJobApplicable") %>' />
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                            <asp:BoundField DataField="Trans_Quantity" HeaderText="Trans_Quantity" Visible="False"></asp:BoundField>
                                                            <asp:BoundField DataField="Trans_UOMID" HeaderText="Trans_UOMID" Visible="False"></asp:BoundField>
                                                            <asp:BoundField DataField="AllowDeletion" HeaderText="AllowDeletion" Visible="False"></asp:BoundField>
                                                        </Columns>
                                                    </asp:GridView>
                                                    <br />
                                                    <asp:Panel ID="pnlPackingPlan" runat="Server">
                                                        <span class="lbl_gridHeading">Packing Plan</span>
                                                        <asp:GridView ID="grdPackingPlan" runat="server" AutoGenerateColumns="False">
                                                            <RowStyle CssClass="grd_content"></RowStyle>
                                                            <HeaderStyle CssClass="grd_head"></HeaderStyle>
                                                            <AlternatingRowStyle CssClass="grd_altcolrs"></AlternatingRowStyle>
                                                            <Columns>
                                                                <asp:BoundField DataField="ProductCode" HeaderText="Product Code">
                                                                    <ItemStyle CssClass="pad_width" Width="150" HorizontalAlign="left"></ItemStyle>
                                                                </asp:BoundField>
                                                                <asp:BoundField DataField="Item" HeaderText="Product Name">
                                                                    <ItemStyle CssClass="pad_width" Width="150" HorizontalAlign="left"></ItemStyle>
                                                                </asp:BoundField>
                                                                <asp:TemplateField HeaderText="G1">
                                                                    <ItemStyle></ItemStyle>
                                                                    <ItemTemplate>
                                                                        <asp:TextBox ID="txtG1" runat="server" CssClass="txtbox" Width="75" onkeypress="return PrecessKeyDecimal(this,event)"
                                                                            onblur="fnDisValidate(this);" MaxLength="12" TabIndex="41"></asp:TextBox>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                                <asp:TemplateField HeaderText="G2">
                                                                    <ItemStyle></ItemStyle>
                                                                    <ItemTemplate>
                                                                        <asp:TextBox ID="txtG2" runat="server" CssClass="txtbox" Width="75" onkeypress="return PrecessKeyDecimal(this,event)"
                                                                            onblur="fnDisValidate(this);" MaxLength="12" TabIndex="41"></asp:TextBox>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                                <asp:TemplateField HeaderText="G3">
                                                                    <ItemStyle></ItemStyle>
                                                                    <ItemTemplate>
                                                                        <asp:TextBox ID="txtG3" runat="server" CssClass="txtbox" Width="75" onkeypress="return PrecessKeyDecimal(this,event)"
                                                                            onblur="fnDisValidate(this);" MaxLength="12" TabIndex="41"></asp:TextBox>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                                <asp:TemplateField HeaderText="G4">
                                                                    <ItemStyle></ItemStyle>
                                                                    <ItemTemplate>
                                                                        <asp:TextBox ID="txtG4" runat="server" CssClass="txtbox" Width="75" onkeypress="return PrecessKeyDecimal(this,event)"
                                                                            onblur="fnDisValidate(this);" MaxLength="12" TabIndex="41"></asp:TextBox>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                                <asp:TemplateField HeaderText="G5">
                                                                    <ItemStyle></ItemStyle>
                                                                    <ItemTemplate>
                                                                        <asp:TextBox ID="txtG5" runat="server" CssClass="txtbox" Width="75" onkeypress="return PrecessKeyDecimal(this,event)"
                                                                            onblur="fnDisValidate(this);" MaxLength="12" TabIndex="41"></asp:TextBox>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                                <asp:TemplateField HeaderText="G6">
                                                                    <ItemStyle></ItemStyle>
                                                                    <ItemTemplate>
                                                                        <asp:TextBox ID="txtG6" runat="server" CssClass="txtbox" Width="75" onkeypress="return PrecessKeyDecimal(this,event)"
                                                                            onblur="fnDisValidate(this);" MaxLength="12" TabIndex="41"></asp:TextBox>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                                <asp:TemplateField HeaderText="G7">
                                                                    <ItemStyle></ItemStyle>
                                                                    <ItemTemplate>
                                                                        <asp:TextBox ID="txtG7" runat="server" CssClass="txtbox" Width="75" onkeypress="return PrecessKeyDecimal(this,event)"
                                                                            onblur="fnDisValidate(this);" MaxLength="12" TabIndex="41"></asp:TextBox>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                                <asp:TemplateField HeaderText="G8">
                                                                    <ItemStyle></ItemStyle>
                                                                    <ItemTemplate>
                                                                        <asp:TextBox ID="txtG8" runat="server" CssClass="txtbox" Width="75" onkeypress="return PrecessKeyDecimal(this,event)"
                                                                            onblur="fnDisValidate(this);" MaxLength="12" TabIndex="41"></asp:TextBox>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                                <asp:TemplateField HeaderText="G9">
                                                                    <ItemStyle></ItemStyle>
                                                                    <ItemTemplate>
                                                                        <asp:TextBox ID="txtG9" runat="server" CssClass="txtbox" Width="75" onkeypress="return PrecessKeyDecimal(this,event)"
                                                                            onblur="fnDisValidate(this);" MaxLength="12" TabIndex="41"></asp:TextBox>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                                <asp:TemplateField HeaderText="G10">
                                                                    <ItemStyle></ItemStyle>
                                                                    <ItemTemplate>
                                                                        <asp:TextBox ID="txtG10" runat="server" CssClass="txtbox" Width="75" onkeypress="return PrecessKeyDecimal(this,event)"
                                                                            onblur="fnDisValidate(this);" MaxLength="12" TabIndex="41"></asp:TextBox>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                                <asp:TemplateField HeaderText="G11">
                                                                    <ItemStyle></ItemStyle>
                                                                    <ItemTemplate>
                                                                        <asp:TextBox ID="txtG11" runat="server" CssClass="txtbox" Width="75" onkeypress="return PrecessKeyDecimal(this,event)"
                                                                            onblur="fnDisValidate(this);" MaxLength="12" TabIndex="41"></asp:TextBox>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                                <asp:TemplateField HeaderText="G12">
                                                                    <ItemStyle></ItemStyle>
                                                                    <ItemTemplate>
                                                                        <asp:TextBox ID="txtG12" runat="server" CssClass="txtbox" Width="75" onkeypress="return PrecessKeyDecimal(this,event)"
                                                                            onblur="fnDisValidate(this);" MaxLength="12" TabIndex="41"></asp:TextBox>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                                <asp:TemplateField HeaderText="G13">
                                                                    <ItemStyle></ItemStyle>
                                                                    <ItemTemplate>
                                                                        <asp:TextBox ID="txtG13" runat="server" CssClass="txtbox" Width="75" onkeypress="return PrecessKeyDecimal(this,event)"
                                                                            onblur="fnDisValidate(this);" MaxLength="12" TabIndex="41"></asp:TextBox>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                                <asp:TemplateField HeaderText="G14">
                                                                    <ItemStyle></ItemStyle>
                                                                    <ItemTemplate>
                                                                        <asp:TextBox ID="txtG14" runat="server" CssClass="txtbox" Width="75" onkeypress="return PrecessKeyDecimal(this,event)"
                                                                            onblur="fnDisValidate(this);" MaxLength="12" TabIndex="41"></asp:TextBox>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                                <asp:TemplateField HeaderText="G15">
                                                                    <ItemStyle></ItemStyle>
                                                                    <ItemTemplate>
                                                                        <asp:TextBox ID="txtG15" runat="server" CssClass="txtbox" Width="75" onkeypress="return PrecessKeyDecimal(this,event)"
                                                                            onblur="fnDisValidate(this);" MaxLength="12" TabIndex="41"></asp:TextBox>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                                <asp:TemplateField HeaderText="G16">
                                                                    <ItemStyle></ItemStyle>
                                                                    <ItemTemplate>
                                                                        <asp:TextBox ID="txtG16" runat="server" CssClass="txtbox" Width="75" onkeypress="return PrecessKeyDecimal(this,event)"
                                                                            onblur="fnDisValidate(this);" MaxLength="12" TabIndex="41"></asp:TextBox>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                                <asp:TemplateField HeaderText="G17">
                                                                    <ItemStyle></ItemStyle>
                                                                    <ItemTemplate>
                                                                        <asp:TextBox ID="txtG17" runat="server" CssClass="txtbox" Width="75" onkeypress="return PrecessKeyDecimal(this,event)"
                                                                            onblur="fnDisValidate(this);" MaxLength="12" TabIndex="41"></asp:TextBox>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                                <asp:TemplateField HeaderText="G18">
                                                                    <ItemStyle></ItemStyle>
                                                                    <ItemTemplate>
                                                                        <asp:TextBox ID="txtG18" runat="server" CssClass="txtbox" Width="75" onkeypress="return PrecessKeyDecimal(this,event)"
                                                                            onblur="fnDisValidate(this);" MaxLength="12" TabIndex="41"></asp:TextBox>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                                <asp:TemplateField HeaderText="G19">
                                                                    <ItemStyle></ItemStyle>
                                                                    <ItemTemplate>
                                                                        <asp:TextBox ID="txtG19" runat="server" CssClass="txtbox" Width="75" onkeypress="return PrecessKeyDecimal(this,event)"
                                                                            onblur="fnDisValidate(this);" MaxLength="12" TabIndex="41"></asp:TextBox>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                                <asp:TemplateField HeaderText="G20">
                                                                    <ItemStyle></ItemStyle>
                                                                    <ItemTemplate>
                                                                        <asp:TextBox ID="txtG20" runat="server" CssClass="txtbox" Width="75" onkeypress="return PrecessKeyDecimal(this,event)"
                                                                            onblur="fnDisValidate(this);" MaxLength="12" TabIndex="41"></asp:TextBox>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                            </Columns>
                                                        </asp:GridView>
                                                        <br />
                                                        <asp:Label ID="lblTotalPackQty" runat="Server" CssClass="lbl" Text="Total Pack Qty"></asp:Label>
                                                        &nbsp;
                                                        <asp:TextBox ID="txtTotalPackQty" runat="server" CssClass="txtbox_disable" MaxLength="50"
                                                            Enabled="false" TabIndex="77"></asp:TextBox>
                                                    </asp:Panel>
                                                </ContentTemplate>
                                            </asp:UpdatePanel>
                                                </div>
                                            </div>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td height="15"></td>
                                    </tr>
                                    <tr>
                                        <td colspan="2">
                                            <div class="qs-card qs-gap qsx-headcard">
                                                <div class="qs-section-hd"><div class="qs-section-hd__dot"></div>Approval</div>
                                                <div class="qs-card__body">
                                                <div class="qsx-head-grid">
                                                    <!--Left-->
                                                    <div class="qsx-col">
                                                        <div class="qs-form-row">
                                                            <div class="qs-form-row__label"><span class="qs-label">Prepared By</span></div>
                                                            <div class="qs-form-row__ctrl">
                                                                <usrctrl:SearchList ID="usrctrlPreparedUser" TabIndex="90" runat="server" WebFunctionName="fnExecutives" WebServiceName="SearchList" ItemSelectedJsFn="fnPreparedUserSelected();" DelayTime="250" ListHeight="170" MaxLength="50" UsrCtrlWidth="277"></usrctrl:SearchList>
                                                            </div>
                                                        </div>
                                                    </div>
                                                    <!--End Left-->
                                                    <!--Right-->
                                                    <div class="qsx-col">
                                                        <asp:Panel ID="pnlApproval" runat="Server">
                                                            <div class="qs-form-row">
                                                                <div class="qs-form-row__label">&nbsp;</div>
                                                                <div class="qs-form-row__ctrl">
                                                                    <asp:UpdatePanel ID="uplAppChk" runat="server" UpdateMode="Conditional">
                                                                        <ContentTemplate>
                                                                            <asp:CheckBox ID="chkIsApproved" runat="server" OnClick="EnableAppCtrls();" TabIndex="91" CssClass="lblchkbox" Text="Is Approved?"></asp:CheckBox>
                                                                        </ContentTemplate>
                                                                    </asp:UpdatePanel>
                                                                </div>
                                                            </div>
                                                            <div class="qs-form-row">
                                                                <div class="qs-form-row__label"><span class="qs-label">Approved Date</span></div>
                                                                <div class="qs-form-row__ctrl">
                                                                    <asp:UpdatePanel ID="uplApprovaldate" runat="server" UpdateMode="Conditional">
                                                                        <ContentTemplate>
                                                                            <div class="qsx-igrp">
                                                                                <asp:TextBox ID="txtApprovaldate" TabIndex="92" runat="server" CssClass="txtbox_disable" MaxLength="50" Enabled="false"></asp:TextBox>
                                                                                <div style="position: relative; display: inline-block;" id="divApp" runat="server">
                                                                                    <button id="btnAppDate" class="btn" disabled="true" tabindex="93" type="reset" causesvalidation="false" title="Pick date">&#128197;</button>
                                                                                </div>
                                                                            </div>
                                                                        </ContentTemplate>
                                                                    </asp:UpdatePanel>
                                                                </div>
                                                            </div>
                                                            <div class="qs-form-row">
                                                                <div class="qs-form-row__label"><span class="qs-label">Approved By</span></div>
                                                                <div class="qs-form-row__ctrl">
                                                                    <asp:UpdatePanel ID="uplApprovedUser" runat="server" UpdateMode="Conditional">
                                                                        <ContentTemplate>
                                                                            <usrctrl:SearchList ID="usrctrlApprovedUser" TabIndex="94" runat="server" WebFunctionName="fnExecutives" WebServiceName="SearchList" ItemSelectedJsFn="" DelayTime="250" ListHeight="170" MaxLength="50" UsrCtrlWidth="277"></usrctrl:SearchList>
                                                                        </ContentTemplate>
                                                                    </asp:UpdatePanel>
                                                                </div>
                                                            </div>
                                                        </asp:Panel>
                                                    </div>
                                                    <!--End Right-->
                                                </div><%-- /qsx-head-grid --%>
                                                </div><%-- /qs-card__body --%>
                                            </div><%-- /qs-card Approval --%>
                                        </td>
                                    </tr>
                                    <!--Part Number Panel-->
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
                                    <!--Part Number Panel-->
                                    <tr>
                                        <td height="15"></td>
                                    </tr>
                                    <%--
<tr>
<td>
<asp:UpdatePanel id="upnlSNOSummary" runat="server" UpdateMode="Conditional">
<ContentTemplate>
<asp:GridView id="grdSNOSummary" AutoGenerateColumns="False" runat="server">
<RowStyle CssClass="grd_content"></RowStyle>
<headerstyle CssClass="grd_head"></headerstyle>
<AlternatingRowStyle CssClass="grd_altcolrs"></AlternatingRowStyle>
<columns>
<asp:BoundField DataField="VoucherSerialID" HeaderText="JobCardSerialID">
<itemstyle CssClass="pad_width"></itemstyle>
</asp:BoundField>
<asp:BoundField DataField="VoucherDetailID" HeaderText="OrderDetailID">
<itemstyle CssClass="pad_width"></itemstyle>
</asp:BoundField>
<asp:BoundField DataField="VoucherID" HeaderText="VoucherID">
<itemstyle CssClass="pad_width"></itemstyle>
</asp:BoundField>
<asp:BoundField DataField="VoucherLineID" HeaderText="VoucherLineID">
<itemstyle CssClass="pad_width"></itemstyle>
</asp:BoundField>
<asp:BoundField DataField="ItemID" HeaderText="ItemID">
<itemstyle CssClass="pad_width"></itemstyle>
</asp:BoundField>
<asp:BoundField DataField="SerialNo" HeaderText="SerialNo">
<itemstyle CssClass="pad_width"></itemstyle>
</asp:BoundField>
<asp:BoundField DataField="Quantity" HeaderText="Quantity">
<itemstyle CssClass="pad_width"></itemstyle>
</asp:BoundField>
<asp:BoundField DataField="HSerialID" HeaderText="HSerialID">
<itemstyle CssClass="pad_width"></itemstyle>
</asp:BoundField>
<asp:BoundField DataField="AllowDeletion" HeaderText="AllowDeletion">
<ItemStyle CssClass="pad_width"></ItemStyle>
</asp:BoundField>
<asp:BoundField DataField="ICURRENT_AMD" HeaderText="ICURRENT_AMD">
<itemstyle CssClass="pad_width"></itemstyle>
</asp:BoundField>
</columns>
</asp:GridView>
</ContentTemplate>
</asp:UpdatePanel> </td>
</tr>--%>
                                    <%--                        <tr>
                            <td height="15"></td>
                        </tr>--%>
                                </tbody>
                            </table>
                        </td>
                    </tr>
                </table>
                </div></div><%-- /qsx-page /qsxFitRoot --%>
            </ContentTemplate>
        </asp:UpdatePanel>
    </div>
    <usrctrl:Color ID="GridColor" runat="server"></usrctrl:Color>
    <br />
</asp:Content>
