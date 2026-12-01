<%@ Page Language="VB" Title="Bank Statement Upload" MasterPageFile="~/General/Transaction.master" EnableEventValidation="false" AutoEventWireup="false" CodeFile="BankStatementUpload.aspx.vb" Inherits="FA_BankStatementUpload" %>

<%@ Register TagPrefix="usrctrl" TagName="SearchList" Src="~/Usr_Ctrl/UsrCtrl_SearchListVer2.ascx" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div>

        <script language='javascript' src="../js/BankStatement.js?v=3.5" type="text/javascript"></script>

        <link rel="stylesheet" type="text/css" href="../css/stylz.css" />

        <!-- Redesign (matches TN_TransactionReconciliation.aspx). Global redesign CSS is
             css/psi-redesign.css, loaded by the master because this page is listed in
             App_Code/PSIRedesign.vb. Original markup: BankStatementUpload.aspx.bak_predesign -->
        <link rel="stylesheet" href="../css/quotation-page.css?v=1" />

        <style type="text/css">
            .readonly {
                pointer-events: none;
                background-color: #f5f5f5;
            }

            /* Scroll container: the statement scrolls inside its card. */
            .grid-scroll {
                max-height: 450px;
                overflow: auto;
            }

            .createdby-cell {
                white-space: nowrap;
                padding: 4px 8px;
            }

            /* Grid base */
            .auto-grid {
                position: relative !important;
                table-layout: auto;
                width: 100%;
            }

                /* HEADER STICKY: solid blue like the other redesigned grids. */
                .auto-grid thead th,
                .auto-grid tr.grd_head th,
                .auto-grid tr.grd_head td {
                    position: sticky;
                    top: 0;
                    background: #2563eb !important;
                    background-image: none !important;
                    color: #ffffff !important;
                    z-index: 100;
                }

            .auto-grid th,
            .auto-grid td {
                white-space: nowrap;
                padding: 4px 6px;
                vertical-align: middle !important;
            }

            .nowrap {
                white-space: nowrap;
            }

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

            /* Header action panels: Upload / Reset (pnlup) before a statement is
               loaded, Add / Clear (pnladdclear) after. The server / script switch
               them with display:table-cell / none; keep them inline in the bar. */
            .qtn-app .qsx-header__actions { display: flex; align-items: center; gap: 6px; }
            .qtn-app .qsx-header [id$="pnlup"]:not([style*="none"]),
            .qtn-app .qsx-header [id$="pnladdclear"]:not([style*="none"]) { display: inline-flex !important; gap: 6px; align-items: center; }
            .qtn-app .qsx-header [id$="pnladdclear"] table { width: auto !important; }
            .qtn-app .qsx-header .btn {
                height: 26px !important;
                width: auto !important;
                min-width: 60px;
                padding: 0 12px !important;
                font-size: var(--qs-fs-sm) !important;
                border-radius: var(--qs-r-sm) !important;
                border: 1px solid rgba(255, 255, 255, .35) !important;
                background: rgba(255, 255, 255, .15) !important;
                color: #ffffff !important;
                box-shadow: none !important;
            }

                .qtn-app .qsx-header input[id$="btnUpload"].btn,
                .qtn-app .qsx-header input[id$="btnSave"].btn {
                    background: linear-gradient(135deg, #15803d 0%, #16a34a 100%) !important;
                    border-color: transparent !important;
                }

            /* Upload strip: Bank Ledger and file picker on one centred line. */
            .qtn-app .qsx-filterbar {
                display: flex;
                flex-wrap: wrap;
                align-items: center;
                justify-content: center;
                gap: 10px 28px;
                padding: 6px 0;
            }

            .qtn-app .qsx-filterbar [id$="pnlBL"]:not([style*="none"]) {
                display: inline-flex !important;
                align-items: center;
                gap: 8px;
            }

            .qtn-app .qsx-filterbar select.txtbox {
                height: 28px;
                min-width: 220px;
            }

            .qtn-app .qsx-filterbar input[type="file"] {
                font-family: var(--qs-font);
                font-size: var(--qs-fs-sm);
                color: var(--qs-text);
            }

                .qtn-app .qsx-filterbar input[type="file"]::file-selector-button {
                    height: 28px;
                    padding: 0 14px;
                    margin-right: 10px;
                    border: none;
                    border-radius: var(--qs-r-sm);
                    background: var(--qs-grad-primary);
                    color: #ffffff;
                    font-family: var(--qs-font);
                    font-weight: 600;
                    cursor: pointer;
                }

            .qtn-app .qsx-msg { text-align: center; }
            .qtn-app .qsx-msg span:empty { display: none; }

            /* Bank Statement card: hidden while pnlStatement is hidden. */
            .qtn-app .qsx-stmtcard:not(:has([id$="pnlStatement"]:not([style*="none"]))) { display: none; }
            .qtn-app [id$="pnlStatement"]:not([style*="none"]) { display: block !important; width: 100%; }
        </style>

        <script>
            window.onload = function () {
                initGrid();
            };
        </script>

        <asp:ScriptManager ID="ScriptManager1" EnablePartialRendering="true" runat="server">
            <Services>
                <asp:ServiceReference Path="../WebService/SearchList.asmx"></asp:ServiceReference>
                <asp:ServiceReference Path="~/WebService/VoucherService.asmx"></asp:ServiceReference>
            </Services>
        </asp:ScriptManager>
        <asp:UpdatePanel ID="uplMain" runat="server" ChildrenAsTriggers="false" UpdateMode="Conditional">
            <ContentTemplate>
                <div id="qsxFitRoot">
                    <div class="qsx-page qtn-app">
                        <%-- Blue page-header card (matches Transaction Reconciliation). The
                             Upload / Reset and Add / Clear buttons were moved up here. --%>
                        <div class="qsx-header">
                            <div class="qsx-header__left">
                                <div class="qsx-header__icon">&#127974;</div>
                                <div>
                                    <div class="qs-title">Bank Statement Upload</div>
                                    <div class="qs-subtitle">Finance / Bank Statement Upload</div>
                                </div>
                            </div>
                            <div class="qsx-header__right">
                                <div class="qsx-header__actions">
                                    <asp:Panel ID="pnlup" runat="server">
                                        <asp:Button ID="btnUpload" runat="server" Width="50" CssClass="btn" OnClientClick="return validateUpload();"
                                            Text="Upload"></asp:Button>
                                        <asp:Button ID="btnReset" runat="server" Width="45" CssClass="btn" OnClientClick="return fnReset();"
                                            Text="Reset"></asp:Button>
                                    </asp:Panel>
                                    <asp:UpdatePanel ID="Upnladdclear" runat="server" ChildrenAsTriggers="false" UpdateMode="Conditional">
                                        <ContentTemplate>
                                            <asp:Panel ID="pnladdclear" runat="server">
                                                <asp:Button ID="btnSave" runat="server" Width="45" CssClass="btn" Text="Add"
                                                    OnClientClick="return fnAdd();"></asp:Button>
                                                <asp:Button ID="btnClear" runat="server" Width="55" CssClass="btn" Text="Clear"
                                                    OnClientClick="return fnclear();"></asp:Button>
                                            </asp:Panel>
                                        </ContentTemplate>
                                    </asp:UpdatePanel>
                                </div>
                            </div>
                        </div>
                <table class="bor_table qsx-maintable" align="center" cellspacing="0" cellpadding="0" width="1000px" border="0">
                    <tbody>
                        <tr>
                            <td>
                                <asp:UpdatePanel ID="Upnlhid" runat="server" ChildrenAsTriggers="false" UpdateMode="Conditional">
                                    <ContentTemplate>
                                        <asp:HiddenField ID="hidAccountNo" runat="server" />
                                        <asp:HiddenField ID="hidDateTxt" runat="server" />
                                        <asp:HiddenField ID="hidRefTxt" runat="server" />
                                        <asp:HiddenField ID="hidRemTxt" runat="server" />
                                        <asp:HiddenField ID="hidCreditTxt" runat="server" />
                                        <asp:HiddenField ID="hidDebitTxt" runat="server" />
                                        <asp:HiddenField ID="hidBalTxt" runat="server" />
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </td>
                        </tr>
                        <!--upload-->
                        <tr>
                            <td>
                                <div class="qs-card qs-gap qsx-headcard">
                                    <div class="qs-section-hd">
                                        <div class="qs-section-hd__dot"></div>
                                        Upload</div>
                                    <div class="qs-card__body">
                                        <div class="qsx-filterbar">
                                            <asp:Panel ID="pnlBL" runat="server">
                                                <span class="qs-label">Bank Ledger</span>
                                                <asp:DropDownList ID="cboBankLedger" runat="server" CssClass="txtbox"
                                                    TabIndex="19">
                                                    <asp:ListItem Value="0">Select</asp:ListItem>
                                                </asp:DropDownList>
                                            </asp:Panel>
                                            <asp:FileUpload ID="FileBnkStmtUpload" runat="server" onchange="clearLabel()"></asp:FileUpload>
                                        </div>
                                        <div class="qsx-msg">
                                            <asp:UpdatePanel ID="Upnlmsg" runat="server" ChildrenAsTriggers="false" UpdateMode="Conditional">
                                                <ContentTemplate>
                                                    <asp:Label ID="lblFileErrMsg" class="error_msg" runat="server"></asp:Label>
                                                </ContentTemplate>
                                            </asp:UpdatePanel>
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
                                        </div>
                                    </div>
                                </div>
                            </td>
                        </tr>
                        <!--end upload-->
                        <!--statement-->
                        <tr>
                            <td>
                                <div class="qs-card qs-gap qsx-stmtcard">
                                    <div class="qs-section-hd">
                                        <div class="qs-section-hd__dot"></div>
                                        Bank Statement</div>
                                    <div class="qs-card__body" style="padding: 10px 12px;">
                                        <asp:UpdatePanel ID="upnlStatement" runat="server" UpdateMode="Conditional">
                                            <ContentTemplate>
                                                <asp:Panel ID="pnlStatement" runat="server">
                                                    <div class="grid-scroll">
                                                        <asp:GridView ID="grdStatement" runat="server" AutoGenerateColumns="true"
                                                            OnRowDataBound="grdStatement_RowDataBound" CssClass="auto-grid" OnPreRender="grdStatement_PreRender">
                                                            <RowStyle CssClass="grd_content"></RowStyle>
                                                            <HeaderStyle CssClass="grd_head"></HeaderStyle>
                                                            <AlternatingRowStyle CssClass="grd_altcolrs"></AlternatingRowStyle>
                                                        </asp:GridView>
                                                    </div>
                                                    <div class="qsx-msg" style="margin-top: 10px;">
                                                        <asp:Label ID="lblQtyErrMsg" class="error_msg" runat="server"></asp:Label>
                                                    </div>
                                                </asp:Panel>
                                            </ContentTemplate>
                                        </asp:UpdatePanel>
                                    </div>
                                </div>
                            </td>
                        </tr>
                        <!--end statement-->
                    </tbody>
                </table>
                    </div>
                </div>
                <%-- /qsx-page /qsxFitRoot --%>
            </ContentTemplate>
            <Triggers>
                <asp:PostBackTrigger ControlID="btnUpload" />
            </Triggers>
        </asp:UpdatePanel>
    </div>
    <br />
</asp:Content>
