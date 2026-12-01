<%@ Page Language="VB" MasterPageFile="~/General/MasterPage.master" AutoEventWireup="false" CodeFile="SearchLedger.aspx.vb" Inherits="Search_SearchLedger" Title="Search Ledger" %>

<%@ Register TagPrefix="usrctrl" TagName="SearchList" Src="~/Usr_Ctrl/UsrCtrl_SearchListVer2.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="Color" Src="~/Usr_Ctrl/FocusColoring.ascx" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <br />
    <script language='javascript' src="../js/Ledger.js"></script>
    <script language='javascript' src="../js/UsrCtrl.js"></script>
    <asp:ScriptManager ID="ScriptManager1" EnablePartialRendering="true" runat="server">
        <Services>
            <asp:ServiceReference Path="~/WebService/SearchList.asmx"></asp:ServiceReference>
        </Services>
    </asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanelTree" runat="server" UpdateMode="conditional">
        <ContentTemplate>
            <table border="0" cellpadding="0" cellspacing="0" width="600" class="bor_table" align="center">
                <tr>
                    <td class="head">Ledger Search </td>
                </tr>
                <tr>
                    <td height="20">
                        <asp:HiddenField ID="hid_LedgerID" runat="server"></asp:HiddenField>
                        <asp:HiddenField ID="hid_LedgerChange" runat="server"></asp:HiddenField>
                        <asp:TextBox ID="txtSearch" runat="server" Text="Tax Collections" CssClass="hiddencol"></asp:TextBox>
                        <asp:TextBox ID="txtLedgerID" runat="server" Text="18" CssClass="hiddencol"></asp:TextBox>
                        <asp:TextBox ID="txtGroupLevel" runat="server" Text="1" CssClass="hiddencol"></asp:TextBox>
                        <asp:TextBox ID="txtLAIE" runat="server" Text="76" CssClass="hiddencol"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td>
                        <table border="0" cellpadding="0" cellspacing="0" width="260" align="center">
                            <tr>
                                <td>
                                    <asp:Button ID="btnCollapx" runat="server" Text="Collapse All" CssClass="btn" Width="80" TabIndex="4"></asp:Button></td>
                                <td>
                                    <asp:Button ID="btnExpand" runat="server" Text="Expand All" CssClass="btn" Width="80" TabIndex="5"></asp:Button></td>
                                <td>
                                    <asp:Button ID="btnBack" runat="server" Text="Back" CssClass="btn" Width="80" TabIndex="6"></asp:Button></td>
                            </tr>
                            <tr>
                                <td height="20" colspan="3"></td>
                            </tr>
                        </table>
                    </td>
                </tr>
                <tr>
                    <td>
                        <table border="0" cellpadding="0" cellspacing="0" width="600">
                            <tr>
                                <td class="lbl" width="135">Ledger Search</td>
                                <td width="265">
                                    <usrctrl:SearchList ID="usrctrlLedger" runat="server" WebServiceName="SearchList" WebFunctionName="GetLedgerOpen" ItemSelectedJsFn="fnLedgerselected();" DelayTime="250" ListHeight="75" MaxLength="50" UsrCtrlWidth="255" TabIndex="1"></usrctrl:SearchList>
                                </td>
                                <td width="65">
                                    <asp:Button ID="btnSelect" runat="server" OnClientClick="return fnValidateSelect();" Text="Select" CssClass="btn" Width="60" TabIndex="2"></asp:Button></td>
                                <td width="70"><%--<asp:Button id="btnBack" runat="server" Text="Back" CssClass="btn" Width="60" TabIndex="6"></asp:Button>--%></td>
                                <td width="65">
                                    <asp:Button ID="btnSearch" Visible="false" runat="server" Text="Search" CssClass="btn" Width="60" TabIndex="2"></asp:Button></td>
                            </tr>
                            <tr>
                                <td colspan="3">
                                    <asp:Label ID="lblerrmsg" runat="server"></asp:Label></td>
                            </tr>
                            <tr>
                                <td height="10" colspan="3"></td>
                            </tr>
                            <tr>
                                <td colspan="3">
                                    <asp:TreeView ID="TVLedger" runat="server" CssClass="tree_level" ExpandDepth="0" PopulateNodesFromClient="true" ShowLines="true" ShowExpandCollapse="true" TabIndex="3">
                                        <Nodes>
                                            <asp:TreeNode Text="Ledgers" Value="P" Expanded="true">
                                                <asp:TreeNode Text="Liabilities" Value="L" PopulateOnDemand="true"></asp:TreeNode>
                                                <asp:TreeNode Text="Assets" Value="A" PopulateOnDemand="true"></asp:TreeNode>
                                                <asp:TreeNode Text="Incomes" Value="I" PopulateOnDemand="true"></asp:TreeNode>
                                                <asp:TreeNode Text="Expenses" Value="E" PopulateOnDemand="true"></asp:TreeNode>
                                            </asp:TreeNode>
                                        </Nodes>
                                    </asp:TreeView>
                                </td>
                            </tr>
                            <tr>
                                <td height="10" colspan="3"></td>
                            </tr>
                        </table>
                    </td>
                </tr>
            </table>
        </ContentTemplate>
    </asp:UpdatePanel>
    <usrctrl:Color ID="GridColor" runat="server"></usrctrl:Color>
    <br />
</asp:Content>

