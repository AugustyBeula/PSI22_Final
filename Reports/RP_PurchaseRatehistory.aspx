<%@ Page Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false" Title="Item Purchase Rate History"
    CodeFile="RP_PurchaseRatehistory.aspx.vb" Inherits="Reports_RP_PurchaseRatehistory" %>

<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dxtc" %>
<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dxwgv" %>

<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dxe" %>
<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dxw" %>

<%@ Register TagPrefix="usrctrl" TagName="SearchList" Src="~/Usr_Ctrl/UsrCtrl_SearchListVer2.ascx" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">


    <script language='javascript' src="../js/RP_Date_RequestHandler.js" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar.js" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar-en.js" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar-setup.js" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar1.js" type="text/javascript"></script>

    <script language='javascript' src="../js/RP_DateCompare.js" type="text/javascript"></script>

        <script src="../js/RP_PurchaseRateHistory.js?v=2.3" type="text/javascript"></script>

    <script language='javascript' src="../js/ideavalidation.js" type="text/javascript"></script>

    <script language="javascript" type="text/javascript">
// <!CDATA[

        function TABLE1_onclick() {

        }

// ]]>
    </script>

    <br />
    <asp:ScriptManager ID="ScriptManager1" EnablePartialRendering="true" runat="server">
        <Services>
            <asp:ServiceReference Path="~/webservice/SearchList.asmx"></asp:ServiceReference>
        </Services>
    </asp:ScriptManager>
    <table id="TABLE1" align="center" bgcolor="#ebf3fb" border="0" cellpadding="0" cellspacing="0"
        class="bor_table" onclick="return TABLE1_onclick()" width="100%">
        <tr>
            <td bgcolor="#3c7eae" class="head" colspan="4" style="height: 20px">
               Item Purchase Rate History Report
            </td>
        </tr>
        <tr>
            <td height="20">
                <asp:HiddenField ID="hidCurrDt" runat="server" />
                <asp:HiddenField ID="hiditem" runat="server" />
                <asp:HiddenField ID="hidItemId" runat="server" />
                <asp:HiddenField ID="hidPartNumber" runat="server" />
            </td>
        </tr>
        <tr>
            <td colspan="4" height="20">
            </td>
        </tr>
        <tr>
            <td>
                <table align="center" bgcolor="#ebf3fb" border="0" cellpadding="0" cellspacing="0"
                    onclick="return TABLE1_onclick()" width="1000">
                    <tr>
                        <td class="lbl">
                            Date From
                        </td>
                        <td>
                            <input id="txtDateFrom" runat="server" class="txtbox_date" enabled="false" width="90px"
                                maxlength="50" borderwidth="1px" type="text" readonly="readOnly" tabindex="1" />&nbsp;
                            <button id="btnDtFrom" type="reset" causesvalidation="false" class="btn" tabindex="2">
                                ...</button>
                        </td>
                        <td class="lbl">
                            To
                        </td>
                        <td>
                            <input id="txtDateTo" runat="server" class="txtbox_date" enabled="false" width="90px"
                                maxlength="50" borderwidth="1px" type="text" readonly="readOnly" tabindex="3" />&nbsp;
                            <button id="btnDtTo" type="reset" causesvalidation="false" class="btn" tabindex="4">
                                ...</button>
                        </td>
                        <td class="lbl">
                            Part Number
                        </td>
                        <td>
                            <usrctrl:SearchList ID="usrctrlPartNumber" runat="server" MaxLength="50" UsrCtrlWidth="200"
                                ListHeight="170" DelayTime="250" ItemSelectedJsFn="fnItemselectedPart();" WebServiceName="SearchList"
                                WebFunctionName="GetItemData" UsrCtrlListWidth="290" TabIndex="10" ValidateJsFn="fnPartNumberValidate();">
                            </usrctrl:SearchList>
                        </td>
                        <td class="lbl">
                            Item
                        </td>
                        <td>
                            <usrctrl:SearchList ID="usrctrlItem" runat="server" MaxLength="50" UsrCtrlWidth="280" 
                                ListHeight="170" DelayTime="250" ItemSelectedJsFn="fnItemselected();" WebServiceName="SearchList"
                                WebFunctionName="GetItemList" UsrCtrlListWidth="275" TabIndex="11" ValidateJsFn="fnItemValidate();">
                           </usrctrl:SearchList>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td colspan="4" style="height: 20px">
            </td>
        </tr>
        <tr>
            <td colspan="4" style="height: 20px">
            </td>
        </tr>
        <tr>
            <td align="center" colspan="4" style="height: 19px">
                <asp:Button ID="btnSearch" runat="server" CssClass="btn" Text="Search" />&nbsp;<asp:Button
                    ID="btnClear" runat="server" CssClass="btn" Text="Clear" />
            </td>
        </tr>
        <tr>
            <td colspan="4" style="height: 25px">
            </td>
        </tr>
        <!--Report-->
        <tr>
            <td colspan="4" align="center">
                <table cellpadding="0" cellspacing="0">
                    <tr>
                        <td width="10px">
                        </td>
                        <td align="left">
                            <dxwgv:ASPxGridView ID="gvwItems" runat="server" AutoGenerateColumns="False" KeyFieldName="ItemId"
                                SettingsPager-PageSize="10" ClientInstanceName="gvwItems">
                                <Columns>
                                    <dxwgv:GridViewDataTextColumn Caption="S.No" VisibleIndex="0" Width="40">
                                        <HeaderStyle HorizontalAlign="Center" />
                                        <CellStyle HorizontalAlign="Center">
                                        </CellStyle>
                                    </dxwgv:GridViewDataTextColumn>
                                    <dxwgv:GridViewDataColumn FieldName="ItemCode" Caption="Item Code" VisibleIndex="1"
                                        Width="80">
                                        <HeaderStyle HorizontalAlign="center" />
                                        <CellStyle HorizontalAlign="Left">
                                        </CellStyle>
                                        <%--<DataItemTemplate>
                                            <asp:HyperLink ID="aItemCode" runat="server" Text='<%#Eval("ItemCode")%>' Target="_blank">
                                            </asp:HyperLink>
                                        </DataItemTemplate>--%>
                                    </dxwgv:GridViewDataColumn>
                                    <dxwgv:GridViewDataColumn FieldName="Name" Caption="Item Name" VisibleIndex="2" Width="400">
                                        <HeaderStyle HorizontalAlign="Center" />
                                        <CellStyle HorizontalAlign="Left">
                                        </CellStyle>
                                    </dxwgv:GridViewDataColumn>
                                    <dxwgv:GridViewDataColumn FieldName="Supplier" Caption="Supplier" VisibleIndex="3" Width="300">
                                        <HeaderStyle HorizontalAlign="Center" />
                                        <CellStyle HorizontalAlign="Left">
                                        </CellStyle>
                                    </dxwgv:GridViewDataColumn>
                                    <dxwgv:GridViewDataTextColumn Caption="Date" FieldName="Date" Width="100" Settings-AllowAutoFilter="False"
                                        Settings-AllowHeaderFilter="False" PropertiesTextEdit-DisplayFormatString="dd-MMM-yyyy"
                                        VisibleIndex="4">
                                        <HeaderStyle HorizontalAlign="Center" />
                                        <CellStyle HorizontalAlign="Center">
                                        </CellStyle>
                                    </dxwgv:GridViewDataTextColumn>
                                    <dxwgv:GridViewDataColumn FieldName="year" Caption="Year" VisibleIndex="5" Width="40">
                                        <HeaderStyle HorizontalAlign="Center" />
                                        <CellStyle HorizontalAlign="center">
                                        </CellStyle>
                                    </dxwgv:GridViewDataColumn>
                                    <dxwgv:GridViewDataColumn FieldName="Quantity" Caption="Quantity" VisibleIndex="6"
                                        Width="70">
                                        <HeaderStyle HorizontalAlign="center" />
                                        <CellStyle HorizontalAlign="Right">
                                        </CellStyle>
                                    </dxwgv:GridViewDataColumn>
                                    <dxwgv:GridViewDataColumn FieldName="Rate" Caption="Rate" VisibleIndex="7" Width="70">
                                        <HeaderStyle HorizontalAlign="center" />
                                        <CellStyle HorizontalAlign="Right">
                                        </CellStyle>
                                    </dxwgv:GridViewDataColumn>
                                    <dxwgv:GridViewDataColumn FieldName="DiscountPercent" Caption="Dis%" VisibleIndex="8"
                                        Width="70">
                                        <HeaderStyle HorizontalAlign="center" />
                                        <CellStyle HorizontalAlign="Center">
                                        </CellStyle>
                                    </dxwgv:GridViewDataColumn>
                                </Columns>
                                <Settings ShowFooter="True" ShowFilterRow="True" ShowFilterBar="Visible" ShowFilterRowMenu="True"
                                    ShowGroupPanel="True" ShowHeaderFilterButton="True" />
                                <SettingsBehavior ColumnResizeMode="Control" />
                                <SettingsPager AlwaysShowPager="true" Position="Bottom" AllButton-Visible="True">
                                </SettingsPager>
                                <%-- <Styles>
                                        <Header BackColor="#3C7FAF" Font-Bold="True" ForeColor="White">
                                        </Header>
                                        <AlternatingRow BackColor="#B1D6FA">
                                        </AlternatingRow>
                                        <Footer BackColor="#3C7FAF" ForeColor="White" HorizontalAlign="Right">
                                        </Footer>
                                    </Styles>
                            --%>
                            </dxwgv:ASPxGridView>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <!--End Report-->
        <tr>
            <td colspan="4" height="25" align="center">
                <asp:Label ID="lblerrmsg" runat="server"></asp:Label>
            </td>
        </tr>
        <tr>
            <td colspan="4">
                <table cellspacing="0" cellpadding="0" border="0" align="center" width="100%">
                    <tr>
                        <td>
                            <dxwgv:ASPxGridViewExporter ID="gvexport_PurchaseRateHistory" GridViewID="gvwItems"
                                runat="server">
                            </dxwgv:ASPxGridViewExporter>
                        </td>
                    </tr>
                    <tr>
                        <td height="10">
                        </td>
                    </tr>
                    <tr>
                        <td colspan="4">
                            <table cellspacing="0" cellpadding="0" border="0" align="center" width="600">
                                <tr>
                                    <td class="lbl">
                                        <asp:Label ID="lblEType" runat="server" Width="80" Text="Export Type"></asp:Label>
                                    </td>
                                    <td>
                                        <asp:DropDownList ID="cboExport" runat="server" Width="125" CssClass="txtbox">
                                            <asp:ListItem Text="Select" Value="-1"></asp:ListItem>
                                            <asp:ListItem Text="Csv" Value="1"></asp:ListItem>
                                            <asp:ListItem Text="Pdf" Value="2"></asp:ListItem>
                                            <asp:ListItem Text="Xls" Value="3"></asp:ListItem>
                                            <asp:ListItem Text="Rtf" Value="4"></asp:ListItem>
                                        </asp:DropDownList>
                                        <asp:Button ID="btn_Export" TabIndex="8" runat="server" CssClass="btn" Text="Export"
                                            OnClientClick="return fnexporttype()"></asp:Button>
                                    </td>
                                </tr>
                            </table>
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
    <br />
</asp:Content>
