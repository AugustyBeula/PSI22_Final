<%@ Page Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false" CodeFile="TN_ProductionEntry.aspx.vb" Inherits="Service_TN_ProductionEntry" Title="Production Entry" %>

<%@ Register TagPrefix="usrctrl" TagName="AMDVC" Src="~/Usr_Ctrl/usrctrl_GENAMDVC_RightsVer2.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="GRID" Src="~/Usr_Ctrl/IdeaGrid_Manufacture.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="SearchList" Src="~/Usr_Ctrl/UsrCtrl_SearchListVer2.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="Color" Src="~/Usr_Ctrl/FocusColoring.ascx" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <br />
    <script type="text/javascript" language="javascript" src="../js/ideavalidation.js"></script>
    <script type="text/javascript" language="javascript" src="../js/calendar.js"></script>
    <script type="text/javascript" language="javascript" src="../js/calendar-en.js"></script>
    <script type="text/javascript" language="javascript" src="../js/calendar-setup.js"></script>
    <script type="text/javascript" language="javascript" src="../js/UsrCtrl.js"></script>
    <script type="text/javascript" language="javascript" src="../js/ProductionEntry.js?v=2.1"></script>
    <script type="text/javascript" language="javascript" src="../js/UOMConversion.js"></script>

    <div>
        <asp:ScriptManager ID="ScriptManager1" EnablePartialRendering="true" runat="server">
            <Services>
                <asp:ServiceReference Path="../webservice/ProductionEntryService.asmx" />
                <asp:ServiceReference Path="../WebService/SearchList.asmx"></asp:ServiceReference>
            </Services>
        </asp:ScriptManager>
        <asp:UpdatePanel ID="UpdatePanelSecond" runat="server" UpdateMode="Conditional" ChildrenAsTriggers="false">
            <ContentTemplate>
                <table border="0" cellpadding="0" cellspacing="0" width="853" align="center" class="bor_table">
                    <tr>
                        <td class="head">Production Entry</td>
                    </tr>

                    <tr>
                        <td height="20">
                            <asp:HiddenField ID="hidDate" runat="server" />
                            <asp:HiddenField ID="hidqtyoverride" runat="server" />
                            <asp:HiddenField ID="hidSessclr" runat="server" />
                            <asp:HiddenField ID="hidyear" runat="server" />
                            <asp:HiddenField ID="hidGridFill" runat="server" />
                            <asp:HiddenField ID="hidPEID" runat="server"></asp:HiddenField>
                            <asp:HiddenField ID="hidOperatorID" runat="server"></asp:HiddenField>
                            <asp:HiddenField ID="hidGridFormat" runat="server"></asp:HiddenField>
                             <asp:HiddenField ID="hidGID" runat="Server"></asp:HiddenField>
                        </td>
                    </tr>

                    <!--top-->
                    <tr>
                        <td>
                            <table border="0" cellpadding="0" cellspacing="0" width="853">
                                <tr>
                                    <!--Left-->
                                    <td width="426" valign="top">
                                        <table border="0" cellpadding="0" cellspacing="0" width="427">
                                            <tr>
                                                <td width="85"></td>
                                                <td colspan="3" width="342">
                                                    <asp:UpdatePanel ID="pnlLastVoucherNo" runat="server" UpdateMode="Conditional">
                                                        <ContentTemplate>
                                                            <table border="0" cellpadding="0" cellspacing="0" width="300">
                                                                <tr>
                                                                    <td width="108">
                                                                        <img src="../images/Last_VNO.gif" /></td>
                                                                    <td width="28">
                                                                        <img src="../images/arrow.gif" /></td>
                                                                    <td>
                                                                        <asp:Label ID="lblLastVoucherNo" runat="server" Text="" CssClass="lbl_invoice"></asp:Label></td>
                                                                </tr>
                                                            </table>
                                                        </ContentTemplate>
                                                    </asp:UpdatePanel>
                                                </td>
                                            </tr>

                                            <tr>
                                                <td height="5" colspan="4"></td>
                                            </tr>

                                            <tr>
                                                <td class="lbl" width="85">V.No</td>
                                                <td width="90">
                                                    <asp:TextBox ID="txtVNo" TabIndex="1" runat="server" Width="75" CssClass="txtbox" Enabled="false"></asp:TextBox></td>
                                                <td class="lbl" width="40">Date</td>
                                                <td width="212">
                                                    <asp:UpdatePanel ID="UpdatePaneldate" runat="server" UpdateMode="Conditional">
                                                        <ContentTemplate>
                                                            <table>
                                                                <tr>
                                                                    <td>
                                                                        <asp:TextBox ID="txtreqdt" TabIndex="2" runat="server" CssClass="txtbox_disable" Enabled="false" MaxLength="50" BorderWidth="1px"></asp:TextBox>&nbsp;
                                                                    </td>
                                                                    <td style="padding-bottom: 20px;">
                                                                        <div style="position: absolute" id="divdt" runat="server">
                                                                            <button id="btnreqdt" class="btn" tabindex="3" type="reset" causesvalidation="false">...</button></div>
                                                                </tr>
                                                            </table>
                                                        </ContentTemplate>
                                                    </asp:UpdatePanel>
                                                </td>
                                            </tr>

                                            <tr>
                                                <td height="5" colspan="4"></td>
                                            </tr>

                                            <tr>
                                                <td class="lbl" width="85">Department</td>
                                                <td colspan="3" width="342">
                                                    <asp:UpdatePanel ID="pnlDepartment" runat="server" UpdateMode="conditional">
                                                        <ContentTemplate>
                                                            <asp:DropDownList ID="cboDepartment" runat="server" Width="200" CssClass="txtbox" TabIndex="4">
                                                            </asp:DropDownList>
                                                        </ContentTemplate>
                                                    </asp:UpdatePanel>
                                                </td>
                                            </tr>

                                        </table>
                                    </td>
                                    <!--End Left-->
                                    <!--Right-->
                                    <td width="426" valign="top">
                                        <table>
                                            <tr>
                                                <td height="30"></td>
                                            </tr>

                                            <tr>
                                                <td class="lbl">
                                                    <asp:Label ID="lblShift" runat="server" Text="Shift"></asp:Label></td>
                                                <td colspan="3" width="342">
                                                    <asp:UpdatePanel ID="pnlShift" runat="server" UpdateMode="Conditional">
                                                        <ContentTemplate>
                                                            <panel id="shiftPanel" runat="server">
                                     <asp:DropDownList ID="cboShift" runat="server" Width="200" CssClass="txtbox" TabIndex="5">
                                      <asp:ListItem Value="0" Text="Select"></asp:ListItem>
                                     </asp:DropDownList>
                                  </panel>
                                                        </ContentTemplate>
                                                    </asp:UpdatePanel>
                                                </td>
                                            </tr>

                                            <tr>
                                                <td height="1" colspan="2"></td>
                                            </tr>

                                            <tr>
                                                <td class="lbl">
                                                    <asp:Label ID="lblMachine" runat="server" Text="Resource"></asp:Label></td>
                                                <td colspan="3" width="342">
                                                    <asp:UpdatePanel ID="pnlMachine" runat="server" UpdateMode="Conditional">
                                                        <ContentTemplate>
                                                            <panel id="MachinePanel" runat="server">
                                    <asp:DropDownList ID="cboResource" runat="server" Width="200" CssClass="txtbox" TabIndex="6">
                                    <asp:ListItem Value="0" Text="Select"></asp:ListItem>
                                    </asp:DropDownList>
                                 </panel>
                                                        </ContentTemplate>
                                                    </asp:UpdatePanel>
                                                </td>
                                            </tr>

                                            <tr>
                                                <td height="1" colspan="2"></td>
                                            </tr>

                                            <tr>
                                                <td class="lbl">
                                                    <asp:Label ID="lblOperator" runat="server" Text="Operator"></asp:Label></td>
                                                <td colspan="3" width="342">
                                                    <usrctrl:SearchList ID="usrctrlOperator" runat="server" WebServiceName="ProductionEntryService" WebFunctionName="fnOperators" ItemSelectedJsFn="fnSelectOperator()" TabIndex="7" ValidateJsFn="fnValidateOperators()" />
                                                </td>
                                            </tr>
                                        </table>
                                    </td>

                                    <!--End Right-->
                                </tr>
                            </table>
                        </td>
                    </tr>
                    <!--End top-->

                    <!--Middle-->
                    <tr>
                        <td>
                            <table border="0" cellpadding="0" cellspacing="0" width="853">
                                <tr>
                                    <td height="15"></td>
                                </tr>

                                <tr>
                                    <td align="center">
                                        <asp:UpdatePanel ID="pnlIdeaGrid" runat="server">
                                            <ContentTemplate>
                                                <usrctrl:GRID ID="THIRDLEVEL" runat="server"></usrctrl:GRID>
                                            </ContentTemplate>
                                        </asp:UpdatePanel>
                                    </td>
                                </tr>

                                <tr>
                                    <td height="20"></td>
                                </tr>

                                <tr>
                                    <td align="center" class="hiddencol">
                                        <asp:UpdatePanel ID="pnlSummaryGrid" runat="server" UpdateMode="conditional">
                                            <ContentTemplate>
                                                <asp:GridView ID="grdSummaryGrid" runat="server" AutoGenerateColumns="false">
                                                    <Columns>
                                                        <asp:BoundField DataField="JobID" HeaderText="" Visible="false" />
                                                        <asp:BoundField DataField="JobNo" HeaderText="Job No" />
                                                        <asp:BoundField DataField="JobDetID" HeaderText="" Visible="false" />
                                                        <asp:BoundField DataField="PartNumber" HeaderText="PartNumber" />
                                                        <asp:BoundField DataField="ItemId" HeaderText="" Visible="false" />
                                                        <asp:BoundField DataField="Item" HeaderText="Item" />
                                                        <asp:BoundField DataField="StageID" HeaderText="Job No" Visible="false" />
                                                        <asp:BoundField DataField="Stage" HeaderText="Stage" />
                                                        <asp:BoundField DataField="Qty" HeaderText="Qty" />
                                                        <asp:BoundField DataField="UOM" HeaderText="UOM" />
                                                    </Columns>
                                                </asp:GridView>
                                            </ContentTemplate>
                                        </asp:UpdatePanel>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                    <!--End Middle-->

                    <!--Bottom-->
                    <tr>
                        <td>
                            <table border="0" cellpadding="0" cellspacing="0" width="853">
                                <tr>
                                    <td>
                                        <table border="0" cellpadding="0" cellspacing="0" width="426">
                                        </table>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>

                    <tr>
                        <td height="20"></td>
                    </tr>

                    <tr>
                        <td align="center">
                            <asp:UpdatePanel ID="pnlRightsUsrCtrl" runat="server" UpdateMode="Conditional">
                                <ContentTemplate>
                                    <usrctrl:AMDVC ID="AMDVC" runat="server" />
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>
                    </tr>
                    <!--End Bottom-->

                </table>
            </ContentTemplate>
        </asp:UpdatePanel>
        <usrctrl:Color ID="GridColor" runat="server"></usrctrl:Color>
    </div>
    <br />
</asp:Content>

