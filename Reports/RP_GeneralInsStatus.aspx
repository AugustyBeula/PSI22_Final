<%@ Page Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false" CodeFile="RP_GeneralInsStatus.aspx.vb" Inherits="Reports_RP_GeneralInsStatus" Title="General Returnable Status" %>

<%@ Register Assembly="CrystalDecisions.Web, Version=13.0.2000.0, Culture=neutral, PublicKeyToken=692fbea5521e1304" Namespace="CrystalDecisions.Web" TagPrefix="CR" %>
<%@ Register TagPrefix="usrctrl" TagName="SearchList" Src="~/Usr_Ctrl/UsrCtrl_SearchListVer2.ascx" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script language='javascript' src="../js/RP_Date_RequestHandler.js" type="text/javascript"></script>
    <script language='javascript' src="../js/calendar.js" type="text/javascript"></script>
    <script language='javascript' src="../js/calendar-en.js" type="text/javascript"></script>
    <script language='javascript' src="../js/calendar-setup.js" type="text/javascript"></script>
    <script language='javascript' src="../js/calendar1.js" type="text/javascript"></script>
    <script language='javascript' src="../js/RP_DateCompare.js" type="text/javascript"></script>
    <script language='javascript' src="../js/ideavalidation.js" type="text/javascript"></script>
    <script language='javascript' src="../js/RP_ReportSearch.js" type="text/javascript"></script>

    <!-- Redesign: same look as Reports/RP_SalesOrderReg.aspx (qsx header, Filter card,
         Report card shown only while a report is loaded).
         Original markup: RP_GeneralInsStatus.aspx.bak_predesign. All control IDs unchanged. -->
    <link rel="stylesheet" href="../css/quotation-page.css?v=1" />
    <link rel="stylesheet" href="../css/report-redesign.css?v=7" />
    <style type="text/css">
        /* report-redesign.css hides a filter card that has no PnlDateFilter panel; keep it visible.
           The Name suggestion list opens over the Report card below. */
        .qtn-app .qsx-filtercard { display: block !important; position: relative; z-index: 20; overflow: visible !important; }
        .qtn-app .qsx-filtercard .qs-card__body { overflow: visible !important; }
        /* Name: the page script shows either the plain text box or the search list. */
        .qtn-app .gst-name input.txtbox { width: 100% !important; height: 26px; box-sizing: border-box; }
        /* Crystal report: centred in its card, scrolls sideways if wider than the card. */
        .qtn-app .qrg-crystal { display: flex; flex-direction: column; align-items: safe center; overflow-x: auto; }
        /* Report card only while a report is shown: once loaded, the viewer renders child
           elements whose IDs start with "...GeneralInStatus_" (toolbar, pages). Before Search and
           after Clear it renders none, so the card stays hidden. */
        .qtn-app .qrg-rptcard:not(:has([id*="GeneralInStatus_"])) { display: none; }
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
                    <div class="qs-title">General Returnable Status</div>
                    <div class="qs-subtitle">Stock / Reports</div>
                </div>
            </div>
        </div>

    <table border="0" cellpadding="0" cellspacing="0" width="100%" align="center" class="bor_table qsx-maintable">
        <tr style="display: none;">
            <td>
                <asp:HiddenField ID="hidCurrDt" runat="server" />
                <asp:HiddenField ID="hidSupplier" runat="server" />
                <asp:HiddenField ID="hidItem" runat="server" />
                <asp:HiddenField ID="hidPartNumber" runat="server" />
                <asp:HiddenField ID="hidItemId" runat="server" />
                <asp:HiddenField ID="hidGenChange" runat="server" />
            </td>
        </tr>
        <!--Filter-->
        <tr>
            <td>
                <div class="qrg-err">
                    <asp:Label runat="server" ID="lblErrMsg" CssClass="error_msg"></asp:Label>
                </div>
                <div class="qs-card qs-gap qsx-filtercard">
                    <div class="qs-section-hd"><div class="qs-section-hd__dot"></div>Filter</div>
                    <div class="qs-card__body">
                        <div class="qrg-fgrid" style="--qrg-cols:2; --qrg-fw:290px;">
                            <span class="qs-label">Date From</span>
                            <div class="qrg-date">
                                <input id="txtDateFrom" runat="server" borderwidth="1px" maxlength="50" width="90px" enabled="false"
                                    class="txtbox_date" type="text" readonly="readOnly" tabindex="1" />
                                <button id="btndtfrm" type="reset" causesvalidation="false" class="btn" tabindex="2" title="Pick date">&#128197;</button>
                            </div>
                            <span class="qs-label">Date To</span>
                            <div class="qrg-date">
                                <input id="txtDateTo" runat="server" borderwidth="1px" maxlength="50" width="90px" enabled="false"
                                    class="txtbox_date" type="text" readonly="readOnly" tabindex="3" />
                                <button id="btndtto" type="reset" causesvalidation="false" class="btn" tabindex="4" title="Pick date">&#128197;</button>
                            </div>

                            <span class="qs-label">Due Date From</span>
                            <div class="qrg-date">
                                <input name="text" type="text" class="txtbox_date" id="txtDueFrom" tabindex="7" maxlength="50" readonly="readOnly"
                                    width="90px" runat="server" borderwidth="1px" enabled="false" />
                                <button id="btnDueFrom" type="reset" causesvalidation="false" class="btn" tabindex="8" title="Pick date">&#128197;</button>
                            </div>
                            <span class="qs-label">Due Date To</span>
                            <div class="qrg-date">
                                <input id="txtDueTo" runat="server" borderwidth="1px" maxlength="50" width="90px" enabled="false"
                                    class="txtbox_date" type="text" readonly="readOnly" tabindex="9" />
                                <button id="btnDueTo" type="reset" causesvalidation="false" class="btn" tabindex="10" title="Pick date">&#128197;</button>
                            </div>

                            <span class="qs-label">No From</span>
                            <div>
                                <asp:TextBox ID="txtNoFrom" runat="server" CssClass="txtbox" TabIndex="5"></asp:TextBox>
                            </div>
                            <span class="qs-label">No To</span>
                            <div>
                                <asp:TextBox ID="txtTo" runat="server" CssClass="txtbox" TabIndex="6"></asp:TextBox>
                            </div>

                            <span class="qs-label">Bal Qty</span>
                            <div>
                                <asp:DropDownList runat="server" ID="cboBalQty" CssClass="txtbox" TabIndex="12">
                                    <asp:ListItem Value="0">All</asp:ListItem>
                                    <asp:ListItem Value="1">>0</asp:ListItem>
                                    <asp:ListItem Value="2">=0</asp:ListItem>
                                </asp:DropDownList>
                            </div>
                            <span class="qs-label">Rcvd From</span>
                            <div>
                                <asp:DropDownList ID="cboReceivedFrom" runat="server" CssClass="txtbox" onchange="fnSuCuExe(2);" TabIndex="13">
                                    <asp:ListItem Value="0">Select</asp:ListItem>
                                    <asp:ListItem Value="1">Supplier</asp:ListItem>
                                    <asp:ListItem Value="2">Customer</asp:ListItem>
                                    <asp:ListItem Value="3">Executive</asp:ListItem>
                                    <asp:ListItem Value="4">Others</asp:ListItem>
                                </asp:DropDownList>
                            </div>

                            <span class="qs-label">Item</span>
                            <div>
                                <asp:TextBox ID="txtItem" runat="server" CssClass="txtbox" TabIndex="11"></asp:TextBox>
                            </div>
                            <span class="qs-label">Name</span>
                            <div class="qrg-cust gst-name">
                                <asp:TextBox ID="txtName" runat="server" CssClass="txtbox" TabIndex="14"></asp:TextBox>
                                <usrctrl:SearchList ID="usrctrlSupplier" TabIndex="14" runat="server" WebServiceName="SearchList" WebFunctionName="GetSupCusExeData"
                                    ItemSelectedJsFn="fnSupplierSelected();" DelayTime="250" ListHeight="170" MaxLength="50" UsrCtrlWidth="280"
                                    ValidateJsFn="fnSuCuExe(1);"></usrctrl:SearchList>
                            </div>

                            <span class="qs-label">Order By</span>
                            <div>
                                <asp:DropDownList ID="cboOrderBy" runat="server" CssClass="txtbox" TabIndex="15">
                                    <asp:ListItem Text="No" Value="1"></asp:ListItem>
                                    <asp:ListItem Text="Date" Value="2"></asp:ListItem>
                                </asp:DropDownList>
                            </div>
                            <span class="qs-label"></span>
                            <div></div>
                        </div>
                        <div class="qrg-actions">
                            <asp:Button runat="server" ID="btnSearch" CssClass="btn" Text="Search" TabIndex="17" OnClientClick="return fnSoSFromToDateCompare();"></asp:Button>
                            <asp:Button runat="server" ID="btnClear" CssClass="btn" Text="Clear" TabIndex="18"></asp:Button>
                        </div>
                    </div>
                </div>
            </td>
        </tr>
        <!--Report-->
        <tr>
            <td>
                <div class="qs-card qs-gap qrg-rptcard">
                    <div class="qs-section-hd"><div class="qs-section-hd__dot"></div>Report</div>
                    <div class="qs-card__body qrg-crystal">
                        <CR:CrystalReportViewer ID="GeneralInStatus" runat="server" AutoDataBind="true" HasSearchButton="False"
                            HasToggleGroupTreeButton="False" ToolPanelView="None"></CR:CrystalReportViewer>
                    </div>
                </div>
            </td>
        </tr>
        <!--End Report-->
    </table>
    </div>
    </div>
</asp:Content>
