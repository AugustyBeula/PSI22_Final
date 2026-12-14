<%@ Page Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false" CodeFile="AM_AttributeReGrouping.aspx.vb" Inherits="Admin_AM_AttributeReGrouping" title="Attribute Regrouping" %>
<%@ Register TagPrefix="usrctrl" TagName="AMDVC"	Src="~/Usr_Ctrl/usrctrl_GENAMDVC_RightsVer2.ascx"    %>
<%@ Register TagPrefix="usrctrl" TagName="Color" Src="~/Usr_Ctrl/FocusColoring.ascx"  %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
<br />
<script language='JavaScript' src='../js/AttributeReGrouping.js' type='text/javascript'></script>
<script language='JavaScript' src='../js/ideavalidation.js' type='text/javascript'></script>
<script language='JavaScript' src='../js/UsrCtrl.js' type='text/javascript'></script>

    <style type="text/css">
        /* ── Modern redesign for Attribute Re-Grouping (same card style as Property Re-Grouping; layout only) ── */
        .prg-wrap { display:flex; justify-content:center; padding:24px 16px; font-family:'Segoe UI',system-ui,-apple-system,sans-serif; }
        .prg-card { width:100%; max-width:1000px; background:#fff; border:1px solid #e5e7eb; border-radius:16px; box-shadow:0 12px 34px rgba(2,6,23,.12); color-scheme:light; }
        .prg-card__head { background:linear-gradient(135deg,#2563eb 0%,#3b82f6 60%,#60a5fa 100%); color:#fff; padding:18px 22px; display:flex; align-items:center; gap:12px; border-radius:16px 16px 0 0; }
        .prg-card__head .ico { width:38px; height:38px; border-radius:10px; background:rgba(255,255,255,.18); display:flex; align-items:center; justify-content:center; font-size:18px; flex-shrink:0; }
        .prg-card__title { font-size:17px; font-weight:700; line-height:1.2; }
        .prg-card__sub { font-size:12px; opacity:.85; }
        .prg-card__body { padding:20px 24px 20px; }
        /* filter rows: Attribute ... / Property ... */
        .prg-filter { display:grid; grid-template-columns:repeat(3,minmax(0,1fr)); gap:14px 18px; padding-bottom:16px; }
        .prg-filter + .prg-filter { padding-top:2px; }
        .prg-field { display:flex; flex-direction:column; gap:6px; min-width:0; }
        .prg-field > label { font-size:13px; font-weight:600; color:#334155; }
        html body .prg-card select:not([multiple]) { width:100% !important; height:38px !important; padding:0 10px !important; box-sizing:border-box;
            border:1.5px solid #cbd5e1 !important; border-radius:9px !important; font-size:13px !important; background:#fff !important; color:#0f172a !important; }
        html body .prg-card select:focus { border-color:#2563eb !important; box-shadow:0 0 0 3px rgba(37,99,235,.15) !important; outline:none; }
        html body .prg-card select option { background:#fff; color:#0f172a; }
        .prg-load { text-align:center; padding-bottom:18px; border-bottom:1px solid #f1f5f9; }
        html body .prg-card input[id$="btnLoad"] { width:auto !important; min-width:110px; height:36px !important; padding:0 22px !important; border:none !important; border-radius:8px !important;
            background:linear-gradient(135deg,#1d4ed8 0%,#2563eb 100%) !important; color:#fff !important; font-size:13px !important; font-weight:600; cursor:pointer; line-height:normal !important; }
        /* dual list: Items  ⇄  Selected Items */
        .prg-lists { display:grid; grid-template-columns:minmax(0,1fr) 64px minmax(0,1fr); gap:14px; align-items:stretch; padding-top:18px; }
        .prg-list__hd { margin-bottom:8px; }
        .prg-list__hd, .prg-list__hd span { font-size:12px; font-weight:700; letter-spacing:.04em; text-transform:uppercase; color:#1e3a8a; }
        html body .prg-card .prg-list select { width:100% !important; height:300px !important; padding:6px !important; box-sizing:border-box;
            border:1.5px solid #cbd5e1 !important; border-radius:10px !important; background:#fff !important; color:#0f172a !important; font-size:13px !important; }
        html body .prg-card .prg-list select option { padding:4px 8px; }
        .prg-move { display:flex; flex-direction:column; align-items:center; justify-content:center; gap:14px; }
        .prg-move input[type="image"] { width:40px; height:40px; padding:8px; box-sizing:border-box; border:1.5px solid #bfdbfe; border-radius:10px; background:#eff6ff; cursor:pointer; }
        .prg-move input[type="image"]:hover { background:#dbeafe; border-color:#3b82f6; }
        /* new value row */
        .prg-newval { display:flex; align-items:center; gap:12px; flex-wrap:wrap; margin-top:18px; padding:14px 16px; border:1px solid #dbeafe; border-radius:12px; background:#f8fbff; }
        .prg-newval span[id$="lblAttributeValue"] { font-size:13px; font-weight:700; color:#1e3a8a; }
        html body .prg-newval select:not([multiple]) { width:274px !important; }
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
        @media (max-width:640px) { .prg-filter { grid-template-columns:1fr; } .prg-lists { grid-template-columns:1fr; } .prg-move { flex-direction:row; } }
    </style>

<%--<asp:ScriptReference Path="../Js/ideavalidation.js">
<asp:ScriptReference Path="../Js/UsrCtrl.js">--%>
<asp:ScriptManager id="ScriptManager1" runat="server">
</asp:ScriptManager>
<asp:UpdatePanel id="UpdatePanel1" runat="server" UpdateMode="Conditional">
<contenttemplate>
<asp:HiddenField id="HiddendrpPropertygroup" runat="server"></asp:HiddenField> <asp:HiddenField id="HiddendrpPropertyValue" runat="server"></asp:HiddenField>
<div class="prg-wrap">
<div class="prg-card">
    <div class="prg-card__head">
        <div class="ico">&#127991;</div>
        <div>
            <div class="prg-card__title">Attribute Re-Grouping</div>
            <div class="prg-card__sub">Move items to a new attribute value</div>
        </div>
    </div>
    <div class="prg-card__body">
        <div class="prg-filter">
            <div class="prg-field">
                <label>Attribute Groups</label>
                <asp:DropDownList id="cboAttributeGroups" tabIndex=1 runat="server" AutoPostBack="True" CssClass="txtbox" Width="100"></asp:DropDownList>
            </div>
            <div class="prg-field">
                <label>Attribute</label>
                <asp:UpdatePanel id="pnlAttributes" runat="server" UpdateMode="Conditional"><ContentTemplate>
<asp:DropDownList id="cboAttribute" runat="server" AutoPostBack="True" CssClass="txtbox" Width="100" TabIndex="2">
<asp:ListItem Value="-1" Text="Select"></asp:ListItem>
</asp:DropDownList>
</ContentTemplate>
<Triggers>
<asp:AsyncPostBackTrigger ControlID="cboAttributeGroups" EventName="SelectedIndexChanged"></asp:AsyncPostBackTrigger>
</Triggers>
</asp:UpdatePanel>
            </div>
            <div class="prg-field">
                <label>Attribute Value</label>
                <asp:UpdatePanel id="pnlAttributeValues" runat="server" UpdateMode="Conditional"><ContentTemplate>
<asp:DropDownList id="cboAttributeValueFilter" runat="server" AutoPostBack="True"  CssClass="txtbox" Width="250" TabIndex="3">
<asp:ListItem Value="-1" Text="Select"></asp:ListItem>
</asp:DropDownList>
</ContentTemplate>
<Triggers>
<asp:AsyncPostBackTrigger ControlID="cboAttribute" EventName="SelectedIndexChanged"></asp:AsyncPostBackTrigger>
</Triggers>
</asp:UpdatePanel>
            </div>
        </div>
        <div class="prg-filter">
            <div class="prg-field">
                <label>Property Groups</label>
                <asp:DropDownList id="cboPropertyGroups" tabIndex=1 runat="server" AutoPostBack="True" CssClass="txtbox" Width="100"></asp:DropDownList>
            </div>
            <div class="prg-field">
                <label>Property</label>
                <asp:UpdatePanel id="pnlProperties" runat="server" UpdateMode="Conditional"><ContentTemplate>
<asp:DropDownList id="cboProperty" runat="server" AutoPostBack="True" CssClass="txtbox" Width="100" TabIndex="2">
<asp:ListItem Value="-1" Text="Select"></asp:ListItem>
</asp:DropDownList>
</ContentTemplate>
<Triggers>
<asp:AsyncPostBackTrigger ControlID="cboPropertyGroups" EventName="SelectedIndexChanged"></asp:AsyncPostBackTrigger>
</Triggers>
</asp:UpdatePanel>
            </div>
            <div class="prg-field">
                <label>Property Value</label>
                <asp:UpdatePanel id="pnlPropertyValues" runat="server" UpdateMode="Conditional"><ContentTemplate>
<asp:DropDownList id="cboPropertyValueFilter" runat="server" AutoPostBack="True"  CssClass="txtbox" Width="250" TabIndex="3">
<asp:ListItem Value="-1" Text="Select"></asp:ListItem>
</asp:DropDownList>
</ContentTemplate>
<Triggers>
<asp:AsyncPostBackTrigger ControlID="cboProperty" EventName="SelectedIndexChanged"></asp:AsyncPostBackTrigger>
</Triggers>
</asp:UpdatePanel>
            </div>
        </div>
        <div class="prg-load">
            <asp:Button id="btnLoad" tabIndex=4 runat="Server" Width="60" onClientClick="return bntLoad_Click();" cssclass="btn" text="Load"></asp:Button>
        </div>

        <div class="prg-lists">
            <!--left-->
            <div class="prg-list">
                <div class="prg-list__hd"><asp:Label id="lblItems" runat="server" Text="Items"></asp:Label></div>
                <asp:UpdatePanel id="pnlItems" runat="server" UpdateMode="Conditional"><ContentTemplate>
<asp:ListBox id="lstItems" tabIndex=5 runat="server" CssClass="listbox" SelectionMode="Multiple"></asp:ListBox>
</ContentTemplate>
<Triggers>
<asp:AsyncPostBackTrigger ControlID="btnLeft" EventName="Click"></asp:AsyncPostBackTrigger>
<asp:AsyncPostBackTrigger ControlID="btnRight" EventName="Click"></asp:AsyncPostBackTrigger>
<asp:AsyncPostBackTrigger ControlID="cboAttribute" EventName="SelectedIndexChanged"></asp:AsyncPostBackTrigger>
<asp:AsyncPostBackTrigger ControlID="cboAttributeValueFilter" EventName="SelectedIndexChanged"></asp:AsyncPostBackTrigger>
</Triggers>
</asp:UpdatePanel>
            </div>
            <!--end left--><!--middle-->
            <div class="prg-move">
<asp:ImageButton id="btnLeft" tabIndex=6 onClientClick = "return fnbtnLeft_Click();" onclick="btnLeft_Click" runat="server" ImageUrl="../images/arrow.jpg"></asp:ImageButton>
<asp:ImageButton id="btnRight" tabIndex=7 onClientClick = "return fnbtnRight_Click();"  runat="server" ImageUrl="../images/arrow1.jpg"></asp:ImageButton>
            </div>
            <!--endmiddle--><!--right-->
            <div class="prg-list">
                <div class="prg-list__hd"><asp:Label id="lblSelectedItems" runat="server" Text="Selected Items"></asp:Label></div>
                <asp:UpdatePanel id="pnlSelectedItems" runat="server" UpdateMode="Conditional"><ContentTemplate>
<asp:ListBox id="lstSelectedItems" runat="server" CssClass="listbox" SelectionMode="Multiple" TabIndex="8"></asp:ListBox>
</ContentTemplate>
<Triggers>
<asp:AsyncPostBackTrigger ControlID="btnLeft" EventName="Click"></asp:AsyncPostBackTrigger>
<asp:AsyncPostBackTrigger ControlID="btnRight" EventName="Click"></asp:AsyncPostBackTrigger>
<asp:AsyncPostBackTrigger ControlID="cboAttribute" EventName="SelectedIndexChanged"></asp:AsyncPostBackTrigger>
<asp:AsyncPostBackTrigger ControlID="cboAttributeValueFilter" EventName="SelectedIndexChanged"></asp:AsyncPostBackTrigger>
</Triggers>
</asp:UpdatePanel>
            </div>
            <!--end right-->
        </div>

        <div class="prg-newval">
            <asp:Label id="lblAttributeValue" runat="server" Text="New Attribute Value"></asp:Label>
            <asp:UpdatePanel id="pnlAttributeValue" runat="server" UpdateMode="Conditional"><ContentTemplate>
<asp:DropDownList id="cboAttributeValue" tabIndex=9 runat="server" CssClass="txtbox" Width="274">
<asp:ListItem Value="-1" Text="Select"></asp:ListItem>
</asp:DropDownList>
</ContentTemplate>
<Triggers>
<asp:AsyncPostBackTrigger ControlID="cboAttribute" EventName="SelectedIndexChanged"></asp:AsyncPostBackTrigger>
<asp:AsyncPostBackTrigger ControlID="cboAttributeValueFilter" EventName="SelectedIndexChanged"></asp:AsyncPostBackTrigger>
</Triggers>
</asp:UpdatePanel>
        </div>

        <div class="prg-progress">
<asp:UpdatePanel id="pnlProgressImage" runat="server" UpdateMode="Conditional"><ContentTemplate>
<asp:UpdateProgress id="udpMsg" runat="server"><ProgressTemplate>
<IMG src="../images/Progress.gif" />&nbsp;
</ProgressTemplate>
</asp:UpdateProgress>
</ContentTemplate>
</asp:UpdatePanel>
        </div>

        <div class="hiddencol" style="text-align:center;">
<usrctrl:AMDVC id="AMDVC" runat="server"></usrctrl:AMDVC>
        </div>

        <div class="prg-actions">
<TABLE cellSpacing=0 cellPadding=0 align=center border=0><TBODY><TR><TD><asp:Button id="btnUpdate" tabIndex=10 runat="server" cssclass="btn" Text="Update" onclientClick="return btnUpdate_Click();" width="55"></asp:Button></TD><TD><asp:Button id="btnUpdateReset" tabIndex=11 runat="server" cssclass="btn" Text="Reset" width="55" onClientlick="return btnUpdateReset_Click();"></asp:Button></TD></TR></TBODY></TABLE>
        </div>
        <div class="prg-msg">
<asp:Label id="lblErrorMsg" runat="server" cssclass="error_msg"></asp:Label>
        </div>
    </div>
</div>
</div>
</contenttemplate>
</asp:UpdatePanel>
<usrctrl:Color id="GridColor" runat="server"></usrctrl:Color>
<br/>
</asp:Content>
