<%@ Page Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false" CodeFile="Rp_ReferenceWiseOutstanding.aspx.vb" Inherits="FA_Reports_Rp_ReferenceWiseOutstanding" Title="Referencewise Outstanding" %>

<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dxwgv" %>
<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dxe" %>

<%@ Register TagPrefix="usrctrl" TagName="SearchList" Src="~/Usr_Ctrl/UsrCtrl_SearchListVer2.ascx" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script language='javascript' src="../js/RP_Date_RequestHandler.js" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar.js" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar-en.js" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar-setup.js" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar1.js" type="text/javascript"></script>

    <script language='javascript' src="../js/ideavalidation.js" type="text/javascript"></script>
    <%--
    <script language='javascript' src="../js/Rp_AgeingOutstanding.js" type="text/javascript"></script>--%>


    <script language='javascript' src="../js/ReferenceWiseOutstanding.js?v=1.3" type="text/javascript"></script>

    <br />
    <asp:ScriptManager ID="ScriptManager1" EnablePartialRendering="true" runat="server">
        <Services>
            <asp:ServiceReference Path="~/webservice/FARepSearchList.asmx"></asp:ServiceReference>
        </Services>
    </asp:ScriptManager>
    <table border="0" cellpadding="0" cellspacing="0" width="600" align="center" class="bor_table">
        <tr>
            <td class="head">Referencewise Outstanding
            </td>
        </tr>
        <tr>
            <td height="20">
                <asp:HiddenField ID="hidFinStartDate" runat="server" />
                <asp:HiddenField ID="hidFinEndDate" runat="server" />
                <asp:HiddenField ID="hidLedger" runat="server" />
                <asp:HiddenField ID="hidLedgerID" runat="server" />
                <asp:HiddenField ID="hidCusGroupLedger" runat="server" />
                <asp:HiddenField ID="hidCusGroupLedgerID" runat="server" />
                <asp:HiddenField ID="hidCurDate" runat="server" />
            </td>
        </tr>
        <tr>
            <td>
                <table border="0" cellpadding="0" cellspacing="0" width="500" align="center">
                    <tr>
                        <td class="lbl">As on Date
                        </td>
                        <td>
                            <input id="txtDate" runat="server" class="txtbox_date" enabled="false" maxlength="50"
                                borderwidth="1px" type="text" readonly="readOnly" tabindex="1" />&nbsp;
                            <button id="btndate" type="reset" causesvalidation="false" class="btn" tabindex="2">
                                ...</button>
                        </td>
                        <td class="lbl">Branch
                        </td>
                        <td width="240">
                            <asp:DropDownList ID="cboBranch" runat="server" CssClass="txtbox" Width="160" TabIndex="3">
                                <asp:ListItem Text="All" Value="-1"></asp:ListItem>
                            </asp:DropDownList>
                        </td>
                    </tr>
                    <tr>
                        <td height="4" colspan="4"></td>
                    </tr>
                    <tr>
                        <td class="lbl">Outstandings
                        </td>
                        <td>
                            <asp:DropDownList ID="cboOutstandings" runat="server" CssClass="txtbox" Width="104"
                                TabIndex="4" Enabled="false">
                                <asp:ListItem Text="Receivable" Value="1" Selected="True"></asp:ListItem>
                                <%--<asp:ListItem Text="Payable" Value="2"></asp:ListItem>--%>
                            </asp:DropDownList>
                        </td>
                        <td class="lbl">Show?
                        </td>
                        <td>
                            <asp:DropDownList ID="cboShow" runat="server" CssClass="txtbox" Width="160" TabIndex="5"
                                AutoPostBack="True" Enabled="false">
                                <asp:ListItem Text="All" Value="-1"></asp:ListItem>
                                <asp:ListItem Text="Receivable Parties" Value="4" Selected="True"></asp:ListItem>
                                <%--<asp:ListItem Text="Payable Parties" Value="3"></asp:ListItem>--%>
                            </asp:DropDownList>
                        </td>
                    </tr>
                    <tr>
                        <td height="5" colspan="4"></td>
                    </tr>
                    <tr>
                        <td colspan="4">
                            <asp:UpdatePanel ID="pnlLedgerGroup" runat="Server" UpdateMode="Conditional">
                                <ContentTemplate>
                                    <table border="0" cellpadding="0" cellspacing="0" width="600" align="center">
                                        <tr>
                                            <td class="lbl">Ledger Group
                                            </td>
                                            <td width="420">
                                                <asp:DropDownList ID="cboLedgerGroup" TabIndex="6" runat="server" Width="396" CssClass="txtbox"
                                                    onchange="cboLedgerGroup_Click();">
                                                    <asp:ListItem Text="All" Value="-1"></asp:ListItem>
                                                </asp:DropDownList>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td height="5" colspan="2"></td>
                                        </tr>
                                        <tr>
                                            <td class="lbl">Ledger
                                            </td>
                                            <td width="420">
                                                <%--<usrctrl:SearchList id="usrctrlLedger" tabIndex=7 runat="server" MaxLength="50" UsrCtrlWidth="339" ListHeight="170" DelayTime="250" ItemSelectedJsFn="fnLedgerSelected();" WebServiceName="FARepSearchList" WebFunctionName="GetAgainstLedgerList" ValidateJsFn="fnValidateLedger();" TextOnChangeJSFn="fnLedgerChanged();" UsrCtrlListWidth="261"></usrctrl:SearchList>--%>
                                                <%-- <asp:TextBox ID="txtLedgerName" runat="Server" CssClass="txtbox" Width="395" MaxLength="50"></asp:TextBox>--%>

                                                <usrctrl:SearchList ID="usrctrlLedger" TabIndex="7" runat="server" MaxLength="50"
                                                    UsrCtrlWidth="261" ListHeight="170" DelayTime="250" ItemSelectedJsFn="fnLedgerSelected();"
                                                    WebServiceName="FARepSearchList" WebFunctionName="GetLedgerListGrp" ValidateJsFn="fnValidateLedger();"
                                                    TextOnChangeJSFn="fnLedgerChanged();" UsrCtrlListWidth="400"></usrctrl:SearchList>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td height="5" colspan="2"></td>
                                        </tr>
                                        <tr>
                                            <td class="lbl">Customer Group
                                            </td>
                                            <td>
                                                <table border="0" cellpadding="0" cellspacing="0" width="450">
                                                    <tr>
                                                        <td width="430">
                                                            <usrctrl:SearchList ID="usrctrlCustomer" TabIndex="8" runat="server" maxlength="50"
                                                                UsrCtrlWidth="395" ListHeight="170" DelayTime="250" ItemSelectedJsFn="fnCusGroupLedgerSelected();"
                                                                WebServiceName="FARepSearchList" WebFunctionName="GetGroupBasedLedgerList" ValidateJsFn="fnValidateCusGroupLedger();"
                                                                TextOnChangeJSFn="fnCusGroupLedgerChanged();" UsrCtrlListWidth="276"></usrctrl:SearchList>
                                                        </td>
                                                    </tr>

                                                </table>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td height="5" colspan="2"></td>
                                        </tr>

                                        <tr>
                                            <td class="lbl">Age Definition
                                            </td>
                                            <td width="420">
                                                <asp:DropDownList ID="cboAgedefinition" TabIndex="9" runat="server" Width="396" CssClass="txtbox">
                                                    <asp:ListItem Text="All" Value="-1"></asp:ListItem>
                                                </asp:DropDownList>
                                            </td>
                                        </tr>
                                    </table>
                                </ContentTemplate>
                                <Triggers>
                                    <asp:AsyncPostBackTrigger ControlID="cboShow" EventName="SelectedIndexChanged"></asp:AsyncPostBackTrigger>

                                </Triggers>
                            </asp:UpdatePanel>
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
                <%--<table border="0" cellpadding="0" cellspacing="0" width="190" align="center" class="bor_table">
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
                </table>--%>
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
                            <asp:Button ID="btnSearch" OnClientClick="return fnValidate();" runat="server" Text="Search"
                                CssClass="btn" Width="55" TabIndex="9" />
                        </td>
                        <td>
                            <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="btn" Width="55" TabIndex="10" />
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td height="15"></td>
        </tr>
        <tr>
            <td align="center">
                <asp:Label ID="lblerrmsg" runat="server" CssClass="error_msg"></asp:Label>
            </td>
        </tr>
        <tr>
            <td>
                <table border="0" cellpadding="0" cellspacing="0" width="780">
                    <tr>
                        <td width="40" style="height: 280px"></td>
                        <td style="height: 280px" align="center">
                            <dxwgv:ASPxGridView ID="Grd_ReferenceWiseOutstanding" KeyFieldName="FA_LedgerID" runat="server"
                                Width="1100px" DataSourceID="Sql_DSReferenceWiseOutstanding" AutoGenerateColumns="false" Styles-Header-HorizontalAlign="Center">
                                <Settings ShowFilterBar="Visible" ShowFilterRow="True" ShowFilterRowMenu="True" ShowFooter="True"
                                    ShowHeaderFilterButton="true" />
                                <SettingsBehavior ColumnResizeMode="Disabled" />
                                <SettingsDetail ShowDetailRow="True" AllowOnlyOneMasterRowExpanded="True" />
                                <SettingsPager AllButton-Visible="true" AlwaysShowPager="true" PageSize="10">
                                </SettingsPager>
                                <Templates>
                                    <DetailRow>
                                        <dxwgv:ASPxGridView ID="Grd_DetReferenceWiseOutstanding" runat="server" Width="1000" OnCustomColumnDisplayText="Grd_ReferenceWiseOutstanding_DetailCustomColumnDisplayText"
                                            OnBeforePerformDataSelect="OnBef_DSReferenceWiseOut" OnSummaryDisplayText="Grd_DetReferenceWiseOutstanding_SummaryDisplayText" OnHtmlRowPrepared="fnColor" Styles-Header-HorizontalAlign="Center">
                                            <Columns>
                                                <dxwgv:GridViewDataColumn Caption="S.No" FieldName="SerialNo" Width="50" HeaderStyle-HorizontalAlign="Center" CellStyle-HorizontalAlign="Center">
                                                </dxwgv:GridViewDataColumn>
                                                <dxwgv:GridViewDataDateColumn FieldName="VDate" Caption="V.Date" Width="100" HeaderStyle-HorizontalAlign="Center" CellStyle-HorizontalAlign="Center" Settings-AllowAutoFilter="false">
                                                </dxwgv:GridViewDataDateColumn>
                                                <dxwgv:GridViewDataColumn FieldName="Particulars" Caption="Bill Reference" Width="200">
                                                </dxwgv:GridViewDataColumn>
                                                <dxwgv:GridViewDataColumn FieldName="TName" Caption="V.Type" Width="100">
                                                </dxwgv:GridViewDataColumn>
                                                <dxwgv:GridViewDataColumn FieldName="Amount" Caption="V.Amount" Width="130">
                                                </dxwgv:GridViewDataColumn>
                                                <dxwgv:GridViewDataColumn FieldName="ReceivedAmount" Caption="Adj.Amount" Width="130">
                                                </dxwgv:GridViewDataColumn>
                                                <dxwgv:GridViewDataColumn FieldName="BalAmount" Caption="Bal.Amount" Width="150">
                                                </dxwgv:GridViewDataColumn>
                                                <dxwgv:GridViewDataColumn FieldName="AgeDays" Caption="Age Days" Visible="false" Width="60" HeaderStyle-HorizontalAlign="Center" CellStyle-HorizontalAlign="Center">
                                                </dxwgv:GridViewDataColumn>
                                            </Columns>
                                            <SettingsBehavior ColumnResizeMode="Control" AllowSort="true" />
                                            <Settings ShowHeaderFilterButton="false" ShowVerticalScrollBar="true" VerticalScrollableHeight="220"
                                                ShowFooter="true" />
                                            <SettingsPager AllButton-Visible="true" AlwaysShowPager="true" PageSize="10">
                                            </SettingsPager>
                                            <TotalSummary>
                                                <dxwgv:ASPxSummaryItem FieldName="BalAmount" SummaryType="Sum" ShowInColumn="BalAmount"></dxwgv:ASPxSummaryItem>
                                            </TotalSummary>
                                            <Styles>
                                                <Footer Font-Bold="true">
                                                </Footer>
                                            </Styles>
                                            <SettingsBehavior AllowSort="true" />
                                            <%--<SettingsDetail IsDetailGrid="true" />--%>
                                        </dxwgv:ASPxGridView>
                                    </DetailRow>
                                </Templates>
                            </dxwgv:ASPxGridView>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:SqlDataSource runat="server" ID="Sql_DSReferenceWiseOutstanding" SelectCommandType="StoredProcedure"
                                SelectCommand="RP_FA_APP_00030_S_ReferenceWiseOutstanding" CancelSelectOnNullParameter="false"
                                ConnectionString="<%$appSettings:ConnectionInfo %>" ProviderName="System.Data.OleDb">
                                <SelectParameters>
                                    <asp:SessionParameter Name="CompanyID" DbType="int16" />
                                    <asp:Parameter Name="FA_BranchID" DbType="int64" />
                                    <asp:Parameter Name="Date" DbType="DateTime" />
                                    <asp:Parameter Name="Basic_FA_LedgerTypeID" DbType="Int16" />
                                    <asp:Parameter Name="FA_LedgerGroupID" DbType="int64" />
                                    <asp:Parameter Name="FA_LedgerID" DbType="int64" />
                                    <asp:Parameter Name="FA_LedgerName" DbType="String" />
                                    <asp:Parameter Name="Outstandings" DbType="int64" />
                                    <%-- <asp:Parameter Name="CustomerGroupID" DbType="int64" />--%>
                                    <asp:Parameter Name="CustGroup" DbType="String" />
                                    <asp:Parameter Name="AgeBucketID" DbType="int64" />
                                </SelectParameters>
                            </asp:SqlDataSource>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:SqlDataSource ID="Sql_DSDetOutstanding" runat="server" SelectCommand="RP_FA_APP_00030_S_ReferenceWiseOutstandingDetail"
                                SelectCommandType="StoredProcedure" ConnectionString="<%$appSettings:ConnectionInfo %>"
                                ProviderName="System.Data.OleDb" CancelSelectOnNullParameter="false">
                                <SelectParameters>
                                    <asp:Parameter Name="Date" DbType="DateTime" />
                                    <asp:Parameter Name="FA_LedgerID" DbType="int64" />
                                    <asp:Parameter Name="FA_BranchID" DbType="int64" />
                                </SelectParameters>
                            </asp:SqlDataSource>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td height="20"></td>
        </tr>
    </table>
    <table cellspacing="0" cellpadding="0" border="0" align="center" width="100%">
        <tr>
            <td>
                <dxwgv:ASPxGridViewExporter ID="gvexport_ReferenceWiseOutStanding" GridViewID="Grd_ReferenceWiseOutstanding"
                    runat="server">
                </dxwgv:ASPxGridViewExporter>
            </td>
        </tr>
        <tr>
            <td height="10"></td>
        </tr>
        <tr>
            <td class="lbl">
                <asp:Label ID="lblEMode" runat="server" Width="80" Text="Export Mode"></asp:Label>
            </td>
            <td>
                <asp:DropDownList ID="cboEMode" runat="server" Width="116px" CssClass="txtbox">
                    <asp:ListItem Value="-1">Select</asp:ListItem>
                    <asp:ListItem Value="1">Master</asp:ListItem>
                    <asp:ListItem Value="2">Master &amp; Detail</asp:ListItem>
                </asp:DropDownList>
            </td>
            <td class="lbl">
                <asp:Label ID="lblEType" runat="server" Width="80" Text="Export Type"></asp:Label>
            </td>
            <td>
                <asp:DropDownList ID="cboExport" runat="server" Width="125" CssClass="txtbox">
                    <asp:ListItem Value="-1">Select</asp:ListItem>
                    <asp:ListItem Value="1">Csv</asp:ListItem>
                    <asp:ListItem Value="2">Pdf</asp:ListItem>
                    <asp:ListItem Value="3">Xls</asp:ListItem>
                    <asp:ListItem Value="4">Rtf</asp:ListItem>
                </asp:DropDownList>
                <asp:Button ID="btn_Export" TabIndex="8" runat="server" CssClass="btn" Text="Export" OnClientClick="return fnexporttype()"></asp:Button>
            </td>
        </tr>
        <tr>
            <td height="15"></td>
        </tr>
    </table>
    <br />


</asp:Content>

