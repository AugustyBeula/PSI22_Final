<%@ Page Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false"
    CodeFile="RP_VATAnnexureIA.aspx.vb" Inherits="Reports_ComodityCodeReport" Title="Untitled Page" %>

<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dxtc" %>
<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dxwgv" %>

<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dxe" %>
<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dxw" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <br />

    <script type="text/javascript" language="javascript" src="../js/RP_Date_RequestHandler.js"></script>

    <script language='javascript' src="../js/RP_Date_RequestHandler.js" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar.js" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar-en.js" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar-setup.js" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar1.js" type="text/javascript"></script>

    <script language='javascript' src="../js/RP_DateCompare.js" type="text/javascript"></script>

    <script language='javascript' src="../js/ideavalidation.js" type="text/javascript"></script>

    <script language='javascript' src="../js/RP_VAT_ Annexure_IA.js" type="text/javascript"></script>

    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
    <table border="0" cellpadding="0" cellspacing="0" width="1000" align="center" class="bor_table">
        <tr>
            <td class="head">
                VAT Annexure - IA
            </td>
        </tr>
        <tr>
            <td height="20">
                <asp:HiddenField ID="hidSuppName" runat="server" />
                <asp:HiddenField ID="hidSuppID" runat="server" />
                <asp:HiddenField ID="hidCurrDt" runat="server" />
                <asp:HiddenField ID="hidFinStartDate" runat="server" />
                <asp:HiddenField ID="hidFinEndDate" runat="server" />
                <asp:HiddenField ID="hidDefaultEndDate" runat="server" />
                <asp:HiddenField ID="hidClear" runat="server" />
                <asp:HiddenField ID="hidFromDate" runat="server" />
                <asp:HiddenField ID="hidToDate" runat="server" />
            </td>
        </tr>
        <tr>
            <td align="center">
                <table border="0" cellpadding="0" cellspacing="0" width="400">
                    <tr>
                        <td class="lbl" width="100">
                            Date From
                        </td>
                        <td width="160" align="left">
                            <input id="txtDateFrom" runat="server" class="txtbox_date" enabled="false" width="81px"
                                maxlength="50" borderwidth="1px" type="text" readonly="readOnly" tabindex="1" />&nbsp;
                            <button id="btndtfrm" value="..." type="reset" causesvalidation="false" class="btn"
                                tabindex="2">
                                ...</button>
                        </td>
                        <td class="lbl" width="20">
                            To
                        </td>
                        <td width="160">
                            <input id="txtDateTo" runat="server" borderwidth="1px" maxlength="50" width="81px"
                                enabled="false" class="txtbox_date" type="text" readonly="readOnly" tabindex="3">&nbsp;
                            <button class="btn" id="btnreqdt" type="reset" value="..." causesvalidation="false"
                                tabindex="4">
                                ...</button>
                        </td>
                    </tr>
                    <tr>
                        <td height="5" colspan="4">
                        </td>
                    </tr>
                    <tr>
                        <td class="lbl" width="100">
                            Tax Area
                        </td>
                        <td colspan="3" width="300" align="left">
                            <asp:DropDownList ID="cboTaxArea" runat="server" CssClass="txtbox" Width="275" TabIndex="5"
                                Height="20">
                            </asp:DropDownList>
                        </td>
                    </tr>
                    <tr>
                        <td height="5" colspan="4">
                        </td>
                    </tr>
                    <tr>
                        <td class="lbl" width="100">
                            Branch
                        </td>
                        <td colspan="3" width="300" align="left">
                            <asp:DropDownList ID="cboBranch" runat="server" CssClass="txtbox" Width="275" TabIndex="5"
                                Height="20">
                            </asp:DropDownList>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td height="15">
            </td>
        </tr>
        <tr>
            <td>
                <table border="0" cellpadding="0" cellspacing="0" width="120" align="center">
                    <tr>
                        <td>
                            <asp:Button ID="btnSearch" CssClass="btn" runat="server" Text="Search" OnClientClick="return btnSearch_Click();"
                                Width="55" TabIndex="7"></asp:Button>
                        </td>
                        <td>
                            <asp:Button runat="server" CssClass="btn" ID="btnClear" Text="Clear"  UseSubmitBehavior="False" 
                                Width="55" TabIndex="8"></asp:Button>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td height="15">
            </td>
        </tr>
        <tr>
            <td>
                <asp:UpdatePanel ID="UplComodity" runat="server" UpdateMode="Conditional" ChildrenAsTriggers="false">
                    <ContentTemplate>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </td>
        </tr>
        <tr>
            <td>
                <table border="0" cellpadding="0" cellspacing="0" width="853">
                    <tr>
                        <td>
                            <asp:UpdatePanel ID="UplGrid" runat="server" UpdateMode="Conditional" >
                                <ContentTemplate>
                                    <asp:Panel runat="server" ID="pnlGvw" Width="1100" Style="padding-left: 10px; padding-right: 10px;"
                                        ScrollBars="Horizontal" >
                                
                                        <dxwgv:ASPxGridView ID="gvwComodity" runat="server" KeyFieldName="ID" AutoGenerateColumns="false"
                                            SettingsPager-PageSize="10" Width="2200" >
                                            <Columns>
                                                <dxwgv:GridViewDataTextColumn Caption="S.No" VisibleIndex="0" Width="30" UnboundType="String">
                                                </dxwgv:GridViewDataTextColumn>
                                                <%-- <dxwgv:GridViewDataColumn FieldName="serial_no" Caption="S.no" VisibleIndex="0" Width="30">
       <HeaderStyle HorizontalAlign="Center" />
       <CellStyle HorizontalAlign="Left"></CellStyle>      
       </dxwgv:GridViewDataColumn>--%>
                                                <dxwgv:GridViewDataColumn FieldName="Name_of_seller" Caption="Name_of_seller" VisibleIndex="1"    
                                                    Width="110">
                                                    <HeaderStyle HorizontalAlign="Center" />
                                                    <CellStyle HorizontalAlign="Left">
                                                    </CellStyle>
                                                </dxwgv:GridViewDataColumn>
                                                <dxwgv:GridViewDataColumn FieldName="Supllier Address" Caption="Address_of_seller"
                                                    VisibleIndex="2" Width="110">
                                                    <HeaderStyle HorizontalAlign="Center" />
                                                    <CellStyle HorizontalAlign="Left">
                                                    </CellStyle>
                                                </dxwgv:GridViewDataColumn>
                                                <dxwgv:GridViewDataColumn FieldName="Seller_TIN" Caption="Seller_TIN" VisibleIndex="3"
                                                    Width="60">
                                                    <HeaderStyle HorizontalAlign="Center" />
                                                    <CellStyle HorizontalAlign="Left">
                                                    </CellStyle>
                                                </dxwgv:GridViewDataColumn>
                                                <dxwgv:GridViewDataColumn FieldName="Commoditity_co" Caption="Commoditity_code" VisibleIndex="4"
                                                    Width="85">
                                                    <HeaderStyle HorizontalAlign="Center" />
                                                    <CellStyle HorizontalAlign="Left">
                                                    </CellStyle>
                                                </dxwgv:GridViewDataColumn>
                                                <dxwgv:GridViewDataColumn FieldName="Invoice_No" Caption="Invoice_No" VisibleIndex="5"
                                                    Width="80">
                                                    <HeaderStyle HorizontalAlign="Center" />
                                                    <CellStyle HorizontalAlign="Left">
                                                    </CellStyle>
                                                </dxwgv:GridViewDataColumn>
                                                <dxwgv:GridViewDataColumn FieldName="Invoice_Date" Caption="Invoice_Date" VisibleIndex="6"
                                                    Width="90" Settings-AllowAutoFilter="False" >
                                                    <HeaderStyle HorizontalAlign="Center" />
                                                    <CellStyle HorizontalAlign="Left">
                                                    </CellStyle>
                                                </dxwgv:GridViewDataColumn>
                                                <dxwgv:GridViewDataColumn FieldName="PurchaseOrder_No" Caption="PurchaseOrder_No"
                                                    VisibleIndex="7" Width="90">
                                                    <HeaderStyle HorizontalAlign="Center" />
                                                    <CellStyle HorizontalAlign="Left">
                                                    </CellStyle>
                                                </dxwgv:GridViewDataColumn>
                                                <dxwgv:GridViewDataColumn FieldName="PurchaseOrder_Date" Caption="PurchaseOrder_Date"
                                                    VisibleIndex="8" Width="100" Settings-AllowAutoFilter="False">
                                                    <HeaderStyle HorizontalAlign="Center" />
                                                    <CellStyle HorizontalAlign="Left">
                                                    </CellStyle>
                                                </dxwgv:GridViewDataColumn>
                                                <dxwgv:GridViewDataColumn FieldName="Purchase_Value" Caption="Purchase_Value" VisibleIndex="9"
                                                    Width="90">
                                                    <HeaderStyle HorizontalAlign="Center" />
                                                    <CellStyle HorizontalAlign="right">
                                                    </CellStyle>
                                                </dxwgv:GridViewDataColumn>
                                                <dxwgv:GridViewDataColumn FieldName="Tax_Rate" Caption="Tax_rate" VisibleIndex="10"
                                                    Width="80">
                                                    <HeaderStyle HorizontalAlign="Center" />
                                                    <CellStyle HorizontalAlign="right">
                                                    </CellStyle>
                                                </dxwgv:GridViewDataColumn>
                                                <dxwgv:GridViewDataColumn FieldName="VAT_CST_paid" Caption="VAT_CST_paid" VisibleIndex="11"
                                                    Width="90">
                                                    <HeaderStyle HorizontalAlign="Center" />
                                                    <CellStyle HorizontalAlign="right">
                                                    </CellStyle>
                                                </dxwgv:GridViewDataColumn>
                                                <dxwgv:GridViewDataColumn FieldName="Category" Caption="Category" VisibleIndex="12"
                                                    Width="60">
                                                    <HeaderStyle HorizontalAlign="Center" />
                                                    <CellStyle HorizontalAlign="Left">
                                                    </CellStyle>
                                                </dxwgv:GridViewDataColumn>
                                                <dxwgv:GridViewDataColumn FieldName="Quantity" Caption="Quantity" VisibleIndex="13"
                                                    Width="60">
                                                    <HeaderStyle HorizontalAlign="Center" />
                                                    <CellStyle HorizontalAlign="right">
                                                    </CellStyle>
                                                </dxwgv:GridViewDataColumn>
                                                <dxwgv:GridViewDataColumn FieldName="Unit" Caption="Unit" VisibleIndex="14" Width="50">
                                                    <HeaderStyle HorizontalAlign="Center" />
                                                    <CellStyle HorizontalAlign="Left">
                                                    </CellStyle>
                                                </dxwgv:GridViewDataColumn>
                                                <dxwgv:GridViewDataColumn FieldName="Dispatched_Place" Caption="Dispatched_Place"
                                                    VisibleIndex="15" Width="90">
                                                    <HeaderStyle HorizontalAlign="Center" />
                                                    <CellStyle HorizontalAlign="Left">
                                                    </CellStyle>
                                                </dxwgv:GridViewDataColumn>
                                                <dxwgv:GridViewDataColumn FieldName="lorry_receipt" Caption="lorry_receipt" VisibleIndex="16"
                                                    Width="70">
                                                    <HeaderStyle HorizontalAlign="Center" />
                                                    <CellStyle HorizontalAlign="Left">
                                                    </CellStyle>
                                                </dxwgv:GridViewDataColumn>
                                                <dxwgv:GridViewDataColumn FieldName="Delivery_Date" Caption="Delivery_Date" VisibleIndex="17"
                                                    Width="70" Settings-AllowAutoFilter="False">
                                                    <HeaderStyle HorizontalAlign="Center" />
                                                    <CellStyle HorizontalAlign="Left">
                                                    </CellStyle>
                                                </dxwgv:GridViewDataColumn>
                                                <dxwgv:GridViewDataColumn FieldName="Desc_Of_Goods" Caption="Desc_Of_Goods" VisibleIndex="17"
                                                    Width="73">
                                                    <HeaderStyle HorizontalAlign="Center" />
                                                    <CellStyle HorizontalAlign="Left">
                                                    </CellStyle>
                                                </dxwgv:GridViewDataColumn>
                                            </Columns>
                                            <Settings ShowFooter="True" ShowFilterRow="True" ShowFilterBar="Visible" ShowFilterRowMenu="True" 
                                                ShowGroupPanel="True" ShowHeaderFilterButton="True" />
                                            <SettingsBehavior ColumnResizeMode="Control"  />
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
            <td height="15">
            </td>
        </tr>
        <tr>
            <td>
                <table cellspacing="0" cellpadding="0" border="0" align="center" width="300">
                    <tr>
                        <td>
                            <dxwgv:ASPxGridViewExporter ID="gweComodity" GridViewID="gvwComodity" MaxColumnWidth="100"
                                runat="server">
                            </dxwgv:ASPxGridViewExporter>
                        </td>
                    </tr>
                    <tr>
                        <td height="10">
                        </td>
                    </tr>
                    <tr>
                        <td class="lbl" width="80">
                            <asp:Label ID="lblEType" runat="server" Text="Export Type"></asp:Label>
                        </td>
                        <td width="100">
                            <asp:DropDownList ID="cboExport" runat="server" CssClass="txtbox" Width="90" Height="20">
                                <asp:ListItem Text="Select" Value="-1"></asp:ListItem>
                                <asp:ListItem Text="Csv" Value="1"></asp:ListItem>
                                <asp:ListItem Text="Pdf" Value="2"></asp:ListItem>
                                <asp:ListItem Text="Xls" Value="3"></asp:ListItem>
                                <asp:ListItem Text="Rtf" Value="4"></asp:ListItem>
                            </asp:DropDownList>
                        </td>
                        <td width="120">
                            <asp:Button runat="server" ID="btn_Export" CssClass="btn" Text="Export" TabIndex="8">
                            </asp:Button>
                        </td>
                    </tr>
                    <tr>
                        <td height="15">
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td height="15">
            </td>
        </tr>
        <tr>
            <td align="center">
                <asp:Label runat="server" ID="lblErrMsg" CssClass="error_msg"></asp:Label>
            </td>
        </tr>
    </table>
    <asp:SqlDataSource ID="MasterDataSource" runat="server" ConnectionString="<%$ appSettings:ConnectionInfo %>"
        ProviderName="System.Data.OleDb" SelectCommand="RP_01234_PurchaseRec_PurchaseBill"
        SelectCommandType="StoredProcedure">
        <SelectParameters>
            <asp:SessionParameter Name="BranchID" DbType="int32" DefaultValue="" />
            <asp:SessionParameter Name="FinYear" DbType="int32" DefaultValue="" />
            <asp:SessionParameter Name="FromDt" DbType="date" DefaultValue="" />
            <asp:SessionParameter Name="ToDt" DbType="date" DefaultValue="" />
            <asp:SessionParameter Name="TaxAreaID" DbType="int32" DefaultValue="" />
        </SelectParameters>
    </asp:SqlDataSource>
    <br />
</asp:Content>
