<%@ Page Title="Ageing Outstanding OLD DevEx" Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false" CodeFile="RP_AgeingOutstandingOLD_DevEx.aspx.vb" Inherits="FA_Reports_RP_AgeingOutstandingOLD_DevEx" %>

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

    <script language='javascript' src="../js/RP_AgeingOutstandingOLD_DevEx.js?v=1.1" type="text/javascript"></script>

    <br />

    <asp:ScriptManager ID="ScriptManager1" EnablePartialRendering="true" runat="server">
        <Services>
            <asp:ServiceReference Path="~/webservice/FARepSearchList.asmx"></asp:ServiceReference>
        </Services>
    </asp:ScriptManager>


    <table border="0" cellpadding="0" cellspacing="0" width="600" align="center" class="bor_table">

        <tr>
            <td class="head">Ageing Outstandings OLD DevEx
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
                <asp:HiddenField ID="hidrights" runat="server" />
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
                                TabIndex="4">
                                <asp:ListItem Text="Receivable" Value="1"></asp:ListItem>
                                <asp:ListItem Text="Payable" Value="2"></asp:ListItem>
                            </asp:DropDownList>
                        </td>
                        <td class="lbl">Show?
                        </td>
                        <td>
                            <asp:DropDownList ID="cboShow" runat="server" CssClass="txtbox" Width="160" TabIndex="5"
                                AutoPostBack="True">
                                <asp:ListItem Text="All" Value="-1"></asp:ListItem>
                                <asp:ListItem Text="Receivable Parties" Value="4"></asp:ListItem>
                                <asp:ListItem Text="Payable Parties" Value="3"></asp:ListItem>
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
                                                <asp:TextBox ID="txtLedgerName" runat="Server" TabIndex="7" CssClass="txtbox" Width="395" MaxLength="50"></asp:TextBox>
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
                <table border="0" cellpadding="0" cellspacing="0" width="190" align="center" class="bor_table">
                    <tr>
                        <td height="7" colspan="2"></td>
                    </tr>
                    <tr>
                        <td class="lbl">Order By
                        </td>
                        <td>
                            <asp:DropDownList ID="cboOrderBy" runat="server" CssClass="txtbox" Width="110" TabIndex="10">
                                <asp:ListItem Text="Name" Value="1"></asp:ListItem>
                                <asp:ListItem Text="Amount ASC" Value="2"></asp:ListItem>
                                <asp:ListItem Text="Amount DESC" Value="3"></asp:ListItem>
                            </asp:DropDownList>
                        </td>
                    </tr>
                    <tr>
                        <td height="7" colspan="2"></td>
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
                            <asp:Button ID="btnSearch" OnClientClick="return fnValidate();" runat="server" Text="Search"
                                CssClass="btn" Width="55" TabIndex="11" />
                        </td>
                        <td>
                            <asp:Button ID="btnClear" runat="server" OnClientClick="return fnctrlclear();" Text="Clear" CssClass="btn" Width="55" TabIndex="12" />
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
        <%--<tr>
            <td>
                <dx:ASPxButton ID="buttonToggleCustomWindow" runat="server" Text="Show Customization Window"
                    AutoPostBack="false" TabIndex="13" ClientInstanceName="btnToggleCustomWindow">
                    <ClientSideEvents Click="function(s, e) {OnBtnToggleCustomWindowClick(s,e);}" />
                </dx:ASPxButton>
            </td>
        </tr>--%>
        <tr>
            <td>
                <table border="0" cellpadding="0" cellspacing="0" width="780">
                    <tr>
                        <td width="40" style="height: 280px"></td>
                        <td style="height: 280px" align="center">

                            <dxwgv:ASPxGridView ID="Grd_AgeingOutstandingOLD" KeyFieldName="FA_LedgerID" runat="server"
                                Width="1000px" DataSourceID="Sql_DSAgeingOutstandingOLD" ClientInstanceName="Grd_AgeingOutstandingOLD" ShowDetailbutton="False">
                                <Settings ShowFilterBar="Visible" ShowFilterRow="True" ShowFilterRowMenu="True" ShowFooter="True"
                                    ShowHeaderFilterButton="True" />
                                <SettingsBehavior ColumnResizeMode="Control" />
                                <Settings ShowFooter="True" ShowFilterRow="True" ShowFilterBar="Visible" ShowFilterRowMenu="True"
                                    ShowGroupPanel="True" ShowHeaderFilterButton="True" />
                                <SettingsBehavior ColumnResizeMode="Control" />
                               <%-- <ClientSideEvents CustomizationWindowCloseUp="OnCustomizationWindowCloseUp" />--%>
                                <Settings ShowHeaderFilterButton="true" />
                               <%-- <settingscustomizationwindow enabled="True" />--%>
                                <SettingsPager AllButton-Visible="true" PrevPageButton-Visible="true" PageSize="10"
                                    NextPageButton-Visible="true">
                                </SettingsPager>                               
                                <Styles>
                                    <Header BackColor="#3c7eae" Font-Bold="True" ForeColor="White" HorizontalAlign="Center">
                                    </Header>
                                    <AlternatingRow BackColor="#B1D6FA">
                                    </AlternatingRow>
                                    <Cell Wrap="True" >
                                    </Cell>
                                    <Footer BackColor="#3c7eae" Font-Bold="true" ForeColor="White" HorizontalAlign="Right">
                                    </Footer>
                                </Styles>

                            </dxwgv:ASPxGridView>

                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:SqlDataSource runat="server" ID="Sql_DSAgeingOutstandingOLD" SelectCommandType="StoredProcedure"
                                SelectCommand="RP_FA_00027_AgeingOutstanding_DevEx" CancelSelectOnNullParameter="false"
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
                        <td height="20"></td>
                    </tr>
                </table>
            </td>
        </tr>

    </table>

    <table cellspacing="0" cellpadding="0" border="0" align="center" width="100%">
        <tr>
            <td style="width: 2422px">
                <table cellspacing="0" cellpadding="0" border="0">
                    <tr>
                        <td>
                            <dx:ASPxGridViewExporter ID="gvExport_AgeingOutstanding" TopMargin="19" LeftMargin="19"
                                RightMargin="19" BottomMargin="19" runat="server">
                                <PageHeader>
                                    <Font Size="Smaller"></Font>
                                </PageHeader>
                                <PageFooter>
                                    <Font Size="Smaller"></Font>
                                </PageFooter>
                            </dx:ASPxGridViewExporter>
                        </td>
                    </tr>
                    <tr>
                        <td height="10"></td>
                    </tr>
                    <tr align="center">
                        <td class="lbl">&nbsp;
                            <asp:Label ID="lblEType" runat="server" Width="550" Text="Export" Height="16px"></asp:Label>
                        </td>
                        <td>
                            <asp:DropDownList ID="cboExport" runat="server" Width="125" CssClass="txtbox" TabIndex="14">
                                <asp:ListItem Text="Pdf" Value="1"></asp:ListItem>
                                <asp:ListItem Text="Xls" Value="2"></asp:ListItem>
                            </asp:DropDownList>
                            &nbsp;
                            <asp:Button ID="btn_Export" TabIndex="15" runat="server" CssClass="btn" Text="Export"></asp:Button>
                        </td>
                    </tr>
                    <tr>
                        <td height="15"></td>
                    </tr>
                </table>
            </td>
        </tr>
    </table>

    <br />


</asp:Content>

