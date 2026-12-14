<%@ Page Language="VB" MasterPageFile="~/General/MasterPage.master" AutoEventWireup="false" CodeFile="AM_Group_ExeAssign.aspx.vb" Inherits="AM_Group_ExeAssign" Title="Executive Assign - User Group" %>

<%@ Register TagPrefix="usrctrl" TagName="AMDVC" Src="~/Usr_Ctrl/usrctrl_GENAMDVC.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="Color" Src="~/Usr_Ctrl/FocusColoring.ascx" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <br />
    <script language='JavaScript' src='../js/GroupAdministration.js' type='text/javascript'></script>
    <asp:ScriptReference Path="../Js/ideavalidation.js"></asp:ScriptReference>
    <asp:ScriptReference Path="../Js/UsrCtrl.js"></asp:ScriptReference>

    <style type="text/css">
        /* ── Modern redesign for Executive Group Assign (card style; layout only, all controls unchanged) ── */
        .ega-wrap { display:flex; justify-content:center; padding:24px 16px; font-family:'Segoe UI',system-ui,-apple-system,sans-serif; }
        .ega-card { width:100%; max-width:820px; background:#fff; border:1px solid #e5e7eb; border-radius:16px; box-shadow:0 12px 34px rgba(2,6,23,.12); color-scheme:light; }
        .ega-card__head { background:linear-gradient(135deg,#2563eb 0%,#3b82f6 60%,#60a5fa 100%); color:#fff; padding:18px 22px; display:flex; align-items:center; gap:12px; border-radius:16px 16px 0 0; }
        .ega-card__head .ico { width:38px; height:38px; border-radius:10px; background:rgba(255,255,255,.18); display:flex; align-items:center; justify-content:center; font-size:18px; flex-shrink:0; }
        .ega-card__title { font-size:17px; font-weight:700; line-height:1.2; }
        .ega-card__sub { font-size:12px; opacity:.85; }
        .ega-card__body { padding:22px 24px 20px; }
        .ega-group { display:flex; align-items:center; gap:12px; flex-wrap:wrap; padding-bottom:18px; border-bottom:1px solid #f1f5f9; }
        .ega-group > label { font-size:13px; font-weight:600; color:#334155; }
        html body .ega-card .ega-group select { min-width:260px; height:38px !important; padding:0 10px !important; border:1.5px solid #cbd5e1 !important; border-radius:9px !important;
            font-size:13px !important; background:#fff !important; color:#0f172a !important; }
        html body .ega-card .ega-group select:focus { border-color:#2563eb !important; box-shadow:0 0 0 3px rgba(37,99,235,.15) !important; outline:none; }
        html body .ega-card .ega-group input[id$="btnNewUser"] { height:36px !important; padding:0 16px !important; border-radius:8px !important; border:1.5px solid #93c5fd !important;
            background:#fff !important; color:#1d4ed8 !important; font-size:13px !important; font-weight:600; cursor:pointer; line-height:normal !important; }
        html body .ega-card .ega-group input[id$="btnNewUser"]:hover { background:#eff6ff !important; }
        /* dual list: Available Users  ⇄  Selected Users */
        .ega-lists { display:grid; grid-template-columns:1fr 64px 1fr; gap:14px; align-items:stretch; padding-top:18px; }
        .ega-list > .ega-list__hd { font-size:12px; font-weight:700; letter-spacing:.04em; text-transform:uppercase; color:#1e3a8a; margin-bottom:8px; }
        .ega-list > .ega-list__hd span { font:inherit; color:inherit; }
        html body .ega-card .ega-list select { width:100% !important; height:300px !important; padding:6px !important; box-sizing:border-box;
            border:1.5px solid #cbd5e1 !important; border-radius:10px !important; background:#fff !important; color:#0f172a !important; font-size:13px !important; }
        html body .ega-card .ega-list select:focus { border-color:#2563eb !important; box-shadow:0 0 0 3px rgba(37,99,235,.15) !important; outline:none; }
        html body .ega-card .ega-list select option { padding:5px 8px; border-radius:6px; }
        .ega-move { display:flex; align-items:center; justify-content:center; }
        .ega-move table { width:auto !important; margin:0 auto; }
        .ega-move input[type="image"] { width:40px; height:40px; padding:8px; box-sizing:border-box; border:1.5px solid #bfdbfe; border-radius:10px; background:#eff6ff; cursor:pointer; }
        .ega-move input[type="image"]:hover { background:#dbeafe; border-color:#3b82f6; }
        /* AMDVC buttons grouped & centred; message under the buttons; Add = green */
        .ega-actions { margin-top:18px; padding-top:18px; border-top:1px solid #e5e7eb; }
        .ega-actions table { width:auto !important; margin:0 auto !important; }
        .ega-actions td { padding:0 !important; vertical-align:middle !important; }
        html body .ega-actions input.btnusrctrl, html body .ega-actions input.btn {
            min-width:88px; height:34px !important; padding:0 18px !important; margin:0 4px !important; font-size:13px !important; font-weight:600;
            border-radius:8px !important; line-height:normal !important; }
        html body .ega-actions input[id$="btnClear"], html body .ega-actions input[id$="btnSearch"] { border:1.5px solid #93c5fd !important; background:#fff !important; color:#1d4ed8 !important; }
        html body .ega-actions input[id$="btnAdd"] { background:linear-gradient(135deg,#15803d 0%,#16a34a 100%) !important; color:#fff !important; border:none !important; }
        html body .ega-actions tr + tr td { padding:10px 0 0 !important; height:auto !important; line-height:1.4 !important; font-size:12px !important; text-align:center !important; }
        html body .ega-actions span.error_msg:not(:empty), html body .ega-actions span.msg_Green:not(:empty) {
            display:inline-block !important; padding:4px 12px !important; border-radius:999px; line-height:1.3 !important; font-size:12px !important; }
        .error_msg:empty, .alert_msg:empty, .msg_Green:empty { display:none !important; }
    </style>

    <asp:ScriptManager ID="ScriptManager1" runat="server">
        <Services>
            <asp:ServiceReference Path="~/webservice/GroupAdministrationService.asmx"></asp:ServiceReference>
        </Services>
    </asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <div class="ega-wrap">
                <div class="ega-card">
                    <div class="ega-card__head">
                        <div class="ico">&#128101;</div>
                        <div>
                            <div class="ega-card__title">Executive Group Assign</div>
                            <div class="ega-card__sub">Assign users to a user group</div>
                        </div>
                    </div>
                    <div class="ega-card__body">
                        <asp:HiddenField ID="HiddendrpAvagroup" runat="server" OnValueChanged="cboAvailableGroups_SelectedIndexChanged"></asp:HiddenField>
                        <div class="ega-group">
                            <label>Available Groups</label>
                            <asp:DropDownList ID="cboAvailableGroups" runat="server" CssClass="txtbox" OnChange="fnSelectItem();"></asp:DropDownList>&nbsp;<asp:Button ID="btnNewUser" runat="server" CssClass="btn" Text="New Group"></asp:Button>
                        </div>
                        <div class="ega-lists">
                            <div class="ega-list">
                                <div class="ega-list__hd"><asp:Label ID="lblavl" runat="server" Text="Available Users" __designer:wfdid="w1"></asp:Label></div>
                                <asp:ListBox ID="lstAvailableUsers" runat="server" CssClass="listbox" SelectionMode="Multiple"></asp:ListBox>
                            </div>
                            <div class="ega-move">
                                <div id="imgbtn">
                                    <table cellspacing="0" cellpadding="0" align="center" border="0">
                                        <tbody>
                                            <tr>
                                                <td>
                                                    <asp:ImageButton ID="btnLeft" runat="server" ImageUrl="../images/arrow.jpg"></asp:ImageButton></td>
                                            </tr>
                                            <tr>
                                                <td height="15"></td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <asp:ImageButton ID="btnRight" runat="server" ImageUrl="../images/arrow1.jpg"></asp:ImageButton></td>
                                            </tr>
                                        </tbody>
                                    </table>
                                </div>
                            </div>
                            <div class="ega-list">
                                <div class="ega-list__hd"><asp:Label ID="lblsel" runat="server" Text="Selected Users" __designer:wfdid="w2"></asp:Label></div>
                                <asp:ListBox ID="lstSelectedUsers" runat="server" CssClass="listbox" SelectionMode="Multiple"></asp:ListBox>
                            </div>
                        </div>
                        <div class="ega-actions qsx-actionbar">
                            <usrctrl:AMDVC ID="AMDVC" runat="server"></usrctrl:AMDVC>
                        </div>
                    </div>
                </div>
            </div>
            <input id="hid_deleteID" type="hidden" runat="server" />
            <input id="hid_AddId" type="hidden" runat="server" />
        </ContentTemplate>
    </asp:UpdatePanel>
    <usrctrl:Color ID="GridColor" runat="server"></usrctrl:Color>
    <br />

</asp:Content>
