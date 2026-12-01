<%@ Page Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false"
    CodeFile="RP_DailyBalanceLedgerReport.aspx.vb" Inherits="FA_Reports_RP_DailyBalanceLedgerReport"
    Title="DailyBalanceLedger" %>

<%@ Register TagPrefix="usrctrl" TagName="SearchList" Src="~/Usr_Ctrl/UsrCtrl_SearchListVer2.ascx" %>
<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dxwgv" %>
<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dxtc" %>

<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dxe" %>
<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dxw" %>

<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dx" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <script language='JavaScript' src="../js/UsrCtrl.js" type='text/javascript'></script>

    <script language='javascript' src="../js/calendar.js" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar-en.js" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar-setup.js" type="text/javascript"></script>

    <script language='javascript' src="../js/DailyBalanceLedger.js?v=1.2" type="text/javascript"></script>

    <br />
    <asp:ScriptManager ID="ScriptManager1" EnablePartialRendering="true" runat="server">
        <Services>
            <asp:ServiceReference Path="~/webservice/FARepSearchList.asmx"></asp:ServiceReference>
        </Services>
    </asp:ScriptManager>
    <table border="0" cellpadding="0" cellspacing="0" width="1000" align="center" class="bor_table">
        <tr>
            <td>
                <table border="0" cellpadding="0" cellspacing="0" width="1100">
                    <tr>
                        <td width="70" class="head_lft">
                            <asp:CheckBox ID="chkfilter" Text="Filter" onclick="fnFilter()" runat="server" /></td>
                        <td class="head">
                            <asp:Label ID="lblHeader" Text="Daily Balance Ledger" runat="server"></asp:Label></td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td height="20">
                <asp:HiddenField ID="hidButtunStatus" runat="server" />
                <asp:HiddenField ID="hidLedger" runat="server" />
                <asp:HiddenField ID="hidLedgerID" runat="server" />
                <asp:HiddenField ID="hidFromDate" runat="server"></asp:HiddenField>
                <asp:HiddenField ID="hidToDate" runat="server"></asp:HiddenField>
            </td>
        </tr>
        <tr>
            <td>
                <asp:Panel ID="pnlFilter" runat="server" align="center" Width="100%">
                    <table>
                        <tr>
                            <td>
                                <table border="0" cellpadding="0" cellspacing="0" width="1000" align="center">
                                    <tr>
                                        <td width="500" valign="top">
                                            <table border="0" cellpadding="0" cellspacing="0" width="500">
                                                <tr>
                                                    <td class="lbl" width="100">Date From

                                                    </td>
                                                    <td width="130" align="left">
                                                        <table>
                                                            <tr>
                                                                <td>
                                                                    <input id="txtDateFrom" runat="server" class="txtbox_date" enabled="false" width="90px"
                                                                        maxlength="50" borderwidth="1px" type="text" readonly="readOnly" tabindex="1" />
                                                                </td>
                                                                <td>
                                                                    <button id="btnDtFrom" type="reset" causesvalidation="false" class="btn" tabindex="2">
                                                                        ...</button>
                                                                </td>
                                                            </tr>
                                                        </table>


                                                    </td>
                                                    <td class="lbl" width="30">To</td>
                                                    <td width="240" align="left">
                                                        <input id="txtDateTo" runat="server" class="txtbox_date" enabled="false" width="90px"
                                                            maxlength="50" borderwidth="1px" type="text" readonly="readOnly" tabindex="3" />&nbsp;
                                                        <button id="btnDtTo" type="reset" causesvalidation="false" class="btn" tabindex="4">
                                                            ...</button>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td height="5" colspan="4"></td>
                                                </tr>
                                                <tr>
                                                    <td class="lbl" width="100">Ledger Group</td>
                                                    <td colspan="3" width="400" align="left">
                                                        <asp:DropDownList ID="cboLedgerGroup" onchange="cboLedgerGroup_Click();" runat="server"
                                                            CssClass="txtbox" Width="270" TabIndex="8" Height="20">
                                                        </asp:DropDownList></td>
                                                </tr>
                                            </table>
                                        </td>
                                        <td width="500" valign="top">
                                            <table border="0" cellpadding="0" cellspacing="0" width="500">
                                                <tr>
                                                    <td width="10" colspan="4"></td>
                                                </tr>
                                                <tr>
                                                    <td class="lbl">Branches
                                                    </td>
                                                    <td align="left">
                                                        <asp:DropDownList ID="cboBranch" runat="server" CssClass="txtbox" Width="265" TabIndex="5">
                                                        </asp:DropDownList>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td height="5" colspan="4"></td>
                                                </tr>
                                                <tr>
                                                    <td class="lbl">Ledger</td>
                                                    <td colspan="2">
                                                        <usrctrl:SearchList ID="usrctrlLedger" TabIndex="7" runat="server" MaxLength="50"
                                                            UsrCtrlWidth="261" ListHeight="170" DelayTime="250" ItemSelectedJsFn="fnLedgerSelected();"
                                                            WebServiceName="FARepSearchList" WebFunctionName="GetDailyLedgerList" ValidateJsFn="fnValidateLedger();"
                                                            TextOnChangeJSFn="fnLedgerChanged();" UsrCtrlListWidth="261"></usrctrl:SearchList>
                                                    </td>
                                                </tr>
                                            </table>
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
                                            <asp:Button ID="btnSearch" OnClientClick="return btnSearch_Click();" CssClass="btn"
                                                runat="server" Text="Search" Width="55" TabIndex="16"></asp:Button></td>
                                        <td>
                                            <asp:Button ID="btnClear" OnClientClick="buttonStatus(2);" CssClass="btn" runat="server"
                                                Text="Clear" Width="55" TabIndex="17"></asp:Button></td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                        <tr>
                            <td height="20"></td>
                        </tr>
                    </table>
                </asp:Panel>
            </td>
        </tr>
        <tr>
            <td align="center">
                <asp:Label ID="lblErrMsg" runat="server" CssClass="error_msg"></asp:Label></td>
        </tr>
        <tr>
            <td colspan="4">
                <table border="0" cellpadding="0" cellspacing="0" align="center" width="1000">
                    <tr>
                        <td>
                            <asp:Panel ID="pnlGrid" ScrollBars="Horizontal" Width="1100" runat="server">
                                <asp:UpdatePanel ID="uplGrid" runat="server" UpdateMode="Conditional">
                                    <ContentTemplate>
                                        <dxwgv:ASPxGridView ID="gvwDailyLedgerBalance" KeyFieldName="FA_LedgerID" ClientInstanceName="gvwDailyLedgerBalance" runat="server" SettingsPager-PageSize="10" AutoGenerateColumns="True" Width="1100">
                                            <Columns>
                                                <dxwgv:GridViewDataTextColumn VisibleIndex="0" Visible="false" FieldName="FA_LedgerID" Caption="FA_LedgerID" Width="40px">
                                                    <HeaderStyle HorizontalAlign="Center" />
                                                    <CellStyle HorizontalAlign="Left">
                                                    </CellStyle>
                                                </dxwgv:GridViewDataTextColumn>
                                                <dxwgv:GridViewDataTextColumn FieldName="LedgerName" Caption="Ledger" VisibleIndex="4" Width="120">
                                                    <HeaderStyle HorizontalAlign="center" />
                                                    <CellStyle HorizontalAlign="Left">
                                                    </CellStyle>
                                                </dxwgv:GridViewDataTextColumn>
                                                <dxwgv:GridViewDataDateColumn Caption="VoucherDate" FieldName="VDate" VisibleIndex="2" PropertiesDateEdit-DisplayFormatString="dd-MMM-yyyy" Width="100" Settings-AllowAutoFilter="False">
                                                    <HeaderStyle HorizontalAlign="Center" />
                                                    <CellStyle HorizontalAlign="Left"></CellStyle>
                                                </dxwgv:GridViewDataDateColumn>
                                                <dxwgv:GridViewDataTextColumn FieldName="Debit" Caption="Debit" VisibleIndex="6" Width="75px">
                                                    <HeaderStyle HorizontalAlign="center" />
                                                    <CellStyle HorizontalAlign="Right">
                                                    </CellStyle>
                                                </dxwgv:GridViewDataTextColumn>
                                                <dxwgv:GridViewDataTextColumn FieldName="Credit" Caption="Credit" VisibleIndex="7" Width="35px">
                                                    <HeaderStyle HorizontalAlign="center" />
                                                    <CellStyle HorizontalAlign="Right">
                                                    </CellStyle>
                                                </dxwgv:GridViewDataTextColumn>
                                            </Columns>
                                            <SettingsLoadingPanel Mode="ShowOnStatusBar" />
                                            <settingscustomizationwindow enabled="True" />
                                            <Settings ShowFooter="True" ShowFilterRow="True" ShowFilterBar="Visible" ShowFilterRowMenu="True" ShowGroupPanel="True" ShowHeaderFilterButton="True" />
                                            <SettingsBehavior ColumnResizeMode="Control" />
                                        </dxwgv:ASPxGridView>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </asp:Panel>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td>
                <table cellspacing="0" cellpadding="0" border="0" align="center" width="100%">
                    <tr>
                        <td>
                            <dxwgv:ASPxGridViewExporter ID="gveDailyLedgerBalance" GridViewID="gvwDailyLedgerBalance"
                                runat="server">
                            </dxwgv:ASPxGridViewExporter>
                        </td>
                    </tr>
                    <tr>
                        <td height="10"></td>
                    </tr>
                    <tr>
                        <td>
                            <table border="0" cellpadding="0" cellspacing="0" width="540" align="center">
                                <tr>
                                    <%--<td class="lbl">
                                        <asp:Label ID="lblEMode" runat="server" Text="Export Mode" Width="80"></asp:Label>
                                    </td>--%>
                                    <td>
                                        <%-- <asp:DropDownList ID="cboEMode" runat="server" CssClass="txtbox" Width="125" Height="20">
                                            <asp:ListItem Value="0">Master</asp:ListItem>
                                            <asp:ListItem Value="1">Master &amp; Detail</asp:ListItem>
                                        </asp:DropDownList>--%>
                                    </td>
                                    <td class="lbl">
                                        <asp:Label ID="lblEType" runat="server" Text="Export Type" Width="80"></asp:Label></td>
                                    <td>
                                        <asp:DropDownList ID="cboExport" runat="server" CssClass="txtbox" Width="125" Height="20">
                                            <asp:ListItem Text="Select" Value="-1"></asp:ListItem>
                                            <asp:ListItem Text="Csv" Value="1"></asp:ListItem>
                                            <asp:ListItem Text="Pdf" Value="2"></asp:ListItem>
                                            <asp:ListItem Text="Xls" Value="3"></asp:ListItem>
                                            <asp:ListItem Text="Rtf" Value="4"></asp:ListItem>
                                        </asp:DropDownList>
                                        <asp:Button runat="server" ID="btn_Export" CssClass="btn" Text="Export" TabIndex="8"></asp:Button>
                                    </td>
                                    <%--<td>
                                        <asp:Button CssClass="btn" ID="btnPrint" Text="Print" runat="server" /></td>--%>
                                </tr>
                            </table>
                        </td>
                    </tr>
                    <%--<tr>
<td>

 <dxe:ASPxButton ID="ASPxButton1" runat="server" Text="Show Loading Panel" AutoPostBack="False">
    <ClientSideEvents Click="function(s, e) {
    Callback.PerformCallback();
    LoadingPanel.Show();
}" /></dxe:ASPxButton>
</td>
</tr>
                    --%>
                    <tr>
                        <td height="15" colspan="4"></td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td height="20"></td>
        </tr>
    </table>
    <br />
    <asp:SqlDataSource ID="DSrcDailyLedgerBalance" runat="server" ConnectionString="<%$ appSettings:Connectioninfo %>"
        ProviderName="System.Data.OleDb" SelectCommand="URP_FA_00002_LedgerDailyBalance"
        SelectCommandType="storedProcedure">
        <SelectParameters>
            <asp:Parameter Name="CompanyID" DbType="Int32" DefaultValue="-4" />
            <asp:SessionParameter Name="FA_BranchID" DbType="Int32" DefaultValue="-4" />
            <asp:SessionParameter Name="FinYear" DbType="Int32" DefaultValue="-4" />
            <asp:Parameter Name="FDate" DbType="date" DefaultValue="-4" />
            <asp:Parameter Name="TDate" DbType="date" DefaultValue="-4" />
            <asp:Parameter Name="FA_LedgerID" DbType="Int32" DefaultValue="-4" />
        </SelectParameters>
    </asp:SqlDataSource>
</asp:Content>
