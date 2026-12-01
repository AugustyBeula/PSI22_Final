<%@ Page Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false" CodeFile="RP_EventLogReport.aspx.vb" Inherits="Reports_RP_EventLogReport" %>

<%@ Register TagPrefix="usrctrl" TagName="Header" Src="~/Usr_Ctrl/UsrCtrk_ItemSearchQuery_Stock_Property.ascx" %>
<%@ Register Assembly="DevExpress.Web.v19.2" Namespace="DevExpress.Web"
    TagPrefix="dxe" %>
<%@ Register TagPrefix="usrctrl" TagName="SearchList" Src="~/Usr_Ctrl/UsrCtrl_SearchListVer2.ascx" %>

<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dxwgv" %>

<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dxtc" %>
<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dxw" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script language='javascript' src="../js/RP_Date_RequestHandler.js" type="text/javascript"></script>
    <script language='javascript' src="../js/calendar.js" type="text/javascript"></script>
    <script language='javascript' src="../js/calendar-en.js" type="text/javascript"></script>
    <script language='javascript' src="../js/calendar-setup.js" type="text/javascript"></script>
    <script language='javascript' src="../js/calendar1.js" type="text/javascript"></script>
    <script language='javascript' src="../js/RP_DateCompare.js" type="text/javascript"></script>
    <script language='javascript' src="../js/ideavalidation.js" type="text/javascript"></script>
    <script language='javascript' src="../js/RP_EventLogReport.js" type="text/javascript"></script>
    <br />
    <asp:ScriptManager ID="ScriptManager1" EnablePartialRendering="true" runat="server">
        <Services>
            <asp:ServiceReference Path="~/webservice/SearchList.asmx"></asp:ServiceReference>
        </Services>
    </asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanelSecond" runat="server" UpdateMode="Conditional" ChildrenAsTriggers="false">
        <ContentTemplate>
            <table border="0" cellpadding="0" cellspacing="0" width="1090" align="center" class="bor_table">
                <tr>
                    <td class="head">Event Log Report</td>
                </tr>
                <tr>
                    <td height="20">
                        <asp:HiddenField ID="hidCurrDt" runat="server" />
                        <asp:HiddenField ID="hidExecname" runat="server" />
                        <asp:HiddenField ID="hidExec" runat="server" />
                        <asp:HiddenField ID="hidFormID" runat="server" />
                        <asp:HiddenField ID="hidForm" runat="server" />
                        <asp:HiddenField ID="hidFinStartDate" runat="server" />
                        <asp:HiddenField ID="hidFinEndDate" runat="server" />
                        <asp:HiddenField ID="hidBranchID" runat="server" />
                    </td>
                </tr>
                <tr>
                    <td>
                        <table border="0" cellpadding="0" cellspacing="0" width="1090">
                            <tr>
                                <!--left-->
                                <td width="400" valign="top">
                                    <table border="0" cellpadding="0" cellspacing="0" width="400">
                                        <tr>
                                            <td class="lbl">Date From</td>
                                            <td>
                                                <input id="txtDateFrom" runat="server" width="90px" maxlength="50" readonly="readonly" borderwidth="1px" class="txtbox_date" type="text" tabindex="1" />&nbsp;
                                        <button id="btndtfrm" type="reset" causesvalidation="false" class="btn" tabindex="2">...</button></td>
                                            <td class="lbl">To</td>
                                            <td>
                                                <input id="txtDateTo" runat="server" width="90px" maxlength="50" readonly="readonly" borderwidth="1px" class="txtbox_date" type="text" tabindex="3" />&nbsp;
                                        <button id="btnreqdt" type="reset" causesvalidation="false" class="btn" tabindex="4">...</button></td>
                                        </tr>
                                        <tr>
                                            <td height="3" colspan="4"></td>
                                        </tr>
                                        <tr>
                                            <td class="lbl">Transaction</td>
                                            <td>
                                                <usrctrl:SearchList ID="usrctrlForm" runat="server" MaxLength="50" UsrCtrlWidth="100" ListHeight="170" DelayTime="250" ItemSelectedJsFn="fnFormSelected();" WebServiceName="SearchList" WebFunctionName="fnEventLogFormName" UsrCtrlListWidth="275" TabIndex="7"></usrctrl:SearchList>
                                            </td>
                                            <td class="lbl">Activity</td>
                                            <td>
                                                <asp:DropDownList ID="cboActivity" runat="server" CssClass="txtbox" TabIndex="8" Width="104">
                                                    <asp:ListItem Text="All" Value="0"></asp:ListItem>
                                                    <asp:ListItem Text="ADD" Value="1"></asp:ListItem>
                                                    <asp:ListItem Text="UPDATE" Value="2"></asp:ListItem>
                                                    <asp:ListItem Text="DELETE" Value="3"></asp:ListItem>
                                                </asp:DropDownList>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td height="2" colspan="4"></td>
                                        </tr>
                                        <tr>
                                            <td class="lbl">Executive</td>
                                            <td colspan="3">
                                                <usrctrl:SearchList ID="usrctrlExec" runat="server" MaxLength="50" UsrCtrlWidth="286" ListHeight="170" DelayTime="250" ItemSelectedJsFn="fnExecutiveSelected();" WebServiceName="SearchList" WebFunctionName="fnBranchExecutiveName" UsrCtrlListWidth="280" TabIndex="9" ValidateJsFn="fnBrExecutiveSelected();"></usrctrl:SearchList>
                                            </td>
                                        </tr>

                                    </table>
                                </td>
                                <!--end left-->
                                <!--right-->
                                <td width="400" valign="top">
                                    <table border="0" cellpadding="0" cellspacing="0" width="400">
                                        <tr>
                                            <td class="lbl" width="100">V.No From</td>
                                            <td width="110">
                                                <asp:TextBox runat="server" ID="txtVoucherFrom" CssClass="txtbox" TabIndex="5" Width="100"></asp:TextBox></td>
                                            <td class="lbl" width="60">To</td>
                                            <td width="146">
                                                <asp:TextBox runat="server" ID="txtVoucherTo" CssClass="txtbox" TabIndex="6" Width="100"></asp:TextBox></td>
                                        </tr>
                                        <tr>
                                            <td height="6" colspan="4"></td>
                                        </tr>
                                        <tr>
                                            <td></td>
                                            <td class="error_msg">Ex:12/2008</td>
                                            <td></td>
                                            <td class="error_msg">Ex:12/2008</td>
                                        </tr>
                                        <tr>
                                            <td height="11" colspan="4"></td>
                                        </tr>
                                        <tr>
                                            <td class="lbl">Branch</td>
                                            <td colspan="3">
                                                <asp:DropDownList ID="cboBranch" runat="server" CssClass="txtbox" TabIndex="10" Width="272" onchange="fnbrchange();"></asp:DropDownList></td>
                                        </tr>
                                        <tr>
                                            <td height="5" colspan="4"></td>
                                        </tr>
                                    </table>
                                </td>
                                <!--end right-->
                            </tr>
                        </table>
                    </td>
                </tr>
                <tr>
                    <td height="15"></td>
                </tr>
                <tr>
                    <td align="center">
                        <asp:Label ID="lblErrMsg" runat="server" CssClass="error_msg"></asp:Label></td>
                </tr>
                <tr>
                    <td>
                        <table border="0" cellpadding="0" cellspacing="0" width="120" align="center">
                            <tr>
                                <td>
                                    <asp:Button ID="btnSearch" runat="server" CssClass="btn" Text="Search" Width="55" TabIndex="11" OnClientClick="return fnvalidate();"></asp:Button></td>
                                <td>
                                    <asp:Button runat="server" CssClass="btn" ID="btnClear" Text="Clear" Width="55" TabIndex="12" OnClientClick="fnclear();" ></asp:Button></td>
                            </tr>
                        </table>
                    </td>
                </tr>
                <tr>
                    <td height="15"></td>
                </tr>
                <tr>
                    <td>
                        <table border="0" cellpadding="0" cellspacing="0" width="1090">
                            <tr>
                                <td width="100"></td>
                                <td>
                                    <asp:UpdatePanel ID="udppnlgrdEventLogctrl" runat="server" UpdateMode="Conditional">
                                        <ContentTemplate>
                                            <asp:Panel ID="pnlPendingPoDetails" runat="server">
                                                <dxwgv:ASPxGridView ID="gv_EventLogReportDetails" AutoGenerateColumns="false" ClientInstanceName="gv_EventLogReportDetails"
                                                    runat="server" KeyFieldName="ItemID" Width="1090">
                                                    <settingscustomizationwindow enabled="true" />
                                                    <Styles Cell-Wrap="True" Cell-CssClass="wrapASPxGrid" Row-Wrap="True" PreviewRow-Wrap="True">
                                                    </Styles>
                                                    <SettingsPager AlwaysShowPager="true" AllButton-Visible="true" PageSize="10" />
                                                    <Columns>
                                                        <dxwgv:GridViewDataColumn Caption="Transaction Name" FieldName="FormName" Width="140Px"
                                                            VisibleIndex="1">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Left">
                                                            </CellStyle>
                                                        </dxwgv:GridViewDataColumn>
                                                        <dxwgv:GridViewDataColumn Caption="Branch" FieldName="BranchName" Width="100Px" VisibleIndex="2">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Left">
                                                            </CellStyle>
                                                        </dxwgv:GridViewDataColumn>
                                                        <dxwgv:GridViewDataTextColumn FieldName="VNo" Caption="V.No / Year" VisibleIndex="3"
                                                            Width="100px">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Center">
                                                            </CellStyle>
                                                        </dxwgv:GridViewDataTextColumn>
                                                        <dxwgv:GridViewDataTextColumn Caption="Date &  Time" FieldName="DateTime" Width="100" VisibleIndex="4">
                                                            <Settings AllowAutoFilter="False" />
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Center">
                                                            </CellStyle>
                                                        </dxwgv:GridViewDataTextColumn>
                                                        <dxwgv:GridViewDataColumn Caption="Type of Activity" FieldName="Activity" Width="120Px"
                                                            VisibleIndex="5">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Left">
                                                            </CellStyle>
                                                        </dxwgv:GridViewDataColumn>
                                                        <dxwgv:GridViewDataColumn Caption="Executive Name" FieldName="ExecutiveName" Width="200Px" VisibleIndex="6">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Left">
                                                            </CellStyle>
                                                        </dxwgv:GridViewDataColumn>
                                                        <dxwgv:GridViewDataColumn Caption="Description" FieldName="Description" Width="350Px" VisibleIndex="7">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Left">
                                                            </CellStyle>
                                                        </dxwgv:GridViewDataColumn>
                                                    </Columns>
                                                    <Styles>
                                                        <Header BackColor="#3c7eae" Font-Bold="True" ForeColor="White">
                                                        </Header>
                                                        <AlternatingRow BackColor="#B1D6FA">
                                                        </AlternatingRow>
                                                        <Footer BackColor="#3c7eae">
                                                        </Footer>
                                                    </Styles>
                                                    <Settings ShowFilterRow="true" ShowGroupPanel="true" ShowFilterRowMenu="true" ShowFooter="true"
                                                        ShowFilterBar="Visible" ShowHeaderFilterButton="true" />
                                                    <Settings ShowGroupPanel="true" ShowHeaderFilterButton="true" />
                                                    <SettingsBehavior ColumnResizeMode="Control" />
                                                </dxwgv:ASPxGridView>
                                            </asp:Panel>
                                        </ContentTemplate>
                                    </asp:UpdatePanel>
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
                <tr>
                    <td height="15"></td>
                </tr>
            </table>
        </ContentTemplate>
    </asp:UpdatePanel>
    <center>
        <table>
            <tr>
                <td>
                    <asp:UpdateProgress ID="udpMsg" runat="server" AssociatedUpdatePanelID="UpdatePanelSecond">
                        <ProgressTemplate>
                            <div id="progressBackgroundFilter">
                            </div>
                            <div id="processMessage">
                                Loading…<br />
                                <br />
                                <img src="../images/Progress.gif" alt="" id="Progress" /></div>
                            &nbsp;
                        </ProgressTemplate>
                    </asp:UpdateProgress>
                    &nbsp;
                </td>
            </tr>
        </table>
    </center>
    <table cellspacing="0" cellpadding="0" border="0" align="center" width="400px">
        <tr>
            <td>
                <dxwgv:ASPxGridViewExporter ID="gvexp_EventLog" GridViewID="gv_EventLogReportDetails"
                    TopMargin="19" LeftMargin="19" RightMargin="19" BottomMargin="19" runat="server">
                    <PageHeader>
                        <Font Size="Smaller"></Font>
                    </PageHeader>
                    <PageFooter>
                        <Font Size="Smaller"></Font>
                    </PageFooter>
                </dxwgv:ASPxGridViewExporter>
            </td>
            <td class="lbl">&nbsp;
                <asp:Label ID="lblEType" runat="server" Width="80" Text="Export Type"></asp:Label>
            </td>
            <td>
                <asp:DropDownList ID="cboExport" runat="server" Width="125" CssClass="txtbox" TabIndex="16">
                    <asp:ListItem Text="Pdf" Value="1"></asp:ListItem>
                    <asp:ListItem Text="Xls" Value="2"></asp:ListItem>
                </asp:DropDownList>
                &nbsp;
                <asp:Button ID="btn_export" TabIndex="17" runat="server" CssClass="btn" Text="Export"></asp:Button>
            </td>
        </tr>
    </table>
    <br />
</asp:Content>
