<%@ Page Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false"
    CodeFile="TN_Stock_Inward_Stock.aspx.vb" Inherits="Stock_TN_Stock_Inward_Stock"
    Title="Stock Inward Stock Point" %>

<%@ Register TagPrefix="usrctrl" TagName="Color" Src="~/Usr_Ctrl/FocusColoring.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="GRID" Src="~/Usr_Ctrl/IdeaGrid_Stock.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="AMDVC" Src="~/Usr_Ctrl/usrctrl_GENAMDVC_RightsVer2.ascx" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <br />

    <script language='javascript' src="../js/ideavalidation.js"></script>

    <script language='javascript' src="../js/calendar.js"></script>

    <script language='javascript' src="../js/calendar-en.js"></script>

    <script language='javascript' src="../js/calendar-setup.js"></script>

    <script language='javascript' src="../js/Stockinward.js?v=1"></script>

    <script language='javascript' src="../js/UsrCtrl.js"></script>

    <div>
        <asp:ScriptManager ID="ScriptManager1" EnablePartialRendering="true" runat="server">
            <Services>
                <asp:ServiceReference Path="~/webservice/STInService.asmx" />
            </Services>
        </asp:ScriptManager>
        <asp:UpdatePanel ID="UpdatePanelSecond" runat="server" UpdateMode="Conditional">
            <ContentTemplate>
                <table class="bor_table" cellspacing="0" cellpadding="0" width="853" align="center"
                    border="0">
                    <tbody>
                        <tr>
                            <td class="head">Stock Inward Stock Point
                            </td>
                        </tr>
                        <tr>
                            <td height="20">
                                <asp:HiddenField ID="hidStockPoint" runat="server"></asp:HiddenField>
                                <asp:HiddenField ID="hidDate" runat="server"></asp:HiddenField>
                                <asp:HiddenField ID="hidGridFormat" runat="server"></asp:HiddenField>
                                <asp:HiddenField ID="HidGridChangeIndex" runat="server"></asp:HiddenField>
                                <asp:HiddenField ID="hidqtyoverridable" runat="server"></asp:HiddenField>
                                <input id="hidsisp" type="hidden" runat="server" />
                                <input id="hidsosp" type="hidden" runat="server" />
                                <input id="Hidstockoutspid" type="hidden" runat="server" />
                                <asp:HiddenField ID="hidinchargeid" runat="server"></asp:HiddenField>
                                <asp:HiddenField ID="hidGridFill" runat="server"></asp:HiddenField>
                                <asp:HiddenField ID="hidyear" runat="server"></asp:HiddenField>
                                        <asp:HiddenField ID="HidPartNumber" runat="Server"></asp:HiddenField>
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
                                                            <td></td>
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
                                                            <td height="5" colspan="4"></td>
                                                        </tr>
                                                        <tr>
                                                            <td class="lbl" width="140">V.No
                                                            </td>
                                                            <td width="75">
                                                                <asp:TextBox ID="txtVNO" TabIndex="1" runat="server" Width="75" CssClass="txtbox_no"
                                                                    Enabled="False"></asp:TextBox>
                                                            </td>
                                                            <td class="lbl" width="67">Date
                                                            </td>
                                                            <td align="left" width="200">
                                                                <asp:UpdatePanel ID="UpdatePaneldate" runat="server" UpdateMode="Conditional">
                                                                    <ContentTemplate>
                                                                        <table>
                                                                            <tr>
                                                                                <td>
                                                                                    <asp:TextBox ID="txtreqdt" TabIndex="2" runat="server" Enabled="false" MaxLength="50"
                                                                                        BorderWidth="1px" CssClass="txtbox_disable"></asp:TextBox>
                                                                                </td>
                                                                                <td style="padding-bottom: 20px;">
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
                                                            <td colspan="4" height="5"></td>
                                                        </tr>
                                                        <tr>
                                                            <td class="lbl" width="140">Stock Point
                                                            </td>
                                                            <td colspan="3">
                                                                <asp:DropDownList ID="cboStockPoint" TabIndex="5" runat="server" Width="245" CssClass="txtbox">
                                                                </asp:DropDownList>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td colspan="4" height="5"></td>
                                                        </tr>
                                                        <tr>
                                                            <td class="lbl" width="180">Stock Point From
                                                            </td>
                                                            <td colspan="3">
                                                                <asp:DropDownList ID="cboStockPointFrom" TabIndex="7" runat="server" Width="245"
                                                                    CssClass="txtbox">
                                                                </asp:DropDownList>
                                                            </td>
                                                        </tr>
                                                    </tbody>
                                                </table>
                                            </td>
                                            <!--End left-->
                                            <!--Right-->
                                            <td valign="top" width="426">
                                                <table cellspacing="0" cellpadding="0" width="426" border="0">
                                                    <tbody>
                                                        <tr>
                                                            <td colspan="4" height="35"></td>
                                                        </tr>
                                                        <tr>
                                                            <td class="lbl">Reference
                                                            </td>
                                                            <td colspan="3">
                                                                <asp:TextBox ID="txtReference" TabIndex="4" runat="server" Width="273" CssClass="txtbox"
                                                                    MaxLength="50"></asp:TextBox>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td colspan="3" height="5"></td>
                                                        </tr>
                                                        <tr>
                                                            <td class="lbl">Incharge
                                                            </td>
                                                            <td colspan="3">
                                                                <asp:DropDownList ID="cboIncharge" TabIndex="6" runat="server" Width="278" CssClass="txtbox">
                                                                </asp:DropDownList>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td colspan="3" height="5"></td>
                                                        </tr>
                                                        <tr>
                                                            <td class="lbl">Reference No
                                                            </td>
                                                            <td width="50">
                                                                <asp:TextBox ID="txtReferenceNo" TabIndex="8" runat="server" Width="50" CssClass="txtbox_no"></asp:TextBox>
                                                            </td>
                                                            <td class="lbl" width="90">From Incharge
                                                            </td>
                                                            <td>
                                                                <asp:TextBox ID="txtInchargeFrom" TabIndex="9" runat="server" Width="100" CssClass="txtbox"></asp:TextBox>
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
                        <!--Middle-->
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
                        <!--End middle-->
                        <!--Bottom-->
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
                                                            <td class="lbl" width="105">Remarks
                                                            </td>
                                                            <td>
                                                                <asp:TextBox ID="txtRemarks" TabIndex="28" runat="server" Width="240" CssClass="txtbox"
                                                                    MaxLength="1000" TextMode="MultiLine" Height="40"></asp:TextBox>
                                                            </td>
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
                           <tr align="center">
                            <td>
                                <asp:UpdatePanel ID="upnlSNOSummary" runat="server" Visible="true" UpdateMode="Conditional">
                                    <ContentTemplate>
                                        <asp:GridView ID="grdSNOSummary" AutoGenerateColumns="False" runat="server">
                                            <RowStyle CssClass="grd_content"></RowStyle>
                                            <HeaderStyle CssClass="grd_head"></HeaderStyle>
                                            <AlternatingRowStyle CssClass="grd_altcolrs"></AlternatingRowStyle>
                                            <Columns>
                                                <asp:BoundField DataField="PartNumber" HeaderText="Part Number">
                                                    <ItemStyle CssClass="pad_width"></ItemStyle>
                                                </asp:BoundField>
                                                <asp:BoundField DataField="VoucherSerialID" HeaderStyle-CssClass="hiddencol" HeaderText="VoucherSerialID">
                                                    <ItemStyle CssClass="hiddencol"></ItemStyle>
                                                </asp:BoundField>
                                                <asp:BoundField DataField="VoucherDetailID" HeaderStyle-CssClass="hiddencol" HeaderText="VoucherDetailID">
                                                    <ItemStyle CssClass="hiddencol"></ItemStyle>
                                                </asp:BoundField>
                                                <asp:BoundField DataField="VoucherID" HeaderStyle-CssClass="hiddencol" HeaderText="VoucherID">
                                                    <ItemStyle CssClass="hiddencol"></ItemStyle>
                                                </asp:BoundField>
                                                <asp:BoundField DataField="VoucherLineID" HeaderStyle-CssClass="hiddencol" HeaderText="VoucherLineID">
                                                    <ItemStyle CssClass="hiddencol"></ItemStyle>
                                                </asp:BoundField>
                                                <asp:BoundField DataField="ItemID" HeaderStyle-CssClass="hiddencol" HeaderText="ItemID">
                                                    <ItemStyle CssClass="hiddencol"></ItemStyle>
                                                </asp:BoundField>
                                                <asp:BoundField DataField="SerialNo" HeaderText="SerialNo">
                                                    <ItemStyle CssClass="pad_width"></ItemStyle>
                                                </asp:BoundField>
                                                <asp:BoundField DataField="Quantity" HeaderText="Quantity">
                                                    <ItemStyle CssClass="pad_width"></ItemStyle>
                                                </asp:BoundField>
                                                <asp:BoundField DataField="EHSerialID" HeaderStyle-CssClass="hiddencol" HeaderText="EHSerialID">
                                                    <ItemStyle CssClass="hiddencol"></ItemStyle>
                                                </asp:BoundField>
                                                <asp:BoundField DataField="HSerialID" HeaderStyle-CssClass="hiddencol" HeaderText="HSerialID">
                                                    <ItemStyle CssClass="hiddencol"></ItemStyle>
                                                </asp:BoundField>
                                                <asp:BoundField DataField="AllowDeletion" HeaderStyle-CssClass="hiddencol" HeaderText="AllowDeletion">
                                                    <ItemStyle CssClass="hiddencol"></ItemStyle>
                                                </asp:BoundField>
                                                <asp:BoundField DataField="ICURRENT_AMD" HeaderStyle-CssClass="hiddencol" HeaderText="ICURRENT_AMD">
                                                    <ItemStyle CssClass="hiddencol"></ItemStyle>
                                                </asp:BoundField>
                                            </Columns>
                                        </asp:GridView>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </td>
                        </tr>
                        <tr>
                            <td height="15"></td>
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
                            <td height="15"></td>
                        </tr>
                        <!--End bottom-->
                    </tbody>
                </table>
            </ContentTemplate>
        </asp:UpdatePanel>
        <usrctrl:Color ID="GridColor" runat="server"></usrctrl:Color>
        <br />
    </div>
</asp:Content>
