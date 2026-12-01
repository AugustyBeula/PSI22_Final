<%@ Page Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false" CodeFile="TN_Change_Finyear.aspx.vb" Inherits="Maintenance_TN_Change_Finyear" title="Change Financial Year" %>
<%@ Register TagPrefix="usrctrl" TagName="AMDVC" Src="~/Usr_Ctrl/usrctrl_GENAMDVC_RightsVer2.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="Color" Src="~/Usr_Ctrl/FocusColoring.ascx"  %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
<br />
<script language='javascript' src="../js/ideavalidation.js"></script>
<script language='javascript' src="../js/calendar.js"></script>
<script language='javascript' src="../js/calendar-en.js"></script>
<script language='javascript' src="../js/calendar-setup.js"></script>
<script language='javascript' src="../js/Change_Finyear.js"></script>
<script language='javascript' src="../js/UsrCtrl.js"></script>

<style type="text/css">
  /* ── Modern redesign for the Change Financial Year page ── */
  .cfy-wrap { display:flex; justify-content:center; padding:36px 16px; font-family:'Segoe UI',system-ui,-apple-system,sans-serif; }
  .cfy-card { width:100%; max-width:460px; background:#ffffff; border:1px solid #e5e7eb; border-radius:16px; box-shadow:0 12px 34px rgba(2,6,23,.12); overflow:hidden; }
  .cfy-card__head { background:linear-gradient(135deg,#2563eb 0%,#3b82f6 60%,#60a5fa 100%); color:#fff; padding:18px 22px; display:flex; align-items:center; gap:12px; }
  .cfy-card__head .ico { width:38px; height:38px; border-radius:10px; background:rgba(255,255,255,.18); display:flex; align-items:center; justify-content:center; font-size:18px; flex-shrink:0; }
  .cfy-card__title { font-size:17px; font-weight:700; letter-spacing:.01em; line-height:1.2; }
  .cfy-card__sub { font-size:12px; opacity:.85; font-weight:400; }
  .cfy-card__body { padding:26px 24px 22px; }
  .cfy-field { margin-bottom:20px; }
  .cfy-field > label { display:block; font-size:13px; font-weight:600; color:#334155; margin-bottom:8px; }
  .cfy-card__body select.txtbox, .cfy-card__body input.txtbox { width:100% !important; height:44px; padding:0 12px; border:1.5px solid #cbd5e1; border-radius:10px; font-size:14px; color:#0f172a; background:#fff; box-sizing:border-box; transition:border-color .15s, box-shadow .15s; }
  .cfy-card__body select.txtbox:focus, .cfy-card__body input.txtbox:focus { border-color:#2563eb; box-shadow:0 0 0 3px rgba(37,99,235,.15); outline:none; }
  .cfy-card__body input.txtbox:disabled, .cfy-card__body input.txtbox[disabled] { background:#f1f5f9; color:#475569; }
  .cfy-card__body input.btn, .cfy-card__body .btn { display:block; width:100%; height:46px; border:none; border-radius:10px; background:linear-gradient(135deg,#2563eb,#3b82f6); color:#fff; font-size:14px; font-weight:600; cursor:pointer; transition:opacity .15s, box-shadow .15s; }
  .cfy-card__body input.btn:hover, .cfy-card__body .btn:hover { opacity:.92; box-shadow:0 6px 18px rgba(37,99,235,.35); }
  /* The card stays white in both themes, so pin its fields to light colours —
     otherwise the dark-theme / txtbox_focus rules in psi-redesign.css turn the
     fields dark and the selected year / current year become unreadable. */
  .cfy-card { color-scheme: light; }
  html body .cfy-card .cfy-card__body select, html body .cfy-card .cfy-card__body select:focus,
  html body .cfy-card .cfy-card__body input[type="text"] {
    width:100% !important; height:44px !important; padding:0 12px !important; box-sizing:border-box;
    border:1.5px solid #cbd5e1 !important; border-radius:10px !important; font-size:14px !important;
    background:#fff !important; color:#0f172a !important; -webkit-text-fill-color:#0f172a; opacity:1;
  }
  html body .cfy-card .cfy-card__body select:focus { border-color:#2563eb !important; box-shadow:0 0 0 3px rgba(37,99,235,.15) !important; }
  html body .cfy-card .cfy-card__body select option { background:#fff !important; color:#0f172a !important; }
  html body .cfy-card .cfy-card__body input[type="text"]:disabled, html body .cfy-card .cfy-card__body input[type="text"][readonly] {
    background:#f1f5f9 !important; color:#334155 !important; -webkit-text-fill-color:#334155;
  }
  .cfy-error { display:block; text-align:center; color:#dc2626; font-size:13px; font-weight:600; margin-top:14px; min-height:18px; }
  /* stylz.css gives .error_msg/.alert_msg/.msg_Green a faint tinted background +
     padding, so an EMPTY label (no error to show) still renders as a visible
     colored box — the pink/blue bars below the button. Hide them when empty. */
  .error_msg:empty, .alert_msg:empty, .msg_Green:empty { display:none !important; }
</style>

<asp:ScriptManager ID="ScriptManager1" runat="server">
</asp:ScriptManager>
<asp:UpdatePanel ID="UpdatePanelSecond" runat=server UpdateMode="Conditional" ChildrenAsTriggers="false" >
<ContentTemplate>
<div class="cfy-wrap">
  <div class="cfy-card">
    <div class="cfy-card__head">
      <div class="ico">&#128197;</div>
      <div>
        <div class="cfy-card__title">Set Financial Year</div>
        <div class="cfy-card__sub">Switch your working financial year</div>
      </div>
    </div>
    <div class="cfy-card__body">
      <div class="cfy-field">
        <label>Current Financial Year</label>
        <asp:TextBox id="txtCurrentFin" runat="server" CssClass="txtbox" Enabled="False" Tabindex="1"></asp:TextBox>
      </div>
      <div class="cfy-field">
        <label>Change To</label>
        <asp:DropDownList id="cboFinYear" runat="server" CssClass="txtbox" Tabindex="2"></asp:DropDownList>
      </div>
      <asp:Button id="btnCurrentFinYear" cssClass="btn" runat="Server" text="Set Financial Year" onclientclick="fnFinvalidate();" Tabindex="3"></asp:Button>
      <asp:Label id="lblErrorMsg" runat="server" cssClass="cfy-error error_msg"></asp:Label>
      <asp:UpdatePanel id="UpdatePanelCtrl" runat="server" updatemode="conditional">
        <ContentTemplate>
          <usrctrl:AMDVC id="AMDVC" runat="server"></usrctrl:AMDVC>
        </ContentTemplate>
      </asp:UpdatePanel>
    </div>
  </div>
</div>
</ContentTemplate>
</asp:UpdatePanel>
<br />
 <usrctrl:Color id="GridColor" runat="server"></usrctrl:Color>
</asp:Content>

