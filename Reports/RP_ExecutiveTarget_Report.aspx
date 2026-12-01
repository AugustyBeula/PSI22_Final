<%@ Page Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false" CodeFile="RP_ExecutiveTarget_Report.aspx.vb" Inherits="Reports_RP_ExecutiveTarget_Report" Title="Executives Target" %>

<%@ Register Assembly="CrystalDecisions.Web, Version=13.0.2000.0, Culture=neutral, PublicKeyToken=692fbea5521e1304" Namespace="CrystalDecisions.Web" TagPrefix="CR" %>
<%@ Register TagPrefix="usrctrl" TagName="SearchList" Src="~/Usr_Ctrl/UsrCtrl_SearchListVer2.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="AMDVC" Src="~/Usr_Ctrl/usrctrl_GENAMDVC_RightsVer2.ascx" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script language='javascript' src="../js/UsrCtrl.js" type="text/javascript"></script>
    <script language='javascript' src="../js/ideavalidation.js" type="text/javascript"></script>
    <script language='javascript' src="../js/RP_ExeutiveTarget_Report.js" type="text/javascript"></script>

    <asp:ScriptManager ID="ScriptManager1" EnablePartialRendering="true" runat="server">
        <Services>
            <asp:ServiceReference Path="~/webservice/SearchList.asmx"></asp:ServiceReference>
        </Services>
    </asp:ScriptManager>
    <br />
    <%--<div>
<asp:UpdatePanel ID="UpdatePanelSecond" runat=server UpdateMode="Conditional"  ChildrenAsTriggers="false" >
<ContentTemplate>--%>
    <table border="0" cellpadding="0" cellspacing="0" width="853" align="center" class="bor_table">
        <tr>
            <td class="head">Executives Target Report</td>
        </tr>
        <tr>
            <td height="20"></td>
        </tr>
        <tr>
            <td>
                <table border="0" cellpadding="0" cellspacing="0" width="853">
                    <tr>
                        <!--left-->
                        <td valign="top" width="753">
                            <%--<asp:UpdatePanel ID="uplCtrlReport" runat=server UpdateMode="Conditional">
<ContentTemplate>--%>
                            <table border="0" cellpadding="0" cellspacing="0" width="753">
                                <tr>
                                    <td height="4" colspan="4">
                                        <asp:HiddenField ID="hidExecutiveID" runat="server" />
                                        <asp:HiddenField ID="hidExecutiveName" runat="server" />
                                    </td>
                                </tr>
                                <tr>
                                    <td class="lbl">Branch</td>
                                    <td colspan="4">
                                        <asp:DropDownList ID="cboBranch" onChange="" runat="server" CssClass="txtbox" Width="150" TabIndex="5">
                                            <asp:ListItem Text="All" Value="-1"></asp:ListItem>
                                        </asp:DropDownList>
                                    </td>

                                    <td class="lbl">Executive</td>
                                    <td colspan="4">
                                        <usrctrl:SearchList ID="usrctrlExecutive" TabIndex="3" runat="server" MaxLength="50" UsrCtrlListWidth="275" WebFunctionName="fnBranchExecutiveName" WebServiceName="SearchList" ItemSelectedJsFn="fnSelectItem();" DelayTime="250" ValidateJsFn="fnBranchingExecutiveSearch();" ListHeight="170" UsrCtrlWidth="275"></usrctrl:SearchList>
                                    </td>
                                    <td class="lbl">Report In</td>
                                    <td colspan="4">
                                        <asp:DropDownList ID="cboRptIn" onChange="" runat="server" CssClass="txtbox" Width="120" TabIndex="5">
                                            <asp:ListItem Value="-1" Text="Select">
                                            </asp:ListItem>
                                            <asp:ListItem Value="10000" Text="TenThousand">
                                            </asp:ListItem>
                                            <asp:ListItem Value="100000" Text="Lakh">
                                            </asp:ListItem>
                                            <asp:ListItem Value="10000000" Text="Crore">
                                            </asp:ListItem>
                                        </asp:DropDownList>
                                    </td>

                                    <%--<td class="lbl">Year</td>--%>
                                    <td colspan="4">
                                        <asp:DropDownList ID="cboFyear" onChange="" runat="server" CssClass="txtbox" Width="120" TabIndex="5">
                                        </asp:DropDownList>
                                    </td>
                                </tr>
                                <tr>
                                    <td height="3" colspan="4"></td>
                                </tr>
                            </table>
                            <%--</ContentTemplate>
</asp:UpdatePanel>--%>
                        </td>
                        <!--end left-->
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td height="15"></td>
        </tr>
        <tr>
            <td>
                <table border="0" cellpadding="0" cellspacing="0" width="853">
                    <tr>
                        <td width="120"></td>
                        <td></td>
                        <td width="80"></td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td height="15"></td>
        </tr>
        <tr>
            <td></td>
        </tr>
        <tr>
            <td height="15"></td>
        </tr>
        <tr>
            <td>
                <table border="0" cellpadding="0" cellspacing="0" width="120" align="center">
                    <tr>
                        <td>
                            <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="btn" Width="55" TabIndex="15" /></td>
                        <td>
                            <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="btn" Width="55" TabIndex="16" /></td>
                    </tr>
                </table>
            </td>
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
                <table border="0" cellpadding="0" cellspacing="0" width="1150">
                    <tr>
                        <td width="10"></td>
                        <td width="850">
                            <%--<asp:UpdatePanel ID="uplCryReport" runat=server UpdateMode="Conditional">
<ContentTemplate>--%>
                            <CR:CrystalReportViewer ID="crvExecTarget" runat="server" AutoDataBind="true" HasGotoPageButton="False" HasSearchButton="False" HasToggleGroupTreeButton="False" HyperlinkTarget="_blank" ToolPanelView="None" />
                            <%--</ContentTemplate>
</asp:UpdatePanel>--%>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td height="15"></td>
        </tr>
        <tr>
            <td class="hiddencol">
                <usrctrl:AMDVC ID="AMDVC" runat="server"></usrctrl:AMDVC>
            </td>
        </tr>
    </table>
    <%--</ContentTemplate>
</asp:UpdatePanel>
</div>--%>
    <br />
</asp:Content>

