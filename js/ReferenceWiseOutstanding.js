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
var hidCusGroupLedger;
 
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
    
    usrctrlGroupLedger = document.getElementById(pageCtrlStr + "usrctrlCustomer_txtsearch");
    hidCusGroupLedger = document.getElementById(pageCtrlStr + "hidCusGroupLedger");
    hidCusGroupLedger.value = usrctrlGroupLedger.value;
    hidCurDate=document.getElementById(pageCtrlStr+"hidCurDate");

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

function cboLedgerGroup_Click()
{
  fnelement();
  hidLedgerID.value="";
  hidLedger.value = "";
//  usrctrlLedgerID.value="";
//  usrctrlLedger.value="";  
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
    var strErrMsg="";
    
    if (txtDate == null)
       return true;
    
     if (trimAll(txtDate.value)=="")
        strErrMsg  = strErrMsg + "Date \n";
        
        if(trimAll(hidCurDate.value)!="" && trimAll(txtDate.value)!="" ) 
                       if(fnCompareDt(txtDate.value,hidCurDate.value)==1)
                         strErrMsg+="Date should be Less than or Equal to Current Date\n";
                         else
                    {
                    var strErrdt=fnChkFinDate(txtDate.value," Date ");
                    if(strErrdt!="1")
                    strErrMsg +=strErrdt;
                    } 
                    
                     if (strErrMsg!="")
     {
      alert("Validation\n" + strErrMsg);
      return false;
     }
     return true;
    
//    if(fnCompareDt(txtDate.value,hidFinStartDate.value)==2 || fnCompareDt(txtDate.value,hidFinEndDate.value)==1)
//    {
//         alert("Date is Outside the Acceptable Range. Should be Between " + hidFinStartDate.value + " and " + hidFinEndDate.value);
//         return false;
//    }
//    
//    return true;
}

function fnexporttype()
{

var err="";
var cboEMode=document.getElementById(pageCtrlStr+"cboEMode").value;
var cboExport=document.getElementById(pageCtrlStr+"cboExport").value;
if ((cboEMode =="-1") && (cboExport =="-1"))
{
err="Select Export Mode And Export Type \n";
}
else if (cboEMode == "-1")
{
err="Select Export Mode \n";
}
else if (cboExport == "-1")
{
err="Select Export Type \n";
}
 if(err!="")
      {
        alert(err)
        return false
          }
        return true
          }    
 

