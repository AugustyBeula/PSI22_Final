<%@ Page Title="Module Form Property" Language="VB" MasterPageFile="~/General/MasterPage.master" AutoEventWireup="false" CodeFile="Module_Form_Property.aspx.vb" Inherits="Masters_Module_Form_Property" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <br />
    <asp:ScriptManager ID="ScriptManager1" runat="server">
        <Services>
            <asp:ServiceReference Path="~/webservice/SearchList.asmx"></asp:ServiceReference>
        </Services>
    </asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <asp:HiddenField ID="hid_ModID" runat="server"></asp:HiddenField>
            <table class="bor_table" cellspacing="0" cellpadding="0" width="70%" align="center"
                bgcolor="#ebf3fb" border="0">
                <tbody>
                    <tr>
                        <td class="head" bgcolor="#3c7eae" colspan="4">Module Form Property
                        </td>
                    </tr>
                    <tr>
                        <td colspan="4" height="20"></td>
                    </tr>
                    <tr>
                        <td align="center" colspan="4">
                            <dx:ASPxGridView ID="grd_MFProperty" runat="server" ClientInstanceName="grd_MFProperty" SettingsBehavior-AllowHeaderFilter="false" SettingsBehavior-AllowSort="false"
                                AutoGenerateColumns="false" EnableViewState="true" TabIndex="0" Styles-Header-BackColor="#3c7eae" Styles-Header-ForeColor="White" Styles-Header-Font-Bold="true" SettingsPager-Mode="ShowAllRecords">
                                <Columns>
                                    <dx:GridViewDataColumn Caption="S.No" VisibleIndex="1" Width="10px" Settings-AllowSort="False">
                                        <Settings AllowSort="False" AllowAutoFilter="False" AllowGroup="False" AllowFilterBySearchPanel="False" ShowInFilterControl="False" AllowHeaderFilter="False" />
                                        <HeaderStyle HorizontalAlign="Center" />
                                        <CellStyle HorizontalAlign="Center">
                                        </CellStyle>
                                    </dx:GridViewDataColumn>
                                    <dx:GridViewDataColumn Caption="FormPropertyID" FieldName="FormPropertyID" Visible="false"
                                        Width="100px">
                                        <HeaderStyle HorizontalAlign="Center" />
                                        <CellStyle HorizontalAlign="Left">
                                        </CellStyle>
                                    </dx:GridViewDataColumn>
                                    <dx:GridViewDataColumn Caption="Form Description" FieldName="FormDescription" VisibleIndex="2"
                                        Width="300px">
                                        <HeaderStyle HorizontalAlign="Center" />
                                        <CellStyle HorizontalAlign="Left">
                                        </CellStyle>
                                    </dx:GridViewDataColumn>
                                    <dx:GridViewDataColumn Caption="FormModuleID" FieldName="FormModuleID" Visible="false"
                                        Width="100px">
                                        <HeaderStyle HorizontalAlign="Center" />
                                        <CellStyle HorizontalAlign="Left">
                                        </CellStyle>
                                    </dx:GridViewDataColumn>
                                    <dx:GridViewDataColumn Caption="FormPropertyGroupText" FieldName="FormPropertyGroupText" Visible="false"
                                        Width="100px">
                                        <HeaderStyle HorizontalAlign="Center" />
                                        <CellStyle HorizontalAlign="Left">
                                        </CellStyle>
                                    </dx:GridViewDataColumn>
                                    <dx:GridViewDataColumn Caption="Form Property Group" FieldName="FormPropertyGroup" VisibleIndex="3" Width="150px" Settings-AllowAutoFilter="False" Settings-AllowHeaderFilter="False">
                                        <DataItemTemplate>
                                            <dx:ASPxComboBox CssClass="txtbox" ID="cmbFormPropertyGroup" ClientInstanceName="cmbFormPropertyGroup" runat="server" OnInit="cmbFormPropertyGroup_Init" TextField="PropertyGroup" ValueField="PropertyGroup"
                                                Width="140px" ValueType="System.String" EnableCallbackMode="true">
                                            </dx:ASPxComboBox>
                                        </DataItemTemplate>
                                        <HeaderStyle HorizontalAlign="center" />
                                        <CellStyle HorizontalAlign="center">
                                        </CellStyle>
                                    </dx:GridViewDataColumn>
                                </Columns>
                                <Styles>
                                    <Header BackColor="#3C7FAF" Font-Bold="True" ForeColor="White">
                                    </Header>
                                    <AlternatingRow BackColor="#B1D6FA">
                                    </AlternatingRow>
                                    <Footer BackColor="#3C7FAF" ForeColor="White" HorizontalAlign="left">
                                    </Footer>
                                </Styles>
                            </dx:ASPxGridView>
                        </td>
                    </tr>
                    <tr>
                        <td style="height: 13px"></td>
                    </tr>
                    <tr>
                        <td align="center" colspan="4">
                            <asp:Button ID="btn_Add" runat="server" CssClass="btn" Text="Save" BorderWidth="1px" TabIndex="3"></asp:Button>
                            <asp:Button ID="btn_clear" runat="server" CssClass="btn"
                                Text="Clear" BorderWidth="1px" TabIndex="5"></asp:Button>
                        </td>
                    </tr>
                    <tr>
                        <td height="10" align="center">
                            <asp:Label ID="lblErrormsg" runat="server" CssClass="error_msg" Text=""></asp:Label>
                        </td>
                    </tr>
                </tbody>
            </table>
        </ContentTemplate>
    </asp:UpdatePanel>
    <br />
</asp:Content>

