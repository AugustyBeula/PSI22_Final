var masterctrl = "IdeatecTransaction";
var contentholder = "ContentPlaceHolder1";
var pageCtrlBaseStr = masterctrl + "_" + contentholder + "_";
var usrctrlExec;
var usrctrlExecid;
var usrctrlForm;
var usrctrlFormid;
var hidExecutive;
var hidExecName;
var hidFormID;
var hidForm;
var txtDateFrom;
var txtDateTo;
var cboActivity;
var cboBranch;
var txtVoucherFrom;
var txtVoucherTo;
var hid_CurrDt;
var hidFinStartDate;
var hidFinEndDate;
var hidBranchID;
var cboExport;

function fnElements()
{
    
    usrctrlExec = document.getElementById(pageCtrlBaseStr + "usrctrlExec_txtsearch");
    usrctrlExecid = document.getElementById(pageCtrlBaseStr + "usrctrlExec_id");
    usrctrlForm = document.getElementById(pageCtrlBaseStr + "usrctrlForm_txtsearch");
    usrctrlFormid = document.getElementById(pageCtrlBaseStr + "usrctrlForm_id");
    hidExecutive = document.getElementById(pageCtrlBaseStr + "hidExec");
    hidExecName = document.getElementById(pageCtrlBaseStr + "hidExecname");
    hidFormID = document.getElementById(pageCtrlBaseStr + "hidFormID");
    hidForm = document.getElementById(pageCtrlBaseStr + "hidForm");
    txtDateFrom = document.getElementById(pageCtrlBaseStr + "txtDateFrom");
    txtDateTo = document.getElementById(pageCtrlBaseStr + "txtDateTo");
    cboActivity = document.getElementById(pageCtrlBaseStr + "cboActivity");
    cboBranch = document.getElementById(pageCtrlBaseStr + "cboBranch");
    txtVoucherFrom = document.getElementById(pageCtrlBaseStr + "txtVoucherFrom");
    txtVoucherTo = document.getElementById(pageCtrlBaseStr + "txtVoucherTo");
    hid_CurrDt = document.getElementById(pageCtrlBaseStr + "hidCurrDt");
    hidFinStartDate = document.getElementById(pageCtrlBaseStr + "hidFinStartDate");
    hidFinEndDate = document.getElementById(pageCtrlBaseStr + "hidFinEndDate");
    hidBranchID = document.getElementById(pageCtrlBaseStr + "hidBranchID");
    cboExport = document.getElementById(pageCtrlBaseStr + "cboExport");
}

function fnFormSelected() {
    
    fnElements();
    hidFormID.value = usrctrlFormid.value;
    hidForm.value = usrctrlForm.value;
}

function fnExecutiveSelected() {
    
    fnElements();
    hidExecutive.value = usrctrlExecid.value;
    hidExecName.value = usrctrlExec.value;
}

function fnBrExecutiveSelected() {
    
    fnElements();
    hidExecutive.value = usrctrlExecid.value;
    hidExecName.value = usrctrlExec.value;
    txt_Param = document.getElementById(pageCtrlBaseStr + "usrctrlExec_webfnparam");
    cboBranch = document.getElementById(pageCtrlBaseStr + "cboBranch");
    if (cboBranch.value == "-1") {
        txt_Param.value = ",'" + "0'";
    }
    else {
        txt_Param.value = ",'" + cboBranch.value + "'";
    }
}

function fnbrchange() {
    
    fnElements();
    hidExecutive.value = "";
    hidExecName.value = "";
    usrctrlExec.value = ""
}

function fnvalidate() {
    
    fnElements();
    var strerrmsg = "";

    if (trimAll(txtDateFrom.value) == "")
        strerrmsg += "Date From\n";
    if (trimAll(txtDateTo.value) == "")
        strerrmsg += "Date To\n";

    if (trimAll(txtDateFrom.value) != "" && trimAll(txtDateTo.value) != "") {
        if (fnCompareDt(txtDateFrom.value, hid_CurrDt.value) == 1)
            strerrmsg = "Date From should be Less than or equal to Current Date\n";
        else if (fnCompareDt(txtDateTo.value, hid_CurrDt.value) == 1)
            strerrmsg = "Date To should be Less than or equal to Current Date\n";
        else if (fnCompareDt(txtDateFrom.value, txtDateTo.value) == 1)
            strerrmsg = "Date From should be Less than Date To\n";
    }

    if ((txtVoucherFrom.value != "") || (txtVoucherTo.value != "")) {
        if (parseInt(txtVoucherFrom.value) > parseInt(txtVoucherTo.value)) {
            strerrmsg += "V.No To should be greater than or equal to V.No From\n";
        }
    }

    if (strerrmsg != "") {
        alert("Enter Valid Data for\n" + strerrmsg);
        return false;
    }
    else {
        return true;
    }

}

function RequestHandlerload() {

}
function fnGeneral() {

}

function fnclear()
{
    fnElements();

    txtDateFrom.value = hidFinStartDate.value;
    txtDateTo.value = hidFinEndDate.value;
    txtVoucherFrom.value = "";
    txtVoucherTo.value = "";
    cboActivity.value = "0";
    usrctrlForm.value = "";
    usrctrlFormid.value = "";
    hidForm.value = "";
    hidFormID.value = "";
    usrctrlExec.value = "";
    usrctrlExecid.value = "";
    hidExecName.value = "";
    hidExecutive.value = "";
    cboBranch.value = hidBranchID.value;
    cboExport.value = "1";
}