<%@ Page Title="GSTR2B Missing Vouchers" Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false" CodeFile="RP_GSTR2B_Missing_Vouchers.aspx.vb" Inherits="FA_Reports_RP_GSTR2B_Missing_Vouchers" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <script language='javascript' src="../js/RP_Date_RequestHandler.js" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar.js?v=1.1" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar-en.js" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar-setup.js" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar1.js" type="text/javascript"></script>

    <script language='javascript' src="../js/RP_DateCompare.js" type="text/javascript"></script>

    <script language='javascript' src="../js/ideavalidation.js" type="text/javascript"></script>

    <script language='javascript' src="../js/RP_GSTR2BMissingVouchers.js?v=1.2" type="text/javascript"></script>

    <!-- Redesign: qsx header with Export, Filter card (Date From / Date To, Search / Clear), Missing Vouchers card
         with Update in its heading. Original markup: RP_GSTR2B_Missing_Vouchers.aspx.bak_predesign.
         All control IDs unchanged. -->
    <link rel="stylesheet" href="../css/quotation-page.css?v=1" />
    <link rel="stylesheet" href="../css/report-redesign.css?v=7" />
    <style type="text/css">
        .qtn-app .gmv-fgrid.qrg-fgrid { grid-template-columns: max-content 170px max-content 170px; justify-content: center; column-gap: 14px; }
        .qtn-app .gmv-fgrid > .gmv-right { padding-left: 26px; }
        /* Buttons sized like the header Save / List / Reset buttons on the master pages. */
        .qtn-app .qrg-actions .btn,
        .qtn-app .gmv-tools .btn {
            height: 26px !important; min-width: 60px; width: auto !important;
            padding: 0 12px !important; font-size: var(--qs-fs-sm, 12px) !important;
            line-height: 24px !important; border-radius: var(--qs-r-sm, 6px) !important;
            margin: 0 3px !important; box-sizing: border-box;
        }
        .qtn-app .gmv-hd { display: flex; align-items: center; }
        .qtn-app .gmv-tools { margin-left: auto; display: flex; align-items: center; }
        .qtn-app .gmv-body { overflow-x: auto; }
        .qtn-app .gmv-body .qfu-grid { margin-left: auto !important; margin-right: auto !important; }
        .qtn-app .qrg-err .error_msg:empty { display: none; }
    </style>

    <asp:ScriptManager ID="ScriptManager1" EnablePartialRendering="true" runat="server">
        <Services>
            <asp:ServiceReference Path="~/webservice/SearchList.asmx"></asp:ServiceReference>
        </Services>
    </asp:ScriptManager>
    <script type="text/javascript">
        function OnRemarksChanged(txtRemarks) {
            
            var hfSaveFlag =
                ASPxClientControl.GetControlCollection()
                    .GetByName(txtRemarks.name.replace("txtRemarks", "hfSaveFlag"));

            var hfRemarks =
                ASPxClientControl.GetControlCollection()
                    .GetByName(txtRemarks.name.replace("txtRemarks", "hfRemarks"));

            if (hfSaveFlag) {
                hfSaveFlag.Set("SaveFlag", "1");
            }

            if (hfRemarks) {
                hfRemarks.Set("Remarks", txtRemarks.GetText());
            }
        }
    </script>

    <div id="qsxFitRoot">
    <div class="qsx-page qtn-app">
        <div class="qsx-header">
            <div class="qsx-header__left">
                <div class="qsx-header__icon">&#128270;</div>
                <div>
                    <div class="qs-title">GSTR2B Missing Vouchers</div>
                    <div class="qs-subtitle">GSTR / Reports</div>
                </div>
            </div>
            <div class="qsx-header__right">
                <div class="qrg-tools">
                    <asp:Label ID="lblEType" runat="server" Text="Export"></asp:Label>
                    <asp:DropDownList ID="cboExport" runat="server" Width="125" CssClass="txtbox" TabIndex="21">
                        <asp:ListItem Text="Pdf" Value="1"></asp:ListItem>
                        <asp:ListItem Text="Xls" Value="2"></asp:ListItem>
                    </asp:DropDownList>
                    <asp:Button ID="btn_Export" TabIndex="22" runat="server" CssClass="btn" Text="Export"></asp:Button>
                </div>
            </div>
        </div>

    <asp:UpdatePanel ID="UpdatePanelSecond" runat="server" UpdateMode="Conditional" ChildrenAsTriggers="false">
        <ContentTemplate>
            <div style="display: none;">
                        <asp:HiddenField ID="hidCurrDt" runat="server" />
                        <asp:HiddenField ID="hidFinStartDate" runat="server" />
                        <asp:HiddenField ID="hidDefaultEndDate" runat="server" />
                        <asp:HiddenField ID="hidFinEndDate" runat="server" />
                        <asp:HiddenField ID="HiddenField2" runat="server" />
                        <asp:HiddenField ID="hidFromDte" runat="server" />
                        <asp:HiddenField ID="hidToDte" runat="server" />
                        <%--<asp:HiddenField ID="hidSuppRefNo" runat="server" />--%>
                        <asp:HiddenField ID="hidCustCheck" runat="server" />
                        <asp:HiddenField ID="hidCustCheckChanged" runat="server" />
                        <%--<asp:HiddenField ID="hidSuppRefNoID" runat="server" />--%>
                        <asp:HiddenField ID="HiddenField3" runat="server" />
                        <asp:HiddenField ID="hidSupplierID" runat="server" />
                        <asp:HiddenField ID="HidFinYear" runat="server" />
                        <asp:HiddenField ID="hidCurDate" runat="server" />
                        <asp:HiddenField ID="hidScreenwidth" runat="server" />
                        <asp:HiddenField ID="hiddetail" runat="server" />
                        <%--<asp:HiddenField ID="hidrights" runat="server" />--%>
            </div>

            <div class="qrg-err">
                <asp:UpdatePanel ID="Upnlerrmsg" runat="server" ChildrenAsTriggers="false" UpdateMode="Conditional">
                    <ContentTemplate>
                        <asp:Label ID="lblErrMsg" runat="server" CssClass="error_msg"></asp:Label>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </div>

            <!--Filter-->
            <div class="qs-card qs-gap qsx-filtercard">
                <div class="qs-section-hd"><div class="qs-section-hd__dot"></div>Filter</div>
                <div class="qs-card__body">
                    <asp:Panel ID="PnlDateFilter" runat="server">
                        <div class="qrg-fgrid gmv-fgrid">
                            <span class="qs-label">Date From</span>
                            <div class="qrg-date">
                                <input id="txtDateFrom" runat="server" class="txtbox_date" enabled="false" maxlength="50" type="text" readonly="readOnly" />
                                <button id="btndtfrm" value="..." type="reset" causesvalidation="false" class="btn"
                                    tabindex="3" title="Pick date">&#128197;</button>
                            </div>
                            <span class="qs-label gmv-right">Date To</span>
                            <div class="qrg-date">
                                <input id="txtDateTo" runat="server" class="txtbox_date" enabled="false" maxlength="50" type="text" readonly="readOnly" />
                                <button id="btnreqdt" value="..." type="reset" causesvalidation="false" class="btn"
                                    tabindex="4" title="Pick date">&#128197;</button>
                            </div>
                        </div>
                        <div class="qrg-actions">
                            <asp:Button ID="btnSearch" runat="server" CssClass="btn" OnClientClick="return fnvnovalidate();" TabIndex="18" Text="Search" />
                            <asp:Button ID="btnClear" runat="server" CssClass="btn" OnClientClick="return fnctrlclear();" TabIndex="19" Text="Clear" />
                        </div>
                    </asp:Panel>
                </div>
            </div>

            <!--Grid-->
            <div class="qs-card qs-gap">
                <div class="qs-section-hd gmv-hd">
                    <div class="qs-section-hd__dot"></div>Missing Vouchers
                    <div class="gmv-tools">
                        <asp:Button ID="btnUpdate" runat="server" CssClass="btn" TabIndex="20" Text="Update" />
                    </div>
                </div>
                <div class="qs-card__body gmv-body">
                    <asp:UpdatePanel ID="UpnlgrdMaster" runat="server" UpdateMode="Conditional">
                        <ContentTemplate>
                            <asp:Panel ID="PnlMaster" runat="server">
                                                    <dx:ASPxGridView ID="gv_GSTR2B" runat="server" AutoGenerateColumns="false" ClientInstanceName="gv_GSTR2B" KeyFieldName="GSTNumber" Width="1000px" CssClass="qfu-grid" EnableRowHotTrack="true">
                                                        <settingscustomizationwindow enabled="True" />
                                                        <Settings ShowFilterBar="Visible" ShowFilterRow="True" ShowFilterRowMenu="True" ShowFooter="True" ShowGroupPanel="True" ShowHeaderFilterButton="True" />
                                                        <SettingsPager Mode="ShowAllRecords">
                                                        </SettingsPager>
                                                        <Columns>
                                                            <dx:GridViewDataColumn runat="Server" Caption="S.No" Settings-AllowAutoFilter="False" Settings-AllowGroup="False" Settings-AllowHeaderFilter="False" Settings-AllowSort="False" Width="50px">
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <CellStyle HorizontalAlign="Center">
                                                                </CellStyle>
                                                            </dx:GridViewDataColumn>
                                                            <dx:GridViewDataColumn runat="Server" Caption="V.No" FieldName="VoucherNo" Width="65px">
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <CellStyle HorizontalAlign="Center">
                                                                </CellStyle>
                                                                <DataItemTemplate>
                                                                    <a href='<%#Eval("BackURL")%><%#Eval("BackID")%>' style="color: Blue; font-weight: bold;" target="_blank"><%#Eval("VoucherNo")%></a>
                                                                </DataItemTemplate>
                                                            </dx:GridViewDataColumn>
                                                            <dx:GridViewDataDateColumn runat="Server" Caption="V.Date" FieldName="Date" Settings-AllowAutoFilter="False" Width="85px">
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <CellStyle HorizontalAlign="Center">
                                                                </CellStyle>
                                                                <PropertiesDateEdit DisplayFormatString="dd-MMM-yyyy">
                                                                </PropertiesDateEdit>
                                                            </dx:GridViewDataDateColumn>
                                                            <dx:GridViewDataColumn runat="Server" Caption="Voucher Type" FieldName="VoucherType" Width="120px">
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <CellStyle HorizontalAlign="left">
                                                                </CellStyle>
                                                            </dx:GridViewDataColumn>
                                                            <dx:GridViewDataColumn runat="Server" Caption="Bill Ref" FieldName="BillReference" Width="150px">
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <CellStyle HorizontalAlign="left">
                                                                </CellStyle>
                                                            </dx:GridViewDataColumn>
                                                            <dx:GridViewDataColumn runat="Server" Caption="Ledger" FieldName="LedgerName" Width="200px">
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <CellStyle HorizontalAlign="left">
                                                                </CellStyle>
                                                            </dx:GridViewDataColumn>
                                                            <dx:GridViewDataColumn runat="Server" Caption="Amount" FieldName="Amount" Width="100px">
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <CellStyle HorizontalAlign="Right">
                                                                </CellStyle>
                                                            </dx:GridViewDataColumn>
                                                            <dx:GridViewDataTextColumn FieldName="Remarks" Caption="Remarks">
                                                                <DataItemTemplate>
                                                                    <dx:ASPxMemo ID="txtRemarks" runat="server" Width="200px" Text='<%#Eval("Remarks")%>'>
                                                                        <ClientSideEvents
                                                                            TextChanged="function(s,e){ OnRemarksChanged(s); }" />
                                                                    </dx:ASPxMemo>
                                                                    <dx:ASPxHiddenField ID="hfSaveFlag" runat="server" ClientInstanceName="hfSaveFlag" />
                                                                    <dx:ASPxHiddenField ID="hfRemarks" runat="server" ClientInstanceName="hfRemarks" />
                                                                </DataItemTemplate>
                                                            </dx:GridViewDataTextColumn>
                                                        </Columns>
                                                        <TotalSummary>
                                                            <dx:ASPxSummaryItem DisplayFormat="Total : " FieldName="LedgerName" ShowInColumn="Ledger" ShowInGroupFooterColumn="true" SummaryType="Count" />
                                                            <dx:ASPxSummaryItem DisplayFormat="{0:n2}" FieldName="Amount" ShowInColumn="Amount" ShowInGroupFooterColumn="true" SummaryType="Sum" />
                                                        </TotalSummary>
                                                        <Styles>
                                                        </Styles>
                                                        <settingscustomizationwindow enabled="true" />
                                                        <Settings ShowFilterBar="Visible" ShowFilterRow="true" ShowFilterRowMenu="true" ShowFooter="true" ShowGroupPanel="true" ShowHeaderFilterButton="true" />
                                                        <Settings ShowGroupPanel="true" ShowHeaderFilterButton="true" />
                                                        <SettingsBehavior ColumnResizeMode="Control" />
                                                    </dx:ASPxGridView>
                            </asp:Panel>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </div>
            </div>

            <div style="display: none;">
                                    <asp:SqlDataSource ID="SqlDS_MissingVouchers" runat="server" UpdateCommand="USP_U_50077_GSTR2BMissing" UpdateCommandType="StoredProcedure"
                                        ProviderName="System.Data.OleDb" ConnectionString="<%$ appSettings:ConnectionInfo %>" CancelSelectOnNullParameter="false">
                                        <UpdateParameters>
                                            <asp:Parameter Name="FA_VoucherID" DbType="Int64" />
                                            <asp:Parameter Name="GSTRRemarks" DbType="String" />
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
                                Loading&#8230;<br />
                                <br />
                                <img src="../images/Progress.gif" alt="" id="Progress" /></div>
                            &nbsp;
                        </ProgressTemplate>
                    </asp:UpdateProgress>
                </td>
            </tr>
        </table>
    </center>
    <dx:ASPxGridViewExporter ID="gvExport_DCPurReturnDev" TopMargin="19" LeftMargin="19"
        RightMargin="19" BottomMargin="19" runat="server">
        <PageHeader>
            <Font Size="Smaller"></Font>
        </PageHeader>
        <PageFooter>
            <Font Size="Smaller"></Font>
        </PageFooter>
    </dx:ASPxGridViewExporter>
    </div></div><%-- /qsx-page /qsxFitRoot --%>

</asp:Content>