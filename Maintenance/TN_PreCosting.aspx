<%@ Page Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false" CodeFile="TN_PreCosting.aspx.vb" Inherits="Maintenance_PreCosting" Title="PreCosting" %>

<%@ Register Assembly="System.Web.Extensions, Version=1.0.61025.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35"
    Namespace="System.Web.UI" TagPrefix="asp" %>
<%@ Register TagPrefix="usrctrl" TagName="Color" Src="~/Usr_Ctrl/FocusColoring.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="AMDVC" Src="~/Usr_Ctrl/usrctrl_GENAMDVC_RightsVer2.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="SearchList" Src="~/Usr_Ctrl/UsrCtrl_SearchListVer2.ascx" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script language='javascript' src="../js/calendar.js" type="text/javascript"></script>
    <script language='javascript' src="../js/calendar-en.js" type="text/javascript"></script>
    <script language='javascript' src="../js/calendar-setup.js" type="text/javascript"></script>
    <script language='javascript' type='text/javascript' src='../js/ideavalidation.js'></script>
    <br />
    <div>
        <asp:ScriptManager ID="ScriptManager1" EnablePartialRendering="true" runat="server">
            <Services>
                <asp:ServiceReference Path="../WebService/PreCostingService.asmx"></asp:ServiceReference>
                <asp:ServiceReference Path="../WebService/SearchList.asmx"></asp:ServiceReference>
            </Services>
            <Scripts>
                <asp:ScriptReference Path="../js/UsrCtrl.js"></asp:ScriptReference>
                <asp:ScriptReference Path="../js/PreCosting.js?v=2.2"></asp:ScriptReference>
                <asp:ScriptReference Path="../js/ideavalidation.js"></asp:ScriptReference>
                <asp:ScriptReference Path="../js/UOMConversion.js"></asp:ScriptReference>
            </Scripts>
        </asp:ScriptManager>
        <asp:UpdatePanel ID="UpdatePanelSecond" runat="server" UpdateMode="Conditional" ChildrenAsTriggers="false">
            <ContentTemplate>
                <table class="bor_table" cellspacing="0" cellpadding="0" width="853" align="center" border="0">
                    <tbody>
                        <tr>
                            <td class="head">Pre Costing</td>
                        </tr>
                        <tr>
                            <td height="20">
                                <asp:UpdatePanel ID="pnlhid" runat="server" UpdateMode="conditional">
                                    <ContentTemplate>
                                        <input id="hidid" type="hidden" runat="server" />
                                        <input id="hidDate" type="hidden" runat="server" />
                                        <input id="hidyear" type="hidden" runat="server" />
                                        <asp:HiddenField ID="hidqtyoverridable" runat="server"></asp:HiddenField>
                                        <asp:HiddenField ID="hidApproval" runat="server"></asp:HiddenField>
                                        <asp:HiddenField ID="hidGridFormat" runat="server"></asp:HiddenField>
                                        <asp:HiddenField ID="hidGridFill" runat="server"></asp:HiddenField>
                                        <asp:HiddenField ID="hidSessclr" runat="server"></asp:HiddenField>
                                        <asp:HiddenField ID="hidreateoverride" runat="Server"></asp:HiddenField>
                                        <asp:HiddenField ID="hidPLDRChange" runat="server"></asp:HiddenField>
                                        <asp:HiddenField ID="hidDesignChange" runat="server"></asp:HiddenField>
                                        <asp:HiddenField ID="hidBaseItemClear" runat="server"></asp:HiddenField>
                                        <asp:HiddenField ID="hidDesignID" runat="Server"></asp:HiddenField>
                                        <asp:HiddenField ID="hidDesignDate" runat="Server"></asp:HiddenField>
                                        <asp:HiddenField ID="hidNo" runat="Server"></asp:HiddenField>
                                        <asp:HiddenField ID="hidClose" runat="Server"></asp:HiddenField>
                                        <asp:HiddenField ID="hidRawMaterialOpen" runat="Server"></asp:HiddenField>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </td>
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
                                                            <td class="lbl">Part Number</td>
                                                            <td colspan="4">
                                                                <asp:UpdatePanel ID="pnlPartNumber" runat="server" UpdateMode="conditional">
                                                                    <ContentTemplate>
                                                                        <usrctrl:SearchList ID="usrctrlPartNumber" TabIndex="1" runat="server" UsrCtrlWidth="263" ListHeight="170" DelayTime="250" ValidateJsFn="fnClearBasePartNumber()" ItemSelectedJsFn="fnSelectBaseItem()" WebServiceName="SearchList" WebFunctionName="GetFinishSemiFinishedItems" UsrCtrlListWidth="268" MaxLength="50"></usrctrl:SearchList>
                                                                        <asp:HiddenField ID="hidBaseItemID" runat="Server"></asp:HiddenField>
                                                                        <asp:HiddenField ID="hidBaseItemCode" runat="Server"></asp:HiddenField>
                                                                        <asp:HiddenField ID="hidBaseItemUOMID" runat="Server"></asp:HiddenField>
                                                                        <asp:HiddenField ID="hidBaseItemUOMName" runat="Server"></asp:HiddenField>
                                                                        <asp:HiddenField ID="hidBaseItemUOMScale" runat="Server"></asp:HiddenField>
                                                                        <asp:HiddenField ID="hidLoadDesignNos" runat="Server" OnValueChanged="hidLoadDesignNos_ValueChanged"></asp:HiddenField>
                                                                    </ContentTemplate>
                                                                </asp:UpdatePanel>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td colspan="4" height="1"></td>
                                                        </tr>
                                                        <tr>
                                                            <td class="lbl">Item</td>
                                                            <td colspan="3">
                                                                <asp:TextBox ID="txtItem" TabIndex="2" runat="Server" Width="263" CssClass="txtbox" Enabled="false"></asp:TextBox></td>
                                                        </tr>
                                                        <tr>
                                                            <td colspan="4" height="5"></td>
                                                        </tr>
                                                        <tr>
                                                            <td class="lbl" valign="top" width="128">Design No</td>
                                                            <td valign="top" width="299" colspan="3">
                                                                <asp:UpdatePanel ID="pnlDesign" runat="server" UpdateMode="conditional">
                                                                    <ContentTemplate>
                                                                        <table cellspacing="0" cellpadding="0" width="299" border="0">
                                                                            <tbody>
                                                                                <tr>
                                                                                    <td valign="top" width="108">
                                                                                        <asp:DropDownList ID="cboDesignNo" TabIndex="3" runat="Server" Width="105" CssClass="txtbox" onchange="fnDesignno();">
                                                                                            <asp:ListItem Text="Select" Value="-1"></asp:ListItem>
                                                                                        </asp:DropDownList>
                                                                                        <%--<asp:Panel ID="pnlTxtDesignNos" runat="Server">
<asp:TextBox ID="txtDesignNo" Enabled="False" cssclass="txtbox" runat="Server" Width="101" TabIndex="3"></asp:TextBox>
</asp:Panel>--%>
                                                                                    </td>
                                                                                    <td valign="top" width="17">
                                                                                        <asp:Button ID="btnGoProductDesign" runat="Server" CssClass="btn" Text="I" Width="15" OnClientClick="return fnGoProductDesign();"></asp:Button></td>
                                                                                    <td valign="top" width="52">
                                                                                        <asp:Button ID="btnPDRefresh" runat="Server" CssClass="btn" Text="Refresh" Width="50" OnClientClick="return fnRefreshProductDesign();"></asp:Button></td>
                                                                                    <td width="122">
                                                                                        <asp:Button ID="btnShowAllDesigns" runat="Server" CssClass="btn" Text="Show InActive" Width="90" OnClientClick="return fnShowAllDesign();"></asp:Button></td>
                                                                                </tr>
                                                                            </tbody>
                                                                        </table>
                                                                    </ContentTemplate>
                                                                </asp:UpdatePanel>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td colspan="4" height="5"></td>
                                                        </tr>
                                                        <tr>
                                                            <td valign="top" width="427" colspan="4">
                                                                <table cellspacing="0" cellpadding="0" width="427" border="0">
                                                                    <tbody>
                                                                        <tr>
                                                                            <td>
                                                                                <table cellspacing="0" cellpadding="0" width="427" border="0">
                                                                                    <tbody>
                                                                                        <tr>
                                                                                            <td class="lbl" width="123">Target Qty</td>
                                                                                            <td width="304">
                                                                                                <asp:UpdatePanel ID="pnlTargetQty" runat="server" UpdateMode="conditional">
                                                                                                    <ContentTemplate>
                                                                                                        <asp:TextBox ID="txtTargetQty" TabIndex="4" runat="Server" Enabled="false" CssClass="txtbox" Width="100"></asp:TextBox>
                                                                                                        <asp:HiddenField ID="hidTransTargetQty" runat="Server"></asp:HiddenField>
                                                                                                    </ContentTemplate>
                                                                                                </asp:UpdatePanel>
                                                                                            </td>
                                                                                        </tr>
                                                                                        <tr>
                                                                                            <td colspan="3" height="3"></td>
                                                                                        </tr>
                                                                                        <tr>
                                                                                            <td class="lbl" width="123">Design UOM</td>
                                                                                            <td width="304">
                                                                                                <asp:UpdatePanel ID="pnlDesignUOM" runat="server" UpdateMode="conditional">
                                                                                                    <ContentTemplate>
                                                                                                        <asp:TextBox ID="txtDesignUOM" TabIndex="5" runat="server" MaxLength="50" Enabled="false" BorderWidth="1px" CssClass="txtbox_disable"></asp:TextBox>
                                                                                                        <asp:HiddenField ID="hidDesignUOMID" runat="Server"></asp:HiddenField>
                                                                                                    </ContentTemplate>
                                                                                                </asp:UpdatePanel>
                                                                                            </td>
                                                                                        </tr>
                                                                                        <tr>
                                                                                            <td colspan="3" height="3"></td>
                                                                                        </tr>
                                                                                        <tr>
                                                                                            <td colspan="3" height="3"></td>
                                                                                        </tr>
                                                                                        <tr>
                                                                                            <td class="lbl" width="123">Date</td>
                                                                                            <td width="304">
                                                                                                <asp:TextBox ID="txtDate" TabIndex="5" runat="server" CssClass="txtbox_disable" BorderWidth="1px" Enabled="false" MaxLength="50"></asp:TextBox>&nbsp;
                                                                                                <div style="position: absolute" id="divdt" runat="server">
                                                                                                    <button id="btnDate" class="btn" tabindex="3" type="reset" causesvalidation="false">...</button></div>
                                                                                            </td>
                                                                                        </tr>
                                                                                    </tbody>
                                                                                </table>
                                                                            </td>
                                                                        </tr>
                                                                    </tbody>
                                                                </table>
                                                            </td>
                                                        </tr>
                                                    </tbody>
                                                </table>
                                            </td>
                                            <!--end left-->
                                            <!--right-->
                                            <td valign="top" width="426">
                                                <asp:UpdatePanel ID="pnlRMCost" runat="server" UpdateMode="conditional">
                                                    <ContentTemplate>
                                                        <table cellspacing="0" cellpadding="0" width="426" border="0">
                                                            <tbody>
                                                                <tr>
                                                                    <td class="lbl" width="150">Raw Material Cost</td>
                                                                    <td>
                                                                        <table border="0" cellpadding="0" cellspacing="0" width="277">
                                                                            <tr>
                                                                                <td width="187">
                                                                                    <asp:TextBox ID="txtRawMaterialCost" TabIndex="6" runat="Server" Width="177" Enabled="false" CssClass="txtbox"></asp:TextBox></td>
                                                                                <td width="90">
                                                                                    <asp:Button ID="btnOpenRawMaterialCost" runat="Server" CssClass="btn" Text="I" Width="10" OnClientClick="return fnRMCOpenClose(1);"></asp:Button></td>
                                                                            </tr>
                                                                        </table>

                                                                    </td>
                                                                </tr>
                                                                <tr>
                                                                    <td height="5"></td>
                                                                </tr>
                                                                <tr>
                                                                    <td class="lbl" width="150">Process Loss</td>
                                                                    <td>
                                                                        <table border="0" cellpadding="0" cellspacing="0" width="277">
                                                                            <tr>
                                                                                <td class="lbl_dis" width="80">
                                                                                    <asp:TextBox onblur="fnChangeText(1)" onkeypress="return PrecessKeyDecimal(this,event)" ID="txtProcessLossPercent" TabIndex="8" runat="Server" Width="50" CssClass="txtbox"></asp:TextBox>
                                                                                    %</td>
                                                                                <td width="220">
                                                                                    <asp:TextBox ID="txtPLPercentValue" TabIndex="9" runat="Server" Width="100" Enabled="False" CssClass="txtbox"></asp:TextBox></td>
                                                                            </tr>
                                                                        </table>
                                                                    </td>
                                                                </tr>
                                                                <tr>
                                                                    <td colspan="3" height="5"></td>
                                                                </tr>
                                                                <tr>
                                                                    <td class="lbl" width="150">Direct Expenses</td>
                                                                    <td>
                                                                        <table border="0" cellpadding="0" cellspacing="0" width="277">
                                                                            <tr>
                                                                                <td width="80" class="hiddencol">
                                                                                    <asp:TextBox onblur="fnChangeText(2)" onkeypress="return PrecessKeyDecimal(this,event)" ID="txtDirectExpenses" MaxLength="11" TabIndex="10" runat="Server" Width="50" CssClass="txtbox"></asp:TextBox></td>
                                                                                <td width="220">
                                                                                    <asp:TextBox ID="txtDirectExpensesValue" TabIndex="11" runat="Server" Width="177" CssClass="txtbox"></asp:TextBox>
                                                                                    <asp:HiddenField ID="hidDirectExpenses" runat="Server"></asp:HiddenField>
                                                                                    <asp:HiddenField ID="hidExciseDuty" runat="Server"></asp:HiddenField>
                                                                                    <asp:HiddenField ID="hidEdCess" runat="Server"></asp:HiddenField>
                                                                                    <asp:HiddenField ID="hidHSecCess" runat="Server"></asp:HiddenField>
                                                                                </td>
                                                                            </tr>
                                                                        </table>
                                                                    </td>
                                                                </tr>
                                                                <tr>
                                                                    <td colspan="3" height="5"></td>
                                                                </tr>
                                                                <tr>
                                                                    <td class="lbl">Consumable Cost</td>
                                                                    <td>
                                                                        <asp:TextBox ID="txtConsumableCost" onkeypress="return PrecessKeyDecimal(this,event)" onblur="fnChangeText(0)" MaxLength="11" runat="server" Width="177" CssClass="txtbox"></asp:TextBox></td>
                                                                </tr>
                                                                <tr>
                                                                    <td colspan="3" height="5"></td>
                                                                </tr>
                                                                <tr>
                                                                    <td class="lbl">Other Expenses</td>
                                                                    <td colspan="2">
                                                                        <asp:TextBox ID="txtOtherExpenses" onkeypress="return PrecessKeyDecimal(this,event)" onblur="fnChangeText(0)" runat="server" Width="177" MaxLength="11" CssClass="txtbox"></asp:TextBox></td>
                                                                </tr>
                                                                <tr>
                                                                    <td colspan="3" height="5"></td>
                                                                </tr>
                                                                <tr>
                                                                    <td class="hiddencol" width="150">Product Cost</td>
                                                                    <td class="hiddencol" width="276" colspan="2">
                                                                        <asp:TextBox ID="txtGrandTotal" TabIndex="12" runat="Server" Width="177" Enabled="false" CssClass="txtbox"></asp:TextBox>
                                                                    </td>
                                                                </tr>
                                                                <tr>
                                                                    <td class="lbl">Packing Cost</td>
                                                                    <td colspan="2">
                                                                        <asp:TextBox ID="txtPackingCost" onkeypress="return PrecessKeyDecimal(this,event)" onblur="fnChangeText(0)" runat="server" Width="177" MaxLength="11" CssClass="txtbox"></asp:TextBox></td>
                                                                </tr>

                                                                <tr>
                                                                    <td colspan="3" height="5"></td>
                                                                </tr>
                                                                <tr>
                                                                    <td class="lbl" width="150">InDirect Expenses</td>
                                                                    <td>
                                                                        <table border="0" cellpadding="0" cellspacing="0" width="277">
                                                                            <tr>
                                                                                <td class="lbl_dis" width="80">
                                                                                    <asp:TextBox onblur="fnChangeText(0)" onkeypress="return PrecessKeyDecimal(this,event)" ID="txtInDirectExpenses" TabIndex="10" runat="Server" Width="50" MaxLength="11" CssClass="txtbox"></asp:TextBox>
                                                                                    %</td>
                                                                                <td width="220">
                                                                                    <asp:TextBox ID="txtInDEAmount" TabIndex="11" runat="Server" Width="100" CssClass="txtbox" MaxLength="11" Enabled="False"></asp:TextBox>
                                                                                    <asp:HiddenField ID="hidIndirectExpenses" runat="Server"></asp:HiddenField>
                                                                                    <asp:HiddenField ID="hidInDirExpensesChange" runat="Server"></asp:HiddenField>
                                                                                </td>
                                                                            </tr>
                                                                        </table>
                                                                    </td>
                                                                </tr>
                                                                <tr>
                                                                    <td colspan="3" height="5"></td>
                                                                </tr>
                                                                <tr>
                                                                <tr>
                                                                    <td class="lbl">Nett Cost</td>
                                                                    <td colspan="2">
                                                                        <asp:TextBox ID="txtNettCost" runat="server" Width="177" CssClass="txtbox" MaxLength="11" Enabled="False"></asp:TextBox></td>
                                                                </tr>

                                                                <tr>
                                                                    <td colspan="3" height="5"></td>
                                                                </tr>
                                                                <tr>
                                                                <tr>
                                                                    <td class="lbl">List Price</td>
                                                                    <td colspan="2">
                                                                        <asp:TextBox ID="txtListPrice" runat="server" Width="177" CssClass="txtbox" MaxLength="11" Enabled="False"></asp:TextBox></td>
                                                                </tr>

                                                                <tr>
                                                                    <td colspan="3" height="5"></td>
                                                                </tr>

                                                                <tr>
                                                                    <td class="lbl" width="150">Margin</td>
                                                                    <td>
                                                                        <table border="0" cellpadding="0" cellspacing="0" width="277">
                                                                            <tr>
                                                                                <td width="80" class="lbl_dis">
                                                                                    <asp:TextBox ID="txtMargin" TabIndex="10" runat="Server" Width="50" CssClass="txtbox" MaxLength="11" Enabled="False"></asp:TextBox>
                                                                                    %</td>
                                                                                <td width="220">
                                                                                    <asp:TextBox ID="txtMarginValue" TabIndex="11" runat="Server" Width="100" CssClass="txtbox" MaxLength="11" Enabled="False"></asp:TextBox></td>
                                                                            </tr>
                                                                        </table>
                                                                    </td>
                                                                </tr>
                                                            </tbody>
                                                        </table>
                                                    </ContentTemplate>
                                                </asp:UpdatePanel>
                                            </td>
                                            <!--end right-->
                                        </tr>
                                    </tbody>
                                </table>
                            </td>
                        </tr>
                        <tr>
                            <td height="20"></td>
                        </tr>
                        <tr></tr>
                        <tr>
                            <td align="center">
                                <asp:UpdatePanel ID="pnlGrid" runat="server" UpdateMode="conditional">
                                    <ContentTemplate>
                                        <asp:GridView ID="gvwPreCosting" CssClass="hiddencol" AutoGenerateColumns="False" Width="500" runat="Server" TabIndex="14">
                                            <HeaderStyle CssClass="grd_head" />
                                            <RowStyle CssClass="grd_content" />
                                            <AlternatingRowStyle CssClass="grd_altcolrs" />
                                            <FooterStyle CssClass="grd_head" />
                                        </asp:GridView>
                                        <asp:Button ID="btnOpenPackingCost" OnClientClick="return fnPMCOpenClose(1);" CssClass="hiddencol" runat="Server" Text="I" Width="10" />
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:UpdatePanel ID="pnlPMC" runat="server" UpdateMode="conditional">
                                    <ContentTemplate>
                                        <asp:Panel runat="server" ID="pnlPackingMetrialCost" CssClass="precosting_popup">
                                            <table border="0" cellpadding="0" cellspacing="0" width="600" class="bor_table">
                                                <tr>
                                                    <td class="head">Packing Material Cost</td>
                                                </tr>
                                                <tr>
                                                    <td height="15"></td>
                                                </tr>
                                                <tr>
                                                    <td align="center">
                                                        <asp:GridView ID="gvwPackingMetrialCost" AutoGenerateColumns="False" Width="550" runat="Server">
                                                            <HeaderStyle CssClass="grd_head" />
                                                            <RowStyle CssClass="grd_content" />
                                                            <AlternatingRowStyle CssClass="grd_altcolrs" />
                                                            <FooterStyle CssClass="grd_head" />
                                                            <Columns>
                                                                <asp:BoundField DataField="BaseItemPartNumber" HeaderText="Packing Part Number">
                                                                    <ItemStyle HorizontalAlign="left"></ItemStyle>
                                                                </asp:BoundField>
                                                                <asp:BoundField DataField="BaseItemName" HeaderText="Packing Item Name">
                                                                    <ItemStyle HorizontalAlign="left"></ItemStyle>
                                                                </asp:BoundField>
                                                                <asp:BoundField DataField="PartNumber" HeaderText="Part Number">
                                                                    <ItemStyle HorizontalAlign="left"></ItemStyle>
                                                                </asp:BoundField>
                                                                <asp:BoundField DataField="ItemName" HeaderText="Item">
                                                                    <ItemStyle HorizontalAlign="left"></ItemStyle>
                                                                </asp:BoundField>
                                                                <asp:BoundField DataField="Quantity" HeaderText="Quantity">
                                                                    <ItemStyle HorizontalAlign="right"></ItemStyle>
                                                                </asp:BoundField>
                                                                <asp:BoundField DataField="Rate" HeaderText="Rate">
                                                                    <ItemStyle HorizontalAlign="right"></ItemStyle>
                                                                </asp:BoundField>
                                                                <asp:BoundField DataField="PackingCost" HeaderText="Packing Cost">
                                                                    <ItemStyle HorizontalAlign="right"></ItemStyle>
                                                                </asp:BoundField>
                                                                <asp:BoundField DataField="SourceTypeName" HeaderText="Source Type">
                                                                    <ItemStyle HorizontalAlign="left"></ItemStyle>
                                                                </asp:BoundField>
                                                                <asp:BoundField DataField="SourceNo" HeaderText="Source No">
                                                                    <ItemStyle HorizontalAlign="left"></ItemStyle>
                                                                </asp:BoundField>
                                                                <asp:BoundField DataField="SourceDate" HeaderText="Source Date">
                                                                    <ItemStyle HorizontalAlign="left"></ItemStyle>
                                                                </asp:BoundField>
                                                            </Columns>
                                                        </asp:GridView>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td height="15"></td>
                                                </tr>
                                                <tr>
                                                    <td align="center">
                                                        <asp:Button ID="btnPMCClose" CssClass="btn" OnClientClick="return fnPMCOpenClose(2);" runat="Server" Text="Close" /></td>
                                                </tr>
                                                <tr>
                                                    <td height="10"></td>
                                                </tr>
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
                                <asp:UpdatePanel ID="pnlRMC" runat="server" UpdateMode="conditional">
                                    <ContentTemplate>
                                        <asp:Panel runat="server" ID="pnlRawMetrialCost" CssClass="precosting_popup">
                                            <table border="0" cellpadding="0" cellspacing="0" width="600" align="center" class="bor_table">
                                                <tr>
                                                    <td class="head">Raw Material Cost</td>
                                                </tr>
                                                <tr>
                                                    <td height="20"></td>
                                                </tr>
                                                <tr>
                                                    <td align="center">
                                                        <asp:GridView ID="gvwRawMetrialCost" AutoGenerateColumns="False" Width="550" runat="Server">
                                                            <HeaderStyle CssClass="grd_head" />
                                                            <RowStyle CssClass="grd_content" />
                                                            <AlternatingRowStyle CssClass="grd_altcolrs" />
                                                            <FooterStyle CssClass="grd_head" />
                                                            <Columns>
                                                                <asp:BoundField DataField="ID" HeaderText="ID">
                                                                    <HeaderStyle CssClass="hiddencol"></HeaderStyle>
                                                                    <ItemStyle HorizontalAlign="left" Width="100" CssClass="hiddencol"></ItemStyle>
                                                                    <FooterStyle CssClass="hiddencol"></FooterStyle>
                                                                </asp:BoundField>
                                                                <asp:BoundField DataField="PartNumber" HeaderText="Part Number">
                                                                    <ItemStyle HorizontalAlign="left" Width="100"></ItemStyle>
                                                                </asp:BoundField>
                                                                <asp:BoundField DataField="ItemName" HeaderText="Item">
                                                                    <ItemStyle HorizontalAlign="left" Width="140"></ItemStyle>
                                                                </asp:BoundField>
                                                                <asp:BoundField DataField="SPGravity" HeaderText="SP.Gravity">
                                                                    <ItemStyle HorizontalAlign="right" Width="50"></ItemStyle>
                                                                </asp:BoundField>
                                                                <asp:BoundField DataField="Trans_Quantity" HeaderText="Quantity">
                                                                    <ItemStyle HorizontalAlign="right" Width="50"></ItemStyle>
                                                                </asp:BoundField>
                                                                <asp:TemplateField HeaderText="Rate">
                                                                    <ItemTemplate>
                                                                        <asp:TextBox ID="txtRate" runat="server" CssClass="txtbox" Width="75" onblur="fnOnBlur(this)" onkeypress="return PrecessKeyDecimal(this,event)" Text='<%# Eval("Trans_Rate") %>'>
    TabIndex="0" MaxLength="9"></asp:TextBox>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                                <asp:BoundField DataField="Trans_Rate" HeaderText="Rate">
                                                                    <ItemStyle HorizontalAlign="right" Width="50"></ItemStyle>
                                                                </asp:BoundField>
                                                                <asp:BoundField DataField="RawMaterialCost" HeaderText="Raw Material Cost">
                                                                    <ItemStyle HorizontalAlign="right" Width="110"></ItemStyle>
                                                                </asp:BoundField>
                                                                <asp:BoundField DataField="SourceTypeName" HeaderText="Source Type">
                                                                    <ItemStyle HorizontalAlign="left"></ItemStyle>
                                                                </asp:BoundField>
                                                                <asp:BoundField DataField="SourceNo" HeaderText="Source No">
                                                                    <ItemStyle HorizontalAlign="left"></ItemStyle>
                                                                </asp:BoundField>
                                                                <asp:BoundField DataField="SourceDate" HeaderText="Source Date">
                                                                    <ItemStyle HorizontalAlign="left"></ItemStyle>
                                                                </asp:BoundField>
                                                            </Columns>
                                                        </asp:GridView>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td height="15"></td>
                                                </tr>
                                                <tr>
                                                    <td align="center">
                                                        <asp:Button ID="btnRMCClose" CssClass="btn" OnClientClick="return fnRMCOpenClose(2);" runat="Server" Text="Close" /></td>
                                                </tr>
                                                <tr>
                                                    <td height="10"></td>
                                                </tr>
                                            </table>
                                        </asp:Panel>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <table border="0" cellpadding="0" cellspacing="0" width="290" align="center" class="hiddencol" style="background-color: #D3E8FF">
                                    <tr>
                                        <td height="7" colspan="5"></td>
                                    </tr>
                                    <tr>
                                        <td width="10"></td>
                                        <td>
                                            <asp:UpdatePanel ID="uplApproved" runat="server" UpdateMode="Conditional">
                                                <ContentTemplate>
                                                    <asp:CheckBox ID="chkIsApproved" TabIndex="24" onclick="ApprovalChecked();" runat="server" CssClass="lblchkbox" Text="Is Approved?"></asp:CheckBox>
                                                </ContentTemplate>
                                            </asp:UpdatePanel>
                                        </td>
                                        <td class="lbl">Date</td>
                                        <td>
                                            <asp:UpdatePanel ID="uplApprovaldate" runat="server" UpdateMode="Conditional">
                                                <ContentTemplate>
                                                    <asp:TextBox ID="txtApprovaldate" TabIndex="25" runat="server" CssClass="txtbox_disable" Enabled="false" MaxLength="50"></asp:TextBox>&nbsp;
                                                    <div style="position: absolute" id="divAppDate" runat="server">
                                                        <button id="btnAppDate" disabled="disabled" class="btn" tabindex="26" type="reset" causesvalidation="false">...</button>
                                                    </div>
                                                </ContentTemplate>
                                            </asp:UpdatePanel>
                                        </td>
                                        <td width="10"></td>
                                    </tr>
                                    <tr>
                                        <td height="7" colspan="5"></td>
                                    </tr>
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
                    </tbody>
                </table>
                <usrctrl:Color ID="GridColor" runat="server"></usrctrl:Color>
            </ContentTemplate>
        </asp:UpdatePanel>
        <br />
    </div>
</asp:Content>
