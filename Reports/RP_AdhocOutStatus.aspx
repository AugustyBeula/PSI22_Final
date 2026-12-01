<%@ Page Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false"
    CodeFile="RP_AdhocOutStatus.aspx.vb" Inherits="Reports_RP_AdhocOutStatus" Title="Adhoc Receivable Status" %>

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

    <script language='javascript' src="../js/RP_AdhocStockReceivableStatus.js" type="text/javascript"></script>

    <br />
    <asp:ScriptManager ID="ScriptManager1" EnablePartialRendering="true" runat="server">
        <Services>
            <asp:ServiceReference Path="~/WebService/SearchList.asmx"></asp:ServiceReference>
        </Services>
    </asp:ScriptManager>
    <table border="0" cellpadding="0" cellspacing="0" width="853" align="center" class="bor_table">
        <tr>
            <td class="head">
                Adhoc Receivable Status
            </td>
        </tr>
        <tr>
            <td height="20">
                <asp:HiddenField ID="hidCurrDt" runat="server" />
                <asp:HiddenField ID="hidSupplier" runat="server" />
                <asp:HiddenField ID="hidItem" runat="server" />
                <asp:HiddenField ID="hidPartNumber" runat="server" />
                <asp:HiddenField ID="hidItemId" runat="server" />
                <asp:HiddenField ID="hidGenChange" runat="server" />
            </td>
        </tr>
        <tr>
            <td>
                <table border="0" cellpadding="0" cellspacing="0" width="853" align="center">
                    <tr>
                        <!--left-->
                        <td width="426" valign="top">
                            <table border="0" cellpadding="0" cellspacing="0" width="426">
                                <tr>
                                    <td class="lbl">
                                        Date From
                                    </td>
                                    <td>
                                        <input id="txtDateFrom" runat="server" borderwidth="1px" maxlength="50" width="90px"
                                            enabled="false" class="txtbox_date" type="text" readonly="readOnly" tabindex="1">&nbsp;
                                        <button id="btndtfrm" type="reset" causesvalidation="false" class="btn" tabindex="2">
                                                ...</button>
                                    </td>
                                    <td class="lbl">
                                        To
                                    </td>
                                    <td>
                                        <input id="txtDateTo" runat="server" borderwidth="1px" maxlength="50" width="90px"
                                            enabled="false" class="txtbox_date" type="text" readonly="readOnly" tabindex="3">&nbsp;
                                        <button id="btndtto" type="reset" causesvalidation="false" class="btn" tabindex="4">
                                                ...</button>
                                    </td>
                                </tr>
                                <tr>
                                    <td height="5" colspan="4">
                                    </td>
                                </tr>
                                <tr>
                                    <td class="lbl">
                                        Due Date From
                                    </td>
                                    <td>
                                        <input name="text" type="text" class="txtbox_date" id="txtDueFrom" tabindex="7" maxlength="50"
                                            readonly="readOnly" width="90px" runat="server" borderwidth="1px" enabled="false" />&nbsp;
                                        <button id="btnDueFrom" type="reset" causesvalidation="false" class="btn" tabindex="8">
                                                ...</button>
                                    </td>
                                    <td class="lbl">
                                        To
                                    </td>
                                    <td>
                                        <input id="txtDueTo" runat="server" borderwidth="1px" maxlength="50" width="90px"
                                            enabled="false" class="txtbox_date" type="text" readonly="readOnly" tabindex="9">&nbsp;
                                        <button id="btnDueTo" type="reset" causesvalidation="false" class="btn" tabindex="10">
                                                ...</button>
                                    </td>
                                </tr>
                                <tr>
                                    <td height="5" colspan="4">
                                    </td>
                                </tr>
                                <tr>
                                    <td class="lbl">
                                        Deliverd To
                                    </td>
                                    <td colspan="3">
                                        <asp:DropDownList ID="cboReceivedFrom" runat="server" CssClass="txtbox" onchange="fnSuCuExe(2);"
                                            Width="275" TabIndex="12">
                                            <asp:ListItem Value="0">Select</asp:ListItem>
                                            <asp:ListItem Value="1">Supplier</asp:ListItem>
                                            <asp:ListItem Value="2">Customer</asp:ListItem>
                                            <asp:ListItem Value="3">Executive</asp:ListItem>
                                            <asp:ListItem Value="4">Others</asp:ListItem>
                                        </asp:DropDownList>
                                    </td>
                                </tr>
                                <tr>
                                    <td height="5" colspan="4">
                                    </td>
                                </tr>
                                <tr>
                                    <td class="lbl">
                                        Part Number
                                    </td>
                                    <td colspan="3">
                                        <usrctrl:SearchList ID="usrctrlPartNumber" runat="server" MaxLength="50" UsrCtrlWidth="271"
                                            ListHeight="170" DelayTime="250" ItemSelectedJsFn="fnItemselectedPart();" WebServiceName="SearchList"
                                            WebFunctionName="GetNonServiceItemData" UsrCtrlListWidth="275" TabIndex="15"
                                            ValidateJsFn="fnPartNumberValidate();"></usrctrl:SearchList>
                                    </td>
                                </tr>
                            </table>
                        </td>
                        <!--end Left-->
                        <!--right-->
                        <td width="427" valign="top">
                            <table border="0" cellpadding="0" cellspacing="0" width="427">
                                <tr>
                                    <td class="lbl" width="100">
                                        No From
                                    </td>
                                    <td width="110">
                                        <asp:TextBox ID="txtNoFrom" runat="server" CssClass="txtbox" Width="100" TabIndex="5" onkeypress="if (isNaN( String.fromCharCode(event.keyCode) )) return false;"></asp:TextBox>
                                    </td>
                                    <td class="lbl" width="50">
                                        To
                                    </td>
                                    <td width="167">
                                        <asp:TextBox ID="txtTo" runat="server" CssClass="txtbox" Width="100" TabIndex="6" onkeypress="if (isNaN( String.fromCharCode(event.keyCode) )) return false;"></asp:TextBox>
                                    </td>
                                </tr>
                                <tr>
                                    <td height="5" colspan="4">
                                    </td>
                                </tr>
                                <tr>
                                    <td class="lbl">
                                        Bal Qty
                                    </td>
                                    <td colspan="3">
                                        <asp:DropDownList runat="server" ID="cboBalQty" CssClass="txtbox" TabIndex="11" Width="104">
                                            <asp:ListItem Value="0">All</asp:ListItem>
                                            <asp:ListItem Value="1">>0</asp:ListItem>
                                            <asp:ListItem Value="2">=0</asp:ListItem>
                                        </asp:DropDownList>
                                    </td>
                                </tr>
                                <tr>
                                    <td height="5" colspan="4">
                                    </td>
                                </tr>
                                
                                     <tr>
                                                <td class="lbl">
                                                    Name
                                                </td>
                                                <td colspan="3" width="400">
                                                    <table border="0" cellpadding="0" cellspacing="0" style="width: 319px">
                                                        <tr>
                                                            <td>
                                                                <asp:TextBox ID="txtName" TabIndex="13" runat="server" CssClass="txtbox" Width="308"
                                                                    MaxLength="50"></asp:TextBox><usrctrl:SearchList ID="usrctrlSupplier" TabIndex="13" runat="server" WebServiceName="SearchList"
                                                                        WebFunctionName="GetSupCusExeData" ItemSelectedJsFn="fnSupplierSelected();" ValidateJsFn="fnSuCuExe(1);"  MaxLength="50" 
                                                                        DelayTime="250" ListHeight="170" UsrCtrlWidth="308" UsrCtrlListWidth="288">
                                                                </usrctrl:SearchList>
                                                            </td>
                                                            <td width="25">
                                                                <input id="btnname" class="btn" tabindex="14" onclick="fnNameSearch();" type="button"
                                                                    value="..." runat="server" />
                                                            </td>
                                                            <td width="37">
                                                               <%-- <input id="btnNew" class="btn" tabindex="0" onclick="fnSupplierSearch(2);" type="button"
                                                                    value="New" runat="server" />--%>
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </td>
                                            </tr>
                                
                                
                                
                                
                                
                                
                             <%--   <td colspan="3" width="300">
                                     <table cellspacing="0" cellpadding="0" width="285" border="0">
                                 <tbody>
                                <tr>
                                    <td class="lbl">
                                        Name
                                    </td>
                                    
                                                                     <td width="285">
                                        <asp:TextBox ID="txtName" runat="server" CssClass="txtbox" TabIndex="13" Width="263"></asp:TextBox>
                                        <usrctrl:SearchList ID="usrctrlSupplier" TabIndex="13" runat="server" WebServiceName="SearchList"
                                            WebFunctionName="GetSupCusExeData" ItemSelectedJsFn="fnSupplierSelected();" DelayTime="250"
                                            ListHeight="170" MaxLength="50" UsrCtrlWidth="263" ValidateJsFn="fnSuCuExe(1);">
                                        </usrctrl:SearchList>
                                        
                                        <input id="btnname" class="btn" onclick="fnNameSearch();" type="button" value="..." tabIndex="14"
                                            runat="server"/></td>
                                    </tr>
                                    </tbody>
                                    </table>
                                    </td>--%>
                                   <%-- <td width="25">
                                        
                                    </td>
                                </tr>--%>
                                <tr>
                                    <td height="1" colspan="4">
                                    </td>
                                </tr>
                                <tr>
                                    <td class="lbl">
                                        Item
                                    </td>
                                    <td colspan="3">
                                        <usrctrl:SearchList ID="usrctrlItem" runat="server" MaxLength="50" UsrCtrlWidth="263"
                                            ListHeight="170" DelayTime="250" ItemSelectedJsFn="fnItemselected();" WebServiceName="SearchList"
                                            WebFunctionName="GetUsrCtrlItemName" UsrCtrlListWidth="263" TabIndex="16" ValidateJsFn="fnItemValidate();"></usrctrl:SearchList>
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
                <table border="0" cellpadding="0" cellspacing="0" width="150" align="center" class="bor_table">
                    <tr>
                        <td height="10" colspan="2">
                        </td>
                    </tr>
                    <tr>
                        <td class="lbl">
                            Order By
                        </td>
                        <td>
                            <asp:DropDownList ID="cboOrderBy" runat="server" CssClass="txtbox" Width="75" TabIndex="17">
                                <asp:ListItem Text="No" Value="1"></asp:ListItem>
                                <asp:ListItem Text="Date" Value="2"></asp:ListItem>
                            </asp:DropDownList>
                        </td>
                    </tr>
                    <tr>
                        <td height="10" colspan="2">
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
                                TabIndex="18" OnClientClick="return fnValidate();"></asp:Button>
                        </td>
                        <td>
                            <asp:Button runat="server" ID="btnClear" CssClass="btn" Text="Clear" Width="55" TabIndex="19">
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
                <table border="0" cellpadding="0" cellspacing="0">
                    <tr>
                        <td>
                            <CR:CrystalReportViewer ID="AdhocOutStatus" runat="server" AutoDataBind="true" 
                                HasSearchButton="False" HasToggleGroupTreeButton="False" ToolPanelView="None"  ></CR:CrystalReportViewer>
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
