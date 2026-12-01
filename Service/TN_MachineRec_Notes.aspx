<%@ Page Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false" CodeFile="TN_MachineRec_Notes.aspx.vb" Inherits="Service_TN_MachineComp_Notes" Title="Machine Received Note" %>

<%@ Register TagPrefix="usrctrl" TagName="GRID" Src="~/Usr_Ctrl/IdeaGrid_Service.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="AMDVC" Src="~/Usr_Ctrl/usrctrl_GENAMDVC_RightsVer2.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="SearchList" Src="~/Usr_Ctrl/UsrCtrl_SearchListVer2.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="Color" Src="~/Usr_Ctrl/FocusColoring.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="GComplaints" Src="~/Usr_Ctrl/IdeaGrid_Stock.ascx" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script language='javascript' src="../js/calendar.js" type="text/javascript"></script>
    <script language='javascript' src="../js/calendar-en.js" type="text/javascript"></script>
    <script language='javascript' src="../js/calendar-setup.js" type="text/javascript"></script>
    <script language='javascript' src="../js/UsrCtrl.js" type="text/javascript"></script>
    <script language='javascript' src="../js/MRN.js?v=1.3" type="text/javascript"></script>
    <br />
    <div>
        <asp:ScriptManager ID="ScriptManager1" EnablePartialRendering="true" runat="server">
            <Services>
                <asp:ServiceReference Path="../WebService/MRNService.asmx" />
                <asp:ServiceReference Path="../WebService/SearchList.asmx"></asp:ServiceReference>
            </Services>
        </asp:ScriptManager>
        <asp:UpdatePanel ID="UpdatePanelSecond" runat="server" UpdateMode="Conditional" ChildrenAsTriggers="false">
            <ContentTemplate>
                <table class="bor_table" cellspacing="0" cellpadding="0" width="900" align="center" border="0">
                    <tbody>
                        <tr>
                            <td class="head">Machine Received Note</td>
                        </tr>
                        <tr>
                            <td height="20">
                                <input id="hidid" type="hidden" runat="server" />
                                <asp:HiddenField ID="hidjobcomplaintid" runat="server"></asp:HiddenField>
                                <asp:HiddenField ID="hidjobid" runat="server"></asp:HiddenField>
                                <asp:HiddenField ID="hidComppopup" runat="server"></asp:HiddenField>
                                <asp:HiddenField ID="hid_SessionClear" runat="server"></asp:HiddenField>
                                <input id="hidcid" type="hidden" runat="server" />
                                <input id="hidyear" type="hidden" runat="server" />
                                <input id="hiddate" type="hidden" runat="server" />
                                <asp:HiddenField ID="hidqtyoverridable" runat="server"></asp:HiddenField>
                                <asp:HiddenField ID="hidGridFormat" runat="server"></asp:HiddenField>
                                <asp:HiddenField ID="hidGridFill" runat="server"></asp:HiddenField>
                                <asp:HiddenField ID="hidSessclr" runat="server"></asp:HiddenField>
                                <asp:HiddenField ID="Hid_Rework" runat="server"></asp:HiddenField>
                                <asp:HiddenField ID="hidAssessors" runat="server"></asp:HiddenField>
                                <asp:HiddenField ID="hidAssessorsID" runat="server"></asp:HiddenField>
                                    <asp:HiddenField ID="hidGID" runat="Server"></asp:HiddenField>

                            </td>
                        </tr>
                        <!--top-->
                        <tr>
                            <td>
                                <table cellspacing="0" cellpadding="0" width="900" border="0">
                                    <tbody>
                                        <tr>
                                            <!--left-->
                                            <td valign="top" width="450">
                                                <table cellspacing="0" cellpadding="0" width="450" border="0">
                                                    <tbody>
                                                        <tr>
                                                            <td></td>
                                                            <td colspan="3">
                                                                <asp:UpdatePanel ID="pnlLastVoucherNo" runat="server" UpdateMode="conditional">
                                                                    <ContentTemplate>
                                                                        <table border="0" cellpadding="0" cellspacing="0" width="300">
                                                                            <tr>
                                                                                <td width="108">
                                                                                    <img src="../images/Last_VNO.gif" /></td>
                                                                                <td width="28">
                                                                                    <img src="../images/arrow.gif" /></td>
                                                                                <td>
                                                                                    <asp:Label ID="lblLastVoucherNo" runat="server" Text="12" CssClass="lbl_invoice"></asp:Label></td>
                                                                            </tr>
                                                                        </table>
                                                                    </ContentTemplate>
                                                                </asp:UpdatePanel>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td colspan="4" height="5"></td>
                                                        </tr>
                                                        <tr>
                                                            <td class="lbl" width="98">MRN No</td>
                                                            <td width="85">
                                                                <asp:TextBox ID="txtJobNo" TabIndex="1" runat="server" Width="75" CssClass="txtbox_no"></asp:TextBox></td>
                                                            <td class="lbl" width="60">Dt & Tm</td>
                                                            <td width="197">
                                                                <asp:UpdatePanel ID="UpdatePaneldate" runat="server" UpdateMode="Conditional">
                                                                    <ContentTemplate>
                                                                        <table border="0" cellpadding="0" cellspacing="0" width="182">
                                                                            <tr>
                                                                                <td width="90">
                                                                                    <asp:TextBox ID="txtDate" TabIndex="2" runat="server" MaxLength="50" CssClass="txtbox_disable" Enabled="false" BorderWidth="1px" Width="82"></asp:TextBox></td>
                                                                                <td>
                                                                                    <asp:TextBox ID="txtTime" runat="server" CssClass="txtbox_disable" Width="50" MaxLength="5" TabIndex="2"></asp:TextBox></td>
                                                                                <td style="padding-bottom: 20px;">
                                                                                    <div style="position: absolute" id="divdt" runat="server">
                                                                                        <button id="btnDate" class="btn" tabindex="3" type="reset" causesvalidation="false">...</button></div>
                                                                                </td>
                                                                            </tr>
                                                                        </table>
                                                                    </ContentTemplate>
                                                                </asp:UpdatePanel>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td colspan="4" height="4"></td>
                                                        </tr>
                                                        <tr>
                                                            <td class="lbl">Customer</td>
                                                            <td colspan="3">
                                                                <table cellspacing="0" cellpadding="0" width="352" border="0">
                                                                    <tbody>
                                                                        <tr>
                                                                            <td width="297">
                                                                                <usrctrl:SearchList ID="usrctrlCustomer" UsrCtrlListWidth="450" TabIndex="5" runat="server" UsrCtrlEnabled="true" WebFunctionName="fnCustomers" WebServiceName="SearchList" ItemSelectedJsFn="fncustomerselected();" DelayTime="250" ListHeight="170" UsrCtrlWidth="289" MaxLength="50"></usrctrl:SearchList>
                                                                            </td>
                                                                            <td>
                                                                                <input id="btnSearch" class="btn" onclick="fnCustomerSearch(1);" type="button" value="..." runat="server" /></td>
                                                                            <td>
                                                                                <input id="btnnew" class="btn" onclick="fnCustomerSearch(2);" type="button" value="New" runat="server" /></td>
                                                                        </tr>
                                                                    </tbody>
                                                                </table>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td colspan="4" height="2"></td>
                                                        </tr>
                                                        <tr>
                                                            <td class="lbl" valign="top">Address</td>
                                                            <td colspan="3">
                                                                <asp:TextBox ID="txtAddress" runat="server" Enabled="false" ReadOnly="True" TextMode="multiline" Height="61" Width="288" CssClass="txtbox_bold" TabIndex="7"></asp:TextBox></td>
                                                        </tr>
                                                        <tr>
                                                            <td colspan="4" height="5"></td>
                                                        </tr>
                                                        <tr>
                                                        </tr>
                                                    </tbody>
                                                </table>
                                            </td>
                                            <!--end left-->
                                            <!--right-->
                                            <td valign="top" width="450">
                                                <table cellspacing="0" cellpadding="0" width="450" border="0">
                                                    <tbody>
                                                        <tr>
                                                            <td colspan="2" height="35"></td>
                                                        </tr>
                                                        <tr>
                                                            <td class="lbl" width="100">Reference</td>
                                                            <td colspan="3" width="350">
                                                                <asp:TextBox ID="txtReference" TabIndex="4" runat="server" Width="274" CssClass="txtbox_big" MaxLength="50"></asp:TextBox></td>
                                                        </tr>
                                                        <tr>
                                                            <td colspan="2" height="5"></td>
                                                        </tr>
                                                        <tr>
                                                            <td class="lbl" width="100">Assessor</td>
                                                            <td colspan="3" width="350">
                                                                <asp:UpdatePanel ID="pnlAssessor" runat="server" UpdateMode="conditional">
                                                                    <ContentTemplate>
                                                                        <%--<asp:DropDownList id="cboAssessor" tabIndex=7 runat="server" CssClass="txtbox" Width="278"></asp:DropDownList>
                                                                        --%>
                                                                        <usrctrl:SearchList ID="usrctrlAssessor" TabIndex="7" runat="server" UsrCtrlEnabled="true" WebFunctionName="fnExecutives" WebServiceName="SearchList" ItemSelectedJsFn="fnAssessorsselected();" DelayTime="250" ListHeight="170" UsrCtrlWidth="289" MaxLength="50" />
                                                                    </ContentTemplate>
                                                                </asp:UpdatePanel>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td colspan="2" height="5"></td>
                                                        </tr>
                                                        <tr>
                                                            <td class="lbl" width="100">Prev Job</td>
                                                            <td width="110">
                                                                <asp:UpdatePanel ID="UpdatePanelprecjob" runat="server" UpdateMode="Conditional">
                                                                    <ContentTemplate>
                                                                        <asp:DropDownList ID="cboPrevJob" runat="server" CssClass="txtbox" Width="100" TabIndex="10"></asp:DropDownList>
                                                                    </ContentTemplate>
                                                                    <Triggers>
                                                                        <asp:AsyncPostBackTrigger ControlID="optNew" EventName="CheckedChanged"></asp:AsyncPostBackTrigger>
                                                                        <asp:AsyncPostBackTrigger ControlID="optRework" EventName="CheckedChanged"></asp:AsyncPostBackTrigger>
                                                                    </Triggers>
                                                                </asp:UpdatePanel>
                                                            </td>
                                                            <td class="lbl" width="60">Due Date</td>
                                                            <td width="175">
                                                                <asp:UpdatePanel ID="UpdatePanelDueDate" runat="server" UpdateMode="Conditional">
                                                                    <ContentTemplate>
                                                                        <table>
                                                                            <tr>
                                                                                <td>
                                                                                    <asp:TextBox ID="txtDueDate" runat="server" CssClass="txtbox_disable" BorderWidth="1px" MaxLength="50" Enabled="false" TabIndex="11"></asp:TextBox></td>
                                                                                <td style="padding-bottom: 20px;">
                                                                                    <div style="position: absolute" id="div1" runat="server">
                                                                                        <button id="btnDueDate" class="btn" type="reset" causesvalidation="false" tabindex="12">...</button></div>
                                                                                </td>
                                                                            </tr>
                                                                        </table>
                                                                    </ContentTemplate>
                                                                </asp:UpdatePanel>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td class="lbl">Job Type</td>
                                                            <td colspan="3">
                                                                <asp:UpdatePanel ID="pnlJobType" runat="server" UpdateMode="conditional">
                                                                    <ContentTemplate>
                                                                        <asp:RadioButton ID="optNew" TabIndex="8" runat="server" CssClass="lbl_chk" GroupName="opt_JobType" Text="New"></asp:RadioButton>
                                                                        <asp:RadioButton ID="optRework" TabIndex="9" runat="server" CssClass="lbl_chk" GroupName="opt_JobType" Text="Rework"></asp:RadioButton>
                                                                    </ContentTemplate>
                                                                </asp:UpdatePanel>
                                                            </td>
                                                        </tr>

                                                    </tbody>
                                                </table>
                                            </td>
                                            <!--end right-->
                                        </tr>
                                    </tbody>
                                </table>
                            </td>
                        </tr>
                        <!--end top-->
                        <!--middle-->
                        <tr>
                            <td>
                                <asp:Panel ID="pnlComplaint" runat="server" CssClass="complaint">
                                    <table class="bor_table" cellspacing="0" cellpadding="0" width="600" border="0">
                                        <tbody>
                                            <tr>
                                                <td class="head">Complaints</td>
                                            </tr>
                                            <tr>
                                                <td height="20"></td>
                                            </tr>
                                            <tr>
                                                <td style="height: 19px" align="center">
                                                    <usrctrl:GComplaints ID="FIFTHLEVEL" runat="server"></usrctrl:GComplaints>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td style="height: 20px"></td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <table cellspacing="0" cellpadding="0" width="110" align="center" border="0">
                                                        <tbody>
                                                            <tr>
                                                                <td>
                                                                    <asp:HiddenField ID="hidcomplaintid" runat="server"></asp:HiddenField>
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td style="height: 18px">
                                                                    <!-- <asp:Button id="btnOk1" runat="server" CssClass="btnusrctrl" tabindex="45" Text="OK" OnClientClick="fnComplaint(1);"></asp:Button>-->
                                                                    <input type="button" id="btnOk" runat="server" class="btnusrctrl" tabindex="45" value="OK" onclick="fnComplaint(1);" /></td>
                                                                <td style="height: 18px">
                                                                    <!--<asp:Button id="btnCancel1" runat="server" tabindex="46" CssClass="btnusrctrl" Text="Cancel" OnClientClick="fnComplaint(2);"></asp:Button> -->
                                                                    <input type="button" id="btnCancel" runat="server" tabindex="46" class="btnusrctrl" value="Cancel" onclick="fnComplaint(2);" />
                                                                </td>
                                                            </tr>
                                                        </tbody>
                                                    </table>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td height="15"></td>
                                            </tr>
                                        </tbody>
                                    </table>
                                </asp:Panel>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <table cellspacing="0" cellpadding="0" width="900" border="0">
                                    <tbody>
                                        <tr>
                                            <td height="20"></td>
                                        </tr>
                                        <tr>
                                            <td align="center">
                                                <usrctrl:GRID ID="THIRDLEVEL" runat="server"></usrctrl:GRID>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td height="20"></td>
                                        </tr>
                                    </tbody>
                                </table>
                            </td>
                        </tr>
                        <!--end middle-->
                        <!--bottom-->
                        <tr>
                            <td>
                                <table cellspacing="0" cellpadding="0" width="900" border="0">
                                    <tbody>
                                        <tr>
                                            <!--left-->
                                            <td valign="top" width="450">
                                                <table cellspacing="0" cellpadding="0" width="1100" border="0">
                                                    <tbody>
                                                        <tr>
                                                            <td class="lbl" width="100">Security Guard</td>
                                                            <td width="150">
                                                                <asp:TextBox ID="txtSecurityGuard" TabIndex="47" runat="server" CssClass="txtbox" MaxLength="50"></asp:TextBox></td>
                                                            <td class="lbl" width="75">In Pass No</td>
                                                            <td width="125">
                                                                <asp:TextBox ID="txtInPassNo" TabIndex="48" runat="server" Width="100" CssClass="txtbox" MaxLength="50"></asp:TextBox></td>
                                                            <td class="lbl" width="175">Machine Received From</td>
                                                            <td width="145">
                                                                <asp:TextBox ID="txtMRFName" TabIndex="49" onchange="fnMFRNchanged();" runat="server" Width="200" CssClass="txtbox" MaxLength="50"></asp:TextBox></td>
                                                            <td class="lbl" width="75">Contact No</td>
                                                            <td width="125">
                                                                <asp:TextBox ID="txtMRFContact" TabIndex="50" runat="server" Width="100" Enabled="false" CssClass="txtbox" MaxLength="15"></asp:TextBox></td>
                                                        </tr>
                                                        <tr>
                                                            <td colspan="4" height="5"></td>
                                                        </tr>
                                                        <tr>
                                                            <td class="lbl">Remarks</td>
                                                            <td colspan="3">
                                                                <asp:TextBox ID="txtRemarks" TabIndex="51" runat="server" Width="330" CssClass="txtbox" MaxLength="1000" Height="40" TextMode="MultiLine"></asp:TextBox></td>
                                                        </tr>
                                                    </tbody>
                                                </table>
                                            </td>
                                            <!--end left-->
                                            <!--right-->
                                            <td valign="top" width="450"></td>
                                            <!--end right-->
                                        </tr>
                                    </tbody>
                                </table>
                            </td>
                        </tr>
                        <tr>
                            <td height="15"></td>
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
                        <tr>
                            <td height="5">
                                <asp:UpdatePanel ID="pnljobcomid" runat="server" UpdateMode="conditional">
                                    <ContentTemplate>
                                        <asp:HiddenField ID="hidjobcomid" runat="server"></asp:HiddenField>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </td>
                        </tr>
                        <!--endbottom-->
                    </tbody>
                </table>
            </ContentTemplate>
        </asp:UpdatePanel>
        <usrctrl:Color ID="GridColor" runat="server"></usrctrl:Color>
    </div>
    <br />
</asp:Content>



