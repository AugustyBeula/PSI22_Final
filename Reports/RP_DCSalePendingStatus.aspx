<%@ Page Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false"
    CodeFile="RP_DCSalePendingStatus.aspx.vb" Inherits="Reports_RP_DCSalePendingStatus"
    Title="DCSalePendingStatusReport" %>
    <%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dxwgv" %>


<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dxe" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <script language='javascript' src="../js/RP_Date_RequestHandler.js" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar.js" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar-en.js" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar-setup.js" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar1.js" type="text/javascript"></script>

    <script language='javascript' src="../js/RP_DateCompare.js" type="text/javascript"></script>

    <script language='javascript' src="../js/ideavalidation.js" type="text/javascript"></script>

    <script language='javascript' src="../js/RP_DcSalesPendingStatus.js?ver=1.1" type="text/javascript"></script>

    <script type="text/javascript">
   function RequestHandlerload()
  {
  
  }
function fnGeneral()
  {
  
  } 
    </script>

    <asp:HiddenField ID="hidFinStartDate" runat="server" />
    <asp:HiddenField ID="hidFinEndDate" runat="server" />
    <asp:HiddenField ID="hidCurDate" runat="server" />
    </br>
    <asp:Panel ID="Panel1" runat="server" >
        <table align="center" bgcolor="#EBF3FB" cellspacing="0" cellpadding="0"  class="bor_table" BackColor="#EBF3FB"  >
            <tr>
                <td class="head" align="center">
                    DC Sale Pending Status Report
                </td>
            </tr>
            <tr>
                <td height="20">
                </td>
            </tr>
            <tr>
                <td>
                    <asp:Panel ID="PnlDateFilter" runat="server">
                        <table cellspacing="0" cellpadding="0" align="center">
                            <tr>
                                <td class="lbl">
                                    As On Date
                                </td>
                                <td>
                                    <input id="txtDate" runat="server" class="txtbox_date" enabled="false" maxlength="50"
                                        borderwidth="1px" type="text" readonly="readOnly" tabindex="1" />&nbsp;
                                    <button id="btndtfrm" type="reset" causesvalidation="false" class="btn" tabindex="2">
                                        ...</button>
                                </td>
                            </tr>
                            <tr>
                                <td height="20">
                                </td>
                            </tr>
                            <tr align="center">
                                <td colspan="4">
                                    <asp:Button ID="btnSearch" CssClass="btn" runat="server" Text="Search"></asp:Button>
                                    <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="btn" />
                                </td>
                            </tr>
                        </table>
                    </asp:Panel>
                </td>
            </tr>
            <tr>
                <td>
                    <dxe:ASPxButton ID="buttonToggleCustomWindow" runat="server" ClientInstanceName="btnToggleCustomWindow"
                        Text="Show Customization Window" AutoPostBack="false">
                        <ClientSideEvents Click="function(s,e) {OnBtnToggleCustomWindowClick(s,e);}" />
                    </dxe:ASPxButton>
                </td>
            </tr>
            <tr>
                <td>
                    <dxwgv:ASPxGridView ID="grdv_DCSalePending" runat="server" KeyFieldName="DcSaleID"
                        ClientInstanceName="grdv_DCSalePending" Width="1500px" Settings-ShowHeaderFilterButton="true">
                        <Settings ShowFooter="True" ShowFilterRow="True" ShowFilterBar="Visible" ShowFilterRowMenu="True"
                            ShowGroupPanel="true" />
                           <SettingsPager AllButton-Visible="true" Mode="ShowPager" ></SettingsPager>
                        <ClientSideEvents CustomizationWindowCloseUp="function(s,e) {OnCustomizationWindowCloseUp(s,e);}" />
                        <SettingsCustomizationWindow Enabled="true" />
                        <SettingsDetail AllowOnlyOneMasterRowExpanded="true" ExportMode="All" ShowDetailRow="true" />
                        <Columns>
                            <%--                        <dxwgv:GridViewDataColumn Visible="false" FieldName="DcSaleID" VisibleIndex="0" />--%>
                            <dxwgv:GridViewDataColumn Caption="S.No" FieldName="SNo" VisibleIndex="0" Settings-AllowAutoFilter="False" Settings-AllowSort="False">
                             <HeaderStyle HorizontalAlign="Center" />
                                                <CellStyle HorizontalAlign="Center">
                                                </CellStyle>
                            </dxwgv:GridViewDataColumn>
                            <dxwgv:GridViewDataColumn Width="50px" FieldName="SDNo" Caption="SD No" VisibleIndex="1" >
                             <HeaderStyle HorizontalAlign="Center" />
                                                <CellStyle HorizontalAlign="Center">
                                                </CellStyle>
                            </dxwgv:GridViewDataColumn>
                            
                            <dxwgv:GridViewDataColumn Width="100px" FieldName="Date" Caption="Date" VisibleIndex="2">
                            <Settings AllowAutoFilter="False" />
                             <HeaderStyle HorizontalAlign="Center" />
                                                <CellStyle HorizontalAlign="Left">
                                                </CellStyle>
                            </dxwgv:GridViewDataColumn>
                            <dxwgv:GridViewDataColumn FieldName="Branch" VisibleIndex="4" Caption="Branch" >
                             <HeaderStyle HorizontalAlign="Center" />
                                                <CellStyle HorizontalAlign="Left">
                                                </CellStyle>
                            </dxwgv:GridViewDataColumn>
                            <dxwgv:GridViewDataColumn Width="300px" FieldName="CustName" VisibleIndex="5" Caption="Customer" >
                             <HeaderStyle HorizontalAlign="Center" />
                                                <CellStyle HorizontalAlign="Left">
                                                </CellStyle>
                            </dxwgv:GridViewDataColumn>
                            <dxwgv:GridViewDataColumn FieldName="StockPoint" Width="100px" VisibleIndex="6" Caption="Stock Point" >
                             <HeaderStyle HorizontalAlign="Center" />
                                                <CellStyle HorizontalAlign="Left">
                                                </CellStyle>
                            </dxwgv:GridViewDataColumn>
                            <dxwgv:GridViewDataColumn Width="100px" FieldName="Against" VisibleIndex="7" Caption="Against" >
                             <HeaderStyle HorizontalAlign="Center" />
                                                <CellStyle HorizontalAlign="Left">
                                                </CellStyle>
                            </dxwgv:GridViewDataColumn>
                            <dxwgv:GridViewDataColumn Width="100px" FieldName="Reference" VisibleIndex="8" Caption="Reference">
                             <HeaderStyle HorizontalAlign="Center" />
                                                <CellStyle HorizontalAlign="Left">
                                                </CellStyle>
                            </dxwgv:GridViewDataColumn>
                            <dxwgv:GridViewDataColumn FieldName="Remarks" VisibleIndex="9" Width="500px" Caption="Remarks" >
                             <HeaderStyle HorizontalAlign="Center" />
                                                <CellStyle HorizontalAlign="Left">
                                                </CellStyle>
                            </dxwgv:GridViewDataColumn>
                          
                        </Columns>
                        
                        <Templates>
                        
                            <DetailRow>
                           <dxwgv:ASPxPageControl ID="PR_Detail" runat="server" EnableCallBacks="false">
                           <TabPages>
                           <dxwgv:TabPage Text=" Item Details" Visible="true">
                            <ContentCollection>
                            <dxwgv:ContentControl>
                                <dxwgv:ASPxGridView ID="grdv_DCSaleDetailPendingStatus" runat="server" KeyFieldName="SoNo"
                                    DataSourceID="SQL_DCSaleDetailPendingStatus" OnBeforePerformDataSelect="DCSaleDetailPendingStatus"
                                    OnCustomColumnDisplayText="grdvDetail_DCSalePending_CustomColumnDisplayText"
                                    SettingsBehavior-AllowSort="false" Settings-ShowHeaderFilterButton="false">
                                   <SettingsPager Mode="ShowAllRecords" ></SettingsPager>
                                    <Styles>
                                        <Header BackColor="#3c7eae" Font-Bold="True" ForeColor="White">
                                        </Header>
                                        <AlternatingRow BackColor="#B1D6FA">
                                        </AlternatingRow>
                                        <Cell Wrap="True">
                                        </Cell>
                                        <Footer BackColor="#3c7eae" ForeColor="White" HorizontalAlign="Right">
                                        </Footer>
                                    </Styles>
                                    <Columns>
                                        <dxwgv:GridViewDataColumn Caption="S.No" Width="50px" FieldName="SNo" VisibleIndex="0">
                                        <HeaderStyle HorizontalAlign="Center" />
                                                <CellStyle HorizontalAlign="Center">
                                                </CellStyle>
                                        </dxwgv:GridViewDataColumn>
                                        <dxwgv:GridViewDataColumn Width="50px" FieldName="SoNo" VisibleIndex="0" Caption="So No" >
                                         <HeaderStyle HorizontalAlign="Center" />
                                                <CellStyle HorizontalAlign="Center">
                                                </CellStyle>
                                        </dxwgv:GridViewDataColumn>
                                        <dxwgv:GridViewDataColumn Width="175px" FieldName="PartNumber" VisibleIndex="1" Caption="Part Number" >
                                         <HeaderStyle HorizontalAlign="Center" />
                                                <CellStyle HorizontalAlign="Left">
                                                </CellStyle>
                                        </dxwgv:GridViewDataColumn>
                                        <dxwgv:GridViewDataColumn Width="300px" FieldName="ItemName" VisibleIndex="2" Caption="Item" >
                                         <HeaderStyle HorizontalAlign="Center" />
                                                <CellStyle HorizontalAlign="Left">
                                                </CellStyle>
                                        </dxwgv:GridViewDataColumn>
                                        <dxwgv:GridViewDataColumn Width="75px" FieldName="SaleRate" VisibleIndex="6" Caption="Sale Rate" >
                                         <HeaderStyle HorizontalAlign="Center" />
                                                <CellStyle HorizontalAlign="Right">
                                                </CellStyle>
                                        </dxwgv:GridViewDataColumn>
                                        <dxwgv:GridViewDataColumn Width="75px" FieldName="Quantity" VisibleIndex="7" Caption="Quanity">
                                         <HeaderStyle HorizontalAlign="Center" />
                                                <CellStyle HorizontalAlign="Right">
                                                </CellStyle>
                                        </dxwgv:GridViewDataColumn>
                                        <dxwgv:GridViewDataColumn Width="120px" FieldName="Amount" VisibleIndex="8" Caption="Amount" >
                                         <HeaderStyle HorizontalAlign="Center" />
                                                <CellStyle HorizontalAlign="Right">
                                                </CellStyle>
                                        </dxwgv:GridViewDataColumn>
                                        <dxwgv:GridViewDataColumn Width="100px" FieldName="ReturnedQty" VisibleIndex="9" Caption="Returned Qty" >
                                         <HeaderStyle HorizontalAlign="Center" />
                                                <CellStyle HorizontalAlign="Right">
                                                </CellStyle>
                                        </dxwgv:GridViewDataColumn>
                                        <dxwgv:GridViewDataColumn Width="75px" FieldName="BilledQty" VisibleIndex="10" Caption="Billed Qty" >
                                         <HeaderStyle HorizontalAlign="Center" />
                                                <CellStyle HorizontalAlign="Right">
                                                </CellStyle>
                                        </dxwgv:GridViewDataColumn>
                                        <dxwgv:GridViewDataColumn Width="75px" FieldName="BalQty" VisibleIndex="11" Caption="Bal Qty" >
                                         <HeaderStyle HorizontalAlign="Center" />
                                                <CellStyle HorizontalAlign="Right">
                                                </CellStyle>
                                        </dxwgv:GridViewDataColumn>
                                    </Columns>
                                    <SettingsBehavior ColumnResizeMode="Control" />
                                 </dxwgv:ASPxGridView>
                              </dxwgv:ContentControl>
                                                            </ContentCollection>
                                                        </dxwgv:TabPage>
                                </TabPages>
                                </dxwgv:ASPxPageControl>
                                
                            </DetailRow>
                        </Templates>
                        <Styles>
                            <Header BackColor="#3c7eae" Font-Bold="True" ForeColor="White">
                            </Header>
                            <AlternatingRow BackColor="#B1D6FA">
                            </AlternatingRow>
                            <Cell Wrap="True">
                            </Cell>
                            <Footer BackColor="#3c7eae" ForeColor="White" HorizontalAlign="Right">
                            </Footer>
                        </Styles>
                 
                    </dxwgv:ASPxGridView>
                   
                </td>
            </tr>
            <tr>
            <td>
            <table bgcolor="#EBF3FB">
        <tr bgcolor="EBF3FB">
            <td>
                <asp:Label ID="lblExport" runat="server" Text="Export Mode"></asp:Label>
            </td>
            <td>
                <asp:DropDownList ID="ddlMode" runat="server" Width="116px">
                    <asp:ListItem Value="0">Master</asp:ListItem>
                    <asp:ListItem Value="1">Master &amp; Detail</asp:ListItem>
                </asp:DropDownList>
            </td>
            <td>
                <asp:Label ID="lblExportType" runat="server" Text="Export Type"></asp:Label>
            </td>
            <td>
                <asp:DropDownList ID="ddlType" runat="server" Width="113px">
                    <asp:ListItem Value="0">Pdf</asp:ListItem>
                    <asp:ListItem Value="1">Xls</asp:ListItem>
                    <asp:ListItem Value="2">Csv</asp:ListItem>
                    <asp:ListItem Value="3">Rtf</asp:ListItem>
                </asp:DropDownList>
            </td>
            <td>
            </td>
            <td>
                <asp:Button ID="btnExport" runat="server" Text="Export" CssClass="btn" />
            </td>
    </table>
            </td>
            </tr>
        </table>
        <table>
            <tr>
                <td align="center" colspan="3">
                    <asp:Label ID="lblerrmsg" runat="server" CssClass="error_msg"></asp:Label>
                </td>
            </tr>
        </table>
    </asp:Panel>
    <asp:SqlDataSource ID="SQL_DCSalePending" runat="server" ConnectionString="<%$appSettings:ConnectionInfo %>"
        ProviderName="System.Data.OleDb" SelectCommand="USP_020001_S_DCSalePendingStatus"
        SelectCommandType="storedProcedure" DataSourceMode="dataset">
        <SelectParameters>
            <asp:Parameter Name="BranchID" DbType="int32" />
            <asp:Parameter Name="FYear" DbType="Int32" />
            <asp:Parameter Name="ExecutiveID" DbType="Int32" />
            <asp:Parameter Name="AsOndate" DbType="DateTime" />
        </SelectParameters>
    </asp:SqlDataSource>
    <asp:SqlDataSource ID="SQL_DCSaleDetailPendingStatus" runat="server" ConnectionString="<%$appSettings:ConnectionInfo %>"
        ProviderName="System.Data.OleDb" SelectCommand="USP_020002_S_DCSaleDetailPendingStatus"
        SelectCommandType="StoredProcedure" DataSourceMode="DataSet">
        <SelectParameters>
            <asp:Parameter Name="DcSaleID" DbType="int32" />
        </SelectParameters>
    </asp:SqlDataSource>
    
    <dxwgv:ASPxGridViewExporter ID="GridExport" MaxColumnWidth="200" TopMargin="19" LeftMargin="19" RightMargin="19" BottomMargin="19" runat="server">
     <PageHeader>
                                        <Font Size="Smaller"></Font>
                                    </PageHeader>
                                    <PageFooter>
                                        <Font Size="Smaller"></Font>
                                    </PageFooter>
    </dxwgv:ASPxGridViewExporter>
  
</asp:Content>

