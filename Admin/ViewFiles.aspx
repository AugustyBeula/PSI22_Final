<%@ Page Language="VB" AutoEventWireup="false" CodeFile="ViewFiles.aspx.vb" Inherits="Admin_ViewFiles" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Unuploaded Files</title>
     <script language='javascript' src="../js/ViewFiles.js?v=1" type="text/javascript"></script>
</head>
<body >
    <script type="text/javascript">
        function toggleSelectAll(source) {
            var checkboxes = document.querySelectorAll('[id*="chkSelect"]');
            for (var i = 0; i < checkboxes.length; i++) {
                checkboxes[i].checked = source.checked;
            }
        }

        window.onunload = refreshParent;
        function refreshParent() {
            window.opener.fnImageAssign();
        }
        </script>
        <style>

        body {
            /* Gradient background */
            background: linear-gradient(135deg, #F5F7FA 0%, #E4EAF1 100%);
            font-family: Arial, sans-serif;
            margin: 0;
            padding: 0;
        }

        .lbltitle {
            color: #2723eb;        /* Heading color */
            
            font-family:sans-serif,Arial;
            font-style:italic;
            font-weight:500;
            font-size:larger;
            
        }

        .card {
              background-color:  #c6d8f5; /* Card color */
              box-shadow: 0 4px 8px rgba(0,0,0,0.08);
              border-radius: 10px;
              padding: 20px;
              margin: 20px;
            display:inline-block;
         align-self:center;
            margin:5px; 
            text-align:center; 
            width:250px; 
            vertical-align:top;
        }
        .card:hover{
             background-color:#0094ff;
        }

        .btn{
             background-color: #3B82F6;
            color: #FFFFFF;
            border: none;
            padding: 10px 20px;
            border-radius: 5px;
            cursor: pointer;
            transition: background-color 0.3s;
            margin:20px;
        }
        .btn:hover{
             background-color: #2563EB;
        }
       
        .lbl{
            background-color: #b8cff5;
            border: none;
            padding: 10px 20px;
            border-radius: 5px;
            cursor: pointer;
            transition: background-color 0.3s;
            margin:20px;
        }
     
</style>
    <style>
#toast.show {
    display: block;
    animation: fadein 0.5s, fadeout 0.5s 2.5s; /* fade in then out */
}

@keyframes fadein {
    from {opacity: 0;}
    to {opacity: 1;}
}

@keyframes fadeout {
    from {opacity: 1;}
    to {opacity: 0;}
}
</style>

    <script type="text/javascript">

      
</script>



    <form id="form1" runat="server" align="center">
    <%-- <asp:Repeater ID="RptFiles" runat="server">
            <ItemTemplate>
                <div style="display:inline-block; margin:10px; text-align:center;">
                    <a href='<%# "../FileHandler.ashx?id=" & Eval("FileID")%>' target="_blank">
                   
                                    <iframe src='<%# "../FileHandler.ashx?id=" & Eval("FileID")%>'
                    width="400" height="300"
                    style="border:1px solid #ccc;"></iframe>

                    </a>


                    <br />
                    <a href='<%# "../FileHandler.ashx?id=" & Eval("FileID") %>' target="_blank">
                        <%# Eval("FileName") %>
                    </a>
                </div>
            </ItemTemplate>
        </asp:Repeater>--%>
        <br />
        <asp:Panel runat ="server" ID="pnlrpt" >
               <div align="center" style="background-color:#c6d8f5; text-align:center;border-radius:5px;padding: 10px 20px; width:60%; margin-left:15%;">
            <dx:ASPxLabel ID="lbltitle"  CssClass="lbltitle" runat="server"></dx:ASPxLabel>
                  
        </div>
            <div id="toast" style="display:none; position:fixed; bottom:20px; right:20px; 
    background-color:#333; color:white; padding:15px 25px; border-radius:5px; 
    font-family:Segoe UI; z-index:9999;">
</div>
           
            <br />
               <asp:Repeater ID="RptFiles" runat="server" >
           
    <HeaderTemplate>
        <div style="padding:10px" >
            <asp:CheckBox ID="chkAll" runat="server" Text="Select All" class="btn"  OnClick="toggleSelectAll(this)" />
        </div>
    </HeaderTemplate>
                  
    <ItemTemplate>
        <div class="card">
            <!-- File checkbox -->
            <asp:CheckBox ID="chkSelect" runat="server" />
               <asp:HiddenField ID="hdnFileID" runat="server" Value='<%# Eval("FileID") %>' />
            
            <!-- Preview in iframe -->
            <iframe src='<%# "../FileHandler.ashx?id=" & Eval("FileID")%>'
                    width="220" height="160" style="border:1px solid #ccc;"></iframe>
           
             <!-- Expand/Collapse toggle -->
      <%--  <span class="toggleBtn" style="cursor:pointer; font-weight:bold; font-size:14px;" onclick="toggleDetails(this)">
            ▶
        </span>--%>
            <!-- File name -->
            <br />
           <%-- <a href='<%# "../FileHandler.ashx?id=" & Eval("FileID")%>' target="_blank">
                <%# Eval("FileName") %>
              
            </a>--%>
             <strong><%# Eval("FileName") %></strong><br />
                <button type="button" class="btn" onclick="expandFile('<%# Eval("FileID") %>', '<%# Eval("FileName") %>')">
                    Expand
                </button>
              <asp:HiddenField ID="hidFileName" runat="server" Value='<%# Eval("FileName") %>' />
              <asp:HiddenField ID="hidhash" runat="server" Value='<%# Eval("FileHash")%>' />
             <asp:HiddenField ID="hidfilecontent" runat="server" Value='<%# Convert.ToBase64String(CType(Eval("FileContent"), Byte())) %>'
 />
        </div>
    </ItemTemplate>
</asp:Repeater>
            <br />
<asp:Button ID="btnUploadSelected" runat="server" Text="Upload Selected" class="btn" OnClick="btnUploadSelected_Click" />


          <br />
           
                     <asp:Label ID="LblMessage" runat="server" CssClass="hiddencol" ForeColor="Red"></asp:Label>
             <br />
        </asp:Panel>
     
     <asp:panel runat="server" ID="pnlexp">

        <!-- Expanded View -->

    <h3 id="expandedTitle"></h3>
      <iframe id="expandedIframe" width="600" height="400" style="border:1px solid #444;"></iframe><br /><br />
 <%-- <iframe src='<%# "../FileHandler.ashx?id=" & Eval("FileID")%>'
                    width="600" height="400" style="border:1px solid #ccc;"></iframe>--%>
    <button type="button" class="btn" onclick="collapseFile()">Collapse</button>

</asp:panel>

    </form>
</body>
</html>
