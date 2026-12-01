<%@ Page Language="VB" AutoEventWireup="false" CodeFile="FeedBack.aspx.vb" Inherits="FA_Reports_FeedBack" %>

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

<script src="../js/FeedBackPopUp.js" type="text/javascript"></script>

<script src="../js/ideavalidation.js" type="text/javascript"></script>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>

    <script type="text/javascript" >
        function OnBtnClientClick(s, e) {
            window.parent.fnHidepopup();
        }
    </script>

    <style type="text/css">
        .pos
        {
            width: 596px;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
    <div>
    
             <table align="center" width="px" class="pos">
            <tr>
                <td>
                    <asp:HiddenField ID="hidCollectionStatusID" runat="server" />
                    <asp:HiddenField ID="hidStatus" runat="server" />
                    <asp:HiddenField ID="hidCurrdate" runat="server" />
                    <asp:HiddenField ID="hidSaleID" runat="server" />
                    <asp:HiddenField ID="hidContactedPersonID" runat="server" />
                    <asp:HiddenField ID="hidContactedPerson" runat="server" />
                    <asp:HiddenField ID="hidSalesFeedBackID" runat="server"></asp:HiddenField>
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
              
				
				<asp:Panel ID="PnlFeedBack" runat="server" Width="900px">
                        <dxwgv:ASPxGridView ID="gv_FeedBack" runat="server" AutoGenerateColumns="false" ClientInstanceName="gv_FeedBack"
                            KeyFieldName="SaleFeedbackID" Settings-ShowStatusBar="Visible"
                            Settings-ShowFooter="true" SettingsBehavior-AllowSort="false" Width="900px">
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
                                 <dxwgv:GridViewDataColumn Caption="Followup By" FieldName="FollowupBy" VisibleIndex="1" Width="150">
                                    <HeaderStyle HorizontalAlign="Center" />
                                    <CellStyle HorizontalAlign="Left">
                                    </CellStyle>
                                </dxwgv:GridViewDataColumn>
                                <dxwgv:GridViewDataDateColumn Caption="Date" FieldName="Date" VisibleIndex="2" Width="130">
                                    <HeaderStyle HorizontalAlign="Center" />
                                    <CellStyle HorizontalAlign="Center">
                                    </CellStyle>
                                    <PropertiesDateEdit DisplayFormatString="dd-MMM-yyyy">
                                    </PropertiesDateEdit>
                                </dxwgv:GridViewDataDateColumn>
                                <dxwgv:GridViewDataColumn Caption="CollectionStatusID" FieldName="CollectionStatusID"
                                    Visible="false">
                                </dxwgv:GridViewDataColumn>
                                <dxwgv:GridViewDataColumn Caption="Status" FieldName="Status" VisibleIndex="3" Width="150">
                                    <HeaderStyle HorizontalAlign="Center" />
                                    <CellStyle HorizontalAlign="Center">
                                    </CellStyle>
                                </dxwgv:GridViewDataColumn>
                                <dxwgv:GridViewDataDateColumn Caption="Next Followup On" FieldName="NextFollowupOn"
                                    VisibleIndex="4" Width="100">
                                    <HeaderStyle HorizontalAlign="Center" />
                                    <CellStyle HorizontalAlign="Center">
                                    </CellStyle>
                                    <PropertiesDateEdit DisplayFormatString="dd-MMM-yyyy">
                                    </PropertiesDateEdit>
                                </dxwgv:GridViewDataDateColumn>
                                <dxwgv:GridViewDataColumn Caption="ContactedPersonID" FieldName="ContactedPersonID"
                                    Visible="false">
                                </dxwgv:GridViewDataColumn>
                                <dxwgv:GridViewDataColumn Caption="Contacted Person" FieldName="ContactedPerson"
                                    VisibleIndex="5" Width="120">
                                    <HeaderStyle HorizontalAlign="Center" />
                                    <CellStyle HorizontalAlign="Left">
                                    </CellStyle>
                                </dxwgv:GridViewDataColumn>
                                <dxwgv:GridViewDataColumn Caption="Contacted Phone" FieldName="ContactedPhone" VisibleIndex="6"
                                    Width="120">
                                    <HeaderStyle HorizontalAlign="Center" />
                                    <CellStyle HorizontalAlign="Center">
                                    </CellStyle>
                                </dxwgv:GridViewDataColumn>
                                <dxwgv:GridViewDataColumn Caption="Feedback Remarks" FieldName="Remarks" VisibleIndex="7"
                                    Width="120">
                                    <HeaderStyle HorizontalAlign="Center" />
                                    <CellStyle HorizontalAlign="Left">
                                    </CellStyle>
                                </dxwgv:GridViewDataColumn>
                                <dxwgv:GridViewCommandColumn ShowEditButton="true" ShowDeleteButton="true" >
                                </dxwgv:GridViewCommandColumn>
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
                            <SettingsEditing Mode="EditFormAndDisplayRow" EditFormColumnCount="6" NewItemRowPosition="Top"
                                PopupEditFormHorizontalAlign="WindowCenter" PopupEditFormVerticalAlign="WindowCenter" />
                            <Templates>
                                <EditForm>
                                    <table width="900px" align="left">
                                        <tr>
                                            <td class="lbl" align="right" width="150">
                                                <dx:ASPxLabel ID="lblDate" Width="150" Text="Date" runat="server" CssClass="lbl">
                                                </dx:ASPxLabel>
                                            </td>
                                            <td align="left" width="100">
                                                <dx:ASPxDateEdit ID="dtDate" runat="server" TabIndex="86" ClientInstanceName="dtDate"
                                                    Width="100" OnInit="Date_Init" AllowUserInput="false" DisplayFormatString="dd-MMM-yyyy" EditFormatString="dd-MMM-yyyy"
                                                    EditFormat="Custom" >
                                                </dx:ASPxDateEdit>
                                            </td>
                                            <td class="lbl" align="right" width="150">
                                                <dx:ASPxLabel ID="LblStatus" Width="150" runat="server" Text="Status">
                                                </dx:ASPxLabel>
                                            </td>
                                            <td align="left" width="150">
                                                <dx:ASPxComboBox ID="cboStatus" ClientInstanceName="cboStatus" runat="server" OnInit="cboStatus_Init"
                                                    EnableIncrementalFiltering="true" TextField="Status" ValueField="CollectionStatusID" Width="150">
                                                    <ClientSideEvents SelectedIndexChanged="function(s,e){ontextchangedStatus(s);}" />
                                                </dx:ASPxComboBox>
                                            </td>
                                        </tr>
                                         <tr>
                                            <td colspan="6" height="7px">
                                            </td>
                                        </tr>
                                        <tr>
                                            <td class="lbl" align="right" width="150">
                                                <dx:ASPxLabel ID="lblFollowupDate" Width="150" Text="Next Followup On" runat="server"
                                                    CssClass="lbl">
                                                </dx:ASPxLabel>
                                            </td>
                                            <td align="left" width="150">
                                                <dx:ASPxDateEdit ID="dtFollowUpDate" CssClass="txtbox" DisplayFormatString="dd-MMM-yyyy"
                                                    OnInit="dtFollowUpDate_Init" ClientInstanceName="dtFollowUpDate" runat="server"
                                                    EditFormatString="dd-MMM-yyyy" AllowUserInput="false" EditFormat="Custom" TabIndex="3"
                                                    Width="100" Text='<%# Eval("NextFollowupOn")%>'>
                                                </dx:ASPxDateEdit>
                                            </td>
                                            <td class="lbl" align="right" width="150">
                                                <dx:ASPxLabel ID="lblContactedPerson" runat="server" Text="Contacted Person">
                                                </dx:ASPxLabel>
                                            </td>
                                            <td align="left" width="150">
                                                <dx:ASPxComboBox ID="cboContactedPerson" ClientInstanceName="cboContactedPerson" 
                                                    EnableIncrementalFiltering="true" runat="server" OnInit="cboContactedPerson_Init" 
                                                    TextField="ContactedPerson" ValueField="ContactedPersonID" Width="150" Text='<%# Eval("ContactedPerson")%>'>
                                                    <ClientSideEvents SelectedIndexChanged="function(s,e){ontextchangedContact(s);}" />
                                                </dx:ASPxComboBox>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td colspan="6" height="7px">
                                            </td>
                                        </tr>
                                        <tr>
                                            <td class="lbl" align="right" width="150">
                                                <dx:ASPxLabel ID="LblPhone" runat="server" Text="Contacted Phone">
                                                </dx:ASPxLabel>
                                            </td>
                                            <td align="left" width="150">
                                                <dx:ASPxTextBox ID="txtContactedPhone" runat="server" ClientInstanceName="txtContactedPhone"
                                                    MaxLength="10" AutoCompleteType="Disabled" onkeypress="return PrecessKeyDecimal(this,event)"
                                                    Width="120" TabIndex="5" Text='<%# Eval("ContactedPhone")%>'>
                                                </dx:ASPxTextBox>
                                            </td>
                                            <td class="lbl" align="right" width="150">
                                                <dx:ASPxLabel ID="lblRemarks" runat="server" Text="Remarks">
                                                </dx:ASPxLabel>
                                            </td>
                                            <td align="left" width="150">
                                                <dx:ASPxMemo ID="txtRemarks" runat="server" Height="50" Width="150" ClientInstanceName="txtRemarks"
                                                    TabIndex="6" Text='<%# Eval("Remarks")%>'>
                                                </dx:ASPxMemo>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td colspan="6" align="center">
                                                <table align="center">
                                                    <tr>
                                                        <td align="center">
                                                            <dx:ASPxButton ID="btnGrdpdate" runat="server" Text="Update" AutoPostBack="false"
                                                                TabIndex="7" UseSubmitBehavior="false" CausesValidation="true" ClientInstanceName="btnGrdpdate">
                                                                <ClientSideEvents Click="function(s,e) {fnGridUpdateValidate(s,e);}" />
                                                            </dx:ASPxButton>
                                                        </td>
                                                        <td>
                                                            <dx:ASPxButton ID="btnGrdCancel" runat="server" Text="Cancel" AutoPostBack="false"
                                                                ClientInstanceName="btnGrdCancel" TabIndex="8">
                                                                <ClientSideEvents Click="function(s){gv_FeedBack.CancelEdit();}" />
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
                <td height="15">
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
