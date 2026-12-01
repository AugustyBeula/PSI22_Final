<%@ Control Language="VB" AutoEventWireup="false" CodeFile="job_tab.ascx.vb" Inherits="Usr_Ctrl_job_tab" %>
<html>
<head>
<title>Jobs</title>
</head>
<script type="text/JavaScript">
<!--
function MM_swapImgRestore() { //v3.0
  var i,x,a=document.MM_sr; for(i=0;a&&i<a.length&&(x=a[i])&&x.oSrc;i++) x.src=x.oSrc;
}


function MM_preloadImages() { //v3.0
  var d=document; if(d.images){ if(!d.MM_p) d.MM_p=new Array();
    var i,j=d.MM_p.length,a=MM_preloadImages.arguments; for(i=0; i<a.length; i++)
    if (a[i].indexOf("#")!=0){ d.MM_p[j]=new Image; d.MM_p[j++].src=a[i];}}
}

function MM_findObj(n, d) { //v4.01
  var p,i,x;  if(!d) d=document; if((p=n.indexOf("?"))>0&&parent.frames.length) {
    d=parent.frames[n.substring(p+1)].document; n=n.substring(0,p);}
  if(!(x=d[n])&&d.all) x=d.all[n]; for (i=0;!x&&i<d.forms.length;i++) x=d.forms[i][n];
  for(i=0;!x&&d.layers&&i<d.layers.length;i++) x=MM_findObj(n,d.layers[i].document);
  if(!x && d.getElementById) x=d.getElementById(n); return x;
}

function MM_swapImage() { //v3.0
  var i,j=0,x,a=MM_swapImage.arguments; document.MM_sr=new Array; for(i=0;i<(a.length-2);i+=3)
   if ((x=MM_findObj(a[i]))!=null){document.MM_sr[j++]=x; if(!x.oSrc) x.oSrc=x.src; x.src=a[i+2];}
}
//-->
</script>
<body  onLoad="MM_preloadImages('images/topmnu_ovr_01.jpg','images/topmnu_ovr_02.jpg','images/topmnu_ovr_03.jpg')">
<table width="290" border="0" cellspacing="0" cellpadding="0">
          <tr>
            <td valign ="top" onMouseOut="MM_swapImgRestore()" onMouseOver="MM_swapImage('Image5','','../images/topmnu_ovr_01.jpg',1 )" ><img src="../images/topmnu_nor_01.jpg" name="Image5" width="95" height="23" border="0" id="Image5"  onClick ="fnClick(1)"/></td>
            <td valign ="top" onMouseOut="MM_swapImgRestore()" onMouseOver="MM_swapImage('Image6','','../images/topmnu_ovr_02.jpg',1)" ><img src="../images/topmnu_nor_02.jpg" name="Image6" width="97" height="23" border="0" id="imgAllocation" runat="server" onclick ="fnClick(2)" /></td>
            <td valign ="top" onMouseOut="MM_swapImgRestore()" onMouseOver="MM_swapImage('Image7','','../images/topmnu_ovr_03.jpg',1)" ><img src="../images/topmnu_nor_03.jpg" name="Image7" width="95" height="23" border="0" id="imgAnalysis" runat="server" onclick ="fnClick(3)" /> </td>
          </tr>
        </table>
      </body>
</html>
