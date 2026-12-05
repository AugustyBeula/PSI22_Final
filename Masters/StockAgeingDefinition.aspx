<%@ Page Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false"
    CodeFile="StockAgeingDefinition.aspx.vb" Inherits="Masters_StockAgeingDefinition" Title="Ageing Definition - Stock" %>

<%@ Register TagPrefix="usrctrl" TagName="AMDVC" Src="~/Usr_Ctrl/usrctrl_GENAMDVC_RightsVer2.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="Color" Src="~/Usr_Ctrl/FocusColoring.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="SearchList" Src="~/Usr_Ctrl/UsrCtrl_SearchListVer2.ascx" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <script language='JavaScript' src="../js/StockAgeingDefinition.js?v=1" type='text/javascript'></script>

    <script language='javascript' type='text/javascript' src='../js/UsrCtrl.js'></script>

    <!-- Redesign: same look as Masters/AgeingDefinition.aspx (Ageing Definition - FA).
         Original markup: StockAgeingDefinition.aspx.bak_predesign. All control IDs unchanged. -->
    <link rel="stylesheet" href="../css/quotation-page.css?v=1" />
    <style type="text/css">
        .qtn-app .qsx-dept-card { max-width: 720px; margin-left: auto; margin-right: auto; }
        .qtn-app .qsx-dept-card .qs-card__body { --qs-col-label: 130px; padding: 14px 22px 18px; }
        .qtn-app .qsx-dept-card .qs-form-row { min-height: 42px; align-items: center; }
        .qtn-app .qsx-dept-card .qs-form-row__label { justify-content: flex-end; text-align: right; }
        .qtn-app .qsx-dept-card .qs-label { white-space: nowrap; }

        /* txtbox_name is not in the theme's input list; style it the same */
        .qtn-app input.txtbox_name {
            font-family: var(--qs-font); font-size: var(--qs-fs-sm); color: var(--qs-text);
            background: var(--qs-surface-raised); border: 1.5px solid var(--qs-border); border-radius: var(--qs-r-sm);
            box-shadow: var(--qs-shadow-inset); outline: none; padding: 0 8px; height: 26px; box-sizing: border-box;
            width: 330px !important; max-width: 330px; flex: 0 0 auto; transition: var(--qs-transition);
        }
        .qtn-app input.txtbox_name:focus { border-color: var(--qs-accent); box-shadow: var(--qs-focus-ring), var(--qs-shadow-inset); }
        .qtn-app input.txtbox_name[disabled] { background: #f1f5f9; font-weight: 700; }
        .qtn-app input.txtbox_name[id$="txtdefaultstart"] { width: 120px !important; max-width: 120px; text-align: right; }

        /* Tighter label gap; rows share one width and sit centred in the card */
        .qtn-app .qsx-dept-card .qs-card__body .qs-form-row {
            grid-template-columns: 100px 430px; column-gap: 14px;
            width: max-content; max-width: 100%; margin-left: auto; margin-right: auto;
        }
        .qtn-app .qsx-dept-card .qs-card__body .qs-form-row__label { padding-right: 0; }

        /* Ageing periods grid: centred, steel-blue header, rounded */
        .qtn-app .qsx-age-grid { display: flex; justify-content: center; margin: 14px 0 4px; padding-top: 14px; border-top: 1px solid var(--qs-border-soft); }
        .qtn-app .qsx-age-grid table[id$="gvwAgentCommission"] {
            border: 1px solid #d6e2ee !important; border-collapse: separate; border-spacing: 0;
            border-radius: 10px; overflow: hidden; font-family: var(--qs-font); font-size: 12px;
        }
        .qtn-app .qsx-age-grid .grd_head th, .qtn-app .qsx-age-grid .grd_head td, .qtn-app .qsx-age-grid tr.grd_head {
            background: #24598c !important; background-image: none !important; color: #fff !important;
            border: 0 !important; border-right: 1px solid #3a6d9e !important;
            font-family: var(--qs-font); font-size: 12px; font-weight: 600; padding: 7px 8px; height: auto;
        }
        .qtn-app .qsx-age-grid .grd_content > td,
        .qtn-app .qsx-age-grid .grd_altcolrs > td {
            border: 0 !important; border-top: 1px solid #e3ebf3 !important; padding: 5px 8px;
            font-family: var(--qs-font); font-size: 12px; color: var(--qs-text);
        }
        /* Grid borderline: outer frame + cell lines */
        .qtn-app .qsx-age-grid table[id$="gvwAgentCommission"] { border: 1px solid #9fb7d0 !important; border-collapse: separate !important; }
        .qtn-app .qsx-age-grid .grd_content > td,
        .qtn-app .qsx-age-grid .grd_altcolrs > td {
            border-top: 1px solid #c9d8e8 !important; border-right: 1px solid #c9d8e8 !important;
        }
        .qtn-app .qsx-age-grid tr > td:last-child,
        .qtn-app .qsx-age-grid tr.grd_head > th:last-child { border-right: 0 !important; }
        .qtn-app .qsx-age-grid .grd_content > td { background: #fff !important; }
        .qtn-app .qsx-age-grid .grd_altcolrs > td { background: #e8f1fb !important; }
        .qtn-app .qsx-age-grid input.txtbox {
            height: 26px; box-sizing: border-box; border: 1.5px solid var(--qs-border); border-radius: 6px;
            background: #fff; font-family: var(--qs-font); font-size: 12px; padding: 0 6px;
        }
        .qtn-app .qsx-age-grid input.txtbox:focus { border-color: var(--qs-accent); box-shadow: var(--qs-focus-ring); outline: none; }
        .qtn-app .qsx-age-grid input.txtbox[disabled] { background: #f1f5f9; color: var(--qs-text-3); }
        .qtn-app .qsx-age-grid td a { color: #b42318; font-weight: 600; text-decoration: none; }
        .qtn-app .qsx-age-grid td a:hover { text-decoration: underline; }
    </style>

    <asp:ScriptManager ID="ScriptManager1" runat="server">
        <Services>
            <asp:ServiceReference Path="~/WebService/StockAgeingDefinition.asmx"></asp:ServiceReference>
        </Services>
    </asp:ScriptManager>
    <br />
    <asp:UpdatePanel ID="UpdatePanel1" runat="server" UpdateMode="Conditional" ChildrenAsTriggers="false">
        <ContentTemplate>
            <input id="hidid" type="hidden" runat="server" />
            <asp:HiddenField ID="hid_TypeID" runat="server"></asp:HiddenField>
            <asp:HiddenField ID="hid_TypeVal" runat="server"></asp:HiddenField>
            <asp:HiddenField ID="hid_SessClear" runat="server"></asp:HiddenField>
            <asp:HiddenField ID="hidPostbackSave" runat="server"></asp:HiddenField>
            <asp:HiddenField ID="hid_Setfocus" runat="server"></asp:HiddenField>
            <div id="qsxFitRoot">
            <div class="qsx-page qtn-app">
                <div class="qsx-header">
                    <div class="qsx-header__left">
                        <div class="qsx-header__icon">&#9203;</div>
                        <div>
                            <div class="qs-title">Ageing Definition - Stock</div>
                            <div class="qs-subtitle">Masters</div>
                        </div>
                    </div>
                    <div class="qsx-header__right">
                        <div class="qsx-header__actions">
                            <asp:UpdatePanel ID="uplAMDVC" runat="server" UpdateMode="Conditional">
                                <ContentTemplate>
                                    <usrctrl:AMDVC ID="AMDVC" runat="server"></usrctrl:AMDVC>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </div>
                    </div>
                </div>

                <div class="qs-card qs-gap qsx-headcard qsx-dept-card">
                    <div class="qs-section-hd"><div class="qs-section-hd__dot"></div>Ageing Details</div>
                    <div class="qs-card__body">
                        <div class="qs-form-row">
                            <div class="qs-form-row__label"><span class="qs-label">Name</span></div>
                            <div class="qs-form-row__ctrl">
                                <asp:TextBox ID="txtName" TabIndex="1" runat="server" Width="300" MaxLength="50"
                                    CssClass="txtbox_name"></asp:TextBox>
                            </div>
                        </div>
                        <div class="qs-form-row">
                            <div class="qs-form-row__label"><span class="qs-label">Default Start</span></div>
                            <div class="qs-form-row__ctrl">
                                <asp:TextBox ID="txtdefaultstart" TabIndex="2" runat="server" Enabled="false" Width="100"
                                    onkeypress="return PrecessKeyDecimal(this,event)" onblur="return fnGridvalidate(this);"
                                    MaxLength="50" CssClass="txtbox_name">0</asp:TextBox>
                            </div>
                        </div>

                        <div class="qsx-age-grid">
                            <asp:UpdatePanel ID="uplGrid" runat="server" UpdateMode="Conditional">
                                <ContentTemplate>
                                    <asp:Panel ID="pnlHeaderPricelist" runat="server" HorizontalAlign="center" CssClass="ScrollGrid_header"
                                        >
                                      <%--  ScrollBars="auto" BorderStyle="none" Width="500px" Height="200px"--%>
                                        <asp:GridView ID="gvwAgentCommission" runat="server" AutoGenerateColumns="False"
                                            ShowHeader="true" AllowSorting="True" Width="500px">
                                            <RowStyle CssClass="grd_content"></RowStyle>
                                            <HeaderStyle CssClass="grd_head"></HeaderStyle>
                                            <AlternatingRowStyle CssClass="grd_altcolrs"></AlternatingRowStyle>
                                            <Columns>
                                                <asp:BoundField DataField="RowID" HeaderStyle-CssClass="hiddencol">
                                                    <ItemStyle CssClass="hiddencol" />
                                                </asp:BoundField>
                                                <asp:BoundField DataField="StartPeriod" HeaderText="Start Period" HeaderStyle-Width="100">
                                                    <ItemStyle CssClass="pad_width" Width="100" HorizontalAlign="center"></ItemStyle>
                                                </asp:BoundField>
                                                <asp:TemplateField HeaderText="End Period" HeaderStyle-Width="100">
                                                    <ItemStyle CssClass="pad_width" Width="100" HorizontalAlign="center"></ItemStyle>
                                                    <ItemTemplate>
                                                        <asp:TextBox ID="txtEndPeriod" runat="server" Style="text-align: right" CssClass="txtbox"
                                                            Width="90" onkeypress="return PrecessKeyNumeric(this,event)" onblur="return fnGridvalidate(this);"
                                                            MaxLength="4" TabIndex="3" onChange="fnSetFocus()" AutoPostBack="false"></asp:TextBox>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Description" HeaderStyle-Width="200">
                                                    <ItemStyle CssClass="pad_width" Width="200" HorizontalAlign="center"></ItemStyle>
                                                    <ItemTemplate>
                                                        <asp:TextBox ID="txtDesc" Enabled="false" runat="server" Style="text-align: left"
                                                            CssClass="txtbox" Width="190" MaxLength="50" TabIndex="6"></asp:TextBox>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:CommandField DeleteText="Delete" ShowDeleteButton="True" HeaderStyle-Width="80">
                                                </asp:CommandField>
                                            </Columns>
                                        </asp:GridView>
                                    </asp:Panel>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </div>
                    </div>
                </div>
            </div></div><%-- /qsx-page /qsxFitRoot --%>
        </ContentTemplate>
    </asp:UpdatePanel>
    <usrctrl:Color ID="GridColor" runat="server"></usrctrl:Color>
    <br />
</asp:Content>
