// JScript File
var masterctrl="IdeatecTransaction";
var contentholder="ContentPlaceHolder1";
var pageCtrlStr=masterctrl +"_" + contentholder+"_";

 var hidLedger;
 var hidLedgerID;
 var usrctrlLedger;
 var usrctrlLedgerID;
 var txtLedgerWebFNParam;
 var txtCusGroupLedgerWebFNParam;
 
 var hidAgainstLedger;
 var hidAgainstLedgerID;
 var usrctrlAgainstLedger;
 var usrctrlAgainstLedgerID;

 var hid_ButtunStatus;
 var txt_DtFrom;
 var txt_DtTo;
 var cboBook;
 var cboLedgerGroup;
 var cboAmount;
 var txtAmount;
 
function fnelement()
{
    hid_ButtunStatus=document.getElementById(pageCtrlStr+"hidButtunStatus");
    cboBook = document.getElementById(pageCtrlStr+"cboBook");
    cboLedgerGroup = document.getElementById(pageCtrlStr+"cboLedgerGroup");
    cboAmount = document.getElementById(pageCtrlStr+"cboAmount")
    txtAmount = document.getElementById(pageCtrlStr+"txtAmount");
    txt_DtFrom=document.getElementById(pageCtrlStr+"txtDateFrom");
    txt_DtTo=document.getElementById(pageCtrlStr+"txtDateTo");
    
    usrctrlLedger=document.getElementById(pageCtrlStr + "usrctrlLedger_txtsearch");
    usrctrlLedgerID=document.getElementById(pageCtrlStr + "usrctrlLedger_id");
    hidLedgerID=document.getElementById(pageCtrlStr + "hidLedgerID");
    hidLedger=document.getElementById(pageCtrlStr + "hidLedger");
   
    usrctrlAgainstLedger=document.getElementById(pageCtrlStr + "usrctrlAgainstLedger_txtsearch");
    usrctrlAgainstLedgerID=document.getElementById(pageCtrlStr + "usrctrlAgainstLedger_ID");
    hidAgainstLedgerID=document.getElementById(pageCtrlStr + "hidAgainstLedgerID");
    hidAgainstLedger=document.getElementById(pageCtrlStr + "hidAgainstLedger");
    
    usrctrlGroupLedger = document.getElementById(pageCtrlStr + "usrctrlCustomerGroup_txtsearch");
    usrctrlCusGroupLedgerID = document.getElementById(pageCtrlStr + "usrctrlCustomerGroup_id");
    hidCusGroupLedgerID = document.getElementById(pageCtrlStr + "hidCusGroupLedgerID");
    hidCusGroupLedger = document.getElementById(pageCtrlStr + "hidCusGroupLedger");
   
}

function buttonStatus(status)
{
 fnelement();
 hid_ButtunStatus.value=status;
}

function fnLedgerSelected()
{
  fnelement();
  hidLedgerID.value=usrctrlLedgerID.value;
  hidLedger.value = usrctrlLedger.value
}
function fnCusGroupLedgerSelected()
{
 
  fnelement();
  hidCusGroupLedgerID.value = usrctrlCusGroupLedgerID.value;
  hidCusGroupLedger.value = usrctrlGroupLedger.value; 
  lstbox_ledger.options.length=0;
}

function fnValidateLedger()
{
  fnelement();
  var txtLedgerWebFNParam;
  txtLedgerWebFNParam=document.getElementById(pageCtrlStr+"usrctrlLedger_webfnparam");
 
  if(cboBook.value!="-1" && trimAll(cboBook.value)!="")
      txtLedgerWebFNParam.value = "," + cboBook.value;
  else
      txtLedgerWebFNParam.value = ",0" ;
      
  return true;
}

function fnValidateCusGroupLedger()
{

  fnelement();
  var txtCusGroupLedgerWebFNParam;
  
  //txtCusGroupLedgerWebFNParam = document.getElementById(pageCtrlStr + "usrctrlCustomer_webfnparam");
//   if(cboBook.value!="-1" && trimAll(cboBook.value)!="")
//      txtCusGroupLedgerWebFNParam.value = "," + cboBook.value;
//  else
//      txtCusGroupLedgerWebFNParam.value = ",0" ;
      
  return true;
// fnelement();
//  
//  var txtCusGroupLedgerWebFNParam; 
//  var strParam;
//      txtCusGroupLedgerWebFNParam=document.getElementById(pageCtrlStr+"usrctrlAgainstLedger_webfnparam");
//      
//  if(cboBook.value!="-1" && trimAll(cboBook.value)!="")
//     strParam = "," + cboBook.value
//  else
//     strParam = ",0";
//      
//  if(hidLedgerID.value!="0" && trimAll(hidLedgerID.value)!="")
//    strParam += "," + hidLedgerID.value;
//  else
//    strParam += "," + "0";
//    
//  txtCusGroupLedgerWebFNParam.value = strParam;
}

function fnAgainstLedgerSelected()
{
  fnelement();
  hidAgainstLedgerID.value=usrctrlAgainstLedgerID.value;
  hidAgainstLedger.value = usrctrlAgainstLedger.value;
}

//function fnValidateLedger()
//{
//  fnelement();
//  var txtLedgerWebFNParam;
//  txtLedgerWebFNParam=document.getElementById(pageCtrlStr+"usrctrlLedger_webfnparam");
// 
//  if(cboBook.value!="-1" && trimAll(cboBook.value)!="")
//      txtLedgerWebFNParam.value = "," + cboBook.value;
//  else
//      txtLedgerWebFNParam.value = ",0" ;
//      
//  return true;
//}

function fnValidateAgainstLedger()
{
  fnelement();
  
  var txtAgainstLedgerWebFNParam; 
  var strParam;
      txtAgainstLedgerWebFNParam=document.getElementById(pageCtrlStr+"usrctrlAgainstLedger_webfnparam");
      
  if(cboLedgerGroup.value!="-1" && trimAll(cboLedgerGroup.value)!="")
     strParam = "," + cboLedgerGroup.value
  else
     strParam = ",0";
      
  if(hidLedgerID.value!="0" && trimAll(hidLedgerID.value)!="")
    strParam += "," + hidLedgerID.value;
  else
    strParam += "," + "0";
    
  txtAgainstLedgerWebFNParam.value = strParam;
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

function fnAgainstLedgerChanged()
{
  fnelement();
  if(trimAll(usrctrlAgainstLedger.value)=="")
  {
      hidAgainstLedger.value = usrctrlAgainstLedger.value;
  }
  if(trimAll(usrctrlAgainstLedgerID.value)=="" ||  trimAll(usrctrlAgainstLedgerID.value)=="0")
  {
    hidAgainstLedgerID.value="";
  }
}

function btnSearch_Click()
{
  var strErrMsg;
  var strErrdt;
  strErrMsg="";
    if(fnRestrictSplChars()==false)
            return false;
  fnelement();
     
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
  
  if (cboAmount.value !="-1")
  {
    if (trimAll(txtAmount.value)=="")
        strErrMsg +="Amount\n";
  }
  
  if (strErrMsg!="")
  {
    alert("Enter valid data for\n" + strErrMsg);
    return false;
  }
  buttonStatus(1);
  return true;
}

function CboAmount_Click()
{
  fnelement();
  if (cboAmount.value == "-1")
  {
    txtAmount.disabled = true;
    txtAmount.value="";
    //txtAmount.className=WithOutItemRate;
  }
  else
  {
    txtAmount.disabled = false;
  }
}

function cboBook_Click()
{
  fnelement();
  hidLedgerID.value="";
  hidLedger.value ="";
  usrctrlLedgerID.value="";
  usrctrlLedger.value="";
}

function cboLedgerGroup_Click()
{
  fnelement();
  hidAgainstLedgerID.value="";
  hidAgainstLedger.value = "";
  usrctrlAgainstLedgerID.value="";
  usrctrlAgainstLedger.value="";  
}

function fnFormatGrid()
{

}
function fnGeneral()
{

}
function btnSearchBLFinYear_Click()
{
  var strErrMsg;
  var strErrdt;
  strErrMsg="";
  fnelement();
     
   if (trimAll(txt_DtFrom.value)=="")
    strErrMsg  = strErrMsg + "From Date \n";

   if (trimAll(txt_DtFrom.value)=="")
    strErrMsg  = strErrMsg + "To Date \n";

   if(trimAll(txt_DtFrom.value)!="" && trimAll(txt_DtTo.value)!="" ) 
    if(fnCompareDt(txt_DtFrom.value,txt_DtTo.value)==1)
        strErrMsg+="From date should be less than or equal to To Date\n";
//    else
//    {
//        var strErrdt=fnChkFinDate(txt_DtFrom.value,"From");
//        if(strErrdt!="1")
//            strErrMsg += strErrdt; 
//            
//        var strErrdt=fnChkFinDate(txt_DtTo.value,"To");
//        if(strErrdt!="1")
//            strErrMsg +=strErrdt;
//    }
  
  if (cboAmount.value !="-1")
  {
    if (trimAll(txtAmount.value)=="")
        strErrMsg +="Amount\n";
  }
  
  if (strErrMsg!="")
  {
    alert("Enter valid data for\n" + strErrMsg);
    return false;
  }
  buttonStatus(1);
  return true;
}