<%@ Page Language="VB" MasterPageFile="~/General/MasterPage.master" AutoEventWireup="false" CodeFile="RP_Department.aspx.vb" Inherits="Reports_RP_Department" title="Department Report" %>
<%@ Register Assembly="CrystalDecisions.Web, Version=13.0.2000.0, Culture=neutral, PublicKeyToken=692fbea5521e1304"
    Namespace="CrystalDecisions.Web" TagPrefix="CR" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
<script language="javascript" type="text/javascript">
// <!CDATA[

function TABLE1_onclick() {

}

// ]]>
</script>
<br />
<table border="0" cellpadding="0" cellspacing="0" width="85%" bgcolor="#EBF3FB" class="bor_table" align="center" id="TABLE1" onclick="return TABLE1_onclick()">
<tr>
<td bgcolor="#3C7EAE" class="head" colspan="2">
    Department Report</td>
</tr>
<tr>
<td height="20"  colspan="2"></td>
</tr>
<tr>
    <td class="lbl">Department Name</td><td><asp:TextBox runat="server" ID="txtDepartment" CssClass="txtbox"></asp:TextBox></td>
</tr>
<tr>
<td style="height: 20px"></td>
</tr>
<tr>
<td align="center" colspan="2"><asp:Button runat="server" ID="btnSearch" CssClass="btn" Text="Search"></asp:Button>&nbsp;<asp:Button runat="server" ID="btnClear" CssClass="btn" Text="Clear"></asp:Button></td>
</tr>
<tr>
<td style="height: 25px">
    
</td>
</tr>
<!--Report-->
<tr>
<td align="center"  colspan="2"> 
   <table cellpadding="0" cellspacing="0" width="100%" border="0">
   <tr>
      <td width="10px"></td>
        <td align="left"><CR:CrystalReportViewer ID="CustomerReportViewer" runat="server" AutoDataBind="true"  HasSearchButton="False" HasToggleGroupTreeButton="False" ToolPanelView="None"/></td>
   </tr>
   </table>
</td>
</tr>
<!--End Report-->
<tr>
    <td align ="center" style="height: 25px" colspan="2">
        <asp:Label ID="lblerrmsg" runat="server" ></asp:Label>
    </td>
</tr>
</table>
<br />
</asp:Content>