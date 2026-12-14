<%@ Page Language="VB" MasterPageFile="~/General/MasterPage.master" AutoEventWireup="false" CodeFile="AM_Change_Pwd.aspx.vb" Inherits="Admin_User_Registration" title="User Registration" %>
<%@ Register TagPrefix="usrctrl" TagName="AMDVC"	Src="~/Usr_Ctrl/usrctrl_GENAMDVC_RightsVer1.1.ascx"  %>
<%@ Register TagPrefix="usrctrl" TagName="Color" Src="~/Usr_Ctrl/FocusColoring.ascx"  %>
<%@ Register TagPrefix="usrctrl" TagName="SearchList" Src="~/Usr_Ctrl/UsrCtrl_SearchListVer2.ascx"  %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
<style type="text/css">
  /* ── Modern redesign for the Change Password page (same card style as Change Financial Year) ── */
  .cpw-wrap { display:flex; justify-content:center; padding:36px 16px; font-family:'Segoe UI',system-ui,-apple-system,sans-serif; }
  .cpw-card { width:100%; max-width:480px; background:#ffffff; border:1px solid #e5e7eb; border-radius:16px; box-shadow:0 12px 34px rgba(2,6,23,.12); overflow:visible; color-scheme:light; }
  .cpw-card__head { background:linear-gradient(135deg,#2563eb 0%,#3b82f6 60%,#60a5fa 100%); color:#fff; padding:18px 22px; display:flex; align-items:center; gap:12px; border-radius:16px 16px 0 0; }
  .cpw-card__head .ico { width:38px; height:38px; border-radius:10px; background:rgba(255,255,255,.18); display:flex; align-items:center; justify-content:center; font-size:18px; flex-shrink:0; }
  .cpw-card__title { font-size:17px; font-weight:700; letter-spacing:.01em; line-height:1.2; }
  .cpw-card__sub { font-size:12px; opacity:.85; font-weight:400; }
  .cpw-card__body { padding:26px 24px 22px; }
  .cpw-field { margin-bottom:18px; position:relative; }
  .cpw-field > label, .cpw-field > .cpw-lbl, .cpw-field > .cpw-lbl span { display:block; font-size:13px; font-weight:600; color:#334155; margin-bottom:8px; }
  /* fields stay light in both themes (psi-redesign.css dark rules would make them unreadable) */
  html body .cpw-card .cpw-card__body input[type="text"],
  html body .cpw-card .cpw-card__body input[type="password"] {
    width:100% !important; height:44px !important; padding:0 12px !important; box-sizing:border-box;
    border:1.5px solid #cbd5e1 !important; border-radius:10px !important; font-size:14px !important;
    background:#fff !important; color:#0f172a !important; -webkit-text-fill-color:#0f172a; opacity:1;
  }
  html body .cpw-card .cpw-card__body input[type="text"]:focus,
  html body .cpw-card .cpw-card__body input[type="password"]:focus { border-color:#2563eb !important; box-shadow:0 0 0 3px rgba(37,99,235,.15) !important; outline:none; }
  html body .cpw-card .cpw-card__body input[type="text"]:disabled,
  html body .cpw-card .cpw-card__body input[type="text"][readonly] { background:#f1f5f9 !important; color:#334155 !important; -webkit-text-fill-color:#334155; }
  /* User search list (UsrCtrl_SearchListVer2): full-width box, dropdown list above the card */
  .cpw-field--user table { width:100% !important; }
  .cpw-field--user select, .cpw-field--user div[id$="_lstSearch"], .cpw-field--user [id$="lstSearch"] { z-index:50; background:#fff; color:#0f172a; }
  /* AMDVC buttons centred under the fields */
  .cpw-actions { margin-top:6px; padding-top:18px; border-top:1px solid #e5e7eb; text-align:center; }
  /* GridStyle.css gives every table width:100%, which spread the AMDVC buttons apart — keep them grouped and centred */
  .cpw-actions table { width:auto !important; margin:0 auto !important; }
  .cpw-actions td { padding:0 !important; vertical-align:middle !important; }
        /* message rows under the buttons: give them real height so the message pill sits BELOW the buttons */
        html body .cpw-actions tr + tr td { padding:10px 0 0 !important; height:auto !important; line-height:1.4 !important; font-size:12px !important; text-align:center !important; }
        html body .cpw-actions span.error_msg:not(:empty), html body .cpw-actions span.msg_Green:not(:empty), html body .cpw-actions span.alert_msg:not(:empty) {
            display:inline-block !important; padding:4px 12px !important; border-radius:999px; line-height:1.3 !important; font-size:12px !important; }
        /* Add = green on every card page */
        html body .cpw-actions input[id$="btnAdd"] { background:linear-gradient(135deg,#15803d 0%,#16a34a 100%) !important; color:#fff !important; border:none !important; }
        html body .cpw-actions input[id$="btnAdd"]:hover { background:linear-gradient(135deg,#166534 0%,#15803d 100%) !important; }
  html body .cpw-actions input.btnusrctrl, html body .cpw-actions input.btnusrctrl_focus, html body .cpw-actions input.btn {
      min-width:88px; height:34px !important; padding:0 18px !important; margin:0 4px !important; font-size:13px !important; font-weight:600;
      border-radius:8px !important; line-height:normal !important; }
  html body .cpw-actions input[id$="btnClear"], html body .cpw-actions input[id$="btnSearch"], html body .cpw-actions input[id$="btnReport"] {
      border:1.5px solid #93c5fd !important; background:#fff !important; color:#1d4ed8 !important; }
  .error_msg:empty, .alert_msg:empty, .msg_Green:empty { display:none !important; }
</style>
<br />
<asp:ScriptManager id="ScriptManager1" runat="server">
<services>
<asp:ServiceReference Path="../WebService/ChangePwdService.asmx"></asp:ServiceReference>
</services>
<scripts>
<asp:ScriptReference Path="../Js/ChangePwd.js"></asp:ScriptReference>
<asp:ScriptReference Path="../Js/ideavalidation.js"></asp:ScriptReference>
<asp:ScriptReference Path="../Js/UsrCtrl.js"></asp:ScriptReference>
</scripts>
</asp:ScriptManager>
<asp:UpdatePanel id="UpdatePanel1" runat="server">
<contenttemplate>
<div class="cpw-wrap">
  <div class="cpw-card">
    <div class="cpw-card__head">
      <div class="ico">&#128274;</div>
      <div>
        <div class="cpw-card__title">Change Password</div>
        <div class="cpw-card__sub">Update the login password for a user</div>
      </div>
    </div>
    <div class="cpw-card__body">
      <INPUT id="hid_pwd" type=hidden runat="server" /> <INPUT id="hid_IsSupervisor" type=hidden runat="server" />
      <div class="cpw-field cpw-field--user">
        <div class="cpw-lbl"><asp:Label id="lblUsers" runat="server" Text="User"></asp:Label></div>
        <usrctrl:SearchList id="txtAvailableUsers" tabIndex=1 runat="server" UsrCtrlListWidth="275" WebFunctionName="GetAvailableUser" WebServiceName="ChangePwdService" ItemSelectedJsFn="fnUserselected();" DelayTime="250" ListHeight="170" UsrCtrlWidth="200" MaxLength="50"></usrctrl:SearchList> <%--<asp:DropDownList id="cboAvailableUsers" tabIndex=1 runat="server" CssClass="txtbox"></asp:DropDownList>--%>
      </div>
      <div class="cpw-field">
        <label>User Name</label>
        <asp:TextBox id="txtUserName" tabIndex=2 runat="server" cssclass="txtbox" width="200"></asp:TextBox>
      </div>
      <div class="cpw-field">
        <label>Password</label>
        <asp:TextBox id="txtPassword" tabIndex=3 runat="server" MaxLength="50" TextMode="Password" CssClass="txtbox" width="200"></asp:TextBox>
      </div>
      <div class="cpw-field">
        <label>Confirm Password</label>
        <asp:TextBox id="txtConfirmPassword" MaxLength="50" tabIndex=4 runat="server" TextMode="Password" CssClass="txtbox"  width="200"></asp:TextBox>
      </div>
      <div class="cpw-actions qsx-actionbar">
        <usrctrl:AMDVC id="AMDVC" runat="server"></usrctrl:AMDVC>
      </div>
    </div>
  </div>
</div>
</contenttemplate>
</asp:UpdatePanel>
<usrctrl:Color id="GridColor" runat="server"></usrctrl:Color>
<br />
</asp:Content>
