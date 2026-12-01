<%@ Page Language="VB" MasterPageFile="~/General/MasterPage.master" AutoEventWireup="false"
    CodeFile="VasoolSettings.aspx.vb" Inherits="Admin_VasoolSettings" Title="Untitled Page" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <script type="text/javascript">
//        function fnResultyes() 
//        {
//       
//            var confirm_value = document.getElementById("IdeatecMaster_ContentPlaceHolder1_Hid_Confirm");
//           confirm_value.value="1";
//           
//             
//        }
//            function fnResultNo() 
//        {
//         
//            var confirm_value = document.getElementById("IdeatecMaster_ContentPlaceHolder1_Hid_Confirm");
//           confirm_value.value="0";
//          
//        }
         function fnResult() 
         {
       
          var hidFlag = document.getElementById("IdeatecMaster_ContentPlaceHolder1_hidFlag");
         if  ($get("IdeatecMaster_ContentPlaceHolder1_DSC_FileUpload").value.length > 0 && ( hidFlag.value=="1"))
         {
            var confirm_value = document.getElementById("IdeatecMaster_ContentPlaceHolder1_Hid_Confirm");
            if(confirm('Are you sure you want to Upload File?') == true)
           {
             confirm_value.value="1";
             document.getElementById('<%=btn_save.ClientID%>').click();
           }
           else
           {
            confirm_value.value="0";
            document.getElementById('<%=btn_save.ClientID%>').click();
            }
         }
         }
        
    </script>
<%--<style type="text/css" >
.dxwgvFocusedRow {
            background: transparent none;
            color: black;
        }
        .dxwgvCommandColumn a {
            color: #1b3f91 !important;
        }
        .modalBackground {
            z-index: 6000 !important;
            top: 0px;
            left: 0px;
            background-color: #000;
            filter: alpha(opacity=60);
            -moz-opacity: 0.6;
          opacity: 0.6;
 
}
 
.modalPopup
{
      background-color:#ffffdd;
      border-width:3px;
      border-style:solid;
      border-color:Gray;
      padding:5px;
      width: 300px;
      height:300px;
}
</style>--%>
    <br />
    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
     <asp:HiddenField ID="hidFlag" runat="server" />
    <asp:HiddenField ID="Hid_Confirm" runat="server" />
    <table cellpadding="0" cellspacing="0" class="bor_table" width="450" align="center">
        <tr>
            <td class="head" colspan="3" align="center">
                Vasool Settings
            </td>
        </tr>
        <tr>
            <td colspan="3">
                &nbsp;
            </td>
        </tr>
        <tr>
            <td class="lbl">
                <asp:Label ID="lbl_dscupload" runat="server" Text="DSC File Upload" Width="100"></asp:Label>
            </td>
            <td width="5px">
                &nbsp;
            </td>
            <td>
                <asp:FileUpload ID="DSC_FileUpload" runat="server" Width="250" />
            </td>
        </tr>
        <tr>
            <td colspan="3">
                &nbsp;
            </td>
        </tr>
        <tr>
            <td class="lbl">
                <asp:Label ID="lbl_viewCert" runat="server" Text="Certificate" Width="100"></asp:Label>
            </td>
            <td width="5px">
                &nbsp;
            </td>
            <td>
                <asp:LinkButton ID="lnk_ViewCert" runat="server" Width="250" />
            </td>
        </tr>
        <tr>
            <td colspan="3">
                &nbsp;
            </td>
        </tr>
        <tr>
            <td colspan="3" align="center">
                <div style="width: 380px;" class="bor_table">
                    <div class="grd_head" style="width: 380px;">
                       Ledger Statement Generation Settings</div>
                    <table align="center" width="300">
                        <tr>
                            <td>
                                &nbsp;
                            </td>
                        </tr>
                        <tr>
                            <td class="lbl_chk" style="padding-left: 50px;">
                                <asp:CheckBox ID="chk_narration" runat="server" Text="Show Narration" />
                            </td>
                        </tr>
                        <tr>
                            <td class="lbl_chk" style="padding-left: 50px;">
                                <asp:CheckBox ID="chk_DetBreakup" runat="server" Text="Show as per details breakup" />
                            </td>
                        </tr>
                        <tr>
                            <td height="5px">
                                &nbsp;
                            </td>
                        </tr>
                    </table>
                </div>
            </td>
        </tr>
        <tr>
            <td colspan="3">
                &nbsp;
            </td>
        </tr>
        <tr>
            <td colspan="3" align="center">
                <table align="center">
                    <tr>
                        <td>
                            <asp:Button ID="btn_Save" runat="server" Text="Save" CssClass="btn"  OnClientClick="fnResult()"  UseSubmitBehavior= "false" CausesValidation="false"    />
                        </td>
                        <td>
                            <asp:Button ID="btn_reset" runat="server" Text="Clear" CssClass="btn" />
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td colspan="3">
                &nbsp;
            </td>
        </tr>
        <tr>
            <td colspan="3" align="center">
                <asp:Label ID="lbl_errmsg" runat="server" ForeColor="Red" CssClass="lbl" Font-Bold="true" ></asp:Label>
            </td>
        </tr>
        <tr>
            <td colspan="3">
                &nbsp;
            </td>
        </tr>
    </table>
    <br />
<%--    <ajaxToolkit:ModalPopupExtender TargetControlID="btnshow" ID="mpe" BehaviorID= "mpe"
        runat="server"   BackgroundCssClass="modalBackground"
        PopupControlID="pnlpopup" CancelControlID="btn_No">
    </ajaxToolkit:ModalPopupExtender>
    <asp:Button ID="btnshow" runat="server"  Style="display: none" />
    <asp:Panel ID="pnlpopup" runat="server" Style="display: none" class="bor_table">
        <table   align="center" width="400" height="100" cellpadding="0" cellspacing="0">
            <tr>
                <td align="center" class="head">
                    <asp:Label ID="Lbl_Confirmatiom" runat="server" Text="Confirmation" ></asp:Label>
                </td>
            </tr>
            <tr>
                <td align="center">
                    <asp:Label ID="lnk_ask" runat="server" CssClass="lbl"  Text="Are You sure to upload New Certificate?"></asp:Label>
                </td>
            </tr>
            <tr>
                <td  align="center">
                    <table align="center">
                        <tr>
                            <td>
                                <asp:Button ID="btn_Yes" runat="server" Width="60"  Text="Yes" TabIndex="15" CssClass="btn" OnClientClick="fnResultyes();" />
                            </td><td>
                            <asp:Button ID="btn_No" runat="server"  Width="60" Text="No" TabIndex="15" CssClass="btn" OnClientClick="fnResultNo();"/>
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
        </table>
    </asp:Panel>--%>
</asp:Content>
