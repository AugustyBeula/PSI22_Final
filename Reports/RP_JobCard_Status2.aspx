<%@ Page Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false" CodeFile="RP_JobCard_Status2.aspx.vb" Inherits="Reports_RP_ProductionReport1" Title="Job Card Status" %>

<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dxtc" %>

<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dxwgv" %>



<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dxe" %>

<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dxw" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script language='JavaScript' src="../js/RP_ProductionReport.js?v=1" type='text/javascript'></script>
    <script language="javascript" type="text/javascript" src="../js/ideavalidation.js"></script>
    <script language="javascript" type="text/javascript" src="../js/calendar.js"></script>
    <script language="javascript" type="text/javascript" src="../js/calendar-en.js"></script>
    <script language="javascript" type="text/javascript" src="../js/calendar-setup.js"></script>
    <script language="javascript" type="text/javascript" src="../js/calendar1.js"></script>
    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
    <asp:UpdatePanel ID="UplWorkOrReg" runat="server" UpdateMode="Conditional" ChildrenAsTriggers="false">
        <ContentTemplate>
            <table border="0" cellpadding="0" cellspacing="0" width="800" align="center" class="bor_table">
                <tr>
                    <td height="15"></td>
                </tr>
                <tr>
                    <td class="head">Production Report</td>
                </tr>
                <tr>
                    <td height="15"></td>
                </tr>
                <tr>
                    <td>
                        <asp:HiddenField ID="hidSuppName" runat="server" />
                        <asp:HiddenField ID="hidSuppID" runat="server" />
                        <asp:HiddenField ID="hidCurrDt" runat="server" />
                        <asp:HiddenField ID="hidFinStartDate" runat="server" />
                        <asp:HiddenField ID="hidFinEndDate" runat="server" />
                        <asp:HiddenField ID="hidDefaultEndDate" runat="server" />
                        <asp:HiddenField ID="hidClear" runat="server" />
                    </td>
                </tr>
                <tr>
                    <td>
                        <table border="0" cellpadding="0" cellspacing="0" width="853">
                            <tr>
                                <!--Left-->
                                <td width="427" valign="top">
                                    <table border="0" cellpadding="0" cellspacing="0" width="427">
                                        <tr>
                                            <td height="5" colspan="2"></td>
                                        </tr>
                                        <tr>
                                            <td height="5" colspan="2"></td>
                                        </tr>
                                        <tr>
                                            <%--<td class="lbl">JobStatus</td>
<td><asp:DropDownList ID="cboJobStatus" TabIndex="12" runat="server" CssClass="txtbox">
<asp:ListItem Value="-1">All</asp:ListItem>
<asp:ListItem Value="0" Text="Open"></asp:ListItem>
<asp:ListItem Value="1" Text="Completed"></asp:ListItem>
</asp:DropDownList></td>--%>
                                            <td width="426" valign="top">
                                                <table border="0" cellpadding="0" cellspacing="0" width="426">
                                                    <tr>
                                                        <td height="25" colspan="2"></td>
                                                    </tr>
                                                    <tr>
                                                        <td class="lbl">Date From</td>
                                                        <td>
                                                            <asp:TextBox ID="txtDtFrom" TabIndex="3" runat="server" CssClass="txtbox_disable" MaxLength="50" Enabled="false"></asp:TextBox>&nbsp;
                                                            <button id="btnDtFrom" class="btn" tabindex="4" type="reset" causesvalidation="false">...</button>
                                                        </td>
                                                        <td class="lbl">Date To</td>
                                                        <td width="157">
                                                            <asp:TextBox ID="txtDtTo" TabIndex="5" runat="server" CssClass="txtbox_disable" MaxLength="50" Enabled="false"></asp:TextBox>&nbsp;
                                                            <button id="btnDtTo" class="btn" tabindex="6" type="reset" causesvalidation="false">...</button>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td height="5" colspan="2"></td>
                                                    </tr>
                                                    <tr>
                                                        <td align="right">
                                                            <asp:Button ID="btnSearch" runat="server" CssClass="btn" Text="Search" Width="55" TabIndex="11" OnClientClick="return fnvalidate();"></asp:Button></td>
                                                        <td>
                                                            <asp:Button ID="btnClear" runat="server" CssClass="btn" Text="Clear" Width="55" TabIndex="12" OnClientClick="return fnClearProductionReport();"></asp:Button></td>
                                                    </tr>
                                                </table>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td height="5" colspan="2"></td>
                                        </tr>
                                    </table>
                                    <table border="0" cellpadding="0" cellspacing="0" width="427">
                                        <tr>
                                            <td height="5" colspan="2"></td>
                                        </tr>
                                    </table>
                                </td>
                                <!--End Left-->
                                <!--Right-->
                                <!--End Right-->
                            </tr>
                        </table>

                    </td>
                </tr>
                <tr>
                    <td>
                        <table border="0" cellpadding="0" cellspacing="0" width="800">
                            <tr>
                                <td>
                                    <td>
                                        <asp:UpdatePanel ID="UplGrid" runat="server" UpdateMode="Conditional">
                                            <ContentTemplate>
                                                <dxwgv:ASPxGridView ID="gvwJobItems" runat="server" AutoGenerateColumns="false" KeyFieldName="JobID" SettingsPager-PageSize="10" ClientInstanceName="gvwJobItems" Width="100%">
                                                    <Columns>
                                                        <dxwgv:GridViewDataColumn FieldName="JobType" Caption="JobType" VisibleIndex="0" Width="60">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Left"></CellStyle>
                                                        </dxwgv:GridViewDataColumn>
                                                        <dxwgv:GridViewDataColumn FieldName="JobNo" Caption="JobNo" VisibleIndex="1" Width="50">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Left"></CellStyle>
                                                        </dxwgv:GridViewDataColumn>
                                                        <dxwgv:GridViewDataDateColumn FieldName="Date" Caption="Date" PropertiesDateEdit-DisplayFormatString="dd-MMM-yyyy" VisibleIndex="2" Width="90" 
Settings-AllowAutoFilter="False">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Left"></CellStyle>
                                                        </dxwgv:GridViewDataDateColumn>
                                                        <dxwgv:GridViewDataColumn FieldName="Against" Caption="Against" VisibleIndex="3" Width="80">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Left"></CellStyle>
                                                        </dxwgv:GridViewDataColumn>
                                                        <dxwgv:GridViewDataColumn FieldName="Ag.Ref" Caption="Ag.Ref" VisibleIndex="4" Width="60">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Left"></CellStyle>
                                                        </dxwgv:GridViewDataColumn>
                                                        <dxwgv:GridViewDataColumn FieldName="Customer" Caption="Customer" VisibleIndex="5" Width="200">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Left"></CellStyle>
                                                        </dxwgv:GridViewDataColumn>
                                                        <dxwgv:GridViewDataColumn FieldName="Prep.By" Caption="Prep.By" VisibleIndex="6" Width="70">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Left"></CellStyle>
                                                        </dxwgv:GridViewDataColumn>
                                                        <dxwgv:GridViewDataColumn FieldName="Appvd?" Caption="Approval" VisibleIndex="7" Width="200">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Left"></CellStyle>
                                                        </dxwgv:GridViewDataColumn>
                                                        <dxwgv:GridViewDataColumn FieldName="Appvd By" Caption="AppvdBy" VisibleIndex="8" Width="200">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Left"></CellStyle>
                                                        </dxwgv:GridViewDataColumn>
                                                        <dxwgv:GridViewDataColumn FieldName="Appvd.Dt" Caption="Appvd.Dte" VisibleIndex="9" Width="90" 
Settings-AllowAutoFilter="False">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Left"></CellStyle>
                                                        </dxwgv:GridViewDataColumn>
                                                        <dxwgv:GridViewDataTextColumn FieldName="JobID" Caption="JobID" VisibleIndex="10" Visible="false" Width="60">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Left"></CellStyle>
                                                        </dxwgv:GridViewDataTextColumn>
                                                    </Columns>
                                                    <Templates>
                                                        <DetailRow>
                                                            <dxtc:ASPxPageControl ID="pclProductionReport" runat="server" EnableCallBacks="true">
                                                                <TabPages>
                                                                    <dxtc:TabPage Text="JobItem" Visible="true">
                                                                        <ContentCollection>
                                                                            <dxw:ContentControl runat="server">
                                                                                <dxwgv:ASPxGridView ID="gvwStages" runat="server" AutoGenerateColumns="true" KeyFieldName="JobID" OnBeforePerformDataSelect="sbStages">
                                                                                    <%--<Columns>                   
                    <dxwgv:GridViewDataTextColumn FieldName="JobID" Caption="JobID" VisibleIndex="0"  Width="100">
                    <HeaderStyle HorizontalAlign="Center" />
                    <CellStyle HorizontalAlign="Left"></CellStyle>
                    </dxwgv:GridViewDataTextColumn>
                     <dxwgv:GridViewDataHyperLinkColumn FieldName="Qty" Caption="Qty" VisibleIndex="1" Width="60">                    
                    <HeaderStyle HorizontalAlign="Center" />
                    <CellStyle HorizontalAlign="Right"></CellStyle>
                    <DataItemTemplate>                    
                    <asp:HyperLink ID="aQty" runat="server" Text='<%#Eval("Qty")%>' Target="_blank">                  
                    </asp:HyperLink>
                    </DataItemTemplate>                   
                    </dxwgv:GridViewDataHyperLinkColumn>
                   </Columns>--%>
                                                                                    <SettingsDetail IsDetailGrid="true" />
                                                                                    <SettingsBehavior ColumnResizeMode="Control" />
                                                                                </dxwgv:ASPxGridView>
                                                                            </dxw:ContentControl>
                                                                        </ContentCollection>
                                                                    </dxtc:TabPage>
                                                                    <dxtc:TabPage Text="RMItem" Visible="true">
                                                                        <ContentCollection>
                                                                            <dxw:ContentControl runat="server">
                                                                                <dxwgv:ASPxGridView ID="gvwRMItems" runat="server" AutoGenerateColumns="false" OnBeforePerformDataSelect="sbRMItems" Width="100%">
                                                                                    <Columns>
                                                                                        <dxwgv:GridViewDataTextColumn FieldName="Stage" Caption="Stage" VisibleIndex="0" Width="100">
                                                                                            <HeaderStyle HorizontalAlign="Center" />
                                                                                            <CellStyle HorizontalAlign="Left"></CellStyle>
                                                                                        </dxwgv:GridViewDataTextColumn>
                                                                                        <dxwgv:GridViewDataTextColumn FieldName="RM Item" Caption="RM Item" VisibleIndex="1" Width="200">
                                                                                            <HeaderStyle HorizontalAlign="Center" />
                                                                                            <CellStyle HorizontalAlign="Left"></CellStyle>
                                                                                        </dxwgv:GridViewDataTextColumn>
                                                                                        <dxwgv:GridViewDataTextColumn FieldName="PlanQty" Caption="Plan.Qty" VisibleIndex="2" Width="60">
                                                                                            <HeaderStyle HorizontalAlign="Center" />
                                                                                            <CellStyle HorizontalAlign="Right"></CellStyle>
                                                                                        </dxwgv:GridViewDataTextColumn>
                                                                                        <dxwgv:GridViewDataTextColumn FieldName="IssQty" Caption="IssQty" VisibleIndex="3" Width="60">
                                                                                            <HeaderStyle HorizontalAlign="Center" />
                                                                                            <CellStyle HorizontalAlign="Right"></CellStyle>
                                                                                        </dxwgv:GridViewDataTextColumn>
                                                                                        <%--      <dxwgv:GridViewDataHyperLinkColumn FieldName="IssQty" Caption="Iss.Qty" VisibleIndex="2" Width="60">                    
                       <HeaderStyle HorizontalAlign="Center" />
                       <CellStyle HorizontalAlign="Right"></CellStyle>
                       <DataItemTemplate>
                       <asp:HyperLink ID="aIssQty" runat="server" Text='<%#Eval("IssQty")%>' Target="_blank">
                       </asp:HyperLink>
                       </DataItemTemplate>                   
                       </dxwgv:GridViewDataHyperLinkColumn>   --%>
                                                                                        <dxwgv:GridViewDataTextColumn FieldName="Rtn.Qty" Caption="Rtn.Qty" VisibleIndex="4" Width="60">
                                                                                            <HeaderStyle HorizontalAlign="Center" />
                                                                                            <CellStyle HorizontalAlign="Right"></CellStyle>
                                                                                        </dxwgv:GridViewDataTextColumn>
                                                                                        <dxwgv:GridViewDataTextColumn FieldName="Nett.Iss" Caption="Nett.Iss" VisibleIndex="5" Width="80">
                                                                                            <HeaderStyle HorizontalAlign="Center" />
                                                                                            <CellStyle HorizontalAlign="Left"></CellStyle>
                                                                                        </dxwgv:GridViewDataTextColumn>
                                                                                    </Columns>
                                                                                    <SettingsDetail IsDetailGrid="true" />
                                                                                    <SettingsBehavior ColumnResizeMode="Control" />
                                                                                </dxwgv:ASPxGridView>
                                                                            </dxw:ContentControl>
                                                                        </ContentCollection>
                                                                    </dxtc:TabPage>
                                                                </TabPages>
                                                            </dxtc:ASPxPageControl>
                                                        </DetailRow>
                                                    </Templates>
                                                    <Settings ShowFooter="True" ShowFilterRow="True" ShowFilterBar="Visible" ShowFilterRowMenu="True" ShowGroupPanel="True" ShowHeaderFilterButton="True"/>
                                                    <SettingsDetail ShowDetailRow="True" AllowOnlyOneMasterRowExpanded="True" ExportMode="All" />
                                                    <SettingsBehavior ColumnResizeMode="Control" />
                                                </dxwgv:ASPxGridView>
                                            </ContentTemplate>
                                        </asp:UpdatePanel>
                                    </td>
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
                <tr>
                    <td align="center">
                        <asp:Label runat="server" ID="lblErrMsg" CssClass="error_msg"></asp:Label></td>
                </tr>
                <tr>
                    <td height="15"></td>
                </tr>
            </table>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>

