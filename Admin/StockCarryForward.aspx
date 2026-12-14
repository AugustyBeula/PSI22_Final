<%@ Page Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false"
    CodeFile="StockCarryForward.aspx.vb" Inherits="Admin_StockCarryForward" Title="Stock Carry Forward" %>

<%@ Register TagPrefix="usrctrl" TagName="AMDVC" Src="~/Usr_Ctrl/usrctrl_GENAMDVC_RightsVer2.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="Color" Src="~/Usr_Ctrl/FocusColoring.ascx" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <br />

    <script language='javascript' src="../js/ideavalidation.js"></script>

    <script language='javascript' src="../js/calendar.js"></script>

    <script language='javascript' src="../js/calendar-en.js"></script>

    <script language='javascript' src="../js/calendar-setup.js"></script>

    <script language='javascript' src="../js/StockcarryForward.js"></script>

    <script language='javascript' src="../js/UsrCtrl.js"></script>

    <style type="text/css">
        /* ── Modern redesign for Stock - Carry Forward (card style like Change Financial Year; layout only) ── */
        .scf-wrap { display:flex; justify-content:center; padding:28px 16px; font-family:'Segoe UI',system-ui,-apple-system,sans-serif; }
        .scf-card { width:100%; max-width:520px; background:#fff; border:1px solid #e5e7eb; border-radius:16px; box-shadow:0 12px 34px rgba(2,6,23,.12); color-scheme:light; }
        .scf-card__head { background:linear-gradient(135deg,#2563eb 0%,#3b82f6 60%,#60a5fa 100%); color:#fff; padding:18px 22px; display:flex; align-items:center; gap:12px; border-radius:16px 16px 0 0; }
        .scf-card__head .ico { width:38px; height:38px; border-radius:10px; background:rgba(255,255,255,.18); display:flex; align-items:center; justify-content:center; font-size:18px; flex-shrink:0; }
        .scf-card__title { font-size:17px; font-weight:700; line-height:1.2; }
        .scf-card__sub { font-size:12px; opacity:.85; }
        .scf-card__body { padding:22px 24px 20px; }
        .scf-row { display:grid; grid-template-columns:140px 1fr; align-items:center; gap:12px; padding:9px 0; border-bottom:1px solid #f1f5f9; }
        .scf-row > label, .scf-row > .scf-lbl, .scf-row > .scf-lbl span { font-size:13px; font-weight:600; color:#334155; }
        .scf-row--chk { border-bottom:0; }
        .scf-row--chk label { font-size:13px; font-weight:600; color:#334155; margin-left:6px; cursor:pointer; }
        .scf-row--chk input[type="checkbox"] { width:16px; height:16px; accent-color:#2563eb; vertical-align:middle; cursor:pointer; }
        html body .scf-card .scf-card__body select {
            width:100% !important; height:38px !important; padding:0 10px !important; box-sizing:border-box;
            border:1.5px solid #cbd5e1 !important; border-radius:9px !important; font-size:13px !important;
            background:#fff !important; color:#0f172a !important; }
        html body .scf-card .scf-card__body select:focus { border-color:#2563eb !important; box-shadow:0 0 0 3px rgba(37,99,235,.15) !important; outline:none; }
        html body .scf-card .scf-card__body select option { background:#fff !important; color:#0f172a !important; }
        .scf-msg { text-align:center; padding-top:10px; }
        .scf-msg .error_msg:not(:empty) { display:inline-block; padding:4px 12px !important; border-radius:999px; font-size:12px; }
        .scf-progress { text-align:center; padding:8px 0 0; }
        .scf-progress .error_msg { font-size:13px; font-weight:600; color:#2563eb !important; }
        .scf-progress img { vertical-align:middle; margin-left:6px; }
        .scf-actions { margin-top:12px; padding-top:18px; border-top:1px solid #e5e7eb; }
        .scf-actions table { width:auto !important; margin:0 auto !important; }
        .scf-actions td { padding:0 4px !important; }
        html body .scf-actions input.btn { width:auto !important; min-width:96px; height:34px !important; padding:0 18px !important; border-radius:8px !important;
            font-size:13px !important; font-weight:600; cursor:pointer; line-height:normal !important; }
        html body .scf-actions input[id$="btnCarryForward"] { min-width:140px; background:linear-gradient(135deg,#15803d 0%,#16a34a 100%) !important; color:#fff !important; border:none !important; }
        html body .scf-actions input[id$="btnCarryForward"]:hover { background:linear-gradient(135deg,#166534 0%,#15803d 100%) !important; }
        html body .scf-actions input[id$="btnClear"] { background:#fff !important; color:#1d4ed8 !important; border:1.5px solid #93c5fd !important; }
        .error_msg:empty, .alert_msg:empty, .msg_Green:empty { display:none !important; }
    </style>

    <asp:ScriptManager ID="ScriptManager1" runat="server" AsyncPostBackTimeout="360000">
    </asp:ScriptManager>
    <div class="scf-wrap">
        <div class="scf-card">
            <div class="scf-card__head">
                <div class="ico">&#128230;</div>
                <div>
                    <div class="scf-card__title">Stock - Carry Forward</div>
                    <div class="scf-card__sub">Carry closing stock forward to the next financial year</div>
                </div>
            </div>
            <div class="scf-card__body">
                <asp:UpdatePanel ID="UpdatePanelCtrl" runat="server" UpdateMode="Conditional">
                    <ContentTemplate>
                        <div class="scf-row">
                            <label>From Year</label>
                            <asp:DropDownList ID="cboFinYear" TabIndex="1" runat="server" Width="170" CssClass="txtbox"
                                AutoPostBack="True">
                            </asp:DropDownList>
                        </div>
                        <div class="scf-row">
                            <label>Carry Forward</label>
                            <asp:DropDownList ID="cboCarryForwardType" TabIndex="2" runat="server" Width="170"
                                CssClass="txtbox" AutoPostBack="True">
                                <asp:ListItem Value="1">To Next Year Only</asp:ListItem>
                                <asp:ListItem Value="2">To All Succeeding Years</asp:ListItem>
                            </asp:DropDownList>
                        </div>
                        <div class="scf-row scf-row--chk">
                            <span></span>
                            <div><asp:CheckBox ID="chkBranch" TabIndex="14" onclick="fn_ChkBranch()" runat="server" CssClass="lbl_chk" Text="Is Branch"></asp:CheckBox></div>
                        </div>
                        <div class="scf-row">
                            <div class="scf-lbl"><asp:Label ID="lblBranch" runat="server" Text="Branch" ></asp:Label></div>
                            <asp:DropDownList ID="cboBranch" TabIndex="5" runat="server" Width="170" CssClass="txtbox"
                                AutoPostBack="True">
                            </asp:DropDownList>
                        </div>
                        <div class="scf-msg">
                            <asp:Label ID="lblErrorMsg" runat="server" CssClass="error_msg"></asp:Label>
                        </div>
                    </ContentTemplate>
                    <Triggers>
                        <asp:AsyncPostBackTrigger ControlID="btnCarryForward" EventName="Click"></asp:AsyncPostBackTrigger>
                        <asp:AsyncPostBackTrigger ControlID="btnClear" EventName="Click"></asp:AsyncPostBackTrigger>
                    </Triggers>
                </asp:UpdatePanel>

                <div class="scf-progress">
                    <asp:UpdatePanel ID="pnlProgressImage" runat="server" UpdateMode="Conditional">
                        <ContentTemplate>
                            <asp:UpdateProgress ID="udpMsg" runat="server">
                                <ProgressTemplate>
                                    <span class="error_msg">Carry Forward inprogress...</span><img src="../images/Progress.gif" />&nbsp;
                                </ProgressTemplate>
                            </asp:UpdateProgress>
                        </ContentTemplate>
                        <Triggers>
                            <asp:AsyncPostBackTrigger ControlID="btnCarryForward" EventName="Click"></asp:AsyncPostBackTrigger>
                        </Triggers>
                    </asp:UpdatePanel>
                </div>

                <div class="scf-actions">
                    <asp:UpdatePanel ID="pnlBtnCtrl" runat="server" UpdateMode="Conditional">
                        <ContentTemplate>
                            <table cellspacing="0" cellpadding="0" align="center" border="0">
                                <tbody>
                                    <tr>
                                        <td>
                                            <asp:Button ID="btnCarryForward" TabIndex="3" runat="Server" CssClass="btn" Text="Carry Forward"
                                                OnClientClick="return fnFinvalidate();" Width="100"></asp:Button>
                                        </td>
                                        <td>
                                            <asp:Button ID="btnClear" TabIndex="4" runat="Server" CssClass="btn" Text="Clear"
                                                Width="50"></asp:Button>
                                        </td>
                                    </tr>
                                </tbody>
                            </table>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </div>

                <div class="hiddencol">
                    <usrctrl:AMDVC ID="AMDVC" runat="server"></usrctrl:AMDVC>
                </div>
            </div>
        </div>
    </div>
    <br />
    <usrctrl:Color ID="GridColor" runat="server"></usrctrl:Color>
</asp:Content>
