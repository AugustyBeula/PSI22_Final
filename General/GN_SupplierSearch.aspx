 <%@ Page Language="VB" AutoEventWireup="false" CodeFile="GN_SupplierSearch.aspx.vb" Inherits="GN_CustomerSearch" %>
<%@ Register TagPrefix="usrctrl" TagName="Header"	Src="~/Usr_Ctrl/Header.ascx"%>
<%@ Register TagPrefix="usrctrl" TagName="Footer"	Src="~/Usr_Ctrl/footer.ascx" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html>
	<head>
		<title>Supplier Details</title>
		<meta name="GENERATOR" content="Microsoft Visual Studio .NET 7.1">
		<meta name="CODE_LANGUAGE" content="Visual Basic .NET 7.1">
		<meta name="vs_defaultClientScript" content="JavaScript">
		<meta name="vs_targetSchema" content="http://schemas.microsoft.com/intellisense/ie5">
		<LINK href="../css/stylz.css" type="text/css" rel="stylesheet">
        	</head>
	<body>
	<div>
		<form id="Form1" method="post" runat="server">
		<table width="100%" border="0"  cellpadding="0" cellspacing="0" class="mntble"  align=center >
  <tr valign="top"> 
    <td >
			<table class="form_back2" id="Table2" cellspacing="0" cellpadding="0" width="100%" border="0" >
				<tbody>
				 <tr>
            <td valign=top>
                <usrctrl:Header id="usrctrlHeader" runat="server"></usrctrl:Header>
            </td>
        </tr>
				<tr>
				<td height="20"></td>
				</tr>
				<tr>
					<td>
						<table cellpadding="0" cellspacing="0" width="700" border="0" bgcolor="#ebf3fb"  align=center  class="bor_table">
							<tr valign="top">
						<td  valign="middle" colspan="2" class="head" bgcolor="#3c7eae" style="height: 20px"><asp:Label ID="lblhead" CssClass="head_supsearch" runat="server"></asp:Label></td>
						<td  align=right bgcolor="#3c7eae" style="height: 20px"></td>
							</tr>
					<tr>
						<td colSpan="3"></td>
					</tr>
					<tr>
						<td width="100%"   colspan =3>
							<asp:ScriptManager ID="ScriptManager1" EnablePartialRendering="true" runat=server>
								            <Services>
								            
								            </Services>
								</asp:ScriptManager>
						<asp:UpdatePanel ID="UpdatePanel1" runat=server>
								    <ContentTemplate>
							<table id="Table3" cellspacing="1" cellpadding="1" border="0" width="700"   align=center>
								<tbody>
								<tr>
								<td height="25"></td>
								</tr>
								<tr>
								<td  >
								<table border="0" cellpadding="0" cellspacing="0" width="75%"  align=center>
								<tr>
										<td class="lbl">Supplier Name</td>
											<td><asp:TextBox id="txtsearch" runat="server" BorderWidth="1px" CssClass="txtbox" Width="200" Height="22"></asp:TextBox></td>
											<td><asp:Button id="btnSearch" runat="server" BorderWidth="1px" Text="Search" CssClass="btnusrctrl"></asp:Button></td>
											<td><asp:Button id="btnClear" runat="server" BorderWidth="1px" Text="Clear" CssClass="btnusrctrl"></asp:Button> </td>
											<td><asp:Button ID="btnCancel" runat="server" Text="List" CssClass="btnusrctrl" OnClick="btnCancel_Click"/></td>
											<td><asp:Button ID="btnReport" runat="server" Text="Report" CssClass="btnusrctrl" OnClick="btnReport_Click"/></td>
									</tr>
								</table>
								</td>
								</tr>
									<tr>
									<td height="20"></td>
									</tr>
									<tr>
										<td align="center">
											<table id="Table4" cellspacing="1" cellpadding="1" width="300" border="0">
												<tr>
													<td><asp:Button id="btnall" runat="server" BorderWidth="1px" Text="All" BorderColor="#000000"></asp:Button></td>
													<td>
														<asp:Button id="btnA" runat="server" BorderWidth="1px" Text="A" BorderColor="#000000"></asp:Button></td>
													<td><asp:Button id="btnB" runat="server" BorderWidth="1px" Text="B" BorderColor="#000000"></asp:Button></td>
													<td><asp:Button id="btnC" runat="server" BorderWidth="1px" Text="C" BorderColor="#000000"></asp:Button></td>
													<td><asp:Button id="btnD" runat="server" BorderWidth="1px" Text="D" BorderColor="#000000"></asp:Button></td>
													<td><asp:Button id="btnE" runat="server" BorderWidth="1px" Text="E" BorderColor="#000000"></asp:Button></td>
													<td><asp:Button id="btnF" runat="server" BorderWidth="1px" Text="F" BorderColor="#000000"></asp:Button></td>
													<td><asp:Button id="btnG" runat="server" BorderWidth="1px" Text="G" BorderColor="#000000"></asp:Button></td>
													<td><asp:Button id="btnH" runat="server" BorderWidth="1px" Text="H" BorderColor="#000000"></asp:Button></td>
													<td><asp:Button id="btnI" runat="server" BorderWidth="1px" Text="I" BorderColor="#000000"></asp:Button></td>
													<td><asp:Button id="btnJ" runat="server" BorderWidth="1px" Text="J" BorderColor="#000000"></asp:Button></td>
													<td><asp:Button id="btnK" runat="server" BorderWidth="1px" Text="K" BorderColor="#000000"></asp:Button></td>
													<td><asp:Button id="btnL" runat="server" BorderWidth="1px" Text="L" BorderColor="#000000"></asp:Button></td>
													<td><asp:Button id="btnM" runat="server" BorderWidth="1px" Text="M" BorderColor="#000000"></asp:Button></td>
													<td><asp:Button id="btnN" runat="server" BorderWidth="1px" Text="N" BorderColor="#000000"></asp:Button></td>
													<td><asp:Button id="btnO" runat="server" BorderWidth="1px" Text="O" BorderColor="#000000"></asp:Button></td>
													<td><asp:Button id="btnP" runat="server" BorderWidth="1px" Text="P" BorderColor="#000000"></asp:Button></td>
													<td><asp:Button id="btnQ" runat="server" BorderWidth="1px" Text="Q" BorderColor="#000000"></asp:Button></td>
													<td><asp:Button id="btnR" runat="server" BorderWidth="1px" Text="R" BorderColor="#000000"></asp:Button></td>
													<td><asp:Button id="btnS" runat="server" BorderWidth="1px" Text="S" BorderColor="#000000"></asp:Button></td>
													<td><asp:Button id="btnT" runat="server" BorderWidth="1px" Text="T" BorderColor="#000000"></asp:Button></td>
													<td><asp:Button id="btnU" runat="server" BorderWidth="1px" Text="U" BorderColor="#000000"></asp:Button></td>
													<td><asp:Button id="btnV" runat="server" BorderWidth="1px" Text="V" BorderColor="#000000"></asp:Button></td>
													<td><asp:Button id="btnW" runat="server" BorderWidth="1px" Text="W" BorderColor="#000000"></asp:Button></td>
													<td><asp:Button id="btnX" runat="server" BorderWidth="1px" Text="X" BorderColor="#000000"></asp:Button></td>
													<td><asp:Button id="btnY" runat="server" BorderWidth="1px" Text="Y" BorderColor="#000000"></asp:Button></td>
													<td><asp:Button id="btnZ" runat="server" BorderWidth="1px" Text="Z" BorderColor="#000000"></asp:Button></td>
												</tr>
											</table>
										</TD>
									</tr>
									<tr>
									<td height="10" >  <asp:Label   id="lblerrmsg1" runat ="server"  ></asp:Label>  </td>
									</tr>
									<tr>
										<TD width="100%"   >
											<asp:DataList id="dlcust" runat="server" Width="680" ShowHeader="True" GridLines="Both" CssClass="bggrd" RepeatDirection="Vertical" RepeatLayout="Table" RepeatColumns="3" BackColor="#C2DFF5">
												<HeaderStyle CssClass="dbgridhead"></HeaderStyle>
												<HeaderTemplate>
													Suppliers
												</HeaderTemplate>
									 
												<ItemTemplate>
																	<table>
																		<tr>
																			<TD class="client"><%# container.itemindex +1 %>.</TD>
																			<td>
																				<a  class="client" href='<%#strurl%>?id=0&Supplierid=<%#Container.DataItem("Supplierid")%>&Suppliername=<%#Container.DataItem("name")%>&Email=<%#Container.DataItem("Email")%>'>
																					<%#Container.DataItem("name")%>
																				</a>
																			</td>
																		</tr>
																	</table>
																</ItemTemplate>
												<FooterTemplate>
												</FooterTemplate>
											</asp:DataList></td>
									</tr>
									<tr>
										<td></td>
									</tr>
									<tr>
										<td>
											<asp:TextBox id="txturl" runat="server" Visible="False"></asp:TextBox></td>
										
									</tr>
								</tbody>
							</table>
							</ContentTemplate> 
							</asp:UpdatePanel> 
						</td>
					</tr>
						</table>
					</td>
				</tr>	
				<tr>
				<td height="40"></td>
				</tr>
				<tr>
              <td valign=bottom> 
                 <usrctrl:Footer id="footer1" runat="server"></usrctrl:Footer>
              </td>
        </tr>
				</tbody>
			</table>
			</td>
			</tr>
			</table>
		</form>
		</div>
	</body>
</html>

