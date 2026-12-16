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

    <!-- Redesign: qsx header, Filter card (Date From / Date To / Bill Status, Search / Clear), Result card with
         Update Status in its heading and the reconciliation grid. Original markup:
         TN_GSTR2B_Reconciliation.aspx.bak_predesign. All control IDs unchanged. -->
    <link rel="stylesheet" href="../css/quotation-page.css?v=1" />
    <link rel="stylesheet" href="../css/report-redesign.css?v=7" />
    <style type="text/css">
        .qtn-app .qsx-filtercard { display: block !important; position: relative; z-index: 20; overflow: visible !important; }
        .qtn-app .qsx-filtercard .qs-card__body { overflow: visible !important; }
        .qtn-app .g2r-grid.qrg-fgrid { grid-template-columns: max-content max-content max-content max-content max-content 150px; justify-content: center; column-gap: 14px; }
        .qtn-app .g2r-grid > .g2r-right { padding-left: 26px; }
        .qtn-app .g2r-grid select.txtbox { width: 100% !important; height: 30px; box-sizing: border-box; }
        .qtn-app .qrg-date input.txtbox_date { height: 30px; box-sizing: border-box; width: 120px; }
        /* Buttons sized like the header Save / List / Reset buttons on the master pages. */
        .qtn-app .qrg-actions .btn,
        .qtn-app .g2r-tools .btn {
            height: 26px !important; min-width: 60px; width: auto !important;
            padding: 0 12px !important; font-size: var(--qs-fs-sm, 12px) !important;
            line-height: 24px !important; border-radius: var(--qs-r-sm, 6px) !important;
            margin: 0 3px !important; box-sizing: border-box;
        }
        /* Result card: Update Status and the save message at the right of the heading. */
        .qtn-app .g2r-hd { display: flex; align-items: center; }
        .qtn-app .g2r-tools { margin-left: auto; display: flex; align-items: center; gap: 10px; }
        .qtn-app .g2r-tools .error_msg:empty { display: none; }
        .qtn-app .g2r-body { overflow-x: auto; }
        .qtn-app .g2r-body .qfu-grid { margin-left: auto !important; margin-right: auto !important; }
        .qtn-app .g2r-body .hiddencol { display: none !important; }
    </style>

    <asp:UpdatePanel ID="UpdatePanelSecond" runat="server" UpdateMode="Conditional" ChildrenAsTriggers="false">
        <ContentTemplate>
            <div style="display: none;">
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
            </div>

            <div id="qsxFitRoot">
            <div class="qsx-page qtn-app">
                <div class="qsx-header">
                    <div class="qsx-header__left">
                        <div class="qsx-header__icon">&#9989;</div>
                        <div>
                            <div class="qs-title">GSTR2B Reconciliation</div>
                            <div class="qs-subtitle">Purchase</div>
                        </div>
                    </div>
                </div>

                <!--Filter-->
                <div class="qs-card qs-gap qsx-filtercard">
                    <div class="qs-section-hd"><div class="qs-section-hd__dot"></div>Filter</div>
                    <div class="qs-card__body">
                        <asp:Panel ID="PnlDateFilter" runat="server">
                            <div class="qrg-err">
                                <asp:Label ID="lblErrMsg" runat="server" CssClass="error_msg"></asp:Label>
                            </div>
                            <div class="qrg-fgrid g2r-grid">
                                <span class="qs-label">Date From</span>
                                <div class="qrg-date">
                                    <input id="txtDateFrom" runat="server" class="txtbox_date" enabled="false" maxlength="50" type="text" readonly="readOnly" />
                                    <button id="btndtfrm" type="reset" causesvalidation="false" class="btn" tabindex="3" title="Pick date">&#128197;</button>
                                </div>
                                <span class="qs-label g2r-right">Date To</span>
                                <div class="qrg-date">
                                    <input id="txtDateTo" runat="server" class="txtbox_date" enabled="false" maxlength="50" type="text" readonly="readOnly" />
                                    <button id="btnreqdt" type="reset" causesvalidation="false" class="btn" tabindex="4" title="Pick date">&#128197;</button>
                                </div>
                                <span class="qs-label g2r-right">Bill Status</span>
                                <div>
                                    <asp:DropDownList ID="ddlComparision" runat="server" CssClass="txtbox">
                                        <asp:ListItem Text="All" Value="0"></asp:ListItem>
                                        <asp:ListItem Text="Partial" Value="2"></asp:ListItem>
                                        <asp:ListItem Text="Doubt" Value="3"></asp:ListItem>
                                    </asp:DropDownList>
                                </div>
                            </div>
                        </asp:Panel>
                        <div class="qrg-actions">
                            <asp:Button ID="btnSearch" runat="server" CssClass="btn" OnClientClick="return fnvnovalidate();" TabIndex="18" Text="Search" />
                            <asp:Button ID="btnClear" runat="server" CssClass="btn" OnClientClick="return fnctrlclear();" TabIndex="19" Text="Clear" />
                        </div>
                    </div>
                </div>

                <!--Result-->
                <div class="qs-card qs-gap">
                    <div class="qs-section-hd g2r-hd">
                        <div class="qs-section-hd__dot"></div>Result
                        <div class="g2r-tools">
                            <asp:UpdatePanel ID="UpnlMsg" runat="server" ChildrenAsTriggers="false" UpdateMode="Conditional" RenderMode="Inline">
                                <ContentTemplate>
                                    <asp:Label ID="lblmsg" runat="server" CssClass="error_msg"></asp:Label>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                            <asp:Button ID="btnSave" runat="server" CssClass="btn" Text="Update Status" TabIndex="12"></asp:Button>
                        </div>
                    </div>
                    <div class="qs-card__body g2r-body">
                        <asp:UpdatePanel ID="UpnlgrdMaster" runat="server" UpdateMode="Conditional">
                            <ContentTemplate>
                                <asp:Panel ID="PnlMaster" runat="server">
                                                <dx:ASPxGridView ID="gv_GSTR2B" ClientInstanceName="gv_GSTR2B" runat="server" AutoGenerateColumns="false" KeyFieldName="GSTNumber" Width="1637px" CssClass="qfu-grid">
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
                    </div>
                </div>
            </div>
            </div>

            <div style="display: none;">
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
            </div>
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
