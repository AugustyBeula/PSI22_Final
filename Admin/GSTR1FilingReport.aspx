<%@ Page Language="VB" MasterPageFile="~/General/MasterPage.master" AutoEventWireup="true"
    CodeFile="GSTR1FilingReport.aspx.vb" Inherits="Masters_GSTR1FilingReport" Title="GST Filing XLS" %>

<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dxwgv" %>

<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dxe" %>
<%--<%@ Register Assembly="DevExpress.Web.v8.3, Version=8.3.4.0, Culture=neutral, PublicKeyToken=5377c8e3b72b4073"
    Namespace="DevExpress.Web" TagPrefix="dxw" %>--%>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <style type="text/css">
        .dropdown {
            width: auto;
        }
    </style>

    <link href="../css/GSTFiling.css" rel="stylesheet" type="text/css" />

    <!-- Redesign: qsx header (Export appears there after Search), Filter card (State / Month, Search / Clear),
         Result card with the B2B ... Cross Check tabs and their grids. Original markup:
         GSTR1FilingReport.aspx.bak_predesign. All control IDs unchanged. -->
    <link rel="stylesheet" href="../css/quotation-page.css?v=1" />
    <link rel="stylesheet" href="../css/report-redesign.css?v=7" />
    <style type="text/css">
        .qtn-app .qsx-filtercard { display: block !important; position: relative; z-index: 20; overflow: visible !important; }
        .qtn-app .qsx-filtercard .qs-card__body { overflow: visible !important; }
        .qtn-app .gfr-grid.qrg-fgrid { grid-template-columns: max-content 220px max-content 180px; justify-content: center; column-gap: 14px; }
        .qtn-app .gfr-grid > .gfr-right { padding-left: 30px; }
        .qtn-app .gfr-grid select.txtbox { width: 100% !important; height: 30px; box-sizing: border-box; }
        .qtn-app .gfr-nil { text-align: center; margin-top: 8px; }
        .qtn-app .gfr-nil .lbl:empty { display: none; }

        /* Search / Clear sized like the header Save / List / Reset buttons on the master pages. */
        .qtn-app .qrg-actions .btn {
            height: 26px !important; min-width: 60px; width: auto !important;
            padding: 0 12px !important; font-size: var(--qs-fs-sm, 12px) !important;
            line-height: 24px !important; border-radius: var(--qs-r-sm, 6px) !important;
            margin: 0 3px !important; box-sizing: border-box;
        }

        /* Export (shown by the code-behind with display:table-cell after Search) sits in the header. */
        .qtn-app .qsx-header [id$="pnl_export"][style*="table-cell"] { display: flex !important; align-items: center; gap: 8px; }
        .qtn-app .qsx-header [id$="pnl_export"] .lbl { width: auto !important; }
        .qtn-app .qsx-header [id$="pnl_export"] input[id$="btn_Export"] {
            height: 26px; padding: 0 16px; border: 0 !important; border-radius: 13px;
            background: #ffb547 !important; background-image: none !important; color: #2a1a00 !important;
            font-weight: 600; font-size: 13px; cursor: pointer; box-shadow: 0 1px 3px rgba(0,0,0,.2); width: auto !important;
        }

        /* Result card: shown by the code-behind with display:table-cell after Search. */
        .qtn-app [id$="Pnl_hideShow"][style*="table-cell"] { display: block !important; }
        .qtn-app .gfr-res .qs-card__body { overflow-x: auto; }

        /* B2B / B2CL / ... tabs: pills, the selected one steel blue. */
        .qtn-app .gfr-tabbar { margin-bottom: 12px; }
        .qtn-app .gfr-tabbar ul { display: flex; flex-wrap: wrap; gap: 6px; list-style: none; margin: 0; padding: 0; }
        .qtn-app .gfr-tabbar li { float: none !important; margin: 0 !important; padding: 0 !important; background: none !important; border: 0 !important; }
        .qtn-app .gfr-tabbar table, .qtn-app .gfr-tabbar td { background: none !important; border: 0 !important; }
        .qtn-app .gfr-tabbar a.tab, .qtn-app .gfr-tabbar a.selectedtab {
            display: inline-flex !important; align-items: center; justify-content: center;
            height: 28px !important; line-height: 1 !important; box-sizing: border-box;
            vertical-align: middle; margin: 0 !important;
            width: auto !important; padding: 0 16px !important;
            border: 1px solid rgba(37, 99, 235, .25) !important; border-radius: 8px !important;
            background: #eff6ff !important; background-image: none !important;
            color: #1e3a8a !important; font-weight: 600; font-size: 12px; text-decoration: none !important; text-align: center;
        }
        .qtn-app .gfr-tabbar a.tab:hover { background: #dbeafe !important; }
        .qtn-app .gfr-tabbar a.selectedtab, .qtn-app .gfr-tabbar a.tab.selectedtab {
            background: #24598c !important; border-color: #24598c !important; color: #fff !important;
        }

        /* Cross Check: label | : | value rows in a light-blue panel. */
        .qtn-app .gfr-check {
            width: fit-content; min-width: 560px; margin: 4px auto; padding: 12px 22px;
            background: #eff6ff; border: 1px solid rgba(37, 99, 235, .15); border-radius: 10px;
        }
        .qtn-app .gfr-check table { width: 100%; }
        .qtn-app .gfr-check td { padding: 5px 6px; }
        .qtn-app .gfr-check tr:last-child td { border-top: 1px solid rgba(37, 99, 235, .25); padding-top: 9px; }
    </style>

    <asp:ScriptManager ID="SM_GSTReport" EnablePartialRendering="true" runat="server">
    </asp:ScriptManager>
    <script type="text/javascript" language="javascript">
        function showHide() {
            var pnl = document.getElementById("IdeatecMaster_ContentPlaceHolder1_Pnl_hideShow");
            var pnlExport = document.getElementById("IdeatecMaster_ContentPlaceHolder1_pnl_export");
            pnl.style.display = "none";
            pnlExport.style.display = "none";
            lbl_NilReturn.SetText("");

        }
        function fnvalidate() {
            var strerrmsg = "";
            var cboState = document.getElementById("IdeatecMaster_ContentPlaceHolder1_cboStates");
            var cboMonth = document.getElementById("IdeatecMaster_ContentPlaceHolder1_ddlmonth");
            if (cboState.selectedIndex == "0")
                strerrmsg += "State \n";

            if (cboMonth.selectedIndex == "0")
                strerrmsg += "Month \n";

            if (strerrmsg != "") {
                alert("Enter Valid Data for.\n" + strerrmsg);
                return false;
            }
            else
                return true;
        }
        function fnvalidateExport() {

            var strmsg = ""
            var cboExport = document.getElementById("IdeatecMaster_ContentPlaceHolder1_cboExport")
            //if (cboExport.value == "-1") {
            //    strmsg = "Export Type \n"
            //}

            if (strmsg != "") {
                var strerrmsg = "Enter Valid Data For .\n"
                alert(strerrmsg + strmsg);
                return false;
            }
            else
                return true;
        }

    </script>
    <div style="display: none;">
        <asp:HiddenField ID="hidCurrDt" runat="server" />
    </div>

    <div id="qsxFitRoot">
    <div class="qsx-page qtn-app">
        <div class="qsx-header">
            <div class="qsx-header__left">
                <div class="qsx-header__icon">&#128202;</div>
                <div>
                    <div class="qs-title">GSTR1 Filing Report</div>
                    <div class="qs-subtitle">GSTR</div>
                </div>
            </div>
            <div class="qsx-header__right">
                <div class="qrg-tools">
                    <asp:Panel ID="pnl_export" runat="server" CssClass="hiddencol">
                        <asp:Label ID="lblEType" runat="server" Text="Export Type" CssClass="lbl"></asp:Label>
                        <asp:DropDownList ID="cboExport" runat="server" Width="125" CssClass="txtbox">
                            <asp:ListItem Text="All" Value="-1" Selected="True"></asp:ListItem>
                            <asp:ListItem Text="B2B" Value="1"></asp:ListItem>
                            <asp:ListItem Text="B2CL" Value="2"></asp:ListItem>
                            <asp:ListItem Text="B2CS" Value="3"></asp:ListItem>
                            <asp:ListItem Text="EXP" Value="4"></asp:ListItem>
                            <asp:ListItem Text="HSN" Value="5"></asp:ListItem>
                            <asp:ListItem Text="HSN(B2B)" Value="6"></asp:ListItem>
                            <asp:ListItem Text="HSN(B2CS)" Value="7"></asp:ListItem>
                        </asp:DropDownList>
                        <asp:Button ID="btn_Export" TabIndex="8" runat="server" CssClass="btn" Text="Export" OnClientClick="return fnvalidateExport()"></asp:Button>
                    </asp:Panel>
                </div>
            </div>
        </div>

        <!--Filter-->
        <div class="qs-card qs-gap qsx-filtercard">
            <div class="qs-section-hd"><div class="qs-section-hd__dot"></div>Filter</div>
            <div class="qs-card__body">
                <asp:UpdatePanel ID="updMonth" runat="server" UpdateMode="Conditional" ChildrenAsTriggers="false">
                    <ContentTemplate>
                        <div class="qrg-fgrid gfr-grid">
                            <span class="qs-label">State</span>
                            <div>
                                <asp:DropDownList ID="cboStates" runat="server" CssClass="txtbox" Width="200" TabIndex="1" onchange="showHide();">
                                </asp:DropDownList>
                            </div>
                            <span class="qs-label gfr-right">Month</span>
                            <div>
                                                <asp:DropDownList ID="ddlmonth" runat="server" ClientInstanceName="ddlmonth" CssClass="txtbox" onchange="showHide();" Width="200"
                                                    TabIndex="2">
                                                    <%--  <Items>
                                                        <dxe:ListEditItem Text="Select" Value="-1"></dxe:ListEditItem>
                                                        <dxe:ListEditItem Text="Jan" Value="1"></dxe:ListEditItem>
                                                        <dxe:ListEditItem Text="Feb" Value="2"></dxe:ListEditItem>
                                                        <dxe:ListEditItem Text="Mar" Value="3"></dxe:ListEditItem>
                                                        <dxe:ListEditItem Text="Apr" Value="4"></dxe:ListEditItem>
                                                        <dxe:ListEditItem Text="May" Value="5"></dxe:ListEditItem>
                                                        <dxe:ListEditItem Text="Jun" Value="6"></dxe:ListEditItem>
                                                        <dxe:ListEditItem Text="Jul" Value="7"></dxe:ListEditItem>
                                                        <dxe:ListEditItem Text="Aug" Value="8"></dxe:ListEditItem>
                                                        <dxe:ListEditItem Text="Sep" Value="9"></dxe:ListEditItem>
                                                        <dxe:ListEditItem Text="Oct" Value="10"></dxe:ListEditItem>
                                                        <dxe:ListEditItem Text="Nov" Value="11"></dxe:ListEditItem>
                                                        <dxe:ListEditItem Text="Dec" Value="12"></dxe:ListEditItem>
                                                    </Items>--%>
                                                </asp:DropDownList>
                            </div>
                        </div>
                    </ContentTemplate>
                </asp:UpdatePanel>
                <div class="qrg-actions">
                    <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="btn" TabIndex="3" OnClientClick="return fnvalidate();" />
                    <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="btn" TabIndex="4" />
                </div>
                <div class="gfr-nil">
                    <dxe:ASPxLabel ID="lbl_NilReturn" runat="server" Font-Bold="true" ClientInstanceName="lbl_NilReturn"
                        ForeColor="Red" CssClass="lbl">
                    </dxe:ASPxLabel>
                </div>
            </div>
        </div>

        <!--Result (shown after Search)-->
        <asp:Panel ID="Pnl_hideShow" CssClass="hiddencol" runat="server">
            <div class="qs-card qs-gap gfr-res">
                <div class="qs-section-hd"><div class="qs-section-hd__dot"></div>GSTR1 Details</div>
                <div class="qs-card__body">
                    <asp:UpdatePanel ID="UpdatePanel2" runat="server" UpdateMode="Conditional" ChildrenAsTriggers="false">
                        <ContentTemplate>
                            <div class="gfr-tabbar">
                                <asp:Menu ID="Menu1" Orientation="Horizontal" StaticMenuItemStyle-CssClass="tab"
                                    StaticSelectedStyle-CssClass="selectedtab" CssClass="tabs" runat="server" OnMenuItemClick="Menu1_MenuItemClick">
                                    <Items>
                                        <asp:MenuItem Text="B2B" Value="0" Selected="true"></asp:MenuItem>
                                        <asp:MenuItem Text="B2CL" Value="1"></asp:MenuItem>
                                        <asp:MenuItem Text="B2CS" Value="2"></asp:MenuItem>
                                        <asp:MenuItem Text="EXP" Value="3"></asp:MenuItem>
                                        <asp:MenuItem Text="HSN" Value="4"></asp:MenuItem>
                                        <asp:MenuItem Text="HSN(B2B)" Value="5"></asp:MenuItem>
                                        <asp:MenuItem Text="HSN(B2CS)" Value="6"></asp:MenuItem>
                                        <asp:MenuItem Text="Cross Check" Value="7"></asp:MenuItem>
                                    </Items>
                                </asp:Menu>
                            </div>
                            <div>
                                            <asp:MultiView ID="MultiView1" ActiveViewIndex="0" runat="server">
                                                <asp:View ID="View1" runat="server">
                                                    <table align="center" width="100%">
                                                        <tr>
                                                            <td>
                                                                <dxwgv:ASPxGridView ID="GridView1" runat="server" AutoGenerateColumns="true" Width="100%" CssClass="qfu-grid">
                                                                    <Settings ShowFilterRow="true" ShowFilterBar="Visible" ShowFilterRowMenu="true" ShowGroupedColumns="true" ShowHeaderFilterButton="true" ShowGroupPanel="true" />
                                                                    <SettingsBehavior AllowDragDrop="true" AllowGroup="true" ColumnResizeMode="Control"
                                                                        AllowSort="true" />
                                                                    <SettingsPager AllButton-Visible="true" Mode="ShowPager">
                                                                    </SettingsPager>
                                                                </dxwgv:ASPxGridView>
                                                            </td>
                                                        </tr>
                                                    </table>

                                                </asp:View>
                                                <asp:View ID="View2" runat="server">
                                                    <table align="center" width="100%">
                                                        <tr>
                                                            <td>
                                                                <dxwgv:ASPxGridView ID="GridView2" runat="server" AutoGenerateColumns="true" Width="100%" CssClass="qfu-grid">
                                                                    <Settings ShowFilterRow="true" ShowFilterBar="Visible" ShowFilterRowMenu="true" ShowGroupedColumns="true" ShowHeaderFilterButton="true"
                                                                        ShowGroupPanel="true" />
                                                                    <SettingsBehavior AllowDragDrop="true" AllowGroup="true" ColumnResizeMode="Control"
                                                                        AllowSort="true" />
                                                                    <SettingsPager AllButton-Visible="true" Mode="ShowPager">
                                                                    </SettingsPager>
                                                                </dxwgv:ASPxGridView>
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </asp:View>
                                                <asp:View ID="View3" runat="server">
                                                    <table align="center" width="100%">
                                                        <tr>
                                                            <td>
                                                                <dxwgv:ASPxGridView ID="GridView3" runat="server" AutoGenerateColumns="true" Width="100%" CssClass="qfu-grid">
                                                                    <Settings ShowFilterRow="true" ShowFilterBar="Visible" ShowFilterRowMenu="true" ShowGroupedColumns="true" ShowHeaderFilterButton="true"
                                                                        ShowGroupPanel="true" />
                                                                    <SettingsBehavior AllowDragDrop="true" AllowGroup="true" ColumnResizeMode="Control"
                                                                        AllowSort="true" />
                                                                    <SettingsPager AllButton-Visible="true" Mode="ShowPager">
                                                                    </SettingsPager>
                                                                </dxwgv:ASPxGridView>
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </asp:View>
                                                <asp:View ID="View4" runat="server">
                                                    <table align="center" width="100%">
                                                        <tr>
                                                            <td>
                                                                <dxwgv:ASPxGridView ID="GridView4" runat="server" AutoGenerateColumns="true" Width="100%" CssClass="qfu-grid">
                                                                    <Settings ShowFilterRow="true" ShowFilterBar="Visible" ShowFilterRowMenu="true" ShowGroupedColumns="true" ShowHeaderFilterButton="true"
                                                                        ShowGroupPanel="true" />
                                                                    <SettingsBehavior AllowDragDrop="true" AllowGroup="true" ColumnResizeMode="Control"
                                                                        AllowSort="true" />
                                                                    <SettingsPager AllButton-Visible="true" Mode="ShowPager">
                                                                    </SettingsPager>
                                                                </dxwgv:ASPxGridView>
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </asp:View>
                                                <asp:View ID="View5" runat="server">
                                                    <table align="center" width="100%">
                                                        <tr>
                                                            <td>
                                                                <dxwgv:ASPxGridView ID="GridView5" runat="server" AutoGenerateColumns="true" Width="100%" CssClass="qfu-grid">
                                                                    <Settings ShowFilterRow="true" ShowFilterBar="Visible" ShowFilterRowMenu="true" ShowGroupedColumns="true" ShowHeaderFilterButton="true"
                                                                        ShowGroupPanel="true" />
                                                                    <SettingsBehavior AllowDragDrop="true" AllowGroup="true" ColumnResizeMode="Control"
                                                                        AllowSort="true" />
                                                                    <SettingsPager AllButton-Visible="true" Mode="ShowPager">
                                                                    </SettingsPager>
                                                                </dxwgv:ASPxGridView>
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </asp:View>

                                                 <asp:View ID="View6" runat="server">
                                                    <table align="center" width="100%">
                                                        <tr>
                                                            <td>
                                                                <dx:ASPxGridView ID="GridView6" runat="server" AutoGenerateColumns="true" Width="100%" CssClass="qfu-grid">
                                                                    <Settings ShowFilterRow="true" ShowFilterBar="Visible" ShowFilterRowMenu="true" ShowGroupedColumns="true" ShowHeaderFilterButton="true"
                                                                        ShowGroupPanel="true" />
                                                                    <SettingsBehavior AllowDragDrop="true" AllowGroup="true" ColumnResizeMode="Control"
                                                                        AllowSort="true" />
                                                                    <SettingsPager AllButton-Visible="true" Mode="ShowPager">
                                                                    </SettingsPager>
                                                                </dx:ASPxGridView>
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </asp:View>
                                                <asp:View ID="View7" runat="server">
                                                    <table align="center" width="100%">
                                                        <tr>
                                                            <td>
                                                                <dx:ASPxGridView ID="GridView7" runat="server" AutoGenerateColumns="true" Width="100%" CssClass="qfu-grid">
                                                                    <Settings ShowFilterRow="true" ShowFilterBar="Visible" ShowFilterRowMenu="true" ShowGroupedColumns="true" ShowHeaderFilterButton="true"
                                                                        ShowGroupPanel="true" />
                                                                    <SettingsBehavior AllowDragDrop="true" AllowGroup="true" ColumnResizeMode="Control"
                                                                        AllowSort="true" />
                                                                    <SettingsPager AllButton-Visible="true" Mode="ShowPager">
                                                                    </SettingsPager>
                                                                </dx:ASPxGridView>
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </asp:View>
                                                <asp:View ID="View8" runat="server">
                                                    <div class="gfr-check">
                                                        <table align="center" width="500">
                                                            <tr>
                                                                <td align="right" width="350">
                                                                    <asp:Label ID="lbl_b2b" runat="server" Text="B2B Value" CssClass="lbl"></asp:Label>
                                                                </td>
                                                                <td>
                                                                    <asp:Label ID="lbl_colon1" runat="server" Text=":" CssClass="lbl"></asp:Label>
                                                                </td>
                                                                <td align="right" width="150">
                                                                    <asp:Label ID="lbl_b2bValue" runat="server" CssClass="lbl" Font-Bold="true"></asp:Label>
                                                                </td>
                                                            </tr>

                                                            <tr>
                                                                <td align="right">
                                                                    <asp:Label ID="lbl_B2CL" runat="server" Text="B2CL Value" CssClass="lbl"></asp:Label>
                                                                </td>
                                                                <td>
                                                                    <asp:Label ID="lbl_Colon3" runat="server" Text=":" CssClass="lbl"></asp:Label>
                                                                </td>
                                                                <td align="right">
                                                                    <asp:Label ID="lbl_B2CLValue" runat="server" CssClass="lbl" Font-Bold="true"></asp:Label>
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td align="right">
                                                                    <asp:Label ID="lbl_B2CS" runat="server" Text="B2CS Value" CssClass="lbl"></asp:Label>
                                                                </td>
                                                                <td>
                                                                    <asp:Label ID="lbl_Colon2" runat="server" Text=":" CssClass="lbl"></asp:Label>
                                                                </td>
                                                                <td align="right">
                                                                    <asp:Label ID="lbl_B2CSValue" runat="server" CssClass="lbl" Font-Bold="true"></asp:Label>
                                                                </td>
                                                            </tr>

                                                            <tr>
                                                                <td align="right" width="350">
                                                                    <asp:Label ID="lbl_EXP" runat="server" Text="EXP Value" CssClass="lbl"></asp:Label>
                                                                </td>
                                                                <td>
                                                                    <asp:Label ID="lbl_Colon6" runat="server" Text=":" CssClass="lbl"></asp:Label>
                                                                </td>
                                                                <td align="right" width="150">
                                                                    <asp:Label ID="lbl_EXPValue" runat="server" CssClass="lbl" Font-Bold="true"></asp:Label>
                                                                </td>
                                                            </tr>

                                                            <tr>
                                                                <td align="right">
                                                                    <asp:Label ID="lbl_HSN" runat="server" Text="HSN Value" CssClass="lbl"></asp:Label>
                                                                </td>
                                                                <td>
                                                                    <asp:Label ID="lbl_Colon4" runat="server" Text=":" CssClass="lbl"></asp:Label>
                                                                </td>
                                                                <td align="right">
                                                                    <asp:Label ID="lbl_HSNValue" runat="server" CssClass="lbl" Font-Bold="true"></asp:Label>
                                                                </td>
                                                            </tr>

                                                            <tr>
                                                                <td align="right">
                                                                    <asp:Label ID="lbl_Crosscheck" runat="server" Text="( B2B Value + B2CL Value + B2CS Value + EXP Value ) - HSN Value" CssClass="lbl"></asp:Label>
                                                                </td>
                                                                <td>
                                                                    <asp:Label ID="lbl_Colon5" runat="server" Text=":" CssClass="lbl"></asp:Label>
                                                                </td>
                                                                <td align="right">
                                                                    <asp:Label ID="lbl_CrosscheckValue" runat="server" CssClass="lbl" Font-Bold="true"></asp:Label>
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </div>
                                                </asp:View>
                                            </asp:MultiView>
                            </div>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </div>
            </div>
        </asp:Panel>
    </div>
    </div>

    <asp:UpdateProgress ID="udpMsg" runat="server">
        <ProgressTemplate>
            <img src="../images/Progress.gif" alt="" />&nbsp;
        </ProgressTemplate>
    </asp:UpdateProgress>
</asp:Content>