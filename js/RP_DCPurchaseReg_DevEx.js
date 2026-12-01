var masterctrl = "IdeatecTransaction";
var contentholder = "ContentPlaceHolder1";
var pageCtrlBaseStr = masterctrl + "_" + contentholder + "_";

function OnBtnToggleCustomWindowClick(s, e) {
    fnElements();
    if (chkdetailed.checked == true) {
        if (Grd_DCPurchaseDet.IsCustomizationWindowVisible())
            Grd_DCPurchaseDet.HideCustomizationWindow();
        else
            Grd_DCPurchaseDet.ShowCustomizationWindow();
        UpdateBtnToggleCustomWindowText();

    }
    else if (chkdetailed.checked == false) {
        if (Grd_DCPurchase.IsCustomizationWindowVisible())
            Grd_DCPurchase.HideCustomizationWindow();
        else
            Grd_DCPurchase.ShowCustomizationWindow();
        UpdateBtnToggleCustomWindowText();
    }
}
function UpdateBtnToggleCustomWindowText() {
    fnElements();
    if (chkdetailed.checked == true) {
        var text = "";
        text = Grd_DCPurchaseDet.IsCustomizationWindowVisible() ? "Hide" : "Show";
        text += " Customization Window";
        btnToggleCustomWindow.SetText(text);
    }
    else if (chkdetailed.checked == false) {
        var text = "";
        text = Grd_DCPurchase.IsCustomizationWindowVisible() ? "Hide" : "Show";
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
        Grd_DCPurchaseDet.HideCustomizationWindow();
        UpdateBtnToggleCustomWindowText();
    }
    else {
        Grd_DCPurchase.HideCustomizationWindow();
        UpdateBtnToggleCustomWindowText();
    }
}

var hidFinStartDate;
var hidDefaultEndDate;
var cbomonth;
var cboBranch;
var HidFinYear;
var cboAgainst;
var usrctrlAgainstRefNo;
var hidAgainstRefNo;
var Grd_DCPurchaseDet;
var GvIndentProformaInvoice;
var chkdetailed;
var txtDateFrom;
var txtDateTo;
var hidSuppRefNo;
var cboExport;
var cboOrderBy;
var cboSortBy;
var usrctrlSupllierrefno;
var usrctrlSupllierrefnoID;
var usrctrlSupplier;
var usrctrlSupplierId;
var hidSupplierID;
var hidSupplier;

function fnElements() {   
    hidSupProf = document.getElementById(pageCtrlBaseStr + "hidSupProf");
    hidSupProfID = document.getElementById(pageCtrlBaseStr + "hidSupProfID");
    usrctrlSupProfInv = document.getElementById(pageCtrlBaseStr + "usrctrlSupProfInv_txtsearch");
    usrctrlSupProfInvID = document.getElementById(pageCtrlBaseStr + "usrctrlSupProfInv_id");
    chkdetailed = document.getElementById(pageCtrlBaseStr + "Chkdetailed");
    cboAgainst = document.getElementById(pageCtrlBaseStr + "cboAgainst");
    cbostockpoint = document.getElementById(pageCtrlBaseStr + "cbostockpoint");
    cboOrderBy = document.getElementById(pageCtrlBaseStr + "cboOrderBy");
    cboSortBy = document.getElementById(pageCtrlBaseStr + "cboSortBy");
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
    hidSupplier = document.getElementById(pageCtrlBaseStr + "hidSupplier");
    hidSuppRefNoID = document.getElementById(pageCtrlBaseStr + "hidSuppRefNoID");
    hidSuppRefNo = document.getElementById(pageCtrlBaseStr + "hidSuppRefNo");
    txtSuppRefNo = document.getElementById(pageCtrlBaseStr + "txtSuppRefNo");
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
    if (usrctrlSupplierId.value == "" || usrctrlSupplierId.value == "0") {
        hidSupplierID.value = "";
    }
    hidSupplier.value = usrctrlSupplier.value;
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
    txt_Date.value = hidFinStartDate.value;
    txt_DateTo.value = hidDefaultEndDate.value;
    hidSupplierID.value = "";
    usrctrlSupplier.value = "";
    hidSupplier.value = "";
    usrctrlSupplierId.value = "";
    cboExport.value = "1";
    txtVnoFrom.value = "";
    txtVnoTo.value = "";
    txtSuppRefNo.value = "";
    cboAgainst.value = "-1";
    cbostockpoint.value = "-1";
    cboOrderBy.value = "-1";
    cboSortBy.value = "-1";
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
    var chkdetail = document.getElementById(pageCtrlBaseStr + "Chkdetailed");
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

function fnchangeTranscaction() {
    fnElements();
    hidTransactionType.value = CboTransactionType.value;

}