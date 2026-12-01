<%@ Page Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false"
    CodeFile="StockCarryForward.aspx.vb" Inherits="Admin_StockCarryForward" Title="Stock Carry Forward" %>

<%@ Register TagPrefix="usrctrl" TagName="AMDVC" Src="~/Usr_Ctrl/usrctrl_GENAMDVC_RightsVer2.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="Color" Src="~/Usr_Ctrl/FocusColoring.ascx" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <br />

    <script language='javascript' src="../js/ideavalidation.js"></script>

    <script language='javascript' src="../js/calendar.js"></script>

    <script language='javascript' src="../js/calendar-en.js"></script>

    <script language='javascript' src="../js/calendar-setup.js"></script>

    <script language='javascript' src="../js/StockcarryForward.js"></script>

    <script language='javascript' src="../js/UsrCtrl.js"></script>

    <asp:ScriptManager ID="ScriptManager1" runat="server" AsyncPostBackTimeout="360000">
    </asp:ScriptManager>
    <table border="0" cellspacing="0" cellpadding="0" width="500" class="bor_table" align="center">
        <tr>
            <td class="head">
                Stock - Carry Forward
            </td>
        </tr>
        <tr>
            <td height="20">
            </td>
        </tr>
        <tr>
            <td>
                <asp:UpdatePanel ID="UpdatePanelCtrl" runat="server" UpdateMode="Conditional">
                    <ContentTemplate>
                        <table cellspacing="0" cellpadding="0" width="500" border="0">
                            <tbody>
                                <tr>
                                    <td class="lbl">
                                        From Year
                                    </td>
                                    <td>
                                        <asp:DropDownList ID="cboFinYear" TabIndex="1" runat="server" Width="170" CssClass="txtbox"
                                            AutoPostBack="True">
                                        </asp:DropDownList>
                                    </td>
                                </tr>
                                <tr>
                                    <td colspan="2" height="5">
                                    </td>
                                </tr>
                                <tr>
                                    <td class="lbl">
                                        Carry Forward
                                    </td>
                                    <td>
                                        <asp:DropDownList ID="cboCarryForwardType" TabIndex="2" runat="server" Width="170"
                                            CssClass="txtbox" AutoPostBack="True">
                                            <asp:ListItem Value="1">To Next Year Only</asp:ListItem>
                                            <asp:ListItem Value="2">To All Succeeding Years</asp:ListItem>
                                        </asp:DropDownList>
                                    </td>
                                </tr>
                                <tr>
                                    <td colspan="2" height="5">
                                    </td>
                                </tr>
                                <tr>
                                <td></td>
                                <td>
                                 <asp:CheckBox ID="chkBranch" TabIndex="14" onclick="fn_ChkBranch()" runat="server" CssClass="lbl_chk" Text="Is Branch"></asp:CheckBox>
                                </td>
                                </tr>
                                 <tr>
                                    <td colspan="2" height="5">
                                    </td>
                                </tr>
                                <%--<tr>
                                <td>
                                <asp:Panel ID="pnlBranch" runat="server">
                                <table>--%>
                                <tr>
                                    <td colspan="2" align="center" style="padding-right:50px">
                                      <table>
                                          <tr>
                                               <td class="lbl">
                                       <asp:Label ID="lblBranch" runat="server" Text="Branch" ></asp:Label>
                                    </td>
                                    <td >
                                        <asp:DropDownList ID="cboBranch" TabIndex="5" runat="server" Width="170" CssClass="txtbox"
                                            AutoPostBack="True">
                                        </asp:DropDownList>
                                    </td>
                                          </tr>
                                      </table>
                                    </td>
                               
                                </tr>
                               <%-- </table>
                                </asp:Panel>
                                </td>
                                </tr>--%>
                                <tr>
                                    <td height="5">
                                    </td>
                                </tr>
                                <tr>
                                    <td align="center" colspan="2">
                                        <asp:Label ID="lblErrorMsg" runat="server" CssClass="error_msg"></asp:Label>
                                    </td>
                                </tr>
                            </tbody>
                        </table>
                    </ContentTemplate>
                    <Triggers>
                        <asp:AsyncPostBackTrigger ControlID="btnCarryForward" EventName="Click"></asp:AsyncPostBackTrigger>
                        <asp:AsyncPostBackTrigger ControlID="btnClear" EventName="Click"></asp:AsyncPostBackTrigger>
                    </Triggers>
                </asp:UpdatePanel>
            </td>
        </tr>
        <tr>
            <td align="center" colspan="2">
                <asp:UpdatePanel ID="pnlProgressImage" runat="server" UpdateMode="Conditional">
                    <ContentTemplate>
                        <asp:UpdateProgress ID="udpMsg" runat="server">
                            <ProgressTemplate>
                                <span class="error_msg">Carry Forward inprogress...</span><img src="../images/Progress.gif" />&nbsp;
                            </ProgressTemplate>
                        </asp:UpdateProgress>
                    </ContentTemplate>
                    <Triggers>
                        <asp:AsyncPostBackTrigger ControlID="btnCarryForward" EventName="Click"></asp:AsyncPostBackTrigger>
                    </Triggers>
                </asp:UpdatePanel>
        </tr>
        <tr>
            <td height="10">
            </td>
        </tr>
        <tr>
            <td>
                <asp:UpdatePanel ID="pnlBtnCtrl" runat="server" UpdateMode="Conditional">
                    <ContentTemplate>
                        <table cellspacing="0" cellpadding="0" width="160" align="center" border="0">
                            <tbody>
                                <tr>
                                    <td>
                                        <asp:Button ID="btnCarryForward" TabIndex="3" runat="Server" CssClass="btn" Text="Carry Forward"
                                            OnClientClick="return fnFinvalidate();" Width="100"></asp:Button>
                                    </td>
                                    <td>
                                        <asp:Button ID="btnClear" TabIndex="4" runat="Server" CssClass="btn" Text="Clear"
                                            Width="50"></asp:Button>
                                    </td>
                                </tr>
                            </tbody>
                        </table>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </td>
        </tr>
        <tr>
            <td class="hiddencol" height="15">
                <usrctrl:AMDVC ID="AMDVC" runat="server"></usrctrl:AMDVC>
            </td>
        </tr>
        <tr>
            <td height="15">
            </td>
        </tr>
    </table>
    <br />
    <usrctrl:Color ID="GridColor" runat="server"></usrctrl:Color>
</asp:Content>
