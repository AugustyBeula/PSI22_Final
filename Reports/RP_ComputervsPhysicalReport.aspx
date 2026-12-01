<%@ Page Title="Computer vs Physical Stock Report" Language="VB" MasterPageFile="~/General/Transaction.master" EnableEventValidation="false" AutoEventWireup="false" CodeFile="RP_ComputervsPhysicalReport.aspx.vb" Inherits="Reports_RP_ComputervsPhysicalReport" %>

<%@ Register TagPrefix="usrctrl" TagName="SearchList" Src="~/Usr_Ctrl/UsrCtrl_SearchListVer2.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="Header" Src="~/Usr_Ctrl/UsrCtrk_ItemSearchQuery_Stock_Property.ascx" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script language='javascript' src="../js/RP_Date_RequestHandler.js" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar.js?v=1.1" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar-en.js" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar-setup.js" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar1.js" type="text/javascript"></script>

    <script language='javascript' src="../js/RP_DateCompare.js" type="text/javascript"></script>

    <script language='javascript' src="../js/ideavalidation.js" type="text/javascript"></script>

    <script language='javascript' src="../js/RP_ComputervsPhysicalReport.js?v=1.4" type="text/javascript"></script>

    <asp:ScriptManager ID="ScriptManager1" EnablePartialRendering="true" runat="server">
        <Services>
            <asp:ServiceReference Path="~/webservice/SearchList.asmx"></asp:ServiceReference>
        </Services>
    </asp:ScriptManager>

    <asp:UpdatePanel ID="UpdatePanelSecond" width="1220px" runat="server" UpdateMode="Conditional" ChildrenAsTriggers="false">
        <ContentTemplate>
            <table border="0" cellpadding="0" cellspacing="0" width="1220px" bgcolor="#EBF3FB" class="bor_table"
                align="center">
                <tr>
                    <td class="head">
                        <table cellspacing="0" cellpadding="0" border="0">
                            <tbody>
                                <tr>
                                    <td style="width: 60px">
                                        <asp:UpdatePanel ID="uplFilter" style="width: 60px" runat="server" UpdateMode="Conditional">
                                            <ContentTemplate>
                                                <asp:CheckBox ID="chkFilters" onclick="fnGetIfFilters()" runat="server" Text="Filter"
                                                    TabIndex="1"></asp:CheckBox>
                                            </ContentTemplate>
                                        </asp:UpdatePanel>
                                    </td>
                                    <td bgcolor="#3C7EAE" style="width: 1300px;">Computer vs Physical Stock Report</td>
                                </tr>
                            </tbody>
                        </table>
                    </td>
                </tr>
                <tr>
                    <asp:HiddenField ID="hidCurrDt" runat="server" />
                    <asp:UpdatePanel ID="upnlyear" runat="server" UpdateMode="Conditional" ChildrenAsTriggers="false">
                        <ContentTemplate>
                            <asp:HiddenField ID="HidFinYear" runat="server" />
                            <asp:HiddenField ID="hidFinStartDate" runat="server" />
                        </ContentTemplate>
                    </asp:UpdatePanel>
                    <asp:HiddenField ID="hidBranchID" runat="server" />
                    <asp:HiddenField ID="Hid_postback" runat="server" />
                    <asp:HiddenField ID="HidDatepostback" runat="server" />
                    <asp:HiddenField ID="hidStockPointID" runat="server" />
                    <asp:HiddenField ID="hidStockPointChange" runat="server" />
                </tr>
                <tr>
                    <td>
                        <asp:Panel ID="PnlDateFilter" runat="server" HorizontalAlign="Center">
                            <table border="0" cellpadding="0" cellspacing="0" align="center" width="1220px">
                                <tr>
                                    <td colspan="6">
                                        <asp:Label ID="lblErrMsg" runat="server" CssClass="error_msg"></asp:Label></td>
                                </tr>
                                <tr>
                                    <td>
                                        <table border="0" cellpadding="0" cellspacing="0" align="center" width="1220px">
                                            <tr>
                                                <!--right-->
                                                <td width="50px"></td>
                                                <td align="center">
                                                    <table border="0" cellpadding="0" cellspacing="0" align="center" width="750px">
                                                        <tr>
                                                            <td class="lbl">Branch</td>
                                                            <td>
                                                                <asp:UpdatePanel ID="upnlBranch" runat="server" ChildrenAsTriggers="false" UpdateMode="Conditional">
                                                                    <ContentTemplate>
                                                                        <asp:DropDownList ID="cboBranch" runat="server" Width="180" CssClass="txtbox" onchange="fnbranch();"
                                                                            TabIndex="2">
                                                                        </asp:DropDownList>
                                                                    </ContentTemplate>
                                                                </asp:UpdatePanel>
                                                            </td>
                                                            <td class="lbl">Stock Point</td>
                                                            <td>
                                                                <asp:UpdatePanel ID="uplnstockpoint" runat="server" ChildrenAsTriggers="false" UpdateMode="Conditional">
                                                                    <ContentTemplate>
                                                                        <asp:DropDownList ID="cboStockPoint" runat="server" CssClass="txtbox" onchange="fnstockpoint();"
                                                                            Width="195" TabIndex="3">
                                                                        </asp:DropDownList>
                                                                    </ContentTemplate>
                                                                </asp:UpdatePanel>
                                                            </td>
                                                            <td class="lbl">Physical Stock Date</td>
                                                            <td>
                                                                <table>
                                                                    <tr>
                                                                        <td>
                                                                            <asp:UpdatePanel ID="UpnlDate" runat="server" ChildrenAsTriggers="false" UpdateMode="Conditional">
                                                                                <ContentTemplate>
                                                                                    <asp:DropDownList ID="ddlDate" Width="100px" CssClass="txtbox" TabIndex="4" runat="server" onchange="fnDateChange();"></asp:DropDownList>
                                                                                </ContentTemplate>
                                                                            </asp:UpdatePanel>
                                                                        </td>
                                                                    </tr>
                                                                </table>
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
                                        <table border="0" cellpadding="0" cellspacing="0" align="center" width="1220px">
                                            <tr>
                                                <td width="40px"></td>
                                                <td align="center">
                                                    <asp:UpdatePanel ID="upnlproperty" runat="server" UpdateMode="Conditional">
                                                        <ContentTemplate>
                                                            <asp:Panel ID="ItemGridPanel" runat="server">
                                                                <table border="0" cellpadding="0" cellspacing="0" width="800" class="bor_table" align="center">
                                                                    <tr>
                                                                        <td bgcolor="#9dc7f6" height="10"></td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td align="center">
                                                                            <usrctrl:Header ID="GRID" runat="server"></usrctrl:Header>
                                                                        </td>
                                                                    </tr>
                                                                </table>
                                                            </asp:Panel>
                                                        </ContentTemplate>
                                                    </asp:UpdatePanel>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td height="15"></td>
                                            </tr>
                                            <tr>
                                                <td colspan="4">
                                                    <table border="0" cellpadding="0" cellspacing="0" align="center">
                                                        <tr>
                                                            <td style="height: 18px">
                                                                <asp:Button ID="btnSearch" OnClientClick="return fnvnovalidate();" runat="server"
                                                                    CssClass="btn" Text="Search" Width="55" TabIndex="15"></asp:Button></td>
                                                            <td width="5px"></td>
                                                            <td style="height: 18px">
                                                                <asp:Button ID="btnClear" OnClientClick="fnctrlclear();" runat="server" CssClass="btn"
                                                                    Text="Clear" Width="55" TabIndex="16"></asp:Button></td>
                                                        </tr>
                                                    </table>
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                </tr>
                            </table>

                        </asp:Panel>
                    </td>
                </tr>
                <tr>
                    <td height="10"></td>
                </tr>
                <tr>
                    <td>
                        <dx:ASPxButton ID="buttonToggleCustomWindow" runat="server" Text="Show Customization Window"
                            AutoPostBack="false" TabIndex="20" ClientInstanceName="btnToggleCustomWindow">
                            <ClientSideEvents Click="function(s, e) {OnBtnToggleCustomWindowClick(s,e);}" />
                        </dx:ASPxButton>
                    </td>
                </tr>
                <tr>
                    <td height="5"></td>
                </tr>
                <tr>
                    <td>
                        <table align="Center">
                            <tr>
                                <td align="Center">
                                    <asp:UpdatePanel ID="UpnlgrdCompPhysical" runat="server" align="center" UpdateMode="Conditional">
                                        <ContentTemplate>
                                            <asp:Panel ID="pnlCompPhysical" runat="server" Width="1220px" Style="align: center" ScrollBars="Horizontal">
                                                <dx:ASPxGridView ID="gv_CompPhysical" ClientInstanceName="gv_CompPhysical" KeyFieldName="ItemPhysicalStockID" runat="server" AutoGenerateColumns="false">
                                                    <Columns>
                                                        <dx:GridViewDataColumn runat="Server" Caption="S.No" Settings-AllowAutoFilter="False" VisibleIndex="1" Settings-AllowSort="False" Settings-AllowGroup="False" Settings-AllowHeaderFilter="False" Width="50px">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Center">
                                                            </CellStyle>
                                                        </dx:GridViewDataColumn>
                                                        <dx:GridViewDataColumn runat="Server" Caption="Item Code" Width="90px" FieldName="ItemCode" VisibleIndex="2">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Left">
                                                            </CellStyle>
                                                            <DataItemTemplate>
                                                                <a runat="server" id="hypLinkItemcode" href="" target="_blank" oninit="OnLinkInit"></a>
                                                            </DataItemTemplate>
                                                        </dx:GridViewDataColumn>
                                                        <dx:GridViewDataColumn runat="Server" Caption="Item Name" Width="350px" FieldName="ItemName" VisibleIndex="3">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Left">
                                                            </CellStyle>
                                                        </dx:GridViewDataColumn>
                                                        <dx:GridViewDataColumn runat="Server" Caption="Name" Width="120px" FieldName="Name" VisibleIndex="4">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Left">
                                                            </CellStyle>
                                                        </dx:GridViewDataColumn>
                                                        <dx:GridViewDataColumn runat="Server" Caption="Group" Width="120px" FieldName="Group" VisibleIndex="5">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Left">
                                                            </CellStyle>
                                                        </dx:GridViewDataColumn>
                                                        <dx:GridViewDataColumn runat="Server" Caption="Brand" Width="120px" FieldName="Brand" VisibleIndex="6">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Left">
                                                            </CellStyle>
                                                        </dx:GridViewDataColumn>
                                                        <dx:GridViewDataColumn runat="Server" Caption="Computer Stock" Width="130px" FieldName="ComputerStock" VisibleIndex="7">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Right">
                                                            </CellStyle>
                                                        </dx:GridViewDataColumn>
                                                        <dx:GridViewDataColumn runat="Server" Caption="Physical Stock" Width="130px" FieldName="PhysicalStock" VisibleIndex="8">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Right">
                                                            </CellStyle>
                                                        </dx:GridViewDataColumn>
                                                        <dx:GridViewDataColumn runat="Server" Caption="Diff Stock" Width="100px" FieldName="MinusStock" VisibleIndex="9">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Right">
                                                            </CellStyle>
                                                        </dx:GridViewDataColumn>
                                                    </Columns>
                                                    <TotalSummary>
                                                        <dx:ASPxSummaryItem DisplayFormat="Total : " FieldName="Brand" ShowInColumn="Brand"
                                                            ShowInGroupFooterColumn="true" SummaryType="Count" />
                                                        <dx:ASPxSummaryItem DisplayFormat="{0}" FieldName="ComputerStock" ShowInColumn="Computer Stock"
                                                            ShowInGroupFooterColumn="true" SummaryType="Sum" />
                                                        <dx:ASPxSummaryItem DisplayFormat="{0}" FieldName="PhysicalStock" ShowInColumn="Physical Stock"
                                                            ShowInGroupFooterColumn="true" SummaryType="Sum" />
                                                        <dx:ASPxSummaryItem DisplayFormat="{0}" FieldName="MinusStock" ShowInColumn="Diff Stock"
                                                            ShowInGroupFooterColumn="true" SummaryType="Sum" />
                                                    </TotalSummary>
                                                    <Settings ShowFooter="True" ShowFilterRow="True" ShowFilterBar="Visible" ShowFilterRowMenu="True" HorizontalScrollBarMode="Visible"
                                                        ShowGroupPanel="True" ShowHeaderFilterButton="True" />
                                                    <SettingsPager AllButton-Visible="true" PrevPageButton-Visible="true" PageSize="10"
                                                        NextPageButton-Visible="true">
                                                    </SettingsPager>
                                                    <Styles>
                                                        <Header Font-Bold="true" BackColor="#3c7eae"></Header>
                                                        <AlternatingRow BackColor="#B1D6FA"></AlternatingRow>
                                                        <Footer HorizontalAlign="right" ForeColor="White" BackColor="#3c7eae" Font-Bold="true"></Footer>
                                                    </Styles>
                                                    <settingscustomizationwindow enabled="true" />
                                                    <Settings ShowFilterRow="true" ShowGroupPanel="true" ShowFilterRowMenu="true" ShowFooter="true"
                                                        ShowFilterBar="Visible" ShowHeaderFilterButton="true" />
                                                    <Settings ShowGroupPanel="true" ShowHeaderFilterButton="true" />
                                                    <SettingsBehavior ColumnResizeMode="Control" />
                                                </dx:ASPxGridView>
                                            </asp:Panel>
                                        </ContentTemplate>
                                    </asp:UpdatePanel>
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
                <caption>
                    <br />
                </caption>
            </table>
        </ContentTemplate>
    </asp:UpdatePanel>
    <%--<center>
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
    </center>--%>
    <table cellspacing="0" cellpadding="0" border="0" align="center" width="1220px">
        <tr>
                        <td height="10"></td>
                    </tr>
        <tr>
            <td style="width: 1220px">
                <table cellspacing="0" width="1220px" cellpadding="0" border="0">
                    <tr>
                        <td width="35%">
                            <dx:ASPxGridViewExporter ID="gvExport_DCPurReturnDev" TopMargin="19" LeftMargin="19"
                                RightMargin="19" BottomMargin="19" runat="server">
                                <PageHeader>
                                    <Font Size="Smaller"></Font>
                                </PageHeader>
                                <PageFooter>
                                    <Font Size="Smaller"></Font>
                                </PageFooter>
                            </dx:ASPxGridViewExporter>
                        </td>
                        <td class="lbl">
                            <asp:Label ID="lblEType" runat="server" Text="Export" Height="16px"></asp:Label>
                        </td>
                        <td>
                            <asp:DropDownList ID="cboExport" runat="server" Width="125" CssClass="txtbox" TabIndex="21">
                                <asp:ListItem Text="Pdf" Value="1"></asp:ListItem>
                                <asp:ListItem Text="Xls" Value="2"></asp:ListItem>
                            </asp:DropDownList>
                            &nbsp;
                            <asp:Button ID="btn_Export" TabIndex="22" runat="server" CssClass="btn" Text="Export"></asp:Button>
                        </td>
                    </tr>
                    <tr>
                        <td height="15"></td>
                    </tr>
                </table>
            </td>
        </tr>
    </table>

</asp:Content>
