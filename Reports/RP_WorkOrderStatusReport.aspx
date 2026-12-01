<%@ Page Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false" CodeFile="RP_WorkOrderStatusReport.aspx.vb" Inherits="Reports_RP_WorkOrderStatusReport" Title="WorkOrderStatusReport" %>

<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dxe" %>

<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dxwgv" %>

<%@ Register TagPrefix="usrctrl" TagName="SearchList" Src="~/Usr_Ctrl/UsrCtrl_SearchListVer2.ascx" %>

<%@ Register TagPrefix="usrctrl" TagName="Header" Src="~/Usr_Ctrl/UsrCtrk_ItemSearchQuery_Stock_Property.ascx" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <br />
    <script language="javascript" type="text/javascript" src="../js/calendar.js"></script>
    <script language="javascript" type="text/javascript" src="../js/calendar-en.js"></script>
    <script language="javascript" type="text/javascript" src="../js/calendar-setup.js"></script>
    <script language="javascript" type="text/javascript" src="../js/calendar1.js"></script>
    <script language="javascript" type="text/javascript" src="../js/RP_WorkOrderStatusReport.js?v=1.1"></script>

    <asp:ScriptManager ID="ScriptManager1" runat="server">
        <Services>
            <asp:ServiceReference Path="../WebService/SearchList.asmx" />
        </Services>
    </asp:ScriptManager>
    <asp:UpdatePanel ID="UplWorkOrReg" runat="server" UpdateMode="Conditional" ChildrenAsTriggers="false">
        <ContentTemplate>
            <table class="bor_table" cellspacing="0" cellpadding="0" width="1500" align="center" border="0">
                <tbody>
                    <tr>
                        <td class="head">Work Order Status</td>
                    </tr>
                    <tr>
                        <td height="15"></td>
                    </tr>
                    <tr>
                        <td>
                            <asp:HiddenField ID="hidSuppName" runat="server"></asp:HiddenField>
                            <asp:HiddenField ID="hidSuppID" runat="server"></asp:HiddenField>
                            <asp:HiddenField ID="hidCurrDt" runat="server"></asp:HiddenField>
                            <asp:HiddenField ID="hidFinStartDate" runat="server"></asp:HiddenField>
                            <asp:HiddenField ID="hidFinEndDate" runat="server"></asp:HiddenField>
                            <asp:HiddenField ID="hidDefaultEndDate" runat="server"></asp:HiddenField>
                            <asp:HiddenField ID="hidClear" runat="server"></asp:HiddenField>
                        </td>
                    </tr>
                    <!--Top-->
                    <tr>
                        <td>
                            <table cellspacing="0" cellpadding="0" width="853" border="0">
                                <tbody>
                                    <tr>
                                        <!--Left-->
                                        <td valign="top" width="427">
                                            <table cellspacing="0" cellpadding="0" width="427" border="0">
                                                <tbody>
                                                    <tr>
                                                        <td style="width: 176px" class="lbl">Branch</td>
                                                        <td width="250">
                                                            <asp:UpdatePanel ID="uplBranch" runat="server" UpdateMode="Conditional">
                                                                <ContentTemplate>
                                                                    <asp:DropDownList ID="cboBranch" TabIndex="2" runat="server" CssClass="txtbox"></asp:DropDownList>
                                                                </ContentTemplate>
                                                            </asp:UpdatePanel>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td colspan="2" height="5"></td>
                                                    </tr>
                                                    <tr>
                                                        <td class="lbl">Date From</td>
                                                        <td width="157">
                                                            <asp:TextBox ID="txtDtFrom" TabIndex="3" runat="server" Enabled="false" MaxLength="50" CssClass="txtbox_disable"></asp:TextBox>&nbsp;
                                                            <button id="btnDtFrom" class="btn" tabindex="4" type="reset" causesvalidation="false">...</button>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td style="height: 5px" colspan="2"></td>
                                                    </tr>
                                                    <tr>
                                                        <td style="height: 5px" colspan="2"></td>
                                                    </tr>
                                                    <tr>
                                                        <%--<td class="lbl">Bal Qty</td>
<td>
<asp:DropDownList runat="server" ID="cboBalQty" CssClass="txtbox" TabIndex="11" Width="104">
<asp:ListItem Value="0">All</asp:ListItem>
<asp:ListItem Value="1">>0</asp:ListItem>
<asp:ListItem Value="2">=0</asp:ListItem>
</asp:DropDownList>
</td>--%>
                                                    </tr>
                                                </tbody>
                                            </table>
                                        </td>
                                        <!--End Left-->
                                        <!--Right-->
                                        <td valign="top" width="426">
                                            <table cellspacing="0" cellpadding="0" width="426" border="0">
                                                <tbody>
                                                    <tr>
                                                        <td style="width: 269px" class="lbl">WOStatus</td>
                                                        <td>
                                                            <asp:DropDownList ID="cboWoStatus" TabIndex="12" runat="server" CssClass="txtbox">
                                                                <asp:ListItem Value="-1">All</asp:ListItem>
                                                                <asp:ListItem Value="0" Text="Open"></asp:ListItem>
                                                                <asp:ListItem Value="1" Text="Completed"></asp:ListItem>
                                                            </asp:DropDownList>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td colspan="2" height="5"></td>
                                                    </tr>
                                                    <tr>
                                                        <td style="width: 269px" class="lbl">Date To</td>
                                                        <td width="157">
                                                            <asp:TextBox ID="txtDtTo" TabIndex="5" runat="server" Enabled="false" MaxLength="50" CssClass="txtbox_disable"></asp:TextBox>&nbsp;
                                                            <button id="btnDtTo" class="btn" tabindex="6" type="reset" causesvalidation="false">...</button>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td colspan="2" height="5"></td>
                                                    </tr>
                                                    <tr>
                                                        <td colspan="2" height="5"></td>
                                                    </tr>
                                                    <tr>
                                                        <%--<TD style="WIDTH: 269px" class="lbl">WOStatus</TD><TD><asp:DropDownList id="cboWoStatus" tabIndex=12 runat="server" CssClass="txtbox">
<asp:ListItem Value="-1">All</asp:ListItem>
<asp:ListItem Value="0" Text="Open"></asp:ListItem>
<asp:ListItem Value="1" Text="Completed"></asp:ListItem>
</asp:DropDownList> </TD>--%>
                                                    </tr>
                                                </tbody>
                                            </table>
                                        </td>
                                        <!--End Right-->
                                    </tr>
                                </tbody>
                            </table>
                        </td>
                    </tr>
                    <!--End Top-->
                    <tr>
                        <td height="20"></td>
                    </tr>
                    <!--middle-->
                    <tr>
                        <td>
                            <table cellspacing="0" cellpadding="0" width="853" border="0">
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
                    <!--End Middle-->
                    <tr>
                        <td height="20"></td>
                    </tr>
                    <!--middle-->
                    <tr>
                        <td>
                            <asp:UpdatePanel ID="UplCtrl" runat="server" UpdateMode="Conditional">
                                <ContentTemplate>
                                    <table border="0" cellpadding="0" cellspacing="0" width="853">
                                        <tr>
                                            <td align="right">
                                                <asp:Button ID="btnSearch" runat="server" CssClass="btn" Text="Search" Width="55" TabIndex="11" OnClientClick="return fnvalidate();"></asp:Button></td>
                                            <td>
                                                <asp:Button ID="btnClear" runat="server" CssClass="btn" Text="Clear" Width="55" TabIndex="12" OnClientClick="return fnWkClear();"></asp:Button></td>
                                        </tr>
                                        <tr>
                                            <td colspan="4"></td>
                                        </tr>
                                        <tr>
                                            <td align="left">
                                                <dxe:ASPxButton ID="btnSCW" ClientInstanceName="btnSCW" runat="server" Text="Show Customization Window" UseSubmitBehavior="false" AutoPostBack="false">
                                                    <ClientSideEvents Click="btnSCW_Click" />
                                                </dxe:ASPxButton>
                                            </td>
                                        </tr>
                                    </table>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>
                    </tr>
                    <!--End Middle-->
                    <tr>
                        <td height="20"></td>
                    </tr>
                    <!--middle-->
                    <tr>
                        <td>
                            <asp:UpdatePanel ID="UplPurOrder" runat="server" UpdateMode="Conditional">
                                <ContentTemplate>
                                    <table border="0" cellpadding="0" cellspacing="0" width="1000">
                                        <tr>
                                            <td>
                                                <dxwgv:ASPxGridView ID="gvwWorkOrderReg" ClientInstanceName="gvwWorkOrderReg" AutoGenerateColumns="false" KeyFieldName="(None)" Width="1000" runat="server">
                                                    <Columns>

                                                        <dxwgv:GridViewDataTextColumn Caption="S.NO" Visible="true" VisibleIndex="0" Width="40px">
                                                        </dxwgv:GridViewDataTextColumn>

                                                        <dxwgv:GridViewDataColumn FieldName="Branch" Caption="Branch" Visible="true" VisibleIndex="1" Width="190px">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Left"></CellStyle>
                                                        </dxwgv:GridViewDataColumn>

                                                        <dxwgv:GridViewDataColumn FieldName="WoNo" Caption="WO.No" Visible="true" VisibleIndex="2" Width="53px">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Left"></CellStyle>
                                                        </dxwgv:GridViewDataColumn>

                                                        <dxwgv:GridViewDataColumn FieldName="WoYear" Caption="Year" Visible="true" VisibleIndex="3" Width="50px">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Left"></CellStyle>
                                                        </dxwgv:GridViewDataColumn>

                                                        <dxwgv:GridViewDataDateColumn FieldName="WoDate" Caption="Date" Visible="true" VisibleIndex="4" Width="90px" PropertiesDateEdit-DisplayFormatString="dd-MMM-yyyy" Settings-AllowAutoFilter="False">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Left"></CellStyle>
                                                        </dxwgv:GridViewDataDateColumn>

                                                        <dxwgv:GridViewDataColumn FieldName="ItemCode" Caption="Part Number" Visible="true" VisibleIndex="5" Width="80px">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Left"></CellStyle>
                                                        </dxwgv:GridViewDataColumn>

                                                        <dxwgv:GridViewDataColumn FieldName="Item" Caption="Item" Visible="true" VisibleIndex="6" Width="310px">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Left"></CellStyle>
                                                        </dxwgv:GridViewDataColumn>

                                                        <dxwgv:GridViewDataColumn FieldName="Quantity" Caption="Qty" Visible="true" VisibleIndex="7" Width="90px">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Right"></CellStyle>
                                                        </dxwgv:GridViewDataColumn>

                                                        <dxwgv:GridViewDataColumn FieldName="UOM" Caption="UOM" Visible="true" VisibleIndex="8" Width="90px">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Left"></CellStyle>
                                                        </dxwgv:GridViewDataColumn>

                                                        <dxwgv:GridViewDataColumn FieldName="JobQty" Caption="JobQty" Visible="true" VisibleIndex="9" Width="90px">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Right"></CellStyle>
                                                        </dxwgv:GridViewDataColumn>

                                                        <dxwgv:GridViewDataColumn FieldName="BalQty" Caption="BalQty" Visible="true" VisibleIndex="10" Width="90px">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Right"></CellStyle>
                                                        </dxwgv:GridViewDataColumn>

                                                        <dxwgv:GridViewDataColumn FieldName="WoStatus" Caption="Status" Visible="true" VisibleIndex="11" Width="100px">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Left"></CellStyle>
                                                        </dxwgv:GridViewDataColumn>

                                                    </Columns>
                                                    <Settings ShowFooter="true" ShowFilterBar="Visible" ShowFilterRowMenu="true" ShowFilterRow="true" ShowGroupPanel="true" ShowHeaderFilterButton="true" />
                                                    <SettingsBehavior ColumnResizeMode="Control" />
                                                    <settingscustomizationwindow enabled="True" />
                                                    <ClientSideEvents CustomizationWindowCloseUp="grid_CustomizationWindowCloseUp" />
                                                </dxwgv:ASPxGridView>
                                            </td>
                                        </tr>
                                    </table>
                                </ContentTemplate>

                                <Triggers>
                                    <asp:AsyncPostBackTrigger ControlID="btnSearch" EventName="Click" />
                                    <asp:AsyncPostBackTrigger ControlID="btnClear" EventName="Click" />
                                </Triggers>
                            </asp:UpdatePanel>
                        </td>
                    </tr>
                    <!--End Middle-->
                    <tr>
                        <td height="20"></td>
                    </tr>
                    <tr>
                        <td align="center">
                            <asp:Label ID="lblerrmsg" runat="server" CssClass="error_msg" Text=""></asp:Label></td>
                    </tr>
                </tbody>
            </table>
        </ContentTemplate>
    </asp:UpdatePanel>

</asp:Content>

