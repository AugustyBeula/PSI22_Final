<%@ Page Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false" CodeFile="TN_Machine_Delivery.aspx.vb" Inherits="Service_TN_Machine_Delivery" Title="Machine Delivery" %>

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
    <script language='javascript' src="../js/MachineDelivery.js?v=1.2"></script>
    <script language='javascript' src="../js/UsrCtrl.js"></script>
    <div>
        <asp:ScriptManager ID="ScriptManager1" EnablePartialRendering="true" runat="server">
            <Services>
                <asp:ServiceReference Path="~/webservice/MachineDeliveryService.asmx" />
                <asp:ServiceReference Path="../WebService/SearchList.asmx"></asp:ServiceReference>
            </Services>
        </asp:ScriptManager>
        <asp:UpdatePanel ID="UpdatePanelSecond" runat="server" UpdateMode="Conditional" ChildrenAsTriggers="false">
            <ContentTemplate>
                <table class="bor_table" cellspacing="0" cellpadding="0" width="853" align="center" border="0">
                    <tbody>
                        <tr>
                            <td class="head">Machine Delivery</td>
                        </tr>
                        <tr>
                            <td height="20">
                                <asp:HiddenField ID="hidyear" runat="server"></asp:HiddenField>
                                <asp:HiddenField ID="hidGridFill" runat="server"></asp:HiddenField>
                                <input id="hidCustomerid" type="hidden" runat="server" />

                                <asp:HiddenField ID="hidGridFormat" runat="server"></asp:HiddenField>
                                <input id="hidmdid" type="hidden" runat="server" />
                                <asp:HiddenField ID="Hid_Deltype" runat="server"></asp:HiddenField>
                                <asp:HiddenField ID="Hid_Deltypechange" runat="server"></asp:HiddenField>
                                <asp:HiddenField ID="hidDate" runat="server"></asp:HiddenField>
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
                                            <td valign="top" width="426">
                                                <table cellspacing="0" cellpadding="0" width="427" border="0">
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
                                                            <td class="lbl" width="100">Outpass No</td>
                                                            <td width="75">
                                                                <asp:TextBox ID="txtOupassNo" TabIndex="1" runat="server" Enabled="False" CssClass="txtbox_no"></asp:TextBox></td>
                                                            <td class="lbl" width="82">Date</td>
                                                            <td width="170">
                                                                <asp:UpdatePanel ID="UpdatePaneldate" runat="server" UpdateMode="Conditional">
                                                                    <ContentTemplate>
                                                                        <table>
                                                                            <tr>
                                                                                <td>


                                                                                    <asp:TextBox ID="txtreqdt" TabIndex="2" runat="server" MaxLength="50" CssClass="txtbox_disable" Enabled="false" BorderWidth="1px" __designer:wfdid="w1"></asp:TextBox></td>
                                                                                <td style="padding-bottom: 20px;">
                                                                                    <div style="position: absolute" id="divdt" runat="server">
                                                                                        <button id="btnreqdt" class="btn" tabindex="3" type="reset" causesvalidation="false">...</button></div>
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
                                                                <table cellspacing="0" cellpadding="0" width="350" border="0">
                                                                    <tbody>
                                                                        <tr>
                                                                            <td width="283">
                                                                                <usrctrl:SearchList ID="usrctrlCustomer" UsrCtrlListWidth="450" TabIndex="5" runat="server" UsrCtrlEnabled="true" WebFunctionName="fnCustomers" WebServiceName="SearchList" ItemSelectedJsFn="fncustomerselected();" DelayTime="250" ListHeight="170" UsrCtrlWidth="275" MaxLength="50"></usrctrl:SearchList>
                                                                            </td>
                                                                            <td>
                                                                                <input id="btnSearch" class="btn" onclick="fnCustomerSearch(1);" type="button" value="..." runat="server" /></td>
                                                                            <!--  <TD><INPUT id="btnnew" class="btn" onclick="fnCustomerSearch(2);" type=button value="New" runat="server" /></TD> -->
                                                                        </tr>
                                                                    </tbody>
                                                                </table>
                                                            </td>
                                                        </tr>
                                                    </tbody>
                                                </table>
                                            </td>
                                            <!--end Left-->
                                            <!--Right-->
                                            <td valign="top" width="426">
                                                <table cellspacing="0" cellpadding="0" width="426" border="0">
                                                    <tbody>
                                                        <tr>
                                                            <td colspan="2" height="35"></td>
                                                        </tr>
                                                        <tr>
                                                            <td class="lbl" width="130">Reference</td>
                                                            <td>
                                                                <asp:TextBox ID="txtReference" TabIndex="4" runat="server" CssClass="txtbox" MaxLength="50" Width="275"></asp:TextBox></td>
                                                        </tr>
                                                        <tr>
                                                            <td colspan="2" height="5"></td>
                                                        </tr>
                                                        <tr>
                                                            <td class="lbl">Delv Type</td>
                                                            <td>
                                                                <asp:DropDownList ID="cboDelvType" TabIndex="6" runat="server" CssClass="txtbox">
                                                                    <asp:ListItem Value="1">Completed</asp:ListItem>
                                                                    <asp:ListItem Value="2">Return</asp:ListItem>
                                                                </asp:DropDownList></td>
                                                        </tr>
                                                    </tbody>
                                                </table>
                                            </td>
                                            <!--end Right-->
                                        </tr>
                                    </tbody>
                                </table>
                            </td>
                        </tr>
                        <!--end top-->
                        <!--middle-->
                        <tr>
                            <td>
                                <table cellspacing="0" cellpadding="0" width="853" border="0">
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
                                                            <td class="lbl" width="71">Vehicle No</td>
                                                            <td>
                                                                <asp:TextBox ID="txtVehicleNo" TabIndex="27" runat="server" CssClass="txtbox" MaxLength="100"></asp:TextBox></td>
                                                        </tr>
                                                        <tr>
                                                            <td colspan="2" height="5"></td>
                                                        </tr>
                                                        <tr>
                                                            <td class="lbl">Remarks</td>
                                                            <td>
                                                                <asp:TextBox ID="txtRemarks" TabIndex="28" runat="server" CssClass="txtbox" Width="275" Height="40" TextMode="MultiLine"></asp:TextBox></td>
                                                        </tr>
                                                    </tbody>
                                                </table>
                                            </td>
                                            <!--End left-->
                                            <!--Right-->
                                            <td valign="top" width="426"></td>
                                            <!--End Right-->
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
                            <td height="15"></td>
                        </tr>
                    </tbody>
                </table>
            </ContentTemplate>
        </asp:UpdatePanel>
        <usrctrl:Color ID="GridColor" runat="server"></usrctrl:Color>
    </div>
    <br />
</asp:Content>

