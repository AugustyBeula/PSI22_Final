<%@ Page Language="VB" MasterPageFile="~/General/MasterPage.master" AutoEventWireup="false"
    CodeFile="Tax.aspx.vb" Inherits="Masters_Tax" Title="Tax" %>

<%@ Register Assembly="System.Web.Extensions, Version=1.0.61025.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35"
    Namespace="System.Web.UI" TagPrefix="asp" %>
<%@ Register TagPrefix="usrctrl" TagName="Color" Src="~/Usr_Ctrl/FocusColoring.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="AMDVC" Src="~/Usr_Ctrl/usrctrl_GENAMDVC_RightsVer1.1.ascx" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <br />

    <script language='javascript' type='text/javascript' src='../js/Tax.js'></script>

    <script language='javascript' src="../js/UsrCtrl.js"></script>

    <asp:ScriptManager ID="ScriptManager1" EnablePartialRendering="true" runat="server">
        <Services>
            <asp:ServiceReference Path="~/webservice/taxService.asmx"></asp:ServiceReference>
        </Services>
    </asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <table border="0" cellpadding="0" cellspacing="0" width="500" align="center" class="bor_table">
                <tr>
                    <td class="head">Tax
                    </td>
                </tr>
                <tr>
                    <td height="20">
                        <input id="hid_id" type="hidden" runat="server" />
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:HiddenField ID="hid_rblVat" runat="server"></asp:HiddenField>
                    </td>
                </tr>
                <tr>
                    <td>
                        <table border="0" cellpadding="0" cellspacing="0" width="500">
                            <tr>
                                <td class="lbl" width="100">Name
                                </td>
                                <td width="300">
                                    <asp:TextBox ID="txtName" TabIndex="1" runat="server" CssClass="txtbox_name" MaxLength="50"
                                        Width="300"></asp:TextBox>
                                </td>
                                <td width="100">
                                    <div id="divActive">
                                        <asp:CheckBox ID="chkActive" TabIndex="2" runat="server" CssClass="lblchkbox" Text="Active?"
                                            Visible="false"></asp:CheckBox>
                                    </div>
                                </td>
                            </tr>
                            <tr>
                                <td height="5" colspan="3"></td>
                            </tr>
                            <tr>
                                <td class="lbl">Tax
                                </td>
                                <td class="lbl_dis">
                                    <asp:TextBox ID="txtTax" TabIndex="3" onkeypress="return PrecessKeyDecimal(this,event)"
                                        runat="server" CssClass="txtbox" MaxLength="5" Width="50"></asp:TextBox>
                                    %&nbsp;&nbsp;<asp:Label ID="lblTaxType" runat="server" CssClass="lbl" Text="Tax Type"></asp:Label>
                                    <asp:DropDownList ID="CboVAT" TabIndex="4" runat="server" CssClass="txtbox" Width="80">
                                        <asp:ListItem Value="-1">Select</asp:ListItem>
                                        <asp:ListItem Value="0">Non Vat</asp:ListItem>
                                        <asp:ListItem Value="1">Is Vat</asp:ListItem>
                                        <asp:ListItem Value="2">Import</asp:ListItem>
                                        <asp:ListItem Value="3">GST</asp:ListItem>
                                    </asp:DropDownList>
                                    <%--<asp:CheckBox id="chkVAT" tabIndex=4 runat="server" CssClass="lblchkbox" Text="VAT"></asp:CheckBox>
                                    --%>
                                    <%--<asp:RadioButtonList id="rbl_VAT" runat="server" OnClick="fnselChanVat();" >
<asp:ListItem Text="Cst" Value="0">
        </asp:ListItem>
        <asp:ListItem Text="Vat" Value="1">
        </asp:ListItem>
        <asp:ListItem Text="Import" Value="2">
        </asp:ListItem>
</asp:RadioButtonList>--%>
                                    <%--<asp:RadioButton ID="rb_cst" runat="server" Text="Cst" GroupName="vatPercent" ></asp:RadioButton>
 <asp:RadioButton ID="rb_vat" runat="server" Text="Vat" GroupName="vatPercent" ></asp:RadioButton>
 <asp:RadioButton ID="rb_import" runat="server" Text="Import" GroupName="vatPercent" ></asp:RadioButton>--%>
                                </td>
                            </tr>
                            <tr>
                                <td height="5" colspan="3"></td>
                            </tr>
                            <tr>
                                <td class="lbl">Classification
                                </td>
                                <td>
                                    <asp:DropDownList ID="CboClassification" TabIndex="5" runat="server" CssClass="txtbox"
                                        Enabled="false" Width="120">
                                        <asp:ListItem Value="-1">Select</asp:ListItem>
                                        <asp:ListItem Value="1" Selected="True">GST</asp:ListItem>
                                        <asp:ListItem Value="2">Non GST</asp:ListItem>
                                        <asp:ListItem Value="3">GST Exempted</asp:ListItem>
                                    </asp:DropDownList>
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
                <tr>
                    <td height="15"></td>
                </tr>
                <tr>
                    <td align="center">
                        <usrctrl:AMDVC ID="AMDVC" runat="server"></usrctrl:AMDVC>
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
