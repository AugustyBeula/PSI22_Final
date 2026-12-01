<%@ Page Title="" Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false" CodeFile="A_DuplicationCheck.aspx.vb" Inherits="Admin_A_DuplicationCheck" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <script>
        function RequestHandlerload() {

        }
        function fnGeneral() {

        }


        function fnclearlbl() {
            
            var lblmsg = document.getElementById("IdeatecTransaction_ContentPlaceHolder1_LblMessage")
            lblmsg.innerHTML = "";
        }
    </script>
    <script>
        function clearFile() {
            document.getElementById("<%= FileUpload1.ClientID %>").value = "";
        }
</script>


    <br />

    <table border="0" cellpadding="0" cellspacing="0" width="500" align="center" class="bor_table">
        <tr>
            <td class="head">Bill Upload
            </td>
        </tr>
        <tr>
            <td height="20">
                  <asp:HiddenField id="HidRights" runat="server" />
            </td>
        </tr>
        <tr>
            <td>
                <table border="0" cellpadding="0" cellspacing="0" width="800" align="center">
                    <tr>
                        <td style="padding-left: 50px">
                            <asp:Label ID="lblName" Text="Choose Form" runat="server"></asp:Label>
                            <asp:DropDownList ID="DdlFormList" CssClass="txtbox" TabIndex="1" runat="server" onchange="fnclearlbl();">
                                <%--[RP_00172_S_FormName_PdfUpload],Table -UploadedFiles,[tmImageProcessedManager]--%>
                                <asp:ListItem Text="Voucher" Value="150"></asp:ListItem>
                            </asp:DropDownList>
                        </td>
                        <td>
                            <asp:Label ID="lblBranch" Text="Branch" runat="server"></asp:Label>
                            <asp:DropDownList ID="cboBranch" runat="server" CssClass="txtbox" onchange="fnclearlbl();" TabIndex="2" Width="272"></asp:DropDownList>
                        </td>
                    </tr>
                    <tr>
                        <td height="20"></td>
                    </tr>
                    <tr>
                        <td style="padding-left: 120px">
                            <asp:FileUpload ID="FileUpload1" TabIndex="3" runat="server"  AllowMultiple="true"  onchange="fnclearlbl();"/>
                        </td>
                        <td>
                            <asp:Button ID="BtnUpload" runat="server" CssClass="btn" TabIndex="4" Text="Upload File" />
                            <asp:Button ID="btnreset" runat="server" CssClass="btn" TabIndex="4" Text="Reset" />
                        </td>
                        <td>
                           
                        </td>
                    </tr>
                    <tr>
                        <td height="20"></td>
                    </tr>
                    <tr>
                        <td colspan="4" align="center">
                            <asp:Label ID="LblMessage" runat="server" ForeColor="Red"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="4" align="center" style="padding-top: 10px">
                            <asp:Label ID="LblPendingNote" runat="server" ForeColor="#b35c00" Visible="false"
                                Text="These file(s) look like bills already uploaded. View the uploaded file, then click Upload if it is a different bill or Cancel to skip it."></asp:Label>
                            <asp:Repeater ID="RptPending" runat="server">
                                <HeaderTemplate>
                                    <table border="0" cellpadding="4" cellspacing="0" width="100%">
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <tr>
                                        <td align="left" style="color: #b35c00; border-top: 1px solid #ccc">
                                            <%# Eval("Message") %>
                                        </td>
                                        <td align="right" style="border-top: 1px solid #ccc; white-space: nowrap">
                                            <asp:HyperLink ID="LnkViewFile" runat="server" Text="View uploaded file" Target="_blank"
                                                NavigateUrl='<%# "A_DuplicationCheck.aspx?ViewFileID=" & Eval("MatchFileID") %>'
                                                Visible='<%# CInt(Eval("MatchFileID")) > 0 %>'></asp:HyperLink>
                                            <asp:Button ID="BtnUploadOne" runat="server" CssClass="btn" Text="Upload" CommandName="Upload" CommandArgument='<%# Eval("PendingKey") %>' />
                                            <asp:Button ID="BtnDiscardOne" runat="server" CssClass="btn" Text="Cancel" CommandName="Discard" CommandArgument='<%# Eval("PendingKey") %>' />
                                        </td>
                                    </tr>
                                </ItemTemplate>
                                <FooterTemplate>
                                    </table>
                                </FooterTemplate>
                            </asp:Repeater>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="4" align="center" style="padding-top: 10px">
                            <asp:Button ID="BtnUploadAnyway" runat="server" CssClass="btn" Text="Upload all" Visible="false" />
                            <asp:Button ID="BtnDiscard" runat="server" CssClass="btn" Text="Cancel all" Visible="false" />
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

