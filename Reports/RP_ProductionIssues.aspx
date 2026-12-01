<%@ Page Language="VB" MasterPageFile="~/General/GN_General.master" AutoEventWireup="false" CodeFile="RP_ProductionIssues.aspx.vb" Inherits="Reports_RP_ProductionIssues" title="Untitled Page" %>

<%@ Register Assembly="CrystalDecisions.Web, Version=13.0.2000.0, Culture=neutral, PublicKeyToken=692fbea5521e1304"
    Namespace="CrystalDecisions.Web" TagPrefix="CR" %>
<asp:Content ID="Content1" ContentPlaceHolderID="Content" Runat="Server">
<asp:Label ID="lblErr" runat="server" Text=""></asp:Label>
    <CR:CrystalReportViewer ID="crvProductionIssues" runat="server" AutoDataBind="true" />
</asp:Content>

