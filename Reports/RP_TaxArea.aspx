<%@ Page Language="VB" MasterPageFile="~/General/MasterPage.master" AutoEventWireup="false" CodeFile="RP_TaxArea.aspx.vb" Inherits="Reports_RP_TaxArea" Title="Tax Area Report" %>

<%@ Register Assembly="CrystalDecisions.Web, Version=13.0.2000.0, Culture=neutral, PublicKeyToken=692fbea5521e1304" Namespace="CrystalDecisions.Web" TagPrefix="CR" %>
<%@ Register TagPrefix="usrctrl" TagName="SearchList" Src="~/Usr_Ctrl/UsrCtrl_SearchListVer2.ascx" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script language='javascript' src="../js/RP_TextListSearch.js?v=1.3"></script>
    <br />
    <asp:ScriptManager ID="ScriptManager1" EnablePartialRendering="true" runat="server">
        <Services>
            <asp:ServiceReference Path="~/webservice/ReportSearchList.asmx"></asp:ServiceReference>
        </Services>
    </asp:ScriptManager>
    <table border="0" cellpadding="0" cellspacing="0" width="800" align="center" class="bor_table">
        <tr>
            <td class="head">Tax Area Report</td>
        </tr>
        <tr>
            <td height="20">
              
                <asp:HiddenField ID="hidTaxArea" runat="server" />
                 <asp:HiddenField ID="hidTaxAreaID" runat="server" />
                   
            </td>
        </tr>
        <tr>
            <td>
                <table border="0" cellpadding="0" cellspacing="0" width="800">
                    <tr>
                        <td class="lbl" width="270">Tax Area</td>
                        <td width="530">
                            <usrctrl:SearchList ID="usrctrlTaxArea" TabIndex="1" runat="server" MaxLength="50" UsrCtrlWidth="275" ListHeight="170" DelayTime="250" ItemSelectedJsFn="fnTaxAreaSelected();" WebServiceName="ReportSearchList" WebFunctionName="GetTaxAreaList" UsrCtrlListWidth="275" TextOnChangeJSFn="fnTaxAreaSelected();"></usrctrl:SearchList>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td height="20"></td>
        </tr>
        <tr>
            <td>
                <table border="0" cellpadding="0" cellspacing="0" width="120" align="center">
                    <tr>
                        <td>
                            <asp:Button runat="server" ID="btnSearch" CssClass="btn" Width="55" Text="Search" TabIndex="2"></asp:Button></td>
                        <td>
                            <asp:Button runat="server" ID="btnClear" CssClass="btn" Width="55" Text="Clear" TabIndex="3"></asp:Button></td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td height="20"></td>
        </tr>
        <tr>
            <td align="center">
                <asp:Label ID="lblerrmsg" runat="server" CssClass="error_msg"></asp:Label></td>
        </tr>
        <tr>
            <td>
                <table border="0" cellpadding="0" cellspacing="0" width="800">
                    <tr>
                        <td width="30"></td>
                        <td>
                            <CR:CrystalReportViewer ID="TaxArea" runat="server" AutoDataBind="true" HasSearchButton="False" HasToggleGroupTreeButton="False" ToolPanelView="None"/>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td height="20"></td>
        </tr>
    </table>
    <br />
</asp:Content>
