<%@ Page Language="VB" MasterPageFile="~/General/Transaction.master" EnableEventValidation="false" AutoEventWireup="false" CodeFile="RP_OPeningStockStatement.aspx.vb" Inherits="Reports_RP_OPeningStock" Title="" %>

<%@ Register Assembly="CrystalDecisions.Web, Version=13.0.2000.0, Culture=neutral, PublicKeyToken=692fbea5521e1304" Namespace="CrystalDecisions.Web" TagPrefix="CR" %>
<%@ Register TagPrefix="usrctrl" TagName="Header" Src="~/Usr_Ctrl/UsrCtrk_ItemSearchQuery_Stock_Property.ascx" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script language='JavaScript' src="../js/RP_OpeningS.js" type='text/javascript'></script>
    <script language='JavaScript' src="../js/UsrCtrl.js" type='text/javascript'></script>
    <%--<script language='javascript' src="../js/RP_Date_RequestHandler.js" type="text/javascript"></script>--%>
    <script language='javascript' src="../js/calendar.js" type="text/javascript"></script>
    <script language='javascript' src="../js/calendar-en.js" type="text/javascript"></script>
    <script language='javascript' src="../js/calendar-setup.js" type="text/javascript"></script>
    <script language='javascript' src="../js/UsrCtrlReport.js" type="text/javascript"></script>
    <script src="../js/BrowserPrint-3.1.250.min.js" type="text/javascript"></script>
    <script src="../js/sweetalert2@11.js" type="text/javascript"></script>
    <script src="../js/RP_StockBarcodePrint.js?v=2" type="text/javascript"></script>
    <link href="../css/stock-barcode-print.css?v=1" rel="stylesheet" type="text/css" />
    <%--<script language='javascript' src="../js/calendar1.js" type="text/javascript" ></script>--%>
    <%--<script language='javascript' src="../js/RP_DateCompare.js" type="text/javascript" ></script>--%>
    <%--<script language='javascript' src="../js/ideavalidation.js" type="text/javascript" ></script>--%>
    <br />
    <asp:ScriptManager ID="SM_OpeningStock" runat="server">
        <Services>
            <asp:ServiceReference Path="../webservice/RP_OpeningStockService.asmx"></asp:ServiceReference>
            <asp:ServiceReference Path="../WebService/SearchList.asmx"></asp:ServiceReference>
        </Services>
    </asp:ScriptManager>
    <%--<asp:UpdatePanel id="upl_OpeningReport" runat="server" UpdateMode="Conditional" ChildrenAsTriggers="False">
<ContentTemplate>
    --%>
    <table border="0" cellpadding="0" cellspacing="0" width="900" class="bor_table" align="center">
        <tr>
            <td class="head">
                <asp:Label ID="lblTitle" runat="Server"></asp:Label></td>
        </tr>
        <tr>
            <td height="20">
                <asp:HiddenField ID="Hid_postback" runat="server"></asp:HiddenField>
                <asp:HiddenField ID="hid_Curdate" runat="server"></asp:HiddenField>
            </td>
        </tr>
        <tr>
            <td>
                <table border="0" cellpadding="0" cellspacing="0" width="900">
                    <tr>
                        <td width="450">
                            <table border="0" cellpadding="0" cellspacing="0" width="520">
                                <tr>
                                    <td width="10"></td>
                                    <td class="lbl">Branch</td>
                                    <td>
                                        <asp:DropDownList ID="cboBranch" TabIndex="1" runat="server" onchange="fnbranch();" CssClass="txtbox" Width="180"></asp:DropDownList></td>
                                    <td class="lbl">Stock Point</td>
                                    <td>
                                        <asp:UpdatePanel ID="upl_StockPoint" runat="server" UpdateMode="Conditional">
                                            <ContentTemplate>
                                                <asp:DropDownList ID="cboStockPoint" TabIndex="2" runat="server" onchange="fnstockpoint();" CssClass="txtbox" Width="195"></asp:DropDownList>
                                            </ContentTemplate>
                                            <Triggers>
                                                <asp:AsyncPostBackTrigger ControlID="cboBranch" EventName="SelectedIndexChanged"></asp:AsyncPostBackTrigger>
                                            </Triggers>
                                        </asp:UpdatePanel>
                                    </td>
                                </tr>
                            </table>
                        </td>
                        <td width="20"></td>
                        <td width="360">
                            <table border="0" cellpadding="0" cellspacing="0" width="420">
                                <tr>
                                    <td class="lbl" width="10">Qty</td>
                                    <td>
                                        <asp:UpdatePanel ID="upl_Qty" runat="server" UpdateMode="Conditional">
                                            <ContentTemplate>
                                                <asp:DropDownList ID="cboQty" TabIndex="3" runat="server" CssClass="txtbox" Width="80">
                                                    <asp:ListItem Selected="True" Value="-1">All</asp:ListItem>
                                                    <asp:ListItem Value="1">=0</asp:ListItem>
                                                    <asp:ListItem Value="2"><>0</asp:ListItem>
                                                    <asp:ListItem Value="3">>0</asp:ListItem>
                                                    <asp:ListItem Value="4"><0</asp:ListItem>
                                                </asp:DropDownList>
                                            </ContentTemplate>
                                        </asp:UpdatePanel>
                                    </td>

                                    <td class="lbl" width="10">Status</td>
                                    <td>
                                        <asp:UpdatePanel ID="upl_ItemStatus" runat="server" UpdateMode="Conditional">
                                            <ContentTemplate>
                                                <asp:DropDownList ID="cboIsActive" TabIndex="4" runat="server" CssClass="txtbox" Width="80">
                                                    <asp:ListItem Selected="True" Value="-1">All</asp:ListItem>
                                                    <asp:ListItem Value="1">Active</asp:ListItem>
                                                    <asp:ListItem Value="0">InActive</asp:ListItem>
                                                </asp:DropDownList>
                                            </ContentTemplate>
                                        </asp:UpdatePanel>
                                    </td>
                                    <td class="lbl" width="10">
                                        <asp:Label ID="lbl_SerialNo" class="lbl" runat="server" Text="SerialNoType"></asp:Label></td>
                                    <td>
                                        <asp:DropDownList ID="cboSerialNoType" TabIndex="3" runat="server" CssClass="txtbox" Width="80">
                                            <asp:ListItem Selected="True" Value="4">All</asp:ListItem>
                                            <asp:ListItem Value="0">No SerialNo</asp:ListItem>
                                            <asp:ListItem Value="1">Single Item</asp:ListItem>
                                            <asp:ListItem Value="2">Pack Item</asp:ListItem>
                                            <asp:ListItem Value="3">Batch Item</asp:ListItem>
                                        </asp:DropDownList>
                                    </td>
                                    <td>
                                        <div id="divDate" runat="server">
                                            <table border="0" cellpadding="0" cellspacing="0" width="150">
                                                <tr>
                                                    <td class="lbl">Date</td>
                                                    <td>
                                                        <input id="txtDtAsOn" class="txtbox_date" tabindex="5" readonly="readonly" type="text" name="text" runat="server" width="90px" />
                                                       
                                                    </td>
                                                    <td>
                                                         <button id="btnDtAsOn" class="btn" tabindex="6" onclick="return btnDt_onclick()" type="reset" causesvalidation="false">...</button>
                                                    </td>
                                                </tr>
                                            </table>
                                        </div>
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
        <tr>
            <td>
                <table class="bor_table" cellspacing="0" cellpadding="0" width="800" align="center" border="0">
                    <tbody>
                        <tr>
                            <td bgcolor="#9dc7f6" height="10"></td>
                        </tr>
                        <tr>
                            <td align="center" colspan="6">
                                <usrctrl:Header ID="GRID" runat="server"></usrctrl:Header>
                            </td>
                        </tr>
                    </tbody>
                </table>
            </td>
        </tr>
        <tr>
            <td height="15"></td>
        </tr>
        <tr>
            <td>
                <table class="bor_table" cellspacing="0" cellpadding="0" width="600" align="center" border="0">
                    <tbody>
                        <tr>
                            <td colspan="3" height="5"></td>
                            <td width="1" bgcolor="#3c7eae"></td>
                            <td></td>
                            <td width="1" bgcolor="#3c7eae"></td>
                            <td></td>
                        </tr>
                        <tr>
                            <td width="10"></td>
                            <td class="lbl">Order By</td>
                            <td>
                                <asp:RadioButton ID="optPartNumber" TabIndex="13" runat="server" CssClass="lbl_chk" GroupName="optOrderBy" Text="Part Number"></asp:RadioButton>
                                <asp:RadioButton ID="optName" runat="server" CssClass="lbl_chk" GroupName="optOrderBy" Text="Name" TabIndex="14"></asp:RadioButton>
                            </td>
                            <td width="1" bgcolor="#3c7eae"></td>
                            <td style="padding-left: 10px">
                                <asp:UpdatePanel ID="upl_RepType" runat="server" UpdateMode="Conditional">
                                    <ContentTemplate>
                                        <asp:RadioButton ID="optConsolidated" TabIndex="15" runat="server" CssClass="lbl_chk" GroupName="optReport" Text="Consolidated"></asp:RadioButton>
                                        <asp:RadioButton ID="optDetailed" runat="server" CssClass="lbl_chk" GroupName="optReport" Text="Detailed" TabIndex="16"></asp:RadioButton>
                                    </ContentTemplate>
                                    <Triggers>
                                        <asp:AsyncPostBackTrigger ControlID="cboBranch" EventName="SelectedIndexChanged"></asp:AsyncPostBackTrigger>
                                    </Triggers>
                                </asp:UpdatePanel>
                            </td>
                            <td width="1" bgcolor="#3c7eae"></td>
                            <td>
                                <asp:CheckBox ID="chkTransit" runat="server" CssClass="lbl_chk" Text="Include Transit Stock" TabIndex="15"></asp:CheckBox>
                        </tr>
                        <tr>
                            <td colspan="3" height="10"></td>
                            <td width="1" bgcolor="#3c7eae"></td>
                            <td></td>
                            <td width="1" bgcolor="#3c7eae"></td>
                            <td></td>
                        </tr>
                    </tbody>
                </table>
            </td>
        </tr>
        <tr>
            <td colspan="6" height="15"></td>
        </tr>
        <tr>
            <td align="center" colspan="6">
                <table cellspacing="0" cellpadding="0" border="0">
                    <tbody>
                        <tr>
                            <td>
                                <asp:Button ID="btnSearch" TabIndex="16" OnClientClick="return fnDtValidate();" runat="server" CssClass="btn" Width="60" Text="Search"></asp:Button></td>
                            <td>
                                <asp:Button ID="btnClear" TabIndex="17" runat="server" CssClass="btn" Width="60" Text="Clear"></asp:Button></td>
                            <asp:PlaceHolder ID="phBarcode" runat="server" Visible="false">
                            <td style="padding-left: 4px">
                                <button type="button" class="btn bcp-launch" tabindex="18" onclick="bcpOpen();" title="Print barcode stickers for the items in this report">
                                    <svg width="12" height="12" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.4" style="vertical-align: -2px"><rect x="3" y="3" width="7" height="7" rx="1" /><rect x="14" y="3" width="7" height="7" rx="1" /><rect x="3" y="14" width="7" height="7" rx="1" /><path d="M14 14h3v3h-3zM20 14v.01M14 20h.01M17 20h4v-3" /></svg>
                                    Barcode Print</button>
                            </td>
                            </asp:PlaceHolder>
                        </tr>
                    </tbody>
                </table>
            </td>
        </tr>
        <tr>
            <td height="15"></td>
        </tr>
        <tr>
            <td align="center" colspan="6">
                <asp:Label ID="lblerrmsg" runat="server" CssClass="error_msg"></asp:Label>
            </td>
        </tr>
        <tr>
            <td>
                <table cellspacing="0" cellpadding="0" width="853" border="0">
                    <tbody>
                        <tr>
                            <td width="50"></td>
                            <td>
                                <CR:CrystalReportViewer ID="Stock" runat="server" AutoDataBind="true" EnableDrillDown="False" HasDrillUpButton="False" HasSearchButton="False" HasToggleGroupTreeButton="False" ToolPanelView="None"></CR:CrystalReportViewer>
                            </td>
                        </tr>
                    </tbody>
                </table>
            </td>
        </tr>
        <tr>
            <td height="20"></td>
        </tr>
    </table>
    <br />

    <%-- ============ Barcode Print popups (driven by js/RP_StockBarcodePrint.js) ============ --%>
    <div class="bcp-overlay" id="bcpMain">
        <div class="bcp-pop">
            <div class="bcp-pophd"><span>Barcode Print</span><button type="button" class="bcp-x" data-bcp-close="bcpMain" title="Close">&#10005;</button></div>
            <div class="bcp-popbody">
                <div class="bcp-card">
                    <div class="bcp-cardhd">
                        <div class="bcp-ic"><svg width="22" height="22" viewBox="0 0 24 24" fill="none" stroke="#fff" stroke-width="2"><rect x="3" y="3" width="7" height="7" rx="1" /><rect x="14" y="3" width="7" height="7" rx="1" /><rect x="3" y="14" width="7" height="7" rx="1" /><path d="M14 14h3v3h-3zM20 14v.01M14 20h.01M17 20h4v-3" /></svg></div>
                        <div><h4>Barcode Print</h4><p id="bcpMainSub"></p></div>
                    </div>
                    <div class="bcp-tools">
                        <div class="bcp-seg" id="bcpTypeSeg"></div>
                        <input type="text" class="bcp-search" id="bcpSearch" placeholder="Search part # / item..." autocomplete="off" />
                        <div class="bcp-right">Default stickers for non-serial:
                            <div class="bcp-seg" id="bcpDefSeg"><button type="button" data-d="stock" class="on">= Stock qty</button><button type="button" data-d="1">1 each</button><button type="button" data-d="0">0</button></div>
                        </div>
                    </div>
                    <div class="bcp-gridwrap" style="max-height: 420px">
                        <table class="bcp-g">
                            <thead><tr><th style="width: 42px"><input type="checkbox" id="bcpAll" title="Select / unselect all listed rows" /></th><th>Part #</th><th>Item</th><th>UOM</th><th>Stock</th><th>Type</th><th>Serial No</th><th style="width: 120px">#Stickers</th></tr></thead>
                            <tbody id="bcpBody"></tbody>
                        </table>
                    </div>
                    <div class="bcp-pager" id="bcpPager"></div>
                    <div class="bcp-foot">
                        <div class="bcp-tot">Selected items <b id="bcpTSel">0</b> &middot; Stickers (selected) <b id="bcpTSelSt">0</b> &middot; All rows <b id="bcpTAll">0</b></div>
                        <div class="bcp-warn" id="bcpOddWarn" style="display: none">&#9888; Odd sticker count leaves one label empty on the 2-up roll.</div>
                        <div class="bcp-btns"><button type="button" class="bcp-btnp" id="bcpPrint">&#128424; Print</button><button type="button" class="bcp-btnp" id="bcpPrintAll">&#128424; Print All</button></div>
                    </div>
                </div>
            </div>
        </div>
    </div>

    <div class="bcp-overlay" id="bcpSer" style="z-index: 1045">
        <div class="bcp-pop bcp-sm">
            <div class="bcp-pophd"><span>Select Serial Numbers</span><button type="button" class="bcp-x" id="bcpSerX" title="Close">&#10005;</button></div>
            <div class="bcp-popbody">
                <div class="bcp-card">
                    <div class="bcp-cardhd" style="padding-bottom: 10px">
                        <div class="bcp-ic v"><svg width="20" height="20" viewBox="0 0 24 24" fill="none" stroke="#fff" stroke-width="2"><path d="M4 6h16M4 12h16M4 18h10" /></svg></div>
                        <div><h4>Select Serial Numbers</h4><p>Tick the serials to print. Type or scan a serial and press Enter to tick it.</p></div>
                    </div>
                    <div class="bcp-strip" id="bcpSerStrip"></div>
                    <div class="bcp-tools">
                        <input type="text" class="bcp-search" id="bcpSSearch" placeholder="Search / scan serial no..." autocomplete="off" />
                        <div class="bcp-right">Range <input type="text" class="bcp-rng" id="bcpRFrom" placeholder="From serial" autocomplete="off" /> to <input type="text" class="bcp-rng" id="bcpRTo" placeholder="To serial" autocomplete="off" /> <button type="button" class="bcp-sbtn" id="bcpRBtn">Select range</button></div>
                    </div>
                    <div class="bcp-gridwrap">
                        <table class="bcp-g">
                            <thead><tr><th style="width: 42px"><input type="checkbox" id="bcpSAll" title="Select / unselect all listed serials" /></th><th>Serial No</th><th>Stock Point</th><th>Receipt Ref</th><th>Status</th><th style="width: 110px">#Stickers</th></tr></thead>
                            <tbody id="bcpSBody"></tbody>
                        </table>
                    </div>
                    <div class="bcp-foot">
                        <div class="bcp-tot">Selected <b id="bcpSCnt">0</b> of <span id="bcpSTotal">0</span> &middot; Stickers <b id="bcpSSt">0</b></div>
                        <div class="bcp-right" style="margin-left: 6px">Stickers per serial <input type="text" class="bcp-qty" id="bcpPerSer" value="1" style="width: 50px" autocomplete="off" /> <button type="button" class="bcp-sbtn" id="bcpApply">Apply to selected</button></div>
                        <div class="bcp-btns"><button type="button" class="bcp-btng" id="bcpSerCancel">Cancel</button><button type="button" class="bcp-btnp" id="bcpSerOk">&#10003; OK</button></div>
                    </div>
                </div>
            </div>
        </div>
    </div>

    <div class="bcp-overlay" id="bcpPrev" style="z-index: 1050">
        <div class="bcp-pop bcp-sm">
            <div class="bcp-pophd"><span>Print Preview</span><button type="button" class="bcp-x" data-bcp-close="bcpPrev" title="Close">&#10005;</button></div>
            <div class="bcp-popbody">
                <div class="bcp-card">
                    <div class="bcp-cardhd">
                        <div class="bcp-ic">&#128424;</div>
                        <div><h4 id="bcpPvTitle">Labels</h4><p id="bcpPvSub"></p></div>
                        <div class="bcp-right"><div class="bcp-seg" id="bcpPvSeg"><button type="button" class="on" data-v="lbl">Labels</button><button type="button" data-v="epl">EPL commands</button></div></div>
                    </div>
                    <div style="padding: 0 16px 16px"><div id="bcpPvLabels" class="bcp-labels"></div><pre id="bcpPvEpl" class="bcp-epl" style="display: none"></pre></div>
                    <div class="bcp-foot"><div class="bcp-tot" id="bcpPvNote"></div><div class="bcp-btns"><button type="button" class="bcp-btng" data-bcp-close="bcpPrev">Close</button><button type="button" class="bcp-btnp" id="bcpPvSend">&#128424; Send to printer</button></div></div>
                </div>
            </div>
        </div>
    </div>
    <div class="bcp-toast" id="bcpToast"></div>
</asp:Content>
