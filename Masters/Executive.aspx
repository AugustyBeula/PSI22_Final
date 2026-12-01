<%@ Page Language="VB" MasterPageFile="~/General/MasterPage.master" AutoEventWireup="false" CodeFile="Executive.aspx.vb" Inherits="Masters_Executive" Title="Executive" %>

<%@ Register TagPrefix="usrctrl" TagName="communicationdetails" Src="~/Usr_Ctrl/communicationdetails.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="AMDVC" Src="~/Usr_Ctrl/usrctrl_GENAMDVC_RightsVer1.1.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="Color" Src="~/Usr_Ctrl/FocusColoring.ascx" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <br />
    <script language="javascript" src="../js/Executive.js" type="text/javascript"></script>
    <script language='javascript' src="../js/calendar.js" type="text/javascript"></script>
    <script language='javascript' src="../js/calendar-en.js" type="text/javascript"></script>
    <script language='javascript' src="../js/calendar-setup.js" type="text/javascript"></script>
    <script language='javascript' src="../js/UsrCtrl.js"></script>
    <asp:ScriptManager ID="ScriptManager1" EnablePartialRendering="true" runat="server">
        <Services>
            <asp:ServiceReference Path="~/webservice/ExecutiveService.asmx" />
        </Services>
    </asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" UpdateMode="conditional" runat="server">
        <ContentTemplate>
            <table class="bor_table" cellspacing="0" cellpadding="0" width="650" align="center" border="0">
                <tbody>
                    <tr>
                        <td class="head">Executive</td>
                    </tr>
                    <tr>
                        <td height="20">
                            <asp:HiddenField ID="hidCurrentDt" runat="server"></asp:HiddenField>
                            <input id="hidpopup" type="hidden" runat="server" />
                            <input id="hid_id" type="hidden" runat="server" />
                            <asp:HiddenField ID="hid_Branchid" runat="Server"></asp:HiddenField>
                            <asp:HiddenField ID="hidpwd" runat="server"></asp:HiddenField>
                            <input id="hpws" type="hidden" runat="server" />
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <table cellspacing="0" cellpadding="0" width="600" border="0">
                                <tbody>
                                    <tr>
                                        <td>
                                            <table cellspacing="0" cellpadding="0" width="600" border="0">
                                                <tbody>
                                                    <tr>
                                                        <td class="lbl" width="138">Name</td>
                                                        <td width="328">
                                                            <asp:TextBox ID="txtName" TabIndex="1" runat="server" Width="328" MaxLength="50" CssClass="txtbox_name"></asp:TextBox></td>
                                                        <td>
                                                            <div id="divActive">
                                                                <asp:CheckBox ID="chkActive" runat="server" CssClass="lblchkbox" Visible="false" Text="Active?" TabIndex="2"></asp:CheckBox>
                                                            </div>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td colspan="3" height="5"></td>
                                                    </tr>
                                                    <tr>
                                                        <td class="lbl" align="right" width="138">Login Name</td>
                                                        <td colspan="2">
                                                            <asp:TextBox ID="txtLoginName" TabIndex="3" runat="server" MaxLength="50" CssClass="txtbox"></asp:TextBox></td>
                                                    </tr>
                                                    <tr>
                                                        <td colspan="3" height="5"></td>
                                                    </tr>
                                                </tbody>
                                            </table>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td colspan="3">
                                            <div id="divlogin" runat="server">
                                                <table cellspacing="0" cellpadding="0" width="600" border="0">
                                                    <tbody>
                                                        <tr>
                                                            <td class="lbl" width="138">Password</td>
                                                            <td>
                                                                <asp:TextBox ID="txtPassword" TabIndex="4" runat="server" MaxLength="50" CssClass="txtbox" OnTextChanged="txtPassword_TextChanged" TextMode="Password"></asp:TextBox></td>
                                                        </tr>
                                                        <tr>
                                                            <td colspan="2" height="5"></td>
                                                        </tr>
                                                        <tr>
                                                            <td class="lbl" width="138">Confirm Password</td>
                                                            <td>
                                                                <asp:TextBox ID="txtConfirmPassword" TabIndex="5" runat="server" MaxLength="50" CssClass="txtbox" OnTextChanged="txtConfirmPassword_TextChanged" TextMode="Password" onchange="return fnpasswordvalidation();"></asp:TextBox></td>
                                                        </tr>
                                                    </tbody>
                                                </table>
                                            </div>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td colspan="3" height="20"></td>
                                    </tr>
                                    <tr>
                                        <td align="center" colspan="3">
                                            <usrctrl:communicationdetails ID="ctrlcommunicationdetails" runat="server"></usrctrl:communicationdetails>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td colspan="3" height="20"></td>
                                    </tr>
                                    <tr>
                                        <td colspan="3">
                                            <table cellspacing="0" cellpadding="0" width="600" border="0">
                                                <tbody>
                                                    <tr>
                                                        <td class="subhead" colspan="4">Official Details</td>
                                                    </tr>
                                                    <tr>
                                                        <td colspan="4" height="10"></td>
                                                    </tr>
                                                    <tr>
                                                        <td class="lbl" width="138">Department</td>
                                                        <td>
                                                            <asp:DropDownList ID="cboDept" runat="server" Width="150" CssClass="txtbox" TabIndex="15"></asp:DropDownList></td>
                                                        <td class="lbl">Branch</td>
                                                        <td>
                                                            <asp:DropDownList ID="cboBranch" runat="server" Width="150" CssClass="txtbox" TabIndex="16"></asp:DropDownList></td>
                                                    </tr>
                                                    <tr>
                                                        <td colspan="6" height="5"></td>
                                                    </tr>
                                                    <tr>
                                                        <td class="lbl"  width="138">Joined On</td>
                                                        <td>
                                                            <asp:UpdatePanel ID="UpdatePaneldate" runat="server" UpdateMode="Conditional">
                                                                <ContentTemplate>
                                                                    <table>
                                                                        <tr>
                                                                            <td>
                                                                                <asp:TextBox ID="txtjn" runat="server" MaxLength="12" Width="140" CssClass="txtbox_date" Enabled="false" BorderWidth="1px" TabIndex="17"></asp:TextBox>
                                                                            </td>
                                                                            <td style="padding-bottom: 20px;">
                                                                                <div style="position: absolute" id="divdt" runat="server">
                                                                                    <button id="btnDate" class="btn" type="reset" causesvalidation="false" tabindex="18">...</button>
                                                                                </div>
                                                                            </td>
                                                                        </tr>

                                                                    </table>
                                                                </ContentTemplate>
                                                            </asp:UpdatePanel>
                                                        </td>
                                                        <td class="lbl"  width="138">Discontinue</td>
                                                        <td>
                                                            <asp:UpdatePanel ID="UpdatePaneldisdate" runat="server" UpdateMode="Conditional">
                                                                <ContentTemplate>
                                                                    <table>
                                                                        <tr>
                                                                            <td>
                                                                                <asp:TextBox ID="txtDiscnt" runat="server" MaxLength="12" Width="140" CssClass="txtbox_date" Enabled="false" BorderWidth="1px" TabIndex="19"></asp:TextBox>
                                                                            </td>
                                                                            <td style="padding-bottom: 20px;">
                                                                                <div style="position: absolute" id="div1" runat="server">
                                                                                    <button id="btndis" class="btn" type="reset" causesvalidation="false" tabindex="20">...</button>
                                                                                </div>
                                                                            </td>
                                                                        </tr>
                                                                    </table>

                                                                </ContentTemplate>
                                                            </asp:UpdatePanel>
                                                        </td>
                                                    </tr>
                                                </tbody>
                                            </table>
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
                            <usrctrl:AMDVC ID="AMDVC" runat="server"></usrctrl:AMDVC>
                        </td>
                    </tr>
                    <tr>
                        <td height="5"></td>
                    </tr>
                </tbody>
            </table>
        </ContentTemplate>
    </asp:UpdatePanel>
    <br />
    <usrctrl:Color ID="GridColor" runat="server"></usrctrl:Color>
</asp:Content>
