<%@ Page Language="VB" MasterPageFile="~/General/MasterPage.master" AutoEventWireup="false" CodeFile="Item_Property_DDLE.aspx.vb" Inherits="Masters_Item_Property_DDLE" Title="Item Property Dropdown List Editor" %>

<%@ Register Src="../Usr_Ctrl/usrctrl_GENAMDVC_RightsVer2.ascx" TagName="usrctrl_GENAMDVC_RightsVer2" TagPrefix="uc2" %>
<%@ Register Src="../Usr_Ctrl/ItemPropertyDDLS.ascx" TagName="ItemPropertyDDLS" TagPrefix="uc1" %>
<%@ Register TagPrefix="usrctrl" TagName="Color" Src="~/Usr_Ctrl/FocusColoring.ascx" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <%--<script language='javascript' type='text/javascript' src= ></script>--%>
    <script language='javascript' type='text/javascript' src="../js/ideavalidation.js"></script>
    <script language='javascript' type='text/javascript' src="../js/GRID_ItemPropertyDDLS.js"></script>
    <script language='javascript' type='text/javascript' src='../js/UsrCtrl.js'></script>
    <script language='javascript' type='text/javascript' src='../js/ItemPropertyDDLS.js?v=1'></script>

    <!-- Redesign: same look as Masters/Machine_Modal.aspx (qsx header + card).
         Original markup: Item_Property_DDLE.aspx.bak_predesign. All control IDs unchanged. -->
    <link rel="stylesheet" href="../css/quotation-page.css?v=1" />
    <style type="text/css">
        .qtn-app .qsx-dept-card { max-width: 720px; margin-left: auto; margin-right: auto; }
        .qtn-app .qsx-dept-card .qs-card__body { --qs-col-label: 130px; padding: 14px 22px 18px; }
        .qtn-app .qsx-dept-card .qs-form-row { min-height: 42px; align-items: center; }
        .qtn-app .qsx-dept-card .qs-form-row__label { justify-content: flex-end; text-align: right; }
        .qtn-app .qsx-dept-card .qs-label { white-space: nowrap; }

        /* Property Group / Property Name dropdowns */
        .qtn-app .qsx-dept-card .qsx-sel-wrap select { width: 240px !important; height: 26px; }

        /* Tighter label gap; rows share one width and sit centred in the card */
        .qtn-app .qsx-dept-card .qs-card__body .qs-form-row {
            grid-template-columns: 100px 430px; column-gap: 14px;
            width: max-content; max-width: 100%; margin-left: auto; margin-right: auto;
        }
        .qtn-app .qsx-dept-card .qs-card__body .qs-form-row__label { padding-right: 0; }

        /* Item Property Values grid: centred, steel-blue header like the other grids */
        .qtn-app .qsx-ddle-grid { display: flex; justify-content: center; margin: 16px 0 4px; padding-top: 14px; border-top: 1px solid var(--qs-border-soft); }
        .qtn-app .qsx-dept-card .lbl_gridHeading { font-family: var(--qs-font); font-size: 12px; font-weight: 700; letter-spacing: .04em; color: #24598c; text-transform: uppercase; }
        .qtn-app .qsx-dept-card .grd_head, .qtn-app .qsx-dept-card .grd_head td, .qtn-app .qsx-dept-card .grd_head th {
            background: #24598c !important; background-image: none !important; color: #fff !important; border-color: #3a6d9e !important;
            font-family: var(--qs-font); font-size: 12px; font-weight: 600;
        }
        .qtn-app .qsx-dept-card .grd_content > td { background: #fff; font-family: var(--qs-font); font-size: 12px; }
        .qtn-app .qsx-dept-card .grd_altcolrs > td { background: #e8f1fb; font-family: var(--qs-font); font-size: 12px; }
    </style>

    <asp:ScriptManager ID="ScriptManager1" runat="server">
        <Services>
            <asp:ServiceReference Path="~/webservice/ItemPropertyDDLSService.asmx"></asp:ServiceReference>
        </Services>
    </asp:ScriptManager>
    <asp:UpdatePanel ID="pnlItemProperty" runat="server" ChildrenAsTriggers="False" RenderMode="Inline" UpdateMode="Conditional">
        <ContentTemplate>
            <br />
            <asp:HiddenField ID="hidreset" runat="server" OnValueChanged="hidreset_ValueChanged"></asp:HiddenField>
            <asp:HiddenField ID="hidselect" runat="server" OnValueChanged="hidselect_ValueChanged"></asp:HiddenField>
            <asp:HiddenField ID="hidpg" runat="server" OnValueChanged="hidselect_ValueChanged"></asp:HiddenField>
            <asp:HiddenField ID="hidpid" runat="server" OnValueChanged="hidselect_ValueChanged"></asp:HiddenField>
            <asp:HiddenField ID="hidselectprop" runat="server" OnValueChanged="hidselectprop_ValueChanged"></asp:HiddenField>
            <asp:HiddenField ID="hidGID" runat="Server"></asp:HiddenField>
            <div id="qsxFitRoot">
            <div class="qsx-page qtn-app">
                <div class="qsx-header">
                    <div class="qsx-header__left">
                        <div class="qsx-header__icon">&#9776;</div>
                        <div>
                            <div class="qs-title">Item Property Dropdown List Editor</div>
                            <div class="qs-subtitle">Masters</div>
                        </div>
                    </div>
                    <div class="qsx-header__right">
                        <div class="qsx-header__actions">
                            <uc2:usrctrl_GENAMDVC_RightsVer2 ID="AMDVC" runat="server" EnableTheming="true" EnableViewState="true" Visible="true"></uc2:usrctrl_GENAMDVC_RightsVer2>
                        </div>
                    </div>
                </div>

                <div class="qs-card qs-gap qsx-headcard qsx-dept-card">
                    <div class="qs-section-hd"><div class="qs-section-hd__dot"></div>Dropdown List Details</div>
                    <div class="qs-card__body">
                        <div class="qs-form-row">
                            <div class="qs-form-row__label"><span class="qs-label">Property Group</span></div>
                            <div class="qs-form-row__ctrl">
                                <div class="qsx-sel-wrap">
                                    <asp:UpdatePanel ID="pnlPropertyGroup" runat="server" UpdateMode="Conditional" RenderMode="Inline" ChildrenAsTriggers="False">
                                        <ContentTemplate>
                                            <asp:DropDownList ID="cboPropertyGroup" runat="server" Width="200" CssClass="txtbox" TabIndex="1"></asp:DropDownList>
                                        </ContentTemplate>
                                    </asp:UpdatePanel>
                                </div>
                            </div>
                        </div>
                        <div class="qs-form-row">
                            <div class="qs-form-row__label"><span class="qs-label">Property Name</span></div>
                            <div class="qs-form-row__ctrl">
                                <div class="qsx-sel-wrap">
                                    <asp:UpdatePanel ID="pnlPropertyName" runat="server" UpdateMode="Conditional" RenderMode="Inline" ChildrenAsTriggers="False">
                                        <ContentTemplate>
                                            <asp:DropDownList ID="cboPropertyName" runat="server" Width="200" CssClass="txtbox" TabIndex="2"></asp:DropDownList>
                                        </ContentTemplate>
                                    </asp:UpdatePanel>
                                </div>
                            </div>
                        </div>
                        <div class="qsx-ddle-grid">
                            <uc1:ItemPropertyDDLS ID="FIRSTLEVEL" runat="server"></uc1:ItemPropertyDDLS>
                        </div>
                    </div>
                </div>
            </div></div><%-- /qsx-page /qsxFitRoot --%>
            <usrctrl:Color ID="GridColor" runat="server"></usrctrl:Color>
        </ContentTemplate>
    </asp:UpdatePanel>
    <br />
</asp:Content>
