<%@ Page Title="GSTR2B Register Report" Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false" CodeFile="RP_GSTR2BDetails.aspx.vb" Inherits="Reports_RP_GSTR2BDetails" %>

<%@ Register TagPrefix="usrctrl" TagName="SearchList" Src="~/Usr_Ctrl/UsrCtrl_SearchListVer2.ascx" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <script language='javascript' src="../js/RP_Date_RequestHandler.js" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar.js?v=1.1" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar-en.js" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar-setup.js" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar1.js" type="text/javascript"></script>

    <script language='javascript' src="../js/RP_DateCompare.js" type="text/javascript"></script>

    <script language='javascript' src="../js/ideavalidation.js" type="text/javascript"></script>

    <script language='javascript' src="../js/RP_GSTR2BRegister.js?v=1.5" type="text/javascript"></script>


    <!-- Redesign: shared report look (qsx header + cards, Quotation Followup grid skin).
         Original markup: RP_GSTR2BDetails.aspx.bak_predesign. All control IDs unchanged. -->
    <link rel="stylesheet" href="../css/quotation-page.css?v=1" />
    <link rel="stylesheet" href="../css/report-redesign.css?v=7" />
    <style type="text/css">
        .qtn-app .g2r-fgrid.qrg-fgrid { grid-template-columns: max-content 110px max-content 170px max-content 170px max-content 150px max-content 150px; justify-content: center; column-gap: 12px; }
        .qtn-app .g2r-fgrid select.txtbox { width: 100% !important; }
        /* Search / Clear sized like the header Save / List / Reset buttons. */
        .qtn-app .qrg-actions .btn {
            height: 26px !important; min-width: 60px; width: auto !important;
            padding: 0 12px !important; font-size: var(--qs-fs-sm, 12px) !important;
            line-height: 24px !important; border-radius: var(--qs-r-sm, 6px) !important;
            margin: 0 3px !important; box-sizing: border-box;
        }
    </style>

    <asp:ScriptManager ID="ScriptManager1" EnablePartialRendering="true" runat="server">
        <Services>
            <asp:ServiceReference Path="~/webservice/SearchList.asmx"></asp:ServiceReference>
        </Services>
    </asp:ScriptManager>

    <div id="qsxFitRoot">
    <div class="qsx-page qtn-app">
        <div class="qsx-header">
            <div class="qsx-header__left">
                <div class="qsx-header__icon">&#128203;</div>
                <div>
                    <div class="qs-title">GSTR2B Register Report</div>
                    <div class="qs-subtitle">GSTR / Reports</div>
                </div>
            </div>
            <div class="qsx-header__right">
                <div class="qrg-tools">
                    <asp:UpdatePanel ID="uplFilter" runat="server" UpdateMode="Conditional" RenderMode="Inline">
                        <ContentTemplate>
                            <span class="qrg-filtertoggle">
                                <asp:CheckBox ID="chkFilters" onclick="fnGetIfFilters()" runat="server" Text="Filter"
                                    TabIndex="1"></asp:CheckBox>
                            </span>
                        </ContentTemplate>
                    </asp:UpdatePanel>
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
            <table border="0" cellpadding="0" cellspacing="0" width="1500px" class="bor_table qsx-maintable" align="center">
                <tr style="display: none;">
                    <td class="head">GSTR2B Register Report</td>
                </tr>
                <tr>
                    <td>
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
                    </td>
                </tr>
                <!--Filter-->
                <tr>
                    <td>
                        <div class="qrg-err">
                            <asp:Label ID="lblErrMsg" runat="server" CssClass="error_msg"></asp:Label>
                        </div>
                        <div class="qs-card qs-gap qsx-filtercard">
                            <div class="qs-section-hd"><div class="qs-section-hd__dot"></div>Filter</div>
                            <div class="qs-card__body">
                        <asp:Panel ID="PnlDateFilter" runat="server">
                            <div class="qrg-fgrid g2r-fgrid">
                                <span class="qs-label">GST Month</span>
                                <div>
                                                    <asp:DropDownList ID="ddlMonth" TabIndex="1" runat="server" CssClass="txtbox" Width="95" onchange="endOfMonth();">
                                                        <asp:ListItem Text="Select" Value="-1"></asp:ListItem>
                                                        <asp:ListItem Text="Apr" Value="04"></asp:ListItem>
                                                        <asp:ListItem Text="May" Value="05"></asp:ListItem>
                                                        <asp:ListItem Text="Jun" Value="06"></asp:ListItem>
                                                        <asp:ListItem Text="Jul" Value="07"></asp:ListItem>
                                                        <asp:ListItem Text="Aug" Value="08"></asp:ListItem>
                                                        <asp:ListItem Text="Sep" Value="09"></asp:ListItem>
                                                        <asp:ListItem Text="Oct" Value="10"></asp:ListItem>
                                                        <asp:ListItem Text="Nov" Value="11"></asp:ListItem>
                                                        <asp:ListItem Text="Dec" Value="12"></asp:ListItem>
                                                        <asp:ListItem Text="Jan" Value="01"></asp:ListItem>
                                                        <asp:ListItem Text="Feb" Value="02"></asp:ListItem>
                                                        <asp:ListItem Text="Mar" Value="03"></asp:ListItem>
                                                    </asp:DropDownList>
                                </div>
                                <span class="qs-label">Date From</span>
                                <div class="qrg-date">
                                    <input id="txtDateFrom" runat="server" class="txtbox_date" enabled="false" maxlength="50" type="text" readonly="readOnly" />
                                    <button id="btndtfrm" value="..." type="reset" causesvalidation="false" class="btn"
                                        tabindex="3" title="Pick date">&#128197;</button>
                                </div>
                                <span class="qs-label">Date To</span>
                                <div class="qrg-date">
                                    <input id="txtDateTo" runat="server" class="txtbox_date" enabled="false" maxlength="50" type="text" readonly="readOnly" />
                                    <button id="btnreqdt" value="..." type="reset" causesvalidation="false" class="btn"
                                        tabindex="4" title="Pick date">&#128197;</button>
                                </div>
                                <span class="qs-label">Status</span>
                                <div>
                                    <asp:DropDownList ID="ddlStatus" runat="server" CssClass="txtbox">
                                        <asp:ListItem Text="All" Value="-1"></asp:ListItem>
                                        <asp:ListItem Text="Reconsiled" Value="1"></asp:ListItem>
                                        <asp:ListItem Text="Not Reconsiled" Value="0"></asp:ListItem>
                                    </asp:DropDownList>
                                </div>
                                <span class="qs-label">Bill Status</span>
                                <div>
                                    <asp:DropDownList ID="ddlComparision" runat="server" CssClass="txtbox">
                                        <asp:ListItem Text="All" Value="0"></asp:ListItem>
                                        <asp:ListItem Text="Matched" Value="1"></asp:ListItem>
                                        <asp:ListItem Text="Partial" Value="2"></asp:ListItem>
                                        <asp:ListItem Text="Doubt" Value="3"></asp:ListItem>
                                        <asp:ListItem Text="Not Matched" Value="4"></asp:ListItem>
                                    </asp:DropDownList>
                                </div>
                            </div>
                            <div class="qrg-actions">
                                <asp:Button ID="btnSearch" runat="server" CssClass="btn" OnClientClick="return fnvnovalidate();" TabIndex="18" Text="Search" />
                                <asp:Button ID="btnClear" runat="server" CssClass="btn" OnClientClick="return fnctrlclear();" TabIndex="19" Text="Clear" />
                            </div>
                        </asp:Panel>
                            </div>
                        </div>
                    </td>
                </tr>
                <!--End Filter-->
                <!--Grid-->
                <tr>
                    <td>
                        <div class="qs-card qs-gap">
                            <div class="qs-section-hd"><div class="qs-section-hd__dot"></div>GSTR2B Invoices</div>
                            <div class="qs-card__body" id="qsxRepBody">
                                <div class="qrg-gridtools">
                                    <dx:ASPxButton ID="buttonToggleCustomWindow" runat="server" Text="Show Customization Window"
                                        AutoPostBack="false" TabIndex="20" ClientInstanceName="btnToggleCustomWindow">
                                        <ClientSideEvents Click="function(s, e) {OnBtnToggleCustomWindowClick(s,e);}" />
                                    </dx:ASPxButton>
                                </div>
                                <asp:UpdatePanel ID="UpnlgrdMaster" runat="server" UpdateMode="Conditional">
                                    <ContentTemplate>
                                        <asp:Panel ID="PnlMaster" runat="server">
                                                <dx:ASPxGridView ID="gv_GSTR2B" ClientInstanceName="gv_GSTR2B" runat="server" AutoGenerateColumns="false" KeyFieldName="GSTNumber" Width="100%" CssClass="qfu-grid" EnableRowHotTrack="true">
                                                    <ClientSideEvents CustomizationWindowCloseUp="OnCustomizationWindowCloseUp" />
                                                    <settingscustomizationwindow enabled="True" />
                                                    <Settings ShowFooter="True" ShowFilterRow="True" ShowFilterBar="Visible" ShowFilterRowMenu="True"
                                                        ShowGroupPanel="True" ShowHeaderFilterButton="True" />
                                                    <SettingsPager AllButton-Visible="true" PrevPageButton-Visible="true" PageSize="20"
                                                        NextPageButton-Visible="true">
                                                        <PageSizeItemSettings Visible="true" Items="10, 20, 50, 100" ShowAllItem="true" />
                                                    </SettingsPager>
                                                    <Columns>
                                                        <dx:GridViewDataColumn runat="Server" Caption="S.No" VisibleIndex="0" Settings-AllowAutoFilter="False" Settings-AllowSort="False" Settings-AllowGroup="False" Settings-AllowHeaderFilter="False" Width="50px">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Center">
                                                            </CellStyle>
                                                        </dx:GridViewDataColumn>
                                                        <dx:GridViewDataColumn runat="Server" Caption="Doc Data Type" VisibleIndex="1" Width="115px" FieldName="DocDataType">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="left">
                                                            </CellStyle>
                                                        </dx:GridViewDataColumn>
                                                        <dx:GridViewDataColumn runat="Server" Caption="GSTIN" VisibleIndex="2" Width="115px" FieldName="GSTIN">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="left">
                                                            </CellStyle>
                                                        </dx:GridViewDataColumn>
                                                        <dx:GridViewDataColumn runat="Server" Caption="Trade/LegalName" VisibleIndex="3" Width="200px" FieldName="Trade/LegalName">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="left">
                                                            </CellStyle>
                                                        </dx:GridViewDataColumn>
                                                        <dx:GridViewDataColumn runat="Server" Caption="Invoice Number" VisibleIndex="4" Width="140px" FieldName="InvoiceNumber">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Left">
                                                            </CellStyle>
                                                            <DataItemTemplate>
                                                                <asp:HyperLink ID="GSTR2Blink" runat="server" Text='<%#Eval("InvoiceNumber")%>'
                                                                    Target="_blank">
                                                                </asp:HyperLink>
                                                            </DataItemTemplate>
                                                        </dx:GridViewDataColumn>
                                                        <dx:GridViewDataDateColumn Caption="Invoice Date" VisibleIndex="5" FieldName="InvoiceDate" Settings-AllowAutoFilter="False"
                                                            Width="105">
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
                                                        <dx:GridViewDataColumn runat="Server" Caption="Tax%" Width="60px" FieldName="Rate%" VisibleIndex="10">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Right">
                                                            </CellStyle>
                                                        </dx:GridViewDataColumn>
                                                        <dx:GridViewDataColumn runat="Server" Caption="Taxable Value" Width="110px" FieldName="TaxableValue" VisibleIndex="11">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Right">
                                                            </CellStyle>
                                                        </dx:GridViewDataColumn>
                                                        <dx:GridViewDataColumn runat="Server" Caption="IGST" Width="75px" FieldName="IGST" VisibleIndex="12">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Right">
                                                            </CellStyle>
                                                        </dx:GridViewDataColumn>
                                                        <dx:GridViewDataColumn runat="Server" Caption="CGST" Width="75px" FieldName="CGST" VisibleIndex="13">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Right">
                                                            </CellStyle>
                                                        </dx:GridViewDataColumn>
                                                        <dx:GridViewDataColumn runat="Server" Caption="SGST" Width="75px" FieldName="SGST" VisibleIndex="14">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Right">
                                                            </CellStyle>
                                                        </dx:GridViewDataColumn>
                                                        <dx:GridViewDataColumn runat="Server" Caption="CESS" Width="75px" FieldName="CESS" VisibleIndex="15">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Right">
                                                            </CellStyle>
                                                        </dx:GridViewDataColumn>
                                                        <dx:GridViewDataColumn runat="Server" Caption="Note Type" Width="90px" FieldName="NoteType" VisibleIndex="16">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="left">
                                                            </CellStyle>
                                                        </dx:GridViewDataColumn>
                                                        <dx:GridViewDataColumn runat="Server" Caption="ITC Availability" Width="100px" FieldName="ITCAvailability" VisibleIndex="17">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="left">
                                                            </CellStyle>
                                                        </dx:GridViewDataColumn>
                                                        <dx:GridViewDataColumn runat="Server" Caption="GSTR Filing Rtn Prd" VisibleIndex="18" Width="145px" FieldName="GSTRFilingRtnPrd">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Left">
                                                            </CellStyle>
                                                        </dx:GridViewDataColumn>
                                                        <dx:GridViewDataDateColumn Caption="GSTR Filing Date" FieldName="GSTRFilingDate" VisibleIndex="19" Settings-AllowAutoFilter="False"
                                                            Width="130">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Center">
                                                            </CellStyle>
                                                            <PropertiesDateEdit DisplayFormatString="dd-MMM-yyyy">
                                                            </PropertiesDateEdit>
                                                        </dx:GridViewDataDateColumn>
                                                        <dx:GridViewDataColumn FieldName="ReconcileLink" Caption="Reconciled Link" VisibleIndex="20"
                                                            Width="60px">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Left">
                                                            </CellStyle>
                                                            <Settings AllowAutoFilter="False" />
                                                            <Settings AllowGroup="False" />
                                                            <DataItemTemplate>
                                                                <asp:HyperLink ID="Reconsiledd" runat="server" Text='' Target="_new" 
                                                                    NavigateUrl="" onmouseover='cursor(this)'><u>Reconciled</u>
                                                                </asp:HyperLink>
                                                            </DataItemTemplate>
                                                        </dx:GridViewDataColumn>
                                                    </Columns>
                                                    <TotalSummary>
                                                        <dx:ASPxSummaryItem DisplayFormat="Total : " FieldName="PlaceOfSupply" ShowInColumn="Place Of Supply"
                                                            ShowInGroupFooterColumn="true" SummaryType="Count" />
                                                        <dx:ASPxSummaryItem DisplayFormat="{0:n2}" FieldName="InvoiceValue" ShowInColumn="Invoice Value"
                                                            ShowInGroupFooterColumn="true" SummaryType="Sum" />
                                                        <dx:ASPxSummaryItem DisplayFormat="{0:n2}" FieldName="TaxableValue" ShowInColumn="Taxable Value"
                                                            ShowInGroupFooterColumn="true" SummaryType="Sum" />
                                                        <dx:ASPxSummaryItem DisplayFormat="{0:n2}" FieldName="IGST" ShowInColumn="IGST"
                                                            ShowInGroupFooterColumn="true" SummaryType="Sum" />
                                                        <dx:ASPxSummaryItem DisplayFormat="{0:n2}" FieldName="CGST" ShowInColumn="CGST"
                                                            ShowInGroupFooterColumn="true" SummaryType="Sum" />
                                                        <dx:ASPxSummaryItem DisplayFormat="{0:n2}" FieldName="SGST" ShowInColumn="SGST"
                                                            ShowInGroupFooterColumn="true" SummaryType="Sum" />
                                                        <dx:ASPxSummaryItem DisplayFormat="{0:n2}" FieldName="CESS" ShowInColumn="CESS"
                                                            ShowInGroupFooterColumn="true" SummaryType="Sum" />
                                                    </TotalSummary>
                                                    <settingscustomizationwindow enabled="true" />
                                                    <Settings ShowFilterRow="true" ShowGroupPanel="true" ShowFilterRowMenu="true" ShowFooter="true"
                                                        ShowFilterBar="Visible" ShowHeaderFilterButton="true" />
                                                    <Settings ShowGroupPanel="true" ShowHeaderFilterButton="true" HorizontalScrollBarMode="Auto" />
                                                    <SettingsBehavior ColumnResizeMode="Control" />
                                                </dx:ASPxGridView>
                                        </asp:Panel>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </div>
                        </div>
                    </td>
                </tr>
                <!--End Grid-->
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