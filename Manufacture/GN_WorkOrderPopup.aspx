<%@ Page Language="VB" MasterPageFile="~/General/transaction.master" AutoEventWireup="false" CodeFile="GN_WorkOrderPopup.aspx.vb" Inherits="Manufacture_GN_WorkOrderPopup" title="Item Details" %>
<%@ Register TagPrefix="usrctrl" TagName="GRID" Src="~/Usr_Ctrl/IdeaGrid_Manufacture.ascx"%>
<%@ Register TagPrefix="usrctrl" TagName="Color" Src="~/Usr_Ctrl/FocusColoring.ascx"  %>
<%@ Register TagPrefix="usrctrl" TagName="AMDVC"	Src="~/Usr_Ctrl/usrctrl_GENAMDVC_RightsVer2.ascx"  %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
<br />
<script language='javascript' type="text/jscript"  src="../js/ideavalidation.js"></script>
<script language='javascript' type="text/jscript" src="../js/calendar.js"></script>
<script language='javascript' type="text/jscript" src="../js/calendar-en.js"></script>
<script language='javascript' type="text/jscript" src="../js/calendar-setup.js"></script>
<script language='javascript' type="text/jscript" src="../js/WorkOrderPOPuP.js"></script>
<script language='javascript' type="text/jscript" src="../js/Usrctrl.js"></script>
<script language='javascript' type="text/jscript" src="../js/SalesOrder.js"></script>
<asp:ScriptManager ID="ScriptManager1"  EnablePartialRendering="true" runat="server">
<Services>
<asp:ServiceReference Path="../webservice/SearchList.asmx" />
</Services> 
</asp:ScriptManager>
<asp:UpdatePanel ID="pnlSecond" runat="server" UpdateMode="Conditional" ChildrenAstriggers="false" >
<ContentTemplate>
<table class="bor_table" cellspacing="0" cellpadding="0" width="800" align="center" border="0"><tbody>
<tr><td class="head">Item Details</td></tr>
<tr>
<td height="20">
<asp:HiddenField id="hidPropertyid" runat="server"></asp:HiddenField>
<asp:HiddenField id="hidPropertyName" runat="server"></asp:HiddenField>
<asp:HiddenField id="hidGridFormatPOP" runat="server"></asp:HiddenField>
<asp:HiddenField id="txt_Date" runat="Server"></asp:HiddenField>
<asp:HiddenField id="txt_CustomerID" runat="Server"></asp:HiddenField>
<asp:HiddenField ID="hidRateOverri" runat="server" />
</td>
</tr>
<tr>
<td>
<div id="divItem" runat="server">
<table border="0" cellpadding="0" cellspacing="0" width="500" align="center">
<tr>
<td><asp:Button id="btnAddNewItem" onClientclick="fnNewItemValidation();" Visible="false" cssclass="btn" runat="server" Text="Add New Item" width="110"/></td>
</tr>
</table>
</div>
</td>
</tr>
<tr>
<td align="center">
<usrctrl:Grid id="THIRDLEVEL" runat="server"></usrctrl:Grid>
</td>
</tr>
<tr><td height="20"></td></tr>
<tr>
<td align="center">
<asp:Button id="btnSelect" tabIndex="50"  runat="server" cssclass="btn" width="50" text="Select" onclientclick="fnGridPoP();"></asp:Button>
</td>
</tr>
<tr>
<td height="10"></td>
</tr>
<tr><td class="hiddencol">
<asp:UpdatePanel id="UpdatePanelCtrl" runat="server" UpdateMode="Conditional">
<ContentTemplate>
 <usrctrl:AMDVC id="AMDVC" runat="server"></usrctrl:AMDVC>
</ContentTemplate>
</asp:UpdatePanel> 
</td>
</tr>
</tbody>
</table>
</ContentTemplate>
</asp:UpdatePanel>
<br />
<usrctrl:Color id="GridColor" runat="server"></usrctrl:Color>
</asp:Content>

