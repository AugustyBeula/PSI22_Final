<%@ Page Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false"
    CodeFile="TN_Stock_Modification.aspx.vb" Inherits="Stock_TN_Stock_Modification"
    Title="Stock Modification" %>

<%@ Register TagPrefix="usrctrl" TagName="AMDVC" Src="~/Usr_Ctrl/usrctrl_GENAMDVC_RightsVer2.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="GRID" Src="~/Usr_Ctrl/IdeaGrid_Stock.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="SearchList" Src="~/Usr_Ctrl/UsrCtrl_SearchListVer2.ascx" %>
<%@ Register Src="../Usr_Ctrl/FocusColoring.ascx" TagName="FocusColoring" TagPrefix="uc1" %>
<%@ Register TagPrefix="usrctrl" TagName="SeraialNOGRID" Src="~/Usr_Ctrl/IdeaSerialNo.ascx" %>
<%--<%@ Register TagPrefix="M_usrctrl" TagName="M_SeraialNOGRID" Src="~/Usr_Ctrl/IdeaSerialNo.ascx"  %>--%>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <br />

    <script language='javascript' src="../js/ideavalidation.js"></script>

    <script language='javascript' src="../js/calendar.js"></script>

    <script language='javascript' src="../js/calendar-en.js"></script>

    <script language='javascript' src="../js/calendar-setup.js"></script>

    <script language='javascript' src="../js/Grid_StockModification.js?v=1.3"></script>

    <script language='javascript' src="../js/StockModification.js?v=1.6"></script>

    <script language='javascript' src="../js/Usrctrl.js"></script>

    <div>
        <asp:ScriptManager ID="ScriptManager1" EnablePartialRendering="true" runat="server">
            <Services>
                <asp:ServiceReference Path="../webservice/StockModificationService.asmx" />
                <asp:ServiceReference Path="../webservice/SearchList.asmx" />
            </Services>
        </asp:ScriptManager>
        <asp:UpdatePanel ID="UpdatePanelSecond" runat="server" UpdateMode="Conditional" ChildrenAsTriggers="false">
            <ContentTemplate>
                <table class="bor_table" cellspacing="0" cellpadding="0" width="853" align="center"
                    border="0">
                    <tbody>
                        <tr>
                            <td class="head">Stock Modification</td>
                        </tr>
                        <tr>
                            <td height="20">
                                <asp:HiddenField ID="hidDate" runat="server"></asp:HiddenField>
                                <asp:HiddenField ID="hidfinyear" runat="server"></asp:HiddenField>
                                <asp:HiddenField ID="hidStockModiClear" runat="server"></asp:HiddenField>
                                <asp:HiddenField ID="hidbranch" runat="server"></asp:HiddenField>
                                <asp:HiddenField ID="hidSMNo" runat="server"></asp:HiddenField>
                                <asp:HiddenField ID="hidExecutiveid" runat="server"></asp:HiddenField>
                                <asp:HiddenField ID="hiddelflg" runat="server"></asp:HiddenField>
                                <asp:HiddenField ID="HidPopUp" runat="server" Value="0"></asp:HiddenField>
                                <asp:HiddenField ID="hidGridFill" runat="server"></asp:HiddenField>
                                <asp:HiddenField ID="hidGridFormat" runat="server"></asp:HiddenField>
                                <asp:HiddenField ID="hidqtyoverride" runat="server" Value="0"></asp:HiddenField>
                                <asp:HiddenField ID="hidreateoverride" runat="server" Value="0"></asp:HiddenField>
                                <asp:HiddenField ID="hiduomscale" runat="server"></asp:HiddenField>
                                <asp:HiddenField ID="hid_SessionClear" runat="server"></asp:HiddenField>
                                <asp:HiddenField ID="hid_StockPoint" runat="server"></asp:HiddenField>
                                <asp:HiddenField ID="hidShowAllItems" runat="server"></asp:HiddenField>
                                <asp:HiddenField ID="HidSNoSessionClear" runat="server"></asp:HiddenField>
                                <asp:HiddenField ID="hidDateStatus" runat="Server" Value=""></asp:HiddenField>
                                <asp:HiddenField ID="hidIsSuperVisor" runat="Server" Value=""></asp:HiddenField>
                                <input id="hidOtherDelete" type="hidden" runat="server" />
                                <asp:HiddenField ID="HidPackCount" runat="Server"></asp:HiddenField>
                                .
                                <asp:HiddenField ID="HidSerialFlag" runat="Server"></asp:HiddenField>
                                <asp:HiddenField ID="HidPOPack" runat="Server"></asp:HiddenField>
                                <asp:HiddenField ID="HidPOQty" runat="Server"></asp:HiddenField>
                                <asp:HiddenField ID="HidItemID" runat="Server"></asp:HiddenField>
                                <asp:HiddenField ID="HidPODetailID" runat="Server"></asp:HiddenField>
                                <asp:HiddenField ID="HidSNoSessionAdd" runat="Server"></asp:HiddenField>
                                <asp:HiddenField ID="HidSerialNo" runat="Server"></asp:HiddenField>
                                <asp:HiddenField ID="hidSerialSessClear" runat="Server"></asp:HiddenField>
                                <asp:HiddenField ID="Hid_SNoType" runat="Server"></asp:HiddenField>
                                <asp:HiddenField ID="HidPartNumber" runat="Server"></asp:HiddenField>
                                 <asp:HiddenField ID="HidSTkClear" runat="server"></asp:HiddenField>
                                <asp:HiddenField ID="hidGID" runat="Server"></asp:HiddenField>
                            </td>
                            <td>
                                <%--<asp:UpdatePanel id="pnlHidden" runat="server" RenderMode="Inline" ChildrenAsTriggers="False" UpdateMode="Conditional">--%>
                                <asp:UpdatePanel ID="pnlHidden" runat="server" UpdateMode="Conditional">
                                    <ContentTemplate>
                                        <asp:HiddenField ID="HidSerialType" runat="Server"></asp:HiddenField>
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
                                            <!--left-->
                                            <td valign="top" width="427">
                                                <table cellspacing="0" cellpadding="0" width="427" border="0">
                                                    <tbody>
                                                        <tr>
                                                            <td class="lbl" width="75">V.No</td>
                                                            <td>
                                                                <asp:TextBox ID="txtVNo" TabIndex="1" runat="server" Enabled="false" CssClass="txtbox_no"></asp:TextBox>
                                                            </td>
                                                            <td class="lbl">Date</td>
                                                            <td>
                                                                <asp:UpdatePanel ID="UpdatePaneldate" runat="server" UpdateMode="Conditional">
                                                                    <ContentTemplate>
                                                                        <table>
                                                                            <tr>
                                                                                <td>
                                                                                    <asp:TextBox ID="txtDate" TabIndex="2" runat="server" Enabled="false" CssClass="txtbox_date"
                                                                                        MaxLength="50" BorderWidth="1px" ReadOnly="True"></asp:TextBox>&nbsp;
                                                                                </td>
                                                                                <td style="padding-bottom:20px;">
                                                                                    <div style="position: absolute" id="divdt" runat="server">
                                                                                        <input id="btndt" class="btn" tabindex="3" type="button" value="..." causesvalidation="false" />
                                                                                        <button id="btndt1" class="hiddencol" tabindex="3" type="reset" causesvalidation="false">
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
                                                            <td></td>
                                                            <td width="285" colspan="4" align="right">
                                                                <asp:Label ID="lblDateValidation" runat="server" CssClass="lbl"></asp:Label>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td class="lbl">Executive</td>
                                                            <td colspan="3">
                                                                <table cellspacing="0" cellpadding="0" width="360" border="0">
                                                                    <tbody>
                                                                        <tr>
                                                                            <td width="291">
                                                                                <usrctrl:SearchList ID="ExecutiveSearch" TabIndex="5" runat="server" UsrCtrlWidth="283"
                                                                                    MaxLength="50" ListHeight="170" DelayTime="250" ItemSelectedJsFn="fnExecutiveselected();"
                                                                                    WebServiceName="StockModificationService" WebFunctionName="fnGetExeData"></usrctrl:SearchList>
                                                                            </td>
                                                                            <td>
                                                                                <input id="btnSearch" class="btn" tabindex="0" onclick="fnExecutiveSearch(1);" type="button"
                                                                                    value="..." runat="server" /></td>
                                                                            <td>
                                                                                <input id="btnnew" class="btn" tabindex="0" onclick="fnExecutiveSearch(2);" type="button"
                                                                                    value="New" runat="server" />
                                                                            </td>
                                                                        </tr>
                                                                    </tbody>
                                                                </table>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td colspan="4" height="5"></td>
                                                        </tr>
                                                        <tr>
                                                            <td></td>
                                                            <td colspan="3">
                                                                <asp:UpdatePanel ID="pnlAuthorized" runat="server" UpdateMode="Conditional">
                                                                    <ContentTemplate>
                                                                        <div id="divAuthorized" runat="server" class="hiddencol">
                                                                            <asp:CheckBox ID="chkAuthorized" runat="server" Text="Authorized" CssClass="lbl_chk"
                                                                                TabIndex="11"></asp:CheckBox>
                                                                        </div>
                                                                    </ContentTemplate>
                                                                </asp:UpdatePanel>
                                                            </td>
                                                        </tr>
                                                        <!--<tr><td class="lbl"></td>
<td colSpan=3>
<asp:updatepanel id="pnlBranch" runat="server" updatemode="conditional"><contenttemplate>
<asp:DropDownList id="cboBranch" tabIndex=11 runat="server" CssClass="txtbox" onChange="fnStockPoint();fnDDSessClear();"></asp:DropDownList>
</contenttemplate> </asp:updatepanel>
</td>
</tr>-->
                                                    </tbody>
                                                </table>
                                            </td>
                                            <!--end left-->
                                            <!--right-->
                                            <td valign="top" width="426">
                                                <table cellspacing="0" cellpadding="0" width="426" border="0">
                                                    <tbody>
                                                        <tr>
                                                            <td class="lbl">Reference</td>
                                                            <td>
                                                                <asp:TextBox ID="txtReference" TabIndex="4" runat="server" CssClass="txtbox" MaxLength="50"
                                                                    Width="285"></asp:TextBox>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td colspan="2" height="5"></td>
                                                        </tr>
                                                        <tr>
                                                            <td class="lbl">As on</td>
                                                            <td>
                                                                <asp:UpdatePanel ID="UpdatePanelAsOndate" runat="server" UpdateMode="Conditional">
                                                                    <ContentTemplate>
                                                                        <table>
                                                                            <tr>
                                                                                <td>
                                                                                    <asp:TextBox ID="txtAsOnDate" TabIndex="9" runat="server" Enabled="false" CssClass="txtbox_date"
                                                                                        MaxLength="50" BorderWidth="1px"></asp:TextBox>&nbsp;
                                                                                </td>
                                                                                <td style="padding-bottom: 20px;">
                                                                                    <div style="position: absolute" id="divdate" onclick="fnDDSessClear();" runat="server">
                                                                                        <input id="btnAsOndt" class="btn" tabindex="10" type="button" value="..." causesvalidation="false" />
                                                                                        <button id="btnAsOndt1" class="hiddencol" tabindex="10" type="reset" causesvalidation="false">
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
                                                            <td colspan="2" height="5"></td>
                                                        </tr>
                                                        <tr>
                                                            <td class="lbl">Stock Point</td>
                                                            <td>
                                                                <asp:UpdatePanel ID="pnlStockPoint" runat="server" UpdateMode="Conditional">
                                                                    <ContentTemplate>
                                                                        <asp:DropDownList ID="cboStockPoint" runat="server" onChange="fnDDSessClear();" CssClass="txtbox"
                                                                            TabIndex="12">
                                                                        </asp:DropDownList>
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
                                <table cellspacing="0" cellpadding="0" width="853" border="0">
                                    <tbody>
                                        <tr>
                                            <td height="20">
                                                <asp:UpdatePanel ID="pnlQtyErr" runat="server" UpdateMode="Conditional">
                                                    <ContentTemplate>
                                                        <asp:Label ID="lblQtyError" align="center" CssClass="error_msg" runat="server"></asp:Label>
                                                    </ContentTemplate>
                                                </asp:UpdatePanel>
                                            </td>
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
                            <!--bottom-->
                        </tr>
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
                                                            <td class="lbl" width="60">Purpose</td>
                                                            <td>
                                                                <asp:DropDownList ID="cbopurpose" TabIndex="35" runat="server" CssClass="txtbox">
                                                                </asp:DropDownList>
                                                            </td>
                                                        </tr>
                                                    </tbody>
                                                </table>
                                            </td>
                                            <!--end left-->
                                            <!--right-->
                                            <td valign="top" width="426">
                                                <table cellspacing="0" cellpadding="0" width="426" border="0">
                                                    <tbody>
                                                        <tr>
                                                            <td class="lbl" width="75">Narration</td>
                                                            <td>
                                                                <asp:UpdatePanel ID="uplNarration" runat="server" UpdateMode="Conditional">
                                                                    <ContentTemplate>
                                                                        <asp:TextBox ID="txtNarration" TabIndex="36" runat="server" CssClass="txtbox" MaxLength="1000"
                                                                            Width="285" Height="40" TextMode="MultiLine"></asp:TextBox>
                                                                    </ContentTemplate>
                                                                </asp:UpdatePanel>
                                                            </td>
                                                        </tr>
                                                    </tbody>
                                                </table>
                                            </td>
                                            <!--end right-->
                                        </tr>
                                        <tr>
                                            <td height="10"></td>
                                        </tr>
                                    </tbody>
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
                                                        <td class="head">Serial No</td>
                                                    </tr>
                                                    <tr>
                                                        <td height="20"></td>
                                                    </tr>
                                                    <tr>
                                                        <td>
                                                            <asp:GridView ID="grdSerialNo" runat="server" AutoGenerateColumns="False">
                                                                <RowStyle CssClass="grd_content"></RowStyle>
                                                                <Columns>
                                                                    <asp:BoundField DataField="VoucherSerialID" HeaderText="SMSerialID" HeaderStyle-CssClass="hiddencol"
                                                                        ItemStyle-CssClass="hiddencol"></asp:BoundField>
                                                                    <asp:BoundField DataField="VoucherDetailID" HeaderText="SMDetailID" HeaderStyle-CssClass="hiddencol"
                                                                        ItemStyle-CssClass="hiddencol"></asp:BoundField>
                                                                    <asp:BoundField DataField="VoucherID" HeaderText="VoucherID" HeaderStyle-CssClass="hiddencol"
                                                                        ItemStyle-CssClass="hiddencol"></asp:BoundField>
                                                                    <asp:BoundField DataField="VoucherLineID" HeaderText="VoucherLineID" HeaderStyle-CssClass="hiddencol"
                                                                        ItemStyle-CssClass="hiddencol"></asp:BoundField>
                                                                    <asp:BoundField DataField="ItemID" HeaderText="ItemID" HeaderStyle-CssClass="hiddencol"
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
                                                                    <asp:BoundField DataField="PartNumber" HeaderText="PartNumber" HeaderStyle-CssClass="hiddencol" ItemStyle-CssClass="hiddencol"></asp:BoundField>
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
                                                                                runat="server" width="55" /></td>
                                                                    </tr>
                                                                </tbody>
                                                            </table>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td align="center">
                                                            <asp:Label ID="lblQtyErrMsg" class="error_msg" runat="server"></asp:Label></td>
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
                                                        <td class="head">Serial No</td>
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
                                                                    <asp:BoundField DataField="VoucherSerialID" HeaderText="SaleSerialID" HeaderStyle-CssClass="hiddencol"
                                                                        ItemStyle-CssClass="hiddencol"></asp:BoundField>
                                                                    <asp:BoundField DataField="VoucherDetailID" HeaderText="SaleOrderDetailID" HeaderStyle-CssClass="hiddencol"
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
                                                                                runat="server" WebFunctionName="sb_GetSerialNoDatawithRights" WebServiceName="StockModificationService"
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
                                                                    <asp:BoundField DataField="PartNumber" HeaderText="PartNumber" HeaderStyle-CssClass="hiddencol" ItemStyle-CssClass="hiddencol"></asp:BoundField>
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
                                                                                runat="server" width="55" /></td>
                                                                    </tr>
                                                                </tbody>
                                                            </table>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td align="center">
                                                            <asp:Label ID="M_lblQtyErrMsg" class="error_msg" runat="server"></asp:Label></td>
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
                            <td align="center">
                                <asp:UpdatePanel ID="upnlSNOSummary" runat="server" Visible="true" UpdateMode="Conditional">
                                    <ContentTemplate>
                                        <asp:GridView ID="grdSNOSummary" AutoGenerateColumns="False" runat="server">
                                            <RowStyle CssClass="grd_content"></RowStyle>
                                            <HeaderStyle CssClass="grd_head"></HeaderStyle>
                                            <AlternatingRowStyle CssClass="grd_altcolrs"></AlternatingRowStyle>
                                            <Columns>
                                                <asp:BoundField DataField="VoucherSerialID" HeaderStyle-CssClass="hiddencol" HeaderText="SMSerialID">
                                                    <ItemStyle CssClass="hiddencol"></ItemStyle>
                                                </asp:BoundField>
                                                <asp:BoundField DataField="VoucherDetailID" HeaderStyle-CssClass="hiddencol" HeaderText="SMDetailID">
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
                                                <asp:BoundField DataField="HSerialID" HeaderStyle-CssClass="hiddencol" HeaderText="HSerialID">
                                                    <ItemStyle CssClass="hiddencol"></ItemStyle>
                                                </asp:BoundField>
                                                <asp:BoundField DataField="EHSerialID" HeaderStyle-CssClass="hiddencol" HeaderText="EHSerialID">
                                                    <ItemStyle CssClass="hiddencol"></ItemStyle>
                                                </asp:BoundField>
                                                <asp:BoundField DataField="SNO_Type" HeaderStyle-CssClass="hiddencol" HeaderText="SNO_Type">
                                                    <ItemStyle CssClass="hiddencol"></ItemStyle>
                                                </asp:BoundField>
                                                <asp:BoundField DataField="AllowDeletion" HeaderText="AllowDeletion">
                                                    <ItemStyle CssClass="pad_width"></ItemStyle>
                                                </asp:BoundField>
                                                <asp:BoundField DataField="ICURRENT_AMD" HeaderStyle-CssClass="hiddencol" HeaderText="ICURRENT_AMD">
                                                    <ItemStyle CssClass="hiddencol"></ItemStyle>
                                                </asp:BoundField>
                                                <asp:BoundField DataField="HidQuantity" HeaderStyle-CssClass="hiddencol" HeaderText="HidQuantity">
                                                    <ItemStyle CssClass="hiddencol"></ItemStyle>
                                                </asp:BoundField>
                                            </Columns>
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
                                                    <td class="head">Available New Part Number</td>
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
                            <td height="20"></td>
                        </tr>
                        <!--end bottom-->
                    </tbody>
                </table>
                <uc1:FocusColoring ID="CtrlFocus" runat="server"></uc1:FocusColoring>
                <usrctrl:SeraialNOGRID ID="IDSerialNoGrid" runat="server" />
            </ContentTemplate>
        </asp:UpdatePanel>
    </div>
    <br />
</asp:Content>
