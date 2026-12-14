<%@ Page Title="" Language="VB" MasterPageFile="~/General/MasterPage.master" AutoEventWireup="false" CodeFile="RP_Chatkeywords.aspx.vb" Inherits="Reports_RP_Chatkeywords" EnableEventValidation="false" %>

<%@ Register TagPrefix="usrctrl" TagName="AMDVC" Src="~/Usr_Ctrl/usrctrl_GENAMDVC_RightsVer1.1.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="Color" Src="~/Usr_Ctrl/FocusColoring.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="SearchList" Src="~/Usr_Ctrl/UsrCtrl_SearchListVer2.ascx" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script language='JavaScript' src='../js/Chatkeyword.js?ver=1.6' type='text/javascript'></script>
    <script language='javascript' src="../js/UsrCtrl.js" type='text/javascript'></script>
    <%-- Layout: Filter card (Form/Report Name + Search/Clear) and Report card (grid), same as
         Reports/RP_StockPoint.aspx. Export stays in the header.
         Previous markup: RP_Chatkeywords.aspx.bak_split. All control IDs unchanged. --%>
    <link rel="stylesheet" href="../css/quotation-page.css?v=1" />
    <link rel="stylesheet" href="../css/report-redesign.css?v=7" />
    <style type="text/css">
        /* report-redesign.css hides a filter card that has no PnlDateFilter panel; keep it visible. */
        .qtn-app .qsx-filtercard { display: block !important; }
        /* Form/Report Name label + box centred in the Filter card. */
        .qtn-app .ckw-namerow { display: flex !important; justify-content: center; align-items: center; gap: 10px; padding: 0 !important; }
        .qtn-app .ckw-namerow .qs-form-row__label { width: auto !important; flex: 0 0 auto; }
        .qtn-app .ckw-namerow .qs-form-row__ctrl { flex: 0 0 auto; }
        /* Grid centred in the Report card. */
        .qtn-app .ckw-report .rpt-gridwrap { margin: 0 !important; padding: 4px 0 !important; display: flex !important; justify-content: center !important; }
        /* The grid frame was stretching to the full card width (grey band to the right of
           the columns). Size it to the 500px grid and centre it. */
        .qtn-app .ckw-report [id$="PnlMaster"],
        .qtn-app .ckw-report table[class*="dxgvControl"] { width: 500px !important; max-width: 100%; margin: 0 auto !important; }
        /* Form/Report Name suggestion list: let it open over the Report card instead of
           being clipped by / hidden behind it. */
        .qtn-app .qsx-filtercard,
        .qtn-app .qsx-filtercard .qs-card__body { overflow: visible !important; }
        .qtn-app .qsx-filtercard { position: relative; z-index: 40; } /* below the sticky header (50) */
    </style>

    <asp:ScriptManager ID="ScriptManager1" runat="server">
        <Services>
            <asp:ServiceReference Path="../WebService/ChatkeywordsService.asmx"></asp:ServiceReference>
            <asp:ServiceReference Path="../WebService/SearchList.asmx"></asp:ServiceReference>
        </Services>
    </asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <div id="qsxFitRoot">
                <div class="qsx-page qtn-app">

                    <div class="qsx-header">
                        <div class="qsx-header__left">
                            <div class="qsx-header__icon">&#129534;</div>
                            <div>
                                <div class="qs-title">Chat Keywords Register</div>
                            </div>
                        </div>
                        <div class="qsx-header__right">
                            <asp:Panel ID="pnlAMDVC" runat="server">
                                <div class="qsx-header__actions qsx-header__actions--stack">
                                    <div class="qsx-header__actions-row">
                                        <asp:UpdatePanel ID="UpdatePanelCtrl" runat="server" UpdateMode="conditional">
                                            <ContentTemplate>
                                                <asp:DropDownList ID="cboExport" runat="server" Width="125" CssClass="txtbox" TabIndex="19">
                                                    <asp:ListItem Text="Pdf" Value="1"></asp:ListItem>
                                                    <asp:ListItem Text="Xls" Value="2"></asp:ListItem>
                                                </asp:DropDownList>
                                                <asp:Button ID="btn_Export" TabIndex="20" runat="server" CssClass="btn" Text="Export"></asp:Button>
                                            </ContentTemplate>
                                            <Triggers>
                                                <%-- Export streams a file to the response, so it must be a FULL postback, not an async UpdatePanel one. --%>
                                                <asp:PostBackTrigger ControlID="btn_Export" />
                                            </Triggers>
                                        </asp:UpdatePanel>
                                    </div>
                                </div>
                                <asp:Label ID="lblErrorMessage" runat="server" Font-Bold="true" ForeColor="Red"></asp:Label>
                            </asp:Panel>
                        </div>
                    </div>

                    <div style="display: none;">
                        <asp:HiddenField ID="hidFormReport" runat="server" />
                        <asp:HiddenField ID="hidFormReportID" runat="server" />
                        <asp:HiddenField ID="hidSessionId" runat="server" />
                        <asp:HiddenField ID="hid_id" runat="server" />
                    </div>

                    <!--Filter-->
                    <div class="qs-card qs-gap qsx-filtercard">
                        <div class="qs-section-hd"><div class="qs-section-hd__dot"></div>Filter</div>
                        <div class="qs-card__body">
                            <div class="qs-form-row ckw-namerow">
                                <div class="qs-form-row__label"><span class="qs-label">Form/Report Name</span></div>
                                <div class="qs-form-row__ctrl">
                                    <div class="qsx-igrp">
                                        <div class="qsx-sl">
                                            <usrctrl:SearchList ID="usrctrlFormReport" UsrCtrlListWidth="450" TabIndex="1" runat="server" ValidateJsFn="fnformReportValidate();"
                                                UsrCtrlWidth="277" MaxLength="50" ListHeight="170" DelayTime="250" ItemSelectedJsFn="fnformReportselected();"
                                                WebServiceName="SearchList" WebFunctionName="GetFormlist"></usrctrl:SearchList>
                                        </div>
                                    </div>
                                </div>
                            </div>
                            <div class="qrg-actions">
                                <asp:Button ID="btnSearch" Text="Search" TabIndex="2" runat="server" CssClass="btn" />
                                <asp:Button ID="BtnClear" Text="Clear" TabIndex="3" runat="server" CssClass="btn" />
                            </div>
                        </div>
                    </div>

                    <!--Report-->
                    <div class="qs-card qs-gap ckw-report">
                        <div class="qs-section-hd"><div class="qs-section-hd__dot"></div>Report</div>
                        <div class="qs-card__body">
                <div class="rpt-gridwrap">
                    <asp:UpdatePanel ID="UpnlgrdMaster" runat="server" UpdateMode="Conditional">
                        <ContentTemplate>
                            <asp:Panel ID="PnlMaster" runat="server" Wrap="False" Width="500px">
                                <dx:ASPxGridView ID="gv_Chatkeywords" runat="server" KeyFieldName="ModuleID"
                                    ClientInstanceName="gv_Chatkeywords" AutoGenerateColumns="false">
                                    <Settings ShowFooter="True" ShowFilterRow="false" ShowFilterBar="Visible" ShowFilterRowMenu="false"
                                        ShowGroupPanel="false" ShowHeaderFilterButton="True" HorizontalScrollBarMode="Visible" />
                                    <Columns>
                                        <dx:GridViewDataColumn Caption="S.No" VisibleIndex="1" Width="50px" Settings-AllowSort="False">
                                            <Settings AllowSort="False" AllowAutoFilter="False" AllowGroup="False" AllowFilterBySearchPanel="False" ShowInFilterControl="False" AllowHeaderFilter="False" />
                                            <HeaderStyle HorizontalAlign="Center" />
                                            <CellStyle HorizontalAlign="Center">
                                            </CellStyle>
                                        </dx:GridViewDataColumn>
                                        <dx:GridViewDataColumn Caption="ModuleID" FieldName="ModuleID" Visible="false" Width="300px"
                                            VisibleIndex="0">
                                            <HeaderStyle HorizontalAlign="Center" />
                                            <CellStyle HorizontalAlign="Left">
                                            </CellStyle>
                                        </dx:GridViewDataColumn>
                                        <dx:GridViewDataColumn Caption="Name" FieldName="Name" VisibleIndex="4"
                                            Width="200px">
                                            <HeaderStyle HorizontalAlign="Center" />
                                            <CellStyle HorizontalAlign="Left">
                                            </CellStyle>
                                        </dx:GridViewDataColumn>
                                        <dx:GridViewDataColumn Caption="ChatKeywords" FieldName="Chatkeywords" Width="250px"
                                            VisibleIndex="5">
                                            <HeaderStyle HorizontalAlign="Center" />
                                            <CellStyle HorizontalAlign="Left" Wrap="True">
                                            </CellStyle>
                                        </dx:GridViewDataColumn>
                                    </Columns>
                                    <Settings ShowFooter="True" ShowFilterRow="True" ShowFilterBar="Visible" ShowFilterRowMenu="True"
                                        ShowGroupPanel="false" ShowHeaderFilterButton="false" />
                                    <SettingsBehavior ColumnResizeMode="Control" />
                                    <Settings ShowHeaderFilterButton="true" />

                                    <SettingsPager AllButton-Visible="true" PrevPageButton-Visible="true" PageSize="10"
                                        NextPageButton-Visible="true">
                                    </SettingsPager>
                                    <Styles>
                                        <Header Font-Bold="True" ForeColor="White">
                                        </Header>
                                        <AlternatingRow BackColor="#B1D6FA">
                                        </AlternatingRow>
                                        <Cell Wrap="True">
                                        </Cell>
                                        <Footer BackColor="#3c7eae" ForeColor="White" Font-Bold="true" HorizontalAlign="Right">
                                        </Footer>
                                    </Styles>
                                </dx:ASPxGridView>
                            </asp:Panel>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </div>
                        </div>
                    </div>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
    <br />
    <usrctrl:Color ID="GridColor" runat="server"></usrctrl:Color>
    <br />
    <usrctrl:Color ID="Color1" runat="server"></usrctrl:Color>

    <center>
        <table>
            <tr>
                <td>
                    <asp:UpdateProgress ID="udpMsg" runat="server" AssociatedUpdatePanelID="UpdatePanel1">
                        <ProgressTemplate>
                            <div id="progressBackgroundFilter">
                            </div>
                            <div id="processMessage">
                                Loading…<br />
                                <br />
                                <img src="../images/Progress.gif" alt="" id="Progress" />
                            </div>
                            &nbsp;
                        </ProgressTemplate>
                    </asp:UpdateProgress>
                    &nbsp;
                </td>
            </tr>
        </table>
    </center>

    <table cellspacing="0" cellpadding="0" border="0">
        <tr>
            <td>
                <table cellspacing="0" cellpadding="0" border="0">
                    <tr>
                        <td>
                            <dx:ASPxGridViewExporter ID="gvExport_PurRegister" TopMargin="19" LeftMargin="19"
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
                    <tr>
                        <td height="15"></td>
                    </tr>
                </table>
            </td>
        </tr>
    </table>
</asp:Content>

