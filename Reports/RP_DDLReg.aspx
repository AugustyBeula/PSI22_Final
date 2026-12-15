<%@ Page Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false" CodeFile="RP_DDLReg.aspx.vb" Inherits="Reports_RP_DDLReg" title="DDL Master Report" %>
<%@ Register Assembly="CrystalDecisions.Web, Version=13.0.2000.0, Culture=neutral, PublicKeyToken=692fbea5521e1304" Namespace="CrystalDecisions.Web" TagPrefix="CR" %>
<%@ Register Src="../Usr_Ctrl/ItemPropertyDDLS.ascx" TagName="ItemPropertyDDLS" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
<script language='javascript' type='text/javascript' src="../js/RP_DDL.js"></script>
<script language='javascript' src="../js/calendar.js" type="text/javascript"></script>
<script language='javascript' src="../js/calendar-en.js" type="text/javascript"></script>
<script language='javascript' src="../js/calendar-setup.js" type="text/javascript" ></script>
<script language='javascript' src="../js/RP_Date_RequestHandler.js"  type="text/javascript"></script>
<script language='javascript' src="../js/RP_DDL.js"  type="text/javascript"></script>

    <!-- Redesign: same look as Reports/RP_Machinemodal.aspx (qsx header, Filter card, Report card).
         Original markup: RP_DDLReg.aspx.bak_predesign. All control IDs unchanged. -->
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

<asp:ScriptManager id="ScriptManager1" runat="server">
</asp:ScriptManager>

    <div id="qsxFitRoot">
    <div class="qsx-page qtn-app">
        <div class="qsx-header">
            <div class="qsx-header__left">
                <div class="qsx-header__icon">&#128203;</div>
                <div>
                    <div class="qs-title">DDL Master Report</div>
                    <div class="qs-subtitle">Masters / Reports</div>
                </div>
            </div>
        </div>

    <table border="0" cellpadding="0" cellspacing="0" width="100%" align="center" class="bor_table qsx-maintable">
        <tr>
            <td>
                <asp:HiddenField ID ="hid_pg" runat ="server" />
                <asp:HiddenField ID ="hid_PName" runat ="server" />
                <asp:HiddenField ID ="hid_valueruturn" runat ="server" />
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
                        <asp:updatepanel id="pnlPropertyGroup" runat="server" >
                            <ContentTemplate>
                                <div class="qrg-fgrid" style="--qrg-cols:2;">
                                    <span class="qs-label">Property Group</span>
                                    <div>
                                        <asp:DropDownList runat="server" ID="cboPGroup" onchange="fnGroupSelect();" CssClass="txtbox" TabIndex="1" Width="180"></asp:DropDownList>
                                    </div>
                                    <span class="qs-label">Property Name</span>
                                    <div>
                                        <asp:UpdatePanel id="pnlPropertyName" runat="server" UpdateMode="Conditional" ChildrenAsTriggers="False">
                                            <ContentTemplate>
                                                <asp:DropDownList id="cboPName" tabIndex="2" runat="server" Width="180" CssClass="txtbox" >
                                                    <%--<asp:ListItem Value="-1">Select</asp:ListItem>
                                                    --%></asp:DropDownList>
                                            </ContentTemplate>
                                            <triggers>
                                                <asp:AsyncPostBackTrigger ControlID="cboPGroup" EventName="SelectedIndexChanged"></asp:AsyncPostBackTrigger>
                                            </triggers>
                                        </asp:UpdatePanel>
                                    </div>
                                </div>
                            </ContentTemplate>
                        </asp:updatepanel>
                        <div class="qrg-actions">
                            <asp:Button runat="server" ID="btnSearch" CssClass="btn" Text="Search" TabIndex="3"></asp:Button>
                            <asp:Button runat="server" ID="btnClear" CssClass="btn" Text="Clear" TabIndex="4"></asp:Button>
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
                        <CR:CrystalReportViewer ID="CRVDDL" runat="server" HasSearchButton ="False" HasToggleGroupTreeButton ="False"  AutoDataBind="true"  ToolPanelView="None"/>
                    </div>
                </div>
            </td>
        </tr>
        <!--End Report-->
    </table>
    </div>
    </div>
</asp:Content>
