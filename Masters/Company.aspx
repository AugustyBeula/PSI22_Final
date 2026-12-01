<%@ Page Language="VB" MasterPageFile="~/General/MasterPage.master" AutoEventWireup="false"
    CodeFile="Company.aspx.vb" Inherits="Masters_Company" Title="Company" %>

<%@ Register Assembly="System.Web.Extensions, Version=1.0.61025.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35"
    Namespace="System.Web.UI" TagPrefix="asp" %>
<%@ Register TagPrefix="usrctrl" TagName="communicationdetails" Src="~/Usr_Ctrl/communicationdetails.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="AMDVC" Src="~/Usr_Ctrl/usrctrl_GENAMDVC_RightsVer1.1.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="Color" Src="~/Usr_Ctrl/FocusColoring.ascx" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <script language='JavaScript' type='text/javascript' src="../js/Company.js"></script>
    <script language='javascript' type='text/javascript' src="../js/UsrCtrl.js"></script>

    <br />
     <asp:HiddenField ID="HidState" runat="server"></asp:HiddenField>
    <asp:ScriptManager ID="ScriptManager1" EnablePartialRendering="true" runat="server">
        <Services>
            <asp:ServiceReference Path="~/webservice/CompanyService.asmx" />
        </Services>
    </asp:ScriptManager>
<%--    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>--%>
            <table border="0" cellpadding="0" cellspacing="0" width="600" class="bor_table" align="center">
                <tr>
                    <td class="head">
                        Company</td>
                </tr>
                <tr>
                    <td height="20">
                        <input id="hid_id" type="hidden" runat="server" /></td>
                </tr>
                <tr>
                    <td >
                        <table border="0" cellpadding="0" cellspacing="0" width="600">
                            <tr>
                                <td class="lbl" width="113">
                                    Name</td>
                                <td>
                                    <asp:TextBox ID="txtName" runat="server" Enabled="False" CssClass="txtbox_name" TabIndex="1"
                                        Width="328"></asp:TextBox></td>
                            </tr>
                            <tr>
                                <td height="15" colspan="2">
                                </td>
                            </tr>
                            <tr>
                                <td colspan="2" style="padding-left: 50px;">
                                    <usrctrl:communicationdetails ID="ctrlcommunicationdetails" runat="server"></usrctrl:communicationdetails>
                                </td>
                            </tr>
                            <tr>
                                <td height="15" colspan="2">
                                </td>
                            </tr>
                            <tr>
                                <td colspan="2" class="subhead_communication" style="padding-left: 40px;">
                                    Registrations Details</td>
                            </tr>
                            <tr>
                                <td height="10" colspan="2">
                                </td>
                            </tr>
                            <tr>
                                <td class="lbl" >
                                    TIN No / CST</td>
                                <td>
                                    <asp:TextBox ID="txtTinNO" runat="server" CssClass="txtbox_no" Width="156" TabIndex="15"></asp:TextBox>&nbsp;/&nbsp;<asp:TextBox
                                        ID="txtCST" runat="server" CssClass="txtbox_no" Width="156" TabIndex="16"></asp:TextBox></td>
                            </tr>
                            <tr>
                                <td height="5" colspan="2">
                                </td>
                            </tr>
                            <tr>
                                <td class="lbl" >
                                    Contact Person</td>
                                <td>
                                    <asp:TextBox ID="txtContactPerson" runat="server" CssClass="txtbox_name" Width="328"
                                        TabIndex="17"></asp:TextBox></td>
                            </tr>
                            <tr>
                                <td height="5" colspan="2">
                                </td>
                            </tr>
                            <tr>
                                <td class="lbl" >
                                    Service Tax No</td>
                                <td>
                                    <asp:TextBox ID="txtServiceTax" runat="server" CssClass="txtbox_no" Width="156" TabIndex="18"></asp:TextBox></td>
                            </tr>
                             <tr>
                                <td height="5" colspan="2">
                                </td>
                            </tr>
                            <tr>
<td class="lbl">State</td>
<td> <asp:DropDownList ID="cboState" runat="server" CssClass="txtbox" Width="161" TabIndex="19">
                                                                        </asp:DropDownList>
</td>
</tr>
                             <tr>
                                <td height="5" colspan="2">
                                </td>
                            </tr>
                            <tr>
                                <td class="lbl">
                                    PAN No</td>
                                <td>
                                    <asp:TextBox ID="txtPanNo" runat="server" MaxLength="10" onkeypress="return PrecessKeyAlfaNumerics(this,event)" CssClass="txtbox_no" Width="156" TabIndex="20"></asp:TextBox></td>
                            </tr>
                               <tr>
<td height="5" colspan="2"></td>
</tr>
<tr>
<td class="lbl">ARN No</td>
<td><asp:TextBox id="txtARNno" runat="server" CssClass="txtbox_no" onkeypress="return PrecessKeyAlfaNumerics(this,event)" MaxLength="15" Width="156" TabIndex="21"></asp:TextBox></td>
</tr>
<tr>
<td height="5" colspan="2"></td>
</tr>
<tr>
<td class="lbl">GST No</td>
<td><asp:TextBox id="txtGSTNo" runat="server" CssClass="txtbox_no" onkeypress="return PrecessKeyAlfaNumerics(this,event)" Width="156" MaxLength="15" TabIndex="22"></asp:TextBox></td>
</tr>
<tr>
<td height="5" colspan="2"></td>
</tr>
<tr>
<td class="lbl">Provisional ID</td>
<td><asp:TextBox id="txtProvisional" runat="server" CssClass="txtbox_no" onkeypress="return PrecessKeyAlfaNumerics(this,event)" Width="156" MaxLength="15" TabIndex="23"></asp:TextBox></td>
</tr>
                        </table>
                    </td>
                </tr>
                <tr>
                    <td height="10">
                    </td>
                </tr>
                <tr>
                    <td align="center">
                        <usrctrl:AMDVC ID="AMDVC" runat="server"></usrctrl:AMDVC>
                    </td>
                </tr>
                <tr>
                    <td height="15">
                    </td>
                </tr>
            </table>
<%--        </ContentTemplate>
    </asp:UpdatePanel>--%>
    <br />
    <usrctrl:Color ID="GridColor" runat="server"></usrctrl:Color>
</asp:Content>
