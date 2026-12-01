<%@ Page Language="VB" AutoEventWireup="false" CodeFile="WordViewer.aspx.vb" Inherits="Sales_WordViewer" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>



    <form id="form1" runat="server">
    <div>
    <div id="wordContainer" style="
    width:100%;
    height:600px;
    overflow:auto;
    border:1px solid #ccc;
    background:white;
    padding:20px;">
</div>

<script>
    function loadWordDoc(html) {
        document.getElementById("wordContainer").innerHTML = html;
    }
</script>


        <style>
.pt-Body {
    font-family: Calibri, Arial;
    font-size: 14px;
}

table {
    border-collapse: collapse;
}

td, th {
    border: 1px solid #ccc;
    padding: 5px;
}
</style>
    </div>
    </form>
</body>
</html>
