
<%@ Page Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false"
    CodeFile="RP_AdhocStockInReg .aspx.vb" Inherits="Reports_AdhocStockInReg_" Title="Ad-hoc StockIn Register" %>

<%@ Register Assembly="CrystalDecisions.Web, Version=13.0.2000.0, Culture=neutral, PublicKeyToken=692fbea5521e1304"
    Namespace="CrystalDecisions.Web" TagPrefix="CR" %>
<%@ Register TagPrefix="usrctrl" TagName="SearchList" Src="~/Usr_Ctrl/UsrCtrl_SearchListVer2.ascx" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <script language='javascript' src="../js/RP_Date_RequestHandler.js" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar.js" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar-en.js" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar-setup.js" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar1.js" type="text/javascript"></script>

    <script language='javascript' src="../js/RP_AdhocStock.js?v=1.3" type="text/javascript"></script>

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
                Ad-hoc StockIn Reports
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
            <td width="100%" align="center" >
                <table border="0" cellpadding="0" cellspacing="0" width="1000px" align="center">
                
                    <tr>
                        <td height="5" colspan="4">
                        
                            <asp:HiddenField ID="hidName" runat="server"></asp:HiddenField>
                            <asp:HiddenField ID="hidIncharge" runat="server"></asp:HiddenField>
                        </td>
                    </tr>
                    <tr>
                        <td class="lbl">
                            Inw Date From
                        </td>
                        <td width="280" align="left">
                            <input id="txtDateFrom" runat="server" class="txtbox_date" enabled="false" width="81px"
                                maxlength="50" borderwidth="1px" type="text" readonly="readOnly"  tabindex="1"/>&nbsp
                            <button style="width: 21px; height: 17px" id="btndtfrm" type="reset" causesvalidation="false"
                                class="btn" tabindex="2">
                                ...</button>
                        </td>
                        <td class="lbl" width="200">
                            Inw Date To
                        </td>
                        <td align="left" colspan="2">
                            <input id="txtDateTo" runat="server" borderwidth="1px" maxlength="50" width="81px"
                                enabled="false" class="txtbox_date" type="text" readonly="readOnly" tabindex="3">&nbsp
                            <button style="width: 21px; height: 17px" id="btnreqdt" type="reset" causesvalidation="false"
                                class="btn" tabindex="4">
                                ...</button>
                        </td>
                    </tr>
                    <tr>
                        <td height="5" colspan="5">
                        </td>
                    </tr>
                    <tr>
                        <td class="lbl" >
                            Inw No From
                        </td>
                        <td width="280" align="left">
                            <asp:TextBox runat="server" ID="txtInwNoFrom" CssClass="txtbox" MaxLength="50" tabindex="5" onkeypress="return PrecessKeyDecimal(this,event)"
                             ></asp:TextBox>
                        </td>
                        <td class="lbl" width="200">
                            Inw No To
                        </td>
                        <td  align="left" colspan="2">
                            <asp:TextBox runat="server" ID="txtInwNoTo" CssClass="txtbox" MaxLength="50" tabindex="6" onkeypress="return PrecessKeyDecimal(this,event)"></asp:TextBox>
                        </td>
                    </tr>
                    <tr>
                        <td height="5" colspan="5">
                        </td>
                    </tr>
                    <tr>
                        <td class="lbl" >
                            Received From
                        </td>
                        <td width="280" align="left">
                            <asp:DropDownList ID="cboReceivedFrom" runat="server" onChange="fnReceivedFrom();" tabindex="7"
                                CssClass="txtbox">
                                <asp:ListItem Value="1">Supplier</asp:ListItem>
                                <asp:ListItem Value="2">Customer</asp:ListItem>
                                <asp:ListItem Value="3">Executive</asp:ListItem>
                                <asp:ListItem Value="4">Others</asp:ListItem>
                            </asp:DropDownList>
                        </td>
                        <td class="lbl" width="200">
                            Name
                        </td>
                        <td colspan="2">
                            <asp:TextBox ID="txtName" runat="server" CssClass="txtbox" tabindex="8"></asp:TextBox>
                            <usrctrl:SearchList ID="usrctrlName" runat="server" WebServiceName="SearchList" WebFunctionName="GetSupCusExeData"
                                ValidateJsFn="fnReceivedFromVal();" ItemSelectedJsFn="fnSupplierselected();" tabindex="9"
                                DelayTime="250" ListHeight="75" MaxLength="50" UsrCtrlWidth="230"></usrctrl:SearchList>
                        </td>
                    </tr>
                    <tr>
                        <td height="5" colspan="5">
                        </td>
                    </tr>
                    <tr>
                        <td class="lbl">
                            StockPoint
                        </td>
                        <td width="280" align="left">
                            <asp:DropDownList ID="cboStockPoint" runat="server" CssClass="txtbox" tabindex="10">
                            </asp:DropDownList>
                        </td>
                        <td class="lbl" width="200">
                            Type
                        </td>
                        <td align="left" >
                            <asp:DropDownList ID="cbotype" runat="server" CssClass="txtbox" onChange="fnstkoutNo();" tabindex="11">
                                <asp:ListItem Value="0">Select</asp:ListItem>
                                <asp:ListItem Value="1">Return Receipt</asp:ListItem>
                                <asp:ListItem Value="2">Returnable</asp:ListItem>
                                <asp:ListItem Value="3">Non Returnable</asp:ListItem>
                            </asp:DropDownList>
                            
                        </td>
                        <td>
                          <asp:UpdatePanel ID="upnladhocstkoutNo" runat="server" UpdateMode="Conditional">
                                <ContentTemplate>
                                    <asp:Panel ID="pnladhocstkoutNo" runat="server" Width="100%">
                                        <table id="Table1" runat="server" cellpadding="0" cellspacing="0" width="100%" border="0" align="center">
                                            <tr>
                                                <td class="lbl" width="200">
                                                    <asp:Label ID="lbladhocstkoutno" runat="server" Text="Ad-hoc stock out No" ></asp:Label>
                                                </td>
                                                <td align="left">
                                                    <asp:TextBox runat="server" ID="txtadhocstkoutno" CssClass="txtbox" tabindex="12" onkeypress="return PrecessKeyDecimal(this,event)"
                                                        MaxLength="50"></asp:TextBox>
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
                        <td class="lbl" >
                            Part Number
                        </td>
                        <td width="280" align="left">
                            <usrctrl:SearchList ID="usrctrlPartNumber" runat="server" maxlength="50" UsrCtrlWidth="280"
                                ListHeight="170" DelayTime="250" ItemSelectedJsFn="fnItemselectedPartNumber();"
                                WebServiceName="SearchList" WebFunctionName="GetItemData" UsrCtrlListWidth="275"
                                TabIndex="13" ValidateJsFn="fnPartNumberValidate();"></usrctrl:SearchList>
                            <asp:HiddenField ID="hidPartNumber" runat="server" />
                        </td>
                        <td class="lbl">
                            Item
                        </td>
                        <td colspan="2" align="left">
                            <asp:TextBox ID="txtItem" Enabled="false" Width="280" CssClass="txtbox" runat="server" tabindex="14"></asp:TextBox>
                            <asp:HiddenField ID="hiditem" runat="server" />
                            <asp:HiddenField ID="hidItemId" runat="server" />
                        </td>
                    </tr>
                    <tr>
                        <td height="5" colspan="4">
                        </td>
                    </tr>
                    <tr>
                        <td class="lbl" >
                            Incharge
                        </td>
                        <td width="280" align="left">
                            <usrctrl:SearchList ID="usrctrlIncharge" runat="server" WebServiceName="SearchList" tabindex="15"
                                WebFunctionName="fnExecutives_GenDlyReg" ValidateJsFn="fnInchargeVal();" ItemSelectedJsFn="fnInchargeSelected();"
                                DelayTime="250" ListHeight="150" MaxLength="50" UsrCtrlWidth="230"></usrctrl:SearchList>
                        </td>
                        <td>
                        </td>
                        <td colspan="2">
                            <asp:CheckBox ID="chkReportType" runat="server" onClick="fnAdHocchkDetail(1);" CssClass="lbl_chk"
                                Text="Detailed" tabindex="16" />
                        </td>
                    </tr>
                    <tr>
                        <td height="15" colspan="5">
                        </td>
                    </tr>
                    <tr>
                        <td colspan="5" align="center" style="height: 19px">
                            <asp:Button ID="btnSearch" CssClass="btn" runat="server" Text="Search" tabindex="17"></asp:Button>&nbsp;<asp:Button
                                runat="server" CssClass="btn" ID="btnClear" Text="Clear" UseSubmitBehavior="False" tabindex="18">
                            </asp:Button>
                        </td>
                    </tr>
                    <tr>
                        <td height="15" colspan="5">
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
        <td width="100%" align="center">
          <table cellpadding="0" cellspacing="0" width="100%" border="0" align="center">
                    <tr>
                        <td width="120px">
                        </td>
                        <td align="left">
                            <CR:CrystalReportViewer ID="crvAdhocStockInReg" runat="server" AutoDataBind="true"
                                CssFilename="../css/stylz_rept.css"  HasSearchButton="False"
                                HasToggleGroupTreeButton="False" ToolPanelView="None" />
                        </td>
                    </tr>
                </table>
        </td></tr>
      
    </table>
    
    <br />
      
                <br />
                
</asp:Content>



