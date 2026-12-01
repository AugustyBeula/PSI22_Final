<%@ Page Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false" CodeFile="RP_PurchaseOrderStatus_Devexp.aspx.vb" Inherits="Reports_RP_PurchaseOrderStatus_Devexp" Title="Purchase Order Status Report " %>

<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dxwgv" %>
<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dxe" %>

<%@ Register TagPrefix="usrctrl" TagName="SearchList" Src="~/Usr_Ctrl/UsrCtrl_SearchListVer2.ascx" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script language='javascript' src="../js/RP_Date_RequestHandler.js" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar.js" type="text/javascript"></script>
    
    <script language='javascript' src="../js/calendar-en.js" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar-setup.js" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar1.js" type="text/javascript" ></script>>
    

    <script language='javascript' src="../js/RP_DateCompare.js" type="text/javascript"></script>

    <script language='javascript' src="../js/ideavalidation.js" type="text/javascript"></script>

    <script language='javascript' src="../js/RP_PurchaseorderStatusVoucherno_Devexp.js?v=1.3" type="text/javascript"></script>

    <script language='javascript' src="../js/RP_ReportSearch.js" type="text/javascript"></script>

    <br />


    <asp:ScriptManager ID="ScriptManager1" EnablePartialRendering="true" runat="server">
        <Services>
            <asp:ServiceReference Path="~/WebService/SearchList.asmx"></asp:ServiceReference>
        </Services>
    </asp:ScriptManager>
    <%--<asp:UpdatePanel ID="UpnlPurchaseOrder" runat="server" UpdateMode="Conditional"  ChildrenAsTriggers="false">
    <ContentTemplate>--%>

    <table border="0" cellpadding="0" cellspacing="0" width="820" class="bor_table" align="center">
        <tr>

            <td class="head ">
                <table cellspacing="0" cellpadding="0" width="100%" border="0">
                    <tbody>
                        <tr>
                            <td style="width: 82px">
                                <%-- <asp:UpdatePanel ID="Upnl" runat="server" UpdateMode="Conditional" ChildrenAsTriggers="false">
                                        <ContentTemplate>--%>
                                <asp:CheckBox ID="chkFilters" onclick="fnGetIfFilters()" runat="server" Text="Filter"></asp:CheckBox>
                                <%-- </ContentTemplate>
                                    </asp:UpdatePanel>--%>
                            </td>
                            <td align="center" style="width: auto">Purchase Order Status
                            </td>
                            <td align="left">&nbsp;
                            </td>
                        </tr>
                    </tbody>


                </table>
            </td>
        </tr>
        <tr>
            <td height="20">
                <asp:HiddenField ID="hidCurrDt" runat="server" />
                <asp:HiddenField ID="hidSupplier" runat="server" />
                <asp:HiddenField ID="hidItem" runat="server" />
                <asp:HiddenField ID="hidPartNumber" runat="server" />
                <asp:HiddenField ID="hidItemId" runat="server" />
            </td>
        </tr>
        <tr>
            <td>
                <asp:Panel ID="PnlDateFilter" runat="server" Style="margin-left: 95px">
                    <table border="0" cellpadding="0" cellspacing="0" width="850" align="center">
                        <tr>
                            <!--left-->
                            <td width="400" valign="top">
                                <table border="0" cellpadding="0" cellspacing="0" width="400">
                                    <tr>
                                        <td class="lbl" width="80" style="height: 26px">PO No From
                                        </td>
                                        <td width="130" style="height: 26px">
                                            <asp:TextBox ID="txtPONoFrom" runat="server" onkeypress="if (isNaN( String.fromCharCode(event.keyCode) )) return false;" CssClass="txtbox" Width="100" TabIndex="1"></asp:TextBox>
                                        </td>
                                        <td class="lbl" width="50" style="height: 26px">To
                                        </td>
                                        <td width="140" style="height: 26px">
                                            <asp:TextBox ID="txtPOTo" runat="server" onkeypress="if (isNaN( String.fromCharCode(event.keyCode) )) return false;" CssClass="txtbox" Width="100" TabIndex="2"></asp:TextBox>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td height="3" colspan="4"></td>
                                    </tr>
                                    <tr>
                                        <td class="lbl">Supplier
                                        </td>
                                        <td colspan="3">
                                            <usrctrl:SearchList ID="usrctrlSupplier" runat="server" MaxLength="50" UsrCtrlWidth="282"
                                                ListHeight="170" DelayTime="250" ItemSelectedJsFn="fnSupplierSelected();" WebServiceName="SearchList"
                                                WebFunctionName="GetSuppData" UsrCtrlListWidth="275" TabIndex="7"></usrctrl:SearchList>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td height="1" colspan="4"></td>
                                    </tr>
                                    <%--  <tr>
                                    <td class="lbl"  >
                                        Part Number
                                    </td>
                                    <td colspan="3">
                                        <usrctrl:SearchList ID="usrctrlPartNumber" runat="server" MaxLength="50" UsrCtrlWidth="282"
                                            ListHeight="170" DelayTime="250" ItemSelectedJsFn="fnItemselectedPart();" WebServiceName="SearchList"
                                            WebFunctionName="GetItemData" UsrCtrlListWidth="275" TabIndex="12" ValidateJsFn="fnPartNumberValidate();">
                                        </usrctrl:SearchList>
                                    </td>
                                </tr>--%>
                                    <tr>
                                        <td height="2" colspan="4"></td>
                                    </tr>


                                    <tr>
                                        <td class="lbl">Po Status
                                        </td>
                                        <td colspan="3">
                                            <asp:DropDownList ID="cboPoStatus" TabIndex="12" runat="server" CssClass="txtbox">
                                                <asp:ListItem Value="-1">All</asp:ListItem>
                                                <asp:ListItem Value="0" Text="Open"></asp:ListItem>
                                                <asp:ListItem Value="1" Text="Completed"></asp:ListItem>
                                                <asp:ListItem Value="2" Text="Cancelled"></asp:ListItem>
                                                <asp:ListItem Value="3" Text="ShortClosed"></asp:ListItem>
                                            </asp:DropDownList>
                                        </td>
                                    </tr>

                                   

                                </table>
                            </td>
                            <!--right-->
                            <td width="450" valign="top">
                                <table width="450">
                                    
                                          <tr>
                                    <td class="lbl" width="140">
                                       PO Date From
                                    </td>
                                    <td width="180">
                                        <input id="txtDateFrom" runat="server" borderwidth="1px" maxlength="50" width="90px"
                                            class="txtbox_date" type="text" readonly="readOnly" tabindex="3">&nbsp;
                                        <BUTTON id="btndtfrm" type=reset  causesvalidation="false" class="btn"  tabindex="4" >
                                        
                                                ...</BUTTON>

                                    </td>
                                    <td class="lbl" width="140">
                                        To
                                    </td>
                                    <td width="180">
                                        <input id="txtDateTo" runat="server" borderwidth="1px" maxlength="50" width="90px"
                                            enabled="false" class="txtbox_date" type="text" readonly="readOnly" tabindex="5">&nbsp;
                                        <button id="btndtto" type="reset" causesvalidation="false" class="btn" tabindex="6">
                                                ...</button>
                                    </td>
                                </tr>

                                    <tr>
                                        <td height="4" colspan="4"></td>
                                    </tr>
                                    <tr>
                                        
                                        <td class="lbl" width="140">Due Date From
                                        </td>
                                        <td  width="150">
                                            <input name="text" type="text" class="txtbox_date" id="txtDueFrom" tabindex="8" maxlength="50"
                                                readonly="readOnly" width="90px" runat="server" borderwidth="1px" enabled="false" />&nbsp;
                                                <button id="btnDueFrom" type="reset" causesvalidation="false" class="btn" tabindex="9">
                                                ...</button>
   
                                        </td>

                                        <td class="lbl">To
                                        </td>
                                        <td>
                                          
                                                        <input id="txtDueTo" runat="server" borderwidth="1px" maxlength="50" width="90px"
                                                            enabled="false" class="txtbox_date" type="text" readonly="readOnly" tabindex="10" />&nbsp;
                                                        <button id="btnDueTo" type="reset" causesvalidation="false" class="btn" tabindex="11">
                                                            ...</button>
                                                      
                                        </td>
                                    </tr>
                                    <tr>
                                        <td height="3" colspan="4"></td>
                                    </tr>

                                      <tr>
                                
                                         <td class="lbl">
                                                Balance Qty
                                            </td>
                                            <td colspan="3" style="height: 25px">
                                               
                                            <asp:DropDownList runat="server" ID="cboBalQty" CssClass="txtbox" TabIndex="13" Width="130">
                                                    <asp:ListItem Value="0">All</asp:ListItem>
                                                    <asp:ListItem Value="1">>0</asp:ListItem>
                                                    <asp:ListItem Value="2">=0</asp:ListItem>
                                                </asp:DropDownList>
                                     
                                        
                                            </td>
                             
                                        </tr>

                                    <%-- <tr>
                                    <td class="lbl">
                                        Item
                                    </td>
                                    <td colspan="3">
                                        <usrctrl:SearchList ID="usrctrlItem" runat="server" MaxLength="50" UsrCtrlWidth="255"
                                            ListHeight="170" DelayTime="250" ItemSelectedJsFn="fnItemselected();" WebServiceName="SearchList"
                                            WebFunctionName="UsrctrlItemName" UsrCtrlListWidth="275" TabIndex="13"></usrctrl:SearchList>
                                    </td>
                                </tr>--%>
                                </table>
                            </td>
                        </tr>
                        <tr>
                            <td colspan="2">
                                <table border="0" cellpadding="0" cellspacing="0" width="120" align="center">
                                    <tr>
                                        <td>
                                            <asp:Button runat="server" ID="btnSearch" CssClass="btn" Text="Search" Width="55"
                                                TabIndex="17" OnClientClick="return fntxtVnoSelected();"></asp:Button>
                                        </td>
                                        <td>
                                            <asp:Button runat="server" ID="btnClear" CssClass="btn" Text="Clear" Width="55" TabIndex="18" OnClientClick="return  fnCustomizationWindowClear();"></asp:Button>
                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>

                     
                        <tr>
                            <td height="15" ></td>
                        </tr>
                      


                    </table>
                </asp:Panel>

            </td>
        </tr>
        <%-- <tr>
            <td height="15">
            </td>
        </tr>--%>
        <%-- <tr>
            <td>
                <table border="0" cellpadding="0" cellspacing="0" width="300" align="center" class="bor_table">
                    <tr>
                        <td height="10" colspan="2">
                        </td>
                        <td width="1" bgcolor="#3c7eae">
                        </td>
                        <td colspan="2">
                        </td>
                    </tr>
             <tr>
                        <td class="lbl">
                            Order By
                        </td>
                        <td>
                            <asp:DropDownList ID="cboOrderBy" runat="server" CssClass="txtbox" Width="75" TabIndex="15">
                                <asp:ListItem Text="No" Value="1"></asp:ListItem>
                                <asp:ListItem Text="Supplier" Value="2"></asp:ListItem>
                            </asp:DropDownList>
                        </td>
                        <td width="1" bgcolor="#3c7eae">
                        </td>
                        <td class="lbl">
                            Sort By
                        </td>
                        <td>
                            <asp:DropDownList ID="cboSortBy" runat="server" CssClass="txtbox" Width="75" TabIndex="16">
                                <asp:ListItem Text="Asc" Value="1"></asp:ListItem>
                                <asp:ListItem Text="Desc" Value="2"></asp:ListItem>
                            </asp:DropDownList>
                        </td>
                    </tr>
                    <tr>
                        <td height="10" colspan="2">
                        </td>
                        <td width="1" bgcolor="#3c7eae">
                        </td>
                        <td colspan="2">
                        </td>
                        <td>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>--%>
        <tr>
            <td height="15"></td>
        </tr>
    
        <tr>
            <td align="center">
                <asp:Label runat="server" ID="lblErrMsg" CssClass="error_msg"></asp:Label>
            </td>
        </tr>
        <tr>
            <td>
                <table border="0" cellpadding="0" cellspacing="0" width="780">
                    <tr>

                        <td>
                            <table>
                                <tbody>
                                    <tr>
                                        <td>
                                            <dxe:ASPxButton ID="btn_CustomizationWindow" runat="server" Text="Show Customization Window"
                                                TabIndex="15" AutoPostBack="false" UseSubmitBehavior="false" ClientInstanceName="POStatus">
                                                <ClientSideEvents Click="function (s,e){ fnCustomizationWindowbtnClick(s,e);}" />
                                            </dxe:ASPxButton>
                                        </td>
                                    </tr>
                                </tbody>
                            </table>
                        </td>
                    </tr>
                    <tr>
                        <td align="center">
                            <asp:UpdatePanel ID="upnlGrid" runat="server" UpdateMode="Conditional" ChildrenAsTriggers="false">
                                <ContentTemplate>

                                    <dxwgv:ASPxGridView ID="Grd_PurchaseOrderStatus" KeyFieldName="PurchaseOrderID" runat="server"
                                        Width="1100px" DataSourceID="Sql_DSPurchaseOrderStatus" ClientInstanceName="PurchaseOrderStatus">
                                        <Settings ShowFilterBar="Visible" ShowFilterRow="True" ShowFilterRowMenu="True" ShowFooter="True"
                                            ShowHeaderFilterButton="True" ShowGroupPanel="True" />
                                        <SettingsBehavior ColumnResizeMode="Control" />
                                        <SettingsDetail ShowDetailRow="True" AllowOnlyOneMasterRowExpanded="True" />
                                        <Columns>

                                           <%--  <dxwgv:GridViewDataTextColumn Caption="S.No" VisibleIndex="0" Width="50">
                                                <HeaderStyle HorizontalAlign="Center" />
                                                <CellStyle HorizontalAlign="Center">
                                                </CellStyle>
                                            </dxwgv:GridViewDataTextColumn>--%>

                                            <dxwgv:GridViewDataColumn Caption="PO.No" FieldName="PINo" Width="50" VisibleIndex="1">
                                                <HeaderStyle HorizontalAlign="Center" />
                                                <CellStyle HorizontalAlign="Center">
                                            </CellStyle>
                                            <DataItemTemplate>
                                                <a href='../Purchase/TN_Purchase_Order.aspx?id=<%# Eval("PurchaseOrderID")%> &amp;FA_VFlag=1'
                                                    target="bor_blank">
                                                    <%#Eval("PINo")%>
                                                </a>
                                            </DataItemTemplate>
                                            </dxwgv:GridViewDataColumn>
                                            <dxwgv:GridViewDataTextColumn Caption="PO Date" FieldName="Date" Width="100" Settings-AllowAutoFilter="False" Settings-AllowHeaderFilter="False" PropertiesTextEdit-DisplayFormatString="dd-MMM-yyyy" VisibleIndex="2">
                                                <HeaderStyle HorizontalAlign="Center" />
                                                <CellStyle HorizontalAlign="Center">
                                                </CellStyle>
                                            </dxwgv:GridViewDataTextColumn>
                                            <dxwgv:GridViewDataColumn Caption="Supplier" FieldName="Supplier" Width="200" VisibleIndex="3">
                                                <HeaderStyle HorizontalAlign="Center" />
                                                <CellStyle HorizontalAlign="Left">
                                                </CellStyle>
                                            </dxwgv:GridViewDataColumn>
                                            <dxwgv:GridViewDataColumn Caption="Total Qty" FieldName="TotalQuantity" Width="100" VisibleIndex="4">
                                                <HeaderStyle HorizontalAlign="Center" />
                                                <CellStyle HorizontalAlign="Right">
                                                </CellStyle>
                                            </dxwgv:GridViewDataColumn>
                                            <dxwgv:GridViewDataTextColumn Caption="Due Date" FieldName="DueDate" Width="100" Settings-AllowAutoFilter="False" Settings-AllowHeaderFilter="False" PropertiesTextEdit-DisplayFormatString="dd-MMM-yyyy" VisibleIndex="5">
                                                <HeaderStyle HorizontalAlign="Center" />
                                                <CellStyle HorizontalAlign="Center">
                                                </CellStyle>
                                            </dxwgv:GridViewDataTextColumn>

                                             <dxwgv:GridViewDataTextColumn Caption="Internal Ref" FieldName="InternalReference" Width="100" Settings-AllowAutoFilter="False" Settings-AllowHeaderFilter="False" PropertiesTextEdit-DisplayFormatString="dd-MMM-yyyy" VisibleIndex="6">
                                                 <HeaderStyle HorizontalAlign="Center" />
                                            <CellStyle HorizontalAlign="Center">
                                            </CellStyle>
                                                </dxwgv:GridViewDataTextColumn>

                                            <dxwgv:GridViewDataColumn Caption="Status" FieldName="PoStatus" Width="30" VisibleIndex="6">
                                                <HeaderStyle HorizontalAlign="Center" />

                                                <CellStyle HorizontalAlign="Left">
                                                </CellStyle>
                                            </dxwgv:GridViewDataColumn>
                                        </Columns>
                                        <Styles>
                                            <Header BackColor="#3C7FAF" Font-Bold="True" ForeColor="White">
                                            </Header>
                                            <AlternatingRow BackColor="#B1D6FA">
                                            </AlternatingRow>
                                            <Footer BackColor="#3C7FAF" ForeColor="White" HorizontalAlign="Right">
                                            </Footer>
                                        </Styles>
                                        <SettingsPager AlwaysShowPager="true" Position="Bottom" AllButton-Visible="True">
                                        </SettingsPager>
                                        <Templates>
                                            <DetailRow>
                                                <dxwgv:ASPxGridView ID="Grd_DetPurchaseOrderStatus" runat="server" Width="600" OnBeforePerformDataSelect="OnBef_DSPurchaseOrderStatus">
                                                    <Columns>
                                                        <dxwgv:GridViewDataColumn Caption="Part Number" FieldName="PartNumber" Width="100">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Left">
                                                            </CellStyle>
                                                        </dxwgv:GridViewDataColumn>
                                                        <dxwgv:GridViewDataDateColumn FieldName="ItemName" Caption="Item Name" Width="150">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Left">
                                                            </CellStyle>
                                                        </dxwgv:GridViewDataDateColumn>

                                                        <dxwgv:GridViewDataColumn FieldName="POQty" Caption="PO Qty" Width="100">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Right">
                                                            </CellStyle>
                                                        </dxwgv:GridViewDataColumn>
                                                        <dxwgv:GridViewDataColumn FieldName="RcvdQty" Caption="Rcvd Qty" Width="100">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Right">
                                                            </CellStyle>
                                                        </dxwgv:GridViewDataColumn>
                                                        <dxwgv:GridViewDataColumn FieldName="BalQty" Caption="Bal Qty" Width="100">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Right">
                                                            </CellStyle>
                                                        </dxwgv:GridViewDataColumn>

                                                    </Columns>
                                                    <SettingsPager Mode="ShowAllRecords">
                                                    </SettingsPager>
                                                    <Styles>
                                                        <Header BackColor="#3C7FAF" Font-Bold="True" ForeColor="White">
                                                        </Header>
                                                        <AlternatingRow BackColor="#B1D6FA">
                                                        </AlternatingRow>
                                                    </Styles>
                                                    <SettingsBehavior ColumnResizeMode="Control" />
                                                    <Settings
                                                        ShowFooter="False" />
                                                    <SettingsPager AllButton-Visible="true" AlwaysShowPager="False">
                                                    </SettingsPager>
                                                    <%-- <TotalSummary>
                                                <dxwgv:ASPxSummaryItem FieldName="BalAmount" SummaryType="Sum">
                                                </dxwgv:ASPxSummaryItem>
                                            </TotalSummary>--%>
                                                    <Styles>
                                                        <Footer Font-Bold="true">
                                                        </Footer>
                                                    </Styles>
                                                    <SettingsBehavior AllowSort="false" />

                                                </dxwgv:ASPxGridView>
                                            </DetailRow>

                                        </Templates>
                                        <settingscustomizationwindow enabled="True" />
                                        <ClientSideEvents CustomizationWindowCloseUp="PurchaseOrderStatus_CustomizationWindowCloseUp" />
                                    </dxwgv:ASPxGridView>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:SqlDataSource runat="server" ID="Sql_DSPurchaseOrderStatus" SelectCommandType="StoredProcedure"
                                SelectCommand="RP_00173_S_PurchaseOrderStatus_Devexp" CancelSelectOnNullParameter="false"
                                ConnectionString="<%$appSettings:ConnectionInfo %>" ProviderName="System.Data.OleDb">
                                <SelectParameters>
                                    <asp:Parameter Name="PONoFrom" DbType="int16" />
                                    <asp:Parameter Name="PONoTo" DbType="int16" />
                                    <asp:Parameter Name="FromDate" DbType="DateTime" />
                                    <asp:Parameter Name="ToDate" DbType="DateTime" />
                                    <asp:Parameter Name="Supplier" DbType="String" />

                                    <asp:Parameter Name="DueFrom" DbType="DateTime" />
                                    <asp:Parameter Name="DueTo" DbType="DateTime" />
                                    <asp:SessionParameter Name="BranchID" DbType="int16" />
                                    <asp:SessionParameter Name="FYear" DbType="int64" />
                                    <asp:Parameter Name="PoStatus" DbType="int16" />
                                    <asp:Parameter Name="BalQty" DbType="int16" />  

                                </SelectParameters>
                            </asp:SqlDataSource>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:SqlDataSource ID="Sql_DSDetPurchaseOrderStatus" runat="server" SelectCommand="RP_00173_S_PurchaseOrderStatusDetail_Devexp"
                                SelectCommandType="StoredProcedure" ConnectionString="<%$appSettings:ConnectionInfo %>"
                                ProviderName="System.Data.OleDb" CancelSelectOnNullParameter="false">
                                <SelectParameters>
                                    <asp:Parameter Name="PurchaseOrderID" DbType="int16" />
                                    <asp:Parameter Name="BalQty" DbType="int16" />
                                    <%-- <asp:Parameter Name="PartNumber" DbType="String" />
                                    <asp:Parameter Name="ItemName" DbType="String" />
                                    <asp:Parameter Name="BalQty" DbType="int16" />--%>
                                </SelectParameters>
                            </asp:SqlDataSource>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>

        <%-- <tr>
            <td height="20" colspan="4">
            </td>
        </tr>--%>
        <tr>
            <td colspan="4">
                <table cellspacing="0" cellpadding="0" border="0" align="center" width="100%">
                    <tr>
                        <td>
                            <dxwgv:ASPxGridViewExporter ID="gvexport_PurchaseOrderStatus" GridViewID="Grd_PurchaseOrderStatus"
                                runat="server">
                            </dxwgv:ASPxGridViewExporter>
                        </td>
                    </tr>
                    <tr>
                        <td height="10"></td>
                    </tr>
                    <tr>
                        <td colspan="4">
                            <table cellspacing="0" cellpadding="0" border="0" align="center" width="100%">
                                <tr>
                                    <td class="lbl">
                                        <asp:Label ID="lblEMode" runat="server" Width="80" Text="Export Mode"></asp:Label>
                                    </td>
                                    <td>
                                        <asp:DropDownList ID="cboEMode" runat="server" Width="116px">

                                            <asp:ListItem Value="1">Master</asp:ListItem>
                                            <asp:ListItem Value="2">Master &amp; Detail</asp:ListItem>
                                        </asp:DropDownList>
                                    </td>
                                    <td class="lbl">
                                        <asp:Label ID="lblEType" runat="server" Width="80" Text="Export Type"></asp:Label>
                                    </td>
                                    <td>
                                        <asp:DropDownList ID="cboExport" runat="server" Width="125" CssClass="txtbox">
                                            <asp:ListItem Text="Select" Value="-1"></asp:ListItem>
                                            <asp:ListItem Text="Csv" Value="1"></asp:ListItem>
                                            <asp:ListItem Text="Pdf" Value="2" Selected="True"></asp:ListItem>
                                            <asp:ListItem Text="Xls" Value="3"></asp:ListItem>
                                            <asp:ListItem Text="Rtf" Value="4"></asp:ListItem>
                                        </asp:DropDownList>
                                        <asp:Button ID="btn_Export" TabIndex="8" runat="server" CssClass="btn" Text="Export" OnClientClick="return fnexporttype()"></asp:Button>
                                    </td>
                                </tr>

                            </table>
                        </td>

                    </tr>
                    <tr>
                        <td height="15"></td>
                    </tr>
                </table>
            </td>
        </tr>
    </table>



    <%-- </ContentTemplate>
    </asp:UpdatePanel>--%>
    <br />
</asp:Content>

