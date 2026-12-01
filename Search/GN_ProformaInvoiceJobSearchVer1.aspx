<%@ Page Language="VB" AutoEventWireup="false" CodeFile="GN_ProformaInvoiceJobSearchVer1.aspx.vb" Inherits="Search_GN_ProformaInvoiceJobSearchVer1" %>
<%@ Register TagPrefix="usrctrl" TagName="Header"	Src="~/usr_ctrl/Usrctrl_SearchChk.ascx"%>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head id="Head1" runat="server">
    <title><%=Session("companynm")%></title>
</head>
<body>
    <form id="form1" runat="server">
    <div>
     <table class="main_tbl_wht" align="center"  border=0>
				<tr>
					<td colspan="3" align ="center"><usrctrl:header id="GRID" runat="server"></usrctrl:header></td>
				</tr>
				</table> 
    </div>
    </form>
</body>
</html>
