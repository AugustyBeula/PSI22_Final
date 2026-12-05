<%@ Page Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false" CodeFile="TN_Despatch_Advice.aspx.vb" Inherits="Sales_TN_Despatch_Advice" Title="Despatch Advice" %>

<%@ Register TagPrefix="usrctrl" TagName="AMDVC" Src="~/Usr_Ctrl/usrctrl_GENAMDVC_RightsVer2.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="Color" Src="~/Usr_Ctrl/FocusColoring.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="SearchList" Src="~/Usr_Ctrl/UsrCtrl_SearchListVer2.ascx" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <br />
    <script language="javascript" src="../js/DespatchAdvice.js?ver1.2" type="text/javascript"></script>
    <script language='javascript' src="../js/calendar.js" type="text/javascript"></script>
    <script language='javascript' src="../js/calendar-en.js" type="text/javascript"></script>
    <script language='javascript' src="../js/calendar-setup.js" type="text/javascript"></script>
    <script language='javascript' src="../js/UsrCtrl.js"></script>

    <!-- Redesign: qsx header + card in the current theme (same layout as Voucher Type).
         Original markup: TN_Despatch_Advice.aspx.bak_predesign. All control IDs unchanged. -->
    <link rel="stylesheet" href="../css/quotation-page.css?v=1" />
    <style type="text/css">
        .qtn-app .qsx-dsp-card { max-width: 680px; margin-left: auto; margin-right: auto; }
        .qtn-app .qsx-dsp-card .qs-card__body { padding: 18px 24px 22px; }
        .qtn-app .qsx-dsp-card .qs-label { white-space: nowrap; }

        /* label | field | label | field, labels right-aligned */
        .qtn-app .qsx-dsp-form {
            display: grid; grid-template-columns: 110px 140px 110px 190px; column-gap: 8px; row-gap: 12px;
            align-items: center; width: max-content; max-width: 100%; margin: 0 auto;
        }
        .qtn-app .qsx-dsp-form .qsx-lbl { text-align: right; }
        .qtn-app .qsx-dsp-form .qsx-span3 { grid-column: span 3; }

        /* Fields fill their cells, so the right edges line up with Customer / Despatch Thru */
        .qtn-app .qsx-dsp-card input[id$="txtCustomer"],
        .qtn-app .qsx-dsp-card input[id$="txtDespatchThru"],
        .qtn-app .qsx-dsp-card input[id$="txtDespatchRefNo"],
        .qtn-app .qsx-dsp-card input[id$="txtDate"] { width: 100% !important; max-width: none !important; }
        .qtn-app .qsx-dsp-card input[id$="txtsearch"] { width: 140px !important; }
        .qtn-app .qsx-dsp-card input.txtbox, .qtn-app .qsx-dsp-card input.txtbox_disable {
            height: 26px; box-sizing: border-box; font-family: var(--qs-font); font-size: var(--qs-fs-sm);
            border: 1.5px solid var(--qs-border); border-radius: var(--qs-r-sm); padding: 0 8px;
        }
        .qtn-app .qsx-dsp-card input.txtbox_disable,
        .qtn-app .qsx-dsp-card input[disabled] { background: #f1f5f9 !important; color: var(--qs-text); font-weight: 600; }

        /* Despatch Date + calendar button on one line */
        .qtn-app .qsx-dsp-card .qsx-date { display: flex; align-items: center; gap: 6px; }
        .qtn-app .qsx-dsp-card .qsx-date input[id$="txtDespatchDate"] { flex: 1 1 auto; width: auto !important; min-width: 0; }
        .qtn-app .qsx-dsp-card .qsx-date div[id$="divDespatchdt"] { position: static !important; }
        .qtn-app .qsx-dsp-card button#btnDespatchreqdt {
            width: 34px; height: 26px; padding: 0; border-radius: var(--qs-r-sm); cursor: pointer;
            background: #24598c !important; color: #fff !important; border: 1px solid #1d4e7e !important; font-weight: 700;
        }
        .qtn-app .qsx-dsp-card button#btnDespatchreqdt:hover { background: #1d4e7e !important; }
    </style>

    <asp:ScriptManager ID="ScriptManager1" EnablePartialRendering="true" runat="server">
        <Services>
            <asp:ServiceReference Path="../WebService/DespatchAdvice.asmx" />
            <asp:ServiceReference Path="../WebService/SearchList.asmx" />
        </Services>
    </asp:ScriptManager>

    <asp:HiddenField ID="hidCurrentDt" runat="server"></asp:HiddenField>
    <asp:HiddenField ID="hidempid" runat="server"></asp:HiddenField>
    <input id="hidSaleID" type="hidden" runat="server" />
    <div id="qsxFitRoot">
    <div class="qsx-page qtn-app">
        <div class="qsx-header">
            <div class="qsx-header__left">
                <div class="qsx-header__icon">&#128666;</div>
                <div>
                    <div class="qs-title">Despatch Advice</div>
                    <div class="qs-subtitle">Web Sales</div>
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

        <div class="qs-card qs-gap qsx-dsp-card">
            <div class="qs-section-hd"><div class="qs-section-hd__dot"></div>Despatch Details</div>
            <div class="qs-card__body">
                <div class="qsx-dsp-form">
                    <div class="qsx-lbl"><span class="qs-label">Invoice No</span></div>
                    <div>
                        <usrctrl:SearchList ID="usrctrlInvoiceNo" TabIndex="1" runat="server" UsrCtrlWidth="140" UsrCtrlListWidth="145" MaxLength="50" ListHeight="170" DelayTime="250" ItemSelectedJsFn="fninvoicenoselected();" WebServiceName="DespatchAdvice" WebFunctionName="fnInvoiceNo"></usrctrl:SearchList>
                    </div>
                    <div class="qsx-lbl"><span class="qs-label">Invoice Date</span></div>
                    <div>
                        <asp:UpdatePanel ID="UpdatePaneldate" runat="server" UpdateMode="Conditional">
                            <ContentTemplate>
                                <asp:TextBox ID="txtDate" TabIndex="2" runat="server" CssClass="txtbox_disable" MaxLength="50" Enabled="false"></asp:TextBox>
                                <div style="position: absolute" id="divdt" runat="server"></div>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </div>

                    <div class="qsx-lbl"><span class="qs-label">Customer</span></div>
                    <div class="qsx-span3">
                        <asp:TextBox ID="txtCustomer" runat="server" CssClass="txtbox" TabIndex="4" Enabled="false" Width="309"></asp:TextBox>
                    </div>

                    <div class="qsx-lbl"><span class="qs-label">Despatch Ref No</span></div>
                    <div>
                        <asp:TextBox ID="txtDespatchRefNo" runat="server" CssClass="txtbox" Width="100" TabIndex="5"></asp:TextBox>
                    </div>
                    <div class="qsx-lbl"><span class="qs-label">Despatch Date</span></div>
                    <div>
                        <asp:UpdatePanel ID="UpdatePanelDespatchDate" runat="server" UpdateMode="Conditional">
                            <ContentTemplate>
                                <div class="qsx-date">
                                    <asp:TextBox ID="txtDespatchDate" TabIndex="6" runat="server" CssClass="txtbox_disable" MaxLength="50" Enabled="false"></asp:TextBox>
                                    <div style="position: absolute" id="divDespatchdt" runat="server">
                                        <button id="btnDespatchreqdt" class="btn" tabindex="7" type="reset" causesvalidation="false">...</button>
                                    </div>
                                </div>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </div>

                    <div class="qsx-lbl"><span class="qs-label">Despatch Thru</span></div>
                    <div class="qsx-span3">
                        <asp:TextBox ID="txtDespatchThru" runat="server" CssClass="txtbox" TabIndex="8" Width="309"></asp:TextBox>
                    </div>
                </div>
            </div>
        </div>
    </div></div><%-- /qsx-page /qsxFitRoot --%>
    <usrctrl:Color ID="GridColor" runat="server"></usrctrl:Color>
    <br />
</asp:Content>
