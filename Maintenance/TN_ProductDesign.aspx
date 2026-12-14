<%@ Page Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false" CodeFile="TN_ProductDesign.aspx.vb" Inherits="Maintenance_TN_ProcductDesign" Title="Approved Master Formulation" %>

<%@ Register TagPrefix="usrctrl" TagName="Color" Src="~/Usr_Ctrl/FocusColoring.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="GRID" Src="~/Usr_Ctrl/IdeaGrid_Master.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="GrdStage" Src="~/Usr_Ctrl/IdeaGrid_Manufacture.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="AMDVC" Src="~/Usr_Ctrl/usrctrl_GENAMDVC_RightsVer2.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="SearchList" Src="~/Usr_Ctrl/UsrCtrl_SearchListVer2.ascx" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script language='javascript' src="../js/calendar.js" type="text/javascript"></script>
    <script language='javascript' src="../js/calendar-en.js" type="text/javascript"></script>
    <script language='javascript' src="../js/calendar-setup.js" type="text/javascript"></script>

    <!-- Redesign (matches Invoice / Production Entry). Global look comes from
         css/psi-redesign.css (injected by the master for pages listed in App_Code/PSIRedesign.vb);
         this page-scoped sheet adds the card layout. Markup-only change: every server control ID,
         UpdatePanel, TabIndex and JS hook is the same as before
         (backup: TN_ProductDesign.aspx.bak_predesign_20261204). -->
    <link rel="stylesheet" href="../css/quotation-page.css?v=1" />
    <style type="text/css">
        /* Legacy 800 frame stretches to full width; drop the bor_table chrome so only the cards show. */
        .qtn-app table.bor_table[width="800"] {
            table-layout: fixed; width: 100% !important;
            background: transparent !important; border: none !important; box-shadow: none !important;
            -webkit-backdrop-filter: none !important; backdrop-filter: none !important;
        }
        /* The grids scroll inside their own card, never the page. */
        .qtn-app table.qsx-gridwrap { table-layout: fixed; width: 100% !important; }
        .qtn-app table.qsx-gridwrap > tbody > tr > td { max-width: 100%; }
        #qsxLineBody { overflow-x: auto; overflow-y: hidden; max-width: 100%; width: 100%; }
        .qtn-app .qsx-gridcard { overflow-x: auto; max-width: 100%; }
        .qtn-app .qsx-gridgap { height: 14px; }
        /* The cards are separate layers (backdrop-filter): lift the header card above the grid card
           (z 30) so the Part Number search list is not painted under the grid. */
        .qtn-app .qsx-headcard--top { position: relative; z-index: 40; }
        .qtn-app .qsx-headcard--foot { position: relative; z-index: 20; }
        /* Header / footer cards: equal-height rows so left/right line up; every field fills its column. */
        .qtn-app .qsx-headcard .qs-form-row { min-height: 44px; align-items: center; }
        .qtn-app .qsx-headcard .qsx-col,
        .qtn-app .qsx-headcard .qs-form-row__ctrl { min-width: 0; }
        .qtn-app .qsx-headcard .qs-form-row__ctrl input,
        .qtn-app .qsx-headcard .qs-form-row__ctrl select,
        .qtn-app .qsx-headcard .qs-form-row__ctrl textarea { max-width: 100%; box-sizing: border-box; }
        .qtn-app .qsx-headcard .qs-form-row__ctrl > input[type="text"],
        .qtn-app .qsx-headcard .qs-form-row__ctrl > textarea { width: 100% !important; }
        /* Search list (Part Number) fills its column. */
        .qtn-app .qsx-sl > div,
        .qtn-app .qsx-sl table { width: 100% !important; }
        .qtn-app .qsx-sl input[id*="txtsearch"] { width: 100% !important; box-sizing: border-box; }
        /* Date boxes: text box + calendar button on one line. */
        .qtn-app .qsx-igrp { display: flex; align-items: center; gap: 6px; flex-wrap: nowrap; }
        .qtn-app .qsx-igrp > input[type="text"] { flex: 1 1 auto; width: auto !important; min-width: 0; }
        .qtn-app .qsx-igrp > div[id$="divdt"],
        .qtn-app .qsx-igrp > div[id$="divAppDate"] { flex: 0 0 auto; position: static !important; }
        .qtn-app .qsx-igrp button.btn { height: 28px; min-width: 38px; padding: 0 10px; }
        /* Two controls on one row (Design No + IsActive, Target Qty + UOM, Process Loss + hidden SP. Gravity). */
        .qtn-app .qsx-pair { display: flex; align-items: center; gap: 10px; flex-wrap: nowrap; }
        .qtn-app .qsx-pair > input[type="text"] { flex: 1 1 auto; width: auto !important; min-width: 0; }
        .qtn-app .qsx-pair > div { flex: 1 1 0; min-width: 0; }
        .qtn-app .qsx-pair > div[id$="upIsActive"],
        .qtn-app .qsx-pair > div[id$="pnlSPGravity"] { flex: 0 0 auto; }
        .qtn-app .qsx-pair > div input[type="text"],
        .qtn-app .qsx-pair > div select { width: 100% !important; }
        .qtn-app .qsx-pair > div input.hiddencol { width: auto !important; }
        .qtn-app .qsx-pair .qsx-pairlbl { flex: 0 0 auto; white-space: nowrap; }
        /* Is Approved? check box: label beside the box. */
        .qtn-app .qsx-headcard div[id$="uplApproved"] label { margin-left: 6px; }
        /* Grid column headers (same fix as Production Issue): each header cell holds caption + <hr> +
           entry box. Pin every cell to the top so captions, lines and entry boxes form straight rows. */
        .qtn-app #qsxLineBody table[id*="GV_IdeaGrid"] tr:first-child > th {
            vertical-align: top !important; padding-top: 6px !important; height: auto !important;
        }
        .qtn-app #qsxLineBody table[id*="GV_IdeaGrid"] tr:first-child > th > span.lable {
            display: block; height: 16px; line-height: 16px; white-space: nowrap;
        }
        .qtn-app #qsxLineBody table[id*="GV_IdeaGrid"] tr:first-child > th > br { display: none; }
        .qtn-app #qsxLineBody table[id*="GV_IdeaGrid"] tr:first-child > th > hr {
            margin: 4px 0 6px !important; border: 0; border-top: 1px solid rgba(255,255,255,.55); height: 0;
        }
        .qtn-app #qsxLineBody table[id*="GV_IdeaGrid"] tr:first-child > th table { margin: 0 !important; }
        .qtn-app #qsxLineBody table[id*="GV_IdeaGrid"] tr:first-child > th table td { padding: 0 !important; vertical-align: top !important; }
        /* Flat blue grid headers (no legacy gradient), same as Invoice. */
        .qtn-app .grd_head,
        .qtn-app td.grd_head,
        .qtn-app th.grd_head { background: #2563eb !important; background-image: none !important; }
    </style>
    <br />
    <div>
        <asp:ScriptManager ID="ScriptManager1" EnablePartialRendering="true" runat="server">
            <Services>
                <asp:ServiceReference Path="../WebService/ProductDesignService.asmx"></asp:ServiceReference>
                <asp:ServiceReference Path="../WebService/SearchList.asmx"></asp:ServiceReference>
            </Services>
            <Scripts>
                <asp:ScriptReference Path="../js/UsrCtrl.js"></asp:ScriptReference>
                <asp:ScriptReference Path="../js/ProductDesign.js?v=2.3"></asp:ScriptReference>
                <asp:ScriptReference Path="../js/UOMConversion.js"></asp:ScriptReference>
            </Scripts>
        </asp:ScriptManager>
        <asp:UpdatePanel ID="UpdatePanelSecond" runat="server" UpdateMode="Conditional" ChildrenAsTriggers="false">
            <ContentTemplate>
                <div id="qsxFitRoot"><div class="qsx-page qtn-app">
                <%-- Blue page-header card (matches the Invoice redesign) --%>
                <div class="qsx-header">
                    <div class="qsx-header__left">
                        <div class="qsx-header__icon">&#129514;</div>
                        <div>
                            <div class="qs-title">Master Formulation</div>
                            <div class="qs-subtitle">Design / Master Entry</div>
                        </div>
                    </div>
                    <div class="qsx-header__right">
                        <%-- Action bar relocated from the old bottom bar (same UpdatePanel, same parent). --%>
                        <div class="qsx-header__actions">
                            <asp:UpdatePanel ID="UpdatePanelCtrl" runat="server" UpdateMode="Conditional">
                                <ContentTemplate>
                                    <usrctrl:AMDVC ID="AMDVC" runat="server"></usrctrl:AMDVC>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </div>
                    </div>
                </div>
                <table border="0" cellpadding="0" cellspacing="0" width="800" align="center" class="bor_table">
                    <tr style="display:none;">
                        <td class="head">Master Formulation</td>
                    </tr>
                    <tr>
                        <td height="20">
                            <asp:UpdatePanel ID="pnlhid" runat="server" UpdateMode="conditional">
                                <ContentTemplate>
                                    <input id="hidid" type="hidden" runat="server" />
                                    <input id="hiddate" type="hidden" runat="server" />
                                    <input id="hidyear" type="hidden" runat="server" />
                                    <asp:HiddenField ID="hidqtyoverridable" runat="server"></asp:HiddenField>
                                    <asp:HiddenField ID="hidApproval" runat="server"></asp:HiddenField>
                                    <asp:HiddenField ID="hidGridFormat" runat="server"></asp:HiddenField>
                                    <asp:HiddenField ID="hidGridFormatStage" runat="server"></asp:HiddenField>
                                    <asp:HiddenField ID="hidGridFill" runat="server"></asp:HiddenField>
                                    <asp:HiddenField ID="hidSessclr" runat="server"></asp:HiddenField>
                                    <asp:HiddenField ID="hidreateoverride" runat="Server"></asp:HiddenField>
                                    <asp:HiddenField ID="hidBaseItemClear" runat="server"></asp:HiddenField>
                                    <asp:HiddenField ID="hidFillUOMs" runat="server"></asp:HiddenField>
                                    <asp:HiddenField ID="hidExistAppDesignNo" runat="server"></asp:HiddenField>
                                    <asp:HiddenField ID="hidIsExistAppDesign" Value="0" runat="server"></asp:HiddenField>
                                    <asp:HiddenField ID="hidStageID" runat="server"></asp:HiddenField>
                                     <asp:HiddenField ID="hidGID" runat="Server"></asp:HiddenField>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>
                    </tr>
                    <!--Top-->
                    <tr>
                        <td>
                            <div class="qs-card qs-gap qsx-headcard qsx-headcard--top">
                                <div class="qs-section-hd"><div class="qs-section-hd__dot"></div>Formulation Details</div>
                                <div class="qs-card__body">
                                <%-- Same two columns as the old page. Left: Design No(1)+IsActive(2), Part Number(5),
                                     Target Qty(7)+UOM(8). Right: Date(3-4), Item(6), Process Loss%(9)(+SP.Gravity 10, hidden),
                                     Direct Expenses(11). TabIndex values are the original ones. --%>
                                <div class="qsx-head-grid">
                                    <!--Left-->
                                    <div class="qsx-col">
                                        <div class="qs-form-row">
                                            <div class="qs-form-row__label"><span class="qs-label">Design No</span></div>
                                            <div class="qs-form-row__ctrl qsx-pair">
                                                <asp:TextBox ID="txtDesignNo" runat="Server" TabIndex="1" CssClass="txtbox" MaxLength="10" Width="100"></asp:TextBox>
                                                <asp:UpdatePanel ID="upIsActive" runat="server" UpdateMode="conditional">
                                                    <ContentTemplate>
                                                        <asp:Panel ID="pnlIsActive" runat="Server">
                                                            <asp:CheckBox ID="chkIsActive" Checked="True" Text="IsActive" runat="Server" CssClass="lbl_chk" TabIndex="2"></asp:CheckBox>
                                                        </asp:Panel>
                                                        <asp:HiddenField ID="hidProcessLossPercent" runat="Server"></asp:HiddenField>
                                                    </ContentTemplate>
                                                </asp:UpdatePanel>
                                            </div>
                                        </div>
                                        <div class="qs-form-row">
                                            <div class="qs-form-row__label"><span class="qs-label">Part Number</span></div>
                                            <div class="qs-form-row__ctrl qsx-sl">
                                                <asp:UpdatePanel ID="pnlPartNumber" runat="server" UpdateMode="conditional">
                                                    <ContentTemplate>
                                                        <usrctrl:SearchList ID="usrctrlPartNumber" TabIndex="5" runat="server" MaxLength="50" UsrCtrlWidth="260" ListHeight="170" DelayTime="250" ValidateJsFn="fnClearBasePartNumber()" ItemSelectedJsFn="fnSelectBaseItem()" WebServiceName="ProductDesignService" WebFunctionName="GetBasePartNo" UsrCtrlListWidth="264"></usrctrl:SearchList>
                                                        <asp:HiddenField ID="hidBaseItemID" runat="Server"></asp:HiddenField>
                                                        <asp:HiddenField ID="hidBaseItemCode" runat="Server"></asp:HiddenField>
                                                        <asp:HiddenField ID="hidBaseItemUOMID" runat="Server"></asp:HiddenField>
                                                        <asp:HiddenField ID="hidBaseItemUOMName" runat="Server"></asp:HiddenField>
                                                        <asp:HiddenField ID="hidBaseItemUOMScale" runat="Server"></asp:HiddenField>
                                                        <asp:HiddenField ID="hidBaseItemSPGravity" runat="Server"></asp:HiddenField>
                                                    </ContentTemplate>
                                                </asp:UpdatePanel>
                                            </div>
                                        </div>
                                        <div class="qs-form-row">
                                            <div class="qs-form-row__label"><span class="qs-label">Target Qty</span></div>
                                            <div class="qs-form-row__ctrl qsx-pair">
                                                <asp:UpdatePanel ID="pnlTargetQty" runat="server" UpdateMode="conditional">
                                                    <ContentTemplate>
                                                        <asp:TextBox ID="txtTargetQty" runat="Server" Enabled="False" Text="" TabIndex="7" CssClass="txtbox" Width="100"></asp:TextBox>
                                                        <asp:HiddenField ID="hidBaseTransQty" runat="Server"></asp:HiddenField>
                                                        <%--<asp:TextBox ID="hidBaseTransQty" runat="Server"></asp:TextBox>--%>
                                                    </ContentTemplate>
                                                </asp:UpdatePanel>
                                                <span class="qs-label qsx-pairlbl">UOM</span>
                                                <%--<asp:TextBox ID="txtUOM" runat="Server" tabIndex="6" Enabled="false" CssClass="txt_box"></asp:TextBox>--%>
                                                <asp:UpdatePanel ID="pnlUOMs" runat="server" UpdateMode="conditional">
                                                    <ContentTemplate>
                                                        <asp:DropDownList ID="cboUOM" OnChange="fnChangeDDnTXT();" runat="Server" CssClass="txtbox" Width="100" TabIndex="8">
                                                            <asp:ListItem Value="-1" Text="Select"></asp:ListItem>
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
                                                <div class="qsx-igrp">
                                                    <asp:TextBox ID="txtDate" TabIndex="3" runat="server" Enabled="false" MaxLength="50" BorderWidth="1px" CssClass="txtbox_disable"></asp:TextBox>
                                                    <div style="display: inline-block;" id="divdt" runat="server">
                                                        <button id="btnDate" class="btn" tabindex="4" type="reset" causesvalidation="false">&#128197;</button>
                                                    </div>
                                                </div>
                                            </div>
                                        </div>
                                        <div class="qs-form-row">
                                            <div class="qs-form-row__label"><span class="qs-label">Item</span></div>
                                            <div class="qs-form-row__ctrl">
                                                <asp:TextBox ID="txtItem" runat="Server" TabIndex="6" Enabled="false" CssClass="txtbox" Width="266"></asp:TextBox>
                                            </div>
                                        </div>
                                        <div class="qs-form-row">
                                            <div class="qs-form-row__label"><span class="qs-label">Process Loss%</span></div>
                                            <div class="qs-form-row__ctrl qsx-pair">
                                                <asp:TextBox ID="txtProcessLossPercent" TabIndex="9" runat="Server" CssClass="txtbox" Width="100" MaxLength="5" onkeypress="return PrecessKeyDecimal(this,event)" OnChange="fnChangeProcessPercent();"></asp:TextBox>
                                                <%--<td class="lbl" width="70">SP. Gravity</td>--%>
                                                <asp:UpdatePanel ID="pnlSPGravity" runat="server" UpdateMode="conditional">
                                                    <ContentTemplate>
                                                        <asp:TextBox ID="txtSPGravity" TabIndex="10" Enabled="False" runat="Server" CssClass="hiddencol" Width="73"></asp:TextBox>
                                                    </ContentTemplate>
                                                </asp:UpdatePanel>
                                            </div>
                                        </div>
                                        <div class="qs-form-row">
                                            <div class="qs-form-row__label"><span class="qs-label">Direct Expenses</span></div>
                                            <div class="qs-form-row__ctrl">
                                                <asp:TextBox ID="txtDirectExpenses" TabIndex="11" runat="Server" CssClass="txtbox" Width="100" MaxLength="5" onkeypress="return PrecessKeyDecimal(this,event)" OnChange="fnChangeProcessPercent();"></asp:TextBox>
                                            </div>
                                        </div>
                                    </div>
                                    <!--End Right-->
                                </div><%-- /qsx-head-grid --%>
                                </div><%-- /qs-card__body --%>
                            </div><%-- /qs-card Formulation Details --%>
                        </td>
                    </tr>
                    <!--End Top-->
                    <!--grid-->
                    <tr>
                        <td>
                            <table class="qsx-gridwrap" cellspacing="0" cellpadding="0" border="0">
                                <tr>
                                    <td>
                                        <div class="qs-card qs-gap qsx-gridcard">
                                            <div class="qs-section-hd"><div class="qs-section-hd__dot"></div>Stages &amp; Formulation Items</div>
                                            <div class="qs-card__body" id="qsxLineBody" style="padding: 10px 12px; overflow-x: auto; max-width: 100%;">
                                                <asp:UpdatePanel ID="uplStage" runat="server" UpdateMode="Conditional">
                                                    <ContentTemplate>
                                                        <usrctrl:GrdStage ID="FIFTHLEVEL" runat="server" />
                                                    </ContentTemplate>
                                                </asp:UpdatePanel>
                                                <div class="qsx-gridgap"></div>
                                                <usrctrl:GRID ID="THIRDLEVEL" runat="server"></usrctrl:GRID>
                                            </div>
                                        </div>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                    <!--end grid-->
                    <!--Bottom-->
                    <tr>
                        <td>
                            <div class="qs-card qs-gap qsx-headcard qsx-headcard--foot">
                                <div class="qs-section-hd"><div class="qs-section-hd__dot"></div>Approval &amp; Quality</div>
                                <div class="qs-card__body">
                                <%-- Same order as the old page: Is Approved?(52), Date(53-54), Quality Std.Ref(55). --%>
                                <div class="qsx-head-grid">
                                    <!--Left-->
                                    <div class="qsx-col">
                                        <div class="qs-form-row">
                                            <div class="qs-form-row__label"><span class="qs-label">Approval</span></div>
                                            <div class="qs-form-row__ctrl">
                                                <asp:UpdatePanel ID="uplApproved" runat="server" UpdateMode="Conditional">
                                                    <ContentTemplate>
                                                        <asp:CheckBox ID="chkIsApproved" TabIndex="52" onclick="ApprovalChecked();" runat="server" CssClass="lblchkbox" Text="Is Approved?"></asp:CheckBox>
                                                    </ContentTemplate>
                                                </asp:UpdatePanel>
                                            </div>
                                        </div>
                                        <div class="qs-form-row">
                                            <div class="qs-form-row__label"><span class="qs-label">Date</span></div>
                                            <div class="qs-form-row__ctrl">
                                                <asp:UpdatePanel ID="uplApprovaldate" runat="server" UpdateMode="Conditional">
                                                    <ContentTemplate>
                                                        <div class="qsx-igrp">
                                                            <asp:TextBox ID="txtApprovaldate" TabIndex="53" runat="server" CssClass="txtbox_disable" Enabled="false" MaxLength="50"></asp:TextBox>
                                                            <div style="display: inline-block;" id="divAppDate" runat="server">
                                                                <button id="btnAppDate" class="btn" tabindex="54" type="reset" causesvalidation="false">&#128197;</button>
                                                            </div>
                                                        </div>
                                                    </ContentTemplate>
                                                </asp:UpdatePanel>
                                            </div>
                                        </div>
                                    </div>
                                    <!--End Left-->
                                    <!--Right-->
                                    <div class="qsx-col">
                                        <div class="qs-form-row qs-form-row--top">
                                            <div class="qs-form-row__label"><span class="qs-label">Quality Std.Ref</span></div>
                                            <div class="qs-form-row__ctrl">
                                                <asp:TextBox ID="txtQualityStdRef" TabIndex="55" runat="server" Width="255" CssClass="txtbox" MaxLength="1000" Height="100" TextMode="MultiLine"></asp:TextBox>
                                            </div>
                                        </div>
                                    </div>
                                    <!--End Right-->
                                </div><%-- /qsx-head-grid --%>
                                </div><%-- /qs-card__body --%>
                            </div><%-- /qs-card Approval & Quality --%>
                        </td>
                    </tr>
                    <!--End Bottom-->
                    <!--Part Number Panel-->
                    <tr>
                        <td>
                            <asp:UpdatePanel ID="upnlPartNumber" runat="server" ChildrenAsTriggers="false" UpdateMode="Conditional">
                                <ContentTemplate>
                                    <asp:Panel ID="pnlPartNewNumber" runat="server" CssClass="ANewPartNo">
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
                                                    <asp:HiddenField ID="hidStockFlag" runat="Server" Value="0"></asp:HiddenField>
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
                                                                    <tr>
                                                                        <td>
                                                                            <input id="btnOk1" class="btn" onclick="fnPartnoSelect1(1);" type="button" value="OK" runat="Server" style="width: 80px;" tabindex="32" /></td>
                                                                        <td>
                                                                            <input id="btnCancel1" class="btn" onclick="fnPartnoSelect1(0);" type="button" value="Cancel" runat="Server" style="width: 80px;" tabindex="33" /></td>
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
                        <td height="5"></td>
                    </tr>
                </table>
                </div></div><%-- /qsx-page /qsxFitRoot --%>
                <usrctrl:Color ID="GridColor" runat="server"></usrctrl:Color>
            </ContentTemplate>
        </asp:UpdatePanel>
        <br />
    </div>
</asp:Content>
