<%@ Page Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false" CodeFile="ItemPricing_Bulk.aspx.vb" Inherits="Maintenance_ItemPricing_Bulk" Title="ItemPricing Bulk" %>

<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dxe" %>
<%@ Register TagPrefix="usrctrl" TagName="Header" Src="~/Usr_Ctrl/UsrCtrk_ItemSearchQuery_Stock_Property.ascx" %>
<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dxwgv" %>
<%@ Register TagPrefix="usrctrl" TagName="AMDVC" Src="~/Usr_Ctrl/usrctrl_GENAMDVC_RightsVer2.ascx" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script language='JavaScript' src="../js/UsrCtrl.js" type='text/javascript'></script>
    <script language='javascript' src="../js/UsrCtrlReport.js" type="text/javascript"></script>
    <script language='javascript' src="../js/calendar.js"></script>
    <script language='javascript' src="../js/calendar-en.js"></script>
    <script language='javascript' src="../js/calendar-setup.js"></script>

    <asp:ScriptManager ID="ScriptManager1" EnablePartialRendering="true" runat="server">
        <Services>
            <asp:ServiceReference Path="~/webservice/ItemPricingBulkService.asmx"></asp:ServiceReference>
            <asp:ServiceReference Path="../webservice/SearchList.asmx"></asp:ServiceReference>
        </Services>
        <Scripts>
            <asp:ScriptReference Path="../js/ItemPricing_Bulk.js"></asp:ScriptReference>
        </Scripts>
    </asp:ScriptManager>

    <br />
    <asp:UpdatePanel ID="UpdatePanelSecond" runat="server" UpdateMode="Conditional" ChildrenAsTriggers="false">
        <ContentTemplate>
            <table class="bor_table" cellspacing="0" cellpadding="0" width="900" align="center" border="0">
                <tbody>
                    <tr>
                        <td class="head">Item Pricing</td>
                    </tr>
                    <tr>
                        <td height="15"></td>
                    </tr>
                    <tr>
                        <td>
                            <table class="bor_table" cellspacing="0" cellpadding="0" width="800" align="center" border="0">
                                <tbody>
                                    <tr>
                                        <td align="center">
                                            <usrctrl:Header ID="GRID" runat="server"></usrctrl:Header>
                                        </td>
                                    </tr>
                                </tbody>
                            </table>
                        </td>
                    </tr>



                    <tr>
                        <td height="10"></td>
                    </tr>
                    <tr>
                        <td align="center">
                            <table cellspacing="0" cellpadding="0" width="130" border="0">
                                <tbody>
                                    <tr>
                                        <td>
                                            <asp:Button ID="btnSearch" OnClick="btnSearch_Click" runat="server" TabIndex="10" Width="60" CssClass="btn" Text="Search"></asp:Button></td>
                                        <td>
                                            <asp:Button ID="btnClear" runat="server" Width="60" CssClass="btn" TabIndex="11" Text="Clear"></asp:Button></td>
                                    </tr>
                                </tbody>
                            </table>
                        </td>
                    </tr>
                    <%--<TR><TD height="10"></TD></TR>--%>
                    <tr>
                        <td align="center">
                            <table cellspacing="0" cellpadding="0" width="800" border="0">
                                <tbody>

                                    <tr>
                                        <td>
                                            <asp:UpdatePanel ID="UplSelectoptions" runat="server" UpdateMode="conditional">
                                                <ContentTemplate>

                                                    <table cellspacing="0" cellpadding="0" width="800" border="0">
                                                        <tr>
                                                            <td>
                                                                <asp:HiddenField ID="hidPropertyGroup" runat="server"></asp:HiddenField>
                                                                <asp:HiddenField ID="hidFillGrid" runat="server"></asp:HiddenField>
                                                                <asp:HiddenField ID="hidCurrDate" runat="server"></asp:HiddenField>
                                                                <asp:HiddenField ID="hid_SessClear" runat="server"></asp:HiddenField>
                                                                <asp:HiddenField ID="hid_MaxDate" runat="server"></asp:HiddenField>
                                                            </td>
                                                        </tr>
                                                    </table>

                                                    <table cellspacing="0" cellpadding="0" width="870" border="0">
                                                        <tbody>
                                                            <tr>
                                                                <td align="left" style="height: 35px">
                                                                    <table cellspacing="0" cellpadding="0" width="200" border="0">
                                                                        <tbody>
                                                                            <tr>

                                                                                <td align="right">
                                                                                    <dxe:ASPxButton ID="btnselect" ClientInstanceName="btnsel" runat="server" Text="SelectAll" AutoPostBack="false" CssPostfix="css" CssFilePath="~/css/stylz.css" CssClass="btndxe" Width="70px" ForeColor="Black" HoverStyle-ForeColor="Black" >
                                                                                    </dxe:ASPxButton>
                                                                                </td>

                                                                                <td align="right">
                                                                                    <dxe:ASPxButton ID="btnUnselectAll" runat="server" Text="UnselectAll" UseSubmitBehavior="false" AutoPostBack="false" CssPostfix="css" CssFilePath="~/css/stylz.css" CssClass="btndxe" Width="70" ForeColor="Black" HoverStyle-ForeColor="Black">
                                                                                        <ClientSideEvents Click="function() { gvwItems.UnselectAllRowsOnPage() }" />
                                                                                    </dxe:ASPxButton>
                                                                                </td>
                                                                                <asp:UpdatePanel ID="uplInvert" UpdateMode="conditional" runat="server">
                                                                                    <ContentTemplate>
                                                                                        <td align="right">
                                                                                            <dxe:ASPxButton ID="btnInvert" runat="server" Text="Invert" UseSubmitBehavior="false" AutoPostBack="false" CssPostfix="css" CssFilePath="~/css/stylz.css" CssClass="btndxe" Width="70px" ForeColor="Black" HoverStyle-ForeColor="Black">
                                                                                            </dxe:ASPxButton>
                                                                                        </td>
                                                                                    </ContentTemplate>
                                                                                </asp:UpdatePanel>
                                                                            </tr>
                                                                        </tbody>
                                                                    </table>
                                                                </td>
                                                            </tr>
                                                        </tbody>
                                                    </table>
                                                </ContentTemplate>
                                            </asp:UpdatePanel>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td align="center">
                                            <asp:UpdatePanel ID="UpdatePanel2" runat="server" UpdateMode="Conditional">
                                                <ContentTemplate>
                                                    <dxwgv:ASPxGridView ID="gvwItems" runat="server" AutoGenerateColumns="false" KeyFieldName="ItemID" SettingsPager-PageSize="10" ClientInstanceName="gvwItems" Width="800">
                                                        <Columns>
                                                            <dxwgv:GridViewCommandColumn ShowSelectCheckbox="True" VisibleIndex="0" Width="40">
                                                                <HeaderTemplate>
                                                                    <input type="checkbox" onclick="gvwItems.SelectAllRowsOnPage(this.checked);" title="Select/Unselect all rows on the page" />
                                                                </HeaderTemplate>
                                                            </dxwgv:GridViewCommandColumn>

                                                            <dxwgv:GridViewDataColumn FieldName="ItemID" Caption="ItemID" VisibleIndex="1" Visible="false">
                                                            </dxwgv:GridViewDataColumn>
                                                            <dxwgv:GridViewDataColumn FieldName="PartNumber" Caption="PartNumber" VisibleIndex="2" Width="110" HeaderStyle-HorizontalAlign="Center" CellStyle-HorizontalAlign="Left">
                                                            </dxwgv:GridViewDataColumn>
                                                            <dxwgv:GridViewDataColumn FieldName="ItemName" Caption="ItemName" VisibleIndex="3" Width="305" HeaderStyle-HorizontalAlign="Center" CellStyle-HorizontalAlign="Left">
                                                            </dxwgv:GridViewDataColumn>
                                                            <dxwgv:GridViewDataColumn FieldName="PurchaseRate" Caption="Purchase Rate" VisibleIndex="4" Width="90">
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <CellStyle HorizontalAlign="Right"></CellStyle>
                                                            </dxwgv:GridViewDataColumn>
                                                            <dxwgv:GridViewDataDateColumn FieldName="PurchaseDate" Caption="Purchase Date" VisibleIndex="5" Width="90" PropertiesDateEdit-DisplayFormatString="dd-MMM-yyyy">
                                                                <HeaderStyle HorizontalAlign="center" />
                                                                <CellStyle HorizontalAlign="Right"></CellStyle>
                                                            </dxwgv:GridViewDataDateColumn>
                                                            <dxwgv:GridViewDataColumn FieldName="SaleRate" Caption="Sale Rate" VisibleIndex="6" Width="80">
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <CellStyle HorizontalAlign="Right"></CellStyle>
                                                            </dxwgv:GridViewDataColumn>
                                                            <dxwgv:GridViewDataDateColumn FieldName="SaleDate" Caption="Sale Date" VisibleIndex="7" Width="80" PropertiesDateEdit-DisplayFormatString="dd-MMM-yyyy">
                                                                <HeaderStyle HorizontalAlign="center" />
                                                                <CellStyle HorizontalAlign="Right"></CellStyle>
                                                            </dxwgv:GridViewDataDateColumn>
                                                        </Columns>
                                                        <Settings ShowFooter="True" ShowFilterRow="True" ShowFilterBar="Visible" ShowFilterRowMenu="True" ShowGroupPanel="True" ShowHeaderFilterButton="True" />
                                                        <SettingsBehavior ColumnResizeMode="control" />
                                                    </dxwgv:ASPxGridView>

                                                </ContentTemplate>
                                            </asp:UpdatePanel>
                                        </td>
                                    </tr>
                                </tbody>
                            </table>
                        </td>
                    </tr>
                    <tr>
                        <td height="10"></td>
                    </tr>
                    <tr>
                        <td colspan="2" height="10"></td>
                    </tr>
                    <tr>
                        <td>
                            <table cellspacing="0" cellpadding="0" width="570" border="0">
                                <tbody>
                                    <tr>
                                        <td class="lbl" align="right">Select Date</td>
                                        <td align="left">
                                            <asp:UpdatePanel ID="UpdatePanelDate" runat="server" UpdateMode="Conditional">
                                                <ContentTemplate>
                                                    <table>
                                                        <tr>
                                                            <td>
                                                                <asp:TextBox ID="txtreqdt" TabIndex="7" runat="server" Width="81px" MaxLength="50" CssClass="txtbox_disable" BorderWidth="1px"></asp:TextBox>&nbsp;  </td>
                                                            <td style="padding-bottom: 20px;">
                                                                <div style="position: absolute" id="divdt" runat="server">
                                                                    <button id="btnreqdt" class="btn" onblur="PaymentNOofdaysChange()" tabindex="8" type="reset" causesvalidation="false">...</button></div>
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </ContentTemplate>
                                            </asp:UpdatePanel>
                                        </td>
                                        <td class="lbl" width="75">Rate %</td>
                                        <td class="lbl_dis">
                                            <asp:TextBox ID="txtRate" TabIndex="9" onkeypress="return PrecessKeyNumericDecimal(this,event)" runat="server" Width="50" MaxLength="5" CssClass="txtbox"></asp:TextBox></td>
                                        <td class="lbl_dis">(+) To Increase</td>
                                        <td class="lbl_dis">(-) To Decrease</td>
                                    </tr>
                                </tbody>
                            </table>
                        </td>
                    </tr>

                    <tr>
                        <td height="10"></td>
                    </tr>
                    <tr>
                        <td colspan="4" height="10" align="center">
                            <asp:UpdatePanel ID="uplButtons" UpdateMode="Conditional" runat="server">
                                <ContentTemplate>
                                    <table border="0" cellpadding="0" cellspacing="0" width="120">
                                        <tr>
                                            <td>
                                                <asp:Button ID="btnAdd" OnClientClick="return fnvalidate();" runat="server" Text="Save" CssClass="btn" TabIndex="6" Width="55" /></td>
                                            <td>
                                                <asp:Button ID="btnReset" OnClientClick="fnClearAll();" runat="server" Text="Reset" CssClass="btn" TabIndex="8" Width="55" /></td>
                                        </tr>
                                        <tr>
                                            <td height="10" colspan="2"></td>
                                        </tr>
                                    </table>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>
                    </tr>

                    <tr>
                        <td colspan="2" align="center">
                            <asp:UpdatePanel ID="uplErrormsg" UpdateMode="Conditional" runat="server">
                                <ContentTemplate>
                                    <table cellspacing="0" cellpadding="0" width="800" border="0">
                                        <tr>
                                            <td align="right" width="125" colspan="2"></td>
                                            <td align="left" colspan="2">
                                                <span class="error_msg" id="lblMsg" runat="server"></span>
                                            </td>
                                        </tr>
                                    </table>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>
                    </tr>

                    <tr>
                        <td height="10"></td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblErrMsg" runat="server" CssClass="lbl_dis"></asp:Label></td>
                    </tr>
                    <tr>
                        <td height="15"></td>
                    </tr>
                </tbody>
            </table>
        </ContentTemplate>
    </asp:UpdatePanel>
    <br />
</asp:Content>
