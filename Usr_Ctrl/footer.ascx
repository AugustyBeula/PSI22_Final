<%@ Control Language="VB" AutoEventWireup="false" CodeFile="footer.ascx.vb" Inherits="Masters_Ctrl_footer" %>
<%@ Register Src="../Usr_Ctrl/FocusColoring.ascx" TagName="FocusColoring" TagPrefix="uc1" %>
<table width="100%" border="0" cellspacing="0" cellpadding="0">
  <tr>
    <td height="1" colspan="3" bgcolor="#3C7FAF"> </td>
  </tr>
  <tr>
    <td width="20%"><img src="../images/logo.png" alt="" height="52" style="width:auto" /></td>
    <td width="52%" class="copyrht" align="center" valign="middle">Copyright @ 2007 <asp:Label id="lblcomp" runat="server"></asp:Label>. All Rights Reserved </td>
    <td width="28%" class="copyrht1" valign="middle" align="right">Powered By Ideatec Softwares (India) Pvt. Ltd.,</td>
  </tr>
    <tr><td colspan =3></td></tr>
   <tr>
  <td style="color:#FFFFFF" colspan="3" visible=false><a href=http://www.milonic.com/ style="font-size:1px;cursor:default;color:#FFFFFF">DHTML Menu By Milonic JavaScript</a> </td>
  </tr>
    <tr>
        <td style="width: 100px; height: 13px;" colspan =3>
            <asp:HiddenField ID="hidStartDt" runat="server" />
        </td>
        <td style="width: 100px; height: 13px;" colspan =3>
            <asp:HiddenField ID="hidEndDt" runat="server" />
        </td>
    </tr>
</table>
<script language =javascript type ="text/javascript">
function fnChkFinDate(StrDt,StrMsg)
{
var hidstdt =document.getElementById('<%=me.clientId%>'  +"_hidStartDt");
var hidenddt =document.getElementById('<%=me.clientId%>' +"_hidEndDt");
 //if(trimAll(hidstdt.value)!="" && trimAll(hidenddt.value)!="") 
     if((fnCompareDt(StrDt,hidstdt.value)!=1  && fnCompareDt(StrDt,hidstdt.value)!=0  ) || (  fnCompareDt(StrDt,hidenddt.value)!=2 && fnCompareDt(StrDt,hidenddt.value)!=0))
            return StrMsg + " Date should be with in Financial Year  (" +  hidstdt.value + " - "  + hidenddt.value + ") \n";
    else
    return "1";

}
</script>
