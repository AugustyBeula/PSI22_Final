<%@ Page Language="VB" AutoEventWireup="false" CodeFile="GN_ItemPricingSearch.aspx.vb" Inherits="Search_GN_ItemPricingSearch" %>
<%@ Register TagPrefix="usrctrl" TagName="Header"	Src="~/Usr_Ctrl/UsrCtrl_ItemSearchChkVer2_IPRights.ascx"%>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head id="Head1" runat="server">
    <title><%=Session("companynm")%></title>
</head>
<body>
    <form id="form1" runat="server">
    <div>
     
        <table border="0" cellpadding="0" cellspacing="0" width="100%">
            <tr>
                <td colspan="3" align="center">
                    <usrctrl:Header ID="GRID" runat="server"></usrctrl:Header>
                </td>
            </tr>
        </table> 
    </div>
    </form>
</body>
</html>

