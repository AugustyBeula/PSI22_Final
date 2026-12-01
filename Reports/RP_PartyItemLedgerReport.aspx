<%@ Page Title="Party Item Ledger Report" Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false"
    CodeFile="RP_PartyItemLedgerReport.aspx.vb" Inherits="Reports_RP_PartyItemLedgerReport" %>

<%@ Register Assembly="CrystalDecisions.Web, Version=13.0.2000.0, Culture=neutral, PublicKeyToken=692fbea5521e1304"
    Namespace="CrystalDecisions.Web" TagPrefix="CR" %>
<%@ Register TagPrefix="usrctrl" TagName="SearchList" Src="~/Usr_Ctrl/UsrCtrl_SearchListVer2.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="Header" Src="~/Usr_Ctrl/UsrCtrk_ItemSearchQuery_Stock_Property.ascx" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <script language='JavaScript' src="../js/RP_PartyItemLedgerReport.js?v=1" type='text/javascript'></script>

    <script language='JavaScript' src="../js/UsrCtrl.js" type='text/javascript'></script>

    <script language='javascript' src="../js/calendar.js" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar-en.js" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar-setup.js" type="text/javascript"></script>

    <script language='javascript' src="../js/UsrCtrlReport.js" type="text/javascript"></script>

    <br />
    <asp:ScriptManager ID="SM_OpeningStock" runat="server">
        <Services>
            <asp:ServiceReference Path="../webservice/RP_OpeningStockService.asmx"></asp:ServiceReference>
            <asp:ServiceReference Path="../WebService/SearchList.asmx"></asp:ServiceReference>
        </Services>
    </asp:ScriptManager>
    <table border="0" cellpadding="0" cellspacing="0" width="900" class="bor_table" align="center">
        <tr>
            <td class="head">
                <asp:Label ID="lblTitle" runat="Server"></asp:Label>
            </td>
        </tr>
        <tr>
            <td height="20">
                <asp:HiddenField ID="Hid_postback" runat="server"></asp:HiddenField>
                <asp:HiddenField ID="hidButtunStatus" runat="server"></asp:HiddenField>
                <asp:HiddenField ID="hid_usrctrlProperty" runat="server"></asp:HiddenField>
                <asp:HiddenField ID="hidLedgerType" runat="server" />
                <asp:HiddenField ID="hidSupplier" runat="server" />
                <asp:HiddenField ID="hidSupplierID" runat ="server" />
            </td>
        </tr>
        <tr>
            <td>
                <table border="0" cellpadding="0" cellspacing="0" width="900" align="center" >
                    <tr>
                        <!--left-->
                        <td width="350" valign="top">
                            <table border="0" cellpadding="0" cellspacing="0" width="350">
                                <tr>
                                    <td class="lbl">
                                        Date From
                                    </td>
                                    <td>
                                        <table>
                                            <tr>
                                                <td>
 <input id="txtDtFrom" class="txtbox_date" type="text" runat="server" readonly="readOnly"
                                            width="90px" tabindex="1" />&nbsp;
                                                </td>
                                               <td style="padding-bottom:20px;">
<button id="btnDtFrom" class="btn" type="reset" causesvalidation="false" tabindex="2">
                                            ...</button>
                                                </td>
                                            </tr>
                                        </table>
                                       
                                        
                                    </td>
                                    <td class="lbl">
                                        To
                                    </td>
                                    <td>
                                        <table>
                                            <tr>
                                                <td>
                                                     <input id="txtDtTo" class="txtbox_date" type="text" runat="server" readonly="readOnly"
                                            width="90px" tabindex="3" />&nbsp;
                                                </td>
                                                <td style="padding-bottom:20px;">
    <button id="btnDtTo" class="btn" type="reset" causesvalidation="false" tabindex="4">
                                            ...</button>
                                                </td>
                                            </tr>
                                        </table>
                                       
                                    
                                    </td>
                                </tr>
                            </table>
                        </td>
                        <td width="20">
                        </td>
                        <!--right-->
                        <td width="530" valign="top">
                            <table border="0" cellpadding="0" cellspacing="0" width="530">
                                <tr>
                                    <td class="lbl">
                                        Branch
                                    </td>
                                    <td>
                                        <asp:DropDownList ID="cboBranch" runat="server" Width="180" CssClass="txtbox" TabIndex="5" onchange="fnbranch();">
                                        </asp:DropDownList>
                                    </td>
                                    <td class="lbl">
                                        Stock Point
                                    </td>
                                    <td>
                                        <asp:DropDownList ID="cboStockPoint" runat="server" CssClass="txtbox" onchange="fnstockpoint();"
                                            Width="195" TabIndex="6">
                                        </asp:DropDownList>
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
        <tr>
            <td width="1000" valign="top">
                <table border="0" cellpadding="0" width="1000" cellspacing="0" align="center">
                    <tr>
                        <td class="lbl">
                            Status
                        </td>
                        <td>
                            <asp:DropDownList ID="cboStatus" TabIndex="7" runat="server" CssClass="txtbox" Width="80">
                                <asp:ListItem Value="-1">All</asp:ListItem>
                                <asp:ListItem Selected="True" Value="1">Active</asp:ListItem>
                                <asp:ListItem Value="0">InActive</asp:ListItem>
                            </asp:DropDownList>
                        </td>
                        <td class="lbl">
                            SerialNo Type
                        </td>
                        <td>
                            <asp:DropDownList ID="cboSerialNoType" TabIndex="8" runat="server" CssClass="txtbox"
                                Width="80">
                                <asp:ListItem Selected="True" Value="-1">All</asp:ListItem>
                                <asp:ListItem Value="0">No SerialNo</asp:ListItem>
                                <asp:ListItem Value="1">Single Item</asp:ListItem>
                                <asp:ListItem Value="2">Pack Item</asp:ListItem>
                                <asp:ListItem Value="3">Batch Item</asp:ListItem>
                            </asp:DropDownList>
                        </td>
                        <td>
                            <asp:CheckBox ID="chkOnNewPage" runat="server" Text="Each Ledger in New Page" CssClass="lbl_chk"
                                TabIndex="9"></asp:CheckBox>
                        </td>
                        <td>
                        </td>
                        <td class="lbl">
                            For
                        </td>
                        <td>
                            <asp:DropDownList ID="cboLedgerType" TabIndex="10" runat="server" CssClass="txtbox"
                                Width="80" onchange="fnLedgerType();" >
                                <asp:ListItem Selected="True" Value="0">All</asp:ListItem>
                                <asp:ListItem Value="1">Customer</asp:ListItem>
                                <asp:ListItem Value="2">Supplier</asp:ListItem>
                            </asp:DropDownList>
                        </td>
                          <td class="lbl">
                          <asp:Panel ID="Pnlname" runat="server" >
                          Name
                          </asp:Panel>
                            
                        </td>
                        <td>
                        <asp:Panel ID="PnlData" runat="server" >
                             <usrctrl:SearchList ID="usrctrlSupplier" TabIndex="11" runat="server" MaxLength="50"
                            UsrCtrlWidth="287" ListHeight="170" DelayTime="250" ItemSelectedJsFn="fnSupplierselected();"
                            WebServiceName="SearchList" WebFunctionName="GetData" ValidateJsFn="fnDataValidate();">
                        </usrctrl:SearchList>
                        </asp:Panel>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td height="20">
            </td>
        </tr>
        <tr>
            <td>
                <table border="0" cellpadding="0" cellspacing="0" width="800" class="bor_table" align="center">
                    <tr>
                        <td bgcolor="#9dc7f6" height="10">
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <usrctrl:Header ID="GRID" runat="server"></usrctrl:Header>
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
                <table border="0" cellpadding="0" cellspacing="0" width="250" class="bor_table" align="center">
                    <tr>
                        <td height="10" colspan="3">
                        </td>
                    </tr>
                    <tr>
                        <td width="10">
                        </td>
                        <td class="lbl">
                            Order By
                        </td>
                        <td>
                            <asp:RadioButton ID="optPartNumber" runat="server" CssClass="lbl_chk" Text="Part Number"
                                GroupName="optOrderBy" TabIndex="12"></asp:RadioButton>
                            <asp:RadioButton ID="optName" runat="server" CssClass="lbl_chk" Text="Name" GroupName="optOrderBy"
                                TabIndex="13"></asp:RadioButton>
                        </td>
                    </tr>
                    <tr>
                        <td height="10" colspan="3">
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
                        <td style="height: 18px">
                            <asp:Button ID="btnSearch" OnClientClick="return btnSearch_Click();" runat="server"
                                CssClass="btn" Text="Search" Width="55" TabIndex="14"></asp:Button>
                        </td>
                        <td style="height: 18px">
                            <asp:Button ID="btnClear" OnClientClick="buttonStatus(2);" runat="server" CssClass="btn"
                                Text="Clear" Width="55" TabIndex="15"></asp:Button>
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
                <asp:Label ID="lblerrmsg" runat="server" CssClass="error_msg"></asp:Label>
            </td>
        </tr>
        <tr>
            <td>
                <table border="0" cellpadding="0" cellspacing="0" width="900">
                    <tr>
                        <td width="75">
                        </td>
                        <td>
                            <CR:CrystalReportViewer ID="ItemLedger" runat="server" HyperlinkTarget="_blank" AutoDataBind="true" 
                                EnableDrillDown="False" HasDrillUpButton="False" HasSearchButton="False" HasToggleGroupTreeButton="False" ToolPanelView="None">
                            </CR:CrystalReportViewer>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td height="15">
            </td>
        </tr>
    </table>
    <br />
</asp:Content>
