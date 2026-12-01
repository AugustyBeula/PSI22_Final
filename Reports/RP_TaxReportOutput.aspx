<%@ Page Title="" Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false"
    CodeFile="RP_TaxReportOutput.aspx.vb" Inherits="RP_TaxReportOutput" %>  

<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dxwgv" %>

<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dxe" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <br />

    <script language="javascript" type="text/javascript" src="../js/RP_Date_RequestHandler.js"></script>

    <script language="javascript" type="text/javascript" src="../js/Grid_TaxReportOutput.js"></script>

    <script language='javascript' src="../js/calendar.js" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar-en.js" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar-setup.js" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar1.js" type="text/javascript"></script>

    <asp:ScriptManager ID="ScriptManager1" EnablePartialRendering="true" runat="server">
        <Services>
        </Services>
    </asp:ScriptManager>
    <table border="0" cellpadding="0" cellspacing="0" width="1000" align="center" class="bor_table">
        <tr>
            <td class="head">
                VAT Annexure-A2
            </td>
        </tr>
        <tr>
            <td height="20">
                <asp:HiddenField ID="hidButtunStatus" runat="server" />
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
                            <input id="txtDateFrom" runat="server" class="txtbox_date" enabled="false" width="90px"
                                maxlength="50" borderwidth="1px" type="text" readonly="readOnly" tabindex="1" />&nbsp;
                            <button id="btnDtFrom" type="reset" causesvalidation="false" class="btn" tabindex="2">
                                ...</button>
                        </td>
                        <td class="lbl" width="20">
                            To
                        </td>
                        <td width="160">
                            <input id="txtDateTo" runat="server" class="txtbox_date" enabled="false" width="90px"
                                maxlength="50" borderwidth="1px" type="text" readonly="readOnly" tabindex="3" />&nbsp;
                            <button id="btnDtTo" type="reset" causesvalidation="false" class="btn" tabindex="4">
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
                            <asp:DropDownList ID="ddl_taxarea" runat="server" CssClass="txtbox" Width="274" TabIndex="5"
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
                            <asp:DropDownList ID="cboBranch" runat="server" CssClass="txtbox" Width="274" TabIndex="6"
                                Height="20">
                            </asp:DropDownList>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td height="10">
            </td>
        </tr>
        <tr>
            <td>
                <table border="0" cellpadding="0" cellspacing="0" width="120" align="center">
                    <tr>
                        <td>
                            <asp:Button ID="btnSearch" OnClientClick="return btnSearch_Click();" CssClass="btn"
                                runat="server" Text="Search" Width="55" TabIndex="7"></asp:Button>
                        </td>
                        <td>
                            <asp:Button ID="btnClear" OnClientClick="buttonStatus(2);" CssClass="btn" runat="server"
                                Text="Clear" Width="55" TabIndex="8"></asp:Button>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td height="10">
            </td>
        </tr>
        <tr>
            <td>
                <table border="0" cellpadding="0" cellspacing="0" width="1000">
                    <tr>
                        <td>
                            <asp:Panel ID="pnlGrid" runat="server" Style="padding-left: 10px; padding-right: 10px;"
                                ScrollBars="Horizontal" Width="1000">
                                <dxwgv:ASPxGridView ID="gvwTaxReportOutput" runat="server" AutoGenerateColumns="false"
                                    KeyFieldName="saleID" SettingsPager-PageSize="15" ClientInstanceName="gvwSalesInvoice"
                                    Width="1450px">
                                    <Columns>
                                        <dxwgv:GridViewDataTextColumn Caption="serial_no" VisibleIndex="0" Width="100" UnboundType="String">
                                            <HeaderStyle HorizontalAlign="Center" />
                                            <CellStyle HorizontalAlign="Center">
                                            </CellStyle>
                                        </dxwgv:GridViewDataTextColumn>
                                        <dxwgv:GridViewDataColumn FieldName="Name_of_buyer" Caption="Name_of_buyer" VisibleIndex="1"
                                            Width="150">
                                            <HeaderStyle HorizontalAlign="Center" />
                                            <CellStyle HorizontalAlign="Left">
                                            </CellStyle>
                                        </dxwgv:GridViewDataColumn>
                                        <dxwgv:GridViewDataDateColumn FieldName="Buyer_TIN" Caption="Buyer_TIN" VisibleIndex="2"
                                            Width="150">
                                            <HeaderStyle HorizontalAlign="Center" />
                                            <CellStyle HorizontalAlign="Left">
                                            </CellStyle>
                                        </dxwgv:GridViewDataDateColumn>
                                        <dxwgv:GridViewDataColumn FieldName="commodity_code" Caption="commodity_code" VisibleIndex="3"
                                            Width="150">
                                            <HeaderStyle HorizontalAlign="Center" />
                                            <CellStyle HorizontalAlign="Left">
                                            </CellStyle>
                                        </dxwgv:GridViewDataColumn>
                                        <dxwgv:GridViewDataColumn FieldName="Invoice_No" Caption="Invoice_No" VisibleIndex="4"
                                            Width="150">
                                            <HeaderStyle HorizontalAlign="Center" />
                                            <CellStyle HorizontalAlign="Left">
                                            </CellStyle>
                                        </dxwgv:GridViewDataColumn>
                                        <dxwgv:GridViewDataDateColumn FieldName="Invoice_Date" Caption="Invoice_Date" PropertiesDateEdit-DisplayFormatString="dd/mm/yyyy"
                                            VisibleIndex="5" Width="150" Settings-AllowAutoFilter="False" >
                                            <HeaderStyle HorizontalAlign="Center" />
                                            <CellStyle HorizontalAlign="Left">
                                            </CellStyle>
                                        </dxwgv:GridViewDataDateColumn>
                                        <dxwgv:GridViewDataColumn FieldName="Sales_Value" Caption="Sales_Value" VisibleIndex="6"
                                            Width="150">
                                            <HeaderStyle HorizontalAlign="Center" />
                                            <CellStyle HorizontalAlign="Right">
                                            </CellStyle>
                                        </dxwgv:GridViewDataColumn>
                                        <dxwgv:GridViewDataColumn FieldName="Tax_rate" Caption="Tax_rate" VisibleIndex="7"
                                            Width="150">
                                            <HeaderStyle HorizontalAlign="Center" />
                                            <CellStyle HorizontalAlign="Right">
                                            </CellStyle>
                                        </dxwgv:GridViewDataColumn>
                                        <dxwgv:GridViewDataColumn FieldName="VAT_CST_paid" Caption="VAT_CST_paid" VisibleIndex="8"
                                            Width="150">
                                            <HeaderStyle HorizontalAlign="Center" />
                                            <CellStyle HorizontalAlign="Right">
                                            </CellStyle>
                                        </dxwgv:GridViewDataColumn>
                                        <dxwgv:GridViewDataColumn FieldName="Category" Caption="Category" VisibleIndex="9"
                                            Width="150">
                                            <HeaderStyle HorizontalAlign="Center" />
                                            <CellStyle HorizontalAlign="Left">
                                            </CellStyle>
                                        </dxwgv:GridViewDataColumn>
                                    </Columns>
                                    <Settings ShowFooter="True" ShowFilterRow="True" ShowFilterBar="Visible" ShowFilterRowMenu="True"
                                        ShowGroupPanel="True" ShowHeaderFilterButton="True" />
                                    <SettingsBehavior ColumnResizeMode="Control" />
                                </dxwgv:ASPxGridView>
                            </asp:Panel>
                        </td>
                    </tr>
                    <tr>
                        <td height="5" colspan="4">
                        </td>
                    </tr>
                    <tr>
                        <td align="center">
                            <asp:Label runat="server" ID="lblErrMsg" CssClass="error_msg"></asp:Label>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td>
                <table cellspacing="0" cellpadding="0" border="0" align="center" width="250">
                    <tr>
                        <td>
                            <dxwgv:ASPxGridViewExporter ID="btn_grdViewExporter" runat="server" GridViewID="gvwTaxReportOutput">
                            </dxwgv:ASPxGridViewExporter>
                        </td>
                    </tr>
                    <tr>
                        <td height="10">
                        </td>
                    </tr>
                    <tr>
                        <td class="lbl" width="70">
                            <asp:Label ID="lbl_export" runat="server" Text="Export"></asp:Label>
                        </td>
                        <td width="100">
                            <asp:DropDownList ID="ddl_ExpFormat" runat="server" CssClass="txtbox" Height="20"
                                Width="90">
                                <asp:ListItem Value="0" Text="--Select--"></asp:ListItem>
                                <asp:ListItem Value="1" Text="PDF"></asp:ListItem>
                                <asp:ListItem Value="2" Text="XLS"></asp:ListItem>
                                <asp:ListItem Value="3" Text="RTF"></asp:ListItem>
                                <asp:ListItem Value="4" Text="CSV"></asp:ListItem>
                            </asp:DropDownList>
                        </td>
                        <td width="80">
                            <asp:Button ID="btnPdfExports" runat="server" Text="Export" CssClass="btn" />
                        </td>
                    </tr>
                    <tr>
                        <td height="15">
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
    </table>
    <asp:SqlDataSource ID="Vatdatasource" runat="server" ConnectionString="<%$ appSettings:ConnectionInfo %>"
        SelectCommandType="StoredProcedure" SelectCommand="RP_TaxReportOutput" ProviderName="System.Data.OleDb">
        <SelectParameters>
            <asp:Parameter Name="FromDate" DbType="DateTime" />
            <asp:Parameter Name="ToDate" DbType="DateTime" />
            <asp:Parameter Name="TaxAreaId" DbType="Int32" />
            <asp:Parameter Name="BranchID" DbType="Int32" />
            <asp:Parameter Name="FinYear" DbType="Int32" />
        </SelectParameters>
    </asp:SqlDataSource>
    <br />
</asp:Content>
