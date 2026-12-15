<%@ Page Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false" CodeFile="RP_AdhocInStatus.aspx.vb" Inherits="Reports_RP_AdhocInStatus" title="Adhoc Returnable Status" %>
<%@ Register Assembly="CrystalDecisions.Web, Version=13.0.2000.0, Culture=neutral, PublicKeyToken=692fbea5521e1304" Namespace="CrystalDecisions.Web" TagPrefix="CR" %>
<%@ Register TagPrefix="usrctrl" TagName="SearchList" Src="~/Usr_Ctrl/UsrCtrl_SearchListVer2.ascx"%>    
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script language='javascript' src="../js/RP_Date_RequestHandler.js" type="text/javascript"></script>
    <script language='javascript' src="../js/calendar.js" type="text/javascript"></script>
    <script language='javascript' src="../js/calendar-en.js" type="text/javascript"></script>
    <script language='javascript' src="../js/calendar-setup.js" type="text/javascript"></script>
    <script language='javascript' src="../js/calendar1.js" type="text/javascript"></script>
    <script language='javascript' src="../js/RP_DateCompare.js" type="text/javascript"></script>
    <script language='javascript' src="../js/ideavalidation.js" type="text/javascript"></script>
    <script language='javascript' src="../js/RP_AdhocStockinReturnStatus.js" type="text/javascript"></script>

    <!-- Redesign: same look as Reports/RP_GeneralInsStatus.aspx (qsx header, Filter card,
         Report card shown only while a report is loaded).
         Original markup: RP_AdhocInStatus.aspx.bak_predesign. All control IDs unchanged. -->
    <link rel="stylesheet" href="../css/quotation-page.css?v=1" />
    <link rel="stylesheet" href="../css/report-redesign.css?v=7" />
    <style type="text/css">
        /* report-redesign.css hides a filter card that has no PnlDateFilter panel; keep it visible.
           Search lists open over the Report card below. */
        .qtn-app .qsx-filtercard { display: block !important; position: relative; z-index: 20; overflow: visible !important; }
        .qtn-app .qsx-filtercard .qs-card__body { overflow: visible !important; }
        /* Name: the page script shows either the plain text box or the search list; the "..."
           name-search button sits to its right. */
        .qtn-app .ast-name { display: flex; align-items: flex-start; gap: 6px; }
        .qtn-app .ast-name > .qrg-cust { flex: 1 1 auto; min-width: 0; }
        .qtn-app .ast-name input.txtbox { width: 100% !important; height: 26px; box-sizing: border-box; }
        .qtn-app .ast-name input.btn { flex: 0 0 auto; height: 26px; min-width: 32px; padding: 0 8px; border-radius: 6px; cursor: pointer; }
        /* Filter laid out like the old page (see the comment in the markup). Fixed column widths
           so the fields that span three columns cannot stretch the short "To" columns. */
        .qtn-app .ast-grid.qrg-fgrid { grid-template-columns: max-content 160px 26px 160px max-content 140px 26px 140px; }
        .qtn-app .ast-grid > .ast-to { padding-left: 0; }
        .qtn-app .ast-grid > .ast-right { padding-left: 40px; }
        .qtn-app .ast-wide { grid-column: span 3; min-width: 0; }
        .qtn-app .ast-wide > select.txtbox { width: 100% !important; }
        .qtn-app .qrg-cust select[id$="lstitems"] { width: 100% !important; min-width: 290px; box-sizing: border-box; background: #fff; }
        /* Order By in its own small bordered box, centred, as on the old page. */
        .qtn-app .ast-orderby { display: flex; justify-content: center; margin-top: 14px; }
        .qtn-app .ast-orderby__box { display: inline-flex; align-items: center; gap: 8px; padding: 8px 14px;
            border: 1px solid #c9d7e5; border-radius: 8px; background: #f7fafd; }
        .qtn-app .ast-orderby__box select { width: 90px !important; }        /* Crystal report: centred in its card, scrolls sideways if wider than the card. */
        .qtn-app .qrg-crystal { display: flex; flex-direction: column; align-items: safe center; overflow-x: auto; }
        /* Report card only while a report is shown: once loaded, the viewer renders child
           elements whose IDs start with "...AdhocInStatus_" (toolbar, pages). */
        .qtn-app .qrg-rptcard:not(:has([id*="AdhocInStatus_"])) { display: none; }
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
                <div class="qsx-header__icon">&#128229;</div>
                <div>
                    <div class="qs-title">Adhoc Returnable Status</div>
                    <div class="qs-subtitle">Stock / Reports</div>
                </div>
            </div>
        </div>

        <div style="display: none;">
            <asp:HiddenField ID="hidCurrDt" runat="server" />
            <asp:HiddenField ID="hidSupplier" runat="server" />
            <asp:HiddenField ID="hidbr" runat="server" />
            <asp:HiddenField ID="hidCusbranch" runat="server" />
            <asp:HiddenField ID="hidItem" runat="server" />
            <asp:HiddenField ID="hidPartNumber" runat="server" />
            <asp:HiddenField ID="hidItemId" runat="server" />
            <asp:HiddenField ID="hidGenChange" runat="server" />
        </div>

        <div class="qrg-err">
            <asp:Label runat="server" ID="lblErrMsg" CssClass="error_msg"></asp:Label>
        </div>

        <!--Filter-->
        <div class="qs-card qs-gap qsx-filtercard">
            <div class="qs-section-hd"><div class="qs-section-hd__dot"></div>Filter</div>
            <div class="qs-card__body">
                <!-- Same arrangement as the old page:
                     Date From [..] To [..]          No From [..] To [..]
                     Due Date From [..] To [..]      Bal Qty [..]
                     Received From [.............]      Name [.............] [...]
                     Part Number [.............]     Item [.............]
                     then Order By in its own box. -->
                <div class="qrg-fgrid ast-grid">
                    <span class="qs-label">Date From</span>
                    <div class="qrg-date">
                        <input id="txtDateFrom" runat="server" borderwidth="1px" maxlength="50" width="90px" enabled="false"
                            class="txtbox_date" type="text" readonly="readOnly" tabindex="1" />
                        <button id="btndtfrm" type="reset" causesvalidation="false" class="btn" tabindex="2" title="Pick date">&#128197;</button>
                    </div>
                    <span class="qs-label ast-to">To</span>
                    <div class="qrg-date">
                        <input id="txtDateTo" runat="server" borderwidth="1px" maxlength="50" width="90px" enabled="false"
                            class="txtbox_date" type="text" readonly="readOnly" tabindex="3" />
                        <button id="btndtto" type="reset" causesvalidation="false" class="btn" tabindex="4" title="Pick date">&#128197;</button>
                    </div>
                    <span class="qs-label ast-right">No From</span>
                    <div>
                        <asp:TextBox ID="txtNoFrom" runat="server" CssClass="txtbox" TabIndex="5" onkeypress="if (isNaN( String.fromCharCode(event.keyCode) )) return false;"></asp:TextBox>
                    </div>
                    <span class="qs-label ast-to">To</span>
                    <div>
                        <asp:TextBox ID="txtTo" runat="server" CssClass="txtbox" TabIndex="6" onkeypress="if (isNaN( String.fromCharCode(event.keyCode) )) return false;"></asp:TextBox>
                    </div>

                    <span class="qs-label">Due Date From</span>
                    <div class="qrg-date">
                        <input name="text" type="text" class="txtbox_date" id="txtDueFrom" tabindex="7" maxlength="50" readonly="readOnly"
                            width="90px" runat="server" borderwidth="1px" enabled="false" />
                        <button id="btnDueFrom" type="reset" causesvalidation="false" class="btn" tabindex="8" title="Pick date">&#128197;</button>
                    </div>
                    <span class="qs-label ast-to">To</span>
                    <div class="qrg-date">
                        <input id="txtDueTo" runat="server" borderwidth="1px" maxlength="50" width="90px" enabled="false"
                            class="txtbox_date" type="text" readonly="readOnly" tabindex="9" />
                        <button id="btnDueTo" type="reset" causesvalidation="false" class="btn" tabindex="10" title="Pick date">&#128197;</button>
                    </div>
                    <span class="qs-label ast-right">Bal Qty</span>
                    <div>
                        <asp:DropDownList runat="server" ID="cboBalQty" CssClass="txtbox" TabIndex="11">
                            <asp:ListItem Value="0">All</asp:ListItem>
                            <asp:ListItem Value="1">>0</asp:ListItem>
                            <asp:ListItem Value="2">=0</asp:ListItem>
                        </asp:DropDownList>
                    </div>
                    <span></span>
                    <div></div>

                    <span class="qs-label">Received From</span>
                    <div class="ast-wide">
                        <asp:DropDownList ID="cboReceivedFrom" runat="server" CssClass="txtbox" onchange="fnSuCuExe(2);" TabIndex="12">
                            <asp:ListItem Value="0">Select</asp:ListItem>
                            <asp:ListItem Value="1">Supplier</asp:ListItem>
                            <asp:ListItem Value="2">Customer</asp:ListItem>
                            <asp:ListItem Value="3">Executive</asp:ListItem>
                            <asp:ListItem Value="4">Others</asp:ListItem>
                        </asp:DropDownList>
                    </div>
                    <span class="qs-label ast-right">Name</span>
                    <div class="ast-wide ast-name">
                        <div class="qrg-cust">
                            <asp:TextBox ID="txtName" TabIndex="13" runat="server" CssClass="txtbox" MaxLength="50"></asp:TextBox><usrctrl:SearchList ID="usrctrlSupplier" TabIndex="13" runat="server" WebServiceName="SearchList"
                                WebFunctionName="GetSupCusExeData" ItemSelectedJsFn="fnSupplierSelected();" ValidateJsFn="fnSuCuExe(1);" MaxLength="50"
                                DelayTime="250" ListHeight="170" UsrCtrlWidth="290" UsrCtrlListWidth="300"></usrctrl:SearchList>
                        </div>
                        <input id="btnname" class="btn" tabindex="14" onclick="fnNameSearch();" type="button"
                            value="..." runat="server" title="Search name" />
                    </div>

                    <span class="qs-label">Part Number</span>
                    <div class="ast-wide qrg-cust">
                        <usrctrl:SearchList ID="usrctrlPartNumber" runat="server" MaxLength="50" UsrCtrlWidth="366"
                            ListHeight="170" DelayTime="250" ItemSelectedJsFn="fnItemselectedPart();" WebServiceName="SearchList"
                            WebFunctionName="GetNonServiceItemData" UsrCtrlListWidth="366" TabIndex="15"
                            ValidateJsFn="fnPartNumberValidate();"></usrctrl:SearchList>
                    </div>
                    <span class="qs-label ast-right">Item</span>
                    <div class="ast-wide qrg-cust">
                        <usrctrl:SearchList ID="usrctrlItem" runat="server" MaxLength="50" UsrCtrlWidth="336"
                            ListHeight="170" DelayTime="250" ItemSelectedJsFn="fnItemselected();" WebServiceName="SearchList"
                            WebFunctionName="GetUsrCtrlItemName" UsrCtrlListWidth="336" TabIndex="16" ValidateJsFn="fnItemValidate();"></usrctrl:SearchList>
                    </div>
                </div>
                <div class="ast-orderby">
                    <div class="ast-orderby__box">
                        <span class="qs-label">Order By</span>
                        <asp:DropDownList ID="cboOrderBy" runat="server" CssClass="txtbox" TabIndex="17">
                            <asp:ListItem Text="No" Value="1"></asp:ListItem>
                            <asp:ListItem Text="Date" Value="2"></asp:ListItem>
                        </asp:DropDownList>
                    </div>
                </div>
                <div class="qrg-actions">
                    <asp:Button runat="server" ID="btnSearch" CssClass="btn" Text="Search" TabIndex="18" OnClientClick="return fnValidate();"></asp:Button>
                    <asp:Button runat="server" ID="btnClear" CssClass="btn" Text="Clear" TabIndex="19"></asp:Button>
                </div>
            </div>
        </div>

        <!--Report-->
        <div class="qs-card qs-gap qrg-rptcard">
            <div class="qs-section-hd"><div class="qs-section-hd__dot"></div>Report</div>
            <div class="qs-card__body qrg-crystal">
                <CR:CrystalReportViewer ID="AdhocInStatus" runat="server" AutoDataBind="true" HasSearchButton="False"
                    HasToggleGroupTreeButton="False" ToolPanelView="None"></CR:CrystalReportViewer>
            </div>
        </div>
    </div>
    </div>
</asp:Content>
