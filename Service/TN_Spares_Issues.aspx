<%@ Page Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false"
    CodeFile="TN_Spares_Issues.aspx.vb" Inherits="Service_TN_Spares_Issues" Title="Spare Issues" %>

<%@ Register TagPrefix="usrctrl" TagName="GRID" Src="~/Usr_Ctrl/IdeaGrid_Service.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="AMDVC" Src="~/Usr_Ctrl/usrctrl_GENAMDVC_RightsVer2.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="SearchList" Src="~/Usr_Ctrl/UsrCtrl_SearchListVer2.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="Color" Src="~/Usr_Ctrl/FocusColoring.ascx" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <script language='javascript' src="../js/ideavalidation.js"></script>

    <script language='javascript' src="../js/calendar.js"></script>

    <script language='javascript' src="../js/calendar-en.js"></script>

    <script language='javascript' src="../js/calendar-setup.js"></script>

    <script language='javascript' src="../js/SpareIssue.js?v=1.4"></script>

    <script language='javascript' src="../js/UsrCtrl.js"></script>

    <!-- Redesign: same look as Service/TN_MachineRec_Notes.aspx (blue header with the action
         bar + Last no., Header Details / Spares Issue Details / Remarks cards).
         Original markup: TN_Spares_Issues.aspx.bak_predesign. All control IDs unchanged. -->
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
        .qtn-app .qsx-headcard select[id$="cboIssuedBy"],
        .qtn-app .qsx-headcard select[id$="cboReceivedBy"] { width: 220px !important; }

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
                <asp:ServiceReference Path="~/webservice/SpareIssuesService.asmx" />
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
                        <div class="qsx-header__icon">&#128230;</div>
                        <div>
                            <div class="qs-title">Spare Issues</div>
                            <div class="qs-subtitle">Services / Transaction Entry</div>
                        </div>
                    </div>
                    <div class="qsx-header__right">
                        <asp:Panel ID="pnlAMDVC" runat="server">
                            <div class="qsx-header__actions">
                                <asp:UpdatePanel ID="UpdatePanelCtrl" runat="server" UpdateMode="conditional">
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
                <table class="bor_table" cellspacing="0" cellpadding="0" width="800" align="center"
                    border="0">
                    <tbody>
                        <tr style="display:none;">
                            <td class="head">Spare Issues</td>
                        </tr>
                        <tr>
                            <td>
                                <asp:HiddenField ID="hidSessclr" runat="server"></asp:HiddenField>
                                <asp:HiddenField ID="hidjobno" runat="server"></asp:HiddenField>
                                <asp:HiddenField ID="hidjobid" runat="server"></asp:HiddenField>
                                <asp:HiddenField ID="HidJob_chk" runat="server"></asp:HiddenField>
                                <asp:HiddenField ID="HidJob_chkpop" runat="server"></asp:HiddenField>
                                <asp:HiddenField ID="hidDate" runat="server"></asp:HiddenField>
                                <asp:HiddenField ID="hidGridFormat" runat="server"></asp:HiddenField>
                                <asp:HiddenField ID="hiduomscale" runat="server"></asp:HiddenField>
                                <asp:HiddenField ID="hidyear" runat="server"></asp:HiddenField>
                                <input id="hidspiss" type="hidden" runat="server" />
                                <asp:HiddenField ID="HidPopUp" runat="server" Value="0"></asp:HiddenField>
                                <asp:HiddenField ID="hidGridFill" runat="server"></asp:HiddenField>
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
                                                        <asp:TextBox ID="txtVNo" TabIndex="1" runat="server" Width="75" CssClass="txtbox"
                                                            Enabled="false"></asp:TextBox>
                                                    </div>
                                                </div>
                                                <div class="qs-form-row">
                                                    <div class="qs-form-row__label"><span class="qs-label">Date</span></div>
                                                    <div class="qs-form-row__ctrl">
                                                        <asp:UpdatePanel ID="UpdatePaneldate" runat="server" UpdateMode="Conditional">
                                                            <ContentTemplate>
                                                                <div class="qsx-igrp">
                                                                    <asp:TextBox ID="txtreqdt" TabIndex="2" runat="server" CssClass="txtbox_disable"
                                                                        Enabled="false" MaxLength="50" BorderWidth="1px"></asp:TextBox>
                                                                    <div style="position: relative; display: inline-block;" id="divdt" runat="server">
                                                                        <button id="btnreqdt" class="btn" tabindex="3" type="reset" causesvalidation="false" title="Pick date">&#128197;</button>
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
                                                            <asp:DropDownList ID="cboStockPoint" TabIndex="5" runat="server" Width="237" CssClass="txtbox">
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
                                                                        ListHeight="170" DelayTime="250" ItemSelectedJsFn="fn_ChkJobNo();" WebServiceName="SpareIssuesService"
                                                                        WebFunctionName="GetJobNo"></usrctrl:SearchList>
                                                                    <div id="divjobno" runat="server">
                                                                        <button id="btn_Jobno" class="btn" onclick="fnJobNopopup();" type="submit" causesvalidation="false"
                                                                            tabindex="9">...</button>
                                                                    </div>
                                                                    <asp:HiddenField ID="txt_jobid" runat="server"></asp:HiddenField>
                                                                </div>
                                                                <asp:Label ID="lblmsg" runat="server" CssClass="lbl_red"></asp:Label>
                                                            </div>
                                                        </ContentTemplate>
                                                    </asp:UpdatePanel>
                                                </div>
                                            </div>
                                        </div>
                                        <!--End left-->
                                        <!--Right-->
                                        <div class="qsx-col">
                                            <div class="qs-form-row">
                                                <div class="qs-form-row__label"><span class="qs-label">Reference</span></div>
                                                <div class="qs-form-row__ctrl">
                                                    <asp:TextBox ID="txtReference" TabIndex="4" runat="server" Width="250" CssClass="txtbox"></asp:TextBox>
                                                </div>
                                            </div>
                                            <div class="qs-form-row">
                                                <div class="qs-form-row__label"><span class="qs-label">Issued By</span></div>
                                                <div class="qs-form-row__ctrl">
                                                    <asp:UpdatePanel ID="pnlIssuedBy" runat="server" UpdateMode="conditional">
                                                        <ContentTemplate>
                                                            <asp:DropDownList ID="cboIssuedBy" TabIndex="6" runat="server" CssClass="txtbox">
                                                            </asp:DropDownList>
                                                        </ContentTemplate>
                                                    </asp:UpdatePanel>
                                                </div>
                                            </div>
                                            <div class="qs-form-row">
                                                <div class="qs-form-row__label"><span class="qs-label">Received By</span></div>
                                                <div class="qs-form-row__ctrl">
                                                    <asp:UpdatePanel ID="pnlReceivedBy" runat="server" UpdateMode="conditional">
                                                        <ContentTemplate>
                                                            <asp:DropDownList ID="cboReceivedBy" TabIndex="10" runat="server" CssClass="txtbox">
                                                            </asp:DropDownList>
                                                        </ContentTemplate>
                                                    </asp:UpdatePanel>
                                                </div>
                                            </div>
                                        </div>
                                        <!--End Right-->
                                    </div><%-- /qsx-head-grid --%>
                                    <div class="qsx-jobinfo">
                                        <asp:UpdatePanel ID="pnlnjobbno" runat="server" UpdateMode="Conditional">
                                            <ContentTemplate>
                                                <asp:GridView ID="grdjobdetails" runat="server" AutoGenerateColumns="False" Width="585">
                                                    <Columns>
                                                        <asp:BoundField HeaderText="Customer" ItemStyle-Width="250px" DataField="Customer" ShowHeader="True"></asp:BoundField>
                                                        <asp:BoundField HeaderText="Assessor" ItemStyle-Width="250px" DataField="Assessor" ShowHeader="True"></asp:BoundField>
                                                        <asp:BoundField HeaderText="Job Type" ItemStyle-Width="250px" DataField="JobType" ShowHeader="True"></asp:BoundField>
                                                        <asp:BoundField HeaderText="Machine" ItemStyle-Width="100px" DataField="Machine" ShowHeader="True"></asp:BoundField>
                                                        <asp:BoundField HeaderText="Serial No" ItemStyle-Width="100px" DataField="SerialNo" ShowHeader="True"></asp:BoundField>
                                                        <asp:BoundField HeaderText="Due Date" ItemStyle-Width="150px" DataField="DueDate" ShowHeader="True"></asp:BoundField>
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
                        <!--End top-->
                        <!--middle-->
                        <tr>
                            <td>
                                <!--Part Number Panel (popup)-->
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
                                <!--Part Number Panel-->
                                <table class="qsx-gridwrap" cellspacing="0" cellpadding="0" width="800" border="0">
                                    <tbody>
                                        <tr>
                                            <td>
                                                <div class="qs-card qs-gap">
                                                    <div class="qs-section-hd"><div class="qs-section-hd__dot"></div>Spares Issue Details</div>
                                                    <div class="qs-card__body" id="qsxLineBody" style="padding: 8px; overflow-x: auto; max-width: 100%;">
                                                        <usrctrl:GRID ID="THIRDLEVEL" runat="server"></usrctrl:GRID>
                                                    </div>
                                                </div>
                                            </td>
                                        </tr>
                                    </tbody>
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
                                                    <asp:TextBox ID="txtRemarks" TabIndex="28" runat="server" Width="233" CssClass="txtbox"
                                                        TextMode="MultiLine" Height="40"></asp:TextBox>
                                                </div>
                                            </div>
                                        </div>
                                        <div class="qsx-col"></div>
                                    </div>
                                    </div>
                                </div>
                            </td>
                        </tr>
                        <!--End Bottom-->
                    </tbody>
                </table>
                </div></div><%-- /qsx-page /qsxFitRoot --%>
            </ContentTemplate>
        </asp:UpdatePanel>
        <usrctrl:Color ID="GridColor" runat="server"></usrctrl:Color>
    </div>
</asp:Content>
