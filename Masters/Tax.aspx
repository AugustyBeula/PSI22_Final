<%@ Page Language="VB" MasterPageFile="~/General/MasterPage.master" AutoEventWireup="false"
    CodeFile="Tax.aspx.vb" Inherits="Masters_Tax" Title="Tax" %>

<%@ Register Assembly="System.Web.Extensions, Version=1.0.61025.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35"
    Namespace="System.Web.UI" TagPrefix="asp" %>
<%@ Register TagPrefix="usrctrl" TagName="Color" Src="~/Usr_Ctrl/FocusColoring.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="AMDVC" Src="~/Usr_Ctrl/usrctrl_GENAMDVC_RightsVer1.1.ascx" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <br />

    <script language='javascript' type='text/javascript' src='../js/Tax.js'></script>

    <script language='javascript' src="../js/UsrCtrl.js"></script>

    <!-- Redesign: same look as Masters/Department.aspx (qsx header + card).
         Original markup: Tax.aspx.bak_predesign. All control IDs unchanged. -->
    <link rel="stylesheet" href="../css/quotation-page.css?v=1" />
    <style type="text/css">
        .qtn-app .qsx-dept-card { max-width: 720px; margin-left: auto; margin-right: auto; }
        .qtn-app .qsx-dept-card .qs-card__body { --qs-col-label: 130px; padding: 14px 22px 18px; }
        .qtn-app .qsx-dept-card .qs-form-row { min-height: 42px; align-items: center; }
        .qtn-app .qsx-dept-card .qs-form-row__label { justify-content: flex-end; text-align: right; }
        .qtn-app .qsx-dept-card .qsx-dept-namerow,
        .qtn-app .qsx-dept-card .qsx-tax-row { display: flex; align-items: center; gap: 10px; }
        .qtn-app .qsx-dept-card .qsx-dept-namerow input[type="text"] { flex: 1 1 auto; }
        .qtn-app .qsx-dept-card .qsx-tax-pct { font-family: var(--qs-font); font-size: var(--qs-fs-sm); font-weight: 600; color: var(--qs-text-label); }
        .qtn-app .qsx-dept-card .qsx-tax-row .lbl {
            font-family: var(--qs-font); font-size: var(--qs-fs-sm); font-weight: 600; color: var(--qs-text-label);
            margin-left: 14px; white-space: nowrap; background: none; padding: 0;
        }
        .qtn-app .qsx-dept-card input[id$="txtTax"] { width: 70px !important; text-align: right; }
        .qtn-app .qsx-dept-card select[id$="CboVAT"] { width: auto !important; flex: 1 1 auto; min-width: 0; height: 26px; }
        /* Name box and the Tax row share one right edge */
        .qtn-app .qsx-dept-card .qsx-dept-namerow input.txtbox_name { flex: 0 0 auto; width: 330px !important; }
        .qtn-app .qsx-dept-card .qsx-tax-row { width: 330px !important; max-width: 330px; }
        /* Tighter label gap; rows share one width and sit centred in the card */
        .qtn-app .qsx-dept-card .qs-card__body .qs-form-row {
            grid-template-columns: 100px 430px; column-gap: 14px;
            width: max-content; max-width: 100%; margin-left: auto; margin-right: auto;
        }
        .qtn-app .qsx-dept-card .qs-card__body .qs-form-row__label { padding-right: 0; }
        .qtn-app .qsx-dept-card select[id$="CboClassification"] { width: 160px !important; height: 26px; }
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
    </style>

    <asp:ScriptManager ID="ScriptManager1" EnablePartialRendering="true" runat="server">
        <Services>
            <asp:ServiceReference Path="~/webservice/taxService.asmx"></asp:ServiceReference>
        </Services>
    </asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <input id="hid_id" type="hidden" runat="server" />
            <asp:HiddenField ID="hid_rblVat" runat="server"></asp:HiddenField>
            <div id="qsxFitRoot">
            <div class="qsx-page qtn-app">
                <div class="qsx-header">
                    <div class="qsx-header__left">
                        <div class="qsx-header__icon">&#37;</div>
                        <div>
                            <div class="qs-title">Tax</div>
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
                    <div class="qs-section-hd"><div class="qs-section-hd__dot"></div>Tax Details</div>
                    <div class="qs-card__body">
                        <div class="qs-form-row">
                            <div class="qs-form-row__label"><span class="qs-label">Name</span></div>
                            <div class="qs-form-row__ctrl">
                                <div class="qsx-dept-namerow">
                                    <asp:TextBox ID="txtName" TabIndex="1" runat="server" CssClass="txtbox_name" MaxLength="50"
                                        Width="300"></asp:TextBox>
                                    <div id="divActive">
                                        <asp:CheckBox ID="chkActive" TabIndex="2" runat="server" CssClass="lblchkbox" Text="Active?"
                                            Visible="false"></asp:CheckBox>
                                    </div>
                                </div>
                            </div>
                        </div>
                        <div class="qs-form-row">
                            <div class="qs-form-row__label"><span class="qs-label">Tax</span></div>
                            <div class="qs-form-row__ctrl">
                                <div class="qsx-tax-row">
                                    <asp:TextBox ID="txtTax" TabIndex="3" onkeypress="return PrecessKeyDecimal(this,event)"
                                        runat="server" CssClass="txtbox" MaxLength="5" Width="50"></asp:TextBox>
                                    <span class="qsx-tax-pct">%</span>
                                    <asp:Label ID="lblTaxType" runat="server" CssClass="lbl" Text="Tax Type"></asp:Label>
                                    <asp:DropDownList ID="CboVAT" TabIndex="4" runat="server" CssClass="txtbox" Width="80">
                                        <asp:ListItem Value="-1">Select</asp:ListItem>
                                        <asp:ListItem Value="0">Non Vat</asp:ListItem>
                                        <asp:ListItem Value="1">Is Vat</asp:ListItem>
                                        <asp:ListItem Value="2">Import</asp:ListItem>
                                        <asp:ListItem Value="3">GST</asp:ListItem>
                                    </asp:DropDownList>
                                </div>
                            </div>
                        </div>
                        <div class="qs-form-row">
                            <div class="qs-form-row__label"><span class="qs-label">Classification</span></div>
                            <div class="qs-form-row__ctrl">
                                <asp:DropDownList ID="CboClassification" TabIndex="5" runat="server" CssClass="txtbox"
                                    Enabled="false" Width="120">
                                    <asp:ListItem Value="-1">Select</asp:ListItem>
                                    <asp:ListItem Value="1" Selected="True">GST</asp:ListItem>
                                    <asp:ListItem Value="2">Non GST</asp:ListItem>
                                    <asp:ListItem Value="3">GST Exempted</asp:ListItem>
                                </asp:DropDownList>
                            </div>
                        </div>
                    </div>
                </div>
            </div></div><%-- /qsx-page /qsxFitRoot --%>
        </ContentTemplate>
    </asp:UpdatePanel>
    <br />
    <usrctrl:Color ID="GridColor" runat="server"></usrctrl:Color>
</asp:Content>
