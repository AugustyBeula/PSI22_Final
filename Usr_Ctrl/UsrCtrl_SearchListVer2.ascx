<%@ control language="VB" autoeventwireup="false" inherits="Usr_Ctrl_SearchListVer2, Searchlist_deploy" %>
<script language ="javascript" src ="../js/SearchListVer2.js?v=1.2"></script>
<script>

</script>
   <link href="../css/stylz.css" rel="stylesheet" type="text/css" />
 <div>
<table border="0" cellpadding="0" cellspacing="0" align="left" style="position :static">
<tr>
<td align=left>
    <asp:TextBox ID="txtsearch" onchange="fntxtchange(this);" style="position :static ;z-index:100" onkeydown="return   fntxtkeydown(event,this);"  runat="server"   CssClass="txtbox" ToolTip="Enter search text" AutoCompleteType="Disabled"></asp:TextBox></td></tr>
<tr>
 
<td align="left">
<div  style="z-index:249;position:absolute;">
<asp:ListBox runat="server"  style="z-index:250;" CssClass =list_box ID="lstitems" TabIndex="1" ToolTip="Select an item"  onblur="fnlstblur(this);"  onClick="ItemSelectedMouse(this);" onkeydown ="return ItemSelected(event,this)" onchange="ItemScroll(this);"  Rows="4" ></asp:ListBox>
<asp:HiddenField ID="id" runat="server"/>
    <asp:HiddenField ID="isel" runat="server" />
    <asp:HiddenField ID="iscr" runat="server" />
    <asp:HiddenField ID="service" runat="server" />
    <asp:HiddenField ID="webfn" runat="server" />
    <asp:HiddenField ID="deval" runat="server" />
    <asp:HiddenField ID="webfnparam" runat="server" />
    <asp:HiddenField ID="validate" runat="server" />
     <asp:HiddenField ID="txtchange" runat="server" />
       </div>
        </td>
        
</tr>
<tr>
<asp:Label ID="lblmessage" runat="server" style="z-index:201;position:absolute" ForeColor="Red"></asp:Label>

</tr>

</table>
</div>

