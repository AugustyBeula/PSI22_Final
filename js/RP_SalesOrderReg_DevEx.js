var masterctrl = "IdeatecTransaction";
var contentholder = "ContentPlaceHolder1";
var pageCtrlBaseStr = masterctrl + "_" + contentholder + "_";

function OnBtnToggleCustomWindowClick(s, e) {
    fnElements();
    if (chkdetailed.checked == true) {
        if (Grd_SalesOrderDet.IsCustomizationWindowVisible())
            Grd_SalesOrderDet.HideCustomizationWindow();
        else
            Grd_SalesOrderDet.ShowCustomizationWindow();
        UpdateBtnToggleCustomWindowText();

    }
    else if (chkdetailed.checked == false) {
        if (Grd_SalesOrderMast.IsCustomizationWindowVisible())
            Grd_SalesOrderMast.HideCustomizationWindow();
        else
            Grd_SalesOrderMast.ShowCustomizationWindow();
        UpdateBtnToggleCustomWindowText();
    }
}
function UpdateBtnToggleCustomWindowText() {
    fnElements();
    if (chkdetailed.checked == true) {
        var text = "";
        text = Grd_SalesOrderDet.IsCustomizationWindowVisible() ? "Hide" : "Show";
        text += " Customization Window";
        btnToggleCustomWindow.SetText(text);
    }
    else if (chkdetailed.checked == false) {
        var text = "";
        text = Grd_SalesOrderMast.IsCustomizationWindowVisible() ? "Hide" : "Show";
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
        Grd_SalesOrderDet.HideCustomizationWindow();
        UpdateBtnToggleCustomWindowText();
    }
    else {
        Grd_SalesOrderMast.HideCustomizationWindow();
        UpdateBtnToggleCustomWindowText();
    }
}

var hidFinStartDate;
var hidDefaultEndDate;
var cbomonth;
var cboBranch;
var HidFinYear;
var cboAgainst;
var cboStatus;
var usrctrlAgainstRefNo;
var hidAgainstRefNo;
var Grd_SalesOrderDet;
var GvIndentProformaInvoice;
var chkdetailed;
var txtDateFrom;
var txtDateTo;
var txtDueDateFrom;
var txtDueDateTo;
var cboExport;
var cboOrderBy;
var cboSortBy;
var usrctrlCustomer;
var usrctrlCustomerId;
var hidCustomerID;
var hidCustomer;

function fnElements() {
    hidCustomer = document.getElementById(pageCtrlBaseStr + "hidCustomer");
    usrctrlCustomer = document.getElementById(pageCtrlBaseStr + "usrctrlCustomer_txtsearch");
    usrctrlCustomerId = document.getElementById(pageCtrlBaseStr + "usrctrlCustomer_id");
    hidCustomerID = document.getElementById(pageCtrlBaseStr + "hidCustomerID");
    hidSupProf = document.getElementById(pageCtrlBaseStr + "hidSupProf");
    hidSupProfID = document.getElementById(pageCtrlBaseStr + "hidSupProfID");
    usrctrlSupProfInv = document.getElementById(pageCtrlBaseStr + "usrctrlSupProfInv_txtsearch");
    usrctrlSupProfInvID = document.getElementById(pageCtrlBaseStr + "usrctrlSupProfInv_id");
    chkdetailed = document.getElementById(pageCtrlBaseStr + "Chkdetailed");
    cboAgainst = document.getElementById(pageCtrlBaseStr + "cboAgainst");
    cboStatus = document.getElementById(pageCtrlBaseStr + "cboStatus");
    cboOrderBy = document.getElementById(pageCtrlBaseStr + "cboOrderBy");
    cboSortBy = document.getElementById(pageCtrlBaseStr + "cboSortBy");
    usrctrlAgainstRefNo = document.getElementById(pageCtrlBaseStr + "usrctrlAgainstRefNo_txtsearch");
    HidFinYear = document.getElementById(pageCtrlBaseStr + "HidFinYear");
    hidAgainstRefNo = document.getElementById(pageCtrlBaseStr + "hidAgainstRefNo");
    cbomonth = document.getElementById(pageCtrlBaseStr + "cbomonth");
    txtDateFrom = document.getElementById(pageCtrlBaseStr + "txtDateFrom");
    txtDateTo = document.getElementById(pageCtrlBaseStr + "txtDateTo");
    txtDueDateFrom = document.getElementById(ctrlstr + "txtDueDateFrom");
    txtDueDateTo = document.getElementById(ctrlstr + "txtDueDateTo");
    cboBranch = document.getElementById(pageCtrlBaseStr + "cboBranch");
    hidFinStartDate = document.getElementById(pageCtrlBaseStr + "hidFinStartDate");
    hidDefaultEndDate = document.getElementById(pageCtrlBaseStr + "hidDefaultEndDate");
    cboExport = document.getElementById(pageCtrlBaseStr + "cboExport");
    hiddetail = document.getElementById(pageCtrlBaseStr + "hiddetail");
}
function fnCustomerSelected() {
    usrctrlCustomer = document.getElementById(pageCtrlBaseStr + "usrctrlCustomer_txtsearch");
    usrctrlCustomerId = document.getElementById(pageCtrlBaseStr + "usrctrlCustomer_id");
    hidCustomer = document.getElementById(pageCtrlBaseStr + "hidCustomer");
    hidCustomerID = document.getElementById(pageCtrlBaseStr + "hidCustomerID");
    hidCustomer.value = usrctrlCustomer.value;
    hidCustomerID.value = usrctrlCustomerId.value;
}
function fnCustomerValidate() {
    usrctrlCustomer = document.getElementById(pageCtrlBaseStr + "usrctrlCustomer_txtsearch");
    usrctrlCustomerId = document.getElementById(pageCtrlBaseStr + "usrctrlCustomer_id");
    hidCustomer = document.getElementById(pageCtrlBaseStr + "hidCustomer");
    hidCustomerID = document.getElementById(pageCtrlBaseStr + "hidCustomerID");
    if (usrctrlCustomerId.value == "" || usrctrlCustomerId.value == "0") {
        hidCustomerID.value = "";
    }
    hidCustomer.value = usrctrlCustomer.value;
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
    var txt_DueDate = document.getElementById(ctrlstr + "txtDueDateFrom");
    var txt_DueDateTo = document.getElementById(ctrlstr + "txtDueDateTo");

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

    if (trimAll(txt_DueDate.value) != "" && trimAll(txt_DueDateTo.value) != "") {
        if (fnCompareDt(txt_DueDate.value, txt_DueDateTo.value) == 1)
            strerrmsg += "Due Date From should be less than Due Date To \n";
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
    var txt_DueDate = document.getElementById(pageCtrlBaseStr + "txtDueDateFrom");
    var txt_DueDateTo = document.getElementById(pageCtrlBaseStr + "txtDueDateTo");
    var ItemGridPanel = document.getElementById(pageCtrlBaseStr + "ItemGridPanel");
    var PnlMaster = document.getElementById(pageCtrlBaseStr + "PnlMaster");
    var pnlDetailed = document.getElementById(pageCtrlBaseStr + "pnlDetailed");
    txt_Date.value = hidFinStartDate.value;
    txt_DateTo.value = hidDefaultEndDate.value;
    txt_DueDate.value = ""
    txt_DueDateTo.value = ""
    hidCustomerID.value = "";
    usrctrlCustomer.value = "";
    hidCustomer.value = "";
    usrctrlCustomerId.value = "";
    cboExport.value = "1";
    txtVnoFrom.value = "";
    txtVnoTo.value = "";
    cboAgainst.value = "-1";
    cboStatus.value = "0";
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


