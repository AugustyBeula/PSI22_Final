<%@ Page Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false"
    CodeFile="RP_SerialNoTracking.aspx.vb" Inherits="Reports_RP_SerialNoTracking"
    Title="Serial Number Tracking" %>

<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dxtc" %>
<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dxwgv" %>

<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dxe" %>
<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dxw" %>
<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dx" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <br />

    <script type="text/javascript" language="javascript" src="../js/RP_SerialNoTracking.js?v=1.1"></script>

    <asp:ScriptManager ID="ScriptManager1" EnablePartialRendering="true" runat="server">
    </asp:ScriptManager>
    <dx:ASPxCallback ID="ASPxCallback1" runat="server" ClientInstanceName="Callback">
        <ClientSideEvents CallbackComplete="function(s, e) { LoadingPanel.Hide(); }" />
    </dx:ASPxCallback>
    <dx:ASPxLoadingPanel ID="LoadingPanel" ClientInstanceName="LoadingPanel" Text="Process going on..."
        runat="server" Modal="true">
    </dx:ASPxLoadingPanel>
    <div style="padding-right: 500px; padding-left: 500px" class="divRow">
        <asp:UpdatePanel ID="UplProgImg" runat="server" UpdateMode="conditional">
            <ContentTemplate>
                <asp:UpdateProgress ID="Upimg" runat="server">
                    <ProgressTemplate>
                        <img src="../images/Progress.gif" />&nbsp;
                    </ProgressTemplate>
                </asp:UpdateProgress>
            </ContentTemplate>
        </asp:UpdatePanel>
    </div>
    <asp:UpdatePanel ID="uplMain" runat="server" UpdateMode="Conditional" ChildrenAsTriggers="false">
        <ContentTemplate>
            <table border="0" cellpadding="0" cellspacing="0" width="85%" align="center" bgcolor="#ebf3fb"
                class="bor_table">
                <tr>
                    <td class="head" bgcolor="#3c7eae" colspan="4">Serial Number Tracking Report</td>
                </tr>
                <tr>
                    <td height="20">
                        <asp:HiddenField ID="hidSerialLostfocus" runat="server" />
                        <asp:HiddenField ID="hidItemChanged" runat="server" />
                        <asp:HiddenField ID="hidExportclick" runat="server" />
                    </td>
                </tr>
                <tr>
                    <td>
                        <table border="0" cellpadding="0" cellspacing="0" width="100%" >
                            <tr>
                                <td>
                                    <table border="0" cellpadding="0" cellspacing="0" width="600" align="left" style="width: 1000px">
                                        <tr>
                                            <td class="lbl">Serial No</td>
                                            <td>
                                                <asp:TextBox ID="txtSerialNo" runat="server" onblur="fnSerialNoItemSearch();" Class="txtbox"
                                                    Width="150" MaxLength="50" BorderWidth="1px" TabIndex="1"></asp:TextBox></td>
                                            <td class="lbl">Item</td>
                                            <td>
                                                <asp:UpdatePanel ID="updcbo" runat="server" UpdateMode="Conditional">
                                                    <ContentTemplate>
                                                        <asp:DropDownList ID="cboItem" runat="server" Width="330" CssClass="txtbox" onchange="fncboItemSelectedIndexChanged();"
                                                            TabIndex="2">
                                                        </asp:DropDownList>
                                                    </ContentTemplate>
                                                </asp:UpdatePanel>
                                            </td>
                                            <td class="lbl">
                                                Part No : 
                                            </td>
                                            <td>
                                            <asp:UpdatePanel ID="upnllblpartno" runat="server" UpdateMode="Conditional">
                                                    <ContentTemplate>
                                                <asp:Label ID="lblPartNo" runat="server" Width="300" Text="" Font-Size="Small" CssClass="lbl_dis"></asp:Label>
                                                 </ContentTemplate>
                                                </asp:UpdatePanel>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td height="10" colspan="4"></td>
                                        </tr>
                                        <tr>
                                            <td align="center" colspan="4">
                                                <asp:Label ID="lblErrMsg" runat="server" CssClass="error_msg"></asp:Label></td>
                                        </tr>
                                        <tr>
                                            <td colspan="4">
                                                <table border="0" cellpadding="0" cellspacing="0" width="600" align="center">
                                                    <tr>
                                                        <td height="5"></td>
                                                    </tr>
                                                    <tr>
                                                        <td align="center">
                                                            <asp:Button ID="btnSearch" CssClass="btn" runat="server" Text="Search" TabIndex="4"
                                                                OnClientClick="return fnSearchValidate();"></asp:Button>&nbsp;
                                                            <asp:Button ID="btnClear" runat="server" CssClass="btn" Text="Clear" TabIndex="5"
                                                                OnClientClick="return fnClear();"></asp:Button>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td height="15"></td>
                                                    </tr>
                                                </table>
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:UpdatePanel ID="updGrid" runat="server" UpdateMode="Conditional">
                            <ContentTemplate>
                                <table border="0" cellpadding="0" cellspacing="0" width="100%">
                                    <tr>
                                        <td>
                                            <dxwgv:ASPxGridView ID="gvwSerialNo" Settings-ShowTitlePanel="true" runat="server"
                                                DataSourceID="SerialNoSqlDataSource" ClientInstanceName="gvwSerialNo" Settings-ShowVerticalScrollBar="true"
                                                Settings-VerticalScrollableHeight="300" SettingsPager-Mode="ShowAllRecords" AutoGenerateColumns="true"
                                                KeyFieldName="ItemID" class="bor_table" align="center">
                                                <Columns>
                                                    <dxwgv:GridViewDataDateColumn FieldName="Date" Caption="Date" Width="100px" VisibleIndex="0" Settings-AllowAutoFilter="False">
                                                        <PropertiesDateEdit DisplayFormatString="dd-MMM-yyyy">
                                                        </PropertiesDateEdit>
                                                    </dxwgv:GridViewDataDateColumn>
                                                    <dxwgv:GridViewDataColumn FieldName="Branch - StockPoint" Width="200px" Caption="Branch - StockPoint"
                                                        VisibleIndex="1">
                                                    </dxwgv:GridViewDataColumn>
                                                    <dxwgv:GridViewDataColumn FieldName="Trans Type" Caption="Trans Type" Width="120px"
                                                        VisibleIndex="2">
                                                    </dxwgv:GridViewDataColumn>
                                                    <dxwgv:GridViewDataColumn FieldName="Type" Caption="Type" Width="100px" VisibleIndex="3">
                                                    </dxwgv:GridViewDataColumn>
                                                    <dxwgv:GridViewDataColumn FieldName="Name" Caption="Supplier/Customer/Branch" Width="220px"
                                                        VisibleIndex="4">
                                                    </dxwgv:GridViewDataColumn>
                                                    <dxwgv:GridViewDataColumn FieldName="VNo" Caption="V.No" Width="60px" VisibleIndex="5">
                                                        <DataItemTemplate>
                                                            <asp:HyperLink ID="hlkTrans" runat="server" Target="_blank" NavigateUrl='<%#Bind("PageUrl")%>'
                                                                Text='<%#Bind("VNo")%>'></asp:HyperLink>
                                                        </DataItemTemplate>
                                                    </dxwgv:GridViewDataColumn>
                                                    <dxwgv:GridViewDataColumn FieldName="QTY" Caption="QTY" Width="100px" VisibleIndex="6">
                                                    </dxwgv:GridViewDataColumn>
                                                    <dxwgv:GridViewDataColumn FieldName="ItemID" Caption="ItemID" Visible="false">
                                                    </dxwgv:GridViewDataColumn>
                                                    <dxwgv:GridViewDataColumn FieldName="SerialNo" Caption="SerialNo" Visible="false">
                                                    </dxwgv:GridViewDataColumn>
                                                </Columns>
                                                <Settings ShowFooter="True" ShowFilterRow="True" ShowFilterBar="Visible" ShowFilterRowMenu="True"
                                                    ShowGroupPanel="true" />
                                                <settingscustomizationwindow enabled="true" />
                                                <SettingsBehavior ColumnResizeMode="Control" />
                                                <SettingsDetail ExportMode="None" />
                                            </dxwgv:ASPxGridView>
                                        </td>
                                    </tr>
                                </table>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                </tr>
                <tr>
                    <td height="20"></td>
                </tr>
                <tr>
                    <td>
                        <table border="0" cellpadding="0" cellspacing="0" width="100%">
                            <tr>
                                <td>
                                    <dxwgv:ASPxGridViewExporter ID="gweSerialNo" GridViewID="gvwSerialNo" runat="server">
                                    </dxwgv:ASPxGridViewExporter>
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <table border="0" cellpadding="0" cellspacing="0" width="600" align="center">
                                        <tr>
                                            <td class="lbl" width="100">
                                                <asp:Label ID="lblEType" runat="server" Text="Export Type" Width="80"></asp:Label></td>
                                            <td width="130">
                                                <asp:DropDownList ID="cboExport" runat="server" CssClass="txtbox" TabIndex="6" Width="125">
                                                    <asp:ListItem Text="Select" Value="-1"></asp:ListItem>
                                                    <asp:ListItem Text="Csv" Value="1"></asp:ListItem>
                                                    <asp:ListItem Text="Pdf" Value="2"></asp:ListItem>
                                                    <asp:ListItem Text="Xls" Value="3"></asp:ListItem>
                                                    <asp:ListItem Text="Rtf" Value="4"></asp:ListItem>
                                                </asp:DropDownList>
                                            </td>
                                            <td width="370">
                                                <asp:Button runat="server" ID="btn_Export" CssClass="btn" OnClientClick="return fnExportclick();"
                                                    TabIndex="7" Text="Export"></asp:Button>
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:SqlDataSource ID="SerialNoSqlDataSource" ProviderName="System.Data.OleDb" SelectCommand="USP_S_10040_S_SerialNoTracking"
                            SelectCommandType="StoredProcedure" ConnectionString="<%$  appSettings:ConnectionInfo %>"
                            runat="server">
                            <SelectParameters>
                                <asp:Parameter Name="SerialNo" Type="STRING" DefaultValue="" />
                                <asp:Parameter Name="ItemID" Type="Int16" DefaultValue="0" />
                            </SelectParameters>
                        </asp:SqlDataSource>
                    </td>
                </tr>
                <tr>
                    <td height="20"></td>
                </tr>
            </table>
        </ContentTemplate>
        <Triggers>
            <asp:PostBackTrigger ControlID="btn_Export" />
        </Triggers>
    </asp:UpdatePanel>
    <br />
</asp:Content>
