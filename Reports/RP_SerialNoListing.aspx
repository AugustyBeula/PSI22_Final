<%@ Page Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false" CodeFile="RP_SerialNoListing.aspx.vb" Inherits="Reports_RP_SerialNoListing" title="SerialNo Listing Report" %>
<%@ Register Assembly="CrystalDecisions.Web, Version=13.0.2000.0, Culture=neutral, PublicKeyToken=692fbea5521e1304" Namespace="CrystalDecisions.Web" TagPrefix="CR" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
<br />
<script language='javascript' src="../js/ideavalidation.js" type="text/javascript" ></script>
<script language="javascript" src="../js/RP_SerialNoListing.js" type="text/javascript"></script>
<asp:ScriptManager id="SM_OpeningStock" runat="server">
</asp:ScriptManager>
<table border="0" cellpadding="0" cellspacing="0" width="900" class="bor_table" align="center">
<tr>
<td>
<CR:CrystalReportViewer id="SerialNoReportViewer" runat="server" AutoDataBind="true"  EnableDrillDown="False" HasDrillUpButton="False" HasSearchButton="False" HasToggleGroupTreeButton="False" ></CR:CrystalReportViewer>
</td>
</tr>
</table>
<br />
</asp:Content>

