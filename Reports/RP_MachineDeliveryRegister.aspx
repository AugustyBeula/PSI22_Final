<%@ Page Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false" CodeFile="RP_MachineDeliveryRegister.aspx.vb" Inherits="Reports_RP_MachineDeliveryRegister" Title="MachineDeliveryRegister" %>

<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dxwgv" %>

<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dxe" %>


<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <script language='javascript' src="../js/RP_Date_RequestHandler.js" type="text/javascript"></script>
    <script language='javascript' src="../js/calendar.js" type="text/javascript"></script>
    <script language='javascript' src="../js/calendar-en.js" type="text/javascript"></script>
    <script language='javascript' src="../js/calendar-setup.js" type="text/javascript"></script>
    <script language='javascript' src="../js/calendar1.js" type="text/javascript"></script>
    <script language='javascript' src="../js/RP_DateCompare.js" type="text/javascript"></script>
    <script language='javascript' src="../js/ideavalidation.js" type="text/javascript"></script>

    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
    <br />
    <table border="0" cellpadding="0" cellspacing="0" width="870" align="center" class="bor_table">
        <tr>
            <td class="head">Machine delivery Register</td>
        </tr>

        <tr>
            <td height="30"></td>
        </tr>

        <tr>
            <td>
                <table border="0" cellpadding="0" cellspacing="0" width="870">
                    <tr>
                        <td width="10"></td>
                        <td align="center" width="850">
                            <dxwgv:ASPxGridView ID="gvwMachineDeliveryReg" ClientInstanceName="gvwMachineDeliveryReg" AutoGenerateColumns="false" runat="server">
                                <Columns>
                                    <dxwgv:GridViewDataTextColumn Caption="S.NO" Visible="true" VisibleIndex="0" Width="35">
                                    </dxwgv:GridViewDataTextColumn>
                                    <dxwgv:GridViewDataColumn FieldName="OutPassNo" Caption="V.No" VisibleIndex="1" HeaderStyle-HorizontalAlign="Center" CellStyle-HorizontalAlign="Left" Width="50">
                                    </dxwgv:GridViewDataColumn>
                                    <dxwgv:GridViewDataDateColumn FieldName="Date" PropertiesDateEdit-DisplayFormatString="dd-MMM-yyyy" Caption="Date" VisibleIndex="2" HeaderStyle-HorizontalAlign="Center" CellStyle-HorizontalAlign="Left" Width="90" Settings-AllowAutoFilter="false">
                                    </dxwgv:GridViewDataDateColumn>
                                    <dxwgv:GridViewDataColumn FieldName="Customer" Caption="Customer" VisibleIndex="3" HeaderStyle-HorizontalAlign="Center" CellStyle-HorizontalAlign="Left" Width="200">
                                    </dxwgv:GridViewDataColumn>
                                    <dxwgv:GridViewDataColumn FieldName="Types" Caption="Types" VisibleIndex="4" HeaderStyle-HorizontalAlign="Center" CellStyle-HorizontalAlign="Left" Width="100">
                                    </dxwgv:GridViewDataColumn>
                                    <dxwgv:GridViewDataColumn FieldName="JobDate" Caption="Job" VisibleIndex="5" HeaderStyle-HorizontalAlign="Center" CellStyle-HorizontalAlign="Left" Width="120" Settings-AllowAutoFilter="False">
                                    </dxwgv:GridViewDataColumn>
                                    <dxwgv:GridViewDataColumn FieldName="MacName" Caption="Machine" VisibleIndex="6" HeaderStyle-HorizontalAlign="Center" CellStyle-HorizontalAlign="Left" Width="200">
                                    </dxwgv:GridViewDataColumn>
                                    <dxwgv:GridViewDataColumn FieldName="SerialNo" Caption="Serial No" VisibleIndex="7" HeaderStyle-HorizontalAlign="Center" CellStyle-HorizontalAlign="Left" Width="100">
                                    </dxwgv:GridViewDataColumn>
                                    <dxwgv:GridViewDataColumn FieldName="MRNoDate" Caption="MRN" VisibleIndex="8" HeaderStyle-HorizontalAlign="Center" CellStyle-HorizontalAlign="Left" Width="120" Settings-AllowAutoFilter="False">
                                    </dxwgv:GridViewDataColumn>
                                    <%--<dxwgv:GridViewDataDateColumn FieldName ="MRDate" PropertiesDateEdit-DisplayFormatString="dd-MMM-yyyy" Caption ="MR Date" VisibleIndex="9" HeaderStyle-HorizontalAlign="Center" CellStyle-HorizontalAlign="Left" Width="100">
    </dxwgv:GridViewDataDateColumn>--%>
                                    <dxwgv:GridViewDataColumn FieldName="InvNoDate" Caption="Invoice" VisibleIndex="9" HeaderStyle-HorizontalAlign="Center" CellStyle-HorizontalAlign="Left" Width="120" Settings-AllowAutoFilter="False">
                                    </dxwgv:GridViewDataColumn>
                                    <dxwgv:GridViewDataColumn FieldName="Name" Caption="Branch" VisibleIndex="10" Visible="false" HeaderStyle-HorizontalAlign="Center" CellStyle-HorizontalAlign="Left" Width="100">
                                    </dxwgv:GridViewDataColumn>
                                </Columns>
                                <Settings ShowFilterRow="true" ShowHeaderFilterButton="true" ShowGroupPanel="true" />
                                <Settings ShowFooter="true" ShowFilterBar="Visible" ShowFilterRowMenu="true" />
                                <SettingsPager PageSize="10">
                                </SettingsPager>
                                <SettingsBehavior ColumnResizeMode="Control" />

                            </dxwgv:ASPxGridView>
                        </td>
                        <td width="10"></td>
                    </tr>
                </table>
            </td>
        </tr>

        <tr>
            <td height="10"></td>
        </tr>
        <tr>
            <td align="center">
                <asp:Label ID="lblerrmsg" runat="server" Text="" CssClass="error_msg"></asp:Label></td>
        </tr>
        <tr>
            <td height="10"></td>
            <dxwgv:ASPxGridViewExporter ID="gweMachineDelivery" GridViewID="gvwMachineDeliveryReg" MaxColumnWidth="95" runat="server">
            </dxwgv:ASPxGridViewExporter>
        </tr>
        <tr>
            <td height="10"></td>
        </tr>

        <tr>
            <td align="center">
                <asp:Button ID="btnExport" runat="server" CssClass="btn" Text="Export" />
            </td>
        </tr>

    </table>
</asp:Content>

