// JScript File
var masterctrl = "IdeatecTransaction";
var contentholder = "ContentPlaceHolder1";
var pageCtrlStr = masterctrl + "_" + contentholder + "_";

var hidLedger;
var hidLedgerID;
var usrctrlLedger;
var usrctrlLedgerID;
var txtLedgerWebFNParam;
var hidFinStartDate;
var hidFinEndDate;
var cboExport;
var cboOrderBy;
var txtDate;
var cboLedgerGroup;
var hidCusGroupLedger;
var Grd_AgeingOutstandingOLD;

function fnelement() {
    cboLedgerGroup = document.getElementById(pageCtrlStr + "cboLedgerGroup");
    txtDate = document.getElementById(pageCtrlStr + "txtDate");

    hidFinStartDate = document.getElementById(pageCtrlStr + "hidFinStartDate");
    hidFinEndDate = document.getElementById(pageCtrlStr + "hidFinEndDate");
    cboOrderBy = document.getElementById(pageCtrlStr + "cboOrderBy");
    usrctrlLedger = document.getElementById(pageCtrlStr + "usrctrlLedger_txtsearch");
    usrctrlLedgerID = document.getElementById(pageCtrlStr + "usrctrlLedger_id");
    hidLedgerID = document.getElementById(pageCtrlStr + "hidLedgerID");
    hidLedger = document.getElementById(pageCtrlStr + "hidLedger");
    cboExport = document.getElementById(pageCtrlStr + "cboExport");
    usrctrlGroupLedger = document.getElementById(pageCtrlStr + "usrctrlCustomer_txtsearch");
    hidCusGroupLedger = document.getElementById(pageCtrlStr + "hidCusGroupLedger");
    hidCusGroupLedger.value = usrctrlGroupLedger.value;

}

//function OnBtnToggleCustomWindowClick(s, e) {
//    fnelement();

//    if (Grd_AgeingOutstandingOLD.IsCustomizationWindowVisible())
//        Grd_AgeingOutstandingOLD.HideCustomizationWindow();
//    else
//        Grd_AgeingOutstandingOLD.ShowCustomizationWindow();
//    UpdateBtnToggleCustomWindowText();

//}
//function UpdateBtnToggleCustomWindowText() {
//    fnelement();
    
//        var text = "";
//        text = Grd_AgeingOutstandingOLD.IsCustomizationWindowVisible() ? "Hide" : "Show";
//        text += " Customization Window";
//        btnToggleCustomWindow.SetText(text);
   

//}
//function OnCustomizationWindowCloseUp(s, e) {
//    UpdateBtnToggleCustomWindowText();
//}

//function fnCustomizationWindowClear() {
//    fnelement();
//    Grd_AgeingOutstandingOLD.HideCustomizationWindow();
//    UpdateBtnToggleCustomWindowText();
//}


function fnLedgerSelected() {
    fnelement();
    hidLedgerID.value = usrctrlLedgerID.value;
    hidLedger.value = usrctrlLedger.value
}

function fnValidateLedger() {
    fnelement();
    var txtLedgerWebFNParam;
    txtLedgerWebFNParam = document.getElementById(pageCtrlStr + "usrctrlLedger_webfnparam");

    if (cboLedgerGroup.value != "-1" && trimAll(cboLedgerGroup.value) != "")
        txtLedgerWebFNParam.value = "," + cboLedgerGroup.value;
    else
        txtLedgerWebFNParam.value = ",0";

    txtLedgerWebFNParam.value += ",0";

    return true;
}
function fnLedgerChanged() {
    fnelement();

    if (trimAll(usrctrlLedger.value) == "") {
        hidLedger.value = usrctrlLedger.value;
    }
    if (trimAll(usrctrlLedgerID.value) == "" || trimAll(usrctrlLedgerID.value) == "0") {
        hidLedgerID.value = "";
    }
}

function cboLedgerGroup_Click() {
    fnelement();
    hidLedgerID.value = "";
    hidLedger.value = "";
    //  usrctrlLedgerID.value="";
    //  usrctrlLedger.value="";  
}

function fnFormatGrid() {

}
function fnGeneral() {

}

function fnValidate() {
    
    fnelement();
    //fnCustomizationWindowClear();
    if (fnCompareDt(txtDate.value, hidFinStartDate.value) == 2 || fnCompareDt(txtDate.value, hidFinEndDate.value) == 1) {
        alert("Date is Outside the Acceptable Range. Should be Between " + hidFinStartDate.value + " and " + hidFinEndDate.value);
        return false;
    }

    return true;
}
function fnctrlclear() {
    fnelement();
    //fnCustomizationWindowClear();
    cboExport.value = "1";
    cboOrderBy.value = "1";
}