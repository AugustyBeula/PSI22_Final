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
var ChkDetailed;
var chkTradingPnL;
var divChkBranch;
var divChkTrading;
var hidCurrDt;

function fnElements()
{
    hidFinStartDate = document.getElementById(ctrlstr+"hidFinStartDate");
    hidFinEndDate = document.getElementById(ctrlstr+"hidFinEndDate");
    txtDateFrom = document.getElementById(ctrlstr+"txtDateFrom");     
    txtDateTo = document.getElementById(ctrlstr+"txtDateTo");
    //cboLedgerTypes = document.getElementById(ctrlstr+"cboLedgerTypes");
   // cboBranch = document.getElementById(ctrlstr+"cboBranch");
    chkHideZeroValues = document.getElementById(ctrlstr+"chkHideZeroValues");
    ChkDetailed = document.getElementById(pageCtrlStr+"ChkDetailed");
   // chkTradingPnL = document.getElementById(pageCtrlStr+"chkTradingPnL");
    //divChkBranch = document.getElementById(pageCtrlStr+"divChkBranch");
    //divChkTrading = document.getElementById(pageCtrlStr+"divChkTrading");
      hidCurrDt=document.getElementById(pageCtrlStr+"hidCurrDt");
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
//     else if(fnCompareDt(txtDateFrom.value,hidCurrDt.value)==1)
//       {
//        alert("From Date should be <=  Current Date\n");
//       }
//       else if(fnCompareDt(txtDateTo.value,hidCurrDt.value)==1)
//       {
//         alert(" ToDate should be <= Current Date\n");
//       }
//    
    return true;
}

function fnClear()
{
    fnElements();
    
    txtDateFrom.value = hidFinStartDate.value;
    txtDateTo.value = hidFinEndDate.value;
    //cboLedgerTypes.value = "-1";
   // cboBranch.value = "-1";
    chkHideZeroValues.checked=false;
    ChkDetailed.checked = false;
   // postBackHiddenField(ctrlstr+"hidClearReportViewer");
    
    return false;
}

//function fnChkBranchwiseChanged()
//{
//   fnElements();
//   
//   if(ChkBranchwise.checked)
//    {
//        cboBranch.value = -1;
//        cboBranch.disabled = true;
//        chkTradingPnL.checked =false;
//        divChkTrading.disabled = true;
//    }
//    else
//    {
//        cboBranch.disabled = false;
//        divChkTrading.disabled = false;
//    }
//}

//function fnChkTradingChanged()
//{
//   fnElements();
//   
//   if(chkTradingPnL.checked)
//    {
//        //cboBranch.disabled = false;
//        ChkBranchwise.checked = false;
//        divChkBranch.disabled = true;
//    }
//    else
//    {
//        divChkBranch.disabled = false;
//    }
//}