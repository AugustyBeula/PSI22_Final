<%@ Page Language="VB" MasterPageFile="~/General/MasterPage.master" AutoEventWireup="false" CodeFile="OptionSettings.aspx.vb" Inherits="Masters_OptionSettings" Title="aOptions Settings" %>

<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dxtc" %>
<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dxwgv" %>

<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dxe" %>
<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dxw" %>


<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script type="text/javascript" language="javascript" src="../js/UsrCtrl.js"></script>
    <script type="text/javascript">
        function fnvalidateExport() {
            var cboExport = document.getElementById('IdeatecMaster_ContentPlaceHolder1_cboExport');
            if (cboExport.value == -1) {
                alert("Export Type");
                return false;
            }
        }

        function cancelBack(s, e) {
            var ev = e.htmlEvent;
            if (ev.keyCode == 8) {
                ev.keyCode = 0;
            }
        }

    </script>

    <br />
    <table border="0" cellpadding="0" cellspacing="0" width="853" class="bor_table" align="center">
        <tr>
            <td class="head">aOptions Settings</td>
        </tr>

        <tr>
            <td height="20"></td>
        </tr>
        <tr>
            <td>
                <asp:Label runat="server" ID="lblErrMsg" CssClass="error_msg"></asp:Label></td>
        </tr>
        <tr>
            <td height="10"></td>
        </tr>
        <tr>
            <td align="center">
                <dxwgv:ASPxGridView ID="gvwSettings" ClientInstanceName="gvwSettings" runat="server"
                    KeyFieldName="Key" AutoGenerateColumns="False" SettingsPager-PageSize="10">
                    <SettingsEditing Mode="EditForm" NewItemRowPosition="Bottom" PopupEditFormWidth="600" />
                    <Columns>

                        <dxwgv:GridViewDataColumn FieldName="Key" Caption="Key" ReadOnly="true" VisibleIndex="1"
                            Width="50">
                            <EditFormSettings VisibleIndex="1" ColumnSpan="1" CaptionLocation="default" Caption="Key :" />
                            <EditCellStyle HorizontalAlign="Left">
                            </EditCellStyle>
                            <EditFormCaptionStyle HorizontalAlign="Center" VerticalAlign="Middle">
                            </EditFormCaptionStyle>
                            <EditItemTemplate>
                                <asp:Label ID="lblKey" runat="server" Text='<%# Bind("Key") %>'></asp:Label>
                            </EditItemTemplate>
                            <HeaderStyle HorizontalAlign="Center" />
                            <CellStyle HorizontalAlign="Left">
                            </CellStyle>

                        </dxwgv:GridViewDataColumn>
                        <dxwgv:GridViewDataColumn FieldName="Description" Caption="Description" VisibleIndex="2"
                            Width="250">
                            <EditFormSettings VisibleIndex="2" ColumnSpan="1" CaptionLocation="default" Caption="Description :" />
                            <EditCellStyle HorizontalAlign="Left">
                            </EditCellStyle>
                            <EditFormCaptionStyle HorizontalAlign="Justify" VerticalAlign="Middle">
                            </EditFormCaptionStyle>
                            <EditItemTemplate>
                                <asp:Label ID="lblDescription" runat="server" Text='<%# Bind("Description") %>'></asp:Label>
                            </EditItemTemplate>
                            <HeaderStyle HorizontalAlign="Center" />
                            <CellStyle HorizontalAlign="Left">
                            </CellStyle>

                        </dxwgv:GridViewDataColumn>
                        <dxwgv:GridViewDataColumn FieldName="Value" Caption="Value" VisibleIndex="3"
                            Width="250">
                            <EditFormSettings VisibleIndex="2" />
                            <HeaderStyle HorizontalAlign="Center" />
                            <CellStyle HorizontalAlign="Left">
                            </CellStyle>
                        </dxwgv:GridViewDataColumn>
                        <dxwgv:GridViewCommandColumn Caption="Edit" ShowEditButton="true" VisibleIndex="4" Width="50">
                        </dxwgv:GridViewCommandColumn>

                    </Columns>

                    <Settings ShowFooter="True" ShowFilterRow="True" ShowFilterBar="Visible" ShowFilterRowMenu="True"
                        ShowGroupPanel="False" ShowHeaderFilterButton="True" />
                    <Styles>
                        <Header BackColor="#3c7eae" Font-Bold="True" ForeColor="White">
                        </Header>
                        <AlternatingRow BackColor="#B1D6FA">
                        </AlternatingRow>
                        <Footer BackColor="#3c7eae" ForeColor="White" HorizontalAlign="Right">
                        </Footer>
                    </Styles>
                </dxwgv:ASPxGridView>
            </td>
        </tr>
        <tr>
            <td height="20"></td>
        </tr>
        <tr>
            <td align="center">
                <table cellspacing="0" cellpadding="0" border="0" align="center" width="280">
                    <tr>
                        <td>
                            <dxwgv:ASPxGridViewExporter ID="gveSettingMaster" GridViewID="gvwSettings" MaxColumnWidth="500"
                                TopMargin="30" LeftMargin="30" RightMargin="30" BottomMargin="20" runat="server">
                                <PageHeader>
                                    <Font Size="Smaller"></Font>
                                </PageHeader>
                                <PageFooter>
                                    <Font Size="Smaller"></Font>
                                </PageFooter>
                            </dxwgv:ASPxGridViewExporter>
                        </td>
                        <td class="lbl">
                            <asp:Label ID="lblEType" runat="server" Text="Export Type"></asp:Label></td>
                        <td>
                            <asp:DropDownList ID="cboExport" runat="server" CssClass="txtbox">
                                <%--<asp:ListItem Text="Select" Value="-1"></asp:ListItem>--%>
                                <%-- <asp:ListItem Text="Csv" Value="1"></asp:ListItem>--%>
                                <asp:ListItem Text="Pdf" Value="2" Selected="True"></asp:ListItem>
                                <asp:ListItem Text="Xls" Value="3"></asp:ListItem>
                                <%--<asp:ListItem Text="Rtf" Value="4"></asp:ListItem>--%>
                            </asp:DropDownList>
                        </td>
                        <td>
                            <asp:Button runat="server" ID="btn_Export" CssClass="btn" Text="Export" OnClientClick="return fnvalidateExport();"></asp:Button>
                        </td>
                    </tr>
                    <tr>
                        <td height="15"></td>
                    </tr>
                </table>
            </td>
        </tr>
    </table>
    <asp:SqlDataSource ID="DSrcOptions" runat="server" ConnectionString="<%$ appSettings:ConnectionInfo %>"
        ProviderName="System.Data.OleDb" SelectCommand="USP_00112_S_Options" SelectCommandType="StoredProcedure"
        UpdateCommand="USP_00113_U_Options" UpdateCommandType="StoredProcedure">
        <SelectParameters></SelectParameters>
        <UpdateParameters>
            <asp:Parameter Name="Value" Type="String" DefaultValue="*" />
            <asp:Parameter Name="Key" Type="Int32" />
        </UpdateParameters>

    </asp:SqlDataSource>
    <br />
</asp:Content>

