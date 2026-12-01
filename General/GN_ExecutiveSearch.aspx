<%@ Page Language="VB" AutoEventWireup="false" CodeFile="GN_ExecutiveSearch.aspx.vb" Inherits="General_GN_ExecutiveSearch" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<%@ Register TagPrefix="usrctrl" TagName="Header"	Src="~/Usr_ctrl/SearchHeader.ascx" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html>
	<head>
		<title>task_ClientSearch</title>
		<meta name="GENERATOR" content="Microsoft Visual Studio .NET 7.1">
		<meta name="CODE_LANGUAGE" content="Visual Basic .NET 7.1">
		<meta name="vs_defaultClientScript" content="JavaScript">
		<meta name="vs_targetSchema" content="http://schemas.microsoft.com/intellisense/ie5">
		<LINK href="../css/stylz.css" type="text/css" rel="stylesheet">
		<script language='javascript' src="../js/PurchaseorderVer8.js"></script>
	</head>
	<body>
		<form id="Form1" method="post" runat="server">
			<table class="bor_table" id="Table2" cellspacing="0" cellpadding="0" width="700" border="0" align="center">
				<tbody>
				<tr>
				<td><usrctrl:Header id="usrctrlHeader" runat="server"></usrctrl:Header></td>
				</tr>
								<tr valign="top">
						<td class="form_back3" style="WIDTH: 527px; HEIGHT: 20px" valign="middle" colspan="3"><asp:label id="lblerrmsg" runat="server" CssClass="contentheadred" ForeColor="Red" Height="10px"
								Font-Bold="True" Width="252px"></asp:label></td>
					</tr>
					<tr>
						<td colSpan="3"></td>
					</tr>
					
					<tr>
						<td width="100%" align="center" valign="top">
							<asp:ScriptManager ID="ScriptManager1" EnablePartialRendering="true" runat=server>
								            <Services>
								            
								            </Services>
								</asp:ScriptManager>
						<!--<asp:UpdatePanel ID="UpdatePanel1" runat=server>
								    <ContentTemplate>-->
							<table id="Table3" style="HEIGHT: 148px" cellspacing="0" cellpadding="0" border="0" bgcolor="#ebf3fb" align="center" class="bor_table" width="600">
							<tr valign="top">
						<td  valign="middle" colspan="3" height="20" class="head" bgcolor="#3c7eae">
                            Executives</td>
							</tr>
											<tr>
											<td height="10"></td>
											</tr>
								<tbody>
									<tr align="center">
										<td><span class="lbl">Executive Name</span>
											<asp:TextBox id="txtsearch" runat="server" BorderWidth="1px"></asp:TextBox>
											<asp:Button id="btnSearch" runat="server" BorderWidth="1px" Text="Search" CssClass="btn"></asp:Button>
											<asp:Button id="btnClear" runat="server" BorderWidth="1px" Text="Clear"  CssClass="btn"></asp:Button></td>
									</tr>
									<tr>
									<td height="20"></td>
									</tr>
									<tr class="row">
										<td align="center">
											<table id="Table4" cellspacing="1" cellpadding="1" width="300" border="0" align="center">
												<tr>
													<td><asp:Button id="btnall" runat="server" BorderWidth="1px" Text="All"></asp:Button></td>
													<td>
														<asp:Button id="btnA" runat="server" BorderWidth="1px" Text="A"></asp:Button></td>
													<td>
														<asp:Button id="btnB" runat="server" BorderWidth="1px" Text="B"></asp:Button></td>
													<td><asp:Button id="btnC" runat="server" BorderWidth="1px" Text="C"></asp:Button></td>
													<td><asp:Button id="btnD" runat="server" BorderWidth="1px" Text="D"></asp:Button></td>
													<td><asp:Button id="btnE" runat="server" BorderWidth="1px" Text="E"></asp:Button></td>
													<td><asp:Button id="btnF" runat="server" BorderWidth="1px" Text="F"></asp:Button></td>
													<td><asp:Button id="btnG" runat="server" BorderWidth="1px" Text="G"></asp:Button></td>
													<td><asp:Button id="btnH" runat="server" BorderWidth="1px" Text="H"></asp:Button></td>
													<td><asp:Button id="btnI" runat="server" BorderWidth="1px" Text="I"></asp:Button></td>
													<td><asp:Button id="btnJ" runat="server" BorderWidth="1px" Text="J"></asp:Button></td>
													<td><asp:Button id="btnK" runat="server" BorderWidth="1px" Text="K"></asp:Button></td>
													<td><asp:Button id="btnL" runat="server" BorderWidth="1px" Text="L"></asp:Button></td>
													<td><asp:Button id="btnM" runat="server" BorderWidth="1px" Text="M"></asp:Button></td>
													<td><asp:Button id="btnN" runat="server" BorderWidth="1px" Text="N"></asp:Button></td>
													<td><asp:Button id="btnO" runat="server" BorderWidth="1px" Text="O"></asp:Button></td>
													<td><asp:Button id="btnP" runat="server" BorderWidth="1px" Text="P"></asp:Button></td>
													<td><asp:Button id="btnQ" runat="server" BorderWidth="1px" Text="Q"></asp:Button></td>
													<td><asp:Button id="btnR" runat="server" BorderWidth="1px" Text="R"></asp:Button></td>
													<td><asp:Button id="btnS" runat="server" BorderWidth="1px" Text="S"></asp:Button></td>
													<td><asp:Button id="btnT" runat="server" BorderWidth="1px" Text="T"></asp:Button></td>
													<td><asp:Button id="btnU" runat="server" BorderWidth="1px" Text="U"></asp:Button></td>
													<td><asp:Button id="btnV" runat="server" BorderWidth="1px" Text="V"></asp:Button></td>
													<td><asp:Button id="btnW" runat="server" BorderWidth="1px" Text="W"></asp:Button></td>
													<td><asp:Button id="btnX" runat="server" BorderWidth="1px" Text="X"></asp:Button></td>
													<td><asp:Button id="btnY" runat="server" BorderWidth="1px" Text="Y"></asp:Button></td>
													<td><asp:Button id="btnZ" runat="server" BorderWidth="1px" Text="Z"></asp:Button></td>
												</tr>
											</table>
										</TD>
									</tr>
									<tr>
									<td height="10"></td>
									</tr>
								<tr>
										<TD width="100%" align="center">
											<asp:DataList id="dlcust" runat="server" Width="650" ShowHeader="True" GridLines="Both" CssClass="dbgrid" BackColor="#C2DFF5" RepeatDirection="Vertical" RepeatLayout="Table" RepeatColumns="3">
												<HeaderStyle CssClass="dbgridhead"></HeaderStyle>
												<HeaderTemplate>
													Executives
												</HeaderTemplate>
												<ItemTemplate>
													<table>
														<tr>
															<td class="client"><%# container.itemindex +1 %>.</td>
															<td>
															    <asp:LinkButton  CssClass="client" ID="lnk_PassArg" Text='<%#Container.DataItem("name")%>' runat="server" CommandName="PassArg" CommandArgument='<%#Container.DataItem("Executiveid")%>' ><%#Container.DataItem("name")%></asp:LinkButton>
															</td>
														</tr>
													</table>
													
												</ItemTemplate>
												<FooterTemplate>
												</FooterTemplate>
                                                <ItemStyle HorizontalAlign="Left" />
											</asp:DataList></td>
									</tr>
									<tr>
										<td></td>
									</tr>
									<tr>
										<td>
											<asp:TextBox id="txturl" runat="server" Visible="False"></asp:TextBox></td>
									</tr>
									<tr>
									<td height="10"></td>
									</tr>
								</tbody>
							</table>
							<!--</ContentTemplate> 
							</asp:UpdatePanel> -->
						</td>
					</tr>
					<tr>
					<td height="25"></td>
					</tr>
				</tbody>
			</table>
		</form>
	</body>
</html>
