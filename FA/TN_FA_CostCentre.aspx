<%@ Page Language="VB" MasterPageFile="~/General/MasterPage.master" AutoEventWireup="false" CodeFile="TN_FA_CostCentre.aspx.vb" Inherits="FA_TN_FA_CostCentre" title="Cost Centre" %>
<%@ Register TagPrefix="usrctrl" TagName="AMDVC"	Src="~/Usr_Ctrl/usrctrl_GENAMDVC_RightsVer2.ascx"%>
<%@ Register TagPrefix="usrctrl" TagName="Color" Src="~/Usr_Ctrl/FocusColoring.ascx"  %>
<%@ Register TagPrefix="usrctrl" TagName="SearchList" Src="~/Usr_Ctrl/UsrCtrl_SearchListVer2.ascx"  %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
<br />
<script language="javascript" src="../js/UsrCtrl.js" type ="text/javascript"></script>    
<script language="javascript" src="../js/CostCentre.js" type ="text/javascript"></script>    
<div>
<asp:ScriptManager ID="ScriptManager1"  EnablePartialRendering="true" runat="server">
<Services>
<asp:ServiceReference Path="~/webservice/SearchList.asmx" />
<asp:ServiceReference Path="~/webservice/CostCentre.asmx" />
</Services> 
</asp:ScriptManager>
<asp:UpdatePanel ID="UpdatePanelSecond" runat="server"  UpdateMode ="conditional" ChildrenAsTriggers="false">
<ContentTemplate>
<table class="bor_table" cellspacing="0" cellpadding="0" width="500" align="center" border="0">
<tr>
<td class="head">Cost Centre</td>
</tr>
<tr>
<td height="20">
<asp:hiddenfield id="hid_id" runat="server"></asp:hiddenfield> 
<asp:hiddenfield id="hidFillGroupNames" runat="server"></asp:hiddenfield> 
<asp:hiddenfield id="hid_SessClear" runat="server"></asp:hiddenfield> 
</td>
</tr>
<tr>
<td>
<table cellspacing="0" cellpadding="0" width="500" border="0">
<tr>
<td class="lbl" width="150">Name</td>
<td colspan="2" width="350"><asp:TextBox id="txtName" tabIndex="1" runat="server" Width="250" CssClass="txtbox" MaxLength="50"></asp:TextBox>
</td>
</tr>
<tr>
<td colspan="3" height="5"></td>
</tr>
<tr>
<td class="lbl">Group Name</td>
<td>
<usrctrl:SearchList id="usrctrlGroupName" tabIndex="3" runat="server" MaxLength="50" UsrCtrlListWidth="250" WebFunctionName="GetCostCentre" WebServiceName="CostCentre" ItemSelectedJsFn="fnLocationselected();" DelayTime="250" ListHeight="170" UsrCtrlWidth="250"></usrctrl:SearchList>
</td>
<td>
<div id="divGroup" runat="server">
<asp:CheckBox id="chkGroup" tabIndex=2 runat="server" CssClass="lbl_chk" Text="Group?"></asp:CheckBox>
</div>
</td>
</tr>
</table>
</td>
</tr>
<tr>
<td height="15"></td>
</tr>
<tr>
<td align="center">
<asp:UpdatePanel id="UpdatePanelCtrl" runat="server" UpdateMode="Conditional">
<ContentTemplate>
<usrctrl:AMDVC id="AMDVC" runat="server"></usrctrl:AMDVC>
</ContentTemplate>
</asp:UpdatePanel>
</td>
</tr>
<tr>
<td align="center"><asp:Label runat="server" ID="lblErrMsg" CssClass="error_msg"></asp:Label></td>
</tr>
</table>
</contenttemplate>
</asp:UpdatePanel>
</div>
<usrctrl:Color id="GridColor" runat="server"></usrctrl:Color>
<br />

</asp:Content>

