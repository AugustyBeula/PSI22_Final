<%@ Page Language="VB" MasterPageFile ="~/General/MasterPage.master" AutoEventWireup="false" CodeFile="Currency.aspx.vb" Inherits="Masters_Currency" %>
<%@ Register TagPrefix="usrctrl" TagName="AMDVC"	Src="~/Usr_Ctrl/usrctrl_GENAMDVC_RightsVer1.1.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="Color" Src="~/Usr_Ctrl/FocusColoring.ascx"  %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
<script language='JavaScript' src="../js/Currency.js"  type='text/javascript'></script>
<script language='javascript' src="../js/UsrCtrl.js"></script>

    <!-- Redesign: same look as the other redesigned masters (Country / Bank).
         Original markup: Currency.aspx.bak_predesign. All control IDs unchanged. -->
    <link rel="stylesheet" href="../css/quotation-page.css?v=1" />
    <style type="text/css">
        .qtn-app .qsx-dept-card { max-width: 720px; margin-left: auto; margin-right: auto; }
        .qtn-app .qsx-dept-card .qs-card__body { --qs-col-label: 130px; padding: 14px 22px 18px; }
        .qtn-app .qsx-dept-card .qs-form-row { min-height: 42px; align-items: center; }
        .qtn-app .qsx-dept-card .qs-form-row__label { justify-content: flex-end; text-align: right; }
        .qtn-app .qsx-dept-card .qs-label { white-space: nowrap; }
        .qtn-app .qsx-dept-card .qsx-dept-namerow { display: flex; align-items: center; gap: 12px; }
        .qtn-app .qsx-dept-card .lblchkbox { white-space: nowrap; }
        .qtn-app .qsx-dept-card .lblchkbox label {
            font-family: var(--qs-font); font-size: var(--qs-fs-sm); font-weight: 600; color: var(--qs-text-label); margin-left: 4px;
        }
        .qtn-app .qsx-dept-card input[type="checkbox"] { accent-color: #24598c; vertical-align: middle; }

        /* All three boxes the same width; example hint in muted text beside them */
        .qtn-app .qsx-dept-card .qsx-dept-namerow input.txtbox { width: 220px !important; height: 26px; flex: 0 0 auto; }
        .qtn-app .qsx-dept-card .qsx-cur-hint { font-family: var(--qs-font); font-size: var(--qs-fs-xs); font-weight: 600; color: var(--qs-text-3); white-space: nowrap; }

        /* Tighter label gap; rows share one width and sit centred in the card */
        .qtn-app .qsx-dept-card .qs-card__body .qs-form-row {
            grid-template-columns: 100px 330px; column-gap: 14px;
            width: max-content; max-width: 100%; margin-left: auto; margin-right: auto;
        }
        .qtn-app .qsx-dept-card .qs-card__body .qs-form-row__label { padding-right: 0; }
    </style>

<br />
<asp:ScriptManager ID ="ScriptManager1" EnablePartialRendering ="true" runat ="server" >
<Services >
<asp:ServiceReference Path ="~/webservice/CurrencyService.asmx"/>
</Services>
</asp:ScriptManager>
<asp:UpdatePanel ID="UpdatePanel1" runat=server >
<ContentTemplate >
            <INPUT id="hidid" type=hidden runat="server" />
            <div id="qsxFitRoot">
            <div class="qsx-page qtn-app">
                <div class="qsx-header">
                    <div class="qsx-header__left">
                        <div class="qsx-header__icon">&#128177;</div>
                        <div>
                            <div class="qs-title">Currency</div>
                            <div class="qs-subtitle">Masters</div>
                        </div>
                    </div>
                    <div class="qsx-header__right">
                        <div class="qsx-header__actions">
                            <usrctrl:AMDVC id="AMDVC" runat="server"></usrctrl:AMDVC>
                        </div>
                    </div>
                </div>

                <div class="qs-card qs-gap qsx-headcard qsx-dept-card">
                    <div class="qs-section-hd"><div class="qs-section-hd__dot"></div>Currency Details</div>
                    <div class="qs-card__body">
                        <div class="qs-form-row">
                            <div class="qs-form-row__label"><span class="qs-label">Name</span></div>
                            <div class="qs-form-row__ctrl">
                                <div class="qsx-dept-namerow">
                                    <asp:TextBox id="txtName" tabIndex=1 runat="server" MaxLength="50" CssClass="txtbox" Width="175"></asp:TextBox>
                                    <DIV id="divActive"><asp:CheckBox id="chkActive" tabIndex=2 runat="server" CssClass="lblchkbox" Text="Active?"></asp:CheckBox></DIV>
                                </div>
                            </div>
                        </div>
<!--<tr>
<td class="lbl">Symbol</td>
<td colspan="2"><asp:TextBox id="txtSymbol" tabIndex=3 runat="server" MaxLength="5" CssClass="txtbox" Width="175"></asp:TextBox></td>
</tr>
<tr>
<td height="5" colspan="3"></td>
</tr>-->
                        <div class="qs-form-row">
                            <div class="qs-form-row__label"><span class="qs-label">Short Name</span></div>
                            <div class="qs-form-row__ctrl">
                                <div class="qsx-dept-namerow">
                                    <asp:TextBox id="txtShortName" tabIndex=4 runat="server" MaxLength="50" CssClass="txtbox" Width="175"></asp:TextBox>
                                    <span class="qsx-cur-hint">Ex: Rs</span>
                                </div>
                            </div>
                        </div>
                        <div class="qs-form-row">
                            <div class="qs-form-row__label"><span class="qs-label">Fraction Name</span></div>
                            <div class="qs-form-row__ctrl">
                                <div class="qsx-dept-namerow">
                                    <asp:TextBox id="txtFraction" tabIndex=5 runat="server" MaxLength="50" CssClass="txtbox" Width="175"></asp:TextBox>
                                    <span class="qsx-cur-hint">Ex: Paise</span>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div></div><%-- /qsx-page /qsxFitRoot --%>
</ContentTemplate>
</asp:UpdatePanel>
<usrctrl:Color id="GridColor" runat="server"></usrctrl:Color>
<br />
</asp:Content>
