var masterctrl = "IdeatecTransaction";
var contentholder = "ContentPlaceHolder1";
var pageCtrlBaseStr = masterctrl + "_" + contentholder + "_";

function OnBtnToggleCustomWindowClick(s, e) {
    if (grdv_CollectionFollowUp.IsCustomizationWindowVisible())
        grdv_CollectionFollowUp.HideCustomizationWindow();
    else
        grdv_CollectionFollowUp.ShowCustomizationWindow();
    UpdateBtnToggleCustomWindowText();
}
function UpdateBtnToggleCustomWindowText() {
    var text = grdv_CollectionFollowUp.IsCustomizationWindowVisible() ? "Hide" : "Show";
    text += "Customization Window";
    btnToggleCustomWindow.SetText(text);
}
function OnCustomizationWindowCloseUp(s, e) {
    UpdateBtnToggleCustomWindowText();
}
function fnCustomizationWindowClear() {
    grdv_DCSalePending.HideCustomizationWindow();
    UpdateBtnToggleCustomWindowText();
}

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

function fnValidate()
{
    
    var strerrmsg;
    strerrmsg = "";
    var txtAgeRangeFrom = document.getElementById(pageCtrlBaseStr + "txtAgeRangeFrom");
    var txtAgeRangeTo = document.getElementById(pageCtrlBaseStr + "txtAgeRangeTo");

    if (trimAll(txtAgeRangeFrom.value) == "" && trimAll(txtAgeRangeTo.value) != "") {       
            strerrmsg += "Age Range From \n";
    }

    if (trimAll(txtAgeRangeFrom.value) != "" && trimAll(txtAgeRangeTo.value) != "") {
        if (parseInt(txtAgeRangeFrom.value) > parseInt(txtAgeRangeTo.value))
            strerrmsg += ("Age Range From Should be less than Age Range To");
    }




    if (strerrmsg != "") {
        alert("Enter Valid Data for\n" + strerrmsg);
        return false;
    }
    else {
        return true;
    }

}

function fnctrlclear()
{
    var txtAgeRangeFrom = document.getElementById(pageCtrlBaseStr + "txtAgeRangeFrom");
    var txtAgeRangeTo = document.getElementById(pageCtrlBaseStr + "txtAgeRangeTo");
    var cboApprovalStatus = document.getElementById(pageCtrlBaseStr + "cboApprovalStatus");
    txtAgeRangeFrom.value = "";
    txtAgeRangeTo.value = "";
    cboApprovalStatus.value = "-1";

}
