<%@ Page Language="VB" MasterPageFile="~/General/MasterPage.master" AutoEventWireup="false" CodeFile="Rp_PreCosting.aspx.vb" Inherits="Reports_Rp_PreCosting" title="Untitled Page" %>
<%@ Register Assembly="CrystalDecisions.Web, Version=13.0.2000.0, Culture=neutral, PublicKeyToken=692fbea5521e1304"
    Namespace="CrystalDecisions.Web" TagPrefix="CR" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <CR:CrystalReportViewer ID="crvAdhocOut" runat="server" AutoDataBind="true" />
    <asp:Label ID="lblErr" runat="server" Text="Label"></asp:Label>
</asp:Content>

