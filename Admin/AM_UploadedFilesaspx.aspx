<%@ Page Title="" Language="VB" MasterPageFile="~/General/MasterPage.master" AutoEventWireup="false" CodeFile="AM_UploadedFilesaspx.aspx.vb" Inherits="Admin_AM_UploadedFilesaspx" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <script lang="javascript" src="../js/ViewUnUploadedFiles.js?v=1.1" type="text/javascript"></script>

     <table border="0" cellpadding="0" cellspacing="0" width="720" align="center" class="bor_table">
      
           <asp:ScriptManager ID="ScriptManager1" EnablePartialRendering="true" runat="server">
            <Services>
             
            </Services>
            
        
        </asp:ScriptManager>

        
         <br />
          <script type="text/javascript">
              window.addEventListener("focus", function () {
                  location.reload();
              });
              </script>
        <tr>

            <td class="head">
              Bill Vouching
            </td>
        </tr>
        <tr>
            <td height="20">
                <asp:HiddenField ID="HidRights" runat="server" />
            </td>
        </tr>

         <tr>
                        <td align="center">
                            <asp:Label ID="lblerrmsg" runat="server" CssClass="error_msg"></asp:Label>
                        </td>
                    </tr>
                
                  <tr>
                        <td style="padding-left:50px">
                            <table>
                                <tr>
                                    <td >
                                        <asp:UpdatePanel ID="UpnlgrdMaster" runat="server" UpdateMode="Conditional">
                                            <ContentTemplate>
                                                <asp:Panel ID="PnlMaster" runat="server" Wrap="False" Width="550" HorizontalAlign="Center">
                                                    <dx:ASPxGridView ID="gv_ViewFiles" runat="server" KeyFieldName="FileID"
                                                        ClientInstanceName="gv_ViewFiles" AutoGenerateColumns="false"  OnCustomButtonCallback="gv_ViewFiles_CustomButtonCallback">
                                                         <SettingsDataSecurity AllowReadUnlistedFieldsFromClientApi="True"  />
                                                       <%--  <ClientSideEvents CustomButtonClick="onCustomButtonClick" />--%>
                                                        <ClientSideEvents EndCallback="OnEndCallback" />
                                                        <Settings ShowFooter="True" ShowFilterRow="false" ShowFilterBar="Visible" ShowFilterRowMenu="false"
                                                            ShowGroupPanel="false" ShowHeaderFilterButton="True" HorizontalScrollBarMode="Visible" />
                                                        <Columns>
                                                            <dx:GridViewDataColumn Caption="S.No" FieldName="Sno" VisibleIndex="1" Width="50px" Settings-AllowSort="False">
                                                                <Settings AllowSort="False" AllowAutoFilter="False" AllowGroup="False" AllowFilterBySearchPanel="False" ShowInFilterControl="False" AllowHeaderFilter="False" />
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <CellStyle HorizontalAlign="Center">
                                                                </CellStyle>
                                                            </dx:GridViewDataColumn>
                                                          <dx:GridViewDataColumn Caption="FileID" FieldName="FileID" Visible="false" Width="300px"
                                                                VisibleIndex="5">
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <CellStyle HorizontalAlign="Left">
                                                                </CellStyle>
                                                            </dx:GridViewDataColumn>
                                                            <dx:GridViewDataDateColumn Caption="Date" FieldName="Date" Width="100px" VisibleIndex="3" >
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <CellStyle HorizontalAlign="Center">
                                                                </CellStyle>
                                                                <Settings AllowAutoFilter="False" />
                                                                <PropertiesDateEdit DisplayFormatString="dd-MMM-yyyy" EditFormat="Date"  EditFormatString="dd-MMM-yyyy"></PropertiesDateEdit>
                                                            </dx:GridViewDataDateColumn>
                                                            <dx:GridViewDataColumn Caption="Executive" FieldName="ExeName" VisibleIndex="4"
                                                                Width="150px">
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <CellStyle HorizontalAlign="Left">
                                                                </CellStyle>
                                                            </dx:GridViewDataColumn>
                                                            <dx:GridViewDataColumn Caption="File Name" FieldName="FileName" Width="200px"
                                                                VisibleIndex="5">
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <CellStyle HorizontalAlign="Left">
                                                                </CellStyle>
                                                            </dx:GridViewDataColumn>
                                                             <dx:GridViewDataColumn  Visible="false" FieldName="FileContent" Width="200px"
                                                                VisibleIndex="5">
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <CellStyle HorizontalAlign="Left">
                                                                </CellStyle>
                                                            </dx:GridViewDataColumn>
                                                            <dx:GridViewCommandColumn Caption="Actions" VisibleIndex="24" Width="140px" ButtonRenderMode="Button" CellStyle-BorderBottom-BorderColor="#66ccff">
                                                                <CustomButtons>
                                                                    <dx:GridViewCommandColumnCustomButton 
                                                                        ID="btnView"  Styles-Style-HoverStyle-BackColor="#3399ff" 
                                                                        Text="<i class='bi bi-eye-fill'></i> View">
                                                                    </dx:GridViewCommandColumnCustomButton>
                                                                </CustomButtons>
                                                                  <CustomButtons>
                                                                    <dx:GridViewCommandColumnCustomButton 
                                                                        ID="btnRemove"  Styles-Style-HoverStyle-BackColor="#3399ff" 
                                                                        Text="<i class='bi bi-eye-fill'></i> Remove">
                                                                    </dx:GridViewCommandColumnCustomButton>
                                                                </CustomButtons>
                                                                <CellStyle HorizontalAlign="Left" />
                                                                 <HeaderStyle HorizontalAlign="Center" />
                                                            </dx:GridViewCommandColumn>
                                                            
                                                        </Columns>
                                                        <Settings ShowFooter="True" ShowFilterRow="True" ShowFilterBar="Visible" ShowFilterRowMenu="True"
                                                            ShowGroupPanel="false" ShowHeaderFilterButton="false" />
                                                        <SettingsBehavior ColumnResizeMode="Control" />
                                                        <Settings ShowHeaderFilterButton="true" />
                                                      
                                                        <SettingsPager AllButton-Visible="true" PrevPageButton-Visible="true" PageSize="10"
                                                            NextPageButton-Visible="true">
                                                        </SettingsPager>
                                                     
                                                        <Styles>
                                                            <Header Font-Bold="True" ForeColor="White" >
                                                            </Header>
                                                            <AlternatingRow BackColor="#B1D6FA">
                                                            </AlternatingRow>
                                                            <Cell Wrap="True">
                                                            </Cell>
                                                            <Footer BackColor="#3c7eae" ForeColor="White" Font-Bold="true" HorizontalAlign="Right">
                                                            </Footer>
                                                        </Styles>
                                                    </dx:ASPxGridView>
                                                </asp:Panel>
                                            </ContentTemplate>
                                        </asp:UpdatePanel>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
        <tr>
            <td height="20"></td>
            </tr>
         </table>

</asp:Content>

