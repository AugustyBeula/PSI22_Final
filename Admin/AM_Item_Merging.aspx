<%@ Page Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false" CodeFile="AM_Item_Merging.aspx.vb" Inherits="Admin_AM_Item_Merging" Title="Item Merging" %>

<%@ Register TagPrefix="usrctrl" TagName="Color" Src="~/Usr_Ctrl/FocusColoring.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="SearchList" Src="~/Usr_Ctrl/UsrCtrl_SearchListVer2.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="GRIDSOR" Src="~/Usr_Ctrl/IdeaGrid_Purchase.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="GRIDDES" Src="~/Usr_Ctrl/IdeaGrid_Sales.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="AMDVC" Src="~/Usr_Ctrl/usrctrl_GENAMDVC_RightsVer2.ascx" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <br />
    <asp:ScriptManager ID="ScriptManager1" runat="server">
        <Services>
            <asp:ServiceReference Path="~\WebService\ItemMerging.asmx"></asp:ServiceReference>
        </Services>
    </asp:ScriptManager>
    <script language='javascript' src="../js/ideavalidation.js"></script>
    <script language='javascript' src="../js/calendar.js"></script>
    <script language='javascript' src="../js/calendar-en.js"></script>
    <script language='javascript' src="../js/calendar-setup.js"></script>
    <script language='javascript' src="../js/ItemMerging.js?v=1"></script>
    <script language='javascript' src="../js/UsrCtrl.js"></script>
    <asp:UpdatePanel ID="pnlItemMerging" runat="server" ChildrenAsTriggers="False" UpdateMode="Conditional">
        <ContentTemplate>
            <div id="divElements" runat="server">
                <table class="bor_table" cellspacing="0" cellpadding="0" width="800" align="center" border="0">
                    <tbody>
                        <tr>
                            <td class="head">Item Merging</td>
                        </tr>
                        <tr>
                            <td height="20"></td>
                        </tr>
                        <tr>
                            <td>
                                <table cellspacing="0" cellpadding="0" width="800" border="0">
                                    <tbody>
                                        <tr>
                                            <td class="lbl">Property Group</td>
                                            <td>
                                                <asp:DropDownList ID="cboPropertyGroup" runat="server" __designer:wfdid="w87" Width="305" CssClass="txtbox" onchange="fnPropretyGroup();"></asp:DropDownList></td>
                                        </tr>
                                        <tr>
                                            <td colspan="2" height="5"></td>
                                        </tr>
                                        <tr>
                                            <td style="height: 19px" align="center" colspan="2">
                                                <table cellspacing="0" cellpadding="0" width="900" border="0">
                                                    <tbody>
                                                        <tr>
                                                            <td height="20">
                                                                <asp:HiddenField ID="hid_Cursor" runat="server"></asp:HiddenField>
                                                                <asp:HiddenField ID="hid_GridFormat" runat="server"></asp:HiddenField>
                                                                <asp:HiddenField ID="hid_SessClear" runat="server"></asp:HiddenField>
                                                                <asp:HiddenField ID="hid_SessValidate" runat="server"></asp:HiddenField>
                                                                       <asp:HiddenField ID="hidGID" runat="Server"></asp:HiddenField>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td align="center">
                                                                <usrctrl:GRIDSOR ID="THIRDLEVEL" runat="server"></usrctrl:GRIDSOR>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td height="20"></td>
                                                        </tr>
                                                    </tbody>
                                                </table>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td style="height: 15px" colspan="2"></td>
                                        </tr>
                                        <tr>
                                            <td style="height: 19px" align="center" colspan="2">
                                                <table cellspacing="0" cellpadding="0" width="900" border="0">
                                                    <tbody>
                                                        <tr>
                                                            <td height="20"></td>
                                                        </tr>
                                                        <tr>
                                                            <td align="center">
                                                                <usrctrl:GRIDDES ID="FOURTHLEVEL" runat="server" __designer:wfdid="w93"></usrctrl:GRIDDES>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td height="20"></td>
                                                        </tr>
                                                    </tbody>
                                                </table>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td style="height: 15px" colspan="2"></td>
                                        </tr>
                                        <tr>
                                            <td align="center" colspan="2">
                                                <asp:UpdatePanel ID="pnlBtn" runat="server" UpdateMode="Conditional">
                                                    <ContentTemplate>
                                                        <table cellspacing="0" cellpadding="0" width="200" align="center" border="0">
                                                            <tbody>
                                                                <tr>
                                                                    <td style="height: 19px">
                                                                        <asp:Button ID="btnMerge" TabIndex="101" runat="server" __designer:wfdid="w105" OnClientClick="fnClientValidate();" Text="Merge" CssClass="btn" Width="60"></asp:Button></td>
                                                                    <td style="height: 19px">
                                                                        <asp:Button ID="btnClear" TabIndex="102" OnClick="btnClear_Click" runat="server" __designer:wfdid="w106" Text="Clear" CssClass="btn" Width="60"></asp:Button></td>
                                                                    <td style="height: 19px">
                                                                        <asp:Button ID="btnExit" TabIndex="104" OnClick="btnExit_Click" runat="server" __designer:wfdid="w107" Text="Exit" CssClass="btn" Width="60"></asp:Button>
                                                                    </td>
                                                                </tr>
                                                                <tr>
                                                                    <td colspan="4" height="20"></td>
                                                                </tr>
                                                            </tbody>
                                                        </table>
                                                    </ContentTemplate>
                                                </asp:UpdatePanel>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td align="center">
                                                <asp:UpdatePanel ID="pnlProgressImage" runat="server" UpdateMode="Conditional">
                                                    <ContentTemplate>
                                                        <asp:UpdateProgress ID="udpMsg" runat="server" __designer:wfdid="w1">
                                                            <ProgressTemplate>
                                                                <img src="../images/Progress.gif" />&nbsp;
                                                            </ProgressTemplate>
                                                        </asp:UpdateProgress>
                                                    </ContentTemplate>
                                                    <Triggers>
                                                        <asp:AsyncPostBackTrigger ControlID="hid_SessValidate" EventName="ValueChanged"></asp:AsyncPostBackTrigger>
                                                    </Triggers>
                                                </asp:UpdatePanel>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td colspan="2">
                                                <asp:UpdatePanel ID="pnlErrMsg" runat="server" UpdateMode="Conditional">
                                                    <ContentTemplate>
                                                        <table cellspacing="0" cellpadding="0" width="700" align="center" border="0">
                                                            <tbody>
                                                                <tr>
                                                                    <td align="center">
                                                                        <asp:Label ID="lblErrMsg" runat="server" CssClass="error_msg" __designer:wfdid="w103"></asp:Label>
                                                                    </td>
                                                                </tr>
                                                                <tr>
                                                                    <td style="height: 5px"></td>
                                                                </tr>
                                                                <tr>
                                                                    <td align="center">
                                                                        <asp:GridView ID="gvwErrMsg" runat="server" __designer:wfdid="w104" Width="700px" AutoGenerateColumns="False">
                                                                            <RowStyle CssClass="grd_content"></RowStyle>
                                                                            <Columns>
                                                                                <asp:BoundField DataField="Transaction" HeaderText="Transaction"></asp:BoundField>
                                                                                <asp:BoundField DataField="Field" HeaderText="Field"></asp:BoundField>
                                                                                <asp:BoundField DataField="No" HeaderText="No"></asp:BoundField>
                                                                                <asp:BoundField DataField="Date" HeaderText="Date"></asp:BoundField>
                                                                                <asp:BoundField DataField="Branch" HeaderText="Branch"></asp:BoundField>
                                                                                <asp:BoundField DataField="Description" HeaderText="Description"></asp:BoundField>
                                                                            </Columns>
                                                                            <HeaderStyle CssClass="grd_head"></HeaderStyle>
                                                                            <AlternatingRowStyle CssClass="grd_altcolrs"></AlternatingRowStyle>
                                                                        </asp:GridView>
                                                                    </td>
                                                                </tr>
                                                            </tbody>
                                                        </table>
                                                    </ContentTemplate>
                                                </asp:UpdatePanel>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td colspan="2" height="15"></td>
                                        </tr>
                                    </tbody>
                                </table>
                            </td>
                        </tr>
                        <tr>
                            <td class="hiddencol">
                                <usrctrl:AMDVC ID="AMDVC" runat="server" __designer:wfdid="w102"></usrctrl:AMDVC>
                            </td>
                        </tr>
                    </tbody>
                </table>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
    <usrctrl:Color ID="GridColor" runat="server"></usrctrl:Color>
    <br />
</asp:Content>
