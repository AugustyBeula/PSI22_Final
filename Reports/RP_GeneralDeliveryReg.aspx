<%@ Page Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false" CodeFile="RP_GeneralDeliveryReg.aspx.vb" Inherits="Reports_RP_GeneralDeliveryReg" title="General Delivery" %>

<%@ Register Assembly="CrystalDecisions.Web, Version=13.0.2000.0, Culture=neutral, PublicKeyToken=692fbea5521e1304"
    Namespace="CrystalDecisions.Web" TagPrefix="CR" %>
<%@ Register TagPrefix="usrctrl" TagName="SearchList" Src="~/Usr_Ctrl/UsrCtrl_SearchListVer2.ascx" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <script language='javascript' src="../js/RP_Date_RequestHandler.js" type="text/javascript"></script>
    <script language='javascript' src="../js/calendar.js" type="text/javascript"></script>
    <script language='javascript' src="../js/calendar-en.js" type="text/javascript"></script>
    <script language='javascript' src="../js/calendar-setup.js" type="text/javascript"></script>
    <script language='javascript' src="../js/calendar1.js" type="text/javascript"></script>
    <script language='javascript' src="../js/RP_AdhocStock.js?ver=1.1" type="text/javascript"></script>
    <script language='javascript' src="../js/ideavalidation.js" type="text/javascript"></script>
    <asp:HiddenField ID="hidCurrDt" runat="server" />

    <!-- Redesign: same look as Reports/RP_SalesOrderReg.aspx (qsx header, Filter card,
         Report card shown only while a report is loaded).
         Original markup: RP_GeneralDeliveryReg.aspx.bak_predesign. All control IDs unchanged. -->
    <link rel="stylesheet" href="../css/quotation-page.css?v=1" />
    <link rel="stylesheet" href="../css/report-redesign.css?v=7" />
    <style type="text/css">
        /* report-redesign.css hides a filter card that has no PnlDateFilter panel; keep it visible.
           Name / Item / Incharge suggestion lists open over the Report card below. */
        .qtn-app .qsx-filtercard { display: block !important; position: relative; z-index: 20; overflow: visible !important; }
        .qtn-app .qsx-filtercard .qs-card__body { overflow: visible !important; }
        /* Name: the page script shows either the plain text box (Others) or the search list. */
        .qtn-app .gir-name input.txtbox { width: 100% !important; height: 26px; box-sizing: border-box; }
        /* Crystal report: centred in its card, scrolls sideways if wider than the card. */
        .qtn-app .qrg-crystal { display: flex; flex-direction: column; align-items: safe center; overflow-x: auto; }
        /* Report card only while a report is shown: once loaded, the viewer renders child
           elements whose IDs start with "...crvGenOutReg_" (toolbar, pages). Before Search and
           after Clear it renders none, so the card stays hidden. */
        .qtn-app .qrg-rptcard:not(:has([id*="crvGenOutReg_"])) { display: none; }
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
                <div class="qsx-header__icon">&#128666;</div>
                <div>
                    <div class="qs-title">General Delivery Reports</div>
                    <div class="qs-subtitle">Stock / Reports</div>
                </div>
            </div>
        </div>

    <table border="0" cellpadding="0" cellspacing="0" width="100%" align="center" class="bor_table qsx-maintable">
        <tr style="display: none;">
            <td>
                <asp:HiddenField ID="hidName" runat="server"></asp:HiddenField>
                <asp:HiddenField ID="hidIncharge" runat="server"></asp:HiddenField>
                <asp:HiddenField ID="hidItem" runat="server"></asp:HiddenField>
                <asp:HiddenField ID="hidDtFrom" runat="server"></asp:HiddenField>
                <asp:HiddenField ID="hidDtTo" runat="server"></asp:HiddenField>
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
                            <span class="qs-label">DC Date From</span>
                            <div class="qrg-date">
                                <input id="txtDateFrom" runat="server" class="txtbox_date" enabled="false" width="81px"
                                    maxlength="50" borderwidth="1px" type="text" readonly="readOnly" />
                                <button id="btndtfrm" type="reset" causesvalidation="false" class="btn" title="Pick date">&#128197;</button>
                            </div>
                            <span class="qs-label">DC Date To</span>
                            <div class="qrg-date">
                                <input id="txtDateTo" runat="server" borderwidth="1px" maxlength="50" width="81px"
                                    enabled="false" class="txtbox_date" type="text" readonly="readOnly" />
                                <button id="btnreqdt" type="reset" causesvalidation="false" class="btn" title="Pick date">&#128197;</button>
                            </div>

                            <span class="qs-label">DC No From</span>
                            <div>
                                <asp:TextBox runat="server" ID="txtDCNoFrom" CssClass="txtbox"></asp:TextBox>
                            </div>
                            <span class="qs-label">DC No To</span>
                            <div>
                                <asp:TextBox runat="server" ID="txtDcNoTo" CssClass="txtbox"></asp:TextBox>
                            </div>

                            <span class="qs-label">Delivery To</span>
                            <div>
                                <asp:DropDownList ID="cboDeliveryTo" runat="server" CssClass="txtbox" onChange="fndeliveryto();">
                                    <asp:ListItem Value="1">Supplier</asp:ListItem>
                                    <asp:ListItem Value="2">Customer</asp:ListItem>
                                    <asp:ListItem Value="3">Executive</asp:ListItem>
                                    <asp:ListItem Value="4">Others</asp:ListItem>
                                </asp:DropDownList>
                            </div>
                            <span class="qs-label">Name</span>
                            <div class="qrg-cust gir-name">
                                <asp:TextBox ID="txtName" runat="server" CssClass="txtbox"></asp:TextBox>
                                <usrctrl:SearchList ID="usrctrlName" runat="server" WebServiceName="SearchList" WebFunctionName="GetSupCusExeData"
                                    ValidateJsFn="fndeliverytoVal();" ItemSelectedJsFn="fnSupplierselected();" DelayTime="250" ListHeight="75"
                                    MaxLength="50" UsrCtrlWidth="280"></usrctrl:SearchList>
                            </div>

                            <span class="qs-label">Item</span>
                            <div class="qrg-cust">
                                <usrctrl:SearchList ID="usrctrlItem" runat="server" ValidateJsFn="fnOutItemValidate();" WebServiceName="SearchList"
                                    WebFunctionName="UsrctrlItemGeneralTrans" ItemSelectedJsFn="fnItemSelected();" DelayTime="250" ListHeight="150"
                                    MaxLength="50" UsrCtrlWidth="280"></usrctrl:SearchList>
                            </div>
                            <span class="qs-label">Incharge</span>
                            <div class="qrg-cust">
                                <usrctrl:SearchList ID="usrctrlIncharge" runat="server" WebServiceName="SearchList" WebFunctionName="fnExecutives_GenDlyReg"
                                    ItemSelectedJsFn="fnInchargeSelected();" DelayTime="250" ListHeight="150" MaxLength="50" UsrCtrlWidth="280"></usrctrl:SearchList>
                            </div>

                            <span class="qs-label">Type</span>
                            <div>
                                <asp:DropDownList ID="cbotype" runat="server" CssClass="txtbox">
                                    <asp:ListItem Value="0">Select</asp:ListItem>
                                    <asp:ListItem Value="1">Return Delivery</asp:ListItem>
                                    <asp:ListItem Value="2">Receivable</asp:ListItem>
                                    <asp:ListItem Value="3">Non Receivable</asp:ListItem>
                                </asp:DropDownList>
                            </div>
                            <span class="qs-label"></span>
                            <div>
                                <asp:CheckBox ID="chkReportType" runat="server" onClick="fnchkDetail(1);" CssClass="lbl_chk" Text="Detailed" />
                            </div>
                        </div>
                        <div class="qrg-actions">
                            <asp:Button ID="btnSearch" CssClass="btn" runat="server" Text="Search"></asp:Button>
                            <asp:Button runat="server" CssClass="btn" ID="btnClear" Text="Clear"></asp:Button>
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
                        <CR:CrystalReportViewer ID="crvGenOutReg" runat="server" AutoDataBind="true"
                            CssFilename="../css/stylz_rept.css" HasSearchButton="False"
                            HasToggleGroupTreeButton="False" ToolPanelView="None" />
                    </div>
                </div>
            </td>
        </tr>
        <!--End Report-->
    </table>
    </div>
    </div>
</asp:Content>
