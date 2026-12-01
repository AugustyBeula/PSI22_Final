<%@ page language="VB" autoeventwireup="true" inherits="Search, Search2005_deploy" %>
<%@ Register TagPrefix="usrctrl" TagName="Header"	Src="~/Usr_Ctrl/SearchHeader.ascx"%>

<HTML>
	<HEAD>
		<title>Search Page</title>
		<meta content="Microsoft Visual Studio .NET 7.1" name="GENERATOR">
		<meta content="Visual Basic .NET 7.1" name="CODE_LANGUAGE">
		<meta content="JavaScript" name="vs_defaultClientScript">
		<meta content="http://schemas.microsoft.com/intellisense/ie5" name="vs_targetSchema">
		<LINK title="win2k-cold-1" media="all" href="css/stylz.css" type="text/css" rel="stylesheet">
        <link href="css/SearchStyle.css" rel="stylesheet" type="text/css" />
		<script language="javascript" src="js/ideavalidation.js"></script>
		<script language="JavaScript" src="calendar1.js"></script>
	</HEAD>
	<body topmargin="0">
		<form id="Form1" method="post" runat="server">
		<asp:ScriptManager ID="ScriptManager1" EnablePartialRendering="true" runat=server>
	<Services>
	   <asp:ServiceReference Path="~/webservice/PurchaseOrderService.asmx" />
	</Services> 
            </asp:ScriptManager>
           

			<table class="main_tbl_wht">
				<tr>
					<td colspan="3" align =center><usrctrl:header id="usrctrlHeader" runat="server"></usrctrl:header></td>
				</tr>
				<tr>
				<td>
				<table border="0" cellpadding="0" cellspacing="0" width="90%" align="center" bgColor="#ebf3fb" class="bor_table">
			
				<TR>
					<TD colSpan="3" Class="head" bgcolor="#3C7EAE"><asp:Label ID="lblhead"  runat="server" Width="244px"></asp:Label></TD>
				</TR>
				<tr vAlign="top">
					<td colSpan="3"><asp:label id="lblerrmsg" runat="server"></asp:label><br/>					</td>
				</tr>
				<TR>
					<TD colSpan="3" align="center">
						<TABLE id="Table1" cellSpacing="0" cellPadding="0" width="75%" border="0">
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
								<TD class="contentbold" align="right" style="WIDTH: 250px; HEIGHT: 5px">
									<asp:linkbutton id="FirstLink" onclick="ChangePage" runat="server" Text="« First"  OnClientClick="saveSearchPageIndex();" ></asp:linkbutton>
									<asp:linkbutton id="PreviousLink" onclick="ChangePage" runat="server" Text="« Previous"  OnClientClick="saveSearchPageIndex();" ></asp:linkbutton>&nbsp;&nbsp;PageList</TD>
								<TD style="WIDTH: 420px; HEIGHT: 5px" class="contentbold">
									<asp:dropdownlist id="JumpPage" CssClass="inputxt_trn" runat="server" OnSelectedIndexChanged="ChangePage"   OnClientClick="saveSearchPageIndex();"
										AutoPostBack="true" Width="40"></asp:dropdownlist>/
									<asp:label id="PgClbl" runat="server" Font-Bold="True" EnableViewState="true"></asp:label>
									<asp:linkbutton id="NextLink" onclick="ChangePage" runat="server" Text="Next »"  OnClientClick="saveSearchPageIndex();" ></asp:linkbutton>
									<asp:linkbutton id="LastLink" onclick="ChangePage" runat="server" Text="Last »"  OnClientClick="saveSearchPageIndex();" ></asp:linkbutton></TD>
								<TD class="contentbold" align="right" style="WIDTH: 100px; HEIGHT: 5px">
									Per Page</TD>
								<TD style="WIDTH: 163px; HEIGHT: 5px" class="contentbold">
									<asp:dropdownlist id="SelectPageSize" CssClass="inputxt_trn" runat="server" OnSelectedIndexChanged="SetChangeFlag" Width="50">
										<asp:ListItem Text="10" Value="10" />
										<asp:ListItem Text="25" Value="25" />
										<asp:ListItem Text="50" Value="50" />
										<asp:ListItem Text="75" Value="75" />
										<asp:ListItem Text="100" Value="100" />
										<asp:ListItem Text="250" Value="250" />
									<asp:ListItem Text="500" Value="500" />									</asp:dropdownlist>Records</TD>
							</TR>
							<TR>
								<TD class="contentbold" style="WIDTH: 94px; HEIGHT: 6px" align="right"></TD>
								<TD style="WIDTH: 152px; HEIGHT: 6px"></TD>
								<TD class="contentbold" style="WIDTH: 229px; HEIGHT: 6px" align="right"></TD>
								<TD class="contentbold" style="WIDTH: 327px; HEIGHT: 6px"></TD>
								<TD class="contentbold" style="WIDTH: 80px; HEIGHT: 6px" vAlign="middle" align="left">&nbsp;								</TD>
								<TD class="contentbold" style="WIDTH: 163px; HEIGHT: 6px" vAlign="middle">&nbsp;&nbsp;&nbsp;								</TD>
							</TR>
							<TR>
								<TD class="contentbold" align="center" colSpan="6">Sort By: &nbsp;
									<asp:dropdownlist id="SortBy" runat="server" CssClass="inputxt_trn" OnSelectedIndexChanged="SetChangeFlag">
										<asp:ListItem Text="Accessories Name" Value="AccessoriesNm" />									</asp:dropdownlist>
									<asp:dropdownlist id="SortDir" runat="server" CssClass="inputxt_trn" OnSelectedIndexChanged="SetChangeFlag" Width="75">
										<asp:ListItem Text="ASC" Value="ASC" />
										<asp:ListItem Text="DESC" Value="DESC" />									</asp:dropdownlist>
									<asp:button id="UpdateDisplayButton" CssClass="srch_btn" onclick="ChangePage" runat="server"
										Width="112px" Text="Update Display" BorderWidth="1px"></asp:button></TD>
							</TR>
							<TR>
								<TD style="HEIGHT: 42px" align="center" colSpan="6">
									
                            <asp:UpdatePanel ID="UpdatePanel1" runat=server UpdateMode="Conditional" ChildrenAsTriggers="false" >
                            <ContentTemplate><asp:placeholder id="PlaceHolder1" runat="server"></asp:placeholder></ContentTemplate> </asp:UpdatePanel> </TD>
							                            </TR>
							<tr>
								<td align="center" colSpan="6">
									<P align="center">&nbsp;
					
									</P>								</td>
							</tr>
						</TABLE>					</TD>
				</TR>
				<tr>
				<td height="20"></td>
				</tr>
				<tr>
					<td align="center" width="90%" colSpan="3">
 				
										
                                    <asp:UpdatePanel ID="UpdatePanel2" runat=server UpdateMode="Conditional" ChildrenAsTriggers="false" >
                                    <ContentTemplate>	<asp:button id="Button1" CssClass="srch_btn" runat="server" BorderWidth="1px" Text="Search"></asp:button>&nbsp;<asp:button id="btnClear" CssClass="srch_btn" runat="server" BorderWidth="1px" Text="Clear" CausesValidation="False"></asp:button>&nbsp;<asp:button id="btnBack" CssClass="srch_btn" runat="server" BorderWidth="1px" Text="Back" CausesValidation="False"></asp:button>
 
					<asp:datagrid CssClass="serh_tab_backgrd" id="DbGrid" runat="server" Width="90%" AutoGenerateColumns="false"
							ItemDataBound="DbGrid_ItemCreated" Height="100%">
							<HeaderStyle cssclass="serh_sub_head"></HeaderStyle>
							<AlternatingItemStyle CssClass="serh_td_backgrd" />
						</asp:datagrid>
						</ContentTemplate> 
						</asp:UpdatePanel> 
						</td>
				</tr>
				<TR>
					<TD align="center" colSpan="3" height="60">
						<asp:textbox id="TextBox1" runat="server" Visible="False" Width="182px"></asp:textbox><br>
						<asp:label id="lblFullQuery" runat="server" Width="600px" DESIGNTIMEDRAGDROP="294"></asp:label>
						<asp:label id="lblKeyQuery" runat="server" Width="600px" DESIGNTIMEDRAGDROP="297"></asp:label></TD>
				</TR>
				</table>
				</td></tr>
			</table>
			<br/>
			<asp:textbox id="backurl" runat="server" Visible="false"></asp:textbox></TABLE>&nbsp;<a href="javascript:cal3.popup();"></a>
		</form>
	</body>
</HTML>
