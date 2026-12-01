var strerrmsg;
var transactionctrl = "IdeatecTransaction";
var contentholder = "ContentPlaceHolder1";
var pageCtrlBaseStr = transactionctrl + "_" + contentholder + "_";





function onShowChooserClick(s, e) {
    fnElements();
    if (chkReportType.checked == true) {
        UpdateCustomizationWindowVisibility_Detail();
    }
    else {
        UpdateCustomizationWindowVisibility_Master();
    }
}

function UpdateCustomizationWindowVisibility_Master() {
    if (gv_SDMaster.IsCustomizationWindowVisible())
        gv_SDMaster.HideCustomizationWindow();
    else
        gv_SDMaster.ShowCustomizationWindow();
    UpdateButtonText_Master();
}
function UpdateCustomizationWindowVisibility_Detail() {
    if (gv_SDDetail.IsCustomizationWindowVisible())
        gv_SDDetail.HideCustomizationWindow();
    else
        gv_SDDetail.ShowCustomizationWindow();
    UpdateButtonText_Detail();
}
function UpdateButtonText_Master() {
    var text = "";
    var text = gv_SDMaster.IsCustomizationWindowVisible() ? "Hide" : "Show";
    text += " Customization Window";
    btShowColumnChooser.SetText(text);
}
function UpdateButtonText_Detail() {
    var text = "";
    var text = gv_SDDetail.IsCustomizationWindowVisible() ? "Hide" : "Show";
    text += " Customization Window";
    btShowColumnChooser.SetText(text);
}
function gv_SDDetail_CustomizationWindowCloseUp(s, e) {
    UpdateButtonText_Detail();
}

function gv_SDMaster_CustomizationWindowCloseUp(s, e) {
    UpdateButtonText_Master();
}

function fnCustomizationWindowClear(s, e) {
    fnElements();

    if (chkReportType.checked == true) {
        gv_SDDetail.HideCustomizationWindow();
        UpdateButtonText_Detail();
    }
    else {
        gv_SDMaster.HideCustomizationWindow();
        UpdateButtonText_Master();
    }
}

var hidFromDte;
var hidToDte;
var txtDateFrom;
var txtDateTo;
var vnofrom;
var vnoto;
var cboExport;
var cboEMode;
var hidDefaultEndDate;
var hidcustomerid;
var hidcustomer;
var usrctrlCustomerId;
var usrctrlCustomer;
var hidCurrDt;
var txtpodatefrom;
var txtpodateto;
var txtIocDatefrom;
var txtIocDateTo;
var txtCustomerOrderDatefrom;
var txtCustomerOrderDateTo;
var usrctrlSupProfInv;
var usrctrlSupProfInvID;
var hidSupProf;
var hidSupProfID;
var vnofrom;
var vnoto;
var ddlStatus;
var Cusvnofrom;
var Cusvnoto;
var supppinNo;
var usrctrlSupplier;
var hidSupplier;
var hdnScreenWidth;
var hdnScreenheight;
var pnlPendingPoDetails;
var ddlAgainst;
var txtCusRefNo;
var lblsono;
var ddlStatus;
var HidFinYear;
var hidDetail;


function fnElements() {
    txtDateFrom = document.getElementById(pageCtrlBaseStr + "txtDateFrom");
    txtDateTo = document.getElementById(pageCtrlBaseStr + "txtDateTo");   
    hidCurrDt = document.getElementById(pageCtrlBaseStr + "hidCurrDt");
    hidFinStartDate = document.getElementById(pageCtrlBaseStr + "hidFinStartDate");
    hidFromDte = document.getElementById(pageCtrlBaseStr + "hidFromDte");
    hidToDte = document.getElementById(pageCtrlBaseStr + "hidToDte");
    cboExport = document.getElementById(pageCtrlBaseStr + "cboExport");
    cboEMode = document.getElementById(pageCtrlBaseStr + "cboEMode");
    hidDefaultEndDate = document.getElementById(pageCtrlBaseStr + "hidDefaultEndDate");
    txtpodatefrom = document.getElementById(pageCtrlBaseStr + "txtpodatefrom");
    txtpodateto = document.getElementById(pageCtrlBaseStr + "txtpodateto");
    usrctrlSupplier = document.getElementById(pageCtrlBaseStr + "usrctrlSupplier_txtsearch");
    hidSupplier = document.getElementById(pageCtrlBaseStr + "hidSupplier");
    hdnScreenWidth = document.getElementById(pageCtrlBaseStr + "hdnScreenwid");
    hdnScreenheight = document.getElementById(pageCtrlBaseStr + "hdnScreeheight");
    pnlPendingPoDetails = document.getElementById(pageCtrlBaseStr + "pnlPendingPoDetails");
    hidCustomer = document.getElementById(pageCtrlBaseStr + "hidCustomer");
    usrctrlCust = document.getElementById(pageCtrlBaseStr + "usrctrlCustomer_txtsearch");
    txtCusRefNo = document.getElementById(pageCtrlBaseStr + "txtCusRefNo");
    hidcustomerid = document.getElementById(pageCtrlBaseStr + "hidcustomerid");
    lblsono = document.getElementById(pageCtrlBaseStr + "lblsono");
    ddlStatus = document.getElementById(pageCtrlBaseStr + "ddlStatus");
    ChkItem = document.getElementById(pageCtrlBaseStr + "ChkItem");
    pnlSDMaster = document.getElementById(pageCtrlBaseStr + "pnlSDMaster");
    PnlSDDetail = document.getElementById(pageCtrlBaseStr + "PnlSDDetail");
    chkReportType = document.getElementById(pageCtrlBaseStr + "chkReportType");
    hidAgainstRefNo = document.getElementById(pageCtrlBaseStr + "hidAgainstRefNo");
    cboBranch = document.getElementById(pageCtrlBaseStr + "cboBranch");
    cboBillAgainst = document.getElementById(pageCtrlBaseStr + "cboBillAgainst");
    PblAgainstRefNo = document.getElementById(pageCtrlBaseStr + "PblAgainstRefNo");
    lblAgainstRefNo = document.getElementById(pageCtrlBaseStr + "lblAgainstRefNo");
    usrctrlAgainstRefNo = document.getElementById(pageCtrlBaseStr + "usrctrlAgainstRefNo_txtsearch");
    txtVoucherFrom = document.getElementById(pageCtrlBaseStr + "txtVoucherFrom");
    ddlStatus = document.getElementById(pageCtrlBaseStr + "ddlStatus");
    ddlmonth = document.getElementById(pageCtrlBaseStr + "ddlmonth");
    txtVoucherTo = document.getElementById(pageCtrlBaseStr + "txtVoucherTo");
    chkReportType = document.getElementById(pageCtrlBaseStr + "chkReportType");
    ChkCust = document.getElementById(pageCtrlBaseStr + "ChkCust");
    gv_SDMasterr = document.getElementById(pageCtrlBaseStr + "gv_SDMaster");
    gv_SDDetaill = document.getElementById(pageCtrlBaseStr + "gv_SDDetail");
    txtVoucherFrom = document.getElementById(pageCtrlBaseStr + "txtVoucherFrom");
    txtVoucherTo = document.getElementById(pageCtrlBaseStr + "txtVoucherTo");
    HidFinYear = document.getElementById(pageCtrlBaseStr + "HidFinYear");
    ddlinvType = document.getElementById(pageCtrlBaseStr + "ddlinvType");
    ddlService = document.getElementById(pageCtrlBaseStr + "ddlService");

    hidDetail = document.getElementById(pageCtrlStr + "hidDetail");
}

function fnDatevalidate() {
    fnCustomizationWindowClear();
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
        else
            if (fnCompareDt(txtDateFrom.value, hidCurrDt.value) == 1) {
                strerrmsg += "Date From should be Less than or Equal to Current Date\n";
            }
            else if (fnCompareDt(txtDateTo.value, hidCurrDt.value) == 1) {
                strerrmsg += "Date To should be Less than or Equal to Current Date\n";
            }
            else if (fnCompareDt(txtDateFrom.value, txtDateTo.value) == 1) {
                strerrmsg += "Date To  should be greater than or equal to Date From\n";
            }
    }

    if (trimAll(txtVoucherFrom.value) != "" && trimAll(txtVoucherTo.value) != "") {
        if (parseInt(txtVoucherFrom.value) > parseInt(txtVoucherTo.value))
            strerrmsg += ("V.No From Should be less than To");
    }

    if (strerrmsg != "") {
        alert("Enter Valid Data for\n" + strerrmsg);
        return false;
    }
    else
    var chkIsFilter = document.getElementById(pageCtrlStr + "chkFilters");
    var PnlDateFilter = document.getElementById(pageCtrlStr + "PnlDateFilter");
    var PanelDateFilter2 = document.getElementById(pageCtrlStr + "PanelDateFilter2");
    var PanelDateFilter3 = document.getElementById(pageCtrlStr + "PanelDateFilter3");
    var PanelDateFilter4 = document.getElementById(pageCtrlStr + "PanelDateFilter4");

    if (chkIsFilter.checked == false) {
        PnlDateFilter.style.display = "table-cell"
        PanelDateFilter2.style.display = "table-cell"
        if (chkReportType.checked == true) {
            PanelDateFilter3.style.display = "table-cell"
        }
        PanelDateFilter4.style.display = "table-cell"
    }
    else {
        PnlDateFilter.style.display = "none"
        PanelDateFilter2.style.display = "none"
        PanelDateFilter3.style.display = "none"
        PanelDateFilter4.style.display = "none"
    }
    chkIsFilter.checked = false;
    return true;
}


function clearAll() {
    fnElements();
    txtDateFrom.value = hidFinStartDate.value;
    txtDateTo.value = hidDefaultEndDate.value;
}

function fnCustomerSelected() {
    fnElements();
    hidcustomerid.value = document.getElementById(pageCtrlBaseStr + "usrctrlCustomer_id").value;
    hidcustomer.value = document.getElementById(pageCtrlBaseStr + "usrctrlCustomer_txtsearch").value;
}

function fnCustomerValidate() {
    fnElements();
    txtCustParm = document.getElementById(pageCtrlBaseStr + "usrctrlCustomer_webfnparam");
    if (trimAll(txtCustParm.value) == "")
        if (trimAll(usrctrlCust.value) == "") {
            hidCustomer.value = "";
        }

}

function fnCustSelected() {
    fnElements();
    hidCustomer.value = usrctrlCust.value;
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

function fnSupplierSelected() {
    txt_Param = document.getElementById(pageCtrlBaseStr + "usrctrlSupplier_webfnparam");
    hidSupplier = document.getElementById(pageCtrlBaseStr + "hidSupplier");

    usrctrlSupplier = document.getElementById(pageCtrlBaseStr + "usrctrlSupplier_txtsearch");
    hidSupplier = document.getElementById(pageCtrlBaseStr + "hidSupplier");
    hidSupplier.value = usrctrlSupplier.value;

}
function fnSupProfselected() {
    fnElements();
    hidSupProfID.value = document.getElementById(pageCtrlBaseStr + "usrctrlSupProfInv_id").value;
    hidSupProf.value = document.getElementById(pageCtrlBaseStr + "usrctrlSupProfInv_txtsearch").value;
    usrctrlSupProfInvID.value = document.getElementById(pageCtrlBaseStr + "usrctrlSupProfInv_id").value;
    if (trimAll(document.getElementById(pageCtrlBaseStr + "usrctrlSupProfInv_id").value) == "" || trimAll(document.getElementById(pageCtrlBaseStr + "usrctrlSupProfInv_id").value) == "0") {
        alert("Supplier P.I.No");
    }
    else
        postBackHiddenField(pageCtrlBaseStr + "hidGridFillCono");
}

function fnexporttype() {
    fnElements();
    var err = "";
    if ((cboEMode.value == 0) && (cboExport.value == 0)) {
        err = "Select Export Option And Export Type \n";
    }
    else if (cboEMode.value == 0) {
        err = "Select Export Option \n";
    }
    else if (cboExport.value == 0) {
        err = "Select Export Type \n";
    }
    if (err != "") {
        alert(err)
        return false
    }
    return true
}


function fnctrlclear() {
    var PanelDateFilter3 = document.getElementById(pageCtrlStr + "PanelDateFilter3");
    fnElements();
    fnCustomizationWindowClear();
    txtDateFrom.value = hidFinStartDate.value;
    txtDateTo.value = hidDefaultEndDate.value;
    usrctrlAgainstRefNo.disabled = true;
    cboExport.value = "1";
    cboBillAgainst.value = "0";
    txtVoucherFrom.value = "";
    txtVoucherTo.value = "";
    ddlmonth.value = "-1";
    chkReportType.checked = false;
    ChkItem.checked = false;
    ChkCust.checked = false;
    chkReportType.disabled = false;
    ddlinvType.value = "0";
    ddlService.value = "0";
    hidAgainstRefNo.value = "";
   // hidAgainstRefNoID.value = "";
    document.getElementById(pageCtrlBaseStr + "usrctrlAgainstRefNo_txtsearch").disabled = true;
    document.getElementById(pageCtrlBaseStr + "usrctrlAgainstRefNo_lstitems").disabled = true;
    document.getElementById(pageCtrlBaseStr + "usrctrlAgainstRefNo_id").value = "";
    document.getElementById(pageCtrlBaseStr + "usrctrlAgainstRefNo_txtsearch").value = "";
    if (chkReportType.checked == true) {
        PnlSDDetail.style.display = "table-cell";
        pnlSDMaster.style.display = "none";
        PanelDateFilter3.style.display = "table-cell";
        ChkItem.disabled = false;
        hidDetail.value = 1
    }
    else {
        ChkItem.disabled = true;
        PnlSDDetail.style.display = "none";
        pnlSDMaster.style.display = "table-cell";
        PanelDateFilter3.style.display = "none";
        hidDetail.value = 0
    }
    postBackHiddenField(pageCtrlBaseStr + "hidCustCheckChanged");
}

function fnGetIfFilters() {
   
    var chkIsFilter = document.getElementById(pageCtrlBaseStr + "chkFilters");
    var PnlDateFilter = document.getElementById(pageCtrlBaseStr + "PnlDateFilter");


    if (chkIsFilter.checked == true) {
        PnlDateFilter.style.display = "table-cell";
    }
    else {
        PnlDateFilter.style.display = "none";

    }

}
function scrResolution() {

    fnElements()
    var swidth = screen.width;
    hdnScreenWidth.value = swidth - 50;
    pnlPendingPoDetails.style.width = swidth - 50;
}
function fnAgainst() {
    postBackHiddenField(pageCtrlBaseStr + "hidagainst");
}

function fnchkCust() {
    postBackHiddenField(pageCtrlBaseStr + "hidCustCheck");
}

function fnchkItem() {
    postBackHiddenField(pageCtrlBaseStr + "hidCustCheckChanged");
}

function fnchkchange() {
    
    fnElements();
    var PanelDateFilter3 = document.getElementById(pageCtrlStr + "PanelDateFilter3");
    var hidDetail = document.getElementById(pageCtrlStr + "hidDetail");
    if (chkReportType.checked == true) {
        PnlSDDetail.style.display = "table-cell";
        pnlSDMaster.style.display = "none";
        PanelDateFilter3.style.display = "table-cell";
        ChkItem.disabled = false;
        hidDetail.value = 1
        
    }
    else {
        ChkItem.disabled = true;
        PnlSDDetail.style.display = "none";
        pnlSDMaster.style.display = "table-cell";
        PanelDateFilter3.style.display = "none";
        hidDetail.value = 0
    }
    fnTypechange();
    postBackHiddenField(pageCtrlBaseStr + "hidCustCheckChanged");
}


function fnTypechange() {
    fnElements();

    if (cboBillAgainst.value == 0 || cboBillAgainst.value == 1) {
        
        usrctrlAgainstRefNo.disabled = true;
        document.getElementById(pageCtrlBaseStr + "usrctrlAgainstRefNo_id").value = "";
        document.getElementById(pageCtrlBaseStr + "usrctrlAgainstRefNo_txtsearch").value = "";

    }
    else {
        if (chkReportType.checked == true) {
            usrctrlAgainstRefNo.disabled = false;
            document.getElementById(pageCtrlBaseStr + "usrctrlAgainstRefNo_txtsearch").disabled = false;
            document.getElementById(pageCtrlBaseStr + "usrctrlAgainstRefNo_lstitems").disabled = false;
            document.getElementById(pageCtrlBaseStr + "usrctrlAgainstRefNo_id").value = "";
            document.getElementById(pageCtrlBaseStr + "usrctrlAgainstRefNo_txtsearch").value = "";
        }
        else {
            usrctrlAgainstRefNo.disabled = true;
            document.getElementById(pageCtrlBaseStr + "usrctrlAgainstRefNo_txtsearch").disabled = true;
            document.getElementById(pageCtrlBaseStr + "usrctrlAgainstRefNo_lstitems").disabled = true;
            document.getElementById(pageCtrlBaseStr + "usrctrlAgainstRefNo_id").value = "";
            document.getElementById(pageCtrlBaseStr + "usrctrlAgainstRefNo_txtsearch").value = "";
        }
        
    }
}


function fnAgainstRefNoselected() {
    usrctrlAgainstRefNo = document.getElementById(pageCtrlBaseStr + "usrctrlAgainstRefNo_txtsearch");
    usrctrlAgainstRefNoID = document.getElementById(pageCtrlBaseStr + "usrctrlAgainstRefNo_id");
    hidAgainstRefNo = document.getElementById(pageCtrlBaseStr + "hidAgainstRefNo");
    hidAgainstRefNo.value = usrctrlAgainstRefNo.value;
    hidAgainstRefNoID.value = usrctrlAgainstRefNoID.value;

    if (trimAll(document.getElementById(pageCtrlBaseStr + "usrctrlAgainstRefNo_id").value) == "" || trimAll(document.getElementById(pageCtrlBaseStr + "usrctrlAgainstRefNo_id").value) == "0") {
        alert("Against Ref No");
    }
}

function fnAgainstRefNoValidate() {
    fnElements();
    var strerrmsg = "";

    if (trimAll(document.getElementById(pageCtrlBaseStr + "usrctrlAgainstRefNo_id").value) == "" || trimAll(document.getElementById(pageCtrlBaseStr + "usrctrlAgainstRefNo_id").value) == "0") {
        hidAgainstRefNo = document.getElementById(pageCtrlBaseStr + "hidAgainstRefNo");
        hidAgainstRefNo.value = "";
    }

    txt_Param = document.getElementById(pageCtrlBaseStr + "usrctrlAgainstRefNo_webfnparam");
    txt_Param.value = "," + cboBranch.value + "," + cboBillAgainst.value;
}


function fnGetIfFilters() {
    fnElements();
    var chkIsFilter = document.getElementById(pageCtrlStr + "chkFilters");
    var PnlDateFilter = document.getElementById(pageCtrlStr + "PnlDateFilter");
    var PanelDateFilter2 = document.getElementById(pageCtrlStr + "PanelDateFilter2");
    var PanelDateFilter3 = document.getElementById(pageCtrlStr + "PanelDateFilter3");
    var PanelDateFilter4 = document.getElementById(pageCtrlStr + "PanelDateFilter4");

    if (chkIsFilter.checked == true) {
        PnlDateFilter.style.display = "table-cell";
        PanelDateFilter2.style.display = "table-cell";
        if (chkReportType.checked == true) {
            PanelDateFilter3.style.display = "table-cell";
        }
        PanelDateFilter4.style.display = "table-cell";
    }
    else {
        PnlDateFilter.style.display = "none";
        PanelDateFilter2.style.display = "none";
        PanelDateFilter3.style.display = "none";
        PanelDateFilter4.style.display = "none";
    }

}


function fnbranch() {
    
}

function endOfMonth() {
    fnElements();
    var IntDay;
    if (ddlmonth.value != -1) {
        if (ddlmonth.value <= 9) {
            var intYear = parseInt(HidFinYear.value)
            var intMonth = (parseInt(ddlmonth.value) + 2)
            var my_date = new Date(intYear, intMonth);
            var last_date = new Date(my_date.getFullYear(), my_date.getMonth() + 1, 0);
            IntDay = last_date.getDate()
            txtDateFrom.value = "01-" + ddlmonth.options[ddlmonth.selectedIndex].text + "-" + HidFinYear.value;
            txtDateTo.value = IntDay + "-" + ddlmonth.options[ddlmonth.selectedIndex].text + "-" + HidFinYear.value;
        }
        else {
            var intYear = (parseInt(HidFinYear.value) + 1)
            var intMonth = (parseInt(ddlmonth.value) - 10)
            var my_date = new Date(intYear, intMonth);
            var last_date = new Date(my_date.getFullYear(), my_date.getMonth() + 1, 0);
            IntDay = last_date.getDate()
            txtDateFrom.value = "01-" + ddlmonth.options[ddlmonth.selectedIndex].text + "-" + (parseInt(HidFinYear.value) + 1);
            txtDateTo.value = IntDay + "-" + ddlmonth.options[ddlmonth.selectedIndex].text + "-" + (parseInt(HidFinYear.value) + 1);
        }
    }
    else {
        txtDateFrom.value = hidFinStartDate.value;
        txtDateTo.value = hidCurrDt.value;
    }
}

function fnexport() {
    alert("No Data Found, Grid  is empty \n");
    return false;
}



