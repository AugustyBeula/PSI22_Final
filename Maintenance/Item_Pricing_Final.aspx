<%@ Page Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false" CodeFile="Item_Pricing_Final.aspx.vb" Inherits="Maintenance_Item_Pricing_Final" Title="Item Pricing" %>

<%@ Register TagPrefix="usrctrl" TagName="AMDVC" Src="~/Usr_Ctrl/usrctrl_GENAMDVC_RightsVer2.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="GRID" Src="~/Usr_Ctrl/MasterGrid_ITEMA.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="Color" Src="~/Usr_Ctrl/FocusColoring.ascx" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script language='javascript' src="../js/itemPricing_Final.js?v=1.2"></script>
    <script language='javascript' src="../js/ideavalidation.js"></script>
    <script language='javascript' src="../js/calendar.js"></script>
    <script language='javascript' src="../js/calendar-en.js"></script>
    <script language='javascript' src="../js/calendar-setup.js"></script>
    <script language='javascript' src="../js/Usrctrl.js"></script>

    <!-- Redesign (same header/card layout as Physical Stock). Markup-only change: every server
         control ID, UpdatePanel and JS hook is the same as before (backup: .aspx.bak_predesign_20261208). -->
    <link rel="stylesheet" href="../css/quotation-page.css?v=1" />
    <style type="text/css">
        /* Title label (code-behind switches it between Item Pricing-Branch / -Common) */
        .qtn-app .qs-title span[id$="lblhead"] { display:inline !important; width:auto !important; background:none !important; padding:0 !important;
            border:0 !important; font:inherit !important; color:inherit !important; height:auto !important; line-height:inherit !important; }
        .qtn-app .qsx-headcard { overflow:visible; position:relative; z-index:5; }
        .qtn-app .qsx-headcard .qs-form-row { min-height:44px; align-items:center; }
        .qtn-app .qsx-headcard .qs-form-row__ctrl select { max-width:100%; box-sizing:border-box; min-width:180px; }
        .qtn-app .qsx-igrp table { width:auto !important; border-spacing:0; }
        .qtn-app .qsx-igrp td { padding:0 4px 0 0 !important; vertical-align:middle !important; }
        .qtn-app .qsx-igrp div[id$="divdt"] { position:static !important; }
        .qtn-app .qsx-igrp input[id$="txtreqdt"] { width:120px !important; }
        .qtn-app .qsx-igrp button#btnreqdt { height:28px; min-width:38px; padding:0 10px; }
        .qtn-app .qs-form-row__label span[id$="lbl_Branch"] { font-size:inherit; font-weight:inherit; color:inherit; }
        /* Grid card */
        .qtn-app .qsx-gridcard { overflow-x:auto; max-width:100%; }
        .qtn-app .grd_head, .qtn-app td.grd_head, .qtn-app th.grd_head { background:#2563eb !important; background-image:none !important; }
        /* Item grid: same look as Physical Stock (shared #qsxLineBody rules in psi-redesign.css + heading normalisation) */
        html body .qtn-app #qsxLineBody [id*="GV_IdeaGrid"] > tbody > tr.grd_head > th { vertical-align: top !important; padding-top: 8px !important; padding-bottom: 8px !important; }
        #qsxLineBody [id*="GV_IdeaGrid"] tr.grd_head > th > span.lable { display: block; height: 18px; line-height: 18px; white-space: nowrap; text-align: center; }
        #qsxLineBody [id*="GV_IdeaGrid"] tr.grd_head > th > br { display: none; }
        #qsxLineBody [id*="GV_IdeaGrid"] tr.grd_head > th > hr { margin: 4px 0 6px !important; height: 0; border: 0; border-top: 1px solid rgba(255,255,255,.55); }
        #qsxLineBody [id*="GV_IdeaGrid"] tr.grd_head > th table { margin: 0 !important; border-spacing: 0 !important; border-collapse: collapse !important; }
        #qsxLineBody [id*="GV_IdeaGrid"] tr.grd_head > th table td { padding: 0 2px !important; vertical-align: top !important; border: 0 !important; }
        #qsxLineBody [id*="GV_IdeaGrid"] tr.grd_head > th input[type="text"],
        #qsxLineBody [id*="GV_IdeaGrid"] tr.grd_head > th select { height: 26px !important; box-sizing: border-box; margin: 0 !important; vertical-align: top; }
        #qsxLineBody [id*="GV_IdeaGrid"] tr.grd_head > th input[type="submit"] { height: 26px !important; min-width: 26px; padding: 0 6px !important; margin: 0 !important; }
        .error_msg:empty, .msg_Green:empty { display:none !important; }
        /* PartNumber / Item Name search lists drop below the grid: the card must not clip them */
        html body .qtn-app .qsx-gridcard, html body .qtn-app .qsx-gridcard > .qs-card__body { overflow:visible !important; }
        html body .qtn-app select[id$="lstitems"] { width:300px !important; min-width:300px; height:170px !important; padding:4px 0 !important; margin-top:2px;
            border:1.5px solid #93c5fd !important; border-radius:8px !important; background:#fff !important; color:#0f172a !important; font-size:13px !important;
            box-shadow:0 12px 28px rgba(2,6,23,.18) !important; box-sizing:border-box; overflow-y:auto; text-align:left; }
        html body .qtn-app select[id$="lstitems"] option { padding:4px 10px; }
        /* Save = green (same as the other redesigned pages) */
        html body .qtn-app .qsx-header__actions input[id$="btnAdd"], html body .qtn-app .qsx-header__actions input[id$="btnMod"] { background:linear-gradient(135deg,#15803d 0%,#16a34a 100%) !important; color:#fff !important; border:none !important; }
        html body .qtn-app .qsx-header__actions input[id$="btnAdd"]:hover, html body .qtn-app .qsx-header__actions input[id$="btnMod"]:hover { background:linear-gradient(135deg,#166534 0%,#15803d 100%) !important; }
    </style>
    <br />
    <asp:ScriptManager ID="ScriptManager1" runat="server">
        <Services>
            <asp:ServiceReference Path="~/webservice/itempricingservice.asmx"></asp:ServiceReference>
            <asp:ServiceReference Path="../webservice/SearchList.asmx" />
        </Services>
        <Scripts>
        </Scripts>
    </asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanelSecond" runat="server" UpdateMode="Conditional" ChildrenAsTriggers="false">
        <ContentTemplate>
            <input id="hidDate" type="hidden" runat="server" />
            <asp:HiddenField ID="hidGridFill" runat="server"></asp:HiddenField>
            <asp:HiddenField ID="HidChangeIndex" runat="server"></asp:HiddenField>
            <input id="hidbranchid" type="hidden" runat="server" />
            <asp:HiddenField ID="hidSessclr" runat="server"></asp:HiddenField>
            <asp:HiddenField ID="hiddiv" runat="server"></asp:HiddenField>
            <asp:HiddenField ID="hidPurRate" runat="server"></asp:HiddenField>
            <asp:HiddenField ID="hidSaleRate" runat="server"></asp:HiddenField>
            <asp:HiddenField ID="hidStockRate" runat="server"></asp:HiddenField>
            <asp:HiddenField ID="hid_GridFormat" runat="server"></asp:HiddenField>
            <asp:HiddenField ID="hidPurRateval" runat="server"></asp:HiddenField>
            <asp:HiddenField ID="hidSalRateval" runat="server"></asp:HiddenField>
            <asp:HiddenField ID="hidStockRateval" runat="server"></asp:HiddenField>
            <asp:HiddenField ID="hidBranchCommon" runat="server"></asp:HiddenField>
            <asp:HiddenField ID="hidDateOver" runat="server"></asp:HiddenField>
            <asp:HiddenField ID="hid_GridDate" runat="Server"></asp:HiddenField>
            <asp:HiddenField ID="hidGID" runat="Server"></asp:HiddenField>
            <div class="qsx-page qtn-app">
                <div class="qsx-header">
                    <div class="qsx-header__left">
                        <div class="qsx-header__icon">&#127991;</div>
                        <div>
                            <%--Dhanam-04-Jan-2011--%>
                            <div class="qs-title"><asp:Label ID="lblhead" runat="server" class="head" Text="Item Pricing-Branch" Width="100%" ForeColor="White"></asp:Label></div>
                            <div class="qs-subtitle">Maintenance / Purchase, sale and stock rates</div>
                        </div>
                    </div>
                    <div class="qsx-header__right">
                        <div class="qsx-header__actions">
                            <asp:UpdatePanel ID="UpdatePanelCtrl" runat="server">
                                <ContentTemplate>
                                    <usrctrl:AMDVC ID="AMDVC" runat="server"></usrctrl:AMDVC>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </div>
                    </div>
                </div>

                <div class="qs-card qs-gap qsx-headcard">
                    <div class="qs-section-hd"><div class="qs-section-hd__dot"></div>Header Details</div>
                    <div class="qs-card__body">
                        <div class="qsx-head-grid">
                            <div class="qsx-col">
                                <div class="qs-form-row">
                                    <div class="qs-form-row__label"><span class="qs-label">Select Date</span></div>
                                    <div class="qs-form-row__ctrl">
                                        <asp:UpdatePanel ID="UpdatePanelDate" runat="server" UpdateMode="Conditional">
                                            <ContentTemplate>
                                                <div class="qsx-igrp">
                                                    <table>
                                                        <tr>
                                                            <td>
                                                                <asp:TextBox ID="txtreqdt" TabIndex="1" runat="server" CssClass="txtbox_disable" BorderWidth="1px" MaxLength="50" Width="81px"></asp:TextBox></td>
                                                            <td>
                                                                <div style="position: absolute" id="divdt" runat="server">
                                                                    <button id="btnreqdt" class="btn" tabindex="2" type="reset" causesvalidation="false">...</button></div>
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </div>
                                            </ContentTemplate>
                                        </asp:UpdatePanel>
                                    </div>
                                </div>
                            </div>
                            <div class="qsx-col">
                                <div class="qs-form-row">
                                    <div class="qs-form-row__label"><span class="qs-label"><asp:Label ID="lbl_Branch" class="lbl" runat="server" Text="Branch"></asp:Label></span></div>
                                    <div class="qs-form-row__ctrl">
                                        <asp:DropDownList ID="ddpBranch" TabIndex="3" runat="server" CssClass="txtbox"></asp:DropDownList>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>

                <div class="qs-card qs-gap qsx-gridcard">
                    <div class="qs-section-hd"><div class="qs-section-hd__dot"></div>Item Rates</div>
                    <div class="qs-card__body" id="qsxLineBody" style="padding:10px 12px; overflow-x:auto; max-width:100%;">
                        <asp:UpdatePanel ID="updatepanelgrid" runat="server">
                            <ContentTemplate>
                                <usrctrl:GRID ID="THIRDLEVEL" runat="server"></usrctrl:GRID>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </div>
                </div>

                <!--Part Number Panel-->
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
                <!--Part Number Panel-->
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
    <br />
    <usrctrl:Color ID="GridColor" runat="server"></usrctrl:Color>
</asp:Content>
