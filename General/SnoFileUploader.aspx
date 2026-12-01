<%@ Page Language="VB" AutoEventWireup="false" CodeFile="SnoFileUploader.aspx.vb"    Inherits="General_SnoFileUploader"  %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">


    <link rel="stylesheet" href="../css/stylz.css" />
    <link rel="stylesheet" href="../css/stylz_rept.css" />
<html xmlns="http://www.w3.org/1999/xhtml">
<script type="text/javascript" language="javascript" >
function CloseMe()
    {             
        window.close();
        return true;
    }
</script>
<head runat="server">
    <title>Untitled Page</title>
    <base target="_self" />
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <%--Shajudheen--%>
            <asp:Panel ID="pnlFileLoad" runat="server">
                <table class="bor_table" cellspacing="0" cellpadding="0" width="245" border="0">
                    <tbody>
                        <tr>
                            <td class="head">
                                File SNo UpLoad</td>
                        </tr>
                        <tr>
                            <td height="20">
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:FileUpload ID="FileSNoUpload" runat="server"></asp:FileUpload>
                            </td>
                        </tr>
                        <tr>
                            <td height="15">
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <%--<asp:UpdatePanel ID="UpdPnlBtn" runat="server" UpdateMode="conditional">
                                    <ContentTemplate>--%>
                                        <table cellspacing="0" cellpadding="0" width="85" align="center" border="0">
                                            <tbody>
                                                <tr>
                                                    <td>
                                                        <asp:Button ID="btnUpload" runat="server" align="right" Width="45" CssClass="btn" Text="Upload"></asp:Button>
                                                    </td>
                                                    <td>
                                                        <asp:Button ID="btnClose" runat="server" align="right" Width="45" CssClass="btn" Text="Close" OnClientClick="return CloseMe();"></asp:Button>
                                                    </td>
                                                </tr>
                                            </tbody>
                                        </table>
                                   <%-- </ContentTemplate>
                                    <Triggers>
                                        <asp:PostBackTrigger ControlID="btnUpload" />
                                    </Triggers>
                                </asp:UpdatePanel>--%>
                            </td>
                        </tr>
                        <tr>
                            <td align="center">
                                <asp:Label ID="lblFileErrMsg" class="error_msg" runat="server"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td height="10">
                            </td>
                        </tr>
                    </tbody>
                </table>
            </asp:Panel>
            <%--Shajudheen--%>
        </div>
    </form>
</body>
</html>
