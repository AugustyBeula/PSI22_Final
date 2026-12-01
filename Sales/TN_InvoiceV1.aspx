<%@ Page Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false"
    CodeFile="TN_InvoiceV1.aspx.vb" Inherits="Sales_TN_InvoiceV1" Title="Invoice" %>

<%@ Register Src="../Usr_Ctrl/FocusColoring.ascx" TagName="FocusColoring" TagPrefix="uc4" %>
<%@ Register Src="../Usr_Ctrl/UsrCtrlOtherChargesVer1.ascx" TagName="UsrCtrlOtherCharges"
    TagPrefix="uc3" %>
<%@ Register Src="../Usr_Ctrl/SessionRefresher.ascx" TagName="SessionRefresher" TagPrefix="uc1" %>
<%@ Register TagPrefix="usrctrl" TagName="AMDVC" Src="~/Usr_Ctrl/usrctrl_GENAMDVC_RightsVer2.ascx" %>
<%--<%@ Register TagPrefix="usrctrl" TagName="GRID" Src="~/Usr_Ctrl/InvoiceGridVer1.ascx"  %>--%>
<%@ Register TagPrefix="usrctrl" TagName="GRID" Src="~/Usr_Ctrl/IdeaGrid_Invoice.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="SearchList" Src="~/Usr_Ctrl/UsrCtrl_SearchListVer2.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="Labour" Src="~/Usr_Ctrl/InvoiceLabourBillVer1.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="SeraialNOGRID" Src="~/Usr_Ctrl/IdeaSerialNo.ascx" %>

<asp:Content ID="CPInvoice" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <br />

    <script language='javascript' src="../js/InvoiceVer1.js?v=9.7"></script>

    <script language='javascript' src="../js/ideavalidation.js"></script>

    <script language='javascript' src="../js/calendar.js"></script>

    <script language='javascript' src="../js/calendar-en.js"></script>

    <script language='javascript' src="../js/calendar-setup.js"></script>

    <script language='javascript' src="../js/Grid_SalesInvoiceVer1.js?v=2.2"></script>

    <script language='javascript' src="../js/UsrCtrl.js"></script>

    <script language='JavaScript' src='../js/InvoiceLabourBillVer1.js?v=1'></script>

    <script language='JavaScript' src='../js/OtherChargesGridVer1.js?v=1'></script>

    <!-- Global redesign CSS is in css/stylz.css (loaded by the master); this
         page-scoped sheet (scoped under .qtn-app) adds the dark-mode firebreak
         + box-sizing parity so Invoice matches the Quotation redesign. -->
    <link rel="stylesheet" href="../css/quotation-page.css?v=1" />
    <style type="text/css">
        /* Pin the form table to the viewport so the wide Line Items grid scrolls
           inside its card (via #qsxLineBody) instead of stretching the page —
           matches the Quotation / Sales Order behaviour. Scoped to this page.
           Also neutralize the legacy .bor_table frame (#3C7FAF border + #ebf3fb
           fill) so only the qs-cards show — Sales Order gets this from its
           table.bor_table[width="853"] rule, which the 950-wide Invoice misses. */
        .qtn-app table.bor_table[width="950"] {
            table-layout: fixed; width: 100% !important;
            background: transparent !important; border: none !important;
            box-shadow: none !important;
            -webkit-backdrop-filter: none !important; backdrop-filter: none !important;
        }
        /* The Line Items card is wrapped in a legacy width="950" table (NOT
           bor_table, so the rule above misses it). With default table-layout:auto
           that wrapper's cell expands to the wide grid's natural width and pushes
           the whole PAGE into a horizontal scroll. Pin it to the container so the
           grid scrolls inside #qsxLineBody instead (matches the Quotation form). */
        .qtn-app table.qsx-gridwrap { table-layout: fixed; width: 100% !important; }
        .qtn-app table.qsx-gridwrap > tbody > tr > td { max-width: 100%; }
        #qsxLineBody { overflow-x: auto; overflow-y: hidden; max-width: 100%; width: 100%; }

        /* DevExpress (PlasticBlue) ASPxButtons — the Collection Plan grid's
           New / Update / Cancel — keep their legacy grey theme; restyle to
           match the modern blue .btn. */
        .qtn-app .dxbButton_PlasticBlue,
        .qtn-app .dxbButton_PlasticBlue.dxbButtonSys {
            background: linear-gradient(135deg, #2563eb 0%, #3b82f6 100%) !important;
            border: none !important;
            border-radius: 6px !important;
            box-shadow: none !important;
        }
        .qtn-app .dxbButton_PlasticBlue table,
        .qtn-app .dxbButton_PlasticBlue td,
        .qtn-app .dxbButton_PlasticBlue .dxb { background: transparent !important; border: none !important; }
        .qtn-app .dxbButton_PlasticBlue,
        .qtn-app .dxbButton_PlasticBlue td,
        .qtn-app .dxbButton_PlasticBlue span,
        .qtn-app .dxbButton_PlasticBlue .dx-vam { color: #fff !important; font-weight: 600; }
        .qtn-app .dxbButton_PlasticBlue:hover { filter: brightness(1.06); }

        /* ── Collection Plan popup: modernize legacy surfaces ───────── */
        /* Popup body frame → clean white card (was #ebf3fb + #3C7FAF border) */
        .qtn-app .CollectionPlan table.bor_table {
            background: #ffffff !important;
            border: 1px solid #dbe7f5 !important;
            box-shadow: none !important;
        }
        /* The nested approval box → blend into the popup (drop its legacy frame) */
        .qtn-app [id$="pnlauthorized"] table.bor_table {
            background: transparent !important;
            border: none !important;
        }
        /* Remove the blue GRADIENT on grid column headers → flat solid.
           Covers the .grd_head grids (Tax Summary, Line Items) and the
           DevExpress (PlasticBlue) Collection Plan grid headers. */
        .qtn-app .grd_head,
        .qtn-app td.grd_head,
        .qtn-app th.grd_head { background: #2563eb !important; background-image: none !important; }
        .qtn-app [class*="dxgvHeader"] {
            background: #2563eb !important; background-image: none !important; color: #fff !important;
        }
        /* Neutralize the DevExpress grid's grey chrome (status bar under the grid, etc.) */
        .qtn-app [class*="dxgvStatusBar"],
        .qtn-app [class*="dxgvControl"],
        .qtn-app [class*="dxgvEditFormDisplayRow"] { background: #ffffff !important; }

        /* ══ Collection Plan popup — modern modal redesign ══════════════
           Pure CSS (no markup/JS/ID changes). VB toggles the panel's
           display:none/table-cell, so we never set `display` here. */
        /* Center it as a floating modal card with a dimmed backdrop. */
        .qtn-app .CollectionPlan {
            position: fixed !important;
            left: 50% !important; top: 50% !important; right: auto !important; bottom: auto !important;
            transform: translate(-50%, -50%);
            z-index: 10000 !important;
            width: 760px; max-width: 94vw;
        }
        .qtn-app .CollectionPlan::before {   /* full-screen dim behind the modal */
            content: ""; position: fixed; inset: 0;
            background: rgba(15, 23, 42, .45);
            z-index: -1;
        }
        /* Outer frame → rounded white card with a soft shadow. */
        .qtn-app .CollectionPlan > table.bor_table {
            width: 100% !important;
            background: #ffffff !important;
            border: none !important;
            border-radius: 14px !important;
            box-shadow: 0 24px 60px rgba(2, 20, 60, .35) !important;
        }
        /* Give the popup body horizontal breathing room. */
        .qtn-app .CollectionPlan > table.bor_table > tbody > tr > td { padding-left: 20px; padding-right: 20px; }
        /* Title bar → blue gradient header with rounded top. */
        .qtn-app .CollectionPlan td.head {
            background: linear-gradient(135deg, #2563eb 0%, #3b82f6 100%) !important;
            color: #fff !important; font-weight: 600; font-size: 15px;
            padding: 13px 20px !important; border: none !important;
            border-radius: 14px 14px 0 0;
        }
        /* Plan radios: spaced, centered. */
        .qtn-app .CollectionPlan .lbl_chk { margin: 0 14px; font-weight: 500; }
        /* Inline field labels inside the popup. */
        .qtn-app .CollectionPlan .lbl { padding: 0 8px; white-space: nowrap; }
        /* DevExpress command column (Edit / Delete) → spaced pill links,
           no more cramped/overlapping underlined text. */
        .qtn-app .CollectionPlan [class*="dxgvCommandColumn"] a,
        .qtn-app .CollectionPlan td[class*="dxgv"] a[href*="Edit"],
        .qtn-app .CollectionPlan td[class*="dxgv"] a[href*="Delete"] {
            display: inline-block; margin: 0 4px; padding: 3px 10px;
            border-radius: 6px; text-decoration: none !important; font-weight: 600;
            background: #eff4ff; color: #2563eb !important;
        }
        .qtn-app .CollectionPlan [class*="dxgvCommandColumn"] a:hover { background: #dbe7ff; }
        /* Close button — modern blue pill, comfortably sized. */
        .qtn-app .CollectionPlan #btnClose,
        .qtn-app .CollectionPlan input[id$="btnClose"] {
            width: auto !important; min-width: 96px; padding: 7px 18px !important;
            border-radius: 8px !important;
        }
    </style>

    <div>
        <asp:ScriptManager ID="ScriptManager1" EnablePartialRendering="true" runat="server">
            <Services>
                <asp:ServiceReference Path="../WebService/InvoiceServiceVer1.asmx"></asp:ServiceReference>
                <asp:ServiceReference Path="../WebService/SearchList.asmx"></asp:ServiceReference>
            </Services>
        </asp:ScriptManager>

        <script type="text/javascript" language="javascript">
            //    Sys.WebForms.PageRequestManager.getInstance().add_endRequest(EndRequestHandler);
            //    function EndRequestHandler(sender, args){
            //        if (args.get_error() != undefined){
            //            args.set_errorHandled(true);
            //        }
            //    }
        </script>

        <asp:HiddenField ID="hidAddXML" runat="server" Value="" />
        <asp:HiddenField ID="hidUpdateXML" runat="server" Value="" />
        <asp:UpdatePanel ID="UpdatePanelSecond" runat="server" UpdateMode="Conditional" ChildrenAsTriggers="False"
            RenderMode="Inline">
            <ContentTemplate>
                <div id="qsxFitRoot"><div class="qsx-page qtn-app">
                <%-- Blue page-header card (matches the Quotation redesign) --%>
                <div class="qsx-header">
                    <div class="qsx-header__left">
                        <div class="qsx-header__icon">&#129534;</div>
                        <div>
                            <div class="qs-title">Invoice</div>
                            <div class="qs-subtitle">Sales / Transaction Entry</div>
                        </div>
                    </div>
                    <div class="qsx-header__right">
                        <%-- Action bar (AMDVC + Collection Plan) relocated from the old bottom bar.
                             pnlAMDVC is shown/hidden server-side, so the whole panel moves as one. --%>
                        <asp:Panel ID="pnlAMDVC" runat="server">
                            <div class="qsx-header__actions qsx-header__actions--stack">
                                <div class="qsx-header__actions-row">
                                    <asp:UpdatePanel ID="UpdatePanelCtrl" runat="server" UpdateMode="conditional">
                                        <ContentTemplate>
                                            <usrctrl:AMDVC ID="AMDVC" runat="server"></usrctrl:AMDVC>
                                        </ContentTemplate>
                                    </asp:UpdatePanel>
                                </div>
                                <div class="qsx-header__actions-row">
                                    <asp:Panel ID="PnlCP" runat="server">
                                        <input id="btnCollectionPlan" class="btn" tabindex="80" type="button" onclick="fnCollectionPlan();"
                                            value="Collection Plan" runat="server" />
                                    </asp:Panel>
                                </div>
                            </div>
                            <asp:Label ID="lblErrorMessage" runat="server" Font-Bold="true" ForeColor="Red"></asp:Label>
                        </asp:Panel>
                        <span class="qsx-lastno" title="Previous invoice number">
                            Last:&nbsp;
                            <asp:UpdatePanel ID="pnlprevinvno" runat="server" ChildrenAsTriggers="false" UpdateMode="Conditional">
                                <ContentTemplate>
                                    <asp:Label ID="lblprevinvno" runat="server" Text="" CssClass="lbl_invoice"></asp:Label>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </span>
                    </div>
                </div>
                <table class="bor_table" cellspacing="0" cellpadding="0" width="950" align="center"
                    border="0">
                    <tbody>
                        <tr style="display:none;">
                            <td class="head">Invoice
                            </td>
                        </tr>
                        <tr>
                            <td height="20">
                                <asp:UpdatePanel ID="pnlHidden" runat="server" RenderMode="Inline" ChildrenAsTriggers="False"
                                    UpdateMode="Conditional">
                                    <ContentTemplate>
                                        <asp:HiddenField ID="hidbranch" runat="server"></asp:HiddenField>
                                        <asp:HiddenField ID="hidpyear" runat="server"></asp:HiddenField>
                                        <asp:HiddenField ID="hidpb" runat="server"></asp:HiddenField>
                                        <asp:HiddenField ID="hidcustomerid" runat="server"></asp:HiddenField>
                                        <asp:HiddenField ID="hidOtherDelete" runat="server"></asp:HiddenField>
                                        <asp:HiddenField ID="Hid_ChangeIndex" runat="server" Value="0"></asp:HiddenField>
                                        <asp:HiddenField ID="Hidvat_tax" runat="server"></asp:HiddenField>
                                        <asp:HiddenField ID="hidqtyoverride" runat="server" Value="0"></asp:HiddenField>
                                        <asp:HiddenField ID="hidBAChange" runat="server"></asp:HiddenField>
                                        <asp:HiddenField ID="hidGridFill" runat="server"></asp:HiddenField>
                                        <asp:HiddenField ID="HidPopUp" runat="server"></asp:HiddenField>
                                        <asp:HiddenField ID="hidreateoverride" runat="server" Value="0"></asp:HiddenField>
                                        <asp:HiddenField ID="hidMaxUomScale" runat="server"></asp:HiddenField>
                                        <asp:HiddenField ID="hidGridFormat" runat="server"></asp:HiddenField>
                                        <asp:HiddenField ID="hidservicetaxpercent" runat="server" Value="0"></asp:HiddenField>
                                        <asp:HiddenField ID="hidswacchtaxpercent" runat="server" Value="0"></asp:HiddenField>
                                        <asp:HiddenField ID="hidKrishitaxPercent" runat="server" Value="0"></asp:HiddenField>
                                        <asp:HiddenField ID="hidservicetaxyesno" runat="server"></asp:HiddenField>
                                        <asp:HiddenField ID="hidDate" runat="server"></asp:HiddenField>
                                        <asp:HiddenField ID="customerselected" runat="server" OnValueChanged="customerselected_ValueChanged"></asp:HiddenField>
                                        <asp:HiddenField ID="formreset" runat="server" OnValueChanged="formreset_ValueChanged"></asp:HiddenField>
                                        <asp:HiddenField ID="taxpercent" runat="server" Value="0"></asp:HiddenField>
                                        <asp:HiddenField ID="hidGridFormatLabour" runat="server"></asp:HiddenField>
                                        <asp:HiddenField ID="hidGridFormatOC" runat="server"></asp:HiddenField>
                                        <asp:HiddenField ID="hidPrintPrePrint" runat="server"></asp:HiddenField>
                                        <asp:HiddenField ID="hidOnlineSaleOrder" runat="server"></asp:HiddenField>
                                        <asp:HiddenField ID="hidOnlineSaleOrderID" runat="server"></asp:HiddenField>
                                        <asp:HiddenField ID="hidAgainsPInvNo" runat="server"></asp:HiddenField>
                                        <asp:HiddenField ID="hidProformaInvoiceID" runat="server"></asp:HiddenField>
                                        <asp:HiddenField ID="hidpageUnload" runat="Server"></asp:HiddenField>
                                        <asp:HiddenField ID="hidsono" runat="server"></asp:HiddenField>
                                        <asp:HiddenField ID="hidGridFillsono" runat="server"></asp:HiddenField>
                                        <asp:HiddenField ID="hidShowAllItems" runat="server"></asp:HiddenField>
                                        <asp:HiddenField ID="HidSerialType" runat="server"></asp:HiddenField>
                                        <asp:HiddenField ID="HidSerialNo" runat="Server"></asp:HiddenField>
                                        <asp:HiddenField ID="HidSoQty" runat="Server"></asp:HiddenField>
                                        <asp:HiddenField ID="HidSoPack" runat="Server"></asp:HiddenField>
                                        <asp:HiddenField ID="HidSoScale" runat="Server"></asp:HiddenField>
                                        <asp:HiddenField ID="HidItemID" runat="Server"></asp:HiddenField>
                                        <asp:HiddenField ID="HidSODetailID" runat="Server"></asp:HiddenField>
                                        <asp:HiddenField ID="HidSNoSessionAdd" runat="Server"></asp:HiddenField>
                                        <asp:HiddenField ID="HidSNoType" runat="Server"></asp:HiddenField>
                                        <asp:HiddenField ID="HidSerialFlag" runat="Server"></asp:HiddenField>
                                        <asp:HiddenField ID="hidSerialSessClear" runat="server"></asp:HiddenField>
                                        <asp:HiddenField ID="hid_RowEdit" runat="Server"></asp:HiddenField>
                                        <asp:HiddenField ID="HidSNoSessionClear" runat="Server"></asp:HiddenField>
                                        <asp:HiddenField ID="hid_RowStatus" runat="Server"></asp:HiddenField>
                                        <asp:HiddenField ID="HidPartNumber" runat="Server"></asp:HiddenField>
                                        <asp:HiddenField ID="hidGSTApplicable" runat="server"></asp:HiddenField>
                                        <asp:HiddenField ID="hidCustomerStateID" runat="server"></asp:HiddenField>
                                        <asp:HiddenField ID="hidCustomerGST" runat="server"></asp:HiddenField>
                                        <asp:HiddenField ID="hidCountryID" runat="server"></asp:HiddenField>
                                        <asp:HiddenField ID="hidOtherChargeTax" runat="Server"></asp:HiddenField>
                                        <asp:HiddenField ID="hidAgainstNo" runat="server" />
                                        <asp:HiddenField ID="hid_GSTBillType" runat="Server"></asp:HiddenField>
                                        <asp:HiddenField ID="hidFAFlag" runat="server" />
                                        <asp:HiddenField ID="hidGrandTotalAmount" runat="server" />
                                        <asp:HiddenField ID="hidChkPlan" runat="server" />
                                        <asp:HiddenField ID="hidOptWOApproval" runat="server"></asp:HiddenField>
                                        <asp:HiddenField ID="hidOptWODelDate" runat="server"></asp:HiddenField>
                                        <asp:HiddenField ID="hidEmpID" runat="server"></asp:HiddenField>
                                        <asp:HiddenField ID="hidEmpName" runat="server"></asp:HiddenField>
                                        <asp:HiddenField ID="hidUserRole" runat="server" />
                                        <asp:HiddenField ID="hidApproved" runat="server" />
                                        <asp:HiddenField ID="hidCollectionIncharge" runat="server" />
                                        <asp:HiddenField ID="hidCollectionInchargeID" runat="server" />
                                        <asp:HiddenField ID="hidApprovedName" runat="server" />
                                        <asp:HiddenField ID="hidApprovedID" runat="server" />
                                        <asp:HiddenField ID="hidokGrid" runat="server" />
                                        <asp:HiddenField ID="hidStrErrmsg" runat="server" />
                                        <asp:HiddenField ID="hidErrmsg" runat="server" />
                                        <asp:HiddenField ID="hidAppdate" runat="server" />
                                        <asp:HiddenField ID="hidApprovedDate" runat="server" />
                                        <asp:HiddenField ID="HidCustPanNo" runat="server" />
                                        <asp:HiddenField ID="HidCompPanNo" runat="server" />
                                        <asp:HiddenField ID="HidSTkClear" runat="server"></asp:HiddenField>
                                        <!---------------Session handling  'Sabari-5-jul-24------------>

                                        <asp:HiddenField ID="hidinvoiceflag" runat="Server"></asp:HiddenField>
                                        <asp:HiddenField ID="hidGID" runat="Server"></asp:HiddenField>
                                        <!---------------Session handling  'Sabari-5-jul-24------------>
                                        <asp:HiddenField ID="hidIRN" runat="server" />
                                        <asp:HiddenField ID="hidCustomerGSTNo" runat="server" />
                                        <asp:HiddenField ID="hidEInvoice" runat="server" />
                                        <asp:HiddenField ID="HidUpv" runat="server" />
                                        <asp:HiddenField ID="hidSRRaised" runat="server" />
                                        <asp:HiddenField ID="hidEinvoiceApplicable" runat="server"></asp:HiddenField>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </td>
                        </tr>
                        <!--top-->
                        <tr>
                            <td>
                                <div class="qs-card qs-gap qsx-headcard">
                                    <div class="qs-section-hd"><div class="qs-section-hd__dot"></div>Header Details</div>
                                    <div class="qs-card__body">
                                    <div class="qsx-head-grid">
                                        <!--Left-->
                                        <div class="qsx-col">
                                            <div class="qs-form-row">
                                                <div class="qs-form-row__label"><span class="qs-label">Sale Type</span></div>
                                                <div class="qs-form-row__ctrl">
                                                    <asp:DropDownList ID="cboSaleType" runat="server" CssClass="txtbox" Width="104" TabIndex="1">
                                                        <asp:ListItem Value="1" Text="Default"></asp:ListItem>
                                                        <asp:ListItem Value="2" Text="E1 Sales"></asp:ListItem>
                                                    </asp:DropDownList>
                                                </div>
                                            </div>
                                            <div class="qsx-topgrid">
                                                <div class="qs-form-row">
                                                    <div class="qs-form-row__label"><span class="qs-label">V.No</span></div>
                                                    <div class="qs-form-row__ctrl">
                                                        <asp:UpdatePanel ID="upnlVNo" runat="server" RenderMode="Inline" ChildrenAsTriggers="False" UpdateMode="Conditional">
                                                            <ContentTemplate>
                                                                <asp:TextBox ID="txtVNO" TabIndex="1" runat="server" CssClass="txtbox_no" Width="100" onkeypress="return PrecessKeyNumeric(this,event)" MaxLength="5"></asp:TextBox>
                                                            </ContentTemplate>
                                                        </asp:UpdatePanel>
                                                    </div>
                                                </div>
                                                <div class="qs-form-row">
                                                    <div class="qs-form-row__label"><span class="qs-label">Date</span></div>
                                                    <div class="qs-form-row__ctrl">
                                                        <asp:UpdatePanel ID="UpdatePaneldate" runat="server" RenderMode="Inline" ChildrenAsTriggers="False" UpdateMode="Conditional">
                                                            <ContentTemplate>
                                                                <div class="qsx-igrp">
                                                                    <asp:TextBox ID="txtDate" TabIndex="2" runat="server" CssClass="txtbox_disable" ReadOnly="True" MaxLength="50" BorderWidth="1px" Enabled="false"></asp:TextBox>
                                                                    <div style="position: relative; display: inline-block;" id="divdt" runat="server">
                                                                        <button id="btndt" class="btn" tabindex="3" type="reset" causesvalidation="false" title="Pick date">&#128197;</button>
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
                                                    <div class="qsx-igrp">
                                                        <div class="qsx-sl">
                                                            <usrctrl:SearchList ID="usrctrlCustomer" UsrCtrlListWidth="450" TabIndex="5" runat="server" ValidateJsFn="fnCustomerValidate();" ItemSelectedJsFn="fncustomerselected();" IDFieldName="CustomerID" FirstInstance="true" DelayTime="250" ContentID="ContentPlaceHolder1" MasterID="IdeatecTransaction" PmtrName="CustomerName" PmtrType="DbTypeVarChar" TextFieldName="Name" SPName="SP_CustSearch" ScriptRegistration="INLINEBLOCK" ListHeight="200" MaxLength="50" UsrCtrlWidth="288" UsrCtrlMaxLength="50" WebFunctionName="GetCustData" WebServiceName="InvoiceServiceVer1"></usrctrl:SearchList>
                                                        </div>
                                                        <input id="btnSearch" class="btn" tabindex="0" onclick="fnCustomerSearch(1);" type="button" value="..." runat="server" />
                                                        <input id="btnnew" class="btn" tabindex="0" onclick="fnCustomerSearch(2);" type="button" value="New" runat="server" />
                                                    </div>
                                                </div>
                                            </div>
                                            <div class="qs-form-row qs-form-row--top">
                                                <div class="qs-form-row__label"><span class="qs-label">Address</span></div>
                                                <div class="qs-form-row__ctrl">
                                                    <asp:TextBox ID="txtAddress" runat="server" Enabled="false" ReadOnly="True" TextMode="multiline" Height="61" Width="288" CssClass="txtbox_bold" TabIndex="7"></asp:TextBox>
                                                </div>
                                            </div>
                                            <div class="qs-form-row qs-form-row--top">
                                                <div class="qs-form-row__label"><span class="qs-label">Delivery Address</span></div>
                                                <div class="qs-form-row__ctrl">
                                                    <asp:TextBox ID="txtDeliveryAddress" runat="server" TextMode="multiline" Height="61" Width="288" CssClass="txtbox_bold" TabIndex="19"></asp:TextBox>
                                                </div>
                                            </div>
                                        </div>
                                        <!--End Left-->
                                        <!--Right-->
                                        <div class="qsx-col">
                                            <asp:Label ID="lblStatus" runat="server" CssClass="status_lbl"></asp:Label>
                                            <div class="qsx-topspacer"></div>
                                            <div class="qs-form-row">
                                                <div class="qs-form-row__label"><span class="qs-label">Reference</span></div>
                                                <div class="qs-form-row__ctrl">
                                                    <asp:UpdatePanel ID="UpnlRef" runat="server" RenderMode="Inline" ChildrenAsTriggers="False" UpdateMode="Conditional">
                                                        <ContentTemplate>
                                                            <asp:TextBox ID="txtReference" TabIndex="4" runat="server" CssClass="txtbox_big" Width="280" MaxLength="100"></asp:TextBox>
                                                        </ContentTemplate>
                                                    </asp:UpdatePanel>
                                                </div>
                                            </div>
                                            <div class="qs-form-row">
                                                <div class="qs-form-row__label"><span class="qs-label">Stock Point</span></div>
                                                <div class="qs-form-row__ctrl">
                                                    <asp:UpdatePanel ID="pnlstockpoint" runat="server" UpdateMode="conditional">
                                                        <ContentTemplate>
                                                            <asp:DropDownList ID="cboStockPoint" onchange="fnStockPointChange();" TabIndex="6" runat="server" CssClass="txtbox_big" Width="230"></asp:DropDownList>
                                                        </ContentTemplate>
                                                    </asp:UpdatePanel>
                                                </div>
                                            </div>
                                            <div class="qs-form-row">
                                                <div class="qs-form-row__label"><span class="qs-label">Sales Executive</span></div>
                                                <div class="qs-form-row__ctrl">
                                                    <div class="qsx-igrp">
                                                        <div class="qsx-sl">
                                                            <usrctrl:SearchList ID="ExecutiveSearch" TabIndex="8" runat="server" ItemSelectedJsFn="fnExecutiveselected();" DelayTime="250" ListHeight="200" UsrCtrlWidth="226" UsrCtrlMaxLength="50" WebFunctionName="GetExeData" WebServiceName="InvoiceServiceVer1" ValidateJsFn="fnExecutiveValidate();"></usrctrl:SearchList>
                                                        </div>
                                                        <input id="btnSearchExe" class="btn" tabindex="0" type="button" value="..." runat="server" />
                                                        <asp:Button ID="btnSalesNew" TabIndex="0" runat="server" CssClass="btn" Text="New" OnClientClick="fnopenexecutive();"></asp:Button>
                                                    </div>
                                                </div>
                                            </div>
                                            <div class="qs-form-row">
                                                <div class="qs-form-row__label"></div>
                                                <div class="qs-form-row__ctrl">
                                                    <div class="qsx-igrp" style="flex-wrap: wrap;">
                                                        <asp:UpdatePanel ID="pnlisGST" runat="server" RenderMode="Inline" ChildrenAsTriggers="False" UpdateMode="Conditional">
                                                            <ContentTemplate>
                                                                <asp:CheckBox ID="chkisGST" onclick="cboGST()" runat="server" CssClass="lbl_chk" TabIndex="9" Text="Is GST?"></asp:CheckBox>
                                                            </ContentTemplate>
                                                        </asp:UpdatePanel>
                                                        <asp:UpdatePanel ID="pnlISVat" runat="server" RenderMode="Inline" ChildrenAsTriggers="False" UpdateMode="Conditional">
                                                            <ContentTemplate>
                                                                <asp:CheckBox ID="chkIsVat" TabIndex="10" onclick="cbovatED()" runat="server" CssClass="lbl_chk" Text="Is Vat?"></asp:CheckBox>
                                                                <span class="qs-label" style="margin-left:8px;">Tax</span>
                                                                <asp:DropDownList ID="cboTax" TabIndex="11" runat="server" CssClass="txtbox_big" Width="105" onchange="cbovatED()"></asp:DropDownList>
                                                            </ContentTemplate>
                                                        </asp:UpdatePanel>
                                                    </div>
                                                </div>
                                            </div>
                                            <div class="qs-form-row">
                                                <div class="qs-form-row__label"></div>
                                                <div class="qs-form-row__ctrl">
                                                    <div class="qsx-igrp" style="flex-wrap: wrap;">
                                                        <asp:CheckBox ID="chkForm17" TabIndex="12" runat="server" CssClass="lbl_chk" Text="Form17"></asp:CheckBox>
                                                        <span class="qs-label" style="margin-left:8px;">Against</span>
                                                        <asp:DropDownList ID="cboBillAgainst" TabIndex="13" runat="server" CssClass="txtbox" Width="105" onchange="BillAgainstChanged()"></asp:DropDownList>
                                                        <asp:UpdatePanel ID="upnllblNo" runat="server" RenderMode="Inline" ChildrenAsTriggers="False" UpdateMode="Conditional">
                                                            <ContentTemplate>
                                                                <asp:Label ID="lblNo" runat="server" Text="No" CssClass="lbl"></asp:Label>
                                                            </ContentTemplate>
                                                        </asp:UpdatePanel>
                                                        <asp:UpdatePanel ID="upnlNo" runat="server" RenderMode="Inline" ChildrenAsTriggers="False" UpdateMode="Conditional">
                                                            <ContentTemplate>
                                                                <asp:DropDownList ID="cboNo" runat="server" onchange="AgainstNoChange();" CssClass="txtbox"></asp:DropDownList>
                                                            </ContentTemplate>
                                                        </asp:UpdatePanel>
                                                    </div>
                                                </div>
                                            </div>
                                            <div class="qs-form-row">
                                                <div class="qs-form-row__label"><span class="qs-label">GSTBillType</span></div>
                                                <div class="qs-form-row__ctrl">
                                                    <asp:UpdatePanel ID="upGstBillType" runat="server" UpdateMode="Conditional">
                                                        <ContentTemplate>
                                                            <asp:DropDownList ID="cboGSTBillType" runat="server" CssClass="txtbox" onchange="GSTBillTypeChange();" TabIndex="18" Width="200">
                                                                <asp:ListItem Text="Select" Value="-1"></asp:ListItem>
                                                                <asp:ListItem Text="Regular" Value="1"></asp:ListItem>
                                                                <asp:ListItem Text="SEZ WO Payment" Value="2"></asp:ListItem>
                                                                <asp:ListItem Text="SEZ With Payment" Value="3"></asp:ListItem>
                                                                <asp:ListItem Text="WO Tax" Value="4"></asp:ListItem>
                                                                <asp:ListItem Text="With Tax" Value="5"></asp:ListItem>
                                                            </asp:DropDownList>
                                                        </ContentTemplate>
                                                    </asp:UpdatePanel>
                                                </div>
                                            </div>
                                            <div class="qs-form-row">
                                                <div class="qs-form-row__label"><span class="qs-label">Ideatec Incharge</span></div>
                                                <div class="qs-form-row__ctrl">
                                                    <div class="qsx-sl">
                                                        <usrctrl:SearchList ID="usrctrlIdeatecIncharge" TabIndex="16" runat="server" DelayTime="250" ListHeight="200" UsrCtrlWidth="280" UsrCtrlMaxLength="50" WebFunctionName="GetDataIdeatechIncharge" WebServiceName="InvoiceServiceVer1"></usrctrl:SearchList>
                                                    </div>
                                                </div>
                                            </div>
                                            <asp:Panel ID="pnlPInvNo" runat="server">
                                                <div class="qs-form-row">
                                                    <div class="qs-form-row__label"><span class="qs-label">Proforma Invoice NO</span></div>
                                                    <div class="qs-form-row__ctrl">
                                                        <div class="qsx-sl">
                                                            <usrctrl:SearchList ID="usrctrlProINVNo" runat="server" IDFieldName="ProformaInvoiceID" TabIndex="14" UsrCtrlWidth="226" MaxLength="50" ListHeight="200" DelayTime="250" ItemSelectedJsFn="fnProINVNoselected();" ValidateJsFn="fnProINVNoValidate();" WebFunctionName="fnProformaInvoiceNO" WebServiceName="InvoiceServiceVer1"></usrctrl:SearchList>
                                                        </div>
                                                    </div>
                                                </div>
                                            </asp:Panel>
                                        </div>
                                        <!--End Right-->
                                    </div><%-- /qsx-head-grid --%>
                                    </div><%-- /qs-card__body --%>
                                </div><%-- /qs-card Header Details --%>
                            </td>
                        </tr>
                        <!--end top-->
                        <!--middle-->
                        <tr>
                            <td>
                                <table class="qsx-gridwrap" cellspacing="0" cellpadding="0" width="950" border="0">
                                    <tbody>
                                        <tr>
                                            <td height="20"></td>
                                        </tr>
                                        <!--itemgrid-->
                                        <tr>
                                            <td align="left">
                                                <div class="qs-card qs-gap">
                                                    <div class="qs-section-hd"><div class="qs-section-hd__dot"></div>Line Items</div>
                                                    <div class="qs-card__body" id="qsxLineBody" style="padding: 8px; overflow-x: auto; max-width: 100%;">
                                                        <asp:UpdatePanel ID="pnlItemGrid" runat="server" UpdateMode="Conditional">
                                                            <ContentTemplate>
                                                                <asp:Panel ID="pnlTHIRDLEVEL" runat="server">
                                                                    <asp:Label ID="lblmsgdisplay" runat="server" CssClass="error_msg"></asp:Label>
                                                                    <usrctrl:GRID ID="THIRDLEVEL" runat="server"></usrctrl:GRID>
                                                                </asp:Panel>
                                                            </ContentTemplate>
                                                        </asp:UpdatePanel>
                                                    </div>
                                                </div>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td height="20"></td>
                                        </tr>
                                        <!--enditemgrid-->
                                        <!--labourchargesgrid-->
                                        <tr>
                                            <td>
                                                <asp:Panel ID="pLabour" runat="server">
                                                    <table cellspacing="0" cellpadding="0" width="950" border="0">
                                                        <tbody>
                                                            <tr>
                                                                <td>
                                                                    <asp:UpdatePanel ID="pnllblLabour" runat="server" RenderMode="Inline" ChildrenAsTriggers="False"
                                                                        UpdateMode="Conditional">
                                                                        <ContentTemplate>
                                                                            <asp:Label ID="lblLabour" runat="server" CssClass="hiddencol">LABOUR CHARGES</asp:Label>
                                                                        </ContentTemplate>
                                                                    </asp:UpdatePanel>
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td style="height: 197px">
                                                                    <asp:UpdatePanel ID="pnlLabour" runat="server" UpdateMode="Conditional">
                                                                        <ContentTemplate>
                                                                            <asp:GridView ID="gvLabour" runat="server" AutoGenerateColumns="False" ShowFooter="True">
                                                                                <FooterStyle CssClass="grd_head"></FooterStyle>
                                                                                <Columns>
                                                                                    <asp:BoundField DataField="SNO" HeaderText="SNo">
                                                                                        <ItemStyle HorizontalAlign="Center"></ItemStyle>
                                                                                    </asp:BoundField>
                                                                                    <asp:BoundField DataField="JobNo" HeaderText="Job No"></asp:BoundField>
                                                                                    <asp:BoundField DataField="Description" HeaderText="Description">
                                                                                        <ItemStyle HorizontalAlign="Left"></ItemStyle>
                                                                                    </asp:BoundField>
                                                                                    <asp:BoundField HtmlEncode="False" DataFormatString="{0:F2}" DataField="Amount" HeaderText="Fixed Amount">
                                                                                        <ItemStyle HorizontalAlign="Right" VerticalAlign="Middle"></ItemStyle>
                                                                                    </asp:BoundField>
                                                                                    <asp:BoundField HtmlEncode="False" DataFormatString="{0:F2}" DataField="Amount_Item"
                                                                                        HeaderText="Labour Charge">
                                                                                        <ItemStyle HorizontalAlign="Right"></ItemStyle>
                                                                                        <FooterStyle HorizontalAlign="Right" VerticalAlign="Middle"></FooterStyle>
                                                                                    </asp:BoundField>
                                                                                    <asp:BoundField HtmlEncode="False" DataFormatString="{0:F2}" DataField="Amount_TaxPer"
                                                                                        HeaderText="S.Tax %">
                                                                                        <ItemStyle HorizontalAlign="Right" VerticalAlign="Middle"></ItemStyle>
                                                                                        <HeaderStyle HorizontalAlign="Center" VerticalAlign="Middle"></HeaderStyle>
                                                                                    </asp:BoundField>
                                                                                    <asp:BoundField HtmlEncode="False" DataFormatString="{0:F2}" DataField="Amount_Tax"
                                                                                        HeaderText="S.Tax">
                                                                                        <ItemStyle HorizontalAlign="Right"></ItemStyle>
                                                                                        <FooterStyle HorizontalAlign="Right" VerticalAlign="Middle"></FooterStyle>
                                                                                    </asp:BoundField>
                                                                                    <asp:BoundField HtmlEncode="False" DataFormatString="{0:F2}" DataField="SwachhB_Cess_Per"
                                                                                        HeaderText="SBC.Tax %">
                                                                                        <ItemStyle HorizontalAlign="Right"></ItemStyle>
                                                                                        <FooterStyle HorizontalAlign="Right" VerticalAlign="Middle"></FooterStyle>
                                                                                    </asp:BoundField>
                                                                                    <asp:BoundField HtmlEncode="False" DataFormatString="{0:F2}" DataField="SwachhB_Cess_Amount"
                                                                                        HeaderText="SBC.Tax">
                                                                                        <ItemStyle HorizontalAlign="Right"></ItemStyle>
                                                                                        <FooterStyle HorizontalAlign="Right" VerticalAlign="Middle"></FooterStyle>
                                                                                    </asp:BoundField>
                                                                                    <asp:BoundField HtmlEncode="False" DataFormatString="{0:F2}" DataField="Krishi_Kalyan_Cess_Per"
                                                                                        HeaderText="KKC.Tax %">
                                                                                        <ItemStyle HorizontalAlign="Right"></ItemStyle>
                                                                                        <FooterStyle HorizontalAlign="Right" VerticalAlign="Middle"></FooterStyle>
                                                                                    </asp:BoundField>
                                                                                    <asp:BoundField HtmlEncode="False" DataFormatString="{0:F2}" DataField="Krishi_Kalyan_Cess_Amount"
                                                                                        HeaderText="KKC.Tax">
                                                                                        <ItemStyle HorizontalAlign="Right"></ItemStyle>
                                                                                        <FooterStyle HorizontalAlign="Right" VerticalAlign="Middle"></FooterStyle>
                                                                                    </asp:BoundField>
                                                                                    <asp:BoundField HtmlEncode="False" DataFormatString="{0:F2}" DataField="Amount" HeaderText="Total Amount">
                                                                                        <ItemStyle HorizontalAlign="Right" VerticalAlign="Middle"></ItemStyle>
                                                                                        <FooterStyle HorizontalAlign="Right" VerticalAlign="Middle"></FooterStyle>
                                                                                    </asp:BoundField>
                                                                                </Columns>
                                                                                <RowStyle CssClass="grd_content"></RowStyle>
                                                                                <HeaderStyle CssClass="grd_head"></HeaderStyle>
                                                                                <AlternatingRowStyle CssClass="grd_altcolrs"></AlternatingRowStyle>
                                                                            </asp:GridView>
                                                                        </ContentTemplate>
                                                                    </asp:UpdatePanel>
                                                                </td>
                                                            </tr>
                                                        </tbody>
                                                    </table>
                                                </asp:Panel>
                                            </td>
                                        </tr>
                                        <!--end labourchargesgrid-->
                                        <!--labourcharges1-->
                                        <tr>
                                            <td>
                                                <asp:UpdatePanel ID="upnlLabFour" runat="server" UpdateMode="Conditional">
                                                    <ContentTemplate>
                                                        <asp:Panel ID="pnlFOURTHLEVEL" runat="server">
                                                            <usrctrl:Labour ID="FOURTHLEVEL" runat="server" cssclass="hiddencol"></usrctrl:Labour>
                                                        </asp:Panel>
                                                    </ContentTemplate>
                                                </asp:UpdatePanel>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td height="20"></td>
                                        </tr>
                                        <!--end labourcharges1-->
                                    </tbody>
                                </table>
                            </td>
                        </tr>
                        <!--end middle-->
                        <!--middle1-->
                        <tr>
                            <td>
                                <div class="qsx-totals-grid">
                                    <%-- Tax Summary --%>
                                    <div class="qs-card qsx-subcard">
                                        <div class="qs-section-hd"><div class="qs-section-hd__dot"></div>Tax Summary</div>
                                        <div class="qs-card__body">
                                            <asp:UpdatePanel ID="pnlTax" runat="server" UpdateMode="Conditional">
                                                <ContentTemplate>
                                                    <asp:GridView ID="gvtax" runat="server" AutoGenerateColumns="False">
                                                        <RowStyle CssClass="grd_content"></RowStyle>
                                                        <Columns>
                                                            <asp:BoundField DataField="TaxType" HeaderText="TaxType" HtmlEncode="false" FooterStyle-HorizontalAlign="Left">
                                                                <ItemStyle HorizontalAlign="Left" VerticalAlign="Middle"></ItemStyle>
                                                            </asp:BoundField>
                                                            <asp:BoundField DataField="Ass.Value" HeaderText="Ass.Value" HtmlEncode="false" DataFormatString="{0:F2}">
                                                                <ItemStyle HorizontalAlign="Right" VerticalAlign="Middle"></ItemStyle>
                                                            </asp:BoundField>
                                                            <asp:BoundField DataField="%" HeaderText="Tax %" HtmlEncode="false" DataFormatString="{0:F2}">
                                                                <ItemStyle HorizontalAlign="Right" VerticalAlign="Middle"></ItemStyle>
                                                            </asp:BoundField>
                                                            <asp:BoundField DataField="Amount" HeaderText="Amount" HtmlEncode="false" DataFormatString="{0:F2}">
                                                                <ItemStyle HorizontalAlign="Right" VerticalAlign="Middle"></ItemStyle>
                                                            </asp:BoundField>
                                                        </Columns>
                                                        <HeaderStyle CssClass="grd_head"></HeaderStyle>
                                                        <AlternatingRowStyle CssClass="grd_altcolrs"></AlternatingRowStyle>
                                                    </asp:GridView>
                                                </ContentTemplate>
                                            </asp:UpdatePanel>
                                        </div>
                                    </div>
                                    <%-- Other Charges --%>
                                    <div class="qs-card qsx-subcard">
                                        <div class="qs-section-hd"><div class="qs-section-hd__dot"></div>Other Charges</div>
                                        <div class="qs-card__body">
                                            <asp:UpdatePanel ID="pnlOTherCharges" runat="server" UpdateMode="Conditional">
                                                <ContentTemplate>
                                                    <uc3:UsrCtrlOtherCharges ID="FIFTHLEVEL" runat="server"></uc3:UsrCtrlOtherCharges>
                                                </ContentTemplate>
                                            </asp:UpdatePanel>
                                        </div>
                                    </div>
                                    <%-- Order Summary --%>
                                    <div class="qs-card qsx-subcard qsx-ordercard">
                                        <div class="qs-section-hd"><div class="qs-section-hd__dot"></div>Order Summary</div>
                                        <div class="qs-card__body">
                                            <asp:UpdatePanel ID="pnlGridTotal" runat="server" UpdateMode="Conditional">
                                                <ContentTemplate>
                                                    <asp:GridView ID="gvtotal" runat="server" AutoGenerateColumns="False" ShowHeader="False" CssClass="qsx-ordersummary">
                                                        <Columns>
                                                            <asp:BoundField DataField="Description" HeaderText="Description"></asp:BoundField>
                                                            <asp:BoundField DataField="Amount" HeaderText="Total Amount">
                                                                <ItemStyle HorizontalAlign="Right" VerticalAlign="Middle"></ItemStyle>
                                                            </asp:BoundField>
                                                        </Columns>
                                                        <RowStyle CssClass="grd_content"></RowStyle>
                                                        <HeaderStyle CssClass="grd_head"></HeaderStyle>
                                                        <AlternatingRowStyle CssClass="grd_altcolrs"></AlternatingRowStyle>
                                                    </asp:GridView>
                                                </ContentTemplate>
                                            </asp:UpdatePanel>
                                        </div>
                                    </div>
                                </div>
                            </td>
                        </tr>
                        <tr>
                            <td height="20"></td>
                        </tr>
                        <!--endmiddle1-->
                        <!--bottom-->
                        <tr>
                            <td>
                                <div class="qs-card qs-gap qsx-headcard">
                                    <div class="qs-section-hd"><div class="qs-section-hd__dot"></div>Additional Details</div>
                                    <div class="qs-card__body">
                                    <div class="qsx-head-grid">
                                        <!--Left-->
                                        <div class="qsx-col">
                                            <div class="qs-form-row qs-form-row--top">
                                                <div class="qs-form-row__label"><span class="qs-label">Remarks</span></div>
                                                <div class="qs-form-row__ctrl">
                                                    <asp:TextBox ID="txtRemarks" TabIndex="76" runat="server" CssClass="txtbox" Width="290" TextMode="MultiLine" Height="40"></asp:TextBox>
                                                </div>
                                            </div>
                                            <div class="qs-form-row">
                                                <div class="qs-form-row__label"><span class="qs-label">Prepared by</span></div>
                                                <div class="qs-form-row__ctrl">
                                                    <div class="qsx-sl">
                                                        <usrctrl:SearchList ID="Preaparedby" TabIndex="78" runat="server" ItemSelectedJsFn="" DelayTime="250" ListHeight="200" UsrCtrlWidth="226" UsrCtrlMaxLength="50" WebFunctionName="fnExecutives" WebServiceName="InvoiceServiceVer1"></usrctrl:SearchList>
                                                    </div>
                                                </div>
                                            </div>
                                        </div>
                                        <!--End Left-->
                                        <!--Right-->
                                        <div class="qsx-col">
                                            <div class="qs-form-row">
                                                <div class="qs-form-row__label"><span class="qs-label">Invoice Type</span></div>
                                                <div class="qs-form-row__ctrl">
                                                    <div class="qsx-igrp" style="flex-wrap: wrap;">
                                                        <asp:DropDownList ID="cboInvoiceType" TabIndex="77" runat="server" CssClass="txtbox_big" Width="100" onchange="invtypechange()">
                                                            <asp:ListItem Value="-1">Select</asp:ListItem>
                                                            <asp:ListItem Value="1">Cash</asp:ListItem>
                                                            <asp:ListItem Value="2" Selected="True">Credit</asp:ListItem>
                                                            <%--  <asp:ListItem Value="3">Card</asp:ListItem>
                                                            <asp:ListItem Value="4">OnLineSales</asp:ListItem>--%>
                                                        </asp:DropDownList>
                                                        <asp:Panel ID="pnlCash" runat="server">
                                                            <img src="../images/cash_animated.gif" />
                                                        </asp:Panel>
                                                        <asp:Panel ID="pnlCredit" runat="server">
                                                            <img src="../images/credit_animated.gif" />
                                                        </asp:Panel>
                                                    </div>
                                                </div>
                                            </div>
                                            <asp:Panel ID="pnlShipping" runat="server">
                                                <div class="qs-form-row">
                                                    <div class="qs-form-row__label"><span class="qs-label">Shipping Bill No</span></div>
                                                    <div class="qs-form-row__ctrl">
                                                        <asp:TextBox ID="txtShippingNo" TabIndex="76" runat="server" CssClass="txtbox" Width="100"></asp:TextBox>
                                                    </div>
                                                </div>
                                                <div class="qs-form-row">
                                                    <div class="qs-form-row__label"><span class="qs-label">Shipping Bill Date</span></div>
                                                    <div class="qs-form-row__ctrl">
                                                        <asp:UpdatePanel ID="UpdatePanelShippingdate" runat="server" UpdateMode="Conditional">
                                                            <ContentTemplate>
                                                                <div class="qsx-igrp">
                                                                    <asp:TextBox ID="txtShippingDate" TabIndex="40" runat="server" CssClass="txtbox_disable" MaxLength="50" Enabled="false" BorderWidth="1px"></asp:TextBox>
                                                                    <button id="btnShippingdate" class="btn" tabindex="41" type="reset" causesvalidation="false" title="Pick date">&#128197;</button>
                                                                </div>
                                                            </ContentTemplate>
                                                        </asp:UpdatePanel>
                                                    </div>
                                                </div>
                                                <div class="qs-form-row">
                                                    <div class="qs-form-row__label"><span class="qs-label">Port Code</span></div>
                                                    <div class="qs-form-row__ctrl">
                                                        <asp:DropDownList ID="cboPortCode" TabIndex="77" runat="server" CssClass="txtbox_big" Width="100"></asp:DropDownList>
                                                    </div>
                                                </div>
                                            </asp:Panel>
                                        </div>
                                        <!--End Right-->
                                    </div><%-- /qsx-head-grid --%>
                                    </div><%-- /qs-card__body --%>
                                </div><%-- /qs-card Additional Details --%>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:UpdatePanel ID="PnlSessrefresh" runat="server" RenderMode="Inline" ChildrenAsTriggers="False"
                                    UpdateMode="Conditional">
                                    <ContentTemplate>
                                        <uc1:SessionRefresher ID="SessionRefresher1" runat="server" SessionPingTime="18"></uc1:SessionRefresher>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </td>
                        </tr>
                        <tr>
                            <td height="15"></td>
                        </tr>
                        <tr>
                            <td height="15"></td>
                        </tr>
                        <tr>
                            <td>
                                <table cellspacing="0" cellpadding="0" width="900" border="0">
                                    <tbody>
                                        <tr>
                                            <td>
                                                <asp:UpdatePanel ID="upnlSerialNo" runat="server" UpdateMode="Conditional">
                                                    <ContentTemplate>
                                                        <asp:HiddenField ID="HidAllowedSoQty" runat="Server"></asp:HiddenField>
                                                        <asp:Panel ID="pnlSerialNo" runat="server" CssClass="serialno">
                                                            <table class="bor_table" cellspacing="0" cellpadding="0" width="300" border="0" align="right">
                                                                <tbody>
                                                                    <tr>
                                                                        <td class="head">Serial No
                                                                        </td>
                                                                    </tr>
                                                                    <tr align="center">
                                                                        <td height="20">
                                                                            <asp:Panel ID="pnlShowAllItems" Style="display: none" runat="server">
                                                                                <table cellspacing="0" cellpadding="0" width="250" border="0">
                                                                                    <tr align="center">
                                                                                        <td>
                                                                                            <asp:CheckBox ID="chkShowAllBatch" Text="Show All Batch Items" runat="server" CssClass="lbl_red"></asp:CheckBox>
                                                                                        </td>
                                                                                    </tr>
                                                                                </table>
                                                                            </asp:Panel>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td>
                                                                            <asp:GridView ID="grdSerialNo" runat="server" AutoGenerateColumns="False">
                                                                                <RowStyle CssClass="grd_content"></RowStyle>
                                                                                <Columns>
                                                                                    <asp:BoundField DataField="VoucherSerialID" HeaderText="SaleSerialID" HeaderStyle-CssClass="hiddencol"
                                                                                        ItemStyle-CssClass="hiddencol"></asp:BoundField>
                                                                                    <asp:BoundField DataField="VoucherDetailID" HeaderText="SaleOrderDetailID" HeaderStyle-CssClass="hiddencol"
                                                                                        ItemStyle-CssClass="hiddencol"></asp:BoundField>
                                                                                    <asp:BoundField DataField="VoucherID" HeaderText="VoucherID" HeaderStyle-CssClass="hiddencol"
                                                                                        ItemStyle-CssClass="hiddencol"></asp:BoundField>
                                                                                    <asp:BoundField DataField="VoucherLineID" HeaderText="VoucherLineID" HeaderStyle-CssClass="hiddencol"
                                                                                        ItemStyle-CssClass="hiddencol"></asp:BoundField>
                                                                                    <asp:BoundField DataField="ItemID" HeaderText="ItemID" HeaderStyle-CssClass="hiddencol"
                                                                                        ItemStyle-CssClass="hiddencol"></asp:BoundField>
                                                                                    <asp:TemplateField HeaderText="SerialListNo">
                                                                                        <ItemTemplate>
                                                                                            <usrctrl:SearchList ID="UsrCtrlSerialNo" ValidateJsFn="fnSeSNoItemValidation();"
                                                                                                runat="server" WebFunctionName="GetSerialNoDatawithRights" WebServiceName="SearchList"
                                                                                                ItemSelectedJsFn="fnSerialNoselected();" TextOnChangeJSFn="fnSerialNochange();"
                                                                                                DelayTime="250" ListHeight="170" MaxLength="50" UsrCtrlWidth="150"></usrctrl:SearchList>
                                                                                        </ItemTemplate>
                                                                                    </asp:TemplateField>
                                                                                    <asp:TemplateField HeaderText="SerialNo" HeaderStyle-CssClass="hiddencol" ItemStyle-CssClass="hiddencol">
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
                                                                                    <asp:TemplateField HeaderText="EHSerialID" HeaderStyle-CssClass="hiddencol" ItemStyle-CssClass="hiddencol">
                                                                                        <ItemTemplate>
                                                                                            <asp:TextBox ID="txtEHSerialID" runat="server" CssClass="txtbox" Width="75" TabIndex="0"
                                                                                                MaxLength="9"></asp:TextBox>
                                                                                        </ItemTemplate>
                                                                                    </asp:TemplateField>
                                                                                    <asp:BoundField DataField="HSerialID" HeaderText="HSerialID" HeaderStyle-CssClass="hiddencol"
                                                                                        ItemStyle-CssClass="hiddencol"></asp:BoundField>
                                                                                    <asp:BoundField DataField="AllowDeletion" HeaderText="AllowDeletion" HeaderStyle-CssClass="hiddencol"
                                                                                        ItemStyle-CssClass="hiddencol"></asp:BoundField>
                                                                                    <asp:BoundField DataField="ICURRENT_AMD" HeaderText="ICURRENT_AMD" HeaderStyle-CssClass="hiddencol"
                                                                                        ItemStyle-CssClass="hiddencol"></asp:BoundField>
                                                                                    <asp:TemplateField HeaderText="HidQuantity" HeaderStyle-CssClass="hiddencol" ItemStyle-CssClass="hiddencol">
                                                                                        <ItemTemplate>
                                                                                            <asp:TextBox ID="HidQuantity" runat="server" CssClass="txtbox" Width="75" MaxLength="50"></asp:TextBox>
                                                                                        </ItemTemplate>
                                                                                    </asp:TemplateField>
                                                                                    <asp:BoundField DataField="PartNumber" HeaderText="PartNumber" HeaderStyle-CssClass="hiddencol"
                                                                                        ItemStyle-CssClass="hiddencol"></asp:BoundField>
                                                                                    <asp:TemplateField HeaderText="New">
                                                                                        <ItemTemplate>
                                                                                            <asp:Button ID="Button1" CssClass="btn" CommandName="ADD" OnClientClick="return fnBatch();"
                                                                                                runat="server" Text="New" />
                                                                                        </ItemTemplate>
                                                                                    </asp:TemplateField>
                                                                                    <asp:CommandField ShowDeleteButton="True" HeaderText="Delete"></asp:CommandField>
                                                                                </Columns>
                                                                                <HeaderStyle CssClass="grd_head"></HeaderStyle>
                                                                                <AlternatingRowStyle CssClass="grd_altcolrs"></AlternatingRowStyle>
                                                                            </asp:GridView>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td height="15"></td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td>
                                                                            <table cellspacing="0" cellpadding="0" width="90" align="center" border="0">
                                                                                <tbody>
                                                                                    <tr>
                                                                                        <td>
                                                                                            <asp:Button ID="btnSave" runat="server" Text="Add" align="right" CssClass="btn" Width="50"
                                                                                                OnClientClick="fnSnoAdd();"></asp:Button>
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
                                                                        <td height="10"></td>
                                                                    </tr>
                                                                </tbody>
                                                            </table>
                                                        </asp:Panel>
                                                    </ContentTemplate>
                                                </asp:UpdatePanel>
                                            </td>
                                        </tr>
                                    </tbody>
                                </table>
                            </td>
                        </tr>
                        <%--<tr><td height="20"></td></tr>--%>
                        <tr>
                            <td align="center">
                                <asp:UpdatePanel ID="upnlSNOSummary" runat="server" UpdateMode="Conditional">
                                    <ContentTemplate>
                                        <asp:GridView ID="grdSNOSummary" runat="server" AutoGenerateColumns="False">
                                            <RowStyle CssClass="grd_content"></RowStyle>
                                            <Columns>
                                                <asp:BoundField DataField="VoucherSerialID" HeaderStyle-CssClass="hiddencol" HeaderText="SaleSerialID">
                                                    <ItemStyle CssClass="hiddencol"></ItemStyle>
                                                </asp:BoundField>
                                                <asp:BoundField DataField="VoucherDetailID" HeaderStyle-CssClass="hiddencol" HeaderText="SaleOrderDetailID">
                                                    <ItemStyle CssClass="hiddencol"></ItemStyle>
                                                </asp:BoundField>
                                                <asp:BoundField DataField="VoucherID" HeaderStyle-CssClass="hiddencol" HeaderText="VoucherID">
                                                    <ItemStyle CssClass="hiddencol"></ItemStyle>
                                                </asp:BoundField>
                                                <asp:BoundField DataField="VoucherLineID" HeaderStyle-CssClass="hiddencol" HeaderText="VoucherLineID">
                                                    <ItemStyle CssClass="hiddencol"></ItemStyle>
                                                </asp:BoundField>
                                                <asp:BoundField DataField="ItemID" HeaderStyle-CssClass="hiddencol" HeaderText="ItemID">
                                                    <ItemStyle CssClass="hiddencol"></ItemStyle>
                                                </asp:BoundField>
                                                <asp:BoundField DataField="PartNumber" HeaderText="PartNumber">
                                                    <ItemStyle CssClass="pad_width"></ItemStyle>
                                                </asp:BoundField>
                                                <asp:BoundField DataField="SerialNo" HeaderText="SerialNo">
                                                    <ItemStyle CssClass="pad_width"></ItemStyle>
                                                </asp:BoundField>
                                                <asp:BoundField DataField="Quantity" HeaderText="Quantity">
                                                    <ItemStyle CssClass="pad_width"></ItemStyle>
                                                </asp:BoundField>
                                                <asp:BoundField DataField="EHSerialID" HeaderStyle-CssClass="hiddencol" HeaderText="EHSerialID">
                                                    <ItemStyle CssClass="hiddencol"></ItemStyle>
                                                </asp:BoundField>
                                                <asp:BoundField DataField="HSerialID" HeaderStyle-CssClass="hiddencol" HeaderText="HSerialID">
                                                    <ItemStyle CssClass="hiddencol"></ItemStyle>
                                                </asp:BoundField>
                                                <asp:BoundField DataField="AllowDeletion" HeaderText="AllowDeletion">
                                                    <ItemStyle CssClass="pad_width"></ItemStyle>
                                                </asp:BoundField>
                                                <asp:BoundField DataField="ICURRENT_AMD" HeaderStyle-CssClass="hiddencol" HeaderText="ICURRENT_AMD">
                                                    <ItemStyle CssClass="hiddencol"></ItemStyle>
                                                </asp:BoundField>
                                                <asp:BoundField DataField="HidQuantity" HeaderStyle-CssClass="hiddencol" HeaderText="HidQuantity">
                                                    <ItemStyle CssClass="hiddencol"></ItemStyle>
                                                </asp:BoundField>
                                            </Columns>
                                            <HeaderStyle CssClass="grd_head"></HeaderStyle>
                                            <AlternatingRowStyle CssClass="grd_altcolrs"></AlternatingRowStyle>
                                        </asp:GridView>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </td>
                        </tr>
                        <!--Part Number Panel-->
                        <tr>
                            <td width="10"></td>
                        </tr>
                        <tr>
                            <td align="center">
                                <asp:UpdatePanel ID="upnlEinvoice" runat="server" ChildrenAsTriggers="false"
                                    UpdateMode="Conditional">
                                    <ContentTemplate>
                                        <asp:Panel ID="pnlEinvoice" runat="server">
                                            <table border="0" cellpadding="0" cellspacing="0" class="bor_table" width="900">
                                                <tr>
                                                    <td class="head">E-Invoice
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td height="15"></td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <asp:Panel ID="PnlEinvDet" runat="server">
                                                            <table align="center" border="0" cellpadding="0" cellspacing="0" width="900">
                                                                <tr>
                                                                    <td class="lbl">IRN
                                                                    </td>
                                                                    <td>
                                                                        <asp:TextBox ID="txtIRN" runat="server" CssClass="txtbox" Height="40"
                                                                            MaxLength="100" TabIndex="105" TextMode="MultiLine" Width="290"></asp:TextBox>
                                                                    </td>
                                                                    <td width="10"></td>
                                                                    <td class="lbl">Ack No
                                                                    </td>
                                                                    <td>
                                                                        <asp:TextBox ID="txtAckno" runat="server" CssClass="txtbox_no" MaxLength="50"
                                                                            onkeypress="return PrecessKeyDecimal(this,event)" TabIndex="106" Width="250"></asp:TextBox>
                                                                    </td>
                                                                    <td width="10"></td>
                                                                    <td class="lbl" width="182">Ack Date
                                                                    </td>
                                                                    <td colspan="2" width="283" style="padding-right: 50px">
                                                                        <asp:UpdatePanel ID="upnlAckDate" runat="server" ChildrenAsTriggers="False"
                                                                            RenderMode="Inline" UpdateMode="Conditional">
                                                                            <ContentTemplate>
                                                                                <table>
                                                                                    <tr>
                                                                                        <td>
                                                                                            <asp:TextBox ID="txtAckDate" runat="server" BorderWidth="1px"
                                                                                                CssClass="txtbox_disable" Enabled="false" MaxLength="50" ReadOnly="True"
                                                                                                TabIndex="107"></asp:TextBox>
                                                                                        </td>
                                                                                        <td style="padding-bottom: 20px">
                                                                                            <div id="div4" runat="server" style="position: absolute">
                                                                                                <button id="btnAckDate" causesvalidation="false" class="btn" onblur=""
                                                                                                    tabindex="108" type="reset">
                                                                                                    ...
                                                                                                </button>
                                                                                            </div>
                                                                                        </td>
                                                                                    </tr>
                                                                                </table>


                                                                            </ContentTemplate>
                                                                        </asp:UpdatePanel>
                                                                    </td>
                                                                </tr>
                                                                <tr>
                                                                    <td height="5"></td>
                                                                </tr>
                                                                <tr>
                                                                    <td class="lbl">Signed QR Code
                                                                    </td>
                                                                    <td>
                                                                        <asp:TextBox ID="txtQRCode" runat="server" CssClass="txtbox" Height="40"
                                                                            MaxLength="5000" TabIndex="109" TextMode="MultiLine" Width="290"></asp:TextBox>
                                                                    </td>
                                                                </tr>
                                                                <tr>
                                                                    <td width="20"></td>
                                                                </tr>
                                                            </table>
                                                        </asp:Panel>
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
                        <tr>
                            <td height="10"></td>
                        </tr>
                        <tr>
                            <td align="center">
                                <asp:UpdatePanel ID="upnlEInvCancel" runat="server" ChildrenAsTriggers="false"
                                    UpdateMode="Conditional">
                                    <ContentTemplate>
                                        <asp:Panel ID="PnlEInvCancel" runat="server">
                                            <table border="0" cellpadding="0" cellspacing="0" class="bor_table" width="400">
                                                <tr>
                                                    <td class="head">E-Invoice Cancel
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td height="15"></td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <asp:Panel ID="pnlEinvcanceldet" runat="server">
                                                            <table align="center" border="0" cellpadding="0" cellspacing="0" width="750">
                                                                <tr>
                                                                    <td align="right" class="lbl" width="90">Cancelled Date
                                                                    </td>
                                                                    <td colspan="2" width="115">
                                                                        <asp:UpdatePanel ID="upnlCanceldate" runat="server" ChildrenAsTriggers="False"
                                                                            RenderMode="Inline" UpdateMode="Conditional">
                                                                            <ContentTemplate>
                                                                                <table>
                                                                                    <tr>
                                                                                        <td>
                                                                                            <asp:TextBox ID="txtcanceldate" runat="server" BorderWidth="1px"
                                                                                                CssClass="txtbox_disable" Enabled="false" MaxLength="50" ReadOnly="True"
                                                                                                TabIndex="110"></asp:TextBox>
                                                                                        </td>
                                                                                        <td valign="Top">
                                                                                            <div id="div5" runat="server" style="position: absolute">
                                                                                                <button id="btncanceldate" causesvalidation="false" class="btn" onblur=""
                                                                                                    tabindex="111" type="reset">
                                                                                                    ...
                                                                                                </button>
                                                                                            </div>
                                                                                        </td>
                                                                                    </tr>
                                                                                </table>
                                                                            </ContentTemplate>
                                                                        </asp:UpdatePanel>
                                                                    </td>
                                                                    <td class="lbl">Cancelled Reason
                                                                    </td>
                                                                    <td width="95">
                                                                        <asp:TextBox ID="txtCancelReason" runat="server" CssClass="txtbox" Height="40"
                                                                            MaxLength="1000" TabIndex="112" TextMode="MultiLine" Width="380px"></asp:TextBox>
                                                                    </td>
                                                                    <td width="10"></td>
                                                                </tr>
                                                            </table>
                                                        </asp:Panel>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td height="10"></td>
                                                </tr>
                                            </table>
                                        </asp:Panel>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </td>
                        </tr>
                        <tr>
                            <td height="10"></td>
                        </tr>
                        <tr>
                            <td align="center">
                               <asp:Button ID="btnGenerateJson" runat="server" class="btn" Text="Generate E-Invoice" Autopostback="True" />
                            </td>
                        </tr>
                        <tr>
                            <td height="20"></td>
                        </tr>
                        <tr>
                            <td>
                                <asp:UpdatePanel ID="upnlPartNumber" runat="server" ChildrenAsTriggers="false" UpdateMode="Conditional">
                                    <ContentTemplate>
                                        <asp:Panel ID="pnlPartNumber" runat="server" CssClass="ANewPartNo">
                                            <table border="0" cellpadding="0" cellspacing="0" width="410" class="bor_table">
                                                <tr>
                                                    <td class="head">Available New Part Number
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
                                                                <td height="20"></td>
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
                            <td>
                                <asp:UpdatePanel ID="upnlCollectionPlan" runat="server" ChildrenAsTriggers="false"
                                    UpdateMode="Conditional">
                                    <ContentTemplate>
                                        <asp:Panel ID="pnlCollectionPlan" runat="server" CssClass="CollectionPlan">
                                            <table border="0" cellpadding="0" cellspacing="0" width="700" class="bor_table">
                                                <tr>
                                                    <td class="head">Collection Plan
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td height="20">
                                                        <asp:HiddenField ID="hidPostBack" runat="Server"></asp:HiddenField>
                                                        <asp:HiddenField ID="hidColseGrid" runat="Server"></asp:HiddenField>
                                                        <asp:HiddenField ID="hidcboType" runat="Server"></asp:HiddenField>
                                                        <asp:HiddenField ID="hidcboTypeID" runat="Server"></asp:HiddenField>
                                                        <asp:HiddenField ID="hidCollectionPlan" runat="Server"></asp:HiddenField>
                                                        <asp:HiddenField ID="hidCollectionPlanID" runat="Server"></asp:HiddenField>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <div id="div3" runat="server">
                                                            <table border="0" cellpadding="0" cellspacing="0" align="center">
                                                                <tr>
                                                                    <td>
                                                                        <asp:RadioButton ID="rbtNoPlan" runat="server" CssClass="lbl_chk" Text="No Plan"
                                                                            onclick="fnChanged()" GroupName="Plan"></asp:RadioButton>
                                                                    </td>
                                                                    <td>
                                                                        <asp:RadioButton ID="rbtCollectionPlan" runat="server" CssClass="lbl_chk" Text="Collection Plan"
                                                                            onclick="fnChanged()" GroupName="Plan"></asp:RadioButton>
                                                                    </td>
                                                                </tr>
                                                            </table>
                                                        </div>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td height="15"></td>
                                                </tr>
                                                <tr>
                                                    <td align="center">
                                                        <asp:Panel ID="pnlGrandTotamt" runat="server">
                                                            <asp:Label ForeColor="Blue" Font-Bold="true" Font-Size="Medium" ID="lblGrandTotalAmount"
                                                                runat="server"></asp:Label>
                                                        </asp:Panel>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td height="15"></td>
                                                </tr>
                                                <tr>
                                                    <td align="center">
                                                        <asp:Panel ID="PnlCollectionIncharge" runat="server">
                                                            <table border="0" cellpadding="0" cellspacing="0" align="center">
                                                                <tr>
                                                                    <td class="lbl">Collection Incharge
                                                                    </td>
                                                                    <td>
                                                                        <usrctrl:SearchList ID="usrctrlCollectionIncharge" TabIndex="81" runat="server" MaxLength="50"
                                                                            UsrCtrlListWidth="275" WebFunctionName="fnExecutives" WebServiceName="SearchList"
                                                                            ItemSelectedJsFn="fnCollectionInchargeSelected();" DelayTime="250" ListHeight="170"
                                                                            UsrCtrlWidth="275" ValidateJsFn="fnCollectionInchargeValidate();"></usrctrl:SearchList>
                                                                    </td>
                                                                </tr>
                                                            </table>
                                                        </asp:Panel>
                                                        <%--<div id="PnlCollectionIncharge" runat="server">
                                                           
                                                        </div--%>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td height="15"></td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <table border="0" cellpadding="0" cellspacing="0" align="center">
                                                            <tr>
                                                                <td>
                                                                    <asp:UpdatePanel ID="UpnlgvCollection" runat="server" ChildrenAsTriggers="false"
                                                                        UpdateMode="Conditional">
                                                                        <ContentTemplate>
                                                                            <div id="PnlGrid" runat="server">
                                                                                <dx:ASPxGridView ID="gv_collection" runat="server" AutoGenerateColumns="false" ClientInstanceName="gv_collection"
                                                                                    EnableCallBacks="true" KeyFieldName="SaleCollectionPlanID" Settings-ShowStatusBar="Visible"
                                                                                    Settings-ShowFooter="true" SettingsBehavior-AllowSort="false" Width="700">
                                                                                    <Styles AlternatingRow-CssClass="grd_altcolrs" Row-CssClass="grd_content" Header-CssClass="grd_head"
                                                                                        Footer-CssClass="grd_head">
                                                                                    </Styles>
                                                                                    <SettingsPager Mode="ShowAllRecords">
                                                                                    </SettingsPager>
                                                                                    <Templates>
                                                                                        <StatusBar>
                                                                                            <dx:ASPxButton ID="btnAddNewRow" TabIndex="82" runat="server" Text="New" ClientInstanceName="btnAddNewRow"
                                                                                                AutoPostBack="false">
                                                                                                <ClientSideEvents Click="function(s,e) {fnGridAddValidate(s,e);}" />
                                                                                            </dx:ASPxButton>
                                                                                        </StatusBar>
                                                                                    </Templates>
                                                                                    <Columns>
                                                                                        <dx:GridViewDataColumn Caption="CollectionPlanID" FieldName="CollectionPlanID" Visible="false">
                                                                                        </dx:GridViewDataColumn>
                                                                                        <dx:GridViewDataColumn Caption="Collection Plan" FieldName="CollectionPlanName">
                                                                                        </dx:GridViewDataColumn>
                                                                                        <dx:GridViewDataColumn Caption="CollectionType" FieldName="CollectionType" Visible="false">
                                                                                        </dx:GridViewDataColumn>
                                                                                        <dx:GridViewDataColumn Caption="Type" FieldName="Type">
                                                                                        </dx:GridViewDataColumn>
                                                                                        <dx:GridViewDataColumn Caption="Due Date" FieldName="DueDate">
                                                                                        </dx:GridViewDataColumn>
                                                                                        <dx:GridViewDataColumn Caption="Percent" FieldName="CollectionPercent">
                                                                                        </dx:GridViewDataColumn>
                                                                                        <dx:GridViewDataColumn Caption="Amount" FieldName="Amount">
                                                                                        </dx:GridViewDataColumn>
                                                                                        <dx:GridViewCommandColumn ShowEditButton="true" ShowDeleteButton="true">
                                                                                        </dx:GridViewCommandColumn>
                                                                                    </Columns>
                                                                                    <TotalSummary>
                                                                                        <dx:ASPxSummaryItem FieldName="CollectionPercent" ShowInColumn="CollectionPercent"
                                                                                            SummaryType="Sum" DisplayFormat="Total Collection% : {0}" />
                                                                                        <dx:ASPxSummaryItem FieldName="Amount" ShowInColumn="Amount" SummaryType="Sum" DisplayFormat="Total Amount : {0}" />
                                                                                    </TotalSummary>
                                                                                    <SettingsBehavior ConfirmDelete="true" />
                                                                                    <SettingsEditing Mode="EditFormAndDisplayRow" EditFormColumnCount="83" NewItemRowPosition="Top"
                                                                                        PopupEditFormHorizontalAlign="WindowCenter" PopupEditFormVerticalAlign="WindowCenter" />
                                                                                    <Templates>
                                                                                        <EditForm>
                                                                                            <table width="700" align="center">
                                                                                                <tr>
                                                                                                    <td class="lbl">
                                                                                                        <dx:ASPxLabel ID="lblCollectionPlan" runat="server" Text="Collection Plan">
                                                                                                        </dx:ASPxLabel>
                                                                                                    </td>
                                                                                                    <td class="lbl">
                                                                                                        <dx:ASPxComboBox ID="cboCollectionPlan" ClientInstanceName="cboCollectionPlan" TabIndex="84"
                                                                                                            runat="server" OnInit="cboCollectionPlan_Init" Width="250">
                                                                                                            <ClientSideEvents SelectedIndexChanged="function(s,e){ontextchangedCollectionPlan(s);}"
                                                                                                                TextChanged="function(s,e){ontextchangedCollectionPlan(s);}" />
                                                                                                        </dx:ASPxComboBox>
                                                                                                    </td>
                                                                                                    <td class="lbl">
                                                                                                        <dx:ASPxLabel ID="lblType" runat="server" Text="Type">
                                                                                                        </dx:ASPxLabel>
                                                                                                    </td>
                                                                                                    <td>
                                                                                                        <dx:ASPxComboBox ID="cbotype" ClientInstanceName="cbotype" TabIndex="85" runat="server"
                                                                                                            OnInit="cbotype_Init">
                                                                                                            <Items>
                                                                                                                <dx:ListEditItem Text="Advance" Value="1" />
                                                                                                                <dx:ListEditItem Text="Collection" Value="2" />
                                                                                                            </Items>
                                                                                                            <ClientSideEvents SelectedIndexChanged="function(s,e){ontextchangedtype(s);}" TextChanged="function(s,e){ontextchangedtype(s);}" />
                                                                                                        </dx:ASPxComboBox>
                                                                                                    </td>
                                                                                                    <td class="lbl">
                                                                                                        <dx:ASPxLabel ID="lblDudDate" runat="server" Text="Due Date">
                                                                                                        </dx:ASPxLabel>
                                                                                                    </td>
                                                                                                    <td class="lbl">
                                                                                                        <%--  <dx:ASPxDateEdit ID="txtDueDate" DisplayFormatString="dd-MMM-yyyy"
                                                                                                                EditFormat="Custom" TabIndex="86" runat="server" EditFormatString="dd-MMM-yyyy"
                                                                                                                ClientInstanceName="txtDueDate" OnInit="DueDate_Init" Value='<%# Eval("DueDate")%>' Width="150">
                                                                                                            </dx:ASPxDateEdit>--%>
                                                                                                        <dx:ASPxDateEdit ID="txtDueDate" runat="server" TabIndex="86" ClientInstanceName="txtDueDate"
                                                                                                            OnInit="DueDate_Init" AllowUserInput="false" EditFormatString="dd-MMM-yyyy" EditFormat="Custom">
                                                                                                        </dx:ASPxDateEdit>
                                                                                                    </td>
                                                                                                </tr>
                                                                                                <tr>
                                                                                                    <td class="lbl">
                                                                                                        <dx:ASPxLabel ID="lblPercent" runat="server" Text="Percent">
                                                                                                        </dx:ASPxLabel>
                                                                                                    </td>
                                                                                                    <td>
                                                                                                        <dx:ASPxTextBox ID="txtcollectionPer" TabIndex="87" runat="server" ClientInstanceName="txtcollectionPer"
                                                                                                            MaxLength="7" AutoCompleteType="Disabled" onkeypress="return isDecimal(event)"
                                                                                                            Text='<%# Eval("CollectionPercent")%>' Width="100">
                                                                                                            <ClientSideEvents TextChanged="function(s,e){onPerchangedtype();}" ValueChanged="function(s,e){onPerchangedtype();}" />
                                                                                                        </dx:ASPxTextBox>
                                                                                                    </td>
                                                                                                    <td class="lbl">
                                                                                                        <dx:ASPxLabel ID="lblAmount" runat="server" Text="Amount">
                                                                                                        </dx:ASPxLabel>
                                                                                                    </td>
                                                                                                    <td>
                                                                                                        <dx:ASPxTextBox ID="txtAmount" runat="server" TabIndex="88" ClientInstanceName="txtAmount"
                                                                                                            MaxLength="16" Text='<%# Eval("Amount")%>' AutoCompleteType="Disabled" Width="100"
                                                                                                            onkeypress="return isDecimal(event)">
                                                                                                            <ClientSideEvents TextChanged="function(s,e){onAmountchangedtype();}" ValueChanged="function(s,e){onAmountchangedtype();}" />
                                                                                                        </dx:ASPxTextBox>
                                                                                                    </td>
                                                                                                </tr>
                                                                                                <tr>
                                                                                                    <td colspan="6" align="center">
                                                                                                        <table align="center">
                                                                                                            <tr>
                                                                                                                <td>
                                                                                                                    <dx:ASPxButton ID="btnGrdpdate" TabIndex="89" runat="server" Text="Update" AutoPostBack="false"
                                                                                                                        UseSubmitBehavior="false" CausesValidation="true" ClientInstanceName="btnGrdpdate">
                                                                                                                        <ClientSideEvents Click="function(s,e) {fnGridUpdateValidate(s,e);}" />
                                                                                                                    </dx:ASPxButton>
                                                                                                                </td>
                                                                                                                <td>
                                                                                                                    <dx:ASPxButton ID="btnGrdCancel" TabIndex="90" runat="server" Text="Cancel" AutoPostBack="false"
                                                                                                                        ClientInstanceName="btnGrdCancel">
                                                                                                                        <ClientSideEvents Click="function(s){gv_collection.CancelEdit();}" />
                                                                                                                    </dx:ASPxButton>
                                                                                                                </td>
                                                                                                            </tr>
                                                                                                        </table>
                                                                                                    </td>
                                                                                                </tr>
                                                                                            </table>
                                                                                        </EditForm>
                                                                                    </Templates>
                                                                                </dx:ASPxGridView>
                                                                            </div>
                                                                        </ContentTemplate>
                                                                    </asp:UpdatePanel>
                                                                </td>
                                                            </tr>
                                                        </table>
                                                        <%--    </div>--%>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td height="15"></td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <asp:UpdatePanel ID="Upnlauthorized" runat="server" ChildrenAsTriggers="false" UpdateMode="Conditional">
                                                            <ContentTemplate>
                                                                <asp:Panel ID="pnlauthorized" runat="server">
                                                                    <table border="0" cellpadding="0" cellspacing="0" width="700" align="center" class="bor_table">
                                                                        <tr>
                                                                            <td height="10" colspan="3"></td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td width="20"></td>
                                                                            <td width="120">
                                                                                <asp:CheckBox ID="chkIsApproved" onclick="ResetAppControls();" runat="server" CssClass="lbl_chk"
                                                                                    Text="IsApproved?" TabIndex="91"></asp:CheckBox>
                                                                            </td>
                                                                            <td width="550">
                                                                                <table width="100%">
                                                                                    <tr>
                                                                                        <td>
                                                                                            <asp:Label ID="lblApprovedDate" Text="Approved Date" runat="server" class="lbl"></asp:Label>
                                                                                        </td>
                                                                                        <%--<td width="150">--%>
                                                                                        <%--<asp:UpdatePanel ID="uplAuthorizeddate" runat="server" UpdateMode="Conditional">
                                                                                                <ContentTemplate>--%>
                                                                                        <%-- <asp:TextBox ID="txtApprovaldate" TabIndex="92" runat="server" CssClass="CollectionPlantxtbox_disable"
                                                                                                MaxLength="52" Enabled="false"></asp:TextBox>
                                                                                            <div style="position: absolute" id="divAppDate" runat="server">
                                                                                                <button id="btnAppDate" class="btn" disabled="disabled" tabindex="93" onclick="return OnDateClick"
                                                                                                    causesvalidation="false">
                                                                                                    ...</button>
                                                                                            </div>--%>
                                                                                        <%--   </ContentTemplate>
                                                                                            </asp:UpdatePanel>--%>
                                                                                        <%--</td>--%>
                                                                                        <%--<td>
                                                                                            <asp:TextBox ID="txtApprovaldate" AutoPostBack="true" runat="server" class="lbl" CssClass="txtbox_disable" ></asp:TextBox>
                                                                                            <asp:Button ID="btnAppDate" CausesValidation="false" Enabled="false" class="btn" EnableViewState="false"
                                                                                                runat="server" Text="..." />
                                                                                                <asp:Panel ID="PnlCalApprovedDate" runat="server" >
                                                                                                 <asp:Calendar ID="calApporveddate" runat="server"
                                                                                                    Visible="false"></asp:Calendar>
                                                                                                </asp:Panel>
                                                                                               
                                                                                        </td>--%>
                                                                                        <td>
                                                                                            <dx:ASPxDateEdit ID="txtApprovaldate" runat="server" TabIndex="92" ClientInstanceName="txtApprovaldate"
                                                                                                AllowUserInput="false" EditFormatString="dd-MMM-yyyy" EditFormat="Custom">
                                                                                                <ClientSideEvents ValueChanged="function(s,e){onchangedDate();}" />
                                                                                            </dx:ASPxDateEdit>
                                                                                        </td>
                                                                                        <td width="100">
                                                                                            <asp:Label ID="lblApprovedBy" Text="Approved By" class="lbl" runat="Server"></asp:Label>
                                                                                        </td>
                                                                                        <td width="200">
                                                                                            <usrctrl:SearchList ID="usrctrlApprovedUser" TabIndex="93" runat="server" WebFunctionName="fnExecutives"
                                                                                                WebServiceName="SearchList" ItemSelectedJsFn="fnApprovedUserSelected();" UsrCtrlEnabled="false"
                                                                                                DelayTime="250" ListHeight="170" MaxLength="50" UsrCtrlWidth="180"></usrctrl:SearchList>
                                                                                        </td>
                                                                                    </tr>
                                                                                </table>
                                                                            </td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td height="15" colspan="3"></td>
                                                                        </tr>
                                                                    </table>
                                                                </asp:Panel>
                                                            </ContentTemplate>
                                                        </asp:UpdatePanel>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td height="15" colspan="3"></td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <table border="0" cellpadding="0" cellspacing="0" width="500">
                                                            <tr>
                                                                <td style="padding-left: 19em">
                                                                    <input id="btnClose" class="btn" onclick="fnCollectionClose();" type="button" value="Close"
                                                                        runat="Server" style="width: 80px;" tabindex="94" />
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td height="20" colspan="3"></td>
                                                </tr>
                                            </table>
                                        </asp:Panel>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </td>
                        </tr>
                        <tr>
                            <td height="5"></td>
                        </tr>
                        <!--end bottom-->
                    </tbody>
                </table>
                <%-- Order Summary: format the amount column with Indian digit grouping
                     (1,32,657.72) and tag any Discount row red — mirrors the Quotation
                     form's qsxTagOrderSummary. Idempotent; re-runs after every AJAX
                     postback so partial updates stay formatted. --%>
                <script type="text/javascript">
                    (function () {
                        function qsxIndianFormat(raw) {
                            var s = String(raw).replace(/[,\s₹]/g, '');
                            var num = parseFloat(s);
                            if (isNaN(num) || !/\d/.test(s)) return null;
                            var neg = num < 0;
                            var fixed = Math.abs(num).toFixed(2).split('.');
                            var intp = fixed[0];
                            var last3 = intp.length > 3 ? intp.slice(-3) : intp;
                            var rest = intp.length > 3 ? intp.slice(0, -3) : '';
                            if (rest) rest = rest.replace(/\B(?=(\d{2})+(?!\d))/g, ',');
                            var out = (rest ? rest + ',' : '') + last3 + '.' + fixed[1];
                            return (neg ? '-' : '') + out;
                        }
                        function qsxTagOrderSummary() {
                            try {
                                var tbl = document.querySelector('table.qsx-ordersummary');
                                if (!tbl) return;
                                var rows = tbl.rows;
                                for (var i = 0; i < rows.length; i++) {
                                    var cells = rows[i].cells;
                                    if (!cells || !cells.length) continue;
                                    var label = (cells[0].textContent || '').toLowerCase();
                                    rows[i].classList.remove('qsx-row-discount');
                                    if (label.indexOf('discount') !== -1) rows[i].classList.add('qsx-row-discount');
                                    var valCell = cells[cells.length - 1];
                                    var ind = qsxIndianFormat(valCell.textContent);
                                    if (ind !== null) valCell.textContent = ind;
                                }
                            } catch (e) { }
                        }
                        if (document.addEventListener) document.addEventListener('DOMContentLoaded', qsxTagOrderSummary);
                        qsxTagOrderSummary();
                        if (window.Sys && Sys.WebForms && Sys.WebForms.PageRequestManager) {
                            Sys.WebForms.PageRequestManager.getInstance().add_endRequest(qsxTagOrderSummary);
                        }
                    })();
                </script>
                </div></div><%-- /qsx-page /qsxFitRoot --%>
            </ContentTemplate>
        </asp:UpdatePanel>
        <br />
    </div>
    <uc4:FocusColoring ID="FocusColoring1" runat="server"></uc4:FocusColoring>
    <usrctrl:SeraialNOGRID ID="IDSerialNoGrid" runat="server" />
</asp:Content>
