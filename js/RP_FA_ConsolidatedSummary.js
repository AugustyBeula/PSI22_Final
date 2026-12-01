// JScript File
var transactionctrl="IdeatecTransaction";
var contentholder="ContentPlaceHolder1";
var ctrlstr=transactionctrl +"_" + contentholder+"_";
var strerrmsg;

var hidFinStartDate;
var hidFinEndDate;
var txtDateFrom;     
var txtDateTo;
var cboLedgerTypes;
var cboBranch;
var chkHideZeroValues;
var ChkBranchwise;
var chkTradingPnL;
var divChkBranch;
var divChkTrading;

function fnElements()
{
    hidFinStartDate = document.getElementById(ctrlstr+"hidFinStartDate");
    hidFinEndDate = document.getElementById(ctrlstr+"hidFinEndDate");
    txtDateFrom = document.getElementById(ctrlstr+"txtDateFrom");     
    txtDateTo = document.getElementById(ctrlstr+"txtDateTo");
    cboLedgerTypes = document.getElementById(ctrlstr+"cboLedgerTypes");
    cboBranch = document.getElementById(ctrlstr+"cboBranch");
    chkHideZeroValues = document.getElementById(ctrlstr+"chkHideZeroValues");
    ChkBranchwise = document.getElementById(pageCtrlStr+"ChkBranchwise");
    chkTradingPnL = document.getElementById(pageCtrlStr+"chkTradingPnL");
    divChkBranch = document.getElementById(pageCtrlStr+"divChkBranch");
    divChkTrading = document.getElementById(pageCtrlStr+"divChkTrading");
}

function fnValidate()
{
    fnElements();
    
//    if(trimAll(txtDateFrom.value)=="") 
//    {
//        alert("From Date should not be empty.");
//        txtDateFrom.focus();
//        return false;
//    }
//    else if(trimAll(txtDateTo.value)=="") 
//    {
//        alert("To Date should not be empty.");
//        txtDateTo.focus();
//        return false;
//    }
    if(fnCompareDt(txtDateFrom.value,hidFinStartDate.value)==2 || fnCompareDt(txtDateFrom.value,hidFinEndDate.value)==1)
    {
         alert("From Date is Outside the Acceptable Range. Should be Between " + hidFinStartDate.value + " and " + hidFinEndDate.value);
         return false;
    }
    else if(fnCompareDt(txtDateTo.value,hidFinStartDate.value)==2 || fnCompareDt(txtDateTo.value,hidFinEndDate.value)==1)
    {
         alert("To Date is Outside the Acceptable Range. Should be Between " + hidFinStartDate.value + " and " + hidFinEndDate.value);
         return false;
    }
    else if(fnCompareDt(txtDateFrom.value,txtDateTo.value)==1)
    {
         alert("From Date should be Less than To Date\n");
         return false;
    }
    
    return true;
}

function fnClear()
{
    fnElements();
    
    txtDateFrom.value = "";
    txtDateTo.value = "";
    cboLedgerTypes.value = "-1";
    cboBranch.value = "-1";
    chkHideZeroValues.checked=false;
    
    postBackHiddenField(ctrlstr+"hidClearReportViewer");
    
    return false;
}

function fnChkBranchwiseChanged()
{
   fnElements();
   
   if(ChkBranchwise.checked)
    {
        cboBranch.value = -1;
        cboBranch.disabled = true;
        chkTradingPnL.checked =false;
        divChkTrading.disabled = true;
    }
    else
    {
        cboBranch.disabled = false;
        divChkTrading.disabled = false;
    }
}

function fnChkTradingChanged()
{
   fnElements();
   
   if(chkTradingPnL.checked)
    {
        //cboBranch.disabled = false;
        ChkBranchwise.checked = false;
        divChkBranch.disabled = true;
    }
    else
    {
        divChkBranch.disabled = false;
    }
}




function btnSearchBLFinYear_Click()
{

  var strErrMsg;
  var strErrdt;
  strErrMsg="";
    fnElements();
     
   
if(trimAll(txtDateFrom.value)!="" && trimAll(txtDateTo.value)!="" ) 
    if(fnCompareDt(txtDateFrom.value,txtDateTo.value)==1)
      {
        strErrMsg+="From date should be less than or equal to To Date\n";
      }  
        
    
  if (strErrMsg!="")
  {
    alert("Enter valid data for\n" + strErrMsg);
    return false;
  }
  return true;
}