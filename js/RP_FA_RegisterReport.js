// JScript File
var transactionctrl="IdeatecTransaction";
var contentholder="ContentPlaceHolder1";
var ctrlstr=transactionctrl +"_" + contentholder+"_";
var strerrmsg;

var hidFinStartDate;
var hidFinEndDate;
var txtDateFrom;     
var txtDateTo;
var cboVoucherTypes;
var cboReportType;
var cboCashBalancing;
var cboBranch;

function fnElements()
{
    hidFinStartDate = document.getElementById(ctrlstr+"hidFinStartDate");
    hidFinEndDate = document.getElementById(ctrlstr+"hidFinEndDate");
    txtDateFrom = document.getElementById(ctrlstr+"txtDateFrom");     
    txtDateTo = document.getElementById(ctrlstr+"txtDateTo");
    cboVoucherTypes = document.getElementById(ctrlstr+"cboVoucherTypes");
    cboReportType = document.getElementById(ctrlstr+"cboReportType");
    cboCashBalancing = document.getElementById(ctrlstr+"cboCashBalancing");
    cboBranch = document.getElementById(ctrlstr+"cboBranch");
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
    cboVoucherTypes.value = "-1";
    cboReportType.value = "-1";
    cboCashBalancing.value = "-1";
    cboBranch.value = "-1";
    
    postBackHiddenField(ctrlstr+"hidClearReportViewer");
    
    return false;
}




