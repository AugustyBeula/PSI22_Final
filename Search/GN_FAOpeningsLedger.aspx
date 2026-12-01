<%@ Page Language="VB" MasterPageFile="~/General/MasterPage.master" AutoEventWireup="false" CodeFile="GN_FAOpeningsLedger.aspx.vb" Inherits="Search_GN_FAOpeningsLedger" %>

<%@ Register TagPrefix="usrctrl" TagName="SearchList" Src="~/Usr_Ctrl/UsrCtrl_SearchListVer2.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="Color" Src="~/Usr_Ctrl/FocusColoring.ascx" %>

<%--<%@ Register TagPrefix="usrctrl" TagName="Header"	Src="~/usr_ctrl/searchheader.ascx"%>
<%@ Register TagPrefix="usrctrl" TagName="Footer"	Src="~/usr_ctrl/Footer.ascx"%>
--%>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <br />
    <script language='javascript' src="../js/OpeningLedger.js"></script>
    <link href="../css/stylz.css" type="text/css" rel="stylesheet">

    <asp:ScriptManager ID="ScriptManager1" runat="server">
        <Services>
            <asp:ServiceReference Path="~/WebService/SearchList.asmx"></asp:ServiceReference>
        </Services>
    </asp:ScriptManager>
    <div>
        <table border="0" cellpadding="0" cellspacing="0" width="100%">
            <tr>
                <td><%--<usrctrl:header id="header" runat="server"></usrctrl:header>--%></td>
            </tr>
            <tr>
                <td height="30"></td>
            </tr>
            <tr>
                <td>
                    <table border="0" cellpadding="0" cellspacing="0" width="600" bgcolor="#ebf3fb" class="bor_table" align="center">
                        <tr>
                            <td class="head" bgcolor="#3c7eae">Ledger Search </td>
                        </tr>
                        <tr>
                            <td height="20"></td>
                        </tr>
                        <tr>
                            <td>
                                <table border="0" cellpadding="0" cellspacing="0" width="40%" align="center">
                                    <tr>
                                        <td>
                                            <asp:Button ID="btnCollapx" CssClass="btn" Text="Collapse All" runat="server" TabIndex="1" /></td>
                                        <td>
                                            <asp:Button ID="btnExpand" CssClass="btn" Text="Expand All" runat="server" TabIndex="2" /></td>
                                        <td>
                                            <asp:Button ID="btnBack" CssClass="btn" Text="Back" runat="server" TabIndex="3" /></td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                        <tr>
                            <td height="15" colspan="3"></td>
                        </tr>
                        <tr>
                            <td>
                                <table border="0" cellpadding="0" cellspacing="0" width="100%">
                                    <tr>
                                        <td class="lbl" width="30%">Search Ledger</td>
                                        <td width="43%">
                                            <usrctrl:SearchList ID="usrctrlLedger" runat="server" UsrCtrlWidth="250" MaxLength="50" ListHeight="170" DelayTime="250" ItemSelectedJsFn="fnLedgerselected();" WebFunctionName="GetLedgerOpen" WebServiceName="SearchList" TabIndex="4"></usrctrl:SearchList>
                                        </td>
                                        <td>
                                            <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="btn" TabIndex="5"></asp:Button></td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                        <tr>
                            <td></td>
                        </tr>
                        <tr>
                            <td>
                                <asp:HiddenField ID="hid_LedgerID" runat="server" />
                                <asp:HiddenField ID="hid_LedgerIDName" runat="server" />
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:HiddenField ID="hid_LedgerChange" runat="server" />
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:TextBox ID="txtSearch" runat="server" CssClass="hiddencol" Text="Tax Collections"></asp:TextBox>
                                <asp:TextBox ID="txtLedgerID" runat="server" CssClass="hiddencol" Text="18"></asp:TextBox>
                                <asp:TextBox ID="txtGroupLevel" runat="server" CssClass="hiddencol" Text="1"></asp:TextBox>
                                <asp:TextBox ID="txtLAIE" runat="server" CssClass="hiddencol" Text="76"></asp:TextBox>
                                <asp:Label ID="Label1" runat="server"></asp:Label></td>
                        </tr>
                        <tr>
                            <td>
                                <asp:TreeView ID="TVLedger" ExpandDepth="0" PopulateNodesFromClient="true" ShowLines="true" ShowExpandCollapse="true" runat="server" CssClass="tree_level">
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
                            <td height="10"></td>
                        </tr>
                        <tr>
                            <td align="center">
                                <asp:Label ID="lblerrmsg" runat="server" CssClass="error_msg"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td height="10"></td>
                        </tr>
                    </table>
                </td>
            </tr>
            <tr>
                <td height="30"></td>
            </tr>
            <tr>
                <td><%--<usrctrl:footer id="Footer" runat="server"></usrctrl:footer>--%></td>
            </tr>
        </table>
    </div>
    <usrctrl:Color ID="GridColor" runat="server"></usrctrl:Color>
    <br />
</asp:Content>
