<%@ Page Language="VB" MasterPageFile="~/General/transaction.master" AutoEventWireup="false"
    CodeFile="Opening_StockFinal.aspx.vb" Inherits="Maintenance_Opening_StockFinal" %>

<%@ Register TagPrefix="usrctrl" TagName="GRID" Src="~/Usr_Ctrl/IdeaGrid_Master.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="AMDVC" Src="~/Usr_Ctrl/usrctrl_GENAMDVC_RightsVer1.1.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="Color" Src="~/Usr_Ctrl/FocusColoring.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="SeraialNOGRID" Src="~/Usr_Ctrl/IdeaSerialNo.ascx" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <!-- Redesign (same header/card layout as Physical Stock). Markup-only change: every server
         control ID, UpdatePanel and JS hook is the same as before (backup: .aspx.bak_predesign_20261208). -->
    <link rel="stylesheet" href="../css/quotation-page.css?v=1" />
    <style type="text/css">
        .qtn-app .qsx-headcard { overflow:visible; position:relative; z-index:5; }
        .qtn-app .qsx-headcard .qs-form-row { min-height:44px; align-items:center; }
        .qtn-app .qsx-headcard .qs-form-row__ctrl select { width:100% !important; max-width:100%; box-sizing:border-box; }
        /* Item grid scrolls inside its own card */
        .qtn-app .qsx-gridcard { overflow-x:auto; max-width:100%; }
        .qtn-app .ops-gridbody { padding:10px 12px; overflow-x:auto; max-width:100%; text-align:center; }
        .qtn-app .ops-gridbody > table, .qtn-app .ops-gridbody > div { margin:0 auto; }
        .qtn-app .grd_head, .qtn-app td.grd_head, .qtn-app th.grd_head { background:#2563eb !important; background-image:none !important; }
        .qtn-app span[id$="lblerr"]:empty, .qtn-app span[id$="lblErrMSg"]:empty { display:none; }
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
        .error_msg:empty { display:none !important; }
    </style>
    <br />
    <div>
        <asp:ScriptManager ID="ScriptManager1" runat="server">
            <Services>
                <asp:ServiceReference Path="~/webservice/OpeningST.asmx"></asp:ServiceReference>
            </Services>
            <Scripts>
                <asp:ScriptReference Path="~/js/Openingstock_Final.js?V=1.4"></asp:ScriptReference>
                <asp:ScriptReference Path="~/js/ideavalidation.js"></asp:ScriptReference>
                <asp:ScriptReference Path="~/js/usrctrl.js"></asp:ScriptReference>
            </Scripts>
        </asp:ScriptManager>
        <asp:UpdatePanel ID="uplnMain" runat="server" UpdateMode="Conditional" ChildrenAsTriggers="false">
            <ContentTemplate>
                <asp:UpdatePanel ID="pnlHidden" runat="server" UpdateMode="Conditional">
                    <ContentTemplate>
                        <asp:HiddenField ID="HidSerialType" runat="Server"></asp:HiddenField>
                        <asp:HiddenField ID="HidPackCount" runat="Server"></asp:HiddenField>
                        <asp:HiddenField ID="HidUpdateMod" runat="Server"></asp:HiddenField>
                    </ContentTemplate>
                </asp:UpdatePanel>
                <asp:HiddenField ID="hidGridFill" runat="server"></asp:HiddenField>
                <asp:HiddenField ID="hidyear" runat="server"></asp:HiddenField>
                <asp:HiddenField ID="Hiddate" runat="server"></asp:HiddenField>
                <asp:HiddenField ID="hidMaxUomScale" runat="server" />
                <asp:HiddenField ID="hidGridFormat" runat="server" />
                <asp:HiddenField ID="hidStartFY" runat="server"></asp:HiddenField>
                <asp:HiddenField ID="HidSoQty" runat="Server"></asp:HiddenField>
                <asp:HiddenField ID="HidSoPack" runat="Server"></asp:HiddenField>
                <asp:HiddenField ID="HidSoScale" runat="Server"></asp:HiddenField>
                <asp:HiddenField ID="HidItemID" runat="Server"></asp:HiddenField>
                <asp:HiddenField ID="HidPODetailID" runat="Server"></asp:HiddenField>
                <asp:HiddenField ID="HidSerialNo" runat="Server"></asp:HiddenField>
                <asp:HiddenField ID="HidSNoSessionAdd" runat="Server"></asp:HiddenField>
                <asp:HiddenField ID="HidSerialGridClear" runat="Server"></asp:HiddenField>
                <input id="hidOtherDelete" type="hidden" runat="server" />
                <asp:HiddenField ID="hidGID" runat="Server"></asp:HiddenField>

                <div class="qsx-page qtn-app">
                    <div class="qsx-header">
                        <div class="qsx-header__left">
                            <div class="qsx-header__icon">&#128230;</div>
                            <div>
                                <div class="qs-title">Opening Stock</div>
                                <div class="qs-subtitle">Maintenance / Opening stock by branch and stock point</div>
                            </div>
                        </div>
                        <div class="qsx-header__right">
                            <div class="qsx-header__actions">
                                <asp:UpdatePanel ID="UpdatePanelCtrl" UpdateMode="conditional" runat="server">
                                    <ContentTemplate>
                                        <usrctrl:AMDVC ID="AMDVC" runat="server"></usrctrl:AMDVC>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </div>
                        </div>
                    </div>

                    <%-- Branch, Stock Point and the item grid stay together in UpdatePanel1 (code-behind refreshes it as one) --%>
                    <asp:UpdatePanel ID="UpdatePanel1" UpdateMode="Conditional" runat="server">
                        <ContentTemplate>
                            <asp:HiddenField ID="hidSessclr" runat="server"></asp:HiddenField>
                            <asp:HiddenField ID="HidChangeIndex" runat="server"></asp:HiddenField>
                            <asp:TextBox ID="txtdate" runat="server" Visible="False" ReadOnly="true"></asp:TextBox>
                            <div class="qs-card qs-gap qsx-headcard">
                                <div class="qs-section-hd"><div class="qs-section-hd__dot"></div>Header Details</div>
                                <div class="qs-card__body">
                                    <div class="qsx-head-grid">
                                        <div class="qsx-col">
                                            <div class="qs-form-row">
                                                <div class="qs-form-row__label"><span class="qs-label">Branch</span></div>
                                                <div class="qs-form-row__ctrl">
                                                    <asp:DropDownList ID="ddBranch" runat="server" Width="100" CssClass="txtbox" TabIndex="1">
                                                    </asp:DropDownList>
                                                </div>
                                            </div>
                                        </div>
                                        <div class="qsx-col">
                                            <div class="qs-form-row">
                                                <div class="qs-form-row__label"><span class="qs-label">Stock Point</span></div>
                                                <div class="qs-form-row__ctrl">
                                                    <asp:UpdatePanel ID="pnlstockpoint" runat="server" UpdateMode="conditional">
                                                        <ContentTemplate>
                                                            <asp:DropDownList ID="ddOpenStock" runat="server" Width="150" CssClass="txtbox" TabIndex="2">
                                                            </asp:DropDownList>
                                                        </ContentTemplate>
                                                    </asp:UpdatePanel>
                                                    <asp:Button runat="server" Visible="false" ID="btnLoadList" Text="Load List" CssClass="btn"
                                                        OnClientClick="fn_ItemPopup();" TabIndex="3" />
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </div>

                            <div class="qs-card qs-gap qsx-gridcard">
                                <div class="qs-section-hd"><div class="qs-section-hd__dot"></div>Opening Stock Items</div>
                                <div class="qs-card__body ops-gridbody" id="qsxLineBody">
                                    <usrctrl:GRID ID="THIRDLEVEL" runat="server"></usrctrl:GRID>
                                    <asp:Label ID="lblerr" runat="server"></asp:Label>
                                    <input id="Hi_PID" type="hidden" runat="server" /><asp:Label ID="lblErrMSg" runat="server"></asp:Label>
                                </div>
                            </div>
                        </ContentTemplate>
                    </asp:UpdatePanel>

                    <%-- Serial No panel (shown/hidden by Openingstock_Final.js) --%>
                    <asp:UpdatePanel ID="upnlOpeningSTNo" runat="server" UpdateMode="Conditional">
                        <ContentTemplate>
                            <asp:HiddenField ID="HidAllowedSoQty" runat="Server"></asp:HiddenField>
                            <asp:HiddenField ID="hidSNOGridDisplayFlag" runat="Server"></asp:HiddenField>
                             <asp:HiddenField id="hid_RowStatus" runat="server" />
                            <asp:Panel ID="pnlOpeningSTSNo" runat="server" CssClass="serialno">
                                <table id="tblgrdOpeningSTSNo" class="bor_table" cellspacing="0" cellpadding="0"
                                    width="300" border="0" align="right">
                                    <tbody>
                                        <tr>
                                            <td class="head">
                                                Serial No
                                            </td>
                                        </tr>
                                        <tr>
                                            <td height="20">
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <asp:GridView ID="grdOpeningSTSNo" runat="server" AutoGenerateColumns="False">
                                                    <RowStyle CssClass="grd_content"></RowStyle>
                                                    <Columns>
                                                        <asp:BoundField DataField="VoucherSerialID" HeaderText="OpeningSTSerialID">
                                                            <ItemStyle CssClass="pad_width"></ItemStyle>
                                                        </asp:BoundField>
                                                        <asp:BoundField DataField="VoucherID" HeaderText="VoucherID">
                                                            <ItemStyle CssClass="pad_width"></ItemStyle>
                                                        </asp:BoundField>
                                                        <asp:BoundField DataField="VoucherLineID" HeaderText="VoucherLineID">
                                                            <ItemStyle CssClass="pad_width"></ItemStyle>
                                                        </asp:BoundField>
                                                        <asp:BoundField DataField="ItemID" HeaderText="ItemID">
                                                            <ItemStyle CssClass="pad_width"></ItemStyle>
                                                        </asp:BoundField>
                                                        <asp:TemplateField HeaderText="SerialNo">
                                                            <ItemTemplate>
                                                                <asp:TextBox ID="txtSerialNo" runat="server" CssClass="txtbox" Width="75" TabIndex="0"
                                                                    MaxLength="50"></asp:TextBox>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:TemplateField HeaderText="Quantity">
                                                            <ItemTemplate>
                                                                <asp:TextBox ID="txtQuantity" runat="server" CssClass="txtbox" Width="75" onkeypress="return PrecessKeyDecimal(this,event)"
                                                                    TabIndex="0" MaxLength="9"></asp:TextBox>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:BoundField DataField="HSerialID" HeaderText="HSerialID">
                                                            <ItemStyle CssClass="pad_width"></ItemStyle>
                                                        </asp:BoundField>
                                                        <asp:BoundField DataField="AllowDeletion" HeaderText="AllowDeletion">
                                                            <ItemStyle CssClass="pad_width"></ItemStyle>
                                                        </asp:BoundField>
                                                        <asp:BoundField DataField="ICURRENT_AMD" HeaderText="ICURRENT_AMD">
                                                            <ItemStyle CssClass="pad_width"></ItemStyle>
                                                        </asp:BoundField>
                                                        <asp:TemplateField HeaderText="New">
                                                            <ItemTemplate>
                                                                <asp:Button ID="btnNew" CssClass="btn" CommandName="ADD" runat="server" Text="New" />
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:CommandField ShowDeleteButton="true" HeaderText="Delete"></asp:CommandField>
                                                    </Columns>
                                                    <HeaderStyle CssClass="grd_head"></HeaderStyle>
                                                    <AlternatingRowStyle CssClass="grd_altcolrs"></AlternatingRowStyle>
                                                </asp:GridView>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td height="15">
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <table cellspacing="0" cellpadding="0" width="120" align="center" border="0">
                                                    <tbody>
                                                        <tr>
                                                            <td>
                                                                <asp:Button ID="btnSave" runat="server" Width="55" CssClass="btn" Text="Add" OnClientClick="fnSnoAdd();">
                                                                </asp:Button>
                                                            </td>
                                                            <td>
                                                                <input id="btnClear" class="btn" onclick="fnSnoAddClear();" type="button" value="Clear"
                                                                    runat="server" width="55" />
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
                                        <tr>
                                            <td height="10">
                                            </td>
                                        </tr>
                                    </tbody>
                                </table>
                            </asp:Panel>
                        </ContentTemplate>
                    </asp:UpdatePanel>

                    <asp:UpdatePanel ID="upnlOpeningSTSNOSummary" runat="server" UpdateMode="Conditional"
                        Visible="false">
                        <ContentTemplate>
                            <asp:GridView ID="grdOpeningSTSNOSummary" AutoGenerateColumns="False" runat="server">
                                <RowStyle CssClass="grd_content"></RowStyle>
                                <HeaderStyle CssClass="grd_head"></HeaderStyle>
                                <AlternatingRowStyle CssClass="grd_altcolrs"></AlternatingRowStyle>
                                <Columns>
                                    <asp:BoundField DataField="VoucherSerialID" HeaderText="OpeningSTSerialID">
                                        <ItemStyle CssClass="pad_width"></ItemStyle>
                                    </asp:BoundField>
                                    <asp:BoundField DataField="VoucherID" HeaderText="VoucherID">
                                        <ItemStyle CssClass="pad_width"></ItemStyle>
                                    </asp:BoundField>
                                    <asp:BoundField DataField="VoucherLineID" HeaderText="VoucherLineID">
                                        <ItemStyle CssClass="pad_width"></ItemStyle>
                                    </asp:BoundField>
                                    <asp:BoundField DataField="ItemID" HeaderText="ItemID">
                                        <ItemStyle CssClass="pad_width"></ItemStyle>
                                    </asp:BoundField>
                                    <asp:BoundField DataField="SerialNo" HeaderText="SerialNo">
                                        <ItemStyle CssClass="pad_width"></ItemStyle>
                                    </asp:BoundField>
                                    <asp:BoundField DataField="Quantity" HeaderText="Quantity">
                                        <ItemStyle CssClass="pad_width"></ItemStyle>
                                    </asp:BoundField>
                                    <asp:BoundField DataField="HSerialID" HeaderText="HSerialID">
                                        <ItemStyle CssClass="pad_width"></ItemStyle>
                                    </asp:BoundField>
                                    <asp:BoundField DataField="AllowDeletion" HeaderText="AllowDeletion">
                                        <ItemStyle CssClass="pad_width"></ItemStyle>
                                    </asp:BoundField>
                                    <asp:BoundField DataField="ICURRENT_AMD" HeaderText="ICURRENT_AMD">
                                        <ItemStyle CssClass="pad_width"></ItemStyle>
                                    </asp:BoundField>
                                </Columns>
                            </asp:GridView>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </div>
            </ContentTemplate>
        </asp:UpdatePanel>
        <br />

    </div>
      <usrctrl:Color ID="GridColor" runat="server"></usrctrl:Color>
         <usrctrl:SeraialNOGRID ID="IDSerialNoGrid" runat="server" />
</asp:Content>
