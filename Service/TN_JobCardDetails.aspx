<%@ Page Language="VB" AutoEventWireup="false" CodeFile="TN_JobCardDetails.aspx.vb" Inherits="Service_TN_JobCardDetails" %>
<%@ Register TagPrefix="usrctrl" TagName="AMDVC"	Src="~/Usr_Ctrl/usrctrl_GENAMDVC_RightsVer2.ascx" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title>Untitled Page</title>
    <script language='javascript' src="../js/UsrCtrl.js" type="text/javascript" ></script>
</head>
<body>
    <form id="form1" runat="server">
    <div>
     <usrctrl:AMDVC id="AMDVC" EnableViewState="false" runat="server"></usrctrl:AMDVC>
    </div>
    </form>
</body>
</html>
