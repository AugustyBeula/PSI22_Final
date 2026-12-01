<%@ Page Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false"
    CodeFile="TN_Spares_Return.aspx.vb" Inherits="Service_TN_Spares_Return" Title="Spares Return" %>

<%@ Register TagPrefix="usrctrl" TagName="GRID" Src="~/Usr_Ctrl/IdeaGrid_Service.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="AMDVC" Src="~/Usr_Ctrl/usrctrl_GENAMDVC_RightsVer2.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="SearchList" Src="~/Usr_Ctrl/UsrCtrl_SearchListVer2.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="Color" Src="~/Usr_Ctrl/FocusColoring.ascx" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <br />

    <script language='javascript' src="../js/ideavalidation.js"></script>

    <script language='javascript' src="../js/calendar.js"></script>

    <script language='javascript' src="../js/calendar-en.js"></script>

    <script language='javascript' src="../js/calendar-setup.js"></script>

    <script language='javascript' src="../js/SpareReturn.js?v=1.4"></script>

    <script language='javascript' src="../js/UsrCtrl.js"></script>

    <div>
        <asp:ScriptManager ID="ScriptManager1" EnablePartialRendering="true" runat="server">
            <Services>
                <asp:ServiceReference Path="~/webservice/SpareReturnService.asmx" />
                <asp:ServiceReference Path="../WebService/SearchList.asmx"></asp:ServiceReference>
            </Services>
        </asp:ScriptManager>
        <asp:UpdatePanel ID="UpdatePanelSecond" runat="server" UpdateMode="Conditional" ChildrenAsTriggers="false">
            <ContentTemplate>
                <table border="0" cellpadding="0" cellspacing="0" width="800" align="center" class="bor_table">
                    <tr>
                        <td class="head">
                            Spares Return
                        </td>
                    </tr>
                    <tr>
                        <td height="20">
                            <asp:HiddenField ID="hidSessclr" runat="server"></asp:HiddenField>
                            <asp:HiddenField ID="hidjobno" runat="server"></asp:HiddenField>
                            <asp:HiddenField ID="hidStockPoint" runat="server"></asp:HiddenField>
                            <asp:HiddenField ID="hidGridFill" runat="server"></asp:HiddenField>
                            <asp:HiddenField ID="txtjobid" runat="server"></asp:HiddenField>
                            <asp:HiddenField ID="HidJob_chk" runat="server"></asp:HiddenField>
                            <asp:HiddenField ID="HidJob_chkpop" runat="server"></asp:HiddenField>
                            <asp:HiddenField ID="hidDate" runat="server"></asp:HiddenField>
                            <asp:HiddenField ID="hidGridFormat" runat="server"></asp:HiddenField>
                            <asp:HiddenField ID="hiduomscale" runat="server"></asp:HiddenField>
                            <asp:HiddenField ID="hidyear" runat="server"></asp:HiddenField>
                            <asp:HiddenField ID="HidPopUp" runat="server" Value="0"></asp:HiddenField>
                            <input id="hidsprtn" type="hidden" runat="server" />
                               <asp:HiddenField ID="hidGID" runat="Server"></asp:HiddenField>
                        </td>
                    </tr>
                    <!--top-->
                    <tr>
                        <td>
                            <table border="0" cellpadding="0" cellspacing="0" width="800">
                                <tr>
                                    <!--Left-->
                                    <td width="400" valign="top">
                                        <table border="0" cellpadding="0" cellspacing="0" width="400">
                                            <tr>
                                                <td>
                                                </td>
                                                <td colspan="3">
                                                    <asp:UpdatePanel ID="pnlLastVoucherNo" runat="server" UpdateMode="conditional">
                                                        <ContentTemplate>
                                                            <table border="0" cellpadding="0" cellspacing="0" width="300">
                                                                <tr>
                                                                    <td width="108">
                                                                        <img src="../images/Last_VNO.gif" />
                                                                    </td>
                                                                    <td width="28">
                                                                        <img src="../images/arrow.gif" />
                                                                    </td>
                                                                    <td>
                                                                        <asp:Label ID="lblLastVoucherNo" runat="server" Text="12" CssClass="lbl_invoice"></asp:Label>
                                                                    </td>
                                                                </tr>
                                                            </table>
                                                        </ContentTemplate>
                                                    </asp:UpdatePanel>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td height="5" colspan="4">
                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="lbl" width="80">
                                                    V.No
                                                </td>
                                                <td width="75">
                                                    <asp:TextBox ID="txtVNo" runat="server" Enabled="false" CssClass="txtbox_no" TabIndex="1"></asp:TextBox>
                                                </td>
                                                <td class="lbl" width="50">
                                                    Date
                                                </td>
                                                <td width="195">
                                                    <asp:UpdatePanel ID="UpdatePaneldate" runat="server" UpdateMode="Conditional">
                                                        <ContentTemplate>
                                                            <table>
                                                                <tr>
                                                                    <td>

                                                                    
                                                            <asp:TextBox ID="txtreqdt" runat="server" CssClass="txtbox_disable" BorderWidth="1px"
                                                                MaxLength="50" Enabled="false" TabIndex="2"></asp:TextBox></td>
                                                                    <td style="padding-bottom:20px;">
                                                            <div style="position: absolute" id="divdt" runat="server">
                                                                    <button id="btnreqdt" class="btn" type="reset" causesvalidation="false" tabindex="3">
                                                                        ...</button>
                                                            </div>
                                                                    </td>
                                                                </tr>
                                                            </table>
                                                        </ContentTemplate>
                                                    </asp:UpdatePanel>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td height="5" colspan="4">
                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="lbl">
                                                    Stock Point
                                                </td>
                                                <td colspan="3">
                                                    <asp:UpdatePanel ID="pnlstockpoint" runat="server" UpdateMode="conditional">
                                                        <ContentTemplate>
                                                            <asp:DropDownList ID="cboStockPoint" runat="server" CssClass="txtbox" TabIndex="5"
                                                                Width="237">
                                                            </asp:DropDownList>
                                                        </ContentTemplate>
                                                    </asp:UpdatePanel>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td height="5" colspan="4">
                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="lbl">
                                                    Job No
                                                </td>
                                                <td colspan="3">
                                                    <asp:UpdatePanel ID="UpdatePaneljobno" runat="server" UpdateMode="Conditional">
                                                        <ContentTemplate>
                                                            <table border="0" cellpadding="0" cellspacing="0" width="200">
                                                                <tr>
                                                                    <td width="83">
                                                                        <usrctrl:SearchList ID="txtJobNo" TabIndex="7" runat="server" MaxLength="50" UsrCtrlWidth="75"
                                                                            ListHeight="170" DelayTime="250" ItemSelectedJsFn="fn_ChkJobNo();" WebServiceName="SpareReturnService"
                                                                            WebFunctionName="GetJobNo"></usrctrl:SearchList>
                                                                    </td>
                                                                    <td>
                                                                        <div id="divjobno" runat="server">
                                                                            <button id="BUTTON1" class="btn" onclick="fnJobNopopup();" type="button" causesvalidation="false"
                                                                                tabindex="9">
                                                                                ...</button>
                                                                        </div>
                                                                        <asp:HiddenField ID="hidjobid" runat="server"></asp:HiddenField>
                                                                    </td>
                                                                </tr>
                                                                <tr>
                                                                    <td>
                                                                        <asp:Label ID="lblmsg" runat="server" CssClass="lbl_red"></asp:Label>
                                                                    </td>
                                                                </tr>
                                                            </table>
                                                        </ContentTemplate>
                                                    </asp:UpdatePanel>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                </td>
                                                <td colspan="3">
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                    <!--End Left-->
                                    <!--Right-->
                                    <td width="400" valign="top">
                                        <table border="0" cellpadding="0" cellspacing="0" width="400">
                                            <tr>
                                                <td height="35" colspan="2">
                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="lbl">
                                                    Reference
                                                </td>
                                                <td>
                                                    <asp:TextBox ID="txtReference" runat="server" CssClass="txtbox" TabIndex="4" Width="250"></asp:TextBox>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td height="5" colspan="2">
                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="lbl">
                                                    Received By
                                                </td>
                                                <td>
                                                    <asp:UpdatePanel ID="pnReceivedBy" runat="server" UpdateMode="conditional">
                                                        <ContentTemplate>
                                                            <asp:DropDownList ID="cboReceivedBy" runat="server" CssClass="txtbox" TabIndex="6">
                                                            </asp:DropDownList>
                                                        </ContentTemplate>
                                                    </asp:UpdatePanel>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td height="5" colspan="2">
                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="lbl">
                                                    Returned By
                                                </td>
                                                <td>
                                                    <asp:UpdatePanel ID="pnlReturnedBy" runat="server" UpdateMode="conditional">
                                                        <ContentTemplate>
                                                            <asp:DropDownList ID="cboReturnedBy" runat="server" CssClass="txtbox" TabIndex="10">
                                                            </asp:DropDownList>
                                                        </ContentTemplate>
                                                    </asp:UpdatePanel>
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                    <!--End Right-->
                                </tr>
                            </table>
                        </td>
                    </tr>
                    <!--end top-->
                    <!--middle-->
                    <tr>
                        <td>
                            <table border="0" cellpadding="0" cellspacing="0" width="800">
                                <tr>
                                    <td height="10">
                                    </td>
                                </tr>
                                <tr>
                                    <td align="center">
                                        <asp:UpdatePanel ID="pnlnjobbno" runat="server" UpdateMode="conditional">
                                            <ContentTemplate>
                                                <asp:GridView ID="grdjobdetails" runat="server" AutoGenerateColumns="False" Width="585">
                                                    <Columns>
                                                        <asp:BoundField HeaderText="Customer" DataField="Customer" ShowHeader="True"></asp:BoundField>
                                                        <asp:BoundField HeaderText="Assessor" DataField="Assessor" ShowHeader="True"></asp:BoundField>
                                                        <asp:BoundField HeaderText="Job Type" DataField="JobType" ShowHeader="True"></asp:BoundField>
                                                        <asp:BoundField HeaderText="Machine" DataField="Machine" ShowHeader="True"></asp:BoundField>
                                                        <asp:BoundField HeaderText="Serial No" DataField="SerialNo" ShowHeader="True"></asp:BoundField>
                                                        <asp:BoundField HeaderText="Due Date" DataField="DueDate" ShowHeader="True"></asp:BoundField>
                                                    </Columns>
                                                    <RowStyle CssClass="grd_content"></RowStyle>
                                                    <HeaderStyle CssClass="grd_head"></HeaderStyle>
                                                    <AlternatingRowStyle CssClass="grd_altcolrs"></AlternatingRowStyle>
                                                </asp:GridView>
                                            </ContentTemplate>
                                        </asp:UpdatePanel>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <table border="0" cellpadding="0" cellspacing="0" width="800">
                                <tr>
                                    <td height="15">
                                    </td>
                                </tr>
                                <tr>
                                    <td align="center">
                                        <usrctrl:GRID ID="THIRDLEVEL" runat="server"></usrctrl:GRID>
                                    </td>
                                </tr>
                                <tr>
                                    <td height="15">
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                    <!--end middle-->
                    <!--bottom-->
                    <tr>
                        <td>
                            <table border="0" cellpadding="0" cellspacing="0" width="800">
                                <tr>
                                    <!--left-->
                                    <td width="400" valign="top">
                                        <table border="0" cellpadding="0" cellspacing="0" width="400">
                                            <tr>
                                                <td class="lbl" width="71">
                                                    Remarks
                                                </td>
                                                <td>
                                                    <asp:TextBox ID="txtRemarks" runat="server" CssClass="txtbox" Height="40" TextMode="MultiLine"
                                                        Width="232" TabIndex="28"></asp:TextBox>
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                    <!--end left-->
                                    <!--Right-->
                                    <td width="400" valign="top">
                                    </td>
                                    <!--end Right-->
                                </tr>
                            </table>
                        </td>
                    </tr>
                    <tr>
                        <td height="15">
                        </td>
                    </tr>
                    <tr>
                        <td align="center">
                        <asp:Panel ID="pnlAMDVC" runat="server">
                            <asp:UpdatePanel ID="UpdatePanelCtrl" runat="server">
                                <ContentTemplate>
                                    <usrctrl:AMDVC ID="AMDVC" runat="server"></usrctrl:AMDVC>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                            </asp:Panel>
                        </td>
                    </tr>
                    <tr>
                        <td height="15">
                        </td>
                    </tr>
                    <!--end bottom-->
                </table>
            </ContentTemplate>
        </asp:UpdatePanel>
        <usrctrl:Color ID="GridColor" runat="server"></usrctrl:Color>
    </div>
    <br />
</asp:Content>
