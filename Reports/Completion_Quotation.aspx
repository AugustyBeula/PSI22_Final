<%@ Page Title="" Language="VB"  AutoEventWireup="false" CodeFile="Completion_Quotation.aspx.vb" Inherits="Reports_Completion_Quotation" %>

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
<script src="../js/Completion_QuotationFollowUp.js?v=1.3" type="text/javascript"></script>
<script src="../js/ideavalidation.js" type="text/javascript"></script>
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title id="PopupTitle" runat="server"></title>

    <script>
        function OnBtnClientClick(s, e) {
            window.parent.fnHidepopupEscalate();
        }
    </script>

    <style type="text/css">
        .pos {
            width: 206px;
        }
    </style>

</head>
<body>
    <form id="form1" runat="server">
        <div>
            <table align="center" class="pos" width="700px">
                <tr>
                    <td>
                        <asp:HiddenField ID="hidClosureStatusID" runat="server" />
                        <asp:HiddenField ID="hidClosureStatus" runat="server" />
                        <asp:HiddenField ID="hidQuotationID" runat="server" />
                        <asp:HiddenField ID="hidCurrdate" runat="server" />
                       <asp:HiddenField ID="hidExeExecutiveID" runat="server" />
                        <asp:HiddenField ID="hidExeExecutive" runat="server" />
                        <asp:HiddenField ID="hidQuotationDate" runat="server" />
                    </td>
                </tr>
                <tr>
                    <td height="15" align="left">
                        <table align="center">
                            <%--<tr>
                                <td width="100">
                                    <asp:Label ID="lblCustomerName" runat="server" Width="200" Text="Customer Name :" Font-Size="Small" CssClass="lbl_dis"></asp:Label>
                                </td>
                                <td>
                                    <asp:Label ID="lblName" runat="server" Width="300" Text="" Font-Size="Medium" Align="Left" CssClass="lbl_dis"></asp:Label>
                                </td>

                                <td>
                                    <asp:Label ID="lblQuotationDate" runat="server" Width="200" Text="Quotation Date :" Font-Size="Small" CssClass="lbl_dis"></asp:Label>
                                </td>
                                <td>
                                    <asp:Label ID="lblQDate" runat="server" Width="100" Text="" Font-Size="Medium"  Align="Left" CssClass="lbl_dis"></asp:Label>
                                </td>
                            </tr>--%>
                        </table>
                    </td>
                </tr>
                <tr>
                    <td height="20"></td>
                </tr>
                <tr>
                    <td>
                        <asp:Panel ID="PnlCompletion" runat="server" Width="700px">
                            <dxwgv:ASPxGridView ID="gv_Completion" runat="server" AutoGenerateColumns="false"  ClientInstanceName="gv_Completion"
                                EnableCallBacks="true" KeyFieldName="ClosureStatusID" Settings-ShowStatusBar="Visible" 
                                Settings-ShowFooter="true" SettingsBehavior-AllowSort="false" Width="700px">



                                <Styles AlternatingRow-CssClass="grd_altcolrs"  Row-CssClass="grd_content" Header-CssClass="grd_head"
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
                                     <dxwgv:GridViewCommandColumn ShowEditButton="true" ShowDeleteButton="true">
                                    </dxwgv:GridViewCommandColumn>
                             
                           
                                    <dxwgv:GridViewDataColumn Caption="ClosureStatusID" FieldName="ClosureStatusID"
                                        Visible="false">
                                    </dxwgv:GridViewDataColumn>
                                    <dxwgv:GridViewDataColumn Caption="Closure Status" FieldName="ClosureStatus" VisibleIndex="1" >
                                    </dxwgv:GridViewDataColumn>
                                    <dxwgv:GridViewDataColumn Caption="ClosedBy" FieldName="ClosedBy" Visible="false" >
                                    </dxwgv:GridViewDataColumn>
                                    <dxwgv:GridViewDataColumn Caption="Closed By" FieldName="ClosedByName" VisibleIndex="2" >
                                    </dxwgv:GridViewDataColumn>
                                         <dxwgv:GridViewDataDateColumn Caption="Closed Date" FieldName="ClosedDate"  VisibleIndex="3"
                                        Width="130">
                                        <HeaderStyle HorizontalAlign="Center" />
                                        <CellStyle HorizontalAlign="Center">
                                        </CellStyle>
                                        <PropertiesDateEdit DisplayFormatString="dd-MMM-yyyy">
                                        </PropertiesDateEdit>
                                    </dxwgv:GridViewDataDateColumn>
                                      <dxwgv:GridViewDataColumn Caption="Mode" FieldName="Mode"  Visible="false" >
                                    </dxwgv:GridViewDataColumn>
                                   
                                </Columns>
                                <Styles>
                                    <Header BackColor="#3C7FAF" Font-Bold="True" ForeColor="White">
                                    </Header>
                                    <AlternatingRow BackColor="#B1D6FA">
                                    </AlternatingRow>
                                    <Footer BackColor="#3C7FAF" ForeColor="White" HorizontalAlign="left">
                                    </Footer>
                                </Styles>
                                <SettingsBehavior ConfirmDelete="true"/>
                                <SettingsEditing Mode="EditFormAndDisplayRow" EditFormColumnCount="3" NewItemRowPosition="Top"
                                    PopupEditFormHorizontalAlign="WindowCenter" PopupEditFormVerticalAlign="WindowCenter" />
                                <Templates>
                                    <EditForm>
                                        <table width="700px">
                                            <tr>
                                               
                                                <td  style="padding-left:10px"  >
                                                   
                                                     <dx:ASPxComboBox ID="cboClosureStatus" ClientInstanceName="cboClosureStatus" runat="server"
                                                        TabIndex="1" OnInit="cboClosureStatus_Init"  Caption="Closure Status"  ValueField="ClosureStatusID" >
                                                       <ClientSideEvents SelectedIndexChanged="function(s,e){ontextchangedStatus(s);}" />
                                                         </dx:ASPxComboBox>
                                                </td>
                                                    <td  style="padding-left:10px"  >
                                                   
                                                     <dx:ASPxComboBox ID="cboClosedBy" ClientInstanceName="cboClosedBy" runat="server"
                                                        TabIndex="2" OnInit="cboClosedBy_Init"  Caption="Closed By"   ValueField="EscalateToID" >
                                                       <ClientSideEvents SelectedIndexChanged="function(s,e){ontextchangedExecutive(s);}" />
                                                         </dx:ASPxComboBox>
                                                </td>
                                                <td>
                                                  <dx:ASPxDateEdit ID="dtEscalateDate" runat="server" TabIndex="3" ClientInstanceName="dtEscalateDate"
                                                        OnInit="Date_Init" Caption="Closed Date" AllowUserInput="false" EditFormatString="dd-MMM-yyyy" EditFormat="Custom"
                                                         Text='<%# Eval("ClosedDate")%>'>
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
                                                                    TabIndex="5" UseSubmitBehavior="false" CausesValidation="true" ClientInstanceName="btnGrdpdate">
                                                                    <ClientSideEvents Click="function(s,e) {fnGridUpdateValidate(s,e);}" />
                                                                </dx:ASPxButton>
                                                            </td>
                                                            <td>
                                                                <dx:ASPxButton ID="btnGrdCancel" runat="server" Text="Cancel" AutoPostBack="false"
                                                                    ClientInstanceName="btnGrdCancel" TabIndex="5">
                                                                    <ClientSideEvents Click="function(s){gv_Completion.CancelEdit();}" />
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
