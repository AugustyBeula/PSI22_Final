var masterctrl = "IdeatecTransaction";
var contentholder = "ContentPlaceHolder1";
var pageCtrlBaseStr = masterctrl + "_" + contentholder + "_";

function OnBtnToggleCustomWindowClick(s, e) {
    fnElements();
    if (gv_GSTR2B.IsCustomizationWindowVisible())
        gv_GSTR2B.HideCustomizationWindow();
    else
        gv_GSTR2B.ShowCustomizationWindow();
        UpdateBtnToggleCustomWindowText();
}

function UpdateBtnToggleCustomWindowText() {
    fnElements();
        var text = "";
        text = gv_GSTR2B.IsCustomizationWindowVisible() ? "Hide" : "Show";
        text += " Customization Window";
        btnToggleCustomWindow.SetText(text);
}

function OnCustomizationWindowCloseUp(s, e) {
    UpdateBtnToggleCustomWindowText();
}

function fnCustomizationWindowClear() {
    fnElements();

        gv_GSTR2B.HideCustomizationWindow();
        UpdateBtnToggleCustomWindowText();

}

var hidFinStartDate;
var hidDefaultEndDate;
var cboBranch;
var HidFinYear;
var GvIndentProformaInvoice;
var chkdetailed;
var txtDateFrom;
var txtDateTo;
var cboExport;
var ddlmonth;
var hidCurrDt;
var ddlStatus;

function fnElements() {
    HidFinYear = document.getElementById(pageCtrlBaseStr + "HidFinYear");
    txtDateFrom = document.getElementById(pageCtrlBaseStr + "txtDateFrom");
    txtDateTo = document.getElementById(pageCtrlBaseStr + "txtDateTo");
    cboBranch = document.getElementById(pageCtrlBaseStr + "cboBranch");
    hidFinStartDate = document.getElementById(pageCtrlBaseStr + "hidFinStartDate");
    hidDefaultEndDate = document.getElementById(pageCtrlBaseStr + "hidDefaultEndDate");
    cboExport = document.getElementById(pageCtrlBaseStr + "cboExport");
    cboComparision = document.getElementById(pageCtrlBaseStr + "ddlComparision");
    ddlmonth = document.getElementById(pageCtrlBaseStr + "ddlMonth");
    hidCurrDt = document.getElementById(pageCtrlBaseStr + "hidCurDate");
    ddlStatus = document.getElementById(pageCtrlBaseStr + "ddlStatus");
}

function fnGetIfFilters() {
    var chkIsFilter = document.getElementById(pageCtrlBaseStr + "chkFilters");
    var PnlDateFilter = document.getElementById(pageCtrlBaseStr + "PnlDateFilter");
    var ItemGridPanel = document.getElementById(pageCtrlBaseStr + "ItemGridPanel");
    var chkdetail = document.getElementById(pageCtrlBaseStr + "Chkdetailed");

    if (chkIsFilter.checked == true) {
        chkIsFilter.Checked = true;
        PnlDateFilter.style.display = "table-cell";
    }
    else {
        chkIsFilter.Checked = false;
        PnlDateFilter.style.display = "none";
    }
}

function fnGetchkFilters() {

    var chkIsFilter = document.getElementById(pageCtrlBaseStr + "chkFilters");
    var PnlDateFilter = document.getElementById(pageCtrlBaseStr + "PnlDateFilter");
    var PnlMaster = document.getElementById(pageCtrlBaseStr + "PnlMaster");
}

function fnvnovalidate() {
    
    fnCustomizationWindowClear();
    var strerrmsg = "";
    var strErrdt = "";
    var hid_CurrDt = document.getElementById(pageCtrlBaseStr + "hidCurDate");
    var txt_Date = document.getElementById(pageCtrlBaseStr + "txtDateFrom");
    var txt_DateTo = document.getElementById(pageCtrlBaseStr + "txtDateTo");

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
    var PnlMaster = document.getElementById(pageCtrlBaseStr + "PnlMaster");
    //var txtInvNum = document.getElementById(pageCtrlBaseStr + "txtInvNum");

    txt_Date.value = hidFinStartDate.value;
    txt_DateTo.value = hidDefaultEndDate.value;
    cboExport.value = "1";
    //txtInvNum.value = "";
    PnlMaster.style.display = "table-cell";
    cboComparision.value = "0";
    ddlmonth.value = "-1";
    ddlStatus.value = "-1";
}

function endOfMonth() {
    
    fnElements();
    var IntDay;
    if (ddlmonth.value != -1) {
        if (ddlmonth.value >= 4) {
            var intYear = parseInt(HidFinYear.value)
            var intMonth = (parseInt(ddlmonth.value))
            var my_date = new Date(intYear, intMonth);
            var last_date = new Date(my_date.getFullYear(), my_date.getMonth(), 0);
            IntDay = last_date.getDate()
            txtDateFrom.value = "01-" + ddlmonth.options[ddlmonth.selectedIndex].text + "-" + HidFinYear.value;
            txtDateTo.value = IntDay + "-" + ddlmonth.options[ddlmonth.selectedIndex].text + "-" + HidFinYear.value;
        }
        else {
            var intYear = (parseInt(HidFinYear.value) + 1)
            var intMonth = (parseInt(ddlmonth.value))
            var my_date = new Date(intYear, intMonth);
            var last_date = new Date(my_date.getFullYear(), my_date.getMonth(), 0);
            IntDay = last_date.getDate()
            txtDateFrom.value = "01-" + ddlmonth.options[ddlmonth.selectedIndex].text + "-" + (parseInt(HidFinYear.value) + 1);
            txtDateTo.value = IntDay + "-" + ddlmonth.options[ddlmonth.selectedIndex].text + "-" + (parseInt(HidFinYear.value) + 1);
        }
    }
    else {
        txtDateFrom.value = hidFinStartDate.value;

        const d = new Date();
        var year = d.getFullYear();

        if (HidFinYear.value == year)
            txtDateTo.value = hidCurrDt.value;
        else
            txtDateTo.value = hidFinEndDate.value;
    }
}