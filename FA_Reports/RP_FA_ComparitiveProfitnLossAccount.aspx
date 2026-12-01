<%@ Page Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false"
    CodeFile="RP_FA_ComparitiveProfitnLossAccount.aspx.vb" Inherits="FA_Reports_RP_FA_ComparitiveProfitnLossAccount"
    Title="ComparitiveProfitnLossAccountYearWise" %>

<%@ Register Assembly="CrystalDecisions.Web, Version=13.0.2000.0, Culture=neutral, PublicKeyToken=692fbea5521e1304"
    Namespace="CrystalDecisions.Web" TagPrefix="CR" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <script language='javascript' src="../js/RP_Date_RequestHandler.js" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar.js" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar-en.js" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar-setup.js" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar1.js" type="text/javascript"></script>

    <script language='javascript' src="../js/ideavalidation.js" type="text/javascript"></script>

    <script language='javascript' src="../js/RP_FA_ConsolidatedSummary.js?v=1.1" type="text/javascript"></script>
    <br />
    <asp:ScriptManager ID="ScriptManager1" EnablePartialRendering="true" runat="server">
    </asp:ScriptManager>
    <table border="0" cellpadding="0" cellspacing="0" width="853" align="center" class="bor_table">
        <tr>
            <td class="head">
                Comparitive Profit and Loss Account Year Wise
            </td>
        </tr>
        <tr>
            <td height="20">
                <asp:HiddenField ID="hidFinStartDate" runat="server" />
                <asp:HiddenField ID="hidFinEndDate" runat="server" />
                <asp:HiddenField ID="hidCurrDt" runat="server"/>
                <asp:HiddenField ID="hidDefaultEndDate" runat="server" />
                
            </td>
        </tr>
        <tr>
            <td>
                <table border="0" cellpadding="0" cellspacing="0" width="1000" align="center">
                    <tr>
                        <td class="lbl">
                            Branch
                        </td>
                        <td style="margin-left: 120px; width: 160px;">
                            <asp:DropDownList ID="cboBranch" runat="server" CssClass="txtbox" TabIndex="1">
                                <asp:ListItem Text="All" Value="-1"></asp:ListItem>
                            </asp:DropDownList>
                        </td>
                        <%-- <td height="15">
                        </td>
                        --%>
                        <td class="lbl" width="30">
                            From
                        </td>
                        <td width="130">
                            <table>
                                <tr>
                                    <td style="padding-top:20px;">
                                        <input id="txtDateFrom" runat="server" class="txtbox_date" enabled="false" maxlength="50"
                                borderwidth="1px" type="text" readonly="readOnly" tabindex="2" />&nbsp;
                                    </td>
                                    <td>
                                        <button id="btndtfrm" type="reset" causesvalidation="false" class="btn" tabindex="3">...</button>
                                    </td>
                                </tr>
                            </table>
                        </td>
                        <td class="lbl" width="30">
                            To
                        </td>
                        <td width="130">
                            <table>
                                <tr>
                                    <td style="padding-top:20px;">
                                        <input id="txtDateTo" runat="server" borderwidth="1px" maxlength="50" enabled="false"
                                class="txtbox_date" type="text" readonly="readOnly" tabindex="4">&nbsp;
                                    </td>
                                    <td>
                                        <button id="btnreqdt" type="reset" causesvalidation="false" class="btn" tabindex="5">...</button>
                                    </td>
                                </tr>
                            </table>
                        </td>
                        <td height="15">
                        </td>
                         <td class="lbl" width="80">
                            Ledger Group
                        </td>
                        <td style="margin-left: 120px; width: 160px;">
                            <asp:DropDownList ID="cboLedgerGroup" runat="server" CssClass="txtbox" TabIndex="1">
                                <asp:ListItem Text="All" Value="-1"></asp:ListItem>
                            </asp:DropDownList>
                        </td>
                        <td>
                            <asp:CheckBox ID="chkHideZeroValues" runat="server" Text="Hide Zero Values" TabIndex="6"
                                CssClass="lbl_chk" />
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
                <table border="0" cellpadding="0" cellspacing="0" width="100" align="center" class="bor_table">
                    <tr>
                        <td >
                            <asp:CheckBox ID="chkDetailed" runat="server" Text="Detailed" CssClass="lbl_chk"
                                TabIndex="7" />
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
            <td style="height: 19px">
                <table border="0" cellpadding="0" cellspacing="0" width="120" align="center">
                    <tr>
                        <td>
                            <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="btn" Width="55"
                                TabIndex="8"/>
                        </td>
                        <td>
                            <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="btn" Width="55" TabIndex="9" />
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td height="15" colspan="4">
            </td>
        </tr>
        <tr>
            <td style="height: 15px">
            </td>
        </tr>
        <tr>
            <td align="center">
                <asp:Label ID="lblerrmsg" runat="server" CssClass="error_msg"></asp:Label>
            </td>
        </tr>
        <tr>
            <td>
                <table border="0" cellpadding="0" cellspacing="0" width="800">
                    <tr>
                        <td width="60">
                        </td>
                        <td>
                            <CR:CrystalReportViewer ID="crvProfitnLoss" runat="server" AutoDataBind="true" 
                                HasGotoPageButton="True" HasSearchButton="False" HasToggleGroupTreeButton="False"
                                HyperlinkTarget="_blank" ToolPanelView="None"   />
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
    <br />
</asp:Content>
