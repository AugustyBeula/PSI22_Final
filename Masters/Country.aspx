<%@ Page Language="VB" MasterPageFile="~/General/MasterPage.master" AutoEventWireup="false" CodeFile="Country.aspx.vb" Inherits="Masters_Country" title="Country"%>
<%@ Register TagPrefix="usrctrl" TagName="AMDVC"	Src="~/Usr_Ctrl/usrctrl_GENAMDVC_RightsVer1.1.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="Color" Src="~/Usr_Ctrl/FocusColoring.ascx"  %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
<script language='javascript' type='text/javascript' src='../js/Country.js?v=1'></script>
<script language='javascript' type='text/javascript' src='../js/UsrCtrl.js'></script>

    <!-- Redesign: same look as the other redesigned masters (Bank / Other Charge).
         Original markup: Country.aspx.bak_predesign. All control IDs unchanged. -->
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
            width: 330px !important; max-width: 330px; flex: 0 0 auto; transition: var(--qs-transition);
        }
        .qtn-app input.txtbox_name:focus { border-color: var(--qs-accent); box-shadow: var(--qs-focus-ring), var(--qs-shadow-inset); }
        .qtn-app input.txtbox_name[disabled] { background: #f1f5f9; font-weight: 700; }
        .qtn-app .qsx-dept-card input[id$="txtAlias"] { width: 165px !important; }
        .qtn-app .qsx-dept-card .qsx-sel-wrap select { width: 200px !important; height: 26px; }

        /* Tighter label gap; rows share one width and sit centred in the card */
        .qtn-app .qsx-dept-card .qs-card__body .qs-form-row {
            grid-template-columns: 100px 430px; column-gap: 14px;
            width: max-content; max-width: 100%; margin-left: auto; margin-right: auto;
        }
        .qtn-app .qsx-dept-card .qs-card__body .qs-form-row__label { padding-right: 0; }
    </style>

<asp:ScriptManager id="ScriptManager1" runat="server"><services>
<asp:ServiceReference Path="~/webservice/CountryService.asmx"></asp:ServiceReference>
</services></asp:ScriptManager>
<br />
<asp:UpdatePanel id="UpdatePanel1" runat="server">
<contenttemplate>
            <INPUT id="hid_id" type=hidden runat="server" />
            <div id="qsxFitRoot">
            <div class="qsx-page qtn-app">
                <div class="qsx-header">
                    <div class="qsx-header__left">
                        <div class="qsx-header__icon">&#127760;</div>
                        <div>
                            <div class="qs-title">Country</div>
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
                    <div class="qs-section-hd"><div class="qs-section-hd__dot"></div>Country Details</div>
                    <div class="qs-card__body">
                        <div class="qs-form-row">
                            <div class="qs-form-row__label"><span class="qs-label">Name</span></div>
                            <div class="qs-form-row__ctrl">
                                <div class="qsx-dept-namerow">
                                    <asp:TextBox id="txtName" tabIndex=1 runat="server" CssClass="txtbox_name" MaxLength="50" Width="300"></asp:TextBox>
                                    <DIV id="divActive"><asp:CheckBox id="chkActive" tabIndex=2 runat="server" CssClass="lblchkbox" Text="Active?" Visible="false"></asp:CheckBox></DIV>
                                </div>
                            </div>
                        </div>
                        <div class="qs-form-row">
                            <div class="qs-form-row__label"><span class="qs-label">Alias</span></div>
                            <div class="qs-form-row__ctrl"><asp:TextBox id="txtAlias" tabIndex=3 runat="server" CssClass="txtbox_name" MaxLength="5" Width="150"></asp:TextBox></div>
                        </div>
                        <div class="qs-form-row">
                            <div class="qs-form-row__label"><span class="qs-label">Currency</span></div>
                            <div class="qs-form-row__ctrl"><div class="qsx-sel-wrap"><asp:DropDownList id="cboCurrencyID" tabIndex=4 runat="server" CssClass="txtbox" Width="155"></asp:DropDownList></div></div>
                        </div>
                    </div>
                </div>
            </div></div><%-- /qsx-page /qsxFitRoot --%>
</contenttemplate>
</asp:UpdatePanel>
<usrctrl:Color id="GridColor" runat="server"></usrctrl:Color>
<br />
</asp:Content>
