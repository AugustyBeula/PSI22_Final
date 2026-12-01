<%@ Page Language="VB" MasterPageFile="~/General/MasterPage.master" AutoEventWireup="false" CodeFile="RP_Suppliers.aspx.vb" Inherits="Reports_RP_Suppliers" title="Untitled Page" %>

<%@ Register Assembly="CrystalDecisions.Web, Version=13.0.2000.0, Culture=neutral, PublicKeyToken=692fbea5521e1304"
    Namespace="CrystalDecisions.Web" TagPrefix="CR" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
<script language="javascript" type="text/javascript">
// <!CDATA[

function TABLE1_onclick() {

}

// ]]>
</script>

<table border="0" cellpadding="0" cellspacing="0" width="75%" bgcolor="#EBF3FB" class="bor_table" align="center" id="TABLE1" onclick="return TABLE1_onclick()">
<tr>
<td bgcolor="#3C7EAE" colspan="4" class="head">
    Supplier Report</td>
</tr>
<tr>
<td height="20" colspan="4"></td>
</tr>
<tr>
<td class="lbl" width="20%" style="height: 23px">
    Supplier Name</td>
<td width="7%" style="height: 23px"><asp:TextBox runat="server" ID="txtSupplier" CssClass="txtbox"></asp:TextBox></td>
<td class="lbl" width="7%" style="height: 23px">Status</td>
<td width="25%" style="height: 23px"><asp:DropDownList runat="server" ID="cboStatus" CssClass="txtbox" AutoPostBack="True">
<asp:ListItem Value="-1">All</asp:ListItem>
              <asp:ListItem Value="1">Active</asp:ListItem>
            <asp:ListItem Value="0">InActive</asp:ListItem>
</asp:DropDownList></td>
</tr>
<tr>
<td colspan="4" style="height: 20px"></td>
</tr>
<tr>
<td colspan="4" align="center" style="height: 19px"><asp:Button runat="server" ID="btnSearch" CssClass="btn" Text="Search"></asp:Button>&nbsp;<asp:Button runat="server" ID="btnClear" CssClass="btn" Text="Clear"></asp:Button></td>
</tr>
<tr>
<td height="25" colspan="4">
    
</td>
</tr>
<!--Report-->
<tr>
<td align="center" colspan="4">
    <table cellpadding="0" cellspacing="0" >
        <tr>
            <td width="5px"></td>
            <td align="left">
                <CR:CrystalReportViewer ID="CustomerReportViewer" runat="server"   HasSearchButton="False" HasToggleGroupTreeButton="False" AutoDataBind="true" ToolPanelView="None" />                
            </td>
        </tr>
    </table>
</td>
</tr>
<!--End Report-->
<tr>
    <td colspan="4" style="height: 10px"></td>
</tr>
    <tr>
        <td align="center" colspan="4" height="10">
            <asp:Label ID="lblerrmsg" runat="server" ></asp:Label>
        </td>
    </tr>
</table>
</asp:Content>

