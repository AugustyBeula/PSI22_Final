<%@ Page Title="" Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false"
    CodeFile="RP_CollectionFollowup.aspx.vb" Inherits="FA_Reports_RP_CollectionFollowup" %>

<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dxtc" %>
<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dxwgv" %>

<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dxe" %>
<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dxw" %>


<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <script src="../js/RP_CollectionFollowUp.js?v=1.4" type="text/javascript"></script>

    <script language='javascript' src="../js/RP_Date_RequestHandler.js" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar.js" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar-en.js" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar-setup.js" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar1.js" type="text/javascript"></script>

    <script language='javascript' src="../js/RP_DateCompare.js" type="text/javascript"></script>

    <script language='javascript' src="../js/ideavalidation.js" type="text/javascript"></script>

    <script type="text/javascript">
        function RequestHandlerload() {

        }
        function fnGeneral() {

        }


        function OnMoreInfoClick(contentUrl) {
            CNPopUpCtrl.SetContentUrl(contentUrl);
            CNPopUpCtrl.Show();
        }
        function fnHidepopupEscalate() {
            CNPopUpCtrl.Hide();
        }

        function OnMoreInfoClickFeed(FeedBackUrl) {
            CNPOPCtrlFeedBack.SetContentUrl(FeedBackUrl);
            CNPOPCtrlFeedBack.Show();
        }
        function fnHidepopup() {

            CNPOPCtrlFeedBack.Hide();
        }

        function OnGrigColumnResizing(s, e) {
            if (e.column.fieldName == 'ColorFlag')
                e.cancel = true;
        }

    </script>

    <asp:ScriptManager ID="ScriptManager1" EnablePartialRendering="true" runat="server">
        <Services>
            <asp:ServiceReference Path="~/WebService/SearchList.asmx"></asp:ServiceReference>
        </Services>
    </asp:ScriptManager>
    <asp:HiddenField ID="hidCurDate" runat="server" />
    <asp:HiddenField ID="hidApproved" runat="server" />
    <asp:HiddenField ID="hidSupervisor" runat="server" />
    <asp:HiddenField ID="hidModuleApproved" runat="server" />
    <asp:HiddenField ID="hidFeedBackRights" runat="server" />
    <asp:HiddenField ID="HidEscalateRights" runat="server" />
    </br>
    <asp:Panel ID="Panel1" runat="server" ScrollBars="Horizontal">
        <table align="center" bgcolor="#EBF3FB" cellspacing="0" cellpadding="0" class="bor_table"
            backcolor="#EBF3FB">
            <tr>
                <td class="head" align="center">COLLECTION FOLLOWUP IN HAND REPORT
                </td>
            </tr>
            <tr>
                <td height="20"></td>
            </tr>
            <tr>
                <td>
                    <dxe:ASPxButton ID="buttonToggleCustomWindow" runat="server" ClientInstanceName="btnToggleCustomWindow"
                        Text="Show Customization Window" AutoPostBack="false">
                        <ClientSideEvents Click="function(s,e) {OnBtnToggleCustomWindowClick(s,e);}" />
                    </dxe:ASPxButton>
                </td>
            </tr>
            <tr>
                <td>
                    <table cellspacing="0" cellpadding="0" border="0" align="center" width="100%">
                        <tr>
                            <td height="10"></td>
                        </tr>
                        <tr>
                            <td>
                                <table cellspacing="0" cellpadding="30px" border="0" align="left" width="700">
                                    <tr>
                                        <td>
                                            <asp:Label ID="lblAgerangeFrom" runat="server" Text="Age Range From" CssClass="lbl"></asp:Label>
                                        </td>
                                        <td>
                                            <asp:TextBox runat="server" ID="txtAgeRangeFrom" onkeypress="return PrecessKeyNumeric(this,event)" CssClass="txtbox" Width="100px" TabIndex="1"></asp:TextBox>
                                        </td>
                                        <td>
                                            <asp:Label ID="lblAgerangeTo" runat="server" Text="To" CssClass="lbl"></asp:Label>
                                        </td>
                                        <td>
                                            <asp:TextBox runat="server" ID="txtAgeRangeTo" onkeypress="return PrecessKeyNumeric(this,event)" CssClass="txtbox" Width="100px" TabIndex="2"></asp:TextBox>
                                        </td>
                                        <td>
                                            <asp:Label ID="lblApprovalStatus" runat="server" Text="Approved Status" CssClass="lbl"></asp:Label>
                                        </td>
                                        <td>
                                            <asp:DropDownList ID="cboApprovalStatus" runat="server" CssClass="txtbox" Width="120" TabIndex="3">
                                                <asp:ListItem Text="All" Value="-1"></asp:ListItem>
                                                <asp:ListItem Text="Approved" Value="1"></asp:ListItem>
                                                <asp:ListItem Text="Not Approved" Value="0"></asp:ListItem>
                                            </asp:DropDownList>
                                        </td>
                                        <td width="10"></td>
                                        <td>
                                            <asp:Button runat="server" ID="btn_Search" CssClass="btn" Text="Search" OnClientClick="return fnValidate();" Width="55"
                                                TabIndex="4"></asp:Button>
                                        </td>
                                        <td>
                                            <asp:Button runat="server" ID="btnClear" CssClass="btn" Text="Clear" Width="55"
                                                OnClientClick="return fnctrlclear();" TabIndex="5"></asp:Button>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td height="20"></td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                        <%--<tr>
                            <td height="15" align="center">
                                <asp:Label ID="lblMessage" runat="server" Style="color: Red;" CssClass="lbl" Font-Size="Medium"></asp:Label>
                            </td>
                        </tr>--%>
                    </table>
                </td>
            </tr>
            <tr>
                <td>
                    <dxwgv:ASPxGridView ID="grdv_CollectionFollowUp" runat="server" KeyFieldName="SaleID" DataSourceID="SQL_CollectionFollowUp"
                        Width="2650px" ClientInstanceName="grdv_CollectionFollowUp" Settings-ShowHeaderFilterButton="true">
                        <Settings ShowFooter="True" ShowFilterRow="True" ShowFilterBar="Visible" ShowFilterRowMenu="True"
                            ShowGroupPanel="true" />
                        <SettingsResizing ColumnResizeMode="Control" />
                        <SettingsPager AllButton-Visible="true" Mode="ShowPager">
                        </SettingsPager>
                        <ClientSideEvents ColumnResizing="OnGrigColumnResizing" />
                        <ClientSideEvents CustomizationWindowCloseUp="function(s,e) {OnCustomizationWindowCloseUp(s,e);}" />
                        <settingscustomizationwindow enabled="true" />
                        <SettingsDetail AllowOnlyOneMasterRowExpanded="true" ExportMode="All" ShowDetailRow="true" />
                        <Columns>
                            <dxwgv:GridViewDataColumn FieldName="ColorFlag" VisibleIndex="0" Caption="Color Flag"
                                Width="0">
                                <HeaderStyle HorizontalAlign="Center" />
                                <CellStyle HorizontalAlign="Left">
                                </CellStyle>
                            </dxwgv:GridViewDataColumn>
                            <dxwgv:GridViewDataColumn Caption="S.No" FieldName="S.No" Width="55" VisibleIndex="1" Settings-AllowAutoFilter="false">
                                <HeaderStyle HorizontalAlign="Center" />
                                <CellStyle HorizontalAlign="Center">
                                </CellStyle>
                            </dxwgv:GridViewDataColumn>
                            <dxwgv:GridViewDataColumn FieldName="FollowupIncharge" Caption="Followup Incharge"
                                VisibleIndex="2" Width="145">
                                <HeaderStyle HorizontalAlign="Center" />
                                <CellStyle HorizontalAlign="Left">
                                </CellStyle>
                            </dxwgv:GridViewDataColumn>
                            <dxwgv:GridViewDataDateColumn FieldName="FollowupDate" Caption="Followup Date" VisibleIndex="3"
                                Width="120" PropertiesDateEdit-DisplayFormatString="dd-MMM-yyyy">
                                <Settings AllowAutoFilter="False" SortMode="Custom" />
                                <HeaderStyle HorizontalAlign="Center" />
                                <CellStyle HorizontalAlign="Center">
                                </CellStyle>
                            </dxwgv:GridViewDataDateColumn>
                            <dxwgv:GridViewDataColumn FieldName="Ledger" Caption="Ledger" VisibleIndex="4" Width="400">
                                <HeaderStyle HorizontalAlign="Center" />
                                <CellStyle HorizontalAlign="Left">
                                </CellStyle>
                                <DataItemTemplate>
                                    <a href='../FA_Reports/Rp_ReferenceWiseOutstanding.aspx?FA_LedgerID=<%# Eval("FA_LedgerID")%>&FA_LedgerName=<%# Eval("Ledger")%>&FA_VFlag=1' target="bor_blank">
                                        <%#Eval("Ledger")%>
                                    </a>
                                </DataItemTemplate>
                            </dxwgv:GridViewDataColumn>
                            <dxwgv:GridViewDataColumn FieldName="BillReference" Caption="Bill Reference" VisibleIndex="5"
                                Width="110">
                                <HeaderStyle HorizontalAlign="Center" />
                                <CellStyle HorizontalAlign="Left">
                                </CellStyle>
                                <DataItemTemplate>
                                    <a href='../Sales/TN_InvoiceV1.aspx?id=<%# Eval("SaleID")%> &FA_VFlag=1' target="bor_blank">
                                        <%#Eval("BillReference")%>
                                    </a>
                                </DataItemTemplate>
                            </dxwgv:GridViewDataColumn>
                            <dxwgv:GridViewDataColumn FieldName="AgeDays" VisibleIndex="6" Caption="Age in Days"
                                Width="100">
                                <HeaderStyle HorizontalAlign="Center" />
                                <CellStyle HorizontalAlign="Center">
                                </CellStyle>
                            </dxwgv:GridViewDataColumn>
                            <dxwgv:GridViewDataColumn FieldName="BillAmount" VisibleIndex="7" Caption="Bill Amount"
                                Width="120">
                                <HeaderStyle HorizontalAlign="Center" />
                                <CellStyle HorizontalAlign="Right">
                                </CellStyle>
                            </dxwgv:GridViewDataColumn>
                            <dxwgv:GridViewDataColumn FieldName="CollectedAmount" VisibleIndex="8" Caption="Collected Amount"
                                Width="135">
                                <HeaderStyle HorizontalAlign="Center" />
                                <CellStyle HorizontalAlign="Right">
                                </CellStyle>
                            </dxwgv:GridViewDataColumn>
                            <dxwgv:GridViewDataColumn FieldName="BillBalance" VisibleIndex="9" Caption="Bill Balance"
                                Width="120">
                                <HeaderStyle HorizontalAlign="Center" />
                                <CellStyle HorizontalAlign="Right">
                                </CellStyle>
                            </dxwgv:GridViewDataColumn>
                            <dxwgv:GridViewDataColumn FieldName="UnAjAmount" VisibleIndex="10" Caption="UnAdjusted"
                                Width="120">
                                <HeaderStyle HorizontalAlign="Center" />
                                <CellStyle HorizontalAlign="Right">
                                </CellStyle>
                                <DataItemTemplate>
                                    <a href='../FA/TN_TransactionReconciliation.aspx?FA_LedgerID=<%# Eval("FA_LedgerID")%>&FA_LedgerName=<%# Eval("Ledger")%>&FA_VFlag=1' target="bor_blank">
                                        <%#Eval("UnAjAmount")%>
                                    </a>
                                </DataItemTemplate>
                            </dxwgv:GridViewDataColumn>
                            <dxwgv:GridViewDataDateColumn FieldName="BillDueDate" VisibleIndex="11" Caption="Bill Due Date"
                                Width="120" PropertiesDateEdit-DisplayFormatString="dd-MMM-yyyy">
                                <Settings AllowAutoFilter="False" SortMode="Custom" />
                                <HeaderStyle HorizontalAlign="Center" />
                                <CellStyle HorizontalAlign="Center">
                                </CellStyle>
                            </dxwgv:GridViewDataDateColumn>
                            <dxwgv:GridViewDataColumn FieldName="BalanceDueDays" VisibleIndex="12" Caption="Over Due Days"
                                Width="115">
                                <HeaderStyle HorizontalAlign="Center" />
                                <CellStyle HorizontalAlign="Center">
                                </CellStyle>
                            </dxwgv:GridViewDataColumn>
                            <dxwgv:GridViewDataColumn VisibleIndex="13" Caption="View Ledger" Width="100">
                                <HeaderStyle HorizontalAlign="Center" />
                                <CellStyle HorizontalAlign="Center">
                                </CellStyle>
                                <DataItemTemplate>
                                    <a href='../FA_Reports/RP_FinYearWiseBooksAndLedgers.aspx?pathflag=2&FA_LedgerID=<%# Eval("FA_LedgerID") %>&LedgerName=<%# Eval("Ledger") %>&CollMgmt=1&AOpathflag=3'
                                        target="bor_blank">Ledger Report</a>
                                </DataItemTemplate>
                            </dxwgv:GridViewDataColumn>
                            <dxwgv:GridViewDataColumn Caption="Feedback" Width="70" VisibleIndex="14">
                                <DataItemTemplate>
                                    <dx:ASPxHyperLink ID="LinkFeedBack" runat="server" Text="Feedback" Target="_parent">
                                    </dx:ASPxHyperLink>
                                </DataItemTemplate>
                            </dxwgv:GridViewDataColumn>
                            <dxwgv:GridViewDataColumn Caption="Escalate" Width="70" VisibleIndex="15">
                                <HeaderStyle HorizontalAlign="Center" />
                                <CellStyle HorizontalAlign="Center">
                                </CellStyle>
                                <DataItemTemplate>
                                    <dx:ASPxHyperLink ID="lnkUrl" runat="server" Text="Escalate" Target="_parent">
                                    </dx:ASPxHyperLink>
                                </DataItemTemplate>
                            </dxwgv:GridViewDataColumn>
                            <dxwgv:GridViewDataColumn Caption="Replan" Width="65" VisibleIndex="16">
                                <HeaderStyle HorizontalAlign="Center" />
                                <CellStyle HorizontalAlign="Center">
                                </CellStyle>
                                <DataItemTemplate>
                                    <a href='../Sales/TN_InvoiceV1.aspx?id=<%# Eval("SaleID")%> &invflag=1' target="bor_blank">Replan</a>
                                </DataItemTemplate>
                            </dxwgv:GridViewDataColumn>
                            <dxwgv:GridViewDataDateColumn FieldName="LastFeedbackDate" VisibleIndex="17" Caption="Last Feedback Date"
                                Width="145" PropertiesDateEdit-DisplayFormatString="dd-MMM-yyyy">
                                <Settings AllowAutoFilter="False" SortMode="Custom" />
                                <HeaderStyle HorizontalAlign="Center" />
                                <CellStyle HorizontalAlign="Center">
                                </CellStyle>
                            </dxwgv:GridViewDataDateColumn>
                            <dxwgv:GridViewDataColumn FieldName="LastFeebackStatus" VisibleIndex="18" Caption="Last Feedback Status"
                                Width="165">
                                <HeaderStyle HorizontalAlign="Center" />
                                <CellStyle HorizontalAlign="Left">
                                </CellStyle>
                            </dxwgv:GridViewDataColumn>
                            <dxwgv:GridViewDataColumn FieldName="LastFollowupIncharge" VisibleIndex="19" Caption="Last Followup Incharge"
                                Width="165">
                                <HeaderStyle HorizontalAlign="Center" />
                                <CellStyle HorizontalAlign="Left">
                                </CellStyle>
                            </dxwgv:GridViewDataColumn>
                            <dxwgv:GridViewDataColumn FieldName="LastFollowupRemarks" VisibleIndex="20" Caption="Last Followup Remarks"
                                Width="170">
                                <HeaderStyle HorizontalAlign="Center" />
                                <CellStyle HorizontalAlign="Left">
                                </CellStyle>
                            </dxwgv:GridViewDataColumn>

                        </Columns>
                        <StylesEditors Style-Font-Bold="true" ReadOnly-Font-Bold="True" Label-Font-Bold="True">
                        </StylesEditors>
                        <SettingsEditing Mode="PopupEditForm" PopupEditFormModal="true" PopupEditFormHorizontalAlign="WindowCenter"
                            PopupEditFormVerticalAlign="TopSides" EditFormColumnCount="7" />
                        <Styles>
                            <Header BackColor="#3C7FAF" Font-Bold="True" ForeColor="White">
                            </Header>
                            <AlternatingRow BackColor="#B1D6FA">
                            </AlternatingRow>
                            <Footer BackColor="#3C7FAF" ForeColor="White" HorizontalAlign="Right">
                            </Footer>
                        </Styles>
                        <Templates>
                            <DetailRow>
                                <dxwgv:ASPxPageControl ID="PR_Detail" runat="server" EnableCallBacks="false">
                                    <TabPages>
                                        <dxwgv:TabPage Text="Collection Plan" Visible="true">
                                            <ContentCollection>
                                                <dxwgv:ContentControl>
                                                    <dxwgv:ASPxGridView ID="grdv_CollectionPlan" runat="server" KeyFieldName="SaleID"
                                                        Width="600Px" DataSourceID="SQL_grdv_CollectionFollowUpCollectionPlan" OnBeforePerformDataSelect="grdv_CollectionFollowUpCollectionPlan"
                                                        SettingsBehavior-AllowSort="false" Settings-ShowHeaderFilterButton="false">
                                                        <SettingsPager Mode="ShowAllRecords">
                                                        </SettingsPager>
                                                        <Columns>
                                                            <dxwgv:GridViewDataColumn Width="150" FieldName="CollectionPlan" VisibleIndex="0"
                                                                Caption="Collection Plan">
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <CellStyle HorizontalAlign="Center">
                                                                </CellStyle>
                                                            </dxwgv:GridViewDataColumn>
                                                            <dxwgv:GridViewDataColumn Width="120" FieldName="Type" VisibleIndex="1" Caption="Type">
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <CellStyle HorizontalAlign="Left">
                                                                </CellStyle>
                                                            </dxwgv:GridViewDataColumn>
                                                            <dxwgv:GridViewDataDateColumn Width="90" FieldName="DueDate" VisibleIndex="2" Caption="Due Date"
                                                                PropertiesDateEdit-DisplayFormatString="dd-MMM-yyyy" Settings-AllowAutoFilter="False"
                                                                Settings-AllowHeaderFilter="False">
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <CellStyle HorizontalAlign="Center">
                                                                </CellStyle>
                                                            </dxwgv:GridViewDataDateColumn>
                                                            <dxwgv:GridViewDataColumn Width="90" FieldName="Percent" VisibleIndex="3" Caption="Percent">
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <CellStyle HorizontalAlign="Center">
                                                                </CellStyle>
                                                            </dxwgv:GridViewDataColumn>
                                                            <dxwgv:GridViewDataColumn Width="120" FieldName="Amount" VisibleIndex="4" Caption="Amount">
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <CellStyle HorizontalAlign="Right">
                                                                </CellStyle>
                                                            </dxwgv:GridViewDataColumn>
                                                            <dxwgv:GridViewDataColumn Width="120" FieldName="CumulativeAmount" VisibleIndex="5"
                                                                Caption="Cumulative Amount">
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <CellStyle HorizontalAlign="Right">
                                                                </CellStyle>
                                                            </dxwgv:GridViewDataColumn>
                                                        </Columns>
                                                        <SettingsBehavior ColumnResizeMode="Control" />
                                                        <Styles>
                                                            <Header BackColor="#3C7FAF" Font-Bold="True" ForeColor="White">
                                                            </Header>
                                                            <AlternatingRow BackColor="#B1D6FA">
                                                            </AlternatingRow>
                                                        </Styles>
                                                    </dxwgv:ASPxGridView>
                                                </dxwgv:ContentControl>
                                            </ContentCollection>
                                        </dxwgv:TabPage>
                                    </TabPages>
                                    <TabPages>
                                        <dxwgv:TabPage Text="Followup History" Visible="true">
                                            <ContentCollection>
                                                <dxwgv:ContentControl>
                                                    <dxwgv:ASPxGridView ID="grdv_CollectionPlanFollowupHistory" runat="server" KeyFieldName="SaleID"
                                                        Width="600Px" DataSourceID="SQL_grdv_CollectionPlanFollowupHistory" OnBeforePerformDataSelect="grdv_CollectionPlanFollowupHistory"
                                                        SettingsBehavior-AllowSort="false" Settings-ShowHeaderFilterButton="false">
                                                        <SettingsPager Mode="ShowAllRecords">
                                                        </SettingsPager>
                                                        <Columns>
                                                            <dxwgv:GridViewDataColumn Width="120" FieldName="FollowupIncharge" VisibleIndex="0"
                                                                Caption="Followup Incharge">
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <CellStyle HorizontalAlign="Left">
                                                                </CellStyle>
                                                            </dxwgv:GridViewDataColumn>
                                                            <dxwgv:GridViewDataColumn Width="100" FieldName="FollowupDate" VisibleIndex="1" Caption="Followup Date">
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <CellStyle HorizontalAlign="Center">
                                                                </CellStyle>
                                                            </dxwgv:GridViewDataColumn>
                                                            <dxwgv:GridViewDataColumn Width="90" FieldName="Status" VisibleIndex="2" Caption="Status">
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <CellStyle HorizontalAlign="Center">
                                                                </CellStyle>
                                                            </dxwgv:GridViewDataColumn>
                                                            <dxwgv:GridViewDataColumn Width="110" FieldName="NextFollow-upOn" VisibleIndex="3"
                                                                Caption="Next Followup On">
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <CellStyle HorizontalAlign="Center">
                                                                </CellStyle>
                                                            </dxwgv:GridViewDataColumn>
                                                            <dxwgv:GridViewDataColumn Width="120" FieldName="ContactPerson" VisibleIndex="4"
                                                                Caption="Contact Person">
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <CellStyle HorizontalAlign="Left">
                                                                </CellStyle>
                                                            </dxwgv:GridViewDataColumn>
                                                            <dxwgv:GridViewDataColumn Width="120" FieldName="ContactPhone" VisibleIndex="5" Caption="Contact Phone">
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <CellStyle HorizontalAlign="Left">
                                                                </CellStyle>
                                                            </dxwgv:GridViewDataColumn>
                                                            <dxwgv:GridViewDataColumn Width="120" FieldName="FollowupRemarks" VisibleIndex="6"
                                                                Caption="Followup Remarks">
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <CellStyle HorizontalAlign="Left">
                                                                </CellStyle>
                                                            </dxwgv:GridViewDataColumn>
                                                            <dxwgv:GridViewDataColumn Width="120" FieldName="EscalatedDate" VisibleIndex="7"
                                                                Caption="Escalated Date">
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <CellStyle HorizontalAlign="Left">
                                                                </CellStyle>
                                                            </dxwgv:GridViewDataColumn>
                                                            <dxwgv:GridViewDataColumn Width="120" FieldName="EscalatedReason" VisibleIndex="8"
                                                                Caption="Escalated Reason">
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <CellStyle HorizontalAlign="Left">
                                                                </CellStyle>
                                                            </dxwgv:GridViewDataColumn>
                                                            <dxwgv:GridViewDataColumn Width="120" FieldName="EscalatedTo" VisibleIndex="9" Caption="Escalated To">
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <CellStyle HorizontalAlign="Left">
                                                                </CellStyle>
                                                            </dxwgv:GridViewDataColumn>
                                                        </Columns>
                                                        <Styles>
                                                            <Header BackColor="#3C7FAF" Font-Bold="True" ForeColor="White">
                                                            </Header>
                                                            <AlternatingRow BackColor="#B1D6FA">
                                                            </AlternatingRow>
                                                        </Styles>
                                                        <SettingsBehavior ColumnResizeMode="Control" />
                                                    </dxwgv:ASPxGridView>
                                                </dxwgv:ContentControl>
                                            </ContentCollection>
                                        </dxwgv:TabPage>
                                    </TabPages>
                                    <TabPages>
                                        <dxwgv:TabPage Text="Contacts" Visible="true">
                                            <ContentCollection>
                                                <dxwgv:ContentControl>
                                                    <dxwgv:ASPxGridView ID="grdv_CollectionFollowUpContacts" runat="server" KeyFieldName="SaleID"
                                                        Width="600Px" DataSourceID="SQL_grdv_CollectionFollowUpContacts" OnBeforePerformDataSelect="grdv_CollectionFollowUpContacts"
                                                        SettingsBehavior-AllowSort="false" Settings-ShowHeaderFilterButton="false">
                                                        <SettingsPager Mode="ShowAllRecords">
                                                        </SettingsPager>
                                                        <Columns>
                                                            <dxwgv:GridViewDataColumn Width="150px" FieldName="Contact" VisibleIndex="0" Caption="Contact">
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <CellStyle HorizontalAlign="Left">
                                                                </CellStyle>
                                                            </dxwgv:GridViewDataColumn>
                                                            <dxwgv:GridViewDataColumn Width="175px" FieldName="Mobile" VisibleIndex="1" Caption="Mobile">
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <CellStyle HorizontalAlign="Left">
                                                                </CellStyle>
                                                            </dxwgv:GridViewDataColumn>
                                                            <dxwgv:GridViewDataColumn Width="300px" FieldName="Designation" VisibleIndex="2"
                                                                Caption="Designation">
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <CellStyle HorizontalAlign="Left">
                                                                </CellStyle>
                                                            </dxwgv:GridViewDataColumn>
                                                        </Columns>
                                                        <SettingsBehavior ColumnResizeMode="Control" />
                                                        <Styles>
                                                            <Header BackColor="#3C7FAF" Font-Bold="True" ForeColor="White">
                                                            </Header>
                                                            <AlternatingRow BackColor="#B1D6FA">
                                                            </AlternatingRow>
                                                        </Styles>
                                                    </dxwgv:ASPxGridView>
                                                </dxwgv:ContentControl>
                                            </ContentCollection>
                                        </dxwgv:TabPage>
                                    </TabPages>
                                </dxwgv:ASPxPageControl>
                            </DetailRow>
                        </Templates>
                    </dxwgv:ASPxGridView>
                </td>
            </tr>
            <tr>
                <td height="10"></td>
            </tr>
            <%--<tr>
                <td>
                    <table align="center" visible="false">
                        <tr>
                            <td align="center">
                                <dx:ASPxButton ID="btnGrdpdate" runat="server" Text="Update" AutoPostBack="false"
                                    UseSubmitBehavior="false" CausesValidation="true" ClientInstanceName="btnGrdpdate">
                                </dx:ASPxButton>
                            </td>
                            <td>
                                <dx:ASPxButton ID="btnGrdCancel" runat="server" Text="Reset" AutoPostBack="false"
                                    ClientInstanceName="btnGrdCancel">
                                </dx:ASPxButton>
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>--%>
            <tr>
                <td>
                    <table align="center">
                        <tr>
                            <td>
                                <tr>
                                    <td align="center">
                                        <dx:ASPxLabel ID="lblStrErr" runat="server" Style="color: Red;" CssClass="lbl" Font-Size="Medium">
                                        </dx:ASPxLabel>
                                    </td>
                                </tr>
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
            <tr>
                <td>
                    <table cellspacing="0" cellpadding="0" border="0" align="center" width="100%">
                        <tr>
                            <td height="10"></td>
                        </tr>
                        <tr>
                            <td>
                                <table cellspacing="0" cellpadding="0" border="0" align="center" width="450">
                                    <tr>
                                        <td>
                                            <asp:Label ID="lblExport" runat="server" Text="Export Mode" CssClass="lbl"></asp:Label>
                                        </td>
                                        <td>
                                            <asp:DropDownList ID="ddlMode" runat="server" Width="116px" CssClass="txtbox">
                                                <asp:ListItem Value="0">Master</asp:ListItem>
                                                <asp:ListItem Value="1">Master &amp; Detail</asp:ListItem>
                                            </asp:DropDownList>
                                        </td>
                                        <td>
                                            <asp:Label ID="lblExportType" runat="server" Text="Export Type" CssClass="lbl"></asp:Label>
                                        </td>
                                        <td>
                                            <asp:DropDownList ID="ddlType" runat="server" Width="113px" CssClass="txtbox">
                                                <asp:ListItem Text="Select" Value="-1"></asp:ListItem>
                                                <asp:ListItem Value="0">Pdf</asp:ListItem>
                                                <asp:ListItem Value="1">Xls</asp:ListItem>
                                            </asp:DropDownList>
                                        </td>
                                        <td></td>
                                        <td>
                                            <asp:Button ID="btnExport" runat="server" Text="Export" CssClass="btn" OnClientClick="return fnexporttype()" />
                                        </td>
                                    </tr>
                                    <tr>
                                        <td height="20"></td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                        <%--<tr>
                            <td height="15" align="center">
                                <asp:Label ID="lblMessage" runat="server" Style="color: Red;" CssClass="lbl" Font-Size="Medium"></asp:Label>
                            </td>
                        </tr>--%>
                    </table>
                </td>
            </tr>
        </table>
    </asp:Panel>
    <dx:ASPxPopupControl ID="PopupCtrl" runat="server" ClientInstanceName="CNPopUpCtrl" HeaderStyle-VerticalAlign="Middle"
        HeaderText="Escalate" CloseAction="CloseButton" Width="800" Height="400px" PopupVerticalAlign="WindowCenter"
        PopupHorizontalAlign="WindowCenter" AllowDragging="true" Modal="true" HeaderStyle-HorizontalAlign="Center">

        <HeaderTemplate>
            <div style="vertical-align: middle;">
                <b>
                    <dx:ASPxLabel ID="lblquote" Text="Escalate" runat="server" Font-Bold="true" Font-Size="Medium">
                    </dx:ASPxLabel>
                    <div style="float: right">
                        <dx:ASPxImage ID="img" runat="server" ImageUrl="~/Images/close_button.gif" Cursor="pointer">
                            <ClientSideEvents Click="function(s, e){fnHidepopupEscalate();}" />
                        </dx:ASPxImage>
                    </div>
                </b>
            </div>
        </HeaderTemplate>
        <ContentCollection>
            <dx:PopupControlContentControl ID="PopUpWQWDtls" runat="server">
            </dx:PopupControlContentControl>
        </ContentCollection>
    </dx:ASPxPopupControl>
    <dx:ASPxPopupControl ID="POPCtrlFeedBack" runat="server" ClientInstanceName="CNPOPCtrlFeedBack"
        CloseAction="CloseButton" Width="950px" Height="400px" PopupVerticalAlign="WindowCenter" HeaderStyle-HorizontalAlign="Center"
        PopupHorizontalAlign="WindowCenter" AllowDragging="true" Modal="true">
        <HeaderTemplate>
            <div style="vertical-align: middle;">
                <b>
                    <dx:ASPxLabel ID="lblquote" Text="FeedBack" Font-Size="Medium" runat="server" Font-Bold="true">
                    </dx:ASPxLabel>
                    <div style="float: right">
                        <dx:ASPxImage ID="img" runat="server" ImageUrl="~/Images/close_button.gif" Cursor="pointer">
                            <ClientSideEvents Click="function(s, e){fnHidepopup(s,e);}" />
                        </dx:ASPxImage>
                    </div>
                </b>
            </div>
        </HeaderTemplate>
        <ContentCollection>
            <dx:PopupControlContentControl ID="POPCtrlFeedBackDtls" runat="server">
            </dx:PopupControlContentControl>
        </ContentCollection>
    </dx:ASPxPopupControl>
    <asp:SqlDataSource ID="SQL_CollectionFollowUp" runat="server" ConnectionString="<%$appSettings:ConnectionInfo %>"
        ProviderName="System.Data.OleDb" SelectCommand="RP_10068_S_CollectionFollowUp"
        SelectCommandType="storedProcedure" DataSourceMode="dataset">
        <SelectParameters>
            <asp:Parameter Name="InchargeID" DbType="int32" />
            <asp:Parameter Name="BranchID" DbType="int64" />
            <asp:Parameter Name="AgeRangeFrom" DbType="int32" />
            <asp:Parameter Name="AgeRangeTo" DbType="int32" />
            <asp:Parameter Name="ApprovedStatus" DbType="int32" />
        </SelectParameters>
    </asp:SqlDataSource>
    <asp:SqlDataSource ID="SQL_grdv_CollectionFollowUpContacts" runat="server" ConnectionString="<%$appSettings:ConnectionInfo %>"
        ProviderName="System.Data.OleDb" SelectCommand="RP_10069_S_CollectionFollowUpContacts"
        SelectCommandType="StoredProcedure" DataSourceMode="DataSet">
        <SelectParameters>
            <asp:Parameter Name="SaleID" DbType="int64" />

        </SelectParameters>
    </asp:SqlDataSource>
    <asp:SqlDataSource ID="SQL_grdv_CollectionFollowUpCollectionPlan" runat="server"
        ConnectionString="<%$appSettings:ConnectionInfo %>" ProviderName="System.Data.OleDb"
        SelectCommand="RP_10069_S_FollowUpCollectionPlan" SelectCommandType="StoredProcedure"
        DataSourceMode="DataSet">
        <SelectParameters>
            <asp:Parameter Name="SaleID" DbType="int64" />
        </SelectParameters>
    </asp:SqlDataSource>
    <asp:SqlDataSource ID="SQL_grdv_CollectionPlanFollowupHistory" runat="server" ConnectionString="<%$appSettings:ConnectionInfo %>"
        ProviderName="System.Data.OleDb" SelectCommand="RP_10070_S_FollowUpHistory" SelectCommandType="StoredProcedure"
        DataSourceMode="DataSet">
        <SelectParameters>
            <asp:Parameter Name="SaleID" DbType="int64" />
        </SelectParameters>
    </asp:SqlDataSource>
    <dxwgv:ASPxGridViewExporter ID="GridExport" MaxColumnWidth="200" TopMargin="19" LeftMargin="19"
        RightMargin="19" BottomMargin="19" runat="server">
        <PageHeader>
            <Font Size="Smaller"></Font>
        </PageHeader>
        <PageFooter>
            <Font Size="Smaller"></Font>
        </PageFooter>
    </dxwgv:ASPxGridViewExporter>
</asp:Content>
