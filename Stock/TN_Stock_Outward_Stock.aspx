<%@ Page Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false" EnableEventValidation="false"
    CodeFile="TN_Stock_Outward_Stock.aspx.vb" Inherits="Stock_TN_Stock_Outward_Stock"
    Title="Stock Outward Stockpoint" %>

<%@ Register TagPrefix="usrctrl" TagName="Color" Src="~/Usr_Ctrl/FocusColoring.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="GRID" Src="~/Usr_Ctrl/IdeaGrid_Stock.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="AMDVC" Src="~/Usr_Ctrl/usrctrl_GENAMDVC_RightsVer2.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="SearchList" Src="~/Usr_Ctrl/UsrCtrl_SearchListVer2.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="SeraialNOGRID" Src="~/Usr_Ctrl/IdeaSerialNo.ascx" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script language='javascript' src="../js/calendar.js" type="text/javascript"></script>
    <script language='javascript' src="../js/calendar-en.js" type="text/javascript"></script>
    <script language='javascript' src="../js/calendar-setup.js" type="text/javascript"></script>
    <br />
    <div>
        <asp:ScriptManager ID="ScriptManager1" EnablePartialRendering="true" runat="server">
            <Services>
                <asp:ServiceReference Path="../WebService/StockSOSPService.asmx"></asp:ServiceReference>
                <asp:ServiceReference Path="../WebService/SearchList.asmx"></asp:ServiceReference>
            </Services>
            <Scripts>
                <asp:ScriptReference Path="../js/UsrCtrl.js"></asp:ScriptReference>
                <asp:ScriptReference Path="../js/StockSOSP.js?v=1.7"></asp:ScriptReference>
            </Scripts>
        </asp:ScriptManager>
        <asp:UpdatePanel ID="UpdatePanelSecond" runat="server" UpdateMode="Conditional" ChildrenAsTriggers="false">
            <ContentTemplate>
                <table class="bor_table" cellspacing="0" cellpadding="0" width="853" align="center"
                    border="0">
                    <tbody>
                        <tr>
                            <td class="head">Stock Outward Stock Point
                            </td>
                        </tr>
                        <tr>
                            <td height="20">
                                <input id="hidid" type="hidden" runat="server" />
                                <input id="hiddate" type="hidden" runat="server" />
                                <input id="hidyear" type="hidden" runat="server" />
                                <asp:HiddenField ID="hidqtyoverridable" runat="server"></asp:HiddenField>
                                <asp:HiddenField ID="hidGridFormat" runat="server"></asp:HiddenField>
                                <asp:HiddenField ID="hidGridFill" runat="server"></asp:HiddenField>
                                <asp:HiddenField ID="hidSessclr" runat="server"></asp:HiddenField>
                                <asp:HiddenField ID="hidShowAllItems" runat="server"></asp:HiddenField>
                                <asp:HiddenField ID="HidSerialNo" runat="Server"></asp:HiddenField>
                                        <asp:HiddenField ID="HidAllowedSoSPQty" runat="Server"></asp:HiddenField>
                                        <asp:HiddenField ID="HidPartNumber" runat="Server"></asp:HiddenField>
                                 <asp:HiddenField ID="hidGID" runat="Server"></asp:HiddenField>


                                <%--<asp:HiddenField id="HidSerialFlag" runat="Server"></asp:HiddenField>
<asp:HiddenField id="HidSerialType" runat="Server"></asp:HiddenField>--%>
                                <asp:HiddenField ID="HidSNoSessionClear" runat="server"></asp:HiddenField>
                                <asp:HiddenField ID="HidSNoSessionAdd" runat="Server"></asp:HiddenField>
                                <asp:HiddenField ID="hidSerialSessClear" runat="server"></asp:HiddenField>
                                <asp:HiddenField ID="hidSNoAddClear" runat="server"></asp:HiddenField>
                                <asp:HiddenField ID="HidSISPQty" runat="server"></asp:HiddenField>
                                <asp:HiddenField ID="hidDateStatus" runat="Server" Value=""></asp:HiddenField>
                                <asp:HiddenField ID="hidIsSuperVisor" runat="Server" Value=""></asp:HiddenField>
                                <asp:HiddenField ID="HidSOSPPack" runat="Server" Value=""></asp:HiddenField>
                                        <asp:HiddenField ID="hidBAChange" runat="server"></asp:HiddenField>


                             <%--   <asp:HiddenField ID="hidAuditLockdate" runat="server" />--%>
                                <asp:UpdatePanel ID="uplHidden" runat="server" UpdateMode="Conditional">
                                    <ContentTemplate>
                                        <asp:HiddenField ID="HidSerialFlag" runat="Server"></asp:HiddenField>
                                        <asp:HiddenField ID="HidSerialType" runat="Server"></asp:HiddenField>
                                        <asp:HiddenField ID="hid_RowEdit" runat="Server"></asp:HiddenField>
                                        <asp:HiddenField ID="hidStkfocus" runat="server" />
                                        <asp:HiddenField ID="hidfcs" runat="server" />
                                        <asp:HiddenField ID="hid_RowStatus" runat="Server"></asp:HiddenField>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </td>
                        </tr>
                        <!--top-->
                        <tr>
                            <td>
                                <table cellspacing="0" cellpadding="0" width="853" border="0">
                                    <tbody>
                                        <tr>
                                            <td style="padding-left: 130px" colspan="2">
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
                                            <!--left-->
                                            <td valign="top" width="427">
                                                <table cellspacing="0" cellpadding="0" width="427" border="0">
                                                    <tbody>
                                                        <tr>
                                                            <td colspan="4" height="5"></td>
                                                        </tr>
                                                        <tr>
                                                            <td class="lbl">V.No
                                                            </td>
                                                            <td width="75">
                                                                <asp:TextBox ID="txtVNO" TabIndex="1" runat="server" Width="75" CssClass="txtbox_no"
                                                                    Enabled="false"></asp:TextBox>
                                                            </td>
                                                            <td class="lbl" width="50">Date
                                                            </td>
                                                            <td>
                                                                <asp:UpdatePanel ID="UpdatePaneldate" runat="server" UpdateMode="Conditional">
                                                                    <ContentTemplate>
                                                                        <table>
                                                                            <tr>
                                                                                <td>
                                                                                    <asp:TextBox ID="txtDate" TabIndex="2" runat="server" Enabled="false" CssClass="txtbox_disable"
                                                                                        MaxLength="50" BorderWidth="1px"></asp:TextBox>
                                                                                </td>
                                                                                <td style="padding-bottom: 20px;">
                                                                                    <div style="position: absolute" id="divdt" runat="server">
                                                                                        <button id="btnDate" class="btn" tabindex="3" type="reset" causesvalidation="false">
                                                                                            ...</button>
                                                                                    </div>
                                                                                </td>
                                                                            </tr>
                                                                        </table>


                                                                        </div>
                                                                    </ContentTemplate>
                                                                </asp:UpdatePanel>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td colspan="4" height="5"></td>
                                                        </tr>
                                                        <tr>
                                                            <td class="lbl">Stock Point
                                                            </td>
                                                            <td colspan="3">
                                                                <asp:UpdatePanel ID="pnlstockpoint" runat="server" UpdateMode="conditional">
                                                                    <ContentTemplate>
                                                                        <asp:DropDownList ID="cboStockPoint" onchange="fnStockPointChange();" TabIndex="5" runat="server" Width="238" CssClass="txtbox">
                                                                        </asp:DropDownList>
                                                                    </ContentTemplate>
                                                                </asp:UpdatePanel>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td colspan="4" height="5"></td>
                                                        </tr>
                                                        <tr>
                                                            <td class="lbl">Stock Point To
                                                            </td>
                                                            <td colspan="3">
                                                                <asp:UpdatePanel ID="pnlstockpointTO" runat="server" UpdateMode="conditional">
                                                                    <ContentTemplate>
                                                                        <asp:DropDownList ID="cboStockPointT0" TabIndex="7" runat="server" Width="238" CssClass="txtbox">
                                                                        </asp:DropDownList>
                                                                    </ContentTemplate>
                                                                </asp:UpdatePanel>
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
                                                            <td class="lbl">Reference
                                                            </td>
                                                            <td>
                                                                <asp:UpdatePanel ID="pnlReference" runat="server" UpdateMode="conditional">
                                                                    <ContentTemplate>
                                                                        <asp:TextBox ID="txtReference" TabIndex="4" runat="server" Width="238" CssClass="txtbox"
                                                                            MaxLength="50"></asp:TextBox>
                                                                    </ContentTemplate>
                                                                </asp:UpdatePanel>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td colspan="2" height="5"></td>
                                                        </tr>
                                                        <tr>
                                                            <td class="lbl">Incharge
                                                            </td>
                                                            <td>
                                                                <asp:UpdatePanel ID="pnlIncharge" runat="server" UpdateMode="conditional">
                                                                    <ContentTemplate>
                                                                        <asp:DropDownList ID="cboIncharge" TabIndex="6" runat="server" CssClass="txtbox">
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
                        <!--Part Number Panel-->
                        <tr>
                            <td>
                                <asp:UpdatePanel ID="upnlPartNumber" runat="server" ChildrenAsTriggers="false" UpdateMode="Conditional">
                                    <ContentTemplate>
                                        <asp:Panel ID="pnlPartNumber" runat="server" CssClass="ANewPartNo">
                                            <table border="0" cellpadding="0" cellspacing="0" width="410" class="bor_table">
                                                <tr>
                                                    <td class="head">Available New Part Number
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
                                                                <td height="20"></td>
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
                                                    <td height="20"></td>
                                                </tr>
                                            </table>
                                        </asp:Panel>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </td>
                        </tr>
                        <!--Part Number Panel-->
                        <tr>
                            <td>
                                <table cellspacing="0" cellpadding="0" width="800" border="0">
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
                                                            <td class="lbl" width="126">Remarks
                                                            </td>
                                                            <td>
                                                                <asp:TextBox ID="txtRemarks" TabIndex="25" runat="server" Width="238" CssClass="txtbox"
                                                                    TextMode="MultiLine" Height="40" MaxLength="1000"></asp:TextBox>
                                                            </td>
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
                            <td style="height: 15px">
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:UpdatePanel ID="upnlSerialNo" runat="server" UpdateMode="Conditional">
                                    <ContentTemplate>
                                        <asp:HiddenField ID="HidAllowedSNQty" runat="Server"></asp:HiddenField>
                                        <asp:HiddenField ID="hidStkOutSPPack" runat="Server"></asp:HiddenField>
                                        <asp:HiddenField ID="HidItemID" runat="Server"></asp:HiddenField>
                                        <asp:HiddenField ID="HidStkInSPDetailID" runat="Server"></asp:HiddenField>
                                        <asp:HiddenField ID="HidSNoType" runat="Server"></asp:HiddenField>
                                        <%--<asp:HiddenField ID="hid_RowEdit" runat="Server"></asp:HiddenField>
--%><asp:Panel ID="pnlSerialNo" runat="server" CssClass="serialno">
    <table class="bor_table" cellspacing="0" cellpadding="0" width="250" border="0" align="right">
        <tbody>
            <tr>
                <td class="head">
                    Serial No
                </td>
            </tr>
            <tr align="center">
                <td height="20">
                    <asp:Panel ID="pnlShowAllItems" Style="display: none" runat="server">
                        <table cellspacing="0" cellpadding="0" width="150" border="0">
                            <tr align="center">
                                <asp:CheckBox ID="chkShowAllBatch" Text="Show All Batch Items" runat="server" CssClass="lbl_red">
                                </asp:CheckBox>
                            </tr>
                        </table>
                    </asp:Panel>
                </td>
            </tr>
            <tr>
                <td>
                    <asp:GridView ID="grdSerialNo" runat="server" AutoGenerateColumns="False">
                        <RowStyle CssClass="grd_content"></RowStyle>
                        <Columns>
                            <asp:BoundField DataField="VoucherSerialID" HeaderText="StkOutSPDetailID" HeaderStyle-CssClass="hiddencol"
                                ItemStyle-CssClass="hiddencol"></asp:BoundField>
                            <asp:BoundField DataField="VoucherID" HeaderText="VoucherID" HeaderStyle-CssClass="hiddencol"
                                ItemStyle-CssClass="hiddencol"></asp:BoundField>
                            <asp:BoundField DataField="VoucherLineID" HeaderText="VoucherLineID" HeaderStyle-CssClass="hiddencol"
                                ItemStyle-CssClass="hiddencol"></asp:BoundField>
                            <asp:BoundField DataField="ItemID" HeaderText="ItemID" HeaderStyle-CssClass="hiddencol"
                                ItemStyle-CssClass="hiddencol"></asp:BoundField>
                            <asp:TemplateField HeaderText="SerialListNo">
                                <ItemTemplate>
                                    <usrctrl:SearchList ID="UsrCtrlSerialNo" ValidateJsFn="fnSeSNoItemValidation();"
                                        runat="server" WebFunctionName="GetSerialNoDatawithRights" WebServiceName="StockSOSPService"
                                        ItemSelectedJsFn="fnSerialNoselected();" TextOnChangeJSFn="fnSerialNochange();"
                                        DelayTime="250" ListHeight="170" MaxLength="50" UsrCtrlWidth="210"></usrctrl:SearchList>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="SerialNo" HeaderStyle-CssClass="hiddencol" ItemStyle-CssClass="hiddencol">
                                <ItemTemplate>
                                    <asp:TextBox ID="txtSerialNo" runat="server" CssClass="txtbox" Width="75" Enabled="false"
                                        MaxLength="50"></asp:TextBox>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Quantity">
                                <ItemTemplate>
                                    <asp:TextBox ID="txtQuantity" runat="server" CssClass="txtbox" Width="75" onkeypress="return PrecessKeyDecimal(this,event)"
                                        MaxLength="9"></asp:TextBox>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="EHSerialID" HeaderStyle-CssClass="hiddencol" ItemStyle-CssClass="hiddencol">
                                <ItemTemplate>
                                    <asp:TextBox ID="txtEHSerialID" runat="server" CssClass="txtbox" Width="75" Enabled="false"
                                        MaxLength="9"></asp:TextBox>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField DataField="HSerialID" HeaderText="HSerialID" HeaderStyle-CssClass="hiddencol"
                                ItemStyle-CssClass="hiddencol"></asp:BoundField>
                            <asp:BoundField DataField="AllowDeletion" HeaderText="AllowDeletion" HeaderStyle-CssClass="hiddencol"
                                ItemStyle-CssClass="hiddencol"></asp:BoundField>
                            <asp:BoundField DataField="ICURRENT_AMD" HeaderText="ICURRENT_AMD" HeaderStyle-CssClass="hiddencol"
                                ItemStyle-CssClass="hiddencol"></asp:BoundField>
                            <asp:BoundField DataField="PartNumber" HeaderText="Part Number" HeaderStyle-CssClass="hiddencol"
                                                                        ItemStyle-CssClass="hiddencol"></asp:BoundField>
                            <asp:TemplateField HeaderText="HidQuantity" HeaderStyle-CssClass="hiddencol" ItemStyle-CssClass="hiddencol">
                                <ItemTemplate>
                                    <asp:TextBox ID="HidQuantity" runat="server" CssClass="txtbox" Width="75" MaxLength="50"></asp:TextBox>
                                </ItemTemplate>
                            </asp:TemplateField>
                             
                            <asp:TemplateField HeaderText="New">
                                <ItemTemplate>
                                    <asp:Button ID="btnNew" CssClass="btn" CommandName="ADD" OnClientClick="return fnBatch();"
                                        runat="server" Text="New" />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:CommandField ShowDeleteButton="True" HeaderText="Delete"></asp:CommandField>
                        </Columns>
                        <HeaderStyle CssClass="grd_head"></HeaderStyle>
                        <AlternatingRowStyle CssClass="grd_altcolrs"></AlternatingRowStyle>
                    </asp:GridView>
                </td>
            </tr>
            <tr>
                <td height="15">
                </td>
            </tr>
            <tr>
                <td>
                    <table cellspacing="0" cellpadding="0" width="95" align="center" border="0">
                        <tbody>
                            <tr>
                                <td>
                                    <asp:Button ID="btnSave" runat="server" Text="Add" align="right" CssClass="btn" Width="50"
                                        OnClientClick="fnSnoAdd();"></asp:Button>
                                </td>
                                <td>
                                    <asp:Button ID="btnClear" runat="server" Text="Clear" align="right" CssClass="btn"
                                        Width="50" OnClientClick="fnSnoAddClear();"></asp:Button>
                                    <%--<input id="btnClear" runat="server" class="btn" width="50" onclick="fnSnoAddClear();" type="button" value="Clear" /></td>--%>
                            </tr>
                        </tbody>
                    </table>
                </td>
            </tr>
            <tr>
                <td align="center">
                    <asp:Label ID="lblQtyErrMsg" class="error_msg" runat="server"></asp:Label>
                </td>
            </tr>
            <%--<tr><td height="10"></td></tr>--%>
        </tbody>
    </table>
                                        </asp:Panel>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </td>
                        </tr>
                        <tr align="center">
                            <td>
                                <asp:UpdatePanel ID="upnlSNOSummary" runat="server" UpdateMode="Conditional">
                                    <ContentTemplate>
                                        <asp:GridView ID="grdSNOSummary" runat="server" AutoGenerateColumns="False">
                                            <RowStyle CssClass="grd_content"></RowStyle>
                                            <Columns>
                                                  <asp:BoundField DataField="PartNumber" HeaderText="Part Number">
                                                    <ItemStyle CssClass="pad_width"></ItemStyle>
                                                </asp:BoundField>
                                                <asp:BoundField DataField="VoucherSerialID" HeaderStyle-CssClass="hiddencol"  HeaderText="StkOutSPSerialID">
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
                                                <asp:BoundField DataField="HidQuantity" HeaderStyle-CssClass="hiddencol" HeaderText="HidQuantity">
                                                    <ItemStyle CssClass="hiddencol"></ItemStyle>
                                                </asp:BoundField>
                                            </Columns>
                                            <HeaderStyle CssClass="grd_head"></HeaderStyle>
                                            <AlternatingRowStyle CssClass="grd_altcolrs"></AlternatingRowStyle>
                                        </asp:GridView>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </td>
                        </tr>
                        <tr>
                            <td style="height: 15px"></td>
                        </tr>
                        <tr>
                            <td align="center">
                                <asp:Panel ID="pnlAMDVC" runat="server">
                                    <asp:UpdatePanel ID="UpdatePanelCtrl" runat="server" UpdateMode="Conditional">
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
                        <!--end bottom-->
                    </tbody>
                </table>
            </ContentTemplate>
        </asp:UpdatePanel>
        <usrctrl:Color ID="GridColor" runat="server"></usrctrl:Color>
        <br />
        <usrctrl:SeraialNOGRID ID="IDSerialNoGrid" runat="server" />
    </div>
</asp:Content>
