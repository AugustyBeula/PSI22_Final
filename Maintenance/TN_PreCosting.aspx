<%@ Page Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false" CodeFile="TN_PreCosting.aspx.vb" Inherits="Maintenance_PreCosting" Title="PreCosting" %>

<%@ Register Assembly="System.Web.Extensions, Version=1.0.61025.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35"
    Namespace="System.Web.UI" TagPrefix="asp" %>
<%@ Register TagPrefix="usrctrl" TagName="Color" Src="~/Usr_Ctrl/FocusColoring.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="AMDVC" Src="~/Usr_Ctrl/usrctrl_GENAMDVC_RightsVer2.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="SearchList" Src="~/Usr_Ctrl/UsrCtrl_SearchListVer2.ascx" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script language='javascript' src="../js/calendar.js" type="text/javascript"></script>
    <script language='javascript' src="../js/calendar-en.js" type="text/javascript"></script>
    <script language='javascript' src="../js/calendar-setup.js" type="text/javascript"></script>
    <script language='javascript' type='text/javascript' src='../js/ideavalidation.js'></script>
    <%-- Redesign (matches Invoice / Production). Global look comes from css/psi-redesign.css
         (injected by the master for pages listed in App_Code/PSIRedesign.vb); this page-scoped sheet
         adds the card layout. Markup-only change: every server control ID, UpdatePanel, TabIndex and
         JS hook is the same as before (backup: TN_PreCosting.aspx.bak_predesign_20261204). --%>
    <link rel="stylesheet" href="../css/quotation-page.css?v=1" />
    <style type="text/css">
        /* Legacy 853 frame stretches to full width; drop the bor_table chrome so only the cards show. */
        .qtn-app table.bor_table[width="853"] {
            table-layout: fixed; width: 100% !important;
            background: transparent !important; border: none !important; box-shadow: none !important;
            -webkit-backdrop-filter: none !important; backdrop-filter: none !important;
        }
        /* The cards are separate layers (backdrop-filter): lift the header card above later cards
           so the Part Number search list is not painted under them. */
        .qtn-app .qsx-headcard--top { position: relative; z-index: 40; }
        .qtn-app .qsx-headcard--foot { position: relative; z-index: 20; }
        /* Header card: equal-height rows so left/right line up; every field fills its column. */
        .qtn-app .qsx-headcard .qs-form-row { min-height: 44px; align-items: center; }
        .qtn-app .qsx-headcard .qs-form-row__ctrl input,
        .qtn-app .qsx-headcard .qs-form-row__ctrl select,
        .qtn-app .qsx-headcard .qs-form-row__ctrl textarea { max-width: 100%; box-sizing: border-box; }
        .qtn-app .qsx-headcard .qs-form-row__ctrl > input[type="text"],
        .qtn-app .qsx-headcard .qs-form-row__ctrl > div > input[type="text"],
        .qtn-app .qsx-headcard .qs-form-row__ctrl > div > select,
        .qtn-app .qsx-headcard .qs-form-row__ctrl textarea { width: 100% !important; }
        /* Part Number search list fills its column. */
        .qtn-app .qsx-sl > div,
        .qtn-app .qsx-sl table { width: 100% !important; }
        .qtn-app .qsx-sl input[id*="txtsearch"] { width: 100% !important; box-sizing: border-box; }
        /* Control + buttons / percent + value on one line. */
        .qtn-app .qsx-pair { display: flex; align-items: center; gap: 6px; flex-wrap: nowrap; }
        .qtn-app .qsx-pair > select,
        .qtn-app .qsx-pair > input[type="text"] { flex: 1 1 auto; min-width: 0; width: auto !important; }
        .qtn-app .qsx-pair > input.btn { flex: 0 0 auto; width: auto !important; min-width: 28px; padding: 0 8px; }
        .qtn-app .qsx-pct { flex: 0 0 auto; white-space: nowrap; color: #475569; }
        .qtn-app .qsx-pct input { width: 64px !important; }
        /* Date box: text box + calendar button on one line. */
        .qtn-app .qsx-igrp { display: flex; align-items: center; gap: 6px; flex-wrap: nowrap; }
        .qtn-app .qsx-igrp > input[type="text"] { flex: 1 1 auto; width: auto !important; min-width: 0; }
        /* divdt is shown/hidden from VB (display table-cell / none); only fix its position. */
        .qtn-app .qsx-igrp > div[id$="divdt"] { flex: 0 0 auto; position: static !important; }
        .qtn-app .qsx-igrp button.btn { height: 28px; min-width: 38px; padding: 0 10px; }
        /* Packing / Raw Material Cost panels (shown/hidden from PreCosting.js): card fills the width. */
        .qtn-app .precosting_popup { width: 100%; }
        .qtn-app .precosting_popup > .qs-card { width: 100%; box-sizing: border-box; }
        .qtn-app .precosting_popup table.bor_table[width="600"] {
            width: 100% !important;
            background: transparent !important; border: none !important; box-shadow: none !important;
        }
        .qtn-app .qsx-gridscroll { overflow-x: auto; max-width: 100%; }
        .qtn-app .qsx-gridscroll table[id$="MetrialCost"] { width: 100% !important; }
        /* Flat blue grid headers (no legacy gradient), same as Invoice. */
        .qtn-app .grd_head,
        .qtn-app td.grd_head,
        .qtn-app th.grd_head { background: #2563eb !important; background-image: none !important; }
    </style>
    <br />
    <div>
        <asp:ScriptManager ID="ScriptManager1" EnablePartialRendering="true" runat="server">
            <Services>
                <asp:ServiceReference Path="../WebService/PreCostingService.asmx"></asp:ServiceReference>
                <asp:ServiceReference Path="../WebService/SearchList.asmx"></asp:ServiceReference>
            </Services>
            <Scripts>
                <asp:ScriptReference Path="../js/UsrCtrl.js"></asp:ScriptReference>
                <asp:ScriptReference Path="../js/PreCosting.js?v=2.2"></asp:ScriptReference>
                <asp:ScriptReference Path="../js/ideavalidation.js"></asp:ScriptReference>
                <asp:ScriptReference Path="../js/UOMConversion.js"></asp:ScriptReference>
            </Scripts>
        </asp:ScriptManager>
        <asp:UpdatePanel ID="UpdatePanelSecond" runat="server" UpdateMode="Conditional" ChildrenAsTriggers="false">
            <ContentTemplate>
                <div id="qsxFitRoot"><div class="qsx-page qtn-app">
                <%-- Blue page-header card (matches the Invoice redesign) --%>
                <div class="qsx-header">
                    <div class="qsx-header__left">
                        <div class="qsx-header__icon">&#128176;</div>
                        <div>
                            <div class="qs-title">Pre Costing</div>
                            <div class="qs-subtitle">Design / Master Entry</div>
                        </div>
                    </div>
                    <div class="qsx-header__right">
                        <%-- Action bar relocated from the old bottom bar (same parent: UpdatePanelSecond). --%>
                        <div class="qsx-header__actions">
                            <asp:UpdatePanel ID="UpdatePanelCtrl" runat="server" UpdateMode="Conditional">
                                <ContentTemplate>
                                    <usrctrl:AMDVC ID="AMDVC" runat="server"></usrctrl:AMDVC>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </div>
                    </div>
                </div>
                <table class="bor_table" cellspacing="0" cellpadding="0" width="853" align="center" border="0">
                    <tbody>
                        <tr style="display: none;">
                            <td class="head">Pre Costing</td>
                        </tr>
                        <tr>
                            <td height="20">
                                <asp:UpdatePanel ID="pnlhid" runat="server" UpdateMode="conditional">
                                    <ContentTemplate>
                                        <input id="hidid" type="hidden" runat="server" />
                                        <input id="hidDate" type="hidden" runat="server" />
                                        <input id="hidyear" type="hidden" runat="server" />
                                        <asp:HiddenField ID="hidqtyoverridable" runat="server"></asp:HiddenField>
                                        <asp:HiddenField ID="hidApproval" runat="server"></asp:HiddenField>
                                        <asp:HiddenField ID="hidGridFormat" runat="server"></asp:HiddenField>
                                        <asp:HiddenField ID="hidGridFill" runat="server"></asp:HiddenField>
                                        <asp:HiddenField ID="hidSessclr" runat="server"></asp:HiddenField>
                                        <asp:HiddenField ID="hidreateoverride" runat="Server"></asp:HiddenField>
                                        <asp:HiddenField ID="hidPLDRChange" runat="server"></asp:HiddenField>
                                        <asp:HiddenField ID="hidDesignChange" runat="server"></asp:HiddenField>
                                        <asp:HiddenField ID="hidBaseItemClear" runat="server"></asp:HiddenField>
                                        <asp:HiddenField ID="hidDesignID" runat="Server"></asp:HiddenField>
                                        <asp:HiddenField ID="hidDesignDate" runat="Server"></asp:HiddenField>
                                        <asp:HiddenField ID="hidNo" runat="Server"></asp:HiddenField>
                                        <asp:HiddenField ID="hidClose" runat="Server"></asp:HiddenField>
                                        <asp:HiddenField ID="hidRawMaterialOpen" runat="Server"></asp:HiddenField>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <div class="qs-card qs-gap qsx-headcard qsx-headcard--top">
                                    <div class="qs-section-hd"><div class="qs-section-hd__dot"></div>Header Details</div>
                                    <div class="qs-card__body">
                                    <%-- Left column = old left block (TabIndex 1-5), right column = old right
                                         block / pnlRMCost (TabIndex 6-12). TabIndex values are the original ones. --%>
                                    <div class="qsx-head-grid">
                                        <!--Left-->
                                        <div class="qsx-col">
                                            <div class="qs-form-row">
                                                <div class="qs-form-row__label"><span class="qs-label">Part Number</span></div>
                                                <div class="qs-form-row__ctrl">
                                                    <asp:UpdatePanel ID="pnlPartNumber" runat="server" UpdateMode="conditional">
                                                        <ContentTemplate>
                                                            <div class="qsx-sl">
                                                                <usrctrl:SearchList ID="usrctrlPartNumber" TabIndex="1" runat="server" UsrCtrlWidth="263" ListHeight="170" DelayTime="250" ValidateJsFn="fnClearBasePartNumber()" ItemSelectedJsFn="fnSelectBaseItem()" WebServiceName="SearchList" WebFunctionName="GetFinishSemiFinishedItems" UsrCtrlListWidth="268" MaxLength="50"></usrctrl:SearchList>
                                                            </div>
                                                            <asp:HiddenField ID="hidBaseItemID" runat="Server"></asp:HiddenField>
                                                            <asp:HiddenField ID="hidBaseItemCode" runat="Server"></asp:HiddenField>
                                                            <asp:HiddenField ID="hidBaseItemUOMID" runat="Server"></asp:HiddenField>
                                                            <asp:HiddenField ID="hidBaseItemUOMName" runat="Server"></asp:HiddenField>
                                                            <asp:HiddenField ID="hidBaseItemUOMScale" runat="Server"></asp:HiddenField>
                                                            <asp:HiddenField ID="hidLoadDesignNos" runat="Server" OnValueChanged="hidLoadDesignNos_ValueChanged"></asp:HiddenField>
                                                        </ContentTemplate>
                                                    </asp:UpdatePanel>
                                                </div>
                                            </div>
                                            <div class="qs-form-row">
                                                <div class="qs-form-row__label"><span class="qs-label">Item</span></div>
                                                <div class="qs-form-row__ctrl">
                                                    <asp:TextBox ID="txtItem" TabIndex="2" runat="Server" Width="263" CssClass="txtbox" Enabled="false"></asp:TextBox>
                                                </div>
                                            </div>
                                            <div class="qs-form-row">
                                                <div class="qs-form-row__label"><span class="qs-label">Design No</span></div>
                                                <div class="qs-form-row__ctrl">
                                                    <asp:UpdatePanel ID="pnlDesign" runat="server" UpdateMode="conditional">
                                                        <ContentTemplate>
                                                            <div class="qsx-pair">
                                                                <asp:DropDownList ID="cboDesignNo" TabIndex="3" runat="Server" Width="105" CssClass="txtbox" onchange="fnDesignno();">
                                                                    <asp:ListItem Text="Select" Value="-1"></asp:ListItem>
                                                                </asp:DropDownList>
                                                                <%--<asp:Panel ID="pnlTxtDesignNos" runat="Server">
<asp:TextBox ID="txtDesignNo" Enabled="False" cssclass="txtbox" runat="Server" Width="101" TabIndex="3"></asp:TextBox>
</asp:Panel>--%>
                                                                <asp:Button ID="btnGoProductDesign" runat="Server" CssClass="btn" Text="I" Width="15" OnClientClick="return fnGoProductDesign();"></asp:Button>
                                                                <asp:Button ID="btnPDRefresh" runat="Server" CssClass="btn" Text="Refresh" Width="50" OnClientClick="return fnRefreshProductDesign();"></asp:Button>
                                                                <asp:Button ID="btnShowAllDesigns" runat="Server" CssClass="btn" Text="Show InActive" Width="90" OnClientClick="return fnShowAllDesign();"></asp:Button>
                                                            </div>
                                                        </ContentTemplate>
                                                    </asp:UpdatePanel>
                                                </div>
                                            </div>
                                            <div class="qs-form-row">
                                                <div class="qs-form-row__label"><span class="qs-label">Target Qty</span></div>
                                                <div class="qs-form-row__ctrl">
                                                    <asp:UpdatePanel ID="pnlTargetQty" runat="server" UpdateMode="conditional">
                                                        <ContentTemplate>
                                                            <asp:TextBox ID="txtTargetQty" TabIndex="4" runat="Server" Enabled="false" CssClass="txtbox" Width="100"></asp:TextBox>
                                                            <asp:HiddenField ID="hidTransTargetQty" runat="Server"></asp:HiddenField>
                                                        </ContentTemplate>
                                                    </asp:UpdatePanel>
                                                </div>
                                            </div>
                                            <div class="qs-form-row">
                                                <div class="qs-form-row__label"><span class="qs-label">Design UOM</span></div>
                                                <div class="qs-form-row__ctrl">
                                                    <asp:UpdatePanel ID="pnlDesignUOM" runat="server" UpdateMode="conditional">
                                                        <ContentTemplate>
                                                            <asp:TextBox ID="txtDesignUOM" TabIndex="5" runat="server" MaxLength="50" Enabled="false" BorderWidth="1px" CssClass="txtbox_disable"></asp:TextBox>
                                                            <asp:HiddenField ID="hidDesignUOMID" runat="Server"></asp:HiddenField>
                                                        </ContentTemplate>
                                                    </asp:UpdatePanel>
                                                </div>
                                            </div>
                                            <div class="qs-form-row">
                                                <div class="qs-form-row__label"><span class="qs-label">Date</span></div>
                                                <div class="qs-form-row__ctrl">
                                                    <div class="qsx-igrp">
                                                        <asp:TextBox ID="txtDate" TabIndex="5" runat="server" CssClass="txtbox_disable" BorderWidth="1px" Enabled="false" MaxLength="50"></asp:TextBox>
                                                        <div style="display: inline-block;" id="divdt" runat="server">
                                                            <button id="btnDate" class="btn" tabindex="3" type="reset" causesvalidation="false" title="Pick date">&#128197;</button></div>
                                                    </div>
                                                </div>
                                            </div>
                                        </div>
                                        <!--End Left-->
                                        <!--Right-->
                                        <div class="qsx-col">
                                            <asp:UpdatePanel ID="pnlRMCost" runat="server" UpdateMode="conditional">
                                                <ContentTemplate>
                                                    <div class="qs-form-row">
                                                        <div class="qs-form-row__label"><span class="qs-label">Raw Material Cost</span></div>
                                                        <div class="qs-form-row__ctrl">
                                                            <div class="qsx-pair">
                                                                <asp:TextBox ID="txtRawMaterialCost" TabIndex="6" runat="Server" Width="177" Enabled="false" CssClass="txtbox"></asp:TextBox>
                                                                <asp:Button ID="btnOpenRawMaterialCost" runat="Server" CssClass="btn" Text="I" Width="10" OnClientClick="return fnRMCOpenClose(1);"></asp:Button>
                                                            </div>
                                                        </div>
                                                    </div>
                                                    <div class="qs-form-row">
                                                        <div class="qs-form-row__label"><span class="qs-label">Process Loss</span></div>
                                                        <div class="qs-form-row__ctrl">
                                                            <div class="qsx-pair">
                                                                <span class="lbl_dis qsx-pct">
                                                                    <asp:TextBox onblur="fnChangeText(1)" onkeypress="return PrecessKeyDecimal(this,event)" ID="txtProcessLossPercent" TabIndex="8" runat="Server" Width="50" CssClass="txtbox"></asp:TextBox>
                                                                    %</span>
                                                                <asp:TextBox ID="txtPLPercentValue" TabIndex="9" runat="Server" Width="100" Enabled="False" CssClass="txtbox"></asp:TextBox>
                                                            </div>
                                                        </div>
                                                    </div>
                                                    <div class="qs-form-row">
                                                        <div class="qs-form-row__label"><span class="qs-label">Direct Expenses</span></div>
                                                        <div class="qs-form-row__ctrl">
                                                            <div class="qsx-pair">
                                                                <span class="hiddencol">
                                                                    <asp:TextBox onblur="fnChangeText(2)" onkeypress="return PrecessKeyDecimal(this,event)" ID="txtDirectExpenses" MaxLength="11" TabIndex="10" runat="Server" Width="50" CssClass="txtbox"></asp:TextBox></span>
                                                                <asp:TextBox ID="txtDirectExpensesValue" TabIndex="11" runat="Server" Width="177" CssClass="txtbox"></asp:TextBox>
                                                                <asp:HiddenField ID="hidDirectExpenses" runat="Server"></asp:HiddenField>
                                                                <asp:HiddenField ID="hidExciseDuty" runat="Server"></asp:HiddenField>
                                                                <asp:HiddenField ID="hidEdCess" runat="Server"></asp:HiddenField>
                                                                <asp:HiddenField ID="hidHSecCess" runat="Server"></asp:HiddenField>
                                                            </div>
                                                        </div>
                                                    </div>
                                                    <div class="qs-form-row">
                                                        <div class="qs-form-row__label"><span class="qs-label">Consumable Cost</span></div>
                                                        <div class="qs-form-row__ctrl">
                                                            <asp:TextBox ID="txtConsumableCost" onkeypress="return PrecessKeyDecimal(this,event)" onblur="fnChangeText(0)" MaxLength="11" runat="server" Width="177" CssClass="txtbox"></asp:TextBox>
                                                        </div>
                                                    </div>
                                                    <div class="qs-form-row">
                                                        <div class="qs-form-row__label"><span class="qs-label">Other Expenses</span></div>
                                                        <div class="qs-form-row__ctrl">
                                                            <asp:TextBox ID="txtOtherExpenses" onkeypress="return PrecessKeyDecimal(this,event)" onblur="fnChangeText(0)" runat="server" Width="177" MaxLength="11" CssClass="txtbox"></asp:TextBox>
                                                        </div>
                                                    </div>
                                                    <div class="hiddencol">
                                                        <div class="hiddencol">Product Cost</div>
                                                        <div class="hiddencol">
                                                            <asp:TextBox ID="txtGrandTotal" TabIndex="12" runat="Server" Width="177" Enabled="false" CssClass="txtbox"></asp:TextBox>
                                                        </div>
                                                    </div>
                                                    <div class="qs-form-row">
                                                        <div class="qs-form-row__label"><span class="qs-label">Packing Cost</span></div>
                                                        <div class="qs-form-row__ctrl">
                                                            <asp:TextBox ID="txtPackingCost" onkeypress="return PrecessKeyDecimal(this,event)" onblur="fnChangeText(0)" runat="server" Width="177" MaxLength="11" CssClass="txtbox"></asp:TextBox>
                                                        </div>
                                                    </div>
                                                    <div class="qs-form-row">
                                                        <div class="qs-form-row__label"><span class="qs-label">InDirect Expenses</span></div>
                                                        <div class="qs-form-row__ctrl">
                                                            <div class="qsx-pair">
                                                                <span class="lbl_dis qsx-pct">
                                                                    <asp:TextBox onblur="fnChangeText(0)" onkeypress="return PrecessKeyDecimal(this,event)" ID="txtInDirectExpenses" TabIndex="10" runat="Server" Width="50" MaxLength="11" CssClass="txtbox"></asp:TextBox>
                                                                    %</span>
                                                                <asp:TextBox ID="txtInDEAmount" TabIndex="11" runat="Server" Width="100" CssClass="txtbox" MaxLength="11" Enabled="False"></asp:TextBox>
                                                                <asp:HiddenField ID="hidIndirectExpenses" runat="Server"></asp:HiddenField>
                                                                <asp:HiddenField ID="hidInDirExpensesChange" runat="Server"></asp:HiddenField>
                                                            </div>
                                                        </div>
                                                    </div>
                                                    <div class="qs-form-row">
                                                        <div class="qs-form-row__label"><span class="qs-label">Nett Cost</span></div>
                                                        <div class="qs-form-row__ctrl">
                                                            <asp:TextBox ID="txtNettCost" runat="server" Width="177" CssClass="txtbox" MaxLength="11" Enabled="False"></asp:TextBox>
                                                        </div>
                                                    </div>
                                                    <div class="qs-form-row">
                                                        <div class="qs-form-row__label"><span class="qs-label">List Price</span></div>
                                                        <div class="qs-form-row__ctrl">
                                                            <asp:TextBox ID="txtListPrice" runat="server" Width="177" CssClass="txtbox" MaxLength="11" Enabled="False"></asp:TextBox>
                                                        </div>
                                                    </div>
                                                    <div class="qs-form-row">
                                                        <div class="qs-form-row__label"><span class="qs-label">Margin</span></div>
                                                        <div class="qs-form-row__ctrl">
                                                            <div class="qsx-pair">
                                                                <span class="lbl_dis qsx-pct">
                                                                    <asp:TextBox ID="txtMargin" TabIndex="10" runat="Server" Width="50" CssClass="txtbox" MaxLength="11" Enabled="False"></asp:TextBox>
                                                                    %</span>
                                                                <asp:TextBox ID="txtMarginValue" TabIndex="11" runat="Server" Width="100" CssClass="txtbox" MaxLength="11" Enabled="False"></asp:TextBox>
                                                            </div>
                                                        </div>
                                                    </div>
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
                            <td align="center">
                                <asp:UpdatePanel ID="pnlGrid" runat="server" UpdateMode="conditional">
                                    <ContentTemplate>
                                        <asp:GridView ID="gvwPreCosting" CssClass="hiddencol" AutoGenerateColumns="False" Width="500" runat="Server" TabIndex="14">
                                            <HeaderStyle CssClass="grd_head" />
                                            <RowStyle CssClass="grd_content" />
                                            <AlternatingRowStyle CssClass="grd_altcolrs" />
                                            <FooterStyle CssClass="grd_head" />
                                        </asp:GridView>
                                        <asp:Button ID="btnOpenPackingCost" OnClientClick="return fnPMCOpenClose(1);" CssClass="hiddencol" runat="Server" Text="I" Width="10" />
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:UpdatePanel ID="pnlPMC" runat="server" UpdateMode="conditional">
                                    <ContentTemplate>
                                        <asp:Panel runat="server" ID="pnlPackingMetrialCost" CssClass="precosting_popup">
                                            <div class="qs-card qs-gap">
                                                <div class="qs-section-hd"><div class="qs-section-hd__dot"></div>Packing Material Cost</div>
                                                <div class="qs-card__body">
                                            <table border="0" cellpadding="0" cellspacing="0" width="600" class="bor_table">
                                                <tr style="display: none;">
                                                    <td class="head">Packing Material Cost</td>
                                                </tr>
                                                <tr>
                                                    <td align="center">
                                                        <div class="qsx-gridscroll">
                                                        <asp:GridView ID="gvwPackingMetrialCost" AutoGenerateColumns="False" Width="550" runat="Server">
                                                            <HeaderStyle CssClass="grd_head" />
                                                            <RowStyle CssClass="grd_content" />
                                                            <AlternatingRowStyle CssClass="grd_altcolrs" />
                                                            <FooterStyle CssClass="grd_head" />
                                                            <Columns>
                                                                <asp:BoundField DataField="BaseItemPartNumber" HeaderText="Packing Part Number">
                                                                    <ItemStyle HorizontalAlign="left"></ItemStyle>
                                                                </asp:BoundField>
                                                                <asp:BoundField DataField="BaseItemName" HeaderText="Packing Item Name">
                                                                    <ItemStyle HorizontalAlign="left"></ItemStyle>
                                                                </asp:BoundField>
                                                                <asp:BoundField DataField="PartNumber" HeaderText="Part Number">
                                                                    <ItemStyle HorizontalAlign="left"></ItemStyle>
                                                                </asp:BoundField>
                                                                <asp:BoundField DataField="ItemName" HeaderText="Item">
                                                                    <ItemStyle HorizontalAlign="left"></ItemStyle>
                                                                </asp:BoundField>
                                                                <asp:BoundField DataField="Quantity" HeaderText="Quantity">
                                                                    <ItemStyle HorizontalAlign="right"></ItemStyle>
                                                                </asp:BoundField>
                                                                <asp:BoundField DataField="Rate" HeaderText="Rate">
                                                                    <ItemStyle HorizontalAlign="right"></ItemStyle>
                                                                </asp:BoundField>
                                                                <asp:BoundField DataField="PackingCost" HeaderText="Packing Cost">
                                                                    <ItemStyle HorizontalAlign="right"></ItemStyle>
                                                                </asp:BoundField>
                                                                <asp:BoundField DataField="SourceTypeName" HeaderText="Source Type">
                                                                    <ItemStyle HorizontalAlign="left"></ItemStyle>
                                                                </asp:BoundField>
                                                                <asp:BoundField DataField="SourceNo" HeaderText="Source No">
                                                                    <ItemStyle HorizontalAlign="left"></ItemStyle>
                                                                </asp:BoundField>
                                                                <asp:BoundField DataField="SourceDate" HeaderText="Source Date">
                                                                    <ItemStyle HorizontalAlign="left"></ItemStyle>
                                                                </asp:BoundField>
                                                            </Columns>
                                                        </asp:GridView>
                                                        </div>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td height="15"></td>
                                                </tr>
                                                <tr>
                                                    <td align="center">
                                                        <asp:Button ID="btnPMCClose" CssClass="btn" OnClientClick="return fnPMCOpenClose(2);" runat="Server" Text="Close" /></td>
                                                </tr>
                                            </table>
                                                </div><%-- /qs-card__body --%>
                                            </div><%-- /qs-card Packing Material Cost --%>
                                        </asp:Panel>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:UpdatePanel ID="pnlRMC" runat="server" UpdateMode="conditional">
                                    <ContentTemplate>
                                        <asp:Panel runat="server" ID="pnlRawMetrialCost" CssClass="precosting_popup">
                                            <div class="qs-card qs-gap">
                                                <div class="qs-section-hd"><div class="qs-section-hd__dot"></div>Raw Material Cost</div>
                                                <div class="qs-card__body">
                                            <table border="0" cellpadding="0" cellspacing="0" width="600" align="center" class="bor_table">
                                                <tr style="display: none;">
                                                    <td class="head">Raw Material Cost</td>
                                                </tr>
                                                <tr>
                                                    <td align="center">
                                                        <div class="qsx-gridscroll">
                                                        <asp:GridView ID="gvwRawMetrialCost" AutoGenerateColumns="False" Width="550" runat="Server">
                                                            <HeaderStyle CssClass="grd_head" />
                                                            <RowStyle CssClass="grd_content" />
                                                            <AlternatingRowStyle CssClass="grd_altcolrs" />
                                                            <FooterStyle CssClass="grd_head" />
                                                            <Columns>
                                                                <asp:BoundField DataField="ID" HeaderText="ID">
                                                                    <HeaderStyle CssClass="hiddencol"></HeaderStyle>
                                                                    <ItemStyle HorizontalAlign="left" Width="100" CssClass="hiddencol"></ItemStyle>
                                                                    <FooterStyle CssClass="hiddencol"></FooterStyle>
                                                                </asp:BoundField>
                                                                <asp:BoundField DataField="PartNumber" HeaderText="Part Number">
                                                                    <ItemStyle HorizontalAlign="left" Width="100"></ItemStyle>
                                                                </asp:BoundField>
                                                                <asp:BoundField DataField="ItemName" HeaderText="Item">
                                                                    <ItemStyle HorizontalAlign="left" Width="140"></ItemStyle>
                                                                </asp:BoundField>
                                                                <asp:BoundField DataField="SPGravity" HeaderText="SP.Gravity">
                                                                    <ItemStyle HorizontalAlign="right" Width="50"></ItemStyle>
                                                                </asp:BoundField>
                                                                <asp:BoundField DataField="Trans_Quantity" HeaderText="Quantity">
                                                                    <ItemStyle HorizontalAlign="right" Width="50"></ItemStyle>
                                                                </asp:BoundField>
                                                                <asp:TemplateField HeaderText="Rate">
                                                                    <ItemTemplate>
                                                                        <asp:TextBox ID="txtRate" runat="server" CssClass="txtbox" Width="75" onblur="fnOnBlur(this)" onkeypress="return PrecessKeyDecimal(this,event)" Text='<%# Eval("Trans_Rate") %>'>
    TabIndex="0" MaxLength="9"></asp:TextBox>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                                <asp:BoundField DataField="Trans_Rate" HeaderText="Rate">
                                                                    <ItemStyle HorizontalAlign="right" Width="50"></ItemStyle>
                                                                </asp:BoundField>
                                                                <asp:BoundField DataField="RawMaterialCost" HeaderText="Raw Material Cost">
                                                                    <ItemStyle HorizontalAlign="right" Width="110"></ItemStyle>
                                                                </asp:BoundField>
                                                                <asp:BoundField DataField="SourceTypeName" HeaderText="Source Type">
                                                                    <ItemStyle HorizontalAlign="left"></ItemStyle>
                                                                </asp:BoundField>
                                                                <asp:BoundField DataField="SourceNo" HeaderText="Source No">
                                                                    <ItemStyle HorizontalAlign="left"></ItemStyle>
                                                                </asp:BoundField>
                                                                <asp:BoundField DataField="SourceDate" HeaderText="Source Date">
                                                                    <ItemStyle HorizontalAlign="left"></ItemStyle>
                                                                </asp:BoundField>
                                                            </Columns>
                                                        </asp:GridView>
                                                        </div>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td height="15"></td>
                                                </tr>
                                                <tr>
                                                    <td align="center">
                                                        <asp:Button ID="btnRMCClose" CssClass="btn" OnClientClick="return fnRMCOpenClose(2);" runat="Server" Text="Close" /></td>
                                                </tr>
                                            </table>
                                                </div><%-- /qs-card__body --%>
                                            </div><%-- /qs-card Raw Material Cost --%>
                                        </asp:Panel>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <%-- Approval strip: hidden (hiddencol) in the old page too; kept as-is. --%>
                                <table border="0" cellpadding="0" cellspacing="0" width="290" align="center" class="hiddencol" style="background-color: #D3E8FF">
                                    <tr>
                                        <td height="7" colspan="5"></td>
                                    </tr>
                                    <tr>
                                        <td width="10"></td>
                                        <td>
                                            <asp:UpdatePanel ID="uplApproved" runat="server" UpdateMode="Conditional">
                                                <ContentTemplate>
                                                    <asp:CheckBox ID="chkIsApproved" TabIndex="24" onclick="ApprovalChecked();" runat="server" CssClass="lblchkbox" Text="Is Approved?"></asp:CheckBox>
                                                </ContentTemplate>
                                            </asp:UpdatePanel>
                                        </td>
                                        <td class="lbl">Date</td>
                                        <td>
                                            <asp:UpdatePanel ID="uplApprovaldate" runat="server" UpdateMode="Conditional">
                                                <ContentTemplate>
                                                    <asp:TextBox ID="txtApprovaldate" TabIndex="25" runat="server" CssClass="txtbox_disable" Enabled="false" MaxLength="50"></asp:TextBox>&nbsp;
                                                    <div style="display: inline-block;" id="divAppDate" runat="server">
                                                        <button id="btnAppDate" disabled="disabled" class="btn" tabindex="26" type="reset" causesvalidation="false" title="Pick date">&#128197;</button>
                                                    </div>
                                                </ContentTemplate>
                                            </asp:UpdatePanel>
                                        </td>
                                        <td width="10"></td>
                                    </tr>
                                    <tr>
                                        <td height="7" colspan="5"></td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                    </tbody>
                </table>
                <usrctrl:Color ID="GridColor" runat="server"></usrctrl:Color>
                </div></div><%-- /qsx-page /qsxFitRoot --%>
            </ContentTemplate>
        </asp:UpdatePanel>
        <br />
    </div>
</asp:Content>
