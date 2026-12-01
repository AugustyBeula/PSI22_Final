<%@ Page Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false"
    CodeFile="RP_FA_Outstandings.aspx.vb" Inherits="FA_Reports_RP_FA_Outstandings"
    Title="FA - Outstandings" %>

<%@ Register Assembly="CrystalDecisions.Web, Version=13.0.2000.0, Culture=neutral, PublicKeyToken=692fbea5521e1304"
    Namespace="CrystalDecisions.Web" TagPrefix="CR" %>
    <%@ Register TagPrefix="usrctrl" TagName="SearchList" Src="~/Usr_Ctrl/UsrCtrl_SearchListVer2.ascx" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <script language='javascript' src="../js/RP_Date_RequestHandler.js" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar.js" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar-en.js" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar-setup.js" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar1.js" type="text/javascript"></script>

    <script language='javascript' src="../js/ideavalidation.js" type="text/javascript"></script>
<%--
    <script language='javascript' src="../js/RP_FA_BalanceSheet.js" type="text/javascript"></script>--%>
    
    <script language='javascript' src="../js/OutstandingcustomerGroup.js" type="text/javascript"></script>

    <br />
    <asp:ScriptManager ID="ScriptManager1" EnablePartialRendering="true" runat="server">
    <Services>
            <asp:ServiceReference Path="~/webservice/FARepSearchList.asmx"></asp:ServiceReference>
        </Services>
    </asp:ScriptManager>
    <table border="0" cellpadding="0" cellspacing="0" width="950" align="center" class="bor_table">
        <tr>
            <td class="head">
                Outstandings
            </td>
        </tr>
        <tr>
            <td height="20">
                <asp:HiddenField ID="hidFinStartDate" runat="server" />
                <asp:HiddenField ID="hidFinEndDate" runat="server" />
                <asp:HiddenField ID="hidCusGroupLedger" runat="server" />
                <asp:HiddenField ID="hidCusGroupLedgerID" runat="server" />
            </td>
        </tr>
        <tr>
            <td>
                <table border="0" cellpadding="0" cellspacing="0" width="950" align="center">
                    <tr>
                        <td class="lbl" width="100">
                            As on Date
                        </td>
                        <td width="130">
                            <input id="txtDateFrom" runat="server" class="txtbox_date" enabled="false" maxlength="50"
                                borderwidth="1px" type="text" readonly="readOnly" tabindex="1" />&nbsp;
                            <button id="btndtfrm" type="reset" causesvalidation="false" class="btn" tabindex="2">
                                    ...</button>
                        </td>
                        <td class="lbl" width="100">
                            Outstandings
                        </td>
                        <td width="110">
                            <asp:DropDownList ID="cboOutstandings" runat="server" CssClass="txtbox" Width="104"
                                TabIndex="3">
                                <asp:ListItem Text="Receivable" Value=">"></asp:ListItem>
                                <asp:ListItem Text="Payable" Value="<"></asp:ListItem>
                            </asp:DropDownList>
                        </td>
                        <td class="lbl" width="100">
                            Branch
                        </td>
                        <td width="260">
                            <asp:DropDownList ID="cboBranch" runat="server" CssClass="txtbox" Width="185" TabIndex="4">
                                <asp:ListItem Text="All" Value="-1"></asp:ListItem>
                            </asp:DropDownList>
                        </td>
                    </tr>
                    <tr>
                        <td height="5" colspan="6">
                        </td>
                    </tr>
                    <tr>
                        <td class="lbl">
                            Ledger Group
                        </td>
                        <td colspan="3">
                            <asp:UpdatePanel ID="pnlLedgerGroup" runat="Server" UpdateMode="Conditional">
                                <ContentTemplate>
                                    <asp:DropDownList ID="cboLedgerGroup" TabIndex="5" runat="server" Width="338" CssClass="txtbox">
                                        <asp:ListItem Text="All" Value="-1"></asp:ListItem>
                                    </asp:DropDownList>
                                </ContentTemplate>
                                <Triggers>
                                    <asp:AsyncPostBackTrigger ControlID="cboShow" EventName="SelectedIndexChanged"></asp:AsyncPostBackTrigger>
                                </Triggers>
                            </asp:UpdatePanel>
                        </td>
                        <td class="lbl">
                            Show ?
                        </td>
                        <td>
                            <asp:DropDownList ID="cboShow" runat="server" CssClass="txtbox" Width="185" TabIndex="6"
                                AutoPostBack="True">
                                <asp:ListItem Text="All" Value="-1"></asp:ListItem>
                                <asp:ListItem Text="Receivable Parties" Value="4"></asp:ListItem>
                                <asp:ListItem Text="Payable Parties" Value="3"></asp:ListItem>
                            </asp:DropDownList>
                        </td>
                        
                        <tr>
                            <td height="5" colspan="6">
                            </td>
                        </tr>
                        <tr>
                            <td class="lbl">
                                Ledger
                            </td>
                            <td colspan="3">
                                <asp:UpdatePanel ID="pnlLedger" runat="Server" UpdateMode="Conditional">
                                    <ContentTemplate>
                                        <asp:TextBox ID="txtLedger" runat="Server" CssClass="txtbox" Width="338" TabIndex="7"></asp:TextBox>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </td>
                       
                            <td class="lbl">
                                Customer Group
                            </td>
                            <td>
                                <table border="0" cellpadding="0" cellspacing="0" width="185">
                                    <tr>
                                        <td width="185">
                                            <usrctrl:searchlist id="usrctrlCustomer" tabindex="8" runat="server" maxlength="50"
                                                usrctrlwidth="180" listheight="170" delaytime="250" itemselectedjsfn="fnCusGroupLedgerSelected();"
                                                webservicename="FARepSearchList" webfunctionname="GetGroupBasedLedgerList" validatejsfn="fnValidateCusGroupLedger();"
                                                textonchangejsfn="fnCusGroupLedgerChanged();" usrctrllistwidth="276"></usrctrl:searchlist>
                                        </td>
                                    </tr>
                                </table>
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
                <table border="0" cellpadding="0" cellspacing="0" width="190" align="center" class="bor_table">
                    <tr>
                        <td height="7" colspan="2">
                        </td>
                    </tr>
                    <tr>
                        <td class="lbl">
                            Order By
                        </td>
                        <td>
                            <asp:DropDownList ID="cboOrderBy" runat="server" CssClass="txtbox" Width="110" TabIndex="8">
                                <asp:ListItem Text="Name" Value="1"></asp:ListItem>
                                <asp:ListItem Text="Amount ASC" Value="2"></asp:ListItem>
                                <asp:ListItem Text="Amount DESC" Value="3"></asp:ListItem>
                            </asp:DropDownList>
                        </td>
                    </tr>
                    <tr>
                        <td height="7" colspan="2">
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
                        <td>
                            <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="btn" Width="55"
                                TabIndex="9" />
                        </td>
                        <td>
                            <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="btn" Width="55" TabIndex="10" />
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
                <table border="0" cellpadding="0" cellspacing="0" width="950">
                    <tr>
                        <td width="60">
                        </td>
                        <td>
                            <CR:CrystalReportViewer ID="crvOutstandings" runat="server" AutoDataBind="true" 
                                HasGotoPageButton="True" HasSearchButton="False" HasToggleGroupTreeButton="False"
                                HyperlinkTarget="_blank" ToolPanelView="None"  />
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
