<%@ Page Language="VB" MasterPageFile="~/General/MasterPage.master" AutoEventWireup="true"
    CodeFile="GSTRFiling.aspx.vb" Inherits="Masters_GSTRFiling" Title="GST Filing" %>

<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dxtc" %>
<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dxwgv" %>

<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dxe" %>
<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dxw" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
<script type="text/javascript">
   function showHide()
    {
    var pnl=document.getElementById("IdeatecMaster_ContentPlaceHolder1_Pnl_hideShow");
    pnl.style.display="none";
    }
       function fnvalidate()
    {
      var strerrmsg="";
      var cboState=document.getElementById("IdeatecMaster_ContentPlaceHolder1_cboStates");
     if (cboState.selectedIndex=="0")
        strerrmsg+="State \n";
     if(strerrmsg!="")
       {
        alert("Enter Valid Data for.\n" +strerrmsg);
        return false;
       }
     else
        return true;
   }
   
   // Voucher Status list: DevExpress places it wrongly at browser zoom (e.g. 150%),
   // so put it straight under the box, left edges lined up, every time it opens.
   function gsfAlignDropDown(s) {
       function place() {
           var main = s.GetMainElement();
           var pw = main ? (document.getElementById(main.id + "_DDD_PW-1") ||
                            document.querySelector('[id^="' + main.id + '_DDD_PW"]')) : null;
           if (!pw || pw.style.display == "none") return;
           // Header.ascx (qsxFit) shrinks the page with body CSS zoom at higher browser zoom:
           // getBoundingClientRect is in screen (zoomed) pixels, style.left/top are not.
           var z = parseFloat(document.body.style.zoom) || 1;
           var r = main.getBoundingClientRect();
           var op = pw.offsetParent;
           var left, top;
           if (!op || op === document.body || op === document.documentElement) {
               var cb = (op === document.body && getComputedStyle(document.body).position != "static")
                        ? document.body : document.documentElement;
               var b = cb.getBoundingClientRect();
               left = (r.left - b.left) / z;
               top = (r.bottom - b.top) / z;
           } else {
               var o = op.getBoundingClientRect();
               left = (r.left - o.left) / z - op.clientLeft + op.scrollLeft;
               top = (r.bottom - o.top) / z - op.clientTop + op.scrollTop;
           }
           pw.style.left = Math.round(left) + "px";
           pw.style.top = Math.round(top + 2) + "px";
           pw.style.minWidth = Math.round(r.width / z) + "px";
       }
       place();
       setTimeout(place, 0);
       setTimeout(place, 120);
   }

   function fnvalidateGrid()
   {
   if (GvGSTRNonFilling.GetSelectedRowCount()==0)
   {
   alert("Select atleast one row.");
   return false;
   }
   else
   {
   return true;
   }
   }

   function fnvalidateExport() {

       var strmsg = ""
       var cboExport = document.getElementById("IdeatecMaster_ContentPlaceHolder1_cboExport")
       if (cboExport.value == "-1") {
           strmsg = "Export Type \n"
       }

       if (strmsg != "") {
           var strerrmsg = "Enter Valid Data For .\n"
           alert(strerrmsg + strmsg);
           return false;
       }
       else
           return true;
   }

   
</script>
    <link href="../css/GSTFiling.css" rel="stylesheet" type="text/css" />

    <script language='javascript' src="../js/calendar.js" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar-en.js" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar-setup.js" type="text/javascript"></script>

    <script language='javascript' src="../js/RP_Date_RequestHandler.js" type="text/javascript"></script>


    <!-- Redesign: qsx header, Filing card (State / Voucher Status, last and next filing month, Nil Return /
         Clear / Validate GST Number), Vouchers card shown when a month is opened. Original markup:
         GSTRFiling.aspx.bak_predesign. All control IDs unchanged. -->
    <link rel="stylesheet" href="../css/quotation-page.css?v=1" />
    <link rel="stylesheet" href="../css/report-redesign.css?v=7" />
    <style type="text/css">
        .qtn-app .qsx-filtercard { display: block !important; position: relative; z-index: 20; overflow: visible !important; }
        .qtn-app .qsx-filtercard .qs-card__body { overflow: visible !important; }
        .qtn-app .gsf-grid.qrg-fgrid { grid-template-columns: max-content 220px max-content 130px; justify-content: center; column-gap: 14px; }
        .qtn-app .gsf-grid > .gsf-right { padding-left: 30px; }
        .qtn-app .gsf-grid select.txtbox { width: 100% !important; height: 30px; box-sizing: border-box; }
        /* Voucher Status (DevExpress combo) drawn like the State dropdown: white rounded box, plain chevron. */
        .qtn-app .gsf-grid table[id$="cboStatusExport"] {
            width: 100% !important; height: 30px !important; box-sizing: border-box;
            border: 1px solid var(--qs-border, #cbd5e1) !important; border-radius: 6px;
            background: #fff !important; background-image: none !important;
            border-collapse: separate; border-spacing: 0; overflow: hidden;
        }
        .qtn-app .gsf-grid table[id$="cboStatusExport"]:focus-within { border-color: var(--qs-accent, #2563eb) !important; box-shadow: var(--qs-focus-ring, 0 0 0 3px rgba(37,99,235,.15)); }
        .qtn-app .gsf-grid table[id$="cboStatusExport"] td { background: transparent !important; background-image: none !important; border: 0 !important; }
        .qtn-app .gsf-grid table[id$="cboStatusExport"] td:not([class*="dxeButton"]) { width: 100% !important; padding: 0 0 0 10px !important; }
        .qtn-app .gsf-grid table[id$="cboStatusExport"] input {
            width: 100% !important; border: 0 !important; box-shadow: none !important; background: transparent !important;
            font-family: var(--qs-font) !important; font-size: var(--qs-fs-sm) !important; font-weight: 400 !important;
            color: var(--qs-text) !important; padding: 0 !important; outline: none; cursor: default;
        }
        /* Its drop-down list: same font as the State list, white rounded panel, blue hover/selected row. */
        [id*="cboStatusExport_DDD"] [class*="dxpc-content"],
        [id*="cboStatusExport_DDD"] table[class*="dxeListBox"] { padding: 0 !important; background: #fff !important; }
        [id*="cboStatusExport_DDD"] [class*="dxpc-mainDiv"],
        [id*="cboStatusExport_DDD"] table[class*="dxeListBox"] {
            border: 1px solid var(--qs-border, #cbd5e1) !important; border-radius: 6px; overflow: hidden;
            box-shadow: 0 6px 18px rgba(15, 23, 42, .12);
        }
        [id*="cboStatusExport_DDD"] td[class*="dxeListBoxItem"] {
            font-family: var(--qs-font) !important; font-size: var(--qs-fs-sm) !important;
            color: var(--qs-text) !important; padding: 5px 10px !important;
            border: 0 !important; background: #fff !important; background-image: none !important;
        }
        [id*="cboStatusExport_DDD"] td[class*="dxeListBoxItemHover"] { background: #eff6ff !important; }
        [id*="cboStatusExport_DDD"] td[class*="dxeListBoxItemSelected"] { background: #2563eb !important; color: #fff !important; }
        .qtn-app .gsf-grid table[id$="cboStatusExport"] input::selection { background: transparent; color: inherit; }
        .qtn-app .gsf-grid table[id$="cboStatusExport"] td[class*="dxeButton"] {
            width: 26px !important; min-width: 26px; padding: 0 !important; cursor: pointer;
            background: url("data:image/svg+xml,%3Csvg xmlns='http://www.w3.org/2000/svg' width='12' height='12' viewBox='0 0 12 12'%3E%3Cpath d='M2.5 4.5 6 8l3.5-3.5' fill='none' stroke='%23111827' stroke-width='1.8' stroke-linecap='round' stroke-linejoin='round'/%3E%3C/svg%3E") no-repeat center !important;
        }
        .qtn-app .gsf-grid table[id$="cboStatusExport"] td[class*="dxeButton"] > * { visibility: hidden; }
        .qtn-app .gsf-grid .lbl { font-weight: 600; }

        /* Last / next filing month: label | month link + status, in a light-blue panel. */
        .qtn-app .gsf-info {
            display: grid; grid-template-columns: max-content max-content; column-gap: 18px; row-gap: 10px;
            align-items: center; justify-content: center;
            margin: 16px auto 4px; padding: 12px 22px; width: fit-content;
            background: #eff6ff; border: 1px solid rgba(37, 99, 235, .15); border-radius: 10px;
        }
        .qtn-app .gsf-info > div { display: flex; align-items: center; gap: 14px; white-space: nowrap; }
        .qtn-app .gsf-info a.lbl { font-weight: 700; color: #2563eb !important; }

        /* Buttons sized like the header Save / List / Reset buttons on the master pages. */
        .qtn-app .qrg-actions .btn,
        .qtn-app .gsf-res .btn {
            height: 26px !important; min-width: 60px; width: auto !important;
            padding: 0 12px !important; font-size: var(--qs-fs-sm, 12px) !important;
            line-height: 24px !important; border-radius: var(--qs-r-sm, 6px) !important;
            margin: 0 3px !important; box-sizing: border-box;
        }
        .qtn-app .gsf-msg { text-align: center; }
        .qtn-app .gsf-msg .error_msg:empty { display: none; }

        /* Vouchers card: the code-behind shows the panel with an inline display:table-cell. */
        .qtn-app [id$="Pnl_hideShow"][style*="table-cell"] { display: block !important; }
        .qtn-app .gsf-res .qs-card__body { overflow-x: auto; }
        .qtn-app .gsf-res .qfu-grid { margin-left: auto !important; margin-right: auto !important; }
        .qtn-app .gsf-res .hiddencol { display: none !important; }
        .qtn-app .gsf-res .gsf-act { text-align: center; margin: 6px 0; }
        .qtn-app .gsf-res .gsf-act:not(:has(input)) { display: none; }
    </style>

    <asp:ScriptManager ID="SM_InvExpToTally" EnablePartialRendering="true" runat="server">
    </asp:ScriptManager>
    <div style="display: none;">
        <asp:HiddenField ID="hidCurrDt" runat="server" />
        <asp:HiddenField ID="hidGUID" runat="server" />
    </div>
    <asp:UpdateProgress ID="udpMsg" runat="server" AssociatedUpdatePanelID="UpdatePanel1">
        <ProgressTemplate>
            <img src="../images/Progress.gif" alt="" />&nbsp;
        </ProgressTemplate>
    </asp:UpdateProgress>

    <div id="qsxFitRoot">
    <div class="qsx-page qtn-app">
        <div class="qsx-header">
            <div class="qsx-header__left">
                <div class="qsx-header__icon">&#129534;</div>
                <div>
                    <div class="qs-title">GSTR1 Filing</div>
                    <div class="qs-subtitle">GSTR</div>
                </div>
            </div>
        </div>

        <!--Filing-->
        <div class="qs-card qs-gap qsx-filtercard">
            <div class="qs-section-hd"><div class="qs-section-hd__dot"></div>Filing</div>
            <div class="qs-card__body">
                <asp:UpdatePanel ID="UpdatePanel2" runat="server" UpdateMode="Conditional">
                    <ContentTemplate>
                        <div class="qrg-fgrid gsf-grid">
                            <span class="qs-label">State</span>
                            <div>
                                <asp:DropDownList ID="cboStates" runat="server" CssClass="txtbox" Width="200" TabIndex="1" onchange="showHide();">
                                </asp:DropDownList>
                            </div>
                            <span class="qs-label gsf-right">
                                <dxe:ASPxLabel ID="lbl_Statis" runat="server" Text="Voucher Status" CssClass="lbl">
                                </dxe:ASPxLabel>
                            </span>
                            <div>
                                <dxe:ASPxComboBox ID="cboStatusExport" AutoPostBack="true" TabIndex="0" runat="server"
                                    Width="130" CssClass="txtbox" Height="30">
                                    <ClientSideEvents DropDown="function(s, e) { gsfAlignDropDown(s); }" />
                                    <Items>
                                        <dxe:ListEditItem Text="All" Value="-1" />
                                        <dxe:ListEditItem Text="New" Value="1" />
                                        <dxe:ListEditItem Text="Modified" Value="2" />
                                    </Items>
                                </dxe:ASPxComboBox>
                            </div>
                        </div>
                    </ContentTemplate>
                </asp:UpdatePanel>

                <div class="gsf-info">
                    <dxe:ASPxLabel ID="lbl1" runat="server" Text="1. Last GST Filing done for the month of" CssClass="lbl">
                    </dxe:ASPxLabel>
                    <div>
                        <asp:LinkButton ID="lnk_lastGSTRfilled" runat="server" CssClass="lbl" ForeColor="blue"
                            Font-Underline="true" TabIndex="1" OnClientClick="return fnvalidate();"></asp:LinkButton>
                        <dxe:ASPxLabel ID="lbl_NilReturn" runat="server" Font-Bold="true" ForeColor="Red" CssClass="lbl">
                        </dxe:ASPxLabel>
                    </div>
                    <dxe:ASPxLabel ID="lbl2" runat="server" Text="2. Next GST Filing to be done for the month of" CssClass="lbl">
                    </dxe:ASPxLabel>
                    <div>
                        <asp:LinkButton ID="lnk_NextGSTRFilling" runat="server" CssClass="lbl" ForeColor="blue"
                            Font-Underline="true" TabIndex="2" OnClientClick="return fnvalidate();"></asp:LinkButton>
                        <%--  <dxe:ASPxLabel ID="lbl_monthwise" runat="server" Font-Bold="true" ForeColor="Green"
                                CssClass="lbl">
                            </dxe:ASPxLabel>--%>
                        <dxe:ASPxLabel ID="lbl_Remainingdays" runat="server" Font-Bold="true" ForeColor="green" CssClass="lbl">
                        </dxe:ASPxLabel>
                    </div>
                </div>

                <div class="qrg-actions">
                    <asp:Button ID="btn_Return" runat="server" Text="Nil Return" CssClass="btn" TabIndex="12"></asp:Button>
                    <asp:Button ID="btn_Clear" runat="server" Text="Clear" CssClass="btn" TabIndex="12"></asp:Button>
                    <asp:Button ID="btnValidate" runat="server" Text="Validate GST Number" CssClass="btn" TabIndex="5" />
                </div>
                <div class="gsf-msg">
                    <asp:UpdatePanel ID="UpdatePanelMSG" runat="server" UpdateMode="Always">
                        <ContentTemplate>
                            <asp:Label ID="lblMessage" runat="server" CssClass="error_msg" Text=""></asp:Label>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                    <asp:UpdatePanel ID="pnlProgressImage" runat="server" UpdateMode="Conditional">
                        <ContentTemplate>
                            <asp:UpdateProgress ID="UpdateProgress1" runat="server">
                                <ProgressTemplate>
                                    <div id="processMessage">
                                        Validating&hellip;<br />
                                        <br />
                                        <img src="../images/Progress.gif" alt="" />&nbsp;
                                    </div>
                                </ProgressTemplate>
                            </asp:UpdateProgress>
                        </ContentTemplate>
                        <Triggers>
                            <asp:AsyncPostBackTrigger ControlID="btnValidate" EventName="Click"></asp:AsyncPostBackTrigger>
                        </Triggers>
                    </asp:UpdatePanel>
                </div>
            </div>
        </div>

        <!--Vouchers (shown when a filing month is opened)-->
        <asp:UpdatePanel ID="UpdatePanel1" runat="server" UpdateMode="Conditional">
            <ContentTemplate>
                <asp:Panel ID="Pnl_hideShow" CssClass="hiddencol" runat="server">
                    <div class="qs-card qs-gap gsf-res">
                        <div class="qs-section-hd"><div class="qs-section-hd__dot"></div>Vouchers</div>
                        <div class="qs-card__body">
                            <div class="gsf-act">
                                <asp:Button ID="btnUpdateFile" runat="server" Text="Update" CssClass="btn" Visible="false" OnClientClick="return fnvalidateGrid();"
                                    TabIndex="13" />
                            </div>
                            <div class="gsf-msg">
                                <asp:Label runat="server" ID="lblErr" CssClass="error_msg"></asp:Label>
                            </div>
                                    <dxwgv:ASPxGridView ID="gvwGSTRFilling" ClientInstanceName="gvwGSTRFilling" runat="server"
                                        AutoGenerateColumns="False" SettingsPager-Mode="ShowPager" KeyFieldName="SNo"
                                        Styles-SelectedRow-CssClass="dxwgvFocusedRow" Width="1132px" CssClass="qfu-grid">
                                        <SettingsEditing Mode="EditForm" NewItemRowPosition="Bottom" />
                                        <Columns>
                                            <dxwgv:GridViewDataColumn Caption="" FieldName="VID" Visible="false">
                                                <DataItemTemplate>
                                                    <dxe:ASPxLabel ID="lbl_VID" runat="server" Text='<%# Eval("VID")%>'>
                                                    </dxe:ASPxLabel>
                                                </DataItemTemplate>
                                                <CellStyle CssClass="hiddencol">
                                                </CellStyle>
                                            </dxwgv:GridViewDataColumn>
                                            <dxwgv:GridViewDataColumn Caption="V.No" VisibleIndex="0" FieldName="VNo" Width="50">
                                                <HeaderStyle HorizontalAlign="Center" />
                                                <CellStyle HorizontalAlign="Left">
                                                </CellStyle>
                                            </dxwgv:GridViewDataColumn>
                                            <dxwgv:GridViewDataDateColumn Caption="V.Date" FieldName="VDate" PropertiesDateEdit-DisplayFormatString="dd-MMM-yyyy"
                                                Width="90" Settings-AllowAutoFilter="false" >
                                                <HeaderStyle HorizontalAlign="Center" />
                                                <CellStyle HorizontalAlign="Left">
                                                </CellStyle>
                                            </dxwgv:GridViewDataDateColumn>
                                            <dxwgv:GridViewDataColumn Caption="Module Type" FieldName="ModuleType" Width="100">
                                                <DataItemTemplate>
                                                    <dxe:ASPxLabel ID="lbl_Moduletype" runat="server" Text='<%# Eval("ModuleType")%>'>
                                                    </dxe:ASPxLabel>
                                                </DataItemTemplate>
                                                <HeaderStyle HorizontalAlign="Center" />
                                                <CellStyle HorizontalAlign="Left">
                                                </CellStyle>
                                            </dxwgv:GridViewDataColumn>
                                            <dxwgv:GridViewDataColumn Caption="Supplier/Customer Name" FieldName="Supplier/Customer Name"
                                                Width="180">
                                                <HeaderStyle HorizontalAlign="Center" />
                                                <CellStyle HorizontalAlign="Left">
                                                </CellStyle>
                                            </dxwgv:GridViewDataColumn>
                                            <dxwgv:GridViewDataColumn Caption="Supplier/Customer GSTIN" FieldName="GSTIN" Width="160">
                                                <HeaderStyle HorizontalAlign="Center" />
                                                <CellStyle HorizontalAlign="Left">
                                                </CellStyle>
                                            </dxwgv:GridViewDataColumn>
                                            <dxwgv:GridViewDataColumn Caption="Total Qty" FieldName="TotalQuantity" Width="90">
                                                <HeaderStyle HorizontalAlign="Center" />
                                                <CellStyle HorizontalAlign="right">
                                                </CellStyle>
                                            </dxwgv:GridViewDataColumn>
                                            <dxwgv:GridViewDataColumn Caption="Total Amount" FieldName="TotalAmount" Width="90">
                                                <HeaderStyle HorizontalAlign="Center" />
                                                <CellStyle HorizontalAlign="right">
                                                </CellStyle>
                                            </dxwgv:GridViewDataColumn>
                                            <dxwgv:GridViewDataColumn Caption="Total TaxAmount" FieldName="TotalTaxAmount" Width="100">
                                                <HeaderStyle HorizontalAlign="Center" />
                                                <CellStyle HorizontalAlign="right">
                                                </CellStyle>
                                            </dxwgv:GridViewDataColumn>
                                            <dxwgv:GridViewDataColumn Caption="Filing Month" FieldName="FilingMonth" Width="70">
                                                <HeaderStyle HorizontalAlign="Center" />
                                                <CellStyle HorizontalAlign="Left">
                                                </CellStyle>
                                            </dxwgv:GridViewDataColumn>
                                            <dxwgv:GridViewDataColumn Caption="Filing Year" FieldName="FilingYear" Width="80">
                                                <HeaderStyle HorizontalAlign="Center" />
                                                <CellStyle HorizontalAlign="right">
                                                </CellStyle>
                                            </dxwgv:GridViewDataColumn>
                                            <dxwgv:GridViewDataColumn Caption="Voucher Status" FieldName="VStatus" Width="100">
                                                <HeaderStyle HorizontalAlign="Center" />
                                                <CellStyle HorizontalAlign="Left">
                                                </CellStyle>
                                            </dxwgv:GridViewDataColumn>
                                            <dxwgv:GridViewDataCheckColumn Caption="Is Filing" FieldName="IsFiling" Visible="false"
                                                Width="60">
                                                <HeaderStyle HorizontalAlign="Center" />
                                                <CellStyle HorizontalAlign="Left">
                                                </CellStyle>
                                                <%-- <DataItemTemplate>
                             <dxe:ASPxCheckBox ID="chkIsFilled" runat="server" ClientEnabled="false"   Checked ='<%# Eval("IsFiling")%>' ClientInstanceName ="chkIsFilled"  >
                   </dxe:ASPxCheckBox>
                            </DataItemTemplate>--%>
                                            </dxwgv:GridViewDataCheckColumn>
                                        </Columns>
                                        <Settings ShowFooter="True" ShowFilterRow="True" ShowFilterBar="Visible" ShowFilterRowMenu="True"
                                            ShowGroupPanel="True" ShowHeaderFilterButton="True" />
                                        <SettingsBehavior ColumnResizeMode="Disabled" />
                                        <SettingsPager AllButton-Visible="true" PrevPageButton-Visible="true" PageSize="20"
                                            NextPageButton-Visible="true">
                                        </SettingsPager>
                                    </dxwgv:ASPxGridView>
                                    <dxwgv:ASPxGridView ID="GvGSTRNonFilling" ClientInstanceName="GvGSTRNonFilling" runat="server"
                                        Visible="false" AutoGenerateColumns="False" SettingsPager-Mode="ShowPager" KeyFieldName="SNo"
                                        Styles-SelectedRow-CssClass="dxwgvFocusedRow" Width="1080px" CssClass="qfu-grid">
                                        <SettingsEditing Mode="EditForm" NewItemRowPosition="Bottom" />
                                        <Columns>
                                            <dxwgv:GridViewDataColumn Caption="" FieldName="VID" Visible="false">
                                                <DataItemTemplate>
                                                    <dxe:ASPxLabel ID="lbl_VID" runat="server" Text='<%# Eval("VID")%>'>
                                                    </dxe:ASPxLabel>
                                                </DataItemTemplate>
                                                <CellStyle CssClass="hiddencol">
                                                </CellStyle>
                                            </dxwgv:GridViewDataColumn>
                                            <dxwgv:GridViewDataColumn Caption="V.No" VisibleIndex="0" FieldName="VNo" Width="50">
                                                <HeaderStyle HorizontalAlign="Center" />
                                                <CellStyle HorizontalAlign="Left">
                                                </CellStyle>
                                            </dxwgv:GridViewDataColumn>
                                            <dxwgv:GridViewDataDateColumn Caption="V.Date" FieldName="VDate" PropertiesDateEdit-DisplayFormatString="dd-MMM-yyyy"
                                                Width="100" Settings-AllowAutoFilter="false">
                                                <HeaderStyle HorizontalAlign="Center" />
                                                <CellStyle HorizontalAlign="Left">
                                                </CellStyle>
                                            </dxwgv:GridViewDataDateColumn>
                                            <dxwgv:GridViewDataColumn Caption="Module Type" FieldName="ModuleType" Width="100">
                                                <DataItemTemplate>
                                                    <dxe:ASPxLabel ID="lbl_Moduletype" runat="server" Text='<%# Eval("ModuleType")%>'>
                                                    </dxe:ASPxLabel>
                                                </DataItemTemplate>
                                                <HeaderStyle HorizontalAlign="Center" />
                                                <CellStyle HorizontalAlign="Left">
                                                </CellStyle>
                                            </dxwgv:GridViewDataColumn>
                                            <dxwgv:GridViewDataColumn Caption="Supplier/Customer Name" FieldName="Supplier/Customer Name"
                                                Width="200">
                                                <HeaderStyle HorizontalAlign="Center" />
                                                <CellStyle HorizontalAlign="Left">
                                                </CellStyle>
                                            </dxwgv:GridViewDataColumn>
                                            <dxwgv:GridViewDataColumn Caption="Supplier/Customer GSTIN" FieldName="GSTIN" Width="160">
                                                <HeaderStyle HorizontalAlign="Center" />
                                                <CellStyle HorizontalAlign="Left">
                                                </CellStyle>
                                            </dxwgv:GridViewDataColumn>
                                            <dxwgv:GridViewDataColumn Caption="Total Qty" FieldName="TotalQuantity" Width="100">
                                                <HeaderStyle HorizontalAlign="Center" />
                                                <CellStyle HorizontalAlign="right">
                                                </CellStyle>
                                            </dxwgv:GridViewDataColumn>
                                            <dxwgv:GridViewDataColumn Caption="Total Amount" FieldName="TotalAmount" Width="100">
                                                <HeaderStyle HorizontalAlign="Center" />
                                                <CellStyle HorizontalAlign="right">
                                                </CellStyle>
                                            </dxwgv:GridViewDataColumn>
                                            <dxwgv:GridViewDataColumn Caption="Total TaxAmount" FieldName="TotalTaxAmount" Width="110">
                                                <HeaderStyle HorizontalAlign="Center" />
                                                <CellStyle HorizontalAlign="right">
                                                </CellStyle>
                                            </dxwgv:GridViewDataColumn>
                                            <dxwgv:GridViewDataColumn Caption="Voucher Status" FieldName="VStatus" Width="100">
                                                <HeaderStyle HorizontalAlign="Center" />
                                                <CellStyle HorizontalAlign="Left">
                                                </CellStyle>
                                            </dxwgv:GridViewDataColumn>
                                            <dxwgv:GridViewCommandColumn Caption="#" ShowSelectCheckbox="true" Width="15">
                                                <HeaderTemplate>
                                                    <input type="checkbox" onclick="GvGSTRNonFilling.SelectAllRowsOnPage(this.checked);"
                                                        title="Select/Unselect all rows on the page" />
                                                </HeaderTemplate>
                                            </dxwgv:GridViewCommandColumn>
                                        </Columns>
                                        <Settings ShowFooter="True" ShowFilterRow="True" ShowFilterBar="Visible" ShowFilterRowMenu="True"
                                            ShowGroupPanel="True" ShowHeaderFilterButton="True" />
                                        <SettingsBehavior ColumnResizeMode="Disabled" />
                                        <SettingsPager AllButton-Visible="true" PrevPageButton-Visible="true" PageSize="20"
                                            NextPageButton-Visible="true">
                                        </SettingsPager>
                                    </dxwgv:ASPxGridView>
                            <div class="gsf-act">
                                <asp:Button ID="btnUpdate" runat="server" Text="Update" CssClass="btn" Visible="false" OnClientClick="return fnvalidateGrid();"
                                    TabIndex="13" />
                            </div>
                            <div class="gsf-msg">
                                <asp:Label runat="server" ID="lblErrMsg" CssClass="error_msg"></asp:Label>
                            </div>
                        </div>
                    </div>
                </asp:Panel>
            </ContentTemplate>
        </asp:UpdatePanel>
    </div>
    </div>
    <asp:Panel ID="pnlpopup" runat="server" Style="display: none" class="bor_table">
        <table border="1" class="bor_table" align="center" width="200">
            <tr>
                <td align="center" class="head">
                    <asp:Label ID="Lbl_Months" runat="server" Text="Select Month" TabIndex="14"></asp:Label>
                </td>
            </tr>
            <tr>
                <td>
                    <asp:PlaceHolder ID="ph_month" runat="server"></asp:PlaceHolder>
                </td>
            </tr>
            <tr>
                <td align="center">
                    <asp:Button ID="btn_close" runat="server" Text="Close" CssClass="btn" TabIndex="27" />
                </td>
            </tr>
            <tr>
                <td height="5">
                </td>
            </tr>
        </table>
    </asp:Panel>
</asp:Content>
