<%@ Page Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false" CodeFile="TN_CustomerItemRate.aspx.vb" Inherits="Maintenance_TN_CustomerItemRate" Title="CustomerItemRate" %>

<%@ Register TagPrefix="usrctrl" TagName="GRID" Src="~/Usr_Ctrl/IdeaGrid_Stock.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="AMDVC" Src="~/Usr_Ctrl/usrctrl_GENAMDVC_RightsVer2.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="SearchList" Src="~/Usr_Ctrl/UsrCtrl_SearchListVer2.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="Color" Src="~/Usr_Ctrl/FocusColoring.ascx" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script language='javascript' src="../js/calendar.js" type="text/javascript"></script>
    <script language='javascript' src="../js/calendar-en.js" type="text/javascript"></script>
    <script language='javascript' src="../js/calendar-setup.js" type="text/javascript"></script>
    <script language='javascript' src="../js/UsrCtrl.js" type="text/javascript"></script>
    <script language='javascript' src="../js/CustRate.js?v=1.2" type="text/javascript"></script>
    <br />
    <div>
        <asp:ScriptManager ID="ScriptManager1" runat="server">
            <Services>
                <asp:ServiceReference Path="~/webservice/CustRateService.asmx"></asp:ServiceReference>
                <asp:ServiceReference Path="~/webservice/SearchList.asmx" />
            </Services>
        </asp:ScriptManager>
        <asp:UpdatePanel ID="UpdatePanelSecond" runat="server" UpdateMode="Conditional" ChildrenAsTriggers="false">
            <ContentTemplate>
                <table border="0" cellpadding="0" cellspacing="0" width="800" align="center" class="bor_table">
                    <tr>
                        <td class="head">Customer Item Rate</td>
                    </tr>
                    <tr>
                        <td height="20">
                            <asp:HiddenField ID="hid_GridFormat" runat="server"></asp:HiddenField>
                            <asp:HiddenField ID="hid_Year" runat="server"></asp:HiddenField>
                            <asp:HiddenField ID="hid_Date" runat="server"></asp:HiddenField>
                            <asp:HiddenField ID="hid_id" runat="server"></asp:HiddenField>
                            <asp:HiddenField ID="hid_CustomerID" runat="server"></asp:HiddenField>
                            <asp:HiddenField ID="hid_CustomerChange" runat="server"></asp:HiddenField>
                            <asp:HiddenField ID="hid_SessionClear" runat="server"></asp:HiddenField>
                            <asp:HiddenField ID="hid_GridFill" runat="server"></asp:HiddenField>
                               <asp:HiddenField ID="hidGID" runat="Server"></asp:HiddenField>

                        </td>
                    </tr>
                    <tr>
                        <td>
                            <table border="0" cellpadding="0" cellspacing="0" width="800">
                                <tr>
                                    <!--left-->
                                    <td width="400" valign="top">
                                        <table border="0" cellspacing="0" cellpadding="0" width="400">
                                            <tr>
                                                <td class="lbl" width="70">Date</td>
                                                <td>
                                                    <asp:UpdatePanel ID="UpdatePaneldate" runat="server" UpdateMode="Conditional">
                                                        <ContentTemplate>
                                                            <table>
                                                                <tr>
                                                                    <td>
                                                                        <asp:TextBox ID="txtDate" TabIndex="1" runat="server" CssClass="txtbox_disable" BorderWidth="1px" Enabled="false" MaxLength="50"></asp:TextBox>&nbsp;</td>
                                                                    <td style="padding-bottom: 20px;">
                                                                        <div style="position: absolute" id="divdt" runat="server">
                                                                            <button id="btnDate" class="btn" tabindex="2" type="reset" causesvalidation="false">...</button></div>
                                                                    </td>
                                                                </tr>
                                                            </table>
                                                        </ContentTemplate>
                                                    </asp:UpdatePanel>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td height="5" colspan="2"></td>
                                            </tr>
                                            <tr>
                                                <td class="lbl" width="70">Customer</td>
                                                <td>
                                                    <asp:UpdatePanel ID="pnlCust" runat="server" UpdateMode="conditional">
                                                        <ContentTemplate>
                                                            <table border="0" cellpadding="0" cellspacing="0" width="330">
                                                                <tr>
                                                                    <td width="263">
                                                                        <usrctrl:SearchList ID="usrctrlCustomer" UsrCtrlListWidth="450" runat="server" UsrCtrlWidth="255" MaxLength="50" ListHeight="170" DelayTime="250" ItemSelectedJsFn="fnCustomerselected();" WebFunctionName="GetCustData" WebServiceName="CustRateService" TabIndex="2"></usrctrl:SearchList>
                                                                    </td>
                                                                    <td>
                                                                        <asp:Button ID="btnSearch" runat="server" CssClass="btn" OnClientClick="fnCustomerSearch(1);" Text="..." TabIndex="0"></asp:Button></td>
                                                                    <td>
                                                                        <asp:Button ID="btnNew" runat="server" CssClass="btn" OnClientClick="fnCustomerSearch(2);" Text="New" TabIndex="0"></asp:Button></td>
                                                                </tr>
                                                            </table>
                                                        </ContentTemplate>
                                                    </asp:UpdatePanel>
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                    <!--end left-->
                                    <!--right-->
                                    <td width="400" valign="top">
                                        <table border="0" cellpadding="0" cellspacing="0" width="400">
                                            <tr>
                                                <td colspan="2" height="25">&nbsp;</td>
                                            </tr>
                                            <tr>
                                                <td height="5" colspan="2"></td>
                                            </tr>
                                            <tr>
                                                <td class="lbl" width="100">Branch</td>
                                                <td width="200">
                                                    <asp:DropDownList ID="cboBranch" TabIndex="3" runat="server" CssClass="txtbox" Width="195"></asp:DropDownList></td>
                                                <td width="100">
                                                    <asp:Button ID="btnLoadList" TabIndex="4" runat="server" CssClass="btn" Text="Load All" OnClientClick="return fnLoadall();" Width="70"></asp:Button></td>
                                            </tr>
                                        </table>
                                    </td>
                                    <!--end right-->
                                </tr>
                            </table>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <table border="0" cellpadding="0" cellspacing="0" width="800">
                                <tr>
                                    <td align="center">
                                        <asp:UpdatePanel ID="pnlErrorLbl" runat="server" UpdateMode="conditional">
                                            <ContentTemplate>
                                                <asp:Label ID="lblGridError" runat="server" CssClass="error_msg"></asp:Label>
                                            </ContentTemplate>
                                        </asp:UpdatePanel>
                                    </td>
                                </tr>
                                <tr>
                                    <td height="15"></td>
                                </tr>
                                <tr>
                                    <td align="center">
                                        <usrctrl:GRID ID="THIRDLEVEL" runat="server"></usrctrl:GRID>
                                    </td>
                                </tr>
                                <tr>
                                    <td height="20"></td>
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
                                                                <asp:HiddenField ID="hidStockFlag" runat="Server" Value="0"></asp:HiddenField>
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
                                        <asp:UpdatePanel ID="UpdatePanelCtrl" runat="server" UpdateMode="conditional">
                                            <ContentTemplate>
                                                <usrctrl:AMDVC ID="AMDVC" runat="server"></usrctrl:AMDVC>
                                            </ContentTemplate>
                                        </asp:UpdatePanel>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                </table>
            </ContentTemplate>
        </asp:UpdatePanel>
        <usrctrl:Color ID="GridColor" runat="server"></usrctrl:Color>
    </div>
    <br />
</asp:Content>
