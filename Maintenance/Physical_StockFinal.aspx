<%@ Page Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false" CodeFile="Physical_StockFinal.aspx.vb" Inherits="Maintenance_Physical_StockFinal" %>

<%@ Register TagPrefix="usrctrl" TagName="GRID" Src="~/Usr_Ctrl/IdeaGrid_Stock.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="AMDVC" Src="~/Usr_Ctrl/usrctrl_GENAMDVC_RightsVer2.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="Color" Src="~/Usr_Ctrl/FocusColoring.ascx" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceholder1" runat="Server">
    <br />
    <script language='javascript' src="../js/Physicalstock_Final.js?v=5.3"></script>
    <script language='javascript' src="../js/ideavalidation.js"></script>
    <script language='javascript' src="../js/calendar.js"></script>
    <script language='javascript' src="../js/calendar-en.js"></script>
    <script language='javascript' src="../js/calendar-setup.js"></script>
    <script language='javascript' src="../js/Usrctrl.js"></script>
    <div>

        <asp:ScriptManager ID="ScriptManager1" runat="server">
            <Services>
                <asp:ServiceReference Path="../webservice/PhysicalST.asmx"></asp:ServiceReference>
            </Services>
           

        </asp:ScriptManager>
        <asp:UpdatePanel ID="UpdatePanelSecond" runat="server" UpdateMode="Conditional" ChildrenAsTriggers="false">
            <ContentTemplate>
                <table class="bor_table" cellspacing="0" cellpadding="0" width="800" align="center" border="0">
                    <tbody>
                        <tr>
                            <td class="head">Physical Stock</td>
                        </tr>
                        <tr>
                            <td height="20">
                                <asp:HiddenField ID="hidGridFill" runat="server"></asp:HiddenField>
                                <asp:HiddenField ID="hidyear" runat="server"></asp:HiddenField>
                                <asp:HiddenField ID="hidMaxUomScale" runat="server"></asp:HiddenField>
                                <input id="hidDate" type="hidden" runat="server" />
                                <asp:HiddenField ID="hiddiv" runat="server"></asp:HiddenField>
                                <asp:HiddenField ID="hid_GridFormat" runat="server"></asp:HiddenField>
                                <asp:HiddenField ID="hidSessclr" runat="server"></asp:HiddenField>
                                <asp:HiddenField ID="HiddenSecondLevel" runat="server"></asp:HiddenField>
                                <asp:HiddenField ID="HidChangeIndex" runat="server"></asp:HiddenField>
                                <asp:HiddenField ID="hidSTkclr" runat="server"></asp:HiddenField>
                                <asp:HiddenField ID="hidGID" runat="Server"></asp:HiddenField>
                                <input id="Hi_PID" type="hidden" runat="server" />
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <table cellspacing="0" cellpadding="0" width="650" align="center" border="0">
                                    <tbody>
                                        <tr>
                                            <td class="lbl">Date</td>
                                            <td>
                                                <asp:UpdatePanel ID="UpdatePanel2" runat="server" UpdateMode="Conditional">
                                                    <ContentTemplate>
                                                        <table>
                                                            <tr>
                                                                <td>
                                                                    <asp:TextBox ID="txtreqdt" TabIndex="1" runat="server" CssClass="txtbox_disable" BorderWidth="1px" MaxLength="50" Enabled="false"></asp:TextBox>
                                                                </td>
                                                                <td style="padding-bottom:20px;">
                                                                    <div style="position: absolute" id="divdt" runat="server">
                                                                        <button id="btnreqdt" class="btn" tabindex="2" type="reset" causesvalidation="false">...</button>
                                                                    </div>
                                                                </td>
                                                            </tr>
                                                        </table>


                                                    </ContentTemplate>
                                                </asp:UpdatePanel>
                                            </td>
                                            <td style="padding-left: 50px">
                                                <asp:UpdatePanel ID="UpdatePanel1" runat="server" UpdateMode="Conditional">
                                                    <ContentTemplate>
                                                        <table cellspacing="0" cellpadding="0" width="500" align="right" border="0">
                                                            <tbody>
                                                                <tr>
                                                                    <td class="lbl">Branch</td>
                                                                    <td>
                                                                        <asp:DropDownList ID="ddpBranch" TabIndex="3" runat="server" CssClass="txtbox" Width="115"></asp:DropDownList></td>
                                                                    <td class="lbl">Stock Point</td>
                                                                    <td style="padding-top :15px">
                                                                         <asp:UpdatePanel ID="pnlstockpoint" runat="server" UpdateMode="conditional">
                                                                    <ContentTemplate>
                                                                        <asp:DropDownList ID="ddpPhyStock" TabIndex="4" runat="server" CssClass="txtbox" onchange="fngridClear();">


                                                                        </asp:DropDownList>
                                                                          </ContentTemplate>
                                                                </asp:UpdatePanel>&nbsp;<asp:Button ID="btnLoadList" runat="server" CssClass="hiddencol" Text="Load List" OnClientClick="fn_ItemPopup();"></asp:Button></td>
                                                                    <td></td>
                                                                </tr>
                                                            </tbody>
                                                        </table>
                                                    </ContentTemplate>
                                                    <Triggers>
                                                        <asp:AsyncPostBackTrigger ControlID="txtreqdt"></asp:AsyncPostBackTrigger>
                                                    </Triggers>
                                                </asp:UpdatePanel>
                                            </td>
                                        </tr>
                                    </tbody>
                                </table>
                            </td>
                        </tr>
                        <tr>
                            <td height="20"></td>
                        </tr>
                        <tr>
                            <td align="center">
                                <asp:UpdatePanel ID="UpdateGrid" runat="server" UpdateMode="Conditional">
                                    <ContentTemplate>
                                        <usrctrl:GRID ID="THIRDLEVEL" runat="server"></usrctrl:GRID>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </td>
                        </tr>
                        <tr>
                            <td height="20"></td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblerr" runat="server"></asp:Label></td>
                        </tr>
                        <tr>
                            <td align="center">
                                <asp:UpdatePanel ID="UpdatePanelCtrl" runat="server" UpdateMode="conditional">
                                    <ContentTemplate>
                                        <usrctrl:AMDVC ID="AMDVC" runat="server"></usrctrl:AMDVC>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </td>
                        </tr>
                        <tr>
                            <td height="10"></td>
                        </tr>
                    </tbody>
                </table>
            </ContentTemplate>
        </asp:UpdatePanel>
    </div>
    <usrctrl:Color ID="GridColor" runat="server"></usrctrl:Color>
    <br />
</asp:Content>
