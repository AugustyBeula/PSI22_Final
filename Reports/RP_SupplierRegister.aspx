<%@ Page Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false" CodeFile="RP_SupplierRegister.aspx.vb" Inherits="Reports_RP_SupplierRegister" Title="Untitled Page" %>

<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dxe" %>

<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dxwgv" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script language='javascript' src="../js/RP_Date_RequestHandler.js" type="text/javascript"></script>
    <script language='javascript' src="../js/calendar.js" type="text/javascript"></script>
    <script language='javascript' src="../js/calendar-en.js" type="text/javascript"></script>
    <script language='javascript' src="../js/calendar-setup.js" type="text/javascript"></script>
    <script language='javascript' src="../js/calendar1.js" type="text/javascript"></script>
    <script language='javascript' src="../js/RP_DateCompare.js" type="text/javascript"></script>
    <script language='javascript' src="../js/ideavalidation.js" type="text/javascript"></script>
    <script language='javascript' src="../js/RP_SupplierRegister.js" type="text/javascript"></script>
    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
    <br />
    <%--<asp:UpdatePanel ID="upSupplierRegister"  updatemode="conditional" runat="server">
<ContentTemplate>--%>
    <table border="0" cellpadding="0" cellspacing="0" width="870" align="center" class="bor_table">
        <tr>
            <td class="head">Supplier Register </td>
        </tr>

        <tr>
            <td height="30"></td>
        </tr>

        <tr>
            <td align="center">
                <table border="0" cellpadding="0" cellspacing="0" width="250">
                    <tr>

                        <td align="center">
                            <asp:Button ID="btnSelection" runat="server" Text="Supplier Selection" CssClass="btn" OnClientClick="return GetSelectionmsg()" />
                            <%--<dxe:ASPxButton ID="btnSelection" runat="server" Text="Supplier Selection" AutoPostBack="false" UseSubmitBehavior="false" Width="60" CssPostfix="css" CssClass="btn" CssFilePath="~/css/stylz.css">
</dxe:ASPxButton>--%>
                        </td>



                        <td align="center">
                            <asp:Button ID="btnEvaluation" runat="server" Text="Supplier Evaluation" CssClass="btn" OnClientClick="return GetEvaluationmsg()" />
                            <%--<dxe:ASPxButton ID="btnEvaluation" runat="server" Text="Supplier Evaluation" AutoPostBack="false" UseSubmitBehavior="false" Width="60" CssPostfix="css" CssClass="btn" CssFilePath="~/css/stylz.css">
</dxe:ASPxButton>--%>
                        </td>

                    </tr>
                </table>
            </td>
        </tr>


        <tr>
            <td height="30"></td>
        </tr>

        <tr>
            <td>
                <asp:UpdatePanel ID="UpdatePanel1" UpdateMode="conditional" runat="server">
                    <ContentTemplate>
                        <table border="0" cellpadding="0" cellspacing="0" width="870">
                            <tr>
                                <td>
                                    <table border="0" cellpadding="0" cellspacing="0" width="200">
                                        <tr>
                                            <td align="right">
                                                <dxe:ASPxButton ID="btnSelectAll" AutoPostBack="false" UseSubmitBehavior="false" runat="server" Text="Select" Width="50">

                                                    <ClientSideEvents Click="function() { gvwSupplierRegister.SelectAllRowsOnPage()}" />
                                                </dxe:ASPxButton>
                                            </td>
                                            <td align="right">
                                                <dxe:ASPxButton ID="btnUnselectAll" runat="server" AutoPostBack="false" UseSubmitBehavior="false" Text="Unselect" Width="60" >
                                                    <ClientSideEvents Click="function() { gvwSupplierRegister.UnselectAllRowsOnPage() }" />
                                                </dxe:ASPxButton>
                                            </td>

                                            <td align="right">
                                                <dxe:ASPxButton ID="btnselect" ClientInstanceName="btnsel" runat="server" Text="SelectAll" AutoPostBack="false">
                                                    <%-- <ClientSideEvents Click="function(s, e) {fnBtnClick(this,event)}"/>--%>
                                                </dxe:ASPxButton>
                                            </td>
                                            <asp:UpdatePanel ID="UpdatePanel2" UpdateMode="conditional" runat="server">
                                                <ContentTemplate>
                                                    <td align="right">
                                                        <dxe:ASPxButton ID="btnInvert" runat="server" Text="Invert" AutoPostBack="false" UseSubmitBehavior="false" Width="60">
                                                        </dxe:ASPxButton>
                                                    </td>
                                                </ContentTemplate>
                                            </asp:UpdatePanel>
                                            <%--<Triggers>
<asp:AsyncPostBackTrigger ControlID="btnInvert" EventName="onclick"></asp:AsyncPostBackTrigger>
</Triggers>--%>
                                        </tr>
                                    </table>
                                </td>
                            </tr>


                            <tr>
                                <td height="2px"></td>
                            </tr>

                            <tr>
                                <td align="center" width="850">
                                    <dxwgv:ASPxGridView ID="gvwSupplierRegister" ClientInstanceName="gvwSupplierRegister" AutoGenerateColumns="false" KeyFieldName="SupplierID" runat="server">
                                        <Columns>
                                            <dxwgv:GridViewCommandColumn ShowSelectCheckbox="True" VisibleIndex="0" Width="40">
                                                <HeaderTemplate>
                                                    <input type="checkbox" onclick="gvwSupplierRegister.SelectAllRowsOnPage(this.checked);" title="Select/Unselect all rows on the page" />
                                                </HeaderTemplate>
                                            </dxwgv:GridViewCommandColumn>
                                            <dxwgv:GridViewDataTextColumn Caption="S.No" Visible="true" VisibleIndex="1" Width="40">
                                            </dxwgv:GridViewDataTextColumn>
                                            <dxwgv:GridViewDataColumn FieldName="SupplierName" Caption="Sup Name" VisibleIndex="2" HeaderStyle-HorizontalAlign="Center" CellStyle-HorizontalAlign="Left" Width="100">
                                            </dxwgv:GridViewDataColumn>
                                            <dxwgv:GridViewDataColumn FieldName="Address1" Caption="Address1" VisibleIndex="3" HeaderStyle-HorizontalAlign="Center" CellStyle-HorizontalAlign="Left" Width="200">
                                            </dxwgv:GridViewDataColumn>
                                            <dxwgv:GridViewDataColumn FieldName="Address2" Caption="Address2" VisibleIndex="4" HeaderStyle-HorizontalAlign="Center" CellStyle-HorizontalAlign="Left" Width="200">
                                            </dxwgv:GridViewDataColumn>
                                            <dxwgv:GridViewDataColumn FieldName="City" Caption="City" VisibleIndex="5" HeaderStyle-HorizontalAlign="Center" CellStyle-HorizontalAlign="Left" Width="100">
                                            </dxwgv:GridViewDataColumn>
                                            <dxwgv:GridViewDataColumn FieldName="Pincode" Caption="Pin code" VisibleIndex="6" HeaderStyle-HorizontalAlign="Center" CellStyle-HorizontalAlign="Left" Width="80">
                                            </dxwgv:GridViewDataColumn>
                                            <dxwgv:GridViewDataColumn FieldName="Phone1" Caption="Phone1" VisibleIndex="7" HeaderStyle-HorizontalAlign="Center" CellStyle-HorizontalAlign="Left" Width="100">
                                            </dxwgv:GridViewDataColumn>
                                            <dxwgv:GridViewDataColumn FieldName="Phone2" Caption="Phone2" VisibleIndex="8" HeaderStyle-HorizontalAlign="Center" CellStyle-HorizontalAlign="Left" Width="100">
                                            </dxwgv:GridViewDataColumn>
                                            <dxwgv:GridViewDataColumn FieldName="Fax" Caption="Fax" VisibleIndex="9" HeaderStyle-HorizontalAlign="Center" CellStyle-HorizontalAlign="Left" Width="80">
                                            </dxwgv:GridViewDataColumn>
                                            <dxwgv:GridViewDataColumn FieldName="Mobile" Caption="Mobile" VisibleIndex="10" HeaderStyle-HorizontalAlign="Center" CellStyle-HorizontalAlign="Left" Width="100">
                                            </dxwgv:GridViewDataColumn>
                                            <dxwgv:GridViewDataColumn FieldName="EMail" Caption="EMail" VisibleIndex="11" HeaderStyle-HorizontalAlign="Center" CellStyle-HorizontalAlign="Left" Width="100">
                                            </dxwgv:GridViewDataColumn>
                                            <dxwgv:GridViewDataColumn FieldName="TIN" Caption="TIN" VisibleIndex="12" HeaderStyle-HorizontalAlign="Center" CellStyle-HorizontalAlign="Left" Width="70">
                                            </dxwgv:GridViewDataColumn>
                                            <dxwgv:GridViewDataColumn FieldName="CST" Caption="CST" VisibleIndex="13" HeaderStyle-HorizontalAlign="Center" CellStyle-HorizontalAlign="Left" Width="70">
                                            </dxwgv:GridViewDataColumn>
                                            <dxwgv:GridViewDataColumn FieldName="Website" Caption="Website" VisibleIndex="14" HeaderStyle-HorizontalAlign="Center" CellStyle-HorizontalAlign="Left" Width="70">
                                            </dxwgv:GridViewDataColumn>
                                            <dxwgv:GridViewDataColumn FieldName="Discount" Caption="Discount" VisibleIndex="15" HeaderStyle-HorizontalAlign="Center" CellStyle-HorizontalAlign="Left" Width="100">
                                            </dxwgv:GridViewDataColumn>
                                        </Columns>
                                        <Templates>
                                            <DetailRow>
                                                <dxwgv:ASPxGridView ID="gvwDetails" AutoGenerateColumns="false" OnBeforePerformDataSelect="gvwDetails_BeforePerformDataSelect" runat="server">
                                                    <Columns>
                                                        <dxwgv:GridViewDataColumn FieldName="ContactName" Caption="ContactName" VisibleIndex="0" HeaderStyle-HorizontalAlign="Center" CellStyle-HorizontalAlign="Left" Width="100">
                                                        </dxwgv:GridViewDataColumn>
                                                        <dxwgv:GridViewDataColumn FieldName="Phone" Caption="Phone" VisibleIndex="1" HeaderStyle-HorizontalAlign="Center" CellStyle-HorizontalAlign="Left" Width="100">
                                                        </dxwgv:GridViewDataColumn>
                                                        <dxwgv:GridViewDataColumn FieldName="eMail" Caption="EMail" VisibleIndex="2" HeaderStyle-HorizontalAlign="Center" CellStyle-HorizontalAlign="Left" Width="100">
                                                        </dxwgv:GridViewDataColumn>
                                                        <dxwgv:GridViewDataColumn FieldName="Designation" Caption="Designation" VisibleIndex="3" HeaderStyle-HorizontalAlign="Center" CellStyle-HorizontalAlign="Left" Width="100">
                                                        </dxwgv:GridViewDataColumn>
                                                    </Columns>
                                                    <SettingsBehavior ColumnResizeMode="Control" />
                                                    <SettingsDetail IsDetailGrid="true" />
                                                </dxwgv:ASPxGridView>
                                            </DetailRow>
                                        </Templates>

                                        <Settings ShowFilterRow="true" ShowHeaderFilterButton="true" ShowGroupPanel="true" />
                                        <Settings ShowFooter="true" ShowFilterBar="Visible" ShowFilterRowMenu="true" />
                                        <SettingsPager PageSize="10">
                                        </SettingsPager>
                                        <SettingsDetail ShowDetailRow="true" AllowOnlyOneMasterRowExpanded="true" ExportMode="All" />
                                        <SettingsBehavior ColumnResizeMode="Control" />
                                    </dxwgv:ASPxGridView>
                                </td>
                            </tr>
                        </table>
                    </ContentTemplate>
                </asp:UpdatePanel>
                <%--<Triggers>
<asp:AsyncPostBackTrigger ControlID="btnselect" EventName="onclick"></asp:AsyncPostBackTrigger>
</Triggers>--%>

            </td>
        </tr>
        <tr>
            <td height="10"></td>
        </tr>
        <tr>
            <td align="center">
                <asp:Label ID="lblerrmsg" runat="server" Text="" CssClass="error_msg"></asp:Label>
            </td>
        </tr>

        <tr>
            <td align="center"></td>
        </tr>
    </table>
    <%--</ContentTemplate>
</asp:UpdatePanel>--%>
</asp:Content>

