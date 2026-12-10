<%@ Page Language="VB" MasterPageFile="~/General/MasterPage.master" AutoEventWireup="false" CodeFile="RP_Executive.aspx.vb" Inherits="Reports_RP_Executive" title="Executive Report" %>

<%@ Register Assembly="CrystalDecisions.Web, Version=13.0.2000.0, Culture=neutral, PublicKeyToken=692fbea5521e1304"
    Namespace="CrystalDecisions.Web" TagPrefix="CR" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <!-- Redesign: same look as Reports/RP_Customer.aspx (qsx header, Filter card, Report card).
         Original markup: RP_Executive.aspx.bak_predesign. All control IDs unchanged. -->
    <link rel="stylesheet" href="../css/quotation-page.css?v=1" />
    <link rel="stylesheet" href="../css/report-redesign.css?v=7" />
    <style type="text/css">
        /* report-redesign.css hides a filter card that has no PnlDateFilter panel (that's
           how the Filter checkbox works on other pages). This page has neither, so keep
           the card visible. */
        .qtn-app .qsx-filtercard { display: block !important; }
        /* Crystal report: centred in its card ("safe" keeps a too-wide report from being
           cut off on the left), scrolls sideways if wider than the card. */
        .qtn-app .qrg-crystal { display: flex; flex-direction: column; align-items: safe center; overflow-x: auto; }
    </style>

    <div id="qsxFitRoot">
    <div class="qsx-page qtn-app">
        <div class="qsx-header">
            <div class="qsx-header__left">
                <div class="qsx-header__icon">&#128188;</div>
                <div>
                    <div class="qs-title">Executive Report</div>
                    <div class="qs-subtitle">Masters / Reports</div>
                </div>
            </div>
        </div>

    <table border="0" cellpadding="0" cellspacing="0" width="100%" align="center" class="bor_table qsx-maintable">
        <!--Filter-->
        <tr>
            <td>
                <div class="qrg-err">
                    <asp:Label ID="lblerrmsg" runat="server"></asp:Label>
                </div>
                <div class="qs-card qs-gap qsx-filtercard">
                    <div class="qs-section-hd"><div class="qs-section-hd__dot"></div>Filter</div>
                    <div class="qs-card__body">
                        <div class="qrg-fgrid" style="--qrg-cols:3;">
                            <span class="qs-label">Executive Name</span>
                            <div>
                                <asp:TextBox runat="server" ID="txtExecutiveName" CssClass="txtbox" TabIndex="1"></asp:TextBox>
                            </div>
                            <span class="qs-label">Status</span>
                            <div>
                                <asp:DropDownList runat="server" ID="cboStatus" CssClass="txtbox" TabIndex="2">
                                    <asp:ListItem Value="-1">All</asp:ListItem>
                                    <asp:ListItem Value="1">Active</asp:ListItem>
                                    <asp:ListItem Value="0">InActive</asp:ListItem>
                                </asp:DropDownList>
                            </div>
                            <span class="qs-label">Department</span>
                            <div>
                                <asp:DropDownList runat="server" ID="cboDepartment" CssClass="txtbox" TabIndex="3"></asp:DropDownList>
                            </div>
                            <span class="qs-label">Branch</span>
                            <div>
                                <asp:DropDownList runat="server" ID="cboBranch" CssClass="txtbox" TabIndex="4"></asp:DropDownList>
                            </div>
                            <span class="qs-label">Type</span>
                            <div>
                                <asp:DropDownList runat="server" ID="cboType" CssClass="txtbox" TabIndex="5">
                                    <asp:ListItem Value ="-1">All</asp:ListItem>
                                    <asp:ListItem Value ="1">Working</asp:ListItem>
                                    <asp:ListItem Value ="0">Discountinued</asp:ListItem>
                                </asp:DropDownList>
                            </div>
                        </div>
                        <div class="qrg-actions">
                            <asp:Button runat="server" ID="btnSearch" CssClass="btn" Text="Search" TabIndex="6"></asp:Button>
                            <asp:Button runat="server" ID="btnClear" CssClass="btn" Text="Clear" TabIndex="7"></asp:Button>
                        </div>
                    </div>
                </div>
            </td>
        </tr>
        <!--Report-->
        <tr>
            <td>
                <div class="qs-card qs-gap">
                    <div class="qs-section-hd"><div class="qs-section-hd__dot"></div>Report</div>
                    <div class="qs-card__body qrg-crystal">
                        <CR:CrystalReportViewer ID="ExecutiveReportViewer" runat="server" AutoDataBind="true" HasToggleGroupTreeButton="false" ToolPanelView="None"/>
                    </div>
                </div>
            </td>
        </tr>
        <!--End Report-->
    </table>
    </div>
    </div>
</asp:Content>
