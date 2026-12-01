var masterctrl = "IdeatecTransaction";
var contentholder = "ContentPlaceHolder1";
var pageCtrlBaseStr = masterctrl + "_" + contentholder + "_";
var chkdetailed;

function fnElements() {
    ddlDate = document.getElementById(pageCtrlBaseStr + "ddlDate");
    cboBranch = document.getElementById(pageCtrlBaseStr + "cboBranch");
    chkIsFilter = document.getElementById(pageCtrlBaseStr + "chkFilters");
    cbo_StockPoint = document.getElementById(pageCtrlStr + "cboStockPoint");
    PnlDateFilter = document.getElementById(pageCtrlBaseStr + "PnlDateFilter");
    hidBranchID = document.getElementById(pageCtrlBaseStr + "hidBranchID");
    cboExport = document.getElementById(pageCtrlBaseStr + "cboExport");
}

function OnBtnToggleCustomWindowClick(s, e) {
    fnElements();
    gv_CompPhysical.ShowCustomizationWindow();
    UpdateBtnToggleCustomWindowText();
}
function UpdateBtnToggleCustomWindowText() {
    fnElements();
        var text = "";
        text = gv_CompPhysical.IsCustomizationWindowVisible() ? "Hide" : "Show";
        text += " Customization Window";
        btnToggleCustomWindow.SetText(text);
}
function OnCustomizationWindowCloseUp(s, e) {
    UpdateBtnToggleCustomWindowText();
}
function fnCustomizationWindowClear() {
    fnElements();
    
    gv_CompPhysical.HideCustomizationWindow();
    UpdateBtnToggleCustomWindowText();
}

function fnGetIfFilters() {

    var chkIsFilter = document.getElementById(pageCtrlBaseStr + "chkFilters");
    var PnlDateFilter = document.getElementById(pageCtrlBaseStr + "PnlDateFilter");

    if (chkIsFilter.checked == true) {
        chkIsFilter.Checked = true;
        PnlDateFilter.style.display = "table-cell";
    }
    else {
        chkIsFilter.Checked = false;
        PnlDateFilter.style.display = "none";
    }
}

function fnvnovalidate() {
    fnCustomizationWindowClear();
    fnElements();
  
    var strerrmsg = "";

    if (cbo_StockPoint.value == "-1") {
        strerrmsg += "Stock Point \n";
    }

    if (ddlDate.value == "-1")
    {
        strerrmsg += "Physical Stock Date";
    }

    if (strerrmsg != "")
    {
        alert(strerrmsg);
        return false;
    }
    else
    {
        chkIsFilter.checked = false;
        if (chkIsFilter.checked == true) {
            PnlDateFilter.style.display = "table-cell";
        }
        else {
            PnlDateFilter.style.display = "none";
        }
        return true;
    }
}

function fnctrlclear() {
    
    fnElements();
    fnCustomizationWindowClear();

    cboExport.value = "1";
    ddlDate.value = "-1";
}

function alpha(e) {
    var k;
    document.all ? k = e.keyCode : k = e.which;
    return ((k > 64 && k < 91) || (k > 96 && k < 123) || k == 8 || k == 32 || (k >= 48 && k <= 57));
}

function fnbranch() {
    
    fnElements();
    hidBranchID.value = cboBranch.value;
    if (cboBranch.value == "-1") {
        cbo_StockPoint.disabled = true;
    }
    else {
        cbo_StockPoint.disabled = false;
        postBackHiddenField(pageCtrlBaseStr + "Hid_postback");
    }
}

function fnstockpoint() {
    fnElements();
    postBackHiddenField(pageCtrlBaseStr + "hidStockPointChange");
}

function fnDateChange()
{
    fnElements();
    postBackHiddenField(pageCtrlBaseStr + "HidDatepostback");
}