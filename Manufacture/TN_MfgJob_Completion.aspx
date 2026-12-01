<%@ Page Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false" CodeFile="TN_MfgJob_Completion.aspx.vb" Inherits="Manufacture_TN_MfgJob_Completion"
    Title="Job Completion" %>

<%@ Register TagPrefix="usrctrl" TagName="TAB" Src="~/Usr_Ctrl/MfgJob_Tab.ascx" %>
<%@ Register Src="~/Usr_Ctrl/IdeaGrid_Stock.ascx" TagName="ServiceGrid" TagPrefix="uc2" %>
<%@ Register TagPrefix="uc1" TagName="GRID" Src="~/Usr_Ctrl/IdeaGrid_Manufacture.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="AMDVC" Src="~/Usr_Ctrl/usrctrl_GENAMDVC_RightsVer2.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="SearchList" Src="~/Usr_Ctrl/UsrCtrl_SearchListVer2.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="Color" Src="~/Usr_Ctrl/FocusColoring.ascx" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <br />

    <script language='javascript' src="../js/ideavalidation.js"></script>

    <script language='javascript' src="../js/calendar.js" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar-en.js" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar-setup.js" type="text/javascript"></script>

    <script language='javascript' src="../js/UsrCtrl.js" type="text/javascript"></script>

    <script language="javascript" src="../js/MfgJobCompletion.js?v=1.2" type="text/javascript"></script>

    <script language="javascript" src="../js/Grid_MfgJobCompletion.js" type="text/javascript"></script>

    <!-- Page-scoped sheet: makes Job Completion match the Sales Order redesign. -->
    <link rel="stylesheet" href="../css/quotation-page.css?v=1" />
    <style type="text/css">
        /* Legacy fixed-width layout tables stretch to full page width so the cards
           align with the header banner (matches Sales Order / Job Card). */
        .qtn-app table[width="800"], .qtn-app table[width="853"], .qtn-app table[width="657"] { width: 100% !important; }
        .qtn-app table.bor_table[width="853"] {
            background: transparent !important; border: none !important; box-shadow: none !important;
            -webkit-backdrop-filter: none !important; backdrop-filter: none !important;
        }
        /* Kill the big left-paddings that fake-centred content in the 853px table. */
        .qtn-app .qs-card__body td[style*="padding-left"] { padding-left: 0 !important; }
        .qtn-app .qs-card__body { overflow-x: auto; }
        .qtn-app .lbl_gridHeading { font-weight: 700; color: #1e3a8a; font-size: 13px; letter-spacing: .02em; }
        /* Date-picker button sits inline next to the field. */
        .qtn-app #divcompdt { position: static !important; display: inline-block; }
        /* Everything centred, stacked one-by-one on a single centre axis. */
        .qtn-app .qsx-jc-inner { width: 100% !important; max-width: 760px; margin: 0 auto; }
        .qtn-app .qsx-jc-cols, .qtn-app .qsx-jc-cols > tbody, .qtn-app .qsx-jc-cols > tbody > tr { display: block; }
        .qtn-app .qsx-jc-left, .qtn-app .qsx-jc-right { display: block; width: 100%; padding: 0; border-left: none; text-align: center; }
        .qtn-app .qsx-jc-right { margin-top: 22px; }
        /* Grids centre as blocks at their natural width (not stretched full-width). */
        .qtn-app .qsx-jc-left table, .qtn-app .qsx-jc-right table { margin-left: auto !important; margin-right: auto !important; }
        .qtn-app .qsx-secbar { display: flex; align-items: center; justify-content: center; gap: 14px; margin: 2px 0 12px; }
        .qtn-app .qsx-secbar .lbl_gridHeading { padding: 0 !important; }
        /* Job Items/Date block centred (kill the legacy align="left" float). */
        .qtn-app .qs-card__body table[width="300"] { float: none !important; margin: 0 auto !important; }
    </style>

    <asp:ScriptManager ID="ScriptManager1" EnablePartialRendering="true" runat="server">
        <Services>
            <asp:ServiceReference Path="../WebService/MfgJobCompletion.asmx"></asp:ServiceReference>
        </Services>
    </asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanelSecond" runat="server" ChildrenAsTriggers="false"
        UpdateMode="Conditional">
        <ContentTemplate>
            <div id="qsxFitRoot"><div class="qsx-page qtn-app">
            <div class="qsx-header">
                <div class="qsx-header__left">
                    <div class="qsx-header__icon">&#9989;</div>
                    <div>
                        <div class="qs-title">Job Completion</div>
                        <div class="qs-subtitle">Manufacture / Job</div>
                    </div>
                </div>
                <div class="qsx-header__right">
                    <div class="qsx-header__actions">
                        <asp:UpdatePanel ID="UpdatePanelCtrl" runat="server" UpdateMode="Conditional">
                            <ContentTemplate>
                                <usrctrl:AMDVC ID="AMDVC" runat="server"></usrctrl:AMDVC>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </div>
                </div>
            </div>
            <table cellspacing="0" cellpadding="0" width="800" align="center" border="0">
                <tbody>
                    <tr>
                        <td>
                            <usrctrl:TAB ID="TAB" runat="server"></usrctrl:TAB>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <div class="qs-card qs-gap">
                                <div class="qs-section-hd"><div class="qs-section-hd__dot"></div>Job Completion</div>
                                <div class="qs-card__body">
                            <table class="bor_table" cellspacing="0" cellpadding="0" width="853" border="0">
                                <tbody>
                                    <tr style="display: none;">
                                        <td class="head">Job Completion</td>
                                    </tr>
                                    <tr>
                                        <td height="20">
                                            <asp:UpdatePanel ID="UpdatePanelHidden" runat="server" ChildrenAsTriggers="false"
                                                UpdateMode="Conditional">
                                                <ContentTemplate>
                                                    <asp:HiddenField ID="hidid" runat="server"></asp:HiddenField>
                                                    <asp:HiddenField ID="hidJobStatus" runat="server"></asp:HiddenField>
                                                    <asp:HiddenField ID="hidcancelcompletion" runat="server"></asp:HiddenField>
                                                    <asp:HiddenField ID="hidSummaryChange" runat="server"></asp:HiddenField>
                                                    <asp:HiddenField ID="hidFormStatus" runat="server"></asp:HiddenField>
                                                    <asp:HiddenField ID="hidIsApproved" runat="server"></asp:HiddenField>
                                                    <asp:HiddenField ID="hidJobDt" runat="server"></asp:HiddenField>
                                                    <asp:HiddenField ID="hidCurDt" runat="server"></asp:HiddenField>
                                                    <asp:HiddenField ID="hidrefresh" runat="server"></asp:HiddenField>
                                                    <asp:HiddenField ID="hid_GridFormat" runat="server"></asp:HiddenField>
                                                    <asp:HiddenField ID="hidJobItem" runat="server"></asp:HiddenField>
                                                </ContentTemplate>
                                            </asp:UpdatePanel>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <table cellspacing="0" cellpadding="0" width="853" border="0" class="qsx-jc-inner">
                                                <!--Top-->
                                                <tbody>
                                                    <tr>
                                                        <td style="padding-left: 160px">
                                                            <table cellspacing="0" cellpadding="0" width="300" align="left" border="0">
                                                                <tbody>
                                                                    <tr>
                                                                        <td>
                                                                            <asp:Label ID="lblJobItem" runat="Server" Text="Job Items" CssClass="lbl">
                                                                            </asp:Label>
                                                                        </td>
                                                                        <td>
                                                                            <asp:UpdatePanel ID="pnlJobItem" runat="server" UpdateMode="conditional">
                                                                                <ContentTemplate>
                                                                                    <asp:Panel ID="StagePanel" runat="server">
                                                                                        <asp:DropDownList ID="cboJobItem" TabIndex="11" runat="server" CssClass="txtbox" onchange="fnJobItemSelect();" Width="257">
                                                                                            <%--<asp:ListItem Value="0" Text="Select"></asp:ListItem>--%>
                                                                                        </asp:DropDownList>
                                                                                    </asp:Panel>
                                                                                </ContentTemplate>
                                                                            </asp:UpdatePanel>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td class="lbl">Date</td>
                                                                        <td>
                                                                            <table>
                                                                                <tr>
                                                                                    <td>
                                                                                        <asp:TextBox ID="txtDate" TabIndex="1" runat="server" Width="90" CssClass="txtbox_disable" BorderWidth="1px" MaxLength="50" Enabled="false"></asp:TextBox>&nbsp;
                                                                                    </td>
                                                                                    <td style="padding-bottom: 20px;">
                                                                                        <div style="position: absolute" id="divcompdt" runat="server">
                                                                                            <button id="btnreqdt" class="btn" tabindex="2" type="reset" causesvalidation="false">...</button>
                                                                                        </div>
                                                                                    </td>
                                                                                </tr>
                                                                            </table>
                                                                        </td>
                                                                    </tr>
                                                                </tbody>
                                                            </table>
                                                        </td>
                                                    </tr>
                                                    <!--End Top-->
                                                    <tr>
                                                        <td height="20"></td>
                                                    </tr>
                                                    <!--Middle-->
                                                    <tr>
                                                        <td>
                                                            <table cellspacing="0" cellpadding="0" width="100%" border="0" class="qsx-jc-cols">
                                                                <tbody>
                                                                    <tr>
                                                                        <td class="qsx-jc-left">
                                                                            <div class="qsx-secbar">
                                                                                <span class="lbl_gridHeading">PRODUCTION EXPENSES</span>
                                                                                <asp:UpdatePanel ID="upnnewbtn" runat="server" UpdateMode="conditional">
                                                                                    <ContentTemplate>
                                                                                        <asp:Button ID="btnNew" runat="server" Width="50" OnClientClick="fnOpenProdExp()" Text="New" CssClass="btn"></asp:Button>
                                                                                    </ContentTemplate>
                                                                                </asp:UpdatePanel>
                                                                            </div>
                                                                            <asp:UpdatePanel ID="uplProExp" runat="server" UpdateMode="Conditional">
                                                                                <ContentTemplate>
                                                                                    <asp:GridView ID="gvwProductionExpenses" runat="server" AutoGenerateColumns="false" ShowFooter="true">
                                                                                        <Columns>
                                                                                            <asp:TemplateField HeaderText="Description" ItemStyle-Width="300">
                                                                                                <ItemTemplate>
                                                                                                    <div style="text-align: Left;">
                                                                                                        <asp:Label ID="lblDescription" runat="server" Text='<%# Eval("Description") %>' />
                                                                                                    </div>
                                                                                                </ItemTemplate>
                                                                                                <FooterTemplate>
                                                                                                    <div style="text-align: right;">
                                                                                                        <asp:Label ID="lbltotal" Text="Total" runat="server" />
                                                                                                    </div>
                                                                                                </FooterTemplate>
                                                                                            </asp:TemplateField>
                                                                                            <asp:TemplateField HeaderText="Value" ItemStyle-Width="123">
                                                                                                <ItemTemplate>
                                                                                                    <div style="text-align: right;">
                                                                                                        <asp:Label ID="lblValue" runat="server" Text='<%# Eval("Value") %>' />
                                                                                                    </div>
                                                                                                </ItemTemplate>
                                                                                                <FooterTemplate>
                                                                                                    <div style="text-align: right;">
                                                                                                        <asp:Label ID="lblTotValue" runat="server" />
                                                                                                    </div>
                                                                                                </FooterTemplate>
                                                                                            </asp:TemplateField>
                                                                                        </Columns>
                                                                                        <FooterStyle CssClass="grd_content" />
                                                                                        <RowStyle CssClass="grd_content"></RowStyle>
                                                                                        <HeaderStyle CssClass="grd_head"></HeaderStyle>
                                                                                        <AlternatingRowStyle CssClass="grd_altcolrs"></AlternatingRowStyle>
                                                                                    </asp:GridView>
                                                                                </ContentTemplate>
                                                                            </asp:UpdatePanel>
                                                                            <div style="height: 14px;"></div>
                                                                            <asp:UpdatePanel ID="uplGrid" runat="server" UpdateMode="Conditional">
                                                                                <ContentTemplate>
                                                                                    <uc1:GRID ID="grdCConsumableCostGrid" runat="server" />
                                                                                </ContentTemplate>
                                                                            </asp:UpdatePanel>
                                                                        </td>
                                                                        <td class="qsx-jc-right">
                                                                            <div class="qsx-secbar"><span class="lbl_gridHeading">SUMMARY</span></div>
                                                                            <asp:UpdatePanel ID="upnlSummaryFlag" runat="server" UpdateMode="Conditional">
                                                                                <ContentTemplate>
                                                                                    <asp:HiddenField ID="hidSummaryFlag" runat="server"></asp:HiddenField>
                                                                                </ContentTemplate>
                                                                            </asp:UpdatePanel>
                                                                            <div style="height: 6px;"></div>
                                                                            <asp:UpdatePanel ID="upnlgvwSummary" runat="server" UpdateMode="Conditional">
                                                                                <ContentTemplate>
                                                                                    <asp:GridView ID="gvwSummary" runat="server" AutoGenerateColumns="False">
                                                                                        <Columns>
                                                                                            <asp:BoundField DataField="Description" HeaderText="Description">
                                                                                                <ItemStyle Width="170px" HorizontalAlign="left"></ItemStyle>
                                                                                            </asp:BoundField>

                                                                                            <%--   <asp:BoundField DataField="%" HeaderText="Percentage">
    <ItemStyle HorizontalAlign="Right" VerticalAlign="Middle" Width="30px"></ItemStyle>
    <FooterStyle CssClass="hiddencol"></FooterStyle>
    <HeaderStyle CssClass="hiddencol"></HeaderStyle>
    <ItemStyle CssClass="hiddencol"></ItemStyle>
    </asp:BoundField>
    
    <asp:BoundField DataField="Value" HeaderText="Value">
    <ItemStyle HorizontalAlign="Right" VerticalAlign="Middle" Width="70px"></ItemStyle>
    <FooterStyle CssClass="hiddencol"></FooterStyle>
    <HeaderStyle CssClass="hiddencol"></HeaderStyle>
    <ItemStyle CssClass="hiddencol"></ItemStyle>
    </asp:BoundField>--%>

                                                                                            <asp:TemplateField HeaderText="Percentage">
                                                                                                <ItemTemplate>
                                                                                                    <asp:TextBox ID="txtPercent" runat="server" CssClass="txtbox" onkeypress="return PrecessKeyDecimal(this,event);" Width="100" Enabled="false" Onchange="fntxtPercentageChange();" TabIndex="55" MaxLength="50"></asp:TextBox>
                                                                                                </ItemTemplate>
                                                                                            </asp:TemplateField>
                                                                                            <asp:TemplateField HeaderText="Value">
                                                                                                <ItemTemplate>
                                                                                                    <asp:Label ID="lblValue" Text='<%# Eval("Value") %>' runat="server" CssClass="lbl_grid"></asp:Label>
                                                                                                </ItemTemplate>
                                                                                                <ItemStyle Width="146px" HorizontalAlign="Right" />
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
                                                                    <tr>
                                                                        <td height="15"></td>
                                                                    </tr>
                                                                </tbody>
                                                            </table>
                                                        </td>
                                                    </tr>
                                                    <!--End Middle-->
                                                    <tr>
                                                        <td height="15"></td>
                                                    </tr>
                                                    <!--Bottom-->
                                                    <tr>
                                                        <td align="center">
                                                            <table cellspacing="0" cellpadding="0" width="200" border="0">
                                                                <tbody>

                                                                    <tr>

                                                                        <td style="height: 19px" align="center">
                                                                            <asp:UpdatePanel ID="upncancelbtn" runat="server" UpdateMode="conditional">
                                                                                <ContentTemplate>
                                                                                    <asp:Button ID="btnCanclCompletion" TabIndex="2" runat="server" Text="Cancel Completion" CssClass="btn"></asp:Button>
                                                                                </ContentTemplate>
                                                                            </asp:UpdatePanel>
                                                                        </td>

                                                                        <td style="height: 19px" align="center">
                                                                            <asp:Button ID="btnPrint" TabIndex="40" runat="server" Text="Print" CssClass="btn"></asp:Button>
                                                                        </td>

                                                                    </tr>

                                                                </tbody>

                                                            </table>

                                                        </td>
                                                    </tr>
                                                    <!--End Bottom-->

                                                </tbody>
                                            </table>
                                        </td>
                                    </tr>
                                </tbody>
                            </table>
                                </div><%-- /qs-card__body --%>
                            </div><%-- /qs-card --%>
                        </td>
                    </tr>
                </tbody>
            </table>
                </div></div><%-- /qsx-page /qsxFitRoot --%>
        </ContentTemplate>
    </asp:UpdatePanel>
    <usrctrl:Color ID="GridColor" runat="server"></usrctrl:Color>
    <br />
</asp:Content>
