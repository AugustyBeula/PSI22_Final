<%@ Page Language="VB" MasterPageFile="~/General/MasterPage.master" AutoEventWireup="false" CodeFile="TN_Ledger_Type.aspx.vb" Inherits="Fiance_TN_Ledger_Type" Title="Ledger Type" %>

<%@ Register TagPrefix="usrctrl" TagName="AMDVC" Src="~/Usr_Ctrl/usrctrl_GENAMDVC_RightsVer2.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="Color" Src="~/Usr_Ctrl/FocusColoring.ascx" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script language='JavaScript' src="../js/LedgerTypes.js?v=1.3" type='text/javascript'></script>
    <script language='javascript' src="../js/UsrCtrl.js"></script>

    <!-- Redesign: same look as the other redesigned masters (Bank / Country).
         Original markup: TN_Ledger_Type.aspx.bak_predesign. All control IDs unchanged. -->
    <link rel="stylesheet" href="../css/quotation-page.css?v=1" />
    <style type="text/css">
        .qtn-app .qsx-dept-card { max-width: 720px; margin-left: auto; margin-right: auto; }
        .qtn-app .qsx-dept-card .qs-card__body { --qs-col-label: 130px; padding: 14px 22px 18px; }
        .qtn-app .qsx-dept-card .qs-form-row { min-height: 42px; align-items: center; }
        .qtn-app .qsx-dept-card .qs-form-row__label { justify-content: flex-end; text-align: right; }
        .qtn-app .qsx-dept-card .qs-label { white-space: nowrap; }
        .qtn-app .qsx-dept-card .lbl_chk { white-space: nowrap; }
        .qtn-app .qsx-dept-card .lbl_chk label {
            font-family: var(--qs-font); font-size: var(--qs-fs-sm); font-weight: 600; color: var(--qs-text-label); margin-left: 4px;
        }
        .qtn-app .qsx-dept-card input[type="checkbox"] { accent-color: #24598c; vertical-align: middle; }
        .qtn-app .qsx-dept-card .qsx-chk-row { display: flex; align-items: center; gap: 18px; }

        /* Name 330px, Basic Type 220px */
        .qtn-app .qsx-dept-card input[id$="txtName"] { width: 330px !important; max-width: 330px; height: 26px; box-sizing: border-box; flex: 0 0 auto; }
        .qtn-app .qsx-dept-card .qsx-sel-wrap select { width: 220px !important; height: 26px; }

        /* Tighter label gap; rows share one width and sit centred in the card */
        .qtn-app .qsx-dept-card .qs-card__body .qs-form-row {
            grid-template-columns: 100px 430px; column-gap: 14px;
            width: max-content; max-width: 100%; margin-left: auto; margin-right: auto;
        }
        .qtn-app .qsx-dept-card .qs-card__body .qs-form-row__label { padding-right: 0; }

        /* Header: AMDVC + Ledger List on one line */
        .qtn-app .qsx-header__actions [id$="UpdatePanelCtrl"] { display: flex; align-items: center; gap: 10px; }
    </style>

    <br />
    <div>
        <asp:ScriptManager ID="ScriptManager1" EnablePartialRendering="true" runat="server">
            <Services>
                <asp:ServiceReference Path="~/webservice/LedgerTypesService.asmx" />
            </Services>
        </asp:ScriptManager>
        <asp:UpdatePanel ID="UpdatePanelSecond" runat="server" UpdateMode="Conditional" ChildrenAsTriggers="false">
            <ContentTemplate>
                <input id="hidid" type="hidden" runat="server" />
                <div id="qsxFitRoot">
                <div class="qsx-page qtn-app">
                    <div class="qsx-header">
                        <div class="qsx-header__left">
                            <div class="qsx-header__icon">&#128209;</div>
                            <div>
                                <div class="qs-title">Ledger Type</div>
                                <div class="qs-subtitle">Masters</div>
                            </div>
                        </div>
                        <div class="qsx-header__right">
                            <div class="qsx-header__actions">
                                <asp:UpdatePanel ID="UpdatePanelCtrl" runat="server">
                                    <ContentTemplate>
                                        <usrctrl:AMDVC ID="AMDVC" runat="server"></usrctrl:AMDVC>
                                        <input id="btnLedgerList" class="btn" tabindex="79" type="button" onclick="fnLedgerList();"
                                            value="Ledger List" runat="server" />
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </div>
                        </div>
                    </div>

                    <div class="qs-card qs-gap qsx-headcard qsx-dept-card">
                        <div class="qs-section-hd"><div class="qs-section-hd__dot"></div>Ledger Type Details</div>
                        <div class="qs-card__body">
                            <div class="qs-form-row">
                                <div class="qs-form-row__label"><span class="qs-label">Name</span></div>
                                <div class="qs-form-row__ctrl">
                                    <asp:TextBox ID="txtName" runat="server" CssClass="txtbox" Width="246" MaxLength="25" TabIndex="1"></asp:TextBox>
                                </div>
                            </div>
                            <div class="qs-form-row">
                                <div class="qs-form-row__label"><span class="qs-label">Basic Type</span></div>
                                <div class="qs-form-row__ctrl">
                                    <div class="qsx-sel-wrap"><asp:DropDownList ID="cboBasicType" runat="server" CssClass="txtbox" Width="250" TabIndex="2"></asp:DropDownList></div>
                                </div>
                            </div>
                            <div class="qs-form-row">
                                <div class="qs-form-row__label"></div>
                                <div class="qs-form-row__ctrl">
                                    <div class="qsx-chk-row">
                                        <asp:CheckBox ID="chkHasAddress" runat="server" CssClass="lbl_chk" Text="Has Address?" TabIndex="3"></asp:CheckBox>
                                        <div id="divActive">
                                            <asp:CheckBox ID="chkIsActive" TabIndex="4" runat="server" CssClass="lbl_chk" Visible="false" Text="Active?"></asp:CheckBox>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div></div><%-- /qsx-page /qsxFitRoot --%>
            </ContentTemplate>
        </asp:UpdatePanel>
    </div>
    <usrctrl:Color ID="GridColor" runat="server"></usrctrl:Color>
    <br />
</asp:Content>
