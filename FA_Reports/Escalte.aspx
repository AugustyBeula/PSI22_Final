<%@ Page Language="VB" AutoEventWireup="false" CodeFile="Escalte.aspx.vb" Inherits="FA_Reports_Escalte" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dxtc" %>
<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dxwgv" %>

<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dxe" %>
<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dxw" %>

<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dxe" %>
<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dxwgv" %>

<link href="../css/stylz.css" rel="stylesheet" type="text/css" />
<link href="../css/GridStyle.css" rel="stylesheet" type="text/css" />
<script src="../js/SalesEscalate.js?v=1.1" type="text/javascript"></script>
<script src="../js/ideavalidation.js" type="text/javascript"></script>

<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title></title>

    <script>
        function OnBtnClientClick(s, e) {
            window.parent.fnHidepopupEscalate();
        }
    </script>

    <style type="text/css">
        .pos {
            width: 596px;
        }
    </style>

</head>
<body>
    <form id="form1" runat="server">
        <div>
            <table align="center" class="pos" width="700px">
                <tr>
                    <td>
                        <asp:HiddenField ID="hidEscalateReasonID" runat="server" />
                        <asp:HiddenField ID="hidEscalateReason" runat="server" />
                        <asp:HiddenField ID="hidSaleID" runat="server" />
                        <asp:HiddenField ID="hidCurrdate" runat="server" />
                        <asp:HiddenField ID="hidExeExecutiveID" runat="server" />
                        <asp:HiddenField ID="hidExeExecutive" runat="server" />
                    </td>
                </tr>
                <tr>
                    <td height="15" align="center">
                        <table align="center">
                            <tr>
                                <td width="100">
                                    <asp:Label ID="lblLedgerName" runat="server" Width="100" Text="Ledger Name : " Font-Size="Small" CssClass="lbl_dis"></asp:Label>
                                </td>
                                <td>
                                                                              <asp:Label ID="lblName" runat="server" Width="300" Text="" Font-Size="Medium" CssClass="lbl_dis"></asp:Label>
                                                                       </td>

                                 <td>
                                    <asp:Label ID="lblBillreference" runat="server" Width="100" Text="Bill Reference : " Font-Size="Small" CssClass="lbl_dis"></asp:Label>
                                </td>
                                <td>
                                                                             <asp:Label ID="lblBillRef" runat="server" Width="300" Text="" Font-Size="Medium" CssClass="lbl_dis"></asp:Label>
                                                                       </td>
                            </tr>
                        </table>
                    </td>
                </tr>
                <tr>
                    <td height="20"></td>
                </tr>
                <tr>
                    <td>
                        <asp:Panel ID="PnlEscalate" runat="server" Width="700px">
                            <dxwgv:ASPxGridView ID="gv_Escalate" runat="server" AutoGenerateColumns="false" ClientInstanceName="gv_Escalate"
                                EnableCallBacks="true" KeyFieldName="SaleEscalateID" Settings-ShowStatusBar="Visible"
                                Settings-ShowFooter="true" SettingsBehavior-AllowSort="false" Width="700px">
                                <Styles AlternatingRow-CssClass="grd_altcolrs" Row-CssClass="grd_content" Header-CssClass="grd_head"
                                    Footer-CssClass="grd_head">
                                </Styles>
                                <SettingsPager Mode="ShowAllRecords">
                                </SettingsPager>
                                <Templates>
                                    <StatusBar>
                                        <dx:ASPxButton ID="btnAddNewRow" runat="server" Text="New" ClientInstanceName="btnAddNewRow"
                                            AutoPostBack="false">
                                            <ClientSideEvents Click="function(s,e) {fnGridAddValidate(s,e);}" />
                                        </dx:ASPxButton>
                                    </StatusBar>
                                </Templates>
                                <Columns>
                                    <dxwgv:GridViewDataColumn Caption="SaleID" FieldName="SaleID" Visible="false">
                                    </dxwgv:GridViewDataColumn>
                                    <dxwgv:GridViewDataDateColumn Caption="Date" FieldName="EscalateDate" VisibleIndex="1"
                                        Width="130">
                                        <HeaderStyle HorizontalAlign="Center" />
                                        <CellStyle HorizontalAlign="Center">
                                        </CellStyle>
                                        <PropertiesDateEdit DisplayFormatString="dd-MMM-yyyy">
                                        </PropertiesDateEdit>
                                    </dxwgv:GridViewDataDateColumn>
                                    <dxwgv:GridViewDataColumn Caption="EscalateToID" FieldName="EscalateToID" Visible="false">
                                    </dxwgv:GridViewDataColumn>
                                    <dxwgv:GridViewDataColumn Caption="Escalated To" FieldName="EscalateTo" VisibleIndex="2">
                                        <HeaderStyle HorizontalAlign="Center" />
                                        <CellStyle HorizontalAlign="Left">
                                        </CellStyle>
                                    </dxwgv:GridViewDataColumn>
                                    <dxwgv:GridViewCommandColumn ShowEditButton="true" ShowDeleteButton="true">
                                    </dxwgv:GridViewCommandColumn>
                                    <dxwgv:GridViewDataColumn Caption="EscalateReasonID" FieldName="EscalateReasonID"
                                        Visible="false">
                                    </dxwgv:GridViewDataColumn>
                                    <dxwgv:GridViewDataColumn Caption="Escalate Reason" FieldName="EscalateReason" VisibleIndex="3"
                                        Width="150">
                                        <HeaderStyle HorizontalAlign="Center" />
                                        <CellStyle HorizontalAlign="Left">
                                        </CellStyle>
                                    </dxwgv:GridViewDataColumn>
                                </Columns>
                                <Styles>
                                    <Header BackColor="#3C7FAF" Font-Bold="True" ForeColor="White">
                                    </Header>
                                    <AlternatingRow BackColor="#B1D6FA">
                                    </AlternatingRow>
                                    <Footer BackColor="#3C7FAF" ForeColor="White" HorizontalAlign="Right">
                                    </Footer>
                                </Styles>
                                <SettingsBehavior ConfirmDelete="true" />
                                <SettingsEditing Mode="EditFormAndDisplayRow" EditFormColumnCount="3" NewItemRowPosition="Top"
                                    PopupEditFormHorizontalAlign="WindowCenter" PopupEditFormVerticalAlign="WindowCenter" />
                                <Templates>
                                    <EditForm>
                                        <table width="700px" align="center">
                                            <tr>
                                                <td class="lbl" align="right">
                                                    <dx:ASPxLabel ID="lblDate" Text="Date" runat="server" CssClass="lbl">
                                                    </dx:ASPxLabel>
                                                </td>
                                                <td align="left">
                                                    <dx:ASPxDateEdit ID="dtEscalateDate" runat="server" TabIndex="1" ClientInstanceName="dtEscalateDate"
                                                        OnInit="Date_Init" AllowUserInput="false" EditFormatString="dd-MMM-yyyy" EditFormat="Custom"
                                                        Text='<%# Eval("EscalateDate")%>'>
                                                    </dx:ASPxDateEdit>
                                                </td>
                                                <td class="lbl" align="right">
                                                    <dx:ASPxLabel ID="lblExecutive" runat="server" Text="Escalated To">
                                                    </dx:ASPxLabel>
                                                </td>
                                                <td align="left">
                                                    <dx:ASPxComboBox ID="cboEscalateTo" ClientInstanceName="cboEscalatedTo" runat="server" EnableIncrementalFiltering="true"
                                                        TabIndex="2" OnInit="cboExecutive_Init" TextField="Escalate To" ValueField="EscalateToID"
                                                        Width="150">
                                                        <ClientSideEvents SelectedIndexChanged="function(s,e){ontextchangedExecutive(s);}" />
                                                    </dx:ASPxComboBox>
                                                </td>
                                                <td class="lbl" align="right">
                                                    <dx:ASPxLabel ID="LblEscalateReason" runat="server" Text="Escalate Reason">
                                                    </dx:ASPxLabel>
                                                </td>
                                                <td align="left">
                                                    <dx:ASPxComboBox ID="cboEscalateReason" ClientInstanceName="cboEscalateReason" runat="server"
                                                        TabIndex="3" OnInit="cboEscalateReason_Init" TextField="Escalate Reason" ValueField="EscalateReasonID" EnableIncrementalFiltering="true"
                                                        Width="150">
                                                        <ClientSideEvents SelectedIndexChanged="function(s,e){ontextchangedStatus(s);}" />
                                                    </dx:ASPxComboBox>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td colspan="6" height="7px"></td>
                                            </tr>
                                            <tr>
                                                <td colspan="6" align="center">
                                                    <table align="center">
                                                        <tr>
                                                            <td align="center">
                                                                <dx:ASPxButton ID="btnGrdpdate" runat="server" Text="Escalate" AutoPostBack="false"
                                                                    TabIndex="5" UseSubmitBehavior="false" CausesValidation="true" ClientInstanceName="btnGrdpdate">
                                                                    <ClientSideEvents Click="function(s,e) {fnGridUpdateValidate(s,e);}" />
                                                                </dx:ASPxButton>
                                                            </td>
                                                            <td>
                                                                <dx:ASPxButton ID="btnGrdCancel" runat="server" Text="Cancel" AutoPostBack="false"
                                                                    ClientInstanceName="btnGrdCancel" TabIndex="5">
                                                                    <ClientSideEvents Click="function(s){gv_Escalate.CancelEdit();}" />
                                                                </dx:ASPxButton>
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </td>
                                            </tr>
                                        </table>
                                    </EditForm>
                                </Templates>
                            </dxwgv:ASPxGridView>
                        </asp:Panel>
                    </td>
                </tr>
                <tr>

                    <td height="15" align="center">
                        <table align="center">
                            <tr>
                                <td align="center">
                                    <dx:ASPxLabel ID="lblStrErr" runat="server" Style="color: Red;" CssClass="lbl" Font-Size="Medium">
                                    </dx:ASPxLabel>
                                </td>
                            </tr>
                        </table>
                    </td>

                </tr>
            </table>
        </div>
    </form>
</body>
</html>
