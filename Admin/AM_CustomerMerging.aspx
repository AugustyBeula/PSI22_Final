<%@ Page Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false" CodeFile="AM_CustomerMerging.aspx.vb" Inherits="Admin_AM_CustomerMerging" title="Customer Merging" %>
<%@ Register TagPrefix="usrctrl" TagName="Color" Src="~/Usr_Ctrl/FocusColoring.ascx"  %>
<%@ Register TagPrefix="usrctrl" TagName="SearchList" Src="~/Usr_Ctrl/UsrCtrl_SearchListVer2.ascx"  %>
<%@ Register TagPrefix="usrctrl" TagName="GRIDSOR" Src="~/Usr_Ctrl/IdeaGrid_Purchase.ascx"  %>
<%@ Register TagPrefix="usrctrl" TagName="GRIDDES" Src="~/Usr_Ctrl/IdeaGrid_Sales.ascx"  %>
<%@ Register TagPrefix="usrctrl" TagName="AMDVC"	Src="~/Usr_Ctrl/usrctrl_GENAMDVC_RightsVer2.ascx"  %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
<br />
<asp:ScriptManager id="ScriptManager1" runat="server" AsyncPostBackTimeOut="300">
    <services>
        <asp:ServiceReference Path="~\WebService\CustomerMergingService.asmx"></asp:ServiceReference>
        <asp:ServiceReference Path="~\WebService\SearchList.asmx"></asp:ServiceReference>
</services>
</asp:ScriptManager>

<script language='javascript' src="../js/ideavalidation.js" ></script>
<script language='javascript' src="../js/calendar.js"></script>
<script language='javascript' src="../js/calendar-en.js"></script>
<script language='javascript' src="../js/calendar-setup.js"></script>
<script language='javascript' src="../js/CustomerMerging.js?v=1"></script>
<script language='javascript' src="../js/UsrCtrl.js"></script>

    <style type="text/css">
        /* ── Modern redesign for Customer Merging (card style; layout only, grids & controls unchanged) ── */
        .mrg-wrap { display:flex; justify-content:center; padding:24px 16px; font-family:'Segoe UI',system-ui,-apple-system,sans-serif; }
        .mrg-card { width:100%; max-width:1000px; background:#fff; border:1px solid #e5e7eb; border-radius:16px; box-shadow:0 12px 34px rgba(2,6,23,.12); color-scheme:light; }
        .mrg-card__head { background:linear-gradient(135deg,#2563eb 0%,#3b82f6 60%,#60a5fa 100%); color:#fff; padding:18px 22px; display:flex; align-items:center; gap:12px; border-radius:16px 16px 0 0; }
        .mrg-card__head .ico { width:38px; height:38px; border-radius:10px; background:rgba(255,255,255,.18); display:flex; align-items:center; justify-content:center; font-size:18px; flex-shrink:0; }
        .mrg-card__title { font-size:17px; font-weight:700; line-height:1.2; }
        .mrg-card__sub { font-size:12px; opacity:.85; }
        .mrg-card__body { padding:20px 24px 20px; }
        .mrg-sec { border:1px solid #e5e7eb; border-radius:12px; margin-bottom:16px; overflow-x:auto; }
        .mrg-sec__hd { display:flex; align-items:center; gap:8px; padding:9px 14px; font-size:12px; font-weight:700; letter-spacing:.04em; text-transform:uppercase; color:#1e3a8a;
            background:#eff6ff; border-bottom:1px solid #dbeafe; border-radius:12px 12px 0 0; }
        .mrg-sec__hd .dot { width:6px; height:6px; border-radius:50%; background:#2563eb; display:inline-block; }
        .mrg-sec__bd { padding:14px; text-align:center; }
        .mrg-sec__bd > table, .mrg-sec__bd > div { margin:0 auto; }
        /* Merge / Clear / Exit */
        .mrg-actions { margin-top:4px; padding-top:16px; border-top:1px solid #e5e7eb; }
        .mrg-actions table { width:auto !important; margin:0 auto !important; }
        .mrg-actions td { padding:0 4px !important; height:auto !important; }
        html body .mrg-actions input.btn { width:auto !important; min-width:96px; height:34px !important; padding:0 18px !important; border-radius:8px !important;
            font-size:13px !important; font-weight:600; cursor:pointer; line-height:normal !important; }
        html body .mrg-actions input[id$="btnMerge"] { background:linear-gradient(135deg,#15803d 0%,#16a34a 100%) !important; color:#fff !important; border:none !important; }
        html body .mrg-actions input[id$="btnClear"] { background:#fff !important; color:#1d4ed8 !important; border:1.5px solid #93c5fd !important; }
        html body .mrg-actions input[id$="btnExit"] { background:#64748b !important; color:#fff !important; border:none !important; }
        .mrg-progress { text-align:center; padding-top:8px; }
        /* message + error list */
        .mrg-msg { padding-top:10px; text-align:center; }
        .mrg-msg .error_msg:not(:empty) { display:inline-block; padding:4px 12px !important; border-radius:999px; font-size:12px; }
        html body .mrg-msg table[id$="gvwErrMsg"] { width:100% !important; max-width:900px; margin:8px auto 0; border-collapse:separate !important; border-spacing:0; border:1px solid #e5e7eb !important; border-radius:10px; overflow:hidden; font-size:12px; }
        html body .mrg-msg table[id$="gvwErrMsg"] th { background:#eff6ff !important; color:#1e3a8a !important; padding:7px 8px; border:0 !important; border-bottom:1px solid #bfdbfe !important; font-weight:700; }
        html body .mrg-msg table[id$="gvwErrMsg"] td { padding:6px 8px; border:0 !important; border-bottom:1px solid #eef2f7 !important; }
        .error_msg:empty, .alert_msg:empty, .msg_Green:empty { display:none !important; }
    </style>

<asp:UpdatePanel id="pnlCustomerMerging" runat="server" ChildrenAsTriggers="False" UpdateMode="Conditional">
<contenttemplate>
    <asp:HiddenField id="hid_Cursor" runat="server"></asp:HiddenField>
    <asp:HiddenField id="hid_GridFormat" runat="server"></asp:HiddenField>
    <asp:HiddenField id="hid_SessClear" runat="server"></asp:HiddenField>
    <asp:HiddenField id="hid_SessValidate" runat="server"></asp:HiddenField>
    <asp:HiddenField ID="hidGID" runat="Server"></asp:HiddenField>
    <div class="mrg-wrap">
        <div class="mrg-card">
            <div class="mrg-card__head">
                <div class="ico">&#128101;</div>
                <div>
                    <div class="mrg-card__title">Customer Merging</div>
                    <div class="mrg-card__sub">Merge source customers into a destination customer</div>
                </div>
            </div>
            <div class="mrg-card__body">
                <div class="mrg-sec">
                    <div class="mrg-sec__hd"><span class="dot"></span>Source</div>
                    <div class="mrg-sec__bd">
                        <usrctrl:GRIDSOR ID="THIRDLEVEL" runat="server" />
                    </div>
                </div>
                <div class="mrg-sec">
                    <div class="mrg-sec__hd"><span class="dot"></span>Destination</div>
                    <div class="mrg-sec__bd">
                        <usrctrl:GRIDDES ID="FOURTHLEVEL" runat="server" />
                    </div>
                </div>

                <div class="mrg-actions">
                    <asp:UpdatePanel id="pnlBtn" runat="server" UpdateMode="Conditional">
                        <ContentTemplate>
                            <TABLE cellSpacing="0" cellPadding="0" align="center" border="0">
                                <tbody>
                                    <tr>
                                        <td>
                                            <asp:Button id="btnMerge" tabIndex=101 runat="server" onclientClick="fnClientValidate();" Text="Merge" CssClass="btn" Width="60"></asp:Button>
                                        </td>
                                        <td>
                                            <asp:Button id="btnClear" tabIndex=102 onclick="btnClear_Click" runat="server" Text="Clear" CssClass="btn" Width="60"></asp:Button>
                                        </td>
                                        <td>
                                            <asp:Button id="btnExit" tabIndex=104 onclick="btnExit_Click" runat="server" Text="Exit" CssClass="btn" Width="60"></asp:Button>
                                        </td>
                                    </tr>
                                </tbody>
                            </TABLE>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </div>

                <div class="mrg-progress">
                    <asp:UpdatePanel id="pnlProgressImage" runat="server" UpdateMode="Conditional">
                        <ContentTemplate>
                            <asp:UpdateProgress id="udpMsg" runat="server">
                            <ProgressTemplate>
                            <IMG src="../images/Progress.gif" />&nbsp;
                            </ProgressTemplate>
                            </asp:UpdateProgress>
                        </ContentTemplate>
                        <Triggers>
                        <asp:AsyncPostBackTrigger ControlID="hid_SessValidate" EventName="ValueChanged"></asp:AsyncPostBackTrigger>
                        </Triggers>
                    </asp:UpdatePanel>
                </div>

                <div class="mrg-msg">
                    <asp:UpdatePanel id="pnlErrMsg" runat="server" UpdateMode="Conditional">
                        <ContentTemplate>
                            <asp:Label id="lblErrMsg" runat="server" cssclass="error_msg"></asp:Label>
<asp:GridView id="gvwErrMsg" runat="server" Width="700px" AutoGenerateColumns="False">
<RowStyle CssClass="grd_content"></RowStyle>
<Columns>
<asp:BoundField DataField="TransactionID" HeaderText="Transaction"></asp:BoundField>
<asp:BoundField DataField="Field" HeaderText="Field"></asp:BoundField>
<asp:BoundField DataField="No" HeaderText="No"></asp:BoundField>
<asp:BoundField DataField="Date" HeaderText="Date"></asp:BoundField>
<asp:BoundField DataField="BranchID" HeaderText="Branch"></asp:BoundField>
<asp:BoundField DataField="VoucherType" HeaderText="Voucher Type"></asp:BoundField>
<asp:BoundField DataField="Description" HeaderText="Description"></asp:BoundField>
<asp:BoundField DataField="YEAR" HeaderText="Year"></asp:BoundField>
</Columns>
<HeaderStyle CssClass="grd_head"></HeaderStyle>
<AlternatingRowStyle CssClass="grd_altcolrs"></AlternatingRowStyle>
</asp:GridView>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </div>

                <div class="hiddencol">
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
