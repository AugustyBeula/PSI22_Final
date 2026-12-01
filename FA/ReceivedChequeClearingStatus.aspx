<%@ Page Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false" CodeFile="ReceivedChequeClearingStatus.aspx.vb" Inherits="FA_ReceivedChequeClearingStatus" Title="Received Cheque Clearing Status" %>

<%@ Register TagPrefix="usrctrl" TagName="AMDVC" Src="~/Usr_Ctrl/usrctrl_GENAMDVC_RightsVer2.ascx" %>
<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dxe" %>
<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dxwgv" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <br />
    <script language='javascript' src="../js/ideavalidation.js" type="text/javascript"></script>
    <script language='javascript' src="../js/calendar.js" type="text/javascript"></script>
    <script language='javascript' src="../js/calendar-en.js" type="text/javascript"></script>
    <script language='javascript' src="../js/calendar-setup.js" type="text/javascript"></script>
    <script language="javascript" src="../js/ReceivedChequeClearingStatus.js?1" type="text/javascript"></script>
    <script language='javascript' src="../js/UsrCtrl.js"></script>
    <asp:ScriptManager ID="ScriptManager1" EnablePartialRendering="true" runat="server">
        <Services>
            <asp:ServiceReference Path="~/webservice/Reconciledservice.asmx"></asp:ServiceReference>
        </Services>
    </asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanelRS" runat="server" UpdateMode="conditional" ChildrenAsTriggers="false">
        <ContentTemplate>
            <table border="0" cellpadding="0" cellspacing="0" width="850" align="center" class="bor_table">
                <tr>
                    <td class="head">Received Cheque Clearing Status</td>
                </tr>
                <tr>
                    <td height="15">
                        <asp:HiddenField ID="hid_Reconciled" runat="server" />
                        <asp:HiddenField ID="hid_Clear" runat="server" />
                        <asp:HiddenField ID="hid_Grid" runat="server" />
                        <asp:HiddenField ID="hidFinStartDate" runat="server" />
                        <asp:HiddenField ID="hidFinEndDate" runat="server" />
                        <asp:HiddenField ID="hidCurrDt" runat="server" />
                        <asp:HiddenField ID="hidVoucherDate" runat="server" />
                        <asp:HiddenField ID="hidEffDate" runat="server" />
                         <asp:HiddenField ID="hidGID" runat="Server"></asp:HiddenField>
                        <asp:UpdatePanel ID="upnlhidSelCnt" runat="server" UpdateMode="conditional">
                            <ContentTemplate>
                                <asp:HiddenField ID="hidSelectCount" Value="0" runat="server" />
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                </tr>
                <tr>
                    <td>
                        <table border="0" cellpadding="0" cellspacing="0" align="center" style="width: 850px">
                            <tr>
                                <td class="lbl">
                                    <asp:Label ID="lblBranchs" runat="server" Text="Branch"></asp:Label></td>
                                <td>
                                    <asp:UpdatePanel ID="UpdatePanelBranch" runat="server" UpdateMode="conditional">
                                        <ContentTemplate>
                                            <asp:DropDownList ID="ddlBranch" runat="server" Width="100" CssClass="txtbox" AutoPostBack="true" TabIndex="1">
                                            </asp:DropDownList>
                                        </ContentTemplate>
                                    </asp:UpdatePanel>
                                </td>
                                <td class="lbl">
                                    <asp:Label ID="lblBankBook" runat="server" Text="Bank Book"></asp:Label></td>
                                <td>
                                    <asp:UpdatePanel ID="UpdatePanel1" runat="server" UpdateMode="conditional">
                                        <ContentTemplate>
                                            <asp:DropDownList ID="ddBankbook" runat="server" Width="170" CssClass="txtbox" AutoPostBack="true" TabIndex="2">
                                            </asp:DropDownList>
                                        </ContentTemplate>
                                    </asp:UpdatePanel>
                                </td>
                                <td class="lbl">
                                    <asp:Label ID="lblStatus" runat="server" Text="Status"></asp:Label></td>
                                <td>
                                    <asp:UpdatePanel ID="UpdatePanel2" runat="server" UpdateMode="conditional">
                                        <ContentTemplate>
                                            <asp:DropDownList ID="ddStatus" runat="server" Width="150" AutoPostBack="true" CssClass="txtbox" TabIndex="3">
                                                <asp:ListItem Text="Reconciled" Value="1"></asp:ListItem>
                                                <asp:ListItem Text="Not Reconciled" Value="0"></asp:ListItem>
                                                <asp:ListItem Text="All" Value="-1"></asp:ListItem>
                                            </asp:DropDownList>
                                        </ContentTemplate>
                                    </asp:UpdatePanel>
                                </td>
                                <td class="lbl">
                                    <asp:Label ID="lblDate" runat="server" Text="Date"></asp:Label></td>
                                <td width="130">
                                    <asp:UpdatePanel ID="UpdatePanelDate" runat="server" UpdateMode="conditional">
                                        <ContentTemplate>
                                            <table>
                                                <tr>
                                                    <td>
                                                        <asp:TextBox ID="txtreqdt" runat="server" Width="90" MaxLength="50" CssClass="txtbox_date" BorderWidth="1px" Enabled="false" TabIndex="4"></asp:TextBox>&nbsp;
                                                    </td>
                                                    <td style="padding-bottom:20px;">
                                                        <div style="position: absolute" id="divdt">
                                                            <button id="btnreqdt" class="btn" type="reset" causesvalidation="false" tabindex="5">...</button>
                                                        </div>
                                                    </td>
                                                </tr>
                                            </table>
                                        </ContentTemplate>
                                    </asp:UpdatePanel>
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
                <tr>
                    <td height="15"></td>
                </tr>
                <tr>
                    <td style="padding-left: 10px; padding-right: 10px;">
                        <asp:UpdatePanel ID="Udpgvw" runat="server" UpdateMode="conditional">
                            <ContentTemplate>
                                <dxwgv:ASPxGridView ID="gvwReceivedChequeClearingStatus1" ClientInstanceName="gvwReceivedChequeClearingStatus1" runat="server" align="center" AutoGenerateColumns="false" Width="150Px" KeyFieldName="FA_VoucherID">
                                    <Columns>
                                        <%--<dxwgv:GridViewDataDateColumn FieldName ="FA_VoucherID" VisibleIndex ="0" Visible ="false" Caption ="FA_VoucherID" Width ="100Px">
<HeaderStyle HorizontalAlign ="Center" />
<CellStyle HorizontalAlign ="Left" >
</CellStyle>
</dxwgv:GridViewDataDateColumn>--%>
                                        <dxwgv:GridViewDataColumn FieldName="VoucherNo" VisibleIndex="0" Visible="true" Caption="Voucher No" Width="100Px">
                                            <HeaderStyle HorizontalAlign="Center" />
                                            <CellStyle HorizontalAlign="Left">
                                            </CellStyle>
                                        </dxwgv:GridViewDataColumn>
                                        <dxwgv:GridViewDataDateColumn FieldName="VoucherDate" VisibleIndex="1" Visible="true" Caption="Voucher Date" Width="100Px" Settings-AllowAutoFilter="false">
                                            <HeaderStyle HorizontalAlign="Center" />
                                            <CellStyle HorizontalAlign="Left">
                                            </CellStyle>
                                        </dxwgv:GridViewDataDateColumn>
                                        <dxwgv:GridViewDataColumn FieldName="FA_VoucherID" VisibleIndex="2" Visible="false" Width="40Px" Caption="FA_VoucherID">
                                            <HeaderStyle HorizontalAlign="center" />
                                            <CellStyle HorizontalAlign="Left">
                                            </CellStyle>
                                        </dxwgv:GridViewDataColumn>
                                        <dxwgv:GridViewDataColumn FieldName="FA_LedgerID" VisibleIndex="3" Visible="false" Width="70Px" Caption="FA_LedgerID">
                                            <HeaderStyle HorizontalAlign="center" />
                                            <CellStyle HorizontalAlign="Left">
                                            </CellStyle>
                                        </dxwgv:GridViewDataColumn>
                                        <dxwgv:GridViewDataColumn FieldName="Ref" VisibleIndex="4" Visible="true" Width="40Px" Caption="Ref">
                                            <HeaderStyle HorizontalAlign="center" />
                                            <CellStyle HorizontalAlign="Left">
                                            </CellStyle>
                                        </dxwgv:GridViewDataColumn>
                                        <dxwgv:GridViewDataColumn FieldName="Against" VisibleIndex="5" Visible="true" Width="90Px" Caption="Against">
                                            <HeaderStyle HorizontalAlign="center" />
                                            <CellStyle HorizontalAlign="Left">
                                            </CellStyle>
                                        </dxwgv:GridViewDataColumn>
                                        <dxwgv:GridViewDataColumn FieldName="FA_VoucherTypeID" VisibleIndex="6" Visible="false" Width="80Px" Caption="FA_VoucherTypeID">
                                            <HeaderStyle HorizontalAlign="center" />
                                            <CellStyle HorizontalAlign="Left">
                                            </CellStyle>
                                        </dxwgv:GridViewDataColumn>
                                        <dxwgv:GridViewDataColumn FieldName="VoucherType" VisibleIndex="7" Visible="true" Width="80Px" Caption="Voucher Type">
                                            <HeaderStyle HorizontalAlign="center" />
                                            <CellStyle HorizontalAlign="Left">
                                            </CellStyle>
                                        </dxwgv:GridViewDataColumn>
                                        <dxwgv:GridViewDataColumn FieldName="ChequeBank" VisibleIndex="8" Visible="true" Width="60Px" Caption="ChequeBank">
                                            <HeaderStyle HorizontalAlign="Center" />
                                            <CellStyle HorizontalAlign="Center">
                                            </CellStyle>
                                        </dxwgv:GridViewDataColumn>
                                        <dxwgv:GridViewDataColumn FieldName="ChequeNo" VisibleIndex="9" Visible="true" Width="80Px" Caption="Cheque No">
                                            <HeaderStyle HorizontalAlign="center" />
                                            <CellStyle HorizontalAlign="Left">
                                            </CellStyle>
                                        </dxwgv:GridViewDataColumn>
                                        <dxwgv:GridViewDataDateColumn FieldName="ChequeDate" VisibleIndex="10" Visible="true" Width="80Px" Caption="Cheque Date" Settings-AllowAutoFilter="False">
                                            <HeaderStyle HorizontalAlign="center" />
                                            <CellStyle HorizontalAlign="Left">
                                            </CellStyle>
                                        </dxwgv:GridViewDataDateColumn>
                                        <dxwgv:GridViewDataDateColumn FieldName="EffectiveDate" VisibleIndex="11" Visible="true" Width="80Px" Caption="Effective Date" Settings-AllowAutoFilter="false">
                                            <HeaderStyle HorizontalAlign="center" />
                                            <CellStyle HorizontalAlign="Left">
                                            </CellStyle>
                                        </dxwgv:GridViewDataDateColumn>
                                        <dxwgv:GridViewDataColumn FieldName="Amount" VisibleIndex="12" Visible="true" Width="80Px" Caption="Amount">
                                            <HeaderStyle HorizontalAlign="center" />
                                            <CellStyle HorizontalAlign="Right">
                                            </CellStyle>
                                        </dxwgv:GridViewDataColumn>
                                        <%--<dxwgv:GridViewCommandColumn ShowSelectCheckbox="True" VisibleIndex="13" Width="40px">
    <HeaderTemplate>
    <input type="checkbox" id ="chkEdate" />
    </HeaderTemplate>
    <HeaderStyle HorizontalAlign="Center" />
    <CellStyle HorizontalAlign="Center">
    </CellStyle>
    </dxwgv:GridViewCommandColumn>--%>
                                        <dxwgv:GridViewCommandColumn Caption="Reconcile" ShowSelectButton="true" VisibleIndex="13">

                                            <%--    <SelectButton Text="Reconciled"></SelectButton>--%>
                                        </dxwgv:GridViewCommandColumn>
                                        <dxwgv:GridViewDataColumn FieldName="Reconsiled" VisibleIndex="14" Visible="false" Width="80Px" Caption="Reconsiled">
                                            <HeaderStyle HorizontalAlign="center" />
                                            <CellStyle HorizontalAlign="Left">
                                            </CellStyle>
                                        </dxwgv:GridViewDataColumn>
                                        <dxwgv:GridViewDataColumn FieldName="ICURRENT_AMD" VisibleIndex="15" Visible="false" Width="80Px" Caption="ICURRENT_AMD">
                                            <HeaderStyle HorizontalAlign="center" />
                                            <CellStyle HorizontalAlign="Left">
                                            </CellStyle>
                                        </dxwgv:GridViewDataColumn>
                                    </Columns>
                                    <Settings ShowFooter="true" ShowFilterBar="Visible" ShowFilterRowMenu="true" ShowFilterRow="true" ShowGroupPanel="true" ShowHeaderFilterButton="true" />
                                    <SettingsBehavior AllowFocusedRow="true" />
                                    <ClientSideEvents SelectionChanged="valueChange" />
                                </dxwgv:ASPxGridView>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                </tr>
                <tr>
                    <td height="15"></td>
                </tr>
                <tr>
                    <td align="center">
                        <asp:UpdatePanel ID="UpdatePanelUc" runat="server" UpdateMode="Conditional">
                            <ContentTemplate>
                                <usrctrl:AMDVC ID="AMDVC" runat="server" />
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:Label ID="lblErrMsg" runat="server" CssClass="error_msg"></asp:Label></td>
                </tr>
            </table>
        </ContentTemplate>
    </asp:UpdatePanel>
    <br />
</asp:Content>

