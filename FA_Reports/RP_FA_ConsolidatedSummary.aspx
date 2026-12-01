<%@ Page Language="VB" AutoEventWireup="false" MasterPageFile="~/General/Transaction.master" CodeFile="RP_FA_ConsolidatedSummary.aspx.vb" Inherits="FA_Reports_RP_FA_ConsolidatedSummary" Title="Consolidated Summary" %>

<%@ Register Assembly="CrystalDecisions.Web, Version=13.0.2000.0, Culture=neutral, PublicKeyToken=692fbea5521e1304" Namespace="CrystalDecisions.Web" TagPrefix="CR" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script language='javascript' src="../js/RP_Date_RequestHandler.js" type="text/javascript"></script>
    <script language='javascript' src="../js/calendar.js" type="text/javascript"></script>
    <script language='javascript' src="../js/calendar-en.js" type="text/javascript"></script>
    <script language='javascript' src="../js/calendar-setup.js" type="text/javascript"></script>
    <script language='javascript' src="../js/calendar1.js" type="text/javascript"></script>
    <script language='javascript' src="../js/RP_FA_ConsolidatedSummary.js" type="text/javascript"></script>
    <script language='javascript' src="../js/ideavalidation.js" type="text/javascript"></script>
    <br />
    <asp:ScriptManager ID="ScriptManager1" EnablePartialRendering="true" runat="server">
    </asp:ScriptManager>
    <table border="0" cellpadding="0" cellspacing="0" width="800" class="bor_table" align="center">
        <tr>
            <td class="head">Consolidated Summary</td>
        </tr>
        <tr>
            <td height="20">
                <asp:HiddenField ID="hidFinStartDate" runat="server" />
                <asp:HiddenField ID="hidFinEndDate" runat="server" />
            </td>
        </tr>
        <tr>
            <td>
                <table border="0" cellpadding="0" cellspacing="0" width="800" align="center">
                    <tr>
                        <td width="20"></td>
                        <td width="450" valign="top">
                            <table border="0" cellpadding="0" cellspacing="0" width="450">
                                <tr>
                                    <td class="lbl">Month
                                    </td>
                                    <td>

                                        <asp:DropDownList ID="ddlmonth" runat="server" CssClass="txtbox" TabIndex="1" AutoPostBack="true">
                                            <asp:ListItem Text="Select" Value="-1"></asp:ListItem>
                                            <asp:ListItem Text="Jan" Value="1"></asp:ListItem>
                                            <asp:ListItem Text="Feb" Value="2"></asp:ListItem>
                                            <asp:ListItem Text="Mar" Value="3"></asp:ListItem>
                                            <asp:ListItem Text="Apr" Value="4"></asp:ListItem>
                                            <asp:ListItem Text="May" Value="5"></asp:ListItem>
                                            <asp:ListItem Text="Jun" Value="6"></asp:ListItem>
                                            <asp:ListItem Text="Jul" Value="7"></asp:ListItem>
                                            <asp:ListItem Text="Aug" Value="8"></asp:ListItem>
                                            <asp:ListItem Text="Sep" Value="9"></asp:ListItem>
                                            <asp:ListItem Text="Oct" Value="10"></asp:ListItem>
                                            <asp:ListItem Text="Nov" Value="11"></asp:ListItem>
                                            <asp:ListItem Text="Dec" Value="12"></asp:ListItem>
                                        </asp:DropDownList>

                                    </td>
                                    <td colspan="2">&nbsp;
                                    </td>
                                </tr>
                                <tr>
                                    <td height="7" colspan="4"></td>
                                </tr>
                                <tr>
                                    <td class="lbl" width="100">Date From</td>
                                    <td width="130">
                                        <input id="txtDateFrom" runat="server" class="txtbox_date" enabled="false" maxlength="50" borderwidth="1px" type="text" readonly="readOnly" tabindex="1" />&nbsp;
                                        <button id="btndtfrm" type="reset" causesvalidation="false" class="btn" tabindex="2">...</button>
                                    </td>
                                    <td class="lbl" width="20">To</td>
                                    <td width="210">
                                        <input id="txtDateTo" runat="server" borderwidth="1px" maxlength="50" enabled="false" class="txtbox_date" type="text" readonly="readOnly" tabindex="3">&nbsp;
                                        <button id="btnreqdt" type="reset" causesvalidation="false" class="btn" tabindex="4">...</button>
                                    </td>
                                </tr>
                                <tr>
                                    <td height="5" colspan="4"></td>
                                </tr>
                                <tr>
                                    <td class="lbl">Ledger Types</td>
                                    <td colspan="3">
                                        <asp:DropDownList ID="cboLedgerTypes" runat="server" CssClass="txtbox" Width="258" TabIndex="6">
                                            <asp:ListItem Text="All" Value="-1"></asp:ListItem>
                                        </asp:DropDownList>
                                    </td>
                                </tr>
                            </table>
                        </td>
                        <td width="300" valign="top">
                            <table border="0" cellpadding="0" cellspacing="0" width="300">
                                <tr>
                                    <td class="lbl">Branch</td>
                                    <td>
                                        <asp:DropDownList ID="cboBranch" runat="server" CssClass="txtbox" Width="200" TabIndex="5">
                                            <asp:ListItem Text="All" Value="-1"></asp:ListItem>
                                        </asp:DropDownList>
                                    </td>
                                </tr>
                                <tr>
                                    <td height="5" colspan="2"></td>
                                </tr>
                                <tr>
                                    <td></td>
                                    <td class="lbl_chk">
                                        <asp:CheckBox ID="chkHideZeroValues" runat="server" Text="Hide Zero Values" TabIndex="7" /></td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td height="15"></td>
        </tr>
        <tr>
            <td>
                <table border="0" cellpadding="0" cellspacing="0" width="120" align="center">
                    <tr>
                        <td>
                            <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="btn" Width="55" TabIndex="8" /></td>
                        <td>
                            <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="btn" Width="55" TabIndex="9" /></td>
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
                            <CR:CrystalReportViewer ID="crvConsolidatedSummary" runat="server" AutoDataBind="true" HasGotoPageButton="True" HasSearchButton="False" HasToggleGroupTreeButton="False" HyperlinkTarget="_new" ToolPanelView="None" />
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
