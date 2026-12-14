<%@ Page Language="VB" MasterPageFile="~/General/MasterPage.master" AutoEventWireup="false"
    CodeFile="VasoolSettings.aspx.vb" Inherits="Admin_VasoolSettings" Title="Vasool Settings" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <script type="text/javascript">
//        function fnResultyes()
//        {
//
//            var confirm_value = document.getElementById("IdeatecMaster_ContentPlaceHolder1_Hid_Confirm");
//           confirm_value.value="1";
//
//
//        }
//            function fnResultNo()
//        {
//
//            var confirm_value = document.getElementById("IdeatecMaster_ContentPlaceHolder1_Hid_Confirm");
//           confirm_value.value="0";
//
//        }
         function fnResult()
         {

          var hidFlag = document.getElementById("IdeatecMaster_ContentPlaceHolder1_hidFlag");
         if  ($get("IdeatecMaster_ContentPlaceHolder1_DSC_FileUpload").value.length > 0 && ( hidFlag.value=="1"))
         {
            var confirm_value = document.getElementById("IdeatecMaster_ContentPlaceHolder1_Hid_Confirm");
            if(confirm('Are you sure you want to Upload File?') == true)
           {
             confirm_value.value="1";
             document.getElementById('<%=btn_save.ClientID%>').click();
           }
           else
           {
            confirm_value.value="0";
            document.getElementById('<%=btn_save.ClientID%>').click();
            }
         }
         }

    </script>
<%--<style type="text/css" >
.dxwgvFocusedRow {
            background: transparent none;
            color: black;
        }
        .dxwgvCommandColumn a {
            color: #1b3f91 !important;
        }
        .modalBackground {
            z-index: 6000 !important;
            top: 0px;
            left: 0px;
            background-color: #000;
            filter: alpha(opacity=60);
            -moz-opacity: 0.6;
          opacity: 0.6;

}

.modalPopup
{
      background-color:#ffffdd;
      border-width:3px;
      border-style:solid;
      border-color:Gray;
      padding:5px;
      width: 300px;
      height:300px;
}
</style>--%>
    <style type="text/css">
        /* ── Modern redesign for Vasool Settings (card style; layout only, all controls unchanged) ── */
        .vss-wrap { display:flex; justify-content:center; padding:28px 16px; font-family:'Segoe UI',system-ui,-apple-system,sans-serif; }
        .vss-card { width:100%; max-width:540px; background:#fff; border:1px solid #e5e7eb; border-radius:16px; box-shadow:0 12px 34px rgba(2,6,23,.12); color-scheme:light; }
        .vss-card__head { background:linear-gradient(135deg,#2563eb 0%,#3b82f6 60%,#60a5fa 100%); color:#fff; padding:18px 22px; display:flex; align-items:center; gap:12px; border-radius:16px 16px 0 0; }
        .vss-card__head .ico { width:38px; height:38px; border-radius:10px; background:rgba(255,255,255,.18); display:flex; align-items:center; justify-content:center; font-size:18px; flex-shrink:0; }
        .vss-card__title { font-size:17px; font-weight:700; line-height:1.2; }
        .vss-card__sub { font-size:12px; opacity:.85; }
        .vss-card__body { padding:20px 24px 20px; }
        .vss-row { display:grid; grid-template-columns:140px 1fr; align-items:center; gap:12px; padding:10px 0; border-bottom:1px solid #f1f5f9; }
        .vss-row span[id$="lbl_dscupload"], .vss-row span[id$="lbl_viewCert"] { width:auto !important; font-size:13px; font-weight:600; color:#334155; }
        html body .vss-card input[type="file"] { width:100% !important; box-sizing:border-box; padding:6px 8px; border:1.5px dashed #93c5fd; border-radius:9px; background:#f8fbff; font-size:12px; color:#0f172a; cursor:pointer; }
        html body .vss-card input[type="file"]::file-selector-button { margin-right:10px; padding:5px 12px; border:none; border-radius:6px; background:#2563eb; color:#fff; font-weight:600; cursor:pointer; }
        html body .vss-card a[id$="lnk_ViewCert"] { width:auto !important; color:#1d4ed8 !important; font-size:13px; font-weight:600; word-break:break-all; }
        .vss-sec { margin-top:16px; border:1px solid #e5e7eb; border-radius:12px; overflow:hidden; }
        .vss-sec__hd { display:flex; align-items:center; gap:8px; padding:9px 14px; font-size:12px; font-weight:700; letter-spacing:.04em; text-transform:uppercase; color:#1e3a8a; background:#eff6ff; border-bottom:1px solid #dbeafe; }
        .vss-sec__hd .dot { width:6px; height:6px; border-radius:50%; background:#2563eb; display:inline-block; }
        .vss-sec__bd { padding:12px 18px; display:flex; flex-direction:column; gap:10px; }
        .vss-sec__bd label { font-size:13px; font-weight:600; color:#334155; margin-left:6px; cursor:pointer; }
        .vss-sec__bd input[type="checkbox"] { width:16px; height:16px; accent-color:#2563eb; vertical-align:middle; cursor:pointer; }
        .vss-actions { margin-top:18px; padding-top:16px; border-top:1px solid #e5e7eb; display:flex; justify-content:center; gap:8px; }
        html body .vss-actions input.btn { width:auto !important; min-width:96px; height:34px !important; padding:0 18px !important; border-radius:8px !important;
            font-size:13px !important; font-weight:600; cursor:pointer; line-height:normal !important; }
        html body .vss-actions input[id$="btn_Save"] { background:linear-gradient(135deg,#15803d 0%,#16a34a 100%) !important; color:#fff !important; border:none !important; }
        html body .vss-actions input[id$="btn_reset"] { background:#fff !important; color:#1d4ed8 !important; border:1.5px solid #93c5fd !important; }
        .vss-msg { text-align:center; padding-top:10px; }
        .vss-msg span:empty { display:none; }
    </style>
    <br />
    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
     <asp:HiddenField ID="hidFlag" runat="server" />
    <asp:HiddenField ID="Hid_Confirm" runat="server" />
    <div class="vss-wrap">
        <div class="vss-card">
            <div class="vss-card__head">
                <div class="ico">&#9881;</div>
                <div>
                    <div class="vss-card__title">Vasool Settings</div>
                    <div class="vss-card__sub">DSC certificate and ledger statement settings</div>
                </div>
            </div>
            <div class="vss-card__body">
                <div class="vss-row">
                    <asp:Label ID="lbl_dscupload" runat="server" Text="DSC File Upload" Width="100"></asp:Label>
                    <asp:FileUpload ID="DSC_FileUpload" runat="server" Width="250" />
                </div>
                <div class="vss-row">
                    <asp:Label ID="lbl_viewCert" runat="server" Text="Certificate" Width="100"></asp:Label>
                    <div><asp:LinkButton ID="lnk_ViewCert" runat="server" Width="250" /></div>
                </div>

                <div class="vss-sec">
                    <div class="vss-sec__hd"><span class="dot"></span>Ledger Statement Generation Settings</div>
                    <div class="vss-sec__bd">
                        <div class="lbl_chk"><asp:CheckBox ID="chk_narration" runat="server" Text="Show Narration" /></div>
                        <div class="lbl_chk"><asp:CheckBox ID="chk_DetBreakup" runat="server" Text="Show as per details breakup" /></div>
                    </div>
                </div>

                <div class="vss-actions">
                    <asp:Button ID="btn_Save" runat="server" Text="Save" CssClass="btn"  OnClientClick="fnResult()"  UseSubmitBehavior= "false" CausesValidation="false"    />
                    <asp:Button ID="btn_reset" runat="server" Text="Clear" CssClass="btn" />
                </div>
                <div class="vss-msg">
                    <asp:Label ID="lbl_errmsg" runat="server" ForeColor="Red" CssClass="lbl" Font-Bold="true" ></asp:Label>
                </div>
            </div>
        </div>
    </div>
    <br />
<%--    <ajaxToolkit:ModalPopupExtender TargetControlID="btnshow" ID="mpe" BehaviorID= "mpe"
        runat="server"   BackgroundCssClass="modalBackground"
        PopupControlID="pnlpopup" CancelControlID="btn_No">
    </ajaxToolkit:ModalPopupExtender>
    <asp:Button ID="btnshow" runat="server"  Style="display: none" />
    <asp:Panel ID="pnlpopup" runat="server" Style="display: none" class="bor_table">
        <table   align="center" width="400" height="100" cellpadding="0" cellspacing="0">
            <tr>
                <td align="center" class="head">
                    <asp:Label ID="Lbl_Confirmatiom" runat="server" Text="Confirmation" ></asp:Label>
                </td>
            </tr>
            <tr>
                <td align="center">
                    <asp:Label ID="lnk_ask" runat="server" CssClass="lbl"  Text="Are You sure to upload New Certificate?"></asp:Label>
                </td>
            </tr>
            <tr>
                <td  align="center">
                    <table align="center">
                        <tr>
                            <td>
                                <asp:Button ID="btn_Yes" runat="server" Width="60"  Text="Yes" TabIndex="15" CssClass="btn" OnClientClick="fnResultyes();" />
                            </td><td>
                            <asp:Button ID="btn_No" runat="server"  Width="60" Text="No" TabIndex="15" CssClass="btn" OnClientClick="fnResultNo();"/>
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
        </table>
    </asp:Panel>--%>
</asp:Content>
