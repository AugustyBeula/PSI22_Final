<%@ Page Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false"
    CodeFile="TN_Spares_Issues.aspx.vb" Inherits="Service_TN_Spares_Issues" Title="Spare Issues" %>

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

    <script language='javascript' src="../js/SpareIssue.js?v=1.4"></script>

    <script language='javascript' src="../js/UsrCtrl.js"></script>

    <div>
        <asp:ScriptManager ID="ScriptManager1" EnablePartialRendering="true" runat="server">
            <Services>
                <asp:ServiceReference Path="~/webservice/SpareIssuesService.asmx" />
                <asp:ServiceReference Path="../WebService/SearchList.asmx"></asp:ServiceReference>
            </Services>
        </asp:ScriptManager>
        <asp:UpdatePanel ID="UpdatePanelSecond" runat="server" UpdateMode="Conditional" ChildrenAsTriggers="false">
            <ContentTemplate>
                <table class="bor_table" cellspacing="0" cellpadding="0" width="800" align="center"
                    border="0">
                    <tbody>
                        <tr>
                            <td class="head">
                                Spare Issues
                            </td>
                        </tr>
                        <tr>
                            <td height="20">
                                <asp:HiddenField ID="hidSessclr" runat="server"></asp:HiddenField>
                                <asp:HiddenField ID="hidjobno" runat="server"></asp:HiddenField>
                                <asp:HiddenField ID="hidjobid" runat="server"></asp:HiddenField>
                                <asp:HiddenField ID="HidJob_chk" runat="server"></asp:HiddenField>
                                <asp:HiddenField ID="HidJob_chkpop" runat="server"></asp:HiddenField>
                                <asp:HiddenField ID="hidDate" runat="server"></asp:HiddenField>
                                <asp:HiddenField ID="hidGridFormat" runat="server"></asp:HiddenField>
                                <asp:HiddenField ID="hiduomscale" runat="server"></asp:HiddenField>
                                <asp:HiddenField ID="hidyear" runat="server"></asp:HiddenField>
                                <input id="hidspiss" type="hidden" runat="server" />
                                <asp:HiddenField ID="HidPopUp" runat="server" Value="0"></asp:HiddenField>
                                <asp:HiddenField ID="hidGridFill" runat="server"></asp:HiddenField>
                                <asp:HiddenField ID="hidGID" runat="Server"></asp:HiddenField>

                            </td>
                        </tr>
                        <!--top-->
                        <tr>
                            <td>
                                <table cellspacing="0" cellpadding="0" width="800" border="0">
                                    <tbody>
                                        <tr>
                                            <!--Left-->
                                            <td valign="top" width="400">
                                                <table cellspacing="0" cellpadding="0" width="400" border="0">
                                                    <tbody>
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
                                                            <td colspan="4" height="5">
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td class="lbl" width="80">
                                                                V.No
                                                            </td>
                                                            <td width="75">
                                                                <asp:TextBox ID="txtVNo" TabIndex="1" runat="server" Width="75" CssClass="txtbox"
                                                                    Enabled="false"></asp:TextBox>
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
                                                                        <asp:TextBox ID="txtreqdt" TabIndex="2" runat="server" CssClass="txtbox_disable"
                                                                            Enabled="false" MaxLength="50" BorderWidth="1px"></asp:TextBox></td>
                                                                                 <td style="padding-bottom:20px;">
                                                                        <div style="position: absolute" id="divdt" runat="server">
                                                                                <button id="btnreqdt" class="btn" tabindex="3" type="reset" causesvalidation="false">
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
                                                            <td colspan="4" height="5">
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td class="lbl">
                                                                Stock Point
                                                            </td>
                                                            <td colspan="3">
                                                                <asp:UpdatePanel ID="pnlstockpoint" runat="server" UpdateMode="conditional">
                                                                    <ContentTemplate>
                                                                        <asp:DropDownList ID="cboStockPoint" TabIndex="5" runat="server" Width="237" CssClass="txtbox">
                                                                        </asp:DropDownList>
                                                                    </ContentTemplate>
                                                                </asp:UpdatePanel>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td colspan="4" height="5">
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
                                                                                        ListHeight="170" DelayTime="250" ItemSelectedJsFn="fn_ChkJobNo();" WebServiceName="SpareIssuesService"
                                                                                        WebFunctionName="GetJobNo"></usrctrl:SearchList>
                                                                                </td>
                                                                                <td>
                                                                                    <div id="divjobno" runat="server">
                                                                                        <button id="btn_Jobno" class="btn" onclick="fnJobNopopup();" type="submit" causesvalidation="false"
                                                                                            tabindex="9">
                                                                                            ...</button>
                                                                                    </div>
                                                                                    <asp:HiddenField ID="txt_jobid" runat="server"></asp:HiddenField>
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
                                                    </tbody>
                                                </table>
                                            </td>
                                            <!--End left-->
                                            <!--Right-->
                                            <td valign="top" width="400">
                                                <table cellspacing="0" cellpadding="0" width="400" border="0">
                                                    <tbody>
                                                        <tr>
                                                            <td colspan="2" height="35">
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td class="lbl">
                                                                Reference
                                                            </td>
                                                            <td>
                                                                <asp:TextBox ID="txtReference" TabIndex="4" runat="server" Width="250" CssClass="txtbox"></asp:TextBox>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td colspan="2" height="5">
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td class="lbl">
                                                                Issued By
                                                            </td>
                                                            <td>
                                                                <asp:UpdatePanel ID="pnlIssuedBy" runat="server" UpdateMode="conditional">
                                                                    <ContentTemplate>
                                                                        <asp:DropDownList ID="cboIssuedBy" TabIndex="6" runat="server" CssClass="txtbox">
                                                                        </asp:DropDownList>
                                                                    </ContentTemplate>
                                                                </asp:UpdatePanel>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td colspan="2" height="5">
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td class="lbl">
                                                                Received By
                                                            </td>
                                                            <td>
                                                                <asp:UpdatePanel ID="pnlReceivedBy" runat="server" UpdateMode="conditional">
                                                                    <ContentTemplate>
                                                                        <asp:DropDownList ID="cboReceivedBy" TabIndex="10" runat="server" CssClass="txtbox">
                                                                        </asp:DropDownList>
                                                                    </ContentTemplate>
                                                                </asp:UpdatePanel>
                                                            </td>
                                                        </tr>
                                                    </tbody>
                                                </table>
                                            </td>
                                            <!--End Right-->
                                        </tr>
                                    </tbody>
                                </table>
                            </td>
                        </tr>
                        <!--End top-->
                        <!--middle-->
                        <tr>
                            <td>
                                <table cellspacing="0" cellpadding="0" width="800" border="0">
                                    <tbody>
                                        <tr>
                                            <td>
                                                <table cellspacing="0" cellpadding="0" width="800" border="0">
                                                    <tbody>
                                                        <tr>
                                                            <td height="10">
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td align="center">
                                                                <asp:UpdatePanel ID="pnlnjobbno" runat="server" UpdateMode="Conditional">
                                                                    <ContentTemplate>
                                                                        <asp:GridView ID="grdjobdetails" runat="server" AutoGenerateColumns="False" Width="585">
                                                                            <Columns>
                                                                                <asp:BoundField HeaderText="Customer" ItemStyle-Width="250px" DataField="Customer" ShowHeader="True"></asp:BoundField>
                                                                                <asp:BoundField HeaderText="Assessor" ItemStyle-Width="250px" DataField="Assessor" ShowHeader="True"></asp:BoundField>
                                                                                <asp:BoundField HeaderText="Job Type" ItemStyle-Width="250px" DataField="JobType" ShowHeader="True"></asp:BoundField>
                                                                                <asp:BoundField HeaderText="Machine" ItemStyle-Width="100px" DataField="Machine" ShowHeader="True"></asp:BoundField>
                                                                                <asp:BoundField HeaderText="Serial No" ItemStyle-Width="100px" DataField="SerialNo" ShowHeader="True"></asp:BoundField>
                                                                                <asp:BoundField HeaderText="Due Date" ItemStyle-Width="150px" DataField="DueDate" ShowHeader="True"></asp:BoundField>
                                                                            </Columns>
                                                                            <RowStyle CssClass="grd_content"></RowStyle>
                                                                            <HeaderStyle CssClass="grd_head"></HeaderStyle>
                                                                            <AlternatingRowStyle CssClass="grd_altcolrs"></AlternatingRowStyle>
                                                                        </asp:GridView>
                                                                    </ContentTemplate>
                                                                </asp:UpdatePanel>
                                                            </td>
                                                        </tr>
                                                        <!--Part Number Panel-->
                                                        <tr>
                                                            <td>
                                                                <asp:UpdatePanel ID="upnlPartNumber" runat="server" ChildrenAsTriggers="false" UpdateMode="Conditional">
                                                                    <ContentTemplate>
                                                                        <asp:Panel ID="pnlPartNumber" runat="server" CssClass="ANewPartNo">
                                                                            <table border="0" cellpadding="0" cellspacing="0" width="410" class="bor_table">
                                                                                <tr>
                                                                                    <td class="head">
                                                                                        Available New Part Number
                                                                                    </td>
                                                                                </tr>
                                                                                <tr>
                                                                                    <td height="20">
                                                                                        <asp:HiddenField ID="hidNewItemID" runat="Server"></asp:HiddenField>
                                                                                        <asp:HiddenField ID="hidNewPartNumber" runat="Server"></asp:HiddenField>
                                                                                        <asp:HiddenField ID="hidOLDItemID" runat="Server"></asp:HiddenField>
                                                                                        <asp:HiddenField ID="hidOLDPartNumber" runat="Server"></asp:HiddenField>
                                                                                        <asp:HiddenField ID="hidStockFlag" runat="Server" Value="1"></asp:HiddenField>
                                                                                    </td>
                                                                                </tr>
                                                                                <tr>
                                                                                    <td>
                                                                                        <table border="0" cellpadding="0" cellspacing="0" width="400">
                                                                                            <tr>
                                                                                                <td width="395" align="center">
                                                                                                    <asp:Label ID="lblItems" runat="server" CssClass="error_msg"></asp:Label>
                                                                                                </td>
                                                                                            </tr>
                                                                                            <tr>
                                                                                                <td height="20">
                                                                                                    <asp:UpdateProgress ID="udpMsg" runat="server">
                                                                                                        <ProgressTemplate>
                                                                                                            <span class="error_msg">Inprogress...</span><img src="../images/Progress.gif" />&nbsp;
                                                                                                        </ProgressTemplate>
                                                                                                    </asp:UpdateProgress>
                                                                                                </td>
                                                                                            </tr>
                                                                                            <tr>
                                                                                                <td width="395" align="center">
                                                                                                    <asp:Label ID="lblItemStock" runat="server" CssClass="msg_Green"></asp:Label>
                                                                                                </td>
                                                                                            </tr>
                                                                                            <tr>
                                                                                                <td height="20">
                                                                                                </td>
                                                                                            </tr>
                                                                                            <tr>
                                                                                                <td align="center">
                                                                                                    <table border="0" cellpadding="0" cellspacing="0" width="170">
                                                                                                        <tr>
                                                                                                            <td>
                                                                                                                <input id="btnOk" class="btn" onclick="fnPartnoSelect(1);" type="button" value="OK"
                                                                                                                    runat="Server" style="width: 80px;" tabindex="32" />
                                                                                                            </td>
                                                                                                            <td>
                                                                                                                <input id="btnCancel" class="btn" onclick="fnPartnoSelect(0);" type="button" value="Cancel"
                                                                                                                    runat="Server" style="width: 80px;" tabindex="33" />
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
                                                                            </table>
                                                                        </asp:Panel>
                                                                    </ContentTemplate>
                                                                </asp:UpdatePanel>
                                                            </td>
                                                        </tr>
                                                        <!--Part Number Panel-->
                                                    </tbody>
                                                </table>
                                            </td>
                                        </tr>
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
                                    </tbody>
                                </table>
                            </td>
                        </tr>
                        <!--end middle-->
                        <!--bottom-->
                        <tr>
                            <td>
                                <table cellspacing="0" cellpadding="0" width="800" border="0">
                                    <tbody>
                                        <tr>
                                            <!--left-->
                                            <td valign="top" width="400">
                                                <table cellspacing="0" cellpadding="0" width="400" border="0">
                                                    <tbody>
                                                        <tr>
                                                            <td class="lbl" width="71">
                                                                Remarks
                                                            </td>
                                                            <td>
                                                                <asp:TextBox ID="txtRemarks" TabIndex="28" runat="server" Width="233" CssClass="txtbox"
                                                                    TextMode="MultiLine" Height="40"></asp:TextBox>
                                                            </td>
                                                        </tr>
                                                    </tbody>
                                                </table>
                                            </td>
                                            <!--End left-->
                                            <!--Right-->
                                            <td valign="top" width="400">
                                            </td>
                                            <!--End Right-->
                                        </tr>
                                    </tbody>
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
                                <asp:UpdatePanel ID="UpdatePanelCtrl" runat="server" UpdateMode="conditional">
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
                        <!--End Bottom-->
                    </tbody>
                </table>
            </ContentTemplate>
        </asp:UpdatePanel>
        <usrctrl:Color ID="GridColor" runat="server"></usrctrl:Color>
    </div>
    <br />
</asp:Content>
