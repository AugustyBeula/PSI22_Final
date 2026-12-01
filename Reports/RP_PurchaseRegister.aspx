<%@ Page Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false"
    CodeFile="RP_PurchaseRegister.aspx.vb" Inherits="Reports_RP_PurchaseRegister"
    Title="Purchase Register" %>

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
    
    <script language='javascript' src="../js/RP_PurchaseRegisterVoucherno.js" type="text/javascript"></script>

    <script language='javascript' src="../js/RP_ReportSearch.js" type="text/javascript"></script>

    
    <br />
    <asp:ScriptManager ID="ScriptManager1" EnablePartialRendering="true" runat="server">
        <Services>
            <asp:ServiceReference Path="~/WebService/SearchList.asmx"></asp:ServiceReference>
        </Services>
    </asp:ScriptManager>
    <table border="0" cellpadding="0" cellspacing="0" width="853" align="center" class="bor_table">
        <tr>
            <td class="head">
                Purchase Register Report
            </td>
        </tr>
        <tr>
            <td height="20">
                <asp:HiddenField ID="hidCurrDt" runat="server" />
                <asp:HiddenField ID="hidItemId" runat="server" />
                <asp:HiddenField ID="hiditem" runat="server" />
                <asp:HiddenField ID="hidPartNumber" runat="server" />
                <asp:HiddenField ID="hidSupplier" runat="server" />
            </td>
        </tr>
        <tr>
            <td>
                <table border="0" cellpadding="0" cellspacing="0" width="853">
                    <tr>
                        <!--left-->
                        <td width="427" valign="top">
                            <table border="0" cellpadding="0" cellspacing="0" width="427">
                                <tr>
                                    <td class="lbl">
                                        Date From
                                    </td>
                                    <td>
                                        <input id="txtDateFrom" runat="server" width="90px" maxlength="50" readonly="readonly"
                                            borderwidth="1px" class="txtbox_date" type="text" tabindex="1" />&nbsp;
                                        <button id="btndtfrm" type="reset" causesvalidation="false" class="btn" tabindex="2">
                                                ...</button>
                                    </td>
                                    <td class="lbl">
                                        To
                                    </td>
                                    <td>
                                        <input id="txtDateTo" runat="server" width="90px" maxlength="50" readonly="readonly"
                                            borderwidth="1px" class="txtbox_date" type="text" tabindex="3" />&nbsp;
                                        <button id="btnreqdt" type="reset" causesvalidation="false" class="btn" tabindex="4">
                                                ...</button>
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
                                        <usrctrl:SearchList ID="usrctrlSupplier" runat="server" MaxLength="50" UsrCtrlWidth="280"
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
                                        <usrctrl:SearchList ID="usrctrlPartNumber" runat="server" MaxLength="50" UsrCtrlWidth="280"
                                            ListHeight="170" DelayTime="250" ItemSelectedJsFn="fnItemselectedPartNumber();"
                                            WebServiceName="SearchList" WebFunctionName="GetItemData" UsrCtrlListWidth="275"
                                            TabIndex="10" ValidateJsFn="fnPartNumberValidate();"></usrctrl:SearchList>
                                    </td>
                                </tr>
                                <tr>
                                    <td height="2" colspan="4">
                                    </td>
                                </tr>
                                <tr>
                                    <td class="lbl">
                                        Stock Point
                                    </td>
                                    <td colspan="3">
                                        <asp:DropDownList ID="cboStockPoint" runat="server" CssClass="txtbox" TabIndex="12"
                                            Width="284">
                                        </asp:DropDownList>
                                    </td>
                                </tr>
                                <tr>
                                    <td height="5" colspan="4">
                                    </td>
                                </tr>
                                <tr>
                                    <td class="lbl">
                                        Type
                                    </td>
                                    <td style="height: 19px">
                                        <asp:DropDownList ID="cboType" runat="server" CssClass="txtbox" TabIndex="15" Width="105">
                                            <asp:ListItem Text="Select" Value="0"></asp:ListItem>
                                            <asp:ListItem Text="Cash" Value="1"></asp:ListItem>
                                            <asp:ListItem Text="Credit" Value="2"></asp:ListItem>
                                        </asp:DropDownList>
                                    </td>
                                </tr>
                            </table>
                        </td>
                        <!--End Left-->
                        <!--right-->
                        <td width="426" valign="top">
                            <table border="0" cellpadding="0" cellspacing="0" width="426">
                                <tr>
                                    <td class="lbl" width="100">
                                        V.No From
                                    </td>
                                    <td width="110">
                                        <asp:TextBox runat="server" ID="txtVoucherFrom" onkeypress="if (isNaN( String.fromCharCode(event.keyCode) )) return false;"
                                            CssClass="txtbox" TabIndex="5" Width="127"></asp:TextBox>
                                    </td>
                                    <td class="lbl" width="60">
                                        V.No To
                                    </td>
                                    <td width="146">
                                        <asp:TextBox runat="server" ID="txtVoucherTo" onkeypress="if (isNaN( String.fromCharCode(event.keyCode) )) return false;"
                                            CssClass="txtbox" TabIndex="6" Width="113"></asp:TextBox>
                                    </td>
                                </tr>
                                <tr>
                                    <td height="3" colspan="4">
                                    </td>
                                </tr>
                                <tr>
                                    <td class="lbl">
                                        Ref.No
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtSuppRefNo" runat="server" CssClass="txtbox" TabIndex="8" Width="127"></asp:TextBox>
                                    </td>
                                    <td class="lbl">
                                        Tax
                                    </td>
                                    <td>
                                        <asp:DropDownList ID="cboVat" runat="server" CssClass="txtbox" Width="117" TabIndex="9">
                                            <asp:ListItem Value="-1">Select</asp:ListItem>
                                            <asp:ListItem Value="1">VAT</asp:ListItem>
                                            <asp:ListItem Value="0">TAX</asp:ListItem>
                                        </asp:DropDownList>
                                    </td>
                                </tr>
                                <tr>
                                    <td height="2" colspan="4">
                                    </td>
                                </tr>
                                <tr>
                                    <td class="lbl">
                                        Item
                                    </td>
                                    <td colspan="3">
                                        <asp:TextBox ID="txtItem" CssClass="txtbox" Width="280" runat="server" Enabled="False"></asp:TextBox>
                                    </td>
                                </tr>
                                <tr>
                                    <td height="2" colspan="4">
                                    </td>
                                </tr>
                                <tr>
                                    <td class="lbl">
                                        V.Type
                                    </td>
                                    <td>
                                        <asp:DropDownList ID="cboVType" runat="server" CssClass="txtbox" onchange="fnsplock();"
                                            TabIndex="13" Width="131">
                                            <asp:ListItem Text="Purchase Bill" Value="1"></asp:ListItem>
                                            <asp:ListItem Text="Purchase Receipt" Value="2"></asp:ListItem>
                                        </asp:DropDownList>
                                    </td>
                                    <td class="lbl">
                                        <asp:Label ID="PurVoucherType" runat="server" Text="Pur Type"></asp:Label>
                                    </td>
                                    <td>
                                        <asp:DropDownList ID="cboE1voucher" CssClass="txtbox" Width="117" runat="server"
                                            TabIndex="14">
                                            <asp:ListItem Text="Default" Value="1"></asp:ListItem>
                                            <asp:ListItem Text="E1 Purchase" Value="2"></asp:ListItem>
                                        </asp:DropDownList>
                                    </td>
                                </tr>
                            </table>
                        </td>
                        <!--end right-->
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
                <table border="0" cellpadding="0" cellspacing="0" width="255" align="center" class="bor_table">
                    <tr>
                        <td colspan="2" height="10">
                        </td>
                        <td width="1" bgcolor="#3c7eae">
                        </td>
                        <td>
                        </td>
                    </tr>
                    <tr>
                        <td class="lbl">
                            Order By
                        </td>
                        <td>
                            <asp:DropDownList ID="cboOrderBy" runat="server" CssClass="txtbox" TabIndex="15"
                                Width="110">
                                <asp:ListItem Value="1">Voucher No</asp:ListItem>
                                <asp:ListItem Value="2">Voucher Date</asp:ListItem>
                                <asp:ListItem Value="3">Supplier</asp:ListItem>
                            </asp:DropDownList>
                        </td>
                        <td width="1" bgcolor="#3c7eae">
                        </td>
                        <td>
                            <asp:CheckBox ID="chkIsDetailed" runat="server" onClick="fnchkDetail();" CssClass="lbl_chk"
                                Text="Detailed" TabIndex="16" />
                        </td>
                    </tr>
                    <tr>
                        <td colspan="2" height="10">
                        </td>
                        <td width="1" bgcolor="#3c7eae">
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
                            <asp:Button ID="btnSearch" runat="server" CssClass="btn" OnClientClick="return fntxtVnoSelected();"
                                Text="Search" Width="55" TabIndex="17"></asp:Button>
                        </td>
                        <td>
                            <asp:Button runat="server" CssClass="btn" ID="btnClear" Text="Clear" UseSubmitBehavior="False"
                                Width="55" TabIndex="18"></asp:Button>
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
                <asp:Label ID="lblErrMsg" runat="server" CssClass="error_msg"></asp:Label>
            </td>
        </tr>
        <tr>
            <td>
                <table border="0" cellpadding="0" cellspacing="0" width="853">
                    <tr>
                        <td width="20">
                        </td>
                        <td>
                            <CR:CrystalReportViewer ID="PurchaseRegister" runat="server" AutoDataBind="true"
                                 HasSearchButton="False" HasToggleGroupTreeButton="False"
                                CssFilename="../css/stylz_rept.css" EnableDrillDown="False" ToolPanelView ="None"></CR:CrystalReportViewer>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td height="20">
            </td>
        </tr>
    </table>
    <br />
</asp:Content>
