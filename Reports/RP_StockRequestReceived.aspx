<%@ Page Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false" CodeFile="RP_StockRequestReceived.aspx.vb" Inherits="Reports_RP_StockRequestReceived" Title="Stock Request Received" %>

<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dxw" %>

<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dxtc" %>

<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dxwgv" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <br />
    <script language="javascript" type="text/javascript" src="../js/ideavalidation.js"></script>
    <script language="javascript" type="text/javascript" src="../js/calendar.js"></script>
    <script language='javascript' type="text/javascript" src="../js/calendar-en.js"></script>
    <script language='javascript' type="text/javascript" src="../js/calendar-setup.js"></script>
    <script language='javascript' type="text/javascript" src="../js/calendar1.js"></script>
    <script language="javascript" type="text/javascript" src="../js/StockRequestReceived.js"></script>
    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
    <asp:UpdatePanel ID="UPlStockRequest" UpdateMode="Conditional" runat="server" ChildrenAsTriggers="false">
        <ContentTemplate>
            <table border="0" cellpadding="0" cellspacing="0" width="1500" align="center" class="bor_table">
                <tr>
                    <td class="head">Stock Request Received</td>
                </tr>
                <tr>
                    <td height="15"></td>
                </tr>
                <tr>
                    <td>
                        <asp:HiddenField ID="hidCurrDt" runat="server" />
                        <asp:HiddenField ID="hidFinStartDate" runat="server" />
                        <asp:HiddenField ID="hidFinEndDate" runat="server" />
                        <asp:HiddenField ID="hidDefaultEndDate" runat="server" />
                        <asp:HiddenField ID="hidClear" runat="server" />
                    </td>
                </tr>
                <!--Top-->
                <tr>
                    <td>
                        <table border="0" cellpadding="0" cellspacing="0" width="853">
                            <tr>
                                <!--Left-->
                                <td width="427" valign="top">
                                    <table border="0" cellpadding="0" cellspacing="0" width="427">
                                        <tr>
                                            <td class="lbl" width="70">Rq From</td>
                                            <td width="157">
                                                <asp:TextBox ID="txtDtFrom" TabIndex="1" runat="server" CssClass="txtbox_disable" MaxLength="50" Enabled="false"></asp:TextBox>&nbsp;
                                                <button id="btnDtFrom" class="btn" tabindex="2" type="reset" causesvalidation="false">...</button>
                                                <%--<input id="txtDtFrom" class="txtbox_disable" type="text" runat="server" readonly="readonly" MaxLength="50" tabindex="1" />&nbsp;<button id="btnDtFrom" class="btn" type="reset" causesvalidation="false" tabindex="2">...</button>--%>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td height="5" colspan="2"></td>
                                        </tr>
                                        <tr>
                                            <td class="lbl">Branch</td>
                                            <td>
                                                <asp:UpdatePanel ID="uplBranch" runat="server" UpdateMode="Conditional">
                                                    <ContentTemplate>
                                                        <asp:DropDownList ID="cboBranch" TabIndex="5" runat="server" Width="200" CssClass="txtbox"></asp:DropDownList>
                                                    </ContentTemplate>
                                                </asp:UpdatePanel>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td height="5" colspan="2"></td>
                                        </tr>
                                        <tr>
                                            <td class="lbl">Rq.Status</td>
                                            <td>
                                                <asp:DropDownList ID="cboRqStatus" TabIndex="7" runat="server" Width="200" CssClass="txtbox">
                                                    <asp:ListItem Selected="True" Value="-1" Text="ALL"></asp:ListItem>
                                                    <asp:ListItem Value="0" Text="Open"></asp:ListItem>
                                                    <asp:ListItem Value="1" Text="Completed"></asp:ListItem>
                                                    <asp:ListItem Value="2" Text="Cancelled"></asp:ListItem>
                                                    <asp:ListItem Value="3" Text="ShortClosed"></asp:ListItem>
                                                </asp:DropDownList>
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                                <!--End Left-->
                                <!--Right-->
                                <td width="426" valign="top">
                                    <table border="0" cellpadding="0" cellspacing="0" width="426">
                                        <tr>
                                            <td class="lbl" width="70">Rq To</td>
                                            <td width="157">
                                                <asp:TextBox ID="txtDtTo" TabIndex="3" runat="server" CssClass="txtbox_disable" MaxLength="50" Enabled="false"></asp:TextBox>&nbsp;
                                                <button id="btnDtTo" class="btn" tabindex="4" type="reset" causesvalidation="false">...</button>
                                                <%--<input id="txtDtTo" class="txtbox_disable" type="text" runat="server" readonly="readonly" maxlength="50" tabindex="3" />&nbsp;<button id="btnDtTo" class="btn" type="reset" causesvalidation="false" tabindex="4">...</button>--%>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td height="5" colspan="2"></td>
                                        </tr>
                                        <tr>
                                            <td class="lbl">Bal.Qty</td>
                                            <td>
                                                <asp:DropDownList ID="cboBalQty" TabIndex="6" runat="server" Width="200" CssClass="txtbox">
                                                    <asp:ListItem Selected="True" Value="-1" Text="ALL"></asp:ListItem>
                                                    <asp:ListItem Value="1" Text=">0"></asp:ListItem>
                                                    <asp:ListItem Value="2" Text="=0"></asp:ListItem>
                                                </asp:DropDownList></td>
                                        </tr>
                                    </table>
                                </td>
                                <!--End Right-->
                            </tr>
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
                        <asp:UpdatePanel ID="UplCtrl" runat="server" UpdateMode="Conditional">
                            <ContentTemplate>
                                <table border="0" cellpadding="0" cellspacing="0" width="853">
                                    <tr>
                                        <td align="right">
                                            <asp:Button ID="btnSearch" runat="server" CssClass="btn" Text="Search" Width="55" TabIndex="8" OnClientClick="return fnvalidate();"></asp:Button></td>
                                        <td>
                                            <asp:Button ID="btnClear" runat="server" CssClass="btn" Text="Clear" Width="55" TabIndex="9" OnClientClick="fnClear();"></asp:Button></td>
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
                        <asp:UpdatePanel ID="UplSR" runat="server" UpdateMode="Conditional">
                            <ContentTemplate>
                                <table border="0" cellpadding="0" cellspacing="0" width="1500">
                                    <tr>
                                        <td>
                                            <dxwgv:ASPxGridView ID="gvwStockRequest" ClientInstanceName="gvwStockRequest" AutoGenerateColumns="false" KeyFieldName="StockRequestDetailID" runat="server" Width="1500">
                                                <Columns>

                                                    <dxwgv:GridViewDataTextColumn Caption="S.NO" Visible="true" VisibleIndex="0" Width="30px">
                                                    </dxwgv:GridViewDataTextColumn>
                                                    <dxwgv:GridViewDataColumn FieldName="StockRequestDetailID" Caption="RqDID" Visible="False" VisibleIndex="1" Width="30px">
                                                    </dxwgv:GridViewDataColumn>
                                                    <dxwgv:GridViewDataColumn FieldName="StockRequestID" Caption="RqID" Visible="False" VisibleIndex="2" Width="30px">
                                                    </dxwgv:GridViewDataColumn>
                                                    <dxwgv:GridViewDataColumn FieldName="RqFrom" Caption="Rq From" Visible="true" VisibleIndex="3" Width="120px">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                        <CellStyle HorizontalAlign="Left"></CellStyle>
                                                    </dxwgv:GridViewDataColumn>
                                                    <dxwgv:GridViewDataColumn FieldName="RqNo" Caption="Rq No" Visible="true" VisibleIndex="4" Width="50px">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                        <CellStyle HorizontalAlign="Left"></CellStyle>
                                                    </dxwgv:GridViewDataColumn>
                                                    <dxwgv:GridViewDataDateColumn FieldName="RqDate" Caption="Rq Date" Visible="true" VisibleIndex="5" Width="75px" PropertiesDateEdit-DisplayFormatString="dd-MMM-yyyy" Settings-AllowAutoFilter="False">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                        <CellStyle HorizontalAlign="Left"></CellStyle>
                                                    </dxwgv:GridViewDataDateColumn>
                                                    <dxwgv:GridViewDataColumn FieldName="RqTo" Caption="Rq To" Visible="true" VisibleIndex="6" Width="120px">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                        <CellStyle HorizontalAlign="Left"></CellStyle>
                                                    </dxwgv:GridViewDataColumn>
                                                    <dxwgv:GridViewDataColumn FieldName="RqBy" Caption="Rq By" Visible="true" VisibleIndex="7" Width="100px">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                        <CellStyle HorizontalAlign="Left"></CellStyle>
                                                    </dxwgv:GridViewDataColumn>
                                                    <dxwgv:GridViewDataColumn FieldName="Purpose" Caption="Purpose" Visible="true" VisibleIndex="8" Width="140px">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                        <CellStyle HorizontalAlign="Left"></CellStyle>
                                                    </dxwgv:GridViewDataColumn>
                                                    <dxwgv:GridViewDataColumn FieldName="PartNum" Caption="Part Num" Visible="true" VisibleIndex="9" Width="150px">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                        <CellStyle HorizontalAlign="Left"></CellStyle>
                                                    </dxwgv:GridViewDataColumn>
                                                    <dxwgv:GridViewDataColumn FieldName="Item" Caption="Item" Visible="true" VisibleIndex="10" Width="160px">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                        <CellStyle HorizontalAlign="Left"></CellStyle>
                                                    </dxwgv:GridViewDataColumn>
                                                    <dxwgv:GridViewDataColumn FieldName="RqQty" Caption="Rq.Qty" Visible="true" VisibleIndex="11" Width="70px">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                        <CellStyle HorizontalAlign="Right"></CellStyle>
                                                    </dxwgv:GridViewDataColumn>
                                                    <dxwgv:GridViewDataColumn FieldName="DlvdQty" Caption="DlvdQty" Visible="true" VisibleIndex="12" Width="70px">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                        <CellStyle HorizontalAlign="Right"></CellStyle>
                                                    </dxwgv:GridViewDataColumn>
                                                    <dxwgv:GridViewDataColumn FieldName="BalQty" Caption="Bal.Qty" Visible="true" VisibleIndex="13" Width="70px">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                        <CellStyle HorizontalAlign="Right"></CellStyle>
                                                    </dxwgv:GridViewDataColumn>
                                                    <dxwgv:GridViewDataDateColumn FieldName="DueDate" Caption="DueDate" Visible="true" VisibleIndex="14" Width="75px" PropertiesDateEdit-DisplayFormatString="dd-MMM-yyyy" Settings-AllowAutoFilter="false">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                        <CellStyle HorizontalAlign="Left"></CellStyle>
                                                    </dxwgv:GridViewDataDateColumn>
                                                    <dxwgv:GridViewDataColumn FieldName="RqStatus" Caption="Rq.Status" Visible="true" VisibleIndex="15" Width="100px">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                        <CellStyle HorizontalAlign="Left"></CellStyle>
                                                    </dxwgv:GridViewDataColumn>
                                                </Columns>
                                                <Templates>
                                                    <DetailRow>
                                                        <dxtc:ASPxPageControl ID="pclStockRequest" runat="server">
                                                            <TabPages>
                                                                <dxtc:TabPage Text="Details" Visible="true">
                                                                    <ContentCollection>
                                                                        <dxw:ContentControl runat="server">
                                                                            <dxwgv:ASPxGridView ID="gvwStockOut" ClientInstanceName="gvwStockOut" AutoGenerateColumns="false" OnBeforePerformDataSelect="sbStockOut" Width="950" runat="server">
                                                                                <Columns>
                                                                                    <dxwgv:GridViewDataColumn FieldName="OutBr" Caption="OutBr" Visible="true" VisibleIndex="0" Width="150px">
                                                                                        <HeaderStyle HorizontalAlign="Center" />
                                                                                        <CellStyle HorizontalAlign="Left"></CellStyle>
                                                                                    </dxwgv:GridViewDataColumn>

                                                                                    <dxwgv:GridViewDataColumn FieldName="OutNo" Caption="OutNo" Visible="true" VisibleIndex="1" Width="50px">
                                                                                        <HeaderStyle HorizontalAlign="Center" />
                                                                                        <CellStyle HorizontalAlign="Left"></CellStyle>
                                                                                    </dxwgv:GridViewDataColumn>

                                                                                    <dxwgv:GridViewDataDateColumn FieldName="OutDt" Caption="OutDt" Visible="true" VisibleIndex="2" Width="100px" PropertiesDateEdit-DisplayFormatString="dd-MMM-yyyy">
                                                                                        <HeaderStyle HorizontalAlign="Center" />
                                                                                        <CellStyle HorizontalAlign="Left"></CellStyle>
                                                                                    </dxwgv:GridViewDataDateColumn>

                                                                                    <dxwgv:GridViewDataColumn FieldName="SbIncharge" Caption="Incharge" Visible="true" VisibleIndex="3" Width="170px">
                                                                                        <HeaderStyle HorizontalAlign="Center" />
                                                                                        <CellStyle HorizontalAlign="Left"></CellStyle>
                                                                                    </dxwgv:GridViewDataColumn>

                                                                                    <dxwgv:GridViewDataColumn FieldName="Transport" Caption="Transport" Visible="true" VisibleIndex="4" Width="130px">
                                                                                        <HeaderStyle HorizontalAlign="Center" />
                                                                                        <CellStyle HorizontalAlign="Left"></CellStyle>
                                                                                    </dxwgv:GridViewDataColumn>

                                                                                    <dxwgv:GridViewDataColumn FieldName="FormJJNo" Caption="FormJJNo" Visible="true" VisibleIndex="5" Width="50px">
                                                                                        <HeaderStyle HorizontalAlign="Center" />
                                                                                        <CellStyle HorizontalAlign="Left"></CellStyle>
                                                                                    </dxwgv:GridViewDataColumn>

                                                                                    <dxwgv:GridViewDataColumn FieldName="OutQty" Caption="OutQty" Visible="true" VisibleIndex="6" Width="70px">
                                                                                        <HeaderStyle HorizontalAlign="Center" />
                                                                                        <CellStyle HorizontalAlign="Right"></CellStyle>
                                                                                    </dxwgv:GridViewDataColumn>

                                                                                    <dxwgv:GridViewDataColumn FieldName="InQty" Caption="InQty" Visible="true" VisibleIndex="7" Width="70px">
                                                                                        <HeaderStyle HorizontalAlign="Center" />
                                                                                        <CellStyle HorizontalAlign="Right"></CellStyle>
                                                                                    </dxwgv:GridViewDataColumn>

                                                                                    <dxwgv:GridViewDataColumn FieldName="InNo" Caption="InNo" Visible="true" VisibleIndex="8" Width="50px">
                                                                                        <HeaderStyle HorizontalAlign="Center" />
                                                                                        <CellStyle HorizontalAlign="Left"></CellStyle>
                                                                                    </dxwgv:GridViewDataColumn>

                                                                                    <dxwgv:GridViewDataDateColumn FieldName="InDt" Caption="InDt" Visible="true" VisibleIndex="9" Width="120px" PropertiesDateEdit-DisplayFormatString="dd-MMM-yyyy">
                                                                                        <HeaderStyle HorizontalAlign="Center" />
                                                                                        <CellStyle HorizontalAlign="Left"></CellStyle>
                                                                                    </dxwgv:GridViewDataDateColumn>

                                                                                    <dxwgv:GridViewDataColumn FieldName="RqIncharge" Caption="Incharge" Visible="true" VisibleIndex="10" Width="180px">
                                                                                        <HeaderStyle HorizontalAlign="Center" />
                                                                                        <CellStyle HorizontalAlign="Left"></CellStyle>
                                                                                    </dxwgv:GridViewDataColumn>
                                                                                </Columns>

                                                                            </dxwgv:ASPxGridView>
                                                                        </dxw:ContentControl>
                                                                    </ContentCollection>
                                                                </dxtc:TabPage>
                                                            </TabPages>

                                                            <TabPages>
                                                                <dxtc:TabPage Text="Stock" Visible="true">
                                                                    <ContentCollection>
                                                                        <dxw:ContentControl runat="server">
                                                                            <dxwgv:ASPxGridView ID="gvwStock" Caption="Stock" ClientInstanceName="gvwStock" AutoGenerateColumns="true" runat="server">
                                                                            </dxwgv:ASPxGridView>
                                                                        </dxw:ContentControl>
                                                                    </ContentCollection>
                                                                </dxtc:TabPage>
                                                            </TabPages>
                                                        </dxtc:ASPxPageControl>
                                                    </DetailRow>
                                                </Templates>
                                                <Settings ShowFooter="True" ShowFilterBar="Visible" ShowFilterRowMenu="True" ShowFilterRow="True" ShowGroupPanel="True" ShowHeaderFilterButton="True"/>
                                                <SettingsBehavior ColumnResizeMode="Control" />
                                                <SettingsDetail ShowDetailRow="True" AllowOnlyOneMasterRowExpanded="True" ExportMode="All" />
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
                        <asp:Label ID="lblerrmsg" CssClass="error_msg" runat="server" Text=""></asp:Label></td>
                </tr>

            </table>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>

