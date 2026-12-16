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

    <!-- Redesign: qsx header and a Result card with Export in its heading; grid in the shared qfu-grid skin.
         Original markup: RP_MachineDeliveryRegister.aspx.bak_predesign. All control IDs unchanged. -->
    <link rel="stylesheet" href="../css/quotation-page.css?v=1" />
    <link rel="stylesheet" href="../css/report-redesign.css?v=7" />
    <style type="text/css">
        .qtn-app .mdr-rescard .qs-section-hd { display: flex; align-items: center; }
        .qtn-app .mdr-export { margin-left: auto; display: flex; align-items: center; gap: 8px; text-transform: none; letter-spacing: 0; }
        .qtn-app .mdr-export input.btn { height: 24px; padding: 0 14px; width: auto !important; border-radius: 6px;
            background: #fff !important; color: #2563eb !important; border: 1.5px solid #bfd3f6 !important; font-weight: 600; cursor: pointer; }
        .qtn-app .mdr-body { overflow-x: auto; }
        /* Grid as wide as its columns (they add up to 1135px), centred in the card. */
        .qtn-app .mdr-body [id$="gvwMachineDeliveryReg"] { margin-left: auto !important; margin-right: auto !important; }
    </style>

    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>

    <div id="qsxFitRoot">
    <div class="qsx-page qtn-app">
        <div class="qsx-header">
            <div class="qsx-header__left">
                <div class="qsx-header__icon">&#128666;</div>
                <div>
                    <div class="qs-title">Machine Delivery Register</div>
                    <div class="qs-subtitle">Services / Reports</div>
                </div>
            </div>
        </div>

        <div class="qrg-err">
            <asp:Label ID="lblerrmsg" runat="server" Text="" CssClass="error_msg"></asp:Label>
        </div>

        <!--Result-->
        <div class="qs-card qs-gap mdr-rescard">
            <div class="qs-section-hd">
                <div class="qs-section-hd__dot"></div>Result
                <div class="mdr-export">
                    <asp:Button ID="btnExport" runat="server" CssClass="btn" Text="Export" />
                </div>
            </div>
            <div class="qs-card__body mdr-body">
                <dxwgv:ASPxGridView ID="gvwMachineDeliveryReg" ClientInstanceName="gvwMachineDeliveryReg" AutoGenerateColumns="false" runat="server"
                    Width="1137px" CssClass="qfu-grid">                                <Columns>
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
                <dxwgv:ASPxGridViewExporter ID="gweMachineDelivery" GridViewID="gvwMachineDeliveryReg" MaxColumnWidth="95" runat="server">
                </dxwgv:ASPxGridViewExporter>
            </div>
        </div>
    </div>
    </div>
</asp:Content>