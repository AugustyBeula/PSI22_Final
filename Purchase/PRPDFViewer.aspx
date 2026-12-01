<%@ Page Language="VB" AutoEventWireup="false" CodeFile="PRPDFViewer.aspx.vb" Inherits="Purchase_POPDFViewer" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>PDFViewer</title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <table align="center">
                <tr>
                    <td>
                        <iframe id="pdfPreview" width="1500px" height="1000px"></iframe>

                    </td>
                </tr>
            </table>
        </div>
    </form>
</body>
</html>
