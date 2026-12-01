<%@ Page Language="VB" AutoEventWireup="false" Inherits="Search_TestSearch, Search2005_deploy" %>

<%@ Register TagPrefix="usrctrl" TagName="Header" Src="~/Usr_Ctrl/SearchHeader2005.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="Footer" Src="~/Usr_Ctrl/footer.ascx" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head>
    <title><%=Session("companynm")%></title>
    <meta content="Microsoft Visual Studio .NET 7.1" name="GENERATOR" />
    <meta content="Visual Basic .NET 7.1" name="CODE_LANGUAGE" />
    <meta content="JavaScript" name="vs_defaultClientScript" />
    <meta content="http://schemas.microsoft.com/intellisense/ie5" name="vs_targetSchema" />
    <link title="win2k-cold-1" media="all" href="../css/stylz.css" type="text/css" rel="stylesheet" />
    <link href="../css/SearchStyle.css" rel="stylesheet" type="text/css" />
    <link href="../css/GridStyle.css" rel="stylesheet" type="text/css" />
    <script language="javascript" src="../js/ideavalidation.js"></script>
    <script language="JavaScript" src="../js/calendar1.js"></script>

</head>
<body oncontextmenu="return false;">
    <form id="Form1" method="post" runat="server">
        <asp:ScriptManager ID="ScriptManager1" EnablePartialRendering="true" runat="server">
            <Services>
                <asp:ServiceReference Path="~/webservice/ExecutiveService.asmx" />
            </Services>
        </asp:ScriptManager>
        <table border="0" cellpadding="0" cellspacing="0" width="100%">
            <tr>
                <td>
                    <usrctrl:Header ID="usrctrlHeader" runat="server"></usrctrl:Header>
                </td>
            </tr>
            <tr>
                <td height="20"></td>
            </tr>
            <tr>
                <td>
                    <table border="0" cellpadding="0" cellspacing="0" width="85%" bgcolor="#ebf3fb" class="bor_table" align="center">
                        <tr>
                            <td class="head" bgcolor="#3c7eae">
                                <asp:Label ID="lblhead" CssClass="lbl_fnts" runat="server" Width="244px"></asp:Label></td>
                        </tr>
                        <tr valign="top">
                            <td>
                                <asp:Label ID="lblerrmsg" runat="server"></asp:Label><br>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:UpdatePanel ID="UpdatePanel2" UpdateMode="conditional" runat="server" ChildrenAsTriggers="true">
                                    <ContentTemplate>
                                        <table id="Table1" cellspacing="0" cellpadding="0" width="100%" border="0">

                                            <tr>
                                                <td style="width: 94px; height: 22px"></td>
                                                <td style="width: 152px; height: 22px"></td>
                                                <td style="width: 229px; height: 22px"></td>
                                                <td style="width: 327px; height: 22px"></td>
                                                <td style="width: 80px; height: 22px"></td>
                                                <td style="width: 163px; height: 22px"></td>
                                            </tr>
                                            <tr>
                                                <td class="contentbold" align="right" style="width: 94px; height: 5px">Total&nbsp;</td>
                                                <td style="width: 152px; height: 5px" class="contentbold">
                                                    <asp:Label ID="rclbl" runat="server" Font-Bold="True" EnableViewState="true" CssClass="txtback"
                                                        Font-Underline="True"></asp:Label><span class="txtback">&nbsp;Records</span></td>
                                                <td class="contentbold" align="right" style="width: 229px; height: 5px">
                                                    <asp:LinkButton ID="FirstLink" OnClick="ChangePage" runat="server" Text="« First"></asp:LinkButton>
                                                    <asp:LinkButton ID="PreviousLink" OnClick="ChangePage" runat="server" Text="« Previous"></asp:LinkButton>
                                                    Page&nbsp;</td>
                                                <td style="width: 327px; height: 5px" class="contentbold">
                                                    <asp:DropDownList ID="JumpPage" CssClass="inputxt_trn" runat="server" OnSelectedIndexChanged="ChangePage" AutoPostBack="true" Width="50"></asp:DropDownList>/
									<asp:Label ID="PgClbl" runat="server" Font-Bold="True" EnableViewState="true"></asp:Label>
                                                    <asp:LinkButton ID="NextLink" OnClick="ChangePage" runat="server" Text="Next »"></asp:LinkButton>
                                                    <asp:LinkButton ID="LastLink" OnClick="ChangePage" runat="server" Text="Last »"></asp:LinkButton></td>
                                                <td class="contentbold" align="right" style="width: 80px; height: 5px">Per Page&nbsp;</td>
                                                <td style="width: 163px; height: 5px" class="contentbold">
                                                    <asp:DropDownList ID="SelectPageSize" CssClass="inputxt_trn" runat="server" OnSelectedIndexChanged="SetChangeFlag" Width="55">
                                                        <asp:ListItem Text="10" Value="10" />
                                                        <asp:ListItem Text="25" Value="25" />
                                                        <asp:ListItem Text="50" Value="50" />
                                                        <asp:ListItem Text="75" Value="75" />
                                                        <asp:ListItem Text="100" Value="100" />
                                                        <asp:ListItem Text="250" Value="250" />
                                                        <asp:ListItem Text="500" Value="500" />
                                                    </asp:DropDownList>Records</td>
                                            </tr>
                                            <tr>
                                                <td class="contentbold" style="width: 94px; height: 6px" align="right"></td>
                                                <td style="width: 152px; height: 6px"></td>
                                                <td class="contentbold" style="width: 229px; height: 6px" align="right"></td>
                                                <td class="contentbold" style="width: 327px; height: 6px"></td>
                                                <td class="contentbold" style="width: 80px; height: 6px" valign="middle" align="left">&nbsp;
                                                </td>
                                                <td class="contentbold" style="width: 163px; height: 6px" valign="middle">&nbsp;&nbsp;&nbsp;
                                                </td>
                                            </tr>
                                            <tr>

                                                <td class="contentbold" align="center" colspan="6">Sort By: 
									&nbsp;
									<asp:DropDownList ID="SortBy" runat="server" CssClass="inputxt_trn" OnSelectedIndexChanged="SetChangeFlag">
                                        <asp:ListItem Text="Accessories Name" Value="AccessoriesNm" />
                                    </asp:DropDownList>
                                                    <asp:DropDownList ID="SortDir" runat="server" CssClass="inputxt_trn" OnSelectedIndexChanged="SetChangeFlag">
                                                        <asp:ListItem Text="ASC" Value="ASC" />
                                                        <asp:ListItem Text="DESC" Value="DESC" />
                                                    </asp:DropDownList>
                                                    <asp:Button ID="UpdateDisplayButton" CssClass="btn" OnClick="ChangePage" runat="server" Width="112px" Text="Update Display"
                                                        BorderWidth="1px"></asp:Button></td>
                                            </tr>
                                            <tr>
                                                <td height="15"></td>
                                            </tr>

                                        </table>

                                    </ContentTemplate>
                                    <Triggers>
                                        <asp:AsyncPostBackTrigger ControlID="Button1" EventName="Click" />
                                        <asp:AsyncPostBackTrigger ControlID="btnClear" EventName="Click" />
                                        <asp:AsyncPostBackTrigger ControlID="UpdateDisplayButton" EventName="Click" />
                                        <asp:AsyncPostBackTrigger ControlID="NextLink" EventName="Click" />
                                        <asp:AsyncPostBackTrigger ControlID="LastLink" EventName="Click" />
                                        <asp:AsyncPostBackTrigger ControlID="FirstLink" EventName="Click" />
                                        <asp:AsyncPostBackTrigger ControlID="PreviousLink" EventName="Click" />



                                    </Triggers>
                                </asp:UpdatePanel>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <table border="0" cellpadding="0" cellspacing="0" width="100%" align="center">
                                    <tr>
                                        <td align="center" colspan="3">
                                            <p align="center">
                                                &nbsp;<asp:Button ID="Button1" CssClass="btn" runat="server" BorderWidth="1px" Text="Search"></asp:Button>&nbsp;<asp:Button ID="btnClear" CssClass="btn" runat="server" BorderWidth="1px" Text="Clear" CausesValidation="False"></asp:Button>&nbsp;<asp:Button ID="btnBack" CssClass="btn" runat="server" BorderWidth="1px" Text="Back" CausesValidation="False"></asp:Button>
                                            </p>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td height="15"></td>
                                    </tr>
                                    <tr>
                                        <td align="center">
                                            <asp:UpdatePanel ID="UpdatePanel3" UpdateMode="conditional" runat="server" ChildrenAsTriggers="true">
                                                <ContentTemplate>
                                                    <asp:PlaceHolder ID="PlaceHolder1" runat="server"></asp:PlaceHolder>

                                                </ContentTemplate>
                                                <Triggers>
                                                    <asp:AsyncPostBackTrigger ControlID="Button1" EventName="Click" />
                                                    <asp:AsyncPostBackTrigger ControlID="btnClear" EventName="Click" />
                                                    <asp:AsyncPostBackTrigger ControlID="UpdateDisplayButton" EventName="Click" />
                                                    <asp:AsyncPostBackTrigger ControlID="NextLink" EventName="Click" />
                                                    <asp:AsyncPostBackTrigger ControlID="LastLink" EventName="Click" />
                                                    <asp:AsyncPostBackTrigger ControlID="FirstLink" EventName="Click" />
                                                    <asp:AsyncPostBackTrigger ControlID="PreviousLink" EventName="Click" />
                                                </Triggers>
                                            </asp:UpdatePanel>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td height="15"></td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <asp:UpdatePanel ID="UpdatePanel1" UpdateMode="conditional" runat="server" ChildrenAsTriggers="true">
                                                <ContentTemplate>
                                                    <table width="100%">
                                                        <tr>
                                                            <td align="center" width="90%" colspan="6">

                                                                <asp:DataGrid CssClass="grd_bgclr" ID="DbGrid" runat="server" Width="90%" AutoGenerateColumns="false" ItemDataBound="DbGrid_ItemCreated">
                                                                    <HeaderStyle CssClass="grd_head" />
                                                                    <ItemStyle CssClass="grd_altcolrs" />
                                                                    <AlternatingItemStyle CssClass="grd_content" />
                                                                    <FooterStyle CssClass="grd_head" />

                                                                </asp:DataGrid>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td align="center" colspan="3">
                                                                <asp:TextBox ID="TextBox1" runat="server" Visible="False" Width="182px"></asp:TextBox><br>
                                                                <asp:Label ID="lblFullQuery" runat="server" Width="600px"></asp:Label>
                                                                <asp:Label ID="lblKeyQuery" runat="server" Width="600px"></asp:Label></td>
                                                        </tr>

                                                    </table>
                                                    <asp:TextBox ID="backurl" runat="server" Visible="false"></asp:TextBox>
                                                </ContentTemplate>
                                                <Triggers>
                                                    <asp:AsyncPostBackTrigger ControlID="Button1" EventName="Click" />
                                                    <asp:AsyncPostBackTrigger ControlID="btnClear" EventName="Click" />
                                                    <asp:AsyncPostBackTrigger ControlID="UpdateDisplayButton" EventName="Click" />
                                                    <asp:AsyncPostBackTrigger ControlID="NextLink" EventName="Click" />
                                                    <asp:AsyncPostBackTrigger ControlID="LastLink" EventName="Click" />
                                                    <asp:AsyncPostBackTrigger ControlID="FirstLink" EventName="Click" />
                                                    <asp:AsyncPostBackTrigger ControlID="PreviousLink" EventName="Click" />
                                                </Triggers>
                                            </asp:UpdatePanel>
                                        </td>
                                    </tr>
                                </table>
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
                    <usrctrl:Footer ID="usrctrlFooter" runat="server"></usrctrl:Footer>
                </td>
            </tr>
        </table>
    </form>
</body>
</html>
