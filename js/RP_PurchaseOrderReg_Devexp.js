var masterctrl = "IdeatecTransaction";
var contentholder = "ContentPlaceHolder1";
var pageCtrlBaseStr = masterctrl + "_" + contentholder + "_";

var hidFinStartDate;
var hidDefaultEndDate;
var cbomonth;
var cboBranch;
var HidFinYear;
//var cboagainst;
//var usrctrlAgainstRefNo;
//var hidAgainstRefNo;
var gv_PurOrderRegDetailed;
var GvIndentProformaInvoice;
var chkdetailed;
var txtDateFrom;
var txtDateTo;
var txtDueDateFrom;
var txtDueDateTo;
//var hidSuppRefNo;
var hidSupplier;
var cboPoStatus;
var cboExport;
var usrctrlSupllierrefno;
var usrctrlSupllierrefnoID;
var usrctrlSupplier;
var usrctrlSupplierId;
var hidSupplierID;

function fnElements() {
    hidCustomer = document.getElementById(pageCtrlBaseStr + "hidCustomer");
    //usrctrlCust = document.getElementById(pageCtrlBaseStr + "usrctrlCustomer_txtsearch");
    hidSupProf = document.getElementById(pageCtrlBaseStr + "hidSupProf");
    hidSupProfID = document.getElementById(pageCtrlBaseStr + "hidSupProfID");
    //usrctrlSupProfInv = document.getElementById(pageCtrlBaseStr + "usrctrlSupProfInv_txtsearch");
    //usrctrlSupProfInvID = document.getElementById(pageCtrlBaseStr + "usrctrlSupProfInv_id");
    chkdetailed = document.getElementById(pageCtrlBaseStr + "Chkdetailed");
    //cboagainst = document.getElementById(pageCtrlBaseStr + "cboagainst");
    //usrctrlAgainstRefNo = document.getElementById(pageCtrlBaseStr + "usrctrlAgainstRefNo_txtsearch");
    cboPoStatus = document.getElementById(pageCtrlBaseStr + "cboPoStatus");
    cboOrder = document.getElementById(pageCtrlBaseStr + "cboOrder");
    cboAss = document.getElementById(pageCtrlBaseStr + "cboAss");
    HidFinYear = document.getElementById(pageCtrlBaseStr + "HidFinYear");
    hidAgainstRefNo = document.getElementById(pageCtrlBaseStr + "hidAgainstRefNo");
    cbomonth = document.getElementById(pageCtrlBaseStr + "cbomonth");
    txtDateFrom = document.getElementById(pageCtrlBaseStr + "txtDateFrom");
    txtDateTo = document.getElementById(pageCtrlBaseStr + "txtDateTo");
    txtDueDateFrom = document.getElementById(pageCtrlBaseStr + "txtDueDateFrom");
    txtDueDateTo = document.getElementById(pageCtrlBaseStr + "txtDueDateTo");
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
    //hidSuppRefNoID = document.getElementById(pageCtrlBaseStr + "hidSuppRefNoID");
    //hidSuppRefNo = document.getElementById(pageCtrlBaseStr + "hidSuppRefNo");
    //hidTransactionType = document.getElementById(pageCtrlBaseStr + "hidTransactionType");
    //CboTransactionType = document.getElementById(pageCtrlBaseStr + "Cbo_TransactionType");
    //txtDCNo = document.getElementById(pageCtrlBaseStr + "txtDCNo");
    //txtSoNo = document.getElementById(pageCtrlBaseStr + "txtSoNo");
    //txtCustPoNo = document.getElementById(pageCtrlBaseStr + "txtCustPoNo");
    //txtJobNo = document.getElementById(pageCtrlBaseStr + "txtJobNo");
    hidSupplier = document.getElementById(pageCtrlBaseStr + "hidSupplier");
    hiddetail = document.getElementById(pageCtrlBaseStr + "hiddetail");
}

function fnSupplierSelected() {
    
    usrctrlSupplier = document.getElementById(pageCtrlBaseStr + "usrctrlSupplier_txtsearch");
    usrctrlSupplierId = document.getElementById(pageCtrlBaseStr + "usrctrlSupplier_id");
    hidSupplier = document.getElementById(pageCtrlBaseStr + "hidSupplier");
    hidSupplierID = document.getElementById(pageCtrlBaseStr + "hidSupplierID");
    hidSupplier.value = usrctrlSupplier.value;
    hidSupplierID.value = usrctrlSupplierId.value;
}

function fnSupplierValidate() {
    
    usrctrlSupplier = document.getElementById(pageCtrlBaseStr + "usrctrlSupplier_txtsearch");
    usrctrlSupplierId = document.getElementById(pageCtrlBaseStr + "usrctrlSupplier_id");
    hidSupplier = document.getElementById(pageCtrlBaseStr + "hidSupplier");
    hidSupplierID = document.getElementById(pageCtrlBaseStr + "hidSupplierID");
    //if (usrctrlSupplierId.value == "" || usrctrlSupplierId.value == "0") {
    //    hidSupplierID.value = "";
    //}
    hidSupplier.value = usrctrlSupplier.value;
}

function fnhdcall() {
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
    var txt_Date = document.getElementById(pageCtrlBaseStr + "txtDateFrom");
    var txt_DateTo = document.getElementById(pageCtrlBaseStr + "txtDateTo");
    var txtVnoFrom = document.getElementById(pageCtrlBaseStr + "txtVoucherFrom");
    var txtVnoTo = document.getElementById(pageCtrlBaseStr + "txtVoucherTo");
    var txt_DueDateFrom = document.getElementById(pageCtrlBaseStr + "txtDueDateFrom");
    var txt_DueDateTo = document.getElementById(pageCtrlBaseStr + "txtDueDateTo");

    if (txtVnoFrom.value != "" && txtVnoTo.value != "") {
        if (parseInt(txtVnoFrom.value) > parseInt(txtVnoTo.value)) {
            strerrmsg += "V.No From should be Less than or Equal to V.No To \n";
        }
    }

    if (trimAll(txt_Date.value) != "" && trimAll(txt_DateTo.value) != "") {
        if (fnCompareDt(txt_Date.value, txt_DateTo.value) == 1)
            strerrmsg += "Date From should be less than Date To \n";
    }
    if (trimAll(txt_Date.value) != "") {
        if (fnCompareDt(txt_Date.value, hid_CurrDt.value) == 1)
            strerrmsg = "Date From should be Less than or equal to Current Date \n";
    }
    if (trimAll(txt_DateTo.value) != "") {
        if (fnCompareDt(txt_DateTo.value, hid_CurrDt.value) == 1)
            strerrmsg += "Date To should be Less than or equal to Current Date \n";
    }

    if (trimAll(txt_DueDateFrom.value) != "" && trimAll(txt_DueDateTo.value) != "") {
        if (fnCompareDt(txt_DueDateFrom.value, txt_DueDateTo.value) == 1)
            strerrmsg += "Due Date From Should Be less than Due Date To \n";
    }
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
    var txt_Date = document.getElementById(pageCtrlBaseStr + "txtDateFrom");
    var txt_DateTo = document.getElementById(pageCtrlBaseStr + "txtDateTo");
    var txtVnoFrom = document.getElementById(pageCtrlBaseStr + "txtVoucherFrom");
    var txt_DueDateFrom = document.getElementById(pageCtrlBaseStr + "txtDueDateFrom");
    var txt_DueDateTo = document.getElementById(pageCtrlBaseStr + "txtDueDateTo");
    usrctrlSupplier = document.getElementById(pageCtrlBaseStr + "usrctrlSupplier_txtsearch");
    usrctrlSupplierId = document.getElementById(pageCtrlBaseStr + "usrctrlSupplier_id");
    var cboPoStatus = document.getElementById(pageCtrlBaseStr + "cboPoStatus");
    var txtVnoTo = document.getElementById(pageCtrlBaseStr + "txtVoucherTo");
    var ItemGridPanel = document.getElementById(pageCtrlBaseStr + "ItemGridPanel");
    var PnlMaster = document.getElementById(pageCtrlBaseStr + "PnlMaster");
    var pnlDetailed = document.getElementById(pageCtrlBaseStr + "PnlgrdDetailed");
    //var hidSupplier = document.getElementById(pageCtrlBaseStr + "hidSupplier");

    txt_Date.value = hidFinStartDate.value;
    txt_DateTo.value = hidDefaultEndDate.value;

    //txt_DueDateFrom.value = hidFinStartDate.value;
    //txt_DueDateTo.value = hidDefaultEndDate.value;
    //txtDCNo.value = "";
    //txtSoNo.value = "";
    //txtCustPoNo.value = "";
    //txtJobNo.value = "";
    txt_DueDateFrom.value = "";
    txt_DueDateTo.value = "";
    hidSupplier.value = "";
    hidSupplierID.value = "";
    usrctrlSupplier.value = "";
    cboPoStatus.value = "-1";
    cboOrder.value = "1";
    cboAss.value = "1";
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
        chkdetailed.checked = false;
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
        if (gv_PurOrderRegDetailed.IsCustomizationWindowVisible())
            gv_PurOrderRegDetailed.HideCustomizationWindow();
        else
            gv_PurOrderRegDetailed.ShowCustomizationWindow();
        UpdateBtnToggleCustomWindowText();

    }
    else if (chkdetailed.checked == false)
    {
        if (gv_PurOrderRegMaster.IsCustomizationWindowVisible())
            gv_PurOrderRegMaster.HideCustomizationWindow();
        else
            gv_PurOrderRegMaster.ShowCustomizationWindow();
        UpdateBtnToggleCustomWindowText();
    }
}
function UpdateBtnToggleCustomWindowText() {
    fnElements();
    if (chkdetailed.checked == true) {
        var text = "";
        text = gv_PurOrderRegDetailed.IsCustomizationWindowVisible() ? "Hide" : "Show";
        text += " Customization Window";
        btnToggleCustomWindow.SetText(text);
    }
    else if (chkdetailed.checked == false) {
        var text = "";
        text = gv_PurOrderRegMaster.IsCustomizationWindowVisible() ? "Hide" : "Show";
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
        gv_PurOrderRegDetailed.HideCustomizationWindow();
        UpdateBtnToggleCustomWindowText();
    }
    else {
        gv_PurOrderRegMaster.HideCustomizationWindow();
        UpdateBtnToggleCustomWindowText();
    }
}

