<%@ Page Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false" CodeFile="TN_Production_Expenses.aspx.vb" Inherits="FA_TN_Production_Expenses" Title="Production Expenses" %>

<%@ Register TagPrefix="usrctrl" TagName="AMDVC" Src="~/Usr_Ctrl/usrctrl_GENAMDVC_RightsVer2.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="SearchList" Src="~/Usr_Ctrl/UsrCtrl_SearchListVer2.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="GRID" Src="~/Usr_Ctrl/IdeaGrid_Manufacture.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="Color" Src="~/Usr_Ctrl/FocusColoring.ascx" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <br />
    <script type="text/javascript" language="javascript" src="../js/ideavalidation.js"></script>
    <script type="text/javascript" language="javascript" src="../js/calendar.js"></script>
    <script type="text/javascript" language="javascript" src="../js/calendar-en.js"></script>
    <script type="text/javascript" language="javascript" src="../js/calendar-setup.js"></script>
    <script type="text/javascript" language="javascript" src="../js/UsrCtrl.js"></script>
    <script type="text/javascript" language="javascript" src="../js/ProductionExpenses.js?ver=1.2"></script>
    <script type="text/javascript" language="javascript" src="../js/UOMConversion.js"></script>
    <div>
        <asp:ScriptManager ID="ScriptManager1" EnablePartialRendering="true" runat="server">
            <Services>
                <asp:ServiceReference Path="../webservice/SearchList.asmx" />
                <asp:ServiceReference Path="../webservice/ProductionExpensesService.asmx" />
            </Services>
        </asp:ScriptManager>
        <asp:UpdatePanel ID="UpdatePanelSecond" runat="server" UpdateMode="Conditional" ChildrenAsTriggers="false">
            <ContentTemplate>
                <table cellspacing="0" cellpadding="0" width="853" border="0" class="bor_table" align="center">
                    <tr>
                        <td class="head">Production Expenses</td>
                    </tr>
                    <tr>
                        <td height="20">
                            <asp:HiddenField ID="hidID" runat="server" />
                            <asp:HiddenField ID="hidyear" runat="server" />
                            <asp:HiddenField ID="hidGridFormat" runat="server" />
                            <asp:HiddenField ID="hid_LedgerID" runat="server" />
                            <asp:HiddenField ID="hidDate" runat="server" />
                            <asp:HiddenField ID="HidPopUp" runat="server" />
                            <asp:HiddenField ID="hid_SessClear" runat="server" />
                            
          <asp:HiddenField ID="hidGID" runat="Server"></asp:HiddenField>

                        </td>
                    </tr>
                    <tr>
                        <td>
                            <table cellspacing="0" cellpadding="0" width="853" border="0">
                                <tr>
                                    <td>
                                        <table cellspacing="0" cellpadding="0" width="853" border="0">
                                            <!--Top-->
                                            <tr>
                                                <td>
                                                    <table cellspacing="0" cellpadding="0" width="853" border="0">
                                                        <tr>
                                                            <!--Left-->
                                                            <td width="427">
                                                                <table cellspacing="0" cellpadding="0" width="427" border="0">
                                                                    <tr>
                                                                        <td></td>
                                                                        <td colspan="3">
                                                                            <asp:UpdatePanel ID="pnlLastVoucherNo" runat="server" ChildrenAsTriggers="False" UpdateMode="Conditional" RenderMode="Inline">
                                                                                <ContentTemplate>
                                                                                    <table cellspacing="0" cellpadding="0" width="300" border="0">
                                                                                        <tbody>
                                                                                            <tr>
                                                                                                <td width="108">
                                                                                                    <img src="../images/Last_VNO.gif" /></td>
                                                                                                <td width="28">
                                                                                                    <img src="../images/arrow.gif" /></td>
                                                                                                <td>
                                                                                                    <asp:Label ID="lblLastVoucherNo" runat="server" CssClass="lbl_invoice" Text="12"></asp:Label></td>
                                                                                            </tr>
                                                                                        </tbody>
                                                                                    </table>
                                                                                </ContentTemplate>
                                                                            </asp:UpdatePanel>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td height="5"></td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td class="lbl" width="120">V.No</td>
                                                                        <td width="90">
                                                                            <asp:TextBox ID="txtVoucherNo" TabIndex="1" runat="server" Width="80" CssClass="txtbox"></asp:TextBox></td>
                                                                        <td class="lbl" width="40">Date</td>
                                                                        <td width="177">
                                                                            <asp:UpdatePanel ID="UpdatePaneldate" runat="server" UpdateMode="Conditional">
                                                                                <ContentTemplate>
                                                                                    <table>
                                                                                        <tr>
                                                                                            <td>
                                                                                                <asp:TextBox ID="txtDate" TabIndex="2" runat="server" MaxLength="50" CssClass="txtbox_disable" Enabled="false" BorderWidth="1px"></asp:TextBox>&nbsp;
                                                                                            </td>
                                                                                            <td style="padding-bottom: 20px;">
                                                                                                <div style="position: absolute" id="divdt" runat="server">
                                                                                                    <button id="btnDate" class="btn" tabindex="3" type="reset" causesvalidation="false">...</button>
                                                                                                </div>
                                                                                        </tr>
                                                                                    </table>
                                                                                </ContentTemplate>
                                                                            </asp:UpdatePanel>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td height="5" colspan="4"></td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td class="lbl" width="120">Type</td>
                                                                        <td colspan="3" width="307">
                                                                            <asp:Panel ID="pnlCheck" runat="server">
                                                                                <asp:RadioButton ID="chkCash" runat="server" CssClass="lbl_chk" Text="Cash" GroupName="optVmode" value="1" onclick="fnCashCredit();" TabIndex="5"></asp:RadioButton>
                                                                                <asp:RadioButton ID="chkCredit" runat="server" CssClass="lbl_chk" Text="Credit" GroupName="optVmode" value="2" onclick="fnCashCredit();" TabIndex="6"></asp:RadioButton>
                                                                            </asp:Panel>
                                                                        </td>
                                                                    </tr>
                                                                </table>
                                                            </td>
                                                            <!--End Left-->
                                                            <!--Right-->
                                                            <td width="426" valign="top">
                                                                <table cellspacing="0" cellpadding="0" width="426" border="0">
                                                                    <tr>
                                                                        <td height="35"></td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td class="lbl" width="100">Ledger Name</td>
                                                                        <td width="326">
                                                                            <usrctrl:SearchList ID="usrctrlLedgerName" TabIndex="4" runat="server" MaxLength="50" UsrCtrlWidth="220" UsrCtrlListWidth="230" ListHeight="170" DelayTime="250" ItemSelectedJsFn="fnLedgerselected();" ValidateJsFn="fnLedgerValidate();" WebServiceName="ProductionExpensesService" WebFunctionName="GetLedgerOpen"></usrctrl:SearchList>
                                                                        </td>
                                                                    </tr>
                                                                </table>
                                                            </td>
                                                            <!--End Right-->
                                                        </tr>
                                                    </table>
                                                </td>
                                            </tr>
                                            <!--End Top-->
                                            <!--Middle-->
                                            <tr>
                                                <td>
                                                    <table cellspacing="0" cellpadding="0" width="853" border="0">
                                                        <tr>
                                                            <td height="15"></td>
                                                        </tr>
                                                        <tr>
                                                            <td align="center">
                                                                <usrctrl:GRID ID="THIRDLEVEL" runat="server"></usrctrl:GRID>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td height="20"></td>
                                                        </tr>
                                                    </table>
                                                </td>
                                            </tr>
                                            <!--End Middle-->
                                            <!--Bottom-->
                                            <tr>
                                                <td>
                                                    <table border="0" cellpadding="0" cellspacing="0" width="853">
                                                        <tr>
                                                            <!--Left-->
                                                            <td width="427">
                                                                <table border="0" cellpadding="0" cellspacing="0" width="427">
                                                                    <tr>
                                                                        <td width="115" class="lbl">Remarks</td>
                                                                        <td width="312">
                                                                            <asp:TextBox ID="txtRemarks" runat="server" CssClass="txtbox" TextMode="MultiLine" Width="233" Height="50" TabIndex="28"></asp:TextBox></td>
                                                                    </tr>
                                                                </table>
                                                            </td>
                                                            <!--End Left-->
                                                            <!--Left-->
                                                            <td width="427"></td>
                                                            <!--End Left-->
                                                        </tr>
                                                    </table>
                                                </td>
                                            </tr>
                                            <!--End Bottom-->
                                        </table>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                    <tr>
                        <td height="10"></td>
                    </tr>
                    <tr>
                        <td align="center">
                            <asp:UpdatePanel ID="UpdatePanelCtrl" runat="server" UpdateMode="Conditional">
                                <ContentTemplate>
                                    <usrctrl:AMDVC ID="AMDVC" runat="server"></usrctrl:AMDVC>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>
                    </tr>
                </table>
            </ContentTemplate>
        </asp:UpdatePanel>
        <usrctrl:Color ID="GridColor" runat="server"></usrctrl:Color>
    </div>
    <br />
</asp:Content>

