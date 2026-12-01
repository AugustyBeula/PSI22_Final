<%@ Page Language="VB" AutoEventWireup="false" MasterPageFile="~/General/Transaction.master"
    CodeFile="RP_PurchaseOrderStatus.aspx.vb" Inherits="Reports_RP_PurchaseOrderStatus" 
     Title=" Purchase Order Status "%>

<%@ Register Assembly="CrystalDecisions.Web, Version=13.0.2000.0, Culture=neutral, PublicKeyToken=692fbea5521e1304"
    Namespace="CrystalDecisions.Web" TagPrefix="CR" %>
<%@ Register TagPrefix="usrctrl" TagName="SearchList" Src="~/Usr_Ctrl/UsrCtrl_SearchListVer2.ascx" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <script language='javascript' src="../js/RP_Date_RequestHandler.js" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar.js" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar-en.js" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar-setup.js" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar1.js" type="text/javascript"></script>

    <script language='javascript' src="../js/RP_DateCompare.js" type="text/javascript"></script>

    <script language='javascript' src="../js/ideavalidation.js" type="text/javascript"></script>
    
      <script language='javascript' src="../js/RP_PurchaseorderStatusVoucherno.js" type="text/javascript"></script>

    <script language='javascript' src="../js/RP_ReportSearch.js" type="text/javascript"></script>
   
    <br />
    <asp:ScriptManager ID="ScriptManager1" EnablePartialRendering="true" runat="server">
        <Services>
            <asp:ServiceReference Path="~/WebService/SearchList.asmx"></asp:ServiceReference>
        </Services>
    </asp:ScriptManager>
    <table border="0" cellpadding="0" cellspacing="0" width="820" class="bor_table" align="center">
        <tr>
            <td class="head">
                Purchase Order Status Report
            </td>
        </tr>
        <tr>
            <td height="20">
                <asp:HiddenField ID="hidCurrDt" runat="server" />
                <asp:HiddenField ID="hidSupplier" runat="server" />
                <asp:HiddenField ID="hidItem" runat="server" />
                <asp:HiddenField ID="hidPartNumber" runat="server" />
                <asp:HiddenField ID="hidItemId" runat="server" />
            </td>
        </tr>
        <tr>
            <td>
                <table border="0" cellpadding="0" cellspacing="0" width="820" align="center">
                    <tr>
                        <!--left-->
                        <td width="400" valign="top">
                            <table border="0" cellpadding="0" cellspacing="0" width="400">
                                <tr>
                                    <td class="lbl" width="80">
                                        PO No From
                                    </td>
                                    <td width="130">
                                        <asp:TextBox ID="txtPONoFrom" runat="server" onkeypress="if (isNaN( String.fromCharCode(event.keyCode) )) return false;" CssClass="txtbox" Width="100" TabIndex="1"></asp:TextBox>
                                    </td>
                                    <td class="lbl" width="50">
                                        To
                                    </td>
                                    <td width="140">
                                        <asp:TextBox ID="txtPOTo" runat="server" onkeypress="if (isNaN( String.fromCharCode(event.keyCode) )) return false;" CssClass="txtbox" Width="100" TabIndex="2"></asp:TextBox>
                                    </td>
                                </tr>
                                <tr>
                                    <td height="3" colspan="4">
                                    </td>
                                </tr>
                                <tr>
                                    <td class="lbl">
                                        Supplier
                                    </td>
                                    <td colspan="3">
                                        <usrctrl:SearchList ID="usrctrlSupplier" runat="server" MaxLength="50" UsrCtrlWidth="282"
                                            ListHeight="170" DelayTime="250" ItemSelectedJsFn="fnSupplierSelected();" WebServiceName="SearchList"
                                            WebFunctionName="GetSuppData" UsrCtrlListWidth="275" TabIndex="7"></usrctrl:SearchList>
                                    </td>
                                </tr>
                                <tr>
                                    <td height="1" colspan="4">
                                    </td>
                                </tr>
                                <tr>
                                    <td class="lbl">
                                        Part Number
                                    </td>
                                    <td colspan="3">
                                        <usrctrl:SearchList ID="usrctrlPartNumber" runat="server" MaxLength="50" UsrCtrlWidth="282"
                                            ListHeight="170" DelayTime="250" ItemSelectedJsFn="fnItemselectedPart();" WebServiceName="SearchList"
                                            WebFunctionName="GetItemData" UsrCtrlListWidth="275" TabIndex="12" ValidateJsFn="fnPartNumberValidate();">
                                        </usrctrl:SearchList>
                                    </td>
                                </tr>
                                <tr>
                                    <td height="2" colspan="4">
                                    </td>
                                </tr>
                                <tr>
                                    <td class="lbl">
                                        Bal Qty
                                    </td>
                                    <td colspan="3">
                                        <asp:DropDownList runat="server" ID="cboBalQty" CssClass="txtbox" TabIndex="14" Width="104">
                                            <asp:ListItem Value="0">All</asp:ListItem>
                                            <asp:ListItem Value="1">>0</asp:ListItem>
                                            <asp:ListItem Value="2">=0</asp:ListItem>
                                        </asp:DropDownList>
                                    </td>
                                </tr>
                            </table>
                        </td>
                        <!--right-->
                        <td width="400" valign="top">
                            <table border="0" cellpadding="0" cellspacing="0" width="550">
                                <tr>
                                    <td class="lbl" width="140">
                                        PO Date From
                                    </td>
                                    <td width="130">
                                        <input id="txtDateFrom" runat="server" borderwidth="1px" maxlength="50" width="90px"
                                            enabled="false" class="txtbox_date" type="text" readonly="readOnly" tabindex="3">&nbsp;
                                        <button id="btndtfrm" type="reset" causesvalidation="false" class="btn" tabindex="4">
                                                ...</button>
                                    </td>
                                    <td class="lbl" width="20">
                                        To
                                    </td>
                                    <td width="130">
                                        <input id="txtDateTo" runat="server" borderwidth="1px" maxlength="50" width="90px"
                                            enabled="false" class="txtbox_date" type="text" readonly="readOnly" tabindex="5">&nbsp;
                                        <button id="btndtto" type="reset" causesvalidation="false" class="btn" tabindex="6">
                                                ...</button>
                                    </td>
                                </tr>
                                <tr>
                                    <td height="4" colspan="4">
                                    </td>
                                </tr>
                                <tr>
                                    <td class="lbl" width="120">
                                        Due Date From
                                    </td>
                                    <td>
                                        <input name="text" type="text" class="txtbox_date" id="txtDueFrom" tabindex="8" maxlength="50"
                                            readonly="readOnly" width="90px" runat="server" borderwidth="1px" enabled="false" />&nbsp;
                                        <button id="btnDueFrom" type="reset" causesvalidation="false" class="btn" tabindex="9">
                                                ...</button>
                                    </td>
                                    <td class="lbl">
                                        To
                                    </td>
                                    <td>
                                        <input id="txtDueTo" runat="server" borderwidth="1px" maxlength="50" width="90px"
                                            enabled="false" class="txtbox_date" type="text" readonly="readOnly" tabindex="10">&nbsp;
                                        <button id="btnDueTo" type="reset" causesvalidation="false" class="btn" tabindex="11">
                                                ...</button>
                                    </td>
                                </tr>
                                <tr>
                                    <td height="3" colspan="4">
                                    </td>
                                </tr>
                                <tr>
                                    <td class="lbl">
                                        Item
                                    </td>
                                    <td colspan="3">
                                        <usrctrl:SearchList ID="usrctrlItem" runat="server" MaxLength="50" UsrCtrlWidth="255"
                                            ListHeight="170" DelayTime="250" ItemSelectedJsFn="fnItemselected();" WebServiceName="SearchList"
                                            WebFunctionName="UsrctrlItemName" UsrCtrlListWidth="275" TabIndex="13"></usrctrl:SearchList>
                                    </td>
                                </tr>
                                <tr>
                                    <td height="3" colspan="4">
                                    </td>
                                </tr>
                                <tr>
                                    <td class="lbl">
                                        PoStatus
                                    </td>
                                    <td>
                                        <asp:DropDownList ID="cboPoStatus" TabIndex="12" runat="server" CssClass="txtbox">
                                            <asp:ListItem Value="-1">All</asp:ListItem>
                                            <asp:ListItem Value="0" Text="Open"></asp:ListItem>
                                            <asp:ListItem Value="1" Text="Completed"></asp:ListItem>
                                            <asp:ListItem Value="2" Text="Cancelled"></asp:ListItem>
                                            <asp:ListItem Value="3" Text="ShortClosed"></asp:ListItem>
                                        </asp:DropDownList>
                                    </td>
                                </tr>
                                <tr>
                                    <td height="5" colspan="4">
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td height="15">
            </td>
        </tr>
        <tr>
            <td>
                <table border="0" cellpadding="0" cellspacing="0" width="300" align="center" class="bor_table">
                    <tr>
                        <td height="10" colspan="2">
                        </td>
                        <td width="1" bgcolor="#3c7eae">
                        </td>
                        <td colspan="2">
                        </td>
                    </tr>
                    <tr>
                        <td class="lbl">
                            Order By
                        </td>
                        <td>
                            <asp:DropDownList ID="cboOrderBy" runat="server" CssClass="txtbox" Width="75" TabIndex="15">
                                <asp:ListItem Text="No" Value="1"></asp:ListItem>
                                <asp:ListItem Text="Supplier" Value="2"></asp:ListItem>
                            </asp:DropDownList>
                        </td>
                        <td width="1" bgcolor="#3c7eae">
                        </td>
                        <td class="lbl">
                            Sort By
                        </td>
                        <td>
                            <asp:DropDownList ID="cboSortBy" runat="server" CssClass="txtbox" Width="75" TabIndex="16">
                                <asp:ListItem Text="Asc" Value="1"></asp:ListItem>
                                <asp:ListItem Text="Desc" Value="2"></asp:ListItem>
                            </asp:DropDownList>
                        </td>
                    </tr>
                    <tr>
                        <td height="10" colspan="2">
                        </td>
                        <td width="1" bgcolor="#3c7eae">
                        </td>
                        <td colspan="2">
                        </td>
                        <td>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td height="15">
            </td>
        </tr>
        <tr>
            <td>
                <table border="0" cellpadding="0" cellspacing="0" width="120" align="center">
                    <tr>
                        <td>
                            <asp:Button runat="server" ID="btnSearch" CssClass="btn" Text="Search" Width="55"
                                TabIndex="17" OnClientClick="return fntxtVnoSelected();"></asp:Button>
                        </td>
                        <td>
                            <asp:Button runat="server" ID="btnClear" CssClass="btn" Text="Clear" Width="55" TabIndex="18">
                            </asp:Button>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td height="15">
            </td>
        </tr>
        <tr>
            <td align="center">
                <asp:Label runat="server" ID="lblErrMsg" CssClass="error_msg"></asp:Label>
            </td>
        </tr>
        <tr>
            <td>
                <table border="0" cellpadding="0" cellspacing="0" width="853">
                    <tr>
                        <td>
                            <CR:CrystalReportViewer ID="PurchaseOrderStatus" runat="server" AutoDataBind="true"
                                 HasSearchButton="False" HasToggleGroupTreeButton="False"
                                CssFilename="../css/stylz_rept.css" ToolPanelView ="None"></CR:CrystalReportViewer>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td height="20" colspan="4">
            </td>
        </tr>
    </table>
    <br />
</asp:Content>
