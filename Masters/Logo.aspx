<%@ Page Language="VB" AutoEventWireup="false" MasterPageFile="~/General/MasterPage.master" CodeFile="Logo.aspx.vb" Inherits="Masters_Logo" Title="Logo Conversion" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script language='JavaScript' type='text/javascript' src="../js/Logo.js?v=1.1"></script>
    <asp:HiddenField ID="hidLogo" runat="server" />
    <asp:HiddenField ID="hidLogoImage" runat="server"></asp:HiddenField>
    <br />

    <asp:ScriptManager ID="ScriptManager1" EnablePartialRendering="true" runat="server">
        <Services>
            <asp:ServiceReference Path="~/App_Code/CompanyService.vb" />
        </Services>
    </asp:ScriptManager>

    <asp:UpdatePanel ID="UpdatePanelSecond" runat="server" UpdateMode="Conditional" ChildrenAsTriggers="false">
        <ContentTemplate>
            <table border="0" cellpadding="0" cellspacing="0" width="600" class="bor_table" align="center">
                <tr>
                    <td class="head">Logo Conversion</td>
                </tr>
                <tr>
                    <td>
                        <asp:UpdatePanel ID="UpnlLogo" runat="server" ChildrenAsTriggers="false" UpdateMode="Conditional">
                            <ContentTemplate>
                                <table>
                                    <tr>
                                        <td height="5" colspan="2">&nbsp;</td>
                                    </tr>
                                    <tr>
                                        <td class="lbl" width="65">&nbsp;
                                        </td>
                                        <td>
                                            <asp:FileUpload ID="fileupload" runat="server" onchange="Logo();" />
                                        </td>
                                        <td>
                                            <asp:Button ID="btnUpdate" runat="server" Text="Update" TabIndex="8" CssClass="btn"></asp:Button></td>
                                        <td>
                                            <table>
                                                <tr>
                                                    <td height="5" colspan="2"></td>
                                                </tr>
                                                <tr>
                                                    <td colspan="2" align="center">
                                                        <table>
                                                            <tr>
                                                                <td>
                                                                    <asp:Image ID="LogoPv" runat="server" />
                                                                </td>
                                                                <td></td>
                                                            </tr>
                                                        </table>
                                                    </td>
                                                </tr>
                                            </table>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td width="65"></td>
                                        <td>
                                            <asp:Label ID="lblErr" runat="server" CssClass="error_msg" Text="" /></td>
                                        <%--<label id="lblErr" style="font-size: 12px; color: Red; display: none; font-weight: bold"></label>--%>
                                    </tr>
                                    <tr>
                                        <td height="5"></td>
                                    </tr>
                                </table>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                </tr>
            </table>
        </ContentTemplate>
    </asp:UpdatePanel>
    <br />
</asp:Content>
