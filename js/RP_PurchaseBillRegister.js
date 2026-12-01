var masterctrl = "IdeatecTransaction";
var contentholder = "ContentPlaceHolder1";
var pageCtrlBaseStr = masterctrl + "_" + contentholder + "_";
var chkdetailed;



function fnElements() {
   
    hidSupProf = document.getElementById(pageCtrlBaseStr + "hidSupProf");
    hidSupProfID = document.getElementById(pageCtrlBaseStr + "hidSupProfID");
    usrctrlSupProfInv = document.getElementById(pageCtrlBaseStr + "usrctrlSupProfInv_txtsearch");
    usrctrlSupProfInvID = document.getElementById(pageCtrlBaseStr + "usrctrlSupProfInv_id");
    chkdetailed = document.getElementById(pageCtrlBaseStr + "Chkdetailed");
    cboagainst = document.getElementById(pageCtrlBaseStr + "cboagainst");
    usrctrlAgainstRefNo = document.getElementById(pageCtrlBaseStr + "usrctrlAgainstRefNo_txtsearch");
    HidFinYear = document.getElementById(pageCtrlBaseStr + "HidFinYear");
    hidAgainstRefNo = document.getElementById(pageCtrlBaseStr + "hidAgainstRefNo");
    cbomonth = document.getElementById(pageCtrlBaseStr + "cbomonth");
    txtDateFrom = document.getElementById(pageCtrlBaseStr + "txtDateFrom");
    txtDateTo = document.getElementById(pageCtrlBaseStr + "txtDateTo");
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
    hidSuppRefNo = document.getElementById(pageCtrlBaseStr + "hidSuppRefNo");
    hidSupplier = document.getElementById(pageCtrlBaseStr + "hidSupplier");
    hiddetail = document.getElementById(pageCtrlBaseStr + "hiddetail");
    txtsuprefno = document.getElementById(pageCtrlBaseStr + "txtsuprefno");
    cboOrderBy = document.getElementById(pageCtrlBaseStr + "cboOrderBy");
    cboOrder = document.getElementById(pageCtrlBaseStr + "cboOrder");
}

//function onShowChooserClick(s, e) {
//    
//    UpdateCustomizationWindowVisibility();
//}
//function grid_CustomizationWindowCloseUp(s, e) {
//    UpdateButtonText();
//}
//function UpdateCustomizationWindowVisibility() {
//    fnElements();
//    if (chkdetailed.checked == true) {
//        if (gv_PurchaceBillRegister.IsCustomizationWindowVisible())
//            gv_PurchaceBillRegister.HideCustomizationWindow();
//        else
//            gv_PurchaceBillRegister.ShowCustomizationWindow();
//        UpdateButtonText();
//    }
//    else if (chkdetailed.checked == false) {
//        if (gv_PurchaseBillRegisterMaster.IsCustomizationWindowVisible())
//            gv_PurchaseBillRegisterMaster.HideCustomizationWindow();
//        else
//            gv_PurchaseBillRegisterMaster.ShowCustomizationWindow();
//        UpdateButtonText();
//    }
//}


//function UpdateButtonText() {

//    fnElements();
//    if (chkdetailed.checked == true) {
//            var text = "";
//            var text = gv_PurchaceBillRegister.IsCustomizationWindowVisible() ? "Hide" : "Show";
//            text += " Customization Window";
//            btShowColumnChooser.SetText(text);

//        }
//    if (chkdetailed.checked == false) {
//            var text = "";
//            var text = gv_PurchaseBillRegisterMaster.IsCustomizationWindowVisible() ? "Hide" : "Show";
//            text += " Customization Window";
//            btShowColumnChooser.SetText(text);

//        }
//    }
//function gv_PurchaceBillRegister(s, e) {
//    UpdateButtonText();
//}

//function fnCustomizationWindowClear(s, e) {
//    
//    fnElements();
//    if (chkdetailed.checked == true) {

//        gv_PurchaceBillRegister.HideCustomizationWindow();
//        UpdateButtonText();
//        //    fnctrlclear();
//    }

//    if (chkdetailed.checked == false) {

//        gv_PurchaseBillRegisterMaster.HideCustomizationWindow();
//        UpdateButtonText();
//        //    fnctrlclear();
//    }
//}
function OnBtnToggleCustomWindowClick(s, e) {
    fnElements();
    if (chkdetailed.checked == true) {
        if (gv_PurchaseBillRegister.IsCustomizationWindowVisible())
            gv_PurchaseBillRegister.HideCustomizationWindow();
        else
            gv_PurchaseBillRegister.ShowCustomizationWindow();
        UpdateBtnToggleCustomWindowText();

    }
    else if (chkdetailed.checked == false) {
        if (gv_PurchaseBillRegisterMaster.IsCustomizationWindowVisible())
            gv_PurchaseBillRegisterMaster.HideCustomizationWindow();
        else
            gv_PurchaseBillRegisterMaster.ShowCustomizationWindow();
        UpdateBtnToggleCustomWindowText();
    }
}
function UpdateBtnToggleCustomWindowText() {
    fnElements();
    if (chkdetailed.checked == true) {
        var text = "";
        text = gv_PurchaseBillRegister.IsCustomizationWindowVisible() ? "Hide" : "Show";
        text += " Customization Window";
        btnToggleCustomWindow.SetText(text);
    }
    else if (chkdetailed.checked == false) {
        var text = "";
        text = gv_PurchaseBillRegisterMaster.IsCustomizationWindowVisible() ? "Hide" : "Show";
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
        gv_PurchaseBillRegister.HideCustomizationWindow();
      
        UpdateBtnToggleCustomWindowText();
    }
    else {
        gv_PurchaseBillRegisterMaster.HideCustomizationWindow();
        UpdateBtnToggleCustomWindowText();
    }
}






function fnchkchange() {
    
    fnElements();
    var ItemGridPanel = document.getElementById(pageCtrlBaseStr + "ItemGridPanel");
    var PnlMaster = document.getElementById(pageCtrlBaseStr + "PnlMaster");
    var pnlDetailed = document.getElementById(pageCtrlBaseStr + "pnlDetailed");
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
    if (usrctrlSupplierId.value == "" || usrctrlSupplierId.value == "0") {
        hidSupplierID.value = "";
    }
   // hidSupplier.value = usrctrlSupplier.value;
}

function fnhdcall() {
}

function fnGetIfFilters() {

    var chkIsFilter = document.getElementById(pageCtrlBaseStr + "chkFilters");
    var PnlDateFilter = document.getElementById(pageCtrlBaseStr + "PnlDateFilter");
    var ItemGridPanel = document.getElementById(pageCtrlBaseStr + "ItemGridPanel");
    var chkdetail = document.getElementById(pageCtrlBaseStr + "Chkdetailed");


    if (chkIsFilter.checked == true) {
        chkIsFilter.Checked = true;
        PnlDateFilter.style.display = "table-cell";

        if (chkdetail.checked == true) {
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
    var chkdetail = document.getElementById(pageCtrlBaseStr + "Chkdetailed");
    var PnlMaster = document.getElementById(pageCtrlBaseStr + "PnlMaster");
    var pnlDetailed = document.getElementById(pageCtrlBaseStr + "pnlDetailed");
    var chkiteminfos = document.getElementById(pageCtrlBaseStr + "Chkincitempropinfos");

    if (chkdetail.checked == true) {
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
    if (strerrmsg != "") {

        alert("Enter Valid Data for : \n" + strerrmsg);
        return false;
    }
    else
        var chkIsFilter = document.getElementById(pageCtrlBaseStr + "chkFilters");
    var PnlDateFilter = document.getElementById(pageCtrlBaseStr + "PnlDateFilter");
    var ItemGridPanel = document.getElementById(pageCtrlBaseStr + "ItemGridPanel");
    var chkdetail = document.getElementById(pageCtrlBaseStr + "Chkdetailed");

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
    var txtVnoTo = document.getElementById(pageCtrlBaseStr + "txtVoucherTo");
    var ItemGridPanel = document.getElementById(pageCtrlBaseStr + "ItemGridPanel");
    var PnlMaster = document.getElementById(pageCtrlBaseStr + "PnlMaster");
    var pnlDetailed = document.getElementById(pageCtrlBaseStr + "pnlDetailed");
    var pnlDetailed = document.getElementById(pageCtrlBaseStr + "pnlDetailed");
   
    txt_Date.value = hidFinStartDate.value;
    txt_DateTo.value = hidDefaultEndDate.value;
   
    hidSupplierID.value = "";
    usrctrlSupplier.value = "";
    cboExport.value = "1";
    txtVnoFrom.value = "";
    txtVnoTo.value = "";
    hidSuppRefNo.valueOf = "";
    txtsuprefno.value = "";
    hidSupplier.value = "";
    cboOrder.value = "-1";
    cboOrderBy.value = "1";
    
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


function alpha(e) {
    var k;
    document.all ? k = e.keyCode : k = e.which;
    return ((k > 64 && k < 91) || (k > 96 && k < 123) || k == 8 || k == 32 || (k >= 48 && k <= 57));
}