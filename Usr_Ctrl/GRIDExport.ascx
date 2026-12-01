<%@ Control Language="VB" AutoEventWireup="false" CodeFile="GRIDExport.ascx.vb" Inherits="Usr_Ctrl_GRIDExport" %>
<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dxwgv" %>
<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dxe" %>


<tr>
<td>
<asp:Label ID="lblErrMsg" runat="server" CssClass ="error_msg" ></asp:Label>
<asp:HiddenField ID="hidReportName" runat="server" />
<br />
</td>
</tr>
<tr>
<td>
<asp:DropDownList id="cboExportOpt" tabIndex="1" runat="Server" width="100" >
<asp:ListItem Value="1">CSV</asp:ListItem>
<asp:ListItem Value="2">HTML</asp:ListItem>
<asp:ListItem Value="3">PDF</asp:ListItem>
<asp:ListItem Value="4">XLS</asp:ListItem>
</asp:DropDownList> 
<asp:button id="btnExport" runat="server" CssClass="btn" tabIndex="2" accesskey="C" BorderWidth="1px" Text="Export" CausesValidation="False"></asp:button>
</td>
<%--<td height="10" colspan="2">
<dxwgv:ASPxGridViewExporter ID="gvwexport" runat="server" GridViewID="gvwPricelist"></dxwgv:ASPxGridViewExporter> 
</td>--%>
</tr>
<tr>
<td>
<dxwgv:ASPxGridViewExporter ID="gweExporter" GridViewID=""  runat="server">
</dxwgv:ASPxGridViewExporter>
</td>
</tr>
