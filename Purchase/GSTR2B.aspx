<%@ Page Title="GSTR2B Download" Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false" CodeFile="GSTR2B.aspx.vb" Inherits="Purchase_GSTR2B" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <script language='javascript' src="../js/GSTR2B.js?v=2.6" type="text/javascript"></script>

    <script src="https://ajax.googleapis.com/ajax/libs/jquery/2.1.1/jquery.min.js"></script>

    <asp:ScriptManager ID="ScriptManager1" EnablePartialRendering="true" runat="server">
        <Services>
            <%--<asp:ServiceReference Path="~/WebService/GSTR2BService.asmx"></asp:ServiceReference>--%>
        </Services>
    </asp:ScriptManager>
    <br />
    <asp:UpdatePanel ID="UpdatePanelSecond" runat="server" UpdateMode="Conditional" ChildrenAsTriggers="false">
        <ContentTemplate>
            <table class="bor_table" cellspacing="0" cellpadding="0" width="350" align="center"
                border="0">
                <tbody>
                    <tr>
                        <td>
                            <asp:HiddenField ID="hidtxn" runat="server" />
                        </td>
                    </tr>
                    <tr>
                        <td class="head">GSTR2B Download
                        </td>
                    </tr>
                    <tr>
                        <td height="10"></td>
                    </tr>
                    <tr>
                        <td>
                            <table cellspacing="0" cellpadding="0" align="center" border="0">
                                <tr align="center">
                                    <td class="lbl">Rtn Prd
                                    </td>
                                    <td width="100">
                                        <asp:UpdatePanel ID="upnlddlrtrnprd" runat="server" UpdateMode="Conditional" ChildrenAsTriggers="false">
                                            <ContentTemplate>
                                                <asp:DropDownList ID="ddlRtrnPrd" TabIndex="1" runat="server" CssClass="txtbox" Width="95"></asp:DropDownList>
                                            </ContentTemplate>
                                        </asp:UpdatePanel>
                                        <%--<asp:TextBox ID="txtRtnPrd" TabIndex="1" runat="server" CssClass="txtbox"
                                            MaxLength="6" Width="95" onkeypress="if (isNaN( String.fromCharCode(event.keyCode) )) return false;"></asp:TextBox>--%>
                                    </td>
                                    <%--<td width="10px"></td>
                                    <td class="lbl">
                                        <asp:Label ID="lblformat" CssClass="error_msg" Font-Size="X-Small" Text="Format : (MMYYYY)" Font-Bold="true" ForeColor="Red" runat="server"></asp:Label>
                                    </td>--%>
                                </tr>
                            </table>
                        </td>
                    </tr>
                    <tr>
                        <td height="5"></td>
                    </tr>
                    <tr>
                        <td>
                            <asp:UpdatePanel ID="upnlbtnReqOTP" runat="server" UpdateMode="Conditional" ChildrenAsTriggers="false">
                                <ContentTemplate>
                                    <table cellspacing="0" cellpadding="0" align="center" border="0">
                                        <tr align="center">
                                            <td class="lbl">
                                                <asp:Button ID="btnRequestOTP" Text="Request for OTP" TabIndex="2" runat="server" CssClass="btn" OnClientClick="return fnRequestOTP();" />
                                            </td>
                                            <td class="lbl">
                                                <asp:Button ID="btnreset" Text="Reset" TabIndex="3" runat="server" CssClass="btn" OnClientClick="return fnReset();" />
                                            </td>
                                        </tr>
                                    </table>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <div class="fullscreenfadeReqOTP" style="display: none; overflow-y: scroll;">
                                <div id="ReqOTPPop">
                                    <asp:Panel ID="pnlReqOTP" runat="server" CssClass="ReqOTPPop">
                                        <table border="0" class="bor_table" align="center" width="250px" cellpadding="0" cellspacing="0">
                                            <tbody>
                                                <tr align="center">
                                                    <td class="head">Req OTP Pop
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td height="20"></td>
                                                </tr>
                                                <tr align="center">
                                                    <td>
                                                        <table border="0" align="center" cellpadding="0" cellspacing="0">
                                                            <tr>
                                                                <td>
                                                                    <asp:Label ID="lblReqOTP" Text="OTP" runat="server" CssClass="lbl"></asp:Label>
                                                                </td>
                                                                <td>
                                                                    <asp:TextBox ID="txtReqOTP" onkeypress="if (isNaN( String.fromCharCode(event.keyCode) )) return false;" MaxLength="6"
                                                                        runat="server" TabIndex="4" CssClass="txtbox"></asp:TextBox>
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td height="15"></td>
                                                </tr>
                                                <tr align="center">
                                                    <td>
                                                        <table border="0" align="center" cellpadding="0" cellspacing="0">
                                                            <tr>
                                                                <td>

                                                                    <asp:Button ID="btnReqOTPAdd" runat="server" TabIndex="5" align="right" Width="45" CssClass="btn" Text="OK"
                                                                        OnClientClick="return btnGetOTPOK();"></asp:Button>
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td height="15"></td>
                                                </tr>
                                            </tbody>
                                        </table>
                                    </asp:Panel>
                                </div>
                            </div>
                        </td>
                    </tr>
                    <tr align="center">
                        <td>
                            <asp:UpdatePanel ID="Upnlmsg" runat="server" UpdateMode="Conditional" ChildrenAsTriggers="false">
                                <ContentTemplate>
                                    <asp:Label ID="lblmsg" CssClass="error_msg" runat="server" ForeColor="Red" Font-Bold="true"></asp:Label>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>
                    </tr>
                </tbody>
            </table>
        </ContentTemplate>
    </asp:UpdatePanel>
    <br />
</asp:Content>
