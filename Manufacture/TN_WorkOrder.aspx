<%@ Page Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false"
    CodeFile="TN_WorkOrder.aspx.vb" Inherits="Sales_TN_WorkOrder" Title="Work Order" %>

<%@ Register TagPrefix="usrctrl" TagName="GRID" Src="~/Usr_Ctrl/IdeaGrid_Manufacture.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="AMDVC" Src="~/Usr_Ctrl/usrctrl_GENAMDVC_RightsVer2.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="Color" Src="~/Usr_Ctrl/FocusColoring.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="SearchList" Src="~/Usr_Ctrl/UsrCtrl_SearchListVer2.ascx" %>
<%@ Register Assembly="System.Web.Extensions, Version=1.0.61025.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35"
    Namespace="System.Web.UI" TagPrefix="asp" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <br />

    <script type="text/javascript" language='javascript' src="../js/ideavalidation.js"></script>

    <script type="text/javascript" language='javascript' src="../js/calendar.js"></script>

    <script type="text/javascript" language='javascript' src="../js/calendar-en.js"></script>

    <script type="text/javascript" language='javascript' src="../js/calendar-setup.js"></script>

    <script type="text/javascript" language='javascript' src="../js/Usrctrl.js"></script>

    <script type="text/javascript" language='javascript' src="../js/UOMConversion.js"></script>

    <script type="text/javascript" language='javascript' src="../js/WorkOrder.js?ver=1.3"></script>

    <div>
        <asp:ScriptManager ID="ScriptManager1" EnablePartialRendering="true" runat="server">
            <Services>
                <asp:ServiceReference Path="../webservice/WorkOrderService.asmx" />
                <asp:ServiceReference Path="../webservice/SearchList.asmx" />
            </Services>
        </asp:ScriptManager>
        <asp:UpdatePanel ID="uplMain" runat="server" UpdateMode="Conditional" ChildrenAsTriggers="false">
            <ContentTemplate>
                <table border="0" cellpadding="0" cellspacing="0" width="853" align="center" class="bor_table">
                    <tr>
                        <td class="head">
                            Work Order
                        </td>
                    </tr>
                    <tr>
                        <td height="20">
                            <asp:HiddenField ID="hidDate" runat="Server"></asp:HiddenField>
                            <asp:HiddenField ID="hidWorkOrderID" runat="Server"></asp:HiddenField>
                            <asp:HiddenField ID="hidYear" runat="server"></asp:HiddenField>
                            <asp:HiddenField ID="hidSessClear" runat="server"></asp:HiddenField>
                            <asp:HiddenField ID="hidGridFill" runat="server"></asp:HiddenField>
                            <asp:HiddenField ID="hidGridFormat" runat="server"></asp:HiddenField>
                            <asp:HiddenField ID="hidSONOSel" runat="server"></asp:HiddenField>
                            <asp:HiddenField ID="hidSONO" runat="server"></asp:HiddenField>
                            <asp:HiddenField ID="hidSOID" runat="server"></asp:HiddenField>
                            <asp:HiddenField ID="hidAgainstChange" runat="server"></asp:HiddenField>
                            <asp:HiddenField ID="hidOptWOVsManufact" runat="server"></asp:HiddenField>
                            <asp:HiddenField ID="hidOptWOVsItem" runat="server"></asp:HiddenField>
                            <asp:HiddenField ID="hidOptWOVsSO" runat="server"></asp:HiddenField>
                            <asp:HiddenField ID="hidOptWOVsCustomer" runat="server"></asp:HiddenField>
                            <asp:HiddenField ID="hidOptWOName" runat="server"></asp:HiddenField>
                            <asp:HiddenField ID="hidOptWOApproval" runat="server"></asp:HiddenField>
                            <asp:HiddenField ID="hidOptWODelDate" runat="server"></asp:HiddenField>
                            <asp:HiddenField ID="hidEmpID" runat="server"></asp:HiddenField>
                            <asp:HiddenField ID="hidEmpName" runat="server"></asp:HiddenField>
                            <asp:HiddenField ID="hidUserRole" runat="server"></asp:HiddenField>
                            <asp:HiddenField ID="hidQtyOverRide" runat="server"></asp:HiddenField>
                            <asp:HiddenField ID="hidGridFillPoP" runat="server"></asp:HiddenField>
                            <asp:HiddenField ID="hidGID" runat="Server"></asp:HiddenField>
                            <%--<asp:HiddenField id="hidCustomer" runat="server"></asp:HiddenField>        
<asp:HiddenField id="hidCustomerID" runat="server"></asp:HiddenField>
<asp:HiddenField id="hidPreparedUser" runat="server"></asp:HiddenField>
<asp:HiddenField id="hidPreparedUserID" runat="server"></asp:HiddenField>
<asp:HiddenField id="hidApprovedUser" runat="server"></asp:HiddenField>
<asp:HiddenField id="hidApprovedUserID" runat="server"></asp:HiddenField>--%>
                        </td>
                    </tr>
                    <!--top-->
                    <tr>
                        <td>
                            <table border="0" cellpadding="0" cellspacing="0" width="853">
                                <tr>
                                    <!--left-->
                                    <td width="427" valign="top">
                                        <table border="0" cellpadding="0" cellspacing="0" width="427">
                                            <tr>
                                                <td>
                                                </td>
                                                <td colspan="3">
                                                    <asp:UpdatePanel ID="pnlLastWONO" runat="server" UpdateMode="Conditional">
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
                                                                        <asp:Label ID="lblLastWONO" runat="server" Text="0" CssClass="lbl_invoice"></asp:Label>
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
                                                <td class="lbl" width="110">
                                                    <asp:Label ID="lblWONO" runat="Server"></asp:Label>
                                                </td>
                                                <td width="118">
                                                    <asp:TextBox ID="txtWONO" Enabled="False" TabIndex="1" runat="server" CssClass="txtbox_no"></asp:TextBox>
                                                </td>
                                                <td class="lbl" width="50">
                                                    Date
                                                </td>
                                                <td width="139">
                                                    <asp:UpdatePanel ID="UpdatePaneldate" runat="server" UpdateMode="Conditional">
                                                        <ContentTemplate>
                                                            <table>
                                                                    <tr>
                                                                        <td>
                                                                        <asp:TextBox ID="txtDate" TabIndex="2" runat="server" CssClass="txtbox_disable" MaxLength="50"
                                                                Enabled="false"></asp:TextBox>&nbsp;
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
                                                <td height="3" colspan="4">
                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="lbl" width="110">
                                                    <asp:Label ID="lblCustomer" runat="Server" Text="Customer"></asp:Label>
                                                </td>
                                                <td colspan="3" width="317">
                                                    <usrctrl:SearchList ID="usrctrlCustomer" UsrCtrlListWidth="450" ValidateJsFn="ValidateCustomer();"
                                                        TabIndex="6" runat="server" WebFunctionName="fnCustomers" WebServiceName="SearchList"
                                                        ItemSelectedJsFn="fnCustomerSelected();" DelayTime="250" ListHeight="170" MaxLength="50"
                                                        UsrCtrlWidth="276"></usrctrl:SearchList>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td height="5" colspan="4">
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                    <!--end Left-->
                                    <!--Right-->
                                    <td width="426" valign="top">
                                        <table border="0" cellpadding="0" cellspacing="0" width="426">
                                            <tr>
                                                <td height="28" valign="bottom">
                                                </td>
                                                <td>
                                                    <asp:Label ID="lblStatus" CssClass="status_lbl" runat="server"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td height="5">
                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="lbl" width="100">
                                                    Against
                                                </td>
                                                <td width="140">
                                                    <asp:DropDownList ID="cboAgainst" onchange="Against_Change()" TabIndex="4" runat="server"
                                                        CssClass="txtbox" Width="120">
                                                        <asp:ListItem Value="1">Direct</asp:ListItem>
                                                    </asp:DropDownList>
                                                </td>
                                                <%--<TR><TD colSpan=4 height=5></TD></TR>--%>
                                                <tr>
                                                    <td height="5">
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td class="lbl" width="100">
                                                        Property Group
                                                    </td>
                                                    <td width="140">
                                                        <asp:DropDownList ID="cboProperty" TabIndex="5" runat="Server" CssClass="txtbox"
                                                            Width="100">
                                                            <asp:ListItem Value="-1">Select</asp:ListItem>
                                                        </asp:DropDownList>
                                                    </td>
                                                    <%--<td class="lbl" width="50"><asp:label ID="lblSoNo" runat="server" Text="SO No"></asp:label></td>--%>
                                                    <td width="135">
                                                        <usrctrl:SearchList ID="usrctrlSONO" TabIndex="5" runat="server" ValidateJsFn="ValidateSONO();"
                                                            WebFunctionName="GetSONO" WebServiceName="WorkOrderService" ItemSelectedJsFn="fnSONOSelected();"
                                                            ItemScrollJsFn="fnSONOChange();" DelayTime="250" ListHeight="170" MaxLength="10"
                                                            UsrCtrlWidth="85" UsrCtrlListWidth="90"></usrctrl:SearchList>
                                                    </td>
                                                </tr>
                                        </table>
                                    </td>
                                    <!--end right-->
                                </tr>
                            </table>
                        </td>
                    </tr>
                    <!--end top-->
                    <!--middle-->
                    <tr>
                        <td>
                            <table border="0" cellpadding="0" cellspacing="0" width="853">
                                <tr>
                                    <td height="10">
                                    </td>
                                </tr>
                                <tr>
                                    <td align="center">
                                        <usrctrl:GRID ID="grdWOItems" runat="server"></usrctrl:GRID>
                                    </td>
                                </tr>
                                <tr>
                                    <td height="25">
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                    <!--end middle-->
                    <!--bottom-->
                    <tr>
                        <td>
                            <table border="0" cellpadding="0" cellspacing="0" width="853">
                                <tr>
                                    <!--left-->
                                    <td width="427" valign="top">
                                        <table border="0" cellpadding="0" cellspacing="0" width="427">
                                            <tr>
                                                <td class="lbl" width="106">
                                                    <asp:Label ID="lblDeliveryDate" Text="Delivery Date" runat="Server"></asp:Label>
                                                </td>
                                                <td width="321">
                                                    <asp:UpdatePanel ID="uplDeliverydate" runat="server" UpdateMode="Conditional">
                                                        <ContentTemplate>
                                                            <table>
                                                                    <tr>
                                                                        <td>
                                                                        <asp:TextBox ID="txtDeliveryDate" TabIndex="34" runat="server" CssClass="txtbox_disable"
                                                                MaxLength="50" Enabled="false"></asp:TextBox>&nbsp;
                                                                            </td>
                                                                        <td style="padding-bottom:20px;">
                                                                        <div style="position: absolute" id="divDelDate" runat="server">
                                                                    <button id="btnDelDate" class="btn" tabindex="35" type="reset" causesvalidation="false">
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
                                                <td height="5" colspan="4">
                                                </td>
                                            </tr>
                                            <tr>
                                                <td colspan="4">
                                                    <asp:Panel ID="pnlApproval" runat="Server">
                                                        <table border="0" cellpadding="0" cellspacing="0" width="427">
                                                            <tr>
                                                                <td width="109">
                                                                </td>
                                                                <td width="146">
                                                                    <asp:CheckBox ID="chkIsApproved" onclick="ResetAppControls();" TabIndex="36" runat="server"
                                                                        CssClass="lblchkbox"></asp:CheckBox><asp:Label ID="lblIsApproved" Text="Is Approved?"
                                                                            runat="Server" class="lbl"></asp:Label>
                                                                </td>
                                                                <td width="30">
                                                                    <asp:Label ID="lblApprovedDate" Text="Date" runat="Server" class="lbl"></asp:Label>
                                                                </td>
                                                                <td width="142">
                                                                    <asp:UpdatePanel ID="uplApprovaldate" runat="server" UpdateMode="Conditional">
                                                                        <ContentTemplate>
                                                                            <table>
                                                                    <tr>
                                                                        <td>
                                                                       <asp:TextBox ID="txtApprovaldate" TabIndex="37" runat="server" CssClass="txtbox_disable"
                                                                                MaxLength="50" Enabled="false"></asp:TextBox>&nbsp;
                                                                            </td>
                                                                        <td style="padding-bottom:20px;">
                                                                        <div style="position: absolute" id="div2" runat="server">
                                                                                    <button id="btnAppDate" class="btn" tabindex="38" type="reset" causesvalidation="false">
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
                                                                <td height="4" colspan="4">
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td class="lbl" width="109">
                                                                    <asp:Label ID="lblApprovedBy" Text="Approved By" runat="Server"></asp:Label>
                                                                </td>
                                                                <td colspan="3" width="318">
                                                                    <usrctrl:SearchList ID="usrctrlApprovedUser" TabIndex="39" runat="server" WebFunctionName="fnExecutives"
                                                                        WebServiceName="SearchList" ItemSelectedJsFn="fnApprovedUserSelected();" DelayTime="250"
                                                                        ListHeight="170" MaxLength="50" UsrCtrlWidth="276"></usrctrl:SearchList>
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </asp:Panel>
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                    <!--end left-->
                                    <!--right-->
                                    <td width="426" valign="top">
                                        <table border="0" cellpadding="0" cellspacing="0" width="426">
                                            <tr>
                                                <td class="lbl" width="100">
                                                    Prepared By
                                                </td>
                                                <td width="326">
                                                    <usrctrl:SearchList ID="usrctrlPreparedUser" TabIndex="40" runat="server" WebFunctionName="fnExecutives"
                                                        WebServiceName="SearchList" ItemSelectedJsFn="fnPreparedUserSelected();" DelayTime="250"
                                                        ListHeight="170" MaxLength="50" UsrCtrlWidth="277"></usrctrl:SearchList>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td height="2" colspan="2">
                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="lbl" width="100">
                                                    Remarks
                                                </td>
                                                <td width="326">
                                                    <asp:TextBox ID="txtRemarks" TabIndex="41" runat="server" CssClass="txtbox" Width="277"
                                                        TextMode="MultiLine" Height="40px"></asp:TextBox>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td height="5" colspan="2">
                                                </td>
                                            </tr>
                                            <tr>
                                                <td colspan="2">
                                                    <table border="0" cellpadding="0" cellspacing="0" width="426">
                                                        <tr>
                                                            <td>
                                                                <asp:Panel ID="pnlShortClose" runat="server">
                                                                    <asp:CheckBox ID="chkshortclose" TabIndex="42" runat="server" CssClass="lbl_chk"
                                                                        Text="Short Close"></asp:CheckBox>
                                                                </asp:Panel>
                                                            </td>
                                                            <td>
                                                                <asp:Panel ID="pnlCancel" runat="server">
                                                                    <asp:CheckBox ID="chkCancel" TabIndex="43" runat="server" CssClass="lbl_chk" Text="Cancelled">
                                                                    </asp:CheckBox>
                                                                </asp:Panel>
                                                            </td>
                                                        </tr>
                                                    </table>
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
                    <!--Part Number Panel-->
                    <tr>
                        <td>
                            <asp:UpdatePanel ID="upnlPartNumber" runat="server" ChildrenAsTriggers="false" UpdateMode="Conditional">
                                <ContentTemplate>
                                    <asp:Panel ID="pnlPartNumber" runat="server" CssClass="ANewPartNo">
                                        <table border="0" cellpadding="0" cellspacing="0" width="410" class="bor_table">
                                            <tr>
                                                <td class="head">
                                                    Available New Part Number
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
                                                            <td height="20">
                                                            </td>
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
                                                <td height="20">
                                                </td>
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
                            <asp:UpdatePanel ID="UpdatePanelCtrl" runat="server" UpdateMode="Conditional">
                                <ContentTemplate>
                                    <usrctrl:AMDVC ID="AMDVC" runat="server"></usrctrl:AMDVC>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>
                    </tr>
                    <tr>
                        <td height="10">
                        </td>
                    </tr>
                    <!--end bottom-->
                </table>
            </ContentTemplate>
        </asp:UpdatePanel>
    </div>
    <usrctrl:Color ID="GridColor" runat="server"></usrctrl:Color>
    <br />
</asp:Content>
