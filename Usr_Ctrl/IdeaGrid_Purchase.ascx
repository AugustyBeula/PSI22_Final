<%@ Control Language="VB" AutoEventWireup="false" CodeFile="IdeaGrid_Purchase.ascx.vb" Inherits="Usr_Ctrl_IdeaGrid_Purchase" %>
<%@ Register TagPrefix="usrctrl" TagName="SECOND" Src="IdeaGridVer21.ascx" %>
<!---IdeaGridVer6.ascx - working fine jan 18-->
<asp:UpdatePanel runat="server" ID="UpdatePanelSecond">
    <ContentTemplate>
        <table>
            <tr>
                <td>
                    <usrctrl:SECOND ID="SECONDLEVEL" runat="server"></usrctrl:SECOND>
                    <asp:HiddenField ID="HiddenSecondLevel" runat="server" OnValueChanged="sb_LoadItems" />
                    <asp:TextBox ID="txtChangeIndex" Text="0" runat="server" CssClass="hiddencol"></asp:TextBox>
                    <asp:TextBox ID="txtPostBackFlag" Text="0" runat="server" CssClass="hiddencol"></asp:TextBox>
                    <asp:HiddenField ID="hidMaxUomScale" runat="server" />
                    <asp:HiddenField ID="hidMaxBaseUomScale" runat="server" />
                </td>
            </tr>
        </table>
    </ContentTemplate>
</asp:UpdatePanel>
