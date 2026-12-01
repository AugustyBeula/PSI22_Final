<%@ Page Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="true"
    CodeFile="AM_AuditingFacility.aspx.vb" Inherits="Admin_AM_AuditingFacility" Title="Audit" %>

<%@ Register TagPrefix="usrctrl" TagName="SearchList" Src="~/Usr_Ctrl/UsrCtrl_SearchListVer2.ascx" %>
<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dxtc" %>
<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dxwgv" %>

<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dxe" %>
<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dxw" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <script type="text/javascript">

        function InvokePop(RefId) {
            
            //window.showModalDialog("../FA/TN_Voucher.aspx?id=12974&FA_VFlag=1");
            //window.open("../FA/TN_Voucher.aspx?id=12974&FA_VFlag=1", "_blank", "toolbar=no, scrollbars=yes, resizable=yes, top=200, left=500, width=800, height=600");
            //window.open("../admin/Popupimages.aspx?TransModID=ModuleID^150&TransRefID=12974&TransRef=Voucher No^78&TransDesp=Voucher Type^sales", "_blank", "toolbar=no, scrollbars=yes, resizable=yes, top=200, left=500, width=800, height=600");
            var newwindow = window.open("../admin/Popupimages.aspx?TransModID=ModuleID^150&TransRefID=" + RefId, "", "toolbar=no, scrollbars=yes, resizable=yes, top=200, left=500, width=830, height=600");

            //window.showModalDialog("../admin/Popupimages.aspx?TransModID=ModuleID^150&TransRefID=" + RefId, "#1", "toolbar=no, scrollbars=yes, resizable=yes, top=200, left=500, width=800, height=600");

            return false;
        }

        function OnAuditorCheckedChanged(s, e, index) {
            

            if (s.GetChecked() == true) {

                ASPxClientControl.GetControlCollection().GetByName("txtRemarks" + index).SetEnabled(true);
                ASPxClientControl.GetControlCollection().GetByName("txtRemarks" + index).GetMainElement().style.borderColor = "black";

                if (ASPxClientControl.GetControlCollection().GetByName("chkReview" + index).GetChecked() == true) {
                    ASPxClientControl.GetControlCollection().GetByName("chkReview" + index).SetChecked(false);
                    ASPxClientControl.GetControlCollection().GetByName("txtReviewRemarks" + index).SetEnabled(false);
                    ASPxClientControl.GetControlCollection().GetByName("txtReviewRemarks" + index).GetMainElement().style.borderColor = "#c2c2c2";
                }
            }
            else {
                //grdhiddenField.Set(index.toString(), [false]);
                //var arr = grdhiddenField.Get(index);

                ASPxClientControl.GetControlCollection().GetByName("txtRemarks" + index).SetEnabled(false);
                ASPxClientControl.GetControlCollection().GetByName("txtRemarks" + index).GetMainElement().style.borderColor = "#c2c2c2";
            }

            ASPxClientControl.GetControlCollection().GetByName("txtSaveFlag" + index).SetText(1);

               //if (ASPxClientControl.GetControlCollection().GetByName("txtAuditSaveFlag" + index).GetText() == "0") {
               //     ASPxClientControl.GetControlCollection().GetByName("txtAuditSaveFlag" + index).SetText(1);

               //     //if (ASPxClientControl.GetControlCollection().GetByName("chkReview" + index).GetChecked() == true) {
               //     //ASPxClientControl.GetControlCollection().GetByName("txtReviewSaveFlag" + index).SetText(1);
               //    //}

               //     if (ASPxClientControl.GetControlCollection().GetByName("chkReview" + index).GetChecked() == true) {
               //         if (ASPxClientControl.GetControlCollection().GetByName("txtReviewRemarksSaveFlag" + index).GetText() == "0") {
               //             ASPxClientControl.GetControlCollection().GetByName("txtReviewSaveFlag" + index).SetText(0);
               //         }
               //         else {
               //             ASPxClientControl.GetControlCollection().GetByName("txtReviewSaveFlag" + index).SetText(1);
               //         }
               //     }

               // }
               //else {
               //    if (ASPxClientControl.GetControlCollection().GetByName("txtAuditRemarksSaveFlag" + index).GetText() == "0")
               //    {
               //        ASPxClientControl.GetControlCollection().GetByName("txtAuditSaveFlag" + index).SetText(0);
               //    }
               //    else
               //    {
               //        ASPxClientControl.GetControlCollection().GetByName("txtAuditSaveFlag" + index).SetText(1);
               //    }
            //  }

            //if (ASPxClientControl.GetControlCollection().GetByName("txtAuditSaveFlag" + index).GetText() == "0")
            //    ASPxClientControl.GetControlCollection().GetByName("txtAuditSaveFlag" + index).SetText(1);
            //else
            //    if (ASPxClientControl.GetControlCollection().GetByName("txtAuditRemarksSaveFlag" + index).GetText() == "1" && ASPxClientControl.GetControlCollection().GetByName("txtReviewSaveFlag" + index).GetText() == "1") {
            //        ASPxClientControl.GetControlCollection().GetByName("txtAuditSaveFlag" + index).SetText(1);
            //    }

            //if (ASPxClientControl.GetControlCollection().GetByName("chkReview" + index).GetChecked() == true)
            //    if (ASPxClientControl.GetControlCollection().GetByName("txtReviewRemarksSaveFlag" + index).GetText() == "1" && ASPxClientControl.GetControlCollection().GetByName("txtReviewSaveFlag" + index).GetText() == "1")
            //        ASPxClientControl.GetControlCollection().GetByName("txtReviewSaveFlag" + index).SetText(1);
            //    else
            //        ASPxClientControl.GetControlCollection().GetByName("txtReviewSaveFlag" + index).SetText(0);

            //ASPxClientControl.GetControlCollection().GetByName("txtAuditSaveFlag" + index).SetText(1);

            //if (ASPxClientControl.GetControlCollection().GetByName("txtReviewSaveFlag" + index).GetText() == "0")
            //{
            //    ASPxClientControl.GetControlCollection().GetByName("txtReviewSaveFlag" + index).SetText(1);
            //}
            //else
            //{
            //    ASPxClientControl.GetControlCollection().GetByName("txtReviewSaveFlag" + index).SetText(0);
            //}
            
            //if (ASPxClientControl.GetControlCollection().GetByName("txtAuditRemarksSaveFlag" + index).GetText() == "1" && ASPxClientControl.GetControlCollection().GetByName("txtAuditSaveFlag" + index).GetText() == "1") {
            //    ASPxClientControl.GetControlCollection().GetByName("txtAuditSaveFlag" + index).SetText(1);
            //}
            //else {
            //    ASPxClientControl.GetControlCollection().GetByName("txtAuditSaveFlag" + index).SetText(0);
            //}

        }

        function OnReviewCheckedChanged(s, e, index) {
            

            if (s.GetChecked() == true) {

                ASPxClientControl.GetControlCollection().GetByName("txtReviewRemarks" + index).SetEnabled(true);
                ASPxClientControl.GetControlCollection().GetByName("txtReviewRemarks" + index).GetMainElement().style.borderColor = "black";

                if (ASPxClientControl.GetControlCollection().GetByName("chkaudited" + index).GetChecked() == true) {
                    ASPxClientControl.GetControlCollection().GetByName("chkaudited" + index).SetChecked(false);
                    ASPxClientControl.GetControlCollection().GetByName("txtRemarks" + index).SetEnabled(false);
                    ASPxClientControl.GetControlCollection().GetByName("txtRemarks" + index).GetMainElement().style.borderColor = "#c2c2c2";
                }
            }
            else {
                ASPxClientControl.GetControlCollection().GetByName("txtReviewRemarks" + index).SetEnabled(false);
                ASPxClientControl.GetControlCollection().GetByName("txtReviewRemarks" + index).GetMainElement().style.borderColor = "#c2c2c2";
            }
            ASPxClientControl.GetControlCollection().GetByName("txtSaveFlag" + index).SetText(1);
            //if (ASPxClientControl.GetControlCollection().GetByName("txtReviewSaveFlag" + index).GetText() == "0") {
            //    ASPxClientControl.GetControlCollection().GetByName("txtReviewSaveFlag" + index).SetText(1);

            //    //if (ASPxClientControl.GetControlCollection().GetByName("chkaudited" + index).GetChecked() == true) {
            //    //    ASPxClientControl.GetControlCollection().GetByName("txtAuditSaveFlag" + index).SetText(1);
            //    //}

            //    if (ASPxClientControl.GetControlCollection().GetByName("chkaudited" + index).GetChecked() == true) {
            //        if (ASPxClientControl.GetControlCollection().GetByName("txtAuditRemarksSaveFlag" + index).GetText() == "0") {
            //            ASPxClientControl.GetControlCollection().GetByName("txtAuditSaveFlag" + index).SetText(0);
            //        }
            //        else {
            //            ASPxClientControl.GetControlCollection().GetByName("txtAuditSaveFlag" + index).SetText(1);
            //        }
            //    }
            //}
            //else {
            //    if (ASPxClientControl.GetControlCollection().GetByName("txtReviewRemarksSaveFlag" + index).GetText() == "0") {
            //        ASPxClientControl.GetControlCollection().GetByName("txtReviewSaveFlag" + index).SetText(0);
            //    }
            //    else
            //    {
            //        ASPxClientControl.GetControlCollection().GetByName("txtReviewSaveFlag" + index).SetText(1);
            //    }
            //}

            //if (ASPxClientControl.GetControlCollection().GetByName("txtReviewSaveFlag" + index).GetText() == "0")
            //{
            //    if (ASPxClientControl.GetControlCollection().GetByName("chkaudited" + index).GetChecked() == true)
            //    {
            //        if (ASPxClientControl.GetControlCollection().GetByName("txtAuditRemarksSaveFlag" + index).GetText() == "1" && ASPxClientControl.GetControlCollection().GetByName("txtAuditSaveFlag" + index).GetText() == "1")
            //            ASPxClientControl.GetControlCollection().GetByName("txtAuditSaveFlag" + index).SetText(1);
            //        else
            //            ASPxClientControl.GetControlCollection().GetByName("txtAuditSaveFlag" + index).SetText(0);
            //    }
            //    else
            //    {
            //        ASPxClientControl.GetControlCollection().GetByName("txtReviewSaveFlag" + index).SetText(1);
            //    }
            //}
            //else
            //{
            //    if (ASPxClientControl.GetControlCollection().GetByName("txtReviewRemarksSaveFlag" + index).GetText() == "1" && ASPxClientControl.GetControlCollection().GetByName("txtReviewSaveFlag" + index).GetText() == "1") {
            //        ASPxClientControl.GetControlCollection().GetByName("txtReviewSaveFlag" + index).SetText(1);
            //    }
            //}
                

            //if (ASPxClientControl.GetControlCollection().GetByName("chkaudited" + index).GetChecked() == true)
            //    if (ASPxClientControl.GetControlCollection().GetByName("txtAuditRemarksSaveFlag" + index).GetText() == "1" && ASPxClientControl.GetControlCollection().GetByName("txtAuditSaveFlag" + index).GetText() == "1")
            //        ASPxClientControl.GetControlCollection().GetByName("txtAuditSaveFlag" + index).SetText(1);
            //    else
            //        ASPxClientControl.GetControlCollection().GetByName("txtAuditSaveFlag" + index).SetText(0);

                //ASPxClientControl.GetControlCollection().GetByName("txtReviewSaveFlag" + index).SetText(1);

            
            //else {
            //    ASPxClientControl.GetControlCollection().GetByName("txtReviewSaveFlag" + index).SetText(0);
            //}

        }

        function OnAuditorRemarksTextChanged(s, e, index) {
            
            ASPxClientControl.GetControlCollection().GetByName("txtSaveFlag" + index).SetText(1);
        }

        function OnReviewRemarksTextChanged(s, e, index) {
            
            ASPxClientControl.GetControlCollection().GetByName("txtSaveFlag" + index).SetText(1);
        }

    </script>



    <script language='javascript' src="../js/RP_Date_RequestHandler.js" type="text/javascript"></script>
    <script language='javascript' src="../js/calendar.js" type="text/javascript"></script>
    <script language='javascript' src="../js/calendar-en.js" type="text/javascript"></script>
    <script language='javascript' src="../js/calendar-setup.js" type="text/javascript"></script>
    <script language='javascript' src="../js/calendar1.js" type="text/javascript"></script>
    <script language='javascript' src="../js/ideavalidation.js" type="text/javascript"></script>
    <%--<script language='javascript' src="../js/RP_ReportSearch.js" type="text/javascript" ></script>--%>
    <script language='javascript' src="../js/AuditingFacility.js?v=2.3" type="text/javascript"></script>
    <link href="../css/stylz.css" rel="stylesheet" type="text/css" />

    <!-- Redesign (matches FA/TN_TransactionReconciliation.aspx). Global redesign CSS is
         css/psi-redesign.css, loaded by the master because this page is listed in
         App_Code/PSIRedesign.vb. Original markup: AM_AuditingFacility.aspx.bak_predesign -->
    <link rel="stylesheet" href="../css/quotation-page.css?v=1" />
    <style type="text/css">
        /* Neutralize the legacy frame of the layout tables. */
        .qtn-app table.qsx-maintable {
            table-layout: fixed;
            width: 100% !important;
            background: transparent !important;
            border: none !important;
            box-shadow: none !important;
            -webkit-backdrop-filter: none !important;
            backdrop-filter: none !important;
        }

        /* Filter strip: Branch, V.Type, Date From / To, Status and Generate on one
           line, as on the original form; wraps on narrow screens. */
        .qtn-app .qsx-filterbar {
            display: flex;
            flex-wrap: wrap;
            align-items: center;
            justify-content: center;
            gap: 10px 24px;
            padding: 6px 0;
        }

            .qtn-app .qsx-filterbar .qsx-filter {
                display: inline-flex;
                align-items: center;
                gap: 8px;
            }

            .qtn-app .qsx-filterbar select.txtbox { height: 28px; }

            /* Date boxes: 150px, 26px high, calendar button right after. */
            .qtn-app .qsx-filterbar input.txtbox_date {
                width: 150px !important;
                height: 26px;
                padding: 0 8px;
                box-sizing: border-box;
            }

            /* Calendar and Generate buttons: same height as Reset (26px). */
            .qtn-app .qsx-filterbar .btn {
                height: 26px !important;
                padding: 0 14px !important;
                box-sizing: border-box;
                border-radius: var(--qs-r-sm) !important;
            }

            .qtn-app .qsx-filterbar button[id$="btndtfrm"],
            .qtn-app .qsx-filterbar button[id$="btndtto"] {
                width: 36px !important;
                min-width: 36px;
                padding: 0 !important;
                font-size: 14px;
            }

            .qtn-app .qsx-filterbar input[id$="btnGenerate"] {
                width: auto !important;
                min-width: 60px;
                font-size: var(--qs-fs-sm) !important;
            }

        .qtn-app .qsx-msg { text-align: center; }
        .qtn-app .qsx-msg span:empty { display: none; }

        /* Update Status / Reset rows above and below the grid. */
        .qtn-app .qsx-btnrow {
            display: flex;
            justify-content: center;
            gap: 8px;
            margin: 4px 0 10px;
        }

            .qtn-app .qsx-btnrow .btn {
                height: 26px;
                width: auto !important;
                min-width: 60px;
                padding: 0 14px;
            }

            .qtn-app .qsx-btnrow input[id$="btnSaveUp"],
            .qtn-app .qsx-btnrow input[id$="btnSave"] {
                background: linear-gradient(135deg, #15803d 0%, #16a34a 100%) !important;
            }

        /* Header buttons: Update Status solid, Reset white outline (as on
           Transaction Reconciliation's Update / Reset). */
        .qtn-app .qsx-header__actions { display: flex; align-items: center; gap: 6px; }
        .qtn-app .qsx-header__actions .btn {
            height: 26px !important;
            width: auto !important;
            min-width: 60px;
            padding: 0 12px !important;
            font-size: var(--qs-fs-sm) !important;
            border-radius: var(--qs-r-sm) !important;
        }

            .qtn-app .qsx-header__actions input[id$="btnSaveUp"] {
                background: #1e40af !important;
                border: 1px solid rgba(255, 255, 255, .35) !important;
                color: #ffffff !important;
            }

        /* Export strip */
        .qtn-app .qsx-exportbar {
            display: flex;
            align-items: center;
            justify-content: center;
            gap: 8px;
        }

            .qtn-app .qsx-exportbar select.txtbox { height: 28px; }
            .qtn-app .qsx-exportbar .btn { height: 26px; min-width: 60px; padding: 0 14px; }

        /* Audit grid scrolls sideways inside its card. */
        .qtn-app [id$="grdpanel"] { width: 100% !important; overflow-x: auto; }

        /* ── Grid colour theme → match the redesign (same as Bank Reconciliation;
           replaces the PlasticBlue look). DevExpress adds a theme suffix to its
           classes, hence [class*=…]. ── */
        .qtn-app [id$="grd_AuditingFacility"] {
            border: 1px solid rgba(37, 99, 235, .18) !important;
            border-radius: 10px !important;
            overflow: hidden;
            background: #ffffff !important;
            font-family: var(--qs-font) !important;
        }

            .qtn-app [id$="grd_AuditingFacility"] td { border-color: rgba(37, 99, 235, .12) !important; }

            .qtn-app [id$="grd_AuditingFacility"] [class*="dxgvGroupPanel"] {
                background: #eff6ff !important;
                background-image: none !important;
                color: #1e40af !important;
                border-color: rgba(37, 99, 235, .18) !important;
            }

            .qtn-app [id$="grd_AuditingFacility"] [class*="dxgvHeader"] {
                background: #2563eb !important;
                background-image: none !important;
                color: #ffffff !important;
                border-color: rgba(255, 255, 255, .25) !important;
                font-weight: 600 !important;
            }

                .qtn-app [id$="grd_AuditingFacility"] [class*="dxgvHeader"] td,
                .qtn-app [id$="grd_AuditingFacility"] [class*="dxgvHeader"] a {
                    color: #ffffff !important;
                    border-color: transparent !important;
                }

            .qtn-app [id$="grd_AuditingFacility"] [class*="dxgvGroupPanel"] [class*="dxgvHeader"] {
                border-radius: 6px !important;
                box-shadow: 0 1px 3px rgba(37, 99, 235, .25);
            }

            .qtn-app [id$="grd_AuditingFacility"] [class*="dxgvFilterRow"],
            .qtn-app [id$="grd_AuditingFacility"] [class*="dxgvDataRow"],
            .qtn-app [id$="grd_AuditingFacility"] [class*="dxgvEmptyDataRow"] {
                background: #ffffff !important;
                background-image: none !important;
                color: var(--qs-text) !important;
            }

            .qtn-app [id$="grd_AuditingFacility"] [class*="dxgvEmptyDataRow"] td { color: #64748b !important; }
            .qtn-app [id$="grd_AuditingFacility"] [class*="dxgvDataRowAlt"] { background: #f8fafc !important; }
            .qtn-app [id$="grd_AuditingFacility"] [class*="dxgvDataRowHover"] { background: #eff6ff !important; }

            .qtn-app [id$="grd_AuditingFacility"] [class*="dxgvFocusedRow"],
            .qtn-app [id$="grd_AuditingFacility"] [class*="dxgvSelectedRow"],
            .qtn-app [id$="grd_AuditingFacility"] [class*="dxgvFocusedRow"] td,
            .qtn-app [id$="grd_AuditingFacility"] [class*="dxgvSelectedRow"] td,
            .qtn-app [id$="grd_AuditingFacility"] [class*="dxgvFocusedRow"] a,
            .qtn-app [id$="grd_AuditingFacility"] [class*="dxgvSelectedRow"] a {
                background: #dbeafe !important;
                background-image: none !important;
                color: #1e3a8a !important;
            }

            .qtn-app [id$="grd_AuditingFacility"] [class*="dxgvGroupRow"],
            .qtn-app [id$="grd_AuditingFacility"] [class*="dxgvGroupRow"] td {
                background: #eff6ff !important;
                background-image: none !important;
                color: #1e40af !important;
                font-weight: 600 !important;
            }

            .qtn-app [id$="grd_AuditingFacility"] [class*="dxgvFocusedGroupRow"],
            .qtn-app [id$="grd_AuditingFacility"] [class*="dxgvFocusedGroupRow"] td {
                background: #dbeafe !important;
                background-image: none !important;
                color: #1e3a8a !important;
            }

            .qtn-app [id$="grd_AuditingFacility"] [class*="dxgvIndentCell"] {
                background: #ffffff !important;
                background-image: none !important;
            }

            /* Footer strip: solid blue like the header */
            .qtn-app [id$="grd_AuditingFacility"] [class*="dxgvFooter"],
            .qtn-app [id$="grd_AuditingFacility"] [class*="dxgvFooter"] td {
                background: #2563eb !important;
                background-image: none !important;
                color: #ffffff !important;
                border-color: rgba(255, 255, 255, .25) !important;
            }

            /* Filter bar ("Create Filter") */
            .qtn-app [id$="grd_AuditingFacility"] [class*="dxgvFilterBar"] {
                background: #eff6ff !important;
                background-image: none !important;
                color: #1e40af !important;
                border-color: rgba(37, 99, 235, .18) !important;
            }

                .qtn-app [id$="grd_AuditingFacility"] [class*="dxgvFilterBar"] a { color: #2563eb !important; }

            .qtn-app [id$="grd_AuditingFacility"] [class*="dxgvFilterRow"] input[type="text"] {
                border: 1.5px solid var(--qs-border) !important;
                border-radius: 6px !important;
                height: 24px;
                box-sizing: border-box;
            }
    </style>



    <asp:ScriptManager ID="ScriptManager1" EnablePartialRendering="true" runat="server"
        AsyncPostBackTimeout="360000">
        <Services>
            <asp:ServiceReference Path="../webservice/SearchList.asmx"></asp:ServiceReference>
        </Services>
    </asp:ScriptManager>
    </br>
    <%--  <asp:UpdatePanel ID="upTimer" runat="server" UpdateMode="conditional">
        <Triggers>
            <asp:AsyncPostBackTrigger ControlID="Timer1" EventName="Tick" />
        </Triggers>
        <ContentTemplate>
        </ContentTemplate>
    </asp:UpdatePanel>

          
    
    <asp:Timer ID="Timer1" runat="server" OnTick="Timer1_Tick" Interval="20000">
    </asp:Timer>--%>

    <div id="qsxFitRoot">
        <div class="qsx-page qtn-app">
            <%-- Blue page-header card (matches Transaction Reconciliation). --%>
            <div class="qsx-header">
                <div class="qsx-header__left">
                    <div class="qsx-header__icon">&#128269;</div>
                    <div>
                        <div class="qs-title">Audit</div>
                        <div class="qs-subtitle">Admin / Auditing Facility</div>
                    </div>
                </div>
                <div class="qsx-header__right">
                    <%-- Update Status / Reset moved up here from above and below the grid
                         (like Update / Reset on Transaction Reconciliation). They are
                         outside the grid's UpdatePanel, so Udpgvw lists them as async
                         triggers - same partial postback as before. --%>
                    <div class="qsx-header__actions">
                        <asp:Button ID="btnSaveUp" runat="server" CssClass="btn" Text="Update Status" Width="100"
                            OnClientClick="return fnRowValidate();" TabIndex="9"></asp:Button>
                        <asp:Button ID="btnResetUp" runat="server" OnClientClick="fnClear();" CssClass="btn" Text="Reset" Width="60"
                            TabIndex="10"></asp:Button>
                    </div>
                </div>
            </div>
    <table border="0" cellpadding="0" cellspacing="0" width="100%" align="center" class="bor_table qsx-maintable">
        <tr>
            <td>
                <asp:UpdatePanel ID="uplMain" runat="server" ChildrenAsTriggers="false" UpdateMode="Conditional">
                    <ContentTemplate>
                        <table border="0" cellpadding="0" cellspacing="0" width="100%" align="center" class="qsx-maintable">
                            <tr style="display: none;">
                                <td class="head">Audit
                                </td>
                            </tr>
                            <tr>
                                <td height="20">
                                    <asp:HiddenField ID="hidCurrDt" runat="server" />
                                    <asp:HiddenField ID="hidCurrDt1" runat="server" />
                                    <asp:HiddenField ID="hidFinStartDate" runat="server" />
                                    <asp:HiddenField ID="hidDefaultEndDate" runat="server" />
                                    <asp:HiddenField ID="hidFinEndDate" runat="server" />
                                    <asp:HiddenField ID="hidFromDte" runat="server" />
                                    <asp:HiddenField ID="hidToDte" runat="server" />
                                    <asp:HiddenField ID="hid_txtTrue" runat="server" />
                                    <asp:HiddenField ID="hid_txtFalse" runat="server" />
                                    <asp:HiddenField ID="hidBranchID" runat="server" />
                                    <asp:HiddenField ID="hidFinyear" runat="server" />
                                    <asp:HiddenField ID="hidfromvoucher" runat="server" />
                                </td>
                            </tr>
                            <tr>
                                <td align="center">
                                    <%--<asp:UpdateProgress ID="udpMsg" runat="server" AssociatedUpdatePanelID="uplmain">
                                        <ProgressTemplate>
                                            <img src="../images/Progress.gif" alt="" id="Progress" />
                                        </ProgressTemplate>
                                    </asp:UpdateProgress>--%>
                                    <asp:UpdateProgress ID="udpMsg" runat="server" AssociatedUpdatePanelID="uplmain">
                                        <ProgressTemplate>
                                            <div id="progressBackgroundFilter">
                                            </div>
                                            <div id="processMessage">
                                                Loading…<br />
                                                <br />
                                                <img src="../images/Progress.gif" alt="" id="Progress" />
                                            </div>
                                            &nbsp;
                                        </ProgressTemplate>
                                    </asp:UpdateProgress>
                                </td>

                            </tr>
                            <!--filter-->
                            <tr>
                                <td>
                                    <div class="qs-card qs-gap qsx-headcard">
                                        <div class="qs-section-hd">
                                            <div class="qs-section-hd__dot"></div>
                                            Filter</div>
                                        <div class="qs-card__body">
                                            <div class="qsx-filterbar">
                                                <div class="qsx-filter">
                                                    <span class="qs-label">Branch</span>
                                                    <asp:DropDownList ID="cboBranch" AutoPostBack="true" TabIndex="1" runat="server"
                                                        CssClass="txtbox" Width="180">
                                                    </asp:DropDownList>
                                                </div>
                                                <div class="qsx-filter">
                                                    <span class="qs-label">V.Type</span>
                                                    <asp:DropDownList ID="cboVType" AutoPostBack="false" TabIndex="2" runat="server"
                                                        CssClass="txtbox" Width="150">
                                                    </asp:DropDownList>
                                                </div>
                                                <div class="qsx-filter">
                                                    <asp:Label ID="lblDateFrom" BorderStyle="none" runat="server" CssClass="qs-label">Date From</asp:Label>
                                                    <input id="txtDateFrom" runat="server" width="80px" enabled="false" class="txtbox_date" type="text" readonly="readOnly" tabindex="3" />
                                                    <button id="btndtfrm" type="reset" causesvalidation="false" class="btn" tabindex="4" title="Pick date">&#128197;</button>
                                                </div>
                                                <div class="qsx-filter">
                                                    <asp:Label ID="lblDateTo" BorderStyle="none" runat="server" CssClass="qs-label">Date To</asp:Label>
                                                    <input id="txtDateTo" class="txtbox_date" type="text" runat="server" enabled="false" readonly="readOnly" width="80px" tabindex="5" />
                                                    <button id="btndtto" class="btn" type="reset" causesvalidation="false" tabindex="6" title="Pick date">&#128197;</button>
                                                </div>
                                                <div class="qsx-filter">
                                                    <span class="qs-label">Status</span>
                                                    <asp:DropDownList ID="cboStatus" AutoPostBack="false" runat="server" Style="width: auto" CssClass="txtbox" TabIndex="7">
                                                        <asp:ListItem Text="All" Value="-1"></asp:ListItem>
                                                        <asp:ListItem Text="Audited" Value="1"></asp:ListItem>
                                                        <asp:ListItem Text="Audited (With Remarks)" Value="2"></asp:ListItem>
                                                        <asp:ListItem Text="Not Audited" Value="0" Selected="True"></asp:ListItem>
                                                        <asp:ListItem Text="Review" Value="3"></asp:ListItem>
                                                    </asp:DropDownList>
                                                </div>
                                                <asp:Button ID="btnGenerate" AutoPostBack="true" runat="server" CssClass="btn" Text="Generate" Width="80"
                                                    TabIndex="8" OnClientClick="return fnDatevalidate();"></asp:Button>
                                            </div>
                                            <div class="qsx-msg">
                                                <asp:Label ID="lblErrMsg" runat="server" CssClass="error_msg"></asp:Label>
                                            </div>
                                        </div>
                                    </div>
                                </td>
                            </tr>
                            <!--end filter-->
                            <!--grid-->
                            <tr>
                                <td>
                                    <div class="qs-card qs-gap qsx-gridcard">
                                        <div class="qs-section-hd">
                                            <div class="qs-section-hd__dot"></div>
                                            Audit Details</div>
                                        <div class="qs-card__body" style="padding: 10px 12px;">
                                    <asp:UpdatePanel ID="Udpgvw" runat="server" UpdateMode="conditional">
                                        <ContentTemplate>

                                            <table border="0" cellpadding="0" cellspacing="0" width="100%" class="qsx-maintable">
                                                <tr>
                                                    <td align="center">
                                                        <asp:Label ID="lblmsgup" runat="server" CssClass="error_msg" Visible="false"></asp:Label>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <asp:Panel ID="grdpanel" runat="server" ScrollBars="Horizontal" Width="100%">
                                                            <%--<dx:ASPxHiddenField runat="server" ID="grdhiddenField" ClientInstanceName="grdhiddenField"></dx:ASPxHiddenField>--%>
                                                            <dx:ASPxGridView ID="grd_AuditingFacility" runat="server" KeyFieldName="FA_VoucherID" OnCustomColumnDisplayText="grd_AuditingFacility_CustomColumnDisplayText"
                                                                AutoGenerateColumns="false" TabIndex="11" Width="1700" ClientInstanceName="CIgrd_AuditingFacility">
                                                                <SettingsEditing BatchEditSettings-ShowConfirmOnLosingChanges="false" />
                                                                <Columns>
                                                                    <dx:GridViewDataColumn Caption="S.No" FieldName="SNo" VisibleIndex="0" Width="40">
                                                                        <HeaderStyle HorizontalAlign="center" />
                                                                        <CellStyle HorizontalAlign="center">
                                                                        </CellStyle>
                                                                    </dx:GridViewDataColumn>

                                                                    <dx:GridViewDataDateColumn Caption="Date" FieldName="Date" VisibleIndex="2" Width="140" Settings-AllowAutoFilter="False"
                                                                        PropertiesDateEdit-DisplayFormatString="dd-MMM-yyyy" PropertiesDateEdit-EditFormatString="dd-MMM-yyyy">
                                                                        <HeaderStyle HorizontalAlign="center" />
                                                                        <CellStyle HorizontalAlign="center">
                                                                        </CellStyle>
                                                                    </dx:GridViewDataDateColumn>
                                                                    <%--<dx:GridViewDataDateColumn Caption="Date" FieldName="hidDate" VisibleIndex="3" Width="50"
                                                                        PropertiesDateEdit-DisplayFormatString="dd-MMM-yyyy" PropertiesDateEdit-EditFormatString="dd-MMM-yyyy"
                                                                        Visible="false">
                                                                        <PropertiesDateEdit EncodeHtml="false">
                                                                        </PropertiesDateEdit>
                                                                        <HeaderStyle HorizontalAlign="center" />
                                                                        <CellStyle HorizontalAlign="Left">
                                                                        </CellStyle>
                                                                    </dx:GridViewDataDateColumn>--%>
                                                                    <dx:GridViewDataColumn Caption="V.No" FieldName="VoucherNo" VisibleIndex="4" Width="60">
                                                                        <HeaderStyle HorizontalAlign="center" />
                                                                        <CellStyle HorizontalAlign="center">
                                                                        </CellStyle>
                                                                        <DataItemTemplate>
                                                                            <a runat="server" id="hypLinkVNo" href='' target='_blank' oninit="OnLinkInit" onclick="hrefclose()"></a>
                                                                            <%--<asp:HyperLink ID="hypLinkVNo" runat="server" Text='<%#Bind("VoucherNo")%>' Target="_blank">
                                                        </asp:HyperLink>--%>
                                                                        </DataItemTemplate>
                                                                    </dx:GridViewDataColumn>
                                                                    <dx:GridViewDataColumn Caption="V.Type" FieldName="VoucherTypeName" VisibleIndex="5"
                                                                        Width="70">
                                                                        <HeaderStyle HorizontalAlign="center" />
                                                                        <CellStyle HorizontalAlign="Left">
                                                                        </CellStyle>
                                                                    </dx:GridViewDataColumn>
                                                                    <dx:GridViewDataColumn Caption="Branch Name" FieldName="BranchName" VisibleIndex="6"
                                                                        Width="70">
                                                                        <HeaderStyle HorizontalAlign="center" />
                                                                        <CellStyle HorizontalAlign="Left">
                                                                        </CellStyle>
                                                                    </dx:GridViewDataColumn>
                                                                    <dx:GridViewDataColumn Caption="Cr.Name" FieldName="Credit" Width="150" VisibleIndex="7">
                                                                        <DataItemTemplate>
                                                                            <a runat="server" id="hyplinkCredit" href='' target='_blank' oninit="OnLinkInitCredit"></a>
                                                                            <%-- <asp:HyperLink ID="hyplinkCredit" runat="server" Text='<%#Bind("Credit") %>'></asp:HyperLink>--%>
                                                                        </DataItemTemplate>
                                                                        <HeaderStyle HorizontalAlign="center" />
                                                                        <CellStyle HorizontalAlign="Left">
                                                                        </CellStyle>
                                                                    </dx:GridViewDataColumn>
                                                                    <dx:GridViewDataColumn Caption="Db.Name" FieldName="Debit" Width="150" VisibleIndex="8">
                                                                        <DataItemTemplate>
                                                                            <a runat="server" id="hyplinkDebit" href='' target='_blank' oninit="OnLinkInitDebit"></a>
                                                                            <%--   <asp:HyperLink ID="hyplinkDebit" runat="server" Text='<%#Bind("Debit") %>'></asp:HyperLink>--%>
                                                                        </DataItemTemplate>
                                                                        <HeaderStyle HorizontalAlign="center" />
                                                                        <CellStyle HorizontalAlign="Left">
                                                                        </CellStyle>
                                                                    </dx:GridViewDataColumn>

                                                                    <dx:GridViewDataColumn Caption="Amount" FieldName="Amount" Width="100" VisibleIndex="9">
                                                                        <HeaderStyle HorizontalAlign="center" />
                                                                        <CellStyle HorizontalAlign="Right">
                                                                        </CellStyle>
                                                                    </dx:GridViewDataColumn>

                                                                    <dx:GridViewDataColumn Caption="Narration" FieldName="Narration" Width="150" VisibleIndex="10">
                                                                        <HeaderStyle HorizontalAlign="center" />
                                                                        <CellStyle HorizontalAlign="Left">
                                                                        </CellStyle>
                                                                    </dx:GridViewDataColumn>

                                                                    <dx:GridViewDataColumn Caption="Images" FieldName="Images" Width="70" VisibleIndex="11">
                                                                        <DataItemTemplate>
                                                                            <a runat="server" id="hyplinkImages" href='' target="_self" oninit="OnLinkInitImages"></a>
                                                                        </DataItemTemplate>

                                                                        <HeaderStyle HorizontalAlign="center" />
                                                                        <CellStyle HorizontalAlign="Left">
                                                                        </CellStyle>
                                                                    </dx:GridViewDataColumn>
                                                                    <dx:GridViewDataColumn Caption="HAudited" FieldName="HAudited" Visible="false" VisibleIndex="12" Width="50">
                                                                        <HeaderStyle HorizontalAlign="center" />
                                                                        <CellStyle HorizontalAlign="center">
                                                                        </CellStyle>
                                                                    </dx:GridViewDataColumn>

                                                                    <dx:GridViewDataColumn Caption="Audited" FieldName="Audited" VisibleIndex="13" Width="65">
                                                                        <DataItemTemplate>
                                                                            <%--<dx:ASPxCheckBox ID="chkaudited" runat="server" Checked='<%# Bind("Audited")%>' OnCheckedChanged="Onchange"
                                                                                AutoPostBack="true" ClientInstanceName="CIchkautied" OnInit="chkauditededitors_Init" >
                                                                                <ClientSideEvents CheckedChanged="function(s,e){OnCheckedChanged(s,e,) }">
                                                                            </dx:ASPxCheckBox>--%>
                                                                            <dx:ASPxCheckBox ID="chkaudited" EnableClientSideAPI="true" ClientIDMode="Predictable" runat="server" Checked='<%# Bind("Audited")%>'
                                                                                 OnInit="chkauditededitors_Init">
                                                                            </dx:ASPxCheckBox>
                                                                        </DataItemTemplate>
                                                                        <HeaderStyle HorizontalAlign="center" />
                                                                        <CellStyle HorizontalAlign="center">
                                                                        </CellStyle>
                                                                    </dx:GridViewDataColumn>

                                                                    <dx:GridViewDataColumn Caption="Review" FieldName="IsReview" VisibleIndex="14" Width="90">
                                                                        <DataItemTemplate>
                                                                            <dx:ASPxCheckBox ID="chkReview" EnableClientSideAPI="true" ClientIDMode="Predictable" runat="server" Checked='<%# Bind("IsReview")%>' 
                                                                                OnInit="chkrevieweditors_Init">
                                                                            </dx:ASPxCheckBox>
                                                                        </DataItemTemplate>
                                                                        <HeaderStyle HorizontalAlign="center" />
                                                                        <CellStyle HorizontalAlign="center">
                                                                        </CellStyle>
                                                                    </dx:GridViewDataColumn>

                                                                    <dx:GridViewDataColumn Caption="Audited Remarks" FieldName="AuditedRemarks" VisibleIndex="15"
                                                                        Width="180">
                                                                        <DataItemTemplate>
                                                                            <%--<asp:TextBox ID="txtRemarks" runat="server" Text='<%# Bind("AuditedRemarks") %>'
                                                                                OnTextChanged="OnchangeRemarks" AutoPostBack="true"></asp:TextBox>--%>
                                                                            <dx:ASPxTextBox ID="txtRemarks" runat="server" Text='<%# Bind("AuditedRemarks") %>'
                                                                                EnableClientSideAPI="true" ClientIDMode="Predictable" OnInit="txtRemarks_Init"  
                                                                                ></dx:ASPxTextBox>
                                                                        </DataItemTemplate>
                                                                        <HeaderStyle HorizontalAlign="center" />
                                                                        <CellStyle HorizontalAlign="Right">
                                                                        </CellStyle>
                                                                    </dx:GridViewDataColumn>
                                                                    <dx:GridViewDataColumn Caption="Audited By" FieldName="AuditedBy" Width="100" VisibleIndex="16">
                                                                        <%--<DataItemTemplate>
                                                                            <asp:Label ID="lblAuditedBy" runat="server" Text='<%# Bind("AuditedBy")%>'
                                                                                AutoPostBack="true" ClientInstanceName="CIlblAuditedBy" OnInit="editorsLabel_Init"></asp:Label>
                                                                        </DataItemTemplate>--%>
                                                                        <HeaderStyle HorizontalAlign="center" />
                                                                        <CellStyle HorizontalAlign="Left">
                                                                        </CellStyle>
                                                                    </dx:GridViewDataColumn>

                                                                    <dx:GridViewDataDateColumn Caption="Audited On" FieldName="AuditedOn" PropertiesDateEdit-DisplayFormatString="dd-MMM-yyyy" Settings-AllowAutoFilter="False"
                                                                        Width="80" VisibleIndex="17">
                                                                        <%--<DataItemTemplate>
                                                                            <asp:Label ID="lblAuditedOn" runat="server" Text='<%# Bind("AuditedOn")%>'
                                                                                AutoPostBack="true" ClientInstanceName="CIlblAuditedOn" OnInit="editorsLabel_Init"></asp:Label>
                                                                        </DataItemTemplate>--%>

                                                                        <HeaderStyle HorizontalAlign="center" />
                                                                        <CellStyle HorizontalAlign="Left">
                                                                        </CellStyle>
                                                                    </dx:GridViewDataDateColumn>



                                                                    <dx:GridViewDataColumn Caption="Review Remarks" FieldName="ReviewRemarks" VisibleIndex="18"
                                                                        Width="180">
                                                                        <DataItemTemplate>
                                                                            <%--<asp:TextBox ID="txtReviewRemarks" runat="server" Text='<%# Bind("ReviewRemarks")%>'
                                                                                OnTextChanged="OnchangeReviewRemarks" AutoPostBack="true"></asp:TextBox>--%>
                                                                            <dx:ASPxTextBox ID="txtReviewRemarks" runat="server" Text='<%# Bind("ReviewRemarks")%>'
                                                                                EnableClientSideAPI="true" ClientIDMode="Predictable" OnInit="txtReviewRemarks_Init"></dx:ASPxTextBox>
                                                                        </DataItemTemplate>
                                                                        <HeaderStyle HorizontalAlign="center" />
                                                                        <CellStyle HorizontalAlign="Right">
                                                                        </CellStyle>
                                                                    </dx:GridViewDataColumn>


                                                                    <dx:GridViewDataColumn Caption="Review By" FieldName="ReviewBy" Width="100" VisibleIndex="19" CellStyle-Wrap="False">
                                                                        <%--<DataItemTemplate>
                                                                            <asp:Label ID="lblReviewBy" runat="server" Text='<%# Bind("ReviewBy")%>'
                                                                                AutoPostBack="true" ClientInstanceName="CIlblReviewBy" OnInit="editorsLabel_Init"></asp:Label>
                                                                        </DataItemTemplate>--%>
                                                                        <HeaderStyle HorizontalAlign="center" />
                                                                        <CellStyle HorizontalAlign="Left">
                                                                        </CellStyle>
                                                                    </dx:GridViewDataColumn>

                                                                    <dx:GridViewDataDateColumn Caption="Review On" FieldName="ReviewOn" PropertiesDateEdit-DisplayFormatString="dd-MMM-yyyy" Settings-AllowAutoFilter="False"
                                                                        Width="80" VisibleIndex="20">
                                                                        <%--<DataItemTemplate>
                                                                            <asp:Label ID="lblReviewdOn" runat="server" Text='<%# Bind("ReviewOn")%>'
                                                                                AutoPostBack="true" ClientInstanceName="CIlblReviewdOn" OnInit="editorsLabel_Init"></asp:Label>
                                                                        </DataItemTemplate>--%>

                                                                        <HeaderStyle HorizontalAlign="center" />
                                                                        <CellStyle HorizontalAlign="Left">
                                                                        </CellStyle>
                                                                    </dx:GridViewDataDateColumn>
                                                                    <dx:GridViewDataColumn Caption="Credit Count" FieldName="CreditCount" VisibleIndex="21"
                                                                        Visible="false">
                                                                        <HeaderStyle HorizontalAlign="center" />
                                                                        <CellStyle HorizontalAlign="Left">
                                                                        </CellStyle>
                                                                    </dx:GridViewDataColumn>
                                                                    <dx:GridViewDataColumn Caption="Debit Count" FieldName="DebitCount" Width="150" VisibleIndex="22"
                                                                        Visible="false">
                                                                        <HeaderStyle HorizontalAlign="center" />
                                                                        <CellStyle HorizontalAlign="Left">
                                                                        </CellStyle>
                                                                    </dx:GridViewDataColumn>
                                                                    <dx:GridViewDataColumn Caption="SaveFlag" FieldName="SaveFlag" VisibleIndex="23" EditCellStyle-CssClass="hiddencol" 
                                                                        BatchEditModifiedCellStyle-CssClass="hiddencol" FilterCellStyle-CssClass="hiddencol" CellStyle-CssClass="hiddencol"
                                                                        FooterCellStyle-CssClass="hiddencol" GroupFooterCellStyle-CssClass="hiddencol"
                                                                        HeaderStyle-CssClass="hiddencol">
                                                                        <DataItemTemplate>
                                                                            <dx:ASPxTextBox ID="txtSaveFlag" runat="server" ClientIDMode="Predictable" EnableClientSideAPI="true"
                                                                             Text='<%# Bind("SaveFlag")%>' OnInit="txtSaveFlag_Init"></dx:ASPxTextBox>
                                                                        </DataItemTemplate>
                                                                        <HeaderStyle HorizontalAlign="center"/>
                                                                        <CellStyle HorizontalAlign="Right">
                                                                        </CellStyle>
                                                                    </dx:GridViewDataColumn>
                                                                    <%--<dx:GridViewDataColumn Caption="AuditSaveFlag" FieldName="AuditSaveFlag" VisibleIndex="23" EditCellStyle-CssClass="hiddencol" 
                                                                        BatchEditModifiedCellStyle-CssClass="hiddencol" FilterCellStyle-CssClass="hiddencol" CellStyle-CssClass="hiddencol"
                                                                        FooterCellStyle-CssClass="hiddencol" GroupFooterCellStyle-CssClass="hiddencol"
                                                                        HeaderStyle-CssClass="hiddencol">
                                                                        <DataItemTemplate>
                                                                            <dx:ASPxTextBox ID="txtAuditSaveFlag" runat="server" ClientIDMode="Predictable" EnableClientSideAPI="true"
                                                                             Text='<%# Bind("SaveFlag")%>' OnInit="txtAuditSaveFlag_Init"></dx:ASPxTextBox>
                                                                        </DataItemTemplate>
                                                                        <HeaderStyle HorizontalAlign="center"/>
                                                                        <CellStyle HorizontalAlign="Right">
                                                                        </CellStyle>
                                                                    </dx:GridViewDataColumn>
                                                                    <dx:GridViewDataColumn Caption="ReviewSaveFlag" FieldName="ReviewSaveFlag" VisibleIndex="23" EditCellStyle-CssClass="hiddencol" 
                                                                        BatchEditModifiedCellStyle-CssClass="hiddencol" FilterCellStyle-CssClass="hiddencol" CellStyle-CssClass="hiddencol"
                                                                        FooterCellStyle-CssClass="hiddencol" GroupFooterCellStyle-CssClass="hiddencol"
                                                                        HeaderStyle-CssClass="hiddencol">
                                                                        <DataItemTemplate>
                                                                            <dx:ASPxTextBox ID="txtReviewSaveFlag" runat="server" ClientIDMode="Predictable" EnableClientSideAPI="true"
                                                                             Text='<%# Bind("SaveFlag")%>' OnInit="txtReviewSaveFlag_Init"></dx:ASPxTextBox>
                                                                        </DataItemTemplate>
                                                                        <HeaderStyle HorizontalAlign="center"/>
                                                                        <CellStyle HorizontalAlign="Right">
                                                                        </CellStyle>
                                                                    </dx:GridViewDataColumn>--%>
                                                                    <%--<dx:GridViewDataColumn Caption="AuditRemarksSaveFlag" FieldName="AuditRemarksSaveFlag" VisibleIndex="23" EditCellStyle-CssClass="hiddencol" 
                                                                        BatchEditModifiedCellStyle-CssClass="hiddencol" FilterCellStyle-CssClass="hiddencol" CellStyle-CssClass="hiddencol"
                                                                        FooterCellStyle-CssClass="hiddencol" GroupFooterCellStyle-CssClass="hiddencol"
                                                                        HeaderStyle-CssClass="hiddencol">
                                                                        <DataItemTemplate>
                                                                            <dx:ASPxTextBox ID="txtAuditRemarksSaveFlag" runat="server" ClientIDMode="Predictable" EnableClientSideAPI="true"
                                                                             Text='<%# Bind("SaveFlag")%>' OnInit="txtAuditRemarksSaveFlag_Init"></dx:ASPxTextBox>
                                                                        </DataItemTemplate>
                                                                        <HeaderStyle HorizontalAlign="center"/>
                                                                        <CellStyle HorizontalAlign="Right">
                                                                        </CellStyle>
                                                                    </dx:GridViewDataColumn>
                                                                    <dx:GridViewDataColumn Caption="ReviewRemarksSaveFlag" FieldName="ReviewRemarksSaveFlag" VisibleIndex="23" EditCellStyle-CssClass="hiddencol" 
                                                                        BatchEditModifiedCellStyle-CssClass="hiddencol" FilterCellStyle-CssClass="hiddencol" CellStyle-CssClass="hiddencol"
                                                                        FooterCellStyle-CssClass="hiddencol" GroupFooterCellStyle-CssClass="hiddencol"
                                                                        HeaderStyle-CssClass="hiddencol">
                                                                        <DataItemTemplate>
                                                                            <dx:ASPxTextBox ID="txtReviewRemarksSaveFlag" runat="server" ClientIDMode="Predictable" EnableClientSideAPI="true"
                                                                             Text='<%# Bind("SaveFlag")%>' OnInit="txtReviewRemarksSaveFlag_Init"></dx:ASPxTextBox>
                                                                        </DataItemTemplate>
                                                                        <HeaderStyle HorizontalAlign="center"/>
                                                                        <CellStyle HorizontalAlign="Right">
                                                                        </CellStyle>
                                                                    </dx:GridViewDataColumn>--%>
                                                                </Columns>

                                                                <SettingsPager AllButton-Visible="false" AlwaysShowPager="false" Visible="false"
                                                                    Mode="ShowAllRecords">
                                                                </SettingsPager>
                                                                <Settings ShowFilterRow="true" ShowGroupPanel="true" ShowFilterRowMenu="true" ShowFooter="true"
                                                                    ShowFilterBar="Visible" ShowHeaderFilterButton="true" />
                                                                <SettingsBehavior ColumnResizeMode="NextColumn" AllowSort="true" SortMode="Custom"/>
                                                            </dx:ASPxGridView>
                                                        </asp:Panel>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <%-- Bottom pair kept (hidden): the code-behind handles their
                                                             Click events. The header pair is the one used now. --%>
                                                        <div class="qsx-btnrow" style="display: none;">
                                                            <asp:Button ID="btnSave" runat="server" CssClass="btn" Text="Update Status" Width="100"
                                                                OnClientClick="return fnRowValidate();" TabIndex="12"></asp:Button>
                                                            <asp:Button ID="btnReset" runat="server" OnClientClick="fnClear();" CssClass="btn" Text="Reset" Width="60" TabIndex="13"></asp:Button>
                                                        </div>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td align="center">
                                                        <asp:Label ID="lblmsg" runat="server" CssClass="error_msg" Visible="false"></asp:Label>
                                                    </td>
                                                </tr>
                                            </table>
                                        </ContentTemplate>
                                        <Triggers>
                                            <asp:AsyncPostBackTrigger ControlID="btnSaveUp" EventName="Click" />
                                            <asp:AsyncPostBackTrigger ControlID="btnResetUp" EventName="Click" />
                                        </Triggers>
                                    </asp:UpdatePanel>
                                        </div>
                                    </div>
                                </td>
                            </tr>
                            <!--end grid-->
                            <tr>
                                <td height="10"></td>
                            </tr>
                            <tr>
                                <td>
                                    <asp:SqlDataSource ID="SqlDS_AuditingFacility" runat="server" SelectCommand="RP_00002_AuditingFacility"
                                        UpdateCommand="USP_U_00003_AuditingFacility" UpdateCommandType="StoredProcedure"
                                        SelectCommandType="StoredProcedure" ProviderName="System.Data.OleDb" ConnectionString="<%$ appSettings:ConnectionInfo %>"
                                        CancelSelectOnNullParameter="false">
                                        <SelectParameters>
                                            <asp:Parameter Name="FinYear" DbType="Int64" />
                                            <asp:Parameter Name="FromDate" DbType="DateTime" />
                                            <asp:Parameter Name="ToDate" DbType="DateTime" />
                                            <asp:SessionParameter Name="BranchId" DbType="int64" />
                                            <asp:Parameter Name="FA_VoucherTypeID" DbType="int64" />
                                            <asp:Parameter Name="Status" DbType="int64" />
                                        </SelectParameters>
                                        <UpdateParameters>
                                            <asp:Parameter Name="FA_VoucherID" DbType="Int64" />
                                            <asp:Parameter Name="Audited" DbType="Int64" />
                                            <asp:Parameter Name="IsReview" DbType="Int64" />
                                            <asp:Parameter Name="AuditedRemarks" DbType="String" />
                                            <asp:Parameter Name="Audited_ExecutiveID" DbType="Int32" />
                                            <asp:Parameter Name="AuditedOn" DbType="DateTime" />
                                            <asp:Parameter Name="ReviewRemarks" DbType="String" />
                                            <asp:Parameter Name="Review_ExecutiveID" DbType="Int32" />
                                            <asp:Parameter Name="ReviewOn" DbType="DateTime" />

                                        </UpdateParameters>
                                    </asp:SqlDataSource>
                                </td>
                            </tr>

                        </table>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </td>
        </tr>

        <!--export-->
        <tr>
            <td>
                <div id="div1" runat="server">
                    <asp:Panel ID="pnlExport" runat="server" Style="display: block;">
                        <div class="qs-card qs-gap qsx-headcard">
                            <div class="qs-section-hd">
                                <div class="qs-section-hd__dot"></div>
                                Export</div>
                            <div class="qs-card__body">
                                <div class="qsx-exportbar">
                                    <asp:Label ID="lblExpType" runat="server" Text="Export Type" CssClass="qs-label"></asp:Label>
                                    <asp:DropDownList ID="cboExport" runat="server" Width="125" CssClass="txtbox" TabIndex="14">
                                        <asp:ListItem Text="Pdf" Value="2"></asp:ListItem>
                                        <asp:ListItem Text="Xls" Value="1" Selected="True"></asp:ListItem>
                                    </asp:DropDownList>
                                    <asp:Button ID="btn_Export" TabIndex="15" runat="server" CssClass="btn" Text="Export"
                                        OnClientClick="return fnvalidate();" />
                                </div>
                                <dx:ASPxGridViewExporter ID="gvexport_AuditingFacility" GridViewID="grd_AuditingFacility"
                                    FileName="Audit" runat="server">
                                </dx:ASPxGridViewExporter>
                            </div>
                        </div>
                    </asp:Panel>
                </div>
            </td>
        </tr>
        <!--end export-->
    </table>
        </div>
    </div>
    <%-- /qsx-page /qsxFitRoot --%>
    <br />

</asp:Content>


