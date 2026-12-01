// JScript File
var transactionctrl="IdeatecTransaction";
var contentholder="ContentPlaceHolder1";
var ctrlstr=transactionctrl +"_" + contentholder+"_";
var strerrmsg;

var hidFinStartDate;
var hidFinEndDate;
var txtDateFrom;     
//var txtDateTo;
var cboBranch;
var chkHideZeroValues;
var chkBranchWise;
var hidCusGroupLedger;
//var hidCusGroupLedgerID;

function fnElements()
{
    hidFinStartDate = document.getElementById(ctrlstr+"hidFinStartDate");
    hidFinEndDate = document.getElementById(ctrlstr+"hidFinEndDate");
    txtDateFrom = document.getElementById(ctrlstr+"txtDateFrom");     
    txtDateTo = document.getElementById(ctrlstr+"txtDateTo");
    cboLedgerTypes = document.getElementById(ctrlstr+"cboLedgerTypes");
    cboBranch = document.getElementById(ctrlstr+"cboBranch");
    chkHideZeroValues = document.getElementById(ctrlstr+"chkHideZeroValues");
    chkBranchWise = document.getElementById(ctrlstr+"chkBranchWise");

   usrctrlGroupLedger = document.getElementById(pageCtrlStr + "usrctrlCustomer_txtsearch");
   hidCusGroupLedger = document.getElementById(pageCtrlStr + "hidCusGroupLedger");
   hidCusGroupLedger.value = usrctrlGroupLedger.value; 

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
         alert("Date is Outside the Acceptable Range. Should be Between " + hidFinStartDate.value + " and " + hidFinEndDate.value);
         
         return false;
    }
//    else 
//    if(fnCompareDt(txtDateTo.value,hidFinStartDate.value)==2 || fnCompareDt(txtDateTo.value,hidFinEndDate.value)==1)
//    {
//         alert("To Date is Outside the Acceptable Range. Should be Between " + hidFinStartDate.value + " and " + hidFinEndDate.value);
//         return false;
//    }
////    else 
//    if(fnCompareDt(txtDateFrom.value,txtDateTo.value)==1)
//    {
//         alert("From Date should be Less than To Date\n");
//         return false;
//    }
    
    return true;
}


function fnChkBranchwiseChanged()
{
    fnElements();
    
    if(chkBranchWise.checked)
    {
        cboBranch.value = -1;
        cboBranch.disabled = true;
    }
    else
        cboBranch.disabled = false;
}
