<%@ Page Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false" CodeFile="TN_Voucher_Type.aspx.vb" Inherits="FA_TN_Voucher_Type" Title="Voucher Type" %>

<%@ Register TagPrefix="usrctrl" TagName="AMDVC" Src="~/Usr_Ctrl/usrctrl_GENAMDVC_RightsVer2.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="Color" Src="~/Usr_Ctrl/FocusColoring.ascx" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script language='javascript' src="../js/Vouchertypes.js" type="text/javascript"></script>
    <script language='javascript' src="../js/UsrCtrl.js" type="text/javascript"></script>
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
                        <td class="head">Voucher Type</td>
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
                                    <td class="lbl" width="97">Name</td>
                                    <td colspan="3" width="503">
                                        <asp:TextBox ID="txtName" runat="server" CssClass="txtbox" TabIndex="1" Width="456"></asp:TextBox></td>
                                </tr>
                                <tr>
                                    <td height="5" colspan="4"></td>
                                </tr>
                                <tr>
                                    <td class="lbl" width="97">Short Name</td>
                                    <td width="178">
                                        <asp:TextBox ID="txtShortName" runat="server" CssClass="txtbox" TabIndex="2" Width="178"></asp:TextBox></td>
                                    <td class="lbl" width="150">Vouch. Ref. Prefix</td>
                                    <td width="223">
                                        <asp:TextBox ID="txtPrefix" runat="server" TabIndex="3" CssClass="txtbox" Width="144"></asp:TextBox></td>
                                </tr>
                                <tr>
                                    <td height="5" colspan="4"></td>
                                </tr>
                                <tr>
                                    <td class="lbl" width="75">Defaults</td>
                                    <td width="178">
                                        <asp:CheckBox ID="chkDefaults" runat="server" CssClass="lbl_chk" Text="Affects Balance?" TabIndex="4"></asp:CheckBox></td>
                                    <td class="lbl">First A/C</td>
                                    <td>
                                        <asp:DropDownList ID="cboFirstAC" runat="server" Width="149" CssClass="txtbox" TabIndex="5"></asp:DropDownList></td>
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
                                <tr>
                                    <td class="subhead_voucher">Applicable Ledger Types</td>
                                </tr>
                                <tr>
                                    <td height="10"></td>
                                </tr>
                                <tr>
                                    <td>
                                        <table border="0" cellpadding="0" cellspacing="0" width="600">
                                            <tr>
                                                <td>
                                                    <table border="0" cellpadding="0" cellspacing="0" width="275">
                                                        <tr>
                                                            <td valign="top" class="lbl" width="80"><strong>DB</strong>&nbsp;<asp:CheckBox ID="chkDB" onclick="fnChkALL(1);" runat="server" TabIndex="6"></asp:CheckBox></td>
                                                            <td width="195">
                                                                <asp:UpdatePanel ID="UpdatePanelChklstDB" runat="server" ChildrenAsTriggers="false" UpdateMode="Conditional">
                                                                    <ContentTemplate>
                                                                        <input id="hidDBID" type="hidden" runat="server" />
                                                                        <asp:HiddenField ID="hid_ChkCount" runat="server"></asp:HiddenField>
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
                                                            <td valign="top" class="lbl" width="55"><strong>CR</strong>&nbsp;<asp:CheckBox ID="chkCR" onclick="fnChkALL(2);" runat="server" TabIndex="8"></asp:CheckBox></td>
                                                            <td width="220">
                                                                <asp:UpdatePanel ID="UpdatePanelChklstCR" runat="server" ChildrenAsTriggers="false" UpdateMode="Conditional">
                                                                    <ContentTemplate>
                                                                        <input id="hidCRID" type="hidden" runat="server" />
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
                                <tr>
                                    <td height="15"></td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                    <tr>
                        <td align="center">
                            <asp:UpdatePanel ID="UpdatePanelCtrl" runat="server">
                                <ContentTemplate>
                                    <usrctrl:AMDVC ID="AMDVC" runat="server"></usrctrl:AMDVC>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>
                    </tr>
                    <tr>
                        <td height="5"></td>
                    </tr>
                </table>
            </ContentTemplate>
        </asp:UpdatePanel>
    </div>
    <usrctrl:Color ID="GridColor" runat="server"></usrctrl:Color>
    <br />
</asp:Content>
