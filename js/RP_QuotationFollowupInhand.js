var masterctrl = "IdeatecTransaction";
var contentholder = "ContentPlaceHolder1";
var pageCtrlBaseStr = masterctrl + "_" + contentholder + "_";

//function OnBtnToggleCustomWindowClick(s, e) {
//    if (grdv_QuotationFollowUp.IsCustomizationWindowVisible())
//        grdv_QuotationFollowUp.HideCustomizationWindow();
//    else
//        grdv_QuotationFollowUp.ShowCustomizationWindow();
//    UpdateBtnToggleCustomWindowText();
//}
//function UpdateBtnToggleCustomWindowText() {
//    var text = grdv_QuotationFollowUp.IsCustomizationWindowVisible() ? "Hide" : "Show";
//    text += "Customization Window";
//    btnToggleCustomWindow.SetText(text);
//}
//function OnCustomizationWindowCloseUp(s, e) {
//    UpdateBtnToggleCustomWindowText();
//}
//function fnCustomizationWindowClear() {
//    grdv_QuotationFollowUp.HideCustomizationWindow();
//    UpdateBtnToggleCustomWindowText();
//}

function fnexporttype() {

    var err = "";
    var cboExport = document.getElementById(pageCtrlStr + "ddlType").value;
    if (cboExport == -1) {
        err = "Select Export Type \n";
    }
    if (err != "") {
        alert(err)
        return false
    }
    return true
}

//function fnvnovalidate() {

//    fnCustomizationWindowClear();

//    
//    var strerrmsg = "";
//    var strErrdt = "";
//    var hid_CurrDt = document.getElementById(pageCtrlBaseStr + "hidCurDate");
//    var txt_Date = document.getElementById(pageCtrlBaseStr + "txtDateFrom");
//    var txt_DateTo = document.getElementById(pageCtrlBaseStr + "txtDateTo");

//    if (trimAll(txt_Date.value) != "" && trimAll(txt_DateTo.value) != "") {
//        if (fnCompareDt(txt_Date.value, txt_DateTo.value) == 1)
//            strerrmsg += "Date From should be less than Date To \n";
//    }
//    if (trimAll(txt_Date.value) != "") {
//        if (fnCompareDt(txt_Date.value, hid_CurrDt.value) == 1)
//            strerrmsg = "Date From should be Less than or equal to Current Date \n";
//    }
//    if (trimAll(txt_DateTo.value) != "") {
//        if (fnCompareDt(txt_DateTo.value, hid_CurrDt.value) == 1)
//            strerrmsg += "Date To should be Less than or equal to Current Date \n";
//    }
//    if (strerrmsg != "") {

//        alert("Enter Valid Data for : \n" + strerrmsg);
//        return false;
//    }
//}

//function fnctrlclear() {
//    
   
//    fnCustomizationWindowClear();
//    var hid_CurrDt = document.getElementById(pageCtrlBaseStr + "hidCurDate");
//    var txt_Date = document.getElementById(pageCtrlBaseStr + "txtDateFrom");
//    var txt_DateTo = document.getElementById(pageCtrlBaseStr + "txtDateTo");
//    txtDateFrom = document.getElementById(pageCtrlBaseStr + "txtDateFrom");
//    txtDateTo = document.getElementById(pageCtrlBaseStr + "txtDateTo");
//    cboBranch = document.getElementById(pageCtrlBaseStr + "cboBranch");
//    hidFinStartDate = document.getElementById(pageCtrlBaseStr + "hidFinStartDate");
//    hidDefaultEndDate = document.getElementById(pageCtrlBaseStr + "hidDefaultEndDate");
//    ddlMode = document.getElementById(pageCtrlBaseStr + "ddlMode");
//    ddlType = document.getElementById(pageCtrlBaseStr + "ddlType");
//    txt_Date.value = hidFinStartDate.value;
//    txt_DateTo.value = hidDefaultEndDate.value;
//    ddlMode.value = "1";
//    ddlType.value = "-1";

//}