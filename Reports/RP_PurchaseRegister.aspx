<%@ Page Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false"
    CodeFile="RP_PurchaseRegister.aspx.vb" Inherits="Reports_RP_PurchaseRegister"
    Title="Purchase Register" %>

<%@ Register Assembly="CrystalDecisions.Web, Version=13.0.2000.0, Culture=neutral, PublicKeyToken=692fbea5521e1304"
    Namespace="CrystalDecisions.Web" TagPrefix="CR" %>
<%@ Register TagPrefix="usrctrl" TagName="SearchList" Src="~/Usr_Ctrl/UsrCtrl_SearchListVer2.ascx" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <script language='javascript' src="../js/RP_Date_RequestHandler.js" type="text/javascript"></script>
    <script language='javascript' src="../js/calendar.js" type="text/javascript"></script>
    <script language='javascript' src="../js/calendar-en.js" type="text/javascript"></script>
    <script language='javascript' src="../js/calendar-setup.js" type="text/javascript"></script>
    <script language='javascript' src="../js/calendar1.js" type="text/javascript"></script>
    <script language='javascript' src="../js/RP_DateCompare.js" type="text/javascript"></script>
    <script language='javascript' src="../js/ideavalidation.js" type="text/javascript"></script>
    <script language='javascript' src="../js/RP_PurchaseRegisterVoucherno.js" type="text/javascript"></script>
    <script language='javascript' src="../js/RP_ReportSearch.js" type="text/javascript"></script>

    <!-- Redesign: same look as Reports/RP_PurchaseOrderReg.aspx (qsx header, Filter card,
         Report card shown only while a report is loaded).
         Original markup: RP_PurchaseRegister.aspx.bak_predesign. All control IDs unchanged. -->
    <link rel="stylesheet" href="../css/quotation-page.css?v=1" />
    <link rel="stylesheet" href="../css/report-redesign.css?v=7" />
    <style type="text/css">
        /* report-redesign.css hides a filter card that has no PnlDateFilter panel; keep it visible.
           Supplier / Part Number suggestion lists open over the Report card below. */
        .qtn-app .qsx-filtercard { display: block !important; position: relative; z-index: 20; overflow: visible !important; }
        .qtn-app .qsx-filtercard .qs-card__body { overflow: visible !important; }
        /* Crystal report: centred in its card, scrolls sideways if wider than the card. */
        .qtn-app .qrg-crystal { display: flex; flex-direction: column; align-items: safe center; overflow-x: auto; }
        /* Report card only while a report is shown: once loaded, the viewer renders child
           elements whose IDs start with "...PurchaseRegister_" (toolbar, pages). Before
           Search and after Clear it renders none, so the card stays hidden. */
        .qtn-app .qrg-rptcard:not(:has([id*="PurchaseRegister_"])) { display: none; }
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
                <div class="qsx-header__icon">&#129534;</div>
                <div>
                    <div class="qs-title">Purchase Register Report</div>
                    <div class="qs-subtitle">Purchase / Reports</div>
                </div>
            </div>
        </div>

    <table border="0" cellpadding="0" cellspacing="0" width="100%" align="center" class="bor_table qsx-maintable">
        <tr style="display: none;">
            <td>
                <asp:HiddenField ID="hidCurrDt" runat="server" />
                <asp:HiddenField ID="hidItemId" runat="server" />
                <asp:HiddenField ID="hiditem" runat="server" />
                <asp:HiddenField ID="hidPartNumber" runat="server" />
                <asp:HiddenField ID="hidSupplier" runat="server" />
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
                        <div class="qrg-fgrid" style="--qrg-cols:2; --qrg-fw:290px;">
                            <span class="qs-label">Date From</span>
                            <div class="qrg-date">
                                <input id="txtDateFrom" runat="server" width="90px" maxlength="50" readonly="readonly"
                                    borderwidth="1px" class="txtbox_date" type="text" tabindex="1" />
                                <button id="btndtfrm" type="reset" causesvalidation="false" class="btn" tabindex="2" title="Pick date">&#128197;</button>
                            </div>
                            <span class="qs-label">Date To</span>
                            <div class="qrg-date">
                                <input id="txtDateTo" runat="server" width="90px" maxlength="50" readonly="readonly"
                                    borderwidth="1px" class="txtbox_date" type="text" tabindex="3" />
                                <button id="btnreqdt" type="reset" causesvalidation="false" class="btn" tabindex="4" title="Pick date">&#128197;</button>
                            </div>

                            <span class="qs-label">V.No From</span>
                            <div>
                                <asp:TextBox runat="server" ID="txtVoucherFrom" onkeypress="if (isNaN( String.fromCharCode(event.keyCode) )) return false;"
                                    CssClass="txtbox" TabIndex="5"></asp:TextBox>
                            </div>
                            <span class="qs-label">V.No To</span>
                            <div>
                                <asp:TextBox runat="server" ID="txtVoucherTo" onkeypress="if (isNaN( String.fromCharCode(event.keyCode) )) return false;"
                                    CssClass="txtbox" TabIndex="6"></asp:TextBox>
                            </div>

                            <span class="qs-label">Supplier</span>
                            <div class="qrg-cust">
                                <usrctrl:SearchList ID="usrctrlSupplier" runat="server" MaxLength="50" UsrCtrlWidth="280"
                                    ListHeight="170" DelayTime="250" ItemSelectedJsFn="fnSupplierSelected();" WebServiceName="SearchList"
                                    WebFunctionName="GetSuppData" UsrCtrlListWidth="275" TabIndex="7"></usrctrl:SearchList>
                            </div>
                            <span class="qs-label">Ref.No</span>
                            <div>
                                <asp:TextBox ID="txtSuppRefNo" runat="server" CssClass="txtbox" TabIndex="8"></asp:TextBox>
                            </div>

                            <span class="qs-label">Part Number</span>
                            <div class="qrg-cust">
                                <usrctrl:SearchList ID="usrctrlPartNumber" runat="server" MaxLength="50" UsrCtrlWidth="280"
                                    ListHeight="170" DelayTime="250" ItemSelectedJsFn="fnItemselectedPartNumber();"
                                    WebServiceName="SearchList" WebFunctionName="GetItemData" UsrCtrlListWidth="275"
                                    TabIndex="10" ValidateJsFn="fnPartNumberValidate();"></usrctrl:SearchList>
                            </div>
                            <span class="qs-label">Item</span>
                            <div>
                                <asp:TextBox ID="txtItem" CssClass="txtbox" Width="280" runat="server" Enabled="False"></asp:TextBox>
                            </div>

                            <span class="qs-label">Stock Point</span>
                            <div>
                                <asp:DropDownList ID="cboStockPoint" runat="server" CssClass="txtbox" TabIndex="12">
                                </asp:DropDownList>
                            </div>
                            <span class="qs-label">Tax</span>
                            <div>
                                <asp:DropDownList ID="cboVat" runat="server" CssClass="txtbox" TabIndex="9">
                                    <asp:ListItem Value="-1">Select</asp:ListItem>
                                    <asp:ListItem Value="1">VAT</asp:ListItem>
                                    <asp:ListItem Value="0">TAX</asp:ListItem>
                                </asp:DropDownList>
                            </div>

                            <span class="qs-label">Type</span>
                            <div>
                                <asp:DropDownList ID="cboType" runat="server" CssClass="txtbox" TabIndex="15">
                                    <asp:ListItem Text="Select" Value="0"></asp:ListItem>
                                    <asp:ListItem Text="Cash" Value="1"></asp:ListItem>
                                    <asp:ListItem Text="Credit" Value="2"></asp:ListItem>
                                </asp:DropDownList>
                            </div>
                            <span class="qs-label">V.Type</span>
                            <div>
                                <asp:DropDownList ID="cboVType" runat="server" CssClass="txtbox" onchange="fnsplock();" TabIndex="13">
                                    <asp:ListItem Text="Purchase Bill" Value="1"></asp:ListItem>
                                    <asp:ListItem Text="Purchase Receipt" Value="2"></asp:ListItem>
                                </asp:DropDownList>
                            </div>

                            <span class="qs-label">Order By</span>
                            <div>
                                <asp:DropDownList ID="cboOrderBy" runat="server" CssClass="txtbox" TabIndex="15">
                                    <asp:ListItem Value="1">Voucher No</asp:ListItem>
                                    <asp:ListItem Value="2">Voucher Date</asp:ListItem>
                                    <asp:ListItem Value="3">Supplier</asp:ListItem>
                                </asp:DropDownList>
                            </div>
                            <%-- Pur Type: shown/hidden by the code-behind (inline display style). --%>
                            <span class="qs-label"><asp:Label ID="PurVoucherType" runat="server" Text="Pur Type"></asp:Label></span>
                            <div>
                                <asp:DropDownList ID="cboE1voucher" CssClass="txtbox" runat="server" TabIndex="14">
                                    <asp:ListItem Text="Default" Value="1"></asp:ListItem>
                                    <asp:ListItem Text="E1 Purchase" Value="2"></asp:ListItem>
                                </asp:DropDownList>
                            </div>

                            <span class="qs-label"></span>
                            <div>
                                <asp:CheckBox ID="chkIsDetailed" runat="server" onClick="fnchkDetail();" CssClass="lbl_chk"
                                    Text="Detailed" TabIndex="16" />
                            </div>
                        </div>
                        <div class="qrg-actions">
                            <asp:Button ID="btnSearch" runat="server" CssClass="btn" OnClientClick="return fntxtVnoSelected();"
                                Text="Search" TabIndex="17"></asp:Button>
                            <asp:Button runat="server" CssClass="btn" ID="btnClear" Text="Clear" UseSubmitBehavior="False"
                                TabIndex="18"></asp:Button>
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
                        <CR:CrystalReportViewer ID="PurchaseRegister" runat="server" AutoDataBind="true"
                            HasSearchButton="False" HasToggleGroupTreeButton="False"
                            CssFilename="../css/stylz_rept.css" EnableDrillDown="False" ToolPanelView="None"></CR:CrystalReportViewer>
                    </div>
                </div>
            </td>
        </tr>
        <!--End Report-->
    </table>
    </div>
    </div>
</asp:Content>
