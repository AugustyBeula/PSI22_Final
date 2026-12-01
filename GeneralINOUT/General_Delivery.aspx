<%@ Page Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false" CodeFile="General_Delivery.aspx.vb" Inherits="General_InOut_General_Delivery" Title="General Delivery" %>

<%@ Register TagPrefix="usrctrl" TagName="GRID" Src="~/Usr_Ctrl/IdeaGrid_GeneralInwardDelivery.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="AMDVC" Src="~/Usr_Ctrl/usrctrl_GENAMDVC_RightsVer2.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="SearchList" Src="~/Usr_Ctrl/UsrCtrl_SearchListVer2.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="Color" Src="~/Usr_Ctrl/FocusColoring.ascx" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script language='javascript' src="../js/calendar.js" type="text/javascript"></script>
    <script language='javascript' src="../js/calendar-en.js" type="text/javascript"></script>
    <script language='javascript' src="../js/calendar-setup.js" type="text/javascript"></script>
    <script language='javascript' src="../js/UsrCtrl.js" type="text/javascript"></script>
    <script language='javascript' src="../js/GDelivery.js?v=1.3" type="text/javascript"></script>
    <br />
    <div>
        <asp:ScriptManager ID="ScriptManager1" EnablePartialRendering="true" runat="server">
            <Services>
                <asp:ServiceReference Path="~/WebService/GeneralDeliveryService.asmx"></asp:ServiceReference>
                <asp:ServiceReference Path="~/WebService/SearchList.asmx"></asp:ServiceReference>
            </Services>
        </asp:ScriptManager>
        <asp:UpdatePanel ID="UpdatePanelSecond" runat="server" UpdateMode="Conditional" ChildrenAsTriggers="false">
            <ContentTemplate>
                <table class="bor_table" cellspacing="0" cellpadding="0" width="853" align="center" border="0">
                    <tbody>
                        <tr>
                            <td class="head">General Delivery</td>
                        </tr>
                        <tr>
                            <td style="height: 20px">
                                <asp:HiddenField ID="hid_GridFormat" runat="server"></asp:HiddenField>
                                <asp:HiddenField ID="hid_Year" runat="server"></asp:HiddenField>
                                <asp:HiddenField ID="hid_Date" runat="server"></asp:HiddenField>
                                <asp:HiddenField ID="hid_ID" runat="server"></asp:HiddenField>
                                <asp:HiddenField ID="hid_SupplierID" runat="server"></asp:HiddenField>
                                <asp:HiddenField ID="hid_SupplierChange" runat="server"></asp:HiddenField>
                                <input id="hid_Delgrid" type="hidden" runat="server" />
                                <asp:HiddenField ID="hid_GenINNO" runat="server"></asp:HiddenField>
                                <asp:HiddenField ID="hid_GenChange" runat="server"></asp:HiddenField>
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
                                                                <asp:UpdatePanel ID="pnlLastGDeliveryNO" runat="server" UpdateMode="Conditional">
                                                                    <ContentTemplate>
                                                                        <table border="0" cellpadding="0" cellspacing="0" width="300">
                                                                            <tr>
                                                                                <td width="108">
                                                                                    <img src="../images/Last_VNO.gif" /></td>
                                                                                <td width="28">
                                                                                    <img src="../images/arrow.gif" /></td>
                                                                                <td>
                                                                                    <asp:Label ID="lblLastGDeliveryNO" runat="server" Text="12" CssClass="lbl_invoice"></asp:Label></td>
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
                                                            <td class="lbl" width="110">D.C No</td>
                                                            <td width="75">
                                                                <asp:TextBox ID="txtDCNo" TabIndex="1" runat="server" CssClass="txtbox_no" Width="75"></asp:TextBox></td>
                                                            <td class="lbl" width="69">Date</td>
                                                            <td width="173">
                                                                <asp:UpdatePanel ID="UpdatePaneldate" runat="server" UpdateMode="Conditional">
                                                                    <ContentTemplate>
                                                                        <table>
                                                                            <tr>
                                                                                <td>
                                                                                    <asp:TextBox ID="txtDate" TabIndex="2" runat="server" MaxLength="50" CssClass="txtbox_disable" BorderWidth="1px" Enabled="false"></asp:TextBox>
                                                                                </td>
                                                                                <td style="padding-bottom:20px;">

                                                                                    <div style="position: absolute" id="divdt" runat="server">
                                                                                        <button id="btnDate" class="btn" tabindex="3" type="reset" causesvalidation="false">...</button>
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
                                                            <td class="lbl" width="110">Delivery To</td>
                                                            <td colspan="3" width="317">
                                                                <asp:DropDownList ID="cboDeliveryTo" TabIndex="5" runat="server" CssClass="txtbox" Width="255" onchange="fnSuCuExe();fndeliveryto();">
                                                                    <asp:ListItem Value="1">Supplier</asp:ListItem>
                                                                    <asp:ListItem Value="2">Customer</asp:ListItem>
                                                                    <asp:ListItem Value="3">Executive</asp:ListItem>
                                                                    <asp:ListItem Value="4">Others</asp:ListItem>
                                                                </asp:DropDownList>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td colspan="4" height="5"></td>
                                                        </tr>
                                                        <tr>
                                                            <td class="lbl">Party's Ref No</td>
                                                            <td colspan="3">
                                                                <asp:TextBox ID="txtPartyRefNo" TabIndex="11" runat="server" CssClass="txtbox" MaxLength="50"></asp:TextBox></td>
                                                        </tr>
                                                        <tr>
                                                            <td colspan="4" height="5"></td>
                                                        </tr>
                                                        <tr>
                                                            <td class="lbl">General INW No</td>
                                                            <td colspan="3">
                                                                <asp:UpdatePanel ID="pnlGenINW" runat="Server" UpdateMode="Conditional">
                                                                    <ContentTemplate>
                                                                        <asp:DropDownList ID="cboGenINWNo" TabIndex="13" runat="server" CssClass="txtbox" onchange="fningridfill();" Width="154"></asp:DropDownList>
                                                                        <asp:DropDownList ID="cboGenINWNoUpdate" runat="server" CssClass="hiddencol"></asp:DropDownList>
                                                                    </ContentTemplate>
                                                                </asp:UpdatePanel>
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
                                                            <td colspan="2" height="35"></td>
                                                        </tr>
                                                        <tr>
                                                            <td class="lbl">Reference</td>
                                                            <td>
                                                                <asp:TextBox ID="txtReference" TabIndex="4" runat="server" CssClass="txtbox" Width="230" MaxLength="50"></asp:TextBox></td>
                                                        </tr>
                                                        <tr>
                                                            <td colspan="2" height="5"></td>
                                                        </tr>
                                                        <tr>
                                                            <td class="lbl">Name</td>
                                                            <td>
                                                                <table cellspacing="0" cellpadding="0" width="300" border="0">
                                                                    <tbody>
                                                                        <tr>
                                                                            <td width="240">
                                                                                <asp:TextBox ID="txtName" TabIndex="6" runat="server" CssClass="txtbox" Width="230"></asp:TextBox>
                                                                                <usrctrl:SearchList ID="usrctrlSupplier" TabIndex="7" runat="server" WebServiceName="SearchList" WebFunctionName="GetSupCusExeData" ItemSelectedJsFn="fnSupplierselected();" DelayTime="250" ListHeight="150" MaxLength="50" UsrCtrlWidth="230"></usrctrl:SearchList>
                                                                            </td>
                                                                            <td>
                                                                                <input id="btnSearch" class="btn" tabindex="0" onclick="fnSupplierSearch(1);" type="button" value="..." runat="server" /></td>
                                                                            <td>
                                                                                <input id="btnNew" class="btn" tabindex="0" onclick="fnSupplierSearch(2);" type="button" value="New" runat="server" /></td>
                                                                        </tr>
                                                                    </tbody>
                                                                </table>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td colspan="2" height="5"></td>
                                                        </tr>
                                                        <tr>
                                                            <td class="lbl">Type</td>
                                                            <td>
                                                                <asp:DropDownList ID="cboType" TabIndex="12" runat="server" CssClass="txtbox" onchange="fntype();">
                                                                    <asp:ListItem Value="-1">Select</asp:ListItem>
                                                                    <asp:ListItem Value="1">Return Delivery</asp:ListItem>
                                                                    <asp:ListItem Value="2">Receivable</asp:ListItem>
                                                                    <asp:ListItem Value="3">Non Receivable</asp:ListItem>
                                                                </asp:DropDownList></td>
                                                        </tr>
                                                        <tr>
                                                            <td colspan="2" height="5"></td>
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
                                            <td height="20"></td>
                                        </tr>
                                        <tr>
                                            <td align="center">
                                                <asp:UpdatePanel ID="pnlgrid" runat="Server" UpdateMode="Conditional">
                                                    <ContentTemplate>
                                                        <usrctrl:GRID ID="THIRDLEVEL" runat="server"></usrctrl:GRID>
                                                    </ContentTemplate>
                                                </asp:UpdatePanel>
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
                                                            <td class="lbl" width="101">Incharge</td>
                                                            <td width="326">
                                                                <asp:DropDownList ID="cboIncharge" TabIndex="29" runat="server" CssClass="txtbox" Width="154"></asp:DropDownList></td>
                                                        </tr>
                                                    </tbody>
                                                </table>
                                            </td>
                                            <!--end left-->
                                            <!--left-->
                                            <td valign="top" width="426">
                                                <table cellspacing="0" cellpadding="0" width="426" border="0">
                                                    <tbody>
                                                        <tr>
                                                            <td class="lbl" width="69">Narration</td>
                                                            <td>
                                                                <asp:TextBox ID="txtNarration" TabIndex="30" runat="server" CssClass="txtbox" Width="230" Height="40px" TextMode="MultiLine"></asp:TextBox></td>
                                                        </tr>
                                                    </tbody>
                                                </table>
                                            </td>
                                            <!--end left-->
                                        </tr>
                                    </tbody>
                                </table>
                            </td>
                        </tr>
                        <tr>
                            <td height="20"></td>
                        </tr>
                        <tr>
                            <td align="center">
                                <asp:UpdatePanel ID="UpdatePanelCtrl" runat="server">
                                    <ContentTemplate>
                                        <usrctrl:AMDVC ID="AMDVC" runat="server"></usrctrl:AMDVC>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </td>
                        </tr>
                        <tr>
                            <td height="5"></td>
                        </tr>
                        <!--end bottom-->
                    </tbody>
                </table>
            </ContentTemplate>
        </asp:UpdatePanel>
    </div>
    <usrctrl:Color ID="GridColor" runat="server"></usrctrl:Color>
    <br />
</asp:Content>

