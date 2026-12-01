 var masterctrl="IdeatecTransaction";
  var contentholder="ContentPlaceHolder1";
  var pageCtrlBaseStr=masterctrl +"_" + contentholder+"_"  ;
  var ctrlBasestr=masterctrl +"_" + contentholder+"_"  ;
  
  var usrctrlExe;
  var usrctrlExec_Id;
  var txt_Param;
  var cboBranch;
  var hidExecutiveID;
  var hidExecutiveName;
  

function fnFormatGrid()
{
}

function fnGeneral()
{
}

          
function fnElements()
{    
  usrctrlExec=document.getElementById(pageCtrlBaseStr+"usrctrlExecutive_txtsearch");
  usrctrlExec_Id=document.getElementById(pageCtrlBaseStr+"usrctrlExecutive_id");
  txt_Param=document.getElementById(pageCtrlBaseStr+"usrctrlExecutive_webfnparam");
  cboBranch=document.getElementById(pageCtrlBaseStr+"cboBranch");
  hidExecutiveID=document.getElementById(pageCtrlBaseStr+"hidExecutiveID");
  hidExecutiveName=document.getElementById(pageCtrlBaseStr+"hidExecutiveName");
}

function fnBranchingExecutiveSearch()
 {
   fnElements();
    if (cboBranch.value=="-1")
    {
        txt_Param.value=",'"+"0'";
    }
    else
    {
       txt_Param.value=",'" +cboBranch.value + "'"; 
    }
 }
 
 function fnSelectItem()
 {
   fnElements()
   if(usrctrlExec_Id.value=="")
    {
      alert("Executive Name");
      return false;
    } 
   else
    {
      hidExecutiveID.value=usrctrlExec_Id.value;
      hidExecutiveName.value=usrctrlExec.value;
      return true;
    } 
 }

