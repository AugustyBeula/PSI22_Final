<%@ Page Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false"
    CodeFile="TN_Spares_Return.aspx.vb" Inherits="Service_TN_Spares_Return" Title="Spares Return" %>

<%@ Register TagPrefix="usrctrl" TagName="GRID" Src="~/Usr_Ctrl/IdeaGrid_Service.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="AMDVC" Src="~/Usr_Ctrl/usrctrl_GENAMDVC_RightsVer2.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="SearchList" Src="~/Usr_Ctrl/UsrCtrl_SearchListVer2.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="Color" Src="~/Usr_Ctrl/FocusColoring.ascx" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <script language='javascript' src="../js/ideavalidation.js"></script>

    <script language='javascript' src="../js/calendar.js"></script>

    <script language='javascript' src="../js/calendar-en.js"></script>

    <script language='javascript' src="../js/calendar-setup.js"></script>

    <script language='javascript' src="../js/SpareReturn.js?v=1.4"></script>

    <script language='javascript' src="../js/UsrCtrl.js"></script>

    <!-- Redesign: same look as Service/TN_Spares_Issues.aspx (blue header with the action
         bar + Last no., Header Details / Spares Return Details / Remarks cards).
         Original markup: TN_Spares_Return.aspx.bak_predesign. All control IDs unchanged. -->
    <link rel="stylesheet" href="../css/quotation-page.css?v=1" />
    <style type="text/css">
        /* Same 1100px centred width as Spares Details. */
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

        /* Job No suggestion list hangs out over the Line Items card
           (psi-redesign.css lifts that card to z-index 30). */
        .qtn-app .qsx-headcard { overflow: visible !important; }
        .qtn-app .qsx-headcard.qsx-suppcard { position: relative; z-index: 40 !important; }
        .qtn-app .qsx-headcard .qs-card__body { overflow: visible !important; }
        .qtn-app .qsx-headcard > .qs-section-hd { border-radius: var(--qs-r, 14px) var(--qs-r, 14px) 0 0; }

        /* Overflow guard at higher browser zoom. */
        .qtn-app .qsx-headcard .qsx-col,
        .qtn-app .qsx-headcard .qs-form-row__ctrl,
        .qtn-app .qsx-headcard .qsx-igrp { min-width: 0; }
        .qtn-app .qsx-headcard .qs-form-row__ctrl select,
        .qtn-app .qsx-headcard .qs-form-row__ctrl input,
        .qtn-app .qsx-headcard .qs-form-row__ctrl textarea { max-width: 100%; box-sizing: border-box; }
        .qtn-app .qsx-headcard .qsx-igrp { flex-wrap: nowrap; }
        .qtn-app .qsx-headcard .qsx-igrp > .btn,
        .qtn-app .qsx-headcard .qsx-igrp .btn,
        .qtn-app .qsx-headcard .qsx-igrp > div[id*="divdt"],
        .qtn-app .qsx-headcard .qsx-igrp > div[id$="divjobno"] { flex: 0 0 auto; }

        @media (min-width: 600px) {
            .qtn-app .qsx-headcard .qsx-head-grid { grid-template-columns: minmax(0, 1fr) minmax(0, 1fr); }
        }

        /* V.No / Date row ends where the Stock Point box ends. */
        .qtn-app .qsx-headcard .qsx-col:first-child .qsx-topgrid {
            grid-template-columns: auto minmax(0, 1fr);
            max-width: calc(var(--qs-col-label) + 8px + 300px);
            border-bottom: none;
        }
        .qtn-app .qsx-headcard .qsx-topgrid > .qs-form-row + .qs-form-row { justify-self: end; grid-template-columns: auto auto; }
        .qtn-app .qsx-headcard .qsx-topgrid > .qs-form-row + .qs-form-row .qsx-igrp { width: auto; }
        .qtn-app .qsx-headcard .qsx-col:first-child .qsx-topgrid + .qs-form-row { border-top: 1px solid var(--qs-border-soft); }
        .qtn-app .qsx-headcard input[id$="txtVNo"] { width: 90px !important; }
        .qtn-app .qsx-headcard select[id$="cboStockPoint"] { width: 300px !important; }
        /* Date box: 150px, 26px high like the other textboxes. */
        .qtn-app .qsx-headcard input.txtbox_disable { height: 26px; padding: 0 8px; box-sizing: border-box; }
        .qtn-app .qsx-headcard .qsx-igrp > input[id$="txtreqdt"] { flex: 0 0 150px; width: 150px !important; }
        /* Job No search box + … button; "not found" message under it. */
        .qtn-app .qsx-headcard .qsx-jobno { display: flex; flex-direction: column; gap: 4px; }
        .qtn-app .qsx-headcard .qsx-jobno .lbl_red:empty { display: none; }

        /* Right column boxes. */
        .qtn-app .qsx-headcard .qs-form-row__ctrl > input[id$="txtReference"] { width: 100% !important; max-width: 400px; }
        .qtn-app .qsx-headcard select[id$="cboReceivedBy"],
        .qtn-app .qsx-headcard select[id$="cboReturnedBy"] { width: 220px !important; }

        /* Rows in both columns line up. */
        .qtn-app .qsx-headcard .qsx-head-grid .qs-form-row:not(.qs-form-row--top) { min-height: 42px; align-items: center; }
        .qtn-app .qsx-headcard .qsx-head-grid .qsx-topgrid { padding-bottom: 0; margin-bottom: 0; }

        /* Job details (shown after a Job No is picked): centred under the header fields. */
        .qtn-app .qsx-jobinfo { display: flex; justify-content: center; }
        .qtn-app .qsx-jobinfo table[id$="grdjobdetails"] {
            width: 100% !important; margin-top: 12px; font-size: 13px;
            border-collapse: separate !important; border-spacing: 0; border: 1px solid #d6e2ee !important;
            border-radius: 8px; overflow: hidden;
        }
        .qtn-app .qsx-jobinfo table[id$="grdjobdetails"] th,
        .qtn-app .qsx-jobinfo table[id$="grdjobdetails"] tr.grd_head td {
            background: #2f5f8a !important; color: #fff !important; font-weight: 600;
            padding: 7px 10px !important; border: none !important; white-space: nowrap;
        }
        .qtn-app .qsx-jobinfo table[id$="grdjobdetails"] td {
            padding: 6px 10px !important; border: none !important; border-top: 1px solid #e6eef6 !important;
            background: #fff !important; color: #1d3b5a !important;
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

        /* Part Number box + ".." button in the grid entry row: same line, same height. */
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

        .qtn-app .qsx-remarkscard textarea[id$="txtRemarks"] { width: 100% !important; max-width: 450px; }
    </style>

    <div>
        <asp:ScriptManager ID="ScriptManager1" EnablePartialRendering="true" runat="server">
            <Services>
                <asp:ServiceReference Path="~/webservice/SpareReturnService.asmx" />
                <asp:ServiceReference Path="../WebService/SearchList.asmx"></asp:ServiceReference>
            </Services>
        </asp:ScriptManager>
        <asp:UpdatePanel ID="UpdatePanelSecond" runat="server" UpdateMode="Conditional" ChildrenAsTriggers="false">
            <ContentTemplate>
                <div id="qsxFitRoot"><div class="qsx-page qtn-app">
                <%-- Blue page header. The action bar and Last number (were at the bottom /
                     top-left) live here. --%>
                <div class="qsx-header">
                    <div class="qsx-header__left">
                        <div class="qsx-header__icon">&#8617;</div>
                        <div>
                            <div class="qs-title">Spares Return</div>
                            <div class="qs-subtitle">Services / Transaction Entry</div>
                        </div>
                    </div>
                    <div class="qsx-header__right">
                        <asp:Panel ID="pnlAMDVC" runat="server">
                            <div class="qsx-header__actions">
                                <asp:UpdatePanel ID="UpdatePanelCtrl" runat="server">
                                    <ContentTemplate>
                                        <usrctrl:AMDVC ID="AMDVC" runat="server"></usrctrl:AMDVC>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </div>
                        </asp:Panel>
                        <span class="qsx-lastno" title="Last voucher number">
                            Last:&nbsp;
                            <asp:UpdatePanel ID="pnlLastVoucherNo" runat="server" UpdateMode="conditional">
                                <ContentTemplate>
                                    <asp:Label ID="lblLastVoucherNo" runat="server" Text="12" CssClass="lbl_invoice"></asp:Label>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </span>
                    </div>
                </div>
                <table border="0" cellpadding="0" cellspacing="0" width="800" align="center" class="bor_table">
                    <tr style="display:none;">
                        <td class="head">Spares Return</td>
                    </tr>
                    <tr>
                        <td>
                            <asp:HiddenField ID="hidSessclr" runat="server"></asp:HiddenField>
                            <asp:HiddenField ID="hidjobno" runat="server"></asp:HiddenField>
                            <asp:HiddenField ID="hidStockPoint" runat="server"></asp:HiddenField>
                            <asp:HiddenField ID="hidGridFill" runat="server"></asp:HiddenField>
                            <asp:HiddenField ID="txtjobid" runat="server"></asp:HiddenField>
                            <asp:HiddenField ID="HidJob_chk" runat="server"></asp:HiddenField>
                            <asp:HiddenField ID="HidJob_chkpop" runat="server"></asp:HiddenField>
                            <asp:HiddenField ID="hidDate" runat="server"></asp:HiddenField>
                            <asp:HiddenField ID="hidGridFormat" runat="server"></asp:HiddenField>
                            <asp:HiddenField ID="hiduomscale" runat="server"></asp:HiddenField>
                            <asp:HiddenField ID="hidyear" runat="server"></asp:HiddenField>
                            <asp:HiddenField ID="HidPopUp" runat="server" Value="0"></asp:HiddenField>
                            <input id="hidsprtn" type="hidden" runat="server" />
                            <asp:HiddenField ID="hidGID" runat="Server"></asp:HiddenField>
                        </td>
                    </tr>
                    <!--top-->
                    <tr>
                        <td>
                            <div class="qs-card qs-gap qsx-headcard qsx-suppcard">
                                <div class="qs-section-hd"><div class="qs-section-hd__dot"></div>Header Details</div>
                                <div class="qs-card__body">
                                <div class="qsx-head-grid">
                                    <!--Left-->
                                    <div class="qsx-col">
                                        <div class="qsx-topgrid">
                                            <div class="qs-form-row">
                                                <div class="qs-form-row__label"><span class="qs-label">V.No</span></div>
                                                <div class="qs-form-row__ctrl">
                                                    <asp:TextBox ID="txtVNo" runat="server" Enabled="false" CssClass="txtbox_no" TabIndex="1"></asp:TextBox>
                                                </div>
                                            </div>
                                            <div class="qs-form-row">
                                                <div class="qs-form-row__label"><span class="qs-label">Date</span></div>
                                                <div class="qs-form-row__ctrl">
                                                    <asp:UpdatePanel ID="UpdatePaneldate" runat="server" UpdateMode="Conditional">
                                                        <ContentTemplate>
                                                            <div class="qsx-igrp">
                                                                <asp:TextBox ID="txtreqdt" runat="server" CssClass="txtbox_disable" BorderWidth="1px"
                                                                    MaxLength="50" Enabled="false" TabIndex="2"></asp:TextBox>
                                                                <div style="position: relative; display: inline-block;" id="divdt" runat="server">
                                                                    <button id="btnreqdt" class="btn" type="reset" causesvalidation="false" tabindex="3" title="Pick date">&#128197;</button>
                                                                </div>
                                                            </div>
                                                        </ContentTemplate>
                                                    </asp:UpdatePanel>
                                                </div>
                                            </div>
                                        </div>
                                        <div class="qs-form-row">
                                            <div class="qs-form-row__label"><span class="qs-label">Stock Point</span></div>
                                            <div class="qs-form-row__ctrl">
                                                <asp:UpdatePanel ID="pnlstockpoint" runat="server" UpdateMode="conditional">
                                                    <ContentTemplate>
                                                        <asp:DropDownList ID="cboStockPoint" runat="server" CssClass="txtbox" TabIndex="5"
                                                            Width="237">
                                                        </asp:DropDownList>
                                                    </ContentTemplate>
                                                </asp:UpdatePanel>
                                            </div>
                                        </div>
                                        <div class="qs-form-row">
                                            <div class="qs-form-row__label"><span class="qs-label">Job No</span></div>
                                            <div class="qs-form-row__ctrl">
                                                <asp:UpdatePanel ID="UpdatePaneljobno" runat="server" UpdateMode="Conditional">
                                                    <ContentTemplate>
                                                        <div class="qsx-jobno">
                                                            <div class="qsx-igrp">
                                                                <usrctrl:SearchList ID="txtJobNo" TabIndex="7" runat="server" MaxLength="50" UsrCtrlWidth="120"
                                                                    ListHeight="170" DelayTime="250" ItemSelectedJsFn="fn_ChkJobNo();" WebServiceName="SpareReturnService"
                                                                    WebFunctionName="GetJobNo"></usrctrl:SearchList>
                                                                <div id="divjobno" runat="server">
                                                                    <button id="BUTTON1" class="btn" onclick="fnJobNopopup();" type="button" causesvalidation="false"
                                                                        tabindex="9">...</button>
                                                                </div>
                                                                <asp:HiddenField ID="hidjobid" runat="server"></asp:HiddenField>
                                                            </div>
                                                            <asp:Label ID="lblmsg" runat="server" CssClass="lbl_red"></asp:Label>
                                                        </div>
                                                    </ContentTemplate>
                                                </asp:UpdatePanel>
                                            </div>
                                        </div>
                                    </div>
                                    <!--End Left-->
                                    <!--Right-->
                                    <div class="qsx-col">
                                        <div class="qs-form-row">
                                            <div class="qs-form-row__label"><span class="qs-label">Reference</span></div>
                                            <div class="qs-form-row__ctrl">
                                                <asp:TextBox ID="txtReference" runat="server" CssClass="txtbox" TabIndex="4" Width="250"></asp:TextBox>
                                            </div>
                                        </div>
                                        <div class="qs-form-row">
                                            <div class="qs-form-row__label"><span class="qs-label">Received By</span></div>
                                            <div class="qs-form-row__ctrl">
                                                <asp:UpdatePanel ID="pnReceivedBy" runat="server" UpdateMode="conditional">
                                                    <ContentTemplate>
                                                        <asp:DropDownList ID="cboReceivedBy" runat="server" CssClass="txtbox" TabIndex="6">
                                                        </asp:DropDownList>
                                                    </ContentTemplate>
                                                </asp:UpdatePanel>
                                            </div>
                                        </div>
                                        <div class="qs-form-row">
                                            <div class="qs-form-row__label"><span class="qs-label">Returned By</span></div>
                                            <div class="qs-form-row__ctrl">
                                                <asp:UpdatePanel ID="pnlReturnedBy" runat="server" UpdateMode="conditional">
                                                    <ContentTemplate>
                                                        <asp:DropDownList ID="cboReturnedBy" runat="server" CssClass="txtbox" TabIndex="10">
                                                        </asp:DropDownList>
                                                    </ContentTemplate>
                                                </asp:UpdatePanel>
                                            </div>
                                        </div>
                                    </div>
                                    <!--End Right-->
                                </div><%-- /qsx-head-grid --%>
                                <div class="qsx-jobinfo">
                                    <asp:UpdatePanel ID="pnlnjobbno" runat="server" UpdateMode="conditional">
                                        <ContentTemplate>
                                            <asp:GridView ID="grdjobdetails" runat="server" AutoGenerateColumns="False" Width="585">
                                                <Columns>
                                                    <asp:BoundField HeaderText="Customer" DataField="Customer" ShowHeader="True"></asp:BoundField>
                                                    <asp:BoundField HeaderText="Assessor" DataField="Assessor" ShowHeader="True"></asp:BoundField>
                                                    <asp:BoundField HeaderText="Job Type" DataField="JobType" ShowHeader="True"></asp:BoundField>
                                                    <asp:BoundField HeaderText="Machine" DataField="Machine" ShowHeader="True"></asp:BoundField>
                                                    <asp:BoundField HeaderText="Serial No" DataField="SerialNo" ShowHeader="True"></asp:BoundField>
                                                    <asp:BoundField HeaderText="Due Date" DataField="DueDate" ShowHeader="True"></asp:BoundField>
                                                </Columns>
                                                <RowStyle CssClass="grd_content"></RowStyle>
                                                <HeaderStyle CssClass="grd_head"></HeaderStyle>
                                                <AlternatingRowStyle CssClass="grd_altcolrs"></AlternatingRowStyle>
                                            </asp:GridView>
                                        </ContentTemplate>
                                    </asp:UpdatePanel>
                                </div>
                                </div><%-- /qs-card__body --%>
                            </div><%-- /qs-card Header Details --%>
                        </td>
                    </tr>
                    <!--end top-->
                    <!--middle-->
                    <tr>
                        <td>
                            <table class="qsx-gridwrap" border="0" cellpadding="0" cellspacing="0" width="800">
                                <tr>
                                    <td>
                                        <div class="qs-card qs-gap">
                                            <div class="qs-section-hd"><div class="qs-section-hd__dot"></div>Spares Return Details</div>
                                            <div class="qs-card__body" id="qsxLineBody" style="padding: 8px; overflow-x: auto; max-width: 100%;">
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
                            <div class="qs-card qs-gap qsx-headcard qsx-remarkscard">
                                <div class="qs-section-hd"><div class="qs-section-hd__dot"></div>Remarks</div>
                                <div class="qs-card__body">
                                <div class="qsx-head-grid">
                                    <div class="qsx-col">
                                        <div class="qs-form-row qs-form-row--top">
                                            <div class="qs-form-row__label"><span class="qs-label">Remarks</span></div>
                                            <div class="qs-form-row__ctrl">
                                                <asp:TextBox ID="txtRemarks" runat="server" CssClass="txtbox" Height="40" TextMode="MultiLine"
                                                    Width="232" TabIndex="28"></asp:TextBox>
                                            </div>
                                        </div>
                                    </div>
                                    <div class="qsx-col"></div>
                                </div>
                                </div>
                            </div>
                        </td>
                    </tr>
                    <!--end bottom-->
                </table>
                </div></div><%-- /qsx-page /qsxFitRoot --%>
            </ContentTemplate>
        </asp:UpdatePanel>
        <usrctrl:Color ID="GridColor" runat="server"></usrctrl:Color>
    </div>
</asp:Content>
