<%@ control language="VB" autoeventwireup="false" inherits="usrctrl_UsrCtrl_SearchRadio, Search2005_deploy" %>
<%@ Register TagPrefix="usrctrl" TagName="Header"	Src="~/usr_ctrl/searchheader.ascx"%>
<%@ Register TagPrefix="usrctrl" TagName="Footer"	Src="~/usr_ctrl/Footer.ascx"%>
 <asp:ScriptManager ID ="ScriptManager1" EnablePartialRendering ="true" runat ="server" >
<Services>
</Services>
</asp:ScriptManager>   
	<LINK title="win2k-cold-1" media="all" href="../css/stylz.css" type="text/css" rel="stylesheet"/>
        <link href="../css/SearchStyle.css" rel="stylesheet" type="text/css" />
        <link href="../css/GridStyle.css" rel="stylesheet" type="text/css" />
    <script language ="javascript"   type ="text/javascript"  src="../js/calendar1.js" ></script>
    <script language ="javascript"   type ="text/javascript" src="../js/ideavalidation.js" ></script>
    <table border="0" cellpadding="0" cellspacing="0" width="100%">
<tr>
<td><usrctrl:header id="header" runat="server"></usrctrl:header></td>
</tr>
<tr>
<td height="30"></td>
</tr>
<tr>
<td>
     
<TABLE class="bor_table" cellSpacing=0 cellPadding=0 width="85%" align=center bgColor=#ebf3fb border=0><TBODY>
 
<TR>
					<TD class="head" bgcolor="#3c7eae"><asp:label id="lblhead" runat="server" Width="244px"></asp:label></TD>
				</TR>
<TR><TD colSpan=6 height=15>
<asp:Label id="Label2" runat="server"  CssClass="hiddencol" Text="Label"></asp:Label></TD></TR>
<tr><td align=center>
<asp:Button ID="btnSelect" runat="server" CssClass="btn" Text="Select" /></td></tr>
<tr><td>

			  <asp:UpdatePanel ID="UpdatePanel2"  updatemode="conditional" runat="server" >
<ContentTemplate >
			<table align="center"  border=0 cellpadding="0" cellspacing="0" width="100%">
				
				<tr vAlign="top">
					<td colSpan="3"><asp:label id="lblerrmsg" runat="server"></asp:label><br>
					</td>
				</tr>
			<TR>
			  <TD colSpan="3" align="center">

						<TABLE id="Table1" cellSpacing="0" cellPadding="0" width="100%%" border="0" >
							<TR>
								<TD style="WIDTH: 94px; HEIGHT: 22px"></TD>
								<TD style="WIDTH: 152px; HEIGHT: 22px"></TD>
								<TD style="WIDTH: 229px; HEIGHT: 22px"></TD>
								<TD style="WIDTH: 327px; HEIGHT: 22px"></TD>
								<TD style="WIDTH: 80px; HEIGHT: 22px"></TD>
								<TD style="WIDTH: 163px; HEIGHT: 22px"></TD>
							</TR>
							<TR>
								<TD class="contentbold" align="right" style="WIDTH: 94px; HEIGHT: 5px">
									Total&nbsp;</TD>
								<TD style="WIDTH: 152px; HEIGHT: 5px" class="contentbold">
									<asp:label id="rclbl" runat="server" Font-Bold="True" EnableViewState="true" CssClass="txtback"
										Font-Underline="True"></asp:label><span class="txtback">&nbsp;Records</span></TD>
								<TD class="contentbold" align="right" style="WIDTH: 229px; HEIGHT: 5px">
									<asp:linkbutton id="FirstLink" onclick="ChangeLink" runat="server" Text="« First"></asp:linkbutton>
									<asp:linkbutton id="PreviousLink" onclick="ChangeLink" runat="server" Text="« Previous"></asp:linkbutton>
									Page</TD>
								<TD style="WIDTH: 327px; HEIGHT: 5px" class="contentbold">
									<asp:dropdownlist id="JumpPage" CssClass="inputxt_trn"  Width="50" runat="server" AutoPostBack="true" OnSelectedIndexChanged="JumpPage_SelectedIndexChanged"></asp:dropdownlist>/
									<asp:label id="PgClbl" runat="server" Font-Bold="True" EnableViewState="true"></asp:label>
									<asp:linkbutton id="NextLink" onclick="ChangeLink" runat="server"   Text="Next »"></asp:linkbutton>
									<asp:linkbutton id="LastLink" onclick="ChangeLink" runat="server"    Text="Last »"></asp:linkbutton></TD>
								<TD class="contentbold" align="right" style="WIDTH: 80px; HEIGHT: 5px">
									Per Page</TD>
								<TD style="WIDTH: 163px; HEIGHT: 5px" class="contentbold">
									<asp:dropdownlist id="SelectPageSize" CssClass="inputxt_trn" Width="50"  runat="server" OnSelectedIndexChanged="SetChangeFlag">
										<asp:ListItem Text="10" Value="10" />
										<asp:ListItem Text="25" Value="25" />
										<asp:ListItem Text="50" Value="50" />
										<asp:ListItem Text="75" Value="75" />
										<asp:ListItem Text="100" Value="100" />
										<asp:ListItem Text="250" Value="250" />
										<asp:ListItem Text="500" Value="500" />
									</asp:dropdownlist>Records</TD>
							</TR>
							<TR>
								<TD class="contentbold" style="WIDTH: 94px; HEIGHT: 6px" align="right"></TD>
								<TD style="WIDTH: 152px; HEIGHT: 6px"></TD>
								<TD class="contentbold" style="WIDTH: 229px; HEIGHT: 6px" align="right"></TD>
								<TD class="contentbold" style="WIDTH: 327px; HEIGHT: 6px"></TD>
								<TD class="contentbold" style="WIDTH: 80px; HEIGHT: 6px" vAlign="middle" align="left">&nbsp;
								</TD>
								<TD class="contentbold" style="WIDTH: 163px; HEIGHT: 6px" vAlign="middle">&nbsp;&nbsp;&nbsp;
								</TD>
							</TR>
							<TR>
								 
								<TD class="contentbold"  align="center" colSpan="6">Sort By: 
									&nbsp;
									<asp:dropdownlist id="SortBy" runat="server" CssClass="inputxt_trn" OnSelectedIndexChanged="SetChangeFlag">
										<asp:ListItem Text="Accessories Name" Value="AccessoriesNm" />
									</asp:dropdownlist>
									<asp:dropdownlist id="SortDir" runat="server" CssClass="inputxt_trn" OnSelectedIndexChanged="SetChangeFlag">
										<asp:ListItem Text="ASC" Value="ASC" />
										<asp:ListItem Text="DESC" Value="DESC" />
									</asp:dropdownlist>
									<asp:button id="UpdateDisplayButton" CssClass=btn   runat="server" Width="112px" Text="Update Display"
										BorderWidth="1px" OnClick="UpdateDisplayButton_Click"></asp:button></TD>
							</TR>
							<TR>
					<TD style="HEIGHT: 42px" align="center" colSpan="6">
					

					 <asp:placeholder id="PlaceHolder1" runat="server"></asp:placeholder>
					
 
					</TD>
				</TR>
				<tr>
					<td  align="center" colSpan="6">
						<P align="center">&nbsp;<asp:button id="Button1" CssClass="hiddencol" runat="server" BorderWidth="1px" Text="Search"></asp:button>&nbsp;<asp:button id="btnClear"  CssClass ="hiddencol" runat="server" BorderWidth="1px" Text="Clear" CausesValidation="False"></asp:button>&nbsp;<asp:button id="btnBack"  CssClass="hiddencol" runat="server" BorderWidth="1px" Text="Back" CausesValidation="False"></asp:button>
						</P>
					</td>
				</tr>
						</TABLE>
  
					</TD>
				</TR>
				<tr>
					<td  align="center" width="90%" colSpan="3">
		 
					<asp:GridView  CssClass="grd_bgclr" id="DbGrid" runat="server" Width="90%"  AutoGenerateColumns="false" RowDataBound=DbGrid_ItemCreated
							  >
					 <HeaderStyle CssClass =grd_head />
                      <RowStyle CssClass=grd_altcolrs />
                      <AlternatingRowStyle CssClass=grd_content />
                      <FooterStyle CssClass ="grd_head" />
						 
						</asp:GridView> 
						</td>
				</tr>
				<TR>
					<TD align="center" colSpan="3" height="60">
						<asp:textbox id="TextBox1" runat="server" Visible="False" Width="182px"></asp:textbox><br>
						<asp:label id="lblFullQuery" runat="server" Width="600px"  ></asp:label>
						<asp:label id="lblKeyQuery" runat="server" Width="600px"  ></asp:label></TD>
				</TR>
				
			</table>
	 
			<asp:textbox id="backurl" runat="server" Visible="false"></asp:textbox></TABLE>&nbsp;
			

			</ContentTemplate> 
</asp:UpdatePanel> 
 </td></tr>
 </table>
 </td>
</tr>
<tr>
<td height="30"></td>
</tr>
<tr>
<td><usrctrl:footer id="Footer" runat="server"></usrctrl:footer></td>
</tr>
</table>
<a href="javascript:cal3.popup();"></a>