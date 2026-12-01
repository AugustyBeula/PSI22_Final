<%@ Page Language="VB" MasterPageFile="~/General/MasterPage.master" AutoEventWireup="false" CodeFile="Complaint.aspx.vb" Inherits="Masters_Complaint" Title="Complaint" %>

<%@ Register Src="~/Usr_Ctrl/usrctrl_GENAMDVC_RightsVer1.1.ascx" TagName="usrctrl_GENAMDVC" TagPrefix="uc1" %>
<%@ Register TagPrefix="usrctrl" TagName="Color" Src="~/Usr_Ctrl/FocusColoring.ascx" %>
<%@ Register Assembly="System.Web.Extensions, Version=1.0.61025.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35" Namespace="System.Web.UI" TagPrefix="asp" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <asp:ScriptManager ID="ScriptManager1" runat="server">
        <Services>
            <asp:ServiceReference Path="~/webservice/ComplaintService.asmx"></asp:ServiceReference>
        </Services>
        <Scripts>
            <asp:ScriptReference Path="~/js/ideavalidation.js" />
            <asp:ScriptReference Path="~/js/Complaint.js?v=1.3" />
            <asp:ScriptReference Path="~/js/UsrCtrl.js" />
        </Scripts>
    </asp:ScriptManager>
    <br />
    <asp:UpdatePanel ID="UpdPnlComplaint" runat="server" UpdateMode="Conditional">
        <ContentTemplate>
            <table border="0" cellpadding="0" cellspacing="0" width="500" align="center" class="bor_table">
                <tr>
                    <td class="head">Complaint</td>
                </tr>
                <tr>
                    <td height="20">
                        <input id="h_txt_id" type="hidden" name="h_txt_Id" runat="server" /></td>
                </tr>
                <tr>
                    <td>
                        <table border="0" cellpadding="0" cellspacing="0" width="500">
                            <tr>
                                <td class="lbl" width="100">Name</td>
                                <td width="300">
                                    <asp:TextBox ID="txtName" runat="server" MaxLength="50" CssClass="txtbox_name" Width="300" TabIndex="1"></asp:TextBox></td>
                                <td width="100">
                                    <div id="divActive">
                                        <asp:CheckBox ID="chkActive" runat="server" CssClass="lblchkbox" Text="Active?" Visible="false" TabIndex="2"></asp:CheckBox></div>
                                </td>
                            </tr>
                            <tr>
                                <td height="5" colspan="3"></td>
                            </tr>
                            <tr>
                                <td class="lbl">Description</td>
                                <td colspan="2">
                                    <asp:TextBox ID="txt_description" CssClass="txtbox" runat="server" TextMode="MultiLine" Width="300" Height="40" TabIndex="3"></asp:TextBox></td>
                            </tr>
                            <tr>
                                <td height="5" colspan="3"></td>
                            </tr>
                            <tr>
                                <td class="lbl">Priority Level</td>
                                <td colspan="2">
                                    <asp:DropDownList ID="cboPriorityLevel" runat="server" CssClass="txtbox" Width="85" TabIndex="4">
                                        <asp:ListItem Value="-1">Select</asp:ListItem>
                                        <asp:ListItem Value="10">High-10</asp:ListItem>
                                        <asp:ListItem Value="5">Medium-5</asp:ListItem>
                                        <asp:ListItem Value="1">Low-1</asp:ListItem>
                                    </asp:DropDownList>
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
                <tr>
                    <td align="center">
                        <asp:Label ID="lbl_Msg" runat="server" Text=""></asp:Label></td>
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
    <br />
    <usrctrl:Color ID="GridColor" runat="server"></usrctrl:Color>
</asp:Content>

