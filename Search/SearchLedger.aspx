<%@ Page Language="VB" MasterPageFile="~/General/MasterPage.master" AutoEventWireup="false" CodeFile="SearchLedger.aspx.vb" Inherits="Search_SearchLedger" Title="Search Ledger" %>

<%@ Register TagPrefix="usrctrl" TagName="SearchList" Src="~/Usr_Ctrl/UsrCtrl_SearchListVer2.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="Color" Src="~/Usr_Ctrl/FocusColoring.ascx" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <br />
    <script language='javascript' src="../js/Ledger.js"></script>
    <script language='javascript' src="../js/UsrCtrl.js"></script>

    <!-- Redesign: qsx header + card in the current theme.
         Original markup: SearchLedger.aspx.bak_predesign. All control IDs unchanged. -->
    <link rel="stylesheet" href="../css/quotation-page.css?v=1" />
    <style type="text/css">
        .qtn-app .qsx-lsearch-card { max-width: 720px; margin-left: auto; margin-right: auto; }
        .qtn-app .qsx-lsearch-card .qs-card__body { padding: 16px 22px 20px; }

        /* Header buttons: Collapse All / Expand All / Back */
        .qtn-app .qsx-header__actions .qsx-hdr-btns { display: flex; align-items: center; gap: 8px; }
        .qtn-app .qsx-header__actions .qsx-hdr-btns input.btn { width: auto !important; padding: 0 14px; }

        /* Search row: label | search box | Select */
        .qtn-app .qsx-lsearch-row { display: flex; align-items: center; justify-content: center; gap: 12px; }
        .qtn-app .qsx-lsearch-row .qs-label { white-space: nowrap; }
        .qtn-app .qsx-lsearch-row .qsx-sl { width: auto; flex: 0 0 auto; }
        .qtn-app .qsx-lsearch-row input.btn { width: auto !important; height: 28px; padding: 0 18px; }
        .qtn-app .qsx-lsearch-card span[id$="lblerrmsg"]:empty { display: none; }
        .qtn-app .qsx-lsearch-card span[id$="lblerrmsg"] {
            display: block; margin-top: 8px; text-align: center; font-family: var(--qs-font); font-weight: 600; color: #b42318;
        }

        /* Ledger tree in a soft rounded panel */
        .qtn-app .qsx-tree {
            width: 460px; max-width: 100%; margin: 16px auto 0; padding: 12px 18px; box-sizing: border-box;
            background: #f8fbff; border: 1px solid #d6e2ee; border-radius: 10px; min-height: 140px; max-height: 520px; overflow: auto;
        }
        .qtn-app .qsx-tree a, .qtn-app .qsx-tree .tree_level, .qtn-app .qsx-tree td {
            font-family: var(--qs-font); font-size: 13px; color: #24598c; text-decoration: none;
        }
        /* Tree starts at the left edge of the panel */
        .qtn-app .qsx-tree { text-align: left; }
        /* stylz.css gives .tree_level padding-left: 40% - cancel it so the tree starts at the left */
        .qtn-app .qsx-tree .tree_level { padding-left: 80px !important; }
        .qtn-app .qsx-tree > div, .qtn-app .qsx-tree table { margin-left: 0 !important; margin-right: auto !important; text-align: left; }
        /* Keep TreeView rows at the line images' own height so the dotted lines join up */
        .qtn-app .qsx-tree table { border-collapse: collapse !important; border-spacing: 0 !important; }
        .qtn-app .qsx-tree td { padding: 0 !important; margin: 0; border: 0 !important; height: 20px; line-height: 20px; vertical-align: middle; }
        .qtn-app .qsx-tree td img { display: block; margin: 0; border: 0; }
        .qtn-app .qsx-tree td > div { margin: 0; padding: 0; }
        .qtn-app .qsx-tree a { font-weight: 600; padding: 0; border-radius: 4px; line-height: 20px; }
        /* Only the node text gets padding; the +/- icon links stay flush so every row lines up */
        .qtn-app .qsx-tree td:last-child > a { padding: 0 4px; }
        .qtn-app .qsx-tree a:has(img) { padding: 0 !important; background: none !important; }
        .qtn-app .qsx-tree a:hover { background: #dbeafe; color: #1d4e7e; }
    </style>

    <asp:ScriptManager ID="ScriptManager1" EnablePartialRendering="true" runat="server">
        <Services>
            <asp:ServiceReference Path="~/WebService/SearchList.asmx"></asp:ServiceReference>
        </Services>
    </asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanelTree" runat="server" UpdateMode="conditional">
        <ContentTemplate>
            <asp:HiddenField ID="hid_LedgerID" runat="server"></asp:HiddenField>
            <asp:HiddenField ID="hid_LedgerChange" runat="server"></asp:HiddenField>
            <asp:TextBox ID="txtSearch" runat="server" Text="Tax Collections" CssClass="hiddencol"></asp:TextBox>
            <asp:TextBox ID="txtLedgerID" runat="server" Text="18" CssClass="hiddencol"></asp:TextBox>
            <asp:TextBox ID="txtGroupLevel" runat="server" Text="1" CssClass="hiddencol"></asp:TextBox>
            <asp:TextBox ID="txtLAIE" runat="server" Text="76" CssClass="hiddencol"></asp:TextBox>
            <div id="qsxFitRoot">
            <div class="qsx-page qtn-app">
                <div class="qsx-header">
                    <div class="qsx-header__left">
                        <div class="qsx-header__icon">&#128269;</div>
                        <div>
                            <div class="qs-title">Ledger Search</div>
                            <div class="qs-subtitle">Masters</div>
                        </div>
                    </div>
                    <div class="qsx-header__right">
                        <div class="qsx-header__actions">
                            <div class="qsx-hdr-btns">
                                <asp:Button ID="btnCollapx" runat="server" Text="Collapse All" CssClass="btn" Width="80" TabIndex="4"></asp:Button>
                                <asp:Button ID="btnExpand" runat="server" Text="Expand All" CssClass="btn" Width="80" TabIndex="5"></asp:Button>
                                <asp:Button ID="btnBack" runat="server" Text="Back" CssClass="btn" Width="80" TabIndex="6"></asp:Button>
                            </div>
                        </div>
                    </div>
                </div>

                <div class="qs-card qs-gap qsx-lsearch-card">
                    <div class="qs-section-hd"><div class="qs-section-hd__dot"></div>Ledgers</div>
                    <div class="qs-card__body">
                        <div class="qsx-lsearch-row">
                            <span class="qs-label">Ledger Search</span>
                            <div class="qsx-sl">
                                <usrctrl:SearchList ID="usrctrlLedger" runat="server" WebServiceName="SearchList" WebFunctionName="GetLedgerOpen" ItemSelectedJsFn="fnLedgerselected();" DelayTime="250" ListHeight="75" MaxLength="50" UsrCtrlWidth="255" TabIndex="1"></usrctrl:SearchList>
                            </div>
                            <asp:Button ID="btnSelect" runat="server" OnClientClick="return fnValidateSelect();" Text="Select" CssClass="btn" Width="60" TabIndex="2"></asp:Button>
                            <asp:Button ID="btnSearch" Visible="false" runat="server" Text="Search" CssClass="btn" Width="60" TabIndex="2"></asp:Button>
                        </div>
                        <asp:Label ID="lblerrmsg" runat="server"></asp:Label>

                        <div class="qsx-tree">
                            <asp:TreeView ID="TVLedger" runat="server" CssClass="tree_level" ExpandDepth="0" PopulateNodesFromClient="true" ShowLines="true" ShowExpandCollapse="true" TabIndex="3">
                                <Nodes>
                                    <asp:TreeNode Text="Ledgers" Value="P" Expanded="true">
                                        <asp:TreeNode Text="Liabilities" Value="L" PopulateOnDemand="true"></asp:TreeNode>
                                        <asp:TreeNode Text="Assets" Value="A" PopulateOnDemand="true"></asp:TreeNode>
                                        <asp:TreeNode Text="Incomes" Value="I" PopulateOnDemand="true"></asp:TreeNode>
                                        <asp:TreeNode Text="Expenses" Value="E" PopulateOnDemand="true"></asp:TreeNode>
                                    </asp:TreeNode>
                                </Nodes>
                            </asp:TreeView>
                        </div>
                    </div>
                </div>
            </div></div><%-- /qsx-page /qsxFitRoot --%>
        </ContentTemplate>
    </asp:UpdatePanel>
    <usrctrl:Color ID="GridColor" runat="server"></usrctrl:Color>
    <br />
</asp:Content>
