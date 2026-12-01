<%@ Page Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false" CodeFile="TN_ProductionDetails.aspx.vb" Inherits="Maintenance_TN_ProductionDetails" Title="Job - Production Details" %>

<%@ Register TagPrefix="usrctrl" TagName="TAB" Src="~/Usr_Ctrl/MfgJob_Tab.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="AMDVC" Src="~/Usr_Ctrl/usrctrl_GENAMDVC.ascx" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script language='javascript' src="../js/MfgProductionDetail.js?ver=2.1"></script>
    <script language='javascript' src="../js/RP_Date_RequestHandler.js"></script>

    <!-- Page-scoped sheet: makes Production Details match the Sales Order redesign. -->
    <link rel="stylesheet" href="../css/quotation-page.css?v=1" />
    <style type="text/css">
        /* Legacy fixed-width layout tables stretch to the full page width so the
           cards align with the header banner (matches Sales Order / Job Card). */
        .qtn-app table[width="800"] { width: 100% !important; }
        .qtn-app table.bor_table[width="800"] {
            background: transparent !important; border: none !important; box-shadow: none !important;
            -webkit-backdrop-filter: none !important; backdrop-filter: none !important;
        }
        /* Grids fill their card and scroll sideways when wide. */
        .qtn-app .qs-card__body table { width: 100% !important; }
        .qtn-app .qs-card__body { overflow-x: auto; }
        .qtn-app .lbl_grid { font-weight: 700; color: #1e3a8a; font-size: 13px; letter-spacing: .02em; }
    </style>
    <br />
    <div>
        <asp:ScriptManager ID="ScriptManager1" EnablePartialRendering="true" runat="server">
            <Scripts>
                <asp:ScriptReference Path="../js/ideavalidation.js?v=2"></asp:ScriptReference>
            </Scripts>
        </asp:ScriptManager>


        <script runat="server">
    
            Protected Function GetNavigateUrl(ByVal ProductionIssueID As Int16, ByVal JobId As Int16) As String
                Return String.Format("javascript:fnopenTest({0},{1});CloseWindow();", ProductionIssueID, JobId)
            End Function

            Protected Function GetProducReturnUrl(ByVal ProductionReturnID As Int16, ByVal JobId As Int16) As String
                Return String.Format("javascript:fnProductionReturn({0},{1});CloseWindow();", ProductionReturnID, JobId)
            End Function

        </script>

        <asp:UpdatePanel ID="UpdatePanelSecond" runat="server" UpdateMode="Conditional" ChildrenAsTriggers="false">
            <ContentTemplate>
                <div id="qsxFitRoot"><div class="qsx-page qtn-app">
                <div class="qsx-header">
                    <div class="qsx-header__left">
                        <div class="qsx-header__icon">&#128295;</div>
                        <div>
                            <div class="qs-title">Production Details</div>
                            <div class="qs-subtitle">Manufacture / Job</div>
                        </div>
                    </div>
                </div>
                <table border="0" cellpadding="0" cellspacing="0" width="800" align="center">
                    <tr>
                        <td>
                            <usrctrl:TAB ID="TAB" runat="server"></usrctrl:TAB>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <div class="qs-card qs-gap">
                                <div class="qs-section-hd"><div class="qs-section-hd__dot"></div>Raw Material Details</div>
                                <div class="qs-card__body">
                            <table border="0" cellpadding="0" cellspacing="0" width="800" class="bor_table" align="center">
                                <tr style="display: none;">
                                    <td class="head">Raw Material Details</td>
                                </tr>
                                <tr>
                                    <td height="20">
                                        <asp:HiddenField ID="hidJobID" runat="server"></asp:HiddenField>
                                        <asp:HiddenField ID="hidJobTypeID" runat="server"></asp:HiddenField>
                                        <asp:HiddenField ID="hidrefresh" runat="server" OnValueChanged="hidrefresh_ValueChanged"></asp:HiddenField>
                                        <asp:HiddenField ID="hidJobItem" runat="server"></asp:HiddenField>
                                        <asp:HiddenField ID="hidJobItemId" runat="server"></asp:HiddenField>
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <table border="0" cellpadding="0" cellspacing="0" width="800">
                                            <tr>
                                                <td>
                                                    <table border="0" cellpadding="0" cellspacing="0" width="600" align="center">
                                                        <tr>
                                                            <td>
                                                                <asp:Label ID="lblJobItem" runat="Server" Text="Job Items" CssClass="lbl">
                                                                </asp:Label>
                                                            </td>
                                                            <td>
                                                                <asp:UpdatePanel ID="pnlJobItem" runat="server" UpdateMode="conditional">
                                                                    <ContentTemplate>
                                                                        <asp:Panel ID="StagePanel" runat="server">
                                                                            <asp:DropDownList ID="cboJobItem" TabIndex="11" runat="server" CssClass="txtbox" onchange="fnJobStageSelect();" Width="257">
                                                                                <%--<asp:ListItem Value="0" Text="Select"></asp:ListItem>--%>
                                                                            </asp:DropDownList>
                                                                        </asp:Panel>
                                                                    </ContentTemplate>
                                                                </asp:UpdatePanel>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td class="lbl_grid" width="500">ISSUES</td>
                                                            <td>
                                                                <asp:Button ID="btnAddIssue" runat="server" OnClientClick="return fnopenissue();" Text="Add New Issue" CssClass="btn"></asp:Button></td>
                                                        </tr>
                                                        <tr>
                                                            <td colspan="2">
                                                                <asp:UpdatePanel ID="pnlIssues" runat="server" UpdateMode="Conditional">
                                                                    <ContentTemplate>
                                                                        <asp:GridView ID="gvIssues" runat="server" Width="600px" AutoGenerateColumns="False">
                                                                            <Columns>
                                                                                <%--<asp:HyperLinkField Target="_blank" HeaderText="Issue No" DataTextField="IssueNo" DataNavigateUrlFormatString="../Manufacture/TN_Production_Issues.aspx?id={0}&JobVal={1}" DataNavigateUrlFields="ProductionIssueID,JobId">
<ItemStyle HorizontalAlign="Center" VerticalAlign="Middle"></ItemStyle>
</asp:HyperLinkField>--%>
                                                                                <asp:TemplateField HeaderText="Issue No" ItemStyle-HorizontalAlign="Center">
                                                                                    <ItemTemplate>
                                                                                        <a id="linkTest" href='<%# GetNavigateUrl(Eval("ProductionIssueID"),Eval("JobId")) %>'
                                                                                            runat="server" target="_self">
                                                                                            <%#Eval("IssueNo")%></a>
                                                                                    </ItemTemplate>
                                                                                </asp:TemplateField>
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
                                                                                <asp:BoundField DataField="ProductionIssueID" Visible="False" HeaderText="ProductionIssueID">
                                                                                    <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle"></ItemStyle>
                                                                                </asp:BoundField>
                                                                            </Columns>

                                                                            <RowStyle CssClass="grd_content"></RowStyle>

                                                                            <HeaderStyle CssClass="grd_head"></HeaderStyle>

                                                                            <AlternatingRowStyle CssClass="grd_altcolrs"></AlternatingRowStyle>
                                                                        </asp:GridView>
                                                                    </ContentTemplate>
                                                                </asp:UpdatePanel>
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td height="20"></td>
                                            </tr>
                                            <!--RETURNS-->
                                            <tr>
                                                <td>
                                                    <table border="0" cellpadding="0" cellspacing="0" width="600" align="center">
                                                        <tr>
                                                            <td class="lbl_grid" width="500">RETURNS</td>
                                                            <td>
                                                                <asp:Button ID="btnReturn" runat="server" Text="Add New Return" OnClientClick="return fnopenreturn();" CssClass="btn"></asp:Button></td>
                                                        </tr>
                                                        <tr>
                                                            <td colspan="2">
                                                                <asp:UpdatePanel ID="pnlReturns" runat="server" UpdateMode="Conditional">
                                                                    <ContentTemplate>
                                                                        <asp:GridView ID="gvReturns" runat="server" Width="600" AutoGenerateColumns="False">
                                                                            <Columns>
                                                                                <%--<asp:HyperLinkField Target="_blank" HeaderText="Return No" DataTextField="ReturnNo" DataNavigateUrlFormatString="../Manufacture/TN_Production_Return.aspx?id={0}&jobval={1}" DataNavigateUrlFields="ProductionReturnID,JobId">
<ItemStyle HorizontalAlign="Center" VerticalAlign="Middle"></ItemStyle>
</asp:HyperLinkField>--%>
                                                                                <asp:TemplateField HeaderText="Return No" ItemStyle-HorizontalAlign="Center">
                                                                                    <ItemTemplate>
                                                                                        <a id="A1" href='<%# GetProducReturnUrl(Eval("ProductionReturnID"),Eval("JobId")) %>'
                                                                                            runat="server" target="_self">
                                                                                            <%#Eval("ReturnNo")%></a>
                                                                                    </ItemTemplate>
                                                                                </asp:TemplateField>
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
                                                                                <asp:BoundField DataField="ProductionReturnID" Visible="False" HeaderText="ProductionReturnID">
                                                                                    <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle"></ItemStyle>
                                                                                </asp:BoundField>
                                                                            </Columns>

                                                                            <RowStyle CssClass="grd_content"></RowStyle>

                                                                            <HeaderStyle CssClass="grd_head"></HeaderStyle>

                                                                            <AlternatingRowStyle CssClass="grd_altcolrs"></AlternatingRowStyle>
                                                                        </asp:GridView>
                                                                    </ContentTemplate>
                                                                </asp:UpdatePanel>
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td height="20"></td>
                                            </tr>
                                            <!--END RETURNS-->
                                            <tr>
                                                <td>
                                                    <table border="0" cellpadding="0" cellspacing="0" width="600" align="center">
                                                        <tr>
                                                            <td class="lbl_grid">SUMMARY</td>
                                                        </tr>
                                                        <tr>
                                                            <td>
                                                                <asp:UpdatePanel ID="pnlSummary" runat="server" UpdateMode="Conditional">
                                                                    <ContentTemplate>
                                                                        <asp:GridView ID="gvsummary" ShowFooter="true" runat="server" Width="750" AutoGenerateColumns="False">
                                                                            <Columns>
                                                                                <asp:TemplateField HeaderText="PartNumber" ItemStyle-Width="100">
                                                                                    <ItemTemplate>
                                                                                        <div style="text-align: Center;">
                                                                                            <asp:Label ID="lblSumPN" runat="server" Text='<%# Eval("PartNumber") %>' />
                                                                                        </div>
                                                                                    </ItemTemplate>
                                                                                    <FooterTemplate>
                                                                                        <div style="text-align: Center;">
                                                                                            <asp:Label ID="lblTotPN" runat="server" />
                                                                                        </div>
                                                                                    </FooterTemplate>
                                                                                </asp:TemplateField>
                                                                                <asp:TemplateField HeaderText="Item" ItemStyle-Width="205">
                                                                                    <ItemTemplate>
                                                                                        <div style="text-align: Center;">
                                                                                            <asp:Label ID="lblSumItem" runat="server" Text='<%# Eval("Item") %>' />
                                                                                        </div>
                                                                                    </ItemTemplate>
                                                                                    <FooterTemplate>
                                                                                        <div style="text-align: right;">
                                                                                            <asp:Label ID="lblTotItem" runat="server" />
                                                                                        </div>
                                                                                    </FooterTemplate>
                                                                                </asp:TemplateField>
                                                                                <asp:TemplateField HeaderText="T. Issue Qty" ItemStyle-Width="70">
                                                                                    <ItemTemplate>
                                                                                        <div style="text-align: right;">
                                                                                            <asp:Label ID="lblSumIQty" runat="server" Text='<%# Eval("Issued") %>' />
                                                                                        </div>
                                                                                    </ItemTemplate>
                                                                                    <FooterTemplate>
                                                                                        <div style="text-align: right;">
                                                                                            <asp:Label ID="lblTotIQty" runat="server" />
                                                                                        </div>
                                                                                    </FooterTemplate>
                                                                                </asp:TemplateField>
                                                                                <asp:TemplateField HeaderText="T. Return Qty" ItemStyle-Width="75">
                                                                                    <ItemTemplate>
                                                                                        <div style="text-align: right;">
                                                                                            <asp:Label ID="lblSumRqty" runat="server" Text='<%# Eval("Returned") %>' />
                                                                                        </div>
                                                                                    </ItemTemplate>
                                                                                    <FooterTemplate>
                                                                                        <div style="text-align: right; font-weight: bold">
                                                                                            <asp:Label ID="lblTotRqty" Text="Total" runat="server" />
                                                                                        </div>
                                                                                    </FooterTemplate>
                                                                                </asp:TemplateField>
                                                                                <asp:TemplateField HeaderText="Utilized Qty" ItemStyle-Width="70">
                                                                                    <ItemTemplate>
                                                                                        <div style="text-align: right;">
                                                                                            <asp:Label ID="lblSumQty" runat="server" Text='<%# Eval("Utilized") %>' />
                                                                                        </div>
                                                                                    </ItemTemplate>
                                                                                    <FooterTemplate>
                                                                                        <div style="text-align: right; font-weight: bold">
                                                                                            <asp:Label ID="lblTotQty" runat="server" />
                                                                                        </div>
                                                                                    </FooterTemplate>
                                                                                </asp:TemplateField>
                                                                                <asp:TemplateField HeaderText="Rate" ItemStyle-Width="100">
                                                                                    <ItemTemplate>
                                                                                        <div style="text-align: right;">
                                                                                            <asp:Label ID="lblSumRate" runat="server" Text='<%# Eval("Rate") %>' />
                                                                                        </div>
                                                                                    </ItemTemplate>
                                                                                    <FooterTemplate>
                                                                                        <div style="text-align: right;">
                                                                                            <asp:Label ID="lblTotRate" runat="server" />
                                                                                        </div>
                                                                                    </FooterTemplate>
                                                                                </asp:TemplateField>
                                                                                <asp:TemplateField HeaderText="Amount" ItemStyle-Width="100">
                                                                                    <ItemTemplate>
                                                                                        <div style="text-align: right;">
                                                                                            <asp:Label ID="lblSumAmt" runat="server" Text='<%# Eval("Amount") %>' />
                                                                                        </div>
                                                                                    </ItemTemplate>
                                                                                    <FooterTemplate>
                                                                                        <div style="text-align: right; font-weight: bold">
                                                                                            <asp:Label ID="lblTotAmt" runat="server" />
                                                                                        </div>
                                                                                    </FooterTemplate>
                                                                                </asp:TemplateField>
                                                                            </Columns>

                                                                            <RowStyle CssClass="grd_content"></RowStyle>

                                                                            <HeaderStyle CssClass="grd_head"></HeaderStyle>

                                                                            <AlternatingRowStyle CssClass="grd_altcolrs"></AlternatingRowStyle>
                                                                        </asp:GridView>
                                                                    </ContentTemplate>
                                                                </asp:UpdatePanel>
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                </tr>
                                <tr>
                                    <td colspan="2" height="15"></td>
                                </tr>
                                <tr>
                                    <td align="center">
                                        <asp:Button ID="btnRefresh" runat="server" OnClientClick="return fnrefresh();" Text="Refresh" CssClass="btn"></asp:Button></td>
                                </tr>
                                <tr>
                                    <td colspan="2" height="15"></td>
                                </tr>
                            </table>
                                </div><%-- /qs-card__body --%>
                            </div><%-- /qs-card --%>
                        </td>
                    </tr>
                </table>
                </div></div><%-- /qsx-page /qsxFitRoot --%>
            </ContentTemplate>
        </asp:UpdatePanel>
    </div>
    <br />
</asp:Content>

