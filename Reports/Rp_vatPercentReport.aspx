<%@ Page Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false" CodeFile="Rp_vatPercentReport.aspx.vb" Inherits="Reports_Rp_vatPercentReport" Title="VAT Annexure-A1" %>

<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dxe" %>
<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dxwgv" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <br />
    <script language='javascript' src="../js/RP_Date_RequestHandler.js" type="text/javascript"></script>
    <script language='javascript' src="../js/calendar.js" type="text/javascript"></script>
    <script language='javascript' src="../js/calendar-en.js" type="text/javascript"></script>
    <script language='javascript' src="../js/calendar-setup.js" type="text/javascript"></script>
    <script language='javascript' src="../js/calendar1.js" type="text/javascript"></script>
    <script language='javascript' src="../js/RP_DateCompare.js" type="text/javascript"></script>
    <script language='javascript' src="../js/ideavalidation.js" type="text/javascript"></script>
    <script language="javascript" src="../js/VatPercent.js"></script>
    <asp:ScriptManager ID="Scrpt_VatPercent" runat="server">
    </asp:ScriptManager>
    <table border="0" cellpadding="0" cellspacing="0" width="1000" align="center" class="bor_table">
        <tr>
            <td class="head">VAT Annexure-A1</td>
        </tr>
        <tr>
            <td height="20"></td>
        </tr>
        <tr>
            <td align="center">
                <table border="0" cellpadding="0" cellspacing="0" width="400">
                    <tr>
                        <td class="lbl" width="100">Date From</td>
                        <td width="160" align="left">
                            <input id="txtDateFrom" runat="server" class="txtbox_date" enabled="false" width="81px" maxlength="50" borderwidth="1px" type="text" readonly="readOnly" />&nbsp;
                            <button class="btn" id="btndtfrm" type="reset" causesvalidation="false">...</button></td>
                        <td class="lbl" width="20">To</td>
                        <td width="160">
                            <input id="txtDateTo" runat="server" borderwidth="1px" maxlength="50" width="81px" enabled="false" class="txtbox_date" type="text" readonly="readOnly">&nbsp;
                            <button class="btn" id="btnreqdt" type="reset" causesvalidation="false">...</button></td>
                    </tr>
                    <tr>
                        <td height="5" colspan="4"></td>
                    </tr>
                    <tr>
                        <td class="lbl" width="100">Tax Area</td>
                        <td colspan="3" width="300" align="left">
                            <asp:DropDownList ID="cboTaxArea" runat="server" CssClass="txtbox" Width="274" TabIndex="5" Height="20"></asp:DropDownList></td>
                    </tr>
                    <tr>
                        <td height="5" colspan="4"></td>
                    </tr>
                    <tr>
                        <td class="lbl" width="100">Branch</td>
                        <td colspan="3" width="300" align="left">
                            <asp:DropDownList ID="cboBranch" runat="server" CssClass="txtbox" Width="274" TabIndex="6" Height="20"></asp:DropDownList></td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td height="10"></td>
        </tr>
        <tr>
            <td>
                <table border="0" cellpadding="0" cellspacing="0" width="120" align="center">
                    <tr>
                        <td>
                            <asp:Button ID="btnSearch" OnClientClick="return fnDtValidate();" CssClass="btn" runat="server" Text="Search" Width="55" TabIndex="7"></asp:Button></td>
                        <td>
                            <asp:Button ID="btnClear" CssClass="btn" runat="server" Text="Clear" Width="55" TabIndex="8"></asp:Button></td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td height="10"></td>
        </tr>
        <tr>
            <td>
                <asp:Label ID="lblerrmsg" runat="server"></asp:Label></td>
        </tr>
        <tr>
            <td height="10"></td>
        </tr>
        <tr>
            <td>
                <table border="0" cellpadding="0" cellspacing="0" width="1000">
                    <tr>
                        <td>
                            <asp:Panel ID="pnlGrid" runat="server" Style="padding-left: 10px; padding-right: 10px;" ScrollBars="Horizontal" Width="1000">
                                <dxwgv:ASPxGridView ID="gv_VatPercent" AutoGenerateColumns="false" runat="server" Width="1500px">
                                    <Columns>
                                        <dxwgv:GridViewDataColumn Caption="Serial_No" Width="100Px">
                                            <HeaderStyle HorizontalAlign="Center" />
                                            <CellStyle HorizontalAlign="Left">
                                            </CellStyle>
                                        </dxwgv:GridViewDataColumn>
                                        <dxwgv:GridViewDataColumn Caption="Name_Of_Seller" FieldName="SupName" Width="200px">
                                            <HeaderStyle HorizontalAlign="Center" />
                                            <CellStyle HorizontalAlign="Left">
                                            </CellStyle>
                                        </dxwgv:GridViewDataColumn>
                                        <dxwgv:GridViewDataColumn Caption="Seller_Tin" FieldName="SupTin" Width="150px">
                                            <HeaderStyle HorizontalAlign="Center" />
                                            <CellStyle HorizontalAlign="Left">
                                            </CellStyle>
                                        </dxwgv:GridViewDataColumn>
                                        <dxwgv:GridViewDataColumn Caption="Commodity_Code" FieldName="Commodity_Code" Width="200px">
                                            <HeaderStyle HorizontalAlign="Center" />
                                            <CellStyle HorizontalAlign="Left">
                                            </CellStyle>
                                        </dxwgv:GridViewDataColumn>
                                        <dxwgv:GridViewDataColumn Caption="Invoice_No" FieldName="InvNo" Width="150px">
                                            <HeaderStyle HorizontalAlign="Center" />
                                            <CellStyle HorizontalAlign="Left">
                                            </CellStyle>
                                        </dxwgv:GridViewDataColumn>
                                        <dxwgv:GridViewDataColumn Caption="Invoice_Date" FieldName="InvDate" Width="100px" Settings-AllowAutoFilter="False">
                                            <HeaderStyle HorizontalAlign="Center" />
                                            <CellStyle HorizontalAlign="Left">
                                            </CellStyle>
                                        </dxwgv:GridViewDataColumn>
                                        <dxwgv:GridViewDataColumn Caption="Purchase_Value" FieldName="pur_value" Width="150Px">
                                            <HeaderStyle HorizontalAlign="Center" />
                                            <CellStyle HorizontalAlign="right">
                                            </CellStyle>
                                        </dxwgv:GridViewDataColumn>
                                        <dxwgv:GridViewDataColumn Caption="Tax_Rate" FieldName="TaxPrct" Width="150px">
                                            <HeaderStyle HorizontalAlign="Center" />
                                            <CellStyle HorizontalAlign="right">
                                            </CellStyle>
                                        </dxwgv:GridViewDataColumn>
                                        <dxwgv:GridViewDataColumn Caption="Vat_CST_Paid" FieldName="vat_Cst" Width="150px">
                                            <HeaderStyle HorizontalAlign="Center" />
                                            <CellStyle HorizontalAlign="right">
                                            </CellStyle>
                                        </dxwgv:GridViewDataColumn>
                                        <dxwgv:GridViewDataColumn Caption="Category" FieldName="Category" Width="150px">
                                            <HeaderStyle HorizontalAlign="Center" />
                                            <CellStyle HorizontalAlign="Left">
                                            </CellStyle>
                                        </dxwgv:GridViewDataColumn>
                                    </Columns>
                                    <%--<Settings ShowFilterRow="true" ShowFilterRowMenu="true" ShowFooter="true" ShowFilterBar ="Visible" ShowHeaderFilterButton="true" />--%>
                                    <Settings ShowFilterRow="true" ShowGroupPanel="true" ShowFilterRowMenu="true" ShowFooter="true" ShowFilterBar="Visible" ShowHeaderFilterButton="true" />
                                    <SettingsBehavior ColumnResizeMode="Control" />
                                </dxwgv:ASPxGridView>
                            </asp:Panel>

                        </td>
                    </tr>
                    <tr>
                        <td height="15"></td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td>
                <table cellspacing="0" cellpadding="0" align="center" width="300">
                    <tr>
                        <td colspan="4">
                            <dxwgv:ASPxGridViewExporter ID="GvExp_VatPercent" GridViewID="gv_VatPercent" runat="server">
                            </dxwgv:ASPxGridViewExporter>
                        </td>
                    </tr>
                    <tr>
                        <td class="lbl" width="100">
                            <asp:Label ID="lbl_export" runat="server" Text="Export"></asp:Label></td>
                        <td width="100">
                            <asp:DropDownList ID="Cbo_Export" runat="server" CssClass="txtbox" Height="20" Width="90">
                                <asp:ListItem Text="Select" Value="-1"></asp:ListItem>
                                <asp:ListItem Text="Csv" Value="1"></asp:ListItem>
                                <asp:ListItem Text="Pdf" Value="2"></asp:ListItem>
                                <asp:ListItem Text="Xls" Value="3"></asp:ListItem>
                                <asp:ListItem Text="Rtf" Value="4"></asp:ListItem>
                            </asp:DropDownList>
                        </td>
                        <td width="100">
                            <asp:Button ID="btn_export" runat="server" Text="Export" CssClass="btn" /></td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td>
                <asp:SqlDataSource ID="Sqlsrc_VatPercent" runat="server" SelectCommand="STP_S_SupPurchaseDetails" SelectCommandType="StoredProcedure" ProviderName="System.Data.OleDb" ConnectionString="<%$ appSettings:ConnectionInfo %>">
                    <SelectParameters>
                        <asp:Parameter Name="FromDate" DbType="datetime" />
                        <asp:Parameter Name="ToDate" DbType="datetime" />
                        <asp:Parameter Name="BranchId" DbType="Int32" />
                        <asp:Parameter Name="TaxAreaId" DbType="int32" />
                        <asp:SessionParameter Name="Year" DbType="int32" />
                    </SelectParameters>
                </asp:SqlDataSource>
            </td>
        </tr>
        <tr>
            <td height="15"></td>
        </tr>
    </table>
    <br />
</asp:Content>
