<%@ Page Language="VB" MasterPageFile="~/General/MasterPage.master" AutoEventWireup="false"
    CodeFile="Branch.aspx.vb" Inherits="Masters_Branch" Title="Branch" %>

<%@ Register TagPrefix="usrctrl" TagName="communicationdetails" Src="~/Usr_Ctrl/communicationdetails.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="AMDVC" Src="~/Usr_Ctrl/usrctrl_GENAMDVC_RightsVer1.1.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="Color" Src="~/Usr_Ctrl/FocusColoring.ascx" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <script language='JavaScript' src="../js/Branch.js?v=1.6" type='text/javascript'></script>

    <script language='javascript' src="../js/UsrCtrl.js"></script>

    <br />
    <asp:ScriptManager ID="ScriptManager1" EnablePartialRendering="true" runat="server">
        <Services>
            <asp:ServiceReference Path="~/webservice/BranchService.asmx" />
        </Services>
    </asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <table class="bor_table" cellspacing="0" cellpadding="0" width="600" align="center"
                border="0">
                <tbody>
                    <tr>
                        <td class="head">
                            Branch
                        </td>
                    </tr>
                    <tr>
                        <td height="20">
                            <input id="hid_id" type="hidden" runat="server" />
                          <asp:HiddenField ID="HidSTkClear" runat="server"></asp:HiddenField>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <table cellspacing="0" cellpadding="0" width="600" border="0">
                                <tbody>
                                    <tr>
                                        <td class="lbl" width="115">
                                            Name
                                        </td>
                                        <td width="328">
                                            <asp:TextBox ID="txtName" TabIndex="1" runat="server" MaxLength="50" CssClass="txtbox_name"
                                                Width="328"></asp:TextBox>
                                        </td>
                                        <td width="157">
                                            <div id="divActive">
                                                <asp:CheckBox ID="chkActive" TabIndex="2" runat="server" CssClass="lblchkbox" Visible="false"
                                                    Text="Active?"></asp:CheckBox></div>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td colspan="3" height="15">
                                        </td>
                                    </tr>
                                    <tr>
                                        <td style="padding-left: 50px" colspan="3">
                                            <usrctrl:communicationdetails ID="ctrlcommunicationdetails" runat="server"></usrctrl:communicationdetails>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td colspan="3" height="10">
                                        </td>
                                    </tr>
                                    <tr>
                                        <td class="subhead" colspan="3">
                                            Registration Details
                                        </td>
                                    </tr>
                                    <tr>
                                        <td colspan="3" height="10">
                                        </td>
                                    </tr>
                                    <tr>
                                        <td colspan="3">
                                            <table width="655">
                                                <tr>
                                                    <td class="lbl">
                                                        TIN No / CST
                                                    </td>
                                                    <td colspan="3">
                                                        <asp:TextBox ID="txtTinNO" TabIndex="15" runat="server" MaxLength="50" CssClass="txtbox_no"
                                                            Width="157"></asp:TextBox>
                                                        &nbsp;/&nbsp;<asp:TextBox ID="txtCST" TabIndex="16" runat="server" MaxLength="50"
                                                            CssClass="txtbox_no" Width="156"></asp:TextBox>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td colspan="4" height="5">
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td class="lbl">
                                                        Contact Person
                                                    </td>
                                                    <td colspan="3">
                                                        <asp:TextBox ID="txtContactPerson" TabIndex="17" runat="server" MaxLength="50" CssClass="txtbox_name"
                                                            Width="328"></asp:TextBox>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td colspan="4" height="5">
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td style="height: 19px" class="lbl">
                                                        Tax Area
                                                    </td>
                                                    <td style="height: 19px">
                                                        <asp:DropDownList ID="cboTaxArea" TabIndex="18" runat="server" CssClass="txtbox"
                                                            Width="161">
                                                        </asp:DropDownList>
                                                    </td>
                                                    <td class="lbl">
                                                        Bank Ledger
                                                    </td>
                                                    <td>
                                                        <asp:DropDownList ID="cboBankLedger" runat="server" CssClass="txtbox" Width="161"
                                                            TabIndex="19">
                                                            <asp:ListItem Value="0">Select</asp:ListItem>
                                                        </asp:DropDownList>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td colspan="4">
                                                        <div id="divCode" class="hiddencol">
                                                            <table cellspacing="0" cellpadding="0" width="600" border="0">
                                                                <tbody>
                                                                    <tr>
                                                                        <td style="width: 186px" class="lbl">
                                                                            Code
                                                                        </td>
                                                                        <td colspan="2">
                                                                            <asp:TextBox ID="txtCode" TabIndex="18" runat="server" MaxLength="2" CssClass="txtbox_no"
                                                                                Width="75" Enabled="False"></asp:TextBox>
                                                                        </td>
                                                                    </tr>
                                                                </tbody>
                                                            </table>
                                                        </div>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td colspan="4" height="5">
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td class="lbl">
                                                        Short Name
                                                    </td>
                                                    <td>
                                                        <asp:TextBox ID="txtShortName" runat="server" MaxLength="4" CssClass="txtbox_name"
                                                            TabIndex="19" Width="158"></asp:TextBox>
                                                    </td>
                                                    <td align="right">
                                                        <asp:Label ID="lbl_states" runat="server" Text="State" CssClass="lbl"></asp:Label>
                                                    </td>
                                                    <td>
                                                        <asp:DropDownList ID="cboStates" runat="server" CssClass="txtbox" Width="158" TabIndex="20">
                                                        </asp:DropDownList>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td align="right">
                                                        <asp:Label ID="lbl_PanNo" runat="server" Text="PAN No" CssClass="lbl"></asp:Label>
                                                    </td>
                                                    <td>
                                                        <asp:TextBox ID="txt_PANNo" TabIndex="21" runat="server" MaxLength="10" CssClass="txtbox" onkeypress="return ProcessKeyAlfaNumericNew(this,event)"
                                                            Width="158"></asp:TextBox>
                                                    </td>
                                                    <td align="right">
                                                        <asp:Label ID="lblARN" runat="server" Text="ARN No" CssClass="lbl"></asp:Label>
                                                    </td>
                                                    <td> 
                                                        <asp:TextBox ID="txt_ARNNo" TabIndex="22" runat="server" MaxLength="15" CssClass="txtbox" onkeypress="return ProcessKeyAlfaNumericNew(this,event)"
                                                            Width="158"></asp:TextBox>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td align="right">
                                                        <asp:Label ID="lbl_GST" runat="server" Text="GST No" CssClass="lbl"></asp:Label>
                                                    </td>
                                                    <td>
                                                        <asp:TextBox ID="txt_GSTNo" TabIndex="23" runat="server" MaxLength="15" CssClass="txtbox" onkeypress="return ProcessKeyAlfaNumericNew(this,event)"
                                                            Width="158"></asp:TextBox>
                                                    </td>
                                                    <td align="right">
                                                        <asp:Label ID="lbl_ProvisionalID" runat="server" Text="GST Provisional ID" CssClass="lbl"></asp:Label>
                                                    </td>
                                                    <td>
                                                        <asp:TextBox ID="txt_ProvisionalID" TabIndex="24" runat="server" MaxLength="15" CssClass="txtbox" onkeypress="return ProcessKeyAlfaNumericNew(this,event)"
                                                            Width="158"></asp:TextBox>
                                                    </td>
                                                </tr>
                                                <tr>                                                    
                                                         <td align="right">
                                                             <asp:Label ID="lblStockPoint" runat="server" Text="Stock Point" CssClass="lbl"></asp:Label>
                                                    </td>
                                                         <td>
                                                        <asp:DropDownList ID="cbostockpoint" runat="server" CssClass="txtbox" Width="161"
                                                            TabIndex="25">
                                                            <asp:ListItem Value="0">Select</asp:ListItem>
                                                        </asp:DropDownList>
                                                    </td> 
                                                </tr>
                                            </table>
                                        </td>
                                    </tr>
                                    <%--Dhanam -04-Jan-2011--%>
                                    <%--Dhanam -04-Jan-2011--%>
                                    <tr>
                                        <td colspan="3">
                                            <asp:Label ID="lblerrmsg" runat="server"></asp:Label>
                                        </td>
                                    </tr>
                                </tbody>
                            </table>
                        </td>
                    </tr>
                    <tr>
                        <td height="20">
                        </td>
                    </tr>
                    <tr>
                        <td align="center">
                            <usrctrl:AMDVC ID="AMDVC" runat="server"></usrctrl:AMDVC>
                        </td>
                    </tr>
                    <tr>
                        <td height="5">
                        </td>
                    </tr>
                </tbody>
            </table>
        </ContentTemplate>
    </asp:UpdatePanel>
    <br />
    <usrctrl:Color ID="GridColor" runat="server"></usrctrl:Color>
</asp:Content>
