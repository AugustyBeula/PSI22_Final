<%@ Page Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false" CodeFile="TN_Stock_Request.aspx.vb" Inherits="Stock_TN_Stock_Request" Title="Stock Request" %>

<%@ Register TagPrefix="usrctrl" TagName="GRID" Src="~/Usr_Ctrl/IdeaGrid_Stock.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="AMDVC" Src="~/Usr_Ctrl/usrctrl_GENAMDVC_RightsVer2.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="Color" Src="~/Usr_Ctrl/FocusColoring.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="SearchList" Src="~/Usr_Ctrl/UsrCtrl_SearchListVer2.ascx" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <br />
    <script language='javascript' src="../js/ideavalidation.js"></script>
    <script language='javascript' src="../js/calendar.js"></script>
    <script language='javascript' src="../js/calendar-en.js"></script>
    <script language='javascript' src="../js/calendar-setup.js"></script>
    <script language='javascript' src="../js/Usrctrl.js"></script>
    <script language='javascript' src="../js/StockRequest.js?v=2.4"></script>
    <div>
        <asp:ScriptManager ID="ScriptManager1" EnablePartialRendering="true" runat="server">
            <Services>
                <asp:ServiceReference Path="../webservice/StockRequestService.asmx" />
                <asp:ServiceReference Path="../webservice/SearchList.asmx" />
            </Services>
        </asp:ScriptManager>
        <asp:UpdatePanel ID="UPlStockRequest" UpdateMode="Conditional" runat="server" ChildrenAsTriggers="false">
            <ContentTemplate>
                <table border="0" cellpadding="0" cellspacing="0" width="853" align="center" class="bor_table">
                    <tr>
                        <td class="head">Stock Request</td>
                    </tr>
                    <tr>
                        <td height="20">
                            <asp:HiddenField ID="hidCurrDt" runat="server" />
                            <asp:HiddenField ID="hidSessClear" runat="server" />
                            <asp:HiddenField ID="hidExeID" runat="server" />
                            <asp:HiddenField ID="hidExeName" runat="server" />
                            <asp:HiddenField ID="hidAoptions" runat="server" />
                            <asp:HiddenField ID="hidpyear" runat="server" />
                            <asp:HiddenField ID="hidsr" runat="server" />
                            <asp:HiddenField ID="hidStatusComplete" runat="server" />
                            <asp:HiddenField ID="hidenabled" runat="server" />
                            <asp:HiddenField ID="hidGID" runat="Server" />
                        </td>
                    </tr>
                    <!--Top-->
                    <tr>
                        <td>
                            <table border="0" cellpadding="0" cellspacing="0" width="853">
                                <tr>
                                    <!--Left-->
                                    <td width="427" valign="top">
                                        <table border="0" cellpadding="0" cellspacing="0" width="427">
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
                                                                        <asp:Label ID="lblLastRequestNo" runat="server" Text="12" CssClass="lbl_invoice"></asp:Label></td>
                                                                </tr>
                                                            </table>
                                                        </ContentTemplate>
                                                    </asp:UpdatePanel>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td height="5" colspan="2"></td>
                                            </tr>
                                            <tr>
                                                <td class="lbl" width="100">R.No</td>
                                                <td width="100">
                                                    <asp:TextBox ID="txtRNO" TabIndex="1" runat="server" Width="100" CssClass="txtbox_no" Enabled="False"></asp:TextBox></td>
                                                <td class="lbl" width="70">Date</td>
                                                <td width="157">
                                                    <asp:UpdatePanel ID="UpdatePaneldate" runat="server" UpdateMode="Conditional">
                                                        <ContentTemplate>
                                                            <table>
                                                                <tr>
                                                                    <td>
                                                                        <asp:TextBox ID="txtDate" TabIndex="2" runat="server" CssClass="txtbox_disable" MaxLength="50" Enabled="false"></asp:TextBox>
                                                                    </td>
                                                                    <td style="padding-bottom:20px;">
                                                                        <div style="position: absolute" id="divdt" runat="server">
                                                                            <button id="btnreqdt" class="btn" tabindex="3" type="reset" causesvalidation="false">...</button>
                                                                        </div>
                                                                    </td>
                                                                </tr>
                                                            </table>


                                                        </ContentTemplate>
                                                    </asp:UpdatePanel>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td height="5" colspan="2"></td>
                                            </tr>
                                            <tr>
                                                <td class="lbl">Request By</td>
                                                <td colspan="3">
                                                    <usrctrl:SearchList ID="usrctrlExecutive" TabIndex="5" runat="server" UsrCtrlWidth="276" UsrCtrlListWidth="279" maxlength="50" ListHeight="170" DelayTime="250" WebServiceName="SearchList" WebFunctionName="fnExecutives" ItemSelectedJsFn="fnSelectExeDet();" ValidateJsFn="" />
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                    <!--End Left-->
                                    <!--Right-->
                                    <td width="426" valign="top">
                                        <table border="0" cellpadding="0" cellspacing="0" width="426">
                                            <tr>
                                                <td></td>
                                                <td height="31">
                                                    <asp:Label ID="lblStatus" runat="server" CssClass="lbl_invoice"></asp:Label></td>
                                            </tr>
                                            <tr>
                                                <td height="5" colspan="2"></td>
                                            </tr>
                                            <tr>
                                                <td class="lbl">Request To</td>
                                                <td>
                                                    <asp:DropDownList ID="cboRequestTo" TabIndex="4" runat="server" Width="277" CssClass="txtbox"></asp:DropDownList></td>
                                            </tr>
                                            <tr>
                                                <td height="5" colspan="2"></td>
                                            </tr>
                                            <tr>
                                                <td class="lbl">Purpose</td>
                                                <td>
                                                    <asp:DropDownList ID="cboPurpose" TabIndex="6" runat="server" Width="277" CssClass="txtbox"></asp:DropDownList></td>
                                            </tr>
                                        </table>
                                    </td>
                                    <!--End Right-->
                                </tr>
                            </table>
                        </td>
                    </tr>
                    <!--End Top-->
                    <!--middle-->
                    <tr>
                        <td height="20"></td>
                    </tr>
                    <tr>
                        <td>
                            <table border="0" cellpadding="0" cellspacing="0" width="853">
                                <tr>
                                    <td align="center">
                                        <usrctrl:GRID ID="THIRDLEVEL" runat="server" />
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                    <tr>
                        <td height="20"></td>
                    </tr>
                    <!--End Middle-->
                    <!--Bottom-->
                    <tr>
                        <td>
                            <table border="0" cellpadding="0" cellspacing="0" width="853">
                                <tr>
                                    <!--Left-->
                                    <td width="427" valign="top">
                                        <table border="0" cellpadding="0" cellspacing="0" width="427">
                                            <tr>
                                                <td class="lbl" width="94">Due Date</td>
                                                <td width="333">
                                                    <asp:UpdatePanel ID="UpdatePanelduedate" runat="server" UpdateMode="Conditional">
                                                        <ContentTemplate>
                                                            <table>
                                                                <tr>
                                                                    <td>
                                                                        <asp:TextBox ID="txtDueDate" TabIndex="24" runat="server" CssClass="txtbox_disable" MaxLength="50" Enabled="false" BorderWidth="1px"></asp:TextBox>
                                                                    </td>
                                                                    <td style="padding-bottom:20px;">
                                                                         <div style="position: absolute">
                                                                <button id="btnduedate" class="btn" tabindex="25" type="reset" causesvalidation="false">...</button>
                                                            </div>
                                                                    </td>
                                                                </tr>
                                                            </table>
                                                            
                                                           
                                                        </ContentTemplate>
                                                    </asp:UpdatePanel>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td height="5" colspan="2"></td>
                                            </tr>
                                            <tr>
                                                <td class="lbl">Remarks</td>
                                                <td>
                                                    <asp:TextBox ID="txtRemarks" TabIndex="26" runat="server" CssClass="txtbox" Width="277" TextMode="MultiLine" Height="40px"></asp:TextBox></td>
                                            </tr>
                                            <tr>
                                                <td height="5" colspan="2"></td>
                                            </tr>
                                            <tr>
                                                <td></td>
                                                <td>
                                                    <div id="divShortClose" runat="server">
                                                        <asp:CheckBox ID="chkShortClose" TabIndex="27" runat="server" CssClass="lbl_chk" Text="Short Close" />
                                                    </div>
                                                    <div id="divCancelled" runat="server">
                                                        <asp:CheckBox ID="chkCancelled" TabIndex="28" runat="server" CssClass="lbl_chk" Text="Cancelled" />
                                                    </div>
                                            </tr>
                                        </table>
                                    </td>
                                    <!--end Left-->
                                    <!--Right-->
                                    <td width="426" valign="top">
                                        <div id="divcomcan" class="hiddencol" runat="server">
                                            <asp:CheckBox ID="chkCompleted" runat="server" TabIndex="18" Text="Completed" CssClass="lbl_chk" />&nbsp;
                                            <asp:CheckBox ID="chkCancel" runat="server" TabIndex="19" Text="Cancel" CssClass="lbl_chk" />
                                        </div>
                                    </td>
                                    <!--End Right-->
                                </tr>
                                <!--Part Number Panel-->
                                <tr>
                                    <td>
                                        <asp:UpdatePanel ID="upnlPartNumber" runat="server" ChildrenAsTriggers="false" UpdateMode="Conditional">
                                            <ContentTemplate>
                                                <asp:Panel ID="pnlPartNumber" runat="server" CssClass="ANewPartNo">
                                                    <table border="0" cellpadding="0" cellspacing="0" width="410" class="bor_table">
                                                        <tr>
                                                            <td class="head">Available New Part Number</td>
                                                        </tr>
                                                        <tr>
                                                            <td height="20">
                                                                <asp:HiddenField ID="hidNewItemID" runat="Server"></asp:HiddenField>
                                                                <asp:HiddenField ID="hidNewPartNumber" runat="Server"></asp:HiddenField>
                                                                <asp:HiddenField ID="hidOLDItemID" runat="Server"></asp:HiddenField>
                                                                <asp:HiddenField ID="hidOLDPartNumber" runat="Server"></asp:HiddenField>
                                                                <asp:HiddenField ID="hidStockFlag" runat="Server" Value="0"></asp:HiddenField>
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
                                                                        <td height="20"></td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td align="center">
                                                                            <table border="0" cellpadding="0" cellspacing="0" width="170">
                                                                                <tr>
                                                                                    <td>
                                                                                        <input id="btnOk" class="btn" onclick="fnPartnoSelect(1);" type="button" value="OK" runat="Server" style="width: 80px;" tabindex="32" /></td>
                                                                                    <td>
                                                                                        <input id="btnCancel" class="btn" onclick="fnPartnoSelect(0);" type="button" value="Cancel" runat="Server" style="width: 80px;" tabindex="33" /></td>
                                                                                </tr>
                                                                            </table>
                                                                        </td>
                                                                    </tr>
                                                                </table>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td height="20"></td>
                                                        </tr>
                                                    </table>
                                                </asp:Panel>
                                            </ContentTemplate>
                                        </asp:UpdatePanel>
                                    </td>
                                </tr>
                                <!--Part Number Panel-->
                            </table>
                        </td>
                    </tr>
                    <tr>
                        <td height="15"></td>
                    </tr>
                    <tr>
                        <td align="center">
                            <asp:UpdatePanel ID="UPlCtrl" runat="server">
                                <ContentTemplate>
                                    <usrctrl:AMDVC ID="AMDVC" runat="server" />
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>
                    </tr>
                    <tr>
                        <td height="10"></td>
                    </tr>
                    <!--End Bottom-->
                </table>
            </ContentTemplate>
        </asp:UpdatePanel>
        <usrctrl:Color ID="GridColor" runat="server"></usrctrl:Color>
        <br />
    </div>
</asp:Content>

