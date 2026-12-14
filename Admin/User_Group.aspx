<%@ Page Language="VB" MasterPageFile="~/General/MasterPage.master" AutoEventWireup="false" CodeFile="User_Group.aspx.vb" Inherits="Admin_User_Group" Title="User Group" %>

<%@ Register TagPrefix="usrctrl" TagName="AMDVC" Src="~/Usr_Ctrl/usrctrl_GENAMDVC.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="Color" Src="~/Usr_Ctrl/FocusColoring.ascx" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script language='JavaScript' src='../js/UserGroup.js?V=1.2' type='text/javascript'></script>
    <style type="text/css">
        /* ── Modern redesign for User Group (same card style as Change Password; layout only) ── */
        .ugp-wrap { display:flex; justify-content:center; padding:36px 16px; font-family:'Segoe UI',system-ui,-apple-system,sans-serif; }
        .ugp-card { width:100%; max-width:460px; background:#fff; border:1px solid #e5e7eb; border-radius:16px; box-shadow:0 12px 34px rgba(2,6,23,.12); color-scheme:light; }
        .ugp-card__head { background:linear-gradient(135deg,#2563eb 0%,#3b82f6 60%,#60a5fa 100%); color:#fff; padding:18px 22px; display:flex; align-items:center; gap:12px; border-radius:16px 16px 0 0; }
        .ugp-card__head .ico { width:38px; height:38px; border-radius:10px; background:rgba(255,255,255,.18); display:flex; align-items:center; justify-content:center; font-size:18px; flex-shrink:0; }
        .ugp-card__title { font-size:17px; font-weight:700; line-height:1.2; }
        .ugp-card__sub { font-size:12px; opacity:.85; }
        .ugp-card__body { padding:26px 24px 22px; }
        .ugp-field { margin-bottom:18px; }
        .ugp-field > label { display:block; font-size:13px; font-weight:600; color:#334155; margin-bottom:8px; }
        html body .ugp-card .ugp-card__body input[type="text"] {
            width:100% !important; height:44px !important; padding:0 12px !important; box-sizing:border-box;
            border:1.5px solid #cbd5e1 !important; border-radius:10px !important; font-size:14px !important;
            background:#fff !important; color:#0f172a !important; -webkit-text-fill-color:#0f172a; }
        html body .ugp-card .ugp-card__body input[type="text"]:focus { border-color:#2563eb !important; box-shadow:0 0 0 3px rgba(37,99,235,.15) !important; outline:none; }
        .ugp-actions { margin-top:6px; padding-top:18px; border-top:1px solid #e5e7eb; text-align:center; }
        /* GridStyle.css gives every table width:100%, which spread the AMDVC buttons apart — keep them grouped and centred */
        .ugp-actions table { width:auto !important; margin:0 auto !important; }
        .ugp-actions td { padding:0 !important; vertical-align:middle !important; }
        /* message rows under the buttons: give them real height so the message pill sits BELOW the buttons */
        html body .ugp-actions tr + tr td { padding:10px 0 0 !important; height:auto !important; line-height:1.4 !important; font-size:12px !important; text-align:center !important; }
        html body .ugp-actions span.error_msg:not(:empty), html body .ugp-actions span.msg_Green:not(:empty), html body .ugp-actions span.alert_msg:not(:empty) {
            display:inline-block !important; padding:4px 12px !important; border-radius:999px; line-height:1.3 !important; font-size:12px !important; }
        /* Add = green on every card page */
        html body .ugp-actions input[id$="btnAdd"] { background:linear-gradient(135deg,#15803d 0%,#16a34a 100%) !important; color:#fff !important; border:none !important; }
        html body .ugp-actions input[id$="btnAdd"]:hover { background:linear-gradient(135deg,#166534 0%,#15803d 100%) !important; }
        html body .ugp-actions input.btnusrctrl, html body .ugp-actions input.btnusrctrl_focus, html body .ugp-actions input.btn {
            min-width:88px; height:34px !important; padding:0 18px !important; margin:0 4px !important; font-size:13px !important; font-weight:600;
            border-radius:8px !important; line-height:normal !important; }
        html body .ugp-actions input[id$="btnClear"], html body .ugp-actions input[id$="btnSearch"], html body .ugp-actions input[id$="btnReport"] {
            border:1.5px solid #93c5fd !important; background:#fff !important; color:#1d4ed8 !important; }
        .error_msg:empty, .alert_msg:empty, .msg_Green:empty { display:none !important; }
    </style>
    <br />
    <asp:ScriptManager ID="ScriptManager1" runat="server">
        <Services>
            <asp:ServiceReference Path="~/webservice/UserGroupExeAssService.asmx"></asp:ServiceReference>
        </Services>
    </asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <div class="ugp-wrap">
                <div class="ugp-card">
                    <div class="ugp-card__head">
                        <div class="ico">&#128101;</div>
                        <div>
                            <div class="ugp-card__title">User Group</div>
                            <div class="ugp-card__sub">Create or rename a user group</div>
                        </div>
                    </div>
                    <div class="ugp-card__body">
                        <input id="hid_ID" runat="server" type="hidden" />
                        <div class="ugp-field">
                            <label>User Group Name</label>
                            <asp:TextBox runat="server" MaxLength="50" ID="txtName" CssClass="txtbox"></asp:TextBox>
                        </div>
                        <div class="ugp-actions qsx-actionbar">
                            <usrctrl:AMDVC ID="AMDVC" runat="server"></usrctrl:AMDVC>
                        </div>
                    </div>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
    <usrctrl:Color ID="GridColor" runat="server"></usrctrl:Color>
    <br />
</asp:Content>
