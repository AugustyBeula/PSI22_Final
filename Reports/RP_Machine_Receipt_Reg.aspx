<%@ Page Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false" CodeFile="RP_Machine_Receipt_Reg.aspx.vb" Inherits="Reports_RP_Machine_Receipt_Reg" title="Machine Receipt Register" %>
<%@ Register Assembly="CrystalDecisions.Web, Version=13.0.2000.0, Culture=neutral, PublicKeyToken=692fbea5521e1304"
    Namespace="CrystalDecisions.Web" TagPrefix="CR" %>
<%@ Register TagPrefix="usrctrl" TagName="SearchList" Src="~/Usr_Ctrl/UsrCtrl_SearchListVer2.ascx"  %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
<script language='javascript' src="../js/RP_Date_RequestHandler.js" type="text/javascript"></script>
<script language='javascript' src="../js/calendar.js" type="text/javascript"></script>
<script language='javascript' src="../js/calendar-en.js" type="text/javascript"></script>
<script language='javascript' src="../js/calendar-setup.js" type="text/javascript" ></script>
<script language='javascript' src="../js/calendar1.js" type="text/javascript" ></script>
<script language='javascript' src="../js/RP_DateCompare.js" type="text/javascript" ></script>
<script language='javascript' src="../js/ideavalidation.js" type="text/javascript" ></script>
<script language='javascript' src="../js/RP_MachineReceiptReg.js?v=1.1" type="text/javascript" ></script>

    <!-- Redesign: same look as Reports/RP_SalesOrderReg.aspx (qsx header, Filter card,
         Report card shown only while a report is loaded).
         Original markup: RP_Machine_Receipt_Reg.aspx.bak_predesign. All control IDs unchanged. -->
    <link rel="stylesheet" href="../css/quotation-page.css?v=1" />
    <link rel="stylesheet" href="../css/report-redesign.css?v=7" />
    <style type="text/css">
        /* report-redesign.css hides a filter card that has no PnlDateFilter panel; keep it visible.
           Search lists open over the Report card below. */
        .qtn-app .qsx-filtercard { display: block !important; position: relative; z-index: 20; overflow: visible !important; }
        .qtn-app .qsx-filtercard .qs-card__body { overflow: visible !important; }
        .qtn-app .qrg-cust select[id$="lstitems"] { width: 290px !important; box-sizing: border-box; background: #fff; }
        /* Crystal report: centred in its card, scrolls sideways if wider than the card. */
        .qtn-app .qrg-crystal { display: flex; flex-direction: column; align-items: safe center; overflow-x: auto; }
        /* Report card only while a report is shown (viewer child IDs start with "...CRVMRReg_"). */
        .qtn-app .qrg-rptcard:not(:has([id*="CRVMRReg_"])) { display: none; }
    </style>

    <div style="display: none;">
        <asp:HiddenField ID="hidCurrDt" runat="server" />
        <asp:HiddenField ID="hidCustomer" runat="server" />
        <asp:HiddenField ID="hidMachine" runat="server" />
        <asp:HiddenField ID="hidAssessor" runat="server" />
        <asp:HiddenField ID="hidDtFrom" runat="server" />
        <asp:HiddenField ID="hidDtTo" runat="server" />
    </div>

    <asp:ScriptManager ID="ScriptManager1" EnablePartialRendering="true" runat="server">
        <Services>
            <asp:ServiceReference Path="~/WebService/SearchList.asmx"></asp:ServiceReference>
            <asp:ServiceReference Path="~/WebService/MachineReceiptRegService.asmx"></asp:ServiceReference>
        </Services>
    </asp:ScriptManager>

    <div id="qsxFitRoot">
    <div class="qsx-page qtn-app">
        <div class="qsx-header">
            <div class="qsx-header__left">
                <div class="qsx-header__icon">&#9881;</div>
                <div>
                    <div class="qs-title">Machine Receipt Register</div>
                    <div class="qs-subtitle">Services / Reports</div>
                </div>
            </div>
        </div>

        <div class="qrg-err">
            <asp:Label runat="server" ID="lblErrMsg" CssClass="error_msg"></asp:Label>
        </div>

        <!--Filter-->
        <div class="qs-card qs-gap qsx-filtercard">
            <div class="qs-section-hd"><div class="qs-section-hd__dot"></div>Filter</div>
            <div class="qs-card__body">
                <div class="qrg-fgrid" style="--qrg-cols:2; --qrg-fw:290px;">
                    <span class="qs-label">Customer</span>
                    <div class="qrg-cust">
                        <usrctrl:SearchList ID="usrctrlCustomer" runat="server" WebServiceName="SearchList" WebFunctionName="fnCustomers" ItemSelectedJsFn="fnCustSelected();" DelayTime="250" ListHeight="75" MaxLength="50" UsrCtrlWidth="290"></usrctrl:SearchList>
                    </div>
                    <span class="qs-label">Machine</span>
                    <div class="qrg-cust">
                        <usrctrl:SearchList ID="usrctrlMachine" runat="server" WebServiceName="MachineReceiptRegService" WebFunctionName="fnMachines" ItemSelectedJsFn="fnMachineSelected();" DelayTime="250" ListHeight="75" MaxLength="50" UsrCtrlWidth="290"></usrctrl:SearchList>
                    </div>

                    <span class="qs-label">V.No From</span>
                    <div>
                        <asp:TextBox ID="txtVNoFrom" runat="server" CssClass="txtbox"></asp:TextBox>
                    </div>
                    <span class="qs-label">V.No To</span>
                    <div>
                        <asp:TextBox ID="txtVNoTo" runat="server" CssClass="txtbox"></asp:TextBox>
                    </div>

                    <span class="qs-label">Voucher Date From</span>
                    <div class="qrg-date">
                        <input id="txtDateFrom" runat="server" class="txtbox_date" enabled="false" maxlength="50" type="text" readonly="readOnly" />
                        <button id="btndtfrm" type="reset" causesvalidation="false" class="btn" title="Pick date">&#128197;</button>
                    </div>
                    <span class="qs-label">Voucher Date To</span>
                    <div class="qrg-date">
                        <input id="txtDateTo" runat="server" class="txtbox_date" enabled="false" maxlength="50" type="text" readonly="readOnly" />
                        <button id="btndtto" type="reset" causesvalidation="false" class="btn" title="Pick date">&#128197;</button>
                    </div>

                    <span class="qs-label">Due Date From</span>
                    <div class="qrg-date">
                        <input id="txtDueDate" runat="server" maxlength="50" type="text" class="txtbox_date" readonly="readOnly" />
                        <button id="btnDueDate" class="btn" type="reset" causesvalidation="false" title="Pick date">&#128197;</button>
                    </div>
                    <span class="qs-label">Due Date To</span>
                    <div class="qrg-date">
                        <input id="txtDueDateTo" runat="server" maxlength="50" type="text" class="txtbox_date" readonly="readOnly" />
                        <button id="btnDueDateTo" class="btn" type="reset" causesvalidation="false" title="Pick date">&#128197;</button>
                    </div>

                    <span class="qs-label">Assessor</span>
                    <div class="qrg-cust">
                        <usrctrl:SearchList ID="usrctrlAssessor" runat="server" WebServiceName="MachineReceiptRegService" WebFunctionName="fnAssessor" ItemSelectedJsFn="fnAsseSelected();" DelayTime="250" ListHeight="75" MaxLength="50" UsrCtrlWidth="290"></usrctrl:SearchList>
                    </div>
                    <span class="qs-label">Job Type</span>
                    <div>
                        <asp:DropDownList ID="cboJobType" runat="server" CssClass="txtbox">
                            <asp:ListItem Value="-1">ALL</asp:ListItem>
                            <asp:ListItem Value="0">NEW</asp:ListItem>
                            <asp:ListItem Value="1">REWORK</asp:ListItem>
                        </asp:DropDownList>
                    </div>

                    <span class="qs-label">Order By</span>
                    <div>
                        <asp:DropDownList ID="cboOrderBy" runat="server" CssClass="txtbox">
                            <asp:ListItem Value="0">Voucher No</asp:ListItem>
                            <asp:ListItem Value="1">Voucher Date</asp:ListItem>
                            <asp:ListItem Value="2">Customer</asp:ListItem>
                        </asp:DropDownList>
                    </div>
                    <span class="qs-label"></span>
                    <div>
                        <asp:CheckBox ID="chkReportType" runat="server" CssClass="lbl_chk" Text="Detailed" Checked="True" />
                    </div>
                </div>
                <div class="qrg-actions">
                    <asp:Button runat="server" ID="btnSearch" CssClass="btn" Text="Search"></asp:Button>
                    <asp:Button runat="server" ID="btnClear" CssClass="btn" Text="Clear"></asp:Button>
                </div>
            </div>
        </div>

        <!--Report-->
        <div class="qs-card qs-gap qrg-rptcard">
            <div class="qs-section-hd"><div class="qs-section-hd__dot"></div>Report</div>
            <div class="qs-card__body qrg-crystal">
                <CR:CrystalReportViewer ID="CRVMRReg" runat="server" AutoDataBind="true" HasSearchButton="False" HasToggleGroupTreeButton="False"
                    CssFilename="../css/stylz_rept.css" EnableDrillDown="False" ToolPanelView="None"></CR:CrystalReportViewer>
            </div>
        </div>
    </div>
    </div>
</asp:Content>