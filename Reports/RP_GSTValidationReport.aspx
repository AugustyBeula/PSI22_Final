
<%@ Page Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false"
    CodeFile="RP_GSTValidationReport.aspx.vb" Inherits="Reports_RP_GSTValidationReport"
    Title="GST Validation Report" %>

<%@ Register TagPrefix="usrctrl" TagName="SearchList" Src="~/Usr_Ctrl/UsrCtrl_SearchListVer2.ascx" %>
<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dxwgv" %>

<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dxe" %>
<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dxw" %>
<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dxtc" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <script language='javascript' src="../js/RP_Date_RequestHandler.js" type="text/javascript"></script>
    <script language='javascript' src="../js/calendar.js" type="text/javascript"></script>
    <script language='javascript' src="../js/calendar-en.js" type="text/javascript"></script>
    <script language='javascript' src="../js/calendar-setup.js" type="text/javascript"></script>
    <script language='javascript' src="../js/calendar1.js" type="text/javascript"></script>
    <script language='javascript' src="../js/ideavalidation.js" type="text/javascript"></script>
    <script language='javascript' src="../js/RP_ReportSearch.js" type="text/javascript" ></script>
    <script language='javascript' src="../js/RP_GSTValidationReport.js" type="text/javascript"></script>
    <link href="../css/stylz.css" rel="stylesheet" type="text/css" />

    <!-- Redesign: qsx header, Filter card, Result card with Export in its heading and the grid in the
         shared qfu-grid skin. Original markup: RP_GSTValidationReport.aspx.bak_predesign. All control IDs unchanged. -->
    <link rel="stylesheet" href="../css/quotation-page.css?v=1" />
    <link rel="stylesheet" href="../css/report-redesign.css?v=7" />
    <style type="text/css">
        /* report-redesign.css hides a filter card that has no PnlDateFilter panel; keep it visible. */
        .qtn-app .qsx-filtercard { display: block !important; }
        /* Result card: Export tools on the right of the card heading; grid scrolls sideways. */
        .qtn-app .gsv-rescard .qs-section-hd { display: flex; align-items: center; }
        .qtn-app .gsv-export { margin-left: auto; display: flex; align-items: center; gap: 8px; font-weight: 600; text-transform: none; letter-spacing: 0; }
        .qtn-app .gsv-export span { color: #fff; width: auto !important; }
        .qtn-app .gsv-export select { height: 24px !important; width: auto !important; min-width: 90px; border-radius: 4px; border: 1px solid #c9d7e5; color: #1d3b5a; }
        .qtn-app .gsv-export input.btn { height: 24px; padding: 0 14px; width: auto !important; border-radius: 6px;
            background: #fff !important; color: #2563eb !important; border: 1.5px solid #bfd3f6 !important; font-weight: 600; cursor: pointer; }
        .qtn-app .gsv-body { overflow-x: auto; }
        /* Grid as wide as its columns (they add up to 1505px), centred when the card is wider. */
        .qtn-app .gsv-body [id$="gvwGSTValidationViewer"] { margin-left: auto !important; margin-right: auto !important; }
    </style>

    <asp:ScriptManager ID="ScriptManager1" EnablePartialRendering="true" runat="server">
        <Services>
            <asp:ServiceReference Path="~/WebService/SearchList.asmx"></asp:ServiceReference>
        </Services>
    </asp:ScriptManager>

    <div id="qsxFitRoot">
    <div class="qsx-page qtn-app">
        <div class="qsx-header">
            <div class="qsx-header__left">
                <div class="qsx-header__icon">&#9989;</div>
                <div>
                    <div class="qs-title">GST Validation Report</div>
                    <div class="qs-subtitle">Stock / Reports</div>
                </div>
            </div>
        </div>

        <div style="display: none;">
            <asp:HiddenField ID="hidCurrDt" runat="server" />
            <asp:HiddenField ID="hidDate" runat="server"></asp:HiddenField>
        </div>

        <div class="qrg-err">
            <asp:Label runat="server" ID="lblErrMsg" CssClass="error_msg"></asp:Label>
        </div>

        <!--Filter-->
        <div class="qs-card qs-gap qsx-filtercard">
            <div class="qs-section-hd"><div class="qs-section-hd__dot"></div>Filter</div>
            <div class="qs-card__body">
                <div class="qrg-fgrid" style="--qrg-cols:2; --qrg-fw:200px;">
                    <asp:Label ID="lblDateFrom" runat="server" CssClass="qs-label">Date From</asp:Label>
                    <div class="qrg-date">
                        <input id="txtDateFrom" runat="server" width="80px" enabled="false" class="txtbox_date" type="text" readonly="readOnly" />
                        <button id="btndtfrm" type="reset" causesvalidation="false" class="btn" title="Pick date">&#128197;</button>
                    </div>
                    <asp:Label ID="lblDateTo" runat="server" CssClass="qs-label">Date To</asp:Label>
                    <div class="qrg-date">
                        <input id="txtDateTo" class="txtbox_date" type="text" runat="server" enabled="false" readonly="readOnly" width="80px" />
                        <button id="btndtto" class="btn" type="reset" causesvalidation="false" title="Pick date">&#128197;</button>
                    </div>
                </div>
                <div class="qrg-actions">
                    <asp:Button ID="btnSearch" runat="server" CssClass="btn" OnClientClick=" return fnFromToDateCompare();" TabIndex="14" Text="Search" />
                    <asp:Button ID="btnClear" runat="server" CssClass="btn" OnClientClick="return  fnCustomizationWindowClear();" TabIndex="15" Text="Clear" />
                </div>
            </div>
        </div>

        <!--Result-->
        <div class="qs-card qs-gap gsv-rescard">
            <div class="qs-section-hd">
                <div class="qs-section-hd__dot"></div>Result
                <div class="gsv-export">
                    <asp:Label ID="lblEType" runat="server" Text="Export Type"></asp:Label>
                    <asp:DropDownList ID="cboExport" runat="server" CssClass="txtbox" TabIndex="17">
                        <asp:ListItem Text="Select" Value="-1"></asp:ListItem>
                        <asp:ListItem Text="Csv" Value="1"></asp:ListItem>
                        <asp:ListItem Text="Pdf" Value="2"></asp:ListItem>
                        <asp:ListItem Text="Xls" Value="3"></asp:ListItem>
                        <asp:ListItem Text="Rtf" Value="4"></asp:ListItem>
                    </asp:DropDownList>
                    <asp:Button ID="btn_Export" runat="server" Text="Export" TabIndex="18" OnClientClick="return fnExport();" CssClass="btn" />
                </div>
            </div>
            <div class="qs-card__body gsv-body">
                <asp:UpdatePanel ID="uplGrid" runat="server" UpdateMode="Conditional">
                    <ContentTemplate>
                        <asp:Panel ID="pnlGridsales" runat="server">
                            <dxwgv:ASPxGridView ID="gvwGSTValidationViewer" runat="server" AutoGenerateColumns="False"
                                Width="1507px" KeyFieldName="GSTVerID" ClientInstanceName="sbGSTVerID" CssClass="qfu-grid">                                    <Columns>

                                        <dxwgv:GridViewDataColumn FieldName="GSTVerID" Caption="GSTVerID" Visible="false" Width="120">
                                            <HeaderStyle HorizontalAlign="Center" />
                                            <CellStyle HorizontalAlign="Left">
                                            </CellStyle>
                                        </dxwgv:GridViewDataColumn>
                                       
                                        <dxwgv:GridViewDataColumn FieldName="ValidationDoneFrom" Caption="Validated From" VisibleIndex="0"
                                            Width="120">
                                            <HeaderStyle HorizontalAlign="Center" />
                                            <CellStyle HorizontalAlign="Left">
                                            </CellStyle>
                                        </dxwgv:GridViewDataColumn>

                                        <dxwgv:GridViewDataColumn FieldName="GSTNoTYpe" Caption="GST Type" VisibleIndex="1"
                                            Width="80">
                                            <HeaderStyle HorizontalAlign="Center" />
                                            <CellStyle HorizontalAlign="Left">
                                            </CellStyle>
                                        </dxwgv:GridViewDataColumn>

                                        <dxwgv:GridViewDataColumn FieldName="GSTNo" Caption="GST Number" VisibleIndex="2"
                                            Width="120">
                                            <HeaderStyle HorizontalAlign="Center" />
                                            <CellStyle HorizontalAlign="Left">
                                            </CellStyle>
                                        </dxwgv:GridViewDataColumn>

                                        
                                        <dxwgv:GridViewDataColumn FieldName="IsValidGSTNo" Caption="IsValid" VisibleIndex="4"
                                            Width="80">
                                            <HeaderStyle HorizontalAlign="Center" />
                                            <CellStyle HorizontalAlign="Left">
                                            </CellStyle>
                                        </dxwgv:GridViewDataColumn>

                                        <dxwgv:GridViewDataColumn FieldName="NameInMaster" Caption="NameInMaster" VisibleIndex="5"
                                            Width="200">
                                            <HeaderStyle HorizontalAlign="Center" />
                                            <CellStyle HorizontalAlign="Left">
                                            </CellStyle>
                                        </dxwgv:GridViewDataColumn>

                                        <dxwgv:GridViewDataColumn FieldName="CompanyName" Caption="Company Name" VisibleIndex="6"
                                            Width="200">
                                            <HeaderStyle HorizontalAlign="Center" />
                                            <CellStyle HorizontalAlign="Left">
                                            </CellStyle>
                                        </dxwgv:GridViewDataColumn>

                                        <dxwgv:GridViewDataColumn FieldName="Address" Caption="Address" VisibleIndex="7"
                                            Width="200">
                                            <HeaderStyle HorizontalAlign="Center" />
                                            <CellStyle HorizontalAlign="Left">
                                            </CellStyle>
                                        </dxwgv:GridViewDataColumn>

                                        <dxwgv:GridViewDataTextColumn FieldName="Registereddate" Caption="Registered Date" PropertiesTextEdit-DisplayFormatString="dd-MMM-yyyy"
                                            Settings-AllowAutoFilter="False" VisibleIndex="8" Settings-AllowHeaderFilter="False"
                                            Width="120">
                                            <CellStyle HorizontalAlign="Center">
                                            </CellStyle>
                                            <HeaderStyle HorizontalAlign="Center" />
                                        </dxwgv:GridViewDataTextColumn>

                                        
                                        <dxwgv:GridViewDataTextColumn FieldName="LastUpdatedDate" Caption="Last Updated Date" PropertiesTextEdit-DisplayFormatString="dd-MMM-yyyy"
                                            Settings-AllowAutoFilter="False" VisibleIndex="9" Settings-AllowHeaderFilter="False"
                                            Width="120">
                                            <CellStyle HorizontalAlign="Center">
                                            </CellStyle>
                                            <HeaderStyle HorizontalAlign="Center" />
                                        </dxwgv:GridViewDataTextColumn>

                                        <dxwgv:GridViewDataColumn FieldName="Status" Caption="Status" VisibleIndex="10"
                                            Width="70">
                                            <HeaderStyle HorizontalAlign="Center" />
                                            <CellStyle HorizontalAlign="Left">
                                            </CellStyle>
                                        </dxwgv:GridViewDataColumn>

                                        <dxwgv:GridViewDataTextColumn FieldName="Verificationdate" Caption="Date of validation" PropertiesTextEdit-DisplayFormatString="dd-MMM-yyyy"
                                            Settings-AllowAutoFilter="False" VisibleIndex="11" Settings-AllowHeaderFilter="False"
                                            Width="115">
                                            <CellStyle HorizontalAlign="Center">
                                            </CellStyle>
                                            <HeaderStyle HorizontalAlign="Center" />
                                        </dxwgv:GridViewDataTextColumn>

                                        <dxwgv:GridViewDataColumn FieldName="VerifiedBY" Caption="Verified BY" VisibleIndex="12"
                                            Width="80">
                                            <HeaderStyle HorizontalAlign="Center" />
                                            <CellStyle HorizontalAlign="Left">
                                            </CellStyle>
                                        </dxwgv:GridViewDataColumn>

                                     
                                    </Columns>
                                    
                                    <Settings ShowFooter="True" ShowFilterRow="True" ShowFilterBar="Visible" ShowFilterRowMenu="True"
                                        ShowGroupPanel="True" ShowHeaderFilterButton="True" />

                                <Settings ShowFooter="True" ShowFilterRow="True" ShowFilterBar="Visible" ShowFilterRowMenu="True"
                                    ShowGroupPanel="True" ShowHeaderFilterButton="True" />
                                <Styles>
                                    <Footer HorizontalAlign="Right"></Footer>
                                </Styles>
                                <SettingsPager AlwaysShowPager="true" Position="Bottom" AllButton-Visible="True">
                                </SettingsPager>
                                <SettingsBehavior ColumnResizeMode="Control" />
                            </dxwgv:ASPxGridView>
                        </asp:Panel>
                    </ContentTemplate>
                </asp:UpdatePanel>
                <dxwgv:ASPxGridViewExporter ID="gweGSTValidation" GridViewID="gvwGSTValidationViewer" TopMargin="19"
                    runat="server" Landscape="True">
                    <PageHeader>
                        <Font Size="Smaller"></Font>
                    </PageHeader>
                    <PageFooter>
                        <Font Size="Smaller"></Font>
                    </PageFooter>
                </dxwgv:ASPxGridViewExporter>
            </div>
        </div>
    </div>
    </div>
</asp:Content>