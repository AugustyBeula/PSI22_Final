<%@ Page Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false" CodeFile="TN_Spares_Details.aspx.vb" Inherits="Service_TN_Spares_Details" title="Spare Details" %>
<%@ Register TagPrefix="usrctrl" TagName="TAB"	Src="~/Usr_Ctrl/job_tab.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="AMDVC"	Src="~/Usr_Ctrl/usrctrl_GENAMDVC.ascx" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
<br />
<div>
<asp:ScriptManager ID="ScriptManager1" EnablePartialRendering="true" runat=server>
<scripts>
<asp:ScriptReference Path="~/js/SparesDetails.js"></asp:ScriptReference>
<asp:ScriptReference Path="../js/ideavalidation.js"></asp:ScriptReference>
</scripts>
</asp:ScriptManager>
<asp:UpdatePanel ID="UpdatePanelSecond" runat=server UpdateMode="Conditional" ChildrenAsTriggers="false" >
<ContentTemplate>
<table border="0" cellpadding="0" cellspacing="0" width="800" align="center">
<tr>
<td><usrctrl:TAB id="TAB" runat="server"></usrctrl:TAB></td>
</tr>
<tr>
<td>
<table border="0" cellpadding="0" cellspacing="0" width="800" class="bor_table" align="center">
<tr>
<td class="head">Spares Details</td>
</tr>
<tr>
<td height="20">
<asp:HiddenField id="hidpb" runat="server"></asp:HiddenField> 
<asp:HiddenField id="hidrefresh" runat="server" OnValueChanged="hidrefresh_ValueChanged"></asp:HiddenField>
</td>
</tr>
<tr>
<td>
<table border="0" cellpadding="0" cellspacing="0" width="800">
<tr>
<td>
<table border="0" cellpadding="0" cellspacing="0" width="600" align="center">
<tr>
<td class="lbl_grid" width="500">ISSUES</td>
<td><asp:Button id="btnAddIssue" runat="server" text="Add New Issue" cssclass="btn"></asp:Button></td>
</tr>
<tr>
<td colspan="2"><asp:updatePanel id="pnlIssues" runat="server" UpdateMode="Conditional"><ContentTemplate>
<asp:GridView id="gvIssues" runat="server" width="600px" AutoGenerateColumns="False" ><Columns>
<asp:HyperLinkField HeaderText="Issue No" DataTextField="No" DataNavigateUrlFormatString="../Service/TN_Spares_Issues.aspx?id={0}" DataNavigateUrlFields="SparesIssueID">
<ItemStyle HorizontalAlign="Center" VerticalAlign="Middle"></ItemStyle>
</asp:HyperLinkField>
<asp:BoundField DataField="Date" HeaderText="Date Time">
<ItemStyle HorizontalAlign="Center" VerticalAlign="Middle"></ItemStyle>
</asp:BoundField>
<asp:BoundField DataField="StockPoint" HeaderText="Stock Point">
<ItemStyle HorizontalAlign="Center" VerticalAlign="Middle"></ItemStyle>
</asp:BoundField>
<asp:BoundField DataField="IssuedBy" HeaderText="Issued By">
<ItemStyle HorizontalAlign="Center" VerticalAlign="Middle"></ItemStyle>
</asp:BoundField>
<asp:BoundField DataField="ReceivedBy" HeaderText="Received By">
<ItemStyle HorizontalAlign="Center" VerticalAlign="Middle"></ItemStyle>
</asp:BoundField>
<asp:BoundField DataField="SparesIssueID" Visible="False" HeaderText="SparesIssueID">
<ItemStyle HorizontalAlign="Center" VerticalAlign="Middle"></ItemStyle>
</asp:BoundField>
</Columns>

<RowStyle CssClass="grd_content"></RowStyle>

<HeaderStyle CssClass="grd_head"></HeaderStyle>

<AlternatingRowStyle CssClass="grd_altcolrs"></AlternatingRowStyle>
</asp:GridView> 
</ContentTemplate>
</asp:updatePanel></td>
</tr>
</table>
</td>
</tr>
<tr>
<td height="20"></td>
</tr>
<!--RETURNS-->
<tr>
<td>
<table border="0" cellpadding="0" cellspacing="0" width="600" align="center">
<tr>
<td class="lbl_grid" width="500">RETURNS</td>
<td><asp:Button id="btnReturn" runat="server" text="Add New Return" cssclass="btn"></asp:Button></td>
</tr>
<tr>
<td colspan="2"><asp:updatePanel id="pnlReturns" runat="server" UpdateMode="Conditional"><ContentTemplate>
<asp:GridView id="gvReturns" runat="server" width="600" AutoGenerateColumns="False"><Columns>
<asp:HyperLinkField HeaderText="Return No" DataTextField="No" DataNavigateUrlFormatString="../service/TN_Spares_Return.aspx?id={0}" DataNavigateUrlFields="SparesReturnID">
<ItemStyle HorizontalAlign="Center" VerticalAlign="Middle"></ItemStyle>
</asp:HyperLinkField>
<asp:BoundField DataField="Date" HeaderText="Date Time">
<ItemStyle HorizontalAlign="Center" VerticalAlign="Middle"></ItemStyle>
</asp:BoundField>
<asp:BoundField DataField="StockPoint" HeaderText="Stock Point">
<ItemStyle HorizontalAlign="Center" VerticalAlign="Middle"></ItemStyle>
</asp:BoundField>
<asp:BoundField DataField="ReturnedBy" HeaderText="Returned By">
<ItemStyle HorizontalAlign="Center" VerticalAlign="Middle"></ItemStyle>
</asp:BoundField>
<asp:BoundField DataField="ReceivedBy" HeaderText="Received By">
<ItemStyle HorizontalAlign="Center" VerticalAlign="Middle"></ItemStyle>
</asp:BoundField>
<asp:BoundField DataField="SparesReturnID" Visible="False" HeaderText="SparesReturnID">
<ItemStyle HorizontalAlign="Center" VerticalAlign="Middle"></ItemStyle>
</asp:BoundField>
</Columns>

<RowStyle CssClass="grd_content"></RowStyle>

<HeaderStyle CssClass="grd_head"></HeaderStyle>

<AlternatingRowStyle CssClass="grd_altcolrs"></AlternatingRowStyle>
</asp:GridView> 
</ContentTemplate>
</asp:updatePanel></td>
</tr>
</table>
</td>
</tr>
<tr>
<td height="20"></td>
</tr>
<!--END RETURNS-->
<tr>
<td>
<table border="0" cellpadding="0" cellspacing="0" width="600" align="center">
<tr>
<td class="lbl_grid">SUMMARY</td>
</tr>
<tr>
<td><asp:updatePanel id="pnlSummary" runat="server" UpdateMode="Conditional"><ContentTemplate>
<asp:GridView id="gvsummary" runat="server" width="600" AutoGenerateColumns="False"><Columns>
<asp:BoundField DataField="PartNumber" HeaderText="Part Number">
<ItemStyle HorizontalAlign="Center" VerticalAlign="Middle"></ItemStyle>
</asp:BoundField>
<asp:BoundField DataField="Item" HeaderText="Item">
<ItemStyle HorizontalAlign="Center" VerticalAlign="Middle"></ItemStyle>
</asp:BoundField>
<asp:BoundField DataField="Issued" HeaderText="T. Issue Qty">
<ItemStyle HorizontalAlign="Right" VerticalAlign="Middle"></ItemStyle>
</asp:BoundField>
<asp:BoundField DataField="Returned" HeaderText="T. Return Qty">
<ItemStyle HorizontalAlign="Right" VerticalAlign="Middle"></ItemStyle>
</asp:BoundField>
<asp:BoundField DataField="Utilized" HeaderText="Utilized Qty">
<ItemStyle HorizontalAlign="Right" VerticalAlign="Middle"></ItemStyle>
</asp:BoundField>
</Columns>

<RowStyle CssClass="grd_content"></RowStyle>

<HeaderStyle CssClass="grd_head"></HeaderStyle>

<AlternatingRowStyle CssClass="grd_altcolrs"></AlternatingRowStyle>
</asp:GridView> 
</ContentTemplate>
</asp:updatePanel></td>
</tr>
</table>
</td>
</tr>
</table>
</td>
</tr>
<tr>
<td colspan="2" height="15"></td>
</tr>
<tr>
<td align="center"><asp:Button id="btnRefresh" runat="server" text="Refresh" cssclass="btn"></asp:Button></td>
</tr>
<tr>
<td colspan="2" height="15"></td>
</tr>
</table>
</td>
</tr>
</table>
</ContentTemplate>
</asp:UpdatePanel>
</div>
<br />
</asp:Content>

