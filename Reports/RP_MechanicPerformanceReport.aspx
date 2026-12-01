<%@ Page Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false" CodeFile="RP_MechanicPerformanceReport.aspx.vb" Inherits="Reports_RP_MechanicPerformanceReport" Title="Mechanic Performance Report" %>

<%@ Register Assembly="DevExpress.Web.v19.2" Namespace="DevExpress.Web"
    TagPrefix="dxe" %>
<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dxwgv" %>


<%@ Register TagPrefix="usrctrl" TagName="SearchList" Src="~/Usr_Ctrl/UsrCtrl_SearchListVer2.ascx" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <br />
    <script language='javascript' src="../js/RP_Date_RequestHandler.js" type="text/javascript"></script>
    <script language='javascript' src="../js/calendar.js" type="text/javascript"></script>
    <script language='javascript' src="../js/calendar-en.js" type="text/javascript"></script>
    <script language='javascript' src="../js/calendar-setup.js" type="text/javascript"></script>
    <script language='javascript' src="../js/calendar1.js" type="text/javascript"></script>
    <script language='javascript' src="../js/RP_DateCompare.js" type="text/javascript"></script>
    <script language="javascript" src="../js/RP_MechanicPerformanceReport.js" type="text/javascript">
    </script>
    <asp:ScriptManager ID="ScriptManager1" EnablePartialRendering="true" runat="server">
        <Services>
            <asp:ServiceReference Path="~/WebService/SearchList.asmx"></asp:ServiceReference>
        </Services>
    </asp:ScriptManager>
    <table border="0" cellpadding="0" cellspacing="0" width="1450" align="center" class="bor_table">
        <tr>
            <td class="head">Mechanic Performance Report</td>
        </tr>
        <tr>
            <td height="20">
                <asp:HiddenField ID="hidMechanicName" runat="server" />
                <asp:HiddenField ID="hidMechanic" runat="server" />
                <asp:HiddenField ID="hidFinStartDate" runat="server" />
                <asp:HiddenField ID="hidFinEndDate" runat="server" />
                <asp:HiddenField ID="hidDefaultEndDate" runat="server" />
                <asp:HiddenField ID="hid_Date" runat="server" />
                <asp:HiddenField ID="hidCurrDt" runat="server" />
            </td>
        </tr>
        <tr>
            <td>
                <table border="0" cellpadding="0" cellspacing="0" width="600" align="center">
                    <tr>
                        <td class="lbl">Completed Date From</td>
                        <td>
                            <input id="txtDtFrom" runat="server" borderwidth="1px" maxlength="50" width="90px" enabled="false" class="txtbox_date" type="text" readonly="readOnly" tabindex="1">&nbsp;
                            <button id="btnDtFrom" type="reset" causesvalidation="false" class="btn" tabindex="2">...</button>
                        </td>
                        <td class="lbl">To</td>
                        <td>
                            <input id="txtDtTo" runat="server" borderwidth="1px" maxlength="50" width="90px" enabled="false" class="txtbox_date" type="text" readonly="readOnly" tabindex="3">
                        </td>
                        <td>
                            <button id="btnDtTo" type="reset" causesvalidation="false" class="btn" tabindex="4">...</button>
                        </td>
                        <td class="lbl">Branch</td>
                        <td>
                            <asp:DropDownList ID="ddBranch" CssClass="txtbox" runat="server" TabIndex="5"></asp:DropDownList></td>
                    </tr>
                    <tr>
                        <td height="5" colspan="6"></td>
                    </tr>
                    <tr>
                        <td class="lbl">Mechanic</td>
                        <td>
                            <usrctrl:SearchList ID="usrctrlMechanic" UsrCtrlWidth="200" runat="server" ItemSelectedJsFn="fnExcutiveSelected();" TextOnChangeJSFn="fnCustomerClear();" UsrCtrlMaxLength="50" UsrCtrlListWidth="200" ListHeight="200" WebServiceName="SearchList" WebFunctionName="fnAllBranchExecutives" TabIndex="6"></usrctrl:SearchList>
                        </td>
                        <td class="lbl">InvDate From</td>
                        <td>
                            <input id="txtInvDateFrom" runat="server" borderwidth="1px" maxlength="50" width="90px" enabled="false" class="txtbox_date" type="text" readonly="readOnly" tabindex="6">
                        </td>
                        <td>
                            <button id="btnInvDtFrom" type="reset" causesvalidation="false" class="btn" tabindex="7">...</button>
                        </td>
                        <td class="lbl">InvDate To</td>
                        <td>
                            <input id="txtInvDateTo" runat="server" borderwidth="1px" maxlength="50" width="90px" enabled="false" class="txtbox_date" type="text" readonly="readOnly" tabindex="8">&nbsp;
                            <button id="btnInvDtTo" type="reset" causesvalidation="false" class="btn" tabindex="9">...</button>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td height="5"></td>
        </tr>
        <tr>
            <td>
                <table border="0" cellpadding="0" cellspacing="0" width="110" align="center">
                    <tr>
                        <td>
                            <asp:Button runat="server" ID="btnSearch" CssClass="btn" Text="Search" TabIndex="7" OnClientClick="return fnvalidate();"></asp:Button></td>
                        <td>
                            <asp:Button runat="server" ID="btnClear" CssClass="btn" Text="Clear" TabIndex="8"></asp:Button></td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td height="10"></td>
        </tr>
        <tr>
            <td align="center">
                <dxe:ASPxButton ID="btnExport" runat="server" HorizontalAlign="Center" Text="Export" TabIndex="9" AutoPostBack="true" Width="60px" Height="17px">
                </dxe:ASPxButton>
            </td>
        </tr>
        <tr>
            <td height="15"></td>
        </tr>
        <tr>
            <td align="center">

                <dxwgv:ASPxGridView ID="gvwMechanicPerformanceReportMaster" runat="server" AutoGenerateColumns="false" Width="1150" ClientInstanceName="gvwMechanicPerformanceReportMaster" KeyFieldName="Completed_ExecutiveID">
                    <Columns>
                        <%--        <dxwgv:GridViewDataColumn Caption ="S.No" Visible ="true" VisibleIndex="0" Width ="30px">
        <HeaderStyle HorizontalAlign ="center" />
        <CellStyle HorizontalAlign ="Center" >
        </CellStyle>
        </dxwgv:GridViewDataColumn>--%>
                        <dxwgv:GridViewDataColumn FieldName="Mechanic" Caption="Mechanic" Visible="true" VisibleIndex="0" Width="100">
                            <HeaderStyle HorizontalAlign="Center" />
                            <CellStyle HorizontalAlign="Left">
                            </CellStyle>
                        </dxwgv:GridViewDataColumn>
                        <dxwgv:GridViewDataColumn FieldName="Completed_ExecutiveID" Caption="Completed_ExecutiveID" Visible="false" VisibleIndex="1" Width="100">
                            <HeaderStyle HorizontalAlign="Center" />
                            <CellStyle HorizontalAlign="Left">
                            </CellStyle>
                        </dxwgv:GridViewDataColumn>
                        <dxwgv:GridViewDataColumn FieldName="#JobsCompleted" Caption="#Job Completed" Visible="true" VisibleIndex="2" Width="120">
                            <HeaderStyle HorizontalAlign="Center" />
                            <CellStyle HorizontalAlign="Center">
                            </CellStyle>
                        </dxwgv:GridViewDataColumn>
                        <dxwgv:GridViewDataColumn FieldName="T.Labour Amt" Caption="T.Labour Amount" Visible="true" VisibleIndex="3" Width="140">
                            <HeaderStyle HorizontalAlign="Center" />
                            <CellStyle HorizontalAlign="Right">
                            </CellStyle>
                        </dxwgv:GridViewDataColumn>
                        <dxwgv:GridViewDataColumn FieldName="T.Spare Amt" Caption="T.Spare Amount" Visible="true" VisibleIndex="4" Width="120">
                            <HeaderStyle HorizontalAlign="Center" />
                            <CellStyle HorizontalAlign="Right">
                            </CellStyle>
                        </dxwgv:GridViewDataColumn>
                        <dxwgv:GridViewDataColumn FieldName="Grand Total" Caption="Grand Total Amount" Visible="true" VisibleIndex="5" Width="100">
                            <HeaderStyle HorizontalAlign="Center" />
                            <CellStyle HorizontalAlign="Right">
                            </CellStyle>
                        </dxwgv:GridViewDataColumn>

                    </Columns>
                    <SettingsBehavior ColumnResizeMode="Control" />
                    <Settings ShowFooter="True" ShowFilterBar="Visible" ShowFilterRowMenu="True" ShowFilterRow="True" ShowGroupPanel="True" ShowHeaderFilterButton="True" />
                    <SettingsDetail ShowDetailRow="true" AllowOnlyOneMasterRowExpanded="true" ExportMode="All" />
                    <Templates>
                        <DetailRow>
                            <dxwgv:ASPxGridView ID="gvwMechanicPerformanceReport" runat="server" AutoGenerateColumns="false" Width="500" OnBeforePerformDataSelect="gvwMechanicPerformanceReport_BeforePerformDataSelect">
                                <Columns>

                                    <dxwgv:GridViewDataColumn FieldName="JobID" Caption="JobID" Visible="false" VisibleIndex="0" Width="130Px">
                                        <HeaderStyle HorizontalAlign="Center" />
                                        <CellStyle HorizontalAlign="Left">
                                        </CellStyle>
                                    </dxwgv:GridViewDataColumn>
                                    <dxwgv:GridViewDataColumn FieldName="Mechanic" Caption="Mechanic" Visible="true" VisibleIndex="1" Width="70Px">
                                        <HeaderStyle HorizontalAlign="Center" />
                                        <CellStyle HorizontalAlign="left">
                                        </CellStyle>
                                    </dxwgv:GridViewDataColumn>
                                    <dxwgv:GridViewDataColumn FieldName="Branch" Caption="Branch" Visible="true" VisibleIndex="2" Width="60Px">
                                        <HeaderStyle HorizontalAlign="Center" />
                                        <CellStyle HorizontalAlign="Left">
                                        </CellStyle>
                                    </dxwgv:GridViewDataColumn>
                                    <dxwgv:GridViewDataColumn FieldName="JobNo" Caption="Job No" Visible="true" VisibleIndex="3" Width="60Px">
                                        <HeaderStyle HorizontalAlign="Center" />
                                        <CellStyle HorizontalAlign="Center">
                                        </CellStyle>
                                    </dxwgv:GridViewDataColumn>
                                    <dxwgv:GridViewDataDateColumn FieldName="JobDate" Caption="Job Date" Visible="true" VisibleIndex="4" Width="80Px" Settings-AllowAutoFilter="False">
                                        <HeaderStyle HorizontalAlign="Center" />
                                        <CellStyle HorizontalAlign="Center">
                                        </CellStyle>
                                    </dxwgv:GridViewDataDateColumn>
                                    <dxwgv:GridViewDataDateColumn FieldName="CompletedOn" Caption="Completed Date" Visible="true" VisibleIndex="5" Width="120Px" Settings-AllowAutoFilter="False">
                                        <HeaderStyle HorizontalAlign="Center" />
                                        <CellStyle HorizontalAlign="Center">
                                        </CellStyle>
                                    </dxwgv:GridViewDataDateColumn>
                                    <dxwgv:GridViewDataColumn FieldName="CustomerName" Caption="Customer" Visible="true" VisibleIndex="6" Width="120Px">
                                        <HeaderStyle HorizontalAlign="Center" />
                                        <CellStyle HorizontalAlign="Left">
                                        </CellStyle>
                                    </dxwgv:GridViewDataColumn>
                                    <dxwgv:GridViewDataColumn FieldName="Machine" Caption="Machine" Visible="true" VisibleIndex="7" Width="120Px">
                                        <HeaderStyle HorizontalAlign="Center" />
                                        <CellStyle HorizontalAlign="left">
                                        </CellStyle>
                                    </dxwgv:GridViewDataColumn>
                                    <dxwgv:GridViewDataColumn FieldName="LabourAmt" Caption="Labour Amt" Visible="true" VisibleIndex="8" Width="90Px">
                                        <HeaderStyle HorizontalAlign="Center" />
                                        <CellStyle HorizontalAlign="right">
                                        </CellStyle>
                                    </dxwgv:GridViewDataColumn>
                                    <dxwgv:GridViewDataColumn FieldName="SpareAmt" Caption="Spare Amt" Visible="true" VisibleIndex="9" Width="80Px">
                                        <HeaderStyle HorizontalAlign="Center" />
                                        <CellStyle HorizontalAlign="right">
                                        </CellStyle>
                                    </dxwgv:GridViewDataColumn>
                                    <dxwgv:GridViewDataColumn FieldName="TotalAmt" Caption="Total Amt" Visible="true" VisibleIndex="10" Width="80Px">
                                        <HeaderStyle HorizontalAlign="Center" />
                                        <CellStyle HorizontalAlign="right">
                                        </CellStyle>
                                    </dxwgv:GridViewDataColumn>
                                    <dxwgv:GridViewDataColumn FieldName="Supervisor" Caption="Supervisor" Visible="true" VisibleIndex="11" Width="80Px">
                                        <HeaderStyle HorizontalAlign="Center" />
                                        <CellStyle HorizontalAlign="Left">
                                        </CellStyle>
                                    </dxwgv:GridViewDataColumn>
                                    <dxwgv:GridViewDataColumn FieldName="InvNo" Caption="Inv No" Visible="true" VisibleIndex="12" Width="70Px">
                                        <HeaderStyle HorizontalAlign="Center" />
                                        <CellStyle HorizontalAlign="Left">
                                        </CellStyle>
                                    </dxwgv:GridViewDataColumn>
                                    <dxwgv:GridViewDataDateColumn FieldName="InvDate" Caption="Inv Date" Visible="true" VisibleIndex="13" Width="85Px" Settings-AllowAutoFilter="false">
                                        <HeaderStyle HorizontalAlign="Center" />
                                        <CellStyle HorizontalAlign="Center">
                                        </CellStyle>
                                    </dxwgv:GridViewDataDateColumn>
                                    <dxwgv:GridViewDataColumn FieldName="Delivered" Caption="Delivered" Visible="true" VisibleIndex="14" Width="70Px">
                                        <HeaderStyle HorizontalAlign="Center" />
                                        <CellStyle HorizontalAlign="Left">
                                        </CellStyle>
                                    </dxwgv:GridViewDataColumn>
                                </Columns>
                                <SettingsDetail IsDetailGrid="true" />
                                <Settings ShowFooter="True" ShowHeaderFilterButton="True" />
                                <SettingsBehavior ColumnResizeMode="Control" />
                            </dxwgv:ASPxGridView>
                        </DetailRow>
                    </Templates>
                </dxwgv:ASPxGridView>
            </td>
        </tr>
        <tr>
            <td>
                <dxwgv:ASPxGridViewExporter ID="gweMachanicPerformanceReport" GridViewID="gvwMechanicPerformanceReportMaster" runat="server">
                </dxwgv:ASPxGridViewExporter>
            </td>
        </tr>
        <tr>
            <td height="15"></td>
        </tr>
        <tr>
            <td style="height: 69px">
                <asp:Label ID="lblErrMsg" runat="server" CssClass="error_msg"></asp:Label></td>
        </tr>
        <tr>
            <td height="10"></td>
        </tr>
    </table>
    <br />
</asp:Content>


