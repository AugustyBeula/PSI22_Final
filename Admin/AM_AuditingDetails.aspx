<%@ Page Language="VB"  MasterPageFile="~/General/MasterPage.master" AutoEventWireup="true" CodeFile="AM_AuditingDetails.aspx.vb" Inherits="AM_AuditingDetails" %>

<%@ Register TagPrefix="usrctrl" TagName="SearchList" Src="~/Usr_Ctrl/UsrCtrl_SearchListVer2.ascx" %>
<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dxtc" %>
<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dxwgv" %>

<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dxe" %>
<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dxw" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

<html xmlns="http://www.w3.org/1999/xhtml">

<head>
    <title></title>

    <script language="javascript" type="text/javascript">
        window.onload = function () {
            window.opener.document.body.disabled = true;
        }
        window.onunload = function () {
            window.opener.document.body.disabled = false;
        }
    </script>

</head>
<body>

    <table width="100%" align="center" >
        <tr>
            <td>
                <asp:Label ID="lblDate" runat="server" Text="Date :">
                </asp:Label>
            </td>
            <td>
                <asp:Label ID="lblDateValue" runat="server" Font-Bold="true">
                </asp:Label>
            </td>
            <td width="10">
            </td>
            <td>
                <asp:Label ID="lblVNo" runat="server" Text="V.No :">
                </asp:Label>
            </td>
            <td>
                <asp:Label ID="lblVNoValue" runat="server" Font-Bold="true">
                </asp:Label>
            </td>
            <td width="10">
            </td>
            <td>
                <asp:Label ID="lblVtype" runat="server" Text="V.Type :">
                </asp:Label>
            </td>
            <td>
                <asp:Label ID="lblVtypeValue" runat="server" Font-Bold="true">
                </asp:Label>
            </td>
            <td width="10">
            </td>
            <td>
                <asp:Label ID="lblBranch" runat="server" Text="Branch :">
                </asp:Label>
            </td>
            <td>
                <asp:Label ID="lblBranchValue" runat="server" Font-Bold="true">
                </asp:Label>
            </td>
            <td width="10">
            </td>
            <td>
                <asp:Label ID="lblAmount" runat="server" Text="Amount :">
                </asp:Label>
            </td>
            <td>
                <asp:Label ID="lblAmountValue" runat="server" Font-Bold="true">
                </asp:Label>
            </td>
        </tr>
        <tr>
        <td colspan="14" align="center" >
        <dx:ASPxGridView ID="grdAuditingDetails" runat="server" AutoGenerateColumns="false"
            DataSourceID="DS_AuditingDetails" KeyFieldName="FA_VoucherID" Width="100%">
            <Columns>
                <dx:GridViewDataColumn Caption="Ledger Name" FieldName="LedgerName" VisibleIndex="0" CellStyle-HorizontalAlign="Left" >
                </dx:GridViewDataColumn>
                <dx:GridViewDataColumn Caption="Credit Amount" FieldName="CreditAmount" VisibleIndex="1">
                </dx:GridViewDataColumn>
                <dx:GridViewDataColumn Caption="Debit Amount" FieldName="DebitAmount" VisibleIndex="2" >
                </dx:GridViewDataColumn>
                <%-- <dx:GridViewDataColumn Caption="" FieldName="" VisibleIndex="0">
    </dx:GridViewDataColumn>
    <dx:GridViewDataColumn Caption="" FieldName="" VisibleIndex="0">
    </dx:GridViewDataColumn>--%>
            </Columns>
        </dx:ASPxGridView>
        </td>
        </tr>
        
    </table>
    <div style="width:95%;">
        
        <asp:SqlDataSource ID="DS_AuditingDetails" runat="server" SelectCommand="RP_S_AuditingDetails"
            SelectCommandType="StoredProcedure" ConnectionString="<%$appSettings:ConnectionInfo %>"
            ProviderName="System.Data.OleDb">
            <SelectParameters>
                <asp:Parameter Name="FA_VoucherID" DbType="Int64" />
                <asp:Parameter Name="Mode" DbType="Int32" />
            </SelectParameters>
        </asp:SqlDataSource>
    </div>

</body>
</html>

</asp:Content>