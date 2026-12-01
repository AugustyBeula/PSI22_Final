<%@ Page Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false" CodeFile="RP_InputVatReg.aspx.vb" Inherits="Reports_RP_InputVatReg" Title="Tax Report" %>

<%@ Register Assembly="CrystalDecisions.Web, Version=13.0.2000.0, Culture=neutral, PublicKeyToken=692fbea5521e1304" Namespace="CrystalDecisions.Web" TagPrefix="CR" %>
<%@ Register TagPrefix="usrctrl" TagName="SearchList" Src="~/Usr_Ctrl/UsrCtrl_SearchListVer2.ascx" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script language='javascript' src="../js/RP_Date_RequestHandler.js" type="text/javascript"></script>
    <script language='javascript' src="../js/calendar.js" type="text/javascript"></script>
    <script language='javascript' src="../js/calendar-en.js" type="text/javascript"></script>
    <script language='javascript' src="../js/calendar-setup.js" type="text/javascript"></script>
    <script language='javascript' src="../js/calendar1.js" type="text/javascript"></script>
    <script language='javascript' src="../js/RP_DateCompare.js" type="text/javascript"></script>
    <script language='javascript' src="../js/ideavalidation.js" type="text/javascript"></script>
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
                <asp:Label ID="lbltitle" runat="server"></asp:Label></td>
        </tr>
        <tr>
            <td height="20">
                <asp:HiddenField ID="hidCurrDt" runat="server" />
                <asp:HiddenField ID="hidSupplier" runat="server" />
                <asp:HiddenField ID="hidItem" runat="server" />
                <asp:HiddenField ID="hidPartNumber" runat="server" />
                <asp:HiddenField ID="hidItemId" runat="server" />
                <asp:HiddenField ID="hidGenChange" runat="server" />
                <asp:HiddenField ID="hidFinStartDate" runat="server" />
                <asp:HiddenField ID="hidFinEndDate" runat="server" />
                <asp:HiddenField ID="hidDefaultEndDate" runat="server" />
            </td>
        </tr>
        <tr>
            <td>
                <table border="0" cellpadding="0" cellspacing="0" width="800" align="center">
                    <tr>
                        <!--left-->
                        <td width="400" valign="top">
                            <table border="0" cellpadding="0" cellspacing="0" width="350" align="right">
                                <tr>
                                    <td class="lbl">Date From</td>
                                    <td width="150">
                                        <input id="txtDateFrom" runat="server" class="txtbox_date" enabled="false" width="90px" maxlength="50" tabindex="1" borderwidth="1px" type="text" readonly="readOnly" />&nbsp;
                                        <button class="btn" id="btndtfrm" type="reset" causesvalidation="false" tabindex="2">...</button></td>
                                    <td class="lbl">To</td>
                                    <td width="150">
                                        <input id="txtDateTo" runat="server" borderwidth="1px" maxlength="50" width="90px" enabled="false" class="txtbox_date" type="text" readonly="readOnly" tabindex="3">&nbsp;
                                        <button class="btn" id="btnreqdt" type="reset" causesvalidation="false" tabindex="4">...</button>
                                    </td>
                                </tr>
                            </table>
                        </td>
                        <!--endleft-->
                        <!--right-->
                        <td width="400" valign="top">
                            <table border="0" cellpadding="0" cellspacing="0" width="350" align="right">
                                <tr>
                                    <td class="lbl">Tax</td>
                                    <td>
                                        <asp:DropDownList ID="cboVat" runat="server" CssClass="txtbox" TabIndex="5" Width="200"></asp:DropDownList></td>
                                </tr>
                            </table>
                        </td>
                        <!--endright-->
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
                            <asp:Button runat="server" ID="btnSearch" CssClass="btn" Text="Search" Width="55" TabIndex="17"></asp:Button></td>
                        <td>
                            <asp:Button runat="server" ID="btnClear" CssClass="btn" Text="Clear" Width="55" TabIndex="18"></asp:Button></td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td height="15"></td>
        </tr>
        <tr>
            <td align="center">
                <asp:Label runat="server" ID="lblErrMsg" CssClass="error_msg"></asp:Label></td>
        </tr>
        <tr>
            <td>
                <table border="0" cellpadding="0" cellspacing="0" width="853">
                    <tr>
                        <td width="20"></td>
                        <td>
                            <CR:CrystalReportViewer ID="InputVat" runat="server" AutoDataBind="true" HasSearchButton="False" HasToggleGroupTreeButton="False" EnableDrillDown="False" HasDrillUpButton="True"></CR:CrystalReportViewer>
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
