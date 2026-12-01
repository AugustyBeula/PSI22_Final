<%@ Page Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false" CodeFile="TN_Opening_Ledger.aspx.vb" Inherits="Finance_TN_Opening_Ledger" Title="Opening Ledger" %>

<%@ Register TagPrefix="usrctrl" TagName="AMDVC" Src="~/Usr_Ctrl/usrctrl_GENAMDVC_RightsVer2.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="GRID" Src="~/Usr_Ctrl/IdeaGrid_FA.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="Color" Src="~/Usr_Ctrl/FocusColoring.ascx" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script language='javascript' src="../js/ideavalidation.js"></script>
    <script language='javascript' src="../js/OpeningLedger.js?v=1.1"></script>
    <script language='javascript' src="../js/UsrCtrl.js"></script>

    <!-- Redesign (matches FA/TN_Voucher.aspx). Global redesign CSS is
         css/psi-redesign.css, loaded by the master because this page is listed in
         App_Code/PSIRedesign.vb. Original markup: TN_Opening_Ledger.aspx.bak_predesign -->
    <link rel="stylesheet" href="../css/quotation-page.css?v=1" />
    <style type="text/css">
        /* Neutralize the legacy frame of the main layout table. */
        .qtn-app table.qsx-maintable {
            table-layout: fixed;
            width: 100% !important;
            background: transparent !important;
            border: none !important;
            box-shadow: none !important;
            -webkit-backdrop-filter: none !important;
            backdrop-filter: none !important;
        }

        /* Branch Name + Load on one centred line. */
        .qtn-app .qsx-filterbar {
            display: flex;
            flex-wrap: wrap;
            align-items: center;
            justify-content: center;
            gap: 10px 12px;
            padding: 6px 0;
        }

            .qtn-app .qsx-filterbar select.txtbox {
                height: 28px;
            }

            /* Load: same height as the Branch box, wider. Styled by id so it looks the
               same whatever focus class (btn / btn_focus) it currently has. */
            .qtn-app .qsx-filterbar input[id$="btnLoadGrid"] {
                /* same size as the header's Save button */
                height: 26px;
                width: auto !important;
                min-width: 60px;
                padding: 0 12px;
                font-family: var(--qs-font) !important;
                font-size: var(--qs-fs-sm) !important;
                font-weight: 600 !important;
                color: #ffffff !important;
                background: var(--qs-grad-primary) !important;
                border: none !important;
                border-radius: var(--qs-r-sm);
            }

        /* Grid Add / Clear: after Reset the grid re-renders them with a different
           (legacy focus) class, which dropped the green Add and added a black
           border. Style them by id so they always look as on first open. */
        .qtn-app #qsxLineBody input[id$="GridView_btnAdd"],
        .qtn-app #qsxLineBody input[id$="GridView_btnUpdate"],
        .qtn-app #qsxLineBody input[id$="SECONDLEVEL_btnClear"] {
            height: 22px !important;
            min-width: 50px;
            padding: 0 10px !important;
            font-family: var(--qs-font) !important;
            font-size: var(--qs-fs-sm) !important;
            font-weight: 600 !important;
            color: #ffffff !important;
            border: none !important;
            border-radius: var(--qs-r-sm) !important;
            background: var(--qs-grad-primary) !important;
        }

        .qtn-app #qsxLineBody input[id$="GridView_btnAdd"],
        .qtn-app #qsxLineBody input[id$="GridView_btnUpdate"] {
            background: linear-gradient(135deg, #15803d 0%, #16a34a 100%) !important;
        }

        .qtn-app .qsx-loadmsg:empty { display: none; }
        .qtn-app .qsx-loadmsg { text-align: center; margin-top: 6px; }

        /* Ledger grid: centred in its card, scrolls inside the card when wider. */
        #qsxLineBody { overflow-x: auto; max-width: 100%; width: 100%; }
        /* The grid control wraps its table in its own UpdatePanel
           (THIRDLEVEL_UpdatePanelSecond), one level inside pnlGrid. */
        .qtn-app #qsxLineBody [id$="THIRDLEVEL_UpdatePanelSecond"] > table {
            margin-left: auto;
            margin-right: auto;
        }

        /* Flat solid grid headers. */
        .qtn-app .grd_head, .qtn-app td.grd_head, .qtn-app th.grd_head {
            background: #2563eb !important;
            background-image: none !important;
        }
    </style>

    <div>
        <asp:ScriptManager ID="ScriptManager1" EnablePartialRendering="true" runat="server">
            <Services>
                <asp:ServiceReference Path="~/webservice/OpeningLedgerService.asmx"></asp:ServiceReference>
                <asp:ServiceReference Path="~/webservice/SearchList.asmx"></asp:ServiceReference>
            </Services>
        </asp:ScriptManager>
        <asp:UpdatePanel ID="pnlSecond" runat="server" UpdateMode="Conditional" ChildrenAsTriggers="false">
            <ContentTemplate>
                <div id="qsxFitRoot">
                    <div class="qsx-page qtn-app">
                        <%-- Blue page-header card (matches Voucher). The action bar (AMDVC)
                             was moved up here from the old bottom bar. --%>
                        <div class="qsx-header">
                            <div class="qsx-header__left">
                                <div class="qsx-header__icon">&#128210;</div>
                                <div>
                                    <div class="qs-title">Openings</div>
                                    <div class="qs-subtitle">Finance / Opening Ledger</div>
                                </div>
                            </div>
                            <div class="qsx-header__right">
                                <div class="qsx-header__actions">
                                    <asp:UpdatePanel ID="UpdatePanelCtrl" runat="server" UpdateMode="Conditional">
                                        <ContentTemplate>
                                            <usrctrl:AMDVC ID="AMDVC" runat="server"></usrctrl:AMDVC>
                                        </ContentTemplate>
                                    </asp:UpdatePanel>
                                </div>
                            </div>
                        </div>
                <table border="0" cellpadding="0" cellspacing="0" width="700" align="center" class="bor_table qsx-maintable">
                    <tbody>
                    <tr style="display: none;">
                        <td class="head">Openings</td>
                    </tr>
                    <tr>
                        <td>
                            <input id="hidid" type="hidden" runat="server" />
                            <asp:HiddenField ID="hid_GridFill" runat="server"></asp:HiddenField>
                            <asp:HiddenField ID="hidSessclr" runat="server"></asp:HiddenField>
                            <asp:HiddenField ID="hidyear" runat="server"></asp:HiddenField>
                            <asp:HiddenField ID="hid_GridFormat" runat="server"></asp:HiddenField>
                            <asp:HiddenField ID="hiddate" runat="server"></asp:HiddenField>
                            <asp:HiddenField ID="hidGID" runat="Server"></asp:HiddenField>
                        </td>
                    </tr>
                    <!--filter-->
                    <tr>
                        <td>
                            <div class="qs-card qs-gap qsx-headcard">
                                <div class="qs-section-hd">
                                    <div class="qs-section-hd__dot"></div>
                                    Branch</div>
                                <div class="qs-card__body">
                                    <div class="qsx-filterbar">
                                        <span class="qs-label">Branch Name</span>
                                        <asp:DropDownList ID="cboBranchName" TabIndex="1" runat="server" Width="250" CssClass="txtbox" onchange="fnBranch();"></asp:DropDownList>
                                        <asp:Button ID="btnLoadGrid" runat="server" OnClientClick="return fnLoadGrid();" Text="Load" CssClass="btn" Width="60" TabIndex="2" />
                                    </div>
                                    <asp:UpdatePanel ID="pnlLoadMessage" runat="server" UpdateMode="Conditional">
                                        <ContentTemplate>
                                            <div class="qsx-loadmsg"><asp:Label runat="server" ID="lblLoadMessage" CssClass="error_msg"></asp:Label></div>
                                        </ContentTemplate>
                                    </asp:UpdatePanel>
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
                                    Line Items</div>
                                <div class="qs-card__body" id="qsxLineBody" style="padding: 10px 12px;">
                                    <asp:UpdatePanel ID="pnlGrid" runat="server" UpdateMode="Conditional">
                                        <ContentTemplate>
                                            <usrctrl:GRID ID="THIRDLEVEL" runat="server"></usrctrl:GRID>
                                        </ContentTemplate>
                                    </asp:UpdatePanel>
                                </div>
                            </div>
                        </td>
                    </tr>
                    <!--end grid-->
                    <tr>
                        <td>
                            <asp:Label ID="lblerrmsg" runat="server"></asp:Label></td>
                    </tr>
                    </tbody>
                </table>
                    </div>
                </div>
                <%-- /qsx-page /qsxFitRoot --%>
            </ContentTemplate>
        </asp:UpdatePanel>
    </div>
    <usrctrl:Color ID="GridColor" runat="server"></usrctrl:Color>
    <br />
</asp:Content>
