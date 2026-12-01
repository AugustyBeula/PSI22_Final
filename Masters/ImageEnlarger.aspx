<%@ Page Language="VB" AutoEventWireup="false" CodeFile="ImageEnlarger.aspx.vb" Inherits="Masters_ImageEnlarger" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Image Enlarger</title>
    <style type="text/css">
.displayed {
    display: table-cell;
    margin-left: auto;
    margin-right: auto }

</style>
</head>
<body>
    <form id="form1" runat="server">
        <div id="DIVImg" align="center">
       <%--     <table id="tblImage" style="vertical-align: middle" width="75%" height="75%" align="center">
                <tr>
                    <td style="height: 25%;">
                    </td>
                </tr>
                <tr>
                    <td>
                        
                    </td>
                </tr>
               <tr>
                    <td style="height: 25%;">
                    </td>
                </tr>
            </table>--%>
            <asp:Image CssClass="displayed" ID="ImgEnlarge" runat="server" />
        </div>
    </form>
</body>
</html>
