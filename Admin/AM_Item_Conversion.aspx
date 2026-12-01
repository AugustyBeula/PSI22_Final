<%@ Page Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false"
    CodeFile="AM_Item_Conversion.aspx.vb" Inherits="Admin_AM_Item_Conversion" Title="Item Conversion" %>

<%@ Register TagPrefix="usrctrl" TagName="GRID" Src="~/Usr_Ctrl/IdeaGrid_Purchase.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="AMDVC" Src="~/Usr_Ctrl/usrctrl_GENAMDVC_RightsVer2.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="SearchList" Src="~/Usr_Ctrl/UsrCtrl_SearchListVer2.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="Color" Src="~/Usr_Ctrl/FocusColoring.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="SeraialNOGRID" Src="~/Usr_Ctrl/IdeaSerialNo.ascx" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <br />

    <script language='javascript' src="../js/ideavalidation.js"></script>

    <script language='javascript' src="../js/calendar.js"></script>

    <script language='javascript' src="../js/calendar-en.js"></script>

    <script language='javascript' src="../js/calendar-setup.js"></script>

    <script language='javascript' src="../js/Item_Conversion.js?v=1.6"></script>

    <script language='javascript' src="../js/UsrCtrl.js"></script>

    <script language='javascript' src="../js/Grid_Item_Conversion.js?v=1.6"></script>

    <div>
        <asp:ScriptManager ID="ScriptManager1" EnablePartialRendering="true" runat="server">
            <Services>
                <asp:ServiceReference Path="~/webservice/SearchList.asmx" />
                <asp:ServiceReference Path="~/WebService/Item_ConversionService.asmx" />
            </Services>
        </asp:ScriptManager>
        <asp:UpdatePanel ID="UpdatePanelSecond" runat="server" UpdateMode="Conditional" ChildrenAsTriggers="false">
            <ContentTemplate>
                <table border="0" cellpadding="0" cellspacing="0" width="900" class="bor_table" align="center">
                    <tr>
                        <td class="head">Item Conversion
                        </td>
                    </tr>
                    <tr>
                        <td height="20">
                            <asp:HiddenField ID="hid_GridFormat" runat="server" />
                            <asp:HiddenField ID="hidid" runat="server" />
                            <asp:HiddenField ID="hid_Date" runat="server" />
                            <asp:HiddenField ID="hidreateoverride" runat="server"></asp:HiddenField>
                            <asp:HiddenField ID="hidyear" runat="server"></asp:HiddenField>
                            <asp:HiddenField ID="hidbranchid" runat="server"></asp:HiddenField>
                            <asp:HiddenField ID="Hid_stockpointClrsess" runat="server"></asp:HiddenField>
                            <asp:HiddenField ID="hid_formReset" runat="server"></asp:HiddenField>
                            <asp:HiddenField ID="hidSerialSessClear" runat="server"></asp:HiddenField>
                            <asp:HiddenField ID="HidSerialFlag" runat="Server"></asp:HiddenField>
                            <asp:HiddenField ID="HidPOPack" runat="Server"></asp:HiddenField>
                            <asp:HiddenField ID="HidPOQty" runat="Server"></asp:HiddenField>
                            <asp:HiddenField ID="HidItemID" runat="Server"></asp:HiddenField>
                            <asp:HiddenField ID="Hiddd_ACTypeID" runat="Server"></asp:HiddenField>
                            <asp:HiddenField ID="HidSNoSessionAdd" runat="Server"></asp:HiddenField>
                            <asp:HiddenField ID="HidSerialNo" runat="Server"></asp:HiddenField>
                            <asp:HiddenField ID="Hid_SNoType" runat="Server"></asp:HiddenField>
                            <asp:HiddenField ID="hidShowAllItems" runat="server"></asp:HiddenField>
                            <asp:HiddenField ID="HidSNoSessionClear" runat="server"></asp:HiddenField>
                               <asp:HiddenField ID="hidGID" runat="Server"></asp:HiddenField>

                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:UpdatePanel ID="pnlHidden" runat="server" UpdateMode="Conditional">
                                <ContentTemplate>
                                    <asp:HiddenField ID="HidSerialType" runat="Server"></asp:HiddenField>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <table border="0" cellpadding="0" cellspacing="0" width="900">
                                <!--Top-->
                                <tr>
                                    <td>
                                        <table border="0" cellpadding="0" cellspacing="0" width="900">
                                            <tr>
                                                <!--lefr-->
                                                <td width="400">
                                                    <table border="0" cellpadding="0" cellspacing="0" width="400">
                                                        <tr>
                                                            <td class="lbl" width="80">V.No
                                                            </td>
                                                            <td width="90">
                                                                <asp:TextBox ID="textVNo" runat="server" CssClass="txtbox" ReadOnly="true" Width="75"
                                                                    TabIndex="1" Enabled="false"></asp:TextBox>
                                                            </td>
                                                            <td class="lbl" width="50">Date
                                                            </td>
                                                            <td width="180">
                                                                <table>
                                                                    <tr>
                                                                        <td>
                                                                            <asp:TextBox ID="txtDate" TabIndex="2" runat="server" ReadOnly="True" CssClass="txtbox_date"
                                                                                MaxLength="50" BorderWidth="1px" Enabled="false"></asp:TextBox>&nbsp;
                                                                        </td>
                                                                        <td style="padding-bottom: 20px;">
                                                                            <div style="position: absolute" id="divdt" runat="server">
                                                                                <button id="btndt" class="btn" tabindex="3" type="reset" causesvalidation="false">
                                                                                    ...</button>
                                                                            </div>
                                                                        </td>
                                                                    </tr>
                                                                </table>


                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td height="5" colspan="4"></td>
                                                        </tr>
                                                        <tr>
                                                            <td class="lbl" width="80">Stock Point
                                                            </td>
                                                            <td width="320" colspan="3">
                                                                <asp:UpdatePanel ID="pnlstockpoint" runat="server" UpdateMode="conditional">
                                                                    <ContentTemplate>
                                                                        <asp:DropDownList ID="cboStockPoint" onchange="fnStockPointchange()" TabIndex="5"
                                                                            runat="server" Width="249" CssClass="txtbox" Height="20">
                                                                        </asp:DropDownList>
                                                                    </ContentTemplate>
                                                                </asp:UpdatePanel>
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </td>
                                                <!--End Left-->
                                                <!--Right-->
                                                <td width="500" valign="top">
                                                    <table border="0" cellpadding="0" cellspacing="0" width="500">
                                                        <tr>
                                                            <td class="lbl" width="150">Purpose
                                                            </td>
                                                            <td width="350">
                                                                <asp:TextBox ID="txtPurpose" runat="server" CssClass="txtbox" Width="250" TabIndex="4"></asp:TextBox>
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </td>
                                                <!--End Right-->
                                            </tr>
                                        </table>
                                    </td>
                                </tr>
                                <!--End Top-->
                                <tr>
                                    <td height="20"></td>
                                </tr>
                                <!--Middle-->
                                <tr>
                                    <td align="center">
                                        <usrctrl:GRID ID="THIRDLEVEL" runat="server"></usrctrl:GRID>
                                    </td>
                                </tr>
                                <!--End Middle-->
                                <!--Bottom-->
                                <tr>
                                    <td height="20"></td>
                                </tr>
                                <tr>
                                    <td>
                                        <table border="0" cellpadding="0" cellspacing="0" width="900">
                                            <tr>
                                                <!--Left-->
                                                <td width="400" valign="top">
                                                    <table border="0" cellpadding="0" cellspacing="0" width="400">
                                                        <tr>
                                                            <td class="lbl" width="150">Incharge
                                                            </td>
                                                            <td width="350">
                                                                <usrctrl:SearchList ID="InchargeSearch" TabIndex="30" runat="server" UsrCtrlWidth="240"
                                                                    ListHeight="200" DelayTime="250" ItemSelectedJsFn="fnExecutiveselected();" WebServiceName="Item_ConversionService"
                                                                    WebFunctionName="fnGetExeData" UsrCtrlMaxLength="50"></usrctrl:SearchList>
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </td>
                                                <!--End Left-->
                                                <!--Right-->
                                                <td width="500">
                                                    <table border="0" cellpadding="0" cellspacing="0" width="500">
                                                        <tr>
                                                            <td class="lbl" width="150" valign="top" style="padding-top: 2px;">Remarks
                                                            </td>
                                                            <td width="350">
                                                                <asp:TextBox ID="txtRemarks" TabIndex="31" runat="server" CssClass="txtbox" Width="250"
                                                                    TextMode="MultiLine" Height="50"></asp:TextBox>
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </td>
                                                <!--End Right-->
                                            </tr>
                                        </table>
                                    </td>
                                </tr>
                                <!--End Bottom-->
                            </table>
                        </td>
                    </tr>
                    <tr>
                        <td height="20"></td>
                    </tr>
                    <tr>
                        <td>
                            <asp:UpdatePanel ID="upnlSerialNo" runat="server" UpdateMode="Conditional">
                                <ContentTemplate>
                                    <asp:HiddenField ID="HidAllowedPOQty" runat="Server"></asp:HiddenField>
                                    <asp:HiddenField ID="hid_RowEdit" runat="Server"></asp:HiddenField>
                                    <asp:Panel ID="pnlSerialNo" runat="server" CssClass="serialno">
                                        <table class="bor_table" cellspacing="0" cellpadding="0" width="245" border="0">
                                            <tbody>
                                                <tr>
                                                    <td class="head">Serial No
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td height="20"></td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <asp:GridView ID="grdSerialNo" runat="server" AutoGenerateColumns="False">
                                                            <RowStyle CssClass="grd_content"></RowStyle>
                                                            <Columns>
                                                                <asp:BoundField DataField="VoucherSerialID" HeaderText="ItemconvSerialID" HeaderStyle-CssClass="hiddencol"
                                                                    ItemStyle-CssClass="hiddencol"></asp:BoundField>
                                                                <asp:BoundField DataField="ActiontypeID" HeaderText="ActiontypeID" HeaderStyle-CssClass="hiddencol"
                                                                    ItemStyle-CssClass="hiddencol"></asp:BoundField>
                                                                <asp:BoundField DataField="VoucherID" HeaderText="VoucherID" HeaderStyle-CssClass="hiddencol"
                                                                    ItemStyle-CssClass="hiddencol"></asp:BoundField>
                                                                <asp:BoundField DataField="VoucherLineID" HeaderText="VoucherLineID" HeaderStyle-CssClass="hiddencol"
                                                                    ItemStyle-CssClass="hiddencol"></asp:BoundField>
                                                                <asp:BoundField DataField="ItemID" HeaderText="ItemID" HeaderStyle-CssClass="hiddencol"
                                                                    ItemStyle-CssClass="hiddencol"></asp:BoundField>
                                                                <asp:BoundField DataField="SourceItemID" HeaderText="SourceItemID" HeaderStyle-CssClass="hiddencol"
                                                                    ItemStyle-CssClass="hiddencol"></asp:BoundField>
                                                                <asp:TemplateField HeaderText="SerialNo">
                                                                    <ItemTemplate>
                                                                        <asp:TextBox ID="txtSerialNo" runat="server" CssClass="txtbox" Width="220" TabIndex="0"
                                                                            MaxLength="50"></asp:TextBox>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                                <asp:TemplateField HeaderText="Quantity">
                                                                    <ItemTemplate>
                                                                        <asp:TextBox ID="txtQuantity" runat="server" CssClass="txtbox" Width="75" onkeypress="return PrecessKeyDecimal(this,event)"
                                                                            TabIndex="0" MaxLength="9"></asp:TextBox>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                                <asp:BoundField DataField="HSerialID" HeaderText="HSerialID" HeaderStyle-CssClass="hiddencol"
                                                                    ItemStyle-CssClass="hiddencol"></asp:BoundField>
                                                                <asp:BoundField DataField="SNO_Type" HeaderText="SNO_Type" HeaderStyle-CssClass="hiddencol"
                                                                    ItemStyle-CssClass="hiddencol"></asp:BoundField>
                                                                <asp:BoundField DataField="AllowDeletion" HeaderText="AllowDeletion" HeaderStyle-CssClass="hiddencol"
                                                                    ItemStyle-CssClass="hiddencol"></asp:BoundField>
                                                                <asp:BoundField DataField="ICURRENT_AMD" HeaderText="ICURRENT_AMD" HeaderStyle-CssClass="hiddencol"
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
                                                    <td height="15"></td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <table cellspacing="0" cellpadding="0" width="85" align="center" border="0">
                                                            <tbody>
                                                                <tr>
                                                                    <td>
                                                                        <asp:Button ID="btnSave" runat="server" align="right" Width="45" CssClass="btn" Text="Add"
                                                                            OnClientClick="fnSnoAdd();"></asp:Button>
                                                                    </td>
                                                                    <td>
                                                                        <input id="btnClear" class="btn" onclick="fnSnoAddClear();" type="button" value="Clear"
                                                                            runat="server" width="55" />
                                                                    </td>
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
                                                <tr>
                                                    <td height="10"></td>
                                                </tr>
                                            </tbody>
                                        </table>
                                    </asp:Panel>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:UpdatePanel ID="M_upnlSerialNo" runat="server" UpdateMode="Conditional">
                                <ContentTemplate>
                                    <asp:HiddenField ID="M_HidAllowedPOQty" runat="Server"></asp:HiddenField>
                                    <asp:HiddenField ID="M_hid_RowEdit" runat="Server"></asp:HiddenField>
                                    <asp:Panel ID="M_pnlSerialNo" runat="server" CssClass="serialno">
                                        <table class="bor_table" cellspacing="0" cellpadding="0" width="245" border="0">
                                            <tbody>
                                                <tr>
                                                    <td class="head">Serial No
                                                    </td>
                                                </tr>
                                                <tr align="center">
                                                    <td height="20">
                                                        <asp:Panel ID="pnlShowAllItems" Style="display: none" runat="server">
                                                            <table cellspacing="0" cellpadding="0" width="250" border="0">
                                                                <tr align="center">
                                                                    <td>
                                                                        <asp:CheckBox ID="chkShowAllBatch" Text="Show All Batch Items" runat="server" CssClass="lbl_red"></asp:CheckBox>
                                                                    </td>
                                                                </tr>
                                                            </table>
                                                        </asp:Panel>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td height="20"></td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <asp:GridView ID="M_grdSerialNo" runat="server" AutoGenerateColumns="False">
                                                            <RowStyle CssClass="grd_content"></RowStyle>
                                                            <Columns>
                                                                <asp:BoundField DataField="VoucherSerialID" HeaderText="ItemconvSerialID" HeaderStyle-CssClass="hiddencol"
                                                                    ItemStyle-CssClass="hiddencol"></asp:BoundField>
                                                                <asp:BoundField DataField="ActiontypeID" HeaderText="ActiontypeID" HeaderStyle-CssClass="hiddencol"
                                                                    ItemStyle-CssClass="hiddencol"></asp:BoundField>
                                                                <asp:BoundField DataField="VoucherID" HeaderText="VoucherID" HeaderStyle-CssClass="hiddencol"
                                                                    ItemStyle-CssClass="hiddencol"></asp:BoundField>
                                                                <asp:BoundField DataField="VoucherLineID" HeaderText="VoucherLineID" HeaderStyle-CssClass="hiddencol"
                                                                    ItemStyle-CssClass="hiddencol"></asp:BoundField>
                                                                <asp:BoundField DataField="ItemID" HeaderText="ItemID" HeaderStyle-CssClass="hiddencol"
                                                                    ItemStyle-CssClass="hiddencol"></asp:BoundField>
                                                                <asp:BoundField DataField="SourceItemID" HeaderText="SourceItemID" HeaderStyle-CssClass="hiddencol"
                                                                    ItemStyle-CssClass="hiddencol"></asp:BoundField>
                                                                <asp:TemplateField HeaderText="SerialListNo">
                                                                    <ItemTemplate>
                                                                        <usrctrl:SearchList ID="UsrCtrlSerialNo" ValidateJsFn="fnSeSNoItemValidation();"
                                                                            runat="server" WebFunctionName="sb_GetSerialNoDatawithRights" WebServiceName="Item_ConversionService"
                                                                            ItemSelectedJsFn="fnSerialNoselected();" TextOnChangeJSFn="fnSerialNochange();"
                                                                            DelayTime="250" ListHeight="170" MaxLength="50" UsrCtrlWidth="220"></usrctrl:SearchList>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                                <asp:TemplateField HeaderText="SerialNo" HeaderStyle-CssClass="hiddencol" ItemStyle-CssClass="hiddencol">
                                                                    <ItemTemplate>
                                                                        <asp:TextBox ID="M_txtSerialNo" runat="server" CssClass="txtbox" Width="220" TabIndex="0"
                                                                            MaxLength="50"></asp:TextBox>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                                <asp:TemplateField HeaderText="Quantity">
                                                                    <ItemTemplate>
                                                                        <asp:TextBox ID="M_txtQuantity" runat="server" CssClass="txtbox" Width="75" onkeypress="return PrecessKeyDecimal(this,event)"
                                                                            TabIndex="0" MaxLength="9"></asp:TextBox>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                                <asp:TemplateField HeaderText="EHSerialID" HeaderStyle-CssClass="hiddencol" ItemStyle-CssClass="hiddencol">
                                                                    <ItemTemplate>
                                                                        <asp:TextBox ID="txtEHSerialID" runat="server" CssClass="txtbox" Width="75" TabIndex="0"
                                                                            MaxLength="9"></asp:TextBox>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                                <asp:BoundField DataField="HSerialID" HeaderText="HSerialID" HeaderStyle-CssClass="hiddencol"
                                                                    ItemStyle-CssClass="hiddencol"></asp:BoundField>
                                                                <asp:BoundField DataField="SNO_Type" HeaderText="SNO_Type" HeaderStyle-CssClass="hiddencol"
                                                                    ItemStyle-CssClass="hiddencol"></asp:BoundField>
                                                                <asp:BoundField DataField="AllowDeletion" HeaderText="AllowDeletion" HeaderStyle-CssClass="hiddencol"
                                                                    ItemStyle-CssClass="hiddencol"></asp:BoundField>
                                                                <asp:BoundField DataField="ICURRENT_AMD" HeaderText="ICURRENT_AMD" HeaderStyle-CssClass="hiddencol"
                                                                    ItemStyle-CssClass="hiddencol"></asp:BoundField>
                                                                <asp:TemplateField HeaderText="HidQuantity" HeaderStyle-CssClass="hiddencol" ItemStyle-CssClass="hiddencol">
                                                                    <ItemTemplate>
                                                                        <asp:TextBox ID="M_HidQuantity" runat="server" CssClass="txtbox" Width="75" MaxLength="50"></asp:TextBox>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                                <asp:TemplateField HeaderText="New">
                                                                    <ItemTemplate>
                                                                        <asp:Button ID="M_btnNew" CssClass="btn" CommandName="ADD" runat="server" Text="New" />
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
                                                    <td height="15"></td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <table cellspacing="0" cellpadding="0" width="90" align="center" border="0">
                                                            <tbody>
                                                                <tr>
                                                                    <td>
                                                                        <asp:Button ID="M_btnSave" runat="server" align="right" Width="45" CssClass="btn"
                                                                            Text="Add" OnClientClick="fnSnoAdd();"></asp:Button>
                                                                    </td>
                                                                    <td>
                                                                        <input id="M__btnClear" class="btn" onclick="fnSnoAddClear();" type="button" value="Clear"
                                                                            runat="server" width="55" />
                                                                    </td>
                                                                </tr>
                                                            </tbody>
                                                        </table>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td align="center">
                                                        <asp:Label ID="M_lblQtyErrMsg" class="error_msg" runat="server"></asp:Label>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td height="10"></td>
                                                </tr>
                                            </tbody>
                                        </table>
                                    </asp:Panel>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>
                    </tr>
                    <tr>
                        <td height="20"></td>
                    </tr>
                    <tr>
                        <td>
                            <asp:UpdatePanel ID="upnlSNOSummary" runat="server" Visible="true" UpdateMode="Conditional">
                                <ContentTemplate>
                                    <asp:GridView ID="grdSNOSummary" AutoGenerateColumns="False" runat="server">
                                        <RowStyle CssClass="grd_content"></RowStyle>
                                        <HeaderStyle CssClass="grd_head"></HeaderStyle>
                                        <AlternatingRowStyle CssClass="grd_altcolrs"></AlternatingRowStyle>
                                        <Columns>
                                            <asp:BoundField DataField="VoucherSerialID" HeaderText="ItemconvSerialID">
                                                <ItemStyle CssClass="pad_width"></ItemStyle>
                                            </asp:BoundField>
                                            <asp:BoundField DataField="ActiontypeID" HeaderText="ActiontypeID">
                                                <ItemStyle CssClass="pad_width"></ItemStyle>
                                            </asp:BoundField>
                                            <asp:BoundField DataField="VoucherID" HeaderText="VoucherID">
                                                <ItemStyle CssClass="pad_width"></ItemStyle>
                                            </asp:BoundField>
                                            <asp:BoundField DataField="VoucherLineID" HeaderText="VoucherLineID">
                                                <ItemStyle CssClass="pad_width"></ItemStyle>
                                            </asp:BoundField>
                                            <asp:BoundField DataField="ItemID" HeaderText="ItemID">
                                                <ItemStyle CssClass="pad_width"></ItemStyle>
                                            </asp:BoundField>
                                            <asp:BoundField DataField="SourceItemID" HeaderText="SourceItemID">
                                                <ItemStyle CssClass="pad_width"></ItemStyle>
                                            </asp:BoundField>
                                            <asp:BoundField DataField="SerialNo" HeaderText="SerialNo">
                                                <ItemStyle CssClass="pad_width"></ItemStyle>
                                            </asp:BoundField>
                                            <asp:BoundField DataField="Quantity" HeaderText="Quantity">
                                                <ItemStyle CssClass="pad_width"></ItemStyle>
                                            </asp:BoundField>
                                            <asp:BoundField DataField="HSerialID" HeaderText="HSerialID">
                                                <ItemStyle CssClass="pad_width"></ItemStyle>
                                            </asp:BoundField>
                                            <asp:BoundField DataField="EHSerialID" HeaderText="EHSerialID">
                                                <ItemStyle CssClass="pad_width"></ItemStyle>
                                            </asp:BoundField>
                                            <asp:BoundField DataField="SNO_Type" HeaderText="SNO_Type">
                                                <ItemStyle CssClass="pad_width"></ItemStyle>
                                            </asp:BoundField>
                                            <asp:BoundField DataField="AllowDeletion" HeaderText="AllowDeletion">
                                                <ItemStyle CssClass="pad_width"></ItemStyle>
                                            </asp:BoundField>
                                            <asp:BoundField DataField="ICURRENT_AMD" HeaderText="ICURRENT_AMD">
                                                <ItemStyle CssClass="pad_width"></ItemStyle>
                                            </asp:BoundField>
                                            <asp:BoundField DataField="HidQuantity" HeaderText="HidQuantity">
                                                <ItemStyle CssClass="pad_width"></ItemStyle>
                                            </asp:BoundField>
                                        </Columns>
                                    </asp:GridView>
                                </ContentTemplate>
                            </asp:UpdatePanel>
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
                        <td height="10"></td>
                    </tr>
                    <usrctrl:Color ID="GridColor" runat="server"></usrctrl:Color>
                    <usrctrl:SeraialNOGRID ID="IDSerialNoGrid" runat="server" />
                </table>
            </ContentTemplate>
        </asp:UpdatePanel>
    </div>
    <br />
</asp:Content>
