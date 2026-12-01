<%@ Page Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false" CodeFile="TN_FA_CarryForward.aspx.vb" Inherits="FA_TN_FA_CarryForward" title="FA - Carry Forward" %>
<%@ Register TagPrefix="usrctrl" TagName="AMDVC" Src="~/Usr_Ctrl/usrctrl_GENAMDVC_RightsVer2.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="Color" Src="~/Usr_Ctrl/FocusColoring.ascx"  %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <br />
<script language='javascript' src="../js/ideavalidation.js"></script>
<script language='javascript' src="../js/calendar.js"></script>
<script language='javascript' src="../js/calendar-en.js"></script>
<script language='javascript' src="../js/calendar-setup.js"></script>
<script language='javascript' src="../js/CarryForward.js"></script>
<script language='javascript' src="../js/UsrCtrl.js"></script>
<asp:ScriptManager ID="ScriptManager1" runat="server" 
    AsyncPostBackTimeout="360000" >
</asp:ScriptManager>
<table border="0" cellspacing="0" cellpadding="0" width="500" class="bor_table" align="center">
<tr>
<td class="head">FA - Carry Forward</td>
</tr>
<tr>
<td height="20"></td>
</tr>
<tr>
<td>
<asp:UpdatePanel id="UpdatePanelCtrl" runat="server" updatemode="Conditional">
<ContentTemplate>
<TABLE cellSpacing=0 cellPadding=0 width=500 border=0><TBODY><TR><TD class="lbl">From Year</TD><TD><asp:DropDownList id="cboFinYear" tabIndex=1 runat="server" width="170" CssClass="txtbox" AutoPostBack="True"></asp:DropDownList></TD></TR><TR><TD colSpan=2 height=5></TD></TR><TR><TD class="lbl">Carry Forward</TD><TD><asp:DropDownList id="cboCarryForwardType" tabIndex=2 runat="server" width="170" CssClass="txtbox" AutoPostBack="True"><asp:ListItem Value="1">To Next Year Only</asp:ListItem>
<asp:ListItem Value="2">To All Succeeding Years</asp:ListItem>
</asp:DropDownList> </TD></TR><TR><TD height=5></TD></TR><TR><TD align=center colSpan=2><asp:Label id="lblErrorMsg" runat="server" cssClass="error_msg"></asp:Label> </TD></TR></TBODY></TABLE>
</ContentTemplate>
<triggers>
<asp:AsyncPostBackTrigger ControlID="btnCarryForward" EventName="Click"></asp:AsyncPostBackTrigger>
<asp:AsyncPostBackTrigger ControlID="btnClear" EventName="Click"></asp:AsyncPostBackTrigger>
</triggers>
</asp:UpdatePanel> 
</td>
</tr>
<tr>
<td align="center" colspan="2">
    <asp:UpdatePanel id="pnlProgressImage" runat="server" UpdateMode="Conditional">
    <ContentTemplate>
        <asp:UpdateProgress id="udpMsg" runat="server">
        <ProgressTemplate>
            <span class="error_msg">Carry Forward inprogress...</span><IMG src="../images/Progress.gif" />&nbsp;
        </ProgressTemplate>
</asp:UpdateProgress> 
</ContentTemplate>
<Triggers>
<asp:AsyncPostBackTrigger ControlID="btnCarryForward" EventName="Click"></asp:AsyncPostBackTrigger>
</Triggers></asp:UpdatePanel> 
</tr>
<tr>
<td height="10"></td>
</tr>
<tr>
<td>
<asp:UpdatePanel id="pnlBtnCtrl" runat="server" updatemode="Conditional">
<ContentTemplate>
<TABLE cellSpacing=0 cellPadding=0 width=160 align=center border=0><TBODY><TR><TD><asp:Button id="btnCarryForward" tabIndex=3 runat="Server" cssClass="btn" text="Carry Forward" onclientclick="return fnFinvalidate();" width="100"></asp:Button></TD><TD><asp:Button id="btnClear" tabIndex=4 runat="Server" cssClass="btn" text="Clear" width="50"></asp:Button></TD></TR></TBODY></TABLE>
 </ContentTemplate>
 </asp:UpdatePanel>
</td>
</tr>
<tr>
<td class="hiddencol" height="15"><usrctrl:AMDVC id="AMDVC" runat="server"></usrctrl:AMDVC></td>
</tr>
<tr>
<td height="15"></td>
</tr>
</table>
<br />
 <usrctrl:Color id="GridColor" runat="server"></usrctrl:Color>
</asp:Content>

