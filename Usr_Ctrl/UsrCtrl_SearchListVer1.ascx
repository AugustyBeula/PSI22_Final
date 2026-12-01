<%@ control language="VB" autoeventwireup="false" inherits="Usr_Ctrl_SearchListVer1, SearchList_deploy" %>
<script language ="javascript" src ="../js/ideavalidation.js"></script>
<script language ="javascript" src ="../js/SearchListVer1.js"></script>
 
<table border="0" cellpadding="0" cellspacing="0" width="50%" align=left>
<tr>
<td>
    <asp:TextBox ID="txtsearch" onkeydown="return   fntxtkeydown(event,this);"   style ="position:static;z-index :100" runat="server"   CssClass="txtbox" ToolTip="Enter search text"></asp:TextBox></td></tr>
<tr>
 
<td align="left">
<asp:ListBox runat="server" style="z-index:250;position:absolute" ID="lstitems" TabIndex="1" ToolTip="Select an item"  onblur="fnlstblur(this);"  onClick="ItemSelectedMouse(this);" onkeydown ="return ItemSelected(event,this)" onchange="ItemScroll(this);"  Rows="4" ></asp:ListBox>
<asp:HiddenField ID="id" runat="server"/>
    <asp:HiddenField ID="isel" runat="server" />
    <asp:HiddenField ID="service" runat="server" />
    <asp:HiddenField ID="webfn" runat="server" />
    <asp:HiddenField ID="deval" runat="server" />
        </td>
        
</tr>
<tr>
<asp:Label ID="lblmessage" runat="server"  style="z-index:2001;position:absolute"  ForeColor="Red"></asp:Label>

</tr>

</table> 