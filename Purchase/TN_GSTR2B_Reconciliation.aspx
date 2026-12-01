<%@ Page Title="GSTR2B Reconciliation" Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false" CodeFile="TN_GSTR2B_Reconciliation.aspx.vb" Inherits="Purchase_TN_GSTR2B_Reconciliation" %>

<%@ Register TagPrefix="usrctrl" TagName="SearchList" Src="~/Usr_Ctrl/UsrCtrl_SearchListVer2.ascx" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <script language='javascript' src="../js/RP_Date_RequestHandler.js" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar.js?v=1.1" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar-en.js" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar-setup.js" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar1.js" type="text/javascript"></script>

    <script language='javascript' src="../js/RP_DateCompare.js" type="text/javascript"></script>

    <script language='javascript' src="../js/ideavalidation.js" type="text/javascript"></script>

    <script language='javascript' src="../js/GSTR2B_Reconciliation.js?v=1.4" type="text/javascript"></script>

    <asp:ScriptManager ID="ScriptManager1" EnablePartialRendering="true" runat="server">
        <Services>
            <asp:ServiceReference Path="~/webservice/SearchList.asmx"></asp:ServiceReference>
            <%--<asp:ServiceReference Path="~/WebService/GSTR2BService.asmx" />--%>
        </Services>
    </asp:ScriptManager>

    <asp:UpdatePanel ID="UpdatePanelSecond" width="1625px" runat="server" UpdateMode="Conditional" ChildrenAsTriggers="false">
        <ContentTemplate>

            <table border="0" cellpadding="0" cellspacing="0" width="1625px" bgcolor="#EBF3FB" class="bor_table"
                align="center">
                <tr>

                    <td class="head" style="width: 80%">
                        <table cellspacing="0" cellpadding="0" border="0" width="1625px" align="center">
                            <tbody>
                                <tr>
                                    <td bgcolor="#3C7EAE" align="center">GSTR2B Reconciliation</td>
                                </tr>
                            </tbody>
                        </table>
                    </td>
                </tr>
                <tr>
                    <asp:HiddenField ID="hidCurrDt" runat="server" />
                    <asp:HiddenField ID="hidFinStartDate" runat="server" />
                    <asp:HiddenField ID="hidDefaultEndDate" runat="server" />
                    <asp:HiddenField ID="hidFinEndDate" runat="server" />
                    <asp:HiddenField ID="hidSupplierID" runat="server" />
                    <asp:HiddenField ID="HidFinYear" runat="server" />
                    <asp:HiddenField ID="hidCurDate" runat="server" />
                    <asp:HiddenField ID="hid_Reconciled" runat="server" />
                    <asp:UpdatePanel ID="upnlhidSelCnt" runat="server" UpdateMode="conditional">
                        <ContentTemplate>
                            <asp:HiddenField ID="hidSelectCount" Value="0" runat="server" />
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </tr>
                <tr>
                    <td>
                        <asp:Panel ID="PnlDateFilter" runat="server">
                            <table border="0" cellpadding="0" cellspacing="0" align="center">
                                <tr>
                                    <td colspan="6">
                                        <asp:Label ID="lblErrMsg" runat="server" CssClass="error_msg"></asp:Label></td>
                                </tr>
                                <tr>
                                    <td>
                                        <table border="0" cellpadding="0" cellspacing="0" align="center" style="width: auto">
                                            <tr>
                                                <td width="102px"></td>
                                                <td class="lbl">Date From
                                                </td>
                                                <td width="150">
                                                    <input id="txtDateFrom" runat="server" class="txtbox_date" enabled="false" width="81px"
                                                        maxlength="50" borderwidth="1px" type="text" readonly="readOnly" />&nbsp;
                                                    <button id="btndtfrm" value="..." type="reset" causesvalidation="false" class="btn"
                                                        tabindex="3">
                                                        ...</button>
                                                </td>
                                                <td class="lbl">Date To</td>
                                                <td width="150">
                                                    <input id="txtDateTo" runat="server" borderwidth="1px" maxlength="50" width="81px"
                                                        enabled="false" class="txtbox_date" type="text" readonly="readOnly">&nbsp;
                                                    <button class="btn" id="btnreqdt" type="reset" value="..." causesvalidation="false"
                                                        tabindex="4">
                                                        ...</button>
                                                </td>
                                                <td class="lbl">Bill Status</td>
                                                <td class="lbl" width="120">
                                                    <asp:DropDownList ID="ddlComparision" runat="server" CssClass="txtbox">
                                                        <asp:ListItem Text="All" Value="0"></asp:ListItem>
                                                        <asp:ListItem Text="Partial" Value="2"></asp:ListItem>
                                                        <asp:ListItem Text="Doubt" Value="3"></asp:ListItem>
                                                    </asp:DropDownList>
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
                        <table border="0" cellpadding="0" cellspacing="0" align="center" style="width: 500px">
                            <tr>
                                <td style="padding-left: 200px;">
                                    <asp:Button ID="btnSearch" runat="server" CssClass="btn" OnClientClick="return fnvnovalidate();" TabIndex="18" Text="Search" Width="50px" />
                                    <asp:Button ID="btnClear" runat="server" CssClass="btn" OnClientClick="return fnctrlclear();" TabIndex="19" Text="Clear" Width="50px" />
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
                <tr>
                    <td height="10"></td>
                </tr>
                <tr>
                    <td align="center">
                        <tr>
                            <td align="center">
                                <table border="0" cellpadding="0" cellspacing="0" align="center">
                                    <tr>
                                        <td>
                                            <asp:Button ID="btnSave" runat="server" CssClass="btn" Text="Update Status" Width="100" TabIndex="12"></asp:Button>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td height="10"></td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                        <tr>
                            <td align="center">
                                <asp:UpdatePanel ID="UpnlMsg" runat="server" ChildrenAsTriggers="false" UpdateMode="Conditional" RenderMode="Inline">
                                    <ContentTemplate>
                                        <asp:Label ID="lblmsg" runat="server" CssClass="error_msg"></asp:Label>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </td>
                        </tr>
                    </td>
                </tr>
                <tr>
                    <td height="10"></td>
                </tr>
                <tr>
                    <td style="width: 1625px">
                        <table align="left">
                            <tr>
                                <td align="left">
                                    <asp:UpdatePanel ID="UpnlgrdMaster" runat="server" align="center" UpdateMode="Conditional">
                                        <ContentTemplate>
                                            <asp:Panel ID="PnlMaster" runat="server" align="center" Width="1625px">
                                                <dx:ASPxGridView ID="gv_GSTR2B" ClientInstanceName="gv_GSTR2B" runat="server" AutoGenerateColumns="false" KeyFieldName="GSTNumber">
                                                    <settingscustomizationwindow enabled="True" />
                                                    <ClientSideEvents SelectionChanged="valueChange" />
                                                    <Settings ShowFooter="True" ShowFilterRow="True" ShowFilterBar="Visible" ShowFilterRowMenu="True"
                                                        ShowGroupPanel="True" ShowHeaderFilterButton="True" />
                                                    <SettingsPager AllButton-Visible="false" AlwaysShowPager="false" Visible="false"
                                                        Mode="ShowAllRecords">
                                                    </SettingsPager>
                                                    <Columns>
                                                        <dx:GridViewDataColumn runat="Server" Caption="S.No" Settings-AllowAutoFilter="False" Settings-AllowSort="False" Settings-AllowGroup="False" Settings-AllowHeaderFilter="False" Width="50px">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Center">
                                                            </CellStyle>
                                                        </dx:GridViewDataColumn>
                                                        <dx:GridViewDataColumn runat="Server" Caption="Doc Data Type" VisibleIndex="1" Width="115px" FieldName="DocDataType">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="left">
                                                            </CellStyle>
                                                        </dx:GridViewDataColumn>
                                                        <dx:GridViewDataColumn runat="Server" Caption="GSTIN" Width="115px" VisibleIndex="2" FieldName="GSTIN">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="left">
                                                            </CellStyle>
                                                        </dx:GridViewDataColumn>
                                                        <dx:GridViewDataColumn runat="Server" Caption="Trade/LegalName" Width="200px" VisibleIndex="3" FieldName="Trade/LegalName">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="left">
                                                            </CellStyle>
                                                        </dx:GridViewDataColumn>
                                                        <dx:GridViewDataColumn runat="Server" Caption="Invoice Number" Width="140px" FieldName="InvoiceNumber" VisibleIndex="4">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Left">
                                                            </CellStyle>
                                                            <DataItemTemplate>
                                                                <asp:HyperLink ID="GSTR2Blink" runat="server" Text='<%#Eval("InvoiceNumber")%>'
                                                                    Target="_blank">
                                                                </asp:HyperLink>
                                                            </DataItemTemplate>
                                                        </dx:GridViewDataColumn>
                                                        <dx:GridViewDataDateColumn Caption="Invoice Date" FieldName="InvoiceDate" Settings-AllowAutoFilter="False"
                                                            Width="105px" VisibleIndex="5">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Center">
                                                            </CellStyle>
                                                            <PropertiesDateEdit DisplayFormatString="dd-MMM-yyyy">
                                                            </PropertiesDateEdit>
                                                        </dx:GridViewDataDateColumn>
                                                        <dx:GridViewDataColumn runat="Server" Caption="Type" Width="60px" FieldName="Type" VisibleIndex="6">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="left">
                                                            </CellStyle>
                                                        </dx:GridViewDataColumn>           
                                                        <dx:GridViewDataColumn runat="Server" Caption="Place Of Supply" Width="120px" FieldName="PlaceOfSupply" VisibleIndex="7">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="left">
                                                            </CellStyle>
                                                        </dx:GridViewDataColumn>
                                                        <dx:GridViewDataColumn runat="Server" Caption="Reverse" Width="60px" FieldName="SupplyAttRevCharge" VisibleIndex="8">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="left">
                                                            </CellStyle>
                                                        </dx:GridViewDataColumn>
                                                        <dx:GridViewDataColumn runat="Server" Caption="Invoice Value" Width="110px" FieldName="InvoiceValue" VisibleIndex="9">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Right">
                                                            </CellStyle>
                                                        </dx:GridViewDataColumn>
                                                        <dx:GridViewDataColumn runat="Server" Caption="Note Type" Width="90px" FieldName="NoteType" VisibleIndex="10">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="left">
                                                            </CellStyle>
                                                        </dx:GridViewDataColumn>
                                                        <dx:GridViewDataColumn runat="Server" Caption="ITC Availability" Width="100px" FieldName="ITCAvailability" VisibleIndex="11">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="left">
                                                            </CellStyle>
                                                        </dx:GridViewDataColumn>                               
                                                        <dx:GridViewDataColumn runat="Server" Caption="GSTR Filing Rtn Prd" Width="145px" FieldName="GSTRFilingRtnPrd" VisibleIndex="12">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Left">
                                                            </CellStyle>
                                                        </dx:GridViewDataColumn>
                                                        <dx:GridViewDataDateColumn Caption="GSTR Filing Date" FieldName="GSTRFilingDate" Settings-AllowAutoFilter="False"
                                                            Width="130" VisibleIndex="13">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Center">
                                                            </CellStyle>
                                                            <PropertiesDateEdit DisplayFormatString="dd-MMM-yyyy">
                                                            </PropertiesDateEdit>
                                                        </dx:GridViewDataDateColumn>
                                                        <dx:GridViewDataColumn Caption="Reconcile" FieldName="Reconsiled" VisibleIndex="14" Width="75">
                                                            <DataItemTemplate>
                                                                <dx:ASPxCheckBox ID="chkreconcile" EnableClientSideAPI="true" ClientIDMode="Predictable" runat="server" Checked='<%# Bind("Reconsiled")%>'
                                                                    OnInit="chkreconcile_Init">
                                                                </dx:ASPxCheckBox>
                                                            </DataItemTemplate>
                                                            <HeaderStyle HorizontalAlign="center" />
                                                            <CellStyle HorizontalAlign="center">
                                                            </CellStyle>
                                                        </dx:GridViewDataColumn>
                                                        <dx:GridViewDataColumn Caption="ReconFlag" FieldName="ReconFlag" EditCellStyle-CssClass="hiddencol"
                                                            BatchEditModifiedCellStyle-CssClass="hiddencol" FilterCellStyle-CssClass="hiddencol" CellStyle-CssClass="hiddencol"
                                                            FooterCellStyle-CssClass="hiddencol" GroupFooterCellStyle-CssClass="hiddencol"
                                                            HeaderStyle-CssClass="hiddencol">
                                                            <DataItemTemplate>
                                                                <dx:ASPxTextBox ID="txtReconFlag" runat="server" ClientIDMode="Predictable" EnableClientSideAPI="true"
                                                                    Text='<%# Bind("ReconFlag")%>' OnInit="txtReconsiled_Init">
                                                                </dx:ASPxTextBox>
                                                            </DataItemTemplate>
                                                            <HeaderStyle HorizontalAlign="center" />
                                                            <CellStyle HorizontalAlign="Right">
                                                            </CellStyle>
                                                        </dx:GridViewDataColumn>
                                                        <dx:GridViewDataColumn FieldName="FA_VoucherID" Visible="false" Caption="FA_VoucherID">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Left">
                                                            </CellStyle>
                                                        </dx:GridViewDataColumn>
                                                        <dx:GridViewDataColumn FieldName="GSTR2BDetID" Visible="false" Caption="GSTR2BDetID">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Left">
                                                            </CellStyle>
                                                        </dx:GridViewDataColumn>
                                                        <dx:GridViewDataColumn FieldName="ICURRENT_AMD" Visible="false" Caption="ICURRENT_AMD">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Left">
                                                            </CellStyle>
                                                        </dx:GridViewDataColumn>
                                                    </Columns>
                                                    <TotalSummary>
                                                        <dx:ASPxSummaryItem DisplayFormat="Total : " FieldName="PlaceOfSupply" ShowInColumn="Place Of Supply"
                                                            ShowInGroupFooterColumn="true" SummaryType="Count" />
                                                        <dx:ASPxSummaryItem DisplayFormat="{0:n2}" FieldName="InvoiceValue" ShowInColumn="Invoice Value"
                                                            ShowInGroupFooterColumn="true" SummaryType="Sum" />
                                                    </TotalSummary>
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
                <tr>
                    <td height="15"></td>
                </tr>
                <tr>
                    <td>
                        <asp:SqlDataSource ID="SqlDS_GSTR2B" runat="server" SelectCommand="USP_50011_S_GSTR2bReconcilation"
                            UpdateCommand="USP_50011_U_GSTR2BReconsied" UpdateCommandType="StoredProcedure"
                            SelectCommandType="StoredProcedure" ProviderName="System.Data.OleDb" ConnectionString="<%$ appSettings:ConnectionInfo %>"
                            CancelSelectOnNullParameter="false">
                            <SelectParameters>
                                <asp:Parameter Name="DateFrom" DbType="DateTime" />
                                <asp:Parameter Name="DateTo" DbType="DateTime" />
                                <asp:Parameter Name="Comparision" DbType="Int32" />
                            </SelectParameters>
                            <UpdateParameters>
                                <asp:Parameter Name="GSTR2BDetID" DbType="Int64" />
                                <asp:Parameter Name="VoucherID" DbType="Int64" />
                                <asp:Parameter Name="Reconsiled" DbType="Int32" />
                            </UpdateParameters>
                        </asp:SqlDataSource>
                    </td>
                </tr>
                <caption>
                    <br />
                </caption>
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

</asp:Content>
