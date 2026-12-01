<%@ Page Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false"
    CodeFile="RP_AdhocStockOutReg.aspx.vb" Inherits="Reports_RP_AdhocStockOutReg"
    Title="Ad-hoc StockOuts" %>

<%@ Register Assembly="CrystalDecisions.Web, Version=13.0.2000.0, Culture=neutral, PublicKeyToken=692fbea5521e1304"
    Namespace="CrystalDecisions.Web" TagPrefix="CR" %>
<%@ Register TagPrefix="usrctrl" TagName="SearchList" Src="~/Usr_Ctrl/UsrCtrl_SearchListVer2.ascx" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <script language='javascript' src="../js/RP_Date_RequestHandler.js" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar.js" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar-en.js" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar-setup.js" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar1.js" type="text/javascript"></script>

    <script language='javascript' src="../js/RP_AdhocStock.js?v=1.1" type="text/javascript"></script>

    <script language='javascript' src="../js/ideavalidation.js" type="text/javascript"></script>

    <asp:HiddenField ID="hidCurrDt" runat="server" />
    <br />
    <asp:ScriptManager ID="ScriptManager1" EnablePartialRendering="true" runat="server">
        <Services>
            <asp:ServiceReference Path="~/WebService/SearchList.asmx"></asp:ServiceReference>
        </Services>
    </asp:ScriptManager>
    <table border="0" cellpadding="0" cellspacing="0" width="85%" align="center" bgcolor="#ebf3fb"
        class="bor_table">
        <tr>
            <td class="head" bgcolor="#3c7eae" style="height: 20px">
                Ad-hoc StockOut Reports
            </td>
        </tr>
        <tr>
            <td height="20">
            </td>
        </tr>
        <tr>
            <td align="center">
                <asp:Label ID="lblErrMsg" runat="server" CssClass="error_msg"></asp:Label>
            </td>
        </tr>
        <tr>
            <td>
                <table border="0" cellpadding="0" cellspacing="0" align="center" 
                    style="width: 100%">
                    <tr>
                        <td height="5" colspan="3">
                        </td>
                        <td style="width: 192px">
                            <asp:HiddenField ID="hidName" runat="server"></asp:HiddenField>
                            <asp:HiddenField ID="hidIncharge" runat="server"></asp:HiddenField>
                        </td>
                    </tr>
                    <tr>
                        <td class="lbl" style="width: 216px">
                            DC Date From
                        </td>
                        <td style="width: 315px">
                            <input id="txtDateFrom" runat="server" class="txtbox_date" enabled="false" width="81px"
                                maxlength="50" borderwidth="1px" type="text" readonly="readOnly" />&nbsp
                            <button style="width: 21px; height: 17px" id="btndtfrm"  class ="btn" type="reset" causesvalidation="false">
                                ...</button>
                        </td>
                        <td class="lbl" style="width: 91px">
                            DC Date To
                        </td>
                        <td style="width: 192px">
                            <input id="txtDateTo" runat="server" borderwidth="1px" maxlength="50" width="81px"
                                enabled="false" class="txtbox_date" type="text" readonly="readOnly">&nbsp
                            <button style="width: 21px; height: 17px" id="btnreqdt"  class ="btn" type="reset" causesvalidation="false">
                                ...</button>
                        </td>
                    </tr>
                    <tr>
                        <td height="5" colspan="4">
                        </td>
                    </tr>
                    <tr>
                        <td class="lbl" style="width: 216px">
                            DC No From
                        </td>
                        <td style="width: 315px">
                            <asp:TextBox runat="server" ID="txtDCNoFrom" CssClass="txtbox" onkeypress="return PrecessKeyDecimal(this,event)"></asp:TextBox>
                        </td>
                        <td class="lbl" style="width: 91px">
                            DC No To
                        </td>
                        <td style="width: 192px">
                            <asp:TextBox runat="server" ID="txtDCNoTo" CssClass="txtbox" onkeypress="return PrecessKeyDecimal(this,event)"></asp:TextBox>
                        </td>
                    </tr>
                    <tr>
                        <td height="5" colspan="4">
                        </td>
                    </tr>
                    <tr>
                        <td class="lbl" style="width: 216px">
                            Delivery To
                        </td>
                        <td style="width: 315px">
                            <asp:DropDownList ID="cboDeliveryTo" runat="server" CssClass="txtbox" onChange="fndeliveryto();">
                                <asp:ListItem Value="1">Supplier</asp:ListItem>
                                <asp:ListItem Value="2">Customer</asp:ListItem>
                                <asp:ListItem Value="3">Executive</asp:ListItem>
                                <asp:ListItem Value="4">Others</asp:ListItem>
                            </asp:DropDownList>
                        </td>
                        <td class="lbl" style="width: 91px">
                            Name
                        </td>
                        <td style="width: 192px">
                            <asp:TextBox ID="txtName" runat="server" CssClass="txtbox"></asp:TextBox>
                            <usrctrl:SearchList ID="usrctrlName" runat="server" WebServiceName="SearchList" WebFunctionName="GetSupCusExeData"
                                ValidateJsFn="fndeliverytoVal();" ItemSelectedJsFn="fnSupplierselected();" DelayTime="250"
                                ListHeight="75" MaxLength="50" UsrCtrlWidth="230"></usrctrl:SearchList>
                        </td>
                    </tr>
                    <tr>
                        <td height="5" colspan="4">
                        </td>
                    </tr>
                    <tr>
                        <td class="lbl" style="width: 216px">
                            StockPoint
                        </td>
                        <td style="width: 315px">
                            <asp:DropDownList ID="cboStockPoint" runat="server" CssClass="txtbox">
                            </asp:DropDownList>
                        </td>
                        <td class="lbl" style="width: 91px">
                            Type
                        </td>
                        <td style="width: 192px">
                            <asp:DropDownList ID="cbotype" runat="server" CssClass="txtbox" 
                                onChange="fnstkInNo();" Height="16px" Width="241px">
                                <asp:ListItem Value="0">Select</asp:ListItem>
                                <asp:ListItem Value="1">Return Delivery</asp:ListItem>
                                <asp:ListItem Value="2">Receivable</asp:ListItem>
                                <asp:ListItem Value="3">Non Receivable</asp:ListItem>
                            </asp:DropDownList>
                            </td>
                            <td>
                          <asp:UpdatePanel ID="upnladhocstkInNo" runat="server" UpdateMode="Conditional">
                                <ContentTemplate>
                                    <asp:Panel ID="pnladhocstkInNo" runat="server" >
                                        <table id="Table1" runat="server" cellpadding="0" cellspacing="0"  border="0" >
                                            <tr>
                                                <td class="lbl">
                                                    <asp:Label ID="lbladhocstkInno" runat="server" Text="Adhoc stockIn No" ></asp:Label>
                                                </td>
                                                <td align="left">
                                                    <asp:TextBox runat="server" ID="txtadhocstkInno" CssClass="txtbox" 
                                                        tabindex="12" onkeypress="return PrecessKeyDecimal(this,event)"
                                                        MaxLength="50" Width="95px"></asp:TextBox>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td colspan="2">
                                                </td>
                                              
                                            </tr>
                                        </table>
                                    </asp:Panel>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>
                        
                        
                    </tr>
                    <tr>
                        <td height="5" colspan="4">
                        </td>
                    </tr>
                    <tr>
                        <td class="lbl" style="width: 216px">
                            Part Number
                        </td>
                        <td style="width: 315px">
                            <usrctrl:SearchList ID="usrctrlPartNumber" runat="server" maxlength="50" UsrCtrlWidth="280"
                                ListHeight="170" DelayTime="250" ItemSelectedJsFn="fnItemselectedPartNumber();"
                                WebServiceName="SearchList" WebFunctionName="GetItemData" UsrCtrlListWidth="275"
                                TabIndex="10" ValidateJsFn="fnPartNumberValidate();"></usrctrl:SearchList>
                            <asp:HiddenField ID="hidPartNumber" runat="server" />
                        </td>
                        <td class="lbl" style="width: 91px">
                            Item
                        </td>
                        <td style="width: 192px">
                            <asp:TextBox ID="txtItem" Enabled="false" Width="280" CssClass="txtbox" runat="server"></asp:TextBox>
                            <asp:HiddenField ID="hiditem" runat="server" />
                            <asp:HiddenField ID="hidItemId" runat="server" />
                        </td>
                    </tr>
                    <tr>
                        <td height="5" colspan="4">
                        </td>
                    </tr>
                    <tr>
                        <td class="lbl" style="width: 216px">
                            Incharge
                        </td>
                        <td style="width: 315px">
                            <usrctrl:SearchList ID="usrctrlIncharge" runat="server" WebServiceName="SearchList"
                                WebFunctionName="fnExecutives_GenDlyReg" ValidateJsFn="fnInchargeVal();" ItemSelectedJsFn="fnInchargeSelected();"
                                DelayTime="250" ListHeight="150" MaxLength="50" UsrCtrlWidth="230"></usrctrl:SearchList>
                        </td>
                        <td style="width: 91px">
                        </td>
                        <td colspan="3">
                            <asp:CheckBox ID="chkReportType" runat="server" onClick="fnAdHocchkDetail(0);" CssClass="lbl_chk"
                                Text="Detailed" />
                        </td>
                    </tr>
                    <tr>
                        <td height="15" colspan="4">
                        </td>
                    </tr>
                    <tr>
                        <td colspan="4" align="center" style="height: 19px">
                            &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                            <asp:Button ID="btnSearch" CssClass="btn" runat="server" Text="Search"></asp:Button>&nbsp;<asp:Button
                                runat="server" CssClass="btn" ID="btnClear" Text="Clear" UseSubmitBehavior="False">
                            </asp:Button>
                        </td>
                    </tr>
                    <tr>
                        <td height="15" colspan="4">
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <!---Report-->
        <tr>
            <td colspan="3">
                <table cellpadding="0" cellspacing="0" width="100%" border="0" align="center">
                    <tr>
                        <td width="120px">
                        </td>
                        <td align="left">
                            <CR:CrystalReportViewer ID="crvAdhocStockOutReg" runat="server" AutoDataBind="true"
                                CssFilename="../css/stylz_rept.css"  HasSearchButton="False"
                                HasToggleGroupTreeButton="False" ToolPanelView="None"  />
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <!--End Report-->
    </table>
    <br />
</asp:Content>
