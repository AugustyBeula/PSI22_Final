<%@ Page Language="VB" MasterPageFile="~/General/MasterPage.master" AutoEventWireup="false" CodeFile="Stock_Point.aspx.vb" Inherits="Masters_Stock_Point" Title="Stock Point" %>

<%@ Register TagPrefix="usrctrl" TagName="Color" Src="~/Usr_Ctrl/FocusColoring.ascx" %>
<%@ Register Src="~/Usr_Ctrl/usrctrl_GENAMDVC_RightsVer1.1.ascx" TagName="usrctrl_GENAMDVC" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script language='javascript' src="../js/UsrCtrl.js"></script>
    <asp:ScriptManager ID="ScriptManager1" runat="server">
        <Services>
            <asp:ServiceReference Path="~/webservice/StockPointService.asmx"></asp:ServiceReference>
        </Services>
        <Scripts>
            <asp:ScriptReference Path="~/js/StockPoint.js?v=1.6"></asp:ScriptReference>
            <asp:ScriptReference Path="~/js/ideavalidation.js" />
        </Scripts>
    </asp:ScriptManager>
    <br />
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <table border="0" cellpadding="0" cellspacing="0" width="500" class="bor_table" align="center">
                <tr>
                    <td class="head">Stock Point</td>
                </tr>
                <tr>
                    <td height="20">
                        <input id="h_txt_id" type="hidden" runat="server" />
                        <asp:HiddenField ID="hidpopincharge" runat="server"></asp:HiddenField>
                    </td>
                </tr>
                <tr>
                    <td>
                        <table border="0" cellpadding="0" cellspacing="0" width="500">
                            <tr>
                                <td class="lbl" width="100">Name</td>
                                <td width="300">
                                    <asp:TextBox ID="txtName" runat="server" MaxLength="50" CssClass="txtbox_name" TabIndex="1" Width="300"></asp:TextBox></td>
                                <td width="100">
                                    <div id="divActive">
                                        <asp:CheckBox ID="chkActive" runat="server" CssClass="lblchkbox" Text="Active?" Visible="false" TabIndex="2"></asp:CheckBox></div>
                                </td>
                            </tr>
                            <tr>
                                <td height="5" colspan="3"></td>
                            </tr>
                            <tr>
                                <td class="lbl">Branch</td>
                                <td colspan="2">
                                    <asp:DropDownList ID="cboBranch" runat="server" CssClass="txtbox" Width="205" TabIndex="3"></asp:DropDownList></td>
                            </tr>
                            <tr>
                                <td height="5" colspan="3"></td>
                            </tr>
                            <tr>
                                <td class="lbl">Incharge</td>
                                <td colspan="3">
                                    <asp:UpdatePanel ID="UpdatePanel2" runat="server">
                                        <ContentTemplate>
                                            <asp:DropDownList ID="cboIncharge" runat="server" CssClass="txtbox" Width="205" TabIndex="4">
                                                <asp:ListItem Value="-1" Text="Select"></asp:ListItem>
                                            </asp:DropDownList>
                                        </ContentTemplate>
                                    </asp:UpdatePanel>
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
                <tr>
                    <td height="20"></td>
                </tr>
                <tr>
                    <td align="center">
                        <uc1:usrctrl_GENAMDVC ID="AMDVC" runat="server"></uc1:usrctrl_GENAMDVC>
                    </td>
                </tr>
                <tr>
                    <td height="5"></td>
                </tr>
            </table>
        </ContentTemplate>
    </asp:UpdatePanel>
    <usrctrl:Color ID="GridColor" runat="server"></usrctrl:Color>
    <br />
</asp:Content>

