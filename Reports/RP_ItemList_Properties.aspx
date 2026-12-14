<%@ Page Language="VB" MaintainScrollPositionOnPostback="true" AutoEventWireup="true" MasterPageFile="~/General/Transaction.master"
    CodeFile="RP_ItemList_Properties.aspx.vb" Inherits="Reports_RP_ItemList_Properties"
    Title="Item List Properties" %>

<%@ Register TagPrefix="usrctrl" TagName="Header" Src="~/Usr_Ctrl/UsrCtrk_ItemSearchQuery_Stock_Property.ascx" %>
<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dxtc" %>
<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dxwgv" %>
<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dxe" %>
<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dxw" %>

<asp:Content ID="Content1" ContentPlaceHolderID="contentPlaceHolder1" runat="server">

    <script language='JavaScript' src="../js/RP_ItemList_Properties.js?v=1.5" type='text/javascript'></script>
    <script language='JavaScript' src="../js/UsrCtrl.js" type='text/javascript'></script>
    <script language='javascript' src="../js/UsrCtrlReport.js" type="text/javascript"></script>

    <script type="text/javascript">
        var tim = 0;
        window.onload = function (e) {
            reload();
        }
        function reload() {
            tim = setInterval(function () {
                var hidLoad = document.getElementById("IdeatecTransaction_ContentPlaceHolder1_hidLoad");
                postBackHiddenField(PageContent + "hidLoad");
            }, 60000);
        }
        function canceltimer() {
            window.clearTimeout(tim);  // cancel the timer on each mousemove/click
            reload();  // and restart it
        }
        function setScroll(val) {
            canceltimer();
            document.getElementById("IdeatecTransaction_ContentPlaceHolder1_scrollPos").value = val.scrollTop;
        }
        function scrollTo(what) {
            if (what != "0")
                document.getElementById(what).scrollTop = document.getElementById("IdeatecTransaction_ContentPlaceHolder1_scrollPos").value;
        }
    </script>

    <!-- Redesign: same look as Reports/RP_PurchaseReturn_DevEx.aspx (qsx header with Export,
         grid card with the Quotation Followup grid skin).
         Original markup: RP_ItemList_Properties.aspx.bak_predesign. All control IDs unchanged.
         The search control, Status and Search/Clear were already hidden and stay hidden. -->
    <link rel="stylesheet" href="../css/quotation-page.css?v=1" />
    <link rel="stylesheet" href="../css/report-redesign.css?v=7" />
    <style type="text/css">
        /* The grid has one auto-generated column per property, so it's much wider than the
           page. Keep it inside its card and scroll it sideways there, instead of stretching
           the whole page (which pushed the app bar off to the left). */
        .qtn-app #qsxRepBody { overflow-x: auto !important; overflow-y: hidden; }
        .qtn-app #qsxRepBody .qfu-grid { max-width: none; }
        .qtn-app .qfu-grid td[class*="dxgvHeader"] { white-space: nowrap; }
        .qtn-app .qfu-grid tr[class*="dxgvDataRow"] > td { vertical-align: top; }
    </style>

    <asp:ScriptManager ID="ScriptManager1" EnablePartialRendering="true" runat="server">
        <services>
            <asp:ServiceReference Path="../WebService/SearchList.asmx"></asp:ServiceReference>
        </services>
    </asp:ScriptManager>

    <div id="qsxFitRoot">
    <div class="qsx-page qtn-app">
        <div class="qsx-header">
            <div class="qsx-header__left">
                <div class="qsx-header__icon">&#128203;</div>
                <div>
                    <div class="qs-title">Item List Properties</div>
                    <div class="qs-subtitle">Masters / Reports</div>
                </div>
            </div>
            <div class="qsx-header__right">
                <div class="qrg-tools">
                    <asp:Label ID="lblEType" runat="server" Text="Export"></asp:Label>
                    <asp:DropDownList ID="cboExport" runat="server" Width="125" CssClass="txtbox">
                        <asp:ListItem Text="Pdf" Value="2"></asp:ListItem>
                        <asp:ListItem Text="Xls" Value="3" Selected="True"></asp:ListItem>
                    </asp:DropDownList>
                    <asp:Button ID="btn_Export" TabIndex="8" runat="server" CssClass="btn" Text="Export"></asp:Button>
                </div>
            </div>
        </div>

    <asp:UpdatePanel ID="UpdatePanelSecond" runat="server" UpdateMode="Conditional" ChildrenAsTriggers="false">
        <contenttemplate>
            <table border="0" cellpadding="0" cellspacing="0" width="100%" align="center" class="bor_table qsx-maintable">
                <tbody>
                    <tr style="display: none;">
                        <td class="head">Item List Properties</td>
                    </tr>
                    <tr style="display: none;">
                        <td>
                            <asp:HiddenField ID="hidPropertyGroup" runat="server" />
                            <asp:HiddenField ID="hidFillGrid" runat="server" />
                            <asp:HiddenField ID="hidLoad" runat="server" />
                            <asp:HiddenField ID="hdnScrollTop" runat="server" Value="0" />
                            <asp:HiddenField ID="hidLoadRow" runat="server" />
                            <asp:HiddenField ID="hidRow" runat="server" />
                            <input id="scrollPos" runat="server" type="hidden" value="0" />
                        </td>
                    </tr>
                    <%-- Search control, Status and Search/Clear: hidden on the original page too. --%>
                    <tr style="display: none;">
                        <td class="hiddencol">
                            <usrctrl:Header ID="GRID" runat="server"></usrctrl:Header>
                            Status
                            <asp:DropDownList runat="server" ID="cboStatus" CssClass="txtbox" AutoPostBack="false">
                                <asp:ListItem Value="-1">All</asp:ListItem>
                                <asp:ListItem Value="1">Active</asp:ListItem>
                                <asp:ListItem Value="0">InActive</asp:ListItem>
                            </asp:DropDownList>
                            <asp:Button ID="btnSearch" OnClick="btnSearch_Click" runat="server" CssClass="btn" Width="60" Text="Search"></asp:Button>
                            <asp:Button ID="btnClear" runat="server" CssClass="btn" Width="60" Text="Clear"></asp:Button>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <div class="qrg-err">
                                <asp:Label runat="server" ID="lblErrMsg" CssClass="error_msg"></asp:Label>
                            </div>
                        </td>
                    </tr>
                    <!--Grid-->
                    <tr>
                        <td>
                            <div class="qs-card qs-gap">
                                <div class="qs-section-hd"><div class="qs-section-hd__dot"></div>Items</div>
                                <div class="qs-card__body" id="qsxRepBody">
                                    <asp:UpdatePanel ID="UpdatePanel2" UpdateMode="Conditional" runat="server">
                                        <ContentTemplate>
                                            <dxwgv:ASPxGridView ID="gvwItems" runat="server" AutoGenerateColumns="True" KeyFieldName="ItemID"
                                                SettingsPager-PageSize="10" ClientInstanceName="gvwItems" CssClass="qfu-grid">
                                                <Settings ShowFooter="True" ShowFilterRow="True" ShowFilterBar="Visible" ShowFilterRowMenu="True"
                                                    ShowGroupPanel="True" ShowHeaderFilterButton="True" />
                                                <Styles>
                                                    <Header Font-Bold="True" ForeColor="White" Wrap="False"></Header>
                                                    <AlternatingRow Enabled="True"></AlternatingRow>
                                                    <Cell HorizontalAlign="Left"></Cell>
                                                </Styles>
                                                <SettingsPager AllButton-Visible="true">
                                                </SettingsPager>
                                            </dxwgv:ASPxGridView>
                                        </ContentTemplate>
                                        <Triggers>
                                            <asp:AsyncPostBackTrigger ControlID="hidLoad" EventName="ValueChanged" />
                                        </Triggers>
                                    </asp:UpdatePanel>
                                </div>
                            </div>
                        </td>
                    </tr>
                    <!--End Grid-->
                </tbody>
            </table>
        </contenttemplate>
    </asp:UpdatePanel>

    <dxwgv:ASPxGridViewExporter ID="gvexport_Item" GridViewID="gvwItems" TopMargin="19" LeftMargin="19" RightMargin="19" BottomMargin="19" MaxColumnWidth="100"
        runat="server">
        <PageHeader>
            <Font Size="Smaller"></Font>
        </PageHeader>
        <PageFooter>
            <Font Size="Smaller"></Font>
        </PageFooter>
    </dxwgv:ASPxGridViewExporter>
    </div>
    </div>
</asp:Content>
