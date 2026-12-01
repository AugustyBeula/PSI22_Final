<%@ Page Language="VB" MasterPageFile="~/General/MasterPage.master" AutoEventWireup="true"
    CodeFile="GSTRFiling.aspx.vb" Inherits="Masters_GSTRFiling" Title="GST Filing" %>

<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dxtc" %>
<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dxwgv" %>

<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dxe" %>
<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dxw" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
<script type="text/javascript">
   function showHide()
    {
    var pnl=document.getElementById("IdeatecMaster_ContentPlaceHolder1_Pnl_hideShow");
    pnl.style.display="none";
    }
       function fnvalidate()
    {
      var strerrmsg="";
      var cboState=document.getElementById("IdeatecMaster_ContentPlaceHolder1_cboStates");
     if (cboState.selectedIndex=="0")
        strerrmsg+="State \n";
     if(strerrmsg!="")
       {
        alert("Enter Valid Data for.\n" +strerrmsg);
        return false;
       }
     else
        return true;
   }
   
   function fnvalidateGrid()
   {
   if (GvGSTRNonFilling.GetSelectedRowCount()==0)
   {
   alert("Select atleast one row.");
   return false;
   }
   else
   {
   return true;
   }
   }

   function fnvalidateExport() {

       var strmsg = ""
       var cboExport = document.getElementById("IdeatecMaster_ContentPlaceHolder1_cboExport")
       if (cboExport.value == "-1") {
           strmsg = "Export Type \n"
       }

       if (strmsg != "") {
           var strerrmsg = "Enter Valid Data For .\n"
           alert(strerrmsg + strmsg);
           return false;
       }
       else
           return true;
   }

   
</script>
    <link href="../css/GSTFiling.css" rel="stylesheet" type="text/css" />

    <script language='javascript' src="../js/calendar.js" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar-en.js" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar-setup.js" type="text/javascript"></script>

    <script language='javascript' src="../js/RP_Date_RequestHandler.js" type="text/javascript"></script>

    <br />
    <asp:ScriptManager ID="SM_InvExpToTally" EnablePartialRendering="true" runat="server">
    </asp:ScriptManager>
    <asp:HiddenField ID="hidCurrDt" runat="server" />
    <asp:UpdateProgress ID="udpMsg" runat="server" AssociatedUpdatePanelID="UpdatePanel1">
        <ProgressTemplate>
            <img src="../images/Progress.gif" alt="" />&nbsp;
        </ProgressTemplate>
    </asp:UpdateProgress>
    <table border="0" cellpadding="0" cellspacing="0" width="1250" class="bor_table"
        align="center">
        <tr>
            <td class="head">
                GSTR1 Filing
            </td>
        </tr>
        <tr>
            <td height="10">
                <asp:HiddenField ID="hidGUID" runat="server" />
            </td>
        </tr>
        <tr>
            <td height="10">
            </td>
        </tr>
        <tr>
            <td>
                <table border="0" cellpadding="0" cellspacing="0" width="750" align="center">
                    <tr>
                        <td colspan="2" align="center">
                            <asp:UpdatePanel ID="UpdatePanel2" runat="server" UpdateMode="Conditional">
                                <ContentTemplate>
                                    <table><tr>
                                     <td class="lbl">
                                                State
                                            </td>
                                            <td>
                                                <asp:DropDownList ID="cboStates" runat="server" CssClass="txtbox" Width="200" TabIndex="1" onchange="showHide();" >
                                                </asp:DropDownList>
                                            </td>
                                        
                                            <td align="right">
                                                <dxe:ASPxLabel ID="lbl_Statis" runat="server" Text="Voucher Status" CssClass="lbl">
                                                </dxe:ASPxLabel>
                                            </td>
                                            <td>
                                                <dxe:ASPxComboBox ID="cboStatusExport" AutoPostBack="true" TabIndex="0" runat="server"
                                                    Width="100" CssClass="txtbox" Height="20">
                                                    <Items>
                                                        <dxe:ListEditItem Text="All" Value="-1" />
                                                        <dxe:ListEditItem Text="New" Value="1" />
                                                        <dxe:ListEditItem Text="Modified" Value="2" />
                                                    </Items>
                                                </dxe:ASPxComboBox>
                                            </td>
                                        </tr>
                                    </table>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="2" height="5">
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <dxe:ASPxLabel ID="lbl1" runat="server" Text="1. Last GST Filing done for the month of"
                                CssClass="lbl">
                            </dxe:ASPxLabel>
                        </td>
                        <td>
                            <asp:LinkButton ID="lnk_lastGSTRfilled" runat="server" CssClass="lbl" ForeColor="blue"
                                Font-Underline="true" TabIndex="1"  OnClientClick="return fnvalidate();"></asp:LinkButton> &nbsp; &nbsp;
                                   <dxe:ASPxLabel ID="lbl_NilReturn" runat="server" Font-Bold="true" ForeColor="Red"
                                CssClass="lbl">
                            </dxe:ASPxLabel>
                        </td>
                        <td>
                       
                       <%-- Text="Click Here"--%>
                         <%--   <ajaxToolkit:ModalPopupExtender TargetControlID="lnk_lastGSTRfilled" ID="pnlModal_ModalPopupExtender"
                                runat="server" DynamicServicePath="" Enabled="True" BackgroundCssClass="modalBackground"
                                PopupControlID="pnlpopup" DropShadow="false" CancelControlID="btn_close">
                            </ajaxToolkit:ModalPopupExtender>--%>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="2" height="5">
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <dxe:ASPxLabel ID="lbl2" runat="server" Text="2. Next GST Filing to be done for the month of"
                                CssClass="lbl">
                            </dxe:ASPxLabel>
                        </td>
                        <td>
                            <asp:LinkButton ID="lnk_NextGSTRFilling" runat="server" CssClass="lbl" ForeColor="blue"
                                Font-Underline="true" TabIndex="2" OnClientClick="return fnvalidate();"></asp:LinkButton>
                                  &nbsp;
                                  
                         <%--  <dxe:ASPxLabel ID="lbl_monthwise" runat="server" Font-Bold="true" ForeColor="Green"
                                CssClass="lbl">
                            </dxe:ASPxLabel>--%>
                            &nbsp;
                            <dxe:ASPxLabel ID="lbl_Remainingdays" runat="server" Font-Bold="true" ForeColor="green"
                                CssClass="lbl">
                            </dxe:ASPxLabel>
                        </td>
                    </tr>
                    <tr>
                        <td>
                        </td>
                        <td>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="2" height="10">
                        </td>
                    </tr>
                    <tr>
                        <td colspan="2" align="center">
                        <table>
                        <tr>
                        <td>
                           <asp:Button ID="btn_Return" runat="server" Text="Nil Return"  CssClass="btn" TabIndex="12">
                            </asp:Button>
                        </td>
                        <td>
                          <asp:Button ID="btn_Clear" runat="server" Text="Clear" CssClass="btn" TabIndex="12">
                            </asp:Button>
                        </td>

                        <td  width="10">
                        </td>
                        <td>
                            <asp:Button ID="btnValidate" runat="server" Text="Validate GST Number" CssClass="btn" TabIndex="5"  />
                        </td>
                        </tr>
                        
                              <tr>
                                <td colspan="4" >
                                     <asp:UpdatePanel id="UpdatePanelMSG" runat="server" UpdateMode="Always">
                                    <ContentTemplate>
                                    <asp:Label ID="lblMessage" runat="server" CssClass="error_msg" align="center" Text=""></asp:Label>
                                        </ContentTemplate>
                                         </asp:UpdatePanel>
                                </td>
                                </tr>

                            <tr>
                                
                            <td align="center">
                                <asp:UpdatePanel id="pnlProgressImage" runat="server" UpdateMode="Conditional">
                                    <ContentTemplate>
                                        <asp:UpdateProgress id="UpdateProgress1" runat="server">
                                        <ProgressTemplate>
                                            <div id="processMessage">
                                        Validating…<br />
                                        <br />
                                        <img src="../images/Progress.gif" alt="" />&nbsp;
                                        </ProgressTemplate>
                                        </asp:UpdateProgress> 
                                    </ContentTemplate>

                                    <Triggers>
                                    <asp:AsyncPostBackTrigger ControlID="btnValidate" EventName="Click"></asp:AsyncPostBackTrigger>
                                    </Triggers>
                                </asp:UpdatePanel> 
                            </td>
                            </tr>



                        </table>
                          
                        </td>
                    </tr>
                    <tr>
                        <td colspan="2" height="10">
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td height="10">
            </td>
        </tr>
        <tr>
            <td align="center">
                <asp:UpdatePanel ID="UpdatePanel1" runat="server" UpdateMode="Conditional">
                    <ContentTemplate>
                       <asp:Panel ID="Pnl_hideShow" CssClass="hiddencol" runat="server">
                        <table>
                         <tr>
                                <td align="center">
                                    <asp:Button ID="btnUpdateFile" runat="server" Text="Update" CssClass="btn" Visible="false" OnClientClick="return fnvalidateGrid();"
                                        TabIndex="13" />
                                </td>
                            </tr>
                             <tr>
                                <td align="center">
                                    <asp:Label runat="server" ID="lblErr" CssClass="error_msg"></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td height="2">
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <dxwgv:ASPxGridView ID="gvwGSTRFilling" ClientInstanceName="gvwGSTRFilling" runat="server"
                                        AutoGenerateColumns="False" SettingsPager-Mode="ShowPager" KeyFieldName="SNo"
                                        Styles-SelectedRow-CssClass="dxwgvFocusedRow">
                                        <SettingsEditing Mode="EditForm" NewItemRowPosition="Bottom" />
                                        <Columns>
                                            <dxwgv:GridViewDataColumn Caption="" FieldName="VID" Visible="false">
                                                <DataItemTemplate>
                                                    <dxe:ASPxLabel ID="lbl_VID" runat="server" Text='<%# Eval("VID")%>'>
                                                    </dxe:ASPxLabel>
                                                </DataItemTemplate>
                                                <CellStyle CssClass="hiddencol">
                                                </CellStyle>
                                            </dxwgv:GridViewDataColumn>
                                            <dxwgv:GridViewDataColumn Caption="V.No" VisibleIndex="0" FieldName="VNo" Width="50">
                                                <HeaderStyle HorizontalAlign="Center" />
                                                <CellStyle HorizontalAlign="Left">
                                                </CellStyle>
                                            </dxwgv:GridViewDataColumn>
                                            <dxwgv:GridViewDataDateColumn Caption="V.Date" FieldName="VDate" PropertiesDateEdit-DisplayFormatString="dd-MMM-yyyy"
                                                Width="90" Settings-AllowAutoFilter="false" >
                                                <HeaderStyle HorizontalAlign="Center" />
                                                <CellStyle HorizontalAlign="Left">
                                                </CellStyle>
                                            </dxwgv:GridViewDataDateColumn>
                                            <dxwgv:GridViewDataColumn Caption="Module Type" FieldName="ModuleType" Width="100">
                                                <DataItemTemplate>
                                                    <dxe:ASPxLabel ID="lbl_Moduletype" runat="server" Text='<%# Eval("ModuleType")%>'>
                                                    </dxe:ASPxLabel>
                                                </DataItemTemplate>
                                                <HeaderStyle HorizontalAlign="Center" />
                                                <CellStyle HorizontalAlign="Left">
                                                </CellStyle>
                                            </dxwgv:GridViewDataColumn>
                                            <dxwgv:GridViewDataColumn Caption="Supplier/Customer Name" FieldName="Supplier/Customer Name"
                                                Width="180">
                                                <HeaderStyle HorizontalAlign="Center" />
                                                <CellStyle HorizontalAlign="Left">
                                                </CellStyle>
                                            </dxwgv:GridViewDataColumn>
                                            <dxwgv:GridViewDataColumn Caption="Supplier/Customer GSTIN" FieldName="GSTIN" Width="160">
                                                <HeaderStyle HorizontalAlign="Center" />
                                                <CellStyle HorizontalAlign="Left">
                                                </CellStyle>
                                            </dxwgv:GridViewDataColumn>
                                            <dxwgv:GridViewDataColumn Caption="Total Qty" FieldName="TotalQuantity" Width="90">
                                                <HeaderStyle HorizontalAlign="Center" />
                                                <CellStyle HorizontalAlign="right">
                                                </CellStyle>
                                            </dxwgv:GridViewDataColumn>
                                            <dxwgv:GridViewDataColumn Caption="Total Amount" FieldName="TotalAmount" Width="90">
                                                <HeaderStyle HorizontalAlign="Center" />
                                                <CellStyle HorizontalAlign="right">
                                                </CellStyle>
                                            </dxwgv:GridViewDataColumn>
                                            <dxwgv:GridViewDataColumn Caption="Total TaxAmount" FieldName="TotalTaxAmount" Width="100">
                                                <HeaderStyle HorizontalAlign="Center" />
                                                <CellStyle HorizontalAlign="right">
                                                </CellStyle>
                                            </dxwgv:GridViewDataColumn>
                                            <dxwgv:GridViewDataColumn Caption="Filing Month" FieldName="FilingMonth" Width="70">
                                                <HeaderStyle HorizontalAlign="Center" />
                                                <CellStyle HorizontalAlign="Left">
                                                </CellStyle>
                                            </dxwgv:GridViewDataColumn>
                                            <dxwgv:GridViewDataColumn Caption="Filing Year" FieldName="FilingYear" Width="80">
                                                <HeaderStyle HorizontalAlign="Center" />
                                                <CellStyle HorizontalAlign="right">
                                                </CellStyle>
                                            </dxwgv:GridViewDataColumn>
                                            <dxwgv:GridViewDataColumn Caption="Voucher Status" FieldName="VStatus" Width="100">
                                                <HeaderStyle HorizontalAlign="Center" />
                                                <CellStyle HorizontalAlign="Left">
                                                </CellStyle>
                                            </dxwgv:GridViewDataColumn>
                                            <dxwgv:GridViewDataCheckColumn Caption="Is Filing" FieldName="IsFiling" Visible="false"
                                                Width="60">
                                                <HeaderStyle HorizontalAlign="Center" />
                                                <CellStyle HorizontalAlign="Left">
                                                </CellStyle>
                                                <%-- <DataItemTemplate>
                             <dxe:ASPxCheckBox ID="chkIsFilled" runat="server" ClientEnabled="false"   Checked ='<%# Eval("IsFiling")%>' ClientInstanceName ="chkIsFilled"  >
                   </dxe:ASPxCheckBox>
                            </DataItemTemplate>--%>
                                            </dxwgv:GridViewDataCheckColumn>
                                        </Columns>
                                        <Settings ShowFooter="True" ShowFilterRow="True" ShowFilterBar="Visible" ShowFilterRowMenu="True"
                                            ShowGroupPanel="True" ShowHeaderFilterButton="True" />
                                        <SettingsBehavior ColumnResizeMode="Disabled" />
                                        <SettingsPager AllButton-Visible="true" PrevPageButton-Visible="true" PageSize="20"
                                            NextPageButton-Visible="true">
                                        </SettingsPager>
                                    </dxwgv:ASPxGridView>
                                    <dxwgv:ASPxGridView ID="GvGSTRNonFilling" ClientInstanceName="GvGSTRNonFilling" runat="server"
                                        Visible="false" AutoGenerateColumns="False" SettingsPager-Mode="ShowPager" KeyFieldName="SNo"
                                        Styles-SelectedRow-CssClass="dxwgvFocusedRow">
                                        <SettingsEditing Mode="EditForm" NewItemRowPosition="Bottom" />
                                        <Columns>
                                            <dxwgv:GridViewDataColumn Caption="" FieldName="VID" Visible="false">
                                                <DataItemTemplate>
                                                    <dxe:ASPxLabel ID="lbl_VID" runat="server" Text='<%# Eval("VID")%>'>
                                                    </dxe:ASPxLabel>
                                                </DataItemTemplate>
                                                <CellStyle CssClass="hiddencol">
                                                </CellStyle>
                                            </dxwgv:GridViewDataColumn>
                                            <dxwgv:GridViewDataColumn Caption="V.No" VisibleIndex="0" FieldName="VNo" Width="50">
                                                <HeaderStyle HorizontalAlign="Center" />
                                                <CellStyle HorizontalAlign="Left">
                                                </CellStyle>
                                            </dxwgv:GridViewDataColumn>
                                            <dxwgv:GridViewDataDateColumn Caption="V.Date" FieldName="VDate" PropertiesDateEdit-DisplayFormatString="dd-MMM-yyyy"
                                                Width="100" Settings-AllowAutoFilter="false">
                                                <HeaderStyle HorizontalAlign="Center" />
                                                <CellStyle HorizontalAlign="Left">
                                                </CellStyle>
                                            </dxwgv:GridViewDataDateColumn>
                                            <dxwgv:GridViewDataColumn Caption="Module Type" FieldName="ModuleType" Width="100">
                                                <DataItemTemplate>
                                                    <dxe:ASPxLabel ID="lbl_Moduletype" runat="server" Text='<%# Eval("ModuleType")%>'>
                                                    </dxe:ASPxLabel>
                                                </DataItemTemplate>
                                                <HeaderStyle HorizontalAlign="Center" />
                                                <CellStyle HorizontalAlign="Left">
                                                </CellStyle>
                                            </dxwgv:GridViewDataColumn>
                                            <dxwgv:GridViewDataColumn Caption="Supplier/Customer Name" FieldName="Supplier/Customer Name"
                                                Width="200">
                                                <HeaderStyle HorizontalAlign="Center" />
                                                <CellStyle HorizontalAlign="Left">
                                                </CellStyle>
                                            </dxwgv:GridViewDataColumn>
                                            <dxwgv:GridViewDataColumn Caption="Supplier/Customer GSTIN" FieldName="GSTIN" Width="160">
                                                <HeaderStyle HorizontalAlign="Center" />
                                                <CellStyle HorizontalAlign="Left">
                                                </CellStyle>
                                            </dxwgv:GridViewDataColumn>
                                            <dxwgv:GridViewDataColumn Caption="Total Qty" FieldName="TotalQuantity" Width="100">
                                                <HeaderStyle HorizontalAlign="Center" />
                                                <CellStyle HorizontalAlign="right">
                                                </CellStyle>
                                            </dxwgv:GridViewDataColumn>
                                            <dxwgv:GridViewDataColumn Caption="Total Amount" FieldName="TotalAmount" Width="100">
                                                <HeaderStyle HorizontalAlign="Center" />
                                                <CellStyle HorizontalAlign="right">
                                                </CellStyle>
                                            </dxwgv:GridViewDataColumn>
                                            <dxwgv:GridViewDataColumn Caption="Total TaxAmount" FieldName="TotalTaxAmount" Width="110">
                                                <HeaderStyle HorizontalAlign="Center" />
                                                <CellStyle HorizontalAlign="right">
                                                </CellStyle>
                                            </dxwgv:GridViewDataColumn>
                                            <dxwgv:GridViewDataColumn Caption="Voucher Status" FieldName="VStatus" Width="100">
                                                <HeaderStyle HorizontalAlign="Center" />
                                                <CellStyle HorizontalAlign="Left">
                                                </CellStyle>
                                            </dxwgv:GridViewDataColumn>
                                            <dxwgv:GridViewCommandColumn Caption="#" ShowSelectCheckbox="true" Width="15">
                                                <HeaderTemplate>
                                                    <input type="checkbox" onclick="GvGSTRNonFilling.SelectAllRowsOnPage(this.checked);"
                                                        title="Select/Unselect all rows on the page" />
                                                </HeaderTemplate>
                                            </dxwgv:GridViewCommandColumn>
                                        </Columns>
                                        <Settings ShowFooter="True" ShowFilterRow="True" ShowFilterBar="Visible" ShowFilterRowMenu="True"
                                            ShowGroupPanel="True" ShowHeaderFilterButton="True" />
                                        <SettingsBehavior ColumnResizeMode="Disabled" />
                                        <SettingsPager AllButton-Visible="true" PrevPageButton-Visible="true" PageSize="20"
                                            NextPageButton-Visible="true">
                                        </SettingsPager>
                                    </dxwgv:ASPxGridView>
                                </td>
                            </tr>
                            <tr>
                                <td height="2">
                                    &nbsp;
                                </td>
                            </tr>
                            <tr>
                                <td align="center">
                                    <asp:Button ID="btnUpdate" runat="server" Text="Update" CssClass="btn" Visible="false" OnClientClick="return fnvalidateGrid();"
                                        TabIndex="13" />
                                </td>
                            </tr>
                            <tr>
                                <td height="2">
                                </td>
                            </tr>
                            <tr>
                                <td align="center">
                                    <asp:Label runat="server" ID="lblErrMsg" CssClass="error_msg"></asp:Label>
                                </td>
                            </tr>
                        </table>
                        </asp:Panel>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </td>
        </tr>
        <tr>
            <td height="20">
            </td>
        </tr>
    </table>
    <asp:Panel ID="pnlpopup" runat="server" Style="display: none" class="bor_table">
        <table border="1" class="bor_table" align="center" width="200">
            <tr>
                <td align="center" class="head">
                    <asp:Label ID="Lbl_Months" runat="server" Text="Select Month" TabIndex="14"></asp:Label>
                </td>
            </tr>
            <tr>
                <td>
                    <asp:PlaceHolder ID="ph_month" runat="server"></asp:PlaceHolder>
                </td>
            </tr>
            <tr>
                <td align="center">
                    <asp:Button ID="btn_close" runat="server" Text="Close" CssClass="btn" TabIndex="27" />
                </td>
            </tr>
            <tr>
                <td height="5">
                </td>
            </tr>
        </table>
    </asp:Panel>
</asp:Content>
