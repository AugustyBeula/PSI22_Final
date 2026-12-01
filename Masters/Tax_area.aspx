<%@ Page Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false" CodeFile="Tax_area.aspx.vb" Inherits="Masters_Tax_area" Title="Tax Area" %>

<%@ Register TagPrefix="usrctrl" TagName="Color" Src="~/Usr_Ctrl/FocusColoring.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="AMDVC" Src="~/Usr_Ctrl/usrctrl_GENAMDVC_RightsVer2.ascx" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <br />
    <script language='javascript' type='text/javascript' src='../js/TaxArea.js?v=1.3'></script>
    <script language='javascript' src="../js/UsrCtrl.js"></script>
    <script language='javascript' src="../js/ideavalidation.js"></script>
    <asp:ScriptManager ID="ScriptManager1" EnablePartialRendering="true" runat="server">
        <Services>
            <asp:ServiceReference Path="~/webservice/TaxArea.asmx"></asp:ServiceReference>
        </Services>
    </asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <table border="0" cellpadding="0" cellspacing="0" width="500" align="center" class="bor_table">
                <tr>
                    <td class="head">Tax Area</td>
                </tr>
                <tr>
                    <td height="20">
                        <asp:HiddenField ID="hid_TaxAreaID" runat="Server"></asp:HiddenField>
                        <asp:HiddenField ID="hid_SessPostBack" runat="Server"></asp:HiddenField>
                        <asp:HiddenField ID="hid_TaxAreaName" runat="Server"></asp:HiddenField>
                    </td>
                </tr>
                <tr>
                    <td>
                        <table border="0" cellpadding="0" cellspacing="0" width="500">
                            <tr>
                                <td class="lbl" width="120">Tax Area</td>
                                <td>
                                    <asp:UpdatePanel ID="pnlTaxAreaName" runat="server" UpdateMode="Conditional">
                                        <ContentTemplate>
                                            <asp:TextBox ID="txtName" runat="server" CssClass="txtbox_name" MaxLength="50" TabIndex="1" Width="300"></asp:TextBox>
                                        </ContentTemplate>
                                    </asp:UpdatePanel>
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
                <tr>
                    <td height="15"></td>
                </tr>
                <tr>
                    <td>
                        <table border="0" cellpadding="0" cellspacing="0" width="500">
                            <tr>
                                <td width="125"></td>
                                <td>
                                    <asp:UpdatePanel ID="pnlgvwBranch" runat="server" UpdateMode="Conditional">
                                        <ContentTemplate>
                                            <asp:GridView ID="gvwBranches" runat="server" AutoGenerateColumns="False" Width="310px">
                                                <RowStyle CssClass="grd_content"></RowStyle>
                                                <HeaderStyle CssClass="grd_head"></HeaderStyle>
                                                <AlternatingRowStyle CssClass="grd_altcolrs"></AlternatingRowStyle>
                                                <Columns>
                                                    <asp:BoundField DataField="BranchID" HeaderText="BranchID" Visible="false"></asp:BoundField>
                                                    <asp:BoundField DataField="SNO" HeaderText="SNo."></asp:BoundField>
                                                    <asp:BoundField DataField="Name" HeaderText="Branch Name">
                                                        <ItemStyle CssClass="pad_grid_tax"></ItemStyle>
                                                    </asp:BoundField>
                                                </Columns>
                                            </asp:GridView>
                                        </ContentTemplate>
                                    </asp:UpdatePanel>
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
            </table>
            <usrctrl:Color ID="GridColor" runat="server"></usrctrl:Color>
        </ContentTemplate>
    </asp:UpdatePanel>
    <br />
</asp:Content>
