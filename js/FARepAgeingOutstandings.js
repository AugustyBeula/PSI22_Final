// JScript File
var masterctrl="IdeatecTransaction";
var contentholder="ContentPlaceHolder1";
var pageCtrlStr=masterctrl +"_" + contentholder+"_";

var hidLedger;
var hidLedgerID;
var usrctrlLedger;
var usrctrlLedgerID;
var txtLedgerWebFNParam;
var hidFinStartDate;
var hidFinEndDate;
 
var txtDate;
var cboLedgerGroup;
 
function fnelement()
{
    cboLedgerGroup = document.getElementById(pageCtrlStr+"cboLedgerGroup");
    txtDate = document.getElementById(pageCtrlStr+"txtDate");
    
    hidFinStartDate = document.getElementById(pageCtrlStr+"hidFinStartDate");
    hidFinEndDate = document.getElementById(pageCtrlStr+"hidFinEndDate");
    
    usrctrlLedger=document.getElementById(pageCtrlStr + "usrctrlLedger_txtsearch");
    usrctrlLedgerID=document.getElementById(pageCtrlStr + "usrctrlLedger_id");
    hidLedgerID=document.getElementById(pageCtrlStr + "hidLedgerID");
    hidLedger=document.getElementById(pageCtrlStr + "hidLedger");
    
    usrctrlGroupLedger = document.getElementById(pageCtrlStr + "usrctrlCustomerGroup_txtsearch");
    usrctrlCusGroupLedgerID = document.getElementById(pageCtrlStr + "usrctrlCustomerGroup_id");
    hidCusGroupLedgerID = document.getElementById(pageCtrlStr + "hidCusGroupLedgerID");
    hidCusGroupLedger = document.getElementById(pageCtrlStr + "hidCusGroupLedger");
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
      
   txtLedgerWebFNParam.value += ",0" ;
        
  return true;
}

function fnCusGroupLedgerSelected()
{
 
  fnelement();
  hidCusGroupLedgerID.value = usrctrlCusGroupLedgerID.value;
  hidCusGroupLedger.value = usrctrlGroupLedger.value; 
  lstbox_ledger.options.length=0;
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

function cboLedgerGroup_Click()
{
  fnelement();
  hidLedgerID.value="";
  hidLedger.value = "";
  usrctrlLedgerID.value="";
  usrctrlLedger.value="";  
}

function fnFormatGrid()
{

}
function fnGeneral()
{

}

function fnValidate()
{
    fnelement();
    
    if(fnCompareDt(txtDate.value,hidFinStartDate.value)==2 || fnCompareDt(txtDate.value,hidFinEndDate.value)==1)
    {
         alert("Date is Outside the Acceptable Range. Should be Between " + hidFinStartDate.value + " and " + hidFinEndDate.value);
         return false;
    }
    
    return true;
}