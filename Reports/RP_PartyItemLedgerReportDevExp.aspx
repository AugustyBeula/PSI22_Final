<%@ Page Title="" Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false"
    CodeFile="RP_PartyItemLedgerReportDevExp.aspx.vb" Inherits="Reports_RP_PartyItemLedgerReportDevExp" %>

<%@ Register TagPrefix="usrctrl" TagName="Header" Src="~/Usr_Ctrl/UsrCtrk_ItemSearchQuery_Stock_Property.ascx" %>
<%@ Register Assembly="DevExpress.Web.v19.2" Namespace="DevExpress.Web"
    TagPrefix="dxe" %>
<%@ Register TagPrefix="usrctrl" TagName="SearchList" Src="~/Usr_Ctrl/UsrCtrl_SearchListVer2.ascx" %>

<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dxwgv" %>

<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dxtc" %>
<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dxw" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <script language='javascript' src="../js/RP_Date_RequestHandler.js" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar.js" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar-en.js" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar-setup.js" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar1.js" type="text/javascript"></script>

    <script language='javascript' src="../js/RP_DateCompare.js" type="text/javascript"></script>

    <script language='JavaScript' src="../js/RP_PartyItemLedgerDevExp.js?v=3" type='text/javascript'></script>

    <%--<script language='javascript' src="../js/RP_AssetPRReg.js" type="text/javascript"></script>--%>
    <asp:ScriptManager ID="ScriptManager1" EnablePartialRendering="true" runat="server">
        <Services>
            <asp:ServiceReference Path="~/webservice/SearchList.asmx"></asp:ServiceReference>
        </Services>
    </asp:ScriptManager>
    </br>
    <asp:UpdatePanel ID="UpdatePanelSecond" runat="server" UpdateMode="Conditional" ChildrenAsTriggers="false">
        <ContentTemplate>
            <table border="0" cellpadding="0" cellspacing="0" width="1200" align="center" class="bor_table">
                <tr>
                    <td>
                        <asp:HiddenField ID="HiddenField1" runat="server" />
                        <asp:HiddenField ID="hidFinStartDate" runat="server" />
                        <asp:HiddenField ID="hidDefaultEndDate" runat="server" />
                        <asp:HiddenField ID="hidFinEndDate" runat="server" />
                        <asp:HiddenField ID="hidCurrDt" runat="server" />
                        <asp:HiddenField ID="hidFromDte" runat="server" />
                        <asp:HiddenField ID="hidToDte" runat="server" />
                        <asp:HiddenField ID="hidctrlclear" runat="server"></asp:HiddenField>
                        <asp:HiddenField ID="hdnScreenwid" runat="server" />
                        <asp:HiddenField ID="hdnScreeheight" runat="server" />
                        <asp:HiddenField ID="hidcustomerid" runat="server"></asp:HiddenField>
                        <asp:HiddenField ID="hidagainst" runat="server"></asp:HiddenField>
                        <asp:HiddenField ID="hidLedgerType" runat="server" />
                        <asp:HiddenField ID="hidSupplier" runat="server" />
                        <asp:HiddenField ID="hidSupplierID" runat="server" />
                        <asp:HiddenField ID="Hid_postback" runat="server" />
                    </td>
                </tr>
                <tr>
                    <td class="head" align="left">
                        <table cellspacing="0" cellpadding="0" border="0" align="left" style="width: 1000px">
                            <tr>
                                <td align="left" class="style1">
                                    <asp:UpdatePanel ID="uplFilter" runat="server" UpdateMode="Conditional">
                                        <ContentTemplate>
                                            <asp:CheckBox ID="chkFilters" onclick="fnGetIfFilters()" runat="server" Text="Filter"
                                                TabIndex="0"></asp:CheckBox>
                                        </ContentTemplate>
                                    </asp:UpdatePanel>
                                </td>
                                <td id="name" runat="server" align="center" width="800px">
                                    Party Item Ledger Report - Dev Exp
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:Panel ID="PnlDateFilter" runat="server">
                            <table border="0" cellpadding="0" cellspacing="0" width="900" align="center">
                                <tr>
                                    <td height="20">
                                    </td>
                                </tr>
                                <tr>
                                    <!--left-->
                                    <td valign="top" width="350">
                                        <table border="0" cellpadding="0" cellspacing="0" width="350">
                                            <tr>
                                                <td class="lbl">
                                                    Date From
                                                </td>
                                                <td style="width: 128px; height: 23px;">
                                                    <table>
                                                        <tr>
                                                            <td>
                                                         <asp:TextBox ID="txtDtFrom" TabIndex="1" runat="server" CssClass="txtbox_disable"
                                                        MaxLength="50" Enabled="false"></asp:TextBox>&nbsp;
                                                            </td>
                                                            <td style="padding-bottom:20px;">
  <button id="btndtfrm" class="btn" tabindex="2" type="reset" causesvalidation="false">
                                                        ...</button>
                                                            </td>
                                                        </tr>
                                                    </table>
                                                 
                                                  
                                                </td>
                                                <td class="lbl">
                                                    To
                                                </td>
                                                <td style="width: 128px; height: 23px;">
                                                    <table>
                                                        <tr>
                                                            <td>
                                                                 <asp:TextBox ID="txtDtTo" TabIndex="3" runat="server" CssClass="txtbox_disable" MaxLength="50"
                                                        Enabled="false"></asp:TextBox>&nbsp;
                                                            </td>
                                                            <td style="padding-bottom:20px;">
<button id="btndtto" class="btn" tabindex="4" type="reset" causesvalidation="false">
                                                        ...</button>
                                                            </td>
                                                        </tr>
                                                    </table>
                                                   
                                                    
                                                </td>
                                            </tr>
                                            <tr>
                                                <td height="10">
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                    <!--right-->
                                    <td valign="top" width="530">
                                        <table border="0" cellpadding="0" cellspacing="0" width="530">
                                            <tr>
                                                <td class="lbl">
                                                    Branch
                                                </td>
                                                <td>
                                                    <asp:UpdatePanel ID="uplBranch" runat="server" UpdateMode="Conditional">
                                                        <ContentTemplate>
                                                            <asp:DropDownList ID="cboBranch" runat="server" CssClass="txtbox" onchange="fnbranch();"
                                                                TabIndex="5" Width="180">
                                                            </asp:DropDownList>
                                                        </ContentTemplate>
                                                    </asp:UpdatePanel>
                                                </td>
                                                <td class="lbl">
                                                    Stock Point
                                                </td>
                                                <td>
                                                    <asp:UpdatePanel ID="UplStockPoint" runat="server" UpdateMode="Conditional">
                                                        <ContentTemplate>
                                                            <asp:DropDownList ID="cboStockPoint" runat="server" CssClass="txtbox" onchange="fnstockpoint();"
                                                                TabIndex="6" Width="195">
                                                            </asp:DropDownList>
                                                        </ContentTemplate>
                                                    </asp:UpdatePanel>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td height="10">
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                            </table>
                        </asp:Panel>
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:Panel ID="PanelDateFilter2" runat="server">
                            <table border="0" cellpadding="0" width="770" cellspacing="0" align="center">
                                <tr>
                                    <td class="lbl">
                                        Status
                                    </td>
                                    <td>
                                        <asp:DropDownList ID="cboStatus" TabIndex="7" runat="server" CssClass="txtbox" Width="80">
                                            <asp:ListItem Value="-1">All</asp:ListItem>
                                            <asp:ListItem Selected="True" Value="1">Active</asp:ListItem>
                                            <asp:ListItem Value="0">InActive</asp:ListItem>
                                        </asp:DropDownList>
                                    </td>
                                    <td class="lbl">
                                        SerialNo Type
                                    </td>
                                    <td>
                                        <asp:DropDownList ID="cboSerialNoType" TabIndex="8" runat="server" CssClass="txtbox"
                                            Width="80">
                                            <asp:ListItem Selected="True" Value="-1">All</asp:ListItem>
                                            <asp:ListItem Value="0">No SerialNo</asp:ListItem>
                                            <asp:ListItem Value="1">Single Item</asp:ListItem>
                                            <asp:ListItem Value="2">Pack Item</asp:ListItem>
                                            <asp:ListItem Value="3">Batch Item</asp:ListItem>
                                        </asp:DropDownList>
                                    </td>
                                    <td class="lbl">
                                        For
                                    </td>
                                    <td>
                                        <asp:DropDownList ID="cboLedgerType" TabIndex="10" runat="server" CssClass="txtbox"
                                            Width="80" onchange="fnLedgerType();">
                                            <asp:ListItem Selected="True" Value="0">All</asp:ListItem>
                                            <asp:ListItem Value="1">Customer</asp:ListItem>
                                            <asp:ListItem Value="2">Supplier</asp:ListItem>
                                        </asp:DropDownList>
                                    </td>
                                    <td class="lbl">
                                        <asp:Panel ID="Pnlname" runat="server">
                                            Name</asp:Panel>
                                    </td>
                                    <td>
                                        <asp:Panel ID="PnlData" runat="server">
                                            <usrctrl:SearchList ID="usrctrlSupplier" TabIndex="11" runat="server" MaxLength="50"
                                                UsrCtrlWidth="287" ListHeight="170" DelayTime="250" ItemSelectedJsFn="fnSupplierselected();"
                                                WebServiceName="SearchList" WebFunctionName="GetData" ValidateJsFn="fnDataValidate();">
                                            </usrctrl:SearchList>
                                        </asp:Panel>
                                    </td>
                                </tr>
                                <tr>
                                    <td height="20">
                                    </td>
                                </tr>
                            </table>
                        </asp:Panel>
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:Panel ID="PanelDateFilter3" runat="server">
                            <table border="0" cellpadding="0" cellspacing="0" width="800" class="bor_table" align="center">
                                <tr>
                                    <td bgcolor="#9dc7f6" height="15">
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <usrctrl:Header ID="GRID" runat="server"></usrctrl:Header>
                                    </td>
                                </tr>
                            </table>
                        </asp:Panel>
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:Panel ID="PanelDateFilter4" runat="server">
                            <table border="0" cellpadding="0" cellspacing="0" width="120" align="center">
                                <tr>
                                    <td height="20">
                                    </td>
                                </tr>
                                <tr>
                                    <td style="height: 18px">
                                        <asp:Button ID="btnSearch" OnClientClick="return btnSearch_Click();" runat="server"
                                            CssClass="btn" Text="Search" Width="55" TabIndex="14"></asp:Button>
                                    </td>
                                    <td style="height: 18px">
                                        <asp:Button ID="btnClear" OnClientClick="return fnClear();" runat="server" CssClass="btn"
                                            Text="Clear" Width="55" TabIndex="15"></asp:Button>
                                    </td>
                                </tr>
                            </table>
                        </asp:Panel>
                    </td>
                </tr>
                <tr>
                    <td align="center">
                        <asp:Label ID="lblerrmsg" runat="server" CssClass="error_msg"></asp:Label>
                    </td>
                </tr>
                </tr>
                <tr>
                    <td align="left">
                        <table border="0" cellpadding="0" cellspacing="0" width="1000">
                            <tr>
                                <td align="left" class="style2">
                                    <dxe:ASPxButton ID="btShowCustomizationWindow" AutoPostBack="false" runat="server"
                                        TabIndex="10" Text="Show Customization Window" Style="height: 10px;" BackColor="#cccccc"
                                        ClientInstanceName="btShowColumnChooser">
                                        <ClientSideEvents Click="function (s, e) {onShowChooserClick(s,e);}" />
                                    </dxe:ASPxButton>
                                </td>
                            </tr>
                            <tr>
                                <td height="5">
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <asp:UpdatePanel ID="udppnlgrdPopendingctrl" runat="server" UpdateMode="Conditional">
                                        <ContentTemplate>
                                            <asp:Panel ID="pnlPendingPoDetails" runat="server">
                                                <dxwgv:ASPxGridView ID="gv_POPendingDetails" AutoGenerateColumns="false" ClientInstanceName="gv_POPendingDetails"
                                                    runat="server" KeyFieldName="ItemID" Width="800">
                                                    <SettingsCustomizationWindow Enabled="true" />
                                                    <Styles Cell-Wrap="True" Cell-CssClass="wrapASPxGrid" Row-Wrap="True" PreviewRow-Wrap="True">
                                                    </Styles>
                                                    <SettingsPager AlwaysShowPager="true" AllButton-Visible="true" PageSize="10" />
                                                    <Columns>
                                                        <dxwgv:GridViewDataColumn Caption="Transaction Type" FieldName="Transaction" Width="130Px"
                                                            VisibleIndex="1">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Left">
                                                            </CellStyle>
                                                        </dxwgv:GridViewDataColumn>
                                                        <dxwgv:GridViewDataColumn Caption="Branch" FieldName="Branch" Width="100Px" VisibleIndex="2">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Left">
                                                            </CellStyle>
                                                        </dxwgv:GridViewDataColumn>
                                                        <dxwgv:GridViewDataTextColumn FieldName="Reference" Caption="V.No" VisibleIndex="3"
                                                            Width="65px">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Center">
                                                            </CellStyle>
                                                            <DataItemTemplate>
                                                                <a href='<%#Eval("PageUrl")%><%# Eval("TransactionID")%>&FA_VFlag=1' target="bor_blank">
                                                                    <%#Eval("Reference")%>
                                                                </a>
                                                            </DataItemTemplate>
                                                        </dxwgv:GridViewDataTextColumn>
                                                        <dxwgv:GridViewDataDateColumn Caption="Date" FieldName="Date" Width="90" VisibleIndex="4">
                                                            <Settings AllowAutoFilter="False" />
                                                            <PropertiesDateEdit DisplayFormatString="dd-MMM-yyyy" EditFormatString="dd-MMM-yyyy"
                                                                EditFormat="Custom" />
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Center">
                                                            </CellStyle>
                                                        </dxwgv:GridViewDataDateColumn>
                                                        <dxwgv:GridViewDataColumn Caption="Part Number" FieldName="PartNumber" Width="100Px"
                                                            VisibleIndex="5">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Left">
                                                            </CellStyle>
                                                            <DataItemTemplate>
                                                                <a href='../Masters/Item.aspx?Row=<%# Eval("PartNumber")%>&flag=1&SngMltid=1&popup=1&id=<%# Eval("ItemID")%>'
                                                                    target="bor_blank">
                                                                    <%#Eval("PartNumber")%>
                                                                </a>
                                                            </DataItemTemplate>
                                                        </dxwgv:GridViewDataColumn>
                                                        <dxwgv:GridViewDataColumn Caption="Item" FieldName="Item" Width="200Px" VisibleIndex="6">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Left">
                                                            </CellStyle>
                                                            <DataItemTemplate>
                                                               <a href='../Masters/Item.aspx?Row=<%# Eval("Item")%>&flag=1&SngMltid=1&popup=1&id=<%# Eval("ItemID")%>'
                                                                    target="bor_blank">
                                                                    <%#Eval("Item")%>
                                                                </a>
                                                            </DataItemTemplate>
                                                        </dxwgv:GridViewDataColumn>
                                                        <dxwgv:GridViewDataColumn Caption="Uom" FieldName="UOM" Width="50Px" VisibleIndex="7">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Left">
                                                            </CellStyle>
                                                        </dxwgv:GridViewDataColumn>
                                                        <dxwgv:GridViewDataColumn Caption="Quantity" FieldName="Quantity" Width="100Px" VisibleIndex="8">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Left">
                                                            </CellStyle>
                                                        </dxwgv:GridViewDataColumn>
                                                        <dxwgv:GridViewDataColumn Caption="Rate" FieldName="Rate" Width="100Px" VisibleIndex="9">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Left">
                                                            </CellStyle>
                                                        </dxwgv:GridViewDataColumn>
                                                        <dxwgv:GridViewDataColumn Caption="Value" FieldName="Amount" Width="100Px" VisibleIndex="10">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Left">
                                                            </CellStyle>
                                                        </dxwgv:GridViewDataColumn>
                                                    </Columns>
                                                    <Styles>
                                                        <Header BackColor="#3c7eae" Font-Bold="True" ForeColor="White">
                                                        </Header>
                                                        <AlternatingRow BackColor="#B1D6FA">
                                                        </AlternatingRow>
                                                        <Footer BackColor="#3c7eae">
                                                        </Footer>
                                                    </Styles>
                                                    <Settings ShowFilterRow="true" ShowGroupPanel="true" ShowFilterRowMenu="true" ShowFooter="true"
                                                        ShowFilterBar="Visible" ShowHeaderFilterButton="true"/>
                                                    <Settings ShowGroupPanel="true" ShowHeaderFilterButton="true" />
                                                    <SettingsBehavior ColumnResizeMode="Control" />
                                                    <%--<SettingsDetail ShowDetailRow="True" AllowOnlyOneMasterRowExpanded="True" ExportMode="All"  ExportIndex="0123"/>--%>
                                                    <ClientSideEvents CustomizationWindowCloseUp="gv_POPendingDetails_CustomizationWindowCloseUp" />
                                                </dxwgv:ASPxGridView>
                                            </asp:Panel>
                                        </ContentTemplate>
                                    </asp:UpdatePanel>
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
                <tr>
                    <td height="20">
                    </td>
                </tr>
                <%--                <tr>
                    <td height="20">
                        <asp:SqlDataSource ID="SqlDS_PendingPo" runat="server" SelectCommand="USP_10068_S_PartyItemLedger_DevExp"
                            SelectCommandType="StoredProcedure" ProviderName="System.Data.OleDb" ConnectionString="<%$ appSettings:ConnectionInfo %>"
                            CancelSelectOnNullParameter="false">
                            <SelectParameters>
                                <asp:Parameter Name="FromDate" DbType="DateTime" />
                                <asp:Parameter Name="ToDate" DbType="DateTime" />
                                <asp:SessionParameter Name="BranchID" DbType="Int16" />
                                <asp:Parameter Name="StockPointID" DbType="Int32" />
                                <asp:Parameter Name="PropertyGroup" DbType="String" />
                                <asp:Parameter Name="ItemName" DbType="String" />
                                <asp:Parameter Name="ItemCode" DbType="String" />
                                <asp:Parameter Name="strWHProp" DbType="String" />
                                <asp:Parameter Name="ItemID" DbType="Int32" />
                                <asp:Parameter Name="IsActive" DbType="Int32" />
                                <asp:Parameter Name="LedgerType" DbType="Int32" />
                                <asp:Parameter Name="LedgerID" DbType="Int32" />
                            </SelectParameters>
                        </asp:SqlDataSource>
                    </td>
                </tr>--%>
            </table>
        </ContentTemplate>
    </asp:UpdatePanel>
    <center>
        <table>
            <tr>
                <td>
                    <asp:UpdateProgress ID="udpMsg" runat="server" AssociatedUpdatePanelID="UpdatePanelSecond">
                        <ProgressTemplate>
                            <div id="progressBackgroundFilter">
                            </div>
                            <div id="processMessage">
                                Loading…<br />
                                <br />
                                <img src="../images/Progress.gif" alt="" id="Progress" /></div>
                            &nbsp;
                        </ProgressTemplate>
                    </asp:UpdateProgress>
                    &nbsp;
                </td>
            </tr>
        </table>
    </center>
    <table cellspacing="0" cellpadding="0" border="0" align="center" width="400px">
        <tr>
            <td>
                <dxwgv:ASPxGridViewExporter ID="gvexp_PendingPo" GridViewID="gv_POPendingDetails"
                    TopMargin="19" LeftMargin="19" RightMargin="19" BottomMargin="19" runat="server">
                    <PageHeader>
                        <Font Size="Smaller"></Font>
                    </PageHeader>
                    <PageFooter>
                        <Font Size="Smaller"></Font>
                    </PageFooter>
                </dxwgv:ASPxGridViewExporter>
            </td>
            <td class="lbl">
                &nbsp;
                <asp:Label ID="lblEType" runat="server" Width="80" Text="Export Type"></asp:Label>
            </td>
            <td>
                <asp:DropDownList ID="cboExport" runat="server" Width="125" CssClass="txtbox" TabIndex="16">
                    <asp:ListItem Text="Pdf" Value="1"></asp:ListItem>
                    <%-- <asp:ListItem Text="Csv" Value="1"></asp:ListItem>--%>
                    <asp:ListItem Text="Xls" Value="2"></asp:ListItem>
                    <%--<asp:ListItem Text="Rtf" Value="4"></asp:ListItem>--%>
                </asp:DropDownList>
                &nbsp;
                <asp:Button ID="btn_export" TabIndex="17" runat="server" CssClass="btn" Text="Export">
                </asp:Button>
            </td>
        </tr>
    </table>
    <br />
    <br />
</asp:Content>
