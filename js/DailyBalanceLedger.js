// JScript File
var masterctrl="IdeatecTransaction";
var contentholder="ContentPlaceHolder1";
var pageCtrlStr=masterctrl +"_" + contentholder+"_";
 var hidLedger;
 var hidLedgerID;
 var hidFromDate;
 var hidToDate;
 
 var usrctrlLedger;
 var usrctrlLedgerID;
 var txtLedgerWebFNParam;
 
 var hid_ButtunStatus;
 var txt_DtFrom;
 var txt_DtTo;
 var cboLedgerGroup;
 var pnlFilter;
var chkFilter;

function fnelement()
{
    
    hid_ButtunStatus = document.getElementById(pageCtrlStr + "hidButtunStatus");
    hidFromDate =document.getElementById(pageCtrlStr+"hidFromDate");
    hidToDate =document.getElementById(pageCtrlStr+"hidToDate");  
    cboLedgerGroup = document.getElementById(pageCtrlStr + "cboLedgerGroup");
    txt_DtFrom = document.getElementById(pageCtrlStr + "txtDateFrom");
    txt_DtTo = document.getElementById(pageCtrlStr + "txtDateTo");
    usrctrlLedger = document.getElementById(pageCtrlStr + "usrctrlLedger_txtsearch");
    usrctrlLedgerID = document.getElementById(pageCtrlStr + "usrctrlLedger_id");
    hidLedgerID = document.getElementById(pageCtrlStr + "hidLedgerID");
    hidLedger = document.getElementById(pageCtrlStr + "hidLedger");
      
}

function buttonStatus(status)
{
 fnelement();
 hid_ButtunStatus.value=status;
 hidFromDate.value=txt_DtFrom.value;
 hidToDate.value=txt_DtTo.value;
 if (chkFilter.checked == false)
 {
   pnlFilter.style.display = "table-cell";
 }
 else
 {
   pnlFilter.style.display = "none"
   chkFilter.checked = false;
 }
}

function fnLedgerSelected()
{
  fnelement();
  hidLedgerID.value=usrctrlLedgerID.value;
  hidLedger.value = usrctrlLedger.value
}

function fnValidateLedger()
{
  fnelement();
  var txtLedgerWebFNParam;
  txtLedgerWebFNParam=document.getElementById(pageCtrlStr+"usrctrlLedger_webfnparam");
 
  if(cboLedgerGroup.value!="-1" && trimAll(cboLedgerGroup.value)!="")
      txtLedgerWebFNParam.value = "," + cboLedgerGroup.value;
  else
      txtLedgerWebFNParam.value = ",0" ;
      
  return true;
}


function fnLedgerChanged()
{
  fnelement();

  if(trimAll(usrctrlLedger.value)=="")
  {
      hidLedger.value = usrctrlLedger.value;
  }
  if(trimAll(usrctrlLedgerID.value)=="" ||  trimAll(usrctrlLedgerID.value)=="0")
  {
    hidLedgerID.value="";
  }
}

function btnSearch_Click()
{
  var strErrMsg;
  var strErrdt;
  strErrMsg="";
  fnelement();
  hidFromDate.value=txt_DtFrom.value;
  hidToDate.value=txt_DtTo.value;
     
   if (trimAll(txt_DtFrom.value)=="")
    strErrMsg  = strErrMsg + "From Date \n";

   if (trimAll(txt_DtFrom.value)=="")
    strErrMsg  = strErrMsg + "To Date \n";

   if(trimAll(txt_DtFrom.value)!="" && trimAll(txt_DtTo.value)!="" ) 
    if(fnCompareDt(txt_DtFrom.value,txt_DtTo.value)==1)
        strErrMsg+="From date should be less than or equal to To Date\n";
    else
    {
        var strErrdt=fnChkFinDate(txt_DtFrom.value,"From");
        if(strErrdt!="1")
            strErrMsg += strErrdt; 
            
        var strErrdt=fnChkFinDate(txt_DtTo.value,"To");
        if(strErrdt!="1")
            strErrMsg +=strErrdt;
    }
    if (hidLedgerID.value=="")
        strErrMsg +="Select the Valid Ledger" 
    
      
  if (strErrMsg!="")
  {
    alert("Enter valid data for\n" + strErrMsg);
    return false;
  }
  buttonStatus(1);
  return true;
}



 function fnFilter()
{
     
     pnlFilter = document.getElementById(pageCtrlStr + "pnlFilter");
     chkFilter = document.getElementById(pageCtrlStr + "chkfilter");
 
  if (chkFilter.checked == true)
  {
  pnlFilter.style.display = "table-cell"
  }
  else
  {
   pnlFilter.style.display = "none"
  }

  }

function cboLedgerGroup_Click()
{
  fnelement();
}

function fnFormatGrid()
{

}
function fnGeneral()
{

}

