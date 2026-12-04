<%@ Page Language="VB" MasterPageFile="~/General/MasterPage.master" AutoEventWireup="false"
    CodeFile="Other_Charge.aspx.vb" Inherits="Masters_Other_Charge" Title="Other Charge" %>

<%@ Register TagPrefix="usrctrl" TagName="AMDVC" Src="~/Usr_Ctrl/usrctrl_GENAMDVC_RightsVer1.1.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="Color" Src="~/Usr_Ctrl/FocusColoring.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="SearchList" Src="~/Usr_Ctrl/UsrCtrl_SearchListVer2.ascx" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <script language='JavaScript' src='../js/OtherCharges.js?v=1.3' type='text/javascript'></script>

    <script language='javascript' type='text/javascript' src='../js/UsrCtrl.js'></script>

    <!-- Redesign: same look as Masters/Service_Status.aspx (qsx header + card).
         Original markup: Other_Charge.aspx.bak_predesign. All control IDs unchanged. -->
    <link rel="stylesheet" href="../css/quotation-page.css?v=1" />
    <style type="text/css">
        .qtn-app .qsx-dept-card { max-width: 720px; margin-left: auto; margin-right: auto; }
        .qtn-app .qsx-dept-card .qs-card__body { --qs-col-label: 130px; padding: 14px 22px 18px; }
        .qtn-app .qsx-dept-card .qs-form-row { min-height: 42px; align-items: center; }
        .qtn-app .qsx-dept-card .qs-form-row__label { justify-content: flex-end; text-align: right; }
        .qtn-app .qsx-dept-card .qs-label { white-space: nowrap; }
        .qtn-app .qsx-dept-card .qsx-dept-namerow { display: flex; align-items: center; gap: 10px; }
        .qtn-app .qsx-dept-card .lblchkbox { white-space: nowrap; }
        .qtn-app .qsx-dept-card .lblchkbox label {
            font-family: var(--qs-font); font-size: var(--qs-fs-sm); font-weight: 600; color: var(--qs-text-label); margin-left: 4px;
        }
        .qtn-app .qsx-dept-card input[type="checkbox"] { accent-color: #24598c; vertical-align: middle; }

        /* txtbox_name is not in the theme's input list; style it the same */
        .qtn-app input.txtbox_name {
            font-family: var(--qs-font); font-size: var(--qs-fs-sm); color: var(--qs-text);
            background: var(--qs-surface-raised); border: 1.5px solid var(--qs-border); border-radius: var(--qs-r-sm);
            box-shadow: var(--qs-shadow-inset); outline: none; padding: 0 8px; height: 26px; box-sizing: border-box;
            width: 100% !important; max-width: 420px; transition: var(--qs-transition);
        }
        .qtn-app input.txtbox_name:focus { border-color: var(--qs-accent); box-shadow: var(--qs-focus-ring), var(--qs-shadow-inset); }
        .qtn-app input.txtbox_name[disabled] { background: #f1f5f9; font-weight: 700; }
        .qtn-app .qsx-dept-card .qsx-dept-namerow input.txtbox_name { flex: 0 0 auto; width: 330px !important; max-width: 330px; }

        /* Ledger search list: same width as Name */
        .qtn-app .qsx-dept-card .qsx-sl { width: 330px; flex: 0 0 auto; }

        /* SAC Code + Taxable? on one line */
        .qtn-app .qsx-dept-card .qsx-sac-row { display: flex; align-items: center; gap: 18px; }
        .qtn-app .qsx-dept-card input[id$="txtSACCode"] { width: 130px !important; height: 26px; }

        /* Tighter label gap; rows share one width and sit centred in the card */
        .qtn-app .qsx-dept-card .qs-card__body .qs-form-row {
            grid-template-columns: 100px 430px; column-gap: 14px;
            width: max-content; max-width: 100%; margin-left: auto; margin-right: auto;
        }
        .qtn-app .qsx-dept-card .qs-card__body .qs-form-row__label { padding-right: 0; }
    </style>

    <asp:ScriptManager ID="ScriptManager1" runat="server">
        <Services>
            <asp:ServiceReference Path="~/webservice/OtherChargeService.asmx" />
            <asp:ServiceReference Path="~/WebService/SearchList.asmx"></asp:ServiceReference>
        </Services>
    </asp:ScriptManager>
    <br />
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <input id="hidid" type="hidden" runat="server" /><asp:HiddenField ID="hid_LedgerID"
                runat="server"></asp:HiddenField>
            <div id="qsxFitRoot">
            <div class="qsx-page qtn-app">
                <div class="qsx-header">
                    <div class="qsx-header__left">
                        <div class="qsx-header__icon">&#8377;</div>
                        <div>
                            <div class="qs-title">Other Charge</div>
                            <div class="qs-subtitle">Masters</div>
                        </div>
                    </div>
                    <div class="qsx-header__right">
                        <div class="qsx-header__actions">
                            <usrctrl:AMDVC ID="AMDVC" runat="server"></usrctrl:AMDVC>
                        </div>
                    </div>
                </div>

                <div class="qs-card qs-gap qsx-headcard qsx-dept-card">
                    <div class="qs-section-hd"><div class="qs-section-hd__dot"></div>Other Charge Details</div>
                    <div class="qs-card__body">
                        <div class="qs-form-row">
                            <div class="qs-form-row__label"><span class="qs-label">Name</span></div>
                            <div class="qs-form-row__ctrl">
                                <div class="qsx-dept-namerow">
                                    <asp:TextBox ID="txtName" TabIndex="1" runat="server" Width="300" MaxLength="50"
                                        CssClass="txtbox_name"></asp:TextBox>
                                    <div id="divActive">
                                        <asp:CheckBox ID="chkActive" TabIndex="2" runat="server" CssClass="lblchkbox" Text="Active?"
                                            Visible="false"></asp:CheckBox></div>
                                </div>
                            </div>
                        </div>
                        <div class="qs-form-row">
                            <div class="qs-form-row__label"><span class="qs-label">Ledger</span></div>
                            <div class="qs-form-row__ctrl">
                                <div class="qsx-sl">
                                    <usrctrl:SearchList ID="usrctrlLedger" TabIndex="1" runat="server" MaxLength="50"
                                        UsrCtrlWidth="300" ListHeight="75" DelayTime="250" ItemSelectedJsFn="fnLedgerselected();"
                                        WebFunctionName="GetLedgersForBinding" WebServiceName="SearchList" ValidateJsFn="fnLAIEParam();">
                                    </usrctrl:SearchList>
                                </div>
                            </div>
                        </div>
                        <div class="qs-form-row">
                            <div class="qs-form-row__label"><span class="qs-label">SAC Code</span></div>
                            <div class="qs-form-row__ctrl">
                                <div class="qsx-sac-row">
                                    <asp:TextBox ID="txtSACCode" runat ="server" CssClass="txtbox_no" onkeypress="return ProcessKeyAlfaNumericNew(this,event)"  Width ="100" TabIndex="4" MaxLength ="8"></asp:TextBox>
                                    <asp:CheckBox ID="chkTaxable" TabIndex="5" runat="server" CssClass="lblchkbox" Text="Taxable?"></asp:CheckBox>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div></div><%-- /qsx-page /qsxFitRoot --%>
        </ContentTemplate>
    </asp:UpdatePanel>
    <usrctrl:Color ID="GridColor" runat="server"></usrctrl:Color>
    <br />
</asp:Content>
