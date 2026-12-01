<%@ Page Title="GSTR2B Missing Vouchers" Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false" CodeFile="RP_GSTR2B_Missing_Vouchers.aspx.vb" Inherits="FA_Reports_RP_GSTR2B_Missing_Vouchers" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <script language='javascript' src="../js/RP_Date_RequestHandler.js" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar.js?v=1.1" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar-en.js" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar-setup.js" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar1.js" type="text/javascript"></script>

    <script language='javascript' src="../js/RP_DateCompare.js" type="text/javascript"></script>

    <script language='javascript' src="../js/ideavalidation.js" type="text/javascript"></script>

    <script language='javascript' src="../js/RP_GSTR2BMissingVouchers.js?v=1.2" type="text/javascript"></script>

    <asp:ScriptManager ID="ScriptManager1" EnablePartialRendering="true" runat="server">

        <Services>
            <asp:ServiceReference Path="~/webservice/SearchList.asmx"></asp:ServiceReference>
        </Services>
    </asp:ScriptManager>

    <script type="text/javascript">
        function OnRemarksChanged(txtRemarks) {
            
            var hfSaveFlag =
                ASPxClientControl.GetControlCollection()
                    .GetByName(txtRemarks.name.replace("txtRemarks", "hfSaveFlag"));

            var hfRemarks =
                ASPxClientControl.GetControlCollection()
                    .GetByName(txtRemarks.name.replace("txtRemarks", "hfRemarks"));

            if (hfSaveFlag) {
                hfSaveFlag.Set("SaveFlag", "1");
            }

            if (hfRemarks) {
                hfRemarks.Set("Remarks", txtRemarks.GetText());
            }
        }
    </script>

    <asp:UpdatePanel ID="UpdatePanelSecond" width="1010px" runat="server" UpdateMode="Conditional" ChildrenAsTriggers="false">
        <ContentTemplate>

            <table border="0" cellpadding="0" cellspacing="0" width="1010px" bgcolor="#EBF3FB" class="bor_table"
                align="center">
                <caption>
                    <br />
                    <tr>
                        <td class="head" style="width: 80%">
                            <table border="0" cellpadding="0" cellspacing="0" style="width: 80%">
                                <tbody>
                                    <tr>
                                        <td align="center" bgcolor="#3C7EAE" style="width: 70%; padding-left: 100px">GSTR2B Missing Vouchers</td>
                                    </tr>
                                </tbody>
                            </table>
                        </td>
                    </tr>
                    <tr>
                        <asp:HiddenField ID="hidCurrDt" runat="server" />
                        <asp:HiddenField ID="hidFinStartDate" runat="server" />
                        <asp:HiddenField ID="hidDefaultEndDate" runat="server" />
                        <asp:HiddenField ID="hidFinEndDate" runat="server" />
                        <asp:HiddenField ID="HiddenField2" runat="server" />
                        <asp:HiddenField ID="hidFromDte" runat="server" />
                        <asp:HiddenField ID="hidToDte" runat="server" />
                        <%--<asp:HiddenField ID="hidSuppRefNo" runat="server" />--%>
                        <asp:HiddenField ID="hidCustCheck" runat="server" />
                        <asp:HiddenField ID="hidCustCheckChanged" runat="server" />
                        <%--<asp:HiddenField ID="hidSuppRefNoID" runat="server" />--%>
                        <asp:HiddenField ID="HiddenField3" runat="server" />
                        <asp:HiddenField ID="hidSupplierID" runat="server" />
                        <asp:HiddenField ID="HidFinYear" runat="server" />
                        <asp:HiddenField ID="hidCurDate" runat="server" />
                        <asp:HiddenField ID="hidScreenwidth" runat="server" />
                        <asp:HiddenField ID="hiddetail" runat="server" />
                        <%--<asp:HiddenField ID="hidrights" runat="server" />--%>
                    </tr>
                    <tr>
                        <td>
                            <asp:Panel ID="PnlDateFilter" runat="server">
                                <table align="Center" border="0" cellpadding="0" cellspacing="0" width="1010px">
                                    <tr>
                                        <td height="5"></td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <table align="center" border="0" cellpadding="0" cellspacing="0" style="width: auto">
                                                <tr>
                                                    <td class="lbl">Date From </td>
                                                    <td width="150">
                                                        <input id="txtDateFrom" runat="server" class="txtbox_date" enabled="false" width="81px"
                                                            maxlength="50" borderwidth="1px" type="text" readonly="readOnly" />
                                                        &nbsp;
                                                        <button id="btndtfrm" causesvalidation="false" class="btn" tabindex="3" type="reset" value="...">
                                                            ...
                                                        </button>
                                                    </td>
                                                    <td class="lbl">Date To</td>
                                                    <td width="150">
                                                        <input id="txtDateTo" runat="server" borderwidth="1px" class="txtbox_date" enabled="false" maxlength="50" readonly="readOnly" type="text" width="81px">&nbsp;
                                                        <button id="btnreqdt" causesvalidation="false" class="btn" tabindex="4" type="reset" value="...">
                                                            ...
                                                        </button>
                                                        </input>
                                                    </td>
                                                </tr>
                                            </table>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td height="15"></td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <table align="center" border="0" cellpadding="0" cellspacing="0" style="width: 500px">
                                                <tr>
                                                    <td style="padding-left: 200px;">
                                                        <asp:Button ID="btnSearch" runat="server" CssClass="btn" OnClientClick="return fnvnovalidate();" TabIndex="18" Text="Search" Width="50px" />
                                                        <asp:Button ID="btnClear" runat="server" CssClass="btn" OnClientClick="return fnctrlclear();" TabIndex="19" Text="Clear" Width="50px" />
                                                    </td>
                                                </tr>
                                            </table>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td height="15"></td>
                                    </tr>
                                    <tr>
                                        <td align="center">
                                            <asp:Button ID="btnUpdate" runat="server" CssClass="btn" TabIndex="20" Text="Update" Width="50px" />
                                        </td>
                                    </tr>
                                    <tr>
                                        <td height="4"></td>
                                    </tr>
                                    <tr>
                                        <td align="center">
                                            <asp:UpdatePanel ID="Upnlerrmsg" runat="server" ChildrenAsTriggers ="false" UpdateMode="Conditional">
                                                <ContentTemplate>
                                                    <asp:Label ID="lblErrMsg" runat="server" CssClass="error_msg"></asp:Label>
                                                </ContentTemplate>
                                            </asp:UpdatePanel>                                            
                                        </td>
                                    </tr>
                                </table>
                            </asp:Panel>
                        </td>
                    </tr>
                    <tr>
                        <td height="5"></td>
                    </tr>
                    <tr>
                        <td style="width: 1010px">
                            <table align="Center">
                                <tr>
                                    <td align="Center">
                                        <asp:UpdatePanel ID="UpnlgrdMaster" runat="server" align="center" UpdateMode="Conditional">
                                            <ContentTemplate>
                                                <asp:Panel ID="PnlMaster" runat="server" align="center" Width="1010px">
                                                    <dx:ASPxGridView ID="gv_GSTR2B" runat="server" AutoGenerateColumns="false" ClientInstanceName="gv_GSTR2B" KeyFieldName="GSTNumber">
                                                        <settingscustomizationwindow enabled="True" />
                                                        <Settings ShowFilterBar="Visible" ShowFilterRow="True" ShowFilterRowMenu="True" ShowFooter="True" ShowGroupPanel="True" ShowHeaderFilterButton="True" />
                                                        <SettingsPager Mode="ShowAllRecords">
                                                        </SettingsPager>
                                                        <Columns>
                                                            <dx:GridViewDataColumn runat="Server" Caption="S.No" Settings-AllowAutoFilter="False" Settings-AllowGroup="False" Settings-AllowHeaderFilter="False" Settings-AllowSort="False" Width="50px">
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <CellStyle HorizontalAlign="Center">
                                                                </CellStyle>
                                                            </dx:GridViewDataColumn>
                                                            <dx:GridViewDataColumn runat="Server" Caption="V.No" FieldName="VoucherNo" Width="65px">
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <CellStyle HorizontalAlign="Center">
                                                                </CellStyle>
                                                                <DataItemTemplate>
                                                                    <a href='<%#Eval("BackURL")%><%#Eval("BackID")%>' style="color: Blue; font-weight: bold;" target="_blank"><%#Eval("VoucherNo")%></a>
                                                                </DataItemTemplate>
                                                            </dx:GridViewDataColumn>
                                                            <dx:GridViewDataDateColumn runat="Server" Caption="V.Date" FieldName="Date" Settings-AllowAutoFilter="False" Width="85px">
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <CellStyle HorizontalAlign="Center">
                                                                </CellStyle>
                                                                <PropertiesDateEdit DisplayFormatString="dd-MMM-yyyy">
                                                                </PropertiesDateEdit>
                                                            </dx:GridViewDataDateColumn>
                                                            <dx:GridViewDataColumn runat="Server" Caption="Voucher Type" FieldName="VoucherType" Width="120px">
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <CellStyle HorizontalAlign="left">
                                                                </CellStyle>
                                                            </dx:GridViewDataColumn>
                                                            <dx:GridViewDataColumn runat="Server" Caption="Bill Ref" FieldName="BillReference" Width="150px">
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <CellStyle HorizontalAlign="left">
                                                                </CellStyle>
                                                            </dx:GridViewDataColumn>
                                                            <dx:GridViewDataColumn runat="Server" Caption="Ledger" FieldName="LedgerName" Width="200px">
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <CellStyle HorizontalAlign="left">
                                                                </CellStyle>
                                                            </dx:GridViewDataColumn>
                                                            <dx:GridViewDataColumn runat="Server" Caption="Amount" FieldName="Amount" Width="100px">
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <CellStyle HorizontalAlign="Right">
                                                                </CellStyle>
                                                            </dx:GridViewDataColumn>
                                                            <dx:GridViewDataTextColumn FieldName="Remarks" Caption="Remarks">
                                                                <DataItemTemplate>
                                                                    <dx:ASPxMemo ID="txtRemarks" runat="server" Width="200px" Text='<%#Eval("Remarks")%>'>
                                                                        <ClientSideEvents
                                                                            TextChanged="function(s,e){ OnRemarksChanged(s); }" />
                                                                    </dx:ASPxMemo>
                                                                    <dx:ASPxHiddenField ID="hfSaveFlag" runat="server" ClientInstanceName="hfSaveFlag" />
                                                                    <dx:ASPxHiddenField ID="hfRemarks" runat="server" ClientInstanceName="hfRemarks" />
                                                                </DataItemTemplate>
                                                            </dx:GridViewDataTextColumn>
                                                        </Columns>
                                                        <TotalSummary>
                                                            <dx:ASPxSummaryItem DisplayFormat="Total : " FieldName="LedgerName" ShowInColumn="Ledger" ShowInGroupFooterColumn="true" SummaryType="Count" />
                                                            <dx:ASPxSummaryItem DisplayFormat="{0:n2}" FieldName="Amount" ShowInColumn="Amount" ShowInGroupFooterColumn="true" SummaryType="Sum" />
                                                        </TotalSummary>
                                                        <Styles>
                                                        </Styles>
                                                        <settingscustomizationwindow enabled="true" />
                                                        <Settings ShowFilterBar="Visible" ShowFilterRow="true" ShowFilterRowMenu="true" ShowFooter="true" ShowGroupPanel="true" ShowHeaderFilterButton="true" />
                                                        <Settings ShowGroupPanel="true" ShowHeaderFilterButton="true" />
                                                        <SettingsBehavior ColumnResizeMode="Control" />
                                                    </dx:ASPxGridView>
                                                </asp:Panel>
                                            </ContentTemplate>
                                        </asp:UpdatePanel>
                                    </td>
                                </tr>
                                <tr>
                                <td height="10"></td>
                            </tr>
                            <tr>
                                <td>
                                    <asp:SqlDataSource ID="SqlDS_MissingVouchers" runat="server" UpdateCommand="USP_U_50077_GSTR2BMissing" UpdateCommandType="StoredProcedure"
                                        ProviderName="System.Data.OleDb" ConnectionString="<%$ appSettings:ConnectionInfo %>" CancelSelectOnNullParameter="false">
                                        <UpdateParameters>
                                            <asp:Parameter Name="FA_VoucherID" DbType="Int64" />
                                            <asp:Parameter Name="GSTRRemarks" DbType="String" />
                                        </UpdateParameters>
                                    </asp:SqlDataSource>
                                </td>
                            </tr>
                            </table>
                        </td>
                    </tr>
                </caption>
            </table>
        </ContentTemplate>
    </asp:UpdatePanel>
    <center>
        <table>
            <tr>
                <td>
                    <asp:UpdateProgress ID="udpMsg" runat="server" AssociatedUpdatePanelID="UpdatePanelSecond">
                        <ProgressTemplate>
                            <div id="progressBackgroundFilter">
                            </div>
                            <div id="processMessage">
                                Loading…<br />
                                <br />
                                <img src="../images/Progress.gif" alt="" id="Progress" /></div>
                            &nbsp;
                        </ProgressTemplate>
                    </asp:UpdateProgress>
                    &nbsp;
                </td>
            </tr>
        </table>
    </center>
    <table border="0" cellpadding="0" cellspacing="0" width="850px" align="center">
        <tr>
            <td>
                <table border="0" cellpadding="0" cellspacing="0" width="850px" align="center">
                    <tr>
                        <td>
                            <dx:ASPxGridViewExporter ID="gvExport_DCPurReturnDev" TopMargin="19" LeftMargin="19"
                                RightMargin="19" BottomMargin="19" runat="server">
                                <PageHeader>
                                    <Font Size="Smaller"></Font>
                                </PageHeader>
                                <PageFooter>
                                    <Font Size="Smaller"></Font>
                                </PageFooter>
                            </dx:ASPxGridViewExporter>
                        </td>
                    </tr>
                    <tr align="center">
                        <td>
                            <asp:Label ID="lblEType" class="lbl" runat="server" Text="Export" Height="16px"></asp:Label>&nbsp;
                            <asp:DropDownList ID="cboExport" runat="server" Width="125" CssClass="txtbox" TabIndex="21">
                                <asp:ListItem Text="Pdf" Value="1"></asp:ListItem>
                                <asp:ListItem Text="Xls" Value="2"></asp:ListItem>
                            </asp:DropDownList>
                            &nbsp;
                            <asp:Button ID="btn_Export" TabIndex="22" runat="server" CssClass="btn" Text="Export"></asp:Button>
                        </td>
                    </tr>
                    <tr>
                        <td height="15"></td>
                    </tr>
                </table>
            </td>
        </tr>
    </table>
</asp:Content>

