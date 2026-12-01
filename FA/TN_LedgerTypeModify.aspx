<%@ Page Title="" Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false" CodeFile="TN_LedgerTypeModify.aspx.vb" Inherits="FA_TN_LedgerTypeModify" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script language='javascript' src="../js/LedgerTypeAssignModify.js?v=1.2" type="text/javascript"></script>
    <br />
    <div>
        <asp:ScriptManager ID="ScriptManager1" EnablePartialRendering="true" runat="server">
            <Services>
                <asp:ServiceReference Path="~/webservice/VoucherTypeService.asmx" />
            </Services>
        </asp:ScriptManager>
        <asp:UpdatePanel ID="UpdatePanelSecond" runat="server" UpdateMode="Conditional" ChildrenAsTriggers="false">
            <ContentTemplate>
                <table border="0" cellpadding="0" cellspacing="0" width="600" class="bor_table" align="center">
                    <tr>
                        <td class="head">Ledger Type Modify</td>
                    </tr>
                    <tr>
                        <td height="20">
                            <input id="hidid" type="hidden" runat="server" />
                            <input id="hidyear" type="hidden" runat="server" />
                            <asp:HiddenField ID="hidChk" runat="server"></asp:HiddenField>
                            <asp:HiddenField ID="HidChangeIndex" runat="server" Value="0"></asp:HiddenField>
                            <asp:HiddenField ID="hidSessclr" runat="server"></asp:HiddenField>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <table border="0" cellspacing="0" cellpadding="0" width="600">
                                <tr>
                                    <td class="lbl" width="97">Ledger Type</td>
                                    <td colspan="3" width="503">
                                        <asp:DropDownList ID="cboLedgerType" TabIndex="4" runat="server" Width="250" Enabled="false" CssClass="txtbox"></asp:DropDownList></td>
                                </tr>
                                <tr>
                                    <td height="15" colspan="4"></td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <table border="0" cellpadding="0" cellspacing="0" width="600">
                              <%--  <tr>
                                    <td class="subhead_voucher">Applicable Assign/Modify Ledgers</td>
                                </tr>
                                <tr>
                                    <td height="10"></td>
                                </tr>--%>
                                <tr>
                                    <td>
                                        <table border="0" cellpadding="0" cellspacing="0" width="600">
                                            <tr>
                                                <td width="40"></td>
                                                <td>
                                                    <table border="0" cellpadding="0" cellspacing="0" width="275">
                                                        <tr align="left">
                                                            <td>
                                                             <asp:CheckBox ID="chkDB" onclick="fnChkALL(1);" Text="Assign All" runat="server" TabIndex="6"></asp:CheckBox>
                                                            </td>
                                                             </tr>
                                                        <tr>
                                                            <td width="195">
                                                                <asp:UpdatePanel ID="UpdatePanelChklstDB" runat="server" ChildrenAsTriggers="false" UpdateMode="Conditional">
                                                                    <ContentTemplate>
                                                                        <input id="hidDBID" type="hidden" runat="server" />
                                                                        <asp:HiddenField ID="hid_ChkDBCount" runat="server"></asp:HiddenField>
                                                                        <asp:HiddenField ID="hid_GridFormat" runat="server"></asp:HiddenField>
                                                                        <asp:Panel runat="server" ID="pnlDB" Height="250px" ScrollBars="auto" class="bor_table" Width="180">
                                                                            <asp:CheckBoxList ID="chklstDB" runat="server" CssClass="lbl_chk" onclick="fnChk(1);" TabIndex="7"></asp:CheckBoxList>
                                                                        </asp:Panel>
                                                                    </ContentTemplate>
                                                                </asp:UpdatePanel>
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </td>
                                                <td>
                                                    <table border="0" cellpadding="0" cellspacing="0" width="275">
                                                        <tr>
                                                            <td>
                                                                <asp:CheckBox ID="chkCR" onclick="fnChkALL(2);" Text="Release All" runat="server" TabIndex="8"></asp:CheckBox>
                                                            </td>
                                                            </tr>
                                                        <tr>
                                                            <td width="220">
                                                                <asp:UpdatePanel ID="UpdatePanelChklstCR" runat="server" ChildrenAsTriggers="false" UpdateMode="Conditional">
                                                                    <ContentTemplate>
                                                                        <input id="hidCRID" type="hidden" runat="server" />
                                                                        <asp:HiddenField ID="hid_ChkCRCount" runat="server"></asp:HiddenField>
                                                                        <asp:Panel ID="pnlCR" runat="server" Height="250px" ScrollBars="auto" class="bor_table" Width="180">
                                                                            <asp:CheckBoxList ID="chklstCR" runat="server" CssClass="lbl_chk" onclick="fnChk(2);" TabIndex="9"></asp:CheckBoxList>
                                                                        </asp:Panel>
                                                                    </ContentTemplate>
                                                                </asp:UpdatePanel>
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </td>
                                            </tr>
                                        </table>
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
                            <asp:UpdatePanel ID="Upnlmsg" runat="server" UpdateMode="Conditional" ChildrenAsTriggers="false">
                                <ContentTemplate>
                                    <table border="0" cellpadding="0" cellspacing="0" align="center">
                                        <tr align="center">
                                            <td>
                                                <asp:Button ID="btnUpdate" runat="server" Text="Update" CssClass="btn" OnClientClick="return fnUpdate();" />
                                            </td>
                                            <td width="10px"></td>
                                            <td>
                                                <asp:Button ID="btnReset" runat="server" Text="Reset" CssClass="btn" OnClientClick="return fnReset();" />
                                            </td>
                                        </tr>
                                        <tr>
                                            <td height="5"></td>
                                        </tr>
                                    </table>
                                    <table  border="0" cellpadding="0" cellspacing="0" align="center">
                                        <tr>
                                            <td align="center" colspan="3">
                                                <asp:Label ID="lblmsg" runat="server" CssClass="error_msg" Text=""></asp:Label>
                                            </td>
                                        </tr>
                                    </table>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>
                    </tr>
                    <tr>
                        <td align="center">
                            <%-- <asp:UpdatePanel ID="UpdatePanelCtrl" runat="server">
                                <ContentTemplate>
                                    <usrctrl:AMDVC ID="AMDVC" runat="server"></usrctrl:AMDVC>
                                </ContentTemplate>
                            </asp:UpdatePanel>--%>
                        </td>

                    </tr>
                    <tr>
                        <td height="5"></td>
                    </tr>
                </table>
            </ContentTemplate>
        </asp:UpdatePanel>
    </div>
    <br />
</asp:Content>

