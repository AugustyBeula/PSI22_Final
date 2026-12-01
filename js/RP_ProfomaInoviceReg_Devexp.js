
var transactionctrl = "IdeatecTransaction";
var masterctrl = "IdeatecTransaction";
var contentholder = "ContentPlaceHolder1";
var pageCtrlBaseStr = masterctrl + "_" + contentholder + "_";
var ctrlstr = transactionctrl + "_" + contentholder + "_";


var hidFinStartDate;
var hidDefaultEndDate;
var cbomonth;
var cboBranch;
var HidFinYear;
var cboAgainst;
//var usrctrlAgainstRefNo;
//var hidAgainstRefNo;
var gv_PurOrderRegDetailed;
var GvIndentProformaInvoice;
var chkdetailed;
var txtDateFrom;
var txtDateTo;

//var txtDueDateFrom;
//var txtDueDateTo;
var hidSuppRefNo;
//var cboPoStatus;
var cboExport;
//var usrctrlSupllierrefno;
//var usrctrlSupllierrefnoID;
//var usrctrlSupplier;
//var usrctrlSupplierId;
//var hidSupplierID;
var hidCustomer;
var hidCustomerID;

var hidExec;
var hidExecutiveID;
var usrctrlExecId;

function fnElements() {
    hidCustomer = document.getElementById(pageCtrlBaseStr + "hidCustomer");
    hidCustomerID = document.getElementById(pageCtrlBaseStr + "hidCustomerID")
    usrctrlCustomer = document.getElementById(pageCtrlBaseStr + "usrctrlCustomer_txtsearch");
    usrctrlCustomerId = document.getElementById(pageCtrlBaseStr + "usrctrlCustomer_id");

    hidExec = document.getElementById(pageCtrlBaseStr + "hidExec");
    hidExecutiveID = document.getElementById(pageCtrlBaseStr + "hidExecutiveID");
    //usrctrlExec = document.getElementById(pageCtrlBaseStr + "usrctrlExec_txtsearch")
    ExecutiveName = document.getElementById(pageCtrlBaseStr + "usrctrlExec_txtsearch")
    usrctrlExecId = document.getElementById(pageCtrlBaseStr + "usrctrlExec_id");


    hidSupProf = document.getElementById(pageCtrlBaseStr + "hidSupProf");
    hidSupProfID = document.getElementById(pageCtrlBaseStr + "hidSupProfID");
    //usrctrlSupProfInv = document.getElementById(pageCtrlBaseStr + "usrctrlSupProfInv_txtsearch");
    //usrctrlSupProfInvID = document.getElementById(pageCtrlBaseStr + "usrctrlSupProfInv_id");
    chkdetailed = document.getElementById(pageCtrlBaseStr + "Chkdetailed");
    Against = document.getElementById(pageCtrlBaseStr + "cboAgainst");
    cboOrder = document.getElementById(pageCtrlBaseStr + "cboOrder");
    cboAss = document.getElementById(pageCtrlBaseStr + "cboAss");

    //usrctrlAgainstRefNo = document.getElementById(pageCtrlBaseStr + "usrctrlAgainstRefNo_txtsearch");
    cboPoStatus = document.getElementById(pageCtrlBaseStr + "cboPoStatus");
    HidFinYear = document.getElementById(pageCtrlBaseStr + "HidFinYear");
    hidAgainstRefNo = document.getElementById(pageCtrlBaseStr + "hidAgainstRefNo");
    cbomonth = document.getElementById(pageCtrlBaseStr + "cbomonth");
    txtDateFrom = document.getElementById(pageCtrlBaseStr + "txtDateFrom");
    txtDateTo = document.getElementById(pageCtrlBaseStr + "txtDateTo");
    //txtDueDateFrom = document.getElementById(pageCtrlBaseStr + "txtDueDateFrom");
    //txtDueDateTo = document.getElementById(pageCtrlBaseStr + "txtDueDateTo");
    cboBranch = document.getElementById(pageCtrlBaseStr + "cboBranch");
    hidFinStartDate = document.getElementById(pageCtrlBaseStr + "hidFinStartDate");
    hidDefaultEndDate = document.getElementById(pageCtrlBaseStr + "hidDefaultEndDate");
    hidSuppRefNo = document.getElementById(pageCtrlBaseStr + "hidSuppRefNo");
    cboExport = document.getElementById(pageCtrlBaseStr + "cboExport");
    usrctrlSupllierrefno = document.getElementById(pageCtrlBaseStr + "usrctrlSupllierrefno_txtsearch");
    usrctrlSupllierrefnoID = document.getElementById(pageCtrlBaseStr + "usrctrlSupllierrefno_id");
    usrctrlSupplier = document.getElementById(pageCtrlBaseStr + "usrctrlSupplier_txtsearch");
    usrctrlSupplierId = document.getElementById(pageCtrlBaseStr + "usrctrlSupplier_id");
    hidSupplierID = document.getElementById(pageCtrlBaseStr + "hidSupplierID");
    hidSuppRefNoID = document.getElementById(pageCtrlBaseStr + "hidSuppRefNoID");
    hidSuppRefNo = document.getElementById(pageCtrlBaseStr + "hidSuppRefNo");
    //hidTransactionType = document.getElementById(pageCtrlBaseStr + "hidTransactionType");
    //CboTransactionType = document.getElementById(pageCtrlBaseStr + "Cbo_TransactionType");
    //txtDCNo = document.getElementById(pageCtrlBaseStr + "txtDCNo");
    //txtSoNo = document.getElementById(pageCtrlBaseStr + "txtSoNo");
    //txtCustPoNo = document.getElementById(pageCtrlBaseStr + "txtCustPoNo");
    //txtJobNo = document.getElementById(pageCtrlBaseStr + "txtJobNo");
    hidSupplier = document.getElementById(pageCtrlBaseStr + "hidSupplier");
    hiddetail = document.getElementById(pageCtrlBaseStr + "hiddetail");
    //usrctrlExec = document.getElementById(pageCtrlBaseStr + "usrctrlExec_txtsearch");
    //usrctrlExecid = document.getElementById(pageCtrlBaseStr + "usrctrlExec_id");
    //hidExecutive = document.getElementById(pageCtrlBaseStr + "hidExec");
    //hidExecName = document.getElementById(pageCtrlBaseStr + "hidExecname");
}


function fnCustomerValidate() {
    
    fnElements();
    txtCustParm = document.getElementById(pageCtrlBaseStr + "usrctrlCustomer_webfnparam");
    if (trimAll(txtCustParm.value) == "")
        if (trimAll(usrctrlCustomer.value) == "") {
            hidCustomer.value = "";
        }

}

function fnCustSelected() {
    
    fnElements();
    hidCustomer.value = usrctrlCustomer.value;
    hidCustomerID.value = usrctrlCustomerId.value;
}



function fnhdcall() {
}
function fnExecutiveValidate() {
    
    fnElements();

    ExecutiveName = document.getElementById(pageCtrlBaseStr + "usrctrlExec_txtsearch")
    if (trimAll(ExecutiveName.value) == "") {
        hidExec.value = "";
    }
}



function fnExecutiveSelected() {
    
    fnElements();
    //var strExecutive = document.getElementById(pageCtrlBaseStr + "usrctrlExec_txtsearch").value;
    //var strSplit = strExecutive.split(",")
    //var ExecutiveName = strSplit[0];
    //document.getElementById(pageCtrlBaseStr + "usrctrlExec_txtsearch").value = ExecutiveName;


    hidExec.value = ExecutiveName.value;
    hidExecutiveID.value = usrctrlExecId.value;
}

function fnGetIfFilters() {
    

    var chkIsFilter = document.getElementById(pageCtrlBaseStr + "chkFilters");
    var PnlDateFilter = document.getElementById(pageCtrlBaseStr + "PnlDateFilter");
    var ItemGridPanel = document.getElementById(pageCtrlBaseStr + "ItemGridPanel");
    var chkdetailed = document.getElementById(pageCtrlBaseStr + "Chkdetailed");


    if (chkIsFilter.checked == true) {
        chkIsFilter.Checked = true;
        PnlDateFilter.style.display = "table-cell";

        if (chkdetailed.checked == true) {
            ItemGridPanel.style.display = "table-cell";
        }
        else {
            ItemGridPanel.style.display = "none";
        }

    }
    else {
        chkIsFilter.Checked = false;
        PnlDateFilter.style.display = "none";
    }
}

function fnGetchkFilters() {
    

    var chkIsFilter = document.getElementById(pageCtrlBaseStr + "chkFilters");
    var PnlDateFilter = document.getElementById(pageCtrlBaseStr + "PnlDateFilter");
    var ItemGridPanel = document.getElementById(pageCtrlBaseStr + "ItemGridPanel");
    var chkdetailed = document.getElementById(pageCtrlBaseStr + "Chkdetailed");
    var PnlMaster = document.getElementById(pageCtrlBaseStr + "PnlMaster");
    var pnlDetailed = document.getElementById(pageCtrlBaseStr + "PnlgrdDetailed");
    var chkiteminfos = document.getElementById(pageCtrlBaseStr + "Chkincitempropinfos");

    if (chkdetailed.checked == true) {
        chkiteminfos.disabled = false;
        ItemGridPanel.style.display = "table-cell";
        PnlMaster.style.display = "none";
        pnlDetailed.style.display = "table-cell";
        chkiteminfos.disabled = false;
    }
    else {
        if (chkiteminfos.checked == true) {
            chkiteminfos.checked = false;
        }
        chkiteminfos.disabled = true;
        ItemGridPanel.style.display = "none";
        pnlDetailed.style.display = "none";
        PnlMaster.style.display = "table-cell";
    }

}

function fnvnovalidate() {
    
    fnCustomizationWindowClear();
    var strerrmsg = "";
    var strErrdt = "";
    var hid_CurrDt = document.getElementById(pageCtrlBaseStr + "hidCurDate");
    var txt_Voucher_DateFrom = document.getElementById(pageCtrlBaseStr + "txtDateFrom");
    var txt_Voucher_DateTo = document.getElementById(pageCtrlBaseStr + "txtDateTo");
    var txtVnoFrom = document.getElementById(pageCtrlBaseStr + "txtVoucherFrom");
    var txtVnoTo = document.getElementById(pageCtrlBaseStr + "txtVoucherTo");
    //var txt_DueDateFrom = document.getElementById(pageCtrlBaseStr + "txtDueDateFrom");
    //var txt_DueDateTo = document.getElementById(pageCtrlBaseStr + "txtDueDateTo");

    if (txtVnoFrom.value != "" && txtVnoTo.value != "") {
        if (parseInt(txtVnoFrom.value) > parseInt(txtVnoTo.value)) {
            strerrmsg += "V.No From should be Less than or Equal to V.No To \n";
        }
    }

    if (trimAll(txt_Voucher_DateFrom.value) != "" && trimAll(txt_Voucher_DateTo.value) != "") {
        if (fnCompareDt(txt_Voucher_DateFrom.value, txt_Voucher_DateTo.value) == 1)
            strerrmsg += "Voucher Date From should be less than Voucher Date To \n";
    }
    if (trimAll(txt_Voucher_DateFrom.value) != "") {
        if (fnCompareDt(txt_Voucher_DateFrom.value, hid_CurrDt.value) == 1)
            strerrmsg = "Voucher Date From should be Less than or equal to Current Date \n";
    }
    if (trimAll(txt_Voucher_DateTo.value) != "") {
        if (fnCompareDt(txt_Voucher_DateTo.value, hid_CurrDt.value) == 1)
            strerrmsg += "Voucher Date To should be Less than or equal to Current Date \n";
    }

    //if (trimAll(txt_DueDateFrom.value) != "" && trimAll(txt_DueDateTo.value) != "") {
    //    if (fnCompareDt(txt_DueDateFrom.value, txt_DueDateTo.value) == 1)
    //        strerrmsg += "Due Date From Should Be less than Due Date To \n";
    //}
    //if (trimAll(txt_DueDateFrom.value) != "") {
    //    if (fnCompareDt(txt_DueDateFrom.value, hid_CurrDt.value) == 1)
    //        strerrmsg = "Due Date From should be Less than or equal to Current Date \n";
    //}
    //if (trimAll(txt_DueDateTo.value) != "") {
    //    if (fnCompareDt(txt_DueDateTo.value, hid_CurrDt.value) == 1)
    //        strerrmsg += "Due Date To should be Less than or equal to Current Date \n";
    //}

    if (strerrmsg != "") {

        alert("Enter Valid Data for : \n" + strerrmsg);
        return false;
    }
    else
        var chkIsFilter = document.getElementById(pageCtrlBaseStr + "chkFilters");
    var PnlDateFilter = document.getElementById(pageCtrlBaseStr + "PnlDateFilter");
    var ItemGridPanel = document.getElementById(pageCtrlBaseStr + "ItemGridPanel");
    var chkdetailed = document.getElementById(pageCtrlBaseStr + "Chkdetailed");

    if (chkIsFilter.checked == true) {
        PnlDateFilter.style.display = "none"

    }
    else {
        PnlDateFilter.style.display = "none"
        
    }

    chkIsFilter.checked = false;
    return true;
}

function fnctrlclear() {
    
    fnElements();
    fnCustomizationWindowClear();
    var hid_CurrDt = document.getElementById(pageCtrlBaseStr + "hidCurDate");
    var txt_Voucher_DateFrom = document.getElementById(pageCtrlBaseStr + "txtDateFrom");
    var txt_Voucher_DateTo = document.getElementById(pageCtrlBaseStr + "txtDateTo");
    var txtVnoFrom = document.getElementById(pageCtrlBaseStr + "txtVoucherFrom");
    var txtVnoTo = document.getElementById(pageCtrlBaseStr + "txtVoucherTo");
    var Against = document.getElementById(pageCtrlBaseStr + "cboAgainst");
    var cboStockPoint = document.getElementById(pageCtrlBaseStr + "cboStockPoint")
    var txtSuppRefNo = document.getElementById(pageCtrlBaseStr + "txtSuppRefNo")
    //var txt_DueDateFrom = document.getElementById(pageCtrlBaseStr + "txtDueDateFrom");
    //var txt_DueDateTo = document.getElementById(pageCtrlBaseStr + "txtDueDateTo");
    //usrctrlSupplier = document.getElementById(pageCtrlBaseStr + "usrctrlSupplier_txtsearch");
    //usrctrlSupplierId = document.getElementById(pageCtrlBaseStr + "usrctrlSupplier_id");
    //var cboPoStatus = document.getElementById(pageCtrlBaseStr + "cboPoStatus");
    var ItemGridPanel = document.getElementById(pageCtrlBaseStr + "ItemGridPanel");
    var PnlMaster = document.getElementById(pageCtrlBaseStr + "PnlMaster");
    var pnlDetailed = document.getElementById(pageCtrlBaseStr + "PnlgrdDetailed");
    var hidCustomer = document.getElementById(pageCtrlBaseStr + "hidCustomer");
    var hidCustomerID = document.getElementById(pageCtrlBaseStr + "hidCustomerID")
    var usrctrlCustomer = document.getElementById(pageCtrlBaseStr + "usrctrlCustomer_txtsearch");
    usrctrlCustomerId = document.getElementById(pageCtrlBaseStr + "usrctrlCustomer_id");
    
    var hidExec = document.getElementById(pageCtrlBaseStr + "hidExec");
    var hidExecutiveID = document.getElementById(pageCtrlBaseStr + "hidExecutiveID");
    var ExecutiveName = document.getElementById(pageCtrlBaseStr + "usrctrlExec_txtsearch")
    usrctrlExecId = document.getElementById(pageCtrlBaseStr + "usrctrlExec_id");
    //hidExecutive = document.getElementById(pageCtrlBaseStr + "hidExec");
    //hidExecName = document.getElementById(pageCtrlBaseStr + "hidExecname");
    //hidExecName = document.getElementById(pageCtrlBaseStr + "hidExecName");
    txt_Voucher_DateFrom.value = hidFinStartDate.value;
    txt_Voucher_DateTo.value = hidDefaultEndDate.value;
    //txt_DueDateFrom.value = hidFinStartDate.value;
    //txt_DueDateTo.value = hidDefaultEndDate.value;
    //txtDCNo.value = "";
    //txtSoNo.value = "";
    //txtCustPoNo.value = "";
    //txtJobNo.value = "";
    //hidSupplierID.value = "";
    //hidSupplier.value = "";
    //usrctrlSupplier.value = "";
    Against.value = "-1";
    cboOrder.value = "1";
    cboAss.value = "1";
    //cboStockPoint.value = "-1"
    //hidCustomer.value = "";
    hidCustomerID.value = "";
    usrctrlCustomer.value = "";

    hidExec.value = "";
    hidExecutiveID.value = "";
    ExecutiveName.value = "";
    //hidExecName.value = "";
    //hidExecutive.value = "";
   

    //txtSuppRefNo.value = ""
    //cboPoStatus.value = "-1"
    cboExport.value = "1";
    txtVnoFrom.value = "";
    txtVnoTo.value = "";
    //txt_DueDateFrom.value = "";
    //txt_DueDateTo.value = "";
    //CboTransactionType.value = "-1";
    chkdetailed.disabled = false;
    chkdetailed.checked = false;
    hiddetail.value = "0";
    if (chkdetailed.checked == true) {
        pnlDetailed.style.display = "table-cell";
        PnlMaster.style.display = "none";
        ItemGridPanel.style.display = "table-cell";
    }
    else {

        pnlDetailed.style.display = "none";
        PnlMaster.style.display = "table-cell";
        ItemGridPanel.style.display = "none";
    }
}

function fnchkchange() {
    

    fnElements();
    var ItemGridPanel = document.getElementById(pageCtrlBaseStr + "ItemGridPanel");
    var chkdetailed = document.getElementById(pageCtrlBaseStr + "Chkdetailed");
    var PnlMaster = document.getElementById(pageCtrlBaseStr + "PnlMaster");
    var pnlDetailed = document.getElementById(pageCtrlBaseStr + "PnlgrdDetailed");
    var hiddetail = document.getElementById(pageCtrlBaseStr + "hiddetail");


    if (chkdetailed.checked == true) {
        pnlDetailed.style.display = "table-cell";
        PnlMaster.style.display = "none";
        ItemGridPanel.style.display = "table-cell";
        hiddetail.value = 1
    }
    else {

        pnlDetailed.style.display = "none";
        PnlMaster.style.display = "table-cell";
        ItemGridPanel.style.display = "none";
        hiddetail.value = 0
    }
    postBackHiddenField(pageCtrlBaseStr + "hidCustCheckChanged");
}

//function fnchangeTranscaction() {
//    
//    fnElements();
//    hidTransactionType.value = CboTransactionType.value;

//}

function OnBtnToggleCustomWindowClick(s, e) {
    
    fnElements();
    if (chkdetailed.checked == true) {
        if (gv_ProfomaInvRegDetailed.IsCustomizationWindowVisible())
            gv_ProfomaInvRegDetailed.HideCustomizationWindow();
        else
            gv_ProfomaInvRegDetailed.ShowCustomizationWindow();
        UpdateBtnToggleCustomWindowText();

    }
    else if (chkdetailed.checked == false) {
        if (gv_ProfomaInvRegMaster.IsCustomizationWindowVisible())
            gv_ProfomaInvRegMaster.HideCustomizationWindow();
        else
            gv_ProfomaInvRegMaster.ShowCustomizationWindow();
        UpdateBtnToggleCustomWindowText();
    }
}
function UpdateBtnToggleCustomWindowText() {
    fnElements();
    if (chkdetailed.checked == true) {
        var text = "";
        text = gv_ProfomaInvRegDetailed.IsCustomizationWindowVisible() ? "Hide" : "Show";
        text += " Customization Window";
        btnToggleCustomWindow.SetText(text);
    }
    else if (chkdetailed.checked == false) {
        var text = "";
        text = gv_ProfomaInvRegMaster.IsCustomizationWindowVisible() ? "Hide" : "Show";
        text += " Customization Window";
        btnToggleCustomWindow.SetText(text);
    }
}
function OnCustomizationWindowCloseUp(s, e) {
    UpdateBtnToggleCustomWindowText();
}

function fnCustomizationWindowClear() {
    
    fnElements();

    if (chkdetailed.checked == true) {
        gv_ProfomaInvRegDetailed.HideCustomizationWindow();
        UpdateBtnToggleCustomWindowText();
    }
    else {
        gv_ProfomaInvRegMaster.HideCustomizationWindow();
        UpdateBtnToggleCustomWindowText();
    }
}


//function fnsplock() {
//    
//    //cboVType = document.getElementById(pageCtrlBaseStr + "cboVType");
//    cboStockPoint = document.getElementById(pageCtrlBaseStr + "cboStockPoint");
//    //PurVoucherType = document.getElementById(pageCtrlBaseStr + "PurVoucherType");
//    //cboE1voucher = document.getElementById(pageCtrlBaseStr + "cboE1voucher");

//    if (cboVType.value == 2) {
//        cboStockPoint.disabled = false;
//        //cboE1voucher.style.display = "table-cell";
//        //PurVoucherType.style.display = "table-cell";
//    }
//    else {
//        cboStockPoint.disabled = true;
//        //cboE1voucher.style.display = "none";
//        //PurVoucherType.style.display = "none";
//    }

//}
//function alpha(e) {
//    var k;
//    document.all ? k = e.keyCode : k = e.which;
//    return ((k > 64 && k < 91) || (k > 96 && k < 123) || k == 8 || k == 32 || (k >= 48 && k <= 57));
//}