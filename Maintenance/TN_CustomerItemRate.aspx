<%@ Page Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false" CodeFile="TN_CustomerItemRate.aspx.vb" Inherits="Maintenance_TN_CustomerItemRate" Title="CustomerItemRate" %>

<%@ Register TagPrefix="usrctrl" TagName="GRID" Src="~/Usr_Ctrl/IdeaGrid_Stock.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="AMDVC" Src="~/Usr_Ctrl/usrctrl_GENAMDVC_RightsVer2.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="SearchList" Src="~/Usr_Ctrl/UsrCtrl_SearchListVer2.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="Color" Src="~/Usr_Ctrl/FocusColoring.ascx" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script language='javascript' src="../js/calendar.js" type="text/javascript"></script>
    <script language='javascript' src="../js/calendar-en.js" type="text/javascript"></script>
    <script language='javascript' src="../js/calendar-setup.js" type="text/javascript"></script>
    <script language='javascript' src="../js/UsrCtrl.js" type="text/javascript"></script>
    <script language='javascript' src="../js/CustRate.js?v=1.2" type="text/javascript"></script>

    <!-- Redesign: same look as Service/TN_Machine_Delivery.aspx (blue header with the
         action bar, Header Details / Item Details cards).
         Original markup: TN_CustomerItemRate.aspx.bak_predesign. All control IDs unchanged. -->
    <link rel="stylesheet" href="../css/quotation-page.css?v=1" />
    <style type="text/css">
        /* Same 1100px centred width as the Service forms. */
        #qsxFitRoot > .qsx-page.qtn-app { max-width: 1100px !important; margin-left: auto !important; margin-right: auto !important; }

        .qtn-app table.bor_table[width="800"] {
            table-layout: fixed; width: 100% !important;
            background: transparent !important; border: none !important;
            box-shadow: none !important;
            -webkit-backdrop-filter: none !important; backdrop-filter: none !important;
        }
        .qtn-app table.qsx-gridwrap { table-layout: fixed; width: 100% !important; }
        #qsxLineBody { overflow-x: auto; overflow-y: hidden; max-width: 100%; width: 100%; }
        .qtn-app #qsxLineBody { display: flex !important; flex-direction: column; align-items: center; }
        .qtn-app #qsxLineBody > * { max-width: 100%; }
        .qtn-app .grd_head, .qtn-app td.grd_head, .qtn-app th.grd_head {
            background: #2563eb !important; background-image: none !important;
        }

        /* Entry row: when a saved row is opened for editing the Part Number box is
           disabled - keep it readable (light box, dark text) instead of grey on blue. */
        .qtn-app #qsxLineBody input[type="text"]:disabled,
        .qtn-app #qsxLineBody input[type="text"][disabled],
        .qtn-app #qsxLineBody input[type="text"][readonly] {
            background: #e8f0fb !important; color: #1d3b5a !important;
            -webkit-text-fill-color: #1d3b5a !important; opacity: 1 !important;
            font-weight: 700 !important; border: 1px solid #c7d6ea !important;
        }

        /* Part Number box + ".." button in the grid entry row: same line, same height.
           (The grid header cells are <th class="grd_head">; box and button sit in an
           inner table whose cells were top-aligned.) */
        .qtn-app #qsxLineBody .grd_head table td { vertical-align: middle !important; padding-top: 0 !important; padding-bottom: 0 !important; }
        .qtn-app #qsxLineBody .grd_head input[type="text"],
        .qtn-app #qsxLineBody .grd_head input.btn,
        .qtn-app #qsxLineBody .grd_head input[type="button"],
        .qtn-app #qsxLineBody .grd_head input[type="submit"]:not(.btnusrctrl) {
            vertical-align: middle !important; margin-top: 0 !important; margin-bottom: 0 !important;
        }
        .qtn-app #qsxLineBody .grd_head input[type="text"] { height: 22px !important; box-sizing: border-box; }
        .qtn-app #qsxLineBody .grd_head input.btn:not(.btnusrctrl),
        .qtn-app #qsxLineBody .grd_head input[type="button"]:not(.btnusrctrl) {
            height: 22px !important; min-width: 24px; padding: 0 6px !important; line-height: 20px !important;
            box-sizing: border-box; margin-left: 3px !important; position: static !important; top: auto !important;
        }
        .qtn-app #qsxLineBody .grd_head div:has(> input.btn) { display: inline-block; vertical-align: middle; position: static !important; }

        /* Customer suggestion list hangs out over the Item Details card
           (psi-redesign.css lifts that card to z-index 30). */
        .qtn-app .qsx-headcard { overflow: visible !important; }
        .qtn-app .qsx-headcard.qsx-suppcard { position: relative; z-index: 40 !important; }
        .qtn-app .qsx-headcard .qs-card__body { overflow: visible !important; }
        .qtn-app .qsx-headcard > .qs-section-hd { border-radius: var(--qs-r, 14px) var(--qs-r, 14px) 0 0; }

        /* Overflow guard at higher browser zoom. */
        .qtn-app .qsx-headcard .qsx-col,
        .qtn-app .qsx-headcard .qs-form-row__ctrl,
        .qtn-app .qsx-headcard .qsx-igrp,
        .qtn-app .qsx-headcard .qsx-sl { min-width: 0; }
        .qtn-app .qsx-headcard .qs-form-row__ctrl select,
        .qtn-app .qsx-headcard .qs-form-row__ctrl input,
        .qtn-app .qsx-headcard .qs-form-row__ctrl textarea { max-width: 100%; box-sizing: border-box; }
        .qtn-app .qsx-headcard .qsx-igrp { flex-wrap: nowrap; }
        .qtn-app .qsx-headcard .qsx-igrp > .btn,
        .qtn-app .qsx-headcard .qsx-igrp .btn,
        .qtn-app .qsx-headcard .qsx-igrp > div[id*="divdt"] { flex: 0 0 auto; }
        .qtn-app .qsx-headcard .qsx-sl { flex: 1 1 auto; width: auto; max-width: 340px; }
        .qtn-app .qsx-headcard [id*="usrctrlCustomer"] { font-weight: 700 !important; }

        @media (min-width: 600px) {
            .qtn-app .qsx-headcard .qsx-head-grid { grid-template-columns: minmax(0, 1fr) minmax(0, 1fr); }
        }

        /* Date box: 150px, 26px high like the other textboxes. */
        .qtn-app .qsx-headcard input.txtbox_disable { height: 26px; padding: 0 8px; box-sizing: border-box; }
        .qtn-app .qsx-headcard .qsx-igrp > input[id$="txtDate"] { flex: 0 0 150px; width: 150px !important; }
        .qtn-app .qsx-headcard select[id$="cboBranch"] { width: 220px !important; }
        .qtn-app .qsx-headcard input[id$="btnLoadList"] { width: auto !important; padding: 0 14px !important; }

        /* Rows in both columns line up. */
        .qtn-app .qsx-headcard .qsx-head-grid .qs-form-row { min-height: 42px; align-items: center; }

        .qtn-app .qsx-griderr .error_msg:empty { display: none; }
        .qtn-app .qsx-griderr { text-align: center; }

        /* Available New Part Number popup: centred white card above the page. */
        .qtn-app .ANewPartNo[style*="table-cell"],
        .qtn-app .ANewPartNo[style*="block"] { display: block !important; }
        .qtn-app .ANewPartNo {
            position: fixed !important; left: 50% !important; top: 50% !important;
            transform: translate(-50%, -50%); z-index: 1000 !important;
            max-height: 90vh; overflow-y: auto;
            background: #fff; border-radius: 14px; box-shadow: 0 20px 50px rgba(15, 23, 42, .28);
        }
        .qtn-app .ANewPartNo > table.bor_table { border: none !important; border-radius: 14px; overflow: hidden; }
    </style>
    <div>
        <asp:ScriptManager ID="ScriptManager1" runat="server">
            <Services>
                <asp:ServiceReference Path="~/webservice/CustRateService.asmx"></asp:ServiceReference>
                <asp:ServiceReference Path="~/webservice/SearchList.asmx" />
            </Services>
        </asp:ScriptManager>
        <asp:UpdatePanel ID="UpdatePanelSecond" runat="server" UpdateMode="Conditional" ChildrenAsTriggers="false">
            <ContentTemplate>
                <div id="qsxFitRoot"><div class="qsx-page qtn-app">
                <%-- Blue page header. The action bar (was at the bottom) lives here. --%>
                <div class="qsx-header">
                    <div class="qsx-header__left">
                        <div class="qsx-header__icon">&#128176;</div>
                        <div>
                            <div class="qs-title">Customer Item Rate</div>
                            <div class="qs-subtitle">Maintenance / Transaction Entry</div>
                        </div>
                    </div>
                    <div class="qsx-header__right">
                        <div class="qsx-header__actions">
                            <asp:UpdatePanel ID="UpdatePanelCtrl" runat="server" UpdateMode="conditional">
                                <ContentTemplate>
                                    <usrctrl:AMDVC ID="AMDVC" runat="server"></usrctrl:AMDVC>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </div>
                    </div>
                </div>
                <table border="0" cellpadding="0" cellspacing="0" width="800" align="center" class="bor_table">
                    <tr style="display:none;">
                        <td class="head">Customer Item Rate</td>
                    </tr>
                    <tr>
                        <td>
                            <asp:HiddenField ID="hid_GridFormat" runat="server"></asp:HiddenField>
                            <asp:HiddenField ID="hid_Year" runat="server"></asp:HiddenField>
                            <asp:HiddenField ID="hid_Date" runat="server"></asp:HiddenField>
                            <asp:HiddenField ID="hid_id" runat="server"></asp:HiddenField>
                            <asp:HiddenField ID="hid_CustomerID" runat="server"></asp:HiddenField>
                            <asp:HiddenField ID="hid_CustomerChange" runat="server"></asp:HiddenField>
                            <asp:HiddenField ID="hid_SessionClear" runat="server"></asp:HiddenField>
                            <asp:HiddenField ID="hid_GridFill" runat="server"></asp:HiddenField>
                            <asp:HiddenField ID="hidGID" runat="Server"></asp:HiddenField>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <div class="qs-card qs-gap qsx-headcard qsx-suppcard">
                                <div class="qs-section-hd"><div class="qs-section-hd__dot"></div>Header Details</div>
                                <div class="qs-card__body">
                                <div class="qsx-head-grid">
                                    <!--left-->
                                    <div class="qsx-col">
                                        <div class="qs-form-row">
                                            <div class="qs-form-row__label"><span class="qs-label">Date</span></div>
                                            <div class="qs-form-row__ctrl">
                                                <asp:UpdatePanel ID="UpdatePaneldate" runat="server" UpdateMode="Conditional">
                                                    <ContentTemplate>
                                                        <div class="qsx-igrp">
                                                            <asp:TextBox ID="txtDate" TabIndex="1" runat="server" CssClass="txtbox_disable" BorderWidth="1px" Enabled="false" MaxLength="50"></asp:TextBox>
                                                            <div style="position: relative; display: inline-block;" id="divdt" runat="server">
                                                                <button id="btnDate" class="btn" tabindex="2" type="reset" causesvalidation="false" title="Pick date">&#128197;</button>
                                                            </div>
                                                        </div>
                                                    </ContentTemplate>
                                                </asp:UpdatePanel>
                                            </div>
                                        </div>
                                        <div class="qs-form-row">
                                            <div class="qs-form-row__label"><span class="qs-label">Customer</span></div>
                                            <div class="qs-form-row__ctrl">
                                                <asp:UpdatePanel ID="pnlCust" runat="server" UpdateMode="conditional">
                                                    <ContentTemplate>
                                                        <div class="qsx-igrp">
                                                            <div class="qsx-sl">
                                                                <usrctrl:SearchList ID="usrctrlCustomer" UsrCtrlListWidth="450" runat="server" UsrCtrlWidth="255" MaxLength="50" ListHeight="170" DelayTime="250" ItemSelectedJsFn="fnCustomerselected();" WebFunctionName="GetCustData" WebServiceName="CustRateService" TabIndex="2"></usrctrl:SearchList>
                                                            </div>
                                                            <asp:Button ID="btnSearch" runat="server" CssClass="btn" OnClientClick="fnCustomerSearch(1);" Text="..." TabIndex="0"></asp:Button>
                                                            <asp:Button ID="btnNew" runat="server" CssClass="btn" OnClientClick="fnCustomerSearch(2);" Text="New" TabIndex="0"></asp:Button>
                                                        </div>
                                                    </ContentTemplate>
                                                </asp:UpdatePanel>
                                            </div>
                                        </div>
                                    </div>
                                    <!--end left-->
                                    <!--right-->
                                    <div class="qsx-col">
                                        <div class="qs-form-row">
                                            <div class="qs-form-row__label"><span class="qs-label">Branch</span></div>
                                            <div class="qs-form-row__ctrl">
                                                <div class="qsx-igrp">
                                                    <asp:DropDownList ID="cboBranch" TabIndex="3" runat="server" CssClass="txtbox" Width="195"></asp:DropDownList>
                                                    <asp:Button ID="btnLoadList" TabIndex="4" runat="server" CssClass="btn" Text="Load All" OnClientClick="return fnLoadall();" Width="70"></asp:Button>
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                    <!--end right-->
                                </div><%-- /qsx-head-grid --%>
                                </div>
                            </div><%-- /Header Details --%>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <div class="qsx-griderr">
                                <asp:UpdatePanel ID="pnlErrorLbl" runat="server" UpdateMode="conditional">
                                    <ContentTemplate>
                                        <asp:Label ID="lblGridError" runat="server" CssClass="error_msg"></asp:Label>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </div>
                            <table class="qsx-gridwrap" border="0" cellpadding="0" cellspacing="0" width="800">
                                <tr>
                                    <td>
                                        <div class="qs-card qs-gap">
                                            <div class="qs-section-hd"><div class="qs-section-hd__dot"></div>Item Details</div>
                                            <div class="qs-card__body" id="qsxLineBody" style="padding: 8px; overflow-x: auto; max-width: 100%;">
                                                <usrctrl:GRID ID="THIRDLEVEL" runat="server"></usrctrl:GRID>
                                            </div>
                                        </div>
                                    </td>
                                </tr>
                            </table>
                            <!--Part Number Panel (popup)-->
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
                        </td>
                    </tr>
                </table>
                </div></div><%-- /qsx-page /qsxFitRoot --%>
            </ContentTemplate>
        </asp:UpdatePanel>
        <usrctrl:Color ID="GridColor" runat="server"></usrctrl:Color>
    </div>
</asp:Content>
