<%@ Page Title="Dark Theme" Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false" CodeFile="GN_DarkTheme.aspx.vb" Inherits="General_GN_DarkTheme" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <br />
    <script language="javascript" src="../js/DarkTheme.js" type="text/javascript"></script>
    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanelSecond" runat="server" UpdateMode="Conditional" ChildrenAsTriggers="false">
       
        <ContentTemplate>
            <table class="bor_table" cellspacing="0" cellpadding="0" width="550" align="center" border="0">
                <tbody>
                     <asp:HiddenField ID="hidText" runat="server" />
                     <asp:HiddenField ID="hidListDark" runat="server" />
                    <tr>
                        <td class="head">Theme</td>
                    </tr>
                    <tr>
                        <td height="20"></td>
                    </tr>
                    <tr>
                        <td>
                            <table cellspacing="0" cellpadding="0" width="550" border="0">
                                <tbody>
                                    <tr>
                                       
                                        <td class="lbl" width="200">Mode</td>
                                        <td>
                                            <asp:DropDownList ID="cboDark" runat="server" CssClass="txtbox" TabIndex="2">
                                                <asp:ListItem Text="Day" Value ="1"></asp:ListItem>
                                                <asp:ListItem Text="Night" Value ="2"></asp:ListItem>
                                            </asp:DropDownList>
                                          
                                            <asp:Button ID="btnSubmit" Text="Set" Width="50" onclientclick="fnchange();" CssClass="btn" runat="server" TabIndex="3" />
                                        </td>

                                    </tr>
                                    <tr>
                                        <td colspan="4" height="5"></td>
                                    </tr>
                                    <tr>
                                        <td colspan="4" align="center">
                                            <asp:Label ID="lblErrorMsg" runat="server" CssClass="error_msg"></asp:Label></td>
                                    </tr>
                                    
                                </tbody>
                            </table>
                        </td>
                    </tr>
                </tbody>
            </table>
        </ContentTemplate>
    </asp:UpdatePanel>
    <br />
</asp:Content>

