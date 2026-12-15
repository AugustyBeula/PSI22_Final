<%@ Page Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false" CodeFile="TN_Job_Card.aspx.vb" Inherits="Service_TN_Job_Card" Title="Job Card" %>

<%@ Register TagPrefix="usrctrl" TagName="TAB" Src="~/Usr_Ctrl/job_tab.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="GRID" Src="~/Usr_Ctrl/IdeaGrid_Service.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="AMDVC" Src="~/Usr_Ctrl/usrctrl_GENAMDVC_RightsVer2.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="SearchList" Src="~/Usr_Ctrl/UsrCtrl_SearchListVer2.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="Color" Src="~/Usr_Ctrl/FocusColoring.ascx" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <script language='javascript' src="../js/calendar.js" type="text/javascript"></script>
    <script language='javascript' src="../js/calendar-en.js" type="text/javascript"></script>
    <script language='javascript' src="../js/calendar-setup.js" type="text/javascript"></script>
    <script language='javascript' src="../js/UsrCtrl.js" type="text/javascript"></script>
    <script language='javascript' src="../js/JobDetails.js?v=1.3" type="text/javascript"></script>

    <!-- Redesign: same look as Service/TN_MachineRec_Notes.aspx (blue header with the action
         bar, Job tabs as pills, Header Details / Complaint / Charges / Remarks cards).
         Original markup: TN_Job_Card.aspx.bak_predesign. All control IDs unchanged. -->
    <link rel="stylesheet" href="../css/quotation-page.css?v=1" />
    <style type="text/css">
        .qtn-app table.bor_table[width="853"] {
            table-layout: fixed; width: 100% !important;
            background: transparent !important; border: none !important;
            box-shadow: none !important;
            -webkit-backdrop-filter: none !important; backdrop-filter: none !important;
        }
        .qtn-app .grd_head, .qtn-app td.grd_head, .qtn-app th.grd_head {
            background: #2563eb !important; background-image: none !important;
        }

        /* Job Detail / Spares Detail / Job Completion tabs (Usr_Ctrl/job_tab.ascx): the
           tab images stay as invisible click targets over a pill drawn by CSS. */
        .qtn-app .qsx-jobtabs { margin: 0 0 12px; }
        .qtn-app .qsx-jobtabs table { width: auto !important; border-collapse: separate; border-spacing: 0; }
        .qtn-app .qsx-jobtabs td { position: relative; padding: 0 8px 0 0 !important; vertical-align: middle; }
        .qtn-app .qsx-jobtabs td::before {
            display: flex; align-items: center; justify-content: center;
            height: 32px; min-width: 130px; padding: 0 18px; box-sizing: border-box;
            border-radius: 16px; border: 1.5px solid #bfd3f6; background: #fff; color: #2563eb;
            font-weight: 600; font-size: 13px; white-space: nowrap;
        }
        .qtn-app .qsx-jobtabs td:nth-child(1)::before { content: "Job Detail"; }
        .qtn-app .qsx-jobtabs td:nth-child(2)::before { content: "Spares Detail"; }
        .qtn-app .qsx-jobtabs td:nth-child(3)::before { content: "Job Completion"; }
        .qtn-app .qsx-jobtabs td:hover::before { background: #eff6ff; }
        .qtn-app .qsx-jobtabs td img {
            position: absolute; left: 0; top: 0; width: calc(100% - 8px) !important; height: 100% !important;
            opacity: 0; cursor: pointer;
        }
        /* Narrower form: the whole page (header, tabs, cards) is capped at 1100px and
           centred, the same on all three Job pages so the tabs don't jump. */
        #qsxFitRoot > .qsx-page.qtn-app { max-width: 1100px !important; margin-left: auto !important; margin-right: auto !important; }

        /* This page's tab. */
        .qtn-app .qsx-jobtabs td:nth-child(1)::before,
        .qtn-app .qsx-jobtabs td:nth-child(1):hover::before { background: #2563eb; border-color: #2563eb; color: #fff; }

        .qtn-app .qsx-headcard { overflow: visible !important; }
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
        .qtn-app .qsx-headcard .qsx-igrp > div[id*="divdt"] { flex: 0 0 auto; }

        @media (min-width: 600px) {
            .qtn-app .qsx-headcard .qsx-head-grid { grid-template-columns: minmax(0, 1fr) minmax(0, 1fr); }
        }

        /* Job No / Date and MRN No / Date rows end where the Customer / Machine boxes end. */
        .qtn-app .qsx-headcard .qsx-col:first-child .qs-form-row__ctrl > input[id$="txtCustomer"],
        .qtn-app .qsx-headcard .qsx-col:first-child .qs-form-row__ctrl > input[id$="txtMachine"] { width: 100% !important; max-width: 450px; }
        .qtn-app .qsx-headcard .qsx-col:first-child .qsx-topgrid {
            grid-template-columns: auto minmax(0, 1fr);
            max-width: calc(var(--qs-col-label) + 8px + 450px);
            border-bottom: none;
        }
        .qtn-app .qsx-headcard .qsx-topgrid > .qs-form-row + .qs-form-row { justify-self: end; grid-template-columns: auto auto; }
        .qtn-app .qsx-headcard .qsx-topgrid > .qs-form-row + .qs-form-row .qsx-igrp { width: auto; }
        .qtn-app .qsx-headcard .qsx-topgrid + .qs-form-row { border-top: 1px solid var(--qs-border-soft); }
        .qtn-app .qsx-headcard input[id$="txtJobNo"],
        .qtn-app .qsx-headcard input[id$="txtMRNNO"] { width: 110px !important; }
        /* Date boxes: one fixed width, 26px high like the other textboxes. */
        .qtn-app .qsx-headcard input.txtbox_disable { height: 26px; padding: 0 8px; box-sizing: border-box; }
        .qtn-app .qsx-headcard .qsx-igrp > input.txtbox_disable { flex: 0 0 150px; width: 150px !important; }

        /* Right column boxes. */
        .qtn-app .qsx-headcard .qs-form-row__ctrl > input[id$="txtReference"] { width: 100% !important; max-width: 450px; }
        .qtn-app .qsx-headcard .qs-form-row__ctrl > select,
        .qtn-app .qsx-headcard .qs-form-row__ctrl > input[id$="txtSerialNo"] { width: 220px !important; }
        .qtn-app .qsx-chargecard .qs-form-row__ctrl > input.txtbox { width: 220px !important; }
        .qtn-app .qsx-chargecard .qs-form-row__ctrl > input[id$="txtTotal"] { font-weight: 700; }

        /* Rows in both columns line up; a blank row keeps Prev Job level with Job Type. */
        .qtn-app .qsx-headcard .qsx-head-grid .qs-form-row:not(.qs-form-row--top) { min-height: 42px; align-items: center; }
        .qtn-app .qsx-headcard .qsx-head-grid .qsx-topgrid { padding-bottom: 0; margin-bottom: 0; }

        /* Radio buttons: box, 0.4em gap, label; 14px between options. */
        .qtn-app .qsx-headcard .lbl_chk { display: inline-flex; align-items: center; margin-right: 14px; vertical-align: middle; }
        .qtn-app .qsx-headcard .lbl_chk > input[type="radio"] { margin: 0 0.4em 0 0; vertical-align: middle; }
        .qtn-app .qsx-headcard .lbl_chk > label { display: inline-flex; align-items: center; line-height: 1; }

        /* Complaint grid (left) and Charges (right) side by side. */
        .qtn-app .qsx-jc-mid { display: grid; grid-template-columns: minmax(0, 1fr) minmax(0, 1fr); gap: 16px; align-items: start; }
        .qtn-app .qsx-jc-mid > .qs-card { margin-top: 0 !important; margin-bottom: 0 !important; }
        @media (max-width: 900px) { .qtn-app .qsx-jc-mid { grid-template-columns: minmax(0, 1fr); } }
        .qtn-app #qsxLineBody { overflow-x: auto; max-width: 100%; }
        .qtn-app #qsxLineBody table { margin: 0 auto; }
        .qtn-app .qsx-jc-mid + .qs-card, .qtn-app .qsx-jc-mid { margin-bottom: 16px; }
        .qtn-app .qsx-remarkscard textarea[id$="txtRemarks"] { width: 100% !important; max-width: 450px; }
    </style>

    <div>
        <asp:ScriptManager ID="ScriptManager1" EnablePartialRendering="true" runat="server">
            <Services>
                <asp:ServiceReference Path="../WebService/JobDService.asmx" />
            </Services>
        </asp:ScriptManager>
        <asp:UpdatePanel ID="UpdatePanelSecond" runat="server" UpdateMode="Conditional" ChildrenAsTriggers="false">
            <ContentTemplate>
                <div id="qsxFitRoot"><div class="qsx-page qtn-app">
                <%-- Blue page header. The action bar (was at the bottom) lives here. --%>
                <div class="qsx-header">
                    <div class="qsx-header__left">
                        <div class="qsx-header__icon">&#128203;</div>
                        <div>
                            <div class="qs-title">Job Card</div>
                            <div class="qs-subtitle">Services / Transaction Entry</div>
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
                <div class="qsx-jobtabs">
                    <usrctrl:TAB ID="TAB" runat="server"></usrctrl:TAB>
                </div>
                <table class="bor_table" cellspacing="0" cellpadding="0" width="853" align="center" border="0">
                    <tbody>
                        <tr style="display:none;">
                            <td class="head">Job Card Details</td>
                        </tr>
                        <tr>
                            <td>
                                <input id="hidmid" type="hidden" runat="server" />
                                <input id="hiddate" type="hidden" runat="server" />
                                <input id="hidid" type="hidden" runat="server" />
                                <input id="hidyear" type="hidden" runat="server" />
                                <input id="hidcid" type="hidden" runat="server" />
                                <asp:HiddenField ID="Hid_Rework" runat="server"></asp:HiddenField>
                                <asp:HiddenField ID="hidqtyoverridable" runat="server"></asp:HiddenField>
                                <asp:HiddenField ID="hidSessclr" runat="server"></asp:HiddenField>
                                <asp:HiddenField ID="hidGID" runat="Server"></asp:HiddenField>
                            </td>
                        </tr>
                        <!--top-->
                        <tr>
                            <td>
                                <div class="qs-card qs-gap qsx-headcard">
                                    <div class="qs-section-hd"><div class="qs-section-hd__dot"></div>Header Details</div>
                                    <div class="qs-card__body">
                                    <div class="qsx-head-grid">
                                        <!--left-->
                                        <div class="qsx-col">
                                            <div class="qsx-topgrid">
                                                <div class="qs-form-row">
                                                    <div class="qs-form-row__label"><span class="qs-label">Job No</span></div>
                                                    <div class="qs-form-row__ctrl">
                                                        <asp:TextBox ID="txtJobNo" TabIndex="1" runat="server" CssClass="txtbox" Width="100"></asp:TextBox>
                                                    </div>
                                                </div>
                                                <div class="qs-form-row">
                                                    <div class="qs-form-row__label"><span class="qs-label">Date</span></div>
                                                    <div class="qs-form-row__ctrl">
                                                        <asp:UpdatePanel ID="UpdatePaneldate" runat="server" UpdateMode="Conditional">
                                                            <ContentTemplate>
                                                                <div class="qsx-igrp">
                                                                    <asp:TextBox ID="txtdate" TabIndex="2" runat="server" CssClass="txtbox_disable" BorderWidth="1px" MaxLength="50" Enabled="false"></asp:TextBox>
                                                                    <div style="position: relative; display: inline-block;" id="divdt" runat="server">
                                                                        <button id="btndate" class="btn" type="reset" causesvalidation="false" title="Pick date">&#128197;</button>
                                                                    </div>
                                                                </div>
                                                            </ContentTemplate>
                                                        </asp:UpdatePanel>
                                                    </div>
                                                </div>
                                            </div>
                                            <div class="qs-form-row">
                                                <div class="qs-form-row__label"><span class="qs-label">Customer</span></div>
                                                <div class="qs-form-row__ctrl">
                                                    <asp:TextBox ID="txtCustomer" TabIndex="4" runat="server" CssClass="txtbox" Width="298"></asp:TextBox>
                                                </div>
                                            </div>
                                            <div class="qsx-topgrid">
                                                <div class="qs-form-row">
                                                    <div class="qs-form-row__label"><span class="qs-label">MRN No</span></div>
                                                    <div class="qs-form-row__ctrl">
                                                        <asp:TextBox ID="txtMRNNO" TabIndex="6" runat="server" CssClass="txtbox" Width="100"></asp:TextBox>
                                                    </div>
                                                </div>
                                                <div class="qs-form-row">
                                                    <div class="qs-form-row__label"><span class="qs-label">Date</span></div>
                                                    <div class="qs-form-row__ctrl">
                                                        <asp:UpdatePanel ID="UpdatePanelMRNDate" runat="server" UpdateMode="Conditional">
                                                            <ContentTemplate>
                                                                <div class="qsx-igrp">
                                                                    <asp:TextBox ID="txtMRNDate" TabIndex="7" runat="server" CssClass="txtbox_disable" BorderWidth="1px" MaxLength="50" Enabled="false"></asp:TextBox>
                                                                    <div style="position: relative; display: inline-block;" id="divdtMRN" runat="server">
                                                                        <button id="btnMRNDate" class="btn" type="reset" causesvalidation="false" title="Pick date">&#128197;</button>
                                                                    </div>
                                                                </div>
                                                            </ContentTemplate>
                                                        </asp:UpdatePanel>
                                                    </div>
                                                </div>
                                            </div>
                                            <div class="qs-form-row">
                                                <div class="qs-form-row__label"><span class="qs-label">Job Type</span></div>
                                                <div class="qs-form-row__ctrl">
                                                    <asp:RadioButton ID="optNew" TabIndex="8" runat="server" CssClass="lbl_chk" GroupName="opt_JobType" Text="New"></asp:RadioButton>
                                                    <asp:RadioButton ID="optRework" TabIndex="9" runat="server" CssClass="lbl_chk" GroupName="opt_JobType" Text="Rework"></asp:RadioButton>
                                                </div>
                                            </div>
                                            <div class="qs-form-row">
                                                <div class="qs-form-row__label"><span class="qs-label">Machine</span></div>
                                                <div class="qs-form-row__ctrl">
                                                    <asp:TextBox ID="txtMachine" TabIndex="11" runat="server" CssClass="txtbox" Width="298" MaxLength="50"></asp:TextBox>
                                                </div>
                                            </div>
                                        </div>
                                        <!--End left-->
                                        <!--right-->
                                        <div class="qsx-col">
                                            <div class="qs-form-row">
                                                <div class="qs-form-row__label"><span class="qs-label">Reference</span></div>
                                                <div class="qs-form-row__ctrl">
                                                    <asp:TextBox ID="txtReference" TabIndex="3" runat="server" CssClass="txtbox_big" Width="250" MaxLength="50"></asp:TextBox>
                                                </div>
                                            </div>
                                            <div class="qs-form-row">
                                                <div class="qs-form-row__label"><span class="qs-label">Assessor</span></div>
                                                <div class="qs-form-row__ctrl">
                                                    <asp:DropDownList ID="cboAssessor" TabIndex="5" runat="server" CssClass="txtbox" Width="154"></asp:DropDownList>
                                                </div>
                                            </div>
                                            <div class="qs-form-row qsx-row-blank"></div>
                                            <div class="qs-form-row">
                                                <div class="qs-form-row__label"><span class="qs-label">Prev Job</span></div>
                                                <div class="qs-form-row__ctrl">
                                                    <asp:DropDownList ID="cboPrevJob" TabIndex="10" runat="server" CssClass="txtbox" Width="154"></asp:DropDownList>
                                                </div>
                                            </div>
                                            <div class="qs-form-row">
                                                <div class="qs-form-row__label"><span class="qs-label">Serial No</span></div>
                                                <div class="qs-form-row__ctrl">
                                                    <asp:TextBox ID="txtSerialNo" TabIndex="12" runat="server" CssClass="txtbox" MaxLength="50"></asp:TextBox>
                                                </div>
                                            </div>
                                        </div>
                                        <!--end right-->
                                    </div><%-- /qsx-head-grid --%>
                                    </div><%-- /qs-card__body --%>
                                </div><%-- /qs-card Header Details --%>
                            </td>
                        </tr>
                        <!--Endtop-->
                        <!--middle-->
                        <tr>
                            <td>
                                <div class="qsx-jc-mid">
                                    <div class="qs-card">
                                        <div class="qs-section-hd"><div class="qs-section-hd__dot"></div>Complaint Details</div>
                                        <div class="qs-card__body" id="qsxLineBody" style="padding: 8px;">
                                            <usrctrl:GRID ID="THIRDLEVEL" runat="server"></usrctrl:GRID>
                                        </div>
                                    </div>
                                    <div class="qs-card qsx-headcard qsx-chargecard">
                                        <div class="qs-section-hd"><div class="qs-section-hd__dot"></div>Charges &amp; Delivery</div>
                                        <div class="qs-card__body">
                                            <div class="qs-form-row">
                                                <div class="qs-form-row__label"><span class="qs-label">Spares</span></div>
                                                <div class="qs-form-row__ctrl">
                                                    <asp:TextBox ID="txtSpares" TabIndex="23" onkeypress="return PrecessKeyDecimal(this,event);" runat="server" CssClass="txtbox" MaxLength="8"></asp:TextBox>
                                                </div>
                                            </div>
                                            <div class="qs-form-row">
                                                <div class="qs-form-row__label"><span class="qs-label">Service</span></div>
                                                <div class="qs-form-row__ctrl">
                                                    <asp:TextBox ID="txtService" TabIndex="24" onkeypress="return PrecessKeyDecimal(this,event);" runat="server" CssClass="txtbox" MaxLength="8"></asp:TextBox>
                                                </div>
                                            </div>
                                            <div class="qs-form-row">
                                                <div class="qs-form-row__label"><span class="qs-label">Total</span></div>
                                                <div class="qs-form-row__ctrl">
                                                    <asp:TextBox ID="txtTotal" TabIndex="25" runat="server" CssClass="txtbox"></asp:TextBox>
                                                </div>
                                            </div>
                                            <div class="qs-form-row">
                                                <div class="qs-form-row__label"><span class="qs-label">Due Date</span></div>
                                                <div class="qs-form-row__ctrl">
                                                    <asp:UpdatePanel ID="UpdatePanelDueDate" runat="server" UpdateMode="Conditional">
                                                        <ContentTemplate>
                                                            <div class="qsx-igrp">
                                                                <asp:TextBox ID="txtDueDate" TabIndex="26" runat="server" Width="150" CssClass="txtbox_disable" BorderWidth="1px" MaxLength="50" Enabled="false"></asp:TextBox>
                                                                <div style="position: relative; display: inline-block;" id="divdtDUE" runat="server">
                                                                    <button id="btnDueDate" class="btn" type="reset" causesvalidation="false" title="Pick date">&#128197;</button>
                                                                </div>
                                                            </div>
                                                        </ContentTemplate>
                                                    </asp:UpdatePanel>
                                                </div>
                                            </div>
                                            <div class="qs-form-row">
                                                <div class="qs-form-row__label"><span class="qs-label">Security</span></div>
                                                <div class="qs-form-row__ctrl">
                                                    <asp:TextBox ID="txtSecurity" TabIndex="27" runat="Server" CssClass="txtbox"></asp:TextBox>
                                                </div>
                                            </div>
                                            <div class="qs-form-row">
                                                <div class="qs-form-row__label"><span class="qs-label">In Pass No</span></div>
                                                <div class="qs-form-row__ctrl">
                                                    <asp:TextBox ID="txtInPassNo" TabIndex="28" runat="server" CssClass="txtbox"></asp:TextBox>
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                </div>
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
                                                    <asp:TextBox ID="txtRemarks" TabIndex="29" runat="server" CssClass="txtbox" Width="299" Height="40" TextMode="MultiLine"></asp:TextBox>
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
                    </tbody>
                </table>
                </div></div><%-- /qsx-page /qsxFitRoot --%>
            </ContentTemplate>
        </asp:UpdatePanel>
        <usrctrl:Color ID="GridColor" runat="server"></usrctrl:Color>
    </div>
</asp:Content>
