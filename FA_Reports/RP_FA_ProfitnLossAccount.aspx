<%@ Page Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false" CodeFile="RP_FA_ProfitnLossAccount.aspx.vb" Inherits="FA_Reports_RP_FA_ProfitnLossAccount" Title="FA - Profit and Loss Account" %>

<%@ Register Assembly="CrystalDecisions.Web, Version=13.0.2000.0, Culture=neutral, PublicKeyToken=692fbea5521e1304" Namespace="CrystalDecisions.Web" TagPrefix="CR" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script language='javascript' src="../js/RP_Date_RequestHandler.js" type="text/javascript"></script>
    <script language='javascript' src="../js/calendar.js" type="text/javascript"></script>
    <script language='javascript' src="../js/calendar-en.js" type="text/javascript"></script>
    <script language='javascript' src="../js/calendar-setup.js" type="text/javascript"></script>
    <script language='javascript' src="../js/calendar1.js" type="text/javascript"></script>
    <script language='javascript' src="../js/ideavalidation.js" type="text/javascript"></script>
    <script language='javascript' src="../js/RP_FA_ConsolidatedSummary.js" type="text/javascript"></script>
    <br />
    <asp:ScriptManager ID="ScriptManager1" EnablePartialRendering="true" runat="server">
    </asp:ScriptManager>
    <table border="0" cellpadding="0" cellspacing="0" width="853" align="center" class="bor_table">
        <tr>
            <td class="head">Profit and Loss Account</td>
        </tr>
        <tr>
            <td height="20">
                <asp:HiddenField ID="hidFinStartDate" runat="server" />
                <asp:HiddenField ID="hidFinEndDate" runat="server" />
            </td>
        </tr>
        <tr>
            <td>
                <table border="0" cellpadding="0" cellspacing="0" width="780" align="center">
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
                        <td class="lbl" width="100">Branch</td>
                        <td width="210">
                            <asp:DropDownList ID="cboBranch" runat="server" CssClass="txtbox" Width="200" TabIndex="5">
                                <asp:ListItem Text="All" Value="-1"></asp:ListItem>
                            </asp:DropDownList>
                        </td>
                        <td width="130">
                            <asp:CheckBox ID="chkHideZeroValues" runat="server" Text="Hide Zero Values" TabIndex="6" CssClass="lbl_chk" /></td>
                    </tr>
                    <tr>
                        <td height="15"></td>
                    </tr>
                    <tr>
                        <td class="lbl" width="40">From</td>
                         <td width="200">
                            <input id="txtDateFrom" runat="server" class="txtbox_date" enabled="false" maxlength="50" borderwidth="1px" type="text" readonly="readOnly" tabindex="1" />
                            <button id="btndtfrm" type="reset" causesvalidation="false" class="btn" tabindex="2">...</button></td>
                         <td colspan="2">&nbsp;
                        </td>
                         <td class="lbl" width="40" >To</td>
                        <td width="200">
                            <input id="txtDateTo" runat="server" borderwidth="1px" maxlength="50" enabled="false" class="txtbox_date" type="text" readonly="readOnly" tabindex="3">
                            <button id="btnreqdt" type="reset" causesvalidation="false" class="btn" tabindex="4">...</button>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td height="15"></td>
        </tr>
        <tr>
            <td colspan="4">
                <table border="0" cellpadding="0" cellspacing="0" width="230" align="center" class="bor_table">
                    <tr>
                        <td height="3"></td>
                        <td width="1" bgcolor="#3c7eae"></td>
                        <td></td>
                    </tr>
                    <tr>
                        <td align="center">
                            <div id="divChkBranch" runat="server">
                                <asp:CheckBox ID="ChkBranchwise" onClick="fnChkBranchwiseChanged();" runat="server" Text="Branch Wise" TabIndex="7" CssClass="lbl_chk" />
                            </div>
                        </td>
                        <td width="1" bgcolor="#3c7eae"></td>
                        <td align="center">
                            <div id="divChkTrading" runat="server">
                                <asp:CheckBox ID="chkTradingPnL" onClick="fnChkTradingChanged();" runat="server" Text="Trading P&L" TabIndex="8" CssClass="lbl_chk" />
                            </div>
                        </td>
                    </tr>
                    <tr>
                        <td height="3"></td>
                        <td width="1" bgcolor="#3c7eae"></td>
                        <td></td>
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
                            <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="btn" Width="55" TabIndex="9" /></td>
                        <td>
                            <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="btn" Width="55" TabIndex="10" /></td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td height="15" colspan="4"></td>
        </tr>

        <tr>
            <td height="15"></td>
        </tr>
        <tr>
            <td align="center">
                <asp:Label ID="lblerrmsg" runat="server" CssClass="error_msg"></asp:Label></td>
        </tr>
        <tr>
            <td>
                <table border="0" cellpadding="0" cellspacing="0" width="800">
                    <tr>
                        <td width="60"></td>
                        <td>
                            <CR:CrystalReportViewer ID="crvProfitnLoss" runat="server" AutoDataBind="true" HasGotoPageButton="True" HasSearchButton="False" HasToggleGroupTreeButton="False" HyperlinkTarget="_blank" ToolPanelView="None"  />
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
