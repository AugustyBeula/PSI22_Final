// JScript File
var masterctrl = "IdeatecTransaction";
var contentholder = "ContentPlaceHolder1";
var pageCtrlBaseStr = masterctrl + "_" + contentholder + "_";

var hidFromDte;
var hidToDte;
var txtDateFrom;
var txtDateTo;
var cboExport;
var hidDefaultEndDate;
var hidcustomerid;
var hidcustomer;
var usrctrlCustomerId;
var usrctrlCustomer;
var gv_Quotation;

function fnElements() {
    txtDateFrom = document.getElementById(pageCtrlBaseStr + "txtDateFrom");
    txtDateTo = document.getElementById(pageCtrlBaseStr + "txtDateTo");
    hidCurrDt = document.getElementById(pageCtrlBaseStr + "hidCurrDt");
    hidFinStartDate = document.getElementById(pageCtrlBaseStr + "hidFinStartDate");
    hidFromDte = document.getElementById(pageCtrlBaseStr + "hidFromDte");
    hidToDte = document.getElementById(pageCtrlBaseStr + "hidToDte");
    cboExport = document.getElementById(pageCtrlBaseStr + "cboExport");
    hidDefaultEndDate = document.getElementById(pageCtrlBaseStr + "hidDefaultEndDate");
    hidcustomerid = document.getElementById(pageCtrlBaseStr + "hidcustomerid");
    hidcustomer = document.getElementById(pageCtrlBaseStr + "hidcustomer");
    usrctrlCustomerId = document.getElementById(pageCtrlBaseStr + "usrctrlCustomer_id");
    usrctrlCustomer = document.getElementById(pageCtrlBaseStr + "usrctrlCustomer_txtsearch");
}

function onShowChooserClick(s, e) {
    UpdateCustomizationWindowVisibility();
}

function grid_CustomizationWindowCloseUp(s, e) {
    UpdateButtonText();
}

function UpdateCustomizationWindowVisibility() {
    if (gv_Quotation.IsCustomizationWindowVisible())
        gv_Quotation.HideCustomizationWindow();
    else
        gv_Quotation.ShowCustomizationWindow();
    UpdateButtonText();
}

function UpdateButtonText() {
    var text = "";
    var text = gv_Quotation.IsCustomizationWindowVisible() ? "Hide" : "Show";
    text += " Customization Window";
    btShowColumnChooser.SetText(text);
}

function gv_Quotation_CustomizationWindowCloseUp(s, e) {
    UpdateButtonText();
}

function fnCustomizationWindowClear(s, e) {
    gv_Quotation.HideCustomizationWindow();
    UpdateButtonText();
    //    fnctrlclear();
}

function fnDatevalidate() {
    fnElements();
    var strerrmsg = "";


    if (trimAll(txtDateFrom.value) != "" && trimAll(txtDateTo.value) != "") {
        hidFromDte.value = txtDateFrom.value;
        hidToDte.value = txtDateTo.value;

        if (fnChkFinDate(txtDateFrom.value, "From ") != 1) {
            var strErrdt = fnChkFinDate(txtDateFrom.value, "From ");
            strerrmsg += strErrdt;
        }
        else if (fnChkFinDate(txtDateTo.value, "To ") != 1) {
            var strErrdt = fnChkFinDate(txtDateTo.value, "To ");
            strerrmsg += strErrdt;
        }
        else if (fnCompareDt(txtDateFrom.value, hidCurrDt.value) == 1) {
            strerrmsg += "From Date should be <=  Current Date\n";
        }
        else if (fnCompareDt(txtDateTo.value, hidCurrDt.value) == 1) {
            strerrmsg += " ToDate should be <= Current Date\n";
        }
        else if (fnCompareDt(txtDateFrom.value, txtDateTo.value) == 1) {
            strerrmsg = "ToDate  should be Greaterthan or equal to FromDate\n";
        }
    }
    if (strerrmsg != "") {
        alert("Enter Valid Data for\n" + strerrmsg);
        return false;
    }
    else
        return true;
}
function fnExport() {
    fnElements();
    if (cboExport.value == -1) {
        alert("Select Export Type");
        return false
    }
    return true
}
function clearAll() {
    fnElements();
    fnCustomizationWindowClear();
    txtDateFrom.value = hidFinStartDate.value;
    txtDateTo.value = hidDefaultEndDate.value;
}

function fnCustomerSelected() {
    fnElements();
    hidcustomerid.value = document.getElementById(pageCtrlBaseStr + "usrctrlCustomer_id").value;
    hidcustomer.value = document.getElementById(pageCtrlBaseStr + "usrctrlCustomer_txtsearch").value;
}

function ValidateCustomer() {
    fnElements();
    txt_Customer = document.getElementById(pageCtrlBaseStr + "usrctrlCustomer_txtsearch");
    if (trimAll(txt_Customer.value) == "")
        if (trimAll(usrctrlCustomer.value) == "") {
            hidcustomerid.value = "";
            hidcustomer.value = "";
            usrctrlCustomer.value = "";
        }
}