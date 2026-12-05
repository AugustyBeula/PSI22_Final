<%@ Page Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false" CodeFile="TN_Voucher_Type.aspx.vb" Inherits="FA_TN_Voucher_Type" Title="Voucher Type" %>

<%@ Register TagPrefix="usrctrl" TagName="AMDVC" Src="~/Usr_Ctrl/usrctrl_GENAMDVC_RightsVer2.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="Color" Src="~/Usr_Ctrl/FocusColoring.ascx" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script language='javascript' src="../js/Vouchertypes.js" type="text/javascript"></script>
    <script language='javascript' src="../js/UsrCtrl.js" type="text/javascript"></script>

    <!-- Redesign: qsx header + card in the current theme.
         Original markup: TN_Voucher_Type.aspx.bak_predesign. All control IDs unchanged. -->
    <link rel="stylesheet" href="../css/quotation-page.css?v=1" />
    <style type="text/css">
        .qtn-app .qsx-vt-card { max-width: 760px; margin-left: auto; margin-right: auto; }
        .qtn-app .qsx-vt-card .qs-card__body { padding: 16px 24px 20px; }
        .qtn-app .qsx-vt-card .qs-label { white-space: nowrap; }
        .qtn-app .qsx-vt-card .lbl_chk { white-space: nowrap; }
        .qtn-app .qsx-vt-card .lbl_chk label {
            font-family: var(--qs-font); font-size: var(--qs-fs-sm); font-weight: 600; color: var(--qs-text-label); margin-left: 4px;
        }
        .qtn-app .qsx-vt-card input[type="checkbox"] { accent-color: #24598c; vertical-align: middle; }

        /* Fields: label | field | label | field, labels right-aligned */
        .qtn-app .qsx-vt-form {
            display: grid; grid-template-columns: 100px 220px 120px 200px; column-gap: 8px; row-gap: 12px;
            align-items: center; width: max-content; max-width: 100%; margin: 0 auto;
        }
        .qtn-app .qsx-vt-form .qsx-lbl { text-align: right; }
        .qtn-app .qsx-vt-form .qsx-span3 { grid-column: span 3; }
        /* Every field fills its grid cell, so Prefix / First A/C end exactly where Name ends */
        .qtn-app .qsx-vt-card input[id$="txtName"],
        .qtn-app .qsx-vt-card input[id$="txtShortName"],
        .qtn-app .qsx-vt-card input[id$="txtPrefix"],
        .qtn-app .qsx-vt-card select[id$="cboFirstAC"] { width: 100% !important; max-width: none !important; }
        .qtn-app .qsx-vt-card input.txtbox, .qtn-app .qsx-vt-card select.txtbox { height: 26px; box-sizing: border-box; }

        /* Applicable Ledger Types: two list panels side by side */
        .qtn-app .qsx-vt-sub {
            margin: 20px 0 12px; padding-top: 14px; border-top: 1px solid var(--qs-border-soft);
            text-align: center; font-family: var(--qs-font); font-size: 12px; font-weight: 700;
            letter-spacing: .05em; text-transform: uppercase; color: #24598c;
        }
        .qtn-app .qsx-vt-lists { display: flex; justify-content: center; gap: 28px; }
        .qtn-app .qsx-vt-list { width: 260px; border: 1px solid #d6e2ee; border-radius: 10px; overflow: hidden; background: #fff; box-shadow: 0 1px 2px rgba(15, 23, 42, .04); }
        .qtn-app .qsx-vt-list__hd {
            display: flex; align-items: center; justify-content: space-between; padding: 7px 12px;
            background: #24598c; color: #fff; font-family: var(--qs-font); font-size: 12px; font-weight: 700; letter-spacing: .04em;
        }
        .qtn-app .qsx-vt-list__hd label { color: #fff; font-weight: 600; font-size: 11px; margin-left: 4px; }
        .qtn-app .qsx-vt-list__hd input[type="checkbox"] { accent-color: #fff; }
        .qtn-app .qsx-vt-list div[id$="pnlDB"], .qtn-app .qsx-vt-list div[id$="pnlCR"] {
            width: 100% !important; height: 250px !important; border: 0 !important; border-radius: 0; background: #fff; padding: 6px 8px; box-sizing: border-box;
        }
        .qtn-app .qsx-vt-list table[id$="chklstDB"], .qtn-app .qsx-vt-list table[id$="chklstCR"] { width: 100%; }
        .qtn-app .qsx-vt-list table[id$="chklstDB"] td, .qtn-app .qsx-vt-list table[id$="chklstCR"] td { padding: 3px 4px; border-bottom: 1px solid #eef3f8; }
        .qtn-app .qsx-vt-list table[id$="chklstDB"] tr:hover td, .qtn-app .qsx-vt-list table[id$="chklstCR"] tr:hover td { background: #eef5fd; }
    </style>

    <br />
    <div>
        <asp:ScriptManager ID="ScriptManager1" EnablePartialRendering="true" runat="server">
            <Services>
                <asp:ServiceReference Path="~/webservice/VoucherTypeService.asmx" />
            </Services>
        </asp:ScriptManager>
        <asp:UpdatePanel ID="UpdatePanelSecond" runat="server" UpdateMode="Conditional" ChildrenAsTriggers="false">
            <ContentTemplate>
                <input id="hidid" type="hidden" runat="server" />
                <input id="hidyear" type="hidden" runat="server" />
                <asp:HiddenField ID="hidChk" runat="server"></asp:HiddenField>
                <asp:HiddenField ID="HidChangeIndex" runat="server" Value="0"></asp:HiddenField>
                <asp:HiddenField ID="hidSessclr" runat="server"></asp:HiddenField>
                <div id="qsxFitRoot">
                <div class="qsx-page qtn-app">
                    <div class="qsx-header">
                        <div class="qsx-header__left">
                            <div class="qsx-header__icon">&#129534;</div>
                            <div>
                                <div class="qs-title">Voucher Type</div>
                                <div class="qs-subtitle">Masters</div>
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

                    <div class="qs-card qs-gap qsx-vt-card">
                        <div class="qs-section-hd"><div class="qs-section-hd__dot"></div>Voucher Type Details</div>
                        <div class="qs-card__body">
                            <div class="qsx-vt-form">
                                <div class="qsx-lbl"><span class="qs-label">Name</span></div>
                                <div class="qsx-span3">
                                    <asp:TextBox ID="txtName" runat="server" CssClass="txtbox" TabIndex="1" Width="456"></asp:TextBox>
                                </div>

                                <div class="qsx-lbl"><span class="qs-label">Short Name</span></div>
                                <div>
                                    <asp:TextBox ID="txtShortName" runat="server" CssClass="txtbox" TabIndex="2" Width="178"></asp:TextBox>
                                </div>
                                <div class="qsx-lbl"><span class="qs-label">Vouch. Ref. Prefix</span></div>
                                <div>
                                    <asp:TextBox ID="txtPrefix" runat="server" TabIndex="3" CssClass="txtbox" Width="144"></asp:TextBox>
                                </div>

                                <div class="qsx-lbl"><span class="qs-label">Defaults</span></div>
                                <div>
                                    <asp:CheckBox ID="chkDefaults" runat="server" CssClass="lbl_chk" Text="Affects Balance?" TabIndex="4"></asp:CheckBox>
                                </div>
                                <div class="qsx-lbl"><span class="qs-label">First A/C</span></div>
                                <div>
                                    <asp:DropDownList ID="cboFirstAC" runat="server" Width="149" CssClass="txtbox" TabIndex="5"></asp:DropDownList>
                                </div>
                            </div>

                            <div class="qsx-vt-sub">Applicable Ledger Types</div>
                            <div class="qsx-vt-lists">
                                <div class="qsx-vt-list">
                                    <div class="qsx-vt-list__hd">
                                        <span>DB</span>
                                        <span><asp:CheckBox ID="chkDB" onclick="fnChkALL(1);" runat="server" TabIndex="6" Text="All"></asp:CheckBox></span>
                                    </div>
                                    <asp:UpdatePanel ID="UpdatePanelChklstDB" runat="server" ChildrenAsTriggers="false" UpdateMode="Conditional">
                                        <ContentTemplate>
                                            <input id="hidDBID" type="hidden" runat="server" />
                                            <asp:HiddenField ID="hid_ChkCount" runat="server"></asp:HiddenField>
                                            <asp:HiddenField ID="hid_GridFormat" runat="server"></asp:HiddenField>
                                            <asp:Panel runat="server" ID="pnlDB" Height="250px" ScrollBars="auto" Width="180">
                                                <asp:CheckBoxList ID="chklstDB" runat="server" CssClass="lbl_chk" onclick="fnChk(1);" TabIndex="7"></asp:CheckBoxList>
                                            </asp:Panel>
                                        </ContentTemplate>
                                    </asp:UpdatePanel>
                                </div>
                                <div class="qsx-vt-list">
                                    <div class="qsx-vt-list__hd">
                                        <span>CR</span>
                                        <span><asp:CheckBox ID="chkCR" onclick="fnChkALL(2);" runat="server" TabIndex="8" Text="All"></asp:CheckBox></span>
                                    </div>
                                    <asp:UpdatePanel ID="UpdatePanelChklstCR" runat="server" ChildrenAsTriggers="false" UpdateMode="Conditional">
                                        <ContentTemplate>
                                            <input id="hidCRID" type="hidden" runat="server" />
                                            <asp:Panel ID="pnlCR" runat="server" Height="250px" ScrollBars="auto" Width="180">
                                                <asp:CheckBoxList ID="chklstCR" runat="server" CssClass="lbl_chk" onclick="fnChk(2);" TabIndex="9"></asp:CheckBoxList>
                                            </asp:Panel>
                                        </ContentTemplate>
                                    </asp:UpdatePanel>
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
