<%@ Page Language="VB" MasterPageFile="~/General/MasterPage.master" AutoEventWireup="false" CodeFile="RP_ItemAttributes.aspx.vb" Inherits="Reports_RP_ItemAttributes" title="Item Attributes Register Report" %>
<%@ Register Assembly="CrystalDecisions.Web, Version=13.0.2000.0, Culture=neutral, PublicKeyToken=692fbea5521e1304"
    Namespace="CrystalDecisions.Web" TagPrefix="CR" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
<br />
<table border="0" cellpadding="0" cellspacing="0" width="75%" bgcolor="#EBF3FB" class="bor_table" align="center">
<tr>
<td colspan=4 bgcolor="#3C7EAE" class="head">Item Attributes Register Report</td>
</tr>
<!--Report-->
<tr>
<td colspan=4 style="height: 20px">&nbsp;
    <asp:Label ID="lblErrMsg" runat="server"></asp:Label>
</td>
</tr>
<!--End Report-->
<tr>
<td class="lbl" width="20%">
    Attribute Group</td>
<td width="30%"><asp:TextBox ID="txtAttributeGroup" runat="server" CssClass="txtbox"></asp:TextBox></td>
<td class="lbl" width="20%">
    Attribute Name</td>
<td width="30%"><asp:TextBox ID="txtAttributeName" runat="server" CssClass="txtbox"></asp:TextBox></td>
</tr>
<tr>
<td colspan="4" style="height: 20px"></td>
</tr>


<tr>
<tr>
<td colspan="4" align="center"><asp:Button runat="server" ID="btnSearch" CssClass="btn" Text="Search"></asp:Button>&nbsp;<asp:Button runat="server" ID="btnClear" CssClass="btn" Text="Clear"></asp:Button></td>
</tr>
<tr>
<td colspan="4" style="height: 20px"></td>
</tr>


<td align=center colspan="4">
   <table  cellpadding="0" cellspacing="0" border="0" >
        <tr>
            <td width="10px"> </td>
            <td align=left>
                <CR:CrystalReportViewer ID="CRVItemAttributes" runat="server" AutoDataBind="true"  HasGotoPageButton="False" HasSearchButton="False" HasToggleGroupTreeButton="False" ToolPanelView="None"/>
           </td>
        </tr>
    </table>            
</td>   
</tr>
</table>
<br />
</asp:Content>

