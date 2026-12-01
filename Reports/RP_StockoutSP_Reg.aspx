<%@ Page Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false"
    CodeFile="RP_StockoutSP_Reg.aspx.vb" Inherits="Reports_RP_StockoutSP_Reg" Title="Stockout StockPoint Register" %>

<%@ Register Assembly="System.Web.Extensions, Version=1.0.61025.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35"
    Namespace="System.Web.UI" TagPrefix="asp" %>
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
    
     <script language='javascript' src="../js/RP_StockReportsSearch.js?v=1.1" type="text/javascript" />

    <br />
    <asp:ScriptManager ID="ScriptManager1" EnablePartialRendering="true" runat="server">
        <services>
             <asp:ServiceReference Path="~/webservice/SearchList.asmx">
             </asp:ServiceReference>
        </services>
    </asp:ScriptManager>
    <table border="0" cellpadding="0" cellspacing="0" width="85%" class="bor_table" align="center"
        bgcolor="#ebf3fb">
        <tr>
            <td class="head" bgcolor="#3c7eae">
                Stockout StockPoint Register</td>
        </tr>
        <tr>
            <td height="20">
                
    <asp:HiddenField ID="hidCurrDt" runat="server" />
            </td>
        </tr>
        <tr>
            <td>
                <table border="0" cellpadding="0" cellspacing="0" width="100%">
                    <tr>
                        <td align="center">
                            <asp:Label runat="server" ID="lblErrMsg" CssClass="error_msg"></asp:Label></td>
                    </tr>
                    <tr>
                        <td class="lbl" width="20%">
                            V.No From</td>
                        <td width="30%">
                            <asp:TextBox ID="txtVNOFrom" runat="server" CssClass="txtbox"></asp:TextBox></td>
                        <td class="lbl" width="20%">
                            V.No To</td>
                        <td width="30%">
                            <asp:TextBox ID="txtVNOTo" runat="server" CssClass="txtbox"></asp:TextBox></td>
                    </tr>
                    <tr>
                        <td height="5" colspan="4">
                        </td>
                    </tr>
                    <tr>
                        <td class="lbl" width="20%">
                            Date From</td>
                        <td width="30%">
                            <input type="text" id="txtDateFrom" runat="server" class="txtbox_date" readonly="readOnly" />&nbsp;
                            <button id="btnFromDt" class="btn" type="reset" causesvalidation="false">
                                ...</button></td>
                        <td class="lbl" width="20%">
                            Date To</td>
                        <td width="30%">
                            <input type="text" id="txtDateTo" runat="server" class="txtbox_date" readonly="readOnly" />&nbsp;
                            <button id="btntoDt" class="btn" type="reset" causesvalidation="false">
                                ...</button></td>
                    </tr>
                    <tr>
                        <td height="5" colspan="4">
                        </td>
                    </tr>
                    <tr>
                        <td class="lbl" width="20%">
                            Stock Point From</td>
                        <td width="30%">
                            <asp:DropDownList ID="cboSPFrom" CssClass="txtbox" runat="server" Width="158">
                            </asp:DropDownList></td>
                        <td class="lbl" width="20%">
                            Stock Point To</td>
                        <td width="30%">
                            <asp:DropDownList ID="cboSPTo" CssClass="txtbox" runat="server" Width="158">
                            </asp:DropDownList></td>
                    </tr>
                    <tr>
                        <td height="5" colspan="4">
                        </td>
                    </tr>
                    <tr>
                        <td class="lbl">
                            Incharge</td>
                        <td style="width: 178px">
                            <usrctrl:SearchList ID="usrctrlIncharge" runat="server" WebServiceName="SearchList"
                                WebFunctionName="fnExecutives_GenDlyReg" ValidateJsFn="fnInchargeVal();" ItemSelectedJsFn="fnInchargeSelected();"
                                DelayTime="250" ListHeight="150" MaxLength="50" UsrCtrlWidth="230"></usrctrl:SearchList>
                                <asp:HiddenField ID="hidIncharge" runat="server"></asp:HiddenField>
                                <asp:HiddenField ID="hidInchargeID" runat="server"></asp:HiddenField>
                        </td>
                        <td class="lbl" width="20%">
                            Order By</td>
                        <td width="30%">
                            <asp:DropDownList ID="cboOrderBy" CssClass="txtbox" runat="server" Width="158">
                                <asp:ListItem Value="0">VNo</asp:ListItem>
                                <asp:ListItem Value="1">Date</asp:ListItem>
                                <asp:ListItem Value="2">StockPoint</asp:ListItem>
                            </asp:DropDownList></td>    
                       
                    </tr>
                     <tr>
                        <td height="5" colspan="4">
                        </td>
                    </tr>
                    <tr>
                        <td class="lbl">
                            Part Number</td>
                        <td style="width: 220px">
                            <usrctrl:SearchList ID="usrctrlPartNumber" runat="server" maxlength="50" UsrCtrlWidth="280"
                                ListHeight="170" DelayTime="250" ItemSelectedJsFn="fnItemselectedPartNumber();"
                                WebServiceName="SearchList" WebFunctionName="GetItemData" UsrCtrlListWidth="275"
                                TabIndex="10" ValidateJsFn="fnPartNumberValidate();"></usrctrl:SearchList>
                            <asp:HiddenField ID="hidPartNumber" runat="server" />
                        </td>
                        <td class="lbl">
                            Item</td>
                        <td>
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
                        
                        <td colspan="3">
                        </td>
                        <td width="30%">
                            <asp:CheckBox ID="chkDetailed" runat="server" onClick="fnchkDetail();" Text="Detailed" CssClass="lbl_chk"></asp:CheckBox></td>
                    </tr>
                    <tr>
                        <td height="10" colspan="4">
                        </td>
                    </tr>
                    <tr>
                        <td align="center" colspan="4">
                            <asp:Button ID="btnSearch" runat="server" CssClass="btn" Text="Search" OnClientClick="return fnvalidate();"></asp:Button>&nbsp;
                            <asp:Button
                                ID="btnClear" runat="server" CssClass="btn" Text="Clear"></asp:Button></td>
                    </tr>
                    <tr>
                        <td height="20" colspan="4">
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td>
                <table>
                    <tr>
                        <td width="50">
                        </td>
                        <td>
                            <CR:CrystalReportViewer ID="crvStockOutSP" runat="server" AutoDataBind="true" 
                                EnableDrillDown="False" HasToggleGroupTreeButton="False" ToolPanelView="None" />
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td>
            </td>
        </tr>
    </table>
    <br />
</asp:Content>
