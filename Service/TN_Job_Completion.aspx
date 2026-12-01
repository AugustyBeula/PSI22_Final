<%@ Page Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false"
    CodeFile="TN_Job_Completion.aspx.vb" Inherits="Service_Job_Completion" Title="Job Completion" %>

<%@ Register TagPrefix="usrctrl" TagName="TAB" Src="~/Usr_Ctrl/job_tab.ascx" %>
<%@ Register Src="~/Usr_Ctrl/IdeaGrid_Stock.ascx" TagName="ServiceGrid" TagPrefix="uc2" %>
<%@ Register TagPrefix="uc1" TagName="GRID" Src="~/Usr_Ctrl/IdeaGrid_Service.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="AMDVC" Src="~/Usr_Ctrl/usrctrl_GENAMDVC_RightsVer2.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="SearchList" Src="~/Usr_Ctrl/UsrCtrl_SearchListVer2.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="Color" Src="~/Usr_Ctrl/FocusColoring.ascx" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <br />

    <script language='javascript' src="../js/ideavalidation.js"></script>

    <script language='javascript' src="../js/calendar.js"></script>

    <script language='javascript' src="../js/calendar-en.js"></script>

    <script language='javascript' src="../js/calendar-setup.js"></script>

    <div>
        <asp:ScriptManager ID="ScriptManager1" EnablePartialRendering="true" runat="server">
            <Services>
                <asp:ServiceReference Path="../WebService/JobCompletionService.asmx"></asp:ServiceReference>
                <asp:ServiceReference Path="../WebService/SearchList.asmx"></asp:ServiceReference>
            </Services>
            <Scripts>
                <asp:ScriptReference Path="~/js/Grid_JC_Labour.js"></asp:ScriptReference>
                <asp:ScriptReference Path="~/js/Grid_JC_Spares.js?ver=1.1"></asp:ScriptReference>
                <asp:ScriptReference Path="~/js/JobCompletion.js?ver=2.2"></asp:ScriptReference>
                <asp:ScriptReference Path="~/js/UsrCtrl.js"></asp:ScriptReference>
            </Scripts>
        </asp:ScriptManager>
        <asp:UpdatePanel ID="UpdatePanelSecond" runat="server" ChildrenAsTriggers="false"
            UpdateMode="Conditional">
            <ContentTemplate>
                <table border="0" cellpadding="0" cellspacing="0" width="800" align="center">
                    <tr>
                        <td>
                            <usrctrl:TAB ID="TAB" runat="server"></usrctrl:TAB>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <table border="0" cellpadding="0" cellspacing="0" width="800" class="bor_table" align="center">
                                <tr>
                                    <td class="head">
                                        Job Completion
                                    </td>
                                </tr>
                                <tr>
                                    <td height="20">
                                        <asp:HiddenField ID="hidMaxUomScale" runat="server"></asp:HiddenField>
                                        <asp:HiddenField ID="hidGridFormat" runat="server"></asp:HiddenField>
                                        <asp:HiddenField ID="hidbranch" runat="server"></asp:HiddenField>
                                        <asp:HiddenField ID="hidpyear" runat="server"></asp:HiddenField>
                                        <asp:HiddenField ID="hidpb" runat="server"></asp:HiddenField>
                                        <asp:HiddenField ID="hidcustomerid" runat="server"></asp:HiddenField>
                                        <asp:HiddenField ID="hidqtyoverride" runat="server" Value="0"></asp:HiddenField>
                                        <asp:HiddenField ID="hidjobcompleted" runat="server"></asp:HiddenField>
                                        <asp:HiddenField ID="hidGridFill" runat="server"></asp:HiddenField>
                                        <asp:HiddenField ID="hidjobcancelled" runat="server"></asp:HiddenField>
                                        <asp:HiddenField ID="HidPopUp" runat="server"></asp:HiddenField>
                                        <asp:HiddenField ID="hidreateoverride" runat="server" Value="0"></asp:HiddenField>
                                        <asp:HiddenField ID="hidamount" runat="server" Value="0"></asp:HiddenField>
                                        <asp:HiddenField ID="hidjobselect" runat="server"></asp:HiddenField>
                                        <asp:HiddenField ID="hidcancelcompletion" runat="server" OnValueChanged="hidcancelcompletion_ValueChanged">
                                        </asp:HiddenField>
                                        <asp:HiddenField ID="hidinvdel" runat="server" OnValueChanged="hidcancelcompletion_ValueChanged">
                                        </asp:HiddenField>
                                          <asp:HiddenField ID="hidGID" runat="Server"></asp:HiddenField>
                                        <asp:HiddenField ID="hidchkins" runat="server"></asp:HiddenField>
                                        <asp:HiddenField ID="hidGridFormatOC" runat="server"></asp:HiddenField>
                                        <asp:HiddenField ID="hiddate" runat="server"></asp:HiddenField>
                                        <asp:UpdatePanel ID="pnlJobDate" runat="server" UpdateMode="Conditional">
                                            <ContentTemplate>
                                                <asp:HiddenField ID="JobDate" runat="server"></asp:HiddenField>
                                            </ContentTemplate>
                                        </asp:UpdatePanel>
                                    </td>
                                </tr>
                                <!--top-->
                                <tr>
                                    <td>
                                        <table border="0" cellpadding="0" cellspacing="0" width="950">
                                            <tr>
                                                <td class="lbl">
                                                    Job Status
                                                </td>
                                                <td style="width: 66px">
                                                    <asp:UpdatePanel ID="pnlJobStatus" runat="server" UpdateMode="Conditional">
                                                        <ContentTemplate>
                                                            <asp:DropDownList ID="JobStatus" runat="server" CssClass="txtbox" TabIndex="1" Width="100">
                                                                <asp:ListItem Selected="True" Value="-1">Select</asp:ListItem>
                                                                <asp:ListItem Value="1">Completed</asp:ListItem>
                                                                <asp:ListItem Value="2">Cancelled</asp:ListItem>
                                                            </asp:DropDownList>
                                                        </ContentTemplate>
                                                    </asp:UpdatePanel>
                                                </td>
                                                <td class="lbl">
                                                    Start Date
                                                </td>
                                                <td style="width: 100px">
                                                    <asp:TextBox ID="txtStartDate" runat="server" Enabled="false" MaxLength="50" BorderWidth="1px"
                                                        CssClass="txtbox_disable" TabIndex="2" Width="90"></asp:TextBox></td>
                                                <td style="padding-bottom:20px; width: 39px;">
                                                    <div style="position: absolute" id="divcompdt1" runat="server">
                                                            <button id="btnreqdt1" class="btn" type="reset" causesvalidation="false" tabindex="3">
                                                                ...</button>
                                                    </div>
                                                </td>
                                                <td class="lbl">
                                                    Time
                                                </td>
                                                <td colspan="3" class="error_msg">
                                                    <asp:TextBox ID="txtStartTime" runat="server" Enabled="True" MaxLength="5" BorderWidth="1px"
                                                        CssClass="txtbox_disable" TabIndex="4" Width="80"></asp:TextBox>
                                                    (HH:MM- 24 Hrs Format)
                                                </td>
                                            </tr>
                                            <tr>
                                                <td height="3" colspan="6">
                                                </td>
                                            </tr>
                                            <tr>
                                                <td colspan="2">
                                                </td>
                                                <td class="lbl">
                                                    End Date
                                                </td>
                                                <td style="width: 100px">
                                                    <!-- <asp:UpdatePanel id="UpdatePanelCompdate" runat="server"  UpdateMode="Conditional"><ContentTemplate> -->
                                                    <asp:TextBox ID="txtCompleteDate" runat="server" Enabled="false" MaxLength="50" BorderWidth="1px"
                                                        CssClass="txtbox_disable" TabIndex="5" Width="90"></asp:TextBox></td>
                                                <td style="padding-bottom:20px; width: 39px;">
                                                    <div style="position: absolute" id="divcompdt" onclick="fnChageDate()" runat="server">
                                                            <button id="btnreqdt" class="btn" type="reset" causesvalidation="false" tabindex="6">
                                                                ...</button>
                                                    </div>
                                                    <!--
</ContentTemplate>
</asp:UpdatePanel>-->
                                                </td>
                                                <td class="lbl">
                                                    Time
                                                </td>
                                                <td class="error_msg">
                                                    <asp:TextBox ID="txtCompleteTime" runat="server" Enabled="True" MaxLength="5" BorderWidth="1px"
                                                        CssClass="txtbox_disable" TabIndex="7" Width="80"></asp:TextBox>
                                                </td>
                                                <td class="lbl">
                                                    Technician
                                                </td>
                                                <td>
                                                    <asp:UpdatePanel ID="pnlcompic" runat="server" UpdateMode="Conditional">
                                                        <ContentTemplate>
                                                            <usrctrl:SearchList ID="cboIncharge" TabIndex="8" runat="server" DelayTime="250"
                                                                ListHeight="200" UsrCtrlWidth="140" UsrCtrlMaxLength="50" WebFunctionName="fnExecutives"
                                                                WebServiceName="SearchList"></usrctrl:SearchList>
                                                        </ContentTemplate>
                                                    </asp:UpdatePanel>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td height="20" colspan="8">
                                                </td>
                                            </tr>
                                            <tr>
                                                <td colspan="8">
                                                    <table border="0" cellpadding="0" cellspacing="0" width="500" class="bor_table" align="center">
                                                        <tr>
                                                            <td colspan="5" height="10">
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td width="10">
                                                            </td>
                                                            <td>
                                                                <asp:UpdatePanel ID="pnlchkjobins" runat="server" UpdateMode="Conditional">
                                                                    <ContentTemplate>
                                                                        <asp:CheckBox ID="chkJobInspected" runat="server" CssClass="lbl_chk" onclick="fn_ChkInspec();"
                                                                            Text="Job Inspected" TabIndex="9"></asp:CheckBox>
                                                                    </ContentTemplate>
                                                                </asp:UpdatePanel>
                                                            </td>
                                                            <td class="lbl">
                                                                On
                                                            </td>
                                                            <td>
                                                                <!-- <asp:UpdatePanel id="UpdatePaneldate" runat="server"  UpdateMode="Conditional">
<ContentTemplate> -->
                                                               
                                                                <table>
                                                                    <tr>
                                                                        <td>
                                                                             <asp:TextBox ID="txtInspected" runat="server" Enabled="false" MaxLength="50" BorderWidth="1px"
                                                                    CssClass="txtbox_disable" TabIndex="10" Width="90"></asp:TextBox>
                                                                        </td>
                                                                       <td>
                                                                            <div style="position: absolute; top: 1124px; left: 773px; width: 1px;" id="divInsdt" runat="server">
                                                                            </div>
                                                                            <button id="btnInsdt" causesvalidation="false" class="btn" tabindex="11" type="reset">
                                                                                ...
                                                                            </button>
                                                                            <caption>
                                                                            </caption>
                                                                            </div>
                                                                       </td>
                                                                    </tr>
                                                                </table>
                                                               
                                                                <!--
</ContentTemplate>
</asp:UpdatePanel> -->
                                                            </td>
                                                            <td class="lbl">
                                                                Incharge
                                                            </td>
                                                            <td colspan="7">
                                                                <asp:UpdatePanel ID="pnlinsic" runat="server" UpdateMode="Conditional">
                                                                    <ContentTemplate>
                                                                        <usrctrl:SearchList ID="cboInchargeIns" TabIndex="12" runat="server" DelayTime="250"
                                                                            ListHeight="200" UsrCtrlWidth="140" UsrCtrlMaxLength="50" WebFunctionName="fnExecutives"
                                                                            WebServiceName="SearchList"></usrctrl:SearchList>
                                                                    </ContentTemplate>
                                                                </asp:UpdatePanel>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td colspan="5" height="10">
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                </tr>
                                <tr>
                                    <td height="20">
                                    </td>
                                </tr>
                                <!--end top-->
                                <!--middle-->
                                <tr>
                                    <td>
                                        <table border="0" cellpadding="0" cellspacing="0" width="800">
                                            <tr>
                                                <td width="20">
                                                </td>
                                                <td colspan="2">
                                                    <uc1:GRID ID="THIRDLEVEL" runat="server"></uc1:GRID>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td height="15" colspan="3">
                                                </td>
                                            </tr>
                                            <tr>
                                                <td width="20">
                                                </td>
                                                <td>
                                                    <uc2:ServiceGrid ID="FOURTHLEVEL" runat="server" Visible="false"></uc2:ServiceGrid>
                                                </td>
                                                <td valign="top">
                                                    <asp:UpdatePanel ID="pnlGridTotal" runat="server" UpdateMode="Conditional">
                                                        <ContentTemplate>
                                                            <asp:HiddenField ID="hidtotamount" runat="server"></asp:HiddenField>
                                                            <asp:GridView ID="gvtotal" runat="server" AutoGenerateColumns="False">
                                                                <Columns>
                                                                    <asp:BoundField DataField="Description" HeaderText="Description"></asp:BoundField>
                                                                    <asp:BoundField DataField="Amount" HeaderText="Total Amount">
                                                                        <ItemStyle HorizontalAlign="Right" VerticalAlign="Middle"></ItemStyle>
                                                                    </asp:BoundField>
                                                                </Columns>
                                                                <RowStyle CssClass="grd_content"></RowStyle>
                                                                <HeaderStyle CssClass="grd_head"></HeaderStyle>
                                                                <AlternatingRowStyle CssClass="grd_altcolrs"></AlternatingRowStyle>
                                                            </asp:GridView>
                                                        </ContentTemplate>
                                                    </asp:UpdatePanel>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td height="15" colspan="3">
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                </tr>
                                <!--bottom-->
                                <tr>
                                    <td align="center">
                                        <asp:UpdatePanel ID="UpdatePanelCancel" runat="server" UpdateMode="Conditional">
                                            <ContentTemplate>
                                                <asp:Button ID="btnCanclCompletion" runat="server" CssClass="btn" Text="Cancel Completion"
                                                    TabIndex="40"></asp:Button>
                                            </ContentTemplate>
                                        </asp:UpdatePanel>
                                    </td>
                                </tr>
                                <tr>
                                    <td height="10">
                                    </td>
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
                                <!--end bottom-->
                                <!--end middle-->
                            </table>
                        </td>
                    </tr>
                </table>
            </ContentTemplate>
        </asp:UpdatePanel>
        <usrctrl:Color ID="GridColor" runat="server"></usrctrl:Color>
    </div>
    <br />
</asp:Content>
