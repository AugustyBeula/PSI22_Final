<%@ Page Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false"
    CodeFile="TN_Stock_Inward_Branch.aspx.vb" Inherits="Stock_TN_Stock_Inward_Branch"
    Title="Stock Inward Branch" %>

<%@ Register TagPrefix="usrctrl" TagName="Color" Src="~/Usr_Ctrl/FocusColoring.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="GRID" Src="~/Usr_Ctrl/IdeaGrid_Stock.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="AMDVC" Src="~/Usr_Ctrl/usrctrl_GENAMDVC_RightsVer2.ascx" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <br />

    <script language='javascript' src="../js/ideavalidation.js" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar.js" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar-en.js" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar-setup.js" type="text/javascript"></script>

    <script language='javascript' src="../js/StockInBranch.js?v=1.5" type="text/javascript"></script>

    <script language='javascript' src="../js/UsrCtrl.js" type="text/javascript"></script>

    <div>
        <asp:ScriptManager ID="ScriptManager1" EnablePartialRendering="true" runat="server">
            <Services>
                <asp:ServiceReference Path="~/webservice/STInBranch.asmx" />
            </Services>
        </asp:ScriptManager>
        <asp:UpdatePanel ID="UpdatePanelSecond" runat="server" UpdateMode="Conditional">
            <ContentTemplate>
                <table class="bor_table" cellspacing="0" cellpadding="0" width="853" align="center"
                    border="0">
                    <tbody>
                        <tr>
                            <td class="head">
                                Stock Inward Branch
                            </td>
                        </tr>
                        <tr>
                            <td height="20">
                                <asp:HiddenField ID="hidDate" runat="server"></asp:HiddenField>
                                <asp:HiddenField ID="hidqtyoverridable" runat="server"></asp:HiddenField>
                                <asp:HiddenField ID="hidStockPoint" runat="server"></asp:HiddenField>
                                <asp:HiddenField ID="hidGridFormat" runat="server"></asp:HiddenField>
                                <input id="Hidstockoutbid" type="hidden" runat="server" />
                                <asp:HiddenField ID="HidGridChangeIndex" runat="server"></asp:HiddenField>
                                <input id="hidsib" type="hidden" runat="server" />
                                <input id="hidsob" type="hidden" runat="server" />
                                <asp:HiddenField ID="hidGridFill" runat="server"></asp:HiddenField>
                                <asp:HiddenField ID="hidyear" runat="server"></asp:HiddenField>
                              <asp:HiddenField ID="HidSTkClear" runat="server"></asp:HiddenField>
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
                                                            <td class="lbl" width="100">
                                                                V.No
                                                            </td>
                                                            <td width="100">
                                                                <asp:TextBox ID="txtVNO" TabIndex="1" runat="server" Width="75" CssClass="txtbox_no"
                                                                    Enabled="False"></asp:TextBox>
                                                            </td>
                                                            <td class="lbl" width="70">
                                                                Date
                                                            </td>
                                                            <td width="157">
                                                                <asp:UpdatePanel ID="UpdatePaneldate" runat="server" UpdateMode="Conditional">
                                                                    <ContentTemplate>
                                                                        <table>
                                                                            <tr>
                                                                                <td>
 <asp:TextBox ID="txtreqdt" TabIndex="2" runat="server" MaxLength="50" Enabled="false"
                                                                            BorderWidth="1px" CssClass="txtbox_disable"></asp:TextBox>&nbsp;
                                                                                </td>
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
                                                            <td class="lbl" width="100">
                                                                Stock Point
                                                            </td>
                                                            <td colspan="3" width="327">
                                                                <asp:UpdatePanel ID="pnlstockpoint" runat="server" UpdateMode="conditional">
                                                                    <ContentTemplate>
                                                                <asp:DropDownList ID="cboStockPoint" TabIndex="5" runat="server" Width="277" CssClass="txtbox">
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
                                                            <td class="lbl" width="100">
                                                                Branch From
                                                            </td>
                                                            <td width="327" colspan="3">
                                                                <asp:DropDownList ID="cboBranchFrom" TabIndex="7" runat="server" Width="277" CssClass="txtbox">
                                                                </asp:DropDownList>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td colspan="4" height="5">
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td colspan="4">
                                                                <table border="0" cellpadding="0" cellspacing="0" width="427">
                                                                    <tr>
                                                                        <td class="lbl" width="96">
                                                                            Reference No
                                                                        </td>
                                                                        <td width="90">
                                                                            <asp:TextBox ID="txtReferenceNo" TabIndex="9" runat="server" Width="75" CssClass="txtbox_no"></asp:TextBox>
                                                                        </td>
                                                                        <td class="lbl" width="50">
                                                                            Incharge
                                                                        </td>
                                                                        <td width="189">
                                                                            <asp:TextBox ID="txtInchargeFrom" TabIndex="10" runat="server" Width="127" CssClass="txtbox"></asp:TextBox>
                                                                        </td>
                                                                    </tr>
                                                                </table>
                                                            </td>
                                                        </tr>
                                                    </tbody>
                                                </table>
                                            </td>
                                            <!--End Left-->
                                            <!--right-->
                                            <td valign="top" width="426">
                                                <table cellspacing="0" cellpadding="0" width="426" border="0">
                                                    <tbody>
                                                         <tr>
                                                            <td valign="bottom" height="30">
                                                                <asp:Label ID="lblStatus" runat="server" CssClass="status_lbl"></asp:Label>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td colspan="4" height="35">
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td class="lbl" width="100">
                                                                Reference
                                                            </td>
                                                            <td width="326">
                                                                <asp:TextBox ID="txtReference" TabIndex="4" runat="server" Width="265" CssClass="txtbox"
                                                                    MaxLength="50"></asp:TextBox>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td colspan="4" height="5">
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td class="lbl" width="100">
                                                                Incharge
                                                            </td>
                                                            <td width="326">
                                                                <asp:DropDownList ID="cboIncharge" TabIndex="6" runat="server" Width="269" CssClass="txtbox">
                                                                </asp:DropDownList>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td colspan="4" height="5">
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td class="lbl" width="100">
                                                                Stock Point From
                                                            </td>
                                                            <td width="326">
                                                                <asp:DropDownList ID="cboStockPointFrom" TabIndex="8" runat="server" Width="269"
                                                                    CssClass="txtbox">
                                                                </asp:DropDownList>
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
                        <!--End top-->
                        <!--middle-->
                        <tr>
                            <td>
                                <table cellspacing="0" cellpadding="0" width="853" border="0">
                                    <tbody>
                                        <tr>
                                            <td height="20">
                                            </td>
                                        </tr>
                                        <tr>
                                            <td align="center">
                                                <usrctrl:GRID ID="THIRDLEVEL" runat="server"></usrctrl:GRID>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td height="20">
                                            </td>
                                        </tr>
                                    </tbody>
                                </table>
                            </td>
                        </tr>
                        <!--End middle-->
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
                                                            <td class="lbl" width="95">
                                                                Remarks
                                                            </td>
                                                            <td width="332">
                                                                <asp:TextBox ID="txtRemarks" TabIndex="31" runat="server" Width="274" CssClass="txtbox"
                                                                    MaxLength="1000" Height="40" TextMode="MultiLine"></asp:TextBox>
                                                            </td>
                                                        </tr>
                                                    </tbody>
                                                </table>
                                            </td>
                                            <!--end left-->
                                            <!--Right-->
                                            <td valign="top" width="426">
                                            </td>
                                            <!--end right-->
                                        </tr>
                                    </tbody>
                                </table>
                            </td>
                        </tr>
                        <tr>
                            <td align="center">
                                <asp:UpdatePanel ID="upnlSNOSummary" runat="server" Visible="true" UpdateMode="Conditional">
                                    <ContentTemplate>
                                        <asp:GridView ID="grdSNOSummary" AutoGenerateColumns="False" runat="server">
                                            <RowStyle CssClass="grd_content"></RowStyle>
                                            <HeaderStyle CssClass="grd_head"></HeaderStyle>
                                            <AlternatingRowStyle CssClass="grd_altcolrs"></AlternatingRowStyle>
                                            <Columns>
                                                <asp:BoundField DataField="VoucherSerialID" HeaderStyle-CssClass="hiddencol" HeaderText="AdhocStockInSerialID">
                                                    <ItemStyle CssClass="hiddencol"></ItemStyle>
                                                </asp:BoundField>
                                                <asp:BoundField DataField="VoucherDetailID" HeaderStyle-CssClass="hiddencol" HeaderText="AdhocStockOutDetailID">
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
                                                <asp:BoundField DataField="PartNumber" HeaderText="PartNumber">
                                                    <ItemStyle CssClass="pad_width"></ItemStyle>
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
                                                <asp:BoundField DataField="AllowDeletion" HeaderText="AllowDeletion">
                                                    <ItemStyle CssClass="pad_width"></ItemStyle>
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
                    </tbody>
                </table>
            </ContentTemplate>
        </asp:UpdatePanel>
        <usrctrl:Color ID="GridColor" runat="server"></usrctrl:Color>
        <br />
    </div>
</asp:Content>
