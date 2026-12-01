<%@ Page Language="VB" MasterPageFile="~/General/GN_General.master" AutoEventWireup="false" CodeFile="RP_Challan57.aspx.vb" Inherits="Reports_RP_Challan57" title="Untitled Page" %>

<%@ Register Assembly="CrystalDecisions.Web, Version=13.0.2000.0, Culture=neutral, PublicKeyToken=692fbea5521e1304"
    Namespace="CrystalDecisions.Web" TagPrefix="CR" %>
<asp:Content ID="Content1" ContentPlaceHolderID="Content" Runat="Server">
    <CR:CrystalReportViewer ID="crvAdhocOut" runat="server" AutoDataBind="true" ToolPanelView="None" />
    <asp:Label ID="lblErr" runat="server" Text="Label"></asp:Label>
</asp:Content>

