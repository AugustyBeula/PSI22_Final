<%@ Page Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false"
    CodeFile="AM_PropertyReGrouping.aspx.vb" Inherits="Admin_AM_PropertyReGrouping"
    Title="Property Re-Grouping" %>

<%@ Register TagPrefix="usrctrl" TagName="AMDVC" Src="~/Usr_Ctrl/usrctrl_GENAMDVC_RightsVer2.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="Color" Src="~/Usr_Ctrl/FocusColoring.ascx" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <br />

    <script language='JavaScript' src='../js/PropertyReGrouping.js?v=1' type='text/javascript'></script>

    <script language='JavaScript' src='../js/ideavalidation.js' type='text/javascript'></script>

    <script language='JavaScript' src='../js/UsrCtrl.js' type='text/javascript'></script>

    <style type="text/css">
        /* ── Modern redesign for Property Re-Grouping (card style; layout only, all controls unchanged) ── */
        .prg-wrap { display:flex; justify-content:center; padding:24px 16px; font-family:'Segoe UI',system-ui,-apple-system,sans-serif; }
        .prg-card { width:100%; max-width:1180px; background:#fff; border:1px solid #e5e7eb; border-radius:16px; box-shadow:0 12px 34px rgba(2,6,23,.12); color-scheme:light; }
        .prg-card__head { background:linear-gradient(135deg,#2563eb 0%,#3b82f6 60%,#60a5fa 100%); color:#fff; padding:18px 22px; display:flex; align-items:center; gap:12px; border-radius:16px 16px 0 0; }
        .prg-card__head .ico { width:38px; height:38px; border-radius:10px; background:rgba(255,255,255,.18); display:flex; align-items:center; justify-content:center; font-size:18px; flex-shrink:0; }
        .prg-card__title { font-size:17px; font-weight:700; line-height:1.2; }
        .prg-card__sub { font-size:12px; opacity:.85; }
        .prg-card__body { padding:20px 24px 20px; }
        /* filter row: Property Groups / Property / Property Value / Load */
        .prg-filter { display:flex; flex-wrap:wrap; align-items:flex-end; gap:14px 18px; padding-bottom:18px; border-bottom:1px solid #f1f5f9; }
        .prg-field { display:flex; flex-direction:column; gap:6px; }
        .prg-field > label, .prg-lbl { font-size:13px; font-weight:600; color:#334155; }
        html body .prg-card select:not([multiple]) { width:auto !important; min-width:220px; height:38px !important; padding:0 10px !important; box-sizing:border-box;
            border:1.5px solid #cbd5e1 !important; border-radius:9px !important; font-size:13px !important; background:#fff !important; color:#0f172a !important; }
        html body .prg-card select:focus, html body .prg-card input[type="text"]:focus { border-color:#2563eb !important; box-shadow:0 0 0 3px rgba(37,99,235,.15) !important; outline:none; }
        html body .prg-card select option { background:#fff; color:#0f172a; }
        html body .prg-card input[id$="btnLoad"] { width:auto !important; min-width:88px; height:38px !important; padding:0 18px !important; border:none !important; border-radius:8px !important;
            background:linear-gradient(135deg,#1d4ed8 0%,#2563eb 100%) !important; color:#fff !important; font-size:13px !important; font-weight:600; cursor:pointer; line-height:normal !important; }
        /* dual list: Items  ⇄  Selected Items */
        .prg-lists { display:grid; grid-template-columns:minmax(0,1fr) 64px minmax(0,1fr); gap:14px; align-items:stretch; padding-top:18px; }
        .prg-list__hd { display:flex; align-items:center; gap:10px; min-height:36px; margin-bottom:8px; }
        .prg-list__hd .prg-cap, .prg-list__hd .prg-cap span { font-size:12px; font-weight:700; letter-spacing:.04em; text-transform:uppercase; color:#1e3a8a; }
        .prg-list__hd .prg-search { display:flex; align-items:center; gap:8px; margin-left:auto; font-size:13px; font-weight:600; color:#334155; }
        .prg-list__hd .prg-search span[id$="lblItems"] { width:auto !important; font-size:12px; font-weight:700; letter-spacing:.04em; text-transform:uppercase; color:#1e3a8a; margin-right:auto; }
        .prg-list__hd .prg-search > div { display:flex; align-items:center; gap:8px; width:100%; }
        html body .prg-card .prg-list__hd input[type="text"] { width:200px !important; height:34px !important; padding:0 10px !important; box-sizing:border-box;
            border:1.5px solid #cbd5e1 !important; border-radius:8px !important; font-size:13px !important; background:#fff !important; color:#0f172a !important; }
        html body .prg-card .prg-list select { width:100% !important; height:320px !important; padding:6px !important; box-sizing:border-box;
            border:1.5px solid #cbd5e1 !important; border-radius:10px !important; background:#fff !important; color:#0f172a !important; font-size:13px !important; }
        html body .prg-card .prg-list select option { padding:4px 8px; }
        .prg-move { display:flex; flex-direction:column; align-items:center; justify-content:center; gap:14px; }
        .prg-move input[type="image"] { width:40px; height:40px; padding:8px; box-sizing:border-box; border:1.5px solid #bfdbfe; border-radius:10px; background:#eff6ff; cursor:pointer; }
        .prg-move input[type="image"]:hover { background:#dbeafe; border-color:#3b82f6; }
        /* new value row */
        .prg-newval { display:flex; align-items:center; gap:12px; flex-wrap:wrap; margin-top:18px; padding:14px 16px; border:1px solid #dbeafe; border-radius:12px; background:#f8fbff; }
        .prg-newval span[id$="lblPropertyValue"] { font-size:13px; font-weight:700; color:#1e3a8a; }
        .prg-progress { text-align:center; padding-top:8px; }
        /* Update / Reset */
        .prg-actions { margin-top:16px; padding-top:16px; border-top:1px solid #e5e7eb; }
        .prg-actions table { width:auto !important; margin:0 auto !important; }
        .prg-actions td { padding:0 4px !important; }
        html body .prg-actions input.btn { width:auto !important; min-width:96px; height:34px !important; padding:0 18px !important; border-radius:8px !important;
            font-size:13px !important; font-weight:600; cursor:pointer; line-height:normal !important; }
        html body .prg-actions input[id$="btnUpdate"] { background:linear-gradient(135deg,#15803d 0%,#16a34a 100%) !important; color:#fff !important; border:none !important; }
        html body .prg-actions input[id$="btnUpdateReset"] { background:#fff !important; color:#1d4ed8 !important; border:1.5px solid #93c5fd !important; }
        .prg-msg { text-align:center; padding-top:10px; }
        .prg-msg .error_msg:not(:empty) { display:inline-block; padding:4px 12px !important; border-radius:999px; font-size:12px; }
        .error_msg:empty, .alert_msg:empty, .msg_Green:empty { display:none !important; }
        @media (max-width:640px) { .prg-lists { grid-template-columns:1fr; } .prg-move { flex-direction:row; } }
    </style>

    <%--<asp:ScriptReference Path="../Js/ideavalidation.js">
<asp:ScriptReference Path="../Js/UsrCtrl.js">--%>
    <asp:ScriptManager ID="ScriptManager1" runat="server">
        <Services>
            <asp:ServiceReference Path="~/webservice/PropertyReGroupingService.asmx"></asp:ServiceReference>
        </Services>
    </asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server" UpdateMode="Conditional">
        <ContentTemplate>
            <asp:HiddenField ID="HiddendrpPropertygroup" runat="server"></asp:HiddenField>
            <asp:HiddenField ID="HiddendrpPropertyValue" runat="server"></asp:HiddenField>
            <asp:HiddenField ID="hidItem" runat="server" />
            <div class="prg-wrap">
                <div class="prg-card">
                    <div class="prg-card__head">
                        <div class="ico">&#128450;</div>
                        <div>
                            <div class="prg-card__title">Property Re-Grouping</div>
                            <div class="prg-card__sub">Move items to a new property value</div>
                        </div>
                    </div>
                    <div class="prg-card__body">
                        <div class="prg-filter">
                            <div class="prg-field">
                                <label>Property Groups</label>
                                <asp:DropDownList ID="cboPropertyGroups" TabIndex="1" runat="server" AutoPostBack="True"
                                    CssClass="txtbox">
                                </asp:DropDownList>
                            </div>
                            <div class="prg-field">
                                <label>Property</label>
                                <asp:UpdatePanel ID="pnlProperties" runat="server" UpdateMode="Conditional">
                                    <ContentTemplate>
                                        <asp:DropDownList ID="cboProperty" runat="server" AutoPostBack="True" CssClass="txtbox"
                                            TabIndex="2">
                                            <asp:ListItem Value="-1" Text="Select"></asp:ListItem>
                                        </asp:DropDownList>
                                    </ContentTemplate>
                                    <Triggers>
                                        <asp:AsyncPostBackTrigger ControlID="cboPropertyGroups" EventName="SelectedIndexChanged">
                                        </asp:AsyncPostBackTrigger>
                                    </Triggers>
                                </asp:UpdatePanel>
                            </div>
                            <div class="prg-field">
                                <label>Property Value</label>
                                <asp:UpdatePanel ID="pnlPropertyValues" runat="server" UpdateMode="Conditional">
                                    <ContentTemplate>
                                        <asp:DropDownList ID="cboPropertyValueFilter" runat="server" AutoPostBack="True"
                                            CssClass="txtbox" TabIndex="3">
                                            <asp:ListItem Value="-1" Text="Select"></asp:ListItem>
                                        </asp:DropDownList>
                                    </ContentTemplate>
                                    <Triggers>
                                        <asp:AsyncPostBackTrigger ControlID="cboProperty" EventName="SelectedIndexChanged">
                                        </asp:AsyncPostBackTrigger>
                                    </Triggers>
                                </asp:UpdatePanel>
                            </div>
                            <div class="prg-field">
                                <asp:Button ID="btnLoad" TabIndex="4" runat="Server" Width="60" OnClientClick="return bntLoad_Click();"
                                    CssClass="btn" Text="Load"></asp:Button>
                            </div>
                        </div>

                        <div class="prg-lists">
                            <!--left-->
                            <div class="prg-list">
                                <div class="prg-list__hd">
                                    <div class="prg-search" style="width:100%;">
                                        <asp:UpdatePanel ID="upnlItemname" runat="server" ChildrenAsTriggers="false" UpdateMode="Conditional">
                                        <ContentTemplate>
                                            <asp:Label ID="lblItems" runat="server" Width="50px" Text="Items"></asp:Label>
                                            Item Name
                                            <asp:TextBox ID="txtItem" runat="server" AutoPostBack="true" CssClass="txtbox" onchange="fnItem();"
                                                TabIndex="5"></asp:TextBox>
                                               <%-- <asp:UpdatePanel ID="UpnlItem" runat="server">
                                                </asp:UpdatePanel>--%>
                                        </ContentTemplate>
                                        </asp:UpdatePanel>
                                    </div>
                                </div>
                                <asp:UpdatePanel ID="pnlItems" runat="server" UpdateMode="Conditional">
                                    <ContentTemplate>
                                        <asp:ListBox ID="lstItems" TabIndex="6" Width="570" runat="server" CssClass="listbox"
                                            SelectionMode="Multiple" __designer:wfdid="w1"></asp:ListBox>
                                    </ContentTemplate>
                                    <Triggers>
                                        <asp:AsyncPostBackTrigger ControlID="btnLeft" EventName="Click"></asp:AsyncPostBackTrigger>
                                        <asp:AsyncPostBackTrigger ControlID="btnRight" EventName="Click"></asp:AsyncPostBackTrigger>
                                        <asp:AsyncPostBackTrigger ControlID="cboProperty" EventName="SelectedIndexChanged">
                                        </asp:AsyncPostBackTrigger>
                                        <asp:AsyncPostBackTrigger ControlID="cboPropertyValueFilter" EventName="SelectedIndexChanged">
                                        </asp:AsyncPostBackTrigger>
                                    </Triggers>
                                </asp:UpdatePanel>
                            </div>
                            <!--end left-->
                            <!--middle-->
                            <div class="prg-move">
                                <asp:ImageButton ID="btnLeft" TabIndex="7" OnClientClick="return fnbtnLeft_Click();"
                                    OnClick="btnLeft_Click" runat="server" ImageUrl="../images/arrow.jpg"></asp:ImageButton>
                                <asp:ImageButton ID="btnRight" TabIndex="8" OnClientClick="return fnbtnRight_Click();"
                                    runat="server" ImageUrl="../images/arrow1.jpg"></asp:ImageButton>
                            </div>
                            <!--endmiddle-->
                            <!--right-->
                            <div class="prg-list">
                                <div class="prg-list__hd">
                                    <div class="prg-cap"><asp:Label ID="lblSelectedItems" runat="server" Text="Selected Items"></asp:Label></div>
                                </div>
                                <asp:UpdatePanel ID="pnlSelectedItems" runat="server" UpdateMode="Conditional">
                                    <ContentTemplate>
                                        <asp:ListBox ID="lstSelectedItems" runat="server" Width="570" CssClass="listbox"
                                            SelectionMode="Multiple" TabIndex="9"></asp:ListBox>
                                    </ContentTemplate>
                                    <Triggers>
                                        <asp:AsyncPostBackTrigger ControlID="btnLeft" EventName="Click"></asp:AsyncPostBackTrigger>
                                        <asp:AsyncPostBackTrigger ControlID="btnRight" EventName="Click"></asp:AsyncPostBackTrigger>
                                        <asp:AsyncPostBackTrigger ControlID="cboProperty" EventName="SelectedIndexChanged">
                                        </asp:AsyncPostBackTrigger>
                                        <asp:AsyncPostBackTrigger ControlID="cboPropertyValueFilter" EventName="SelectedIndexChanged">
                                        </asp:AsyncPostBackTrigger>
                                    </Triggers>
                                </asp:UpdatePanel>
                            </div>
                            <!--end right-->
                        </div>

                        <div class="prg-newval">
                            <asp:Label ID="lblPropertyValue" runat="server" Text="New Property Value"></asp:Label>
                            <asp:UpdatePanel ID="pnlPropertyValue" runat="server" UpdateMode="Conditional">
                                <ContentTemplate>
                                    <asp:DropDownList ID="cboPropertyValue" TabIndex="10" runat="server" CssClass="txtbox"
                                        Width="274" __designer:wfdid="w1">
                                        <asp:ListItem Value="-1" Text="Select"></asp:ListItem>
                                    </asp:DropDownList>
                                </ContentTemplate>
                                <Triggers>
                                    <asp:AsyncPostBackTrigger ControlID="cboProperty" EventName="SelectedIndexChanged">
                                    </asp:AsyncPostBackTrigger>
                                    <asp:AsyncPostBackTrigger ControlID="cboPropertyValueFilter" EventName="SelectedIndexChanged">
                                    </asp:AsyncPostBackTrigger>
                                </Triggers>
                            </asp:UpdatePanel>
                        </div>

                        <div class="prg-progress">
                            <asp:UpdatePanel ID="pnlProgressImage" runat="server" UpdateMode="Conditional">
                                <ContentTemplate>
                                    <asp:UpdateProgress ID="udpMsg" runat="server">
                                        <ProgressTemplate>
                                            <img src="../images/Progress.gif" />&nbsp;
                                        </ProgressTemplate>
                                    </asp:UpdateProgress>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </div>

                        <div class="hiddencol" style="text-align:center;">
                            <usrctrl:AMDVC ID="AMDVC" runat="server"></usrctrl:AMDVC>
                        </div>

                        <div class="prg-actions">
                            <table cellspacing="0" cellpadding="0" align="center" border="0">
                                <tbody>
                                    <tr>
                                        <td>
                                            <asp:Button ID="btnUpdate" TabIndex="11" runat="server" CssClass="btn" Text="Update"
                                                OnClientClick="return btnUpdate_Click();" Width="55"></asp:Button>
                                        </td>
                                        <td>
                                            <asp:Button ID="btnUpdateReset" TabIndex="12" runat="server" CssClass="btn" Text="Reset"
                                                Width="55" onClientlick="return btnUpdateReset_Click();"></asp:Button>
                                        </td>
                                    </tr>
                                </tbody>
                            </table>
                        </div>
                        <div class="prg-msg">
                            <asp:Label ID="lblErrorMsg" runat="server" CssClass="error_msg"></asp:Label>
                        </div>
                    </div>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
    <usrctrl:Color ID="GridColor" runat="server"></usrctrl:Color>
    <br />
</asp:Content>
