<%@ Page Language="VB" MasterPageFile="~/General/MasterPage.master" AutoEventWireup="false" CodeFile="Complaint.aspx.vb" Inherits="Masters_Complaint" Title="Complaint" %>

<%@ Register Src="~/Usr_Ctrl/usrctrl_GENAMDVC_RightsVer1.1.ascx" TagName="usrctrl_GENAMDVC" TagPrefix="uc1" %>
<%@ Register TagPrefix="usrctrl" TagName="Color" Src="~/Usr_Ctrl/FocusColoring.ascx" %>
<%@ Register Assembly="System.Web.Extensions, Version=1.0.61025.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35" Namespace="System.Web.UI" TagPrefix="asp" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <!-- Redesign: same look as Masters/Machine_Modal.aspx (qsx header + card).
         Original markup: Complaint.aspx.bak_predesign. All control IDs unchanged. -->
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

        /* Priority Level dropdown */
        .qtn-app .qsx-dept-card .qsx-sel-wrap select[id$="cboPriorityLevel"] { width: 140px !important; height: 26px; }

        /* Description box: same look, same width as Name */
        .qtn-app .qsx-dept-card textarea[id$="txt_description"] {
            font-family: var(--qs-font); font-size: var(--qs-fs-sm); color: var(--qs-text);
            background: var(--qs-surface-raised); border: 1.5px solid var(--qs-border); border-radius: var(--qs-r-sm);
            box-shadow: var(--qs-shadow-inset); outline: none; padding: 5px 8px; box-sizing: border-box;
            min-height: 56px; resize: both; transition: border-color .15s, box-shadow .15s;
        }
        .qtn-app .qsx-dept-card textarea[id$="txt_description"]:focus { border-color: var(--qs-accent); box-shadow: var(--qs-focus-ring), var(--qs-shadow-inset); }
        .qtn-app .qsx-dept-card .qsx-dept-namerow input.txtbox_name { flex: 0 0 auto; width: 330px !important; max-width: 330px; }
        /* Starts at Name's width; the corner grip can drag it wider (to the row's edge) and taller */
        .qtn-app .qsx-dept-card textarea[id$="txt_description"] { min-width: 330px; max-width: 430px; }
        .qtn-app .qsx-dept-card .qs-form-row--top .qs-form-row__label { padding-top: 6px; }

        /* Tighter label gap; rows share one width and sit centred in the card */
        .qtn-app .qsx-dept-card .qs-card__body .qs-form-row {
            grid-template-columns: 100px 430px; column-gap: 14px;
            width: max-content; max-width: 100%; margin-left: auto; margin-right: auto;
        }
        .qtn-app .qsx-dept-card .qs-card__body .qs-form-row__label { padding-right: 0; }

        /* Status message under the fields (hidden when empty) */
        .qtn-app .qsx-dept-card .qsx-cmp-msg { text-align: center; margin-top: 8px; font-family: var(--qs-font); font-size: var(--qs-fs-sm); font-weight: 600; color: #b91c1c; }
        .qtn-app .qsx-dept-card .qsx-cmp-msg:has(> span:empty) { display: none; }
    </style>

    <asp:ScriptManager ID="ScriptManager1" runat="server">
        <Services>
            <asp:ServiceReference Path="~/webservice/ComplaintService.asmx"></asp:ServiceReference>
        </Services>
        <Scripts>
            <asp:ScriptReference Path="~/js/ideavalidation.js" />
            <asp:ScriptReference Path="~/js/Complaint.js?v=1.3" />
            <asp:ScriptReference Path="~/js/UsrCtrl.js" />
        </Scripts>
    </asp:ScriptManager>
    <br />
    <asp:UpdatePanel ID="UpdPnlComplaint" runat="server" UpdateMode="Conditional">
        <ContentTemplate>
            <input id="h_txt_id" type="hidden" name="h_txt_Id" runat="server" />
            <div id="qsxFitRoot">
            <div class="qsx-page qtn-app">
                <div class="qsx-header">
                    <div class="qsx-header__left">
                        <div class="qsx-header__icon">&#9888;</div>
                        <div>
                            <div class="qs-title">Complaint</div>
                            <div class="qs-subtitle">Masters</div>
                        </div>
                    </div>
                    <div class="qsx-header__right">
                        <div class="qsx-header__actions">
                            <uc1:usrctrl_GENAMDVC ID="AMDVC" runat="server"></uc1:usrctrl_GENAMDVC>
                        </div>
                    </div>
                </div>

                <div class="qs-card qs-gap qsx-headcard qsx-dept-card">
                    <div class="qs-section-hd"><div class="qs-section-hd__dot"></div>Complaint Details</div>
                    <div class="qs-card__body">
                        <div class="qs-form-row">
                            <div class="qs-form-row__label"><span class="qs-label">Name</span></div>
                            <div class="qs-form-row__ctrl">
                                <div class="qsx-dept-namerow">
                                    <asp:TextBox ID="txtName" runat="server" MaxLength="50" CssClass="txtbox_name" Width="300" TabIndex="1"></asp:TextBox>
                                    <div id="divActive">
                                        <asp:CheckBox ID="chkActive" runat="server" CssClass="lblchkbox" Text="Active?" Visible="false" TabIndex="2"></asp:CheckBox></div>
                                </div>
                            </div>
                        </div>
                        <div class="qs-form-row qs-form-row--top">
                            <div class="qs-form-row__label"><span class="qs-label">Description</span></div>
                            <div class="qs-form-row__ctrl">
                                <div class="qsx-desc-wrap"><asp:TextBox ID="txt_description" CssClass="txtbox" runat="server" TextMode="MultiLine" Width="300" Height="40" TabIndex="3"></asp:TextBox></div>
                            </div>
                        </div>
                        <div class="qs-form-row">
                            <div class="qs-form-row__label"><span class="qs-label">Priority Level</span></div>
                            <div class="qs-form-row__ctrl">
                                <div class="qsx-sel-wrap">
                                    <asp:DropDownList ID="cboPriorityLevel" runat="server" CssClass="txtbox" Width="85" TabIndex="4">
                                        <asp:ListItem Value="-1">Select</asp:ListItem>
                                        <asp:ListItem Value="10">High-10</asp:ListItem>
                                        <asp:ListItem Value="5">Medium-5</asp:ListItem>
                                        <asp:ListItem Value="1">Low-1</asp:ListItem>
                                    </asp:DropDownList>
                                </div>
                            </div>
                        </div>
                        <div class="qsx-cmp-msg"><asp:Label ID="lbl_Msg" runat="server" Text=""></asp:Label></div>
                    </div>
                </div>
            </div></div><%-- /qsx-page /qsxFitRoot --%>
        </ContentTemplate>
    </asp:UpdatePanel>
    <br />
    <usrctrl:Color ID="GridColor" runat="server"></usrctrl:Color>
</asp:Content>
