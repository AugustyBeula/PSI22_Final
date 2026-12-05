<%@ Page Language="VB" AutoEventWireup="false" CodeFile="LedgerList.aspx.vb" Inherits="FA_LedgerList" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dxtc" %>
<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dxwgv" %>

<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dxe" %>
<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dxw" %>

<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dxe" %>
<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dxwgv" %>

<link href="../css/stylz.css" rel="stylesheet" type="text/css" />
<link href="../css/GridStyle.css" rel="stylesheet" type="text/css" />

<script src="../js/DarkTheme.js?v=1.1" type="text/javascript"></script>
<script src="../js/LedgerList.js" type="text/javascript"></script>

<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title>Ledger List</title>

    <script>
        function OnBtnClientClick(s, e) {
            window.parent.fnHidepopupEscalate();
        }
    </script>

    <!-- Redesign: current theme (popup page, no master page, so the theme sheets are linked here).
         Original markup: LedgerList.aspx.bak_predesign. All control IDs unchanged. -->
    <link href="../css/psi-redesign.css?v=14" rel="stylesheet" type="text/css" />
    <link href="../css/quotation-page.css?v=1" rel="stylesheet" type="text/css" />
    <style type="text/css">
        .pos {
            width: 596px;
        }
        body { margin: 0; padding: 10px 12px; background: var(--qs-bg, #f4f7fb); }
        .qtn-app .qsx-ll-card { max-width: 780px; margin-left: auto; margin-right: auto; }
        .qtn-app .qsx-ll-card .qs-card__body { padding: 14px 18px 16px; }
        .qtn-app .qsx-header__actions input.btn { height: 28px; padding: 0 16px; }
        /* Popup has no app bar above it: keep the header in normal flow so it does not cover the card */
        .qtn-app .qsx-header { position: static !important; top: auto !important; }

        /* DevExpress grid in steel blue (same as HSN/SAC Master) */
        .qtn-app .qsx-ll-grid { display: flex; justify-content: center; }
        .qtn-app .qsx-ll-grid table[id$="gvLedgerList"] {
            border: 1px solid #d6e2ee !important; border-radius: 10px; overflow: hidden; font-family: var(--qs-font); font-size: 12px;
        }
        .qtn-app .qsx-ll-grid td[class*="dxgvHeader"], .qtn-app .qsx-ll-grid td.grd_head {
            background: #24598c !important; background-image: none !important; color: #fff !important;
            border-color: #3a6d9e !important; font-family: var(--qs-font); font-size: 12px; font-weight: 600; padding: 8px 10px !important;
        }
        .qtn-app .qsx-ll-grid td[class*="dxgvHeader"] a,
        .qtn-app .qsx-ll-grid td[class*="dxgvHeader"] span { color: #fff !important; }
        .qtn-app .qsx-ll-grid tr[class*="dxgvFilterRow"] > td { background: #fff !important; border-color: #e3ebf3 !important; padding: 6px 8px !important; }
        .qtn-app .qsx-ll-grid tr[class*="dxgvDataRow"] > td { background: #fff !important; border-color: #e3ebf3 !important; padding: 7px 10px !important; font-family: var(--qs-font); font-size: 12px; color: var(--qs-text); }
        .qtn-app .qsx-ll-grid tr[class*="dxgvDataRow"].grd_altcolrs > td,
        .qtn-app .qsx-ll-grid tr[class*="dxgvDataRow"][class*="AltRow"] > td { background: #e8f1fb !important; }
        .qtn-app .qsx-ll-grid tr[class*="dxgvDataRow"]:hover > td { background: #dbeafe !important; }
        .qtn-app .qsx-ll-grid tr[class*="dxgvDataRow"] a { color: #24598c; font-weight: 600; text-decoration: none; }
        .qtn-app .qsx-ll-grid tr[class*="dxgvDataRow"] a:hover { text-decoration: underline; }
        .qtn-app .qsx-ll-grid tr[class*="dxgvFooter"] > td,
        .qtn-app .qsx-ll-grid tr[class*="dxgvFooter"] { background: #24598c !important; background-image: none !important; border-color: #24598c !important; color: #fff !important; height: 10px; }
        .qtn-app .qsx-ll-grid [class*="dxgvStatusBar"] td,
        .qtn-app .qsx-ll-grid tr[class*="dxgvStatusBar"] { background: #f8fafc !important; background-image: none !important; border-color: #e3ebf3 !important; }

        /* Filter-row editors: theme box, field fills the cell, single steel-blue button */
        .qtn-app .qsx-ll-grid tr[class*="dxgvFilterRow"] > td table[class*="dxeButtonEdit"],
        .qtn-app .qsx-ll-grid tr[class*="dxgvFilterRow"] > td table[class*="dxeTextBox"] { width: 100% !important; }
        .qtn-app .qsx-ll-grid table[class*="dxeTextBox"],
        .qtn-app .qsx-ll-grid table[class*="dxeButtonEdit"] {
            border: 1.5px solid var(--qs-border) !important; border-radius: 6px; background: #fff !important;
            border-collapse: separate; overflow: hidden; box-sizing: border-box; height: 28px;
        }
        .qtn-app .qsx-ll-grid table[class*="dxe"] td[class*="dxic"] { width: 100%; padding: 0 6px !important; background: transparent !important; }
        .qtn-app .qsx-ll-grid input[class*="dxeEditArea"] {
            width: 100% !important; border: 0 !important; box-shadow: none !important; background: transparent !important;
            font-family: var(--qs-font); font-size: 12px; color: var(--qs-text); padding: 0 !important; outline: none;
        }
        .qtn-app .qsx-ll-grid table[class*="dxeTextBox"]:focus-within,
        .qtn-app .qsx-ll-grid table[class*="dxeButtonEdit"]:focus-within { border-color: var(--qs-accent) !important; box-shadow: var(--qs-focus-ring); }
        .qtn-app .qsx-ll-grid table[class*="dxeButtonEdit"]:not([class*="dxeDisabled"]) td[class*="dxeButtonEditButton"] {
            background: #24598c !important; background-image: none !important; border-color: #1d4e7e !important;
            width: 22px !important; min-width: 22px; max-width: 22px; padding: 0 3px !important;
        }
        .qtn-app .qsx-ll-grid table[class*="dxeButtonEdit"] > tbody > tr > td[class*="dxeButtonEditButton"]:not(:last-child),
        .qtn-app .qsx-ll-grid table[class*="dxeButtonEdit"] > tbody > tr > td[class*="ClearButton"] { display: none !important; }
        .qtn-app .qsx-ll-grid table[class*="dxeButtonEdit"] > tbody > tr > td:not([class*="dxeButtonEditButton"]) { width: 100% !important; }

        /* Pager */
        .qtn-app .qsx-ll-grid [class*="dxgvPagerBottomPanel"],
        .qtn-app .qsx-ll-grid [class*="dxpLite"], .qtn-app .qsx-ll-grid [class*="dxpControl"] { background: #fff !important; background-image: none !important; font-family: var(--qs-font); font-size: 12px; }
        .qtn-app .qsx-ll-grid [class*="dxpCurrentPageNumber"] { background: #24598c !important; color: #fff !important; border-radius: 4px; padding: 1px 6px; }
        .qtn-app .qsx-ll-grid [class*="dxpPageNumber"], .qtn-app .qsx-ll-grid [class*="dxpButton"] { color: #24598c !important; }
    </style>

</head>
<body>
    <form id="form1" runat="server">
        <asp:HiddenField ID="hidListDark" runat="server" />
        <asp:HiddenField ID="hidLedgerTypeID" runat="server" />
        <div id="qsxFitRoot">
        <div class="qsx-page qtn-app">
            <div class="qsx-header">
                <div class="qsx-header__left">
                    <div class="qsx-header__icon">&#128203;</div>
                    <div>
                        <div class="qs-title">Ledger List</div>
                        <div class="qs-subtitle">Masters</div>
                    </div>
                </div>
                <div class="qsx-header__right">
                    <div class="qsx-header__actions">
                        <input id="btnLedgerModify" class="btn" tabindex="79" type="button" onclick="fnLedgerList();"
                            value="Assign/Release" runat="server" />
                    </div>
                </div>
            </div>

            <div class="qs-card qs-gap qsx-ll-card">
                <div class="qs-section-hd"><div class="qs-section-hd__dot"></div>Ledgers</div>
                <div class="qs-card__body">
                    <div class="qsx-ll-grid">
                        <asp:Panel ID="PnlLedgerList" runat="server" Width="700px">
                            <dxwgv:ASPxGridView ID="gvLedgerList" runat="server" AutoGenerateColumns="false" ClientInstanceName="gvLedgerList"
                                EnableCallBacks="true" KeyFieldName="SaleEscalateID" Settings-ShowStatusBar="Visible"
                                Width="700px">
                                <Styles AlternatingRow-CssClass="grd_altcolrs" Row-CssClass="grd_content" Header-CssClass="grd_head"
                                    Footer-CssClass="grd_head">
                                </Styles>
                                <SettingsPager PageSize="10" AllButton-Visible="true" AlwaysShowPager="true">
                                </SettingsPager>
                                <Columns>

                                    <dxwgv:GridViewDataColumn Caption="FA_LedgerID" FieldName="FA_LedgerID" Visible="false">
                                        <HeaderStyle HorizontalAlign="Center" />
                                        <CellStyle HorizontalAlign="Left">
                                        </CellStyle>
                                    </dxwgv:GridViewDataColumn>

                                    <dxwgv:GridViewDataColumn Caption="Ledger Name" FieldName="LedgerName" VisibleIndex="1">
                                        <HeaderStyle HorizontalAlign="Center" />
                                        <CellStyle HorizontalAlign="Left">
                                        </CellStyle>
                                         <DataItemTemplate>
                                                <a href='../FA/TN_Ledger_Master.aspx?id=<%# Eval("FA_LedgerID") & "&ctrlmode=1"%>'
                                                    target="bor_blank">
                                                    <%#Eval("LedgerName")%>
                                                </a>
                                            </DataItemTemplate>
                                    </dxwgv:GridViewDataColumn>
                                     <dxwgv:GridViewDataColumn Caption="Group Name" FieldName="GroupName" VisibleIndex="2">
                                        <HeaderStyle HorizontalAlign="Center" />
                                        <CellStyle HorizontalAlign="Left">
                                        </CellStyle>
                                    </dxwgv:GridViewDataColumn>
                                     <dxwgv:GridViewDataColumn Caption="LAIE" FieldName="LAIE" VisibleIndex="3">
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
                                    <Footer BackColor="#3C7FAF" ForeColor="White" HorizontalAlign="Right">
                                    </Footer>
                                </Styles>
                                <Settings ShowFooter="True" ShowFilterRow="True" ShowFilterRowMenu="True"
                                 ShowHeaderFilterButton="True" />
                            </dxwgv:ASPxGridView>
                        </asp:Panel>
                    </div>
                </div>
            </div>
        </div></div><%-- /qsx-page /qsxFitRoot --%>
    </form>
</body>
</html>
