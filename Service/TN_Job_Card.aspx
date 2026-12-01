<%@ Page Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false" CodeFile="TN_Job_Card.aspx.vb" Inherits="Service_TN_Job_Card" Title="Job Card" %>

<%@ Register TagPrefix="usrctrl" TagName="TAB" Src="~/Usr_Ctrl/job_tab.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="GRID" Src="~/Usr_Ctrl/IdeaGrid_Service.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="AMDVC" Src="~/Usr_Ctrl/usrctrl_GENAMDVC_RightsVer2.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="SearchList" Src="~/Usr_Ctrl/UsrCtrl_SearchListVer2.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="Color" Src="~/Usr_Ctrl/FocusColoring.ascx" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <script language='javascript' src="../js/calendar.js" type="text/javascript"></script>
    <script language='javascript' src="../js/calendar-en.js" type="text/javascript"></script>
    <script language='javascript' src="../js/calendar-setup.js" type="text/javascript"></script>
    <script language='javascript' src="../js/UsrCtrl.js" type="text/javascript"></script>
    <script language='javascript' src="../js/JobDetails.js?v=1.3" type="text/javascript"></script>
    <br />
    <div>
        <asp:ScriptManager ID="ScriptManager1" EnablePartialRendering="true" runat="server">
            <Services>
                <asp:ServiceReference Path="../WebService/JobDService.asmx" />
            </Services>
        </asp:ScriptManager>
        <asp:UpdatePanel ID="UpdatePanelSecond" runat="server" UpdateMode="Conditional" ChildrenAsTriggers="false">
            <ContentTemplate>
                <table cellspacing="0" cellpadding="0" width="853" align="center" border="0">
                    <tbody>
                        <tr>
                            <td>
                                <usrctrl:TAB ID="TAB" runat="server"></usrctrl:TAB>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <table class="bor_table" cellspacing="0" cellpadding="0" width="853" border="0">
                                    <tbody>
                                        <tr>
                                            <td class="head">Job Card Details</td>
                                        </tr>
                                        <tr>
                                            <td height="20">
                                                <input id="hidmid" type="hidden" runat="server" />
                                                <input id="hiddate" type="hidden" runat="server" />
                                                <input id="hidid" type="hidden" runat="server" />
                                                <input id="hidyear" type="hidden" runat="server" />
                                                <input id="hidcid" type="hidden" runat="server" />
                                                <asp:HiddenField ID="Hid_Rework" runat="server"></asp:HiddenField>
                                                <asp:HiddenField ID="hidqtyoverridable" runat="server"></asp:HiddenField>
                                                <asp:HiddenField ID="hidSessclr" runat="server"></asp:HiddenField>
                                                  <asp:HiddenField ID="hidGID" runat="Server"></asp:HiddenField>
                                            </td>
                                        </tr>
                                        <!--top-->
                                        <tr>
                                            <td>
                                                <table cellspacing="0" cellpadding="0" width="853" border="0">
                                                    <tbody>
                                                        <tr>
                                                            <!--left-->
                                                            <td valign="top" width="427">
                                                                <table cellspacing="0" cellpadding="0" width="427" border="0">
                                                                    <tbody>
                                                                        <tr>
                                                                            <td class="lbl">Job No</td>
                                                                            <td>
                                                                                <asp:TextBox ID="txtJobNo" TabIndex="1" runat="server" CssClass="txtbox" Width="100"></asp:TextBox></td>
                                                                            <td class="lbl">Date</td>
                                                                            <td>
                                                                                <asp:UpdatePanel ID="UpdatePaneldate" runat="server" UpdateMode="Conditional">
                                                                                    <ContentTemplate>
                                                                                        <table>
                                                                                            <tr>
                                                                                                <td>
                                                                                                    <asp:TextBox ID="txtdate" TabIndex="2" runat="server" CssClass="txtbox_disable" BorderWidth="1px" MaxLength="50" Enabled="false"></asp:TextBox></td>
                                                                                                <td style="padding-bottom: 20px;">
                                                                                                    <div style="position: absolute" id="divdt" runat="server">
                                                                                                        <button id="btndate" class="btn" type="reset" causesvalidation="false">...</button></div>
                                                                                                </td>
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
                                                                            <td class="lbl">Customer</td>
                                                                            <td colspan="3">
                                                                                <asp:TextBox ID="txtCustomer" TabIndex="4" runat="server" CssClass="txtbox" Width="298"></asp:TextBox></td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td colspan="4" height="5"></td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td class="lbl">MRN No</td>
                                                                            <td>
                                                                                <asp:TextBox ID="txtMRNNO" TabIndex="6" runat="server" CssClass="txtbox" Width="100"></asp:TextBox></td>
                                                                            <td class="lbl">Date</td>
                                                                            <td>
                                                                                <asp:UpdatePanel ID="UpdatePanelMRNDate" runat="server" UpdateMode="Conditional">
                                                                                    <ContentTemplate>
                                                                                        <table>
                                                                                            <tr>
                                                                                                <td>


                                                                                                    <asp:TextBox ID="txtMRNDate" TabIndex="7" runat="server" CssClass="txtbox_disable" BorderWidth="1px" MaxLength="50" Enabled="false"></asp:TextBox></td>
                                                                                                <td style="padding-bottom: 20px;">
                                                                                                    <div style="position: absolute" id="divdtMRN" runat="server">
                                                                                                        <button id="btnMRNDate" class="btn" type="reset" causesvalidation="false">...</button></div>
                                                                                                </td>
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
                                                                            <td class="lbl">Job Type</td>
                                                                            <td colspan="3">
                                                                                <asp:RadioButton ID="optNew" TabIndex="8" runat="server" CssClass="lbl_chk" GroupName="opt_JobType" Text="New"></asp:RadioButton>
                                                                                <asp:RadioButton ID="optRework" TabIndex="9" runat="server" CssClass="lbl_chk" GroupName="opt_JobType" Text="Rework"></asp:RadioButton></td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td colspan="4" height="5"></td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td class="lbl">Machine</td>
                                                                            <td colspan="3">
                                                                                <asp:TextBox ID="txtMachine" TabIndex="11" runat="server" CssClass="txtbox" Width="298" MaxLength="50"></asp:TextBox></td>
                                                                        </tr>
                                                                    </tbody>
                                                                </table>
                                                            </td>
                                                            <!--End left-->
                                                            <!--right-->
                                                            <td valign="top" width="426">
                                                                <table cellspacing="0" cellpadding="0" width="426" border="0">
                                                                    <tbody>
                                                                        <tr>
                                                                            <td class="lbl" width="100">Reference</td>
                                                                            <td>
                                                                                <asp:TextBox ID="txtReference" TabIndex="3" runat="server" CssClass="txtbox_big" Width="250" MaxLength="50"></asp:TextBox></td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td colspan="2" height="5"></td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td class="lbl">Assessor</td>
                                                                            <td>
                                                                                <asp:DropDownList ID="cboAssessor" TabIndex="5" runat="server" CssClass="txtbox" Width="154"></asp:DropDownList></td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td colspan="2" height="5"></td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td colspan="2" height="28">&nbsp;</td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td colspan="2" height="5"></td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td class="lbl">Prev Job</td>
                                                                            <td>
                                                                                <asp:DropDownList ID="cboPrevJob" TabIndex="10" runat="server" CssClass="txtbox" Width="154"></asp:DropDownList></td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td colspan="2" height="5"></td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td class="lbl">Serial No</td>
                                                                            <td>
                                                                                <asp:TextBox ID="txtSerialNo" TabIndex="12" runat="server" CssClass="txtbox" MaxLength="50"></asp:TextBox></td>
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
                                        <!--Endtop-->
                                        <tr>
                                            <td height="15"></td>
                                        </tr>
                                        <!--middle-->
                                        <tr>
                                            <td>
                                                <table cellspacing="0" cellpadding="0" width="853" border="0">
                                                    <tbody>
                                                        <tr>
                                                            <td valign="top">
                                                                <!--left-->
                                                                <table cellspacing="0" cellpadding="0" width="427" border="0">
                                                                    <tbody>
                                                                        <tr>
                                                                            <td width="62"></td>
                                                                            <td valign="top">
                                                                                <usrctrl:GRID ID="THIRDLEVEL" runat="server"></usrctrl:GRID>
                                                                            </td>
                                                                        </tr>
                                                                    </tbody>
                                                                </table>
                                                                <!--end left-->
                                                            </td>
                                                            <!--right-->
                                                            <td valign="top" width="426">
                                                                <table cellspacing="0" cellpadding="0" width="426" border="0">
                                                                    <tbody>
                                                                        <tr>
                                                                            <td style="height: 23px" class="lbl" width="100">Spares</td>
                                                                            <td style="height: 23px">
                                                                                <asp:TextBox ID="txtSpares" TabIndex="23" onkeypress="return PrecessKeyDecimal(this,event);" runat="server" CssClass="txtbox" MaxLength="8"></asp:TextBox></td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td colspan="2" height="5"></td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td class="lbl" width="100">Service</td>
                                                                            <td>
                                                                                <asp:TextBox ID="txtService" TabIndex="24" onkeypress="return PrecessKeyDecimal(this,event);" runat="server" CssClass="txtbox" MaxLength="8"></asp:TextBox></td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td colspan="2" height="5"></td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td class="lbl" width="100">Total</td>
                                                                            <td>
                                                                                <asp:TextBox ID="txtTotal" TabIndex="25" runat="server" CssClass="txtbox"></asp:TextBox></td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td colspan="2" height="5"></td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td class="lbl" width="100">Due Date</td>
                                                                            <td>
                                                                                <asp:UpdatePanel ID="UpdatePanelDueDate" runat="server" UpdateMode="Conditional">
                                                                                    <ContentTemplate>
                                                                                        <table>
                                                                                            <tr>

                                                                                                <td>


                                                                                                    <asp:TextBox ID="txtDueDate" TabIndex="26" runat="server" Width="150" CssClass="txtbox_disable" BorderWidth="1px" MaxLength="50" Enabled="false"></asp:TextBox></td>
                                                                                                <td style="padding-bottom: 20px;">
                                                                                                    <div style="position: absolute" id="divdtDUE" runat="server">
                                                                                                        <button id="btnDueDate" class="btn" type="reset" causesvalidation="false">...</button></div>
                                                                                                </td>
                                                                                            </tr>
                                                                                        </table>
                                                                                    </ContentTemplate>
                                                                                </asp:UpdatePanel>
                                                                            </td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td colspan="2" height="5"></td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td class="lbl" width="100">Security</td>
                                                                            <td>
                                                                                <asp:TextBox ID="txtSecurity" TabIndex="27" runat="Server" CssClass="txtbox"></asp:TextBox></td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td colspan="2" height="5"></td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td class="lbl" width="100">In Pass No</td>
                                                                            <td>
                                                                                <asp:TextBox ID="txtInPassNo" TabIndex="28" runat="server" CssClass="txtbox"></asp:TextBox></td>
                                                                        </tr>
                                                                    </tbody>
                                                                </table>
                                                            </td>
                                                            <!--endright-->
                                                        </tr>
                                                    </tbody>
                                                </table>
                                            </td>
                                        </tr>
                                        <!--end middle-->
                                        <tr>
                                            <td height="15"></td>
                                        </tr>
                                        <!--bottom-->
                                        <tr>
                                            <td>
                                                <table cellspacing="0" cellpadding="0" width="853" border="0">
                                                    <tbody>
                                                        <tr>
                                                            <!--left-->
                                                            <td valign="top" width="427">
                                                                <table cellspacing="0" cellpadding="0" width="427" border="0">
                                                                    <tbody>
                                                                        <tr>
                                                                            <td class="lbl" width="67">Remarks</td>
                                                                            <td>
                                                                                <asp:TextBox ID="txtRemarks" TabIndex="29" runat="server" CssClass="txtbox" Width="299" Height="40" TextMode="MultiLine"></asp:TextBox></td>
                                                                        </tr>
                                                                    </tbody>
                                                                </table>
                                                            </td>
                                                            <!--end left-->
                                                            <!--right-->
                                                            <td valign="top" width="426"></td>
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
                                        <!--end bottom-->
                                    </tbody>
                                </table>
                            </td>
                        </tr>
                    </tbody>
                </table>
            </ContentTemplate>
        </asp:UpdatePanel>
        <usrctrl:Color ID="GridColor" runat="server"></usrctrl:Color>
    </div>
    <br />
</asp:Content>

