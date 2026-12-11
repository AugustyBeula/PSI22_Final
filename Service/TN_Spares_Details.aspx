<%@ Page Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false" CodeFile="TN_Spares_Details.aspx.vb" Inherits="Service_TN_Spares_Details" title="Spare Details" %>
<%@ Register TagPrefix="usrctrl" TagName="TAB"	Src="~/Usr_Ctrl/job_tab.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="AMDVC"	Src="~/Usr_Ctrl/usrctrl_GENAMDVC.ascx" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <!-- Redesign: same look as Service/TN_Job_Card.aspx (blue header, Job tabs as pills,
         Issues / Returns / Summary cards). Original markup: TN_Spares_Details.aspx.bak_predesign.
         All control IDs unchanged. -->
    <link rel="stylesheet" href="../css/quotation-page.css?v=1" />
    <style type="text/css">
        /* Job Detail / Spares Detail / Job Completion tabs (Usr_Ctrl/job_tab.ascx): the
           tab images stay as invisible click targets over a pill drawn by CSS. */
        .qtn-app .qsx-jobtabs { margin: 0 0 12px; }
        .qtn-app .qsx-jobtabs table { width: auto !important; border-collapse: separate; border-spacing: 0; }
        .qtn-app .qsx-jobtabs td { position: relative; padding: 0 8px 0 0 !important; vertical-align: middle; }
        .qtn-app .qsx-jobtabs td::before {
            display: flex; align-items: center; justify-content: center;
            height: 32px; min-width: 130px; padding: 0 18px; box-sizing: border-box;
            border-radius: 16px; border: 1.5px solid #bfd3f6; background: #fff; color: #2563eb;
            font-weight: 600; font-size: 13px; white-space: nowrap;
        }
        .qtn-app .qsx-jobtabs td:nth-child(1)::before { content: "Job Detail"; }
        .qtn-app .qsx-jobtabs td:nth-child(2)::before { content: "Spares Detail"; }
        .qtn-app .qsx-jobtabs td:nth-child(3)::before { content: "Job Completion"; }
        .qtn-app .qsx-jobtabs td:hover::before { background: #eff6ff; }
        .qtn-app .qsx-jobtabs td img {
            position: absolute; left: 0; top: 0; width: calc(100% - 8px) !important; height: 100% !important;
            opacity: 0; cursor: pointer;
        }
        /* Narrower form: the whole page (header, tabs, cards) is capped at 1100px and
           centred, the same on all three Job pages so the tabs don't jump. */
        #qsxFitRoot > .qsx-page.qtn-app { max-width: 1100px !important; margin-left: auto !important; margin-right: auto !important; }

        /* This page's tab. */
        .qtn-app .qsx-jobtabs td:nth-child(2)::before,
        .qtn-app .qsx-jobtabs td:nth-child(2):hover::before { background: #2563eb; border-color: #2563eb; color: #fff; }

        .qtn-app table.qsx-maintable { width: 100% !important; background: transparent !important; border: none !important; box-shadow: none !important; }

        /* Refresh: white pill in the blue header. */
        .qtn-app .qsx-header__right input[id$="btnRefresh"] {
            height: 28px; padding: 0 18px; border: 0 !important; border-radius: 14px;
            background: #fff !important; background-image: none !important; color: #2563eb !important;
            font-weight: 600; font-size: 13px; cursor: pointer; box-shadow: 0 1px 3px rgba(0,0,0,.2); width: auto !important;
        }
        .qtn-app .qsx-header__right input[id$="btnRefresh"]:hover { background: #eff6ff !important; }

        /* "Add New Issue" / "Add New Return": top-right of their card. */
        .qtn-app .qsx-sp-tools { display: flex; justify-content: flex-end; margin-bottom: 8px; }
        .qtn-app .qsx-sp-tools input.btn {
            height: 28px; padding: 0 16px; border: none !important; border-radius: 6px;
            background: #2563eb !important; background-image: none !important; color: #fff !important;
            font-weight: 600; font-size: 13px; cursor: pointer; width: auto !important;
        }
        .qtn-app .qsx-sp-tools input.btn:hover { background: #1d4ed8 !important; }

        /* Issues / Returns / Summary grids: full card width, blue header, soft rows. */
        .qtn-app .qsx-spgrid table { width: 100% !important; border-collapse: separate !important; border-spacing: 0;
            border: 1px solid #d6e2ee !important; border-radius: 8px; overflow: hidden; font-size: 13px; }
        .qtn-app .qsx-spgrid th, .qtn-app .qsx-spgrid tr.grd_head td,
        .qtn-app .qsx-spgrid .grd_head th, .qtn-app .qsx-spgrid .grd_head td {
            background: #2f5f8a !important; background-image: none !important; color: #fff !important; /* dark steel blue */
            font-weight: 600; padding: 8px 10px !important; border: none !important; white-space: nowrap;
        }
        .qtn-app .qsx-spgrid td { padding: 7px 10px !important; border: none !important; border-top: 1px solid #e6eef6 !important;
            background: #fff !important; color: #1d3b5a !important; }
        .qtn-app .qsx-spgrid tr.grd_altcolrs td { background: #f5f9ff !important; }
        .qtn-app .qsx-spgrid a { color: #2563eb !important; font-weight: 600; }
        .qtn-app .qsx-spgrid table:empty { display: none; }
    </style>
<div>
<asp:ScriptManager ID="ScriptManager1" EnablePartialRendering="true" runat=server>
<scripts>
<asp:ScriptReference Path="~/js/SparesDetails.js"></asp:ScriptReference>
<asp:ScriptReference Path="../js/ideavalidation.js"></asp:ScriptReference>
</scripts>
</asp:ScriptManager>
<asp:UpdatePanel ID="UpdatePanelSecond" runat=server UpdateMode="Conditional" ChildrenAsTriggers="false" >
<ContentTemplate>
    <div id="qsxFitRoot"><div class="qsx-page qtn-app">
        <div class="qsx-header">
            <div class="qsx-header__left">
                <div class="qsx-header__icon">&#128295;</div>
                <div>
                    <div class="qs-title">Spares Details</div>
                    <div class="qs-subtitle">Services / Transaction Entry</div>
                </div>
            </div>
            <div class="qsx-header__right">
                <asp:Button id="btnRefresh" runat="server" text="Refresh" cssclass="btn"></asp:Button>
            </div>
        </div>
        <div class="qsx-jobtabs">
            <usrctrl:TAB id="TAB" runat="server"></usrctrl:TAB>
        </div>

    <table border="0" cellpadding="0" cellspacing="0" width="100%" class="bor_table qsx-maintable" align="center">
        <tr style="display:none;">
            <td class="head">Spares Details</td>
        </tr>
        <tr>
            <td>
                <asp:HiddenField id="hidpb" runat="server"></asp:HiddenField>
                <asp:HiddenField id="hidrefresh" runat="server" OnValueChanged="hidrefresh_ValueChanged"></asp:HiddenField>
            </td>
        </tr>
        <!--ISSUES-->
        <tr>
            <td>
                <div class="qs-card qs-gap">
                    <div class="qs-section-hd"><div class="qs-section-hd__dot"></div>Issues</div>
                    <div class="qs-card__body">
                        <div class="qsx-sp-tools">
                            <asp:Button id="btnAddIssue" runat="server" text="Add New Issue" cssclass="btn"></asp:Button>
                        </div>
                        <div class="qsx-spgrid">
<asp:updatePanel id="pnlIssues" runat="server" UpdateMode="Conditional"><ContentTemplate>
<asp:GridView id="gvIssues" runat="server" width="600px" AutoGenerateColumns="False" ><Columns>
<asp:HyperLinkField HeaderText="Issue No" DataTextField="No" DataNavigateUrlFormatString="../Service/TN_Spares_Issues.aspx?id={0}" DataNavigateUrlFields="SparesIssueID">
<ItemStyle HorizontalAlign="Center" VerticalAlign="Middle"></ItemStyle>
</asp:HyperLinkField>
<asp:BoundField DataField="Date" HeaderText="Date Time">
<ItemStyle HorizontalAlign="Center" VerticalAlign="Middle"></ItemStyle>
</asp:BoundField>
<asp:BoundField DataField="StockPoint" HeaderText="Stock Point">
<ItemStyle HorizontalAlign="Center" VerticalAlign="Middle"></ItemStyle>
</asp:BoundField>
<asp:BoundField DataField="IssuedBy" HeaderText="Issued By">
<ItemStyle HorizontalAlign="Center" VerticalAlign="Middle"></ItemStyle>
</asp:BoundField>
<asp:BoundField DataField="ReceivedBy" HeaderText="Received By">
<ItemStyle HorizontalAlign="Center" VerticalAlign="Middle"></ItemStyle>
</asp:BoundField>
<asp:BoundField DataField="SparesIssueID" Visible="False" HeaderText="SparesIssueID">
<ItemStyle HorizontalAlign="Center" VerticalAlign="Middle"></ItemStyle>
</asp:BoundField>
</Columns>

<RowStyle CssClass="grd_content"></RowStyle>

<HeaderStyle CssClass="grd_head"></HeaderStyle>

<AlternatingRowStyle CssClass="grd_altcolrs"></AlternatingRowStyle>
</asp:GridView>
</ContentTemplate>
</asp:updatePanel>
                        </div>
                    </div>
                </div>
            </td>
        </tr>
        <!--RETURNS-->
        <tr>
            <td>
                <div class="qs-card qs-gap">
                    <div class="qs-section-hd"><div class="qs-section-hd__dot"></div>Returns</div>
                    <div class="qs-card__body">
                        <div class="qsx-sp-tools">
                            <asp:Button id="btnReturn" runat="server" text="Add New Return" cssclass="btn"></asp:Button>
                        </div>
                        <div class="qsx-spgrid">
<asp:updatePanel id="pnlReturns" runat="server" UpdateMode="Conditional"><ContentTemplate>
<asp:GridView id="gvReturns" runat="server" width="600" AutoGenerateColumns="False"><Columns>
<asp:HyperLinkField HeaderText="Return No" DataTextField="No" DataNavigateUrlFormatString="../service/TN_Spares_Return.aspx?id={0}" DataNavigateUrlFields="SparesReturnID">
<ItemStyle HorizontalAlign="Center" VerticalAlign="Middle"></ItemStyle>
</asp:HyperLinkField>
<asp:BoundField DataField="Date" HeaderText="Date Time">
<ItemStyle HorizontalAlign="Center" VerticalAlign="Middle"></ItemStyle>
</asp:BoundField>
<asp:BoundField DataField="StockPoint" HeaderText="Stock Point">
<ItemStyle HorizontalAlign="Center" VerticalAlign="Middle"></ItemStyle>
</asp:BoundField>
<asp:BoundField DataField="ReturnedBy" HeaderText="Returned By">
<ItemStyle HorizontalAlign="Center" VerticalAlign="Middle"></ItemStyle>
</asp:BoundField>
<asp:BoundField DataField="ReceivedBy" HeaderText="Received By">
<ItemStyle HorizontalAlign="Center" VerticalAlign="Middle"></ItemStyle>
</asp:BoundField>
<asp:BoundField DataField="SparesReturnID" Visible="False" HeaderText="SparesReturnID">
<ItemStyle HorizontalAlign="Center" VerticalAlign="Middle"></ItemStyle>
</asp:BoundField>
</Columns>

<RowStyle CssClass="grd_content"></RowStyle>

<HeaderStyle CssClass="grd_head"></HeaderStyle>

<AlternatingRowStyle CssClass="grd_altcolrs"></AlternatingRowStyle>
</asp:GridView>
</ContentTemplate>
</asp:updatePanel>
                        </div>
                    </div>
                </div>
            </td>
        </tr>
        <!--SUMMARY-->
        <tr>
            <td>
                <div class="qs-card qs-gap">
                    <div class="qs-section-hd"><div class="qs-section-hd__dot"></div>Summary</div>
                    <div class="qs-card__body">
                        <div class="qsx-spgrid">
<asp:updatePanel id="pnlSummary" runat="server" UpdateMode="Conditional"><ContentTemplate>
<asp:GridView id="gvsummary" runat="server" width="600" AutoGenerateColumns="False"><Columns>
<asp:BoundField DataField="PartNumber" HeaderText="Part Number">
<ItemStyle HorizontalAlign="Center" VerticalAlign="Middle"></ItemStyle>
</asp:BoundField>
<asp:BoundField DataField="Item" HeaderText="Item">
<ItemStyle HorizontalAlign="Center" VerticalAlign="Middle"></ItemStyle>
</asp:BoundField>
<asp:BoundField DataField="Issued" HeaderText="T. Issue Qty">
<ItemStyle HorizontalAlign="Right" VerticalAlign="Middle"></ItemStyle>
</asp:BoundField>
<asp:BoundField DataField="Returned" HeaderText="T. Return Qty">
<ItemStyle HorizontalAlign="Right" VerticalAlign="Middle"></ItemStyle>
</asp:BoundField>
<asp:BoundField DataField="Utilized" HeaderText="Utilized Qty">
<ItemStyle HorizontalAlign="Right" VerticalAlign="Middle"></ItemStyle>
</asp:BoundField>
</Columns>

<RowStyle CssClass="grd_content"></RowStyle>

<HeaderStyle CssClass="grd_head"></HeaderStyle>

<AlternatingRowStyle CssClass="grd_altcolrs"></AlternatingRowStyle>
</asp:GridView>
</ContentTemplate>
</asp:updatePanel>
                        </div>
                    </div>
                </div>
            </td>
        </tr>
    </table>
    </div></div><%-- /qsx-page /qsxFitRoot --%>
</ContentTemplate>
</asp:UpdatePanel>
</div>
</asp:Content>
