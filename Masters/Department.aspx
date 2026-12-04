<%@ Page Language="VB" MasterPageFile="~/General/MasterPage.master" AutoEventWireup="false" CodeFile="Department.aspx.vb" Inherits="Masters_Department" Title="Department" %>

<%@ Register TagPrefix="usrctrl" TagName="AMDVC" Src="~/Usr_Ctrl/usrctrl_GENAMDVC_RightsVer1.1.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="Color" Src="~/Usr_Ctrl/FocusColoring.ascx" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script language='JavaScript' src='../js/Department.js?ver=1' type='text/javascript'></script>
    <script language='javascript' src="../js/UsrCtrl.js"></script>

    <!-- Redesign: same look as the other redesigned masters (qsx header + card).
         Original markup: Department.aspx.bak_predesign. All control IDs unchanged. -->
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
    </style>

    <br />
    <asp:ScriptManager ID="ScriptManager1" runat="server">
        <Services>
            <asp:ServiceReference Path="~/webservice/DepartmentService.asmx" />
        </Services>
    </asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <input id="hidid" type="hidden" runat="server" />
            <div id="qsxFitRoot">
            <div class="qsx-page qtn-app">
                <div class="qsx-header">
                    <div class="qsx-header__left">
                        <div class="qsx-header__icon">&#127970;</div>
                        <div>
                            <div class="qs-title">Department</div>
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
                    <div class="qs-section-hd"><div class="qs-section-hd__dot"></div>Department Details</div>
                    <div class="qs-card__body">
                        <div class="qs-form-row">
                            <div class="qs-form-row__label"><span class="qs-label">Name</span></div>
                            <div class="qs-form-row__ctrl">
                                <asp:TextBox ID="txtName" runat="server" CssClass="txtbox_name" MaxLength="50" TabIndex="1" Width="300"></asp:TextBox>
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
