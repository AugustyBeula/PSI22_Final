// JScript File
var masterctrl="IdeatecTransaction";
var contentholder="ContentPlaceHolder1";
var pageCtrlBaseStr=masterctrl +"_" + contentholder+"_";

var txtInvDtFrom;
var txtInvDtTo;
var txtCollDtFrom;
var txtCollDtTo;
var cboCollDays;
var txtCollDays;
var uclExecutive;
var uclExecutiveID;
var hidExecutive;
var hidExecutiveID;
var cboBranch;


function RequestHandlerload()
{
}

function fnGeneral()
{
}
function fnElements()
{
    txtInvDtFrom=document.getElementById(pageCtrlBaseStr+"txtInvDtFrom");
    txtInvDtTo=document.getElementById(pageCtrlBaseStr+"txtInvDtTo");
    txtCollDtFrom=document.getElementById(pageCtrlBaseStr+"txtCollDtFrom");
    txtCollDtTo=document.getElementById(pageCtrlBaseStr+"txtCollDtTo");
    cboCollDays=document.getElementById(pageCtrlBaseStr+"cboCollDays");
    txtCollDays=document.getElementById(pageCtrlBaseStr+"txtCollDays");
    
    uclExecutive=document.getElementById(pageCtrlBaseStr+"uclExecutive_txtsearch");
    uclExecutiveID=document.getElementById(pageCtrlBaseStr+"uclExecutive_id");
    hidExecutive=document.getElementById(pageCtrlBaseStr+"hidExecutive");
    hidExecutiveID=document.getElementById(pageCtrlBaseStr+"hidExecutiveID");
    
    cboBranch=document.getElementById(pageCtrlBaseStr+"cboBranch");
}
function fnSelectExeDet()
{
    fnElements();
    hidExecutiveID.value = uclExecutiveID.value;
    hidExecutive.value = uclExecutive.value;
}
function fnClearExecutive()
{
    fnElements();
    hidExecutiveID.value ="";
    hidExecutive.value = "";
}
function fnvalidate()
{
    fnElements();
    var strErrMsg="";
    if(trimAll(txtInvDtFrom.value)=="" & trimAll(txtInvDtTo.value)=="" & trimAll(txtCollDtFrom.value)=="" & trimAll(txtCollDtTo.value)=="")
      strErrMsg+="Either Invoice Date or Collection Date\n";
    if(trimAll(txtInvDtFrom.value)=="" & trimAll(txtInvDtTo.value)!="")
      strErrMsg+="Invoice From\n";  
    if(trimAll(txtInvDtFrom.value)!="" & trimAll(txtInvDtTo.value)=="")
      strErrMsg+="Invoice To\n";
    if(trimAll(txtCollDtFrom.value)=="" & trimAll(txtCollDtTo.value)!="")  
      strErrMsg+="Collection From\n";  
    if(trimAll(txtCollDtFrom.value)!="" & trimAll(txtCollDtTo.value)=="")  
      strErrMsg+="Collection To\n";
    if(trimAll(txtInvDtFrom.value)!="" & trimAll(txtInvDtTo.value)!="")  
      {
       if(fnCompareDt(txtInvDtFrom.value,txtInvDtTo.value)==1)
            strErrMsg += "Invoice To Date should be Greater than or Equal to Invoice From Date\n";           
      }
    if(trimAll(txtCollDtFrom.value)!="" & trimAll(txtCollDtTo.value)!="")
      {
      if(fnCompareDt(txtCollDtFrom.value,txtCollDtTo.value)==1)
        strErrMsg += "Collection To Date should be Greater than or Equal to Collection From Date\n";
      }
      
if(strErrMsg!="")
    {
    alert("Enter Valid Data For :\n"+strErrMsg);
    return false;
    }

    return true;        
     
}

function fnClear()
    {
    fnElements();
    txtInvDtFrom.value="";
    txtInvDtTo.value="";
    txtCollDtFrom.value="";
    txtCollDtTo.value="";
    cboCollDays.value="-1";
    txtCollDays.value="";
    hidExecutive.value="";
    hidExecutiveID.value="";
    uclExecutive.value="";
    uclExecutiveID.value="";
    cboBranch.value="-1";
    postBackHiddenField(pageCtrlBaseStr+"hidClear");
    }


