<%@ Page Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false"
    CodeFile="ImageUploadManager.aspx.vb" Inherits="Masters_ImageUploadManager" Title="Image Manager" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
    <asp:HiddenField ID="hid_PImgchk" runat="server" />
    <asp:HiddenField ID="hid_PImgURL" runat="server" />
    <asp:HiddenField ID="Hid_RefID" runat="server" />
    <asp:HiddenField ID="hid_Imght" runat="server" />
    <asp:HiddenField ID="hid_ImgWidth" runat="server" />
    <asp:HiddenField ID="Hid_PDF" runat="server" />

    <script language="JavaScript" type="text/javascript">
         window.onload = function () {
        
         var ImgPv = document.getElementById("IdeatecMaster_ContentPlaceHolder1_ImgPv");
         var hid_Imght = document.getElementById("IdeatecMaster_ContentPlaceHolder1_hid_Imght");
         var hid_ImgWidth = document.getElementById("IdeatecMaster_ContentPlaceHolder1_hid_ImgWidth");
         if (ImgPv!=null){
            if (ImgPv.href !=""){
                hid_Imght.value = ImgPv.height;
                hid_ImgWidth.value = ImgPv.width;
            }
         }
    }
    </script>

    <script language="JavaScript" type="text/javascript">
    //window.onunload = refreshParent;
    //function refreshParent() {
    //    window.opener.fnImageAssign();
        //}
        window.addEventListener("beforeunload", function () {
            if (window.opener && !window.opener.closed) {
                window.opener.fnImageAssign();
            }
        });
    function ConfirmationBox(ImgName)
    {
        
         var result = confirm('Are you sure you want to delete '+ImgName+' Details' );
     if (result)
      {
     return true;
      }
   else
    {
    return false;
   }
    }
    function Confirmationfalse()
    {
       }
 
    </script>

    <table class="bor_table" cellspacing="0" cellpadding="0" width="900" align="center"
        border="0">
        <tbody>
            <br />
            <tr>
                <td class="head">
                    Image Upload Manager</td>
            </tr>
            <tr>
                <td>
                   <%-- <asp:UpdatePanel runat="server" ID="upnlimg" UpdateMode="Conditional" ChildrenAsTriggers="false">
                        <ContentTemplate>--%>

                      
                    <table style="width: 864px; height: 200px">
                        <tr>
                            <td>
                                <table>
                                    <tr>
                                        <td style="width: 650px">
                                            <asp:Label ID="LblTransName" runat="server" Font-Bold="True"></asp:Label>
                                        </td>
                                        <td style="width: 250px; text-align : right">
                                            <asp:Label ID="LblCapTransRef" runat="server" Font-Bold="True"></asp:Label>
                                        </td>
                                        <td style="width: 550px; text-align : left">
                                            <asp:Label ID="LblTransRef" runat="server" Font-Bold="False"></asp:Label>
                                        </td>
                                        <td style="width: 350px;  text-align : right">
                                            <asp:Label ID="LblCapTransDescp" runat="server" Font-Bold="True"></asp:Label>
                                        </td>
                                        <td style="width: 700px; text-align : left" >
                                            <asp:Label ID="LblTransDescp" runat="server" Font-Bold="False"></asp:Label>
                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                        <tr>
                            <td align="center">
                                <table>
                                    <tr>
                                        <td align="center">
                                        
                                            <asp:FileUpload ID="FileUpl" runat="server" />
                                        </td>
                                        <td>
                                            <asp:LinkButton ID="LkbtnUpload" runat="server" Class="btn" Font-Underline="False">UpLoad</asp:LinkButton>&nbsp;
                                            </td>
                                            
                                    </tr>
                                     <tr>
                                        <td align="center">
                                           <asp:Label ID="lblMessage" runat="server" style="color:Red;"  CssClass="lbl" ></asp:Label>
                                            </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                        <tr>
                            <td align="center">
                                <div>
                                    <asp:Image ID="ImgPv" runat="server"  />
                                    <br />
                                    <asp:Label ID="LblImgName" runat="server" Visible="True"></asp:Label>
                                </div>
                                <div>
                                    <asp:LinkButton ID="LkBtnPrimary" Visible="false" runat="server"></asp:LinkButton>
                                </div>
                            </td>
                        </tr>
                          <tr>
                                    <td align="center">
                                        <br />
                                        <asp:Panel ID="pnldetails" runat="server">
                                        PDFs:
                                        <asp:GridView ID="gvDetails" runat="server" AutoGenerateColumns="false" DataKeyNames="ImgID" Font-Size="Smaller" ShowHeaderWhenEmpty="true"   
                                        ShowHeader="true" AllowSorting="True" Width="350px" onrowdatabound="gvrecords_RowDataBound"   >
                                        <RowStyle CssClass="grd_content"></RowStyle>
                                        <HeaderStyle CssClass="grd_head"></HeaderStyle>
                                        <AlternatingRowStyle CssClass="grd_altcolrs"></AlternatingRowStyle>
                                        <Columns>
                                        <asp:BoundField DataField="ImgName" HeaderText="File"  FooterStyle-CssClass="active" />
                                                   <asp:TemplateField HeaderText="View">
                                        <ItemTemplate>
                                         <asp:LinkButton ID="lnkView" runat="server" Text="View"  OnClick="lnkView_Click" CommandArgument='<%# Eval("ImgID").Tostring + "," + Eval("ImgName").Tostring%>'
                                         ></asp:LinkButton>
                                        </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Download">
                                        <ItemTemplate>
                                         <asp:LinkButton ID="lnkDownload" runat="server" Text="Download" OnClick="lnkDownload_Click" CommandArgument='<%# Eval("ImgID").Tostring + "," + Eval("ImgName").Tostring%>'
                                         ></asp:LinkButton>
                                        </ItemTemplate>
                                        </asp:TemplateField>

                                       
                                        <asp:TemplateField HeaderText="Primary"  >  
                                        <ItemTemplate>  
                                        <asp:CheckBox ID="ChkPrimary" Checked='<%# EVAL("PrimaryImg") %>'  runat="server" AutoPostBack="true" OnCheckedChanged="CheckPrimaryPDF_CheckedChanged" />  
                                        </ItemTemplate> 
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Delete"  >  
                                        <ItemTemplate>  
                                        <asp:LinkButton ID="lnkdelete" runat="server" OnClick="lnkdelete_Click" CommandArgument='<%# Eval("ImgID").Tostring + "," + Eval("ImgName").Tostring%>'>Delete</asp:LinkButton>
                                        </ItemTemplate> 
                                        </asp:TemplateField>
                                         </Columns>
                                     </asp:GridView>
                                            </asp:Panel>
                                    </td>
                                 </tr>

                          <tr>
                                    <td align="center">
                                        <br />
                                         <asp:Panel ID="pnlxls" runat="server">
                                        Xls:
                                        <asp:GridView ID="gvXls" runat="server" AutoGenerateColumns="false" DataKeyNames="ImgID" Font-Size="Smaller" ShowHeaderWhenEmpty="true"   
                                        ShowHeader="true" AllowSorting="True" Width="350px" onrowdatabound="gvXls_RowDataBound"  >
                                        <RowStyle CssClass="grd_content"></RowStyle>
                                        <HeaderStyle CssClass="grd_head"></HeaderStyle>
                                        <AlternatingRowStyle CssClass="grd_altcolrs"></AlternatingRowStyle>
                                        <Columns>
                                        <asp:BoundField DataField="ImgName" HeaderText="File"  FooterStyle-CssClass="active" />
                                             <asp:TemplateField HeaderText="View">
                                        <ItemTemplate>
                                         <asp:LinkButton ID="lnkxlsView" runat="server" Text="View" OnClick="lnkxlsView_Click" CommandArgument='<%# Eval("ImgID").Tostring + "," + Eval("ImgName").Tostring%>'
                                         ></asp:LinkButton>
                                        </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Download">
                                        <ItemTemplate>
                                         <asp:LinkButton ID="lnkDownload" runat="server" Text="Download" OnClick="XlslnkDownload_Click" CommandArgument='<%# Eval("ImgID").Tostring + "," + Eval("ImgName").Tostring%>'
                                         ></asp:LinkButton>
                                        </ItemTemplate>
                                        </asp:TemplateField>
                                         
                                        <asp:TemplateField HeaderText="Primary"  >  
                                        <ItemTemplate>  
                                        <asp:CheckBox ID="ChkPrimaryXls" Checked='<%# EVAL("PrimaryImg") %>'  runat="server" AutoPostBack="true" OnCheckedChanged="CheckPrimaryXls_CheckedChanged" />  
                                        </ItemTemplate> 
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Delete"  >  
                                        <ItemTemplate>  
                                        <asp:LinkButton ID="lnkdeletexls" runat="server" OnClick="lnkdeletexls_Click" CommandArgument='<%# Eval("ImgID").Tostring + "," + Eval("ImgName").Tostring%>'>Delete</asp:LinkButton>
                                        </ItemTemplate> 
                                        </asp:TemplateField>
                                         </Columns>
                                     </asp:GridView>
                                             </asp:Panel>
                                    </td>
                                 </tr>

                          <tr>
                                    <td align="center">
                                        <br />
                                           <asp:Panel ID="pnlwords" runat="server">
                                        Word:
                                        <asp:GridView ID="gvWords" runat="server" AutoGenerateColumns="false" DataKeyNames="ImgID" Font-Size="Smaller" ShowHeaderWhenEmpty="true"   
                                        ShowHeader="true" AllowSorting="True" Width="350px" onrowdatabound="gvdocs_RowDataBound"   >
                                        <RowStyle CssClass="grd_content"></RowStyle>
                                        <HeaderStyle CssClass="grd_head"></HeaderStyle>
                                        <AlternatingRowStyle CssClass="grd_altcolrs"></AlternatingRowStyle>
                                        <Columns>
                                        <asp:BoundField DataField="ImgName" HeaderText="File"  FooterStyle-CssClass="active" />
                                              <asp:TemplateField HeaderText="View">
                                        <ItemTemplate>
                                         <asp:LinkButton ID="lnkDocView" runat="server" Text="View" OnClick="lnkDocView_Click" CommandArgument='<%# Eval("ImgID").Tostring + "," + Eval("ImgName").Tostring%>'
                                         ></asp:LinkButton>
                                        </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Doenload">
                                        <ItemTemplate>
                                         <asp:LinkButton ID="lnkDownload" runat="server" Text="Download" OnClick="WordlnkDownload_Click" CommandArgument='<%# Eval("ImgID").Tostring + "," + Eval("ImgName").Tostring%>'
                                         ></asp:LinkButton>
                                        </ItemTemplate>
                                        </asp:TemplateField>
                                               
                                        <asp:TemplateField HeaderText="Primary"  >  
                                        <ItemTemplate>  
                                        <asp:CheckBox ID="ChkPrimarydocs" Checked='<%# EVAL("PrimaryImg") %>'  runat="server" AutoPostBack="true" OnCheckedChanged="CheckPrimarydocs_CheckedChanged" />  
                                        </ItemTemplate> 
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Delete"  >  
                                        <ItemTemplate>  
                                        <asp:LinkButton ID="lnkdeletedocs" runat="server" OnClick="lnkdeletedocs_Click" CommandArgument='<%# Eval("ImgID").Tostring + "," + Eval("ImgName").Tostring%>'>Delete</asp:LinkButton>
                                        </ItemTemplate> 
                                        </asp:TemplateField>
                                         </Columns>
                                     </asp:GridView>
                                               </asp:Panel>
                                    </td>
                                 </tr>


                       <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                            <ContentTemplate>
                                <tr>
                                    <td align="center">
                                        <br />
                                          <asp:Panel ID="pnlimage" runat="server">
                                              Images:
                                        <asp:DataList ID="DTLImageList" runat="server" Width="88px">
                                            <ItemTemplate>
                                                <asp:ImageButton ID="DTLImgBtn" runat="server" ToolTip='<%# EVAL("OrgImgName", "{0}") %>'
                                                    ImageUrl='<%# Bind("Name", "~/ProjectImages/Thumb_Image/{0}") %>' CommandArgument='<%# Eval("Sno") %>'
                                                    OnClick="DTLImgBtn_Click" TabIndex="0" /><br />
                                                <asp:CheckBox ID="ChkBoxImg" runat="server" TabIndex="1" Checked='<%# EVAL("PrimaryImg") %>'  OnCheckedChanged="CheckPrimaryImg_CheckedChanged" AutoPostBack="true" />
                                                <asp:Label ID="DLLblSno" runat="server" Text='<%# Eval("Sno") %>' Visible="false"></asp:Label>
                                                <asp:Label ID="DLLblID" runat="server" Text='<%# Eval("ImgID") %>' Visible="false"></asp:Label>
                                                <asp:Label ID="DLLblDisp" runat="server" Visible="True"></asp:Label>
                                                <asp:Label ID="DLLbl" runat="server" Text='<%# Eval("PrimaryImg") %>' Visible="false"></asp:Label>
                                            </ItemTemplate>
                                            <ItemStyle BorderColor="DarkGray" BorderStyle="Ridge" />
                                        </asp:DataList>
                                              </asp:Panel>
                                         
                                    </td>
                                </tr>
                                <tr>
                                    <td align="center">
                                        <asp:Label ID="LblMsg" runat="server"  style="color:Red;" ></asp:Label><br />
                                    </td>
                                </tr>
                           </ContentTemplate>
                        </asp:UpdatePanel>
                        <tr>
                            <td align="center" style="width: 507px">
                                <asp:Label ID="Lblerr" runat="server"></asp:Label><br />
                            </td>
                        </tr>
                    </table>
                          <%--    </ContentTemplate>
                    </asp:UpdatePanel>--%>
                </td>
            </tr>
            <tr>
                <td align="center">
                    <asp:Button ID="BtnSave" runat="server" Text="Save" class="btn" />
                    &nbsp;
                    <asp:Button ID="BtnDelete" runat="server" Text="ImgDelete" class="btn" />
                </td>
                <td>
                </td>
            </tr>
            <tr>
                <td style="height: 10px">
                </td>
            </tr>
        </tbody>
    </table>
</asp:Content>
