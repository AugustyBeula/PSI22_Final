<%@ Page Language="VB" AutoEventWireup="false" CodeFile="RP_JobCardNewPopup.aspx.vb" Inherits="Reports_RP_JobCardNewPopup" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title>Popup stage JobCard</title>
        <script language='javascript' src="../js/ideavalidation.js" type="text/javascript" ></script>
        <script language='javascript' src="../js/RP_StagePopupwindow1.js" type="text/javascript"></script>
        <link href="../css/stylz_rept.css" rel="stylesheet"/>
        <link href="../css/stylz.css" rel="stylesheet" type="text/css" />
</head>
<body>
    <form id="form1" runat="server" bgcolor="#3c7eae"  >
    <div>

    
    <asp:HiddenField id="hidStageId" runat="server"></asp:HiddenField>
    <asp:HiddenField id="hidStage" runat="server"></asp:HiddenField> 
    <asp:HiddenField id="hidid" runat="server"></asp:HiddenField> 
    <br /><br />&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; &nbsp;<asp:DropDownList ID="ddStage" CssClass="txtbox" runat="server" TabIndex="1" onchange=" fnSelectStageDetails()"> 
    </asp:DropDownList>
  
    <asp:Label ID="lblErrmsg" runat="server"></asp:Label> 
    </div>
    </form>
</body>
</html>
