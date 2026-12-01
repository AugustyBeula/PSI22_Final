  <%@ page language="VB" autoeventwireup="false" inherits="Search_TestSearch, Search2005_deploy" %>
 <%@ Register TagPrefix="usrctrl" TagName="Header"	Src="~/Usr_Ctrl/Header.ascx"%>
<%@ Register TagPrefix="usrctrl" TagName="Footer"	Src="~/Usr_Ctrl/footer.ascx" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<script runat="server">

    Protected Sub btn_List_Click(ByVal sender As Object, ByVal e As System.EventArgs)
        Session("sessionquery") = " tmSISP.branchid=" & Session("branchid") & " and tmSISP.year=" & Session("Finyear")
        Response.Redirect("../Search/Search2005.aspx?tgnm=sr_StockInBranch")
    End Sub
</script>

<HTML xmlns="http://www.w3.org/1999/xhtml" >
	<HEAD>
		<title><%=Session("companynm")%></title>
		<meta content="Microsoft Visual Studio .NET 7.1" name="GENERATOR"/>
		<meta content="Visual Basic .NET 7.1" name="CODE_LANGUAGE"/>
		<meta content="JavaScript" name="vs_defaultClientScript"/>
		<meta content="http://schemas.microsoft.com/intellisense/ie5" name="vs_targetSchema"/>
			<LINK title="win2k-cold-1" media="all" href="../css/stylz.css" type="text/css" rel="stylesheet"/>
        <link href="../css/SearchStyle.css" rel="stylesheet" type="text/css" />
        <link href="../css/GridStyle.css" rel="stylesheet" type="text/css" />
		<script language="javascript" src="../js/ideavalidation.js"></script>
		<script language="JavaScript" src="../js/calendar1.js"></script>
		 <script language =javascript type ="text/javascript">
		 function fnSelect()
		 {
			  window.location.href  ="http://localhost/Mehala_final/Search/Search2005.aspx?tgnm=sr_StockInSP";
			  return true;
	    }
		 </script>
	</HEAD>
	<body>
		<form id="Form1"   method="post" runat="server">
		 <asp:ScriptManager ID ="ScriptManager1" EnablePartialRendering ="true" runat ="server" >
<Services>
<asp:ServiceReference Path ="~/webservice/ExecutiveService.asmx"/>
</Services>
</asp:ScriptManager>     
<table border="0" cellpadding="0" cellspacing="0" width="100%">
<tr>	
<td><usrctrl:header id="usrctrlHeader" runat="server"></usrctrl:header></td>
</tr>
<tr>
<td height="20">
</td>
</tr>
<tr>
<td>
<table border="0" cellpadding="0" cellspacing="0" width="85%" bgcolor="#ebf3fb" class="bor_table" align="center">
<TR>
					<TD class="head" bgcolor="#3c7eae"><asp:label id="lblhead" CssClass ="lbl_fnts" runat="server" Width="244px"></asp:label></TD>
				</TR>
				<tr vAlign="top">
					<td><asp:label id="lblerrmsg" runat="server"></asp:label><br>
					</td>
				</tr>
<tr>
<td>
<asp:UpdatePanel ID="UpdatePanel2"    UpdateMode =conditional runat=server  ChildrenAsTriggers=true>
<ContentTemplate>
<TABLE id="Table1" cellSpacing="0" cellPadding="0" width="100%" border="0">
								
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
									<asp:linkbutton id="FirstLink" onclick="ChangePage" runat="server" Text="« First"></asp:linkbutton>
									<asp:linkbutton id="PreviousLink" onclick="ChangePage" runat="server" Text="« Previous"></asp:linkbutton>
									Page&nbsp;</TD>
								<TD style="WIDTH: 327px; HEIGHT: 5px" class="contentbold">
									<asp:dropdownlist id="JumpPage" CssClass="inputxt_trn" runat="server" OnSelectedIndexChanged="ChangePage" AutoPostBack="true" Width="50"></asp:dropdownlist>/
									<asp:label id="PgClbl" runat="server" Font-Bold="True" EnableViewState="true"></asp:label>
									<asp:linkbutton id="NextLink" onclick="ChangePage" runat="server" Text="Next »"></asp:linkbutton>
									<asp:linkbutton id="LastLink" onclick="ChangePage" runat="server" Text="Last »"></asp:linkbutton></TD>
								<TD class="contentbold" align="right" style="WIDTH: 80px; HEIGHT: 5px">
									Per Page&nbsp;</TD>
								<TD style="WIDTH: 163px; HEIGHT: 5px" class="contentbold">
									<asp:dropdownlist id="SelectPageSize" CssClass="inputxt_trn" runat="server" OnSelectedIndexChanged="SetChangeFlag" Width="55">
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
									<asp:button id="UpdateDisplayButton" CssClass=btn onclick="ChangePage"  runat="server" Width="112px" Text="Update Display" 
										BorderWidth="1px"></asp:button></TD>
							</TR>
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
					<td  align="center" colSpan="3">
						<P align="center">&nbsp;<asp:button id="Button1" CssClass="btn" runat="server" BorderWidth="1px" Text="Search"></asp:button>&nbsp;<asp:button id="btnClear"  CssClass ="btn" runat="server" BorderWidth="1px" Text="Clear" CausesValidation="False"></asp:button>&nbsp;<asp:button id="btnBack"  CssClass="hiddencol" runat="server" BorderWidth="1px" Text="Back" CausesValidation="False"  ></asp:button>
						<asp:button id="btn_List"  CssClass="btn" runat="server" BorderWidth="1px" Text="List"  CausesValidation="False" OnClick="btn_List_Click"></asp:button>
						<a  class ="hiddencol" href ="../Search/Search2005.aspx?tgnm=sr_StockInBranch">List</a>
						</P>
					</td>
				</tr>
				 <tr>
					 <td height="15"></td>
					 </tr>
				<tr>
				<td align="center">
				<asp:UpdatePanel ID="UpdatePanel3"    UpdateMode =conditional runat=server  ChildrenAsTriggers=true>
				 <ContentTemplate>
					 <asp:placeholder id="PlaceHolder1" runat="server"></asp:placeholder>
 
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
				<asp:UpdatePanel ID="UpdatePanel1"    UpdateMode =conditional runat=server  ChildrenAsTriggers=true>
<ContentTemplate>
				 <table width =100%>
				<tr>
					<td  align="center" width="90%" colSpan="6">
		 
					<asp:datagrid  CssClass="grd_bgclr" id="DbGrid" runat="server" Width="90%"  AutoGenerateColumns="false" ItemDataBound=DbGrid_ItemCreated>
							<HeaderStyle CssClass ="grd_head" />
                      <ItemStyle CssClass="grd_altcolrs"/>
                      <AlternatingItemStyle CssClass="grd_content" />
                      <FooterStyle CssClass ="grd_head" />
						 
						</asp:datagrid> 
						</td>
				</tr>
				<TR>
					<TD align="center" colSpan="3">
						<asp:textbox id="TextBox1" runat="server" Visible="False" Width="182px"></asp:textbox><br>
						<asp:label id="lblFullQuery" runat="server" Width="600px"></asp:label>
						<asp:label id="lblKeyQuery" runat="server" Width="600px"></asp:label></TD>
				</TR>
				
			</table>
			<asp:textbox id="backurl" runat="server" Visible="false"></asp:textbox>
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
<td height="20">
</td>
</tr>
<tr>
<td><usrctrl:Footer id="usrctrlFooter" runat="server"></usrctrl:Footer></td>
</tr>
</table>
		</form>
	</body>
</HTML>
