<%@ Page Language="VB" AutoEventWireup="false" CodeFile="Quotation_FeedBack.aspx.vb" Inherits="Reports_Quatation_FeedBack" %>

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

<script src="../js/Quotation_Feedback.js?v=2" type="text/javascript"></script>

<script src="../js/ideavalidation.js" type="text/javascript"></script>


<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>

    <script type="text/javascript">
        function OnBtnClientClick(s, e) {
            window.parent.fnHidepopup();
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

            <table align="center" width="px" class="pos">
                <tr>
                    <td>
                        <asp:HiddenField ID="hidCollectionStatusID" runat="server" />
                        <asp:HiddenField ID="hidStatus" runat="server" />
                        <asp:HiddenField ID="hidFollowupStatusID" runat="server" />                        
                        <asp:HiddenField ID="hidCurrdate" runat="server" />
                        <asp:HiddenField ID="hidQuotationID" runat="server" />
                        <asp:HiddenField ID="hidContactedPersonID" runat="server" />
                        <asp:HiddenField ID="hidContactedPerson" runat="server" />
                        <asp:HiddenField ID="hidCustomerStatus" runat="server" />
                        <asp:HiddenField ID="hidCustomerStatusID" runat="server" />
                        <asp:HiddenField ID="hidQuotationFeedBackID" runat="server"></asp:HiddenField>
                        <asp:HiddenField ID="hidCheck" runat="server" />
                        <asp:HiddenField ID="hidQuotationDate" runat="server" />
                    </td>
                </tr>
                
                <tr>
                    <td height="20"></td>
                </tr>
                <tr>
                    <td>


                        <asp:Panel ID="PnlFeedBack" runat="server" HorizontalAlign="Left">
                            <dxwgv:ASPxGridView ID="gv_FeedBack" runat="server" AutoGenerateColumns="false" ClientInstanceName="gv_FeedBack"
                                KeyFieldName="QuotationFeedbackID" Settings-ShowStatusBar="Visible"
                                Settings-ShowFooter="true" SettingsBehavior-AllowSort="false" Width="1320px">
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
                                    <dxwgv:GridViewDataColumn Caption="QuotationID" FieldName="QuotationID" Visible="false">
                                    </dxwgv:GridViewDataColumn>

                                    <dxwgv:GridViewDataDateColumn Caption="Date" FieldName="FollowupDate" VisibleIndex="1" Width="100">
                                        <HeaderStyle HorizontalAlign="Center" />
                                        <CellStyle HorizontalAlign="Center">
                                        </CellStyle>
                                        <PropertiesDateEdit DisplayFormatString="dd-MMM-yyyy">
                                        </PropertiesDateEdit>
                                    </dxwgv:GridViewDataDateColumn>
                                    <dxwgv:GridViewDataColumn Caption="FollowupStatusID" FieldName="FollowupStatusID" Visible="false">
                                    </dxwgv:GridViewDataColumn>
                                    <dxwgv:GridViewDataColumn Caption="Followup Status" FieldName="FollowupStatus" VisibleIndex="2" Width="150">
                                        <HeaderStyle HorizontalAlign="Center" />
                                        <CellStyle HorizontalAlign="Left">
                                        </CellStyle>
                                    </dxwgv:GridViewDataColumn>
                                    <dxwgv:GridViewDataColumn Caption="Competitors" FieldName="Competitors" VisibleIndex="3" Width="90">
                                        <HeaderStyle HorizontalAlign="Center" />
                                        <CellStyle HorizontalAlign="Left">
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
                                        VisibleIndex="5" Width="100">
                                        <HeaderStyle HorizontalAlign="Center" />
                                        <CellStyle HorizontalAlign="Left">
                                        </CellStyle>
                                    </dxwgv:GridViewDataColumn>
                                    <dxwgv:GridViewDataColumn Caption="Contacted Phone" FieldName="ContactedPhone" VisibleIndex="6"
                                        Width="100">
                                        <HeaderStyle HorizontalAlign="Center" />
                                        <CellStyle HorizontalAlign="Left">
                                        </CellStyle>
                                    </dxwgv:GridViewDataColumn>
                                    <dxwgv:GridViewDataColumn Caption="Feedback Remarks" FieldName="FollowupRemarks" VisibleIndex="7"
                                        Width="120">
                                        <HeaderStyle HorizontalAlign="Center" />
                                        <CellStyle HorizontalAlign="Left">
                                        </CellStyle>
                                    </dxwgv:GridViewDataColumn>
                                    <dxwgv:GridViewDataColumn Caption="CustomerStatusID" FieldName="CustomerStatusID" Visible="false">
                                    </dxwgv:GridViewDataColumn>
                                    <dxwgv:GridViewDataColumn Caption="Customer Status" FieldName="CustomerStatus" VisibleIndex="8"
                                        Width="100">
                                        <HeaderStyle HorizontalAlign="Center" />
                                        <CellStyle HorizontalAlign="Left">
                                        </CellStyle>
                                    </dxwgv:GridViewDataColumn>
                                    <dxwgv:GridViewDataColumn Caption="Customer Feedback" FieldName="CustomerRemarks" VisibleIndex="9"
                                        Width="120">
                                        <HeaderStyle HorizontalAlign="Center" />
                                        <CellStyle HorizontalAlign="Left">
                                        </CellStyle>
                                    </dxwgv:GridViewDataColumn>
                                    <dxwgv:GridViewDataDateColumn Caption="Order Expected Date" FieldName="OrderExpectedDate"
                                        VisibleIndex="10" Width="100">
                                        <HeaderStyle HorizontalAlign="Center" />
                                        <CellStyle HorizontalAlign="Center">
                                        </CellStyle>
                                        <PropertiesDateEdit DisplayFormatString="dd-MMM-yyyy">
                                        </PropertiesDateEdit>
                                    </dxwgv:GridViewDataDateColumn>
                                    <dxwgv:GridViewCommandColumn ShowEditButton="true" ShowDeleteButton="true">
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
                                                <td class="lbl" align="right" width="100">
                                                    <dx:ASPxLabel ID="lblDate" Width="150" Text="Date" runat="server" CssClass="lbl">
                                                    </dx:ASPxLabel>
                                                </td>
                                                <td align="left" width="100">
                                                    <dx:ASPxDateEdit ID="dtDate" runat="server" TabIndex="1" ClientInstanceName="dtDate"
                                                        Width="100" OnInit="Date_Init" AllowUserInput="false" DisplayFormatString="dd-MMM-yyyy" EditFormatString="dd-MMM-yyyy"
                                                        EditFormat="Custom">
                                                    </dx:ASPxDateEdit>
                                                </td>
                                                <td class="lbl" align="right" width="100">
                                                    <dx:ASPxLabel ID="lblFollowUpStatus" Width="120" runat="server" Text="Followup Status">
                                                    </dx:ASPxLabel>
                                                </td>
                                                <td align="left" width="100">
                                                    <dx:ASPxComboBox ID="cboFollowupStatus" ClientInstanceName="cboFollowupStatus" runat="server" tabIndex="2"  OnInit="cboFollowupStatus_Init"
                                                        EnableIncrementalFiltering="true" TextField="FollowupStatus" ValueField="FollowupStatusID" Width="150">
                                                        <ClientSideEvents SelectedIndexChanged="function(s,e){ontextchangedStatus(s);}" />
                                                    </dx:ASPxComboBox>
                                                </td>
                                                <td class="lbl" align="right" width="100">
                                                 <%-- <dx:ASPxLabel ID="lblCompetitors" width="100" runat="server" Text="Competitors">
                                                    </dx:ASPxLabel>--%>
                                                </td>
                                                <td align="left" width="100">
                                                    <dx:ASPxCheckBox ID="chkCheck" runat="server" TabIndex="3" OnInit="chkCheck_Init" Text ="Competitors" > 

                                                    </dx:ASPxCheckBox>
                                                    
                                                </td>

                                                <td class="lbl" align="right" width="100">
                                                    <dx:ASPxLabel ID="lblFollowupDate" Width="150" Text="Next Followup On" runat="server"
                                                        CssClass="lbl">
                                                    </dx:ASPxLabel>
                                                </td>
                                                <td align="left" width="100">
                                                    <dx:ASPxDateEdit ID="dtFollowUpDate" CssClass="txtbox" DisplayFormatString="dd-MMM-yyyy"
                                                        OnInit="dtFollowUpDate_Init" ClientInstanceName="dtFollowUpDate" runat="server"
                                                        EditFormatString="dd-MMM-yyyy" AllowUserInput="false" EditFormat="Custom" TabIndex="4"
                                                        Width="100" Text='<%# Eval("NextFollowupOn")%>'>
                                                </dx:ASPxDateEdit>
                                                </td>

                                               
                                            </tr>
                                            <tr>
                                                <td colspan="6" height="7px"></td>
                                            </tr>
                                            <tr>
                                                 <td class="lbl" align="right" width="100">
                                                    <dx:ASPxLabel ID="lblContactedPerson" runat="server" Text="Contacted Person">
                                                    </dx:ASPxLabel>
                                                </td>
                                                <td align="left" width="100">
                                                    <dx:ASPxComboBox ID="cboContactedPerson" ClientInstanceName="cboContactedPerson" 
                                                    EnableIncrementalFiltering="true" TabIndex="5" runat="server" OnInit="cboContactedPerson_Init" 
                                                    TextField="ContactedPerson" ValueField="ContactedPersonID" Width="150" > <%--Text='<%# Eval("ContactedPerson")%>'--%>
                                                    <ClientSideEvents SelectedIndexChanged="function(s,e){ontextchangedContact(s);}" />
                                                </dx:ASPxComboBox>
                                                </td>

                                                <td class="lbl" align="right" width="100">
                                                    <dx:ASPxLabel ID="LblPhone" runat="server" Text="Contacted Phone">
                                                    </dx:ASPxLabel>
                                                </td>
                                                <td align="left" width="100">
                                                <dx:ASPxTextBox ID="txtContactedPhone" runat="server" ClientInstanceName="txtContactedPhone"
                                                    MaxLength="50" AutoCompleteType="Disabled" onkeypress="return PrecessKeyDecimal(this,event)"
                                                    Width="120" TabIndex="6" Text='<%# Eval("ContactedPhone")%>'>
                                                </dx:ASPxTextBox>
                                                </td>

                                                <td class="lbl" align="right" width="100">
                                                    <dx:ASPxLabel ID="lblRemarks" runat="server" Text="Feedback Remarks" Width="100">
                                                    </dx:ASPxLabel>
                                                </td>
                                                <td align="left" width="100">
                                                    <dx:ASPxMemo ID="txtFeedbackRemarks" runat="server" Height="50" TabIndex="7" Width="150" ClientInstanceName="txtFeedbackRemarks"
                                                       Text='<%# Eval("FollowupRemarks")%>'>
                                                    </dx:ASPxMemo>
                                                </td>

                                                <td class="lbl" align="right" width="100">
                                                    <dx:ASPxLabel ID="lblCustomerStatus" Width="150" runat="server" Text="Customer Status">
                                                    </dx:ASPxLabel>
                                                </td>
                                                <td align="right" width="100">
                                                    <dx:ASPxComboBox ID="cboCustomerStatus" ClientInstanceName="cboCustomerStatus" runat="server" Width="120" OnInit ="cboCustomerStatus_Init"
                                                         EnableIncrementalFiltering="true" TabIndex="8" TextField="CustomerStatus" ValueField="CustomerStatusID" >
                                                        <ClientSideEvents SelectedIndexChanged="function(s,e){ontextchangedCustomerStatus(s);}" />
                                                    </dx:ASPxComboBox>

                                                </td>

                                               

                                            </tr>
                                            <tr>
                                                 <td class="lbl" align="right" width="100">
                                                    <dx:ASPxLabel ID="lblCustomerFeedback" runat="server" Text="Customer Feedback">
                                                    </dx:ASPxLabel>
                                                </td>
                                                <td align="left" width="100">
                                                    <dx:ASPxMemo ID="txtCustomerFeedback" runat="server" Height="50" TabIndex="9" Width="150" ClientInstanceName="txtCustomerFeedback"
                                                        Text='<%# Eval("CustomerRemarks")%>'>
                                                    </dx:ASPxMemo>
                                                </td>

                                                <td class="lbl" align="right" width="100">
                                                    <dx:ASPxLabel ID="lblOrderExpectedDate" Width="150" Text="Order Expected Date" runat="server"
                                                        CssClass="lbl">
                                                    </dx:ASPxLabel>
                                                </td>
                                                <td align="left" width="100">
                                                    <dx:ASPxDateEdit ID="dtOrderExpectedDate" CssClass="txtbox" DisplayFormatString="dd-MMM-yyyy"
                                                        OnInit="dtOrderExpectedDate_Init" ClientInstanceName="dtOrderExpectedDate" runat="server"
                                                        EditFormatString="dd-MMM-yyyy" AllowUserInput="false" EditFormat="Custom" TabIndex="10"
                                                        Width="100">
                                                        <%--Text='<%# Eval("OrderExpectedDate")%>'--%>
                                                    </dx:ASPxDateEdit>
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
                                                                <dx:ASPxButton ID="btnGrdpdate" runat="server" Text="Update" AutoPostBack="false"
                                                                     UseSubmitBehavior="false" TabIndex="11" CausesValidation="true" ClientInstanceName="btnGrdpdate">
                                                                    <ClientSideEvents Click="function(s,e) {fnGridUpdateValidate(s,e);}" />
                                                                </dx:ASPxButton>
                                                            </td>
                                                            <td style="padding-left:10px">
                                                                <dx:ASPxButton ID="btnGrdCancel" runat="server" Text="Cancel" AutoPostBack="false"
                                                                    ClientInstanceName="btnGrdCancel" TabIndex="12">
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
