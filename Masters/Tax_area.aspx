<%@ Page Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false" CodeFile="Tax_area.aspx.vb" Inherits="Masters_Tax_area" Title="Tax Area" %>

<%@ Register TagPrefix="usrctrl" TagName="Color" Src="~/Usr_Ctrl/FocusColoring.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="AMDVC" Src="~/Usr_Ctrl/usrctrl_GENAMDVC_RightsVer2.ascx" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script language='javascript' type='text/javascript' src='../js/TaxArea.js?v=1.3'></script>
    <script language='javascript' src="../js/UsrCtrl.js"></script>
    <script language='javascript' src="../js/ideavalidation.js"></script>

    <!-- Redesign: same look as Masters/Department.aspx (qsx header + card).
         Original markup: Tax_area.aspx.bak_predesign. All control IDs unchanged. -->
    <link rel="stylesheet" href="../css/quotation-page.css?v=1" />
    <style type="text/css">
        .qtn-app .qsx-dept-card { max-width: 720px; margin-left: auto; margin-right: auto; }
        .qtn-app .qsx-dept-card .qs-card__body { --qs-col-label: 130px; padding: 14px 22px 18px; }
        .qtn-app .qsx-dept-card .qs-form-row { min-height: 42px; align-items: center; }
        .qtn-app .qsx-dept-card .qs-form-row__label { justify-content: flex-end; text-align: right; }

        /* txtbox_name is not in the theme's input list; style it the same */
        .qtn-app input.txtbox_name {
            font-family: var(--qs-font); font-size: var(--qs-fs-sm); color: var(--qs-text);
            background: var(--qs-surface-raised); border: 1.5px solid var(--qs-border); border-radius: var(--qs-r-sm);
            box-shadow: var(--qs-shadow-inset); outline: none; padding: 0 8px; height: 26px; box-sizing: border-box;
            width: 100% !important; max-width: 420px; transition: var(--qs-transition);
        }
        .qtn-app input.txtbox_name:focus { border-color: var(--qs-accent); box-shadow: var(--qs-focus-ring), var(--qs-shadow-inset); }
        .qtn-app input.txtbox_name[disabled] { background: #f1f5f9; font-weight: 700; }

        /* Branches list under the name, steel-blue header like the other grids */
        .qtn-app .qsx-dept-card table[id$="gvwBranches"] {
            width: 100% !important; max-width: 420px; border-collapse: collapse; margin-top: 6px;
            border: 1px solid #d6e2ee; border-radius: 8px; overflow: hidden; font-family: var(--qs-font); font-size: 12px;
        }
        .qtn-app .qsx-dept-card table[id$="gvwBranches"] .grd_head th,
        .qtn-app .qsx-dept-card table[id$="gvwBranches"] .grd_head td {
            background: #24598c !important; background-image: none !important; color: #fff !important;
            font-weight: 600; padding: 7px 10px; border-color: #3a6d9e !important; text-align: left;
        }
        .qtn-app .qsx-dept-card table[id$="gvwBranches"] td { padding: 5px 10px; border-color: #e3ebf3 !important; }
        .qtn-app .qsx-dept-card table[id$="gvwBranches"] .grd_content > td { background: #fff; }
        .qtn-app .qsx-dept-card table[id$="gvwBranches"] .grd_altcolrs > td { background: #e8f1fb; }
        .qtn-app .qsx-dept-card table[id$="gvwBranches"] td:first-child,
        .qtn-app .qsx-dept-card table[id$="gvwBranches"] th:first-child { width: 56px; text-align: center; }
        .qtn-app .qsx-dept-card table[id$="gvwBranches"] td:first-child { font-weight: 700; color: #24598c; }
    </style>

    <br />
    <asp:ScriptManager ID="ScriptManager1" EnablePartialRendering="true" runat="server">
        <Services>
            <asp:ServiceReference Path="~/webservice/TaxArea.asmx"></asp:ServiceReference>
        </Services>
    </asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <asp:HiddenField ID="hid_TaxAreaID" runat="Server"></asp:HiddenField>
            <asp:HiddenField ID="hid_SessPostBack" runat="Server"></asp:HiddenField>
            <asp:HiddenField ID="hid_TaxAreaName" runat="Server"></asp:HiddenField>
            <div id="qsxFitRoot">
            <div class="qsx-page qtn-app">
                <div class="qsx-header">
                    <div class="qsx-header__left">
                        <div class="qsx-header__icon">&#127991;</div>
                        <div>
                            <div class="qs-title">Tax Area</div>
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
                    <div class="qs-section-hd"><div class="qs-section-hd__dot"></div>Tax Area Details</div>
                    <div class="qs-card__body">
                        <div class="qs-form-row">
                            <div class="qs-form-row__label"><span class="qs-label">Tax Area</span></div>
                            <div class="qs-form-row__ctrl">
                                <asp:UpdatePanel ID="pnlTaxAreaName" runat="server" UpdateMode="Conditional">
                                    <ContentTemplate>
                                        <asp:TextBox ID="txtName" runat="server" CssClass="txtbox_name" MaxLength="50" TabIndex="1" Width="300"></asp:TextBox>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </div>
                        </div>
                        <div class="qs-form-row">
                            <div class="qs-form-row__label"></div>
                            <div class="qs-form-row__ctrl">
                                <asp:UpdatePanel ID="pnlgvwBranch" runat="server" UpdateMode="Conditional">
                                    <ContentTemplate>
                                        <asp:GridView ID="gvwBranches" runat="server" AutoGenerateColumns="False" Width="310px">
                                            <RowStyle CssClass="grd_content"></RowStyle>
                                            <HeaderStyle CssClass="grd_head"></HeaderStyle>
                                            <AlternatingRowStyle CssClass="grd_altcolrs"></AlternatingRowStyle>
                                            <Columns>
                                                <asp:BoundField DataField="BranchID" HeaderText="BranchID" Visible="false"></asp:BoundField>
                                                <asp:BoundField DataField="SNO" HeaderText="SNo."></asp:BoundField>
                                                <asp:BoundField DataField="Name" HeaderText="Branch Name">
                                                    <ItemStyle CssClass="pad_grid_tax"></ItemStyle>
                                                </asp:BoundField>
                                            </Columns>
                                        </asp:GridView>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </div>
                        </div>
                    </div>
                </div>
            </div></div><%-- /qsx-page /qsxFitRoot --%>
            <usrctrl:Color ID="GridColor" runat="server"></usrctrl:Color>
        </ContentTemplate>
    </asp:UpdatePanel>
    <br />
</asp:Content>
